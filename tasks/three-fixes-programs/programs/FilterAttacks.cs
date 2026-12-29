// Checks the fix of dotnet/runtime#137662. Not part of a pull request.
// Attacks on interpreted filters that hold references while a GC moves everything. FilterAttacks <test|all> [rounds]. 100 = right.
using System; using System.Collections.Generic; using System.Reflection; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Runtime.Loader; using System.Threading; using System.Threading.Tasks;
public class Node { public int Id; public int[] Data; }
[InlineArray(600)] public struct Refs600 { Node _e; }
public struct Big { public long A; public Refs600 R; public Node Last; }
public ref struct RefS { public ref int R; public ref Node N; public Span<int> S; public object O; }
public static class FilterAttacks
{
    const MethodImplOptions NI = MethodImplOptions.NoInlining; static volatile bool yes = true; static int wrong, handled; static Node dummyN; static int dummy;
    [DllImport("libc", EntryPoint = "usleep")] static extern int USleep(uint us); [DllImport("kernel32", EntryPoint = "Sleep")] static extern void WSleep(uint ms);
    [MethodImpl(NI)] static void NativeWait() { if (OperatingSystem.IsWindows()) WSleep(2); else USleep(2000); }
    [MethodImpl(NI)] static Node Mk(int id) { var n = new Node { Id = id, Data = new int[8] }; Array.Fill(n.Data, id); return n; }
    [MethodImpl(NI)] static void Over(int n) { for (int i = 0; i < n; i++) Mk(-7); }
    [MethodImpl(NI)] static int Gc() { Over(20); GC.Collect(2, GCCollectionMode.Forced, true, true); Over(200); return 1; }
    [MethodImpl(NI)] static void Thr(int id) => throw new InvalidOperationException("m" + id);
    static void Wrong(string w) { if (Interlocked.Increment(ref wrong) <= 20) Console.WriteLine("WRONG " + w); }
    static bool Ok(Node n, int id) { if (n == null || n.Id != id || n.Data.Length != 8) return false; foreach (int x in n.Data) if (x != id) return false; return true; }
    [MethodImpl(NI)] static bool Chk(string w, Node n, int x, int id) { if (!Ok(n, id)) Wrong(w); return true; }
    static void H() => Interlocked.Increment(ref handled);

    // 1. The filter has its own copy of "this" as generic context, and the method replaces its "this" (then a second copy exists).
    class Gen<T>
    {
        public int Id; [MethodImpl(NI)] public static Gen<T> New(int id) { Over(20); return new Gen<T> { Id = id }; }
        [MethodImpl(NI)] static bool Same(Gen<T> t, int x, int id) { if (t.Id != id) Wrong("this"); return true; }
        [MethodImpl(NI)] static void Swap(ref Gen<T> t, int id) => t = New(id);
        [MethodImpl(NI)] public void Test(int id)
        {
            ref Gen<T> self = ref Unsafe.AsRef(in Self()); int k = id;
            try { Thr(id); } catch (Exception) when (Gc() == 1 && Same(yes ? this : null, Gc(), id) && new T[2].GetType() == typeof(T[]) && Gc() == 1 && new List<T>().GetType() == typeof(List<T>) && Same(yes ? New(k + 1) : null, Gc(), id + 1)) { H(); }
            if (Id != id) Wrong("this after"); [MethodImpl(NI)] static ref readonly Gen<T> Self() => ref s; }
        static Gen<T> s;
        [MethodImpl(MethodImplOptions.Synchronized | MethodImplOptions.NoInlining)] public void Sync(int id) { try { Thr(id); } catch (Exception) when (Same(yes ? this : null, Gc(), id) && typeof(T[]) == new T[1].GetType() && Chk("sync", yes ? Mk(id) : null, Gc(), id)) { H(); } }
    }
    static void Generic(int id) { Gen<string>.New(id).Test(id); Gen<int>.New(id).Test(id); Gen<Node>.New(id).Sync(id); Gen<long>.New(id).Sync(id); }

