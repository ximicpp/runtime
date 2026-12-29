#!/usr/bin/env python3
"""random_exceptions.py SEED [METHODS] > OUT.cs: random C# for the features that the optimizer handles: exception filters, stackalloc, 16-byte aligned arguments, struct results
whose fields are separate locals. GCs run in between (first argument of the program: a GC on every n-th call of Gc). Prints one checksum per method."""
import os, random, sys
seed = int(sys.argv[1]); N = int(sys.argv[2]) if len(sys.argv) > 2 else 40; R = random.Random(seed)
C = R.choice; P = lambda p: R.random() < p
T = ['int','long','byte','short','float','double','string','V4','F4','I128','AL','S3','B12','OI','LS','DD','BB','G2']
W = [6,3,2,2,2,2,5,5,2,3,4,2,3,4,3,2,3,2]
def ty(): return R.choices(T, W)[0]
INF = [0]
class M:
    def __init__(s, m, prev):
        s.m = m; s.prev = prev; s.n = 0; s.v = []; s.eh = 0; s.lp = 0; s.dcl = []; s.gen = P(.3); s.ro = set(); s.kind = 'inst' if P(.4) else 'static'
        s.ps = [(f'a{i}', ty()) for i in range(R.randint(1, 6))]; s.ret = ty(); s.init = P(.75)
    def new(s): s.n += 1; return s.n
    def i(s, d=1):  # int expression
        r = R.random(); vs = [n for n, t in s.v if t == 'int']
        if d <= 0 or r < .3: return C(vs + [str(R.randint(-9, 99)), 'k', 'k'])
        if r < .5 and s.v: n, t = C(s.v); return f'H({n})'
        if r < .75: return f'({s.i(d-1)} {C("+-*^&|")} {s.i(d-1)})'
        if r < .85: return f'(({s.i(d-1)} & 1) == 0 ? {s.i(d-1)} : {s.i(d-1)})'
        return f'Id({s.i(d-1)})'
    def var(s, t, w=False):
        c = [n for n, u in s.v if u == t and not (w and n in s.ro)]; return C(c) if c else None
    def x(s, t, d=1):
        v = s.var(t); r = R.random()
        if INF[0] and t in ('OI','LS','DD','BB','AL'): return v or f'default({t})'   # no struct results in a filter
        if v and r < .4: return v
        c = [p for p in s.prev if p.ret == t]
        if c and r < .75 and d > 0: return s.call(C(c), d-1)
        if t == 'int' and r < .9: return s.i(d)
        if r < .82 and d > 0: return f'(({s.i(0)} & 2) == 0 ? {s.x(t, 0)} : {s.x(t, 0)})'
        return f'Mk_{t}({s.i(d)})'
    def call(s, p, d):
        a = ', '.join(['k - 1'] + [s.x(t, d) for _, t in p.ps]); g = f'<{C(["string","object","int","B12"])}>' if p.gen else ''; m = f'M{p.m}{g}'; r = R.random()
        if p.kind == 'inst':
            if r < .3: return f'o.{m}({a})'
            if r < .5: return f'io.{m}({a})'
            return f'(({p.dt()})o.{m})({a})' if r < .8 or p.gen else f'o.d{p.m}({a})'
        if r < .35: return f'{m}({a})'
        if r < .6: return f'(({p.dt()})&{m})({a})'.replace(f'({p.dt()})&', f'(delegate*<int, {", ".join(t for _, t in p.ps)}, {p.ret}>)&')
        if r < .75 or p.gen: return f'(({p.dt()}){m})({a})'
        if r < .88: return f'sd{p.m}({a})'
        return f'(({p.dt()})new Clo("c").X{p.m})({a})' if P(.5) else f'cd{p.m}({a})'
    def dt(s): return f'D{s.m}'
    def cond(s):
        r = R.random()
        if r < .5: return f'({s.i()} & {C([1,3,7])}) {C(["==","!="])} {R.randint(0,1)}'
        if s.v and r < .75: n, t = C(s.v); return f'Eq({n}, {s.x(t, 0)})'
        return f'{s.i()} {C(["<",">","<=",">="])} {s.i()}'
    def filt(s, e):
        INF[0] = os.environ.get('SF') == '0'
        try: z = s.filt0(e)
        finally: a = INF[0]; INF[0] = 0
        return z.replace(f'Mk_OI({e}.K)', 'default(OI)') if a else z
    def filt0(s, e):
        o = []; k = len(s.v)
        for _ in range(R.randint(1, 4)):
            r = R.random(); q = s.new()
            if r < .22: t = ty(); o.append(f'Set(ref q{q}, {s.x(t, 1)}, ref h)'); s.v.append((f'q{q}', t)); s.dcl.append(f'{t} q{q} = default;'); o.append(f'Gc({e}.K)') if P(.5) else 0; o.append(f'(h = h * 31 + H(q{q})) != 1')
            elif r < .40: o.append(f'Two(({s.cond()}) ? Mk_string({s.i()}) : null, Gc({e}.K), Mk_OI({e}.K), ref h)')
            elif r < .55 and s.var('int', True): o.append(f'({s.var("int", True)} = {s.i()} + {e}.K) != -77')
            elif r < .70 and s.v:
                w = [(n, t) for n, t in s.v if n not in s.ro and n[0] != 'q']
                if w: n, t = C(w); o.append(f'Set(ref {n}, {s.x(t, 1)}, ref h)')
            elif r < .78 and s.gen: o.append(f'(h = h * 7 + typeof(T).Name.Length + new T[2].Length + Name<T>().Length) != 3')
            elif r < .84: o.append(f'Boom({e}.K)')
            else: o.append(f'({s.cond()})')
        del s.v[k:]; o = o or ['true']
        z = o[0]
        for y in o[1:]: z = f'({z}) {C(["&&","&&","&&","||","&"])} ({y})'
        return z if P(.8) else f'!({z})'
    def block(s, d, n):
        k = len(s.v); o = ' '.join(s.st(d) for _ in range(n)); del s.v[k:]; return '{ ' + o + ' }'
    def st(s, d):
        r = R.random(); q = s.new()
        if r < .16: t = ty(); x = s.x(t); s.v.append((f'v{q}', t)); return f'{t} v{q} = {x};'
        if r < .26: t = C([t for _, t in s.v]) if s.v else 'int'; v = s.var(t, True); x = s.x(t); return f'{v} = {x};' if v else f'h += H({x});'
        if r < .36 and s.v: n, _ = C(s.v); return f'h = h * 31 + H({n});'
        if r < .42: a, b = C([('OI', ('string','int')), ('LS', ('long','string')), ('DD', ('double','double')), ('BB', ('byte','byte'))]); X = s.x(a, 1); s.v += [(f'x{q}', b[0]), (f'y{q}', b[1])]; return f'var (x{q}, y{q}) = {X};' if P(.6) else f'{b[0]} x{q}; {b[1]} y{q}; {{ {a} z{q} = {X}; x{q} = z{q}.A; y{q} = z{q}.B; }}'
        if r < .45 and s.var('string', True): v = s.var('string', True); i = s.var('int', True); return f'({v}, {i}) = Sw({i}, {v});' if i else f'{v} = {v} + "x";'
        if r < .52: return f'Gc({s.i()});'
        if r < .62 and not s.eh:
            t, z = C([('int',4),('byte',1),('long',8),('V4',16),('BB',2)]); n = C([str(C([1,2,4,7,8,16,33,100])), f'({s.i()} & 31) + 1', f'({s.i()} & 15)'])
            i = f'for (int i{q} = 0; i{q} < n{q}; i{q}++)'; pre = f'int n{q} = {n}; {t}* p{q} = stackalloc {t}[{n if n.isdigit() else "n"+str(q)}];'
            rd = f'{i} h = h * 31 + H(p{q}[i{q}]);' if s.init else ''
            body = f'{pre} {rd} {i} p{q}[i{q}] = Mk_{t}(i{q} + {s.i()}); {C(["", f"Gc({s.i()});", f"Sum(new Span<{t}>(p{q}, n{q}), ref h);"])} {i} h = h * 31 + H(p{q}[i{q}]);'
            return f'if (({s.i()} & 7) == 1) {{ {body} }}' if P(.3) else f'{{ {body} }}'
        if d <= 0: return f'h ^= {s.i()};'
        if r < .68: return f'if ({s.cond()}) {s.block(d-1, 2)}' + (f' else {s.block(d-1, 2)}' if P(.5) else '')
        if r < .75 and s.lp < 2: s.lp += 1; s.v.append((f'i{q}', 'int')); s.ro.add(f'i{q}'); b = s.block(d-1, 3); s.v.remove((f'i{q}', 'int')); s.lp -= 1; return f'for (int i{q} = 0; i{q} < {R.randint(1, 5)}; i{q}++) {b}'
        e = f'e{q}'; b = s.block(d-1, 3)[:-1] + C([f'if ({s.cond()}) throw new E({s.i()});', f'Thr({s.i()});', f'throw new E({s.i()});', f'Deep({s.i()}, 3);', '']) + ' }'
        s.eh += 1; o = f'try {b}'; c = R.randint(1, 3); fin = P(.25)
        for j in range(c):
            f = s.filt(f'{e}_{j}'); o += f' catch (E {e}_{j}) when ({f}) ' + s.block(d-1, 1)[:-1] + f' h = h * 7 + {e}_{j}.K; }}'
        o += f' catch (E) ' + s.block(d-1, 1) if P(.9) else ''; o += ' finally ' + s.block(d-1, 1) if fin else ''; s.eh -= 1; return o
    def text(s):
        s.v = list(s.ps); b = ' '.join(s.st(3) for _ in range(R.randint(4, 10))); r = f'return {s.x(s.ret, 1)};'
        a = ', '.join(['int k'] + [f'{t} {n}' for n, t in s.ps]); at = ('' if s.init else '[SkipLocalsInit] ') + f'[MethodImpl(MethodImplOptions.{C(["NoInlining","NoInlining","NoInlining","AggressiveInlining"])})]'
        body = f'{{ if (k <= 0) return Mk_{s.ret}(k); int h = k; {" ".join(s.dcl)} {b} h = h * 31 + {" + ".join(f"H({n})" for n, _ in s.ps)}; Z.Add(h, {s.m}); {r} }}'
        g = '<T>' if s.gen else ''; ex = [n for n, _ in s.ps]; o = f'delegate {s.ret} D{s.m}({a});\n'
        if s.kind == 'inst': o += f'partial interface I {{ {s.ret} M{s.m}{g}({a}); }}\nunsafe partial class O {{ {at} public virtual {s.ret} M{s.m}{g}({a}) {body}\n' + ('' if s.gen else f'public D{s.m} d{s.m}; ') + '}\n'
        else:
            o += f'unsafe partial class Z {{ {at} public static {s.ret} M{s.m}{g}({a}) {body}\n'
            if not s.gen: o += f'public static D{s.m} sd{s.m} = M{s.m}; public static D{s.m} cd{s.m} = new Clo("d").X{s.m}; }}\npartial class Clo {{ [MethodImpl(MethodImplOptions.NoInlining)] public {s.ret} X{s.m}({a}) {{ Z.Add(s.Length, {s.m}); return Z.M{s.m}(k, {", ".join(ex)}); }} '
            o += '}\n'
        return o
