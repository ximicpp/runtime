"""Time and peak memory of the native Release build of CoreCLR on macOS, with LTO (patch 0001) and without it. Once a second
it adds up the memory (physical footprint) of all compilers and linkers and reads the swap and the memory pressure.

python verify.py --repo <runtime repo> --phase after --out <directory>
"""
import argparse, ctypes, pathlib, platform, re, shutil, subprocess, sys, threading, time

p = argparse.ArgumentParser()
for name in ("--repo", "--phase", "--out"):
    p.add_argument(name, required=True)
p.add_argument("--core-root")
p.add_argument("--tests")
a = p.parse_args()
repo, out = pathlib.Path(a.repo).resolve(), pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
arch = "arm64" if platform.machine() == "arm64" else "x64"
library = ctypes.CDLL("/usr/lib/libproc.dylib")
summary = open(out / "summary.md", "w")


def say(text=""):
    print(text, flush=True)
    summary.write(text + "\n")
    summary.flush()


def sysctl(name):
    return subprocess.run(["sysctl", "-n", name], capture_output=True, text=True).stdout.strip()


def footprint(pid):
    buffer = (ctypes.c_uint64 * 64)()
    return 0 if library.proc_pid_rusage(pid, 4, ctypes.byref(buffer)) else buffer[9]


def sample(stop, rows, start):
    while not stop.wait(1):
        ps = subprocess.run(["ps", "-axo", "pid=,args="], capture_output=True, text=True).stdout.splitlines()
        tools = []
        for line in ps:
            pid, _, command = line.strip().partition(" ")
            program = command.split(" ")[0].rsplit("/", 1)[-1]
            if program in ("ld", "ld-classic", "clang", "clang++", "dsymutil", "lld"):
                target = re.search(r" -o (\S+)", command)
                tools.append((footprint(int(pid)), program, target[1].rsplit("/", 1)[-1] if target else ""))
        swap = float(re.search(r"used = ([\d.]+)M", sysctl("vm.swapusage"))[1])
        rows.append((time.time() - start, sum(t[0] for t in tools), swap, int(sysctl("kern.memorystatus_vm_pressure_level") or 0), [t for t in tools if t[1].startswith("ld")]))


def build(name):
    for directory in ("obj", "bin"):
        shutil.rmtree(repo / f"artifacts/{directory}/coreclr/osx.{arch}.Release", ignore_errors=True)
    rows, stop, start = [], threading.Event(), time.time()
    thread = threading.Thread(target=sample, args=(stop, rows, start))
    thread.start()
    code = subprocess.run(["./build.sh", "-s", "clr.native", "-c", "Release", "-arch", arch], cwd=repo).returncode
    stop.set()
    thread.join()
    seconds = time.time() - start
    top = max(rows, key=lambda r: r[1])
    say(f"\n## {name}\n\n- exit code {code}, {seconds / 60:.1f} minutes")
    say(f"- compilers and linkers together: at most {top[1] / 1e9:.1f} GB, after {top[0] / 60:.1f} minutes, linkers then: {[(t[2], round(t[0] / 1e9, 1)) for t in top[4]]}")
    say(f"- swap used: {rows[0][2]:.0f} MB at the start, at most {max(r[2] for r in rows):.0f} MB; memory pressure level at most {max(r[3] for r in rows)} (1 normal, 2 warning, 4 critical), {sum(r[3] > 1 for r in rows)} samples above 1")
    say(f"- most linkers at once: {max(len(r[4]) for r in rows)}")
    peak, first, last = {}, {}, {}
    for t, _, _, _, linkers in rows:
        for size, _, target in linkers:
            peak[target] = max(peak.get(target, 0), size)
            first.setdefault(target, t)
            last[target] = t
    say("\n| file | peak GB of the linker | seconds |\n|---|---|---|")
    for target, size in sorted(peak.items(), key=lambda x: -x[1])[:14]:
        say(f"| {target} | {size / 1e9:.2f} | {last[target] - first[target] + 1:.0f} |")
    return code


say(f"{platform.machine()}, {sysctl('machdep.cpu.brand_string')}, {sysctl('hw.ncpu')} cores, {int(sysctl('hw.memsize')) / 2**30:.0f} GB, macOS {platform.mac_ver()[0]}")
codes = [build("With LTO")]
subprocess.run(["git", "checkout", "-q", "HEAD~1", "--", "eng", "src"], cwd=repo, check=True)
codes.append(build("Without LTO"))
say("\nRESULT: " + ("both builds finished" if codes == [0, 0] else f"exit codes {codes}"))
