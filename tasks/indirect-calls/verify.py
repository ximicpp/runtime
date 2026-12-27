"""Calls through function pointers and delegates in interpreted code: the new test IndirectCalls, dyn.cs with collected dynamic methods, and the
tests of JIT/interpreter and some call tests of the JIT, each compiled and interpreted, before and after the change"""
import argparse, json, os, pathlib, re, signal, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS, AFTER = os.name == "nt", a.phase == "after"
here, root, tests = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path[:0] = [str(here.parent), str(here.parent / "async-catch-result")]
from evidence import Evidence
from programs import build
evidence = Evidence(out, [root, root / "PDB"])
build(here, a.repo, root, [("dyn.dll", ["dyn.cs"], ())])
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
results = {}


def run(name, command, folder, settings, script, expected=False):
    log, start = out / (re.sub(r"[^\w.=]+", "-", name) + ".log"), time.time()
    with open(log, "wb") as f:
        process = subprocess.Popen([str(c) for c in command], cwd=folder, env={**base, **settings}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
        try:
            code = process.wait(1800)
        except subprocess.TimeoutExpired:
            code = "timeout"
            evidence.hang(process.pid, name, log)
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True) if WINDOWS else os.killpg(process.pid, signal.SIGKILL)
            process.wait()
    text = log.read_text(errors="replace")
    actual = re.findall(r"^Actual: *(-?\d+)", text, re.M)
    good = code == 0 and "END EXECUTION - PASSED" in text if script else code == 100
    state = "skipped" if "SKIPPING EXECUTION" in text else "pass" if good else f"FAIL {actual[-1] if actual else code}"
    if state.startswith("FAIL") and not expected:
        evidence.crash(name, start, log, wait=15 if sys.platform == "darwin" else 0)
        print(f"=== OUTPUT {name}", text[-2500:], "=== END", sep="\n", flush=True)
    results[name] = state
    print(name, state, f"{time.time() - start:.0f} s", " ".join(text.splitlines()[-1:])[:160] if not script else "", flush=True)


scripts = {s.stem: s for s in sorted(tests.rglob("*.cmd" if WINDOWS else "*.sh")) if root not in s.parents and s.with_suffix(".dll").exists()}
print(len(scripts), "tests, the new one:", "IndirectCalls" in scripts)
if "IndirectCalls" not in scripts:
    sys.exit("RESULT: the new test was not built")
# The new test selects its interpreted class itself, in every mode
jobs = [(f"{n} InterpMode={m}", (["cmd", "/c"] if WINDOWS else ["bash"]) + [s], s.parent, {"DOTNET_InterpMode": m}, True) for m in ("0", "1", "3") for n, s in scripts.items()]
with ThreadPoolExecutor(1 if WINDOWS else 3) as pool:
    # The scripts of one test don't run at the same time
    for mode in ("0", "1", "3"):
        list(pool.map(lambda j: run(*j), [j for j in jobs if j[0].endswith(mode)]))
for how in "0123":
    for name, settings, more in (("Interpreter=Interpreted", {"DOTNET_Interpreter": "Interpreted:*"}, []), ("InterpMode=1 corelib", {"DOTNET_InterpMode": "1"}, ["corelib"]), ("InterpMode=0", {}, []), ("InterpMode=3", {"DOTNET_InterpMode": "3"}, [])):
        run(f"dyn {how} {name}", [root / ("corerun.exe" if WINDOWS else "corerun"), here / "dyn.dll", how, 1000, *more], here, settings, False, expected=how == "3")
# The interpreter ran: the JIT compiles the class Interpreted only without it
for mode in ({}, {"DOTNET_Interpreter": "Interpreted:*"}):
    file = out / f"jit-{len(mode)}.txt"
    subprocess.run([str(root / ("corerun.exe" if WINDOWS else "corerun")), str(here / "dyn.dll"), "0", "40"], env={**base, **mode, "DOTNET_JitStdOutFile": str(file), "DOTNET_JitDisasmSummary": "1"}, capture_output=True, timeout=300)
    print("PROOF:", mode or "compiled", "the JIT compiled", len(re.findall(r"JIT compiled Interpreted:", file.read_text(errors="replace") if file.exists() else "")), "methods of the class Interpreted", flush=True)
(out / "results.json").write_text(json.dumps(results, indent=1))
failed = {n: s for n, s in results.items() if s.startswith("FAIL")}
print("FAILED:", failed)
new = {n: s for n, s in results.items() if n.startswith("IndirectCalls")}
if AFTER:
    before = json.loads((out.parent / "before/results.json").read_text())
    worse = {n: s for n, s in failed.items() if not before.get(n, "").startswith("FAIL")}
    print("RESULT:", f"nothing is worse, IndirectCalls {new}, {len(results)} runs, {len(failed)} fail before too" if not worse else f"WORSE: {worse}")
else:
    print(f"RESULT: main is recorded, IndirectCalls {new}, {len(results)} runs, {len(failed)} fail")
