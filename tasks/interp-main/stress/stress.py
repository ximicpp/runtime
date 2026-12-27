#!/usr/bin/env python3
"""Stress tests for the interpreter with the optimizer (r4.6). Needs only Python 3.8+ and a Core_Root. Exit code 0 = passed, 1 = failed, 2 = wrong use.

  stress.py programs   --core-root DIR [--count 2000] [--first 0] [--kinds gen5,ref] [--modes J,A,B] [--gcstress] [--jobs N]
  stress.py callbounds --core-root DIR [--count 400] [--first 0] [--modes J,A,B,XA,XM] [--jobs N]
  stress.py tailcalls  --core-root DIR [--count 400] [--first 0] [--modes J,A,B,XA,XM] [--jobs N]
  stress.py unload     --core-root DIR [--rounds 1000] [--modes A,B]
  stress.py soak       --core-root DIR [--minutes 240] [--modes A]
  common: --out DIR (logs, default ./stress-out), --native DIR (own build of the native libraries, else the ready-made ones of this system), --timeout SECONDS

Modes: J plain JIT, C interpreter without optimizer, A optimized at the first call, B optimized in the background, D = A with the framework interpreted too (InterpMode=3),
XA/XM only one of the two DLLs interpreted (callbounds), M = A with the optimizer's optimizations off (Checked only), S/T = A/B with GCStress=3 (only useful with a Checked runtime, slow).
programs: exit code and output of every mode must equal mode J. callbounds: the programs check themselves; J shows whether a fault is one of the official code.
"""
import argparse, concurrent.futures as cf, os, platform, re, shutil, subprocess, sys, tempfile, threading, time
HERE = os.path.dirname(os.path.abspath(__file__))
ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
ap.add_argument("what", choices=["programs", "callbounds", "tailcalls", "unload", "soak"]); ap.add_argument("--core-root", required=True); ap.add_argument("--count", type=int); ap.add_argument("--first", type=int, default=0)
ap.add_argument("--kinds"); ap.add_argument("--modes"); ap.add_argument("--gcstress", action="store_true"); ap.add_argument("--jobs", type=int, default=os.cpu_count() or 4); ap.add_argument("--rounds", type=int, default=1000); ap.add_argument("--minutes", type=float, default=240)
ap.add_argument("--out", default="stress-out"); ap.add_argument("--native"); ap.add_argument("--timeout", type=float, default=600); ap.add_argument("--repeat", type=int, default=1, help="callbounds: rounds inside one program = 3 * repeat")
o = ap.parse_args(); CR = os.path.abspath(o.core_root); WIN = os.name == "nt"; EXE = os.path.join(CR, "corerun.exe" if WIN else "corerun")
if not os.path.exists(EXE): print("no corerun in", CR); sys.exit(2)
if not WIN and not os.access(EXE, os.X_OK): os.chmod(EXE, 0o755)
m_ = platform.machine().lower(); RID = ("win" if WIN else "osx" if sys.platform == "darwin" else "linux") + ("-arm64" if m_ in ("arm64", "aarch64") else "-x64")
if WIN and "ARM64" in (os.environ.get("PROCESSOR_ARCHITEW6432", ""), os.environ.get("PROCESSOR_ARCHITECTURE", "")): RID = "win-arm64"
NAT = o.native or os.path.join(HERE, "native", RID); LIB = (lambda n: n + ".dll") if WIN else (lambda n: "lib" + n + (".dylib" if RID[0] == "o" else ".so"))
OUT = os.path.abspath(o.out); os.makedirs(OUT, exist_ok=True); log = open(os.path.join(OUT, o.what + ".log"), "a", encoding="utf-8"); lk = threading.Lock()
def say(*a):
    s = " ".join(str(x) for x in a)
    with lock_(): print(s, flush=True); log.write(s + "\n"); log.flush()
