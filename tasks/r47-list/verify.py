"""Every script of the built official tests with the regular JIT alone and with everything interpreted, each method optimized before its first call. What fails
only there runs again with the JIT, with the optimizer and without it. The script of a merged group returns success also when a test in it fails, so the file
testResults.xml of the group counts"""
import argparse, collections, hashlib, html, os, pathlib, platform, re, shutil, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--timeout", type=int, default=900)
a = p.parse_args()
here, repo, root, tests = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
arch = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
WINDOWS = os.name == "nt"
library = lambda name: f"{name}.dll" if WINDOWS else f"lib{name}.so"
LIBRARY, SCRIPT, EXE = library(f"clrjit_universal_interp_{arch}"), ".cmd" if WINDOWS else ".sh", ".exe" if WINDOWS else ""
flavor = "Checked" if "Checked" in str(tests) else "Release"
if not (root / LIBRARY).exists():
    shutil.copy2(repo / f"artifacts/bin/coreclr/{'windows' if WINDOWS else 'linux'}.{arch}.{flavor}" / LIBRARY, root / LIBRARY)
    print("copied", LIBRARY, "into Core_Root", flush=True)
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", flavor, flush=True)
for f in (*map(library, ("coreclr", "clrjit", "clrinterpreter")), LIBRARY):
    print(f, (root / f).stat().st_size, hashlib.sha256((root / f).read_bytes()).hexdigest()[:16], flush=True)
print("the library lies in", sorted(str(f.parent.relative_to(repo)) for f in (repo / "artifacts/bin").rglob("*clrjit_universal_interp_*")), flush=True)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0", PATH=str(repo / ".dotnet") + os.pathsep + clean.get("PATH", os.environ["PATH"]), DOTNET_ROOT=str(repo / ".dotnet"))
OLD = {"DOTNET_InterpMode": "1", "DOTNET_Interpreter": "*"}
# The optimizer makes the bytecode of every method before its first call
OPT = {**OLD, "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1", "DOTNET_InterpTieringExcludeAssemblies": "InterpreterOptimizerExcludedLib"}
summary, wrong = [], []


def say(text):
    print(text, flush=True)
    summary.append("- " + text)



work = pathlib.Path(r"C:\l1") if WINDOWS else pathlib.Path.home() / "l1"
work.mkdir()
scripts = sorted(f for f in tests.rglob(f"*{SCRIPT}") if root not in f.parents and "obj" not in f.relative_to(tests).parts and f.with_suffix(".dll").exists())
print(len(scripts), "scripts", flush=True)
MODES = {"jit": {}, "opt": OPT, "old": OLD}

def link(target, name):
    if WINDOWS:
        import _winapi
        _winapi.CreateJunction(str(target), str(name))
    else:
        name.symlink_to(target)


def one(job):
    mode, script, again = job
    # A copy, a group also starts programs in the folders beside its own one
    name, began = script.relative_to(tests).with_suffix("").as_posix(), time.time()
    place = work / f"{mode}{again}{abs(hash(name))}"
    place.mkdir()
    links = []
    for f in script.parent.parent.iterdir():
        if f.is_dir() and f != script.parent:
            links.append(place / f.name)
            link(f, links[-1])
    target = place / script.parent.name
    shutil.copytree(script.parent, target, ignore=shutil.ignore_patterns("*.testResults.xml", "*.tempLog.xml", "*.testStats.csv", "*.pdb"))
    log = out / f"{mode}{again}-{re.sub('[^A-Za-z0-9_.]+', '-', name)}.log"
    with open(log, "wb") as f:
        q = subprocess.Popen([*(["cmd", "/d", "/c"] if WINDOWS else ["bash"]), str(target / script.name)], cwd=target, start_new_session=not WINDOWS, env={**clean, **MODES[mode]}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)
        try:
            code = q.wait(a.timeout)
        except subprocess.TimeoutExpired:
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True) if WINDOWS else os.killpg(q.pid, 9)
            q.wait()
            code = "timeout"
    text, states, results = log.read_text(errors="replace"), {}, target / f"{script.stem}.testResults.xml"
    if results.exists():
        for m in re.finditer(r'<test\s[^>]*?name="([^"]*)"[^>]*?result="(\w+)"', results.read_text(encoding="utf-8", errors="replace")):
            states[f"{name} | {html.unescape(m[1])[:200]}"] = m[2]
    for word, test in re.findall(r"(Passed|Failed) test: ([^\r\n]*)", text):
        states.setdefault(f"{name} | {test[:200]}", {"Passed": "Pass", "Failed": "Fail"}[word])
    states[name] = "Skip" if code == 0 and re.search("(?i)skipping execution", text) else "Pass" if code in (0, 100) else "Fail"
    for made_link in links:  # only the links, not what they point to
        made_link.rmdir() if WINDOWS else made_link.unlink()
    shutil.rmtree(place, ignore_errors=True)
    return mode, name, states, code, log

