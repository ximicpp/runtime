"""Hello World with the standard host (dotnet.exe) of the build: its main thread has a stack of 1.5 MB, corerun's is larger"""
import argparse, os, pathlib, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument("--" + name, required=True)
p.add_argument("--both", action="store_true", help="a build with both compilers")
a = p.parse_args()
here, repo, out = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo), pathlib.Path(a.out) / a.phase
out.mkdir(parents=True, exist_ok=True)


def result(text):
    print("RESULT:", text)
    sys.exit(not text.startswith("all"))


hosts = sorted((repo / "artifacts/bin/testhost").glob("*/dotnet.exe"))
if not hosts:
    result("no testhost in the build")
# In a copy: a server of the build may still use the files
shutil.copytree(hosts[0].parent, out / "host")
host = out / "host/dotnet.exe"
framework = next((host.parent / "shared/Microsoft.NETCore.App").iterdir())
products = next((repo / "artifacts/bin/coreclr").glob("windows.*.Release"))
libraries = ["coreclr.dll", "clrjit.dll", "System.Private.CoreLib.dll", next(products.glob("clrjit_universal_interp_*.dll")).name] + (["clrinterpreter.dll"] if a.both else [])
if (products / "clrinterpreter.dll").exists() != a.both:
    result("wrong build, clrinterpreter.dll is " + ("missing" if a.both else "there"))
(framework / "clrinterpreter.dll").unlink(missing_ok=True)
for name in libraries:
    shutil.copy2(products / name, framework / name)
print(host, framework.name, *libraries)
data = host.read_bytes()
header = int.from_bytes(data[60:64], "little")
print("reserved stack of the host:", int.from_bytes(data[header + 24 + 72:header + 24 + 80], "little"), "bytes")

program = out / "hello.dll"
sdk = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
references = [f"-r:{f}" for f in framework.glob("*.dll") if f.name.startswith(("System.", "Microsoft.")) and ".Native." not in f.name and "Private.CoreLib" not in f.name or f.name in ("System.Private.CoreLib.dll", "mscorlib.dll", "netstandard.dll")]
subprocess.run([repo / ".dotnet/dotnet.exe", sdk, "-nologo", "-nostdlib", "-o", f"-out:{program}", *references, here / "Hello.cs"], check=True)
program.with_suffix(".runtimeconfig.json").write_text('{"runtimeOptions": {"tfm": "net%s.0", "framework": {"name": "Microsoft.NETCore.App", "version": "%s"}}}' % (framework.name.split(".")[0], framework.name))

clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean["DOTNET_MULTILEVEL_LOOKUP"] = "0"
ONE = {"DOTNET_ReadyToRun": "0", "DOTNET_InterpMode": "3", "DOTNET_InterpOneCompiler": "2"}
MODES = {"jit": {}, "one": ONE, "one, tiered": {**ONE, "DOTNET_InterpTieredCompilation": "1"},
         "one, optimized at the first call": {**ONE, "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1"}}


def start(settings):
    try:
        done = subprocess.run([host, program], env={**clean, **settings}, cwd=out, capture_output=True, text=True, errors="replace", timeout=600)
    except subprocess.TimeoutExpired:
        return "timeout", ""
    return f"0x{done.returncode & 0xffffffff:x}" if done.returncode != 100 else "100", done.stdout + done.stderr


bad = []
for name, settings in MODES.items():
    for i in range(1 if name == "jit" else 5):
        code, text = start(settings)
        ok = code == "100" and "caught 10" in text and "Hello World" in text
        print(f"{name}, run {i + 1}: {code}", " | ".join(text.split("\n"))[:200] if ok else text[-3000:], flush=True)
        if not ok:
            bad.append(f"{name}: {code}")
# Without the compiler of the interpreter the program must not start, otherwise the runs above were not interpreted
library = framework / libraries[3]
library.rename(library.with_suffix(".away"))
code, text = start(ONE)
print("control without", library.name, code, text[-600:])
if code == "100":
    bad.append("the control runs without the interpreter's compiler")
result("all runs print the text" if not bad else f"{len(bad)} runs fail: " + ", ".join(bad))
