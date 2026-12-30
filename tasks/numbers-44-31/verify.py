"""The new tests of two changes of the interpreter, each with its own script. gc-after-catch with DOTNET_InterpMode 0, 1 and 3, OpenVirtualDelegateGC as it is,
three runs each. One more run with a wrong name of the interpreter's library proves that the interpreter is used: it has to fail"""
import argparse, os, pathlib, platform, re, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS, root, tests = os.name == "nt", pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
lines, bad = [f"- {a.phase}: {platform.platform()}, {platform.machine()}, {os.cpu_count()} CPUs, the interpreter is blob {subprocess.run(['git', 'hash-object', 'src/coreclr/vm/interpexec.cpp'], cwd=a.repo, capture_output=True, text=True).stdout.strip()[:11]}"], []


def run(name, script, title, env):
    began = time.time()
    try:
        r = subprocess.run([*(["cmd", "/d", "/c"] if WINDOWS else ["bash"]), str(script)], cwd=script.parent, env={**clean, **env}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=900)
        code, text = r.returncode, r.stdout
    except subprocess.TimeoutExpired as e:
        code, text = "timeout", (e.stdout or b"").decode(errors="replace")
    (out / f"{name}-{title}.txt").write_text(f"{env}\n{text}\nexit code of the script: {code}\n", encoding="utf-8")
    good = code == 0 and "END EXECUTION - PASSED" in text and not re.search("(?i)skipping execution", text)
    print(f"=== {name} {title}, {time.time() - began:.1f} s, script {code}, {'pass' if good else 'FAIL'}", text[-2500:], "=== END", sep="\n", flush=True)
    ended = re.findall(r"Expected: 100\s*Actual: (-?\d+)", text)
    return "pass" if good else f"FAIL ({', '.join(ended) or code})"


for name, modes in (("gc-after-catch", ("0", "1", "3")), ("OpenVirtualDelegateGC", (None,))):
    scripts = [f for f in tests.rglob(name + (".cmd" if WINDOWS else ".sh")) if root not in f.parents and "obj" not in f.relative_to(tests).parts]
    if len(scripts) != 1:
        bad.append(f"{name}: {len(scripts)} scripts")
        continue
    for mode in modes:
        env, title = ({"DOTNET_InterpMode": mode}, f"InterpMode={mode}") if mode else ({}, "as it is")
        ends = [run(name, scripts[0], f"{title.replace(' ', '-')}-{k + 1}", env) for k in range(3)]
        proof = run(name, scripts[0], f"{title.replace(' ', '-')}-proof", {**env, "DOTNET_InterpreterName": "missing-on-purpose"})
        used = proof != "pass"
        lines.append(f"- {a.phase}: {name}, {title}: {', '.join(ends)}; the interpreter is {'used' if used else 'NOT used'}")
        if any(e != "pass" for e in ends):
            bad.append(f"{name} {title}")
        if used != (mode != "0"):
            bad.append(f"{name} {title}: proof")
result = f"RESULT: {'all pass' if not bad else f'NOT all pass: {bad}'}"
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print("\n".join([*lines, result]))
sys.exit(bool(bad) and a.phase == "after")
