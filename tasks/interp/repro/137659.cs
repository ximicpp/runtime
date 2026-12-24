using System;
using System.Runtime.CompilerServices;
using System.Threading;

[InlineArray(1 << 20)]
struct Big { byte b; }

class Program
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Huge(int n)
    {
        Span<Big> s = stackalloc Big[n];
        return s.Length;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Small(int n)
    {
        Span<byte> s = stackalloc byte[n];
        s[n - 1] = 1;
        return s.Length;
    }

    static void Main(string[] args)
    {
        var t = new Thread(() =>
        {
            bool oom = false;
            try { Huge(int.MaxValue); }
            catch (OutOfMemoryException) { oom = true; }
            int r = Small(64);
            Console.WriteLine("oom=" + oom + " small=" + r);
        });
        t.Start();
        t.Join();
    }
}
