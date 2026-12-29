#!/usr/bin/env python3
"""measure.py TREE CORE_ROOT 1=FOLDER 2=FOLDER ... [--rounds 3] [--bench-rounds 2] [--cores 0,2] [--no-bench]
Times calls of machine code from interpreted code with several builds of coreclr.dll, side by side on one machine.
TREE       the folder with .dotnet and artifacts (crossgen2); no sources are needed
CORE_ROOT  a complete Core_Root of the unchanged build with coreclr.pdb beside coreclr.dll; it is never changed and is measured as "0"
N=FOLDER   variant N: a folder with coreclr.dll and coreclr.pdb of the changed build, everything else is taken from CORE_ROOT
Start it from a Visual Studio x64 command prompt (dumpbin). An administrator is not needed. Results: what it prints and the folder out (measure-out beside this file).
1. machine code of the executor and the call functions (seconds)   2. time per call (speed.cs, about 10 s per build and round)
3. benchmarks of dotnet/performance (bench.py, needs the internet; 34 benchmarks x builds x rounds x 2.2 s / 2 cores: 8 states x 2 rounds = 10 minutes)"""
import argparse, collections, glob, gzip, os, re, shutil, subprocess, sys, time
p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter); p.add_argument('tree'); p.add_argument('root'); p.add_argument('variants', nargs='*')
p.add_argument('--rounds', type=int, default=3); p.add_argument('--bench-rounds', default='2'); p.add_argument('--cores', default='0,2'); p.add_argument('--no-bench', action='store_true'); a = p.parse_args()
J = os.path.join; WIN = os.name == 'nt'; EXE = '.exe' if WIN else ''; LIB = 'coreclr.dll' if WIN else 'libcoreclr.so'; OS = 'windows' if WIN else 'linux'
H = os.path.dirname(os.path.abspath(__file__)); T = os.path.abspath(a.tree); ROOT = os.path.abspath(a.root); W = J(H, 'measure-work'); O = J(H, 'measure-out'); shutil.rmtree(W, True); shutil.rmtree(O, True); os.makedirs(W); os.makedirs(O)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(('DOTNET_', 'COMPLUS_'))}; t0 = time.time(); failed = []
def say(*x): print(*x, flush=True)
def head(x): say(f'\n=== {x} (after {time.time() - t0:.0f} s)')
def run(cmd, env=None, cwd=None, timeout=900):
    try: r = subprocess.run(cmd, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors='replace', env={**clean, **(env or {})}, cwd=cwd, timeout=timeout)
    except Exception as e: failed.append(str(e)[:300]); say('FAILED', str(e)[:300]); return ''
    if r.returncode not in (0, 100): failed.append(f'exit {r.returncode & 0xffffffff:#x}: {" ".join(cmd)[:200]}'); say(failed[-1], '\n', r.stdout[-1500:])
    return r.stdout
def newest(*x):
    r = sorted(glob.glob(J(T, *x), recursive=True), key=os.path.getmtime)
    if not r: sys.exit('not found: ' + J(T, *x))
    return r[-1]

# One folder per build: hard links to CORE_ROOT, only the file of the runtime differs
ROOTS = {'0': ROOT}; FROM = {'0': ROOT}
for x in a.variants:
    n, _, d = x.partition('='); FROM[n] = d = os.path.abspath(d); r = ROOTS[n] = J(W, 'root' + n)
    if not os.path.exists(J(d, LIB)): sys.exit(f'{n}: no {LIB} in {d}')
    os.makedirs(r)
    for q in os.scandir(ROOT):
        if q.is_file() and q.name.lower() not in (LIB, 'coreclr.pdb'):
            try: os.link(q.path, J(r, q.name))
            except OSError: shutil.copy2(q.path, J(r, q.name))
    shutil.copy2(J(d, LIB), J(r, LIB))
for n in ROOTS: say(f'{n}: {FROM[n]}, {LIB} {os.path.getsize(J(ROOTS[n], LIB))} bytes')

