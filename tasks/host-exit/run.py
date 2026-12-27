"""run.py REPO RESULTS single|normal,... CONFIGURATION: does the process end when a thread of the runtime asks the host for a path during exit()?
single = a self-contained single-file app with singlefilehost.exe of this build, normal = dotnet.exe of the testhost with hosts of -hc"""
import argparse, collections, hashlib, json, os, pathlib, re, shutil, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
p.add_argument("repo", type=pathlib.Path)
p.add_argument("results", type=pathlib.Path)
p.add_argument("kinds")
p.add_argument("configuration")
p.add_argument("--hosts", default="Release")
p.add_argument("--runs", type=int, default=1000)
p.add_argument("--stop", type=int, default=5, help="hangs")
p.add_argument("--limit", type=int, default=60)
a = p.parse_args()
here, repo, results = pathlib.Path(__file__).resolve().parent, a.repo.resolve(), a.results.resolve()
out, work = results / "after", pathlib.Path(r"C:\hostexit")
out.mkdir(parents=True, exist_ok=True)
work.mkdir()
os.environ["MSBUILDDISABLENODEREUSE"] = "1"
sys.path.insert(0, str(here.parent))
from evidence import Evidence, without_secrets
summary = []


def say(text):
    print(text, flush=True)
    summary.append(text)


def finish(text, code):
    say(text)
    (results / "after.txt").write_text(text, encoding="utf-8")
    (out / "summary.md").write_text("\n".join(summary) + "\n", encoding="utf-8")
    sys.exit(code)


def run(*c, check=True, **k):
    print(">", *c, flush=True)
    code = subprocess.run([str(x) for x in c], cwd=repo, **k).returncode
    if code and check:
        finish(f"RESULT: failed with exit code {code}: {' '.join(map(str, c))[:200]}", 1)


digest = lambda f: hashlib.sha256(f.read_bytes()).hexdigest()[:16]
# Only facts about the C runtime's source on this machine: which conditions stand in common_exit
for source in sorted(pathlib.Path(r"C:\Program Files (x86)\Windows Kits\10\Source").glob("*/ucrt/startup/exit.cpp"))[-1:]:
    lines = source.read_text(errors="replace").splitlines()
    begin = next((i for i, l in enumerate(lines) if "common_exit(" in l), None)
    end = next((i for i in range(begin or 0, len(lines)) if lines[i].startswith("}")), len(lines))
    words = ("_DEBUG", "CRTDLL", "_UCRT", "_crt_exit_full_cleanup", "_crt_exit_return_to_caller", "__acrt_uninitialize", "__acrt_execute_uninitializers", "_execute_onexit_table", "ExitProcess", "exit_or_terminate_process")
    say(f"- exit.cpp of SDK {source.parts[-4]}: common_exit has lines {begin} to {end}. Lines with these words: " + str({w: [i + 1 for i in range(begin, end) if w in lines[i]] for w in words if begin is not None and any(w in l for l in lines[begin:end])}))
    say(f"  - lines with a preprocessor condition in it: {[i + 1 for i in range(begin or 0, end) if lines[i].lstrip().startswith(('#if', '#else', '#endif'))]}")
run("cmd", "/d", "/c", "build.cmd", "-s", "clr+libs+host.native", "-rc", a.configuration, "-lc", "Release", "-hc", a.hosts, "-arch", "x64")
dotnet = repo / ".dotnet/dotnet.exe"
product = repo / f"artifacts/bin/coreclr/windows.x64.{a.configuration}"
testhost = next((repo / "artifacts/bin/testhost").glob("net*-windows-Release-x64"))
framework = next((testhost / "shared/Microsoft.NETCore.App").iterdir())
version = framework.name
sdk = sorted((repo / ".dotnet/sdk").iterdir())[-1]
model = next(sdk.rglob("Microsoft.NET.HostModel.dll"))
shared = sorted((repo / ".dotnet/shared/Microsoft.NETCore.App").iterdir())[-1]
managed = []
for f in sorted(framework.glob("*.dll")):
    data = f.read_bytes()
    pe = int.from_bytes(data[60:64], "little")
    directories = pe + 24 + (112 if data[pe + 24:pe + 26] == b"\x0b\x02" else 96)
    if int.from_bytes(data[directories + 14 * 8:directories + 14 * 8 + 4], "little"):  # it has a CLR header
        managed.append(f)
managed = [f for f in managed if f.name != "System.Private.CoreLib.dll"] + [next(iter([*product.glob("IL/System.Private.CoreLib.dll"), *framework.glob("System.Private.CoreLib.dll")][-1:]))]


def compile(name, references):
    run(dotnet, "exec", sdk / "Roslyn/bincore/csc.dll", "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-langversion:preview", f"-out:{work / name}.dll", *(f"-r:{f}" for f in references), here / f"{name}.cs")


