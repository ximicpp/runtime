"""Compares the wall and CPU time of small and precompiled programs without and with background threads that compile callees ahead of their first call"""
import argparse, ctypes, glob, os, pathlib, platform, statistics, subprocess, sys, time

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
PROGRAMS = {
    "hello world": ([str(work / "hello.dll")], {}),
    "MSBuild -version": ([os.path.join(sdk, "MSBuild.dll"), "-version", "-nologo"], {}),
    "C# compiler": ([*csc, f"-out:{work / 'x.dll'}", str(source)], {}),
    "C# compiler, no precompiled code": ([*csc, f"-out:{work / 'x.dll'}", str(source)], {"DOTNET_ReadyToRun": "0"}),
}
MODES = {"off": {}}
for threads in (1, 2, 4):
    MODES[f"{threads} threads"] = {"DOTNET_LookaheadJit": str(threads), "DOTNET_LookaheadJitDepth": "2"}
MODES["2 threads, no limit"] = {"DOTNET_LookaheadJit": "2", "DOTNET_LookaheadJitDepth": "8"}


def cpu_time(process):
    """User and kernel time in ms, after the process ended"""
    if WINDOWS:
        times = [ctypes.c_ulonglong() for _ in range(4)]
        ctypes.windll.kernel32.GetProcessTimes(ctypes.c_void_p(int(process._handle)), *map(ctypes.byref, times))
        return (times[2].value + times[3].value) / 1e4
    return (process.usage.ru_utime + process.usage.ru_stime) * 1000


def run(arguments, settings):
    start = time.perf_counter()
    process = subprocess.Popen([str(corerun), *arguments], env={**base, **settings}, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
    if WINDOWS:
        process.wait()
    else:
        _, status, process.usage = os.wait4(process.pid, 0)
        process.returncode = os.waitstatus_to_exitcode(status)
    wall = (time.perf_counter() - start) * 1000
    return process.returncode, wall, cpu_time(process)


code = run([*csc, f"-out:{work / 'hello.dll'}", str(work / "hello.cs")], {})[0]
bad, count = ([] if code == 0 else [f"build of hello world: {code}"]), 0
lines = [f"{os.cpu_count()} CPUs, medians of {a.rounds} runs", "", "| program | mode | wall | | CPU | |", "|---|---|---|---|---|---|"]
for program, (arguments, settings) in PROGRAMS.items():
    values = {mode: [] for mode in MODES}
    order = list(MODES)
    for i in range(a.rounds + 1):
        for mode in order[i % len(order):] + order[:i % len(order)]:
            code, wall, cpu = run(arguments, {**settings, **MODES[mode]})
            count += 1
            if code:
                bad.append(f"{program}/{mode}: {code}")
            if i:  # the first round reads the files from the disk
                values[mode].append((wall, cpu))
    first = [statistics.median(v[k] for v in values["off"]) for k in (0, 1)]
    for mode, v in values.items():
        m = [statistics.median(x[k] for x in v) for k in (0, 1)]
        lines.append(f"| {program} | {mode} | {m[0]:.0f} ms | {m[0] / first[0] - 1:+.0%} | {m[1]:.0f} ms | {m[1] / first[1] - 1:+.0%} |")
        print(lines[-1], flush=True)
result = f"RESULT: all {count} checks pass" if not bad else f"RESULT: {len(bad)} of {count} checks fail: " + ", ".join(bad[:10])
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(bad))
