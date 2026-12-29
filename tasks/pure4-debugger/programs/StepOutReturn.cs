using System;
using System.Runtime.CompilerServices;
static class Program
{
    static int s;
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Inner(int x)
    {
        s++;
        return x + 1;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Middle(int x)
    {
        return Inner(x);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Use(int x)
    {
        s++;
        return x;
    }
    static int Main()
    {
        s = 0;
        int r = Use(Middle(1));
        s++;
        return r == 2 && s == 3 ? 100 : s;
    }
}
