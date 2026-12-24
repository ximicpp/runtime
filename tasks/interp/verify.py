"""Runs the repro programs and the tests of the seven interpreter fixes and the stack trace cache fix. Needs only Python and the output of the runtime build.

python verify.py --repo <runtime repo> --phase before|after --out <directory>
"""
import argparse, collections, csv, glob, hashlib, os, pathlib, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
p.add_argument("--repo", required=True)
p.add_argument("--phase", required=True, choices=["before", "after"])
p.add_argument("--out", required=True)
p.add_argument("--core-root")
p.add_argument("--tests", help="directory that contains the built tests")
p.add_argument("--sdk", help="directory of the .NET SDK")
p.add_argument("--timeout", type=int, default=300)
a = p.parse_args()

WINDOWS = os.name == "nt"
repo = pathlib.Path(a.repo).resolve()
layout = repo / "artifacts/tests/coreclr/windows.x64.Checked"
core_root = pathlib.Path(a.core_root or layout / "Tests/Core_Root").resolve()
tests = pathlib.Path(a.tests or layout).resolve()
sdk = pathlib.Path(a.sdk or repo / ".dotnet").resolve()
out = pathlib.Path(a.out).resolve() / a.phase
if out.exists():
    sys.exit(f"{out} exists already. Move it away first, do not overwrite results.")
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
runtime = [core_root / n for n in (("coreclr.dll", "clrinterpreter.dll") if WINDOWS else ("libcoreclr.dylib", "libclrinterpreter.dylib"))]
for f in [corerun, *runtime]:
    if not f.exists():
        sys.exit(f"Missing: {f}")


def find(name):
    # The copy next to the tester has the native library of the test
    found = [f for f in tests.rglob(name) if "Core_Root" not in f.parts and "obj" not in f.parts]
    found.sort(key=lambda f: ("Tester" not in str(f.parent), len(str(f))))
    return found[0] if found else None


TESTS = {
    # The first two run the test as compiled code, which is what happens to it in the ReadyToRun test runs
    "interpreter": (find("Interpreter.dll"), [dict(DOTNET_TieredCompilation="0"), dict(DOTNET_TieredCompilation="1"), dict(DOTNET_Interpreter="RunInterpreterTests"), dict(DOTNET_Interpreter="RunInterpreterTests", DOTNET_InterpMode="1"), dict(DOTNET_Interpreter="RunInterpreterTests", DOTNET_InterpMode="3")]),
    "field-access": (find("Runtime_137666.dll"), [{}, dict(DOTNET_InterpMode="1"), dict(DOTNET_InterpMode="3")]),
    "stackoverflow": (find("stackoverflowtester.dll"), [{}, dict(DOTNET_InterpMode="1"), dict(DOTNET_InterpMode="3")]),
}
missing = [n for n, (f, _) in TESTS.items() if f is None]
if missing and WINDOWS:
    sys.exit(f"Missing tests: {missing}")

out.mkdir(parents=True)
work = out / "work"
work.mkdir()
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), CORE_LIBRARIES=str(core_root), DOTNET_TieredCompilation="0", DOTNET_DbgEnableMiniDump="0")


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
    return code


# Compile the repro programs with the compiler of the SDK that the repo uses
dotnet = sdk / ("dotnet.exe" if WINDOWS else "dotnet")
csc = sorted(glob.glob(str(sdk / "sdk/*/Roslyn/bincore/csc.dll")))[-1]
source = pathlib.Path(__file__).resolve().with_name("repro")
names = "System.Private.CoreLib System.Runtime System.Console System.Collections System.Threading System.Linq System.Runtime.InteropServices System.Memory System.Diagnostics.StackTrace".split()
references = [f"-r:{core_root / n}.dll" for n in names]


def compile(target, file, *extra):
    subprocess.run([str(dotnet), csc, "-nologo", "-nostdlib", "-unsafe", "-optimize+", "-langversion:preview", "-features:runtime-async=on",
                    "-nowarn:CS1701,CS0169,CS8632,CS0649", *references, *extra, f"-out:{target}", str(source / file)], check=True)


