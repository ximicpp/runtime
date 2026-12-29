using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

// Without an argument: starts itself 160 times, 8 at a time, beside 3 endless loops per processor.
// "wait": the first statement of the program waits for the finalizer thread.
if (args is ["wait"])
{
    GC.WaitForPendingFinalizers();
    return;
}
if (args is ["loop"])
{
    while (true) { }
}

Process Start(string argument) => Process.Start(new ProcessStartInfo(Environment.ProcessPath!, argument) { UseShellExecute = false })!;

Process[] loops = [.. Enumerable.Range(0, 3 * Environment.ProcessorCount).Select(_ => Start("loop"))];
List<Process> children = [];
for (int i = 0; i < 20; i++)
{
    Process[] group = [.. Enumerable.Range(0, 8).Select(_ => Start("wait"))];
    children.AddRange(group);
    Stopwatch time = Stopwatch.StartNew();
    foreach (Process child in group)
    {
        child.WaitForExit((int)Math.Max(0, 30_000 - time.ElapsedMilliseconds));
    }
}
foreach (Process loop in loops)
{
    loop.Kill();
}

// The machine is idle now, so a process that is only slow ends soon
Thread.Sleep(10_000);
Process[] hung = [.. children.Where(child => !child.HasExited)];
Console.WriteLine($"{hung.Length} of {children.Count} processes hang");
foreach (Process child in hung)
{
    child.Kill();
}
