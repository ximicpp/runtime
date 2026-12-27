"""The official test stackoverflowtester with the new delegate case, compiled (InterpMode 0) and interpreted (1 and 3). Every mode runs twice.
Before: the runtime of main with the new test. After: the runtime with the change"""
import argparse, collections, json, os, pathlib, re, signal, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS, AFTER = os.name == "nt", a.phase == "after"
root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence
evidence = Evidence(out, [root])
find = lambda name: next(f for f in sorted(tests.rglob(name)) if "Core_Root" not in f.parts)
script, child = find("stackoverflowtester" + (".cmd" if WINDOWS else ".sh")), find("stackoverflow.dll")
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
corerun = root / ("corerun.exe" if WINDOWS else "corerun")
results, wrong = {}, []
for mode in "013":
    # A wrong name for the library of the interpreter: a mode that uses it can't start
    made = subprocess.run([str(corerun), str(child), "smallframe", "main"], env={**base, "DOTNET_InterpMode": mode, "DOTNET_InterpreterName": "missing-on-purpose"}, stdin=subprocess.DEVNULL, capture_output=True, text=True, errors="replace", timeout=900)
    used = "Failed to load interpreter" in made.stdout + made.stderr
    print(f"InterpMode {mode}: the interpreter {'is used' if used else 'is NOT used'}", flush=True)
    if used != (mode != "0"):
        wrong.append(f"InterpMode {mode} doesn't select the compiler that it should")
    for turn in (1, 2):
        name, began = f"InterpMode {mode}, run {turn}", time.time()
        log = out / f"mode{mode}-{turn}.log"
        with open(log, "wb") as f:
            q = subprocess.Popen([*(["cmd", "/d", "/c"] if WINDOWS else ["bash"]), str(script)], cwd=script.parent, env={**base, "DOTNET_InterpMode": mode}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
            try:
                code = q.wait(2400)
            except subprocess.TimeoutExpired:
                code = "timeout"
                evidence.hang(q.pid, name, log)
                if WINDOWS:
                    subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True)
                else:
                    os.killpg(q.pid, signal.SIGKILL)
                q.wait()
        text = log.read_text(errors="replace")
        states, current = {}, None
        for line in text.splitlines():
            if m := re.search(r"(Running|Passed|Failed) test: .*?(TestStackOverflow\w+)\(?", line):
                states[m[2]] = {"Running": "no end", "Passed": "pass", "Failed": "FAIL"}[m[1]]
        children = collections.Counter(re.findall(r"^Running (stackoverflow3? test\([^)]*\))", text, re.M))
        results[name] = states
        print(f"- {name}: exit code {code}, {time.time() - began:.0f} s, {states}, programs started {dict(children)}", flush=True)
        if "FAIL" in states.values() or "no end" in states.values() or not states or code not in (0, 100):
            short = re.sub(r'(?m)^("?   at .*\n)(?:\1){3,}', r"\1", text)
            print(f"=== OUTPUT {name}", short[:5000], "[...]", short[-5000:], "=== END", sep="\n", flush=True)
        if not states:
            wrong.append(f"{name}: no test ran")
        if not children[f"stackoverflow test(delegate)"]:
            wrong.append(f"{name}: the new case didn't run")
bad = {f"{k}: {t}" for k, s in results.items() for t, v in s.items() if v != "pass"}
saved = out.parent / "before.json"
if AFTER:
    earlier = set(json.loads(saved.read_text()))
    result = f"RESULT: {'all pass' if not bad and not wrong else 'NOT all pass'} with the change, {len(bad)} fail {sorted(bad)}, worse than main: {sorted(bad - earlier)}, {wrong}"
else:
    saved.write_text(json.dumps(sorted(bad)))
    result = f"RESULT: main, {len(bad)} fail {sorted(bad)}, {wrong}"
(out / "summary.md").write_text(result + "\n")
print(result)
sys.exit("NOT" in result)
