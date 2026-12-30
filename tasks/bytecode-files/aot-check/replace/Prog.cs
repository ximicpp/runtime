// The file with the bytecode is overwritten and deleted while the program runs. It was read into memory, so nothing changes.
using System; using System.IO; using System.Collections.Generic; using System.Runtime.CompilerServices;
static class P
{
    static uint h = 2166136261; static void A(long v) { h = (h ^ (uint)v) * 16777619; h ^= (uint)(v >> 32); }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F0(int n) { int s = 0; for (int i = 0; i < n; i++) s += i * i; return s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(int n) { var d = new Dictionary<int, string>(); for (int i = 0; i < n; i++) d[i] = "v" + i; int s = 0; foreach (var k in d) s += k.Key * k.Value.Length; return s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long F2(int n) { var l = new List<long>(); for (int i = 0; i < n; i++) l.Add((long)i << 20); l.Reverse(); long s = 0; for (int i = 0; i < n; i++) s = s * 31 + l[i]; return s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(int n) { try { if (n > 3) throw new InvalidOperationException("x" + n); return 1; } catch (InvalidOperationException e) { return e.Message.Length; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static double F4(int n) { double x = 1; for (int i = 1; i < n; i++) x = x * 1.01 + 1.0 / i; return x; }
    static int Main(string[] a)
    {
        A(F0(100)); A(F1(20)); string file = a.Length > 0 ? a[0] : null; string note = "no file";
        if (file != null && File.Exists(file)) { int n = (int)new FileInfo(file).Length; File.WriteAllBytes(file, new byte[n]); GC.Collect(); A(F2(50)); File.Delete(file); note = File.Exists(file) ? "still there" : "overwritten, deleted"; } else A(F2(50));
        A(F3(9)); A(BitConverter.DoubleToInt64Bits(F4(300))); for (int i = 0; i < 700; i++) A(F0(i) + F1(3) + F3(i));
        Console.WriteLine(h); Console.Error.WriteLine(note); return 100;
    }
}
