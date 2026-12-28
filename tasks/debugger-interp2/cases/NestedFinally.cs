using System;
using System.Runtime.CompilerServices;
class P
{
    static int s;
    [MethodImpl(MethodImplOptions.NoInlining)] static void H(int v) { s = s * 31 + v; }
    static int Nested(int a)
    {
        try
        {
            H(1);
            throw new InvalidOperationException();
        }
        catch (InvalidOperationException)
        {
            try
            {
                try
                {
                    H(2);
                }
                finally
                {
                    H(3);
                }
                H(4);
            }
            finally
            {
                try
                {
                    H(5);
                }
                finally
                {
                    H(6);
                }
                H(7);
            }
            H(8);
        }
        return a;
    }
    static int Loop(int a)
    {
        for (int i = 0; i < 2; i++)
        {
            try
            {
                if (i == a)
                    continue;
                H(i);
            }
            finally
            {
                H(9);
            }
            H(10);
        }
        return a;
    }
    static int Recurse(int a)
    {
        try
        {
            H(a);
        }
        finally
        {
            if (a > 0)
                Recurse(a - 1);
        }
        return a;
    }
    static int Thrown(int a)
    {
        try
        {
            try
            {
                throw new InvalidOperationException();
            }
            finally
            {
                H(11);
            }
        }
        catch (InvalidOperationException)
        {
            H(12);
        }
        return a;
    }
    static int Main()
    {
        H(Nested(1));
        H(Loop(0));
        H(Recurse(2));
        H(Thrown(1));
        Console.WriteLine(s);
        return 100;
    }
}
