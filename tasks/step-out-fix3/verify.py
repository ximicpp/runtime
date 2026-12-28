"""stepcheck.py with this build: every step from the marked lines and random steps, before and after the change"""
import argparse, collections, hashlib, io, json, os, pathlib, platform, re, shutil, struct, subprocess, sys, tarfile, urllib.request, zipfile

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--only-new", action="store_true", help="only StackPointerMoves, no random sessions")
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
work.mkdir(exist_ok=True)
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
target = work / a.phase
# One precompiled program needs a crossgen2 that runs here. For the x86 runtime it can be the x64 one of the same sources
compilers = [f for f in (root / "crossgen2" / ("crossgen2.exe" if WINDOWS else "crossgen2"), *sorted((repo / "artifacts/bin").rglob("crossgen2.exe" if WINDOWS else "crossgen2"))) if f.is_file()]
compiler = next((f for f in compilers if subprocess.run([str(f), "--version"], capture_output=True).returncode == 0), None)
print("crossgen2:", compiler, "of", len(compilers), flush=True)
q = subprocess.Popen([sys.executable, "-u", str(here / "stepcheck.py"), "--root", str(root), *debugger, "--sdk", str(repo / ".dotnet"), "--work", str(target), *(["--crossgen2", str(compiler)] if compiler else []), *(["--only", "StackPointerMoves", "--seeds", ""] if a.only_new else [])], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
lines = []
for line in q.stdout:
    print(line, end="", flush=True)
    lines.append(line.rstrip())
q.wait()
text = "\n".join(lines) + "\n"
(out / "stepcheck.txt").write_text(text, encoding="utf-8")
counts = collections.Counter(m[1] for m in re.finditer(r"^(FAULT 89|right|OTHER|NOT TESTED|BAD|done)\b", text, re.M))
# The logs of every stop that isn't right
for m in re.finditer(r"^(OTHER|NOT TESTED|BAD) +(\S+?),? (?:breakpoint in line (\d+), (\w+)|(\w+) seed (\d+))", text, re.M):
    label = f"{m[4]}-{m[3]}" if m[3] else f"random-{m[5]}-{m[6]}"
    for f in (target / m[2]).glob(f"{label}.*"):
        (out / "logs" / m[2]).mkdir(parents=True, exist_ok=True)
        shutil.copy2(f, out / "logs" / m[2] / f.name)
for run in (target,):
    for f in run.glob("*/random-*.trace"):
        (out / "traces" / run.name / f.parent.name).mkdir(parents=True, exist_ok=True)
        shutil.copy2(f, out / "traces" / run.name / f.parent.name / f.name)
wrong = counts["OTHER"] + counts["NOT TESTED"] + counts["BAD"]
total = sum(counts[k] for k in ("FAULT 89", "right", "OTHER", "NOT TESTED")) + len(re.findall(r"^BAD +\S+ breakpoint", text, re.M))
frames = re.findall(r".*Exception handlers without a frame.*", text)
new = [l for l in lines if "StackPointerMoves" in l]
precompiled = [l for l in new if "precompiled" in l]
print(f"StackPointerMoves: {len(new)} steps, {len(precompiled)} of them precompiled, {sum(not l.startswith('right') for l in new)} not right", *frames, sep="\n", flush=True)
enough = "NO TEST" not in text and len(precompiled) >= 12 and (counts["right"] + counts["FAULT 89"] + counts["OTHER"] >= (36 if a.only_new else 192)) and (a.only_new or counts["done"] == 42) and not counts["NOT TESTED"]
if AFTER:
    others, last = [], "no random sessions"
    if not a.only_new:
        diff = subprocess.run([sys.executable, str(here / "stepcheck.py"), "--diff", str(work / "before"), str(target)], capture_output=True, text=True, errors="replace").stdout
        print("DIFF", diff, sep="\n", flush=True)
        (out / "diff.txt").write_text(diff, encoding="utf-8")
        # Two programs may differ: one has a race of its own, the other one shows the fix
        others = [l for l in diff.splitlines() if l.startswith("DIFFERENT") and not re.search("ReadAndChangeVariables|ExceptionsWhileStepping", l)]
        last = diff.strip().splitlines()[-1] if diff.strip() else "no diff"
        enough = enough and bool(re.search(r"^42 sessions", diff, re.M))
    good = enough and not wrong and not counts["FAULT 89"] and not others
    result = f"RESULT: {'the fault is gone' if good else 'NOT as expected'}, {dict(counts)}, {last}, unexplained {others}"
else:
    good = enough and not counts["BAD"]
    result = f"RESULT: {'before' if good else 'NOT a complete test'}, {dict(counts)}, new program {sum(not l.startswith('right') for l in new)} of {len(new)} wrong"
(out / "summary.md").write_text("```\n" + "\n".join(l for l in lines if not l.startswith(("right", "done"))) + "\n```\n\n" + result + "\n", encoding="utf-8")
print(result)
sys.exit(not good)
