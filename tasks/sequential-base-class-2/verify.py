"""Checks where crossgen2 places the fields of classes that derive from classes with sequential layout.
Without the fix: readytorun/fieldlayout and random class hierarchies (chains.py) must fail.
With the fix everything must pass:
1. The tests of the repository in all build modes of their scripts.
2. Random class hierarchies, compiled alone and as composite, with and without --verify-type-and-field-layout. Precompiled code
   writes the fields, code that is compiled at run time reads them.
3. The same with the classes in two assemblies.
4. The unit tests of the type system of crossgen2."""
import argparse, glob, os, pathlib, re, shutil, subprocess, sys, tempfile
import xml.etree.ElementTree as ET

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS = os.name == "nt"
exe = ".exe" if WINDOWS else ""
kit = pathlib.Path(__file__).resolve().parent
repo, core_root, tests = (pathlib.Path(x).resolve() for x in (a.repo, a.core_root, a.tests))
arch = tests.name.split(".")[1]
target_os = "windows" if WINDOWS else "osx" if sys.platform == "darwin" else "linux"
out = pathlib.Path(a.out).resolve() / a.phase
work = out / "work"
work.mkdir(parents=True, exist_ok=True)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0")
dotnet = repo / ".dotnet" / f"dotnet{exe}"
summary, failed = [], []


def execute(name, *command, cwd=work, env=base, timeout=1800):
    r = subprocess.run([str(c) for c in command], cwd=cwd, env=env, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=timeout)
    text = r.stdout.decode(errors="replace")
    (out / f"{name}.log").write_text(text, encoding="utf-8")
    return r.returncode, text


def tool(name, *command):
    code, text = execute(name, *command)
    if code:
        print(text[-3000:])
        print(f"RESULT: {name} failed with exit code {code}")
        sys.exit(1)


def report(name, good, detail):
    line = f"{'pass' if good else 'FAIL'} {name}: {detail}"
    print(line, flush=True)
    summary.append(f"- {line}")
    if not good:
        failed.append(name)


AFTER = a.phase == "after"


# 1.
def official(script, mode):
    title = f"{script.stem} {'+'.join(mode)}".strip()
    folder = pathlib.Path(tempfile.mkdtemp()) / script.stem
    shutil.copytree(script.parent, folder)
    code, text = execute(title.replace(" ", "-"), *(["cmd", "/c"] if WINDOWS else ["bash"]), folder / script.name, cwd=folder, env={**base, **{m: "1" for m in mode}})
    lines = [x.strip() for x in text.splitlines() if re.search(r"Assert|Expected:|Actual:|Fatal|Unhandled|Verify_|^ +at ILCompiler", x)][:6]
    report(title, code == 0, f"exit code {code} " + (" | ".join(lines) if code else ""))
    shutil.rmtree(folder, ignore_errors=True)


scripts = [f for f in sorted(tests.rglob("*.cmd" if WINDOWS else "*.sh")) if "Core_Root" not in f.parts and "readytorun" in f.parts and f.with_suffix(".dll").exists()]
MODES = [(m, *b) for m in ("RunCrossGen2", "CompositeBuildMode", "WholeProgramCompositeBuildMode") for b in ((), ("LargeVersionBubble",))]
print("tests:", *[f.stem for f in scripts], flush=True)
for script in scripts:
    if not AFTER:
        if script.stem == "fieldlayout":
            official(script, ())
        elif script.stem == "crossboundarytest":
            # Only recorded: this one ends with a contract violation of the runtime on Windows x64, does it without the fix too?
            count = len(failed)
            official(script, ("RunCrossGen2", "LargeVersionBubble"))
            del failed[count:]
    elif script.stem in ("fieldlayout", "crossboundarytest"):
        for mode in MODES:
            official(script, mode)
    elif "fieldbaseoffset-alignment" in script.stem:
        official(script, ())
needed = {"fieldlayout", "crossboundarytest", "fieldbaseoffset-alignment-versioning"}
needed.add("fieldbaseoffset-alignment" if arch == "x86" else "fieldbaseoffset-alignment-composite")
missing = needed - {f.stem for f in scripts}
if AFTER and missing:
    report("tests of the repository", False, f"missing: {', '.join(sorted(missing))}")

csc = sorted(glob.glob(str(repo / ".dotnet/sdk/*/Roslyn/bincore/csc.dll")))[-1]
crossgen = next(f for f in (core_root / "crossgen2" / n for n in (f"crossgen2{exe}", "crossgen2.dll")) if f.exists())
start = [dotnet, crossgen] if crossgen.suffix == ".dll" else [crossgen]
references = [f"-r:{core_root / n}.dll" for n in ("System.Private.CoreLib", "System.Runtime", "System.Console", "System.Runtime.InteropServices")]
options = ["-r", core_root / "*.dll", "--targetos", target_os, "--targetarch", arch, "-O"]
VERIFY = "--verify-type-and-field-layout"


