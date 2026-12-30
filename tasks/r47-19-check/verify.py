"""check.py (random programs for what is new) on this build, and the proof that its settings really optimize methods of the programs"""
import argparse, hashlib, os, pathlib, platform, re, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--only", nargs="*", default=[])
a = p.parse_args()
here, repo, root = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
WINDOWS, flavor = os.name == "nt", "Checked" if "Checked" in str(a.tests) else "Release"
arch = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
library = lambda name: f"{name}.dll" if WINDOWS else f"lib{name}.so"
backend = library(f"clrjit_universal_interp_{arch}")
if not (root / backend).exists():
    shutil.copy2(next((repo / "artifacts/bin/coreclr").glob(f"{'windows' if WINDOWS else 'linux'}.*.{flavor}/{backend}")), root / backend)
print(platform.platform(), platform.processor(), os.cpu_count(), "CPUs", flavor, flush=True)
for f in (library("coreclr"), library("clrjit"), library("clrinterpreter"), backend):
    print(f, (root / f).stat().st_size, hashlib.sha256((root / f).read_bytes()).hexdigest()[:16], flush=True)
work = out / "check"
shutil.copytree(here / "programs", work / "programs")
shutil.copy2(here / "check.py", work)
exe = ".exe" if WINDOWS else ""
q = subprocess.Popen([sys.executable, "-u", str(work / "check.py"), str(root), str(repo / ".dotnet" / f"dotnet{exe}"), *a.only], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
text = ""
for line in q.stdout:
    print(line.replace("RESULT ", "CHECK: "), end="", flush=True)
    text += line
code = q.wait()
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
made = {}
for d in sorted((work / "programs").iterdir()):
    if a.only and d.name not in a.only:
        continue
    proof = out / f"{d.name}.txt"
    subprocess.run([str(root / f"corerun{exe}"), str(d / "main.dll"), *({"const": ["2"], "torn": ["40000"]}.get(d.name.split("-")[0], []))], stdin=subprocess.DEVNULL, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, timeout=900,
                   env={**clean, "CORE_ROOT": str(root), "DOTNET_DbgEnableMiniDump": "0", "DOTNET_TieredCompilation": "0", "DOTNET_Interpreter": "Prog:* P:* Torn:*", "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1", "DOTNET_JitStdOutFile": str(proof), "DOTNET_JitDisasmSummary": "1"})
    made[d.name] = len(re.findall(r"JIT compiled .*\[Tier1", proof.read_text(errors="replace"))) if proof.exists() else 0
print("- lines of optimized methods with 'main optimized at the first call':", made)
total = re.search(r"(\d+) runs, (\d+) wrong", text)
good = code == 0 and total and int(total[1]) == (127 if not a.only else 7) and total[2] == "0" and all(made.values())
result = f"RESULT: {'all right' if good else 'NOT all right'}, {total[0] if total else 'no end'}, exit code {code}"
(out / "summary.md").write_text(result + "\n" + "\n".join(l for l in text.splitlines() if l.startswith(("WRONG", "NOT"))) + "\n", encoding="utf-8")
print(result)
sys.exit(not good)
