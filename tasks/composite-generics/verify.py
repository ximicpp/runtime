"""Runs the new test readytorun/CompositeUnrelatedGenerics with its generated script, because the script compiles the composite image
with crossgen2. Without the fix the test must crash after crossgen2 has succeeded, with the fix it must pass."""
import argparse, os, pathlib, shutil, subprocess, sys, tempfile

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS = os.name == "nt"
core_root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
name = "CompositeUnrelatedGenerics"
script = next(f for f in tests.rglob(name + (".cmd" if WINDOWS else ".sh")) if "Core_Root" not in f.parts)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0")
MODES = {"default": {}, "TieredCompilation=0": {"DOTNET_TieredCompilation": "0"}, "ReadyToRun=0": {"DOTNET_ReadyToRun": "0"}}
wrong = []
for mode, env in MODES.items():
    folder = pathlib.Path(tempfile.mkdtemp()) / name
    shutil.copytree(script.parent, folder)
    r = subprocess.run((["cmd", "/c"] if WINDOWS else ["bash"]) + [str(folder / script.name)], cwd=folder, env={**base, **env}, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=1200)
    text = r.stdout.decode(errors="replace")
    (out / f"{mode.replace('=', '-')}.log").write_text(text, encoding="utf-8")
    dump = folder / "composite-r2r.dll.r2rdump"
    # The image must have the code this is about, or the test proves nothing
    composite = (folder / "composite-r2r.dll").exists() and dump.exists() and "READYTORUN_FLAG_UnrelatedR2RCode" in dump.read_text(errors="replace")
    crash = a.phase == "before" and mode != "ReadyToRun=0"
    ok = composite and (r.returncode != 0) == crash
    if not ok:
        wrong.append(mode)
    print("ok  " if ok else "FAIL", mode, f"exit {r.returncode}, composite image with unrelated generics {'exists' if composite else 'MISSING'}", *text.strip().splitlines()[-4:], sep="\n     ", flush=True)
print("RESULT: NOT as expected: " + ", ".join(wrong) if wrong else "RESULT: the crash is reproduced" if a.phase == "before" else "RESULT: all checks pass")
sys.exit(bool(wrong))
