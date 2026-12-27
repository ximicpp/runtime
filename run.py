"""run.py source|build-before|check-before|build-after|check-after|result <task> <x64|arm64>"""
import json, os, pathlib, re, shutil, subprocess, sys, time

step, task, arch = sys.argv[1:]
kit = pathlib.Path(__file__).resolve().parent
config = json.loads((kit / "tasks.json").read_text())
settings = config[task]
base = settings.get("base", config["base"])
directory = kit / "tasks" / settings.get("directory", task)
MAC = sys.platform == "darwin"
UNIX = MAC or sys.platform == "linux"
system = "osx" if MAC else "linux" if UNIX else "windows"
repo = pathlib.Path(os.environ.get("REPO", r"C:\r"))
results = pathlib.Path(os.environ.get("RESULTS", r"C:\results"))
# Only tasks with one build can have tests of a Release build
flavor = settings.get("configuration", "Release") if "release" in settings and "tests" in settings else "Checked"
layout = repo / f"artifacts/tests/coreclr/{system}.{arch}.{flavor}"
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
    if UNIX:
        run("./build.sh", "-s", subset, "-rc", "Checked", "-lc", "Release", "-arch", arch)
        disk(f"after {subset}")
        return
    arguments = f"/p:Subset={subset} /p:RuntimeConfiguration=Checked /p:LibrariesConfiguration=Release /p:TargetArchitecture={arch}"
    run("powershell", "-ExecutionPolicy", "ByPass", "-NoProfile", "-Command",
        f"& .\\eng\\common\\build.ps1 -msbuildMultiThreaded 0 -restore -build {arguments}; exit $LASTEXITCODE")
    disk(f"after {subset}")


def copy_runtime():
    for name in ("coreclr", "clrinterpreter", "clrjit"):
        name = f"lib{name}.dylib" if MAC else f"lib{name}.so" if UNIX else f"{name}.dll"
        if arch == "x86" and "clrinterpreter" in name and not (product / name).exists():
            continue  # Windows x86 has no interpreter
        # A new file, because macOS kills programs that load a signed library that was overwritten
        (layout / "Tests/Core_Root" / name).unlink(missing_ok=True)
        shutil.copy2(product / name, layout / "Tests/Core_Root" / name)


def check(phase):
    results.mkdir(parents=True, exist_ok=True)
    # A task can use the patches of one directory and the script of another
    verify = kit / "tasks" / settings.get("script", directory.name) / "verify.py"
    command = [sys.executable, "-u", str(verify), "--repo", str(repo), "--phase", phase, "--out", str(results),
               "--core-root", str(layout / "Tests/Core_Root"), "--tests", str(layout), *settings.get("verify", [])]
    # The scripts of the crossgen tests start R2RDump with this .NET, the one of the machine is too old
    dotnet = str(repo / ".dotnet" / ("dotnet" if UNIX else "dotnet.exe"))
    if arch == "x86":  # R2RDump is built for x86, the .NET above can't load it
        dotnet = str(layout / "Tests/Core_Root/corerun.exe")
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


def build_tests():
    for tests in settings["tests"]:
        environment = {"BuildAllTestsAsStandalone": "true"} if tests.get("standalone") else None
        kind = "tree" if tests.get("tree") else "dir"
        if UNIX:
            run("src/tests/build.sh", arch, flavor.lower(), *(f"-{kind}:{d}" for d in tests.get("dirs", [])), *(f"-test:{f}" for f in tests.get("projects", [])), *settings.get("test_arguments", []), env=environment)
            continue
        directories = [a for d in tests.get("dirs", []) for a in (kind, d.replace("/", "\\"))]
        directories += [a for f in tests.get("projects", []) for a in ("test", f.replace("/", "\\"))]
        if arch == "x86":
            # The build sets up the 32-bit compiler twice, with the PATH of the runner the line gets too long for cmd
            keep = ("\\windows", "\\git\\cmd", "\\cmake", "python", "ninja", "chocolatey", "powershell")
            path = ";".join(x for x in os.environ["PATH"].split(";") if any(k in x.lower() for k in keep))
            environment = {**(environment or {}), "PATH": path}
        priority = ("priority", "1") if "-priority1" in settings.get("test_arguments", []) else ()
        run("cmd", "/d", "/c", "src\\tests\\build.cmd", arch, flavor.lower(), *directories, *priority, env=environment)
    disk("with the tests")


