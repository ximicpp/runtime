#!/usr/bin/env python3
"""why.py TREE [--root CORE_ROOT]
Why direct calls of machine code are slow on Windows x64. Start it from a Visual Studio x64 command prompt, as administrator.
TREE: the folder with .dotnet and artifacts (coreclr.dll with its pdb, crossgen2, Core_Root). No source tree is needed, nothing of the runtime is built.
1. which function of the runtime makes each call (native stacks)   2. the time per call, with Control Flow Guard and the hardware shadow stack on and off
3. MSVC's machine code of the functions   4. the same calls in a small C++ program, with variants. About 5 minutes. Send back what it prints and the folder out."""
import argparse, glob, os, re, shutil, subprocess, sys
p = argparse.ArgumentParser(); p.add_argument('tree'); p.add_argument('--root'); a = p.parse_args(); J = os.path.join; WIN = os.name == 'nt'; EXE = '.exe' if WIN else ''
H = os.path.dirname(os.path.abspath(__file__)); T = os.path.abspath(a.tree); W = J(H, 'work'); O = J(H, 'out'); OS = 'windows' if WIN else 'linux'; CFG = OS + '.x64.Release'
ROOT = os.path.abspath(a.root or J(T, 'artifacts', 'tests', 'coreclr', CFG, 'Tests', 'Core_Root')); BIN = J(T, 'artifacts', 'bin', 'coreclr', CFG); CORERUN = J(ROOT, 'corerun' + EXE)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(('DOTNET_', 'COMPLUS_'))}
def head(x): print(f'\n=== {x}', flush=True)
def run(cmd, out=None, env=None, cwd=None, err=None, timeout=900):
    try: r = subprocess.run(cmd, stdout=subprocess.PIPE, stderr=open(err, 'w') if err else subprocess.STDOUT, text=True, errors='replace', env={**clean, **(env or {})}, cwd=cwd, timeout=timeout)
    except Exception as e: print('FAILED', cmd if isinstance(cmd, str) else ' '.join(cmd)[:200], e, flush=True); return ''
    if out: open(J(O, out), 'w', encoding='utf-8', errors='replace').write(r.stdout)
    if r.returncode not in (0, 100): print(f'exit {r.returncode & 0xffffffff:#x}:', cmd if isinstance(cmd, str) else ' '.join(cmd)[:300], '\n', r.stdout[-1500:], flush=True)
    return r.stdout
def newest(*x):
    r = sorted(glob.glob(J(T, *x), recursive=True), key=os.path.getmtime)
    if not r: print('not found:', J(T, *x), flush=True)
    return r[-1] if r else ''
shutil.rmtree(W, True); shutil.rmtree(O, True); os.makedirs(W); os.makedirs(O)
DOTNET = J(T, '.dotnet', 'dotnet' + EXE); CSC = newest('.dotnet', 'sdk', '*', 'Roslyn', 'bincore', 'csc.dll'); REF = newest('.dotnet', 'packs', 'Microsoft.NETCore.App.Ref', '*', 'ref', 'net*'); CG = newest('artifacts', 'bin', 'coreclr', '*', 'crossgen2', 'crossgen2.dll')
def csc(out, *src): run([DOTNET, CSC, '-noconfig', '-nologo', '-nostdlib', '-unsafe', '-optimize+', '-langversion:preview', '-nowarn:CS0436,CS0649,CS1701,CS8632', '-out:' + out, *(f'-r:{x}' for x in glob.glob(J(REF, '*.dll'))), *src])
def make(name, lib, main, libname):
    d = J(W, name); os.makedirs(J(d, 'il')); il = J(d, 'il', libname + '.dll'); csc(il, '-t:library', J(H, lib)); csc(J(d, 'main.dll'), '-t:exe', '-r:' + il, J(H, main))
    run([DOTNET, CG, il, '-o', J(d, libname + '.dll'), '-r', J(ROOT, '*.dll'), '--targetos', OS, '--targetarch', 'x64', '-O']); shutil.rmtree(J(d, 'il'))
make('speed', 'speedlib.cs', 'speed.cs', 'lib'); make('stack', 'stacklib.cs', 'stack.cs', 'stacklib')
def interp(m): return {'CORE_ROOT': ROOT, 'DOTNET_InterpMode': '1', 'DOTNET_InterpTieredCompilation': m}
def program(name, m, *args, **k): return run([CORERUN, 'main.dll', *args], env=interp(m), cwd=J(W, name), **k)
def ps(command): return run(['powershell', '-NoProfile', '-Command', command]) if WIN else ''

FORGET = "Remove-Item 'HKLM:\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\corerun.exe' -Recurse -ErrorAction SilentlyContinue; exit 0"  # -Remove alone is refused
head('machine'); print(ps('Get-CimInstance Win32_Processor | Format-List Name,NumberOfCores,NumberOfLogicalProcessors; (Get-CimInstance Win32_OperatingSystem).Version').strip())
head('1. who makes the calls (InterpShapeCall<number>::Call = the new functions, CallJittedMethod... = the call stub, InterpExecMethod itself = 5 or fewer integers)')
for m in ('1', '0'):
    print(f'InterpTieredCompilation={m}'); print(program('stack', m, ';'.join([ROOT, J(ROOT, 'PDB'), BIN, J(BIN, 'PDB')]), out=f'stack-{m}.txt', err=J(O, f'stack-{m}-frames.txt')))

