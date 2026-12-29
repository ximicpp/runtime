"""The new tests of three fixes in the settings of src/tests/Common/testenvironment.proj, with official3.py. main: without the fixes, trio: with all three.
--part plain: all settings without GC stress, both builds. stress-tester and stress-rest: with GC stress, only trio. x86: only the test CollectInFilter"""
import argparse, hashlib, os, pathlib, platform, re, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--part", required=True)
p.add_argument("--only", help="only these settings, a regular expression")
a = p.parse_args()
here, root, tests, kept = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve(), pathlib.Path(r"C:\main-root") if os.name == "nt" else pathlib.Path(a.repo).resolve().parent / "main-root"
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
X = ".cmd" if os.name == "nt" else ".sh"
LIBRARY = "coreclr.dll" if os.name == "nt" else "libcoreclr.dylib" if sys.platform == "darwin" else "libcoreclr.so"
digest = lambda folder: hashlib.sha256((folder / LIBRARY).read_bytes()).hexdigest()[:16]
if a.phase == "before":
    shutil.copytree(root, kept, symlinks=True)
    print(f"RESULT: main is kept, coreclr.dll {digest(kept)}")
    sys.exit()
roots = [f"trio={root}"]
if a.part in ("plain", "x86"):
    if digest(kept) == digest(root):
        sys.exit("RESULT: NOT as expected, both runtimes are equal")
    roots.insert(0, f"main={kept}")
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", *(f"{r} coreclr.dll {digest(pathlib.Path(r.split('=')[1]))}" for r in roots), flush=True)
TESTER, FILTER, SLOTS = (x + X for x in ("JIT/interpreter/InterpreterTester/InterpreterTester", "baseservices/exceptions/unittests/CollectInFilter/CollectInFilter", "one/Runtime_137662/Runtime_137662"))
names = {"plain": (TESTER, FILTER, SLOTS), "stress-tester": (TESTER,), "stress-rest": (FILTER, SLOTS), "stress": (TESTER, FILTER, SLOTS), "x86": (FILTER,)}[a.part]
wanted = {"plain": "(?i)(?!.*gcstress).*", "x86": "(?i)(?!.*interp).*"}.get(a.part, "(?i).*gcstress.*")
wanted = a.only or wanted
project = pathlib.Path(a.repo) / "src/tests/Common/testenvironment.proj"
if not project.exists():  # with the build of another job there are no sources, this is the file of the same commit
    project.parent.mkdir(parents=True)
    shutil.copy2(here / project.name, project)
if SLOTS in names:
    folder = (tests / SLOTS).parent
    shutil.copytree(next(f for f in sorted((tests / "JIT/Regression_ro_2").rglob("Regression_ro_2" + X)) if "obj" not in f.parts).parent, folder)
    shutil.copy2(here / ("one-test" + X), folder / ("Runtime_137662" + X))
missing = [t for t in names if not (tests / t).exists()]
if missing:
    print("found instead:", *(f for t in missing for f in tests.rglob(pathlib.PurePath(t).name)))
    sys.exit(f"RESULT: NOT as expected, no {missing}")
command = [sys.executable, "-u", str(here / "official3.py"), "-j", str(os.cpu_count()), "-r", wanted, "-o", str(out / "official"), "--repo", a.repo, "--tests", str(tests), *roots, "--", *names]
lines, q = [], subprocess.Popen(command, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
for line in q.stdout:
    print(line, end="", flush=True)
    lines.append(line.rstrip())
q.wait()
table = [re.match(r"(\S+)\s+(main|trio)\s+right\s+(\d+), skipped\s+(\d+), fails\s+(\d+)", l) for l in lines]
table = {(m[1], m[2]): tuple(map(int, m.groups()[2:])) for m in table if m}
# The complete output of one run of each kind, as proof of what ran, and of the failures of trio
shown = set()
for f in sorted((out / "official").glob("*.txt")):
    test, build, setting = f.stem.split(".", 2)
    failed = any(l.startswith(f"{test} {build} {setting} ") for l in lines)
    if failed or (test, build) not in shown and "interpmode" in setting.lower() or a.part == "x86" and (test, build) not in shown:
        shown.add((test, build))
        print(f"=== {f.stem}", f.read_text(errors="replace")[-5000:], "=== END", sep="\n", flush=True)
wrong = [f"{t} {b}: {v}" for (t, b), v in table.items() if b == "trio" and (v[2] or not v[0]) or b == "main" and not v[2]]
if len(table) != len(names) * len(roots) or q.returncode:
    wrong.append(f"{len(table)} rows, exit code {q.returncode}")
result = f"RESULT: {'all right' if not wrong else f'NOT as expected: {wrong}'}, (right, skipped, fails) {table}"
(out / "summary.md").write_text("\n".join(["```", *(l for l in lines if l.strip()), "```", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(wrong))
