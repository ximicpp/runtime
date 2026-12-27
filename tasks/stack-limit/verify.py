"""An endless recursion through a delegate, and an async method that is resumed when the interpreter's stack is full, have to print
"Stack overflow." with the stack trace. The programs come from the author of the change, they are compiled here"""
import argparse, collections, os, pathlib, re, shutil, signal, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
WINDOWS, AFTER = os.name == "nt", a.phase == "after"
here, repo, root, tests = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
work = out / "programs-run"
(work / "programs").mkdir(parents=True)
corerun = str(root / ("corerun.exe" if WINDOWS else "corerun"))
dotnet = repo / ".dotnet" / ("dotnet.exe" if WINDOWS else "dotnet")
csc = sorted((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))[-1]
references = [f"-r:{f}" for f in root.glob("System*.dll") if ".Native" not in f.name]
for target, source, more in (("So2T", "So2T", ["-target:library"]), ("So2", "So2", []), ("So2Ra", "So2", ["-features:runtime-async=on"]), ("issue-137658", "issue-137658", []), ("issue-137660", "issue-137660", ["-features:runtime-async=on"])):
    made = subprocess.run([str(dotnet), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-unsafe", "-langversion:preview", "-nowarn:CS0649,CS0169,CS0414,CS0219,SYSLIB5007", f"-out:{work / 'programs' / target}.dll", *more, *references,
                           *([f"-r:{work / 'programs/So2T.dll'}"] if source == "So2" else []), str(here / "programs" / f"{source}.cs")], capture_output=True, text=True, errors="replace")
    print("compiled", target, made.returncode, made.stdout[-1500:], flush=True)
    if made.returncode:
        sys.exit("RESULT: a program was not compiled")
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
counts, rows, number = {}, [], 0


def run(group, dll, arguments, settings, kind):
    """kind: over = has to print the stack overflow with a trace, exit = has to end with 100, print = has to end with 0"""
    global number
    number += 1
    start = time.time()
    try:
        made = subprocess.run([corerun, str(dll), *arguments], cwd=pathlib.Path(dll).parent, env={**base, **{f"DOTNET_{k}": v for k, v in settings.items()}}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=300)
        code, text = made.returncode & 0xFFFFFFFF if WINDOWS else made.returncode, made.stdout.decode(errors="replace")
    except subprocess.TimeoutExpired as e:
        code, text = "timeout", (e.stdout or b"").decode(errors="replace")
    trace = len(re.findall(r"^\s+at ", text, re.M))
    good = {"over": "Stack overflow" in text and trace > 1 and code not in (0, 100, "timeout"), "exit": code == 100, "print": code == 0}[kind]
    shown = f"{code if isinstance(code, str) else hex(code) if code > 255 else code}, " + ("message with trace" if "Stack overflow" in text and trace > 1 else "message without trace" if "Stack overflow" in text else "no message") + ", " + (re.findall(r"Assert failure.*|Fatal error.*", text) or [""])[0].strip()[:120]
    counts.setdefault(group, collections.Counter())["right" if good else f"WRONG {shown}"] += 1
    if not good or number % 25 == 1:
        (out / f"{number:03}-{re.sub(r'[^A-Za-z0-9]+', '-', group)}.txt").write_text(text[:200000] + f"\nexit {code}\n", encoding="utf-8")
    return good


own = next(d for d in tests.rglob("stackoverflow.dll") if root not in d.parents)
for mode in ("0", "1", "3"):
    for _ in range(5):
        run(f"own test's program, delegate, InterpMode={mode}", own, ["delegate"], {"InterpMode": mode}, "over")
programs = work / "programs"
for arguments in ([], ["direct"]):
    for mode in ("1", "3"):
        run(f"issue 137658 {' '.join(arguments)}, InterpMode={mode}", programs / "issue-137658.dll", arguments, {"InterpMode": mode}, "over")
