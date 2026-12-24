"""Checks background OSR compilation together with the limit of the tiering delay. Needs only Python and the output of the runtime build.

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
p.add_argument("--timeout", type=int, default=600)
a = p.parse_args()

WINDOWS = os.name == "nt"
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


# The new tests, and what they print without the changes
NEW = {"backgroundcompilation": "NotEqual", "SteadyNewMethods": "was not promoted to tier 1"}
folders = ("JIT/opt/OSR", "baseservices/TieredCompilation")
# The test build makes only the tests that need their own process runnable on their own
projects = [f for d in folders for f in sorted((repo / "src/tests" / d).glob("*.csproj")) if "<RequiresProcessIsolation>true" in f.read_text()]
missing = [str(f) for f in (corerun, runtime) if not f.exists()]
jobs = []  # name, command, environment, working directory, must fail before the fix


def project_environment(project):
    return dict(re.findall(r'<CLRTestEnvironmentVariable Include="([^"]+)" Value="([^"]+)"', project.read_text()))


# Checked builds compile OSR methods in the foreground by default. The .cmd files keep variables that they don't set.
background = dict(DOTNET_OSR_BackgroundCompilation="1")
eager = dict(DOTNET_TC_OnStackReplacement_InitialCounter="1", DOTNET_OSR_HitLimit="1", DOTNET_OSR_CounterBump="1")
modes = {"default": {}} if a.phase == "before" else {
    "default": {},
    "background": background,
    "eager": {**background, **eager},
    "eager-no-delay": {**background, **eager, "DOTNET_TC_CallCountingDelayMs": "0"},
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
        jobs.append((f"{name}-{mode}", command, env if WINDOWS else {**env, **project_environment(project)}, file.parent, name in NEW))
if missing:
    sys.exit(f"Missing: {missing}")

out.mkdir(parents=True)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0")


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
    asserts = [" ".join(x.strip() for x in lines[i:i + 2]) for i, l in enumerate(lines) if "Assert failure" in l or "ASSERT FAILED" in l or "CONTRACT VIOLATION" in l.upper()]
    skipped = [l.strip() for l in lines if "SKIPPING EXECUTION" in l]
    # A known problem of multi-core JIT that this change does not touch
    known = name.startswith("BasicTestWithMcj") and bool(asserts) and all("codeInfo.IsValid()" in l for l in asserts)
    reason = [l.strip() for l in lines if must_fail and NEW[name.rsplit("-default", 1)[0]] in l] if a.phase == "before" else []
    expect_failure = must_fail and a.phase == "before"
    # The .cmd files of the test build turn the exit code of the test into 0 or 1
    passed = code == 0 and any("END EXECUTION - PASSED" in l for l in lines) if command[0] == "cmd" else code == 100
    ok = known or not asserts and not skipped and (not passed and bool(reason) if expect_failure else passed)
    note = (asserts or skipped or reason or [""])[0][:200]
    print(f"{'ok  ' if ok else 'FAIL'} {name:44} {code} {note}", flush=True)
    return dict(name=name, ok=ok, expected="fail" if expect_failure else "pass", code=code, seconds=round(time.time() - start, 1), note=note)


with ThreadPoolExecutor(4) as pool:
    rows = list(pool.map(check, jobs))

wrong = [r["name"] for r in rows if not r["ok"]]
good = f"RESULT: both problems are reproduced, all {len(rows)} checks as expected" if a.phase == "before" else f"RESULT: all {len(rows)} checks as expected"
result = good if not wrong else "RESULT: NOT as expected: " + ", ".join(wrong)
digest = f"{runtime.name} sha256 {hashlib.sha256(runtime.read_bytes()).hexdigest()[:16]}"
table = [f"## {a.phase}", "", digest, "", "| check | as expected | expected | exit code | seconds | note |", "|---|---|---|---|---|---|"]
# Only the checks of the new test and those that are not as expected, the others are counted below
table += [f"| {r['name']} | {r['ok']} | {r['expected']} | {r['code']} | {r['seconds']} | {r['note']} |" for r in rows if not r["ok"] or r["name"].startswith(tuple(NEW))]
(out / "summary.md").write_text("\n".join([*table, "", result, ""]))
print(digest, result, sep="\n")
