"""async/throw-after-suspend in five settings, five times each, and the same with one line per case. before: main, after: the change"""
import argparse, collections, hashlib, os, pathlib, platform, re, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
repo, root, tests = pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
WINDOWS = os.name == "nt"
arm64 = platform.machine().lower() in ("arm64", "aarch64")
library = root / ("coreclr.dll" if WINDOWS else "libcoreclr.so")
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
lines, bad = [f"- {platform.platform()}, {platform.machine()}, Checked, {'main' if a.phase == 'before' else 'the change'}, {library.name} sha256 {hashlib.sha256(library.read_bytes()).hexdigest()}"], []


def run(name, env):
    scripts = [f for f in tests.rglob(name + (".cmd" if WINDOWS else ".sh")) if root not in f.parents and "obj" not in f.relative_to(tests).parts]
    if len(scripts) != 1:
        sys.exit(f"RESULT: {len(scripts)} scripts of {name}")
    q = subprocess.run([*(["cmd", "/d", "/c"] if WINDOWS else ["bash"]), str(scripts[0])], cwd=scripts[0].parent, env={**clean, **env}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=600)
    return q.returncode in (0, 100), q.returncode, q.stdout


SETTINGS = {"as in the project": {}, "InterpMode=0": {"DOTNET_InterpMode": "0"}, "TieredCompilation=0": {"DOTNET_TieredCompilation": "0"}, "InterpMode=1": {"DOTNET_InterpMode": "1"}, "InterpMode=3": {"DOTNET_InterpMode": "3"}}
for title, env in SETTINGS.items():
    ends = []
    for k in range(5):
        good, code, text = run("throw-after-suspend", env)
        ends.append(good)
        if k == 0:
            print(f"=== throw-after-suspend, {title}, exit code {code}", text[-2500:], "=== END", sep="\n", flush=True)
    wanted = a.phase == "after" or title in ("InterpMode=1", "InterpMode=3")
    skipped = "SKIPPING" in text.upper()
    lines.append(f"- throw-after-suspend, {title}: passes {sum(ends)} of 5{', SKIPPED' if skipped else ''}, expected {5 if wanted else 0}")
    if skipped or sum(ends) != (5 if wanted else 0):
        bad.append(title)
for title in ("as in the project", "TieredCompilation=0"):
    good, code, text = run("throw-after-suspend-cases", SETTINGS[title])
    cases = dict(re.findall(r"^(\w+): (RIGHT|WRONG)", text, re.M))
    print(f"=== cases, {title}, exit code {code}", text[-2500:], "=== END", sep="\n", flush=True)
    if a.phase == "after":
        wanted = dict.fromkeys(("Large", "LargeWithReferences", "ThreeBytes", "Unaligned"), "RIGHT")
    else:
        small = "WRONG" if WINDOWS and not arm64 else "RIGHT"
        wanted = {"Large": "WRONG", "LargeWithReferences": "WRONG", "ThreeBytes": small, "Unaligned": small}
    lines.append(f"- each case, {title}: {cases}, {'as expected' if cases == wanted else f'EXPECTED {wanted}'}")
    if cases != wanted:
        bad.append(f"cases {title}")
result = f"RESULT: {'as expected' if not bad else f'NOT as expected: {bad}'}"
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print("\n".join([*lines, result]))