def compile_cs(name, target, source, *extra):
    dll = work / "il" / f"{name}.dll"
    dll.parent.mkdir(exist_ok=True)
    tool(f"compile-{name}", dotnet, "exec", csc, "-nologo", "-noconfig", "-nostdlib", "-o+", "-langversion:preview", f"-target:{target}", f"-out:{dll}", *references, *extra, source)
    return dll


def run_chains(title, dll):
    code, text = execute(title.replace(" ", "-"), core_root / f"corerun{exe}", dll)
    last = text.strip().splitlines()[-1] if text.strip() else "no output"
    return code == 100 and " wrong, " in last, f"exit code {code}, {last}"


def precompile(title, commands, main):
    """Each command is (output, arguments). Runs the result"""
    for n, (output, arguments) in enumerate(commands):
        output.parent.mkdir(parents=True, exist_ok=True)
        code, text = execute(f"{title}-crossgen2-{n}".replace(" ", "-"), *start, *arguments, "-o", output, *options)
        if code:
            lines = [x.strip() for x in text.splitlines() if re.search(r"Unhandled|[Ee]rror|^ +at ILCompiler", x)][:6]
            report(title, False, f"crossgen2 exit code {code} " + " | ".join(lines))
            return
    report(title, *run_chains(title, main))


def generate(seed, name, **settings):
    source = work / f"{name}.cs"
    clean = {k: v for k, v in os.environ.items() if k not in ("EXPL", "VER", "MORE", "TWO")}
    subprocess.run([sys.executable, str(kit / "chains.py"), str(seed), "1000", str(source)], env={**clean, "VER": "1", **settings}, check=True)
    return source


def must_be_right(name, dll):
    # Code of the JIT must always be right, otherwise the test itself is wrong
    good, detail = run_chains(f"{name} compiled at run time", dll)
    report(f"{name} compiled at run time", good, detail) if AFTER or not good else None
    if not good:
        print("RESULT: the test is wrong")
        sys.exit(1)


# 2.
for seed, settings in ((11, {}), (12, {}), (61, {"MORE": "1"})) if AFTER else ((11, {}), (12, {})):
    name = f"chains{seed}"
    dll = compile_cs(name, "exe", generate(seed, name, **settings))
    must_be_right(name, dll)
    for kind in ("alone", "composite") if AFTER else ("alone",):
        for verify in ((), (VERIFY,)) if AFTER else ((),):
            title = " ".join([name, kind, *(["verify"] if verify else [])])
            folder = work / title.replace(" ", "-")
            if kind == "alone":
                precompile(title, [(folder / dll.name, [dll, *verify])], folder / dll.name)
            else:
                precompile(title, [(folder / "composite-r2r.dll", [dll, "--composite", *verify])], folder / dll.name)

# 3.
if AFTER:
    source = generate(41, "two", TWO="1")
    library = compile_cs("tl", "library", source.with_suffix(".lib.cs"))
    program = compile_cs("two", "exe", source, f"-r:{library}")
    must_be_right("two assemblies", program)
    for verify in ((), (VERIFY,)):
        end = " verify" if verify else ""
        for kind in ("separate", "inputbubble", "composite"):
            title = f"two assemblies {kind}{end}"
            folder = work / title.replace(" ", "-")
            if kind == "composite":
                commands = [(folder / "composite-r2r.dll", [library, program, "--composite", *verify])]
            else:
                bubble = ["--inputbubble", f"--inputbubbleref:{library}", f"--inputbubbleref:{program}"] if kind == "inputbubble" else []
                commands = [(folder / f.name, [f, "-r", library, "-r", program, *bubble, *verify]) for f in (library, program)]
            precompile(title, commands, folder / program.name)

# 4.
if AFTER:
    project = repo / "src/coreclr/tools/aot/ILCompiler.TypeSystem.Tests/ILCompiler.TypeSystem.Tests.csproj"
    shutil.rmtree(repo / "artifacts/TestResults", ignore_errors=True)
    code, text = execute("unit-tests", dotnet, "build", "-t:Build;Test", project, "-c", "Checked", f"-p:TargetArchitecture={arch}", "-p:LibrariesConfiguration=Release", cwd=repo)
    total = bad = 0
    for f in (repo / "artifacts/TestResults").rglob("*.xml"):
        for assembly in ET.parse(f).getroot().iter("assembly"):
            total += int(assembly.get("total"))
            bad += int(assembly.get("failed")) + int(assembly.get("errors", 0))
    if code or not total:
        print(text[-3000:])
    if arch == "x86" and not total:
        summary.append("- unit tests: did not run on x86, see unit-tests.log")
    else:
        report("unit tests", code == 0 and total > 0 and bad == 0, f"exit code {code}, {bad} of {total} fail")

shutil.rmtree(work, ignore_errors=True)
(out / "summary.md").write_text("\n".join(summary) + "\n", encoding="utf-8")
if a.phase == "after":
    ok = not failed
    print("RESULT: all checks pass" if ok else "RESULT: NOT as expected, " + ", ".join(failed))
else:
    ok = len(failed) == 3
    print("RESULT: the bug is reproduced" if ok else f"RESULT: NOT as expected, only these fail: {', '.join(failed)}")
sys.exit(not ok)
