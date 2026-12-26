"""Without the fix Runtime_137662 and FilterGC must fail in the interpreter and pass with the JIT. With the fix everything passes, also with GC stress
and heap checks, and the comparison of the cDAC with the runtime differs only with the old cDAC code."""
import argparse, os, pathlib, re, shutil, subprocess, sys, tempfile

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--stress", choices=("all", "no", "only"), default="all", help="GC stress is slow, so another machine can run it")
a = p.parse_args()
WINDOWS = os.name == "nt"
repo, core_root, tests = (pathlib.Path(x).resolve() for x in (a.repo, a.core_root, a.tests))
out = pathlib.Path(a.out).resolve() / a.phase
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
(out / "work").mkdir(parents=True)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), CORE_LIBRARIES=str(core_root), DOTNET_DbgEnableMiniDump="0")
CDAC = "src/native/managed/cdac/Microsoft.Diagnostics.DataContractReader.Contracts/Contracts/StackWalk/StackWalk_1.cs"
together = any("CollectInFilter.dll" == f.name for f in tests.rglob("CollectInFilter.dll"))  # with 139877
MERGED = "Regression_ro_2.dll"
TEST = (MERGED, ["Runtime_137662"])
rows = []


def add(name, ok, result, detail=""):
    rows.append((name, "information" if ok is None else ok, result, detail))
    print("info" if ok is None else "ok  " if ok else "FAIL", name, result, detail, flush=True)


def test(dll, arguments, timeout=900, **settings):
    program = next(f for f in tests.rglob(dll) if "Core_Root" not in f.parts)
    name = " ".join([program.stem, *arguments, *(f"{k}={v}" for k, v in settings.items())])
    log = out / (re.sub("[^a-zA-Z0-9]+", "-", name) + ".log")
    if dll == "FilterAttacks.dll":  # one of its tests allocates until it runs out of memory, without a limit that takes down the machine
        settings = {"GCHeapHardLimit": "0x20000000", **settings}
    with open(log, "wb") as f:
        try:
            code = subprocess.run([str(corerun), str(program), *arguments], cwd=tempfile.mkdtemp(dir=out / "work"), env={**base, **{"DOTNET_" + k: v for k, v in settings.items()}}, stdout=f, stderr=subprocess.STDOUT, timeout=timeout).returncode
        except subprocess.TimeoutExpired:
            code = "timeout"
    text = log.read_text(errors="replace")
    wrong = "; ".join(sorted({l.strip() for l in text.splitlines() if l.startswith("WRONG")}))
    first = next((l.strip()[:160] for l in text.splitlines() if re.search(r"Assert failure|Assertion failed|CONTRACT VIOLATION|Fatal error", l)), "")
    shown = f"0x{code & 0xFFFFFFFF:08X}" if WINDOWS and isinstance(code, int) and code != 100 else str(code)
    good = code == 100 and not first
    if dll == MERGED:  # returns 100 also if a test failed, so read which tests ran
        states = re.findall(r"^\d\d:\d\d:\d\d\.\d+ (Passed|Failed) test: .*Runtime_137662", text, re.M)
        good = good and states == ["Passed"]
        wrong = str(states)
    return name, good, code, shown, (first + " " + wrong).strip()[:400]


def passes(*x, **y):
    if a.phase == "after" and a.stress != "all" and ("GCStress" in y) != (a.stress == "only"):
        return
    name, good, code, shown, detail = test(*x, **y)
    add(name, good, shown, detail)


def fails(*x, **y):
    name, good, code, shown, detail = test(*x, **y)
    add(name + " (must fail)", not good and code != "timeout", shown, detail)


