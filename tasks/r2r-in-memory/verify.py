"""Checks that ReadyToRun code of assemblies loaded from memory works. Needs Python, the output of the runtime build, and
the NuGet package Microsoft.Diagnostics.Runtime for the check of the dumps.

python verify.py --repo <runtime repo> --phase before|after --out <directory>
"""
import argparse, glob, hashlib, json, os, pathlib, re, shutil, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
p.add_argument("--repo", required=True)
p.add_argument("--phase", required=True, choices=["before", "after"])
p.add_argument("--out", required=True)
p.add_argument("--core-root")
p.add_argument("--tests", help="directory that contains the built tests")
p.add_argument("--sdk", help="directory of the .NET SDK")
p.add_argument("--dac", help="mscordaccore of the runtime under test")
p.add_argument("--crossgen")
p.add_argument("--reader", help="directory with a compiled ReadDump.dll")
p.add_argument("--timeout", type=int, default=900)
a = p.parse_args()

WINDOWS = os.name == "nt"
AFTER = a.phase == "after"
kit = pathlib.Path(__file__).resolve().parent
repo = pathlib.Path(a.repo).resolve()
layout = repo / "artifacts/tests/coreclr/windows.x64.Checked"
core_root = pathlib.Path(a.core_root or layout / "Tests/Core_Root").resolve()
tests = pathlib.Path(a.tests or layout).resolve()
sdk = pathlib.Path(a.sdk or repo / ".dotnet").resolve()
# The DAC has to match coreclr.dll. Core_Root still has the one of the first build in the second phase.
dac = pathlib.Path(a.dac or repo / "artifacts/bin/coreclr/windows.x64.Checked/mscordaccore.dll").resolve()
out = pathlib.Path(a.out).resolve() / a.phase
if out.exists():
    sys.exit(f"{out} exists already. Move it away first, do not overwrite results.")
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
runtime = core_root / ("coreclr.dll" if WINDOWS else "libcoreclr.dylib")
crossgen = pathlib.Path(a.crossgen or core_root / "crossgen2/crossgen2.exe").resolve()
dotnet = sdk / ("dotnet.exe" if WINDOWS else "dotnet")


def find(name):
    found = [f for f in tests.rglob(name) if "Core_Root" not in f.parts and "obj" not in f.parts]
    return min(found, key=lambda f: len(str(f)), default=None)


test = find("InMemoryAssembly.dll")
if test and (test.parent / "IL_DLLS" / test.name).exists():
    # The generated script has replaced the test with its precompiled version
    test = test.parent / "IL_DLLS" / test.name
scripts = {n: find(f"{n}.cmd") for n in ("InMemoryAssembly", "mainv1", "mainv2", "ExternalAssemblyProbe")} if WINDOWS else {}
missing = [str(f) for f in (corerun, runtime, crossgen, dotnet, dac) if not f.exists()]
missing += [n for n, f in {"InMemoryAssembly.dll": test, **scripts}.items() if f is None]
if missing:
    sys.exit(f"Missing: {missing}")

# The runtime starts createdump from its own directory
createdump = dac.with_name("createdump.exe")
if WINDOWS and not (core_root / createdump.name).exists() and createdump.exists():
    shutil.copy2(createdump, core_root)

out.mkdir(parents=True)
work = out / "work"
work.mkdir()
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0")
tools = {**base, "DOTNET_ROOT": str(sdk), "DOTNET_NOLOGO": "1", "DOTNET_CLI_TELEMETRY_OPTOUT": "1", "DOTNET_ROLL_FORWARD_TO_PRERELEASE": "1"}
for name in ("CORE_ROOT", "DOTNET_DbgEnableMiniDump"):
    tools.pop(name)


