"""Builds one experimental runtime and compares multi-core JIT playback with 1, 2, 4 and 8 threads, with interleaved runs.
--versions exp=directory uses an existing build instead (the directory has corerun)"""
import argparse, collections, ctypes, hashlib, glob, json, os, pathlib, platform, random, re, shutil, statistics as st, subprocess, sys, threading, time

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


# none: without a profile. t1: playback with one thread, as today. The others: more threads. DOTNET_ numbers are hexadecimal
MODES = {"t1": {"DOTNET_MultiCoreJitThreads": "1"}, "none": {}, **{f"t{n}": {"DOTNET_MultiCoreJitThreads": str(n)} for n in (2, 4, 8)}}
if a.versions:
    build_directory = pathlib.Path(a.versions[0].split("=", 1)[-1]).resolve()
else:
    command("git", "apply", here / "pr.diff")
    build_directory = build("new")
    command("git", "checkout", "-q", "--", "src/coreclr")
versions = {name: build_directory for name in MODES}
SETTINGS = MODES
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
    settings = dict(settings)
    """Wall and CPU time in ms, and the output"""
    global count
    root = versions[version]
    libraries = str(root) if MAC else framework
    log = work / "output.txt"
    with open(log, "w") as f:
        limit = settings.pop("limit", 120)
        start = time.perf_counter()
        process = subprocess.Popen([str(root / ("corerun.exe" if WINDOWS else "corerun")), *map(str, arguments)], cwd=work,
                                   env={**clean, "CORE_LIBRARIES": libraries, **SETTINGS[version], **settings}, stdout=f, stderr=subprocess.STDOUT)
        stop = threading.Timer(limit, process.kill)
        stop.start()
        if WINDOWS:
            process.wait()
        else:
            _, status, process.usage = os.wait4(process.pid, 0)
            process.returncode = os.WEXITSTATUS(status) if os.WIFEXITED(status) else -os.WTERMSIG(status)
        wall = (time.perf_counter() - start) * 1000
        stop.cancel()
    count += 1
    text = log.read_text(errors="replace")
    if process.returncode:
        bad.append(f"{version} {pathlib.Path(str(arguments[0])).stem}: {process.returncode}" + (" (stopped after the time limit)" if wall > limit * 1000 else ""))
        print("FAILED", version, arguments[0], process.returncode, text[-600:], flush=True)
    return wall, cpu_time(process), text


