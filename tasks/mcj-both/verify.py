"""Checks multi-core JIT with assemblies loaded from memory (before) and with assemblies in several load contexts as well (after). All must pass. Needs only Python and the output of the runtime build.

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
p.add_argument("--timeout", type=int, default=900)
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
runtime = core_root / ("coreclr.dll" if WINDOWS else "libcoreclr.so" if sys.platform == "linux" else "libcoreclr.dylib")


def find(name):
    found = [f for f in tests.rglob(name) if "Core_Root" not in f.parts and "obj" not in f.parts]
    return min(found, key=lambda f: len(str(f)), default=None)


contexts = find("McjLoadContexts.dll")
load_context = find("McjLoadContext.dll")       # only with the fix of the deadlocks
in_memory = find("McjInMemoryAssembly.dll")     # only with the support for assemblies loaded from memory
basic = find("BasicTestWithMcj.cmd" if WINDOWS else "BasicTestWithMcj.sh")
stop = find("McjRecorderTimeoutBeforeStop.dll")
missing = [str(f) for f in (corerun, runtime) if not f.exists()] + [n for n, f in (("McjLoadContexts.dll", contexts), ("McjInMemoryAssembly.dll", in_memory), ("BasicTestWithMcj", basic), ("McjRecorderTimeoutBeforeStop.dll", stop)) if f is None]
if missing:
    sys.exit(f"Missing: {missing}")

out.mkdir(parents=True)
work = out / "work"
work.mkdir()
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0")

dotnet = sdk / ("dotnet.exe" if WINDOWS else "dotnet")
csc = sorted(glob.glob(str(sdk / "sdk/*/Roslyn/bincore/csc.dll")))[-1]
references = [f"-r:{f}" for f in sorted(core_root.glob("System*.dll")) if "Native" not in f.name]
here = pathlib.Path(__file__).resolve().parent
apps = work / "apps"
apps.mkdir()


def compile(name, kind, *needs, source=None):
    subprocess.run([str(dotnet), csc, "-nologo", "-nostdlib", "-optimize+", "-nowarn:CS1701,CS1702", f"-t:{kind}", *references, *[f"-r:{apps / n}.dll" for n in needs],
                    f"-out:{apps / name}.dll", str(source or here / f"{name}.cs")], check=True)


locks = (here / "Locks.cs").exists()
if locks:
    for name, kind, needs in (("LibA", "library", ()), ("LibReg", "library", ()), ("LibB", "library", ()), ("LibC", "library", ("LibB",)), ("Locks", "exe", ()), ("Refuse", "exe", ())):
        compile(name, kind, *needs)
late = (here / "Late.cs").exists()
if late:
    subprocess.run([sys.executable, str(here / "generate.py")], cwd=work, check=True)
    (apps / "dll").mkdir()
    for k in range(6):
        compile(f"dll/D{k}", "library", *([f"dll/D{k - 1}"] if k else []), source=work / f"D{k}.cs")
    compile("Late", "exe")

FAILS, PASSES, ANY = True, False, None
# name, command, environment, working directory, before the fix, number of runs, exit code
jobs = []
modes = {"default": {}, "tc0": dict(DOTNET_TieredCompilation="0"), "pgo0": dict(DOTNET_TieredPGO="0"), "wx0": dict(DOTNET_EnableWriteXorExecute="0"), "r2r0": dict(DOTNET_ReadyToRun="0"),
         "heapverify": dict(DOTNET_HeapVerify="1"), "jitstress1": dict(DOTNET_JitStress="1"), "jitstress2": dict(DOTNET_JitStress="2")}
for mode, env in modes.items():
    (work / mode).mkdir()
    if a.phase == "after":  # the runtime of the first phase does not have this change
        jobs.append((f"contexts-{mode}", [corerun, contexts], env, work / mode, FAILS, 3, 100))
    if load_context and "stress" not in mode:
        jobs.append((f"load-context-{mode}", [corerun, load_context], env, work / mode, ANY, 1, 100))
    if in_memory:
        jobs.append((f"in-memory-{mode}", [corerun, in_memory], env, work / mode, FAILS, 3, 100))
cpus = dict(DOTNET_MultiCoreJitMinNumCpus="1")
if locks:
    for how in ("path", "stream"):
        jobs.append((f"locks-mcj-{how}", [corerun, apps / "Locks.dll", "mcj", how, work / f"{how}.mcj"], cpus, work, ANY, 4, 0))
    for how in ("ioe", "fnf", "null"):
        jobs.append((f"refuse-{how}", [corerun, apps / "Refuse.dll", "mcj", how, work / f"{how}.mcj"], cpus, work, ANY, 3, 0))
if late:
    jobs.append(("late", [corerun, apps / "Late.dll", work / "late.mcj"], dict(cpus, DOTNET_MultiCoreJitProfileWriteDelay="64", DOTNET_TieredPGO="0"), work, ANY, 6, 0))
if basic and WINDOWS:
    jobs.append(("basic-mcj", ["cmd", "/c", str(basic)], {}, basic.parent, ANY, 1, 0))
elif basic:
    jobs.append(("basic-mcj", ["bash", str(basic)], {}, basic.parent, ANY, 1, 0))
if stop:
    jobs.append(("stop-after-timeout", [corerun, stop], dict(DOTNET_MultiCoreJitProfileWriteDelay="1"), work, PASSES, 1, 100))


def passed(command, code, text, expected):
    # The generated .cmd file of a test returns 0 also when it skips the test
    return code == expected and (command[0] not in ("cmd", "bash") or "END EXECUTION - PASSED" in text)


def check(job):
    name, command, env, cwd, must_fail, runs, expected = job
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
            if code != expected:
                break
    text = log.read_text(errors="replace")
    lines = text.splitlines()
    asserts = [l.strip() + " " + " ".join(x.strip() for x in lines[i + 1:i + 2]) for i, l in enumerate(lines) if "Assert failure" in l or "ASSERT FAILED" in l or "CONTRACT VIOLATION" in l.upper()]
    ok = passed(command, code, text, expected) and not asserts
    if name == "late":
        # The number of methods that the main thread compiled. The first run records the profile.
        counts = [sum(map(int, l.split("compiled ")[1].split(" methods")[0].split())) for l in lines if "main thread compiled" in l]
        ok = ok and len(counts) == runs and max(counts[1:]) < counts[0] * 0.8
    note = (asserts or [l for l in lines if "timeout" in l or "DEADLOCK" in l or "FAILED" in l or "exit code 1" in l and "exit code 100" not in l] or [""])[0][:200]
    if name == "late" and not note:
        note = f"methods compiled by the main thread: {counts}"
    print(f"{'ok  ' if ok else 'FAIL'} {name:20} {code} {note}", flush=True)
    return dict(name=name, ok=ok, must_fail=must_fail, code=code, seconds=round(time.time() - start, 1), note=note, asserts=bool(asserts))


with ThreadPoolExecutor(3) as pool:
    rows = list(pool.map(check, [j for j in jobs if j[0] != "late"]))
# This one needs a processor for the background thread
rows += [check(j) for j in jobs if j[0] == "late"]

wrong = [r["name"] for r in rows if not r["ok"]]
result = f"RESULT: all {len(rows)} checks pass" if not wrong else "RESULT: FAILED: " + ", ".join(wrong)
digest = f"{runtime.name} sha256 {hashlib.sha256(runtime.read_bytes()).hexdigest()[:16]}"
table = [f"## {a.phase}", "", digest, "", "| check | ok | exit code | seconds | note |", "|---|---|---|---|---|"]
table += [f"| {r['name']} | {r['ok']} | {r['code']} | {r['seconds']} | {r['note']} |" for r in rows]
(out / "summary.md").write_text("\n".join([*table, "", result, ""]))
print(digest, result, sep="\n")
