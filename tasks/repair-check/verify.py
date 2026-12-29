"""Loops that read an array from its end: ReverseIndex.cs and Seed3.cs with the regular JIT and with the interpreter, optimized before the first call. The build is
the repaired version, old/ makes the compiler of the version before it, which has to give wrong results. Then three GC tests in several settings"""
import argparse, collections, hashlib, os, pathlib, platform, re, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--old", default="old")
a = p.parse_args()
here, repo, root, tests = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
arch = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
flavor, LIBRARY = "Checked" if "Checked" in str(tests) else "Release", f"clrjit_universal_interp_{arch}.dll"
if not (root / LIBRARY).exists():
    shutil.copy2(repo / f"artifacts/bin/coreclr/windows.{arch}.{flavor}" / LIBRARY, root / LIBRARY)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
lines, bad = [], []


def say(text):
    print(text, flush=True)
    lines.append("- " + text)


say(f"{flavor}, {platform.platform()}, {platform.processor()}, {os.cpu_count()} CPUs")
csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
(out / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in root.glob("System*.dll") if ".Native" not in f.name))
for name in ("ReverseIndex", "Seed3"):
    subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-unsafe+", "-warn:0", "-langversion:preview", f"-out:{out / name}.dll", f"@{out / 'refs.rsp'}", str(here / f"{name}.cs")], check=True, env=clean)


def run(name, settings):
    log = out / "jit.txt"
    log.unlink(missing_ok=True)
    r = subprocess.run([str(root / "corerun.exe"), str(out / f"{name}.dll")], env={**clean, **{"DOTNET_" + k: v for k, v in settings.items()}, "DOTNET_JitStdOutFile": str(log), "DOTNET_JitDisasmSummary": "1"}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.PIPE, text=True, errors="replace", timeout=1800)
    if r.returncode != 100:
        print(f"=== {name} {settings}: exit code {r.returncode}", r.stdout[-1500:], r.stderr[-3000:], "=== END", sep="\n", flush=True)
    return r.returncode, r.stdout.splitlines(), len(re.findall(r"JIT compiled .*Tier1", log.read_text(errors="replace"))) if log.exists() else 0


OPTIMIZED = {"InterpMode": "1", "Interpreter": "*", "InterpTieredCompilation": "2", "InterpTieringThreshold": "1"}
libraries = {"repaired": (root / LIBRARY).read_bytes()}
objects, script, patch = repo / f"artifacts/obj/coreclr/windows.{arch}.{flavor}", repo / "artifacts/library.cmd", here / a.old / "263a2925b.patch"
script.write_text(f'@call "{repo}\\eng\\native\\init-vs-env.cmd" {arch}\nninja -C "{objects}" {LIBRARY[:-4]}\n')
subprocess.run(["git", "apply", str(patch)], cwd=repo, check=True)
r = subprocess.run(["cmd", "/d", "/c", str(script)], cwd=repo, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
print(r.stdout[-2500:], flush=True)
if r.returncode:
    bad.append("the old library was not built")
else:
    libraries["263a2925b"] = max(objects.rglob(LIBRARY), key=lambda f: f.stat().st_mtime).read_bytes()
subprocess.run(["git", "apply", "-R", str(patch)], cwd=repo, check=True)
reference = {}
for name in ("ReverseIndex", "Seed3"):
    code, reference[name], _ = run(name, {"TieredCompilation": "0"})
    same = name != "ReverseIndex" or reference[name] == (here / "expected.txt").read_text().splitlines()
    say(f"{name}, regular JIT: exit code {code}, {len(reference[name])} lines{'' if name == 'Seed3' else ', as in expected.txt' if same else ', NOT as in expected.txt'}")
    if code != 100 or not same:
        bad.append(f"{name} with the JIT")
for head, data in libraries.items():
    (root / LIBRARY).write_bytes(data)
    say(f"{head}: {LIBRARY} {len(data)} bytes, sha256 {hashlib.sha256(data).hexdigest()[:16]}")
    for name in reference:
        code, text, made = run(name, OPTIMIZED)
        different = [(x, y) for x, y in zip(text, reference[name]) if x != y]
        say(f"{head}, {name}: exit code {code}, {len(different)} of {len(reference[name])} lines different, {len(text)} lines, {made} methods optimized")
        for x, y in different[:3]:
            print(f"   JIT {y[:200]}\n   now {x[:200]}")
        whole = code == 100 and len(text) == len(reference[name]) and made > 5
        if head == "repaired" and (different or not whole) or head != "repaired" and not different and whole:
            bad.append(f"{head} {name}")
(root / LIBRARY).write_bytes(libraries["repaired"])
BASE = {"InterpMode": "0x1"}
SETTINGS = {"regular JIT": {}, "InterpTieredCompilation=0": {**BASE, "InterpTieredCompilation": "0"}, "X, optimized before the first call": {**BASE, "InterpTieredCompilation": "2", "InterpTieringThreshold": "1"},
            "Y, in the background, threshold 1": {**BASE, "InterpTieredCompilation": "1", "InterpTieringThreshold": "1"}}
for name in ("Collect", "Collect0", "GetGeneration"):
    found = [f for f in tests.rglob(f"{name}.cmd") if "obj" not in f.relative_to(tests).parts]
    if not found:
        bad.append(f"{name} is missing")
        continue
    for title, settings in SETTINGS.items():
        codes, skipped = collections.Counter(), 0
        for k in range(10):
            r = subprocess.run(["cmd", "/d", "/c", str(found[0])], cwd=found[0].parent, env={**clean, **{"DOTNET_" + k_: v for k_, v in settings.items()}}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=900)
            codes[r.returncode] += 1
            skipped += bool(re.search("(?i)skipping execution|skipped", r.stdout))
            if r.returncode and codes[r.returncode] == 1:
                print(f"=== {name}, {title}", r.stdout[-1500:], "=== END", sep="\n", flush=True)
        say(f"{name}, {title}: exit codes of the script {dict(codes)}{f', {skipped} skipped' if skipped else ''}")
result = f"RESULT: {'all right' if not bad else f'NOT as expected: {bad}'}"
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print(result)
sys.exit(bool(bad))
