"""Compares interpreted code with compiled code in the programs of `cases`, and runs the interpreter tests of the repo.

python verify.py --repo <runtime repo> --phase before|after --out <directory>
"""
import argparse, glob, os, pathlib, subprocess, sys
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
p.add_argument("--repo", required=True)
p.add_argument("--phase", required=True, choices=["before", "after"])
p.add_argument("--out", required=True)
p.add_argument("--core-root", required=True)
p.add_argument("--tests", required=True, help="directory that contains the built tests")
p.add_argument("--sdk", help="directory of the .NET SDK")
p.add_argument("--timeout", type=int, default=300)
a = p.parse_args()

WINDOWS = os.name == "nt"
core_root = pathlib.Path(a.core_root).resolve()
tests = pathlib.Path(a.tests).resolve()
sdk = pathlib.Path(a.sdk or pathlib.Path(a.repo) / ".dotnet").resolve()
out = pathlib.Path(a.out).resolve() / a.phase
if out.exists():
    sys.exit(f"{out} exists already. Move it away first, do not overwrite results.")
work = out / "work"
work.mkdir(parents=True)
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), CORE_LIBRARIES=str(core_root), DOTNET_DbgEnableMiniDump="0")


def run(command, env, log, cwd):
    with open(log, "wb") as f:
        process = subprocess.Popen([str(c) for c in command], env={**base, **env}, cwd=cwd, stdout=f, stderr=subprocess.STDOUT)
        try:
            code = process.wait(a.timeout)
        except subprocess.TimeoutExpired:
            if WINDOWS:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
            process.kill()
            process.wait()
            code = "timeout"
    return code, log.read_text(errors="replace")


dotnet = sdk / ("dotnet.exe" if WINDOWS else "dotnet")
csc = sorted(glob.glob(str(sdk / "sdk/*/Roslyn/bincore/csc.dll")))[-1]
references = [f"-r:{f}" for f in sorted(core_root.glob("System*.dll")) if not f.name.endswith(".Native.dll")]
rows = []


def add(kind, name, mode, good, detail):
    rows.append((kind, name, mode, good, detail))
    print(f"{'ok  ' if good else 'FAIL'} {kind:7} {name:10} {mode:8} {detail}", flush=True)


# The interpreted code has to print the same as the compiled code
MODES = {"interp0": dict(DOTNET_InterpMode="0", DOTNET_Interpreter="P:*"), **{f"interp{m}": dict(DOTNET_InterpMode=str(m)) for m in (1, 2, 3)}}
for source in sorted(pathlib.Path(__file__).resolve().parent.glob("cases/*.cs")):
    program = work / f"{source.stem}.dll"
    subprocess.run([str(dotnet), csc, "-nologo", "-nostdlib", "-unsafe", "-optimize+", "-langversion:preview", "-warn:0", *references, f"-out:{program}", str(source)], check=True)
    code, expected = run([corerun, program], {}, out / f"{source.stem}-compiled.log", work)
    cases = len(expected.splitlines())
    if code != 0 or not cases or "WRONG" in expected:
        add("program", source.stem, "compiled", False, f"exit code {code}, {cases} cases")
        continue
    with ThreadPoolExecutor(3) as pool:
        for mode, (code, text) in zip(MODES, pool.map(lambda m: run([corerun, program], MODES[m], out / f"{source.stem}-{m}.log", work), MODES)):
            lines = text.splitlines()
            different = sum(x != y for x, y in zip(expected.splitlines(), lines)) + abs(cases - len(lines))
            add("program", source.stem, mode, code == 0 and different == 0, f"exit code {code}, {different} of {cases} cases are different")

found = sorted((f for f in tests.rglob("Interpreter.dll") if "Core_Root" not in f.parts and "obj" not in f.parts), key=lambda f: ("Tester" not in str(f.parent), len(str(f))))
if not found:
    sys.exit("Missing: Interpreter.dll")
I = "RunInterpreterTests"
TESTS = {"compiled": {}, "interp0": dict(DOTNET_InterpMode="0", DOTNET_Interpreter=I), "interp1": dict(DOTNET_InterpMode="1", DOTNET_Interpreter=I), "interp3": dict(DOTNET_InterpMode="3", DOTNET_Interpreter=I)}
with ThreadPoolExecutor(3) as pool:
    for mode, (code, text) in zip(TESTS, pool.map(lambda m: run([corerun, found[0]], TESTS[m], out / f"test-{m}.log", found[0].parent), TESTS)):
        problem = next((l.strip()[:150] for l in text.splitlines() if "Assert failure" in l or "ASSERT FAILED" in l), "")
        add("test", "Interpreter", mode, code == 100 and not problem, f"exit code {code} {problem}")

if a.phase == "before":
    # Everything that is interpreted fails, except that stores in methods from Reflection.Emit don't match the filter of mode 0
    wrong = [r for r in rows if r[3] != (r[2] == "compiled") and r[1:3] != ("stind", "interp0")]
    result = "RESULT: the problems are reproduced" if not wrong else "RESULT: NOT as expected: " + ", ".join(f"{r[1]}/{r[2]}" for r in wrong)
else:
    wrong = [r for r in rows if not r[3]]
    result = f"RESULT: all {len(rows)} checks pass" if not wrong else "RESULT: FAILED: " + ", ".join(f"{r[1]}/{r[2]}" for r in wrong)
lines = [f"## {a.phase}", "", "| kind | name | mode | ok | detail |", "|---|---|---|---|---|", *(f"| {' | '.join(map(str, r))} |" for r in rows), "", result, ""]
(out / "summary.md").write_text("\n".join(lines), encoding="utf-8")
print(result)
