"""Checks that OSR methods are compiled in the background, on Windows and Linux. The phase after also builds the runtime once
more with failure.diff, which makes the compilation of OSR methods fail, and compares with the phase before"""
import argparse, hashlib, json, os, pathlib, platform, re, shutil, signal, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
here, out, repo = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.out).resolve(), pathlib.Path(a.repo).resolve()
WINDOWS = os.name == "nt"
ARCH = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
layout, core_root = pathlib.Path(a.tests).resolve(), pathlib.Path(a.core_root).resolve()
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
sys.path.insert(0, str(here.parent))
from evidence import Evidence
(out / a.phase).mkdir(parents=True, exist_ok=True)
evidence = Evidence(out / a.phase, [core_root, core_root / "PDB"])
names = [n if WINDOWS else "lib" + n.replace(".dll", ".so") for n in ("coreclr.dll", "clrjit.dll", "clrinterpreter.dll")]
print("runtime", hashlib.sha256((core_root / names[0]).read_bytes()).hexdigest()[:16], flush=True)
NEW = "backgroundcompilation"

def built(name):
    found = [f for f in layout.rglob(name) if not {"Core_Root", "obj"} & set(f.parts)]
    return min(found, key=lambda f: len(str(f)), default=None) or sys.exit(f"Missing: {name}")


def project_environment(project):
    return dict(re.findall(r'<CLRTestEnvironmentVariable Include="([^"]+)" Value="([^"]+)"', project.read_text()))


folders = ("JIT/opt/OSR", "baseservices/TieredCompilation")
# Only the tests that need their own process can run on their own
projects = [f for d in folders for f in sorted((repo / "src/tests" / d).glob("*.csproj")) if "<RequiresProcessIsolation>true" in f.read_text()]
# All DOTNET_ numbers are hexadecimal
background = dict(DOTNET_OSR_BackgroundCompilation="1")
eager = dict(DOTNET_TC_OnStackReplacement_InitialCounter="1", DOTNET_OSR_HitLimit="1", DOTNET_OSR_CounterBump="1")
modes = {
    "default": {},
    "background": background,
    "eager": {**background, **eager},
    "eager-no-delay": {**background, **eager, "DOTNET_TC_CallCountingDelayMs": "0"},
    "random-osr": {**background, "DOTNET_TC_OnStackReplacement_InitialCounter": "1", "DOTNET_OSR_HitLimit": "2", "DOTNET_JitRandomOnStackReplacement": "15"},
    "partial": {**background, "DOTNET_TC_PartialCompilation": "1"},
    "jitstress2": {**background, "DOTNET_JitStress": "2"},
}
# Only for the new test
slow = {"jitstress1": {**background, "DOTNET_JitStress": "1"}, "gcstress3": {**background, "DOTNET_GCStress": "3"}, "gcstressC": {**background, "DOTNET_GCStress": "C"}}

def plan(phase):
    jobs = []  # name, command, environment, working directory
    if phase == "failure":
        test = built("osrjitfailure.dll")
        project = project_environment(repo / "src/tests/JIT/opt/OSR/osrjitfailure.csproj")
        for failure in "012":
            for bg in "10":
                for mode, env in (("normal", {}), ("eager", eager)):
                    # A loop that is compiled synchronously throws, and in this mode that includes loops of the test itself, also with background compilation
                    if failure != "0" and mode == "eager":
                        continue
                    settings = {**env, **project, "DOTNET_OSR_TestFailure": failure, "DOTNET_OSR_BackgroundCompilation": bg}
                    jobs.append((f"failure{failure}-background{bg}-{mode}", [corerun, test], settings, test.parent))
    else:
        for mode, env in {**modes, **slow}.items():
            for project in projects:
                if project.stem == "osrjitfailure" or mode in slow and project.stem != NEW:
                    continue
                # Tests with multi-core JIT write a profile next to the test, so they run only once
                if mode != "default" and "Mcj" in project.stem:
                    continue
                test = built(project.stem + ".dll")
                jobs.append((f"{project.stem}-{mode}", [corerun, test], {**env, **project_environment(project)}, test.parent))
    return jobs


base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0")


