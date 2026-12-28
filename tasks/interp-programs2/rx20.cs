using System; using System.Collections.Generic; using System.Runtime.CompilerServices;
class Box { public int V; public Box(int v) { V = v; } }
struct Pair { public object A; public int N; public object B; }
class E1 : Exception { } class E2 : Exception { }
class C0 { static int s_i; static C0() { H.Work(false); s_i = 0; } public static void Touch() { } public static int I => s_i; }
class C1 { static int s_i; static C1() { H.Work(true); s_i = 1; } public static void Touch() { } public static int I => s_i; }
class C2 { static int s_i; static C2() { H.Work(false); s_i = 2; } public static void Touch() { } public static int I => s_i; }
class C3 { static int s_i; static C3() { H.Work(true); s_i = 3; } public static void Touch() { } public static int I => s_i; }
class C4 { static int s_i; static C4() { H.Work(false); s_i = 4; } public static void Touch() { } public static int I => s_i; }
class C5 { static int s_i; static C5() { H.Work(true); s_i = 5; } public static void Touch() { } public static int I => s_i; }
class C6 { static int s_i; static C6() { H.Work(false); s_i = 6; } public static void Touch() { } public static int I => s_i; }
class C7 { static int s_i; static C7() { H.Work(true); s_i = 7; } public static void Touch() { } public static int I => s_i; }
class C8 { static int s_i; static C8() { H.Work(false); s_i = 8; } public static void Touch() { } public static int I => s_i; }
class C9 { static int s_i; static C9() { H.Work(true); s_i = 9; } public static void Touch() { } public static int I => s_i; }
class C10 { static int s_i; static C10() { H.Work(false); s_i = 10; } public static void Touch() { } public static int I => s_i; }
class C11 { static int s_i; static C11() { H.Work(true); s_i = 11; } public static void Touch() { } public static int I => s_i; }
class C12 { static int s_i; static C12() { H.Work(false); s_i = 12; } public static void Touch() { } public static int I => s_i; }
class C13 { static int s_i; static C13() { H.Work(true); s_i = 13; } public static void Touch() { } public static int I => s_i; }
class C14 { static int s_i; static C14() { H.Work(false); s_i = 14; } public static void Touch() { } public static int I => s_i; }
static class H
{
    const MethodImplOptions NI = MethodImplOptions.NoInlining;
    public static uint Seed; public static int Nulls; static readonly int[] s_two = { 1, 2 }; static readonly object[] s_objects = { new Box(3), new Box(4) };
    static readonly (object, object)[] s_pairs = { (new Box(5), new Box(6)), (new Box(7), new Box(8)) };
    public static int Rnd(int n) { Seed = Seed * 1664525 + 1013904223; return (int)((Seed >> 9) % (uint)n); }
    static void Gc() { int r = Rnd(3); if (r != 0) GC.Collect(r - 1); }
    static void Throw() { int r = Rnd(9); if (r == 0) throw new E1(); if (r == 1) throw new E2(); }
    static readonly Comparison<int> s_cmp = (a, b) => { Gc(); Throw(); return 0; };
    static readonly Predicate<(object, object)> s_find = p => { Gc(); Throw(); return Rnd(2) == 0; };
    static readonly Func<object> s_func = () => { Gc(); return new Box(Rnd(100)); };
    static readonly Action s_act = () => { Gc(); Throw(); };
    public static void Work(bool t) { Gc(); if (t) Throw(); }
    [MethodImpl(NI)] public static object Make(int i) { if ((i & 1) != 0) Gc(); return new Box(i); }
    [MethodImpl(NI)] public static int Use(object x) { if (x == null) { Nulls++; return 1; } return ((Box)x).V + 2; }
    [MethodImpl(NI)] public static int Use2(object x, object y) { Gc(); return Use(x) * 3 + Use(y); }
    [MethodImpl(NI)] public static object Pass(object x) { Gc(); Throw(); return x; }
    [MethodImpl(NI)] public static void Next() { Gc(); }
    [MethodImpl(NI)] public static void Direct() { Gc(); Throw(); }
    [MethodImpl(NI)] public static Pair MakePair(object a, object b) { Gc(); Pair p; p.A = a; p.N = Rnd(50); p.B = b; return p; }
    public static void Sort() { try { Array.Sort(s_two, s_cmp); } catch (InvalidOperationException e) { throw e.InnerException is E1 ? new E1() : new E2(); } }
    public static int[] Two => s_two; public static Comparison<int> Cmp => s_cmp; public static (object, object)[] Pairs => s_pairs; public static Predicate<(object, object)> Find => s_find;
    public static Func<object> Func => s_func; public static Action Act => s_act;
}

