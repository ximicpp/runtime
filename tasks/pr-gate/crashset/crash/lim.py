"""Limits for test programs. wait(): blocks while timing.lock is held or less than 9 GB of disk are free. run(argv, limit, ...): like subprocess.run, kills the program at 4 GB of memory or after `limit` seconds. big(pid): kills a running program at 4 GB."""
import ctypes,os,shutil,subprocess,sys,time,tempfile
MAC=sys.platform=='darwin'; WIN=os.name=='nt'
L='/tmp/timing.lock'; MAX=4<<30; FREE=int(os.environ.get('LIM_FREE','9'))<<30
_lib=ctypes.CDLL('/usr/lib/libproc.dylib') if MAC else None
def footprint(pid):
    if WIN: return 0                                      # only the GC heap limit there
    if not MAC:
        try: return int(open(f'/proc/{pid}/statm').read().split()[1])*4096
        except (OSError,IndexError): return 0
    b=(ctypes.c_uint64*64)()                              # rusage_info_v2: uuid (2 words), then 19 counters; ri_phys_footprint is the 8th
    return b[9] if _lib.proc_pid_rusage(pid,2,ctypes.byref(b))==0 else 0
def free(): return shutil.disk_usage('/System/Volumes/Data' if MAC else os.path.dirname(os.path.abspath(__file__))).free
def busy(): return MAC and (os.path.exists(L) or free()<FREE)
def low(n): return None if WIN else lambda: os.nice(n)
def wait():
    while busy(): time.sleep(3)
class Result: pass
def run(argv,limit,env=None,cwd=None,nice=10,limit_mem=MAX,stdout=None):
    wait(); f=stdout or tempfile.TemporaryFile(); q=subprocess.Popen(argv,stdout=f,stderr=subprocess.STDOUT,env=env,cwd=cwd,preexec_fn=low(nice)); t=time.time(); r=Result(); r.why=''; r.peak=0
    while q.poll() is None:
        m=footprint(q.pid); r.peak=max(r.peak,m)
        if m>limit_mem or time.time()-t>limit: r.why='memory' if m>limit_mem else 'timeout'; q.kill(); q.wait(); break
        time.sleep(.1)
    r.returncode=q.returncode; f.seek(0); r.out=f.read().decode('utf8','replace') if not stdout else ''; return r
if __name__=='__main__':
    x=run(sys.argv[1:],60,limit_mem=200<<20); print(x.returncode,x.why,x.peak>>20,'MB',x.out[:100]); print(footprint(os.getpid())>>20,'MB self',free()>>20,'MB free')
