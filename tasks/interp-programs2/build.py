#!/usr/bin/env python3
"""build.py CORE_ROOT [DOTNET]: compile the programs here with the C# compiler of an SDK (.NET 11 or later), without projects and packages."""
import glob, os, subprocess, sys
from concurrent.futures import ThreadPoolExecutor
here = os.path.dirname(os.path.abspath(__file__)); root = os.path.abspath(sys.argv[1])
dotnet = sys.argv[2] if len(sys.argv) > 2 else 'dotnet'
sdk = subprocess.run([dotnet, '--list-sdks'], capture_output=True, text=True, check=True).stdout.strip().splitlines()[-1]
version, folder = sdk.split(' ', 1)
csc = os.path.join(folder.strip('[] '), version, 'Roslyn', 'bincore', 'csc.dll')
refs = ['-r:' + f for p in ('System*.dll', 'Microsoft*.dll') for f in glob.glob(os.path.join(root, p)) if 'Native' not in f]

def compile(source):
    out = source[:-3] + '.dll'
    r = subprocess.run([dotnet, csc, '-noconfig', '-nologo', '-o+', '-unsafe', '-langversion:preview',
                        '-nowarn:CS0649,CS0169,CS0219', '-out:' + out] + refs + [source], capture_output=True, text=True)
    return (source, r.returncode, r.stdout)

with ThreadPoolExecutor(4) as pool:
    bad = [r for r in pool.map(compile, sorted(glob.glob(os.path.join(here, '*.cs')))) if r[1] != 0]
for source, code, text in bad:
    print('FAILED', source, text[:500])
print('compiled' if not bad else f'{len(bad)} failed')
sys.exit(bool(bad))
