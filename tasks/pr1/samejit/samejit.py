# samejit.py CORE_ROOT LIBRARY SWEEP_DLL PART PARTS: does the regular JIT make the same code for a method when the backend is on?
import subprocess,sys,os,re,tempfile
root,lib,dll,part,parts=sys.argv[1:6]; d=tempfile.mkdtemp(dir=os.environ.get('TMPDIR'))
def run(tag,env):
    f=f'{d}/{tag}.asm'; e=dict(os.environ,CORE_ROOT=root,DOTNET_ReadyToRun='0',DOTNET_TieredCompilation='0',DOTNET_JitDisasm='*',DOTNET_JitDisasmDiffable='1',DOTNET_JitStdOutFile=f,**env)
    r=subprocess.run([root+'/corerun',dll,part,parts],env=e,capture_output=True,text=True); print(tag,r.returncode,r.stdout.strip()[:100])
    m={}
    for t in re.split(r'^; Assembly listing for method ',open(f,errors='replace').read(),flags=re.M)[1:]:
        n,b=t.split('\n',1)
        if '; Emitting' in b[:200] or 'code for' in b[:200]: m.setdefault(n,b)
    os.remove(f); return m
st=f'{d}/st'; a=run('jit',{}); b=run('jit-again',{}); c=run('backend',{'DOTNET_Interpreter':'*','DOTNET_InterpreterName':lib,'BACKENDSTAT':st})
mine={l.rstrip('\n').split('\t')[-1] for l in open(st) if l[0]=='C'} if os.path.exists(st) else set()
def cmp(x,y):
    k=[n for n in x if n in y and n.split(' (')[0] not in mine]; return k,[n for n in k if x[n]!=y[n]]
k,z=cmp(a,b); print('jit twice:',len(k),'methods,',len(z),'differ')
k,z=cmp(a,c); print('with the backend:',len(k),'methods,',len(z),'differ; compiled by the backend:',len(mine))
import difflib
for n in z[:15]:
    print('  ',n)
    if len(z)<=5: print('\n'.join('      '+l for l in difflib.unified_diff(a[n].split('\n'),c[n].split('\n'),lineterm='',n=0) if l[:3] not in('---','+++','@@ '))[:3000])
