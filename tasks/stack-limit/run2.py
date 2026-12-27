#!/usr/bin/env python3
"""run2.py: run.py with only the programs of number 2, resumable, 300 s limit for the stack overflow runs
run.py [-j jobs] name=core_root[:checked] ...   Programs for numbers 1, 2, 3, 5, 18 and 43 on each build, in an empty directory. Outputs are in out/.
Exit code 0: the builds named new* have no failure. "main" should fail in some runs; a program that never fails there proves nothing by itself.
"""
import sys,os,re,subprocess,collections
from concurrent.futures import ThreadPoolExecutor
D=os.path.dirname(os.path.abspath(__file__)); a=sys.argv[1:]; jobs=4; WIN=os.name=='nt'
if a and a[0]=='-j': jobs=int(a[1]); a=a[2:]
assert a and all('=' in x for x in a),__doc__
C={x.split('=',1)[0] for x in a if x.endswith(':checked')}
B={n:os.path.abspath(r[:-8] if r.endswith(':checked') else r) for n,r in (x.split('=',1) for x in a)}
M={'default':{},'mode1':{'InterpMode':'1'},'mode3':{'InterpMode':'3'}}
for m in ('mode1','mode3'): M[m+' verify']={**M[m],'HeapVerify':'1','GCgen0size':'0x20000'}; M[m+' stress3']={**M[m],'GCStress':'3'}
J=[]  # program, arguments, mode, kind: exit (100 = right), over (a stack overflow with a trace)
for g,n,modes in (('localloc','3','mode1,mode3,mode1 verify,mode3 verify'),('sync','3','default,mode1,mode3,mode1 verify,mode3 verify'),('sync','1','mode1 stress3,mode3 stress3'),('syncil','1','default,mode1,mode3,mode1 verify,mode3 verify,mode1 stress3'),('syncthreads','2','default,mode1,mode3'),('field','1','default,mode1,mode3,mode1 verify'),('fieldctor','1','default,mode1,mode3'),('thrownull','3','default,mode1,mode3,mode1 verify,mode3 verify'),('thrownull','1','mode1 stress3,mode3 stress3')):
    J+=[('AdvI',f'{g} {n}',m,'exit') for m in modes.split(',')]
J+=[('AdvI','negative 1',m,'exit') for m in ('mode1','mode3')]
SMALL={'huge':20,'hugelib':10,'midlib':200,'resume':2000,'filter':100}
for p,shapes in (('So2','static instance frame open two lambda huge hugelib midlib lib multi eh filter dynamic sync chain'),('So2Ra','sync chain')):
    for s in shapes.split():
        for t in ('main','thread'): J+=[(p,f'{s} {t}',m,'over') for m in ('default','mode1','mode3')]
for p,shapes in (('So2','static instance frame open two lambda huge hugelib midlib lib multi eh filter dynamic sync chain resume'),('So2Ra','sync chain resume')):
    for s in shapes.split(): J+=[(p,f'{s} thread {SMALL.get(s,500)}',m,'exit') for m in ('default','mode1','mode3','mode1 verify','mode3 verify')]
J+=[('So2',f'tail {t}',m,'exit') for t in ('main','thread') for m in ('mode1','mode3')]
if not WIN: J+=[('Fd43',f'none {t}',m,'over') for t in ('main','thread') for m in ('default','mode1')]+[('Fd43',f'so {t}',m,'over') for t in ('main','thread') for m in ('default','mode1')]
J=[x for x in J if x[0] in ('So2','So2Ra')]
def limit():
    import resource; h=resource.getrlimit(resource.RLIMIT_NOFILE)[1]; resource.setrlimit(resource.RLIMIT_NOFILE,(256,h)); resource.setrlimit(resource.RLIMIT_CORE,(0,resource.getrlimit(resource.RLIMIT_CORE)[1]))
