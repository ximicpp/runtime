"""run.py REPO RESULTS ARCHITECTURE [CONFIGURATION]: the change as it is. The size of the new library, and whether the changed files give warnings"""
import gzip, os, pathlib, re, subprocess, sys

repo, results, arch = pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve(), sys.argv[3]
flavor = sys.argv[4] if len(sys.argv) > 4 else "Release"
out = results / "after"
out.mkdir(parents=True, exist_ok=True)
os.environ["MSBUILDDISABLENODEREUSE"] = "1"


def run(*command):
    command = command[0] if len(command) == 1 else command  # one string: with its own quotes
    print(">", command, flush=True)
    lines, q = [], subprocess.Popen(command, cwd=repo, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    for line in q.stdout:
        print(line, end="", flush=True)
        lines.append(line.strip())
    return q.wait(), lines


interp = arch != "x86"
LINUX = sys.platform == "linux"
code, lines = run("./build.sh", "-s", "clr.runtime+clr.interpjit", "-rc", flavor, "-lc", "Release", "-arch", arch, "/p:FeatureInterpreter=true") if LINUX else run("cmd", "/d", "/c", "build.cmd", "-s", "clr.runtime+clr.interpjit" if interp else "clr.runtime", "-rc", flavor, "-lc", "Release", "-arch", arch, *(["/p:FeatureInterpreter=true"] if interp else []))
texts = [f"{arch} {flavor}: {'build.sh' if LINUX else 'build.cmd'} ended with {code}"]
if interp and not code and not LINUX:
    second, more = run(f'cmd /d /c src\\coreclr\\build-runtime.cmd -{arch} -{flavor.lower()} -component interpjit -cmakeargs "-DFEATURE_INTERPRETER=1"')
    texts.append(f"build-runtime.cmd -component interpjit ended with {second}")
    lines, code = lines + more, code or second
warnings = list(dict.fromkeys(l[:300] for l in lines if re.search(r"warning (C|LNK|CMake|MSB)\d*|CMake Warning|error (C|LNK|MSB)\d+|: (warning|error): ", l)))
product = repo / f"artifacts/bin/coreclr/{'linux' if LINUX else 'windows'}.{arch}.{flavor}"
for f in sorted([*product.glob("clrjit*.dll"), *product.glob("clrinterpreter.dll"), *product.glob("libclrjit*.so"), *product.glob("libclrinterpreter.so")]):
    data = f.read_bytes()
    texts.append(f"{f.name}: {len(data)} bytes, gzip -9 {len(gzip.compress(data, 9))}")
library = [*product.glob("clrjit_universal_interp_*.dll"), *product.glob("libclrjit_universal_interp_*.so")]
texts.append(f"warnings and errors: {warnings or 'none'}")
good = not code and bool(library) == interp and not any("error" in w for w in warnings)
result = f"RESULT: {'compiled' if good else 'NOT as expected'}, " + "; ".join(texts)
(out / "summary.md").write_text("\n".join("- " + t for t in texts) + "\n", encoding="utf-8")
(results / "after.txt").write_text(result, encoding="utf-8")
print(result)
sys.exit(not good)
