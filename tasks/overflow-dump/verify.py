"""So2 "filter thread" with the plain JIT of main: an endless recursion that once ended with an access violation and without a message. Stops at
the first run without the message and keeps its dump and stacks"""
import argparse, collections, os, pathlib, subprocess, sys, time

p = argparse.ArgumentParser()
for name in ("repo", "phase", "out", "core-root", "tests"):
    p.add_argument(f"--{name}")
p.add_argument("--runs", type=int, default=50)
a = p.parse_args()
here, repo, root = pathlib.Path(__file__).resolve().parent, pathlib.Path(a.repo).resolve(), pathlib.Path(a.core_root).resolve()
out = pathlib.Path(a.out).resolve() / a.phase
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(here.parent))
from evidence import Evidence, without_secrets
evidence = Evidence(out, [root, root / "PDB", repo / "artifacts/bin/coreclr/windows.x64.Release/PDB"])
csc = sorted((repo / ".dotnet/sdk").glob("*/Roslyn/bincore/csc.dll"))[-1]
for target, more in (("So2T", ["-target:library"]), ("So2", [f"-r:{out / 'So2T.dll'}"])):
    made = subprocess.run([str(repo / ".dotnet/dotnet.exe"), "exec", str(csc), "-nologo", "-noconfig", "-nostdlib", "-optimize+", "-unsafe", "-langversion:preview", f"-out:{out / target}.dll", *more,
                           *(f"-r:{f}" for f in root.glob("System*.dll") if ".Native" not in f.name), str(here.parent / f"stack-limit/programs/{target}.cs")], capture_output=True, text=True)
    if made.returncode:
        sys.exit(f"RESULT: {target} was not compiled {made.stdout[-1500:]}")
# As in the run that showed it: a heap limit, nothing else, four at a time in other shapes are left out
environment = {**without_secrets({k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}), "CORE_ROOT": str(root), "CORE_LIBRARIES": str(root), "DOTNET_DbgEnableMiniDump": "0", "DOTNET_GCHeapHardLimit": "0x20000000"}
counts = collections.Counter()
for i in range(a.runs):
    log, start = out / f"run-{i + 1:02}.txt", time.time()
    with open(log, "wb") as f:
        process = subprocess.Popen([str(root / "corerun.exe"), str(out / "So2.dll"), "filter", "thread"], cwd=out, env=environment, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT)
        try:
            code = hex(process.wait(300) & 0xFFFFFFFF)
        except subprocess.TimeoutExpired:
            code = "timeout"
            print(evidence.hang(process.pid, f"run {i + 1}", log)[:30000])
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True)
    text = log.read_text(errors="replace")
    good = "Stack overflow" in text and code != "timeout"
    counts[f"{code} {'with' if 'Stack overflow' in text else 'WITHOUT'} the message"] += 1
    print(f"run {i + 1}: {code}, {len(text)} characters, {time.time() - start:.0f} s", flush=True)
    if not good:
        print(evidence.crash(f"run {i + 1}", start, log)[:30000], text[-2000:], sep="\n", flush=True)
        break
print("RESULT:", f"{sum(counts.values())} runs of main: {dict(counts)}")
