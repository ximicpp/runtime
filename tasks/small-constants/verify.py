"""A constant that doesn't fit the small local it is stored to (dotnet/runtime#140115), without and with the change: the new test with its own script,
call.cs (each of its methods alone), shapes.cs (every place x constant x kind of read) and rnd2.cs (random methods).
Then the official tests of the JIT with the change. What fails there runs again with the JIT from before"""
import argparse, hashlib, os, pathlib, platform, re, shutil, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--no-suite", action="store_true")
p.add_argument("--seeds", type=int, default=20)
a = p.parse_args()
WINDOWS, MAC, AFTER = os.name == "nt", sys.platform == "darwin", a.phase == "after"
here = pathlib.Path(__file__).resolve().parent
repo, root, tests = (pathlib.Path(x).resolve() for x in (a.repo, a.core_root, a.tests))
top = pathlib.Path(a.out).resolve()
out = top / a.phase
out.mkdir(parents=True, exist_ok=True)
JIT = "clrjit.dll" if WINDOWS else "libclrjit.dylib" if MAC else "libclrjit.so"
EXE, ENDING = (".exe", ".cmd") if WINDOWS else ("", ".sh")
X86 = ".x86." in str(tests)
TEST = "Runtime_140115"
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
ONE = {"DOTNET_TieredCompilation": "0"}
OSR = {"DOTNET_TieredCompilation": "1", "DOTNET_TC_QuickJitForLoops": "1", "DOTNET_TC_OnStackReplacement": "1", "DOTNET_OSR_HitLimit": "1", "DOTNET_TC_OnStackReplacement_InitialCounter": "10", "DOTNET_TieredPGO": "0"}
lines, bad = [f"- {platform.platform()}, {platform.processor() or platform.machine()}, {os.cpu_count()} CPUs, {tests.name}"], []


def say(line):
    print(line, flush=True)
    lines.append(f"- {line}")


def run(command, settings={}, cwd=out, limit=3000):
    began = time.time()
    try:
        q = subprocess.run([str(c) for c in command], cwd=cwd, env={**base, **settings}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=limit)
        code, text = q.returncode, q.stdout
    except subprocess.TimeoutExpired as e:
        code, text = "timeout", (e.stdout or b"").decode(errors="replace")
    return code, text, time.time() - began


print("JIT", hashlib.sha256((root / JIT).read_bytes()).hexdigest()[:16], "morph.cpp is blob",
      subprocess.run(["git", "hash-object", "src/coreclr/jit/morph.cpp"], cwd=repo, capture_output=True, text=True).stdout.strip(), flush=True)
if not AFTER:
    shutil.copy2(root / JIT, top / f"before-{JIT}")
elif (root / JIT).read_bytes() == (top / f"before-{JIT}").read_bytes():
    bad.append("both builds have the same JIT")

# The programs, compiled on this machine
dotnet = repo / ".dotnet" / f"dotnet{EXE}"
compiler = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
references = [f"-r:{f}" for f in sorted(root.glob("System*.dll")) if ".Native" not in f.name]
for name in ("call", "shapes", "rnd2"):
    code, text, _ = run([dotnet, compiler, "-nologo", "-unsafe", "-optimize+", "-nostdlib", "-noconfig", "-nowarn:CS1701,CS1702", *references, f"-out:{out / (name + '.dll')}", here / "src" / f"{name}.cs"], {"DOTNET_ROOT": str(repo / ".dotnet")})
    if code:
        sys.exit(f"{name}.cs: {code} {text[-3000:]}")
corerun = root / f"corerun{EXE}"

# The new test with the script of the test build. The merged group has a copy of the DLL, but no script for it
script = next(s for s in sorted(tests.rglob(TEST + ENDING)) if root not in s.parents and "obj" not in s.relative_to(tests).parts)
kept = script.parent / "IL-CG2"
if kept.exists():  # a precompiled run leaves machine code in the place of the IL
    for f in kept.iterdir():
        shutil.copy2(f, script.parent / f.name)
    shutil.rmtree(kept)
