"""programs/run.py on two builds, main and all three fixes. --same: only the build with the fixes is there, it stands for both, so each run is made twice"""
import argparse, hashlib, os, pathlib, platform, re, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--same", action="store_true")
p.add_argument("--groups", default="fixed,filters,handlers,exceptions")
p.add_argument("--minutes", default="30")
a = p.parse_args()
here, root = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.core_root).resolve()
kept = pathlib.Path(r"C:\main-root") if os.name == "nt" else pathlib.Path(a.repo).resolve().parent / "main-root"
library = "coreclr.dll" if os.name == "nt" else "libcoreclr.dylib" if sys.platform == "darwin" else "libcoreclr.so"
digest = lambda folder: hashlib.sha256((folder / library).read_bytes()).hexdigest()[:16]
if a.phase == "before":
    shutil.copytree(root, kept, symlinks=True)
    print(f"RESULT: main is kept, {library} {digest(kept)}")
    sys.exit()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
main = root if a.same else kept
if not a.same and digest(main) == digest(root):
    sys.exit("RESULT: NOT as expected, both runtimes are equal")
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", f"main {digest(main)}, all {digest(root)}", flush=True)
command = [sys.executable, "-u", str(here / "programs/run.py"), "-j", str(os.cpu_count()), "-b", a.minutes, "-g", a.groups, "-o", str(out / "out"), "--repo", a.repo, f"main={main}", f"all={root}"]
lines, q = [], subprocess.Popen(command, cwd=out, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
for line in q.stdout:
    print(line, end="", flush=True)
    lines.append(line.rstrip())
q.wait()
failed = [l.split()[4:6] for l in lines if l.startswith("WRONG WITH THE FIXES")]
for program, setting in failed[:12]:
    print(f"=== {program}.all.{setting}", (out / "out" / f"{program}.all.{setting}.txt").read_text(encoding="utf-8", errors="replace")[-5000:], "=== END", sep="\n", flush=True)
shutil.rmtree(out / "out/bin", ignore_errors=True)
rows = [re.match(r"(\w+)\s+((?:jit|i1|i3)\S*)\s+(\d+)\s+(\d+)\s+(\d+)\s+(\d+)\s+(\S+)", l) for l in lines]
rows = [m.groups() for m in rows if m]
proof = a.same or any(s.startswith("i") and int(w) for _, s, _, w, *_ in rows) or a.groups == "fixed"
good = q.returncode == 0 and rows and proof
result = f"RESULT: {'all right' if good else 'NOT as expected'}, exit code {q.returncode}, {len(rows)} rows, {len(failed)} wrong with the fixes, {'the same build twice' if a.same else 'wrong on main: ' + str(sum(int(r[3]) for r in rows))}, {lines[-1] if lines else ''}"
(out / "summary.md").write_text("\n".join(["```", *(l for l in lines if l.strip() and not l.startswith("...")), "```", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(not good)
