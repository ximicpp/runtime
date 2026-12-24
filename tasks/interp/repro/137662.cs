using System;
using System.Runtime.CompilerServices;

class Tracked
{
    public static bool Finalized;
    ~Tracked() { Finalized = true; }
}

class Program
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    static Tracked MakeA() => new Tracked();

    [MethodImpl(MethodImplOptions.NoInlining)]
    static Tracked MakeB() => new Tracked();

    [MethodImpl(MethodImplOptions.NoInlining)]
    static int CollectAll()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        return 1;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool Check(Tracked t, int x)
    {
        Console.WriteLine("Tracked finalized before use: " + Tracked.Finalized);
        GC.KeepAlive(t);
        return true;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Test(bool flag)
    {
        try
        {
            throw new Exception();
        }
        catch (Exception) when (Check(flag ? MakeA() : MakeB(), CollectAll()))
        {
        }
    }

    static void Main(string[] args)
    {
        Test(args.Length == 0);
    }
}
