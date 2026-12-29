"""random_filters.py SEED OUT.cs: random programs whose exception filters keep objects, structs, byrefs in temporaries over several basic blocks while GCs run.
Methods I_* are meant for the interpreter, C_* for compiled code (DOTNET_Interpreter). The output must not depend on the mode."""
import random,sys
R=random.Random(int(sys.argv[1])); P=lambda x:R.random()<x; NM=R.choice([8,14,20]); NEST=[0]
BASE='''using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Threading; using System.Threading.Tasks;
#pragma warning disable
public class N { public int id; public int[] d; public N n; public override string ToString() => "N" + id; public virtual int V(int x) => id + x; public T G<T>(T x) => x; }
public class N2 : N { public override int V(int x) => id - x; }
public struct S { public long x; public N a; public byte b; public N c; public string s; }
public ref struct RS { public ref int r; public N a; public Span<int> sp; }
public struct W<T> { public T t; public int k; public N a; }
public class E1 : Exception { public N p; public int k; public E1(N p, int k) { this.p = p; this.k = k; } } public class E2 : E1 { public E2(N p, int k) : base(p, k) { } }
public static unsafe class V {
  [ThreadStatic] public static long h; [ThreadStatic] public static int fuel; [ThreadStatic] public static int gcs; public static bool yes = true; public static int bad; static object[] keep = new object[64]; [ThreadStatic] static int kp;
  [MethodImpl(MethodImplOptions.NoInlining)] public static long L(long x) { h = (h ^ x) * 0x100000001b3 + (h >> 29); return h; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static N Mk(int id) { Fill(3); var n = (id & 1) == 0 ? new N2() : new N(); n.id = id; n.d = new int[(id & 7) + 1]; Array.Fill(n.d, id); return n; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static int[] MkA(int id) { Fill(5); var a = new int[8]; Array.Fill(a, id); return a; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static S MkS(int id) { var s = new S { x = id, b = (byte)id }; s.a = Mk(id + 1); s.c = (id & 2) == 0 ? null : Mk(id + 2); s.s = "s" + id; return s; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static string MkT(int id) { Fill(2); return "t" + id; }
  public static void Fill(int n) { for (int i = 0; i < n; i++) { var x = new int[8 + (i & 7)]; Array.Fill(x, -7); if ((i & 3) == 0) keep[kp++ & 63] = x; } }
  [MethodImpl(MethodImplOptions.NoInlining)] public static int G(int k) { if (gcs-- <= 0) k = 0; if (k == 1) { Fill(30); GC.Collect(0); Fill(60); } if (k == 2) { Fill(30); GC.Collect(2, GCCollectionMode.Forced, true, true); Fill(100); } if (k == 3) { Fill(30); GC.Collect(1, GCCollectionMode.Forced, true, false); Fill(300); } if (k == 4) Thread.Yield(); return k & 1; }
  static void Bad(string s) { if (Interlocked.Increment(ref bad) < 5) Console.WriteLine("BAD " + s); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static int H(N n) { if (n == null) return 3; if (n.d == null || n.d.Length != (n.id & 7) + 1) { Bad("node"); return 0; } foreach (int x in n.d) if (x != n.id) { Bad("node data"); return 0; } return n.id * 7 + ((n is N2) ? 1 : 0); }
  [MethodImpl(MethodImplOptions.NoInlining)] public static int H(S s) => (int)s.x * 3 + s.b + H(s.a) * 5 + H(s.c) + H(s.s);
  [MethodImpl(MethodImplOptions.NoInlining)] public static int H(string s) { int r = 5; if (s != null) foreach (char c in s) r = r * 31 + c; return r; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static int H(int[] a) { int r = 1; if (a != null) foreach (int c in a) r = r * 31 + c; return r; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static int H(ref int a) => a;
  [MethodImpl(MethodImplOptions.NoInlining)] public static int H(object o) => o is N n ? H(n) : o is S s ? H(s) : o is string t ? H(t) : o is int i ? i : o is int[] a ? H(a) : o == null ? 9 : o is Type y ? H(y.Name) : o is W<N> w ? H(w.t) + w.k + H(w.a) : o is W<int> z ? z.t + z.k + H(z.a) : 11;
  [MethodImpl(MethodImplOptions.NoInlining)] public static int H(Span<int> s) { int r = 1; foreach (int c in s) r = r * 31 + c; return r; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static int H(int i) => i;
  [MethodImpl(MethodImplOptions.NoInlining)] public static int H(W<N> w) => H(w.t) + w.k + H(w.a);
  [MethodImpl(MethodImplOptions.NoInlining)] public static T Id<T>(T x) => x;
  [MethodImpl(MethodImplOptions.NoInlining)] public static T Idg<T>(T x, int k) => x;
  [MethodImpl(MethodImplOptions.NoInlining)] public static ref int Rf(int[] a, int k) => ref a[k & 7];
  [MethodImpl(MethodImplOptions.NoInlining)] public static ref int Rd(ref int a, int k) => ref a;
  [MethodImpl(MethodImplOptions.NoInlining)] public static bool B(int x) => (x & 1) == 0;
  [MethodImpl(MethodImplOptions.NoInlining)] public static int Thr(int k, int id) { if (k == 1) throw new E1(Mk(id), id); if (k == 2) throw new E2(Mk(id), id); if (k == 3) { N z = null; return z.id; } if (k == 4) { return id / (k - 4); } if (k == 5) { object o = "x"; return ((N)o).id; } return k; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static bool Set(ref N n, int id) { n = Mk(id); return true; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static bool SetS(out S n, int id) { n = MkS(id); return true; }
  public static int X(Exception e) => e is E1 q ? q.k * 5 + H(q.p) + (e is E2 ? 1 : 0) : H(e.GetType().Name);
}
'''
o=[BASE]; w=o.append
LT=['N','S','string','int[]','int','object','W<N>']
MS=[]   # name, kind, generic class?, static?
def mkm(i):
    pre=R.choice('IIIC'); return dict(n='%s_%d'%(pre,i),g=R.choice([0,0,0,1,2,3]),i=i)   # g: 1 generic method, 2 static of a generic class, 3 instance of a generic class
