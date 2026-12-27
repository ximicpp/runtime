"""Assembles the IL tests of the runtime repo that have a [Fact], without its test build. purerun.py --il <out> runs them.

python il-build.py --repo <runtime repo> --ilasm <ilasm> --sdk <.NET SDK, normally <repo>/.dotnet> --out <new directory> [--at-least 2400] [--only <regex>]

ilasm is in artifacts/bin/coreclr/<os>.<arch>.<configuration>. The result is the same on all systems; one build is enough for all of them."""
import argparse, os, pathlib, re, shutil, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
for name in ("repo", "ilasm", "sdk", "out"):
    p.add_argument(f"--{name}", required=True, type=pathlib.Path)
p.add_argument("--at-least", type=int, default=0, help="fail if fewer tests than this can be built")
p.add_argument("--jobs", type=int, default=max(os.cpu_count() or 2, 2))
p.add_argument("--only", default="", help="regular expression for the names of the tests")
a = p.parse_args()
WINDOWS = os.name == "nt"
here = pathlib.Path(__file__).resolve().parent
repo, ilasm, sdk, out = (x.resolve() for x in (a.repo, a.ilasm, a.sdk, a.out))
tests = repo / "src/tests"
dotnet = sdk / ("dotnet.exe" if WINDOWS else "dotnet")
for f in (tests / "JIT", ilasm, dotnet):
    if not f.exists():
        sys.exit(f"{f} does not exist")
if out.exists():
    sys.exit(f"{out} exists already")
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
(out / "lib").mkdir(parents=True)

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
        sys.exit(f"{target.name} can't be compiled: {error}")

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
(out / "not-built.txt").write_text("\n".join(f"{n}\n{e}\n" for n, e in broken), encoding="utf-8")
for n, e in broken[:10]:
    print("not built:", n, " ".join(e.split())[:200])
if len(ready) < a.at_least or not ready:
    sys.exit(f"only {len(ready)} tests can be built, at least {a.at_least} are expected")

(out / "ready.txt").write_text("\n".join(ready) + "\n", encoding="utf-8")
