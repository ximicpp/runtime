// Refuse <mcj|thread> <ioe|fnf|null> <profile>: Load refuses requests of other threads for LibB until the main thread has loaded it. mcj: the other thread
// is the one of ProfileOptimization. thread: a thread of the application that calls the method first.
using System; using System.IO; using System.Reflection; using System.Runtime.Loader; using System.Threading;
class Ctx : AssemblyLoadContext
{
    public int Main_ = Environment.CurrentManagedThreadId; public int Refused; public string How;
    public Ctx() : base("refuse") { }
    protected override Assembly Load(AssemblyName n)
    {
        if (!n.Name.StartsWith("Lib")) return null;
        foreach (var a in Assemblies) if (a.GetName().Name == n.Name) return a;
        if (Environment.CurrentManagedThreadId != Main_) { Refused++; if (How == "ioe") throw new InvalidOperationException("wrong thread"); if (How == "fnf") throw new FileNotFoundException("wrong thread"); }
        return null;
    }
}
static class P
{
    static int Main(string[] a)
    {
        string dir = Path.GetDirectoryName(typeof(P).Assembly.Location); var ctx = new Ctx { How = a[1] };
        Assembly L(string n) => ctx.LoadFromStream(new MemoryStream(File.ReadAllBytes(Path.Combine(dir, n + ".dll"))));
        var c = L("LibC").GetType("LibC.C"); object I(string m, params object[] p) => c.GetMethod(m).Invoke(null, p);
        if (a[0] == "mcj") { AssemblyLoadContext.Default.SetProfileOptimizationRoot(Path.GetDirectoryName(a[2])); AssemblyLoadContext.Default.StartProfileOptimization(Path.GetFileName(a[2])); }
        I("First"); Thread.Sleep(1000);
        if (a[0] == "thread") { var t = new Thread(() => { try { I("UseB", 1); } catch (TargetInvocationException e) { Console.Write($"[thread: {e.InnerException.GetType().Name}] "); } }); t.Start(); t.Join(); }
        L("LibB");
        int r; try { r = (int)I("UseB", 1); Console.WriteLine($"ok {r}, refused {ctx.Refused}"); r = 0; } catch (TargetInvocationException e) { Console.WriteLine($"FAILED on the main thread, refused {ctx.Refused}: {e.InnerException.GetType().Name} {e.InnerException.Message.Split('\n')[0]}"); r = 1; }
        I("Second"); I("Last"); if (a[0] == "mcj") AssemblyLoadContext.Default.StartProfileOptimization(null); return r;
    }
}
