"""Compares the F# compiler and a small ASP.NET web API without and with a background thread that compiles likely callees ahead of their first call.

The runtime is built from the commit of the .NET SDK of the repository, so that it matches the framework, the F# compiler and ASP.NET of that SDK."""
import argparse, collections, ctypes, glob, os, pathlib, platform, re, shutil, statistics, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--rounds", type=int, default=15)
p.add_argument("--runtime", help="directory with corerun")
a = p.parse_args()
WINDOWS = os.name == "nt"
arch = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
repo, out = pathlib.Path(a.repo).resolve(), pathlib.Path(a.out).resolve() / a.phase
work = out / "work"
work.mkdir(parents=True)
runtime = pathlib.Path(a.runtime or repo / f"artifacts/bin/coreclr/{'windows' if WINDOWS else 'linux'}.{arch}.Release").resolve()
corerun = runtime / ("corerun.exe" if WINDOWS else "corerun")
framework = glob.glob(str(repo / ".dotnet/shared/Microsoft.NETCore.App/*"))[-1]
sdk = glob.glob(str(repo / ".dotnet/sdk/*"))[-1]
aspnet = glob.glob(str(repo / ".dotnet/shared/Microsoft.AspNetCore.App/*"))[-1]
references = ["-r:" + f for pack in ("Microsoft.NETCore.App.Ref", "Microsoft.AspNetCore.App.Ref") for f in glob.glob(str(repo / f".dotnet/packs/{pack}/*/ref/net*/*.dll"))]
fsharp_references = [r for r in references if "Microsoft.NETCore.App.Ref" in r and not r.endswith(("Microsoft.VisualBasic.dll", "WindowsBase.dll"))]
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
libraries = work / "libraries"  # corerun takes one directory
shutil.copytree(framework, libraries)
shutil.copytree(aspnet, libraries, dirs_exist_ok=True)
base["CORE_LIBRARIES"] = str(libraries)
here = pathlib.Path(__file__).resolve().parent


def response_file(name, arguments):
    """The command line would be too long for Windows"""
    (work / name).write_text("".join(f'"{x}"\n' if " " in x else x + "\n" for x in arguments), encoding="utf-8")
    return f"@{work / name}"


fsharp = os.path.join(sdk, "FSharp")
compiler = [os.path.join(fsharp, "fsc.dll"), "--nologo", "--noframework", "--targetprofile:netcore", "--simpleresolution", response_file("fsharp.rsp", fsharp_references), "-r:" + os.path.join(fsharp, "FSharp.Core.dll"),
            f"-o:{work / 'x.dll'}", str(here / "Shapes.fs")]
csc = [os.path.join(sdk, "Roslyn", "bincore", "csc.dll"), "-nologo", "-nostdlib", "-optimize+", response_file("csharp.rsp", references)]
FRAMEWORK_ONLY = {"DOTNET_ReadyToRunExcludeList": "fsc;FSharp.Compiler.Service;FSharp.Core"}
ASPNET_IL = {"DOTNET_ReadyToRunExcludeList": ";".join(pathlib.Path(f).stem for f in glob.glob(aspnet + "/*.dll"))}
web = [str(work / "Web.dll")]
PROGRAMS = {
    "web API": (web, {}),
    "web API, ASP.NET is not precompiled": (web, ASPNET_IL),
    "F# compiler": (compiler, {}),
    "F# compiler, only the framework is precompiled": (compiler, FRAMEWORK_ONLY),
}


def mode(threads, **settings):
    return {"DOTNET_LookaheadJit": str(threads), **{f"DOTNET_LookaheadJit{k}": f"{v:x}" for k, v in settings.items()}}


MODES = {program: {"off": {}, "1 thread": mode(1)} for program in PROGRAMS}


def set_cpus(mask):
    """The next process inherits this"""
    if WINDOWS:
        kernel32 = ctypes.windll.kernel32
        kernel32.GetCurrentProcess.restype = ctypes.c_void_p
        if not kernel32.SetProcessAffinityMask(ctypes.c_void_p(kernel32.GetCurrentProcess()), ctypes.c_size_t(mask)):
            raise OSError("SetProcessAffinityMask")
    elif hasattr(os, "sched_setaffinity"):
        os.sched_setaffinity(0, {i for i in range(64) if mask >> i & 1})


