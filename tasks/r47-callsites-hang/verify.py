"""InterpreterCallSites in Release stops now and then for good when other programs use the processors. Runs it beside 4 endless loops, with several settings, and
shows the native stacks of all threads (twice) and keeps a dump of the first runs that need more than two minutes"""
import argparse, collections, os, pathlib, platform, re, subprocess, sys, threading, time
from concurrent.futures import ThreadPoolExecutor

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence, without_secrets

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
print(platform.platform(), platform.machine(), platform.processor(), os.cpu_count(), "CPUs", flush=True)
products = pathlib.Path(a.repo).resolve() / "artifacts/bin/coreclr" / root.parents[1].name
evidence = Evidence(out, [products, products / "PDB", root, root / "PDB"], dumps=2, reports=8)
evidence.prepare()
dll = next(f for f in sorted(tests.rglob("InterpreterCallSites.dll")) if root not in f.parents and "obj" not in f.relative_to(tests).parts and f.parent.name == "InterpreterCallSites")
clean = without_secrets({k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))})
clean.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
ALL = {"DOTNET_InterpMode": "1", "DOTNET_Interpreter": "*"}
MODES = {"background": {**ALL, "DOTNET_InterpTieredCompilation": "1"},
         "background, with a log": {**ALL, "DOTNET_InterpTieredCompilation": "1", "DOTNET_JitDisasmSummary": "1", "DOTNET_InterpReportFallbacks": "1"},
         "optimized before the first call": {**ALL, "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1"},
         "not optimized": {**ALL, "DOTNET_InterpTieredCompilation": "0"},
         "regular JIT": {}}
LIMIT = 150


def run(job):
    mode, i = job
    label, began = f"{re.sub('[^a-z]+', '-', mode.lower())}-{i:03}", time.time()
    log, jit = out / f"{label}.log", out / f"{label}.jit.txt"
    more = {"DOTNET_JitStdOutFile": str(jit)} if "log" in mode else {}
    with open(log, "wb") as f:
        q = subprocess.Popen([str(root / "corerun.exe"), str(dll)], cwd=dll.parent, env={**clean, **MODES[mode], **more}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)
        try:
            code = q.wait(LIMIT)
        except subprocess.TimeoutExpired:
            code = "HANG"
            evidence.hang(q.pid, label, log)
            q.kill()
            q.wait()
    if code == 100:
        jit.unlink(missing_ok=True)
    return mode, i, code, time.time() - began, log.read_text(errors="replace")


lines, bad, began = [], collections.Counter(), time.time()
loops = [subprocess.Popen([sys.executable, "-c", "while True: pass"]) for _ in range(4)]
for mode, times in (("background", 200), ("background, with a log", 100), ("optimized before the first call", 100), ("not optimized", 100), ("regular JIT", 100)):
    seconds, codes = [], collections.Counter()
    with ThreadPoolExecutor(4) as pool:
        for _, i, code, s, text in pool.map(run, [(mode, i) for i in range(times)]):
            codes[str(code)] += 1
            seconds.append(s)
            if code != 100:
                bad[mode] += 1
                print(f"{mode} {i}: {code}, {s:.0f} s", text[-1500:], flush=True)
    good = sorted(s for s in seconds if s < LIMIT)
    lines.append(f"{mode}: {times} runs, exit codes {dict(codes)}, seconds {good[0] if good else 0:.1f} to {good[-1] if good else 0:.1f} ({(time.time() - began) / 60:.0f} min)")
    print(lines[-1], flush=True)
for loop in loops:
    loop.kill()
result = f"RESULT: {'no run stops' if not bad else f'runs that stop or fail: {dict(bad)}'}"
(out / "summary.md").write_text("\n".join("- " + l for l in [*lines, result]) + "\n", encoding="utf-8")
print(*lines, result, sep="\n")
sys.exit(bool(bad))
