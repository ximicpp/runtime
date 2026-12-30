#!/usr/bin/env python3
"""run18.py --dotnet DOTNET_FOLDER --tests SRC_TESTS main=CORE_ROOT fix=CORE_ROOT [-j JOBS] [-o OUT]
Compiles the new test and the program with the csc of the SDK in DOTNET_FOLDER and runs them on two Checked builds with the
interpreter: main, and fix (= main + 18.patch). SRC_TESTS: src/tests of the patched tree. Exit code 0: nothing fails on fix."""
import argparse,glob,os,shutil,subprocess,sys
from concurrent.futures import ThreadPoolExecutor
ap=argparse.ArgumentParser(description=__doc__,formatter_class=argparse.RawDescriptionHelpFormatter); ap.add_argument('--dotnet',required=True); ap.add_argument('--tests',required=True); ap.add_argument('-j',type=int,default=3); ap.add_argument('-o',default='out'); ap.add_argument('roots',nargs='+'); A=ap.parse_args()
J=os.path.join; H=os.path.dirname(os.path.abspath(__file__)); X='.exe' if os.name=='nt' else ''; B={n:os.path.abspath(r) for n,r in (x.split('=',1) for x in A.roots)}; O=os.path.abspath(A.o); os.makedirs(O,exist_ok=True)
D=J(os.path.abspath(A.dotnet),'dotnet'+X); csc=sorted(glob.glob(J(os.path.abspath(A.dotnet),'sdk','*','Roslyn','bincore','csc.dll')))[-1]
r=B['main']; refs=[f for f in glob.glob(J(r,'*.dll')) if os.path.basename(f).startswith(('System.','xunit.','Microsoft.Win32')) and 'Private.Xml' not in f and not f.endswith('.ni.dll') and '.Native.' not in os.path.basename(f)]
rsp=J(O,'refs.rsp'); open(rsp,'w').write('\n'.join(f'-r:"{f}"' for f in refs)+'\n')
main=J(O,'TestMain.cs'); open(main,'w').write('internal static class Program { static int Main() { ThrowNullFromCompiledCode.TestEntryPoint(); return 100; } }')
def comp(out,kind,*a):
    p=subprocess.run([D,'exec',csc,'-nologo','-langversion:preview','-o+','-unsafe','-nowarn:CS1701,CS1702','-t:'+kind,'-nostdlib','-noconfig','@'+rsp,'-out:'+J(O,out),*a],stdout=subprocess.PIPE,stderr=subprocess.STDOUT); assert p.returncode==0,(out,p.stdout.decode()[-1500:])
comp('klib.dll','library',J(H,'src','klib.cs')); comp('m18.dll','exe','-r:'+J(O,'klib.dll'),J(H,'src','m18.cs')); comp('T.dll','exe',main,J(A.tests,'baseservices/exceptions/unittests/ThrowNullFromCompiledCode.cs'))
for f in refs:
    if os.path.basename(f).startswith('xunit.'): shutil.copy(f,O)
S=[('default',{}),('no tiering',{'DOTNET_TieredCompilation':'0'}),('MinOpts',{'DOTNET_JITMinOpts':'1'}),('GCStress 3',{'DOTNET_GCStress':'3'}),('JIT only',None),('InterpMode 1',{'DOTNET_InterpMode':'1'}),('InterpMode 3',{'DOTNET_InterpMode':'3'})]
# In the program only m18.dll is interpreted, klib.dll is compiled. P:* instead of a method name, so that it also works after dotnet/runtime#139956
T=[('T.dll','InterpretedCatch',l,e) for l,e in S]+[(f'm18.dll {i}','P:*',l,e) for l,e in S[:4] for i in range(1,14)]
def run(x):
    b,(c,pat,l,e)=x; env={k:v for k,v in os.environ.items() if not k.upper().startswith(('DOTNET_','COMPLUS_'))}; env.update(CORE_ROOT=B[b],CORE_LIBRARIES=B[b],DOTNET_DbgEnableMiniDump='0')
    if e is not None: env.update(e,DOTNET_Interpreter=pat)
    try: p=subprocess.run([J(B[b],'corerun'+X),*c.split()],env=env,cwd=O,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=900); rc,o=p.returncode,p.stdout.decode('utf8','replace')
    except subprocess.TimeoutExpired: rc,o='timeout',''
    open(J(O,f'{c}.{l}.{b}.txt'.replace(' ','_')),'w',encoding='utf8').write(f'{o}\nexit {rc}\n'); return rc
L=[(b,t) for t in T for b in B]
with ThreadPoolExecutor(A.j) as p: R=dict(zip([(b,t[0],t[2]) for b,t in L],p.map(run,L)))
bad=0
for l,_ in S:
    for name,cs in (('test',['T.dll']),('program',[f'm18.dll {i}' for i in range(1,14)])):
        if (next(iter(B)),cs[0],l) not in R: continue
        out=[]
        for b in B:
            f=[(c.split()[-1],R[b,c,l]) for c in cs if R[b,c,l]!=100]; bad+=len(f) if b!='main' else 0; out.append(f'{b}: {len(cs)-len(f)} of {len(cs)} right'+(' (wrong: '+' '.join(f'{c}={rc}' for c,rc in f)+')' if f else ''))
        print(f'{l:13}{name:8}'+' | '.join(out))
print('no failure with the change' if not bad else f'{bad} FAIL with the change'); sys.exit(bool(bad))
