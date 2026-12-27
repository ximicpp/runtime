"""A Debug build of the interpreter: deep recursions, the tests of the interpreter, and the size of the frame of InterpExecMethod"""
import argparse, os, pathlib, re, signal, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--recursion-only", action="store_true")
a = p.parse_args()
WINDOWS = os.name == "nt"
here, repo, root, tests = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path[:0] = [str(here.parent), str(here.parent / "async-catch-result")]
from evidence import Evidence
from programs import build
evidence = Evidence(out, [root, root / "PDB"])
build(here, repo, root, [("WasmDeepRecursion.dll", ["WasmDeepRecursion.cs"], ())])
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
corerun = root / ("corerun.exe" if WINDOWS else "corerun")
OPTIMIZER = {"off": {"DOTNET_InterpTieredCompilation": "0"}, "at the first call": {"DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1"}, "in the background": {"DOTNET_InterpTieredCompilation": "1"}}
if a.recursion_only:
    OPTIMIZER = {"none": {}}
MODES = {f"InterpMode={m}, optimizer {n}": {"DOTNET_InterpMode": m, **e} for n, e in OPTIMIZER.items() for m in ("1", "3")}
results = {}


def frame():
    if not WINDOWS:
        return
    dll = next((repo / "artifacts/bin/coreclr").glob("windows.*/coreclr.dll"))
    script = repo / "artifacts/tool.cmd"
    script.write_text(f'@call "{repo}\\eng\\native\\init-vs-env.cmd" x64 >nul\n@dumpbin /nologo /unwindinfo "{dll}"\n')
    text = subprocess.run(["cmd", "/d", "/c", str(script)], capture_output=True, text=True, errors="replace").stdout
    parts = re.split(r"^(?=\s+[0-9A-F]{8} [0-9A-F]{8} [0-9A-F]{8} [0-9A-F]{8})", text, flags=re.M)
    found = [x for x in parts if "InterpExecMethod" in x.splitlines()[0]]
    print(f"dumpbin: {len(parts)} functions, {len(found)} with InterpExecMethod in the name")
    for x in found:
        size = sum(int(m, 16) for m in re.findall(r"ALLOC_(?:SMALL|LARGE),? *size=0x([0-9A-Fa-f]+)", x))
        print(f"FRAME {x.splitlines()[0].strip()[:150]}: {size} bytes allocated, {len(re.findall('PUSH_NONVOL', x))} registers saved", flush=True)
        if "$" not in x.splitlines()[0]:
            print("\n".join(x.splitlines()[:24]))


def run(name, command, folder, settings, script, limit=1500):
    log, start = out / (re.sub(r"[^\w=]+", "-", name) + ".log"), time.time()
    with open(log, "wb") as f:
        process = subprocess.Popen([str(c) for c in command], cwd=folder, env={**base, **settings}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
        try:
            code = process.wait(limit)
        except subprocess.TimeoutExpired:
            code = "timeout"
            evidence.hang(process.pid, name, log)
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True) if WINDOWS else os.killpg(process.pid, signal.SIGKILL)
            process.wait()
    text = log.read_text(errors="replace")
    shown = code if isinstance(code, str) else hex(code & 0xFFFFFFFF) if code < 0 or code > 255 else code
    good = code == 0 and "END EXECUTION - PASSED" in text if script else code == 100
    actual = re.findall(r"^Actual: *(-?\d+)", text, re.M)
    results[name] = "skipped" if script and "SKIPPING EXECUTION" in text else "pass" if good else f"FAIL {actual[-1] if actual else shown}"
    print(f"{name}: {results[name]}, {time.time() - start:.0f} s", flush=True)
    if results[name].startswith("FAIL"):
        lines = text.splitlines()
        print("=== OUTPUT", name, *(lines if len(lines) < 70 else [*lines[:45], f"... {len(lines) - 65} lines left out", *lines[-20:]]), "=== END", sep="\n", flush=True)


frame()
run("recursion, compiled", [corerun, here / "WasmDeepRecursion.dll"], here, {}, False)
for mode, settings in MODES.items():
    run(f"recursion, {mode}", [corerun, here / "WasmDeepRecursion.dll"], here, settings, False)
if not a.recursion_only:
    scripts = {s.stem: s for s in sorted(tests.rglob("*.cmd" if WINDOWS else "*.sh")) if root not in s.parents and s.with_suffix(".dll").exists()}
    print(len(scripts), "tests:", ", ".join(scripts), flush=True)
    for mode, settings in {"compiled": {}, **MODES}.items():
        with ThreadPoolExecutor(3) as pool:
            list(pool.map(lambda s: run(f"{s[0]}, {mode}", [*(["cmd", "/c"] if WINDOWS else ["bash"]), s[1]], s[1].parent, settings, True), scripts.items()))
failed = {n: r for n, r in results.items() if r.startswith("FAIL")}
(out / "summary.md").write_text("\n".join(f"- {n}: {r}" for n, r in results.items()) + "\n")
print("RESULT:", f"all {len(results)} runs pass" if not failed else f"{len(failed)} of {len(results)} runs fail: " + "; ".join(f"{n}: {r}" for n, r in failed.items()))
