"""Runs the extended tests nintindexoutofrange (in Directed_1.dll) and newarr (in Directed_ro.dll) with the filter of the merged runner.
Without the fix they must report the wrong results in InterpMode 1 and 3 only, with the fix nowhere."""
import argparse, os, pathlib, subprocess, sys, tempfile

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS = os.name == "nt"
core_root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0")
CASES = [("Directed_1.dll", "nintindexoutofrange", ["when storing JitTest", "when loading JitTest"]), ("Directed_ro.dll", "newarr", ["Test 9 failed"])]
wrong = []
for dll, test, errors in CASES:
    program = next(f for f in tests.rglob(dll) if "Core_Root" not in f.parts and "obj" not in f.parts)
    for mode in ("0", "1", "3"):
        r = subprocess.run([str(corerun), str(program), test], cwd=tempfile.mkdtemp(), env={**base, "DOTNET_InterpMode": mode}, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=1200)
        text = r.stdout.decode(errors="replace")
        (out / f"{test}-{mode}.log").write_text(text, encoding="utf-8")
        found = [e for e in errors if e in text]
        expected = errors if a.phase == "before" and mode != "0" else []
        ran = "Running test" in text and test in text
        ok = ran and found == expected
        if not ok:
            wrong.append(f"{test} InterpMode={mode}")
        print("ok  " if ok else "FAIL", test, f"InterpMode={mode}: exit {r.returncode}, ran {ran}, wrong results: {found or 'none'}", flush=True)
print("RESULT: NOT as expected: " + ", ".join(wrong) if wrong else "RESULT: the errors are reproduced" if a.phase == "before" else "RESULT: all checks pass")
sys.exit(bool(wrong))
