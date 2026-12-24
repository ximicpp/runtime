"""run.py source|build-before|check-before|build-after|check-after|result <task> <x64|arm64>"""
import json, os, pathlib, shutil, subprocess, sys

step, task, arch = sys.argv[1:]
kit = pathlib.Path(__file__).resolve().parent
config = json.loads((kit / "tasks.json").read_text())
base, settings = config["base"], config[task]
LINUX = sys.platform == "linux"
system = "linux" if LINUX else "windows"
repo = pathlib.Path(os.environ.get("REPO", r"C:\r"))
results = pathlib.Path(os.environ.get("RESULTS", r"C:\results"))
layout = repo / f"artifacts/tests/coreclr/{system}.{arch}.Checked"
product = repo / f"artifacts/bin/coreclr/{system}.{arch}.Checked"


def run(*command, cwd=repo, env=None, check=True):
    print(">", *command, flush=True)
    code = subprocess.run([str(c) for c in command], cwd=cwd, env={**os.environ, **(env or {})}).returncode
    if code and check:
        sys.exit(f"Failed with exit code {code}")
    return code


def disk(when):
    print(f"Free space {when}: {shutil.disk_usage(repo).free / 2**30:.1f} GB", flush=True)


def build(subset):
    if LINUX:
        run("./build.sh", "-s", subset, "-rc", "Checked", "-lc", "Release", "-arch", arch)
        disk(f"after {subset}")
        return
    arguments = f"/p:Subset={subset} /p:RuntimeConfiguration=Checked /p:LibrariesConfiguration=Release /p:TargetArchitecture={arch}"
    run("powershell", "-ExecutionPolicy", "ByPass", "-NoProfile", "-Command",
        f"& .\\eng\\common\\build.ps1 -msbuildMultiThreaded 0 -restore -build {arguments}; exit $LASTEXITCODE")
    disk(f"after {subset}")


def copy_runtime():
    for name in ("coreclr", "clrinterpreter", "clrjit"):
        name = f"lib{name}.so" if LINUX else f"{name}.dll"
        shutil.copy2(product / name, layout / "Tests/Core_Root" / name)


def check(phase):
    results.mkdir(parents=True, exist_ok=True)
    verify = kit / "tasks" / task / "verify.py"
    command = [sys.executable, "-u", str(verify), "--repo", str(repo), "--phase", phase, "--out", str(results),
               "--core-root", str(layout / "Tests/Core_Root"), "--tests", str(layout)]
    # The scripts of the crossgen tests start R2RDump with this .NET, the one of the machine is too old
    dotnet = str(repo / ".dotnet" / ("dotnet" if LINUX else "dotnet.exe"))
    process = subprocess.Popen(command, cwd=repo, env={**os.environ, "__TestDotNetCmd": dotnet}, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    lines = []
    for line in process.stdout:
        print(line, end="", flush=True)
        lines.append(line.rstrip())
    process.wait()
    last = next((l for l in reversed(lines) if l.startswith("RESULT")), lines[-1] if lines else "no output")
    (results / f"{phase}.txt").write_text(last + "\n")
    # The programs that the script compiled are not needed any more
    shutil.rmtree(results / phase / "work", ignore_errors=True)


if step == "source":
    repo.mkdir()
    run("git", "init", "-q")
    run("git", "config", "core.autocrlf", "false")
    run("git", "config", "core.longpaths", "true")
    run("git", "fetch", "-q", "--depth", "1", "https://github.com/dotnet/runtime.git", base)
    run("git", "checkout", "-q", "FETCH_HEAD")
    run("git", "apply", "--index", *sorted((kit / "tasks" / task).glob("*.patch")))
    run("git", "-c", "user.name=check", "-c", "user.email=check@localhost", "commit", "-q", "-m", "patched")
    run("git", "show", "--stat", "--format=")
    disk("with the sources")
elif step == "build-before":
    # The new tests stay, only the runtime goes back
    run("git", "checkout", base, "--", "src/coreclr")
    build("clr+libs")
    for tests in settings["tests"]:
        environment = {"BuildAllTestsAsStandalone": "true"} if tests.get("standalone") else None
        if LINUX:
            run("src/tests/build.sh", arch, "checked", *(f"-dir:{d}" for d in tests["dirs"]), env=environment)
            continue
        directories = [a for d in tests["dirs"] for a in ("dir", d.replace("/", "\\"))]
        run("cmd", "/d", "/c", "src\\tests\\build.cmd", arch, "checked", *directories, env=environment)
    disk("with the tests")
    copy_runtime()
elif step == "build-after":
    run("git", "checkout", "HEAD", "--", "src/coreclr")
    run("git", "status", "--short")
    build("clr.runtime")
    copy_runtime()
elif step in ("check-before", "check-after"):
    check(step[6:])
elif step == "result":
    ok, text = True, [f"## {task}, {system} {arch}", ""]
    for phase in ("before", "after"):
        file = results / f"{phase}.txt"
        actual = file.read_text().strip() if file.exists() else "did not run"
        expected = settings[phase]
        good = actual.startswith(expected)
        ok &= good
        text += [f"- {phase}: {'as expected' if good else 'NOT as expected'}: `{actual}`"]
    for phase in ("before", "after"):
        summary = results / phase / "summary.md"
        if summary.exists():
            text += ["", summary.read_text()]
    text = "\n".join(text) + "\n"
    print(text)
    results.mkdir(parents=True, exist_ok=True)
    (results / "result.md").write_text(text)
    if os.environ.get("GITHUB_STEP_SUMMARY"):
        with open(os.environ["GITHUB_STEP_SUMMARY"], "a") as f:
            f.write(text)
    sys.exit(not ok)
else:
    sys.exit(__doc__)
