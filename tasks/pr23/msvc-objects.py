#!/usr/bin/env python3
"""msvc-objects.py: what takes stack in InterpExecMethod with MSVC.

    python msvc-objects.py OBJDIR SOURCE [NAME]

OBJDIR  artifacts/obj/coreclr/windows.x64.Release (or Checked, windows.arm64.*), already built, in a console with the MSVC environment
SOURCE  the interpexec.cpp to compile: the one in the tree, or a copy beside it with another content
NAME    prefix of the output (default: frame)

It takes the compile command of interpexec.cpp from ninja, adds /FAs (listing), removes /GL (with it, the listing is empty), and reads the
table of the variables that MSVC writes in front of the function. Nothing in the build folder is changed. Output on the console, all
variables in NAME-objects.txt. The frame with /GL and profile data can differ a little: the number that counts is the one of coreclr.dll.
"""
import collections, os, re, subprocess, sys
objdir, source = os.path.abspath(sys.argv[1]), os.path.abspath(sys.argv[2]); name = os.path.abspath(sys.argv[3] if len(sys.argv) > 3 else 'frame')
q = subprocess.run(['ninja', '-C', objdir, '-t', 'commands'], capture_output=True, text=True, errors='replace').stdout.splitlines()
cmds = [l for l in q if re.search(r'cee_wks_core\.dir\S*interpexec\.cpp\.obj', l) and re.search(r'[\\/]cl\.exe|^cl ', l)]
if not cmds: sys.exit(f'no compile command for interpexec.cpp.obj in {len(q)} commands of {objdir}')
c = cmds[-1]
old = re.search(r'(\S*[\\/]vm[\\/]interpexec\.cpp)"?\s*$', c.strip()) or re.search(r'(\S+[\\/]interpexec\.cpp)(?!\.)', c)
c = c.replace(old.group(1).strip('"'), source)
c = re.sub(r'(?<=\s)[/-]GL(?=\s)', ' ', c); c = re.sub(r'(?<=\s)[/-]WX(?=\s)', ' ', c); c = re.sub(r'(?<=\s)[/-]showIncludes(?=\s)', ' ', c); c = re.sub(r'(?<=\s)[/-]MP\d*(?=\s)', ' ', c)
c = re.sub(r'(?<=\s)[/-]Fo\S+', lambda m: f'/Fo"{name}.obj"', c); c = re.sub(r'(?<=\s)[/-]Fd\S+', lambda m: f'/Fd"{name}.pdb"', c)
c = re.sub(r'(?<=\s)"?[/-](Yu|Fp)\S+', ' ', c)  # without the precompiled header, which only works with the options and the pdb it was made with; /FI still includes its source
c += f' /FAs /Fa"{name}.asm" /I"{os.path.dirname(old.group(1).strip(chr(34)))}"'
r = subprocess.run(c, shell=True, cwd=objdir, capture_output=True, text=True, errors='replace')
if r.returncode or not os.path.exists(name + '.asm'): print(c[:3000]); print(r.stdout[-3000:], r.stderr[-1500:]); sys.exit(1)
lines = open(name + '.asm', encoding='utf-8', errors='replace').read().splitlines()
end = next(i for i, l in enumerate(lines) if re.match(r'\|?\?InterpExecMethod@@\S*\|?\s+PROC', l))
beg = max(i for i, l in enumerate(lines[:end]) if 'SEGMENT' in l or re.match(r'\s*AREA\s', l))
V = [(m.group(1), int(m.group(2), 0)) for l in lines[beg:end] if (m := re.match(r'\|?([^|\s;]+)\|?\s+(?:=|EQU)\s+(-?\w+)', l)) and re.fullmatch(r'-?(0x[0-9A-Fa-f]+|\d+)', m.group(2))]
body = lines[end:end + 400]
size = next((l.strip() for l in body if re.search(r'\bsub\s+rsp,|mov\s+eax, \d+.*|\bsub\s+sp,sp,|mov\s+x15,', l)), '?')
print('allocation:', size)
offs = sorted({o for _, o in V}); gap = {o: (offs[i + 1] - o if i + 1 < len(offs) else 0) for i, o in enumerate(offs)}
at = collections.defaultdict(list)
for n, o in V: at[o].append(re.sub(r'\$\d*$|\$$', '', re.sub(r'^tv\d+$', '(temporary)', n)))
print(f'{len(V)} variables at {len(offs)} places, {offs[0]} to {offs[-1]}')
g = collections.Counter(); k = collections.Counter()
for o in offs: key = ' '.join(sorted(set(at[o]))[:4]); g[key] += gap[o]; k[key] += 1
for key, n in g.most_common(50): print(f'{n:6} bytes  {k[key]:4} places  {key[:150]}')
with open(name + '-objects.txt', 'w') as f:
    for o in offs: f.write(f'{o:7} {gap[o]:6} {len(at[o]):4} variables  {" ".join(sorted(set(at[o])))[:400]}\n')
