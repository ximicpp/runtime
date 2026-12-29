#!/usr/bin/env python3
"""bench.py TREE RUN RUN ... [--set calls-int,calls-float | --filter PATTERN ...] [--rounds 3] [--cores 0,2] [--out bench-out]

Times benchmarks of dotnet/performance on several builds of the runtime or settings, right after each other on one machine (Windows or Linux, x64).

TREE     a built tree of dotnet/runtime; only its SDK (.dotnet) is used
RUN      NAME=FOLDER[;SETTING=VALUE...]   FOLDER is a Core_Root or any folder with coreclr, clrjit*, clrinterpreter, System.Private.CoreLib and corerun of one build.
         A SETTING is a DOTNET_ variable without the prefix. InterpMode=1 is always set, change it with InterpMode=...
         CFG=off and CET=off (Windows, administrator) switch Control Flow Guard and the hardware shadow stack off for this run only.
         The first RUN is the one the others are compared with.
--set    names from cases.tsv: calls-int, calls-int-stack, calls-float, calls-vector, calls-struct, quick (240 benchmarks). Default: the calls sets
--filter instead of --set: patterns like *Perf_Guid.EqualsNotSame*

The framework is the official nightly package (precompiled), the files of the build are laid over it. Each measurement is a new process with 6 iterations
of 50 ms; the order of the runs changes per benchmark and round. The table shows the smallest time over all rounds.
Example:
  python bench.py C:\\r "main=C:\\main" "new=C:\\r\\artifacts\\tests\\coreclr\\windows.x64.Release\\Tests\\Core_Root;InterpTieredCompilation=1" --set calls-int,calls-float"""
import csv, ctypes, glob, json, math, os, random, re, shutil, statistics, subprocess, sys, threading, time, urllib.request, zipfile
COMMIT = '6ce4a2baff3507b37c269b81903e3833c7f310fa'  # of dotnet/performance
NIGHTLY = '12.0.0-alpha.1.26626.113'; FEED = 'https://pkgs.dev.azure.com/dnceng/public/_packaging/dotnet12/nuget/v3/flat2'
WIN = os.name == 'nt'; EXE = '.exe' if WIN else ''; J = os.path.join; H = os.path.dirname(os.path.abspath(__file__))
av = sys.argv[1:]; pos = []; opt = {'--rounds': '3', '--cores': '0,2', '--out': J(H, 'bench-out'), '--set': 'calls-int,calls-int-stack,calls-float,calls-vector,calls-struct', '--perf': J(H, 'performance')}; flt = []
while av:
    x = av.pop(0)
    if x == '--filter':
        while av and not av[0].startswith('--'): flt.append(av.pop(0))
    elif x in opt: opt[x] = av.pop(0)
    elif x.startswith('-'): sys.exit(__doc__)
    else: pos.append(x)
if len(pos) < 2: sys.exit(__doc__)
say = lambda *a: print(*a, flush=True)
SDK = J(os.path.abspath(pos[0]), '.dotnet'); OUT = os.path.abspath(opt['--out']); PERF = os.path.abspath(opt['--perf']); WORK = J(H, 'bench-work'); ROOTS = J(WORK, 'roots'); os.makedirs(OUT, exist_ok=True); os.makedirs(ROOTS, exist_ok=True)
clean = {k: v for k, v in os.environ.items() if not k.upper().startswith(('DOTNET_', 'COMPLUS_'))}
env = dict(clean, DOTNET_ROOT=SDK, DOTNET_MULTILEVEL_LOOKUP='0', DOTNET_CLI_TELEMETRY_OPTOUT='1', DOTNET_NOLOGO='1', PERFLAB_TARGET_FRAMEWORKS='net12.0', PATH=SDK + os.pathsep + os.environ['PATH'])
def run(*cmd, cwd=None, log=None):
    say('>', *cmd); t = time.time(); f = open(J(OUT, log), 'w') if log else None
    r = subprocess.run(cmd, cwd=cwd, env=env, stdout=f, stderr=subprocess.STDOUT if f else None).returncode
    if f: f.close()
    say(f'  exit {r}, {time.time() - t:.0f} s')
    if r and log: say(open(J(OUT, log), errors='replace').read()[-6000:])
    if r: sys.exit(1)

