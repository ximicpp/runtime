"""Checks the Release build of v11.0.1 with the interpreter bytecode generator: first the files and the check programs, then the IL tests of the repo."""
import argparse, pathlib, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
here, repo, out = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo), pathlib.Path(a.out)
checks, tests, made = out / a.phase, out / "iltests", out.parent / "interp-11.0.1"


def run(script, *arguments):
    process = subprocess.Popen([sys.executable, "-u", str(here / script), *map(str, arguments)], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    last = "RESULT: no result"
    for line in process.stdout:
        # Only the last line of this script may start with RESULT
        last = line.strip() if line.startswith("RESULT") else last
        print(line.replace("RESULT", "Result", 1) if line.startswith("RESULT") else line, end="", flush=True)
    return process.wait(), last.removeprefix("RESULT: ")


codes, texts = [], []
code, text = run("prepare/prepare.py", "--repo", repo, "--dest", made, "--out", checks)
codes.append(code)
texts.append(text)
if (made / "VERSION.json").exists():
    shutil.copy2(made / "VERSION.json", out)
if (made / "run").exists():
    ilasm = next((f for f in (repo / "artifacts/bin/coreclr/windows.x64.Release").rglob("ilasm.exe")), None)
    if ilasm:
        # 2461 tests have a [Fact] in v11.0.1. One of them can't be assembled on its own
        code, text = run("iltests/iltests.py", "--repo", repo, "--core-root", made / "run", "--ilasm", ilasm, "--sdk", repo / ".dotnet", "--out", tests, "--at-least", 2400)
        for name in ("projects", "lib"):
            shutil.rmtree(tests / name, ignore_errors=True)
        with open(checks / "summary.md", "a", encoding="utf-8") as f:
            f.write("\n## IL tests\n\n" + ((tests / "summary.md").read_text(encoding="utf-8") if (tests / "summary.md").exists() else text) + "\n")
    else:
        code, text = 1, "ilasm.exe is not in the output of the build"
    codes.append(code)
    texts.append(text)
print("RESULT: " + ("; ".join(texts) if not any(codes) else "FAILED: " + "; ".join(texts)))
sys.exit(any(codes))
