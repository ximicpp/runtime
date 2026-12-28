"""run.py REPO RESULTS with|without: the normal Release build with packages. "with": -clrinterpreter, the interpreter and its optimizer have to be in
the testhost, the runtime pack and the package, and a program has to run optimized. "without": neither of them is anywhere"""
import collections, json, os, pathlib, re, subprocess, sys, time, zipfile

repo, results, WITH = pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve(), sys.argv[3] == "with"
WINDOWS, here = os.name == "nt", pathlib.Path(__file__).resolve().parent
import platform
arch = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
out = results / "after"
out.mkdir(parents=True, exist_ok=True)
work = pathlib.Path(r"C:\pack") if WINDOWS else pathlib.Path.home() / "pack"
work.mkdir()
os.environ["MSBUILDDISABLENODEREUSE"] = "1"
summary, wrong = [], []


def say(text):
    print(text, flush=True)
    summary.append(text)


def finish(text):
    say(text)
    (results / "after.txt").write_text(text, encoding="utf-8")
    (out / "summary.md").write_text("\n".join(summary) + "\n", encoding="utf-8")
    sys.exit("RESULT: as expected" not in text)


command = [*(["cmd", "/d", "/c", "build.cmd"] if WINDOWS else ["./build.sh"]), "clr+libs+host+packs", "-c", "Release", *(["-clrinterpreter"] if WITH else [])]
print(">", *command, flush=True)
began = time.time()
code = subprocess.run(command, cwd=repo).returncode
say(f"- {' '.join(command)}: exit code {code}, {(time.time() - began) / 60:.0f} minutes")
if code:
    finish(f"RESULT: the build {'with' if WITH else 'without'} -clrinterpreter failed with exit code {code}")
cache = next((repo / "artifacts/obj/coreclr").glob("*.Release/CMakeCache.txt")).read_text(errors="replace")
say(f"- settings: {[l for l in cache.splitlines() if l.startswith('FEATURE_INTERPRETER')]}")
prefix, suffix = ("", ".dll") if WINDOWS else ("lib", ".so")
OPTIMIZER, INTERPRETER = f"{prefix}clrjit_universal_interp_{arch}{suffix}", f"{prefix}clrinterpreter{suffix}"
wanted = {OPTIMIZER, INTERPRETER}
artifacts = repo / "artifacts"
places = {
    "coreclr folder": [f for f in (artifacts / "bin/coreclr").glob("*.Release") if f.is_dir()],
    "testhost": [f for f in (artifacts / "bin/testhost").glob("*/shared/Microsoft.NETCore.App/*") if f.is_dir()],
    "runtime pack": [f for f in (artifacts / "bin").glob("microsoft.netcore.app.runtime.*/Release/runtimes/*/native") if f.is_dir()],
    "sharedFramework folder": [f for f in (artifacts / "bin/coreclr").glob("*.Release/sharedFramework") if f.is_dir()],
}
for place, folders in places.items():
    if not folders:
        wrong.append(f"no {place}")
    for folder in folders:
        found = {f.name: f.stat().st_size for f in folder.iterdir() if f.name in wanted}
        say(f"- {place}, {folder.relative_to(repo).as_posix()}: {found}")
        if set(found) != (wanted if WITH else set()) and not (place == "coreclr folder" and not WITH):
            wrong.append(place)
packages = sorted((artifacts / "packages/Release/Shipping").glob("*"))
runtime = [f for f in packages if re.match(r"(Microsoft\.NETCore\.App\.Runtime\.(?!.*symbols).*\.nupkg|dotnet-runtime-\d.*\.(zip))$", f.name)]
if not any(f.suffix == ".nupkg" for f in runtime):
    wrong.append("no package of the runtime")
for file in packages:
    if file.suffix not in (".nupkg", ".zip") or "symbols" in file.name:
        continue
    with zipfile.ZipFile(file) as z:
        found = {i.filename: i.file_size for i in z.infolist() if pathlib.PurePosixPath(i.filename).name in wanted}
        manifest = [i for i in z.namelist() if i.endswith("PlatformManifest.txt")]
        lines = [l for m in manifest for l in z.read(m).decode(errors="replace").splitlines() if "interp" in l]
    if file in runtime or found or manifest:
        say(f"- package {file.name}: {found or 'neither'}{f', manifest {lines}' if manifest else ''}")
    if file in runtime and {pathlib.PurePosixPath(n).name for n in found} != (wanted if WITH else set()):
        wrong.append(f"package {file.name}")
