// The same without GC.Collect: ordinary allocations after the catch, many calls in flight.
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

class ResumeCatchAlloc
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    static async Task<int> CatchThenAllocate(int value, bool fail)
    {
        await Task.Yield();
        int sum = 0;
        try { if (fail) throw new InvalidOperationException(); }
        catch (InvalidOperationException) { sum = 1; }
        for (int i = 0; i < 200; i++) sum += new byte[1000].Length;
        return value + sum - 200000 - (fail ? 1 : 0);
    }

    static int Main(string[] args)
    {
        int n = args.Length > 0 ? int.Parse(args[0]) : 100, wrongCatch = 0, wrongNoCatch = 0;
        for (int i = 1; i <= n; i++)
        {
            Task<int>[] a = new Task<int>[50], b = new Task<int>[50];
            for (int k = 0; k < 50; k++) { a[k] = CatchThenAllocate(i + k, true); b[k] = CatchThenAllocate(i + k, false); }
            for (int k = 0; k < 50; k++) { if (a[k].GetAwaiter().GetResult() != i + k) wrongCatch++; if (b[k].GetAwaiter().GetResult() != i + k) wrongNoCatch++; }
        }
        Console.WriteLine($"calls {n * 50}: wrong with catch {wrongCatch}, without {wrongNoCatch}");
        return wrongCatch + wrongNoCatch == 0 ? 100 : 1;
    }
}
