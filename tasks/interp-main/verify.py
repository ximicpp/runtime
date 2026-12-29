"""Checks a build of the interpreter that can get its bytecode from the JIT. A Release build is only checked for its files. With a Checked build
and tests, every test runs as compiled code, as interpreted code, and as interpreted code with the bytecode of the JIT.
Only the tests that fail with the bytecode of the JIT and not with the other one count as failures."""
from collections import Counter
import argparse, os, pathlib, re, shutil, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor, as_completed
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence, without_secrets

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--timeout", type=int, default=300)
p.add_argument("--jobs", type=int, default=3)
p.add_argument("--skip-il", action="store_true", help="do not run the IL tests")
p.add_argument("--repeat", nargs=2, default=("", 0), metavar=("TEST", "TIMES"), help="run this test more often as its project says")
p.add_argument("--late", type=int, default=0, metavar="TIMES", help="only run AssemblyOnDiskLate and show what keeps a context alive, Linux")
p.add_argument("--hunt-wait", default="0", help="milliseconds after each collection in --hunt")
p.add_argument("--concurrent", nargs=2, metavar=("KIND", "MINUTES"), help="only run ConcurrentLoads, as compiled and as interpreted code")
p.add_argument("--hunt-modes", default="", help="only these modes in --hunt, each with all runs, separated by commas")
p.add_argument("--hunt", nargs=2, metavar=("TEST", "TIMES"), help="only repeat this test and show the native stacks of crashes, Linux")
p.add_argument("--lookahead", action="store_true", help="also run every test with methods that are compiled ahead")
p.add_argument("--without-optimizer", action="store_true", help="only run the tests as interpreted code without the optimizer. Those that pass as compiled code have to pass")
p.add_argument("--jit-too", default="", help="this test must also pass as compiled code")
p.add_argument("--main", action="store_true", help="a build of main, it has no optimizer")
p.add_argument("--wait-repeat", type=int, default=0, metavar="TIMES", help="run the unload tests more often, without and with a longer wait")
p.add_argument("--wait-modes", default="old,new,new-background,new-ahead-only,new-lookahead", help="only these modes in --wait-repeat")
p.add_argument("--waits", default="0,30", help="only these waits in --wait-repeat. 00 is no wait, but the tests then show whether a late context goes away")
p.add_argument("--wait-tests", default="GenericVirtualMethod,ResolvedFromDifferentContext,AssemblyOnDisk,collectible-alc", help="only these tests in --wait-repeat")
p.add_argument("--all-modes", action="store_true", help="run every test in every mode, not only the tests of the interpreter")
p.add_argument("--ahead-repeat", nargs=2, default=("", 0), metavar=("TEST", "TIMES"), help="run this test more often, with methods that are compiled ahead")
p.add_argument("--scripts", action="store_true", help="run each test with the script of the repo, so with its arguments, variables and other programs")
p.add_argument("--first-call", action="store_true", help="only with the optimizer before the first call, not in the background")
p.add_argument("--at-least", type=int, default=1, metavar="TESTS", help="fail if fewer tests were built")
p.add_argument("--random", nargs=2, type=int, default=(0, 0), metavar=("PROGRAMS", "FIRST"), help="compile and run random programs, without --wait-repeat nothing else, half of them C# and half IL, with seeds from this one on")
p.add_argument("--abi", type=int, default=0, metavar="CALLS", help="only run JIT/Stress/ABI with this number of random signatures of each kind. Its script would skip it")
p.add_argument("--proof", default="", metavar="TESTS", help="only run these tests, 3 times in each setting: without inlining, with the default settings, in the background and before the first call. Names separated by commas, the end of a name is enough")
p.add_argument("--stress", default="", metavar="PARTS", help="only run these parts of stress.py with these numbers, for example callbounds:400,unload:1000,soak:60, or gcstress:100 for random programs with GCStress=3")
p.add_argument("--long-gc", action="store_true", help="also run the GC tests that take long, their scripts skip them otherwise")
p.add_argument("--gc-simulator", action="store_true", help="also run the GC simulator, its scripts skip it otherwise")
p.add_argument("--crash-dumps", default="", metavar="TEST", help="Windows: only repeat this test and show the native stacks of its crashes")
p.add_argument("--settings", default="background:1000", metavar="LIST", help="the settings for --crash-dumps, each NAME:TIMES, separated by commas")
p.add_argument("--second", default="", metavar="CORE_ROOT", help="another build, for the settings that start with release/")
p.add_argument("--second-host", default="", metavar="DIR", help="use the corerun of this other build for the settings that start with release/, with the same runtime")
p.add_argument("--beside", default="", metavar="CORE_ROOT", help="another build for the settings that start with main/, and with the corerun of --second-host for main-release/")
p.add_argument("--compare", default="", metavar="TEST ARGUMENTS", help="only run this test with these arguments, at the same time with this build and the one of --beside, interpreted without the optimizer and compiled")
p.add_argument("--rounds", type=int, default=0, help="for --compare: this many rounds of four interpreted runs, two with each build")
p.add_argument("--extra-modes", default="", help="these modes too for every test, separated by commas: all is without tiering, everything interpreted and optimized before the first call")
p.add_argument("--checked", default="", metavar="MODES", help="exactly these modes for every test instead of the usual ones, separated by commas")
p.add_argument("--osr-proof", action="store_true", help="first show that loops switch to optimized bytecode and that machine code is called directly")
p.add_argument("--folders", default="", help="only the tests of these folders, separated by commas, for a build that several jobs share")
p.add_argument("--second-name", default="Release")
p.add_argument("--only", default="", metavar="TESTS", help="only these tests, the last part of their names, separated by commas, in this order")
p.add_argument("--every-mode-for", default="", metavar="TESTS", help="run these tests in every mode, not only with the optimizer")
p.add_argument("--memory", type=float, default=0, metavar="GB", help="Linux: show the memory of each test and stop a test that needs more than this")
p.add_argument("--part", default="0/1", metavar="N/ALL", help="only every ALL-th test, from the N-th on")
p.add_argument("--group-test", help="GROUP:TEST, one test of a merged group")
a = p.parse_args()
WINDOWS = os.name == "nt"
# Not from platform.machine(), Python can be an emulated x64 program
MAC = sys.platform == "darwin"
system = "windows" if WINDOWS else "osx" if MAC else "linux"
products = next(d for c in ("Checked", "Release") for d in sorted((pathlib.Path(a.repo) / "artifacts/bin/coreclr").glob(f"{system}.*.{c}")) if (d / ("coreclr.dll" if WINDOWS else "libcoreclr.dylib" if MAC else "libcoreclr.so")).exists())
arch = products.name.split(".")[1]
out = pathlib.Path(a.out) / a.phase
out.mkdir(parents=True)
library = lambda n: f"{n}.dll" if WINDOWS else f"lib{n}.dylib" if MAC else f"lib{n}.so"
OPTIMIZER = library(f"clrjit_universal_interp_{arch}")
lines, failures, count = [], [], 0


def finish():
    result = f"RESULT: all {count} checks pass" if not failures else f"RESULT: {len(failures)} of {count} checks fail: " + ", ".join(failures[:20])
    (out / "summary.md").write_text("\n".join([products.name, "", *lines, "", result]) + "\n", encoding="utf-8")
    print(result)
    sys.exit(bool(failures))


for name in ("coreclr", "clrjit", *([] if a.main and products.name.endswith("Release") else ["clrinterpreter"]), *([] if a.main else [OPTIMIZER])):
    name = name if name == OPTIMIZER else library(name)
    count += 1
    found = (products / name).exists()
    print("ok  " if found else "FAIL", name, flush=True)
    lines.append(f"- {name}: {'built' if found else 'MISSING'}")
    if not found:
        failures.append(name)
core_root, tests = pathlib.Path(a.core_root), pathlib.Path(a.tests)
if failures or not core_root.exists():
    finish()

if (products / OPTIMIZER).exists():
    shutil.copy2(products / OPTIMIZER, core_root / OPTIMIZER)
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
second = pathlib.Path(a.second) / corerun.name
if a.second_host:
    second = core_root / "corerun-release.exe"
    shutil.copy2(next(pathlib.Path(a.second_host).rglob("corerun.exe")), second)
    print("two hosts for the same runtime:", {f.name: f.stat().st_size for f in (corerun, second)}, flush=True)
hosts = {"release/": second}
if a.beside:
    hosts["main/"], hosts["main-release/"] = (pathlib.Path(a.beside) / n for n in ("corerun.exe", "corerun-release.exe"))
    if a.second_host:
        shutil.copy2(second, hosts["main-release/"])
    else:
        del hosts["main-release/"], hosts["release/"]
    print("the build beside this one:", [(str(f), f.stat().st_size) for f in hosts.values()], flush=True)
kits = [pathlib.Path(p) / "Windows Kits/10/Debuggers" / products.name.split(".")[1] / "cdb.exe" for p in (os.environ.get("ProgramFiles(x86)", "C:/"), os.environ.get("ProgramFiles", "C:/"))]
cdb = next((k for k in kits if k.exists()), None) if WINDOWS else None
base = without_secrets({k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))})
evidence = Evidence(out, [products, products / "PDB", core_root, core_root / "PDB"])
base.update(CORE_ROOT=str(core_root), CORE_LIBRARIES=str(core_root), DOTNET_DbgEnableMiniDump="0")
if a.long_gc:
    base["RunningLongGCTests"] = "1"
if a.gc_simulator:
    base["RunningGCSimulatorTests"] = "1"
INTERPRET = {"DOTNET_InterpMode": "1", "DOTNET_Interpreter": "*"}
OLD = INTERPRET
KNOWN = {("Runtime_100437", "new-background"): "The thread that optimizes a method keeps its assembly alive for a moment",
         ("arrres_il_r", "new"): "Expects that an object can be collected right after its last use, that is not guaranteed",
         ("lifetime1", "new"): "Expects that an object can be collected right after its last use, that is not guaranteed"}
