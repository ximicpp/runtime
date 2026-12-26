#!/usr/bin/env python3
"""run.py [-j jobs] name=core_root[:checked] ...   Programs for dotnet/runtime 139877 on each build, in an empty directory. Outputs are in out/.
Build names: main (no change), only* (139877 alone), new* (139877 and number 6).
Exit code 0: no failure on new*, and none on only* in the modes without the interpreter. "main" has to fail; if it doesn't, the run proves nothing."""
import sys,os,re,glob,subprocess,collections
from concurrent.futures import ThreadPoolExecutor
D=os.path.dirname(os.path.abspath(__file__)); a=sys.argv[1:]; jobs=4
if a and a[0]=='-j': jobs=int(a[1]); a=a[2:]
assert a,__doc__
B={}
for x in a: n,r=x.split('=',1); B[n]=(os.path.abspath(r[:-8] if r.endswith(':checked') else r),r.endswith(':checked'))
O={'TieredCompilation':'0','TieredPGO':'0'}; ODD=' '.join(f'M{i}' for i in range(1,12,2)); V={'HeapVerify':'1'}
# mode: settings, arguments of the random programs, rounds of the attack groups, only for Checked
M={'opt':(O,'60 4','3',0),'tier0':({'TC_CallCountThreshold':'1000','TieredPGO':'0'},'60 4','3',0),'interp1':({'InterpMode':'1','TieredPGO':'0'},'60 4','2',0),'interp3':({'InterpMode':'3','TieredPGO':'0'},'60 4','2',0),
   # every second method of a program is interpreted, the others are compiled
   'mixed':({**O,'Interpreter':ODD+' InTry InFinally Later One Inst Run Down Fin'},'60 4','3',0),
   'opt verify':({**O,**V},'20 2','2',0),'interp3 verify':({'InterpMode':'3','TieredPGO':'0',**V},'20 2','1',0),'opt stress3':({**O,'GCStress':'3'},'2 1','1',0),'interp1 stress3':({'InterpMode':'1','TieredPGO':'0','GCStress':'3'},'2 1','1',0),
   # GCStress C collects at every instruction of compiled code; it needs a Checked build and is slow
   'opt stressC':({**O,'GCStress':'C'},'1 1','1',1)}
GROUPS='kinds','tower','generic','alive','threads','machines','finally','runtime-async'; RND=[f'F{i}' for i in range(21,29)]
def run(j):
    b,p,m=j; s,ra,ro,_=M[m]; r=B[b][0]; e={k:v for k,v in os.environ.items() if not k.startswith(('DOTNET_','COMPlus_'))}
    e.update(CORE_ROOT=r,CORE_LIBRARIES=r,DOTNET_DbgEnableMiniDump='0',DOTNET_GCHeapHardLimit='0x20000000',**{'DOTNET_'+k:v for k,v in s.items()})
    argv=[p+'.dll',*ra.split()] if p in RND else ['Run.dll','CollectInFilter.dll'] if p=='CollectInFilter' else ['Adv877Ra.dll','machines',ro] if p=='runtime-async' else ['Adv877.dll',p,ro]
    try: q=subprocess.run([r+('/corerun.exe' if os.name=='nt' else '/corerun'),*argv],env=e,cwd=D+'/programs',stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=1500); c,o=q.returncode,q.stdout.decode('utf8','replace')
    except subprocess.TimeoutExpired as x: c,o='timeout',(x.stdout or b'').decode('utf8','replace')
    open(f"out/{p}.{b}.{m.replace(' ','-')}.txt",'w',encoding='utf8').write(f'{o}\nexit {c}\n'); return j,(c,o)
os.makedirs('out',exist_ok=True); J=[(b,p,m) for m in M for p in (*GROUPS,*RND,'CollectInFilter') for b in B if B[b][1] or not M[m][3]]
with ThreadPoolExecutor(jobs) as e: R=dict(e.map(run,J))
def last(o): l=[x for x in o.strip().splitlines() if x.strip()]; return l[-1].strip() if l else ''
must=0; bad=collections.Counter(); total=collections.Counter()
for j in J:
    b,p,m=j; c,o=R[j]; f=''
    if c!=100: x=re.search(r'Assert failure.*|Expression: .*|BAD .*|WRONG .*|Fatal error.*',o); f=f'exit {c} {x.group(0)[:100] if x else last(o)[:100]}'
    elif p in RND:   # the same arguments must print the same numbers in every mode and on every build; the majority is the reference
        k=collections.Counter(last(R[q][1]) for q in J if q[1]==p and M[q[2]][1]==M[m][1] and R[q][0]==100); w=k.most_common(1)[0][0]
        if last(o)!=w: f=f'prints {last(o)[:60]}, most runs print {w[:60]}'
    total[b]+=1
    if f: must+=b.startswith('new') or b.startswith('only') and m.startswith(('opt','tier0')); bad[b]+=1; print(f'FAIL {b} | {p} | {m} | {f}')
for b in B: print(f'{b}: {bad[b]} of {total[b]} fail')
sys.exit(bool(must))
