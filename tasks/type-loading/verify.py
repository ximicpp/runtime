"""Runs the official tests of the type loader, of reflection and of generics with four builds: Checked and Release, each without and with
the patches. A test counts as failed if it fails with the patches only, also when it runs again.
--versions name=directory ... uses existing builds instead (each directory is a Core_Root)"""
import argparse, glob, os, pathlib, shutil, subprocess, sys, tempfile, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--versions", nargs="*")
p.add_argument("--sdk", help="directory of the .NET SDK")
p.add_argument("--timeout", type=int, default=400)
p.add_argument("--least", type=int, default=600, help="fail if there are fewer tests")
a = p.parse_args()
WINDOWS = os.name == "nt"
repo, out, tests = (pathlib.Path(x).resolve() for x in (a.repo, a.out, a.tests))
out /= a.phase
work = out / "work"
work.mkdir(parents=True)
system = "windows" if WINDOWS else "osx" if sys.platform == "darwin" else "linux"
exe = ".exe" if WINDOWS else ""
script = ".cmd" if WINDOWS else ".sh"
lines, failures, count = [], [], 0


def show(line):
    lines.append(line)
    print(line, flush=True)
    (out / "summary.md").write_text("\n".join(lines) + "\n", encoding="utf-8")


def command(*c):
    print(">", *c, flush=True)
    subprocess.run([str(x) for x in c], cwd=repo, check=True)


# --- the four builds
def ninja(arch, configuration):
    objects = repo / f"artifacts/obj/coreclr/{system}.{arch}.{configuration}"
    if WINDOWS:
        file = work / "build.cmd"
        file.write_text(f'call "{repo}\\eng\\native\\init-vs-env.cmd" {arch}\nninja -C "{objects}" coreclr\nexit /b %ERRORLEVEL%\n')
        command("cmd", "/d", "/c", file)
    else:
        command("ninja", "-C", objects, "coreclr")
    return objects / "dlls/mscoree/coreclr" / ("coreclr.dll" if WINDOWS else "libcoreclr.so")


def core_root(name, product, library):
    """A copy of Core_Root with the files of one build. Files that don't change are links, they need no space"""
    target = work / "versions" / name
    shutil.copytree(a.core_root, target, copy_function=os.link)
    for f in [*(x for x in product.iterdir() if x.is_file()), library]:
        # Symbols are not needed
        if f.suffix.lower() in (".pdb", ".dbg", ".lib", ".a") or f != library and not (target / f.name).exists():
            continue
        (target / f.name).unlink(missing_ok=True)
        shutil.copy2(f, target / f.name)
    return target


if a.versions:
    versions = {k: pathlib.Path(v).resolve() for k, v in (x.split("=", 1) for x in a.versions)}
else:
    arch = next((repo / "artifacts/bin/coreclr").glob(f"{system}.*.Checked")).name.split(".")[1]
    if WINDOWS:
        command("powershell", "-ExecutionPolicy", "ByPass", "-NoProfile", "-Command", "& .\\eng\\common\\build.ps1 -msbuildMultiThreaded 0 -restore -build "
                f"/p:Subset=clr /p:Configuration=Release /p:RuntimeConfiguration=Release /p:TargetArchitecture={arch}; exit $LASTEXITCODE")
    else:
        command("./build.sh", "-s", "clr", "-c", "Release", "-rc", "Release", "-arch", arch)
    versions, builds = {}, [(c, repo / f"artifacts/bin/coreclr/{system}.{arch}.{c}") for c in ("Checked", "Release")]
    for state, commit in (("patched", "HEAD"), ("main", "HEAD~1")):
        command("git", "checkout", "-q", commit, "--", "src/coreclr")
        for configuration, product in builds:
            versions[f"{configuration} {state}"] = core_root(f"{configuration}-{state}", product, ninja(arch, configuration))
    command("git", "checkout", "-q", "HEAD", "--", "src/coreclr")
    libraries = [(d / ("coreclr.dll" if WINDOWS else "libcoreclr.so")).read_bytes() for d in versions.values()]
    if len(set(libraries)) != 4:
        sys.exit("RESULT: two of the builds have the same runtime")
configurations = sorted({n.split()[0] for n in versions})
free = shutil.disk_usage(work).free / 2**30
show(f"{', '.join(versions)}; {os.cpu_count()} CPUs, {free:.0f} GB free\n")

# --- running
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}


def run(version, dll, *arguments, settings={}, timeout=a.timeout):
    root = versions[version]
    directory = tempfile.mkdtemp(dir=work)
    log = pathlib.Path(directory) / "output.txt"
    with open(log, "wb") as f:
        process = subprocess.Popen([str(root / ("corerun" + exe)), str(dll), *map(str, arguments)], cwd=directory, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS,
                                   env={**clean, "CORE_ROOT": str(root), "CORE_LIBRARIES": str(root), "DOTNET_DbgEnableMiniDump": "0", **settings})
        try:
            code = process.wait(timeout)
        except subprocess.TimeoutExpired:
            if WINDOWS:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
            else:
                os.killpg(process.pid, 9)
            process.wait()
            code = "timeout"
    text = log.read_text(errors="replace")
    shutil.rmtree(directory, ignore_errors=True)
    return code, text