for i in range(NM): MS.append(mkm(i))
def num(): return R.randrange(1,400)
class C:
    def __init__(s,m): s.m=m; s.l=[]; s.f=False; s.ev=None; s.d=0
def gc(c): return 'V.G(%d)'%R.choice([1,1,2,2,3,0,4]) if P(.8) or not c.f else I(c,1)
def cond(c,d): return R.choice(['V.yes','V.yes','!V.yes','V.B(%s)'%I(c,d-1),'(%s != null)'%N(c,d-1)])
def TT(c): return 'T'
def call(c):   # another method, usually with a higher number, so that programs end
    j=[m for m in MS if m['i']>c.m['i']] or [MS[-1]]
    if c.m['i']>=NM-1 or P(.05): j=MS
    m=R.choice(j); a=I(c,1); T=R.choice(['N','int','string','S']+(['T'] if c.m['g'] else []))
    return {0:'M.%s(%s)'%(m['n'],a),1:'M.%s<%s>(%s)'%(m['n'],T,a),2:'G%d<%s>.%s(%s)'%(m['i'],T,m['n'],a),3:'new G%d<%s>(%d).%s(%s)'%(m['i'],T,num(),m['n'],a)}[m['g']]
def I(c,d):
    k=R.random()
    if d<=0 or k<.12: v=[n for n,t in c.l if t=='int']; return R.choice(v+[str(num())])
    if k<.40: return 'V.H(%s)'%any_(c,d-1)
    if k<.52: return gc(c)
    if k<.60: return '(%s ? %s : %s)'%(cond(c,d),I(c,d-1),I(c,d-1))
    if k<.68: return 'V.H(ref %s)'%rf(c,d)
    if k<.76: return 'V.Id<int>(%s + %s)'%(I(c,d-1),I(c,d-1))
    if k<.80: return '(%s)?.V(%s) ?? %d'%(N(c,d-1),I(c,d-1),num()) if 0 else '((%s)?.V(%s) ?? %d)'%(N(c,d-1),I(c,d-1),num())
    if k<.84:
        a,b=nn(),nn(); return '((%s) switch { N2 q%d => V.H(q%d) + %s, null => %s, var z%d => V.G(%d) + V.H(z%d) })'%(N(c,d-1),a,a,gc(c),I(c,d-1),b,R.choice([1,2]),b)
    if k<.92 and c.d<60: return 'V.Id<int>(%s)'%call(c) if P(.75) else 'V.Thr(%d, %d)'%(R.choice([0,0,1,2,3,4,5]),num())
    if k<.96: return 'new Func<int, int>(y => y + V.H(%s) + V.G(1)).Invoke(%s)'%(lam(c),I(c,d-1))
    return 'V.H(new int[] { %s, %s, %s })'%(I(c,d-1),I(c,d-1),I(c,d-1))
