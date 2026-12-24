// ReadDump.dll <dump> <dac>: prints how the code of the methods on the stack of the main thread was made
using System;
using System.Linq;
using Microsoft.Diagnostics.Runtime;

DataTargetOptions options = new() { VerifyDacOnWindows = false };
using DataTarget target = DataTarget.LoadDump(args[0], options);
using ClrRuntime runtime = target.ClrVersions.Single().CreateRuntime(args[1], ignoreMismatch: true);
foreach (ClrThread thread in runtime.Threads)
{
    foreach (ClrStackFrame frame in thread.EnumerateStackTrace().Where(f => f.Method is not null))
    {
        string name = frame.Method.Name;
        Console.WriteLine($"frame {frame.Method.Type.Name}.{(name.Contains('[') ? name[..name.IndexOf('[')] : name)} {frame.Method.CompilationType}");
    }
}
