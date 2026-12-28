"""The size of the GC's bricks. before: keeps Core_Root of main. after, Checked: bricks.py check, then the GC tests of the repository with HeapVerify,
workstation and server GC; what fails runs again with main. after, --release: bricks.py byref, time and memory with both"""
import argparse, collections, hashlib, os, pathlib, platform, re, shutil, signal, subprocess, sys, tempfile, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--release", action="store_true")
p.add_argument("--only-time", action="store_true")
p.add_argument("--cards", action="store_true", help="cards.py instead of bricks.py")
p.add_argument("--minutes", type=int, default=110, help="after that no more GC tests are started")
a = p.parse_args()
WINDOWS, here = os.name == "nt", pathlib.Path(__file__).resolve().parent
root, tests, out = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve(), pathlib.Path(a.out).resolve() / a.phase
main = out.parent / "Core_Root_main"
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(here.parent))
from evidence import Evidence
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", flush=True)
for f in sorted(root.iterdir()):
    if re.search(r"^(lib)?(coreclr|clrgc|clrgcexp)\.(dll|so|dylib)$", f.name):
        same = "" if not main.exists() else ", the same as main" if (main / f.name).read_bytes() == f.read_bytes() else ", different from main"
        print(f"{a.phase}: {f.name} {f.stat().st_size} sha256 {hashlib.sha256(f.read_bytes()).hexdigest()[:16]}{same}", flush=True)
if a.phase == "before":
    shutil.copytree(root, main, ignore=shutil.ignore_patterns("*.pdb", "*.dbg", "PDB", "*.xml"))
    print("RESULT: main is kept")
    sys.exit()
evidence = Evidence(out, [root, root / "PDB"], reports=10, dumps=1)
lines, wrong = [], []


def say(text):
    print(text, flush=True)
    lines.append(text)


def bricks(what, *roots, limit=5400):
    program = "cards" if a.cards else "bricks"
    began, log = time.time(), out / f"{program}-{what}.txt"
    with open(log, "wb") as f:
        q = subprocess.Popen([sys.executable, "-u", str(here / f"{program}.py"), what, *map(str, roots), "--dotnet", str(pathlib.Path(a.repo).resolve() / ".dotnet"), "--work", str(pathlib.Path(tempfile.gettempdir()) / "bricks")], stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)
        try:
            code = q.wait(limit)
        except subprocess.TimeoutExpired:
            code = "timeout"
            q.kill()
    text = log.read_text(errors="replace")
    ok = len(re.findall(r"(?m)^ok  ", text))
    print(f"=== {program}.py {what}", text, "=== END", sep="\n", flush=True)
    say(f"- {program}.py {what}: exit code {code}, {ok} lines ok, {len(re.findall(r'(?m)^FAIL', text))} FAIL, {time.time() - began:.0f} s")
    if code or {"check": 27 if a.cards else 34, "byref": 12}.get(what, 0) != ok:
        wrong.append(what)
        evidence.crash(f"bricks {what}", began, log, wait=5)


def gc_tests():
    ending, end = ".cmd" if WINDOWS else ".sh", time.time() + 60 * a.minutes
    scripts = sorted(f for f in (tests / "GC").rglob("*" + ending) if "obj" not in f.parts and f.with_suffix(".dll").exists())
    base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
    base.update(DOTNET_DbgEnableMiniDump="0", DOTNET_HeapVerify="1")
    MODES = {"workstation": {}, "server": {"DOTNET_gcServer": "1"}}

    def run(script, mode, core, title):
        if time.time() > end and title == "new":
            return "not run"
        name, began = f"{script.stem} {mode} {title}", time.time()
        work, log = pathlib.Path(tempfile.mkdtemp()) / "t", out / f"{script.stem}-{mode}-{title}.log"
        shutil.copytree(script.parent, work)
        with open(log, "wb") as f:
            q = subprocess.Popen([*(["cmd", "/d", "/c"] if WINDOWS else ["bash"]), str(work / script.name)], cwd=work, env={**base, "CORE_ROOT": str(core), "CORE_LIBRARIES": str(core), **MODES[mode]}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
            try:
                code = q.wait(900)
            except subprocess.TimeoutExpired:
                code = "timeout"
                evidence.hang(q.pid, name, log)
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True) if WINDOWS else os.killpg(q.pid, signal.SIGKILL)
                q.wait()
        text = log.read_text(errors="replace")
        state = "skipped" if code == 0 and re.search("(?i)skipping execution", text) else "pass" if code == 0 else f"fail {code}"
        if state.startswith("fail"):
            evidence.crash(name, began, log, wait=2)
            print(f"=== {name}: {state}, {time.time() - began:.0f} s", text[-2500:], "=== END", sep="\n", flush=True)
        else:
            log.unlink()
        shutil.rmtree(work.parent, ignore_errors=True)
        return state

    jobs = [(s, m) for m in MODES for s in scripts]
    with ThreadPoolExecutor(3) as pool:
        new = dict(zip(jobs, pool.map(lambda j: run(*j, root, "new"), jobs)))
    for mode in MODES:
        say(f"- GC tests with HeapVerify, {mode}: {len(scripts)} tests, {dict(collections.Counter(s.split()[0] for (_, m), s in new.items() if m == mode))}")
    for (script, mode), state in new.items():
        if state.startswith("fail"):
            old = run(script, mode, main, "main")
            say(f"- {script.stem} {mode}: {state}, main: {old}")
            if not old.startswith("fail"):
                wrong.append(f"{script.stem} {mode}")
    if len(scripts) < 100:
        wrong.append(f"only {len(scripts)} GC tests")


if a.only_time:
    bricks("time", main, root)
elif a.release:
    bricks("byref", main, root)
    bricks("time", main, root)
    bricks("memory", main, root)
else:
    bricks("check", root)
    gc_tests()
result = "RESULT: all right" if not wrong else f"RESULT: NOT as expected: {wrong}"
(out / "summary.md").write_text("\n".join([*lines, result]) + "\n", encoding="utf-8")
print(*lines, result, sep="\n")
sys.exit(bool(wrong))
