"""Runs the tests of two fixes of the interpreter. Without the fixes, both have to fail when their methods are interpreted, and only then."""
import argparse, os, pathlib, re, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS = os.name == "nt"
core_root, tests, out = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve(), pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True)
corerun = core_root / ("corerun.exe" if WINDOWS else "corerun")
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), CORE_LIBRARIES=str(core_root), DOTNET_DbgEnableMiniDump="0")
TESTS = {"TailCallToPInvoke": "UnmanagedCallersOnly method from managed code", "DynamicMethodReuse": ""}
rows = []
for name, message in TESTS.items():
    dll = next(f for f in tests.rglob(f"{name}.dll") if "Core_Root" not in f.parts and "obj" not in f.parts)
    for mode, env in {"compiled": {}, "interpreted": {"DOTNET_Interpreter": f"{name}:*"}}.items():
        for i in range(3 if env else 1):
            log = out / f"{name}-{mode}-{i}.log"
            with open(log, "wb") as f:
                try:
                    code = subprocess.run([str(corerun), str(dll)], cwd=out, env={**base, **env}, stdout=f, stderr=subprocess.STDOUT, timeout=300).returncode
                except subprocess.TimeoutExpired:
                    code = "timeout"
            text = log.read_text(errors="replace")
            broken = a.phase == "before" and mode == "interpreted"
            ok = code != 100 and code != "timeout" and message in text if broken else code == 100
            first = next((l.strip() for l in text.splitlines() if l.strip()), "")
            shown = f"0x{code & 0xFFFFFFFF:08X}" if WINDOWS and isinstance(code, int) and code != 100 else str(code)
            rows.append((f"{name} {mode} {i + 1}", ok, "fails" if broken else "passes", shown, re.sub(r"[|\s]+", " ", first)[:200]))
            print("ok  " if ok else "BAD ", *rows[-1][0::1], flush=True)
bad = [r[0] for r in rows if not r[1]]
result = f"RESULT: all {len(rows)} checks {'as expected' if a.phase == 'before' else 'pass'}" if not bad else "RESULT: NOT as expected: " + ", ".join(bad)
(out / "summary.md").write_text("\n".join([f"## {a.phase}", "", "| check | as expected | expected | exit code | first line |", "|---|---|---|---|---|", *("| " + " | ".join(map(str, r)) + " |" for r in rows), "", result, ""]), encoding="utf-8")
print(result)