def run(j):
    b,(p,q,m,k)=j; f=f"out/{p}.{q}.{m}.{k}.{b}.txt".replace(' ','-')
    if os.path.exists(f):
        o=open(f,encoding='utf8').read(); g=re.search(r'\nexit (\S+)\n$',o)
        if g: return j,(g[1] if g[1]=='timeout' else int(g[1]),o[:g.start()])
    e={x:v for x,v in os.environ.items() if not x.startswith(('DOTNET_','COMPlus_'))}; r=B[b]
    e.update(CORE_ROOT=r,CORE_LIBRARIES=r,DOTNET_DbgEnableMiniDump='0',**{'DOTNET_'+x:v for x,v in {'GCHeapHardLimit':'0x20000000',**M[m]}.items()})
    try: z=subprocess.run([os.path.join(r,'corerun.exe' if WIN else 'corerun'),p+'.dll',*q.split()],env=e,cwd=D+'/programs',stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=300 if k=='over' else 900,**({} if WIN else {'preexec_fn':limit})); c,o=z.returncode,z.stdout.decode('utf8','replace')
    except subprocess.TimeoutExpired as t: c,o='timeout',(t.stdout or b'').decode('utf8','replace')
    open(f"out/{p}.{q}.{m}.{k}.{b}.txt".replace(' ','-'),'w',encoding='utf8').write(f'{o}\nexit {c}\n'); return j,(c,o)
os.makedirs('out',exist_ok=True); L=[(b,j) for j in range(len(J)) for b in B]
with ThreadPoolExecutor(jobs) as e: R={(b,i):v for (b,i),(j,v) in zip(L,e.map(run,[(b,J[i]) for b,i in L]))}
lines=lambda o: [x.strip() for x in o.splitlines() if x.strip()]
def why(b,i):  # '' = right
    p,q,m,k=J[i]; c,o=R[b,i]; ls=lines(o); y=re.search(r'Assert failure.*|Expression: .*|WRONG.*|Fatal error.*|Unhandled.*',o); text=f'exit {c} '+(y.group(0) if y else (ls or [''])[-1])[:150]
    if k=='over' or p=='Fd43':
        if c in (0,100,101,'timeout') or 'Stack overflow' not in o: return text
        if y: return text
        return '' if re.search(r'^\s*at (So2|Fd43|Lib|DynamicClass|Vt)\b',o,re.M) else f'exit {c}, "Stack overflow" without a stack trace'
    if c==100: d=[]
    elif c==101 and any(x.startswith('WRONG') for x in ls):
        # lines that the compiled run on the same build has too are an error of the program
        same=[n for n,x in enumerate(J) if x[0]==p and x[1].split()[0]==q.split()[0] and x[2]=='default']; known=set(lines(R[b,same[0]][1])) if same and m!='default' else set(); d=[x for x in ls if x.startswith('WRONG') and x not in known]
        if d: return f'{len(d)} wrong: {d[0][:150]}'
        if m!='default': return ''
    else: return text
    if q.startswith('fieldctor') and m!='default':
        w=[x for x in lines(R[b,next(n for n,x in enumerate(J) if x[1]==q and x[2]=='default')][1]) if x.startswith('static')]; g=[x for x in ls if x.startswith('static')]
        if w!=g: return f'{g}, compiled {w}'
    return ''
bad=collections.Counter(); total=collections.Counter(); hit=collections.defaultdict(set)
for b,i in L:
    p,q,m,k=J[i]; f=why(b,i); total[b]+=1
    if f: bad[b]+=1; hit[b].add(p+' '+q); print(f'FAIL {b} | {p} {q} | {m} | {f}')
for b in B: print(f'{b}: {bad[b]} of {total[b]} fail')
if 'main' in B: print('never fail on main, so they prove nothing:',', '.join(sorted({J[i][0]+' '+J[i][1] for _,i in L}-hit['main'])))
sys.exit(any(bad[b] for b in B if b.startswith('new')))
