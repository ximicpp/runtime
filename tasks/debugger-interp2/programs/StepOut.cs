using System;
using System.Runtime.CompilerServices;
class Program
{
    static int Main()
    {
        CatchesItsOwn(1);
        return 100;                                     // step out of CatchesItsOwn has to stop here or in line 7
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Throw(int a)
    {
        if (a > 0) throw new InvalidOperationException();
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int CatchesItsOwn(int a)
    {
        try
        {
            Throw(a);                                   // breakpoint, then step out
        }
        catch (InvalidOperationException)
        {
            a = 7;                                      // x64 stops here
        }
        return a;
    }
}