def execute(command, env, log, cwd=work, timeout=None):
    """Returns the exit code or "timeout", and the output"""
    with open(log, "ab") as f:
        process = subprocess.Popen([str(c) for c in command], env=env, cwd=cwd, stdout=f, stderr=subprocess.STDOUT)
        try:
            code = process.wait(timeout or a.timeout)
        except subprocess.TimeoutExpired:
            if WINDOWS:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
            process.kill()
            process.wait()
            code = "timeout"
    return code, log.read_text(errors="replace")


def tool(name, *command, cwd=work):
    code, text = execute(command, tools, out / f"{name}.log", cwd)
    if code:
        print(text[-3000:])
        sys.exit(f"{name} failed: {code}")


def managed(file):
    with open(file, "rb") as f:
        image = f.read()
    pe = int.from_bytes(image[60:64], "little")
    optional = pe + 24
    directories = optional + (112 if image[optional:optional + 2] == b"\x0b\x02" else 96)
    return image[:2] == b"MZ" and image[directories + 14 * 8:directories + 14 * 8 + 4] != b"\0\0\0\0"


# Compile the programs, and precompile the libraries that are loaded from memory
csc = sorted(glob.glob(str(sdk / "sdk/*/Roslyn/bincore/csc.dll")))[-1]
references = [f"-r:{f}" for f in sorted(core_root.glob("*.dll")) if re.match(r"(System|Microsoft)\.", f.name) and managed(f)]
(work / "references.rsp").write_text("\n".join(f'-r:"{r[3:]}"' for r in references))
subprocess.run([sys.executable, str(kit / "generate_many.py"), str(work / "Many.cs"), "ucrtbase.dll" if WINDOWS else "libSystem.dylib"], check=True)
for source, target in ((work / "Many.cs", "library"), (kit / "DumpLibrary.cs", "library"), (kit / "RunMany.cs", "exe"), (kit / "DumpHost.cs", "exe")):
    tool("compile", dotnet, "exec", csc, "-nologo", "-noconfig", "-nostdlib", "-o+", "-unsafe", "-langversion:preview", "-nowarn:CS1701,CS1702", f"-target:{target}",
         f"-out:{work / source.with_suffix('.dll').name}", f"@{work / 'references.rsp'}", source)
r2r = work / "r2r"
shutil.copytree(test.parent.parent if test.parent.name == "IL_DLLS" else test.parent, r2r, ignore=lambda _, names: [n for n in names if not n.endswith((".dll", ".json", ".pdb"))])
system = ["--targetos", "windows", "--targetarch", "x64"] if WINDOWS else ["--targetos", "osx", "--targetarch", "arm64"]
for source in (test, work / "Many.dll", work / "DumpLibrary.dll"):
    (r2r / source.name).unlink(missing_ok=True)
    extra = ["-r", r2r / "*.dll"] if source == test else []
    tool("crossgen2", crossgen, source, "-o", r2r / source.name, "-r", core_root / "*.dll", *extra, *system, "-O")

if a.reader:
    reader = pathlib.Path(a.reader).resolve()
else:
    reader = work / "reader"
    project = work / "ReadDump"
    project.mkdir()
    shutil.copy2(kit / "ReadDump.cs", project)
    version = subprocess.run([str(dotnet), "--version"], env=tools, cwd=project, check=True, capture_output=True, text=True).stdout.split(".")[0]
    (project / "NuGet.config").write_text("""<configuration><packageSources><clear />
<add key="tools" value="https://pkgs.dev.azure.com/dnceng/public/_packaging/dotnet-tools/nuget/v3/index.json" />
<add key="public" value="https://pkgs.dev.azure.com/dnceng/public/_packaging/dotnet-public/nuget/v3/index.json" />
</packageSources></configuration>""")
    (project / "ReadDump.csproj").write_text(f"""<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net{version}.0</TargetFramework>
<UseAppHost>false</UseAppHost></PropertyGroup><ItemGroup><PackageReference Include="Microsoft.Diagnostics.Runtime" Version="4.2.752101" /></ItemGroup></Project>""")
    # These files keep the settings of other directories away from the project
    for name in ("Directory.Build.props", "Directory.Build.targets", "Directory.Packages.props"):
        (project / name).write_text("<Project />")
    tool("reader", dotnet, "build", "-c", "Release", "-o", reader, cwd=project)