def measure_object():
    """Only configures the native build, then compiles one file and shows how long each function takes"""
    run("powershell", "-ExecutionPolicy", "ByPass", "-NoProfile", "-Command",
        "& .\\eng\\common\\build.ps1 -msbuildMultiThreaded 0 -restore -build /p:Subset=clr.runtime /p:ConfigureOnly=true "
        f"/p:Configuration=Release /p:RuntimeConfiguration=Checked /p:TargetArchitecture={arch}; exit $LASTEXITCODE", check=False)
    objects = repo / f"artifacts/obj/coreclr/{system}.{arch}.Checked"
    if not (objects / "build.ninja").exists():
        sys.exit("The build is not configured")
    results.mkdir(parents=True, exist_ok=True)
    script, log = repo / "artifacts/object.cmd", results / "object.log"
    script.write_text(f'call "{repo}\\eng\\native\\init-vs-env.cmd" {arch}\nset _CL_=/Bt+ /d2cgsummary\nninja -v -C "{objects}" "{settings["object"]}"\n')
    limit, started = settings["minutes"], time.time()
    with open(log, "wb") as f:
        process = subprocess.Popen(["cmd", "/d", "/c", str(script)], cwd=repo, stdout=f, stderr=subprocess.STDOUT)
        try:
            state = "compiled" if process.wait(limit * 60) == 0 else "failed"
        except subprocess.TimeoutExpired:
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)])
            state = f"stopped after {limit} minutes"
    print(log.read_text(errors="replace")[-20000:])
    text = f"RESULT: {state}, {time.time() - started:.0f} seconds with the generated headers"
    print(text)
    (results / "after.txt").write_text(text)


def exact_build():
    """Runs one build command unchanged and shows the versions of the compiler and the errors"""
    started = time.time()
    # A command without a platform is for the one of the machine
    command = settings["command"].split() + ([] if "-arch" in settings["command"] else ["-arch", arch])
    code = run(*(["./build.sh"] if UNIX else ["cmd", "/d", "/c", "build.cmd"]), *command, check=False)
    minutes = (time.time() - started) / 60
    disk("after the build")
    versions = set()
    for file in (repo / "artifacts/obj").rglob("CMakeCXXCompiler.cmake"):
        text = file.read_text(errors="replace")
        versions |= {" ".join(re.findall(rf'set\(CMAKE_CXX_COMPILER_{k} "([^"]*)"\)', text)[0] for k in ("ID", "VERSION"))}
    libraries = sorted(f.relative_to(repo).as_posix() for f in (repo / "artifacts/bin/coreclr").glob("*/*clr*interp*") if f.suffix in (".dll", ".so", ".dylib"))
    text = f"RESULT: {'compiled' if code == 0 else 'failed'}, exit code {code}, {minutes:.0f} minutes, compiler {', '.join(sorted(versions)) or 'unknown'}, {', '.join(libraries) or 'no interpreter libraries'}"
    print(text, flush=True)
    results.mkdir(parents=True, exist_ok=True)
    (results / "after.txt").write_text(text)


