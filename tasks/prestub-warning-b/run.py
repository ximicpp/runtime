"""run.py REPO RESULTS CONFIGURATION [run]: build.cmd with -clrinterpreter; every line with C4714, C2220 or LNK1257. "run": also the libraries,
and a small program, compiled and interpreted"""
import os, pathlib, platform, re, subprocess, sys

repo, results, configuration, program = pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve(), sys.argv[3], "run" in sys.argv[4:]
out = results / "after"
out.mkdir(parents=True, exist_ok=True)
arch = "arm64" if platform.machine().lower() == "arm64" else "x64"
os.environ["MSBUILDDISABLENODEREUSE"] = "1"
texts = []


def build(subset, *more):
    command = ["cmd", "/d", "/c", "build.cmd", "-s", subset, *more, "-a", arch]
    print(">", *command, flush=True)
    lines, q = [], subprocess.Popen(command, cwd=repo, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    for line in q.stdout:
        print(line, end="", flush=True)
        lines.append(line.strip())
    code = q.wait()
    texts.extend(dict.fromkeys(l[:400] for l in lines if re.search(r"C4714|C2220|LNK1257|(warning|error) (C|LNK)\d+|CXX compiler identification", l)))
    texts.append(f"{arch} {configuration}, {' '.join(command[3:])}: ended with {code}")
    return code


subprocess.run(["git", "diff", "HEAD~1", "--", "src/coreclr"], cwd=repo)
subprocess.run(["git", "grep", "-n", "4714", "--", "src/coreclr", "eng/native"], cwd=repo)  # a workaround would show here
good = build("clr", "-c", configuration, "-clrinterpreter") == 0
product = repo / f"artifacts/bin/coreclr/windows.{arch}.{configuration}"
texts.append(f"clrinterpreter.dll: {(product / 'clrinterpreter.dll').exists()}, coreclr.dll: {(product / 'coreclr.dll').exists()}")
good = good and (product / "clrinterpreter.dll").exists()
if good and program:
    good = build("libs", "-c", configuration, "-rc", configuration, "-clrinterpreter") == 0
    libraries = next((f.parent for f in (repo / "artifacts/bin").glob(f"microsoft.netcore.app.runtime.*/{configuration}/runtimes/*/lib/*/System.Runtime.dll")), None)
    texts.append(f"libraries: {libraries}")
    work = pathlib.Path(r"C:\p")
    work.mkdir(exist_ok=True)
    (work / "p.cs").write_text("""using System; using System.Diagnostics; using System.Linq;
static class P {
  static long Loop(int n) { long s = 0; for (int i = 0; i < n; i++) s = s * 31 + (i ^ (s >> 7)); return s; }
  static int Main() {
    try { throw new InvalidOperationException("x"); } catch (InvalidOperationException e) when (e.Message == "x") { Console.WriteLine("caught"); }
    var t = Stopwatch.StartNew(); long r = Loop(20_000_000); long ms = t.ElapsedMilliseconds;
    bool loaded = Process.GetCurrentProcess().Modules.Cast<ProcessModule>().Any(m => m.ModuleName == "clrinterpreter.dll");
    Console.WriteLine($"result {r}, sum {Enumerable.Range(1, 100).Where(x => x % 3 == 0).Sum()}, loop {ms} ms, clrinterpreter.dll loaded {loaded}"); return 100;
  }
}""")
    csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
    references = [f'-r:{f}' for f in [*libraries.glob("System*.dll"), product / "IL/System.Private.CoreLib.dll"] if f.exists()]
    subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", f"-out:{work / 'p.dll'}", *references, str(work / "p.cs")], check=True)
    clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
    clean.update(CORE_ROOT=str(product), CORE_LIBRARIES=str(libraries))
    for mode in ("", "1", "3"):
        r = subprocess.run([str(product / "corerun.exe"), str(work / "p.dll")], env={**clean, **({"DOTNET_InterpMode": mode} if mode else {})}, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=600)
        texts.append(f"program, InterpMode={mode or 'unset'}: exit code {r.returncode}, {' | '.join(r.stdout.split(chr(10))).strip()[:600]}")
        good = good and r.returncode == 100
result = f"RESULT: {'compiled' if good else 'NOT as expected'}"
(out / "summary.md").write_text("\n".join("- " + t for t in [*texts, result]) + "\n", encoding="utf-8")
(results / "after.txt").write_text(result, encoding="utf-8")
print(*texts, result, sep="\n")
sys.exit(not good)
