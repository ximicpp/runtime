"""Runs built tests with RyuJIT as the only compiler of interpreter bytecode, on Windows, Linux and macOS.

python purerun.py <out.tsv> --root <Core_Root> [--tests <tests output> | --il <unpacked il-tests>] [--modes count,full,debug]
                  [--list <file>] [--only <regex>] [--skip <regex>] [--jobs n] [--timeout s] [--runner "<emulator and arguments>"]
                  [--shard 2/5] [--known known.txt]

The Core_Root is a build with FEATURE_JIT_AS_INTERP_BACKEND, or one with both compilers (strict mode is set in any case).
A second start continues where the first one ended. One line per run: test, mode, exit code, seconds, note. 100 means passed.
--shard 2/5 takes every fifth test, starting with the second. --known: a file with <regex><tab><reason>[<tab><modes>[<tab><regex the message must match>]], for
differences that are explained.
The exit code is 1 if a test fails only here and is not in that file.
A failed test also runs with the native JIT and, if the Core_Root contains it, with the original interpreter compiler. If it fails there too, it is
listed as FAILS EVERYWHERE and doesn't change the exit code. Every test runs in its own copy of its folder."""
import argparse, os, pathlib, re, shutil, signal, subprocess, sys, tempfile, threading, time
from concurrent.futures import ThreadPoolExecutor
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence, without_secrets  # stacks and dumps of hangs and crashes

p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
p.add_argument("out"); p.add_argument("--root", required=True, type=pathlib.Path)
p.add_argument("--tests", type=pathlib.Path); p.add_argument("--il", type=pathlib.Path)
p.add_argument("--modes", default="count,full,debug"); p.add_argument("--list"); p.add_argument("--only", default=""); p.add_argument("--skip", default="$^")
p.add_argument("--jobs", type=int, default=max((os.cpu_count() or 2) // 2, 1)); p.add_argument("--timeout", type=int, default=300); p.add_argument("--runner", default="")
p.add_argument("--shard", default="1/1"); p.add_argument("--known")
a = p.parse_args()
WINDOWS = os.name == "nt"
root = a.root.resolve(); corerun = root / ("corerun.exe" if WINDOWS else "corerun")
if not corerun.exists(): sys.exit(f"{corerun} does not exist")
if not next(root.glob("*clrjit_universal_interp_*"), None) and a.modes not in ("own", "asis"): print("No optimizer in the Core_Root: only right for a static build")

ALL = {"DOTNET_InterpMode": "1", "DOTNET_Interpreter": "*"}
STRICT = {**ALL, "DOTNET_InterpOneCompiler": "2", "DOTNET_InterpReportFallbacks": "1"}
COUNT = {**STRICT, "DOTNET_InterpTieredCompilation": "1", "DOTNET_InterpTieringThreshold": "1000"}
MODES = {
    "count": COUNT,  # the first version has counters, hot methods are compiled again
    "full": {**STRICT, "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1"},  # every method is optimized when it is first called
    "debug": {**COUNT, "DOTNET_JitDebuggable": "1"},  # debuggable code, Checked builds only
    "count3": {**COUNT, "DOTNET_InterpMode": "3"},  # the framework is interpreted too
    "look": {**COUNT, "DOTNET_InterpLookahead": "2"},  # methods are compiled before their first call
    "look2": {**STRICT, "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1", "DOTNET_InterpLookahead": "2"},  # the same, optimized at once
    "stress": {**COUNT, "DOTNET_InterpTieringThreshold": "1000000", "DOTNET_GCStress": "3"},  # only the first version, a GC at each allocation
    # on-stack replacement at every loop, or at every third one; the slots that must not be used any more are overwritten (Checked)
    "osr1": {**STRICT, "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpOSR": "1", "DOTNET_JitInterpOsrPoison": "1", "DOTNET_InterpOSRStress": "1"},
    "osr3": {**STRICT, "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpOSR": "1", "DOTNET_JitInterpOsrPoison": "1", "DOTNET_InterpOSRStress": "3"},
    "first": {**STRICT, "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "40000000", "DOTNET_InterpOSR": "0"},  # only the first version
    "asis": {},  # the settings of the test and nothing else: with both compilers this is r4.7
    "own": {"DOTNET_InterpOneCompiler": "2", "DOTNET_InterpReportFallbacks": "1"},  # the settings of the test
    "old": ALL, "jit": {"DOTNET_TieredCompilation": "0"}}

def load_tests():
    found = {}
    if a.il:
        host = a.il.resolve() / "lib" / "ILHost.dll"
        for dll in sorted((a.il / "projects").glob("*/*.dll")):
            if (a.il / "ready.txt").exists() and dll.parent.name not in ready: continue
            found["IL." + dll.parent.name] = ([str(host), str(dll.resolve())], {"ILHOST": str(host.parent)})
        return found
    for script in a.tests.rglob("*.cmd" if WINDOWS else "*.sh"):
        dll = script.with_suffix(".dll")
        if "Core_Root" in script.parts or not dll.exists(): continue
        text = script.read_text(errors="replace")  # indented lines are in branches that are not taken
        line = r"^set (?:\"?)((?:DOTNET|COMPlus)_\w+)=([^\"\r\n]*)" if WINDOWS else r"^export ((?:DOTNET|COMPlus)_\w+)=([^\"\r\n]*)"
        env = {k: v.strip().strip("'\"") for k, v in re.findall(line, text, re.M) if "$" not in v and "%" not in v and v.strip()}
        found[".".join(dll.relative_to(a.tests).with_suffix("").parts)] = ([str(dll.resolve())], env)
    return found

if not a.il and not a.tests: sys.exit("--tests or --il is missing")
ready = {l.split("\t")[0].strip() for l in open(a.il / "ready.txt")} if a.il else set()
tests = load_tests(); names = sorted(n for n in tests if re.search(a.only, n) and not re.search(a.skip, n))
if a.list: wanted = {l.strip().split("\t")[0] for l in open(a.list)}; names = [n for n in names if n in wanted]
shard, shards = map(int, a.shard.split("/")); names = names[shard - 1::shards]
done = {tuple(l.split("\t")[:2]) for l in open(a.out)} if os.path.exists(a.out) else set()
logs = pathlib.Path(a.out).with_suffix(".logs"); logs.mkdir(exist_ok=True)
out = open(a.out, "a", encoding="utf-8"); lock = threading.Lock(); stats = {}; begin = time.time()
clean = without_secrets({k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))})
products = root.parents[4] / "bin/coreclr" / root.parents[1].name  # the symbols
evidence = Evidence(pathlib.Path(a.out).resolve().parent, [products, products / "PDB", root, root / "PDB"])
has_old = next(root.glob("*clrinterpreter*"), None) is not None

def stop(q):
    try: subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True) if WINDOWS else os.killpg(q.pid, signal.SIGKILL)
    except OSError: pass

