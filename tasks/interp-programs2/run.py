#!/usr/bin/env python3
"""run.py CORE_ROOT [K=V ...]: 24 random programs with exceptions and Grow.dll (the interpreter's stack grows in
filters, catch and finally blocks), without the optimizer, optimized at the first call and at the third call.
The output has to equal the .txt file (compiled code)."""
import os, subprocess, sys
from concurrent.futures import ThreadPoolExecutor
here = os.path.dirname(os.path.abspath(__file__)); root = os.path.abspath(sys.argv[1])
corerun = os.path.join(root, 'corerun.exe' if os.name == 'nt' else 'corerun')
modes = {'no optimizer': {'InterpTieredCompilation': '0'},
         'first call': {'InterpTieredCompilation': '2', 'InterpTieringThreshold': '1'},
         'third call': {'InterpTieredCompilation': '2', 'InterpTieringThreshold': '60'}}

def run(job):
    name, mode = job
    env = dict(os.environ, DOTNET_InterpMode='1', DOTNET_DbgEnableMiniDump='0')
    env.update({'DOTNET_' + k: v for k, v in modes[mode].items()}); env.update(a.split('=', 1) for a in sys.argv[2:])
    try:
        r = subprocess.run([corerun, os.path.join(here, name + '.dll')], env=env, capture_output=True, timeout=600)
        out, code, err = r.stdout, r.returncode, r.stderr
    except subprocess.TimeoutExpired:
        return f'TIMEOUT {name} {mode}'
    same = out.replace(b'\r\n', b'\n').strip() == open(os.path.join(here, name + '.txt'), 'rb').read().replace(b'\r\n', b'\n').strip()
    return f'ok {name} {mode}' if same else f'BAD {name} {mode} exit {code} {err[-300:]!r}'

names = sorted(f[:-4] for f in os.listdir(here) if f.endswith('.dll'))
with ThreadPoolExecutor(int(os.environ.get('JOBS', '4'))) as pool:
    results = list(pool.map(run, [(n, m) for n in names for m in modes]))
print('\n'.join(r for r in results if not r.startswith('ok')))
print(f'{sum(r.startswith("ok") for r in results)} of {len(results)} ok')
sys.exit(any(not r.startswith('ok') for r in results))
