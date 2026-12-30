#!/usr/bin/env python3
"""official3.py [-j N] [-r REGEX] [-o OUT] --repo RUNTIME --tests TESTDIR NAME=CORE_ROOT ... -- @LIST | TEST ...
Runs tests (paths of the generated .sh/.cmd below TESTDIR) in all official settings of src/tests/Common/testenvironment.proj, and precompiled with crossgen2.
TieredCompilation=0 is the default as in the official stress runs. TEST: path below TESTDIR, without .sh/.cmd; @LIST: a file with one path per line."""
import os,re,subprocess,sys,shutil,tempfile,time,argparse
from concurrent.futures import ThreadPoolExecutor
W=os.name=='nt'; X='.cmd' if W else '.sh'; a=sys.argv[1:]; T=a[a.index('--')+1:] if '--' in a else []; a=a[:a.index('--')] if '--' in a else a
ap=argparse.ArgumentParser(); ap.add_argument('-j',type=int,default=4); ap.add_argument('-r',default='.*'); ap.add_argument('-o',default='official'); ap.add_argument('--repo',required=True); ap.add_argument('--tests',required=True); ap.add_argument('-t',type=int,default=1200); ap.add_argument('roots',nargs='+'); A=ap.parse_args(a)
B=dict(x.split('=',1) for x in A.roots); O=os.path.abspath(A.o); os.makedirs(O,exist_ok=True); proj=open(os.path.join(A.repo,'src','tests','Common','testenvironment.proj'),encoding='utf8').read(); S={}
for m in re.finditer(r'<TestEnvironment Include="([^"]+)"([^>]*?)/?>',proj):
    n,x=m.groups(); c=re.search(r'Condition="([^"]*)"',x)
    if c and "== 'true'" in c[1] and not (W and 'TargetsWindows' in c[1]): continue
    d={'TieredCompilation':'0',**dict(re.findall(r'(\w+)="([^"]*)"',re.sub(r'Condition="[^"]*"','',x)))}; S[n]={(k if k.startswith(('Running','Ilasm')) else 'DOTNET_'+k):v for k,v in d.items() if v}
S['crossgen2']={'RunCrossGen2':'1'}; S['crossgen2_notc']={'RunCrossGen2':'1','DOTNET_TieredCompilation':'0'}; S['crossgen2_interp1']={'RunCrossGen2':'1','DOTNET_TieredCompilation':'0','DOTNET_InterpMode':'1'}
for g in '348C': S[f'interp1_gcstress{g}']={'DOTNET_TieredCompilation':'0','DOTNET_InterpMode':'1','DOTNET_GCStress':g}; S[f'interp3_gcstress{g}']={'DOTNET_TieredCompilation':'0','DOTNET_InterpMode':'3','DOTNET_GCStress':g}
if not T: T=[f'{p}/{os.path.basename(p)}{X}' for p in ('JIT/interpreter/InterpreterTester','baseservices/exceptions/unittests/CollectInFilter')]+[f'JIT/Regression_ro_2/Regression_ro_2/Regression_ro_2{X}:Runtime_137662']   # PATH:NAME = one test of a merged group
T=[y.strip() for x in T for y in (open(x[1:]) if x[0]=='@' else [x]) if y.strip()]; T=[t if t.endswith(X) or ':' in t else t+X for t in T]
bad=0
def run(j):
    b,t,s=j; t,_,one=t.partition(':'); n=one or os.path.basename(t)[:-len(X)]; more=[one] if one else []; f=os.path.join(O,f'{n}.{b}.{s}.txt'); d=tempfile.mkdtemp(prefix='o3-'); w=os.path.join(d,'t'); shutil.copytree(os.path.join(A.tests,os.path.dirname(t)),w)
    e={k:v for k,v in os.environ.items() if not k.upper().startswith(('DOTNET_','COMPLUS_'))}; e.update(S[s]); e['DOTNET_DbgEnableMiniDump']='0'; e['PATH']=os.path.join(A.repo,'.dotnet')+os.pathsep+e['PATH']; q=time.time()
    with open(f,'wb') as o:
        try: r=subprocess.run((['cmd','/c',os.path.basename(t),'-coreroot',B[b],*more] if W else ['bash','./'+os.path.basename(t),'-coreroot='+B[b],*more]),cwd=w,env=e,stdin=subprocess.DEVNULL,stdout=o,stderr=subprocess.STDOUT,timeout=A.t).returncode
        except subprocess.TimeoutExpired: r='timeout'
    shutil.rmtree(d,ignore_errors=True); o=open(f,'rb').read().decode('utf8','replace'); skip='SKIPPING' in o or (n=='InterpreterTester' and 'Interpreted App returned' not in o and r==0); m=re.search(r'.*(Unhandled|Assert failure|Expression:|Expected:|Fatal error|failed|Failed test).*',o)
    if one and r in(0,100) and not skip: r='test failed' if 'Failed test: ' in o or 'Passed test: ' not in o else r   # a merged group ends with 100 even when a test fails
    return b,n,s,('skipped' if skip else 'right' if r in(0,100) else f'FAILS exit {r}: {m[0].strip()[:140] if m else ""}'),time.time()-q
J=[(b,t,s) for t in T for b in B for s in S if re.fullmatch(A.r,s)]; R={}; t0=time.time()
with ThreadPoolExecutor(A.j) as p:
    for b,n,s,r,q in p.map(run,J):
        R.setdefault((n,b),[]).append((s,r))
        if r.startswith('FAILS') and b!='main': print(f'{n} {b} {s} {q:.0f} s {r}',flush=True)
for (n,b),v in R.items(): print(f'{n:20} {b:5} right {sum(r=="right" for s,r in v):3}, skipped {sum(r=="skipped" for s,r in v):3}, fails {sum(r.startswith("FAILS") for s,r in v):3}   {"skipped in: "+" ".join(s for s,r in v if r=="skipped")[:300] if any(r=="skipped" for s,r in v) else ""}')
print(f'{len(J)} runs, {time.time()-t0:.0f} s')
