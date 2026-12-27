"""The new test async/throw-after-suspend and the program async-retbuf.dll (caller) with AsyncCallee.dll (callee).
Without the fix both fail when only the callee is interpreted, with the fix everything must pass."""
import argparse, os, pathlib, re, shutil, signal, subprocess, sys, tempfile

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS, AFTER = os.name == "nt", a.phase == "after"
core_root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
here = pathlib.Path(__file__).resolve().parent
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
script = next(f for f in tests.rglob("throw-after-suspend" + (".cmd" if WINDOWS else ".sh")) if "Core_Root" not in f.parts)
corerun = str(core_root / ("corerun.exe" if WINDOWS else "corerun"))
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0", DOTNET_GCHeapHardLimit="0x80000000")
rows, failures, timeouts = [], [], []
sys.path.insert(0, str(here))
from programs import build
build(here, a.repo, core_root, [("AsyncCallee.dll", ["AsyncCallee.cs"], None), ("async-retbuf.dll", ["async-retbuf.cs"], ("AsyncCallee.dll",)),
                                ("suspend-and-throw.dll", ["suspend-and-throw.cs"], None), ("each.dll", ["each.cs"], ("suspend-and-throw.dll",))])

def run(what, settings, must_pass, limit=600):
    """must_pass: True or None (only shown)"""
    if what == "throw-after-suspend":
        folder = pathlib.Path(tempfile.mkdtemp()) / what
        shutil.copytree(script.parent, folder)
        command, good = (["cmd", "/c"] if WINDOWS else ["bash"]) + [str(folder / script.name)], 0
    else:
        command, folder, good = [corerun, str(here / f"{what}.dll")], here, 100
    title = " ".join([what] + [f"{k}={v}" for k, v in settings.items()])
    log = out / (f"{len(rows) + 1:02}-" + re.sub(r"[^\w]+", "-", title) + ".log")
    # Output goes to a file: a program that is left over would keep a pipe open and this script would wait forever
    with open(log, "wb") as f:
        process = subprocess.Popen(command, cwd=folder, env={**base, **{"DOTNET_" + k: v for k, v in settings.items()}}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
        try:
            code = process.wait(limit)
        except subprocess.TimeoutExpired:
            code = "timeout"
            if WINDOWS:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
            else:
                os.killpg(process.pid, signal.SIGKILL)
            process.wait(60)
    text = log.read_text(errors="replace")
    # Before the fix, a failure is the bug, a hang is not
    ok = must_pass is None or code == good
    if must_pass is None and code not in (good, "timeout"):
        failures.append(title)
    if code == "timeout":
        timeouts.append(title)
    detail = " ".join([x.strip() for x in text.splitlines() if re.search(r"WRONG|Assert|Fatal|FAIL|PASS|three", x)][:4])[:300].replace("|", "/")
    rows.append((title, must_pass, code, ok, detail))
    print("OK " if ok else "BAD", title, "exit", code, detail, flush=True)

CALLEE, CALLER = {"Interpreter": "AsyncCallee:*"}, {"Interpreter": "Program:*"}
run("async-retbuf", {}, True)
run("async-retbuf", {"InterpMode": "1"}, True)
run("async-retbuf", {"InterpMode": "3"}, True)
run("async-retbuf", CALLER, True)  # interpreted caller, compiled callee
expected = True if AFTER else None
run("throw-after-suspend", {}, expected)  # the script sets DOTNET_Interpreter
run("async-retbuf", CALLEE, expected)
run("async-retbuf", {**CALLEE, "TieredCompilation": "0"}, expected)
run("each", {"Interpreter": "SuspendAndThrow:*"}, expected)  # prints all three structs
if AFTER:
    run("throw-after-suspend", {"TieredCompilation": "0"}, True)
    run("throw-after-suspend", {"InterpMode": "1"}, True)
    run("throw-after-suspend", {"InterpMode": "3"}, True)
    for x in ({"HeapVerify": "1"}, {"GCgen0size": "40000"}):
        for y in (CALLEE, CALLER, {"InterpMode": "1"}, {"InterpMode": "3"}):
            run("async-retbuf", {**y, **x}, True)
    run("throw-after-suspend", {"GCStress": "0x3"}, True, 1500)
good = all(r[3] for r in rows)
result = "RESULT: NOT as expected" if not good else "RESULT: all checks pass" if AFTER else "RESULT: the bug is reproduced" if any(x.startswith("throw-after-suspend") for x in failures) and any(x.startswith("async-retbuf") for x in failures) else "RESULT: NOT as expected, timeout before the fix: " + "; ".join(timeouts) if timeouts else "RESULT: NOT as expected, only these fail before the fix: " + ("; ".join(failures) or "none")
(out / "summary.md").write_text("| check | must pass | exit | as expected | detail |\n|---|---|---|---|---|\n" + "".join("| " + " | ".join(str(x) for x in r) + " |\n" for r in rows) + "\n" + result + "\n", encoding="utf-8")
print(result)
sys.exit(not good)
