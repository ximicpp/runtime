"""run.py REPO RESULTS CONFIGURATION [--hosts C] [--ask VARIANT:RUNS:perturb|plain ...] [--exit RUNS] [--codes] [--start]
Single-file apps with the host of this source (after) and with three files of the commit before it (before): how do they end while threads
of the runtime still ask the host for assemblies?"""
import argparse, collections, hashlib, json, os, pathlib, re, shutil, signal, subprocess, sys, threading, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
p.add_argument("repo", type=pathlib.Path)
p.add_argument("results", type=pathlib.Path)
p.add_argument("configuration")
p.add_argument("--hosts", default="Release")
p.add_argument("--ask", nargs="*", default=[])
p.add_argument("--exit", type=int, default=0)
p.add_argument("--codes", action="store_true")
p.add_argument("--one-code", metavar="CODE:RUNS", help="return this code so many times, before and after mixed, 4 at a time. Only counts")
p.add_argument("--start", action="store_true", help="Windows: the trace file, errors at the start, a GUI app")
p.add_argument("--sanitize", action="store_true")
p.add_argument("--cexit", type=int, default=0, metavar="RUNS", help="the end with _cexit() instead of fflush(NULL), in the single-file host and in corerun")
p.add_argument("--set", nargs="*", default=[], metavar="NAME=VALUE", help="variables for all apps")
p.add_argument("--limit", type=int, default=45)
p.add_argument("--long", action="store_true", help="Windows: long paths, \\\\?\\ and \\\\server\\share, for the app and for the installed .NET")
a = p.parse_args()
BEFORE = "6b98a2d054f2305d9ad46e13a4e4e9d3fa0b47ed"
FILES = ["src/coreclr/dlls/mscoree/exports.cpp", "src/native/corehost/apphost/apphost.c", "src/native/corehost/hostpolicy/hostpolicy_init.cpp"]
WINDOWS, MAC = os.name == "nt", sys.platform == "darwin"
if WINDOWS:
    import platform
    ARCH = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
else:
    ARCH = "arm64" if os.uname().machine in ("arm64", "aarch64") else "x64"
SYSTEM, RID, EXE = ("windows", "win", ".exe") if WINDOWS else ("osx", "osx", "") if MAC else ("linux", "linux", "")
here, repo, results = pathlib.Path(__file__).resolve().parent, a.repo.resolve(), a.results.resolve()
out = results / "after"
work = pathlib.Path(r"C:\hostfix") if WINDOWS else pathlib.Path.home() / "hostfix"
out.mkdir(parents=True, exist_ok=True)
work.mkdir()
os.environ["MSBUILDDISABLENODEREUSE"] = "1"
sys.path.insert(0, str(here.parent))
from evidence import Evidence, without_secrets

def previous():
    """The state before the change: the parent of a commit that this task has made from its patches, else the commit above"""
    git = lambda *c: subprocess.run(["git", *c], cwd=repo, capture_output=True, text=True).stdout.strip()
    if parent := git("rev-parse", "-q", "--verify", "HEAD~1"):
        return parent, git("diff", "--name-only", "HEAD~1", "HEAD").splitlines()
    return BEFORE, FILES

BEFORE, FILES = previous()
print("before:", BEFORE, *FILES, flush=True)
summary, wrong, lock = [], [], threading.Lock()


def say(text):
    print(text, flush=True)
    summary.append(text)


def finish(text, code):
    say(text)
    (results / "after.txt").write_text(text, encoding="utf-8")
    (out / "summary.md").write_text("\n".join(summary) + "\n", encoding="utf-8")
    sys.exit(code)


def run(*c, **k):
    print(">", *c, flush=True)
    code = subprocess.run([str(x) for x in c], cwd=repo, **k).returncode
    if code:
        finish(f"RESULT: failed with exit code {code}: {' '.join(map(str, c))[:200]}", 1)


def make(subset):
    options = ["-s", subset, "-rc", a.configuration, "-lc", "Release", "-hc", a.hosts, "-arch", ARCH, *(["-fsanitize", "address", "/p:UseNativeAotForComponents=false"] if a.sanitize else [])]
    run(*(["cmd", "/d", "/c", "build.cmd"] if WINDOWS else ["./build.sh"]), *options)


