using System;
using System.Runtime.CompilerServices;
public class P {
    static long sink;
    struct Big { public long a,b,c,d,e,f,g,h; public object o; }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Thrower(int x) { if (x > 0) throw new InvalidOperationException("t" + x); }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static long Deep(int n, long a) {
        Big b = default; b.a = a; b.b = a * 3 + 1; b.c = ~a; b.d = a ^ 0x5555555555555555; b.e = -1; b.f = -2; b.g = unchecked((long)0xdeadbeefdeadbeef); b.h = n;
        b.o = (n % 16 == 0) ? new object[8] : null;
        long r = n == 0 ? 1 : Deep(n - 1, b.d + b.c);
        if (n % 64 == 0) GC.Collect(0);
        return r + b.a + b.b + b.c + b.d + b.e + b.f + b.g + b.h + (b.o == null ? 0 : ((object[])b.o).Length);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Mid(int x, int depth) {
        try { Thrower(x); }
        finally { sink += Deep(depth, x); }
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Outer(int i, int depth) {
        try { Mid(i, depth); return 0; }
        catch (InvalidOperationException e) when (e.Message == "t" + i) { sink += Deep(depth, i); return i; }
    }
    static int Main(string[] a) {
        int depth = int.Parse(a[0]); int iters = int.Parse(a[1]); long s = 0;
        for (int i = 1; i <= iters; i++) s += Outer(i, depth);
        Console.WriteLine($"sum {s} sink {sink}");
        return 100;
    }
}
