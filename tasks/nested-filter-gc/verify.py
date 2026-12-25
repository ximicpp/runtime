"""Runs the new test baseservices/exceptions/unittests/CollectInFilter in five modes. Without the fix it must fail in all of them.
With the fix also JIT/interpreter, and the official comparison of the cDAC with the runtime, with the old and the new code of the cDAC."""
import argparse, os, pathlib, platform, re, shutil, subprocess, sys, tempfile, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--no-cdac", action="store_true")
a = p.parse_args()
WINDOWS = os.name == "nt"
repo, core_root, tests, out = pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve(), pathlib.Path(a.out).resolve() / a.phase
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
(out / "work").mkdir(parents=True)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), CORE_LIBRARIES=str(core_root), DOTNET_DbgEnableMiniDump="0")
MODES = {"default": {}, "optimized": {"DOTNET_TieredCompilation": "0"}, "MinOpts": {"DOTNET_JITMinOpts": "1"},
         "InterpMode=1": {"DOTNET_InterpMode": "1"}, "InterpMode=3": {"DOTNET_InterpMode": "3"}}
CDAC = "src/native/managed/cdac/Microsoft.Diagnostics.DataContractReader.Contracts/Contracts/StackWalk/StackWalk_1.cs"
rows = []


def add(name, ok, result, first=""):
    rows.append((name, ok, result, first))
    print("ok  " if ok else "FAIL", name, result, first, flush=True)


def test(dll, mode):
    program = next(f for f in tests.rglob(dll) if "Core_Root" not in f.parts)
    log = out / f"{program.stem}-{re.sub('[^a-zA-Z0-9]+', '-', mode)}.log"
    with open(log, "wb") as f:
        try:
            code = subprocess.run([str(corerun), str(program)], cwd=tempfile.mkdtemp(dir=out / "work"), env={**base, **MODES[mode]}, stdout=f, stderr=subprocess.STDOUT, timeout=600).returncode
        except subprocess.TimeoutExpired:
            code = "timeout"
    first = next((l.strip()[:160] for l in log.read_text(errors="replace").splitlines() if re.search(r"Assert failure|Expression:|CONTRACT VIOLATION|Fatal error", l)), "")
    return code, first


def show(code):
    return f"0x{code & 0xFFFFFFFF:08X}" if WINDOWS and isinstance(code, int) and code != 100 else str(code)


def cdac(kind, expect_same):
    """Builds the cDAC and runs the official stress test of it. Returns nothing, adds a row"""
    name = f"cDAC compared with the runtime, {kind} cDAC code"
    arguments = ["-s", "tools.cdac", "-rc", "Checked", "-lc", "Release", "/p:ToolsConfiguration=Release"]
    command = ["cmd", "/d", "/c", "build.cmd", *arguments] if WINDOWS else ["./build.sh", *arguments]
    code = subprocess.run(command, cwd=repo).returncode
    library = "mscordaccore_universal.dll" if WINDOWS else "libmscordaccore_universal.so"
    built = [f for f in (repo / "artifacts/bin").rglob(library) if "Core_Root" not in f.parts and "native" not in f.parts]
    if code or not built:
        return add(name, False, f"build exit code {code}, {len(built)} files")
    newest = max(built, key=lambda f: f.stat().st_mtime)
    shutil.copyfile(newest, core_root / library)
    for old in tests.rglob("cdacstresslogs"):
        shutil.rmtree(old, ignore_errors=True)
    subprocess.run(["pwsh", "-NoProfile", "-File", "src/native/managed/cdac/tests/StressTests/RunStressTests.ps1", "-SkipBuild", "-SkipBaseline", "-Debuggee", "ExceptionHandling"], cwd=repo)
    log = next(iter(tests.rglob("cdacstresslogs/ExceptionHandling*.log")), None)
    if log is None:
        return add(name, False, "no log")
    text = log.read_text(errors="replace")
    shutil.copyfile(log, out / f"cdac-{kind}.log")
    stats = re.findall(r"\[GC_STATS\] verifications=(\d+) pass=(\d+) fail=(\d+) known_issue=(\d+)", text)
    if not stats:
        return add(name, False, "no statistics")
    total, good, bad, known = map(int, stats[-1])
    add(name, total > 0 and (bad == 0) == expect_same, f"{total} comparisons, {bad} differ, {known} known issues", newest.parent.name)


for mode in MODES:
    code, first = test("CollectInFilter.dll", mode)
    add(f"CollectInFilter {mode}", code not in (100, "timeout") if a.phase == "before" else code == 100 and not first, show(code), first)
if a.phase == "after":
    for mode in ("InterpMode=1", "InterpMode=3"):
        code, first = test("Interpreter.dll", mode)
        add(f"JIT/interpreter {mode}", code == 100 and not first, show(code), first)
    if not a.no_cdac:
        subprocess.run(["git", "show", f"HEAD~1:{CDAC}"], cwd=repo, stdout=open(out / "old.cs", "wb"), check=True)
        new = (repo / CDAC).read_bytes()
        (repo / CDAC).write_bytes((out / "old.cs").read_bytes())
        cdac("old", False)
        (repo / CDAC).write_bytes(new)
        cdac("new", True)
wrong = [r[0] for r in rows if not r[1]]
if wrong:
    result = "RESULT: NOT as expected: " + "; ".join(wrong)
elif a.phase == "before":
    result = f"RESULT: the crash is reproduced, all {len(rows)} checks as expected"
else:
    result = f"RESULT: all {len(rows)} checks pass"
table = "\n".join("| " + " | ".join(str(c) for c in r) + " |" for r in rows)
(out / "summary.md").write_text(f"| check | as expected | result | detail |\n|---|---|---|---|\n{table}\n\n{result}\n", encoding="utf-8")
print(result)
sys.exit(bool(wrong))
