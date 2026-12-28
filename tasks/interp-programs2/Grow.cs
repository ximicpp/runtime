using System; using System.Runtime.CompilerServices; using System.Threading;
// The interpreter's stack grows inside of a filter, a catch, a finally, and in calls from machine code (delegates, reflection, static constructors)
unsafe struct Big { public fixed long A[60]; }
class Program
{
    static long s; static int depth;
    [MethodImpl(MethodImplOptions.NoInlining)] static unsafe long Rec(int n, Big b) { b.A[n % 60 & 59] += n; if (n == 0) return S(ref b); long r = Rec(n - 1, b); return r * 3 + S(ref b); }
    static unsafe long S(ref Big b) { long t = 0; for (int i = 0; i < 60; i++) t = t * 7 + b.A[i]; return t; }
    [MethodImpl(MethodImplOptions.NoInlining)] static bool Filter(int n, Exception e) { s += Rec(n, default) + e.Message.Length; return (n & 1) == 0; }
    [MethodImpl(MethodImplOptions.NoInlining)] static void Throw(int n) { if (n == 0) throw new InvalidOperationException("x" + n); Throw(n - 1); s++; }
    static int Try(int n, int where)
    {
        int r = 0;
        try
        {
            try { try { Throw(n % 7); } finally { if ((where & 1) != 0) s += Rec(n, default); r += n; } }
            catch (InvalidOperationException e) when (Filter((where & 2) != 0 ? n : 1, e)) { r += 100; if ((where & 4) != 0) s += Rec(n + 1, default); }
        }
        catch (Exception e) { r += e.Message.Length; if ((where & 4) != 0) { s += Rec(n, default); Nested(n, where); } }
        return r;
    }
    static void Nested(int n, int where) { try { Throw(2); } catch (Exception) when (Try(n / 2, where & 3) > 0) { s ^= Rec(n / 3, default); } }
    class Lazy1<T> { public static readonly long V = Rec(3000, default) + typeof(T).Name.Length; }
    static long Run(int n)
    {
        s = 0; long sum = 0;
        for (int w = 0; w < 8; w++) { sum = sum * 31 + Try(n + (w & 1), w); sum += s; }
        Func<int, int, int> f = Try; sum += f(n, 7) + f(n + 1, 7); sum += (int)typeof(Program).GetMethod("Try", (System.Reflection.BindingFlags)40).Invoke(null, new object[] { n, 5 });
        int[] a = { 5, 3, 9, 1 }; Array.Sort(a, (x, y) => { s += Rec(n / 4, default); return x - y; }); return sum + s + a[0];
    }
    static int Main()
    {
        long all = 0;
        foreach (int n in new[] { 1, 10, 100, 700, 1500, 2300 })
            for (int i = 0; i < 4; i++) { long r = 0; Exception x = null; var t = new Thread(() => { try { r = Run(n); if (i == 2) GC.Collect(); r += Run(n + 1); } catch (Exception e) { x = e; } }, 64 << 20); t.Start(); t.Join(); if (x != null) { Console.WriteLine(x); return 1; } all = all * 17 + r; }
        all += Lazy1<int>.V + Lazy1<string>.V; Console.WriteLine($"sum {all}"); return 100;
    }
}
