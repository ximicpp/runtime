"""Collects the v11.0.1 build whose interpreter gets its bytecode from the optimizing JIT, checks it, and puts it into a fixed
directory with the files that replace those of an installed runtime. Needs only Python and the output of the runtime build. It downloads nothing.

python prepare.py --repo <runtime repo> --dest <new directory> --out <new directory>
python prepare.py --verify <directory made by the first form>
"""
import argparse, datetime, hashlib, json, os, pathlib, re, shutil, subprocess, sys
from concurrent.futures import ThreadPoolExecutor

BASE = "ee358105ac01d75539f3b08a5afd8230664af4ff"  # v11.0.1
TREE = "3b4a9a7f6241ab4e94ddb52c4b9ef8c2afa85ec6"  # v11.0.1 with the patches in this directory
WINDOWS = os.name == "nt"
sys.stdout.reconfigure(errors="replace")
OPTIMIZER = "clrjit_universal_interp_x64" if WINDOWS else "clrjit_universal_interp_arm64"

p = argparse.ArgumentParser()
p.add_argument("--repo")
p.add_argument("--dest")
p.add_argument("--out")
p.add_argument("--verify")
p.add_argument("--products", help="only to try this script on other systems: use this directory instead of the build output, and skip the checks of the build")
p.add_argument("--sdk", help="with --products: the .NET SDK to use")
a = p.parse_args()


def sha256(file):
    return hashlib.sha256(file.read_bytes()).hexdigest()


def native(name):
    return f"{name}.dll" if WINDOWS else f"lib{name}.dylib"


if a.verify:
    where = pathlib.Path(a.verify).resolve()
    info = where / "VERSION.json"
    if not info.exists():
        sys.exit(f"RESULT: not usable, {info} does not exist")
    version = json.loads(info.read_text(encoding="utf-8"))
    if version["tree"] != TREE or version["checks"] != "passed":
        sys.exit(f"RESULT: not usable, tree {version['tree']}, checks {version['checks']}")
    present = {f.name for f in (where / "files").iterdir()}
    wrong = [n for n, h in version["files"].items() if n not in present or sha256(where / "files" / n) != h] + sorted(present - set(version["files"]))
    if wrong:
        sys.exit(f"RESULT: not usable, different files: {wrong}")
    print("\n".join(f"{n} {h}" for n, h in version["files"].items()))
    print(f"RESULT: usable, {len(version['files'])} files in {where / 'files'}")
    sys.exit()

if not (a.dest and a.out and (a.repo or a.products and a.sdk)):
    p.error("--repo, --dest and --out are required")
here = pathlib.Path(__file__).resolve().parent
dest, out = (pathlib.Path(x).resolve() for x in (a.dest, a.out))
repo = pathlib.Path(a.repo).resolve() if a.repo else None
for d in (dest, out):
    if d.exists():
        sys.exit(f"{d} exists already")
out.mkdir(parents=True)
rows = []


def check(name, ok, text=""):
    rows.append((name, bool(ok), text))
    print(f"{'ok  ' if ok else 'FAIL'} {name} {text}", flush=True)
    return ok


def finish():
    bad = [n for n, ok, _ in rows if not ok]
    result = f"RESULT: all {len(rows)} checks pass" if not bad else "RESULT: FAILED: " + ", ".join(bad)
    table = "\n".join(f"| {n} | {'ok' if ok else 'FAIL'} | {t} |" for n, ok, t in rows)
    (out / "summary.md").write_text(f"{result}\n\n| Check | Result | Details |\n|---|---|---|\n{table}\n", encoding="utf-8")
    print(result)
    sys.exit(bool(bad))


