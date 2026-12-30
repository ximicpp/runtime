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
flavor = settings.get("configuration", "Release") if "release" in settings and "tests" in settings else settings.get("runtime", "Checked")
layout = repo / f"artifacts/tests/coreclr/{system}.{arch}.{flavor}"
product = repo / f"artifacts/bin/coreclr/{system}.{arch}.{settings.get('runtime', 'Checked')}"


def run(*command, cwd=repo, env=None, check=True):
    print(">", *command, flush=True)
    code = subprocess.run([str(c) for c in command], cwd=cwd, env={**os.environ, **(env or {})}).returncode
    if code and check:
        sys.exit(f"Failed with exit code {code}")
    return code


def disk(when):
    print(f"Free space {when}: {shutil.disk_usage(repo).free / 2**30:.1f} GB", flush=True)


def install_clang(clang):
    # From the normal package source of Ubuntu
    if int(clang) > 20:
        # Ubuntu 24.04 has none newer than 20, so from the packages of the LLVM project
        run("bash", "-c", "curl -fsSL https://apt.llvm.org/llvm-snapshot.gpg.key | sudo tee /etc/apt/trusted.gpg.d/apt.llvm.org.asc > /dev/null", cwd=kit)
        run("bash", "-c", f"echo 'deb https://apt.llvm.org/noble/ llvm-toolchain-noble-{clang} main' | sudo tee /etc/apt/sources.list.d/llvm-{clang}.list", cwd=kit)
    run("sudo", "apt-get", "update", "-q")
    run("sudo", "apt-get", "install", "-y", "-q", f"clang-{clang}", f"lld-{clang}", f"llvm-{clang}", f"libclang-rt-{clang}-dev")
    run(f"clang-{clang}", "--version")


def uses_interpreter():
    """Does the script of this task switch the interpreter on? "interpreter": false in the task if it doesn't need it"""
    script = kit / "tasks" / settings.get("script", directory.name) / "verify.py"
    return settings.get("interpreter", script.exists() and bool(re.search(r"InterpMode|DOTNET_Interp", script.read_text(encoding="utf-8"))))


def show_build(configuration):
    """An official Release build has no interpreter unless it is asked for, and then every test of the interpreter passes. It happened"""
    cache = repo / f"artifacts/obj/coreclr/{system}.{arch}.{configuration}/CMakeCache.txt"
    lines = [l for l in cache.read_text(errors="replace").splitlines() if re.match(r"FEATURE_INTERPRETER:|HAVE_LTO_AND_PGO|CLR_CMAKE_PGO_OPTIMIZE:|CMAKE_CXX_COMPILER:", l)] if cache.exists() else []
    print("BUILD SETTINGS", configuration, *lines, sep="\n  ", flush=True)
    if configuration == "Release" and uses_interpreter() and not any(re.fullmatch(r"FEATURE_INTERPRETER:\w+=(1|ON|TRUE)", l) for l in lines):
        sys.exit("RESULT: this Release build has no interpreter, but the task tests it. Add /p:FeatureInterpreter=true to its arguments")


def need_pgo(configuration):
    """"pgo": true in a task: the build has to be optimized like the official one, with its profile and link time optimization"""
    if not settings.get("pgo"):
        return
    cache = repo / f"artifacts/obj/coreclr/{system}.{arch}.{configuration}/CMakeCache.txt"
    text = cache.read_text(errors="replace") if cache.exists() else ""
    data = re.search(r"^CLR_CMAKE_OPTDATA_PATH:\w+=(.*)", text, re.M)
    active = bool(re.search(r"^HAVE_LTO_AND_PGO_DATA_SUPPORTED:\w+=1", text, re.M)) if UNIX else True  # Windows: the build itself runs pgocheck.ps1
    print("PGO AND LTO", "are active" if active else "are NOT active", data[1] if data else "without data", flush=True)
    if not active:
        sys.exit("RESULT: this build has no PGO or LTO")


