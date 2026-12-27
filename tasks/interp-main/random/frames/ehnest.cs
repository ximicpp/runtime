using System;
using System.Runtime.CompilerServices;
public class P {
    static long sink; static object keep;
    struct Big { public long a,b,c,d,e,f,g,h; public object o; }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Thrower(int x) { if (x > 0) throw new InvalidOperationException("t" + x); }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static long Deep(int n, long a) {
        Big b = default; b.a = a; b.b = a * 3 + 1; b.c = ~a; b.d = a ^ 0x5555555555555555; b.e = -1; b.f = -2; b.g = unchecked((long)0xdeadbeefdeadbeef); b.h = n;
        b.o = (n % 16 == 0) ? new object[8] : null;
        long r = n == 0 ? 1 : Deep(n - 1, b.d + b.c);
        if (n % 32 == 0) GC.Collect(0);
        return r + b.a + b.b + b.c + b.d + b.e + b.f + b.g + b.h + (b.o == null ? 0 : ((object[])b.o).Length);
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static string S(int i) => "s" + i;
    [MethodImpl(MethodImplOptions.NoInlining)] static unsafe long Sum(byte* p, int n) { long s = 0; for (int i = 0; i < n; i++) s = s * 31 + p[i]; return s; }
    static int badfilter;
    // Everything in one frame: filter, three finallys, catch; locals of every kind live over all of them.
    [MethodImpl(MethodImplOptions.NoInlining)]
    static unsafe string Nest(int i, int depth, ref long acc, long l1, double d1) {
        string a = S(i), b = S(i + 1), c = S(i + 2); long x = l1 * i, y = x + 7; double d = d1 * i; float f = i; Big big = default; big.a = x; big.o = b; int k = i & 7;
        byte* mem = stackalloc byte[16 + i % 50]; for (int j = 0; j < 16; j++) mem[j] = (byte)(j * i);
        try {
            try {
                try {
                    try { Thrower(i); x = -1; }
                    finally { byte* m2 = null; acc += Deep(depth, x) + Sum(mem, 16); y += k; a = a + c; try { Thrower(i & 1); } catch (InvalidOperationException e2) when (Deep(3, i) != 0) { d += e2.Message.Length; } if (m2 != null) acc++; }
                }
                finally { acc += Deep(depth, y); d += f; big.b += y; b = b + a.Length; }
            }
            finally { GC.Collect(0); acc += Deep(depth / 2, (long)d); big.c = big.b ^ x; c = c + b; }
        }
        catch (InvalidOperationException e) when (Deep(depth, i) != 0 && e.Message == "t" + i && k == (i & 7)) {
            acc += Deep(depth, big.c) + Sum(mem, 16);
            return e.Message + a + b + c + x + ":" + y + ":" + d + ":" + f + ":" + big.a + ":" + big.b + ":" + big.c + ":" + (string)big.o + k;
        }
        return "no";
    }
    static int Main(string[] a) {
        int depth = int.Parse(a[0]); int iters = int.Parse(a[1]); long acc = 0; ulong h = 14695981039346656037;
        for (int i = 1; i <= iters; i++) { string s = Nest(i, depth, ref acc, 1234567 + i, 1.5); foreach (char ch in s) h = (h ^ ch) * 1099511628211; if (i == 1) Console.WriteLine(s); }
        Console.WriteLine($"hash {h:x} acc {acc}");
        return 100;
    }
}