# These collect ten times without waiting and then expect that an assembly was unloaded
UNLOAD = ("GenericVirtualMethod", "ResolvedFromDifferentContext", "CollectibleStatics", "Delegates", "ByRefLocals", "CollectibleTLSStaticCollection", "collectible-alc")
KNOWN.update({("rejit", mode): "The test expects that nothing is compiled twice. It passes with the default threshold" for mode in ("new-background", "new-lookahead")})
KNOWN.update({(name, "new-background"): "The thread that optimizes a method keeps its assembly alive for a moment" for name in UNLOAD})
# The optimizer compiles every method, before its first call or in the background after it
# A test of the optimizer expects that this assembly is excluded
NEW = {**INTERPRET, "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1", "DOTNET_InterpTieringExcludeAssemblies": "InterpreterOptimizerExcludedLib"}
MODES = {"jit": {}, "old": OLD, "new": NEW, "new-background": {**NEW, "DOTNET_InterpTieredCompilation": "1"}, "project": {}}
CHECKED = ["new", "new-background"]
if a.lookahead:
    MODES["new-lookahead"] = {**MODES["new-background"], "DOTNET_InterpLookahead": "2"}
    CHECKED.append("new-lookahead")
    # Compile-ahead without the optimizer in the background, only for --wait-repeat
    MODES["new-ahead-only"] = {**MODES["new-background"], "DOTNET_InterpTieredCompilation": "0", "DOTNET_InterpLookahead": "2"}
# Interpret the framework too
MODES["all"] = {**MODES["new"], "DOTNET_InterpMode": "3"}
CHECKED += [m for m in a.extra_modes.split(",") if m]
if a.without_optimizer:
    CHECKED = ["old"]
if a.first_call:
    CHECKED = ["new"]
# As a user gets it: in the background, with the normal number of calls before a method is optimized
MODES["default"] = {**INTERPRET, "DOTNET_InterpTieredCompilation": "1"}
MODES["default-lookahead"] = {**MODES["default"], "DOTNET_InterpLookahead": "2"}
# Optimized before the second, the third and the seventh call: one call counts 0x20, and the numbers are hexadecimal
for limit in ("40", "60", "E0"):
    MODES[f"sync{limit}"] = {**NEW, "DOTNET_InterpTieringThreshold": limit}
# Every loop switches to optimized bytecode at its 7th iteration
MODES["osr7"] = {**INTERPRET, "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpOSRStress": "7"}
# At the first iteration
MODES["osr1"] = {**MODES["osr7"], "DOTNET_InterpOSRStress": "1"}
if a.checked:
    CHECKED = a.checked.split(",")
for mode in ("old", "new", "new-background"):
    MODES[f"{mode}-gcstress"] = {**MODES[mode], "DOTNET_GCStress": "3"}
REFERENCE = "jit" if a.without_optimizer else "old"


PREFIX = []


def kinds(results, title):
    """Why every failed run failed: the exception and the first line of the test in its stack. Shows a whole output of each kind"""
    found, lines = Counter(), []
    for code, text in results:
        problem = "Failed to unload alc1, " * ("Failed to unload alc1" in text) + "Failed to unload alc2, " * ("Failed to unload alc2" in text) + next((re.sub(r"Context \d+ did", "Context N did", l.strip())[:160] for l in text.splitlines() if re.match(r"\S*(Exception|Error)\b.*", l) or "Fatal error" in l), "no exception")
        problem = re.sub(r"Values differ.*", "Values differ", problem)
        place = next((m[1] for m in re.finditer(r"[\\/]src[\\/]tests[\\/].*?([^\\/:]+\.cs:line \d+)", text)), "no place")
        kind = f"exit code {code}, {problem}, {place}"
        found[kind] += 1
        if found[kind] == 1:
            print(f"=== FIRST OF ITS KIND {title}: {kind}", text[:20000], "=== end of the output", sep="\n", flush=True)
    for kind, number in found.most_common():
        lines.append(f"\n    - KIND {number} x {kind}")
    return "".join(lines)


def machine_state():
    """Disk, memory, limits and the other runs, at the moment when a run failed"""
    try:
        import resource
        disk = os.statvfs(base.get("TMPDIR", "/tmp"))
        memory = {l.split(":")[0]: l.split(":")[1].strip() for l in open("/proc/meminfo")}
        programs_now = sum(1 for d in pathlib.Path("/proc").glob("[0-9]*/comm") if d.read_text(errors="replace").strip() == "corerun")
        return (f"\nSTATE: free disk {disk.f_bavail * disk.f_frsize >> 20} MB, free inodes {disk.f_favail}, memory available {memory['MemAvailable']} of {memory['MemTotal']}, swap free {memory['SwapFree']}, "
                f"open files limit {resource.getrlimit(resource.RLIMIT_NOFILE)}, processes limit {resource.getrlimit(resource.RLIMIT_NPROC)}, open files of the machine {open('/proc/sys/fs/file-nr').read().split()}, "
                f"pids.max {[(str(x), x.read_text().strip()) for x in pathlib.Path('/sys/fs/cgroup').glob('**/pids.max') if 'hosted' in str(x) or 'runner' in str(x) or 'user' in str(x)][:6]}, threads-max {open('/proc/sys/kernel/threads-max').read().strip()}, "
                f"load {open('/proc/loadavg').read().strip()}, other runs of corerun {programs_now}, {os.cpu_count()} processors\n")
    except Exception as error:
        return f"\nSTATE: unknown, {error!r}\n"


skipped, excused_abi, direct = {}, [], set()


def watch(process, title):
    """Waits for the test and measures its largest program every second"""
    start, top = time.time(), 0
    try:
        while True:
            if time.time() - start > a.timeout:
                raise subprocess.TimeoutExpired(title, a.timeout)
            try:
                return process.wait(1)
            except subprocess.TimeoutExpired:
                pass
            now = 0
            for d in pathlib.Path("/proc").glob("[0-9]*"):
                try:
                    if (d / "comm").read_text().strip() == "corerun" and os.getpgid(int(d.name)) == process.pid:
                        now = max(now, int(re.search(r"VmRSS:\s+(\d+)", (d / "status").read_text())[1]) / 2**20)
                except (OSError, TypeError):
                    pass
            top = max(top, now)
            if now > a.memory:
                os.killpg(process.pid, 9)
                process.wait()
                return "memory"
    finally:
        memory[title] = f"{top:.1f} GB, {time.time() - start:.0f} s"
        print(f"memory {title}: {memory[title]}", flush=True)


memory = {}


