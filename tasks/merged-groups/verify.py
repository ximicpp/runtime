"""The groups of merged official tests, judged test by test. The script of a group returns success also when a test in it fails, so only the file
testResults.xml of the group counts. Every run works in a copy of the group.
--modes: jit, off (interpreted without the optimizer), first (optimized at the first call), background (optimized on another thread).
--compare: the runtime before the change runs too, "before" and "after" get the same tests"""
import argparse, collections, hashlib, html, json, os, pathlib, platform, re, shutil, signal, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--modes", default="off,first,background,jit")
p.add_argument("--timeout", type=int, default=3000)
p.add_argument("--jobs", type=int, default=4)
p.add_argument("--groups", help="only the groups whose name matches this pattern")
a = p.parse_args()
WINDOWS, MAC = os.name == "nt", sys.platform == "darwin"
here, root, tests = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(here.parent))
from evidence import Evidence
evidence = Evidence(out, [root, root / "PDB"], reports=30)
work = pathlib.Path(r"C:\g") if WINDOWS else pathlib.Path.home() / "g"
work.mkdir(exist_ok=True)
INTERPRET = {"DOTNET_InterpMode": "1", "DOTNET_Interpreter": "*"}
MODES = {"jit": {}, "off": INTERPRET, "first": {**INTERPRET, "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1"},
         "background": {**INTERPRET, "DOTNET_InterpTieredCompilation": "1", "DOTNET_InterpTieringThreshold": "1"}}
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
# The tests that compare the JIT's code with FileCheck start a tool with the dotnet of the PATH
base["PATH"] = str(pathlib.Path(a.repo).resolve() / ".dotnet") + os.pathsep + base["PATH"]
base["DOTNET_ROOT"] = str(pathlib.Path(a.repo).resolve() / ".dotnet")
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", subprocess.run(["git", "log", "-1", "--format=%H"], cwd=a.repo, capture_output=True, text=True).stdout, flush=True)
for f in sorted(root.iterdir()):
    if re.search(r"^(lib)?(coreclr|clrjit|clrinterpreter|clrjit_universal_interp_\w+)\.(dll|so|dylib)$", f.name):
        print(f.name, f.stat().st_size, hashlib.sha256(f.read_bytes()).hexdigest()[:16])
ending = ".cmd" if WINDOWS else ".sh"
wanted, folders = [g for g in (here / "groups.txt").read_text().split() if re.search(a.groups or "", g)], {}
for f in sorted(tests.rglob("*" + ending)):
    if f.stem in wanted and root not in f.parents and "obj" not in f.parts and f.with_suffix(".dll").exists():
        folders.setdefault(f.stem, f.parent)
print(len(folders), "of", len(wanted), "groups are built, missing:", sorted(set(wanted) - set(folders)), flush=True)
expected = collections.defaultdict(set)
for line in (here / "expected-tests.txt").read_text(encoding="utf-8").splitlines():
    group, _, test = line.partition("\t")
    expected[group].add(test)


def proof(mode):
    """The methods that the optimizer has compiled in one group"""
    group = next((g for g in (("Directed_d", "Regression_d") if a.groups else ("Regression_d",)) if g in folders), sorted(folders)[0])
    listing = work / f"list-{mode}.txt"
    subprocess.run([str(root / ("corerun.exe" if WINDOWS else "corerun")), str(folders[group] / f"{group}.dll")], cwd=folders[group], env={**base, **MODES[mode], "DOTNET_JitDisasmSummary": "1", "DOTNET_JitStdOutFile": str(listing)}, stdin=subprocess.DEVNULL, capture_output=True, timeout=1200)
    count = len(re.findall(r"JIT compiled", listing.read_text(errors="replace"))) if listing.exists() else 0
    print(f"PROOF {mode}: {count} methods listed in {group}", flush=True)
    return count


