"""stepcheck.py with interpreted code before and after the change, compared with native code"""
import argparse, collections, hashlib, io, json, os, pathlib, platform, re, shutil, struct, subprocess, sys, tarfile, urllib.request, zipfile

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--no-shadow-stacks", action="store_true")
p.add_argument("--keep-cases", action="store_true", help="only the fixed cases, everything that both processes print is kept")
p.add_argument("--contracts", help="at the end, one program with the runtime without this patch: what does it print?")
a = p.parse_args()
WINDOWS, AFTER = os.name == "nt", a.phase == "after"
here, repo, root = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
product = repo / "artifacts/bin/coreclr" / root.parents[1].name
runtime = "coreclr.dll" if WINDOWS else "libcoreclr.so"
# The three files of the debugger's side have to come from one build
for name in ("coreclr", "clrinterpreter", "mscordbi", "mscordaccore"):
    name = f"{name}.dll" if WINDOWS else f"lib{name}.so"
    (root / name).unlink(missing_ok=True)
    shutil.copy2(product / name, root / name)
    print(name, (root / name).stat().st_size, hashlib.sha256((root / name).read_bytes()).hexdigest()[:16], flush=True)
image = (root / runtime).read_bytes()[:4096]
x86 = WINDOWS and struct.unpack_from("<H", image, struct.unpack_from("<I", image, 60)[0] + 4)[0] == 0x14C
print(platform.platform(), platform.machine(), "x86 runtime" if x86 else "", subprocess.run(["git", "log", "-1", "--format=%H"], cwd=repo, capture_output=True, text=True).stdout, flush=True)
work = pathlib.Path(r"C:\w89" if WINDOWS else "/home/runner/w89")
work.mkdir(exist_ok=True)
if WINDOWS:
    if a.no_shadow_stacks:
        subprocess.run(["pwsh", "-NoProfile", "-Command", "Set-ProcessMitigation -Name corerun.exe -Disable UserShadowStack"])
    print("SHADOW STACKS of corerun:", subprocess.run(["pwsh", "-NoProfile", "-Command", "(Get-ProcessMitigation -Name corerun.exe).UserShadowStack | Format-List UserShadowStack, OverrideUserShadowStack"], capture_output=True, text=True).stdout.split(), flush=True)
get = lambda url: urllib.request.urlopen(url, timeout=180).read()
# There is no netcoredbg for Windows on Arm64. The small debugger of another task takes its place, it can't show variables
small = x86 or WINDOWS and platform.machine().lower() == "arm64"
if small and not x86:
    shutil.copytree(here.parent / "step-out-fix3/stepdbg", here / "stepdbg", dirs_exist_ok=True)
    (here / "cases/cases.txt").write_text("")
if small:
    dotnet = work / "dotnet-x86"
    if not dotnet.exists():
        (work / "install.ps1").write_bytes(get("https://dot.net/v1/dotnet-install.ps1"))
        subprocess.run(["powershell", "-NoProfile", "-ExecutionPolicy", "ByPass", "-File", str(work / "install.ps1"), "-Architecture", "x86" if x86 else "arm64", "-Runtime", "dotnet", "-Version", "11.0.1", "-InstallDir", str(dotnet)], check=True)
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


