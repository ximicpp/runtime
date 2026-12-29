"""run.py: the new tests of several interpreter fixes on main and on all fixes together, three times in each setting"""
import argparse, hashlib, os, pathlib, platform, re, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--only", default=".*")
p.add_argument("--repeats", default="3")
a = p.parse_args()
here, repo, root, tests, kept = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve(), pathlib.Path(r"C:\main-root")
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
digest = lambda folder: hashlib.sha256((folder / "coreclr.dll").read_bytes()).hexdigest()[:16]
if a.phase == "before":
    shutil.copytree(root, kept)
    # Next to the build with the fixes, for jobs that keep their build
    shutil.copytree(root, repo / "artifacts/bin/coreclr/main-root")
    print(f"RESULT: main is kept, coreclr.dll {digest(kept)}")
    sys.exit()
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", f"main {digest(kept)}, all {digest(root)}", flush=True)
if digest(kept) == digest(root):
    sys.exit("RESULT: NOT as expected, both runtimes are equal")
managed, missing = pathlib.Path(r"C:\t"), []
managed.mkdir()
for name in ("gc-after-catch", "throw-after-suspend", "stackoverflow", "DelegateTargetLifetime", "CollectAfterCatch", "ExceptionsFromCalls", "gc-while-suspending", "OpenVirtualDelegateGC"):
    found = [f for f in sorted(tests.rglob(name + ".dll")) if root not in f.parents and "obj" not in f.relative_to(tests).parts and "IL-CG2" not in f.parts]
    print(name, *found, flush=True)
    if found:
        shutil.copytree(max(found, key=lambda f: f.parent.name == name).parent, managed / name)
    else:
        missing.append(name)
csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
(out / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in [*root.glob("System*.dll"), *root.glob("xunit*.dll")] if ".Native" not in f.name))
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}


def compiled(target, *arguments):
    target.parent.mkdir(exist_ok=True)
    subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-unsafe+", "-warn:0", "-langversion:preview", f"-out:{target}", f"@{out / 'refs.rsp'}", *map(str, arguments)], check=True, env=clean)


compiled(managed / "MF/MFN.dll", "-target:library", here / "src/MFN.cs")
compiled(managed / "MF/MF.dll", f"-r:{managed / 'MF/MFN.dll'}", here / "src/MF.cs")
compiled(managed / "Runtime_137664/Runtime_137664.dll", here / "src/Main137664.cs", repo / "src/tests/JIT/Regression_ro_2/Runtime_137664.cs")
lines, q = [], subprocess.Popen([sys.executable, "-u", str(here / "run.py"), "-j", str(os.cpu_count()), "-r", a.repeats, "--only", a.only, "-o", str(out / "out"), "--tests", str(managed), f"main={kept}", f"all={root}"], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
for line in q.stdout:
    print(line, end="", flush=True)
    lines.append(line.rstrip())
q.wait()
# One output of every test and setting on main and with the fixes, the first of three
for f in sorted((out / "out").glob("*.0.*.txt")):
    text = f.read_text(encoding="utf-8", errors="replace")
    print(f"=== {f.stem}", text[-1500:] if len(text) < 6000 else text[:1500] + "\n...\n" + text[-1000:], "=== END", sep="\n", flush=True)
nothing = [l for l in lines if "PROVES NOTHING" in l]
good = q.returncode == 0 and not missing and not any("NOT FOUND" in l for l in lines)
result = f"RESULT: {'no failure with the fixes' if good else 'NOT as expected'}, exit code {q.returncode}, not built {missing}, {nothing or 'every test fails on main in some setting'}"
(out / "summary.md").write_text("\n".join(["```", *lines, "```", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(not good)
