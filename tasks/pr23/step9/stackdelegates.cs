using System; using System.Diagnostics; using System.Runtime.CompilerServices; using System.Threading;
// Delegates the JIT may put on the stack: created and called in the same method, always or only on one path.
class C { public int k; public int M(int x) => x + k; public int N(int x) => x * k; public static int S(int x) => x - 1; public string Str(string s) => s + k; public virtual int V(int x) => x ^ k; }
class D : C { public override int V(int x) => x | k; }
class P {
  static int bad; static void Eq<T>(T a, T b, string n) { if (!Equals(a, b)) { bad++; Console.WriteLine($"WRONG {n}: {a} instead of {b}"); } }
  [MethodImpl(MethodImplOptions.NoInlining)] static int Always(C c, int x) { Func<int,int> f = c.M; return f(x); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int Either(C c, bool b, int x) { Func<int,int> f = b ? c.M : c.N; return f(x); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int EitherStatic(C c, bool b, int x) { Func<int,int> f = b ? c.M : C.S; return f(x); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int NewStatic(int x) { var f = new Func<int,int>(C.S); return f(x); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int NewEither(C c, bool b, int x) { var f = b ? new Func<int,int>(C.S) : new Func<int,int>(c.M); return f(x) + f(1); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int Param(C c, Func<int,int> g, bool b, int x) { Func<int,int> f = b ? c.M : g; return f(x); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int Capture(int k, int x) { int z = k * 2; Func<int,int> f = y => y + z; return f(x) + f(x + 1); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int CaptureEither(int k, int x, bool b) { int z = k * 2; Func<int,int> f = b ? (y => y + z) : (y => y - z); return f(x) + f(x + 1); }
  [MethodImpl(MethodImplOptions.NoInlining)] static string Text(C c, bool b, string s) { Func<string,string> f = b ? c.Str : (q => q + "!"); GC.KeepAlive(s); return f(s) + f("z"); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int Loop(C c, int n) { int r = 0; for (int i = 0; i < n; i++) { Func<int,int> f = (i & 1) == 0 ? c.M : c.N; r += f(i); } return r; }
  [MethodImpl(MethodImplOptions.NoInlining)] static int Null(C c, bool b, int x) { Func<int,int> f = b ? c.M : null; try { return f(x); } catch (NullReferenceException) { return -7; } }
  [MethodImpl(MethodImplOptions.NoInlining)] static int NullNoCatch(C c, bool b, int x) { Func<int,int> f = b ? c.M : null; return f(x); }
  // The optimizer knows that the delegate is null.
  [MethodImpl(MethodImplOptions.NoInlining)] static int KnownNull(bool b) { Func<int,int> f = b ? null : (x => x + 1); if (f != null) return 7; return f(3); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int Virt(C c, bool b, int x) { Func<int,int> f = b ? c.V : c.N; return f(x); }
  [MethodImpl(MethodImplOptions.NoInlining)] static decimal Big(bool b, decimal m) { decimal q = m + 1; Func<decimal,decimal> f = b ? (d => d + q) : (d => d * q); return f(m); }
  static long T(Func<int> a) { long best = long.MaxValue; for (int r = 0; r < 5; r++) { long t = Stopwatch.GetTimestamp(); a(); best = Math.Min(best, Stopwatch.GetTimestamp() - t); } return best; }
  [MethodImpl(MethodImplOptions.NoInlining)] static int LA(C c, int n) { int r = 0; for (int i = 0; i < n; i++) r += Always(c, i); return r; }
  [MethodImpl(MethodImplOptions.NoInlining)] static int LE(C c, int n) { int r = 0; for (int i = 0; i < n; i++) r += Either(c, (i & 1) == 0, i); return r; }
  [MethodImpl(MethodImplOptions.NoInlining)] static int LC(C c, int n) { int r = 0; for (int i = 0; i < n; i++) r += Capture(i, i); return r; }
  static int Main(string[] a) {
    if (a.Length > 0) { var q = new C { k = 3 }; for (int r = 0; r < 2; r++) { Console.WriteLine($"always {T(() => LA(q, 200000)) / 200000.0:F1}  either {T(() => LE(q, 200000)) / 200000.0:F1}  capture (2 calls) {T(() => LC(q, 200000)) / 200000.0:F1}"); } return 100; }
    int stop = 0; var th = new Thread(() => { while (Volatile.Read(ref stop) == 0) { GC.Collect(0); Thread.Sleep(1); } }); th.IsBackground = true; th.Start();
    for (int i = 0; i < 300; i++) {
      var c = new C { k = i }; var d = new D { k = i };
      Eq(Always(c, 5), 5 + i, "Always"); Eq(Either(c, true, 5), 5 + i, "Either 1"); Eq(Either(c, false, 5), 5 * i, "Either 0");
      Eq(EitherStatic(c, true, 5), 5 + i, "EitherStatic 1"); Eq(EitherStatic(c, false, 5), 4, "EitherStatic 0");
      Eq(NewStatic(5), 4, "NewStatic"); Eq(NewEither(c, true, 5), 4, "NewEither 1"); Eq(NewEither(c, false, 5), 6 + 2 * i, "NewEither 0");
      Eq(Param(c, d.V, true, 5), 5 + i, "Param 1"); Eq(Param(c, d.V, false, 5), 5 | i, "Param 0"); Eq(Param(c, C.S, false, 5), 4, "Param static");
      Eq(Capture(i, 5), 11 + 4 * i, "Capture"); Eq(CaptureEither(i, 5, true), 11 + 4 * i, "CaptureEither 1"); Eq(CaptureEither(i, 5, false), 11 - 4 * i, "CaptureEither 0");
      Eq(Text(c, true, "a"), "a" + i + "z" + i, "Text 1"); Eq(Text(c, false, "a"), "a!z!", "Text 0");
      int w = 0; for (int j = 0; j < 9; j++) w += (j & 1) == 0 ? j + i : j * i; Eq(Loop(c, 9), w, "Loop");
      Eq(Null(c, true, 5), 5 + i, "Null 1"); Eq(Null(c, false, 5), -7, "Null 0");
      Eq(NullNoCatch(c, true, 5), 5 + i, "NullNoCatch 1"); try { NullNoCatch(c, false, 5); Eq(1, 2, "NullNoCatch"); } catch (NullReferenceException) { }
      Eq(KnownNull(false), 7, "KnownNull 0"); try { KnownNull(true); Eq(1, 2, "KnownNull 1"); } catch (NullReferenceException) { }
      Eq(Virt(c, true, 5), 5 ^ i, "Virt c"); Eq(Virt(d, true, 5), 5 | i, "Virt d"); Eq(Virt(d, false, 5), 5 * i, "Virt 0");
      Eq(Big(true, i), (decimal)i + i + 1, "Big 1"); Eq(Big(false, i), (decimal)i * (i + 1), "Big 0");
    }
    Volatile.Write(ref stop, 1); Console.WriteLine(bad == 0 ? "PASS" : $"FAIL {bad}"); return bad == 0 ? 100 : 1;
  }
}
