"""InterpreterOptimizer_Background, _TwoWorkers and _Synchronous, three times each, on this processor and with some of its instructions switched off. The test prints
each entry of VectorOperations that is different after the methods were optimized"""
import argparse, collections, os, pathlib, platform, re, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
print(platform.platform(), platform.machine(), platform.processor(), os.cpu_count(), "CPUs", flush=True)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
lines, bad = [], 0
SETTINGS = {"as it is": {}, "without AVX-512": {"DOTNET_EnableAVX512": "0"}, "without FMA": {"DOTNET_EnableFMA": "0"}, "without AVX2": {"DOTNET_EnableAVX2": "0"}, "without AVX": {"DOTNET_EnableAVX": "0"},
            "without precompiled code": {"DOTNET_ReadyToRun": "0"}, "the framework compiled once, optimized": {"DOTNET_TieredCompilation": "0"}}
for name in ("InterpreterOptimizer_Background", "InterpreterOptimizer_TwoWorkers", "InterpreterOptimizer_Synchronous"):
    script = next(f for f in sorted(tests.rglob(name + ".cmd")) if root not in f.parents and "obj" not in f.relative_to(tests).parts)
    for title, settings in SETTINGS.items():
        codes, entries = collections.Counter(), collections.Counter()
        for i in range(3):
            r = subprocess.run(["cmd", "/d", "/c", str(script)], cwd=script.parent, env={**clean, **settings}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=1800)
            text = r.stdout.decode(errors="replace")
            codes[r.returncode] += 1
            for m in re.finditer(r"DIFFERENT round (\d+) entry (\d+)\r?\n  first     (.*)\r?\n  optimized (.*)", text):
                entries[int(m[2])] += 1
                if entries[int(m[2])] == 1:
                    first, second = (re.split(r"[\s{}<>]+", x) for x in (m[3], m[4]))
                    print(f"=== {name}, {title}, round {m[1]}, entry {m[2]}: {sum(x != y for x, y in zip(first, second))} of {len(first)} numbers differ", *(f"  {x}  ->  {y}" for x, y in zip(first, second) if x != y), "=== END", sep="\n", flush=True)
            if r.returncode and not entries:
                print(f"=== {name}, {title}: exit code {r.returncode}", text[-2500:], "=== END", sep="\n", flush=True)
        bad += any(c != 0 for c in codes)
        lines.append(f"{name}, {title}: exit codes of the script {dict(codes)}, different entries {dict(entries) or 'none'}")
        print(lines[-1], flush=True)
result = f"RESULT: {'no difference' if not bad else f'{bad} settings fail'}"
(out / "summary.md").write_text("\n".join("- " + l for l in [*lines, result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(bad))
