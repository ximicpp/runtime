"""One test many times, with its script. Stacks and a dump of every process of a run that does not end"""
import argparse, collections, hashlib, json, os, pathlib, queue, shutil, subprocess, sys, threading, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument("--" + name, required=True)
p.add_argument("--test", default="Loader/binding/tracing/BinderTracingTest.ResolutionFlow/BinderTracingTest.ResolutionFlow")
p.add_argument("--runs", default="background=400,jit=100,old=100")
p.add_argument("--beside", default="", help="NAME=CORE_ROOT of another build, the runs alternate")
p.add_argument("--root", default="", help="take the tests and the runtime from this build, not from the one of this job")
p.add_argument("--corelib", default="", help="NAME=FILE: another copy of the runtime with this System.Private.CoreLib.dll, the runs alternate")
p.add_argument("--timeout", type=int, default=240)
p.add_argument("--jobs", type=int, default=4)
a = p.parse_args()
if a.root:
    a.tests = str(next(pathlib.Path(a.root).glob("artifacts/tests/coreclr/windows.*")))
    a.core_root = str(pathlib.Path(a.tests) / "Tests/Core_Root")
out, script = pathlib.Path(a.out) / a.phase, pathlib.Path(a.tests) / (a.test + ".cmd")
(out / "dumps").mkdir(parents=True, exist_ok=True)
if not script.exists():
    print("RESULT: the test is missing", script)
    sys.exit(1)
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence, without_secrets
clean = without_secrets({k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_", "CORE_"))})
ON = {"DOTNET_InterpMode": "1", "DOTNET_Interpreter": "*"}
FIRST = {**ON, "DOTNET_InterpTieringThreshold": "1", "DOTNET_InterpTieringExcludeAssemblies": "InterpreterOptimizerExcludedLib"}
MODES = {"jit": {}, "old": ON, "new": {**FIRST, "DOTNET_InterpTieredCompilation": "2"}, "background": {**FIRST, "DOTNET_InterpTieredCompilation": "1"}, "lookahead": {**FIRST, "DOTNET_InterpTieredCompilation": "1", "DOTNET_InterpLookahead": "2"}}
builds = {"this": pathlib.Path(a.core_root), **dict([(a.beside.split("=")[0], pathlib.Path(a.beside.split("=")[1]))] if a.beside else [])}
if a.corelib:
    name, file = a.corelib.split("=", 1)
    builds[name] = pathlib.Path(a.core_root).with_name("Core_Root_" + name)
    shutil.copytree(a.core_root, builds[name])
    shutil.copy2(file, builds[name] / "System.Private.CoreLib.dll")
    for label, root in builds.items():
        data = (root / "System.Private.CoreLib.dll").read_bytes()
        print(label, "System.Private.CoreLib.dll", len(data), "bytes", hashlib.sha256(data).hexdigest()[:16], flush=True)
evidence = Evidence(out, [p for root in builds.values() for p in (root, root / "PDB")])
work, results, lock, hangs = queue.Queue(), collections.Counter(), threading.Lock(), []
plan = [(b, m) for m, n in (x.split("=") for x in a.runs.split(",")) for i in range(int(n)) for b in builds]
# Mixed, so that every mode and build runs under the same conditions
order = sorted(range(len(plan)), key=lambda i: (plan[:i].count(plan[i]) + 0.5) / plan.count(plan[i]))
for number, i in enumerate(order):
    work.put((number, *plan[i]))


def worker(index):
    folder = script.parent.with_name(f"{script.parent.name}-w{index}")
    shutil.copytree(script.parent, folder, dirs_exist_ok=True)
    while True:
        try:
            number, build, mode = work.get_nowait()
        except queue.Empty:
            return
        log, start, label = out / f"run-{number}.log", time.time(), f"{build} {mode}"
        with open(log, "wb") as f:
            process = subprocess.Popen(["cmd", "/d", "/c", str(folder / script.name)], cwd=folder, env={**clean, "CORE_ROOT": str(builds[build]), "CORE_LIBRARIES": str(builds[build]), "DOTNET_TieredCompilation": "0", "DOTNET_DbgEnableMiniDump": "0", **MODES[mode]}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)
            try:
                code, shown = process.wait(a.timeout), ""
            except subprocess.TimeoutExpired:
                code, shown = "HANG", evidence.hang(process.pid, f"{number} {label}", log)
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
                process.wait()
        text = log.read_text(errors="replace")
        if code not in (0, "HANG"):
            shown = evidence.crash(f"{number} {label}", start, log)
        good = code == 0 and "END EXECUTION - PASSED" in text
        with lock:
            state = "SKIPPED" if "SKIPPING EXECUTION" in text else "pass" if good else str(code)
            results[label, state] += 1
            if state == "SKIPPED":
                print("RESULT: the script skips the test\n" + text, flush=True)
                os._exit(1)
            if state != "pass":
                hangs.append(number)
                print(f"NOT PASSED {number} {label}: {state}, {time.time() - start:.0f} s", shown[:60000], *text.splitlines()[-25:], sep="\n", flush=True)
            else:
                log.unlink()
            if sum(results.values()) % 50 == 0:
                print(sum(results.values()), "runs", dict(results), flush=True)


threads = [threading.Thread(target=worker, args=(i,)) for i in range(a.jobs)]
[t.start() for t in threads]
[t.join() for t in threads]
for (label, state), n in sorted(results.items()):
    print(f"{label}: {n} x {state}")
bad = sum(n for (label, state), n in results.items() if state != "pass")
print("RESULT:", f"all {sum(results.values())} runs pass" if not bad else f"{bad} of {sum(results.values())} runs do not pass")
sys.exit(bad > 0)
