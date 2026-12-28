"""The official test ShuffleThunks in several settings, and once with a wrong expected value: then it has to fail, so it really checks something"""
import argparse, os, pathlib, platform, re, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
root, tests, repo = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve(), pathlib.Path(a.repo).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence
evidence = Evidence(out, [root, root / "PDB"], reports=6)
print(platform.platform(), platform.machine(), subprocess.run(["git", "log", "-1", "--format=%H"], cwd=repo, capture_output=True, text=True).stdout, flush=True)
find = lambda: next(f for f in sorted(tests.rglob("ShuffleThunks.dll")) if root not in f.parents and "obj" not in f.parts and "IL-CG2" not in f.parts)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
states = {}


def run(name, command, cwd, settings, limit=3600):
    r = subprocess.run([str(c) for c in command], cwd=cwd, env={**base, **settings}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=limit)
    text = r.stdout.decode(errors="replace")
    (out / (re.sub(r"[^\w.=]+", "-", name) + ".log")).write_text(text, encoding="utf-8")
    print(f"=== {name}: exit code {r.returncode & 0xFFFFFFFF:#x}", text[-1500:], "=== END", sep="\n", flush=True)
    return r.returncode, text


dll = find()
for name, settings in (("default", {}), ("TieredCompilation=0", {"DOTNET_TieredCompilation": "0"}), ("InterpMode=1", {"DOTNET_InterpMode": "1"}), ("InterpMode=3", {"DOTNET_InterpMode": "3"}), ("JitStress=2", {"DOTNET_JitStress": "2"}), ("GCStress=3", {"DOTNET_GCStress": "3"}), ("GCStress=0xC", {"DOTNET_GCStress": "0xC"})):
    states[name] = run(name, [root / "corerun.exe", dll], dll.parent, settings)[0] == 100
copy = pathlib.Path(r"C:\precompiled") / "ShuffleThunks"
shutil.copytree(dll.parent, copy)
code, text = run("precompiled", ["cmd", "/d", "/c", copy / "ShuffleThunks.cmd"], copy, {"RunCrossGen2": "1"})
states["precompiled"] = code == 0 and "END EXECUTION - PASSED" in text and "crossgen2" in text.lower()
source = repo / "src/tests/baseservices/delegates/ShuffleThunks/ShuffleThunks.cs"
right = source.read_text(encoding="utf-8")
wrong = right.replace("Assert.Equal(54321, fiveLongs(1, 2, 3, 4, 5));", "Assert.Equal(54322, fiveLongs(1, 2, 3, 4, 5));")
if wrong == right:
    sys.exit("RESULT: NOT as expected, the source has changed")
source.write_text(wrong, encoding="utf-8")
system, arch, flavor = root.parents[1].name.split(".")
made = subprocess.run(["cmd", "/d", "/c", "src\\tests\\build.cmd", arch, flavor.lower(), "test", "baseservices\\delegates\\ShuffleThunks\\ShuffleThunks.csproj"], cwd=repo, env={**os.environ, "BuildAllTestsAsStandalone": "true"}, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
print("the broken test: build", made.returncode, made.stdout[-600:], flush=True)
source.write_text(right, encoding="utf-8")
code, text = run("broken on purpose", [root / "corerun.exe", find()], dll.parent, {})
states["broken on purpose fails"] = code != 100 and "54322" in text
result = f"RESULT: {'all as expected' if all(states.values()) else 'NOT as expected'}, {states}"
(out / "summary.md").write_text(result + "\n", encoding="utf-8")
print(result)
sys.exit("NOT" in result)
