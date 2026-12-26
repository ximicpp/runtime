"""Runs the new tests in JIT/interpreter with their generated scripts.
OpenVirtualDelegateGC: a GC during the call, single-threaded. Without the fix it must always fail on Windows. On Linux x64 it passes, because
structs are copied to the native stack there. OpenVirtualDelegateRace: a race between the start of the call and a GC. Without the fix it must
fail in at least one of 10 runs. With the fix, all runs of both must pass."""
import argparse, os, pathlib, shutil, subprocess, sys, tempfile

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS = os.name == "nt"
core_root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0")


def run(name, count, message, **env):
    script = next(f for f in tests.rglob(name + (".cmd" if WINDOWS else ".sh")) if "Core_Root" not in f.parts)
    results = []
    for i in range(count):
        folder = pathlib.Path(tempfile.mkdtemp()) / name
        shutil.copytree(script.parent, folder)
        r = subprocess.run((["cmd", "/c"] if WINDOWS else ["bash"]) + [str(folder / script.name)], cwd=folder, env={**base, **env}, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=300)
        text = r.stdout.decode(errors="replace")
        (out / f"{name}-{'-'.join(env)}{i}.log").write_text(text, encoding="utf-8")
        # An old address can also crash the process, that is an OTHER FAILURE; the log tells
        results.append("pass" if r.returncode == 0 else "expected failure" if message in text else f"OTHER FAILURE, exit {r.returncode}")
        print(name, *env, i, results[-1], flush=True)
    return results


before = a.phase == "before"
# Checked runtimes can also use the interface dispatch of iOS
during = run("OpenVirtualDelegateGC", 5, "Assert.Same() Failure") + run("OpenVirtualDelegateGC", 5, "Assert.Same() Failure", DOTNET_UseCachedInterfaceDispatch="1")
race = run("OpenVirtualDelegateRace", 10 if before else 20, "Assert.Equal() Failure")
if before:
    ok = "expected failure" in race and ("pass" not in during and "expected failure" in during if WINDOWS else all(x == "pass" for x in during))
    print("RESULT: the bug is reproduced" if ok else "RESULT: NOT as expected")
else:
    ok = all(x == "pass" for x in during + race)
    print("RESULT: all checks pass" if ok else "RESULT: NOT as expected")
sys.exit(not ok)
