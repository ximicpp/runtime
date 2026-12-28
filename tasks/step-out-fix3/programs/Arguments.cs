// Handlers in methods whose arguments need the stack. On x86 only the first two arguments that fit are in registers.
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

struct Big { public long A, B, C; }

class P
{
    static int n;
    readonly int _field = 1;

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Throw(int a) { if (a > 0) throw new ArgumentException("x"); }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void ThrowThree(int a, int b, int c) { if (a > 0) throw new ArgumentException("x"); }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool Is(int a, int b, int c, bool result) { return result; }

    static int Two(int a, int b)
    {
        try
        {
            Throw(a); //BP two
        }
        catch (ArgumentException)
        {
            n += b;
        }
        return 1;
    }
    static int Three(int a, int b, int c)
    {
        try
        {
            ThrowThree(a, b, c); //BP three
        }
        catch (ArgumentException)
        {
            n += b + c;
        }
        return 1;
    }
    static int Long(long a, int b)
    {
        try
        {
            Throw((int)a); //BP long
        }
        catch (ArgumentException)
        {
            n += b;
        }
        return 1;
    }
    static int Floats(double a, float b)
    {
        try
        {
            Throw((int)a); //BP floats
        }
        catch (ArgumentException)
        {
            n += (int)b;
        }
        return 1;
    }
    static Big Structs(Big a, Big b)
    {
        try
        {
            Throw((int)a.A); //BP structs
        }
        catch (ArgumentException)
        {
            n += (int)b.B;
        }
        return a;
    }
    int Instance(int a, int b, int c)
    {
        try
        {
            Throw(a); //BP instance
        }
        catch (ArgumentException)
        {
            n += b + c + _field;
        }
        return 1;
    }
    static int Generic<T>(T a, T b, T c)
    {
        try
        {
            Throw(1); //BP generic
        }
        catch (ArgumentException)
        {
            n += a.ToString().Length + b.ToString().Length + c.ToString().Length + typeof(T).Name.Length;
        }
        return 1;
    }
    static void Finally(int a, int b, int c, int d)
    {
        try
        {
            Throw(a); //BP finally
        }
        finally
        {
            n += b + c + d;
        }
    }
    static int Filter(int a, int b, int c, int d)
    {
        try
        {
            Throw(a); //BP filter
        }
        catch (ArgumentException) when (Is(a, b, c, true))
        {
            n += d;
        }
        return 1;
    }
    static int TryInCatch(int a, int b, int c, int d)
    {
        try
        {
            Throw(a);
        }
        catch (ArgumentException)
        {
            try
            {
                Throw(b); //BP tryincatch
            }
            catch (ArgumentException)
            {
                n += c;
            }
            n += d;
        }
        return 1;
    }
    static int TryInFinally(int a, int b, int c, int d)
    {
        try
        {
            n += a;
        }
        finally
        {
            try
            {
                Throw(b); //BP tryinfinally
            }
            catch (ArgumentException)
            {
                n += c;
            }
            n += d;
        }
        return 1;
    }
    static int ThrowInCatch(int a, int b, int c, int d)
    {
        try
        {
            try
            {
                Throw(a);
            }
            catch (ArgumentException)
            {
                n += c;
                Throw(b); //BP throwincatch
            }
        }
        catch (ArgumentException)
        {
            n += d;
        }
        return 1;
    }
    static int Recursive(int a, int b, int c, int d)
    {
        try
        {
            if (a == 0) Throw(b); //BP recursive
            Recursive(a - 1, b, c, d);
        }
        catch (ArgumentException) when (Is(a, b, c, a == 1))
        {
            n += c;
        }
        return 1;
    }
    static int Stackalloc(int a, int b, int c, int d)
    {
        Span<int> s = stackalloc int[b + 20];
        try
        {
            Throw(a); //BP stackalloc
        }
        catch (ArgumentException)
        {
            s[3] = c;
        }
        return s[3] + d;
    }
    static int Middle(int a, int b, int c, int d)
    {
        return n + CallerCatches(a, b, c, d);
    }
    static int CallerCatches(int a, int b, int c, int d)
    {
        Throw(a); //BP caller
        return b + c + d;
    }
    static async Task<int> Async(int a, int b, int c, int d)
    {
        await Task.Yield();
        try
        {
            Throw(a); //BP async
        }
        catch (ArgumentException)
        {
            n += b + c + d;
        }
        return 1;
    }

    static int Main()
    {
        int r = Two(1, 1);
        r += Three(1, 1, 1);
        r += Long(1, 1);
        r += Floats(1, 1);
        r += (int)Structs(new Big { A = 1, B = 1, C = 1 }, new Big { A = 1, B = 1, C = 1 }).A;
        r += new P().Instance(1, 1, 1);
        r += Generic("a", "b", "c");
        try
        {
            Finally(1, 1, 1, 1);
        }
        catch (ArgumentException)
        {
            r++;
        }
        r += Filter(1, 1, 1, 1);
        r += TryInCatch(1, 1, 1, 1);
        r += TryInFinally(1, 1, 1, 1);
        r += ThrowInCatch(1, 1, 1, 1);
        r += Recursive(2, 1, 1, 1);
        r += Stackalloc(1, 1, 1, 1);
        try
        {
            r += Middle(1, 1, 1, 1);
        }
        catch (ArgumentException)
        {
            r++;
        }
        r += Async(1, 1, 1, 1).Result;
        return r == 16 && n == 42 ? 100 : r * 100 + n;
    }
}
