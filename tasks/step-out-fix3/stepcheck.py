"""Checks fault 89: a step out must not stop in a catch, finally or filter of the method that is left. Native code only, no interpreter needed.

python stepcheck.py --root <Core_Root>            <debugger> --sdk <.dotnet of the repository> --work <folder>
python stepcheck.py --framework <shared/Microsoft.NETCore.App/x.y.z> <debugger> --sdk <...> --work <folder>
python stepcheck.py --diff <folder before> <folder after>

<debugger> is --netcoredbg <exe> (https://github.com/Samsung/netcoredbg/releases) or --stepdbg <folder of a released .NET>. The second one builds the
small debugger in stepdbg/ with two packages from nuget.org. That .NET must have the architecture of the program, for example x86.

Takes one step from each marked line of programs/ and compares the stop with expected.json. StackPointerMoves.cs also runs precompiled, with crossgen2. Then runs the programs in random/ with random breakpoints and
steps (fixed seeds). --framework takes a released .NET, whose dotnet executable is three folders higher. The runtime needs the mscordbi and mscordaccore of
its own build beside it. --diff compares the random stops of two runs."""
import argparse, io, json, os, pathlib, platform, queue, random, re, shutil, subprocess, sys, threading, time, urllib.request, zipfile
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
p.add_argument("--root"); p.add_argument("--framework"); p.add_argument("--netcoredbg"); p.add_argument("--stepdbg", metavar="DOTNET"); p.add_argument("--sdk"); p.add_argument("--work", default="stepcheck-work")
p.add_argument("--seeds", default="1,2"); p.add_argument("--jobs", type=int, default=2); p.add_argument("--diff", nargs=2)
p.add_argument("--crossgen2", help="default: crossgen2 of the Core_Root"); p.add_argument("--only", help="only this file of programs/"); p.add_argument("--steps", default="stepOut,next,stepIn"); p.add_argument("--record", action="store_true", help="write expected.json")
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
        s.log = open(log, "w", encoding="utf-8"); s.p = subprocess.Popen(DEBUGGER, stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.DEVNULL, env=CLEAN)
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