# 1. The build
products = pathlib.Path(a.products).resolve() if a.products else repo / "artifacts/bin/coreclr/windows.x64.Release"
corelib = products / "System.Private.CoreLib.dll"
needed = [products / native(n) for n in ("coreclr", "clrjit", "clrinterpreter", OPTIMIZER, "clrgc", "mscordaccore", "mscordbi")] + [corelib, products / ("corerun.exe" if WINDOWS else "corerun")]
missing = [f.name for f in needed if not f.exists()]
if not check("build output is complete", not missing, "missing: " + ", ".join(missing) if missing else ""):
    finish()
if not a.products:
    git = lambda *c: subprocess.run(["git", "-C", str(repo), *c], capture_output=True, text=True, check=True).stdout.strip()
    tree = git("rev-parse", "HEAD^{tree}")
    changed = git("status", "--porcelain", "--untracked-files=no")
    check("source tree", tree == TREE and not changed, tree + (" with changes" if changed else ""))
    caches = [f.read_text(errors="replace") for f in (repo / "artifacts/obj/coreclr/windows.x64.Release").rglob("CMakeCache.txt")]
    setting = lambda name: sorted({m for text in caches for m in re.findall(rf"^{name}(?::\w+)?=(\S*)", text, re.M)})
    check("optimized with the PGO data", setting("CLR_CMAKE_PGO_OPTIMIZE") == ["1"], f"CLR_CMAKE_PGO_OPTIMIZE={setting('CLR_CMAKE_PGO_OPTIMIZE')}")
    check("built with the interpreter", setting("FEATURE_INTERPRETER") == ["1"], f"FEATURE_INTERPRETER={setting('FEATURE_INTERPRETER')}")
    size, il = corelib.stat().st_size, (products / "IL/System.Private.CoreLib.dll").stat().st_size
    check("System.Private.CoreLib is precompiled", size > 1.5 * il, f"{size} bytes, IL only {il} bytes")
    if any(not ok for _, ok, _ in rows):
        finish()

# 2. A directory to run from: the framework of the SDK that the repo uses, with the built files on top
# The directory can have other versions too, from an earlier build of another branch
sdk = pathlib.Path(a.sdk).resolve() if a.sdk else repo / ".dotnet"
sdk_version = json.loads((repo / "global.json").read_text(encoding="utf-8-sig"))["tools"]["dotnet"] if repo else max(d.name for d in (sdk / "sdk").iterdir())
config = sdk / "sdk" / sdk_version / "dotnet.runtimeconfig.json"
if not check("SDK of the repo", config.exists(), sdk_version):
    finish()
framework = sdk / "shared/Microsoft.NETCore.App" / json.loads(config.read_text(encoding="utf-8-sig"))["runtimeOptions"]["framework"]["version"]
root = dest / "run"
shutil.copytree(framework, root)
built = [f for f in products.iterdir() if f.is_file() and (f.suffix == ".dll" and (WINDOWS or f == corelib) or f.suffix == ".dylib" or f.stem == "corerun" and f.suffix in ("", ".exe"))]
for f in built:
    shutil.copy2(f, root / f.name)
corerun = root / needed[-1].name

# 3. Compile the check programs with the compiler of that SDK
work = out / "work"
work.mkdir()
dotnet = sdk / ("dotnet.exe" if WINDOWS else "dotnet")
csc = sdk / "sdk" / sdk_version / "Roslyn/bincore/csc.dll"
refs = sorted((sdk / "packs/Microsoft.NETCore.App.Ref" / framework.name / "ref/net11.0").glob("*.dll"))
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
OPTIONS = ["-noconfig", "-nologo", "-nostdlib", "-unsafe", "-optimize+", "-deterministic+", "-langversion:preview", "-nowarn:CS1701,CS8632,CS8981,CS0649"]
(work / "refs.rsp").write_text("\n".join(f'-r:"{r}"' for r in refs), encoding="utf-8")


def compile(target, source, *extra):
    r = subprocess.run([str(dotnet), str(csc), *OPTIONS, f"@{work / 'refs.rsp'}", *extra, f"-out:{target}", str(source)], env=clean, capture_output=True, text=True, errors="replace")
    if r.returncode:
        (out / "compile.log").write_text(r.stdout + r.stderr, encoding="utf-8")
        check(f"compile {target.name}", False, "see compile.log")
        finish()


