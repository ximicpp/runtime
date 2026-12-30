#!/usr/bin/env python3
"""check.py CORE_ROOT DOTNET CROSSGEN2 [--jit LIBRARY] [--checked] [STEP or PROGRAM ...]
Bytecode of the interpreter that crossgen2 generates before the program runs (NAME.ibc beside NAME.dll). Windows, macOS, Linux; sources only.
CORE_ROOT  test folder with corerun, the framework and clrjit_universal_interp_* of the build under test
DOTNET     a dotnet with an SDK; it compiles the programs and runs crossgen2 (the .dotnet of the repository)
CROSSGEN2  the crossgen2 folder of the same build, artifacts/bin/coreclr/<os>.<arch>.<configuration>/crossgen2
--checked  the runtime is a Checked build (its files are different ones)
Steps: programs (all folders in programs/), refuse, replace, transitions. Without a name: all of them.
--clrjit LIBRARY  the JIT for machine code of this platform, only needed if the one in CORE_ROOT can't run here (emulator)
check.py ... unload-parts [20] : which part of the official test Runtime_100437 needs how many collections (a measurement, not a check)
check.py ... files TREE : makes the files for all DLLs of a folder of built tests, for the quick set (settings in README.md)"""
import collections, concurrent.futures as cf, glob, hashlib, os, platform, random, re, shutil, struct, subprocess, sys, tempfile, time
here = os.path.dirname(os.path.abspath(__file__)); a = sys.argv[1:]; jit = None; checked = '--checked' in a
if '--jit' in a: i = a.index('--jit'); jit = a[i + 1]; del a[i:i + 2]
clrjit = None
if '--clrjit' in a: i = a.index('--clrjit'); clrjit = a[i + 1]; del a[i:i + 2]
a = [x for x in a if x != '--checked']
if len(a) < 3: sys.exit(__doc__)
root, dotnet, cg2, only = os.path.abspath(a[0]), a[1], os.path.abspath(a[2]), a[3:]
WIN, MAC = os.name == 'nt', sys.platform == 'darwin'; tos = 'windows' if WIN else 'osx' if MAC else 'linux'
corerun = os.path.join(root, 'corerun.exe' if WIN else 'corerun'); lib = lambda n: n + '.dll' if WIN else 'lib' + n + ('.dylib' if MAC else '.so')
arch = 'arm64' if platform.machine().lower() in ('arm64', 'aarch64') else 'x64'; arch = os.environ.get('ARCH', arch)
jit = jit or os.path.join(root, lib('clrjit_universal_interp_' + arch))
if os.path.isdir(cg2): cg2 = os.path.join(cg2, 'crossgen2.dll')
for f in (corerun, jit, cg2):
    if not os.path.exists(f): sys.exit('NOTHING TESTED: there is no ' + f)
sdk = [l for l in subprocess.run([dotnet, '--list-sdks'], capture_output=True, text=True, check=True).stdout.splitlines() if l.strip()][-1]
csc = sdk.split(' [')[1].rstrip(']') + '/' + sdk.split(' [')[0] + '/Roslyn/bincore/csc.dll'
fx = [f for p in ('System*.dll', 'Microsoft*.dll', 'netstandard.dll', 'mscorlib.dll') for f in glob.glob(root + '/' + p) if '.Native.' not in os.path.basename(f)]
if len(fx) < 100: sys.exit(f'NOTHING TESTED: only {len(fx)} framework files in {root}')
base = {k: v for k, v in os.environ.items() if not k.upper().startswith(('DOTNET_', 'COMPLUS_'))}; base.update(DOTNET_DbgEnableMiniDump='0', CORE_ROOT=root)
tool = {**base, 'DOTNET_gcServer': '0', 'DOTNET_gcConcurrent': '0', 'DOTNET_TieredPGO': '0', 'InterpreterShowRefused': '1', 'DOTNET_CLI_TELEMETRY_OPTOUT': '1', 'DOTNET_NOLOGO': '1'}
if checked: tool['InterpreterCheckedRuntime'] = '1'
JOBS = int(os.environ.get('JOBS', max(1, (os.cpu_count() or 2))))
bad = total = 0
def say(ok, text):
    global bad, total
    total += 1; bad += not ok; print(('right ' if ok else 'WRONG ') + text, flush=True); return ok
