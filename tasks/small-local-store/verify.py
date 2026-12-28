"""--part new: one new official test, before (it has to fail) and after with several settings.
--part suite: the official tests of the JIT with the change. What fails runs again with the JIT from before, only what passes there counts"""
import argparse, collections, hashlib, json, os, pathlib, platform, re, shutil, signal, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--part", required=True)
p.add_argument("--test", default="Runtime_SmallLocalStore")
p.add_argument("--inputs", type=int, default=2, help="how often the test runs in one group")
p.add_argument("--methods", default="StoreParameter StoreCall FillBlock")
p.add_argument("--suite-modes", default="default")
a = p.parse_args()
WINDOWS, MAC, AFTER = os.name == "nt", sys.platform == "darwin", a.phase == "after"
root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence
evidence = Evidence(out, [root, root / "PDB"], reports=20)
JIT = "clrjit.dll" if WINDOWS else "libclrjit.dylib" if MAC else "libclrjit.so"
ENDING = ".cmd" if WINDOWS else ".sh"
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs,", JIT, hashlib.sha256((root / JIT).read_bytes()).hexdigest()[:16], subprocess.run(["git", "log", "-1", "--format=%H %s"], cwd=a.repo, capture_output=True, text=True).stdout, flush=True)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
# The tests that compare the JIT's code with FileCheck start a tool with the dotnet of the PATH
base["PATH"] = str(pathlib.Path(a.repo).resolve() / ".dotnet") + os.pathsep + base["PATH"]
base["DOTNET_ROOT"] = str(pathlib.Path(a.repo).resolve() / ".dotnet")


def run(command, cwd, name, settings={}, limit=3000, folder=None):
    log = out / (re.sub(r"[^\w.=]+", "-", name) + ".log")
    environment = {**base, **settings, **({"CORE_ROOT": str(folder), "CORE_LIBRARIES": str(folder)} if folder else {})}
    with open(log, "wb") as f:
        q = subprocess.Popen([str(c) for c in command], cwd=cwd, env=environment, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
        try:
            code = q.wait(limit)
        except subprocess.TimeoutExpired:
            code = "timeout"
            evidence.hang(q.pid, name, log)
            if WINDOWS:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True)
            else:
                try:
                    os.killpg(q.pid, signal.SIGKILL)
                except (PermissionError, ProcessLookupError):
                    pass
            q.wait()
    return code, log.read_text(errors="replace")


def finish(result):
    (out / "summary.md").write_text(result + "\n", encoding="utf-8")
    print(result)
    sys.exit("NOT" in result)


