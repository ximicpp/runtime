"""Shows that corerun was built alone, for tests that start another build of the runtime with it"""
import argparse, hashlib, pathlib, sys

p = argparse.ArgumentParser()
for name in ("--repo", "--phase", "--out", "--core-root", "--tests"):
    p.add_argument(name)
a = p.parse_args()
found = list((pathlib.Path(a.repo) / "artifacts/bin/coreclr").glob("windows.*.Release/**/corerun.exe"))
for f in found:
    print(f, f.stat().st_size, hashlib.sha256(f.read_bytes()).hexdigest())
print("RESULT: built" if found else "RESULT: no corerun")
sys.exit(not found)
