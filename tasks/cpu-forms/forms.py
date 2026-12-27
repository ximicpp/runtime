"""forms.py REPO RESULTS: builds the forms of forms.sh here and compares them with run.sh"""
import os, pathlib, re, shutil, subprocess, sys

here, repo, results = pathlib.Path(__file__).resolve().parent, pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve()
out = results / "after"
out.mkdir(parents=True, exist_ok=True)
objects, product = (repo / f"artifacts/{d}/coreclr/linux.x64.Release" for d in ("obj", "bin"))
place = pathlib.Path("/home/runner/forms")
raw = out / "RESULTS"
FORMS = "L20 L23 func23 V23 V23o".split()


def finish(text, code):
    print(text, flush=True)
    (results / "after.txt").write_text(text)
    sys.exit(code)


def run(*command, env=None):
    print(">", *command, flush=True)
    code = subprocess.run([str(c) for c in command], cwd=repo, env={**os.environ, **(env or {})}).returncode
    if code:
        finish(f"RESULT: failed with exit code {code}: {' '.join(map(str, command))[:200]}", 1)


run("./build.sh", "-subset", "clr+libs", "-rc", "Release", "-lc", "Release", "-clang20", "-clrinterpreter", "-cmakeargs", "-DFEATURE_INTERPRETER=1", env={"CXXFLAGS": "-DINTERP_USE_HANDLER_FUNCTIONS=1"})
cache = (objects / "CMakeCache.txt").read_text(errors="replace")
print(*[l for l in cache.splitlines() if re.match(r"FEATURE_INTERPRETER:|HAVE_LTO_AND_PGO|CMAKE_CXX_COMPILER:|CMAKE_CXX_FLAGS:", l)], sep="\n", flush=True)
if not re.search(r"^FEATURE_INTERPRETER:\w+=(1|ON|TRUE)", cache, re.M):
    finish("RESULT: failed, this build has no interpreter", 1)
if not (objects / "jit/libclrjit_universal_interp_x64.so").exists():
    run("ninja", "-C", objects, "jit/libclrjit_universal_interp_x64.so")
libraries = next(iter(sorted((repo / "artifacts/bin/testhost").glob("net*-linux-Release-x64/shared/Microsoft.NETCore.App/*"))), None)
if not libraries:
    finish("RESULT: failed, no libraries", 1)
root = pathlib.Path("/home/runner/core_root")
shutil.copytree(libraries, root)
for file in product.iterdir():
    if file.is_file() and (file.suffix in (".dll", ".so") or file.name == "corerun"):
        shutil.copy2(file, root / file.name)
run("git", "status", "--short")
run("bash", here / "forms.sh", repo, objects, root, place)
subprocess.run([str(repo / ".dotnet/dotnet"), "build-server", "shutdown"], cwd=repo)
# The interpreter and the optimizer really run: with a wrong name of its library, the runtime stops
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
for form in FORMS:
    command = [str(place / f"roots/{form}/corerun"), str(place / "InterpreterBenchmarks.dll"), "1", "1"]
    good = subprocess.run(command, env={**clean, "DOTNET_InterpMode": "1", "DOTNET_InterpTieredCompilation": "1"}, capture_output=True, text=True)
    bad = subprocess.run(command, env={**clean, "DOTNET_InterpMode": "1", "DOTNET_InterpreterName": "missing-on-purpose"}, capture_output=True, text=True)
    print(f"{form}: exit code {good.returncode}, {len(good.stdout.splitlines())} lines; without the library of the interpreter {bad.returncode}", flush=True)
    if good.returncode not in (0, 100) or bad.returncode in (0, 100):
        finish(f"RESULT: failed, {form} doesn't run or doesn't use the interpreter: {(good.stdout + good.stderr)[-600:]}", 1)
for key in [k for k in os.environ if k.upper().startswith(("DOTNET_", "COMPLUS_"))]:
    del os.environ[key]
run("bash", here / "run.sh", place, raw, "6", env={"ONLY17": "1"})
print("LSCPU", (raw / "lscpu.txt").read_text(), "RAW TIMES", sep="\n")
for file in sorted(raw.glob("*-b-*.txt")):
    print("==", file.name, file.read_text(), sep="\n")
table = (raw / "table.txt").read_text()
(out / "summary.md").write_text("```\n" + table + "\n```\n")
if not re.search(r"^17 benchmarks 17 programs", table, re.M) or not re.search(r"different checksums: \[\]", table):
    finish("RESULT: failed, not all programs ran or the checksums differ\n" + table, 1)
finish("RESULT: measured, " + ", ".join(re.sub(r"\s+", " ", l.strip()[:15]).strip() for l in table.splitlines() if l.startswith("  ")), 0)
