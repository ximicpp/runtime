#!/usr/bin/env python3
"""cards.py check ROOT [--seconds N]     : random programs under many GC settings with HeapVerify (Checked build), 27 lines
cards.py time  BASE NEW [--rounds N]    : pauses, BASE against itself and NEW, processes in turn (Release builds)
ROOT, BASE, NEW are Core_Root folders. --dotnet DIR = the .dotnet folder of the repository (compiles the programs)."""
import argparse, glob, os, platform, re, statistics, subprocess, sys, time
p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter); p.add_argument('what', choices=['check', 'time']); p.add_argument('roots', nargs='+')
p.add_argument('--dotnet', required=True); p.add_argument('--seconds', type=float, default=20); p.add_argument('--rounds', type=int, default=7); p.add_argument('--work', default='cards-out'); a = p.parse_args()
here = os.path.dirname(os.path.abspath(__file__)); work = os.path.abspath(a.work); os.makedirs(work, exist_ok=True); windows = os.name == 'nt'; ext = '.exe' if windows else ''
roots = [os.path.abspath(r) for r in a.roots]; lib = {'Windows': '%s.dll', 'Darwin': 'lib%s.dylib'}.get(platform.system(), 'lib%s.so')
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(('DOTNET_', 'COMPLUS_'))}

def compile(name):
    out = os.path.join(work, name + '.dll'); sdk = sorted(glob.glob(os.path.join(a.dotnet, 'sdk', '*', 'Roslyn', 'bincore', 'csc.dll')))[-1]
    refs = [f for f in glob.glob(os.path.join(roots[0], '*.dll')) if re.match(r'(System\.|netstandard|mscorlib)', os.path.basename(f)) and 'Native' not in f and 'Private.CoreLib' not in f] + [os.path.join(roots[0], 'System.Private.CoreLib.dll')]
    rsp = os.path.join(work, 'refs.rsp'); open(rsp, 'w').write('\n'.join('-r:"%s"' % r for r in refs))
    subprocess.run([os.path.join(a.dotnet, 'dotnet' + ext), sdk, '-noconfig', '-nologo', '-nostdlib', '-unsafe', '-optimize+', '-langversion:preview', '-nowarn:CS0649,CS1701,CS8632', '-out:' + out, '@' + rsp, os.path.join(here, name + '.cs')], check=True, env=clean)
    return out

def run(root, dll, args, env, limit=600):
    try: r = subprocess.run([os.path.join(root, 'corerun' + ext), dll] + [str(x) for x in args], env={**clean, **env}, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors='replace', timeout=limit)
    except subprocess.TimeoutExpired as e: return 'timeout', str(e.stdout)
    return r.returncode, r.stdout

check, held = (compile('GcCheck'), compile('HeldByRef')) if a.what == 'check' else (None, None)
print(platform.platform(), platform.machine(), 'cores', os.cpu_count(), flush=True)

if a.what == 'check':
    small = {'DOTNET_HeapVerify': '1', 'DOTNET_GCgen0size': '0x200000', 'DOTNET_GCGen0MaxBudget': '0x400000'}; bad = 0
    settings = [('workstation', {}), ('workstation, no background GC', {'DOTNET_gcConcurrent': '0'}), ('server, 4 heaps', {'DOTNET_gcServer': '1', 'DOTNET_GCHeapCount': '4', 'DOTNET_GCHeapAffinitizeMask': 'F', 'DOTNET_GCNoAffinitize': '1'}), ('conserve memory', {'DOTNET_GCConserveMemory': '9'}), ('hard limit of 600 MB', {'DOTNET_GCHeapHardLimit': '0x25800000'}),
                ('standalone, regions', {'DOTNET_GCName': lib % 'clrgcexp'}), ('standalone, segments', {'DOTNET_GCName': lib % 'clrgc'}), ('standalone, segments, server', {'DOTNET_GCName': lib % 'clrgc', 'DOTNET_gcServer': '1', 'DOTNET_GCHeapCount': '2'}), ('defaults with verification', None)]
    for name, env in settings:
        env = {'DOTNET_HeapVerify': '1'} if env is None else {**small, **env}
        for seed in (1, 2):
            rc, out = run(roots[0], check, [a.seconds, seed, 3], env); good = rc == 100 and 'GcCheck OK' in out; bad += not good; print('ok  ' if good else 'FAIL', name, '|', out.strip() if good else (rc, out[-3000:]), flush=True)
    for name, env in settings:
        env = {'DOTNET_HeapVerify': '1'} if env is None else {**small, **env}; rc, out = run(roots[0], held, [6, 300], env); good = rc == 100 and 'HeldByRef OK' in out; bad += not good; print('ok  ' if good else 'FAIL', name, '|', out.strip() if good else (rc, out[-3000:]), flush=True)
    print('RESULT: all right' if not bad else f'RESULT: {bad} FAILURES'); sys.exit(bad != 0)

