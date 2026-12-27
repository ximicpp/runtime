"""Three small programs: structs passed by reference to compiled code, results of async methods, and with --beside the depth of nine kinds of recursion in two builds"""
import argparse, pathlib, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument("--" + name, required=True)
p.add_argument("--beside", default="", help="the Core_Root of the earlier build, for the depth")
a = p.parse_args()
here, out, failures = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.out) / a.phase, []
out.mkdir(parents=True, exist_ok=True)


def step(name, *command):
    print("==", name, flush=True)
    if subprocess.run([sys.executable, "-u", str(here / command[0]), *command[1:]]).returncode:
        failures.append(name)


step("compile", "build_programs.py", "--repo", a.repo, "--core-root", a.core_root, "--out", str(out / "work"))
if not failures:
    step("programs", "run.py", "programs", "--programs", str(out / "work"), "--core-root", a.core_root, "--tests", ".", "--out", str(out / "programs"))
    if a.beside:
        step("depth", "depth.py", "--programs", str(out / "work"), "--out", str(out / "depth"), f"earlier={a.beside}", f"this={a.core_root}")
        # The last column is the ratio of the two builds
        low = [l for l in (out / "depth/depth.tsv").read_text().splitlines()[1:] if float(l.split("\t")[-1]) < 0.95]
        print("LESS DEPTH:", low or "none", flush=True)
        if low:
            failures.append("depth")
print("RESULT: all programs pass" if not failures else f"RESULT: fails: {', '.join(failures)}")
sys.exit(bool(failures))