for thread in ([], ["thread"]):
    for _ in range(20):
        run(f"issue 137660 {' '.join(thread)}, InterpMode=3", programs / "issue-137660.dll", thread, {"InterpMode": "3"}, "over")
    for _ in range(10):
        run(f"issue 137660 {' '.join(thread)} with a small caller, InterpMode=3", programs / "issue-137660.dll", [*thread, "small"], {"InterpMode": "3"}, "exit")
for group, c in counts.items():
    print(f"{group}: {dict(c)}", flush=True)
# The interpreter ran: with InterpMode=3 the JIT compiles nothing of the program
for mode in ("0", "3"):
    made = subprocess.run([corerun, str(programs / "issue-137660.dll"), "small"], env={**base, "DOTNET_InterpMode": mode, "DOTNET_JitStdOutFile": str(out / f"jit-{mode}.txt"), "DOTNET_JitDisasmSummary": "1"}, capture_output=True, timeout=300)
    file = out / f"jit-{mode}.txt"
    lines = len(re.findall(r"JIT compiled", file.read_text(errors="replace"))) if file.exists() else 0
    print(f"PROOF: InterpMode={mode}: the JIT compiled {lines} methods, exit code {made.returncode}", flush=True)
# The other programs, compared with compiled code
shutil.copy2(here / "run2.py", work / "run2.py")
name = "new" if AFTER else "main"
with open(out / "variants.log", "wb") as f:
    code = subprocess.run([sys.executable, str(work / "run2.py"), "-j", "4", f"{name}={root}"], cwd=work, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT).returncode
variants = (out / "variants.log").read_text(errors="replace")
print("=== the other programs", variants[-12000:], "=== END", sep="\n", flush=True)
failed = re.search(rf"^{name}: (\d+) of (\d+) fail", variants, re.M)
# The official test
script = next(s for s in tests.rglob("stackoverflowtester" + (".cmd" if WINDOWS else ".sh")) if root not in s.parents)
print("the lines of the official test that can skip it:", [l.strip() for l in (repo / "src/tests/baseservices/exceptions/stackoverflow/stackoverflowtester.cs").read_text().splitlines() if "ActiveIssue" in l or "SkipOn" in l][:4])
official = {}
for mode in ("0", "1", "3"):
    log = out / f"stackoverflowtester-{mode}.log"
    with open(log, "wb") as f:
        try:
            c = subprocess.run([*(["cmd", "/c"] if WINDOWS else ["bash"]), str(script)], cwd=script.parent, env={**base, "DOTNET_InterpMode": mode}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, timeout=1800).returncode
        except subprocess.TimeoutExpired:
            c = "timeout"
    text = log.read_text(errors="replace")
    official[mode] = "skipped" if "SKIPPING EXECUTION" in text else "pass" if c == 0 else f"FAIL {c}"
    print(f"=== stackoverflowtester InterpMode={mode}: {official[mode]}", text[-3500:], "=== END", sep="\n", flush=True)
for xml in list(tests.rglob("*stackoverflow*.xml"))[:4]:
    print(xml.name, xml.read_text(errors="replace")[:3000])
wrong = {g: dict(c) for g, c in counts.items() if set(c) != {"right"}}
summary = [f"- {g}: {dict(c)}" for g, c in counts.items()] + [f"- the other programs: {failed[0] if failed else 'NO RESULT'}", f"- stackoverflowtester with InterpMode: {official}"]
(out / "summary.md").write_text("\n".join(summary) + "\n", encoding="utf-8")
print(*summary, sep="\n")
if AFTER:
    print("RESULT:", f"all right, the other programs: {failed[0]}" if not wrong and failed and failed[1] == "0" and set(official.values()) == {"pass"} else f"NOT all right: {list(wrong)}, the other programs: {failed[0] if failed else 'no result'}, stackoverflowtester {official}")
else:
    print("RESULT: before the change these are wrong:", ", ".join(wrong) or "none", "| the other programs:", failed[0] if failed else "no result", "| stackoverflowtester", official)
