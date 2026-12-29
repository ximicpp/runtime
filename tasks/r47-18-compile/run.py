"""run.py REPO RESULTS ARCHITECTURE: compiles the runtime with the interpreter and its optimizer in Release; all warnings and errors of the compilers"""
import os, pathlib, re, subprocess, sys

repo, results, arch = pathlib.Path(sys.argv[1]).resolve(), pathlib.Path(sys.argv[2]).resolve(), sys.argv[3]
out = results / "after"
out.mkdir(parents=True, exist_ok=True)
os.environ["MSBUILDDISABLENODEREUSE"] = "1"
command = ["cmd", "/d", "/c", "build.cmd", "-s", "clr.runtime+clr.interpjit", "-rc", "Release", "-lc", "Release", "-arch", arch, "/p:FeatureInterpreter=true"]
print(">", *command, flush=True)
lines, q = [], subprocess.Popen(command, cwd=repo, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
for line in q.stdout:
    print(line, end="", flush=True)
    lines.append(line.strip())
code = q.wait()
found = list(dict.fromkeys(l[:500] for l in lines if re.search(r"(warning|error) (C|LNK|A|D|MSB)\d+|CXX compiler identification", l)))
made = {f.name: f.stat().st_size for f in sorted((repo / f"artifacts/bin/coreclr/windows.{arch}.Release").glob("*.dll")) if re.match("coreclr|clrjit|clrinterpreter", f.name)}
result = f"RESULT: {'compiled' if not code and any('universal_interp' in n for n in made) else 'NOT compiled'}, {arch}, build.cmd ended with {code}, {made}"
(out / "summary.md").write_text("\n".join("- " + t for t in [*found, result]) + "\n", encoding="utf-8")
(results / "after.txt").write_text(result, encoding="utf-8")
print(*found, result, sep="\n")
sys.exit("NOT compiled" in result)
