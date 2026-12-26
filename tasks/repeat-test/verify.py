"""Runs one test many times with methods compiled ahead in the background. Two series, the second one returns the compiler's memory to the system at once"""
import argparse, collections, os, pathlib, re, shutil, subprocess, sys, tempfile, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests", "name"):
    p.add_argument(f"--{name}")
p.add_argument("--count", type=int, default=1000)
p.add_argument("--page-heap", action="store_true", help="every read of freed memory ends the program, only for a machine that is thrown away")
a = p.parse_args()
if a.page_heap:
    import winreg
    with winreg.CreateKeyEx(winreg.HKEY_LOCAL_MACHINE, r"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\corerun.exe", 0, winreg.KEY_WRITE | winreg.KEY_WOW64_64KEY) as key:
        winreg.SetValueEx(key, "GlobalFlag", 0, winreg.REG_DWORD, 0x02000000)
        winreg.SetValueEx(key, "PageHeapFlags", 0, winreg.REG_DWORD, 3)
core_root, out = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.out).resolve() / a.phase
(out / "work").mkdir(parents=True)
program = next(f for f in pathlib.Path(a.tests).resolve().rglob(f"{a.name}.dll") if "Core_Root" not in f.parts)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), CORE_LIBRARIES=str(core_root), DOTNET_DbgEnableMiniDump="0", DOTNET_InterpMode="1", DOTNET_Interpreter="*",
            DOTNET_InterpTieredCompilation="1", DOTNET_InterpTieringThreshold="1", DOTNET_InterpLookahead="2")
SERIES = {"interpreted, without compile-ahead": {"DOTNET_InterpLookahead": "0"}, "compile-ahead": {}, "compile-ahead, memory returned at once": {"DOTNET_JitHostMaxSlabCache": "0"}}
summary, bad, total = [], 0, 0


def once(item):
    number, extra = item
    directory = tempfile.mkdtemp(dir=out / "work")
    try:
        r = subprocess.run([str(core_root / "corerun.exe"), str(program)], cwd=directory, env={**base, **extra}, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=300)
        code, text = r.returncode & 0xFFFFFFFF, r.stdout
    except subprocess.TimeoutExpired:
        code, text = "timeout", ""
    shutil.rmtree(directory, ignore_errors=True)
    if code != 100:
        print("FAIL", number, code if isinstance(code, str) else hex(code), text[-1500:], flush=True)
        (out / f"failure-{number}-{len(extra)}.log").write_text(text, encoding="utf-8")
    return code


for name, extra in SERIES.items():
    begin = time.time()
    with ThreadPoolExecutor(os.cpu_count()) as pool:
        codes = collections.Counter(c if isinstance(c, str) else c if c == 100 else hex(c) for c in pool.map(once, ((i, extra) for i in range(a.count))))
    failed = sum(n for c, n in codes.items() if c != 100)
    bad += failed
    total += a.count
    summary.append(f"- {name}: {a.count} runs, {failed} failed, exit codes {dict(codes)}, {time.time() - begin:.0f} seconds")
    print(summary[-1], flush=True)
(out / "summary.md").write_text("\n".join(summary) + "\n", encoding="utf-8")
print(f"RESULT: measured, {bad} of {total} runs failed")
