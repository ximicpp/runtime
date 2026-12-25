"""Checks embedding of PGO data by crossgen2 with cross module compilation. Needs Python and the output of the runtime build.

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
UNIT_TEST = "EmbeddedPgoDataTests"
repo = pathlib.Path(a.repo).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
if out.exists():
    sys.exit(f"{out} exists already. Move it away first, do not overwrite results.")
out.mkdir(parents=True)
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
    crash = block and re.search(r"handle\.HasValue|Nullable object must have a value|Cannot read the Value property of a Nullable object|NotImplementedException: \[Other\]Item", block.group(0))
    # Data of methods whose type arguments have tokens was already embedded correctly
    fails = a.phase == "before" and "isReferenced: True" not in name
    add(name.split(".")[-1], "crossgen2 fails" if fails else "passed", "passed" if result == "Passed" else "crossgen2 fails" if crash else result.lower())
if len(new) != 5:
    add(UNIT_TEST, "5 tests", f"{len(new)} tests")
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
    result = f"RESULT: the problem is reproduced, all {len(rows)} checks as expected"
else:
    result = f"RESULT: all {len(rows)} checks pass"
table = [f"## {a.phase}", "", "| check | as expected | expected | outcome | note |", "|---|---|---|---|---|"]
table += [f"| {' | '.join(str(x) for x in r)} |" for r in rows]
(out / "summary.md").write_text("\n".join([*table, "", result, ""]))
print(result)
