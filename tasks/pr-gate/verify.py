"""Runs the tests in some directories of src/tests and a set of crash programs with main and with the changes, and lists everything that is worse with the changes.

python verify.py --repo <runtime repo> --phase before|after --out <directory> [--set all|139796]
"before" keeps a copy of Core_Root, "after" compares with it. Needs only Python and the output of the runtime build.
"""
import argparse, json, os, pathlib, platform, shutil, signal, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
p.add_argument("--repo", required=True)
p.add_argument("--phase", required=True, choices=["before", "after"])
p.add_argument("--out", required=True)
p.add_argument("--set", default="all", choices=["all", "139796"])
p.add_argument("--core-root")
p.add_argument("--tests", help="directory that contains the built tests")
p.add_argument("--groups", default="rand,gc,nasty,depth,flt,race,load,osr,mcj,types,events")
p.add_argument("--crash-only", action="store_true", help="skip the tests of the repo")
p.add_argument("--tests-only", action="store_true", help="skip the crash programs")
p.add_argument("--modes", help="only these modes of the tests, for example crossgen2,interp1,interp3")
p.add_argument("--dirs", help="only these directories of the tests, for example JIT/opt/OSR,baseservices/TieredCompilation")
p.add_argument("--jobs", type=int, default=os.cpu_count() or 4)
a = p.parse_args()

WINDOWS = os.name == "nt"
arch = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
system = "windows" if WINDOWS else "linux" if sys.platform == "linux" else "osx"
layout = pathlib.Path(a.repo).resolve() / f"artifacts/tests/coreclr/{system}.{arch}.Checked"
core_root = pathlib.Path(a.core_root or layout / "Tests/Core_Root").resolve()
tests = pathlib.Path(a.tests or layout).resolve()
here = pathlib.Path(__file__).resolve().parent
out = pathlib.Path(a.out).resolve() / a.phase
kept = out.parent / "Core_Root_main"
if out.exists():
    sys.exit(f"{out} exists already. Move it away first, do not overwrite results.")
if not (core_root / ("corerun.exe" if WINDOWS else "corerun")).exists():
    sys.exit(f"No corerun in {core_root}")
out.mkdir(parents=True)
if a.phase == "before" and a.set == "all":
    shutil.copytree(core_root, kept, ignore=shutil.ignore_patterns("*.pdb", "*.dbg", "*.xml", "PDB"))

I = lambda n, **k: dict(DOTNET_InterpMode=str(n), **{"DOTNET_" + x: y for x, y in k.items()})
D = lambda **k: {"DOTNET_" + x: y for x, y in k.items()}
stress = {f"GCStress={x}": D(GCStress=x, TieredCompilation="0") for x in ("3", "4", "8", "C")}
SETS = {
    "139796": {"JIT/interpreter": {"default": {}, **stress}},
    "all": {
        "JIT/interpreter": {"default": {}, "GCStress=C": stress["GCStress=C"]},
        "JIT/PGO/TextProfile": {"default": {}, "tc0": D(TieredCompilation="0"), "pgo0": D(TieredPGO="0"), "r2r0": D(ReadyToRun="0")},
        "JIT/opt/OSR": {"default": {}, "background": D(OSR_BackgroundCompilation="1", TC_CallCountingDelayMs="0"),
                        "first hit": D(OSR_BackgroundCompilation="1", TC_OnStackReplacement_InitialCounter="1", OSR_HitLimit="1")},
        "baseservices/TieredCompilation": {"default": {}, "tc0": D(TieredCompilation="0"), "pgo0": D(TieredPGO="0"), "wx0": D(EnableWriteXorExecute="0"),
                                           "verify": D(HeapVerify="1", GCgen0size="0x40000"), "jitstress2": D(JitStress="2")},
        "baseservices/exceptions/unittests": {"default": {}, "tc0": D(TieredCompilation="0"), "interp1": I(1), "interp3": I(3), "minopts": D(JITMinOpts="1")},
    },
}
# These fail without the changes
NEW = {"CollectInFilter", "McjLoadContexts", "McjInMemoryAssembly", "McjCollectibleAssembly", "ReadTextProfile", "backgroundcompilation", "CollectibleAssemblies"}

# The daily official pipelines run the tests in these modes too: compiled by crossgen2 first, and interpreted
for modes in SETS["all"].values():
    modes["crossgen2"] = {"RunCrossGen2": "1"}
for directory in ("baseservices/TieredCompilation", "JIT/PGO/TextProfile"):
    SETS["all"][directory].update(interp1=I(1), interp3=I(3))

clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_")) or k.upper() == "DOTNET_ROOT"}
clean.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0")
jobs = []
for directory, modes in {}.items() if a.crash_only else SETS[a.set].items():
    if a.dirs and directory not in a.dirs.split(","):
        continue
    found = sorted(f for f in (tests / directory).rglob("*.cmd" if WINDOWS else "*.sh") if "obj" not in f.parts and f.stem != "RunBasicTestWithMcj")  # a part of BasicTestWithMcj, does nothing alone
    if not found:
        sys.exit(f"No tests in {tests / directory}")
    jobs += [(f"{directory}/{f.stem}", f, mode, env) for f in found for mode, env in modes.items() if not a.modes or mode in a.modes.split(",")]


