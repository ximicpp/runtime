"""run18.py with main (phase before) and with the change (phase after)"""
import argparse, hashlib, os, pathlib, platform, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
here, repo, root, kept = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve(), pathlib.Path(r"C:\main-root")
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
digest = lambda folder: ", ".join(f"{n} {hashlib.sha256((folder / n).read_bytes()).hexdigest()[:12]}" for n in ("coreclr.dll", "clrinterpreter.dll", "clrjit.dll"))
if a.phase == "before":
    shutil.copytree(root, kept)
    print(f"RESULT: main is kept, {digest(kept)}")
    sys.exit()
print(platform.platform(), platform.machine(), platform.processor(), os.cpu_count(), "CPUs", f"\nmain {digest(kept)}\nfix {digest(root)}", flush=True)
q = subprocess.Popen([sys.executable, "-u", str(here / "run18.py"), "--dotnet", str(repo / ".dotnet"), "--tests", str(repo / "src/tests"), f"main={kept}", f"fix={root}", "-j", "3", "-o", str(out / "out")], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
lines = []
for line in q.stdout:
    print(line, end="", flush=True)
    lines.append(line.rstrip())
code = q.wait()
for f in sorted((out / "out").glob("*.txt")):
    if ".main." in f.name and not (f.name.startswith("T.dll") or f.name.startswith("m18.dll_2.")):
        continue  # how main ends is the same in the other cases
    if "exit 100" not in f.read_text(encoding="utf-8", errors="replace"):
        print(f"=== {f.name}", f.read_text(encoding="utf-8", errors="replace")[-1200:], "=== END", sep="\n", flush=True)
result = f"RESULT: {'no failure with the change' if code == 0 else 'NOT as expected'}, exit code {code}"
(out / "summary.md").write_text("\n".join(["```", *lines, "```", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(code)
