"""The new test tracing/eventlistener/EventListenerFirstTask three times before the change (it must find the deadlock) and ten times after it,
and the other tests of that directory. With --start-up only the time of an empty program, both versions of System.Private.CoreLib in turns"""
import argparse, os, pathlib, platform, random, re, shutil, signal, statistics, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--start-up", type=int, default=0)
a = p.parse_args()
WINDOWS, AFTER = os.name == "nt", a.phase == "after"
here, repo = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve()
root, tests, out = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve(), pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path[:0] = [str(here.parent), str(here.parent / "async-catch-result")]
from evidence import Evidence
from programs import build
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
corerun, corelib = "corerun.exe" if WINDOWS else "corerun", "System.Private.CoreLib.dll"
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", "CoreLib", (root / corelib).stat().st_size, "bytes")


def start_up():
    """The two versions are two copies of Core_Root, only CoreLib differs"""
    old = root.parent / "Core_Root_old"
    if not AFTER:
        shutil.copytree(root, old)
        print("RESULT: the version before the change is kept")
        return
    files = [f.name for f in root.iterdir() if f.is_file() and (old / f.name).exists() and f.read_bytes() != (old / f.name).read_bytes()]
    print("files that differ:", files)
    if corelib not in files:
        sys.exit("RESULT: CoreLib is the same in both versions")
    # The same two libraries of the runtime in both, only CoreLib is measured
    for name in files:
        if name != corelib:
            shutil.copy2(old / name, root / name)
    (here / "Empty.cs").write_text("static class Empty { static int Main() => 0; }")
    (here / "FirstTask.cs").write_text("static class FirstTask { static int Main() { System.Threading.Tasks.Task.Factory.StartNew(() => { }).Wait(); return 0; } }")
    build(here, repo, root, [("Empty.dll", ["Empty.cs"], ()), ("FirstTask.dll", ["FirstTask.cs"], ())])
    if WINDOWS:
        import ctypes
        kernel = ctypes.WinDLL("kernel32", use_last_error=True)
        kernel.GetProcessTimes.argtypes = [ctypes.c_void_p] + [ctypes.POINTER(ctypes.c_uint64)] * 4

    def once(folder, program, one):
        environment = {**base, "CORE_ROOT": str(folder)}
        start = time.perf_counter()
        process = subprocess.Popen([str(folder / corerun), str(here / f"{program}.dll")], env=environment, stdin=subprocess.DEVNULL, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
        if WINDOWS:
            code = process.wait()
            wall = time.perf_counter() - start
            t = [ctypes.c_uint64() for _ in range(4)]
            if not kernel.GetProcessTimes(int(process._handle), *map(ctypes.byref, t)):
                raise ctypes.WinError(ctypes.get_last_error())
            cpu = (t[2].value + t[3].value) / 1e7
        else:
            _, status, usage = os.wait4(process.pid, 0)
            wall = time.perf_counter() - start
            code = process.returncode = os.waitstatus_to_exitcode(status)
            cpu = usage.ru_utime + usage.ru_stime
        if code:
            sys.exit(f"RESULT: {program} ended with {code}")
        return wall * 1000, cpu * 1000

    # A child inherits the processors of this process
    def processors(mask):
        if WINDOWS:
            kernel.GetCurrentProcess.restype = ctypes.c_void_p
            kernel.SetProcessAffinityMask.argtypes = [ctypes.c_void_p, ctypes.c_size_t]
            if not kernel.SetProcessAffinityMask(kernel.GetCurrentProcess(), mask):
                raise ctypes.WinError(ctypes.get_last_error())
        else:
            os.sched_setaffinity(0, {i for i in range(os.cpu_count()) if mask >> i & 1})

    rnd, folders, lines, count = random.Random(1), {"old": old, "same": root.parent / "Core_Root_same", "new": root}, [], os.cpu_count()
    shutil.copytree(old, folders["same"])  # "same" shows what the measurement itself does
    for program in ("Empty", "FirstTask"):
        for name, mask in (("all CPUs", (1 << count) - 1), ("one CPU", 1 << (count - 1))):
            processors(mask)
            values = {v: [] for v in folders}
            for i in range(a.start_up + 10):
                order = list(folders)
                rnd.shuffle(order)
                for v in order:
                    values[v].append(once(folders[v], program, name))
            for kind, k in (("wall", 0), ("CPU", 1)):
                x = {v: [r[k] for r in values[v][10:]] for v in folders}
                text = f"{program}, {name}, {kind}, {a.start_up} rounds, median ms: " + ", ".join(f"{v} {statistics.median(x[v]):.2f}" for v in folders)
                for v in ("same", "new"):
                    # Without the smallest and the largest tenth of the differences, as in the measurement on Linux
                    d = sorted(q - w for q, w in zip(x[v], x["old"]))
                    cut = d[len(d) // 10: -(len(d) // 10)]
                    text += f"; {v} - old: trimmed mean {statistics.mean(cut):+.3f} +- {1.96 * statistics.stdev(cut) / len(cut) ** 0.5:.3f}, median {statistics.median(d):+.3f}"
                print(text, flush=True)
                lines.append("- " + text)
            with open(out / "values.tsv", "a") as f:
                f.writelines(f"{program}\t{name}\t{v}\t{i}\t{w:.4f}\t{c:.4f}\n" for v in folders for i, (w, c) in enumerate(values[v]))
    (out / "summary.md").write_text("\n".join(lines) + "\n")
    print(f"RESULT: measured, {a.start_up} rounds")


if a.start_up:
    start_up()
    sys.exit()
evidence = Evidence(out, [root, root / "PDB"])


def run(script, number):
    name, start = f"{script.stem} {number}", time.time()
    log = out / f"{name.replace(' ', '-')}.log"
    with open(log, "wb") as f:
        process = subprocess.Popen([*(["cmd", "/c"] if WINDOWS else ["bash"]), str(script)], cwd=script.parent, env=base, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
        try:
            code = process.wait(600)
        except subprocess.TimeoutExpired:
            code = "timeout"
            evidence.hang(process.pid, name, log)
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True) if WINDOWS else os.killpg(process.pid, signal.SIGKILL)
            process.wait()
    text = log.read_text(errors="replace")
    state = "skipped" if "SKIPPING EXECUTION" in text else "pass" if code == 0 and "END EXECUTION - PASSED" in text else "deadlock" if "Deadlock between" in text else f"FAIL {code}"
    print(name, state, f"{time.time() - start:.0f} s", flush=True)
    if state.startswith("FAIL"):
        evidence.crash(name, start, log, wait=0 if WINDOWS or sys.platform == "linux" else 15)
    if state.startswith("FAIL") or state == "deadlock" and number == 1:
        print(f"=== OUTPUT {name}", text[-3500:], "=== END", sep="\n", flush=True)
    return state


scripts = {s.stem: s for s in tests.rglob("*.cmd" if WINDOWS else "*.sh") if "eventlistener" in s.parts and root not in s.parents and s.with_suffix(".dll").exists()}
print("tests:", sorted(scripts))
new = scripts.pop("EventListenerFirstTask", None) or sys.exit("RESULT: the new test was not built")
states = [run(new, i + 1) for i in range(10 if AFTER else 3)]
others = {n: run(s, 1) for n, s in sorted(scripts.items())}
bad = {n: s for n, s in others.items() if s != "pass"}
print("other tests:", others)
if AFTER:
    print("RESULT:", "all tests pass" if set(states) == {"pass"} and not bad and others else f"NOT as expected: new test {states}, others {bad}")
else:
    print("RESULT:", f"the new test finds the deadlock, other tests that fail: {bad or 'none'}" if set(states) == {"deadlock"} else f"NOT as expected: new test {states}")
