"""Runs every JIT test with background threads that compile callees ahead of their first call, in three modes.
A test that fails there runs again without them. Only the tests that pass without them count as failures."""
import argparse, os, pathlib, re, shutil, subprocess, sys, tempfile, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--timeout", type=int, default=300)
p.add_argument("--only", help="regular expression")
a = p.parse_args()
WINDOWS = os.name == "nt"
out = pathlib.Path(a.out) / a.phase
work = out / "work"
work.mkdir(parents=True)
core_root, tests = pathlib.Path(a.core_root), pathlib.Path(a.tests)
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), CORE_LIBRARIES=str(core_root), DOTNET_DbgEnableMiniDump="0")
MODES = {
    "2 threads": {"DOTNET_LookaheadJit": "2", "DOTNET_LookaheadJitDepth": "99", "DOTNET_LookaheadJitLog": "1"},
    "4 threads, full opts": {"DOTNET_LookaheadJit": "4", "DOTNET_LookaheadJitDepth": "99", "DOTNET_TieredCompilation": "0"},
    "3 threads, stress": {"DOTNET_LookaheadJit": "3", "DOTNET_LookaheadJitDepth": "99", "DOTNET_HeapVerify": "1", "DOTNET_JitStress": "2"},
}


def run(name, dll, mode, settings):
    log = out / (re.sub(r"\W+", "-", f"{name}.{mode}") + ".log")
    directory = tempfile.mkdtemp(dir=work)
    start = time.time()
    with open(log, "wb") as f:
        process = subprocess.Popen([str(corerun), str(dll)], cwd=directory, env={**base, **settings}, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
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
    first = next((l.strip() for l in text.splitlines() if re.search(r"Assert failure|ASSERT FAILED|Assertion failed|Unhandled exception|Fatal error", l)), "")
    ahead = re.search(r"^lookahead: queued \d+ compiled (\d+)", text, re.M)
    if code == 100:
        log.unlink()
    elif len(text) > 200000:
        log.write_text(text[:100000] + "\n...\n" + text[-100000:], encoding="utf-8")
    shutil.rmtree(directory, ignore_errors=True)
    shown = f"0x{code & 0xFFFFFFFF:08X}" if WINDOWS and isinstance(code, int) and code != 100 else str(code)
    return code == 100, shown, first[:200], round(time.time() - start, 1), int(ahead[1]) if ahead else 0


programs = {}
for script in tests.rglob("*.cmd" if WINDOWS else "*.sh"):
    dll = script.with_suffix(".dll")
    name = str(dll.relative_to(tests).with_suffix("")).replace("\\", ".").replace("/", ".")
    if dll.exists() and core_root not in script.parents and (not a.only or re.search(a.only, name)):
        programs[name] = dll


def one(item):
    index, (name, dll) = item
    # All tests in the first mode, every second one in the next, every fourth one in the last
    found = {mode: run(name, dll, mode, settings) for i, (mode, settings) in enumerate(MODES.items()) if index % 2**i == 0}
    # The same settings without the background threads
    plain = {mode: run(name, dll, mode + " off", {**MODES[mode], "DOTNET_LookaheadJit": "0"}) for mode, r in found.items() if not r[0]}
    return name, found, plain


count, both, methods, failures = 0, 0, 0, []
lines = ["| test | mode | with | without |", "|---|---|---|---|"]
with ThreadPoolExecutor(4) as pool:
    for name, found, plain in pool.map(one, enumerate(sorted(programs.items()))):
        for mode, r in found.items():
            count += 1
            methods += r[4]
            if r[0]:
                continue
            same = not plain[mode][0]
            both += same
            if not same:
                failures.append(f"{name}/{mode}")
            print("    fails without it too" if same else "FAIL", name, mode, *r[1:4], "| without:", *plain[mode][1:4], flush=True)
            lines.append(f"| {name} | {mode} | {' '.join(map(str, r[1:4]))} | {' '.join(map(str, plain[mode][1:4]))} |")
if not programs:
    failures.append("no tests")
if not methods:
    failures.append("no method was compiled ahead")
lines += ["", f"{len(programs)} tests, {count} runs, {both} fail without the background threads too. Methods compiled ahead with 2 threads: {methods}"]
result = f"RESULT: all {count} checks pass" if not failures else f"RESULT: {len(failures)} of {count} checks fail: " + ", ".join(failures[:20])
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print(lines[-1])
print(result)
sys.exit(bool(failures))
