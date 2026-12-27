"""verify.py ... NAME: the generated script of a test that GC stress excludes. Once as it is: the test has to run and pass. Once with
DOTNET_GCStress=0xC: the script has to say that it skips the test and return 0"""
import argparse, os, pathlib, re, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("test")
a = p.parse_args()
root, tests, out = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve(), pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
script = next(f for f in sorted(tests.rglob(f"{a.test}.sh")) if "Core_Root" not in f.parts)
text = script.read_text(errors="replace")
print(script.relative_to(tests), *[l for l in text.splitlines() if re.search(r"GCStress|InterpMode|DOTNET_Interp", l)], sep="\n  ", flush=True)
(out / script.name).write_text(text)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
wrong = []
SKIP = "SKIPPING EXECUTION BECAUSE DOTNET_GCStress IS SET"
for name, more in (("normal", {}), ("GCStress=0xC", {"DOTNET_GCStress": "0xC"})):
    began = time.time()
    r = subprocess.run(["bash", str(script)], cwd=script.parent, env={**base, **more}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=1800)
    said = r.stdout.decode(errors="replace")
    (out / f"{name.replace('=', '-')}.log").write_text(said)
    skipped, passed = SKIP in said, "END EXECUTION - PASSED" in said
    print(f"=== {name}: exit code {r.returncode}, {time.time() - began:.1f} s, skipped {skipped}, ran and passed {passed}", said[-6000:], "=== END", sep="\n", flush=True)
    if r.returncode or (skipped, passed) != ((True, False) if more else (False, True)):
        wrong.append(name)
result = f"RESULT: {'NOT as expected: ' + ', '.join(wrong) if wrong else 'the script runs the test normally and skips it with GC stress'}"
(out / "summary.md").write_text(result + "\n")
print(result)
sys.exit(bool(wrong))