TOP = {}
def session(name, label, when, lines, choose, max_stops=60, once=False):
    """One run under the debugger: state and trace of the stops. choose(stop) names the next step or None for continue."""
    d = WORK / name; source = str(d / "p.cs"); env = {**CLEAN, "DOTNET_DbgEnableMiniDump": "0"}
    if name.endswith("-precompiled"): (d / f"{label}.jit").unlink(missing_ok=True); env.update(DOTNET_JitStdOutFile=str(d / f"{label}.jit"), DOTNET_JitDisasmSummary="1")
    if a.root: env.update(CORE_LIBRARIES=str(FRAMEWORK) + os.pathsep + str(d), CORE_ROOT=str(FRAMEWORK))
    q = subprocess.Popen([*RUN, str(WORK / "host.dll"), str(d / "p.dll"), when], env=env, cwd=d, stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
    ready = threading.Event(); trace = []; stops = 0; last = None; state = "ok"; g = None
    def reader():
        for l in q.stdout:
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

def architecture():
    if not WINDOWS: return "arm64" if platform.machine() == "aarch64" else "x64"
    image = (FRAMEWORK / "coreclr.dll").read_bytes()[:4096]; at = int.from_bytes(image[60:64], "little") + 4
    return {0x14c: "x86", 0x8664: "x64", 0xaa64: "arm64"}[int.from_bytes(image[at:at + 2], "little")]

# The same program, optimized and precompiled. The JIT only compiles the methods that do nothing but throw.
def precompile(f):
    n = f.stem + "-precompiled"; d = WORK / n; (d / "il").mkdir(parents=True, exist_ok=True); shutil.copy(f, d / "p.cs"); compile(d / "il" / "p.dll", d / "p.cs", "-optimize+"); shutil.copy(d / "il" / "p.pdb", d / "p.pdb")
    r = subprocess.run([str(CROSSGEN2), str(d / "il" / "p.dll"), "-o", str(d / "p.dll"), "-r", str(FRAMEWORK / "*.dll"), "--targetos", "windows" if WINDOWS else "linux", "--targetarch", architecture(), "-O"], capture_output=True, text=True)
    if r.returncode: sys.exit(f"crossgen2 failed:\n{r.stdout[:1000]}{r.stderr[:1000]}")
    return n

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
    name, line, step = x; label = f"{step}-{line}"; pre = name.endswith("-precompiled"); state, trace = repeat(lambda: session(name, label, "early", [line], lambda stop: step if stop == 1 else None, once=True))
    head = f"{name}, breakpoint in line {line}, {step}"; key = f"{name} {line} {step}"
    if pre and re.search(r"compiled P:(?!Throw)", (WORK / name / f"{label}.jit").read_text(encoding="utf-8") if (WORK / name / f"{label}.jit").exists() else "compiled P:"): state = "the JIT compiled methods of the program, so this is no test of precompiled code"
    if state != "ok" or len(trace) < 2: return None, f"NOT TESTED {head}: {state} {trace}"
    RESULTS[key] = trace[1]; text = f"{head}: {trace[0]} -> {trace[1]}"; top = TOP[name, label]
    events = [l for l in (WORK / name / f"{label}.log").read_text(encoding="utf-8").split("\n") if '"event": "handler"' in l]
    if step == "stepOut": NO_FRAME.update(f"{name} {i}" for i, l in enumerate(events, 1) if '{"frame": null}' in l)
    # The lines of the callers of optimized code depend on the platform
    short = (lambda t: re.sub(r":\d+( called from [\d ]+)?", "", t or "")) if pre else (lambda t: t)
    if a.record or short(EXPECTED.get(key)) == short(trace[1]): return False, "right    " + text
    return True, f"{'FAULT 89' if step == 'stepOut' and len(top) > 1 and top[0] == top[1] else 'OTHER   '} {text}, expected: {EXPECTED.get(key)}"
def random_steps(x):
    name, when, seed = x; code = [i for i, l in enumerate(open(WORK / name / "p.cs", encoding="utf-8"), 1) if ";" in l and "static" not in l and "using" not in l]
    def run():
        rnd = random.Random(seed); lines = sorted(rnd.sample(code, min(40, len(code))))
        return session(name, f"random-{when}-{seed}", when, lines, lambda stop: rnd.choice(["next", "next", "stepIn", "stepOut"]) if rnd.random() < .6 else None)
    state, trace = repeat(run); head = f"{name} {when} seed {seed}: {len(trace)} stops"
    if re.search("configurationDone|attach|no stops", state): return None, f"NOT TESTED {head}: {state}"
    return state != "ok", f"{'done' if state == 'ok' else 'BAD'} {head}" + ("" if state == "ok" else f", {state}")

NO_FRAME = set(); RESULTS = {}; EXPECTED = json.loads((HERE / "expected.json").read_text(encoding="utf-8")) if (HERE / "expected.json").exists() and not a.record else {}
CROSSGEN2 = pathlib.Path(a.crossgen2) if a.crossgen2 else FRAMEWORK / "crossgen2" / ("crossgen2" + EXE)
if not CROSSGEN2.is_file(): print(f"NO TEST of precompiled code: there is no {CROSSGEN2}")
outs = [(n, i, s) for f in sorted((HERE / "programs").glob("*.cs")) if a.only in (None, f.stem) for n in [prepare(f, "-")] + ([precompile(f)] if f.stem == "StackPointerMoves" and CROSSGEN2.is_file() else []) for i, l in enumerate(open(f, encoding="utf-8"), 1) if "// breakpoint" in l or "//BP" in l
        for s in a.steps.split(",") if not (a.stepdbg and s == "stepOut" and "//BP async" in l) and not (n.endswith("-precompiled") and "precompiled too" not in l)] # netcoredbg follows a step out of an async method itself
names = [prepare(f, o) for f in sorted((HERE / "random").glob("*.cs")) for o in "-+" if a.seeds]
work = [(n, w, int(s)) for s in a.seeds.split(",") if s for n in names for w in (("early", "late") if n.endswith("-plain") else ("early",))]
with ThreadPoolExecutor(a.jobs) as pool:
    for f, xs in ((place, outs), (random_steps, work)):
        for b, text in pool.map(f, xs): bad += b is True; untested += b is None; print(text, flush=True)
if a.record: (HERE / "expected.json").write_text(json.dumps(RESULTS, indent=0), encoding="utf-8")
if NO_FRAME: print("Exception handlers without a frame (program and number):", ", ".join(sorted(NO_FRAME)))
print(f"{len(outs)} steps, {len(work)} random sessions, {bad} bad, {untested} not tested, {time.time() - begin:.0f} s"); sys.exit(1 if bad else 2 if untested else 0)
