"""The new tests of several open changes: each has to fail on main and to pass with the changes, also precompiled (RunCrossGen2=1) and with the
interpreter. Then the scripts of the two tests that call crossgen2 have to stop when it fails, and the timing-dependent tests are repeated"""
import argparse, collections, hashlib, os, pathlib, platform, re, shutil, subprocess, sys, tempfile, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--release", action="store_true", help="a Release build, it has no interpreter")
p.add_argument("--repeat", type=int, default=20)
p.add_argument("--only", help="only this new test")
a = p.parse_args()
AFTER = a.phase == "after"
root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", flush=True)
for f in ("coreclr.dll", "clrjit.dll", "clrinterpreter.dll"):
    if (root / f).exists():
        print(f"{a.phase}: {f} sha256 {hashlib.sha256((root / f).read_bytes()).hexdigest()}", flush=True)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_")) and k.upper() != "RUNCROSSGEN2"}
base.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
find = lambda name: next(f for f in sorted(tests.rglob(name)) if root not in f.parents and "obj" not in f.parts)
NEW = ("McjInstructionSets", "McjLoadContexts", "ReadTextProfile", "CollectibleAssemblies", "rejitcollectible")
if a.only:
    NEW = (a.only,)
NO_INTERPRETER = ("McjInstructionSets", "ReadTextProfile")
PRECOMPILED = {"RunCrossGen2": "1"}
INTERPRETER = [] if a.release else [("InterpMode=1", {"DOTNET_InterpMode": "1"}), ("InterpMode=3", {"DOTNET_InterpMode": "3"}), ("InterpMode=3 RunCrossGen2=1", {"DOTNET_InterpMode": "3", **PRECOMPILED})]
MODES = [("default", {}), ("RunCrossGen2=1", PRECOMPILED), *INTERPRETER, ("TieredCompilation=0", {"DOTNET_TieredCompilation": "0"})]
OFFICIAL = {"DOTNET_TieredCompilation": "1", "DOTNET_TC_QuickJitForLoops": "1", "DOTNET_ReadyToRun": "0", "DOTNET_JitCheckSynthesizedCounts": "1"}
PROFILE = [("syntheticpgo", {**OFFICIAL, "DOTNET_JitSynthesizeCounts": "1"}), ("syntheticpgo_blend", {**OFFICIAL, "DOTNET_TieredPGO": "1", "DOTNET_JitSynthesizeCounts": "3"}),
           ("jitstress1", {"DOTNET_JitStress": "1", "DOTNET_TieredCompilation": "1"}), ("jitstress2", {"DOTNET_JitStress": "2", "DOTNET_TieredCompilation": "1"})]
lines, wrong = [], []


def say(text):
    print(text, flush=True)
    lines.append(text)


def start(title, folder, script, env, show=True):
    log, began = out / f"{re.sub('[^A-Za-z0-9]+', '-', title)}.log", time.time()
    with open(log, "wb") as f:
        q = subprocess.Popen(["cmd", "/d", "/c", str(folder / script)], cwd=folder, env={**base, **env}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)
        try:
            code = q.wait(600)
        except subprocess.TimeoutExpired:
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True)
            q.wait()
            code = "timeout"
    text = log.read_text(errors="replace")
    skipped = code == 0 and re.search("(?i)skipping execution", text)
    state = "skipped" if skipped else "pass" if code == 0 and "END EXECUTION - PASSED" in text else f"FAIL {code}"
    if show:
        print(f"=== {title}: {state}, {time.time() - began:.0f} s", text[-3500:], "=== END", sep="\n", flush=True)
    return state, text


def one(title, name, env, show=True):
    # A copy, because a script leaves compiled files that the next run would use
    file, work = find(name + ".cmd"), pathlib.Path(tempfile.mkdtemp())
    shutil.copytree(file.parent, work / name)
    state = start(title, work / name, file.name, env, show)[0]
    shutil.rmtree(work, ignore_errors=True)
    return state


for name in (*NEW, "BasicTestWithMcj"):
    states = {}
    for mode, env in MODES + (PROFILE if name == "ReadTextProfile" and not a.release else []):
        states[mode] = one(f"{name} {mode}", name, env)
        must_skip = name in NO_INTERPRETER and "InterpMode" in mode
        if must_skip:
            good = states[mode] == "skipped"
        elif AFTER or name == "BasicTestWithMcj":
            good = states[mode] == "pass"
        else:
            good = states[mode].startswith("FAIL") or mode not in ("default", "RunCrossGen2=1")
        if not good:
            wrong.append(f"{name} {mode}: {states[mode]}")
    say(f"- {a.phase}, {name}: {states}")

if AFTER:
    # crossgen2 fails, but the folder has the library of an earlier run
    other = pathlib.Path(r"C:\broken-root")
    shutil.copytree(root, other)
    (other / "crossgen2/crossgen2.exe").unlink()
    shutil.copy2(r"C:\Windows\System32\where.exe", other / "crossgen2/crossgen2.exe")
    print("the broken crossgen2 ends with", subprocess.run([str(other / "crossgen2/crossgen2.exe"), "--out", "x.dll", "y.dll"], capture_output=True).returncode)
    for name in () if a.only else ("McjInstructionSets", "BasicTestWithMcj"):
        file, work = find(name + ".cmd"), pathlib.Path(tempfile.mkdtemp()) / name
        shutil.copytree(file.parent, work)
        first = start(f"{name} once with a good crossgen2", work, file.name, {}, False)[0]
        state, text = start(f"{name} with a failing crossgen2", work, file.name, {"CORE_ROOT": str(other)})
        ran = "BEGIN EXECUTION" in text
        script = (work / file.name).read_text(errors="replace")
        count = script.count("|| exit /b 1")
        (work / "old.cmd").write_text(script.replace("|| exit /b 1", ""), encoding="utf-8", newline="\r\n")
        old = start(f"{name} with a failing crossgen2 and without the new exit", work, "old.cmd", {"CORE_ROOT": str(other)})[0]
        say(f"- crossgen2 fails, {name}: first {first}; now {state}, the test was {'started' if ran else 'not started'}; the same script without \"|| exit /b 1\" ({count}): {old}")
        if first != "pass" or not state.startswith("FAIL") or ran or count < 1:
            wrong.append(f"{name} with a failing crossgen2")
    for name in NEW if a.only else ("McjInstructionSets", "McjLoadContexts", "BasicTestWithMcj"):
        with ThreadPoolExecutor(4) as pool:
            got = collections.Counter(pool.map(lambda i: one(f"{name} repeat {i}", name, {}, False), range(a.repeat)))
        say(f"- {name}, {a.repeat} times, 4 at a time: {dict(got)}")
        if set(got) != {"pass"}:
            wrong.append(f"{name} repeated")
result = f"RESULT: {('all right' if AFTER else 'the new tests fail on main') if not wrong else f'NOT as expected: {wrong}'}"
(out / "summary.md").write_text("\n".join([*lines, result]) + "\n", encoding="utf-8")
print(*lines, result, sep="\n")
sys.exit(bool(wrong))
