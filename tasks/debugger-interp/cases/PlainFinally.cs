using System;
using System.Runtime.CompilerServices;
class P
{
    static int s;
    [MethodImpl(MethodImplOptions.NoInlining)] static void H(int v) { s = s * 31 + v; }
    static int M(int a)
    {
        int r = a;
        try
        {
            H(1);
            r++;
        }
        finally
        {
            H(2);
            r++;
        }
        H(r);
        return r;
    }
    static int Main()
    {
        int r = M(1);
        return 100;
    }
}
