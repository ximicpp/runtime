"""One of the random programs of async-catch-result alone on the machine, interpreted, with a GC at each allocation.
Shows the CPU time of the process every minute: rising steadily = slow, standing still = hanging. After the limit, the stacks of all threads"""
import argparse, os, pathlib, platform, shutil, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests", "program"):
    p.add_argument("--" + name, required=True)
p.add_argument("--minutes", type=int, default=60)
a = p.parse_args()
WINDOWS = os.name == "nt"
here = pathlib.Path(__file__).resolve().parent.parent / "async-catch-result"
core_root, out = pathlib.Path(a.core_root).resolve(), pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(here))
from programs import build
n = a.program
build(here / "random", a.repo, core_root, [(f"programs/{n}/Q.dll", ["src/H.cs", f"src/{n}/Q.cs"], None), (f"programs/{n}/P.dll", [f"src/{n}/P.cs"], (f"programs/{n}/Q.dll",))])


def cpu_seconds(process):
    if WINDOWS:
        import ctypes
        from ctypes import wintypes
        t = [wintypes.FILETIME() for _ in range(4)]
        ctypes.windll.kernel32.GetProcessTimes(wintypes.HANDLE(int(process._handle)), *map(ctypes.byref, t))
        return sum((x.dwHighDateTime << 32) + x.dwLowDateTime for x in t[2:]) / 1e7
    fields = pathlib.Path(f"/proc/{process.pid}/stat").read_text().rsplit(")", 1)[1].split()
    return (int(fields[11]) + int(fields[12])) / os.sysconf("SC_CLK_TCK")


def stacks(process):
    if WINDOWS:
        kinds = [pathlib.Path(os.environ[v]) / "Windows Kits/10/Debuggers" / platform.machine().lower().replace("amd64", "x64") / "cdb.exe" for v in ("ProgramFiles(x86)", "ProgramFiles") if v in os.environ]
        cdb = next((k for k in kinds if k.exists()), None)
        command = cdb and [str(cdb), "-pv", "-p", str(process.pid), "-y", str(core_root / "PDB"), "-lines", "-c", "!runaway 7; .time; ~*kn 80; q"]
    else:
        command = shutil.which("gdb") and ["sudo", "gdb", "-p", str(process.pid), "-batch", "-ex", "thread apply all bt 80"]
    if not command:
        print("no debugger here")
        return
    for i in range(2):  # Two times, to see what moves
        try:
            print(f"=== STACKS {i + 1}", subprocess.run(command, stdin=subprocess.DEVNULL, capture_output=True, text=True, errors="replace", timeout=600).stdout, sep="\n", flush=True)
        except subprocess.TimeoutExpired:
            print("the debugger did not end", flush=True)
        time.sleep(30)


env = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
env.update(CORE_ROOT=str(core_root), CORE_LIBRARIES=str(core_root), DOTNET_DbgEnableMiniDump="0", DOTNET_GCHeapHardLimit="0x40000000", DOTNET_InterpMode="1", DOTNET_GCStress="3")
log, start, code = out / f"{n}.log", time.time(), None
with open(log, "wb") as f:
    process = subprocess.Popen([str(core_root / ("corerun.exe" if WINDOWS else "corerun")), "P.dll", "0", "1"], cwd=here / f"random/programs/{n}", env=env, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)
    for minute in range(1, a.minutes + 1):
        try:
            code = process.wait(max(0.1, start + minute * 60 - time.time()))
            break
        except subprocess.TimeoutExpired:
            print(f"minute {minute}: {cpu_seconds(process):.1f} s of CPU time, {log.stat().st_size} bytes of output", flush=True)
    seconds = time.time() - start
    if code is None:
        stacks(process)
        process.kill()
        process.wait()
print(log.read_text(errors="replace")[-3000:])
print(f"RESULT: {n} " + (f"did not end in {a.minutes} minutes" if code is None else f"ends with exit code {code} after {seconds:.0f} s"))
