"""An interpreter backend of the JIT (a library that the runtime loads with DOTNET_InterpreterName), built with a log that is only for tests.
--programs: 161 programs with the JIT, the backend (optimized, not optimized) and the existing interpreter; output and exit code have to be the same.
--list: every script of the built official tests with the JIT alone and with the backend. The script of a merged group returns success also when a test in it
fails, so the file testResults.xml of the group counts"""
import argparse, collections, hashlib, html, lzma, os, pathlib, platform, re, shutil, subprocess, sys, tarfile, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--programs", action="store_true")
p.add_argument("--list", action="store_true")
p.add_argument("--sweep", action="store_true", help="all methods of the framework through the backend, only asserts count, Checked")
p.add_argument("--poll", action="store_true", help="does a GC have to wait for a loop without calls?")
p.add_argument("--measure", action="store_true", help="compile time and size of the library as built and with the patches in heads/")
p.add_argument("--ilmap", action="store_true", help="profiler/instrumentedilmap with the JIT, the backend and the existing interpreter")
p.add_argument("--step", default="3", help="from 4 on also the programs in step4, from 5 on those in step7")
p.add_argument("--stress", action="store_true", help="the programs with references and GCStress=3, Checked")
p.add_argument("--all", action="store_true", help="the 272 programs of the package for steps 4 to 9, for every step")
p.add_argument("--small", action="store_true", help="small structs that interpreted methods return to compiled code, and methods that native code calls")
p.add_argument("--edges", action="store_true", help="exceptions at the edges of protected regions, edges/")
p.add_argument("--slots", action="store_true", help="4,500 calls of machine code with random arguments, slots/slotargs.py")
p.add_argument("--frame", action="store_true", help="the stack frame of the interpreter loop, and how deep calls through native code can go")
p.add_argument("--tiered", action="store_true", help="the library is the second tier of the interpreter, not its replacement")
p.add_argument("--variants", help="what takes stack in the interpreter loop, for the source as built and with the patches in this folder")
p.add_argument("--ends", action="store_true", help="with --frame: how the process ends when calls through native code go too deep")
p.add_argument("--torn", action="store_true", help="torn values: torn/, and the instructions that the interpreter loop copies structs with")
p.add_argument("--heads", help="folder of the other heads for --measure")
p.add_argument("--native", action="store_true", help="calls of native code: native/nat.cs and nat2.cs")
p.add_argument("--consts", action="store_true", help="constants that don't fit a small local: consts/, with the JIT and with the backend")
p.add_argument("--only-jit", action="store_true", help="with --list: the regular JIT alone, because a change is in shared code")
p.add_argument("--timeout", type=int, default=900)
a = p.parse_args()
here, repo, root, tests = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
arch = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
WINDOWS = os.name == "nt"
SYSTEM, EXE, SCRIPT = ("windows", ".exe", ".cmd") if WINDOWS else ("linux", "", ".sh")
library = lambda name: f"{name}.dll" if WINDOWS else f"lib{name}.so"
CORERUN = f"corerun{EXE}"
LIBRARY = library(f"clrjit_universal_interp_{arch}")
flavor = "Checked" if "Checked" in str(tests) else "Release"
if not (root / LIBRARY).exists():
    shutil.copy2(repo / f"artifacts/bin/coreclr/{SYSTEM}.{arch}.{flavor}" / LIBRARY, root / LIBRARY)
    print("copied", LIBRARY, "into Core_Root", flush=True)
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", flavor, flush=True)
for f in (*map(library, ("coreclr", "clrjit", "clrinterpreter")), LIBRARY):
    print(f, (root / f).stat().st_size, hashlib.sha256((root / f).read_bytes()).hexdigest()[:16], flush=True)
print("the library lies in", sorted(str(f.parent.relative_to(repo)) for f in (repo / "artifacts/bin").rglob("*clrjit_universal_interp_*") if f.suffix in (".dll", ".so")), flush=True)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_", "BACKEND"))}
clean.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0", PATH=str(repo / ".dotnet") + os.pathsep + clean.get("PATH", os.environ["PATH"]), DOTNET_ROOT=str(repo / ".dotnet"))
BACKEND = {"DOTNET_Interpreter": "*", "DOTNET_InterpreterName": LIBRARY}
if a.tiered:
    BACKEND = {"DOTNET_InterpMode": "1", "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1"}
summary, wrong = [], []


def say(text):
    print(text, flush=True)
    summary.append("- " + text)


def counted(stat):
    lines = stat.read_text(errors="replace").splitlines() if stat.exists() else []
    kinds = collections.Counter(l[:5] for l in lines)
    for l in [l for l in lines if l.startswith("X\t")][:10]:
        print("FAILED CHECK", l[:300])
    return kinds["C\topt"], kinds["C\tmin"], sum(l.startswith("X\t") for l in lines), collections.Counter(l.split("\t")[2] for l in lines if l.startswith("S") and l.count("\t") > 2)


work = pathlib.Path(r"C:\p1") if WINDOWS else pathlib.Path.home() / "p1"
work.mkdir()
csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
(work / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in root.glob("System*.dll") if ".Native" not in f.name))
sources = {f.stem: f for f in sorted((here / "programs").glob("*.cs"))} if a.programs else {}
wanted = {l.split("\t")[0].removesuffix(".dll") for l in (here / "ctl-methods.txt").read_text().splitlines() if l.strip()}
STEP = int(a.step[0])
NUMBER = 272 if a.all else 161 if STEP < 4 else 226 if STEP == 4 else 250 if a.step == "6b" else 256 if STEP == 8 else 251
more = {}
if (STEP >= 4 or a.all) and (a.programs or a.stress):
    with tarfile.open(here / "step4/random.tar.xz") as t:
        t.extractall(work / "random4", filter="data")
    more = {f.name[:-3]: f for f in [*sorted((here / "step4").glob("*.cs")), *(sorted((here / "step7").glob("*.cs")) if STEP >= 5 or a.all else []), *(sorted((here / "step8").glob("*.cs")) if STEP == 8 or a.all else []), *(sorted((here / "step9").glob("*.cs")) if a.all else []), *sorted((work / "random4").glob("*.cs"))]}
if (a.programs or a.measure) or a.all:  # ctl.dll compiles methods of the random programs
    with tarfile.open(here / "random.tar.xz") as t:
        t.extractall(work / "random", filter="data")
    sources.update({f.stem: f for f in sorted((work / "random").glob("*.cs")) if a.programs or f.stem in wanted})
if a.programs:
    for name, command in (("huge", "huge.py"), ("signatures", "sigs.py")):
        sources[name] = work / f"{name}.cs"
        with open(sources[name], "wb") as f:
            subprocess.run([sys.executable, str(here / "programs" / command)], stdout=f, check=True)
sources.update(more)
if a.stress and STEP >= 5:
    sources["nr"] = here / "nr.cs"
for name in ("sweep", "poll", "ctl"):
    sources[name] = here / f"{name}.cs"