# 1. dotnet/performance. One project after the other and without -f: with -f net12.0 and several at once, two of its projects are built twice at the same time and fail (NETSDK1005, "file is being used").
if not os.path.exists(J(PERF, 'global.json')): run('git', 'clone', '-q', '--filter=blob:none', '--no-checkout', 'https://github.com/dotnet/performance', PERF); run('git', 'checkout', '-q', COMMIT, cwd=PERF)
MICRO = J(PERF, 'src', 'benchmarks', 'micro'); 
def found(): return max(glob.glob(J(PERF, 'artifacts', 'bin', '**', 'MicroBenchmarks.dll'), recursive=True), key=os.path.getmtime, default=None)
if not found():
    run(J(SDK, 'dotnet' + EXE), 'build', 'MicroBenchmarks.csproj', '-c', 'Release', '-v', 'q', '-m:1', '-nodeReuse:false', '-p:BuildInParallel=false', '-p:UseSharedCompilation=false', cwd=MICRO, log='build.log')

if not found(): sys.exit('MicroBenchmarks.dll is nowhere below ' + J(PERF, 'artifacts', 'bin'))
BIN = os.path.dirname(found()); say('program in', BIN)

# 2. One folder per run: the nightly framework, over it the files of the build
RID = 'win-x64' if WIN else 'linux-x64'; FW = J(WORK, 'framework')
if not os.path.isdir(FW):
    say('nightly framework', NIGHTLY); pk = f'microsoft.netcore.app.runtime.{RID}'; z = J(WORK, 'fw.zip'); urllib.request.urlretrieve(f'{FEED}/{pk}/{NIGHTLY}/{pk}.{NIGHTLY}.nupkg', z); os.makedirs(FW + '.tmp', exist_ok=True)
    for n in zipfile.ZipFile(z).namelist():
        if re.match(rf'runtimes/{RID}/(lib/net12\.0|native)/[^/]+$', n):
            with zipfile.ZipFile(z).open(n) as a, open(J(FW + '.tmp', os.path.basename(n)), 'wb') as b: shutil.copyfileobj(a, b)
    os.rename(FW + '.tmp', FW)
RUNS = []; SHOWN = {'CFG': 'CFG', 'CET': 'UserShadowStack'}
def ps(c): return subprocess.run(['powershell', '-NoProfile', '-Command', c], capture_output=True, text=True)
for x in pos[1:]:
    name, _, spec = x.partition('='); src, *st = spec.split(';'); st = dict(q.split('=', 1) for q in st if q); off = [SHOWN[k] for k in SHOWN if st.pop(k, 'on').lower() == 'off']
    lib = [f for f in os.listdir(src) if re.fullmatch(r'(lib)?(coreclr|clrjit\w*|clrinterpreter)\.(dll|so)|System\.Private\.CoreLib\.dll|corerun(\.exe)?', f)]
    need = {'corerun' + EXE, 'System.Private.CoreLib.dll', *(('coreclr.dll', 'clrjit.dll', 'clrinterpreter.dll') if WIN else ('libcoreclr.so', 'libclrjit.so', 'libclrinterpreter.so'))}
    if need - set(lib): sys.exit(f'{name}: missing in {src}: {", ".join(sorted(need - set(lib)))}')
    if os.path.getsize(J(src, 'System.Private.CoreLib.dll')) < 9e6: sys.exit(f'{name}: System.Private.CoreLib.dll in {src} is not precompiled (IL only), all of it would be interpreted')
    d = J(ROOTS, name); shutil.rmtree(d, True); shutil.copytree(FW, d)
    for f in lib: shutil.copy2(J(src, f), J(d, f))
    exe = J(d, f'corerun-{name}{EXE}'); shutil.copy2(J(d, 'corerun' + EXE), exe)
    if WIN: ps(f'Set-ProcessMitigation -Name corerun-{name}.exe -Remove')
    if off:
        r = ps(f'Set-ProcessMitigation -Name corerun-{name}.exe -Disable {",".join(off)}')
        if r.returncode or r.stderr.strip(): sys.exit(f'{name}: Set-ProcessMitigation failed: {r.stderr[-500:]}')
    RUNS.append((name, exe, {'DOTNET_InterpMode': '1', **{'DOTNET_' + k: v for k, v in st.items()}}, off)); say(f'{name}: {src}, {len(lib)} files, settings {st}, switched off {off or "nothing"}')
NAMES = [r[0] for r in RUNS]
if len(set(NAMES)) < len(NAMES): sys.exit('two runs have the same name')

# 3. BenchmarkDotNet generates one program with the chosen benchmarks; it is stopped before it runs them, because it would run one build after the other
def cases():
    want = opt['--set'].split(','); L = [l.rstrip('\n').split('\t') for l in open(J(H, 'cases.tsv'), encoding='utf-8') if not l.startswith('#')]
    if set(want) - {l[0] for l in L}: sys.exit('no such set: ' + ', '.join(set(want) - {l[0] for l in L}))
    return [l for l in L if l[0] in want]