compile("HostAsk", managed)
compile("Bundle", [*(f for f in shared.glob("System*.dll") if ".Native" not in f.name), shared / "netstandard.dll", model])
shutil.copy2(model, work / model.name)
(work / "Bundle.runtimeconfig.json").write_text(json.dumps({"runtimeOptions": {"framework": {"name": "Microsoft.NETCore.App", "version": shared.name}, "rollForwardOnNoCandidateFx": 2}}))
commands = {}
if "single" in a.kinds:
    host = next(product.rglob("singlefilehost.exe"))
    say(f"- single-file host: {host.relative_to(repo)}, {host.stat().st_size} bytes, sha256 {digest(host)}")
    app = work / "app"
    app.mkdir()
    shutil.copy2(work / "HostAsk.dll", app / "HostAsk.dll")
    (app / "HostAsk.runtimeconfig.json").write_text(json.dumps({"runtimeOptions": {"tfm": "net12.0", "includedFrameworks": [{"name": "Microsoft.NETCore.App", "version": version}]}}))
    pack = f"runtimepack.Microsoft.NETCore.App.Runtime.win-x64/{version}"
    target = ".NETCoreApp,Version=v12.0/win-x64"
    (app / "HostAsk.deps.json").write_text(json.dumps({"runtimeTarget": {"name": target, "signature": ""}, "compilationOptions": {}, "targets": {".NETCoreApp,Version=v12.0": {}, target: {
        "HostAsk/1.0.0": {"dependencies": {pack.split("/")[0]: version}, "runtime": {"HostAsk.dll": {}}},
        pack: {"runtime": {f.name: {"assemblyVersion": "12.0.0.0", "fileVersion": "42.42.42.42424"} for f in managed}}}},
        "libraries": {"HostAsk/1.0.0": {"type": "project", "serviceable": False, "sha512": ""}, pack: {"type": "runtimepack", "serviceable": False, "sha512": ""}}}))
    run(dotnet, "exec", work / "Bundle.dll", host, app / "HostAsk.dll", work / "bundle", *app.iterdir(), *managed)
    commands["single"] = [work / "bundle/HostAsk.exe"]
    say(f"- single-file app: {commands['single'][0].stat().st_size} bytes")
if "normal" in a.kinds:
    for name in ("dotnet.exe", "hostfxr.dll", "hostpolicy.dll"):
        used = next(testhost.rglob(name))
        made = [f for f in (repo / "artifacts/bin").glob(f"win-x64.*/**/{name}") if digest(f) == digest(used)]
        say(f"- {name} of the testhost: {used.stat().st_size} bytes, the same file as {[f.relative_to(repo / 'artifacts/bin').as_posix() for f in made][:3]}")
    say(f"- its coreclr.dll is the one of this {a.configuration} build: {digest(framework / 'coreclr.dll') == digest(product / 'coreclr.dll')}")
    (work / "HostAsk.runtimeconfig.json").write_text(json.dumps({"runtimeOptions": {"framework": {"name": "Microsoft.NETCore.App", "version": version}}}))
    commands["normal"] = [testhost / "dotnet.exe", work / "HostAsk.dll"]
clean = without_secrets({k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))})
clean.update(DOTNET_DbgEnableMiniDump="0", DOTNET_MULTILEVEL_LOOKUP="0")
symbols = [product / "PDB", product, product / "corehost", product / "corehost/PDB", framework, *{f.parent for f in (repo / "artifacts/bin").glob("win-x64.*/**/*.pdb")}, *{f.parent for f in (repo / "artifacts/obj/coreclr").rglob("singlefilehost.pdb")}]
evidence = Evidence(out, [s for s in symbols if s.exists()], reports=3, dumps=2)
counts, hangs, shown = {k: collections.Counter() for k in commands}, collections.Counter(), {}


def one(job):
    number, kind, ms, threads = job
    if hangs[kind] >= a.stop:
        return
    log, start = out / f"{kind}-{number:04}.txt", time.time()
    with open(log, "wb") as f:
        process = subprocess.Popen([*map(str, commands[kind]), str(ms), str(threads)], cwd=work, env=clean, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)
        try:
            code = process.wait(a.limit)
        except subprocess.TimeoutExpired:
            code = "hang"
            hangs[kind] += 1
            print(evidence.hang(process.pid, f"{kind} {number}, {ms} ms, {threads} threads", log, key=kind)[:60000], flush=True)
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
            process.wait()
    text = log.read_text(errors="replace")
    lookups = re.search(r"end (\d+) lookups", text)
    state = "ends with 100" if code == 100 and lookups else f"{code if isinstance(code, str) else hex(code & 0xFFFFFFFF)}{'' if lookups else ' without the last line'}"
    counts[kind][f"{ms} ms, {threads} threads", state] += 1
    shown.setdefault(kind, text.strip()[:300])
    if state != "ends with 100":
        print(f"NOT ENDED WELL {kind} {number}, {ms} ms, {threads} threads: {state}, {time.time() - start:.0f} s, output: {text[-600:]}", flush=True)
    else:
        log.unlink()


order = [(i, k, (20, 50)[i % 2], (1, 4)[i // 2 % 2]) for i in range(a.runs) for k in commands]
with ThreadPoolExecutor(4) as pool:
    list(pool.map(one, order))
for k, c in counts.items():
    say(f"\n{k}, first output: {shown.get(k)}")
    for (setting, state), n in sorted(c.items()):
        say(f"- {k}, {setting}: {n} x {state}")
finish(f"RESULT: {a.configuration} runtime, hosts {a.hosts}: " + "; ".join(f"{k}: {sum(c.values())} runs, {hangs[k]} hang, {sum(n for (_, s), n in c.items() if s != 'ends with 100') - hangs[k]} end in another way" for k, c in counts.items()), 0)
