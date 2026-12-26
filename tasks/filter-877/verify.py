"""Runs run.py, programs that attack the fix of dotnet/runtime 139877, on three Checked builds: main, only this fix, and this fix
together with the one for the GC slots of interpreted filters. The first two steps of the task build main and both fixes, this script
builds the third one."""
import argparse, os, pathlib, platform, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS = os.name == "nt"
here, repo, core_root, tests = (pathlib.Path(x).resolve() for x in (pathlib.Path(__file__).parent, a.repo, a.core_root, a.tests))
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True)
kept = pathlib.Path(a.out).resolve() / "Core_Root_main"
corerun, runtime = ("corerun.exe", "coreclr.dll") if WINDOWS else ("corerun", "libcoreclr.so")


def finish(text, ok=True):
    print(text)
    sys.exit(not ok)


if a.phase == "before":
    shutil.copytree(core_root, kept, symlinks=True)
    finish("RESULT: main is kept")

# With both fixes. The third build replaces only the runtime
only = out / "work" / "only877"
shutil.copytree(core_root, only, symlinks=True)
arch = tests.name.split(".")[1]
subprocess.run(["git", "apply", "-R", "--include=src/coreclr/*", str(here / "0002-fix6.patch")], cwd=repo, check=True)
subprocess.run(["git", "diff", "--stat", "HEAD"], cwd=repo)
if WINDOWS:
    build = ["powershell", "-ExecutionPolicy", "ByPass", "-NoProfile", "-Command", "& .\\eng\\common\\build.ps1 -msbuildMultiThreaded 0 -restore -build /p:Subset=clr.runtime "
             f"/p:RuntimeConfiguration=Checked /p:LibrariesConfiguration=Release /p:TargetArchitecture={arch}; exit $LASTEXITCODE"]
else:
    build = ["./build.sh", "-s", "clr.runtime", "-rc", "Checked", "-lc", "Release", "-arch", arch]
if subprocess.run(build, cwd=repo).returncode:
    finish("RESULT: the build with only one fix failed", False)
built = repo / "artifacts/bin/coreclr" / tests.name / runtime
(only / runtime).unlink()
shutil.copy2(built, only / runtime)
sizes = {(d / runtime).read_bytes() for d in (kept, only, core_root)}
if len(sizes) != 3:
    finish("RESULT: two of the three builds have the same runtime", False)

work = out / "run"
work.mkdir()
# GCStress C is slow, so only the build with both fixes gets it
command = [sys.executable, "-u", str(here / "run.py"), "-j", "4", f"main={kept}", f"only877={only}", f"new={core_root}:checked"]
process = subprocess.run(command, cwd=work, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
print(process.stdout)
(out / "summary.md").write_text("```\n" + process.stdout[-50000:] + "\n```\n", encoding="utf-8")
failed = {tuple(x.strip() for x in l[5:].split("|")[:3]) for l in process.stdout.splitlines() if l.startswith("FAIL ")}
for f in (work / "out").glob("*.txt"):
    if not any(f.name == f"{program}.{build}.{mode.replace(' ', '-')}.txt" for build, program, mode in failed):
        f.unlink()
counts = [l for l in process.stdout.splitlines() if " fail" in l and " of " in l and not l.startswith("FAIL")]
finish(f"RESULT: {'no failure with the fixes' if process.returncode == 0 else 'failures with the fixes'}; {', '.join(counts)}", process.returncode == 0)
