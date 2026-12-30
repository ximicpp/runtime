"""The quick correctness set: 1,183 official tests, each as a program of its own and in the settings that quick.tsv names. What fails runs three more times in the
same setting, with the regular JIT and with the interpreter without its optimizer. New is what fails although the JIT passes"""
import argparse, collections, hashlib, os, pathlib, platform, re, shutil, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--timeout", type=int, default=900)
p.add_argument("--files", action="store_true", help="only settings A and B, with the bytecode files that crossgen2 makes first (XF and ZB)")
a = p.parse_args()
here, repo, root, tests = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
flavor = "Checked" if "Checked" in str(tests) else "Release"
WINDOWS = os.name == "nt"
ARCH = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
library = lambda name: f"{name}.dll" if WINDOWS else f"lib{name}.so"
LIBRARY, SCRIPT, EXE = library(f"clrjit_universal_interp_{ARCH}"), ".cmd" if WINDOWS else ".sh", ".exe" if WINDOWS else ""
if not (root / LIBRARY).exists():
    shutil.copy2(next((repo / "artifacts/bin/coreclr").glob(f"{'windows' if WINDOWS else 'linux'}.*.{flavor}/{LIBRARY}")), root / LIBRARY)
    print("copied", LIBRARY, "into Core_Root", flush=True)
print(platform.platform(), platform.machine(), platform.processor(), os.cpu_count(), "CPUs", flavor, flush=True)
for f in (*map(library, ("coreclr", "clrjit", "clrinterpreter")), LIBRARY):
    print(f, (root / f).stat().st_size, hashlib.sha256((root / f).read_bytes()).hexdigest()[:16], flush=True)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0", PATH=str(repo / ".dotnet") + os.pathsep + clean.get("PATH", os.environ["PATH"]), DOTNET_ROOT=str(repo / ".dotnet"))
I, T0 = {"DOTNET_InterpMode": "1"}, {"DOTNET_TieredCompilation": "0"}
F = {**I, "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1"}
G = {**I, "DOTNET_InterpTieredCompilation": "1", "DOTNET_InterpTieringThreshold": "1"}
SETTINGS = {"A": F, "B": G, "X": {**F, "DOTNET_InterpMode": "0x1"}, "Y": {**G, "DOTNET_InterpMode": "0x1"}, "P": {}, "P0": T0, "A0": {**F, **T0}, "B0": {**G, **T0},
            "T0": {**F, **T0, "DOTNET_InterpTieringThreshold": "60"}, "G": {**F, **T0, "DOTNET_GCStress": "3"}, "JIT": {}, "C": {"DOTNET_InterpMode": "0x1"}}
FILES = {"XF": "A", "ZB": "B"} if a.files else {}
SETTINGS["XF"] = {**F, "DOTNET_InterpPrecompiledPath": "."}
SETTINGS["ZB"] = {**G, "DOTNET_InterpPrecompiledPath": ".", "DOTNET_InterpPrecompiledCalls": "1"}
summary, wrong = [], []


def say(text):
    print(text, flush=True)
    summary.append("- " + text)


work = pathlib.Path(r"C:\q1") if WINDOWS else pathlib.Path.home() / "q1"
work.mkdir()


def link(target, name):
    if WINDOWS:
        import _winapi
        _winapi.CreateJunction(str(target), str(name))
    else:
        name.symlink_to(target)


def one(job):
    test, setting, again = job
    script = tests / test / f"{test.rsplit('/', 1)[1]}{SCRIPT}"
    place, began = work / f"{setting}{again}{abs(hash(test))}", time.time()
    place.mkdir()
    links = []
    for f in script.parent.parent.iterdir():
        if f.is_dir() and f != script.parent:
            links.append(place / f.name)
            link(f, links[-1])
    target = place / script.parent.name
    shutil.copytree(script.parent, target, ignore=shutil.ignore_patterns("*.pdb"))
    proof, log = place / "proof.txt", out / f"{setting}{again}-{re.sub('[^A-Za-z0-9_.]+', '-', test)}.log"
    # The repeats without the list of the methods: the JIT closes this file at exit while a thread may still write
    env = {**clean, **SETTINGS[setting], **({} if again else {"DOTNET_JitStdOutFile": str(proof), "DOTNET_JitDisasmSummary": "1"}), **({"DOTNET_InterpPrecompiledLog": str(place / "loaded.txt")} if setting in FILES and not again else {})}
    with open(log, "wb") as f:
        q = subprocess.Popen([*(["cmd", "/d", "/c"] if WINDOWS else ["bash"]), str(target / script.name)], cwd=target, start_new_session=not WINDOWS, env=env, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)
        try:
            code = q.wait(a.timeout)
        except subprocess.TimeoutExpired:
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True) if WINDOWS else os.killpg(q.pid, 9)
            q.wait()
            code = "timeout"
    text = log.read_text(errors="replace")
    made = len(re.findall(r"JIT compiled .*\[Tier1", proof.read_text(errors="replace"))) if proof.exists() else 0
    if setting in FILES and (place / "loaded.txt").exists():
        for l in (place / "loaded.txt").read_text(errors="replace").splitlines():
            WORDS[setting, l.split("\t")[0][:60]] += 1
    state = "Skip" if code == 0 and re.search("(?i)skipping execution", text) else "Pass" if code in (0, 100) else "Fail"
    for made_link in links:  # only the links, not what they point to
        made_link.rmdir() if WINDOWS else made_link.unlink()
    shutil.rmtree(place, ignore_errors=True)
    if state != "Fail":
        log.unlink()
    return test, setting, state, code, made, time.time() - began, text