scripts = sorted(s for s in tests.rglob("*" + ENDING) if root not in s.parents and s.with_suffix(".dll").exists())
shell = ["cmd", "/d", "/c"] if WINDOWS else ["bash"]
if a.part == "new":
    TEST = a.test
    script = next(s for s in scripts if s.stem == "Regression_ro_2")
    direct = [root / ("corerun.exe" if WINDOWS else "corerun"), script.with_suffix(".dll"), TEST]
    CASES = {"default": {}, "TieredCompilation=0": {"DOTNET_TieredCompilation": "0"}, "JITMinOpts=1": {"DOTNET_JITMinOpts": "1"}, "JitStress=2": {"DOTNET_JitStress": "2"}, "precompiled": {"RunCrossGen2": "1"}}
    # The script of a precompiled run moves the IL of the test to IL-CG2 and leaves machine code in its place. Every phase starts with the IL
    kept = script.parent / "IL-CG2"
    if kept.exists():
        for f in kept.iterdir():
            shutil.copy2(f, script.parent / f.name)
        shutil.rmtree(kept)
        print("the IL of the test is back", flush=True)
    def machine_code():
        data = script.with_suffix(".dll").read_bytes()
        pe = int.from_bytes(data[60:64], "little")
        at = pe + 24 + (112 if data[pe + 24:pe + 26] == b"\x0b\x02" else 96) + 14 * 8
        return b"RTR\0" in data, hashlib.sha256(data).hexdigest()[:16]
    print("the test contains machine code:", machine_code(), flush=True)
    if machine_code()[0]:
        finish("RESULT: NOT as expected, the test is precompiled")
    for f in sorted((root / "crossgen2").glob("*clrjit*")):
        print("crossgen2", f.name, hashlib.sha256(f.read_bytes()).hexdigest()[:16], flush=True)
    states = {}
    for name, settings in CASES.items():
        code, text = run([*shell, script] if name == "precompiled" else direct, script.parent, name, settings)
        passed, failed = (len(re.findall(rf"{word} test: .*{TEST}", text)) for word in ("Passed", "Failed"))
        states[name] = "pass" if passed == a.inputs and not failed and (code == 0 or code == 100) else f"FAIL {code}, passed {passed}, failed {failed}" if name != "precompiled" else f"FAIL, passed {passed}, failed {failed}, exit code of all tests {code}"
        if name == "precompiled":
            print("after the precompiled run:", machine_code(), "Running CrossGen2" in text, flush=True)
        if name == "precompiled" and passed == a.inputs and not failed:
            states[name] = "pass"  # The other tests of the project don't count here
        lines = [l for l in text.splitlines() if TEST in l or "expected" in l.lower() or "actual" in l.lower()]
        print(f"=== {name}: {states[name]}", *lines[:20], sep="\n", flush=True)
    # What the JIT makes of the three methods, and every phase of it
    for f in kept.iterdir() if kept.exists() else ():
        shutil.copy2(f, script.parent / f.name)
    for kind in ("JitDisasm", "JitDump"):
        listing = out / f"{kind}.txt"
        run(direct, script.parent, kind, {"DOTNET_TieredCompilation": "0", f"DOTNET_{kind}": a.methods, "DOTNET_JitStdOutFile": str(listing)})
        text = listing.read_text(errors="replace") if listing.exists() else ""
        print(f"=== {kind}: {len(text)} characters", text[:9000] if kind == "JitDisasm" else "", sep="\n", flush=True)
    if AFTER:
        finish(f"RESULT: {'all pass' if set(states.values()) == {'pass'} else 'NOT as expected'}, {states}")
    finish(f"RESULT: {'the test fails' if states['TieredCompilation=0'] != 'pass' else 'NOT as expected'}, {states}")
old = root.parent / "Core_Root_before"
if not AFTER:
    shutil.copy2(root / JIT, tests / "jit-before")
    finish("RESULT: the JIT before the change is kept")
counts, bad = collections.Counter(), {}


SETTINGS = {"default": {}, "TieredCompilation=0": {"DOTNET_TieredCompilation": "0"}}


def suite(s, mode, folder=None):
    name = "-".join(s.relative_to(tests).with_suffix("").parts[-3:]) + f" {mode}" + (" before" if folder else "")
    began = time.time()
    code, text = run([*shell, s], s.parent, name, SETTINGS[mode], folder=folder)
    failed = {m for m in re.findall(r"Failed test: (.*)", text)}
    good = code == 0 and not failed
    print(name, "ok" if good else f"FAIL {code} {sorted(failed)[:6]}", len(re.findall(r"Passed test: ", text)), "tests", f"{time.time() - began:.0f} s", flush=True)
    return code, failed, len(re.findall(r"Passed test: ", text)), text, name


def one(job):
    code, failed, passed, text, name = suite(*job)
    counts["programs"] += 1
    counts["tests"] += passed
    if code != 0 or failed:
        bad[job] = (code, failed)
    else:
        (out / (re.sub(r"[^\w.=]+", "-", name) + ".log")).unlink()


print(len(scripts), "programs", flush=True)
for mode in a.suite_modes.split(","):  # a program writes files into its folder, so it never runs twice at the same time
    with ThreadPoolExecutor(3) as pool:
        list(pool.map(one, [(s, mode) for s in scripts]))
worse = {}
if bad:
    shutil.copytree(root, old)
    (old / JIT).unlink()
    shutil.copy2(tests / "jit-before", old / JIT)
    for (s, mode), (code, failed) in bad.items():
        code2, failed2, _, _, name = suite(s, mode, old)
        if failed - failed2 or code != 0 and code2 == 0:
            worse[name] = (code, sorted(failed - failed2)[:10], code2)
both = sorted({s.stem for s, _ in bad})
finish(f"RESULT: {'nothing is worse' if not worse and len(scripts) >= 20 else 'NOT as expected'}, {counts['programs']} runs of programs with {counts['tests']} passed tests, {len(bad)} fail with the change, only with it: {worse}, names: {both}")
