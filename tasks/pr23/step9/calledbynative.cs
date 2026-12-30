// Methods that native code calls (UnmanagedCallersOnly), while another thread collects.
using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Threading;
unsafe class P
{
    struct S { public object o; public int x; }
    static int s_n; static volatile bool s_stop;
    [UnmanagedCallersOnly] static int Add(int a, int b) { s_n++; return a + b; }
    [UnmanagedCallersOnly] static long Alloc(int a) { string s = new string('x', a & 15); object o = s; return s.Length + (o is string ? 1 : 0); }
    [UnmanagedCallersOnly] static void Nothing() { }
    [UnmanagedCallersOnly] static double Catch(double d) { try { if (d > 2) throw new InvalidOperationException(); return d; } catch (InvalidOperationException) { return -d; } }
    [UnmanagedCallersOnly] static int Nested(int a) { delegate* unmanaged<int, int, int> f = &Add; return a == 0 ? 0 : f(a, 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long Go(int k)
    {
        delegate* unmanaged<int, int, int> add = &Add; delegate* unmanaged<int, long> alloc = &Alloc; delegate* unmanaged<void> nothing = &Nothing;
        delegate* unmanaged<double, double> c = &Catch; delegate* unmanaged<int, int> nested = &Nested;
        long sum = add(k, 1) + alloc(k) + nested(k); nothing();
        if ((k & 63) == 0) sum += (long)c(k & 3);
        return sum;
    }
    static int Main(string[] args)
    {
        int n = args.Length > 0 ? int.Parse(args[0]) : 20000;
        var t = new Thread(() => { for (int c = 1; !s_stop; c++) { GC.Collect(0); if (c % 20 == 0) Thread.Sleep(1); else Thread.Yield(); } }); t.Start();
        long sum = 0; for (int i = 0; i < n; i++) sum += Go(i);
        // The constructor of an exception that native code creates is called through such a method too.
        int caught = 0; object o = "a"; for (int i = 0; i < n / 100; i++) { try { sum += ((int[])o).Length; } catch (InvalidCastException) { caught++; } }
        s_stop = true; t.Join();
        Console.WriteLine($"{sum} {s_n} {caught}"); return 100;
    }
}
