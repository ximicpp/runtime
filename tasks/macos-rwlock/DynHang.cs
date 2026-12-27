// Several threads create unloadable dynamic assemblies while the finalizer thread unloads others.
// Seen on macOS arm64, main, Checked: the process hangs. DynHang.dll <seconds>; exit code 100 = right
using System; using System.Linq; using System.Reflection; using System.Reflection.Emit; using System.Threading;
static class P
{
    static volatile bool stop; static int count;
    static int Main(string[] a)
    {
        int seconds = a.Length > 0 ? int.Parse(a[0]) : 5;
        var ts = Enumerable.Range(0, 8).Select(k => new Thread(() =>
        {
            for (int i = 0; !stop; i++)
            {
                var t = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("U" + k + "_" + i), AssemblyBuilderAccess.RunAndCollect).DefineDynamicModule("m").DefineType("T", TypeAttributes.Public);
                t.DefineField("f", typeof(string), FieldAttributes.Public); t.CreateType(); Interlocked.Increment(ref count);
            }
        })).ToArray();
        foreach (var t in ts) t.Start();
        new Thread(() => { while (!stop) { GC.Collect(1); GC.WaitForPendingFinalizers(); Thread.Sleep(2); } }).Start();
        Thread.Sleep(seconds * 1000); stop = true; foreach (var t in ts) t.Join(); Console.WriteLine(count + " assemblies"); return 100;
    }
}
