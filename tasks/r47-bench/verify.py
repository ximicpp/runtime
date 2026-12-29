"""Starts bench/bench.py on a kept build: the direct calls, without the optimizer, without Control Flow Guard, without the hardware shadow stack"""
import argparse, pathlib, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
here, out, work = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.out).resolve() / a.phase, pathlib.Path(r"C:\b")
out.mkdir(parents=True, exist_ok=True)
shutil.copytree(here / "bench", work)
build = pathlib.Path(a.repo) / "artifacts/bin/coreclr/windows.x64.Release"
print("administrator:", subprocess.run(["net", "session"], capture_output=True).returncode == 0, flush=True)
runs = [f"new={build};InterpTieredCompilation=1", f"off={build};InterpTieredCompilation=0", f"nocfg={build};InterpTieredCompilation=1;CFG=off", f"nocet={build};InterpTieredCompilation=1;CET=off"]
lines, q = [], subprocess.Popen([sys.executable, "-u", str(work / "bench.py"), a.repo, *runs], cwd=work, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, encoding="utf-8", errors="replace")
for line in q.stdout:
    print(line, end="", flush=True)
    lines.append(line)
q.wait()
(out / "printed.txt").write_text("".join(lines), encoding="utf-8")
if (work / "bench-out").exists():
    shutil.copytree(work / "bench-out", out / "bench-out", dirs_exist_ok=True)
table = work / "bench-out/table.txt"
if table.exists():
    (out / "summary.md").write_text("```\n" + table.read_text(encoding="utf-8") + "```\n", encoding="utf-8")
print(f"RESULT: {'complete' if table.exists() and not q.returncode else 'NOT complete'}, exit code {q.returncode}")
sys.exit(bool(q.returncode))