def check_interpreter():
    """With the interpreter on and a wrong name for its library, only a runtime that really uses the interpreter stops"""
    core_root = layout / "Tests/Core_Root"
    corerun = core_root / ("corerun" if UNIX else "corerun.exe")
    if not uses_interpreter() or not corerun.exists():
        return
    environment = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
    environment.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0", DOTNET_InterpMode="3", DOTNET_InterpreterName="missing-on-purpose")
    try:
        made = subprocess.run([str(corerun), str(core_root / "System.Runtime.dll")], env=environment, stdin=subprocess.DEVNULL, capture_output=True, text=True, errors="replace", timeout=120)
        text = made.stdout + made.stderr
    except subprocess.TimeoutExpired:
        text = "timeout"
    works = "Failed to load interpreter" in text
    print("INTERPRETER", "is in this runtime and is used" if works else f"NOT PROVED: {text[-600:]}", flush=True)
    # A build with one compiler loads another library
    if not works and directory.name not in ("one-compiler", "standard-host") and arch != "x86":
        results.mkdir(parents=True, exist_ok=True)
        sys.exit("RESULT: the interpreter doesn't run in this build")


def build(subset):
    more = settings.get("arguments", "")
    if UNIX:
        clang = settings.get("clang")
        if clang and not shutil.which(f"clang-{clang}"):
            install_clang(clang)
        run("./build.sh", "-s", subset, "-rc", settings.get("runtime", "Checked"), "-lc", "Release", "-arch", arch, *([f"-clang{clang}"] if clang else []), *more.split())
        show_build(settings.get("runtime", "Checked"))
        disk(f"after {subset}")
        return
    arguments = f"/p:Subset={subset} /p:RuntimeConfiguration={settings.get('runtime', 'Checked')} /p:LibrariesConfiguration=Release /p:TargetArchitecture={arch} {more}"
    run("powershell", "-ExecutionPolicy", "ByPass", "-NoProfile", "-Command",
        f"& .\\eng\\common\\build.ps1 -msbuildMultiThreaded 0 -restore -build {arguments}; exit $LASTEXITCODE")
    show_build(settings.get("runtime", "Checked"))
    disk(f"after {subset}")


def copy_runtime():
    if settings.get("host") and not UNIX:
        shutil.copy2(product / "corerun.exe", layout / "Tests/Core_Root/corerun.exe")
    for name in ("coreclr", "clrinterpreter", "clrjit", *settings.get("copy", [])):
        name = f"lib{name}.dylib" if MAC else f"lib{name}.so" if UNIX else f"{name}.dll"
        if (arch == "x86" or settings.get("runtime") == "Release") and "clrinterpreter" in name and not (product / name).exists():
            continue  # Windows x86 and a Release build have no interpreter
        # A new file, because macOS kills programs that load a signed library that was overwritten
        (layout / "Tests/Core_Root" / name).unlink(missing_ok=True)
        shutil.copy2(product / name, layout / "Tests/Core_Root" / name)


def check(phase):
    results.mkdir(parents=True, exist_ok=True)
    check_interpreter()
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
    # A second command that needs the output of the first one, without the platform. Only if the first one worked
    if code == 0 and "then" in settings:
        print(f"First command: exit code 0 after {(time.time() - started) / 60:.0f} minutes", flush=True)
        disk("after the first command")
        first, *more = settings["then"].split()
        code = run(*([first] if UNIX else ["cmd", "/d", "/c", first.replace("/", "\\")]), *more, check=False)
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


