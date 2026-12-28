"""The official InterpreterTester, which runs Interpreter.dll interpreted, with TieredCompilation=0: itself with the JIT and with InterpMode 1 and 3.
Before the change it has to fail, after it to pass"""
import argparse, collections, os, pathlib, platform, re, signal, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--direct", action="store_true", help="also Interpreter.dll itself with InterpMode 1 and 3")
a = p.parse_args()
WINDOWS, MAC, AFTER = os.name == "nt", sys.platform == "darwin", a.phase == "after"
root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence
evidence = Evidence(out, [root, root / "PDB"], reports=6)
print(platform.platform(), platform.machine(), subprocess.run(["git", "log", "-1", "--format=%H"], cwd=a.repo, capture_output=True, text=True).stdout, flush=True)
script = next(f for f in sorted(tests.rglob("InterpreterTester" + (".cmd" if WINDOWS else ".sh"))) if root not in f.parents)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0", DOTNET_TieredCompilation="0")
states = {}
for mode in ("jit", "1", "3"):
    for turn in (1, 2):
        name, began = f"{mode}-{turn}", time.time()
        log = out / f"{name}.log"
        with open(log, "wb") as f:
            q = subprocess.Popen([*(["cmd", "/d", "/c"] if WINDOWS else ["bash"]), str(script)], cwd=script.parent, env={**base, **({} if mode == "jit" else {"DOTNET_InterpMode": mode})}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
            try:
                code = q.wait(1800)
            except subprocess.TimeoutExpired:
                code = "timeout"
                evidence.hang(q.pid, name, log)
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True) if WINDOWS else os.killpg(q.pid, signal.SIGKILL)
                q.wait()
        text = log.read_text(errors="replace")
        inner = re.findall(r"Interpreted App returned (-?\d+)", text)
        states[name] = "pass" if code == 0 and inner == ["100"] else f"FAIL {code}, interpreted program {inner or 'did not run'}"
        print(f"{name}: {states[name]}, {time.time() - began:.0f} s", *[l for l in text.splitlines() if re.search(r"Interpreted App|All tests|Assert|EXECUTION", l)][:8], sep="\n  ", flush=True)
        if states[name] != "pass" and turn == 1:
            evidence.crash(name, began, log, wait=15 if MAC else 0)
            print(f"=== OUTPUT {name}", text[-5000:], "=== END", sep="\n", flush=True)
if a.direct:
    for mode in ("1", "3"):
        r = subprocess.run([str(root / ("corerun.exe" if WINDOWS else "corerun")), str(script.parent / "Interpreter.dll")], cwd=script.parent, env={**base, "DOTNET_InterpMode": mode}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=1800)
        text = r.stdout.decode(errors="replace")
        code = r.returncode & 0xFFFFFFFF if WINDOWS else r.returncode
        states[f"Interpreter.dll InterpMode={mode}"] = "pass" if code == 100 else f"FAIL {code}"
        print(f"=== Interpreter.dll InterpMode={mode}: exit code {code}", text[-2500:], "=== END", sep="\n", flush=True)
ok = [v == "pass" for v in states.values()]
result = f"RESULT: {('passes' if all(ok) else 'NOT as expected') if AFTER else ('fails on main' if not any(ok) and 'did not run' not in str(states) else 'NOT as expected')}, {states}"
(out / "summary.md").write_text(result + "\n")
print(result)
sys.exit("NOT" in result)
