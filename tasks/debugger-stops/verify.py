"""Where a debugger stops: with the JIT as the only compiler of the interpreter, and with the native JIT"""
import argparse, hashlib, pathlib, platform, re, shutil, subprocess, sys, tarfile, urllib.request, zipfile

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument("--" + name, required=True)
p.add_argument("--seeds", default="1,2,3")
a = p.parse_args()
here, repo, out = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo), pathlib.Path(a.out) / a.phase
out.mkdir(parents=True, exist_ok=True)
FILES = {("Windows", "AMD64"): ("netcoredbg-win64.zip", "3c410a45fa502415203a94fcb88654af65bf8e3dac158a5527a722e7a6b9274a"),
         ("Linux", "aarch64"): ("netcoredbg-linux-arm64.tar.gz", "065ff49badec8a695dbea2de6ab6a330c774a191e426a217ab8cc05250627ccb"),
         ("Linux", "x86_64"): ("netcoredbg-linux-amd64.tar.gz", "080eb3b2d2152465f599d3b33d1ee6e747794e11cc0a3773ec689f5e5f2c5afa")}


def result(text):
    print("RESULT:", text)
    sys.exit(not text.startswith("all"))


name, digest = FILES[platform.system(), platform.machine()]
data = urllib.request.urlopen("https://github.com/Samsung/netcoredbg/releases/download/3.2.0-1092/" + name, timeout=120).read()
if hashlib.sha256(data).hexdigest() != digest:
    result(f"{name} is another file than expected")
folder = repo / "artifacts/netcoredbg"
folder.mkdir(parents=True, exist_ok=True)
(folder / name).write_bytes(data)
if name.endswith(".zip"):
    zipfile.ZipFile(folder / name).extractall(folder)
else:
    tarfile.open(folder / name).extractall(folder, filter="data")
debugger = next(f for f in folder.rglob("netcoredbg*") if f.is_file() and f.suffix in ("", ".exe"))

# The libraries of the interpreter and of the debugger come from the same build
root = pathlib.Path(a.core_root)
products = next((repo / "artifacts/bin/coreclr").glob("*.*.*/*clrjit_universal_interp_*")).parent
for f in products.iterdir():
    if re.fullmatch(r"(lib)?(coreclr|clrjit|clrinterpreter|clrjit_universal_interp_\w+|mscordbi|mscordaccore)\.(dll|so)", f.name):
        (root / f.name).unlink(missing_ok=True)
        shutil.copy2(f, root / f.name)
        print(f.name, hashlib.sha256(f.read_bytes()).hexdigest())
work = out / "sessions"
command = [sys.executable, "-u", str(here / "dbgpure.py"), "--root", str(root), "--netcoredbg", str(debugger), "--sdk", str(repo / ".dotnet"), "--seeds", a.seeds, "--jobs", "2", "--work", str(work)]
work.mkdir()
process = subprocess.Popen(command, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, encoding="utf-8", errors="replace")
lines = []
for line in process.stdout:
    print(line, end="", flush=True)
    lines.append(line.strip())
code = process.wait()
(out / "sessions.txt").write_text("\n".join(lines), encoding="utf-8")
for f in work.rglob("*.dll"):
    f.unlink()
last = next((l for l in reversed(lines) if re.match(r"\d+ sessions,", l)), None)
if not last:
    result(f"the comparison did not end, exit code {code}")
counts = {k: sum(l.startswith(k + " ") for l in lines) for k in ("same", "same places", "DIFFERENT", "BAD", "JIT FAILS", "JIT TOO", "NOT TESTED")}
counts["same"] -= counts["same places"]
result(("all stops are the same" if code == 0 else "not the same") + f": {last}, {counts}")
