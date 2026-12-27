#!/usr/bin/env python3
"""python build_programs.py --repo RUNTIME_REPO --core-root CORE_ROOT --out DIR: compiles src/*.cs with the C# compiler of the repository's SDK. No ready-made DLL is needed."""
import argparse, os, pathlib, subprocess, sys
p = argparse.ArgumentParser(description=__doc__)
for n in ("repo", "core-root", "out"): p.add_argument("--" + n, required=True, type=pathlib.Path)
a = p.parse_args(); src = pathlib.Path(__file__).resolve().parent / "src"; out = a.out.resolve(); out.mkdir(parents=True, exist_ok=True)
sdk = a.repo.resolve() / ".dotnet"; dotnet = sdk / ("dotnet.exe" if os.name == "nt" else "dotnet"); csc = sorted(sdk.glob("sdk/*/Roslyn/bincore/csc.dll"))[-1]
refs = [f"-r:{x}" for x in sorted(a.core_root.resolve().glob("System*.dll")) if "Native" not in x.name]
def build(name, file, *more):
    r = subprocess.run([str(dotnet), str(csc), "-nologo", "-o+", "-debug-", "-unsafe", "-nostdlib", "-noconfig", "-features:runtime-async=on", *refs, *more, f"-out:{out / name}", str(src / file)], capture_output=True, text=True)
    print(name, "ok" if r.returncode == 0 else r.stdout); return r.returncode
bad = build("StackRefTarget.dll", "StackRefTarget.cs", "-target:library") or build("StackRef.dll", "StackRef.cs", f"-r:{out / 'StackRefTarget.dll'}")
sys.exit(bad or build("ResumeCatchAlloc.dll", "ResumeCatchAlloc.cs") or build("Depth.dll", "Depth.cs"))