print('''using System; using System.Numerics; using System.Runtime.CompilerServices; using System.Runtime.Intrinsics; using V4 = System.Runtime.Intrinsics.Vector128<int>; using F4 = System.Runtime.Intrinsics.Vector128<float>; using I128 = System.Int128; using static Z;
#pragma warning disable
struct AL { public int A; public V4 V; public string S; } struct S3 { public byte A; public short B; public int C; } struct B12 { public int A, B, C; }
struct OI { public string A; public int B; public void Deconstruct(out string a, out int b) { a = A; b = B; } } struct LS { public long A; public string B; public void Deconstruct(out long a, out string b) { a = A; b = B; } }
struct DD { public double A, B; public void Deconstruct(out double a, out double b) { a = A; b = B; } } struct BB { public byte A, B; public void Deconstruct(out byte a, out byte b) { a = A; b = B; } } struct G2 { public OI A; public string B; }
class E : Exception { public int K; public string S; public E(int k) { K = k & 0xffff; S = Mk_string(k); } }
partial class Clo { string s; public Clo(string x) { s = x + x.Length; } }
partial class O : I { } partial interface I { }
unsafe static partial class Z {
const MethodImplOptions NI = MethodImplOptions.NoInlining; static int gc = 0, gcn = 0, total, cnt; public static O o = new O(); public static I io = o; static long budget;
public static void Add(int h, int m) { total = total * 31 + h + m; if (++cnt > 3000) throw new TimeoutException(); }
[MethodImpl(NI)] public static bool Gc(int k) { if (gcn > 0 && ++gc % gcn == 0) { GC.Collect(gc % 3 == 0 ? 2 : 0); for (int i = 0; i < 20; i++) new string('z', 20 + i % 7); } return true; }
[MethodImpl(NI)] public static int Id(int x) => x;
[MethodImpl(NI)] public static bool Boom(int k) { if ((k & 3) == 1) throw new InvalidOperationException(); Gc(k); return (k & 4) != 0; }
[MethodImpl(NI)] public static void Thr(int k) { string s = Mk_string(k); if ((k & 3) != 3) throw new E(k + s.Length); }
[MethodImpl(NI)] public static void Deep(int k, int d) { string s = Mk_string(k + d); try { if (d > 0) Deep(k, d - 1); else Thr(k); } finally { total = total * 3 + H(s); Gc(k); } }
[MethodImpl(NI)] public static bool Two(string a, bool b, OI c, ref int h) { h = h * 31 + H(a) + H(c); return b; }
[MethodImpl(NI)] public static bool Set<X>(ref X x, X y, ref int h) { x = y; Gc(h); h += 3; return true; }
[MethodImpl(NI)] public static string Name<X>() => typeof(X).Name;
[MethodImpl(NI)] public static (string, int) Sw(int a, string b) { Gc(a); return (b + (char)(65 + (a & 7)), a + 1); }
[MethodImpl(NI)] public static void Sum<X>(Span<X> s, ref int h) { Gc(h); foreach (X x in s) h = h * 3 + x.GetHashCode() % 1; h += s.Length; }
public static bool Eq<X>(X a, X b) => a is string s ? H(s) == H(b as string) : a.GetHashCode() * 0 == 1;
public static int H(int x) => x; public static int H(long x) => (int)(x ^ (x >> 32)); public static int H(byte x) => x * 3; public static int H(short x) => x * 5; public static int H(float x) => BitConverter.SingleToInt32Bits(x); public static int H(double x) => H(BitConverter.DoubleToInt64Bits(x));
[MethodImpl(NI)] public static int H(string s) { if (s == null) return 9; int h = s.Length; foreach (char c in s) h = h * 31 + c; return h; }
public static int H(V4 v) => v.GetElement(0) + v.GetElement(1) * 3 + v.GetElement(2) * 5 + v.GetElement(3) * 7; public static int H(F4 v) => H(v.AsInt32()); public static int H(I128 x) => H((long)x) + 3 * H((long)(x >> 64));
public static int H(AL x) => x.A + H(x.V) + H(x.S); public static int H(S3 x) => x.A + x.B * 3 + x.C * 5; public static int H(B12 x) => x.A + x.B * 3 + x.C * 5; public static int H(OI x) => H(x.A) + x.B; public static int H(LS x) => H(x.A) + H(x.B); public static int H(DD x) => H(x.A) + 3 * H(x.B); public static int H(BB x) => x.A + 7 * x.B; public static int H(G2 x) => H(x.A) + H(x.B);
[MethodImpl(NI)] public static int Mk_int(int k) => k * 3 + 1; [MethodImpl(NI)] public static long Mk_long(int k) => k * 0x100000003L; [MethodImpl(NI)] public static byte Mk_byte(int k) => (byte)(k + 200); [MethodImpl(NI)] public static short Mk_short(int k) => (short)(k * 777); [MethodImpl(NI)] public static float Mk_float(int k) => k * .5f; [MethodImpl(NI)] public static double Mk_double(int k) => k * .25;
[MethodImpl(NI)] public static string Mk_string(int k) { Gc(k); return (k & 15) == 15 ? null : new string((char)(97 + (k & 15)), 1 + (k >> 4 & 7)); }
[MethodImpl(NI)] public static V4 Mk_V4(int k) => Vector128.Create(k, k + 1, k * 2, -k); [MethodImpl(NI)] public static F4 Mk_F4(int k) => Vector128.Create(k * 1f, 2, k, .5f); [MethodImpl(NI)] public static I128 Mk_I128(int k) => new I128((ulong)k * 7, (ulong)k * 12345678901);
[MethodImpl(NI)] public static AL Mk_AL(int k) => new AL { A = k, V = Mk_V4(k + 1), S = Mk_string(k + 2) }; [MethodImpl(NI)] public static S3 Mk_S3(int k) => new S3 { A = (byte)k, B = (short)(k * 3), C = k * 5 }; [MethodImpl(NI)] public static B12 Mk_B12(int k) => new B12 { A = k, B = k + 1, C = k + 2 };
[MethodImpl(NI)] public static OI Mk_OI(int k) => new OI { A = Mk_string(k), B = k }; [MethodImpl(NI)] public static LS Mk_LS(int k) => new LS { A = k * 5L, B = Mk_string(k + 1) }; [MethodImpl(NI)] public static DD Mk_DD(int k) => new DD { A = k, B = k * .5 }; [MethodImpl(NI)] public static BB Mk_BB(int k) => new BB { A = (byte)k, B = (byte)(k * 3) }; [MethodImpl(NI)] public static G2 Mk_G2(int k) => new G2 { A = Mk_OI(k), B = Mk_string(k + 3) };
}''')
ms = []
for m in range(N): x = M(m, ms[-12:]); print(x.text()); ms.append(x)
print('unsafe static partial class Z { static void Main(string[] a) { gcn = a.Length > 0 ? int.Parse(a[0]) : 0; int rep = a.Length > 1 ? int.Parse(a[1]) : 6, only = a.Length > 2 ? int.Parse(a[2]) : -1;')
print(' '.join(f'o.d{x.m} = o.M{x.m};' for x in ms if x.kind == 'inst' and not x.gen))
for x in ms:
    g = f'<{C(["string","int"])}>' if x.gen else ''; o = 'o.' if x.kind == 'inst' else ''
    print(f'if (only < 0 || only == {x.m}) {{ total = 0; for (int r = 0; r < rep; r++) {{ cnt = 0; try {{ int t = H({o}M{x.m}{g}(2, {", ".join(f"Mk_{t}(r * 37 + {i})" for i, (_, t) in enumerate(x.ps))})); total = total * 7 + t; }} catch (Exception e) {{ total = total * 5 + e.GetType().Name.Length; }} }} Console.WriteLine("M{x.m} " + total); }}')
print('} }')
