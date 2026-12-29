# gen.py SEED COUNT: random nests of try/catch/finally with gotos; a thread is aborted in the innermost call, the trace must be the JIT's
import random,sys
R=random.Random(int(sys.argv[1])); N=int(sys.argv[2]); out=[]
class M:
    def __init__(s,i): s.i=i; s.n=0; s.lab=0; s.site=False
    def tr(s): s.n+=1; return f't{s.n}'
def expr(): return R.choice(['k==1','k==2','!abort','(k&1)==0','o==null'])
def stmt(m,labels,inloop):
    r=R.random()
    if r<.3: return f's_c = {R.randrange(100)};'
    if r<.45: return 'GC.KeepAlive(o);'
    if r<.6: return ';'
    if r<.8: return f'T("{m.tr()}");'
    if r<.9 and labels: return f'if ({expr()}) goto {R.choice(labels)};'
    if r<.95: return f'if ({expr()}) return {R.randrange(9)};'
    return f'if ({expr()}) s_c += k;'
def leave(m,labels):
    r=R.random()
    if labels and r<.55: return f'goto {R.choice(labels)};'
    if r<.7: return f'return {R.randrange(9)};'
    return ''
def body(m,d,labels,ind,site):
    """statements; exactly one place calls Loop if site"""
    L=[]; p=' '*ind
    for _ in range(R.randrange(3)): L.append(p+stmt(m,labels,0))
    if d==0:
        if site: L.append(p+R.choice(['if (abort) Loop();','if (!abort) s_c = 5; else Loop();','if (abort) { Loop(); s_c = 1; }','for (int q = 0; q < 2; q++) if (abort) Loop();']))
    else:
        own=[]
        if R.random()<.7: m.lab+=1; own=[f'L{m.lab}']
        inner=labels+own; loop=R.random()<.2
        if loop: L.append(p+'for (int i%d = 0; i%d < 2; i%d++) {'%(d,d,d))
        insite=site and True; L.append(p+'try {'); L+=body(m,d-1,inner,ind+1,insite); L.append(p+' '+(leave(m,inner) if R.random()<.4 else '')+' }')
        kind=R.random()
        if kind<.85:
            ty=R.choice(['ThreadAbortException','ThreadAbortException','Exception','ThreadAbortException e%d) when (F(e%d, "%s")'%(d,d,m.tr())])
            L.append(p+f'catch ({ty}) {{ {R.choice(["T(%s);"%chr(34)+"","",""]) if 0 else ""}T("{m.tr()}"); {stmt(m,[],0) if R.random()<.3 else ""} {leave(m,inner)} }}')
        if kind>.6: L.append(p+f'finally {{ T("{m.tr()}"); }}')
        if loop: L.append(p+'}')
        for _ in range(R.randrange(3)): L.append(p+stmt(m,labels,0))
        # code between the try statement and its label, so that the goto has a far target
        if own:
            if R.random()<.6: L.append(p+leave(m,labels))
            L.append(p+f'{own[0]}: {R.choice([";","GC.KeepAlive(o);","s_c = 1;",chr(84)+"(%s);"%(chr(34)+m.tr()+chr(34))])}')
    for _ in range(R.randrange(2)): L.append(p+stmt(m,labels,0))
    return L
for i in range(N):
    m=M(i); b=body(m,R.randrange(2,5),[],2,True)
    out.append(' [MethodImpl(MethodImplOptions.NoInlining)] static int M%d(object o, bool abort, int k)\n {\n%s\n  return 9;\n }'%(i,'\n'.join(b)))
print('''#pragma warning disable
using System; using System.Runtime; using System.Runtime.CompilerServices; using System.Text; using System.Threading;
public static class P {
 static volatile bool s_ready; static volatile int s_c; static int s_l; static StringBuilder s_t = new();
 [MethodImpl(MethodImplOptions.NoInlining)] static void T(string s) => s_t.Append(s).Append(' ');
 [MethodImpl(MethodImplOptions.NoInlining)] static bool F(object e, string s) { s_t.Append('f').Append(s).Append(' '); return true; }
 [MethodImpl(MethodImplOptions.NoInlining)] static void Loop() { s_t.Append("L "); s_ready = true; while (true) { if ((++s_c & 0xffff) == 0) Thread.Sleep(0); } }
'''+'\n'.join(out)+'''
 static CancellationTokenSource s_cts; static readonly AutoResetEvent s_go = new(false), s_done = new(false);
 static void Run(int i, Func<object, bool, int, int> f, int warm)
 {
  for (int k = 0; k < 4; k++) { s_t.Clear(); int r = f("x", false, k); Console.WriteLine($"{i} k{k} {s_t}= {r}"); }
  for (int j = 0; j < warm; j++) { s_t.Clear(); f("x", false, j & 3); }
  if (warm > 1) Thread.Sleep(20);
  for (int k = 0; k < 2; k++)
  {
   s_t.Clear(); s_ready = false; int r = -1; s_cts = new CancellationTokenSource(); s_go.Set(); string e;
   try { ControlledExecution.Run(() => { r = f("x", true, k); }, s_cts.Token); e = "completed"; } catch (OperationCanceledException) { e = "canceled"; } catch (Exception x) { e = x.GetType().Name; } s_ready = true;
   s_done.WaitOne(); Console.WriteLine($"{i} abort{k} {s_t}= {r} {e}");
  }
 }
 public static int Main(string[] a)
 {
  int warm = a.Length > 0 ? int.Parse(a[0]) : 0;
  var t = new Thread(() => { while (true) { s_go.WaitOne(); while (!s_ready) Thread.Sleep(0); try { s_cts.Cancel(); } catch { } s_done.Set(); } }) { IsBackground = true }; t.Start();
'''+'\n'.join(f'  Run({i}, M{i}, warm);' for i in range(N))+'''
  return 100;
 }
}''')
