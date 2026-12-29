// For dotnet/runtime#139877: a handler throws, a filter of the same method examines the exception and a GC runs.
// HandlerThrows <group|all> [rounds]. 100 = right, 101 = wrong values or wrong number of handlers. A crash or an assert is a failure too.
using System; using System.Collections.Generic; using System.Reflection; using System.Reflection.Emit; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Runtime.Loader; using System.Threading; using System.Threading.Tasks;
public class Node { public int Id; public int[] Data; }
public struct Pair { public Node A; public long X; public Node B; }
[InlineArray(200)] public struct Many { Node _e; }
public static class HandlerThrows
{
    const MethodImplOptions NI = MethodImplOptions.NoInlining; static volatile bool yes = true; static int wrong, handled;
    [DllImport("libc", EntryPoint = "usleep")] static extern int USleep(uint us); [DllImport("kernel32", EntryPoint = "Sleep")] static extern void WSleep(uint ms);
    [MethodImpl(NI)] static void NativeWait() { if (OperatingSystem.IsWindows()) WSleep(1); else USleep(1000); }
    [MethodImpl(NI)] public static Node Mk(int id) { var n = new Node { Id = id, Data = new int[8] }; Array.Fill(n.Data, id); return n; }
    [MethodImpl(NI)] static void Over(int n) { for (int i = 0; i < n; i++) Mk(-7); }
    [MethodImpl(NI)] public static bool Gc() { Over(20); GC.Collect(2, GCCollectionMode.Forced, true, true); Over(200); return true; }
    [MethodImpl(NI)] public static void Thr(int id) => throw new InvalidOperationException("m" + id);
    static void Wrong(string w) { if (Interlocked.Increment(ref wrong) <= 20) Console.WriteLine("WRONG " + w); }
    [MethodImpl(NI)] public static bool Chk(string w, Node n, int id) { bool ok = n != null && n.Id == id && n.Data.Length == 8; if (ok) foreach (int x in n.Data) ok &= x == id; if (!ok) Wrong(w); return true; }
    static void H() => Interlocked.Increment(ref handled);

    // 1. Everything that isn't a plain object reference and is live across the filter: refs into an array and into an object, a span, a big struct, a pinned local, stackalloc.
    [MethodImpl(NI)] static unsafe void Kinds(int id)
    {
        Node a = Mk(id); ref int el = ref Mk(id + 1).Data[5]; Span<int> sp = Mk(id + 2).Data.AsSpan(2, 3); Pair p = new Pair { A = Mk(id + 3), X = id, B = Mk(id + 4) }; Many m = default; for (int i = 0; i < 200; i += 9) m[i] = Mk(id + 10 + i); int* st = stackalloc int[50]; for (int i = 0; i < 50; i++) st[i] = id + i;
        fixed (int* pin = Mk(id + 5).Data)
        {
            try { try { Thr(id); } catch (InvalidOperationException) { el++; sp[0]++; Thr(id + 1); } }
            catch (Exception e) when (Gc() && el == id + 2 && sp[0] == id + 3 && pin[7] == id + 5 && Chk("kinds filter", p.B, id + 4) && Gc() && e.Message == "m" + (id + 1)) { Gc(); H(); }
            if (el != id + 2 || sp.Length != 3 || sp[0] != id + 3 || sp[2] != id + 2 || pin[7] != id + 5) Wrong("kinds after");
        }
        Gc(); Chk("kinds a", a, id); Chk("kinds p.A", p.A, id + 3); Chk("kinds p.B", p.B, id + 4); for (int i = 0; i < 200; i++) { if (i % 9 == 0) Chk("kinds many", m[i], id + 10 + i); else if (m[i] != null) Wrong("kinds many empty"); } for (int i = 0; i < 50; i++) if (st[i] != id + i) Wrong("stackalloc");
    }