    // 2. The filter calls methods whose catch and finally handlers run the GC: the stack walk skips frames and must come back to the filter.
    [MethodImpl(NI)] static int CatchGc(int d) { try { if (d > 0) CatchGc(d - 1); Thr(d); } catch (InvalidOperationException) { Gc(); if (d > 1) CatchGc(d - 2); Gc(); } finally { Gc(); } return Gc(); }
    [MethodImpl(NI)] static int Escape(int id) { try { Thr(id); } finally { Gc(); } return 0; }
    [MethodImpl(NI)] static int Rethrow(int id) { try { try { Thr(id); } catch (InvalidOperationException e) when (Chk("rethrow", yes ? Mk(id) : null, Gc(), id) && e.Message == "m" + id) { Gc(); throw; } } catch (Exception) { return Gc(); } return 0; }
    static void Handlers(int id)
    {
        try { Thr(id); } catch (Exception e) when (Chk("catch below", yes ? Mk(id) : null, CatchGc(3), id) && Chk("rethrow below", yes ? Mk(id + 1) : null, Rethrow(id + 2), id + 1) && e.Message == "m" + id) { H(); }
        try { Thr(id); } catch (Exception) when (Chk("escape", yes ? Mk(id) : null, Escape(id), id)) { Wrong("filter that threw was taken"); } catch (Exception e) when (Chk("after escape", yes ? Mk(id + 3) : null, CatchGc(1), id + 3) && e.Message == "m" + id) { H(); }
    }

    // 3. Recursion through filters: every level has a live filter frame.
    [MethodImpl(NI)] static int Rec(int d, int id) { if (d == 0) return Gc(); int r = 0; try { Thr(id); } catch (Exception e) when (Chk("recursion", yes ? Mk(id + d) : null, r = Rec(d - 1, id), id + d) && e.Message == "m" + id) { return r + 1; } return 0; }
    static void Recursion(int id) { if (Rec(40, id) != 41) Wrong("depth"); H(); }

    // 4. Large struct with references in a temporary, ref struct with references into the parent's locals and into the heap.
    [MethodImpl(NI)] static Big MkBig(int id) { Big b = default; b.A = id; for (int i = 0; i < 600; i += 37) b.R[i] = Mk(id + i); b.Last = Mk(id - 1); return b; }
    [MethodImpl(NI)] static bool ChkBig(Big b, int x, int id) { for (int i = 0; i < 600; i++) if (i % 37 == 0 ? !Ok(b.R[i], id + i) : b.R[i] != null) { Wrong("big " + i); break; } if (b.A != id || !Ok(b.Last, id - 1)) Wrong("big ends"); return true; }
    [MethodImpl(NI)] static RefS MkRefS(int[] a, ref Node n, int id) => new RefS { R = ref a[3], N = ref n, S = a.AsSpan(1, 4), O = "o" + id };
    [MethodImpl(NI)] static bool ChkRefS(RefS r, int x, int id) { if (r.R != id || !Ok(r.N, id + 1) || r.S.Length != 4 || r.S[2] != id || !r.O.Equals("o" + id)) Wrong("ref struct"); r.N = Mk(id + 2); return true; }
    static void Structs(int id)
    {
        try { Thr(id); } catch (Exception) when (ChkBig(yes ? MkBig(id) : default, Gc(), id)) { H(); }
        Node local = Mk(id + 1);
        try { Thr(id); } catch (Exception) when (ChkRefS(yes ? MkRefS(Mk(id).Data, ref local, id) : MkRefS(null, ref dummyN, 0), Gc(), id) && Ok(local, id + 2)) { H(); }
        if (!Ok(local, id + 2)) Wrong("local set through a ref struct");
    }

    // 5. The GC comes from another thread while the filter waits in native code, in a lock, or spins.
    static object gate = new object();
    [MethodImpl(NI)] static int Wait(int k) { switch (k % 4) { case 0: NativeWait(); break; case 1: Thread.Sleep(1); break; case 2: lock (gate) Over(3); break; default: for (int i = 0; i < 20000; i++) if (i % 100 == 0) Mk(i); break; } return 1; }
    static void Threads(int id)
    {
        int stop = 0; var g = new Thread(() => { while (Volatile.Read(ref stop) == 0) { GC.Collect(2, GCCollectionMode.Forced, true, true); lock (gate) Over(50); } }); g.Start();
        var t = new Thread[6]; for (int i = 0; i < 6; i++) { int q = i; t[i] = new Thread(() => { for (int k = 0; k < 40; k++) { int m = id + q * 100 + k; try { Thr(m); } catch (Exception e) when (Chk("other thread's GC", yes ? Mk(m) : null, Wait(q + k), m) && e.Message == "m" + m) { H(); } } }); t[i].Start(); }
        foreach (var x in t) x.Join(); Volatile.Write(ref stop, 1); g.Join(); handled -= 239;
    }