WORDS = collections.Counter()
rows = [l.split("\t") for l in (here / "quick.tsv").read_text().splitlines()]
missing = [t for t, _ in rows if not (tests / t / f"{t.rsplit('/', 1)[1]}{SCRIPT}").exists()]
jobs = [(t, s, "") for t, settings in rows if t not in missing for s in settings.split(",") if flavor == "Checked" or s != "G"]
if a.files:
    q = subprocess.run([sys.executable, "-u", str(here.parent / "bytecode-files/aot-check/check.py"), str(root), str(repo / f".dotnet/dotnet{EXE}"), str(next((repo / "artifacts/bin/coreclr").glob(f"*.{ARCH}.{flavor}/crossgen2"))), *(["--checked"] if flavor == "Checked" else []), "files", str(tests)], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    (out / "files.txt").write_text(q.stdout, encoding="utf-8")
    print(q.stdout[-6000:].replace("RESULT ", "FILES: "), flush=True)
    say(f"files: exit code {q.returncode}, {(q.stdout.splitlines() or ['nothing'])[-1]}")
    if q.returncode:
        wrong.append("files")
    jobs = [(t, new_, "") for new_, old in FILES.items() for t, settings in rows if t not in missing and old in settings.split(",")]
say(f"{flavor}: {len(rows)} tests in the set, {len(missing)} not built: {missing[:60]}")
began, results = time.time(), []
with ThreadPoolExecutor(4) as pool:
    for r in pool.map(one, jobs):
        results.append(r[:6])
        if r[2] == "Fail":
            print(f"=== FAIL {r[1]} {r[0]}, exit code {r[3]}", r[6][-2500:], "=== END", sep="\n", flush=True)
        if len(results) % 200 == 0:
            print(f"{len(results)} of {len(jobs)} runs, {time.time() - began:.0f} s", flush=True)
for s in SETTINGS:
    x = [r for r in results if r[1] == s]
    if x:
        say(f"{s}: {dict(collections.Counter(r[2] for r in x))}, methods optimized {sum(r[4] for r in x)}, runs without one {sum(not r[4] for r in x)}")
known = {}
for l in (here / "known.tsv").read_text().splitlines():
    t, s, why = l.split("\t")
    known.setdefault(t, {}).update(dict.fromkeys(s.split(","), why))
failed = [r for r in results if r[2] == "Fail"]
with ThreadPoolExecutor(2) as pool:
    more = list(pool.map(one, [(t, s, f"-{k}") for t, s, *_ in failed for k in (2, 3, 4)] + [(t, s, "-j") for t in sorted({r[0] for r in failed}) for s in ("JIT", "C")] + [(t, FILES[s], "-w") for t, s, *_ in failed if s in FILES]))
new = []
for t, s, _, code, *_ in failed:
    repeats = [r[3] for r in more if r[:2] == (t, s)]
    jit, old = (next(r[3] for r in more if r[:2] == (t, k)) for k in ("JIT", "C"))
    say(f"FAIL {s} {t}: {code}, repeats {repeats}, regular JIT {jit}, interpreter without the optimizer {old}")
    s0, plain = FILES.get(s, s), None
    if s in FILES:
        plain = next(r[3] for r in more if r[:2] == (t, FILES[s]))
        say(f"   {t} in {FILES[s]} without files: {plain}")
    why = known.get(t, {}).get(s0) or known.get(t, {}).get("*")
    if why:
        say(f"   known: {why}")
    elif jit in (0, 100):
        new.append((t, s, "also without the optimizer" if old not in (0, 100) else "only with the optimizer"))
say(f"{len(jobs)} runs in {time.time() - began:.0f} s, {len(failed)} fail, {len(new)} of them pass with the regular JIT and are not known, only with the optimizer: {[x[:2] for x in new if x[2].startswith('only')]}")
# Is a collectible assembly only released late (exceptionstacktrace in B), or never? Alone and four at once, with the list of the methods as in the first pass
csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
(work / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in root.glob("System*.dll") if ".Native" not in f.name))
subprocess.run([str(repo / f".dotnet/dotnet{EXE}"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-unsafe+", "-warn:0", "-langversion:preview", f"-out:{work / 'ul.dll'}", f"@{work / 'refs.rsp'}", str(here / "ul.cs")], check=True, env=clean)


def unload(k):
    q = subprocess.run([str(root / f"corerun{EXE}"), str(work / "ul.dll"), "20"], env={**clean, **SETTINGS["B"], "DOTNET_JitStdOutFile": str(work / f"ul{k}.txt"), "DOTNET_JitDisasmSummary": "1"}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=1800)
    return q.returncode, q.stdout


ends = [unload(0)]
with ThreadPoolExecutor(4) as pool:
    ends += pool.map(unload, range(1, 5))
for code, text in ends:
    say(f"ul.dll 20 in B: exit code {code}, {' | '.join(text.splitlines()[-3:])[:400]}")
    if "never released 0" not in text:
        wrong.append("an assembly is never released")
with open(out / "results.tsv", "w", encoding="utf-8") as f:
    f.writelines("\t".join(map(str, r)) + "\n" for r in results)
optimized = sum(r[4] for r in results if r[1] in ("A", "B", "X", "Y", "XF", "ZB"))
if a.files:
    say(f"what the runtime says about the files, first column: { {f'{k[0]} {k[1]}': n for k, n in WORDS.most_common(30)} }")
    if not WORDS["XF", "loaded"] or not WORDS["ZB", "loaded"]:
        wrong.append("no files were loaded")
elif optimized < 1000:
    wrong.append(f"only {optimized} methods were optimized")
if new or len(missing) > (60 if WINDOWS else 250):
    wrong.append(f"{len(new)} new failures, {len(missing)} tests not built")
result = f"RESULT: {'all right' if not wrong else f'NOT as expected: {wrong}'}"
(out / "summary.md").write_text("\n".join([*summary, "", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(wrong))
