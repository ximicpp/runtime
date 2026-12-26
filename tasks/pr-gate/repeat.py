#!/usr/bin/env python3
"""repeat.py <Core_Root of main> <Core_Root with the changes> <out dir> [runs] [jobs]
Runs a few stack overflow cases many times on both builds and counts how they end. A process that doesn't end is described from /proc before it is killed.
A hang is only news if it is more frequent with the changes than on main."""
import collections, os, pathlib, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor

here = pathlib.Path(__file__).resolve().parent
roots = {"main": sys.argv[1], "changes": sys.argv[2]}
out = pathlib.Path(sys.argv[3]).resolve()
runs = int(sys.argv[4]) if len(sys.argv) > 4 else 40
jobs = int(sys.argv[5]) if len(sys.argv) > 5 else os.cpu_count() or 4
nasty, depth = here / "crashset/crash/nasty/Nasty.dll", here / "crashset/crash/depth/So.dll"
CASES = {
    "sofilter i3": ([nasty, "sofilter", "1"], {"DOTNET_InterpMode": "3"}),
    "sofilter": ([nasty, "sofilter", "1"], {}),
    "depth catch k222": ([depth, "catch", str((1 << 20) + 222 * 16384)], {}),
    "depth finally k74": ([depth, "finally", str((1 << 20) + 74 * 16384)], {}),
}
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}
clean.update(DOTNET_DbgEnableMiniDump="0", DOTNET_GCHeapHardLimit="0x30000000")
out.mkdir(parents=True, exist_ok=True)


def threads(pid):
    text = []
    for task in sorted(pathlib.Path(f"/proc/{pid}/task").glob("*")):
        line = [task.name]
        for name in ("comm", "wchan", "syscall", "stat"):
            try:
                value = (task / name).read_text().strip()
                line.append(f"{name}={value.rsplit(')', 1)[-1].split()[0] if name == 'stat' else value}")
            except OSError as e:
                line.append(f"{name}: {e.strerror}")
        text.append(" ".join(line))
    return "\n".join(text)


def run(job):
    case, build, i = job
    argv, env = CASES[case]
    log = out / f"{case.replace(' ', '-')}.{build}.{i}.txt"
    with open(log, "wb") as f:
        p = subprocess.Popen([os.path.join(roots[build], "corerun"), *map(str, argv)], cwd=out, stdout=f, stderr=subprocess.STDOUT, env={**clean, "CORE_ROOT": roots[build], "CORE_LIBRARIES": roots[build], **env})
        try:
            code = p.wait(150)
        except subprocess.TimeoutExpired:
            first = threads(p.pid)
            time.sleep(5)
            second = threads(p.pid)
            p.kill()
            p.wait()
            code = None
    text = log.read_text(errors="replace")
    result = ("hang" if code is None else "message" if "Stack overflow" in text else f"silent {code}" if not text.strip() else f"exit {code}")
    if code is None:
        result += " after the message" if "Stack overflow" in text else " before the message"
        log.write_text(text[-20000:] + "\n\n=== threads\n" + first + "\n\n=== threads 5 seconds later\n" + second + "\n")
    elif result == "message":
        log.unlink()
    return case, build, result


# Alternate the builds, so that both see the same load
work = [(case, build, i) for i in range(runs) for case in CASES for build in roots]
with ThreadPoolExecutor(jobs) as pool:
    results = list(pool.map(run, work))
count = collections.defaultdict(collections.Counter)
for case, build, result in results:
    count[case, build][result] += 1
lines = ["| case | build | results |", "|---|---|---|"] + [f"| {c} | {b} | {', '.join(f'{k}: {v}' for k, v in sorted(count[c, b].items()))} |" for c in CASES for b in roots]
hangs = {b: sum(v for c in CASES for k, v in count[c, b].items() if k.startswith("hang")) for b in roots}
total = runs * len(CASES)
lines += ["", f"RESULT: hangs on main {hangs['main']} of {total}, with the changes {hangs['changes']} of {total}"]
(out / "summary.md").write_text("\n".join(lines) + "\n")
print("\n".join(lines))
