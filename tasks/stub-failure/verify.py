"""The runtime throws while it creates a call stub (planted, test only). main.cs has 10 kinds of calls at 14 places around try regions, three times each; ref.cs is the
same with methods that really throw. Each line has to be like in ref.cs, or right because no new stub was needed (main.cs with the JIT). --at-least: lines that fail as expected"""
import argparse, collections, os, pathlib, platform, re, shutil, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
here, repo, root = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
arch = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
backend = f"clrjit_universal_interp_{arch}.dll"
if not (root / backend).exists():
    shutil.copy2(next((repo / "artifacts/bin/coreclr").glob(f"windows.{arch}.*/{backend}")), root / backend)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
csc = next((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))
(out / "refs.rsp").write_text("\n".join(f'-r:"{f}"' for f in root.glob("System*.dll") if ".Native" not in f.name))
for name, more in (("lib", ["-target:library"]), ("main", [f"-r:{out / 'lib.dll'}"]), ("ref", [])):
    subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-unsafe+", "-langversion:preview", "-nowarn:CS0162,CS0649,CS8321", f"-out:{out / name}.dll", *more, f"@{out / 'refs.rsp'}", str(here / f"{name}.cs")], check=True, env=clean)
lines, bad = [f"- {platform.platform()}, {platform.processor()}, {'Checked' if 'Checked' in a.tests else 'Release'}, interpexec.cpp is blob {subprocess.run(['git', 'hash-object', 'src/coreclr/vm/interpexec.cpp'], cwd=repo, capture_output=True, text=True).stdout.strip()[:11]}"], []


def run(name, title, env):
    began = time.time()
    try:
        q = subprocess.run([str(root / "corerun.exe"), str(out / f"{name}.dll")], cwd=out, env={**clean, "DOTNET_TieredCompilation": "0", **env}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors="replace", timeout=1200)
        code, text = q.returncode, q.stdout
    except subprocess.TimeoutExpired as e:
        code, text = "HANGS", (e.stdout or b"").decode(errors="replace")
    (out / f"{name}-{re.sub('[^A-Za-z0-9]+', '-', title)}.txt").write_text(f"{text}\nexit code {code}\n", encoding="utf-8")
    return code, text.splitlines(), time.time() - began


code_r, expected, _ = run("ref", "JIT", {})
code_o, right, _ = run("main", "JIT", {})
lines.append(f"- JIT: ref.dll exit code {code_r}, {len(expected)} lines; main.dll exit code {code_o}, {len(right)} lines, {sum(x != y for x, y in zip(expected, right))} of them different from ref.dll")
if code_r != 100 or code_o != 100 or len(expected) != len(right) or len(right) < 400:
    bad.append("JIT")
P, ALL = {"DOTNET_Interpreter": "P:*"}, {"DOTNET_Interpreter": "*"}
T = lambda tier, threshold=None, **more: {"DOTNET_InterpTieredCompilation": str(tier), **({"DOTNET_InterpTieringThreshold": str(threshold)} if threshold else {}), **more}
for title, env in (("first version", {**P, **T(0)}), ("optimized at the first call", {**P, **T(2, 1)}), ("optimized at the third call", {**P, **T(2, 3)}), ("optimized inside loops", {**P, **T(2, 60, DOTNET_InterpOSRStress="2")}),
                   ("everything interpreted, first version", {**ALL, **T(0)}), ("everything interpreted, optimized", {**ALL, **T(2, 1)}), ("optimized, GCStress=3", {**P, **T(2, 1, DOTNET_GCStress="3")})):
    code, got, took = run("main", title, env)
    failed = sum(z == x != y for x, y, z in zip(expected, right, got))
    none = sum(z == y != x for x, y, z in zip(expected, right, got))
    wrong = [z for x, y, z in zip(expected, right, got) if z not in (x, y)]
    asserts = [l for l in got if re.search(r"Assert failure|CONTRACT VIOLATION|Fatal error", l)]
    lines.append(f"- {title}: exit code {code}, {len(got)} lines, failed as expected {failed}, no stub needed {none}, WRONG {len(wrong)} {wrong[:4]}, asserts {len(asserts)} {asserts[:2]}, {took:.0f} s")
    print(lines[-1], flush=True)
    if wrong or asserts or code != 100 or len(got) != len(right) or failed < 50:
        bad.append(title)
        print(f"=== {title}, wrong lines and the end", *[f"  now {z}\n    ref {x}\n    JIT {y}" for x, y, z in zip(expected, right, got) if z not in (x, y)][:40], "---", *got[-40:], "=== END", sep="\n", flush=True)
result = f"RESULT: {'all right' if not bad else f'NOT all right: {bad}'}"
(out / "summary.md").write_text("\n".join([*lines, "", result]) + "\n", encoding="utf-8")
print("\n".join([*lines, result]))
sys.exit(bool(bad))
