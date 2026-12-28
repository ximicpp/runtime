// Dense.dll MB STEPS STRIDE: MB of 40-byte objects that lie without gaps after two compacting full collections. Every step stores one new object into an old one,
// STRIDE objects further on, then a timed generation 0 collection. The old object lies deep inside one long row of objects (a plug), so this shows whether a lookup still
// ends at the entries that earlier lookups have written. Prints the median pause in microseconds.
using System;
using System.Runtime;

sealed class Item { public object Other; public long Number, Unused; }

static class Dense
{
    static object s_sink;

    static int Main(string[] args)
    {
        int count = (int)((long)int.Parse(args[0]) * 1024 * 1024 / 40), steps = int.Parse(args[1]), stride = int.Parse(args[2]);
        var all = new Item[count];
        for (int i = 0; i < count; i++) { all[i] = new Item { Number = i }; if (i % 100 == 0) s_sink = new byte[80000]; }
        for (int i = 0; i < 2; i++) GC.Collect(2, GCCollectionMode.Forced, true, true);

        var pauses = new double[steps];
        for (int s = 0; s < steps; s++)
        {
            Item old = all[(long)(s + 1) * stride % count];
            old.Other = new object();
            for (int i = 0; i < 1000; i++) s_sink = new byte[100];
            TimeSpan before = GC.GetTotalPauseDuration();
            GC.Collect(0, GCCollectionMode.Forced, true);
            pauses[s] = (GC.GetTotalPauseDuration() - before).TotalMicroseconds;
            old.Other = null;
            GC.Collect(0, GCCollectionMode.Forced, true);
        }

        for (int i = 0; i < count; i++) if (all[i].Number != i) { Console.WriteLine("WRONG"); return 1; }
        Array.Sort(pauses);
        Console.WriteLine($"{pauses[steps / 2]:F1} us, 90 % {pauses[steps * 9 / 10]:F1}, collections {GC.CollectionCount(0)}/{GC.CollectionCount(1)}/{GC.CollectionCount(2)}");
        return 100;
    }
}