def env(e): return {**base, **{'DOTNET_' + k: v for k, v in e.items()}}
def run(cmd, e, cwd=None, limit=600):
    try: p = subprocess.run(cmd, env=e, cwd=cwd, capture_output=True, timeout=limit, stdin=subprocess.DEVNULL); return p.returncode, p.stdout.replace(b'\r\n', b'\n'), p.stderr
    except subprocess.TimeoutExpired: return 'time limit', b'', b''
def compile(src, out, *more, debug=False):
    rc, o, _ = run([dotnet, csc, '-nologo', '-noconfig', '-nostdlib', '-unsafe', '-deterministic', '-langversion:preview', '-nowarn:CS0162,CS0164,CS0168,CS0219,CS0649,CS1701,CS1702,CS8632,CS8981', '-out:' + out] + (['-debug+', '-o-'] if debug else ['-o+']) + list(more) + ['-r:' + f for f in fx] + [src], tool)
    if rc: say(False, f'{out}: NOT COMPILED: ' + '; '.join(l for l in o.decode(errors='replace').splitlines() if 'error' in l)[:400])
    return rc == 0
def precompile(dll, layout=True, bubble=True):
    """NAME.ibc beside NAME.dll; returns what crossgen2 says. bubble=False: the DLLs beside it don't belong to the version bubble"""
    d = os.path.dirname(dll); n = os.path.basename(dll)[:-4]; t = tempfile.mkdtemp(prefix='ibc')
    refs = [x for r in (root, d) for x in ('-r', r + '/*.dll', '--inputbubbleref:' + r + '/*.dll') if bubble or r == root or x[1] == 'r' or x[0] != '-']
    rc, o, e = run([dotnet, cg2, dll, '-o', f'{t}/{n}.dll'] + refs + ['--inputbubble', '--targetos', tos, '--targetarch', arch, '-O', '--jitpath', jit, '--parallelism', '1'], {**tool, **({'InterpreterLayoutChecks': '1'} if layout else {})}, limit=1800)
    text = (o + e).decode(errors='replace'); made = os.path.exists(f'{t}/{n}.ibc')
    if made: shutil.move(f'{t}/{n}.ibc', f'{d}/{n}.ibc')
    shutil.rmtree(t, ignore_errors=True); return rc, made, text
def log_counts(f): return collections.Counter(re.sub(r'[0-9a-f]{6,}|\d+', 'N', l.split('\t')[0]) for l in open(f, errors='replace')) if os.path.exists(f) else collections.Counter()
UNEXPECTED = re.compile('refused|exception|LAYOUT|other|differ|can.t', re.I)
def c_library(d):
    """libunm.so (this name on each system) from lib.c"""
    src, out = d + '/lib.c', d + '/libunm.so'
    if not WIN: q = run(['cc', '-O1', '-shared', '-fPIC', '-o', out, src], base)
    elif shutil.which('cl'): q = run(['cl', '/nologo', '/O1', '/LD', src, '/Fe:' + out], base, d)
    else:
        w = os.environ.get('ProgramFiles(x86)', r'C:\Program Files (x86)') + r'\Microsoft Visual Studio\Installer\vswhere.exe'
        vs = subprocess.run([w, '-latest', '-prerelease', '-products', '*', '-property', 'installationPath'], capture_output=True, text=True).stdout.strip().splitlines()[-1]
        with open(d + '/build-lib.cmd', 'w') as f: f.write(f'@call "{vs}\\VC\\Auxiliary\\Build\\vcvarsall.bat" {"arm64" if arch == "arm64" else "x64"}\n@cl /nologo /O1 /LD lib.c /Fe:libunm.so\n')
        q = run(['cmd', '/c', d + '\\build-lib.cmd'], base, d)
    if not os.path.exists(out): say(False, f'{src}: NOT COMPILED: {(q[1] + q[2]).decode(errors="replace")[-600:]}'); return False
    return True
