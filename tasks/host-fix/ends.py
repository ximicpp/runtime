"""ends.py REPO RESULTS CONFIGURATION [ARCH]: how corerun ends while threads of the runtime still ask it for assemblies, before (corerun.cpp of
main) and after (this commit). HostAsk 500 times each, and eight ways to end the process, 20 times each. In turns, 4 at a time"""
import collections, hashlib, json, os, pathlib, platform, random, re, shutil, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

repo, results, configuration, RUNS = pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve(), sys.argv[3], 500
arch = sys.argv[4] if len(sys.argv) > 4 else "arm64" if platform.machine().lower() == "arm64" else "x64"
MAIN, FILE = "83d6db9706cf44e29cf650e0c08e571d9fe7a773", "src/coreclr/hosts/corerun/corerun.cpp"
here, out, work = pathlib.Path(__file__).resolve().parent, results / "after", pathlib.Path(r"C:\codes")
out.mkdir(parents=True, exist_ok=True)
work.mkdir()
os.environ["MSBUILDDISABLENODEREUSE"] = "1"
sys.path[:0] = [str(here.parent), str(here.parent / "async-catch-result")]
from programs import build
from evidence import Evidence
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
run("git", "fetch", "-q", "--depth", "1", "origin", MAIN)
run("git", "checkout", "-q", "FETCH_HEAD", "--", FILE)
print(subprocess.run(["git", "diff", "--cached"], cwd=repo, capture_output=True, text=True).stdout, flush=True)
make("clr.hosts")
keep("before")
if len({(f / "corerun.exe").read_bytes() for f in folders.values()}) != 2:
    finish("RESULT: failed, the two corerun.exe are not different", 1)
build(here, repo, folders["after"], [(f"{n}.dll", [f"{n}.cs"], ()) for n in ("ExitCases", "HostAsk")])
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean["DOTNET_DbgEnableMiniDump"] = "0"
evidence = Evidence(out, [product, product / "PDB"], reports=4, dumps=2)
counts, hangs = collections.defaultdict(collections.Counter), collections.Counter()


def once(job):
    name, program, arguments = job
    key = (program, arguments[0] if program == "ExitCases" else "", name)
    if hangs[key] >= 10:
        counts[key]["not run after 10 hangs"] += 1
        return
    q = subprocess.Popen([str(folders[name] / "corerun.exe"), str(here / f"{program}.dll"), *map(str, arguments)], env={**clean, "CORE_ROOT": str(folders[name])}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
    try:
        text = q.communicate(timeout=60)[0].decode(errors="replace")
        got = q.returncode & 0xFFFFFFFF
        got = str(got) if got < 1000 else hex(got)
    except subprocess.TimeoutExpired:
        hangs[key] += 1
        if hangs[key] == 1:
            (out / "hang.log").write_text("")
            print(str(evidence.hang(q.pid, " ".join(key), out / "hang.log"))[:20000], flush=True)
        subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True)
        text, got = q.communicate()[0].decode(errors="replace"), "hang"
    if program == "HostAsk":
        counts[key][f"{got}, {'lookups before the end' if re.search('end [1-9]', text) else 'no lookups'}"] += 1
    else:
        counts[key][f"{got}, {len(re.findall(r'^line [0-9]+ x{100}', text, re.M))} lines, {text.count('ProcessExit')} x ProcessExit"] += 1
        if got == "hang" or int(got, 0) not in (42, 0xE0434352):
            print(f"=== OUTPUT {key}: {got}", text[-1500:], "=== END", sep="\n", flush=True)


CASES = [("return", 42), ("exit", 42), ("exit-thread", 42), ("exit-and-return", 42), ("exitcode", 42), ("foreground", 42), ("unhandled", 0), ("unhandled-thread", 0)]
jobs = [(n, "HostAsk", ((20, 50)[i % 2], (1, 4)[i // 2 % 2])) for n in folders for i in range(RUNS)] + [(n, "ExitCases", c) for n in folders for c in CASES for _ in range(20)]
random.Random(1).shuffle(jobs)
began = time.time()
with ThreadPoolExecutor(4) as pool:
    list(pool.map(once, jobs))
print(f"{len(jobs)} runs in {time.time() - began:.0f} s", platform.platform(), os.cpu_count(), "CPUs")
for program, cases in (("HostAsk", [""]), ("ExitCases", [c for c, _ in CASES])):
    for case in cases:
        for name in ("before", "after"):
            say(f"- {arch} {configuration}, {program} {case}, {name}: {dict(counts[program, case, name].most_common())}")
good = set(k.split(",")[0] for k in counts["HostAsk", "", "after"]) == {"100"} and all(len(counts["ExitCases", c, "after"]) == 1 for c, _ in CASES)
finish(f"RESULT: {'all end well with the change' if good else 'NOT as expected'}, HostAsk before {dict(counts['HostAsk', '', 'before'])}, after {dict(counts['HostAsk', '', 'after'])}", not good)