static class P
{
    [MethodImpl(MethodImplOptions.NoInlining)] static int F0(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(sum & 63);
            x4 = Array.Find(H.Pairs, H.Find).Item1;
            Pair p5 = H.MakePair(H.Make(87), a0);
            if (H.Rnd(3) == 0)
            {
                object x6 = p5.A;
                x2 = H.Make(sum & 63);
            }
            else
            {
                try
                {
                    object x7 = H.Func();
                }
                catch (InvalidOperationException)
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        a0 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                        H.Next();
                    }
                    finally
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                    }
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        C0.Touch();
                        try
                        {
                            H.Next();
                            H.Next();
                            GC.Collect();
                        }
                        catch (InvalidOperationException)
                        {
                            Pair p9 = H.MakePair(p5.A, x1);
                            sum = sum * 5 + H.Use(p5.A);
                        }
                        object x10 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(p5.B);
                        Pair p11 = H.MakePair(H.Func(), x2);
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception) when (H.Use(x4) != 25)
                {
                    Pair p12 = H.MakePair(H.Func(), a0);
                    object x13 = a0;
                    sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
                    throw;
                }
            }
            x1 = H.Pass(H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use2(null, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(43)));
                Pair p3 = H.MakePair(H.Make(sum & 63), x1);
                H.Next();
            }
            catch (E2)
            {
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
            }
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        sum = sum * 5 + H.Use2(a0, x1);
                        try
                        {
                            a0 = H.Pass(H.Pass(a0));
                            H.Act();
                            try
                            {
                                object x5 = (H.Rnd(2) == 0 ? a0 : H.Make(31));
                                H.Direct();
                            }
                            catch (E1)
                            {
                                object x6 = H.Make(60);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(a0, H.Func());
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Func());
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                        }
                        catch (InvalidOperationException) when (H.Use(a0) != 48)
                        {
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                object x7 = a0;
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                object x8 = a0;
                                sum = sum * 5 + H.Use(x8);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception) when (H.Use(x1) != 30)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(90));
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Direct();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(null, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                                Array.Sort(H.Two, H.Cmp);
                                GC.Collect();
                            }
                            finally
                            {
                                Pair p9 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            H.Direct();
                        }
                        finally
                        {
                            a0 = H.Make(28);
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(35)), H.Pass(x1));
                        }
                        H.Next();
                        object x10 = a0;
                    }
                    x1 = H.Make(97);
                    H.Next();
                }
                H.Next();
                object x11 = H.Pass(x1);
            }
            else
            {
                sum = sum * 5 + H.Use(x1);
            }
            C0.Touch();
            object x12 = H.Make(2);
            sum = sum * 5 + H.Use(a0);
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                a0 = H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(29))));
                Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                try
                {
                    try
                    {
                        try
                        {
                            H.Next();
                            x1 = x1;
                            Pair p7 = H.MakePair(H.Make(16), x3);
                        }
                        finally
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use2(x1, H.Make(29));
                        }
                        H.Next();
                        GC.Collect();
                    }
                    catch (E1)
                    {
                        Pair p8 = H.MakePair((H.Rnd(2) == 0 ? H.Make(31) : H.Func()), x2);
                        Pair p9 = H.MakePair(x1, x1);
                        sum = sum * 5 + H.Use2(x2, H.Make(84));
                    }
                    catch (Exception) when (H.Use(x1) != 38)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    object x10 = null;
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    try
                    {
                        try
                        {
                            H.Act();
                            H.Act();
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception) when (H.Use(x1) != 4)
                        {
                            for (int i11 = 0; i11 < 2; i11++)
                            {
                                x2 = H.Make(sum & 63);
                                H.Sort();
                            }
                            sum = sum * 5 + H.Use2(H.Make(58), H.Func());
                        }
                        catch (Exception) when (H.Use(p6.A) != 29)
                        {
                            p6 = H.MakePair(x1, x1);
                            a0 = null;
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(21));
                        }
                        H.Direct();
                        GC.Collect();
                    }
                    catch (InvalidOperationException) when (H.Use(x3) != 40)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use2(a0, H.Make(56));
                    }
                    catch (Exception)
                    {
                        a0 = x3;
                        GC.Collect();
                        sum = sum * 5 + H.Use2(a0, x3);
                    }
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(55));
                }
                catch (Exception)
                {
                    GC.WaitForPendingFinalizers();
                    H.Next();
                    sum = sum * 5 + H.Use(x3);
                }
                H.Act();
                object x12 = H.Make(96);
                GC.WaitForPendingFinalizers();
            }
            H.Sort();
            sum = sum * 5 + H.Use(x3);
            sum = sum * 5 + H.Use(x3);
            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            H.Direct();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                try
                {
                    GC.Collect();
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        sum = sum * 5 + H.Use2(x2, x3);
                    }
                    finally
                    {
                        object x5 = H.Pass(H.Make(sum & 63));
                        H.Next();
                        sum = sum * 5 + H.Use(x2);
                    }
                }
                finally
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(0));
                        H.Direct();
                    }
                    catch (InvalidOperationException)
                    {
                        try
                        {
                            try
                            {
                                object x6 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Func()));
                            }
                            catch (InvalidOperationException)
                            {
                                object x7 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                x3 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Act();
                        }
                        finally
                        {
                            Pair p8 = H.MakePair(H.Pass(H.Make(sum & 63)), x2);
                            sum = sum * 5 + H.Use(x2);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        object x9 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x3);
                        throw;
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Next();
                    sum = sum * 5 + H.Use(x2);
                }
                x2 = x2;
                sum = sum * 5 + H.Use2(a0, H.Pass(null));
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use(x2);
                object x10 = x2;
                sum = sum * 5 + H.Use2(H.Make(10), H.Func());
            }
            H.Sort();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x3);
            C10.Touch();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.Collect();
            try
            {
                try
                {
                    H.Next();
                    if (H.Rnd(3) == 0)
                    {
                        object x5 = x2;
                    }
                    else
                    {
                        H.Next();
                    }
                    H.Direct();
                }
                catch (InvalidOperationException)
                {
                    Pair p6 = H.MakePair(x1, x3);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x3);
                }
                H.Direct();
                sum = sum * 5 + H.Use2(a0, H.Make(93));
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2)
            {
                if (H.Rnd(3) == 0)
                {
                    object x7 = (H.Rnd(2) == 0 ? x2 : H.Make(90));
                    Pair p8 = H.MakePair((H.Rnd(2) == 0 ? H.Make(87) : H.Make(33)), x7);
                }
                sum = sum * 5 + H.Use2(H.Make(63), H.Pass(x2));
            }
            H.Act();
            for (int i9 = 0; i9 < 2; i9++)
            {
                try
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1) when (H.Use(a0) != 3)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(H.Make(56), H.Pass(H.Make(13)));
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    for (int i10 = 0; i10 < 3; i10++)
                    {
                        C13.Touch();
                        C6.Touch();
                        sum = sum * 5 + H.Use(a0);
                        H.Sort();
                    }
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x3);
                }
                H.Direct();
                object x11 = H.Make(sum & 63);
            }
            sum = sum * 5 + H.Use2(x1, x1);
            sum = sum * 5 + H.Use2(H.Pass(H.Pass(x3)), H.Make(sum & 63));
            object x12 = H.Make(26);
            sum = sum * 5 + H.Use(x12);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            x3 = H.Make(sum & 63);
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    sum = sum * 5 + H.Use(x3);
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                a0 = H.Make(28);
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception) when (H.Use(a0) != 54)
                            {
                                object x7 = H.Make(sum & 63);
                                Pair p8 = H.MakePair(H.Make(3), x2);
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            H.Act();
                            try
                            {
                                sum = sum * 5 + H.Use2(x3, H.Make(12));
                                object x9 = a0;
                                C14.Touch();
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                x2 = H.Pass(H.Make(sum & 63));
                                H.Direct();
                                sum = sum * 5 + H.Use(x3);
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use2(a0, H.Func());
                        }
                        finally
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x10 = (H.Rnd(2) == 0 ? x1 : H.Pass(H.Func()));
                                sum = sum * 5 + H.Use(x2);
                            }
                            else
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        C6.Touch();
                        try
                        {
                            H.Direct();
                            a0 = H.Make(46);
                            H.Sort();
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Next();
                    }
                    C7.Touch();
                    try
                    {
                        try
                        {
                            Pair p11 = H.MakePair(H.Pass(H.Make(sum & 63)), x3);
                            object x12 = x1;
                        }
                        catch (InvalidOperationException)
                        {
                            object x13 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(x1, H.Make(21));
                        }
                        H.Next();
                        GC.Collect();
                    }
                    catch (E1) when (H.Use(x2) != 9)
                    {
                        object x14 = x1;
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(62)));
                        sum = sum * 5 + H.Use(x3);
                        throw;
                    }
                    H.Next();
                    H.Next();
                }
                C9.Touch();
                sum = sum * 5 + H.Use2(H.Make(84), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                H.Act();
            }
            catch (E1)
            {
                x2 = H.Make(sum & 63);
                GC.Collect();
                sum = sum * 5 + H.Use(x2);
            }
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(a0, H.Func());
        }
        sum = sum * 5 + H.Use2(x3, H.Make(59));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(53);
            sum = sum * 5 + H.Use(x5);
            x1 = H.Func();
            for (int i6 = 0; i6 < 3; i6++)
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            object x8 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x1);
                            x1 = x3;
                            Pair p9 = H.MakePair(a0, x8);
                            object x10 = H.Func();
                        }
                    }
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                }
                catch (E2) when (H.Use(a0) != 19)
                {
                    Pair p11 = H.MakePair(H.Pass(H.Make(14)), a0);
                    if (H.Rnd(2) == 0)
                    {
                        H.Sort();
                    }
                    else
                    {
                        H.Next();
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    try
                    {
                        H.Act();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use(x1);
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x1);
                    }
                    x5 = a0;
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(74) : H.Make(sum & 63)), H.Make(19));
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                object x12 = Array.Find(H.Pairs, H.Find).Item1;
            }
        }
        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x1 = H.Func();
            H.Next();
            GC.WaitForPendingFinalizers();
            Pair p4 = H.MakePair(H.Make(13), x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Pass(H.Make(50));
            H.Next();
            sum = sum * 5 + H.Use2(H.Make(91), H.Func());
            try
            {
                x4 = H.Make(53);
                object x5 = H.Pass(H.Make(sum & 63));
                GC.Collect();
            }
            finally
            {
                object x6 = H.Make(sum & 63);
                Pair p7 = H.MakePair(H.Make(sum & 63), x4);
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x4);
            if (H.Rnd(2) == 0)
            {
                try
                {
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        try
                        {
                            H.Direct();
                            H.Act();
                        }
                        catch (E2) when (H.Use(a0) != 14)
                        {
                            object x9 = a0;
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                x2 = H.Make(22);
                                sum = sum * 5 + H.Use(a0);
                                H.Sort();
                            }
                            catch (E2)
                            {
                                object x10 = H.Func();
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
                            }
                            catch (Exception)
                            {
                                H.Next();
                                H.Direct();
                                sum = sum * 5 + H.Use2(a0, H.Pass(a0));
                            }
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), H.Make(sum & 63));
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use(a0);
                    }
                }
                finally
                {
                    sum = sum * 5 + H.Use2(x4, H.Pass(H.Make(sum & 63)));
                    sum = sum * 5 + H.Use2(x4, H.Func());
                }
                GC.Collect();
                Pair p11 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                x1 = H.Make(sum & 63);
                break;
            }
            object x12 = H.Make(66);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Func();
            sum = sum * 5 + H.Use(x1);
            try
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    try
                    {
                        try
                        {
                            H.Direct();
                        }
                        catch (InvalidOperationException)
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                x5 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x3, H.Func());
                                H.Next();
                                object x8 = (H.Rnd(2) == 0 ? H.Make(48) : H.Make(36));
                            }
                            sum = sum * 5 + H.Use2(H.Pass(x3), H.Make(27));
                        }
                        catch (Exception)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                H.Next();
                            }
                            catch (InvalidOperationException) when (H.Use(x3) != 36)
                            {
                                a0 = H.Pass(x1);
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x5);
                                object x9 = x2;
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                        }
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(64)), H.Make(69));
                        sum = sum * 5 + H.Use(x2);
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        for (int i10 = 0; i10 < 2; i10++)
                        {
                            object x11 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x2);
                        }
                        a0 = H.Pass(H.Make(90));
                        sum = sum * 5 + H.Use(x2);
                    }
                    object x12 = H.Make(sum & 63);
                    object x13 = H.Pass(H.Make(sum & 63));
                }
                sum = sum * 5 + H.Use(a0);
                H.Next();
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                sum = sum * 5 + H.Use(a0);
            }
            Pair p14 = H.MakePair(H.Make(sum & 63), a0);
        }
        sum = sum * 5 + H.Use2(x3, x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(a0);
            H.Sort();
            for (int i3 = 0; i3 < 3; i3++)
            {
                sum = sum * 5 + H.Use2(H.Func(), H.Func());
                try
                {
                    H.Next();
                }
                catch (InvalidOperationException) when (H.Use(x1) != 10)
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            object x4 = H.Make(67);
                            H.Next();
                        }
                    }
                    finally
                    {
                        object x5 = (H.Rnd(2) == 0 ? null : H.Pass(H.Make(2)));
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Sort();
                    try
                    {
                        try
                        {
                            a0 = x1;
                            H.Next();
                            H.Sort();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            x1 = H.Pass(H.Pass(H.Make(sum & 63)));
                            try
                            {
                                object x6 = H.Make(62);
                                x6 = H.Make(sum & 63);
                                x1 = H.Make(96);
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(3));
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        try
                        {
                            try
                            {
                                a0 = (H.Rnd(2) == 0 ? H.Func() : H.Make(77));
                                C7.Touch();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                            }
                            Pair p7 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), x1);
                            H.Direct();
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use(a0);
                            H.Act();
                            sum = sum * 5 + H.Use2(H.Func(), null);
                        }
                        H.Act();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1) when (H.Use(a0) != 35)
                    {
                        object x8 = H.Func();
                        object x9 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    x1 = H.Pass(H.Pass(a0));
                    sum = sum * 5 + H.Use(x1);
                }
                H.Sort();
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                Pair p10 = H.MakePair(H.Make(sum & 63), a0);
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), Array.Find(H.Pairs, H.Find).Item1);
            }
            GC.Collect();
            object x11 = H.Make(7);
            object x12 = H.Make(1);
        }
        sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(48) : H.Make(sum & 63))), H.Make(50));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            if (H.Rnd(3) == 0)
            {
                try
                {
                    H.Act();
                    try
                    {
                        object x3 = H.Make(74);
                        H.Direct();
                    }
                    catch (Exception)
                    {
                        x1 = H.Pass(H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(57)));
                        throw;
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Sort();
                }
                finally
                {
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use2(a0, H.Make(54));
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                Pair p5 = H.MakePair(a0, a0);
                break;
            }
            else
            {
                sum = sum * 5 + H.Use(a0);
            }
            try
            {
                try
                {
                    object x6 = H.Make(sum & 63);
                    H.Next();
                }
                catch (E1)
                {
                    a0 = a0;
                    sum = sum * 5 + H.Use(x1);
                }
                H.Act();
                a0 = H.Make(32);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                H.Direct();
                object x7 = H.Make(23);
                sum = sum * 5 + H.Use(a0);
            }
            H.Sort();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Pair p4 = H.MakePair(H.Make(sum & 63), x1);
            sum = sum * 5 + H.Use2(a0, H.Func());
            try
            {
                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                if (H.Rnd(2) == 0)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        try
                        {
                            x1 = H.Make(sum & 63);
                            object x6 = H.Func();
                        }
                        finally
                        {
                            try
                            {
                                p4 = H.MakePair(a0, H.Pass(x2));
                                H.Act();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(63) : (H.Rnd(2) == 0 ? H.Make(75) : H.Make(sum & 63))));
                                sum = sum * 5 + H.Use2(H.Make(44), H.Func());
                                sum = sum * 5 + H.Use2(p4.B, H.Make(22));
                                throw;
                            }
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                sum = sum * 5 + H.Use2(H.Pass(a0), x2);
                                GC.Collect();
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                        GC.Collect();
                    }
                    H.Act();
                }
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        try
                        {
                            object x8 = Array.Find(H.Pairs, H.Find).Item1;
                            Pair p9 = H.MakePair(a0, x2);
                        }
                        catch (Exception)
                        {
                            x1 = H.Make(94);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Act();
                    }
                    catch (InvalidOperationException) when (H.Use(x1) != 51)
                    {
                        H.Next();
                        Pair p10 = H.MakePair(H.Make(73), x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    C9.Touch();
                    Array.Sort(H.Two, H.Cmp);
                    break;
                }
                H.Act();
            }
            finally
            {
                object x11 = H.Make(65);
                object x12 = H.Make(38);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
            }
            H.Next();
            sum = sum * 5 + H.Use(a0);
            H.Direct();
            object x13 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use2(H.Func(), a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                object x5 = H.Make(sum & 63);
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x5);
                        H.Act();
                        try
                        {
                            try
                            {
                                C4.Touch();
                                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (E1)
                            {
                                x3 = H.Make(76);
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use2(H.Make(78), H.Make(48));
                            }
                            catch (Exception) when (H.Use(x5) != 12)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            C9.Touch();
                            x3 = H.Make(9);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception) when (H.Use(x1) != 56)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                Pair p6 = H.MakePair(H.Make(39), x5);
                            }
                            try
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x2);
                                H.Act();
                            }
                            catch (E1)
                            {
                                object x7 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Act();
                            sum = sum * 5 + H.Use(a0);
                        }
                        C7.Touch();
                        continue;
                    }
                }
                finally
                {
                    Pair p8 = H.MakePair(H.Make(57), x1);
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                x3 = H.Pass(H.Make(sum & 63));
                                object x9 = H.Pass(x3);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use2(p8.A, x3);
                            }
                            object x10 = H.Make(1);
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(x2, x1);
                                sum = sum * 5 + H.Use(x1);
                                H.Act();
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(p8.A);
                            }
                            catch (Exception) when (H.Use(x5) != 12)
                            {
                                sum = sum * 5 + H.Use(x3);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use(x1);
                        }
                    }
                    else
                    {
                        sum = sum * 5 + H.Use2(H.Make(13), H.Make(sum & 63));
                    }
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                sum = sum * 5 + H.Use(x1);
            }
            catch (E1)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use(x3);
            }
            H.Sort();
            a0 = x1;
            x2 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use(a0);
            object x11 = H.Make(sum & 63);
            Pair p12 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(94) : H.Make(sum & 63)), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            try
            {
                a0 = a0;
                H.Next();
            }
            catch (E2)
            {
                Array.Sort(H.Two, H.Cmp);
                object x3 = x1;
                sum = sum * 5 + H.Use(x1);
            }
            H.Act();
            sum = sum * 5 + H.Use2(a0, H.Func());
            for (int i4 = 0; i4 < 3; i4++)
            {
                H.Direct();
                try
                {
                    try
                    {
                        Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                        Pair p6 = H.MakePair(x1, p5.B);
                        Pair p7 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                    }
                    catch (E2) when (H.Use(a0) != 46)
                    {
                        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? x1 : a0));
                        x1 = H.Pass(H.Func());
                        sum = sum * 5 + H.Use2(H.Make(16), H.Make(27));
                    }
                    C9.Touch();
                }
                catch (InvalidOperationException)
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(a0);
                        x1 = Array.Find(H.Pairs, H.Find).Item1;
                    }
                    sum = sum * 5 + H.Use2(a0, H.Make(35));
                }
                catch (Exception) when (H.Use(x1) != 45)
                {
                    x1 = H.Make(sum & 63);
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            H.Next();
                            GC.WaitForPendingFinalizers();
                        }
                        finally
                        {
                            Array.Sort(H.Two, H.Cmp);
                            H.Direct();
                            sum = sum * 5 + H.Use2(a0, H.Make(36));
                        }
                        H.Next();
                        break;
                    }
                    sum = sum * 5 + H.Use2(a0, x1);
                }
                H.Direct();
                try
                {
                    object x8 = H.Make(16);
                    try
                    {
                        H.Direct();
                    }
                    catch (E2)
                    {
                        object x9 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                    }
                    H.Next();
                    Pair p10 = H.MakePair(H.Make(sum & 63), a0);
                    H.Act();
                }
                catch (InvalidOperationException) when (H.Use(x1) != 35)
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                    }
                    catch (Exception)
                    {
                        object x11 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass(H.Make(3)));
                        sum = sum * 5 + H.Use(x1);
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(a0);
                    H.Sort();
                    sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63)));
                }
            }
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(69));
            try
            {
                H.Act();
                sum = sum * 5 + H.Use(a0);
                a0 = a0;
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException)
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use2(H.Make(48), H.Make(sum & 63));
                    H.Direct();
                }
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception) when (H.Use(x1) != 55)
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        try
                        {
                            H.Next();
                        }
                        finally
                        {
                            for (int i3 = 0; i3 < 2; i3++)
                            {
                                Pair p4 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(Array.Find(H.Pairs, H.Find).Item1) : H.Make(sum & 63)), a0);
                                p4 = H.MakePair(a0, H.Make(sum & 63));
                            }
                            Pair p5 = H.MakePair(null, x1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        object x6 = H.Make(sum & 63);
                        if (H.Rnd(3) == 0)
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                                object x8 = H.Func();
                                H.Next();
                                H.Sort();
                            }
                            x6 = H.Make(sum & 63);
                            continue;
                        }
                    }
                    catch (E2) when (H.Use(x1) != 23)
                    {
                        x1 = x1;
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        object x9 = H.Make(23);
                        sum = sum * 5 + H.Use2(x9, H.Make(sum & 63));
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Direct();
                    x1 = H.Make(sum & 63);
                }
                sum = sum * 5 + H.Use(a0);
            }
            H.Sort();
            a0 = H.Make(37);
            H.Next();
        }
        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Func() : H.Pass(null)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(3) == 0)
            {
                Pair p4 = H.MakePair(H.Pass(H.Make(44)), a0);
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            if (H.Rnd(2) == 0)
            {
                x2 = (H.Rnd(2) == 0 ? H.Func() : a0);
                continue;
            }
            Pair p5 = H.MakePair(x1, x1);
            C2.Touch();
        }
        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(63)) : H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x2);
            object x4 = H.Make(42);
            sum = sum * 5 + H.Use(x1);
            try
            {
                try
                {
                    sum = sum * 5 + H.Use(x4);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception) when (H.Use(x4) != 51)
                {
                    H.Next();
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            C1.Touch();
                            sum = sum * 5 + H.Use2(x2, H.Make(76));
                        }
                        else
                        {
                            Pair p5 = H.MakePair(x1, x2);
                        }
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    catch (Exception)
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use(x4);
                    }
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
                H.Act();
                H.Direct();
                H.Sort();
            }
            finally
            {
                x2 = a0;
                sum = sum * 5 + H.Use(x1);
            }
            GC.Collect();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            GC.WaitForPendingFinalizers();
            try
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                H.Direct();
            }
            finally
            {
                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                try
                {
                    try
                    {
                        try
                        {
                            GC.Collect();
                        }
                        catch (InvalidOperationException)
                        {
                            H.Next();
                            H.Direct();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(71));
                            throw;
                        }
                        if (H.Rnd(3) == 0)
                        {
                            object x4 = H.Pass(H.Make(26));
                        }
                        else
                        {
                            try
                            {
                                Pair p5 = H.MakePair(H.Make(sum & 63), x2);
                            }
                            catch (E1) when (H.Use(x1) != 15)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Act();
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                    }
                    catch (E2) when (H.Use(x2) != 7)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                }
                catch (Exception)
                {
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(x2);
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x2);
            }
            Array.Sort(H.Two, H.Cmp);
            if (H.Rnd(3) == 0)
            {
                object x6 = H.Make(sum & 63);
                for (int i7 = 0; i7 < 2; i7++)
                {
                    H.Sort();
                    object x8 = H.Make(sum & 63);
                    for (int i9 = 0; i9 < 2; i9++)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Func());
                        x6 = H.Func();
                        C1.Touch();
                        object x10 = H.Func();
                    }
                    object x11 = H.Make(sum & 63);
                }
            }
            else
            {
                GC.Collect();
                Pair p12 = H.MakePair(x2, x2);
            }
            H.Act();
            H.Direct();
            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(99)));
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x1);
            object x5 = H.Make(sum & 63);
            GC.Collect();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(79)));
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x3 : H.Func()), a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = Array.Find(H.Pairs, H.Find).Item1;
            Pair p5 = H.MakePair(H.Make(sum & 63), x1);
            try
            {
                if (H.Rnd(2) == 0)
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Sort();
                                H.Next();
                            }
                            sum = sum * 5 + H.Use2(p5.B, H.Pass(H.Make(77)));
                            break;
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            a0 = H.Func();
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                continue;
                            }
                        }
                        H.Next();
                        object x9 = (H.Rnd(2) == 0 ? H.Make(54) : H.Func());
                    }
                    continue;
                }
                else
                {
                    x2 = H.Pass(a0);
                }
                sum = sum * 5 + H.Use(x4);
            }
            catch (Exception)
            {
                p5 = H.MakePair(x2, x1);
                sum = sum * 5 + H.Use2(x2, x2);
                throw;
            }
            H.Sort();
            a0 = p5.B;
            sum = sum * 5 + H.Use2(x4, H.Pass(H.Make(3)));
            H.Direct();
            H.Direct();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    H.Act();
                    H.Direct();
                    Pair p3 = H.MakePair(H.Make(21), a0);
                    continue;
                }
                else
                {
                    sum = sum * 5 + H.Use(x1);
                }
            }
            try
            {
                a0 = H.Make(sum & 63);
            }
            catch (InvalidOperationException)
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            H.Next();
                        }
                    }
                    Pair p4 = H.MakePair(H.Func(), x1);
                    try
                    {
                        try
                        {
                            H.Next();
                            try
                            {
                                Pair p5 = H.MakePair(H.Pass(H.Pass(H.Make(55))), x1);
                                H.Next();
                            }
                            finally
                            {
                                a0 = H.Make(31);
                                H.Sort();
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.Collect();
                            C14.Touch();
                        }
                        catch (E2)
                        {
                            H.Next();
                            object x6 = H.Pass(H.Pass(H.Make(56)));
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        catch (Exception)
                        {
                            try
                            {
                                H.Direct();
                                GC.Collect();
                            }
                            finally
                            {
                                Pair p7 = H.MakePair(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                            }
                            H.Next();
                            C10.Touch();
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        a0 = (H.Rnd(2) == 0 ? a0 : H.Make(52));
                        Pair p8 = H.MakePair(H.Make(60), x1);
                        H.Sort();
                    }
                    catch (E2)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(p4.B);
                    }
                    catch (Exception)
                    {
                        a0 = H.Make(19);
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.Collect();
                    H.Direct();
                }
                finally
                {
                    object x9 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), x9);
                    sum = sum * 5 + H.Use(x1);
                }
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                H.Direct();
                sum = sum * 5 + H.Use(x1);
            }
            GC.WaitForPendingFinalizers();
            H.Act();
            object x10 = H.Make(sum & 63);
            a0 = (H.Rnd(2) == 0 ? H.Pass(null) : x1);
        }
        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            x3 = H.Make(sum & 63);
            GC.Collect();
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63)), x3);
            try
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Make(18)), H.Pass(x1));
                try
                {
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(13));
                            if (H.Rnd(2) == 0)
                            {
                                a0 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                                H.Direct();
                                continue;
                            }
                            H.Direct();
                        }
                        catch (E1) when (H.Use(x1) != 25)
                        {
                            Pair p5 = H.MakePair(H.Make(sum & 63), x2);
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            C6.Touch();
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.WaitForPendingFinalizers();
                        C13.Touch();
                    }
                    finally
                    {
                        try
                        {
                            C7.Touch();
                            try
                            {
                                H.Sort();
                                object x6 = Array.Find(H.Pairs, H.Find).Item1;
                                H.Next();
                                GC.Collect();
                            }
                            catch (E2)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                            GC.WaitForPendingFinalizers();
                        }
                        catch (Exception)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        x2 = a0;
                        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(sum & 63) : a0));
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use(x3);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    object x7 = H.Make(sum & 63);
                    x2 = H.Func();
                    sum = sum * 5 + H.Use2(H.Make(23), H.Func());
                }
                H.Next();
                sum = sum * 5 + H.Use(x2);
            }
            catch (E1) when (H.Use(x2) != 14)
            {
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception)
            {
                object x8 = H.Make(sum & 63);
                Pair p9 = H.MakePair(H.Make(64), x1);
                sum = sum * 5 + H.Use(x1);
            }
            object x10 = H.Pass(H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use2(H.Func(), Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            Pair p4 = H.MakePair(H.Make(sum & 63), x2);
            if (H.Rnd(2) == 0)
            {
                H.Next();
                H.Next();
                continue;
            }
            x2 = (H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? p4.A : x2));
            x2 = a0;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Direct();
            if (H.Rnd(3) == 0)
            {
                object x4 = H.Make(sum & 63);
                for (int i5 = 0; i5 < 3; i5++)
                {
                    Pair p6 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(x2, H.Make(89));
                        C6.Touch();
                        try
                        {
                            try
                            {
                                H.Direct();
                                H.Sort();
                            }
                            catch (E1)
                            {
                                object x7 = H.Func();
                                x1 = H.Make(32);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                object x8 = H.Pass(H.Make(7));
                                sum = sum * 5 + H.Use2(a0, x8);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(59));
                            }
                            H.Sort();
                            object x9 = Array.Find(H.Pairs, H.Find).Item1;
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
                        }
                        H.Act();
                        break;
                    }
                    p6 = H.MakePair(a0, a0);
                }
                break;
            }
            object x10 = H.Make(sum & 63);
            H.Next();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Direct();
            sum = sum * 5 + H.Use(x1);
            C1.Touch();
            sum = sum * 5 + H.Use(a0);
            for (int i4 = 0; i4 < 2; i4++)
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(H.Func()));
                try
                {
                    sum = sum * 5 + H.Use2(a0, a0);
                }
                catch (E1)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        x1 = x1;
                        H.Next();
                        x1 = H.Make(34);
                        sum = sum * 5 + H.Use(x2);
                        H.Act();
                    }
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                sum = sum * 5 + H.Use(x2);
                                Pair p7 = H.MakePair(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x2);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Sort();
                        }
                        catch (E2)
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                H.Next();
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                                object x9 = H.Make(12);
                            }
                            x2 = H.Pass(H.Make(sum & 63));
                            sum = sum * 5 + H.Use(a0);
                        }
                        sum = sum * 5 + H.Use(x1);
                        return sum;
                    }
                    else
                    {
                        H.Next();
                        object x10 = H.Func();
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                sum = sum * 5 + H.Use2(null, H.Make(13));
                sum = sum * 5 + H.Use(a0);
                H.Sort();
            }
        }
        sum = sum * 5 + H.Use2(x2, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            a0 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? x1 : null));
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use2(x1, H.Func());
                a0 = (H.Rnd(2) == 0 ? H.Make(76) : a0);
            }
            object x5 = x1;
            try
            {
                try
                {
                    try
                    {
                        a0 = H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(13)) : x1));
                        C11.Touch();
                    }
                    finally
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(2), H.Pass(H.Make(28)));
                            }
                            catch (E1)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x5);
                            }
                            H.Act();
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                }
                catch (E2) when (H.Use(a0) != 35)
                {
                    sum = sum * 5 + H.Use2(H.Pass(H.Func()), null);
                    object x6 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use2(x2, H.Func());
                }
                catch (Exception)
                {
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        x1 = (H.Rnd(2) == 0 ? x5 : H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(a0, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(67));
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                Pair p8 = H.MakePair(x3, x5);
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (E1)
                            {
                                Pair p9 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(31)), x3);
                                sum = sum * 5 + H.Use2(x5, H.Func());
                            }
                            catch (Exception)
                            {
                                Pair p10 = H.MakePair(H.Pass(x5), x1);
                                sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(x5, H.Make(35));
                }
                object x11 = a0;
                GC.Collect();
            }
            catch (Exception)
            {
                H.Direct();
                H.Direct();
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, a0);
            }
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                try
                {
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        C11.Touch();
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    catch (Exception)
                    {
                        x2 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use(x2);
                        throw;
                    }
                    GC.WaitForPendingFinalizers();
                    try
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Act();
                                H.Sort();
                                sum = sum * 5 + H.Use(a0);
                                break;
                            }
                            if (H.Rnd(2) == 0)
                            {
                                a0 = H.Func();
                                H.Next();
                            }
                            else
                            {
                                C13.Touch();
                                x2 = H.Pass(a0);
                            }
                            if (H.Rnd(3) == 0)
                            {
                                object x6 = Array.Find(H.Pairs, H.Find).Item1;
                                object x7 = null;
                            }
                            H.Next();
                        }
                        finally
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x3, H.Make(71));
                                H.Next();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Make(sum & 63) : x1));
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Sort();
                    }
                    finally
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(x1);
                    }
                    C12.Touch();
                }
                catch (Exception)
                {
                    a0 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                    H.Next();
                    sum = sum * 5 + H.Use2(H.Make(38), H.Func());
                }
                GC.WaitForPendingFinalizers();
                Pair p8 = H.MakePair((H.Rnd(2) == 0 ? H.Make(76) : H.Pass(x2)), x3);
            }
            x2 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
            a0 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use(x3);
            object x9 = H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(2) == 0)
            {
                object x3 = H.Make(sum & 63);
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x3);
                }
                catch (Exception)
                {
                    try
                    {
                        H.Next();
                        try
                        {
                            try
                            {
                                object x4 = H.Make(sum & 63);
                                H.Act();
                            }
                            catch (Exception)
                            {
                                x3 = (H.Rnd(2) == 0 ? H.Pass(H.Make(24)) : x3);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            C9.Touch();
                        }
                        catch (E2) when (H.Use(x1) != 47)
                        {
                            try
                            {
                                H.Sort();
                            }
                            finally
                            {
                                a0 = H.Pass(H.Pass(x3));
                                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Pass(H.Func()) : H.Make(sum & 63)));
                                sum = sum * 5 + H.Use(a0);
                            }
                            a0 = H.Pass(H.Make(88));
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        Pair p5 = H.MakePair(H.Make(6), x1);
                    }
                    finally
                    {
                        object x6 = H.Pass(H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x3);
                }
                C6.Touch();
                try
                {
                    object x7 = H.Make(42);
                }
                finally
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use(x1);
                }
                continue;
            }
            object x8 = H.Make(10);
            x8 = H.Make(sum & 63);
            x8 = H.Func();
            try
            {
                H.Next();
                object x9 = H.Pass(H.Pass(H.Make(51)));
                object x10 = a0;
                C13.Touch();
            }
            catch (E1)
            {
                x1 = H.Pass(null);
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception) when (H.Use(x1) != 14)
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                sum = sum * 5 + H.Use2(x8, x8);
                sum = sum * 5 + H.Use(x8);
            }
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        object x5 = H.Make(sum & 63);
                        try
                        {
                            try
                            {
                                Pair p6 = H.MakePair(H.Make(66), x5);
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                                H.Direct();
                            }
                            catch (InvalidOperationException)
                            {
                                x1 = H.Pass((H.Rnd(2) == 0 ? H.Make(78) : H.Make(sum & 63)));
                                a0 = H.Func();
                                sum = sum * 5 + H.Use2(x1, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x5);
                            object x7 = H.Make(sum & 63);
                            H.Act();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x5);
                                sum = sum * 5 + H.Use(x5);
                                H.Act();
                            }
                            catch (E1)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception) when (H.Use(x5) != 23)
                        {
                            x5 = Array.Find(H.Pairs, H.Find).Item1;
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        object x9 = H.Make(sum & 63);
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                Pair p10 = H.MakePair(H.Func(), x9);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x5, H.Make(sum & 63));
                            }
                            catch (InvalidOperationException) when (H.Use(x5) != 16)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(98));
                                throw;
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(H.Make(11), (H.Rnd(2) == 0 ? null : (H.Rnd(2) == 0 ? H.Pass(H.Make(18)) : H.Make(sum & 63))));
                                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(0) : H.Func()) : H.Func()));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x5);
                        }
                    }
                    sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                    GC.WaitForPendingFinalizers();
                    GC.WaitForPendingFinalizers();
                }
                catch (E2)
                {
                    H.Direct();
                    sum = sum * 5 + H.Use2(x1, H.Make(29));
                    sum = sum * 5 + H.Use2(H.Make(16), a0);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(a0);
                    C1.Touch();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                Array.Sort(H.Two, H.Cmp);
            }
            x1 = a0;
            object x11 = H.Make(sum & 63);
            object x12 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    C2.Touch();
                    object x5 = H.Func();
                }
                sum = sum * 5 + H.Use(a0);
            }
            try
            {
                try
                {
                    C7.Touch();
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        Pair p7 = H.MakePair(H.Make(36), a0);
                        object x8 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                        for (int i9 = 0; i9 < 2; i9++)
                        {
                            H.Next();
                            p7 = H.MakePair(x1, H.Pass((H.Rnd(2) == 0 ? H.Make(85) : x1)));
                            sum = sum * 5 + H.Use(x8);
                        }
                        H.Next();
                        C8.Touch();
                    }
                    object x10 = H.Make(11);
                }
                catch (Exception)
                {
                    Pair p11 = H.MakePair(x1, a0);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
                GC.WaitForPendingFinalizers();
                x1 = (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63));
                H.Act();
            }
            catch (InvalidOperationException)
            {
                object x12 = a0;
                a0 = H.Func();
                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                throw;
            }
            H.Direct();
            H.Direct();
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(x1, H.Func());
            GC.Collect();
            C14.Touch();
        }
        sum = sum * 5 + H.Use2(x1, H.Make(70));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(x1, H.Make(15));
            for (int i4 = 0; i4 < 3; i4++)
            {
                try
                {
                    try
                    {
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            H.Sort();
                            object x6 = H.Make(97);
                            try
                            {
                                sum = sum * 5 + H.Use2(x6, H.Pass(H.Make(sum & 63)));
                                H.Direct();
                                a0 = H.Make(sum & 63);
                                H.Next();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(a0, H.Make(12));
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                            }
                            GC.Collect();
                            try
                            {
                                sum = sum * 5 + H.Use(x6);
                                H.Next();
                            }
                            catch (E1) when (H.Use(a0) != 22)
                            {
                                x2 = H.Pass(x6);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                        }
                        x1 = H.Make(35);
                        H.Act();
                    }
                    catch (E2)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                                C4.Touch();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                x1 = H.Make(15);
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), x1);
                            }
                            H.Next();
                            H.Next();
                            break;
                        }
                        Pair p7 = H.MakePair(H.Pass(x2), a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(x1) != 32)
                    {
                        Pair p8 = H.MakePair(H.Make(22), x2);
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Direct();
                }
                catch (E1)
                {
                    object x9 = Array.Find(H.Pairs, H.Find).Item1;
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x2);
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
                H.Sort();
            }
            H.Next();
            GC.Collect();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                x1 = x1;
                H.Next();
            }
            finally
            {
                H.Sort();
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(65)), H.Make(sum & 63));
                }
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            Array.Sort(H.Two, H.Cmp);
            x1 = H.Make(6);
            object x3 = H.Make(sum & 63);
            try
            {
                H.Next();
                Pair p4 = H.MakePair(H.Make(sum & 63), x1);
                H.Next();
            }
            catch (Exception)
            {
                try
                {
                    H.Next();
                }
                catch (InvalidOperationException)
                {
                    object x5 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
                H.Sort();
                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? x1 : H.Func()));
            }
            GC.WaitForPendingFinalizers();
            object x6 = a0;
            H.Direct();
        }
        sum = sum * 5 + H.Use2(a0, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            Pair p4 = H.MakePair(H.Func(), a0);
            try
            {
                sum = sum * 5 + H.Use(x2);
            }
            catch (E2)
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(a0);
                }
                else
                {
                    object x5 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                }
                p4 = H.MakePair(a0, H.Make(sum & 63));
                sum = sum * 5 + H.Use2(x2, x2);
            }
            catch (Exception)
            {
                if (H.Rnd(3) == 0)
                {
                    H.Next();
                    x2 = x2;
                    Array.Sort(H.Two, H.Cmp);
                    break;
                }
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(p4.B, H.Pass(H.Pass(H.Make(81))));
            }
            Array.Sort(H.Two, H.Cmp);
            object x6 = H.Pass(H.Make(46));
            H.Sort();
            try
            {
                for (int i7 = 0; i7 < 2; i7++)
                {
                    H.Direct();
                    try
                    {
                        x2 = H.Make(sum & 63);
                        try
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                x1 = H.Make(sum & 63);
                                object x9 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            sum = sum * 5 + H.Use(p4.A);
                            if (H.Rnd(3) == 0)
                            {
                                GC.Collect();
                                x6 = H.Make(27);
                            }
                            else
                            {
                                object x10 = p4.A;
                            }
                            H.Direct();
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(p4.B);
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            for (int i11 = 0; i11 < 2; i11++)
                            {
                                object x12 = H.Make(28);
                                sum = sum * 5 + H.Use2(H.Make(1), H.Make(sum & 63));
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use2(null, (H.Rnd(2) == 0 ? H.Make(82) : H.Make(sum & 63)));
                        }
                    }
                    catch (Exception) when (H.Use(x6) != 15)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(x2) != 38)
                    {
                        p4 = H.MakePair(x2, H.Make(57));
                        Pair p13 = H.MakePair(H.Func(), a0);
                        sum = sum * 5 + H.Use2(H.Make(76), H.Make(sum & 63));
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                x6 = p4.A;
                H.Direct();
            }
            finally
            {
                p4 = H.MakePair(a0, H.Func());
                H.Next();
                sum = sum * 5 + H.Use(p4.B);
            }
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            H.Act();
            sum = sum * 5 + H.Use(x2);
            for (int i4 = 0; i4 < 2; i4++)
            {
                x2 = (H.Rnd(2) == 0 ? H.Make(87) : x2);
                a0 = H.Make(sum & 63);
            }
            x1 = H.Make(sum & 63);
            try
            {
                sum = sum * 5 + H.Use(a0);
                x2 = H.Pass(H.Make(31));
            }
            catch (E1)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    a0 = H.Make(sum & 63);
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        x1 = H.Make(sum & 63);
                        x1 = H.Make(sum & 63);
                        object x7 = (H.Rnd(2) == 0 ? a0 : H.Make(sum & 63));
                    }
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        Pair p9 = H.MakePair(H.Make(sum & 63), x1);
                        try
                        {
                            a0 = H.Func();
                            H.Direct();
                        }
                        catch (E1)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(90)));
                        }
                        catch (Exception)
                        {
                            H.Sort();
                            C2.Touch();
                            sum = sum * 5 + H.Use2(x2, H.Pass(x2));
                        }
                        GC.Collect();
                        x1 = a0;
                        sum = sum * 5 + H.Use2(x2, H.Make(31));
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                sum = sum * 5 + H.Use2(H.Make(65), Array.Find(H.Pairs, H.Find).Item1);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                throw;
            }
            H.Sort();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                object x3 = H.Pass(H.Make(sum & 63));
                                object x4 = H.Make(77);
                                GC.WaitForPendingFinalizers();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use2(a0, null);
                        }
                        else
                        {
                            H.Act();
                            a0 = H.Make(55);
                        }
                        try
                        {
                            object x5 = H.Pass(H.Pass(H.Make(sum & 63)));
                            try
                            {
                                object x6 = H.Make(9);
                                H.Next();
                            }
                            catch (E2)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                x5 = Array.Find(H.Pairs, H.Find).Item1;
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            try
                            {
                                x1 = H.Make(4);
                                object x7 = H.Make(sum & 63);
                                H.Direct();
                            }
                            catch (E1)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(77), H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(x1, H.Pass(a0));
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Sort();
                    }
                    x1 = H.Make(sum & 63);
                    H.Next();
                }
                catch (InvalidOperationException)
                {
                    Pair p9 = H.MakePair(H.Make(94), a0);
                    object x10 = x1;
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                sum = sum * 5 + H.Use(a0);
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            H.Next();
            H.Direct();
            Array.Sort(H.Two, H.Cmp);
            object x11 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F36(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(51);
            if (H.Rnd(3) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
            }
            Array.Sort(H.Two, H.Cmp);
            try
            {
                object x6 = H.Make(sum & 63);
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use(x3);
                C11.Touch();
                sum = sum * 5 + H.Use(x5);
                throw;
            }
            catch (Exception) when (H.Use(x3) != 4)
            {
                if (H.Rnd(3) == 0)
                {
                    x5 = H.Pass(H.Make(51));
                    break;
                }
                else
                {
                    sum = sum * 5 + H.Use(x2);
                }
                Pair p7 = H.MakePair(H.Make(36), a0);
                sum = sum * 5 + H.Use2(x3, H.Make(36));
            }
            Array.Sort(H.Two, H.Cmp);
            Pair p8 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x5);
            try
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        x1 = H.Make(sum & 63);
                        try
                        {
                            try
                            {
                                Pair p9 = H.MakePair(H.Func(), a0);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use(x5);
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                object x10 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (InvalidOperationException) when (H.Use(x5) != 44)
                        {
                            sum = sum * 5 + H.Use(x2);
                            try
                            {
                                x3 = H.Make(sum & 63);
                                H.Act();
                                H.Direct();
                            }
                            finally
                            {
                                x5 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(x2, H.Make(71));
                        }
                        catch (Exception)
                        {
                            x1 = H.Func();
                            a0 = H.Make(67);
                            sum = sum * 5 + H.Use(x2);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Sort();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(90));
                    sum = sum * 5 + H.Use(a0);
                }
                H.Act();
                H.Act();
                H.Next();
            }
            finally
            {
                GC.WaitForPendingFinalizers();
                x3 = H.Make(92);
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            GC.WaitForPendingFinalizers();
            a0 = H.Make(sum & 63);
            H.Next();
            a0 = H.Make(sum & 63);
            try
            {
                object x3 = H.Pass(H.Make(40));
                sum = sum * 5 + H.Use(a0);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(77))), Array.Find(H.Pairs, H.Find).Item1);
                object x4 = H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63)));
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            Array.Sort(H.Two, H.Cmp);
            Pair p5 = H.MakePair(a0, a0);
        }
        sum = sum * 5 + H.Use2(H.Make(90), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(3) == 0)
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException) when (H.Use(x1) != 39)
                {
                    Pair p4 = H.MakePair(H.Func(), x2);
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(92));
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                if (H.Rnd(2) == 0)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        sum = sum * 5 + H.Use(a0);
                        object x6 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(H.Make(12), H.Make(61));
                    }
                    Pair p7 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(H.Func()) : H.Pass(H.Make(sum & 63))), x2);
                    break;
                }
                sum = sum * 5 + H.Use(x1);
                break;
            }
            H.Next();
            object x8 = H.Make(sum & 63);
            for (int i9 = 0; i9 < 2; i9++)
            {
                H.Sort();
                C2.Touch();
                sum = sum * 5 + H.Use(x1);
            }
            x1 = (H.Rnd(2) == 0 ? H.Make(87) : H.Make(84));
            H.Next();
            sum = sum * 5 + H.Use(x8);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            Pair p5 = H.MakePair(H.Make(93), x2);
            H.Act();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Pass(H.Func());
            Pair p6 = H.MakePair(x2, x2);
            for (int i7 = 0; i7 < 2; i7++)
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        try
                        {
                            object x8 = H.Make(16);
                            GC.WaitForPendingFinalizers();
                            H.Sort();
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(50));
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                x1 = x1;
                            }
                            finally
                            {
                                p6 = H.MakePair(x3, null);
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Pass(H.Make(66))));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x5, H.Pass(H.Make(sum & 63)));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        if (H.Rnd(3) == 0)
                        {
                            Pair p9 = H.MakePair(H.Make(sum & 63), x3);
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                            continue;
                        }
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(56))), H.Make(sum & 63));
                        H.Next();
                    }
                    catch (Exception)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                p6 = H.MakePair(a0, H.Pass(x3));
                                sum = sum * 5 + H.Use2(x5, H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(62) : H.Make(65)))));
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x5);
                                object x10 = H.Pass(H.Make(50));
                                sum = sum * 5 + H.Use2(x1, H.Make(81));
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use2(H.Func(), H.Pass(a0));
                        }
                        catch (E2)
                        {
                            x1 = H.Make(35);
                            sum = sum * 5 + H.Use(p6.A);
                        }
                        C8.Touch();
                        sum = sum * 5 + H.Use2(x1, a0);
                        throw;
                    }
                    x2 = (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63));
                    GC.Collect();
                }
                else
                {
                    object x11 = (H.Rnd(2) == 0 ? H.Pass(null) : x5);
                    sum = sum * 5 + H.Use(x1);
                }
                x1 = H.Make(sum & 63);
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(a0, a0);
            }
            Pair p12 = H.MakePair((H.Rnd(2) == 0 ? H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(53))) : x1), x1);
            H.Direct();
            H.Sort();
            H.Direct();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(H.Make(20), a0);
            if (H.Rnd(2) == 0)
            {
                H.Direct();
                sum = sum * 5 + H.Use(x1);
                continue;
            }
            else
            {
                sum = sum * 5 + H.Use2(a0, H.Make(3));
                a0 = H.Make(sum & 63);
            }
            sum = sum * 5 + H.Use(x1);
            object x3 = a0;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(a0, H.Make(63));
            H.Next();
            try
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(73) : H.Make(47)), H.Make(47));
                    if (H.Rnd(2) == 0)
                    {
                        object x4 = H.Make(sum & 63);
                    }
                    else
                    {
                        sum = sum * 5 + H.Use(x2);
                    }
                }
                try
                {
                    object x5 = H.Make(sum & 63);
                    H.Direct();
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            H.Next();
                            try
                            {
                                object x6 = x5;
                                C2.Touch();
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                Pair p7 = H.MakePair(H.Make(32), x2);
                                object x8 = H.Pass(H.Pass(H.Make(52)));
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception) when (H.Use(x5) != 44)
                            {
                                sum = sum * 5 + H.Use(a0);
                                GC.Collect();
                                sum = sum * 5 + H.Use(x2);
                            }
                            x5 = a0;
                        }
                        a0 = H.Make(88);
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Direct();
                }
                catch (E1)
                {
                    H.Act();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
            }
            catch (E1) when (H.Use(a0) != 47)
            {
                GC.WaitForPendingFinalizers();
                object x9 = x2;
                sum = sum * 5 + H.Use2(x2, x2);
            }
            H.Direct();
            x2 = H.Pass(x1);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x2);
            try
            {
                sum = sum * 5 + H.Use(a0);
                Pair p4 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
            }
            finally
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        try
                        {
                            try
                            {
                                x1 = H.Make(sum & 63);
                                object x7 = H.Pass(H.Make(86));
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                H.Next();
                                Pair p8 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            Pair p9 = H.MakePair(H.Pass(H.Make(14)), x2);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x10 = x1;
                            }
                            else
                            {
                                GC.Collect();
                                a0 = a0;
                            }
                            sum = sum * 5 + H.Use2(H.Make(63), (H.Rnd(2) == 0 ? x2 : H.Make(42)));
                        }
                        C9.Touch();
                    }
                    for (int i11 = 0; i11 < 3; i11++)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            a0 = x1;
                            x2 = H.Func();
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(48)), H.Make(sum & 63));
                        }
                        Pair p12 = H.MakePair(H.Func(), x2);
                        a0 = H.Func();
                    }
                }
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            Pair p13 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
            Pair p14 = H.MakePair(H.Make(56), x2);
        }
        sum = sum * 5 + H.Use2(a0, a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(H.Make(72), x1);
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    object x4 = H.Make(sum & 63);
                }
                for (int i5 = 0; i5 < 2; i5++)
                {
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        try
                        {
                            p3 = H.MakePair(p3.A, H.Make(86));
                            H.Act();
                        }
                        catch (E2)
                        {
                            H.Sort();
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        if (H.Rnd(2) == 0)
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                Pair p7 = H.MakePair(H.Make(sum & 63), a0);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                                C13.Touch();
                                Pair p8 = H.MakePair(H.Pass(H.Func()), a0);
                            }
                            continue;
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                sum = sum * 5 + H.Use(x1);
                                a0 = H.Make(92);
                                x1 = (H.Rnd(2) == 0 ? H.Pass(H.Make(28)) : x1);
                            }
                            a0 = H.Make(sum & 63);
                        }
                        else
                        {
                            object x10 = H.Pass(p3.A);
                        }
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(a0);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(p3.A);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                sum = sum * 5 + H.Use(x1);
            }
            object x11 = H.Make(sum & 63);
            a0 = H.Func();
            p3 = H.MakePair(a0, p3.B);
            p3 = H.MakePair(p3.A, H.Func());
            x1 = H.Func();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            Pair p5 = H.MakePair(H.Make(sum & 63), a0);
            for (int i6 = 0; i6 < 2; i6++)
            {
                sum = sum * 5 + H.Use(p5.A);
                for (int i7 = 0; i7 < 3; i7++)
                {
                    try
                    {
                        object x8 = H.Make(26);
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x9 = H.Make(sum & 63);
                                object x10 = H.Make(17);
                                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(18)));
                                return sum;
                            }
                            try
                            {
                                GC.WaitForPendingFinalizers();
                            }
                            catch (E2)
                            {
                                p5 = H.MakePair(x2, H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x8);
                            }
                            catch (Exception) when (H.Use(a0) != 32)
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x8);
                            }
                            object x11 = H.Make(46);
                        }
                        x3 = H.Make(8);
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        x3 = H.Func();
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        object x12 = H.Make(41);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                    H.Next();
                }
                sum = sum * 5 + H.Use2(H.Pass(H.Make(35)), H.Func());
            }
            x2 = x1;
        }
        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Pass((H.Rnd(2) == 0 ? H.Make(43) : H.Make(26))) : H.Func()));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(x2, x2);
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    H.Next();
                    H.Direct();
                    try
                    {
                        Pair p6 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), x1);
                        sum = sum * 5 + H.Use(x3);
                    }
                    catch (InvalidOperationException)
                    {
                        C9.Touch();
                        Pair p7 = H.MakePair(H.Make(sum & 63), x3);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Act();
                    continue;
                }
                if (H.Rnd(2) == 0)
                {
                    x2 = H.Pass(x3);
                    sum = sum * 5 + H.Use2(x2, a0);
                }
                else
                {
                    GC.Collect();
                    x2 = H.Make(56);
                }
            }
            else
            {
                try
                {
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(x1, x2);
                            try
                            {
                                sum = sum * 5 + H.Use(p5.B);
                                GC.WaitForPendingFinalizers();
                            }
                            catch (Exception)
                            {
                                p5 = H.MakePair(x2, H.Pass(H.Pass(H.Make(sum & 63))));
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(79));
                            }
                            H.Next();
                        }
                        finally
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                sum = sum * 5 + H.Use(x3);
                                x1 = H.Make(92);
                            }
                            object x9 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        for (int i10 = 0; i10 < 3; i10++)
                        {
                            sum = sum * 5 + H.Use(x2);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(x1);
                            object x11 = H.Func();
                        }
                        H.Act();
                    }
                    finally
                    {
                        object x12 = H.Make(44);
                        H.Next();
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Sort();
                    a0 = H.Make(35);
                    H.Act();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use2(x1, H.Make(52));
                }
            }
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            GC.Collect();
            H.Direct();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                H.Sort();
                Pair p5 = H.MakePair(x2, x2);
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
            if (H.Rnd(3) == 0)
            {
                object x6 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(x1);
                try
                {
                    try
                    {
                        H.Act();
                        a0 = x1;
                        C14.Touch();
                        H.Sort();
                    }
                    catch (E2)
                    {
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            try
                            {
                                GC.Collect();
                                H.Direct();
                                Array.Sort(H.Two, H.Cmp);
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(a0, H.Make(45));
                                sum = sum * 5 + H.Use(x2);
                            }
                            GC.Collect();
                            x6 = H.Pass(H.Pass(H.Func()));
                            a0 = x1;
                            H.Direct();
                            object x8 = H.Make(sum & 63);
                        }
                        object x9 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x6, H.Make(sum & 63));
                    }
                    catch (Exception) when (H.Use(a0) != 33)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x6);
                    }
                    a0 = H.Make(88);
                }
                finally
                {
                    sum = sum * 5 + H.Use(x2);
                    H.Next();
                    sum = sum * 5 + H.Use(x2);
                }
                C14.Touch();
            }
            a0 = H.Make(59);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(x2, H.Make(27));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Sort();
            x1 = a0;
            H.Sort();
            try
            {
                try
                {
                    object x4 = H.Make(37);
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        H.Next();
                        x1 = H.Make(36);
                    }
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                a0 = H.Make(39);
                                C14.Touch();
                            }
                            catch (Exception)
                            {
                                x2 = H.Pass(H.Make(48));
                                sum = sum * 5 + H.Use(x2);
                                throw;
                            }
                            GC.WaitForPendingFinalizers();
                            try
                            {
                                Pair p8 = H.MakePair(H.Func(), x4);
                                H.Act();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x2);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Next();
                        }
                        try
                        {
                            GC.WaitForPendingFinalizers();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1)
                        {
                            H.Next();
                            object x9 = H.Func();
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Act();
                        object x10 = Array.Find(H.Pairs, H.Find).Item1;
                    }
                }
                catch (E1)
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use2(null, H.Func());
                            GC.Collect();
                        }
                        finally
                        {
                            x1 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                        }
                        H.Next();
                        H.Next();
                        if (H.Rnd(3) == 0)
                        {
                            object x11 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(x1, H.Pass(x2));
                            break;
                        }
                        else
                        {
                            Pair p12 = H.MakePair(H.Make(sum & 63), x2);
                        }
                    }
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                catch (Exception) when (H.Use(x1) != 54)
                {
                    sum = sum * 5 + H.Use2(H.Make(68), H.Make(62));
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use2(a0, H.Make(75));
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
            }
            GC.Collect();
            H.Sort();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = a0;
            sum = sum * 5 + H.Use2(H.Make(71), H.Make(86));
            try
            {
                try
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        H.Next();
                        x1 = H.Make(sum & 63);
                    }
                    object x6 = H.Func();
                }
                catch (Exception)
                {
                    x1 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x4);
                }
                C14.Touch();
                a0 = H.Make(sum & 63);
                for (int i7 = 0; i7 < 3; i7++)
                {
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        x1 = Array.Find(H.Pairs, H.Find).Item1;
                        object x9 = H.Pass(H.Make(71));
                        if (H.Rnd(3) == 0)
                        {
                            Pair p10 = H.MakePair(H.Func(), a0);
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Act();
                                Pair p11 = H.MakePair(H.Make(16), x2);
                                return sum;
                            }
                            return sum;
                        }
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(a0, H.Func());
                    }
                    C13.Touch();
                    H.Act();
                    Array.Sort(H.Two, H.Cmp);
                    H.Direct();
                }
            }
            finally
            {
                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x2);
            }
            H.Next();
            C4.Touch();
            object x12 = (H.Rnd(2) == 0 ? H.Pass(a0) : H.Make(sum & 63));
            sum = sum * 5 + H.Use(x4);
            H.Next();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                object x5 = H.Make(sum & 63);
            }
            catch (E1) when (H.Use(a0) != 33)
            {
                a0 = (H.Rnd(2) == 0 ? H.Pass(H.Make(23)) : x1);
                for (int i6 = 0; i6 < 2; i6++)
                {
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        try
                        {
                            Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                            H.Act();
                        }
                        catch (E2)
                        {
                            object x9 = a0;
                            try
                            {
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : a0), H.Make(39));
                                Pair p10 = H.MakePair(H.Make(sum & 63), x2);
                                GC.Collect();
                            }
                            catch (E1)
                            {
                                object x11 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x9, H.Pass(H.Func()));
                            }
                            sum = sum * 5 + H.Use2(x2, H.Make(83));
                        }
                        H.Next();
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        try
                        {
                            H.Act();
                            try
                            {
                                H.Next();
                                object x12 = H.Make(sum & 63);
                                C11.Touch();
                            }
                            finally
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x3);
                            }
                            C4.Touch();
                        }
                        catch (InvalidOperationException)
                        {
                            x3 = H.Make(28);
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        catch (Exception)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(9), H.Func());
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (E1)
                            {
                                x1 = H.Make(3);
                                Pair p13 = H.MakePair(H.Pass(H.Make(56)), x1);
                                sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                            }
                            H.Direct();
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(a0);
                        }
                        Pair p14 = H.MakePair(H.Make(sum & 63), x2);
                        object x15 = H.Pass(H.Make(sum & 63));
                    }
                    x2 = H.Make(31);
                    if (H.Rnd(3) == 0)
                    {
                        object x16 = H.Make(42);
                        break;
                    }
                    else
                    {
                        object x17 = H.Make(84);
                        GC.WaitForPendingFinalizers();
                    }
                    x1 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                    sum = sum * 5 + H.Use(x1);
                }
                sum = sum * 5 + H.Use2(x3, H.Pass(H.Make(sum & 63)));
            }
            catch (Exception)
            {
                object x18 = x2;
                sum = sum * 5 + H.Use(x3);
            }
            H.Direct();
            H.Next();
            object x19 = H.Make(sum & 63);
            H.Sort();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Func();
            object x5 = H.Make(sum & 63);
            try
            {
                sum = sum * 5 + H.Use(x1);
                for (int i6 = 0; i6 < 2; i6++)
                {
                    GC.WaitForPendingFinalizers();
                    H.Direct();
                }
                object x7 = H.Make(37);
            }
            catch (Exception)
            {
                Pair p8 = H.MakePair(H.Make(55), x1);
                object x9 = x1;
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            Pair p10 = H.MakePair(H.Make(43), x4);
            for (int i11 = 0; i11 < 2; i11++)
            {
                sum = sum * 5 + H.Use2(H.Make(62), H.Make(70));
                x4 = H.Pass(H.Make(sum & 63));
                object x12 = H.Make(sum & 63);
                x1 = Array.Find(H.Pairs, H.Find).Item1;
                x4 = H.Pass(x4);
            }
            object x13 = H.Func();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            H.Act();
            Pair p5 = H.MakePair(H.Make(98), a0);
            try
            {
                sum = sum * 5 + H.Use(a0);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception) when (H.Use(x2) != 22)
            {
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x1 : p5.B), H.Make(65));
                sum = sum * 5 + H.Use2(x3, H.Pass(H.Make(sum & 63)));
            }
            catch (Exception) when (H.Use(x3) != 46)
            {
                Pair p6 = H.MakePair(H.Func(), x2);
                sum = sum * 5 + H.Use2(p5.B, H.Func());
            }
            H.Direct();
            try
            {
                object x7 = H.Func();
                p5 = H.MakePair(x7, H.Make(sum & 63));
            }
            catch (Exception) when (H.Use(a0) != 6)
            {
                try
                {
                    Pair p8 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
                    H.Direct();
                }
                catch (InvalidOperationException)
                {
                    p5 = H.MakePair(x3, H.Make(sum & 63));
                    H.Act();
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    for (int i9 = 0; i9 < 3; i9++)
                    {
                        H.Act();
                        Array.Sort(H.Two, H.Cmp);
                        if (H.Rnd(3) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                a0 = p5.A;
                                H.Direct();
                                break;
                            }
                            else
                            {
                                x3 = H.Pass(H.Make(sum & 63));
                                GC.WaitForPendingFinalizers();
                            }
                        }
                        object x10 = p5.A;
                        sum = sum * 5 + H.Use(x2);
                    }
                    object x11 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Sort();
                sum = sum * 5 + H.Use2(H.Func(), x3);
                sum = sum * 5 + H.Use2(H.Func(), H.Make(68));
            }
        }
        sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Make(sum & 63);
            object x4 = x3;
            x3 = Array.Find(H.Pairs, H.Find).Item1;
            Pair p5 = H.MakePair(H.Make(70), x4);
            try
            {
                Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                H.Next();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(a0, H.Func());
            }
            GC.Collect();
            sum = sum * 5 + H.Use2(a0, H.Make(25));
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x1);
            try
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x2);
                }
                else
                {
                    H.Next();
                }
            }
            catch (E2) when (H.Use(x2) != 7)
            {
                Array.Sort(H.Two, H.Cmp);
                if (H.Rnd(3) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use(x2);
                            GC.Collect();
                        }
                        catch (Exception) when (H.Use(x1) != 47)
                        {
                            H.Sort();
                            H.Direct();
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            a0 = H.Make(61);
                            sum = sum * 5 + H.Use2(x2, null);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(30)));
                        GC.WaitForPendingFinalizers();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Func());
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(53));
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use2(x3, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                }
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception) when (H.Use(a0) != 48)
            {
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            object x5 = H.Pass(a0);
            H.Next();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Direct();
            object x4 = x1;
            for (int i5 = 0; i5 < 2; i5++)
            {
                sum = sum * 5 + H.Use(x1);
                C2.Touch();
                H.Next();
                try
                {
                    sum = sum * 5 + H.Use(x4);
                    H.Next();
                    H.Next();
                }
                finally
                {
                    Pair p6 = H.MakePair(H.Make(sum & 63), x4);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
            }
            try
            {
                a0 = H.Func();
                sum = sum * 5 + H.Use2(x4, H.Func());
                H.Next();
            }
            finally
            {
                object x7 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x2);
            }
            H.Next();
            a0 = x1;
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            GC.WaitForPendingFinalizers();
            try
            {
                if (H.Rnd(2) == 0)
                {
                    GC.Collect();
                    H.Next();
                }
                else
                {
                    object x4 = x1;
                }
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                Array.Sort(H.Two, H.Cmp);
                x1 = x1;
                sum = sum * 5 + H.Use2(a0, H.Func());
            }
            try
            {
                try
                {
                    object x5 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(34));
                    H.Next();
                }
                catch (Exception) when (H.Use(x2) != 48)
                {
                    sum = sum * 5 + H.Use(x2);
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        C14.Touch();
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(x1, H.Make(82));
                }
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    C11.Touch();
                    Pair p7 = H.MakePair(H.Pass(H.Pass(H.Make(sum & 63))), x2);
                    x2 = H.Pass(x1);
                }
                sum = sum * 5 + H.Use(a0);
            }
            H.Direct();
            GC.WaitForPendingFinalizers();
            object x8 = x1;
        }
        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(43) : x2));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            a0 = H.Make(4);
            x2 = H.Make(30);
            GC.Collect();
            for (int i5 = 0; i5 < 3; i5++)
            {
                try
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                }
                finally
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x2);
                    }
                    finally
                    {
                        object x6 = x2;
                        sum = sum * 5 + H.Use(x2);
                    }
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use2(x3, H.Func());
                }
                H.Act();
                if (H.Rnd(3) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Func())), H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(29));
                            break;
                        }
                        else
                        {
                            H.Next();
                        }
                        H.Direct();
                        break;
                    }
                }
                x3 = H.Make(sum & 63);
            }
        }
        sum = sum * 5 + H.Use2(x2, x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    try
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                x1 = H.Make(45);
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            catch (E1) when (H.Use(a0) != 13)
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x5 = H.Make(45);
                                sum = sum * 5 + H.Use2(a0, a0);
                            }
                            H.Direct();
                            H.Sort();
                            try
                            {
                                H.Act();
                                H.Next();
                                a0 = H.Pass(H.Make(sum & 63));
                            }
                            catch (E1) when (H.Use(x1) != 29)
                            {
                                object x6 = H.Make(57);
                                sum = sum * 5 + H.Use(x1);
                            }
                            C5.Touch();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Act();
                    }
                    catch (InvalidOperationException)
                    {
                        try
                        {
                            x1 = Array.Find(H.Pairs, H.Find).Item1;
                            x1 = H.Make(sum & 63);
                            try
                            {
                                object x7 = x1;
                                sum = sum * 5 + H.Use(x7);
                                H.Sort();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                                sum = sum * 5 + H.Use2(x1, H.Make(69));
                            }
                            H.Direct();
                            GC.WaitForPendingFinalizers();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                H.Direct();
                                H.Act();
                                C2.Touch();
                            }
                            finally
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        catch (Exception)
                        {
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.Collect();
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(a0) != 21)
                    {
                        Pair p8 = H.MakePair(H.Make(sum & 63), x1);
                        object x9 = H.Make(24);
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    a0 = H.Make(sum & 63);
                }
                H.Next();
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
                x1 = x1;
            }
            Array.Sort(H.Two, H.Cmp);
            object x10 = a0;
            sum = sum * 5 + H.Use(x10);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = (H.Rnd(2) == 0 ? a0 : (H.Rnd(2) == 0 ? a0 : H.Make(sum & 63)));
            for (int i3 = 0; i3 < 2; i3++)
            {
                if (H.Rnd(3) == 0)
                {
                    x1 = H.Make(38);
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x1);
                }
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                try
                {
                    object x4 = H.Make(24);
                    GC.Collect();
                }
                catch (E2) when (H.Use(a0) != 13)
                {
                    try
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Pair p5 = H.MakePair((H.Rnd(2) == 0 ? x1 : H.Make(sum & 63)), x1);
                                break;
                            }
                            try
                            {
                                x1 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1) when (H.Use(x1) != 33)
                            {
                                object x6 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? a0 : a0)), H.Func());
                            }
                            C0.Touch();
                            C2.Touch();
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use(a0);
                            Pair p7 = H.MakePair(x1, x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(a0, H.Pass(a0));
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass(H.Pass(H.Make(sum & 63)))));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            try
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                                GC.Collect();
                            }
                            catch (E1)
                            {
                                x1 = H.Make(1);
                                H.Next();
                                sum = sum * 5 + H.Use2(x1, x1);
                            }
                            H.Act();
                            try
                            {
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Func());
                                GC.Collect();
                            }
                            finally
                            {
                                Pair p9 = H.MakePair(H.Make(sum & 63), a0);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Act();
                        }
                        catch (Exception) when (H.Use(x1) != 10)
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(16));
                            sum = sum * 5 + H.Use2(x1, a0);
                        }
                        H.Direct();
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use(a0);
                        a0 = H.Make(52);
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        throw;
                    }
                    sum = sum * 5 + H.Use2(H.Func(), H.Make(34));
                }
                sum = sum * 5 + H.Use(a0);
            }
            x1 = a0;
            Pair p10 = H.MakePair(H.Make(sum & 63), x1);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    static int Main()
    {
        Func<object, int, int>[] all = { F0, F1, F2, F3, F4, F5, F6, F7, F8, F9, F10, F11, F12, F13, F14, F15, F16, F17, F18, F19, F20, F21, F22, F23, F24, F25, F26, F27, F28, F29, F30, F31, F32, F33, F34, F35, F36, F37, F38, F39, F40, F41, F42, F43, F44, F45, F46, F47, F48, F49, F50, F51, F52, F53, F54, F55, F56, F57, F58, F59 };
        int hash = 0;
        for (int f = 0; f < all.Length; f++)
        {
            string line = "F" + f + ":";
            for (int round = 0; round < 8; round++)
            {
                H.Seed = (uint)(f * 7919 + round * 104729 + 17); string r;
                try { r = all[f](new Box(round), round).ToString(); } catch (Exception e) { r = e.GetType().Name; }
                line += " " + r + "/" + H.Nulls;
            }
            Console.WriteLine(line);
        }
        return 100;
    }
}