def run(job):
    mode, group = job
    # A group also starts programs in the folders beside its own one, through a path with ".."
    place, name, began = work / mode / group, f"{mode} {group}", time.time()
    target, links = place / folders[group].name, []
    place.mkdir(parents=True)
    for f in folders[group].parent.iterdir():
        if f.is_dir() and f != folders[group]:
            links.append(place / f.name)
            if WINDOWS:
                import _winapi
                _winapi.CreateJunction(str(f), str(links[-1]))
            else:
                links[-1].symlink_to(f)
    shutil.copytree(folders[group], target, ignore=shutil.ignore_patterns("*.testResults.xml", "*.tempLog.xml", "*.testStats.csv", "*.pdb"))
    log = out / f"{mode}-{group}.log"
    with open(log, "wb") as f:
        q = subprocess.Popen([*(["cmd", "/d", "/c"] if WINDOWS else ["bash"]), str(target / (group + ending))], cwd=target, env={**base, **MODES[mode]}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=not WINDOWS)
        try:
            code = q.wait(a.timeout)
        except subprocess.TimeoutExpired:
            code = "timeout"
            evidence.hang(q.pid, name, log)
            if WINDOWS:
                subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True)
            else:
                try:
                    os.killpg(q.pid, signal.SIGKILL)
                except (PermissionError, ProcessLookupError):
                    pass
            q.wait()
    text, states = log.read_text(errors="replace"), {}
    file = target / f"{group}.testResults.xml"
    complete = file.exists()
    if complete:
        for m in re.finditer(r'<test\s[^>]*?name="([^"]*)"[^>]*?result="(\w+)"', file.read_text(encoding="utf-8", errors="replace")):
            states[html.unescape(m[1]).replace("\n", "\\n")] = m[2]
        shutil.copy2(file, out / f"{mode}-{file.name}")
    # A group that ends early has no complete file, then its output tells what ran
    printed = {(m[2], m[1]) for m in re.finditer(r"(Passed|Failed) test: ([^\r\n]*)", text)}
    for test, word in printed:
        states.setdefault(test, {"Passed": "Pass", "Failed": "Fail"}[word])
    if not complete or code not in (0, 100):
        evidence.crash(name, began, log, wait=15 if MAC else 0)
        print(f"=== OUTPUT {name}, exit code {code}", text[-3000:], "=== END", sep="\n", flush=True)
    failed = sorted(k for k, v in states.items() if v == "Fail")
    for test in failed:
        n = text.find("Failed test: " + test)
        print(f"=== FAILED {name}: {test}", text[max(0, n - 1200):n + 100] if n >= 0 else "", "=== END", sep="\n", flush=True)
    print(f"{name}: exit code {code}, {dict(collections.Counter(states.values()))}, {time.time() - began:.0f} s", flush=True)
    for link in links:  # only the links, not what they point to
        link.rmdir() if WINDOWS else link.unlink()
    shutil.rmtree(place, ignore_errors=True)
    return mode, group, code, complete, states


rows, proofs = [], {m: proof(m) for m in a.modes.split(",") if m != "jit"}
for mode in a.modes.split(","):
    with ThreadPoolExecutor(a.jobs) as pool:
        rows += pool.map(run, [(mode, g) for g in sorted(folders, key=lambda g: -len(expected[g]))])
table = collections.defaultdict(dict)
with open(out / "results.tsv", "w", encoding="utf-8") as f:
    for mode, group, code, complete, states in rows:
        for test, state in sorted(states.items()):
            table[group, test][mode] = state
            f.write(f"{mode}\t{group}\t{test}\t{state}\n")
lines = [f"proof, methods optimized in one group: {proofs}"]
for mode in a.modes.split(","):
    mine = [r for r in rows if r[0] == mode]
    states = collections.Counter(s for r in mine for s in r[4].values())
    missing = {(g, t) for g in folders for t in expected[g]} - {(r[1], t) for r in mine for t in r[4]}
    lines.append(f"{mode}: {len(mine)} groups, {dict(states)}, groups without a result file or with an error code {[(r[1], r[2]) for r in mine if not r[3] or r[2] not in (0, 100)]}, expected tests that didn't run {len(missing)}: {sorted(missing)[:6]}")
bad = {k: v for k, v in table.items() if "Fail" in v.values()}
lines += [f"FAIL {g} | {t} | " + ", ".join(f"{m} {v.get(m, 'not run')}" for m in a.modes.split(",")) for (g, t), v in sorted(bad.items())]
print(*lines, sep="\n")
only = [k for k, v in bad.items() if v.get("off") != "Fail" and v.get("jit") != "Fail"]
result = f"RESULT: {len(folders)} groups, {len(table)} tests, {len(bad)} fail in some mode, {len(only)} of them only with the optimizer"
(out / "summary.md").write_text("\n".join("- " + l for l in lines) + "\n\n" + result + "\n", encoding="utf-8")
print(result)
sys.exit(len(folders) < len(wanted) - 2 or not all(proofs[m] for m in proofs if m != "off"))
