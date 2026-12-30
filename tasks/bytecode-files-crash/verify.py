"""Where does a program with bytecode files crash? Compiles aot-check/programs/arrays-1 and refuse/App.cs, makes their files, and runs them in cdb with the symbols
of this build: the native stack, the registers and the code at the first access violation"""
import argparse, os, pathlib, platform, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
here, repo, root = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
arch = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
flavor = "Checked" if "Checked" in str(a.tests) else "Release"
product, backend = repo / f"artifacts/bin/coreclr/windows.{arch}.{flavor}", f"clrjit_universal_interp_{arch}.dll"
if not (root / backend).exists():
    shutil.copy2(product / backend, root / backend)
symbols = f"{product / 'PDB'};{product}"
cdb = next((f for f in (pathlib.Path(rf"C:\Program Files (x86)\Windows Kits\10\Debuggers\{x}\cdb.exe") for x in (arch, "x64")) if f.exists()), None)
print("cdb", cdb, "symbols", symbols, flush=True)
script = here.parent / "bytecode-files/aot-check/check.py"
source = script.read_text(encoding="utf-8").split("\ndef replace():")[0]
sys.argv = [str(script), str(root), str(repo / ".dotnet/dotnet.exe"), str(product / "crossgen2"), *(["--checked"] if flavor == "Checked" else [])]
tools = {"__file__": str(script), "__name__": "check"}
exec(compile(source, str(script), "exec"), tools)
work, lines, bad = out / "programs", [f"- {platform.platform()}, {platform.processor()}, {flavor}"], []
work.mkdir()
for name, files, main in (("arrays-1", [("programs/arrays-1/Prog.cs", [])], "Prog"),):
    d = work / name
    d.mkdir()
    for f, more in files:
        dll = str(d / (pathlib.Path(f).stem + ".dll"))
        tools["compile"](str(script.parent / f), dll, *more)
        rc, made, text = tools["precompile"](dll)
        print(f"{f}: crossgen2 {rc}, file {made}", text[-1500:], flush=True)
    settings = {"DOTNET_Interpreter": "*", "DOTNET_InterpPrecompiledPath": ".", "DOTNET_InterpTieredCompilation": "1", "DOTNET_InterpPrecompiledLog": str(out / f"{name}.log"), "DOTNET_LegacyExceptionHandling": "0"}
    env = {**tools["base"], **settings, "_NT_SYMBOL_PATH": symbols}
    program = [str(root / "corerun.exe"), str(d / f"{main}.dll"), "41"]
    q = subprocess.run(program, cwd=d, env=env, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=900)
    lines.append(f"- {name} with its file: exit code {q.returncode & 0xffffffff:#x}, {q.stdout.strip()[-300:]!r}")
    print(lines[-1], flush=True)
    # The managed code uses access violations for null checks. The first ones that aren't handled by the runtime are second chance or in coreclr itself
    commands = ".lines;sxe -c \".echo FIRST;.lastevent;r;kP 40;u @$ip-20 L12;gn\" av;g;.echo SECOND;.lastevent;kP 40;lm m coreclr;q"
    q = subprocess.run([str(cdb), "-G", "-lines", "-c", commands, *program], cwd=d, env=env, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=1500)
    (out / f"{name}-cdb.txt").write_text(q.stdout, encoding="utf-8")
    print(f"=== {name}, cdb", q.stdout[:30000], "=== END", sep="\n", flush=True)
    log = out / f"{name}.log"
    print(f"=== {name}, what the runtime says about the files", log.read_text(errors="replace")[:4000] if log.exists() else "nothing", "=== END", sep="\n", flush=True)
result = "RESULT: done"
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print(result)
