"""Compares the speed of the interpreter on main and with two variants of a change. All Release builds are made and measured on the same machine, in turns.
speed3.py <repository> <results> <commit of main> <name>=<commit> <name>=<commit>, the first variant is the commit that is already checked out"""
import csv, json, math, os, pathlib, re, shutil, statistics, struct, subprocess, sys, time

repo, results, main = pathlib.Path(sys.argv[1]), pathlib.Path(sys.argv[2]), sys.argv[3]
variants = dict(v.split("=") for v in sys.argv[4:])
first, second = variants
here = pathlib.Path(__file__).resolve().parent
results.mkdir(parents=True, exist_ok=True)
product = repo / "artifacts/bin/coreclr/windows.x64.Release"
os.environ["MSBUILDDISABLENODEREUSE"] = "1"
environment = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
summary = []


def say(text):
    print(text, flush=True)
    summary.append(text)


def finish(text, code):
    say(text)
    (results / "after.txt").write_text(text, encoding="utf-8")
    (results / "after").mkdir(exist_ok=True)
    (results / "after/summary.md").write_text("\n".join(summary) + "\n", encoding="utf-8")
    sys.exit(code)


def run(*command, check=True):
    print(">", *command, flush=True)
    code = subprocess.run([str(c) for c in command], cwd=repo).returncode
    if code and check:
        finish(f"RESULT: failed with exit code {code}: {' '.join(map(str, command))[:200]}", 1)
    return code


def stop_build_servers():
    """They keep the build tasks of the first build loaded, so the second build can't write them"""
    subprocess.run([str(repo / ".dotnet/dotnet.exe"), "build-server", "shutdown"], cwd=repo)
    subprocess.run(["taskkill", "/F", "/IM", "dotnet.exe"])
    time.sleep(5)


