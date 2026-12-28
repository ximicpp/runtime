"""GC.Collect(2, Forced, blocking: false, compacting: true) while a background GC runs. before: main with the new test, which has to fail. after: the
test in several modes, Program.cs, and the tests in GC/API and GC/Features compared with main"""
import argparse, collections, hashlib, json, os, pathlib, platform, re, shutil, signal, subprocess, sys, tempfile, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS, AFTER, here = os.name == "nt", a.phase == "after", pathlib.Path(__file__).resolve().parent
root, tests, out = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve(), pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(here.parent))
from evidence import Evidence
evidence = Evidence(out, [root, root / "PDB"], reports=10, dumps=1)
lines, wrong = [], []


def say(text):
    print(text, flush=True)
    lines.append(text)


if WINDOWS:
    import winreg
    with winreg.OpenKey(winreg.HKEY_LOCAL_MACHINE, r"HARDWARE\DESCRIPTION\System\CentralProcessor\0") as key:
        processor = winreg.QueryValueEx(key, "ProcessorNameString")[0].strip()
else:
    processor = next((l.split(":", 1)[1].strip() for l in subprocess.run(["lscpu"], capture_output=True, text=True).stdout.splitlines() if l.startswith("Model name")), "unknown")
say(f"- {a.phase}: {platform.platform()} {platform.machine()}, {processor}, {os.cpu_count()} CPUs")
for f in sorted(root.iterdir()):
    if re.search(r"^(lib)?(coreclr|clrgc|clrgcexp)\.(dll|so|dylib)$", f.name):
        say(f"- {a.phase}: {f.name} sha256 {hashlib.sha256(f.read_bytes()).hexdigest()}")
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
ending, NEW = ".cmd" if WINDOWS else ".sh", "Collect_Compacting_NonBlocking"
scripts = {str(f.relative_to(tests).with_suffix("")): f for f in sorted((tests / "GC").rglob("*" + ending)) if "obj" not in f.parts and f.with_suffix(".dll").exists()}


def run(title, script, env, limit):
    began, work, log = time.time(), pathlib.Path(tempfile.mkdtemp()) / "t", out / f"{re.sub('[^A-Za-z0-9]+', '-', title)[-120:]}.log"
    shutil.copytree(script.parent, work)
    with open(log, "wb") as f:
        q = subprocess.Popen([*(["cmd", "/d", "/c"] if WINDOWS else ["bash"]), str(work / script.name)], cwd=work, env={**base, **env}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
        try:
            code = q.wait(limit)
        except subprocess.TimeoutExpired:
            code = "timeout"
            evidence.hang(q.pid, title, log)
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True) if WINDOWS else os.killpg(q.pid, signal.SIGKILL)
            q.wait()
    text = log.read_text(errors="replace")
    state = "skipped" if code == 0 and re.search("(?i)skipping execution", text) else "pass" if code == 0 else f"fail {code}"
    if state.startswith("fail"):
        print(f"=== {title}: {state}, {time.time() - began:.0f} s", text[-2500:], "=== END", sep="\n", flush=True)
        evidence.crash(title, began, log, wait=2)
    shutil.rmtree(work.parent, ignore_errors=True)
    return state, text, time.time() - began


new = next(s for n, s in scripts.items() if s.stem == NEW)
gc = "clrgc.dll" if WINDOWS else "libclrgc.so"
if AFTER:
    for name, env in (("default", {}), ("segments", {"DOTNET_GCName": gc}), ("server", {"DOTNET_gcServer": "1"}), ("TieredCompilation=0", {"DOTNET_TieredCompilation": "0"}), ("InterpMode=1", {"DOTNET_InterpMode": "1"})):
        got = [run(f"new {name} {i}", new, env, 600) for i in (1, 2, 3)]
        say(f"- new test, {name}: {[g[0] for g in got]}, {[round(g[2], 1) for g in got]} s")
        wrong += [f"new test {name}"] * any(g[0] != "pass" for g in got)
    csc = next((pathlib.Path(a.repo).resolve() / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
    work = pathlib.Path(tempfile.mkdtemp())
    (work / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in root.glob("System*.dll") if ".Native" not in f.name))
    subprocess.run([str(pathlib.Path(a.repo).resolve() / ".dotnet" / ("dotnet.exe" if WINDOWS else "dotnet")), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", f"-out:{work / 'GcLoop.dll'}", f"@{work / 'refs.rsp'}", str(here / "Program.cs")], check=True)
    for turn in (1, 2):
        r = subprocess.run([str(root / ("corerun.exe" if WINDOWS else "corerun")), str(work / "GcLoop.dll")], env=base, stdin=subprocess.DEVNULL, capture_output=True, text=True, timeout=600)
        say(f"- Program.cs, run {turn}: exit code {r.returncode}, " + "; ".join(r.stdout.split("\n")))
        wrong += ["Program.cs"] * (r.returncode != 0 or any(int(n) > 10 for n in re.findall(r"(\d+) GCs", r.stdout)))
else:
    state, text, seconds = run("new on main", new, {}, 900)
    count = re.search(r"One call of GC.Collect did (\d+) GCs", text)
    say(f"- new test on main: {state}, {seconds:.0f} s, {count[0] if count else 'without the expected message'}")
    wrong += ["the new test on main"] * (state == "pass" or not count)
others = {n: s for n, s in scripts.items() if s != new}
with ThreadPoolExecutor(3) as pool:
    states = dict(zip(others, pool.map(lambda n: run(n, others[n], {}, 900)[0], others)))
(out / "states.json").write_text(json.dumps(states, indent=1))
say(f"- {a.phase}: {len(states)} other tests, {dict(collections.Counter(s.split()[0] for s in states.values()))}, fail: {[n for n, s in states.items() if s.startswith('fail')]}")
if AFTER:
    main = json.loads((out.parent / "before/states.json").read_text())
    worse = [n for n, s in states.items() if s.startswith("fail") and not main.get(n, "").startswith("fail")]
    for name in worse:  # once more, alone
        say(f"- only with the change: {name}, again alone: {run(name + ' again', others[name], {}, 900)[0]}")
    wrong += worse
if len(states) < 50:
    wrong.append(f"only {len(states)} tests")
result = f"RESULT: {'NOT as expected: ' + str(wrong) if wrong else 'all right' if AFTER else 'the test fails on main'}"
(out / "summary.md").write_text("\n".join([*lines, result]) + "\n", encoding="utf-8")
print(*lines, result, sep="\n")
sys.exit(bool(wrong))
