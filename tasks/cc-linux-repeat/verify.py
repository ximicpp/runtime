"""Builds one experimental runtime and compares its modes of installing call counters with interleaved runs.
--versions name=directory ... uses existing builds instead (each directory has corerun)"""
import argparse, ctypes, glob, json, os, pathlib, platform, random, re, shutil, statistics as st, subprocess, sys, time
import frames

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


# main keeps the lock, current is the change as it was measured before. DOTNET_ numbers are hexadecimal
MODES = {"main": "0", "main2": "0", "spin": "3"}  # main2 is the same as main and shows the noise
if a.versions:
    build_directory = pathlib.Path(a.versions[0].split("=", 1)[-1]).resolve()
else:
    command("git", "apply", here / "exp.diff")
    build_directory = build("exp")
    command("git", "checkout", "-q", "--", "src/coreclr")
versions = {name: build_directory for name in MODES}
SETTINGS = {name: {"DOTNET_TC_LockMode": mode, "DOTNET_TC_LockStat": "1"} for name, mode in MODES.items()}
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


# Frame times in programs of two sizes. Slowest frame = frames without a compilation on the main thread, without the first two
references = [f for f in glob.glob(framework + "/*.dll") if pathlib.Path(f).name.startswith(("System", "Microsoft.CSharp", "netstandard", "mscorlib")) and "Native" not in f]
SIZES, FRAME_COUNT = (40000,), 200
for size in SIZES:
    frames.write(work, size, f"Frames{size}.cs")
    run("main", [sdk / "Roslyn/bincore/csc.dll", "-noconfig", "-nologo", "-optimize+", *["-r:" + f for f in references], f"-out:Frames{size}.dll", f"Frames{size}.cs"])
if bad:
    sys.exit("RESULT: the programs were not compiled")


def frame_numbers(version, size):
    lines_ = run(version, [f"Frames{size}.dll", FRAME_COUNT, 60])[2].splitlines()
    locks = [[int(v) for v in re.findall(r"\d+", x[x.index("LOCKSTAT"):])] for x in lines_ if "LOCKSTAT" in x]
    text = [x for x in lines_ if "LOCKSTAT" not in x]
    if len(text) != FRAME_COUNT + 1 or not locks:
        bad.append(f"{version} {size}: unexpected output")
        return None
    sums.setdefault(size, set()).add(text[0])
    x = [(float(t), int(c)) for t, c in (y.split() for y in text[1:])]
    quiet = sorted((t for t, c in x[2:] if c == 0), reverse=True)
    largest = max(locks)  # the installation with the most methods
    return {"slowest frame, ms": quiet[0], "second slowest, ms": quiet[1], "fifth slowest, ms": quiet[4], "time of all frames but the first, ms": sum(t for t, _ in x[1:]),
            "methods in the largest installation": largest[0], "its time, ms": largest[4] / 1000, "of it without the lock, ms": largest[2] / 1000}


sums = {}
for size in SIZES:
    values = paired(everything, 60, lambda n: frame_numbers(n, size))
    rounds = [i for i in range(len(values["main"])) if all(values[n][i] for n in everything)]
    if not rounds:
        continue
    print("pairs:", size, json.dumps({n: [values[n][i] for i in rounds] for n in everything}), flush=True)
    show(f"\n| {size} methods, 60 frames/s, {len(rounds)} rounds | main, range | " + " | ".join(f"{n} | change, range" for n in everything[1:]) + " |\n|" + "---|" * (2 * len(everything)))
    for k in values["main"][rounds[0]]:
        m = {n: [values[n][i][k] for i in rounds] for n in everything}
        show(f"| {k} | {st.median(m['main']):.4g} ({min(m['main']):.4g} to {max(m['main']):.4g}) | " + " | ".join(f"{st.median(m[n]):.4g} | {spread(m[n], m['main'])}, lower in {sum(y < x for x, y in zip(m['main'], m[n]))}" for n in everything[1:]) + " |")
bad += [f"different results: {k}" for k, v in sums.items() if len(v) != 1]

result = f"RESULT: all {count} runs ended normally" if not bad else f"RESULT: {len(bad)} problems in {count} runs: " + ", ".join(bad[:10])
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(bad))
