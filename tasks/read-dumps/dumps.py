"""dumps.py REPO RESULTS: the complete stack of the crash in the dumps that another job kept in C:\\kept. Windows only"""
import os, pathlib, subprocess, sys

results, kept = pathlib.Path(sys.argv[2]), pathlib.Path(r"C:\kept\after\dumps")
(results / "after").mkdir(parents=True, exist_ok=True)
cdb = r"C:\Program Files (x86)\Windows Kits\10\Debuggers\x64\cdb.exe"
commands = results / "commands.txt"
# One command in each line: an error ends only its own line
commands.write_text(r""".echo === EXCEPTION
.exr -1
.echo === IN SHUTDOWN
dd coreclr!g_fEEShutDown L1
.echo === ADDRESS
!address @$exr_param1
.echo === THREADS
~
.echo === MODULES
lm
.echo === THREAD LIST
dt coreclr!EbrCollector coreclr!g_EbrCollector
r $t2 = @@c++(#FIELD_OFFSET(coreclr!EbrThreadData, m_pNext))
r $t1 = poi(coreclr!g_EbrCollector + @@c++(#FIELD_OFFSET(coreclr!EbrCollector, m_pThreadListHead)))
r $t3 = 0
.for (; (@$t1 != 0) & (@$t3 < 20); r $t3 = @$t3 + 1) { .printf "node %p\n", @$t1; !address @$t1; dt coreclr!EbrThreadData @$t1; r $t1 = poi(@$t1 + @$t2) }
.echo === STACK
.ecxr
kn ffff
.echo === END OF THE STACK
q
""")
found = sorted(kept.glob("*.dump"))
print([(f.name, f.stat().st_size >> 20) for f in kept.iterdir()], flush=True)
for dump in found:
    text = subprocess.run([cdb, "-z", str(dump), "-y", rf"{kept};srv*C:\symbols*https://msdl.microsoft.com/download/symbols", "-lines", "-c", f"$<{commands}"],
                          stdin=subprocess.DEVNULL, capture_output=True, text=True, errors="replace", timeout=1200).stdout
    (results / f"after/{dump.stem}.txt").write_text(text, encoding="utf-8")
    before, _, stack = text.partition("=== STACK")
    lines = stack.splitlines()
    print(f"=== DUMP {dump.name}", before[before.find("=== EXCEPTION"):], f"=== STACK, {len(lines)} lines, the last 150 of them", *lines[-150:], sep="\n", flush=True)
result = f"RESULT: read {len(found)} dumps"
print(result)
(results / "after.txt").write_text(result + "\n")
