#!/usr/bin/env python3
"""run177.py --dotnet DOTNET_FOLDER --tests SRC_TESTS main=CORE_ROOT fix=CORE_ROOT [-j JOBS] [-o OUT]
Compiles the new test, the forms and 30 random programs with the csc of the SDK in DOTNET_FOLDER and runs them on two Checked
builds: main, and fix (= main + 177.patch). SRC_TESTS: src/tests of the patched tree. If a Core_Root has crossgen2/, the programs
are precompiled with it too. Exit code 0: nothing fails on fix."""
import argparse,glob,hashlib,os,platform,shutil,subprocess,sys
from concurrent.futures import ThreadPoolExecutor
ap=argparse.ArgumentParser(description=__doc__,formatter_class=argparse.RawDescriptionHelpFormatter); ap.add_argument('--dotnet',required=True); ap.add_argument('--tests',required=True); ap.add_argument('-j',type=int,default=3); ap.add_argument('-o',default='out'); ap.add_argument('roots',nargs='+'); A=ap.parse_args()
J=os.path.join; H=os.path.dirname(os.path.abspath(__file__)); X='.exe' if os.name=='nt' else ''; B={n:os.path.abspath(r) for n,r in (x.split('=',1) for x in A.roots)}; O=os.path.abspath(A.o); os.makedirs(O,exist_ok=True)
D=J(os.path.abspath(A.dotnet),'dotnet'+X); csc=sorted(glob.glob(J(os.path.abspath(A.dotnet),'sdk','*','Roslyn','bincore','csc.dll')))[-1]
r=B['main']; refs=[f for f in glob.glob(J(r,'*.dll')) if os.path.basename(f).startswith(('System.','xunit.','Microsoft.Win32')) and 'Private.Xml' not in f and not f.endswith('.ni.dll') and '.Native.' not in os.path.basename(f)]
rsp=J(O,'refs.rsp'); open(rsp,'w').write('\n'.join(f'-r:"{f}"' for f in refs)+'\n')
main=J(O,'TestMain.cs'); open(main,'w').write('internal static class Program { static int Main() { GenericCatchInUnreachableCode.TestEntryPoint(); return 100; } }')
T=open(J(O,'table.txt'),'w',encoding='utf8')
def say(*a): print(*a,flush=True); print(*a,file=T,flush=True)
say(platform.platform(),platform.machine())
for b in B:
    for f in sorted(glob.glob(J(B[b],'*clrjit*.*'))+glob.glob(J(B[b],'crossgen2','*clrjit*.*'))):
        if f.endswith(('.dll','.so','.dylib')): say(f'{b:5}{os.path.relpath(f,B[b]).replace(os.sep,"/"):50}{hashlib.sha256(open(f,"rb").read()).hexdigest()[:16]}')
def clean(): return {k:v for k,v in os.environ.items() if not k.upper().startswith(('DOTNET_','COMPLUS_'))}
def call(cmd,env,to=600):
    try: p=subprocess.run(cmd,env=env,cwd=O,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=to); return p.returncode,p.stdout.decode('utf8','replace')
    except subprocess.TimeoutExpired: return 'timeout',''
def comp(out,*a):
    rc,t=call([D,'exec',csc,'-nologo','-langversion:preview','-o+','-unsafe','-nowarn:CS1701,CS1702,CS0162,CS0169,CS0219,CS0649,CS1717','-t:exe','-nostdlib','-noconfig','@'+rsp,'-out:'+J(O,out),*a],clean()); assert rc==0,(out,t[-1500:])
comp('T.dll',main,J(A.tests,'JIT/Regression_ro_2/GenericCatchInUnreachableCode.cs')); rnd=sorted(os.path.basename(f)[:-3] for f in glob.glob(J(H,'src','r[0-9]*.cs')))
for n in ['repro','variants','v']+rnd: comp(n+'.dll',J(H,'src',n+'.cs'))
for f in refs:
    if os.path.basename(f).startswith('xunit.'): shutil.copy(f,O)