def lock_(): return lk
A = dict(InterpMode="1", InterpTieredCompilation="2", InterpTieringThreshold="1"); B = dict(InterpMode="1", InterpTieredCompilation="1", InterpTieringThreshold="2"); A0 = {k: v for k, v in A.items() if k != "InterpMode"}
M = {"J": dict(TieredCompilation="0", JITMinOpts="1"), "C": dict(InterpMode="1", InterpTieredCompilation="0"), "A": A, "B": B, "D": dict(A, InterpMode="3"), "M": dict(A, JITMinOptsName="*"), "S": dict(A, GCStress="3"), "T": dict(B, GCStress="3"), "XA": dict(A0, Interpreter="UseInterpA"), "XM": dict(A0, Interpreter="UseInterpM")}
E0 = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}; E0.update(DOTNET_DbgEnableMiniDump="0", CORE_ROOT=CR)
def env(m, d): e = dict(E0); e.update({"DOTNET_" + k: v for k, v in M[m].items()}); e.update({} if WIN else {"LD_LIBRARY_PATH": d, "DYLD_LIBRARY_PATH": d}); return e
def run(dll, args, m, timeout):
    d = os.path.dirname(dll); t = time.time()
    try: p = subprocess.run([EXE, dll, *args], cwd=d, env=env(m, d), stdout=subprocess.PIPE, stderr=subprocess.PIPE, timeout=timeout)
    except subprocess.TimeoutExpired as x: return "timeout", x.stdout or b"", x.stderr or b"", time.time() - t
    return p.returncode, p.stdout.replace(b"\r\n", b"\n"), p.stderr, time.time() - t
def short(b): return b.decode("utf-8", "replace").strip().replace("\n", " | ")[:300]
def keep(name, r):
    d = os.path.join(OUT, name); os.makedirs(d, exist_ok=True)
    for m, x in r.items(): open(os.path.join(d, m + ".out"), "wb").write(x[1]); open(os.path.join(d, m + ".err"), "wb").write(x[2])
def programs():
    modes = (o.modes or "J,A,B").split(","); modes = modes if modes[0] == "J" else ["J"] + modes
    if o.gcstress: modes += [m for m in ("S", "T") if m not in modes]
    L = [l.split() for l in open(os.path.join(HERE, "programs", "list.txt"))]; L = [x for x in L if not o.kinds or x[0] in o.kinds.split(",")]; L = L[o.first:][:o.count or 2000]; bad, ref = [], []; T = tempfile.mkdtemp(prefix="stress"); sums = {}
    def one(x):
        k, s, args = x[0], x[1], x[2:]; d = os.path.join(T, k + "-" + s); os.makedirs(d); shutil.copy(os.path.join(HERE, "programs", k, s + ".dll"), d + "/p.dll"); n = os.path.join(NAT, k + "-" + s, LIB("fz")); nd = o.native and os.path.join(o.native, k + "-" + s, LIB("fz"))
        if os.path.exists(nd or n): shutil.copy(nd or n, d)
        ms = [m for m in modes if k != "gen8" or m not in ("B", "C", "T")]  # known fault of the official interpreter without optimizer: 64-bit index of a struct array, 64-bit array length
        r = {m: run(os.path.join(d, "p.dll"), args, m, o.timeout) for m in ms}; j = r["J"]; b = [m for m in ms if m != "J" and (r[m][:2] != j[:2] or r[m][0] != 100)]
        if j[0] != 100: b = []; ref.append(k + "-" + s); say(k, s, "NOT USABLE: the plain JIT fails:", j[0], short(j[2] or j[1])); keep(k + "-" + s, r)
        if b: # a second try tells whether it always fails
            again = {m: [run(os.path.join(d, "p.dll"), args, m, o.timeout) for _ in range(3)] for m in b}; bad.append((k + "-" + s, b)); say(k, s, "FAILED", {m: (r[m][0], "again " + str(sum(y[:2] != j[:2] for y in again[m])) + "/3") for m in b}, short(r[b[0]][2])); keep(k + "-" + s, r)
        for m in r: sums[m] = sums.get(m, 0) + r[m][3]
        shutil.rmtree(d, ignore_errors=True)
    with cf.ThreadPoolExecutor(o.jobs) as ex:
        for i, _ in enumerate(ex.map(one, L), 1):
            if i % 100 == 0: say(time.strftime("%H:%M:%S"), i, "of", len(L), "programs, failed", len(bad))
    shutil.rmtree(T, ignore_errors=True); say(f"RESULT programs on {RID}: {len(L)} programs x {','.join(modes)}, failed {len(bad)} {bad[:30]}, not usable {len(ref)} {ref[:20]}, seconds per mode", {m: int(v) for m, v in sums.items()}); return bool(bad) or not L