    // 6. Collectible assembly whose only reference is the filter that is running.
    public class Plug { [MethodImpl(NI)] public static int Run<T>(int id) { try { Thr(id); } catch (Exception) when (Gc() == 1 && new List<T>().GetType() == typeof(List<T>) && Chk("collectible", yes ? Mk(id) : null, Gc(), id)) { return Gc() + wrong * 100; } return 0; } }
    [MethodImpl(NI)] static WeakReference Load(int id) { var c = new AssemblyLoadContext("c", true); var a = c.LoadFromAssemblyPath(typeof(FilterAttacks).Assembly.Location); var m = (Func<int, int>)a.GetType("FilterAttacks+Plug").GetMethod("Run").MakeGenericMethod(a.GetType("Node")).CreateDelegate(typeof(Func<int, int>)); c.Unload(); c = null; a = null; Call(ref m, id); return new WeakReference(m); }
    [MethodImpl(NI)] static void Call(ref Func<int, int> m, int id) { var x = m; m = null; if (x(id) != 1) Wrong("collectible result"); }
    static void Collectible(int id) { Load(id); H(); for (int i = 0; i < 3; i++) { GC.Collect(); GC.WaitForPendingFinalizers(); } }

    // 7. The filter runs out of memory; the exception of the filter is dropped and the next filter must be right.
    [MethodImpl(NI)] static int Oom() { var l = new List<byte[]>(); while (true) l.Add(new byte[1 << 20]); }
    static void Memory(int id) { try { Thr(id); } catch (Exception) when (Chk("oom", yes ? Mk(id) : null, Oom(), id)) { Wrong("oom filter was taken"); } catch (Exception e) when (Chk("after oom", yes ? Mk(id) : null, Gc(), id) && e.Message == "m" + id) { H(); } }

    // 8. Async: filter after a resume, in a generic async method.
    static async Task<T> As<T>(T v, int id) { Node a = Mk(id); await Task.Yield(); try { await Task.Yield(); Thr(id); } catch (Exception e) when (Chk("async local", yes ? a : null, Gc(), id) && Chk("async temp", yes ? Mk(id + 1) : null, CatchGc(1), id + 1) && new T[1].GetType() == typeof(T[]) && e.Message == "m" + id) { await Task.Yield(); Gc(); if (!Ok(a, id)) Wrong("async after"); H(); } return v; }
    static void Async(int id) { if (As("s" + id, id).GetAwaiter().GetResult() != "s" + id) Wrong("async result"); if (As(id, id).GetAwaiter().GetResult() != id) Wrong("async result"); }

    // 9. Stack overflow inside a filter while other threads collect. Must end with the message, not hang. Not part of "all".
    [MethodImpl(NI)] static int Deep(int k, Node n) { int r = 0; try { if (k % 3 == 0) Thr(k); r = Deep(k + 1, Mk(k)); } catch (Exception) when (Chk("deep", yes ? Mk(k) : null, Deep(k + 1, n), k)) { r++; } return r + n.Id; }
    static void Overflow() { for (int i = 0; i < 3; i++) new Thread(() => { while (true) { GC.Collect(); Over(100); } }) { IsBackground = true }.Start(); Deep(1, Mk(1)); }

    static int Main(string[] a)
    {
        var T = new (string n, Action<int> f, int h)[] { ("generic", Generic, 4), ("handlers", Handlers, 2), ("recursion", Recursion, 1), ("structs", Structs, 2), ("threads", Threads, 1), ("collectible", Collectible, 1), ("async", Async, 2), ("oom", Memory, 1) };
        if (a[0] == "overflow") { Overflow(); return 1; }
        int rounds = a.Length > 1 ? int.Parse(a[1]) : 3, want = 0;
        foreach (var t in T) if (a[0] == "all" || a[0] == t.n) for (int r = 0; r < rounds; r++) { t.f(1000 + r * 50); want += t.h; if (handled != want) { Wrong($"{t.n}: {handled} handled, {want} expected"); handled = want; } }
        Console.WriteLine($"{a[0]}: {handled} filters, {wrong} wrong"); return want == 0 ? 2 : wrong == 0 ? 100 : 101;
    }
}
