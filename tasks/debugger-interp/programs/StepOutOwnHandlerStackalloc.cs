using System;
using System.Runtime.CompilerServices;
class P
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Throw(int a) { if (a > 0) throw new ArgumentException("x"); }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Throw9(int a, int b, int c, int d, int e, int f, int g, int h, int i, int j) { if (a > 0) throw new ArgumentException("x"); }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool Filter(int a) { return a > 0; }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static unsafe int Small(int a)
    {
        int r = 0;
        try
        {
            r = 1; // breakpoint
            { int* q = stackalloc int[a * 8]; q[a] = a; Throw(q[a]); }
            r = 2;
        }
        catch (ArgumentException) when (Filter(a))
        {
            r = 3;
        }
        return r;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Pushed(int a)
    {
        int r = 0;
        try
        {
            r = 1;
            Throw9(a, 2, 3, 4, 5, 6, 7, 8, 9, 10);
            r = 2;
        }
        catch (ArgumentException) when (Filter(a))
        {
            r = 3;
        }
        return r;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int NoFilter(int a)
    {
        int r = 0;
        try
        {
            r = 1;
            Throw(a);
            r = 2;
        }
        catch (ArgumentException)
        {
            r = 3;
        }
        return r;
    }
    static int Main()
    {
        int x = Small(1);
        x += Pushed(1);
        x += NoFilter(1);
        return x == 9 ? 100 : 1;
    }
}
