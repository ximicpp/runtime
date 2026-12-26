// Check program for 44, not part of the PR. args: rounds. 100 = all right, 101 = a wrong result.
// Interpreted runtime async methods that were resumed, catch exceptions in different ways and return a result after compacting GCs.
using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading; using System.Threading.Tasks;
static class P
{
    const MethodImplOptions NI = MethodImplOptions.NoInlining;
    static int s_bad, s_checks; [ThreadStatic] static List<object> t_keep;
    struct Big { public string A; public long B; public object C; public Guid D; public string E; }
    struct Bytes { public byte X, Y, Z; }
    class E1 : Exception { public int V; public E1(int v) { V = v; } }
    [MethodImpl(NI)] static void Throw(int v) => throw new E1(v);
    [MethodImpl(NI)] static void Move()
    {
        var keep = t_keep ??= new List<object>();
        for (int i = 0; i < 300; i++) { var a = new byte[40 + i % 90]; if (i % 25 == 0) keep.Add(a); }
        GC.Collect(2, GCCollectionMode.Forced, true, true);
        for (int i = 0; i < 2000; i++) Array.Fill(new long[4], -1);
        if (keep.Count > 500) keep.Clear();
    }
    [MethodImpl(NI)] static async Task<string> Simple(int v) { await Task.Yield(); try { Throw(v); } catch (E1 e) { v = e.V + 1; } Move(); return "s" + v; }
    [MethodImpl(NI)] static async Task<Big> Struct(int v) { await Task.Yield(); try { Throw(v); } catch (E1 e) { v = e.V + 1; } Move(); return new Big { A = "a" + v, B = v, C = "c" + v, D = new Guid(v, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = "e" + v }; }
    [MethodImpl(NI)] static async Task<Bytes> Small(int v) { await Task.Yield(); try { Throw(v); } catch { v++; } Move(); return new Bytes { X = (byte)v, Y = 2, Z = 3 }; }
    [MethodImpl(NI)] static async ValueTask<string> ValueTaskResult(int v) { await Task.Yield(); try { Throw(v); } catch { v++; } Move(); return "v" + v; }
    [MethodImpl(NI)] static async Task<string> InCatch(int v) { await Task.Yield(); try { Throw(v); } catch (E1 e) { Move(); return "i" + (e.V + 1); } return null; }
    [MethodImpl(NI)] static async Task<string> Nested(int v)
    {
        await Task.Yield();
        try { try { Throw(v); } catch (E1 e) { v = e.V + 1; Throw(v); } finally { Move(); v += 10; } } catch (E1 e) when (e.V > 0) { v += e.V; }
        Move(); return "n" + v;
    }
    [MethodImpl(NI)] static async Task<string> SuspendAgain(int v)
    {
        for (int i = 0; i < 3; i++) { await Task.Yield(); try { Throw(v); } catch (E1 e) { v = e.V + 1; } Move(); }
        await Task.Yield(); Move(); return "r" + v;
    }
    [MethodImpl(NI)] static async Task<string> CatchAfterInner(int v) { string s = null; try { await Fails(v); } catch (E1 e) { s = await Simple(e.V); } Move(); return s + "x"; }
    [MethodImpl(NI)] static async Task<string> Fails(int v) { await Task.Yield(); try { Throw(v); } catch (E1) { v++; } Move(); Throw(v); return null; }
    [MethodImpl(NI)] static async Task<T> Generic<T>(T value) { await Task.Yield(); try { Throw(1); } catch { } Move(); return value; }
    [MethodImpl(NI)] static async Task NoResult(int[] box) { await Task.Yield(); try { Throw(1); } catch { } Move(); box[0]++; }
    static void Check<T>(string name, T expected, T actual) { Interlocked.Increment(ref s_checks); if (!EqualityComparer<T>.Default.Equals(expected, actual)) { Interlocked.Increment(ref s_bad); Console.WriteLine($"WRONG {name}: {actual} instead of {expected}"); } }
    static async Task Round(int v)
    {
        Check("simple", "s" + (v + 1), await Simple(v));
        Big b = await Struct(v); Check("struct A", "a" + (v + 1), b.A); Check("struct B", v + 1L, b.B); Check("struct C", "c" + (v + 1), (string)b.C); Check("struct D", new Guid(v + 1, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), b.D); Check("struct E", "e" + (v + 1), b.E);
        Bytes y = await Small(v); Check("bytes", (byte)(v + 1) * 10000 + 203, y.X * 10000 + y.Y * 100 + y.Z);
        Check("ValueTask", "v" + (v + 1), await ValueTaskResult(v));
        Check("return in catch", "i" + (v + 1), await InCatch(v));
        Check("nested", "n" + (v + 1 + 10 + v + 1), await Nested(v));
        Check("suspend again", "r" + (v + 3), await SuspendAgain(v));
        Check("inner fails", "s" + (v + 2) + "x", await CatchAfterInner(v));
        Check("generic string", "g" + v, await Generic("g" + v)); Check("generic tuple", ("t" + v, v), await Generic(("t" + v, v))); Check("generic long", (long)v, await Generic((long)v));
        var box = new int[1]; await NoResult(box); Check("no result", 1, box[0]);
    }
    static int Main(string[] args)
    {
        int rounds = args.Length > 0 ? int.Parse(args[0]) : 5;
        var tasks = new Task[4];
        for (int t = 0; t < tasks.Length; t++) { int start = t * 1000; tasks[t] = Task.Run(async () => { for (int i = 0; i < rounds; i++) await Round(start + i); }); }
        Task.WaitAll(tasks);
        Console.WriteLine($"{s_checks} checks, {s_bad} wrong"); return s_bad == 0 && s_checks == rounds * 4 * 16 ? 100 : 101;
    }
}
