"""Calls with variable arguments (__arglist, Windows only) with every mix of compiled and interpreted code: run.cmd with this build.
Every call has to give the right value or an InvalidProgramException"""
import argparse, os, pathlib, platform, re, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
here, root, repo = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.core_root).resolve(), pathlib.Path(a.repo).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(here.parent))
from evidence import Evidence
evidence = Evidence(out, [root, root / "PDB"], reports=6)
print(platform.platform(), platform.machine(), sorted(f.name for f in root.glob("clr*.dll") if "interp" in f.name), flush=True)
csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
response = out / "varargs.rsp"
response.write_text("\n".join(f'-r:"{f}"' for f in root.glob("System*.dll") if ".Native" not in f.name))
subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-langversion:preview", f"-out:{here / 'varargs.dll'}", f"@{response}", str(here / "varargs.cs")], check=True)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean["DOTNET_DbgEnableMiniDump"] = "0"
began, log = time.time(), out / "run.txt"
r = subprocess.run(["cmd", "/d", "/c", str(here / "run.cmd"), str(root)], env=clean, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=1800)
print(r.stdout, flush=True)
log.write_text(r.stdout, encoding="utf-8")
blocks = re.findall(r"(?ms)^== interpreted: (.*?)\n(.*?)^exit (-?\d+)", r.stdout)
codes = {name.strip(): code for name, _, code in blocks}
bad = {n: c for n, c in codes.items() if c != "100"}
if bad:
    evidence.crash("varargs", began, log, wait=5)
interpreted = sum("InvalidProgramException" in text for name, text, _ in blocks if name.strip() != "none")
result = f"RESULT: {'all right' if not bad and len(codes) == 6 else 'NOT as expected'}, exit codes {codes}, {interpreted} of 5 mixes refuse a call with InvalidProgramException"
(out / "summary.md").write_text(result + "\n", encoding="utf-8")
print(result)
sys.exit("NOT" in result)