rows = []


def add(name, ok, code, seconds, note="", expected=True):
    """expected: the result that this phase must have, None if both are fine"""
    note = note.replace("|", "/").replace("\n", " ")[:200]
    rows.append(dict(name=name, ok=ok, expected=expected, code=code, seconds=round(seconds, 1), note=note))
    print(f"{'ok  ' if ok else 'FAIL'} {name:28} {code} {note}", flush=True)


def asserts(text):
    lines = text.splitlines()
    return [l.strip() + " " + " ".join(x.strip() for x in lines[i + 1:i + 2]) for i, l in enumerate(lines) if "Assert failure" in l or "ASSERT FAILED" in l or "CONTRACT VIOLATION" in l.upper()]


def run_test(job):
    name, env, expected = job
    start = time.time()
    code, text = execute([corerun, r2r / test.name], {**base, **env}, out / f"{name}.log", r2r)
    bad = asserts(text)
    note = (bad or [" ".join(re.findall(r"compiled \d+ methods", text))])[0]
    # Without the fix the test has to fail because the methods are compiled, not because of something else
    add(name, code == 100 and not bad, code, time.time() - start, note, expected if expected or code == 101 or not WINDOWS else True)


def run_script(name):
    start = time.time()
    code, text = execute(["cmd", "/c", scripts[name]], base, out / f"script-{name}.log", scripts[name].parent)
    bad = asserts(text)
    ok = code == 0 and "END EXECUTION - PASSED" in text and not bad
    if not ok and name == "InMemoryAssembly":
        # Run the program of the script again to get the names of the compiled methods
        methods = out / "script-InMemoryAssembly-methods.log"
        execute([corerun, scripts[name].parent / "InMemoryAssembly.dll"], {**base, "DOTNET_JitStdOutFile": str(methods), "DOTNET_JitDisasmSummary": "1"},
                out / f"script-{name}-again.log", scripts[name].parent)
    add(f"script-{name}", ok, code, time.time() - start, (bad or re.findall(r"compiled [1-9]\d* methods|.*(?:Error|error|exit ?code|FAILED).*", text) or [""])[0].strip() if not ok else "", AFTER if name == "InMemoryAssembly" else True)


def run_many(job):
    name, file, how, env = job
    start = time.time()
    code, text = execute([corerun, work / "RunMany.dll", file, how], {**base, **env}, out / f"{name}.log")
    kinds = re.findall(r"^kind (\w+) \d+ compiled (\d+) results (-?\d+ -?\d+)", text, re.M)
    return name, code, time.time() - start, {k: r for k, _, r in kinds}, sum(int(c) for _, c, _ in kinds), asserts(text)


def run_dump(job):
    name, file, how, kind, compilation, expected = job
    start = time.time()
    dump = work / f"{name}.dmp"
    env = {**base, "DOTNET_DbgEnableMiniDump": "1", "DOTNET_DbgMiniDumpType": kind, "DOTNET_DbgMiniDumpName": str(dump)}
    code, _ = execute([corerun, work / "DumpHost.dll", file, how], env, out / f"{name}.log")
    if not dump.exists():
        return add(name, False, code, time.time() - start, "no dump", expected)
    size = dump.stat().st_size
    code, text = execute([dotnet, reader / "ReadDump.dll", dump, dac], tools, out / f"{name}.log")
    dump.unlink()
    frames = re.findall(r"^frame DumpLibrary\.(\w+) (\w+)", text, re.M)
    ok = code == 0 and frames == [("Inner", compilation), ("Middle", compilation), ("Outer", compilation)]
    add(name, ok, code, time.time() - start, f"{size >> 20} MB, " + (", ".join(" ".join(f) for f in frames) or text[-150:]), expected)
    return ok


