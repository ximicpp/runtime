"""Runs the new test tracing/eventpipe/rundownunload with its generated script. Without the fix the process must crash in at least one
of 5 runs, with the fix all 10 must pass."""
import argparse, os, pathlib, re, shutil, subprocess, sys, tempfile

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS = os.name == "nt"
core_root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
name = "rundownunload"
script = next(f for f in tests.rglob(name + (".cmd" if WINDOWS else ".sh")) if "Core_Root" not in f.parts)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0")
results = []
for i in range(5 if a.phase == "before" else 10):
    folder = pathlib.Path(tempfile.mkdtemp()) / name
    shutil.copytree(script.parent, folder)
    r = subprocess.run((["cmd", "/c"] if WINDOWS else ["bash"]) + [str(folder / script.name)], cwd=folder, env=base, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=1800)
    text = r.stdout.decode(errors="replace")
    (out / f"{i}.log").write_text(text, encoding="utf-8")
    results.append(r.returncode)
    print(i, "exit", r.returncode, *[x for x in text.splitlines() if re.search(r"Fatal|FAIL|Assert|exit code|Unhandled", x)][:6], sep="\n  ", flush=True)
ok = all(x == 0 for x in results) if a.phase == "after" else any(results)
print("RESULT: NOT as expected" if not ok else "RESULT: all checks pass" if a.phase == "after" else "RESULT: the bug is reproduced")
sys.exit(not ok)
