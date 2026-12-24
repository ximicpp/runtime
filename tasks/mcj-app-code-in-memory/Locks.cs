// Locks <mcj|threads|tiered> <path|stream> <profile>
// The load context has a lock in Load and runs the module initializer of a library while it holds the lock. Another thread compiles a method
// meanwhile that needs Load, and the module initializer needs the same method. mcj: the other thread is the background thread of multi-core
// JIT. threads: a thread of the application that calls the method. tiered: the thread that compiles tier 1. Returns 3 after a deadlock.
using System; using System.IO; using System.Reflection; using System.Runtime.CompilerServices; using System.Runtime.Loader; using System.Threading;
class Ctx : AssemblyLoadContext
{
    readonly object gate = new(); public bool Stream; public string Dir; public Action InLock; public int Main_, OnOther; public bool Outside;
    public Ctx() : base("locks") { }
    public Assembly File_(string n) { string f = Path.Combine(Dir, n + ".dll"); return Stream ? LoadFromStream(new MemoryStream(File.ReadAllBytes(f))) : LoadFromAssemblyPath(f); }
    protected override Assembly Load(AssemblyName n)
    {
        if (Environment.CurrentManagedThreadId != Main_) Interlocked.Increment(ref OnOther);
        Assembly a = null; bool fresh = false;
        lock (gate)
        {
            foreach (var x in Assemblies) if (x.GetName().Name == n.Name) return x;
            if (!n.Name.StartsWith("Lib")) return null;
            a = File_(n.Name); fresh = true;
            if (!Outside) { InLock?.Invoke(); RuntimeHelpers.RunModuleConstructor(a.ManifestModule.ModuleHandle); }
        }
        if (fresh && Outside) { InLock?.Invoke(); RuntimeHelpers.RunModuleConstructor(a.ManifestModule.ModuleHandle); }
        return a;
    }
}
static class P
{
    static int Main(string[] a)
    {
        var ctx = new Ctx { Stream = a[1] == "stream", Dir = Path.GetDirectoryName(typeof(P).Assembly.Location), Main_ = Environment.CurrentManagedThreadId, Outside = Environment.GetEnvironmentVariable("OUTSIDE") == "1" };
        int hold = int.Parse(Environment.GetEnvironmentVariable("HOLD") ?? "0");
        new Thread(() => { Thread.Sleep(15000); Console.WriteLine($"DEADLOCK, Load ran on another thread {ctx.OnOther} times"); Thread.Sleep(hold * 1000); Environment.Exit(3); }) { IsBackground = true }.Start();
        var opt = AssemblyLoadContext.Default; int r = 0;
        if (a[0] == "mcj")
        {
            opt.SetProfileOptimizationRoot(Path.GetDirectoryName(a[2]));
            ctx.InLock = () => { opt.StartProfileOptimization(Path.GetFileName(a[2])); Thread.Sleep(1000); };
        }
        else
        {
            var s = ctx.File_("LibA").GetType("LibA.Shared"); s.GetMethod("Early").Invoke(null, null);
            if (a[0] == "threads") ctx.InLock = () => { new Thread(() => s.GetMethod("M").Invoke(null, null)).Start(); Thread.Sleep(1000); r += (int)s.GetMethod("M").Invoke(null, null); };
            else { var hot = s.GetMethod("Hot").CreateDelegate<Func<int, int>>(); ctx.InLock = () => { for (int k = 0; k < 40; k++) { for (int i = 0; i < 100; i++) r += hot(0); Thread.Sleep(10); } r += (int)s.GetMethod("UseDerived").Invoke(null, null); }; }
        }
        var reg = ctx.LoadFromAssemblyName(new AssemblyName("LibReg"));
        int c = (int)reg.GetType("LibReg.Registrar").GetField("Count").GetValue(null);
        if (a[0] == "mcj") opt.StartProfileOptimization(null);
        Console.WriteLine($"ok {c} {r}, Load ran on another thread {ctx.OnOther} times"); return c == 3 ? 0 : 1;
    }
}
