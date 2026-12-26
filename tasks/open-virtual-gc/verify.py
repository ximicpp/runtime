"""Runs the new test JIT/interpreter/OpenVirtualDelegateGC with its generated script. The test is a race between a call and a GC: without the
fix it must fail in at least one of 10 runs, with the fix it must pass in all 20."""
import argparse, os, pathlib, re, shutil, subprocess, sys, tempfile, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS = os.name == "nt"
core_root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
name = "OpenVirtualDelegateGC"
script = next(f for f in tests.rglob(name + (".cmd" if WINDOWS else ".sh")) if "Core_Root" not in f.parts)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0")
results = []
for i in range(10 if a.phase == "before" else 20):
    folder = pathlib.Path(tempfile.mkdtemp()) / name
    shutil.copytree(script.parent, folder)
    start = time.time()
    r = subprocess.run((["cmd", "/c"] if WINDOWS else ["bash"]) + [str(folder / script.name)], cwd=folder, env=base, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=300)
    text = r.stdout.decode(errors="replace")
    (out / f"{i}.log").write_text(text, encoding="utf-8")
    # The number of calls that wrote to the old address, from the message of Assert.Equal
    wrong = re.search(r"Actual:\s+(\d+)", text) if r.returncode else None
    results.append("pass" if r.returncode == 0 else f"{wrong[1]} wrong calls" if wrong and int(wrong[1]) <= 1000 else f"OTHER FAILURE, exit {r.returncode}")
    print(i, results[-1], f"{time.time() - start:.1f} s", flush=True)
bug = any("wrong calls" in x for x in results)
if a.phase == "before":
    ok = bug  # the wrong writes can also crash the process
    print("RESULT: the bug is reproduced" if ok else "RESULT: NOT as expected")
else:
    ok = all(x == "pass" for x in results)
    print("RESULT: all checks pass" if ok else "RESULT: NOT as expected")
sys.exit(not ok)
