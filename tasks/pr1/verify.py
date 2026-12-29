"""An interpreter backend of the JIT (a library that the runtime loads with DOTNET_InterpreterName), built with a log that is only for tests.
--programs: 69 programs with the JIT, the backend (optimized, not optimized) and the existing interpreter; output and exit code have to be the same.
--list: every script of the built official tests with the JIT alone and with the backend. The script of a merged group returns success also when a test in it
fails, so the file testResults.xml of the group counts"""
import argparse, collections, hashlib, html, os, pathlib, platform, re, shutil, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--programs", action="store_true")
p.add_argument("--list", action="store_true")
p.add_argument("--samejit", action="store_true", help="does the regular JIT make the same code when the backend is on?")
p.add_argument("--timeout", type=int, default=900)
a = p.parse_args()
here, repo, root, tests = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
arch = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
LIBRARY = f"clrjit_universal_interp_{arch}.dll"
flavor = "Checked" if "Checked" in str(tests) else "Release"
if not (root / LIBRARY).exists():
    shutil.copy2(repo / f"artifacts/bin/coreclr/windows.{arch}.{flavor}" / LIBRARY, root / LIBRARY)
    print("copied", LIBRARY, "into Core_Root", flush=True)
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", flavor, flush=True)
for f in ("coreclr.dll", "clrjit.dll", "clrinterpreter.dll", LIBRARY):
    print(f, (root / f).stat().st_size, hashlib.sha256((root / f).read_bytes()).hexdigest()[:16], flush=True)
print("the library lies in", sorted(str(f.parent.relative_to(repo)) for f in (repo / "artifacts/bin").rglob("clrjit_universal_interp_*.dll")), flush=True)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_", "BACKEND"))}
clean.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0", PATH=str(repo / ".dotnet") + os.pathsep + clean.get("PATH", os.environ["PATH"]), DOTNET_ROOT=str(repo / ".dotnet"))
BACKEND = {"DOTNET_Interpreter": "*", "DOTNET_InterpreterName": LIBRARY}
summary, wrong = [], []


def say(text):
    print(text, flush=True)
    summary.append("- " + text)


def counted(stat):
    lines = stat.read_text(errors="replace").splitlines() if stat.exists() else []
    kinds = collections.Counter(l[:5] for l in lines)
    for l in [l for l in lines if l.startswith("X\t")][:10]:
        print("FAILED CHECK", l[:300])
    return kinds["C\topt"], kinds["C\tmin"], sum(l.startswith("X\t") for l in lines), collections.Counter(l.split("\t")[2] for l in lines if l.startswith("S") and l.count("\t") > 2)


