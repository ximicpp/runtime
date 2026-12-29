"""run.py REPO RESULTS VERSION: Program.cs as it is, published with the released SDK and started once, with exactly the runtime 9.0.8. While it runs, the
loaded coreclr.dll of its processes is read"""
import collections, os, pathlib, platform, re, shutil, subprocess, sys, threading, time, urllib.request

results, version = pathlib.Path(sys.argv[2]).resolve(), sys.argv[3]
out, work = results / "after", pathlib.Path(r"C:\w")
out.mkdir(parents=True, exist_ok=True)
(work / "app").mkdir(parents=True)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(DOTNET_ROOT=str(work / "dotnet"), DOTNET_NOLOGO="1", DOTNET_CLI_TELEMETRY_OPTOUT="1", PATH=str(work / "dotnet") + os.pathsep + os.environ["PATH"])
texts = [f"{platform.platform()}, {platform.processor()}, {os.cpu_count()} processors"]


def run(*command, limit=3600):
    print(">", *command, flush=True)
    r = subprocess.run([str(c) for c in command], cwd=work / "app", env=clean, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=limit)
    print(r.stdout, f"exit code {r.returncode}", flush=True)
    return r.stdout


(work / "install.ps1").write_bytes(urllib.request.urlopen("https://dot.net/v1/dotnet-install.ps1", timeout=180).read())
run("powershell", "-NoProfile", "-ExecutionPolicy", "ByPass", "-File", work / "install.ps1", "-Version", "9.0.304", "-InstallDir", work / "dotnet")  # the SDK with this runtime
shared = work / "dotnet/shared/Microsoft.NETCore.App"
shutil.copy2(pathlib.Path(__file__).resolve().parent / "Program.cs", work / "app/Program.cs")
(work / "app/app.csproj").write_text(f"""<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net{version}</TargetFramework>
    <Nullable>enable</Nullable>
  </PropertyGroup>
</Project>
""")
dotnet = work / "dotnet/dotnet.exe"
texts.append("runtime " + ", ".join(re.findall(r"Microsoft\.NETCore\.App (\S+)", run(dotnet, "--list-runtimes"))) + ", SDK " + run(dotnet, "--version").strip())
run(dotnet, "publish")
app = work / f"app/bin/Release/net{version}"
exe = next(app.glob("**/publish/app.exe"))
began, loaded, ended = time.time(), collections.Counter(), threading.Event()


def look():
    while not ended.wait(20):
        r = subprocess.run(["powershell", "-NoProfile", "-Command", "Get-Process app -ErrorAction SilentlyContinue | ForEach-Object { $_.Modules } | Where-Object { $_.ModuleName -eq 'coreclr.dll' } | ForEach-Object { $_.FileName + ' ' + $_.FileVersionInfo.ProductVersion }"], capture_output=True, text=True, errors="replace")
        loaded.update(l.strip() for l in r.stdout.splitlines() if l.strip())


watcher = threading.Thread(target=look)
watcher.start()
text = run(exe)
ended.set()
watcher.join()
texts.append(f"coreclr.dll in its processes: {dict(loaded)}")
texts.append(f"installed runtimes: {sorted(f.name for f in shared.iterdir())}")
texts.append(f"{text.strip()} ({(time.time() - began) / 60:.1f} min)")
result = f"RESULT: {'complete' if 'processes hang' in text else 'NOT complete'}, " + ", ".join(texts)
(out / "summary.md").write_text("\n".join("- " + t for t in [*texts, result]) + "\n", encoding="utf-8")
(results / "after.txt").write_text(result, encoding="utf-8")
print(result)
sys.exit("processes hang" not in text)
