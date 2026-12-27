"""Checks fault 89: a step out must not stop in a catch or filter of the method that is left. Native code only, no interpreter needed.

python stepcheck.py --root <Core_Root>            --netcoredbg <exe> --sdk <.dotnet of the repository> --work <folder>
python stepcheck.py --framework <shared/Microsoft.NETCore.App/x.y.z> --netcoredbg <exe> --sdk <...> --work <folder>
python stepcheck.py --diff <folder before> <folder after>

Runs the programs in programs/ with the lines that are named there, and the ones in random/ with random breakpoints and steps (fixed seeds). --framework
takes a released .NET, whose dotnet executable is three folders higher. Needs only Python 3 and netcoredbg (https://github.com/Samsung/netcoredbg/releases).
The runtime needs the mscordbi and mscordaccore of its own build beside it. --diff compares the random stops of two runs."""
import argparse, json, os, pathlib, queue, random, re, shutil, subprocess, sys, threading, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
p.add_argument("--root"); p.add_argument("--framework"); p.add_argument("--netcoredbg"); p.add_argument("--sdk"); p.add_argument("--work", default="stepcheck-work")
p.add_argument("--seeds", default="1,2"); p.add_argument("--jobs", type=int, default=2); p.add_argument("--diff", nargs=2)
a = p.parse_args(); WINDOWS = os.name == "nt"; HERE = pathlib.Path(__file__).resolve().parent; WORK = pathlib.Path(a.work).resolve()

if a.diff:
    x, y = (pathlib.Path(d) for d in a.diff); names = sorted({f.relative_to(d).as_posix() for d in (x, y) for f in d.glob("*/random-*.trace")}); bad = 0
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
        s.log = open(log, "w", encoding="utf-8"); s.p = subprocess.Popen([a.netcoredbg, "--interpreter=vscode"], stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.DEVNULL, env=CLEAN)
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

def session(name, label, when, lines, choose, max_stops=60):
    """One run under the debugger: state and trace of the stops. choose(stop) names the next step or None for continue."""
    d = WORK / name; source = str(d / "p.cs"); env = {**CLEAN, "DOTNET_DbgEnableMiniDump": "0"}
    if a.root: env.update(CORE_LIBRARIES=str(FRAMEWORK) + os.pathsep + str(d), CORE_ROOT=str(FRAMEWORK))
    q = subprocess.Popen([*RUN, str(WORK / "host.dll"), str(d / "p.dll"), when], env=env, cwd=d, stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
    ready = threading.Event(); trace = []; stops = 0; last = None; state = "ok"; g = None
    def reader():
        for l in q.stdout:
            if l.startswith(b"READY"): ready.set()
        ready.set()
    threading.Thread(target=reader, daemon=True).start(); ready.wait(120); lines = [{"line": l} for l in lines]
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
            callers = " ".join(x for x in own[1:] if x != "other")
            trace.append(f"{e['body']['reason']} {own[0]}" + (f" called from {callers}" if callers else "") + (f" after {last}" if last else "")); last = None
            if stops == max_stops: g.request("setBreakpoints", source={"path": source}, breakpoints=[])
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

(WORK / "host.cs").write_text(HOST, encoding="utf-8"); compile(WORK / "host.dll", WORK / "host.cs", "-optimize+")
if a.framework: (WORK / "host.runtimeconfig.json").write_text(json.dumps({"runtimeOptions": {"framework": {"name": "Microsoft.NETCore.App", "version": FRAMEWORK.name}, "rollForward": "Disable"}}))
bad = untested = 0; begin = time.time()

# The step out: the stop after the breakpoint must have fewer frames of the program than the breakpoint
def step_out(x):
    name, line = x; state, trace = repeat(lambda: session(name, f"out-{line}", "early", [line], lambda stop: "stepOut" if stop == 1 else None))
    head = f"{name}, breakpoint in line {line}, step out"
    if state != "ok" or len(trace) < 2: return None, f"NOT TESTED {head}: {state} {trace}"
    depth = [len(t.split(" called from ")[1].split(" after ")[0].split()) if " called from " in t else 0 for t in trace[:2]]; fault = depth[1] >= depth[0]
    return fault, f"{'FAULT 89' if fault else 'right   '} {head}: {trace[0]} -> {trace[1]}"
def random_steps(x):
    name, when, seed = x; code = [i for i, l in enumerate(open(WORK / name / "p.cs", encoding="utf-8"), 1) if ";" in l and "static" not in l and "using" not in l]
    def run():
        rnd = random.Random(seed); lines = sorted(rnd.sample(code, min(40, len(code))))
        return session(name, f"random-{when}-{seed}", when, lines, lambda stop: rnd.choice(["next", "next", "stepIn", "stepOut"]) if rnd.random() < .6 else None)
    state, trace = repeat(run); head = f"{name} {when} seed {seed}: {len(trace)} stops"
    if re.search("configurationDone|attach|no stops", state): return None, f"NOT TESTED {head}: {state}"
    return state != "ok", f"{'done' if state == 'ok' else 'BAD'} {head}" + ("" if state == "ok" else f", {state}")

outs = [(prepare(f, "-"), n) for f in sorted((HERE / "programs").glob("*.cs")) for n, l in enumerate(open(f, encoding="utf-8"), 1) if "// breakpoint" in l]
names = [prepare(f, o) for f in sorted((HERE / "random").glob("*.cs")) for o in "-+" if a.seeds]
work = [(n, w, int(s)) for s in a.seeds.split(",") if s for n in names for w in (("early", "late") if n.endswith("-plain") else ("early",))]
with ThreadPoolExecutor(a.jobs) as pool:
    for f, xs in ((step_out, outs), (random_steps, work)):
        for b, text in pool.map(f, xs): bad += b is True; untested += b is None; print(text, flush=True)
print(f"{len(outs)} step outs, {len(work)} random sessions, {bad} bad, {untested} not tested, {time.time() - begin:.0f} s"); sys.exit(1 if bad else 2 if untested else 0)
