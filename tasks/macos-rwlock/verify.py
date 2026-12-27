"""76: DynHang.dll (JIT, default settings) has to hang without the fix in some runs and never with it. A normal run takes 5 to 8 s."""
import argparse, collections, os, pathlib, signal, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
core_root = pathlib.Path(a.core_root).resolve()
here = pathlib.Path(__file__).resolve().parent
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
env = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
env.update(CORE_ROOT=str(core_root), CORE_LIBRARIES=str(core_root), DOTNET_DbgEnableMiniDump="0", DOTNET_GCHeapHardLimit="0x80000000")
sys.path.insert(0, str(here.parent / "async-catch-result"))
from programs import build
build(here, a.repo, core_root, [("DynHang.dll", ["DynHang.cs"], ())])
subprocess.run(["sw_vers"])
subprocess.run(["uname", "-a"])
kinds, lines = collections.Counter(), []


def cpu(pid):
    """The CPU time of the process so far, in seconds. None if it has ended"""
    text = subprocess.run(["ps", "-o", "time=", "-p", str(pid)], capture_output=True, text=True).stdout.strip()
    return sum(float(x) * 60 ** i for i, x in enumerate(reversed(text.split(":")))) if text else None


for i in range(20):
    log = out / f"run-{i + 1:02}.log"
    began, note = time.time(), ""
    with open(log, "wb") as f:
        q = subprocess.Popen([str(core_root / "corerun"), str(here / "DynHang.dll"), "4"], env=env, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=True)
        # Unloading takes long on a slow machine: 60 s were too short on an Intel Mac. Only a process that no longer works hangs
        code = None
        while code is None:
            try:
                code = q.wait(60)
            except subprocess.TimeoutExpired:
                first = cpu(q.pid)
                time.sleep(10)
                second = cpu(q.pid)
                if q.poll() is not None or first is None or second is None:
                    continue
                if second - first > 0.5 and time.time() - began < 400:
                    continue
                code, note = "hang", f"{second - first:.2f} s of CPU time in the last 10 s"
                if kinds["hang"] < 3:  # where do the threads wait?
                    r = subprocess.run(["sample", str(q.pid), "2", "-mayDie"], capture_output=True, text=True, timeout=120)
                    (out / f"sample-of-run-{i + 1}.txt").write_text(r.stdout + r.stderr)
                    print("\n".join(x.strip() for x in r.stdout.splitlines() if "psynch" in x or "minipal_rwlock" in x)[:1500], flush=True)
                try:
                    os.killpg(q.pid, signal.SIGKILL)
                except (PermissionError, ProcessLookupError) as e:
                    note += f", it had ended when it was to be stopped: {e}"
                q.wait(60)
    kind = "ok" if code == 100 else "hang" if code == "hang" else f"exit {code}"
    kinds[kind] += 1
    lines.append(f"run {i + 1}: {kind}, {time.time() - began:.0f} s {note} {log.read_text(errors='replace').strip()[-150:]}")
    print(lines[-1], flush=True)
print(dict(kinds))
if a.phase == "after":
    good = set(kinds) == {"ok"}
    result = "RESULT: all checks pass" if good else "RESULT: NOT as expected"
else:
    good = kinds["hang"] > 0
    result = "RESULT: the bug is reproduced" if good else "RESULT: the bug doesn't show here"
(out / "summary.md").write_text("\n".join(lines) + f"\n\n{dict(kinds)}\n\n{result}\n")
print(result)
sys.exit(not good)
