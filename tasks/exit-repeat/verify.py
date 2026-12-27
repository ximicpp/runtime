"""Two async tests with compile-ahead that ended with an access violation after their whole output. Each with the corerun of this build and with
the one that waits at its exit (in C:\\r3), in turns. Stacks and a dump of the first crash of each kind"""
import argparse, collections, hashlib, os, pathlib, shutil, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument("--" + name, required=True)
p.add_argument("--runs", type=int, default=200)
a = p.parse_args()
out, root = pathlib.Path(a.out).resolve() / a.phase, pathlib.Path(a.core_root).resolve()
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence, without_secrets
fixed = root.parent / "Core_Root_fixed"
shutil.copytree(root, fixed)
shutil.copy2(next(pathlib.Path("C:/r3").rglob("corerun.exe")), fixed / "corerun.exe")
roots = {"old": root, "fixed": fixed}
hashes = {n: hashlib.sha256((r / "corerun.exe").read_bytes()).hexdigest()[:16] for n, r in roots.items()}
print("corerun:", hashes)
if len(set(hashes.values())) == 1:
    sys.exit("RESULT: both hosts are the same")
evidence = Evidence(out, [root, root / "PDB"])
clean = without_secrets({k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))})
clean.update(DOTNET_InterpMode="1", DOTNET_Interpreter="*", DOTNET_InterpTieredCompilation="1", DOTNET_InterpTieringThreshold="1", DOTNET_InterpLookahead="2", DOTNET_DbgEnableMiniDump="0")
tests = {n: next(f for f in pathlib.Path(a.tests).rglob(n + ".dll") if root not in f.parents and fixed not in f.parents) for n in ("varying-yields", "varying-yields-task")}
results, late = collections.Counter(), collections.Counter()


def run(job):
    number, test, host = job
    label, log, start = f"{test} {host}", out / f"run-{number}.log", time.time()
    with open(log, "wb") as f:
        process = subprocess.Popen([str(roots[host] / "corerun.exe"), str(tests[test])], cwd=tests[test].parent, env={**clean, "CORE_ROOT": str(roots[host]), "CORE_LIBRARIES": str(roots[host])}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)
        try:
            code = process.wait(600)
        except subprocess.TimeoutExpired:
            code = "timeout"
            evidence.hang(process.pid, f"{number} {label}", log, key=label)
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
            process.wait()
    text = log.read_text(errors="replace")
    shown = code if code in (100, "timeout") else hex(code & 0xFFFFFFFF)
    results[label, shown] += 1
    if code == 100:
        log.unlink()
        return
    ended = "Result = " in text
    late[label, "after its last line" if ended else "before its last line"] += code != "timeout"
    if code != "timeout":
        evidence.crash(f"{number} {label}", start, log, key=label)
    print(f"NOT PASSED {number} {label}: {shown}, last line printed: {ended}", *text.splitlines()[-4:], sep="\n  ", flush=True)


jobs = [(i * 4 + j, t, h) for i in range(a.runs) for j, (t, h) in enumerate((t, h) for t in tests for h in (roots if i % 2 else reversed(roots)))]
with ThreadPoolExecutor(4) as pool:
    list(pool.map(run, jobs))
for (label, state), n in sorted(results.items(), key=str):
    print(f"{label}: {n} x {state}")
print("crashes:", {f"{k[0]}, {k[1]}": n for k, n in late.items() if n})
wrong = {h: sum(n for (label, state), n in results.items() if label.endswith(" " + h) and state != 100) for h in roots}
print(f"RESULT: {wrong['old']} of {2 * a.runs} runs fail with the old corerun, {wrong['fixed']} of {2 * a.runs} with the fixed one")
