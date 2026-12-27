"""One test many times, with its script. Stacks and a dump of every process of a run that does not end"""
import argparse, collections, json, os, pathlib, queue, shutil, subprocess, sys, threading, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument("--" + name, required=True)
p.add_argument("--test", default="Loader/binding/tracing/BinderTracingTest.ResolutionFlow/BinderTracingTest.ResolutionFlow")
p.add_argument("--runs", default="background=400,jit=100,old=100")
p.add_argument("--beside", default="", help="NAME=CORE_ROOT of another build, the runs alternate")
p.add_argument("--timeout", type=int, default=240)
p.add_argument("--jobs", type=int, default=4)
a = p.parse_args()
out, script = pathlib.Path(a.out) / a.phase, pathlib.Path(a.tests) / (a.test + ".cmd")
(out / "dumps").mkdir(parents=True, exist_ok=True)
if not script.exists():
    print("RESULT: the test is missing", script)
    sys.exit(1)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_", "CORE_"))}
ON = {"DOTNET_InterpMode": "1", "DOTNET_Interpreter": "*"}
FIRST = {**ON, "DOTNET_InterpTieringThreshold": "1", "DOTNET_InterpTieringExcludeAssemblies": "InterpreterOptimizerExcludedLib"}
MODES = {"jit": {}, "old": ON, "new": {**FIRST, "DOTNET_InterpTieredCompilation": "2"}, "background": {**FIRST, "DOTNET_InterpTieredCompilation": "1"}, "lookahead": {**FIRST, "DOTNET_InterpTieredCompilation": "1", "DOTNET_InterpLookahead": "2"}}
builds = {"this": pathlib.Path(a.core_root), **dict([(a.beside.split("=")[0], pathlib.Path(a.beside.split("=")[1]))] if a.beside else [])}
cdb = next(iter(pathlib.Path(r"C:\Program Files (x86)\Windows Kits\10\Debuggers").glob(f"{'arm64' if 'ARM' in os.environ.get('PROCESSOR_ARCHITECTURE', '') else 'x64'}/cdb.exe")), None)
print("debugger:", cdb)
work, results, lock, hangs = queue.Queue(), collections.Counter(), threading.Lock(), []
plan = [(b, m) for m, n in (x.split("=") for x in a.runs.split(",")) for i in range(int(n)) for b in builds]
# Mixed, so that every mode and build runs under the same conditions
order = sorted(range(len(plan)), key=lambda i: (plan[:i].count(plan[i]) + 0.5) / plan.count(plan[i]))
for number, i in enumerate(order):
    work.put((number, *plan[i]))


def children(pid):
    text = subprocess.run(["powershell", "-NoProfile", "-Command", "Get-CimInstance Win32_Process | Select-Object ProcessId,ParentProcessId,Name | ConvertTo-Json"], capture_output=True, text=True).stdout
    processes, found = json.loads(text), [pid]
    for x in found:
        found += [q["ProcessId"] for q in processes if q["ParentProcessId"] == x and q["ProcessId"] not in found]
    return [(q["ProcessId"], q["Name"]) for q in processes if q["ProcessId"] in found and q["Name"].lower() != "cmd.exe" and q["Name"].lower() != "conhost.exe"]


def stacks(number, label, root, pid):
    lines = [f"=== HANG {number} {label}"]
    for child, name in children(pid):
        for turn in range(2):
            lines.append(f"--- process {child} {name}, look {turn + 1}")
            dump = f".dump /ma /o {out / 'dumps' / f'{number}-{child}.dmp'}; " if turn == 0 and len(hangs) < 3 else ""
            command = [str(cdb), "-pv", "-p", str(child), "-y", f"{root};{root / 'PDB'}", "-lines", "-c", f"!runaway 7; ~*kn 60; {dump}q"]
            try:
                text = subprocess.run(command, stdin=subprocess.DEVNULL, capture_output=True, text=True, errors="replace", timeout=300).stdout
            except subprocess.TimeoutExpired:
                text = "cdb did not end"
            lines += [l[:220] for l in text.splitlines() if l.strip() and "ModLoad" not in l and "NatVis" not in l]
            if turn == 0:
                time.sleep(10)
    text = "\n".join(lines) + "\n=== END"
    (out / f"hang-{number}.txt").write_text(text, encoding="utf-8")
    return text


def worker(index):
    folder = script.parent.with_name(f"{script.parent.name}-w{index}")
    shutil.copytree(script.parent, folder, dirs_exist_ok=True)
    while True:
        try:
            number, build, mode = work.get_nowait()
        except queue.Empty:
            return
        log, start, label = out / f"run-{number}.log", time.time(), f"{build} {mode}"
        with open(log, "wb") as f:
            process = subprocess.Popen(["cmd", "/d", "/c", str(folder / script.name)], cwd=folder, env={**clean, "CORE_ROOT": str(builds[build]), "CORE_LIBRARIES": str(builds[build]), "DOTNET_TieredCompilation": "0", "DOTNET_DbgEnableMiniDump": "0", **MODES[mode]}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)
            try:
                code, shown = process.wait(a.timeout), ""
            except subprocess.TimeoutExpired:
                code, shown = "HANG", stacks(number, label, builds[build], process.pid) if cdb else ""
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
                process.wait()
        text = log.read_text(errors="replace")
        good = code == 0 and "END EXECUTION - PASSED" in text
        with lock:
            state = "SKIPPED" if "SKIPPING EXECUTION" in text else "pass" if good else str(code)
            results[label, state] += 1
            if state == "SKIPPED":
                print("RESULT: the script skips the test\n" + text, flush=True)
                os._exit(1)
            if state != "pass":
                hangs.append(number)
                print(f"NOT PASSED {number} {label}: {state}, {time.time() - start:.0f} s", shown[:60000], *text.splitlines()[-25:], sep="\n", flush=True)
            else:
                log.unlink()
            if sum(results.values()) % 50 == 0:
                print(sum(results.values()), "runs", dict(results), flush=True)


threads = [threading.Thread(target=worker, args=(i,)) for i in range(a.jobs)]
[t.start() for t in threads]
[t.join() for t in threads]
for (label, state), n in sorted(results.items()):
    print(f"{label}: {n} x {state}")
bad = sum(n for (label, state), n in results.items() if state != "pass")
print("RESULT:", f"all {sum(results.values())} runs pass" if not bad else f"{bad} of {sum(results.values())} runs do not pass")
sys.exit(bad > 0)
