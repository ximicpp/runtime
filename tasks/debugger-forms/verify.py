"""Steps in interpreted code on Windows in three forms: shadow stacks as they are, without them, and without them but with DOTNET_OutOfProcessSetContext=1.
Everything that the program and the debugger print is kept"""
import argparse, collections, hashlib, io, json, os, pathlib, platform, re, shutil, struct, subprocess, sys, tarfile, urllib.request, zipfile

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--no-shadow-stacks", action="store_true")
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


# A copy of the script that gives both processes the same extra variables and keeps what they print
kit = work / "kit"
shutil.copytree(here.parent / "debugger-interp2", kit)
for f in (kit / "programs").iterdir():
    if f.stem not in ("Handlers", "StepOut"):
        f.unlink()
for name in ("run", "cases"):
    shutil.rmtree(kit / name)
script = kit / "stepcheck.py"
text = script.read_text(encoding="utf-8")


def change(old, new):
    global text
    if text.count(old) != 1:
        sys.exit(f"RESULT: the script has changed: {old[:80]}")
    text = text.replace(old, new)


change('stderr=subprocess.DEVNULL, env={**CLEAN, "DOTNET_NoGuiOnAssert": "1"})', 'stderr=open(str(log) + ".debugger.txt", "wb"), env={**CLEAN, **EXTRA, "DOTNET_NoGuiOnAssert": "1"})')
change('env = {**CLEAN, "DOTNET_DbgEnableMiniDump": "0", "DOTNET_NoGuiOnAssert": "1"}\n', 'env = {**CLEAN, **EXTRA, "DOTNET_DbgEnableMiniDump": "0", "DOTNET_NoGuiOnAssert": "1"}\n')
change('        for l in q.stdout:\n', '        for l in q.stdout:\n            open(d / f"{label}.program.txt", "ab").write(l)\n')
start = text.index("CLEAN = {")
text = text[:start] + 'EXTRA = json.loads(os.environ.get("STEP_EXTRA", "{}"))\n' + text[start:]
script.write_text(text, encoding="utf-8")
table = {}
for form, shadow, extra in (("1 as it is", True, {}), ("2 without shadow stacks", False, {}), ("3 without shadow stacks, OutOfProcessSetContext=1", False, {"DOTNET_OutOfProcessSetContext": "1"})):
    if not shadow:
        subprocess.run(["pwsh", "-NoProfile", "-Command", "Set-ProcessMitigation -Name corerun.exe -Disable UserShadowStack"])
    print(f"=== FORM {form}", subprocess.run(["pwsh", "-NoProfile", "-Command", "(Get-ProcessMitigation -Name corerun.exe).UserShadowStack | Format-List UserShadowStack, OverrideUserShadowStack"], capture_output=True, text=True).stdout.split(), flush=True)
    target = work / f"form{form[0]}"
    r = subprocess.run([sys.executable, "-u", str(script), "--root", str(root), *debugger, "--sdk", str(repo / ".dotnet"), "--work", str(target), "--interpreter", "--steps", "next,stepIn", "--seeds", ""], env={**os.environ, "STEP_EXTRA": json.dumps(extra)}, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    print(r.stdout, flush=True)
    table[form] = dict(collections.Counter(m[1] for m in re.finditer(r"^(right|FAULT 89|OTHER|NOT TESTED|BAD)", r.stdout, re.M)))
    shown = collections.Counter()
    for f in sorted([*target.rglob("*.debugger.txt"), *target.rglob("*.program.txt")]):
        lines = [l for l in f.read_text(errors="replace").splitlines() if l.strip() and not l.startswith(("READY", "INTERPRETER"))]
        key = re.sub(r"0x[0-9a-fA-F]+|\d+", "N", "\n".join(lines[:12]))
        shown[key] += 1
        if lines and shown[key] == 1:
            print(f"=== PRINTED by {f.relative_to(target)}", "\n".join(lines)[:6000], "=== END", sep="\n", flush=True)
    shutil.make_archive(str(out / f"work-form{form[0]}"), "zip", target)
result = f"RESULT: {table}"
(out / "summary.md").write_text(result + "\n", encoding="utf-8")
print(result)
