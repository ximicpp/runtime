"""Runs check.py on each build, then the random programs in random/ on both builds together. For that, the first phase keeps a copy of its Core_Root."""
import os, pathlib, shutil, subprocess, sys

arguments = sys.argv[1:]
value = lambda name: pathlib.Path(arguments[arguments.index(name) + 1]).resolve()
here, core_root, out = pathlib.Path(__file__).resolve().parent, value("--core-root"), value("--out")
phase = arguments[arguments.index("--phase") + 1]
kept = value("--repo").parent / "Core_Root_main"
check = subprocess.run([sys.executable, "-u", str(here / "check.py"), *arguments], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
print(check.stdout, flush=True)
lines = [l for l in check.stdout.splitlines() if l.startswith("RESULT")]
result = lines[-1] if lines else "RESULT: check.py ended without a result"
if phase == "before":
    if kept.exists():
        shutil.rmtree(kept)
    shutil.copytree(core_root, kept, ignore=shutil.ignore_patterns("*.pdb", "*.dbg", "PDB"))
else:
    folder = out / phase / "random"
    folder.mkdir(parents=True, exist_ok=True)
    random = subprocess.run([sys.executable, "-u", str(here / "random" / "run.py"), "-j", "2", f"main={kept}", f"new={core_root}"], cwd=folder, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    print(random.stdout, flush=True)
    (folder / "output.txt").write_text(random.stdout, encoding="utf-8")
    with open(out / phase / "summary.md", "a", encoding="utf-8") as f:
        f.write("\n## Random programs, exit code " + str(random.returncode) + "\n\n```\n" + random.stdout + "\n```\n")
    if random.returncode:
        result = "RESULT: NOT as expected, the random programs fail; " + result.removeprefix("RESULT: ")
print(result)
