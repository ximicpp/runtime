"""probe.py REPO RESULTS CONFIGURATION: corerun with APP_ASSEMBLIES=EXTERNAL while threads still ask it for assemblies at the end.
after (this commit), before (corerun.cpp of the commit before it) and main; before-slow and after-slow wait 50 ms between
corerun_shutdown and the end of the process. Only corerun.exe differs. In turns, 4 at a time"""
import collections, hashlib, json, os, pathlib, platform, random, re, shutil, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

repo, results, configuration, RUNS = pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve(), sys.argv[3], 400
MAIN, BEFORE, FILE = "83d6db9706cf44e29cf650e0c08e571d9fe7a773", "6b98a2d054f2305d9ad46e13a4e4e9d3fa0b47ed", "src/coreclr/hosts/corerun/corerun.cpp"
here, out, work = pathlib.Path(__file__).resolve().parent, results / "after", pathlib.Path(r"C:\codes")
out.mkdir(parents=True, exist_ok=True)
work.mkdir()
os.environ["MSBUILDDISABLENODEREUSE"] = "1"
sys.path.insert(0, str(here.parent / "async-catch-result"))
from programs import build
summary = []


def say(text):
    print(text, flush=True)
    summary.append(text)


def finish(text, code):
    say(text)
    (results / "after.txt").write_text(text, encoding="utf-8")
    (out / "summary.md").write_text("\n".join(summary) + "\n", encoding="utf-8")
    sys.exit(code)


def run(*c):
    print(">", *c, flush=True)
    if (code := subprocess.run([str(x) for x in c], cwd=repo).returncode):
        finish(f"RESULT: failed with exit code {code}: {' '.join(map(str, c))[:200]}", 1)


arch = "arm64" if platform.machine().lower() == "arm64" else "x64"
make = lambda subset: run("cmd", "/d", "/c", "build.cmd", "-s", subset, "-rc", configuration, "-lc", "Release", "-arch", arch)
make("clr+libs")
product = repo / f"artifacts/bin/coreclr/windows.{arch}.{configuration}"
framework = next(next((repo / "artifacts/bin/testhost").glob(f"net*-windows-Release-{arch}")).glob("shared/Microsoft.NETCore.App/*"))
folders = {}


def keep(name):
    target = folders[name] = work / name
    if not folders.get("after") or name == "after":
        shutil.copytree(framework, target)
        for f in product.iterdir():
            if f.is_file() and f.suffix in (".dll", ".exe"):
                shutil.copy2(f, target / f.name)
    else:
        shutil.copytree(folders["after"], target)
        shutil.copy2(product / "corerun.exe", target / "corerun.exe")
    say(f"- {name}: corerun.exe sha256 {hashlib.sha256((target / 'corerun.exe').read_bytes()).hexdigest()[:16]}, coreclr.dll {hashlib.sha256((target / 'coreclr.dll').read_bytes()).hexdigest()[:16]}")


file = repo / FILE


def slow(name):
    text = file.read_text(encoding="utf-8")
    if text.count("    ::fflush(nullptr);\n") != 1:
        finish("RESULT: failed, corerun.cpp has changed", 1)
    file.write_text(text.replace("    ::fflush(nullptr);\n", "    ::Sleep(50);\n    ::fflush(nullptr);\n"), encoding="utf-8")
    make("clr.hosts")
    keep(name)
    file.write_text(text, encoding="utf-8")


def other(commit, name):
    run("git", "fetch", "-q", "--depth", "1", "origin", commit)
    run("git", "checkout", "-q", "FETCH_HEAD", "--", FILE)
    print(subprocess.run(["git", "diff", "--cached"], cwd=repo, capture_output=True, text=True).stdout, flush=True)
    make("clr.hosts")
    keep(name)


keep("after")
slow("after-slow")
other(BEFORE, "before")
slow("before-slow")
other(MAIN, "main")
if len({(f / "corerun.exe").read_bytes() for f in folders.values()}) != 5:
    finish("RESULT: failed, the five corerun.exe are not different", 1)
build(here, repo, folders["after"], [("HostAsk.dll", ["HostAsk.cs"], ())])
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_", "APP_ASSEMBLIES"))}
clean["DOTNET_DbgEnableMiniDump"] = "0"
counts, shown = collections.defaultdict(collections.Counter), collections.Counter()


def once(job):
    name, how, ms, threads = job
    env = {**clean, "CORE_ROOT": str(folders[name]), **({} if how == "default" else {"APP_ASSEMBLIES": how})}
    q = subprocess.Popen([str(folders[name] / "corerun.exe"), str(here / "HostAsk.dll"), str(ms), str(threads)], env=env, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
    try:
        text = q.communicate(timeout=60)[0].decode(errors="replace")
        got = q.returncode & 0xFFFFFFFF
        got = str(got) if got < 1000 else hex(got)
    except subprocess.TimeoutExpired:
        subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True)
        text, got = q.communicate()[0].decode(errors="replace"), "hang"
    asked = re.search(r"end ([0-9]+) lookups", text)
    kind = got + (", assertion in corerun.cpp" if re.search(r"Assertion failed.*corerun", text) else "") + (", no lookups" if not asked or asked[1] == "0" else "")
    counts[how, name][kind] += 1
    if got != "100" and shown[how, name] < 3:
        shown[how, name] += 1
        print(f"=== {how} {name} {ms} ms {threads} threads: {got}", text[-1500:], "=== END", sep="\n", flush=True)


jobs = [(n, "EXTERNAL", ms, t) for n in folders for ms in (20, 50) for t in (1, 4) for _ in range(RUNS // 4 if "slow" not in n else 25)] + [("after", "default", 20, 4)] * 100
random.Random(1).shuffle(jobs)
began = time.time()
with ThreadPoolExecutor(4) as pool:
    list(pool.map(once, jobs))
print(f"{len(jobs)} runs in {time.time() - began:.0f} s", platform.platform(), os.cpu_count(), "CPUs")
for key in sorted(counts):
    say(f"- {configuration}, {' '.join(key)}: {dict(counts[key].most_common())}")
bad = {" ".join(k): sum(n for x, n in c.items() if not x.startswith("100")) for k, c in counts.items()}
finish(("RESULT: all end well after" if not any(n for k, n in bad.items() if " after" in k) else "RESULT: NOT as expected") + f", bad runs {bad}", int(any(n for k, n in bad.items() if " after" in k)))
