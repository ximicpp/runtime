"""Checks where crossgen2 places the fields of types with explicit layout that contain references.
1. readytorun/fieldlayout with its script. Without the fix it must fail, with the fix it must pass, also compiled with RunCrossGen2.
2. 40 random programs (gen4.py) with 60 types of each kind. They compare the offsets in precompiled code with those of the runtime.
   Compiled alone, with --inputbubble and with --composite. With the fix none may be different, and the number of types that
   can't be loaded must be the same as without precompiling. Without the fix the differences are only counted.
3. The unit tests of the type system of crossgen2."""
import argparse, collections, glob, os, pathlib, re, shutil, subprocess, sys, tempfile
import xml.etree.ElementTree as ET
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--seeds", type=int, default=40)
a = p.parse_args()
WINDOWS, AFTER = os.name == "nt", a.phase == "after"
exe = ".exe" if WINDOWS else ""
kit = pathlib.Path(__file__).resolve().parent
repo, core_root, tests = (pathlib.Path(x).resolve() for x in (a.repo, a.core_root, a.tests))
arch = tests.name.split(".")[1]
target_os = "windows" if WINDOWS else "osx" if sys.platform == "darwin" else "linux"
out = pathlib.Path(a.out).resolve() / a.phase
logs, work = out / "logs", pathlib.Path(tempfile.mkdtemp())
logs.mkdir(parents=True, exist_ok=True)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0", DOTNET_GCHeapHardLimit="0x80000000", DOTNET_TieredCompilation="0")
if arch == "x86":
    base["DOTNET_GCHeapHardLimit"] = "0x40000000"
dotnet = repo / ".dotnet" / f"dotnet{exe}"
summary, failed = [], []


def execute(name, *command, cwd=work, env=base, timeout=1800):
    log = logs / f"{name}.log"
    with open(log, "wb") as f:
        try:
            code = subprocess.run([str(c) for c in command], cwd=cwd, env=env, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, timeout=timeout).returncode
        except subprocess.TimeoutExpired:
            code = "timeout"
    return code, log.read_text(errors="replace")


def report(name, good, detail):
    line = f"{'info' if good is None else 'pass' if good else 'FAIL'} {name}: {detail}"
    print(line, flush=True)
    summary.append(f"- {line}")
    if good is False:
        failed.append(name)


# 1.
script = next(f for f in tests.rglob("fieldlayout" + (".cmd" if WINDOWS else ".sh")) if "Core_Root" not in f.parts)
reproduced = False
for mode in ((), ("RunCrossGen2",), ("RunCrossGen2", "CompositeBuildMode")) if AFTER else ((),):
    title = " ".join(["fieldlayout", *mode])
    folder = pathlib.Path(tempfile.mkdtemp()) / "fieldlayout"
    shutil.copytree(script.parent, folder)
    code, text = execute(title.replace(" ", "-"), *(["cmd", "/c"] if WINDOWS else ["bash"]), folder / script.name, cwd=folder, env={**base, **{m: "1" for m in mode}})
    lines = [x.strip() for x in text.splitlines() if re.search(r"Assert|Expected:|Actual:|Fatal|Unhandled|Verify_|^ +at ILCompiler", x)][:6]
    reproduced = reproduced or code != 0
    report(title, code == 0 if AFTER else None, f"exit code {code} " + (" | ".join(lines) if code else ""))

# 2.
csc = sorted(glob.glob(str(repo / ".dotnet/sdk/*/Roslyn/bincore/csc.dll")))[-1]
crossgen = next(f for f in (core_root / "crossgen2" / n for n in (f"crossgen2{exe}", "crossgen2.dll")) if f.exists())
start = [dotnet, crossgen] if crossgen.suffix == ".dll" else [crossgen]
references = [f"-r:{f}" for f in sorted(core_root.glob("System*.dll")) if "Native" not in f.name]
options = ["-r", core_root / "*.dll", "--targetos", target_os, "--targetarch", arch, "-O", "--parallelism", "1"]
KINDS = {"alone": [], "inputbubble": ["--inputbubble"], "composite": ["--composite"]}


def read(code, text):
    m = re.search(r"(\d+) different, (\d+) of (\d+) methods compiled at run time, (\d+) types not loadable", text)
    return (code, *map(int, m.groups())) if m else (code, None, None, None, None)


