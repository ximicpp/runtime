"""Checks evidence.py on every system with programs that hang or crash, started by a script as the tests are"""
import os, pathlib, shutil, subprocess, sys, time

out = pathlib.Path(sys.argv[2]) / "after"
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence, without_secrets
WINDOWS, MAC = os.name == "nt", sys.platform == "darwin"
python = pathlib.Path(sys.executable).resolve()
evidence = Evidence(out, [python.parent], program=python.stem if not WINDOWS else "python", pause=3)
environment, results = without_secrets({**os.environ, "GITHUB_TOKEN": "0"}), {}
assert "GITHUB_TOKEN" not in environment
work = out / "work"
work.mkdir()
CHILD = "import threading,time\nt=[threading.Thread(target=time.sleep,args=(600,)) for _ in range(2)]\n[x.start() for x in t]\nprint('child waits',flush=True)\n[x.join() for x in t]\n"
(work / "child.py").write_text(CHILD)
(work / "hang.py").write_text("import subprocess,sys\nprint('parent waits',flush=True)\nsubprocess.run([sys.executable,'child.py'])\n")
(work / "crash.py").write_text("import ctypes,sys\nprint('before the crash',flush=True)\nctypes.windll.kernel32.RaiseFailFastException(None,None,0) if sys.platform=='win32' else ctypes.string_at(1)\n")
for name in ("hang", "crash"):
    script = work / (f"{name}.cmd" if WINDOWS else f"{name}.sh")
    script.write_text(f'@"{python}" {name}.py\r\n@exit /b %ERRORLEVEL%\r\n' if WINDOWS else f'"{python}" {name}.py\nexit $?\n')
    start, log = time.time(), work / f"{name}.log"
    with open(log, "wb") as f:
        process = subprocess.Popen(["cmd", "/d", "/c", str(script)] if WINDOWS else ["bash", str(script)], cwd=work, env=environment, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
        try:
            code = process.wait(8)
        except subprocess.TimeoutExpired:
            code = "timeout"
            found = evidence.hang(process.pid, f"{name} test", log)
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)]) if WINDOWS else os.killpg(process.pid, 9)
            process.wait()
    if code != "timeout":
        found = evidence.crash(f"{name} test", start, log, wait=40)
    results[name] = (code, found, round(time.time() - start))
files = {f.name: f.stat().st_size for f in evidence.out.iterdir()}
print(results, *files.items(), sep="\n")
stacks = {n: "\n".join(f.read_text(encoding="utf-8", errors="replace") for f in evidence.out.glob(f"*{n}-test.stacks.txt")) for n in ("hang", "crash")}
problems = []
if stacks["hang"].count("--- look 1, process") < 2 or stacks["hang"].count("--- look 2, process") < 2:
    problems.append("not both processes, twice")
if not any(w in stacks["hang"] for w in ("sleep", "select", "Sleep", "WaitFor")):
    problems.append("no stack of the waiting threads")
if "string_at" not in stacks["crash"] and "ffi" not in stacks["crash"] and "strlen" not in stacks["crash"] and "FailFast" not in stacks["crash"]:
    problems.append("no stack of the crash")
if len(list(evidence.out.glob("*.output.txt"))) != 2:
    problems.append("the outputs are missing")
if not any("hang" in n and (".dmp" in n or ".core" in n) and s > 100000 for n, s in files.items()):
    problems.append("no dump of the hang")
if not any("crash" in n and (".dmp" in n or ".core" in n or ".ips" in n) and s > 10000 for n, s in files.items()):
    problems.append("no dump of the crash")
print("RESULT:", "all evidence is there" if not problems else "problems: " + ", ".join(problems))
(pathlib.Path(sys.argv[2]) / "after.txt").write_text("RESULT: " + ("all evidence is there" if not problems else "problems: " + ", ".join(problems)))
