"""Repeats the stack overflow in a filter while other threads collect (FilterAttacks.dll overflow), with and without the fix, and measures how long it takes.
Is it a hang, or only slow with a large stack? So the stack of the main thread is limited to different sizes. A process over the limit is shown twice in gdb."""
import argparse, collections, os, pathlib, resource, shutil, signal, subprocess, tempfile, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--minutes", type=int, default=105, help="starts nothing new after this time")
p.add_argument("--long", action="store_true", help="only the largest stack in InterpMode=3, with more time")
a = p.parse_args()
AFTER = a.phase == "after"
core_root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
program = next(f for f in tests.rglob("FilterAttacks.dll") if "Core_Root" not in f.parts and "obj" not in f.parts)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0", DOTNET_GCHeapHardLimit="0x20000000")
if not shutil.which("gdb"):
    subprocess.run("sudo apt-get update -q && sudo apt-get install -y -q gdb", shell=True, stdout=subprocess.DEVNULL)
shown, begin = collections.Counter(), time.time()
# stack in KB, runs of each mode, seconds, modes
PLAN = [(1536, 12, 300, "013"), (3072, 2, 900, "013"), (6144, 2, 1500, "013"), (8192, 1, 3600, "013" if AFTER else "0")]
if a.long:
    PLAN = [(8192, 2, 7200, "3")]


def stacks(process):
    try:
        r = subprocess.run(["sudo", "gdb", "-p", str(process.pid), "-batch", "-ex", "set pagination off", "-ex", "thread apply all bt 80"], capture_output=True, text=True, errors="replace", timeout=400)
        return r.stdout + r.stderr[-3000:]
    except (subprocess.TimeoutExpired, OSError) as e:
        return f"no stacks: {e}"


def run(job):
    stack, mode, number, limit = job
    if time.time() - begin > a.minutes * 60:
        return stack, mode, "not started", 0
    name = f"stack-{stack}-mode-{mode}-run-{number}"
    log = out / f"{name}.log"
    size = lambda: resource.setrlimit(resource.RLIMIT_STACK, (stack * 1024, resource.getrlimit(resource.RLIMIT_STACK)[1]))
    start = time.time()
    with open(log, "wb") as f:
        process = subprocess.Popen([str(core_root / "corerun"), str(program), "overflow"], cwd=tempfile.mkdtemp(), env={**base, "DOTNET_InterpMode": mode},
                                   stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=True, preexec_fn=size)
        try:
            code = process.wait(limit)
            seconds = time.time() - start
            text = log.read_text(errors="replace")
            how = "Stack overflow" if "Stack overflow" in text else "assert" if "Assert" in text else "no message"
            how += f", exit {code}"
        except subprocess.TimeoutExpired:
            seconds = time.time() - start
            how = f"over the limit of {limit} s, " + ("output begun" if log.stat().st_size else "no output")
            shown[stack, mode] += 1
            if shown[stack, mode] <= 1:
                first = stacks(process)
                time.sleep(30)
                (out / f"{name}-stacks.txt").write_text(first + "\n\n======== 30 seconds later ========\n\n" + stacks(process))
            os.killpg(process.pid, signal.SIGKILL)
            process.wait(60)
    print(f"stack {stack} KB, InterpMode={mode}, run {number}: {how}, {seconds:.1f} s", flush=True)
    return stack, mode, how, seconds


jobs = [(stack, mode, n, limit) for stack, runs, limit, modes in PLAN for n in range(1, runs + 1) for mode in modes]
groups = collections.defaultdict(list)
with ThreadPoolExecutor(2) as pool:
    for stack, mode, how, seconds in pool.map(run, jobs):
        groups[stack, mode, how].append(seconds)
lines = [f"| {stack} | {mode} | {how} | {len(s)} | {min(s):.1f} to {max(s):.1f} |" for (stack, mode, how), s in sorted(groups.items())]
over = sum(len(s) for (_, _, how), s in groups.items() if how.startswith("over"))
left = sum(len(s) for (_, _, how), s in groups.items() if how == "not started")
result = f"RESULT: {over} of {len(jobs)} runs over the limit, {left} not started"
(out / "summary.md").write_text("| stack in KB | InterpMode | end of the process | runs | seconds |\n|---|---|---|---|---|\n" + "\n".join(lines) + "\n\n" + result + "\n")
print(*lines, result, sep="\n")
