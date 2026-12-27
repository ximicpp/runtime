"""Runs the new test readytorun/mvid-check-versioning with its generated script, because the script compiles the image with crossgen2.
Without the fix the test must fail and show the result of the old library version, with the fix it must pass."""
import argparse, os, pathlib, shutil, subprocess, sys, tempfile

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS = os.name == "nt"
core_root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
name = "mvid-check-versioning"
script = next(f for f in tests.rglob(name + (".cmd" if WINDOWS else ".sh")) if "Core_Root" not in f.parts)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0")
MODES = {"default": {}, "TieredCompilation=0": {"DOTNET_TieredCompilation": "0"}, "ReadyToRun=0": {"DOTNET_ReadyToRun": "0"}, "InterpMode=1": {"DOTNET_InterpMode": "1"}, "InterpMode=3": {"DOTNET_InterpMode": "3"}}
wrong = []
for mode, env in MODES.items():
    folder = pathlib.Path(tempfile.mkdtemp()) / name
    shutil.copytree(script.parent, folder)
    r = subprocess.run((["cmd", "/c"] if WINDOWS else ["bash"]) + [str(folder / script.name)], cwd=folder, env={**base, **env}, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=1800)
    text = r.stdout.decode(errors="replace")
    (out / f"{mode.replace('=', '-')}.log").write_text(text, encoding="utf-8")
    compiled = (folder / "IL_DLLS" / (name + ".dll")).exists() and "failed with exitcode" not in text
    if a.phase == "before":
        ok = compiled and r.returncode != 0 and "42 1 InsideBubble" in text and "MVID mismatch" not in text
    else:
        ok = compiled and "MVID mismatch" in text and "END EXECUTION - PASSED" in text
    if not ok:
        wrong.append(mode)
    print("ok  " if ok else "FAIL", mode, f"exit {r.returncode}", *text.strip().splitlines()[-8:], sep="\n     ", flush=True)
print("RESULT: NOT as expected: " + ", ".join(wrong) if wrong else "RESULT: the fault is reproduced" if a.phase == "before" else "RESULT: all checks pass")
sys.exit(bool(wrong))
