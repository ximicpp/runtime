// The few parts of xunit that ShuffleThunks.cs needs, so that it runs without the test build
using System; using System.Collections.Generic; using System.Reflection;
namespace Xunit
{
    public class FactAttribute : Attribute { }
    public class TheoryAttribute : Attribute { }
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)] public class InlineDataAttribute : Attribute { public object[] Data; public InlineDataAttribute(params object[] data) { Data = data; } }
    public static class Assert
    {
        public static void Equal<T>(T expected, T actual) { if (!EqualityComparer<T>.Default.Equals(expected, actual)) throw new Exception($"expected {expected}, actual {actual}"); }
        public static T Throws<T>(Action action) where T : Exception { try { action(); } catch (T e) { return e; } throw new Exception("no " + typeof(T)); }
    }
}
static class Runner
{
    static int Main()
    {
        int count = 0, bad = 0;
        foreach (MethodInfo m in typeof(ShuffleThunks).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
        {
            var rows = new List<object[]>();
            if (m.IsDefined(typeof(Xunit.FactAttribute))) rows.Add(null);
            foreach (Xunit.InlineDataAttribute d in m.GetCustomAttributes<Xunit.InlineDataAttribute>()) rows.Add(d.Data);
            foreach (object[] row in rows)
            {
                count++;
                try { m.Invoke(null, row); Console.WriteLine($"{m.Name} pass"); } catch (Exception e) { bad++; Console.WriteLine($"{m.Name} FAIL {e}"); }
            }
        }
        Console.WriteLine($"{count} tests, {bad} fail");
        return bad == 0 && count >= 5 ? 100 : 101;
    }
}
