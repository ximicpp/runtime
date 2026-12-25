"""Runs four new tests in the merged program JIT/Regression_ro_2: each alone, and all tests of the program together, compiled and interpreted.
Without the fixes, each new test must fail where it is interpreted, and in no other way."""
import argparse, os, pathlib, re, subprocess, sys, tempfile, time
import xml.etree.ElementTree as ET
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS = os.name == "nt"
core_root, tests, out = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve(), pathlib.Path(a.out).resolve() / a.phase
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
(out / "work").mkdir(parents=True)
program = next(f for f in tests.rglob("Regression_ro_2.dll") if "Core_Root" not in f.parts)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), CORE_LIBRARIES=str(core_root), DOTNET_DbgEnableMiniDump="0", DOTNET_TieredCompilation="0")
MODES = {"compiled": {}, "InterpMode=1": {"DOTNET_InterpMode": "1"}, "InterpMode=3": {"DOTNET_InterpMode": "3"}}
# new test -> the modes in which it fails without the fix
NEW = {"Runtime_137659": ("InterpMode=1", "InterpMode=3"), "Runtime_137662": ("InterpMode=1", "InterpMode=3"),
       "Runtime_137664": ("InterpMode=1", "InterpMode=3"), "Runtime_137665": ("InterpMode=3",)}


def start(test, mode):
    """Returns exit code, {test: pass|fail|skip}, first assert, seconds. The program can return 100 although a test failed"""
    log = out / f"{test or 'all'}-{re.sub(r'[^a-zA-Z0-9]+', '-', mode)}.log"
    directory = pathlib.Path(tempfile.mkdtemp(dir=out / "work"))
    begin = time.time()
    with open(log, "wb") as f:
        process = subprocess.Popen([str(corerun), str(program), *([test] if test else [])], cwd=directory, env={**base, **MODES[mode]}, stdout=f, stderr=subprocess.STDOUT)
        try:
            code = process.wait(300 if test else 1500)
        except subprocess.TimeoutExpired:
            if WINDOWS:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
            process.kill()
            process.wait()
            code = "timeout"
    text = log.read_text(errors="replace")
    found = {}
    for word, name in re.findall(r"^\d\d:\d\d:\d\d\.\d+ (Running|Passed|Failed) test: (.+?)\s*$", text, re.M):
        # A test that only started is the one that ended the program
        found[name] = {"Running": "fail", "Passed": "pass", "Failed": "fail"}[word]
    for file in directory.glob("*.testResults.xml"):
        for t in ET.parse(file).iter("test"):
            if t.get("result") == "Skip":
                found[t.get("name")] = "skip"
    asserts = [l.strip() for l in text.splitlines() if re.search(r"Assert failure|ASSERT FAILED|CONTRACT VIOLATION|^Stack overflow", l)]
    return code, found, (asserts or [""])[0][:160], round(time.time() - begin, 1)


def show(code):
    return f"0x{code & 0xFFFFFFFF:08X}" if WINDOWS and isinstance(code, int) and code != 100 else str(code)


def alone(item):
    test, mode = item
    code, found, first, seconds = start(test, mode)
    states = [s for n, s in found.items() if test in n]
    state = states[0] if len(states) == 1 else f"found {len(states)} times"
    # The failed localloc throws only in the interpreter
    expected = "fail" if a.phase == "before" and mode in NEW[test] else "skip" if test == "Runtime_137659" and mode == "compiled" else "pass"
    ok = state == expected and code != "timeout" and (expected == "fail" or (code == 100 and not first))
    print("ok  " if ok else "FAIL", test, mode, state, show(code), first, flush=True)
    return test, mode, ok, state, show(code), first, seconds


def together(mode):
    code, found, first, seconds = start(None, mode)
    failed = sorted(n for n, s in found.items() if s == "fail")
    new = [n for n in failed if any(t in n for t in NEW)]
    count = {s: list(found.values()).count(s) for s in ("pass", "fail", "skip")}
    # The compiled run must be clean. Interpreted, other tests can fail for reasons of their own, these are only listed
    ok = code == 100 and not new and (mode != "compiled" or not failed)
    print("ok  " if ok else "FAIL", "all tests", mode, count, show(code), first, *failed, flush=True)
    return "all tests", mode, ok, f"{count['pass']} pass, {count['fail']} fail, {count['skip']} skip", show(code), " ".join(failed)[:600] or first, seconds


with ThreadPoolExecutor(3) as pool:
    rows = list(pool.map(alone, [(t, m) for t in NEW for m in MODES]))
    # Without the fixes a new test ends the interpreted program
    rows += pool.map(together, MODES if a.phase == "after" else ["compiled"])
wrong = [f"{r[0]} {r[1]}" for r in rows if not r[2]]
if wrong:
    result = "RESULT: NOT as expected: " + "; ".join(wrong)
elif a.phase == "before":
    result = f"RESULT: the problems are reproduced, all {len(rows)} checks as expected"
else:
    result = f"RESULT: all {len(rows)} checks pass"
table = "\n".join("| " + " | ".join(str(c) for c in r) + " |" for r in rows)
(out / "summary.md").write_text(f"| test | mode | as expected | result | exit code | first assert or failed tests | seconds |\n|---|---|---|---|---|---|---|\n{table}\n\n{result}\n", encoding="utf-8")
print(result)
sys.exit(bool(wrong))