P=[('test',['T.dll'])]+[('test',['repro.dll'])]+[('forms',['variants.dll',c]) for c in 'ABCDEF']+[('random',[n+'.dll','1']) for n in rnd]
S=[('default',{}),('no tiering',{'DOTNET_TieredCompilation':'0'}),('JitStress 2',{'DOTNET_JitStress':'2','DOTNET_TieredCompilation':'0'}),('no R2R',{'DOTNET_ReadyToRun':'0'}),('MinOpts',{'DOTNET_JITMinOpts':'1'})]
def run(x):
    b,(g,c),(l,e)=x; env=clean(); env.update(CORE_ROOT=B[b],CORE_LIBRARIES=B[b],DOTNET_DbgEnableMiniDump='0',**e); rc,o=call([J(B[b],'corerun'+X),*c],env); open(J(O,f'{"_".join(c)}.{l}.{b}.txt'.replace(' ','_')),'w',encoding='utf8').write(f'{o}\nexit {rc}\n'); return rc,o
L=[(b,p,s) for s in S for p in P for b in B]; bad=0
with ThreadPoolExecutor(A.j) as p: R=dict(zip([(b,tuple(q[1]),s[0]) for b,q,s in L],p.map(run,L)))
def table(label,ok):
    global bad
    for g in ('test','forms','random'):
        out=[]; cs=[tuple(c) for k,c in P if k==g]
        for b in B:
            res=[(c,ok(b,c)) for c in cs]; res=[(c,x) for c,x in res if x is not None]; f=[' '.join(c).replace('.dll','') for c,x in res if not x]; bad+=len(f) if b!='main' else 0
            if res: out.append(f'{b}: {len(res)-len(f)} of {len(res)} right'+(f' (wrong: {", ".join(f[:8])}{" ..." if len(f)>8 else ""})' if f else ''))
        if out: say(f'{label:13}{g:8}'+' | '.join(out))
for l,_ in S: table(l,lambda b,c: R[b,c,l]==R['fix',c,'MinOpts'] and R[b,c,l][0] in (0,100))
cg={b:next((f for f in (J(r,'crossgen2','crossgen2'+X),J(r,'crossgen2','crossgen2.dll')) if os.path.exists(f)),None) for b,r in B.items()}
if all(cg.values()):
    def pre(x):
        b,c=x; d=J(O,'pre-'+b); os.makedirs(d,exist_ok=True); e=clean(); e['DOTNET_ROOT']=os.path.abspath(A.dotnet); e['DOTNET_DbgEnableMiniDump']='0'
        m=platform.machine().lower(); arch='arm64' if m in ('arm64','aarch64') else 'x64'; t=J(d,c[0])
        if os.path.exists(t): os.remove(t)
        rc,o=call(([D] if cg[b].endswith('.dll') else [])+[cg[b],J(O,c[0]),'-o',t,'-r',J(B[b],'*.dll'),'--targetarch',arch,'-O'],e); open(t+'.log','w',encoding='utf8').write(f'{o}\nexit {rc}\n')
        if rc!=0: return rc,'crossgen2'
        e=clean(); e.update(CORE_ROOT=B[b],CORE_LIBRARIES=B[b],DOTNET_DbgEnableMiniDump='0'); return call([J(B[b],'corerun'+X),t,*c[1:]],e)
    Q=[(b,tuple(c)) for g,c in P if g!='forms' for b in B]
    with ThreadPoolExecutor(A.j) as p: C=dict(zip(Q,p.map(pre,Q)))
    table('crossgen2',lambda b,c: (C[b,c]==R['fix',c,'MinOpts']) if (b,c) in C else None)
else: say('crossgen2    not in the Core_Roots, left out')
say('no failure with the change' if not bad else f'{bad} FAIL with the change'); sys.exit(bool(bad))
