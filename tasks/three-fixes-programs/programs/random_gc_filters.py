"""random_gc_filters.py SEED ...: writes F<SEED>.cs. random methods with nested try/catch/finally, filters that collect, throw, call other methods with filters and change locals; every object is checked after use"""
import random,sys
def gen(seed):
    HOT=seed>20  # seeds above 20: often a handler that throws, inside a try with a filter that collects (dotnet/runtime 139876)
    R=random.Random(seed); NM=R.randint(5,9); out=[]
    for m in range(NM):
        K=R.randint(3,6); S=R.randint(1,3); lab=[0]
        def oid(): return R.randint(1,9999)
        def call(d,filt=False):
            j=R.randrange(m) if m and R.random()<.8 else m
            gen_=f'<{R.choice(["string","object","H","int"])}>' 
            return f'M{j}{gen_}(d - 1, ref o{R.randrange(K)}, o{R.randrange(K)}, s{R.randrange(S)})'
        def flt():
            p=[]
            for _ in range(R.randint(1,3)):
                x=R.random(); i=R.randrange(K)
                if x<.25: p.append('H.G()')
                elif x<.45: n=oid(); p.append(f'H.C(o{i} = H.N({n}), {n})')
                elif x<.6: p.append(f'H.K(o{i})')
                elif x<.85: p.append(f'({call(1)} & 3) != {R.randrange(4)}')
                elif x<.92: p.append(f'H.T({R.randrange(9)}, e.n)')
                else: p.append(f'H.V(ref s{R.randrange(S)}, o{i})')
            p.append(f'(e.n + {R.randrange(5)}) % {R.choice([2,2,3])} == 0'); return ' & '.join(p)
        def st(d,ind,incatch=False):
            r=[]; pad='    '*ind
            for _ in range(R.randint(1,4)):
                x=R.random(); i=R.randrange(K)
                if x<.12: r.append(pad+f'o{i} = H.N({oid()});')
                elif x<.28: r.append(pad+f'h = h * 31 + H.I(o{i});')
                elif x<.36: r.append(pad+'H.G();')
                elif x<.48: r.append(pad+f'if (H.B({R.choice([2,3,3,5])})) throw new E({R.randrange(30)});')
                elif x<.52: r.append(pad+f'if (H.B(4)) H.Nul(null, o{i});')
                elif x<.60: r.append(pad+f'h = h * 31 + {call(1)};')
                elif x<.66: r.append(pad+f'H.V(ref s{R.randrange(S)}, o{i}); h += H.W(s{R.randrange(S)});')
                elif x<.70 and incatch: r.append(pad+'if (H.B(2)) throw;')
                elif x<.82 and d>0 and HOT:
                    lab[0]+=1; q=f'q{lab[0]}'; n=oid(); r.append(pad+f'H {q} = H.N({n}); try {{ try {{'); r+=st(d-1,ind+1); r.append(pad+f'    if (H.B({R.choice([1,1,2])})) throw new E({R.randrange(30)}); }}')
                    fin=R.random()<.4; r.append(pad+('finally {' if fin else 'catch (Exception) {')+f' h = h * 31 + H.I({q});'); r+=st(d-1,ind+1,not fin) if R.random()<.5 else []; r.append(pad+f'    if (H.B({R.choice([1,1,2])})) throw new E({R.randrange(30)}); }} }}')
                    f=flt() if R.random()<.7 else 'e.n >= 0'; r.append(pad+f'catch (E e{ind}) when (H.G() & {f}) {{ h = h * 31 + e.n + H.I({q});'.replace('e.n',f'e{ind}.n')); r+=st(d-1,ind+1,True) if R.random()<.5 else []; r.append(pad+f'}} h = h * 31 + H.I({q});')
                elif d>0:
                    k=R.random(); r.append(pad+'try {'); r+=st(d-1,ind+1); r.append(pad+'}')
                    if k<.75:
                        for c in range(R.randint(1,2)): r.append(pad+f'catch (E e) when ({flt()}) {{ h = h * 31 + e.n;'.replace('e.n',f'e{ind}.n').replace('(E e)',f'(E e{ind})')); r+=st(d-1,ind+1,True); r.append(pad+'}')
                        if R.random()<.5: r.append(pad+'catch (Exception) { h++;'); r+=st(d-1,ind+1,True); r.append(pad+'}')
                    if k>=.75 or R.random()<.3: r.append(pad+'finally {'); r+=st(d-1,ind+1); r.append(pad+'}')
            return r
        out.append(f'    [MethodImpl(MethodImplOptions.{R.choice(["NoInlining","NoInlining","AggressiveInlining"])})] static int M{m}<T>(int d, ref H a, H b, S2 s) {{ if (d <= 0) return 7; int h = {m}; '+' '.join(f'H o{i} = {R.choice(["a","b","H.N(%d)"%oid()])};' for i in range(K))+' '+' '.join(f'S2 s{i} = {R.choice(["s","default","new S2(b)"])};' for i in range(S)))
        out+=st(R.randint(2,3),2); out.append(f'        a = o{R.randrange(K)}; '+' '.join(f'h = h * 31 + H.I(o{i});' for i in range(K))+' '+' '.join(f'h += H.W(s{i});' for i in range(S))+' return h + (typeof(T) == typeof(string) ? 1 : 0); }')
    body='\n'.join(out)
    return '''using System; using System.Runtime.CompilerServices; using System.Threading;
class E : Exception { public int n; public E(int x) { n = x; } }
struct S2 { public H a; public long x; public H b; public S2(H o) { a = o; x = o == null ? 0 : o.id; b = o; } }
class H { public int id, inv; public byte[] pad; public H self;
    [ThreadStatic] static uint r; [ThreadStatic] static int steps; [ThreadStatic] static object[] junk; public static void Seed(uint s) { r = s; steps = 0; junk = new object[64]; }
    [MethodImpl(MethodImplOptions.NoInlining)] public static H N(int i) { var o = new H { id = i, inv = ~i, pad = new byte[i % 50] }; o.self = o; return o; }
    [MethodImpl(MethodImplOptions.NoInlining)] public static bool G() { for (int i = 0; i < 20; i++) junk[(r + (uint)i) % 64] = new byte[40 + i]; GC.Collect(steps % 16 == 0 ? 2 : 0, GCCollectionMode.Forced, true, true); return true; }
    public static int I(H o) { if (o == null) return 0; if (o.inv != ~o.id || o.self != o || o.pad.Length != o.id % 50) Bad("object " + o.id); return o.id; }
    [MethodImpl(MethodImplOptions.NoInlining)] public static bool C(H o, int i) { if (I(o) != i) Bad("other object"); return true; }
    [MethodImpl(MethodImplOptions.NoInlining)] public static bool K(H o) { I(o); return true; }
    [MethodImpl(MethodImplOptions.NoInlining)] public static bool V(ref S2 s, H o) { W(s); s = new S2(o); return true; }
    [MethodImpl(MethodImplOptions.NoInlining)] public static int W(S2 s) { if (I(s.a) != I(s.b) || s.x != I(s.a)) Bad("struct"); return (int)s.x; }
    [MethodImpl(MethodImplOptions.NoInlining)] public static bool B(int k) { if (++steps > 3000) return false; r = r * 1103515245 + 12345; return (r >> 16) % (uint)k == 0; }
    [MethodImpl(MethodImplOptions.NoInlining)] public static bool T(int a, int b) { if ((a + b) % 3 == 0) throw new E(a); return true; }
    [MethodImpl(MethodImplOptions.NoInlining)] public static void Nul(H o, H p) { I(p); if (o.id == 5) Bad("null"); }
    public static void Bad(string s) { Console.WriteLine("BAD " + s); Environment.Exit(1); } }
static class P {
'''+body+f'''
    static int Go(int n, uint seed) {{ int h = 0; for (int i = 0; i < n; i++) {{ H.Seed(seed + (uint)i * 77); H a = H.N(i); try {{ h = h * 31 + (i % 2 == 0 ? M{NM-1}<string>(4, ref a, a, new S2(a)) : M{NM-1}<int>(4, ref a, a, new S2(a))); }} catch (Exception e) {{ h = h * 31 + e.GetType().Name.Length; }} h = h * 31 + H.I(a); }} return h; }}
    static int Main(string[] v) {{ int n = v.Length > 0 ? int.Parse(v[0]) : 60, t = v.Length > 1 ? int.Parse(v[1]) : 1; var r = new int[t]; var l = new Thread[t];
        for (int i = 0; i < t; i++) {{ int k = i; l[i] = new Thread(() => r[k] = Go(n, (uint)k * 1000 + 1), 4 << 20); l[i].Start(); }} foreach (var x in l) x.Join(); Console.WriteLine("{seed}: " + string.Join(" ", r)); return 100; }}
}}'''
if __name__=='__main__':
    for s in map(int,sys.argv[1:]): open(f'F{s}.cs','w').write(gen(s))
