"""Checks a build of the interpreter that can get its bytecode from the JIT. A Release build is only checked for its files. With a Checked build
and tests, every test runs as compiled code, as interpreted code, and as interpreted code with the bytecode of the JIT.
Only the tests that fail with the bytecode of the JIT and not with the other one count as failures."""
import argparse, os, pathlib, platform, re, shutil, subprocess, sys, tempfile, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--timeout", type=int, default=300)
a = p.parse_args()
WINDOWS = os.name == "nt"
arch = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
products = pathlib.Path(a.repo) / f"artifacts/bin/coreclr/{'windows' if WINDOWS else 'linux'}.{arch}"
products = next(d for d in (products.with_name(products.name + "." + c) for c in ("Checked", "Release")) if d.exists())
out = pathlib.Path(a.out) / a.phase
out.mkdir(parents=True)
library = lambda n: f"{n}.dll" if WINDOWS else f"lib{n}.so"
OPTIMIZER = library(f"clrjit_universal_interp_{arch}")
lines, failures, count = [], [], 0


def finish():
    result = f"RESULT: all {count} checks pass" if not failures else f"RESULT: {len(failures)} of {count} checks fail: " + ", ".join(failures[:20])
    (out / "summary.md").write_text("\n".join([products.name, "", *lines, "", result]) + "\n", encoding="utf-8")
    print(result)
    sys.exit(bool(failures))


for name in ("coreclr", "clrjit", "clrinterpreter", OPTIMIZER):
    name = name if name == OPTIMIZER else library(name)
    count += 1
    found = (products / name).exists()
    print("ok  " if found else "FAIL", name, flush=True)
    lines.append(f"- {name}: {'built' if found else 'MISSING'}")
    if not found:
        failures.append(name)
core_root, tests = pathlib.Path(a.core_root), pathlib.Path(a.tests)
if failures or not core_root.exists():
    finish()

shutil.copy2(products / OPTIMIZER, core_root / OPTIMIZER)
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), CORE_LIBRARIES=str(core_root), DOTNET_DbgEnableMiniDump="0")
INTERPRET = {"DOTNET_InterpMode": "1", "DOTNET_Interpreter": "*"}
OLD = {**INTERPRET, "DOTNET_InterpTieredCompilation": "0"}
# The optimizer compiles every method, before its first call or in the background after it
NEW = {**INTERPRET, "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1"}
MODES = {"jit": {}, "old": OLD, "new": NEW, "new-background": {**NEW, "DOTNET_InterpTieredCompilation": "1"}}
work = out / "work"
work.mkdir()


def run(name, dll, mode, extra={}):
    log = out / f"{name}.{mode}.log"
    directory = tempfile.mkdtemp(dir=work)
    start = time.time()
    with open(log, "wb") as f:
        process = subprocess.Popen([str(corerun), str(dll)], cwd=directory, env={**base, **MODES[mode], **extra}, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
        try:
            code = process.wait(a.timeout)
        except subprocess.TimeoutExpired:
            if WINDOWS:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
            else:
                os.killpg(process.pid, 9)
            process.wait()
            code = "timeout"
    text = log.read_text(errors="replace")
    first = next((l.strip() for l in text.splitlines() if re.search(r"Assert failure|ASSERT FAILED|Assertion failed|interpjit: (error|cannot)", l)), "")
    if code == 100 and not extra:
        log.unlink()
    elif len(text) > 200000:
        log.write_text(text[:100000] + "\n...\n" + text[-100000:], encoding="utf-8")
    shown = f"0x{code & 0xFFFFFFFF:08X}" if WINDOWS and isinstance(code, int) and code != 100 else str(code)
    return code == 100, shown, first[:200], round(time.time() - start, 1), text


# Every test that has a script. Interpreter.dll is the program that InterpreterTester starts
programs = {}
for script in tests.rglob("*.cmd" if WINDOWS else "*.sh"):
    dll = script.with_suffix(".dll")
    if dll.exists() and core_root not in script.parents:
        programs[str(dll.relative_to(tests).with_suffix("")).replace("\\", ".").replace("/", ".")] = dll
for dll in tests.rglob("Interpreter.dll"):
    if dll.parent.name == "InterpreterTester":
        programs["Interpreter"] = dll
if not programs:
    failures.append("no tests")
    finish()

few = len(programs) <= 20
if few:
    # Is the bytecode really made by the JIT?
    ok, shown, first, _, text = run("trace", next(iter(programs.values())) if "Interpreter" not in programs else programs["Interpreter"], "new", {"DOTNET_InterpJitTrace": "1"})
    methods = len(re.findall(r"^interpjit: compiled ", text, re.M))
    count += 1
    if not methods:
        failures.append("the JIT made no bytecode")
    lines += [f"- methods with bytecode from the JIT: {methods}", ""]


def one(item):
    name, dll = item
    found = {}
    for mode in ("new", "new-background", "old", "jit"):
        if few or mode.startswith("new") or not (found["new"][0] and found["new-background"][0]):
            found[mode] = run(name, dll, mode)[:4]
    return name, found


lines += ["| test | " + " | ".join(MODES) + " |", "|---" * (len(MODES) + 1) + "|"]
both = 0
with ThreadPoolExecutor(3) as pool:
    for name, found in pool.map(one, sorted(programs.items())):
        reference = found.get("old", (True,))[0]
        for mode in ("new", "new-background"):
            if mode in found:
                count += 1
                if not found[mode][0]:
                    print("FAIL" if reference else "    fails with both", name, mode, *found[mode][1:4], flush=True)
                    both += not reference
                    if reference:
                        failures.append(f"{name}/{mode}")
        if few or "old" in found:
            lines.append(f"| {name} | " + " | ".join(" ".join(str(x) for x in found[m][1:4]) if m in found else "" for m in MODES) + " |")
lines += ["", f"{len(programs)} tests, {both} runs fail in the same test without the bytecode of the JIT too and are not counted as failures"]
finish()
