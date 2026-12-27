using System;
using System.Runtime.CompilerServices;
using System.Reflection;
public class P {
    public struct S6 { public int a; public short b; } public struct S12 { public long a; public int b; } struct G { public object o; public int i; public string s; }
    class T1 : Exception { public T1(string m) : base(m) {} } class T2 : Exception { public T2(string m) : base(m) {} } class T3 : Exception { public T3(string m) : base(m) {} }
    static string S(int i) => "s" + i;
    [MethodImpl(MethodImplOptions.NoInlining)] static void Th(int k, int x) { if (k == 1) throw new T1("a" + x); if (k == 2) throw new T2("b" + x); if (k == 3) throw new T3("c" + x); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long Fill(int n, long v) { long a=-1,b=-1,c=-1,d=-1,e=v; object o = n % 8 == 0 ? new byte[24] : null; long r = n == 0 ? v : Fill(n - 1, v * 3 + a); if (n == 24) GC.Collect(0); return r + a + b + c + d + e + (o == null ? 0 : 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static bool F(string m, int d) { Fill(d, 5); return m.Length > 0; }
    [MethodImpl(MethodImplOptions.NoInlining)] static S12 Mk(int i) => new S12 { a = i * 7L, b = i };
    [MethodImpl(MethodImplOptions.NoInlining)] static S6 M6(int i) => new S6 { a = i * 3, b = (short)-i };
    [MethodImpl(MethodImplOptions.NoInlining)]
    static string Esc(int i, int d) {
        string a = S(i), b = null; S6 s6 = M6(i); S12 s12 = Mk(i); G g = default; g.o = a; g.i = i; g.s = "g" + i; int n = 0; byte by = (byte)i; float f = i * .5f;
        try {
            try {
                try { try { Th(1, i); } finally { n++; b = a + n; s12 = Mk(i + n); Fill(d, n); Th(2, i + n); n = 1000; } }
                catch (T1) { n = -1; }
                finally { n += 10; g.i += n; by++; Fill(d / 2, n); }
            }
            catch (T2 e) when (F(e.Message, d) && s6.a == i * 3) { b += e.Message + s12.a; f += n; try { Th(3, i); } finally { n += 100; s6 = M6(i + 1); Fill(d, n); } }
        }
        catch (T3 e) when (g.o == (object)a && F(e.Message, d)) {
            try { Th(1, i + 1); } catch (T1 e1) when (F(e1.Message, 3)) { b += e1.Message; Fill(d, 1); }
            return a + b + e.Message + ":" + n + ":" + s6.a + "," + s6.b + ":" + s12.a + "," + s12.b + ":" + g.i + g.s + (string)g.o + ":" + by + ":" + f;
        }
        return "none" + n;
    }
    public static string Refl(int a, string b, long c, ref int r, out string o, S12 s) { r += a; o = b + c; Fill(24, a); return b + a + c + s.a; }
    static int Main(string[] av) {
        int d = int.Parse(av[0]), it = int.Parse(av[1]); ulong h = 14695981039346656037; string s = "";
        for (int i = 1; i <= it; i++) { s = Esc(i, d); foreach (char ch in s) h = (h ^ ch) * 1099511628211; if (i == 1) Console.WriteLine(s); }
        var m = typeof(P).GetMethod("Refl");
        for (int i = 1; i <= it; i++) { object[] p = { i, "x" + i, 5L * i, 7, null, Mk(i) }; s = (string)m.Invoke(null, p) + p[3] + p[4]; foreach (char ch in s) h = (h ^ ch) * 1099511628211; }
        Console.WriteLine(s); Console.WriteLine($"hash {h:x}"); return 100;
    }
}
