"""76: DynHang.dll (JIT, default settings) has to hang without the fix in some runs and never with it. A normal run takes 5 to 8 s."""
import argparse, collections, os, pathlib, signal, subprocess, sys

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
for i in range(20):
    log = out / f"run-{i + 1:02}.log"
    with open(log, "wb") as f:
        q = subprocess.Popen([str(core_root / "corerun"), str(here / "DynHang.dll"), "4"], env=env, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=True)
        try:
            code = q.wait(60)
        except subprocess.TimeoutExpired:
            if not kinds["hang"]:  # the first hanging process: where do its threads wait?
                r = subprocess.run(["sample", str(q.pid), "2", "-mayDie"], capture_output=True, text=True, timeout=120)
                (out / "sample-of-the-first-hang.txt").write_text(r.stdout + r.stderr)
                print("\n".join(x.strip() for x in r.stdout.splitlines() if "psynch" in x or "minipal_rwlock" in x)[:1500], flush=True)
            code = "hang"
            os.killpg(q.pid, signal.SIGKILL)
            q.wait(60)
    kind = "ok" if code == 100 else "hang" if code == "hang" else f"exit {code}"
    kinds[kind] += 1
    lines.append(f"run {i + 1}: {kind} {log.read_text(errors='replace').strip()[-150:]}")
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
