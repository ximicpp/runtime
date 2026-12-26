"""Runs async/async-versions with the JIT, as it is and with an entry point that leaves its try block with "leave" instead of "ret"."""
import argparse, os, pathlib, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS = os.name == "nt"
exe = ".exe" if WINDOWS else ""
repo, core_root, tests = pathlib.Path(a.repo), pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0")
original = next(f for f in tests.rglob("async-versions.dll") if "Core_Root" not in f.parts)

text = (repo / "src/tests/async/async-versions/async-versions.il").read_text(encoding="utf-8")
head, main = text.split(".entrypoint")
main = main.replace(".maxstack 1", ".maxstack 1\n        .locals init (int32 V_0)", 1)
for value in ("100", "101"):
    parts = main.split(f"ldc.i4.s {value}", 1)
    main = parts[0] + f"ldc.i4.s {value}\n            stloc.0\n            leave.s Done" + parts[1].split("ret", 1)[1]
end = main.rstrip().rsplit("}", 2)
main = end[0] + "    Done:\n        ldloc.0\n        ret\n    }\n}\n"
(out / "corrected.il").write_text(head + ".entrypoint" + main, encoding="utf-8")
corrected = original.parent / "corrected.dll"
ilasm = next(f for f in (repo / "artifacts/bin/coreclr").rglob("ilasm" + exe) if f.is_file())
r = subprocess.run([str(ilasm), "-quiet", "-exe", f"-output={corrected}", str(out / "corrected.il")], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
print(r.stdout[-1500:], "ilasm:", r.returncode, flush=True)

MODES = {"default": {}, "TieredCompilation=0": {"DOTNET_TieredCompilation": "0"}, "ReadyToRun=0": {"DOTNET_ReadyToRun": "0"}}
lines, found = ["| program | mode | exit code | exception |", "|---|---|---|---|"], {"original": set(), "corrected": set()}
for name, program in (("original", original), ("corrected", corrected)):
    for mode, env in MODES.items():
        for i in range(3):
            r = subprocess.run([str(core_root / ("corerun" + exe)), str(program)], cwd=program.parent, env={**base, **env}, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=300)
            note = "InvalidProgramException" if "InvalidProgramException" in r.stdout else r.stdout.strip()[:200].replace("\n", " ")
            found[name].add("pass" if r.returncode == 100 else "invalid program" if "InvalidProgramException" in r.stdout else "fail")
            (out / f"{name}-{mode.replace('=', '-')}-{i}.log").write_text(r.stdout, encoding="utf-8")
            lines.append(f"| {name} | {mode} | {hex(r.returncode & 0xffffffff)} | {note} |")
print(*lines, sep="\n")
(out / "summary.md").write_text("\n".join(lines) + "\n", encoding="utf-8")
print("RESULT: " + "; ".join(f"{name}: {', '.join(sorted(kinds))}" for name, kinds in found.items()))