say(f"- all packages: {len(packages)}")
# A small program with the testhost
testhost = next((artifacts / "bin/testhost").glob(f"net*-Release-{arch}"))
dotnet = testhost / ("dotnet.exe" if WINDOWS else "dotnet")
framework = next((testhost / "shared/Microsoft.NETCore.App").iterdir())
sdk = sorted((repo / ".dotnet/sdk").iterdir())[-1]
managed = []
for f in sorted(framework.glob("*.dll")):
    data = f.read_bytes()
    pe = int.from_bytes(data[60:64], "little")
    directories = pe + 24 + (112 if data[pe + 24:pe + 26] == b"\x0b\x02" else 96)
    if int.from_bytes(data[directories + 112:directories + 116], "little"):
        managed.append(f)
response = work / "app.rsp"
response.write_text("\n".join(f'-r:"{f}"' for f in managed))
made = subprocess.run([str(repo / ".dotnet" / dotnet.name), "exec", str(sdk / "Roslyn/bincore/csc.dll"), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-langversion:preview", f"-out:{work / 'App.dll'}", f"@{response}", str(here / "App.cs")], capture_output=True, text=True)
print(made.stdout, made.stderr, flush=True)
if made.returncode:
    finish("RESULT: the program was not compiled")
(work / "App.runtimeconfig.json").write_text(json.dumps({"runtimeOptions": {"tfm": "net12.0", "framework": {"name": "Microsoft.NETCore.App", "version": framework.name}}}))
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(DOTNET_MULTILEVEL_LOOKUP="0", DOTNET_DbgEnableMiniDump="0", DOTNET_ROOT=str(testhost))
BASE = {"DOTNET_InterpMode": "1", "DOTNET_Interpreter": "*"}
MODES = {"plain": {}, "interpreted": BASE, "optimized": {**BASE, "DOTNET_InterpTieredCompilation": "1"}, "optimized at once": {**BASE, "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1"},
         "all optimized": {"DOTNET_InterpMode": "3", "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1"},
         "wrong name": {**BASE, "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1", "DOTNET_InterpOptimizerName": "missing-on-purpose"}}
outputs = {}
for mode, settings in MODES.items():
    listing = work / f"list-{mode.replace(' ', '-')}.txt"
    env = {**clean, **settings, "DOTNET_JitStdOutFile": str(listing), "DOTNET_JitDisasmSummary": "1"}
    began = time.time()
    try:
        r = subprocess.run([str(dotnet), str(work / "App.dll")], cwd=work, env=env, stdin=subprocess.DEVNULL, capture_output=True, text=True, errors="replace", timeout=600)
        code, text, error = r.returncode, r.stdout, r.stderr
    except subprocess.TimeoutExpired:
        code, text, error = "timeout", "", ""
    listed = listing.read_text(errors="replace").splitlines() if listing.exists() else []
    (out / listing.name).write_text("\n".join(listed), encoding="utf-8")
    compiled = [l for l in listed if "JIT compiled" in l]
    own = [l.strip()[:110] for l in compiled if "App:" in l]
    kinds = collections.Counter((re.search(r"\[(.*?)[,\]]", l) or ["", "?"])[1] for l in compiled)
    outputs[mode] = (code, "\n".join(l for l in text.splitlines() if "missing" not in l and "optimizer" not in l.lower()))
    say(f"- program, {mode}: exit code {code}, {time.time() - began:.1f} s, {len(compiled)} methods listed {dict(kinds)}, {len(own)} of the program: {own[:3]}")
    if error.strip() or mode == "wrong name" or mode == "plain":
        say(f"  - output: {text.strip()[:500]!r}, errors: {error.strip()[:500]!r}")
    if code != 100 or outputs[mode] != outputs["plain"]:
        wrong.append(f"program, {mode}")
        say(f"  - output: {text.strip()[:500]!r}")
    if WITH and mode.startswith(("optimized", "all")) and not own:
        wrong.append(f"program, {mode}: none of its methods is optimized")
    if WITH and mode in ("wrong name", "interpreted") and own:
        wrong.append(f"program, {mode}: methods are listed, so the list proves nothing")
side = "with" if WITH else "without"
finish(f"RESULT: as expected {side} -clrinterpreter" if not wrong else f"RESULT: NOT right {side} -clrinterpreter: {wrong}")
