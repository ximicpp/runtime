#!/usr/bin/env python3
"""check.py CORE_ROOT TESTS [SDK]: three short checks of a build of pure mode. TESTS is the output of the tests, or the folder tests of the Mac
package. SDK is the .dotnet folder of the repository: number 110's test is compiled with it if TESTS doesn't contain it.
1. The interpreter runs, with bytecode of RyuJIT only: without the optimizer's library the same program has to end with an error message.
2. A program starts with the interpreter for the framework too and without precompiled code, on the standard stack.
3. Number 110's test: optimized bytecode, first version. The native JIT only for information."""
import os, pathlib, subprocess, sys, tempfile
root = pathlib.Path(sys.argv[1]).resolve(); tests = pathlib.Path(sys.argv[2]).resolve(); WINDOWS = os.name == "nt"; bad = 0
corerun = root / ("corerun.exe" if WINDOWS else "corerun")
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
PURE = {"InterpMode": "1", "Interpreter": "*", "InterpOneCompiler": "2"}
def find(*names): return next((p for n in names for p in tests.rglob(n) if "obj" not in p.parts), None)
def run(dll, **settings):
    env = {**clean, "CORE_ROOT": str(root), "DOTNET_DbgEnableMiniDump": "0", **{"DOTNET_" + k: v for k, v in settings.items()}}
    r = subprocess.run([str(corerun), str(dll)], cwd=dll.parent, env=env, capture_output=True, timeout=900)
    return r.returncode, (r.stdout + r.stderr).decode(errors="replace")
def check(what, right, text=""):
    global bad
    bad += not right; print("ok      " if right else "WRONG   ", what, "" if right else text[-400:])
print("one compiler" if not next(root.glob("*clrinterpreter*"), None) else "both compilers, only RyuJIT used", root)
small = find("TailCallLocalloc.dll"); lib = next(p for p in root.glob("*clrjit_universal_interp_*") if p.suffix in (".dll", ".so", ".dylib"))
code, text = run(small, **PURE); check(f"a test in the interpreter: exit code {code}", code == 100, text)
ALL = {"InterpMode": "3", "InterpOneCompiler": "2", "ReadyToRun": "0"}
for tiered in ("0", "1"):
    code, text = run(small, **ALL, InterpTieredCompilation=tiered)
    check(f"everything interpreted, no precompiled code, InterpTieredCompilation={tiered}: exit code {code}", code == 100, text)
off = lib.with_name(lib.name + ".off"); lib.rename(off)
try:
    for name, settings in (("a test in the interpreter", PURE), ("everything interpreted", ALL)):
        code, text = run(small, **settings)
        check(f"{name}, without {lib.name}: exit code {code}", code != 100 and "Failed to load the required interpreter optimizer" in text, text)
finally: off.rename(lib)
fields = find("Runtime_SmallFieldUpperBits.dll", "sf.dll")
if not fields:
    sdk = pathlib.Path(sys.argv[3]).resolve(); fields = pathlib.Path(tempfile.mkdtemp()) / "sf.dll"; csc = sorted(sdk.glob("sdk/*/Roslyn/bincore/csc.dll"))[-1]
    refs = sorted(sdk.glob("packs/Microsoft.NETCore.App.Ref/*/ref/net*"))[-1]
    subprocess.run([str(sdk / ("dotnet.exe" if WINDOWS else "dotnet")), str(csc), "-nologo", "-noconfig", "-nostdlib", "-unsafe", "-optimize+", f"-out:{fields}",
                    *(f"-r:{p}" for p in refs.glob("*.dll")), str(pathlib.Path(__file__).resolve().parent / "SmallFieldUpperBits.cs")], check=True)
code, text = run(fields, TieredCompilation="0")  # a fault of the official JIT, its repair (number 110) is not part of this version
print(f"info     {fields.name}, native JIT: exit code {code} (not 100 = the official fault is there, no result of pure mode)")
for name, settings in (("optimized", {**PURE, "InterpTieredCompilation": "2", "InterpTieringThreshold": "1"}),
                       ("first version", {**PURE, "InterpTieredCompilation": "2", "InterpTieringThreshold": "40000000", "InterpOSR": "0"})):
    code, text = run(fields, **settings); check(f"{fields.name}, {name}: exit code {code}", code == 100, text)
print("RESULT: " + ("as expected" if not bad else f"{bad} WRONG")); sys.exit(bad > 0)
