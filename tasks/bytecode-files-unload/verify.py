"""check.py ... unload: is an unloadable assembly whose methods come from a file released? Then JIT/Regression_2/Runtime_100437 alone, 20 times in each of B and ZB:
it allows only about a millisecond, while the background optimizer may still compile a method of the assembly"""
import argparse, collections, os, pathlib, platform, re, shutil, subprocess, sys

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--framework", action="store_true")
p.add_argument("--parts", action="store_true")
a = p.parse_args()
here, repo, root, tests = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
arch = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
product, backend = repo / f"artifacts/bin/coreclr/windows.{arch}.Release", f"clrjit_universal_interp_{arch}.dll"
if not (root / backend).exists():
    shutil.copy2(product / backend, root / backend)
import winreg
name = winreg.QueryValueEx(winreg.OpenKey(winreg.HKEY_LOCAL_MACHINE, r"HARDWARE\DESCRIPTION\System\CentralProcessor\0"), "ProcessorNameString")[0].strip()
lines, bad = [f"- {platform.platform()}, {name}, {platform.processor()}, {os.cpu_count()} CPUs"], []
command = [sys.executable, "-u", str(here / "aot-check/check.py"), str(root), str(repo / ".dotnet/dotnet.exe"), str(product / "crossgen2")]
if a.parts:
    # A measurement: how many collections each part of the test needs, with 0 and with 50 ms before the first one. Expected with 50 ms: 2 everywhere
    q = subprocess.run([*command, "unload-parts", "20"], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    (out / "unload-parts.txt").write_text(q.stdout, encoding="utf-8")
    lines += [f"- {l}" for l in q.stdout.splitlines()]
    if q.returncode or "RESULT unload-parts: 0 never collected" not in q.stdout or "NO FILE" in q.stdout:
        bad.append("unload-parts")
    pause = None
    for l in q.stdout.splitlines():
        if m := re.search(r"first collection after (\d+) ms", l):
            pause, setting = m[1], l.split(", first collection")[0]
        elif pause == "50" and (m := re.search(r"most (\d+), more than", l)) and int(m[1]) != 2:
            lines.append(f"- FINDING, with 50 ms not 2 collections: {setting}: {l.strip()}")
    result = f"RESULT: {'all right' if not bad else f'NOT all right: {bad}'}"
    (out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
    print("\n".join([*lines, result]))
    sys.exit(bool(bad))
q = subprocess.run([*command, "unload"], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
print(q.stdout.replace("RESULT ", "PART: "), flush=True)
lines += [f"- {l}" for l in q.stdout.splitlines()]
if q.returncode or "0 wrong" not in q.stdout or "NOT COLLECTED" in q.stdout:
    bad.append("unload")
test = next(f for f in tests.rglob("Runtime_100437.dll") if "obj" not in f.relative_to(tests).parts)
q = subprocess.run([*command, "files", str(test.parent)], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
lines.append(f"- files of the test: {(q.stdout.strip().splitlines() or ['nothing'])[-1]}")
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), CORE_LIBRARIES=str(root), DOTNET_DbgEnableMiniDump="0")
B = {"DOTNET_InterpMode": "1", "DOTNET_InterpTieredCompilation": "1", "DOTNET_InterpTieringThreshold": "1"}
Z = {**B, "DOTNET_InterpPrecompiledPath": "."}
for title, env in (("B, without files", B), ("ZB, optimized again at the second call", {**Z, "DOTNET_InterpPrecompiledCalls": "1"}), ("with files, never optimized again", {**Z, "DOTNET_InterpPrecompiledCalls": "0"}),
                   ("X, optimized on the calling thread", {**Z, "DOTNET_InterpTieredCompilation": "2"})):
    codes = collections.Counter(subprocess.run([str(root / "corerun.exe"), str(test)], cwd=test.parent, env={**clean, **env}, stdin=subprocess.DEVNULL, capture_output=True, timeout=600).returncode for _ in range(20))
    lines.append(f"- Runtime_100437, {title}, 20 times one after the other: exit codes {dict(codes)}")
    print(lines[-1], flush=True)
if "--framework" in sys.argv:
    # In the quick set the framework had files too, and there the test failed four times of four
    q = subprocess.run([*command, "files", str(root)], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    lines.append(f"- files of the framework: {(q.stdout.strip().splitlines() or ['nothing'])[-1]}, {len(list(root.glob('System*.ibc')))} System*.ibc")
    for title, env in (("B, without files", B), ("ZB, optimized again at the second call", {**Z, "DOTNET_InterpPrecompiledCalls": "1"}), ("with files, never optimized again", {**Z, "DOTNET_InterpPrecompiledCalls": "0"}), ("X, optimized on the calling thread", {**Z, "DOTNET_InterpTieredCompilation": "2"})):
        ends = [subprocess.run([str(root / "corerun.exe"), str(test)], cwd=test.parent, env={**clean, **env}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=600) for _ in range(20)]
        lines.append(f"- Runtime_100437, THE FRAMEWORK HAS FILES TOO, {title}, 20 times: exit codes {dict(collections.Counter(e.returncode for e in ends))}")
        print(lines[-1], next((e.stdout[-600:] for e in ends if e.returncode != 100), ""), flush=True)
    q = subprocess.run([*command, "unload"], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace")
    lines += [f"- the framework has files too: {l}" for l in q.stdout.splitlines()]
    if q.returncode or "0 wrong" not in q.stdout or "NOT COLLECTED" in q.stdout:
        bad.append("unload with files of the framework")
result = f"RESULT: {'all right' if not bad else f'NOT all right: {bad}'}"
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print("\n".join([*lines, result]))
sys.exit(bool(bad))
