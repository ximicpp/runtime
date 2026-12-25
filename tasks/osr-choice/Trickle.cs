// The same hot code runs 60 times per second, and new methods are called for the first time at a steady rate.
// usage: Trickle <new methods per second> <seconds> [frame ms] [passes per frame]
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

static class Program
{
    static int Frame(Component[] c, int passes) { int r = 0; for (int p = 0; p < passes; p++) for (int i = 0; i < c.Length; i++) r += c[i].Update(0.016f); return r; }

    static void Main(string[] a)
    {
        double rate = double.Parse(a[0]), secs = double.Parse(a[1]), frameMs = a.Length > 2 ? double.Parse(a[2]) : 16.667;
        int passes = a.Length > 3 ? int.Parse(a[3]) : 60;
        Action[] cold = Cold.All; int next = 0, frames = (int)(secs * 1000 / frameMs);
        Component[] comps = Hot.Make();
        var hot = new double[frames]; var coldMs = new double[frames]; var at = new double[frames]; int sink = 0;
        double toMs = 1000.0 / Stopwatch.Frequency; long t0 = Stopwatch.GetTimestamp();
        for (int f = 0; f < frames; f++)
        {
            long s = Stopwatch.GetTimestamp(); double now = (s - t0) * toMs; at[f] = now;
            int want = Math.Min(cold.Length, (int)(now / 1000 * rate)); while (next < want) cold[next++]();
            long m = Stopwatch.GetTimestamp(); sink ^= Frame(comps, passes); long e = Stopwatch.GetTimestamp();
            coldMs[f] = (m - s) * toMs; hot[f] = (e - m) * toMs;
            while ((Stopwatch.GetTimestamp() - t0) * toMs < (f + 1) * frameMs) Thread.SpinWait(20); // no sleep: keeps the CPU clock steady
        }
        double Med(double from, double to) { var l = new List<double>(); for (int i = 0; i < frames; i++) if (at[i] >= from && at[i] < to) l.Add(hot[i]); l.Sort(); return l.Count == 0 ? 0 : l[l.Count / 2]; }
        double end = Med(secs * 900, secs * 1000), steady = double.Parse(Environment.GetEnvironmentVariable("STEADY") ?? "0"); if (steady == 0) steady = end;
        double fast = -1; for (int i = 0; i + 5 <= frames; i++) { bool ok = true; for (int j = i; j < i + 5; j++) ok &= hot[j] < steady * 1.5; if (ok) { fast = at[i]; break; } }
        double sum = 0, sumCold = 0; for (int i = 0; i < frames; i++) { sum += hot[i]; sumCold += coldMs[i]; }
        var skip = hot[Math.Min(frames - 1, 5)..]; Array.Sort(skip);
        Console.WriteLine($"rate={rate} new={next} hot_ms 0.5s={Med(400,600):F2} 1s={Med(900,1100):F2} 2s={Med(1900,2100):F2} 4s={Med(3900,4100):F2} end={end:F2} fast_after={fast:F0} total_hot={sum:F0} p99={skip[(int)(skip.Length*.99)]:F2} cold={sumCold:F1} cpu={Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds:F0}");
        if (Environment.GetEnvironmentVariable("SERIES") is string path) { using var w = new System.IO.StreamWriter(path); for (int i = 0; i < frames; i++) w.WriteLine($"{at[i]:F1} {coldMs[i]:F3} {hot[i]:F3}"); }
        if (sink == 42) Console.WriteLine();
    }
}