def random_program(seed):
    source, dll = work / f"g{seed}.cs", work / "il" / f"g{seed}.dll"
    dll.parent.mkdir(exist_ok=True)
    source.write_text(subprocess.run([sys.executable, str(kit / "gen4.py"), str(seed), "60"], capture_output=True, text=True, check=True).stdout)
    code, text = execute(f"g{seed}-csc", dotnet, "exec", csc, "-nologo", "-noconfig", "-nostdlib", "-unsafe", "-o+", "-langversion:preview", "-target:exe", f"-out:{dll}", *references, source)
    if code:
        return seed, {"csc": (code, text[:600])}
    result = {"il": read(*execute(f"g{seed}-il", core_root / f"corerun{exe}", dll, timeout=300))}
    for kind, extra in KINDS.items():
        folder = work / f"{seed}-{kind}"
        folder.mkdir()
        code, text = execute(f"g{seed}-{kind}-crossgen2", *start, dll, *extra, "-o", folder / ("composite-r2r.dll" if kind == "composite" else dll.name), *options)
        if code:
            result[kind] = (f"crossgen2 {code}", None, None, None, None)
            continue
        result[kind] = read(*execute(f"g{seed}-{kind}", core_root / f"corerun{exe}", folder / dll.name, timeout=300))
        shutil.rmtree(folder, ignore_errors=True)
    return seed, result


with ThreadPoolExecutor(os.cpu_count() or 4) as pool:
    results = dict(pool.map(random_program, range(1, a.seeds + 1)))
total = collections.defaultdict(collections.Counter)
bad = collections.defaultdict(list)
(out / "random.txt").write_text("seed kind exit different compiled_at_run_time methods not_loadable\n" + "".join(f"{s} {k} {' '.join(map(str, v))}\n" for s, r in results.items() for k, v in r.items()))
for seed, r in results.items():
    if "csc" in r:
        bad["csc"].append(f"{seed}: {r['csc']}")
        continue
    il = r["il"]
    if il[0] != 102 or il[1] != 0:
        bad["not precompiled"].append(f"{seed}: {il}")
    for kind in KINDS:
        v = r[kind]
        if v[1] is None:
            bad[kind].append(f"{seed}: {v[0]}")
            continue
        total[kind].update(different=v[1], jitted=v[2], methods=v[3], programs_different=v[1] > 0)
        if v[1] or v[0] not in (100, 102) or v[3:] != il[3:]:
            bad[kind].append(f"{seed}: exit {v[0]}, {v[1]} different, not loadable {v[4]} (not precompiled: {il[4]})")
for kind in ("csc", "not precompiled"):
    if bad[kind]:
        report(f"random programs, {kind}", False, "; ".join(bad[kind])[:900])
for kind in KINDS:
    t = total[kind]
    detail = f"{t['different']} offsets or sizes different in {t['programs_different']} of {a.seeds} programs, {t['methods'] - t['jitted']} of {t['methods']} methods precompiled"
    if AFTER:
        report(f"random programs {kind}", not bad[kind], detail + ("; " + "; ".join(bad[kind])[:900] if bad[kind] else ""))
    else:
        report(f"random programs {kind}", None, detail + (f"; not as without precompiling: {len(bad[kind])}" if bad[kind] else ""))

# 3.
if AFTER:
    project = repo / "src/coreclr/tools/aot/ILCompiler.TypeSystem.Tests/ILCompiler.TypeSystem.Tests.csproj"
    shutil.rmtree(repo / "artifacts/TestResults", ignore_errors=True)
    code, text = execute("unit-tests", dotnet, "build", "-t:Build;Test", project, "-c", "Checked", f"-p:TargetArchitecture={arch}", "-p:LibrariesConfiguration=Release", cwd=repo)
    count = wrong = 0
    for f in (repo / "artifacts/TestResults").rglob("*.xml"):
        for assembly in ET.parse(f).getroot().iter("assembly"):
            count += int(assembly.get("total"))
            wrong += int(assembly.get("failed")) + int(assembly.get("errors", 0))
    report("unit tests", code == 0 and count > 0 and wrong == 0, f"exit code {code}, {wrong} of {count} fail")

# The logs of programs that are as expected are many and say nothing new
for f in logs.glob("g*.log"):
    if f.stat().st_size == 0:
        f.unlink()
(out / "summary.md").write_text("\n".join(summary) + "\n", encoding="utf-8")
if AFTER:
    result = "RESULT: NOT as expected, " + ", ".join(failed) if failed else "RESULT: all checks pass"
else:
    result = "RESULT: NOT as expected, " + ", ".join(failed) if failed else "RESULT: the bug is reproduced" if reproduced else "RESULT: NOT as expected, fieldlayout passes"
print(result)
sys.exit(not result.endswith(("pass", "reproduced")))