states = {}
for name, settings in {"default": {}, "TieredCompilation=0": ONE, "JITMinOpts=1": {"DOTNET_JITMinOpts": "1"}, "precompiled": {"RunCrossGen2": "1"}}.items():
    code, text, _ = run([*(("cmd", "/d", "/c") if WINDOWS else ("bash",)), script], settings, script.parent)
    numbers = re.findall(r"(?:Actual|END EXECUTION)\D*(\d+)", text)
    states[name] = code
    print(f"=== {TEST}, {name}: {code}", text[-1500:], sep="\n", flush=True)
say(f"{TEST}{ENDING}, exit codes of the script (0 = passed): {states}")
code, text, _ = run([corerun, script.with_suffix(".dll")])
say(f"{TEST}.dll alone: exit code {code} (100 = passed)")
if kept.exists():
    shutil.copy2(kept / f"{TEST}.dll", out / f"{TEST}.dll")
else:
    bad.append("no precompiled run")
    shutil.copy2(script.with_suffix(".dll"), out / f"{TEST}.dll")
code_il, text, _ = run([corerun, out / f"{TEST}.dll"])
say(f"{TEST}.dll alone, only IL: exit code {code_il}")

calls, text, _ = run([corerun, out / "call.dll", out / f"{TEST}.dll"], ONE)
say("call.dll: " + " | ".join(text.split("\n")[:3]))
values = re.findall(r"cond false (-?\d+), cond true (-?\d+)", text)

wrong = {}
for name, settings, *more in (("shapes", ONE), ("shapes, tiered", {}), *(() if X86 else (("shapes, on-stack replacement", OSR, "osr"),))):
    code, text, took = run([corerun, out / "shapes.dll", *more], settings)
    (out / f"{name}.txt").write_text(text, encoding="utf-8")
    last = [l for l in text.splitlines() if l.strip()][-1:] or ["no output"]
    wrong[name] = code
    say(f"{name}: exit code {code}, {last[0][:300]}, {took:.0f} s")
methods = broken = 0
for seed in range(1, a.seeds + 1):
    code, text, took = run([corerun, out / "rnd2.dll", seed, 1000], ONE)
    found = re.search(r"(\d+) methods, \d+ calls, (\d+) methods wrong", text)
    if not found or (code == 100) != (found[2] == "0"):
        bad.append(f"rnd2 {seed}: {code} {text[-500:]}")
        continue
    methods, broken = methods + int(found[1]), broken + int(found[2])
say(f"rnd2: {broken} of {methods} random methods are wrong")

if AFTER:
    if set(states.values()) != {0} or code_il != 100:
        bad.append("the new test")
    if values != [("0", "1"), ("0", "1")]:
        bad.append("call")
    if set(wrong.values()) != {100}:
        bad.append("shapes")
    if broken or methods != a.seeds * 1000:
        bad.append("rnd2")
else:
    if 0 in (states["default"], states["TieredCompilation=0"]) or code_il != 101:
        bad.append("the new test passes without the change")
    if not broken or 100 in (wrong["shapes"],):
        bad.append("the programs pass without the change")
if not a.no_suite:
    q = subprocess.Popen([sys.executable, "-u", str(here.parent / "small-local-store/verify.py"), "--repo", a.repo, "--phase", a.phase, "--out", str(top / "suite"), "--core-root", a.core_root, "--tests", a.tests, "--part", "suite", "--suite-modes", "default,TieredCompilation=0"],
                         stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    result = ""
    for line in q.stdout:
        print(line, end="", flush=True)
        result = line.strip() if line.startswith("RESULT") else result
    say("official tests: " + (result or "no result"))
    if q.wait() or not result:
        bad.append("official tests")
result = f"RESULT: {('all right' if AFTER else 'the test fails') if not bad else f'NOT as expected: {bad}'}"
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print("\n".join([*lines, result]))
sys.exit(bool(bad))
