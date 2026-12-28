"""Checks which precompiled code the multi-core JIT player uses. Needs only Python and the output of the runtime build.

python verify.py --repo <runtime repo> --phase before|after --out <directory>
"""
import argparse, glob, hashlib, os, pathlib, shutil, subprocess, sys, time

p = argparse.ArgumentParser()
p.add_argument("--repo", required=True)
p.add_argument("--phase", required=True, choices=["before", "after"])
p.add_argument("--out", required=True)
p.add_argument("--core-root")
p.add_argument("--tests", help="directory that contains the built tests")
p.add_argument("--sdk", help="directory of the .NET SDK")
p.add_argument("--crossgen2", help="crossgen2 executable or dll")
p.add_argument("--timeout", type=int, default=600)
a = p.parse_args()

WINDOWS = os.name == "nt"
repo = pathlib.Path(a.repo).resolve()
layout = repo / "artifacts/tests/coreclr/windows.x64.Checked"
core_root = pathlib.Path(a.core_root or layout / "Tests/Core_Root").resolve()
tests = pathlib.Path(a.tests or layout).resolve()
sdk = pathlib.Path(a.sdk or repo / ".dotnet").resolve()
out = pathlib.Path(a.out).resolve() / a.phase
if out.exists():
    sys.exit(f"{out} exists already. Move it away first, do not overwrite results.")
work = out / "work"
work.mkdir(parents=True)
here = pathlib.Path(__file__).resolve().parent
exe = ".exe" if WINDOWS else ""
runtime_name = "coreclr.dll" if WINDOWS else "libcoreclr.so" if sys.platform == "linux" else "libcoreclr.dylib"
arm64 = b"arm64" in subprocess.run(["cmd", "/c", "echo", "%PROCESSOR_ARCHITECTURE%"], capture_output=True).stdout.lower() if WINDOWS else os.uname().machine in ("arm64", "aarch64")
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(DOTNET_DbgEnableMiniDump="0", DOTNET_MultiCoreJitMinNumCpus="1")

crossgen2 = pathlib.Path(a.crossgen2 or core_root / f"crossgen2/crossgen2{exe}").resolve()
cg = [str(core_root / f"corerun{exe}"), str(crossgen2)] if crossgen2.suffix == ".dll" else [str(crossgen2)]


def crossgen(output, inputs, *options):
    subprocess.run([*cg, *map(str, inputs), "-o", str(output), "-r", str(core_root / "*.dll"), "--targetos", "windows" if WINDOWS else "linux" if sys.platform == "linux" else "osx",
                    "--targetarch", "arm64" if arm64 else "x64", "-O", *options], check=True, env=base, stdout=subprocess.DEVNULL)


# A framework in which the assembly that BasicTestWithMcj uses has precompiled code, as in the product
root = work / "Core_Root"
shutil.copytree(core_root, root, ignore=shutil.ignore_patterns("*.pdb", "*.dbg", "*.dwarf", "PDB", "superpmi*", "mcs*"))
framework = "System.Collections.Specialized.dll"
(root / framework).unlink()
crossgen(root / framework, [core_root / framework])
base["CORE_ROOT"] = str(root)
corerun = root / f"corerun{exe}"

dotnet = sdk / f"dotnet{exe}"
csc = sorted(glob.glob(str(sdk / "sdk/*/Roslyn/bincore/csc.dll")))[-1]
references = [f"-r:{f}" for f in sorted(core_root.glob("System*.dll")) if "Native" not in f.name]
il = work / "il"
il.mkdir()


def compile(output, kind, source, *more):
    subprocess.run([str(dotnet), csc, "-nologo", "-nostdlib", "-optimize+", "-nowarn:CS1701,CS1702", f"-t:{kind}", *references, *more, f"-out:{output}", str(source)], check=True)


compile(il / "Lib.dll", "library", here / "Lib.cs")
compile(il / "App.dll", "exe", here / "App.cs", f"-r:{il / 'Lib.dll'}")
(work / "Other.cs").write_text("public static class Other { public static int M() => 1; }")
compile(il / "Other.dll", "library", work / "Other.cs")
instruction_set = "dotprod" if arm64 else "avx2"
off = {"DOTNET_EnableArm64Dp" if arm64 else "DOTNET_EnableAVX2": "0"}
for name in ("needs", "default", "composite"):
    d = work / name
    d.mkdir()
    shutil.copy(il / "App.dll", d)
    # "default" has the options of the product: x64 code for Windows and Linux needs AVX2 then
    if name == "composite":
        # Both libraries in one image
        crossgen(d / "all.r2r.dll", [il / "Lib.dll", il / "Other.dll"], "--composite", "--instruction-set", instruction_set)
    else:
        crossgen(d / "Lib.dll", [il / "Lib.dll"], *(["--instruction-set", instruction_set] if name == "needs" else []))


