using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Threading;
unsafe static class P { static int cnt; static object keep;
  [UnmanagedCallersOnly] static int Cb(int x) { cnt++; object o = new object(); keep = o; return x + (o == null ? 1 : 2); }
  [UnmanagedCallersOnly] static long Rec(int n) { if (n == 0) return 7; string s = new string('a', n); long r = ((delegate* unmanaged<int, long>)&Rec)(n - 1); return r + s.Length; }
  [UnmanagedCallersOnly] static double Dv(double a, int b, byte c) => a * b + c;
  [MethodImpl(MethodImplOptions.NoInlining)] static long Loop(int n) { delegate* unmanaged<int, int> f = &Cb; delegate* unmanaged<double, int, byte, double> g = &Dv; long r = 0; for (int i = 0; i < n; i++) { r += f(i); r += (long)g(i, 2, 3); if (i % 16 == 0) r += ((delegate* unmanaged<int, long>)&Rec)(5); } return r; }
  static int Main(string[] a) { int n = a.Length > 0 ? int.Parse(a[0]) : 2000; int stop = 0; long gcs = 0; var th = new Thread(() => { while (Volatile.Read(ref stop) == 0) { GC.Collect(0); gcs++; Thread.Sleep(0); } }) { IsBackground = true }; th.Start();
    long r = Loop(n); Volatile.Write(ref stop, 1); th.Join(); long e = 0; for (int i = 0; i < n; i++) { e += i + 2 + (long)(i * 2.0 + 3); if (i % 16 == 0) e += 7 + 15; }
    Console.WriteLine(r == e ? "PASS" : $"WRONG {r} {e}");  return r == e ? 100 : 1; } }
