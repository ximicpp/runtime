"""Checks the Release build of v11.0.1 with the interpreter bytecode generator."""
import argparse, pathlib, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
here, out = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.out)
code = subprocess.run([sys.executable, "-u", str(here / "prepare/prepare.py"), "--repo", a.repo, "--dest", str(out.parent / "interp-11.0.1"), "--out", str(out / a.phase)]).returncode
version = out.parent / "interp-11.0.1/VERSION.json"
if version.exists():
    shutil.copy2(version, out)
sys.exit(code)
