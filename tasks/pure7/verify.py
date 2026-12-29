"""The interpreter with the JIT as its only compiler. Runs tests with purerun.py, which repeats each failure with the native JIT.
The build has both compilers (then the first one is switched off) or, without --both, only the JIT"""
import argparse, hashlib, json, os, pathlib, re, shutil, subprocess, sys, tempfile

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument("--" + name, required=True)
p.add_argument("--both", action="store_true", help="a build with both compilers")
p.add_argument("--only", default="", help="regular expression for the names of the tests")
p.add_argument("--list", action="store_true", help="the tests of cs.list")
p.add_argument("--il", action="store_true", help="the IL tests of the repository")
p.add_argument("--static", action="store_true", help="the compiler is linked into the runtime, there is no native JIT to compare with")
p.add_argument("--shard", default="1/1")
p.add_argument("--modes", default="count,full")
p.add_argument("--at-least", type=int, default=1, metavar="TESTS")
p.add_argument("--timeout", default="900")
p.add_argument("--silent", action="store_true", help="also silent.py with the programs of small/")
p.add_argument("--first", action="store_true", help="first a normal program with the testhost of the build, and check.py")
a = p.parse_args()
here, root, out = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.core_root), pathlib.Path(a.out) / a.phase
out.mkdir(parents=True, exist_ok=True)


def result(text):
    print("RESULT:", text)
    sys.exit(not text.startswith("all"))


