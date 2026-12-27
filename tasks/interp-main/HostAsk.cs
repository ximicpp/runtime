// HostAsk ms [threads]: Main returns while background threads still look up an assembly with a version that is too high.
// Every lookup uses a new version, so nothing is cached and the runtime asks the host for the path each time. JIT, default settings.
using System; using System.IO; using System.Reflection; using System.Threading;
static class P
{
    static int Main(string[] a)
    {
        int ms = a.Length > 0 ? int.Parse(a[0]) : 20, threads = a.Length > 1 ? int.Parse(a[1]) : 1, count = 0;
        string other = "none";
        for (int t = 0; t < threads; t++)
        {
            int id = t;
            new Thread(() =>
            {
                for (int i = 0; ; i++)
                {
                    try { Type.GetType("T, System.Net.WebHeaderCollection, Version=999." + id + "." + (i >> 15) + "." + (i & 0x7fff), throwOnError: false); }
                    catch (Exception e) when (e is IOException or BadImageFormatException) { other = e.GetType().Name; }
                    Interlocked.Increment(ref count);
                }
            }) { IsBackground = true }.Start();
        }
        Thread.Sleep(ms);
        Console.WriteLine("end " + Volatile.Read(ref count) + " lookups in " + ms + " ms, exception: " + other);
        return 100;
    }
}
