"""Compares the stops of a debugger in interpreted code with those in code of the native JIT (faults 89 to 92). For the official interpreter.

python stepcheck.py --root <Core_Root> --netcoredbg <exe> --sdk <.dotnet of the repository> --work <folder> [--interpreter]
python stepcheck.py --diff <folder native> <folder interpreter>

netcoredbg: https://github.com/Samsung/netcoredbg/releases. The Core_Root needs the mscordbi and mscordaccore of its own build and, for --interpreter, an interpreter.

1. programs/: one step from each marked line. The stop must be the one in expected.json (native code, Linux x64, with fix 89).
2. cases/: fixed steps from the lines in cases/cases.txt, with the values of all variables at each stop.
3. random/: random breakpoints and steps with fixed seeds.
4. run/: programs that check themselves, without a debugger.
--diff compares the traces of 2 and 3 of two runs."""
import argparse, io, json, os, pathlib, platform, queue, random, re, shutil, subprocess, sys, threading, time, urllib.request, zipfile
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
p.add_argument("--root"); p.add_argument("--framework"); p.add_argument("--netcoredbg"); p.add_argument("--stepdbg", metavar="DOTNET"); p.add_argument("--sdk"); p.add_argument("--work", default="stepcheck-work")
p.add_argument("--seeds", default="1,2"); p.add_argument("--jobs", type=int, default=2); p.add_argument("--interpreter", action="store_true"); p.add_argument("--diff", nargs=2)
p.add_argument("--steps", default="stepOut,next,stepIn"); p.add_argument("--record", action="store_true", help="write expected.json")
a = p.parse_args(); WINDOWS = os.name == "nt"; HERE = pathlib.Path(__file__).resolve().parent; WORK = pathlib.Path(a.work).resolve()

if a.diff:
    x, y = (pathlib.Path(d) for d in a.diff); names = sorted({f.relative_to(d).as_posix() for d in (x, y) for f in d.glob("*/*-*.trace") if f.name.startswith(("random-", "case-"))}); bad = 0
    for n in names:
        s, t = ((d / n).read_text(encoding="utf-8").split("\n") if (d / n).exists() else ["no result"] for d in (x, y))
        if s != t:
            i = next((i for i, (u, v) in enumerate(zip(s, t)) if u != v), min(len(s), len(t))); bad += 1; print(f"DIFFERENT {n}, stop {i + 1}: {s[max(i - 1, 0):i + 1]} -> {t[max(i - 1, 0):i + 1]}")
    print(f"{len(names)} sessions, {bad} different"); sys.exit(1 if bad or not names else 0)

WORK.mkdir(parents=True, exist_ok=True); SDK = pathlib.Path(a.sdk).resolve(); EXE = ".exe" if WINDOWS else ""
FRAMEWORK = pathlib.Path(a.root or a.framework).resolve()
CSC = sorted(SDK.glob("sdk/*/Roslyn/bincore/csc.dll"))[-1]
REFS = [f for f in sorted(FRAMEWORK.glob("*.dll")) if re.match(r"(System\.|mscorlib|netstandard|System\.Private)", f.name) and ".Native" not in f.name]
CLEAN = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
if a.root: RUN = [str(FRAMEWORK / ("corerun" + EXE))]
else: RUN = [str(FRAMEWORK.parents[2] / ("dotnet" + EXE)), "exec"]

HOST = """using System; using System.Reflection;
static class Host
{
    static int Main(string[] a)
    {
        if (a[1] == "late") Run(a[0]);
        foreach (System.Diagnostics.ProcessModule m in System.Diagnostics.Process.GetCurrentProcess().Modules)
            if (m.ModuleName.Contains("clrinterpreter")) Console.WriteLine("INTERPRETER");
        Console.WriteLine("READY"); Console.ReadLine();
        int r = Run(a[0]); Console.WriteLine("EXIT " + r); return r;
    }
    static int Run(string path)
    {
        MethodInfo m = Assembly.LoadFrom(path).EntryPoint; object r = m.Invoke(null, m.GetParameters().Length == 0 ? null : new object[] { new[] { "1", "1" } });
        return r is int i ? i : 0;
    }
}
"""