    // 2. Tower: the filter calls the same pattern again, from an ordinary parent, a catch, a finally, and after other finally handlers have run; every level keeps its own objects.
    [MethodImpl(NI)] static bool Down(int d, int id) { if (d == 0) return Gc(); switch (d % 5) { case 0: InTry(d, id); break; case 1: InCatch(d, id); break; case 2: InFinally(d, id); break; case 3: Later(d, id); break; default: NullRef(d, id); break; } return Gc(); }
    [MethodImpl(NI)] static void InTry(int d, int id) { Node a = Mk(id + d); try { try { Thr(id); } catch { Thr(d); } } catch (Exception e) when (Chk("try f", a, id + d) && Down(d - 1, id) && Chk("try f2", a, id + d) && e.Message == "m" + d) { Chk("try h", a, id + d); } Chk("try", a, id + d); }
    [MethodImpl(NI)] static void InCatch(int d, int id) { Node o = Mk(id - d); try { Thr(id); } catch { Node a = Mk(id + d); try { try { Thr(id); } catch { Thr(d); } } catch when (Down(d - 1, id)) { Chk("catch h", a, id + d); } Chk("catch", a, id + d); Chk("catch o", o, id - d); } Chk("catch end", o, id - d); }
    [MethodImpl(NI)] static void InFinally(int d, int id) { Node o = Mk(id - d); try { Chk("finally t", o, id - d); } finally { Node a = Mk(id + d); try { try { Gc(); } finally { Thr(d); } } catch when (Down(d - 1, id)) { Chk("finally h", a, id + d); } Chk("finally", a, id + d); } Chk("finally end", o, id - d); }
    // the first handler is already dead when the outer finally throws again
    [MethodImpl(NI)] static void Later(int d, int id) { Node a = Mk(id + d), b = Mk(id + 2 * d); try { try { try { try { Thr(id); } catch { Gc(); Thr(id + 1); } } finally { Chk("later 1", b, id + 2 * d); Gc(); } } finally { Chk("later 2", a, id + d); Down(d / 2, id); Thr(d); } } catch (Exception e) when (Down(d - 1, id) && e.Message == "m" + d && Chk("later f", b, id + 2 * d)) { Chk("later h", a, id + d); } Chk("later", b, id + 2 * d); }
    [MethodImpl(NI)] static int Len(Node n) => n.Data.Length;
    [MethodImpl(NI)] static void NullRef(int d, int id) { Node a = Mk(id + d), z = yes ? null : a; int k = 0; try { try { k = Len(z); } catch (NullReferenceException) { k += a.Data[yes ? 8 : 0]; } } catch (IndexOutOfRangeException) when (Down(d - 1, id) && Chk("null f", a, id + d)) { k++; } if (k != 1) Wrong("null"); try { try { Thr(id); } catch { Gc(); throw; } } catch when (Down(d / 2, id)) { Chk("rethrow", a, id + d); } }
    static void Tower(int id) { Down(11, id); H(); }

    // 3. A generic context that only the filter and its handler need.
    class Gen<T>
    {
        public int Id; public T[] Arr;
        [MethodImpl(NI)] public void Inst(int id) { try { try { Thr(id); } catch { Over(5); Thr(id); } } catch when (Gc() && new T[1].GetType() == typeof(T[]) && Id == id && Gc() && Arr.GetType() == typeof(T[])) { H(); } }
        [MethodImpl(NI)] public static void Stat<U>(int id) { try { try { Thr(id); } finally { Over(5); Thr(id); } } catch when (Gc() && new Dictionary<T, U>().GetType() == typeof(Dictionary<T, U>) && Gc() && new U[1].GetType() == typeof(U[])) { H(); } }
    }
    [MethodImpl(NI)] static Gen<T> New<T>(int id) => new Gen<T> { Id = id, Arr = new T[3] };
    static void Generic(int id) { New<string>(id).Inst(id); New<int>(id).Inst(id); Gen<string>.Stat<object>(id); Gen<Node>.Stat<int>(id); }

