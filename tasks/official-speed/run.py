"""run.py REPO RESULTS: main's interpreter against the JIT, x64, Release, with 240 benchmarks of dotnet/performance. All settings run on the same machine, right after each other"""
import collections, json, math, os, pathlib, platform, re, shutil, statistics, subprocess, sys, time

repo, results = pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve()
here, out = pathlib.Path(__file__).resolve().parent, results / "after"
out.mkdir(parents=True, exist_ok=True)
os.environ["MSBUILDDISABLENODEREUSE"] = "1"
os.environ["PYTHONIOENCODING"] = "utf-8"
sys.stdout.reconfigure(encoding="utf-8", errors="replace")
began, summary = time.time(), []


def say(text):
    print(text, flush=True)
    summary.append(text)


def finish(text, code):
    say(text)
    (results / "after.txt").write_text(text, encoding="utf-8")
    (out / "summary.md").write_text("\n".join(summary) + "\n", encoding="utf-8")
    sys.exit(code)


import winreg
name = winreg.QueryValueEx(winreg.OpenKey(winreg.HKEY_LOCAL_MACHINE, r"HARDWARE\DESCRIPTION\System\CentralProcessor\0"), "ProcessorNameString")[0].strip()
say(f"- SHARED RUNNER, {platform.platform()}, {name}, {os.cpu_count()} CPUs")
# Main doesn't link with MSVC without build-only.patch, which is already applied: one function that is called once per entry of the interpreter isn't inlined
code = subprocess.run(["cmd", "/d", "/c", "build.cmd", "-s", "clr", "-rc", "Release", "-lc", "Release", "-arch", "x64", "/p:FeatureInterpreter=true"], cwd=repo).returncode
product = repo / "artifacts/bin/coreclr/windows.x64.Release"
if code or not (product / "clrinterpreter.dll").exists():
    finish(f"RESULT: failed, build.cmd ended with {code}, clrinterpreter.dll {'exists' if (product / 'clrinterpreter.dll').exists() else 'is missing'}", 1)
subprocess.run([str(repo / ".dotnet/dotnet.exe"), "build-server", "shutdown"], cwd=repo)
say(f"- built in {(time.time() - began) / 60:.0f} min")
place = pathlib.Path(r"C:\b")
place.mkdir()
for f in ("bench.py", "cases.tsv"):
    shutil.copy2(here / f, place)
RUNS = {"jit": "InterpMode=0;TieredCompilation=0;TieredPGO=0", "nojit": "InterpMode=0;Interpreter=*;TieredCompilation=0", "mixed": "InterpMode=1"}
code = subprocess.run([sys.executable, "-u", str(place / "bench.py"), str(repo), *(f"{n}={product};{s}" for n, s in RUNS.items()), "--set", "others,vectors", "--rounds", "2", "--out", str(out / "bench")], cwd=place).returncode
file = out / "bench/result.jsonl"
if not file.exists():
    finish(f"RESULT: failed, bench.py ended with {code} without results", 1)
lines = [json.loads(l) for l in open(file)]
kinds = {}
for l in open(place / "cases.tsv", encoding="utf-8"):
    c = l.rstrip("\n").split("\t")
    if not l.startswith("#"):
        kinds[" ".join(c[2:5]).strip()] = c[0]
T = collections.defaultdict(dict)
for x in lines:
    if x["exit"] == 0 and "min" in x:
        T[x["name"], x["id"]][x["run"], x["round"]] = x["min"], x["median"]
say(f"- {len(lines)} measurements, {sum(x['exit'] != 0 or 'min' not in x for x in lines)} failed, {len(T)} benchmarks with results")
for n in RUNS:
    j = [x.get("jitted", 0) for x in lines if x["run"] == n]
    say(f"- {n} ({RUNS[n]}): methods compiled by the JIT per process: median {statistics.median(j)}, most {max(j)}, none in {sum(not k for k in j)} of {len(j)}")
geo = lambda v: math.exp(sum(map(math.log, v)) / len(v))
for n in ("nojit", "mixed"):
    for title, wanted in (("all", None), ("without vectors", "others"), ("vectors", "vectors")):
        best, rounds, apart = [], {1: [], 2: []}, []
        for (b, _), t in T.items():
            if wanted and kinds.get(b) != wanted:
                continue
            a, c = ([t[r, k][0] for k in (1, 2) if (r, k) in t] for r in (n, "jit"))
            if a and c:
                best.append(min(a) / min(c))
            if len(a) == len(c) == 2:
                q = [t[n, k][0] / t["jit", k][0] for k in (1, 2)]
                rounds[1].append(q[0])
                rounds[2].append(q[1])
                apart.append(max(q) / min(q) - 1)
        if not best or not apart:
            say(f"- {n} / jit, {title}: nothing measured")
            continue
        apart.sort()
        say(f"- {n} / jit, {title}: {len(best)} benchmarks, geomean {geo(best):.2f}, median {statistics.median(best):.2f}, lowest {min(best):.2f}, highest {max(best):.0f}; round 1 geomean {geo(rounds[1]):.2f}, round 2 {geo(rounds[2]):.2f}; one benchmark differs between the rounds by {100 * statistics.median(apart):.1f} % in the median, {100 * apart[int(.9 * (len(apart) - 1))]:.0f} % at the 90th percentile")
say(f"- {(time.time() - began) / 60:.0f} min in all")
for x in [x for x in lines if x["exit"] != 0 or "min" not in x][:20]:
    say(f"- FAILED {x['run']} {x['name']}: exit {x['exit']}")
# The raw times also stand in the log of the job
print("=== RAW name;kind;run;round;min;median;jitted")
for x in lines:
    print(f"{x['name']};{kinds.get(x['name'], '?')};{x['run']};{x['round']};{x.get('min', '')};{x.get('median', '')};{x.get('jitted', '')}")
print("=== END", flush=True)
missing = 240 - len(T)
finish(f"RESULT: measured, {len(T)} of 240 benchmarks, {missing} missing", 0 if len(T) >= 200 else 1)
