using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class Disp : IDisposable { public void Dispose() { P.n++; } }
class P
{
    public static int n;
    static readonly object gate = new object();
    [MethodImpl(MethodImplOptions.NoInlining)] static void Throw(int a) { if (a > 0) throw new ArgumentException("x"); }
    [MethodImpl(MethodImplOptions.NoInlining)] static bool Is(bool b) { return b; }

    static void OwnFinally(int a)
    {
        try
        {
            Throw(a); //BP finally
        }
        finally
        {
            n++; //own
        }
    }
    static void OwnUsing(int a)
    {
        using (new Disp())
        {
            Throw(a); //BP using
        }
    }
    static void OwnLock(int a)
    {
        lock (gate)
        {
            Throw(a); //BP lock
        }
    }
    static IEnumerable<int> Numbers() { yield return 1; yield return 2; }
    static void OwnForeach(int a)
    {
        foreach (int i in Numbers())
        {
            Throw(a * i); //BP foreach
        }
    }
    static void FilterSaysNo(int a)
    {
        try
        {
            Throw(a); //BP filterno
        }
        catch (ArgumentException) when (Is(a > 5))
        {
            n++; //own
        }
    }
    static void OtherType(int a)
    {
        try
        {
            Throw(a); //BP othertype
        }
        catch (NullReferenceException)
        {
            n++; //own
        }
    }
    static int Loop(int a)
    {
        for (int i = 0; i < 3; i++)
        {
            try
            {
                Throw(a); //BP loop once
            }
            catch (ArgumentException)
            {
                n++; //own
            }
        }
        Throw(a);
        return 1;
    }
    static int OuterCatch(int a)
    {
        try
        {
            try
            {
                Throw(a);
            }
            catch (ArgumentException)
            {
                Throw(a); //BP outercatch
            }
        }
        catch (ArgumentException)
        {
            n++; //own
        }
        return 1;
    }
    static int CatchInCatch(int a)
    {
        try
        {
            Throw(a);
        }
        catch (ArgumentException)
        {
            try
            {
                Throw(a); //BP catchincatch
            }
            catch (ArgumentException)
            {
                n++; //own
            }
            n++; //own
        }
        return 1;
    }
    static int CatchInFinally(int a)
    {
        try
        {
            n++;
        }
        finally
        {
            try
            {
                Throw(a); //BP catchinfinally
            }
            catch (ArgumentException)
            {
                n++; //own
            }
        }
        return 1;
    }
    static int FinallyByException(int a)
    {
        try
        {
            try
            {
                Throw(a);
            }
            finally
            {
                n++; //BP finallybyexception
                n++;
            }
        }
        catch (ArgumentException)
        {
            n++; //own
        }
        return 1;
    }
    static int Rethrow(int a)
    {
        try
        {
            try
            {
                Throw(a); //BP rethrow
            }
            catch (ArgumentException)
            {
                n++; //own
                throw; //own
            }
        }
        catch (ArgumentException)
        {
            n++; //own
        }
        return 1;
    }
    static int Direct(int a)
    {
        try
        {
            if (a > 0) throw new ArgumentException("y"); //BP direct
        }
        catch (ArgumentException)
        {
            n++; //own
        }
        return 1;
    }
    static int Recursive(int d, int a)
    {
        if (d == 0)
        {
            Throw(a); //BP recursive
            return 0;
        }
        try
        {
            return Recursive(d - 1, a);
        }
        catch (ArgumentException)
        {
            n += d; //caller
        }
        return d;
    }
    static int RecursiveOwn(int d, int a)
    {
        try
        {
            if (d > 0) return RecursiveOwn(d - 1, a); //caller
            Throw(a); //BP recursiveown
        }
        catch (ArgumentException)
        {
            n += 100 + d; //samecode
        }
        return d;
    }
    static int RecursiveFilter(int d, int a)
    {
        try
        {
            if (d > 0) return RecursiveFilter(d - 1, a); //caller
            Throw(a); //BP recursivefilter
        }
        catch (ArgumentException) when (Is(d == 2)) //samefilter
        {
            n += 100 + d; //samecode
        }
        return d;
    }
    static int StepOutOfFilter(int a)
    {
        try
        {
            Throw(a);
        }
        catch (ArgumentException) when (Is(a > 0)) //BP infilter
        {
            n++; //own
        }
        return 1;
    }
    static unsafe int Stackalloc(int a)
    {
        int* q = stackalloc int[a * 20];
        q[1] = a;
        try
        {
            Throw(q[1]); //BP stackalloc
        }
        catch (ArgumentException)
        {
            n++; //own
        }
        return 1;
    }
    static int ManyArguments(int a, int b, int c, int d, int e, int f, int g, int h, long i, long j)
    {
        try
        {
            Throw(a); //BP manyarguments
        }
        catch (ArgumentException)
        {
            n += b + c + d + e + f + g + h + (int)(i + j); //own
        }
        return 1;
    }
    static int NoException(int a)
    {
        try
        {
            Throw(a); //BP noexception
        }
        catch (ArgumentException)
        {
            n++; //own
        }
        return 1;
    }
    static int CalleeCatches(int a)
    {
        n++; //BP calleecatches
        n += Direct(a);
        n += Rethrow(a);
        return 1;
    }
    static async Task<int> Async(int a)
    {
        await Task.Yield();
        try
        {
            Throw(a); //BP async
        }
        catch (ArgumentException)
        {
            n++; //own
        }
        return 1;
    }
    static async Task<int> AsyncThrows(int a)
    {
        await Task.Yield();
        Throw(a); //BP asyncthrows
        return 1;
    }
    static int Main()
    {
        int r = 0;
        try { OwnFinally(1); } catch (ArgumentException)
        { r++; } //caller
        try { OwnUsing(1); } catch (ArgumentException)
        { r++; } //caller
        try { OwnLock(1); } catch (ArgumentException)
        { r++; } //caller
        try { OwnForeach(1); } catch (ArgumentException)
        { r++; } //caller
        try { FilterSaysNo(1); } catch (ArgumentException)
        { r++; } //caller
        try { OtherType(1); } catch (ArgumentException)
        { r++; } //caller
        try { Loop(1); } catch (ArgumentException)
        { r++; } //caller
        r += OuterCatch(1); //caller
        r += CatchInCatch(1); //caller
        r += CatchInFinally(1); //caller
        r += FinallyByException(1); //caller
        r += Rethrow(1); //caller
        r += Direct(1); //caller
        r += Recursive(3, 1); //caller
        r += RecursiveOwn(3, 1); //caller
        r += RecursiveFilter(3, 1); //caller
        r += StepOutOfFilter(1); //caller
        r += Stackalloc(1); //caller
        r += ManyArguments(1, 2, 3, 4, 5, 6, 7, 8, 9, 10); //caller
        r += NoException(0); //caller
        r += CalleeCatches(1); //caller
        r += Async(1).GetAwaiter().GetResult(); //caller
        try { AsyncThrows(1).GetAwaiter().GetResult(); } catch (ArgumentException)
        { r++; } //caller
        Console.WriteLine(r + " " + n);
        return 100;
    }
}
