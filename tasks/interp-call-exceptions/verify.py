"""Runs JIT/interpreter as compiled code and with every interpreter mode, with the new test that the patch adds to it.
Without the fix, the new test must fail whenever it is interpreted, and in no other way."""
import argparse, os, pathlib, re, subprocess, sys, tempfile, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS = os.name == "nt"
patch = next(pathlib.Path(__file__).resolve().parent.glob("*.patch")).read_text(encoding="utf-8")
new_test = re.search(r"^\+    public static void (Test\w+)\(\)", patch, re.M)[1]
core_root, tests, out = pathlib.Path(a.core_root), pathlib.Path(a.tests), pathlib.Path(a.out) / a.phase
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
(out / "work").mkdir(parents=True)
tester = next(f for f in tests.rglob("InterpreterTester.dll") if "Core_Root" not in f.parts)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), CORE_LIBRARIES=str(core_root), DOTNET_DbgEnableMiniDump="0")
INTERPRETED = {"DOTNET_Interpreter": "RunInterpreterTests", "DOTNET_TieredCompilation": "0"}
program = tester.with_name("Interpreter.dll")
# name -> program, variables, whether the test is interpreted
RUNS = {"compiled, no tiering": (program, {"DOTNET_TieredCompilation": "0"}, False),
        "compiled, tiering": (program, {}, False),
        **{f"interpreted, InterpMode={m}": (program, {**INTERPRETED, "DOTNET_InterpMode": str(m)}, True) for m in range(4)},
        # It skips its test without this variable
        "InterpreterTester": (tester, {"DOTNET_TieredCompilation": "0"}, True)}


def run(item):
    name, (dll, env, interpreted) = item
    log = out / (re.sub(r"\W+", "-", name) + ".log")
    start = time.time()
    with open(log, "wb") as f:
        process = subprocess.Popen([str(corerun), str(dll)], cwd=tempfile.mkdtemp(dir=out / "work"), env={**base, **env}, stdout=f, stderr=subprocess.STDOUT)
        try:
            code = process.wait(300)
        except subprocess.TimeoutExpired:
            if WINDOWS:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
            process.kill()
            process.wait()
            code = "timeout"
    text = log.read_text(errors="replace")
    asserts = [l.strip() for l in text.splitlines() if re.search(r"Assert failure|ASSERT FAILED|CONTRACT VIOLATION", l)]
    in_new_test = f"{new_test}(" in text
    if interpreted and a.phase == "before":
        # InterpreterTester starts Interpreter.dll in another process and may not show its output
        ok = code not in (100, "timeout") and (in_new_test or dll == tester)
    else:
        ok = code == 100 and not asserts
    shown = f"0x{code & 0xFFFFFFFF:08X}" if WINDOWS and isinstance(code, int) and code != 100 else str(code)
    print("ok  " if ok else "FAIL", name, shown, "stack trace shows the new test" if in_new_test else "", *asserts[:1], flush=True)
    return name, ok, shown, in_new_test, (asserts or [""])[0][:200], round(time.time() - start, 1)


with ThreadPoolExecutor(3) as pool:
    rows = list(pool.map(run, RUNS.items()))
wrong = [r[0] for r in rows if not r[1]]
if wrong:
    result = "RESULT: NOT as expected: " + "; ".join(wrong)
elif a.phase == "before":
    result = f"RESULT: the problem is reproduced, all {len(rows)} checks as expected"
else:
    result = f"RESULT: all {len(rows)} checks pass"
table = "\n".join(f"| {n} | {ok} | {code} | {'yes' if t else ''} | {x} | {s} |" for n, ok, code, t, x, s in rows)
(out / "summary.md").write_text(f"New test: {new_test}\n\n| run | as expected | exit code | fails in the new test | first assert | seconds |\n|---|---|---|---|---|---|\n{table}\n\n{result}\n", encoding="utf-8")
print(result)
sys.exit(bool(wrong))
