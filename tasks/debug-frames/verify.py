"""A Debug build of the interpreter: deep recursions, the tests of the interpreter, and the size of the frame of InterpExecMethod"""
import argparse, os, pathlib, re, signal, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--jobs", type=int, default=3)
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
    """The beginning of InterpExecMethod shows how much stack it takes"""
    arch = root.parents[1].name.split(".")[1]
    if WINDOWS:
        source = next((repo / "artifacts/obj/coreclr").rglob("cee_wks_core.dir/__/interpexec.cpp.obj"), None)
        dll = next((repo / "artifacts/bin/coreclr").glob("windows.*/coreclr.dll"))
        script = repo / "artifacts/tool.cmd"
        script.write_text(f'@call "{repo}\\eng\\native\\init-vs-env.cmd" {arch} >nul\n@dumpbin /nologo /disasm:nobytes "{source}"\n@dumpbin /nologo /unwindinfo "{dll}"\n')
        lines = subprocess.run(["cmd", "/d", "/c", str(script)], capture_output=True, text=True, errors="replace").stdout.splitlines()
        shown = 0
        for i, line in enumerate(lines):
            if "InterpExecMethod" in line and not line.lstrip().startswith(("0", "call", "bl")) or "InterpExecMethod" in line and re.match(r"\s+[0-9A-F]{8} [0-9A-F]{8}", line):
                shown += 1
                if shown <= 6:
                    print("FRAME", *lines[i:i + 40], "FRAME END", sep="\n", flush=True)
        text = "\n".join(lines)
    else:
        library = next((repo / "artifacts/bin/coreclr").glob("linux.*/libcoreclr.so"))
        symbols = library.with_name("libcoreclr.so.dbg")
        names = subprocess.run(["nm", "-C", str(symbols if symbols.exists() else library)], capture_output=True, text=True).stdout
        text = ""
        for address in {int(m[1], 16) for m in re.finditer(r"^([0-9a-f]+) [tT] InterpExecMethod\(", names, re.M)}:
            text = subprocess.run(["objdump", "-d", "--no-show-raw-insn", f"--start-address={address}", f"--stop-address={address + 160}", str(library)], capture_output=True, text=True).stdout
            print("FRAME", text, "FRAME END", sep="\n", flush=True)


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
        with ThreadPoolExecutor(a.jobs) as pool:
            list(pool.map(lambda s: run(f"{s[0]}, {mode}", [*(["cmd", "/c"] if WINDOWS else ["bash"]), s[1]], s[1].parent, settings, True), scripts.items()))
failed = {n: r for n, r in results.items() if r.startswith("FAIL")}
# What fails only in some modes is more interesting than what fails in all of them, compiled too
names = {n.split(", ")[0] for n in failed}
for n in sorted(names):
    print(f"FAILS {n}:", "; ".join(f"{m.split(', ', 1)[1]} {r}" for m, r in results.items() if m.split(", ")[0] == n), flush=True)
(out / "summary.md").write_text("\n".join(f"- {n}: {r}" for n, r in results.items()) + "\n")
print("RESULT:", f"all {len(results)} runs pass" if not failed else f"{len(failed)} of {len(results)} runs fail: " + "; ".join(f"{n}: {r}" for n, r in failed.items()))