digest = lambda f: hashlib.sha256(f.read_bytes()).hexdigest()[:16]
make("clr+libs+host.native")
dotnet = repo / f".dotnet/dotnet{EXE}"
product = repo / f"artifacts/bin/coreclr/{SYSTEM}.{ARCH}.{a.configuration}"
testhost = next((repo / "artifacts/bin/testhost").glob(f"net*-{SYSTEM}-Release-{ARCH}"))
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
    response = work / f"{name}.rsp"
    response.write_text("\n".join(f'-r:"{f}"' for f in references))
    run(dotnet, "exec", sdk / "Roslyn/bincore/csc.dll", "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-langversion:preview", "-debug-", f"-out:{work / name}.dll", f"@{response}", here / f"{name}.cs")


PROGRAMS = ("HostAsk", "ExitCases", "ResolverAtExit")
for name in PROGRAMS:
    compile(name, managed)
compile("Bundle", [*(f for f in shared.glob("System*.dll") if ".Native" not in f.name), shared / "netstandard.dll", model])
shutil.copy2(model, work / model.name)
(work / "Bundle.runtimeconfig.json").write_text(json.dumps({"runtimeOptions": {"framework": {"name": "Microsoft.NETCore.App", "version": shared.name}, "rollForwardOnNoCandidateFx": 2}}))
apps = {}


def files_of(name):
    folder = work / "files" / name
    folder.mkdir(parents=True, exist_ok=True)
    shutil.copy2(work / f"{name}.dll", folder)
    (folder / f"{name}.runtimeconfig.json").write_text(json.dumps({"runtimeOptions": {"tfm": "net12.0", "includedFrameworks": [{"name": "Microsoft.NETCore.App", "version": version}]}}))
    pack = f"runtimepack.Microsoft.NETCore.App.Runtime.{RID}-{ARCH}/{version}"
    target = f".NETCoreApp,Version=v12.0/{RID}-{ARCH}"
    (folder / f"{name}.deps.json").write_text(json.dumps({"runtimeTarget": {"name": target, "signature": ""}, "compilationOptions": {}, "targets": {".NETCoreApp,Version=v12.0": {}, target: {
        f"{name}/1.0.0": {"dependencies": {pack.split("/")[0]: version}, "runtime": {f"{name}.dll": {}}},
        pack: {"runtime": {f.name: {"assemblyVersion": "12.0.0.0", "fileVersion": "42.42.42.42424"} for f in managed}}}},
        "libraries": {f"{name}/1.0.0": {"type": "project", "serviceable": False, "sha512": ""}, pack: {"type": "runtimepack", "serviceable": False, "sha512": ""}}}))
    return [*folder.iterdir(), *managed]


def bundles(variant):
    host = next(product.rglob(f"singlefilehost{EXE}"))
    say(f"- {variant}: {host.relative_to(repo).as_posix()}, {host.stat().st_size} bytes, sha256 {digest(host)}")
    for name, look in (*((n, "console") for n in PROGRAMS), *([("ExitCases", "gui")] if WINDOWS else [])):
        target = work / variant / (name if look == "console" else f"{name}-gui")
        run(dotnet, "exec", work / "Bundle.dll", host, work / f"{name}.dll", target, look, "single", *files_of(name))
        apps[variant, target.name] = target / f"{name}{EXE}"
        for s in (host.with_name(host.name + ".dbg"), *host.parent.rglob("singlefilehost.pdb"), *([host.with_name(host.name + ".dSYM")] if MAC else [])):
            if s.is_file():
                shutil.copy2(s, target)
    if a.long:
        # An installed .NET with the libraries of this host
        target = work / variant / "dotnet"
        shutil.copytree(testhost, target)
        for name in ("hostfxr.dll", "hostpolicy.dll"):
            new = next(f for f in sorted((repo / f"artifacts/bin/{RID}-{ARCH}.{a.hosts}").rglob(name)) if "test" not in str(f.relative_to(repo)).lower())
            for old in list(target.rglob(name)):
                shutil.copy2(new, old)
                say(f"- {variant}: {old.relative_to(target)} from {new.relative_to(repo)}, sha256 {digest(old)}")
        plain = next(f for f in (repo / f"artifacts/bin/{RID}-{ARCH}.{a.hosts}").rglob(f"apphost{EXE}"))
        target = work / variant / "installed"
        run(dotnet, "exec", work / "Bundle.dll", plain, work / "ExitCases.dll", target, "console", "host")
        shutil.copy2(work / "ExitCases.dll", target)
        (target / "ExitCases.runtimeconfig.json").write_text(json.dumps({"runtimeOptions": {"tfm": "net12.0", "framework": {"name": "Microsoft.NETCore.App", "version": version}}}))
        apps[variant, "installed"] = target / f"ExitCases{EXE}"
    if a.start:
        # The ordinary host for apps that need an installed .NET. It isn't the static one, so nothing may change
        plain = next(f for f in (repo / f"artifacts/bin/{RID}-{ARCH}.{a.hosts}").rglob(f"apphost{EXE}"))
        for look in ("console", "gui"):
            target = work / variant / f"plain-{look}"
            run(dotnet, "exec", work / "Bundle.dll", plain, work / "ExitCases.dll", target, look, "host")
            shutil.copy2(work / "ExitCases.dll", target)
            apps[variant, target.name] = target / f"ExitCases{EXE}"


