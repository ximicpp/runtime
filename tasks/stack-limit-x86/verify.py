"""stackoverflowtester with the JIT, without the ActiveIssue 84911: the whole test with its own script, then each of its six tests alone. before: main, after: the change"""
import argparse, collections, hashlib, os, pathlib, platform, re, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--stress", action="store_true", help="the stress settings in which the old failures were")
p.add_argument("--guard", action="store_true", help="with a larger reserve for the handling of an overflow, DOTNET_ThreadGuardPages is hexadecimal")
a = p.parse_args()
repo, root, tests = pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
header = (root / "coreclr.dll").read_bytes()
machine = int.from_bytes(header[int.from_bytes(header[60:64], "little") + 4:][:2], "little")
lines, bad = [f"- {platform.platform()}, {'main' if a.phase == 'before' else 'the change'}, {tests.name}, coreclr.dll is {({0x14c: 'x86', 0x8664: 'x64', 0xaa64: 'Arm64'}).get(machine, hex(machine))}, sha256 {hashlib.sha256(header).hexdigest()}"], []
script = next(f for f in tests.rglob("stackoverflowtester.cmd") if root not in f.parents and "obj" not in f.relative_to(tests).parts)
csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
(out / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in root.glob("System*.dll") if ".Native" not in f.name))
subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-warn:0", f"-out:{out / 'one.dll'}", f"@{out / 'refs.rsp'}", str(pathlib.Path(__file__).resolve().parent / "one.cs")], check=True)
TESTS = ["TestStackOverflowSmallFrameMainThread", "TestStackOverflowLargeFrameMainThread", "TestStackOverflowSmallFrameSecondaryThread", "TestStackOverflowLargeFrameSecondaryThread", "TestStackOverflowDelegateMainThread", "TestStackOverflow3"]
SETTINGS = {"default settings": {}, "TieredCompilation=0": {"DOTNET_TieredCompilation": "0"}}
RUNS = 20
if a.guard:
    SETTINGS = {"default settings": {}, "ThreadGuardPages=4": {"DOTNET_ThreadGuardPages": "4"}, "ThreadGuardPages=8": {"DOTNET_ThreadGuardPages": "8"}, "ThreadGuardPages=10": {"DOTNET_ThreadGuardPages": "10"}}
if a.stress:  # src/tests/Common/testenvironment.proj, where TieredCompilation=0 is the default
    RUNS, names = 5, ("normal", "jitstress1_tiered", "jitstress2_tiered", "fullpgo_random_gdv", "fullpgo_random_gdv_edge", "fullpgo_methodprofiling_always_optimized", "syntheticpgo", "jitstress_isas_nohwintrinsic")
    proj, SETTINGS = (repo / "src/tests/Common/testenvironment.proj").read_text(encoding="utf-8"), {}
    for name in names:
        found = re.search(rf'<TestEnvironment Include="{name}"([^>]*?)/?>', proj)[1]
        SETTINGS[name] = {f"DOTNET_{k}": v for k, v in {"TieredCompilation": "0", **dict(re.findall(r'(\w+)="([^"]*)"', found))}.items() if v}
        lines.append(f"- setting {name}: {SETTINGS[name]}")
shown = set()


def run(command, env):
    began = time.time()
    try:
        q = subprocess.run(command, cwd=script.parent, env={**clean, **env}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=900)
        return q.returncode, q.stdout, time.time() - began
    except subprocess.TimeoutExpired as e:
        return "timeout", (e.stdout or b"").decode(errors="replace"), time.time() - began


def show(what, code, text):
    """The first failure of each kind with its full output"""
    if what not in shown:
        shown.add(what)
        (out / f"failure-{len(shown)}.txt").write_text(text, encoding="utf-8")
        all_ = text.splitlines()
        print(f"=== FIRST FAILURE, {what}, exit code {code}, {len(all_)} lines", *(all_ if len(all_) < 400 else [*all_[:200], "...", *all_[-200:]]), "=== END", sep="\n", flush=True)


for title, env in SETTINGS.items():
    codes, started = collections.Counter(), collections.Counter()
    for k in range(5):
        code, text, took = run(["cmd", "/d", "/c", str(script)], env)
        codes[code] += 1
        started.update(re.findall(r"^Running (.*?) *\r?$", text, re.M))
        if k == 0:
            print(f"=== WHOLE TEST, {title}, exit code {code}, {took:.0f} s", *[l for l in text.splitlines() if not l.startswith('"')][:60], "=== END", sep="\n", flush=True)
        if code not in (0, 100):
            show(f"whole test, {title}", code, text)
    lines.append(f"- whole test with its script, {title}, 5 times: exit codes {dict(codes)}, started: {dict(started)}")
    print(lines[-1], flush=True)
    if set(codes) - {0, 100}:
        bad.append(f"whole {title}")
    for test in TESTS:
        codes, longest = collections.Counter(), 0
        for k in range(RUNS):
            code, text, took = run([str(root / "corerun.exe"), str(out / "one.dll"), str(script.parent / "stackoverflowtester.dll"), "TestStackOverflow.Program", test], env)
            good = code == 100 and "ONE: passed" in text and "Running " in text
            codes["passed" if good else "did nothing" if code == 100 else f"FAILED {code}"] += 1
            longest = max(longest, took)
            if not good:
                show(f"{test}, {title}", code, text)
        lines.append(f"- {test}, {title}, {RUNS} times: {dict(codes)}, longest {longest:.1f} s")
        print(lines[-1], flush=True)
        if set(codes) != {"passed"}:
            bad.append(f"{test} {title}")
result = f"RESULT: {'all pass' if not bad else f'FAILURES: {bad}'}"
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print("\n".join([*lines, result]))
