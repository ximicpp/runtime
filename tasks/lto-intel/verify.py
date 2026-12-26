"""Compares the native code of a macOS Release build with LTO (0001) and without it: exceptions, GC, suspension, GC stress,
crash dumps, single-file apps, tests of the repository and stack overflows. The task builds with LTO, this script keeps
that build and builds the native code without LTO. The part "overflow" also builds both with the fix in fix/.

python verify.py --repo <runtime repo> --phase after --out <directory>
"""
import argparse, collections, ctypes, glob, os, pathlib, platform, re, shutil, subprocess, sys, tempfile, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
p.add_argument("--repo", required=True)
p.add_argument("--phase", required=True)
p.add_argument("--out", required=True)
p.add_argument("--core-root")
p.add_argument("--tests")
p.add_argument("--trees", default="baseservices,Exceptions,GC/API,GC/Features,GC/Coverage,Interop,Loader,async,reflection,Regressions,tracing")
p.add_argument("--least", type=int, default=300, help="the tests that must pass at least")
p.add_argument("--parts", default="cases,dumps,single,stress,overflow", help="also: tests")
p.add_argument("--minutes", type=int, default=45, help="time for the checks")
p.add_argument("--roots", nargs=2, help="use these two directories (without, with LTO) and build nothing")
a = p.parse_args()
parts = a.parts.split(",")

here, repo = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve()
arch = "arm64" if platform.machine() == "arm64" else "x64"
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True)
work = out / "work"
work.mkdir()
log = open(out / "summary.md", "w")


def say(text=""):
    print(text, flush=True)
    log.write(text + "\n")
    log.flush()


def finish(text):
    say(f"\nRESULT: {text}")
    sys.exit(0)


def native(to):
    """Copies the native files of the last build"""
    product = repo / f"artifacts/bin/coreclr/osx.{arch}.Release"
    files = [f for f in product.iterdir() if f.is_file() and (f.suffix == ".dylib" or f.name in ("corerun", "createdump"))]
    files += (product / "corerun",) if (product / "corerun") not in files else ()
    files += [f for d in repo.glob(f"artifacts/bin/native/*osx*{arch}*") if "Release" in d.name for f in d.glob("*.dylib")]
    for f in files:
        (to / f.name).unlink(missing_ok=True)
        shutil.copy2(f, to / f.name)


def build(name):
    started = time.time()
    if subprocess.run(["./build.sh", "-s", "clr.native+libs.native", "-c", "Release", "-rc", "Release", "-arch", arch], cwd=repo).returncode:
        finish(f"the build {name} failed")
    if not (work / name).exists():
        shutil.copytree(roots["lto"], work / name)
    roots[name] = work / name
    native(roots[name])
    print(f"Build {name}: {(time.time() - started) / 60:.0f} minutes", flush=True)


def git(*command):
    subprocess.run(["git", *command], cwd=repo, check=True)


if a.roots:
    roots = dict(zip(("base", "lto"), map(pathlib.Path, a.roots)))
else:
    roots = {"lto": work / "lto"}
    managed = [d for d in repo.glob(f"artifacts/bin/testhost/*osx*{arch}*/shared/Microsoft.NETCore.App/*") if d.is_dir() and "Release" in str(d)]
    if not managed:
        finish("the framework directory is missing")
    shutil.copytree(managed[0], roots["lto"])
    product = repo / f"artifacts/bin/coreclr/osx.{arch}.Release"
    shutil.copy2(product / "System.Private.CoreLib.dll", roots["lto"])
    native(roots["lto"])
    host = next(iter(product.rglob("singlefilehost")), None)
    if host:
        shutil.copy2(host, roots["lto"] / "singlefilehost")
    fix = next(iter((here / "fix").glob("*.patch")))
    if "overflow" in parts:
        git("apply", str(fix))
        build("lto-fix")
        git("apply", "-R", str(fix))
    git("checkout", "-q", "HEAD~1", "--", "eng", "src")
    build("base")
    host = next(iter(product.rglob("singlefilehost")), None)
    if host:
        shutil.copy2(host, roots["base"] / "singlefilehost")
    if "overflow" in parts:
        git("apply", str(fix))
        build("base-fix")
        git("apply", "-R", str(fix))
    if "small" in parts:
        # The stack of the overflow handler gets one page, so that the handler overflows it (issue 98477)
        source = repo / "src/coreclr/pal/src/exception/machexception.cpp"
        text = source.read_text()
        assert text.count("15 * 4096") == 1
        for name in ("small", "small-fix"):
            source.write_text(text)
            if name == "small-fix":
                git("apply", str(fix))
            source.write_text(source.read_text().replace("15 * 4096", "4096"))
            build(name)
        source.write_text(text)
