"""dbgpure.py with this build: the stops in interpreted code have to be those of the native JIT"""
import argparse, collections, hashlib, io, json, os, pathlib, platform, re, shutil, struct, subprocess, sys, tarfile, urllib.request, zipfile

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS, AFTER = os.name == "nt", a.phase == "after"
here, repo, root = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
product = repo / "artifacts/bin/coreclr" / root.parents[1].name
runtime = "coreclr.dll" if WINDOWS else "libcoreclr.so"
# The three files of the debugger's side have to come from one build
for name in ("coreclr", "mscordbi", "mscordaccore"):
    name = f"{name}.dll" if WINDOWS else f"lib{name}.so"
    (root / name).unlink(missing_ok=True)
    shutil.copy2(product / name, root / name)
    print(name, (root / name).stat().st_size, hashlib.sha256((root / name).read_bytes()).hexdigest()[:16], flush=True)
image = (root / runtime).read_bytes()[:4096]
x86 = WINDOWS and struct.unpack_from("<H", image, struct.unpack_from("<I", image, 60)[0] + 4)[0] == 0x14C
print(platform.platform(), platform.machine(), "x86 runtime" if x86 else "", subprocess.run(["git", "log", "-1", "--format=%H"], cwd=repo, capture_output=True, text=True).stdout, flush=True)
work = pathlib.Path(r"C:\w89" if WINDOWS else "/home/runner/w89")
(work / "pure").mkdir(parents=True, exist_ok=True)
get = lambda url: urllib.request.urlopen(url, timeout=180).read()
if x86:
    dotnet = work / "dotnet-x86"
    if not dotnet.exists():
        (work / "install.ps1").write_bytes(get("https://dot.net/v1/dotnet-install.ps1"))
        subprocess.run(["powershell", "-NoProfile", "-ExecutionPolicy", "ByPass", "-File", str(work / "install.ps1"), "-Architecture", "x86", "-Runtime", "dotnet", "-Version", "11.0.1", "-InstallDir", str(dotnet)], check=True)
    debugger = ["--stepdbg", str(dotnet)]
else:
    file, digest = ("netcoredbg-win64.zip", "3c410a45fa502415203a94fcb88654af65bf8e3dac158a5527a722e7a6b9274a") if WINDOWS else \
                   ("netcoredbg-linux-arm64.tar.gz", "065ff49badec8a695dbea2de6ab6a330c774a191e426a217ab8cc05250627ccb") if platform.machine() == "aarch64" else \
                   ("netcoredbg-linux-amd64.tar.gz", "080eb3b2d2152465f599d3b33d1ee6e747794e11cc0a3773ec689f5e5f2c5afa")
    folder = work / "netcoredbg"
    if not folder.exists():
        data = get(f"https://github.com/Samsung/netcoredbg/releases/download/3.2.0-1092/{file}")
        if hashlib.sha256(data).hexdigest() != digest:
            sys.exit("RESULT: another netcoredbg than expected")
        if WINDOWS:
            zipfile.ZipFile(io.BytesIO(data)).extractall(folder)
        else:
            tarfile.open(fileobj=io.BytesIO(data)).extractall(folder, filter="data")
    debugger = ["--netcoredbg", str(next(f for f in folder.rglob("netcoredbg.exe" if WINDOWS else "netcoredbg") if f.is_file()))]

sys.path.insert(0, str(here.parent))
from evidence import Evidence, without_secrets
import time

evidence, began = Evidence(out, [product, product / "PDB", root, root / "PDB"], dumps=2), time.time()
os.environ.update({"DOTNET_DbgEnableMiniDump": "0"})
for name in set(os.environ) - set(without_secrets(dict(os.environ))):  # a dump contains them
    del os.environ[name]
lines, ends = [], []
for title, more in (("stops", ["--seeds", "1,2"]), ("values", ["--seeds", "1", "--values"])):
    print(f"##### {title}", flush=True)
    part = []
    q = subprocess.Popen([sys.executable, "-u", str(here / "dbgpure.py"), "--root", str(root), *debugger, "--sdk", str(repo / ".dotnet"), *more, "--jobs", "2", "--work", str(work / "pure" / title)], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    for line in q.stdout:
        print(line, end="", flush=True)
        part.append(line.rstrip())
    ends.append(q.wait())
    (out / f"dbgpure-{title}.txt").write_text("\n".join(part) + "\n", encoding="utf-8")
    lines.append(f"{title}: exit code {ends[-1]}, {part[-1] if part else 'no output'}")
lines.append("; ".join(lines))
code = max(abs(e) for e in ends)
if code:
    shutil.make_archive(str(out / "work"), "zip", work / "pure")
if code:
    evidence.crash("the program that is debugged", began, wait=10)
result = f"RESULT: {'all sessions stop where the native JIT does' if code == 0 else 'NOT as expected'}, exit code {code}, {lines[-1] if lines else 'no output'}"
(out / "summary.md").write_text(result + "\n", encoding="utf-8")
print(result)
sys.exit(code != 0)
