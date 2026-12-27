"""released.py REPO RESULTS: stepcheck.py with each released .NET of this machine and netcoredbg. Is the fault on Windows, too?"""
import hashlib, pathlib, re, subprocess, sys, urllib.request, zipfile

results = pathlib.Path(sys.argv[2])
out = results / "after"
out.mkdir(parents=True, exist_ok=True)
work = pathlib.Path(r"C:\stepout")
work.mkdir()
here = pathlib.Path(__file__).resolve().parent
url, digest = "https://github.com/Samsung/netcoredbg/releases/download/3.2.0-1092/netcoredbg-win64.zip", "3c410a45fa502415203a94fcb88654af65bf8e3dac158a5527a722e7a6b9274a"
data = urllib.request.urlopen(url, timeout=120).read()
if hashlib.sha256(data).hexdigest() != digest:
    sys.exit("RESULT: another netcoredbg than expected")
(work / "netcoredbg.zip").write_bytes(data)
zipfile.ZipFile(work / "netcoredbg.zip").extractall(work / "netcoredbg")
debugger = next((work / "netcoredbg").rglob("netcoredbg.exe"))
print(subprocess.run([str(debugger), "--version"], capture_output=True, text=True).stdout)
print(subprocess.run(["cmd", "/c", "ver"], capture_output=True, text=True).stdout, sys.getwindowsversion())
dotnet = pathlib.Path(r"C:\Program Files\dotnet")
versions = {}
for f in (dotnet / "shared/Microsoft.NETCore.App").iterdir():
    if re.fullmatch(r"[\d.]+", f.name):
        versions[int(f.name.split(".")[0])] = max(versions.get(int(f.name.split(".")[0]), f), f, key=lambda x: [int(n) for n in x.name.split(".")])
# The newest one is not on the machine
script = work / "dotnet-install.ps1"
script.write_bytes(urllib.request.urlopen("https://dot.net/v1/dotnet-install.ps1", timeout=120).read())
subprocess.run(["powershell", "-NoProfile", "-ExecutionPolicy", "ByPass", "-File", str(script), "-Channel", "11.0", "-Runtime", "dotnet", "-InstallDir", str(work / "dotnet11")])
for f in (work / "dotnet11/shared/Microsoft.NETCore.App").glob("11.*"):
    versions[11] = f
# The SDKs of the machine were deleted for more space. Only the compiler comes from this one
subprocess.run(["powershell", "-NoProfile", "-ExecutionPolicy", "ByPass", "-File", str(script), "-Channel", "10.0", "-InstallDir", str(work / "sdk")], check=True)
lines, tested = [], 0
for major, framework in sorted(versions.items()):
    command = [sys.executable, "-u", str(here / "stepcheck.py"), "--framework", str(framework), "--netcoredbg", str(debugger), "--sdk", str(work / "sdk"), "--work", str(work / f"work-{major}"), "--seeds", "", "--jobs", "1"]
    text = subprocess.run(command, capture_output=True, text=True, errors="replace")
    print(f"== .NET {framework.name}, exit code {text.returncode}", text.stdout, text.stderr[-1500:], sep="\n", flush=True)
    lines += [f"## .NET {framework.name}", "", "```", text.stdout.strip(), "```", ""]
    counts = {k: len(re.findall(rf"^{k}", text.stdout, re.M)) for k in ("FAULT 89", "right", "NOT TESTED")}
    lines += [f"{counts}", ""]
    tested += counts["FAULT 89"] + counts["right"]
(out / "summary.md").write_text("\n".join(lines), encoding="utf-8")
result = "RESULT: " + "; ".join(f"{f.name}: {len(re.findall('^FAULT 89', (out / 'summary.md').read_text(encoding='utf-8').split('## .NET ' + f.name)[1].split('## .NET')[0], re.M))} with the fault, {len(re.findall('^right', (out / 'summary.md').read_text(encoding='utf-8').split('## .NET ' + f.name)[1].split('## .NET')[0], re.M))} right" for _, f in sorted(versions.items()))
if not tested:
    result = "Nothing was tested"
print(result)
(results / "after.txt").write_text(result)
