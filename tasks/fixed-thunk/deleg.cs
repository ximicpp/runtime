using System; using System.Diagnostics; using System.Reflection; using System.Runtime.CompilerServices; using System.Threading.Tasks; using System.Linq;
public struct S2I { public int A, B; } public struct SFI { public double D; public long L; } public struct Big { public long A, B, C, D; } public struct HF { public float X, Y, Z; } public struct S1 { public byte A; }
public struct Mix { public object O; public double D; }
interface IFoo { int Foo(int a, string s); } class Base : IFoo { public int V = 1; public virtual int Virt(int a, string s) => V + a + s.Length; public int Foo(int a, string s) => V * 100 + a + s.Length; public Big Ret(long a) => new Big { A = V, B = a, C = 3, D = 4 }; public int Inst(int a, string s) => V * 7 + a - s.Length; }
class Derived : Base { public override int Virt(int a, string s) => V - a * s.Length; }
class G<T> { [MethodImpl(MethodImplOptions.NoInlining)] public static string N(T t, int i) => typeof(T).Name + t + i; [MethodImpl(MethodImplOptions.NoInlining)] public static string M<U>(T t, U u, long i) => typeof(U).Name + t + u + i; }
delegate Big DB(long a, object b); delegate int D3(int a, string s, long c); delegate double DF(double a, float b, int c, double d); delegate long D8(long a, long b, long c, long d, long e, long f, long g, long h); delegate long D5(long a, long b, long c, long d, long e); delegate long D6(long a, long b, long c, long d, long e, long f); delegate long D7(long a, long b, long c, long d, long e, long f, long g);
delegate double DSt(SFI a, HF b, S2I c, Mix d, S1 e); delegate double DStk(int a, SFI b, SFI c, Mix d, Mix e, Big f, sbyte g, short h); delegate double DFl(double a, double b, double c, double d, double e, double f, double g, double h, double i, float j, int k); delegate ref int DRef(ref int a, in long b, out string c); delegate int DOI(Base b, int a, string s); delegate Big DOR(Base b, long a); delegate int DOF(IFoo b, int a, string s); delegate Int128 D128(int a, Int128 b, Int128 c); delegate int DSp(Span<int> a, ReadOnlySpan<char> b, int c); delegate void DV(); delegate int DThrow(int a, string s);
static class P {
  const MethodImplOptions N = MethodImplOptions.NoInlining;
  [MethodImpl(N)] static Big FB(long a, object b) => new Big { A = a, B = b.GetHashCode() == 5 ? 1 : 2, C = a * 3, D = -1 };
  [MethodImpl(N)] static int F3(int a, string s, long c) => a * 31 + s.Length * 7 + (int)c;
  [MethodImpl(N)] static double FF(double a, float b, int c, double d) => a * 1000 + b * 100 + c * 10 + d;
  [MethodImpl(N)] static long F5(long a, long b, long c, long d, long e) => a + 3 * b + 5 * c + 7 * d + 11 * e;
  [MethodImpl(N)] static long F6(long a, long b, long c, long d, long e, long f) => a + 3 * b + 5 * c + 7 * d + 11 * e + 13 * f;
  [MethodImpl(N)] static long F7(long a, long b, long c, long d, long e, long f, long g) => a + 3 * b + 5 * c + 7 * d + 11 * e + 13 * f + 17 * g;
  [MethodImpl(N)] static long F8(long a, long b, long c, long d, long e, long f, long g, long h) => a + 3 * b + 5 * c + 7 * d + 11 * e + 13 * f + 17 * g + 19 * h;
  [MethodImpl(N)] static double FSt(SFI a, HF b, S2I c, Mix d, S1 e) => a.D + a.L * 2 + b.X * 3 + b.Y * 5 + b.Z * 7 + c.A * 11 + c.B * 13 + ((string)d.O).Length * 17 + d.D * 19 + e.A * 23;
  [MethodImpl(N)] static double FStk(int a, SFI b, SFI c, Mix d, Mix e, Big f, sbyte g, short h) => a + b.D * 2 + b.L * 3 + c.D * 5 + c.L * 7 + ((string)d.O).Length * 11 + d.D * 13 + ((string)e.O).Length * 17 + e.D * 19 + f.A * 23 + f.D * 29 + g * 31 + h * 37;
  [MethodImpl(N)] static double FFl(double a, double b, double c, double d, double e, double f, double g, double h, double i, float j, int k) => a + b * 2 + c * 3 + d * 5 + e * 7 + f * 11 + g * 13 + h * 17 + i * 19 + j * 23 + k * 29;
  static int s_i = 5; [MethodImpl(N)] static ref int FRef(ref int a, in long b, out string c) { c = "c" + b; a += (int)b; return ref a; }
  [MethodImpl(N)] static Int128 F128(int a, Int128 b, Int128 c) => a + b * 3 - c;
  [MethodImpl(N)] static int FSp(Span<int> a, ReadOnlySpan<char> b, int c) => a[0] + a.Length * 10 + b.Length * 100 + b[1] + c;
  static int s_v; [MethodImpl(N)] static void FV() => s_v++;
  [MethodImpl(N)] static int FThrow(int a, string s) { if (a == 3) throw new InvalidOperationException(s); GC.Collect(0); return a + s.Length; }
  [MethodImpl(N)] static string Gen<T>(T t, int i) => typeof(T).FullName.Length + ":" + t + i;
  [MethodImpl(N)] static async Task<int> FA(int a, string s) { await Task.Yield(); return a + s.Length; }
  [MethodImpl(N)] static object GcArgs(object a, string b, object[] c, int d) { GC.Collect(); return a.ToString() + b + c[d]; }
  static int s_run; static void Out(string n, object v) => Console.WriteLine(n + " " + v);
  static int V(int k) => k + s_run;
  static int Main(string[] a) {
    if (a.Length > 0 && a[0] == "time") { Time(int.Parse(a[1])); return 0; }
    for (s_run = 0; s_run < 3; s_run++) {
      DB db = FB; var r = db(V(5), "x"); Out("DB", (r.A, r.B, r.C, r.D));
      D3 d3 = F3; Out("D3", d3(V(1), "abc", 9)); DF df = FF; Out("DF", df(1.5, 2.5f, V(3), 4.25));
      D5 d5 = F5; D6 d6 = F6; D7 d7 = F7; D8 d8 = F8; Out("D5678", (d5(V(1), 2, 3, 4, 5), d6(V(1), 2, 3, 4, 5, 6), d7(V(1), 2, 3, 4, 5, 6, 7), d8(V(1), 2, 3, 4, 5, 6, 7, 8)));
      var sfi = new SFI { D = 1.5, L = V(7) }; var hf = new HF { X = 1, Y = 2, Z = 3.5f }; var s2 = new S2I { A = V(1), B = 2 }; var mx = new Mix { O = "mix", D = 2.5 }; var big = new Big { A = 1, B = 2, C = 3, D = 4 };
      DSt dst = FSt; Out("DSt", dst(sfi, hf, s2, mx, new S1 { A = 9 })); DStk dstk = FStk; Out("DStk", dstk(V(1), sfi, sfi, mx, mx, big, -3, -300)); DFl dfl = FFl; Out("DFl", dfl(1, 2, 3, 4, 5, 6, 7, 8, 9.5, 10.5f, V(11)));
      DRef dref = FRef; ref int x = ref dref(ref s_i, V(4), out string c); x++; Out("DRef", (s_i, c));
      D128 d128 = F128; Out("D128", d128(V(3), (Int128)1 << 70, 5)); DSp dsp = FSp; Out("DSp", dsp(new[] { V(4), 5 }, "span", 3)); DV dv = FV; dv(); Out("DV", s_v);
      foreach (var b in new Base[] { new Base { V = V(2) }, new Derived { V = V(3) } }) {
        var oi = typeof(Base).GetMethod("Inst").CreateDelegate<DOI>(); var ov = typeof(Base).GetMethod("Virt").CreateDelegate<DOI>(); var of = typeof(IFoo).GetMethod("Foo").CreateDelegate<DOF>(); var or = typeof(Base).GetMethod("Ret").CreateDelegate<DOR>();
        var rr = or(b, V(8)); Out("open", (oi(b, 1, "ab"), ov(b, 2, "abc"), of(b, 3, "abcd"), rr.A, rr.B, rr.C, rr.D)); try { ov(null, 1, "a"); } catch (NullReferenceException) { Out("null", 1); } try { oi(null, 1, "a"); } catch (NullReferenceException) { Out("null", 2); } }
      Func<string, int, string> g1 = G<string>.N; Func<int, int, string> g2 = G<int>.N; Func<string, object, long, string> g3 = G<string>.M<object>; Func<string, int, string> g4 = Gen<string>; Func<Guid, int, string> g5 = Gen<Guid>; Out("gen", g1("a", 1) + g2(2, V(3)) + g3("q", "w", 4) + g4("z", 5) + g5(default, 6));
      DThrow th = FThrow; int sum = 0; for (int i = 0; i < 6; i++) try { sum += th(i, "xyz"); } catch (InvalidOperationException e) { sum += 1000 + e.Message.Length; } Out("throw", sum);
      Func<int, string, Task<int>> fa = FA; Out("async", fa(V(4), "abcd").Result); Func<object, string, object[], int, object> gc = GcArgs; Out("gc", gc(new string('o', 3), "str" + s_run, new object[] { 1, "two" }, 1));
      D3 mc = F3; mc += (p, q, s) => { s_v += p; return -p; }; mc += F3; mc += new Base { V = 4 }.Three; Out("multi", (mc(V(1), "four", 5), s_v)); D3 rm = mc - (D3)F3; Out("removed", (rm(1, "a", 2), rm.GetInvocationList().Length));
      Out("dyn", d3.DynamicInvoke(1, "abc", 2L)); Out("eq", (d3 == (D3)F3, d3.Method.Name, d3.Target == null)); Out("refl", typeof(P).GetMethod("F3", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, new object[] { 1, "ab", 3L }));
      var cl = (Func<int, string, int>)Delegate.CreateDelegate(typeof(Func<int, string, int>), new Base { V = 9 }, typeof(Base).GetMethod("Virt")); Out("closed", cl(1, "abc")); var cs = (Func<int, string>)Delegate.CreateDelegate(typeof(Func<int, string>), "first", typeof(P).GetMethod("CS", BindingFlags.NonPublic | BindingFlags.Static)); Out("closedStatic", cs(V(1)));
      Array.Sort(new[] { 3, 1, 2 }, (p, q) => q - p); Out("linq", string.Join(",", Enumerable.Range(0, 9).Where(Odd).Select(Sq)));
    }
    return 0; }
  static string CS(string a, int b) => a + b; [MethodImpl(N)] static bool Odd(int i) => (i & 1) == 1; [MethodImpl(N)] static int Sq(int i) => i * i; static int Three(this Base b, int p, string q, long s) => b.V + p;
  [MethodImpl(N)] static int I1(int a) => a + 1; class CC { public int F; [MethodImpl(N)] public int I(int a) => a + F; }
  static void T(string n, int ms, Func<int, int> f) { int c = 1000; f(c); for (; ; ) { long t = Stopwatch.GetTimestamp(); f(c); double e = Stopwatch.GetElapsedTime(t).TotalMilliseconds; if (e > ms / 4.0) break; c *= 2; } double best = 1e99; for (int i = 0; i < 5; i++) { long t = Stopwatch.GetTimestamp(); f(c); best = Math.Min(best, Stopwatch.GetElapsedTime(t).TotalNanoseconds / c); } Console.WriteLine($"{n}\t{best:F2}"); }
  static void Time(int ms) { Func<int, int> s = I1, i = new CC { F = 1 }.I; Func<int, int> ms10 = null, mi10 = null; for (int k = 0; k < 10; k++) { ms10 += I1; mi10 += new CC { F = k }.I; } D7 d7 = F7; Action ev = null; DF df = FF;
    Func<string, int, string> g = G<string>.N; var ie = new Base(); IFoo foo = ie;
    T("static", ms, n => { int x = 0; for (int k = 0; k < n; k++) x = s(x); return x; }); T("instance", ms, n => { int x = 0; for (int k = 0; k < n; k++) x = i(x); return x; }); T("static 7 args", ms, n => { long x = 0; for (int k = 0; k < n; k++) x = d7(x, 1, 2, 3, 4, 5, 6); return (int)x; }); T("static double", ms, n => { double x = 0; for (int k = 0; k < n; k++) x = df(1, 2, k, 3); return (int)x; });
    T("multicast 10 static", ms, n => { int x = 0; for (int k = 0; k < n; k++) x = ms10(x); return x; }); T("multicast 10 instance", ms, n => { int x = 0; for (int k = 0; k < n; k++) x = mi10(x); return x; }); }
}