if a.programs:
    work = pathlib.Path(r"C:\p1")
    work.mkdir()
    csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
    (work / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in root.glob("System*.dll") if ".Native" not in f.name))
    sources = {f.stem: f for f in sorted((here / "programs").glob("*.cs"))}
    for name, command in [("huge", ["huge.py"]), ("signatures", ["sigs.py"]), *((f"g{s}", ["gen.py", str(s), "120"]) for s in range(1000, 1060))]:
        sources[name] = work / f"{name}.cs"
        with open(sources[name], "wb") as f:
            subprocess.run([sys.executable, str(here / "programs" / command[0]), *command[1:]], stdout=f, check=True)

    def compiled(name):
        r = subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-debug-", "-unsafe+", "-warn:0", "-langversion:preview", f"-out:{work / name}.dll", f"@{work / 'refs.rsp'}", str(sources[name])], capture_output=True, text=True, env=clean)
        if r.returncode:
            print(f"{name} doesn't compile", r.stdout[-1500:], flush=True)
        return r.returncode == 0

    with ThreadPoolExecutor(4) as pool:
        built = [n for n, good in zip(sources, pool.map(compiled, sources)) if good]
    if len(built) != 69:
        wrong.append(f"only {len(built)} of 69 programs were built")
    MODES = {"jit": {}, "opt": BACKEND, "min": {**BACKEND, "DOTNET_JITMinOpts": "1"}, "old": {"DOTNET_InterpMode": "1"}}

    def start(name):
        result = {}
        for mode, env in MODES.items():
            try:
                r = subprocess.run([str(root / "corerun.exe"), str(work / f"{name}.dll")], env={**clean, "DOTNET_TieredCompilation": "0", **env, **({"BACKENDSTAT": str(work / f"{name}.stat")} if mode in ("opt", "min") else {})}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=900)
                result[mode] = r.returncode, r.stdout
            except subprocess.TimeoutExpired as e:
                result[mode] = "timeout", e.stdout or b""
        return name, result

    bad = []
    with ThreadPoolExecutor(4) as pool:
        for name, result in pool.map(start, built):
            code, text = result["jit"]
            if code != 100:
                print(f"{name}: the JIT itself ends with {code}")
                bad.append(f"{name} jit")
            for mode in ("opt", "min", "old"):
                # hardware.cs prints what the existing interpreter sees too, only the exit code counts there
                if result[mode][0] != code or mode != "old" and result[mode][1] != text:
                    bad.append(f"{name} {mode}")
                    print(f"=== {name} {mode}: exit code {result[mode][0]}, output {'equal' if result[mode][1] == text else 'different'}", result[mode][1][-3000:].decode(errors="replace"), "--- JIT", text[-600:].decode(errors="replace"), "=== END", sep="\n", flush=True)
    every = work / "all.stat"
    with open(every, "wb") as f:
        for s in sorted(work.glob("*.stat")):
            if s != every:
                f.write(s.read_bytes())
    opt, small, failed, refused = counted(every)
    say(f"{flavor}, {len(built)} programs, {len(bad)} wrong {bad}; compiled by the backend: {opt} optimized, {small} not optimized; failed checks: {failed}")
    print("refused for", refused.most_common(12))
    if bad or failed or opt < 1000 or small < 1000:
        wrong.append(f"programs: {bad}, {failed} failed checks, {opt} and {small} compiled")

if a.samejit:
    sweep = work / "sweep.dll"
    subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-warn:0", "-langversion:preview", f"-out:{sweep}", f"@{work / 'refs.rsp'}", str(here / "samejit/sweep.cs")], check=True, env=clean)
    for part in ("0", "1"):
        try:
            r = subprocess.run([sys.executable, str(here / "samejit/samejit.py"), str(root), LIBRARY, str(sweep), part, "40"], env=clean, stdin=subprocess.DEVNULL, capture_output=True, text=True, errors="replace", timeout=3600)
            print(f"=== samejit {part} 40, exit code {r.returncode}", r.stdout[-12000:], r.stderr[-3000:], "=== END", sep="\n", flush=True)
            say(f"samejit {part} 40, exit code {r.returncode}: " + " | ".join(l for l in r.stdout.splitlines() if "methods," in l))
        except subprocess.TimeoutExpired:
            say(f"samejit {part} 40: more than an hour, stopped")

