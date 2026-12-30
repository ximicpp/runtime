"""Code ranges of unloaded assemblies. Checked: the 14 unload tests in the official settings, the failures are counted. --program: Method118.cs, Release, 5 runs of 30 s"""
import argparse, collections, hashlib, os, pathlib, platform, re, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--program", action="store_true")
p.add_argument("--three", action="store_true", help="three more tests, only in the setting normal")
a = p.parse_args()
here, repo, root, tests = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
git = lambda *c: subprocess.run(["git", *c], cwd=repo, capture_output=True, text=True).stdout.strip()
lines = [f"- {platform.platform()}, {platform.processor()}, {os.cpu_count()} CPUs, {'Checked' if 'Checked' in str(tests) else 'Release'}, phase {a.phase}",
         f"- coreclr.dll sha256 {hashlib.sha256((root / 'coreclr.dll').read_bytes()).hexdigest()}, sources of src/coreclr/vm: tree {git('write-tree', '--prefix=src/coreclr/vm/')}"]
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
if a.program:
    csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
    (out / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in root.glob("System*.dll") if ".Native" not in f.name))
    subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-warn:0", "-langversion:preview", f"-out:{out / 'Method118.dll'}", f"@{out / 'refs.rsp'}", str(here / "Method118.cs")], check=True)
    ends = []
    for k in range(5):
        began = time.time()
        q = subprocess.Popen([str(root / "corerun.exe"), str(out / "Method118.dll")], env={**clean, "CORE_ROOT": str(root), "DOTNET_DbgEnableMiniDump": "0"}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
        try:
            text, _ = q.communicate(timeout=30)
            ends.append(f"{q.returncode:#x} after {time.time() - began:.1f} s")
        except subprocess.TimeoutExpired:
            q.kill()
            text, _ = q.communicate()
            ends.append("still runs after 30 s")
        print(f"=== run {k + 1}: {ends[-1]}", text[-3000:], "=== END", sep="\n", flush=True)
    crashed = sum("after" in e and "still" not in e for e in ends)
    lines.append(f"- Method118, 5 runs: {ends}")
    result = f"RESULT: {crashed} of 5 runs crash"
else:
    tests_file, count = ("three-more-tests.txt", 3) if a.three else ("tests-unload.txt", 14)
    settings = "normal" if a.phase == "before" or a.three else "normal|no_tiered_compilation|interpmode1|interpmode3|jitstress2|gcstress0x3|gcstress0xc|crossgen2"
    q = subprocess.Popen([sys.executable, "-u", str(here / "official3.py"), "-j", "4", "-r", settings, "-o", str(out / "runs"), "-t", "2400", "--repo", str(repo), "--tests", str(tests), f"{a.phase}={root}", "--", f"@{here / tests_file}"], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    text = ""
    for line in q.stdout:
        print(line, end="", flush=True)
        text += line
    q.wait()
    rows = re.findall(r"^(\S+)\s+\S+\s+right\s+(\d+), skipped\s+(\d+), fails\s+(\d+)", text, re.M)
    right, skipped, fails = (sum(int(r[i]) for r in rows) for i in (1, 2, 3))
    failing, at_assert = [r[0] for r in rows if int(r[3])], set()
    for f in sorted((out / "runs").glob("*.txt")):
        t = f.read_text(errors="replace")
        name = f.name.split(".")[0]
        if "SysIsSuspended" in t:
            at_assert.add(name)
        if name in failing and ("SysIsSuspended" in t or "FAILED" in t or "Assert" in t):
            print(f"=== {f.name}", t[-3500:], "=== END", sep="\n", flush=True)
    lines += [f"- {l}" for l in text.splitlines() if l.strip()]
    lines.append(f"- tests that fail: {len(failing)} of {len(rows)} {failing}; at the assert SysIsSuspended: {len(at_assert)} {sorted(at_assert)}")
    if len(rows) != count or right + fails == 0:
        result = f"RESULT: NOT complete, {len(rows)} of {count} tests"
    else:
        result = f"RESULT: {len(failing)} of {count} tests fail, {len(at_assert)} at the assert; {right} right, {skipped} skipped, {fails} fails"
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print("\n".join([*lines, result]))