def compile(out, source, *options):
    rsp = out.with_suffix(".rsp"); rsp.write_text("\n".join(f'-r:"{f}"' for f in REFS), encoding="utf-8")
    r = subprocess.run([str(SDK / ("dotnet" + EXE)), "exec", str(CSC), "-noconfig", "-nologo", "-nostdlib", "-debug:portable", "-unsafe", "-langversion:preview",
                        "-nowarn:CS0162,CS0168,CS0219,CS8632,CS1701,CS1702", "-t:exe", f"-out:{out}", f"@{rsp}", *options, str(source)], capture_output=True, text=True)
    if r.returncode: sys.exit(f"{source} does not compile:\n{r.stdout[:2000]}{r.stderr[:500]}")

class Debugger:
    def __init__(s, log):
        s.log = open(log, "w", encoding="utf-8"); s.p = subprocess.Popen(DEBUGGER, stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.DEVNULL, env={**CLEAN, "DOTNET_NoGuiOnAssert": "1"})
        s.seq = 0; s.replies = queue.Queue(); s.events = queue.Queue(); threading.Thread(target=s.read, daemon=True).start()
    def read(s):
        f = s.p.stdout
        while True:
            n = 0
            while (l := f.readline()) not in (b"\r\n", b"\n"):
                if not l: s.events.put({"event": "closed", "body": {}}); s.replies.put(None); return
                if l.lower().startswith(b"content-length:"): n = int(l.split(b":")[1])
            m = json.loads(f.read(n)); print("<", json.dumps(m), file=s.log, flush=True)
            if m["type"] == "response": s.replies.put(m)
            elif m["event"] in ("stopped", "exited", "terminated"): s.events.put(m)
    def request(s, command, **arguments):
        s.seq += 1; b = json.dumps({"seq": s.seq, "type": "request", "command": command, "arguments": arguments}).encode(); print(">", b.decode(), file=s.log, flush=True)
        s.p.stdin.write(b"Content-Length: %d\r\n\r\n" % len(b) + b); s.p.stdin.flush()
        while True:
            r = s.replies.get(timeout=90)
            if r is None: raise Exception("debugger ended")
            if r["request_seq"] == s.seq:
                if not r["success"]: raise Exception(f"{command}: {r.get('message')}")
                return r.get("body") or {}

