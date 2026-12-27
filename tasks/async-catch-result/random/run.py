#!/usr/bin/env python3
"""run.py [-j jobs] name=core_root ...   Random runtime async programs, on each build. Outputs are in out/.
Every program compares its results with twins that are not async; 100 = right. Exit code 0: the builds named new* and all* have no failure.
Programs w* have shapes that need other fixes too. They run only on builds named all*, which must have those fixes.
"main" should fail in mode1, mode3 and verify; if it never fails there, the programs prove nothing."""
import sys,os,re,subprocess,collections
from concurrent.futures import ThreadPoolExecutor
D=os.path.dirname(os.path.abspath(__file__)); a=sys.argv[1:]; jobs=2; WIN=os.name=='nt'
if a and a[0]=='-j': jobs=int(a[1]); a=a[2:]
assert a and all('=' in x for x in a),__doc__
B={n:os.path.abspath(r) for n,r in (x.split('=',1) for x in a)}
V={'HeapVerify':'1','GCgen0size':'0x20000'}; ONE={'InterpMode':'1'}; THREE={'InterpMode':'3'}; P={'Interpreter':'PStart'}; Q={'Interpreter':'QStart'}
# mode: settings, rounds and threads after the first single-threaded round, number of programs. split P interprets only P.dll, split Q only Q.dll, the other half is compiled
M={'default':({},2,4,6),'mode1':(ONE,2,1,6),'mode3':(THREE,1,1,6),'split P':(P,2,1,6),'split Q':(Q,2,1,6),'mode1 threads':(ONE,2,4,6),'mode3 threads':(THREE,1,4,6),'mode1 verify':({**ONE,**V},0,1,6),'mode3 verify':({**THREE,**V},0,1,4),'split P verify':({**P,**V},0,1,4),'split Q verify':({**Q,**V},0,1,4),'mode1 stress3':({**ONE,'GCStress':'3'},0,1,2)}
if os.environ.get('WITHOUT_STRESS'): del M['mode1 stress3']
F=sorted(os.listdir(D+'/programs')); J=[(s,m) for m,(e,r,t,n) in M.items() for s in [x for x in F if x[0]=='s'][:n]+[x for x in F if x[0]=='w']]
def limit():
    import resource; resource.setrlimit(resource.RLIMIT_CORE,(0,resource.getrlimit(resource.RLIMIT_CORE)[1]))
def run(j):
    b,(s,m)=j; r=B[b]; st,rounds,threads,_=M[m]; e={x:v for x,v in os.environ.items() if not x.upper().startswith(('DOTNET_','COMPLUS_'))}
    e.update(CORE_ROOT=r,CORE_LIBRARIES=r,DOTNET_DbgEnableMiniDump='0',**{'DOTNET_'+x:v for x,v in {'GCHeapHardLimit':'0x40000000',**st}.items()})
    log=f"out/{s}.{m}.{b}.txt".replace(' ','-')
    with open(log,'wb') as f:  # a file, because a process that is left over would keep a pipe open
        z=subprocess.Popen([os.path.join(r,'corerun.exe' if WIN else 'corerun'),'P.dll',str(rounds),str(threads)],env=e,cwd=f'{D}/programs/{s}',stdin=subprocess.DEVNULL,stdout=f,stderr=subprocess.STDOUT,**({} if WIN else {'preexec_fn':limit}))
        try: c=z.wait(1200)
        except subprocess.TimeoutExpired: z.kill(); z.wait(); c='timeout'
    o=open(log,encoding='utf8',errors='replace').read(); open(log,'a',encoding='utf8').write(f'\nexit {c}\n'); return c,o
os.makedirs('out',exist_ok=True); L=[(b,j) for j in J for b in B if j[0][0]=='s' or b.startswith('all')]
with ThreadPoolExecutor(jobs) as e: R=dict(zip(L,e.map(run,L)))
bad=collections.Counter(); n=collections.Counter(); hits=collections.Counter(); which=collections.defaultdict(collections.Counter)
for b,j in L:
    c,o=R[b,j]; n[b]+=1; h=re.search(r'(\d+) checks, (\d+) wrong, (\d+) hits',o); hits[b]+=int(h[3]) if h else 0
    if c!=100:
        bad[b]+=1; which[b][j[1]]+=1; w=[x.strip() for x in o.splitlines() if re.search(r'WRONG|Assert|Expression|Fatal|Unhandled|checks,',x)]; print(f"FAIL {b} | {j[0]} | {j[1]} | exit {c} | {len([x for x in w if x.startswith('WRONG')])} wrong | {' / '.join(w[:2])[:260]}")
for b in B: print(f"{b}: {bad[b]} of {n[b]} fail, by mode {dict(which[b])}; {hits[b]} results after resume, own catch and GC")
if any(which[b]['default'] for b in B): print('A failure in "default" (compiled code) is an error of the program or of the JIT.')
sys.exit(any(bad[b] for b in B if b.startswith(('new','all'))))
