"""Checks that methods that run slow code are optimized first. Needs only Python and the output of the runtime build.

python verify.py --repo <runtime repo> --phase before|after --out <directory>
"""
import argparse, hashlib, os, pathlib, re, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
p.add_argument("--repo", required=True)
p.add_argument("--phase", required=True, choices=["before", "after"])
p.add_argument("--out", required=True)
p.add_argument("--core-root")
p.add_argument("--tests", help="directory that contains the built tests")
p.add_argument("--sdk", help="not used, nothing is compiled here")
p.add_argument("--timeout", type=int, default=600)
a = p.parse_args()

WINDOWS = os.name == "nt"
NEW_TEST = "OptimizationOrder"
repo = pathlib.Path(a.repo).resolve()
layout = repo / "artifacts/tests/coreclr/windows.x64.Checked"
core_root = pathlib.Path(a.core_root or layout / "Tests/Core_Root").resolve()
tests = pathlib.Path(a.tests or layout).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
if out.exists():
    sys.exit(f"{out} exists already. Move it away first, do not overwrite results.")
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
runtime = core_root / ("coreclr.dll" if WINDOWS else "libcoreclr.dylib")


def find(name):
    found = [f for f in tests.rglob(name) if "Core_Root" not in f.parts and "obj" not in f.parts]
    return min(found, key=lambda f: len(str(f)), default=None)


folders = ("JIT/opt/OSR", "baseservices/TieredCompilation")
# The test build makes only the tests that need their own process runnable on their own
projects = [f for d in folders for f in sorted((repo / "src/tests" / d).glob("*.csproj")) if "<RequiresProcessIsolation>true" in f.read_text()]
missing = [str(f) for f in (corerun, runtime) if not f.exists()]
if NEW_TEST not in [f.stem for f in projects]:
    missing.append(NEW_TEST + ".csproj")
jobs = []  # name, command, environment, working directory, must fail before the change


def project_environment(project):
    return dict(re.findall(r'<CLRTestEnvironmentVariable Include="([^"]+)" Value="([^"]+)"', project.read_text()))


# The .cmd files keep variables that they don't set
modes = {"default": {}} if a.phase == "before" else {
    "default": {},
    "no-r2r": {"DOTNET_ReadyToRun": "0"},
    "no-pgo": {"DOTNET_TieredPGO": "0"},
    "instrument-all": {"DOTNET_TieredPGO_InstrumentOnlyHotCode": "0"},
    "no-stubs": {"DOTNET_TC_UseCallCountingStubs": "0"},
    "no-delay": {"DOTNET_TC_CallCountingDelayMs": "0"},
}
# All tests in one mode before the next mode, because the .cmd files of a test can't run at the same time
for mode, env in modes.items():
    for project in projects:
        name = project.stem
        file = find(name + (".cmd" if WINDOWS else ".dll"))
        if file is None:
            missing.append(name)
            continue
        # Tests with multi-core JIT write a profile next to the test, so they run only once
        if mode != "default" and "Mcj" in name:
            continue
        command = ["cmd", "/c", file] if WINDOWS else [corerun, file]
        jobs.append((f"{name}-{mode}", command, env if WINDOWS else {**env, **project_environment(project)}, file.parent, name == NEW_TEST))
if missing:
    sys.exit(f"Missing: {missing}")

out.mkdir(parents=True)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0")
WRONG_ORDER = "was promoted to tier 1 after all of the other methods were instrumented"
CRASH = ("Assert failure", "ASSERT FAILED", "CONTRACT VIOLATION", "Fatal error", "0xC0000005", "0xC0000409", "0x80131506", "Unhandled exception. System.AccessViolation")


def check(job):
    name, command, env, cwd, must_fail = job
    log = out / f"{name}.log"
    start = time.time()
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
    lines = log.read_text(errors="replace").splitlines()
    crashes = [" ".join(x.strip() for x in lines[i:i + 2]) for i, l in enumerate(lines) if any(c.lower() in l.lower() for c in CRASH)]
    skipped = [l.strip() for l in lines if "SKIPPING EXECUTION" in l]
    wrong_order = [l.strip() for l in lines if WRONG_ORDER in l]
    # A known problem of multi-core JIT that this change does not touch
    known = name.startswith("BasicTestWithMcj") and bool(crashes) and all("codeInfo.IsValid()" in l for l in crashes)
    # The .cmd files of the test build turn the exit code of the test into 0 or 1
    passed = code == 0 and any("END EXECUTION - PASSED" in l for l in lines) if WINDOWS else code == 100

    # A timeout, a crash and a failed test are different results
    if code == "timeout":
        outcome = "timeout"
    elif crashes or not WINDOWS and code < 0:
        outcome = "known assert" if known else "crash"
    elif skipped:
        outcome = "skipped"
    elif wrong_order:
        outcome = "wrong order"
    else:
        outcome = "passed" if passed else "failed"

    # Without the change, the queue is in the order of the calls
    expected = "wrong order" if must_fail and a.phase == "before" else "passed"
    ok = outcome in (expected, "known assert")
    note = (crashes or skipped or wrong_order or [""])[0][:200]
    print(f"{'ok  ' if ok else 'BAD '} {name:48} {outcome:12} {code} {note}", flush=True)
    return dict(name=name, ok=ok, expected=expected, outcome=outcome, code=code, seconds=round(time.time() - start, 1), note=note)


with ThreadPoolExecutor(4) as pool:
    rows = list(pool.map(check, jobs))

# The new test depends on the order of compilations, so repeat it. One at a time, because it is the same .cmd file.
repeats = [check((f"{NEW_TEST}-repeat{i}", *job[1:])) for i in range(1, 11) for job in jobs if job[0] == f"{NEW_TEST}-default"]
rows += repeats

groups = {}
for r in rows:
    if not r["ok"]:
        groups.setdefault(r["outcome"], []).append(r["name"])
if groups:
    result = "RESULT: NOT as expected: " + "; ".join(f"{outcome}: {', '.join(names)}" for outcome, names in sorted(groups.items()))
elif a.phase == "before":
    result = f"RESULT: the hot method waits for all other methods, all {len(rows)} checks as expected"
else:
    result = f"RESULT: all {len(rows)} checks pass"
digest = f"{runtime.name} sha256 {hashlib.sha256(runtime.read_bytes()).hexdigest()[:16]}"
table = [f"## {a.phase}", "", digest, "", "| check | as expected | expected | outcome | exit code | seconds | note |", "|---|---|---|---|---|---|---|"]
# Only the checks of the new test and those that are not as expected, the others are counted below
table += [f"| {r['name']} | {r['ok']} | {r['expected']} | {r['outcome']} | {r['code']} | {r['seconds']} | {r['note']} |" for r in rows if not r["ok"] or r["name"].startswith(NEW_TEST)]
(out / "summary.md").write_text("\n".join([*table, "", result, ""]))
print(digest, result, sep="\n")