library, host = work / "InterpCheckLibrary.dll", work / "InterpCheck.dll"
compile(library, here / "checks/InterpCheckLibrary.cs", "-t:library", "-nullable:enable")
compile(host, here / "checks/InterpCheck.cs", f"-r:{library}")
tail = work / "TailCalls.dll"
compile(tail, here / "checks/TailCalls.cs", "-nullable:enable")
calls = work / "NativeCalls.dll"
compile(calls, here / "checks/NativeCalls.cs", "-nullable:enable")
shutil.copy2(tail, root / tail.name)  # for its command "scan"

# 4. Run them. The first mode is the reference
JIT = {"DOTNET_TieredCompilation": "0"}
SELECTED = {"DOTNET_InterpMode": "1", "DOTNET_InterpAssemblies": "Other;interpchecklibrary;InterpCheckTail"}  # the case of the names does not matter
ALL = {"DOTNET_InterpMode": "1", "DOTNET_Interpreter": "*"}
NEW = {"DOTNET_InterpTieredCompilation": "1"}  # methods that run often get new bytecode in the background, the optimizer is loaded from the directory of the runtime
FIRST_CALL = {"DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1"}  # every method gets it at its first call
MODES = {"jit": JIT, "selected-old": SELECTED, "selected-new": {**SELECTED, **NEW}, "all-old": ALL, "all-new": {**ALL, **NEW},
         "selected-new-first-call": {**SELECTED, **FIRST_CALL}, "all-new-first-call": {**ALL, **FIRST_CALL}}


def start(name, env, *args, command=None):
    try:
        r = subprocess.run([str(corerun), *(command or [str(host), args[0], str(library), *args[1:]])], cwd=work, timeout=900, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace",
                           env={**clean, "CORE_ROOT": str(root), "CORE_LIBRARIES": str(root), "DOTNET_DbgEnableMiniDump": "0", **env})
        code, text = r.returncode, r.stdout
    except subprocess.TimeoutExpired as e:
        code, text = "timeout", str(e.stdout)
    (out / f"{name}.log").write_text(f"{env}\nexit code {code}\n{text}", encoding="utf-8")
    return code, text


def values(mode):
    file = out / f"{mode}.tsv"
    code, text = start(mode, MODES[mode], "run", str(file))
    return code, dict(l.split("\t", 1) for l in file.read_text(encoding="utf-8").splitlines()) if file.exists() else {}


with ThreadPoolExecutor(3) as pool:
    results = dict(zip(MODES, pool.map(values, MODES)))
expected = results["jit"][1]
for mode, (code, got) in results.items():
    wrong = [n for n in expected if got.get(n) != expected[n]]
    text = f"exit code {code}, {len(got)} values" + (f", different: {', '.join(wrong[:8])}" if wrong and got else "")
    if code != 100 and not got and expected:
        # The process ended early. Every check in its own process shows which one it was
        alone = lambda n: start(f"{mode}-{n}", MODES[mode], "run", str(work / f"{mode}-{n}.tsv"), n)[0]
        with ThreadPoolExecutor(3) as pool:
            text += ", alone these fail: " + ", ".join(f"{n} ({c})" for n, c in zip(expected, pool.map(alone, expected)) if c != 100)
    check(mode, code == 100 and expected and not wrong, text)

# Explicit tail calls, with a library that the program writes itself
made = work / "InterpCheckTail.dll"
start("tail-make", JIT, command=[str(tail), "make", str(made)])
with ThreadPoolExecutor(3) as pool:
    codes = dict(zip(MODES, pool.map(lambda m: start(f"tail-{m}", MODES[m], command=[str(tail), "run", str(made)])[0], MODES)))