def check(name, *more):
    """One run of all steps. The complete output and the logs of what is wrong stay"""
    target = work / name
    q = subprocess.Popen([sys.executable, "-u", str(here / "stepcheck.py"), "--root", str(root), *debugger, "--sdk", str(repo / ".dotnet"), "--work", str(target), *more], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    print(f"=== {name}", flush=True)
    lines = []
    for line in q.stdout:
        print(line, end="", flush=True)
        lines.append(line.rstrip())
    q.wait()
    text = "\n".join(lines) + "\n"
    (out / f"{name}.txt").write_text(text, encoding="utf-8")
    last = re.search(r"^(\d+) steps, (\d+) cases, (\d+) random sessions, (\d+) bad, (\d+) not tested", text, re.M)
    loaded = re.search(r"^interpreter loaded in (\d+) sessions", text, re.M)
    if name != "before" and re.search(r"^(FAULT 89|OTHER|NOT TESTED|BAD)", text, re.M):
        shutil.make_archive(str(out / f"work-{name}"), "zip", target)
    return {"bad": int(last[4]) if last else None, "not tested": int(last[5]) if last else None, "interpreter": int(loaded[1]) if loaded else 0, "BAD": len(re.findall(r"^BAD", text, re.M)), "steps": int(last[1]) if last else 0, "GenericCatch right": len(re.findall(r"^right +GenericCatch .*exit code 100, 75 checks right", text, re.M))}


def difference(x, y):
    text = subprocess.run([sys.executable, str(here / "stepcheck.py"), "--diff", str(work / x), str(work / y)], capture_output=True, text=True, errors="replace").stdout
    print(f"=== DIFF {x} {y}", text, sep="\n", flush=True)
    (out / f"diff-{y}.txt").write_text(text, encoding="utf-8")
    if y == "after":
        # The random sessions that also differ on Linux x64, their reasons are known
        now, known = set(re.findall(r"^DIFFERENT \S*/random-[^,]*", text, re.M)), set((here / "random-expected.txt").read_text().split("\n")) - {""}
        print("random sessions that differ only here:", sorted(now - known), "only on Linux x64:", sorted(known - now), flush=True)
    return {"cases": len(re.findall(r"^DIFFERENT \S+/case-", text, re.M)), "random": len(re.findall(r"^DIFFERENT \S+/random-", text, re.M))}


if a.keep_cases:
    # A copy of the script that keeps what the program and the debugger print, only with the fixed cases
    kit = work / f"cases-{a.phase}"
    shutil.copytree(here, kit)
    for part in ("programs", "random", "run"):
        for f in (kit / part).iterdir():
            f.unlink()
    text = (kit / "stepcheck.py").read_text(encoding="utf-8")
    for old, new in (("stderr=subprocess.DEVNULL, env=", 'stderr=open(str(log) + ".debugger.txt", "wb"), env='), ("        for l in q.stdout:\n", '        for l in q.stdout:\n            open(d / f"{label}.program.txt", "ab").write(l)\n')):
        if text.count(old) != 1:
            sys.exit(f"RESULT: NOT as expected, the script has changed: {old}")
        text = text.replace(old, new)
    (kit / "stepcheck.py").write_text(text, encoding="utf-8")
    for name, more in (("native", []), ("interpreted", ["--interpreter"])):
        for turn in (1, 2):
            target = work / f"kept-{a.phase}-{name}-{turn}"
            r = subprocess.run([sys.executable, "-u", str(kit / "stepcheck.py"), "--root", str(root), *debugger, "--sdk", str(repo / ".dotnet"), "--work", str(target), "--seeds", "", *more], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
            print(f"=== {name} {turn}", r.stdout[-3000:], sep="\n", flush=True)
            for f in sorted(target.rglob("*")):
                if f.is_file() and f.name.startswith("case-"):
                    place = out / f"{name}-{turn}" / f.parent.name
                    place.mkdir(parents=True, exist_ok=True)
                    shutil.copy2(f, place / f.name)
        for f in sorted((out / f"{name}-1").glob("GenericFilterAndGC-plain/case-1[79]-*")):
            print(f"=== {name} {f.name}", f.read_text(errors="replace")[-3500:], sep="\n", flush=True)
    result = "RESULT: kept"
    (out / "summary.md").write_text(result + "\n", encoding="utf-8")
    print(result)
    sys.exit()
if not AFTER:
    before = check("before", "--interpreter")
    result = f"RESULT: {'the faults are there' if before['bad'] and not before['not tested'] and before['interpreter'] and before['steps'] >= (150 if small else 183) else 'NOT as expected'}, {before}"
else:
    native = check("native")
    after = check("after", "--interpreter")
    x, y = difference("native", "after"), difference("native", "before")
    good = native["bad"] == 0 and native["not tested"] == 0 and after["bad"] == 0 and after["not tested"] == 0 and after["interpreter"] and native["steps"] >= (150 if small else 183) and after["steps"] == native["steps"] and after["GenericCatch right"] == 4 and x["cases"] == 0 and (y["cases"] or small)
    result = f"RESULT: {'the faults are gone' if good else 'NOT as expected'}, native {native}, interpreted {after}, different from native code after {x}, before {y}"
if AFTER and a.contracts:
    subprocess.run(["git", "apply", "-R", str(here.parent / a.contracts)], cwd=repo, check=True)
    made = subprocess.run([*(["cmd", "/d", "/c", str(repo / "build.cmd")] if WINDOWS else [str(repo / "build.sh")]), "-s", "clr.native", "-rc", root.parents[1].name.split(".")[2], "-lc", "Release", "-arch", root.parents[1].name.split(".")[1]], cwd=repo, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    print("WITHOUT the contracts patch: build", made.returncode, made.stdout[-600:], flush=True)
    for name in ("coreclr", "clrinterpreter", "mscordbi", "mscordaccore"):
        name = f"{name}.dll" if WINDOWS else f"lib{name}.so"
        (root / name).unlink(missing_ok=True)
        shutil.copy2(product / name, root / name)
    # A copy of the script that keeps what the program and the debugger print
    kit = work / "kit"
    shutil.copytree(here, kit)
    for f in (kit / "programs").iterdir():
        if f.stem != "Handlers":
            f.unlink()
    for f in (kit / "run").iterdir():
        f.unlink()
    (kit / "cases/cases.txt").write_text("")
    text = (kit / "stepcheck.py").read_text(encoding="utf-8")
    for old, new in (("stderr=subprocess.DEVNULL, env=", 'stderr=open(str(log) + ".debugger.txt", "wb"), env='), ("        for l in q.stdout:\n", '        for l in q.stdout:\n            open(d / f"{label}.program.txt", "ab").write(l)\n')):
        if text.count(old) != 1:
            print("the script has changed:", old)
        text = text.replace(old, new)
    (kit / "stepcheck.py").write_text(text, encoding="utf-8")
    r = subprocess.run([sys.executable, "-u", str(kit / "stepcheck.py"), "--root", str(root), *debugger, "--sdk", str(repo / ".dotnet"), "--work", str(work / "proof"), "--interpreter", "--steps", "next", "--seeds", ""], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    print("=== WITHOUT the contracts patch", r.stdout[:3000], sep="\n", flush=True)
    for f in sorted([*(work / "proof").rglob("*.debugger.txt"), *(work / "proof").rglob("*.program.txt")]):
        lines = [l for l in f.read_text(errors="replace").splitlines() if l.strip() and not l.startswith(("READY", "INTERPRETER"))]
        if lines:
            print(f"=== PRINTED by {f.name}", "\n".join(lines)[:8000], "=== END", sep="\n", flush=True)
            break
    shutil.make_archive(str(out / "work-without-contracts-patch"), "zip", work / "proof")
(out / "summary.md").write_text(result + "\n", encoding="utf-8")
print(result)
sys.exit("NOT" in result)
