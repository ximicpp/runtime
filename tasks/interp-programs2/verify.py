"""25 programs (24 random ones with exceptions, and Grow: the interpreter's stack grows in filters, catch and finally blocks) in three modes with
run.py. The output has to be that of compiled code. Before that, a proof that the bytecode is made by the JIT"""
import argparse, os, pathlib, platform, re, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS, here, root = os.name == "nt", pathlib.Path(__file__).resolve().parent, pathlib.Path(a.core_root).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
dotnet = pathlib.Path(a.repo).resolve() / ".dotnet" / ("dotnet.exe" if WINDOWS else "dotnet")
print(platform.platform(), platform.machine(), subprocess.run(["git", "log", "-1", "--format=%H"], cwd=a.repo, capture_output=True, text=True).stdout, flush=True)
if subprocess.run([sys.executable, str(here / "build.py"), str(root), str(dotnet)]).returncode:
    sys.exit("RESULT: the programs were not compiled")
corerun = str(root / ("corerun.exe" if WINDOWS else "corerun"))
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
programs = sorted(f.stem for f in here.glob("*.dll"))


def run(name, **settings):
    r = subprocess.run([corerun, str(here / f"{name}.dll")], env={**clean, "DOTNET_DbgEnableMiniDump": "0", **{f"DOTNET_{k}": v for k, v in settings.items()}}, stdin=subprocess.DEVNULL, capture_output=True, text=True, errors="replace", timeout=900)
    return r.returncode, r.stdout, r.stderr


bad = []
for name in programs:  # compiled code on this machine, else a difference says nothing about the interpreter
    code, text, errors = run(name)
    if text.split() != (here / f"{name}.txt").read_text().split():
        bad.append(f"{name} compiled")
        print("BAD, compiled", name, code, errors[-500:], flush=True)
lines = {}
for title, settings in (("no optimizer", {"InterpTieredCompilation": "0"}), ("first call", {"InterpTieredCompilation": "2", "InterpTieringThreshold": "1"})):
    lines[title] = [len(re.findall(r"(?m)^ *\d+: JIT compiled ", run(n, InterpMode="1", JitDisasmSummary="1", **settings)[1])) for n in ("Grow", "rx1")]
print("PROOF: methods that the JIT compiled, Grow and rx1:", lines, flush=True)
if not all(y > x + 10 for x, y in zip(*lines.values())):
    bad.append("no proof that the JIT makes the bytecode")
r = subprocess.run([sys.executable, "-u", str(here / "run.py"), str(root)], env=clean, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
print(r.stdout, flush=True)
(out / "run.txt").write_text(r.stdout, encoding="utf-8")
count = re.search(r"(\d+) of (\d+) ok", r.stdout)
if r.returncode or not count or count[1] != count[2] or int(count[2]) != 3 * 25:
    bad.append("run.py: " + (count[0] if count else "no result"))
result = f"RESULT: all right, {len(programs)} programs, {count[0]}, methods compiled by the JIT {lines}" if not bad else f"RESULT: NOT as expected: {bad}"
(out / "summary.md").write_text(result + "\n", encoding="utf-8")
print(result)
sys.exit(bool(bad))
