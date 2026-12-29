"""run.py REPO RESULTS: compiles the public commit without any change, Release with the interpreter, and lists warnings and errors"""
import os, pathlib, re, subprocess, sys

repo, results = pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve()
out = results / "after"
out.mkdir(parents=True, exist_ok=True)
os.environ["MSBUILDDISABLENODEREUSE"] = "1"
for command in (["git", "log", "-1", "--format=%H %s"], ["git", "status", "--short", "--untracked-files=no"], ["git", "rev-parse", "HEAD^{tree}"]):
    print(">", *command, flush=True)
    subprocess.run(command, cwd=repo)
command = ["cmd", "/d", "/c", "build.cmd", "-s", "clr.runtime", "-rc", "Release", "-lc", "Release", "-arch", "x64", "/p:FeatureInterpreter=true"]
print(">", *command, flush=True)
lines, q = [], subprocess.Popen(command, cwd=repo, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
for line in q.stdout:
    print(line, end="", flush=True)
    lines.append(line.strip())
code = q.wait()
found = list(dict.fromkeys(l for l in lines if re.search(r"(warning|error) (C|LNK|MSB)\d+|compiler identification", l)))
result = f"RESULT: build.cmd ended with {code}, " + ("compiled" if not code else "stopped")
(out / "summary.md").write_text("\n".join("- " + t for t in [*found, result]) + "\n", encoding="utf-8")
(results / "after.txt").write_text(result, encoding="utf-8")
print(*found, result, sep="\n")
sys.exit(bool(code))