early = []
if a.first:
    r = subprocess.run([sys.executable, "-u", str(here / "usertest.py"), a.repo], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    print("=== usertest.py", r.stdout, "=== END", sep="\n", flush=True)
    if r.returncode:
        early.append("usertest.py: " + (r.stdout.strip().splitlines() or ["no output"])[-1])
    # A normal program with the testhost and with the runtime pack as the build has made them, before anything is copied
    repo, WINDOWS = pathlib.Path(a.repo).resolve(), os.name == "nt"
    exe, work = "dotnet.exe" if WINDOWS else "dotnet", pathlib.Path(tempfile.mkdtemp())
    host = next((repo / "artifacts/bin/testhost").glob("net*"))
    shared = next((host / "shared/Microsoft.NETCore.App").iterdir())
    for title, folder in (("testhost", shared), *(("runtime pack", f) for f in (repo / "artifacts/bin").glob("microsoft.netcore.app.runtime.*/*/runtimes/*/native"))):
        there = sorted(f.name for f in folder.iterdir() if re.search("clrjit_universal_interp_|clrinterpreter", f.name) and f.suffix in (".dll", ".so", ".dylib"))
        print(f"{title}: {there}", flush=True)
        if not any("universal_interp" in n for n in there) or (len(there) == 2) != a.both:
            early.append(f"{title} contains {there}")
    sdk, managed = sorted((repo / ".dotnet/sdk").iterdir())[-1], []
    for f in sorted(shared.glob("*.dll")):
        data = f.read_bytes()
        pe = int.from_bytes(data[60:64], "little")
        at = pe + 24 + (112 if data[pe + 24:pe + 26] == b"\x0b\x02" else 96) + 112
        if int.from_bytes(data[at:at + 4], "little"):
            managed.append(f)
    (work / "app.rsp").write_text("\n".join(f'-r:"{f}"' for f in managed))
    made = subprocess.run([str(repo / ".dotnet" / exe), "exec", str(sdk / "Roslyn/bincore/csc.dll"), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-langversion:preview", f"-out:{work / 'App.dll'}", f"@{work / 'app.rsp'}", str(here.parent / "interp-pack/App.cs")], capture_output=True, text=True)
    print(made.stdout, made.stderr, flush=True)
    (work / "App.runtimeconfig.json").write_text(json.dumps({"runtimeOptions": {"tfm": "net12.0", "framework": {"name": "Microsoft.NETCore.App", "version": shared.name}}}))
    clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
    outputs = {}
    for title, settings in (("no settings", {}), ("InterpMode=1", {"DOTNET_InterpMode": "1"}), ("InterpMode=3", {"DOTNET_InterpMode": "3"}), ("InterpMode=3, no precompiled code", {"DOTNET_InterpMode": "3", "DOTNET_ReadyToRun": "0"})):
        r = subprocess.run([str(host / exe), str(work / "App.dll")], cwd=work, env={**clean, **settings, "DOTNET_ROOT": str(host), "DOTNET_MULTILEVEL_LOOKUP": "0"}, stdin=subprocess.DEVNULL, capture_output=True, text=True, errors="replace", timeout=900)
        outputs[title] = (r.returncode, r.stdout)
        right = r.returncode == 100 and r.stdout == outputs["no settings"][1]
        print(f"testhost, {title}: exit code {r.returncode}, {'right' if right else 'WRONG'}", "" if right else (r.stdout + r.stderr)[-1500:], flush=True)
        if not right:
            early.append(f"testhost, {title}")
    print("FIRST CHECKS:", early or "as expected", flush=True)
found = [f for f in sorted((pathlib.Path(a.repo) / "artifacts/bin/coreclr").glob("*.*.*/*clrjit_universal_interp_*")) if f.suffix in (".dll", ".so", ".dylib")]
if bool(found) == a.static:
    result("wrong build, the interpreter's JIT is " + ("a library" if found else "missing"))
products = found[0].parent if found else next((pathlib.Path(a.repo) / "artifacts/bin/coreclr").glob("*.*.*/*coreclr.*")).parent
for f in products.glob("*"):
    if re.fullmatch(r"(lib)?(coreclr|clrjit|clrinterpreter|clrjit_universal_interp_\w+)\.(dll|so|dylib)", f.name):
        print(f.name, f.stat().st_size, hashlib.sha256(f.read_bytes()).hexdigest(), flush=True)
        (root / f.name).unlink(missing_ok=True)
        shutil.copy2(f, root / f.name)
first = [str(f) for folder in (products, root) for f in folder.glob("*clrinterpreter.*") if f.suffix in (".dll", ".so", ".dylib")]
if len(first) != (2 if a.both else 0):
    result(f"wrong build, the first compiler: {first or 'missing'}")
if a.first:
    r = subprocess.run([sys.executable, "-u", str(here / "check.py"), str(root), str(a.tests), str(pathlib.Path(a.repo) / ".dotnet")], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    print("=== check.py", r.stdout, "=== END", sep="\n", flush=True)
    if r.returncode:
        early.append("check.py: " + (r.stdout.strip().splitlines() or ["no output"])[-1])
command = [sys.executable, "-u", str(here / "purerun.py"), str(out / "runs.tsv"), "--root", str(root), *(["--il", str(pathlib.Path(a.tests) / "il")] if a.il else ["--tests", a.tests]), "--modes", a.modes,
           "--only", a.only, "--shard", a.shard, "--known", str(here / "known.txt"), "--jobs", "4", "--timeout", a.timeout]
if a.list:
    command += ["--list", str(here / "cs.list")]
lines = []
process = subprocess.Popen(command, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, encoding="utf-8", errors="replace")
for line in process.stdout:
    print(line, end="", flush=True)
    lines.append(line.rstrip("\n"))
code = process.wait()
(out / "purerun.txt").write_text("\n".join(lines), encoding="utf-8")
count = next((re.match(r"(\d+) tests, (\d+) runs", l) for l in lines if re.match(r"\d+ tests, \d+ runs", l)), None)
new = [l.replace("ONLY THE ORIGINAL COMPILER PASSES, the native JIT fails too:", "ONLY HERE").split(" ") for l in lines if l.startswith(("ONLY HERE", "ONLY THE ORIGINAL"))]
if not count or code not in (0, 1) or bool(code) != bool(new):
    result(f"the runs did not end, exit code {code}")
rows = [l.rstrip("\n").split("\t") for l in open(out / "runs.tsv", encoding="utf-8")]
print("FALLBACKS AND ASSERTIONS", *["\t".join(r) for r in rows if len(r) > 4 and re.search("Interpreter|Assert", r[4])][:200], sep="\n")
print("NOT 100", *["\t".join(r) for r in rows if r[2] != "100"], sep="\n")
for r in new[:40]:
    name = out / "runs.logs" / f"{r[2]}.{r[3]}.log"
    if name.exists():
        print(f"=== {r[2]} {r[3]}", name.read_text(errors="replace")[-3000:], sep="\n")
if a.list:
    names = {r[0] for r in rows}
    wanted = [l.strip().split("\t")[0] for l in open(here / "cs.list", encoding="utf-8") if l.strip()]
    print(f"{len(wanted)} tests in the list, {len(names)} ran in part {a.shard}")
if a.static:
    print("The libraries of the runtime:", *sorted(f.name for f in root.glob("*") if re.search("clrjit|clrinterp|coreclr", f.name)))
    bad = sorted({(r[0], r[1]) for r in rows if r[1] not in ("jit", "old") and r[2] != "100"})
    print("STATIC, NOT 100", *["\t".join(b) for b in bad], sep="\n")
    result(f"{'all' if not bad else len(bad)} of {count[2]} runs " + ("pass" if not bad else "fail"))
if a.silent:
    # The programs for silent wrong results; the script wants them as small/*.dll beside itself
    repo, place = pathlib.Path(a.repo).resolve(), out / "silent"
    (place / "small").mkdir(parents=True)
    shutil.copy2(here / "silent.py", place / "silent.py")
    sdk, managed = sorted((repo / ".dotnet/sdk").iterdir())[-1], [f for f in root.glob("System*.dll") if ".Native" not in f.name]
    (place / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in managed))
    clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
    for f in sorted((here / "small").glob("*.cs")):
        made = subprocess.run([str(repo / ".dotnet" / ("dotnet.exe" if os.name == "nt" else "dotnet")), "exec", str(sdk / "Roslyn/bincore/csc.dll"), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-unsafe+", "-warn:0", "-langversion:preview", f"-out:{place / 'small' / (f.stem + '.dll')}", f"@{place / 'refs.rsp'}", str(f)], capture_output=True, text=True, env=clean)
        if made.returncode:
            early.append(f"{f.name} doesn't compile")
            print(made.stdout[-1500:], flush=True)
    r = subprocess.run([sys.executable, "-u", str(place / "silent.py"), str(root)], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    last = (r.stdout.strip().splitlines() or ["no output"])[-1]
    print("=== silent.py", r.stdout[-6000:], "=== END", sep="\n", flush=True)
    print("SILENT:", last, flush=True)
    if r.returncode or not re.match(r"\d+ runs, 0 different", last):
        early.append(f"silent.py: {last[:200]}")
if early:
    result(f"these checks fail: {early}, {len(new)} of {count[2]} runs fail only here")
if int(count[1]) < a.at_least:
    result(f"only {count[1]} tests")
result(f"all {count[2]} runs pass, or fail with the native JIT too, or are known" if not new else f"{len(new)} of {count[2]} runs fail only here: " + ", ".join(r[2] + "/" + r[3] for r in new[:30]))
