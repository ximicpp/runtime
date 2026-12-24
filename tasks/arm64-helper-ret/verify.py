"""Checks the helpers that ReadyToRun code calls for static fields on Arm64. Needs Python and the output of the runtime build.

python verify.py --repo <runtime repo> --phase before|after --out <directory>

The results have to be right with and without the change. The times per call are only printed, they don't decide the result.
"""
import argparse, glob, hashlib, json, os, pathlib, platform, re, signal, statistics, struct, subprocess, sys, time

p = argparse.ArgumentParser()
p.add_argument("--repo", required=True)
p.add_argument("--phase", required=True, choices=["before", "after"])
p.add_argument("--out", required=True)
p.add_argument("--core-root")
p.add_argument("--tests", help="directory that contains the built tests")
p.add_argument("--sdk", help="directory of the .NET SDK")
p.add_argument("--crossgen")
p.add_argument("--timeout", type=int, default=900)
a = p.parse_args()

WINDOWS = os.name == "nt"
LINUX = sys.platform == "linux"
SYSTEM = "windows" if WINDOWS else "linux" if LINUX else "osx"
kit = pathlib.Path(__file__).resolve().parent
repo = pathlib.Path(a.repo).resolve()
layout = repo / f"artifacts/tests/coreclr/{SYSTEM}.arm64.Checked"
core_root = pathlib.Path(a.core_root or layout / "Tests/Core_Root").resolve()
tests = pathlib.Path(a.tests or layout).resolve()
sdk = pathlib.Path(a.sdk or repo / ".dotnet").resolve()
out = pathlib.Path(a.out).resolve() / a.phase
if out.exists():
    sys.exit(f"{out} exists already. Move it away first, do not overwrite results.")
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
runtime = core_root / ("coreclr.dll" if WINDOWS else "libcoreclr.so" if LINUX else "libcoreclr.dylib")
dotnet = sdk / ("dotnet.exe" if WINDOWS else "dotnet")
crossgen = [pathlib.Path(a.crossgen)] if a.crossgen else [core_root / "crossgen2" / n for n in ("crossgen2.exe" if WINDOWS else "crossgen2", "crossgen2.dll")]
crossgen = next((f for f in crossgen if f.exists()), crossgen[0])
missing = [str(f) for f in (corerun, runtime, dotnet, crossgen) if not f.exists()]
if missing:
    sys.exit(f"Missing: {missing}")
image = runtime.read_bytes()
if WINDOWS:
    machine = struct.unpack_from("<H", image, struct.unpack_from("<I", image, 60)[0] + 4)[0]
    if machine != 0xAA64:
        sys.exit(f"This check is for Arm64 only, {runtime.name} is for machine {machine:x}")
elif platform.machine() not in ("arm64", "aarch64"):
    sys.exit(f"This check is for Arm64 only, this machine is {platform.machine()}")

out.mkdir(parents=True)
work = out / "work"
work.mkdir()
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0")
tools = {k: v for k, v in base.items() if k not in ("CORE_ROOT", "DOTNET_DbgEnableMiniDump")}
tools.update(DOTNET_ROOT=str(sdk), DOTNET_NOLOGO="1", DOTNET_CLI_TELEMETRY_OPTOUT="1")


