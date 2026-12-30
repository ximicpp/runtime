#!/usr/bin/env python3
"""tests.py TREE [--root CORE_ROOT] [--tests DIR] [--jobs N] [--seeds 1,2,..] [--checked]
Compiles the test programs with the tools of a built tree of dotnet/runtime and runs the tests of the direct calls: 9 runs of the
interpreter's own tests, 8 programs with 240 random signatures in 5 settings each, and a table with the time per call.
Needs: build of clr+libs, then `src\\tests\\build.cmd x64 release tree JIT\\interpreter\\Optimizer` (it also makes the Core_Root).
The last line is "RESULT: 49 ok, 0 bad"; the output of each run is in the folder out."""
import argparse, glob, os, re, shutil, subprocess, sys, time
from concurrent.futures import ThreadPoolExecutor
p = argparse.ArgumentParser(); p.add_argument('tree'); p.add_argument('--root'); p.add_argument('--tests'); p.add_argument('--jobs', type=int, default=os.cpu_count() or 4)
p.add_argument('--seeds', default='1,2,3,11,21,22,31,32'); p.add_argument('--checked', action='store_true'); p.add_argument('--set', action='append', default=[], metavar='NAME=VALUE')
a = p.parse_args(); WIN = os.name == 'nt'; EXE = '.exe' if WIN else ''; H = os.path.dirname(os.path.abspath(__file__)); W = os.path.join(H, 'work'); O = os.path.join(H, 'out')
TREE = os.path.abspath(a.tree); CFG = ('windows' if WIN else 'linux') + '.x64.' + ('Checked' if a.checked else 'Release'); J = os.path.join
ROOT = os.path.abspath(a.root or J(TREE, 'artifacts', 'tests', 'coreclr', CFG, 'Tests', 'Core_Root')); TESTS = os.path.abspath(a.tests or J(TREE, 'artifacts', 'tests', 'coreclr', CFG, 'JIT', 'interpreter', 'Optimizer'))
def newest(*x):
    r = sorted(glob.glob(J(TREE, *x), recursive=True), key=os.path.getmtime)
    if not r: sys.exit('not found: ' + J(TREE, *x))
    return r[-1]
DOTNET = J(TREE, '.dotnet', 'dotnet' + EXE); CSC = newest('.dotnet', 'sdk', '*', 'Roslyn', 'bincore', 'csc.dll'); REF = newest('.dotnet', 'packs', 'Microsoft.NETCore.App.Ref', '*', 'ref', 'net*')
CG = [DOTNET, newest('artifacts', 'bin', 'coreclr', '*', 'crossgen2', 'crossgen2.dll')]; CORERUN = J(ROOT, 'corerun' + EXE)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(('DOTNET_', 'COMPLUS_'))}
def tool(cmd, **k):
    r = subprocess.run(cmd, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors='replace', env=clean, **k)
    if r.returncode: print(r.stdout[-3000:]); sys.exit('failed: ' + ' '.join(cmd)[:300])
def csc(out, *src): tool([DOTNET, CSC, '-noconfig', '-nologo', '-nostdlib', '-unsafe', '-optimize+', '-langversion:preview', '-nowarn:CS0436,CS1701,CS8632', '-out:' + out, *(f'-r:{x}' for x in glob.glob(J(REF, '*.dll'))), *src])
def precompile(il, out): tool([*CG, il, '-o', out, '-r', J(ROOT, '*.dll'), '--targetos', 'windows' if WIN else 'linux', '--targetarch', 'x64', '-O'])
def make(name, lib, main):
    d = J(W, name); os.makedirs(J(d, 'il')); csc(J(d, 'il', 'lib.dll'), '-t:library', lib); csc(J(d, 'main.dll'), '-t:exe', '-r:' + J(d, 'il', 'lib.dll'), main); precompile(J(d, 'il', 'lib.dll'), J(d, 'lib.dll')); shutil.rmtree(J(d, 'il'))
