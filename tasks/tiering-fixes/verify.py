"""Builds the runtime without and with each of the changes in this directory, and compares their speed with interleaved runs.
The environment settings of CONFIGS select the variants of a change. --versions name=directory ... uses existing builds instead"""
import argparse, ctypes, glob, os, pathlib, platform, shutil, statistics as st, subprocess, sys, time
import generate

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--versions", nargs="*")
p.add_argument("--scale", type=float, default=1, help="less than 1: fewer runs")
a = p.parse_args()
WINDOWS, MAC = os.name == "nt", sys.platform == "darwin"
arch = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
system = "windows" if WINDOWS else "linux"
here = pathlib.Path(__file__).resolve().parent
repo, out = pathlib.Path(a.repo).resolve(), pathlib.Path(a.out).resolve() / a.phase
work = out / "work"
work.mkdir(parents=True)
framework = glob.glob(str(repo / ".dotnet/shared/Microsoft.NETCore.App/*"))[-1]
sdk = pathlib.Path(glob.glob(str(repo / ".dotnet/sdk/*"))[-1])
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
bad, count, lines, records = [], 0, [f"{os.cpu_count()} CPUs, {platform.platform()}, {arch}", ""], []


def show(line):
    """Writes the summary after every line, so that there is one if the job runs out of time"""
    lines.append(line)
    print(line, flush=True)
    (out / "summary.md").write_text("\n".join(lines) + "\n", encoding="utf-8")


# --- versions of the runtime
def command(*c, cwd=repo):
    print(">", *c, flush=True)
    subprocess.run([str(x) for x in c], cwd=cwd, check=True)


def build(name):
    objects = repo / f"artifacts/obj/coreclr/{system}.{arch}.Release"
    if WINDOWS:
        script = work / "build.cmd"
        script.write_text(f'call "{repo}\\eng\\native\\init-vs-env.cmd" {arch}\nninja -C "{objects}" coreclr\nexit /b %ERRORLEVEL%\n')
        command("cmd", "/d", "/c", script)
    else:
        command("ninja", "-C", objects, "coreclr")
    target = work / "versions" / name
    target.mkdir(parents=True)
    product = repo / f"artifacts/bin/coreclr/{system}.{arch}.Release"
    for f in product.iterdir():
        if f.is_file() and f.suffix.lower() in (".dll", ".so", ".exe", ".dat", ""):
            shutil.copy2(f, target / f.name)
    library = "coreclr.dll" if WINDOWS else "libcoreclr.so"
    shutil.copy2(objects / "dlls/mscoree/coreclr" / library, target / library)
    return target


if a.versions:
    versions = {k: pathlib.Path(v).resolve() for k, v in (x.split("=", 1) for x in a.versions)}
else:
    versions = {"main": build("main")}
    for change in ("osr", "delay", "queue"):
        command("git", "apply", here / f"{change}.diff")
        versions[change] = build(change)
        command("git", "checkout", "-q", "--", "src/coreclr")
sizes = {n: (next(d.glob("*coreclr.[ds]*")).stat().st_size) for n, d in versions.items()}
print("runtime library sizes:", sizes, flush=True)


# --- runs
def cpu_time(process):
    if WINDOWS:
        times = [ctypes.c_ulonglong() for _ in range(4)]
        ctypes.windll.kernel32.GetProcessTimes(ctypes.c_void_p(int(process._handle)), *map(ctypes.byref, times))
        return (times[2].value + times[3].value) / 1e4
    return (process.usage.ru_utime + process.usage.ru_stime) * 1000


def run(version, arguments, settings={}):
    """Wall and CPU time in ms, and the output"""
    global count
    root = versions[version]
    libraries = str(root) if MAC else framework
    log = work / "output.txt"
    with open(log, "w") as f:
        start = time.perf_counter()
        process = subprocess.Popen([str(root / ("corerun.exe" if WINDOWS else "corerun")), *map(str, arguments)], cwd=work,
                                   env={**clean, "CORE_LIBRARIES": libraries, **settings}, stdout=f, stderr=subprocess.STDOUT)
        if WINDOWS:
            process.wait()
        else:
            _, status, process.usage = os.wait4(process.pid, 0)
            process.returncode = os.WEXITSTATUS(status) if os.WIFEXITED(status) else -os.WTERMSIG(status)
        wall = (time.perf_counter() - start) * 1000
    count += 1
    text = log.read_text(errors="replace")
    if process.returncode:
        bad.append(f"{version} {pathlib.Path(str(arguments[0])).stem}: {process.returncode}")
        print("FAILED", version, arguments[0], process.returncode, text[-600:], flush=True)
    return wall, cpu_time(process), text


