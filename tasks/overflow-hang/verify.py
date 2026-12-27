"""One endless recursion with finally blocks that didn't end in some runs: both builds in turns, with the stacks of all threads of a run that takes too long"""
import argparse, collections, hashlib, os, pathlib, re, shutil, signal, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--runs", type=int, default=40)
p.add_argument("--limit", type=int, default=60)
a = p.parse_args()
here, root = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.core_root).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
kept = out.parent / "Core_Root_main"
out.mkdir(parents=True, exist_ok=True)
if a.phase == "before":
    shutil.copytree(root, kept, symlinks=True)
    print("RESULT: main is kept")
    sys.exit()
sys.path.insert(0, str(here.parent))
from evidence import Evidence
program = here.parent / "pr-gate/crashset/crash/depth/So.dll"
builds = {"main": kept, "changed": root}
for n, r in builds.items():
    print(n, hashlib.sha256((r / "libcoreclr.so").read_bytes()).hexdigest()[:16], flush=True)
evidence = Evidence(out, list(builds.values()), reports=30, dumps=2)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
counts, times = collections.Counter(), collections.defaultdict(list)


def run(job):
    number, build = job
    log, start = out / f"{number:03}-{build}.txt", time.time()
    with open(log, "wb") as f:
        process = subprocess.Popen([str(builds[build] / "corerun"), str(program), "finally", "5898240"], cwd=out, env={**clean, "CORE_ROOT": str(builds[build]), "CORE_LIBRARIES": str(builds[build]), "DOTNET_DbgEnableMiniDump": "0"},
                                   stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=True)
        try:
            code = process.wait(a.limit)
        except subprocess.TimeoutExpired:
            code = "timeout"
            print(evidence.hang(process.pid, f"{number} {build}", log, key=f"{number}")[:40000], flush=True)
            os.killpg(process.pid, signal.SIGKILL)
            process.wait()
    seconds = time.time() - start
    text = log.read_text(errors="replace")
    state = "timeout" if code == "timeout" else "message" if "Stack overflow" in text else f"no message, {code}"
    counts[build, state] += 1
    times[build].append(seconds)
    print(f"{number} {build}: {state} {code}, {seconds:.1f} s, {len(text)} characters", flush=True)


# As in the run that showed it, four at a time
jobs = [(2 * i + j, b) for i in range(a.runs) for j, b in enumerate(builds if i % 2 else reversed(builds))]
with ThreadPoolExecutor(4) as pool:
    list(pool.map(run, jobs))
for (build, state), n in sorted(counts.items()):
    print(f"{build}: {n} x {state}")
print({b: f"median {sorted(t)[len(t) // 2]:.1f} s, longest {max(t):.1f} s" for b, t in times.items()})
print(f"RESULT: runs that don't end in {a.limit} s: main {counts['main', 'timeout']} of {a.runs}, changed {counts['changed', 'timeout']} of {a.runs}")