def callbounds():
    modes = (o.modes or "J,A,B,XA,XM").split(","); d0 = os.path.join(HERE, "callbounds"); S = sorted(int(f[1:-4]) for f in os.listdir(d0) if re.match(r"m\d+\.dll$", f))[o.first:][:o.count or 400]; bad, off = [], []; T = tempfile.mkdtemp(prefix="stress"); tot = {"checks": 0}
    for s in S: [shutil.copy(os.path.join(d0, f"{x}{s}.dll"), T) for x in "am"]
    tail = o.what == "tailcalls"; shutil.copy(os.path.join(d0, "taildrv.dll"), T)
    shutil.copy(os.path.join(NAT, LIB("cbnative")), T); 
    def one(s):
        dll = os.path.join(T, f"m{s}.dll"); a = [str(3 * o.repeat), "1"]
        if tail: dll = os.path.join(T, "taildrv.dll"); a = [os.path.join(T, f"a{s}.dll"), str(s), str(2 * o.repeat)]
        r = {m: run(dll, a, m, o.timeout) for m in modes}; b = [m for m in modes if r[m][0] != 100]
        x = re.search(rb"checks (\d+)", r[modes[-1]][1]); tot["checks"] += int(x.group(1)) if x else 0
        if b:
            jb = "J" in b or ("J" not in modes and run(dll, a, "J", o.timeout)[0] != 100); (off if jb else bad).append((s, b)); say("program", s, "FAILS WITH THE PLAIN JIT TOO" if jb else "FAILED", {m: r[m][0] for m in b}, short(r[b[0]][1]), short(r[b[0]][2])); keep(f"{o.what[:2]}{s}", r)
    with cf.ThreadPoolExecutor(o.jobs) as ex:
        for i, _ in enumerate(ex.map(one, S), 1):
            if i % 100 == 0: say(time.strftime("%H:%M:%S"), i, "of", len(S), "programs, failed", len(bad))
    shutil.rmtree(T, ignore_errors=True); say(f"RESULT {o.what} on {RID}: {len(S)} programs x {','.join(modes)}, {tot['checks']} checked values per mode, failed {len(bad)} {bad[:30]}, also with the plain JIT {len(off)} {off[:20]}"); return bool(bad) or not S
def stress(args, limit, dflt):
    bad = False
    for m in (o.modes or dflt).split(","):
        say(time.strftime("%Y-%m-%d %H:%M:%S"), "start", " ".join(args), "mode", m, "on", RID); f = os.path.join(OUT, f"{o.what}-{m}.txt"); t = time.time(); d = os.path.join(HERE, "stress")
        with open(f, "w", encoding="utf-8") as h, open(f + ".err", "w") as h2:
            p = subprocess.Popen([EXE, os.path.join(d, "stress.dll"), *args], cwd=d, env=env(m, d), stdout=subprocess.PIPE, stderr=h2, text=True, encoding="utf-8", errors="replace"); w = threading.Timer(limit, p.kill); w.start()
            for l in p.stdout: h.write(l); h.flush(); print(l, end="", flush=True)
            rc = p.wait(); w.cancel()
        say(f"RESULT {o.what} on {RID} mode {m}: {'passed' if rc == 100 else 'FAILED'}, exit code {rc}, {time.time() - t:.0f} s, log {f}"); bad |= rc != 100
        if rc != 100: print(open(f + ".err", errors="replace").read()[-3000:])
    return bad
r = {"programs": programs, "callbounds": callbounds, "tailcalls": callbounds, "unload": lambda: stress(["unload", str(o.rounds), "2"], max(1800, o.rounds * 20), "A,B"), "soak": lambda: stress(["soak", str(o.minutes)], o.minutes * 60 + 900, "A")}[o.what]()
sys.exit(1 if r else 0)