    // 4. Collectible assembly and dynamic method: nothing but the running code keeps them alive.
    public class Plug { [MethodImpl(NI)] public static int Run<T>(int id) { Node a = Mk(id); try { try { Thr(id); } catch { Gc(); Thr(id + 1); } } catch when (Gc() && new List<T>().GetType() == typeof(List<T>) && Gc() && Chk("collectible", a, id)) { return Gc() ? 1 + wrong * 100 : 0; } return 0; } }
    [MethodImpl(NI)] static Func<int, int> Load() { var c = new AssemblyLoadContext("c", true); var a = c.LoadFromAssemblyPath(typeof(HandlerThrows).Assembly.Location); var f = a.GetType("HandlerThrows+Plug").GetMethod("Run").MakeGenericMethod(a.GetType("Node")).CreateDelegate<Func<int, int>>(); c.Unload(); return f; }
    [MethodImpl(NI)] static Func<int, int> Dyn()
    {
        MethodInfo M(string n) => typeof(HandlerThrows).GetMethod(n); var d = new DynamicMethod("dyn", typeof(int), new[] { typeof(int) }, typeof(HandlerThrows).Module, true); var g = d.GetILGenerator(); var a = g.DeclareLocal(typeof(Node)); var r = g.DeclareLocal(typeof(int));
        void Check() { g.Emit(OpCodes.Ldstr, "dynamic"); g.Emit(OpCodes.Ldloc, a); g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Call, M("Chk")); }
        g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Call, M("Mk")); g.Emit(OpCodes.Stloc, a);
        g.BeginExceptionBlock(); g.BeginExceptionBlock(); g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Call, M("Thr")); g.BeginCatchBlock(typeof(object)); g.Emit(OpCodes.Pop); g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Call, M("Thr")); g.EndExceptionBlock();
        g.BeginExceptFilterBlock(); g.Emit(OpCodes.Pop); g.Emit(OpCodes.Call, M("Gc")); g.Emit(OpCodes.Pop); Check();
        g.BeginCatchBlock(null); g.Emit(OpCodes.Pop); Check(); g.Emit(OpCodes.Stloc, r); g.EndExceptionBlock(); g.Emit(OpCodes.Ldloc, r); g.Emit(OpCodes.Ret); return d.CreateDelegate<Func<int, int>>();
    }
    [MethodImpl(NI)] static void Once(ref Func<int, int> f, int id, string w) { var x = f; f = null; if (x(id) != 1) Wrong(w); }
    static void Alive(int id) { var f = Load(); Once(ref f, id, "collectible result"); f = Dyn(); Once(ref f, id, "dynamic result"); H(); for (int i = 0; i < 3; i++) { GC.Collect(); GC.WaitForPendingFinalizers(); } }

    // 5. The GC comes from another thread while the filter or the handler that is going to throw waits in native code, in Sleep, in a lock, or runs.
    static readonly object gate = new object();
    [MethodImpl(NI)] static bool Wait(int k) { switch (k % 4) { case 0: NativeWait(); break; case 1: Thread.Sleep(1); break; case 2: lock (gate) Over(3); break; default: for (int i = 0; i < 20000; i++) if (i % 100 == 0) Mk(i); break; } return true; }
    static void Threads(int id)
    {
        int stop = 0; var g = new Thread(() => { while (Volatile.Read(ref stop) == 0) { GC.Collect(2, GCCollectionMode.Forced, true, true); lock (gate) Over(50); } }); g.Start(); var t = new Thread[6];
        for (int i = 0; i < 6; i++) { int q = i; t[i] = new Thread(() => { for (int k = 0; k < 30; k++) One(id + q * 100 + k, q + k); }); t[i].Start(); }
        foreach (var x in t) x.Join(); Volatile.Write(ref stop, 1); g.Join(); H();
    }
    [MethodImpl(NI)] static void One(int m, int k) { Node a = Mk(m); int n = 0; try { try { try { Thr(m); } catch { Wait(k); Thr(m + 1); } } catch when (Wait(k + 1) && Chk("threads f", a, m)) { n++; try { try { Thr(m); } finally { Wait(k + 2); Thr(m + 2); } } catch when (Wait(k + 3) && Chk("threads f2", a, m)) { n++; } } } finally { Chk("threads", a, m); } if (n != 2) Wrong("threads count"); }

    // 6. State machines: the pattern after a resume, in an async method and in an iterator whose finally runs from Dispose.
    static async Task<T> As<T>(T v, int id) { Node a = Mk(id); await Task.Yield(); try { try { await Task.Yield(); Thr(id); } catch (InvalidOperationException) when (Gc()) { Gc(); Thr(id + 1); } } catch (Exception e) when (Gc() && Chk("async f", a, id) && new T[1].GetType() == typeof(T[]) && e.Message == "m" + (id + 1)) { await Task.Yield(); Gc(); Chk("async h", a, id); H(); } return v; }
    static IEnumerable<int> It(int id) { Node a = Mk(id); try { yield return id; } finally { try { try { Thr(id); } finally { Thr(id + 1); } } catch when (Gc() && Chk("iterator f", a, id)) { Chk("iterator h", a, id); H(); } } }
    static void Machines(int id) { if (As("s" + id, id).GetAwaiter().GetResult() != "s" + id || As(id, id).GetAwaiter().GetResult() != id) Wrong("async result"); foreach (int x in It(id)) if (x == id) break; }

    // 7. The pattern inside a finally that runs normally (usually as a copy in the method body) and inside the same finally when it runs because of an exception (as a handler of its own); the exception goes on afterwards.
    [MethodImpl(NI)] static void Fin(int id, bool ex, bool inner)
    {
        Node o = Mk(id + 1);
        try { if (ex) Thr(id); Chk("fin try", o, id + 1); }
        finally
        {
            Node a = Mk(id + 2);
            try { try { if (inner) Thr(id + 3); } finally { Gc(); Thr(id + 4); } } catch (Exception e) when (Gc() && Chk("fin f a", a, id + 2) && Chk("fin f o", o, id + 1) && Gc() && e.Message == "m" + (id + 4)) { Gc(); Chk("fin h", a, id + 2); H(); }
            try { try { Thr(id + 5); } catch { Gc(); Thr(id + 6); } } catch (Exception e) when (Gc() && Chk("fin f2 a", a, id + 2) && Chk("fin f2 o", o, id + 1) && e.Message == "m" + (id + 6)) { Gc(); H(); }
            Chk("fin a", a, id + 2); Chk("fin o", o, id + 1);
        }
        Chk("fin after", o, id + 1); if (ex) Wrong("fin: the exception is lost");
    }
    static void Finally(int id)
    {
        for (int k = 0; k < 4; k++) { bool ex = (k & 1) != 0; Node n = Mk(id + 9); string m = ""; try { Fin(id + k * 10, ex, (k & 2) != 0); } catch (Exception e) { Gc(); Chk("fin caller", n, id + 9); m = e.Message; } if (m != (ex ? "m" + (id + k * 10) : "")) Wrong("fin message " + m); }
    }

    static int Main(string[] a)
    {
        var T = new (string n, Action<int> f, int h)[] { ("kinds", Kinds, 1), ("tower", Tower, 1), ("generic", Generic, 4), ("alive", Alive, 1), ("threads", Threads, 1), ("machines", Machines, 3), ("finally", Finally, 8) };
        int rounds = a.Length > 1 ? int.Parse(a[1]) : 3, want = 0; string w = a.Length > 0 ? a[0] : "all";
        foreach (var t in T) if (w == "all" || w == t.n) for (int r = 0; r < rounds; r++) { t.f(1000 + r * 50); want += t.h; if (handled != want) { Wrong($"{t.n}: {handled} handled, {want} expected"); handled = want; } }
        Console.WriteLine($"{w}: {handled} handled, {wrong} wrong"); return want == 0 ? 2 : wrong == 0 ? 100 : 101;
    }
}