head('1. machine code')
if WIN and not shutil.which('dumpbin'): failed.append('no dumpbin: start it from a Visual Studio x64 command prompt')
elif WIN:
    say(f'{"":6}{"instructions of the executor":>30}{"its calls of memcpy":>22}{"its calls through a pointer":>30}{"its rep movs":>14}{"rep movs in vector operations":>31}{"call functions":>16}{"with memcpy":>13}{"with a cookie":>15}')
    for n in ROOTS:
        d = subprocess.Popen(['dumpbin', '/nologo', '/disasm:nobytes', J(FROM[n], LIB)], stdout=subprocess.PIPE, text=True, errors='replace'); name = ''; F = collections.defaultdict(list)
        with gzip.open(J(O, f'{n}-coreclr.asm.gz'), 'wt', encoding='utf-8', errors='replace', compresslevel=4) as z:
            for l in d.stdout:
                z.write(l)
                if l[:1] not in (' ', '\n', '') and l.rstrip().endswith(':'): name = l.strip()
                elif 'InterpExecMethod@@' in name or 'InterpShapeCall@' in name or 'InterpVectorOp@@' in name: F[name].append(l)
        ex = [v for k, v in F.items() if 'InterpExecMethod@@' in k]; ex = max(ex, key=len) if ex else []; sh = [v for k, v in F.items() if 'InterpShapeCall@' in k]; has = lambda v, w: any(w in l for l in v)
        say(f'{n:6}{len(ex):30}{sum("call" in l and "memcpy" in l for l in ex):22}{sum("call" in l and "ptr [" in l for l in ex):30}{sum("rep movs" in l for l in ex):14}{sum("rep movs" in l for k, v in F.items() if "InterpVectorOp@@" in k for l in v):31}{len(sh):16}{sum(has(v, "memcpy") for v in sh):13}{sum(has(v, "__security_check_cookie") for v in sh):15}')
        if not ex: failed.append(f'{n}: no function names, is coreclr.pdb beside coreclr.dll?')

head('2. time per call, smallest of all rounds, ns')
SDK = J(T, '.dotnet', 'dotnet' + EXE); CSC = newest('.dotnet', 'sdk', '*', 'Roslyn', 'bincore', 'csc.dll'); REF = newest('.dotnet', 'packs', 'Microsoft.NETCore.App.Ref', '*', 'ref', 'net*'); CG = newest('artifacts', 'bin', 'coreclr', '*', 'crossgen2', 'crossgen2.dll')
def csc(out, *src): run([SDK, CSC, '-noconfig', '-nologo', '-nostdlib', '-unsafe', '-optimize+', '-langversion:preview', '-nowarn:CS0436,CS0649,CS1701,CS8632', '-out:' + out, *(f'-r:{x}' for x in glob.glob(J(REF, '*.dll'))), *src])
S = J(W, 'speed'); os.makedirs(J(S, 'il')); csc(J(S, 'il', 'lib.dll'), '-t:library', J(H, 'speedlib.cs')); csc(J(S, 'main.dll'), '-t:exe', '-r:' + J(S, 'il', 'lib.dll'), J(H, 'speed.cs'))
run([SDK, CG, J(S, 'il', 'lib.dll'), '-o', J(S, 'lib.dll'), '-r', J(ROOT, '*.dll'), '--targetos', OS, '--targetarch', 'x64', '-O'])
BENCH = [(n, n, '1') for n in ROOTS] + [(n + 'off', n, '0') for n in ROOTS if n in ('0', '1')]; STATES = BENCH + [(n + 'nr', n, '1') for n in ROOTS]; best = {}
for r in range(a.rounds):
    for s, n, m in STATES[r % len(STATES):] + STATES[:r % len(STATES)]:
        o = run([J(ROOTS[n], 'corerun' + EXE), 'main.dll'], env={'CORE_ROOT': ROOTS[n], 'DOTNET_InterpMode': '1', 'DOTNET_InterpTieredCompilation': m, 'DOTNET_ProfApi_RejitOnAttach': '0' if s.endswith('nr') else '1'}, cwd=S); open(J(O, f'speed-{s}.txt'), 'a').write(o)
        for k, v in re.findall(r'^(.{34})\s*([\d.]+) ns', o, re.M): best[k, s] = min(best.get((k, s), 1e9), float(v))
say('Columns: build; "off" = without the optimizer (InterpTieredCompilation=0); "nr" = with the optimizer and ProfApi_RejitOnAttach=0, like version 16\n' + ' ' * 34 + ''.join(f'{s:>8}' for s, *_ in STATES))
for k in dict.fromkeys(k for k, _ in best): say(k + ''.join(f'{best.get((k, s), float("nan")):8.1f}' for s, *_ in STATES))

if not a.no_bench:
    head('3. dotnet/performance')
    r = subprocess.run([sys.executable, J(H, 'bench.py'), T, *(f'{s}={ROOTS[n]};InterpTieredCompilation={m}' for s, n, m in BENCH), '--rounds', a.bench_rounds, '--cores', a.cores, '--out', J(O, 'bench-out')], env=clean).returncode
    if r: failed.append(f'bench.py: exit {r}')
head('DONE' if not failed else 'DONE WITH FAILURES: ' + '; '.join(failed)); say('Please send back this output and the folder measure-out.'); sys.exit(1 if failed else 0)
