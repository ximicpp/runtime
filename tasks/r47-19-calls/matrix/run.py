#!/usr/bin/env python3
# run.py CORERUN MATRIX-OPERATIONS.DLL: the same 585 operations with the JIT, in the first version of a method and optimized.
# Passes (exit code 0) if all results are the same bit for bit, or only the bits of a NaN differ (NaN op NaN may return either operand).
import os, struct, subprocess, sys
from concurrent.futures import ThreadPoolExecutor
corerun, dll = map(os.path.abspath, sys.argv[1:3])
JIT = {'DOTNET_TieredCompilation': '0'}
INTERP = {'DOTNET_InterpMode': '1', 'DOTNET_InterpTieredCompilation': '2'}
MODES = {'jit': JIT,
         'first': {**INTERP, 'DOTNET_InterpTieringThreshold': '40000000', 'DOTNET_InterpOSR': '0'},
         'optimized': {**INTERP, 'DOTNET_InterpTieringThreshold': '60'}}
HARDWARE = {'': {}, ' without AVX2': {'DOTNET_EnableAVX2': '0'}, ' without FMA': {'DOTNET_EnableFMA': '0'}}
if '--arm64' in sys.argv: HARDWARE = {'': {}}
def run(settings, *args):
    env = {k: v for k, v in os.environ.items() if not k.upper().startswith('DOTNET_')}
    env.update(settings, CORE_ROOT=os.path.dirname(corerun), DOTNET_DbgEnableMiniDump='0')
    p = subprocess.run([corerun, dll, '40', *args], env=env, capture_output=True, text=True, timeout=600)
    return p.returncode, p.stdout.split('\n'), p.stderr
def floats(line): return [line[i:i + 8] for i in range(0, len(line) // 8 * 8, 8)]
def isnan(h): x = struct.unpack('<f', bytes.fromhex(h))[0]; return x != x
def compare(a, b): # detailed output of one operation: (elements that differ, of them not NaN in both)
    a, b = [[''.join(l.split()) for l in x if l.startswith('  ')] for x in (a, b)]
    if len(a) != len(b): return 1, ['another number of lines']
    n, bad = 0, []
    for i, (x, y) in enumerate(zip(a, b)):
        if x == y: continue
        if len(x) != len(y) or len(x) % 8: n += 1; bad.append(f'line {i}: {x} {y}'); continue
        for j, (u, v) in enumerate(zip(floats(x), floats(y))):
            if u != v:
                n += 1
                if not (isnan(u) and isnan(v)): bad.append(f'line {i} element {j}: {u} {v}')
    return n, bad
names = {l.split(' ', 1)[0]: l.strip() for l in open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'operations.txt'), encoding='utf-8')}
failed = 0
with ThreadPoolExecutor(3) as pool:
    for hardware, extra in HARDWARE.items():
        out = dict(zip(MODES, pool.map(lambda m: run({**m, **extra}), MODES.values())))
        for mode, (code, lines, err) in out.items():
            count = sum(l[:1].isdigit() for l in lines)
            print(f'{mode}{hardware}: exit code {code}, {count} operations')
            if code != 100 or count != 585: failed += 1; print('  FAILED', err[-500:])
        reference = [l for l in out['jit'][1] if l[:1].isdigit()]
        for mode in ('first', 'optimized'):
            ids = [l.split()[0] for l, r in zip([l for l in out[mode][1] if l[:1].isdigit()], reference) if l != r]
            ids = [i for i in ids if 'CreateScalarUnsafe' not in names[i]] # the upper elements are undefined
            bad = 0
            for op, (a, b) in zip(ids, pool.map(lambda i: (run({**JIT, **extra}, i)[1], run({**MODES[mode], **extra}, i)[1]), ids)):
                n, wrong = compare(a, b)
                if wrong or n == 0: bad += 1; print(f'  WRONG {names.get(op, op)}: {n} elements differ, {len(wrong)} not NaN; {"; ".join(wrong[:3])}')
            failed += bad
            print(f'{mode}{hardware} against the JIT: {len(ids)} operations differ, {bad} of them not only in the bits of a NaN')
print('FAILED' if failed else 'PASSED')
sys.exit(1 if failed else 0)
