// The stack pointer of the method moves during the step: by the prolog (precompiled code, the step starts at the first instruction), or by a stackalloc
using System;
using System.Runtime.CompilerServices;
static class P
{
    static int n;
    sealed class D : IDisposable { public void Dispose() { n++; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static void Throw() { throw new InvalidOperationException("t"); }
    [MethodImpl(MethodImplOptions.NoInlining)] static void ThrowSpan(Span<int> s) { s[0] = 1; throw new InvalidOperationException("t"); }
    [MethodImpl(MethodImplOptions.NoInlining)] static int Use(int a, int b, int c, int d) { n++; return a + b + c + d; }
    [MethodImpl(MethodImplOptions.NoInlining)] static void CatchSpan(Span<int> s) { try { ThrowSpan(s); } catch (InvalidOperationException) { n++; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static void Small()
    {
        try
        {
            using (new D()) Throw(); //BP small, precompiled too
        }
        catch (InvalidOperationException)
        {
            n++;
        }
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int Saved(int a, int b)
    {
        try
        {
            using (new D()) Throw(); //BP saved, precompiled too
        }
        catch (InvalidOperationException)
        {
            n++;
        }
        return Use(a, b, a, b) + a + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int Large(int a, int b)
    {
        try
        {
            using (new D()) Throw(); //BP large, precompiled too
        }
        catch (InvalidOperationException)
        {
            n++;
        }
        Guid g = default, h = default;
        Use(g.GetHashCode(), h.GetHashCode(), a, b);
        return a + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int InCatch(int a)
    {
        try
        {
            Throw();
        }
        catch (InvalidOperationException)
        {
            try
            {
                using (new D()) Throw(); //BP incatch, precompiled too
            }
            catch (InvalidOperationException)
            {
                n += a;
            }
        }
        return a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int Alloc(int k)
    {
        try
        {
            n++;
            ThrowSpan(stackalloc int[k]); //BP alloc
        }
        catch (InvalidOperationException)
        {
            n++;
        }
        return k;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int AllocInLoop(int k)
    {
        for (int i = 0; i < 3; i++)
        {
            try
            {
                n++;
                ThrowSpan(stackalloc int[k]); //BP allocinloop
            }
            catch (InvalidOperationException) when (k > 0)
            {
                n++;
            }
        }
        return k;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int AllocForCallee(int k)
    {
        try
        {
            n++;
            CatchSpan(stackalloc int[k]); //BP allocforcallee
            n++;
        }
        catch (InvalidOperationException)
        {
            n++;
        }
        return k;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int AllocCallerCatches(int k)
    {
        n++;
        ThrowSpan(stackalloc int[k]); //BP alloccallercatches
        return k;
    }
    static int Main()
    {
        Small();
        n++;
        Saved(1, 2);
        n++;
        Large(1, 2);
        n++;
        InCatch(3);
        n++;
        Alloc(100);
        n++;
        AllocInLoop(100);
        n++;
        AllocForCallee(100);
        n++;
        try
        {
            AllocCallerCatches(100);
        }
        catch (InvalidOperationException)
        {
            n++;
        }
        return 100;
    }
}