def single_build():
    """A task with one build only. Its script does everything else"""
    configuration = settings.get("configuration", "Release")
    properties = f"/p:Subset={settings['release']} /p:Configuration=Release /p:RuntimeConfiguration={configuration} /p:TargetArchitecture={arch} {settings.get('arguments', '')}"
    if UNIX:
        code = run("./build.sh", "-s", settings["release"], "-c", "Release", "-rc", configuration, "-arch", arch, *settings.get("arguments", "").split(), check=False)
    else:
        code = run("powershell", "-ExecutionPolicy", "ByPass", "-NoProfile", "-Command",
                   f"& .\\eng\\common\\build.ps1 -msbuildMultiThreaded 0 -restore -build {properties}; exit $LASTEXITCODE", check=False)
    disk("after the build")
    objects = repo / f"artifacts/obj/coreclr/{system}.{arch}.{configuration}"
    if code and (objects / "build.ninja").exists():
        # All errors of the native code in one run, not only the first ones
        results.mkdir(parents=True, exist_ok=True)
        command = ["ninja", "-C", str(objects), "-k", "0"]
        if not UNIX:
            # The first run stops at warnings in the precompiled header. The second one shows the warnings of all files
            script = repo / "artifacts/errors.cmd"
            script.write_text(f'call "{repo}\\eng\\native\\init-vs-env.cmd" {arch}\nninja -C "{objects}" -k 0\nset _CL_=/WX-\nninja -C "{objects}" -k 0\n')
            command = ["cmd", "/d", "/c", str(script)]
        text = subprocess.run(command, cwd=repo, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace").stdout
        (results / "ninja.log").write_text(text, encoding="utf-8")
        errors = list(dict.fromkeys(l.strip() for l in text.splitlines() if re.search(r": (fatal )?error[ :]|: warning (C|LNK)\d|undefined reference|undefined symbol", l)))
        (results / "errors.txt").write_text("\n".join(errors) + "\n", encoding="utf-8")
        print(f"{len(errors)} errors", *errors[:300], sep="\n", flush=True)
    if code:
        sys.exit(f"Failed with exit code {code}")
    if "tests" in settings:
        build_tests()


if step == "source":
    repo.mkdir()
    run("git", "init", "-q")
    run("git", "config", "core.autocrlf", "false")
    run("git", "config", "core.longpaths", "true")
    source = settings.get("source", "https://github.com/dotnet/runtime.git")
    run("git", "remote", "add", "origin", source)  # SourceLink needs it in builds with -ci
    run("git", "fetch", "-q", "--depth", "1", "origin", base)
    run("git", "checkout", "-q", "FETCH_HEAD")
    patches = sorted(directory.glob("*.patch"))
    # "first" is the number of patches that both builds contain
    first = settings.get("first", 0)
    for patches in (patches[:first], patches[first:]) if patches else ():
        if not patches:
            continue
        run("git", "apply", "--index", *patches)
        run("git", "-c", "user.name=check", "-c", "user.email=check@localhost", "commit", "-q", "-m", "patched")
    run("git", "show", "--stat", "--format=")
    if "tree" in settings:
        tree = subprocess.run(["git", "rev-parse", "HEAD^{tree}"], cwd=repo, check=True, capture_output=True, text=True).stdout.strip()
        if tree != settings["tree"]:
            sys.exit(f"The tree is {tree}, not {settings['tree']}")
        print("tree", tree)
    disk("with the sources")
elif step in ("build-before", "check-before") and "release" in settings:
    print("Nothing to do, this task has only one build")
elif step == "build-after" and "program" in settings:
    run(sys.executable, "-u", directory / settings["program"][0], repo, results, *settings["program"][1:], cwd=kit)
elif step == "check-after" and "program" in settings:
    print("Nothing to do")
elif step == "build-after" and "command" in settings:
    exact_build()
elif step == "check-after" and "command" in settings:
    print("Nothing to do")
elif step == "build-after" and "object" in settings:
    measure_object()
elif step == "check-after" and "object" in settings:
    print("Nothing to do")
elif step == "build-after" and "release" in settings:
    single_build()
elif step == "build-before":
    # The new tests stay, only the runtime goes back
    run("git", "checkout", "HEAD~1" if settings.get("first") else base, "--", "src/coreclr")
    build("clr+libs")
    build_tests()
    copy_runtime()
elif step == "build-after":
    run("git", "checkout", "HEAD", "--", "src/coreclr")
    run("git", "status", "--short")
    build(settings.get("after_build", "clr.runtime"))
    copy_runtime()
    if "corelib" in settings.get("after_build", ""):
        shutil.copy2(product / "System.Private.CoreLib.dll", layout / "Tests/Core_Root/System.Private.CoreLib.dll")
    if "clr.tools" in settings.get("after_build", ""):
        compiler = layout / "Tests/Core_Root/crossgen2"
        shutil.rmtree(compiler)
        shutil.copytree(product / "crossgen2-published", compiler)
elif step in ("check-before", "check-after"):
    check(step[6:])
elif step == "result":
    ok, text = True, [f"## {task}, {system} {arch}", ""]
    # The copy of the runtime that a task compares with is too large for the results
    shutil.rmtree(results / "Core_Root_main", ignore_errors=True)
    phases = ("after",) if "release" in settings else ("before", "after")
    for phase in phases:
        file = results / f"{phase}.txt"
        actual = file.read_text().strip() if file.exists() else "did not run"
        expected = settings[phase]
        good = actual.startswith(expected)
        ok &= good
        text += [f"- {phase}: {'as expected' if good else 'NOT as expected'}: `{actual}`"]
    for phase in phases:
        summary = results / phase / "summary.md"
        if summary.exists():
            text += ["", summary.read_text(encoding="utf-8", errors="replace")]
    text = "\n".join(text) + "\n"
    print(text)
    results.mkdir(parents=True, exist_ok=True)
    (results / "result.md").write_text(text, encoding="utf-8")
    if os.environ.get("GITHUB_STEP_SUMMARY"):
        with open(os.environ["GITHUB_STEP_SUMMARY"], "a", encoding="utf-8") as f:
            f.write(text)
    sys.exit(not ok)
else:
    sys.exit(__doc__)
