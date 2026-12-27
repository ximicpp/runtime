"""Only the test async/gc-after-catch, as the test build makes it, with InterpMode 0, 1 and 3. Does it run or is it skipped?"""
import argparse, os, pathlib, re, shutil, subprocess, sys, tempfile

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
AFTER = a.phase == "after"
here, repo, root, tests = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(here))
from programs import build
build(here, repo, root, [("Proof.dll", ["Proof.cs"], ())])
script = next(f for f in tests.rglob("gc-after-catch.sh") if "Core_Root" not in f.parts)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
for f in sorted((repo / "artifacts/tests/coreclr/obj").rglob("gc-after-catch/**/*.g.cs")):
    text = f.read_text(errors="replace")
    if "IsMultithreadingSupported" in text or "TestEntryPoint" in text:
        print("GENERATED", f.name, text[:2500], sep="\n", flush=True)
rows, lines = {}, []
for mode in ("0", "1", "3"):
    for i in range(3):
        folder = pathlib.Path(tempfile.mkdtemp()) / "gc-after-catch"
        shutil.copytree(script.parent, folder)
        env = {**base, "DOTNET_InterpMode": mode}
        r = subprocess.run(["bash", str(folder / script.name)], cwd=folder, env=env, stdin=subprocess.DEVNULL, capture_output=True, text=True, errors="replace", timeout=900)
        text = r.stdout + r.stderr
        (out / f"script-{mode}-{i}.log").write_text(text)
        state = "skipped" if re.search(r"SKIPPING|skipped", text, re.I) and "END EXECUTION - PASSED" not in text else "pass" if r.returncode == 0 and "END EXECUTION - PASSED" in text else "FAIL"
        proof = subprocess.run([str(root / "corerun"), str(here / "Proof.dll"), str(folder / "gc-after-catch.dll")], cwd=folder, env=env, stdin=subprocess.DEVNULL, capture_output=True, text=True, errors="replace", timeout=900)
        shown = [l for l in proof.stdout.splitlines() if l.startswith(("PROOF", "IsMulti", "attributes"))]
        count = re.search(r"(\d+) full collections", proof.stdout)
        rows[mode, i] = (state, int(count[1]) if count else None)
        line = f"InterpMode={mode} run {i + 1}: script {state}, exit code {r.returncode}; in the counting process exit code {proof.returncode}: {'; '.join(shown)}"
        lines.append(line)
        print(line, *([" ".join(text.split())[-900:], " ".join((proof.stderr or "").split())[:400]] if state != "pass" else []), sep="\n    ", flush=True)
ran = lambda m: all(c is None or c >= 60 if s == "FAIL" else c is not None and c >= 60 for (k, _), (s, c) in rows.items() if k == m)
if AFTER:
    good = all(s == "pass" for s, _ in rows.values()) and all(ran(m) for m in "013")
    result = "RESULT: all checks pass, the test ran in every mode" if good else f"RESULT: NOT as expected {rows}"
else:
    good = all(s == "pass" for (m, _), (s, _) in rows.items() if m == "0") and ran("0") and any(s == "FAIL" for (m, _), (s, _) in rows.items() if m == "1")
    result = f"RESULT: the bug is reproduced, failures by mode { {m: sum(s == 'FAIL' for (k, _), (s, _) in rows.items() if k == m) for m in '013'} }" if good else f"RESULT: NOT as expected {rows}"
(out / "summary.md").write_text("\n".join(f"- {l}" for l in lines) + "\n\n" + result + "\n")
print(result)
sys.exit(not good)
