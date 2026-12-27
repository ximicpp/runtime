"""1. Many threads load the same new DLL at the same moment. One runtime with three settings of QA_LAYOUT_FLAGS: 3 = the writes to a new
layout take longer, 7 = the same and its address is published with a barrier, 0 = as shipped.
2. One compiled program without threads, 1,000 times, 8 at a time"""
import argparse, collections, hashlib, os, pathlib, platform, re, signal, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--seconds", type=int, default=40)
p.add_argument("--rounds", type=int, default=4)
p.add_argument("--runs", type=int, default=1000)
a = p.parse_args()
here, core_root = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.core_root).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path[:0] = [str(here.parent), str(here.parent / "async-catch-result")]
from evidence import Evidence
from programs import build
evidence = Evidence(out, [core_root, core_root / "PDB"])
build(here, a.repo, core_root, [(f"{n}.dll", [f"{n}.cs"], ()) for n in ("ConcurrentLoads", "genexc_7102")])
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
base.update(CORE_ROOT=str(core_root), DOTNET_DbgEnableMiniDump="0")
print(platform.machine(), os.cpu_count(), "CPUs", hashlib.sha256((core_root / "libcoreclr.so").read_bytes()).hexdigest()[:16])
subprocess.run(["lscpu"])


def run(name, program, arguments, settings, limit):
    log, start = out / f"{name}.log", time.time()
    with open(log, "wb") as f:
        process = subprocess.Popen([str(core_root / "corerun"), str(here / program), *map(str, arguments)], env={**base, **settings}, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, start_new_session=True)
        try:
            code = process.wait(limit)
        except subprocess.TimeoutExpired:
            evidence.hang(process.pid, name, log, key=program)
            os.killpg(process.pid, signal.SIGKILL)
            process.wait()
            code = "timeout"
    if code not in (100, 101, "timeout"):
        evidence.crash(name, start, log, key=program)
    return code, log


workers, failures = 3 if os.cpu_count() < 4 else 4, collections.Counter()
for part in range(1, a.rounds + 1):
    for flags in (3, 7, 0):
        code, log = run(f"loads-{part}-{flags}", "ConcurrentLoads.dll", (a.seconds, workers), {"QA_LAYOUT_FLAGS": str(flags)}, a.seconds + 60)
        lines = log.read_text(errors="replace").strip().splitlines()
        found = re.findall(r"(\d+) failures", lines[-1]) if lines else []
        failures[flags] += int(found[0]) if found else 0
        print(f"part {part} flags {flags}: exit {code}", *lines[-4:], sep=" | ", flush=True)

codes, texts = collections.Counter(), collections.Counter()


def once(i):
    code, log = run(f"program-{i}", "genexc_7102.dll", (), {}, 120)
    data = log.read_bytes()
    digest = f"{len(data)} bytes {hashlib.sha256(data).hexdigest()[:12]}"
    if code == 100:
        texts[digest] += 1
        if texts[digest] > 1:
            log.unlink()
    else:
        print(f"=== OUTPUT program {i}: exit {code}, {digest}", data.decode(errors="replace")[-2500:], "=== END", sep="\n", flush=True)
    return code


with ThreadPoolExecutor(8) as pool:
    codes.update(pool.map(once, range(a.runs)))
print("program:", dict(codes), dict(texts))
print(f"RESULT: failed loads with flags 3: {failures[3]}, 7: {failures[7]}, 0: {failures[0]}; program: {codes[100]} of {a.runs} runs end with 100, {len(texts)} different outputs")
