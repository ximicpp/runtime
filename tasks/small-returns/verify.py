"""smallret.cs: interpreted methods return structs of 2 to 7 bytes to compiled code. Nothing behind the return buffer may change. First version and optimized,
with the proof which methods were optimized, and once with the JIT alone"""
import argparse, os, pathlib, platform, re, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
here, repo, root = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
arch = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
backend = f"clrjit_universal_interp_{arch}.dll"
if not (root / backend).exists():
    shutil.copy2(next((repo / "artifacts/bin/coreclr").glob(f"windows.{arch}.*/{backend}")), root / backend)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
(out / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in root.glob("System*.dll") if ".Native" not in f.name))
subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-unsafe+", "-langversion:preview", f"-out:{out / 'smallret.dll'}", f"@{out / 'refs.rsp'}", str(here / "smallret.cs")], check=True, env=clean)
lines, bad = [f"- {platform.platform()}, {platform.processor()}"], []
I = {"DOTNET_Interpreter": "Make*"}
for title, env in (("JIT alone", {}), ("interpreted, first version", {**I, "DOTNET_InterpTieredCompilation": "0"}), ("interpreted, optimized at the first call", {**I, "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1"}),
                   ("wrong name of the interpreter, has to fail", {**I, "DOTNET_InterpreterName": "missing-on-purpose"})):
    proof = out / "proof.txt"
    proof.unlink(missing_ok=True)
    q = subprocess.run([str(root / "corerun.exe"), str(out / "smallret.dll")], env={**clean, **env, "DOTNET_JitStdOutFile": str(proof), "DOTNET_JitDisasmSummary": "1"}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=900)
    made = [l for l in (proof.read_text(errors="replace").splitlines() if proof.exists() else []) if re.search(r"[:.]Make", l)]
    print(f"=== {title}, exit code {q.returncode}", q.stdout[-6000:], *made[:40], "=== END", sep="\n", flush=True)
    lines.append(f"- {title}: exit code {q.returncode & 0xffffffff:#x}, last line {(q.stdout.strip().splitlines() or ['nothing'])[-1][:200]!r}, Make methods that a JIT compiled: {len(made)}, of these optimized for the interpreter: {sum('[Tier1' in l for l in made)}")
    if (q.returncode == 100) == title.startswith("wrong") or title.endswith("first call") and not any("[Tier1" in l for l in made) or title.endswith("first version") and made:
        bad.append(title)
result = f"RESULT: {'all right' if not bad else f'NOT all right: {bad}'}"
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print("\n".join([*lines, result]))
sys.exit(bool(bad))