CNT=[0]
def nn(): CNT[0]+=1; return CNT[0]
def bump(c): return False
def lam(c): v=[n for n,t in c.l if t in('N','string','int[]')]; return R.choice(v) if v else 'V.Mk(%d)'%num()
def rf(c,d):
    k=R.random(); v=[n for n,t in c.l if t=='int']; a=[n for n,t in c.l if t=='int[]']
    if k<.3 and v: return R.choice(v)
    if k<.6: return 'V.MkA(%d)[%d]'%(num(),R.randrange(8))
    if k<.75 and d>0: return '(%s ? ref V.Rf(%s, %d) : ref V.Rf(%s, %s))'%(cond(c,d),A(c,d-1),num(),A(c,d-1),I(c,d-1))
    if k<.9 and d>0: return 'V.Rd(ref %s, %s)'%(rf(c,d-1),I(c,d-1))
    return 'V.Rf(%s, %s)'%(A(c,d-1),I(c,d-1))
def A(c,d):
    v=[n for n,t in c.l if t=='int[]']; k=R.random()
    if k<.3 and v: return '(%s ?? V.MkA(1))'%R.choice(v)
    if k<.6 and d>0: return '(%s ? %s : %s)'%(cond(c,d),A(c,d-1),A(c,d-1))
    return 'V.MkA(%d)'%num()
def N(c,d):
    v=[n for n,t in c.l if t=='N']; k=R.random()
    if k<.2 and v: return R.choice(v)
    if k<.25 and c.ev: return '%s.p'%c.ev if P(.6) else '(%s as E1)?.p'%c.ev
    if d>0:
        if k<.50: return '(%s ? %s : %s)'%(cond(c,d),N(c,d-1),R.choice(['null',N(c,d-1)]))
        if k<.58: return '(%s ?? %s)'%(N(c,d-1),N(c,d-1))
        if k<.66: return 'V.Id<N>(%s)'%N(c,d-1)
        if k<.72: return '%s.a'%ST(c,d-1)
        if k<.78: return 'V.Idg<N>(%s, %s)'%(N(c,d-1),gc(c))
        if k<.82: return 'new N { id = 8, d = new int[1] { 8 }, n = %s }'%N(c,d-1)
        if k<.86 and v and c.f: return '(%s = %s)'%(R.choice(v),N(c,d-1))
        if k<.88: return '((N)(object)%s)'%N(c,d-1)
    return 'V.Mk(%d)'%num()
def ST(c,d):
    v=[n for n,t in c.l if t=='S']; k=R.random()
    if k<.2 and v: return R.choice(v)
    if d>0:
        if k<.55: return '(%s ? %s : %s)'%(cond(c,d),ST(c,d-1),R.choice(['default(S)',ST(c,d-1)]))
        if k<.7: return 'new S { x = %s, a = %s, b = 3, c = %s, s = %s }'%(I(c,d-1),N(c,d-1),N(c,d-1),T(c,d-1))
        if k<.75: return '((S)(object)%s)'%ST(c,d-1)
    return 'V.MkS(%d)'%num()
def T(c,d):
    v=[n for n,t in c.l if t=='string']; k=R.random()
    if k<.2 and v: return R.choice(v)
    if d>0:
        if k<.5: return '(%s ? %s : %s)'%(cond(c,d),T(c,d-1),T(c,d-1))
        if k<.65: return '(%s + %s)'%(T(c,d-1),T(c,d-1))
        if k<.75: return '$"{%s}a{%s}"'%(N(c,0) if '"' not in N(c,0) else '1',I(c,0))
    return 'V.MkT(%d)'%num()