def check(job):
    name, command, env, cwd = job
    log = dest / f"{name}.log"
    start = time.time()
    with open(log, "wb") as f:
        process = subprocess.Popen([str(c) for c in command], env={**base, **env}, cwd=cwd, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
        try:
            code = process.wait(1200)
        except subprocess.TimeoutExpired:
            evidence.hang(process.pid, name, log)
            if WINDOWS:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
            else:
                os.killpg(process.pid, signal.SIGKILL)
            process.wait()
            code = "timeout"
    lines = [l.strip() for l in log.read_text(errors="replace").splitlines()]
    bad = [l for l in lines if "Assert failure" in l or "ASSERT FAILED" in l or "CONTRACT VIOLATION" in l.upper()]
    script = str(command[0]) in ("bash", "cmd")
    skipped = [l for l in lines if "SKIPPING EXECUTION" in l]
    passed = not bad and not skipped and (any("END EXECUTION - PASSED" in l for l in lines) if script else code == 100)
    note = (bad or skipped or [l for l in lines if "Exception" in l] or [""])[0][:200]
    print(f"{'pass' if passed else 'FAIL'} {name:50} {code} {time.time() - start:.0f} s {note if not passed else ''}", flush=True)
    if not passed:
        if code not in (100, 101, "timeout") and not script:
            evidence.crash(name, start, log)
        if not (a.phase == "before" and name.startswith(NEW)):
            print(f"=== OUTPUT {name}", *lines[-40:], "=== END", sep="\n", flush=True)
    return name, dict(passed=passed, code=code, seconds=round(time.time() - start), note=note)


def run_all(phase):
    global dest
    dest = out / a.phase / phase
    dest.mkdir()
    with ThreadPoolExecutor(4) as pool:
        results = dict(pool.map(check, plan(phase)))
    if phase != "failure":
        # The daily crossgen2 pipeline precompiles the tests. The script does that next to the test, so it runs alone.
        script = built(NEW + (".cmd" if WINDOWS else ".sh"))
        results.update([check((f"{NEW}-crossgen2", ["cmd", "/c", script] if WINDOWS else ["bash", script], {"RunCrossGen2": "1"}, script.parent))])
    (dest / "results.json").write_text(json.dumps(results, indent=1))
    failed = [n for n, r in results.items() if not r["passed"]]
    print(f"{phase}: {len(results)} checks, {len(failed)} failed: {', '.join(failed) or 'none'}", flush=True)
    return results, failed


def command(*c):
    print(">", *c, flush=True)
    if subprocess.run([str(x) for x in c], cwd=repo).returncode:
        print("RESULT: the build that makes the compilation fail did not work")
        sys.exit(1)


def copy_runtime():
    for name in names:
        (core_root / name).unlink(missing_ok=True)
        shutil.copy2(repo / f"artifacts/bin/coreclr/{'windows' if WINDOWS else 'linux'}.{ARCH}.Checked" / name, core_root / name)
    print("runtime", hashlib.sha256((core_root / names[0]).read_bytes()).hexdigest()[:16], flush=True)


results, failed = run_all(a.phase)
if a.phase == "before":
    passed = [n for n, r in results.items() if n.startswith(NEW) and r["passed"]]
    others = [n for n in failed if not n.startswith(NEW)]
    print("RESULT:", f"the new test passes without the change: {passed}" if passed else "OSR methods are compiled in the foreground, only the new test fails" if not others else f"the new test fails, and also {others}")
    sys.exit(0)
before = json.loads((out / "before/before/results.json").read_text())
worse = [n for n in failed if n.startswith(NEW) or n not in before or before[n]["passed"]]
both = [n for n in failed if n not in worse]
print(f"Fail only with the change: {worse or 'none'}. Fail in both builds: {both or 'none'}.", flush=True)
command("git", "apply", here / "failure.diff")
if WINDOWS:
    command("powershell", "-ExecutionPolicy", "ByPass", "-NoProfile", "-Command", f"& .\\eng\\common\\build.ps1 -msbuildMultiThreaded 0 -restore -build /p:Subset=clr.runtime /p:RuntimeConfiguration=Checked /p:LibrariesConfiguration=Release /p:TargetArchitecture={ARCH}; exit $LASTEXITCODE")
    command("cmd", "/d", "/c", "src\\tests\\build.cmd", ARCH, "checked", "dir", "JIT\\opt\\OSR")
else:
    command("./build.sh", "-s", "clr.runtime", "-rc", "Checked", "-lc", "Release")
    command("src/tests/build.sh", ARCH, "checked", "-dir:JIT/opt/OSR")
copy_runtime()
forced, wrong = run_all("failure")
good = not worse and not wrong and len(forced) == 8
print("RESULT:", f"all {len(results)} checks and {len(forced)} with a forced failure pass" + (f", except {both} as before the change" if both else "") if good else f"NOT as expected: only with the change {worse}, with a forced failure {wrong} of {len(forced)}")
sys.exit(not good)
