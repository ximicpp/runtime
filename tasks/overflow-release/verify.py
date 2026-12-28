"""The official program stackoverflow with "smallframe secondary", which ended with 0xC0000005 in a Release build on Windows x64: this build and the
released .NET 11.0.1, 20 runs each, and whether the process has hardware shadow stacks"""
import argparse, collections, ctypes, json, os, pathlib, platform, re, subprocess, sys, urllib.request

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
root, tests, repo = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve(), pathlib.Path(a.repo).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path[:0] = [str(pathlib.Path(__file__).resolve().parent.parent)]
from evidence import Evidence
evidence = Evidence(out, [root, root / "PDB"], reports=4)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(DOTNET_DbgEnableMiniDump="0", DOTNET_EnableCrashReport="0", DOTNET_LogStackOverflowExit="1")
work = pathlib.Path(r"C:\overflow")
work.mkdir(exist_ok=True)
(work / "install.ps1").write_bytes(urllib.request.urlopen("https://dot.net/v1/dotnet-install.ps1", timeout=180).read())
subprocess.run(["powershell", "-NoProfile", "-ExecutionPolicy", "ByPass", "-File", str(work / "install.ps1"), "-Architecture", "x64", "-Runtime", "dotnet", "-Version", "11.0.1", "-InstallDir", str(work / "dotnet")], check=True)
framework = next((work / "dotnet/shared/Microsoft.NETCore.App").iterdir())
# The same source for .NET 11, without the call that only matters on Unix
source = (repo / "src/tests/baseservices/exceptions/stackoverflow/stackoverflow.cs").read_text(encoding="utf-8")
text = re.sub(r"(?m)^\s*Utilities\.DisableOSCoreDump\(\);\r?\n|^using TestLibrary;\r?\n", "", source)
(work / "stackoverflow.cs").write_text(text, encoding="utf-8")
csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
(work / "r.rsp").write_text("\n".join(f'-r:"{f}"' for f in framework.glob("System*.dll") if ".Native" not in f.name))
made = subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-langversion:preview", f"-out:{work / 'stackoverflow.dll'}", f"@{work / 'r.rsp'}", str(work / "stackoverflow.cs")], capture_output=True, text=True)
print(made.stdout, made.stderr, flush=True)
(work / "stackoverflow.runtimeconfig.json").write_text(json.dumps({"runtimeOptions": {"tfm": "net11.0", "framework": {"name": "Microsoft.NETCore.App", "version": "11.0.1"}}}))
own = next(f for f in sorted(tests.rglob("stackoverflow.dll")) if root not in f.parents and "obj" not in f.parts)
kernel = ctypes.WinDLL("kernel32", use_last_error=True)
kernel.GetProcessMitigationPolicy.argtypes = [ctypes.c_void_p, ctypes.c_int, ctypes.c_void_p, ctypes.c_size_t]
print(platform.platform(), subprocess.run(["pwsh", "-NoProfile", "-Command", "(Get-CimInstance Win32_Processor).Name"], capture_output=True, text=True).stdout, flush=True)
lines = []
for title, command, env in (("this build", [root / "corerun.exe", own], {"CORE_ROOT": str(root)}), ("released 11.0.1", [work / "dotnet/dotnet.exe", work / "stackoverflow.dll"], {"DOTNET_ROOT": str(work / "dotnet"), "DOTNET_MULTILEVEL_LOOKUP": "0"})):
    for arguments in (("smallframe", "secondary"), ("smallframe", "main")):
        codes, messages, shadow, shown = collections.Counter(), collections.Counter(), collections.Counter(), 0
        for i in range(20):
            began = __import__("time").time()
            q = subprocess.Popen([*map(str, command), *arguments], cwd=work, env={**base, **env}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
            flags = ctypes.c_uint32()
            ok = kernel.GetProcessMitigationPolicy(int(q._handle), 15, ctypes.byref(flags), 4)
            shadow[f"0x{flags.value:X}" if ok else "unknown"] += 1
            try:
                said = q.communicate(timeout=120)[0].decode(errors="replace")
                code = hex(q.returncode & 0xFFFFFFFF)
            except subprocess.TimeoutExpired:
                q.kill()
                said, code = q.communicate()[0].decode(errors="replace"), "hang"
            codes[code] += 1
            messages["with the message" if "Stack overflow." in said else "WITHOUT the message"] += 1
            if code not in ("0xc00000fd", "0x800703e9") and shown < 2:
                shown += 1
                print(f"=== OUTPUT {title} {arguments} {i}: {code}", said[-5000:], "=== END", sep="\n", flush=True)
                if shown == 1:
                    log = out / "crash.log"
                    log.write_text(said, encoding="utf-8")
                    evidence.crash(f"{title} {' '.join(arguments)}", began, log)
        lines.append(f"{title}, {' '.join(arguments)}: exit codes {dict(codes)}, {dict(messages)}, shadow stack policy {dict(shadow)}")
        print(lines[-1], flush=True)
result = "RESULT: measured"
(out / "summary.md").write_text("\n".join("- " + l for l in lines) + "\n\n" + result + "\n")
print(result)
