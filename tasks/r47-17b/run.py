"""run.py REPO RESULTS: the interpreter built once completely (0), then coreclr.dll again with each of the patches in variants (2 contains 1), and all of them timed on
this machine with measure/measure.py"""
import hashlib, os, pathlib, platform, re, shutil, subprocess, sys, time

repo, results = pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve()
here, out = pathlib.Path(__file__).resolve().parent, results / "after"
out.mkdir(parents=True, exist_ok=True)
os.environ["MSBUILDDISABLENODEREUSE"] = "1"
started, summary = time.time(), []
minutes = lambda: (time.time() - started) / 60


def say(text):
    text = f"{text} ({minutes():.0f} min)"
    print(text, flush=True)
    summary.append("- " + text)


def finish(text, code):
    print(text, flush=True)
    (results / "after.txt").write_text(text, encoding="utf-8")
    (out / "summary.md").write_text("\n".join(summary) + "\n", encoding="utf-8")
    sys.exit(code)


def run(*command, cwd=repo):
    print(">", *command, flush=True)
    lines, q = [], subprocess.Popen([str(c) for c in command], cwd=cwd, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    for line in q.stdout:
        print(line, end="", flush=True)
        lines.append(line.rstrip())
    return q.wait(), lines


digest = lambda f: hashlib.sha256(f.read_bytes()).hexdigest()[:16]
say(f"{platform.platform()}, {os.environ.get('PROCESSOR_IDENTIFIER')}, {os.cpu_count()} CPUs")
if run("powershell", "-ExecutionPolicy", "ByPass", "-NoProfile", "-Command", "& .\\eng\\common\\build.ps1 -msbuildMultiThreaded 0 -restore -build /p:Subset=clr+clr.interpjit+libs /p:RuntimeConfiguration=Release /p:LibrariesConfiguration=Release /p:TargetArchitecture=x64 /p:FeatureInterpreter=true; exit $LASTEXITCODE")[0]:
    finish("RESULT: failed, the build", 1)
say("built 0")
if run("cmd", "/d", "/c", r"src\tests\build.cmd", "x64", "release", "tree", r"JIT\interpreter\Optimizer", "priority", "1")[0]:
    finish("RESULT: failed, the tests", 1)
root, objects = repo / "artifacts/tests/coreclr/windows.x64.Release/Tests/Core_Root", repo / "artifacts/obj/coreclr/windows.x64.Release"
made = objects / "dlls/mscoree/coreclr"
shutil.copy2(repo / "artifacts/bin/coreclr/windows.x64.Release/PDB/coreclr.pdb", root / "coreclr.pdb")
say(f"Core_Root is ready, coreclr.dll {digest(root / 'coreclr.dll')}")
script, folders, failed = repo / "artifacts/variant.cmd", {}, []
script.write_text(f'@call "{repo}\\eng\\native\\init-vs-env.cmd" x64\nninja -C "{objects}" dlls/mscoree/coreclr/coreclr.dll\n')
for n in "12":
    if minutes() > 185:
        failed.append(n)
        say(f"{n}: left out, no time")
        continue
    patch = here / f"variants/{n}.patch"
    subprocess.run(["git", "apply", str(patch)], cwd=repo, check=True)
    code, lines = run("cmd", "/d", "/c", script)
    if code:
        failed.append(n)
        errors = list(dict.fromkeys(l.strip()[:300] for l in lines if re.search(r"error [A-Z]*\d+|FAILED:|CMake Error", l)))
        say(f"{n}: does not build, {errors[:8]}")
    else:
        folder = folders[n] = pathlib.Path("C:/v") / n
        folder.mkdir(parents=True)
        for f in ("coreclr.dll", "coreclr.pdb"):
            shutil.copy2(made / f, folder / f)
        say(f"{n}: coreclr.dll {(folder / 'coreclr.dll').stat().st_size} bytes, {digest(folder / 'coreclr.dll')}, compiled {[l.split('.dir')[-1][-40:] for l in lines if 'Building' in l][:6]}")
    subprocess.run(["git", "apply", "-R", str(patch)], cwd=repo, check=True)
hashes = [digest(root / "coreclr.dll"), *(digest(f / "coreclr.dll") for f in folders.values())]
if len(set(hashes)) != len(hashes):
    say(f"two of the builds are equal: {hashes}")
vswhere = r"C:\Program Files (x86)\Microsoft Visual Studio\Installer\vswhere.exe"
studio = subprocess.run([vswhere, "-latest", "-products", "*", "-requires", "Microsoft.VisualStudio.Component.VC.Tools.x86.x64", "-property", "installationPath"], capture_output=True, text=True).stdout.strip()
work = pathlib.Path(r"C:\m")
shutil.copytree(here / "measure", work)
start = work / "start.cmd"
start.write_text(f'@echo off\ncall "{studio}\\VC\\Auxiliary\\Build\\vcvars64.bat"\n"{sys.executable}" -u measure.py {repo} {root} ' + " ".join(f"{n}={f}" for n, f in sorted(folders.items())) + "\n")
for n, f in folders.items():  # so that a later job can measure them again
    shutil.copytree(f, results / "variants" / n)
code, lines = run("cmd", "/d", "/c", start, cwd=work)
(out / "printed.txt").write_text("\n".join(lines), encoding="utf-8")
if (work / "measure-out").exists():
    shutil.copytree(work / "measure-out", out / "measure-out", dirs_exist_ok=True)
summary.extend(["", "```", *lines, "```"])
finish(f"RESULT: {'complete' if not code and not failed else 'NOT complete'}, measure.py ended with {code}, not built: {failed}", code or bool(failed))