table, logs, by_name = collections.defaultdict(dict), {}, {s.relative_to(tests).with_suffix("").as_posix(): s for s in scripts}
for mode in ("jit", "opt"):
    began = time.time()
    with ThreadPoolExecutor(4) as pool:
        for _, name, states, code, log in pool.map(one, [(mode, s, "") for s in scripts]):
            logs[mode, name] = code, log
            for test, state in states.items():
                table[test][mode] = state
    say(f"{mode}: {dict(collections.Counter(v.get(mode, 'not run') for v in table.values()))}, {time.time() - began:.0f} s")
new = sorted(t for t, v in table.items() if v.get("jit") == "Pass" and v.get("opt") == "Fail")
say(f"pass with the JIT, skipped or missing with the interpreter: {sum(v.get('jit') == 'Pass' and v.get('opt') not in ('Pass', 'Fail') for v in table.values())}")
# Once more with both, so that tests that fail now and then are not counted as new
second = collections.defaultdict(dict)
for mode in MODES:
    with ThreadPoolExecutor(2) as pool:
        for _, name, states, code, log in pool.map(one, [(mode, by_name[n], "-2") for n in sorted({t.split(" | ")[0] for t in new})]):
            for test, state in states.items():
                second[test][mode] = state
for t in new:
    code, log = logs["opt", t.split(" | ")[0]]
    text = log.read_text(errors="replace")
    n = text.find("Failed test: " + t.split(" | ")[-1])
    print(f"=== NEW {t}: {table[t]}, second time {second[t]}, exit code {code}", text[max(0, n - 2500):n + 200] if n >= 0 else text[-3000:], "=== END", sep="\n", flush=True)
    summary.append(f"- NEW {t}: {table[t]}, second time {dict(second[t])}")
say(f"fail with the JIT alone: {sorted(t for t, v in table.items() if v.get('jit') == 'Fail')}")
say(f"pass only with the interpreter: {sorted(t for t, v in table.items() if v.get('jit') == 'Fail' and v.get('opt') == 'Pass')}")
# Was the bytecode made by the optimizer? It writes a line for every method, the first compiler of the interpreter does not
proof = {}
for name in sorted(by_name, key=lambda n: -by_name[n].with_suffix(".dll").stat().st_size)[:5]:
    counts = []
    for mode in ("old", "opt"):
        q = subprocess.run([str(root / f"corerun{EXE}"), str(by_name[name].with_suffix(".dll"))], cwd=by_name[name].parent, env={**clean, **MODES[mode], "DOTNET_JitDisasmSummary": "1", "DOTNET_JitStdOutFile": str(work / f"proof-{mode}.txt")}, stdin=subprocess.DEVNULL, capture_output=True, timeout=1800)
        f = work / f"proof-{mode}.txt"
        counts.append(len(re.findall(r"^ *\d+: JIT compiled ", f.read_text(errors="replace"), re.M)) if f.exists() else 0)
        f.unlink(missing_ok=True)
    proof[name] = counts
say(f"PROOF: methods compiled by a JIT in the largest tests, without and with the optimizer: {proof}")
if not any(new_ > old_ + 50 for old_, new_ in proof.values()):
    wrong.append("no proof that the optimizer ran")
twice = [t for t in new if second[t].get("jit") == "Pass" and second[t].get("opt") != "Pass"]
only = [t for t in twice if second[t].get("old") == "Pass"]
say(f"{len(table)} entries, {len(new)} new with the interpreter, {len(twice)} of them both times, of these {len(only)} pass without the optimizer: {only}")
say(f"fail with and without the optimizer: {sorted(set(twice) - set(only))}")
with open(out / "results.tsv", "w", encoding="utf-8") as f:
    for t, v in sorted(table.items()):
        f.write(f"{t}\t{v.get('jit')}\t{v.get('opt')}\n")
if twice:
    wrong.append(f"{len(twice)} fail only with the interpreter, {len(only)} of them only with the optimizer")
result = f"RESULT: {'all right' if not wrong else f'NOT as expected: {wrong}'}"
(out / "summary.md").write_text("\n".join([*summary, "", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(wrong))
