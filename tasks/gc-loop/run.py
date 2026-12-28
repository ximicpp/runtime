"""run.py REPO RESULTS: Program.cs with the released .NET 11.0.1, twice, nothing else running. How many GCs and how much time does one
GC.Collect(2, Forced, blocking: false, compacting: true) take while a background GC runs?"""
import os, pathlib, platform, re, shutil, subprocess, sys, tempfile, time, urllib.request

results, here, WINDOWS = pathlib.Path(sys.argv[2]).resolve(), pathlib.Path(__file__).resolve().parent, os.name == "nt"
out, work, summary = results / "after", pathlib.Path(tempfile.mkdtemp()), []
out.mkdir(parents=True, exist_ok=True)


def say(text):
    print(text, flush=True)
    summary.append(text)


def finish(text, code):
    say(text)
    (out / "summary.md").write_text("\n".join(summary) + "\n", encoding="utf-8")
    (results / "after.txt").write_text(text, encoding="utf-8")
    sys.exit(code)


def processor():
    if WINDOWS:
        import winreg
        with winreg.OpenKey(winreg.HKEY_LOCAL_MACHINE, r"HARDWARE\DESCRIPTION\System\CentralProcessor\0") as key:
            return winreg.QueryValueEx(key, "ProcessorNameString")[0].strip()
    if sys.platform == "darwin":
        return subprocess.run(["sysctl", "-n", "machdep.cpu.brand_string"], capture_output=True, text=True).stdout.strip()
    return next((l.split(":", 1)[1].strip() for l in subprocess.run(["lscpu"], capture_output=True, text=True).stdout.splitlines() if l.startswith("Model name")), "unknown")


say(f"- {platform.platform()} {platform.machine()}, {processor()}, {os.cpu_count()} CPUs")
script = work / ("install.ps1" if WINDOWS else "install.sh")
script.write_bytes(urllib.request.urlopen(f"https://dot.net/v1/dotnet-install.{'ps1' if WINDOWS else 'sh'}", timeout=180).read())
dotnet = work / "dotnet"
install = ["powershell", "-NoProfile", "-ExecutionPolicy", "ByPass", "-File", str(script), "-InstallDir", str(dotnet)] if WINDOWS else ["bash", str(script), "--install-dir", str(dotnet)]
for more in (["-Channel", "11.0"], ["-Runtime", "dotnet", "-Version", "11.0.1"]):
    subprocess.run([*install, *(more if WINDOWS else [m if not m.startswith("-") else "-" + m.lower() for m in more])], check=True)
exe = str(dotnet / ("dotnet.exe" if WINDOWS else "dotnet"))
env = {**{k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}, "DOTNET_ROOT": str(dotnet), "DOTNET_CLI_TELEMETRY_OPTOUT": "1", "DOTNET_NOLOGO": "1", "DOTNET_MULTILEVEL_LOOKUP": "0"}
source = work / "GcLoop"
source.mkdir()
for name in ("Program.cs", "GcLoop.csproj"):
    shutil.copy2(here / name, source)
subprocess.run([exe, "build", "-c", "Release", "-o", str(work / "app"), str(source)], env=env, check=True)
subprocess.run([exe, "build-server", "shutdown"], env=env)
time.sleep(10)
loops = []
for turn in (1, 2):
    began = time.time()
    try:
        r = subprocess.run([exe, "exec", "--fx-version", "11.0.1", str(work / "app/GcLoop.dll")], env=env, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=300)
        text, code = r.stdout.decode(errors="replace"), r.returncode
    except subprocess.TimeoutExpired as e:
        text, code = (e.stdout or b"").decode(errors="replace"), "stopped after 300 s"
    say(f"- run {turn}, exit code {code}, {time.time() - began:.0f} s: " + "; ".join(text.split("\n")).replace("\r", ""))
    loops += [int(n) for n in re.findall(r"(\d+) GCs", text)]
    if code not in (0, "stopped after 300 s"):
        finish(f"RESULT: failed with exit code {code}", 1)
finish(f"RESULT: measured, at most {max(loops, default=0)} GCs in one call", 0)
