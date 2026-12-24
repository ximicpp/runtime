"""Assembles the IL tests of the runtime repo that have a [Fact], without its test build, and runs each one with the interpreter bytecode
from the JIT: made at the first call of a method, and made in the background while the method runs. A test that fails runs again with the
other bytecode compiler and as compiled code. Only a test that passes with both of these counts as a failure.

python iltests.py --repo <runtime repo> --core-root <directory with corerun> --ilasm <ilasm> --sdk <.NET SDK> --out <new directory>
"""
import argparse, collections, os, pathlib, re, shutil, subprocess, sys, tempfile, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "core-root", "ilasm", "sdk", "out"):
    p.add_argument(f"--{name}", required=True, type=pathlib.Path)
p.add_argument("--at-least", type=int, default=0, help="fail if fewer tests than this can be built")
p.add_argument("--jobs", type=int, default=max(os.cpu_count() or 2, 2))
p.add_argument("--timeout", type=int, default=180)
p.add_argument("--only", default="", help="regular expression for the names of the tests")
a = p.parse_args()
WINDOWS = os.name == "nt"
sys.stdout.reconfigure(errors="replace")
here = pathlib.Path(__file__).resolve().parent
repo, core_root, ilasm, sdk, out = (x.resolve() for x in (a.repo, a.core_root, a.ilasm, a.sdk, a.out))
tests = repo / "src/tests"
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
dotnet = sdk / ("dotnet.exe" if WINDOWS else "dotnet")
optimizer = next((f for f in core_root.iterdir() if re.match(r"(lib)?clrjit_universal_interp_\w+\.(dll|so|dylib)$", f.name)), None)
for f in (tests / "JIT", corerun, ilasm, dotnet):
    if not f.exists():
        sys.exit(f"RESULT: {f} does not exist")
if not optimizer:
    sys.exit(f"RESULT: no optimizer in {core_root}")
if out.exists():
    sys.exit(f"{out} exists already")
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
OLD = {"DOTNET_InterpMode": "1", "DOTNET_Interpreter": "*"}
NEW = {**OLD, "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1"}  # every method gets the new bytecode at its first call
MODES = {"new": NEW, "background": {**NEW, "DOTNET_InterpTieredCompilation": "1"}, "old": OLD, "jit": {"DOTNET_TieredCompilation": "0"}}
# Tests that may fail, with the reason
KNOWN = {"JIT.Methodical.Arrays.misc.arrres_il_r": "expects that an object can be collected right after its last use. Not guaranteed, fails in unoptimized compiled code too"}
(out / "logs").mkdir(parents=True)
(out / "lib").mkdir()
lines = []


