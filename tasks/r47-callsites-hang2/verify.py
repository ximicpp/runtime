"""InterpreterCallSites in Release stops now and then for good when other programs use the processors. Runs it beside 4 endless loops, with several settings, and
shows the native stacks of all threads (twice) and keeps a dump of the first runs that need more than two minutes"""
import argparse, collections, os, pathlib, platform, re, subprocess, sys, threading, time
from concurrent.futures import ThreadPoolExecutor

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence, without_secrets

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--main", action="store_true", help="a build without the optimizer")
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
MODES = {"interpreted" if a.main else "background": ALL if a.main else {**ALL, "DOTNET_InterpTieredCompilation": "1"}}
MODE = next(iter(MODES))
LIMIT = 240


def run(job):
    others, i = job
    mode = MODE
    label, began = f"{others}-loops-{i:03}", time.time()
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
    return others, i, code, time.time() - began, log.read_text(errors="replace")


lines, bad, began = [], collections.Counter(), time.time()
for others in (4, 12):
    loops = [subprocess.Popen([sys.executable, "-c", "while True: pass"]) for _ in range(others)]
    seconds, codes, last = [], collections.Counter(), collections.Counter()
    with ThreadPoolExecutor(4) as pool:
        for _, i, code, s, text in pool.map(run, [(others, i) for i in range(100)]):
            codes[str(code)] += 1
            seconds.append(s)
            if code != 100:
                bad[f"{others} loops"] += 1
                last[(re.findall(r"BEGIN \w+", text) or ["nothing printed"])[-1]] += 1
                print(f"{others} loops {i}: {code}, {s:.0f} s", text[-1500:], flush=True)
    for loop in loops:
        loop.kill()
    good = sorted(s for s in seconds if s < LIMIT)
    lines.append(f"{MODE}, {others} loops: 100 runs, exit codes {dict(codes)}, seconds {good[0] if good else 0:.1f} to {good[-1] if good else 0:.1f}, last lines of those that stop {dict(last)} ({(time.time() - began) / 60:.0f} min)")
    print(lines[-1], flush=True)
result = f"RESULT: {'no run stops' if not bad else f'runs that stop or fail: {dict(bad)}'}"
(out / "summary.md").write_text("\n".join("- " + l for l in [*lines, result]) + "\n", encoding="utf-8")
print(*lines, result, sep="\n")
sys.exit(bool(bad))
