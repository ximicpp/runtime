// Shared part of the random programs for number 44. In Q.dll.
using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading; using System.Threading.Tasks;
public class Ctx { public int X; public int[] Null; public int[] Arr = new int[3]; public object O; }
public class E1 : Exception { public int V; public E1(int v) { V = v; } }
public class E2 : E1 { public E2(int v) : base(v) { } }
public struct Big { public string A; public long B; public object C; public Guid D; public string E; public override string ToString() => $"{A},{B},{C},{D},{E}"; }
public struct Bytes { public byte X, Y, Z; public override string ToString() => $"{X},{Y},{Z}"; }
public struct Pair<T> { public T A; public int B; public override string ToString() => $"{A},{B}"; }
public abstract class Slot { public static Slot[] T; public abstract Task<string> Go(Ctx c, int v); public abstract string GoS(Ctx c, int v); }
public static class H
{
    const MethodImplOptions NI = MethodImplOptions.NoInlining;
    public static int Hits, Moves, Catches; [ThreadStatic] static List<object> t_keep; public static readonly List<int> One = new List<int> { 1 };
    [MethodImpl(NI)] public static void Move()
    {
        var keep = t_keep ??= new List<object>(); int n = Interlocked.Increment(ref Moves);
        for (int i = 0; i < 60; i++) { var a = new byte[40 + i % 50]; if (i % 15 == 0) keep.Add(a); }
        if (n % 4 == 0) GC.Collect(2, GCCollectionMode.Forced, true, true); else GC.Collect(n % 2);
        for (int i = 0; i < 200; i++) { var a = new long[4]; a[0] = a[1] = a[2] = a[3] = -1; } // overwrite the memory in which the objects were before
        if (keep.Count > 300) keep.Clear();
    }
    [MethodImpl(NI)] public static void Throw(int v) => throw new E1(v);
    [MethodImpl(NI)] public static void ThrowDeep(int v, int n) { if (n == 0) throw new E2(v); try { ThrowDeep(v, n - 1); } finally { if (n == 1) Move(); } }
    [MethodImpl(NI)] public static void ThrowThrough(int v) => One.ForEach(x => throw new E1(v + x));   // through a compiled method of CoreLib
    [MethodImpl(NI)] public static int CatchInside(int v) { try { Throw(v); } catch (E1 e) { v = e.V + 1; } Move(); return v; }   // control: another frame catches
    [MethodImpl(NI)] public static bool Filter(int v, int k) { if (k > 3) Move(); return v % k != 0; }
    public static Task Inline() { var t = new TaskCompletionSource(); ThreadPool.UnsafeQueueUserWorkItem(_ => { try { t.SetResult(); Throw(1); } catch (E1) { } }, null); return t.Task; } // the continuation runs inside SetResult
    public static int Code(Exception e) => e is E1 x ? x.V : Fnv(e.GetType().Name);
    public static int Fnv(string s) { uint h = 2166136261; foreach (char c in s) h = (h ^ c) * 16777619; return (int)(h & 0xffffff); }
    public static string Mix(string s, string t) => Fnv(s + "/" + t).ToString();
    public static string Show<T>(T x) => x is int[] a ? string.Join(",", a) : x is double d ? BitConverter.DoubleToInt64Bits(d).ToString() : x == null ? "null" : x.ToString();
    public static void Caught(ref int st) { Interlocked.Increment(ref Catches); if (st == 1) st = 2; }
    public static void Moved(ref int st) { if (st == 2) st = 3; }
    public static void Hit(int st) { if (st == 3) Interlocked.Increment(ref Hits); }   // resumed, caught an exception itself, then a GC, then returns
}
