"""fpr.py REPO: compiled code (lib.cs) keeps doubles in callee-saved registers while interpreted code (main.cs) below it throws and catches.
The output has to be the same as without the interpreter. Run after tests.py, whose functions compile the two files"""
import os, pathlib, re, subprocess
tools = pathlib.Path(__file__).with_name("tests.py")
exec(tools.read_text(encoding="utf-8").split("shutil.rmtree(W, True)")[0], globals())
make("fpr", J(H, "fpr", "lib.cs"), J(H, "fpr", "main.cs"))
folder = J(W, "fpr")


def start(name, **env):
    q = subprocess.run([CORERUN, "main.dll", "3", "mt"], cwd=folder, env={**clean, "CORE_ROOT": ROOT, "DOTNET_DbgEnableMiniDump": "0", **{"DOTNET_" + k: v for k, v in env.items()}}, stdin=subprocess.DEVNULL, capture_output=True, text=True, errors="replace", timeout=1200)
    pathlib.Path(O, f"fpr-{name}.txt").write_text(q.stdout + "\n--- stderr\n" + q.stderr, encoding="utf-8")
    return q.returncode, q.stdout, q.stderr


listing = pathlib.Path(O, "fpr-disassembly.txt")
code, wanted, _ = start("jit")
start("listing", ReadyToRun="0", TieredCompilation="0", JitDisasm="Run RunF RunV C", JitStdOutFile=str(listing))
saved = {}
for part in (listing.read_text(errors="replace") if listing.exists() else "").split("; Assembly listing for method ")[1:]:
    saved[part.split("(")[0]] = sorted({int(x) for x in re.findall(r"movaps\s+xmmword ptr \[[^\]]*\], xmm(\d+)", part.split("G_M")[1] if "G_M" in part else "")})
print("registers xmm that the compiled methods save:", saved)
lines = wanted.splitlines()
print(f"without the interpreter: exit code {code}, {len(lines)} lines")
bad = [] if code == 100 and len(lines) == 108 else ["jit"]
if not any(x >= 6 for v in saved.values() for x in v):
    bad.append("no method saves xmm6 to xmm15")
for m, th in (("0", None), ("1", None), ("1", "40"), ("1", "1"), ("2", "20")):
    name = f"{m}-{th or 'default'}"
    code, text, errors = start(name, InterpMode="1", InterpTieredCompilation=m, **({"InterpTieringThreshold": th} if th else {}))
    other = sum(x != y for x, y in zip(text.splitlines(), lines)) + abs(len(text.splitlines()) - len(lines))
    good = code == 100 and other == 0
    print(f"{'ok  ' if good else 'BAD '} fpr InterpTieredCompilation={m} InterpTieringThreshold={th}: exit code {code}, {other} of {len(lines)} lines differ, {errors.strip()[-300:]}", flush=True)
    if not good:
        bad.append(name)
print(f"FPR: {'all right' if not bad else 'NOT as expected ' + str(bad)}")
sys.exit(bool(bad))
