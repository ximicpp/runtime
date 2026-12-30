"""The changed tests of four pull requests, each three times with its own script on a runtime with the changes, with the time. --names: the tests"""
import argparse, os, pathlib, platform, re, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--names", required=True)
a = p.parse_args()
root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
lines, bad = [f"- {platform.platform()}, {platform.processor()}, {os.cpu_count()} CPUs, {'Checked' if 'Checked' in str(tests) else 'Release'}"], []
print(lines[0], flush=True)
for name in a.names.split(","):
    scripts = [f for f in tests.rglob(f"{name}.cmd") if root not in f.parents and "obj" not in f.relative_to(tests).parts]
    if len(scripts) != 1:
        bad.append(f"{name}: {len(scripts)} scripts")
        continue
    ends = []
    for k in range(3):
        began = time.time()
        try:
            r = subprocess.run(["cmd", "/d", "/c", str(scripts[0])], cwd=scripts[0].parent, env=clean, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=900)
            code, text = r.returncode, r.stdout
        except subprocess.TimeoutExpired as e:
            code, text = "timeout", (e.stdout or b"").decode(errors="replace")
        took = time.time() - began
        print(f"=== {name}, run {k + 1}, {took:.1f} s, exit code {code}", text[-4000:], "=== END", sep="\n", flush=True)
        good = code == 0 and "END EXECUTION - PASSED" in text and not re.search("(?i)skipping execution", text)
        ends.append(f"{'pass' if good else f'FAIL {code}'} {took:.1f} s")
        if not good:
            bad.append(f"{name} {k + 1}")
    lines.append(f"- {name}: {', '.join(ends)}")
    print(lines[-1], flush=True)
result = f"RESULT: {'all pass' if not bad else f'NOT all pass: {bad}'}"
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(bad))