def find(name):
    found = [f for f in tests.rglob(name) if "Core_Root" not in f.parts and "obj" not in f.parts]
    return min(found, key=lambda f: len(str(f)), default=None)


script = ".cmd" if WINDOWS else ".sh"
own, basic = find("McjInstructionSets" + script), find("BasicTestWithMcj" + script)
missing = [n for n, f in (("McjInstructionSets", own), ("BasicTestWithMcj", basic)) if f is None]
if missing and not a.crossgen2:
    sys.exit(f"Missing: {missing}")

FAILS, PASSES, ANY = True, False, None
rows = []


def run(name, commands, env, must_fail, ok):
    """ok(list of exit codes, text) tells if the check passed"""
    log = out / f"{name}.log"
    start = time.time()
    codes = []
    with open(log, "wb") as f:
        for command, cwd in commands:
            process = subprocess.Popen([str(c) for c in command], env={**base, **env}, cwd=cwd, stdout=f, stderr=subprocess.STDOUT)
            try:
                codes.append(process.wait(a.timeout))
            except subprocess.TimeoutExpired:
                if WINDOWS:
                    subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
                process.kill()
                process.wait()
                codes.append("timeout")
    text = log.read_text(errors="replace")
    lines = text.splitlines()
    asserts = [l.strip() + " " + " ".join(x.strip() for x in lines[i + 1:i + 2]) for i, l in enumerate(lines) if "Assert failure" in l or "ASSERT FAILED" in l or "CONTRACT VIOLATION" in l.upper()]
    good = ok(codes, text) and not asserts
    note = (asserts or [l for l in lines if "wrong methods" in l or "main thread compiled" in l][-1:] or [""])[0][:200]
    print(f"{'ok  ' if good else 'FAIL'} {name:28} {codes} {note}", flush=True)
    rows.append(dict(name=name, ok=good, must_fail=must_fail, code=" ".join(map(str, codes)), seconds=round(time.time() - start, 1), note=note))


modes = {"default": {}, "tc0": dict(DOTNET_TieredCompilation="0"), "pgo0": dict(DOTNET_TieredPGO="0"), "wx0": dict(DOTNET_EnableWriteXorExecute="0"), "heapverify": dict(DOTNET_HeapVerify="1"),
         "jitstress1": dict(DOTNET_JitStress="1"), "jitstress2": dict(DOTNET_JitStress="2"), "r2r0": dict(DOTNET_ReadyToRun="0")}
shell = ["cmd", "/c"] if WINDOWS else ["bash"]
for mode, env in modes.items():
    for name, test, must_fail in (("sets", own, FAILS), ("basic", basic, FAILS)):
        if test:
            # The generated script returns 0 also when it skips the test
            run(f"{name}-{mode}", [([*shell, test], test.parent)], env, PASSES if mode == "r2r0" else must_fail if mode == "default" else ANY, lambda c, t: c == [0] and "END EXECUTION - PASSED" in t)
for name in ("needs", "default", "composite"):
    for switch, env in (("off", off), ("on", {})):
        w = work / name / switch
        w.mkdir()
        app = [corerun, work / name / "App.dll", w]
        env = {**env, "DOTNET_MultiCoreJitProfileWriteDelay": "1"}
        run(f"app-{name}-{switch}-record", [([*app, "rec"], w)], env, PASSES, lambda c, t: c == [100])
        run(f"app-{name}-{switch}-play", [([*app, "play"], w)] * 5, {**env, "DOTNET_MultiCoreJitNoProfileGather": "1"}, FAILS if switch == "off" and (name != "default" or not arm64 or sys.platform == "darwin") else ANY, lambda c, t: c == [100] * 5)

if a.phase == "before":
    wrong = [r["name"] for r in rows if r["ok"] == r["must_fail"]]
    result = "RESULT: the bug is reproduced" if not wrong else "RESULT: NOT as expected: " + ", ".join(wrong)
else:
    wrong = [r["name"] for r in rows if not r["ok"]]
    result = "RESULT: all checks pass" if not wrong else "RESULT: FAILED: " + ", ".join(wrong)
runtime = root / runtime_name
digest = f"{runtime.name} sha256 {hashlib.sha256(runtime.read_bytes()).hexdigest()[:16]}"
table = [f"## {a.phase}", "", digest, "", "| check | ok | exit code | seconds | note |", "|---|---|---|---|---|"]
table += [f"| {r['name']} | {r['ok']} | {r['code']} | {r['seconds']} | {r['note']} |" for r in rows]
(out / "summary.md").write_text("\n".join([*table, "", result, ""]))
shutil.rmtree(root, ignore_errors=True)
print(digest, result, sep="\n")
