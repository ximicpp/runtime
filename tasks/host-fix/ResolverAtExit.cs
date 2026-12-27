// ResolverAtExit ms [threads]: Main returns while background threads create AssemblyDependencyResolver objects.
// hostpolicy reads its global g_init for each of them (corehost_resolve_component_dependencies), and exit() destroys g_init.
using System; using System.Runtime.Loader; using System.Threading;
static class R
{
    static int Main(string[] a)
    {
        int ms = int.Parse(a[0]), threads = a.Length > 1 ? int.Parse(a[1]) : 1, n = 0; string path = a.Length > 2 ? a[2] : typeof(R).Assembly.Location;
        for (int t = 0; t < threads; t++) new Thread(() => { while (true) { new AssemblyDependencyResolver(path); Interlocked.Increment(ref n); } }) { IsBackground = true }.Start();
        Thread.Sleep(ms); Console.WriteLine("end " + Volatile.Read(ref n) + " resolvers in " + ms + " ms"); return 100;
    }
}
