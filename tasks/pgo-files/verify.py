"""Checks reading of PGO text files and embedding of PGO data by crossgen2. Needs Python and the output of the runtime build.

python verify.py --repo <runtime repo> --phase before|after --out <directory>
"""
import argparse, os, pathlib, re, subprocess, sys

p = argparse.ArgumentParser()
p.add_argument("--repo", required=True)
p.add_argument("--phase", required=True, choices=["before", "after"])
p.add_argument("--out", required=True)
p.add_argument("--core-root")
p.add_argument("--tests", help="directory that contains the built tests")
p.add_argument("--arch", default="x64")
p.add_argument("--configuration", default="Checked", help="configuration of the runtime build")
p.add_argument("--unit-tests", help="ILCompiler.ReadyToRun.Tests.dll that is built already")
a = p.parse_args()

WINDOWS = os.name == "nt"
RUNTIME_TEST, UNIT_TEST = "ReadTextProfile", "EmbeddedPgoDataTests"
repo = pathlib.Path(a.repo).resolve()
layout = repo / f"artifacts/tests/coreclr/windows.{a.arch}.Checked"
core_root = pathlib.Path(a.core_root or layout / "Tests/Core_Root").resolve()
tests = pathlib.Path(a.tests or layout).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
if out.exists():
    sys.exit(f"{out} exists already. Move it away first, do not overwrite results.")
out.mkdir(parents=True)
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
rows = []


def run(name, command, env, timeout):
    log = out / f"{name}.log"
    with open(log, "wb") as f:
        try:
            code = subprocess.run([str(c) for c in command], env={**base, **env}, cwd=repo, stdout=f, stderr=subprocess.STDOUT, timeout=timeout).returncode
        except subprocess.TimeoutExpired:
            code = "timeout"
    return code, log.read_text(errors="replace")


def add(name, expected, outcome, note=""):
    ok = outcome == expected
    print(f"{'ok  ' if ok else 'BAD '} {name:40} {outcome} {note}", flush=True)
    rows.append((name, ok, expected, outcome, note))


# The runtime test. It starts the runtime twice, and compares the PGO text file before and after the second run.
found = [f for f in tests.rglob(RUNTIME_TEST + ".dll") if "Core_Root" not in f.parts and "obj" not in f.parts]
if not found:
    sys.exit(f"Missing: {RUNTIME_TEST}.dll")
modes = {"default": {}, "no-tiering": {"DOTNET_TieredCompilation": "0"}, "no-pgo": {"DOTNET_TieredPGO": "0"},
         "no-r2r": {"DOTNET_ReadyToRun": "0"}, "jitstress2": {"DOTNET_JitStress": "2"}}
for mode, env in modes.items():
    code, text = run(f"{RUNTIME_TEST}-{mode}", [corerun, found[0]], {"CORE_ROOT": str(core_root), "DOTNET_JITMinOpts": "0", "DOTNET_DbgEnableMiniDump": "0", **env}, 300)
    # Without the fix, the second run makes the file empty
    outcome = "passed" if code == 100 else "file changed" if "Assert.Equal" in text else f"failed ({code})"
    add(f"{RUNTIME_TEST}-{mode}", "file changed" if a.phase == "before" else "passed", outcome)

# The unit tests of crossgen2
unit_tests = "src/coreclr/tools/aot/ILCompiler.ReadyToRun.Tests"
dotnet = [str(repo / "dotnet.cmd")] if WINDOWS else [str(repo / "dotnet.sh")]
built = pathlib.Path(a.unit_tests) if a.unit_tests else None
if built is None:
    if a.phase == "before":
        # Only the compiler goes back, the new tests stay
        subprocess.run(["git", "checkout", "HEAD", "--", unit_tests], cwd=repo, check=True)
    target = ["-p:TargetOS=" + ("windows" if WINDOWS else "osx"), f"-p:TargetArchitecture={a.arch}"]
    code, text = run("build-unit-tests", [*dotnet, "build", f"{unit_tests}/ILCompiler.ReadyToRun.Tests.csproj", "-c", "Release", f"-p:RuntimeConfiguration={a.configuration}", "-p:LibrariesConfiguration=Release", *target], {}, 3600)
    if code:
        print("\n".join(text.splitlines()[-40:]))
        sys.exit(f"RESULT: NOT as expected: the unit tests can't be built, exit code {code}")
    built = max((repo / "artifacts/bin/ILCompiler.ReadyToRun.Tests").rglob("ILCompiler.ReadyToRun.Tests.dll"), key=lambda f: f.stat().st_mtime)
code, text = run("unit-tests", [*dotnet, "vstest", built, "--logger:console;verbosity=normal"], {}, 3600)
summary = re.search(r"Total tests: (\d+)", text)
results = {n: r for r, n in re.findall(r"^\s*(Passed|Failed|Skipped) (ILCompiler\.\S.*?)(?: \[[^\]]*\])?\s*$", text, re.M)}
(out / "unit-tests.txt").write_text("\n".join(sorted(f"{r} {n}" for n, r in results.items())))
new = {n: r for n, r in results.items() if UNIT_TEST in n}
for name, result in sorted(new.items()):
    # The messages of this test only. A crossgen2 with assertions stops at "handle.HasValue", one without them throws
    block = re.search(r"^\s*Failed " + re.escape(name) + r".*?(?=^\s*(?:Passed|Failed|Skipped) ILCompiler\.|\Z)", text, re.M | re.S)
    crash = block and re.search(r"handle\.HasValue|Nullable object must have a value|Cannot read the Value property of a Nullable object", block.group(0))
    add(name.split(".")[-1], "crossgen2 fails" if a.phase == "before" else "passed", "passed" if result == "Passed" else "crossgen2 fails" if crash else result.lower())
if len(new) != 2:
    add(UNIT_TEST, "2 tests", f"{len(new)} tests")
others = {n for n, r in results.items() if r == "Failed"} - set(new)
earlier = out.parent / "before/unit-tests.txt"
if a.phase == "after" and earlier.exists():
    old = {l.split(" ", 1)[1] for l in earlier.read_text().splitlines() if l.startswith("Failed ")}
    others -= old
    add("other unit tests", "no new failures", "no new failures" if not others else "new failures", ", ".join(sorted(others))[:300])
print(f"{len(results)} unit tests, {summary.group(0) if summary else 'no summary'}, {sum(r == 'Passed' for r in results.values())} passed, failed: {sorted(n for n, r in results.items() if r == 'Failed')}")

bad = [r for r in rows if not r[1]]
if bad:
    result = "RESULT: NOT as expected: " + "; ".join(f"{r[0]}: {r[3]}" for r in bad)
elif a.phase == "before":
    result = f"RESULT: both problems are reproduced, all {len(rows)} checks as expected"
else:
    result = f"RESULT: all {len(rows)} checks pass"
table = [f"## {a.phase}", "", "| check | as expected | expected | outcome | note |", "|---|---|---|---|---|"]
table += [f"| {' | '.join(str(x) for x in r)} |" for r in rows]
(out / "summary.md").write_text("\n".join([*table, "", result, ""]))
print(result)
