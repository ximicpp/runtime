"""../read-once/verify.py and then the program torn of ../r47-19-check, with one build"""
import pathlib, subprocess, sys

here, arguments = pathlib.Path(__file__).resolve().parent, sys.argv[1:]
common = [x for n in ("--repo", "--phase", "--out", "--core-root", "--tests") for x in (n, arguments[arguments.index(n) + 1])]
summary, kept, bad = pathlib.Path(arguments[arguments.index("--out") + 1]) / arguments[arguments.index("--phase") + 1] / "summary.md", [], []
for title, command in (("operands", ["read-once/verify.py", *arguments]), ("torn", ["r47-19-check/verify.py", *common, "--only", "torn"])):
    q = subprocess.run([sys.executable, "-u", str(here.parent / command[0]), *command[1:]], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    print(f"##### {title}", q.stdout.replace("RESULT:", f"PART {title}:"), sep="\n", flush=True)
    kept.append(summary.read_text(encoding="utf-8") if summary.exists() else "no summary")
    if q.returncode:
        bad.append(title)
result = f"RESULT: {'all right' if not bad else f'NOT all right: {bad}'}"
summary.write_text("\n".join([*kept, result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(bad))
