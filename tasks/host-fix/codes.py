"""codes.py REPO RESULTS CONFIGURATION: exit code 259 (STILL_ACTIVE) from corerun, 500 times each: before (corerun.cpp of main), after (this commit)
and cexit (this commit with _cexit() instead of fflush). Only corerun.exe differs. In turns, 4 at a time"""
import collections, hashlib, json, os, pathlib, platform, random, re, shutil, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

repo, results, configuration, RUNS = pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve(), sys.argv[3], 500
MAIN, FILE = "83d6db9706cf44e29cf650e0c08e571d9fe7a773", "src/coreclr/hosts/corerun/corerun.cpp"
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


keep("after")
file = repo / FILE
text = file.read_text(encoding="utf-8")
if text.count("::fflush(nullptr);") != 1:
    finish("RESULT: failed, corerun.cpp has changed", 1)
file.write_text("#include <process.h>\n" + text.replace("::fflush(nullptr);", "::_cexit();"), encoding="utf-8")
make("clr.hosts")
keep("cexit")
run("git", "fetch", "-q", "--depth", "1", "origin", MAIN)
run("git", "checkout", "-q", "FETCH_HEAD", "--", FILE)
print(subprocess.run(["git", "diff", "--cached"], cwd=repo, capture_output=True, text=True).stdout, flush=True)
make("clr.hosts")
keep("before")
if len({(f / "corerun.exe").read_bytes() for f in folders.values()}) != 3:
    finish("RESULT: failed, the three corerun.exe are not different", 1)
build(here, repo, folders["after"], [("ExitCases.dll", ["ExitCases.cs"], ())])
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean["DOTNET_DbgEnableMiniDump"] = "0"
counts, output = collections.defaultdict(collections.Counter), collections.defaultdict(collections.Counter)


def once(job):
    name, how, code = job
    q = subprocess.Popen([str(folders[name] / "corerun.exe"), str(here / "ExitCases.dll"), how, str(code)], env={**clean, "CORE_ROOT": str(folders[name])}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
    try:
        text = q.communicate(timeout=60)[0].decode(errors="replace")
        got = q.returncode & 0xFFFFFFFF
        got = str(got) if got < 1000 else hex(got)
    except subprocess.TimeoutExpired:
        subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True)
        text, got = q.communicate()[0].decode(errors="replace"), "hang"
    counts[how, code, name][got] += 1
    output[how, code, name][f"{len(re.findall(r'^line [0-9]+ x{100}', text, re.M))} lines, {text.count('ProcessExit')} x ProcessExit"] += 1


jobs = [(n, "return", 259) for n in folders for _ in range(RUNS)] + [(n, "exit", 259) for n in folders for _ in range(200)] + [(n, "return", 42) for n in folders for _ in range(200)]
random.Random(1).shuffle(jobs)
began = time.time()
with ThreadPoolExecutor(4) as pool:
    list(pool.map(once, jobs))
print(f"{len(jobs)} runs in {time.time() - began:.0f} s", platform.platform(), os.cpu_count(), "CPUs")
for how, code in (("return", 259), ("exit", 259), ("return", 42)):
    for name in ("before", "after", "cexit"):
        say(f"- {configuration}, {how} {code}, {name}: exit codes {dict(counts[how, code, name].most_common())}, output {dict(output[how, code, name])}")
finish(f"RESULT: measured, return 259: " + ", ".join(f"{n} {counts['return', 259, n]['259']} of {RUNS}" for n in ("before", "after", "cexit")), 0)