check("explicit tail calls", all(c == 100 for c in codes.values()), ", ".join(f"{m} {c}" for m, c in codes.items() if c != 100) or f"{len(codes)} modes")

# Native methods and thread aborts, with all code interpreted, and with only the code of the test interpreted: then the stubs of the native methods are compiled
BACKGROUND = {**ALL, **NEW, "DOTNET_InterpTieringThreshold": "1"}  # every method gets new bytecode soon after its first call
for name, what in (("gc", "native calls and the GC, system error codes"), ("abort", "thread aborts through catch blocks")):
    modes = {"jit": {}, "all-old": MODES["all-old"], "all-new": MODES["all-new"], "all-new-background": BACKGROUND, "all-new-first-call": MODES["all-new-first-call"],
             "test-new": {"DOTNET_Interpreter": "NativeCalls*:*", **NEW}, "test-new-first-call": {"DOTNET_Interpreter": "NativeCalls*:*", **FIRST_CALL},
             "all-new-at-once": {**ALL, "DOTNET_InterpTieredCompilation": "2"}}
    codes = {m: start(f"{name}-{m}", e, command=[str(calls), name, *(["jit"] if m == "jit" else [])])[0] for m, e in modes.items()}
    check(what, all(c == 100 for c in codes.values()), ", ".join(f"{m} {c}" for m, c in codes.items() if c != 100) or f"{len(codes)} modes")

# 5. Is the code really run by what the switches say? The optimizer writes a line for every method when it is asked to
for name, assemblies, some in (("listed", "InterpCheckLibrary", True), ("not-listed", "Other", False)):
    code, text = start(f"trace-{name}", {**SELECTED, **FIRST_CALL, "DOTNET_InterpAssemblies": assemblies, "DOTNET_InterpJitTrace": "1"}, "time")
    methods = re.findall(r"^interpjit: compiled (\S+)", text, re.M)
    check(f"library {name}", code == 100 and ("Work" in methods) == some and (some or not methods), f"{len(methods)} methods optimized for the interpreter")
times = {}
for mode in ("jit", "selected-old", "selected-new"):
    code, text = start(f"time-{mode}", MODES[mode], "time")
    m = re.search(r"work ([\d.]+) ms", text)
    times[mode] = float(m[1]) if code == 100 and m else 0
check("the three ways to run a loop differ", 0 < times["jit"] * 1.5 < times["selected-new"] and times["selected-new"] * 1.2 < times["selected-old"], ", ".join(f"{m} {t} ms" for m, t in times.items()) + " (only a check, not a benchmark)")

if all(ok for _, ok, _ in rows):
    # 6. The files that replace those of an installed runtime, and the symbols for dumps
    target = dest / "files"
    target.mkdir()
    for f in built:
        if f == corelib or re.match(rf"(lib)?(coreclr|clrjit|clrinterpreter|{OPTIMIZER}|clrgc|clrgcexp|mscordaccore.*|mscordbi)$", f.stem):
            shutil.copy2(f, target / f.name)
    pdb = dest / "pdb"
    pdb.mkdir()
    for n in ("coreclr", "clrjit", "clrinterpreter", OPTIMIZER):
        if (products / "PDB" / f"{n}.pdb").exists():
            shutil.copy2(products / "PDB" / f"{n}.pdb", pdb)
    files = {f.name: sha256(f) for f in sorted(target.iterdir())}
    version = {"base": BASE, "tree": TREE if not a.products else "not checked", "configuration": "windows.x64.Release",
               "patches": {f.name: sha256(f) for f in sorted([*here.glob("*.patch"), *here.parent.glob("*.patch")])}, "framework_of_the_checks": framework.name,
               "checks": "passed", "created": datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ"), "files": files}
    # Written last, so that an incomplete directory is never used
    (dest / "VERSION.json").write_text(json.dumps(version, indent=2) + "\n", encoding="utf-8")
    print("\n".join(f"{n} {h}" for n, h in files.items()))
finish()
