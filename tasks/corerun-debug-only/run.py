"""run.py REPO RESULTS CONFIGURATION ARCHITECTURE [compile]: corerun with the change (after) and without it (before). compile: only builds it.
Otherwise the program HostAsk 500 times each with every pair of its arguments in turn; Release also exit codes and 5 MB of output, 100 times each"""
import collections, hashlib, os, pathlib, platform, random, re, shutil, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

repo, results, configuration, arch = pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve(), *sys.argv[3:5]
COMPILE, FILE = "compile" in sys.argv, "src/coreclr/hosts/corerun/corerun.cpp"
here, out, work = pathlib.Path(__file__).resolve().parent, results / "after", pathlib.Path(r"C:\corerun5")
out.mkdir(parents=True, exist_ok=True)
work.mkdir()
os.environ["MSBUILDDISABLENODEREUSE"] = "1"
sys.path.insert(0, str(here.parent / "async-catch-result"))
from programs import build
summary, warnings = [], []


def say(text):
    print(text, flush=True)
    summary.append(text)


def finish(text, code):
    say(text)
    (results / "after.txt").write_text(text, encoding="utf-8")
    (out / "summary.md").write_text("\n".join(summary) + "\n", encoding="utf-8")
    sys.exit(code)


def make(subset):
    q = subprocess.Popen(["cmd", "/d", "/c", "build.cmd", "-s", subset, "-rc", configuration, "-lc", "Release", "-arch", arch], cwd=repo, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    for line in q.stdout:
        print(line, end="", flush=True)
        if re.search(r"corerun.*\b(warning|error)\b", line, re.I):
            warnings.append(line.strip()[:300])
    if q.wait():
        finish(f"RESULT: failed, the build of {subset} ended with {q.returncode}, {warnings[:3]}", 1)


git = lambda *c: subprocess.run(["git", *c], cwd=repo, capture_output=True, text=True, check=True).stdout
print(git("show", "--format=%H %P", "HEAD"), flush=True)
product = repo / f"artifacts/bin/coreclr/windows.{arch}.{configuration}"
digest = lambda f: hashlib.sha256(f.read_bytes()).hexdigest()[:16]
make("clr.hosts" if COMPILE else "clr+libs")
exe = product / "corerun.exe"
say(f"- {platform.platform()}, {configuration} {arch}, after: corerun.exe {exe.stat().st_size} bytes, sha256 {digest(exe)}, warnings or errors for corerun: {warnings}")
if COMPILE:
    finish("RESULT: compiled without a warning" if not warnings else "RESULT: failed, warnings", bool(warnings))
framework = next(next((repo / "artifacts/bin/testhost").glob(f"net*-windows-Release-{arch}")).glob("shared/Microsoft.NETCore.App/*"))
folders = {n: work / n for n in ("after", "before")}
shutil.copytree(framework, folders["after"])
for f in product.iterdir():
    if f.is_file() and f.suffix in (".dll", ".exe"):
        shutil.copy2(f, folders["after"] / f.name)
git("checkout", "HEAD~1", "--", FILE)
make("clr.hosts")
shutil.copytree(folders["after"], folders["before"])
shutil.copy2(exe, folders["before"])
say(f"- before: corerun.exe {exe.stat().st_size} bytes, sha256 {digest(exe)}")
if configuration == "Release" and digest(folders["after"] / "corerun.exe") == digest(folders["before"] / "corerun.exe"):
    finish("RESULT: failed, both corerun.exe are equal", 1)
build(here.parent / "host-fix", repo, folders["after"], [("HostAsk.dll", ["HostAsk.cs"], ())])
build(here, repo, folders["after"], [("BigOutput.dll", ["BigOutput.cs"], ())])
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_", "APP_ASSEMBLIES"))}
clean["DOTNET_DbgEnableMiniDump"] = "0"
wanted_output = b"".join(b"%05d" % i + b"x" * 96 + b"\n" for i in range(51200))
counts, shown = collections.defaultdict(collections.Counter), collections.Counter()


def once(job):
    number, name, kind, arguments, sink = job
    program = str(here.parent / "host-fix/HostAsk.dll" if kind == "HostAsk" else here / "BigOutput.dll")
    file = work / f"out-{number}.txt"
    with open(file, "wb") as f:
        q = subprocess.Popen([str(folders[name] / "corerun.exe"), program, *map(str, arguments)], env={**clean, "CORE_ROOT": str(folders[name])}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE if sink == "pipe" else f, stderr=subprocess.STDOUT)
        try:
            data = q.communicate(timeout=60)[0] or b""
            code = q.returncode & 0xFFFFFFFF
            state = str(code) if code < 1000 else hex(code)
        except subprocess.TimeoutExpired:
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True)
            data, state = q.communicate()[0] or b"", "hang"
    data = data if sink == "pipe" else file.read_bytes()
    file.unlink()
    if kind == "HostAsk":
        good, note = state == "100", "" if re.search(rb"end [1-9]\d* lookups", data) else ", no lookups"
        title = "HostAsk"
    else:
        whole = data == wanted_output
        good, note = whole and state == {-1: "0xffffffff"}.get(arguments[0], str(arguments[0])), "" if whole else f", output of {len(data)} bytes is NOT complete"
        title = f"exit code {arguments[0]}, 5 MB into a {sink}"
    counts[title, name][state + note] += 1
    if not good:
        shown[title, name] += 1
        if shown[title, name] <= 2:
            print(f"=== {title} {name}: {state}{note}", data[-800:].decode(errors="replace"), "=== END", sep="\n", flush=True)


jobs = [(n, "HostAsk", ((20, 50)[i % 2], (1, 4)[i // 2 % 2]), "file") for n in folders for i in range(500)]
if configuration == "Release":
    jobs += [(n, "BigOutput", (c,), s) for n in folders for c in (0, 1, 100, -1) for s in ("file", "pipe") for _ in range(100)]
random.Random(1).shuffle(jobs)
began = time.time()
with ThreadPoolExecutor(4) as pool:
    list(pool.map(once, [(i, *j) for i, j in enumerate(jobs)]))
print(f"{len(jobs)} runs in {time.time() - began:.0f} s, {os.cpu_count()} CPUs")
for (title, name), c in sorted(counts.items()):
    say(f"- {configuration}, {title}, {name}: {dict(c.most_common())}, bad {shown[title, name]}")
bad = {t: n for (t, name), n in shown.items() if name == "after" and n}
finish(f"RESULT: all right with the change, {len(jobs)} runs" if not bad and not warnings else f"RESULT: NOT as expected with the change: {bad} {warnings}", bool(bad or warnings))
