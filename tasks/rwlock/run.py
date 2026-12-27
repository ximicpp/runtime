"""run.py REPO RESULTS: does pthread_rwlock of this macOS lose a wake-up if waiting threads get signals? Plain C"""
import collections, pathlib, re, subprocess, sys

here, results = pathlib.Path(__file__).resolve().parent, pathlib.Path(sys.argv[2])
out = results / "after"
out.mkdir(parents=True, exist_ok=True)
text, counts = [], collections.Counter()


def show(line):
    text.append(line)
    print(line, flush=True)


for command in (["sw_vers"], ["uname", "-a"], ["sysctl", "-n", "machdep.cpu.brand_string", "hw.ncpu"], ["clang", "--version"]):
    show(f"$ {' '.join(command)}\n" + subprocess.run(command, capture_output=True, text=True).stdout.strip())
# The short program of the issue text
subprocess.run(["clang", "-O2", "-o", str(out / "issue"), str(here / "issue.c")], check=True)
short = collections.Counter()
for arguments in [[]] * 5 + [["nosignals"]] * 3:
    try:
        made = subprocess.run([str(out / "issue"), *arguments], capture_output=True, text=True, timeout=60)
        code, output = made.returncode, (made.stdout + made.stderr).strip()
    except subprocess.TimeoutExpired as e:
        code, output = "timeout", str(e.stdout)
    show(f"$ {' '.join(['./issue', *arguments])}\n{output}\nexit code {code}")
    short[("without signals" if arguments else "with signals"), "stuck" if "stuck" in output else "ok" if "ok" in output else str(code)] += 1
if "--issue-only" in sys.argv:
    version = subprocess.run(["sw_vers", "-productVersion"], capture_output=True, text=True).stdout.strip()
    result = f"RESULT: macOS {version} {subprocess.run(['uname', '-m'], capture_output=True, text=True).stdout.strip()}, issue.c: {dict(short)}"
    print(result)
    (out / "summary.md").write_text("\n".join(text) + "\n\n" + result + "\n")
    (results / "after.txt").write_text(result + "\n")
    sys.exit()
print("issue.c:", dict(short), flush=True)
for name, options in (("rw2", []), ("rw2o", ["-DOWN"])):
    subprocess.run(["clang", "-O2", *options, "-o", str(out / name), str(here / "rw2.c")], check=True)
for i in range(3):
    for name, *arguments in (("rw2", 15, 0, 1, 8), ("rw2", 15, 1, 1, 8, 20), ("rw2", 15, 1, 1, 8, 1000), ("rw2", 60, 1, 1, 8, 10000), ("rw2o", 15, 1, 1, 8, 20), ("rw2o", 15, 1, 1, 8, 1000)):
        try:
            made = subprocess.run([str(out / name), *map(str, arguments)], capture_output=True, text=True, timeout=180)
            code, output = made.returncode, made.stdout.strip()
        except subprocess.TimeoutExpired as e:
            code, output = "timeout", str(e.stdout)
        show(f"$ ./{name} {' '.join(map(str, arguments))}\n{output}\nexit code {code}")
        counts[name + (" with signals" if arguments[1] else " without signals"), {0: "ok", 1: "stuck"}.get(code, str(code))] += 1
version = re.search(r"ProductVersion:\s*(\S+)", text[0])[1]
result = f"RESULT: macOS {version} {subprocess.run(['uname', '-m'], capture_output=True, text=True).stdout.strip()}: " + ", ".join(f"{a} {b} {n}" for (a, b), n in sorted(counts.items()))
print(result)
(out / "summary.md").write_text("\n".join(text) + "\n\n" + result + "\n")
(results / "after.txt").write_text(result + "\n")
