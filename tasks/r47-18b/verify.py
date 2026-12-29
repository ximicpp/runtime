"""Every test of JIT/interpreter with its own script, then InterpreterOptimizer_Background, _TwoWorkers and _Synchronous three times each, on this processor and with some
of its instructions switched off, then rotate.cs: is a quaternion that another thread changes read only once?"""
import argparse, collections, os, pathlib, platform, re, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
here, repo, root, tests = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
print(platform.platform(), platform.machine(), platform.processor(), os.cpu_count(), "CPUs", flush=True)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
lines, bad = [], []


def say(text):
    print(text, flush=True)
    lines.append("- " + text)


def script(f, title="", settings={}, limit=1800):
    began = time.time()
    try:
        r = subprocess.run(["cmd", "/d", "/c", str(f)], cwd=f.parent, env={**clean, **settings}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=limit)
        code, text = r.returncode, r.stdout.decode(errors="replace")
    except subprocess.TimeoutExpired as e:
        code, text = "timeout", (e.stdout or b"").decode(errors="replace")
    skipped = code == 0 and re.search("(?i)skipping execution", text)
    if code:
        print(f"=== {f.stem} {title}: exit code {code}", text[-3000:], "=== END", sep="\n", flush=True)
    return "skipped" if skipped else code, time.time() - began


found = {f.stem: f for f in sorted(tests.rglob("*.cmd")) if root not in f.parents and "obj" not in f.relative_to(tests).parts and "interpreter" in f.relative_to(tests).parts and f.with_suffix(".dll").exists()}
codes = {}
for name, f in found.items():
    codes[name], seconds = script(f)
    print(f"{name}: {codes[name]}, {seconds:.0f} s", flush=True)
failed = [n for n, c in codes.items() if c not in (0, "skipped")]
say(f"JIT/interpreter: {len(codes)} tests, {dict(collections.Counter(map(str, codes.values())))}, failed {failed or 'none'}, skipped {[n for n, c in codes.items() if c == 'skipped']}")
bad += failed
SETTINGS = {"as it is": {}, "without AVX-512": {"DOTNET_EnableAVX512": "0"}, "without FMA": {"DOTNET_EnableFMA": "0"}, "without AVX2": {"DOTNET_EnableAVX2": "0"}, "without AVX": {"DOTNET_EnableAVX": "0"},
            "without precompiled code": {"DOTNET_ReadyToRun": "0"}, "no tiering": {"DOTNET_TieredCompilation": "0"}}
for name in ("InterpreterOptimizer_Background", "InterpreterOptimizer_TwoWorkers", "InterpreterOptimizer_Synchronous"):
    for title, settings in SETTINGS.items():
        result = [script(found[name], title, settings)[0] for _ in range(3)]
        say(f"{name}, {title}: {result}")
        if set(result) != {0}:
            bad.append(f"{name} {title}")
csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
(out / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in root.glob("System*.dll") if ".Native" not in f.name))
subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-warn:0", "-langversion:preview", f"-out:{out / 'rotate.dll'}", f"@{out / 'refs.rsp'}", str(here / "rotate.cs")], check=True, env=clean)
ON = {"DOTNET_InterpMode": "1"}
for title, settings in (("InterpMode=1, InterpTieredCompilation=2", {**ON, "DOTNET_InterpTieredCompilation": "2"}), ("optimized before the first call", {**ON, "DOTNET_InterpTieredCompilation": "2", "DOTNET_InterpTieringThreshold": "1"}),
                        ("background", {**ON, "DOTNET_InterpTieredCompilation": "1"}), ("not optimized", ON), ("regular JIT", {})):
    log = out / "jit.txt"
    log.unlink(missing_ok=True)
    r = subprocess.run([str(root / "corerun.exe"), str(out / "rotate.dll"), "10"], env={**clean, **settings, "DOTNET_JitStdOutFile": str(log), "DOTNET_JitDisasmSummary": "1"}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=900)
    made = sorted(set(re.findall(r"P:(R\d)\(.*?Tier1", log.read_text(errors="replace")))) if log.exists() else []
    say(f"rotate, {title}: exit code {r.returncode}, {' | '.join(r.stdout.splitlines())}, optimized {made}")
    if r.returncode != 100:
        bad.append(f"rotate {title}")
result = f"RESULT: {'all right' if not bad and len(codes) > 20 else f'NOT all right: {bad}'}"
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(not result.endswith("all right") or bool(bad))