pair = ("base", "lto")

say(f"{platform.machine()}, {subprocess.run(['sysctl', '-n', 'machdep.cpu.brand_string'], capture_output=True, text=True).stdout.strip()}, macOS {platform.mac_ver()[0]}\n")
for name, root in roots.items():
    say(f"- {name}: libcoreclr.dylib {(root / 'libcoreclr.dylib').stat().st_size:,} bytes")
if (roots["base"] / "libcoreclr.dylib").read_bytes() == (roots["lto"] / "libcoreclr.dylib").read_bytes():
    finish("both builds are the same file")

sdk = repo / ".dotnet"
csc = sorted(glob.glob(str(sdk / "sdk/*/Roslyn/bincore/csc.dll")))[-1]
references = work / "references.rsp"
references.write_text("\n".join(f'-r:"{f}"' for f in sorted(roots["lto"].glob("System*.dll")) if "Native" not in f.name))
model = next(iter(sorted(sdk.glob("sdk/*/Microsoft.NET.HostModel.dll"))))
for name in ("Lt", "So", "Bundle"):
    subprocess.run([str(sdk / "dotnet"), csc, "-nologo", "-nostdlib", "-optimize+", *([f"-r:{model}"] if name == "Bundle" else []), "-unsafe", "-nowarn:CS0649,CS8500,CS8892,CS1701,CS1702",
                    "-t:exe", f"@{references}", f"-out:{work / name}.dll", str(here / f"{name}.cs")], check=True, env={**os.environ, "DOTNET_ROOT": str(sdk)})

library = ctypes.CDLL("/usr/lib/libproc.dylib")
deadline = time.time() + a.minutes * 60


def footprint(pid):
    buffer = (ctypes.c_uint64 * 64)()
    return 0 if library.proc_pid_rusage(pid, 4, ctypes.byref(buffer)) else buffer[9]