(work / "v1").mkdir()
compile(work / "v1/lib.dll", "lib1.cs", "-target:library")
compile(work / "lib.dll", "lib2.cs", "-target:library")
# issue -> text that the correct output contains, and whether main is known to fail on every platform
REPRO = {
    "137658": ("Stack overflow.", True),
    "137659": ("oom=True small=64", True),
    "137660": ("Stack overflow.", False),
    "137662": ("finalized before use: False", True),
    "137664": ("Object:System.Object", True),
    "137665": ("False", True),
    "137666": ("FieldAccessException", True),
    "137667": ("190", True),
    # The race is too rare to be seen here, so this only checks that the offsets are right. It runs as compiled code.
    "134258": ("wrong 0", False),
}
for n in REPRO:
    compile(work / f"{n}.dll", f"{n}.cs", *(["-r:" + str(work / "v1/lib.dll")] if n == "137666" else []))

rows = []


def check(kind, name, mode, command, env, log, cwd, passed, must_fail):
    start = time.time()
    code = run(command, env, log, cwd)
    content = log.read_text(errors="replace")
    asserts = [l.strip() for l in content.splitlines() if "Assert failure" in l or "ASSERT FAILED" in l or "CONTRACT VIOLATION" in l.upper() or "called in a" in l]
    ok = passed(code, content) and not asserts
    shown = f"0x{code & 0xFFFFFFFF:08X}" if WINDOWS and isinstance(code, int) else str(code)
    return dict(phase=a.phase, kind=kind, name=name, mode=mode, ok=ok, must_fail_before=must_fail, exit_code=shown,
                seconds=round(time.time() - start, 1), first_assert=(asserts or [""])[0][:200])


jobs = []
for n, (expected, must_fail) in REPRO.items():
    compiled = n == "134258"
    jobs.append(("repro", n, "default" if compiled else "interp3", [corerun, work / f"{n}.dll"], {} if compiled else dict(DOTNET_InterpMode="3"), out / f"repro-{n}.log", work,
                 lambda code, text, e=expected: code != "timeout" and e in text, must_fail))
for name, (file, modes) in TESTS.items():
    if file is None:
        continue
    for env in modes:
        compiled = "DOTNET_TieredCompilation" in env
        mode = "interp" + env["DOTNET_InterpMode"] if "DOTNET_InterpMode" in env else "jit-tc" + env["DOTNET_TieredCompilation"] if compiled else "default"
        # Without the fixes, the tests fail whenever interpreted code is involved
        jobs.append(("test", name, mode, [corerun, file], env, out / f"test-{name}-{mode}.log", file.parent,
                     lambda code, text: code == 100, not compiled and (name == "interpreter" or mode != "default")))

with ThreadPoolExecutor(3) as pool:
    for r in pool.map(lambda j: check(*j), jobs):
        rows.append(r)
        print(f"{'ok  ' if r['ok'] else 'FAIL'} {r['kind']:5} {r['name']:13} {r['mode']:8} {r['exit_code']} {r['first_assert']}", flush=True)

with open(out / "results.csv", "w", newline="") as f:
    writer = csv.DictWriter(f, rows[0].keys())
    writer.writeheader()
    writer.writerows(rows)
hashes = [f"{f.name} sha256 {hashlib.sha256(f.read_bytes()).hexdigest()[:16]}" for f in runtime]
if a.phase == "before":
    # Without the check, the recursion overwrites the memory after the interpreter stack. The result varies, it can be the right one.
    wrong = [r for r in rows if r["ok"] == r["must_fail_before"] and r["name"] not in ("137658", "137660", "stackoverflow")]
    result = "RESULT: the problems are reproduced" if not wrong else "RESULT: NOT as expected: " + ", ".join(f"{r['name']}/{r['mode']}" for r in wrong)
else:
    wrong = [r for r in rows if not r["ok"]]
    result = f"RESULT: all {len(rows)} checks pass" if not wrong else "RESULT: FAILED: " + ", ".join(f"{r['name']}/{r['mode']}" for r in wrong)
if missing:
    result += f" (tests not found: {', '.join(missing)})"
lines = [f"## {a.phase}", "", *hashes, "", "| kind | name | mode | ok | exit code | assert |", "|---|---|---|---|---|---|"]
lines += [f"| {r['kind']} | {r['name']} | {r['mode']} | {r['ok']} | {r['exit_code']} | {r['first_assert']} |" for r in rows]
(out / "summary.md").write_text("\n".join([*lines, "", result, ""]))
print(*hashes, result, sep="\n")
