// LoadTime.cs [rounds] [copies]: time of loading an assembly from a file into a new AssemblyLoadContext and running one method of it, one thread
using System; using System.Diagnostics; using System.IO; using System.Reflection; using System.Runtime.Loader;
public static class LoadTime
{
    public static int Probe(int v) => v + 1;
    static int Main(string[] a)
    {
        int rounds = a.Length > 0 ? int.Parse(a[0]) : 20, copies = a.Length > 1 ? int.Parse(a[1]) : 200;
        string dir = Path.Combine(Path.GetTempPath(), "lt-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(dir); byte[] bytes = File.ReadAllBytes(typeof(LoadTime).Assembly.Location);
        for (int i = 0; i < copies; i++) File.WriteAllBytes(Path.Combine(dir, i + ".dll"), bytes);
        double best = double.MaxValue; int sum = 0;
        for (int r = 0; r < rounds; r++)
        {
            long t = Stopwatch.GetTimestamp();
            for (int i = 0; i < copies; i++) sum += (int)new AssemblyLoadContext(null, false).LoadFromAssemblyPath(Path.Combine(dir, i + ".dll")).GetType("LoadTime").GetMethod("Probe").Invoke(null, new object[] { i });
            best = Math.Min(best, Stopwatch.GetElapsedTime(t).TotalMicroseconds / copies);
        }
        Directory.Delete(dir, true); Console.WriteLine($"{best:F2} us per assembly, best of {rounds} rounds, sum {sum}"); return 100;
    }
}