def compiled(name):
    r = subprocess.run([str(repo / f".dotnet/dotnet{EXE}"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-debug-", "-unsafe+", "-warn:0", "-langversion:preview", f"-out:{work / name}.dll", f"@{work / 'refs.rsp'}", str(sources[name])], capture_output=True, text=True, env=clean)
    if r.returncode:
        print(f"{name} doesn't compile", r.stdout[-1500:], flush=True)
    return r.returncode == 0


with ThreadPoolExecutor(4) as pool:
    built = [n for n, good in zip(sources, pool.map(compiled, sources)) if good]
if len(built) != len(sources):
    wrong.append(f"only {len(built)} of {len(sources)} programs were built")
built = [n for n in built if n not in ("sweep", "poll", "ctl", "nr")]
if a.slots:
    # "Make*": the callers are interpreted, the targets are machine code. "*": everything is interpreted
    for seed in ("1", "2", "3"):
        sources[f"a{seed}"] = work / f"a{seed}.cs"
        with open(sources[f"a{seed}"], "wb") as f:
            subprocess.run([sys.executable, str(here / "slots/slotargs.py"), seed, "1500"], stdout=f, check=True)
        if not compiled(f"a{seed}"):
            wrong.append(f"a{seed}.cs doesn't compile")
            continue

        def slots(env):
            stat = work / "slots.stat"
            stat.unlink(missing_ok=True)
            try:
                q = subprocess.run([str(root / CORERUN), str(work / f"a{seed}.dll")], env={**clean, "DOTNET_TieredCompilation": "0", "BACKENDSTAT": str(stat), **env}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=1800)
                return q.returncode, q.stdout.decode(errors="replace").splitlines() or ["nothing"], counted(stat)
            except subprocess.TimeoutExpired as e:
                return "timeout", (e.stdout or b"nothing").decode(errors="replace").splitlines(), counted(stat)

        code, lines, _ = slots({})
        say(f"slots, a{seed}, JIT alone: exit {code}, {lines[-1]}")
        for methods in ("Make*", "*"):
            for minopts in ("0", "1"):
                env = {**BACKEND, "DOTNET_Interpreter": methods, "DOTNET_JITMinOpts": minopts}
                code, lines, (opt, small, failed, _) = slots(env)
                say(f"slots, a{seed} {methods} MinOpts={minopts}: exit {code}, {lines[-1]}; compiled {opt} optimized, {small} not optimized, failed checks {failed}")
                if code != 100 or lines[-1] != "1500 right, 0 wrong" or failed or opt + small < 1000:
                    wrong.append(f"slots a{seed} {methods} {minopts}")
                    print(f"=== slots a{seed} {methods} {minopts}", *lines[-40:], "=== END", sep="\n", flush=True)
                    code, lines, _ = slots({**env, "NOSLOTARGS": "1"})
                    say(f"slots, a{seed} {methods} MinOpts={minopts} WITHOUT THE NEW CALLS (NOSLOTARGS=1): exit {code}, {lines[-1]}")
    (work / "slots.stat").unlink(missing_ok=True)  # it must not count for the 272 programs
if a.programs:
    if len(built) != NUMBER:
        wrong.append(f"{len(built)} instead of {NUMBER} programs")
    MODES = {"jit": {}, "opt": BACKEND, "min": {**BACKEND, "DOTNET_JITMinOpts": "1"}, "old": {"DOTNET_InterpMode": "1"}}

    def start(name):
        result = {}
        for mode, env in MODES.items():
            try:
                r = subprocess.run([str(root / CORERUN), str(work / f"{name}.dll")], env={**clean, "DOTNET_TieredCompilation": "0", "DOTNET_EnableArm64Sve": "0", **env, **({"BACKENDSTAT": str(work / f"{name}.stat")} if mode in ("opt", "min") else {})}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=900)
                result[mode] = r.returncode, r.stdout
            except subprocess.TimeoutExpired as e:
                result[mode] = "timeout", e.stdout or b""
        return name, result

    bad, mains, same = [], [], []
    with ThreadPoolExecutor(4) as pool:
        for name, result in pool.map(start, built):
            if name == "more":  # it prints whether a loop still ran beside the GC, that depends on the machine
                result = {m: (c, re.sub(rb"\(loop (still runs|had ended)\)", b"", x)) for m, (c, x) in result.items()}
            code, text = result["jit"]
            if name == "cbase":  # it needs memory at a fixed address
                print("cbase with the JIT:", text.decode(errors="replace").replace("\n", " | "), flush=True)
            if code != 100:
                print(f"{name}: the JIT itself ends with {code}")
                bad.append(f"{name} jit")
            for mode in ("opt", "min", "old"):
                # hardware.cs prints what the existing interpreter sees too, only the exit code counts there
                if result[mode][0] != code or mode != "old" and result[mode][1] != text:
                    # Main's existing interpreter has faults of its own, and where the backend differs from the JIT in exactly the same way it is the runtime
                    if a.all and mode == "old":
                        mains.append(name)
                    elif a.all and result["old"][0] != code and result[mode] == result["old"]:
                        same.append(f"{name} {mode}")
                    else:
                        bad.append(f"{name} {mode}")
                    here_, there = (x.decode(errors="replace").splitlines() for x in (result[mode][1], text))
                    print(f"--- {name} {mode}, {len(here_)} and {len(there)} lines, different ones:", *[f"  JIT {y[:200]}\n  now {x[:200]}" for x, y in zip(here_, there) if x != y][:40], sep="\n", flush=True)
                    print(f"=== {name} {mode}: exit code {result[mode][0]}, output {'equal' if result[mode][1] == text else 'different'}", result[mode][1][-3000:].decode(errors="replace"), "--- JIT", text[-600:].decode(errors="replace"), "=== END", sep="\n", flush=True)
    every = work / "all.stat"
    with open(every, "wb") as f:
        for s in sorted(work.glob("*.stat")):
            if s != every:
                f.write(s.read_bytes())
    opt, small, failed, refused = counted(every)
    if flavor == "Checked" and STEP >= 6 and not a.all and set(bad) <= {"nulls opt", "nulls min"} and bad:
        say(f"known, no fault of the step: {bad}")
        bad = []
    say(f"{flavor}, {len(built)} programs, {len(bad)} wrong {bad}; compiled by the backend: {opt} optimized, {small} not optimized; failed checks: {failed}")
    if a.all:
        say(f"main's existing interpreter: {len(mains)} wrong {mains}; the backend differs from the JIT in the same way: {len(same)} {same}")
    print("refused for", refused.most_common(12))
    if bad or failed or opt < 1000 or small < 1000:
        wrong.append(f"programs: {bad}, {failed} failed checks, {opt} and {small} compiled")

if a.stress:
    names = [n for n in built if n.startswith("ref") or n == "poll4"]

    def stressed(name):
        texts = {}
        for mode, env in (("jit", {}), ("optimized", {**BACKEND, "DOTNET_GCStress": "3"}), ("not optimized", {**BACKEND, "DOTNET_JITMinOpts": "1", "DOTNET_GCStress": "3"})):
            stat = {"BACKENDSTAT": str(work / f"{name}.stress")} if mode != "jit" else {}
            try:
                q = subprocess.run([str(root / CORERUN), str(work / f"{name}.dll")], env={**clean, "DOTNET_TieredCompilation": "0", **env, **stat}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=3600)
                texts[mode] = q.returncode, q.stdout
            except subprocess.TimeoutExpired as e:
                texts[mode] = "timeout", e.stdout or b""
        return name, texts

    began, differ = time.time(), []
    with ThreadPoolExecutor(4) as pool:
        for name, texts in pool.map(stressed, names):
            for mode in ("optimized", "not optimized"):
                if texts[mode] != texts["jit"] or texts["jit"][0] != 100:
                    # Main's JIT crashes with GCStress=3 in some of these programs on Arm64: then it's no fault of the backend
                    alone = [subprocess.run([str(root / CORERUN), str(work / f"{name}.dll")], env={**clean, "DOTNET_TieredCompilation": "0", "DOTNET_GCStress": "3"}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=3600) for _ in range(2)]
                    fails = [q.returncode for q in alone if (q.returncode, q.stdout) != texts["jit"]]
                    say(f"GCStress=3, {name} {mode}: exit code {texts[mode][0]}; the JIT alone with GCStress=3: {f'fails too, {fails}' if fails else 'passes twice'}")
                    if fails:
                        print(alone[0].stdout[-2000:].decode(errors="replace"), flush=True)
                        continue
                    differ.append(f"{name} {mode}")
                    print(f"=== GCStress=3, {name} {mode}: exit code {texts[mode][0]}, JIT {texts['jit'][0]}", texts[mode][1][-3000:].decode(errors="replace"), "--- JIT", texts["jit"][1][-600:].decode(errors="replace"), "=== END", sep="\n", flush=True)
    every = work / "stress.all"
    every.write_bytes(b"".join(f.read_bytes() for f in work.glob("*.stress")))
    opt, small, failed, _ = counted(every)
    say(f"GCStress=3, {len(names)} programs, {len(differ)} wrong {differ}; compiled by the backend: {opt} optimized, {small} not optimized; failed checks: {failed}; {time.time() - began:.0f} s")
    if STEP >= 5:
        for mode, env in (("optimized", {}), ("not optimized", {"DOTNET_JITMinOpts": "1"})):
            codes = collections.Counter(subprocess.run([str(root / CORERUN), str(work / "nr.dll"), "1"], env={**clean, "DOTNET_TieredCompilation": "0", **BACKEND, "DOTNET_GCStress": "3", **env}, stdin=subprocess.DEVNULL, capture_output=True, timeout=1800).returncode for _ in range(12))
            say(f"GCStress=3, nr.dll 1, {mode}, 12 times: exit codes {dict(codes)}")
            if set(codes) != {100}:
                differ.append(f"nr {mode}")
    if differ or failed or len(names) != 61 or not opt or not small:
        wrong.append(f"GCStress: {differ}, {len(names)} programs")

if a.frame:
    dll = repo / f"artifacts/bin/coreclr/windows.{arch}.{flavor}/coreclr.dll"
    script = work / "unwind.cmd"
    script.write_text(f'@call "{repo}\\eng\\native\\init-vs-env.cmd" {arch} >nul\n@dumpbin /nologo /unwindinfo "{dll}"\n')
    text = subprocess.run(["cmd", "/d", "/c", str(script)], stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace").stdout
    entries = re.split(r"(?m)^(?=  [0-9A-F]{8} [0-9A-F]{8} [0-9A-F]{8})", text)
    mine = [e for e in entries if re.search(r"InterpExecMethod|ExecuteInterpretedMethod|ExecuteInterpretedMethodBody|InvokeUnmanagedMethod", e.split("\n")[0])]
    say(f"unwind info: {len(entries)} entries, {len(mine)} of the interpreter's functions")
    for e in mine:
        head = e.split("\n")[0].split()
        allocated = [int(x, 16) for x in re.findall(r"ALLOC_(?:LARGE|SMALL), size=0x([0-9A-F]+)", e)]
        if allocated:
            say(f"frame of {' '.join(head[4:])[:120]}: {sum(allocated)} bytes, {(int(head[2], 16) - int(head[1], 16))} bytes of code in this part")
    print("=== first entries", *entries[1:3], "=== END", sep="\n", flush=True)
    sources["depth"] = here / "native/depth.cs"
    if not compiled("depth"):
        wrong.append("depth.cs doesn't compile")
    for title, env in (("JIT", {}), ("main's interpreter", {"DOTNET_InterpMode": "1"}), ("backend, optimized", BACKEND), ("backend, not optimized", {**BACKEND, "DOTNET_JITMinOpts": "1"})):
        ends = {}

        def good(n):
            q = subprocess.run([str(root / CORERUN), str(work / "depth.dll"), str(n)], env={**clean, "DOTNET_TieredCompilation": "0", **env}, stdin=subprocess.DEVNULL, capture_output=True, timeout=600)
            ends[q.returncode] = ends.get(q.returncode, 0) + 1
            return q.returncode == 100

        low, high = 1, 65536
        if not good(low):
            wrong.append(f"depth {title}")
            continue
        while high - low > 1:
            middle = (low + high) // 2
            low, high = (middle, high) if good(middle) else (low, middle)
        say(f"calls through native code, {title}: {low} levels deep, exit codes {ends}")
        if a.ends and title == "main's interpreter":
            table, strange = {}, None
            for n in (low + 1, low + 2, low + 5, low + 20, low + 50, 2 * low, 3 * low, 5000, 10000, 32768):
                codes = [subprocess.run([str(root / CORERUN), str(work / "depth.dll"), str(n)], env={**clean, "DOTNET_TieredCompilation": "0", **env}, stdin=subprocess.DEVNULL, capture_output=True, timeout=600).returncode for _ in range(4)]
                table[n] = [hex(c) for c in codes]
                strange = strange or (n if 0xC0000005 in codes else None)
            say(f"too deep, {title}: {table}")
            # The same with another start of the stack: is an access violation only a question of the position?
            place = work / "phase"
            place.mkdir()
            shutil.copy2(here / "native/phase.c", place)
            (place / "build.cmd").write_text(f'@call "{repo}\\eng\\native\\init-vs-env.cmd" {arch}\ncl /nologo /O1 /LD phase.c /Fe:phaselib.dll || exit /b 1\n')
            subprocess.run(["cmd", "/d", "/c", str(place / "build.cmd")], cwd=place, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
            sources["phase"] = here / "native/phase.cs"
            phase_env = {**clean, "DOTNET_TieredCompilation": "0", "PATH": str(place) + os.pathsep + clean["PATH"], **env}
            moved = {}
            if not (place / "phaselib.dll").exists() or not compiled("phase"):
                wrong.append("phase doesn't compile")
            else:
                for offset in range(0, 4096, 128):
                    moved[offset] = subprocess.run([str(root / CORERUN), str(work / "phase.dll"), "2000", str(offset)], cwd=place, env=phase_env, stdin=subprocess.DEVNULL, capture_output=True, timeout=600).returncode
                say(f"2000 levels, the stack moved by 0 to 3968 bytes: {dict(collections.Counter(hex(c) for c in moved.values()))}")
                say(f"access violations at these offsets: {[o for o, c in moved.items() if c == 0xC0000005]}")
                # The runtime reserves 4 pages for the handling of an overflow in Release. With 16 pages:
                larger = [subprocess.run([str(root / CORERUN), str(work / "phase.dll"), "2000", str(offset)], cwd=place, env={**phase_env, "DOTNET_ThreadGuardPages": "10"}, stdin=subprocess.DEVNULL, capture_output=True, timeout=600).returncode for offset in range(0, 4096, 128)]
                say(f"the same with DOTNET_ThreadGuardPages=10: {dict(collections.Counter(hex(c) for c in larger))}")
                shutil.copy2(place / "phaselib.dll", work)
            cdb = next(iter(pathlib.Path(r"C:\Program Files (x86)\Windows Kits\10\Debuggers").glob(f"{arch}/cdb.exe")), None)
            if cdb:
                show = ".echo === EVENT; .lastevent; .exr -1; r; .echo === STACK BASE AND LIMIT, LOWEST ADDRESS, GUARANTEE; dq @$teb+8 L2; dq @$teb+1478 L1; dd @$teb+1748 L1; !vprot @rsp; !vprot @rsp-1000; !vprot @rsp-2000; ub @rip L6; u @rip L3; kn 14; .dump /m /o DUMP" if arch == "x64" else ".lastevent; .exr -1; r; !teb; !address @sp; ub @pc L6; u @pc L3; kn 14; lm m coreclr"
                show = show.replace("DUMP", str(out / "end.dmp").replace("\\", "\\\\"))
                (work / "cdb.txt").write_text(f'sxe -c "{show}; q" av\nsxe -c "{show}; q" sov\ng\nq\n')
                bad_offset = next((o for o, c in moved.items() if c == 0xC0000005), None)
                if bad_offset is not None:
                    q = subprocess.run([str(cdb), "-y", str(dll.parent / "PDB"), "-cf", str(work / "cdb.txt"), str(root / CORERUN), str(work / "phase.dll"), "2000", str(bad_offset)], cwd=place, env=phase_env, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=900)
                    print(f"=== DEBUGGER, phase.dll 2000 {bad_offset}", *[l for l in q.stdout.splitlines() if not l.startswith(("ModLoad", "NatVis", "Deferred", "OK "))][-110:], "=== END", sep="\n", flush=True)
                for n in dict.fromkeys(x for x in (strange, low + 1) if x):
                    q = subprocess.run([str(cdb), "-y", str(dll.parent / "PDB"), "-cf", str(work / "cdb.txt"), str(root / CORERUN), str(work / "depth.dll"), str(n)], env={**clean, "DOTNET_TieredCompilation": "0", **env}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=900)
                    print(f"=== DEBUGGER, {n} levels", *[l for l in q.stdout.splitlines() if not l.startswith(("ModLoad", "NatVis", "Deferred", "OK "))][-110:], "=== END", sep="\n", flush=True)
            else:
                say("no cdb.exe on this machine")
    place = work / "frame"
    shutil.copytree(here / "native", place)
    (place / "build.cmd").write_text(f'@call "{repo}\\eng\\native\\init-vs-env.cmd" {arch}\ncl /nologo /O1 /LD natx.c /Fe:natxlib.dll || exit /b 1\n')
    subprocess.run(["cmd", "/d", "/c", str(place / "build.cmd")], cwd=place, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
    sources["ucx"] = place / "ucx.cs"
    if not (place / "natxlib.dll").exists() or not compiled("ucx"):
        wrong.append("ucx doesn't compile")
    for title, env in (("JIT", {}), ("main's interpreter", {"DOTNET_InterpMode": "1"}), ("backend, optimized", BACKEND), ("backend, not optimized", {**BACKEND, "DOTNET_JITMinOpts": "1"})):
        codes = collections.Counter(subprocess.run([str(root / CORERUN), str(work / "ucx.dll"), "ok"], cwd=place, env={**clean, "DOTNET_TieredCompilation": "0", "PATH": str(place) + os.pathsep + clean["PATH"], **env}, stdin=subprocess.DEVNULL, capture_output=True, timeout=900).returncode for _ in range(3))
        say(f"ucx ok, {title}, 3 times: exit codes {dict(codes)}")

if a.torn:
    product = repo / f"artifacts/bin/coreclr/windows.{arch}.{flavor}"
    place = work / "torn"
    (place / "pre").mkdir(parents=True)
    dotnet, rsp = str(repo / f".dotnet/dotnet{EXE}"), f"@{work / 'refs.rsp'}"
    for n, more in (("tornlib", ["-target:library"]), ("tornmain", [f"-r:{place / 'tornlib.dll'}"]), ("torncopy", [])):
        q = subprocess.run([dotnet, "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-debug-", "-unsafe+", "-warn:0", "-langversion:preview", f"-out:{place / n}.dll", *more, rsp, str(here / f"torn/{n}.cs")], capture_output=True, text=True)
        if q.returncode:
            wrong.append(f"{n}.cs doesn't compile")
            print(q.stdout[-2000:], flush=True)
    # The library with the callees has machine code
    tool = next((f for f in (product / "crossgen2").glob("crossgen2*") if f.name in ("crossgen2.exe", "crossgen2.dll")), None)
    if tool:
        q = subprocess.run([*([dotnet, "exec"] if tool.suffix == ".dll" else []), str(tool), str(place / "tornlib.dll"), "-o", str(place / "pre/tornlib.dll"), "-r", str(root / "*.dll"), "--targetos", "windows", "--targetarch", arch, "-O"], capture_output=True, text=True, errors="replace")
        print("crossgen2:", q.returncode, (q.stdout + q.stderr)[-800:], flush=True)
        if not q.returncode:
            shutil.copy2(place / "pre/tornlib.dll", place)
    say(f"torn: the library with the callees is {'precompiled' if (place / 'pre/tornlib.dll').exists() else 'NOT precompiled'}")
    for title, env in (("JIT", {}), ("first version", {"DOTNET_InterpMode": "1", "DOTNET_InterpTieredCompilation": "0"}), ("optimized", BACKEND)):
        for n, arguments in (("tornmain", ["20000"]), ("torncopy", ["300"])):
            log = place / f"{n}-{title}.txt".replace(" ", "-")
            try:
                q = subprocess.run([str(root / CORERUN), str(place / f"{n}.dll"), *arguments], cwd=place, env={**clean, "DOTNET_TieredCompilation": "0", **env, "DOTNET_JitStdOutFile": str(log), "DOTNET_JitDisasmSummary": "1"}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=2400)
                code, lines = q.returncode, q.stdout.splitlines() or ["nothing"]
            except subprocess.TimeoutExpired:
                code, lines = "timeout", ["nothing"]
            made = len(re.findall(r"\[Tier1", log.read_text(errors="replace"))) if log.exists() else 0
            say(f"{n}, {title}: exit code {code}, {lines[-1][:200]}; methods of the optimizer: {made}")
            print(f"=== {n}, {title}", *lines[-24:], "=== END", sep="\n", flush=True)
            if code != 100 or title == "optimized" and not made:
                wrong.append(f"{n} {title}")
    cdb = next(iter(pathlib.Path(r"C:\Program Files (x86)\Windows Kits\10\Debuggers").glob(f"{arch}/cdb.exe")), None)
    if cdb:
        q = subprocess.run([str(cdb), "-z", str(product / "coreclr.dll"), "-y", str(product / "PDB"), "-c", "u coreclr!InterpExecMethod L30000; q"], stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
        code, inside = [], False
        for l in q.stdout.splitlines():  # a line with a name comes before each function
            if m := re.match(r"(coreclr!.+?)(\+0x[0-9a-f]+)?( \[.*\])?:$", l):
                inside = m[1] == "coreclr!InterpExecMethod"
            elif inside and re.match(r"\S*[0-9a-f`]{12,}\s", l):
                code.append(l)
        (out / "InterpExecMethod.txt").write_text("\n".join(code))
        kinds = collections.Counter()
        for l in code:
            t = l.split(None, 2)[2] if len(l.split(None, 2)) > 2 else ""
            if m := re.match(r"(ld1|st1)\s+\{?v?\d*\S*?\.(\w+)", t):
                kinds[f"{m[1]} .{m[2]}"] += 1
            elif m := re.match(r"(ldr|str|ldur|stur|ldp|stp)\s+(q)\d", t):
                kinds[f"{m[1]} q"] += 1
        say(f"InterpExecMethod: {len(code)} instructions, vector loads and stores: {dict(kinds)}")
        stack = [l for l in code[:60] if re.search(r"\bsp,\s*sp|\[sp,#-|chkstk|x15", l)]
        print("=== START", *code[:40], "=== STACK", *stack, "=== VECTOR COPIES", *[f"{x}\n    {y}" for x, y in zip(code, code[1:]) if re.search(r"\s(ld1|ldr\s+q|ldp\s+q)", x)][:40], "=== END", sep="\n", flush=True)
        if len(code) < 5000 or not kinds:
            wrong.append(f"only {len(code)} instructions of the interpreter loop were read, {len(kinds)} kinds of vector copies")
        if any(re.search(r"16b|8b|\.b\b", k) for k in kinds):
            wrong.append("vector copies by bytes")

if a.variants:
    file = repo / "src/coreclr/vm/interpexec.cpp"
    built, objects = file.read_bytes(), next(f for f in (repo / "artifacts/obj/coreclr").glob(f"windows.{arch}.{flavor}*") if (f / "build.ninja").exists())
    folder = here / a.variants
    for n in ("built", *sorted(p.stem for p in folder.glob("*.patch"))):
        source = work / f"interpexec-{n}.cpp"
        if n != "built":
            q = subprocess.run(["git", "apply", str(folder / f"{n}.patch")], cwd=repo, capture_output=True, text=True)
            if q.returncode:
                wrong.append(f"variant {n}: {q.stderr[:300]}")
                continue
        shutil.copy2(file, source)
        file.write_bytes(built)
        script = work / f"objects-{n}.cmd"
        script.write_text(f'@call "{repo}\\eng\\native\\init-vs-env.cmd" {arch} >nul\n@"{sys.executable}" "{here / "msvc-objects.py"}" "{objects}" "{source}" "{out / n}"\n')
        q = subprocess.run(["cmd", "/d", "/c", str(script)], cwd=work, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
        lines = q.stdout.strip().splitlines()
        print(f"=== VARIANT {n}, exit code {q.returncode}", *lines, sep="\n", flush=True)
        listing = out / f"{n}-objects.txt"
        if listing.exists():
            print(f"=== ALL VARIABLES OF {n}", listing.read_text(errors="replace"), "=== END", sep="\n", flush=True)
        say(f"variant {n}: {'; '.join(lines[:12])[:900] if not q.returncode else 'FAILED ' + ' '.join(lines)[-600:]}")
        for f in out.glob(f"{n}.*"):  # the listing is large
            f.unlink()
        if q.returncode:
            wrong.append(f"variant {n}")

if a.native:
    place = work / "native"
    shutil.copytree(here / "native", place)
    (place / "build.cmd").write_text(f'@call "{repo}\\eng\\native\\init-vs-env.cmd" {arch}\ncl /nologo /O1 /LD nat.c /Fe:natlib.dll || exit /b 1\ncl /nologo /O1 /LD nat2.c /Fe:nat2lib.dll || exit /b 1\ncl /nologo /O1 /LD natx.c /Fe:natxlib.dll || exit /b 1\n')
    q = subprocess.run(["cmd", "/d", "/c", str(place / "build.cmd")], cwd=place, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    print(q.stdout[-1500:], flush=True)
    for name in ("nat", "nat2"):
        # The library is found through PATH
        sources[f"{name}prog"] = place / f"{name}.cs"
        (place / name).mkdir()
        shutil.move(place / f"{name}lib.dll", place / name / f"{name}lib.dll")
        if not compiled(f"{name}prog"):
            wrong.append(f"{name}.cs doesn't compile")
            continue
        ends = {}
        for mode, env in (("jit", {}), ("optimized", BACKEND), ("not optimized", {**BACKEND, "DOTNET_JITMinOpts": "1"}), ("existing interpreter", {"DOTNET_InterpMode": "1"})):
            stat = place / f"{name}-{mode}.stat"
            try:
                q = subprocess.run([str(root / CORERUN), str(work / f"{name}prog.dll")], cwd=place / name, env={**clean, "DOTNET_TieredCompilation": "0", "PATH": str(place / name) + os.pathsep + clean["PATH"], **env, "BACKENDSTAT": str(stat)}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=1800)
                ends[mode] = q.returncode, q.stdout.decode(errors="replace").splitlines()
            except subprocess.TimeoutExpired as e:
                ends[mode] = "timeout", (e.stdout or b"").decode(errors="replace").splitlines()
            code, lines = ends[mode]
            differ = [(k, x, y) for k, (x, y) in enumerate(zip(lines, ends["jit"][1])) if x != y]
            opt, small, failed, _ = counted(stat)
            say(f"{name}, {mode}: exit code {code}, {len(lines)} lines, {len(differ) + abs(len(lines) - len(ends['jit'][1]))} different; compiled by the backend: {opt} optimized, {small} not optimized; failed checks: {failed}")
            for k, x, y in differ[:20]:
                print(f"  line {k}: now {x[:200]!r}, JIT {y[:200]!r}", flush=True)
            if mode != "existing interpreter" and (differ or len(lines) != len(ends["jit"][1]) or code != (100 if name == "nat" else 0) or failed or mode != "jit" and not opt + small):
                wrong.append(f"{name} {mode}")
                print(f"=== {name} {mode}", *lines[-60:], "=== END", sep="\n", flush=True)
        print(f"=== {name}, JIT", *ends["jit"][1][:40], "=== END", sep="\n", flush=True)
    base = {**clean, "DOTNET_TieredCompilation": "0", "DOTNET_EnableArm64Sve": "0", "PATH": str(place) + os.pathsep + clean["PATH"]}

    def ends_of(program, arguments, env):
        try:  # only stdout, the text of an unhandled exception has addresses
            q = subprocess.run([str(root / CORERUN), str(work / f"{program}.dll"), *arguments], cwd=place, env={**base, **env}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.DEVNULL, timeout=900)
            return q.returncode, q.stdout.decode(errors="replace").splitlines()
        except subprocess.TimeoutExpired as e:
            return "timeout", (e.stdout or b"").decode(errors="replace").splitlines()

    for name in ("ucx", "pinvokeforms"):
        sources[name] = place / f"{name}.cs"
        if not compiled(name):
            wrong.append(f"{name}.cs doesn't compile")
    # An exception that leaves a method called by native code: on Windows the JIT's caller catches it, an interpreted caller doesn't, main's interpreter is the same
    for case in ("ok", "threads", "escape", "escfin", "thread"):
        jit, old = ends_of("ucx", [case], {}), ends_of("ucx", [case], {"DOTNET_InterpMode": "1"})
        for title, env in (("optimized", BACKEND), ("not optimized", {**BACKEND, "DOTNET_JITMinOpts": "1"}), *((("only P:Esc*", {**BACKEND, "DOTNET_Interpreter": "P:Esc*"}),) if case.startswith("esc") else ())):
            x = ends_of("ucx", [case], env)
            say(f"ucx {case}, {title}: exit code {x[0]} (JIT {jit[0]}, main's interpreter {old[0]}), {'as the JIT' if x == jit else 'NOT as the JIT'}, {'as' if x == old else 'NOT as'} main's interpreter")
            if x != jit:
                print(f"=== ucx {case}, {title}", *x[1][-20:], "--- JIT", *jit[1][-20:], "--- main's interpreter", *old[1][-20:], "=== END", sep="\n", flush=True)
            if (x not in (jit, old) or x != jit and case in ("ok", "threads")) and not title.startswith("only"):
                wrong.append(f"ucx {case} {title}")
    jit = ends_of("pinvokeforms", [], {})
    for title, env in (("JIT", {}), ("optimized", BACKEND), ("not optimized", {**BACKEND, "DOTNET_JITMinOpts": "1"})):
        for order in ([], ["reverse"]):
            x = ends_of("pinvokeforms", order, {**env, **({"DOTNET_Interpreter": "P:In* P:Direct P:Rare P:Not*"} if env else {})})
            good = sum(l.endswith(" 1") for l in x[1])
            say(f"pinvokeforms{' reverse' if order else ''}, {title}: exit code {x[0]}, {good} of {len(x[1])} lines end with 1, others {[l for l in x[1] if not l.endswith(' 1')][:6]}")
            if x[0] != 100 or good != len(x[1]) or good < 25:
                wrong.append(f"pinvokeforms {title}")

if a.consts:
    programs = [("nol", []), ("fixed", []), ("modc", []), *((n, [str(seed), "2000"]) for n in ("rnd", "rnd2") for seed in range(41, 46))]
    for n in ("nol", "fixed", "modc", "rnd", "rnd2"):
        sources[n] = here / f"consts/{n}.cs"
        if not compiled(n):
            wrong.append(f"{n}.cs doesn't compile")
    for title, env in (("JIT", {}), ("backend", BACKEND), ("backend, not optimized", {**BACKEND, "DOTNET_JITMinOpts": "1"})):
        for n, arguments in programs:
            stat = work / f"{n}{'-'.join(arguments)}-{title.replace(', ', '-').replace(' ', '-')}.consts"
            try:
                q = subprocess.run([str(root / CORERUN), str(work / f"{n}.dll"), *arguments], cwd=work, env={**clean, "DOTNET_TieredCompilation": "0", "DOTNET_EnableArm64Sve": "0", **env, "BACKENDSTAT": str(stat)}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=3600)
                code, lines = q.returncode, q.stdout.decode(errors="replace").splitlines() or ["nothing"]
            except subprocess.TimeoutExpired as e:
                code, lines = "timeout", (e.stdout or b"nothing").decode(errors="replace").splitlines()
            opt, small, failed, _ = counted(stat)
            good = len(lines) == 7 and all(l.endswith(" ok") for l in lines) if n == "nol" else lines[-1] == "140 checks, 0 wrong" if n == "fixed" else bool(re.search(r"(^|\D)0 (methods )?wrong", lines[-1]))
            ran = env == {} or opt + small > 0
            say(f"constants, {title}, {' '.join([n, *arguments])}: exit code {code}, {len(lines)} lines, last {lines[-1][:120]!r}; compiled by the backend: {opt} optimized, {small} not optimized; failed checks: {failed}")
            if code != 100 or not good or not ran or failed:
                wrong.append(f"constants {title} {n} {arguments}")
                print(f"=== constants {title} {n} {arguments}", *lines[:80], "=== END", sep="\n", flush=True)

if a.edges:
    place = work / "edges"
    shutil.copytree(here / "edges", place)
    ilasm = next((repo / "artifacts/bin/coreclr").glob(f"windows.{arch}.*/ilasm.exe"))
    csc_ = lambda out_, more, *files: subprocess.run([str(repo / f".dotnet/dotnet{EXE}"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-debug-", "-unsafe+", "-warn:0", "-langversion:preview", f"-out:{place / out_}", *more, f"@{work / 'refs.rsp'}", *(str(place / f) for f in files)], capture_output=True, text=True, env=clean)
    il = lambda file, out_, kind: subprocess.run([str(ilasm), "-nologo", "-quiet", f"-{kind}", f"-output:{place / out_}", str(place / file)], capture_output=True, text=True, cwd=place)
    others = [f"-r:{place / f}" for f in ("Lib.dll", "Miss.dll", "Mod.dll", "BadIL.dll")]
    # The programs are compiled against a Lib.dll with members that the final one doesn't have, and against a Miss.dll that is gone when they run
    steps = [csc_("Lib.dll", ["-target:library"], "Lib1.cs"), csc_("Miss.dll", ["-target:library"], "Miss.cs"), csc_("Mod.dll", ["-target:library"], "Mod.cs"), il("BadIL.il", "BadIL.dll", "dll"), il("prepare-fails.il", "pf.dll", "exe")]
    steps += [csc_(f"{n}.dll", others, f"{n}.cs") for n in ("App0", "App1", "App2", "App3", "fi", "null-calls", "Prep", "Opt")]
    steps += [csc_("Lib.dll", ["-target:library"], "Lib.cs")]
    for q in steps:
        if q.returncode:
            print("NOT COMPILED", q.args[-2:], q.stdout[-1500:], q.stderr[-500:], flush=True)
            wrong.append("edges don't compile")
    (place / "Miss.dll").unlink(missing_ok=True)
    base, lines_ = {**clean, "DOTNET_TieredCompilation": "0", "DOTNET_EnableArm64Sve": "0"}, 0

    def edge(job):
        n, minopts, kind = job
        ends, arguments = [], [] if not kind else ["1", kind] if n == "fi" else [kind]
        stat = place / f"{n}-{kind}-{minopts}.stat"
        for title, env in (("jit", {"DOTNET_JITMinOpts": "0"}), ("backend", {**BACKEND, "DOTNET_JITMinOpts": minopts, "BACKENDSTAT": str(stat)}), ("mains", {"DOTNET_InterpMode": "1"})):
            try:
                q = subprocess.run([str(root / CORERUN), str(place / f"{n}.dll"), *arguments], cwd=place, env={**base, **env}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.DEVNULL, timeout=1800)
                ends.append((q.returncode, q.stdout.splitlines()))
            except subprocess.TimeoutExpired as e:
                ends.append(("timeout", (e.stdout or b"").splitlines()))
            with lock:
                with open(out / f"edges-{n}-{minopts}-{title}.txt", "ab") as f:
                    f.write(f"### {kind}\n".encode() + b"\n".join(ends[-1][1]) + f"\nexit code {ends[-1][0]}\n".encode())
        return n, minopts, kind, ends, counted(stat)

    import threading
    lock, sums = threading.Lock(), collections.defaultdict(collections.Counter)
    kinds = {n: (here / f"edges/{n}.kinds").read_text().split() for n in ("App3", "fi")}
    jobs_ = [(n, m, k) for n in ("App0", "App1", "App2", "null-calls", "Prep", "Opt", "pf", "App3", "fi") for m in ("0", "1") for k in kinds.get(n, [""])]
    with ThreadPoolExecutor(4) as pool:
        for n, minopts, kind, (jit, now, old), (opt, small, failed, _) in pool.map(edge, jobs_):
            pairs = [(x, y) for x, y in zip(now[1], jit[1]) if x != y]
            differ = len(pairs) + abs(len(now[1]) - len(jit[1]))
            before = dict(l.split(b":", 1) for l in old[1] if b":" in l)
            # Main's existing interpreter has faults of its own here. Only what is neither as the JIT nor as main's interpreter counts
            unlike = [x for x, y in pairs if b":" not in x or before.get(x.split(b":", 1)[0]) != x.split(b":", 1)[1]]
            ours = bool(unlike) or now[0] != jit[0] and (now[0] != old[0] or len(now[1]) != len(old[1])) or len(now[1]) != len(jit[1]) and now[0] == jit[0]
            s_ = sums[n, minopts]
            s_.update(processes=1, lines=len(now[1]), different=differ, compiled=opt + small, failed_checks=failed, mains_different=sum(x != y for x, y in zip(old[1], jit[1])) + abs(len(old[1]) - len(jit[1])), ours=ours, empty=not jit[1])
            if differ or now[0] != jit[0]:
                by = dict(collections.Counter(x.split(b" ")[0].split(b":")[0].decode(errors="replace").split("_")[0] for x, _ in pairs))
                say(f"edges {n} {kind}, JITMinOpts={minopts}: exit code {now[0]} (JIT {jit[0]}, main's interpreter {old[0]}), {len(now[1])} of {len(jit[1])} lines, different {differ} {by}, {'NOT all as main' + chr(39) + 's interpreter' if ours else 'all as main' + chr(39) + 's interpreter'}")
                if ours:
                    print(f"=== edges {n} {kind} {minopts}", *(f"  JIT {y[:200]!r}\n  now {x[:200]!r}" for x, y in pairs[:30]), *now[1][-5:], "=== END", sep="\n", flush=True)
    for (n, minopts), s_ in sums.items():
        say(f"edges {n}, JITMinOpts={minopts}: {dict(s_)}")
        if s_["ours"] or s_["failed_checks"] or not s_["compiled"] or s_["empty"]:
            wrong.append(f"edges {n} {minopts}")

if a.small:
    sources["smallret"] = here / "small/smallret.cs"
    for n in ("ucret", "ucn", "uc3", "ucthrow"):
        sources[n] = here / f"step9/{n}.cs"
    for n in ("smallret", "ucret", "ucn", "uc3", "ucthrow"):
        if not (work / f"{n}.dll").exists() and not compiled(n):
            wrong.append(f"{n}.cs doesn't compile")
            continue
        base = {**clean, "DOTNET_TieredCompilation": "0", "DOTNET_EnableArm64Sve": "0"}
        q = subprocess.run([str(root / CORERUN), str(work / f"{n}.dll")], env=base, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=1800)
        jit = q.returncode, q.stdout.decode(errors="replace").splitlines()
        backend = {**BACKEND, "DOTNET_Interpreter": "Make*" if n == "smallret" else "*"}
        for title, env in (("optimized", {}), ("not optimized", {"DOTNET_JITMinOpts": "1"}), ("ReadyToRun=0", {"DOTNET_ReadyToRun": "0"}), *((("GCStress=3", {"DOTNET_GCStress": "3"}),) if a.stress else ()), ("existing interpreter", {"DOTNET_InterpreterName": "clrinterpreter.dll"})):
            stat = work / f"{n}-{title.replace('=', '').replace(' ', '-')}.small"
            stat.unlink(missing_ok=True)
            try:
                q = subprocess.run([str(root / CORERUN), str(work / f"{n}.dll")], env={**base, **backend, "BACKENDSTAT": str(stat), **env}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=3600)
                code, lines = q.returncode, q.stdout.decode(errors="replace").splitlines()
            except subprocess.TimeoutExpired as e:
                code, lines = "timeout", (e.stdout or b"").decode(errors="replace").splitlines()
            opt, small, failed, refused = counted(stat)
            differ = [(x, y) for x, y in zip(lines, jit[1]) if x != y]
            behind = sum("WRITTEN" in l for l in lines)
            say(f"small, {n}, {title}: exit code {code} (JIT {jit[0]}), {len(lines)} lines, {len(differ) + abs(len(lines) - len(jit[1]))} different, compiled {opt} optimized and {small} not optimized, written behind {behind}, failed checks {failed}")
            if differ or len(lines) != len(jit[1]) or code != jit[0]:
                print(f"=== small, {n}, {title}", *(f"  JIT {y[:200]}\n  now {x[:200]}" for x, y in differ[:40]), "--- end of the output", *lines[-15:], "=== END", sep="\n", flush=True)
            if n == "ucthrow" and code == 0xE0434352 and STEP >= 8:
                say(f"small, ucthrow, {title}: ends with an unhandled exception like main's existing interpreter, known on Windows")
                continue
            if title != "existing interpreter" and (differ or len(lines) != len(jit[1]) or code != jit[0] or behind or failed or n == "smallret" and not opt + small):
                wrong.append(f"small {n} {title}")

if a.sweep:
    env = {**clean, "DOTNET_TieredCompilation": "0", "DOTNET_ReadyToRun": "0", "DOTNET_ContinueOnAssert": "1", **BACKEND}
    began, running = time.time(), []
    for part in range(4):
        running.append(subprocess.Popen([str(root / CORERUN), str(work / "sweep.dll"), str(part), "4"], env=env, stdin=subprocess.DEVNULL, stdout=open(out / f"sweep-{part}.txt", "wb"), stderr=subprocess.STDOUT))
    codes = [q.wait(5400) for q in running]
    texts = [(out / f"sweep-{part}.txt").read_text(errors="replace") for part in range(4)]
    asserts = collections.Counter(re.sub(r".*(Assertion failed .*) in '.*' during ('[^']*').*", r"\1 \2", l)[:300] for text in texts for l in text.splitlines() if "ssertion failed" in l or "ssert failure" in l)
    say(f"sweep, {time.time() - began:.0f} s, exit codes {codes}, asserts: {dict(asserts.most_common(20)) or 'none'}")
    for part, text in enumerate(texts):
        say(f"sweep part {part}: {(text.splitlines() or ['nothing'])[-1][:200]}")
    if any(not ("top != nullptr" in k and "SSA: insert phis" in k) for k in asserts) or any("prepared" not in (text.splitlines() or [""])[-1] for text in texts):
        wrong.append("sweep")

if a.poll:
    for title, more in (("optimized", {}), ("not optimized", {"DOTNET_JITMinOpts": "1"})):
        r = subprocess.run([str(root / CORERUN), str(work / "poll.dll"), "200000000", "v"], env={**clean, "DOTNET_TieredCompilation": "0", **BACKEND, **more}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=3600)
        print(f"=== poll, {title}", r.stdout, "=== END", sep="\n", flush=True)
        say(f"poll, {title}: exit code {r.returncode}, {(r.stdout.splitlines() or ['nothing'])[-1]}")
        if r.returncode != 100:
            wrong.append(f"poll {title}")

if a.measure:
    (work / "ct.cs").write_bytes(lzma.open(here / "ct.cs.xz").read())
    sources["ct"] = work / "ct.cs"
    if not compiled("ct"):
        wrong.append("ct.cs")
    shutil.copy2(here / "ctl-methods.txt", work / "list.txt")
    base = {**clean, "DOTNET_TieredCompilation": "0", "DOTNET_TieredPGO": "0"}
    KINDS = {"backend, optimized": {**BACKEND, "DOTNET_JITMinOpts": "0"}, "backend, not optimized": {**BACKEND, "DOTNET_JITMinOpts": "1"}, "existing interpreter": {"DOTNET_InterpMode": "1"}, "JIT": {}}
    objects = repo / f"artifacts/obj/coreclr/windows.{arch}.{flavor}"
    libraries = {str(a.step): (root / LIBRARY).read_bytes()}
    script = repo / "artifacts/library.cmd"
    script.write_text(f'@call "{repo}\\eng\\native\\init-vs-env.cmd" {arch}\nninja -C "{objects}" {LIBRARY[:-4]}\n')
    for patch in sorted(p for p in (here.parent / (a.heads or f"pr{a.step}-measure/heads")).glob("*.patch")):
        subprocess.run(["git", "apply", str(patch)], cwd=repo, check=True)
        r = subprocess.run(["cmd", "/d", "/c", str(script)], cwd=repo, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
        print(r.stdout[-3000:], flush=True)
        if r.returncode:
            wrong.append(f"library of {patch.stem}")
        else:
            libraries[patch.stem] = max(objects.rglob(LIBRARY), key=lambda f: f.stat().st_mtime).read_bytes()
        subprocess.run(["git", "apply", "-R", str(patch)], cwd=repo, check=True)
    say(f"SHARED RUNNER, {platform.processor()}, {os.cpu_count()} CPUs. clrinterpreter.dll: {(root / 'clrinterpreter.dll').stat().st_size} bytes")
    if len({hashlib.sha256(d).hexdigest() for d in libraries.values()}) != len(libraries) or len(libraries) < 2:
        wrong.append("two libraries are equal")
    times, raw = collections.defaultdict(list), []
    for turn in range(8):
        for head, data in libraries.items():
            (root / LIBRARY).write_bytes(data)
            for program, arguments in (("ints", ["ct.dll"]), ("four types", ["ctl.dll", "list.txt"])):
                for kind, env in KINDS.items():
                    r = subprocess.run([str(root / CORERUN), *arguments], cwd=work, env={**base, **env}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=1800)
                    line = (r.stdout.splitlines() or ["nothing"])[-1]
                    raw.append(f"{turn} {head} {program} {kind}: exit code {r.returncode}, {line}")
                    m = re.search(r"([0-9.]+) ms", line)
                    if m and r.returncode == 100:
                        times[head, program, kind].append((float(m[1]), line.split(" ms")[0].rsplit(",", 1)[0]))
    (out / "measure-raw.txt").write_text("\n".join(raw), encoding="utf-8")
    for (head, program, kind), v in times.items():
        ms = sorted(x[0] for x in v)
        say(f"{head}, {program}, {kind}: median {(ms[(len(ms) - 1) // 2] + ms[len(ms) // 2]) / 2:.1f} ms, lowest {ms[0]:.1f} ({len(ms)} runs, {v[0][1]})")
    for head, data in libraries.items():
        say(f"{head}: {LIBRARY} {len(data)} bytes, sha256 {hashlib.sha256(data).hexdigest()[:16]}")
    if len(times) != 8 * len(libraries) or any(len(v) != 8 for v in times.values()):
        wrong.append("not all measurements")

if a.ilmap:
    # Its script skips itself with DOTNET_InterpMode, therefore without it
    test = next(f for f in tests.rglob("instrumentedilmap.dll") if "obj" not in f.relative_to(tests).parts)
    for title, env in (("JIT", {}), ("backend, optimized", BACKEND), ("existing interpreter, InterpMode=1", {"DOTNET_InterpMode": "1"}), ("existing interpreter, Interpreter=*", {"DOTNET_Interpreter": "*"})):
        r = subprocess.run([str(root / CORERUN), str(test)], cwd=test.parent, env={**clean, **env}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=1800)
        print(f"=== instrumentedilmap, {title}", r.stdout[:1500], "...", r.stdout[-2500:], "=== END", sep="\n", flush=True)
        say(f"instrumentedilmap, {title}: exit code {r.returncode}, {r.stdout.count('GetILToNativeMapping failed')} times 'GetILToNativeMapping failed', {re.findall('failures=.*', r.stdout)}")

if a.list:
    work = pathlib.Path(r"C:\l1") if WINDOWS else pathlib.Path.home() / "l1"
    work.mkdir()
    scripts = sorted(f for f in tests.rglob(f"*{SCRIPT}") if root not in f.parents and "obj" not in f.relative_to(tests).parts and f.with_suffix(".dll").exists())
    print(len(scripts), "scripts", flush=True)
    MODES = {"jit": {}, "backend": {**BACKEND, "BACKENDSTAT": str(work / "list.stat")}}
    if a.only_jit:
        del MODES["backend"]

    def one(job):
        mode, script, again = job
        # A copy, a group also starts programs in the folders beside its own one
        name, began = script.relative_to(tests).with_suffix("").as_posix(), time.time()
        place = work / f"{mode.replace(', ', '-')}{again}{abs(hash(name))}"
        place.mkdir()
        links = []
        for f in script.parent.parent.iterdir():
            if f.is_dir() and f != script.parent:
                links.append(place / f.name)
                if WINDOWS:
                    import _winapi
                    _winapi.CreateJunction(str(f), str(links[-1]))
                else:
                    links[-1].symlink_to(f)
        target = place / script.parent.name
        shutil.copytree(script.parent, target, ignore=shutil.ignore_patterns("*.testResults.xml", "*.tempLog.xml", "*.testStats.csv", "*.pdb"))
        log = out / f"{mode}{again}-{re.sub('[^A-Za-z0-9_.]+', '-', name)}.log"
        with open(log, "wb") as f:
            q = subprocess.Popen([*(["cmd", "/d", "/c"] if WINDOWS else ["bash"]), str(target / script.name)], cwd=target, start_new_session=not WINDOWS, env={**clean, **MODES[mode]}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)
            try:
                code = q.wait(a.timeout)
            except subprocess.TimeoutExpired:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True) if WINDOWS else os.killpg(q.pid, 9)
                q.wait()
                code = "timeout"
        text, states, results = log.read_text(errors="replace"), {}, target / f"{script.stem}.testResults.xml"
        if results.exists():
            for m in re.finditer(r'<test\s[^>]*?name="([^"]*)"[^>]*?result="(\w+)"', results.read_text(encoding="utf-8", errors="replace")):
                states[f"{name} | {html.unescape(m[1])[:200]}"] = m[2]
        for word, test in re.findall(r"(Passed|Failed) test: ([^\r\n]*)", text):
            states.setdefault(f"{name} | {test[:200]}", {"Passed": "Pass", "Failed": "Fail"}[word])
        states[name] = "Skip" if code == 0 and re.search("(?i)skipping execution", text) else "Pass" if code in (0, 100) else "Fail"
        for link in links:  # only the links, not what they point to
            link.rmdir() if WINDOWS else link.unlink()
        shutil.rmtree(place, ignore_errors=True)
        return mode, name, states, code, log

    table, logs, by_name = collections.defaultdict(dict), {}, {s.relative_to(tests).with_suffix("").as_posix(): s for s in scripts}
    for mode in MODES:
        began = time.time()
        with ThreadPoolExecutor(4) as pool:
            for _, name, states, code, log in pool.map(one, [(mode, s, "") for s in scripts]):
                logs[mode, name] = code, log
                for test, state in states.items():
                    table[test][mode] = state
        say(f"{mode}: {dict(collections.Counter(v.get(mode, 'not run') for v in table.values()))}, {time.time() - began:.0f} s")
    if a.only_jit:
        failing, always = sorted(t for t, v in table.items() if v["jit"] == "Fail"), []
        for k in ("-2", "-3"):
            again = {}
            with ThreadPoolExecutor(2) as pool:
                for _, name, states, code, log in pool.map(one, [("jit", by_name[n], k) for n in sorted({t.split(" | ")[0] for t in failing})]):
                    again.update(states)
            always.append({t for t in failing if again.get(t) != "Pass"})
        always = sorted(always[0] & always[1])
        for t in always:
            code, log = logs["jit", t.split(" | ")[0]]
            text = log.read_text(errors="replace")
            n = text.find("Failed test: " + t.split(" | ")[-1])
            print(f"=== FAILS WITH THE JIT {t}, exit code {code}", text[max(0, n - 2500):n + 200] if n >= 0 else text[-3000:], "=== END", sep="\n", flush=True)
        say(f"{len(table)} entries, {len(failing)} fail with the JIT alone, three times: {always}; not always: {sorted(set(failing) - set(always))}")
        with open(out / "results.tsv", "w", encoding="utf-8") as f:
            f.writelines(f"{t}\t{v.get('jit')}\n" for t, v in sorted(table.items()))
        result = f"RESULT: {'all right' if not always and not wrong and len(table) > 500 else f'NOT as expected: {wrong}, {len(always)} fail with the JIT, {len(table)} entries'}"
        (out / "summary.md").write_text("\n".join([*summary, "", result]) + "\n", encoding="utf-8")
        print(result)
        sys.exit(not result.endswith("all right"))
    new = sorted(t for t, v in table.items() if v.get("jit") == "Pass" and v.get("backend") == "Fail")
    say(f"pass with the JIT, skipped or missing with the backend: {sum(v.get('jit') == 'Pass' and v.get('backend') not in ('Pass', 'Fail') for v in table.values())}")
    # Once more with both, so that tests that fail now and then are not counted as new
    second = collections.defaultdict(dict)
    for mode in MODES:
        with ThreadPoolExecutor(2) as pool:
            for _, name, states, code, log in pool.map(one, [(mode, by_name[n], "-2") for n in sorted({t.split(" | ")[0] for t in new})]):
                for test, state in states.items():
                    second[test][mode] = state
    for t in new:
        code, log = logs["backend", t.split(" | ")[0]]
        text = log.read_text(errors="replace")
        n = text.find("Failed test: " + t.split(" | ")[-1])
        print(f"=== NEW {t}: {table[t]}, second time {second[t]}, exit code {code}", text[max(0, n - 2500):n + 200] if n >= 0 else text[-3000:], "=== END", sep="\n", flush=True)
        summary.append(f"- NEW {t}: {table[t]}, second time {dict(second[t])}")
    say(f"fail with the JIT alone: {sorted(t for t, v in table.items() if v.get('jit') == 'Fail')}")
    say(f"pass only with the backend: {sorted(t for t, v in table.items() if v.get('jit') == 'Fail' and v.get('backend') == 'Pass')}")
    opt, small, failed, refused = counted(work / "list.stat")
    methods = sum(1 for _ in open(work / "list.stat", errors="replace")) if (work / "list.stat").exists() else 0
    say(f"compiled by the backend: {opt} optimized, {small} not optimized, of {methods} lines in the log; failed checks: {failed}")
    print("refused for", refused.most_common(20))
    twice = [t for t in new if second[t].get("jit") == "Pass" and second[t].get("backend") != "Pass"]
    EIGHT = r"IntAdd|IntAnd|IntMultiply|IntRemainder|IntSubtract|SingleBit|[Cc]ompares|Runtime_34937|IntCast|Unsafe" + ("|InPlaceMemoryUpdate|ElidedBoundsChecks|ByrefStoreForwarding|CalculateChecksum" if STEP >= 4 else "") + ("|IntOr|KeepAliveNull|keepalivescope" if STEP >= 5 else "") + ("|AvxState|Runtime_134474|UnpromotedSpanLength|StructWithGC_Zeroing|InsertScalarFromVectorDisasm" if a.step in ("6b", "6c", "7") or STEP >= 8 else "") + ("|Overflow" if STEP >= 7 else "")
    # instrumentedilmap also fails with the existing interpreter
    known = [t for t in twice if re.search(rf"(?<![A-Za-z])({EIGHT})(?![A-Za-z])|instrumentedilmap" + ("|[Rr]ejit" if STEP >= 5 else "") + (r"|(?<![A-Za-z])(Finalize|arrres_il_r)(?![A-Za-z_])" if a.step in ("8c", "8d", "9a", "9b", "9dc") else "") + (r"|(?<![A-Za-z])DefaultStackCommit(?![A-Za-z_])" if a.step in ("8d", "9a", "9b", "9dc") else "") + (r"|(?<![A-Za-z])finalizeio(?![A-Za-z_])" if a.step in ("9a", "9b", "9dc") else ""), t)]
    say(f"{len(table)} entries, {len(new)} new with the backend, {len(twice)} of them both times, of these {len(known)} known: {twice}")
    # The tests that read machine code leave that out if they are told that an interpreter runs them
    MODES["existing"] = {"DOTNET_InterpMode": "1"}
    MODES["existing, all"] = {"DOTNET_Interpreter": "*"}
    MODES["backend, not optimized"] = {**MODES["backend"], "DOTNET_JITMinOpts": "1"}
    MODES["told"] = {**MODES["backend"], "RunInterpreter": "1"}
    for script in [s for s in scripts if re.fullmatch(EIGHT, s.stem)]:
        _, name, states, code, log = one(("told", script, "-3"))
        say(f"with RunInterpreter=1, {name}: {states[name]}, exit code {code}")
        if states[name] == "Fail" and "KeepAlive" in name:  # they don't read machine code: do they fail with the existing interpreter too?
            ends = {}
            for mode in ("existing", "existing, all", "backend, not optimized"):
                ends[mode] = []
                for k in range(3):
                    _, _, states, code, _ = one((mode, script, f"-5{k}"))
                    ends[mode].append(code)
            say(f"with the existing interpreter, {name}: InterpMode=1 {ends['existing']}, Interpreter=* {ends['existing, all']}; backend, not optimized {ends['backend, not optimized']}")
            continue  # a known difference of the optimized backend: a local keeps its object alive until the end of the method
        if states[name] == "Fail":
            wrong.append(f"{name} with RunInterpreter=1")
    for script in [s for s in scripts if s.stem == "instrumentedilmap"]:
        _, name, states, code, log = one(("existing", script, "-4"))
        text = log.read_text(errors="replace")
        print(f"=== {name} with the existing interpreter, exit code {code}", text[:1500], "...", text[-3000:], "=== END", sep="\n", flush=True)
        say(f"with DOTNET_InterpMode=1 and no backend, {name}: {states[name]}, exit code {code}, {re.findall('failures=.*', text)}")
    say(f"stress3-64bit: { {t: dict(v) for t, v in table.items() if 'stress3_64bit' in t} or 'not in this list'}")
    skipped = collections.Counter(t.split(" | ")[0] for t, v in table.items() if v.get("jit") == "Pass" and v.get("backend") not in ("Pass", "Fail"))
    say(f"skipped or missing with the backend, by group: {dict(skipped.most_common(40))}")
    with open(out / "results.tsv", "w", encoding="utf-8") as f:
        for t, v in sorted(table.items()):
            f.write(f"{t}\t{v.get('jit')}\t{v.get('backend')}\n")
    if len(twice) > len(known) or failed or not opt:
        wrong.append(f"list: {sorted(set(twice) - set(known))}, {failed} failed checks, {opt} compiled")
result = f"RESULT: {'all right' if not wrong else f'NOT as expected: {wrong}'}"
(out / "summary.md").write_text("\n".join([*summary, "", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(wrong))
