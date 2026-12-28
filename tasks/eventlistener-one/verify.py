"""Four versions of CoreLib: none = without the change, whole = the change, and each of its two lines alone. The new test ten times with each.
With the whole change also with other settings, and the other tests of the directory"""
import argparse, hashlib, json, os, pathlib, platform, random, re, shutil, signal, statistics, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS, AFTER = os.name == "nt", a.phase == "after"
here, repo = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve()
root, tests, out = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve(), pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path[:0] = [str(here.parent), str(here.parent / "async-catch-result")]
from evidence import Evidence
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
corerun, corelib = "corerun.exe" if WINDOWS else "corerun", "System.Private.CoreLib.dll"
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", "CoreLib", (root / corelib).stat().st_size, "bytes")


evidence = Evidence(out, [root, root / "PDB"])


def run(script, number, settings={}):
    name, start = f"{script.stem} {number}", time.time()
    log = out / f"{name.replace(' ', '-')}.log"
    with open(log, "wb") as f:
        process = subprocess.Popen([*(["cmd", "/c"] if WINDOWS else ["bash"]), str(script)], cwd=script.parent, env={**base, **settings}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
        try:
            code = process.wait(600)
        except subprocess.TimeoutExpired:
            code = "timeout"
            evidence.hang(process.pid, name, log)
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True) if WINDOWS else os.killpg(process.pid, signal.SIGKILL)
            process.wait()
    text = log.read_text(errors="replace")
    state = "skipped" if "SKIPPING EXECUTION" in text else "pass" if code == 0 and "END EXECUTION - PASSED" in text else "deadlock" if "Deadlock between" in text else f"FAIL {code}"
    print(name, state, f"{time.time() - start:.0f} s", flush=True)
    if state.startswith("FAIL"):
        evidence.crash(name, start, log, wait=0 if WINDOWS or sys.platform == "linux" else 15)
    if state.startswith("FAIL") or state == "deadlock" and str(number).endswith(" 1"):
        print(f"=== OUTPUT {name}", text[-3500:], "=== END", sep="\n", flush=True)
    return state


scripts = {s.stem: s for s in tests.rglob("*.cmd" if WINDOWS else "*.sh") if "eventlistener" in s.parts and root not in s.parents and s.with_suffix(".dll").exists()}
print("tests:", sorted(scripts))
NEW = "EventListenerFirstTask"
new = scripts.pop(NEW, None) or sys.exit(f"RESULT: {NEW} was not built")
source = "src/libraries/System.Private.CoreLib/src/System/Diagnostics/Tracing/EventSource.cs"


def table(version):
    states = [run(new, f"{version} {i + 1}") for i in range(10)]
    row = " ".join(f"{k} {states.count(k)}" for k in sorted(set(states)))
    print(f"TABLE {version}: {row}, CoreLib {hashlib.sha256((root / corelib).read_bytes()).hexdigest()[:16]}", flush=True)
    return row


def corelib_with(name):
    """CoreLib with one line of the change"""
    subprocess.run(["git", "checkout", "-q", "HEAD~1", "--", source], cwd=repo, check=True)
    subprocess.run(["git", "apply", str(here / f"only-{name}.diff")], cwd=repo, check=True)
    print(subprocess.run(["git", "diff", "HEAD~1", "--", source], cwd=repo, capture_output=True, text=True).stdout, flush=True)
    system, arch, flavor = root.parents[1].name.split(".")
    command = ["cmd", "/d", "/c", str(repo / "build.cmd")] if WINDOWS else [str(repo / "build.sh")]
    made = subprocess.run([*command, "-s", "clr.corelib+clr.nativecorelib", "-rc", flavor, "-lc", "Release", "-arch", arch], cwd=repo, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    if made.returncode:
        print(made.stdout[-3000:], flush=True)
        sys.exit(f"RESULT: CoreLib with only {name} was not built")
    shutil.copy2(repo / f"artifacts/bin/coreclr/{root.parents[1].name}/System.Private.CoreLib.dll", root / corelib)


def others():
    return {n: run(s, a.phase) for n, s in sorted(scripts.items())}


if not AFTER:
    row, old = table("none"), others()
    good = row == "deadlock 10" and set(old.values()) == {"pass"}
    print("RESULT:", "the test finds the deadlock" if good else f"NOT as expected: {row}", f", other tests {old}")
else:
    rows, old = {"whole": table("whole")}, others()
    settings = {"GCStress=0xC": {"DOTNET_GCStress": "0xC"}, "InterpMode=1": {"DOTNET_InterpMode": "1"}, "InterpMode=3": {"DOTNET_InterpMode": "3"}, "TieredCompilation=0": {"DOTNET_TieredCompilation": "0"}}
    more = {}
    for name, values in settings.items():
        more[name] = run(new, name, values)
        text = (out / f"{NEW}-{name}.log").read_text(errors="replace")
        print(f"=== OUTPUT with {name}", text[-1500:], "=== END", sep="\n", flush=True)
    for name in ("TplEventSource", "AsyncProfilerEventSource"):
        corelib_with(name)
        rows[f"only {name}"] = table(f"only-{name}")
    good = rows["whole"] == "pass 10" and all(v == "deadlock 10" for k, v in rows.items() if k != "whole") and set(old.values()) == {"pass"} and set(more.values()) <= {"pass", "skipped"}
    result = f"RESULT: {'as expected' if good else 'NOT as expected'}, {rows}, settings {more}, other tests {old}"
    (out / "summary.md").write_text(result + "\n")
    print(result)