def interleaved(names, rounds):
    """Every round starts with a different version, and the direction changes"""
    for i in range(max(1, round(rounds * a.scale))):
        order = names[i % len(names):] + names[:i % len(names)]
        yield from (order if i // len(names) % 2 == 0 else order[::-1])


def change(value, first):
    return f"{(value / first - 1) * 100:+.1f}%" if first else ""


references = [f for f in glob.glob(framework + "/*.dll") if pathlib.Path(f).name.startswith(("System", "Microsoft.CSharp", "netstandard", "mscorlib")) and "Native" not in f]
generate.write(work)
(work / "Hello.cs").write_text('System.Console.WriteLine("Hello");')
csc = [sdk / "Roslyn/bincore/csc.dll", "-noconfig", "-nologo", "-unsafe", "-optimize+", "-langversion:preview", "-nowarn:CS0649,CS0169", *["-r:" + f for f in references]]
for dll, sources in {"Hello": ["Hello.cs"], "Mix": [here / "Mix.cs"], "Once": [here / "Once.cs"], "Loops": ["Loops.cs"], "Trickle": [here / "Trickle.cs", "Cold.cs", "Hot.cs"]}.items():
    run("main", [*csc, f"-out:{dll}.dll", *sources])
if bad:
    sys.exit("RESULT: the programs were not compiled")
fsc = [sdk / "FSharp/fsc.dll", "--noframework", "--nologo", "--targetprofile:netcore", "--target:library", "--optimize+", "--nowarn:3370", *["-r:" + f for f in references],
       f"-r:{sdk / 'FSharp/FSharp.Core.dll'}", "-o:f.dll"]
library = [*csc, "-t:library", "-out:c.dll"]
IL_ONLY = {"DOTNET_ReadyToRunExcludeList": "Microsoft.CodeAnalysis;Microsoft.CodeAnalysis.CSharp;csc"}
everything = list(versions)

for v in everything:
    run(v, ["Hello.dll"])  # reads the files from the disk

CONFIGS = {
    "main": ("main", {}),
    "delay, submitted": ("delay", {"DOTNET_TC_DelayHold": "0"}),
    "delay, new": ("delay", {"DOTNET_TC_DelayHold": "2"}),
    "delay, new, 20 periods": ("delay", {"DOTNET_TC_DelayHold": "2", "DOTNET_TC_DelayPeriodLimit": "14"}),
    "delay, simpler": ("delay", {"DOTNET_TC_DelayHold": "3"}),
    "osr, submitted": ("osr", {"DOTNET_OSR_TakeBackMs": "FFFFFFFF"}),
    "osr, 50 ms": ("osr", {"DOTNET_OSR_TakeBackMs": "32"}),
    "osr, 20 ms": ("osr", {"DOTNET_OSR_TakeBackMs": "14"}),
    "osr, 5 ms": ("osr", {"DOTNET_OSR_TakeBackMs": "5"}),
    "queue": ("queue", {}),
}
CONFIGS = {k: v for k, v in CONFIGS.items() if v[0] in versions}
DELAY = [n for n in CONFIGS if n.startswith(("main", "delay"))]
OSR = [n for n in CONFIGS if n.startswith(("main", "osr"))]
TIERING = [n for n in CONFIGS if not n.startswith("osr")]


def start(config, arguments, settings={}, cpus=0):
    version, own = CONFIGS[config]
    if cpus:
        os.sched_setaffinity(0, range(cpus))  # inherited by the program
    try:
        return run(version, arguments, {**own, **settings})
    finally:
        if cpus:
            os.sched_setaffinity(0, range(os.cpu_count()))


# 1. hot code while new methods are called at a steady rate
show("\n| new methods per second | version | hot code after 4 s | full speed reached after |\n|---|---|---|---|")
fast = None
for rate in (5, 20, 200):
    values = {n: [] for n in DELAY}
    for n in interleaved(DELAY, 2):
        text = start(n, ["Trickle.dll", rate, 5], {"STEADY": str(fast)} if fast else {})[2]
        f = dict(x.split("=", 1) for x in text.split() if "=" in x)
        values[n].append((float(f.get("4s", 0)), float(f.get("fast_after", -1))))
    if fast is None:  # with 5 methods per second, all reach the full speed
        fast = min(st.median(x[0] for x in v) for v in values.values())
    for n, v in values.items():
        after = st.median(x[1] for x in v)
        show(f"| {rate} | {n} | {st.median(x[0] for x in v):.2f} ms | {'never' if after < 0 else f'{after / 1000:.1f} s'} |")

# 2. on-stack replacement
calls = {}
for n in interleaved(OSR, 5):
    for i, line in enumerate(start(n, ["Loops.dll"])[2].splitlines()):
        x = line.split()
        calls.setdefault((n, int(x[0])), {}).setdefault(i, []).append([float(y) for y in x[1:]])
show("\n| statements in the loop body | version | usual tier 0 call | longest call after the first |\n|---|---|---|---|")
for size in (10, 40, 120, 300):
    for n in OSR:
        runs = [r for method in calls[n, size].values() for r in method]
        show(f"| {size} | {n} | {st.median(r[1] for r in runs):.2f} ms | {st.median(max(r[1:]) for r in runs):.2f} ms |")


def table(title, names, cases, rounds, arguments, settings=lambda n: {}, cpus=0):
    show(f"\n| {title} | " + " | ".join(names) + " |\n|" + "---|" * (len(names) + 1))
    for case in cases:
        values = {n: [] for n in names}
        for n in interleaved(names, rounds):
            values[n].append(float(start(n, arguments(case), settings(n), cpus)[2].split()[0]))
        m = [st.median(values[n]) for n in names]
        show(f"| {case} | " + " | ".join(f"{x:.2f} ms" + (f" ({change(x, m[0])})" if x != m[0] else "") for x in m) + " |")


CONFIGS["main, later profile"] = ("main", {"DOTNET_OSR_HitLimit": "C"})  # OSR after 12,000 iterations instead of 10,000
once = ["main", "main, later profile", *OSR[1:]]
for limit, share in ((0.5, "50%"), (0.25, "75%")):
    table(f"one call, the branch is taken {share} of the time, iterations", once, (20000, 200000, 2000000, 50000000), 10, lambda n: ["Once.dll", n, limit])
table("16 threads with different methods, calls each", OSR, (5, 20, 100, 500), 8, lambda n: ["Loops.dll", "par", n])
LINUX = sys.platform == "linux"
if LINUX:
    table("2 CPUs, 16 threads with different methods, calls each", OSR, (20, 500), 5, lambda n: ["Loops.dll", "par", n], cpus=2)

# 3. requests of a server-like loop
for threads, rounds, cpus in ((1, 4, 0), (4, 4, 0), *([(1, 3, 1), (4, 3, 2)] if LINUX else [])):
    values = {n: [] for n in TIERING}
    for n in interleaved(TIERING, rounds):
        x = [int(y) for y in start(n, ["Mix.dll", 8, threads], cpus=cpus)[2].split()]
        values[n].append([sum(x[:4]), sum(x[:8]), sum(x[:16]), sum(x[-8:]) / 2] if len(x) == 32 else [0] * 4)
    show(f"\n| requests, {threads} threads{f', {cpus} CPUs' if cpus else ''} | first second | | first 2 s | | first 4 s | | steady, per second | |\n|---|---|---|---|---|---|---|---|---|")
    base = [st.median(x[k] for x in values["main"]) for k in range(4)]
    for n, v in values.items():
        m = [st.median(x[k] for x in v) for k in range(4)]
        show(f"| {n} | " + " | ".join(f"{m[k]:.0f} | {change(m[k], base[k])}" for k in range(4)) + " |")

# 4. compilers
large = [*library, "Hot.cs", "Cold.cs", *[f"Large{i}.cs" for i in range(6)]]
PROGRAMS = [  # name, arguments, settings, rounds, CPUs
    ("csc, larger project", large, {}, 8, 0),
    ("fsc, small file", [*fsc, "Small.fs"], {}, 10, 0),
    ("fsc, generated file with 110 modules", [*fsc, "Large.fs"], {}, 4, 0),
    ("csc without its precompiled code, larger project", large, IL_ONLY, 3, 0),
    *([("2 CPUs: csc, larger project", large, {}, 4, 2), ("2 CPUs: fsc, small file", [*fsc, "Small.fs"], {}, 6, 2), ("1 CPU: fsc, small file", [*fsc, "Small.fs"], {}, 5, 1)] if LINUX else []),
]
show("\n| program | version | runs | wall | | range | CPU | |\n|---|---|---|---|---|---|---|---|")
for program, arguments, settings, rounds, cpus in PROGRAMS:
    values = {n: [] for n in TIERING}
    for n in interleaved(TIERING, rounds):
        values[n].append(start(n, arguments, settings, cpus)[:2])
    base = [st.median(x[k] for x in values["main"]) for k in (0, 1)]
    for n, v in values.items():
        m = [st.median(x[k] for x in v) for k in (0, 1)]
        walls = [x[0] for x in v]
        show(f"| {program} | {n} | {len(v)} | {m[0]:.0f} ms | {change(m[0], base[0])} | {min(walls):.0f}-{max(walls):.0f} | {m[1]:.0f} ms | {change(m[1], base[1])} |")

result = f"RESULT: all {count} runs ended normally" if not bad else f"RESULT: {len(bad)} of {count} runs failed: " + ", ".join(bad[:10])
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(bad))
