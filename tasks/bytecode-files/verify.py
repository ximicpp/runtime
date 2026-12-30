"""Bytecode files: crossgen2 writes NAME.ibc beside NAME.dll and the runtime loads the interpreter's bytecode from there. First aot-check/check.py, then the
files for the tests in JIT/interpreter and these tests in five settings: JIT, A and B without files, X = A and ZB = B with files"""
import argparse, collections, gzip, hashlib, os, pathlib, platform, re, shutil, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
here, repo, root, tests = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
flavor = "Checked" if "Checked" in str(tests) else "Release"
arch = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
product, backend = repo / f"artifacts/bin/coreclr/windows.{arch}.{flavor}", f"clrjit_universal_interp_{arch}.dll"
summary, bad = [], []


def say(text):
    print(text, flush=True)
    summary.append("- " + text)


if not (root / backend).exists():
    shutil.copy2(product / backend, root / backend)
say(f"{platform.platform()}, {platform.processor()}, {os.cpu_count()} CPUs, {flavor}")
for f in (root / "coreclr.dll", root / backend, root / "clrinterpreter.dll", root / "clrjit.dll", *sorted((product / "crossgen2").glob("clrjit*.dll")), product / "crossgen2/ILCompiler.ReadyToRun.dll", *product.glob("clrjit_universal_interp_arm64_x64.dll")):
    say(f"{f.parent.name}/{f.name}: {f.stat().st_size} bytes, sha256 {hashlib.sha256(f.read_bytes()).hexdigest()[:16]}" if f.exists() else f"{f} IS MISSING")
command = [sys.executable, "-u", str(here / "aot-check/check.py"), str(root), str(repo / ".dotnet/dotnet.exe"), str(product / "crossgen2"), *(["--checked"] if flavor == "Checked" else [])]


def part(title, *more):
    began, last = time.time(), ""
    print(f"##### {title}", flush=True)
    with open(out / f"{title}.txt", "w", encoding="utf-8") as f:
        q = subprocess.Popen([*command, *more], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", env={**os.environ, "PYTHONIOENCODING": "utf-8"})
        for line in q.stdout:
            f.write(line)
            print(line.replace("RESULT ", "PART: "), end="", flush=True)
            last = line.strip() if line.startswith("RESULT") else last
    code = q.wait()
    say(f"{title}: exit code {code}, {last or 'no result'}, {time.time() - began:.0f} s")
    return code, last


code, last = part("first", "arrays-1")
if code:  # it crashed on Windows once: the native stack
    bad.append("arrays-1")
    q = subprocess.run([sys.executable, "-u", str(here.parent / "bytecode-files-crash/verify.py"), "--repo", str(repo), "--phase", "crash", "--out", a.out, "--core-root", str(root), "--tests", str(tests)], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    print("##### crash", q.stdout.replace("RESULT:", "PART:"), sep="\n", flush=True)
code, last = part("check")
if code or "244 checks, 0 wrong" not in last:
    bad.append("check.py")
folder = tests / "JIT/interpreter"
code, last = part("files", "files", str(folder))
if code:
    bad.append("files of the tests")
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0", PATH=str(repo / ".dotnet") + os.pathsep + clean.get("PATH", os.environ["PATH"]), DOTNET_ROOT=str(repo / ".dotnet"))
A = {"DOTNET_InterpMode": "1", "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1"}
B = {**A, "DOTNET_InterpTieredCompilation": "1"}
SETTINGS = {"JIT": {}, "A": A, "X": {**A, "DOTNET_InterpPrecompiledPath": "."}, "B": B, "ZB": {**B, "DOTNET_InterpPrecompiledPath": ".", "DOTNET_InterpPrecompiledCalls": "1"}}
scripts = sorted(f for f in folder.rglob("*.cmd") if "obj" not in f.relative_to(tests).parts and f.with_suffix(".dll").exists())


def one(job):
    script, setting = job
    log = out / f"{script.stem}-{setting}.loaded.txt"
    env = {**clean, **SETTINGS[setting], **({"DOTNET_TieredCompilation": "0"} if script.stem == "InterpreterGcLifetime" else {}),  # else this test skips itself
           **({"DOTNET_InterpPrecompiledLog": str(log)} if setting in ("X", "ZB") else {})}
    began = time.time()
    q = subprocess.Popen(["cmd", "/d", "/c", str(script)], cwd=script.parent, env=env, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    try:
        text, code = q.communicate(timeout=900)[0], q.returncode
    except subprocess.TimeoutExpired:
        subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True)
        text, code = q.communicate()[0], "timeout"
    state = "Skip" if code == 0 and re.search("(?i)skipping execution", text) else "Pass" if code in (0, 100) else "Fail"
    words = collections.Counter(l.split("\t")[0] for l in log.read_text(errors="replace").splitlines()) if log.exists() else {}
    if log.exists() and log.stat().st_size > 200_000:
        with gzip.open(f"{log}.gz", "wb") as g:
            g.write(log.read_bytes())
        log.unlink()
    return script.stem, setting, state, code, words, time.time() - began, text


results, total = {}, collections.Counter()
# One after the other in a folder: both settings of a test use the same files, but never at the same time as a test that writes beside itself
with ThreadPoolExecutor(3) as pool:
    for name, setting, state, code, words, took, text in pool.map(one, [(s, k) for k in SETTINGS for s in scripts]):
        results[name, setting] = state, code
        print(f"{state} {setting} {name}, exit code {code}, {took:.1f} s, {dict(words.most_common(4)) if words else ''}", flush=True)
        if setting in ("X", "ZB"):
            total.update({f"{setting} {k[:60]}": v for k, v in words.items()})
        if state == "Fail":
            print(f"=== FAIL {setting} {name}, exit code {code}, {took:.0f} s", text[-3000:], "=== END", sep="\n", flush=True)
            (out / f"{name}-{setting}.txt").write_text(text, encoding="utf-8")
for setting in SETTINGS:
    x = {n: r for (n, s), r in results.items() if s == setting}
    say(f"JIT/interpreter, {setting}: {dict(collections.Counter(r[0] for r in x.values()))}, fail: {sorted(n for n, r in x.items() if r[0] == 'Fail')}")
say(f"what the runtime says about the files, first column: {dict(total.most_common(30))}")
for test in ("InterpreterGcLifetime", "InterpreterOptimizer_Synchronous", "InterpreterOptimizer_Background", "InterpreterOptimizer_TwoWorkers"):
    say(f"{test}: { {s: results.get((test, s), 'NOT RUN') for s in SETTINGS} }")
    if any(results.get((test, s), ("Skip",))[0] == "Skip" for s in SETTINGS if s != "JIT"):
        bad.append(f"{test} didn't run")
for with_files, without in (("X", "A"), ("ZB", "B")):
    new = sorted(n for (n, s), r in results.items() if s == with_files and r[0] == "Fail" and results[n, without][0] != "Fail")
    say(f"fail with files ({with_files}) and not without ({without}): {new}")
    if [n for n in new if n not in ("InterpreterCallSites", "InterpreterGcLifetime")]:
        bad.append(f"new in {with_files}")
    if not total[f"{with_files} loaded"]:
        bad.append(f"nothing loaded in {with_files}")
result = f"RESULT: {'all right' if not bad else f'NOT as expected: {bad}'}"
(out / "summary.md").write_text("\n".join([*summary, "", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(bad))
