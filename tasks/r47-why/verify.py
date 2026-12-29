"""Starts why/why.py from a Visual Studio x64 command prompt on a kept build and keeps everything that it writes"""
import argparse, os, pathlib, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
here, out = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
build = pathlib.Path(a.repo) / "artifacts/bin/coreclr/windows.x64.Release"
for folder in (build, pathlib.Path(a.core_root)):  # dumpbin finds the names only with the pdb beside the library
    shutil.copy2(build / "PDB/coreclr.pdb", folder / "coreclr.pdb")
vswhere = r"C:\Program Files (x86)\Microsoft Visual Studio\Installer\vswhere.exe"
studio = subprocess.run([vswhere, "-latest", "-products", "*", "-requires", "Microsoft.VisualStudio.Component.VC.Tools.x86.x64", "-property", "installationPath"], capture_output=True, text=True).stdout.strip()
start = here / "start.cmd"
start.write_text(f'@echo off\ncall "{studio}\\VC\\Auxiliary\\Build\\vcvars64.bat"\nnet session >nul 2>&1 && echo ADMINISTRATOR || echo NOT AN ADMINISTRATOR\n"{sys.executable}" -u "{here / "why/why.py"}" {a.repo}\n', encoding="utf-8")
lines, q = [], subprocess.Popen(["cmd", "/d", "/c", str(start)], cwd=here, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
for line in q.stdout:
    print(line, end="", flush=True)
    lines.append(line)
q.wait()
(out / "printed.txt").write_text("".join(lines), encoding="utf-8")
if (here / "why/out").exists():
    shutil.copytree(here / "why/out", out / "out", dirs_exist_ok=True)
done = any(l.startswith("DONE") for l in lines)
print(f"RESULT: {'complete' if done and not q.returncode else 'NOT complete'}, exit code {q.returncode}, {sum(l.startswith(('FAILED', 'exit 0x')) for l in lines)} parts failed")
sys.exit(not done)
