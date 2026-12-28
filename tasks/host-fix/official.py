"""official.py REPO RESULTS: the tests of src/installer/tests with the host of this source (after) and with three files of the commit
before it (before), compared name by name"""
import collections, json, os, pathlib, re, shutil, subprocess, sys, time
import xml.etree.ElementTree as ET

repo, results = pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve()
out = results / "after"
out.mkdir(parents=True, exist_ok=True)
WINDOWS = os.name == "nt"
BEFORE = "6b98a2d054f2305d9ad46e13a4e4e9d3fa0b47ed"
FILES = ["src/coreclr/dlls/mscoree/exports.cpp", "src/native/corehost/apphost/apphost.c", "src/native/corehost/hostpolicy/hostpolicy_init.cpp"]
WANTED = ("AppHost.Bundle.Tests", "HostActivation.Tests", "Microsoft.NET.HostModel.Tests")
os.environ["MSBUILDDISABLENODEREUSE"] = "1"
lines = []

def previous():
    """The state before the change: the parent of a commit that this task has made from its patches, else the commit above"""
    git = lambda *c: subprocess.run(["git", *c], cwd=repo, capture_output=True, text=True).stdout.strip()
    if parent := git("rev-parse", "-q", "--verify", "HEAD~1"):
        return parent, git("diff", "--name-only", "HEAD~1", "HEAD").splitlines()
    return BEFORE, FILES


BEFORE, FILES = previous()
print("before:", BEFORE, *FILES, flush=True)


def say(text):
    print(text, flush=True)
    lines.append(text)


def finish(text, code):
    say(text)
    (results / "after.txt").write_text(text, encoding="utf-8")
    (out / "summary.md").write_text("\n".join(lines) + "\n", encoding="utf-8")
    sys.exit(code)


def build(*arguments, must=True):
    command = [*(["cmd", "/d", "/c", "build.cmd"] if WINDOWS else ["./build.sh"]), *arguments]
    print(">", *command, flush=True)
    code = subprocess.run(command, cwd=repo).returncode
    if code and must:
        finish(f"RESULT: the build failed with {code}: {' '.join(arguments)}", 1)
    return code


def tests(version, number):
    folder = repo / "artifacts/TestResults"
    shutil.rmtree(folder, ignore_errors=True)
    started = time.time()
    code = build("-s", "host.tests", "-c", "Release", "-test", must=False)
    found = {}
    for f in folder.rglob("*"):
        if f.suffix not in (".xml", ".trx"):
            continue
        root = ET.parse(f).getroot()
        for t in root.iter():
            tag = t.tag.split("}")[-1]
            if tag == "test":
                message = " ".join("".join(t.find("failure").itertext()).split()) if t.find("failure") is not None else ""
                found.setdefault(f.stem, {})[t.get("name")] = (t.get("result"), message)
            elif tag == "UnitTestResult":
                found.setdefault(f.stem, {})[t.get("testName")] = ({"Passed": "Pass", "Failed": "Fail", "NotExecuted": "Skip"}.get(t.get("outcome"), t.get("outcome")), " ".join("".join(t.itertext()).split()))
    target = out / f"{version}-{number}"
    shutil.copytree(folder, target, dirs_exist_ok=True) if folder.exists() else None
    say(f"- {version}, run {number}: exit code {code}, {time.time() - started:.0f} s: " + "; ".join(f"{k} {dict(collections.Counter(r for r, _ in v.values()))}" for k, v in sorted(found.items())))
    return {f"{re.sub(r'_net.*', '', k)}: {n}": r for k, v in found.items() for n, r in v.items()}


# The runtime comes from this build, the tests have to use its hosts
build("-s", "clr+libs+host", "-c", "Release")
state = {"after": [tests("after", i) for i in (1, 2)]}
if subprocess.run(["git", "cat-file", "-e", BEFORE + "^{commit}"], cwd=repo, capture_output=True).returncode:
    subprocess.run(["git", "fetch", "-q", "--depth", "1", "origin", BEFORE], cwd=repo, check=True)
subprocess.run(["git", "checkout", "-q", BEFORE, "--", *FILES], cwd=repo, check=True)
print(subprocess.run(["git", "diff", "--cached", "--stat"], cwd=repo, capture_output=True, text=True).stdout, flush=True)
build("-s", "clr.native+host", "-c", "Release")
state["before"] = [tests("before", i) for i in (1, 2)]
missing = [w for w in WANTED for v in state for r in state[v] if not any(k.startswith(w) for k in r)]
fails = {v: {n: [r[n][1] for r in runs if n in r and r[n][0] == "Fail"] for n in {n for r in runs for n in r}} for v, runs in state.items()}
fails = {v: {n: m for n, m in f.items() if m} for v, f in fails.items()}
for v in ("before", "after"):
    for n, m in sorted(fails[v].items()):
        say(f"  - {v} FAIL in {len(m)} of 2 runs: {n[:260]}: {m[0][:500]}")
always = {n for n, m in fails["after"].items() if len(m) == 2}
new = sorted(n for n in fails["after"] if n not in fails["before"])
names = {v: set().union(*state[v]) for v in state}
say(f"- names only before: {sorted(names['before'] - names['after'])[:10]}, only after: {sorted(names['after'] - names['before'])[:10]}")
if missing:
    finish(f"RESULT: NOT as expected, no results of {sorted(set(missing))}", 1)
finish(f"RESULT: {'nothing is worse' if not new else 'NOT as expected'}, {len(names['after'])} tests, failures before {len(fails['before'])}, after {len(fails['after'])}, only after: {new[:10]}, of them in both runs: {[n for n in new if n in always][:10]}", bool(new))
