"""Compares programs without and with background threads that compile likely callees ahead of their first call, with different limits, and on one or two physical cores"""
import argparse, collections, ctypes, glob, os, pathlib, platform, re, statistics, subprocess, sys, time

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
references = ["-r:" + f for f in glob.glob(framework + "/System*.dll") if "Native" not in f]
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base["CORE_LIBRARIES"] = framework
(work / "hello.cs").write_text('System.Console.WriteLine("Hello");')
source = pathlib.Path(__file__).with_name("Source.cs")
csc = [os.path.join(sdk, "Roslyn", "bincore", "csc.dll"), "-nologo", *references]
compiler = [*csc, f"-out:{work / 'x.dll'}", str(source)]
FRAMEWORK_ONLY = {"DOTNET_ReadyToRunExcludeList": "csc;Microsoft.CodeAnalysis;Microsoft.CodeAnalysis.CSharp"}
PROGRAMS = {
    "hello world": ([str(work / "hello.dll")], {}),
    "C# compiler": (compiler, {}),
    "C# compiler, only the framework is precompiled": (compiler, FRAMEWORK_ONLY),
    "C# compiler, no precompiled code": (compiler, {"DOTNET_ReadyToRun": "0"}),
}


def mode(threads, **settings):
    return {"DOTNET_LookaheadJit": str(threads), **{f"DOTNET_LookaheadJit{k}": f"{v:x}" for k, v in settings.items()}}


OLD = dict(Costs=0x88888, Depth=16, Batch=1, Large=0)  # all callees up to 2 calls ahead, one wake-up for each
SAVING = {}  # the default
MIDDLE = dict(Depth=18, Large=64)
SHORT = {"off": {}, "1 thread, all callees": mode(1, **OLD), "1 thread, saving": mode(1, **SAVING), "1 thread, middle": mode(1, **MIDDLE)}
MODES = {
    "hello world": {"off": {}, "1 thread, saving": mode(1, **SAVING)},
    "C# compiler": {"off": {}, "1 thread, saving": mode(1, **SAVING)},
    "C# compiler, only the framework is precompiled": {**SHORT, "2 threads, all callees": mode(2, **OLD), "2 threads, saving": mode(2, **SAVING), "2 threads, middle": mode(2, **MIDDLE),
        "off, CPUs 0 and 1": {"cpus": 0b0011}, "1 thread, all callees, CPUs 0 and 1": {**mode(1, **OLD), "cpus": 0b0011}, "1 thread, saving, CPUs 0 and 1": {**mode(1, **SAVING), "cpus": 0b0011},
        "off, CPUs 0 and 2": {"cpus": 0b0101}, "1 thread, all callees, CPUs 0 and 2": {**mode(1, **OLD), "cpus": 0b0101}, "1 thread, saving, CPUs 0 and 2": {**mode(1, **SAVING), "cpus": 0b0101}},
    "C# compiler, no precompiled code": SHORT,
}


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
    process = subprocess.Popen([str(corerun), *arguments], env={**base, "DOTNET_LookaheadJitLog": "1", **settings}, stdout=subprocess.DEVNULL, stderr=open(work / "stderr.txt", "wb"))
    if WINDOWS:
        process.wait()
    else:
        _, status, process.usage = os.wait4(process.pid, 0)
        process.returncode = os.waitstatus_to_exitcode(status)
    wall = (time.perf_counter() - start) * 1000
    counters, text = {}, (work / "stderr.txt").read_text(errors="replace")
    for name, value in re.findall(r"(used|unused|gave up) (\d+)", text):
        counters[name] = float(value)
    for name, count, ms in re.findall(r"(app jit|own jit|wait|wake|add|tier 1) (\d+) / ([\d.]+) ms", text):
        counters[name + " n"], counters[name + " ms"] = float(count), float(ms)
    return process.returncode, wall, cpu_time(process), counters


code = run([*csc, f"-out:{work / 'hello.dll'}", str(work / "hello.cs")], {})[0]
bad, count = ([] if code == 0 else [f"build of hello world: {code}"]), 0
COLUMNS = ["app jit n", "app jit ms", "own jit n", "own jit ms", "used", "unused", "wait n", "wait ms", "gave up", "wake n", "wake ms", "add ms", "tier 1 n", "tier 1 ms"]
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