# --- all types of the framework, and several instantiations of each generic type
sdk = pathlib.Path(a.sdk) if a.sdk else repo / ".dotnet"
framework = glob.glob(str(sdk / "shared/Microsoft.NETCore.App/*"))[-1]
references = [f for f in glob.glob(framework + "/*.dll") if pathlib.Path(f).name.startswith(("System", "netstandard", "mscorlib")) and "Native" not in f]
response = work / "csc.rsp"
response.write_text("\n".join(["-nologo", "-optimize+", "-langversion:preview", "-nowarn:CS0649,CS0169", f'-out:"{work / "AllTypes.dll"}"', *(f'-r:"{f}"' for f in references),
                               f'"{pathlib.Path(__file__).resolve().parent / "AllTypes.cs"}"']), encoding="utf-8")
command(sdk / ("dotnet" + exe), glob.glob(str(sdk / "sdk/*/Roslyn/bincore/csc.dll"))[-1], "-noconfig", f"@{response}")


def all_types(configuration):
    results = []
    for state in ("main", "patched"):
        version, start = f"{configuration} {state}", time.time()
        files = sorted(f for f in versions[version].glob("*.dll") if f.name.startswith(("System.", "Microsoft.")) and "Native" not in f.name)
        table = work / f"{configuration}-{state}.txt"
        code, text = run(version, work / "AllTypes.dll", *files, settings={"XOUT": str(table), "XMAPS": "1"}, timeout=2400)
        last = text.strip().splitlines()[-1] if text.strip() else "no output"
        results.append((code, last, table.read_bytes() if table.exists() else b""))
        show(f"- {version}: exit code {code}, {last}, {len(results[-1][2]) / 1e6:.1f} MB of interface tables, {time.time() - start:.0f} s")
    main, patched = results
    if main[0] != 100 or patched != main or len(main[2]) < 1000000:
        failures.append(f"all types {configuration}")
        for state, r in zip(("main", "patched"), results):
            print(f"--- {state}", r[1])
        different = [(x, y) for x, y in zip(main[2].splitlines(), patched[2].splitlines()) if x != y]
        show(f"  {len(different)} different lines, the first ones: {[tuple(z.decode(errors='replace')[:200] for z in d) for d in different[:5]]}")


show("All types of the framework, with their interfaces and the methods that implement them:\n")
for configuration in configurations:
    count += 1
    all_types(configuration)

# --- the official tests
programs = {}
for f in tests.rglob("*" + script):
    dll = next((d for d in (f.with_suffix(".dll"), f.with_suffix(".exe")) if d.exists()), None)
    if dll and pathlib.Path(a.core_root).resolve() not in f.parents and work not in f.parents:
        programs[str(f.relative_to(tests).with_suffix("")).replace("\\", ".").replace("/", ".")] = dll


def variables(dll):
    """The variables that the project of a test sets, from its script"""
    import re
    text = dll.with_suffix(script).read_text(errors="replace")
    return {k: v.strip().strip("'\"") for k, v in re.findall(r"^(?:set|export) (DOTNET_\w+)=([^\"\r\n]*)", text, re.M) if "%" not in v and "$" not in v}


def one(name, configuration):
    dll, settings = programs[name], variables(programs[name])
    main, patched = (run(f"{configuration} {state}", dll, settings=settings) for state in ("main", "patched"))
    again = ""
    if patched[0] != 100 and main[0] == 100 or patched[0] == 100 and main[0] != 100:
        # The number of failures of 10 more runs each
        again = [sum(run(f"{configuration} {state}", dll, settings=settings)[0] != 100 for _ in range(10)) for state in ("main", "patched")]
    return name, configuration, main, patched, again


show(f"\n{len(programs)} official tests: " + ", ".join(f"{d} {sum(n.startswith(d) for n in programs)}" for d in ("Loader", "reflection", "JIT", "Regressions", "baseservices")) + "\n")
if len(programs) < a.least:
    failures.append(f"only {len(programs)} tests")
both, done = {c: [] for c in configurations}, 0
with ThreadPoolExecutor(3) as pool:
    for name, configuration, main, patched, again in pool.map(lambda x: one(*x), [(n, c) for c in configurations[::-1] for n in sorted(programs)]):
        done += 1
        count += 1
        if done % 100 == 0:
            print(done, "done", flush=True)
        if main[0] != 100 and patched[0] != 100:
            both[configuration].append(name.split(".")[-1])
        if not again:
            continue
        new = patched[0] != 100 and again[1] > again[0]
        show(f"- {'**new failure**' if new else 'not stable'}: {configuration} {name}: main {main[0]}, patched {patched[0]}, then main failed {again[0]} and patched {again[1]} of 10 times")
        print("--- main", main[1][-1500:], "--- patched", patched[1][-3000:], "---", sep="\n", flush=True)
        if new:
            failures.append(f"{configuration} {name}")
for configuration, names in both.items():
    show(f"- {configuration}: {len(programs)} tests, {len(names)} fail with main and with the patches: {', '.join(names) or 'none'}")
if len(both[configurations[0]]) > len(programs) / 10:
    failures.append("many tests fail with main")
result = f"RESULT: all {count} checks pass" if not failures else f"RESULT: {len(failures)} of {count} checks fail: " + ", ".join(failures[:20])
show("\n" + result)
sys.exit(bool(failures))
