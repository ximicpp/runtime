"""The new official test McjInterpretedMethods: it has to fail on main and to pass with the change, also in other modes. Then the older tests of
multi-core JIT with the change"""
import argparse, hashlib, os, pathlib, platform, re, shutil, subprocess, sys, tempfile, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--script-only", action="store_true", help="only the new test, three times with its script")
a = p.parse_args()
WINDOWS, MAC, AFTER = os.name == "nt", sys.platform == "darwin", a.phase == "after"
root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence
evidence = Evidence(out, [root, root / "PDB"], reports=6)
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", flush=True)
for f in sorted(root.iterdir()):
    if re.search(r"^(lib)?(coreclr|clrjit|clrinterpreter)\.(dll|so|dylib)$", f.name):
        print(f"{a.phase}: {f.name} {f.stat().st_size} sha256 {hashlib.sha256(f.read_bytes()).hexdigest()}", flush=True)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
find = lambda name: next(f for f in sorted(tests.rglob(name)) if root not in f.parents and "obj" not in f.parts)
NEW, OWN = "McjInterpretedMethods", {"DOTNET_Interpreter": "McjInterpretedMethods!*"}
states = {}


def run(title, name, env, script):
    file = find(name + ((".cmd" if WINDOWS else ".sh") if script else ".dll"))
    work, log, began = pathlib.Path(tempfile.mkdtemp()) / name, out / f"{re.sub('[^A-Za-z0-9]+', '-', title)}.log", time.time()
    shutil.copytree(file.parent, work)
    command = [*(["cmd", "/d", "/c"] if WINDOWS else ["bash"]), str(work / file.name)] if script else [str(root / ("corerun.exe" if WINDOWS else "corerun")), str(work / file.name)]
    with open(log, "wb") as f:
        try:
            code = subprocess.run(command, cwd=work, env={**base, **env}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, timeout=900).returncode
        except subprocess.TimeoutExpired:
            code = "timeout"
    text = log.read_text(errors="replace")
    states[title] = "pass" if code == (0 if script else 100) else f"fail {code}"
    if states[title] != "pass":
        evidence.crash(title, began, log, wait=15 if MAC else 0)
    print(f"=== {title}: {states[title]}, {time.time() - began:.0f} s", text[-4000:], "=== END", sep="\n", flush=True)
    shutil.rmtree(work.parent, ignore_errors=True)
    return text


if a.script_only:
    counts = [re.findall(r"(?m)^(?:record|play|play-again): the main thread compiled (\d+) methods", run(f"new test {i}", NEW, {}, True)) for i in (1, 2, 3)]
    wanted, state = (["4", "0", "0"], "pass") if AFTER else (["4", "0", "4"], "fail 1")
    good = all(c == wanted for c in counts) and set(states.values()) == {state}
    result = f"RESULT: {('all pass' if AFTER else 'the test fails on main') if good else 'NOT as expected'}, methods {counts}, {states}"
    (out / "summary.md").write_text(result + "\n", encoding="utf-8")
    print(result)
    sys.exit(not good)
text = run("new test", NEW, {}, True)
# The .cmd scripts use delayed expansion, which takes the "!" out of the test's DOTNET_Interpreter. So also without the script
direct = run("new test without its script", NEW, OWN, False)
if AFTER:
    ok = all(re.search(rf"(?m)^{x}: the main thread compiled 0 methods", t) for x in ("play", "play-again") for t in (text, direct))
    for title, env in (("new test InterpMode=1", {**OWN, "DOTNET_InterpMode": "1"}), ("new test InterpMode=3", {**OWN, "DOTNET_InterpMode": "3"}), ("new test JIT", {}), ("new test TieredCompilation=0", {**OWN, "DOTNET_TieredCompilation": "0"})):
        run(title, NEW, env, False)
    for name in ("BasicTestWithMcj", "McjRecorderTimeoutBeforeStop"):
        for mode, env in (("JIT", {}), ("InterpMode=1", {"DOTNET_InterpMode": "1"})):
            run(f"{name} {mode}", name, env, True)
    good = ok and set(states.values()) == {"pass"}
    result = f"RESULT: {'all pass' if good else 'NOT as expected'}, play and play-again {'0 methods' if ok else 'NOT 0 methods'}, {states}"
else:
    count = re.search(r"play-again: the main thread compiled (\d+) methods", direct)
    good = states["new test without its script"] != "pass" and count and count[1] == "4"
    result = f"RESULT: {'the test fails on main' if good else 'NOT as expected on main'}, {states}, play-again {count[1] if count else 'not found'} methods"
(out / "summary.md").write_text(result + "\n", encoding="utf-8")
print(result)
sys.exit("NOT as" in result)
