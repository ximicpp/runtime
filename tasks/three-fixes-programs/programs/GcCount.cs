// Prints the number of collections at the end, as proof that the GC stress setting was active.
using System;
internal static class StartupHook
{
    public static void Initialize() => AppDomain.CurrentDomain.ProcessExit += (s, e) => Console.Error.WriteLine($"[collections {GC.CollectionCount(0)}]");
}
