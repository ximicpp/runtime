using System;
using System.Runtime.CompilerServices;
class P
{
    public static int n;
    [MethodImpl(MethodImplOptions.NoInlining)] static void Throw(int a) { if (a > 0) throw new ArgumentException("x"); }
    [MethodImpl(MethodImplOptions.NoInlining)] static bool Is(bool b) { return b; }

    static int NestedHandlers(int a)
    {
        try
        {
            try
            {
                Throw(a);
            }
            catch (ArgumentException)
            {
                try
                {
                    try
                    {
                        Throw(a);
                    }
                    catch (ArgumentException)
                    {
                        n++;
                        Throw(a); //BP nested
                    }
                }
                catch (ArgumentException)
                {
                    n++; //own, in the outer catch block
                }
                Throw(a);
            }
        }
        catch (ArgumentException)
        {
            n++; //own
        }
        return 1;
    }
    static int LoopCatch(int a)
    {
        for (int i = 0; i < 3; i++)
        {
            try
            {
                Throw(a);
            }
            catch (ArgumentException)
            {
                n++; //BP loopcatch once
            }
        }
        return 1;
    }
    static void FinallyThenCaller(int a)
    {
        try
        {
            try
            {
                Throw(a);
            }
            finally
            {
                n++; //BP finallythencaller
            }
        }
        finally
        {
            n++; //own
        }
    }
    static void CatchThrowsToCaller(int a)
    {
        try
        {
            Throw(a);
        }
        catch (ArgumentException e)
        {
            n++; //BP catchthrows
            throw new InvalidOperationException("y", e);
        }
        finally
        {
            n++; //own
        }
    }
    static int CatchFinallyReturn(int a)
    {
        try
        {
            Throw(a);
        }
        catch (ArgumentException)
        {
            n++; //BP catchfinally
        }
        finally
        {
            n++; //own
        }
        return 1;
    }
    static int CalledFinally(int a)
    {
        try
        {
            try
            {
                n++;
            }
            finally
            {
                n++; //BP calledfinally
                Throw(a);
            }
        }
        catch (ArgumentException)
        {
            n++; //own
        }
        return 1;
    }
    static int InnerRecursion(int d, int a)
    {
        try
        {
            Throw(a);
        }
        catch (ArgumentException) when (d < 9)
        {
            if (d > 0)
            {
                try
                {
                    InnerRecursion(d - 1, a); //caller in a catch block
                }
                catch (InvalidOperationException)
                {
                    n++; //caller in a catch block
                }
            }
            else
            {
                n++; //BP innerrecursion
                throw new InvalidOperationException("z");
            }
        }
        return 1;
    }
    static int StackallocThenCatch(int a)
    {
        int s = 0;
        try
        {
            unsafe { int* q = stackalloc int[a * 30]; q[2] = a; s = q[2]; }
            Throw(s);
        }
        catch (ArgumentException)
        {
            try
            {
                Throw(a); //BP stackallocthencatch
            }
            catch (NullReferenceException)
            {
                n++; //own
            }
            finally
            {
                n++; //own
            }
        }
        return s;
    }
    static int StackallocOuter(int a)
    {
        int s = 0;
        try
        {
            try
            {
                unsafe { int* q = stackalloc int[a * 30]; q[2] = a; s = q[2]; }
                Throw(s);
            }
            catch (ArgumentException)
            {
                n++;
                Throw(a); //BP stackallocouter
            }
        }
        catch (ArgumentException)
        {
            n++; //own
        }
        return s;
    }
    static int Main()
    {
        int r = 0;
        r += NestedHandlers(1); //caller
        r += LoopCatch(1); //caller
        try { FinallyThenCaller(1); } catch (ArgumentException)
        { r++; } //caller
        try { CatchThrowsToCaller(1); } catch (InvalidOperationException)
        { r++; } //caller
        r += CatchFinallyReturn(1); //caller
        r += CalledFinally(1); //caller
        r += InnerRecursion(2, 1); //caller
        try { r += StackallocThenCatch(1); } catch (ArgumentException)
        { r++; } //caller
        r += StackallocOuter(1); //caller
        Console.WriteLine(r + " " + n);
        return 100;
    }
}
