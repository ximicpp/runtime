"""speed.py REPO RESULTS [--clang 23,20]: the 17 benchmarks of the interpreter with the optimizer, without and with fix.diff. All Release
builds are made on this machine and measured in turns. On Linux also: which handlers of the loop contain conditional selects"""
import argparse, hashlib, math, os, pathlib, platform, re, shutil, statistics, struct, subprocess, sys, time

p = argparse.ArgumentParser()
p.add_argument("repo", type=pathlib.Path)
p.add_argument("results", type=pathlib.Path)
p.add_argument("--clang", default="")
p.add_argument("--plan", default="old,new", help="the builds with the first compiler: old, control = the same source again, new = fix.diff, loop = fix.diff and loop.diff")
p.add_argument("--others", default="old,new", help="the same for the other compilers")
p.add_argument("--rounds", type=int, default=9)
a = p.parse_args()
WINDOWS = os.name == "nt"
arch = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
system = "windows" if WINDOWS else "linux"
here, repo, results = pathlib.Path(__file__).resolve().parent, a.repo.resolve(), a.results.resolve()
out = results / "after"
out.mkdir(parents=True, exist_ok=True)
product = repo / f"artifacts/bin/coreclr/{system}.{arch}.Release"
objects = repo / f"artifacts/obj/coreclr/{system}.{arch}.Release"
place = pathlib.Path(r"C:\speed" if WINDOWS else "/home/runner/speed")
place.mkdir()
os.environ["MSBUILDDISABLENODEREUSE"] = "1"
environment = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
summary = []


def say(text):
    print(text, flush=True)
    summary.append(text)


def finish(text, code):
    say(text)
    (results / "after.txt").write_text(text, encoding="utf-8")
    (out / "summary.md").write_text("\n".join(summary) + "\n", encoding="utf-8")
    sys.exit(code)


def run(*command):
    print(">", *command, flush=True)
    code = subprocess.run([str(c) for c in command], cwd=repo).returncode
    if code:
        finish(f"RESULT: failed with exit code {code}: {' '.join(map(str, command))[:200]}", 1)


def full_build(subset, clang):
    if WINDOWS:
        run("cmd", "/d", "/c", "build.cmd", "-s", subset, "-rc", "Release", "-lc", "Release", "-arch", arch, "/p:FeatureInterpreter=true")
    else:
        run("./build.sh", "-s", subset, "-rc", "Release", "-lc", "Release", "-arch", arch, *([f"-clang{clang}"] if clang else []), "/p:FeatureInterpreter=true")
    cache = (objects / "CMakeCache.txt").read_text(errors="replace")
    found = [l for l in cache.splitlines() if re.match(r"FEATURE_INTERPRETER:|HAVE_LTO_AND_PGO|CMAKE_CXX_COMPILER:", l)]
    say(f"- settings: {found}")
    if not re.search(r"^FEATURE_INTERPRETER:\w+=1", cache, re.M):
        finish("RESULT: failed, this build has no interpreter", 1)


def rebuild_runtime():
    """Only what a changed source of the runtime needs"""
    if WINDOWS:
        script = repo / "artifacts/again.cmd"
        script.write_text(f'call "{repo}\\eng\\native\\init-vs-env.cmd" {arch}\nninja -C "{objects}" install\nexit /b %ERRORLEVEL%\n')
        run("cmd", "/d", "/c", script)
    else:
        run("ninja", "-C", objects, "install")


