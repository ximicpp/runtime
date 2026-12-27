// ExitCases <case> <code>: one way to end the process per run, always while background threads look up assemblies.
// Prints 200 lines, so that lost output shows up. Expected exit code: <code>, except for "unhandled".
using System; using System.Threading;
static class ExitCases
{
    static int Main(string[] a)
    {
        string how = a[0]; int code = int.Parse(a[1]), found = 0;
        for (int t = 0; t < 2; t++) { int id = t; new Thread(() => { for (int i = 0; ; i++) { Type.GetType("T, System.Net.WebHeaderCollection, Version=999." + id + "." + (i >> 15) + "." + (i & 0x7fff), throwOnError: false); Interlocked.Increment(ref found); } }) { IsBackground = true }.Start(); }
        while (Volatile.Read(ref found) == 0) Thread.Sleep(1);
        AppDomain.CurrentDomain.ProcessExit += (s, e) => Console.WriteLine("ProcessExit");
        for (int i = 0; i < 200; i++) Console.WriteLine("line " + i + " " + new string('x', 100));
        switch (how)
        {
            case "return": return code;
            case "exit": Environment.Exit(code); break;
            case "exit-thread": new Thread(() => Environment.Exit(code)).Start(); Thread.Sleep(Timeout.Infinite); break;
            case "exit-and-return": new Thread(() => Environment.Exit(code)).Start(); return code; // both at the same time
            case "exitcode": Environment.ExitCode = code; return code;
            case "unhandled": throw new InvalidOperationException("expected");
            case "unhandled-thread": new Thread(() => throw new InvalidOperationException("expected")).Start(); Thread.Sleep(Timeout.Infinite); break;
            case "foreground": new Thread(() => { Thread.Sleep(300); Console.WriteLine("foreground done"); }).Start(); return code; // the runtime waits for this thread
        }
        return 1;
    }
}
