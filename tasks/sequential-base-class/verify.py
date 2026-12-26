"""Checks where crossgen2 places the fields of classes that derive from classes with sequential layout.
1. readytorun/fieldlayout with its generated script, which compiles the test with the crossgen2 of Core_Root.
2. chains.py makes 1,000 random class hierarchies per seed. Precompiled code writes the fields, code that is compiled at run time reads them.
3. The unit tests of the type system of crossgen2 (only with the fix, they contain the expected sizes for all architectures).
Without the fix 1 and 2 must fail, with the fix everything must pass."""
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


# 1.
name = "fieldlayout"
script = next(f for f in tests.rglob(name + (".cmd" if WINDOWS else ".sh")) if "Core_Root" not in f.parts)
folder = pathlib.Path(tempfile.mkdtemp()) / name
shutil.copytree(script.parent, folder)
code, text = execute(name, *(["cmd", "/c"] if WINDOWS else ["bash"]), folder / script.name, cwd=folder)
report(name, code == 0, f"exit code {code} " + " | ".join([x.strip() for x in text.splitlines() if re.search(r"Assert\.|Expected:|Actual:|Fatal|Unhandled", x)][:4]))

# 2.
csc = sorted(glob.glob(str(repo / ".dotnet/sdk/*/Roslyn/bincore/csc.dll")))[-1]
crossgen = next(f for f in (core_root / "crossgen2" / n for n in (f"crossgen2{exe}", "crossgen2.dll")) if f.exists())
start = [dotnet, crossgen] if crossgen.suffix == ".dll" else [crossgen]
references = [f"-r:{core_root / n}.dll" for n in ("System.Private.CoreLib", "System.Runtime", "System.Console", "System.Runtime.InteropServices")]
for seed in (11, 12):
    source = work / f"chains{seed}.cs"
    # NE leaves out explicit layout under explicit layout, a known difference that this change doesn't touch
    subprocess.run([sys.executable, str(kit / "chains.py"), str(seed), "1000", str(source)], env={**os.environ, "NE": "1"}, check=True)
    il, code_folder = work / "il" / f"chains{seed}.dll", work / "r2r"
    il.parent.mkdir(exist_ok=True)
    code_folder.mkdir(exist_ok=True)
    tool(f"compile-{seed}", dotnet, "exec", csc, "-nologo", "-noconfig", "-nostdlib", "-o+", "-langversion:preview", "-target:exe", f"-out:{il}", *references, source)
    tool(f"crossgen2-{seed}", *start, il, "-o", code_folder / il.name, "-r", core_root / "*.dll", "--targetos", target_os, "--targetarch", arch, "-O")
    for kind, dll in (("compiled at run time", il), ("precompiled", code_folder / il.name)):
        code, text = execute(f"chains-{seed}-{dll.parent.name}", core_root / f"corerun{exe}", dll)
        last = text.strip().splitlines()[-1] if text.strip() else "no output"
        good = code == 100 and " wrong, " in last
        if kind == "precompiled" or a.phase == "after" or not good:
            report(f"chains {seed} {kind}", good, f"exit code {code}, {last}")
        # Code of the JIT must always be right, otherwise the test itself is wrong
        if kind != "precompiled" and not good:
            print("RESULT: the test is wrong")
            sys.exit(1)

# 3.
if a.phase == "after" and arch != "x86":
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
    report("unit tests", code == 0 and total > 0 and bad == 0, f"exit code {code}, {bad} of {total} fail")

(out / "summary.md").write_text("\n".join(summary) + "\n", encoding="utf-8")
if a.phase == "after":
    ok = not failed
    print("RESULT: all checks pass" if ok else "RESULT: NOT as expected, " + ", ".join(failed))
else:
    ok = len(failed) == 3
    print("RESULT: the bug is reproduced" if ok else f"RESULT: NOT as expected, only these fail: {', '.join(failed)}")
sys.exit(not ok)
