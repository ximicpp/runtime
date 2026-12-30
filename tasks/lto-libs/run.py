"""run.py REPO RESULTS ARCHITECTURE: what does LTO bring for src/native/libs on Windows? Builds libs.native in Release with it and without it (patch/lto-all.patch), compares
the libraries and the build files, runs the library tests of System.IO.Compression with the libraries without LTO, and compares the speed of both on this machine"""
import collections, hashlib, json, os, pathlib, platform, re, shutil, statistics, subprocess, sys, time

repo, results, arch = pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve(), sys.argv[3]
here, out = pathlib.Path(__file__).resolve().parent, results / "after"
out.mkdir(parents=True, exist_ok=True)
os.environ["MSBUILDDISABLENODEREUSE"] = "1"
started, summary, bad = time.time(), [], []


def say(text):
    print(f"[{(time.time() - started) / 60:.0f} min] {text}", flush=True)
    summary.append("- " + text)


def finish(text, code):
    print(text, flush=True)
    (results / "after.txt").write_text(text, encoding="utf-8")
    (out / "summary.md").write_text("\n".join([*summary, "", text]) + "\n", encoding="utf-8")
    sys.exit(code)


def run(*command, fatal=True, env=None):
    print(">", *command, flush=True)
    lines, q = [], subprocess.Popen([str(c) for c in command], cwd=repo, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", env=env)
    for line in q.stdout:
        print(line, end="", flush=True)
        lines.append(line.rstrip())
    if q.wait() and fatal:
        finish(f"RESULT: failed, {command[:6]} ended with {q.returncode}", 1)
    return q.returncode, lines


vswhere = r"C:\Program Files (x86)\Microsoft Visual Studio\Installer\vswhere.exe"
studio = subprocess.run([vswhere, "-latest", "-products", "*", "-property", "installationPath"], capture_output=True, text=True).stdout.strip()
dumpbin = sorted(pathlib.Path(studio).glob("VC/Tools/MSVC/*/bin/Host*/*/dumpbin.exe"))[-1]
NAMES = ("System.IO.Compression.Native", "System.Globalization.Native")
say(f"{platform.platform()}, {platform.processor()}, {os.cpu_count()} CPUs, {dumpbin.parents[3].name}")


def facts(dll):
    text = subprocess.run([str(dumpbin), "/nologo", "/headers", "/exports", str(dll)], capture_output=True, text=True, errors="replace").stdout
    section = re.search(r"\.text name\s*\n\s*([0-9A-F]+) virtual size", text)
    exports = re.findall(r"^\s+\d+\s+[0-9A-F]+\s+[0-9A-F]{8}\s+(\S+)", text, re.M)
    return dll.stat().st_size, int(section[1], 16) if section else 0, exports


def native(name):
    """A build of libs.native from nothing, its libraries and the options in its build.ninja"""
    for folder in ("obj", "bin"):
        shutil.rmtree(repo / "artifacts" / folder / "native", ignore_errors=True)
    began = time.time()
    run("cmd", "/d", "/c", "build.cmd", "libs.native", "-c", "Release", "-arch", arch)
    say(f"{name}: build.cmd libs.native -c Release -arch {arch}, {time.time() - began:.0f} s")
    ninja = next(f for f in (repo / "artifacts/obj").rglob("build.ninja") if "System.IO.Compression.Native" in f.read_text(errors="replace"))
    text = ninja.read_text(errors="replace")
    shutil.copy2(ninja, out / f"{name}-build.ninja")
    rules, link = collections.defaultdict(collections.Counter), {}
    for block in re.split(r"\n(?=build )", text):
        head, flags = block.split("\n", 1)[0], re.search(r"^\s+FLAGS = (.*)$", block, re.M)
        if flags and re.search(r"\.c(pp)?(\s|$)", head):
            path = head.lower().split(": ")[0]
            kind = "brotli" if "brotli-build" in path else "zstd" if "zstd-build" in path else "zlib-ng" if "zlibng" in path else "pal_zlib.c" if "pal_zlib.c" in path else "aotminipal, minipal" if "\\minipal\\" in path or path.startswith("build minipal") else "static libraries" if "-static.dir" in path else "own files"
            rules[kind]["with /GL" if re.search(r"(^|\s)[-/]GL(\s|$)", flags[1]) else "without /GL"] += 1
        for n in NAMES:
            if re.match(rf"build \S*{re.escape(n)}\.dll", head) and (m := re.search(r"^\s+LINK_FLAGS = (.*)$", block, re.M)):
                link[n] = m[1]
    say(f"{name}: compile options in build.ninja: {({k: dict(v) for k, v in sorted(rules.items())})}")
    for n, flags in link.items():
        found = re.findall(r"[-/]LTCG\S*", flags, re.I)
        say(f"{name}: link options of {n}.dll: {found or 'no /LTCG'}")
    folder = pathlib.Path("C:/lto") / name
    folder.mkdir(parents=True)
    for n in NAMES:
        shutil.copy2(next(f for f in (repo / "artifacts/bin/native").rglob(f"{n}.dll")), folder / f"{n}.dll")
    return folder


SIZE = len(sys.argv) > 4  # only the libraries of the head as it is and with the patch of this name
before = native("the head" if SIZE else "with LTO")
run("git", "apply", here / f"patch/{sys.argv[4] if SIZE else 'lto-all.patch'}")
after = native("with the patch" if SIZE else "without LTO")
for n in NAMES:
    (s1, t1, e1), (s2, t2, e2) = facts(before / f"{n}.dll"), facts(after / f"{n}.dll")
    say(f"{n}.dll: {s1:,} -> {s2:,} bytes ({(s2 / s1 - 1) * 100:+.1f} %), .text {t1:,} -> {t2:,} ({(t2 / t1 - 1) * 100:+.1f} %), exports {len(e1)} and {len(e2)}, {'the same' if e1 == e2 else 'DIFFERENT: ' + str(sorted(set(e1) ^ set(e2))[:10])}")
    if e1 != e2 or not e1:
        bad.append(f"exports of {n}")
if SIZE:
    finish(f"RESULT: {'complete' if not bad else f'NOT complete: {bad}'}", bool(bad))
# The tests need a whole runtime. It is built from the changed sources
run("cmd", "/d", "/c", "build.cmd", "clr+libs", "-rc", "Release", "-lc", "Release", "-arch", arch)
host = next((repo / "artifacts/bin/testhost").glob("net*Release*"))
shared = next((host / "shared/Microsoft.NETCore.App").iterdir())
for n in NAMES:
    if not (shared / f"{n}.dll").exists():
        say(f"testhost: {n}.dll is not part of the shared framework on Windows")
        continue
    a, b = facts(shared / f"{n}.dll"), facts(after / f"{n}.dll")
    say(f"testhost: {n}.dll {a[0]:,} bytes, .text {a[1]:,}, {'as without LTO' if a[:2] == b[:2] else 'NOT the one without LTO'}")
    if a[:2] != b[:2]:
        shutil.copy2(after / f"{n}.dll", shared / f"{n}.dll")
        say(f"testhost: {n}.dll replaced by the one without LTO")
dotnet = repo / ".dotnet/dotnet.exe"
for project in ("System.IO.Compression/tests/System.IO.Compression.Tests.csproj", "System.IO.Compression.Brotli/tests/System.IO.Compression.Brotli.Tests.csproj"):
    code, lines = run(dotnet, "build", repo / "src/libraries" / project, "-t:Test", "-c", "Release", f"-p:TargetArchitecture={arch}", fatal=False)
    counts = [l.strip() for l in lines if re.search(r"(Tests run|Total): ?\d+", l)]
    say(f"{project.split('/')[-1][:-7]}: exit code {code}, {counts[-1] if counts else 'no counts found'}")
    if code or not counts:
        bad.append(project.split("/")[0])
# The same data for both: sources of the repository, about 50 MB
data = pathlib.Path("C:/lto/data.bin")
with open(data, "wb") as f:
    for source in sorted(p for e in ("*.cs", "*.cpp", "*.md") for p in (repo / "src").rglob(e)):
        f.write(source.read_bytes())
        if f.tell() > 50_000_000:
            break
sdk = sorted((repo / ".dotnet/sdk").iterdir())[-1]
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
hosts = {}
for name, folder in (("with LTO", before), ("without LTO", after)):
    hosts[name] = place = pathlib.Path("C:/lto") / f"host {name}"
    shutil.copytree(host, place)
    target = next((place / "shared/Microsoft.NETCore.App").iterdir())
    for n in NAMES:
        if (target / f"{n}.dll").exists():
            shutil.copy2(folder / f"{n}.dll", target / f"{n}.dll")
app = pathlib.Path("C:/lto/app")
app.mkdir()
managed = [f for f in shared.glob("*.dll") if (f.name.startswith(("System.", "netstandard")) or f.name == "Microsoft.Win32.Primitives.dll") and ".Native" not in f.name]
(app / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in managed))
run(dotnet, "exec", sdk / "Roslyn/bincore/csc.dll", "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-langversion:preview", f"-out:{app / 'Bench.dll'}", f"@{app / 'refs.rsp'}", here / "Bench.cs")
(app / "Bench.runtimeconfig.json").write_text(json.dumps({"runtimeOptions": {"tfm": "net12.0", "framework": {"name": "Microsoft.NETCore.App", "version": shared.name}}}))
times, sizes, loaded = collections.defaultdict(list), collections.defaultdict(set), collections.defaultdict(set)
for turn in range(6):
    for name in list(hosts)[:: 1 if turn % 2 else -1]:
        q = subprocess.run([str(hosts[name] / "dotnet.exe"), str(app / "Bench.dll"), str(data)], cwd=app, env={**clean, "DOTNET_ROOT": str(hosts[name]), "DOTNET_MULTILEVEL_LOOKUP": "0"}, stdin=subprocess.DEVNULL, capture_output=True, text=True, errors="replace", timeout=1800)
        print(f"{turn} {name}: exit code {q.returncode}", q.stdout.replace("\n", " | "), q.stderr[-1500:], flush=True)
        if q.returncode != 100:
            bad.append(f"benchmark {name}")
        for method, level, c, d, size in re.findall(r"^(\w+) (\d+) ([\d.]+) ([\d.]+) (\d+)\s*$", q.stdout, re.M):
            times[name, method, level, "compress"].append(float(c))
            times[name, method, level, "decompress"].append(float(d))
            sizes[method, level].add(int(size))
        loaded[name] |= set(re.findall(r"^loaded .*?(\d+)\s*$", q.stdout, re.M))
say(f"speed: {data.stat().st_size:,} bytes of sources, 6 rounds in turn, 3 passes each, SHARED RUNNER; sizes of the libraries that were loaded: {({k: sorted(v) for k, v in loaded.items()})}")
ratios = collections.defaultdict(list)
for (name, *case) in [k for k in times if k[0] == "with LTO"]:
    a, b = times[("with LTO", *case)], times[("without LTO", *case)]
    ratio = min(b) / min(a)
    ratios[case[0], case[2]].append(ratio)
    say(f"{case[0]} {case[1]} {case[2]}: best with LTO {min(a):.1f} ms, without {min(b):.1f} ms, without / with {ratio:.3f}; medians {statistics.median(a):.1f} and {statistics.median(b):.1f}; compressed size {sorted(sizes[case[0], case[1]])}")
for k, v in ratios.items():
    say(f"{k[0]} {k[1]}: geometric mean of without / with {statistics.geometric_mean(v):.3f}")
if len(times) != 36:
    bad.append("not all measurements")
finish(f"RESULT: {'complete' if not bad else f'NOT complete: {bad}'}", bool(bad))
