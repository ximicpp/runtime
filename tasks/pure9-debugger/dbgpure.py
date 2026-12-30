"""Compares the stops of a debugger in interpreted code (RyuJIT as the only compiler of the interpreter) with those in code of the native JIT.

python dbgpure.py --root <Core_Root> --netcoredbg <executable> --sdk <.dotnet of the repository> [--seeds 1,2,3] [--only <regex>] [--jobs n] [--work <folder>] [--values]

Needs only Python 3 and netcoredbg (https://github.com/Samsung/netcoredbg/releases: Linux x64 and Arm64, Windows x64, macOS). The Core_Root must be a Checked or Release
build with FEATURE_JIT_AS_INTERP_BACKEND, or one with both compilers. It has to contain mscordbi and mscordaccore of the same build.
Every program in programs/ is compiled with and without C# optimizations. The script sets breakpoints on random lines and continues or steps (into, over, out)
at random. "early": the program is loaded while the debugger is attached. "late": it has run once before (only without C# optimizations: netcoredbg does not stop
in optimized code that existed before it was attached). Exit code 1: a crash, a hang, or a stop at another place than with the native JIT.
2: the debugger could not attach in some sessions; run again with fewer --jobs.
--values: stops at every line of the programs in values/ and compares all variables with their fields, too. Made by generators/valgen.py (many types, assignment before
a return) and valgen2.py (neighbouring statements), one statement per line. A session takes 15 to 40 seconds. tdiff.py shows only the variables that differ."""
import argparse, glob, json, os, pathlib, queue, random, re, shutil, signal, subprocess, sys, tempfile, threading, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
p.add_argument("--root", required=True); p.add_argument("--netcoredbg", required=True); p.add_argument("--sdk", required=True)
p.add_argument("--seeds", default="1,2,3"); p.add_argument("--only", default=""); p.add_argument("--jobs", type=int, default=2); p.add_argument("--work", default="dbgpure-work")
p.add_argument("--values", action="store_true", help="stop at every line of the programs in values/ and compare all variables too"); a = p.parse_args()
WINDOWS = os.name == "nt"; HERE = pathlib.Path(__file__).resolve().parent; ROOT = pathlib.Path(a.root).resolve(); WORK = pathlib.Path(a.work).resolve(); WORK.mkdir(exist_ok=True)
CORERUN = ROOT / ("corerun.exe" if WINDOWS else "corerun"); DOTNET = pathlib.Path(a.sdk).resolve() / ("dotnet.exe" if WINDOWS else "dotnet")
CSC = sorted(pathlib.Path(a.sdk).resolve().glob("sdk/*/Roslyn/bincore/csc.dll"))[-1]
REFS = sorted(pathlib.Path(a.sdk).resolve().glob("packs/Microsoft.NETCore.App.Ref/*/ref/net*"))[-1]
CLEAN = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
MODES = {"jit": {}, "pure": {"DOTNET_InterpMode": "1", "DOTNET_InterpOneCompiler": "2", "DOTNET_InterpTieredCompilation": "1", "DOTNET_InterpTieringThreshold": "1000000"}}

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
    rsp = out.with_suffix(".rsp"); rsp.write_text("\n".join(f'-r:"{f}"' for f in sorted(REFS.glob("*.dll"))), encoding="utf-8")
    r = subprocess.run([str(DOTNET), "exec", str(CSC), "-noconfig", "-nologo", "-nostdlib", "-debug:portable", "-unsafe", "-langversion:preview", "-nowarn:CS0162,CS0168,CS0219,CS8632,CS1701",
                        "-t:exe", f"-out:{out}", f"@{rsp}", *options, str(source)], capture_output=True, text=True)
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

def values(g, frame, reference=0, depth=0):
    """All variables of the first frame with the fields of the structs"""
    if not depth:
        scopes = g.request("scopes", frameId=frame["id"])["scopes"]; return " ".join(values(g, frame, s["variablesReference"], 1) for s in scopes if s["variablesReference"])
    return ", ".join(v["name"] + "=" + ("(" + values(g, frame, v["variablesReference"], depth + 1) + ")" if v.get("variablesReference") and depth < 4 else str(v["value"]))
                     for v in g.request("variables", variablesReference=reference)["variables"] if v["name"] != "Static members")