def run(name, dll, mode, extra={}, arguments=()):
    # A repeated run never overwrites the output of the first one
    log = next(l for i in range(10**6) if not (l := out / (f"{name}.{mode}.log" if i == 0 else f"{name}.{mode}.again{i}.log")).exists())
    script = dll.with_suffix(".cmd" if WINDOWS else ".sh") if a.scripts and set(extra) <= {"DOTNET_JitNoInline", "DOTNET_TieredCompilation", "DOTNET_JitDisasmSummary", "DOTNET_JitStdOutFile"} and not arguments and name_has_script(dll) else None
    program = next((p for h, p in hosts.items() if name.startswith(h.replace("/", "."))), corerun)
    command = [*PREFIX, str(program), str(dll), *arguments] if not script else ["cmd", "/d", "/c", str(script)] if WINDOWS else ["bash", str(script)]
    # A test that was stopped while its program was compiled leaves this directory, the next run would wait for it
    if script and (dll.parent / "lock").is_dir():
        shutil.rmtree(dll.parent / "lock", ignore_errors=True)
    start = time.time()
    with open(log, "wb") as f:
        process = subprocess.Popen(command, stdin=subprocess.DEVNULL, cwd=pathlib.Path(dll).parent, env={**base, "CORE_ROOT": str(program.parent), "CORE_LIBRARIES": str(program.parent), **MODES[mode], **extra}, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
        try:
            code = process.wait(a.timeout) if not a.memory else watch(process, f"{name} {mode}")
        except subprocess.TimeoutExpired:
            # What does it wait for? Before anything is ended
            evidence.hang(process.pid, f"{name} {mode}", log, key=name)
            if WINDOWS:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
            else:
                os.killpg(process.pid, 9)
            process.wait()
            code = "timeout"
    if script and code not in ("timeout", "memory"):
        # The script returns 0 or 1. The exit code of the test is in its output, some tests expect another one than 100
        text = log.read_text(errors="replace")
        actual, reason = re.findall(r"^Actual: *(-?\d+)", text, re.M), re.search(r"SKIPPING EXECUTION.*", text)
        if code == 0 and reason and "TieredCompilation" in reason[0] and "DOTNET_TieredCompilation" not in extra:
            return run(name, dll, mode, {**extra, "DOTNET_TieredCompilation": "0"})
        if code == 0 and reason:
            skipped[f"{name}/{mode}"] = reason[0].strip()
            return True, "skipped", "", round(time.time() - start, 1), text
        if code == 0 and "END EXECUTION" not in text and "Microsoft.NETCore.App" in text or "dotnet: command not found" in text:
            # The tool that compares machine code needs another .NET. The test itself does not, so without its script
            direct.add(name)
            own = variables(dll)
            return run(name, dll, mode, {"UNUSED": "1", "DOTNET_TieredCompilation": "0", **{k: v for k, v in own.items() if not k.startswith("DOTNET_Interp")}, **extra})
        if code == 0 and "END EXECUTION - PASSED" in text:
            code = 100
        else:
            code = int(actual[-1]) if actual and actual[-1] not in ("0", "100") else f"script {code}"
    if code not in (100, "timeout", "memory") and not (a.crash_dumps or a.hunt or a.late):
        # On the first failure and on every later one, no output is overwritten
        evidence.crash(f"{name} {mode}", start, log, wait=15 if MAC and isinstance(code, int) and (code < 0 or code > 128) else 0, key=name)
    state = machine_state() if code != 100 and a.hunt and not WINDOWS else ""
    text = log.read_text(errors="replace") + state
    first = next((l.strip() for l in text.splitlines() if re.search(r"Assert failure|ASSERT FAILED|Assertion failed|interpjit: (error|cannot)", l)), "")
    if code != 100 and mode in (*CHECKED, "project") and not a.hunt and not a.late and not name.startswith("random-"):
        print(f"--- {name} {mode}, exit code {code}, end of the output:", *(l[:300] for l in text.splitlines()[-20:]), "---", sep="\n", flush=True)
    for line in re.findall(r"^ALLOC .*", text, re.M):  # how long a test waited for the optimizer
        print(f"{name} {mode} {line.strip()}", flush=True)
    if code == 100 and not extra:
        log.unlink()
    elif len(text) > 200000:
        log.write_text(text[:100000] + "\n...\n" + text[-100000:], encoding="utf-8")
    shown = f"0x{code & 0xFFFFFFFF:08X}" if WINDOWS and isinstance(code, int) and code != 100 else str(code)
    return code == 100, shown, first[:200], round(time.time() - start, 1), text


# Every test that has a script. Interpreter.dll is the program that InterpreterTester starts
programs = {}
for script in tests.rglob("*.cmd" if WINDOWS else "*.sh"):
    dll = script.with_suffix(".dll")
    if dll.exists() and core_root not in script.parents:
        programs[str(dll.relative_to(tests).with_suffix("")).replace("\\", ".").replace("/", ".")] = dll
if WINDOWS:
    # Its project does not support Windows, the runtime writes no crash report there
    programs = {name: dll for name, dll in programs.items() if not name.endswith(".InterpreterCrashReport")}
part, parts = map(int, a.part.split("/"))
if parts > 1:
    print(len(programs), "tests in all parts", flush=True)
    programs = dict(sorted(programs.items())[part::parts])
if a.folders:
    programs = {name: dll for name, dll in programs.items() if name.startswith(tuple(x.replace("/", ".") + "." for x in a.folders.split(",")))}
if a.only:
    programs = {name: dll for name, dll in programs.items() if name.split(".")[-1] in a.only.split(",")}
for dll in tests.rglob("Interpreter.dll"):
    if dll.parent.name == "InterpreterTester":
        programs["Interpreter"] = dll


def variables(dll):
    """The variables that the project of a test sets, from its script. Its other lines that set variables are indented, they only apply to
    special runs, as DOTNET_Interpreter for RunInterpreter"""
    text = dll.with_suffix(".cmd" if WINDOWS else ".sh").read_text(errors="replace") if name_has_script(dll) else ""
    return {k: v.strip().strip("'\"") for k, v in re.findall(r"^(?:set|export) (DOTNET_\w+)=([^\"\r\n]*)", text, re.M) if "%" not in v and "$" not in v}


def name_has_script(dll):
    return dll.with_suffix(".cmd" if WINDOWS else ".sh").exists()


def compiler(work):
    dotnet = pathlib.Path(a.repo) / ".dotnet" / ("dotnet.exe" if WINDOWS else "dotnet")
    csc = next((pathlib.Path(a.repo) / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
    references = work / "references.rsp"
    references.write_text("\n".join(f'-r:"{f}"' for pattern in ("System.*.dll", "Microsoft.*.dll") for f in core_root.glob(pattern) if ".Native" not in f.name))
    return lambda source, target, kind, *more: subprocess.run([str(dotnet), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-o+", "-unsafe", f"-t:{kind}", f"-out:{target}", f"@{references}", *more, str(source)], capture_output=True, text=True, errors="replace", timeout=300)


def stress():
    """Builds the programs of stress.py from their sources and runs its parts, each "NAME:NUMBER" """
    here, work = pathlib.Path(__file__).resolve().parent / "stress", out / "work"
    (work / "stress").mkdir(parents=True)
    (work / "callbounds").mkdir()
    (work / "native").mkdir()
    shutil.copy2(here / "stress.py", work)
    compile_any = compiler(work)
    compile_cs = lambda *m: compile_any(*m, "-langversion:preview")
    parts = [(p.split(":")[0], int(p.split(":")[1])) for p in a.stress.split(",")]
    made = [(here / "Stress.cs", work / "stress/stress.dll", "exe"), (here / "Plug.cs", work / "stress/plug.dll", "library")]
    number = dict(parts).get("callbounds", 0)
    if number:
        source = work / "source"
        source.mkdir()
        seeds = range(1000, 1000 + number)
        with ThreadPoolExecutor(os.cpu_count()) as pool:
            for done in pool.map(lambda s: subprocess.run([sys.executable, "-I", str(here / "genbound.py"), str(s), str(source)], capture_output=True, text=True), seeds):
                if done.returncode:
                    raise Exception(done.stderr)
        native = source / "cbnative.c"
        native.write_text((here / "cbnative-head.c").read_text() + "".join((source / f"n{s}.c").read_text() for s in seeds))
        cc = next((c for c in (shutil.which("clang"), r"C:\Program Files\LLVM\bin\clang.exe") if c and pathlib.Path(c).exists()), "clang") if WINDOWS else "cc"
        command = [cc, "-shared", *([f"--target={'aarch64' if arch == 'arm64' else 'x86_64'}-pc-windows-msvc"] if WINDOWS else ["-fPIC"]), "-O1", "-w", "-o", str(work / "native" / (library('cbnative'))), str(native)]
        done = subprocess.run(command, capture_output=True, text=True, errors="replace")
        print("native library:", " ".join(command), "exit code", done.returncode, (done.stdout + done.stderr)[-3000:], flush=True)
        if done.returncode:
            failures.append("the native library was not compiled")
        made.append((here / "taildrv.cs", work / "callbounds/taildrv.dll", "exe"))
        made += [(source / f"a{s}.cs", work / f"callbounds/a{s}.dll", "library") for s in seeds]
        with ThreadPoolExecutor(os.cpu_count()) as pool:
            list(pool.map(lambda m: compile_cs(*m), made))
        made += [(source / f"m{s}.cs", work / f"callbounds/m{s}.dll", "exe") for s in seeds]
    with ThreadPoolExecutor(os.cpu_count()) as pool:
        for m, done in zip(made, pool.map(lambda m: m[1].exists() or compile_cs(*m, *([f"-r:{work / 'callbounds' / m[0].name.replace('m', 'a', 1).replace('.cs', '.dll')}"] if m[1].parent.name == "callbounds" and m[1].name[0] == "m" else [])), made)):
            if not m[1].exists():
                print(f"{m[0].name} was not compiled", (done.stdout + done.stderr)[-1500:], flush=True)
                failures.append(f"{m[0].name} was not compiled")
    print(len(made), "programs compiled", flush=True)
    fixed_programs(compile_cs, work)
    for name, number in parts:
        if name == "gcstress":
            random_programs(number, 5000000, ("new-gcstress", "new-background-gcstress"))
            continue
        global count
        count += 1
        option = {"callbounds": "--count", "tailcalls": "--count", "unload": "--rounds", "soak": "--minutes"}[name]
        process = subprocess.Popen([sys.executable, "-u", str(work / "stress.py"), name, "--core-root", str(core_root), option, str(number), "--out", str(out / "stress-out"), "--native", str(work / "native")], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, encoding="utf-8", errors="replace", env=base)
        for line in process.stdout:
            print(line, end="", flush=True)
            if line.startswith("RESULT") or name == "soak":
                lines.append("- " + line.rstrip().replace("RESULT ", ""))
        if process.wait():
            failures.append(f"stress {name}")


def fixed_programs(compile_cs, work):
    global count
    # Exceptions, filters and finally blocks while the frames of the interpreter grow. Their output is fixed
    for source in sorted((pathlib.Path(__file__).resolve().parent / "random/frames").glob("*.cs")):
        dll = work / f"{source.stem}.dll"
        built = compile_cs(source, dll, "exe")
        if not dll.exists():
            failures.append(f"{source.stem} was not compiled")
            print((built.stdout + built.stderr)[-3000:], flush=True)
            continue
        found = {m: run(f"random-{source.stem}", dll, m, {"DOTNET_TieredCompilation": "0"} if m == "jit" else {"UNUSED": "1"}, ("24", "80"))[1::3] for m in ("jit", "old", "new", "new-background")}
        for m, (code, text) in found.items():
            count += 1
            right = code == "100" and text.strip() and text == found["jit"][1]
            lines.append(f"- {source.stem} 24 80, {m}: exit code {code}, {'as compiled' if right else 'DIFFERENT'}")
            print(lines[-1], flush=True)
            if not right:
                failures.append(f"{source.stem}/{m}")
                print("=== output", text[-6000:], "=== compiled", found["jit"][1][-3000:], sep="\n", flush=True)


def random_programs(number, first, checked=("new", "new-background")):
    """Every line of a program is the result of one method. With the optimizer it has to be the one of the interpreter without it or the
    one of compiled code: these two differ in known cases, and a method that the JIT rejects runs without the optimizer"""
    here, work = pathlib.Path(__file__).resolve().parent / "random", out / "work"
    work.mkdir(exist_ok=True)
    compile_cs = compiler(work)
    ilasm = next(f for f in products.rglob("ilasm.exe" if WINDOWS else "ilasm") if f.is_file())
    result = compile_cs(here / "Hlp.cs", work / "Hlp.dll", "library")
    if not (work / "Hlp.dll").exists():
        failures.append("the helper of the random programs was not compiled")
        print(result.stdout[-3000:])
        return
    reference = {"DOTNET_TieredCompilation": "0"}
    global count
    if "new" in checked:
        fixed_programs(compile_cs, work)

    def one(i):
        seed, kind = first + i, ("csharp", "il1", "csharp", "il2")[i % 4]
        source, dll = work / f"{seed}.{'cs' if kind == 'csharp' else 'il'}", work / f"{seed}.dll"
        made = subprocess.run([sys.executable, str(here / f"{kind}.py"), str(seed), "40"], capture_output=True, text=True, env={**os.environ, "PYTHONIOENCODING": "utf-8", **({"SF": "0"} if seed % 8 < 4 else {})}, encoding="utf-8")
        source.write_text(made.stdout, encoding="utf-8")
        built = compile_cs(source, dll, "exe") if kind == "csharp" else subprocess.run([str(ilasm), "-quiet", "-nologo", "-dll", f"-output:{dll}", str(source)], capture_output=True, text=True, errors="replace")
        if not dll.exists():
            return kind, seed, "not compiled", (made.stderr + built.stdout + built.stderr)[-1500:], 0
        arguments, texts = ("11", "6") if kind == "csharp" else ("1",), {}
        for mode in ("jit", "old", *checked):
            code, text = run(f"random-{seed}", dll, mode, reference if mode == "jit" else {"UNUSED": "1"}, arguments)[1::3]
            # The output of an unhandled exception or assertion differs from run to run, the exit code does not
            texts[mode] = [l for l in text.splitlines() if re.match(r"M\d+ ", l)] + [f"exit code {code}"]
            (out / f"random-{seed}.{mode}.log").unlink(missing_ok=True)
            if mode.endswith("gcstress") and code == "timeout":
                return kind, seed, f"{mode} not finished", "", 0
            if mode.startswith("new"):
                full = text
                wrong = [] if len(texts[mode]) in (len(texts["old"]), len(texts["jit"])) else [f"{len(texts[mode])} lines"]
                for n, line in enumerate(texts[mode]):
                    if not any(n < len(texts[m]) and texts[m][n] == line for m in ("old", "jit")):
                        wrong.append(f"{line!r}, without the optimizer {texts['old'][n:n + 1]}, compiled {texts['jit'][n:n + 1]}")
                if wrong and mode.endswith("gcstress"):
                    # Does the same happen without the optimizer?
                    other = run(f"random-{seed}", dll, "old-gcstress", {"UNUSED": "1"}, arguments)
                    full += f"\n--- the same without the optimizer: exit code {other[1]}\n" + other[4][-1500:]
                if wrong:
                    return kind, seed, f"{mode} differs", "\n".join(wrong[:8]) + "\n--- output\n" + full[-2500:], len(texts[mode])
        for f in (source, dll):
            f.unlink()
        lines_ = len(texts[checked[0]])
        if texts["jit"] == texts["old"]:
            return kind, seed, "same", "", lines_
        return kind, seed, "same as one of the two", f"{sum(x != y for x, y in zip(texts['jit'], texts['old']))} lines", lines_

    results, methods = Counter(), Counter()
    with ThreadPoolExecutor(os.cpu_count()) as pool:
        for future in as_completed([pool.submit(one, i) for i in range(number)]):
            kind, seed, state, text, n = future.result()
            results[(kind, state)] += 1
            methods[kind] += n
            if state not in ("same", "same as one of the two") and not state.endswith("not finished"):
                print(f"=== {kind} {seed}: {state}", text, sep="\n", flush=True)
                failures.append(f"random {kind} {seed} {state}")
            if sum(results.values()) % 100 == 0:
                print(sum(results.values()), "programs", dict(results), flush=True)
    count += number
    lines.extend(f"- random programs, {k}, {s}: {n}" for (k, s), n in sorted(results.items()))
    lines.append(f"- {number} random programs with seeds from {first} on, results of methods: {dict(methods)}")


def crash_dumps(test, settings):
    """Windows: runs a test often, each setting is NAME:TIMES. Keeps full dumps of crashes and shows the native stacks of all threads"""
    import ctypes
    import winreg
    dumps = out / "dumps"
    dumps.mkdir()
    with winreg.OpenKey(winreg.HKEY_LOCAL_MACHINE, r"HARDWARE\DESCRIPTION\System\CentralProcessor\0") as key:
        lines.append(f"- machine: {winreg.QueryValueEx(key, 'ProcessorNameString')[0].strip()}, {os.cpu_count()} processors")
        print(lines[-1], flush=True)
    # Error reporting writes the dumps. The programs inherit the error mode, and the machine's service can have turned the reports off
    ctypes.windll.kernel32.SetErrorMode(0)
    with winreg.CreateKeyEx(winreg.HKEY_LOCAL_MACHINE, r"SOFTWARE\Microsoft\Windows\Windows Error Reporting", 0, winreg.KEY_ALL_ACCESS | winreg.KEY_WOW64_64KEY) as key:
        winreg.SetValueEx(key, "DontShowUI", 0, winreg.REG_DWORD, 1)
        winreg.SetValueEx(key, "Disabled", 0, winreg.REG_DWORD, 0)
        for host in ("corerun.exe", "corerun-release.exe"):
            with winreg.CreateKeyEx(key, rf"LocalDumps\{host}", 0, winreg.KEY_ALL_ACCESS | winreg.KEY_WOW64_64KEY) as local:
                winreg.SetValueEx(local, "DumpFolder", 0, winreg.REG_EXPAND_SZ, str(dumps))
                winreg.SetValueEx(local, "DumpType", 0, winreg.REG_DWORD, 2)
                winreg.SetValueEx(local, "DumpCount", 0, winreg.REG_DWORD, 6)
    print("debugger:", cdb, flush=True)
    symbols = f"{products};{products / 'PDB'};{core_root};{core_root / 'PDB'};srv*C:\\symbols*https://msdl.microsoft.com/download/symbols"
    name, dll = next((n, d) for n, d in programs.items() if n.split(".")[-1] == test)
    variants = {"background": ("new-background", {}), "background-noinline": ("new-background", {"DOTNET_JitNoInline": "1"}), "background-default-threshold": ("default", {}),
                "background-idle-at-exit": ("new-background", {"EXIT_WAIT": "7000"}), "background-threshold-1000": ("new-background", {"DOTNET_InterpTieringThreshold": "3E8"}),
                "background-no-unload": ("new-background", {"NO_UNLOAD": "1"}), "background-only-unload": ("new-background", {"ONLY": "unload"}), "background-only-memory": ("new-background", {"ONLY": "memory"}),
                "background-debugger": ("new-background", {}), "background-stresslog": ("new-background", {}), "background-property": ("new-background", {"APP_ASSEMBLIES": "PROPERTY"}), "compiled-8": ("jit", {}), "compiled-busy": ("jit", {"DOTNET_TC_CallCountThreshold": "1", "DOTNET_TC_CallCountingDelayMs": "0", "DOTNET_TC_BackgroundWorkerTimeoutMs": "0"}), "optimizer-off-8": ("old", {}), "first-call": ("new", {}), "optimizer-off": ("old", {}), "compiled": ("jit", {})}
    global count
    shown_stacks = Counter()
    for setting in settings:
        title, times = setting.split(":")
        other = next((h for h in hosts if title.startswith(h)), "")
        title = title.removeprefix(other)
        if title == "codes":
            # The exit code and a large redirected output have to arrive complete
            work = out / "work"
            work.mkdir(exist_ok=True)
            made = compiler(work)(pathlib.Path(__file__).resolve().parent / "ExitCodes.cs", work / "ExitCodes.dll", "exe")
            print("ExitCodes compiled:", made.returncode, made.stdout, flush=True)

            def ended(item):
                code, number, i = item
                with open(work / f"codes-{code}-{number}-{i}.txt", "w+b") as f:
                    actual = subprocess.run([str(hosts.get(other, corerun)), str(work / "ExitCodes.dll"), str(code), str(number)], env=base, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, timeout=300).returncode
                    f.seek(0)
                    data = f.read().replace(b"\r\n", b"\n")
                pathlib.Path(f.name).unlink()
                return code, number, actual & 0xFFFFFFFF == code & 0xFFFFFFFF and len(data) == number * 100 and (not number or data[-100:-92] == b"%08d" % (number - 1)), actual, len(data)
            with ThreadPoolExecutor(os.cpu_count()) as pool:
                results = list(pool.map(ended, [(c, n, i) for c in (0, 1, 100, -1) for n in (0, 50000) for i in range(int(times))]))
            wrong = Counter(x[:2] + x[3:] for x in results if not x[2])
            count += 1
            lines.append(f"- {hosts.get(other, corerun).name}: exit codes 0, 1, 100, -1, without output and with 5 MB: {sum(wrong.values())} of {len(results)} runs are wrong {dict(wrong) or ''}")
            print(lines[-1], flush=True)
            if wrong:
                failures.append("exit codes")
            continue
        if title.startswith("exit-"):
            # The program ends in this way while the optimizer still has much to do
            way = title[5:]
            wanted = {"crash": "0xE0434352", "failfast": "0x80131623"}.get(way, "100")
            busy_name, busy = next((n, d) for n, d in programs.items() if n.split(".")[-1] == "ExitBusy")
            with ThreadPoolExecutor(os.cpu_count()) as pool:
                results = list(pool.map(lambda i: run(f"{busy_name}.{title}-{i}", busy, "new-background", {}, (way,)), range(int(times))))
            wrong = Counter(x[1] if x[1] != wanted else "no 'end True'" for x in results if x[1] != wanted or "end True" not in x[4])
            seconds = sorted(x[3] for x in results)
            count += 1
            lines.append(f"- ExitBusy {way}: {sum(wrong.values())} of {times} runs do not end with {wanted} {dict(wrong) or ''}, seconds: shortest {seconds[0]}, middle {seconds[len(seconds) // 2]}, longest {seconds[-1]}")
            print(lines[-1], flush=True)
            for x in [x for x in results if x[1] != wanted][:3]:
                print("=== OUTPUT", x[1], x[4][-3000:], "=== END", sep="\n", flush=True)
            if wrong:
                failures.append(f"ExitBusy/{way}")
            for file in [*out.glob(f"{busy_name}.{title}-*.log"), *dumps.glob("corerun*.dmp")]:
                file.unlink()
            continue
        target_name, target, arguments = name, dll, ()
        if title.startswith("project-"):
            # Another test with the settings of its own project
            target_name, target = next((n, d) for n, d in programs.items() if n.split(".")[-1] == title[8:])
            mode, extra = "project", {}
        elif title.startswith(("hostbusy-", "hostask-", "tiering-")):
            # No interpreter: Main returns after so many milliseconds while another thread, or the ordinary tiering thread, still loads assemblies. "p" is for the list of assemblies as a property
            work = out / "work"
            target_name = {"hostbusy": "HostBusy", "hostask": "HostAsk", "tiering": "TieringThreadAtExit"}[title.split("-")[0]]
            target, wait = work / f"{target_name}.dll", title.split("-")[1]
            if not target.exists():
                work.mkdir(exist_ok=True)
                made = compiler(work)(pathlib.Path(__file__).resolve().parent / f"{target_name}.cs", target, "exe", "-langversion:preview")
                print(target_name, "compiled:", made.returncode, made.stdout, flush=True)
            mode, extra, arguments = "jit", {"APP_ASSEMBLIES": "PROPERTY"} if wait.startswith("p") else {}, (wait.lstrip("p"), *title.split("-")[2:])
            if title.startswith("t"):
                extra["DOTNET_TieredPGO"] = "0"
        else:
            mode, extra = variants[title]
            if a.scripts:
                extra = {**extra, "DIRECT": "1"}
        print("SETTING", title, {**MODES[mode], **extra, "DOTNET_DbgEnableMiniDump": "0"}, flush=True)
        started = time.time()
        if title == "background-debugger":
            # The debugger also sees a crash that is too late for the error reports. It shows every access violation when it happens
            def debug(i):
                script = f'sxe -c ".echo === ACCESS VIOLATION; .exr -1; dd coreclr!g_fEEShutDown L1; !address @$exr_param1; r; kn 60; dt coreclr!EbrCollector coreclr!g_EbrCollector; .echo === ALL THREADS; ~*kn 40; .dump /ma /o {dumps}\\debugger-{i}.dump; gn" av; g; .echo === THE END; .lastevent; lm; q'
                try:
                    return subprocess.run([str(cdb), "-y", symbols, "-lines", "-c", script, str(corerun), str(dll)], cwd=dll.parent, env={**base, **MODES[mode], "_NO_DEBUG_HEAP": "1"}, stdin=subprocess.DEVNULL, capture_output=True, text=True, errors="replace", timeout=300).stdout
                except subprocess.TimeoutExpired:
                    return "TIMEOUT"
            with ThreadPoolExecutor(os.cpu_count()) as pool:
                texts = list(pool.map(debug, range(int(times))))
            bad = [t for t in texts if "=== ACCESS VIOLATION" in t]
            ends = Counter(next((l.strip().split(", code ")[-1] for l in t.splitlines() if "Exit process" in l), "no end") for t in texts)
            lines.append(f"- {test} {title}: {len(bad)} of {times} runs have an access violation, codes at the end {dict(ends)}")
            print(lines[-1], flush=True)
            for t in bad[:6]:
                print("=== DEBUGGER", t[-45000:], "=== END", sep="\n", flush=True)
            print("=== A RUN WITHOUT ONE", next((t for t in texts if t not in bad), "none")[-9000:], sep="\n", flush=True)
            count += 1
            if bad:
                failures.append(f"{test}/{title}")
            for old in sorted(dumps.glob("debugger-*.dump"))[2:]:
                old.unlink()
            continue
        if title == "background-stresslog":
            # The runtime's own log in memory: exceptions, the order at the end, and optimizations that ended with an exception
            reader = pathlib.Path(__file__).resolve().parent / "stresslog.py"

            def logged(i):
                file = out / f"stress-{i}.log"
                ok, code, *rest = run(f"{name}.{title}-{i}", dll, mode, {"DOTNET_StressLog": "1", "DOTNET_LogFacility": "1404000", "DOTNET_LogLevel": "4", "DOTNET_StressLogSize": "100000",
                                      "DOTNET_TotalStressLogSize": "8000000", "DOTNET_StressLogFilename": str(file)})
                if not file.exists():
                    return ok, code, [], "no log", rest[-1]
                shown = subprocess.run([sys.executable, "-I", str(reader), "-a", str(file)], capture_output=True, text=True, errors="replace")
                file.unlink()
                text = shown.stdout.splitlines()
                return ok, code, text, text[-1] if text else shown.stderr[-300:], rest[-1]
            with ThreadPoolExecutor(os.cpu_count()) as pool:
                logs = list(pool.map(logged, range(int(times))))
            bad = [x for x in logs if not x[0]]
            count += 1
            lines.append(f"- {test} {title}: {len(bad)} of {times} runs fail {dict(Counter(x[1] for x in bad))}")
            lines.append(f"    - all runs: {dict(Counter(x[3] for x in logs))}")
            lines.append(f"    - access violations seen by the runtime in runs that pass: {sum(any('c0000005' in l.lower() for l in x[2]) for x in logs if x[0])}")
            print(*lines[-3:], sep="\n", flush=True)
            for x in bad[:12]:
                words = ("xception", "EEShutDown", "DETACH", "optimizing")
                print(f"=== STRESS LOG {x[1]}, {len(x[2])} messages. Its output: {x[4][-300:]!r}", *[l for l in x[2] if any(w in l for w in words)][-60:], "--- last messages", *x[2][-40:], "=== END", sep="\n", flush=True)
            good = next((x for x in logs if x[0]), None)
            if good:
                print("=== STRESS LOG OF A RUN THAT PASSES", *good[2][-60:], "=== END", sep="\n", flush=True)
            if bad:
                failures.append(f"{test}/{title}")
            for log in out.glob(f"{name}.{title}-*.log"):
                log.unlink()
            continue
        # Programs that only wait need no processor
        with ThreadPoolExecutor(os.cpu_count() * (4 if "EXIT_WAIT" in extra else 2 if title.endswith("-8") else 1)) as pool:
            results = list(pool.map(lambda i: run(f"{other.replace('/', '.')}{target_name}.{title}-{i}", target, mode, extra, arguments), range(int(times))))
        wrong = Counter(x[1] for x in results if not x[0])
        good, bad = sorted(x[3] for x in results if x[0]), sorted(x[3] for x in results if not x[0])
        print("seconds of the runs that pass, shortest, middle, longest:", good[:1], good[len(good) // 2:len(good) // 2 + 1], good[-1:], "- of the others:", bad[:100], flush=True)
        count += 1
        lines.append(f"- {'' if not other else 'Base commit, ' if other == 'main/' else f'Base commit with {a.second_name} corerun, ' if other == 'main-release/' else a.second_name + ' corerun, ' if a.second_host else 'Release, '}{target_name.split('.')[-1]} {title}: {sum(wrong.values())} of {times} runs fail {dict(wrong) or ''}, {time.time() - started:.0f} s")
        print(lines[-1], flush=True)
        if target_name == "HostAsk":
            asked = sorted(int(m[1]) if (m := re.search(r"end (\d+) lookups", x[4])) else -1 for x in results)
            print("ends: lookups, least, middle, most:", asked[0], asked[len(asked) // 2], asked[-1], "runs with 0 or without the line:", sum(x < 1 for x in asked), "exceptions:", Counter(re.findall(r"exception: (\w+)", " ".join(x[4] for x in results))), flush=True)
        if target_name == "HostBusy":
            ends = Counter(next((l for l in x[4].splitlines() if l.startswith("end ")), "no line") for x in results)
            print("ends:", ends.most_common(8), flush=True)
        if wrong:
            failures.append(f"{target_name.split('.')[-1]}/{title}{' ' + other if other else ''}")
        for log in out.glob(f"*{target_name}.{title}-*.log"):
            log.unlink()
        found = sorted(dumps.glob("corerun*.dmp"))
        commands = out / "commands.txt"
        # One command in each line: an error ends only its own line. The loop walks the list of threads of the epoch collector
        commands.write_text(r""".echo === EXCEPTION
.exr -1
.echo === IN SHUTDOWN
dd coreclr!g_fEEShutDown L1
.echo === ADDRESS
!address @$exr_param1
.echo === INSTRUCTION
.ecxr
r
u @rip-20 L12
!address @rip
kn ffff
.echo === THREAD LIST
dt coreclr!EbrCollector coreclr!g_EbrCollector
r $t2 = @@c++(#FIELD_OFFSET(coreclr!EbrThreadData, m_pNext))
r $t1 = poi(coreclr!g_EbrCollector + @@c++(#FIELD_OFFSET(coreclr!EbrCollector, m_pThreadListHead)))
r $t3 = 0
.for (; (@$t1 != 0) & (@$t3 < 20); r $t3 = @$t3 + 1) { .printf "node %p\n", @$t1; !address @$t1; dt coreclr!EbrThreadData @$t1; r $t1 = poi(@$t1 + @$t2) }
.echo === NODES OF THE LIVING THREADS
~*e ? coreclr!t_pThreadData
.echo === ALL THREADS
~*kn 80
.echo === MODULES
lm
q
""")
        print("dumps:", [(d.name, d.stat().st_size >> 20) for d in found], flush=True)
        for i, dump in enumerate(found):
            shown_stacks[target_name] += 1
            if cdb and i < 3 and shown_stacks[target_name] <= 3:
                stacks = out / f"stacks-{title}-{i}.txt"
                with open(stacks, "wb") as f:
                    try:
                        subprocess.run([str(cdb), "-z", str(dump), "-y", symbols, "-lines", "-c", f"$<{commands}"], stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, timeout=600)
                    except subprocess.TimeoutExpired:
                        f.write(b"cdb: timeout")
                shown = stacks.read_text(errors="replace")
                shown = shown[max(shown.find("=== EXCEPTION"), 0):].splitlines()
                end = next((n for n, l in enumerate(shown) if l.startswith("=== THREAD LIST")), 0)
                if end > 260:
                    # A stack that is full: its beginning is the important part
                    shown[130:end - 90] = [f"... {end - 220} lines left out"]
                print(f"=== STACKS {title} {i} {dump.name}", *(l[:260] for l in shown[:700]), "=== END", sep="\n", flush=True)
            # Only the first two of each setting are kept, they are large
            if i < 2 and len(list(dumps.glob("*.dump"))) < 8:
                dump.rename(dumps / f"{title}-round{count}-{i}.dump")
            else:
                dump.unlink()
        if wrong:
            events = subprocess.run(["wevtutil", "qe", "Application", "/q:*[System[(EventID=1000)]]", "/c:200", "/rd:true", "/f:text"], capture_output=True, text=True, errors="replace").stdout
            places = Counter(re.findall(r"Faulting module name: ([^,\r\n]*).*?Exception code: (\S+).*?Fault offset: (\S+)", events, re.S))
            lines.append(f"    - event log until now, module, code, offset: {dict(places)}")
            print(lines[-1], flush=True)
        if wrong and not found:
            print(subprocess.run(["wevtutil", "qe", "Application", "/q:*[System[(EventID=1000)]]", "/c:4", "/rd:true", "/f:text"], capture_output=True, text=True, errors="replace").stdout, flush=True)
    for pdb in products.rglob("*.pdb"):
        if pdb.stem in ("coreclr", "clrinterpreter", OPTIMIZER.split(".")[0]) and any(dumps.glob("*.dump")):
            shutil.copy2(pdb, dumps / pdb.name)


if a.abi:
    dll = next(d for n, d in programs.items() if n.split(".")[-1] == "pinvokes_do")
    kinds_ = ("pinvokes", "tailcalls", "instantiatingstubs", "unboxingstubs", "sharedgenericunboxingstubs")

    def signatures(item):
        kind, mode = item
        ok, shown, first, seconds, text = run(f"abi-{kind}", dll, mode, {}, (f"--{kind}", "--num-calls", str(a.abi), "--no-ctrlc-summary"))
        done = re.search(r"Done with (\d+) mismatches", text)
        return kind, mode, ok and bool(done) and done[1] == "0", f"exit code {shown}, {seconds} s, {done[0] if done else 'NOT FINISHED'}, {(re.findall(r'^.* tailcalls tested$', text, re.M) or [''])[-1]}", text

    with ThreadPoolExecutor(a.jobs) as pool:
        for kind, mode, ok, result, text in pool.map(signatures, [(k, m) for k in kinds_ for m in CHECKED]):
            count += 1
            lines.append(f"- {kind}, {a.abi} signatures, {mode}: {result}")
            print(lines[-1], flush=True)
            if not ok:
                print("=== output", text[-12000:], sep="\n", flush=True)
                others = {m: signatures((kind, m))[2:4] for m in ("old", "jit")}
                lines.append(f"    - the same with the others: {others}")
                print(lines[-1], flush=True)
                (failures if others["old"][0] else excused_abi).append(f"abi {kind}/{mode}")
    if excused_abi:
        lines.append(f"- fail without the optimizer too: {excused_abi}")
    finish()
if a.proof:
    def proof(name):
        dll = programs[name]
        return name, {title: [run(name, dll, mode, extra)[1] for _ in range(3)] for title, mode, extra in (
            ("compiled", "jit", {}), ("optimizer off", "old", {}), ("first call", "new", {}), ("first call, DOTNET_JitNoInline=1", "new", {"DOTNET_JitNoInline": "1"}),
            ("background, 1 call", "new-background", {}), ("default settings", "default", {}))}

    (out / "work").mkdir()
    fixed_programs(compiler(out / "work"), out / "work")
    chosen = {w: [n for n in programs if ("." + n).endswith("." + w)] for w in a.proof.split(",")}
    failures += [f"{w}: {len(n)} tests with this name" for w, n in chosen.items() if len(n) != 1]
    with ThreadPoolExecutor(a.jobs) as pool:
        for name, found in pool.map(proof, sorted({n for names in chosen.values() for n in names})):
            count += 1
            lines += [f"- {name}", *(f"    - {title}: {', '.join(codes)}" for title, codes in found.items())]
            print("PROOF", name, found, flush=True)
            for title in ("first call, DOTNET_JitNoInline=1", "default settings"):
                if set(found[title]) != {"100"}:
                    failures.append(f"{name} {title}")
    finish()
if a.compare:
    test, *arguments = a.compare.split()
    # From its source, a finished build does not have all tests
    name, dll = test, out / "work" / f"{test}.dll"
    dll.parent.mkdir(exist_ok=True)
    made = compiler(dll.parent)(pathlib.Path(__file__).resolve().parent / f"{test}.cs", dll, "exe")
    print(test, "compiled:", made.returncode, made.stdout, flush=True)
    (out / "dumps").mkdir(exist_ok=True)

    def compared(item):
        build, mode, *number = item
        ok, code, _, seconds, text = run(f"{build}{name}.{mode}{''.join(map(str, number))}", dll, mode, {}, arguments)
        lines.append(f"- {'the build beside' if build else 'this build'}, {'optimizer off' if mode == 'old' else 'compiled'}: {code}, {seconds} s")
        print(lines[-1], "=== OUTPUT", text[-3000:], "=== END", sep="\n", flush=True)
        return ok or f"{build}{mode}"
    with ThreadPoolExecutor(4) as pool:
        results = list(pool.map(compared, [(b, "old", i, k) for i in range(a.rounds) for k in (0, 1) for b in ("", "main.")] if a.rounds else [(b, m) for b in ("", "main.") for m in ("old", "jit")]))
    count = len(results)
    failures += [x for x in results if x is not True]
    finish()
if a.crash_dumps:
    crash_dumps(a.crash_dumps, a.settings.split(","))
    finish()
if a.stress:
    stress()
    finish()
if a.random[0]:
    random_programs(*a.random)
    if not a.wait_repeat:
        finish()
if not programs:
    failures.append("no tests")
    finish()
count += 1
if len(programs) < a.at_least:
    failures.append(f"only {len(programs)} tests were built")
# These found wrong results before, so they have to be there. The first one needs its native library
for directory, name in (("JIT.Directed.", "aliasing_retbuf"), ("JIT.Regression_2.", "GitHub_36614")):
    if any(n.startswith(directory) for n in programs):
        count += 1
        if not any(n.split(".")[-1] == name for n in programs):
            failures.append(f"{name} was not built")

if a.concurrent:
    dll = next(d for n, d in programs.items() if n.split(".")[-1] == "ConcurrentLoads")
    kind, minutes = a.concurrent[0], int(a.concurrent[1])
    print(machine_state(), flush=True)
    notes, parallel = [], os.cpu_count() if kind == "test" else 1
    totals = {m: Counter() for m in ("jit", "old")}
    for part in range(max(1, minutes // 8)):
        for mode in ("jit", "old"):
            with ThreadPoolExecutor(parallel) as pool:
                results = list(pool.map(lambda i: run(f"loads-{part}-{i}", dll, mode, {}, (kind, "240")), range(parallel)))
            for ok, code, message, seconds, text in results:
                totals[mode][f"exit code {code}"] += 1
                found = re.search(r"TOTAL (\d+) rounds, (\d+) loads, (\d+) failures", text)
                for name, number in zip(("rounds", "loads", "failures"), found.groups() if found else ()):
                    totals[mode][name] += int(number)
                if not ok:
                    print(f"=== FAILED {kind} {mode} part {part}, {parallel} processes at once, exit code {code}", text[:30000], "=== end of the output", machine_state(), sep="\n", flush=True)
                    failures.append(f"{kind} {mode} part {part}")
            print(part, mode, dict(totals[mode]), flush=True)
    count += 1
    lines += [f"- ConcurrentLoads {kind}, {'compiled' if m == 'jit' else 'interpreted'}: {dict(c)}" for m, c in totals.items()]
    finish()
if a.hunt or a.late:
    import resource
    cores = pathlib.Path("/tmp/cores")
    cores.mkdir(exist_ok=True)
    subprocess.run(["sudo", "sysctl", "-w", f"kernel.core_pattern={cores}/core.%p"], check=True)
    subprocess.run("sudo apt-get update -q && sudo apt-get install -yq gdb", shell=True, check=True, stdout=subprocess.DEVNULL)
    resource.setrlimit(resource.RLIMIT_CORE, (resource.RLIM_INFINITY, resource.RLIM_INFINITY))
    for symbols in products.glob("*.dbg"):
        shutil.copy2(symbols, core_root / symbols.name)
if a.late:
    for k in [k for k in base if k not in ("PATH", "HOME", "LANG", "TMPDIR") and not k.startswith(("DOTNET_", "CORE_"))]:
        del base[k]
    dll = next(d for n, d in programs.items() if n.split(".")[-1] == "AssemblyOnDiskLate")
    notes = []
    limit = {"new-background": a.late, "new-lookahead": a.late, "new-ahead-only": a.late // 6, "new": a.late // 6, "old": a.late // 6}
    for mode, abort in (("new-background", 0), ("new-lookahead", 0), ("new-background", 1), ("new-lookahead", 1), ("new-ahead-only", 0), ("new", 0), ("old", 0)):
        codes, late, start, kept = Counter(), Counter(), time.time(), []
        for first in range(0, limit[mode], 200):
            # Two of three groups run without a limit, the third one on two processors
            PREFIX[:] = ["taskset", "-c", "0,1"] if first // 200 % 3 == 2 else []
            extra = {"WAITMS": "30", "KEEPMS": "20000", **({"ABORT": "1"} if abort else {})}
            with ThreadPoolExecutor(os.cpu_count()) as pool:
                results = list(pool.map(lambda i: run(f"late-{i}", dll, mode, extra, ("1", "abc")), range(first, min(first + 200, limit[mode]))))
            for ok, code, message, seconds, text in results:
                codes[code] += 1
                for line in text.splitlines():
                    if line.startswith("LATE"):
                        print(mode, "on two processors" if PREFIX else "on all processors", line, flush=True)
                        late[re.sub(r"after (\d+) more.*", lambda m: "after 0" if m[1] == "0" else "after 1" if m[1] == "1" else "after 2 to 10" if int(m[1]) <= 10 else "after more than 10", line)] += 1
                if code not in ("100", "101") and not (abort and "LATE" in text):
                    print(f"=== CRASH {mode}, exit code {code} {message}", text[-2500:], sep="\n", flush=True)
                    failures.append(f"{mode} crash {code}")
            if sum(late.values()) == 0:
                for log in out.glob("late-*.log"):
                    log.unlink()
            kept = sorted(cores.iterdir())
            if abort and len(kept) >= 3:
                break
            if not abort:
                for core in cores.iterdir():
                    subprocess.run(["sudo", "rm", "-f", str(core)])
        for log in out.glob("late-*.log"):
            log.unlink()
        count += 1
        notes.append(f"- {mode}{', stopped at the failure' if abort else ''}: {sum(codes.values())} runs in {time.time() - start:.0f} s, exit codes {dict(codes)}" + "".join(f"\n    - {n} x {t}" for t, n in sorted(late.items())))
        print(notes[-1], flush=True)
        if abort and kept:
            # What holds the context: the roots from the debugger, and the native stacks
            sdk = pathlib.Path(a.repo) / ".dotnet"
            tools = {**os.environ, "DOTNET_ROOT": str(sdk), "DOTNET_ROLL_FORWARD": "LatestMajor", "DOTNET_ROLL_FORWARD_TO_PRERELEASE": "1"}
            subprocess.run([str(sdk / "dotnet"), "tool", "install", "dotnet-dump", "--tool-path", "/tmp/tools"], env=tools, cwd="/tmp")
            for number, core in enumerate(dict.fromkeys(kept)):
                if number < 3:
                    subprocess.run(["sudo", "chmod", "a+r", str(core)])
                    debug = lambda *c: subprocess.run(["/tmp/tools/dotnet-dump", "analyze", str(core), *(x for y in (f"setclrpath {core_root}", *c, "exit") for x in ("-c", y))], env=tools, cwd="/tmp", capture_output=True, text=True, errors="replace").stdout
                    found = debug("dumpheap -type System.Runtime.Loader.AssemblyLoadContext -short", "dumpheap -type System.Reflection.LoaderAllocator -short", "dumpheap -type System.Reflection.RuntimeAssembly -short")
                    objects = list(dict.fromkeys(re.findall(r"^\s*([0-9a-f]{10,16})\s*$", found, re.M)))[:24]
                    text = found + debug("threads", "clrstack -all", "gchandles -stat", *(c for o in objects for c in (f"dumpobj {o}", f"gcroot {o}")))
                    stack = subprocess.run(["sudo", "gdb", "-batch", "-ex", "set pagination off", "-ex", "thread apply all bt 30", str(corerun), str(core)], capture_output=True, text=True, errors="replace").stdout
                    (out / f"roots-{mode}-{number}.txt").write_text(text + "\n=== native stacks\n" + stack, encoding="utf-8")
                    print(f"=== ROOTS {mode} {number}", text[:30000], "=== native stacks", stack[-12000:], sep="\n", flush=True)
                    if number == 0:
                        subprocess.run(["tar", "-czf", str(out / f"dump-{mode}.tgz"), "-C", str(cores), core.name], check=True)
                subprocess.run(["sudo", "rm", "-f", str(core)])
    names = [x.name for x in core_root.iterdir() if x.name.split(".")[0] in ("corerun", "libcoreclr", "libclrjit", "libclrinterpreter", "libmscordaccore", "libmscordbi", OPTIMIZER.split(".")[0]) or x.name == "System.Private.CoreLib.dll"]
    subprocess.run(["tar", "-czf", str(out / "symbols.tgz"), "-C", str(core_root), *names], check=True)
    lines += notes
    finish()

if a.hunt:
    name, dll = next((n, d) for n, d in programs.items() if n.split(".")[-1] == a.hunt[0])
    # The dumps become public, so the programs get no variables of the machine
    for k in [k for k in base if k not in ("PATH", "HOME", "LANG", "TMPDIR") and not k.startswith(("DOTNET_", "CORE_"))]:
        del base[k]
    shown, notes = 0, []
    for mode, part in (("old", 1),) if a.main else [(m, 1) for m in a.hunt_modes.split(",")] if a.hunt_modes else (("new-lookahead", 1), ("new-ahead-only", 2), ("new-background", 2), ("new", 8), ("old", 8)):
        times = int(a.hunt[1]) // part
        codes, reports, start, bad = Counter(), Counter(), time.time(), []
        for first in range(0, times, 400):
            # A third of the runs share two processors, so the process more often ends while a thread still compiles
            PREFIX[:] = ["taskset", "-c", "0,1"] if first // 400 % 3 == 2 else []
            with ThreadPoolExecutor(os.cpu_count()) as pool:
                results = list(pool.map(lambda i: (i, *run(f"hunt-{i}", dll, mode, {"UNLOAD_WAIT": a.hunt_wait, "UNLOAD_ABORT": "1"})), range(first, min(first + 400, times))))
            for i, ok, code, message, seconds, text in results:
                codes[code] += 1
                if not ok:
                    bad.append((code, text))
                reports.update(l.strip() for l in text.splitlines() if l.startswith("REPORT: ") and "deleted at once" not in l)
                if code == "101" and "RETRY LOOP" in text and sum(codes.values()) - codes["100"] <= 20:
                    print(f"=== example {mode} run {i}{' on two processors' if PREFIX else ''}", text[-1500:], sep="\n", flush=True)
                if code == "101" and "RETRY LOOP" not in text and a.hunt[0] == "AssemblyOnDisk":
                    # Not the known late unload, so the whole output is needed
                    print(f"=== OTHER FAILURE {mode} run {i}{' on two processors' if PREFIX else ''}, {seconds} s, {len(text)} characters", text[:20000], "=== end of the output", sep="\n", flush=True)
                    (out / f"failed-{mode}-{i}.txt").write_text(text, encoding="utf-8")
                    # No other run is active now, so what is left belongs to the failed ones
                    print("=== left in the temp directory", *sorted(f"{x} {x.lstat().st_size}" for d in pathlib.Path(base.get("TMPDIR", "/tmp")).glob("AssemblyOnDisk-*") for x in (d, *d.rglob("*"))), "===", sep="\n", flush=True)
                    failures.append(f"{mode} run {i}")
                if code not in ("100", "101"):
                    print(f"=== CRASH {mode} run {i}{' on two processors' if PREFIX else ''}, exit code {code} {message}", text[-2500:], sep="\n", flush=True)
            for core in sorted(cores.iterdir()):
                if shown < 12:
                    shown += 1
                    stack = subprocess.run(["sudo", "gdb", "-batch", "-ex", "set pagination off", "-ex", "bt 40", "-ex", "info registers", "-ex", "x/16i $pc-32", "-ex", "info sharedlibrary",
                                            "-ex", "thread apply all bt 30", str(corerun), str(core)], capture_output=True, text=True, errors="replace").stdout
                    (out / f"stack-{mode}-{shown}.txt").write_text(stack, encoding="utf-8")
                    print(f"=== STACK {shown}, {mode}", stack[:20000], sep="\n", flush=True)
                    if shown <= 2:
                        subprocess.run(["sudo", "chmod", "a+r", str(core)])
                        subprocess.run(["tar", "-czf", str(out / f"dump-{shown}.tgz"), "-C", str(cores), core.name], check=True)
                    if shown == 1:
                        names = [x.name for x in core_root.iterdir() if x.name.split(".")[0] in ("corerun", "libcoreclr", "libclrjit", "libclrinterpreter", OPTIMIZER.split(".")[0]) or x.name == "System.Private.CoreLib.dll"]
                        subprocess.run(["tar", "-czf", str(out / "symbols.tgz"), "-C", str(core_root), *names], check=True)
                subprocess.run(["sudo", "rm", "-f", str(core)])
            for log in out.glob("hunt-*.log"):
                log.unlink()
        count += 1
        crashes = {k: v for k, v in codes.items() if k not in ("100", "101")}
        notes.append(f"- {a.hunt[0]} {mode}: {times} runs in {time.time() - start:.0f} s, exit codes {dict(codes)}" + "".join(f"\n    - {n} x {t}" for t, n in sorted(reports.items())) + kinds(bad, f"{a.hunt[0]} {mode}"))
        print(notes[-1], flush=True)
        if crashes:
            failures.append(f"{mode} crashes {crashes}")
    lines += notes
    finish()

# The tests of the interpreter also run as their projects say, the many others only run without the optimizer if they fail with it
own_tests = lambda name: name == "Interpreter" or name.startswith("JIT.interpreter.") or name.endswith((".DynamicMethodReuse", ".InterpreterDispatchCache", ".CollectAfterCatch", ".CollectInFilter"))
if any(map(own_tests, programs)) and not a.main:
    # Is the bytecode really made by the JIT? Both JITs write a line for every method, the bytecode compiler does not
    target = programs.get("Interpreter") or next(iter(programs.values()))
    methods = [len(re.findall(r"^ *\d+: JIT compiled ", run("trace", target, mode, {"DOTNET_JitDisasmSummary": "1"})[4], re.M)) for mode in ("old", "new")]
    count += 1
    if methods[1] < methods[0] + (50 if "Interpreter" in programs else 10):
        failures.append("the JIT made no bytecode")
    lines += [f"- lines for compiled methods: {methods[0]} without the optimizer, {methods[1]} with it", ""]


if a.osr_proof:
    # The JIT writes a line for every method, with OSR and the IL offset for a switch in a loop
    found, switched = {n.split(".")[-1]: d for n, d in programs.items()}, Counter()
    samples = [n for n in programs if not own_tests(n)][::max(1, len(programs) // 12)][:12]
    for name in ("InterpreterOsr_Synchronous", *samples):
        if name in found or name in programs:
            text = run(f"proof-{name.split('.')[-1]}", found.get(name) or programs[name], "osr7", {"DOTNET_JitDisasmSummary": "1"})[4]
            switched[name.split(".")[-1]] = len(re.findall(r"^ *\d+: JIT compiled .*\bOSR\b", text, re.M))
    lines += [f"- PROOF OSR: versions for a loop with OSRStress=7: {dict(switched)}", ""]
    print(lines[-2], flush=True)
    count += 1
    if "InterpreterDirectCalls" in found:
        helpers = {}
        for on in ("0", "1"):
            dll = found["InterpreterDirectCalls"]
            ok, shown, first, seconds, text = run(f"proof-direct{on}", dll, "project", {**variables(dll), "DOTNET_JitInterpDirectCalls": on, "DOTNET_JitDisasm": "Check*"})
            helpers[on] = len(re.findall(r"helper\.\d", text)), len(re.findall(r"^.*\bcall\b(?!\.)", text, re.M)), shown
        lines += [f"- PROOF DIRECT CALLS: (calls of machine code, ordinary calls, exit code) in the bytecode of InterpreterDirectCalls without them {helpers['0']}, with them {helpers['1']}", ""]
        print(lines[-2], flush=True)
        count += 1
        if helpers["1"][0] <= helpers["0"][0]:
            failures.append("proof of direct calls")
            print(text[:6000], flush=True)


osr_versions = Counter()


def one(item):
    name, dll = item
    few = own_tests(name)
    every = few or a.all_modes or name.split(".")[-1] in a.every_mode_for.split(",")
    found = {}
    for mode in dict.fromkeys((*CHECKED, "old", "jit")):
        if every or mode in CHECKED or not all(found[m][0] for m in CHECKED):
            listing = out / f"{name}.{mode}.jit"
            # The JIT's list of a run with a switch in every loop, to count the versions that begin in a loop. Not with a compiling thread
            # The default settings with what the project of the test needs, except for the settings that make the mode
            needs = {k: v for k, v in variables(dll).items() if k not in MODES[mode] and not re.search("Threshold|Lookahead|OSR", k)} if few and mode == "default" else {}
            found[mode] = run(name, dll, mode, {"DOTNET_JitDisasmSummary": "1", "DOTNET_JitStdOutFile": str(listing)} if a.osr_proof and mode == "osr7" else needs)[:4]
            if listing.exists():
                osr_versions[name] = len(re.findall(r"JIT compiled .*\bOSR\b", listing.read_text(errors="replace")))
                listing.unlink()
    own = variables(dll) if few else {}
    if own:
        # As the test runs in the repo. This is how the tests of the optimizer select their methods
        ok, shown, first, seconds, text = run(name, dll, "project", {**own, "DOTNET_JitDisasmSummary": "1"})
        tiers = Counter(re.findall(r"JIT compiled InterpreterOptimizer\S*:.*? \[([^,\]]+)", text))
        notes.append(f"- {name} as in its project, with {own}. Its methods that a JIT compiled: {dict(tiers)}")
        print(notes[-1], flush=True)
        found["project"] = (ok, shown, first, seconds)
    return name, found


table = len(lines)
lines += ["| test | " + " | ".join(MODES) + " |", "|---" * (len(MODES) + 1) + "|"]
both, notes, excused = 0, [], []
# These found wrong results before
FIRST = ("InterpreterOptimizer_Synchronous", "InterpreterOptimizer_Background", "aliasing_retbuf", "GitHub_36614", "Runtime_34587")


def order(item):
    last = item[0].split(".")[-1]
    if a.only:
        return a.only.split(",").index(last) if last in a.only.split(",") else 0, item[0]
    return FIRST.index(last) if last in FIRST else len(FIRST) + (not own_tests(item[0])), item[0]


with ThreadPoolExecutor(a.jobs) as pool:
    for future in as_completed([pool.submit(one, item) for item in sorted(programs.items(), key=order)]):
        name, found = future.result()
        print("done", name, *(f"{mode} {found[mode][1]} {found[mode][3]}s" for mode in MODES if mode in found), flush=True)
        reference = found.get(REFERENCE, (True,))[0]
        # The tests of the interpreter have to pass in every mode, except these, which check the variables of their projects
        if own_tests(name) and not a.main and name.split(".")[-1] not in ("InterpreterLookahead", "InterpreterGcLifetime", "InterpreterInitialJoins"):
            reference = True
            for mode in ("old", "jit"):
                if mode in found and mode not in CHECKED:
                    count += 1
                    if not found[mode][0]:
                        print("FAIL", name, mode, *found[mode][1:4], flush=True)
                        failures.append(f"{name}/{mode}")
        for mode in CHECKED:
            if mode in found:
                count += 1
                if not found[mode][0]:
                    print("FAIL" if reference else "    fails with both", name, mode, *found[mode][1:4], flush=True)
                    both += not reference
                    if not reference:
                        excused.append(f"{name}/{mode} {found[mode][1]}")
                    reason = KNOWN.get((name.split(".")[-1], mode.replace("lookahead", "background")))
                    if reference:
                        # An object that stays reachable a little longer because its method was inlined is not an error of the optimizer
                        again = [run(name, programs[name], mode, {"DOTNET_JitNoInline": "1"})[1] for _ in range(3)]
                        notes.append(f"- {name} {mode} with DOTNET_JitNoInline=1, 3 runs: {again}")
                        print(notes[-1], flush=True)
                    # A crash or a timeout is never a known failure
                    code = found[mode][1]
                    reason = reason if re.fullmatch(r"-?\w+", code) and code not in ("timeout", "skipped", "memory") and 0 < int(code, 0) < 256 else None
                    if reference and reason:
                        lines.insert(table, f"- known: {name} {mode}. {reason}\n")
                    elif reference:
                        failures.append(f"{name}/{mode}")
        if "project" in found:
            count += 1
            if not found["project"][0]:
                print("FAIL", name, "project", *found["project"][1:4], flush=True)
                failures.append(f"{name}/project")
        if own_tests(name) or not all(x[0] for x in found.values()) or order((name, None))[0] < len(FIRST):
            lines.append(f"| {name} | " + " | ".join(" ".join(str(x) for x in found[m][1:4]) if m in found else "" for m in MODES) + " |")
        # For a job that is stopped
        (out / "summary.md").write_text("\n".join([products.name, "", *lines, "", f"NOT FINISHED. Failures until now: {', '.join(failures) or 'none'}"]) + "\n", encoding="utf-8")
if a.osr_proof:
    used = [n for n in osr_versions.values() if n]
    lines += ["", f"- PROOF OSR in the runs themselves: {len(used)} of {len(osr_versions)} tests with OSRStress=7 compiled {sum(used)} versions for a loop, most in {osr_versions.most_common(3)}"]
    print(lines[-1], flush=True)
    count += 1
    if len(used) < 5 or sum(used) < 20:
        failures.append("proof of OSR")
if a.scripts:
    lines += ["", f"{len({k.rsplit('/', 1)[0] for k in skipped})} tests were not run, their scripts say why:", *(f"- not run: {k}: {v}" for k, v in sorted(skipped.items()))]
    lines.append(f"{len(direct)} tests ran without their script, only the comparison of the machine code was left out: {', '.join(sorted(direct))}")
for name, dll in programs.items():
    last = name.split(".")[-1]
    if last == a.repeat[0]:
        results = [run(f"{name}.{i}", dll, "project", variables(dll))[:3] for i in range(int(a.repeat[1]))]
        wrong = [x for x in results if not x[0]]
        count += 1
        notes.append(f"- {last} as in its project, again: {len(wrong)} of {len(results)} runs fail {wrong[:3] or ''}")
        print(notes[-1], flush=True)
        if wrong:
            failures.append(f"{last}/repeated")
    if last == a.jit_too:
        ok, *detail = run(name, dll, "jit")[:3]
        count += 1
        notes.append(f"- {last} as compiled code: {'passes' if ok else 'FAILS'} {detail}")
        print(notes[-1], flush=True)
        if not ok:
            failures.append(f"{last}/jit")
    if last == a.ahead_repeat[0]:
        ahead = {"DOTNET_InterpTieredCompilation": "1", "DOTNET_InterpLookahead": "2"}
        with ThreadPoolExecutor(os.cpu_count()) as pool:
            results = list(pool.map(lambda i: run(f"{name}.ahead{i}", dll, "new", {**ahead, "DOTNET_JitHostMaxSlabCache": "0"} if i % 2 else ahead)[:3], range(int(a.ahead_repeat[1]))))
        wrong = [x for x in results if not x[0]]
        count += 1
        notes.append(f"- {last} with methods that are compiled ahead: {len(wrong)} of {len(results)} runs fail {wrong[:3] or ''}")
        print(notes[-1], flush=True)
        if wrong:
            failures.append(f"{last}/ahead")
        for log in out.glob(f"{name}.ahead*.log"):
            if len(wrong) == 0:
                log.unlink()
    if last in a.wait_tests.split(",") and a.wait_repeat:
        # The loops of these tests wait UNLOAD_WAIT milliseconds, see the patch
        for mode in ("old", "jit") if a.main else a.wait_modes.split(","):
            for wait in a.waits.split(","):
                with ThreadPoolExecutor(os.cpu_count()) as pool:
                    results = list(pool.map(lambda i: run(f"{name}.wait{wait}-{i}", dll, mode, {"UNLOAD_WAIT": wait}), range(a.wait_repeat)))
                wrong = Counter(x[1] for x in results if not x[0])
                notes.append(f"- {last} {mode}, wait of {wait} ms: {sum(wrong.values())} of {len(results)} runs fail {dict(wrong) or ''}")
                print(notes[-1], flush=True)
                # What the patched test says about the file, and the assertion that an exception in its finally block could hide
                reports = Counter(l.strip() for x in results for l in x[4].splitlines() if l.startswith("REPORT: ") or "Could not unload" in l)
                for text, number in sorted(reports.items()):
                    notes[-1] += f"\n    - {number} x {text}"
                notes[-1] += kinds([(x[1], x[4]) for x in results if not x[0]], f"{last} {mode}")
                if reports or wrong:
                    print(notes[-1], flush=True)
                for example in [x[4] for x in results if not x[0]][:2]:
                    print("--- example", example[-3000:], "---", sep="\n", flush=True)
                # Without a thread in the background nothing may fail. A crash or a timeout is never a late unload
                count += 1
                if wrong and (wait == "30" or mode in ("old", "new", "jit") or set(wrong) - {"101"}):
                    failures.append(f"{last}/{mode}/wait {wait}")
                for log in out.glob(f"{name}.wait{wait}-*.log"):
                    log.unlink()
    if last == "InterpreterTester" and not a.main:
        # Its test is skipped if tiered compilation is on
        ok, *detail, seconds, text = run(name, dll, "jit", {"DOTNET_TieredCompilation": "0"})
        ran = "Interpreted App returned 100" in text
        count += 1
        notes.append(f"- {last} with DOTNET_TieredCompilation=0: {'passes' if ok else 'FAILS'} {detail}, {'its test ran' if ran else 'ITS TEST DID NOT RUN'}")
        print(notes[-1], flush=True)
        if not ok or not ran:
            failures.append(f"{last}/without-tiering")
if a.group_test:
    group, test = a.group_test.split(":")
    dll = next((f for f in sorted(pathlib.Path(a.tests).resolve().rglob(f"{group}.dll")) if core_root not in f.parents and "obj" not in f.parts), None)
    for title, settings in (("JIT, TieredCompilation=0", {"DOTNET_TieredCompilation": "0"}), ("interpreted, optimized at the first call", {"DOTNET_InterpMode": "1", "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1"})):
        count += 1
        clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
        r = subprocess.run([str(core_root / ("corerun.exe" if WINDOWS else "corerun")), str(dll), test], cwd=dll.parent if dll else None, env={**clean, **settings, "CORE_ROOT": str(core_root), "DOTNET_DbgEnableMiniDump": "0"}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=900)
        passed, failed = (len(re.findall(rf"{word} test: .*{test}", r.stdout)) for word in ("Passed", "Failed"))
        notes.append(f"- {test}, {title}: {passed} passed, {failed} failed, exit code {r.returncode}")
        print(notes[-1], r.stdout[-1500:] if failed or not passed else "", flush=True)
        if failed or not passed:
            failures.append(f"{test}/{title}")
for name, wanted in (("--repeat", a.repeat[0]), ("--jit-too", a.jit_too), ("--ahead-repeat", a.ahead_repeat[0])):
    if wanted and wanted not in {n.split(".")[-1] for n in programs}:
        failures.append(f"{wanted} was not built")
lines += ["", *sorted(notes), *(f"- memory of {k}: {v}" for k, v in memory.items() if float(v.split()[0]) >= 2), "", f"{len(programs)} tests, {both} runs fail in the same test {'as compiled code' if a.without_optimizer else 'without the bytecode of the JIT'} too and are not counted as failures", *(f"- not counted: {x}" for x in sorted(excused))]

if any(map(own_tests, programs)) and not a.skip_il:
    # All IL tests below src/tests/JIT, because the optimizer has to accept IL that no C# compiler writes
    ilasm = next((f for f in products.rglob("ilasm.exe" if WINDOWS else "ilasm") if f.is_file()), None)
    text = "ilasm is not in the output of the build"
    if ilasm:
        for mode in ("2", "1"):
            where = out.parent / f"iltests-{mode}"
            process = subprocess.Popen([sys.executable, "-u", str(pathlib.Path(__file__).resolve().parent / "iltests/iltests.py"), "--repo", a.repo, "--core-root", str(core_root), "--ilasm", str(ilasm),
                                        "--sdk", str(pathlib.Path(a.repo) / ".dotnet"), "--out", str(where), "--at-least", "2000", "--trace", "",
                                        "--switches", f"DOTNET_InterpTieredCompilation={mode},DOTNET_InterpTieringThreshold=1"], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
            text = "no result"
            for line in process.stdout:
                text = line.strip()[8:] if line.startswith("RESULT: ") else text
                print(line.replace("RESULT", "Result", 1) if line.startswith("RESULT") else line, end="", flush=True)
            count += 1
            if process.wait():
                failures.append(f"IL tests, mode {mode}: {text}")
            lines += ["", f"IL tests with DOTNET_InterpTieredCompilation={mode}: {text}"]
            if (where / "summary.md").exists():
                lines += [(where / "summary.md").read_text(encoding="utf-8")]
            for name in ("projects", "lib"):
                shutil.rmtree(where / name, ignore_errors=True)
    else:
        count += 1
        failures.append(text)
finish()
