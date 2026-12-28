"""stackoverflowtester, 4 at the same time: 20 runs with the JIT, 5 each with InterpMode 1 and 3. Before: main with the tests switched on"""
import argparse, collections, os, pathlib, platform, re, signal, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
MAC, AFTER = sys.platform == "darwin", a.phase == "after"
root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence
evidence = Evidence(out, [root], reports=6)
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", flush=True)
program = next(f for f in sorted(tests.rglob("stackoverflowtester.dll")) if root not in f.parents and "obj" not in f.parts)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
results = {}


def run(job):
    mode, i = job
    name, began = f"{mode} {i}", time.time()
    log = out / f"{mode}-{i}.log"
    with open(log, "wb") as f:
        q = subprocess.Popen([str(root / "corerun"), program.name], cwd=program.parent, env={**base, **({} if mode == "jit" else {"DOTNET_InterpMode": mode[-1]})}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=True)
        try:
            code = q.wait(120 if mode == "jit" else 600)
        except subprocess.TimeoutExpired:
            code = "hang"
            evidence.hang(q.pid, name, log, key=mode)
            try:
                os.killpg(q.pid, signal.SIGKILL)
            except (PermissionError, ProcessLookupError):
                pass
            q.wait()
    text = log.read_text(errors="replace")
    started = collections.Counter(re.findall(r"^Running (stackoverflow3? test\([^)]*\))", text, re.M))
    frames = {n: n in text for n in ("Program.InfiniteRecursionA2()", "TestStackOverflow3.Program.Main()", "Program.InfiniteRecursionA()")}
    results[name] = (mode, code, len(started), sum(frames.values()))
    print(f"{name}: exit code {code}, {time.time() - began:.0f} s, started {sorted(started)}, frames shown {[k for k, v in frames.items() if v]}", flush=True)
    if code != 100:
        short = re.sub(r'(?m)^("?   at .*\n)(?:\1){3,}', r"\1", text)
        print(f"=== OUTPUT {name}, exit code {code}", short[:3000], "[...]", short[-3000:], "=== END", sep="\n", flush=True)


for mode, count in (("jit", 20), ("mode1", 5), ("mode3", 5)):
    with ThreadPoolExecutor(4) as pool:
        list(pool.map(run, [(mode, i) for i in range(1, count + 1)]))
table = collections.Counter(results.values())
text = "; ".join(f"{m}: {n} x exit code {c}, {s} programs started" for (m, c, s, f), n in sorted(table.items(), key=str))
good = all(c == 100 for _, c, _, _ in results.values()) and len(results) == 30
result = f"RESULT: {('all pass' if good else 'NOT all pass') if AFTER else 'main'}, {text}"
(out / "summary.md").write_text(result + "\n")
print(result)
sys.exit("NOT" in result)