def cdac(kind):
    """Builds the cDAC and runs its official stress test with an interpreted debuggee; returns (comparisons, differences)"""
    arguments = ["-s", "tools.cdac", "-rc", "Checked", "-lc", "Release", "/p:ToolsConfiguration=Release"]
    code = subprocess.run(["cmd", "/d", "/c", "build.cmd", *arguments] if WINDOWS else ["./build.sh", *arguments], cwd=repo).returncode
    library = "mscordaccore_universal.dll" if WINDOWS else "libmscordaccore_universal.so"
    built = [f for f in (repo / "artifacts/bin").rglob(library) if "Core_Root" not in f.parts and "native" not in f.parts]
    if code or not built:
        return None
    shutil.copyfile(max(built, key=lambda f: f.stat().st_mtime), core_root / library)
    for old in tests.rglob("cdacstresslogs"):
        shutil.rmtree(old, ignore_errors=True)
    subprocess.run(["pwsh", "-NoProfile", "-File", "src/native/managed/cdac/tests/StressTests/RunStressTests.ps1", "-SkipBuild", "-SkipBaseline", "-Debuggee", "ExceptionHandling"], cwd=repo, env={**os.environ, "DOTNET_InterpMode": "1"})
    log = next(iter(tests.rglob("cdacstresslogs/ExceptionHandling*.log")), None)
    if log is None:
        return None
    shutil.copyfile(log, out / f"cdac-{kind}.log")
    stats = re.findall(r"\[GC_STATS\] verifications=(\d+) pass=(\d+) fail=(\d+)", log.read_text(errors="replace"))
    return (int(stats[-1][0]), int(stats[-1][2])) if stats else None


check = fails if a.phase == "before" else passes
extra = ["all"] if together else []
passes(*TEST)
passes("FilterGC.dll", ["3", *extra], InterpMode="0")
passes("FilterAttacks.dll", ["all", "3"], InterpMode="0")
passes("FilterThis.dll", ["3"], InterpMode="0")
for mode in "13":
    check(*TEST, InterpMode=mode)
    check("FilterGC.dll", ["3", *extra], InterpMode=mode)
    check("FilterAttacks.dll", ["all", "3"], InterpMode=mode)
    check("FilterThis.dll", ["3"], InterpMode=mode)
if a.phase == "after":
    for mode in "13":
        passes("FilterGC.dll", ["10", *extra], InterpMode=mode, HeapVerify="1", timeout=1800)
        passes("FilterGC.dll", ["100", *extra], InterpMode=mode, GCgen0size="40000", timeout=1800)
        passes(*TEST, InterpMode=mode, GCStress="0x3", timeout=3600)
        passes("Interpreter.dll", [], InterpMode=mode)
        passes("FilterAttacks.dll", ["all", "3"], InterpMode=mode, HeapVerify="1", timeout=1800)
        passes("FilterThis.dll", ["3"], InterpMode=mode, HeapVerify="1", timeout=1800)
        if a.stress == "only":
            continue
        # A stack overflow in a filter must end the process with the message and not hang
        name, good, code, shown, detail = test("FilterAttacks.dll", ["overflow"], InterpMode=mode)
        text = (out / (re.sub("[^a-zA-Z0-9]+", "-", name) + ".log")).read_text(errors="replace")
        add(name, code not in (1, 100, "timeout") and "Stack overflow" in text, shown, detail)
        passes("FilterGCRuntimeAsync.dll", ["10", *extra], InterpMode=mode)
    passes("FilterGC.dll", ["1", *extra], InterpMode="1", GCStress="0x3", timeout=3600)
    passes("FilterGC.dll", ["1", *extra], InterpMode="3", GCStress="0x3", timeout=3600)
    for group in ("generic", "structs", "handlers"):
        passes("FilterAttacks.dll", [group, "1"], InterpMode="1", GCStress="0x3", timeout=2400)
    passes("FilterThis.dll", ["1"], InterpMode="1", GCStress="0x3", timeout=2400)
    if not together and a.stress != "only":
        new = (repo / CDAC).read_bytes()
        subprocess.run(["git", "show", f"HEAD~1:{CDAC}"], cwd=repo, stdout=open(out / "old.cs", "wb"), check=True)
        shutil.copyfile(out / "old.cs", repo / CDAC)
        old_result = cdac("old")
        (repo / CDAC).write_bytes(new)
        new_result = cdac("new")
        add("cDAC compared with the runtime, interpreted: (comparisons, differences) with the old and the new cDAC code",
            old_result is not None and new_result is not None and new_result[0] > 0 and new_result[1] == 0 and old_result[1] > 0, f"{old_result} {new_result}")
wrong = [r[0] for r in rows if r[1] is False]
result = "RESULT: NOT as expected: " + "; ".join(wrong) if wrong else "RESULT: the bug is reproduced" if a.phase == "before" else "RESULT: all checks pass"
table = "\n".join("| " + " | ".join(str(c) for c in r) + " |" for r in rows)
(out / "summary.md").write_text(f"| check | as expected | result | detail |\n|---|---|---|---|\n{table}\n\n{result}\n", encoding="utf-8")
print(result)
sys.exit(bool(wrong))
