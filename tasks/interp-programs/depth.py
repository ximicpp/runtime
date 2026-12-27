#!/usr/bin/env python3
"""python depth.py --programs DIR --out DIR NAME=CORE_ROOT NAME=CORE_ROOT [--runs 3]: how deep a recursion gets before the stack overflow, Release, standard stack.
Three modes: J (plain JIT), C (interpreter), A (optimized at the first call). Every run must end with a stack overflow report. Prints the median and the ratio last/first Core_Root.
On Linux and macOS start it after `ulimit -s 1536`, the standard size on Windows."""
import argparse, os, pathlib, statistics, struct, subprocess, sys
p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
p.add_argument("--programs", required=True, type=pathlib.Path); p.add_argument("--out", required=True, type=pathlib.Path); p.add_argument("--runs", type=int, default=3); p.add_argument("roots", nargs="+")
a = p.parse_args(); a.out.mkdir(parents=True, exist_ok=True); roots = dict(x.split("=", 1) for x in a.roots)
I = {"DOTNET_InterpMode": "1", "DOTNET_InterpTieringThreshold": "1"}; M = {"J": {"DOTNET_TieredCompilation": "0"}, "C": {**I, "DOTNET_InterpTieredCompilation": "0"}, "A": {**I, "DOTNET_InterpTieredCompilation": "2"}}
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(("DOTNET_", "COMPLUS_"))}; f = (a.out / "depth.bin").resolve(); bad = 0
exe = "corerun.exe" if os.name == "nt" else "corerun"; rows = ["shape\tmode\t" + "\t".join(roots) + "\tlast/first"]; print(rows[0])
for shape in ("plain", "structs", "compiled", "delegate", "interface", "finally", "catch", "generic", "locals"):
    for m in M:
        d = {}
        for n, r in roots.items():
            v = []
            for _ in range(a.runs):
                q = subprocess.run([str(pathlib.Path(r).resolve() / exe), str(a.programs.resolve() / "Depth.dll"), shape, str(f)], env={**clean, **M[m], "DOTNET_DbgEnableMiniDump": "0"}, capture_output=True, text=True, errors="replace")
                v.append(struct.unpack("<q", f.read_bytes()[:8])[0])
                if "Stack overflow" not in q.stdout + q.stderr: bad += 1; print("NO STACK OVERFLOW REPORT", shape, m, n, hex(q.returncode & 0xffffffff), (q.stdout + q.stderr)[:200])
            d[n] = int(statistics.median(v))
        k = list(d); rows.append(f"{shape}\t{m}\t" + "\t".join(str(d[n]) for n in k) + f"\t{d[k[-1]] / max(1, d[k[0]]):.2f}"); print(rows[-1], flush=True)
(a.out / "depth.tsv").write_text("\n".join(rows) + "\n"); print(f"{bad} runs without a stack overflow report"); sys.exit(bad != 0)
