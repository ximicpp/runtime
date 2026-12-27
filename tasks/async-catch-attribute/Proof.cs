// Runs the Main method of a built test in this process and counts the collections that the test makes. A skipped test makes none
using System; using System.Linq; using System.Reflection;
static class Proof
{
    static int Main(string[] a)
    {
        Assembly test = Assembly.LoadFrom(a[0]);
        Type platform = Assembly.LoadFrom(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(a[0]), "TestLibrary.dll")).GetType("TestLibrary.PlatformDetection");
        Console.WriteLine("IsMultithreadingSupported " + platform.GetProperty("IsMultithreadingSupported", BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null));
        Console.WriteLine("attributes " + string.Join(", ", test.GetType("GCAfterCatch").GetMethod("TestEntryPoint").GetCustomAttributesData().Select(x => x.AttributeType.Name)));
        int before = GC.CollectionCount(2); object result = "none"; string error = "none";
        try { result = test.EntryPoint.Invoke(null, test.EntryPoint.GetParameters().Length == 0 ? null : new object[] { new string[0] }); }
        catch (Exception e) { error = (e.InnerException ?? e).GetType().Name + " " + (e.InnerException ?? e).Message.Replace('\n', ' '); }
        Console.WriteLine($"PROOF Main returned {result}, exception {error}, {GC.CollectionCount(2) - before} full collections");
        return 0;
    }
}
