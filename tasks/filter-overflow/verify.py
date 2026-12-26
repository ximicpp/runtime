"""Repeats the stack overflow in a filter while other threads collect (FilterAttacks.dll overflow) and counts how the process ends.
Used with and without the fix: a hang is only caused by the fix if it doesn't happen without it. Shows the native stacks of some hanging processes."""
import argparse, collections, os, pathlib, shutil, signal, subprocess, tempfile, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--runs", type=int, default=12)
p.add_argument("--limit", type=int, default=180)
a = p.parse_args()
core_root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
program = next(f for f in tests.rglob("FilterAttacks.dll") if "Core_Root" not in f.parts and "obj" not in f.parts)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0", DOTNET_GCHeapHardLimit="0x20000000")
if not shutil.which("gdb"):
    subprocess.run("sudo apt-get update -q && sudo apt-get install -y -q gdb", shell=True, stdout=subprocess.DEVNULL)
shown = collections.Counter()


def run(job):
    mode, number = job
    log = out / f"mode-{mode}-run-{number}.log"
    start = time.time()
    with open(log, "wb") as f:
        process = subprocess.Popen([str(core_root / "corerun"), str(program), "overflow"], cwd=tempfile.mkdtemp(), env={**base, "DOTNET_InterpMode": mode},
                                   stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=True)
        try:
            code = process.wait(a.limit)
            text = log.read_text(errors="replace")
            how = "message" if "Stack overflow" in text else "assert" if "Assert" in text else "no message"
            how += f", exit {code}"
        except subprocess.TimeoutExpired:
            how = "hang, " + ("message begun" if log.stat().st_size else "no output")
            shown[mode] += 1
            if shown[mode] <= 2:
                usage = lambda: sum(int(x) for x in pathlib.Path(f"/proc/{process.pid}/stat").read_text().rsplit(")", 1)[1].split()[11:13])
                before = usage(); time.sleep(5)
                how_busy = f"CPU time in 5 seconds: {(usage() - before) / os.sysconf('SC_CLK_TCK'):.1f} s\n\n"
                try:
                    stacks = subprocess.run(["sudo", "gdb", "-p", str(process.pid), "-batch", "-ex", "set pagination off", "-ex", "thread apply all bt 60"], capture_output=True, text=True, errors="replace", timeout=300)
                    how_busy += stacks.stdout + stacks.stderr[-3000:]
                except (subprocess.TimeoutExpired, OSError) as e:
                    how_busy += f"no stacks: {e}"
                (out / f"mode-{mode}-run-{number}-stacks.txt").write_text(how_busy)
            os.killpg(process.pid, signal.SIGKILL)
            process.wait(60)
    print(f"InterpMode={mode} run {number}: {how}, {time.time() - start:.0f} s", flush=True)
    return mode, how


jobs = [(mode, n) for n in range(1, a.runs + 1) for mode in "013"]
with ThreadPoolExecutor(2) as pool:
    results = collections.Counter(pool.map(run, jobs))
lines = [f"| InterpMode={mode} | {how} | {count} of {a.runs} |" for (mode, how), count in sorted(results.items())]
hangs = {mode: sum(c for (m, how), c in results.items() if m == mode and how.startswith("hang")) for mode in "013"}
result = f"RESULT: hangs in {a.runs} runs each: " + ", ".join(f"InterpMode={m}: {n}" for m, n in hangs.items())
(out / "summary.md").write_text("| mode | end of the process | runs |\n|---|---|---|\n" + "\n".join(lines) + "\n\n" + result + "\n")
print(*lines, result, sep="\n")