def corerun_app(variant):
    """corerun of this build in a folder of its own, with the libraries of the framework"""
    target = work / variant / "corerun"
    shutil.copytree(framework, target)
    for f in product.iterdir():
        if f.is_file() and f.suffix in (".dll", ".exe"):
            shutil.copy2(f, target / f.name)
    shutil.copy2(work / "HostAsk.dll", target)
    say(f"- {variant}: corerun.exe, sha256 {digest(target / 'corerun.exe')}")
    return target / "corerun.exe"


bundles("after")
if a.cexit:
    apps["after", "corerun"] = corerun_app("after")
    changed = {repo / FILES[1]: ("fflush(NULL);", "_cexit();"), repo / "src/coreclr/hosts/corerun/corerun.cpp": ("::fflush(nullptr);", "::_cexit();")}
    for file, (old, new) in changed.items():
        text = file.read_text(encoding="utf-8")
        if text.count(old) != 1:
            finish(f"RESULT: {old} is {text.count(old)} times in {file.name}", 1)
        file.write_text(("#include <process.h>\n" if WINDOWS else "") + text.replace(old, new), encoding="utf-8")
    print(subprocess.run(["git", "diff"], cwd=repo, capture_output=True, text=True).stdout, flush=True)
    make("clr.native+host.native")
    bundles("cexit")
    apps["cexit", "corerun"] = corerun_app("cexit")
if a.exit or a.codes or a.one_code or a.start or a.long or any(x.startswith("before") for x in a.ask):
    if subprocess.run(["git", "cat-file", "-e", f"{BEFORE}^{{commit}}"], cwd=repo, capture_output=True).returncode:
        run("git", "fetch", "-q", "--depth", "1", "origin", BEFORE)
    run("git", "checkout", "-q", BEFORE, "--", *FILES)
    print(subprocess.run(["git", "diff", "--cached", "--stat"], cwd=repo, capture_output=True, text=True).stdout, flush=True)
    make("clr.native+host.native")
    bundles("before")
