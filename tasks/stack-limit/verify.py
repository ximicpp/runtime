"""Endless recursion through a delegate, stackoverflow.dll delegate: the message, the exit code and the number of repeated frames of each run. Then the whole stackoverflowtester"""
import argparse, collections, hashlib, os, pathlib, platform, re, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
WINDOWS, change = os.name == "nt", a.phase == "after"
library = root / ("coreclr.dll" if WINDOWS else "libcoreclr.so")
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
lines, bad = [f"- {platform.platform()}, {platform.machine()}, Checked, {'the change' if change else 'main'}, {library.name} sha256 {hashlib.sha256(library.read_bytes()).hexdigest()}"], []
program = next(f for f in tests.rglob("stackoverflow.dll") if root not in f.parents and "obj" not in f.relative_to(tests).parts)
faults = {}


def once(job):
    mode, k = job
    try:
        q = subprocess.run([str(root / ("corerun.exe" if WINDOWS else "corerun")), str(program), "delegate"], cwd=program.parent, env={**clean, "DOTNET_InterpMode": mode}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=600)
        code, text = q.returncode, q.stdout
    except subprocess.TimeoutExpired as e:
        code, text = "timeout", (e.stdout or b"").decode(errors="replace")
    (out / f"delegate-{mode}-{k}.txt").write_text(text, encoding="utf-8")
    m = re.search(r"^Repeated (\d+) times", text, re.M)
    return mode, k, code if isinstance(code, str) else f"{code & 0xffffffff:#x}" if WINDOWS else str(code), "Stack overflow." in text, int(m[1]) if m else None, text


for mode in ("0", "1", "3"):
    n = 20 if mode != "0" and not change else 10
    with ThreadPoolExecutor(2) as pool:
        ends = list(pool.map(once, [(mode, k) for k in range(n)]))
    message, numbers, codes = sum(e[3] for e in ends), collections.Counter(e[4] for e in ends), collections.Counter(e[2] for e in ends)
    lines.append(f"- delegate, InterpMode={mode}: message in {message} of {n} runs, exit codes {dict(codes)}, repeated frames {dict(numbers)}")
    print(lines[-1], flush=True)
    odd = next((e for e in ends if not e[3]), ends[0])
    print(f"=== delegate, InterpMode={mode}, run {odd[1]}, exit code {odd[2]}", odd[5][:1500], "...", odd[5][-1500:], "=== END", sep="\n", flush=True)
    if change and (message != n or len(numbers) != 1 or None in numbers) or mode == "0" and message != n:
        bad.append(f"delegate {mode}")
    faults[mode] = message != n or max((x for x in numbers if x), default=0)
if not change:
    lines.append(f"- main, does the fault show? InterpMode=1: {faults['1']}, InterpMode=3: {faults['3']} (True: runs without the message, a number: the largest count of repeated frames)")
script = next(f for f in tests.rglob("stackoverflowtester" + (".cmd" if WINDOWS else ".sh")) if root not in f.parents and "obj" not in f.relative_to(tests).parts)
for mode in ("0", "1", "3") if change else ("0",):
    began = time.time()
    try:
        q = subprocess.run([*(["cmd", "/d", "/c"] if WINDOWS else ["bash"]), str(script)], cwd=script.parent, env={**clean, "DOTNET_InterpMode": mode}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=3000)
        code, text = q.returncode, q.stdout
    except subprocess.TimeoutExpired as e:
        code, text = "timeout", (e.stdout or b"").decode(errors="replace")
    (out / f"tester-{mode}.txt").write_text(text, encoding="utf-8")
    good, failed = code in (0, 100) and "SKIPPING" not in text.upper(), re.findall(r"(?:Failed test: |Passed test: |Skipped test: )[^\r\n]*", text)
    lines.append(f"- stackoverflowtester, InterpMode={mode}: {'passes' if good else 'FAILS'}, exit code {code}, {time.time() - began:.0f} s, {len(re.findall(r'^Running stackoverflow', text, re.M))} programs started; {[f[:160] for f in failed if not f.startswith('Passed')][:8]}")
    print(lines[-1], flush=True)
    if not good:
        bad.append(f"tester {mode}")
        print(f"=== tester, InterpMode={mode}", *[l for l in text.splitlines() if not l.startswith('"   at ')][-120:], "=== END", sep="\n", flush=True)
result = f"RESULT: {'as expected' if not bad else f'NOT as expected: {bad}'}"
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print("\n".join([*lines, result]))
