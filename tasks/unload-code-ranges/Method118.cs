using System;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;
using System.Threading;

public class Program
{
    static volatile Func<int>[] s_delegates = [];
    public static void Main()
    {
        byte[] image = File.ReadAllBytes(typeof(Program).Assembly.Location);
        for (int i = 0; i < 2 * Environment.ProcessorCount; i++)
            new Thread(() => { while (true) foreach (Func<int> d in s_delegates) _ = ((Func<int>)d.Clone()).Method; }).Start();
        while (true)
        {
            s_delegates = LoadAndUnload(image);
            for (int i = 0; i < 3; i++) { GC.Collect(); GC.WaitForPendingFinalizers(); }
        }
    }
    static Func<int>[] LoadAndUnload(byte[] image) // every third assembly stays loaded until its delegate is replaced
    {
        var methods = new MethodInfo[60];
        for (int i = 0; i < methods.Length; i++)
        {
            var context = new AssemblyLoadContext(null, isCollectible: true);
            methods[i] = context.LoadFromStream(new MemoryStream(image)).GetType("Program").GetMethod("Create");
            context.Unload();
        }
        foreach (MethodInfo m in methods) m.MethodHandle.GetFunctionPointer();
        var delegates = new Func<int>[20];
        for (int i = 0; i < delegates.Length; i++) delegates[i] = (Func<int>)methods[3 * i].Invoke(null, null);
        return delegates;
    }
    public static Func<int> Create() => new Program().Method;
    int Method() => 0;
}
