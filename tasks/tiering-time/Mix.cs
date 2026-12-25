// A server-like mix of library work. usage: Mix <seconds> <threads>. Prints requests done per 250 ms.
using System; using System.Collections.Generic; using System.Diagnostics; using System.Globalization; using System.Linq; using System.Text; using System.Text.Json; using System.Text.RegularExpressions; using System.Threading;
record Order(int Id, string Customer, decimal Total, List<Line> Lines, DateTime When); record Line(string Sku, int Qty, double Price);
static class Program
{
    static int Request(int seed, Regex re)
    {
        var rnd = new Random(seed); var o = new Order(seed, "customer-" + rnd.Next(1000), rnd.Next(100000) / 100m, new(), DateTime.UnixEpoch.AddSeconds(seed));
        for (int i = 0; i < 12; i++) o.Lines.Add(new Line("sku" + rnd.Next(500), rnd.Next(1, 9), rnd.NextDouble() * 100));
        string json = JsonSerializer.Serialize(o); var back = JsonSerializer.Deserialize<Order>(json)!;
        var bySku = back.Lines.GroupBy(l => l.Sku).ToDictionary(g => g.Key, g => g.Sum(l => l.Qty * l.Price));
        var sb = new StringBuilder(); foreach (var kv in bySku.OrderByDescending(k => k.Value).ThenBy(k => k.Key, StringComparer.Ordinal)) sb.Append(kv.Key).Append('=').Append(kv.Value.ToString("F2", CultureInfo.InvariantCulture)).Append(';');
        int m = 0; foreach (Match x in re.Matches(sb.ToString())) m += x.Length;
        var set = new HashSet<(int, string)>(); foreach (var l in back.Lines) set.Add((l.Qty, l.Sku));
        var a = back.Lines.Select(l => l.Price).ToArray(); Array.Sort(a, (x, y) => y.CompareTo(x));
        using var doc = JsonDocument.Parse(json); foreach (var p in doc.RootElement.EnumerateObject()) m += p.Name.Length;
        return m + set.Count + (int)a[0];
    }
    static void Main(string[] a)
    {
        double secs = double.Parse(a[0], CultureInfo.InvariantCulture); int n = int.Parse(a[1]), slots = (int)(secs * 4); var done = new int[n][]; long t0 = Stopwatch.GetTimestamp(); var th = new Thread[n]; int sink = 0;
        for (int k = 0; k < n; k++) { int id = k; done[id] = new int[slots]; th[id] = new Thread(() => { var re = new Regex(@"sku(\d+)=(\d+)\.\d\d"); int s = 0, i = 0; while (true) { s += Request(id * 1000003 + i++, re); int slot = (int)((Stopwatch.GetTimestamp() - t0) * 4.0 / Stopwatch.Frequency); if (slot >= slots) break; done[id][slot]++; } Interlocked.Add(ref sink, s); }); th[id].Start(); }
        foreach (var t in th) t.Join(); Console.WriteLine(string.Join(" ", Enumerable.Range(0, slots).Select(s => done.Sum(d => d[s])))); if (sink == 1) Console.WriteLine();
    }
}
