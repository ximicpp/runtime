"""stackoverflowtester, 4 at the same time: 20 runs with the JIT, 5 each with InterpMode 1 and 3. Before: main with the tests switched on"""
import argparse, collections, os, pathlib, platform, re, signal, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--runs", default="20,5,5")
p.add_argument("--direct", nargs="*", default=[], help="stackoverflow.dll itself with these arguments, 5 times each")
p.add_argument("--second", default="", metavar="FILE", help="Unix: after that the same again with this change on top")
a = p.parse_args()
RUNS = [int(x) for x in a.runs.split(",")]
MAC, AFTER = sys.platform == "darwin", a.phase.startswith("after")
root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent.parent))
from evidence import Evidence
evidence = Evidence(out, [root], reports=6)
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", flush=True)
program = next(f for f in sorted(tests.rglob("stackoverflowtester.dll")) if root not in f.parents and "obj" not in f.parts)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
results = {}


def run(job):
    mode, i = job
    name, began = f"{mode} {i}", time.time()
    log = out / f"{mode}-{i}.log"
    with open(log, "wb") as f:
        q = subprocess.Popen([str(root / "corerun"), program.name], cwd=program.parent, env={**base, **({} if mode == "jit" else {"DOTNET_InterpMode": mode[-1]})}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=True)
        try:
            code = q.wait(120 if mode == "jit" else 600)
        except subprocess.TimeoutExpired:
            code = "hang"
            evidence.hang(q.pid, name, log, key=mode)
            try:
                os.killpg(q.pid, signal.SIGKILL)
            except (PermissionError, ProcessLookupError):
                pass
            q.wait()
    text = log.read_text(errors="replace")
    started = collections.Counter(re.findall(r"^Running (stackoverflow3? test\([^)]*\))", text, re.M))
    frames = {n: n in text for n in ("Program.InfiniteRecursionA2()", "TestStackOverflow3.Program.Main()", "Program.InfiniteRecursionA()")}
    results[name] = (mode, code, len(started), sum(frames.values()))
    print(f"{name}: exit code {code}, {time.time() - began:.0f} s, started {sorted(started)}, frames shown {[k for k, v in frames.items() if v]}", flush=True)
    if code != 100:
        short = re.sub(r'(?m)^("?   at .*\n)(?:\1){3,}', r"\1", text)
        print(f"=== OUTPUT {name}, exit code {code}", short[:3000], "[...]", short[-3000:], "=== END", sep="\n", flush=True)


for mode, count in zip(("jit", "mode1", "mode3"), RUNS):
    with ThreadPoolExecutor(4) as pool:
        list(pool.map(run, [(mode, i) for i in range(1, count + 1)]))
direct, wanted = [], next(iter(program.parent.rglob("stackoverflow.dll")), None) or next(f for f in sorted(tests.rglob("stackoverflow.dll")) if root not in f.parents and "obj" not in f.parts)
for arguments in a.direct:  # "3:smallframe secondary" is with InterpMode=3
    mode, _, words = arguments.rpartition(":")
    codes, direct_began = collections.Counter(), time.time()
    for i in range(1, 6):
        try:
            r = subprocess.run([str(root / "corerun"), wanted.name, *words.split()], cwd=wanted.parent, env={**base, **({"DOTNET_InterpMode": mode} if mode else {})}, stdin=subprocess.DEVNULL, capture_output=True, text=True, errors="replace", timeout=120)
            code, text = r.returncode, r.stdout + r.stderr
        except subprocess.TimeoutExpired:
            code, text = "hang", ""
        (out / f"direct-{arguments.replace(' ', '-').replace(':', '-')}-{i}.log").write_text(text)
        kind = "Stack overflow" if "Stack overflow" in text else "AccessViolationException" if "AccessViolationException" in text else "no message" if not text.strip() else "another output"
        codes[f"exit code {code}, {kind}"] += 1
        if i == 1:
            print(f"=== stackoverflow.dll {arguments}: exit code {code}", text[:1500], "=== END", sep="\n", flush=True)
    if MAC and any("exit code -11" in c for c in codes):
        time.sleep(20)  # the system writes its reports later
        reports = [f for f in (pathlib.Path.home() / "Library/Logs/DiagnosticReports").glob("corerun*.ips") if f.stat().st_mtime > direct_began]
        for f in sorted(reports, key=lambda f: f.stat().st_mtime)[-2:]:
            (out / f"report-{arguments.replace(' ', '-').replace(':', '-')}-{f.name}").write_bytes(f.read_bytes())
        print(len(reports), "crash reports of the system", flush=True)
    direct.append(f"- {a.phase}, stackoverflow.dll {arguments}: {dict(codes)}")
    print(direct[-1], flush=True)
table = collections.Counter(results.values())
text = "; ".join(f"{m}: {n} x exit code {c}, {s} programs started" for (m, c, s, f), n in sorted(table.items(), key=str))
good = all(c == 100 for _, c, _, _ in results.values()) and len(results) == sum(RUNS)
result = f"RESULT: {('all pass' if good else 'NOT all pass') if AFTER else 'main'}, {text}"
(out / "summary.md").write_text("\n".join([*direct, result]) + "\n")
print(result)
if a.second and a.phase == "after":
    # The whole test again with one more change
    repo = pathlib.Path(a.repo).resolve()
    change = next((pathlib.Path(__file__).resolve().parent.parent).glob(f"*/{a.second}"))
    subprocess.run(["git", "apply", "--verbose", str(change)], cwd=repo, check=True)
    machine = "arm64" if platform.machine() in ("arm64", "aarch64") else "x64"
    subprocess.run(["./build.sh", "-s", "clr.runtime", "-rc", "Checked", "-lc", "Release", "-arch", machine], cwd=repo, check=True)
    name = "libcoreclr.dylib" if MAC else "libcoreclr.so"
    new = next((repo / "artifacts/bin/coreclr").glob(f"*.{machine}.Checked/{name}")).read_bytes()
    if new == (root / name).read_bytes():
        sys.exit("RESULT: NOT built again with the second change")
    (root / name).unlink()
    (root / name).write_bytes(new)
    (root / name).chmod(0o755)
    here = [x for i, x in enumerate(sys.argv[1:]) if x != "--second" and sys.argv[i] != "--second"]
    here[here.index("--phase") + 1] = "after-second"
    r = subprocess.run([sys.executable, "-u", __file__, *here], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    print(r.stdout.replace("RESULT:", "SECOND RESULT:"), flush=True)
    second = [l for l in r.stdout.splitlines() if l.startswith("RESULT:")][-1:] or ["no result"]
    result += " | with the second change: " + second[0]
    print(result)
sys.exit("NOT" in result)
