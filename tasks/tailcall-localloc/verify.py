"""Runs the new test JIT/interpreter/TailCallLocalloc in the interpreter modes 0, 1 and 3. The project selects the methods to interpret. Without the fix it must end with exit code 1, with the fix it must always pass."""
import argparse, os, pathlib, re, shutil, subprocess, sys, tempfile

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS = os.name == "nt"
core_root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
name = "TailCallLocalloc"
script = next(f for f in tests.rglob(name + (".cmd" if WINDOWS else ".sh")) if "Core_Root" not in f.parts)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0")
results = {}
for mode in ['0', '1', '3']:
    for i in range(3 if a.phase == "before" else 3):
        folder = pathlib.Path(tempfile.mkdtemp()) / name
        shutil.copytree(script.parent, folder)
        r = subprocess.run((["cmd", "/c"] if WINDOWS else ["bash"]) + [str(folder / script.name)], cwd=folder, env={**base, "DOTNET_InterpMode": mode}, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=300)
        text = r.stdout.decode(errors="replace")
        (out / f"mode{mode}-{i}.log").write_text(text, encoding="utf-8")
        results.setdefault(mode, []).append("pass" if r.returncode == 0 else "bug" if re.search(r"Actual\s*:\s*1\s*$", text, re.M) else f"OTHER FAILURE, exit {r.returncode}")
        print("mode", mode, i, results[mode][-1], flush=True)
if a.phase == "before":
    ok = "bug" in results["1"]
    print("RESULT: the bug is reproduced" if ok else "RESULT: NOT as expected")
else:
    ok = all(x == "pass" for l in results.values() for x in l)
    print("RESULT: all checks pass" if ok else "RESULT: NOT as expected")
sys.exit(not ok)
