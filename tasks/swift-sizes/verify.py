"""The new test JIT/interpreter/SwiftCalls and the existing tests of JIT/interpreter, before and after the change of the runtime.
On other systems than macOS arm64 the new test must not be built"""
import argparse, json, os, pathlib, re, signal, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence, without_secrets
MAC, AFTER = sys.platform == "darwin", a.phase == "after"
root, out = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
evidence = Evidence(out, [root, root / "PDB"])
clean = {**without_secrets({k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}), "CORE_ROOT": str(root)}


def run(script, settings, name):
    log, start = out / (re.sub(r"\W+", "-", name) + ".log"), time.time()
    with open(log, "wb") as f:
        process = subprocess.Popen(["bash", str(script)], cwd=script.parent, env={**clean, **settings}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=True)
        try:
            code = process.wait(900)
        except subprocess.TimeoutExpired:
            code = "timeout"
            evidence.hang(process.pid, name, log)
            os.killpg(process.pid, signal.SIGKILL)
            process.wait()
    text = log.read_text(errors="replace")
    actual = re.findall(r"^Actual: *(-?\d+)", text, re.M) or [code]
    state = "skipped" if "SKIPPING EXECUTION" in text else "pass" if code == 0 and "END EXECUTION - PASSED" in text else f"FAIL {actual[-1]}"
    if state.startswith("FAIL"):
        evidence.crash(name, start, log, wait=15 if MAC else 0)
        print(f"=== OUTPUT {name}", text[-3000:], "=== END", sep="\n", flush=True)
    print(name, state, f"{time.time() - start:.0f} s", flush=True)
    return state


scripts = {s.stem: s for s in pathlib.Path(a.tests).rglob("*.sh") if "interpreter" in s.parts and root not in s.parents and s.with_suffix(".dll").exists()}
print("tests:", sorted(scripts), flush=True)
swift, problems = scripts.pop("SwiftCalls", None), []
if MAC:
    if not swift:
        sys.exit("RESULT: SwiftCalls was not built")
    print("its folder:", sorted(f.name for f in swift.parent.iterdir()), flush=True)
    states = {mode: run(swift, {"DOTNET_InterpMode": mode}, f"SwiftCalls InterpMode={mode}") for mode in ("0", "1", "3")}
    wanted = {"0": True, "1": AFTER, "3": AFTER}
    problems += [f"SwiftCalls InterpMode={m}: {s}" for m, s in states.items() if (s == "pass") != wanted[m]]
elif swift:
    problems.append("SwiftCalls was built, but this system doesn't support it")
others = {n: run(s, {}, n) for n, s in sorted(scripts.items())}
(out / "others.json").write_text(json.dumps(others))
if AFTER:
    before = json.loads((out.parent / "before/others.json").read_text())
    problems += [f"{n}: {before.get(n)} before, {s} after" for n, s in others.items() if before.get(n) != s]
failed = {n: s for n, s in others.items() if s.startswith("FAIL")}
print("other tests:", len(others), "failed:", failed)
if not others:
    problems.append("no other tests")
print("RESULT:", "NOT as expected: " + "; ".join(problems) if problems else "all as expected")
sys.exit(bool(problems))
