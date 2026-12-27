#!/usr/bin/env python3
"""r4.7 on Windows, Linux and macOS: python run.py GROUP[,GROUP] --core-root DIR --tests DIR --out DIR [--modes A,B2] [--jobs N]

GROUP is a file in lists/ (interp, base, interop, loader, extra, full), or programs. --tests is artifacts/tests/coreclr/<os>.<arch>.Checked with
standalone tests (BuildAllTestsAsStandalone=true). A test that isn't built is reported, not left out silently. Each failure runs three times more.
Writes results.jsonl, one line per run, and logs/ with the output of the failures. The same --out can be used again, finished runs are not repeated."""
import argparse, concurrent.futures as cf, json, os, pathlib, re, signal, subprocess, sys, threading, time

p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
p.add_argument("groups")
for n in ("core-root", "tests", "out"): p.add_argument("--" + n, required=True, type=pathlib.Path)
p.add_argument("--programs", type=pathlib.Path, help="for the group programs: the --out folder of build_programs.py"); p.add_argument("--modes"); p.add_argument("--jobs", type=int, default=os.cpu_count() or 4); p.add_argument("--timeout", type=int, default=1800)
p.add_argument("--filter"); p.add_argument("--extra", action="append", default=[], help="NAME=VALUE without DOTNET_, for example GCStress=0x3")
a = p.parse_args()
here = pathlib.Path(__file__).resolve().parent; cr, tests, out = a.core_root.resolve(), a.tests.resolve(), a.out.resolve()
WINDOWS = os.name == "nt"; ext = ".cmd" if WINDOWS else ".sh"; corerun = cr / ("corerun.exe" if WINDOWS else "corerun")
if not corerun.exists(): sys.exit(f"no corerun in {cr}")
(out / "logs").mkdir(parents=True, exist_ok=True)
I = {"InterpMode": "1", "InterpTieringThreshold": "1"}
MODES = {"J": {}, "C": {**I, "InterpTieredCompilation": "0"}, "A": {**I, "InterpTieredCompilation": "2"}, "B": {**I, "InterpTieredCompilation": "1"}}
MODES["B2"] = {**MODES["B"], "InterpLookahead": "2"}; MODES["A2"] = {**MODES["A"], "InterpLookahead": "2"}
MODES["A3"] = {**MODES["A"], "InterpMode": "3"}; MODES["C3"] = {**MODES["C"], "InterpMode": "3"}
DEFAULT = {"interp": "J,C,A,B2,A3", "programs": "J,C,A,B2,A3"}
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
extra = dict(x.split("=", 1) for x in a.extra)

jobs, missing = [], []   # name, mode, command, folder, good exit code
for g in a.groups.split(","):
    modes = (a.modes or DEFAULT.get(g, "A,B2")).split(",")
    if g == "programs":
        if not a.programs: sys.exit("programs needs --programs, see build_programs.py")
        d = a.programs.resolve()
        # only StackRef itself is interpreted, its callees are compiled (Load_Stack_Ref on Windows x64); ResumeCatchAlloc: 5 x 25,000 calls, about 70 of them each time lose their result without the fix
        for t in ("0", "1", "2"): jobs.append((f"StackRef tier{t}", "J", [str(corerun), str(d / "StackRef.dll")], d, 100, {"Interpreter": "StackRef:*", "InterpTieredCompilation": t, "InterpTieringThreshold": "1"}))
        items = [(f"ResumeCatchAlloc {i}", [str(corerun), str(d / "ResumeCatchAlloc.dll"), "500"], d, 100) for i in range(5)]
    else:
        items = []
        for l in (here / "lists" / (g + ".txt")).read_text().split():
            x = tests / (l + ext)
            if not x.exists(): missing.append(l); continue
            items.append((l, ["cmd", "/c", str(x)] if WINDOWS else ["bash", str(x), "-coreroot=" + str(cr)], x.parent, 0))
    if a.filter: items = [i for i in items if re.search(a.filter, i[0])]
    # Two modes of one test never run at the same time: some tests write files next to themselves
    n = len(items); step = max(1, n // len(modes))
    jobs += [(items[(j + k * step) % n][0], m, *items[(j + k * step) % n][1:]) for j in range(n) for k, m in enumerate(modes)]
results = out / "results.jsonl"
have = {(x["test"], x["mode"]) for x in map(json.loads, open(results, encoding="utf-8"))} if results.exists() else set()
jobs = [j for j in jobs if j[:2] not in have]
(out / "not-built.txt").write_text("\n".join(missing)); lock = threading.Lock(); done, bad = [0], []; f = open(results, "a", encoding="utf-8")

def one(job):
    name, mode, command, folder, good, *more = job
    env = {**clean, "CORE_ROOT": str(cr), "DOTNET_DbgEnableMiniDump": "0", **{"DOTNET_" + k: v for k, v in {**MODES[mode], **extra, **(more[0] if more else {})}.items()}}; t = time.time()
    log = out / "logs" / (re.sub(r"[^\w.=-]+", "_", name)[-120:] + f".{mode}.{threading.get_ident()}.log")
    with open(log, "wb") as g:   # a file, because a program that is left over would keep a pipe open
        q = subprocess.Popen(command, cwd=folder, env=env, stdin=subprocess.DEVNULL, stdout=g, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
        try: rc = q.wait(a.timeout)
        except subprocess.TimeoutExpired:
            rc = "timeout"
            if WINDOWS: subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True)
        if not WINDOWS:
            try: os.killpg(q.pid, signal.SIGKILL)   # only the group started here
            except ProcessLookupError: pass
        q.wait()
    text = log.read_text(errors="replace").upper()
    if rc == good:
        rc = "skipped" if "SKIPPING EXECUTION" in text else "ok"
        try: log.unlink()
        except OSError: pass
    return rc, round(time.time() - t, 1)

def work(job):
    rc, t = one(job); again = [] if rc in ("ok", "skipped") else [one(job)[0] for _ in range(3)]
    with lock:
        done[0] += 1; f.write(json.dumps({"test": job[0], "mode": job[1], "rc": rc, "again": again, "t": t}) + "\n"); f.flush()
        if again: bad.append((job[1], job[0], rc, again)); print("FAIL", job[1], job[0], rc, again, flush=True)
        if done[0] % 500 == 0: print(f"{done[0]}/{len(jobs)}", flush=True)

print(f"{len(jobs)} runs to do, {len(have)} done before, {len(missing)} tests not built (not-built.txt)", flush=True)
with cf.ThreadPoolExecutor(a.jobs) as e: list(e.map(work, jobs))
with open(out / "failures.txt", "a", encoding="utf-8") as g: g.writelines(f"{m}\t{n}\t{r}\t{x}\n" for m, n, r, x in sorted(bad, key=str))
print(f"RESULT: {len(jobs)} runs, {len(bad)} failed at least once, {sum('ok' not in x[3] for x in bad)} of them every time")
