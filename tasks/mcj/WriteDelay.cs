using System;
using System.IO;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Threading;

// With a write delay of 300 seconds, the profile must not be written after 5 seconds
class WriteDelay
{
    static int Main(string[] args)
    {
        string file = args[0];
        File.Delete(file);
        ProfileOptimization.SetProfileRoot(Environment.CurrentDirectory);
        ProfileOptimization.StartProfile(file);
        First();
        Thread.Sleep(5000);
        bool early = File.Exists(file);
        ProfileOptimization.StartProfile(null);
        Console.WriteLine($"written early: {early}, written at the end: {File.Exists(file)}");
        return !early && File.Exists(file) ? 100 : 1;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void First() { }
}