TOP = {}; INTERPRETED = set()
def session(name, label, when, lines, choose, max_stops=60, once=False, variables=False):
    """One run under the debugger: state and trace of the stops. choose(stop) names the next step or None for continue."""
    d = WORK / name; source = str(d / "p.cs"); env = {**CLEAN, "DOTNET_DbgEnableMiniDump": "0", "DOTNET_NoGuiOnAssert": "1"}
    if a.root: env.update(CORE_LIBRARIES=str(FRAMEWORK) + os.pathsep + str(d), CORE_ROOT=str(FRAMEWORK))
    if a.interpreter: env["DOTNET_InterpMode"] = "1"
    q = subprocess.Popen([*RUN, str(WORK / "host.dll"), str(d / "p.dll"), when], env=env, cwd=d, stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
    ready = threading.Event(); trace = []; stops = 0; last = None; state = "ok"; g = None
    def reader():
        for l in q.stdout:
            if l.startswith(b"INTERPRETER"): INTERPRETED.add((name, label))
            if l.startswith(b"READY"): ready.set()
        ready.set()
    threading.Thread(target=reader, daemon=True).start(); ready.wait(120); TOP.pop((name, label), None); lines = [{"line": l} for l in lines]
    try:
        g = Debugger(d / f"{label}.log")
        g.request("initialize", clientID="t", adapterID="coreclr", linesStartAt1=True, columnsStartAt1=True, pathFormat="path"); g.request("launch", program="unused", justMyCode=False)
        g.request("attach", processId=q.pid, justMyCode=False, enableStepFiltering=False); g.request("setBreakpoints", source={"path": source}, breakpoints=lines); g.request("configurationDone"); time.sleep(1.5)
        g.request("setBreakpoints", source={"path": source}, breakpoints=[]); g.request("setBreakpoints", source={"path": source}, breakpoints=lines)
        q.stdin.write(b"\n"); q.stdin.flush()
        while True:
            e = None; end = time.time() + 90
            while e is None and time.time() < end:
                try: e = g.events.get(timeout=1)
                except queue.Empty:
                    if q.poll() is not None: break # some versions of netcoredbg don't report the end of the program
            if e is None and q.poll() is None: state = "HANG"; break
            if e is None or e["event"] != "stopped": break
            stops += 1; thread = e["body"].get("threadId"); stack = g.request("stackTrace", threadId=thread, startFrame=0, levels=200)["stackFrames"] or [{}]
            own = [str(f.get("line")) + (":" + str(f.get("column")) if f is stack[0] else "") if os.path.basename((f.get("source") or {}).get("path") or "") == "p.cs" else "other" for f in stack]
            callers = " ".join(x for x in own[1:] if x != "other"); TOP.setdefault((name, label), []).append(stack[0].get("name"))
            trace.append(f"{e['body']['reason']} {own[0]}" + (f" called from {callers}" if callers else "") + (f" after {last}" if last else "")); last = None
            if variables and own[0] != "other":
                values = {}
                for c in g.request("scopes", frameId=stack[0]["id"])["scopes"]:
                    if c.get("variablesReference"):
                        for v in g.request("variables", variablesReference=c["variablesReference"])["variables"]: values[v["name"]] = v["value"]
                trace[-1] += " {" + ", ".join(f"{n}={v}" for n, v in sorted(values.items())) + "}"
            if stops == max_stops or once and stops == 1: g.request("setBreakpoints", source={"path": source}, breakpoints=[])
            step = choose(stops) if stops < max_stops else None
            if step:
                last = step
                try: g.request(last, threadId=thread)
                except Exception as x:
                    if "Failed command" not in str(x): raise
                    trace.append(f"{last} refused"); g.request("continue", threadId=thread)
            else: g.request("continue", threadId=thread)
        trace.append(f"exit code {q.wait(60)}")
    except Exception as x: state = f"{type(x).__name__}: {x}, exit code of the program: {q.poll()}"
    finally:
        if q.poll() is None: q.kill()
        if g: g.p.kill()
    if state == "ok" and not stops: state = "no stops, nothing was tested"
    (d / f"{label}.trace").write_text("\n".join(trace), encoding="utf-8"); return state, trace

def repeat(run): # a debugger that did not attach is not a result
    for _ in range(4):
        r = run()
        if not re.search("configurationDone|attach|no stops", r[0]): break
        time.sleep(2)
    return r

def prepare(f, optimize):
    n = f.stem + ("-optimized" if optimize == "+" else "-plain"); (WORK / n).mkdir(exist_ok=True); shutil.copy(f, WORK / n / "p.cs"); compile(WORK / n / "p.dll", WORK / n / "p.cs", "-optimize" + optimize); return n

# Builds the debugger in stepdbg/ for a released .NET, which must have the same architecture as the program
def small_debugger(dotnet):
    dotnet = pathlib.Path(dotnet).resolve(); framework = max(dotnet.glob("shared/Microsoft.NETCore.App/*"), key=lambda f: [int(x) for x in re.findall(r"\d+", f.name)[:3]])
    if WINDOWS:
        image = (framework / "coreclr.dll").read_bytes()[:4096]; at = int.from_bytes(image[60:64], "little") + 4
        rid = {0x14c: "win-x86", 0x8664: "win-x64", 0xaa64: "win-arm64"}[int.from_bytes(image[at:at + 2], "little")]
    else: rid = "linux-arm64" if platform.machine() == "aarch64" else "linux-x64"
    out = WORK / "stepdbg"; out.mkdir(exist_ok=True); shim = "dbgshim.dll" if WINDOWS else "libdbgshim.so"
    for package, version, file in (("clrdebug", "0.4.2", "lib/net8.0/ClrDebug.dll"), (f"microsoft.diagnostics.dbgshim.{rid}", "10.0.750501", f"runtimes/{rid}/native/{shim}")):
        with urllib.request.urlopen(f"https://api.nuget.org/v3-flatcontainer/{package}/{version}/{package}.{version}.nupkg") as r, zipfile.ZipFile(io.BytesIO(r.read())) as z:
            (out / file.split("/")[-1]).write_bytes(z.read(file))
    global REFS
    refs, REFS = REFS, [f for f in framework.glob("*.dll") if f.name.startswith("System.") and ".Native" not in f.name] + [out / "ClrDebug.dll"]
    compile(out / "stepdbg.dll", HERE / "stepdbg" / "stepdbg.cs"); REFS = refs
    (out / "stepdbg.runtimeconfig.json").write_text(json.dumps({"runtimeOptions": {"framework": {"name": "Microsoft.NETCore.App", "version": framework.name}}}))
    return [str(dotnet / ("dotnet" + EXE)), "exec", str(out / "stepdbg.dll")]

DEBUGGER = small_debugger(a.stepdbg) if a.stepdbg else [a.netcoredbg, "--interpreter=vscode"]
(WORK / "host.cs").write_text(HOST, encoding="utf-8"); compile(WORK / "host.dll", WORK / "host.cs", "-optimize+")
if a.framework: (WORK / "host.runtimeconfig.json").write_text(json.dumps({"runtimeOptions": {"framework": {"name": "Microsoft.NETCore.App", "version": FRAMEWORK.name}, "rollForward": "Disable"}}))
bad = untested = 0; begin = time.time()

# One step from a breakpoint. The stop must be the one in expected.json, which comes from Linux x64 with the fix. A step out that is still in the
# method is fault 89. The debugger in stepdbg also tells for which handlers it gets no frame: there the address from the runtime does not fit.
def place(x):
    name, line, step = x; label = f"{step}-{line}"; state, trace = repeat(lambda: session(name, label, "early", [line], lambda stop: step if stop == 1 else None, once=True))
    head = f"{name}, breakpoint in line {line}, {step}"; key = f"{name} {line} {step}"
    if state != "ok" or len(trace) < 2: return None, f"NOT TESTED {head}: {state} {trace}"
    RESULTS[key] = trace[1]; text = f"{head}: {trace[0]} -> {trace[1]}"; top = TOP[name, label]
    events = [l for l in (WORK / name / f"{label}.log").read_text(encoding="utf-8").split("\n") if '"event": "handler"' in l]
    if step == "stepOut": NO_FRAME.update(f"{name} {i}" for i, l in enumerate(events, 1) if '{"frame": null}' in l)
    if a.record or EXPECTED.get(key) == trace[1]: return False, "right    " + text
    return True, f"{'FAULT 89' if step == 'stepOut' and len(top) > 1 and top[0] == top[1] else 'OTHER   '} {text}, expected: {EXPECTED.get(key)}"
def random_steps(x):
    name, when, seed = x; code = [i for i, l in enumerate(open(WORK / name / "p.cs", encoding="utf-8"), 1) if ";" in l and "static" not in l and "using" not in l]
    def run():
        rnd = random.Random(seed); lines = sorted(rnd.sample(code, min(40, len(code))))
        return session(name, f"random-{when}-{seed}", when, lines, lambda stop: rnd.choice(["next", "next", "stepIn", "stepOut"]) if rnd.random() < .6 else None)
    state, trace = repeat(run); head = f"{name} {when} seed {seed}: {len(trace)} stops"
    if re.search("configurationDone|attach|no stops", state): return None, f"NOT TESTED {head}: {state}"
    return state != "ok", f"{'done' if state == 'ok' else 'BAD'} {head}" + ("" if state == "ok" else f", {state}")

def case(x):
    name, line, steps = x
    state, trace = repeat(lambda: session(name, f"case-{line}-{'-'.join(steps)}", "early", [line], lambda stop: steps[stop - 1] if stop <= len(steps) else "next", 12, variables=True))
    head = f"{name}, breakpoint in line {line}, {' '.join(steps)}: {len(trace)} stops"
    if re.search("configurationDone|attach|no stops", state): return None, f"NOT TESTED {head}: {state}"
    return state != "ok", f"{'done' if state == 'ok' else 'BAD'} {head}" + ("" if state == "ok" else f", {state}")

NO_FRAME = set(); RESULTS = {}; EXPECTED = json.loads((HERE / "expected.json").read_text(encoding="utf-8")) if (HERE / "expected.json").exists() and not a.record else {}
outs = [(n, i, s) for f in sorted((HERE / "programs").glob("*.cs")) for n in [prepare(f, "-")] for i, l in enumerate(open(f, encoding="utf-8"), 1) if "// breakpoint" in l or "//BP" in l
        for s in a.steps.split(",") if not (a.stepdbg and s == "stepOut" and "//BP async" in l)] # netcoredbg follows a step out of an async method itself
names = [prepare(f, o) for f in sorted((HERE / "random").glob("*.cs")) for o in "-+" if a.seeds]
work = [(n, w, int(s)) for s in a.seeds.split(",") if s for n in names for w in (("early", "late") if n.endswith("-plain") else ("early",))]
cases = [(prepare(HERE / "cases" / (n + ".cs"), "-"), int(l), s.split(",")) for n, l, s in (x.split() for x in (HERE / "cases/cases.txt").read_text().splitlines() if x)]
with ThreadPoolExecutor(a.jobs) as pool:
    for f, xs in ((place, outs), (case, cases), (random_steps, work)):
        for b, text in pool.map(f, xs): bad += b is True; untested += b is None; print(text, flush=True)
if a.record: (HERE / "expected.json").write_text(json.dumps(RESULTS, indent=0), encoding="utf-8")
if NO_FRAME: print("Exception handlers without a frame (program and number):", ", ".join(sorted(NO_FRAME)))
# Without a debugger: exceptions of generic types, with checks in the program
for f in sorted((HERE / "run").glob("*.cs")):
    d = WORK / f.stem; d.mkdir(exist_ok=True)
    for o in "-+":
        compile(d / "p.dll", f, "-optimize" + o)
        for m in ("1", "3") if a.interpreter else ("0",):
            r = subprocess.run([*RUN, str(d / "p.dll")], env={**CLEAN, "DOTNET_InterpMode": m, "DOTNET_NoGuiOnAssert": "1", "DOTNET_DbgEnableMiniDump": "0"}, capture_output=True, text=True, errors="replace", timeout=300)
            wrong = r.returncode != 100; bad += wrong; ok = len(re.findall("(?m)^right", r.stdout)); (d / f"run{o}{m}.log").write_text(r.stdout + r.stderr, encoding="utf-8")
            print(f"{'BAD     ' if wrong else 'right   '} {f.stem} -optimize{o} InterpMode={m}: exit code {r.returncode}, {ok} checks right")
if a.interpreter: print(f"interpreter loaded in {len(INTERPRETED)} sessions")
elif INTERPRETED: print("unexpected: interpreter loaded")
print(f"{len(outs)} steps, {len(cases)} cases, {len(work)} random sessions, {bad} bad, {untested} not tested, {time.time() - begin:.0f} s"); sys.exit(1 if bad else 2 if untested else 0)