def any_(c,d):
    k=R.random()
    if k<.34: return N(c,d)
    if k<.50: return ST(c,d)
    if k<.60: return T(c,d)
    if k<.70: return A(c,d)
    if k<.76: return '(object)%s'%R.choice([N,ST,T,A])(c,d)
    if k<.82: return '(W<N>)(%s ? new W<N> { t = %s, k = %s, a = %s } : default)'%(cond(c,d),N(c,d-1),I(c,d-1),N(c,d-1))
    if k<.86: return '(%s).AsSpan(%d)'%(A(c,d),R.randrange(8))
    if k<.90: return '((N, int, S))(%s, %s, %s)'%(N(c,d-1),I(c,d-1),ST(c,d-1)) if 0 else 'new Func<N>(() => V.Mk(%d))()'%num()
    if c.m['g'] and k<.97: return R.choice(['typeof(T)','(object)V.Id<T>(default(T))','new T[2].GetType()','(object)new W<T>().k','(object)(new List<T>().Count)','typeof(W<T>)'])
    return I(c,d)
def flt(c,ev):
    q=C(c.m); q.l=list(c.l); q.f=True; q.ev=ev
    s=['V.B(V.H(%s) + %s)'%(any_(q,3),gc(q)) if P(.5) else 'V.L(V.H(%s) + V.H(%s)) != 5'%(any_(q,3),any_(q,2)) for _ in range(R.choice([1,1,2,3]))]
    n=[x for x,t in c.l if t=='N']; ss=[x for x,t in c.l if t=='S']
    if n and P(.3): s.insert(R.randrange(len(s)+1),'V.Set(ref %s, %d)'%(R.choice(n),num()))
    if ss and P(.3): s.insert(R.randrange(len(s)+1),'V.SetS(out %s, %d)'%(R.choice(ss),num()))
    s.append('V.B(%s)'%I(q,1) if P(.4) else R.choice(['V.yes','V.yes','!V.yes'])); return R.choice([' && ',' && ',' & ']).join('(%s)'%x if ' & ' else x for x in s)
def stm(c,k,ind):
    x=R.random(); p='  '*ind
    if x<.25: t=R.choice(LT); n='v%d'%nn(); e={'N':N,'S':ST,'string':T,'int[]':A,'int':I}.get(t); w(p+'%s %s = %s;'%(t,n,e(c,2) if e else '(object)'+N(c,1) if t=='object' else 'new W<N> { t = %s, k = 3, a = %s }'%(N(c,1),N(c,1)))); c.l.append((n,t)); return
    if x<.45: w(p+'V.L(V.H(%s));'%any_(c,2)); return
    if x<.55: w(p+'%s;'%gc(c).replace('V.G','V.G') if P(.5) else p+'V.L(%s);'%I(c,2)); return
    if x<.65: w(p+'V.L(%s);'%call(c)); return
    if x<.72: w(p+'V.L(V.Thr(%d, %d));'%(R.choice([1,1,2,2,3,4,5]),num())); return
    if x<.78 and k>0:
        i='i%d'%nn(); w(p+'for (int %s = 0; %s < %d; %s++) {'%(i,i,R.choice([2,3]),i)); blk(c,k-1,ind+1); w(p+'}'); return
    if k>0:
        w(p+'try {'); blk(c,k-1,ind+1)
        if P(.6): w(p+'  V.L(V.Thr(%d, %d));'%(R.choice([1,1,2,3,4]),num()))
        w(p+'}'); h=False
        nc=R.choice([1,1,2,3])
        for z in range(nc):
            e='e%d'%nn(); t=R.choice(['E1','E2','Exception','NullReferenceException','Exception']); f=z<nc-1 or P(.85); w(p+'catch (%s %s)%s {'%(t,e,' when (%s)'%flt(c,e if t in('E1','E2') else None) if f else ''))
            w(p+'  V.L(V.X(%s));'%e); blk(c,k-1,ind+1); w(p+'}'); h=True
            if not f and t=='Exception': break
        if P(.35): w(p+'finally {'); w(p+'  V.L(%d);'%num()); blk(c,k-1,ind+1); w(p+'}')
        return
    w(p+'V.L(%d);'%num())
