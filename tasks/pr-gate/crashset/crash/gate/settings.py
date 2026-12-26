"""settings.py <core_root>: does every setting of the crash set change anything on this build? A setting without effect makes its cases plain runs.
Prints one line for each setting: ok, WEAK or NO EFFECT. Exit code 1: at least one has no effect."""
import os,sys,subprocess,tempfile
R=os.path.realpath(sys.argv[1]); D=os.path.dirname(os.path.abspath(__file__)); E='.exe' if os.name=='nt' else ''; bad=0
def p(what,cwd=None,**s):
    e={k:v for k,v in os.environ.items() if not k.startswith(('DOTNET_','DYLD_'))}; e.update(CORE_ROOT=R,DOTNET_DbgEnableMiniDump='0',**{'DOTNET_'+k:v for k,v in s.items()})
    try: q=subprocess.run([R+'/corerun'+E,D+'/probe/setprobe.dll',what],env=e,cwd=cwd,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=120); return int(q.stdout.decode().split()[-1])
    except Exception as x: return None
def show(name,a,b,ok,what,weak=False):
    global bad
    v='FAILED' if a is None or b is None else 'NO EFFECT' if not ok else 'WEAK' if weak else 'ok'; bad+=v in('FAILED','NO EFFECT'); print(f'  setting {name:46} {v:9} {what}: {a} -> {b}')
T=dict(TieredCompilation_BackgroundWorkerTimeoutMs='0',TC_BackgroundWorkerTimeoutMs='0',TC_CallCountThreshold='2',TC_CallCountingDelayMs='0'); O=dict(TC_OnStackReplacement_InitialCounter='1',OSR_HitLimit='1'); I=lambda x:x if x is not None else 0
a,b=p('gcs'),p('gcs',GCStress='3'); show('GCStress=3',a,b,I(b)>=1000,'collections in 1000 allocations')
# GCStress 4, 8 and C check single instructions, only in Checked and Debug builds. There the start of a program causes thousands of collections.
a,b=p('startgcs'),p('startgcs',GCStress='C'); show('GCStress=C',a,b,I(b)>I(a),'collections before Main',weak=I(b)<2000)
a,b=p('verify'),p('verify',HeapVerify='1'); show('HeapVerify=1',a,b,I(b)>5*max(1,I(a)),'ms for 20 collections')
a,b=p('gen0'),p('gen0',GCgen0size='0x20000'); show('GCgen0size=0x20000',a,b,I(b)>10*max(1,I(a)),'collections')
a,b=p('limit'),p('limit',GCHeapHardLimit='0x1400000'); show('GCHeapHardLimit',a,b,b==20,'MB for the heap')
a,b=p('loop'),p('loop',InterpMode='1'); show('InterpMode=1',a,b,I(b)>3*max(1,I(a)),'ms for a loop')
a,b=p('loop'),p('loop',InterpMode='3'); show('InterpMode=3',a,b,I(b)>3*max(1,I(a)),'ms for a loop')
a,b=p('tier'),p('tier',**T); show('TC_* (tier 1 after 2 calls)',a,b,I(b)>I(a),'methods compiled for 5 calls of one')
a,b=p('tier',**T),p('tier',TieredCompilation='0',**T); show('TieredCompilation=0',a,b,I(b)<I(a),'methods compiled for 5 calls of one')
a,b=p('osr'),p('osr',**O); show('OSR_HitLimit=1, InitialCounter=1',a,b,I(b)>I(a),'methods compiled for one short loop')
with tempfile.TemporaryDirectory() as t:
    p('run',t,MultiCoreJitProfile='p.mcj',MultiCoreJitProfileWriteDelay='1',MultiCoreJitMinNumCpus='1'); f=[x for x in os.listdir(t) if 'mcj' in x]; show('MultiCoreJitProfile',0,len(f),len(f)>0,'profile files')
    p('run',t,EnableEventPipe='1',EventPipeOutputPath='x.nettrace',EventPipeConfig='Microsoft-Windows-DotNETRuntime:0x100000',EventPipeCircularMB='16'); f=[x for x in os.listdir(t) if x=='x.nettrace' and os.path.getsize(t+'/'+x)>1000]; show('EnableEventPipe',0,len(f),len(f)>0,'trace files')
sys.exit(bool(bad))