F = {'InterpPrecompiledPath': '.'}; I = {'Interpreter': '*', 'ProfApi_RejitOnAttach': '0'}
MODES = {'without files': {**I, 'InterpTieredCompilation': '1'},
         'without files, optimized at the first call': {**I, 'InterpTieredCompilation': '2', 'InterpTieringThreshold': '1'},
         'files': {**I, **F, 'InterpTieredCompilation': '1'},
         'files, optimized again at the second call': {**I, **F, 'InterpTieredCompilation': '2', 'InterpPrecompiledCalls': '1'},
         'files, optimized again in the background': {**I, **F, 'InterpTieredCompilation': '1', 'InterpPrecompiledCalls': '1'},
         'files, never optimized again': {**I, **F, 'InterpTieredCompilation': '1', 'InterpPrecompiledCalls': '0'},
         'files, no optimizer': {**I, **F, 'InterpTieredCompilation': '0'},
         'files in another folder, full path': {**I, 'InterpPrecompiledPath': '*', 'InterpTieredCompilation': '1'}}
ARGS = {'native': ['40'], 'arrays': ['41'], 'targets': ['60'], 'const': ['2']}
# the output has addresses of this process in it (constants) or counts what the machine code does (nothing at the moment): compared with itself only
def program(src):
    """one program: r = lines (ok, text)"""
    r = []; name = os.path.basename(src); d = tempfile.mkdtemp(prefix='aot-' + name + '-')
    try:
        for f in os.listdir(src): shutil.copy(src + '/' + f, d)
        files = {f.lower(): f for f in os.listdir(d)}; dlls = []
        if 'lib.c' in files and not c_library(d): return [(False, name + ' lib.c not compiled')]
        if 'lib.cs' in files:
            if not compile(d + '/' + files['lib.cs'], d + '/' + files['lib.cs'][:-3] + '.dll', '-target:library'): return [(False, name + ' not compiled')]
            dlls.append(files['lib.cs'][:-3])
        m = files.get('main.cs') or files['prog.cs']; m = m[:-3]
        if not compile(d + '/' + m + '.cs', d + '/' + m + '.dll', *['-r:' + d + '/' + x + '.dll' for x in dlls]): return [(False, name + ' not compiled')]
        dlls.append(m); said = ''; other = d + '/ibc'; os.mkdir(other)
        for x in dlls:
            rc, made, text = precompile(d + '/' + x + '.dll'); said += text
            if rc or not made: return r + [(False, f'{name} {x}: crossgen2 failed with {rc}: {text[-500:]}')]
            shutil.copy(d + '/' + x + '.ibc', other)
        out = re.findall(r'(\d+) methods left out: (.*)', said); left = '; '.join(f'{n} {w.strip()}' for n, w in out)
        n = sum(int(x) for x in re.findall(r'Bytecode: (\d+) methods compiled', said)); args = ARGS.get(name.split('-')[0], [])
        clean = lambda o: b'\n'.join(l for l in o.splitlines() if not l.startswith(b'GCs'))
        want = run([corerun, d + '/' + m + '.dll'] + args, env({'InterpMode': '0'}), d)
        r.append((want[0] in (0, 100) and len(want[1]) > 5, f'{name} machine code: exit code {want[0]}, {len(want[1])} bytes; files: {n} methods compiled{", left out: " + left if left else ""}{", DEPENDS ON A VALUE" if "depends on a value" in said else ""}'))
        for mode, e in MODES.items():
            e = {**e}; log = f'{d}/log-{len(r)}.txt'; e['InterpPrecompiledLog'] = log
            if e.get('InterpPrecompiledPath') == '*': e['InterpPrecompiledPath'] = os.path.abspath(other)
            got = run([corerun, d + '/' + m + '.dll'] + args, env(e), d); c = log_counts(log); odd = {k: v for k, v in c.items() if UNEXPECTED.search(k)}
            same = got[0] == want[0] and clean(got[1]) == clean(want[1]); used = 'without' in mode or c['loaded'] >= 5 and not odd
            text = f'{name} {mode}: {c["loaded"]} loaded, {c["not in a file"]} not in a file' if 'without' not in mode else f'{name} {mode}'
            if not used: text += f'; UNEXPECTED {odd or "nothing loaded"}'
            if not same:
                w, g = clean(want[1]).splitlines(), clean(got[1]).splitlines(); diff = [(x, y) for x, y in zip(w, g) if x != y]
                text += f'; DIFFERENT: exit code {got[0]} instead of {want[0]}, {len(diff)} lines differ, {len(w)} and {len(g)} lines: {diff[:2]} {got[2].decode(errors="replace")[-400:]}'
            if name == 'unload': text += ''.join('; ' + l.decode() for l in got[1].splitlines() if l.startswith(b'GCs'))
            r.append((same and used, text))
    except Exception as x: r.append((False, f'{name}: {type(x).__name__} {x}'))
    finally: shutil.rmtree(d, ignore_errors=True)
    return r
