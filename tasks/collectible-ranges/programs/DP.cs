using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Threading;

// Unloadable libraries whose code only CALLS delegates. No program code asks for the method of a delegate.
// Loading pattern of the test of number 118. DP.dll seconds
public class Program
{
    static volatile Func<int>[] s_delegates = [];
    static volatile bool s_stop; static long s_calls; static int s_libs;
    [MethodImpl(MethodImplOptions.AggressiveOptimization)] // not instrumented, so this call isn't profiled
    static void Reader() { long n = 0; while (!s_stop) foreach (Func<int> d in s_delegates) n += d(); Interlocked.Add(ref s_calls, n); }
    public static void Main(string[] a)
    {
        byte[] image = File.ReadAllBytes(typeof(Program).Assembly.Location);
        var t = new Thread[2 * Environment.ProcessorCount];
        for (int i = 0; i < t.Length; i++) { t[i] = new Thread(Reader); t[i].Start(); }
        long start = Environment.TickCount64, end = start + 1000 * int.Parse(a[0]);
        while (Environment.TickCount64 < end)
        {
            s_delegates = LoadAndUnload(image);
            for (int i = 0; i < 3; i++) { GC.Collect(); GC.WaitForPendingFinalizers(); }
        }
        s_stop = true; foreach (var x in t) x.Join();
        Console.WriteLine($"done, libraries {s_libs}, delegate calls in libraries {s_calls}");
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static Func<int>[] LoadAndUnload(byte[] image)
    {
        var methods = new MethodInfo[60];
        for (int i = 0; i < methods.Length; i++)
        {
            var context = new AssemblyLoadContext(null, isCollectible: true);
            methods[i] = context.LoadFromStream(new MemoryStream(image)).GetType("Plugin").GetMethod("Create");
            context.Unload(); s_libs++;
        }
        foreach (MethodInfo m in methods) m.MethodHandle.GetFunctionPointer();
        var delegates = new Func<int>[20];
        for (int i = 0; i < delegates.Length; i++) delegates[i] = (Func<int>)methods[3 * i].Invoke(null, null);
        return delegates;
    }
}
public class Plugin
{
    Func<int> _f;
    public static Func<int> Create() { var p = new Plugin(); p._f = p.One; return p.Work; }
    int Work() { int s = 0; Func<int> f = _f; for (int i = 0; i < 100; i++) s += f(); return s; }
    int One() => 1;
}