head('2. time per call')
SET = [('as it is', ''), ('without Control Flow Guard', '-Disable CFG'), ('without the hardware shadow stack', '-Disable UserShadowStack'), ('without both', '-Disable CFG,UserShadowStack'), ('as it is, again', '')]
tables = []
for i, (name, x) in enumerate(SET):
    if WIN: ps(FORGET); 
    if x: ps('Set-ProcessMitigation -Name corerun.exe ' + x)
    state = program('stack', '1').strip(); s = program('speed', '1', out=f'speed-{i}.txt'); tables.append(dict(re.findall(r'^(.{34})\s*([\d.]+) ns', s, re.M))); print(f'{i}: {name}. {state}', flush=True)
if WIN: ps(FORGET)
s = program('speed', '0', out='speed-unoptimized.txt'); tables.append(dict(re.findall(r'^(.{34})\s*([\d.]+) ns', s, re.M))); print('5: InterpTieredCompilation=0, as it is\n')
print(f'{"ns per call":34}' + ''.join(f'{i:>8}' for i in range(len(tables))))
for n in tables[0]: print(f'{n}' + ''.join(f'{t.get(n, "-"):>8}' for t in tables))

head("3. MSVC's machine code (all of it is in out/functions.asm)")
if WIN:
    f = open(J(O, 'functions.asm'), 'w', encoding='utf-8', errors='replace'); d = subprocess.Popen(['dumpbin', '/nologo', '/disasm:nobytes', J(ROOT, 'coreclr.dll') if os.path.exists(J(ROOT, 'coreclr.pdb')) else J(BIN, 'coreclr.dll')], stdout=subprocess.PIPE, text=True, errors='replace')
    count, keep, found, last, wait = 0, False, {}, [], 0
    for l in d.stdout:
        if l[:1] not in (' ', '\n', '') and l.rstrip().endswith(':'):
            keep = 'InterpShapeCall@' in l or 'InterpShapeCall<' in l
            if keep: count += 1; name = l.strip(); found[name] = []
        if keep: f.write(l); found[name].append(l.rstrip())
        # The places in the executor that call a function through the table
        last = last[-30:] + [l]
        if 's_shapeCallers' in l and not keep: f.write('\n--- s_shapeCallers is used\n' + ''.join(last)); wait = 25
        elif wait: f.write(l); wait -= 1
    f.close(); print(f'{count} functions, instructions in each: ' + ', '.join(str(len(v)) for v in found.values()))
    # MSVC writes the numbers 1 to 10 as 0 to 9, others as letters A to P for the hexadecimal digits
    def code(n): return '$0' + (str(n - 1) if 1 <= n <= 10 else ''.join(chr(65 + int(c, 16)) for c in f'{n:x}') + '@')
    for n, t in ((27, '2 double'), (11, '1 int'), (61, '8 int'), (14, 'this or 1 argument, then the buffer')):
        for k, v in found.items():
            if f'InterpShapeCall@{code(n)}' in k or f'InterpShapeCall<{n},' in k: print(f'\n{t}: {k}\n' + '\n'.join(v[1:70])); break
        else: print(f'\n{t}: no function of this name (the linker can fold equal ones)')
    if not found: print('no names: is coreclr.pdb beside coreclr.dll?')

head('4. the calls in a small C++ program: 2 int with the types against a function for each shape, and variants')
FLAGS = '/nologo /O2 /Oy- /std:c++17 /EHsc /Zp8 /GS /sdl /arch:SSE4.2 /GR- /Zi'.split()
for name, c, l in (('like coreclr.dll', '/guard:cf /guard:ehcont', '/guard:cf /guard:ehcont /CETCOMPAT'), ('without Control Flow Guard', '', '/CETCOMPAT'), ('without the shadow stack', '/guard:cf', '/guard:cf /CETCOMPAT:NO'), ('without both', '', '/CETCOMPAT:NO')):
    x = J(W, re.sub(r'\W+', '-', name) + '.exe')
    if WIN: run(['cl', *FLAGS, *c.split(), J(H, 'micro.cpp'), '/Fe' + x, '/Fd' + x[:-4] + '-c.pdb', '/Fo' + x[:-4] + '.obj', '/link', *l.split(), '/DEBUG', '/OPT:REF'], cwd=H)
    print(f'\n{name}'); print(run([x], out='micro-' + os.path.basename(x)[:-4] + '.txt') if os.path.exists(x) else 'not built', flush=True)
    if WIN and name == 'like coreclr.dll' and os.path.exists(x): run(['dumpbin', '/nologo', '/disasm:nobytes', x], out='micro.asm')
print('\nDONE. Please send back this output and the folder out.')
