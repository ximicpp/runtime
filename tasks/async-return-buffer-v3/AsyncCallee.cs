using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

public struct Big
{
    public long A, B, C, D;
    public Big(long a) { A = a; B = a + 1; C = a + 2; D = a + 3; }
    public override string ToString() => $"{A},{B},{C},{D}";
}

public struct BigWithReferences
{
    public string A, B, C;
    public BigWithReferences(string s) { A = s + "a"; B = s + "b"; C = s + "c"; }
    public override string ToString() => $"{A ?? "null"},{B ?? "null"},{C ?? "null"}";
}

public struct Small
{
    public long A, B;
    public Small(long a) { A = a; B = a + 1; }
    public override string ToString() => $"{A},{B}";
}

// This assembly is interpreted, the assembly of the caller is compiled.
public static class AsyncCallee
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static async Task Prepare(bool suspend, bool fail)
    {
        if (suspend)
            await Task.Yield();
        if (fail)
            throw new InvalidOperationException();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Big> GetBig(long value, bool suspend, bool fail)
    {
        if (suspend)
            await Task.Yield();
        if (fail)
            throw new InvalidOperationException();
        return new Big(value);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<BigWithReferences> GetBigWithReferences(string value, bool suspend, bool fail)
    {
        await Prepare(suspend, fail);
        return new BigWithReferences(value);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Small> GetSmall(long value, bool suspend, bool fail)
    {
        if (suspend)
            await Task.Yield();
        if (fail)
            throw new InvalidOperationException();
        return new Small(value);
    }
}
