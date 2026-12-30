using System; using System.Runtime.CompilerServices; using System.Threading;
// Structs that a call takes directly from memory: the load must not move over a store, a call or another exception.
struct S4 { public int a; public override string ToString() => $"{a}"; }
struct S8 { public int a, b; public override string ToString() => $"{a},{b}"; }
struct S12 { public int a, b, c; public override string ToString() => $"{a},{b},{c}"; }
struct S3 { public byte a, b, c; public override string ToString() => $"{a},{b},{c}"; }
struct S16 { public object o; public long l; public override string ToString() => $"{o},{l}"; }
struct S40 { public long a; public string s; public double d; public object o; public long z; public override string ToString() => $"{a},{s},{d},{o},{z}"; }
struct R1 { public string s; public override string ToString() => s; }
class B<T> { public T v; public static T st; public volatile object lockObj = new object(); public virtual string V(T x, int i) => "B" + x + i; }
class D<T> : B<T> { public override string V(T x, int i) => "D" + x + i; }
interface I<T> { string M(T a, T b); }
class E1 : Exception { }
class Q<T> : I<T> {
  const MethodImplOptions NI = MethodImplOptions.NoInlining;
  static T one, two; static T[] arr = new T[3]; static B<T> obj = new B<T>(), nul; static string log;
  [MethodImpl(NI)] static string F(T a, T b) => a + "|" + b;
  [MethodImpl(NI)] static string F3(int i, T a, long l, T b, T c) => i + "|" + a + "|" + l + "|" + b + "|" + c;
  [MethodImpl(NI)] static string G(T a, int i) => a + "#" + i;
  public string M(T a, T b) => "M" + a + "|" + b;
  [MethodImpl(NI)] static int Set(T v) { one = v; obj.v = v; B<T>.st = v; arr[0] = v; arr[1] = v; return 5; }
  [MethodImpl(NI)] static T SetT(T v) { Set(v); return v; }
  [MethodImpl(NI)] static int Throw() { log += "T"; throw new E1(); }
  [MethodImpl(NI)] static T ThrowT() { log += "T"; throw new E1(); }
  [MethodImpl(NI)] static int Log(int i) { log += i; return i; }
  static string Try(Func<string> f) { log = ""; try { return f() + log; } catch (Exception e) { return e.GetType().Name + log; } }
  static void Reset(T a, T b) { one = a; two = b; obj.v = a; B<T>.st = a; arr = new T[3]; arr[0] = a; arr[1] = b; }
  // loads before a call or a store that changes the value
  [MethodImpl(NI)] static string A1(T v) => G(one, Set(v));
  [MethodImpl(NI)] static string A2(T v) => F(one, SetT(v));
  [MethodImpl(NI)] static string A3(T v) => F(obj.v, SetT(v));
  [MethodImpl(NI)] static string A4(T v) => F(arr[0], SetT(v));
  [MethodImpl(NI)] static string A5(T v) => F(B<T>.st, SetT(v));
  [MethodImpl(NI)] static string A6(T v, ref T r) => F(r, r = v);
  [MethodImpl(NI)] static string A7(T v, ref T r) { T old = r; r = v; return F(old, r); }
  [MethodImpl(NI)] static string A8(T v) { T old = arr[1]; arr[1] = v; return F(old, arr[1]); }
  [MethodImpl(NI)] static string A9(T v, T[] a, int i) => F3(i, a[i], i++, a[i], a[--i]);
  [MethodImpl(NI)] static string Aa(T v) { T x = one; one = v; T y = one; one = x; return F(x, y) + F(one, two); }
  // the same place for the result and the argument
  [MethodImpl(NI)] static T Id(T a, T b, bool f) => f ? a : b;
  [MethodImpl(NI)] static string Ab() { one = Id(one, two, false); two = Id(two, one, true); obj.v = Id(obj.v, one, true); arr[1] = Id(arr[0], arr[1], true); return F(one, two) + F(obj.v, arr[1]); }
  // order of the exceptions
  [MethodImpl(NI)] static string N1(B<T> b) => G(b.v, Throw());
  [MethodImpl(NI)] static string N2(B<T> b) => F(ThrowT(), b.v);
  [MethodImpl(NI)] static string N3(B<T> b, T[] a, int i) => F(a[i], b.v);
  [MethodImpl(NI)] static string N4(B<T> b, T[] a, int i) => F(b.v, a[i]);
  [MethodImpl(NI)] static string N5(B<T> b) => G(b.v, Log(3));
  [MethodImpl(NI)] static string N6(T[] a, int i) => G(a[i], Log(4));
  [MethodImpl(NI)] static string N7(T[] a, int i) => b0.V(a[i], Log(i));
  [MethodImpl(NI)] static string N8(B<T> b, T[] a, int i) => b.V(a[i], i);   // null object and bad index: the index first
  [MethodImpl(NI)] static string N9(I<T> b, T[] a, int i) => b.M(a[i], one);
  [MethodImpl(NI)] static string Na(Func<T, T, string> f, T[] a, int i) => f(a[i], one);
  [MethodImpl(NI)] static string Nb(Func<T, int, string> f, B<T> b, ref int k) => f(b.v, k = 9);
  [MethodImpl(NI)] static string Nc(B<T> b) { try { return F(b.v, one); } catch (NullReferenceException) { return "N" + F(two, one); } }
  static B<T> b0 = new D<T>();
  [MethodImpl(NI)] static unsafe string P1(ref T r, int i) => F(Unsafe.Add(ref r, i), Unsafe.ReadUnaligned<T>(ref Unsafe.As<T, byte>(ref r)));
  public static void Run(string n, T a, T b, T c) {
    void W(string k, Func<string> f) { Reset(a, b); string s = Try(f); Console.WriteLine($"{n} {k}: {s} / {Try(() => F3(1, one, 2, obj.v, arr[0]) + F(arr[1], two))}"); }
    T loc = a; int k0 = 1; var q = new Q<T>();
    W("A1", () => A1(c)); W("A2", () => A2(c)); W("A3", () => A3(c)); W("A4", () => A4(c)); W("A5", () => A5(c)); W("A6", () => A6(c, ref one)); W("A6a", () => A6(c, ref arr[0])); W("A7", () => A7(c, ref obj.v));
    W("A8", () => A8(c)); W("A9", () => A9(c, arr, 1)); W("A9x", () => A9(c, arr, 2)); W("Aa", () => Aa(c)); W("Ab", Ab);
    W("N1", () => N1(null)); W("N1o", () => N1(obj)); W("N2", () => N2(null)); W("N3", () => N3(null, arr, 1)); W("N3x", () => N3(null, arr, 9)); W("N3n", () => N3(null, null, 1)); W("N4", () => N4(null, arr, 9)); W("N4o", () => N4(obj, arr, -1));
    W("N5", () => N5(null)); W("N6", () => N6(arr, 3)); W("N6n", () => N6(null, 0)); W("N7", () => N7(arr, 1)); W("N7x", () => N7(arr, 7)); W("N8", () => N8(null, arr, 5)); W("N8n", () => N8(null, arr, 0)); W("N9", () => N9(q, arr, 1)); W("N9x", () => N9(null, arr, 4)); W("N9n", () => N9(null, arr, 1));
    W("Na", () => Na(F, arr, 1)); W("Nax", () => Na(null, arr, 4)); W("Nan", () => Na(null, arr, 1)); W("Nb", () => Nb(G, null, ref k0) + k0); W("Nbk", () => "" + k0); W("Nc", () => Nc(null)); W("Nco", () => Nc(obj)); W("P1", () => P1(ref arr[0], 1));
  }
}
class P { static int Main(string[] a) {
  int stop = 0; var th = new Thread(() => { while (Volatile.Read(ref stop) == 0) { GC.Collect(0); Thread.Sleep(1); } }); th.IsBackground = true; if (a.Length > 0) th.Start();
  for (int i = 0; i < 3; i++) {
    Q<S4>.Run("S4", new S4 { a = 1 }, new S4 { a = 2 }, new S4 { a = 3 }); Q<S8>.Run("S8", new S8 { a = 1, b = -1 }, new S8 { a = 2 }, new S8 { a = 3, b = 9 }); Q<S12>.Run("S12", new S12 { a = 1, c = 5 }, new S12 { a = 2 }, new S12 { a = 3, b = 9 });
    Q<S3>.Run("S3", new S3 { a = 1, c = 5 }, new S3 { a = 2 }, new S3 { a = 3, b = 9 }); Q<S16>.Run("S16", new S16 { o = "x", l = 5 }, new S16 { l = 2 }, new S16 { o = 3 }); Q<R1>.Run("R1", new R1 { s = "x" }, new R1 { }, new R1 { s = "z" });
    Q<S40>.Run("S40", new S40 { a = 1, s = "s", o = 'c', z = 5 }, new S40 { a = 2, d = 2.5 }, new S40 { a = 3, s = "t", z = 9 }); Q<decimal>.Run("dec", 1.5m, 2, 3); Q<Guid>.Run("guid", default, new Guid(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11), new Guid(9, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11));
    Q<(string, int)>.Run("tup", ("a", 1), ("b", 2), ("c", 3)); Q<System.Numerics.Vector3>.Run("v3", new(1, 2, 3), new(4), new(5)); Q<System.Numerics.Vector4>.Run("v4", new(1, 2, 3, 4), new(4), new(5)); }
  Volatile.Write(ref stop, 1); return 100; } }
