using System;
using System.Runtime.CompilerServices;
static class Program
{
    static int s;
    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool Filter(Exception e)
    {
        s++;
        return true;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Method()
    {
        s++;
        try
        {
            s++;
            throw new ArgumentException();
        }
        catch (Exception e) when (Filter(e))
        {
            s++;
        }
        s++;
    }
    static int Main()
    {
        s = 0;
        Method();
        s++;
        return s == 6 ? 100 : s;
    }
}
