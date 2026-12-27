"""A C++ exception that goes through the allocation helpers of this build: does the caller get its registers back? And the tests with
exceptions, compiled and interpreted, before and after the change"""
import argparse, collections, json, os, pathlib, re, signal, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
AFTER, MAC = a.phase == "after", sys.platform == "darwin"
here, repo, root, tests = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(here.parent))
from evidence import Evidence
evidence = Evidence(out, [root])
for command in (["sw_vers"] if MAC else ["ldd", "--version"], ["sysctl", "-n", "machdep.cpu.brand_string"] if MAC else ["lscpu"], ["clang++", "--version"]):
    print(subprocess.run(command, capture_output=True, text=True).stdout.strip()[:400], flush=True)
# The helpers as this build has assembled them, with functions behind them that throw
objects = [next((o for o in sorted((repo / "artifacts/obj/coreclr").rglob(f"{n}.S.o")) if "wks" in str(o) and "Checked" in str(o)), None) for n in ("AllocFast", "AllocSlow")]
if None in objects:
    sys.exit(f"RESULT: the object files are missing: {objects}")
program = out / "throw-through-helpers"
source = here / "throw-through-helpers.cpp"
ways = [["-pthread", str(source), *map(str, objects)]]
if MAC:
    print(subprocess.run(["nm", "-m", *map(str, objects)], capture_output=True, text=True).stdout, flush=True)
    own = out / "without-variable.cpp"
    text = source.read_text()
    if text.count("thread_local char t_runtime_thread_locals[4096];") != 1:
        sys.exit("RESULT: the source of the small program has changed")
    own.write_text(text.replace("thread_local char t_runtime_thread_locals[4096];", ""))
    variable = str(here / "thread-locals-mac.s")
    ways = [[*w, *flags] for flags in ([], ["-Wl,-undefined,dynamic_lookup"]) for w in ([str(source), *map(str, objects)], [str(own), variable, *map(str, objects)])]
for way in ways:
    made = subprocess.run(["clang++", "-O2", "-std=c++17", "-o", str(program), *way], capture_output=True, text=True)
    print("clang++", *way, made.stderr[-3000:], sep="\n", flush=True)
    if made.returncode:
        continue
    done = subprocess.run([str(program)], capture_output=True, text=True)
    print(done.stdout, done.stderr, "exit code", done.returncode, flush=True)
    if MAC:
        print(subprocess.run(["nm", "-m", str(program)], capture_output=True, text=True).stdout, flush=True)
    if len(re.findall(r"wrong registers", done.stdout)) == 5:
        break
else:
    sys.exit("RESULT: the small program didn't end")
lost = {m[1]: int(m[2]) for m in re.finditer(r"^(\w+)\(.*wrong registers: (\d+)", done.stdout, re.M)}
if MAC:
    rows = subprocess.run(["objdump", "--dwarf=frames", str(objects[0])], capture_output=True, text=True).stdout
    print("DW_CFA_offset lines of AllocFast:", rows.count("DW_CFA_offset"), flush=True)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
results = {}


def run(job):
    script, mode = job
    name, began = f"{script.stem} {mode}", time.time()
    log = out / (re.sub(r"[^\w.=]+", "-", name) + ".log")
    with open(log, "wb") as f:
        q = subprocess.Popen(["bash", str(script)], cwd=script.parent, env={**base, **({} if mode == "compiled" else {"DOTNET_InterpMode": "1"})}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=True)
        try:
            code = q.wait(900)
        except subprocess.TimeoutExpired:
            code = "timeout"
            evidence.hang(q.pid, name, log)
            try:
                os.killpg(q.pid, signal.SIGKILL)
            except (PermissionError, ProcessLookupError):
                pass
            q.wait()
    text = log.read_text(errors="replace")
    results[name] = "skipped" if "SKIPPING EXECUTION" in text else "pass" if code == 0 and "END EXECUTION - PASSED" in text else f"FAIL {code}"
    if results[name].startswith("FAIL"):
        evidence.crash(name, began, log, wait=15 if MAC else 0)
        print(f"=== OUTPUT {name}", text[-1500:], "=== END", sep="\n", flush=True)
    else:
        log.unlink()
    print(name, results[name], f"{time.time() - began:.0f} s", flush=True)


scripts = sorted(s for s in tests.rglob("*.sh") if root not in s.parents and s.with_suffix(".dll").exists())
print(len(scripts), "tests")
for mode in ("compiled", "interpreted"):
    with ThreadPoolExecutor(3) as pool:
        list(pool.map(run, [(s, mode) for s in scripts]))
failed = {k for k, v in results.items() if v.startswith("FAIL")}
saved = out.parent / "before.json"
if not AFTER:
    saved.write_text(json.dumps(results))
    worse = set()
else:
    earlier = json.loads(saved.read_text())
    worse = {k for k in failed if not earlier.get(k, "").startswith("FAIL")}
text = f"{sum(lost.values())} registers lost {[k for k, v in lost.items() if v]}, {len(results)} runs {dict(collections.Counter(v.split()[0] for v in results.values()))}"
enough = len(scripts) >= 40
if AFTER:
    result = f"RESULT: nothing is lost and nothing is worse, {text}" if not any(lost.values()) and not worse and enough else f"RESULT: NOT as expected, {text}, only here {sorted(worse)[:8]}"
else:
    result = f"RESULT: the caller loses a register, {text}" if lost.get("RhpNewObject") and lost.get("RhpNewVariableSizeObject") and enough else f"RESULT: NOT as expected, {text}"
(out / "summary.md").write_text(done.stdout + "\n" + "\n".join(f"- {k}: {v}" for k, v in sorted(results.items()) if v != "pass") + "\n\n" + result + "\n")
print(result)
sys.exit("NOT" in result)
