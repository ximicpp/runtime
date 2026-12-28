#!/usr/bin/env python3
"""bricks.py check  ROOT [--seconds N]        : GcCheck, HeldByRef and GcPause under many GC settings with HeapVerify (Checked build)
bricks.py time   BASE NEW [--rounds N]       : pauses, BASE against itself and NEW, processes in turn (Release builds)
bricks.py byref  BASE NEW                    : objects that only a byref keeps alive, 18 runs of each build
bricks.py memory BASE NEW                    : committed bytes of a small program, regions and segments (Release builds)
ROOT, BASE, NEW are Core_Root folders. --dotnet DIR = the .dotnet folder of the repository (compiles the programs)."""
import argparse, glob, os, platform, re, statistics, subprocess, sys, time
p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter); p.add_argument('what', choices=['check', 'time', 'byref', 'memory']); p.add_argument('roots', nargs='+')
p.add_argument('--dotnet', required=True); p.add_argument('--seconds', type=float, default=20); p.add_argument('--rounds', type=int, default=9); p.add_argument('--work', default='bricks-out'); a = p.parse_args()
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

quiet = {'DOTNET_TieredCompilation': '0', 'DOTNET_GCgen0size': '0x800000', 'DOTNET_GCGen0MaxBudget': '0x1000000'}
check, pause, budgets, held, dense = compile('GcCheck'), compile('GcPause'), compile('Budgets'), compile('HeldByRef'), compile('Dense')
if a.what == 'time': pins, spans = compile('Pins'), compile('Spans')
pauses = [('300 stores into 400,000 old objects', ['cards', 300, 400000], {}), ('the same, server GC', ['cards', 300, 400000], {'DOTNET_gcServer': '1', 'DOTNET_GCHeapCount': '2'}), ('300 stores into arrays of 60 to 260', ['bigold', 200, 60000], {}),
          ('300 stores into 2,000 arrays of 8,000', ['refarr', 200, 2000], {}), ('objects of 0.9 to 2.1 KB survive', ['surv1k', 600, 20000], {}), ('no stores', ['alloc', 300, 0], {}), ('full compacting GC', ['reloc', 5, 1000000], {})]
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
    for name, args, env in pauses:
        args = [args[0], max(3, args[1] // 20), args[2] // 10]; rc, out = run(roots[0], pause, args, {**small, **env}); good = rc == 100; bad += not good; print('ok  ' if good else 'FAIL', name, '|', out.strip() if good else (rc, out[-3000:]), flush=True)
    print('RESULT: all right' if not bad else f'RESULT: {bad} FAILURES'); sys.exit(bad != 0)

if a.what == 'time':
    base, new = roots; print('pause per GC: ms of BASE | BASE again | NEW, median of the ratios (lowest to highest quarter)')
    for name, args, env in pauses:
        x = {'base': [], 'again': [], 'new': []}; who = [('base', base), ('again', base), ('new', new)]
        for i in range(a.rounds):
            for k in range(3):
                n, r = who[(i + k) % 3]; rc, out = run(r, pause, args, {**quiet, **env})
                if rc != 100: sys.exit(f'{name}: {rc} {out[-2000:]}')
                x[n].append(float(out.split()[1]) / 1000)
        f = lambda n: (lambda q: f'{q[1]:.3f} ({q[0]:.3f} to {q[2]:.3f})')(statistics.quantiles([u / v for u, v in zip(x[n], x['base'])], n=4)); print(f"{name:40s} {statistics.median(x['base']):8.2f} | {f('again')} | {f('new')}", flush=True)

if a.what == 'time':  # gen0 pause with budgets of several sizes, us
    for name, mode, steps, size, mb in [('nothing survives, 8 MB', 'empty', 60, 100, 8), ('nothing survives, 128 MB', 'empty', 24, 100, 128), ('a few survive, 32 MB', 'few', 60, 200, 32), ('a few survive, 128 MB', 'few', 40, 200, 128),
                                        ('256 pinned objects, 32 MB', 'pinned', 60, 200, 32), ('256 pinned objects, 128 MB', 'pinned', 40, 200, 128), ('300 stores, 2,000 arrays of 10,600', 'arrs', 60, 10600, 32)]:
        x = {'base': [], 'again': [], 'new': []}; who = [('base', base), ('again', base), ('new', new)]; b = hex(mb * 2 << 20)
        for i in range(a.rounds):
            for k in range(3):
                n, r = who[(i + k) % 3]; rc, out = run(r, budgets, [mode, steps, size], {**quiet, 'DOTNET_gcConcurrent': '0', 'MB': str(mb), 'DOTNET_GCgen0size': b, 'DOTNET_GCGen0MaxBudget': b})
                if rc != 100: sys.exit(f'{name}: {rc} {out[-2000:]}')
                x[n].append(float(out.split()[0]) / 1000)
        print(f"{name:40s} {statistics.median(x['base']):8.3f} | {f('again')} | {f('new')}", flush=True)

if a.what == 'time':  # one store per collection into 200 MB of objects without gaps
    x = {'base': [], 'again': [], 'new': []}; who = [('base', base), ('again', base), ('new', new)]
    for i in range(min(a.rounds, 5)):
        for k in range(3):
            n, r = who[(i + k) % 3]; rc, out = run(r, dense, [200, 3000, 1000], {'DOTNET_TieredCompilation': '0', 'DOTNET_gcConcurrent': '0'})
            if rc != 100: sys.exit(f'dense: {rc} {out[-2000:]}')
            x[n].append(float(out.split()[0]) / 1000)
    print(f"{'1 store into 200 MB without gaps':40s} {statistics.median(x['base']):8.3f} | {f('again')} | {f('new')}", flush=True)

if a.what == 'time':  # objects held or pinned by references into them, us
    for name, dll, args, env in [('250 objects pinned by `fixed`', pins, [300, 250, 100, 400000, 2], {}), ('25 objects pinned by `fixed`', pins, [300, 25, 100, 400000, 2], {}), ('the same, server GC', pins, [200, 25, 100, 400000, 2], {'DOTNET_gcServer': '1', 'DOTNET_GCHeapCount': '2', 'DOTNET_GCNoAffinitize': '1'}),
                                 ('100 spans into arrays of 1 KB', spans, [300, 100, 1000, 40000], {}), ('100 spans into arrays of 80 KB', spans, [300, 100, 80000, 40000], {})]:
        x = {'base': [], 'again': [], 'new': []}; who = [('base', base), ('again', base), ('new', new)]
        for i in range(a.rounds):
            for k in range(3):
                n, r = who[(i + k) % 3]; rc, out = run(r, dll, args, {'DOTNET_TieredCompilation': '0', 'DOTNET_gcConcurrent': '0', 'DOTNET_GCgen0size': '0x4000000', **env})
                if rc != 100: sys.exit(f'{name}: {rc} {out[-2000:]}')
                x[n].append(float(out.split()[0]) / 1000)
        print(f"{name:40s} {statistics.median(x['base']):8.3f} | {f('again')} | {f('new')}", flush=True)

if a.what == 'byref':
    bad = 0
    for who, root in zip(('BASE', 'NEW'), roots):
        for name, env in [('workstation', {}), ('no background GC', {'DOTNET_gcConcurrent': '0'}), ('server', {'DOTNET_gcServer': '1'}), ('budget 256 MB', {'DOTNET_GCgen0size': '0x10000000'}), ('regions of 1 MB', {'DOTNET_GCRegionSize': '0x100000'}), ('standalone, segments', {'DOTNET_GCName': lib % 'clrgc'})]:
            c = [run(root, held, [60, 300], {'DOTNET_TieredCompilation': '0', **env}) for _ in range(3)]; good = all(rc == 100 and 'HeldByRef OK' in o for rc, o in c); bad += not good; print('ok  ' if good else 'FAIL', who, name, '|', c[0][1].strip() if good else c, flush=True)
    print('RESULT: all right' if not bad else f'RESULT: {bad} FAILURES'); sys.exit(bad != 0)

if a.what == 'memory':
    base, new = roots
    def committed(root, env):  # largest value while the program waits
        q = subprocess.Popen([os.path.join(root, 'corerun' + ext), check, '4', '1', '1'], env={**clean, **quiet, **env}, stdout=subprocess.DEVNULL); time.sleep(3); v = None
        if windows: v = subprocess.run(['powershell', '-NoProfile', '-Command', f'(Get-Process -Id {q.pid}).PrivateMemorySize64'], capture_output=True, text=True).stdout.strip(); v = int(v) / 1048576
        elif platform.system() == 'Linux': v = int(re.search(r'VmData:\s+(\d+)', open(f'/proc/{q.pid}/status').read())[1]) / 1024
        else: v = int(subprocess.run(['ps', '-o', 'rss=', '-p', str(q.pid)], capture_output=True, text=True).stdout) / 1024
        q.wait(); return v
    for name, env in [('regions', {}), ('regions, server', {'DOTNET_gcServer': '1', 'DOTNET_GCHeapCount': '2'}), ('segments', {'DOTNET_GCName': lib % 'clrgc'}), ('segments, server', {'DOTNET_GCName': lib % 'clrgc', 'DOTNET_gcServer': '1', 'DOTNET_GCHeapCount': '2'})]:
        b = statistics.median(committed(base, env) for _ in range(3)); n = statistics.median(committed(new, env) for _ in range(3)); print(f'{name:20s} BASE {b:8.1f} MB, NEW {n:8.1f} MB, difference {n - b:+.1f} MB', flush=True)
