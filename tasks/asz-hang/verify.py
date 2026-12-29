"""asz2.cs, async methods that are suspended, under GCStress=3: is it only slow, or does it stop? With the interpreter and with the regular JIT, 20 runs each. Shows
the native stacks of all threads (twice) and keeps a dump of a run that prints nothing for five minutes. --order: lit.cs, the order of volatile accesses"""
import argparse, collections, os, pathlib, platform, re, subprocess, sys, threading, time
from concurrent.futures import ThreadPoolExecutor

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence, without_secrets

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--modes", default="gc,jit")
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
subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-unsafe+", "-warn:0", "-langversion:preview", f"-out:{dll}", f"@{out / 'refs.rsp'}", str(pathlib.Path(__file__).resolve().parent.parent / "asz-hang/asz2.cs")], check=True, env=clean)
GC = {"DOTNET_GCStress": "3"}
MODES = {"gc": {"DOTNET_InterpMode": "1", "DOTNET_Interpreter": "*", "DOTNET_InterpOneCompiler": "2", "DOTNET_InterpReportFallbacks": "1", "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "40000000", "DOTNET_InterpOSR": "0", **GC}, "jit": {"DOTNET_TieredCompilation": "0", **GC}}
SILENT, LAST_START = 300, 150 * 60


def run(job):
    i, mode = job
    if time.time() - began > LAST_START:
        return i, mode, "not started", 0, ""
    log, start, size, changed = out / f"{mode}-{i:02}.log", time.time(), -1, time.time()
    with open(log, "wb") as f:
        q = subprocess.Popen([str(root / "corerun.exe"), str(dll)], cwd=dll.parent, env={**clean, **MODES[mode]}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)
        while (code := q.poll()) is None:
            time.sleep(2)
            if log.stat().st_size != size:
                size, changed = log.stat().st_size, time.time()
            elif time.time() - changed > SILENT:
                code = "STOPPED"
                evidence.hang(q.pid, f"{mode}-{i:02}", log)
                q.kill()
                q.wait()
                break
    return i, mode, code, time.time() - start, log.read_text(errors="replace")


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
seconds, codes = collections.defaultdict(list), collections.defaultdict(collections.Counter)
with ThreadPoolExecutor(4) as pool:
    for i, mode, code, took, text in pool.map(run, [(i, m) for i in range(20) for m in a.modes.split(",") if m]):
        codes[mode][str(code)] += 1
        print(f"{mode} {i}: {code}, {took:.0f} s", " | ".join(text.splitlines()[-2:])[:300], flush=True)
        if code == 100:
            seconds[mode].append(took)
        elif code != "not started":
            bad[mode] += 1
            print(text[-3000:], flush=True)
for mode, c in codes.items():
    took = sorted(seconds[mode]) or [0]
    lines.append(f"asz2, {mode}, GCStress=3, four at once: exit codes {dict(c)}, seconds {took[0]:.0f} to {took[-1]:.0f}, median {took[len(took) // 2]:.0f}")
    print(lines[-1], flush=True)
result = f"RESULT: {'no run stops' if not bad else f'runs that stop or fail: {dict(bad)}'}"
(out / "summary.md").write_text("\n".join("- " + l for l in [*lines, result]) + "\n", encoding="utf-8")
print(*lines, result, sep="\n")
sys.exit(bool(bad))
