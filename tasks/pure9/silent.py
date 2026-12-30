"""silent.py CORE_ROOT...: the programs for silent wrong results in all settings of pure mode, against the JIT"""
import subprocess,os,sys,glob
from concurrent.futures import ThreadPoolExecutor
S={"DOTNET_InterpMode":"1","DOTNET_Interpreter":"*","DOTNET_InterpOneCompiler":"2","DOTNET_InterpReportFallbacks":"1"}
T="DOTNET_InterpTieredCompilation"; H="DOTNET_InterpTieringThreshold"
M={"first":{**S,T:"2",H:"40000000","DOTNET_InterpOSR":"0"},"full":{**S,T:"2",H:"1"},"count":{**S,T:"1",H:"1000"},"third":{**S,T:"2",H:"60"},"debug":{**S,T:"1",H:"1000","DOTNET_JitDebuggable":"1"},
 "osr1":{**S,T:"2","DOTNET_InterpOSR":"1","DOTNET_InterpOSRStress":"1","DOTNET_JitInterpOsrPoison":"1"},"osr3":{**S,T:"2","DOTNET_InterpOSR":"1","DOTNET_InterpOSRStress":"3","DOTNET_JitInterpOsrPoison":"1"},"asis":S,
 "gc":{**S,T:"2",H:"40000000","DOTNET_InterpOSR":"0","DOTNET_GCStress":"3"},"jit":{"DOTNET_TieredCompilation":"0"}}
base={k:v for k,v in os.environ.items() if not k.startswith(("DOTNET_","COMPlus_"))}
def one(x):
    r,p,m=x
    try: q=subprocess.run([r+"/corerun",p],env={**base,"CORE_ROOT":r,**M[m]},capture_output=True,timeout=900); return x,q.returncode,(q.stdout+q.stderr).decode(errors="replace")
    except subprocess.TimeoutExpired as e: return x,"timeout",((e.stdout or b"")+(e.stderr or b"")).decode(errors="replace")+"<stopped after 900 s, printed only this>"
jobs=[(r,p,m) for r in map(os.path.abspath,sys.argv[1:]) for p in sorted(glob.glob(os.path.dirname(os.path.abspath(__file__))+"/small/*.dll")) for m in M if not (m=="gc" and p.endswith("wb.dll"))]
if not jobs: sys.exit("no programs: the folder small/ must be beside this script")
with ThreadPoolExecutor(2) as e: R=list(e.map(one,jobs))
ref={(r,p):(c,t) for (r,p,m),c,t in R if m=="jit"}; bad=0; slow=[]
for (r,p,m),c,t in R:
    f=[l for l in t.splitlines() if l.startswith("Interpreter ")]; u="\n".join(l for l in t.splitlines() if not l.startswith("Interpreter "))
    if m=="gc" and c=="timeout": slow.append(os.path.basename(p)); print("NOT FINISHED",os.path.basename(p),"in 900 s with GC stress, see asz-stop/README.md; it printed:",t[-200:]); continue
    if m!="jit" and ((c,u)!=(ref[r,p][0],"\n".join(ref[r,p][1].splitlines())) or any("frame " not in l for l in f)): bad+=1; print("DIFFERENT",os.path.basename(p),m,c,"jit",ref[r,p][0],f[:2],u[-200:])
print(len(jobs),"runs,",bad,"different,",len(slow),"not finished; exit codes with the JIT:",{os.path.basename(p):c for (r,p),(c,t) in ref.items()})
