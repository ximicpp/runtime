"""InterpreterCallSites with everything interpreted and the optimizer in the background, on processors with more and more other work. The test prints how
long it waited until a method was optimized: 0 waits = the test would also pass without waiting"""
import argparse, collections, os, pathlib, platform, re, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
print(platform.platform(), platform.machine(), platform.processor(), os.cpu_count(), "CPUs", flush=True)
dll = next(f for f in sorted(tests.rglob("InterpreterCallSites.dll")) if root not in f.parents and "obj" not in f.relative_to(tests).parts and f.parent.name == "InterpreterCallSites")
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
settings = {"DOTNET_InterpMode": "1", "DOTNET_Interpreter": "*", "DOTNET_InterpTieredCompilation": "1"}
print("test", dll, "settings", settings, flush=True)


def run(job):
    kind, i = job
    began = time.time()
    try:
        q = subprocess.run([str(root / "corerun.exe"), str(dll)], cwd=dll.parent, env={**clean, **settings}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=600)
        code, text = q.returncode, q.stdout.decode(errors="replace")
    except subprocess.TimeoutExpired as e:
        code, text = "timeout", (e.stdout or b"").decode(errors="replace")
    (out / f"{kind}-{i:03}.log").write_text(text, encoding="utf-8")
    return kind, i, code, text, time.time() - began


lines, bad, waited, unmeasured = [], [], collections.Counter(), []
for kind, jobs, others in (("four at once", 4, 0), ("four and 4 loops", 4, 4), ("four and 12 loops", 4, 12), ("sixteen at once", 16, 0)):
    loops = [subprocess.Popen([sys.executable, "-c", "while True: pass"]) for _ in range(others)]
    with ThreadPoolExecutor(jobs) as pool:
        for kind, i, code, text, seconds in pool.map(run, [(kind, i) for i in range(100)]):
            found = [x.strip() for x in re.findall(r"ALLOC (.*)", text)]
            lines.append(f"{kind} {i:3}: exit code {code}, {seconds:.1f} s, " + " | ".join(found))
            print(lines[-1], flush=True)
            waits = {n: int(w) for n, w in re.findall(r"ALLOC (\w+): (\d+) waits", text)}
            waited[kind] += any(waits.values())
            if len(waits) != 2:
                unmeasured.append(f"{kind} {i}")
            if code != 100:
                bad.append(f"{kind} {i}")
                print(f"=== {kind} {i}", text, "=== END", sep="\n", flush=True)
    for loop in loops:
        loop.kill()
texts = [f"runs that had to wait: {dict(waited)} of 100 each", f"runs without both numbers: {unmeasured or 'none'}"]
result = f"RESULT: {'all 400 runs pass' if not bad else f'NOT as expected, failed: {bad}'}"
(out / "summary.md").write_text("\n".join(["```", *lines, "```", *texts, result]) + "\n", encoding="utf-8")
print(*texts, result, sep="\n")
sys.exit(bool(bad))
