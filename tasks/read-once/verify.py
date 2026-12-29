"""race.cs: does an operation of the interpreter read its operand in memory more than once? One thread changes a byte of it, each result has to belong to one of the
two values. The first two methods read twice on purpose. --settings: jit, optimized, first. --aborts: also the random methods of ../r47-18/abort/gen.py"""
import argparse, collections, hashlib, os, pathlib, platform, re, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--settings", default="optimized")
p.add_argument("--known", action="store_true", help="the operations of cases.txt, that earlier versions read twice, 3 s each")
p.add_argument("--aborts", action="store_true")
a = p.parse_args()
here, repo, root = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
LIBRARY = f"clrjit_universal_interp_{'arm64' if platform.machine().lower() in ('arm64', 'aarch64') else 'x64'}.dll"
if not (root / LIBRARY).exists():
    shutil.copy2(next((repo / "artifacts/bin/coreclr").glob(f"windows.*.Release/{LIBRARY}")), root / LIBRARY)
work, lines, bad = out / "work", [], []
work.mkdir()
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")


def say(text):
    print(text, flush=True)
    lines.append("- " + text)


say(f"{platform.platform()}, {platform.processor()}, {os.cpu_count()} CPUs")
for f in ("coreclr.dll", LIBRARY):
    print(f, (root / f).stat().st_size, hashlib.sha256((root / f).read_bytes()).hexdigest()[:16], flush=True)
csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
(work / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in root.glob("System*.dll") if ".Native" not in f.name))


def compiled(name, source):
    subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-unsafe+", "-warn:0", "-langversion:preview", f"-out:{work / name}.dll", f"@{work / 'refs.rsp'}", str(source)], check=True, env=clean)


def run(name, settings, *arguments, limit=3000, proof=True):
    log = work / "jit.txt"
    log.unlink(missing_ok=True)
    env = {**clean, **{"DOTNET_" + k: v for k, v in settings.items()}, **({"DOTNET_JitStdOutFile": str(log), "DOTNET_JitDisasmSummary": "1"} if proof else {})}
    try:
        r = subprocess.run([str(root / "corerun.exe"), str(work / f"{name}.dll"), *arguments], env=env, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=limit)
        code, text = r.returncode, r.stdout.decode(errors="replace")
    except subprocess.TimeoutExpired as e:
        code, text = "timeout", (e.stdout or b"").decode(errors="replace")
    return code, text.splitlines(), log.read_text(errors="replace") if log.exists() else ""


INTERPRETER = {"InterpMode": "1", "InterpTieredCompilation": "2"}
SETTINGS = {"jit": {"TieredCompilation": "0"}, "optimized": {**INTERPRETER, "InterpTieringThreshold": "60"}, "first": {**INTERPRETER, "InterpTieringThreshold": "40000000", "InterpOSR": "0"}}
compiled("race", here / "race.cs")
for name in filter(None, a.settings.split(",")):
    code, text, log = run("race", SETTINGS[name], "ms=8")
    (out / f"race-{name}.txt").write_text("\n".join(text), encoding="utf-8")
    print(f"=== race, {name}", *text[:300], "=== END", sep="\n", flush=True)
    say(f"race, {name}: exit code {code}, {len(re.findall(r'JIT compiled .*Tier1', log))} methods with Tier1, of {len(re.findall('JIT compiled ', log))} that a JIT compiled")
    for l in text[-12:] if len(text) < 200 else text[-3:]:
        say(f"   {name}: {l[:600]}")
    if code != 100:
        bad.append(f"race {name} {code}")
    found = [l for l in text if "READS TWICE" in l]
    say(f"   {name}: {len(found)} lines READS TWICE")
    numbers = list(dict.fromkeys(m[1] for l in found if (m := re.search(r"case[= ](\d+)", l))))
    for n in numbers[:12]:
        code, again, _ = run("race", SETTINGS[name], f"case={n}", "ms=2000")
        say(f"   {name}, case {n} again, 2 s: exit code {code}, {' | '.join(again)[:500]}")
if a.known:
    cases, twice, rounds, checks = (here / "cases.txt").read_text().strip().split(","), [], 0, 0
    for n in cases:
        code, text, _ = run("race", SETTINGS["optimized"], f"case={n}", "ms=3000", proof=False)
        print(n, code, " | ".join(text)[:400], flush=True)
        rounds += sum(int(m[1]) for l in text if (m := re.search(r": (\d+) rounds:", l)))
        if code != 100:
            twice.append(n)
    for n in "01":  # the two that read twice on purpose
        code, text, _ = run("race", SETTINGS["optimized"], f"case={n}", "ms=3000", proof=False)
        checks += any("SELF-CHECK" in l and l.startswith("OK") for l in text)
    say(f"the {len(cases)} operations that earlier versions read twice, 3 s each: {rounds} rounds, still read twice: {twice or 'none'}; self-checks {checks} of 2")
    if twice or checks != 2 or rounds < 10**8:
        bad.append("known cases")
if a.aborts:
    TIERS = {"off": {"InterpTieredCompilation": "0"}, "optimized before the first call": {"InterpTieredCompilation": "2", "InterpTieringThreshold": "1"},
             "optimized before the third call": {"InterpTieredCompilation": "2", "InterpTieringThreshold": "60"}, "background": {"InterpTieredCompilation": "1"}}
    for seed in range(1, 7):
        name = f"g{seed}"
        with open(work / f"{name}.cs", "wb") as f:
            subprocess.run([sys.executable, str(here.parent / "r47-18/abort/gen.py"), str(seed), "300"], stdout=f, check=True)
        compiled(name, work / f"{name}.cs")
        jit = [run(name, s, "0")[1] for s in ({}, {"TieredCompilation": "0"})]
        unsure = {i for i, (x, y) in enumerate(zip(*jit)) if x != y}
        for tier, settings in TIERS.items():
            code, text, log = run(name, {"InterpMode": "3", **settings}, "200" if tier == "background" else "0")
            wrong = [i for i, x in enumerate(jit[0]) if i not in unsure and (i >= len(text) or text[i] != x)]
            optimized = len(set(re.findall(r"P:(M\d+)\(.*?Tier1", log)))
            say(f"random methods, seed {seed}, {tier}: exit code {code}, {len(text)} of {len(jit[0])} lines, {len(unsure)} lines on which the JIT's own forms differ, {len(wrong)} lines wrong, {optimized} of 300 optimized")
            if wrong or code != 100 or len(jit[0]) < 1000:
                bad.append(f"seed {seed} {tier}")
                print(*(f"   JIT {jit[0][i]}\n   HERE {text[i] if i < len(text) else 'nothing'}" for i in wrong[:6]), sep="\n", flush=True)
result = f"RESULT: {'all right' if not bad else f'NOT all right: {bad}'}"
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(bad))
