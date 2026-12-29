#!/usr/bin/env python3
"""run.py [-j JOBS] [-o OUT] [-b MINUTES] [-g GROUPS] [-t SECONDS] [--dotnet DOTNET --csc CSC.DLL | --repo RUNTIME_REPO] main=CORE_ROOT all=CORE_ROOT
Compiles the programs of this folder and runs them on two Checked builds: main, and main with the fixes ("all").
A run is right when exit code and output are the same as those of the program compiled by the JIT without stress on "all".
Expected: 0 wrong on all; main must be wrong in many runs, else the programs prove nothing.
Per setting the last column shows the smallest number of collections, the proof that GC stress was active."""
import argparse,collections,glob,os,re,subprocess,sys,threading,time
from concurrent.futures import ThreadPoolExecutor
H=os.path.dirname(os.path.abspath(__file__))
ap=argparse.ArgumentParser(); ap.add_argument('-j',type=int,default=4); ap.add_argument('-o',default='out'); ap.add_argument('-b',type=float,default=30); ap.add_argument('-g',default='fixed,filters,handlers,exceptions'); ap.add_argument('-t',type=int,default=300)
ap.add_argument('--repo'); ap.add_argument('--dotnet'); ap.add_argument('--csc'); ap.add_argument('roots',nargs=2); A=ap.parse_args()
B=dict(x.split('=',1) for x in A.roots); B={k:os.path.abspath(v) for k,v in B.items()}; assert set(B)=={'main','all'}; W=os.path.abspath(A.o); BIN=os.path.join(W,'bin'); os.makedirs(BIN,exist_ok=True); t0=time.time()
win=os.name=='nt'; exe='corerun.exe' if win else 'corerun'; ENV={k:v for k,v in os.environ.items() if not k.upper().startswith(('DOTNET_','COMPLUS_','CORE_'))}
if win:
    import ctypes; ctypes.windll.kernel32.SetErrorMode(0x8007)   # no dialogs when a test crashes
