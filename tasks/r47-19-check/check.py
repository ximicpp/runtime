#!/usr/bin/env python3
"""check.py CORE_ROOT DOTNET [PROGRAM...]: compiles programs/*/ and compares the interpreter with the JIT of the same machine.
CORE_ROOT = test folder with corerun and all framework files, DOTNET = a dotnet command with an SDK (its csc.dll is used). Works on Windows, macOS, Linux."""
import os, sys, glob, subprocess, tempfile, concurrent.futures as cf
here = os.path.dirname(os.path.abspath(__file__)); root, dotnet, only = os.path.abspath(sys.argv[1]), sys.argv[2], sys.argv[3:]
corerun = os.path.join(root, 'corerun.exe' if os.name == 'nt' else 'corerun')
csc = sorted(l.split(' [')[1].rstrip(']') + '/' + l.split(' [')[0] for l in subprocess.run([dotnet, '--list-sdks'], capture_output=True, text=True, check=True).stdout.splitlines() if l.strip())[-1] + '/Roslyn/bincore/csc.dll'
refs = ['-r:' + f for f in glob.glob(root + '/System*.dll') + glob.glob(root + '/Microsoft*.dll') + glob.glob(root + '/netstandard.dll') if '.Native.' not in os.path.basename(f)]
if len(refs) < 100: sys.exit(f'NOTHING TESTED: only {len(refs)} framework files in {root}')
MAIN = 'Prog:* P:* Torn:*'; T = 'InterpTieredCompilation'; H = 'InterpTieringThreshold'
modes = {'main optimized at the first call': {'Interpreter': MAIN, T: '2', H: '1'},
         'main optimized at the third call': {'Interpreter': MAIN, T: '2', H: '3'},
         'main optimized in the background': {'Interpreter': MAIN, T: '1', H: '1'},
         'main optimized inside loops': {'Interpreter': MAIN, T: '2', H: '60', 'InterpOSRStress': '2'},
         'all optimized at the first call': {'Interpreter': '*', T: '2', H: '1'},
         'all, first version only': {'Interpreter': '*', T: '0'}}
args = {'const': ['2'], 'torn': ['40000']}
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(('DOTNET_', 'COMPLUS_'))}; base.update(DOTNET_DbgEnableMiniDump='0', DOTNET_TieredCompilation='0', CORE_ROOT=root)
def compile(d, name, extra):
    out = f'{d}/{name}.dll'
    p = subprocess.run([dotnet, csc, '-nologo', '-o+', '-unsafe', '-langversion:preview', '-nowarn:CS8632,CS1701,CS1702,CS8981', '-out:' + out] + extra + refs + [f'{d}/{name}.cs'], capture_output=True, text=True)
    if p.returncode: print('NOT COMPILED', out, p.stdout[:600]); return False
    return True
def run(d, env):
    n = os.path.basename(d).split('-')[0]
    try: p = subprocess.run([corerun, d + '/main.dll'] + args.get(n, []), env={**base, **{'DOTNET_' + k: v for k, v in env.items()}}, capture_output=True, timeout=600)
    except subprocess.TimeoutExpired: return 'time limit', b''
    return p.returncode, b'\n'.join(l for l in p.stdout.splitlines() if not l.startswith(b'GCs'))
def optimized(d): # how many methods of the program the optimizer compiled ("Tier1", the JIT says "FullOpts" here): 0 = the program proves nothing
    f = os.path.join(tempfile.mkdtemp(), 'jit.txt'); run(d, {**modes['main optimized at the first call'], 'JitStdOutFile': f, 'JitDisasmSummary': '1'})
    try: return sum('[Tier1' in l for l in open(f, errors='replace'))
    except OSError: return 0
def one(d):
    n = os.path.basename(d); lib = os.path.exists(d + '/lib.cs')
    if lib and not compile(d, 'lib', ['-target:library']) or not compile(d, 'main', ['-r:' + d + '/lib.dll'] if lib else []): return [(n, 'compile', False, '')]
    k = optimized(d); r = [(n, 'methods optimized', k > 0, str(k))]
    if n == 'torn': return r + [(n, m, (x := run(d, modes[m]))[0] == 100, x[1].decode(errors='replace')) for m in modes]
    want = run(d, {'InterpMode': '0'}); r.append((n, 'reference (JIT)', want[0] in (0, 100) and len(want[1]) > 500, f'exit {want[0]}, {len(want[1])} bytes'))
    for m, e in modes.items():
        got = run(d, e); ok = got == want; w, g = want[1].splitlines(), got[1].splitlines(); diff = [(a, b) for a, b in zip(w, g) if a != b]
        r.append((n, m, ok, '' if ok else f'exit {got[0]} instead of {want[0]}, {len(diff)} lines differ, {len(w)} and {len(g)} lines: {diff[:2]}'))
    return r
compiled_not = []
ds = [d for d in sorted(glob.glob(here + '/programs/*')) if not only or os.path.basename(d) in only]; bad = total = 0
with cf.ThreadPoolExecutor(max(1, (os.cpu_count() or 2) - 1)) as ex:
    for r in ex.map(one, ds):
        for n, m, ok, text in r: total += 1; bad += not ok; m == 'compile' and compiled_not.append(n); print('right' if ok else 'WRONG', n, '|', m, '' if ok and m not in ('reference (JIT)', 'methods optimized') else '| ' + text, flush=True)
ran = total - len(compiled_not)
if not ran: print('NOTHING TESTED: no program was compiled')
print(f'RESULT {len(ds) - len(compiled_not)} of {len(ds)} programs ran, {ran} runs, {bad} wrong'); sys.exit(1 if bad or not ran else 0)
