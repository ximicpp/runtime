"""check.py (random programs for what is new) on this build, and the proof that its settings really optimize methods of the programs"""
import argparse, hashlib, os, pathlib, platform, re, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--ia", action="store_true", help="DOTNET_InterpAssemblies: which compiler gets which method, ia/")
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
extra = []
if a.ia:
    place, dotnet, wrong = out / "ia", repo / ".dotnet" / f"dotnet{exe}", []
    shutil.copytree(here / "ia", place)
    csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
    refs = [f"-r:{f}" for f in [*root.glob("System*.dll"), *root.glob("Microsoft*.dll"), *root.glob("netstandard.dll")] if ".Native." not in f.name]
    for name, more in (("HotB", ["-target:library"]), ("HotA", ["-target:library", "-r:HotB.dll"]), ("Prog", ["-r:HotA.dll", "-r:HotB.dll"])):
        q = subprocess.run([str(dotnet), str(csc), "-nologo", "-o+", "-nowarn:CS1701,CS1702,CS8981", f"-out:{name}.dll", *more, *refs, f"{name}.cs"], cwd=place, capture_output=True, text=True)
        if q.returncode:
            wrong.append(f"{name}.cs doesn't compile: {q.stdout[:600]}")
    base = {**clean, "CORE_ROOT": str(root), "DOTNET_DbgEnableMiniDump": "0", "DOTNET_TieredCompilation": "0"}
    start = lambda env: subprocess.run([str(root / f"corerun{exe}"), str(place / "Prog.dll")], cwd=place, env={**base, **env}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=900)
    want = start({})
    extra.append(f"InterpAssemblies, the JIT alone: exit code {want.returncode}, {len(want.stdout)} bytes")
    if want.returncode != 100 or not want.stdout:
        wrong.append("the JIT alone")
    for names in ("HotA", "HotB", "HotA;HotB", "HotA;HotB;Prog", "hota", "Nothing"):
        for tiering in ("2", "0", "1"):
            log = place / f"m-{names.replace(';', '-')}-{tiering}.txt"
            got = start({"DOTNET_InterpMode": "1", "DOTNET_InterpAssemblies": names, "DOTNET_InterpTieredCompilation": tiering, "DOTNET_InterpTieringThreshold": "1", "DOTNET_JitDisasmSummary": "1", "DOTNET_JitStdOutFile": str(log)})
            jit, ours = ([l for l in log.read_text(errors="replace").splitlines() if re.search(k, l)] if log.exists() else [] for k in (r"FullOpts|Instrumented|Tier0", r"\[Tier1"))
            count = lambda lines: ", ".join(f"{n} {sum(bool(re.search(p, l)) for l in lines)}" for n, p in (("HotA", r"HotA\."), ("HotB", r"HotB\."), ("Prog", r"Prog[+:]"))) + f", other {sum(not re.search(r'HotA[.]|HotB[.]|Prog[+:]', l) for l in lines)}"
            same = got.returncode == 100 and got.stdout == want.stdout
            extra.append(f"InterpAssemblies={names}, tiering={tiering}: exit={got.returncode} {'same' if same else 'DIFFERENT'} | by the JIT: {count(jit)} | by the optimizer: {count(ours)}")
            if not same:
                wrong.append(f"{names} {tiering}")
                print(got.stdout[-3000:].decode(errors="replace"), "--- JIT", want.stdout[-1000:].decode(errors="replace"), sep="\n", flush=True)
            for n in ("HotA", "HotB"):  # the proof: selected assemblies reach the optimizer, others don't
                k = sum(f"{n}." in l for l in ours)
                if tiering == "2" and (n in names.split(";") and not k or names == "Nothing" and k):
                    wrong.append(f"{names} {tiering}: {k} methods of {n} by the optimizer")
    extra.append(f"InterpAssemblies: {len(wrong)} wrong {wrong}")
    print(*("- " + l for l in extra), sep="\n", flush=True)
good = not (a.ia and wrong) and code == 0 and total and int(total[1]) == (127 if not a.only else 7) and total[2] == "0" and all(made.values())
result = f"RESULT: {'all right' if good else 'NOT all right'}, {total[0] if total else 'no end'}, exit code {code}"
(out / "summary.md").write_text(result + "\n" + "\n".join(l for l in text.splitlines() if l.startswith(("WRONG", "NOT"))) + "".join(f"\n- {l}" for l in extra) + "\n", encoding="utf-8")
print(result)
sys.exit(not good)
