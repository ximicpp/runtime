#!/usr/bin/env python3
"""gate.py <new root> [base root] [quick|full] [group,...] [jobs]
The crash set: runs the same cases on two builds and lists every case where the new one is worse. Exit code 0: nothing is worse.
Default base: main (rsm-base-Checked). Groups: rand gc nasty so flt race load osr mcj r2r types ovd events. A case that is worse runs 4 more times on both builds.
Results of the base are kept in cache/, so later runs only need the new build. `gate.py list` prints the cases."""
import sys,os,subprocess,time,hashlib,re,collections,json,signal,glob,threading
from concurrent.futures import ThreadPoolExecutor
sys.path.insert(0,os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); import lim
D=os.path.dirname(os.path.abspath(__file__)); X=os.path.dirname(D); W=os.path.dirname(X); L='/tmp/timing.lock'
RUN='corerun.exe' if lim.WIN else 'corerun'
a=sys.argv[1:]; LIST=a[:1]==['list']; mode=next((x for x in a if x in('quick','full')),'quick'); roots=[os.path.realpath(x) for x in a if os.path.isdir(x) and os.path.exists(x+'/'+RUN)]
new=roots[0] if roots else None; base=roots[1] if len(roots)>1 else os.path.realpath(os.environ.get('GATE_BASE',X+'/mcj/rt/base')); jobs=next((int(x) for x in a if x.isdigit()),3)
Q=mode=='quick'
T=dict(TieredCompilation_BackgroundWorkerTimeoutMs='0',TC_BackgroundWorkerTimeoutMs='0',TC_CallCountThreshold='2',TC_CallCountingDelayMs='0',TC_OnStackReplacement_InitialCounter='1',OSR_HitLimit='1',TieredPGO='0')
S=dict(GCgen0size='0x20000',HeapVerify='1'); I1=dict(InterpMode='1'); I3=dict(InterpMode='3'); OPT=dict(TieredCompilation='0'); MCJ=dict(MultiCoreJitProfile='p.mcj',MultiCoreJitProfileWriteDelay='1',MultiCoreJitMinNumCpus='1')
G=collections.OrderedDict()
def add(g,name,argv,env,cfg='',limit=240,want=None): G.setdefault(g,[]).append(dict(g=g,name=name,argv=[str(x) for x in argv],env=env,cfg=cfg,limit=limit,want=want))
def files(p): return sorted(glob.glob(f'{W}/{p}'),key=lambda f:(len(f),f))
def pick(l,q): return l[::max(1,len(l)//q)][:q] if Q else l
C=dict(opt=OPT,tier=T,tiergc={**T,**S},i1=I1,i3=I3,i1gc={**I1,**S},i3gc={**I3,**S},mcj=MCJ)
# random and written programs: exceptions, IL, C#, tail calls, locks, regression tests
progs=[(f,'1') for f in pick(files('ilfz/*.dll'),8)]+[(f,) for f in pick(files('fz/*.dll'),6)]+[(f,'11','3') for f in pick(files('fz44/*.dll'),6)+pick(files('fz45/*.dll'),6)]
own=[(X+'/own/bin/Run.dll',f+'.dll') for f in 'CollectAfterCatch CollectInFilter ThrowNullFromCompiledCode Runtime_137662 Runtime_137664 Runtime_137666 InlineIntoFilter CollectibleAssemblies SteadyNewMethods'.split()]+[(X+f'/own/bin/{f}.dll',) for f in 'BasicTestWithMcj McjCollectibleAssembly McjInMemoryAssembly McjLoadContexts'.split()]
eh=[(W+'/eh/Eh.dll','3'),(W+'/eh/Tl.dll',),(W+'/eh/Lk.dll',),(W+'/eh/Sib.dll',)]; ARG={'B':['4','5','12'],'D':['0','5'],'E':['0','2','3'],'E2':['0','2'],'E3':['0','2'],'G':['lines','x 40'],'H':['60'],'T':['0'],'V':['0'],'Ab':['0']}; cs=[(f,*x.split()) for f in files('cases/?.dll')+files('cases/E?.dll') for x in ARG.get(os.path.basename(f)[:-4],[''])]; u=[(W+'/cases/u/U.dll',)+tuple(x.split()) for x in ('cyc','alc 40 200','alcmt 8','sync','async')]
def nm(p): return ('45_' if '/fz45/' in p[0].replace(os.sep,'/') else '')+os.path.basename(p[0])[:-4]+'-'.join(['']+[x for x in p[1:]][:2])
for c in ('opt tier i1 i3' if Q else 'opt tier tiergc i1 i3 i1gc i3gc mcj').split():
    for p in progs+own+eh+(pick(cs,14))+u:
        if 'CollectibleAssemblies.dll' in p and c in('opt','i1','i3','i1gc','i3gc'): continue  # waits for tiering, which these settings turn off or delay
        add('rand',nm(p),p,C[c],c)
add('rand','Interpreter',(X+'/own/bin/Interpreter.dll',),dict(Interpreter='RunInterpreterTests'),'tests')  # needs this setting, fails without it
# GC at every allocation or instruction
for c,e in (('gcs',dict(GCStress='3')),('i1s',{**I1,'GCStress':'3'}),('i3s',{**I3,'GCStress':'3'}),('i1C',{**I1,'GCStress':'C'}),('tierC',{**T,'GCStress':'C'})):
    if Q and c in('i1C','tierC'): continue
    for p in own+eh[1:]+([] if Q else progs[:6]): add('gc',nm(p),p,e,c,600)
# exceptions in exceptions, deep stacks, stack overflow at many places
SC=[('nest','60'),('nest','900'),('sib','1000'),('deep','25'),('deep','120'),('null',),('async','3000'),('sync',),('alloc','200')]+[(x,k) for x in ('so','socatch','sofilter','sofinally','soalloc','sothrow','sobig') for k in (('1',) if Q else ('1','4','200'))]
for c in ('opt i1 i3' if Q else 'opt tier i1 i3 i1gc').split():
    for s in SC: add('nasty','-'.join(s),(X+'/nasty/Nasty.dll',)+s,C[c],c,150,'so' if s[0].startswith('so') else None)
for k in 'plain catch filter finally throw deep deepthrow alloc rt refl large nat gen cctor'.split():
    for z in ('0','1048576'):
        for pad in range(0,16640,4160 if Q else 832): add('so',f'{k}-{z}',(X+'/lto/Sod.dll',k,pad,z),{},f'pad{pad}',120,'so')
for k in 'plain dstatic dfat dmulti dvirt dinst dclosed iface gvm ptr ctor throw rt refl catch'.split():
    for c,e in (('i1',I1),('i3',I3)): add('nasty','sod-'+k,(X+'/lto/Sod.dll',k,0,'0'),e,c,120,'so'); add('nasty','sod1M-'+k,(X+'/lto/Sod.dll',k,64,'1048576'),e,c,120,'so')
# a native function that calls itself (one) or another one (two) until the stack ends, called by P/Invoke. "one" hangs on main (PAL_VirtualUnwind stops when a return address repeats), candidate 38
if lim.MAC:
    for k in ('one','two'): add('so','Rec-'+k,(X+'/recn/Rec.dll',k),{},'def',30,'so')
# exceptions in the last frames of 1 MB + k * 16 KB of stack: every k is another distance to the end of the stack, 925 are all of them
for k in 'catch finally filter'.split():
    for i in range(0,925,37 if Q else 5): add('depth',k,(X+'/depth/So.dll',k,(1<<20)+i*16384),{},f'k{i}',60,'so')
for f in sorted(glob.glob(X+'/flt/F*.dll')):
    for c,e,n in (('opt',OPT,'60 4'),('tier',{},'60 4'),('i1',I1,'60 4'),('i3',I3,'60 4'),('verify',{**OPT,**S},'20 2'),('gcs',{**OPT,'GCStress':'3'},'2 1'),('i1gcs',{**I1,'GCStress':'3'},'2 1')): add('flt',os.path.basename(f)[:-4],(f,*n.split()),e,c,600)
# first calls by many threads
for c,e in (('i1C',{**I1,'GCStress':'C'}),('i3C',{**I3,'GCStress':'C'}),('jitC',dict(GCStress='C')),('i1',I1),('i3',I3)): add('race','Race',(X+'/race/Race.dll','8','3' if Q else '6'),e,c,280)
# load and unload with calls, events, exceptions; background jobs that finish during it
for c,e in (('def',{}),('tier',T),('delay',dict(TC_CallCountingDelayMs='1',TC_CallCountThreshold='4',TC_BackgroundWorkerTimeoutMs='1')),('verify',{**T,**S}),('del',{**T,'TC_DeleteCallCountingStubsAfter':'1'}),('i1',{**T,**I1}),('low',{**T,'GCHeapHardLimit':'0x1800000'})):
    for s in range(1,3 if Q else 9): add('load',f'Plug{s}',(X+'/plug/bin/Plug.dll',s,6000),e,c,200)
B=dict(OSR_BackgroundCompilation='1',TC_OnStackReplacement_InitialCounter='1',OSR_HitLimit='1')
for c,e,f in (('fast',{**B,'TC_CallCountingDelayMs':'1','TC_BackgroundWorkerTimeoutMs':'1'},'gm'),('exit',{**B,'TC_CallCountingDelayMs':'1'},'ge'),('low',{**B,'GCHeapHardLimit':'0x1400000'},'gm'),('verify',{**B,**S},'gm')):
    for s in range(1,3 if Q else 9): add('osr',f'Osr{s}',(X+'/osr/Osr.dll',s,6000,f),e,c,200)
# multi-core JIT: record, then play back twice in the same folder
for ctx in 'dc':
    for load in 'mp':
        for when in 'bhr':
            for f in pick(files('fz44/*.dll'),2 if Q else 6): add('mcj',f'{ctx}{load}{when}-{os.path.basename(f)[:-4]}',(X+'/mcr/Mcr.dll','p.prof',ctx,load,when,X+'/mcj/bin2/libs',f,'11','3'),dict(MultiCoreJitProfileWriteDelay='1',MultiCoreJitMinNumCpus='1',TieredPGO='0'),'x3',240)
# precompiled programs with and without the interpreter
for c,e in (('r2r',{}),('r2r-i1',I1),('r2r-i3',I3),('r2r-tier',{k:v for k,v in T.items()}),('r2r-i1gc',{**I1,**S})):
    for f in pick(sorted(glob.glob(D+'/r2r/*/*.dll')),8): k=f.split('/')[-2]; add('r2r',k+'-'+os.path.basename(f)[:-4],(f,)+(('11','3') if k[:2]=='fz' else tuple(ARG.get(os.path.basename(f)[:-4],[''])[0].split()) if k=='cases' else ()),e,c)
# type loading, fields, generics, delegates, local memory, evaluation stack types
for m in (OPT,I1,I3):
    c='i'+m['InterpMode'] if 'InterpMode' in m else 'jit'
    for s in range(1,2 if Q else 4): add('types',f'Fld{s}',(X+'/fld/Fld.dll',s),m,c); c!='jit' and add('types',f'Loc{s}',(X+'/loc/Loc.dll',s,40),m,c)
    add('types','Dup2',(X+'/dup/Dup2.dll',),m,c); add('types','TlMem',(W+'/tl47/DelegTail.dll',),m,c)
for f in sorted(glob.glob(X+'/ovd/O*.dll')):
    for k in ('free','gc','gcin','ex','race 8','exgc','catch','tail','lowmem'):
        for c,e in (('jit',{}),('i1',{'Interpreter':'C0'}),('i3',I3)): add('ovd',os.path.basename(f)[:-4]+'-'+k.replace(' ','-'),(f,)+tuple(k.split()),{**e,'GCHeapHardLimit':'0x4000000'} if k=='lowmem' else e,c)
EV=dict(EnableEventPipe='1',EventPipeConfig='Microsoft-Windows-DotNETRuntime:0x1000000018:5',EventPipeOutputPath='x.nettrace',EventPipeCircularMB='16')
add('events','Rundown',(X+'/rundown/Program.dll','10'),{},'def',120); add('events','Plug',(X+'/plug/bin/Plug.dll','1','6000'),{**T,**EV},'tier',200)
for p in own[:3]+eh[1:]: add('events',nm(p),p,EV,'def')
sel=[x for x in a if x not in('quick','full','list') and not x.isdigit() and not os.path.exists(x+'/'+RUN)]; sel=sel[0].split(',') if sel else list(G)
if LIST:
    for g,l in G.items(): print(g,len(l),'cases:',' '.join(sorted({x['name'] for x in l}))[:150])
    print('cases:',sum(map(len,G.values()))); sys.exit()
if 'files' in a:
    for f in sorted({x for l in G.values() for c in l for x in c['argv'] if os.path.isabs(x)}|{W+'/ilfz/Hlp.dll',W+'/ilfz/Bad.dll'}): print(f)
    sys.exit()
miss=[x for l in G.values() for c in l for x in c['argv'] if os.path.isabs(x) and not os.path.exists(x)]+[x for x in(W+'/ilfz/Hlp.dll',W+'/ilfz/Bad.dll') if not os.path.exists(x)]; assert not miss,f'files are missing: {miss[:5]}'
assert new,'which build?'; assert all(g in G for g in sel),f'unknown group in {sel}'
def ident(r): h=hashlib.md5(); [h.update(open(f'{r}/{f}','rb').read()) for f in('libcoreclr.dylib','libclrjit.dylib','System.Private.CoreLib.dll','libclrinterpreter.dylib','libcoreclr.so','libclrjit.so','libclrinterpreter.so','coreclr.dll','clrjit.dll','clrinterpreter.dll') if os.path.exists(f'{r}/{f}')]; return h.hexdigest()[:12]
bid,nid=ident(base),ident(new); os.makedirs(D+'/cache',exist_ok=True); cf=f'{D}/cache/{bid}.json'; cache=json.load(open(cf)) if os.path.exists(cf) else {}; lock=threading.Lock(); fresh={}
def save():
    old=json.load(open(cf)) if os.path.exists(cf) else {}; old.update(fresh); json.dump(old,open(cf+'.tmp','w'),indent=0); os.replace(cf+'.tmp',cf)
def once(root,c,d):
    os.makedirs(d,exist_ok=True); [os.remove(d+'/'+f) for f in os.listdir(d)]; res=None
    env={k:v for k,v in os.environ.items() if not k.startswith('DOTNET_')}; env.update(CORE_ROOT=root,CORE_LIBRARIES=root,DOTNET_DbgEnableMiniDump='0',DOTNET_GCHeapHardLimit='0x30000000'); env.update({'DOTNET_'+k:v for k,v in c['env'].items()})
    if c['want']!='so' and lim.MAC and os.path.exists(X+'/sig.dylib'): env['DYLD_INSERT_LIBRARIES']=X+'/sig.dylib'
    for i in range(3 if c['cfg']=='x3' else 1):
        while lim.busy(): time.sleep(3)
        with open(d+'/out.txt','wb') as o:
            q=subprocess.Popen([root+'/'+RUN,*c['argv']],stdout=o,stderr=subprocess.STDOUT,env=env,cwd=d,preexec_fn=lim.low(8)); used=0; t=time.time()
            while q.poll() is None:
                if used+time.time()-t>c['limit']: q.kill(); q.wait(); return ('hang after the message (issue 110173)' if c['want']=='so' and b'occurred on the same thread again' in open(d+'/out.txt','rb').read() else 'timeout'),''
                if lim.footprint(q.pid)>lim.MAX: q.kill(); q.wait(); return 'memory over 4 GB',''
                if lim.busy():
                    used+=time.time()-t; q.send_signal(signal.SIGSTOP)
                    while lim.busy(): time.sleep(3)
                    q.send_signal(signal.SIGCONT); t=time.time()
                time.sleep(.05)
        b=open(d+'/out.txt','rb').read().decode('utf8','replace'); r=q.returncode
        if c['want']=='so': return ('message' if 'Stack overflow' in b else 'finished' if r==100 else f'silent {r}' if not b.strip() else f'exit {r}'),''
        m=re.search(r'Expression: (.*)\n\s*Location:\s*(\S+)',b); j=re.search(r"Assertion failed '(.*?)'",b); e=re.split(r'^-- thread',b,flags=re.M)[0]; e=e[max([x.start() for x in re.finditer(r'^0   ',e,re.M)]+[0]):]; s=re.findall(r'^\d+\s+\S+\s+0x\S+ (\S+) \+ ',e,re.M)
        res=(('assert '+m[1][:90]+' '+os.path.basename(m[2])) if m else 'JIT assert '+j[1][:90] if j else f'crash {r} '+' '.join(x[:40] for x in s[1:4]) if r<0 or r>=0x80000000 or r in(77,132,133,134,138,139) else f'exit {r}',hashlib.md5(re.sub(r'0x[0-9a-fA-F]+|\d+(\.\d+)? ?ms|p\.prof|(?m:(?<=: )-?\d+$)' if c['name']=='TlMem' else r'0x[0-9a-fA-F]+|\d+(\.\d+)? ?ms|p\.prof','',b.replace('\r','')).encode()).hexdigest()[:8])
        if not res[0].startswith('exit'): open(d+'.crash.txt','w').write(b); break  # repeats overwrite out.txt
    return res
OK=lambda r: r[0] in('message','finished') or r[0].startswith('exit')
def rank(c,r):
    # A stack overflow without a message depends on the exact depth, on main too. One such case says nothing, so they are only counted.
    # The same for the known hang of dotnet/runtime issue 110173 (Unix: second overflow on the same thread after the message). Any other process that doesn't end is always worse.
    if c['want']=='so': return 0 if r[0] in('message','finished') else 2 if r[0]=='timeout' or r[0].startswith('memory') else 1
    return 0 if r[0] in('exit 100','exit 0') else 1 if r[0].startswith('exit') else 2
RANDOM={'race','load','osr','events'}
def key(c): return ' '.join((c['g'],c['name'],c['cfg'],str(c['env'].get('GCHeapHardLimit','')),mode if c['g'] in RANDOM else ''))+' '+' '.join(os.path.basename(x) for x in c['argv'][1:])+' '+hashlib.md5(json.dumps(c['env'],sort_keys=True).encode()).hexdigest()[:6]
def one(c):
    k=key(c); d=f"{D}/out/{c['g']}/{c['name']}/{c['cfg']}"
    with lock: b=cache.get(k)
    if b is None:
        b=once(base,c,d+'/base')
        with lock: cache[k]=b; fresh[k]=b; len(fresh)%10 or save()
    n=once(new,c,d+'/new'); w=''
    if c['want']=='so' and rank(c,n)<2 and rank(c,b)<2: w='silent new' if rank(c,n)>rank(c,b) else 'silent base' if rank(c,n)<rank(c,b) else 'silent both' if rank(c,n) else ''
    elif rank(c,n)>rank(c,b): w='WORSE'
    elif rank(c,n)<rank(c,b): w='better'
    elif rank(c,n)==2: w='both bad'
    elif c['g'] not in RANDOM and c['want']!='so' and (n[1]!=b[1] or n[0]!=b[0]): w='OUTPUT'
    if w=='silent new' and 'Sod.dll' in c['argv'][0]:
        z=[sum(rank(c,once(r,{**c,'argv':[*c['argv'][:2],str(q),*c['argv'][3:]]},d+f'/{x}{q}'))==0 for q in range(0,16640,1387)) for x,r in(('base',base),('new',new))]; n=(n[0]+f' | 12 depths: message on base {z[0]}, new {z[1]}',n[1])
        if z[1]+3<z[0]: w='WORSE'; V[c['g'],c['name'],c['cfg']]=(b,n); print(w,'|',k,'| base',b[0],'| new',n[0],flush=True); return c['g'],c['name'],w,b[0],n[0]
    if w in('WORSE','OUTPUT'):
        R=[[once(r,c,d+f'/{x}{i}') for i in range(4)] for x,r in(('base',base),('new',new))]
        if w=='OUTPUT' and {x[1] for x in R[0]}|{b[1]}&{x[1] for x in R[1]}|{n[1]} and len({x[1] for x in R[0]}|{b[1]})>1: w='output varies'
        n=(n[0]+' | again: base '+', '.join(x[0] for x in R[0])+' new '+', '.join(x[0] for x in R[1]),n[1])
        if w=='WORSE' and any(rank(c,x)==2 for x in R[0]): w='both sometimes'
    V[c['g'],c['name'],c['cfg']]=(b,n)
    if w: print(w,'|',k,'| base',b[0],'| new',n[0],flush=True)
    return c['g'],c['name'],w or 'same',b[0],n[0]
V={}
# A setting without effect on this build would make its cases plain runs without anybody noticing.
q=subprocess.run([sys.executable,D+'/settings.py',new],stdout=subprocess.PIPE,stderr=subprocess.STDOUT); print('\n'.join(l for l in q.stdout.decode('utf8','replace').splitlines() if ' ok  ' not in l) or '  every setting has an effect on this build',flush=True)
t0=time.time(); print(time.strftime('%F %T'),mode,'new',new,nid,'base',base,bid,flush=True); J=[c for g in sel for c in G[g]][::int(os.environ.get('GATE_EVERY','1'))]; bad=0  # GATE_EVERY=7: every 7th case
with ThreadPoolExecutor(jobs) as e: R=list(e.map(one,J))
save()
so=collections.defaultdict(lambda:[0,0,0]); R2=[]
for (g,n,w,b,m),c in zip(R,J):
    o=V.get(('rand',n,'opt'))
    if w=='OUTPUT' and c['cfg']!='opt' and o and o[0][0]==o[1][0].split(' |')[0]=='exit 0' and o[0][1]==o[1][1]:
        x,y=(z[1]==o[0][1] for z in V[g,n,c['cfg']]); w='better' if y and not x else 'OUTPUT, base is right' if x and not y else 'both wrong'
        print('values |',g,n,c['cfg'],'|',{'better':'new prints the same as compiled code, base does not'}.get(w,w),flush=True); w='OUTPUT' if w.startswith('OUTPUT') else w
    R2.append((g,n,w,b,m))
R=R2
for g in sel:
    r=collections.Counter(x[2] for x in R if x[0]==g); print(f'{g:8}',dict(r)); 
    bad+=r['WORSE']+r['OUTPUT']
W={(c['g'],c['name']) for c in J if c['want']=='so'}
for g,n,w,b,m in R:
    if (g,n) in W: n=g+' '+n if g!='nasty' else g; so[n][0]+=1; so[n][1]+=b.startswith(('silent','exit','hang')); so[n][2]+=m.startswith(('silent','exit','hang'))
for n,(k,b,m) in so.items():
    if b or m: print('  stack overflow without message, or hang after it (110173):',n,f'base {b}, new {m} of {k}'); bad+= m>b+max(2,k//4)
# The same random program must print the same with every setting. Two builds that are wrong in the same way look equal above.
for i,b in enumerate(('base','new')):
    t=q=0; L=[]
    for (g,n,f),v in sorted(V.items()):
        o=V.get((g,n,'opt'))
        if g!='rand' or f=='opt' or not re.fullmatch(r'(45_)?\d+-11-3|\d+-1|Sib',n) or not o or not o[i][0]=='exit 0'==v[i][0].split(' |')[0]: continue
        t+=1
        if o[i][1]!=v[i][1]: q+=1; L.append(n+' '+f)
    if t: print(f'  other values than compiled, optimized code: {b} {q} of {t}',' '.join(L[:12]))
both=sum(x[2]=='both bad' for x in R)
if both>len(R)//5: print(f'RESULT: INVALID, {both} of {len(R)} cases fail on both builds'); sys.exit(2)
print('RESULT:','nothing is worse' if not bad else f'{bad} cases are worse',f'({len(J)} cases, {sum(x[2]=="both bad" for x in R)} of them fail on both builds and prove nothing, {time.time()-t0:.0f} s)'); sys.exit(bool(bad))
