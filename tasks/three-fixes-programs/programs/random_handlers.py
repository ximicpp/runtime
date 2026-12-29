"""random_handlers.py SEED METHODS OUT.cs: random methods with nested try, catch, filter and finally. The program runs every method with and without GCs
and compares the two traces; the printed hash must not depend on the mode."""
import random,sys
seed=int(sys.argv[1]); nm=int(sys.argv[2]); out=sys.argv[3]
R=random.Random(seed)
EX=['A1','B1','C1']   # C1 : B1 : A1 : Exception
GEN=seed%2==1; SELF=''
L=[]
class M:
    def __init__(s,idx): s.idx=idx; s.lab=0; s.budget=R.randint(10,28)
    def l(s): s.lab+=1; return s.lab
def callee(m):
    return R.randrange(m.idx) if m.idx>0 else None
def stmt(m,ind,depth,out,inh):
    p='    '*ind
    m.budget-=1
    k=R.random()
    if k<0.18:
        v=R.randrange(3); n=R.randrange(1000)
        out.append(f'{p}o{v} = New({n}); n{v} = {n};')
    elif k<0.42:
        v=R.randrange(3); out.append(f'{p}Chk(o{v}, n{v}, {m.idx*1000+m.l()});')
    elif k<0.52:
        out.append(f'{p}GCNow({m.idx*1000+m.l()});')
    elif k<0.62:
        out.append(f'{p}if (Dec()) Throw{R.choice(EX)}({m.idx*1000+m.l()});')
    elif k<0.70 and inh:
        out.append(f'{p}if (Dec()) throw;' if inh=='c' else f'{p}T({m.idx*1000+m.l()});')
    elif k<0.80:
        c=callee(m)
        if c is not None: out.append(f'{p}M{c}(d + 1);')
        else: out.append(f'{p}T({m.idx*1000+m.l()});')
    else:
        if depth<4 and m.budget>0: tr(m,ind,depth+1,out,inh)
        else: out.append(f'{p}T({m.idx*1000+m.l()});')
def block(m,ind,depth,out,inh,lo=1,hi=4):
    for _ in range(R.randint(lo,hi)): stmt(m,ind,depth,out,inh)
def flt(m):
    k=R.random(); lab=m.idx*1000+m.l()
    v=R.randrange(3)
    f=f'Chk(o{v}, n{v}, {lab}) & '
    w=R.randrange(3); q=R.random(); g=f'FGC({lab})' if k<0.6 or callee(m) is None else f'FCall({SELF}M{callee(m)}, d + 1, {lab})'
    if q<0.25: return f+f'ChkN(Dec() ? New({lab}) : o{w}, {g}, {lab})'
    if q<0.42: return f+f'ChkS(Dec() ? MkS({lab}) : new S {{ a = o{w}, i = 7, b = o{v} }}, {g}, {lab})'
    if q<0.58: return f+f'ChkR(ref (Dec() ? ref ((Node)o{w}).v : ref ((Node)o{v}).v), {g}, n{w}, n{v}, {lab})'
    if q<0.72 and GEN: return f+f'ChkT(Dec() ? typeof(X) : this.K, {g}, {lab})'
    if q<0.80: return f+f'ChkN(Dec() ? (Dec() ? o{w} : New({lab})) : New({lab} + 1), {g}, {lab}) & ChkN(o{v} ?? New(1), FGC({lab}), {lab})'
    c=callee(m)
    if k<0.45: return f+f'FGC({lab})'
    if k<0.8 and c is not None: return f+f'FCall(M{c}, d + 1, {lab})'
    return f+f'FDec({lab})'
def tr(m,ind,depth,out,inh):
    p='    '*ind
    kind=R.random()
    fin = kind<0.3; 
    if fin and R.random()<0.5:
        out.append(p+'try\n'+p+'{'); tr(m,ind+1,depth+1,out,inh) if depth<4 else block(m,ind+1,depth,out,inh); block(m,ind+1,depth,out,inh,0,2); out.append(p+'}')
    else:
        out.append(p+'try\n'+p+'{'); block(m,ind+1,depth,out,inh); 
        if R.random()<0.6: out.append(f'{p}    Throw{R.choice(EX)}({m.idx*1000+m.l()});') 
        out.append(p+'}')
    if fin:
        out.append(p+'finally\n'+p+'{'); block(m,ind+1,depth,out,None); out.append(p+'}')
    else:
        n=R.randint(1,3); lvl=0; W=['C1','B1','A1','Exception']
        for i in range(n):
            x=R.random()
            if x<0.55:
                t=R.choice(W[lvl:])
                nm_=f'e{m.l()}'
                out.append(f'{p}catch ({t} {nm_}) when ({flt(m)})\n{p}{{\n{p}    T({nm_}.Id());')
            elif i==n-1 or lvl>=3: 
                out.append(f'{p}catch (Exception)\n{p}{{'); lvl=9
            else:
                # most derived first, so that the compiler accepts the order
                t=W[max(lvl,min(i,2))]; lvl=W.index(t)+1
                out.append(f'{p}catch ({t})\n{p}{{')
            block(m,ind+1,depth,out,'c'); out.append(p+'}')
            if lvl==9: break
def method(i):
    m=M(i); o=[]
    o.append(f'    [MethodImpl(MethodImplOptions.NoInlining)] {"public" if GEN else "static"} void M{i}(int d)\n    {{\n        if (Enter(d)) return;')
    o.append('        object o0 = New(1), o1 = New(2), o2 = New(3); int n0 = 1, n1 = 2, n2 = 3;')
    while m.budget>0: 
        if R.random()<0.6: tr(m,2,1,o,None)
        else: stmt(m,2,1,o,None)
    o.append(f'        Chk(o0, n0, {i*1000+997}); Chk(o1, n1, {i*1000+998}); Chk(o2, n2, {i*1000+999});\n    }}')
    return '\n'.join(o)