def blk(c,k,ind):
    q=C(c.m); q.l=list(c.l); q.d=c.d
    for _ in range(R.choice([1,2,2,3])): stm(q,k,ind)
def body(m):
    c=C(m); c.l=[('a0','int')]; w('    if (V.fuel-- <= 0) return a0; int r = a0;')
    if m['g']==3: c.l.append(('this.f','N'))
    for _ in range(R.choice([1,2])): t=R.choice(['N','S','string','int[]']); n='v%d'%nn(); w('    %s %s = %s;'%(t,n,{'N':N,'S':ST,'string':T,'int[]':A}[t](c,1))); c.l.append((n,t))
    w('    try {'); blk(c,2,3); w('      V.L(V.Thr(%d, %d));'%(R.choice([1,1,2,3]),num())); w('    }')
    for z in range(R.choice([1,1,2])):
        e='e%d'%nn(); t=R.choice(['E1','Exception','Exception']); w('    catch (%s %s) when (%s) {'%(t,e,flt(c,e if t=='E1' else None))); w('      V.L(V.X(%s));'%e); blk(c,1,3); w('    }')
    if P(.3): w('    finally {'); blk(c,0,3); w('    }')
    for n,t in c.l: w('    V.L(V.H(%s));'%n)
    w('    return (int)(V.h & 0xffff);')
AT='[MethodImpl(MethodImplOptions.NoInlining)] public '
G=[m for m in MS if m['g']>1]
w('public static unsafe class M {')
for m in MS:
    if m['g']<2: w('  %sstatic int %s%s(int a0) {'%(AT,m['n'],'<T>' if m['g']==1 else '')); body(m); w('  }')
w('  public static async Task<int> A_run(int k) { N a = V.Mk(k); await Task.Yield(); try { await Task.Yield(); V.Thr(1, k); } catch (E1 e) when (V.L(V.H(V.yes ? a : null) + V.G(2) + V.H(V.yes ? e.p : null)) != 7 && V.B(0)) { V.L(V.X(e)); } await Task.Yield(); return V.H(a); }')
w('  static void One(string n, Func<int> f) { V.fuel = 40; V.gcs = 60; V.h = 17; long r; try { r = f(); } catch (Exception e) { r = V.X(e); } string s = n + " " + (V.L(r)).ToString("x"); lock (typeof(M)) Out[n] = s; } static SortedDictionary<string, string> Out = new(StringComparer.Ordinal);')
w('  static void All(string p) {')
for m in MS:
    for a in (1,2):
        t=R.choice(['N','int','string']); w('    One(p + "%s.%d", () => %s);'%(m['n'],a,{0:'%s(%d)'%(m['n'],a),1:'%s<%s>(%d)'%(m['n'],t,a),2:'G%d<%s>.%s(%d)'%(m['i'],t,m['n'],a),3:'new G%d<%s>(%d).%s(%d)'%(m['i'],t,a,m['n'],a)}[m['g']]))
w('  }')
w('  static int Main(string[] z) { All("m."); for (int i = 0; i < 3; i++) { int k = i; One("async" + i, () => A_run(k * 3 + 1).Result); } var ts = new Thread[z.Length > 0 ? 4 : 0]; for (int i = 0; i < ts.Length; i++) { int k = i; ts[i] = new Thread(() => All("t" + k + "."), 16 << 20); ts[i].Start(); } foreach (var t in ts) t.Join(); foreach (var s in Out.Values) Console.WriteLine(s); Console.WriteLine("bad " + V.bad); return 100; }')
w('}')
for m in G:
    w('public unsafe class G%d<T> { public N f; public G%d(int k) { f = V.Mk(k); }'%(m['i'],m['i'])); w('  %s%sint %s(int a0) {'%(AT,'static ' if m['g']==2 else '',m['n'])); body(m); w('  } }')
open(sys.argv[2],'w').write('\n'.join(o)+'\n')
