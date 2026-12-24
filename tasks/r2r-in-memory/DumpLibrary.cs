using System;
using System.Runtime.CompilerServices;

public static class DumpLibrary
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int Outer(int x)
    {
        try
        {
            return Middle(new string('a', x), x) + 1;
        }
        finally
        {
            GC.KeepAlive(x);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int Middle(string s, int x) => Inner<string>(s, x) + s.Length;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int Inner<T>(T value, int x)
    {
        if (x > 0)
        {
            Environment.FailFast("The dump is wanted");
        }

        return value.GetHashCode();
    }
}
