"""Every script of the built tests, on the commit as it is (phase before) and with the change (phase after). What passes before has to pass after"""
import argparse, collections, hashlib, json, os, pathlib, platform, re, shutil, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--show", default="", help="print the output of the tests with this in their name")
p.add_argument("--timeout", type=int, default=1200)
a = p.parse_args()
root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
top = pathlib.Path(a.out).resolve()
out = top / a.phase
out.mkdir(parents=True, exist_ok=True)
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", a.phase, "coreclr.dll", hashlib.sha256((root / "coreclr.dll").read_bytes()).hexdigest()[:16], flush=True)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
scripts = sorted(f for f in tests.rglob("*.cmd") if root not in f.parents and "obj" not in f.relative_to(tests).parts and f.with_suffix(".dll").exists())


def run(script, again=""):
    name = script.relative_to(tests).with_suffix("").as_posix()
    log = out / f"{re.sub('[^A-Za-z0-9_.]+', '-', name)}{again}.log"
    with open(log, "wb") as f:
        q = subprocess.Popen(["cmd", "/d", "/c", str(script)], cwd=script.parent, env=clean, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)
        try:
            code = q.wait(a.timeout)
        except subprocess.TimeoutExpired:
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True)
            q.wait()
            code = "timeout"
    text = log.read_text(errors="replace")
    state = "skip" if code in (0, 100) and re.search("(?i)skipping execution", text) else "pass" if code in (0, 100) else f"FAIL {code}"
    return name, state, text


table = {}
for script in scripts:  # one after the other, COM tests use the registry
    name, state, text = run(script)
    if state.startswith("FAIL"):
        second = run(script, "-2")[1]
        state = state if second.startswith("FAIL") else f"now and then {state}"
        print(f"=== {name}: {state}, second time {second}", text[-2500:], "=== END", sep="\n", flush=True)
    elif a.show and a.show in name:
        print(f"=== {name}: {state}", text[-2500:], "=== END", sep="\n", flush=True)
    table[name] = state
(top / f"states-{a.phase}.json").write_text(json.dumps(table))
lines = [f"{a.phase}: {len(table)} tests, {dict(collections.Counter(s.split()[0] for s in table.values()))}", *(f"{a.phase}, {n}: {s}" for n, s in table.items() if s not in ("pass", "skip"))]
wrong = []
if a.phase == "after":
    old = json.loads((top / "states-before.json").read_text())
    wrong = [n for n, s in table.items() if s not in ("pass", "skip") and old.get(n) in ("pass", "skip")]
    lines.append(f"different states: {[(n, old.get(n), s) for n, s in table.items() if old.get(n) != s] or 'none'}")
result = f"RESULT: {'complete' if not wrong and table.values() and 'pass' in table.values() else f'NOT as expected, fail only with the change: {wrong}'}"
(out / "summary.md").write_text("\n".join("- " + l for l in [*lines, result]) + "\n", encoding="utf-8")
print(*lines, result, sep="\n")
sys.exit(not result.endswith("complete"))