pause, budgets, shapes = compile('GcPause'), compile('Budgets'), compile('Shapes'); base, new = roots
B = {'DOTNET_TieredCompilation': '0', 'DOTNET_gcConcurrent': '0'}; P = {**B, 'DOTNET_GCgen0size': '0x800000', 'DOTNET_GCGen0MaxBudget': '0x1000000'}; S = {'DOTNET_gcServer': '1', 'DOTNET_GCHeapCount': '2'}
def budget(mb): return {**B, 'MB': str(mb), 'DOTNET_GCgen0size': hex(mb * 2 << 20), 'DOTNET_GCGen0MaxBudget': hex(mb * 2 << 20)}
rows = [('300 stores into 400,000 old objects', pause, ['cards', 300, 400000], P), ('the same, server GC', pause, ['cards', 300, 400000], {**P, **S}), ('the same after a sweeping GC', shapes, ['cardsswept', 400000], B), ('200,000 entries of a dictionary', budgets, ['dict', 60, 200000], budget(32)),
        ('small objects and arrays of 4 KB', shapes, ['mix', 400000, 20, 100], B), ('the same, a tenth of the heap', shapes, ['mix', 40000, 20, 100], B), ('arrays of 60 to 260 references', pause, ['bigold', 200, 60000], P)]
rows += [(f'2,000 arrays of {n:,} references', budgets, ['arrs', 60, n], budget(32)) for n in (60, 250, 500, 1000, 2000, 10600)]
rows += [('20,000 old objects', shapes, ['cardscompacted', 20000, 0, 60], B), ('2,000 old objects', shapes, ['cardscompacted', 2000, 0, 60], B), ('one store per GC', pause, ['sparse', 300, 400000], P), ('no stores', pause, ['alloc', 300, 0], P), ('objects of 0.9 to 2.1 KB survive', pause, ['surv1k', 600, 20000], P),
         ('nothing survives, 128 MB', budgets, ['empty', 24, 100], budget(128)), ('a few survive, 32 MB', budgets, ['few', 60, 200], budget(32)), ('full GC that sweeps, 20,000 arrays', shapes, ['full', 20000, 40000], B), ('full GC that compacts', pause, ['reloc', 5, 1000000], P), ('background GC, both pauses', shapes, ['bgc', 5000, 40000], {'DOTNET_TieredCompilation': '0'})]
print('pause per GC: us of BASE | BASE again | NEW, median of the ratios (lowest to highest quarter)')
for name, dll, args, env in rows:
    x = {'base': [], 'again': [], 'new': []}; who = [('base', base), ('again', base), ('new', new)]
    for i in range(a.rounds):
        for k in range(3):
            n, r = who[(i + k) % 3]; rc, out = run(r, dll, args, env)
            if rc not in (0, 100): sys.exit(f'{name}: {rc} {out[-2000:]}')
            x[n].append(float(out.split()[1 if dll == pause else 0]))
    f = lambda n: (lambda q: f'{q[1]:.3f} ({q[0]:.3f} to {q[2]:.3f})')(statistics.quantiles([u / v for u, v in zip(x[n], x['base'])], n=4)); print(f"{name:40s} {statistics.median(x['base']):9.1f} | {f('again')} | {f('new')}", flush=True)