def handlers(name, clang):
    """Every handler is a function of its own here. The symbols are in the .dbg file, the code in the library"""
    tool = lambda t: f"llvm-{t}-{clang}" if clang else f"llvm-{t}"
    symbols = subprocess.run([tool("nm"), "-C", "-S", "--defined-only", str(product / "libcoreclr.so.dbg")], capture_output=True, text=True).stdout
    found = sorted({(int(m[1], 16), int(m[2], 16), m[3]) for m in re.finditer(r"^([0-9a-f]+) ([0-9a-f]+) [tT] (?:\S+::)?(Handler_\w+)", symbols, re.M)})
    if not found:
        say(f"- {name}: no functions Handler_*, the loop is one function here")
        return
    first, last = found[0][0], max(b + s for b, s, _ in found)
    text = subprocess.run([tool("objdump"), "-d", "--no-show-raw-insn", f"--start-address={first}", f"--stop-address={last}", str(product / "libcoreclr.so")], capture_output=True, text=True).stdout
    code = [(int(m[1], 16), m[2]) for m in re.finditer(r"^\s*([0-9a-f]+):\s+(\S+)", text, re.M)]
    rows, i = [], 0
    for begin, size, handler in found:
        while i < len(code) and code[i][0] < begin:
            i += 1
        k, ops = i, []
        while k < len(code) and code[k][0] < begin + size:
            ops.append(code[k][1])
            k += 1
        rows.append((handler, len(ops), sum(o in ("csel", "csinc", "cset", "csinv", "csneg", "cinc", "fcsel") or o.startswith("cmov") for o in ops), sum(bool(re.match(r"b\.|cbn?z|tbn?z|j(?!mp)", o)) for o in ops)))
    (out / f"handlers-{name}.tsv").write_text("handler\tinstructions\tselects\tbranches\n" + "".join("\t".join(map(str, r)) + "\n" for r in rows))
    compare = [r for r in rows if re.search(r"_J_|B(EQ|NE|GE|GT|LE|LT)|BR(TRUE|FALSE)", r[0])]
    say(f"- {name}: {len(rows)} handlers, {len(compare)} of them end with a compare and a branch by name. With a conditional select: {sum(r[2] > 0 for r in rows)} of all, {sum(r[2] > 0 for r in compare)} of the branches; branches without any conditional jump: {sum(r[3] == 0 for r in compare)}")
    say(f"  - examples with a select: {[r for r in compare if r[2]][:6]}; without a jump: {[r[0] for r in compare if not r[3]][:6]}")


def code_of(name):
    """Are two builds the same? The hash of the code of the libraries, and on Windows also the code of InterpExecMethod"""
    for library in sorted(product.iterdir()):
        if not re.fullmatch(r"(lib)?(coreclr|clrinterpreter|clrjit|clrjit_universal_interp_\w+)\.(dll|so)", library.name):
            continue
        data = library.read_bytes()
        if WINDOWS:
            pe = struct.unpack_from("<I", data, 60)[0]
            count, optional = struct.unpack_from("<H", data, pe + 6)[0], struct.unpack_from("<H", data, pe + 20)[0]
            parts = [struct.unpack_from("<8sIIII", data, pe + 24 + optional + 40 * i) for i in range(count)]
            code = b"".join(data[raw:raw + min(size, rawsize)] for n, size, _, rawsize, raw in parts if n.rstrip(b"\0") == b".text")
        else:
            start = struct.unpack_from("<Q", data, 40)[0]
            size, count, names = struct.unpack_from("<HHH", data, 58)
            heads = [struct.unpack_from("<IIQQQQ", data, start + size * i) for i in range(count)]
            text = heads[names][4]
            code = b"".join(data[h[4]:h[4] + h[5]] for h in heads if data[text + h[0]:text + h[0] + 5] == b".text")
        say(f"- {name}: {library.name}, {len(code)} bytes of code, sha256 {hashlib.sha256(code).hexdigest()[:16]}")
    if not WINDOWS:
        return
    script = repo / "artifacts/tool.cmd"
    listing = place / f"{name}.asm"
    script.write_text(f'@call "{repo}\\eng\\native\\init-vs-env.cmd" {arch} >nul\n@dumpbin /nologo /disasm:nobytes /section:.text "{product}\\coreclr.dll" > "{listing}"\n'
                      f'@powershell -NoProfile -ExecutionPolicy ByPass -File "{repo}\\src\\coreclr\\scripts\\pgocheck.ps1" "{product}\\coreclr.dll" "{product}\\clrjit.dll"\n')
    say(f"- {name}: " + " | ".join(subprocess.run(["cmd", "/d", "/c", str(script)], capture_output=True, text=True, errors="replace").stdout.strip().splitlines()[-3:]))
    found, current = {}, None
    with open(listing, errors="replace") as f:
        for line in f:
            if line[:1] not in (" ", "\n", ""):
                current = line.strip() if "InterpExecMethod" in line else None
            elif current and line.strip():
                found.setdefault(current, []).append(re.sub(r"\b[0-9A-F]{6,}h?\b", "X", line.split(":", 1)[-1].strip()))
    for label, lines in found.items():
        say(f"- {name}: {label[:80]} {len(lines)} instructions, without addresses sha256 {hashlib.sha256(chr(10).join(lines).encode()).hexdigest()[:16]}")
        (out / f"InterpExecMethod-{name}-{len(lines)}.asm").write_text("\n".join(lines), encoding="utf-8")
    if not found:
        say(f"- {name}: no function InterpExecMethod in the disassembly")
    listing.unlink(missing_ok=True)


