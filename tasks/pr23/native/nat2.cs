using System; using System.Reflection; using System.Reflection.Emit; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Threading;
enum E8 : byte { A = 3, B = 200 }
static unsafe class WithCctor { static readonly string s_x; static WithCctor() { Console.WriteLine("cctor"); s_x = "x"; } [DllImport("nat2lib")] public static extern int add(int a, int b); }
static unsafe class CctorThrows { static CctorThrows() { throw new InvalidOperationException("cctor"); } [DllImport("nat2lib")] public static extern int add(int a, int b); }
unsafe struct Table { public delegate* unmanaged<int, int, int> add; public delegate* unmanaged<byte, int> ident; }
class Fields { public byte b = 200; public sbyte sb = -5; public short s = -3000; public ushort us = 60000; public bool f = true; public E8 e = E8.B; }
unsafe class P {
  const MethodImplOptions NI = MethodImplOptions.NoInlining; const string L = "nat2lib";
  [DllImport(L, EntryPoint = "ident")] public static extern int iu1(byte v); [DllImport(L, EntryPoint = "ident")] public static extern int ii1(sbyte v); [DllImport(L, EntryPoint = "ident")] public static extern int iu2(ushort v); [DllImport(L, EntryPoint = "ident")] public static extern int ii2(short v); [DllImport(L, EntryPoint = "ident")] public static extern int ie(E8 v);
  [DllImport(L, EntryPoint = "ident"), SuppressGCTransition] public static extern int iu1s(byte v);
  [DllImport(L)] public static extern long many(byte a, sbyte b, short c, ushort d, byte e, sbyte f, short g, ushort h); [DllImport(L)] public static extern int add(int a, int b); [DllImport(L)] public static extern double fadd(float a, double b); [DllImport(L)] public static extern void* ptr(void* p, int n);
  [DllImport(L)] public static extern int callback(delegate* unmanaged<int, int> f, int v); [DllImport(L, EntryPoint = "ident64")] static extern long ident64(long v); [DllImport(L, EntryPoint = "add"), SuppressGCTransition] public static extern int adds(int a, int b);
  static string log = ""; [MethodImpl(NI)] static int T(int v) { log += v + ","; return v; }
  [MethodImpl(NI)] static void Small(int x, Fields f, byte[] a, byte pb, short ps) {
    Console.WriteLine($"{iu1((byte)x)} {ii1((sbyte)x)} {iu2((ushort)x)} {ii2((short)x)} {ie((E8)x)} {iu1s((byte)x)} {iu1((byte)(x >> 3))} {ii2((short)(x * 7))} {iu1((byte)(x + pb))}");
    Console.WriteLine($"{iu1(f.b)} {ii1(f.sb)} {ii2(f.s)} {iu2(f.us)} {ie(f.e)} {iu1(a[1])} {iu1((byte)a.Length)} {iu1(pb)} {ii2(ps)} {iu1(*(byte*)&f)}".Substring(0, 30));
    pb += 100; ps -= 30000; Console.WriteLine($"{iu1(pb)} {ii2(ps)} {iu1((byte)(pb << 1))}"); byte l = (byte)(x * 3); l++; Console.WriteLine($"{iu1(l)} {many((byte)x, (sbyte)x, (short)x, (ushort)x, l, (sbyte)l, (short)(x + 1), (ushort)(x - 1))}"); }
  [MethodImpl(NI)] static delegate* unmanaged<int, int, int> F(delegate* unmanaged<int, int, int> f) { T(99); return f; }
  [MethodImpl(NI)] static void Order(delegate* unmanaged<int, int, int> f, Table* t) { int r = add(T(1), add(T(2), T(3))) + F(f)(T(4), T(5)) + t->add(T(6), t->ident(7)); add(1, 2); iu1(3); f(4, 5); Console.WriteLine(r + " " + log); }
  [MethodImpl(NI)] static T Shared<T>(T v, delegate* unmanaged<int, int, int> f, int n) { T[] a = new T[f(0, n)]; for (int i = 0; i < a.Length; i++) a[i] = v; if (a.Length > 3) GC.Collect(); return a[adds(0, n - 1)]; }
  [MethodImpl(NI)] static long Alloc(int n, int k) { byte* p = stackalloc byte[n]; long* q = stackalloc long[k]; long s = 0; for (int i = 0; i < n; i++) s += p[i]; p[n - 1] = 1; q[k - 1] = 2; if (k == 77) throw new Exception("k"); return s + p[n - 1] + q[k - 1] + ((long)p & 7) + ((long)q & 7); }
  [MethodImpl(NI), SkipLocalsInit] static long AllocS(int n) { int* p = stackalloc int[n]; p[0] = n; p[n - 1] += 0; return p[0]; }
  [MethodImpl(NI)] static long AllocLoop(int n) { long s = 0; for (int i = 1; i < n; i++) { int* p = stackalloc int[i]; s += p[i - 1]; p[i - 1] = i; s += p[i - 1]; } return s; }
  [MethodImpl(NI)] static (long, long, long) AllocVt(int n) { long* p = stackalloc long[n]; p[n - 1] = 5; return (p[0], p[n - 1], n); }
  [MethodImpl(NI)] static void AllocVoid(int n, ref long r) { Span<long> p = stackalloc long[n]; p.Fill(3); foreach (long l in p) r += l; }
  [MethodImpl(NI)] static int Rec(int d) { byte* p = stackalloc byte[100 + d]; p[d] = (byte)d; int r = d == 0 ? 0 : Rec(d - 1); return r + p[d]; }
  [UnmanagedCallersOnly] static int Back(int v) { try { GC.Collect(); return Rec(v) + (int)Alloc(50, 3); } catch { return -1; } }
  static string Ex(Func<object> f) { try { return f().ToString(); } catch (Exception e) { return e.GetType().Name + (e.InnerException != null ? "/" + e.InnerException.GetType().Name : ""); } }
  [MethodImpl(NI)] static int C1() => WithCctor.add(1, 2); [MethodImpl(NI)] static int C2() => CctorThrows.add(1, 2);
  static object Narrow(MethodInfo target, Type param, bool calli, IntPtr f) { var d = new DynamicMethod("N", typeof(int), new[] { typeof(int) }, typeof(P).Module, true); var g = d.GetILGenerator(); g.Emit(OpCodes.Ldarg_0); if (calli) { g.Emit(OpCodes.Ldc_I8, (long)f); g.Emit(OpCodes.Conv_I); g.EmitCalli(OpCodes.Calli, CallingConvention.Cdecl, typeof(int), new[] { param }); } else g.Emit(OpCodes.Call, target); g.Emit(OpCodes.Ret); return ((Func<int, int>)d.CreateDelegate(typeof(Func<int, int>)))(0x12345); }
  static void Main(string[] args) {
    IntPtr h = NativeLibrary.Load(L, typeof(P).Assembly, null); var f = (delegate* unmanaged<int, int, int>)NativeLibrary.GetExport(h, "add"); Table t; t.add = f; t.ident = (delegate* unmanaged<byte, int>)NativeLibrary.GetExport(h, "ident");
    Small(0x1F5, new Fields(), new byte[] { 1, 250 }, 180, -20000); Order(f, &t); Console.WriteLine(Shared("s", f, 5) + Shared(7, f, 3) + Shared<object>(null, f, 4)); Console.WriteLine(Ex(() => Shared("s", f, -1))); Console.WriteLine(Ex(() => Shared<object>("s", f, int.MaxValue)));
    long s = 0; for (int i = 0; i < 200000; i++) { s += Alloc(1 + i % 5000, 1 + i % 70); if (i % 1000 == 0) s += AllocLoop(20) + AllocS(1 + i % 300) + AllocVt(1 + i % 90).Item2 + Rec(i % 200); AllocVoid(1 + i % 10, ref s); } Console.WriteLine(s);
    for (int i = 0; i < 2000; i++) Ex(() => Alloc(100000, 77)); Console.WriteLine(Ex(() => Alloc(3, 77))); Console.WriteLine(callback(&Back, 60)); Console.WriteLine(GC.GetTotalMemory(true) < 50000000); Console.WriteLine(Environment.WorkingSet < 1000000000);
    Console.WriteLine(fadd(1.5f, 2.25)); int x = 5; Console.WriteLine((long)ptr(&x, 8) - (long)&x); Console.WriteLine(Ex(() => C1())); Console.WriteLine(Ex(() => C2())); Console.WriteLine(Ex(() => C2()));
    if (args.Length > 0) foreach (var (n, p) in new[] { ("iu1", typeof(byte)), ("ii1", typeof(sbyte)), ("iu2", typeof(ushort)), ("ii2", typeof(short)) }) Console.WriteLine($"narrow {n}: {(int)Narrow(typeof(P).GetMethod(n), p, false, 0):x} {(int)Narrow(null, p, true, NativeLibrary.GetExport(h, "ident")):x}");
  } }
