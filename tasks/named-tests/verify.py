"""Runs official tests with their own scripts in a few settings and prints the full output. --names A,B --settings "default;NAME=VALUE;..." and
--fails A: these have to fail without the change (phase before), all others have to pass"""
import argparse, hashlib, os, pathlib, platform, re, shutil, subprocess, sys, tempfile, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests", "names"):
    p.add_argument(f"--{name}")
p.add_argument("--settings", default="default")
p.add_argument("--fails", default="")
a = p.parse_args()
WINDOWS = os.name == "nt"
root, tests = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.tests).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
print(platform.platform(), platform.machine(), os.cpu_count(), "CPUs", flush=True)
library = root / ("coreclr.dll" if WINDOWS else "libcoreclr.so")
print(f"{a.phase}: {library.name} sha256 {hashlib.sha256(library.read_bytes()).hexdigest()}", flush=True)
if not WINDOWS:
    flags = re.search(r"Features\s*:\s*(.*)", pathlib.Path("/proc/cpuinfo").read_text())
    print("the processor has dot product instructions:", bool(flags) and "asimddp" in flags[1].split(), flush=True)
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(root), DOTNET_DbgEnableMiniDump="0")
lines, wrong = [], []
for name in a.names.split(","):
    file = next(f for f in sorted(tests.rglob(name + (".cmd" if WINDOWS else ".sh"))) if root not in f.parents and "obj" not in f.parts)
    for setting in a.settings.split(";"):
        env = {} if setting == "default" else dict(x.split("=", 1) for x in setting.split(","))
        work, began = pathlib.Path(tempfile.mkdtemp()), time.time()
        shutil.copytree(file.parent, work / name)
        try:
            r = subprocess.run([*(["cmd", "/d", "/c"] if WINDOWS else ["bash"]), str(work / name / file.name)], cwd=work / name, env={**base, **env}, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=900)
            code, text = r.returncode, r.stdout.decode(errors="replace")
        except subprocess.TimeoutExpired as e:
            code, text = "timeout", (e.stdout or b"").decode(errors="replace")
        good = code == 0 and re.search(r"END EXECUTION - PASSED|Expected: 100\s+Actual: 100", text) and not re.search("(?i)skipping execution", text)
        expected = not (a.phase == "before" and name in a.fails.split(","))
        state = "pass" if good else f"FAIL {code}"
        line = f"- {a.phase}, {name}, {setting}: {state}"
        print(f"=== {name} {setting}: {state}, {time.time() - began:.0f} s", text, "=== END", sep="\n", flush=True)
        (out / f"{re.sub('[^A-Za-z0-9]+', '-', name + ' ' + setting)}.log").write_text(text, encoding="utf-8")
        lines.append(line)
        if bool(good) != expected:
            wrong.append(f"{name} {setting}: {state}")
        shutil.rmtree(work, ignore_errors=True)
result = f"RESULT: {'as expected' if not wrong else f'NOT as expected: {wrong}'}"
(out / "summary.md").write_text("\n".join([*lines, result]) + "\n", encoding="utf-8")
print(*lines, result, sep="\n")
sys.exit(bool(wrong))