def session(name, mode, when, seed, max_stops=60, count=40):
    """One run under the debugger: state, trace of the stops, output of the program"""
    d = WORK / name; dll = d / "p.dll"; source = str(d / "p.cs"); rnd = random.Random(seed); label = f"{mode}-{when}-{seed}"
    env = {**CLEAN, **MODES[mode], "CORE_LIBRARIES": str(ROOT) + os.pathsep + str(d), "CORE_ROOT": str(ROOT), "DOTNET_DbgEnableMiniDump": "0"}
    q = subprocess.Popen([str(CORERUN), str(WORK / "host.dll"), str(dll), when], env=env, cwd=d, stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
    out = []; ready = threading.Event(); trace = []; stops = 0; last = None; state = "ok"; g = None
    def reader():
        for l in q.stdout:
            out.append(l.decode(errors="replace").replace("\r\n", "\n"))
            if l.startswith(b"READY"): ready.set()
        ready.set()
    t = threading.Thread(target=reader, daemon=True); t.start(); ready.wait(120)
    code = [i for i, l in enumerate(open(source, encoding="utf-8"), 1) if ";" in l and "static" not in l and "using" not in l]; lines = [{"line": l} for l in sorted(rnd.sample(code, len(code) if a.values else min(count, len(code))))]
    try:
        g = Debugger(d / f"{label}.log")
        g.request("initialize", clientID="t", adapterID="coreclr", linesStartAt1=True, columnsStartAt1=True, pathFormat="path"); g.request("launch", program="unused", justMyCode=False)
        g.request("attach", processId=q.pid, justMyCode=False, enableStepFiltering=False); g.request("setBreakpoints", source={"path": source}, breakpoints=lines); g.request("configurationDone"); time.sleep(1.5)
        g.request("setBreakpoints", source={"path": source}, breakpoints=[]); g.request("setBreakpoints", source={"path": source}, breakpoints=lines)
        q.stdin.write(b"\n"); q.stdin.flush()
        while True:
            try: e = g.events.get(timeout=90)
            except queue.Empty: state = "HANG"; break
            if e["event"] != "stopped": break
            stops += 1; thread = e["body"].get("threadId"); stack = g.request("stackTrace", threadId=thread, startFrame=0, levels=200)["stackFrames"] or [{}]
            own = [str(f.get("line")) + (":" + str(f.get("column")) if f is stack[0] else "") if os.path.basename((f.get("source") or {}).get("path") or "") == "p.cs" else "other" for f in stack]
            callers = " ".join(x for x in own[1:] if x != "other") # the whole call stack, without the code of the framework
            trace.append(f"{e['body']['reason']} {own[0]}" + (f" called from {callers}" if callers else "") + (f" after {last}" if last else "")); last = None
            if a.values: trace[-1] = trace[-1].split(" called from")[0] + " " + values(g, stack[0]); g.request("continue", threadId=thread); continue
            if stops == max_stops: g.request("setBreakpoints", source={"path": source}, breakpoints=[])
            if stops < max_stops and rnd.random() < .6:
                last = rnd.choice(["next", "next", "stepIn", "stepOut"])
                try: g.request(last, threadId=thread)
                except Exception as x:
                    if "Failed command" not in str(x): raise
                    trace.append(f"{last} refused"); g.request("continue", threadId=thread)
            else: g.request("continue", threadId=thread)
        rc = q.wait(60); t.join(10); out.append(f"exit code {rc}")
    except Exception as x: state = f"{type(x).__name__}: {x}, exit code of the program: {q.poll()}"
    finally:
        if q.poll() is None: q.kill()
        if g: g.p.kill()
    if state == "ok" and not stops: state = "no stops, nothing was tested"
    (d / f"{label}.trace").write_text("\n".join(trace), encoding="utf-8"); return state, trace, "".join(out)

compile(WORK / "host.dll", (WORK / "host.cs").write_text(HOST, encoding="utf-8") and WORK / "host.cs", "-optimize+")
names = []
for f in sorted((HERE / ("values" if a.values else "programs")).glob("*.cs")):
    if not re.search(a.only, f.stem): continue
    for o in "-+":
        n = f.stem + ("-optimized" if o == "+" else "-plain"); (WORK / n).mkdir(exist_ok=True); shutil.copy(f, WORK / n / "p.cs"); compile(WORK / n / "p.dll", WORK / n / "p.cs", "-optimize" + o); names.append(n)

def compare(x):
    name, when, seed = x; r = {m: session(name, m, when, seed) for m in MODES}
    for m in MODES: # a debugger that did not attach is not a result
        for _ in range(3):
            if re.search("configurationDone|attach", r[m][0]): time.sleep(2); r[m] = session(name, m, when, seed)
    (s1, t1, o1), (s2, t2, o2) = r["jit"], r["pure"]; head = f"{name} {when} seed {seed}: {len(t1)} and {len(t2)} stops"
    for m in MODES:
        if re.search("configurationDone|attach", r[m][0]): return None, f"NOT TESTED {head}, {m}: {r[m][0]}"
    if s2 != "ok": return s1 != s2, f"{'BAD ' if s1 != s2 else 'JIT TOO '}{head}, {s2} (JIT: {s1})"
    if s1 != "ok": return False, f"JIT FAILS {head}, {s1}"
    i = next((i for i, (u, v) in enumerate(zip(t1, t2)) if u != v), None if len(t1) == len(t2) else min(len(t1), len(t2)))
    place = lambda t: [re.sub("^(step|breakpoint) ", "", x) for x in t] # where a step ends on a breakpoint, the debugger names one of the two reasons
    if i is not None and place(t1) == place(t2): return False, f"same places {head}, stop {i + 1} has another reason: JIT {t1[i]}, pure {t2[i]}"
    if i is not None: return True, f"DIFFERENT {head}, stop {i + 1}: JIT {t1[i - 1:i + 1] if i else t1[:1]}, pure {t2[i - 1:i + 1] if i else t2[:1]}"
    return False, f"same {head}" + ("" if o1 == o2 else ", the output of the program differs")

work = [(n, w, int(s)) for s in a.seeds.split(",") for n in names for w in (("early", "late") if n.endswith("-plain") else ("early",))]; begin = time.time(); bad = untested = 0
with ThreadPoolExecutor(a.jobs) as pool:
    for b, text in pool.map(compare, work): bad += b is True; untested += b is None; print(text, flush=True)
if not work: sys.exit("no program matches --only, nothing was tested")
print(f"{len(work)} sessions, {bad} bad, {untested} not tested, {time.time() - begin:.0f} s"); sys.exit(1 if bad else 2 if untested else 0)