def core_root(name):
    target = place / name
    shutil.copytree(libraries, target)
    for file in product.iterdir():
        if file.is_file() and (file.suffix in (".dll", ".exe", ".so") or file.name == "corerun"):
            shutil.copy2(file, target / file.name)
    return target / ("corerun.exe" if WINDOWS else "corerun")


def variants(name, clang, plan):
    for i, kind in enumerate(plan.split(",")):
        patches = {"new": ["fix.diff"], "loop": ["fix.diff", "loop.diff"]}.get(kind.rstrip("0123456789"), [])
        for patch in patches:
            run("git", "apply", here / patch)
        if i:
            # Also without a change: compiled and linked again
            (repo / "src/coreclr/vm/interpexec.cpp").touch()
            rebuild_runtime()
        runtimes[name + kind] = core_root(name + kind)
        code_of(name + kind)
        if not WINDOWS:
            handlers(name + kind, clang)
        for patch in reversed(patches):
            run("git", "apply", "-R", here / patch)


runtimes = {}
compilers = a.clang.split(",") if a.clang else [""]
for i, clang in enumerate(compilers):
    if i:
        for directory in ("obj", "bin"):
            shutil.rmtree(repo / f"artifacts/{directory}/coreclr/{system}.{arch}.Release")
        full_build("clr", clang)
    else:
        full_build("clr+clr.interpjit+libs", clang)
        libraries = next(iter(sorted((repo / "artifacts/bin/testhost").glob(f"net*-{system}-Release-{arch}/shared/Microsoft.NETCore.App/*"))), None)
        if not libraries:
            finish("RESULT: failed, no libraries", 1)
    if i and not list(product.glob("*clrjit_universal_interp*")):
        full_build("clr.interpjit", clang)
    variants(f"clang{clang}-" if clang else "", clang, a.others if i else a.plan)
