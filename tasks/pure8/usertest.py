#!/usr/bin/env python3
"""usertest.py REPO: a normal program with the freshly built runtime, as a user starts it: artifacts/bin/testhost/<...>/dotnet app.dll.
The folder has to be the one that the build made, nothing copied into it by hand. Second argument: another testhost folder."""
import json, os, pathlib, subprocess, sys, tempfile
repo = pathlib.Path(sys.argv[1]).resolve(); WINDOWS = os.name == "nt"; exe = "dotnet.exe" if WINDOWS else "dotnet"; bad = 0
hosts = [pathlib.Path(sys.argv[2]).resolve()] if len(sys.argv) > 2 else sorted((repo / "artifacts/bin/testhost").glob("net*"))
sdk = repo / ".dotnet"; csc = sorted(sdk.glob("sdk/*/Roslyn/bincore/csc.dll"))[-1]; refs = sorted(sdk.glob("packs/Microsoft.NETCore.App.Ref/*/ref/net*"))[-1]
work = pathlib.Path(tempfile.mkdtemp())
(work / "app.cs").write_text("""using System; using System.Collections.Generic; using System.Linq; using System.Threading.Tasks;
static class App
{
    static int Fib(int n) => n < 2 ? n : Fib(n - 1) + Fib(n - 2);
    static async Task<string> Text(int n) { await Task.Yield(); return string.Join(",", Enumerable.Range(0, n).Select(i => i * i)); }
    static async Task<int> Main()
    {
        var d = new Dictionary<string, int>(); for (int i = 0; i < 5000; i++) d["k" + i % 100] = i;
        try { object o = "x"; Console.WriteLine((int)o); } catch (InvalidCastException) { Console.WriteLine("caught"); }
        Console.WriteLine($"{Fib(24)} {d.Values.Sum()} {await Text(5)}");
        return 100;
    }
}""")
subprocess.run([str(sdk / exe), str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", f"-out:{work / 'app.dll'}", *(f"-r:{p}" for p in refs.glob("*.dll")), str(work / "app.cs")], check=True)
for host in hosts:
    shared = next((host / "shared/Microsoft.NETCore.App").iterdir()); lib = next((p for p in shared.glob("*clrjit_universal_interp_*") if p.suffix in (".dll", ".so", ".dylib")), None)
    print(host, "optimizer's library:", lib.name if lib else "MISSING", "| clrinterpreter:", "there" if next(shared.glob("*clrinterpreter*"), None) else "not there")
    (work / "app.runtimeconfig.json").write_text(json.dumps({"runtimeOptions": {"tfm": "net" + shared.name.split(".")[0] + ".0", "framework": {"name": "Microsoft.NETCore.App", "version": shared.name}}}))
    clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
    for name, settings in (("no settings", {}), ("InterpMode=1", {"DOTNET_InterpMode": "1"}), ("InterpMode=3", {"DOTNET_InterpMode": "3"}), ("InterpMode=3, no precompiled code", {"DOTNET_InterpMode": "3", "DOTNET_ReadyToRun": "0"})):
        r = subprocess.run([str(host / exe), str(work / "app.dll")], env={**clean, **settings, "DOTNET_ROOT": str(host)}, capture_output=True, timeout=600)
        out = (r.stdout + r.stderr).decode(errors="replace").replace("\r", ""); right = r.returncode == 100 and "caught\n46368 494950 0,1,4,9,16" in out
        bad += not right; print("ok      " if right else "WRONG   ", f"{name}: exit code {r.returncode}", "" if right else out[-400:])
print("RESULT: " + ("as expected" if hosts and not bad else "WRONG")); sys.exit(bad > 0 or not hosts)
