"""package.py in clean copies of the test, then the test runner of the repository in the folder of the test build"""
import os, pathlib, re, subprocess, sys

arguments = dict(zip(sys.argv[1::2], sys.argv[2::2]))
here, repo = pathlib.Path(__file__).resolve().parent, pathlib.Path(arguments["--repo"]).resolve()
out = pathlib.Path(arguments["--out"]).resolve() / arguments["--phase"]
layout = pathlib.Path(arguments["--tests"]).resolve()
WINDOWS = os.name == "nt"
system, arch, flavor = layout.name.split(".")
done = subprocess.run([sys.executable, "-u", str(here / "package.py"), *sys.argv[1:]], capture_output=True, text=True, errors="replace")
print(done.stdout, done.stderr[-2000:], flush=True)
result = next((l for l in reversed(done.stdout.splitlines()) if l.startswith("RESULT")), "RESULT: the script of the package didn't end")
# Where does the process stop that starts the other one?
for log in sorted(out.glob("*.log")):
    text = log.read_text(encoding="utf-8", errors="replace")
    found = [l.strip()[:300] for l in text.splitlines() if re.search(r"TypeLoadException|Unhandled exception|Exit code|MVID mismatch|^42 |System\.Net\.Sockets", l)]
    print(f"- {arguments['--phase']} {log.stem}: {len(text)} characters", *found[:8], sep="\n    ", flush=True)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
command = ["cmd", "/d", "/c", str(repo / "src/tests/run.cmd"), arch, flavor.lower(), "sequential"] if WINDOWS else ["bash", str(repo / "src/tests/run.sh"), arch, flavor.lower(), "--sequential"]
try:
    runner = subprocess.run(command, cwd=repo, env=clean, stdin=subprocess.DEVNULL, capture_output=True, text=True, errors="replace", timeout=1800)
    text = runner.stdout + runner.stderr
    (out / "repo-runner.txt").write_text(text, encoding="utf-8")
    print("REPO RUNNER", " ".join(command[-3:]), "exit code", runner.returncode, text[-3500:], sep="\n", flush=True)
except subprocess.TimeoutExpired:
    print("REPO RUNNER: timeout", flush=True)
print(result)
sys.exit("NOT" in result or "didn't" in result)
