// DynamicMethods with changing signatures, called from interpreted code through a function pointer and a delegate, collected in between.
using System; using System.Reflection; using System.Reflection.Emit; using System.Runtime.CompilerServices;
public struct S3 { public long A, B, C; }
public static unsafe class Interpreted {
  [MethodImpl(MethodImplOptions.NoInlining)] public static int I2(void* p, int a, int b) => ((delegate*<int,int,int>)p)(a, b);
  [MethodImpl(MethodImplOptions.NoInlining)] public static double D2(void* p, double a, double b) => ((delegate*<double,double,double>)p)(a, b);
  [MethodImpl(MethodImplOptions.NoInlining)] public static long L3(void* p, S3 s, int a) => ((delegate*<S3,int,long>)p)(s, a);
  [MethodImpl(MethodImplOptions.NoInlining)] public static long L8(void* p, long a, long b, long c, long d, long e, long f, long g, long h) => ((delegate*<long,long,long,long,long,long,long,long,long>)p)(a, b, c, d, e, f, g, h);
  [MethodImpl(MethodImplOptions.NoInlining)] public static float F1(void* p, int a, float b) => ((delegate*<int,float,float>)p)(a, b);
  [MethodImpl(MethodImplOptions.NoInlining)] public static int DI2(Func<int,int,int> f, int a, int b) => f(a, b);
  [MethodImpl(MethodImplOptions.NoInlining)] public static double DD2(Func<double,double,double> f, double a, double b) => f(a, b);
  [MethodImpl(MethodImplOptions.NoInlining)] public static long DL3(Func<S3,int,long> f, S3 s, int a) => f(s, a);
  [MethodImpl(MethodImplOptions.NoInlining)] public static float DF1(Func<int,float,float> f, int a, float b) => f(a, b);
}
public static unsafe class Program {
  static readonly MethodInfo s_desc = typeof(DynamicMethod).GetMethod("GetMethodDescriptor", BindingFlags.NonPublic | BindingFlags.Instance);
  static readonly System.Collections.Generic.HashSet<nint> s_seen = new(); static int s_reused, s_bad, s_calls; static Module s_module = typeof(Program).Module;
  [MethodImpl(MethodImplOptions.NoInlining)] static DynamicMethod Make(int kind, int k) {
    Type[] a = kind switch { 0 => new[] { typeof(int), typeof(int) }, 1 => new[] { typeof(double), typeof(double) }, 2 => new[] { typeof(S3), typeof(int) }, 3 => new[] { typeof(long), typeof(long), typeof(long), typeof(long), typeof(long), typeof(long), typeof(long), typeof(long) }, _ => new[] { typeof(int), typeof(float) } };
    var dm = new DynamicMethod("dm" + kind + "_" + k, kind switch { 0 => typeof(int), 1 => typeof(double), 4 => typeof(float), _ => typeof(long) }, a, s_module, true); var il = dm.GetILGenerator();
    switch (kind) {
      case 0: il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Ldarg_1); il.Emit(OpCodes.Sub); il.Emit(OpCodes.Ldc_I4, k); il.Emit(OpCodes.Add); break;
      case 1: il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Ldarg_1); il.Emit(OpCodes.Sub); il.Emit(OpCodes.Ldc_R8, (double)k); il.Emit(OpCodes.Add); break;
      case 2: il.Emit(OpCodes.Ldarga_S, (byte)0); il.Emit(OpCodes.Ldfld, typeof(S3).GetField("C")); il.Emit(OpCodes.Ldarg_1); il.Emit(OpCodes.Conv_I8); il.Emit(OpCodes.Sub); il.Emit(OpCodes.Ldc_I8, (long)k); il.Emit(OpCodes.Add); break;
      case 3: il.Emit(OpCodes.Ldarg_0); for (int i = 1; i < 8; i++) { il.Emit(OpCodes.Ldarg, (short)i); il.Emit(OpCodes.Ldc_I8, (long)(i + 1)); il.Emit(OpCodes.Mul); il.Emit(OpCodes.Add); } il.Emit(OpCodes.Ldc_I8, (long)k); il.Emit(OpCodes.Add); break;
      default: il.Emit(OpCodes.Ldarg_1); il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Conv_R4); il.Emit(OpCodes.Sub); il.Emit(OpCodes.Ldc_R4, (float)(k & 1023)); il.Emit(OpCodes.Add); break; }
    il.Emit(OpCodes.Ret); return dm; }
  // closed static delegates: the first argument is bound
  [MethodImpl(MethodImplOptions.NoInlining)] static void Closed(int kind, int k) {
    bool d = kind % 2 == 1; Type t = d ? typeof(double) : typeof(int); var dm = new DynamicMethod("c" + k, t, new[] { typeof(string), t, t }, s_module, true); var il = dm.GetILGenerator();
    il.Emit(OpCodes.Ldarg_1); il.Emit(OpCodes.Ldarg_2); il.Emit(OpCodes.Sub); if (d) il.Emit(OpCodes.Ldc_R8, (double)k); else il.Emit(OpCodes.Ldc_I4, k); il.Emit(OpCodes.Add); il.Emit(OpCodes.Ret);
    nint q = ((RuntimeMethodHandle)s_desc.Invoke(dm, null)).Value; if (!s_seen.Add(q)) s_reused++;
    if (d) { var f = dm.CreateDelegate<Func<double,double,double>>("x"); for (int i = 0; i < 3; i++) Check(Interpreted.DD2(f, 9.5, 4) == 5.5 + k, "closed double"); }
    else { var f = dm.CreateDelegate<Func<int,int,int>>("x"); for (int i = 0; i < 3; i++) Check(Interpreted.DI2(f, 9, 4) == 5 + k, "closed int"); } }
  static void Check(bool ok, string what) { s_calls++; if (!ok && s_bad++ < 10) Console.WriteLine("WRONG " + what); }
  [MethodImpl(MethodImplOptions.NoInlining)] static void One(int kind, int k, int how) {
    var dm = Make(kind, k); S3 s = new() { A = 1, B = 2, C = 100 };
    if (how != 1) { nint p = ((RuntimeMethodHandle)s_desc.Invoke(dm, null)).GetFunctionPointer(); if (!s_seen.Add(p)) s_reused++;
      for (int i = 0; i < 3; i++) switch (kind) {
        case 0: Check(Interpreted.I2((void*)p, 9, 4) == 5 + k, "ptr int"); break;
        case 1: Check(Interpreted.D2((void*)p, 9.5, 4) == 5.5 + k, "ptr double"); break;
        case 2: Check(Interpreted.L3((void*)p, s, 7) == 93 + k, "ptr struct"); break;
        case 3: Check(Interpreted.L8((void*)p, 1, 2, 3, 4, 5, 6, 7, 8) == 204 + k, "ptr 8 long"); break;
        default: Check(Interpreted.F1((void*)p, 3, 4.5f) == 1.5f + (k & 1023), "ptr float"); break; } }
    if (how == 1) { nint q = ((RuntimeMethodHandle)s_desc.Invoke(dm, null)).Value; if (!s_seen.Add(q)) s_reused++; }
    if (how != 0) for (int i = 0; i < 3; i++) switch (kind) {
        case 0: Check(Interpreted.DI2(dm.CreateDelegate<Func<int,int,int>>(), 9, 4) == 5 + k, "del int"); break;
        case 1: Check(Interpreted.DD2(dm.CreateDelegate<Func<double,double,double>>(), 9.5, 4) == 5.5 + k, "del double"); break;
        case 2: Check(Interpreted.DL3(dm.CreateDelegate<Func<S3,int,long>>(), s, 7) == 93 + k, "del struct"); break;
        case 3: break;
        default: Check(Interpreted.DF1(dm.CreateDelegate<Func<int,float,float>>(), 3, 4.5f) == 1.5f + (k & 1023), "del float"); break; }
    GC.KeepAlive(dm); }
  public static int Main(string[] a) { if (a.Length > 2 && a[2] == "corelib") s_module = typeof(object).Module; // InterpMode=1 leaves DynamicMethods of CoreLib to the JIT
    int how = int.Parse(a[0]), n = int.Parse(a[1]); var r = new Random(1);
    for (int k = 0; k < n; k++) { if (how == 3) Closed(r.Next(5), k); else One(r.Next(5), k, how); if (k % 20 == 19) { GC.Collect(); GC.WaitForPendingFinalizers(); } }
    Console.WriteLine($"how {how}: calls {s_calls}, wrong {s_bad}, addresses used again {s_reused}"); return s_bad == 0 ? 100 : 1; }
}
