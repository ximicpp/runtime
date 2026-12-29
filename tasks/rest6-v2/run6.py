#!/usr/bin/env python3
"""run6.py --dotnet DOTNET_FOLDER --tests SRC_TESTS main=CORE_ROOT all=CORE_ROOT [-j JOBS] [-o OUT]
Compiles the programs with the csc of the SDK in DOTNET_FOLDER, then runs them on two Checked builds with the interpreter: main (5e71779b0bd or 47ee60179d3) and all (= main + rest6.diff).
SRC_TESTS: src/tests of the tree with rest6.diff. Exit code 0: nothing fails on all."""
import argparse,glob,os,subprocess,sys,time
from concurrent.futures import ThreadPoolExecutor
ap=argparse.ArgumentParser(description=__doc__,formatter_class=argparse.RawDescriptionHelpFormatter); ap.add_argument('--dotnet',required=True); ap.add_argument('--tests',required=True); ap.add_argument('-j',type=int,default=3); ap.add_argument('-o',default='out'); ap.add_argument('--only',help='number, for example 92'); ap.add_argument('roots',nargs='+'); A=ap.parse_args()
H=os.path.dirname(os.path.abspath(__file__)); W=os.name=='nt'; X='.exe' if W else ''; B={n:os.path.abspath(r) for n,r in (x.split('=',1) for x in A.roots)}; O=os.path.abspath(A.o); os.makedirs(O,exist_ok=True)
D=os.path.join(os.path.abspath(A.dotnet),'dotnet'+X); csc=sorted(glob.glob(os.path.join(os.path.abspath(A.dotnet),'sdk','*','Roslyn','bincore','csc.dll')))[-1]
J=os.path.join; src={'Runtime_138648':J(A.tests,'JIT/Regression_ro_2/Runtime_138648.cs'),'Runtime_121507':J(A.tests,'JIT/Regression_ro_2/Runtime_121507.cs'),'InlineIntoFilter':J(A.tests,'JIT/opt/Inline/tests/InlineIntoFilter.cs'),**{n:J(H,'src',n+'.cs') for n in ('One','VO','NativeInt','Adv15')}}
r=B['main']; refs=[f for f in glob.glob(J(r,'*.dll')) if os.path.basename(f).startswith(('System.','xunit.','Microsoft.Win32')) and 'Private.Xml' not in f and not f.endswith('.ni.dll') and '.Native.' not in f]
rsp=J(O,'refs.rsp'); open(rsp,'w').write('\n'.join(f'-r:"{f}"' for f in refs)+'\n'); done=set()
import re,shutil
def comp(n):
    if n.startswith('Runtime_'):  # these programs don't have the test library: plain [Fact]
        t=J(O,n+'.cs'); open(t,'w',encoding='utf8').write(re.sub(r'\[ConditionalFact\([^\n]*\)\]','[Fact]',open(src[n],encoding='utf-8-sig').read())); src[n]=t
    p=subprocess.run([D,'exec',csc,'-nologo','-langversion:preview','-o+','-unsafe','-nowarn:CS0649,CS0169,CS0219,CS0162,CS0168,CS0414,CS1701,CS1702','-t:'+('library' if n in ('Runtime_138648','Runtime_121507','InlineIntoFilter') else 'exe'),'-nostdlib','-noconfig','@'+rsp,'-out:'+J(O,n+'.dll'),src[n]],stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
    assert p.returncode==0,(n,p.stdout.decode()[-1500:])
with ThreadPoolExecutor(A.j) as p: list(p.map(comp,src))
for f in refs:
    if os.path.basename(f).startswith('xunit.'): shutil.copy(f,O)
NT={'DOTNET_TieredCompilation':'0'}; T=[]
for m in '013':
    for t,n in (('Runtime_138648','92'),('Runtime_121507','120'),('InlineIntoFilter','15')):
        for e,l in (({},''),(NT,'no tiering')): T.append((n,f'One.dll {t}.dll {t}',m,e,l,300))
    T.append(('120','NativeInt.dll',m,NT,'no tiering',300))
for e,l in (({},''),(NT,'no tiering'),({**NT,'DOTNET_JitStress':'2'},'JitStress 2')): T.append(('15','Adv15.dll 200','0',e,l,900))
if A.only: T=[t for t in T if t[0]==A.only]
def run(x):
    b,(n,c,m,e,l,to)=x; env={k:v for k,v in os.environ.items() if not k.upper().startswith(('DOTNET_','COMPLUS_'))}; env.update(CORE_ROOT=B[b],CORE_LIBRARIES=B[b],DOTNET_DbgEnableMiniDump='0',DOTNET_InterpMode=m,**e)
    try: p=subprocess.run([J(B[b],'corerun'+X),*c.split()],env=env,cwd=O,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=to); rc,o=p.returncode,p.stdout.decode('utf8','replace')
    except subprocess.TimeoutExpired: rc,o='timeout',''
    ok=rc==100 or c.startswith('NativeInt') and rc==0 and o.count('no exception')==1 and o.count('IndexOutOfRangeException')==5 and o.count('OverflowException')==3
    open(J(O,f'{n}.{c}.{m}.{l}.{b}.txt'.replace(' ','_')),'w',encoding='utf8').write(f'{o}\nexit {rc}\n'); return ok,rc
L=[(b,t) for t in T for b in B]
with ThreadPoolExecutor(A.j) as p: R=dict(zip([(b,T.index(t)) for b,t in L],p.map(run,L)))
bad=0
for i,t in enumerate(T):
    v={b:('ok' if R[b,i][0] else f'FAILS ({R[b,i][1]})') for b in B}; bad+=sum(1 for b in B if b!='main' and not R[b,i][0]); print(f"{t[0]:4}{t[1]:50}InterpMode {t[2]} {t[4]:12}"+''.join(f'{b}: {v[b]:16}' for b in B))
if A.only: print('no failure with the changes' if not bad else f'{bad} FAIL with the changes'); sys.exit(bool(bad))
print('-- order of volatile copies (139), alone, 10 s per kind: "plain" > 0 shows that this machine reorders; volatile has to be 0 on "all"')
for m in '03':
    for b in B:
        ok,rc=run((b,('139','VO.dll 10',m,NT,'',300))); print(f'InterpMode {m} {b}: exit {rc} |',' | '.join(x for x in open(J(O,f'139.VO.dll_10.{m}..{b}.txt'),encoding='utf8').read().splitlines() if 'writes' in x)); bad+=b!='main' and not ok
print('no failure with the changes' if not bad else f'{bad} FAIL with the changes'); sys.exit(bool(bad))
