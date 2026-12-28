"""The new official test UnloadDuringLookups, --runs times one after the other, with main and with the change. --others: also the official tests that
unload assemblies, in several modes, compared with main. Every test runs with the script that the build has made, in a copy of its folder"""
import argparse, collections, json, os, pathlib, platform, re, shutil, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--runs", type=int, default=10)
p.add_argument("--others", action="store_true")
p.add_argument("--new", default="UnloadDuringLookups", help="the tests that run several times")
p.add_argument("--modes", default="default,InterpMode=1,InterpMode=3,GCStress=3")
p.add_argument("--at-least", type=int, default=30, help="so many other tests have to be there")
a = p.parse_args()
AFTER, NEW = a.phase == "after", a.new.split(",")
root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence
evidence = Evidence(out, [root, root / "PDB"], reports=12, dumps=2)
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", subprocess.run(["git", "log", "-1", "--format=%H"], cwd=a.repo, capture_output=True, text=True).stdout, flush=True)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
MODES = {"default": {}, "InterpMode=1": {"DOTNET_InterpMode": "1"}, "InterpMode=3": {"DOTNET_InterpMode": "3"}, "GCStress=3": {"DOTNET_GCStress": "3"},
         # Every completed call counting deletes the stubs, for which the runtime is suspended
         "DeleteStubs": {"DOTNET_TC_DeleteCallCountingStubsAfter": "1", "DOTNET_TC_CallCountingDelayMs": "1"},
         "DeleteStubs+GCStress=3": {"DOTNET_TC_DeleteCallCountingStubsAfter": "1", "DOTNET_TC_CallCountingDelayMs": "1", "DOTNET_GCStress": "3"}}
MODES = {m: MODES[m] for m in a.modes.split(",")}
scripts = {}
for f in sorted(tests.rglob("*.cmd")):
    if root not in f.parents and "obj" not in f.parts and f.with_suffix(".dll").exists():
        scripts.setdefault(f.stem, f)


def run(job):
    name, mode, turn = job
    label, began = f"{name} {mode} {turn}", time.time()
    log, work = out / f"{name}-{re.sub('[=+]', '', mode)}-{turn}.log", pathlib.Path(r"C:\u") / a.phase / f"{name}-{re.sub('[=+]', '', mode)}-{turn}"
    shutil.copytree(scripts[name].parent, work)
    with open(log, "wb") as f:
        q = subprocess.Popen(["cmd", "/d", "/c", str(work / scripts[name].name)], cwd=work, env={**base, **MODES[mode]}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)
        try:
            code = q.wait(1200)
        except subprocess.TimeoutExpired:
            code = "hang"
            evidence.hang(q.pid, label, log, key=f"{name} {mode}")
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True)
            q.wait()
    text = log.read_text(errors="replace")
    actual = re.search(r"(?m)^ *Actual: *(\S+)", text)
    state = "pass" if code == 0 and "END EXECUTION - PASSED" in text else "skipped" if code == 0 and re.search("(?i)skipp", text) else f"fail, exit code {actual[1] if actual else code}"
    if state.startswith("fail"):
        if code != "hang":
            evidence.crash(label, began, log, wait=5, key=f"{name} {mode}")
        print(f"=== OUTPUT {label}: {state}", text[-3500:], "=== END", sep="\n", flush=True)
    shutil.rmtree(work, ignore_errors=True)
    print(f"{label}: {state}, {time.time() - began:.0f} s", flush=True)
    return state


if missing := [n for n in NEW if n not in scripts]:
    sys.exit(f"RESULT: NOT as expected, not built: {missing}")
new = [run((n, "default", i)) for i in range(1, a.runs + 1) for n in NEW]
a.runs *= len(NEW)
counts, states, lines = collections.Counter(new), {}, []
if a.others:
    others = [n for n in scripts if n not in NEW or len(NEW) > 1]
    if len(others) < a.at_least:
        sys.exit(f"RESULT: NOT as expected, only {len(others)} other tests")
    jobs = [(n, m, 1) for m in MODES for n in others]
    with ThreadPoolExecutor(2) as pool:
        states = {f"{n} [{m}]": s for (n, m, _), s in zip(jobs, pool.map(run, jobs))}
    lines += [f"- {a.phase}: {len(others)} other tests in {len(MODES)} modes, {dict(collections.Counter(s.split(',')[0] for s in states.values()))}"]
(out / "states.json").write_text(json.dumps(states, indent=1))
lines.insert(0, f"- {a.phase}: {' and '.join(NEW)}, {a.runs} runs: {dict(counts)}")
worse = []
if AFTER:
    main = json.loads((out.parent / "before/states.json").read_text())
    worse = [f"{k}: {s}, main: {main.get(k)}" for k, s in states.items() if s.startswith("fail") and not str(main.get(k)).startswith("fail")]
    both = [k for k, s in states.items() if s.startswith("fail") and str(main.get(k)).startswith("fail")]
    lines += [f"- fail with and without the change: {both}", *[f"- WORSE {x}" for x in worse]]
    good = counts == {"pass": a.runs} and not worse
    result = f"RESULT: {'all right' if good else 'NOT as expected'}, the new test passes {counts['pass']} of {a.runs}, {len(worse)} of {len(states)} others are worse"
else:
    result = f"RESULT: main is recorded, the new test passes {counts['pass']} of {a.runs}"
(out / "summary.md").write_text("\n".join([*lines, result]) + "\n", encoding="utf-8")
print(*lines, result, sep="\n")
sys.exit("NOT" in result)
