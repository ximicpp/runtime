"""Keeps the corerun without the change, then runs both, the new one and the kept one, in turns with the same runtime"""
import hashlib, pathlib, shutil, subprocess, sys

arguments = sys.argv[1:]
value = lambda name: pathlib.Path(arguments[arguments.index(name) + 1])
kept, corerun = value("--repo").resolve().parent / "corerun-before", value("--core-root") / "corerun.exe"
print("corerun", hashlib.sha256(corerun.read_bytes()).hexdigest(), corerun.stat().st_size, flush=True)
if arguments[arguments.index("--phase") + 1] == "before":
    kept.mkdir(exist_ok=True)
    shutil.copy2(corerun, kept)
    print("RESULT: corerun kept")
    sys.exit()
if (kept / "corerun.exe").read_bytes() == corerun.read_bytes():
    sys.exit("RESULT: corerun was not built again")
script = pathlib.Path(__file__).resolve().parent.parent / "interp-main/verify.py"
sys.exit(subprocess.run([sys.executable, "-u", str(script), *arguments, "--second-host", str(kept), "--second-name", "Unpatched"]).returncode)
