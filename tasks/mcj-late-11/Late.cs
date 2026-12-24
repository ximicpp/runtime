// Host <profile>: loads six libraries from memory, one after the other while it runs, like a program that loads its parts late.
// Multi-core JIT starts right after the first one is loaded. Prints for each library how many methods the main thread compiled.
using System; using System.Collections.Generic; using System.Diagnostics; using System.IO; using System.Reflection; using System.Runtime; using System.Runtime.CompilerServices; using System.Runtime.Loader; using System.Threading;
class Ctx : AssemblyLoadContext
{
    readonly Dictionary<string, Assembly> all = new(); public string Dir; public static int Main; public int Other;
    public Ctx() : base("custom") { }
    protected override Assembly Load(AssemblyName n) => n.Name.StartsWith("D") && n.Name.Length == 2 ? Get(n.Name) : null;
    public Assembly Get(string n)
    {
        lock (all) if (all.TryGetValue(n, out var a)) return a;
        if (Environment.CurrentManagedThreadId != Main) Other++;
        var b = LoadFromStream(new MemoryStream(File.ReadAllBytes(Path.Combine(Dir, n + ".dll"))));
        lock (all) return all.TryAdd(n, b) ? b : all[n];
    }
}
static class Program
{
    static int Main(string[] a)
    {
        Ctx.Main = Environment.CurrentManagedThreadId;
        var ctx = new Ctx { Dir = Path.Combine(Path.GetDirectoryName(typeof(Program).Assembly.Location), "dll") };
        long Mine() => JitInfo.GetCompiledMethodCount(true); double Ms() => JitInfo.GetCompilationTime(true).TotalMilliseconds;
        var run = new Func<int, int, int>[6]; var count = new long[6]; var ms = new double[6]; int r = 0;
        void Load(int k) { run[k] = ctx.Get("D" + k).GetType($"D{k}.All").GetMethod("Run").CreateDelegate<Func<int, int, int>>(); }
        void Call(int k, int from, int to) { long c = Mine(); double t = Ms(); r += run[k](from, to); count[k] += Mine() - c; ms[k] += Ms() - t; }
        var w = Stopwatch.StartNew();
        Load(0);
        if (a[0] != "-") { ProfileOptimization.SetProfileRoot(Path.GetDirectoryName(Path.GetFullPath(a[0]))); ProfileOptimization.StartProfile(Path.GetFileName(a[0])); }
        for (int k = 0; k < 6; k++) { if (k > 0) Load(k); Call(k, 0, 1250); if (k > 0) Call(k - 1, 1250, 2500); }
        Call(5, 1250, 2500);
        double total = w.Elapsed.TotalMilliseconds;
        Console.WriteLine($"{total:F0} ms, main thread compiled {string.Join(" ", count)} methods in {string.Join(" ", Array.ConvertAll(ms, x => x.ToString("F0")))} ms, {ctx.Other} libraries loaded by another thread, {r}");
        ProfileOptimization.StartProfile(null);
        return 0;
    }
}
