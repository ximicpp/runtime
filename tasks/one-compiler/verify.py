"""The interpreter with the JIT as its only compiler. Runs tests with purerun.py, which repeats each failure with the native JIT.
The build has both compilers (then the first one is switched off) or, without --both, only the JIT"""
import argparse, hashlib, pathlib, re, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument("--" + name, required=True)
p.add_argument("--both", action="store_true", help="a build with both compilers")
p.add_argument("--only", default="", help="regular expression for the names of the tests")
p.add_argument("--list", action="store_true", help="the tests of cs.list")
p.add_argument("--il", action="store_true", help="the IL tests of the repository")
p.add_argument("--static", action="store_true", help="the compiler is linked into the runtime, there is no native JIT to compare with")
p.add_argument("--shard", default="1/1")
p.add_argument("--modes", default="count,full")
p.add_argument("--at-least", type=int, default=1, metavar="TESTS")
p.add_argument("--timeout", default="900")
a = p.parse_args()
here, root, out = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.core_root), pathlib.Path(a.out) / a.phase
out.mkdir(parents=True, exist_ok=True)


def result(text):
    print("RESULT:", text)
    sys.exit(not text.startswith("all"))


found = [f for f in sorted((pathlib.Path(a.repo) / "artifacts/bin/coreclr").glob("*.*.*/*clrjit_universal_interp_*")) if f.suffix in (".dll", ".so", ".dylib")]
if bool(found) == a.static:
    result("wrong build, the interpreter's JIT is " + ("a library" if found else "missing"))
products = found[0].parent if found else next((pathlib.Path(a.repo) / "artifacts/bin/coreclr").glob("*.*.*/*coreclr.*")).parent
for f in products.glob("*"):
    if re.fullmatch(r"(lib)?(coreclr|clrjit|clrinterpreter|clrjit_universal_interp_\w+)\.(dll|so|dylib)", f.name):
        print(f.name, f.stat().st_size, hashlib.sha256(f.read_bytes()).hexdigest(), flush=True)
        (root / f.name).unlink(missing_ok=True)
        shutil.copy2(f, root / f.name)
first = [str(f) for folder in (products, root) for f in folder.glob("*clrinterpreter.*") if f.suffix in (".dll", ".so", ".dylib")]
if len(first) != (2 if a.both else 0):
    result(f"wrong build, the first compiler: {first or 'missing'}")
command = [sys.executable, "-u", str(here / "purerun.py"), str(out / "runs.tsv"), "--root", str(root), *(["--il", str(pathlib.Path(a.tests) / "il")] if a.il else ["--tests", a.tests]), "--modes", a.modes,
           "--only", a.only, "--shard", a.shard, "--known", str(here / "known.txt"), "--jobs", "4", "--timeout", a.timeout]
if a.list:
    command += ["--list", str(here / "cs.list")]
lines = []
process = subprocess.Popen(command, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, encoding="utf-8", errors="replace")
for line in process.stdout:
    print(line, end="", flush=True)
    lines.append(line.rstrip("\n"))
code = process.wait()
(out / "purerun.txt").write_text("\n".join(lines), encoding="utf-8")
count = next((re.match(r"(\d+) tests, (\d+) runs", l) for l in lines if re.match(r"\d+ tests, \d+ runs", l)), None)
new = [l.replace("ONLY THE ORIGINAL COMPILER PASSES, the native JIT fails too:", "ONLY HERE").split(" ") for l in lines if l.startswith(("ONLY HERE", "ONLY THE ORIGINAL"))]
if not count or code not in (0, 1) or bool(code) != bool(new):
    result(f"the runs did not end, exit code {code}")
rows = [l.rstrip("\n").split("\t") for l in open(out / "runs.tsv", encoding="utf-8")]
print("FALLBACKS AND ASSERTIONS", *["\t".join(r) for r in rows if len(r) > 4 and re.search("Interpreter|Assert", r[4])][:200], sep="\n")
print("NOT 100", *["\t".join(r) for r in rows if r[2] != "100"], sep="\n")
for r in new[:40]:
    name = out / "runs.logs" / f"{r[2]}.{r[3]}.log"
    if name.exists():
        print(f"=== {r[2]} {r[3]}", name.read_text(errors="replace")[-3000:], sep="\n")
if a.list:
    names = {r[0] for r in rows}
    wanted = [l.strip().split("\t")[0] for l in open(here / "cs.list", encoding="utf-8") if l.strip()]
    print(f"{len(wanted)} tests in the list, {len(names)} ran in part {a.shard}")
if a.static:
    print("The libraries of the runtime:", *sorted(f.name for f in root.glob("*") if re.search("clrjit|clrinterp|coreclr", f.name)))
    bad = sorted({(r[0], r[1]) for r in rows if r[1] not in ("jit", "old") and r[2] != "100"})
    print("STATIC, NOT 100", *["\t".join(b) for b in bad], sep="\n")
    result(f"{'all' if not bad else len(bad)} of {count[2]} runs " + ("pass" if not bad else "fail"))
if int(count[1]) < a.at_least:
    result(f"only {count[1]} tests")
result(f"all {count[2]} runs pass, or fail with the native JIT too, or are known" if not new else f"{len(new)} of {count[2]} runs fail only here: " + ", ".join(r[2] + "/" + r[3] for r in new[:30]))
