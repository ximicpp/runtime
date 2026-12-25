"""A fix of the first call to a method through a delegate, in the interpreter. Without it, the new parts of DynamicMethodReuse have to fail.
The Interop tests with P/Invokes run too, because a Checked build for Windows x64 checks the contracts of the changed code."""
import argparse, json, os, pathlib, re, subprocess, sys
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS = os.name == "nt"
core_root, tests, root = (pathlib.Path(x).resolve() for x in (a.core_root, a.tests, a.out))
out = root / a.phase
out.mkdir(parents=True)
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), CORE_LIBRARIES=str(core_root), DOTNET_DbgEnableMiniDump="0")
MODES = {"compiled": {}, "project": {"DOTNET_Interpreter": "DynamicMethodReuse:*"}, "InterpMode=1": {"DOTNET_InterpMode": "1"}, "InterpMode=3": {"DOTNET_InterpMode": "3"}}


def run(name, dll, mode, i=0):
    log = out / f"{name}-{mode.replace('=', '')}-{i}.log"
    with open(log, "wb") as f:
        try:
            code = subprocess.run([str(corerun), str(dll)], cwd=dll.parent, env={**base, **MODES[mode]}, stdout=f, stderr=subprocess.STDOUT, timeout=300).returncode
        except subprocess.TimeoutExpired:
            code = "timeout"
    lines = [l.strip() for l in log.read_text(errors="replace").splitlines() if l.strip()]
    first = next((l for l in lines if re.search(r"Assert failure|ASSERT FAILED|Consistency check|CONTRACT|Fatal error|Unhandled|Exception", l)), lines[0] if lines else "")
    if code == 100:
        log.unlink()
    shown = f"0x{code & 0xFFFFFFFF:08X}" if WINDOWS and isinstance(code, int) and code != 100 else str(code)
    contract = any("CONTRACT VIOLATION" in l.upper() for l in lines)
    return code == 100, shown, re.sub(r"[|\s]+", " ", first)[:200], contract


found = {}
for script in tests.rglob("*.cmd" if WINDOWS else "*.sh"):
    dll = script.with_suffix(".dll")
    if dll.exists() and core_root not in script.parents:
        found[str(dll.relative_to(tests).with_suffix("")).replace("\\", ".").replace("/", ".")] = dll
reuse = next(d for n, d in found.items() if n.endswith(".DynamicMethodReuse"))
interop = {n: d for n, d in sorted(found.items()) if n.startswith("Interop.")}
lines, bad, count = [f"## {a.phase}", "", "| DynamicMethodReuse | run | exit code | first line |", "|---|---|---|---|"], [], 0
for mode in MODES:
    results = [run("DynamicMethodReuse", reuse, mode, i) for i in range(1 if mode == "compiled" else 5)]
    lines += [f"| {mode} | {i + 1} | {r[1]} | {r[2]} |" for i, r in enumerate(results)]
    count += 1
    # A race, so without the fix some runs can pass. Only the mode of the project has to show it
    ok = not all(r[0] for r in results) if a.phase == "before" and mode == "project" else a.phase == "before" and mode != "compiled" or all(r[0] for r in results)
    print("ok  " if ok else "BAD ", "DynamicMethodReuse", mode, [r[1] for r in results], flush=True)
    if not ok:
        bad.append(f"DynamicMethodReuse {mode}")

with ThreadPoolExecutor(4) as pool:
    jobs = {(n, m): pool.submit(run, n, d, m) for n, d in interop.items() for m in ("compiled", "InterpMode=1")}
    results = {f"{n} {m}": j.result() for (n, m), j in jobs.items()}
(out / "interop.json").write_text(json.dumps(results, indent=1), encoding="utf-8")
earlier = root / "before/interop.json"
earlier = json.loads(earlier.read_text(encoding="utf-8")) if a.phase == "after" and earlier.exists() else {}
lines += ["", "| Interop test that fails | exit code | first line | without the fix |", "|---|---|---|---|"]
count += 1
if len(interop) < 10:
    bad.append(f"only {len(interop)} Interop tests")
for name, r in results.items():
    count += 1
    if not r[0]:
        lines.append(f"| {name} | {r[1]} | {r[2]} | {earlier.get(name, [None, ''])[1]} |")
        if a.phase == "after" and (earlier.get(name, [True])[0] or r[3] and not earlier[name][3]):
            print("BAD ", name, *r[1:3], flush=True)
            bad.append(name)
lines += ["", f"{len(interop)} Interop tests, each compiled and with InterpMode=1: {sum(r[0] for r in results.values())} of {len(results)} runs pass"]
print(lines[-1])
result = f"RESULT: all {count} checks {'as expected' if a.phase == 'before' else 'pass'}" if not bad else "RESULT: NOT as expected: " + ", ".join(bad[:20])
(out / "summary.md").write_text("\n".join([*lines, "", result, ""]), encoding="utf-8")
print(result)
