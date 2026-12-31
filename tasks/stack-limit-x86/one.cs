// one.dll ASSEMBLY TYPE METHOD: calls one test of an assembly. The conditions in its attributes don't count here
using System; using System.Reflection;
class One
{
    static int Main(string[] a)
    {
        try { Assembly.LoadFrom(a[0]).GetType(a[1], true).GetMethod(a[2], BindingFlags.Public | BindingFlags.Static).Invoke(null, null); Console.WriteLine("ONE: passed"); return 100; }
        catch (TargetInvocationException e) { Console.WriteLine("ONE: failed " + e.InnerException); return 101; }
    }
}
