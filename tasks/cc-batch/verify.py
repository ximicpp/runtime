"""Builds the runtime without and with the change in this directory (the lock is released for waiting threads while call counters are installed), and compares frame times and speed with interleaved runs.
--versions name=directory ... uses existing builds instead (each directory has corerun)"""
import argparse, ctypes, glob, json, os, pathlib, platform, random, shutil, statistics as st, subprocess, sys, time
import frames, generate, rest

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
    for name in ("batches",):
        command("git", "apply", here / f"{name}.diff")
        versions[name] = build(name)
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
frames.write(work)
rest.write(work)
(work / "Hello.cs").write_text('System.Console.WriteLine("Hello");')
csc = [sdk / "Roslyn/bincore/csc.dll", "-noconfig", "-nologo", "-unsafe", "-optimize+", "-langversion:preview", "-nowarn:CS0649,CS0169", *["-r:" + f for f in references]]
for dll, sources in {"Hello": ["Hello.cs"], "Mix": [here / "Mix.cs"], "Frames": ["Frames.cs"], "Rest": ["Rest.cs"]}.items():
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


def spread(new, old):
    """Median of the paired changes and their range"""
    d = [(y / x - 1) * 100 for x, y in zip(old, new) if x > 0]
    return f"{st.median(d):+.1f}% ({min(d):+.1f} to {max(d):+.1f})" if d else ""


def paired(names, rounds, measure):
    """{name: [value of each round]}"""
    values = {n: [] for n in names}
    for n in interleaved(names, rounds):
        values[n].append(measure(n))
    return values


# 1. frame times: the frame in which call counting begins
FRAMES = {"60 frames/s": (["Frames.dll", 240, 60], {}), "60 frames/s, delay of 300 ms": (["Frames.dll", 240, 60], {"DOTNET_TC_CallCountingDelayMs": "12C"})}


def frame_numbers(version, program):
    arguments, settings = FRAMES[program]
    text = run(version, arguments, settings)[2].splitlines()
    if len(text) != arguments[1] + 1:
        return None
    x = [(float(t), int(c)) for t, c in (y.split() for y in text[1:])]
    late = [t for t, _ in x[-40:]]
    normal = st.median(late)
    quiet = sorted((t for t, c in x[2:] if c == 0), reverse=True)  # frames without compilations on the main thread
    steady = next((i for i in range(len(x)) if st.median(t for t, _ in x[i:i + 10]) < 1.2 * normal), len(x))
    sums.add(text[0])
    return {"slowest frame without a compilation, ms": quiet[0], "second slowest, ms": quiet[1], "fifth slowest, ms": quiet[4], "its number": next(i for i, (t, c) in enumerate(x) if i > 1 and c == 0 and t == quiet[0]),
            "time of all frames, ms": sum(t for t, _ in x), "steady after frame": steady, "steady frame, ms": normal}


sums = set()
for program in FRAMES:
    values = paired(everything, 20, lambda n: frame_numbers(n, program))
    rounds = [i for i in range(len(values["main"])) if all(values[n][i] for n in everything)]
    if not rounds:
        bad.append(f"no frame times: {program}")
        continue
    print("pairs:", program, json.dumps({n: [values[n][i] for i in rounds] for n in everything}), flush=True)
    show(f"\n| {program}, {len(rounds)} rounds | " + " | ".join(f"{n}, median and range" for n in everything) + " | change, range |\n|" + "---|" * (2 + len(everything)))
    for k in values["main"][rounds[0]]:
        m = {n: [values[n][i][k] for i in rounds] for n in everything}
        show(f"| {k} | " + " | ".join(f"{st.median(m[n]):.4g} ({min(m[n]):.4g} to {max(m[n]):.4g})" for n in everything) + f" | {spread(m[everything[-1]], m['main'])} |")
if len(sums) != 1:
    bad.append(f"different results: {sums}")

# 2. 4000 methods wait for call counting while a new method is called every 200 ms: time until they are at tier 1
show("\n| ms until 4000 methods are at tier 1, a new method every 200 ms | main | change, range |\n|---|---|---|")
for busy in (0, 2 * os.cpu_count()):
    def until_tier1(version):
        text = run(version, ["Rest.dll", 200, busy, 60], {"DOTNET_TieredPGO": "0"})[2].split()
        return float(text[1]) if len(text) == 4 and float(text[1]) > 0 else 60000.0
    v = paired(everything, 14, until_tier1)
    print("pairs: rest", busy, json.dumps(v), flush=True)
    show(f"| {busy} busy threads | {st.median(v['main']):.0f} ({min(v['main']):.0f} to {max(v['main']):.0f}) | {spread(v[everything[-1]], v['main'])} |")

# 3. whole programs
large = [*library, "Hot.cs", "Cold.cs", *[f"Large{i}.cs" for i in range(6)]]
PROGRAMS = {"Hello world": (["Hello.dll"], {}, 20), "csc, one small file": ([*library, "Hello.cs", "-t:exe"], {}, 12), "csc, larger project": (large, {}, 12), "csc without its precompiled code, larger project": (large, IL_ONLY, 6)}
show("\n| program | runs of each | main, wall ms | change, range | main, CPU ms | change, range |\n|---|---|---|---|---|---|")
for program, (arguments, settings, rounds) in PROGRAMS.items():
    v = paired(everything, rounds, lambda n: run(n, arguments, settings)[:2])
    m = {n: [[x[j] for x in v[n]] for j in (0, 1)] for n in everything}
    show(f"| {program} | {len(v['main'])} | " + " | ".join(f"{st.median(m['main'][j]):.0f} | {spread(m[everything[-1]][j], m['main'][j])}" for j in (0, 1)) + " |")

result = f"RESULT: all {count} runs ended normally" if not bad else f"RESULT: {len(bad)} of {count} runs failed: " + ", ".join(bad[:10])
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(bad))
