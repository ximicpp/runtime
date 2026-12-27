// An interpreted runtime-async method that was resumed, catches an exception and then lets a GC run loses its return value.
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

class ResumeCatchGC
{
    struct Big { public long A, B, C, D; }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static async Task<int> CatchThenCollect(int value)
    {
        await Task.Yield();
        try { throw new InvalidOperationException(); }
        catch (InvalidOperationException) { }
        GC.Collect(0);
        return value;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static async Task<int> OnlyCollect(int value)
    {
        await Task.Yield();
        GC.Collect(0);
        return value;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static async Task<string> CatchThenCollectString(int value)
    {
        await Task.Yield();
        try { throw new InvalidOperationException(); }
        catch (InvalidOperationException) { }
        GC.Collect(0);
        return "s" + value;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static async Task<int> CollectThenCatch(int value)
    {
        await Task.Yield();
        GC.Collect(0);
        try { throw new InvalidOperationException(); }
        catch (InvalidOperationException) { }
        return value;
    }

    static int Main(string[] args)
    {
        int n = args.Length > 0 ? int.Parse(args[0]) : 100;
        int catchFirst = 0, only = 0, str = 0, collectFirst = 0;
        for (int i = 1; i <= n; i++)
        {
            if (OnlyCollect(i).GetAwaiter().GetResult() != i) only++;
            if (CollectThenCatch(i).GetAwaiter().GetResult() != i) collectFirst++;
            if (CatchThenCollect(i).GetAwaiter().GetResult() != i) catchFirst++;
            if (CatchThenCollectString(i).GetAwaiter().GetResult() != "s" + i) str++;
        }
        Console.WriteLine($"wrong of {n}: only collect {only}, collect then catch {collectFirst}, catch then collect {catchFirst}, the same with a string {str}");
        return only + collectFirst + catchFirst + str == 0 ? 100 : 1;
    }
}
