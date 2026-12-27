// HostBusy ms: Main returns while a background thread still loads assemblies, so the runtime asks the host for paths
using System; using System.IO; using System.Reflection; using System.Threading;
static class P
{
    static int Main(string[] a)
    {
        int ms = a.Length > 0 ? int.Parse(a[0]) : 20;
        string dir = a.Length > 1 ? a[1] : Path.GetDirectoryName(typeof(object).Assembly.Location);
        string[] files = Directory.GetFiles(dir, "System.*.dll");
        int count = 0;
        new Thread(() =>
        {
            foreach (string f in files)
            {
                try { Assembly.Load(Path.GetFileNameWithoutExtension(f)); } catch (Exception e) when (e is IOException or BadImageFormatException) { }
                Volatile.Write(ref count, count + 1);
            }
        }) { IsBackground = true }.Start();
        Thread.Sleep(ms);
        Console.WriteLine("end " + Volatile.Read(ref count) + " of " + files.Length);
        return 100;
    }
}
