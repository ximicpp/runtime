using System; using System.Runtime.CompilerServices; using System.Diagnostics;
interface I { int V(int a); } class B : I { public virtual int V(int a) => a + 1; public int N(int a) => a; } class D : B { public override int V(int a) => a * 3; } class Q : B, I { int I.V(int a) => a - 5; }
static class P {
  static int St(int a) => a + 2;
  [MethodImpl(MethodImplOptions.NoInlining)] static Func<int,int> CreateStatic() => new Func<int,int>(St);
  [MethodImpl(MethodImplOptions.NoInlining)] static Func<int,int> CreateInst(B b) => new Func<int,int>(b.N);
  [MethodImpl(MethodImplOptions.NoInlining)] static Func<int,int> CreateVirt(B b) => new Func<int,int>(b.V);
  [MethodImpl(MethodImplOptions.NoInlining)] static Func<int,int> CreateItf(I b) => new Func<int,int>(b.V);
  [MethodImpl(MethodImplOptions.NoInlining)] static long Virt(B[] b, int n) { long s = 0; for (int i = 0; i < n; i++) s += b[i & 3].V(i); return s; }
  [MethodImpl(MethodImplOptions.NoInlining)] static long Itf(I[] b, int n) { long s = 0; for (int i = 0; i < n; i++) s += b[i & 3].V(i); return s; }
  [MethodImpl(MethodImplOptions.NoInlining)] static long VirtM(B b, int n) { long s = 0; for (int i = 0; i < n; i++) s += b.V(i); return s; }
  [MethodImpl(MethodImplOptions.NoInlining)] static long ItfM(I b, int n) { long s = 0; for (int i = 0; i < n; i++) s += b.V(i); return s; }
  [MethodImpl(MethodImplOptions.NoInlining)] static long Del(Func<int,int> f, int n) { long s = 0; for (int i = 0; i < n; i++) s += f(i); return s; }
  static int Main(string[] a) {
    int n = a.Length > 0 ? int.Parse(a[0]) : 1000; B b = new D(); B c = new B(); var arr = new B[] { b, c, new Q(), b }; var ar2 = new I[] { b, c, new Q(), b };
    Console.WriteLine(CreateStatic()(4) + " " + CreateInst(b)(4) + " " + CreateVirt(b)(4) + " " + CreateVirt(c)(4) + " " + CreateItf(b)(4) + " " + CreateItf(new Q())(4));
    var fs = CreateStatic(); var fi = CreateInst(b); var fv = CreateVirt(b);
    for (int r = 0; r < 3; r++) { T("virt 1 type", () => VirtM(b, n), n); T("virt 3 types", () => Virt(arr, n), n); T("itf 1 type", () => ItfM(b, n), n); T("itf 3 types", () => Itf(ar2, n), n); T("del static", () => Del(fs, n), n); T("del inst", () => Del(fi, n), n); T("del virt", () => Del(fv, n), n); }
    return 100; }
  static void T(string s, Func<long> f, int n) { long t = Stopwatch.GetTimestamp(); long r = f(); double ns = (Stopwatch.GetTimestamp() - t) * 1e9 / Stopwatch.Frequency / n; Console.WriteLine(s + " " + r + (n > 100000 ? " " + ns.ToString("F1") : "")); } }
