"""Checks the three multi-core JIT fixes. Needs only Python and the output of the runtime build.

python verify.py --repo <runtime repo> --phase before|after --out <directory>
"""
import argparse, glob, hashlib, os, pathlib, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
p.add_argument("--repo", required=True)
p.add_argument("--phase", required=True, choices=["before", "after"])
p.add_argument("--out", required=True)
p.add_argument("--core-root")
p.add_argument("--tests", help="directory that contains the built tests")
p.add_argument("--sdk", help="directory of the .NET SDK")
p.add_argument("--timeout", type=int, default=600)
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
runtime = core_root / ("coreclr.dll" if WINDOWS else "libcoreclr.dylib")


def find(name):
    found = [f for f in tests.rglob(name) if "Core_Root" not in f.parts and "obj" not in f.parts]
    return min(found, key=lambda f: len(str(f)), default=None)


in_memory = find("McjInMemoryAssembly.dll")
basic = find("BasicTestWithMcj.cmd")
basic_dll = find("BasicTestWithMcj.dll")
stop = find("McjRecorderTimeoutBeforeStop.dll")
missing = [str(f) for f in (corerun, runtime) if not f.exists()]
missing += [n for n, f in (("McjInMemoryAssembly.dll", in_memory), ("BasicTestWithMcj.cmd", basic), ("BasicTestWithMcj.dll", basic_dll), ("McjRecorderTimeoutBeforeStop.dll", stop)) if f is None and (WINDOWS or n in ("McjInMemoryAssembly.dll", "BasicTestWithMcj.dll"))]
if missing:
    sys.exit(f"Missing: {missing}")
crossgen = core_root / "crossgen2/crossgen2.exe"
if WINDOWS and not crossgen.exists():
    sys.exit(f"Missing: {crossgen}")

out.mkdir(parents=True)
work = out / "work"
work.mkdir()
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0")

dotnet = sdk / ("dotnet.exe" if WINDOWS else "dotnet")
csc = sorted(glob.glob(str(sdk / "sdk/*/Roslyn/bincore/csc.dll")))[-1]
references = [f"-r:{core_root / n}.dll" for n in "System.Private.CoreLib System.Runtime System.Console System.Threading System.Runtime.Extensions".split() if (core_root / f"{n}.dll").exists()]
subprocess.run([str(dotnet), csc, "-nologo", "-nostdlib", "-nowarn:CS1701", *references, f"-out:{work / 'WriteDelay.dll'}", str(pathlib.Path(__file__).resolve().with_name("WriteDelay.cs"))], check=True)

# The third problem needs a framework assembly with ReadyToRun code that nothing else uses. corerun prefers the files in CORE_LIBRARIES.
r2r = work / "r2r"
r2r.mkdir()
if WINDOWS:
    name = "System.Collections.Specialized.dll"
    with open(out / "crossgen2.log", "wb") as f:
        subprocess.run([str(crossgen), str(core_root / name), "--out", str(r2r / name), "-r", str(core_root / "*.dll"), "--targetos", "windows", "--targetarch", "x64"], env=base, check=True, stdout=f, stderr=subprocess.STDOUT)

# name, command, environment, working directory, must fail before the fixes (None: both results are fine), number of runs
jobs = []
for mode, env in {"default": {}, "tc0": dict(DOTNET_TieredCompilation="0"), "pgo0": dict(DOTNET_TieredPGO="0"), "wx0": dict(DOTNET_EnableWriteXorExecute="0")}.items():
    (work / mode).mkdir()
    jobs.append((f"in-memory-{mode}", [corerun, in_memory], env, work / mode, True, 1))
jobs.append(("delay-300s", [corerun, work / "WriteDelay.dll", "d300.mcj"], dict(DOTNET_MultiCoreJitProfileWriteDelay="12C"), work, WINDOWS, 1))
jobs.append(("delay-default", [corerun, work / "WriteDelay.dll", "d12.mcj"], {}, work, False, 1))
(work / "eager").mkdir()
jobs.append(("eager-fixups", [corerun, basic_dll], dict(CORE_LIBRARIES=str(r2r)), work / "eager", True, 3))
if basic and WINDOWS:
    jobs.append(("basic-mcj", ["cmd", "/c", str(basic)], {}, basic.parent, None, 1))
if stop:
    jobs.append(("stop-after-timeout", [corerun, stop], dict(DOTNET_MultiCoreJitProfileWriteDelay="1"), work, False, 1))


def passed(command, code, text):
    # A test returns 100. The generated .cmd file of a test returns 0 instead, also when it skips the test.
    return code == 0 and "END EXECUTION - PASSED" in text if command[0] == "cmd" else code == 100


def check(job):
    name, command, env, cwd, must_fail, runs = job
    log = out / f"{name}.log"
    start = time.time()
    with open(log, "wb") as f:
        # The first run records the profile, the next ones play it back
        for _ in range(runs):
            process = subprocess.Popen([str(c) for c in command], env={**base, **env}, cwd=cwd, stdout=f, stderr=subprocess.STDOUT)
            try:
                code = process.wait(a.timeout)
            except subprocess.TimeoutExpired:
                if WINDOWS:
                    subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
                process.kill()
                process.wait()
                code = "timeout"
            if code != 100:
                break
    text = log.read_text(errors="replace")
    lines = text.splitlines()
    asserts = [l.strip() + " " + " ".join(x.strip() for x in lines[i + 1:i + 2]) for i, l in enumerate(lines) if "Assert failure" in l or "ASSERT FAILED" in l or "CONTRACT VIOLATION" in l.upper()]
    ok = passed(command, code, text) and not asserts
    note = (asserts or [l for l in lines if "exit code 1" in l and "exit code 100" not in l or "written early" in l] or [""])[0][:200]
    print(f"{'ok  ' if ok else 'FAIL'} {name:20} {code} {note}", flush=True)
    return dict(name=name, ok=ok, must_fail=must_fail, code=code, seconds=round(time.time() - start, 1), note=note, asserts=bool(asserts))


with ThreadPoolExecutor(3) as pool:
    rows = list(pool.map(check, jobs))

if a.phase == "before":
    wrong = [r["name"] for r in rows if r["ok"] == r["must_fail"] or r["asserts"] and r["name"] not in ("eager-fixups", "basic-mcj")]
    result = "RESULT: the problems are reproduced" if not wrong else "RESULT: NOT as expected: " + ", ".join(wrong)
else:
    wrong = [r["name"] for r in rows if not r["ok"]]
    result = f"RESULT: all {len(rows)} checks pass" if not wrong else "RESULT: FAILED: " + ", ".join(wrong)
digest = f"{runtime.name} sha256 {hashlib.sha256(runtime.read_bytes()).hexdigest()[:16]}"
table = [f"## {a.phase}", "", digest, "", "| check | ok | exit code | seconds | note |", "|---|---|---|---|---|"]
table += [f"| {r['name']} | {r['ok']} | {r['code']} | {r['seconds']} | {r['note']} |" for r in rows]
(out / "summary.md").write_text("\n".join([*table, "", result, ""]))
print(digest, result, sep="\n")
