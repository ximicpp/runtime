// Exits while a background thread is busy, after an assembly was loaded from memory. No interpreter is needed.
// Arguments: what to do (memory, disk, none), then the background thread (busy, idle, none)
using System;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;
using System.Threading;

public static class ExitAfterLoad
{
    static volatile int s_ready;

    public static string GetMarker() => nameof(ExitAfterLoad);

    static void Work()
    {
        // Allocates and frees native memory, as a compiler does
        s_ready = 1;
        while (true)
        {
            IntPtr p = System.Runtime.InteropServices.Marshal.AllocHGlobal(4096);
            System.Runtime.InteropServices.Marshal.FreeHGlobal(p);
        }
    }

    public static int Main(string[] args)
    {
        string path = typeof(ExitAfterLoad).Assembly.Location;
        if (args[1] != "none")
        {
            Thread t = new Thread(args[1] == "busy" ? Work : () => { s_ready = 1; Thread.Sleep(-1); }) { IsBackground = true };
            t.Start();
            while (s_ready == 0) Thread.Yield();
        }
        for (int i = 0; i < 2 && args[0] != "none"; i++)
        {
            Assembly a = args[0] == "disk"
                ? new AssemblyLoadContext("disk" + i).LoadFromAssemblyPath(path)
                : i == 0 ? Assembly.Load(File.ReadAllBytes(path))
                : new AssemblyLoadContext("stream").LoadFromStream(new MemoryStream(File.ReadAllBytes(path)));
            if ((string)a.GetType(nameof(ExitAfterLoad)).GetMethod(nameof(GetMarker)).Invoke(null, null) != nameof(ExitAfterLoad)) return 1;
        }
        Console.WriteLine("done");
        return 100;
    }
}
