using System; using System.Diagnostics; using System.Reflection; using System.Runtime.CompilerServices; using System.Runtime.Loader;
// The program loads itself into an AssemblyLoadContext that can be unloaded, runs methods there until they are hot, and unloads it. The objects
// of its static readonly fields must go away. The thread that optimizes in the background keeps an assembly alive while it compiles a
// method of it, so this can take some more collections (the official test Runtime_100437 allows 10 and then sometimes fails), but not forever.
public static class Program
{
    class Context : AssemblyLoadContext { public Context() : base(isCollectible: true) { } }
    class Holder { public static readonly object One = new object(); }
    class Generic<T> { public static readonly object One = new object(); }
    class GenericArray<T> { public static readonly int[] One = new int[0]; }
    static int s_unloads, s_never, s_late, s_most; static double s_latest;
    static object Get(Type t) => t.GetField("One", BindingFlags.Static | BindingFlags.Public).GetValue(null);
    public static WeakReference Type(Assembly outside) => new WeakReference(Holder.One, true);
    public static WeakReference Shared(Assembly outside) => new WeakReference(Get(outside.GetType("Program+Generic`1", true).MakeGenericType(typeof(Program))), true);
    public static WeakReference Array(Assembly outside) => new WeakReference(Get(outside.GetType("Program+GenericArray`1", true).MakeGenericType(typeof(Program))), true);
    public static WeakReference Empty(Assembly outside) => new WeakReference(System.Array.Empty<Holder>(), true);
    public static WeakReference Assembly(Assembly outside) => new WeakReference(typeof(Program).Assembly, true);

    [MethodImpl(MethodImplOptions.NoInlining)] static WeakReference Load(string method, int calls)
    {
        Assembly inside = new Context().LoadFromAssemblyPath(typeof(Program).Assembly.Location); MethodInfo m = inside.GetType("Program").GetMethod(method);
        WeakReference r = null; for (int i = 0; i < calls; i++) r = (WeakReference)m.Invoke(null, new object[] { typeof(Program).Assembly }); return r;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static bool IsAlive(WeakReference r) => r.Target != null;
    static void One(string method, int calls)
    {
        WeakReference r = Load(method, calls); var w = Stopwatch.StartNew(); int n = 0; s_unloads++;
        while (true)
        {
            GC.Collect(); GC.WaitForPendingFinalizers(); n++;
            if (!IsAlive(r)) break;
            if (w.ElapsedMilliseconds > 20000) { s_never++; Console.WriteLine($"{method}, {calls} calls: NOT COLLECTED after {n} collections"); return; }
        }
        s_most = Math.Max(s_most, n); if (n > 10) { s_late++; s_latest = Math.Max(s_latest, w.Elapsed.TotalMilliseconds); }
    }
    public static int Main(string[] a)
    {
        int rounds = a.Length > 0 ? int.Parse(a[0]) : 6;
        for (int i = 0; i < rounds; i++) foreach (int calls in new[] { 1, 2, 80 }) foreach (string m in new[] { "Type", "Shared", "Array", "Empty", "Assembly" }) One(m, calls);
        Console.WriteLine($"{s_unloads} unloads, {s_never} not collected");
        Console.WriteLine($"GCs: most {s_most}, more than 10 in {s_late} cases, latest after {s_latest:F0} ms"); // differs in each run, not compared
        return s_never == 0 ? 100 : 1;
    }
}
