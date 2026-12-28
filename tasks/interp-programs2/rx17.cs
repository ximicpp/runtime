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
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            x2 = H.Pass(H.Pass(H.Make(sum & 63)));
            sum = sum * 5 + H.Use2(x2, H.Func());
            if (H.Rnd(3) == 0)
            {
                try
                {
                    x2 = x2;
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1) when (H.Use(x1) != 42)
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            GC.WaitForPendingFinalizers();
                            for (int i4 = 0; i4 < 2; i4++)
                            {
                                Pair p5 = H.MakePair(H.Func(), a0);
                                object x6 = H.Make(31);
                                object x7 = H.Make(sum & 63);
                                C8.Touch();
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Direct();
                        }
                        catch (InvalidOperationException) when (H.Use(a0) != 31)
                        {
                            H.Next();
                            x1 = H.Make(91);
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        catch (Exception)
                        {
                            x1 = Array.Find(H.Pairs, H.Find).Item1;
                            try
                            {
                                x1 = H.Func();
                                object x8 = null;
                                C10.Touch();
                            }
                            catch (Exception) when (H.Use(a0) != 16)
                            {
                                sum = sum * 5 + H.Use2(H.Make(62), H.Func());
                                x1 = x1;
                                sum = sum * 5 + H.Use2(x1, H.Func());
                            }
                            catch (Exception)
                            {
                                object x9 = H.Func();
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Make(40), H.Make(sum & 63));
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                        GC.WaitForPendingFinalizers();
                        continue;
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    Pair p10 = H.MakePair(H.Make(sum & 63), x1);
                    for (int i11 = 0; i11 < 3; i11++)
                    {
                        try
                        {
                            p10 = H.MakePair(a0, (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)));
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            Pair p12 = H.MakePair(H.Make(96), p10.B);
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                            throw;
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.Collect();
                        H.Act();
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                continue;
            }
            else
            {
                x2 = H.Make(30);
            }
            sum = sum * 5 + H.Use(x2);
            H.Direct();
            x1 = x2;
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                try
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        H.Sort();
                    }
                    catch (InvalidOperationException) when (H.Use(x3) != 26)
                    {
                        try
                        {
                            Pair p5 = H.MakePair(H.Make(sum & 63), x3);
                            sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(26)));
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                C1.Touch();
                                p5 = H.MakePair(x1, Array.Find(H.Pairs, H.Find).Item1);
                                p5 = H.MakePair(x3, H.Func());
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Sort();
                        H.Direct();
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    catch (Exception) when (H.Use(a0) != 59)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                            GC.Collect();
                        }
                        catch (Exception)
                        {
                            object x7 = H.Make(57);
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(x3);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    object x8 = x1;
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use2(x3, H.Make(0));
                    throw;
                }
                H.Sort();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                H.Next();
                sum = sum * 5 + H.Use(x1);
            }
            GC.WaitForPendingFinalizers();
            C1.Touch();
            Array.Sort(H.Two, H.Cmp);
            object x9 = x2;
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Func());
                Array.Sort(H.Two, H.Cmp);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1) when (H.Use(a0) != 58)
            {
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    object x3 = x1;
                }
                catch (E2)
                {
                    C9.Touch();
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                }
                try
                {
                    x1 = H.Pass(H.Make(sum & 63));
                    H.Act();
                }
                catch (Exception)
                {
                    if (H.Rnd(3) == 0)
                    {
                        for (int i4 = 0; i4 < 3; i4++)
                        {
                            object x5 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                H.Direct();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x5);
                            }
                            catch (Exception)
                            {
                                Pair p6 = H.MakePair(a0, a0);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(94), H.Make(72));
                            }
                            catch (InvalidOperationException)
                            {
                                C11.Touch();
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            catch (Exception)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(H.Make(63), H.Make(17));
                            }
                            H.Direct();
                        }
                        Pair p7 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()), x1);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    else
                    {
                        if (H.Rnd(3) == 0)
                        {
                            object x8 = H.Pass(x1);
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                Pair p10 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                                sum = sum * 5 + H.Use2(x1, x8);
                                a0 = H.Make(9);
                            }
                        }
                    }
                    Pair p11 = H.MakePair(H.Func(), x1);
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception) when (H.Use(x1) != 53)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            H.Act();
            sum = sum * 5 + H.Use2(x1, a0);
            a0 = x1;
            object x12 = H.Make(sum & 63);
            a0 = H.Make(36);
        }
        sum = sum * 5 + H.Use2(H.Make(55), a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            if (H.Rnd(2) == 0)
            {
                object x5 = H.Make(sum & 63);
            }
            sum = sum * 5 + H.Use2(x2, H.Func());
            if (H.Rnd(2) == 0)
            {
                try
                {
                    x2 = (H.Rnd(2) == 0 ? H.Make(61) : H.Pass(H.Make(53)));
                    GC.WaitForPendingFinalizers();
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(77));
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x2);
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(x1);
                            Pair p7 = H.MakePair(H.Pass(x1), x3);
                        }
                        try
                        {
                            try
                            {
                                object x8 = a0;
                                H.Sort();
                            }
                            catch (E2) when (H.Use(x3) != 39)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception) when (H.Use(x3) != 29)
                            {
                                object x9 = H.Func();
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Next();
                        }
                        catch (Exception)
                        {
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                }
                catch (E1) when (H.Use(a0) != 60)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(18));
                }
                catch (Exception)
                {
                    C3.Touch();
                    x3 = H.Func();
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                }
                Pair p10 = H.MakePair(H.Pass(H.Func()), x1);
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                sum = sum * 5 + H.Use2(x2, H.Make(81));
                H.Direct();
            }
            finally
            {
                H.Act();
                sum = sum * 5 + H.Use(x2);
            }
            try
            {
                sum = sum * 5 + H.Use(a0);
                H.Next();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2)
            {
                x3 = (H.Rnd(2) == 0 ? H.Pass(x2) : H.Make(46));
                sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(39));
            }
            x2 = H.Pass(x2);
            x2 = (H.Rnd(2) == 0 ? H.Make(10) : H.Make(19));
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                try
                {
                    x1 = H.Make(sum & 63);
                    try
                    {
                        for (int i3 = 0; i3 < 2; i3++)
                        {
                            sum = sum * 5 + H.Use2(H.Make(25), H.Make(29));
                            Pair p4 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(H.Func()) : H.Make(81)), x1);
                        }
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                GC.Collect();
                            }
                            finally
                            {
                                H.Sort();
                                object x5 = x1;
                                sum = sum * 5 + H.Use2(H.Make(34), (H.Rnd(2) == 0 ? H.Make(2) : H.Func()));
                            }
                            GC.Collect();
                            try
                            {
                                object x6 = H.Func();
                                H.Act();
                            }
                            finally
                            {
                                C10.Touch();
                                H.Direct();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            H.Next();
                        }
                        catch (E1)
                        {
                            H.Next();
                            object x7 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(x1, H.Make(50));
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(53)), H.Make(sum & 63));
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                Pair p8 = H.MakePair(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                                H.Direct();
                            }
                            catch (E1)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(26));
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            H.Act();
                            sum = sum * 5 + H.Use2(a0, H.Make(81));
                        }
                        object x9 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1)
                    {
                        H.Next();
                        a0 = H.Make(17);
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception) when (H.Use(a0) != 20)
                    {
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                }
                catch (Exception)
                {
                    object x10 = a0;
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Next();
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
            }
            H.Act();
            H.Act();
            Pair p11 = H.MakePair(a0, a0);
            object x12 = H.Pass(H.Make(sum & 63));
            sum = sum * 5 + H.Use(a0);
            object x13 = H.Make(59);
            H.Act();
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                try
                {
                    try
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(x2);
                                object x4 = H.Func();
                                GC.Collect();
                            }
                            else
                            {
                                object x5 = x1;
                            }
                            C3.Touch();
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                Pair p6 = H.MakePair(H.Make(17), x2);
                                p6 = H.MakePair(a0, H.Func());
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        catch (E1)
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                x2 = H.Make(sum & 63);
                                object x8 = null;
                                sum = sum * 5 + H.Use(x8);
                                object x9 = H.Make(14);
                                sum = sum * 5 + H.Use(x9);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception) when (H.Use(x1) != 6)
                        {
                            object x10 = H.Pass(H.Make(63));
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                        }
                        GC.WaitForPendingFinalizers();
                        x2 = Array.Find(H.Pairs, H.Find).Item1;
                        GC.Collect();
                    }
                    catch (InvalidOperationException)
                    {
                        x1 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(H.Pass(H.Make(sum & 63))));
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        Pair p11 = H.MakePair(H.Make(sum & 63), a0);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use2(H.Make(8), H.Make(sum & 63));
                }
                catch (Exception) when (H.Use(a0) != 57)
                {
                    sum = sum * 5 + H.Use2(x1, H.Make(62));
                    sum = sum * 5 + H.Use(x2);
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            else
            {
                sum = sum * 5 + H.Use(x2);
                H.Next();
            }
            H.Sort();
            object x12 = H.Make(sum & 63);
            object x13 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use(x1);
            H.Direct();
            sum = sum * 5 + H.Use2(H.Make(45), H.Pass(a0));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                H.Next();
            }
            finally
            {
                H.Next();
                try
                {
                    try
                    {
                        x1 = H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63)));
                    }
                    catch (InvalidOperationException)
                    {
                        H.Sort();
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(a0) != 10)
                    {
                        for (int i3 = 0; i3 < 3; i3++)
                        {
                            Pair p4 = H.MakePair(H.Make(sum & 63), x1);
                            H.Direct();
                            Pair p5 = H.MakePair((H.Rnd(2) == 0 ? a0 : H.Make(sum & 63)), p4.B);
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use2(x1, x1);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        else
                        {
                            object x6 = H.Make(sum & 63);
                        }
                        sum = sum * 5 + H.Use(a0);
                        Pair p7 = H.MakePair(x1, a0);
                        H.Sort();
                    }
                    catch (E2) when (H.Use(x1) != 27)
                    {
                        object x8 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                        sum = sum * 5 + H.Use2(H.Make(23), H.Make(sum & 63));
                    }
                    catch (Exception)
                    {
                        H.Sort();
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    Pair p9 = H.MakePair(x1, x1);
                    H.Direct();
                }
                catch (E2)
                {
                    Pair p10 = H.MakePair(H.Make(sum & 63), a0);
                    sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Pass(H.Pass(H.Make(0)))));
                    throw;
                }
                catch (Exception)
                {
                    H.Act();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Sort();
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            H.Direct();
            Pair p11 = H.MakePair(H.Make(sum & 63), x1);
            sum = sum * 5 + H.Use2(a0, H.Func());
            a0 = H.Func();
            object x12 = Array.Find(H.Pairs, H.Find).Item1;
            a0 = H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(58) : H.Make(11)) : H.Pass(H.Make(sum & 63))));
            sum = sum * 5 + H.Use2(p11.A, H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                object x3 = a0;
                sum = sum * 5 + H.Use(x1);
            }
            catch (E2)
            {
                Pair p4 = H.MakePair(H.Pass(H.Func()), x1);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)))), H.Make(sum & 63));
                        C10.Touch();
                    }
                    finally
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(85));
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                            }
                            finally
                            {
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                        }
                        sum = sum * 5 + H.Use2(x1, H.Pass((H.Rnd(2) == 0 ? H.Make(33) : H.Pass(H.Make(83)))));
                    }
                    H.Next();
                    if (H.Rnd(3) == 0)
                    {
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Func()));
                            sum = sum * 5 + H.Use(x1);
                            Pair p6 = H.MakePair(a0, x1);
                            a0 = Array.Find(H.Pairs, H.Find).Item1;
                            Array.Sort(H.Two, H.Cmp);
                        }
                        GC.Collect();
                    }
                    Pair p7 = H.MakePair(a0, x1);
                }
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
            H.Next();
            C3.Touch();
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(82) : x1), H.Make(55));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                GC.Collect();
                H.Next();
            }
            finally
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
            }
            GC.Collect();
            for (int i4 = 0; i4 < 2; i4++)
            {
                object x5 = x2;
                Array.Sort(H.Two, H.Cmp);
                object x6 = x2;
                sum = sum * 5 + H.Use2(H.Make(61), H.Func());
            }
            if (H.Rnd(3) == 0)
            {
                Pair p7 = H.MakePair(H.Make(45), x1);
                if (H.Rnd(3) == 0)
                {
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                H.Direct();
                                p7 = H.MakePair(a0, H.Make(sum & 63));
                            }
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                            }
                            else
                            {
                                a0 = Array.Find(H.Pairs, H.Find).Item1;
                            }
                            x1 = Array.Find(H.Pairs, H.Find).Item1;
                        }
                        catch (E2)
                        {
                            a0 = H.Make(28);
                            sum = sum * 5 + H.Use(x2);
                        }
                        Pair p10 = H.MakePair((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(96)))), a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                    x1 = H.Func();
                }
                H.Next();
            }
            x1 = H.Make(43);
            object x11 = H.Make(sum & 63);
            object x12 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(x2, H.Make(11));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    try
                    {
                        Pair p5 = H.MakePair(H.Make(sum & 63), a0);
                        if (H.Rnd(3) == 0)
                        {
                            object x6 = a0;
                            try
                            {
                                a0 = x1;
                                sum = sum * 5 + H.Use(x6);
                            }
                            finally
                            {
                                x6 = H.Make(54);
                                object x7 = null;
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            H.Direct();
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            x1 = H.Make(64);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            object x8 = a0;
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(null, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use2(x1, x1);
                    }
                    H.Next();
                    try
                    {
                        try
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Next();
                            }
                            catch (E2)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(82));
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                        }
                        finally
                        {
                            x1 = H.Func();
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    finally
                    {
                        x1 = H.Make(28);
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                    a0 = H.Func();
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                }
                object x9 = H.Pass(H.Make(sum & 63));
                object x10 = Array.Find(H.Pairs, H.Find).Item1;
                Pair p11 = H.MakePair(x9, x9);
                Pair p12 = H.MakePair(H.Make(sum & 63), x10);
            }
            object x13 = H.Pass(a0);
            GC.Collect();
            a0 = x1;
            H.Next();
            x1 = (H.Rnd(2) == 0 ? H.Pass(H.Make(83)) : x13);
            object x14 = H.Make(99);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        Array.Sort(H.Two, H.Cmp);
                    }
                    else
                    {
                        Pair p3 = H.MakePair(H.Pass(H.Make(45)), a0);
                    }
                    Pair p4 = H.MakePair(H.Make(sum & 63), a0);
                    return sum;
                }
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
            }
            try
            {
                a0 = H.Make(sum & 63);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException) when (H.Use(x1) != 4)
            {
                try
                {
                    try
                    {
                        x1 = H.Make(58);
                    }
                    catch (Exception) when (H.Use(a0) != 57)
                    {
                        try
                        {
                            object x5 = H.Make(sum & 63);
                        }
                        catch (InvalidOperationException)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                a0 = x1;
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                                GC.WaitForPendingFinalizers();
                            }
                            catch (E2)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Sort();
                        Pair p6 = H.MakePair((H.Rnd(2) == 0 ? a0 : H.Make(sum & 63)), x1);
                        sum = sum * 5 + H.Use2(a0, H.Make(50));
                    }
                    catch (Exception)
                    {
                        C12.Touch();
                        sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Func())), a0);
                    }
                    GC.Collect();
                    Pair p7 = H.MakePair(H.Pass(a0), a0);
                }
                finally
                {
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x1);
            H.Next();
            C0.Touch();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    H.Next();
                    if (H.Rnd(3) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                GC.Collect();
                                continue;
                            }
                            break;
                        }
                        object x5 = H.Make(47);
                        Pair p6 = H.MakePair(H.Make(sum & 63), x2);
                    }
                    break;
                }
                GC.Collect();
                return sum;
            }
            else
            {
                for (int i7 = 0; i7 < 3; i7++)
                {
                    a0 = H.Func();
                    Pair p8 = H.MakePair(x1, a0);
                    try
                    {
                        object x9 = H.Make(sum & 63);
                        GC.WaitForPendingFinalizers();
                    }
                    catch (Exception) when (H.Use(x2) != 13)
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                    try
                    {
                        object x10 = H.Make(89);
                        try
                        {
                            try
                            {
                                object x11 = Array.Find(H.Pairs, H.Find).Item1;
                                x3 = H.Func();
                                H.Act();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x10);
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)) : H.Make(90)));
                            }
                            C10.Touch();
                        }
                        catch (Exception)
                        {
                            object x12 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(H.Make(87), H.Make(sum & 63));
                        }
                        for (int i13 = 0; i13 < 2; i13++)
                        {
                            try
                            {
                                p8 = H.MakePair(a0, H.Make(sum & 63));
                                H.Next();
                                sum = sum * 5 + H.Use2(x3, H.Make(6));
                                H.Direct();
                            }
                            catch (Exception) when (H.Use(x2) != 50)
                            {
                                a0 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(80) : H.Make(sum & 63)) : H.Make(sum & 63));
                                object x14 = H.Pass(H.Make(40));
                                sum = sum * 5 + H.Use(p8.A);
                            }
                            H.Direct();
                            H.Next();
                            sum = sum * 5 + H.Use(x3);
                        }
                    }
                    finally
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                    }
                    GC.Collect();
                }
                x2 = H.Make(sum & 63);
            }
            C1.Touch();
            Array.Sort(H.Two, H.Cmp);
            object x15 = Array.Find(H.Pairs, H.Find).Item1;
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(sum & 63);
            for (int i5 = 0; i5 < 3; i5++)
            {
                H.Next();
                H.Sort();
                try
                {
                    a0 = H.Pass(H.Make(sum & 63));
                    Array.Sort(H.Two, H.Cmp);
                    H.Next();
                }
                catch (E2)
                {
                    try
                    {
                        object x6 = H.Pass(H.Make(97));
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(H.Make(57), H.Make(52));
                            H.Direct();
                            H.Next();
                        }
                        catch (Exception) when (H.Use(x4) != 29)
                        {
                            sum = sum * 5 + H.Use2(H.Make(94), H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use2(null, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        GC.Collect();
                        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Func() : H.Make(45)));
                        throw;
                    }
                    H.Direct();
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x7 = H.Pass(H.Make(50));
                                H.Act();
                            }
                            else
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, Array.Find(H.Pairs, H.Find).Item1);
                                x1 = H.Make(37);
                            }
                            finally
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Sort();
                            try
                            {
                                Pair p9 = H.MakePair(x4, x4);
                                x1 = H.Func();
                                Pair p10 = H.MakePair(x1, a0);
                                H.Next();
                            }
                            catch (Exception) when (H.Use(x2) != 53)
                            {
                                object x11 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(a0, H.Func());
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception) when (H.Use(x1) != 48)
                        {
                            Pair p12 = H.MakePair(H.Make(sum & 63), x1);
                            sum = sum * 5 + H.Use(x2);
                        }
                        C6.Touch();
                        a0 = H.Make(sum & 63);
                        object x13 = H.Func();
                        break;
                    }
                    sum = sum * 5 + H.Use(x4);
                    throw;
                }
                catch (Exception)
                {
                    H.Act();
                    sum = sum * 5 + H.Use(x4);
                }
                H.Next();
                H.Next();
                sum = sum * 5 + H.Use(x4);
            }
            Pair p14 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
            C6.Touch();
            Pair p15 = H.MakePair(x4, x1);
            H.Next();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            a0 = H.Func();
            try
            {
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                sum = sum * 5 + H.Use2(x2, H.Make(27));
                H.Next();
                C7.Touch();
            }
            catch (Exception) when (H.Use(a0) != 31)
            {
                H.Next();
                sum = sum * 5 + H.Use2(x1, H.Pass(a0));
            }
            GC.Collect();
            a0 = H.Make(sum & 63);
            H.Next();
            if (H.Rnd(2) == 0)
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            H.Direct();
                            try
                            {
                                GC.Collect();
                                C10.Touch();
                            }
                            catch (E1)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), null);
                            }
                            catch (Exception)
                            {
                                Pair p4 = H.MakePair(H.Pass(H.Pass(H.Make(54))), x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                        }
                        finally
                        {
                            try
                            {
                                object x5 = Array.Find(H.Pairs, H.Find).Item1;
                                object x6 = H.Func();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(a0, x2);
                                object x7 = x1;
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Direct();
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x2);
                        Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                    }
                    x2 = x2;
                    object x9 = H.Make(64);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    H.Sort();
                    x2 = (H.Rnd(2) == 0 ? H.Make(43) : x1);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    Pair p10 = H.MakePair(H.Func(), a0);
                    sum = sum * 5 + H.Use2(x2, x2);
                }
                H.Direct();
            }
            else
            {
                x2 = H.Make(18);
            }
            x2 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            object x5 = H.Func();
            sum = sum * 5 + H.Use2(H.Pass(H.Make(25)), H.Make(sum & 63));
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Act();
            if (H.Rnd(2) == 0)
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        x1 = x1;
                        continue;
                    }
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(85));
                                x1 = H.Func();
                                Pair p4 = H.MakePair(H.Func(), x2);
                                H.Act();
                            }
                            catch (E2)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                x1 = H.Make(9);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                object x5 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2) when (H.Use(a0) != 52)
                        {
                            sum = sum * 5 + H.Use2(a0, a0);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        C2.Touch();
                    }
                    catch (E1)
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                H.Next();
                                C11.Touch();
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Direct();
                            x2 = a0;
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            object x6 = H.Make(sum & 63);
                            x1 = H.Func();
                            sum = sum * 5 + H.Use2(H.Make(46), H.Pass(H.Pass(H.Make(sum & 63))));
                        }
                        x2 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(a0, H.Pass(null));
                    }
                    catch (Exception)
                    {
                        x2 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x2);
                    }
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    object x7 = H.Make(80);
                    Pair p8 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                    sum = sum * 5 + H.Use2(x2, H.Func());
                }
                Array.Sort(H.Two, H.Cmp);
                Pair p9 = H.MakePair(H.Make(sum & 63), a0);
                sum = sum * 5 + H.Use2(p9.B, H.Func());
            }
            else
            {
                Pair p10 = H.MakePair(H.Make(80), a0);
            }
            sum = sum * 5 + H.Use(x2);
            object x11 = H.Make(sum & 63);
            Pair p12 = H.MakePair(H.Make(81), x11);
            sum = sum * 5 + H.Use(x1);
            Pair p13 = H.MakePair(H.Make(31), x11);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                H.Act();
                C1.Touch();
            }
            finally
            {
                try
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x2);
                }
                catch (InvalidOperationException)
                {
                    a0 = x1;
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    x2 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                }
                try
                {
                    a0 = (H.Rnd(2) == 0 ? x1 : H.Make(64));
                    GC.WaitForPendingFinalizers();
                }
                catch (InvalidOperationException)
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(49));
                                x1 = H.Make(45);
                            }
                        }
                        catch (Exception)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Make(sum & 63)));
                        }
                        H.Direct();
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                                H.Sort();
                            }
                            finally
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(x3);
                            }
                            H.Direct();
                        }
                        catch (E1) when (H.Use(a0) != 25)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        catch (Exception) when (H.Use(x2) != 14)
                        {
                            x1 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        H.Next();
                        try
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                Pair p7 = H.MakePair(H.Func(), a0);
                                object x8 = H.Make(45);
                                H.Next();
                                H.Next();
                                H.Next();
                            }
                            a0 = null;
                            sum = sum * 5 + H.Use(x3);
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Make(78) : H.Make(80)));
                            x3 = H.Make(99);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        object x9 = H.Make(18);
                        object x10 = Array.Find(H.Pairs, H.Find).Item1;
                    }
                    a0 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use2(x3, H.Pass(H.Make(sum & 63)));
                }
                catch (Exception)
                {
                    Pair p11 = H.MakePair(x2, a0);
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(8) : H.Pass(H.Func())), H.Make(78));
                }
                H.Next();
                sum = sum * 5 + H.Use(x3);
            }
            GC.Collect();
            object x12 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(78) : H.Pass(H.Make(83))));
            sum = sum * 5 + H.Use(x2);
            H.Act();
            GC.Collect();
            object x13 = H.Make(58);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            H.Direct();
            try
            {
                x1 = H.Make(sum & 63);
                for (int i4 = 0; i4 < 2; i4++)
                {
                    object x5 = H.Pass((H.Rnd(2) == 0 ? H.Make(54) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(28))));
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use(x5);
                            sum = sum * 5 + H.Use(a0);
                        }
                        else
                        {
                            try
                            {
                                Pair p6 = H.MakePair(H.Make(57), x5);
                            }
                            finally
                            {
                                object x7 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(a0) : Array.Find(H.Pairs, H.Find).Item1), H.Func());
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x1, null);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            Pair p9 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : H.Pass(H.Make(71))), x1);
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(x5);
                                H.Sort();
                                object x10 = H.Pass(H.Make(25));
                            }
                            else
                            {
                                H.Direct();
                                p9 = H.MakePair(x1, x5);
                            }
                            if (H.Rnd(2) == 0)
                            {
                                Pair p11 = H.MakePair(a0, a0);
                                p9 = H.MakePair(x2, H.Func());
                                sum = sum * 5 + H.Use(x2);
                                break;
                            }
                            else
                            {
                                H.Direct();
                            }
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.Collect();
                    H.Next();
                }
                if (H.Rnd(2) == 0)
                {
                    Pair p12 = H.MakePair(H.Make(81), x1);
                    H.Next();
                    H.Next();
                }
                else
                {
                    H.Act();
                }
                H.Next();
            }
            catch (E2)
            {
                x2 = H.Func();
                sum = sum * 5 + H.Use(x2);
            }
            C4.Touch();
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use(x2);
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
            a0 = H.Make(sum & 63);
            if (H.Rnd(3) == 0)
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    try
                    {
                        H.Next();
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            try
                            {
                                H.Act();
                                C14.Touch();
                                sum = sum * 5 + H.Use(x2);
                                H.Sort();
                            }
                            catch (InvalidOperationException)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(H.Make(8), H.Pass(H.Make(sum & 63)));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(x2, x2);
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                throw;
                            }
                            H.Direct();
                        }
                        C7.Touch();
                    }
                    catch (E2)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception) when (H.Use(x1) != 7)
                    {
                        try
                        {
                            x2 = H.Make(49);
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(x1);
                            H.Direct();
                            sum = sum * 5 + H.Use(x2);
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(a0, H.Make(27));
                    }
                    x1 = H.Make(54);
                    sum = sum * 5 + H.Use2(a0, H.Make(89));
                    object x6 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(a0, H.Make(54));
                }
                GC.WaitForPendingFinalizers();
            }
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            object x5 = H.Func();
            a0 = (H.Rnd(2) == 0 ? x2 : H.Make(77));
            sum = sum * 5 + H.Use(x5);
            x1 = H.Pass(H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? x3 : H.Func()));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            try
            {
                for (int i3 = 0; i3 < 2; i3++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        H.Act();
                        try
                        {
                            a0 = x1;
                            for (int i4 = 0; i4 < 3; i4++)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(39));
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? x1 : H.Func()));
                            }
                        }
                        finally
                        {
                            try
                            {
                                Pair p5 = H.MakePair(a0, a0);
                                Pair p6 = H.MakePair((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : (H.Rnd(2) == 0 ? H.Pass(H.Make(53)) : H.Func())), a0);
                                H.Direct();
                            }
                            catch (InvalidOperationException)
                            {
                                Pair p7 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                                sum = sum * 5 + H.Use2(H.Make(62), H.Func());
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x8 = null;
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            Pair p9 = H.MakePair(H.Make(98), a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.Collect();
                        for (int i10 = 0; i10 < 2; i10++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? x1 : H.Make(97))), x1);
                            }
                            catch (Exception) when (H.Use(x1) != 32)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            x1 = H.Func();
                            x1 = H.Func();
                        }
                    }
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(a0);
                }
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        a0 = H.Func();
                        sum = sum * 5 + H.Use(a0);
                        H.Direct();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use2(x1, x1);
                        x1 = H.Make(80);
                        sum = sum * 5 + H.Use2(a0, H.Func());
                    }
                    H.Act();
                    object x11 = H.Pass(a0);
                    continue;
                }
            }
            catch (InvalidOperationException)
            {
                object x12 = H.Pass(H.Make(sum & 63));
                sum = sum * 5 + H.Use2(H.Pass(a0), H.Make(sum & 63));
            }
            catch (Exception)
            {
                a0 = H.Func();
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            H.Next();
            sum = sum * 5 + H.Use2(x1, H.Pass(a0));
            H.Sort();
            sum = sum * 5 + H.Use2(null, (H.Rnd(2) == 0 ? H.Make(29) : Array.Find(H.Pairs, H.Find).Item1));
            H.Direct();
            object x13 = H.Make(33);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                try
                {
                    H.Direct();
                    x2 = H.Make(sum & 63);
                }
                finally
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(79));
                    sum = sum * 5 + H.Use2(x2, H.Make(84));
                }
                H.Next();
            }
            catch (InvalidOperationException)
            {
                object x4 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63));
                try
                {
                    Pair p5 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                    H.Act();
                }
                catch (E2)
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(a0);
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(33));
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                H.Next();
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x4, H.Make(24));
                            }
                            C6.Touch();
                            try
                            {
                                object x6 = H.Pass(H.Func());
                            }
                            finally
                            {
                                x2 = H.Make(39);
                                C0.Touch();
                                sum = sum * 5 + H.Use(x2);
                            }
                            GC.Collect();
                            H.Direct();
                        }
                        finally
                        {
                            x1 = H.Pass(H.Make(sum & 63));
                            Pair p7 = H.MakePair(H.Make(29), x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                        object x8 = H.Pass(H.Make(62));
                    }
                    Pair p9 = H.MakePair(x1, a0);
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(x4, H.Func());
                    object x10 = x1;
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
                sum = sum * 5 + H.Use2(null, H.Func());
            }
            catch (Exception)
            {
                object x11 = H.Make(84);
                sum = sum * 5 + H.Use2(x11, H.Make(5));
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            object x12 = Array.Find(H.Pairs, H.Find).Item1;
            Pair p13 = H.MakePair(x1, a0);
            Pair p14 = H.MakePair((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(8)) : H.Make(12)), x2);
            p13 = H.MakePair(a0, H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                try
                {
                    sum = sum * 5 + H.Use(x2);
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x2);
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            H.Next();
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(x2);
                                x1 = H.Make(sum & 63);
                                GC.WaitForPendingFinalizers();
                                continue;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                        H.Act();
                    }
                    finally
                    {
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use(x2);
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                x2 = H.Make(sum & 63);
                                Pair p6 = H.MakePair((H.Rnd(2) == 0 ? x1 : a0), a0);
                                x2 = H.Make(sum & 63);
                                x2 = H.Make(42);
                            }
                            if (H.Rnd(3) == 0)
                            {
                                Pair p7 = H.MakePair(H.Make(sum & 63), x1);
                                Pair p8 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, p7.A);
                            }
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                }
                catch (Exception)
                {
                    try
                    {
                        a0 = H.Pass(H.Func());
                        if (H.Rnd(2) == 0)
                        {
                            a0 = H.Make(8);
                            object x9 = H.Pass(H.Make(sum & 63));
                            break;
                        }
                        H.Act();
                    }
                    catch (E1)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(H.Make(sum & 63))));
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(a0) != 9)
                    {
                        sum = sum * 5 + H.Use2(H.Func(), Array.Find(H.Pairs, H.Find).Item1);
                        sum = sum * 5 + H.Use2(x1, H.Func());
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x2);
                }
                C11.Touch();
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                H.Next();
                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(11)));
            }
            GC.Collect();
            Pair p10 = H.MakePair((H.Rnd(2) == 0 ? H.Make(7) : H.Pass(H.Make(sum & 63))), x1);
            sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : H.Make(83)));
            sum = sum * 5 + H.Use(a0);
            object x11 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
            p10 = H.MakePair(x1, H.Make(sum & 63));
            sum = sum * 5 + H.Use2(x11, H.Make(32));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Act();
            x1 = H.Pass(H.Make(sum & 63));
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            H.Next();
                            Pair p4 = H.MakePair(H.Pass(x1), a0);
                        }
                        catch (E2)
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                object x6 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : x1);
                                x6 = H.Make(sum & 63);
                                H.Direct();
                            }
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                sum = sum * 5 + H.Use(x1);
                                a0 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(a0);
                                object x8 = H.Make(sum & 63);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                    }
                    H.Next();
                    Pair p9 = H.MakePair(a0, x1);
                }
                try
                {
                    Pair p10 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                    object x11 = H.Make(25);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (E1)
                {
                    object x12 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : x1);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
            }
            try
            {
                if (H.Rnd(2) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                    a0 = Array.Find(H.Pairs, H.Find).Item1;
                }
                H.Direct();
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                sum = sum * 5 + H.Use(a0);
            }
        }
        sum = sum * 5 + H.Use2(x1, H.Make(65));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.Collect();
            for (int i5 = 0; i5 < 3; i5++)
            {
                sum = sum * 5 + H.Use2(x3, x3);
                try
                {
                    sum = sum * 5 + H.Use(x3);
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        try
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(x2, H.Make(22));
                            try
                            {
                                Pair p7 = H.MakePair(H.Make(87), a0);
                                H.Next();
                                object x8 = H.Pass(x2);
                                GC.Collect();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(x3, H.Make(95));
                                sum = sum * 5 + H.Use2(x1, a0);
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(5));
                            }
                            GC.Collect();
                        }
                        catch (InvalidOperationException) when (H.Use(a0) != 12)
                        {
                            x3 = H.Make(sum & 63);
                            Pair p9 = H.MakePair(H.Pass(H.Make(50)), x3);
                            sum = sum * 5 + H.Use(x3);
                        }
                        catch (Exception) when (H.Use(x3) != 32)
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Direct();
                        object x10 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x10, Array.Find(H.Pairs, H.Find).Item1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1) when (H.Use(x1) != 56)
                {
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                catch (Exception)
                {
                    Pair p11 = H.MakePair(H.Func(), a0);
                    sum = sum * 5 + H.Use(a0);
                }
                Pair p12 = H.MakePair(H.Pass(H.Func()), x2);
                sum = sum * 5 + H.Use2(H.Make(21), H.Make(60));
                x3 = H.Make(sum & 63);
            }
            sum = sum * 5 + H.Use(a0);
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use2(x1, H.Pass(x3));
            x1 = H.Func();
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : x3), (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(98) : H.Make(82)) : H.Make(93)) : x2));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = x1;
            x2 = x2;
            for (int i6 = 0; i6 < 3; i6++)
            {
                H.Next();
                sum = sum * 5 + H.Use(x1);
                Pair p7 = H.MakePair(x5, x2);
            }
            try
            {
                H.Next();
                C1.Touch();
            }
            catch (E2)
            {
                try
                {
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x5);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            x2 = H.Make(sum & 63);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                        }
                        C2.Touch();
                        sum = sum * 5 + H.Use2(H.Make(50), H.Make(sum & 63));
                        C0.Touch();
                    }
                    catch (E1)
                    {
                        Pair p8 = H.MakePair(H.Pass(H.Make(57)), x1);
                        sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? H.Make(13) : H.Pass(null)));
                    }
                    H.Next();
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Func()));
                        object x9 = Array.Find(H.Pairs, H.Find).Item1;
                        H.Sort();
                        GC.WaitForPendingFinalizers();
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x5);
                        x2 = (H.Rnd(2) == 0 ? H.Make(6) : x5);
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                    }
                    H.Sort();
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use(a0);
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    try
                    {
                        Pair p10 = H.MakePair(x5, x3);
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use2(a0, a0);
                            H.Next();
                            a0 = H.Make(sum & 63);
                            return sum;
                        }
                        else
                        {
                            p10 = H.MakePair(x3, a0);
                            sum = sum * 5 + H.Use(x2);
                        }
                        x3 = H.Make(24);
                        GC.Collect();
                    }
                    catch (E1)
                    {
                        object x11 = H.Func();
                        Pair p12 = H.MakePair(H.Make(sum & 63), x5);
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        H.Direct();
                        H.Act();
                        sum = sum * 5 + H.Use(x3);
                        throw;
                    }
                    Pair p13 = H.MakePair(H.Make(15), a0);
                    sum = sum * 5 + H.Use2(x1, H.Func());
                }
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                H.Direct();
                GC.Collect();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
            }
            object x14 = H.Pass(H.Make(92));
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                try
                {
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    sum = sum * 5 + H.Use(a0);
                    object x5 = H.Make(sum & 63);
                    GC.Collect();
                }
                catch (E2) when (H.Use(a0) != 36)
                {
                    H.Next();
                    sum = sum * 5 + H.Use2(H.Make(52), H.Func());
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    try
                    {
                        try
                        {
                            object x6 = H.Func();
                            x1 = H.Make(sum & 63);
                            H.Direct();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                object x7 = H.Make(sum & 63);
                                H.Act();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                C8.Touch();
                                a0 = H.Make(42);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                a0 = H.Make(sum & 63);
                                H.Direct();
                                sum = sum * 5 + H.Use(x1);
                            }
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(59));
                        }
                        try
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                H.Direct();
                                a0 = H.Make(18);
                                Pair p9 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), x1);
                                p9 = H.MakePair(x2, p9.B);
                            }
                            H.Sort();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(x1, H.Make(68));
                            x1 = H.Func();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use2(x2, x2);
                        H.Next();
                        sum = sum * 5 + H.Use2(H.Func(), a0);
                    }
                    catch (Exception) when (H.Use(a0) != 33)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Make(23), a0);
                        throw;
                    }
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Func()));
                }
                GC.Collect();
                object x10 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(x2, H.Func());
                Pair p11 = H.MakePair(H.Make(sum & 63), x1);
                a0 = H.Make(sum & 63);
            }
            sum = sum * 5 + H.Use(x1);
            object x12 = H.Make(sum & 63);
            x12 = (H.Rnd(2) == 0 ? x1 : H.Make(sum & 63));
            object x13 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(H.Func(), a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                x2 = Array.Find(H.Pairs, H.Find).Item1;
                GC.WaitForPendingFinalizers();
            }
            catch (Exception)
            {
                object x5 = H.Pass(H.Make(sum & 63));
                object x6 = H.Pass(H.Make(3));
                sum = sum * 5 + H.Use(x3);
            }
            GC.Collect();
            try
            {
                try
                {
                    x3 = H.Make(43);
                    Array.Sort(H.Two, H.Cmp);
                    x2 = H.Make(sum & 63);
                }
                catch (InvalidOperationException)
                {
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                    throw;
                }
                H.Act();
                for (int i7 = 0; i7 < 3; i7++)
                {
                    a0 = H.Make(68);
                    sum = sum * 5 + H.Use(a0);
                }
                try
                {
                    try
                    {
                        H.Direct();
                        object x8 = x2;
                        H.Act();
                    }
                    catch (Exception)
                    {
                        object x9 = H.Make(sum & 63);
                        object x10 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                    }
                    object x11 = H.Make(35);
                    H.Sort();
                }
                catch (E1) when (H.Use(a0) != 28)
                {
                    Pair p12 = H.MakePair(H.Pass(H.Func()), x1);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
                H.Direct();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use(x3);
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                throw;
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            object x13 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use(a0);
            object x14 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(x1, null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x1 = H.Make(sum & 63);
            try
            {
                x1 = H.Make(33);
                try
                {
                    GC.Collect();
                    H.Next();
                }
                finally
                {
                    object x4 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : x2);
                    GC.Collect();
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                try
                {
                    sum = sum * 5 + H.Use2(H.Make(90), H.Make(sum & 63));
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                    H.Act();
                }
                catch (E1)
                {
                    Pair p5 = H.MakePair(H.Pass(x1), a0);
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception) when (H.Use(a0) != 5)
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            GC.Collect();
                        }
                        H.Direct();
                    }
                    finally
                    {
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            GC.Collect();
                            object x7 = x1;
                            sum = sum * 5 + H.Use(x7);
                        }
                        sum = sum * 5 + H.Use2(H.Make(78), H.Pass(H.Pass(H.Pass(H.Make(50)))));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : a0));
                }
                H.Direct();
            }
            catch (E1) when (H.Use(x1) != 5)
            {
                if (H.Rnd(2) == 0)
                {
                    H.Act();
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        try
                        {
                            try
                            {
                                H.Act();
                                sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                H.Act();
                                Pair p9 = H.MakePair(x2, x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Act();
                            H.Sort();
                            Array.Sort(H.Two, H.Cmp);
                            GC.WaitForPendingFinalizers();
                        }
                        catch (InvalidOperationException)
                        {
                            H.Next();
                            object x10 = H.Func();
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Next();
                        object x11 = Array.Find(H.Pairs, H.Find).Item1;
                        x1 = H.Func();
                        object x12 = a0;
                    }
                }
                else
                {
                    sum = sum * 5 + H.Use2(H.Make(51), H.Make(21));
                    H.Direct();
                }
                sum = sum * 5 + H.Use2(x2, H.Func());
            }
            catch (Exception) when (H.Use(a0) != 6)
            {
                object x13 = H.Func();
                object x14 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            C14.Touch();
            sum = sum * 5 + H.Use(a0);
            x1 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            x2 = H.Pass(H.Make(sum & 63));
            object x5 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : x1);
            Pair p6 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
            for (int i7 = 0; i7 < 2; i7++)
            {
                sum = sum * 5 + H.Use(a0);
                C4.Touch();
                sum = sum * 5 + H.Use(x5);
                try
                {
                    sum = sum * 5 + H.Use(x5);
                    GC.WaitForPendingFinalizers();
                }
                catch (E2)
                {
                    try
                    {
                        x2 = H.Pass(H.Make(15));
                        object x8 = H.Func();
                        x8 = H.Make(60);
                    }
                    catch (InvalidOperationException) when (H.Use(x3) != 26)
                    {
                        Pair p9 = H.MakePair(H.Make(86), p6.B);
                        sum = sum * 5 + H.Use2(H.Make(32), H.Pass(H.Func()));
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            x2 = H.Make(sum & 63);
                        }
                        else
                        {
                            try
                            {
                                C7.Touch();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(x5, Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use2(x5, null);
                                sum = sum * 5 + H.Use(p6.A);
                            }
                            catch (Exception)
                            {
                                Pair p10 = H.MakePair(x3, x2);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                        }
                        object x11 = H.Make(28);
                        sum = sum * 5 + H.Use(p6.B);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x5);
                    sum = sum * 5 + H.Use(x5);
                }
                GC.Collect();
                GC.Collect();
            }
            sum = sum * 5 + H.Use2(x1, H.Func());
            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            object x12 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(x2));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                Pair p5 = H.MakePair(x1, x3);
                H.Next();
            }
            finally
            {
                if (H.Rnd(3) == 0)
                {
                    object x6 = H.Make(sum & 63);
                }
                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
            }
            for (int i7 = 0; i7 < 3; i7++)
            {
                for (int i8 = 0; i8 < 2; i8++)
                {
                    H.Act();
                    GC.Collect();
                }
                H.Next();
                object x9 = x1;
                x3 = H.Pass(H.Func());
                H.Direct();
            }
            for (int i10 = 0; i10 < 3; i10++)
            {
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(x2, H.Make(16));
                Pair p11 = H.MakePair(H.Make(26), x1);
            }
            H.Direct();
            sum = sum * 5 + H.Use(x3);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(H.Func(), H.Make(50));
            try
            {
                x1 = H.Func();
                try
                {
                    object x3 = x1;
                    H.Direct();
                }
                finally
                {
                    H.Sort();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Act();
                GC.Collect();
            }
            catch (E1)
            {
                try
                {
                    object x4 = x1;
                    sum = sum * 5 + H.Use2(H.Pass(x4), H.Make(sum & 63));
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        try
                        {
                            a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                            GC.Collect();
                        }
                        catch (InvalidOperationException) when (H.Use(a0) != 55)
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                        }
                        C9.Touch();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use(a0);
                        try
                        {
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x6 = H.Make(sum & 63);
                                H.Direct();
                            }
                            H.Next();
                        }
                        finally
                        {
                            try
                            {
                                a0 = H.Func();
                                GC.Collect();
                                C2.Touch();
                            }
                            catch (E1) when (H.Use(x1) != 56)
                            {
                                object x7 = x1;
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                sum = sum * 5 + H.Use(a0);
                                x1 = H.Func();
                                Pair p9 = H.MakePair(H.Func(), a0);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                object x10 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            catch (Exception)
            {
                a0 = x1;
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            sum = sum * 5 + H.Use(a0);
            object x11 = Array.Find(H.Pairs, H.Find).Item1;
            a0 = H.Func();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Next();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(H.Make(28), Array.Find(H.Pairs, H.Find).Item1);
            for (int i3 = 0; i3 < 3; i3++)
            {
                sum = sum * 5 + H.Use(a0);
                object x4 = (H.Rnd(2) == 0 ? H.Make(79) : (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)) : H.Make(sum & 63)));
            }
            try
            {
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
            catch (Exception)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    Array.Sort(H.Two, H.Cmp);
                    H.Next();
                    if (H.Rnd(3) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(a0);
                        }
                        else
                        {
                            H.Act();
                        }
                        try
                        {
                            object x6 = x1;
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                                object x7 = H.Pass(H.Make(sum & 63));
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                x1 = H.Make(99);
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            H.Sort();
                            a0 = Array.Find(H.Pairs, H.Find).Item1;
                        }
                        catch (InvalidOperationException)
                        {
                            Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                            try
                            {
                                object x9 = H.Func();
                                H.Next();
                            }
                            catch (Exception) when (H.Use(x1) != 47)
                            {
                                object x10 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            sum = sum * 5 + H.Use2(x1, H.Make(56));
                        }
                    }
                }
                object x11 = H.Pass(H.Make(60));
                sum = sum * 5 + H.Use2(H.Make(58), Array.Find(H.Pairs, H.Find).Item1);
            }
            H.Act();
            H.Direct();
        }
        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(66) : H.Make(93)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            x1 = a0;
            try
            {
                Pair p5 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Pass(H.Make(52)))), x2);
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use2(x3, H.Pass(H.Make(sum & 63)));
                sum = sum * 5 + H.Use2(x1, x3);
            }
            catch (Exception)
            {
                try
                {
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        sum = sum * 5 + H.Use(x1);
                        GC.Collect();
                    }
                    H.Direct();
                }
                finally
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(x3);
                }
                H.Direct();
                sum = sum * 5 + H.Use(x2);
            }
            H.Direct();
            try
            {
                Array.Sort(H.Two, H.Cmp);
                H.Next();
                object x7 = H.Make(96);
                H.Next();
            }
            finally
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x3);
            }
            GC.WaitForPendingFinalizers();
            Array.Sort(H.Two, H.Cmp);
            for (int i8 = 0; i8 < 2; i8++)
            {
                for (int i9 = 0; i9 < 2; i9++)
                {
                    try
                    {
                        object x10 = H.Make(64);
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                Pair p11 = H.MakePair(H.Make(50), a0);
                                H.Next();
                                C4.Touch();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), H.Make(sum & 63));
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Act();
                            break;
                        }
                        else
                        {
                            H.Sort();
                        }
                        object x12 = H.Make(sum & 63);
                        H.Direct();
                    }
                    catch (E1)
                    {
                        C12.Touch();
                        C8.Touch();
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use(x2);
                }
                sum = sum * 5 + H.Use2(x3, H.Pass(H.Make(52)));
                sum = sum * 5 + H.Use(a0);
                Pair p13 = H.MakePair(H.Pass(H.Make(sum & 63)), x2);
            }
            Pair p14 = H.MakePair((H.Rnd(2) == 0 ? x2 : a0), x3);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            GC.Collect();
            if (H.Rnd(3) == 0)
            {
                try
                {
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                GC.WaitForPendingFinalizers();
                                a0 = H.Make(68);
                                GC.Collect();
                            }
                            else
                            {
                                H.Act();
                                sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(sum & 63));
                            }
                            sum = sum * 5 + H.Use(x1);
                            object x5 = H.Make(sum & 63);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            object x6 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(H.Pass(H.Pass(x1)), H.Pass(x1));
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    H.Sort();
                }
                catch (InvalidOperationException) when (H.Use(a0) != 15)
                {
                    object x7 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use2(H.Make(7), H.Make(29));
                }
                catch (Exception)
                {
                    object x8 = x2;
                    x8 = a0;
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
                object x9 = H.Make(47);
                object x10 = H.Make(sum & 63);
            }
            object x11 = H.Pass(H.Make(4));
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F36(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            a0 = H.Pass(H.Pass(H.Make(52)));
            try
            {
                if (H.Rnd(2) == 0)
                {
                    x1 = a0;
                }
                else
                {
                    Pair p4 = H.MakePair(null, x2);
                }
                try
                {
                    try
                    {
                        Pair p5 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : (H.Rnd(2) == 0 ? H.Make(74) : H.Make(sum & 63)))), x2);
                        p5 = H.MakePair(a0, H.Make(87));
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            else
                            {
                                H.Direct();
                                object x6 = H.Make(33);
                            }
                            Pair p7 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                        }
                        catch (E2) when (H.Use(x2) != 56)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(p5.A);
                            }
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(p5.B);
                            throw;
                        }
                        catch (Exception)
                        {
                            H.Act();
                            sum = sum * 5 + H.Use2(x2, H.Pass(H.Func()));
                        }
                        C10.Touch();
                        C12.Touch();
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(61)) : x1));
                        object x8 = H.Make(52);
                        sum = sum * 5 + H.Use2(x2, H.Make(67));
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use2(x2, x2);
                    x1 = H.Pass(H.Pass(H.Make(94)));
                }
                catch (Exception)
                {
                    Pair p9 = H.MakePair(H.Make(47), x1);
                    p9 = H.MakePair(x2, (H.Rnd(2) == 0 ? x2 : H.Pass(H.Func())));
                    sum = sum * 5 + H.Use(x1);
                }
                C4.Touch();
                H.Next();
            }
            finally
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x2);
            }
            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
            sum = sum * 5 + H.Use(a0);
            H.Next();
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
        }
        sum = sum * 5 + H.Use2(a0, H.Make(68));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
            H.Direct();
            Pair p3 = H.MakePair((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()) : H.Make(29)), a0);
        }
        sum = sum * 5 + H.Use2(H.Make(43), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                a0 = H.Make(sum & 63);
                GC.Collect();
            }
            finally
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                    Pair p5 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                }
                else
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            a0 = Array.Find(H.Pairs, H.Find).Item1;
                            H.Direct();
                        }
                        catch (E1)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                x1 = H.Make(42);
                                GC.Collect();
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                H.Direct();
                                x1 = x3;
                                sum = sum * 5 + H.Use(a0);
                            }
                            Pair p6 = H.MakePair(x3, x3);
                            sum = sum * 5 + H.Use2(H.Make(30), H.Make(sum & 63));
                        }
                        sum = sum * 5 + H.Use2(x3, H.Make(98));
                        object x7 = Array.Find(H.Pairs, H.Find).Item1;
                    }
                    else
                    {
                        H.Act();
                        a0 = Array.Find(H.Pairs, H.Find).Item1;
                    }
                    if (H.Rnd(3) == 0)
                    {
                        Array.Sort(H.Two, H.Cmp);
                    }
                }
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            Array.Sort(H.Two, H.Cmp);
            object x8 = (H.Rnd(2) == 0 ? a0 : H.Make(48));
            try
            {
                try
                {
                    a0 = H.Func();
                    H.Direct();
                    H.Direct();
                }
                catch (E2)
                {
                    GC.WaitForPendingFinalizers();
                    Pair p9 = H.MakePair(H.Make(sum & 63), x3);
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : H.Pass(a0)), H.Func());
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                try
                {
                    for (int i10 = 0; i10 < 3; i10++)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            for (int i11 = 0; i11 < 3; i11++)
                            {
                                object x12 = H.Func();
                                object x13 = x2;
                                x2 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use(x12);
                            }
                            H.Act();
                            continue;
                        }
                        sum = sum * 5 + H.Use(x3);
                    }
                }
                catch (InvalidOperationException)
                {
                    Pair p14 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                    a0 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(H.Make(sum & 63))));
                }
                catch (Exception)
                {
                    H.Direct();
                    H.Next();
                    sum = sum * 5 + H.Use(x8);
                }
                GC.Collect();
                H.Act();
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(88)) : H.Make(41)), x8);
            }
            GC.WaitForPendingFinalizers();
            Pair p15 = H.MakePair(H.Make(80), x3);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                try
                {
                    try
                    {
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            object x6 = null;
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Direct();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(x6, x3);
                            }
                            object x7 = H.Pass(H.Make(73));
                            try
                            {
                                x3 = H.Make(72);
                                object x8 = H.Pass(x7);
                                sum = sum * 5 + H.Use(x8);
                                H.Next();
                            }
                            catch (E1) when (H.Use(x2) != 59)
                            {
                                x6 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x3);
                            }
                            H.Next();
                        }
                        H.Next();
                    }
                    catch (E2)
                    {
                        x1 = H.Pass(H.Func());
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    for (int i9 = 0; i9 < 3; i9++)
                    {
                        for (int i10 = 0; i10 < 3; i10++)
                        {
                            object x11 = x3;
                            sum = sum * 5 + H.Use2(a0, x2);
                            H.Direct();
                        }
                        a0 = null;
                    }
                    GC.WaitForPendingFinalizers();
                }
                finally
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            x2 = H.Func();
                            sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
                            try
                            {
                                object x12 = x3;
                                sum = sum * 5 + H.Use(x3);
                                C3.Touch();
                                GC.WaitForPendingFinalizers();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(a0);
                                GC.Collect();
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use2(x1, null);
                                throw;
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        else
                        {
                            Array.Sort(H.Two, H.Cmp);
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    finally
                    {
                        object x13 = H.Pass(H.Pass(H.Make(sum & 63)));
                        C3.Touch();
                        sum = sum * 5 + H.Use(x3);
                    }
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                }
                H.Act();
                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
            }
            else
            {
                x2 = H.Make(83);
            }
            H.Sort();
            H.Next();
            object x14 = H.Make(sum & 63);
            H.Direct();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x1);
            Array.Sort(H.Two, H.Cmp);
            x2 = H.Pass(H.Make(sum & 63));
            sum = sum * 5 + H.Use(x3);
            x2 = (H.Rnd(2) == 0 ? H.Pass(H.Func()) : H.Make(sum & 63));
            try
            {
                sum = sum * 5 + H.Use(a0);
                for (int i5 = 0; i5 < 3; i5++)
                {
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        try
                        {
                            try
                            {
                                x2 = H.Pass(H.Pass(H.Func()));
                                C14.Touch();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x3);
                                x2 = H.Make(74);
                                sum = sum * 5 + H.Use2(a0, H.Make(18));
                            }
                            if (H.Rnd(2) == 0)
                            {
                                H.Direct();
                            }
                            else
                            {
                                object x7 = H.Make(sum & 63);
                            }
                            C0.Touch();
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use2(x1, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            Pair p8 = H.MakePair(H.Make(89), a0);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            a0 = H.Pass(H.Make(38));
                            Pair p9 = H.MakePair((H.Rnd(2) == 0 ? x2 : H.Make(68)), x2);
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        GC.Collect();
                        Pair p10 = H.MakePair(x1, x3);
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                C5.Touch();
                            }
                        }
                        catch (Exception) when (H.Use(x1) != 53)
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(2));
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(24) : null), (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(44))) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(11))));
                        }
                        H.Act();
                    }
                    object x11 = (H.Rnd(2) == 0 ? H.Func() : H.Make(61));
                    x3 = H.Pass(H.Make(sum & 63));
                }
                object x12 = H.Make(sum & 63);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1)
            {
                x2 = x3;
                C13.Touch();
                sum = sum * 5 + H.Use2(x2, null);
            }
            GC.Collect();
            H.Direct();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x2);
            try
            {
                a0 = H.Make(0);
                H.Direct();
            }
            finally
            {
                H.Next();
                for (int i5 = 0; i5 < 2; i5++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        C9.Touch();
                        x3 = H.Make(sum & 63);
                    }
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                object x7 = H.Make(sum & 63);
                            }
                            catch (InvalidOperationException) when (H.Use(x3) != 41)
                            {
                                x3 = H.Func();
                                x3 = H.Func();
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception) when (H.Use(a0) != 11)
                            {
                                x1 = H.Pass(H.Pass(x2));
                                object x8 = (H.Rnd(2) == 0 ? x2 : H.Make(90));
                                sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(34));
                            }
                            H.Next();
                            H.Sort();
                        }
                        catch (E2) when (H.Use(x2) != 16)
                        {
                            object x9 = H.Pass(H.Make(sum & 63));
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            H.Act();
                            sum = sum * 5 + H.Use2(a0, H.Make(99));
                        }
                        C14.Touch();
                        sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(14)));
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                }
                sum = sum * 5 + H.Use(x3);
            }
            H.Next();
            x1 = x3;
            C5.Touch();
            a0 = H.Make(52);
            H.Next();
        }
        sum = sum * 5 + H.Use2(x2, H.Make(63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                object x4 = Array.Find(H.Pairs, H.Find).Item1;
                for (int i5 = 0; i5 < 2; i5++)
                {
                    try
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            H.Direct();
                            object x7 = H.Func();
                            try
                            {
                                x1 = (H.Rnd(2) == 0 ? x1 : H.Make(33));
                                H.Sort();
                                x2 = H.Make(15);
                            }
                            catch (E2)
                            {
                                x7 = H.Make(42);
                                H.Next();
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x7);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Func()));
                            }
                            H.Sort();
                        }
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            C12.Touch();
                            if (H.Rnd(2) == 0)
                            {
                                H.Direct();
                            }
                            else
                            {
                                H.Next();
                            }
                            try
                            {
                                x1 = x4;
                                sum = sum * 5 + H.Use(x4);
                                H.Direct();
                            }
                            finally
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(x1);
                            }
                            try
                            {
                                a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Func()));
                                object x9 = (H.Rnd(2) == 0 ? x2 : Array.Find(H.Pairs, H.Find).Item1);
                                object x10 = a0;
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(x4);
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(14), H.Make(5));
                            }
                            GC.Collect();
                            object x11 = H.Make(sum & 63);
                        }
                        sum = sum * 5 + H.Use(a0);
                        GC.Collect();
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x4);
                        throw;
                    }
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Make(62)));
                    x1 = H.Make(43);
                    a0 = x1;
                    H.Sort();
                }
                H.Act();
            }
            else
            {
                H.Next();
            }
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x2);
            H.Direct();
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            GC.Collect();
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x1);
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Sort();
                                GC.Collect();
                            }
                            catch (E1) when (H.Use(x2) != 16)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                object x5 = H.Func();
                                sum = sum * 5 + H.Use2(H.Make(39), (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? a0 : H.Make(23)) : Array.Find(H.Pairs, H.Find).Item1));
                            }
                        }
                        catch (Exception) when (H.Use(a0) != 52)
                        {
                            object x6 = H.Pass(a0);
                            if (H.Rnd(3) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                break;
                            }
                            else
                            {
                                H.Next();
                                GC.Collect();
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x2);
                    }
                    sum = sum * 5 + H.Use(x2);
                }
                continue;
            }
            x1 = H.Make(36);
            object x7 = H.Pass(H.Func());
            a0 = x2;
            H.Act();
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(x3, H.Pass(H.Func()));
            H.Sort();
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(sum & 63);
            a0 = H.Make(15);
            Pair p6 = H.MakePair(x1, a0);
            for (int i7 = 0; i7 < 2; i7++)
            {
                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                try
                {
                    H.Next();
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            p6 = H.MakePair(p6.B, H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1)));
                            break;
                        }
                        else
                        {
                            try
                            {
                                H.Direct();
                                x5 = H.Pass(x5);
                                object x9 = H.Make(13);
                                H.Act();
                            }
                            catch (Exception)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x3);
                            }
                        }
                    }
                    finally
                    {
                        for (int i10 = 0; i10 < 2; i10++)
                        {
                            sum = sum * 5 + H.Use(x2);
                            Pair p11 = H.MakePair((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : x5), p6.A);
                            H.Next();
                            object x12 = H.Make(sum & 63);
                        }
                        sum = sum * 5 + H.Use(x3);
                    }
                    C12.Touch();
                    H.Direct();
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use(x2);
                    object x13 = H.Make(21);
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    x1 = H.Make(4);
                    object x14 = H.Pass(p6.A);
                    sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                }
                GC.Collect();
                Pair p15 = H.MakePair(H.Make(sum & 63), x3);
                object x16 = a0;
                object x17 = H.Make(sum & 63);
            }
            object x18 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(x2, null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                object x5 = x2;
                try
                {
                    try
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use2(x1, a0);
                        H.Direct();
                    }
                    finally
                    {
                        if (H.Rnd(2) == 0)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            if (H.Rnd(3) == 0)
                            {
                                object x6 = H.Make(42);
                            }
                        }
                        else
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x5);
                                H.Act();
                                H.Act();
                                H.Next();
                            }
                            finally
                            {
                                C8.Touch();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Act();
                            object x7 = H.Make(sum & 63);
                        }
                        a0 = H.Pass(H.Make(89));
                        sum = sum * 5 + H.Use(x2);
                    }
                    C3.Touch();
                    try
                    {
                        try
                        {
                            Pair p8 = H.MakePair(H.Func(), x5);
                            object x9 = H.Make(sum & 63);
                            for (int i10 = 0; i10 < 2; i10++)
                            {
                                Pair p11 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                                a0 = H.Make(sum & 63);
                                H.Act();
                                sum = sum * 5 + H.Use(x9);
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        catch (InvalidOperationException)
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use2(x5, H.Pass(H.Make(sum & 63)));
                        }
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use2(H.Func(), H.Pass(x5));
                        }
                        x3 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x5, H.Func());
                        throw;
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(a0);
                    H.Act();
                }
                catch (E2)
                {
                    object x12 = H.Make(sum & 63);
                    object x13 = a0;
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass((H.Rnd(2) == 0 ? H.Make(17) : Array.Find(H.Pairs, H.Find).Item1)));
                GC.Collect();
            }
            catch (Exception)
            {
                Pair p14 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use(x2);
            }
            Pair p15 = H.MakePair(H.Make(63), x3);
            H.Sort();
            p15 = H.MakePair(x1, x3);
            GC.WaitForPendingFinalizers();
            H.Act();
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Direct();
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(x1);
                a0 = H.Make(52);
            }
            else
            {
                object x3 = H.Make(sum & 63);
                try
                {
                    a0 = a0;
                    try
                    {
                        sum = sum * 5 + H.Use(x3);
                        sum = sum * 5 + H.Use(x1);
                        H.Act();
                    }
                    finally
                    {
                        if (H.Rnd(2) == 0)
                        {
                            H.Sort();
                            sum = sum * 5 + H.Use(a0);
                        }
                        else
                        {
                            H.Direct();
                            x3 = a0;
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                }
                catch (InvalidOperationException)
                {
                    x3 = (H.Rnd(2) == 0 ? null : x1);
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                catch (Exception) when (H.Use(a0) != 55)
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x3);
                        sum = sum * 5 + H.Use(a0);
                        Pair p4 = H.MakePair(H.Pass(x1), x1);
                    }
                    else
                    {
                        Pair p5 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : H.Make(54)), x1);
                    }
                    sum = sum * 5 + H.Use(x3);
                }
                GC.Collect();
            }
            try
            {
                sum = sum * 5 + H.Use(x1);
                C12.Touch();
            }
            catch (E2)
            {
                object x6 = H.Func();
                sum = sum * 5 + H.Use(a0);
            }
            try
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception) when (H.Use(a0) != 21)
            {
                sum = sum * 5 + H.Use2(a0, H.Make(87));
                try
                {
                    GC.Collect();
                    H.Next();
                }
                catch (E1)
                {
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            C11.Touch();
                            GC.Collect();
                        }
                        finally
                        {
                            H.Act();
                            object x7 = a0;
                            sum = sum * 5 + H.Use2(a0, H.Make(17));
                        }
                        H.Act();
                        sum = sum * 5 + H.Use(a0);
                        H.Direct();
                    }
                    catch (Exception)
                    {
                        x1 = (H.Rnd(2) == 0 ? a0 : H.Func());
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                    H.Act();
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception) when (H.Use(x1) != 4)
                {
                    object x8 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(80));
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(a0));
            }
            H.Next();
            object x9 = x1;
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))), a0);
            try
            {
                try
                {
                    a0 = Array.Find(H.Pairs, H.Find).Item1;
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2) when (H.Use(a0) != 51)
                {
                    Pair p4 = H.MakePair((H.Rnd(2) == 0 ? null : (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(75))), a0);
                    try
                    {
                        H.Direct();
                        x1 = Array.Find(H.Pairs, H.Find).Item1;
                        H.Next();
                    }
                    finally
                    {
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                            }
                            else
                            {
                                H.Direct();
                                p4 = H.MakePair(a0, H.Pass(H.Make(sum & 63)));
                            }
                            object x6 = x1;
                            if (H.Rnd(3) == 0)
                            {
                                x6 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                                object x7 = x1;
                            }
                            else
                            {
                                x1 = (H.Rnd(2) == 0 ? H.Make(71) : (H.Rnd(2) == 0 ? H.Make(27) : a0));
                                a0 = (H.Rnd(2) == 0 ? H.Make(79) : H.Make(81));
                            }
                            H.Next();
                        }
                        H.Act();
                        sum = sum * 5 + H.Use2(H.Make(22), Array.Find(H.Pairs, H.Find).Item1);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                }
                H.Sort();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Make(60)), p3.B);
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            catch (Exception) when (H.Use(x1) != 11)
            {
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            H.Direct();
            GC.Collect();
            p3 = H.MakePair(a0, a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(a0);
            object x4 = H.Make(86);
            sum = sum * 5 + H.Use(x2);
            for (int i5 = 0; i5 < 2; i5++)
            {
                try
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (E2)
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            H.Next();
                        }
                        finally
                        {
                            H.Sort();
                            sum = sum * 5 + H.Use2(x1, H.Pass(H.Pass(H.Make(sum & 63))));
                        }
                        sum = sum * 5 + H.Use(x4);
                        sum = sum * 5 + H.Use(a0);
                        continue;
                    }
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(a0, H.Make(54));
                            }
                            finally
                            {
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Func(), x1);
                                sum = sum * 5 + H.Use2(a0, H.Make(9));
                            }
                            H.Next();
                            object x7 = H.Make(sum & 63);
                            H.Next();
                        }
                        catch (Exception)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        }
                        sum = sum * 5 + H.Use(x4);
                        H.Next();
                        x4 = a0;
                        x4 = x1;
                    }
                    sum = sum * 5 + H.Use2(x4, H.Func());
                }
                sum = sum * 5 + H.Use(a0);
                H.Next();
                C9.Touch();
            }
        }
        sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(a0)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Pair p4 = H.MakePair(H.Make(11), a0);
            object x5 = x1;
            x5 = H.Make(10);
            for (int i6 = 0; i6 < 3; i6++)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(p4.A);
            }
            try
            {
                x2 = H.Pass(H.Make(sum & 63));
                try
                {
                    Pair p7 = H.MakePair(H.Make(87), a0);
                    sum = sum * 5 + H.Use(x2);
                    H.Direct();
                }
                catch (Exception)
                {
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        x5 = (H.Rnd(2) == 0 ? H.Make(53) : H.Make(31));
                        Pair p9 = H.MakePair(H.Make(sum & 63), x1);
                        sum = sum * 5 + H.Use(x2);
                        x5 = H.Make(38);
                        try
                        {
                            for (int i10 = 0; i10 < 3; i10++)
                            {
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : Array.Find(H.Pairs, H.Find).Item1), Array.Find(H.Pairs, H.Find).Item1);
                                object x11 = H.Pass(H.Make(sum & 63));
                                x2 = H.Func();
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E2)
                        {
                            p4 = H.MakePair(a0, H.Func());
                            object x12 = p4.B;
                            sum = sum * 5 + H.Use2(x5, H.Pass(H.Make(sum & 63)));
                        }
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                Array.Sort(H.Two, H.Cmp);
                p4 = H.MakePair(a0, x5);
                sum = sum * 5 + H.Use(a0);
            }
            Array.Sort(H.Two, H.Cmp);
            x2 = H.Make(88);
            sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(87))), H.Func());
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    object x5 = H.Make(sum & 63);
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        try
                        {
                            x2 = H.Make(80);
                            H.Direct();
                        }
                        catch (InvalidOperationException)
                        {
                            object x7 = (H.Rnd(2) == 0 ? a0 : H.Pass(a0));
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(12)), H.Pass(H.Make(sum & 63)));
                            throw;
                        }
                        catch (Exception) when (H.Use(x2) != 26)
                        {
                            x2 = H.Make(32);
                            try
                            {
                                x5 = H.Make(65);
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                                H.Sort();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x5, H.Func());
                            }
                            catch (Exception)
                            {
                                object x8 = H.Make(74);
                                C11.Touch();
                                sum = sum * 5 + H.Use(x5);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        C10.Touch();
                        try
                        {
                            sum = sum * 5 + H.Use(x5);
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x5);
                        }
                        catch (Exception)
                        {
                            object x9 = Array.Find(H.Pairs, H.Find).Item1;
                            x9 = (H.Rnd(2) == 0 ? H.Pass(x9) : H.Pass(H.Make(sum & 63)));
                            sum = sum * 5 + H.Use(x5);
                        }
                        sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                    }
                }
            }
            H.Sort();
            sum = sum * 5 + H.Use(x1);
            Pair p10 = H.MakePair(H.Func(), a0);
            x1 = p10.A;
            a0 = H.Make(sum & 63);
            H.Act();
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x2);
            for (int i5 = 0; i5 < 2; i5++)
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    try
                    {
                        H.Direct();
                    }
                    finally
                    {
                        x2 = H.Pass(H.Pass(x2));
                        try
                        {
                            a0 = H.Make(sum & 63);
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x2);
                            GC.Collect();
                        }
                        catch (E2) when (H.Use(x2) != 53)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(x3);
                    }
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    GC.WaitForPendingFinalizers();
                    try
                    {
                        try
                        {
                            Pair p7 = H.MakePair(a0, x2);
                            try
                            {
                                sum = sum * 5 + H.Use(x3);
                                object x8 = H.Make(42);
                                sum = sum * 5 + H.Use(p7.A);
                            }
                            catch (InvalidOperationException) when (H.Use(x1) != 50)
                            {
                                object x9 = x3;
                                object x10 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x2);
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        finally
                        {
                            Pair p11 = H.MakePair(a0, x1);
                            sum = sum * 5 + H.Use(x2);
                        }
                        x3 = H.Make(65);
                        object x12 = H.Make(5);
                    }
                    catch (E2)
                    {
                        object x13 = H.Make(8);
                        Pair p14 = H.MakePair(H.Make(41), x3);
                        sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Func());
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(x2, x3);
                        x2 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Func()));
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), x3);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    object x15 = x1;
                }
                sum = sum * 5 + H.Use(x3);
            }
            C10.Touch();
            a0 = a0;
            x3 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : x3);
            sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Pass(null);
            for (int i6 = 0; i6 < 3; i6++)
            {
                try
                {
                    try
                    {
                        object x7 = H.Make(38);
                        C3.Touch();
                    }
                    finally
                    {
                        x5 = H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : (H.Rnd(2) == 0 ? H.Make(56) : H.Make(sum & 63))));
                        sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Func())), H.Make(90));
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x5);
                }
                finally
                {
                    if (H.Rnd(3) == 0)
                    {
                        a0 = null;
                    }
                    sum = sum * 5 + H.Use(x3);
                }
                C8.Touch();
                if (H.Rnd(2) == 0)
                {
                    object x8 = H.Pass(H.Func());
                    sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
                }
                try
                {
                    GC.Collect();
                    try
                    {
                        a0 = H.Make(sum & 63);
                        H.Sort();
                        sum = sum * 5 + H.Use(x1);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        x1 = H.Pass(H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(28)), H.Pass(H.Make(83)));
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Act();
                    sum = sum * 5 + H.Use2(H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1)), H.Pass(x3));
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use2(null, H.Func());
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception) when (H.Use(x2) != 7)
                {
                    sum = sum * 5 + H.Use(x5);
                    H.Direct();
                    sum = sum * 5 + H.Use(x3);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Direct();
                sum = sum * 5 + H.Use2(a0, x1);
            }
            x2 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(sum & 63);
            try
            {
                try
                {
                    H.Sort();
                    object x5 = x4;
                    sum = sum * 5 + H.Use(a0);
                    GC.Collect();
                }
                catch (E1)
                {
                    if (H.Rnd(2) == 0)
                    {
                        object x6 = H.Make(73);
                        Array.Sort(H.Two, H.Cmp);
                        break;
                    }
                    sum = sum * 5 + H.Use(x4);
                }
                H.Act();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                try
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        H.Next();
                    }
                    catch (E2)
                    {
                        try
                        {
                            object x7 = H.Make(64);
                            H.Direct();
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(78));
                            H.Act();
                        }
                        catch (E2)
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                object x9 = H.Func();
                                H.Direct();
                                sum = sum * 5 + H.Use(x4);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x4);
                            }
                            x1 = H.Pass(H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            x2 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x1);
                        }
                        Pair p10 = H.MakePair(a0, x2);
                        sum = sum * 5 + H.Use(x4);
                    }
                    H.Next();
                    Pair p11 = H.MakePair(H.Make(sum & 63), a0);
                    H.Direct();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception) when (H.Use(x4) != 57)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x4);
                }
                catch (Exception)
                {
                    Pair p12 = H.MakePair(H.Make(sum & 63), x4);
                    sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                }
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
                throw;
            }
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x1 : H.Make(54)), H.Make(sum & 63));
            H.Sort();
            sum = sum * 5 + H.Use2(H.Make(92), H.Make(sum & 63));
            sum = sum * 5 + H.Use2(x1, x1);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : x1)));
                C4.Touch();
            }
            catch (InvalidOperationException) when (H.Use(x1) != 38)
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (E2)
                {
                    H.Act();
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(a0);
                        continue;
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                a0 = H.Make(88);
                sum = sum * 5 + H.Use2(a0, H.Func());
            }
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x1);
                continue;
            }
            sum = sum * 5 + H.Use(x1);
            try
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Func()), a0);
                H.Direct();
            }
            catch (E2) when (H.Use(x1) != 13)
            {
                try
                {
                    try
                    {
                        for (int i3 = 0; i3 < 3; i3++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                x1 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(x1);
                            }
                            sum = sum * 5 + H.Use2(H.Make(25), (H.Rnd(2) == 0 ? H.Func() : H.Func()));
                            a0 = H.Make(sum & 63);
                            a0 = H.Make(sum & 63);
                        }
                        GC.WaitForPendingFinalizers();
                    }
                    finally
                    {
                        Pair p4 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), a0);
                        sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(H.Make(sum & 63))));
                    }
                    H.Act();
                    x1 = H.Pass(H.Func());
                    GC.Collect();
                }
                catch (E2)
                {
                    object x5 = H.Make(91);
                    object x6 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x1);
                }
                C14.Touch();
                sum = sum * 5 + H.Use2(a0, H.Make(83));
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception) when (H.Use(a0) != 15)
            {
                a0 = H.Pass(H.Func());
                sum = sum * 5 + H.Use(x1);
            }
            GC.Collect();
            object x7 = H.Make(sum & 63);
            GC.Collect();
            H.Act();
        }
        sum = sum * 5 + H.Use2(H.Make(11), null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Direct();
            x1 = x1;
            try
            {
                H.Next();
                x1 = H.Func();
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                a0 = x2;
                sum = sum * 5 + H.Use(x2);
            }
            GC.Collect();
            H.Next();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Pass(H.Make(21)) : (H.Rnd(2) == 0 ? H.Make(72) : H.Make(sum & 63))));
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                sum = sum * 5 + H.Use2(H.Make(84), H.Make(sum & 63));
                for (int i5 = 0; i5 < 2; i5++)
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Pair p6 = H.MakePair(H.Func(), x1);
                                x3 = H.Make(sum & 63);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Act();
                        H.Next();
                    }
                    catch (E1)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                H.Direct();
                                Pair p8 = H.MakePair(H.Make(sum & 63), x2);
                                x2 = H.Pass(H.Make(sum & 63));
                                object x9 = H.Make(47);
                            }
                            H.Direct();
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        object x10 = H.Make(74);
                        x3 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                        throw;
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use(x1);
            }
            Pair p11 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
            H.Direct();
            Array.Sort(H.Two, H.Cmp);
            object x12 = Array.Find(H.Pairs, H.Find).Item1;
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Make(37)), H.Make(sum & 63));
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(41)));
                try
                {
                    H.Act();
                    try
                    {
                        object x4 = H.Make(69);
                        H.Next();
                    }
                    finally
                    {
                        Array.Sort(H.Two, H.Cmp);
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            object x6 = H.Func();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.WaitForPendingFinalizers();
                }
                catch (Exception)
                {
                    try
                    {
                        object x7 = null;
                        H.Act();
                        H.Sort();
                    }
                    catch (E2)
                    {
                        Pair p8 = H.MakePair(H.Func(), x1);
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Make(21)));
                }
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception) when (H.Use(x2) != 49)
            {
                x2 = H.Func();
                sum = sum * 5 + H.Use2(H.Make(6), H.Make(sum & 63));
            }
            sum = sum * 5 + H.Use(x2);
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
            H.Direct();
            sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(20)));
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Make(58));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            C13.Touch();
            try
            {
                C10.Touch();
                try
                {
                    x1 = H.Make(sum & 63);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    Pair p4 = H.MakePair(a0, x1);
                    sum = sum * 5 + H.Use2(H.Func(), Array.Find(H.Pairs, H.Find).Item1);
                }
                GC.WaitForPendingFinalizers();
                GC.WaitForPendingFinalizers();
            }
            catch (E1) when (H.Use(x1) != 52)
            {
                H.Direct();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(70) : a0) : H.Make(86)));
                throw;
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(H.Make(66), H.Make(sum & 63));
            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
            for (int i5 = 0; i5 < 3; i5++)
            {
                try
                {
                    object x6 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                    C0.Touch();
                    H.Next();
                }
                catch (E2)
                {
                    Pair p7 = H.MakePair(a0, x2);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                try
                {
                    Pair p8 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                    try
                    {
                        H.Next();
                        if (H.Rnd(2) == 0)
                        {
                            H.Next();
                            if (H.Rnd(3) == 0)
                            {
                                object x9 = Array.Find(H.Pairs, H.Find).Item1;
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                    }
                    catch (InvalidOperationException)
                    {
                        a0 = H.Pass(a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(x1) != 24)
                    {
                        sum = sum * 5 + H.Use(a0);
                        try
                        {
                            for (int i10 = 0; i10 < 2; i10++)
                            {
                                a0 = H.Make(sum & 63);
                                H.Act();
                            }
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                H.Next();
                            }
                            catch (E1)
                            {
                                Pair p11 = H.MakePair(H.Make(sum & 63), a0);
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception) when (H.Use(a0) != 30)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            H.Direct();
                            C0.Touch();
                        }
                        catch (E2)
                        {
                            H.Next();
                            H.Direct();
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                }
                finally
                {
                    x2 = H.Make(sum & 63);
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(a0);
                }
                C7.Touch();
                Array.Sort(H.Two, H.Cmp);
            }
            Pair p12 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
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