def show_interpreter_form(configuration, clang):
    """With a new clang every instruction of the interpreter is a function of its own on Arm64. Shows the functions in the build, and in the same file compiled by clang 18"""
    def show(name, file, *arguments):
        names = subprocess.run(["nm", "-C", "--defined-only", str(file)], capture_output=True, text=True).stdout.splitlines()
        handlers = sorted({l.split(" ", 2)[-1].split("(")[0] for l in names if re.search(r"\bHandler_|[Hh]andlers?::|Combin", l)})
        single = [l for l in names if "Handler_" in l]
        print(f"FORM {name}: {len(names)} symbols, {len(single)} functions with Handler_, {len(handlers)} with the names of handlers or combinations, InterpExecMethod: {sum('InterpExecMethod' in l for l in names)}", flush=True)
        print("  for example", handlers[:4], handlers[-8:], flush=True)
        return len(single)

    product = repo / f"artifacts/bin/coreclr/{system}.{arch}.{configuration}"
    library = product / "libcoreclr.so"
    symbols = next((f for f in (product / "libcoreclr.so.dbg", library) if f.exists()))
    print(subprocess.run(["readelf", "-p", ".comment", str(library)], capture_output=True, text=True).stdout, flush=True)
    found = show(f"{symbols.name} of this build, clang {clang}", symbols)
    objects = repo / f"artifacts/obj/coreclr/{system}.{arch}.{configuration}"
    commands = subprocess.run(["ninja", "-C", str(objects), "-t", "commands", "coreclr"], capture_output=True, text=True).stdout.splitlines()
    commands = [c for c in commands if re.search(r"-c \S*interpexec\.cpp$", c.strip())]
    print(len(commands), "commands compile interpexec.cpp")
    for command in commands[:1]:
        for version in (clang, 18):
            target = pathlib.Path(f"/tmp/interpexec-{version}.o")
            text = re.sub(r"-o \S+", f"-o {target}", command.replace(f"clang++-{clang}", f"clang++-{version}"))
            text = re.sub(r"-Werror\S*", "", text)
            if f"clang++-{version}" not in text:
                text = re.sub(r"^\S*clang\S*", f"clang++-{version}", text)
            done = subprocess.run(["bash", "-c", text], cwd=objects, capture_output=True, text=True, errors="replace")
            print(f"interpexec.cpp with clang {version}: exit code {done.returncode}", done.stderr[-1500:], flush=True)
            if done.returncode == 0:
                show(f"interpexec.cpp.o, clang {version}", target)
    if found < 200 and arch == "arm64" and configuration != "Debug":  # On x64 and in Debug builds the product has one large loop
        sys.exit(f"Only {found} functions with Handler_, this is not the form with one function per instruction")


def single_build():
    """A task with one build only. Its script does everything else"""
    configuration = settings.get("configuration", "Release")
    properties = f"/p:Subset={settings['release']} /p:Configuration=Release /p:RuntimeConfiguration={configuration} /p:TargetArchitecture={arch} {settings.get('arguments', '')}"
    if "cmake" in settings:
        properties += f" /p:CMakeArgs={settings['cmake']}"
    if UNIX:
        clang = settings.get("clang")
        if clang:
            install_clang(clang)
        code = run("./build.sh", "-s", settings["release"], "-c", "Release", "-rc", configuration, "-arch", arch, *([f"-clang{clang}"] if clang else []), *settings.get("arguments", "").split(), *(["-cmakeargs", settings["cmake"]] if "cmake" in settings else []), check=False)
        if clang and not code:
            show_interpreter_form(configuration, clang)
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
    show_build(configuration)
    need_pgo(configuration)
    if "tests" in settings:
        build_tests()
    if "il" in settings:
        # The IL tests of the repository, assembled without its test build. They lie beside the other tests, so a kept build contains them
        ilasm = repo / f"artifacts/bin/coreclr/{system}.{arch}.{configuration}" / ("ilasm" if UNIX else "ilasm.exe")
        run(sys.executable, "-u", directory / "il-src/il-build.py", "--repo", repo, "--ilasm", ilasm, "--sdk", repo / ".dotnet", "--out", layout / "il", "--at-least", str(settings["il"]))
        disk("after the IL tests")


if step == "source" and (settings.get("no_source") or os.environ.get("PREBUILT")):
    repo.mkdir()
    print("This task needs no sources")
elif step == "source":
    repo.mkdir()
    if "processor" in settings:
        # The machines differ. On the wrong one, the job ends before it costs anything
        if UNIX:
            name = re.search(r"model name\s*: (.*)", pathlib.Path("/proc/cpuinfo").read_text())[1]
        else:
            import winreg
            name = winreg.QueryValueEx(winreg.OpenKey(winreg.HKEY_LOCAL_MACHINE, r"HARDWARE\DESCRIPTION\System\CentralProcessor\0"), "ProcessorNameString")[0].strip()
        print("PROCESSOR", name, flush=True)
        if settings["processor"] not in name:
            sys.exit(f"RESULT: not a machine with {settings['processor']}")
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
    for clang in settings.get("clangs", []):
        install_clang(clang)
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
    run("git", "checkout", "HEAD~1" if settings.get("first") else base, "--", *settings.get("product", ["src/coreclr"]))
    build(settings.get("before_build", "clr+libs"))
    build_tests()
    copy_runtime()
elif step == "build-after":
    run("git", "checkout", "HEAD", "--", *settings.get("product", ["src/coreclr"]))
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