def finish(result, bad):
    (out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
    print(result)
    sys.exit(bool(bad))


# 1. What the tests need: the attributes, the test library, and a program that calls the methods with a [Fact]
csc = sorted((sdk / "sdk").glob("*/Roslyn/bincore/csc.dll"))[-1]
refs = sorted((sdk / "packs/Microsoft.NETCore.App.Ref").glob("*/ref/net*"))[-1]
(out / "refs.rsp").write_text("\n".join(f'-r:"{r}"' for r in sorted(refs.glob("*.dll"))), encoding="utf-8")


def compile(target, sources, *extra):
    r = subprocess.run([str(dotnet), str(csc), "-noconfig", "-nologo", "-nostdlib", "-unsafe", "-optimize+", "-langversion:preview", "-nowarn:CS0436,CS1701,CS8632", f"@{out / 'refs.rsp'}",
                        *extra, f"-out:{target}", *map(str, sources)], env=clean, capture_output=True, text=True, errors="replace")
    return "" if r.returncode == 0 else (r.stdout + r.stderr)[:2000] or f"exit code {r.returncode}"


xunit, extensions, library, host = out / "lib/xunit.core.dll", out / "lib/Microsoft.DotNet.XUnitExtensions.dll", out / "lib/TestLibrary.dll", out / "lib/ILHost.dll"
common = tests / "Common/CoreCLRTestLibrary"
used = [common / f"{n}.cs" for n in ("PlatformDetection", "Utilities", "CoreClrConfigurationDetection", "Vectors", "Generator", "Logging", "TestFramework", "XPlatformUtils")]
for target, sources, extra in ((xunit, [here / "host/Xunit.cs"], ["-t:library"]),
                               (extensions, [here / "host/XUnitExtensions.cs"], ["-t:library", f"-r:{xunit}"]),
                               (library, [*used, here / "host/Assert.cs"], ["-t:library", f"-r:{xunit}"]),
                               (host, [here / "host/ILHost.cs"], [])):
    error = compile(target, sources, *extra)
    if error:
        finish(f"RESULT: {target.name} can't be compiled: {error}", True)

# 2. The projects. $(...) is only replaced where the IL tests use it
text_of = lambda f: f.read_text(encoding="utf-8-sig", errors="replace")


def items(project, kind):
    found = []
    for item in re.findall(rf'<{kind} Include="([^"]+)"', text_of(project)):
        item = item.replace("$(MSBuildProjectName)", project.stem).replace("$(MSBuildThisFileDirectory)", "").replace("$(TestSourceDir)", str(tests) + "/").replace("\\", "/")
        if "$(" not in item and "*" not in item:
            found.append(pathlib.Path(os.path.normpath(project.parent / item)))
    return found


def build(project):
    """Builds one project into its own directory and returns its library, the libraries that it references, and an error"""
    target = out / "projects" / str(project.relative_to(tests).with_suffix("")).replace("\\", ".").replace("/", ".") / f"{project.stem}.dll"
    target.parent.mkdir(parents=True, exist_ok=True)
    sources = items(project, "Compile") or [project.with_suffix(".cs" if project.suffix == ".csproj" else ".il")]
    if project.suffix == ".csproj":
        return target, compile(target, sources, "-t:library", f"-r:{xunit}", f"-r:{library}")
    r = subprocess.run([str(ilasm), "-quiet", "-nologo", "-dll", "-optimize", f"-include:{project.parent}", f"-output:{target}", *map(str, sources)],
                       cwd=project.parent, capture_output=True, text=True, errors="replace")
    return target, "" if r.returncode == 0 and target.exists() else (r.stdout + r.stderr)[-2000:] or f"exit code {r.returncode}"


start = time.time()
roots = [f for f in sorted((tests / "JIT").rglob("*.ilproj")) if any(s.exists() and "FactAttribute" in text_of(s) for s in items(f, "Compile"))]
needs, todo = {}, list(roots)
while todo:
    f = todo.pop()
    if f not in needs:
        needs[f] = [r for r in items(f, "ProjectReference") if r.exists() and common not in r.parents]
        todo += needs[f]
name_of = lambda f: str(f.relative_to(tests).with_suffix("")).replace("\\", ".").replace("/", ".")
if a.only:
    roots = [f for f in roots if re.search(a.only, name_of(f))]
wanted, todo = set(), list(roots)
while todo:
    f = todo.pop()
    if f not in wanted:
        wanted.add(f)
        todo += needs[f]
with ThreadPoolExecutor(a.jobs) as pool:
    built = dict(zip(sorted(wanted), pool.map(build, sorted(wanted))))


def libraries(project, seen=None):
    seen = seen if seen is not None else {}
    if project not in seen:
        seen[project] = built[project]
        for r in needs[project]:
            libraries(r, seen)
    return seen


ready, broken = {}, []
for f in roots:
    all_ = libraries(f)
    error = next((e for _, e in all_.values() if e), "")
    if error:
        broken.append((name_of(f), error))
        continue
    for library_, _ in all_.values():
        if library_.parent != built[f][0].parent:
            shutil.copy2(library_, built[f][0].parent)
    ready[name_of(f)] = built[f][0]
print(f"{len(ready)} of {len(roots)} tests built in {time.time() - start:.0f} s", flush=True)
lines += [f"- {len(ready)} of {len(roots)} IL tests built"]
(out / "not-built.txt").write_text("\n".join(f"{n}\n{e}\n" for n, e in broken), encoding="utf-8")
for n, e in broken[:10]:
    print("not built:", n, " ".join(e.split())[:200])
if len(ready) < a.at_least or not ready:
    finish(f"RESULT: only {len(ready)} tests can be built, at least {a.at_least} are expected", True)

# 3. Run them
base = {**clean, "CORE_ROOT": str(core_root), "CORE_LIBRARIES": str(core_root), "ILHOST": str(out / "lib"), "DOTNET_DbgEnableMiniDump": "0"}


def run(name, mode, extra={}):
    log = out / "logs" / f"{name}.{mode}.log"
    directory = tempfile.mkdtemp(dir=out)
    with open(log, "wb") as f:
        process = subprocess.Popen([str(corerun), str(host), str(ready[name])], cwd=directory, env={**base, **MODES[mode], **extra}, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
        try:
            code = process.wait(a.timeout)
        except subprocess.TimeoutExpired:
            if WINDOWS:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
            else:
                os.killpg(process.pid, 9)
            process.wait()
            code = "timeout"
    shutil.rmtree(directory, ignore_errors=True)
    text = log.read_text(errors="replace")
    if code == 100:
        log.unlink()
    elif len(text) > 40000:
        log.write_text(text[:20000] + "\n...\n" + text[-20000:], encoding="utf-8")
    return f"0x{code & 0xFFFFFFFF:08X}" if WINDOWS and isinstance(code, int) and code != 100 else str(code), text


def one(name):
    codes = {m: run(name, m)[0] for m in ("new", "background")}
    if not passed(codes):
        codes.update({m: run(name, m)[0] for m in ("old", "jit")})
    return name, codes


def passed(codes):
    return codes["new"] == codes["background"] == "100"


def kind(codes):
    if passed(codes):
        return "pass"
    if codes["jit"] != "100":
        return "also as compiled code"
    return "only with the bytecode of the JIT" if codes["old"] == "100" else "with both bytecode compilers"


# Is the bytecode really made by the JIT?
sample = next(iter(ready))
traced = len(re.findall(r"^interpjit: compiled ", run(sample, "new", {"DOTNET_InterpJitTrace": "1"})[1], re.M))
lines += [f"- {traced} methods of {sample} have bytecode from the JIT", ""]
if not traced:
    finish("RESULT: the JIT makes no bytecode", True)
start, results, failures = time.time(), {}, []
with ThreadPoolExecutor(a.jobs) as pool:
    for name, codes in pool.map(one, ready):
        results[name] = codes
        if kind(codes) not in ("pass", "also as compiled code"):
            only = codes["old"] == "100"
            print("known" if name in KNOWN else "FAIL" if only else "fails with both bytecode compilers", name, codes, flush=True)
            if only and name not in KNOWN:
                failures.append(name)
        if len(results) % 200 == 0:
            print(f"{len(results)} of {len(ready)}, {time.time() - start:.0f} s", flush=True)
kinds = collections.Counter(map(kind, results.values()))
lines += [f"- {kinds['pass']} tests pass", *(f"- {n} fail {k}" for k, n in sorted(kinds.items()) if k != "pass")]
lines += [f"- known: {n} {why}" for n, why in KNOWN.items() if n in results and not passed(results[n])]
lines += ["", "| test | JIT bytecode | the same in the background | other bytecode | compiled |", "|---|---|---|---|---|"]
lines += [f"| {n} | {c['new']} | {c['background']} | {c['old']} | {c['jit']} |" for n, c in results.items() if not passed(c)]
print(dict(kinds), f"{time.time() - start:.0f} s")
finish(f"RESULT: {len(failures)} IL tests fail only with the bytecode of the JIT: " + ", ".join(failures[:10]) if failures else f"RESULT: all {len(results)} IL tests pass or fail in the same way without the bytecode of the JIT", failures)