def signatures(seed):
    s = J(W, 'src-' + seed); os.makedirs(s); tool([sys.executable, J(H, 'gen.py'), seed], cwd=s); make('sig-' + seed, J(s, 'lib.cs'), J(s, 'main.cs'))
shutil.rmtree(W, True); shutil.rmtree(O, True); os.makedirs(W); os.makedirs(O); t0 = time.time()
for x in (CORERUN, *(J(TESTS, n, n + '.dll') for n in ('InterpreterDirectCalls', 'InterpreterCallSites', 'UntrackedStructFields'))):
    if not os.path.exists(x): sys.exit('not found: ' + x)
seeds = [x for x in a.seeds.split(',') if x]
with ThreadPoolExecutor(2) as e: list(e.map(signatures, seeds))
make('speed', J(H, 'speedlib.cs'), J(H, 'speed.cs')); print(f'compiled in {time.time() - t0:.0f} s', flush=True)
T = []; D = dict(Interpreter='InterpreterDirectCalls:*', InterpTieredCompilation='2', InterpTieringThreshold='200')
def t(name, folder, dll, **env): T.append((name, folder, dll, env))
dc = J(TESTS, 'InterpreterDirectCalls')
for x in ('1', '40', '60', '200', 'E0'): t('calls-' + x, dc, 'InterpreterDirectCalls.dll', **{**D, 'InterpTieringThreshold': x})
t('calls-lookahead', dc, 'InterpreterDirectCalls.dll', **D, InterpLookahead='2'); t('calls-background', dc, 'InterpreterDirectCalls.dll', **{**D, 'InterpTieredCompilation': '1'})
t('sites', J(TESTS, 'InterpreterCallSites'), 'InterpreterCallSites.dll', InterpMode='1', InterpTieredCompilation='2', InterpTieringThreshold='80')
t('fields', J(TESTS, 'UntrackedStructFields'), 'UntrackedStructFields.dll', Interpreter='UntrackedStructFields*:*', InterpTieredCompilation='2', InterpTieringThreshold='1', JitMaxLocalsToTrack='15')
for s in seeds:
    for i, (m, th) in enumerate((('0', None), ('1', None), ('1', '40'), ('1', '1'), ('2', '20'))):
        t(f'sig-{s}-{i + 1}', J(W, 'sig-' + s), 'main.dll', InterpMode='1', InterpTieredCompilation=m, **({'InterpTieringThreshold': th} if th else {}))
def run(x):
    name, folder, dll, env = x; out = J(O, name + '.txt'); e = {**clean, 'CORE_ROOT': ROOT, 'DOTNET_DbgEnableMiniDump': '0', **{'DOTNET_' + k: v for k, v in env.items()}, **{'DOTNET_' + k: v for k, v in (s.split('=', 1) for s in a.set)}}; s = time.time()
    with open(out, 'wb') as f:
        try: c = subprocess.run([CORERUN, dll], cwd=folder, env=e, stdin=subprocess.DEVNULL, stdout=f, stderr=subprocess.STDOUT, timeout=600).returncode
        except subprocess.TimeoutExpired: c = 'timeout'
    text = open(out, errors='replace').read(); ok = c == 100
    print(f'ok   {name} {time.time() - s:.0f} s' if ok else f'BAD  {name} exit {c if isinstance(c, str) else hex(c & 0xffffffff)}: ' + ' | '.join(l for l in text.split('\n') if l.strip() and not l.startswith('ok'))[-600:], flush=True); return ok
with ThreadPoolExecutor(a.jobs) as e: r = list(e.map(run, T))
print('\nTime per call. A method with 9 double has no direct call, one with 8 has: with InterpTieredCompilation=1 the last line must say DIRECT.')
for m in ('0', '1'):
    print(f'InterpTieredCompilation={m}'); subprocess.run([CORERUN, 'main.dll'], cwd=J(W, 'speed'), env={**clean, 'DOTNET_InterpMode': '1', 'DOTNET_InterpTieredCompilation': m}, timeout=600)
    sys.stdout.flush()
print(f'\nRESULT: {sum(r)} ok, {len(r) - sum(r)} bad'); sys.exit(0 if all(r) else 1)
