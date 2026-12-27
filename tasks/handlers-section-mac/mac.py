"""mac.py REPO RESULTS: the interpreter's handlers in the Release library that Apple's compiler and linker make, without and with the change that
puts them into one section: where they are, the signature, and whether the runtime starts and runs the benchmarks' program"""
import os, pathlib, platform, re, subprocess, sys

repo, results = (pathlib.Path(x).resolve() for x in sys.argv[1:3])
here = pathlib.Path(__file__).resolve().parent
arch = "arm64" if platform.machine() == "arm64" else "x64"
product, objects = (repo / f"artifacts/{d}/coreclr/osx.{arch}.Release" for d in ("bin", "obj"))
(results / "after").mkdir(parents=True, exist_ok=True)
summary, distances, started = [], [], []


def say(text):
    print(text, flush=True)
    summary.append(text)


def finish(text, code):
    say(text)
    (results / "after.txt").write_text(text)
    (results / "after/summary.md").write_text("\n".join(summary) + "\n")
    sys.exit(code)


def run(*c):
    print(">", *c, flush=True)
    code = subprocess.run([str(x) for x in c], cwd=repo).returncode
    if code:
        finish(f"RESULT: failed with exit code {code}: {' '.join(map(str, c))[:150]}", 1)


def out(*c, **k):
    made = subprocess.run([str(x) for x in c], capture_output=True, text=True, errors="replace", **k)
    return made.returncode, made.stdout + made.stderr


def look(name):
    library = product / "libcoreclr.dylib"
    say(f"\n## {name}, {library.stat().st_size} bytes")
    sections = [(m[1], int(m[2], 16), int(m[3], 16)) for m in re.finditer(r"sectname (\S+)\s+segname __TEXT\s+addr (0x[0-9a-f]+)\s+size (0x[0-9a-f]+)", out("otool", "-l", library)[1])]
    say("- sections of __TEXT: " + ", ".join(f"{n} 0x{a:x} ({s} bytes)" for n, a, s in sections if s > 1000))
    symbols = []
    for file in (library, *product.glob("libcoreclr.dylib.dwarf"), *product.glob("libcoreclr.dylib.dSYM/Contents/Resources/DWARF/*")):
        symbols = sorted({(int(m[1], 16), m[2]) for m in re.finditer(r"^([0-9a-f]+) [tT] (.*\bHandler_\w+.*)$", out("nm", "-C", file)[1], re.M)})
        if symbols:
            say(f"- symbols from {file.name}")
            break
    if symbols:
        where = lambda x: next((n for n, a, s in sections if a <= x < a + s), "?")
        distance = (symbols[-1][0] - symbols[0][0]) / 2**20
        distances.append(f"{distance:.3f}")
        say(f"- {len(symbols)} handlers, first 0x{symbols[0][0]:x} in {where(symbols[0][0])}, last 0x{symbols[-1][0]:x} in {where(symbols[-1][0])}: {distance:.3f} MB of the 1 MB allowed")
    else:
        distances.append("unknown")
        say("- no symbols Handler_*")
    code, text = out("codesign", "--verify", "--strict", "--verbose=2", library)
    say(f"- codesign --verify --strict: exit code {code}, {' '.join(text.split())[:200]}")
    folder = results / "after" / ("root-" + str(len(distances)))
    subprocess.run(["cp", "-c", "-R", str(libraries), str(folder)], check=True)
    for f in product.iterdir():
        if f.is_file() and (f.suffix == ".dylib" or f.name == "corerun"):
            (folder / f.name).unlink(missing_ok=True)
            subprocess.run(["cp", str(f), str(folder / f.name)], check=True)
    env = {k: v for k, v in os.environ.items() if not k.startswith("DOTNET_")}
    code, text = out(folder / "corerun", program, "1", "1", env={**env, "DOTNET_InterpMode": "3", "DOTNET_InterpreterName": "missing-on-purpose"})
    proof = "Failed to load interpreter" in text
    code, text = out(folder / "corerun", program, "20", "3", env={**env, "DOTNET_InterpMode": "3", "DOTNET_InterpTieredCompilation": "1"})
    rows = sum(l.count("\t") == 3 for l in text.splitlines())
    started.append(proof and rows == 17 and code in (0, 100))
    say(f"- the interpreter is {'used' if proof else 'NOT PROVED'}; the 17 benchmarks with InterpMode=3: {rows} ran, exit code {code} {'' if rows == 17 else text[-600:]}")
    subprocess.run(["rm", "-rf", str(folder)])


say(out("sw_vers")[1].strip() + "\n" + out("clang", "--version")[1].splitlines()[0] + "\n" + " | ".join(out("ld", "-v")[1].splitlines()[:2]))
run("./build.sh", "-s", "clr+clr.interpjit+libs", "-rc", "Release", "-lc", "Release", "-arch", arch, "/p:FeatureInterpreter=true")
libraries = next(iter(sorted((repo / "artifacts/bin/testhost").glob("net*-osx-Release-*/shared/Microsoft.NETCore.App/*"))))
program = results / "after/InterpreterBenchmarks.dll"
csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
run(repo / ".dotnet/dotnet", "exec", csc, "-nologo", "-optimize+", "-langversion:preview", f"-out:{program}", *(f"-r:{f}" for f in (repo / "artifacts/bin/microsoft.netcore.app.ref/ref").glob("net*/*.dll")), repo / "src/tests/JIT/interpreter/Benchmarks/InterpreterBenchmarks.cs")
look("Head of the change")
run("git", "apply", here / "handlers-section.diff")
run("ninja", "-C", objects, "install")
look("Handlers in one section")
finish(f"RESULT: distance in MB without and with one section: {', '.join(distances)}; starts and runs: {started}", 0 if all(started) else 1)
