"""Publishes two programs with the NativeAOT compiler of this build, which has the fix, then builds the compiler again without the fix and does the same.
Without the fix at least PackedStructArray must be wrong, with the fix both must be right."""
import argparse, os, pathlib, platform, shutil, subprocess, sys, tempfile

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
a = p.parse_args()
here, repo = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
WINDOWS = os.name == "nt"
arch = "arm64" if platform.machine().lower() in ("arm64", "aarch64") else "x64"
system, rid = ("windows", f"win-{arch}") if WINDOWS else ("linux", f"linux-{arch}")
dotnet = repo / ".dotnet" / ("dotnet.exe" if WINDOWS else "dotnet")
bin_ = repo / "artifacts/bin"
paths = {
    "IlcToolsPath": bin_ / f"coreclr/{system}.{arch}.Release/ilc",
    "IlcSdkPath": bin_ / f"coreclr/{system}.{arch}.Release/aotsdk",
    "IlcFrameworkPath": bin_ / f"microsoft.netcore.app.runtime.{rid}/Release/runtimes/{rid}/lib/net12.0",
    "IlcFrameworkNativePath": bin_ / f"native/net12.0-{system}-Release-{arch}",
}
env = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
env.update(DOTNET_ROOT=str(repo / ".dotnet"), DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_DbgEnableMiniDump="0")
rows, codes = [], {}


def stop(text):
    print(f"RESULT: {text}")
    sys.exit(1)


for name, path in paths.items():
    print(name, path, "exists" if path.is_dir() else "MISSING", flush=True)
if not all(x.is_dir() for x in paths.values()):
    stop("NOT as expected, a directory of the build is missing")


def execute(name, *command, cwd, limit=1800):
    with open(out / f"{name}.log", "wb") as f:
        try:
            code = subprocess.run([str(c) for c in command], cwd=cwd, env=env, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, timeout=limit).returncode
        except subprocess.TimeoutExpired:
            code = "timeout"
    return code, (out / f"{name}.log").read_text(errors="replace")


def check(build):
    for program in ("PackedStructArray", "ManyFields"):
        folder = pathlib.Path(tempfile.mkdtemp())
        shutil.copy(here / f"{program}.cs", folder / "P.cs")
        (folder / "P.csproj").write_text((here / "P.csproj.txt").read_text().replace("linux-x64", rid))
        code, text = execute(f"{program}-{build}-publish", dotnet, "publish", "-c", "Release", "-o", folder / "out", *(f"/p:{k}={v}{os.sep}" for k, v in paths.items()), cwd=folder)
        if code:
            print(text[-4000:])
            stop(f"NOT as expected, publishing {program} {build} the fix failed with exit code {code}")
        for i in range(3):
            code, text = execute(f"{program}-{build}-run{i + 1}", folder / "out" / ("P.exe" if WINDOWS else "P"), cwd=folder, limit=600)
            codes.setdefault((program, build), []).append(code)
        last = text.strip().splitlines()[-1][:160] if text.strip() else ""
        rows.append(f"| {program} | {build} the fix | {', '.join(map(str, codes[program, build]))} | {last} |")
        print(rows[-1], flush=True)


check("with")
subprocess.run(["git", "checkout", "HEAD~1", "--", "src/coreclr/tools/Common"], cwd=repo, check=True)
if WINDOWS:
    build = ["powershell", "-ExecutionPolicy", "ByPass", "-NoProfile", "-Command", f"& .\\eng\\common\\build.ps1 -msbuildMultiThreaded 0 -restore -build /p:Subset=clr.aot /p:Configuration=Release /p:RuntimeConfiguration=Release /p:TargetArchitecture={arch}; exit $LASTEXITCODE"]
else:
    build = ["./build.sh", "-s", "clr.aot", "-c", "Release", "-rc", "Release", "-arch", arch]
compiler = lambda: max(f.stat().st_mtime for f in paths["IlcToolsPath"].iterdir() if f.is_file())
old = compiler()
code, text = execute("build-without", *build, cwd=repo, limit=7200)
if code or compiler() == old:
    print(text[-4000:])
    stop(f"NOT as expected, building the compiler without the fix: exit code {code}, new files: {compiler() != old}")
check("without")
subprocess.run(["git", "checkout", "HEAD", "--", "src/coreclr/tools/Common"], cwd=repo)
right = all(c == 100 for (_, build), x in codes.items() if build == "with" for c in x)
wrong = all(c != 100 for c in codes["PackedStructArray", "without"])
result = "RESULT: " + ("all checks pass" if right and wrong else "NOT as expected, " + ("wrong with the fix" if not right else "right without the fix, this proves nothing"))
(out / "summary.md").write_text("| program | compiler | exit codes (100 = right) | last line |\n|---|---|---|---|\n" + "\n".join(rows) + "\n\n" + result + "\n", encoding="utf-8")
print(result)
