"""../r47-final/verify.py with all arguments, then what happens after a catch that swallows a thread abort: abort/lc.cs (five shapes) and the random methods of
abort/gen.py, whose whole output has to be that of the regular JIT"""
import collections, os, pathlib, re, subprocess, sys

here, arguments = pathlib.Path(__file__).resolve().parent, sys.argv[1:]
value = lambda name: pathlib.Path(arguments[arguments.index(name) + 1]).resolve()
repo, root, out = value("--repo"), value("--core-root"), value("--out") / arguments[arguments.index("--phase") + 1]
q = subprocess.Popen([sys.executable, "-u", str(here.parent / "r47-final/verify.py"), *arguments], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
first = ""
for line in q.stdout:
    first = line.strip() if line.startswith("RESULT") else first
    print(line.replace("RESULT:", "PART own tests:") if line.startswith("RESULT") else line, end="", flush=True)
q.wait()
summary = out / "summary.md"
kept, lines, bad = summary.read_text(encoding="utf-8") if summary.exists() else "", [], []
work = out / "abort"
work.mkdir()
csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
(work / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in root.glob("System*.dll") if ".Native" not in f.name))
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")


def say(text):
    print(text, flush=True)
    lines.append("- " + text)


def compiled(name, source):
    subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-unsafe+", "-warn:0", "-langversion:preview", f"-out:{work / name}.dll", f"@{work / 'refs.rsp'}", str(source)], check=True, env=clean)


def run(name, warm, settings, limit=600):
    log = work / "jit.txt"
    log.unlink(missing_ok=True)
    env = {**clean, **{"DOTNET_" + k: v for k, v in settings.items()}, "DOTNET_JitStdOutFile": str(log), "DOTNET_JitDisasmSummary": "1"}
    try:
        r = subprocess.run([str(root / "corerun.exe"), str(work / f"{name}.dll"), str(warm)], env=env, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=limit)
        code, text = r.returncode, r.stdout.decode(errors="replace")
    except subprocess.TimeoutExpired as e:
        code, text = "timeout", (e.stdout or b"").decode(errors="replace")
    return code, text.splitlines(), log.read_text(errors="replace") if log.exists() else ""


TIERS = {"off": {"InterpTieredCompilation": "0"}, "optimized before the first call": {"InterpTieredCompilation": "2", "InterpTieringThreshold": "1"},
         "optimized before the third call": {"InterpTieredCompilation": "2", "InterpTieringThreshold": "60"}, "background": {"InterpTieredCompilation": "1"}}
WHAT = {"InterpMode=1": {"InterpMode": "1"}, "InterpMode=3": {"InterpMode": "3"}, "Interpreter=*": {"Interpreter": "*"}}
compiled("lc", here / "abort/lc.cs")
code, text, _ = run("lc", 0, {})
say(f"lc, regular JIT: exit code {code}")
for tier, t in TIERS.items():
    for what, w in WHAT.items():
        for warm in (0, 5000):
            codes, shown = collections.Counter(), ""
            for _ in range(3):
                code, text, log = run("lc", warm, {**w, **t})
                codes[str(code)] += 1
                if code != 100:
                    shown = " | ".join(l for l in text if "WRONG" in l)[:400] or " | ".join(text[-3:])[:400]
            optimized = len(re.findall(r"LeaveCatch:(?:Near|Far|Two|Keep|Finally)\(.*?Tier1", log))
            say(f"lc, {what}, {tier}, {warm} calls before: exit codes {dict(codes)}, {optimized} of the 5 methods optimized {shown}")
            if set(codes) != {"100"}:
                bad.append(f"lc {what} {tier} {warm}")
for seed in range(1, 7):
    name = f"g{seed}"
    with open(work / f"{name}.cs", "wb") as f:
        subprocess.run([sys.executable, str(here / "abort/gen.py"), str(seed), "300"], stdout=f, check=True)
    compiled(name, work / f"{name}.cs")
    jit = [run(name, 0, s)[1] for s in ({}, {"TieredCompilation": "0"})]
    unsure = {i for i, (a, b) in enumerate(zip(*jit)) if a != b}
    for tier, warm in (("off", 0), ("optimized before the first call", 0), ("optimized before the third call", 0), ("background", 200)):
        code, text, log = run(name, warm, {"InterpMode": "3", **TIERS[tier]}, 1800)
        wrong = [i for i, a in enumerate(jit[0]) if i not in unsure and (i >= len(text) or text[i] != a)]
        methods = sorted({jit[0][i].split()[0] for i in wrong})
        optimized = len(set(re.findall(r"P:(M\d+)\(.*?Tier1", log)))
        say(f"random methods, seed {seed}, {tier}: exit code {code}, {len(text)} of {len(jit[0])} lines, {len(unsure)} lines on which the JIT's own forms differ, {len(methods)} of 300 methods wrong, {optimized} optimized")
        if wrong or code != 100 or len(jit[0]) < 1000:
            bad.append(f"seed {seed} {tier}")
            print(*(f"   JIT {jit[0][i]}\n   HERE {text[i] if i < len(text) else 'nothing'}" for i in wrong[:6]), sep="\n", flush=True)
# A quaternion that another thread changes: is it read only once?
compiled("rotate", here / "rotate.cs")
for title, settings in (("regular JIT", {}), ("InterpMode=1, InterpTieredCompilation=2", {"InterpMode": "1", "InterpTieredCompilation": "2"}), *((f"{what}, {tier}", {**WHAT[what], **TIERS[tier]}) for what in ("InterpMode=1", "InterpMode=3") for tier in TIERS)):
    code, text, log = run("rotate", 10, settings)
    made = sorted(set(re.findall(r"P:(R\d)\(.*?Tier1", log)))
    say(f"rotate, {title}: exit code {code}, {' | '.join(text)}, optimized {made}")
    if code != 100:
        bad.append(f"rotate {title}")
result = f"RESULT: {'all right' if first.startswith('RESULT: all right') and not bad else 'NOT all right'}, own tests: {first[8:] or 'no result'} | aborts: {bad or 'all as with the JIT'}"
summary.write_text(kept + "\n" + "\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(not result.startswith("RESULT: all right"))