def interleaved(names, rounds):
    """Every round starts with a different version, and the direction changes"""
    for i in range(max(1, round(rounds * a.scale))):
        order = names[i % len(names):] + names[:i % len(names)]
        yield from (order if i // len(names) % 2 == 0 else order[::-1])


def change(value, first):
    return f"{(value / first - 1) * 100:+.1f}%" if first else ""


everything = list(versions)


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


references = [f for f in glob.glob(framework + "/*.dll") if pathlib.Path(f).name.startswith(("System", "Microsoft.CSharp", "netstandard", "mscorlib")) and "Native" not in f]
csc = [sdk / "Roslyn/bincore/csc.dll", "-noconfig", "-nologo", "-optimize+", "-unsafe", "-nowarn:CS0649", *["-r:" + f for f in references]]
(work / "Many.cs").write_text(subprocess.run([sys.executable, str(here / "gen.py"), "600"], capture_output=True, text=True, check=True).stdout)
(work / "Small.cs").write_text("using System; class Small { static void Main() { Console.WriteLine(string.Join(',', new[] { 1, 2, 3 })); } }")
for f, source in (("Many", work), ("RunCsc", here), ("McjLoadContexts", here), ("McjInMemoryAssembly", here)):
    run("none", [*csc, f"-out:{f}.dll", source / f"{f}.cs"])
if bad:
    sys.exit("RESULT: the programs were not compiled")


def processors(count):
    """Limits this process and the ones that it starts to the first processors"""
    if MAC:
        return
    if WINDOWS:
        kernel = ctypes.windll.kernel32
        if not kernel.SetProcessAffinityMask(ctypes.c_void_p(-1), ctypes.c_size_t((1 << count) - 1)):
            raise OSError("SetProcessAffinityMask failed")
    else:
        os.sched_setaffinity(0, range(count))


cscarguments = ["RunCsc.dll", None, sdk / "Roslyn/bincore/csc.dll", "-noconfig", "-nologo", "-optimize+", *["-r:" + f for f in references], "-out:Small.dll", "Small.cs"]
PROGRAMS = {"generated program, 8,400 methods": (["Many.dll", None], {}), "C# compiler without ReadyToRun code": (cscarguments, {"DOTNET_ReadyToRun": "0", "DOTNET_TieredPGO": "0"}),
            "C# compiler with ReadyToRun code": (cscarguments, {})}
sums = collections.defaultdict(set)


def measure(version, program, profile, extra={}):
    """time in the program, JIT time of the main thread, of all threads, methods of the main thread, wall, CPU"""
    arguments, settings = PROGRAMS[program]
    copy = "-"
    if version != "none":
        copy = work / "run.mcj"
        shutil.copyfile(profile, copy)
    wall, cpu, text = run(version, [copy if x is None else x for x in arguments], {**settings, **extra})
    words = text.split()
    try:
        sums[program].add(words[0])
        return [float(w) for w in words[1:5]] + [wall, cpu]
    except (ValueError, IndexError):
        bad.append(f"{version} {program}: unexpected output")
        return None


total = os.cpu_count()
COLUMNS = ("time in the program", "JIT time of the main thread", "JIT time of all threads", "methods compiled by the main thread", "wall time", "CPU time")
for cpus in ([total, 2] if total > 2 else [total]):
    processors(cpus)
    for program in PROGRAMS:
        profile = work / f"profile-{cpus}-{list(PROGRAMS).index(program)}.mcj"
        arguments, settings = PROGRAMS[program]
        run("t1", [profile if x is None else x for x in arguments], settings)
        if not profile.exists():
            bad.append(f"no profile for {program}")
            continue
        values = paired(everything, 15, lambda n: measure(n, program, profile))
        done = [i for i in range(len(values["t1"])) if all(values[n][i] for n in everything)]
        if not done:
            continue
        print("pairs:", cpus, program, json.dumps(values), flush=True)
        show(f"\n**{program}, {cpus} processors, {len(done)} rounds, profile of {profile.stat().st_size:,} bytes.** Median, and the median of the paired changes against t1 with their range\n")
        show("| | t1 (as today) | " + " | ".join(f"{n} | change" for n in everything[1:]) + " |\n|" + "---|" * (2 * len(everything)))
        for k, title in enumerate(COLUMNS):
            m = {n: [values[n][i][k] for i in done] for n in everything}
            show(f"| {title} | {st.median(m['t1']):.4g} | " + " | ".join(f"{st.median(m[n]):.4g} | {spread(m[n], m['t1'])}" for n in everything[1:]) + " |")
processors(total)

# Hangs and wrong results: many collections during playback, and the two tests of the open pull requests
profile = work / f"profile-{total}-0.mcj"
before = len(bad)
for cpus in ([total, 2] if total > 2 else [total]):
    processors(cpus)
    for i in range(max(1, round(40 * a.scale))):
        for n in ("t1", "t4", "t8"):
            measure(n, "generated program, 8,400 methods", profile, {"DOTNET_GCgen0size": "40000", "limit": 60})
processors(total)
show(f"\nMany collections during playback: {len(bad) - before} problems")
for f in ("McjLoadContexts", "McjInMemoryAssembly"):
    for n in ("t1", "t2", "t4", "t8"):
        x = subprocess.run([str(versions[n] / ("corerun.exe" if WINDOWS else "corerun")), f"{f}.dll"], cwd=work, capture_output=True, text=True, errors="replace",
                           env={**clean, "CORE_LIBRARIES": str(versions[n]) if MAC else framework, "CORE_ROOT": str(versions[n]), **SETTINGS[n]}, timeout=600)
        count += 1
        show(f"{f} {n}: exit code {x.returncode}")
        if x.returncode != 100:
            bad.append(f"{f} {n}: {x.returncode}")
            print((x.stdout + x.stderr)[-3000:], flush=True)
bad += [f"different results: {k} {v}" for k, v in sums.items() if len(v) != 1]

result = f"RESULT: all {count} runs ended normally" if not bad else f"RESULT: {len(bad)} problems in {count} runs: " + ", ".join(bad[:10])
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(bad))
