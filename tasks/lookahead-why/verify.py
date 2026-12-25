"""Compares programs without and with background threads that compile callees ahead of their first call, and shows where the time goes"""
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
PROGRAMS = {
    "hello world": ([str(work / "hello.dll")], {}),
    "MSBuild -version": ([os.path.join(sdk, "MSBuild.dll"), "-version", "-nologo"], {}),
    "C# compiler": (compiler, {}),
    "C# compiler, only the framework is precompiled": (compiler, {"DOTNET_ReadyToRunExcludeList": "csc;Microsoft.CodeAnalysis;Microsoft.CodeAnalysis.CSharp"}),
    "C# compiler, no precompiled code": (compiler, {"DOTNET_ReadyToRun": "0"}),
}


def mode(threads, **settings):
    return {"DOTNET_LookaheadJit": str(threads), **{f"DOTNET_LookaheadJit{k}": f"{v:x}" for k, v in settings.items()}}


NO_WX = {"DOTNET_EnableWriteXorExecute": "0"}
BASIC = {"off": {}, "1 thread": mode(1), "2 threads": mode(2)}
MODES = {
    "hello world": BASIC,
    "MSBuild -version": BASIC,
    # The old behavior is slower here. Which part of it costs the time?
    "C# compiler": {**BASIC, "1 thread, all callers": mode(1, R2R=1), "2 threads, all callers": mode(2, R2R=1), "2 threads, all callers, no wait": mode(2, R2R=1, Wait=0),
                    "2 threads, all callers, wait 2 ms": mode(2, R2R=1, Wait=2000), "2 threads, all callers, spin": mode(2, R2R=1, Spin=300),
                    "off, no W^X": NO_WX, "2 threads, all callers, no W^X": {**mode(2, R2R=1), **NO_WX}},
    "C# compiler, only the framework is precompiled": {**BASIC, "3 threads": mode(3), "2 threads, all callers": mode(2, R2R=1), "2 threads, no wait": mode(2, Wait=0), "2 threads, wait 2 ms": mode(2, Wait=2000),
                    "2 threads, spin": mode(2, Spin=300), "2 threads, distance 1": mode(2, Depth=1), "off, no W^X": NO_WX, "2 threads, no W^X": {**mode(2), **NO_WX}},
    "C# compiler, no precompiled code": BASIC,
}


def cpu_time(process):
    """User and kernel time in ms, after the process ended"""
    if WINDOWS:
        times = [ctypes.c_ulonglong() for _ in range(4)]
        ctypes.windll.kernel32.GetProcessTimes(ctypes.c_void_p(int(process._handle)), *map(ctypes.byref, times))
        return (times[2].value + times[3].value) / 1e4
    return (process.usage.ru_utime + process.usage.ru_stime) * 1000


def run(arguments, settings):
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
lines = [f"{os.cpu_count()} CPUs, medians of {a.rounds} runs", ""]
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
