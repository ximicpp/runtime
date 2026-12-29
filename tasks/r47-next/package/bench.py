#!/usr/bin/env python3
"""bench.py TREE OLD_ROOT NEW_ROOT [--perf DIR] [--rounds 6] [--parse-only]
15 benchmarks of dotnet/performance on two builds, in the order old new new old old new, about 3 minutes a round. 11 spend much of their time in
calls that go through the call stub on Windows today, 4 don't (they must stay the same). Results are in the folder bench-out.
TREE: a built tree of dotnet/runtime, only its SDK is used. OLD_ROOT, NEW_ROOT: folders like Core_Root."""
import argparse, glob, json, os, shutil, statistics, subprocess, sys, time
COMMIT = '6ce4a2baff3'  # of dotnet/performance, 2026-12-20, the one of all our measurements
CALLS = ['*Perf_Quaternion.DivideBenchmark', '*Perf_Matrix4x4.AddOperatorBenchmark', '*Perf_Matrix3x2.MultiplyByMatrixOperatorBenchmark', '*Perf_Matrix3x2.EqualsBenchmark', '*Perf_Guid.EqualsNotSame',
         '*Perf_Random.Next_long_unseeded', '*Perf_Version.TryFormat3', '*EqualityComparer.ValueTupleCompareNoOpt', '*Perf_Vector128Int.AddBenchmark', '*Perf_Vector128Int.SumBenchmark', '*Perf_Vector128Of<Int32>.EqualsBenchmark']
SAME = ['*SearchLoops.LoopReturn', '*Perf_String.IndexerCheckBoundCheckHoist', '*IndexerSetReverse<Int32>.Array*', '*LoggingOverhead.NoArguments']
p = argparse.ArgumentParser(); p.add_argument('tree'); p.add_argument('old'); p.add_argument('new'); p.add_argument('--perf'); p.add_argument('--rounds', type=int, default=6); p.add_argument('--parse-only', action='store_true')
a = p.parse_args(); EXE = '.exe' if os.name == 'nt' else ''; H = os.path.dirname(os.path.abspath(__file__)); J = os.path.join; O = J(H, 'bench-out'); P = os.path.abspath(a.perf or J(H, 'performance'))
SDK = J(os.path.abspath(a.tree), '.dotnet'); env = {k: v for k, v in os.environ.items() if not k.upper().startswith(('DOTNET_', 'COMPLUS_'))}
env.update(DOTNET_ROOT=SDK, DOTNET_MULTILEVEL_LOOKUP='0', DOTNET_CLI_TELEMETRY_OPTOUT='1', DOTNET_NOLOGO='1', PERFLAB_TARGET_FRAMEWORKS='net12.0', PATH=SDK + os.pathsep + os.environ['PATH'])
def run(*cmd, cwd=None):
    print('>', *cmd, flush=True); r = subprocess.run(cmd, cwd=cwd, env=env).returncode
    if r: print('exit', r, flush=True)
    return r
order = [('old', 'new', 'new', 'old', 'old', 'new')[i % 6] for i in range(a.rounds)]
if not a.parse_only:
    shutil.rmtree(O, True); os.makedirs(O)
    if not os.path.exists(P):
        if run('git', 'clone', '-q', '--filter=blob:none', '--no-checkout', 'https://github.com/dotnet/performance', P) or run('git', 'checkout', '-q', COMMIT, cwd=P): sys.exit(1)
    M = J(P, 'src', 'benchmarks', 'micro')
    if run(J(SDK, 'dotnet' + EXE), 'build', '-c', 'Release', '-f', 'net12.0', '-v', 'q', cwd=M): sys.exit('dotnet/performance does not build')
    for i, x in enumerate(order):
        t = time.time()
        run(J(SDK, 'dotnet' + EXE), 'run', '-c', 'Release', '-f', 'net12.0', '--no-build', '--', '--filter', *CALLS, *SAME, '--corerun', J(os.path.abspath(a.old if x == 'old' else a.new), 'corerun' + EXE),
            '--envVars', 'DOTNET_InterpMode:1', 'DOTNET_InterpTieredCompilation:1', '--artifacts', J(O, f'{i + 1}-{x}'), cwd=M)
        print(f'round {i + 1} ({x}): {time.time() - t:.0f} s', flush=True)
T = {}
for f in glob.glob(J(O, '*', 'results', '*-report-full*.json')):
    x = 'old' if os.path.relpath(f, O).split(os.sep)[0].endswith('-old') else 'new'
    for b in json.load(open(f, encoding='utf-8-sig'))['Benchmarks']:
        if b.get('Statistics'): T.setdefault(b['FullName'], {}).setdefault(x, []).append(b['Statistics']['Median'])
def ends(name): return any(name.split('(')[0].endswith(c.strip('*').lstrip('.')) for c in SAME)
L = {True: [], False: []}
print(f'\n{"new / old":>9}  {"old ns":>9}  {"new ns":>9}   rounds overlap?   benchmark')
for n in sorted(T, key=lambda n: (ends(n), n)):
    o, w = T[n].get('old', []), T[n].get('new', [])
    if not o or not w: print('NO RESULT', n, len(o), len(w)); continue
    r = min(w) / min(o); L[ends(n)].append(r); print(f'{r:9.2f}  {min(o):9.2f}  {min(w):9.2f}   {"yes" if max(w) >= min(o) and max(o) >= min(w) else "no":15}   {n}' + ('   (no such calls)' if ends(n) else ''))
for k, t in ((False, 'with calls'), (True, 'without such calls')):
    if L[k]: print(f'median {statistics.median(L[k]):.2f} of {len(L[k])} benchmarks {t}')
print(f'RESULT: {len(L[False])} of {len(CALLS)} and {len(L[True])} of {len(SAME)} benchmarks have results'); sys.exit(0 if len(L[False]) >= len(CALLS) and len(L[True]) >= len(SAME) else 1)