source = place / "InterpreterBenchmarks.cs"
shutil.copy2(repo / "src/tests/JIT/interpreter/Benchmarks/InterpreterBenchmarks.cs", source)
program = source.with_suffix(".dll")
csc = next(iter((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll")))
references = [f"-r:{f}" for f in (repo / "artifacts/bin/microsoft.netcore.app.ref/ref").glob("net*/*.dll")]
run(repo / ".dotnet" / ("dotnet.exe" if WINDOWS else "dotnet"), "exec", csc, "-nologo", "-optimize+", "-debug-", "-langversion:preview", f"-out:{program}", *references, source)
if WINDOWS:
    subprocess.run([str(repo / ".dotnet/dotnet.exe"), "build-server", "shutdown"], cwd=repo)
    subprocess.run(["powershell", "-NoProfile", "-Command", "(Get-CimInstance Win32_Processor)[0].Name"])
else:
    subprocess.run(["lscpu"])
# The interpreter and the optimizer really run: with a wrong library name the runtime stops, and the optimizer lists its methods
for name, corerun in runtimes.items():
    e = {**environment, "DOTNET_InterpMode": "3", "DOTNET_InterpreterName": "missing-on-purpose"}
    probe = subprocess.run([str(corerun), str(program), "1", "1"], env=e, capture_output=True, text=True, errors="replace", timeout=300)
    listing = place / f"{name}.jit"
    subprocess.run([str(corerun), str(program), "5", "1"], env={**environment, "DOTNET_InterpMode": "1", "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1", "DOTNET_JitDisasmSummary": "1", "DOTNET_JitStdOutFile": str(listing)}, capture_output=True, timeout=900)
    methods = len(re.findall("JIT compiled", listing.read_text(errors="replace"))) if listing.exists() else 0
    used = "Failed to load interpreter" in probe.stdout + probe.stderr
    say(f"- {name}: the interpreter is {'used' if used else 'NOT PROVED'}, the optimizer compiled {methods} methods")
    if not used or not methods:
        finish("RESULT: failed, the interpreter or the optimizer doesn't run", 1)
time.sleep(30)
base = next(iter(runtimes))
settings = {**{n: n for n in runtimes}, f"{base}-again": base}  # the same build twice shows the noise
times, sums, bad = {}, {}, []
for turn in range(a.rounds):
    order = list(settings)
    order = order[turn % len(order):] + order[:turn % len(order)]
    for name in order if turn % 2 == 0 else order[::-1]:
        process = subprocess.run([str(runtimes[settings[name]]), str(program), "20", "5"], env={**environment, "DOTNET_InterpMode": "1", "DOTNET_InterpTieredCompilation": "1"}, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
        (out / f"{name}.{turn + 1}.txt").write_text(process.stdout, encoding="utf-8")
        rows = [l.split("\t") for l in process.stdout.splitlines() if l.count("\t") == 3]
        print(name, turn + 1, "exit code", process.returncode, len(rows), "benchmarks", flush=True)
        if process.returncode not in (0, 100) or len(rows) != 17:
            bad.append(f"{name} {turn + 1}: exit code {process.returncode & 0xFFFFFFFF:#x}, {len(rows)} benchmarks")
        for test, median, _, checksum in rows:
            times.setdefault(test, {}).setdefault(name, []).append(float(median))
            sums.setdefault(test, set()).add(checksum)
say(f"\nns per operation, median of {a.rounds} runs. In brackets the median of the changes of each round against {base}, and in how many rounds it is faster\n")
say("| Benchmark | " + " | ".join(settings) + " |\n|---|" + "---:|" * len(settings))
ratios = {n: [] for n in settings}
for test, by in times.items():
    cells = []
    for name in settings:
        pairs = [y / x for x, y in zip(by[base], by.get(name, []))]
        if not pairs:
            cells.append("none")
            continue
        ratios[name].append(statistics.median(pairs))
        cells.append(f"{statistics.median(by[name]):.2f} ({ratios[name][-1] - 1:+.1%}, {sum(x < 1 for x in pairs)})")
    say(f"| {test} | " + " | ".join(cells) + " |")
mean = {n: math.exp(statistics.fmean(map(math.log, r))) - 1 for n, r in ratios.items() if r}
say(f"\n- Geometric mean against {base}: " + ", ".join(f"{n} {m:+.1%}" for n, m in mean.items()))
for clang in compilers:
    n = f"clang{clang}-" if clang else ""
    for other in [x for x in mean if x.startswith(n) and x != f"{n}old" and f"{n}old" in mean and not x.endswith("-again")]:
        say(f"- {other} against {n}old: {(1 + mean[other]) / (1 + mean[f'{n}old']) - 1:+.1%}")
say(f"- Different checksums: {[t for t, s in sums.items() if len(s) > 1] or 'none'}. Failed runs: {bad or 'none'}")
finish(f"RESULT: measured{' with failures' if bad else ''}, " + ", ".join(f"{n} {m:+.1%}" for n, m in mean.items()), 0)