def replace():
    d = tempfile.mkdtemp(prefix='aot-replace-'); shutil.copy(here + '/replace/Prog.cs', d); dll = d + '/Prog.dll'
    if not compile(d + '/Prog.cs', dll): return
    precompile(dll); ibc = d + '/Prog.ibc'; keep = open(ibc, 'rb').read(); want = run([corerun, dll], env({'InterpMode': '0'}))
    for mode in ('2', '1', '0'):
        open(ibc, 'wb').write(keep); log = d + f'/log{mode}.txt'; got = run([corerun, dll, ibc], env({**I, **F, 'InterpTieredCompilation': mode, 'InterpPrecompiledCalls': '1', 'InterpPrecompiledLog': log})); c = log_counts(log)
        say(got[:2] == want[:2] and b'overwritten, deleted' in got[2] and c['loaded'] >= 5, f'replace, InterpTieredCompilation={mode}: {c["loaded"]} loaded, {got[2].decode(errors="replace").strip()[-300:]}, exit code {got[0]}, output {"same" if got[1] == want[1] else "DIFFERENT"}')
    shutil.rmtree(d, ignore_errors=True)
def transitions():
    """native functions called by bytecode of files and by bytecode of the device. Not with Interpreter=*, the stubs must have machine code"""
    d = tempfile.mkdtemp(prefix='aot-transitions-')
    for f in os.listdir(here + '/transitions'): shutil.copy(here + '/transitions/' + f, d)
    if not c_library(d) or not compile(d + '/Lib.cs', d + '/Lib.dll', '-target:library') or not compile(d + '/Prog.cs', d + '/Prog.dll', '-r:' + d + '/Lib.dll'): return
    os.mkdir(d + '/r2r'); rc, o, e = run([dotnet, cg2, d + '/Lib.dll', '-o', d + '/r2r/Lib.dll', '-r', root + '/*.dll', '--targetos', tos, '--targetarch', arch, '-O', '--jitpath', clrjit or os.path.join(root, lib('clrjit'))], tool)
    if rc or not os.path.exists(d + '/r2r/Lib.dll'): say(False, f'transitions: no machine code for Lib: {(o + e).decode(errors="replace")[-400:]}'); return
    shutil.move(d + '/r2r/Lib.dll', d + '/Lib.dll'); P = {'InterpMode': '1', 'ProfApi_RejitOnAttach': '0'}; S = {'InterpTieredCompilation': '2', 'InterpTieringThreshold': '1'}; want = run([corerun, d + '/Prog.dll'], env({'InterpMode': '0'}), d)
    if not say(want[0] == 100 and want[1].count(b'\n') == 2, f'transitions, machine code: exit code {want[0]}, {(want[1] + want[2]).decode(errors="replace").strip()[-300:]}'): return
    for where, bubble in (('', None), (', Lib in the version bubble', True), (', Lib outside', False)):
        if bubble is not None:
            rc, made, text = precompile(d + '/Prog.dll', bubble=bubble)
            if not made: say(False, f'transitions{where}: no file: {text[-400:]}'); continue
        for mode, e in (('first version', {'InterpTieredCompilation': '0'}), ('optimized', S), ('optimized in the background', {'InterpTieredCompilation': '1', 'InterpTieringThreshold': '2'}), ('optimized again at the second call', {**S, 'InterpPrecompiledCalls': '1'})):
            if bubble is None and 'again' in mode: continue
            log = d + '/log.txt'; os.path.exists(log) and os.remove(log); got = run([corerun, d + '/Prog.dll'], env({**P, **e, **(F if bubble is not None else {}), 'InterpPrecompiledLog': log}), d); c = log_counts(log)
            say(got[:2] == want[:2] and (bubble is None or c['loaded'] >= 5), f'transitions{where or ", without files"}, {mode}: {c["loaded"]} loaded, {c["P/Invoke stub"]} not used because of a stub' + ('' if got[:2] == want[:2] else f'; DIFFERENT: exit code {got[0]}, {(got[1] + got[2]).decode(errors="replace")[-300:]}'))
    # a native function that the program finds itself, with a profile: the first run writes it, then a background thread uses it
    os.mkdir(d + '/right'); shutil.copy(d + '/libunm.so', d + '/right/libunm.so')
    if not compile(d + '/Later.cs', d + '/Later.dll'): return
    rc, made, text = precompile(d + '/Later.dll')
    if not made: say(False, f'transitions, library found later: no file: {text[-400:]}'); return
    for mode, e in (('without files', {}), ('files', F)):
        for r in ('no profile yet', 'with a profile'):
            os.makedirs(d + '/' + mode, exist_ok=True); log = d + '/log.txt'; os.path.exists(log) and os.remove(log); got = run([corerun, d + '/Later.dll', d + '/' + mode], env({**I, **e, 'InterpTieredCompilation': '1', 'InterpPrecompiledLog': log}), d); c = log_counts(log); there = os.path.exists(f'{d}/{mode}/later.prof')
            say(got[0] == 100 and there and (not e or c['loaded'] >= 3), f'transitions, library found later, {mode}, {r}: {c["loaded"]} loaded' + ('' if got[0] == 100 else f'; DIFFERENT: exit code {got[0]}, {(got[1] + got[2]).decode(errors="replace")[-300:]}') + ('' if there else '; no profile written'))
    shutil.rmtree(d, ignore_errors=True)
