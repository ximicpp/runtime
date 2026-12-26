#!/usr/bin/env python3
"""run.py [-j jobs] main=<Core_Root> new=<Core_Root>: 60, random callers of async methods that fail after they were suspended. Run it in an empty directory.
new must be right everywhere, main must be wrong when only Q (the callee) is interpreted. Last line RESULT, exit code 0 if both are true."""
import glob,os,re,subprocess,sys
from concurrent.futures import ThreadPoolExecutor
a=sys.argv[1:]; jobs=os.cpu_count() or 4
if a and a[0]=='-j': jobs=int(a[1]); a=a[2:]
B={k:os.path.abspath(v) for k,v in (x.split('=',1) for x in a)}; assert {'main','new'}==set(B),__doc__
D=os.path.dirname(os.path.abspath(__file__))+'/programs'; EXE='corerun.exe' if os.name=='nt' else 'corerun'; P=sorted(glob.glob(D+'/*/P.dll')); os.makedirs('out')
Q={'Interpreter':'Q:*'}; S={'GCgen0size':'0x20000','HeapVerify':'1'}
M={'compiled':{},'callee':Q,'callee-optimized':{**Q,'TieredCompilation':'0'},'callee-minopts':{**Q,'JITMinOpts':'1'},'caller':{'Interpreter':'P:*'},'i1':{'InterpMode':'1'},'i3':{'InterpMode':'3'},'callee-verify':{**Q,**S},'i1-verify':{'InterpMode':'1',**S},'callee-stress3':{**Q,'GCStress':'3','TieredPGO':'0'}}
def one(j):
    b,p,m=j; n=os.path.basename(os.path.dirname(p)); f=f'out/{b}-{n}-{m}.txt'; e={k:v for k,v in os.environ.items() if not k.upper().startswith(('DOTNET_','COMPLUS_'))}
    e.update(CORE_ROOT=B[b],CORE_LIBRARIES=B[b],DOTNET_DbgEnableMiniDump='0',DOTNET_GCHeapHardLimit='0x40000000',**{'DOTNET_'+k:v for k,v in M[m].items()})
    with open(f,'wb') as o:
        try: c=subprocess.run([f'{B[b]}/{EXE}',p,'2' if 'stress' in m else '10' if 'verify' in m else '60'],stdout=o,stderr=subprocess.STDOUT,env=e,timeout=1500).returncode
        except subprocess.TimeoutExpired: c='timeout'
    t=open(f,errors='replace').read(); w=re.search(r'\d+ methods, (\d+) wrong',t); return j,c,w[1]+' wrong' if w else (re.findall(r'Assert.*|Fatal.*|Unhandled.*',t) or ['no result'])[0][:150]
J=[(b,p,m) for b in B for p in P for m in M if b=='new' or 'stress' not in m]; bad=0; seen=set()
with ThreadPoolExecutor(jobs) as ex:
    for (b,p,m),c,t in ex.map(one,J):
        ok=c==100; print('ok  ' if ok else 'FAIL',b,os.path.basename(os.path.dirname(p)),m,'exit',c,t,flush=True); bad+=not ok and (b=='new' or m in('compiled','caller'))
        if b=='main' and not ok and m.startswith('callee'): seen.add(m)
print('RESULT:','new is right everywhere' if not bad else f'{bad} failures on new or in compiled code','| main is wrong with '+', '.join(sorted(seen)) if seen else '| main is right, this run proves nothing'); sys.exit(bool(bad) or not seen)
