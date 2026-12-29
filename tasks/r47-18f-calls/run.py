"""run.py REPO RESULTS tests|speed, x64, Release
tests: package/tests.py and the programs of the folder JIT/interpreter/Optimizer
speed: package/bench.py compares this build (new) with one without the direct calls for Windows (old)"""
import hashlib, os, pathlib, platform, re, shutil, subprocess, sys, time

repo, results, KIND = pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve(), sys.argv[3]
package, out = pathlib.Path(__file__).resolve().parent / "package", results / "after"
out.mkdir(parents=True, exist_ok=True)
os.environ["MSBUILDDISABLENODEREUSE"] = "1"
started, summary = time.time(), []


def say(text):
    text = f"{text} ({(time.time() - started) / 60:.0f} min)"
    print(text, flush=True)
    summary.append("- " + text)


def finish(text, code):
    print(text, flush=True)
    (results / "after.txt").write_text(text, encoding="utf-8")
    (out / "summary.md").write_text("\n".join(summary) + "\n", encoding="utf-8")
    sys.exit(code)


def run(*command, fatal=True):
    print(">", *command, flush=True)
    lines, q = [], subprocess.Popen([str(c) for c in command], cwd=repo, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    for line in q.stdout:
        print(line, end="", flush=True)
        lines.append(line.rstrip())
    if q.wait() and fatal:
        errors = list(dict.fromkeys(l.strip()[:300] for l in lines if re.search(r"\berror\b", l)))
        summary.extend("- " + e for e in errors[:40])
        objects = repo / "artifacts/obj/coreclr/windows.x64.Release"
        if (objects / "build.ninja").exists():
            # All errors of the native code in one run, not only those of the first files
            script = repo / "artifacts/errors.cmd"
            script.write_text(f'call "{repo}\\eng\\native\\init-vs-env.cmd" x64\nninja -C "{objects}" -k 0\n')
            text = subprocess.run(["cmd", "/d", "/c", str(script)], cwd=repo, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace").stdout
            (out / "ninja.log").write_text(text, encoding="utf-8")
            summary.append("All errors of the native code:")
            errors = list(dict.fromkeys(l.strip()[:300] for l in text.splitlines() if re.search(r"error [A-Z]+\d+|FAILED:", l)))
            print(*errors, sep="\n", flush=True)
        finish(f"RESULT: failed, {command[0]} ended with {q.returncode}, {len(errors)} errors", 1)
    return q.returncode, lines


def build(subset):
    run("powershell", "-ExecutionPolicy", "ByPass", "-NoProfile", "-Command", f"& .\\eng\\common\\build.ps1 -msbuildMultiThreaded 0 -restore -build /p:Subset={subset} /p:RuntimeConfiguration=Release /p:LibrariesConfiguration=Release /p:TargetArchitecture=x64 /p:FeatureInterpreter=true; exit $LASTEXITCODE")
    text = (repo / "artifacts/obj/coreclr/windows.x64.Release/CMakeCache.txt").read_text(errors="replace")
    if not re.search(r"^FEATURE_INTERPRETER:\w+=(1|ON|TRUE)", text, re.M):
        finish("RESULT: failed, this Release build has no interpreter", 1)
    say(f"built {subset}, with the interpreter")


git = lambda *c: subprocess.run(["git", *c], cwd=repo, capture_output=True, text=True, check=True).stdout.strip()
digest = lambda f: hashlib.sha256(f.read_bytes()).hexdigest()[:16]
tests, tree = repo / "artifacts/tests/coreclr/windows.x64.Release", r"JIT\interpreter\Optimizer"
say(f"{platform.platform()}, {os.environ.get('PROCESSOR_IDENTIFIER')}, {os.cpu_count()} CPUs, tree {git('rev-parse', 'HEAD^{tree}')}")
build("clr+clr.interpjit+libs")
run("cmd", "/d", "/c", r"src\tests\build.cmd", "x64", "release", "tree", tree, "priority", "1")
root = tests / "Tests/Core_Root"
say("built the tests")
COMPILER = "clrjit_universal_interp_x64.dll"
if not (root / COMPILER).exists():
    finish(f"RESULT: failed, no {COMPILER} in Core_Root", 1)


def folder_tests():
    """All programs of the folder with their own scripts, one after the other"""
    env = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
    env.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
    scripts = sorted(f for f in (tests / tree).rglob("*.cmd") if "obj" not in f.parts)
    bad = []
    for f in scripts:
        t = time.time()
        try:
            r = subprocess.run(["cmd", "/d", "/c", str(f)], cwd=f.parent, env={**env, **({"DOTNET_TieredCompilation": "0"} if f.stem == "InterpreterGcLifetime" else {})}, stdin=subprocess.DEVNULL, capture_output=True, text=True, errors="replace", timeout=1200)
            code, text = r.returncode, r.stdout + r.stderr
        except subprocess.TimeoutExpired as e:
            code, text = "timeout", (e.stdout or b"").decode(errors="replace")
        good = code == 0 and "END EXECUTION - PASSED" in text and not re.search("(?i)skipping execution", text)
        (out / f"folder-{f.stem}.txt").write_text(text, encoding="utf-8")
        print(f"{'ok  ' if good else 'BAD '} {f.stem} {time.time() - t:.0f} s, exit code {code}" + ("" if good else "\n" + text[-3000:]), flush=True)
        if not good:
            bad.append(f.stem)
    say(f"the folder's own tests: {len(scripts)} programs, bad {bad}")
    return bad if scripts else ["no program found"]


if KIND == "build":
    product = repo / "artifacts/bin/coreclr/windows.x64.Release"
    for f in ("coreclr.dll", "clrinterpreter.dll", COMPILER, "PDB/coreclr.pdb"):
        say(f"{f}: {(product / f).stat().st_size} bytes, sha256 {digest(product / f)}" if (product / f).exists() else f"{f}: missing")
    finish("RESULT: built", 0)
if KIND == "tests":
    code, lines = run(sys.executable, "-u", package / "tests.py", repo, fatal=False)
    fpr, fpr_lines = run(sys.executable, "-u", package / "fpr.py", repo, fatal=False)
    if (package / "out").exists():
        shutil.copytree(package / "out", out / "out", dirs_exist_ok=True)
    direct = [l for l in lines if "8 double / 9 double" in l]
    summary.extend("- " + l for l in lines if l.startswith("BAD") or l in direct)
    last = next((l for l in reversed(lines) if l.startswith("RESULT")), "RESULT: no result")
    summary.extend("- " + l for l in fpr_lines[-10:])
    bad = folder_tests() + (["fpr"] if fpr else [])
    # 585 operations with matrices, quaternions, planes and vectors: matrix/README.md
    matrix = package.parent / "matrix"
    csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
    (matrix / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in root.glob("System*.dll") if ".Native" not in f.name))
    run(repo / ".dotnet/dotnet.exe", "exec", csc, "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-unsafe+", "-warn:0", "-langversion:preview", f"-out:{matrix / 'matrix-operations.dll'}", f"@{matrix / 'refs.rsp'}", matrix / "matrix-operations.cs", matrix / "util.cs")
    wrong, matrix_lines = run(sys.executable, "-u", matrix / "run.py", root / "corerun.exe", matrix / "matrix-operations.dll", fatal=False)
    summary.extend("- matrix: " + l for l in matrix_lines)
    if wrong:
        bad.append("matrix operations")
    good = code == 0 and last == "RESULT: 49 ok, 0 bad" and len(direct) == 2 and direct[1].endswith("DIRECT") and not bad
    finish(f"RESULT: {'all right' if good else 'NOT as expected'}, {last[8:]}, exit code {code}, {direct[-1:] or 'no table'}, bad in the folder: {bad}", not good)
roots = {n: pathlib.Path("C:/") / n for n in ("old", "new")}
for folder in roots.values():
    shutil.copytree(root, folder)
run("git", "apply", "--index", package / "without-windows-calls.patch")
say(f"old: tree {git('write-tree')}, {git('diff', '--cached', '--shortstat')}")
build("clr.runtime+clr.interpjit")  # the change is also in the compiler for bytecode, which clr.runtime alone does not build
product = repo / "artifacts/bin/coreclr/windows.x64.Release"
for f in [product / "coreclr.dll", product / "clrinterpreter.dll", *product.glob("clrjit*.dll")]:
    shutil.copy2(f, roots["old"] / f.name)
    say(f"{f.name}: old {digest(f)}, new {digest(roots['new'] / f.name) if (roots['new'] / f.name).exists() else 'none'}")
if any(digest(roots["old"] / n) == digest(roots["new"] / n) for n in ("coreclr.dll", COMPILER)):
    finish("RESULT: failed, a library of the two runtimes is equal", 1)
code, lines = run(sys.executable, "-u", package / "bench.py", repo, roots["old"], roots["new"], fatal=False)
for f in (package / "bench-out").glob("*/results/*"):
    target = out / "bench-out" / f.relative_to(package / "bench-out")
    target.parent.mkdir(parents=True, exist_ok=True)
    shutil.copy2(f, target)
start = next((i for i, l in enumerate(lines) if "new / old" in l), len(lines))
summary.extend(["", "```", *lines[start:], "```"])
last = next((l for l in reversed(lines) if l.startswith("RESULT")), "RESULT: no result")
finish(f"RESULT: {'complete' if code == 0 else 'NOT complete'}, {last[8:]}, " + ", ".join(l for l in lines if l.startswith("median")), code)
