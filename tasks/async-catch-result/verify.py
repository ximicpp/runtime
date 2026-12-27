"""The new test async/gc-after-catch and the check program AsyncResult.dll in interpreter modes 0, 1 and 3.
Without the fix they should fail in mode 1 (it depends on where the compiler puts the GC frame, so on some platform
main may pass), with the fix everything must pass, also with heap verification and GC stress."""
import argparse, os, pathlib, re, shutil, signal, subprocess, sys, tempfile

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--stress-last", action="store_true", help="the two slow programs at the end, on Linux with the fix only")
a = p.parse_args()
WINDOWS, AFTER = os.name == "nt", a.phase == "after"
core_root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
here = pathlib.Path(__file__).resolve().parent
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
script = next(f for f in tests.rglob("gc-after-catch" + (".cmd" if WINDOWS else ".sh")) if "Core_Root" not in f.parts)
corerun = str(core_root / ("corerun.exe" if WINDOWS else "corerun"))
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0", DOTNET_GCHeapHardLimit="0x80000000")
rows, failures, timeouts = [], [], []
sys.path.insert(0, str(here))
from programs import build
names = sorted(d.name for d in (here / "random/src").iterdir() if d.is_dir())
build(here, a.repo, core_root, [(f"{n}.dll", [f"{n}.cs"], ()) for n in ("AsyncResult", "ResumeCatchAlloc", "ResumeCatchGC")])
build(here / "random", a.repo, core_root, [x for n in names for x in ((f"programs/{n}/Q.dll", ["src/H.cs", f"src/{n}/Q.cs"], None), (f"programs/{n}/P.dll", [f"src/{n}/P.cs"], (f"programs/{n}/Q.dll",)))])

def run(what, settings, must_pass, limit=600):
    """must_pass: True or None (only shown)"""
    if what == "gc-after-catch":
        folder = pathlib.Path(tempfile.mkdtemp()) / what
        shutil.copytree(script.parent, folder)
        command, good = (["cmd", "/c"] if WINDOWS else ["bash"]) + [str(folder / script.name)], 0
    else:
        command, folder, good = [corerun, str(here / (what.split()[0] + ".dll")), what.split()[1]], here, 100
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
    detail = " ".join([x.strip() for x in text.splitlines() if re.search(r"WRONG|Assert|Fatal|FAIL|checks,|calls |wrong of", x)][:4])[:300].replace("|", "/")
    rows.append((title, must_pass, code, ok, detail))
    print("OK " if ok else "BAD", title, "exit", code, detail, flush=True)

for program in ("gc-after-catch", "AsyncResult 5", "ResumeCatchGC 100", "ResumeCatchAlloc 600"):
    run(program, {"InterpMode": "0"}, True)
    run(program, {"InterpMode": "1"}, True if AFTER else None)
    run(program, {"InterpMode": "3"}, True if AFTER else None)
if AFTER:
    for mode in ("1", "3"):
        for i in range(3):
            run("gc-after-catch", {"InterpMode": mode, "GCgen0size": "40000"} if i else {"InterpMode": mode}, True)
        run("AsyncResult 20", {"InterpMode": mode}, True)
        run("AsyncResult 3", {"InterpMode": mode, "HeapVerify": "1"}, True)
        run("AsyncResult 20", {"InterpMode": mode, "GCgen0size": "40000"}, True)
        run("AsyncResult 1", {"InterpMode": mode, "GCStress": "0x3"}, True, 1500)
# Random async programs, compared with twins that are not async. Before the fix the failures are only shown.
name, log = "new" if AFTER else "main", out / "random.log"
work = out / "random"
shutil.copytree(here / "random", work)
with open(log, "wb") as f:
    code = subprocess.run([sys.executable, str(work / "run.py"), "-j", "3", f"{name}={core_root}"], cwd=work, env={**os.environ, **({"WITHOUT_STRESS": "1"} if a.stress_last else {})}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT).returncode
text = log.read_text(errors="replace")
shown = [x.strip() for x in text.splitlines() if x.startswith(name + ":")] or [f"no summary, exit {code}"]
rows.append(("random programs", True if AFTER else None, code, code == 0 and not shown[0].startswith("no summary"), " ".join(shown)[:300].replace("|", "/")))
print(text[-3000:])
# A timeout is not the bug
bad = [x for x in text.splitlines() if x.startswith("FAIL ")]
if not AFTER and any("exit timeout" not in x for x in bad):
    failures.append("random programs")
if not AFTER and any("exit timeout" in x for x in bad):
    timeouts.append("random programs")
good, slow = all(r[3] for r in rows), []
if a.stress_last and AFTER and not WINDOWS:
    import time
    running = []
    for n in ("s1", "s2"):
        settings = {"InterpMode": "1", "GCStress": "3", "GCHeapHardLimit": "0x40000000"}
        f = open(out / f"stress-{n}.log", "w+b")
        running.append((n, f, time.time(), subprocess.Popen([corerun, "P.dll", "0", "1"], cwd=work / "programs" / n, env={**base, "CORE_LIBRARIES": str(core_root), **{"DOTNET_" + k: v for k, v in settings.items()}}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)))
    for n, f, start, process in running:
        try:
            code = process.wait(max(1, start + 3600 - time.time()))
        except subprocess.TimeoutExpired:
            process.kill()
            process.wait()
            code = "timeout"
        f.seek(0)
        print(f.read().decode(errors="replace")[-1500:])
        slow.append(f"{n} " + ("did not end in 60 minutes" if code == "timeout" else f"exit {code} after {time.time() - start:.0f} s at most"))
        good &= code in (100, "timeout")
result = "RESULT: NOT as expected" if not good else "RESULT: all checks pass" if AFTER else "RESULT: the bug is reproduced" if failures else "RESULT: NOT as expected, timeout before the fix: " + "; ".join(timeouts) if timeouts else "RESULT: main passes here, the bug is not visible on this platform"
result += "".join(f"; stress {x}" for x in slow)
(out / "summary.md").write_text("| check | must pass | exit | as expected | detail |\n|---|---|---|---|---|\n" + "".join("| " + " | ".join(str(x) for x in r) + " |\n" for r in rows) + "\n" + result + "\n", encoding="utf-8")
print(result)
sys.exit(not good)
