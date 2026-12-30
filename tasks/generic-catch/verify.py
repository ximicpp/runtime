"""run177.py with both builds: before keeps the runtime of main, after compares. Then the group of the new test with DOTNET_TieredCompilation=0"""
import argparse, os, pathlib, platform, re, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
here, repo, root, tests = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
top = pathlib.Path(a.out).resolve()
out = top / a.phase
out.mkdir(parents=True, exist_ok=True)
main, lines, bad = top / "Core_Root_main", [f"- {platform.platform()}, {platform.processor()}, {os.cpu_count()} CPUs"], []
for f in ("clrjit.dll", *sorted(str(x.relative_to(root)) for x in (root / "crossgen2").glob("clrjit*.dll"))):
    print(a.phase, f, (root / f).stat().st_size, flush=True)
sources = subprocess.run(["git", "hash-object", "src/coreclr/jit/jiteh.cpp"], cwd=repo, capture_output=True, text=True).stdout.strip()
print(f"SOURCE of the JIT, {a.phase}: jiteh.cpp is blob {sources}, base", subprocess.run(["git", "rev-parse", "HEAD~1"], cwd=repo, capture_output=True, text=True).stdout.strip(), "differs from it in src/coreclr:", subprocess.run(["git", "diff", "--stat", "HEAD~1", "--", "src/coreclr"], cwd=repo, capture_output=True, text=True).stdout.strip() or "nothing", flush=True)
if a.phase == "before":
    shutil.copytree(root, main)
    result = "RESULT: kept"
else:
    same = [f for f in ("clrjit.dll", *(str(x.relative_to(root)) for x in (root / "crossgen2").glob("clrjit*.dll"))) if (root / f).read_bytes() == (main / f).read_bytes()]
    if same:
        bad.append(f"equal in both builds: {same}")
    q = subprocess.run([sys.executable, "-u", str(here / "run177.py"), "--dotnet", str(repo / ".dotnet"), "--tests", str(repo / "src/tests"), f"main={main}", f"fix={root}", "-j", "3", "-o", str(out / "out")], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    print(q.stdout, flush=True)
    lines += [f"- {l}" for l in q.stdout.splitlines()]
    if q.returncode or "no failure with the change" not in q.stdout or "left out" in q.stdout:
        bad.append("run177.py")
    script = next(f for f in tests.rglob("Regression_ro_2.cmd") if "obj" not in f.relative_to(tests).parts)
    clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
    for title, core in (("fix", root), ("main", main)):
        folder = pathlib.Path(rf"C:\g\{title}")
        shutil.copytree(script.parent, folder)
        q = subprocess.run(["cmd", "/d", "/c", str(folder / script.name)], cwd=folder, env={**clean, "CORE_ROOT": str(core), "CORE_LIBRARIES": str(core), "DOTNET_TieredCompilation": "0", "DOTNET_DbgEnableMiniDump": "0"}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
        passed, failed = re.findall(r"Passed test: (.*)", q.stdout), re.findall(r"Failed test: (.*)", q.stdout)
        lines.append(f"- Regression_ro_2, TieredCompilation=0, {title}: exit code {q.returncode}, {len(passed)} passed, {len(failed)} failed {failed[:10]}, the new test {'passed' if any('GenericCatchInUnreachableCode' in x for x in passed) else 'did NOT pass'}")
        print(f"=== group, {title}", q.stdout[-3000:], "=== END", sep="\n", flush=True)
        if title == "fix" and (failed or q.returncode not in (0, 100) or not any("GenericCatchInUnreachableCode" in x for x in passed)):
            bad.append("the group")
    result = f"RESULT: {'all right with the change' if not bad else f'NOT as expected: {bad}'}"
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print("\n".join([*lines, result]))
sys.exit(bool(bad))