# --- build
dn=A.dotnet or os.path.join(A.repo or '.','.dotnet','dotnet.exe' if win else 'dotnet'); csc=A.csc or (glob.glob(os.path.join(os.path.dirname(dn),'sdk','*','Roslyn','bincore','csc.dll')) or [''])[0]; assert os.path.exists(csc),'csc.dll not found, pass --repo or --csc'
R=[f for p in ('System*.dll','Microsoft.Win32*.dll','mscorlib.dll','netstandard.dll') for f in glob.glob(os.path.join(B['all'],p)) if not f.endswith('.Native.dll')]
rsp=os.path.join(W,'refs.rsp'); open(rsp,'w').write('\n'.join(f'-r:"{f}"' for f in R))
def build(j):
    name,src,opt=j; out=os.path.join(BIN,name+'.dll')
    if callable(src): src=src(name)
    if not os.path.exists(out):
        q=subprocess.run([dn,'exec',csc,'-nologo','-noconfig','-nostdlib+','-optimize+','-debug-','-unsafe+','-deterministic+','-warn:0','-langversion:preview','@'+rsp,'-out:'+out,*opt,src],env=ENV,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
        if q.returncode or not os.path.exists(out): sys.exit(f'{name} does not compile:\n'+q.stdout.decode('utf8','replace')[:3000])
def gen(script,*a):
    def f(name):
        src=os.path.join(BIN,name+'.cs'); subprocess.run([sys.executable,os.path.join(H,script),name.split('_')[1],*a,src],check=True); return src
    return f
def exc(name):   # exceptions_N, exceptions0_N (no struct results in filters)
    src=os.path.join(BIN,name+'.cs'); subprocess.run([sys.executable,os.path.join(H,'random_exceptions.py'),name.split('_')[1],'40'],check=True,stdout=open(src,'wb'),env={**os.environ,'SF':'0' if '0_' in name else '1'}); return src
def gcf(name): subprocess.run([sys.executable,os.path.join(H,'random_gc_filters.py'),name[1:]],check=True,cwd=BIN); return os.path.join(BIN,name+'.cs')
G=A.g.split(','); NF,NH=120,60; EX=[f'exceptions_{i}' for i in range(1,41)]+[f'exceptions0_{i}' for i in range(1,21)]; GF=[f'F{i}' for i in range(21,29)]; ra=['-features:runtime-async=on']; f=lambda n:os.path.join(H,n+'.cs')
jobs=[('GcCount',f('GcCount'),['-target:library'])]
if 'fixed' in G: jobs+=[(n,f(n),[]) for n in ('HandlerThrows','HandlerForms','HandlerSiblings','FilterAttacks','FilterGC','FilterThis','FilterReview')]+[('HandlerThrowsRa',f('HandlerThrows'),ra),('FilterGCRa',f('FilterGC'),ra)]+[(n,gcf,[]) for n in GF]
if 'exceptions' in G: jobs+=[(n,exc,[]) for n in EX]
if 'filters' in G: jobs+=[(f'filters_{i}',gen('random_filters.py'),[]) for i in range(1,NF+1)]
if 'handlers' in G: jobs+=[(f'handlers_{i}',gen('random_handlers.py','14'),[]) for i in range(401,401+NH)]
with ThreadPoolExecutor(A.j) as x: list(x.map(build,jobs))
print(f'{len(jobs)} programs built, {time.time()-t0:.0f} s',flush=True)
# --- run
S={'jit':{'TieredCompilation':'0'},'i1':{'InterpMode':'1'},'i3':{'InterpMode':'3'}}
S={k+x:{**b,**e} for k,b in S.items() for x,e in {'':{},'-hv':{'HeapVerify':'1'},'-s3':{'GCStress':'3'},'-s4':{'GCStress':'4'},'-sC':{'GCStress':'C'}}.items()}
# GC stress in interpreted code: 3 stops in the interpreter; C with InterpMode 1 stops in precompiled CoreLib, also during exception handling. 4 (and C with 3) stop only in machine code: jit.
fixed=[('HandlerForms',('HandlerForms',)),('HandlerSiblings',('HandlerSiblings',))]+[(n,(n,'2','2')) for n in GF]+[('HandlerThrows-'+k,('HandlerThrows',k,'1')) for k in ('kinds','tower','generic','alive','threads','machines','finally')]+[('HandlerThrowsRa-machines',('HandlerThrowsRa','machines','1')),('FilterGC',('FilterGC','1')),('FilterGC-all',('FilterGC','1','all')),('FilterGCRa',('FilterGCRa','1')),('FilterThis',('FilterThis','1')),('FilterReview',('FilterReview','1','2'))]+[('FilterAttacks-'+k,('FilterAttacks',k,'1')) for k in ('generic','handlers','recursion','structs','threads','collectible','async')]
F=lambda a,b:[(f'filters_{i}',(f'filters_{i}',)) for i in range(a,b+1)]; N=lambda a,b:[(f'handlers_{i}',(f'handlers_{i}','2')) for i in range(a,b+1)]
XP=[(n,(n,'11','1')) for n in EX]; LOOSE={n for n,a in fixed if not n.startswith(('HandlerForms','HandlerSib','F2'))}   # thread order in the output: only the exit code counts
base=['jit','i1','i3']; plan=[]
def add(g,ss,ps):
    if g in G: plan.extend((g,s,p,a) for s in ss for p,a in ps)
add('fixed',base,fixed); add('handlers',base,N(401,400+NH)); add('exceptions',base,XP); add('filters',base,F(1,NF))
hv=['i1-hv','i3-hv']; add('fixed',['jit-hv']+hv,fixed); add('fixed',['jit-sC','jit-s4','i1-sC'],fixed)
add('fixed',['i1-s3','i3-s3','jit-s3'],[(p,a) for p,a in fixed if 'threads' not in p and not p.startswith('FilterGC')])
add('handlers',hv+['i1-sC','jit-sC'],N(401,400+NH)); add('exceptions',hv+['i1-sC'],XP); add('filters',hv,F(1,NF)); add('handlers',['i1-s3','i3-s3'],N(401,415)); add('exceptions',['i1-s3','i3-s3'],XP[:12]); add('filters',['i1-sC','jit-sC'],F(1,60)); add('filters',['i1-s3','i3-s3'],F(1,12))
lock=threading.Lock(); done=[0]; skipped=[0]
def run(j):
    g,s,p,a,b=j; o=os.path.join(W,f'{p}.{b}.{s}.txt')
    if time.time()-t0>A.b*60: skipped[0]+=1; return j,None
    e=dict(ENV); e.update(CORE_ROOT=B[b],DOTNET_DbgEnableMiniDump='0',DOTNET_LogToConsole='1',DOTNET_TieredPGO='0',**{'DOTNET_'+k:v for k,v in S[s].items()}); t=time.time()
    try: q=subprocess.run([os.path.join(B[b],exe),'-p','STARTUP_HOOKS='+os.path.join(BIN,'GcCount.dll'),os.path.join(BIN,a[0]+'.dll'),*a[1:]],env=e,cwd=BIN,stdin=subprocess.DEVNULL,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=A.t); c,x=q.returncode,q.stdout
    except subprocess.TimeoutExpired as z: c,x='timeout',z.stdout or b''
    d=time.time()-t; x=x.decode('utf8','replace').replace('\r',''); open(o,'w',encoding='utf8').write(f'{x}\nexit {c}, {d:.1f} s\n')
    with lock:
        done[0]+=1
        if done[0]%500==0: print(f'... {done[0]} of {2*len(plan)} runs, {time.time()-t0:.0f} s',flush=True)
    return j,(c,x,d)
norm=lambda o: re.sub(r'\[collections \d+\]|fgcs \d+','',o).strip()
def why(c,o):
    m=re.search(r'Expression: .*|Assert failure.*|Assertion failed.*|BAD .*|WRONG .*|DIFF .*|Fatal error.*|Unhandled exception.*',o); return f'exit {c} '+(m[0][:140] if m else (norm(o).splitlines() or [''])[-1][:100])
with ThreadPoolExecutor(A.j) as x: res={(s,p,b):r for (g,s,p,a,b),r in x.map(run,[t+(b,) for t in plan for b in ('all','main')])}
ref={p:res['jit',p,'all'] for g,s,p,a in plan}
bad=lambda s,p,b: (lambda r: r is not None and (r[0]!=ref[p][0] or (p not in LOOSE and norm(r[1])!=norm(ref[p][1]))))(res[s,p,b])
w=[p for p,r in ref.items() if r and r[0] not in (0,100)]; fail=0
if w: print('REFERENCE FAILS (compiled, no stress, with the fixes):',*w); fail=1
print(f'{"group":10} {"setting":7} {"runs":>5} {"wrong on main":>14} {"wrong with the fixes":>21} {"timeouts":>9}   fewest collections')
for g in ('fixed','handlers','exceptions','filters'):
    for s in S:
        P=[p for g2,s2,p,a in plan if (g2,s2)==(g,s) and res[s,p,'all'] and res[s,p,'main']]
        if not P: continue
        c=[int(m[1]) for p in P for m in [re.search(r'\[collections (\d+)\]',res[s,p,'all'][1])] if m]; n=sum(bad(s,p,'all') for p in P); fail|=n>0
        print(f'{g:10} {s:7} {len(P):5} {sum(bad(s,p,"main") for p in P):14} {n:21} {sum(res[s,p,b][0]=="timeout" for p in P for b in B):9}   {min(c) if c else "-"}')
for g,s,p,a in plan:
    if bad(s,p,'all'): print('WRONG WITH THE FIXES',p,s,why(*res[s,p,'all'][:2]))
if skipped[0]: print(f'time limit: {skipped[0]} runs left out')
print(f'{done[0]} runs, {time.time()-t0:.0f} s, '+('FAILED' if fail else 'no failure with the fixes')); sys.exit(1 if fail else 0)