C = [] if flt else cases()
def pattern(t, m): return re.sub(r'<(.*)>', lambda q: '<' + '*'.join(y.strip().split('.')[-1] for y in q[1].split(',')) + '>', t) + '.' + m + '*'
P = flt or sorted({pattern(l[2], l[3]) for l in C}); GEN = J(MICRO, '.bdn'); shutil.rmtree(GEN, True); log = J(OUT, 'generate.log'); before = set(os.listdir(ROOTS)); t = time.time()
say(f'generating the program for {len(P)} patterns')
with open(log, 'w') as f:
    q = subprocess.Popen([J(SDK, 'dotnet' + EXE), J(BIN, 'MicroBenchmarks.dll'), '--filter', *P, '--corerun', J(ROOTS, NAMES[0], 'corerun' + EXE), '--iterationTime', '50', '--iterationCount', '6', '--keepFiles'], cwd=BIN, env=env, stdout=f, stderr=subprocess.STDOUT)
    while q.poll() is None and '*** Execute ***' not in open(log, errors='replace').read(): time.sleep(.5)
    if q.poll() is None:
        if WIN: subprocess.run(['taskkill', '/T', '/F', '/PID', str(q.pid)], capture_output=True)
        else: subprocess.run(['pkill', '-KILL', '-P', str(q.pid)]); q.kill()
        q.wait()
d = [x for x in [*(m[1].strip() for m in re.finditer(r'^// start dotnet publish gen\.csproj .* in (.+)$', open(log, errors='replace').read(), re.M)), *glob.glob(J(GEN, '*'))] if os.path.exists(J(x, 'p', 'MicroBenchmarks-gen.dll'))]
if not d: say(open(log, errors='replace').read()[-6000:]); sys.exit('BenchmarkDotNet did not generate the program')
APP = J(d[0], 'p'); time.sleep(1); say(f'  {time.time() - t:.0f} s')
for x in set(os.listdir(ROOTS)) - before: shutil.rmtree(J(ROOTS, x), True)  # BenchmarkDotNet's copy of the first folder
def names():  # number in the generated program -> type, method, parameters
    out = {}; cur = None
    for l in open(J(d[0], 'gen.cs'), encoding='utf-8-sig'):
        m = re.match(r'\s*public static class Runner_(\d+)', l)
        if m: cur = int(m[1]); T = M = None; par = []; mode = 0; out[cur] = None; continue
        if cur is None: continue
        s = l.strip()
        if T is None:
            m = re.search(r'in typeof\((.*)\)\.GetMethods\(', l)
            if m: T = m[1].replace('global::', '')
            elif mode == 0 and 'trickTheJit)' in l: mode = 1
            elif mode == 1:
                if s.startswith('host.WriteLine'): mode = 2
                elif s and s not in '{};': par.append(s)
        elif M is None:
            m = re.search(r'candidate.Name != "(.*)"', l)
            if m: M = m[1]; out[cur] = (T, M, '; '.join(par))
    return out
seen = {}; index = {}; info = names()
for i, k in sorted(info.items()): index[k, seen.get(k, 0)] = i; seen[k] = seen.get(k, 0) + 1
if flt: todo = [('filter', i, '') for i in sorted(info)]
else:
    todo = [(l[0], index.get(((l[2], l[3], l[4]), int(l[5]))), l[6]) for l in C]; miss = [' '.join(l[2:5]) for l, x in zip(C, todo) if x[1] is None]; todo = [x for x in todo if x[1] is not None]
    if miss: say(f'not on this system: {len(miss)}:', '; '.join(miss))

# 4. Measure
def start(run_, i, core, log=None):
    name, exe, st, _ = run_; e = dict(clean, **st)
    if log: e.update(DOTNET_JitStdOutFile=log, DOTNET_JitDisasmSummary='1')
    kw = dict(cwd=APP, env=e, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, errors='replace')
    cmd = [exe, 'MicroBenchmarks-gen.dll', '--benchmarkName', 'x', '--job', 'y', '--diagnoserRunMode', '3', '--benchmarkId', str(i)]
    if not WIN: return subprocess.Popen(['taskset', '-c', str(core), *cmd], **kw)
    p = subprocess.Popen(cmd, creationflags=4, **kw); h = ctypes.c_void_p(int(p._handle))  # 4: starts suspended, so that it never runs on another core
    ctypes.windll.kernel32.SetProcessAffinityMask(h, ctypes.c_size_t(1 << core)); ctypes.windll.ntdll.NtResumeProcess(h); return p
if WIN:  # the real state inside the process, not only what was asked for
    for r in RUNS:
        p = start(r, todo[0][1], 0); time.sleep(.7); s = ps(f'$m = Get-ProcessMitigation -Id {p.pid}; "CFG " + $m.CFG.Enable + ", shadow stack " + $m.UserShadowStack.UserShadowStack'); say(f'{r[0]}: {s.stdout.strip() or s.stderr.strip()[-300:]}'); p.kill(); p.communicate()
