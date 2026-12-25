"""The build with the fix is done. Takes the fix back and builds the runtime again, that has to fail with the warning C4714 in prestub.cpp."""
import argparse, pathlib, re, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
repo, out = pathlib.Path(a.repo).resolve(), pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True)
objects = next((repo / "artifacts/obj/coreclr").glob("windows.*.Release"))
arch = objects.name.split(".")[1]
library = objects / "dlls/mscoree/coreclr/coreclr.dll"
cache = (objects / "CMakeCache.txt").read_text(errors="replace")
interpreter = re.findall(r"^FEATURE_INTERPRETER\b.*$", cache, re.M)


def build(name):
    script = out / f"{name}.cmd"
    script.write_text(f'call "{repo}\\eng\\native\\init-vs-env.cmd" {arch}\nninja -C "{objects}" coreclr\nexit /b %ERRORLEVEL%\n')
    r = subprocess.run(["cmd", "/d", "/c", str(script)], cwd=repo, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    (out / f"{name}.log").write_text(r.stdout, encoding="utf-8")
    print(name, "exit code", r.returncode, *r.stdout.splitlines()[-15:], sep="\n", flush=True)
    return r.returncode, r.stdout


checks = {"the option is on": bool(interpreter) and interpreter[0].endswith(("=1", "=ON", "=TRUE", "=true", "=True")), "with the fix: coreclr.dll is built": library.exists()}
subprocess.run(["git", "checkout", "HEAD~1", "--", "src/coreclr/vm/prestub.cpp"], cwd=repo, check=True)
code, text = build("without-the-fix")
messages = [l.strip()[:300] for l in text.splitlines() if re.search(r"C4714|C2220|LNK\d+", l)]
checks["without the fix: the build fails with C4714"] = code != 0 and "C4714" in text
subprocess.run(["git", "checkout", "HEAD", "--", "src/coreclr/vm/prestub.cpp"], cwd=repo, check=True)
checks["with the fix again: the build succeeds"] = build("with-the-fix")[0] == 0
bad = [n for n, ok in checks.items() if not ok]
result = f"RESULT: all {len(checks)} checks pass" if not bad else "RESULT: NOT as expected: " + "; ".join(bad)
(out / "summary.md").write_text("\n".join([*(f"- {'ok' if ok else 'NOT ok'}: {n}" for n, ok in checks.items()), f"- {interpreter}", "", "Messages without the fix:", "", *(f"    {m}" for m in messages[:10]), "", result, ""]), encoding="utf-8")
print(result)
