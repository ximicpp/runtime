using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

[InlineArray(125000)]
struct Big { public long X; }

[InlineArray(50000)]
struct Big2 { public long X; }

class Program
{
    static async Task<long> Suspended(Task t)
    {
        Big b = default;
        b[0] = 1;
        await t;
        return b[0];
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static long Complete(TaskCompletionSource tcs, long v)
    {
        Big2 b = default;
        b[1] = v;
        tcs.SetResult();
        return b[1];
    }

    static void Main(string[] args)
    {
        var tcs = new TaskCompletionSource();
        Task<long> r = Suspended(tcs.Task);
        Console.WriteLine(Complete(tcs, 2));
        Console.WriteLine(r.Result);
    }
}
