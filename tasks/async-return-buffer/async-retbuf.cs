using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// "x = await F()" in a try block: if F fails, x has to keep the value that it had before, also if F was suspended before it failed.
public static class Program
{
    private static int s_wrong;

    private static void Check(string name, int round, string expected, string actual)
    {
        if (expected != actual)
        {
            s_wrong++;
            if (round < 2 || round == 199)
                Console.WriteLine($"WRONG {name} round {round}: expected {expected}, got {actual}");
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static async Task<string> KeepsBig(bool suspend)
    {
        Big x = new Big(1);
        try { x = await AsyncCallee.GetBig(50, suspend, fail: true); }
        catch (InvalidOperationException) { }
        return x.ToString();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static async Task<string> KeepsFirstResult(bool suspend)
    {
        Big x = default;
        try
        {
            x = await AsyncCallee.GetBig(20, suspend, fail: false);
            x = await AsyncCallee.GetBig(50, suspend, fail: true);
        }
        catch (InvalidOperationException) { }
        return x.ToString();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static async Task<string> KeepsReferences(bool suspend)
    {
        BigWithReferences x = new BigWithReferences("old");
        try { x = await AsyncCallee.GetBigWithReferences("new", suspend, fail: true); }
        catch (InvalidOperationException) { }
        return x.ToString();
    }

    // Returned in registers: no return buffer
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static async Task<string> KeepsSmall(bool suspend)
    {
        Small x = new Small(1);
        try { x = await AsyncCallee.GetSmall(50, suspend, fail: true); }
        catch (InvalidOperationException) { }
        return x.ToString();
    }

    private static async Task Run()
    {
        for (int i = 0; i < 200; i++)
        {
            Check("KeepsBig", i, "1,2,3,4", await KeepsBig(true));
            Check("KeepsFirstResult", i, "20,21,22,23", await KeepsFirstResult(true));
            Check("KeepsReferences", i, "olda,oldb,oldc", await KeepsReferences(true));
            Check("KeepsSmall", i, "1,2", await KeepsSmall(true));

            Check("KeepsBig, not suspended", i, "1,2,3,4", await KeepsBig(false));
            Check("KeepsFirstResult, not suspended", i, "20,21,22,23", await KeepsFirstResult(false));
            Check("KeepsReferences, not suspended", i, "olda,oldb,oldc", await KeepsReferences(false));
            Check("KeepsSmall, not suspended", i, "1,2", await KeepsSmall(false));
        }
    }

    public static int Main()
    {
        Run().GetAwaiter().GetResult();
        Console.WriteLine(s_wrong == 0 ? "PASS" : $"FAIL {s_wrong} wrong");
        return s_wrong == 0 ? 100 : 101;
    }
}
