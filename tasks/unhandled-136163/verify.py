"""Checks the exit codes of unhandled exceptions from P/Invokes in interpreted code. Needs only Python and the output of the runtime build.

python verify.py --repo <runtime repo> --phase before|after --out <directory>
"""
import argparse, csv, glob, hashlib, os, pathlib, shutil, subprocess, sys, time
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
sdk = pathlib.Path(a.sdk or repo / ".dotnet").resolve()
out = pathlib.Path(a.out).resolve() / a.phase
if out.exists():
    sys.exit(f"{out} exists already. Move it away first, do not overwrite results.")
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
runtime = core_root / ("coreclr.dll" if WINDOWS else "libcoreclr.dylib")
testers = [f for f in pathlib.Path(a.tests or layout).resolve().rglob("unhandledTester.dll") if "obj" not in f.parts]
if not corerun.exists() or not runtime.exists() or not testers:
    sys.exit(f"Missing: {corerun}, {runtime} or unhandledTester.dll")
tests = min(testers, key=lambda f: len(str(f))).parent
if not (tests / "unhandled.dll").exists():
    sys.exit(f"Missing: {tests / 'unhandled.dll'}")
out.mkdir(parents=True)
work = out / "work"
work.mkdir()

# The usual exit code of an unhandled managed exception
UNHANDLED = 0xE0434352 if WINDOWS else 128 + 6
HARDWARE = {UNHANDLED, 0xC0000005} if WINDOWS else {UNHANDLED}
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), CORE_LIBRARIES=str(core_root), DOTNET_DbgEnableMiniDump="0")


def run(command, env, log, cwd):
    with open(log, "wb") as f:
        process = subprocess.Popen([str(c) for c in command], env={**base, **env}, cwd=cwd, stdout=f, stderr=subprocess.STDOUT)
        try:
            code = process.wait(a.timeout)
            return code & 0xFFFFFFFF if WINDOWS else 128 - code if code < 0 else code
        except subprocess.TimeoutExpired:
            if WINDOWS:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
            process.kill()
            process.wait()
            return "timeout"


# Compile the probe with the compiler of the SDK that the repo uses
csc = sorted(glob.glob(str(sdk / "sdk/*/Roslyn/bincore/csc.dll")))[-1]
probe = work / "unh.dll"
references = [f"-r:{core_root / n}.dll" for n in ("System.Private.CoreLib", "System.Runtime", "System.Console")]
subprocess.run([str(sdk / ("dotnet.exe" if WINDOWS else "dotnet")), csc, "-nologo", "-optimize+", "-nostdlib", f"-out:{probe}", *references,
                str(pathlib.Path(__file__).resolve().with_name("probe.cs"))], check=True)

# mode -> settings of the probe, settings of the test, whether the crash is known to occur without the fix (None: not known)
MODES = {
    "jit": ({}, {}, False),
    "interpreted": ({"DOTNET_Interpreter": "unh!*"}, {"DOTNET_Interpreter": "unhandled!*"}, True),
    "interpmode1": ({"DOTNET_InterpMode": "1"}, {"DOTNET_InterpMode": "1"}, True),
    "interpmode3": ({"DOTNET_InterpMode": "3"}, {"DOTNET_InterpMode": "3"}, None),
}
jobs = []  # group, name, mode, environment, command, expected exit codes, crash without the fix, working directory
for mode, (probe_env, test_env, crash) in MODES.items():
    for name in ("caught", "throw", "null", "missing", "missing2", "finally", "thread"):
        expected = {100} if name == "caught" else HARDWARE if name == "null" else {UNHANDLED}
        jobs.append(("probe", name, mode, probe_env, [corerun, probe, name], expected, crash if name in ("missing", "missing2", "finally", "thread") else False, work))
    # The programs of the official test, one by one
    for name in ("main", "mainhardware", "mainthreadinterrupted", "secondary", "secondaryhardware", "secondarythreadinterrupted", "foreign", "pinvoke"):
        expected = HARDWARE if name.endswith("hardware") else {UNHANDLED}
        jobs.append(("program", name, mode, test_env, [corerun, tests / "unhandled.dll", name], expected, crash if name == "pinvoke" else False, tests))
    # The official test itself. It deletes a file of its directory, so it runs in a copy.
    copy = work / f"tester-{mode}"
    shutil.copytree(tests, copy)
    jobs.append(("test", "unhandledTester", mode, test_env, [corerun, copy / "unhandledTester.dll"], {100}, crash, copy))


def check(job):
    group, name, mode, env, command, expected, crash, cwd = job
    log = out / f"{group}-{name}-{mode}.log"
    start = time.time()
    code = run(command, env, log, cwd)
    lines = log.read_text(errors="replace").splitlines()
    asserts = [" ".join(x.strip() for x in lines[i:i + 2]) for i, l in enumerate(lines) if "Assert failure" in l or "ASSERT FAILED" in l or "AV in clr" in l or "CONTRACT VIOLATION" in l.upper()]
    # An unhandled exception must also be reported with its type
    reported = group == "test" or name == "caught" or any(l.startswith("Unhandled exception. System.") for l in lines)
    good = code in expected and not asserts and reported
    as_expected = good if a.phase == "after" or crash is False else True if crash is None else not good
    shown = f"0x{code:08X}" if WINDOWS and code != "timeout" else str(code)
    return dict(group=group, name=name, mode=mode, good=good, as_expected=as_expected, exit_code=shown, seconds=round(time.time() - start, 1), note=(asserts or [""])[0][:200])


rows = []
with ThreadPoolExecutor(3) as pool:
    for r in pool.map(check, jobs):
        rows.append(r)
        print(f"{'ok  ' if r['good'] else 'FAIL'} {'' if r['as_expected'] else 'NOT EXPECTED '}{r['group']:7} {r['name']:28} {r['mode']:12} {r['exit_code']} {r['note'][:100]}", flush=True)

with open(out / "results.csv", "w", newline="") as f:
    writer = csv.DictWriter(f, rows[0].keys())
    writer.writeheader()
    writer.writerows(rows)
wrong = [f"{r['name']}/{r['mode']}" for r in rows if not r["as_expected"]]
result = "RESULT: NOT as expected: " + ", ".join(wrong) if wrong else "RESULT: the crash is reproduced" if a.phase == "before" else f"RESULT: all {len(rows)} checks pass"
digest = f"{runtime.name} sha256 {hashlib.sha256(runtime.read_bytes()).hexdigest()[:16]}"
table = [f"## {a.phase}", "", digest, "", "| kind | name | mode | good | as expected | exit code | note |", "|---|---|---|---|---|---|---|"]
table += [f"| {r['group']} | {r['name']} | {r['mode']} | {r['good']} | {r['as_expected']} | {r['exit_code']} | {r['note']} |" for r in rows]
(out / "summary.md").write_text("\n".join([*table, "", result, ""]))
print(digest, result, sep="\n")