# The new test in several modes
modes = dict(default={}, tc0=dict(DOTNET_TieredCompilation="0"), pgo0=dict(DOTNET_TieredPGO="0"), wx0=dict(DOTNET_EnableWriteXorExecute="0"),
             heapverify=dict(DOTNET_HeapVerify="1"), jitstress=dict(DOTNET_JitStress="2"), nomapping=dict(DOTNET_PELoader_DisableMapping="1"),
             gcstress4=dict(DOTNET_GCStress="4"), gcstress8=dict(DOTNET_GCStress="8"))
jobs = [(f"test-{n}", e, AFTER) for n, e in modes.items()] + [("test-r2r0", dict(DOTNET_ReadyToRun="0"), True)]
with ThreadPoolExecutor(3) as pool:
    list(pool.map(run_test, jobs))
    list(pool.map(run_script, scripts))

    # Generated code: the results have to be the same with and without precompiled code
    many = [("many-il-stream", work / "Many.dll", "stream", {}), ("many-r2r-stream", r2r / "Many.dll", "stream", {}), ("many-r2r-path", r2r / "Many.dll", "path", {}),
            ("many-r2r-stream-tc0", r2r / "Many.dll", "stream", dict(DOTNET_TieredCompilation="0"))]
    results = list(pool.map(run_many, many))
il, path = results[0], results[2]
for name, code, seconds, values, compiled, bad in results:
    ok = code == 100 and not bad and len(values) == 35 and values == il[3]
    note = (bad or [f"{compiled} methods compiled"])[0]
    if name == "many-r2r-stream":
        # The code of the image is used in the same way as when it is loaded from a file, or not at all
        near = abs(compiled - (path if AFTER else il)[4]) <= 50
        ok, note = ok and near, note + ("" if near else ", NOT as expected")
    if not ok and values != il[3]:
        note += ", different results: " + ", ".join(k for k in il[3] if values.get(k) != il[3][k])
    add(name, ok, code, seconds, note)

# Dumps: 1 is a small dump, 2 has the heap, 3 is a triage dump, 4 has the full memory. On Windows the smaller ones need a signed
# DAC, so they count only if the two other ways to load the library can be read. A full dump on macOS is too large.
for kind in "1234" if WINDOWS else "123":
    must = True if kind == "4" or not WINDOWS else None
    il = run_dump((f"dump-il-stream-{kind}", work / "DumpLibrary.dll", "stream", kind, "Jit", must))
    path = run_dump((f"dump-r2r-path-{kind}", r2r / "DumpLibrary.dll", "path", kind, "Ngen", must))
    run_dump((f"dump-r2r-stream-{kind}", r2r / "DumpLibrary.dll", "stream", kind, "Ngen" if AFTER else "Jit", True if il and path else must))

wrong = [r["name"] for r in rows if r["expected"] is not None and r["ok"] != r["expected"]]
if wrong:
    result = f"RESULT: NOT as expected: {', '.join(wrong)}"
elif AFTER:
    result = f"RESULT: all {len(rows)} checks pass"
else:
    result = f"RESULT: the code is not used, all {len(rows)} checks as expected"
digest = f"{runtime.name} sha256 {hashlib.sha256(runtime.read_bytes()).hexdigest()[:16]}"
table = [f"## {a.phase}", "", digest, "", "| check | ok | expected | exit code | seconds | note |", "|---|---|---|---|---|---|"]
table += [f"| {r['name']} | {r['ok']} | {r['expected']} | {r['code']} | {r['seconds']} | {r['note']} |" for r in rows]
timeouts = [r["name"] for r in rows if r["code"] == "timeout"]
(out / "summary.md").write_text("\n".join([*table, "", f"Timeouts: {', '.join(timeouts) or 'none'}", "", result, ""]))
(out / "rows.json").write_text(json.dumps(rows, indent=1))
print(digest, f"Timeouts: {', '.join(timeouts) or 'none'}", result, sep="\n")
