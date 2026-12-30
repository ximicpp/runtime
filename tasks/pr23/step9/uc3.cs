using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Diagnostics; using System.Threading;
unsafe class P { struct S24 { public long a, b, c; } [StructLayout(LayoutKind.Sequential)] struct S16 { public double x; public int y; } const MethodImplOptions NI = MethodImplOptions.NoInlining; static object s_o = "k"; static int s_n;
 [UnmanagedCallersOnly] static int Add(int a, int b) => a + b;
 [UnmanagedCallersOnly] static S24 Big(long a, S24 s, byte b, short c, float f, double d, long e, long g, long h) { GC.KeepAlive(new object()); return new S24 { a = a + s.c, b = b + c + (long)(f * 2) + (long)d, c = e + g * h }; }
 [UnmanagedCallersOnly] static S16 Mid(S16 s, int k) { s.x += k; s.y -= k; return s; }
 [UnmanagedCallersOnly] static sbyte Small(sbyte a, ushort b) => (sbyte)(a + b);
 [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvSuppressGCTransition) })] static int X(int a) => a;
 [UnmanagedCallersOnly] static int Loop(int n) { string s = ""; for (int i = 0; i < n; i++) { s += (char)('a' + i % 26); if (i % 7 == 0) GC.Collect(0); } s_o = s; return s.Length; }
 [UnmanagedCallersOnly] static int Fin(int n) { int r = 0; try { r = 1; if (n == 1) return 5; r = 100 / n; } catch (DivideByZeroException) { r = 7; } finally { s_n++; } return r; }
 [UnmanagedCallersOnly] static int Multi(int n) { if (n == 0) return 1; if (n == 1) return 2; if (n < 0) { for (; ; ) { if (++n > 0) return n; } } return n * 3; }
 [UnmanagedCallersOnly] static int CmpI(int* a, int* b) => *a - *b;
 [DllImport("libc", EntryPoint = "qsort")] static extern void qsortU(void* p, nint n, nint size, delegate* unmanaged<int*, int*, int> cmp); [DllImport("ucrtbase", EntryPoint = "qsort")] static extern void qsortW(void* p, nint n, nint size, delegate* unmanaged<int*, int*, int> cmp);
 static void qsort(void* p, nint n, nint size, delegate* unmanaged<int*, int*, int> cmp) { if (OperatingSystem.IsWindows()) qsortW(p, n, size, cmp); else qsortU(p, n, size, cmp); }
 [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Cmp(int* a, int* b); [DllImport("libc", EntryPoint = "qsort")] static extern void qsortDU(void* p, nint n, nint size, Cmp cmp); [DllImport("ucrtbase", EntryPoint = "qsort")] static extern void qsortDW(void* p, nint n, nint size, Cmp cmp);
 static void qsortD(void* p, nint n, nint size, Cmp cmp) { if (OperatingSystem.IsWindows()) qsortDW(p, n, size, cmp); else qsortDU(p, n, size, cmp); }
 [MethodImpl(NI)] static int CallAdd(delegate* unmanaged<int, int, int> f, int i) => f(i, 1);
 static int Main() {
  delegate* unmanaged<int, int, int> add = &Add; delegate* unmanaged<long, S24, byte, short, float, double, long, long, long, S24> big = &Big; delegate* unmanaged<S16, int, S16> mid = &Mid; delegate* unmanaged<sbyte, ushort, sbyte> small = &Small; delegate* unmanaged<int, int> loop = &Loop, fin = &Fin, multi = &Multi;
  for (int k = 0; k < 3; k++) { var r = big(1 + k, new S24 { a = 1, b = 2, c = 3 }, 255, -5, 1.5f, 9.9, 100, 200, 300); var m = mid(new S16 { x = 1.5, y = 9 }, k); Console.WriteLine($"{add(k, 5)} {r.a} {r.b} {r.c} {m.x} {m.y} {small(-100, (ushort)(k * 60000))} {loop(50 + k)} {s_o} {fin(0)} {fin(1)} {fin(k + 2)} {s_n} {multi(0)} {multi(1)} {multi(-5)} {multi(9)}"); }
  var arr = new int[2000]; var rnd = new Random(1); for (int i = 0; i < arr.Length; i++) arr[i] = rnd.Next(100000); var a2 = (int[])arr.Clone(); fixed (int* p = arr) qsort(p, arr.Length, 4, &CmpI); int bad = 0; for (int i = 1; i < arr.Length; i++) if (arr[i - 1] > arr[i]) bad++; fixed (int* p = a2) qsortD(p, a2.Length, 4, (a, b) => { if ((*a & 255) == 0) GC.Collect(0); return *a - *b; }); Console.WriteLine($"{bad} {arr.AsSpan().SequenceEqual(a2)}");
  var th = new Thread(() => { delegate* unmanaged<int, int> l2 = &Loop; for (int i = 0; i < 30; i++) l2(30); }); th.Start(); for (int i = 0; i < 30; i++) loop(40); th.Join();
  double best = 1e9; for (int r = 0; r < 7; r++) { var sw = Stopwatch.StartNew(); for (int i = 0; i < 100000; i++) CallAdd(add, i); best = Math.Min(best, sw.Elapsed.TotalNanoseconds / 100000); }  return 100; } }
