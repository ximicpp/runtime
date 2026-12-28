"""One heap for the call counting stubs of collectible code, Windows Checked. before and after: the tests of ../code-ranges/verify.py. after also:
the new test in more modes; then builds with one more change each and the program J.cs, which loads and unloads while threads look up code addresses.
AFTER2 = after + precodes.diff (another fault that would disturb), PROOF = AFTER2 + proof.diff (a returned stub gets invalid addresses),
COUNT = AFTER2 + count.diff (counts the removed code ranges)"""
import argparse, collections, hashlib, os, pathlib, platform, re, shutil, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
here, repo, root, tests = (pathlib.Path(x).resolve() for x in (pathlib.Path(__file__).parent, a.repo, a.core_root, a.tests))
out = pathlib.Path(a.out).resolve() / a.phase
sys.path.insert(0, str(here.parent))
digest = lambda: hashlib.sha256((root / "coreclr.dll").read_bytes()).hexdigest()
print(f"{a.phase}: coreclr.dll sha256 {digest()}", flush=True)
command = [sys.executable, "-u", str(here.parent / "code-ranges/verify.py"), "--repo", a.repo, "--phase", a.phase, "--out", a.out, "--core-root", a.core_root, "--tests", a.tests,
           "--new", "CollectibleAssemblies,rejitcollectible", "--runs", "10", "--others", "--at-least", "20", "--modes", "default,GCStress=3,DeleteStubs,DeleteStubs+GCStress=3"]
q = subprocess.Popen(command, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
seen = []
for line in q.stdout:
    print(line.replace("RESULT:", "FIRST PART:"), end="", flush=True)
    seen.append(line.rstrip())
q.wait()
first = next((l for l in reversed(seen) if l.startswith("RESULT:")), "RESULT: NOT as expected, no result")
if a.phase == "before":
    print(first)
    sys.exit(q.returncode)

from evidence import Evidence
evidence = Evidence(out, [root, root / "PDB"], reports=12, dumps=2)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
lines, wrong = ["- " + first], [] if "all right" in first else ["the first part"]
BAD = re.compile(r"ASSERT FAILED|Assert failure|CONTRACT VIOLATION|BAD0BAD0", re.I)
script = next(f for f in sorted(tests.rglob("CollectibleAssemblies.cmd")) if root not in f.parents and "obj" not in f.parts)
arch = "arm64" if platform.machine().lower() == "arm64" else "x64"


def say(text):
    print(text, flush=True)
    lines.append(text)


def one(title, command, env, cwd, good, limit=1500):
    log, began = out / f"{re.sub('[^A-Za-z0-9]+', '-', title)}.log", time.time()
    with open(log, "wb") as f:
        q = subprocess.Popen(command, cwd=cwd, env={**clean, **env}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)
        try:
            code = q.wait(limit)
        except subprocess.TimeoutExpired:
            code = "hang"
            evidence.hang(q.pid, title, log)
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True)
            q.wait()
    text = log.read_text(errors="replace")
    right = code == 0 and good in text and not BAD.search(text)
    skipped = code == 0 and re.search("(?i)skipping execution", text)
    if not right and not skipped:
        if code != "hang":
            evidence.crash(title, began, log, wait=5)
        print(f"=== OUTPUT {title}, exit code {code}", text[-4000:], "=== END", sep="\n", flush=True)
        wrong.append(title)
    info = " ".join(re.findall(r"(?m)^(?:POISONED|RANGES|\w+: libraries).*", text))
    print(f"{title}: {'skipped' if skipped else 'pass' if right else f'FAIL, exit code {code}'}, {time.time() - began:.0f} s {info}", flush=True)
    return "skipped" if skipped else "pass" if right else "FAIL", info


