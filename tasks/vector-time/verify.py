"""Does it cost time that MSVC reads each operand of a vector instruction only once? vectors.cs with the build and with old/, the executor before the change, in turn"""
import argparse, collections, hashlib, os, pathlib, platform, re, shutil, statistics, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
here, repo, root = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
LIBRARY = "clrjit_universal_interp_x64.dll"
if not (root / LIBRARY).exists():
    shutil.copy2(repo / "artifacts/bin/coreclr/windows.x64.Release" / LIBRARY, root / LIBRARY)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
lines, bad = [], []


def say(text):
    print(text, flush=True)
    lines.append("- " + text)


say(f"SHARED RUNNER, {platform.platform()}, {platform.processor()}, {os.cpu_count()} CPUs")
csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
(out / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in root.glob("System*.dll") if ".Native" not in f.name))
subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-warn:0", "-langversion:preview", f"-out:{out / 'vectors.dll'}", f"@{out / 'refs.rsp'}", str(here / "vectors.cs")], check=True, env=clean)
builds, objects = {"new": (root / "coreclr.dll").read_bytes()}, repo / "artifacts/obj/coreclr/windows.x64.Release"
script, patch = repo / "artifacts/runtime.cmd", next((here / "old").glob("*.patch"))
script.write_text(f'@call "{repo}\\eng\\native\\init-vs-env.cmd" x64\nninja -C "{objects}" dlls/mscoree/coreclr/coreclr.dll\n')
subprocess.run(["git", "apply", str(patch)], cwd=repo, check=True)
r = subprocess.run(["cmd", "/d", "/c", str(script)], cwd=repo, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
print(r.stdout[-2500:], flush=True)
if r.returncode:
    print("RESULT: failed, the old runtime was not built")
    sys.exit(1)
builds["old"] = (objects / "dlls/mscoree/coreclr/coreclr.dll").read_bytes()
for n, d in builds.items():
    say(f"{n}: coreclr.dll {len(d)} bytes, sha256 {hashlib.sha256(d).hexdigest()[:16]}")
ON = {"DOTNET_InterpMode": "1", "DOTNET_InterpTieredCompilation": "2"}
times = collections.defaultdict(list)
for turn in range(8):
    for n in (("new", "old") if turn % 2 else ("old", "new")):
        (root / "coreclr.dll").write_bytes(builds[n])
        log = out / f"jit-{n}.txt"
        r = subprocess.run([str(root / "corerun.exe"), str(out / "vectors.dll"), "100"], env={**clean, **ON, "DOTNET_JitStdOutFile": str(log), "DOTNET_JitDisasmSummary": "1"}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, timeout=1200)
        print(f"{turn} {n}: exit code {r.returncode}", r.stdout.replace("\n", ", "), flush=True)
        for name, value in re.findall(r"^(\w+) ([\d.]+)\s*$", r.stdout, re.M):
            times[n, name].append(float(value))
        if r.returncode != 100:
            bad.append(f"{turn} {n}")
(root / "coreclr.dll").write_bytes(builds["new"])
made = set(re.findall(r"JIT compiled P:(\w+)\(.*?Tier1", (out / "jit-new.txt").read_text(errors="replace")))
ratios = []
for name in dict.fromkeys(k[1] for k in times):
    new, old = statistics.median(times["new", name]), statistics.median(times["old", name])
    ratios.append(new / old)
    say(f"{name}: old {old:.2f} ns, new {new:.2f} ns, new / old {new / old:.3f}, spread old {max(times['old', name]) / min(times['old', name]) - 1:.1%}, new {max(times['new', name]) / min(times['new', name]) - 1:.1%}{'' if name in made else ', NOT OPTIMIZED'}")
say(f"geometric mean of new / old: {statistics.geometric_mean(ratios):.3f}")
if len(ratios) != 18 or builds["new"] == builds["old"]:
    bad.append("not all operations, or two equal builds")
result = f"RESULT: {'complete' if not bad else f'NOT complete: {bad}'}"
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(bad))
