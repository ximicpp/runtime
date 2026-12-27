"""Builds one experimental runtime and compares synchronous with background compilation of OSR methods, with interleaved runs.
--versions exp=directory uses an existing build instead (the directory has corerun)"""
import argparse, collections, ctypes, hashlib, glob, json, os, pathlib, platform, random, re, shutil, statistics as st, subprocess, sys, time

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


# main: every OSR method is compiled by the thread that triggers it. new: the clean version of the PR. DOTNET_ numbers are hexadecimal
MODES = {"main": {"DOTNET_OSR_BackgroundCompilation": "0"}, "new": {"DOTNET_OSR_BackgroundCompilation": "1"}}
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
    """Wall and CPU time in ms, and the output"""
    global count
    root = versions[version]
    libraries = str(root) if MAC else framework
    log = work / "output.txt"
    with open(log, "w") as f:
        start = time.perf_counter()
        process = subprocess.Popen([str(root / ("corerun.exe" if WINDOWS else "corerun")), *map(str, arguments)], cwd=work,
                                   env={**clean, "CORE_LIBRARIES": libraries, **SETTINGS[version], **settings}, stdout=f, stderr=subprocess.STDOUT)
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
for f in ("LoopsTotal", "Once"):
    run("main", [*csc, f"-out:{f}.dll", here / f"{f}.cs"])
if bad:
    sys.exit("RESULT: the programs were not compiled")


def table(title, rounds, cases):
    """cases: name -> function(version) that returns a time in ms"""
    show(f"\n| {title}, {max(1, round(rounds * a.scale))} rounds | main, range | " + " | ".join(f"{n} | change, range" for n in everything[1:]) + " |\n|" + "---|" * (2 * len(everything)))
    for name, measure in cases.items():
        values = paired(everything, rounds, measure)
        done = [i for i in range(len(values["main"])) if all(values[n][i] is not None for n in everything)]
        if not done:
            continue
        m = {n: [values[n][i] for i in done] for n in everything}
        print("pairs:", title, name, json.dumps(m), flush=True)
        show(f"| {name} | {st.median(m['main']):.4g} ({min(m['main']):.4g} to {max(m['main']):.4g}) | " + " | ".join(f"{st.median(m[n]):.4g} | {spread(m[n], m['main'])}" for n in everything[1:]) + " |")


sums = {}


def numbers(version, arguments, check=None):
    """The numbers that the program prints; check = position of the result that has to be the same in all versions"""
    words = run(version, arguments)[2].split()
    try:
        if check is not None:
            sums.setdefault(" ".join(map(str, arguments)), set()).add(words.pop(check))
        return [float(w) for w in words]
    except (ValueError, IndexError):
        bad.append(f"{version} {arguments}: unexpected output")
        return None


def pick(version, arguments, choose, check=None):
    x = numbers(version, arguments, check)
    return choose(x) if x else None


first = lambda x: x[0]
longest = lambda x: max(x[1:])

table("Two loops one after another, each called once: 1. the initialization of n elements in Main, 2. the statements x loops, ms", 15,
      {f"{b}, {c} iterations, {what}": (lambda n, b=b, c=c, w=w: pick(n, ["LoopsTotal.dll", b, c, 1, *w], first, 0))
       for b in ("10x1", "40x1", "120x1") for c in (20000, 100000) for what, w in (("second loop only", []), ("both loops together", ["total"]))})

# One long loop: is the generated code the same? Its branch is taken in about half of the iterations
def disassembly(n, count, settings):
    file = work / "jit.txt"
    file.unlink(missing_ok=True)
    x = run(n, ["Once.dll", count], {"DOTNET_JitStdOutFile": str(file), "DOTNET_JitDisasm": "Work", "DOTNET_JitDisasmDiffable": "1", **settings})[2].split()
    text = file.read_text(errors="replace") if file.exists() else ""
    osr = [m for m in text.split("; Assembly listing for method ")[1:] if "OSR" in m[:600]]
    code = "\n".join(l for l in (osr[0] if osr else "").splitlines() if not l.lstrip().startswith(";"))
    key = hashlib.sha1(code.encode()).hexdigest()[:8] if osr else "none"
    if key not in listings:
        listings[key] = osr[0] if osr else ""
        (out / f"code-{key}.txt").write_text(listings[key], encoding="utf-8")
    return float(x[0]), key


listings = {}
for title, settings in (("default", {}), ("without PGO", {"DOTNET_TieredPGO": "0"})):
    times = {n: collections.defaultdict(list) for n in everything}
    for n in interleaved(everything, 30):
        t, key = disassembly(n, 50000000, settings)
        times[n][key].append(t)
    for n in everything:
        show(f"\nOnce, 50,000,000 iterations, {title}, {n}: " + "; ".join(f"code {k}: {len(t)} runs, median {st.median(t):.2f} ms ({min(t):.2f} to {max(t):.2f})" for k, t in times[n].items()))
for key, text in listings.items():
    print(f"code {key}:\n{text}", flush=True)
table("One loop called once, without PGO, ms", 15, {f"{c} iterations": (lambda n, c=c: float(run(n, ["Once.dll", c], {"DOTNET_TieredPGO": "0"})[2].split()[0])) for c in (200000, 2000000, 50000000)})
table("One loop called once, ms", 15, {f"{c} iterations": (lambda n, c=c: pick(n, ["Once.dll", c], first)) for c in (200000, 2000000, 50000000)})
bad += [f"different results: {k}" for k, v in sums.items() if len(v) != 1]

result = f"RESULT: all {count} runs ended normally" if not bad else f"RESULT: {len(bad)} problems in {count} runs: " + ", ".join(bad[:10])
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(bad))