MODES = [({"TC_CallCountingDelayMs": "0"}, 3), ({"TC_CallCountingDelayMs": "0", "TC_DeleteCallCountingStubsAfter": "1", "TC_CallCountThreshold": "2", "TC_BackgroundWorkerTimeoutMs": "0"}, 3),
         ({"TC_CallCountingDelayMs": "1", "TC_DeleteCallCountingStubsAfter": "1"}, 3), ({"GCStress": "0x3"}, 1), ({"GCStress": "0xC"}, 1)]


def the_test(build, modes=MODES):
    for settings, runs in modes:
        name = " ".join(f"{k}={v}" for k, v in settings.items()) or "default"
        got = [one(f"{build} CollectibleAssemblies {name} {i}", ["cmd", "/d", "/c", str(script)], {f"DOTNET_{k}": v for k, v in settings.items()}, script.parent, "END EXECUTION - PASSED") for i in range(1, runs + 1)]
        say(f"- {build}, CollectibleAssemblies, {name}: {dict(collections.Counter(g[0] for g in got))} {' | '.join(sorted({g[1] for g in got if g[1]}))[:600]}")


work = pathlib.Path(r"C:\j")
work.mkdir()
csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
(work / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in root.glob("System*.dll") if ".Native" not in f.name))
for name in ("J", "K", "l0", "l1"):
    subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-unsafe", "-langversion:preview", f"-t:{'exe' if name == 'J' else 'library'}", f"-out:{work / name}.dll", f"@{work / 'refs.rsp'}", str(here / f"{name}.cs")], check=True)


def the_program(build, runs=3):
    for what in ("method", "throw", "delegate"):
        got = [one(f"{build} J {what} {i}", [str(root / "corerun.exe"), str(work / "J.dll"), "15", "3", "4", what], {"DOTNET_TC_CallCountingDelayMs": "0", "DOTNET_GCHeapHardLimit": "0x80000000", "LIBS": str(work)}, work, "done", 400) for i in range(1, runs + 1)]
        say(f"- {build}, J 15 3 4 {what}: {dict(collections.Counter(g[0] for g in got))} {' | '.join(g[1] for g in got)[:700]}")
        if build == "PROOF" and any(not re.search(r"POISONED stubs: [1-9]", g[1]) for g in got):
            wrong.append(f"no proof in {what}")


def build(title, change, back=None):
    for arguments in ([["-R", str(here / back)]] if back else []) + [[str(here / change)]]:
        subprocess.run(["git", "apply", "--verbose", *arguments], cwd=repo, check=True)
    old = digest()
    subprocess.run(["powershell", "-ExecutionPolicy", "ByPass", "-NoProfile", "-Command", f"& .\\eng\\common\\build.ps1 -msbuildMultiThreaded 0 -restore -build /p:Subset=clr.runtime /p:RuntimeConfiguration=Checked /p:LibrariesConfiguration=Release /p:TargetArchitecture={arch}; exit $LASTEXITCODE"], cwd=repo, check=True)
    shutil.copy2(repo / f"artifacts/bin/coreclr/windows.{arch}.Checked/coreclr.dll", root / "coreclr.dll")
    if digest() == old:
        sys.exit(f"RESULT: NOT as expected, {title} was not built again")
    say(f"- {title}: coreclr.dll sha256 {digest()}")


the_test("AFTER")
build("AFTER2", "precodes.diff")
the_program("AFTER2")
build("PROOF", "proof.diff")
the_test("PROOF")
the_program("PROOF")
build("COUNT", "count.diff", back="proof.diff")
the_test("COUNT", [({}, 1), (MODES[2][0], 1)])
the_program("COUNT", 1)
if any("BAD0BAD0" in f.read_text(errors="replace").upper() for f in out.glob("*.log")):
    wrong.insert(0, "BAD0BAD0")
result = f"RESULT: {'all right' if not wrong else f'NOT as expected: {wrong}'}"
(out / "summary.md").write_text("\n".join([*lines, result]) + "\n", encoding="utf-8")
print(*lines, result, sep="\n")
sys.exit(bool(wrong))
