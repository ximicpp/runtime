"""The tests of ../interp-main/verify.py (all other arguments go there), InterpreterGcLifetime with DOTNET_TieredCompilation=0 (else it skips
itself), and the 25 programs of ../interp-programs2, all with one build. DOTNET_InterpMode is set by the scripts"""
import os, pathlib, re, subprocess, sys

here, arguments = pathlib.Path(__file__).resolve().parent, sys.argv[1:]
value = lambda name: arguments[arguments.index(name) + 1]
WINDOWS, results = os.name == "nt", []


def part(title, command, env=None):
    print(f"##### {title}", flush=True)
    q = subprocess.Popen(command, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", env=env)
    last = ""
    for line in q.stdout:
        last = line.strip() if line.startswith("RESULT") else last
        print(line.replace("RESULT:", f"PART {title}:") if line.startswith("RESULT") else line, end="", flush=True)
    return q.wait(), last


common = [x for n in ("--repo", "--phase", "--out", "--core-root", "--tests") for x in (n, value(n))]
code, text = part("tests", [sys.executable, "-u", str(here.parent / "interp-main/verify.py"), *arguments])
summary = pathlib.Path(value("--out")) / value("--phase") / "summary.md"
kept = summary.read_text(encoding="utf-8") if summary.exists() else ""
results.append(("tests", code == 0, text))
tests, root = pathlib.Path(value("--tests")).resolve(), pathlib.Path(value("--core-root")).resolve()
script = next(f for f in sorted(tests.rglob("InterpreterGcLifetime" + (".cmd" if WINDOWS else ".sh"))) if root not in f.parents and "obj" not in f.parts)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
r = subprocess.run([*(["cmd", "/d", "/c"] if WINDOWS else ["bash"]), str(script)], cwd=script.parent, env={**clean, "CORE_ROOT": str(root), "CORE_LIBRARIES": str(root), "DOTNET_DbgEnableMiniDump": "0", "DOTNET_TieredCompilation": "0"}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=1800)
good = r.returncode == 0 and "END EXECUTION - PASSED" in r.stdout and not re.search("(?i)skipping execution", r.stdout)
print("=== InterpreterGcLifetime TieredCompilation=0", r.stdout[-3000:], "=== END", sep="\n", flush=True)
results.append(("InterpreterGcLifetime", good, "pass" if good else f"fail {r.returncode}"))
code, text = part("programs", [sys.executable, "-u", str(here.parent / "interp-programs2/verify.py"), *common])
results.append(("programs", code == 0, text))
result = f"RESULT: {'all right' if all(g for _, g, _ in results) else 'NOT all right'}, " + " | ".join(f"{n}: {t.replace('RESULT: ', '')}" for n, _, t in results)
summary.write_text(kept + "\n" + result + "\n", encoding="utf-8")
print(result)
sys.exit(not all(g for _, g, _ in results))