def run(job):
    name, script, mode, env = job
    log = out / "tests" / f"{name.replace('/', '_')}.{mode.replace(' ', '-').replace('=', '')}.log"
    log.parent.mkdir(exist_ok=True)
    # Some tests write files next to themselves, so every mode gets its own copy
    copy = out / "work" / log.stem
    shutil.copytree(script.parent, copy)
    script = copy / script.name
    start = time.time()
    with open(log, "wb") as f:
        q = subprocess.Popen(["cmd", "/c", str(script)] if WINDOWS else ["bash", str(script)], cwd=script.parent, env={**clean, **env}, stdout=f,
                             stderr=subprocess.STDOUT, **({} if WINDOWS else dict(start_new_session=True)))
        try:
            q.wait(1500)
            state = None
        except subprocess.TimeoutExpired:
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True) if WINDOWS else os.killpg(q.pid, signal.SIGKILL)
            q.wait()
            state = "timeout"
    text = log.read_text(errors="replace")
    asserts = [" ".join(x.strip() for x in text.splitlines()[i:i + 2]) for i, l in enumerate(text.splitlines()) if "Assert failure" in l or "ASSERT FAILED" in l]
    if state is None:
        state = "assert " + asserts[0][:160] if asserts else "pass" if "END EXECUTION - PASSED" in text else "skipped" if "SKIP" in text.upper() else "fail"
    if state == "pass":
        log.unlink()
    shutil.rmtree(copy, ignore_errors=True)
    print(f"{state[:60]:8} {name} [{mode}] {time.time() - start:.0f} s", flush=True)
    return f"{name} [{mode}]", state


with ThreadPoolExecutor(a.jobs) as pool:
    results = dict(pool.map(run, jobs))
(out / "tests.json").write_text(json.dumps(results, indent=1))
summary = [f"## {a.phase}: {len(results)} tests on {system} {arch}", ""] + [f"- {k}: {v}" for k, v in results.items() if v != "pass"]
if a.phase == "before":
    bad = [k for k in results if results[k] == "pass" and (k.split("/")[-1].split(" [")[0] in NEW and "[default]" in k)]
    reproduced = [k for k in results if results[k] != "pass"]
    summary += ["", f"New tests that pass without the changes: {bad or 'none'}"]
    result = f"RESULT: main is recorded, {len(reproduced)} tests don't pass there"
else:
    before = out.parent / "before" / "tests.json"
    main = json.loads(before.read_text()) if before.exists() else {}  # without the first phase only the new tests are judged
    worse = [f"{k}: {v} (main: {main.get(k)})" for k, v in results.items() if v != "pass" and not v == main.get(k) == "skipped" and (main.get(k) == "pass" or k.split("/")[-1].split(" [")[0] in NEW)]  # the new tests have to pass, also where main fails
    fixed = [k for k, v in results.items() if v == "pass" and main.get(k) != "pass"]
    summary += ["", "Pass only with the changes:", *[f"- {k}" for k in fixed], "", "Worse with the changes:", *[f"- {x}" for x in worse or ["none"]]]
    crash = 0
    if a.set == "all" and not a.tests_only:
        with open(out / "crash.txt", "wb") as f:
            crash = subprocess.run([sys.executable, str(here / "crashset/crash/gate/gate.py"), str(core_root), str(kept), "quick", a.groups, str(a.jobs)], stdout=f, stderr=subprocess.STDOUT, env=clean).returncode
        text = (out / "crash.txt").read_text(errors="replace")
        for line in text.splitlines():  # keep the output of every case that is not the same on both builds
            f = line.split("|")[1].split() if line.count("|") > 1 else []
            source = here / "crashset/crash/gate/out" / "/".join(f[:3])
            if len(f) > 2 and source.is_dir() and not (out / "crash" / "/".join(f[:3])).exists():
                shutil.copytree(source, out / "crash" / "/".join(f[:3]), ignore=lambda d, names: [n for n in names if (pathlib.Path(d) / n).is_file() and (not n.endswith(".txt") or (pathlib.Path(d) / n).stat().st_size > 300000)])
        print(text)
        summary += ["", "```", text[-6000:], "```"]
        with open(out / "debugger.txt", "wb") as f:
            debugger = subprocess.run([sys.executable, str(here / "debugger.py"), str(core_root), str(kept), str(here / "crashset/crash/own/bin"), str(out / "debugger")], stdout=f, stderr=subprocess.STDOUT, env=clean).returncode
        text = (out / "debugger.txt").read_text(errors="replace")
        print(text)
        summary += ["", "```", text[-6000:], "```"]
    else:
        debugger = 0
    result = "RESULT: nothing is worse" if not worse and not crash and not debugger else f"RESULT: {len(worse)} tests are worse, exit code of the crash programs {crash}, of the debugger cases {debugger}"
(out / "summary.md").write_text("\n".join([*summary, "", result, ""]), encoding="utf8")
print(result)