def topology():
    if sys.platform == "darwin":
        return "macOS"
    if WINDOWS:
        command = ["powershell", "-NoProfile", "-Command", "Get-CimInstance Win32_Processor | ForEach-Object { \"$($_.Name), $($_.NumberOfCores) cores, $($_.NumberOfLogicalProcessors) CPUs\" }"]
        return subprocess.run(command, capture_output=True, text=True).stdout.strip()
    name = re.search(r"model name\s*: (.*)", pathlib.Path("/proc/cpuinfo").read_text())
    siblings = [pathlib.Path(f"/sys/devices/system/cpu/cpu{i}/topology/thread_siblings_list").read_text().strip() for i in range(os.cpu_count())]
    return f"{name[1] if name else '?'}, CPUs that share a core: {' '.join(sorted(set(siblings)))}"


ALL_CPUS = (1 << os.cpu_count()) - 1


def cpu_time(process):
    """User and kernel time in ms, after the process ended"""
    if WINDOWS:
        times = [ctypes.c_ulonglong() for _ in range(4)]
        ctypes.windll.kernel32.GetProcessTimes(ctypes.c_void_p(int(process._handle)), *map(ctypes.byref, times))
        return (times[2].value + times[3].value) / 1e4
    return (process.usage.ru_utime + process.usage.ru_stime) * 1000


def run(arguments, settings):
    settings = dict(settings)
    set_cpus(settings.pop("cpus", ALL_CPUS) & ALL_CPUS)
    start = time.perf_counter()
    process = subprocess.Popen([str(corerun), *arguments], env={**base, "DOTNET_LookaheadJitLog": "1", **settings}, stdout=open(work / "stdout.txt", "wb"), stderr=open(work / "stderr.txt", "wb"))
    if WINDOWS:
        process.wait()
    else:
        _, status, process.usage = os.wait4(process.pid, 0)
        process.returncode = os.waitstatus_to_exitcode(status)
    wall = (time.perf_counter() - start) * 1000
    counters, text = {}, (work / "stderr.txt").read_text(errors="replace")
    for name, value in re.findall(r"(started|first response) ([\d.]+)", (work / "stdout.txt").read_text(errors="replace")):
        counters[name] = float(value)
    for name, value in re.findall(r"(used|unused|gave up) (\d+)", text):
        counters[name] = float(value)
    for name, count, ms in re.findall(r"(app jit|own jit|wait|wake|add|tier 1) (\d+) / ([\d.]+) ms", text):
        counters[name + " n"], counters[name + " ms"] = float(count), float(ms)
    return process.returncode, wall, cpu_time(process), counters


code = run([*csc, f"-out:{work / 'Web.dll'}", str(here / "Web.cs")], {})[0]
bad, count = ([] if code == 0 else [f"build of the web API: {code}"]), 0
if bad:
    print((work / "stdout.txt").read_text(errors="replace")[:3000])
COLUMNS = ["started", "first response", "app jit n", "app jit ms", "own jit n", "own jit ms", "used", "unused", "wait n", "wait ms", "gave up", "wake n", "wake ms", "add ms", "tier 1 n", "tier 1 ms"]
lines = [topology(), "", f"{os.cpu_count()} CPUs, medians of {a.rounds} runs", ""]
for program, (arguments, settings) in PROGRAMS.items():
    modes = MODES[program]
    values = {name: [] for name in modes}
    order = list(modes)
    for i in range(a.rounds + 1):
        for name in order[i % len(order):] + order[:i % len(order)]:
            code, wall, cpu, counters = run(arguments, {**settings, **modes[name]})
            count += 1
            if code:
                bad.append(f"{program}/{name}: {code}")
            if i:  # the first round reads the files from the disk
                values[name].append({"wall": wall, "cpu": cpu, **counters})
    table = [f"### {program}", "", "| mode | wall | | CPU | | " + " | ".join(COLUMNS) + " |", "|---" * (5 + len(COLUMNS)) + "|"]
    median = lambda name, key: statistics.median(v.get(key, 0) for v in values[name])
    for name in modes:
        table.append(f"| {name} | {median(name, 'wall'):.0f} ms | {median(name, 'wall') / median('off', 'wall') - 1:+.1%} | {median(name, 'cpu'):.0f} ms | {median(name, 'cpu') / median('off', 'cpu') - 1:+.0%} | "
                     + " | ".join(f"{median(name, c):.0f}" for c in COLUMNS) + " |")
    print("\n".join(table), "\n", flush=True)
    lines += [*table, ""]
result = f"RESULT: all {count} checks pass" if not bad else f"RESULT: {len(bad)} of {count} checks fail: " + ", ".join(bad[:10])
(out / "summary.md").write_text("\n".join([*lines, result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(bad))
