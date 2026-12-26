"""Builds the runtime without and with each of the two changes in this directory, and compares their speed with interleaved runs.
--versions name=directory ... uses existing builds instead (each directory has corerun)"""
import argparse, ctypes, glob, json, os, pathlib, platform, random, shutil, statistics as st, subprocess, sys, time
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
    for change in ("delay", "queue"):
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
for dll, sources in {"Hello": ["Hello.cs"], "Mix": [here / "Mix.cs"]}.items():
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


# 1. ASP.NET service with 200 endpoints. The client starts it, waits for the first response and then sends requests
dotnet = repo / ".dotnet" / ("dotnet.exe" if WINDOWS else "dotnet")
services = work / "libraries"
shutil.copytree(framework, services)
for f in pathlib.Path(glob.glob(str(repo / ".dotnet/shared/Microsoft.AspNetCore.App/*"))[-1]).glob("*.dll"):
    if not (services / f.name).exists():
        shutil.copy2(f, services / f.name)
if not WINDOWS:
    (work / "sockets").mkdir()
    command(sys.executable, here / "sockets.py", repo, framework, versions["main"], work / "sockets")
    command(dotnet, "build", "-c", "Release", "-o", work / "sockets/out", work / "sockets/System.Net.Sockets.csproj")
    shutil.copy2(work / "sockets/out/System.Net.Sockets.dll", services / "System.Net.Sockets.dll")
for name in ("service", "client"):
    shutil.copytree(here / name, work / name)
command(sys.executable, "endpoints.py", cwd=work / "service")
for name in ("service", "client"):
    command(dotnet, "build", "-c", "Release", "-o", work / f"{name}-out", work / name / f"{name}.csproj")

CONNECTIONS = min(8, os.cpu_count())
SCENARIOS = {  # seconds, requests per second (0: as many as possible), endpoints at the start, ms until one more endpoint is used
    "as many requests as possible, all endpoints": (12, 0, 200, 0),
    "1000 requests/s, all endpoints": (12, 1000, 200, 0),
    "1000 requests/s, a new endpoint every 70 ms": (14, 1000, 10, 70),
}


def service(version, scenario):
    global count
    seconds, rate, first, step = SCENARIOS[scenario]
    port = random.randint(5100, 5900)
    root = versions[version]
    settings = {"CORE_LIBRARIES": str(services), "CORE_ROOT": str(root), "DOTNET_gcServer": "1", "DOTNET_GCHeapHardLimit": "0x80000000"}
    r = subprocess.run([str(x) for x in (dotnet, work / "client-out/client.dll", port, seconds, CONNECTIONS, rate, first, step, "--",
                        root / ("corerun.exe" if WINDOWS else "corerun"), work / "service-out/service.dll", "--urls", f"http://127.0.0.1:{port}")],
                       env={**clean, **settings}, cwd=work, capture_output=True, text=True, timeout=120)
    count += 1
    found = [x for x in r.stdout.splitlines() if x.startswith("{")]
    x = json.loads(found[-1]) if found else {"error": "no result"}
    if "error" in x or x["errors"]:
        bad.append(f"{version} service: {x.get('error', x.get('errors'))}")
        print("FAILED", version, scenario, (r.stdout + r.stderr)[-1500:], flush=True)
    return None if "error" in x else x


def numbers(x, reference):
    q, c = x["req"], x["cpu"]
    steady = next((i for i in range(len(q) - 10) if sum(q[i:i + 10]) * 2 >= 0.9 * reference), len(q) - 10)
    return {"first response, ms": x["first"], "CPU until then, ms": x["cpuFirst"], "requests in the first second": sum(q[:20]), "in the first 2 s": sum(q[:40]), "in the first 5 s": sum(q[:100]),
            "steady, per second": sum(q[-60:]) / 3, "90% of steady reached after, s": (steady + 10) / 20, "CPU of the first 2 s, ms": c[39] - x["cpuFirst"], "CPU in total, ms": c[-1],
            "latency in the first 2 s, median, ms": x["p50_2"], "99%, ms": x["p99_2"], "latency in the first 5 s, 99%, ms": x["p99_5"], "latency of the last 5 s, median, ms": x["p50_end"], "99%, ms ": x["p99_end"]}


for v in everything:
    service(v, next(iter(SCENARIOS)))  # reads the files from the disk
for scenario in SCENARIOS:
    values = paired(everything, 7, lambda n: service(n, scenario))
    rounds = [i for i in range(len(values["main"])) if all(values[n][i] for n in everything)]
    if not rounds:
        continue
    reference = {i: sum(values["main"][i]["req"][-60:]) / 3 for i in rounds}
    m = {n: [numbers(values[n][i], reference[i]) for i in rounds] for n in everything}
    show(f"\n| {scenario} | main | range | " + " | ".join(f"{n} | change, range" for n in everything[1:]) + " |\n|" + "---|" * (1 + 2 * len(everything)))
    for k in m["main"][0]:
        base = [x[k] for x in m["main"]]
        cells = [f"{st.median(base):.4g} | {min(base):.4g} to {max(base):.4g}"]
        for n in everything[1:]:
            own = [x[k] for x in m[n]]
            cells.append(f"{st.median(own):.4g} | {spread(own, base)}")
        show(f"| {k} | " + " | ".join(cells) + " |")

# 2. the queue order: programs that have no numbers with ranges yet
order = [n for n in everything if n != "delay"]
large = [*library, "Hot.cs", "Cold.cs", *[f"Large{i}.cs" for i in range(6)]]
PROGRAMS = {
    "Hello world": (["Hello.dll"], {}, 24),
    "csc, one small file": ([*library, "Hello.cs", "-t:exe"], {}, 16),
    "csc, larger project": (large, {}, 12),
    "csc without its precompiled code, larger project": (large, IL_ONLY, 6),
    "csc, larger project, TieredPGO=0": (large, {"DOTNET_TieredPGO": "0"}, 6),
    "fsc, small file": ([*fsc, "Small.fs"], {}, 14),
    "fsc, generated file with 110 modules": ([*fsc, "Large.fs"], {}, 6),
}
show("\n| program | runs of each | main, wall | queue, wall | change, range | main, CPU | queue, CPU | change, range |\n|---|---|---|---|---|---|---|---|")
for program, (arguments, settings, rounds) in PROGRAMS.items():
    if "queue" not in order:
        break
    values = paired(order, rounds, lambda n: run(n, arguments, settings)[:2])
    cells = []
    for k in (0, 1):
        x, y = [v[k] for v in values["main"]], [v[k] for v in values["queue"]]
        cells += [f"{st.median(x):.0f} ms", f"{st.median(y):.0f} ms", spread(y, x)]
    show(f"| {program} | {len(values['main'])} | " + " | ".join(cells) + " |")
for threads in (1, 4):
    if "queue" not in order:
        break
    values = paired(order, 7, lambda n: [int(y) for y in run(n, ["Mix.dll", 8, threads])[2].split()])
    show(f"\n| requests of a server-like loop, threads: {threads} | main | queue | change, range |\n|---|---|---|---|")
    for title, part in {"first second": slice(0, 4), "first 2 s": slice(0, 8), "first 4 s": slice(0, 16), "steady, 2 s": slice(-8, None)}.items():
        x, y = [sum(v[part]) for v in values["main"]], [sum(v[part]) for v in values["queue"]]
        show(f"| {title} | {st.median(x):.0f} | {st.median(y):.0f} | {spread(y, x)} |")

result = f"RESULT: all {count} runs ended normally" if not bad else f"RESULT: {len(bad)} of {count} runs failed: " + ", ".join(bad[:10])
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(bad))