def one(r, i, core, rnd):
    log = J(WORK, f'jit-{core}.txt')
    if os.path.exists(log): os.remove(log)
    p = start(r, i, core, log)
    try: o, _ = p.communicate(timeout=90); code = p.returncode
    except subprocess.TimeoutExpired: p.kill(); o, _ = p.communicate(); code = 'timeout'
    v = [float(m[2]) / int(m[1]) for m in re.finditer(r'^WorkloadResult +\d+: (\d+) op, ([\d.]+) ns', o, re.M)]
    res = dict(id=i, run=r[0], round=rnd, core=core, exit=code, name=' '.join(info[i]).strip())
    if v: res.update(min=min(v), median=statistics.median(v))
    else: res['error'] = o[-600:]
    try: res['optimized'] = len(re.findall(r'\[Tier1', open(log, encoding='utf-8', errors='replace').read()))
    except OSError: pass
    return res
R = int(opt['--rounds']); ids = list(dict.fromkeys(i for _, i, _ in todo)); T = {}; lock = threading.Lock(); cores = [int(c) for c in opt['--cores'].split(',')]
say(f'{len(ids)} benchmarks x {len(RUNS)} runs x {R} rounds on cores {cores}, about {len(ids) * len(RUNS) * R * 2.2 / len(cores) / 60:.0f} minutes'); t = time.time()
with open(J(OUT, 'result.jsonl'), 'w') as f:
    for rnd in range(1, R + 1):
        work = iter(ids)
        def lane(core):
            while True:
                with lock: i = next(work, None)
                if i is None: return
                order = RUNS[:]; random.Random(i * 31 + rnd).shuffle(order)
                for r in order:
                    x = one(r, i, core, rnd)
                    with lock: f.write(json.dumps(x) + '\n'); f.flush(); T.setdefault((i, r[0]), []).append(x)
        L = [threading.Thread(target=lane, args=(c,)) for c in cores]; [x.start() for x in L]; [x.join() for x in L]; say(f'round {rnd}: {time.time() - t:.0f} s')
if WIN:
    for r in RUNS:
        if r[3]: ps(f'Set-ProcessMitigation -Name corerun-{r[0]}.exe -Remove')

# 5. Table
low = lambda i, n: min((x['min'] for x in T[i, n] if x['exit'] == 0 and 'min' in x), default=None)
ref = NAMES[0]; lines = []; rows = []
for g in dict.fromkeys(x[0] for x in todo):
    lines += ['', f'{g}: ns per operation, smallest of {R} rounds; in brackets the time relative to {ref}', '  ' + ' '.join(f'{n[:18]:>18}' for n in NAMES) + '  benchmark']; q = {n: [] for n in NAMES}
    for _, i, note in (x for x in todo if x[0] == g):
        a = {n: low(i, n) for n in NAMES}; cell = []
        for n in NAMES:
            k = a[n] / a[ref] if a[n] and a[ref] else None
            if k: q[n].append(k)
            cell.append('no result' if not a[n] else f'{a[n]:.4g} ({k:.2f})' if k else f'{a[n]:.4g}')
        name = ' '.join(info[i]).strip(); lines.append('  ' + ' '.join(f'{c:>18}' for c in cell) + f'  {name}' + (f'   [{note}]' if note else '')); rows.append([g, name, note, *(a[n] or '' for n in NAMES)])
    lines.append('  ' + ' '.join(f'{(f"geomean {statistics.geometric_mean(q[n]):.3f}" if q[n] else ""):>18}' for n in NAMES) + f'  {g}')
bad = [x for v in T.values() for x in v if x['exit'] != 0 or 'min' not in x]
lines += [''] + [f'{n}: the optimizer compiled methods in {sum(x.get("optimized", 0) > 0 for i in ids for x in T[i, n])} of {len(ids) * R} measurements' for n in NAMES] + [f'FAILED: {len(bad)} measurements'] + [f'  {x["run"]} {x["name"]}: exit {x["exit"]} {x.get("error", "")[-200:]!r}' for x in bad[:10]]
txt = '\n'.join(lines); say(txt); open(J(OUT, 'table.txt'), 'w', encoding='utf-8').write(txt + '\n')
with open(J(OUT, 'table.csv'), 'w', newline='', encoding='utf-8') as f: csv.writer(f).writerows([['set', 'benchmark', 'operation', *NAMES], *rows])
sys.exit(1 if len(bad) > len(ids) * len(RUNS) * R / 10 else 0)