src='''using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
#pragma warning disable
public class A1 : Exception { public int I; public A1(int i) { I = i; } }
public class B1 : A1 { public B1(int i) : base(i) { } }
public class C1 : B1 { public C1(int i) : base(i) { } }
static class X { public static int Id(this Exception e) => e is A1 a ? a.I : -1; }
class Node { public int[] a; public int v; public Node next; }
struct S { public object a; public int i; public object b; }
static class P
{
@H@
    static bool gc; static readonly bool NoGC = Environment.GetEnvironmentVariable("NOGC") != null; static uint rng; static ulong hash; static int steps, bad, gcs, fgcs; static bool log;
    static void T(int l) { hash = hash * 1099511628211UL + (uint)l + 1; if (log) Console.WriteLine("t " + l); }
    static bool Dec() { rng ^= rng << 13; rng ^= rng >> 17; rng ^= rng << 5; return (rng & 3) == 0; }
    static bool FDec(int l) { T(l); return Dec(); }
    static bool Enter(int d) { steps++; return d > 7 || steps > 4000; }
    [MethodImpl(MethodImplOptions.NoInlining)] static object New(int v) { for (int i = 0; i < 6; i++) GC.KeepAlive(new int[9]); return new Node { a = new int[] { v, v + 1, v + 2 }, v = v }; }
    [MethodImpl(MethodImplOptions.NoInlining)] static bool Chk(object o, int v, int l)
    { Node n = (Node)o; if (n.v != v || n.a.Length != 3 || n.a[0] != v || n.a[1] != v + 1 || n.a[2] != v + 2) { bad++; if (bad < 5) Console.WriteLine("BAD " + l); } T(l); return true; }
    [MethodImpl(MethodImplOptions.NoInlining)] static void GCNow(int l) { T(l); if (gc && gcs < 1500) { gcs++; GC.Collect((gcs % 3 == 0) ? 2 : 0, GCCollectionMode.Forced, true, gcs % 3 == 0); New(l); } }
    [MethodImpl(MethodImplOptions.NoInlining)] static bool FGC(int l) { fgcs++; GCNow(l); return Dec(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static bool FCall(Action<int> a, int d, int l) { object o = New(l); GCNow(l); a(d); Chk(o, l, l); GCNow(l); return Dec(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static void ThrowA1(int l) { T(l); throw new A1(l); }
    [MethodImpl(MethodImplOptions.NoInlining)] static void ThrowB1(int l) { T(l); throw new B1(l); }
    [MethodImpl(MethodImplOptions.NoInlining)] static void ThrowC1(int l) { T(l); throw new C1(l); }
    static readonly Action<int>[] all = { @ALL@ };
    static ulong Run(int m, uint seed, bool g) { gc = g; rng = seed; hash = 1; steps = 0; gcs = 0; try { all[m](0); } catch (Exception e) { T(e.Id()); if (e is not A1) { Console.WriteLine("UNEXPECTED " + e); bad++; } } return hash; }
    static int Main(string[] a)
    {
        if (a.Length > 1) { log = true; Run(int.Parse(a[0]), uint.Parse(a[1]), a.Length > 2); return bad == 0 ? 100 : 1; }
        int diff = 0; ulong total = 0; int rounds = a.Length > 0 ? int.Parse(a[0]) : 4;
        for (int m = 0; m < all.Length; m++) for (uint s = 1; s <= rounds; s++)
        {
            ulong h0 = Run(m, s * 7919, false), h1 = NoGC ? h0 : Run(m, s * 7919, true); if (NoGC && Environment.GetEnvironmentVariable("EACH") != null) Console.WriteLine($"H M{m} {s*7919} {h0:x}");
            total = total * 31 + h0;
            if (h0 != h1) { diff++; if (diff < 6) Console.WriteLine($"DIFF M{m} seed {s * 7919}"); }
        }
        Console.WriteLine($"methods {all.Length} fgcs {fgcs} bad {bad} diff {diff} hash {total:x}");
        return bad + diff == 0 ? 100 : 1;
    }
@M@
}
'''.replace('@H@','''    [MethodImpl(MethodImplOptions.NoInlining)] static bool ChkN(object o, bool r, int l) { Node n = (Node)o; Chk(o, n.v, l); return r; }
    [MethodImpl(MethodImplOptions.NoInlining)] static S MkS(int v) => new S { a = New(v), i = 7, b = New(v + 1) };
    [MethodImpl(MethodImplOptions.NoInlining)] static bool ChkS(S s, bool r, int l) { if (s.i != 7) bad++; ChkN(s.a, r, l); return ChkN(s.b, r, l); }
    [MethodImpl(MethodImplOptions.NoInlining)] static bool ChkR(ref int p, bool r, int a, int b, int l) { if (p != a && p != b) { bad++; if (bad < 5) Console.WriteLine("BADREF " + l); } T(l); return r; }
    [MethodImpl(MethodImplOptions.NoInlining)] static bool ChkT(Type t, bool r, int l) { if (t != typeof(string)) { bad++; if (bad < 5) Console.WriteLine("BADTYPE " + l); } T(l); return r; }
''')
ms='\n'.join(method(i) for i in range(nm))
if GEN: ms='    class H<X>\n    {\n    public Type K = typeof(X);\n'+ms+'\n    }'
open(out,'w').write(src.replace('@ALL@',', '.join((f'new H<string>().M{i}' if GEN else f'M{i}') for i in range(nm))).replace('@M@',ms))
