// RunCsc <profile or -> <csc.dll> <arguments>: runs the C# compiler in this process, with a profile for multi-core JIT
using System; using System.Diagnostics; using System.IO; using System.Linq; using System.Reflection; using System.Runtime; using System.Runtime.Loader;
static class RunCsc
{
    static int Main(string[] a)
    {
        string directory = Path.GetDirectoryName(a[1]);
        AssemblyLoadContext.Default.Resolving += (c, n) => File.Exists(Path.Combine(directory, n.Name + ".dll")) ? c.LoadFromAssemblyPath(Path.Combine(directory, n.Name + ".dll")) : null;
        foreach (string f in new[] { "csc", "Microsoft.CodeAnalysis", "Microsoft.CodeAnalysis.CSharp" }) AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(directory, f + ".dll"));
        if (a[0] != "-") { ProfileOptimization.SetProfileRoot(Path.GetDirectoryName(a[0])); ProfileOptimization.StartProfile(Path.GetFileName(a[0])); }
        long start = Stopwatch.GetTimestamp();
        object r = Assembly.LoadFrom(a[1]).EntryPoint.Invoke(null, new object[] { a.Skip(2).ToArray() });
        double ms = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        Console.WriteLine($"{r ?? 0} {ms:F1} {JitInfo.GetCompilationTime(true).TotalMilliseconds:F1} {JitInfo.GetCompilationTime().TotalMilliseconds:F1} {JitInfo.GetCompiledMethodCount(true)}");
        if (a[0] != "-") ProfileOptimization.StartProfile(null);
        return r is int i ? i : 0;
    }
}
