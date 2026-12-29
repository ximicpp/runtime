using System;
using System.Runtime.CompilerServices;

static class Program
{
    static int log;
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Throw(int x)
    {
        log++;
        throw new InvalidOperationException("x" + x);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Middle(int x)
    {
        try
        {
            return Throw(x);
        }
        finally
        {
            log += 10;
        }
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Simple(int x)
    {
        int r = 0;
        try
        {
            r = Throw(x);
            r++;
        }
        catch (InvalidOperationException)
        {
            r = 5;
        }
        return r;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Filtered(int x)
    {
        int r = 0;
        try
        {
            r = Middle(x);
        }
        catch (InvalidOperationException e) when (e.Message == "y")
        {
            r = 1;
        }
        catch (Exception e)
        {
            r = e.Message.Length;
        }
        return r;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Rethrow(int x)
    {
        try
        {
            try
            {
                return Middle(x);
            }
            catch (Exception)
            {
                log++;
                throw;
            }
        }
        catch (InvalidOperationException e)
        {
            return e.Message.Length;
        }
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Hardware(int[] a, string s, int zero)
    {
        int r = 0;
        try
        {
            r += a[5];
        }
        catch (IndexOutOfRangeException)
        {
            r += 1;
        }
        try
        {
            r += s.Length;
        }
        catch (NullReferenceException)
        {
            r += 2;
        }
        try
        {
            r += 7 / zero;
        }
        catch (DivideByZeroException)
        {
            r += 3;
        }
        return r;
    }
    static int Main()
    {
        int sum = 0;
        for (int i = 0; i < 2; i++)
        {
            sum += Simple(i);
            sum += Filtered(i);
            sum += Rethrow(i);
            sum += Hardware(new int[2], null, 0);
        }
        Console.WriteLine(sum + " " + log);
        return 100;
    }
}
