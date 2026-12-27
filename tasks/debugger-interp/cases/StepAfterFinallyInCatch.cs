using System;
using System.Runtime.CompilerServices;
class P
{
    static int s;
    [MethodImpl(MethodImplOptions.NoInlining)] static double K(double v) => v;
    [MethodImpl(MethodImplOptions.NoInlining)] static void H(int v) { s = s * 31 + v; }
    static int M(int a)
    {
        int r = a;
        try
        {
            H(1);
            throw new InvalidOperationException();
        }
        catch (InvalidOperationException)
        {
            try
            {
                H(r);
            }
            finally
            {
                H(2);
            }
            if ((K(3e9) == K(1e19)))
                throw new ArgumentException();
            H(3);
        }
        return r;
    }
    static int Main()
    {
        int r = M(1);
        H(r);
        r = M(2);
        H(r);
        Console.WriteLine(s);
        return 100;
    }
}
