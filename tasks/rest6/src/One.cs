// One TEST.dll TYPE: runs each public static method without parameters alone. 100 = all pass.
using System; using System.Linq; using System.Reflection;
class One
{
    static int Main(string[] a)
    {
        int bad = 0, n = 0;
        foreach (var m in Assembly.LoadFrom(System.IO.Path.GetFullPath(a[0])).GetType(a[1]).GetMethods(BindingFlags.Static | BindingFlags.Public).Where(m => m.GetParameters().Length == 0))
        {
            n++;
            try { m.Invoke(null, null); Console.WriteLine("PASS " + m.Name); }
            catch (TargetInvocationException e) { bad++; Console.WriteLine("FAIL " + m.Name + " " + e.InnerException.Message.Replace("\n", " ")); }
        }
        return n > 0 && bad == 0 ? 100 : 101;
    }
}