def tool(line):
    """Output of a tool of Visual Studio"""
    script = repo / "artifacts/tool.cmd"
    script.write_text(f'@call "{repo}\\eng\\native\\init-vs-env.cmd" x64 >nul\n@{line}\n')
    return subprocess.run(["cmd", "/d", "/c", str(script)], cwd=repo, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace").stdout


def machine_code(name):
    """The code of the interpreter loop, with the blocks that the linker moved away from it"""
    dll = product / "coreclr.dll"
    data = dll.read_bytes()
    pe = struct.unpack_from("<I", data, 60)[0]
    count, optional = struct.unpack_from("<H", data, pe + 6)[0], struct.unpack_from("<H", data, pe + 20)[0]
    image = struct.unpack_from("<Q", data, pe + 24 + 24)[0]
    sections = [struct.unpack_from("<IIII", data, pe + 24 + optional + 40 * i + 8) for i in range(count)]
    offset = lambda rva: next(rva - a + raw for size, a, rawsize, raw in sections if a <= rva < a + max(size, rawsize))
    table, size = struct.unpack_from("<II", data, pe + 24 + 112 + 3 * 8)
    entries = [struct.unpack_from("<III", data, offset(table) + i) for i in range(0, size, 12)]

    def root(entry):
        while True:
            at = offset(entry[2] & ~1)
            if not (data[at] >> 3) & 4:  # Chained to another entry
                return entry[0]
            entry = struct.unpack_from("<III", data, at + 4 + 2 * ((data[at + 2] + 1) & ~1))

    names = {int(m[1], 16): m[2] for m in re.finditer(r"^\s+[0-9A-F]{8} ([0-9A-F]{8}) [0-9A-F]{8} [0-9A-F]{8}\s+(\S.*)$", tool(f'dumpbin /nologo /unwindinfo "{dll}"'), re.M)}
    found = {a: n for a, n in names.items() if "InterpExecMethod" in n}
    if not found:
        say(f"{name}: no function InterpExecMethod, similar: {sorted({n for n in names.values() if 'Interp' in n})[:30]}")
        return
    roots = {root(e) for e in entries if e[0] in found}
    parts = sorted((b, e) for b, e, u in entries if root((b, e, u)) in roots)
    say(f"- {name}: InterpExecMethod has {sum(e - b for b, e in parts)} bytes of code in {len(parts)} parts, the largest has {max(e - b for b, e in parts)}. coreclr.dll has {len(data)} bytes")
    with open(results / f"InterpExecMethod-{name}.asm", "w", encoding="utf-8") as f:
        for b, e in parts:
            f.write(f"; part {b:08X} to {e:08X}, {e - b} bytes\n")
            code = tool(f'dumpbin /nologo /disasm:nobytes /range:0x{image + b:X},0x{image + e - 1:X} "{dll}"')
            f.write(code)
            say(f"- {name}: {len(re.findall(r'[ ]call[ ]', code))} calls, {len(re.findall(r'[ ]call .*InterpGetOpcode', code))} of InterpGetOpcode")


def core_root(name):
    target = pathlib.Path(rf"C:\speed\{name}")
    shutil.copytree(libraries, target)
    for file in product.iterdir():
        if file.suffix in (".dll", ".exe"):
            shutil.copy2(file, target / file.name)
    return target / "corerun.exe"


def compiler():
    versions = set()
    for file in (repo / "artifacts/obj/coreclr").rglob("CMakeCXXCompiler.cmake"):
        versions |= set(re.findall(r'set\(CMAKE_CXX_COMPILER_VERSION "([^"]*)"\)', file.read_text(errors="replace")))
    return ", ".join(sorted(versions))


# The first variant
run("cmd", "/d", "/c", "build.cmd", "-s", "clr+libs", "-rc", "Release", "-lc", "Release", "-arch", "x64", "-clrinterpreter")
libraries = next(iter(sorted((repo / "artifacts/bin/testhost").glob("net*-windows-Release-x64/shared/Microsoft.NETCore.App/*"))), None)
if not libraries:
    finish("RESULT: failed, no libraries", 1)
runtimes = {first: core_root(first)}
say(f"- {first}: {variants[first]}, MSVC {compiler()}")
machine_code(first)
source = pathlib.Path(r"C:\speed\InterpreterBenchmarks.cs")
shutil.copy2(repo / "src/tests/JIT/interpreter/Benchmarks/InterpreterBenchmarks.cs", source)
program = source.with_suffix(".dll")
csc = next(iter((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll")))
references = [f"-r:{f}" for f in (repo / "artifacts/bin/microsoft.netcore.app.ref/ref").glob("net*/*.dll")]
run(repo / ".dotnet/dotnet.exe", csc, "-nologo", "-optimize+", "-debug-", "-langversion:preview", f"-out:{program}", *references, source)

# Does the profile of the official builds contain the interpreter?
for file in (pathlib.Path.home() / ".nuget/packages").glob("optimization.windows*pgo.coreclr/*/data/coreclr.pgd"):
    text = tool(f'pgomgr /detail "{file}"')
    lines = [l.strip()[:250] for l in text.splitlines() if "Interp" in l]
    say(f"- profile {file.parts[-3]}: {len(text.splitlines())} lines, {len(lines)} with Interp, {sum('InterpExecMethod' in l for l in lines)} with InterpExecMethod")
    (results / "profile.txt").write_text("\n".join(text.splitlines()[:60] + lines), encoding="utf-8")

for name, commit in ((second, variants[second]), ("main", main)):
    stop_build_servers()
    run("git", "fetch", "-q", "--depth", "1", "origin", commit)
    run("git", "checkout", "-q", "-f", "FETCH_HEAD")
    if name == "main":  # MSVC can't inline a function that must be inlined, main doesn't link without this
        run("git", "apply", "--ignore-whitespace", here / "main-build-only.diff")
    for directory in ("obj", "bin"):
        shutil.rmtree(repo / f"artifacts/{directory}/coreclr")
    run("cmd", "/d", "/c", "build.cmd", "-s", "clr", "-rc", "Release", "-lc", "Release", "-arch", "x64", "-clrinterpreter")
    runtimes[name] = core_root(name)
    say(f"- {name}: {commit}, MSVC {compiler()}")
    machine_code(name)

run("powershell", "-NoProfile", "-Command", "Get-CimInstance Win32_Processor | Format-List Name, NumberOfCores, NumberOfLogicalProcessors")
cpu = subprocess.run(["powershell", "-NoProfile", "-Command", "(Get-CimInstance Win32_Processor)[0].Name"], capture_output=True, text=True).stdout.strip()
say(f"- CPU: {cpu}, {os.cpu_count()} logical processors")
stop_build_servers()
time.sleep(60)
# "main" is measured twice, the difference between the two shows how exact the numbers are
on = {"DOTNET_InterpTieredCompilation": "1"}
SETTINGS = {"base": ("main", {}), f"{first}-off": (first, {}), f"{second}-off": (second, {}), "base2": ("main", {}), f"{first}-on": (first, on), f"{second}-on": (second, on)}
times, sums, bad = {}, {}, []
for turn in range(7):
    order = list(SETTINGS)
    for name in order[turn % len(order):] + order[:turn % len(order)]:
        runtime, extra = SETTINGS[name]
        process = subprocess.run([str(runtimes[runtime]), str(program), "20", "5"], env={**environment, "DOTNET_InterpMode": "1", **extra}, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
        (results / f"{name}.{turn + 1}.txt").write_text(process.stdout, encoding="utf-8")
        rows = [l.split("\t") for l in process.stdout.splitlines() if l.count("\t") == 3]
        print(name, turn + 1, "exit code", process.returncode, len(rows), "benchmarks", flush=True)
        if process.returncode not in (0, 100) or len(rows) != 17:
            bad.append(f"{name} {turn + 1}: exit code {process.returncode & 0xFFFFFFFF:#x}, {len(rows)} benchmarks")
        for test, median, _, checksum in rows:
            times.setdefault(test, {}).setdefault(name, []).append(float(median))
            sums.setdefault(test, set()).add(checksum)
say("")
say("ns per operation, median of 7 runs, and the change against main\n")
say("| Benchmark | " + " | ".join(SETTINGS) + " |\n|---|" + "---:|" * len(SETTINGS))
ratios = {n: [] for n in SETTINGS}
for test, by in times.items():
    cells = []
    for name in SETTINGS:
        value = statistics.median(by.get(name, [math.nan]))
        ratio = value / statistics.median(by.get("base", [math.nan]))
        ratios[name].append(ratio)
        cells.append(f"{value:.2f} ({ratio - 1:+.0%})" if value == value and ratio == ratio else "none")
    say(f"| {test} | " + " | ".join(cells) + " |")
mean = {n: math.exp(statistics.fmean(math.log(x) for x in r if x == x)) - 1 if any(x == x for x in r) else math.nan for n, r in ratios.items()}
spread = [max(v) / min(v) - 1 for by in times.values() for v in by.values()]
say("")
say(f"- Geometric mean against main: " + ", ".join(f"{n} {m:+.1%}" for n, m in mean.items()))
say(f"- Slowest run against the fastest one of the same setting: median {statistics.median(spread):.1%}, largest {max(spread):.1%}" if spread else "- No times")
say(f"- Different checksums: {[t for t, s in sums.items() if len(s) > 1] or 'none'}. Failed runs: {bad or 'none'}")
direct = {}
for state in ("off", "on"):
    direct[state] = (1 + mean[f"{first}-{state}"]) / (1 + mean[f"{second}-{state}"]) - 1
    say(f"- {first} against {second}, optimizer {state}: {direct[state]:+.1%}")
finish(f"RESULT: {'measured' if not bad else 'measured with failures'}, " + ", ".join(f"{n} {m:+.1%}" for n, m in mean.items() if n != "base"), 0)
