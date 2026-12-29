// Checks the fix of dotnet/runtime#137662. Not part of a pull request.
// Filters that keep objects in temporaries of several basic blocks while a compacting GC runs. Exit code 100 = everything right.
// FilterGC [rounds] [all]: "all" also runs the shapes that need dotnet/runtime#139877.
using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

public class Node { public int Id; public int[] Data; }
public struct Pair { public long X; public Node N; public byte B; public Node M; }

public static class FilterGC
{
    static volatile bool s_yes = true;
    static int s_wrong, s_handled, s_dummy;

    [MethodImpl(MethodImplOptions.NoInlining)] static Node Make(int id) { var n = new Node { Id = id, Data = new int[8] }; Array.Fill(n.Data, id); return n; }
    [MethodImpl(MethodImplOptions.NoInlining)] static Pair MakePair(int id) => new Pair { X = id, N = Make(id), B = 1, M = Make(id + 1) };
    [MethodImpl(MethodImplOptions.NoInlining)] static int[] MakeArray(int id) { Overwrite(20); var a = new int[8]; Array.Fill(a, id); return a; }
    [MethodImpl(MethodImplOptions.NoInlining)] static void Overwrite(int n) { for (int i = 0; i < n; i++) Make(-7); }
    [MethodImpl(MethodImplOptions.NoInlining)] public static int Collect() { Overwrite(20); GC.Collect(2, GCCollectionMode.Forced, true, true); Overwrite(200); return 1; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int CollectAndThrow() { Collect(); throw new FormatException(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static void Throw() => throw new InvalidOperationException();
    public static void Wrong(string what) { if (Interlocked.Increment(ref s_wrong) <= 20) Console.WriteLine("WRONG " + what); }
    static bool Right(Node n, int id) { if (n.Id != id) return false; foreach (int x in n.Data) if (x != id) return false; return n.Data.Length == 8; }
    [MethodImpl(MethodImplOptions.NoInlining)] static bool Check(string what, Node n, int x, int id) { if (!Right(n, id)) Wrong(what); return true; }
    [MethodImpl(MethodImplOptions.NoInlining)] static bool Check2(string what, Node n, Node m, int x, int id) { if (!Right(n, id) || !Right(m, id + 1)) Wrong(what); return true; }
    [MethodImpl(MethodImplOptions.NoInlining)] static bool CheckPair(string what, Pair p, int x, int id) { if (p.X != id || p.B != 1 || !Right(p.N, id) || !Right(p.M, id + 1)) Wrong(what); return true; }
    [MethodImpl(MethodImplOptions.NoInlining)] static bool CheckRef(string what, ref int r, int x, int id) { if (r != id) Wrong(what); return true; }
    public static void Handled() => Interlocked.Increment(ref s_handled);

    static void Object(int id) { try { Throw(); } catch (Exception) when (Check("object", s_yes ? Make(id) : null, Collect(), id)) { Handled(); } }
    static void TwoObjects(int id) { try { Throw(); } catch (Exception) when (Check2("two objects", s_yes ? Make(id) : null, s_yes ? Make(id + 1) : null, Collect(), id)) { Handled(); } }
    static void Struct(int id) { try { Throw(); } catch (Exception) when (CheckPair("struct", s_yes ? MakePair(id) : default, Collect(), id)) { Handled(); } }
    static void ByRef(int id) { try { Throw(); } catch (Exception) when (CheckRef("byref", ref (s_yes ? ref MakeArray(id)[3] : ref s_dummy), Collect(), id)) { Handled(); } }
    static void SecondFilter(int id)
    {
        try { Throw(); }
        catch (Exception) when (Check("first filter", s_yes ? Make(id) : null, Collect(), id) && !s_yes) { Wrong("handler of the first filter"); }
        catch (Exception) when (Check("second filter", s_yes ? Make(id + 5) : null, Collect(), id + 5)) { Handled(); }
    }
    static void FilterThrows(int id)
    {
        try { Throw(); }
        catch (Exception) when (Check("filter throws", s_yes ? Make(id) : null, CollectAndThrow(), id)) { Wrong("handler of a filter that throws"); }
        catch (Exception) when (Check("after a filter that throws", s_yes ? Make(id) : null, Collect(), id)) { Handled(); }
    }
    static int InnerFilter(int id) { Object(id); FilterThrows(id); return Collect(); }
    static void Nested(int id) { try { Throw(); } catch (Exception) when (Check("nested", s_yes ? Make(id) : null, InnerFilter(id + 9), id)) { Handled(); } }
    static void TwoFrames(int id) { try { TwoFramesInner(id); } catch (Exception) when (Check("outer frame", s_yes ? Make(id) : null, Collect(), id)) { Handled(); } }
    static void TwoFramesInner(int id) { try { Throw(); } catch (Exception) when (Check("inner frame", s_yes ? Make(id) : null, Collect(), id) && !s_yes) { Wrong("handler of the inner frame"); } }
    static void ParentLocals(int id)
    {
        Node a = Make(id), b = null; Pair p = MakePair(id + 2);
        try { Throw(); }
        catch (Exception) when (Check("parent local in the filter", s_yes ? a : null, Collect(), id) && (b = s_yes ? Make(id + 1) : null) != null && Collect() == 1 && Check("local set in the filter", b, Collect(), id + 1)) { Handled(); }
        if (!Right(a, id) || !Right(b, id + 1) || !Right(p.N, id + 2) || !Right(p.M, id + 3)) Wrong("parent local after the filter");
    }
    static async Task Async(int id)
    {
        Node a = Make(id); await Task.Yield();
        try { await Task.Yield(); Throw(); } catch (Exception) when (Check2("async", s_yes ? a : null, s_yes ? Make(id + 1) : null, Collect(), id)) { Handled(); }
        await Task.Yield(); if (!Right(a, id)) Wrong("async local");
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static bool IsType<T>(Type t, object array, string what) { if (t != typeof(T) || array.GetType() != typeof(T[])) Wrong(what); return true; }
    static void GenericMethod<T>(int id) { try { Throw(); } catch (Exception) when (Collect() == 1 && IsType<T>(typeof(T), new T[1], "generic method") && Check("generic method", s_yes ? Make(id) : null, Collect(), id)) { Handled(); } }
    class Generic<T>
    {
        int _id;
        [MethodImpl(MethodImplOptions.NoInlining)] public static Generic<T> New(int id) { Overwrite(20); return new Generic<T> { _id = id }; }
        // The filter has its own copy of "this" as generic context.
        public void Test(int id)
        {
            try { Throw(); }
            catch (Exception) when (Collect() == 1 && IsType<T>(typeof(T), new T[1], "generic class") && Collect() == 1 && IsType<T>(typeof(T), new T[1], "generic class, second GC") && _id == id && Check("generic class", s_yes ? Make(id) : null, Collect(), id)) { Handled(); }
        }
        public static void TestStatic(int id) { try { Throw(); } catch (Exception) when (Collect() == 1 && IsType<T>(typeof(T), new T[1], "static of a generic class") && Check("static of a generic class", s_yes ? Make(id) : null, Collect(), id)) { Handled(); } }
    }
    static void InCatch(int id) { try { Throw(); } catch (Exception) { try { Throw(); } catch (Exception) when (Check("filter in a catch", s_yes ? Make(id) : null, Collect(), id)) { Handled(); } } }
    static void InFinally(int id) { try { } finally { try { Throw(); } catch (Exception) when (Check("filter in a finally", s_yes ? Make(id) : null, Collect(), id)) { Handled(); } } }

    static int Run(int rounds, bool all)
    {
        int n = 0;
        for (int i = 0; i < rounds; i++)
        {
            int id = 1000 + i * 20;
            Object(id); TwoObjects(id); Struct(id); ByRef(id); SecondFilter(id); FilterThrows(id); TwoFrames(id); ParentLocals(id); GenericMethod<string>(id); GenericMethod<int>(id);
            Generic<string>.New(id).Test(id); Generic<Node>.New(id).Test(id); Generic<int>.New(id).Test(id); Generic<string>.TestStatic(id); Async(id).GetAwaiter().GetResult(); n += 15;
            Nested(id); n += 3;
            if (all) { InCatch(id); InFinally(id); n += 2; }
        }
        return n;
    }

    public static int Main(string[] args)
    {
        int rounds = args.Length > 0 ? int.Parse(args[0]) : 3; bool all = args.Length > 1; int expected = Run(rounds, all);
        var threads = new Thread[4];
        for (int i = 0; i < threads.Length; i++) { threads[i] = new Thread(() => Interlocked.Add(ref expected, Run(rounds, all))); threads[i].Start(); }
        foreach (Thread t in threads) t.Join();
        if (s_handled != expected) Wrong($"{s_handled} filters handled, {expected} expected");
        Console.WriteLine($"{s_handled} filters, {s_wrong} wrong");
        return s_wrong == 0 ? 100 : 101;
    }
}
