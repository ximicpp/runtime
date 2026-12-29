"""An assert in ExecutionManager::DeleteRange: a code range may only be removed while the EE is suspended. before: main with only the assert, 10 of the 14
unload tests have to hit it. after: the change, nothing may hit it: the new tests in all official settings, the unload tests in some, and two programs"""
import argparse, hashlib, os, pathlib, platform, re, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
here, root, tests = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", a.phase, "coreclr.dll sha256", hashlib.sha256((root / "coreclr.dll").read_bytes()).hexdigest(), flush=True)
ASSERT = "ThreadSuspend::SysIsSuspended()"
HIT = {"AssemblyOnDisk", "ResolvedFromDifferentContext", "ByRefLocals", "GenericVirtualMethod", "Delegates", "CollectibleTLSStaticCollection", "test116953", "DictionaryExpansion", "test132982", "TieredVtableMethodTests"}
SOME = "normal|no_tiered_compilation|interpmode1|interpmode3|fullpgo|jitstress2|jitosr_stress|gcstress0x3|gcstress0xc|crossgen2"
summary, wrong = [], []


def say(text):
    print(text, flush=True)
    summary.append(text)


def official(name, wanted, listed):
    paths = [l.strip() for l in (here / listed).read_text().splitlines() if l.strip()]
    missing = [t for t in paths if not (tests / (t + ".cmd")).exists()]
    if missing:
        wrong.append(f"{name}: not built: {missing}")
    command = [sys.executable, "-u", str(here / "official3.py"), "-j", str(os.cpu_count()), "-t", "600", *(["-r", wanted] if wanted else []), "-o", str(out / name), "--repo", a.repo, "--tests", str(tests), f"{a.phase}={root}", "--", *(t for t in paths if t not in missing)]
    lines, q = [], subprocess.Popen(command, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    for line in q.stdout:
        print(line, end="", flush=True)
        lines.append(line.rstrip())
    if q.wait():
        wrong.append(f"{name}: exit code {q.returncode}")
    summary.extend(["", f"{name}:", "```", *lines, "```"])
    outputs = {f.stem: f.read_text(errors="replace") for f in sorted((out / name).glob("*.txt"))}
    hits = {k for k, v in outputs.items() if ASSERT in v}
    failed = [f"{m[1]}.{a.phase}.{m[2]}" for m in (re.match(rf"(\S+) {a.phase} (\S+) \d+ s FAILS", l) for l in lines) if m]
    say(f"- {name}: {len(outputs)} runs, {len(failed)} failed, {len(hits)} with the new assert: {sorted(hits)[:30]}")
    for k in [*sorted(hits), *(x for x in failed if x not in hits)][:14]:
        print(f"=== {k}", outputs[k][-4500:], "=== END", sep="\n", flush=True)
    return outputs, hits, failed


if a.phase == "before":
    outputs, hits, failed = official("assert", "normal", "tests-unload.txt")
    names = {k.split(".")[0] for k in hits}
    if names != HIT or {k.split(".")[0] for k in failed} != HIT:
        wrong.append(f"the assert: expected but not hit {sorted(HIT - names)}, hit but not expected {sorted(names - HIT)}")
else:
    for name, wanted, listed in (("new", None, "tests-new.txt"), ("unload", SOME, "tests-unload.txt")):
        outputs, hits, failed = official(name, wanted, listed)
        if hits or failed:
            wrong.append(f"{name}: assert {sorted(hits)}, failed {failed}")
    csc = next((pathlib.Path(a.repo) / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
    (out / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in root.glob("System*.dll") if ".Native" not in f.name))
    clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
    clean.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
    for name in ("DP", "Method118"):
        subprocess.run([str(pathlib.Path(a.repo) / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-langversion:preview", "-nowarn:CS8632", f"-out:{out / name}.dll", f"@{out / 'refs.rsp'}", str(here / f"programs/{name}.cs")], check=True)
        states = []
        for i in range(1, 6):
            log, began = out / f"{name}-{i}.log", time.time()
            with open(log, "wb") as f:
                q = subprocess.Popen([str(root / "corerun.exe"), str(out / f"{name}.dll"), *(["20"] if name == "DP" else [])], env=clean, cwd=out, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)
                try:
                    code = q.wait(20 if name == "Method118" else 300)
                except subprocess.TimeoutExpired:
                    subprocess.run(["taskkill", "/T", "/F", "/PID", str(q.pid)], capture_output=True)
                    q.wait()
                    code = "still running"
            text = log.read_text(errors="replace")
            good = code == "still running" if name == "Method118" else code == 0 and "done" in text
            states.append(("good" if good else f"BAD, {code}") + (", the new assert" if ASSERT in text else ""))
            print(f"=== {name} {i}: {states[-1]}, {time.time() - began:.0f} s", text[-3000:], "=== END", sep="\n", flush=True)
            if not good or ASSERT in text:
                wrong.append(f"{name} {i}: {states[-1]}")
        say(f"- {name}: {states}")
result = f"RESULT: {('the assert works' if a.phase == 'before' else 'all right, the assert was never hit') if not wrong else f'NOT as expected: {wrong}'}"
(out / "summary.md").write_text("\n".join([*summary, result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(wrong))
