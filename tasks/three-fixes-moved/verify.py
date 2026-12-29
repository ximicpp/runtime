"""The test Runtime_139854 alone, in the merged program Regression_ro_2, with DOTNET_InterpMode 0 to 3. Without the fixes it passes only with 0 and
says "Expected: 11 Actual: 2" with the others, with the fixes it passes with all four. The program returns success also if a test in it failed, so this
looks at the line of the test itself"""
import argparse, hashlib, os, pathlib, platform, re, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
root, tests, NAME, WINDOWS = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve(), "Runtime_139854", os.name == "nt"
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
library = root / ("coreclr.dll" if WINDOWS else "libcoreclr.dylib" if sys.platform == "darwin" else "libcoreclr.so")
print(platform.platform(), platform.machine(), f"{a.phase}: {library.name} sha256 {hashlib.sha256(library.read_bytes()).hexdigest()}", flush=True)
script = next(f for f in sorted((tests / "JIT/Regression_ro_2").rglob("Regression_ro_2" + (".cmd" if WINDOWS else ".sh"))) if "obj" not in f.parts)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
lines, wrong = [], []
for mode in "0123":
    try:
        r = subprocess.run([*(["cmd", "/d", "/c"] if WINDOWS else ["bash"]), str(script), NAME], cwd=script.parent, env={**base, "DOTNET_InterpMode": mode}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=900)
        code, text = r.returncode, r.stdout.decode(errors="replace")
    except subprocess.TimeoutExpired as e:
        code, text = "timeout", (e.stdout or b"").decode(errors="replace")
    states = re.findall(rf"(Passed|Failed) test: .*{NAME}", text)
    values = re.search(r"Expected:\s*11\s+Actual:\s*2\b", text)
    print(f"=== {NAME} InterpMode={mode}: {states}, exit code {code}", text[-6000:], "=== END", sep="\n", flush=True)
    good = states == ["Passed"] if a.phase == "after" or mode == "0" else states == ["Failed"] and bool(values)
    lines.append(f"- {a.phase}, InterpMode={mode}: {states}, exit code {code}{', Expected: 11 Actual: 2' if values else ''}")
    if not good:
        wrong.append(f"InterpMode={mode}: {states}, exit code {code}")
result = f"RESULT: {'as expected' if not wrong else f'NOT as expected: {wrong}'}"
(out / "summary.md").write_text("\n".join([*lines, result]) + "\n", encoding="utf-8")
print(*lines, result, sep="\n")
sys.exit(bool(wrong))
