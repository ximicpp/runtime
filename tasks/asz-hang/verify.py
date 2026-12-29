"""pure8/small/asz.cs (async methods that are suspended) stopped once for good on Windows Arm64. Runs it often with the same settings and with the regular JIT,
alone and beside endless loops. Shows the native stacks of all threads (twice) and keeps a dump of the first runs that need more than two minutes"""
import argparse, collections, os, pathlib, platform, re, subprocess, sys, threading, time
from concurrent.futures import ThreadPoolExecutor

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence, without_secrets

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--modes", default="first,jit")
p.add_argument("--order", action="store_true", help="lit.cs: does the interpreter keep the order of volatile accesses? Arm64")
a = p.parse_args()
root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
print(platform.platform(), platform.machine(), platform.processor(), os.cpu_count(), "CPUs", flush=True)
products = pathlib.Path(a.repo).resolve() / "artifacts/bin/coreclr" / root.parents[1].name
evidence = Evidence(out, [products, products / "PDB", root, root / "PDB"], dumps=3, reports=8)
evidence.prepare()
clean = without_secrets({k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))})
clean.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
repo = pathlib.Path(a.repo).resolve()
csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
(out / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in root.glob("System*.dll") if ".Native" not in f.name))
dll = out / "asz.dll"
subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-unsafe+", "-warn:0", "-langversion:preview", f"-out:{dll}", f"@{out / 'refs.rsp'}", str(pathlib.Path(__file__).resolve().parent.parent / "pure8/small/asz.cs")], check=True, env=clean)
MODES = {"first": {"DOTNET_InterpMode": "1", "DOTNET_Interpreter": "*", "DOTNET_InterpOneCompiler": "2", "DOTNET_InterpReportFallbacks": "1", "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "40000000", "DOTNET_InterpOSR": "0", "DOTNET_GCStress": "3"}, "jit": {"DOTNET_TieredCompilation": "0"}}
MODES["own"] = {**MODES["first"], "DOTNET_InterpOneCompiler": "0"}  # the interpreter's own compiler makes the first version
LIMIT = 120


def run(job):
    others, i, mode = job
    label, began = f"{mode}-{others}-loops-{i:03}", time.time()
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
if a.order:
    subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-unsafe+", "-warn:0", "-langversion:preview", f"-out:{out / 'lit.dll'}", f"@{out / 'refs.rsp'}", str(pathlib.Path(__file__).resolve().parent / "lit.cs")], check=True, env=clean)
    ON = {"DOTNET_InterpMode": "1", "DOTNET_Interpreter": "*", "DOTNET_InterpOneCompiler": "2", "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpOSR": "0"}
    for title, env in (("first version", {**ON, "DOTNET_InterpTieringThreshold": "40000000"}), ("optimized", {**ON, "DOTNET_InterpTieringThreshold": "1"}), ("JIT", {"DOTNET_TieredCompilation": "0"})):
        r = subprocess.run([str(root / "corerun.exe"), str(out / "lit.dll"), "1"], env={**clean, **env}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=1800)
        (out / f"lit-{title.replace(' ', '-')}.txt").write_text(r.stdout, encoding="utf-8")
        print(f"=== lit.dll, {title}", r.stdout, "=== END", sep="\n", flush=True)
        controls = [l for l in r.stdout.splitlines() if re.search(r"!(\s|:|$)", l)]
        seen = [l for l in controls if "reordering is visible" in l]
        lines.append(f"memory order, {title}: exit code {r.returncode}, {'PASSED' if 'PASSED' in r.stdout else 'NOT PASSED'}, {len(seen)} of {len(controls)} controls show reordering")
        print(lines[-1], flush=True)
        if r.returncode != 100 or title != "JIT" and not seen:
            bad[f"memory order, {title}"] += 1
for mode, others, count in [(m, o, 400) for m in a.modes.split(",") for o in (0, 8)]:
    loops = [subprocess.Popen([sys.executable, "-c", "while True: pass"]) for _ in range(others)]
    seconds, codes = [], collections.Counter()
    with ThreadPoolExecutor(4) as pool:
        for _, i, code, s, text in pool.map(run, [(others, i, mode) for i in range(count)]):
            codes[str(code)] += 1
            seconds.append(s)
            if code != 100:
                bad[f"{mode}, {others} loops"] += 1
                where = "\"0 wrong\" was printed, so it stopped while the process ended" if "0 wrong" in text else "nothing was printed, so it stopped before the end of Main"
                print(f"{mode}, {others} loops {i}: {code}, {s:.0f} s, {where}", text[-1500:], flush=True)
                lines.append(f"{mode}, {others} loops {i}: {code}, {where}")
    for loop in loops:
        loop.kill()
    good = sorted(s for s in seconds if s < LIMIT)
    lines.append(f"{mode}, {others} loops: {count} runs, exit codes {dict(codes)}, seconds {good[0] if good else 0:.1f} to {good[-1] if good else 0:.1f} ({(time.time() - began) / 60:.0f} min)")
    print(lines[-1], flush=True)
result = f"RESULT: {'no run stops' if not bad else f'runs that stop or fail: {dict(bad)}'}"
(out / "summary.md").write_text("\n".join("- " + l for l in [*lines, result]) + "\n", encoding="utf-8")
print(*lines, result, sep="\n")
sys.exit(bool(bad))
