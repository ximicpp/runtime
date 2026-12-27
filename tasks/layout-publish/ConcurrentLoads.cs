// Many threads load the same new copy of a DLL at the same moment, each into its own AssemblyLoadContext.
using System; using System.IO; using System.Reflection; using System.Runtime.Loader; using System.Threading;
static class ConcurrentLoads
{
    static int Main(string[] a)
    {
        int seconds = a.Length > 0 ? int.Parse(a[0]) : 20, workers = a.Length > 1 ? int.Parse(a[1]) : 3;
        string dir = Path.Combine(Path.GetTempPath(), "cl-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(dir);
        byte[] bytes = File.ReadAllBytes(typeof(ConcurrentLoads).Assembly.Location);
        long rounds = 0; int failures = 0; string path = null; var start = new Barrier(workers + 1); var end = new Barrier(workers + 1); bool stop = false;
        for (int w = 0; w < workers; w++)
            new Thread(() => { while (true) { start.SignalAndWait(); if (stop) return;
                var alc = new AssemblyLoadContext(null, isCollectible: true);
                try { alc.LoadFromAssemblyPath(path); }
                catch (Exception e) { if (Interlocked.Increment(ref failures) <= 3) Console.WriteLine($"round {rounds}, length {new FileInfo(path).Length}: {e.GetType()}: {e.Message}"); }
                alc.Unload(); end.SignalAndWait(); } }) { IsBackground = true }.Start();
        long t = Environment.TickCount64;
        while (Environment.TickCount64 - t < seconds * 1000)
        {
            path = Path.Combine(dir, $"copy-{rounds}.dll"); File.WriteAllBytes(path, bytes);
            start.SignalAndWait(); end.SignalAndWait(); File.Delete(path); rounds++;
            if (rounds % 256 == 0) { GC.Collect(); GC.WaitForPendingFinalizers(); }
        }
        stop = true; start.SignalAndWait(); Directory.Delete(dir, true);
        Console.WriteLine($"TOTAL {rounds} rounds, {rounds * workers} loads, {failures} failures");
        return failures == 0 ? 100 : 101;
    }
}
