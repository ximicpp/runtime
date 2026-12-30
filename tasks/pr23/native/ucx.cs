// exceptions and threads at methods that native code calls
using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Threading;
unsafe class P { static int n; static long sink; class Fz { ~Fz() { Interlocked.Increment(ref n); } }
 [DllImport("natxlib")] static extern int through(delegate* unmanaged<int, int> f, int a); [DllImport("natxlib")] static extern int many(delegate* unmanaged<int, int> f, int threads, int times); [DllImport("natxlib")] static extern int deep(delegate* unmanaged<int, int> f, int a);
 [DllImport("natxlib", SetLastError = true)] static extern int seterr(delegate* unmanaged<int, int> f, int a);
 [UnmanagedCallersOnly] static int Inner(int a) { try { if (a % 3 == 1) throw new InvalidOperationException("x" + a); return a; } catch (InvalidOperationException e) { return e.Message.Length + a; } finally { sink++; } }
 [UnmanagedCallersOnly] static int Filt(int a) { try { return 100 / (a % 5); } catch (Exception e) when (e is DivideByZeroException && a > 2) { return -a; } catch (Exception) { return -1; } }
 [UnmanagedCallersOnly] static int Nest(int a) { int r = 0; try { if (a > 0) r = through(&Nest, a - 1); if (a == 3) throw new Exception("n"); } catch (Exception e) { r += e.Message.Length * 10; } return r + a; }
 [UnmanagedCallersOnly] static int Escape(int a) { if (a == 7) throw new InvalidOperationException("escapes " + a); return a; }
 [UnmanagedCallersOnly] static int EscFin(int a) { try { if (a == 7) throw new InvalidOperationException("escapes " + a); } finally { Console.WriteLine("finally"); } return a; }
 [UnmanagedCallersOnly] static int Alloc(int a) { object[] k = new object[8]; for (int i = 0; i < 40; i++) k[i & 7] = new byte[64 + i]; return ((byte[])k[7]).Length + a; }
 [UnmanagedCallersOnly] static int Last(int a) { Marshal.SetLastSystemError(a + 1); return a; }
 [ThreadStatic] static int t_c; [UnmanagedCallersOnly] static int Tls(int a) { t_c += a; Thread.CurrentThread.Name ??= "native"; return t_c + Thread.CurrentThread.Name.Length; }
 [UnmanagedCallersOnly] static int So(int a) { return a <= 0 ? 0 : 1 + ((delegate* unmanaged<int, int>)&So)(a - 1); }
 static class Late { public static int v = Init(); static int Init() { Console.WriteLine("cctor"); return 5; } [UnmanagedCallersOnly] public static int Get(int a) => v + a; }
 static int Main(string[] args) { string m = args[0];
  if (m == "ok") { for (int i = 0; i < 12; i++) Console.WriteLine($"{through(&Inner, i)} {through(&Filt, i)} {through(&Nest, i % 5)} {through(&Alloc, i)} {through(&Tls, i)} {deep(&Inner, i)}"); Console.WriteLine($"{seterr(&Last, 4)} {Marshal.GetLastPInvokeError()} {through(&So, 300)}"); Console.WriteLine($"{through(&Late.Get, 1)} {sink}"); }
  if (m == "threads") { int stop = 0; var th = new Thread(() => { while (Volatile.Read(ref stop) == 0) { GC.Collect(); Thread.Sleep(1); } }); th.Start(); long s = 0; for (int i = 0; i < 6; i++) { s += many(&Alloc, 6, 200); s += many(&Inner, 4, 60); s += many(&Tls, 4, 20); s += many(&Filt, 4, 40); } Volatile.Write(ref stop, 1); th.Join(); Console.WriteLine(s); }
  if (m == "escape") { try { Console.WriteLine(through(&Escape, 7)); } catch (Exception e) { Console.WriteLine("caught " + e.Message); } }
  if (m == "escfin") { try { Console.WriteLine(through(&EscFin, 7)); } catch (Exception e) { Console.WriteLine("caught " + e.Message); } finally { Console.WriteLine("main finally"); } }
  if (m == "calli") { delegate* unmanaged<int, int> f = &Escape; try { Console.WriteLine(f(7)); } catch (Exception e) { Console.WriteLine("caught " + e.Message); } }
  if (m == "thread") { many(&Escape, 1, 8); Console.WriteLine("not reached"); }
  Console.WriteLine("end"); return 100; } }