def execute(command, env, log, cwd=work):
    """Returns the exit code or "timeout", and the output"""
    with open(log, "wb") as f:
        process = subprocess.Popen([str(c) for c in command], env=env, cwd=cwd, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
        try:
            code = process.wait(a.timeout)
        except subprocess.TimeoutExpired:
            if WINDOWS:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
            else:
                os.killpg(process.pid, signal.SIGKILL)
            process.kill()
            process.wait()
            code = "timeout"
    return code, log.read_text(errors="replace")


def tool(name, *command):
    code, text = execute(command, tools, out / f"{name}.log")
    if code:
        print(text[-3000:])
        sys.exit(f"{name} failed: {code}")


# Compile the two programs, and then compile them to ReadyToRun code
csc = sorted(glob.glob(str(sdk / "sdk/*/Roslyn/bincore/csc.dll")))[-1]
names = "System.Private.CoreLib System.Runtime System.Console System.Collections System.Threading System.Memory System.Runtime.Extensions System.Runtime.InteropServices".split()
references = [f"-r:{core_root / n}.dll" for n in names if (core_root / f"{n}.dll").exists()]
system = ["--targetos", SYSTEM]
start = [dotnet, crossgen] if crossgen.suffix == ".dll" else [crossgen]
(work / "il").mkdir()
for name in ("Kinds", "Calls"):
    il = work / "il" / f"{name}.dll"
    tool(f"compile-{name}", dotnet, "exec", csc, "-nologo", "-noconfig", "-nostdlib", "-o+", "-langversion:preview", "-nowarn:CS0649,CS1701,CS1702", "-target:exe", f"-out:{il}", *references, kit / f"{name}.cs")
    tool(f"crossgen2-{name}", *start, il, "-o", work / f"{name}.dll", "-r", core_root / "*.dll", *system, "--targetarch", "arm64", "-O")

rows = []
earlier = out.parent / "before" / "rows.json"
earlier = {r["name"]: r["ok"] for r in json.loads(earlier.read_text())} if a.phase == "after" and earlier.exists() else {}


def add(name, ok, code, seconds, note=""):
    note = note.replace("|", "/").replace("\n", " ")[:200]
    rows.append(dict(name=name, ok=ok, code=code, seconds=round(seconds, 1), note=note))
    print(f"{'ok  ' if ok else 'FAIL'} {name:34} {code} {note}", flush=True)


def asserts(text):
    return [l.strip() for l in text.splitlines() if "Assert failure" in l or "ASSERT FAILED" in l or "CONTRACT VIOLATION" in l.upper()]


# Static fields of different kinds, read from ReadyToRun code. The program returns 100 if every value is right.
modes = dict(default={}, tc0=dict(DOTNET_TieredCompilation="0"), wx0=dict(DOTNET_EnableWriteXorExecute="0"), r2r0=dict(DOTNET_ReadyToRun="0"),
             gcstress4=dict(DOTNET_GCStress="4"), gcstress8=dict(DOTNET_GCStress="8"))
for name, env in modes.items():
    begin = time.time()
    code, text = execute([corerun, work / "Kinds.dll", *(["10"] if "gcstress" in name else [])], {**base, **env}, out / f"kinds-{name}.log")
    bad = asserts(text)
    add(f"kinds-{name}", code == 100 and not bad, code, time.time() - begin, (bad or [text.strip()[-150:]])[0])

# The repo tests of ReadyToRun code
found = sorted(f for f in (tests / "readytorun").rglob("*.cmd" if WINDOWS else "*.sh") if "Core_Root" not in f.parts and "obj" not in f.parts)
for script in found:
    begin = time.time()
    name = "test-" + script.stem
    code, text = execute(["cmd", "/c", script] if WINDOWS else ["bash", script], base, out / f"{name}.log", script.parent)
    bad = asserts(text)
    ok = code == 0 and "END EXECUTION - PASSED" in text and not bad
    add(name, ok, code, time.time() - begin, "" if ok else (bad or re.findall(r".*(?:Error|error|exit ?code|FAILED).*", text) or [""])[0].strip())
if (WINDOWS or LINUX) and not found:
    add("tests-found", False, "", 0, f"no scripts in {tests / 'readytorun'}")

# Time per call. ReadyToRun code is not replaced when tiered compilation is off.
cases = "Nothing StaticInt StaticObj StaticStruct DictInt DictString IntFormat IntParse Culture Utf8 ToUpper".split()
times = {c: [] for c in cases}
for i in range(5):
    for c in cases:
        code, text = execute([corerun, work / "Calls.dll", c, "quick"], {**base, "DOTNET_TieredCompilation": "0"}, out / f"calls-{c}-{i}.log")
        found = re.search(rf"^{c}\s+([\d.]+)", text, re.M)
        if code == 0 and found:
            times[c].append(float(found[1]))
bad = [c for c in cases if len(times[c]) != 5]
add("calls", not bad, "", 0, f"failed: {bad}" if bad else "")

wrong = [r["name"] for r in rows if not r["ok"]]
changed = [r["name"] for r in rows if r["name"] in earlier and r["ok"] != earlier[r["name"]]]
result = f"RESULT: all {len(rows)} checks pass" if not wrong else f"RESULT: {len(wrong)} of {len(rows)} checks fail: {', '.join(wrong)}"
if earlier:
    print("Different from the build without the change:", ", ".join(changed) or "none")
digest = f"{runtime.name} sha256 {hashlib.sha256(image).hexdigest()[:16]}"
table = [f"## {a.phase}", "", digest, "", "| check | ok | exit code | seconds | note |", "|---|---|---|---|---|"]
table += [f"| {r['name']} | {r['ok']} | {r['code']} | {r['seconds']} | {r['note']} |" for r in rows]
table += ["", "| case | median ns per call | runs |", "|---|---|---|"]
table += [f"| {c} | {statistics.median(t):.2f} | {', '.join(f'{x:.2f}' for x in sorted(t))} |" for c, t in times.items() if t]
print("\n".join(table[-len(cases) - 2:]))
(out / "summary.md").write_text("\n".join([*table, "", *([f"Different from the build without the change: {', '.join(changed) or 'none'}", ""] if earlier else []), result, ""]))
(out / "rows.json").write_text(json.dumps(rows, indent=1))
(out / "times.json").write_text(json.dumps(times, indent=1))
print(digest, result, sep="\n")