def refuse():
    """a file that doesn't fit is never used, and the program prints the same as without files"""
    d = tempfile.mkdtemp(prefix='aot-refuse-'); rd = lambda p: open(d + '/' + p, 'rb').read()
    for v in ('v1', 'v2', 'debug'):
        os.mkdir(d + '/' + v); D = ['-d:V2'] if v == 'v2' else []
        if not compile(here + '/refuse/Lib.cs', f'{d}/{v}/Lib.dll', '-target:library', *D, debug=v == 'debug') or not compile(here + '/refuse/App.cs', f'{d}/{v}/App.dll', f'-r:{d}/{v}/Lib.dll', *D): return
    for v in ('v1', 'v2', 'debug'):
        for x in ('App', 'Lib'):
            rc, made, text = precompile(f'{d}/{v}/{x}.dll')
            if not made: say(False, f'refuse: no file for {v}/{x}: {text[-400:]}'); return
    A1, L1, a1, l1 = (rd('v1/' + x) for x in ('App.dll', 'Lib.dll', 'App.ibc', 'Lib.ibc')); A2, L2, a2, l2 = (rd('v2/' + x) for x in ('App.dll', 'Lib.dll', 'App.ibc', 'Lib.ibc')); AD, LD, ad, ld = (rd('debug/' + x) for x in ('App.dll', 'Lib.dll', 'App.ibc', 'Lib.ibc'))
    plain = {}
    def case(files, extra={}, r=None):
        t = tempfile.mkdtemp(prefix='c', dir=d)
        try:
            for n, c in files.items():
                if c is None: os.mkdir(t + '/' + n)
                else:
                    with open(t + '/' + n, 'wb') as f: f.write(c)
            e = {**I, 'InterpTieredCompilation': '2', 'InterpTieringThreshold': '1', 'TieredCompilation': '0'}; key = files['App.dll'], files['Lib.dll'], r; cr = corerun if r is None else os.path.join(r, os.path.basename(corerun)); e2 = {**e, **extra}
            if key not in plain: plain[key] = run([cr, t + '/App.dll'], {**env(e2), 'CORE_ROOT': r or root})[:2]
            got = run([cr, t + '/App.dll'], {**env({**e2, **F, 'InterpPrecompiledLog': t + '/log.txt'}), 'CORE_ROOT': r or root}); c = log_counts(t + '/log.txt'); return got[:2] == plain[key] and got[0] == 100, c, (plain[key], got)
        finally: shutil.rmtree(t, ignore_errors=True)
    def one(name, files, expect, **k): ok, c, o = case(files, **k); return say(ok and bool(expect(c)), f'refuse, {name}: ' + ', '.join(f'{v} {n}' for n, v in c.most_common()) + ('' if ok else f' {o}'))
    X = lambda A, L, a=None, l=None: {k: v for k, v in (('App.dll', A), ('Lib.dll', L), ('App.ibc', a), ('Lib.ibc', l)) if v is not None}
    one('everything fits', X(A1, L1, a1, l1), lambda c: c['loaded'] >= 17); one('no files', X(A1, L1), lambda c: c['loaded'] == 0); one('only the file of App', X(A1, L1, a1), lambda c: c['loaded'] >= 10)
    one('Lib updated without new files', X(A1, L2, a1, l1), lambda c: c['loaded'] == 0 and c['other assembly changed'] and not c['exception']); one('Lib updated, only its own file is new', X(A1, L2, a1, l2), lambda c: 0 < c['loaded'] < 20 and not c['exception'])
    one('Lib updated, both files new', X(A2, L2, a2, l2), lambda c: c['loaded'] >= 17); one('files newer than Lib', X(A2, L1, a2, l2), lambda c: c['loaded'] == 0); one('files under each other\'s name', X(A1, L1, l1, a1), lambda c: c['loaded'] == 0)
    one('Lib compiled for debugging', X(AD, LD, ad, ld), lambda c: 0 < c['loaded'] < 12 and c['other assembly changed'])
    for n in (0, 1, 79, 80, 200, len(a1) // 2, len(a1) - 1): one(f'cut off after {n} bytes', X(A1, L1, a1[:n]), lambda c: c['loaded'] == 0)
    one('longer than it should be', X(A1, L1, a1 + b'\0'), lambda c: c['loaded'] == 0); one('a folder with this name', {**X(A1, L1), 'App.ibc': None}, lambda c: c['loaded'] == 0); one('a DLL with this name', X(A1, L1, A1), lambda c: c['loaded'] == 0)
    def mvids(b):
        r = {}; p = 80
        for i in range(struct.unpack_from('<I', b, 36)[0]): l = b[p + 25]; r[b[p + 26:p + 26 + l].decode()] = b[p:p + 16]; p += 26 + l
        return r
    new, old = mvids(l2)['Lib'], mvids(l1)['Lib']; one('Lib changed, same MVID', X(A1, L2.replace(new, old), a1, l1), lambda c: c['loaded'] == 0 and c['other assembly changed'])
    x = bytearray(L1); at = [i for i in range(len(x) - 3) if x[i:i + 4] == bytes((2, 0x1f, 0x0a, 0x58))]; x[at[0] + 2] = 11; one('one byte of the IL of Lib changed', X(A1, bytes(x), a1, l1), lambda c: len(at) == 1 and c['loaded'] == 0 and c['other assembly changed'])
    # another framework: the same runtime with a System.Private.CoreLib that has another MVID
    core = open(root + '/System.Private.CoreLib.dll', 'rb').read(); m = mvids(a1)['System.Private.CoreLib']; r2 = d + '/root'; os.mkdir(r2)
    for f in os.listdir(root):
        if os.path.isfile(root + '/' + f) and f != 'System.Private.CoreLib.dll':
            try: os.link(os.path.realpath(root + '/' + f), r2 + '/' + f)
            except OSError: shutil.copy2(root + '/' + f, r2 + '/' + f)
    with open(r2 + '/System.Private.CoreLib.dll', 'wb') as f: f.write(core.replace(m, bytes([m[0] ^ 0x55]) + m[1:]))
    one('another System.Private.CoreLib', X(A1, L1, a1, l1), lambda c: core.count(m) and c['loaded'] == 0, r=r2)
    # damaged files: each byte of the header, the fields before the data of each method, random damage
    def many(name, files, ok):
        with cf.ThreadPoolExecutor(JOBS) as ex: res = list(ex.map(lambda b: case(X(A1, L1, b, l1 if ok else None)), files))
        good = sum(bool(s and (ok or c['loaded'] == 0)) for s, c, o in res); say(good == len(files), f'refuse, {good} of {len(files)} {name}' + ('' if good == len(files) else f': {[o for s, c, o in res if not s][:1]}'))
    def flip(b, *at):
        b = bytearray(b)
        for i, bit in at: b[i] ^= 1 << bit
        return bytes(b)
    case(X(A1, L1)); many('files with a damaged header: not used, same output', [flip(a1, (i, i % 8)) for i in range(80)], False)
    ms, mc, off = struct.unpack_from('<I', a1, 60)[0], struct.unpack_from('<I', a1, 56)[0], struct.unpack_from('<I', a1, 76)[0]; rows = [x for x in struct.unpack_from('<%dI' % mc, a1, ms) if x]
    many('files with a damaged method: not used, same output', [flip(a1, (off + x + k, x % 7)) for x in rows for k in range(4)], False)
    rng = random.Random(5); many('files with random damage: same output', [flip(a1, *[(rng.randrange(len(a1)), rng.randrange(8)) for _ in range(rng.choice((1, 1, 1, 4, 40)))]) for _ in range(100)], True)
    shutil.rmtree(d, ignore_errors=True)
def files(tree):
    """for each DLL with IL below tree; equal DLLs are compiled once. Goes on where it stopped"""
    g = collections.defaultdict(list); t0 = time.time()
    for d, _, fs in os.walk(tree):
        for f in fs:
            if f.lower().endswith('.dll'):
                p = os.path.join(d, f); b = open(p, 'rb').read()
                if b[:2] == b'MZ' and b'BSJB' in b: g[f + hashlib.md5(b).hexdigest()].append((len(b), p))
    L = sorted(g.values(), key=lambda v: -v[0][0]); done = failed = 0; print(f'{sum(map(len, L))} DLLs, {len(L)} different ones', flush=True)
    def one(v):
        src = v[0][1]; ibc = src[:-4] + '.ibc'; q = (0, True, '')
        if not os.path.exists(ibc): q = precompile(src, False)
        if q[1]:
            for _, p in v[1:]: shutil.copyfile(ibc, p[:-4] + '.ibc')
        return src, q
    with cf.ThreadPoolExecutor(JOBS) as ex:
        for src, (rc, made, text) in ex.map(one, L):
            done += 1
            if not made and rc: failed += 1; print('FAILED', rc, src, text[-300:].replace('\n', ' '), flush=True)
            if 'depends on a value' in text: print('DEPENDS ON A VALUE', src, [l for l in text.splitlines() if 'depends' in l][:3], flush=True)
            if done % 100 == 0: print(f'{done} of {len(L)}, {time.time() - t0:.0f} s', flush=True)
    print(f'RESULT {done} DLLs, {failed} failed, {time.time() - t0:.0f} s'); sys.exit(failed > 0)
def unload_parts(n):
    """not a check: how many collections each part of the official test Runtime_100437 needs (the test allows 10), one process after the other"""
    d = tempfile.mkdtemp(prefix='aot-parts-'); dll = d + '/Runtime_100437.dll'
    if not compile(here + '/unload-parts/main.cs', dll): sys.exit(1)
    rc, made, text = precompile(dll); print('file made' if made else 'NO FILE: ' + text[-400:], flush=True); short = lambda x: x.replace('NonCollectible', '').replace('CollectibleEmptyArray', 'EmptyArray').replace('InSharedGenericCode', '/shared'); never = 0
    base_ = {'InterpMode': '1', 'InterpTieringThreshold': '1', 'InterpTieredCompilation': '1'}; f = {'InterpPrecompiledPath': '.'}
    for name, e in (('B, without files', base_), ('ZB, files, optimized again at the second call', {**base_, **f, 'InterpPrecompiledCalls': '1'}), ('files, default (again after 300 calls)', {**base_, **f}), ('files, never optimized again', {**base_, **f, 'InterpPrecompiledCalls': '0'}), ('X, files, optimized on the calling thread', {**base_, **f, 'InterpTieredCompilation': '2'})):
        for wait in ('0', '50'):
            codes = collections.Counter(); parts = collections.OrderedDict(); first = ''
            for i in range(n):
                rc, o, _ = run([corerun, dll, wait], env(e), d, 120); codes[rc] += 1; o = o.decode(errors='replace').strip(); first = first or o
                for m in re.finditer(r'(\w+): (NOT COLLECTED )?(\d+) collections.*?gone after (\d+) us', o): parts.setdefault(short(m[1]), []).append((int(m[3]), int(m[4]))); never += bool(m[2])
            print(f'{name}, first collection after {wait} ms: exit codes {dict(codes)} (100: the official test passes, 101: it fails, 1: never collected)')
            for k, v in parts.items(): c = sorted(x for x, _ in v); t = sorted(x for _, x in v); print(f'    {k}: collections median {c[len(c) // 2]}, most {c[-1]}, more than 10 in {sum(x > 10 for x in c)} of {len(c)}; gone after median {t[len(t) // 2]} us, most {t[-1]} us')
            print('    first run: ' + first, flush=True)
        js = d + '/compiled.txt'; run([corerun, dll, '0'], env({**e, 'JitStdOutFile': js, 'JitDisasmSummary': '1'}), d, 120)
        if os.path.exists(js): print('    compiled by the optimizer, in this order: ' + ', '.join(m[1] for m in re.finditer(r'JIT compiled (?:[^:]*:)?([^( ]+)', open(js, errors='replace').read()))); os.remove(js)
    print(f'RESULT unload-parts: {never} never collected'); shutil.rmtree(d, ignore_errors=True); sys.exit(never > 0)
if only and only[0] == 'files': files(os.path.abspath(only[1]))
if only and only[0] == 'unload-parts': unload_parts(int((only + ['20'])[1]))
print(f'{tos}-{arch}, {"Checked" if checked else "Release"}, {JOBS} at the same time, crossgen2 {hashlib.sha256(open(os.path.join(os.path.dirname(cg2), "ILCompiler.ReadyToRun.dll"), "rb").read()).hexdigest()[:12]}, {os.path.basename(jit)} {hashlib.sha256(open(jit, "rb").read()).hexdigest()[:12]}', flush=True)
ds = [d for d in sorted(glob.glob(here + '/programs/*')) if not only or 'programs' in only or os.path.basename(d) in only]
with cf.ThreadPoolExecutor(JOBS) as ex:
    for r in ex.map(program, ds):
        for ok, text in r: say(ok, text)
if not only or 'refuse' in only: refuse()
if not only or 'replace' in only: replace()
if not only or 'transitions' in only: transitions()
print(f'RESULT {total} checks, {bad} wrong' if total else 'NOTHING TESTED'); sys.exit(1 if bad or not total else 0)