variants = [v for v in ("before", "after") if (v, "HostAsk") in apps]
clean = without_secrets({k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_", "COREHOST_", "MALLOC"))})
clean.update(DOTNET_DbgEnableMiniDump="0", DOTNET_MULTILEVEL_LOOKUP="0")
clean.update(x.split("=", 1) for x in a.set)
if a.sanitize:
    clean.update(ASAN_OPTIONS="detect_leaks=1:use_sigaltstack=0:handle_segv=0:allow_user_segv_handler=1:symbolize=1", ASAN_SYMBOLIZER_PATH=shutil.which("llvm-symbolizer") or "")
OVERWRITE = {"MallocScribble": "1", "MallocPreScribble": "1"} if MAC else {} if WINDOWS else {"MALLOC_PERTURB_": "165"}
symbols = [product / "PDB", product, product / "corehost", product / "corehost/PDB", *{f.parent for f in (repo / "artifacts/obj/coreclr").rglob("singlefilehost.pdb")}]
evidence = Evidence(out, [s for s in symbols if s.exists()], program="HostAsk" if not a.cexit else "", reports=6, dumps=2) if WINDOWS else None
if not WINDOWS and not MAC:
    subprocess.run("sudo apt-get install -y -q gdb > /dev/null; mkdir -p /tmp/hostcores; sudo sysctl -w kernel.core_pattern=/tmp/hostcores/core.%p; sudo sysctl -w kernel.yama.ptrace_scope=0", shell=True)
stacks = collections.Counter()


def gdb(title, *arguments):
    text = subprocess.run(["gdb", "-nx", "-batch", "-iex", "set debuginfod enabled off", "-ex", "set pagination off", "-ex", "bt 40", "-ex", "echo \\nALL THREADS\\n", "-ex", "thread apply all bt 40", *map(str, arguments)], capture_output=True, text=True, errors="replace").stdout
    text = "\n".join(l[:240] for l in text.splitlines() if not re.match(r"\[New LWP|warning:", l))
    (out / f"stack-{re.sub('[^a-z0-9]+', '-', title.lower())}.txt").write_text(text)
    print(f"=== STACK {title}", text[:9000], "=== END", sep="\n", flush=True)


def start(key, app, arguments, env, sink="file", group=None):
    """One process. Returns its exit code, or hang, and its output"""
    with lock:
        number = stacks["number"] = stacks["number"] + 1
    log, began = work / f"output-{number}.txt", time.time()
    command, keep = [str(app), *map(str, arguments)], stacks[key] < 2
    if not WINDOWS:
        command = ["bash", "-c", f"ulimit -c {'unlimited' if keep and not MAC and not a.sanitize else 0}; exec \"$0\" \"$@\"", *command]
    with open(log, "wb") as f:
        q = subprocess.Popen(command, cwd=work, env={**clean, **env}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE if sink == "pipe" else f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
        try:
            text = q.communicate(timeout=a.limit)[0] if sink == "pipe" else (q.wait(a.limit), b"")[1]
            code = q.returncode
        except subprocess.TimeoutExpired:
            code, text = "hang", b""
            with lock:
                stacks[key] += 1
                if stacks[key] <= 2 and WINDOWS:
                    print(evidence.hang(q.pid, key, log, key=key)[:30000], flush=True)
                elif stacks[key] <= 2 and not MAC:
                    gdb(f"{key} hang {number}", "-p", q.pid)
                elif stacks[key] <= 2:
                    print(subprocess.run(["sample", str(q.pid), "1", "-mayDie"], capture_output=True, text=True).stdout[:9000], flush=True)
            if WINDOWS:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True)
            else:
                try:
                    os.killpg(q.pid, signal.SIGKILL)
                except (PermissionError, ProcessLookupError):
                    pass
            q.communicate()
    text = (text if sink == "pipe" else log.read_bytes()).decode(errors="replace")
    log.unlink()
    core = pathlib.Path(f"/tmp/hostcores/core.{q.pid}")
    if not WINDOWS and core.exists():
        with lock:
            stacks[key] += 1
            if stacks[key] <= 2:
                gdb(f"{key} exit code {code}, {number}", app, core)
        subprocess.run(["sudo", "rm", "-f", str(core)])
    return code, text, time.time() - began


name_of = lambda code: code if isinstance(code, str) else "0xffffffff" if WINDOWS and code & 0xFFFFFFFF == 0xFFFFFFFF else str(code) if -256 <= code <= 256 or not WINDOWS else hex(code & 0xFFFFFFFF)
# 1. Threads look up assemblies when Main has returned
for plan in a.ask:
    variant, runs, memory = plan.split(":")
    app = {"corerun": "corerun", "resolver": "ResolverAtExit"}.get(memory, "HostAsk")
    env, key = OVERWRITE if memory in ("perturb", "resolver") else {}, f"HostAsk {variant} {memory}"
    counts, lookups, sanitizer = collections.Counter(), 0, collections.Counter()

    def ask(i):
        ms, threads = (20, 50)[i % 2], (1, 4)[i // 2 % 2]
        if counts["hangs", "seen"] >= 12:
            return False
        code, text, seconds = start(key, apps[variant, app], [*([apps[variant, app].parent / "HostAsk.dll"] if app == "corerun" else []), ms, threads, *([framework / "System.Linq.dll"] if app == "ResolverAtExit" else [])], {**env, **({"CORE_ROOT": str(apps[variant, app].parent)} if app == "corerun" else {})})
        report = re.search(r"ERROR: \w+Sanitizer: (.*)", text)
        with lock:
            counts[f"{ms} ms, {threads} threads", name_of(code)] += 1
            if code == "hang":
                counts["hangs", "seen"] += 1
            if report:
                sanitizer[re.sub(r"0x[0-9a-f]+", "X", report[1])[:90]] += 1
                if sum(sanitizer.values()) <= 2:
                    print(f"=== SANITIZER {key}", text[:9000], "=== END", sep="\n", flush=True)
            elif code != 100 and sum(n for (_, c), n in counts.items() if c != "100") <= 5:
                print(f"NOT ENDED WELL {key} {i}, {ms} ms, {threads} threads: {name_of(code)}, {seconds:.0f} s, output {text[-500:]}", flush=True)
        return bool(re.search(r"end [1-9]\d* (lookups|resolvers)", text))

    began = time.time()
    with ThreadPoolExecutor(4 if not MAC else 3) as pool:
        lookups = sum(pool.map(ask, range(int(runs))))
    counts.pop(("hangs", "seen"), None)
    codes = collections.Counter()
    for (_, code), n in counts.items():
        codes[code] += n
    say(f"- {key}: {sum(codes.values())} runs, exit codes {dict(codes)}; lookups before the end in {lookups}; {time.time() - began:.0f} s{f'; sanitizer {dict(sanitizer)}' if a.sanitize else ''}")
    for (setting, code), n in sorted(counts.items()):
        if code != "100":
            say(f"  - {setting}: {n} x {code}")
    if variant == "after" and (set(codes) != {"100"} or sanitizer):
        wrong.append(key)
# 2. Every way to end the process
CASES = [("return", 42), ("exit", 42), ("exit-thread", 42), ("exit-and-return", 42), ("exitcode", 42), ("foreground", 42), ("unhandled", 0), ("unhandled-thread", 0)]
if a.exit:
    seen = {}
    for case, code in CASES:
        for sink in ("pipe", "file"):
            for variant in variants:
                key, states = f"{case} {variant}", collections.Counter()

                def end(i):
                    if stacks[key + " hangs"] >= 4:
                        return
                    got, text, _ = start(key, apps[variant, "ExitCases"], [case, code], {}, sink)
                    stacks[key + " hangs"] += got == "hang"
                    lines, rest = len(re.findall(r"^line \d+ x{100}\r?$", text, re.M)), text.count("ProcessExit")
                    message = "expected" in text if case.startswith("unhandled") else "foreground done" in text if case == "foreground" else None
                    with lock:
                        states[f"code {name_of(got)}, {lines} lines, {rest} x ProcessExit" + ("" if message is None else f", its message {message}")] += 1

                with ThreadPoolExecutor(4 if not MAC else 3) as pool:
                    list(pool.map(end, range(a.exit)))
                seen[case, sink, variant] = states
                say(f"- {case} {code}, {sink}, {variant}: {dict(states)}")
            new = set(seen[case, sink, "after"]) - set(seen[case, sink, "before"]) if "before" in variants else set()
            if new or len(seen[case, sink, "after"]) != 1:
                wrong.append(f"{case} into a {sink}: {dict(seen[case, sink, 'after'])}")
if a.codes:
    for code in (0, 1, 255, -1, 259, -2147483648):
        got = {v: collections.Counter(name_of(start(f"code {v}", apps[v, "ExitCases"], ["return", code], {})[0]) for _ in range(10)) for v in variants}
        say(f"- return {code}: " + "; ".join(f"{v} {dict(c)}" for v, c in got.items()))
        if set(got["after"]) != {name_of(code & 0xFFFFFFFF if WINDOWS and code < 0 else code)}:
            wrong.append(f"return {code}: {dict(got['after'])}")
if a.one_code:
    code, runs = map(int, a.one_code.split(":"))
    seen = {v: collections.Counter() for v in variants}

    def one(variant):
        got, text, _ = start(f"code {code} {variant}", apps[variant, "ExitCases"], ["return", code], {})
        with lock:
            seen[variant][f"code {name_of(got)}, {len(re.findall(r'^line [0-9]+ x{100}', text, re.M))} lines"] += 1

    with ThreadPoolExecutor(4) as pool:
        list(pool.map(one, variants * runs))
    say(f"- return {code}, {runs} runs each: " + "; ".join(f"{v} {dict(c)}" for v, c in seen.items()))
# 2b. Windows: the same app and the same .NET through other forms of their paths
if a.long:
    deep = "\\".join(["d" * 60] * 5)
    share = lambda f: "\\\\localhost\\" + str(f)[0] + "$" + str(f)[2:]
    forms = {}
    for variant in variants:
        top = work / variant
        for name in ("ExitCases", "installed", "dotnet"):
            shutil.copytree(top / name, f"\\\\?\\{top}\\long\\{deep}\\{name}")
        for name in ("ExitCases", "installed", "dotnet"):
            long = f"{top}\\long\\{deep}\\{name}"
            forms[variant, name] = {"normal": str(top / name), "\\\\?\\": f"\\\\?\\{top / name}", "share": share(top / name), "\\\\?\\UNC\\": "\\\\?\\UNC" + share(top / name)[1:],
                                    "long": long, "long \\\\?\\": "\\\\?\\" + long, "long share": share(long), "long \\\\?\\UNC\\": "\\\\?\\UNC" + share(long)[1:]}
    say(f"- the share is reachable: {os.path.exists(share(work))}, length of the long folder {len(str(work / 'after' / 'long' / deep))}")
    good = 0
    TRIES = [("single-file app", f, "normal") for f in forms["after", "ExitCases"]] + [("installed app", f, "normal") for f in forms["after", "installed"]] + [("installed app", "normal", f) for f in forms["after", "dotnet"]] + [("dotnet app.dll", f, "normal") for f in forms["after", "installed"]] + [("dotnet app.dll", "normal", f) for f in forms["after", "dotnet"]]
    for kind, place, net in TRIES:
        got = {}
        for variant in variants:
            folder, installed = forms[variant, "ExitCases" if kind.startswith("single") else "installed"][place], forms[variant, "dotnet"][net]
            exe = f"{installed}\\dotnet.exe" if kind.startswith("dotnet") else f"{folder}\\ExitCases.exe"
            # CreateProcess doesn't start a long path without the prefix, the host still gets the arguments and variables as they are
            start_as = exe if len(exe) < 250 or exe.startswith("\\\\?") else "\\\\?\\UNC" + exe[1:] if exe.startswith("\\\\") else "\\\\?\\" + exe
            command = [exe, *([f"{folder}\\ExitCases.dll"] if kind.startswith("dotnet") else []), "return", "42"]
            try:
                r = subprocess.run(command, executable=start_as, cwd=work, env={**clean, "DOTNET_ROOT": installed, f"DOTNET_ROOT_{ARCH.upper()}": installed, "DOTNET_DISABLE_GUI_ERRORS": "1"}, stdin=subprocess.DEVNULL, capture_output=True, timeout=a.limit)
                code, text, errors = name_of(r.returncode), r.stdout.decode(errors="replace"), r.stderr.decode(errors="replace")
            except subprocess.TimeoutExpired:
                code, text, errors = "hang", "", ""
            except OSError as e:
                code, text, errors = "not started", "", str(e)
            got[variant] = (code, len(re.findall(r"^line [0-9]+ x{100}", text, re.M)), " ".join(errors.replace(f"\\{variant}\\", "\\V\\").split()))
        # Without the fix, a Debug or Checked host can hang at the end. Only a worse result counts
        same = got["before"] == got["after"] or got["after"][:2] == ("42", 200)
        good += got["after"][:2] == ("42", 200)
        say(f"- path, {kind}, app {place}, .NET {net}: after {got['after'][:2]} {got['after'][2][:160]}{'' if got['before'] == got['after'] else ', BEFORE ' + str(got['before'])[:200]}")
        if not same:
            wrong.append(f"path {kind} {place} {net}")
    say(f"- paths: {good} of {len(TRIES)} forms work with the change")
    if not good:
        wrong.append("no path works")
# 3. Windows: the trace, errors at the start, a GUI app
if a.start:
    def plain(text, variant):
        text = re.sub(re.escape(str(work / variant)), "WORK", text, flags=re.I).replace("\r", "")
        return re.sub(r"0x[0-9a-fA-F]+|\b[0-9A-F]{16}\b", "X", re.sub(r"\d{4}-\d\d-\d\d|\d\d:\d\d:\d\d(\.\d+)?( UTC| GMT)?|\w{3} \w{3} +\d+ \d{4}", "T", text))

    for app, args in (("ExitCases", ["return", 42]), ("ExitCases-gui", ["return", 42])):
        traces = {}
        for variant in variants:
            for i in range(5):
                file = work / f"trace-{variant}-{app}-{i}.txt"
                code, text, _ = start(f"trace {variant}", apps[variant, app], args, {"COREHOST_TRACE": "1", "COREHOST_TRACEFILE": str(file)})
                lines = plain(file.read_text(encoding="utf-8", errors="replace"), variant).splitlines() if file.exists() else []
                traces.setdefault(variant, collections.Counter())[code, len(lines), hashlib.sha256("\n".join(lines).encode()).hexdigest()[:12], (lines or ["no file"])[-1][:120]] += 1
                (out / f"trace-{variant}-{app}.txt").write_text("\n".join(lines), encoding="utf-8")
            say(f"- trace, {app}, {variant}: (code, lines, hash, last line) {dict(traces[variant])}")
        if set(traces["before"]) != set(traces["after"]):
            wrong.append(f"trace of {app}")
    # Damaged bundles: the end is missing, the header is overwritten
    for variant in variants:
        for name in ("ExitCases", "ExitCases-gui"):
            data = apps[variant, name].read_bytes()
            for kind, new in (("cut", data[:-3_000_000]), ("header", data[:-60_000] + b"\xff" * 60_000)):
                target = work / variant / f"{name}-{kind}"
                target.mkdir()
                (target / "ExitCases.exe").write_bytes(new)
                apps[variant, f"{name}-{kind}"] = target / "ExitCases.exe"
        for look in ("console", "gui"):
            (work / variant / f"plain-{look}/ExitCases.runtimeconfig.json").write_text(json.dumps({"runtimeOptions": {"tfm": "net12.0", "framework": {"name": "Microsoft.NETCore.App", "version": "99.0.0"}}}))
    import ctypes
    from ctypes import wintypes
    user = ctypes.windll.user32

    def windows_of(pid):
        """The titles of the windows of a process. An error dialog has the class #32770"""
        found, kind = [], ctypes.WINFUNCTYPE(wintypes.BOOL, wintypes.HWND, wintypes.LPARAM)

        def each(window, _):
            owner = wintypes.DWORD()
            user.GetWindowThreadProcessId(window, ctypes.byref(owner))
            if owner.value == pid and user.IsWindowVisible(window):
                title, name = ctypes.create_unicode_buffer(300), ctypes.create_unicode_buffer(100)
                user.GetWindowTextW(window, title, 300)
                user.GetClassNameW(window, name, 100)
                found.append((name.value, title.value))
            return True

        user.EnumWindows(kind(each), 0)
        return found

    (work / "empty").mkdir()
    STARTS = [(f"{n}-{k}", {}) for n in ("ExitCases", "ExitCases-gui") for k in ("cut", "header")] + [(f"plain-{l}", {"DOTNET_ROOT": str(r), "DOTNET_ROOT_X64": str(r)}) for l in ("console", "gui") for r in (testhost, work / "empty")] + [("ExitCases-gui", {})]
    for name, env in STARTS:
        for quiet in ("1", None):
            got = {}
            for variant in variants:
                q = subprocess.Popen([str(apps[variant, name]), "return", "42"], cwd=work, env={**clean, **env, **({"DOTNET_DISABLE_GUI_ERRORS": quiet} if quiet else {})}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.PIPE)
                try:
                    o, e = q.communicate(timeout=8)
                    code, dialog = name_of(q.returncode), []
                except subprocess.TimeoutExpired:
                    dialog = windows_of(q.pid)
                    for _ in range(5):  # closes the dialog like a click on No or on the cross
                        for w in dialog:
                            window = user.FindWindowW(w[0], w[1])
                            user.PostMessageW(window, 0x0111, 7, 0)
                            user.PostMessageW(window, 0x0010, 0, 0)
                        time.sleep(1)
                        if q.poll() is not None:
                            break
                    try:
                        o, e = q.communicate(timeout=10)
                        code = name_of(q.returncode) + " after the dialog was closed"
                    except subprocess.TimeoutExpired:
                        subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True)
                        o, e = q.communicate()
                        code = "waits"
                got[variant] = (code, tuple(dialog), len(re.findall(rb"^line ", o, re.M)), plain(e.decode(errors="replace"), variant))
            same = got["before"] == got["after"]
            label = f"{name}{' without .NET' if str(work / 'empty') in env.values() else ''}, {'no dialogs' if quiet else 'dialogs allowed'}"
            say(f"- start, {label}: {'the same' if same else 'DIFFERENT'}: code {got['after'][0]}, windows {got['after'][1]}, {got['after'][2]} lines, stderr {len(got['after'][3])} characters: {' '.join(got['after'][3].split())[:200]}")
            if not same:
                say(f"  - before: {got['before'][:3]} {' '.join(got['before'][3].split())[:400]}")
                wrong.append(f"start of {label}")
finish(f"RESULT: {'everything ends well with the change' if not wrong else 'NOT as expected with the change: ' + '; '.join(wrong)[:900]}", bool(wrong))