def run(root, arguments, env=None, limit=300, exact=False, program=None):
    """Returns the exit code (or LIMIT: too slow or more than 3 GB) and the output"""
    environment = {} if exact else {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
    environment |= {"HOME": os.environ["HOME"], "PATH": "/usr/bin:/bin", **(env or {})}
    with tempfile.TemporaryFile() as file:
        started = time.time()
        process = subprocess.Popen(program or [str(roots[root] / "corerun"), str(work / arguments[0]) + ".dll", *arguments[1:]], env=environment, stdout=file, stderr=file, cwd=work)
        code = None
        while process.poll() is None:
            time.sleep(0.02)
            if footprint(process.pid) > 3e9 or time.time() - started > limit:
                code = "LIMIT"
                process.kill()
                process.wait()
        file.seek(0)
        text = re.sub(r"0x[0-9a-fA-F]+|\b\d+ GCs, longest \d+ ms|\(\d+\)", "#", file.read().decode(errors="replace"))
        return code or process.returncode, text


problems, skipped = [], []
CASES = ("nre nest native async suspend gc types alc locks u-throw u-nre u-div u-thread u-inner u-finally u-filter u-finalizer u-callback-nre "
         "u-callback-throw u-nativeav u-nativeav-try u-av u-failfast u-abort u-segv u-ill u-many u-handler u-sigterm").split()
SOME = "nre nest native suspend gc".split()
DEPTHS = (0, 320)


def late(name):
    if time.time() > deadline:
        skipped.append(name)
        return True
    return False


def compare(title, env, cases, times, limit=300, single=False):
    for case in cases:
        if late(f"{title} {case}"):
            continue
        results = {}
        for root in pair:
            program = [str(work / f"single-{root}" / "Lt"), case] if single else None
            results[root] = [run(root, ["Lt", case], {"DOTNET_DbgEnableMiniDump": "0", **env}, limit, program=program) for _ in range(times)]
        codes = {root: collections.Counter(str(code) for code, _ in r) for root, r in results.items()}
        same = {text for _, text in results["base"]} & {text for _, text in results["lto"]}
        if codes["base"] != codes["lto"]:
            problems.append(f"{title} {case}")
        if codes["base"] != codes["lto"] or not same:
            for root, r in results.items():
                (out / f"{title}-{case}-{root}.txt".replace(" ", "-")).write_text(r[0][1])
        say(f"| {title} | {case} | {dict(codes['base'])} | {dict(codes['lto'])} | {'same' if same else 'differs'} |")


TABLE = "\n| settings | case | without LTO | with LTO | output |\n|---|---|---|---|---|"
if "cases" in parts:
    say(TABLE)
    compare("default", {}, CASES, 3)
    for title, env in (("server GC", {"DOTNET_gcServer": "1", "DOTNET_GCHeapCount": "4"}), ("small gen0", {"DOTNET_GCgen0size": "0x40000"}),
                       ("no tiering", {"DOTNET_TieredCompilation": "0"}), ("no precompiled code", {"DOTNET_ReadyToRun": "0"})):
        compare(title, env, SOME, 2)

if "stress" in parts:
    say(TABLE)
    compare("GCStress 3", {"DOTNET_GCStress": "3"}, ["nest", *[c for c in CASES if c.startswith("u-") and c not in ("u-segv", "u-ill")]], 1, 600)

if "dumps" in parts:
    say("\nCrash dumps\n\n| case | without LTO | with LTO |\n|---|---|---|")
    for case in ("u-nre", "u-throw", "u-thread", "u-abort", "u-failfast", "u-callback-nre"):
        if late(f"dump {case}"):
            continue
        results = []
        for root in pair:
            name = work / f"core-{case}-{root}"
            code, _ = run(root, ["Lt", case], {"DOTNET_DbgEnableMiniDump": "1", "DOTNET_DbgMiniDumpType": "1", "DOTNET_DbgMiniDumpName": str(name)})
            results.append(f"{code}, {'dump' if name.exists() and name.stat().st_size > 1e6 else 'no dump'}")
            name.unlink(missing_ok=True)
        say(f"| {case} | {results[0]} | {results[1]} |")
        if results[0] != results[1]:
            problems.append(f"dump {case}")

if "single" in parts:
    if all((roots[r] / "singlefilehost").exists() for r in pair):
        (work / "Bundle.runtimeconfig.json").write_text('{"runtimeOptions":{"framework":{"name":"Microsoft.NETCore.App","version":"10.0.0"},"rollForward":"LatestMajor","rollForwardOnNoCandidateFx":2}}')
        shutil.copy2(model, work)
        environment = {**os.environ, "DOTNET_ROOT": str(sdk), "DOTNET_ROLL_FORWARD_TO_PRERELEASE": "1"}
        for r in pair:
            subprocess.run([str(sdk / "dotnet"), "exec", str(work / "Bundle.dll"), str(roots[r] / "singlefilehost"), str(roots[r]), str(work / "Lt.dll"), str(work / f"single-{r}"), arch], check=True, env=environment, stdout=subprocess.DEVNULL)
        say(TABLE)
        compare("single file", {}, [c for c in CASES if c != "alc"], 2, single=True)
    else:
        skipped.append("single-file apps, there is no host")

if "overflow" in parts:
    say("\nStack overflows while exceptions are handled, the start of the stack moves by 48 bytes per run\n")
    dump = {"DOTNET_DbgEnableMiniDump": "1", "DOTNET_DbgMiniDumpType": "1", "DOTNET_DbgMiniDumpName": str(work / "core-overflow")}
    for dumps in ({}, dump):
        for mode in ("finally",) if dumps else ("finally", "catch", "filter"):
            for root in [r for r in ("base", "lto", "base-fix", "lto-fix") if r in roots]:
                count, limits = collections.Counter(), []
                for depth in range(*DEPTHS, 2 if dumps else 1):
                    if late(f"overflow {mode} {root}{' with dumps' if dumps else ''} from depth {depth}"):
                        break
                    code, text = run(root, ["So", mode], {"PAD": "x" * (48 * depth), **dumps}, limit=60, exact=True)
                    kind = "trace" if "   at " in text else "message only" if "Stack overflow." in text else "silent"
                    count[f"{code} {kind}"] += 1
                    if code == "LIMIT":
                        limits.append(depth)
                    (work / "core-overflow").unlink(missing_ok=True)
                say(f"- {mode}, {root}{', with crash dumps' if dumps else ''}: {dict(count)}{f', did not end: {limits}' if limits else ''}")
                if limits and root.endswith("fix"):
                    problems.append(f"overflow {mode} {root} did not end")

if "small" in parts:
    say("\nThe stack of the overflow handler has only one page\n")
    for mode in ("finally", "catch", "filter", "plain"):
        for root in ("small", "small-fix"):
            count = collections.Counter()
            for depth in range(12):
                code, text = run(root, ["So", mode], {"PAD": "x" * (48 * depth)}, limit=60, exact=True)
                count[f"{code} {'trace' if '   at ' in text else 'message only' if 'Stack overflow.' in text else 'silent'}"] += 1
                if code == "LIMIT" and root == "small-fix":
                    problems.append(f"small {mode} {depth} did not end")
            say(f"- {mode}, {root}: {dict(count)}")

if "tests" in parts:
    git("checkout", "-q", "HEAD", "--", "eng", "src")
    trees = [t for t in a.trees.split(",") if (repo / "src/tests" / t).is_dir()]
    subprocess.run(["src/tests/build.sh", arch, "release", *(f"-tree:{t}" for t in trees)], cwd=repo, env={**os.environ, "BuildAllTestsAsStandalone": "true"}, check=True)
    layout = repo / f"artifacts/tests/coreclr/osx.{arch}.Release"
    core = {}
    for r in pair:
        core[r] = work / f"core-root-{r}"
        shutil.copytree(layout / "Tests/Core_Root", core[r], symlinks=True)
        [((core[r] / n).unlink(missing_ok=True), shutil.copy2(roots[r] / n, core[r] / n)) for n in
         ("libcoreclr.dylib", "libclrjit.dylib", "libclrgc.dylib", "libclrgcexp.dylib", "libSystem.Native.dylib", "corerun") if (roots[r] / n).exists()]
    scripts = sorted(f for f in layout.rglob("*.sh") if "Core_Root" not in f.parts and f.with_suffix(".dll").exists())

    def test(script, r):
        try:
            return subprocess.run(["bash", str(script)], cwd=script.parent, env={**os.environ, "CORE_ROOT": str(core[r])}, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, timeout=600).returncode
        except subprocess.TimeoutExpired:
            return "TIMEOUT"

    codes = {}
    for r in pair:
        with ThreadPoolExecutor(3) as pool:
            codes[r] = list(pool.map(lambda f: "not run" if time.time() > deadline else test(f, r), scripts))
    ran = min(sum(c in (0, 100) for c in codes[r]) for r in pair)
    if ran < a.least:
        problems.append(f"only {ran} tests passed, at least {a.least} expected")
    different = [(f, x, y) for f, x, y in zip(scripts, codes["base"], codes["lto"]) if x != y]
    # Tests that depend on timing: look at each one again, alone
    again = [(f, [test(f, "base") for _ in range(3)], [test(f, "lto") for _ in range(3)]) for f, x, y in different if "not run" not in (x, y)]
    say(f"\nTests of the repository: {len(scripts)}, without LTO {dict(collections.Counter(map(str, codes['base'])))}, with LTO {dict(collections.Counter(map(str, codes['lto'])))}")
    for f, x, y in again:
        say(f"- {f.stem}: again without LTO {x}, with LTO {y}")
        if set(x) != set(y):
            problems.append(f"test {f.stem}")

if skipped:
    say(f"\nNot run, no time left: {', '.join(skipped)}")
if problems:
    finish(f"differences: {', '.join(problems)}")
finish("no difference in exit codes" + (", but not complete" if skipped else ""))
