#!/usr/bin/env python3
"""run.py [-j JOBS] [-r REPEATS] [-o OUT] --tests FOLDER [--only REGEX] main=CORE_ROOT all=CORE_ROOT
The new tests of line B on two Checked builds with the interpreter: "main" and "all" (= main with all fixes).
FOLDER: managed/ next to this file, or the test output of the repo (every NAME.dll is searched below it).
Exit code 0: nothing fails on "all". The table says for each test where main fails; "PROVES NOTHING" = main passes too."""
import argparse,os,re,subprocess,sys,time,pathlib
from concurrent.futures import ThreadPoolExecutor
W=os.name=='nt'; MAC=sys.platform=='darwin'
ap=argparse.ArgumentParser(description=__doc__,formatter_class=argparse.RawDescriptionHelpFormatter); ap.add_argument('-j',type=int,default=4); ap.add_argument('-r',type=int,default=3); ap.add_argument('-o',default='out'); ap.add_argument('--tests',default=os.path.join(os.path.dirname(os.path.abspath(__file__)),'managed')); ap.add_argument('--only',default='.*'); ap.add_argument('roots',nargs='+'); A=ap.parse_args()
B=dict(x.split('=',1) for x in A.roots); B={n:os.path.abspath(r) for n,r in B.items()}; O=os.path.abspath(A.o); os.makedirs(O,exist_ok=True)
I=lambda p:{'Interpreter':p}
# number, dll, arguments, settings, InterpModes, "so" = has to end with the message of a stack overflow, limit in seconds
T=[('44','gc-after-catch','',{},'013','',300),('60','throw-after-suspend','',I('InterpretedSuspendAndThrow'),'013','',300),('2','stackoverflow','delegate',{},'013','so',300),
 ('5','Runtime_137664','',{},'013','',300),('78','DelegateTargetLifetime','',I('DelegateTargetLifetime:*'),'013','',300),('16','CollectAfterCatch','',{},'013','',600),
 ('11','ExceptionsFromCalls','',I('ExceptionsFromCalls:*'),'013','',300),('20','gc-while-suspending','',{'GCStress':'3'},'013','',900),
 ('31','OpenVirtualDelegateGC','',I('CallTarget'),'013','',300)]
if W: T+=[('138','MF',k,I(p),'0','',300) for k in ('stub','direct') for p in ('MFN:*','MF:*')]+[('138','MF',k,{},'013','',300) for k in ('stub','direct')]
if MAC: T+=[('138','SW',k,I(p),'0','',300) for k in ('ref','out','last','stack','direct') for p in ('SWN:*','SW:*')]+[('138','SW',k,{},'013','',300) for k in ('ref','out','last','stack','direct')]
found={}
for p in pathlib.Path(A.tests).rglob('*.dll'): found.setdefault(p.stem,p)
def run(j):
    b,(no,d,a,x,m,kind,limit),mode,i=j; e={k:v for k,v in os.environ.items() if not k.upper().startswith(('DOTNET_','COMPLUS_'))}; r=B[b]
    e.update({'CORE_ROOT':r,'CORE_LIBRARIES':r,'DOTNET_DbgEnableMiniDump':'0',**{'DOTNET_'+k:v for k,v in x.items()}}); 
    if mode!='0': e['DOTNET_InterpMode']=mode
    if MAC: e['DYLD_LIBRARY_PATH']=str(found[d].parent)
    q=time.time(); f=os.path.join(O,re.sub(r'[^\w.-]','_',f"{no}.{d}.{a}.{x.get('Interpreter','')}.i{mode}.{i}.{b}")+'.txt')
    with open(f,'wb') as o:
        try: c=subprocess.run([os.path.join(r,'corerun.exe' if W else 'corerun'),str(found[d]),*a.split()],env=e,stdin=subprocess.DEVNULL,stdout=o,stderr=subprocess.STDOUT,timeout=limit,cwd=found[d].parent).returncode
        except subprocess.TimeoutExpired: c='timeout'
    t=open(f,'rb').read().decode('utf8','replace'); y=re.search(r'(Assert failure|Expression:|WRONG|Unhandled|Fatal error|Unresolved|DllNotFound).*',t)
    ok=c==100 if kind!='so' else 'tack overflow' in t and 'DelegateTest()' in t
    return j,ok,f"exit {c} {y.group(0)[:100] if y else ''}",time.time()-q
missing=[t[1] for t in T if t[1] not in found]
if missing: print('NOT FOUND, not run:',', '.join(sorted(set(missing))))
J=[(b,t,m,i) for t in T if t[1] in found and re.search(A.only,t[0]+' '+t[1]) for m in t[4] for i in range(A.r) for b in B]; R={}; s=time.time(); bad=0
with ThreadPoolExecutor(A.j) as p:
    for j,ok,why,q in p.map(run,J): R.setdefault((T.index(j[1]),j[2]),{}).setdefault(j[0],[]).append((ok,why))
print(f"{'':4}{'test':40}{'setting':36}"+''.join(f'{b:>8}' for b in B))
for (n,m),v in sorted(R.items()):
    t=T[n]; k={b:sum(not ok for ok,_ in l) for b,l in v.items()}; w=[b for b in B if b!='main' and k[b]]; bad+=len(w)
    print(f"{t[0]:4}{(t[1]+' '+t[2]):40}{('InterpMode='+m+' '+(('Interpreter='+t[3]['Interpreter']) if 'Interpreter' in t[3] else '')):36}"+''.join(f'{k[b]:>4}/{len(v[b]):<3}' for b in B)+('' if k.get('main') else '  main passes'))
    for b in w: print('      FAILS on',b+':',next(why for ok,why in v[b] if not ok))
for no in sorted({T[n][0] for n,_ in R},key=int):
    if not any(not ok for (n,_),v in R.items() if T[n][0]==no for ok,_ in v.get('main',[])): print(f'number {no}: main never fails here, PROVES NOTHING on this machine')
print(f'{len(J)} runs in {time.time()-s:.0f} s; numbers are failed/all runs.',f'{bad} settings FAIL with the fixes' if bad else 'no failure with the fixes'); sys.exit(bool(bad))