def run(name, mode):
    with lock:
        if (name, mode) in done: return None
        done.add((name, mode))
    args, own = tests[name]
    if re.search(r"(GcLifetime|InitialJoins|InterpreterTester)$", name): own = {**own, "DOTNET_TieredCompilation": "0"}  # else they skip themselves
    if mode == "jit": own = {k: v for k, v in own.items() if not k.upper().startswith("DOTNET_INTERP")}  # else the program is interpreted
    work = tempfile.mkdtemp(prefix="pure"); folder = pathlib.Path(args[0]).parent; log = logs / f"{name}.{mode}.log"; start = time.time()
    if not a.il and len(list(folder.iterdir())) < 60: shutil.copytree(folder, work, dirs_exist_ok=True)  # some tests look for files in the current folder
    env = {**clean, "CORE_ROOT": str(root), "CORE_LIBRARIES": str(root), "DOTNET_DbgEnableMiniDump": "0", **own, **MODES[mode]}
    with open(log, "wb") as f:
        q = subprocess.Popen([*a.runner.split(), str(corerun), *args], cwd=work, env=env, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, **({} if WINDOWS else {"start_new_session": True}))
        try: rc = str(q.wait(a.timeout))
        except subprocess.TimeoutExpired: rc = "timeout"
        if rc == "timeout": evidence.hang(q.pid, f"{name} {mode}", log, key=name)
        elif rc != "100": evidence.crash(f"{name} {mode}", start, log, wait=0, key=name)
        if rc == "timeout" or not WINDOWS: stop(q)
        if rc == "timeout": q.wait()
    lines = [l.strip()[:200] for l in log.read_text(errors="replace").splitlines()]; shutil.rmtree(work, ignore_errors=True)
    note = [l for l in lines if re.search(r"Assert failure|Assertion failed|^Interpreter (error|fallback)|(?i:skipping execution)", l)][:3]
    if rc != "100" and not note: note = [l for l in lines if re.search(r"Exception|(?i:fail|error)", l)][:2]
    if rc == "100" and not note: log.unlink()
    with lock: out.write("\t".join([name, mode, rc, f"{time.time() - start:.1f}", " | ".join(note).replace("\t", " ")]) + "\n"); out.flush(); stats[mode, rc] = stats.get((mode, rc), 0) + 1
    return rc

def one(x):
    rc = run(*x)
    if rc not in (None, "100"):
        for reference in ("jit", "old") if has_old else ("jit",): run(x[0], reference)

OWN = r"(^|\.)interpreter\..*(GcLifetime|InitialJoins|ModuleSelection|StrictInterpreter|InterpreterLookahead|FirstVersionLifetime|InterpreterCrashReport)$"  # these need their own settings
work = [(n, m) for n in names for m in a.modes.split(",") if m in ("own", "asis") or not re.search(OWN, n)]
print(len(names), "tests,", len(work), "runs,", sum(x in done for x in work), "done before", flush=True)
with ThreadPoolExecutor(a.jobs) as pool: list(pool.map(one, work))
out.close()
rows = [l.rstrip("\n").split("\t") for l in open(a.out, encoding="utf-8")]; result = {(r[0], r[1]): r[2] for r in rows}
print(f"{time.time() - begin:.0f} s", dict(sorted(stats.items())))
known = [l.rstrip("\n").split("\t") for l in open(a.known, encoding="utf-8") if l.strip()] if a.known else []; bad = 0
for r in rows:
    if r[1] in ("jit", "old") or r[2] == "100": continue
    passes = [m for m in ("jit", "old") if result.get((r[0], m)) == "100"]
    if not passes: print("FAILS EVERYWHERE", r[0], r[1], r[2], r[4][:150]); continue
    reason = next((k[1] for k in known if re.search(k[0], r[0]) and (len(k) < 3 or r[1] in k[2].split(",")) and (len(k) < 4 or re.search(k[3], r[4]))), None)
    if reason: print("KNOWN", r[0], r[1], r[2], reason)
    elif passes == ["old"]: bad += 1; print("ONLY THE ORIGINAL COMPILER PASSES, the native JIT fails too:", *r)
    else: bad += 1; print("ONLY HERE", *r)
sys.exit(bad > 0)
