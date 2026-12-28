"""A group of official tests with the JIT and interpreted (InterpMode 1 and 3), before and after the change. --new TEST: it has to fail before and
to pass after. Every other test has to end the same way"""
import argparse, collections, json, os, pathlib, platform, re, signal, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--new", required=True)
p.add_argument("--at-least", type=int, default=30)
p.add_argument("--modes", default="jit,1,3")
p.add_argument("--only-new", action="store_true")
a = p.parse_args()
WINDOWS, MAC, AFTER = os.name == "nt", sys.platform == "darwin", a.phase == "after"
root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence
evidence = Evidence(out, [root, root / "PDB"], reports=20)
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", flush=True)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
earlier = json.loads((out.parent / "before.json").read_text()) if AFTER else {}
results = {}


def run(job):
    script, mode = job
    name, began = f"{script.stem if names[script.stem.lower()] == 1 else script.parent.name + chr(47) + script.stem} {mode}", time.time()
    log = out / (re.sub(r"[^\w.=]+", "-", name) + ".log")
    with open(log, "wb") as f:
        q = subprocess.Popen([*(["cmd", "/d", "/c"] if WINDOWS else ["bash"]), str(script)], cwd=script.parent, env={**base, **({} if mode == "jit" else {"DOTNET_InterpMode": mode})}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
        try:
            code = q.wait(1200)
        except subprocess.TimeoutExpired:
            code = "timeout"
            evidence.hang(q.pid, name, log)
            if WINDOWS:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True)
            else:
                try:
                    os.killpg(q.pid, signal.SIGKILL)
                except (PermissionError, ProcessLookupError):
                    pass
            q.wait()
    text = log.read_text(errors="replace")
    state = "skipped" if "SKIPPING EXECUTION" in text else "pass" if code == 0 and "END EXECUTION - PASSED" in text else "FAIL"
    results[name] = state
    if state == "FAIL":
        if earlier.get(name) != "FAIL":
            evidence.crash(name, began, log, wait=15 if MAC else 0)
        print(f"=== OUTPUT {name}, exit code {code}", text[-3500:], "=== END", sep="\n", flush=True)
    print(name, state, f"{time.time() - began:.0f} s", flush=True)


scripts = sorted(s for s in tests.rglob("*.cmd" if WINDOWS else "*.sh") if root not in s.parents and s.with_suffix(".dll").exists())
names = collections.Counter(s.stem.lower() for s in scripts)
if a.only_new:
    scripts, a.at_least = [s for s in scripts if s.stem == a.new], 1
print(len(scripts), "tests, names that exist twice:", [n for n, c in names.items() if c > 1], flush=True)
for mode in a.modes.split(","):
    with ThreadPoolExecutor(3) as pool:
        list(pool.map(run, [(s, mode) for s in scripts]))
new = {k: v for k, v in results.items() if k.split(" ")[0] == a.new}
others = {k: v for k, v in results.items() if k not in new}
text = f"{a.new} {new}, others {dict(collections.Counter(others.values()))}, fail {sorted(k for k, v in others.items() if v == 'FAIL')}"
if AFTER:
    changed = {k: (earlier.get(k), v) for k, v in others.items() if earlier.get(k) != v}
    good = new and set(new.values()) == {"pass"} and not changed and len(scripts) >= a.at_least
    result = f"RESULT: {'as expected' if good else 'NOT as expected'}, {text}, other end than before {changed}"
else:
    (out.parent / "before.json").write_text(json.dumps(results))
    good = new and set(new.values()) == {"FAIL"} and len(scripts) >= a.at_least
    result = f"RESULT: {'the new test fails' if good else 'NOT as expected'}, {text}"
(out / "summary.md").write_text("\n".join(f"- {k}: {v}" for k, v in sorted(results.items()) if v != "pass") + "\n\n" + result + "\n")
print(result)
sys.exit("NOT" in result)
