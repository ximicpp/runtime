"""exits.py REPO RESULTS RUNS: how often does a released .NET crash at its end after it loaded an assembly from memory? Windows only"""
import ctypes, os, pathlib, subprocess, sys, time
from collections import Counter
from concurrent.futures import ThreadPoolExecutor

results, runs = pathlib.Path(sys.argv[2]), int(sys.argv[3])
here, work = pathlib.Path(__file__).resolve().parent, pathlib.Path(r"C:\work")
(results / "after").mkdir(parents=True, exist_ok=True)
work.mkdir()
lines = []


def say(text):
    print(text, flush=True)
    lines.append(text)


subprocess.run(["powershell", "-ExecutionPolicy", "ByPass", "-NoProfile", "-Command", "Invoke-WebRequest https://dot.net/v1/dotnet-install.ps1 -OutFile C:\\work\\install.ps1; C:\\work\\install.ps1 -Channel 10.0 -InstallDir C:\\dn"], check=True)
dotnet = r"C:\dn\dotnet.exe"
env = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
env.update(DOTNET_ROOT=r"C:\dn", DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_NOLOGO="1")
(work / "ExitAfterLoad.cs").write_text((here / "ExitAfterLoad.cs").read_text())
(work / "ExitAfterLoad.csproj").write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework></PropertyGroup></Project>')
subprocess.run([dotnet, "build", "-c", "Release", "-o", str(work / "bin")], cwd=work, env=env, check=True)
say(subprocess.run([dotnet, "--list-runtimes"], env=env, capture_output=True, text=True).stdout.strip())
program = [str(work / "bin/ExitAfterLoad.exe")]
ctypes.windll.kernel32.SetErrorMode(0)
print(subprocess.run(["powershell", "-NoProfile", "-Command", "Get-ChildItem HKLM:\\SOFTWARE\\Microsoft\\AMSI\\Providers | ForEach-Object { $_.PSChildName; (Get-ItemProperty ('HKLM:\\SOFTWARE\\Classes\\CLSID\\' + $_.PSChildName + '\\InprocServer32')).'(default)' }; Get-MpComputerStatus | Format-List AMRunningMode, AMServiceEnabled, RealTimeProtectionEnabled, AMProductVersion"], capture_output=True, text=True).stdout, flush=True)


def one(arguments):
    p = subprocess.run(program + arguments, env=env, stdin=subprocess.DEVNULL, capture_output=True, text=True, errors="replace", timeout=120)
    return f"0x{p.returncode & 0xFFFFFFFF:08X}" if p.returncode not in (0, 1, 100) else str(p.returncode), "done" in p.stdout


crashes = 0
for at_once in (4, 8):
    for arguments in (["memory", "busy"], ["disk", "busy"], ["memory", "none"]):
        started = time.time()
        with ThreadPoolExecutor(at_once) as pool:
            found = Counter(pool.map(lambda i: one(arguments), range(runs)))
        bad = sum(n for (code, _), n in found.items() if code != "100")
        crashes += bad
        say(f"- {' '.join(arguments)}, {at_once} at once: {bad} of {runs} fail, (exit code, printed 'done'): {dict(found)}, {time.time() - started:.0f} s")
print(subprocess.run(["wevtutil", "qe", "Application", "/q:*[System[(EventID=1000)]]", "/c:3", "/rd:true", "/f:text"], capture_output=True, text=True, errors="replace").stdout, flush=True)
# Which libraries of the scanner are in the process? And the stacks of crashes, also of those too late for error reports
cdb = pathlib.Path(r"C:\Program Files (x86)\Windows Kits\10\Debuggers") / os.environ["PROCESSOR_ARCHITECTURE"].lower().replace("amd64", "x64") / "cdb.exe"
if cdb.exists():
    for arguments in (["memory", "busy"], ["disk", "busy"]):
        text = subprocess.run([str(cdb), "-y", r"srv*C:\symbols*https://msdl.microsoft.com/download/symbols", "-g", "-c", ".echo at the end; lm; q", *program, *arguments], env={**env, "_NO_DEBUG_HEAP": "1"}, stdin=subprocess.DEVNULL, capture_output=True, text=True, errors="replace", timeout=300).stdout
        say(f"- libraries with {arguments}: " + ", ".join(sorted({l.split()[2] for l in text.splitlines() if len(l.split()) > 2 and any(w in l.lower() for w in ("amsi", "mpoav", "mpclient", "mssense", "wldp"))}) or ["no scanner"]))
        print(text[-9000:], flush=True)
else:
    say("- no cdb on this machine")
result = f"RESULT: measured, {crashes} runs fail"
say(result)
(results / "after.txt").write_text(result + "\n")
(results / "after/summary.md").write_text("\n".join(lines) + "\n", encoding="utf-8")