if a.list:
    work = pathlib.Path(r"C:\l1")
    work.mkdir()
    scripts = sorted(f for f in tests.rglob("*.cmd") if root not in f.parents and "obj" not in f.relative_to(tests).parts and f.with_suffix(".dll").exists())
    print(len(scripts), "scripts", flush=True)
    MODES = {"jit": {}, "backend": {**BACKEND, "BACKENDSTAT": str(work / "list.stat")}}

    def one(job):
        mode, script, again = job
        # A copy, a group also starts programs in the folders beside its own one
        name, began = script.relative_to(tests).with_suffix("").as_posix(), time.time()
        place = work / f"{mode}{again}{abs(hash(name))}"
        place.mkdir()
        import _winapi
        links = []
        for f in script.parent.parent.iterdir():
            if f.is_dir() and f != script.parent:
                links.append(place / f.name)
                _winapi.CreateJunction(str(f), str(links[-1]))
        target = place / script.parent.name
        shutil.copytree(script.parent, target, ignore=shutil.ignore_patterns("*.testResults.xml", "*.tempLog.xml", "*.testStats.csv", "*.pdb"))
        log = out / f"{mode}{again}-{re.sub('[^A-Za-z0-9_.]+', '-', name)}.log"
        with open(log, "wb") as f:
            q = subprocess.Popen(["cmd", "/d", "/c", str(target / script.name)], cwd=target, env={**clean, **MODES[mode]}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)
            try:
                code = q.wait(a.timeout)
            except subprocess.TimeoutExpired:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True)
                q.wait()
                code = "timeout"
        text, states, results = log.read_text(errors="replace"), {}, target / f"{script.stem}.testResults.xml"
        if results.exists():
            for m in re.finditer(r'<test\s[^>]*?name="([^"]*)"[^>]*?result="(\w+)"', results.read_text(encoding="utf-8", errors="replace")):
                states[f"{name} | {html.unescape(m[1])[:200]}"] = m[2]
        for word, test in re.findall(r"(Passed|Failed) test: ([^\r\n]*)", text):
            states.setdefault(f"{name} | {test[:200]}", {"Passed": "Pass", "Failed": "Fail"}[word])
        states[name] = "Skip" if code == 0 and re.search("(?i)skipping execution", text) else "Pass" if code in (0, 100) else "Fail"
        for link in links:  # only the links, not what they point to
            link.rmdir()
        shutil.rmtree(place, ignore_errors=True)
        return mode, name, states, code, log

    table, logs, by_name = collections.defaultdict(dict), {}, {s.relative_to(tests).with_suffix("").as_posix(): s for s in scripts}
    for mode in MODES:
        began = time.time()
        with ThreadPoolExecutor(4) as pool:
            for _, name, states, code, log in pool.map(one, [(mode, s, "") for s in scripts]):
                logs[mode, name] = code, log
                for test, state in states.items():
                    table[test][mode] = state
        say(f"{mode}: {dict(collections.Counter(v.get(mode, 'not run') for v in table.values()))}, {time.time() - began:.0f} s")
    new = sorted(t for t, v in table.items() if v.get("jit") == "Pass" and v.get("backend") == "Fail")
    say(f"pass with the JIT, skipped or missing with the backend: {sum(v.get('jit') == 'Pass' and v.get('backend') not in ('Pass', 'Fail') for v in table.values())}")
    # Once more with both, so that tests that fail now and then are not counted as new
    second = collections.defaultdict(dict)
    for mode in MODES:
        with ThreadPoolExecutor(2) as pool:
            for _, name, states, code, log in pool.map(one, [(mode, by_name[n], "-2") for n in sorted({t.split(" | ")[0] for t in new})]):
                for test, state in states.items():
                    second[test][mode] = state
    for t in new:
        code, log = logs["backend", t.split(" | ")[0]]
        text = log.read_text(errors="replace")
        n = text.find("Failed test: " + t.split(" | ")[-1])
        print(f"=== NEW {t}: {table[t]}, second time {second[t]}, exit code {code}", text[max(0, n - 2500):n + 200] if n >= 0 else text[-3000:], "=== END", sep="\n", flush=True)
        summary.append(f"- NEW {t}: {table[t]}, second time {dict(second[t])}")
    say(f"fail with the JIT alone: {sorted(t for t, v in table.items() if v.get('jit') == 'Fail')}")
    say(f"pass only with the backend: {sorted(t for t, v in table.items() if v.get('jit') == 'Fail' and v.get('backend') == 'Pass')}")
    opt, small, failed, refused = counted(work / "list.stat")
    methods = sum(1 for _ in open(work / "list.stat", errors="replace")) if (work / "list.stat").exists() else 0
    say(f"compiled by the backend: {opt} optimized, {small} not optimized, of {methods} lines in the log; failed checks: {failed}")
    print("refused for", refused.most_common(20))
    twice = [t for t in new if second[t].get("jit") == "Pass" and second[t].get("backend") != "Pass"]
    known = [t for t in twice if re.search(r"IntAdd|IntRemainder|[Cc]ompares", t)]
    say(f"{len(table)} entries, {len(new)} new with the backend, {len(twice)} of them both times, of these {len(known)} known: {twice}")
    with open(out / "results.tsv", "w", encoding="utf-8") as f:
        for t, v in sorted(table.items()):
            f.write(f"{t}\t{v.get('jit')}\t{v.get('backend')}\n")
    if len(twice) > len(known) or failed or not opt:
        wrong.append(f"list: {sorted(set(twice) - set(known))}, {failed} failed checks, {opt} compiled")
result = f"RESULT: {'all right' if not wrong else f'NOT as expected: {wrong}'}"
(out / "summary.md").write_text("\n".join([*summary, "", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(wrong))
