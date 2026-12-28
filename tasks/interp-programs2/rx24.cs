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
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            a0 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(21));
            for (int i5 = 0; i5 < 3; i5++)
            {
                H.Sort();
                if (H.Rnd(3) == 0)
                {
                    x2 = null;
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Func()));
                    }
                    sum = sum * 5 + H.Use2(a0, x1);
                }
                for (int i6 = 0; i6 < 3; i6++)
                {
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(x3, H.Make(39));
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException) when (H.Use(x3) != 23)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Next();
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                C4.Touch();
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? null : H.Pass(H.Make(50))));
                            }
                            C5.Touch();
                            sum = sum * 5 + H.Use2(H.Make(2), x1);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                object x7 = H.Make(sum & 63);
                                H.Act();
                            }
                            catch (E1)
                            {
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                Pair p9 = H.MakePair(H.Make(sum & 63), x2);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(48)))), x3);
                        }
                        H.Next();
                        x1 = H.Pass(H.Make(29));
                        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(37) : x1));
                        GC.Collect();
                    }
                    finally
                    {
                        try
                        {
                            H.Sort();
                        }
                        catch (Exception) when (H.Use(x3) != 24)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : x1), (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(sum & 63))));
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            x1 = H.Make(sum & 63);
                            Pair p10 = H.MakePair(H.Make(sum & 63), a0);
                            sum = sum * 5 + H.Use(x3);
                            throw;
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), H.Pass(null));
                        sum = sum * 5 + H.Use(x3);
                    }
                    C7.Touch();
                    GC.Collect();
                    sum = sum * 5 + H.Use(x1);
                    H.Next();
                }
                GC.WaitForPendingFinalizers();
            }
            GC.WaitForPendingFinalizers();
            object x11 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(x2, x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x2);
            try
            {
                sum = sum * 5 + H.Use2(H.Pass(x1), H.Make(sum & 63));
                for (int i4 = 0; i4 < 2; i4++)
                {
                    a0 = H.Make(92);
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Pass(H.Func()), null);
                    x1 = H.Func();
                }
                x1 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()));
            }
            catch (Exception)
            {
                if (H.Rnd(3) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                    object x5 = H.Make(76);
                }
                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
            }
            object x6 = H.Func();
            for (int i7 = 0; i7 < 3; i7++)
            {
                try
                {
                    GC.WaitForPendingFinalizers();
                    GC.WaitForPendingFinalizers();
                }
                catch (InvalidOperationException)
                {
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        try
                        {
                            Pair p9 = H.MakePair(H.Make(sum & 63), x6);
                            sum = sum * 5 + H.Use2(H.Make(32), Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use(p9.A);
                            C13.Touch();
                        }
                        catch (InvalidOperationException)
                        {
                            Pair p10 = H.MakePair(H.Make(sum & 63), a0);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception) when (H.Use(x6) != 17)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x6);
                                H.Next();
                            }
                            finally
                            {
                                object x11 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(38));
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Func());
                            }
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        H.Next();
                        try
                        {
                            a0 = H.Make(sum & 63);
                        }
                        catch (E1) when (H.Use(x6) != 40)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                                object x12 = H.Make(47);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Sort();
                        object x13 = H.Make(sum & 63);
                    }
                    object x14 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception) when (H.Use(x6) != 14)
                {
                    x2 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(57)), H.Pass(H.Make(67)));
                }
                H.Sort();
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            sum = sum * 5 + H.Use2(x2, H.Make(84));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(2) == 0)
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    a0 = H.Make(70);
                    try
                    {
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x5 = H.Make(33);
                                Pair p6 = H.MakePair(H.Pass(null), x1);
                                continue;
                            }
                            try
                            {
                                object x7 = H.Pass(H.Func());
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(38));
                            }
                            GC.Collect();
                        }
                        object x8 = H.Func();
                    }
                    catch (InvalidOperationException)
                    {
                        a0 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use2(a0, H.Func());
                    sum = sum * 5 + H.Use2(a0, H.Make(88));
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(37));
                }
                if (H.Rnd(3) == 0)
                {
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use2(x1, H.Func());
                    a0 = Array.Find(H.Pairs, H.Find).Item1;
                    break;
                }
            }
            else
            {
                H.Next();
                GC.Collect();
            }
            for (int i9 = 0; i9 < 3; i9++)
            {
                x1 = H.Make(14);
                sum = sum * 5 + H.Use(x1);
                try
                {
                    object x10 = H.Make(13);
                    sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Func());
                    H.Direct();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    object x11 = H.Pass(x1);
                    sum = sum * 5 + H.Use2(H.Make(2), H.Pass(H.Pass(H.Make(80))));
                }
                C8.Touch();
                GC.WaitForPendingFinalizers();
            }
            H.Next();
            Pair p12 = H.MakePair(H.Make(sum & 63), x1);
        }
        sum = sum * 5 + H.Use2(x1, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
            if (H.Rnd(3) == 0)
            {
                try
                {
                    GC.WaitForPendingFinalizers();
                    object x3 = H.Make(sum & 63);
                }
                catch (InvalidOperationException) when (H.Use(x1) != 18)
                {
                    try
                    {
                        Pair p4 = H.MakePair(a0, x1);
                    }
                    catch (Exception) when (H.Use(a0) != 50)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Sort();
                    sum = sum * 5 + H.Use2(x1, H.Make(28));
                }
                H.Next();
                Array.Sort(H.Two, H.Cmp);
            }
            try
            {
                sum = sum * 5 + H.Use(x1);
                H.Direct();
            }
            catch (Exception) when (H.Use(x1) != 27)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            try
            {
                object x5 = H.Make(67);
            }
            finally
            {
                Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                C2.Touch();
                sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Pass(null));
            }
            GC.Collect();
            try
            {
                H.Act();
            }
            catch (E1)
            {
                try
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(x1, H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Make(14) : H.Make(82)))));
                        sum = sum * 5 + H.Use2(H.Make(81), (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x8 = H.Func();
                                continue;
                            }
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x1);
                            }
                            Pair p10 = H.MakePair(H.Make(15), a0);
                            a0 = (H.Rnd(2) == 0 ? H.Func() : a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.WaitForPendingFinalizers();
                    }
                    finally
                    {
                        Pair p11 = H.MakePair(a0, x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.WaitForPendingFinalizers();
                    x1 = H.Make(16);
                    x1 = a0;
                }
                catch (E1)
                {
                    Pair p12 = H.MakePair(H.Make(sum & 63), a0);
                    sum = sum * 5 + H.Use2(x1, H.Make(44));
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Func() : H.Make(88))), H.Pass(H.Make(sum & 63)));
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Sort();
                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(92)));
            }
            H.Sort();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            x3 = H.Make(73);
            H.Direct();
            object x5 = H.Pass(x3);
            x2 = x2;
            H.Act();
            sum = sum * 5 + H.Use(x5);
            for (int i6 = 0; i6 < 3; i6++)
            {
                sum = sum * 5 + H.Use2(H.Make(95), H.Make(sum & 63));
                sum = sum * 5 + H.Use(x5);
            }
        }
        sum = sum * 5 + H.Use2(x1, H.Make(53));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = H.Pass(a0);
            GC.WaitForPendingFinalizers();
            if (H.Rnd(2) == 0)
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        GC.Collect();
                        try
                        {
                            for (int i3 = 0; i3 < 3; i3++)
                            {
                                H.Next();
                                Pair p4 = H.MakePair(H.Func(), x1);
                                a0 = H.Func();
                                H.Act();
                                x1 = H.Make(15);
                            }
                            H.Direct();
                        }
                        catch (InvalidOperationException)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                a0 = H.Make(41);
                                object x5 = H.Make(sum & 63);
                                continue;
                            }
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Func());
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                    else
                    {
                        object x6 = a0;
                        H.Next();
                    }
                    GC.WaitForPendingFinalizers();
                }
                finally
                {
                    object x7 = H.Make(sum & 63);
                    object x8 = null;
                    sum = sum * 5 + H.Use2(a0, x1);
                }
                continue;
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(70));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                try
                {
                    object x5 = H.Make(sum & 63);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2)
                {
                    object x6 = (H.Rnd(2) == 0 ? H.Make(37) : a0);
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(a0, H.Make(47));
                }
                GC.WaitForPendingFinalizers();
            }
            catch (InvalidOperationException)
            {
                for (int i7 = 0; i7 < 3; i7++)
                {
                    x1 = H.Func();
                    if (H.Rnd(2) == 0)
                    {
                        GC.WaitForPendingFinalizers();
                    }
                    else
                    {
                        if (H.Rnd(2) == 0)
                        {
                            x2 = H.Make(62);
                            try
                            {
                                object x8 = null;
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (E2)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                x3 = x1;
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Next();
                        }
                        else
                        {
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                x1 = H.Make(sum & 63);
                                H.Next();
                            }
                            H.Next();
                        }
                        object x10 = H.Pass(x3);
                    }
                    sum = sum * 5 + H.Use2(x2, x1);
                }
                sum = sum * 5 + H.Use2(x1, H.Make(65));
                sum = sum * 5 + H.Use(x3);
            }
            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(70));
            object x11 = H.Make(sum & 63);
            object x12 = H.Make(sum & 63);
            C8.Touch();
            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                H.Act();
                object x4 = H.Make(56);
                object x5 = H.Make(26);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            C9.Touch();
            object x6 = Array.Find(H.Pairs, H.Find).Item1;
            x1 = H.Make(78);
            object x7 = H.Func();
        }
        sum = sum * 5 + H.Use2(x1, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                if (H.Rnd(2) == 0)
                {
                    H.Next();
                    C8.Touch();
                }
                H.Next();
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use2(x1, null);
                try
                {
                    x1 = x1;
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(a0, H.Make(69));
                }
                H.Act();
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(8)), x1);
            }
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(80)));
            try
            {
                object x3 = x1;
                GC.Collect();
            }
            catch (E2)
            {
                H.Act();
                sum = sum * 5 + H.Use2(H.Make(45), H.Pass(H.Make(94)));
            }
            catch (Exception) when (H.Use(a0) != 33)
            {
                H.Sort();
                try
                {
                    object x4 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            sum = sum * 5 + H.Use2(H.Make(42), H.Make(51));
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                                H.Direct();
                                H.Next();
                            }
                            catch (Exception) when (H.Use(x4) != 46)
                            {
                                object x5 = H.Make(97);
                                sum = sum * 5 + H.Use2(x4, H.Make(73));
                                throw;
                            }
                            catch (Exception)
                            {
                                a0 = H.Make(53);
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), H.Make(81));
                            }
                        }
                        finally
                        {
                            if (H.Rnd(3) == 0)
                            {
                                Pair p6 = H.MakePair(H.Pass(H.Make(22)), a0);
                                H.Direct();
                            }
                            sum = sum * 5 + H.Use2(H.Make(71), (H.Rnd(2) == 0 ? H.Make(21) : H.Make(32)));
                        }
                        H.Direct();
                        Pair p7 = H.MakePair(H.Func(), x4);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x4);
                        throw;
                    }
                    catch (Exception) when (H.Use(x1) != 26)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x4);
                    }
                    H.Act();
                }
                catch (Exception) when (H.Use(a0) != 5)
                {
                    object x8 = H.Make(98);
                    object x9 = H.Make(52);
                    sum = sum * 5 + H.Use2(x1, H.Make(93));
                }
                catch (Exception) when (H.Use(x1) != 57)
                {
                    H.Act();
                    sum = sum * 5 + H.Use2(x1, x1);
                    throw;
                }
                sum = sum * 5 + H.Use(x1);
            }
            H.Sort();
            x1 = H.Make(91);
            H.Act();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(82);
            try
            {
                H.Next();
                C2.Touch();
                try
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            H.Sort();
                            GC.WaitForPendingFinalizers();
                            try
                            {
                                Pair p7 = H.MakePair(H.Make(19), a0);
                                GC.Collect();
                                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                                GC.Collect();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x4);
                            }
                            H.Direct();
                        }
                        H.Act();
                        H.Direct();
                    }
                    H.Next();
                    H.Act();
                }
                catch (InvalidOperationException)
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x4);
                    }
                    catch (E2)
                    {
                        Pair p9 = H.MakePair(H.Pass(H.Pass(H.Make(sum & 63))), x4);
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    catch (Exception)
                    {
                        for (int i10 = 0; i10 < 2; i10++)
                        {
                            sum = sum * 5 + H.Use(x4);
                            x1 = (H.Rnd(2) == 0 ? H.Make(55) : H.Make(47));
                            H.Next();
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x11 = x1;
                                x2 = H.Pass(H.Make(sum & 63));
                                GC.Collect();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(50));
                                Pair p12 = H.MakePair(H.Make(9), x2);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                        }
                        sum = sum * 5 + H.Use(x4);
                    }
                    C13.Touch();
                    H.Sort();
                    sum = sum * 5 + H.Use2(x4, H.Make(14));
                }
                H.Next();
                GC.Collect();
            }
            catch (InvalidOperationException) when (H.Use(a0) != 37)
            {
                sum = sum * 5 + H.Use(a0);
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x2);
            }
            Array.Sort(H.Two, H.Cmp);
            C0.Touch();
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(a0);
            a0 = H.Make(7);
            Pair p13 = H.MakePair(H.Make(51), x2);
        }
        sum = sum * 5 + H.Use2(a0, x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            x1 = H.Make(sum & 63);
            H.Direct();
            object x5 = a0;
            for (int i6 = 0; i6 < 3; i6++)
            {
                x5 = H.Make(50);
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x2);
            }
            if (H.Rnd(3) == 0)
            {
                for (int i7 = 0; i7 < 2; i7++)
                {
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            x3 = H.Make(sum & 63);
                            return sum;
                        }
                        object x9 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : H.Func());
                        if (H.Rnd(2) == 0)
                        {
                            Pair p10 = H.MakePair(H.Make(sum & 63), x3);
                            try
                            {
                                Pair p11 = H.MakePair(H.Make(sum & 63), a0);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                Array.Sort(H.Two, H.Cmp);
                                C4.Touch();
                                sum = sum * 5 + H.Use2(H.Make(81), (H.Rnd(2) == 0 ? x1 : null));
                            }
                        }
                    }
                    GC.Collect();
                }
                GC.WaitForPendingFinalizers();
            }
            sum = sum * 5 + H.Use2(H.Make(58), H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use2(a0, x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Make(3) : H.Func()));
            H.Next();
            for (int i3 = 0; i3 < 2; i3++)
            {
                sum = sum * 5 + H.Use(a0);
                Pair p4 = H.MakePair(x1, a0);
                a0 = H.Pass(a0);
                object x5 = H.Make(18);
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            a0 = H.Pass(x3);
            for (int i5 = 0; i5 < 2; i5++)
            {
                object x6 = H.Func();
                x1 = (H.Rnd(2) == 0 ? H.Pass(x6) : H.Make(60));
                Pair p7 = H.MakePair(H.Func(), x3);
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                    sum = sum * 5 + H.Use(p7.B);
                    return sum;
                }
                else
                {
                    if (H.Rnd(2) == 0)
                    {
                        GC.WaitForPendingFinalizers();
                    }
                    sum = sum * 5 + H.Use(x1);
                }
            }
            object x8 = Array.Find(H.Pairs, H.Find).Item1;
            H.Next();
            GC.WaitForPendingFinalizers();
            if (H.Rnd(3) == 0)
            {
                try
                {
                    Pair p9 = H.MakePair(H.Make(sum & 63), x2);
                    GC.Collect();
                    H.Direct();
                }
                finally
                {
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use2(a0, H.Make(51));
                }
                H.Act();
                try
                {
                    GC.Collect();
                    for (int i10 = 0; i10 < 3; i10++)
                    {
                        x3 = Array.Find(H.Pairs, H.Find).Item1;
                        Pair p11 = H.MakePair(H.Make(80), x1);
                        Pair p12 = H.MakePair(H.Make(sum & 63), x3);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    try
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use2(H.Make(33), H.Func());
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use2(H.Func(), H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(86)) : H.Pass(H.Make(sum & 63)))));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    C13.Touch();
                    sum = sum * 5 + H.Use(x3);
                }
                H.Sort();
                object x13 = x8;
            }
            Pair p14 = H.MakePair(H.Make(sum & 63), a0);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Make(sum & 63);
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use2(H.Func(), H.Make(36));
                try
                {
                    sum = sum * 5 + H.Use(x1);
                }
                catch (E2) when (H.Use(a0) != 19)
                {
                    try
                    {
                        try
                        {
                            object x4 = Array.Find(H.Pairs, H.Find).Item1;
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            catch (Exception) when (H.Use(x1) != 9)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(x4, H.Make(24));
                                object x5 = H.Pass(H.Pass(H.Func()));
                                sum = sum * 5 + H.Use(a0);
                            }
                            C10.Touch();
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            object x6 = H.Make(21);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(87), H.Make(53));
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                object x7 = H.Pass(H.Pass(H.Make(sum & 63)));
                                x7 = H.Pass(H.Pass(H.Pass(H.Make(72))));
                                sum = sum * 5 + H.Use(x3);
                            }
                            H.Act();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                        H.Next();
                    }
                    finally
                    {
                        C2.Touch();
                        sum = sum * 5 + H.Use(x3);
                        sum = sum * 5 + H.Use(x1);
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                continue;
            }
            else
            {
                sum = sum * 5 + H.Use(x1);
            }
            x1 = H.Pass(H.Make(38));
            a0 = H.Func();
            sum = sum * 5 + H.Use(x3);
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(8));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            C3.Touch();
            H.Direct();
            try
            {
                try
                {
                    for (int i3 = 0; i3 < 2; i3++)
                    {
                        try
                        {
                            x1 = H.Make(sum & 63);
                            if (H.Rnd(3) == 0)
                            {
                                object x4 = H.Make(sum & 63);
                                object x5 = H.Func();
                                Pair p6 = H.MakePair(H.Make(9), x5);
                                continue;
                            }
                            else
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            C3.Touch();
                        }
                        catch (E1)
                        {
                            x1 = H.Make(91);
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            object x7 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        x1 = H.Func();
                        H.Next();
                        GC.WaitForPendingFinalizers();
                    }
                    GC.Collect();
                }
                catch (E2) when (H.Use(x1) != 29)
                {
                    H.Act();
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
            }
            catch (E2)
            {
                GC.Collect();
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(H.Make(60), H.Make(sum & 63));
            }
            a0 = H.Func();
            a0 = H.Make(35);
        }
        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(72) : H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(a0);
                }
                else
                {
                    try
                    {
                        try
                        {
                            object x3 = (H.Rnd(2) == 0 ? H.Make(96) : H.Make(28));
                            H.Next();
                        }
                        finally
                        {
                            for (int i4 = 0; i4 < 3; i4++)
                            {
                                a0 = (H.Rnd(2) == 0 ? H.Make(81) : H.Make(36));
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(7)), H.Pass(H.Pass(H.Make(1))));
                            }
                            sum = sum * 5 + H.Use2(a0, a0);
                        }
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            x1 = H.Make(24);
                            H.Direct();
                            object x6 = a0;
                            H.Direct();
                            if (H.Rnd(3) == 0)
                            {
                                object x7 = H.Make(66);
                                object x8 = H.Make(25);
                                continue;
                            }
                        }
                        GC.WaitForPendingFinalizers();
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(H.Func(), x1);
                        if (H.Rnd(2) == 0)
                        {
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        sum = sum * 5 + H.Use2(H.Func(), x1);
                    }
                    GC.Collect();
                }
                try
                {
                    object x10 = H.Func();
                    x10 = H.Make(78);
                    C12.Touch();
                }
                finally
                {
                    H.Act();
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Direct();
                H.Next();
            }
            finally
            {
                sum = sum * 5 + H.Use(a0);
                x1 = a0;
                sum = sum * 5 + H.Use2(a0, a0);
            }
            H.Act();
            H.Next();
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x1 : a0), H.Make(14));
            x1 = Array.Find(H.Pairs, H.Find).Item1;
            H.Next();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(a0);
            H.Next();
            try
            {
                Array.Sort(H.Two, H.Cmp);
                a0 = H.Func();
                if (H.Rnd(2) == 0)
                {
                    a0 = H.Make(sum & 63);
                    try
                    {
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            H.Sort();
                        }
                        catch (Exception)
                        {
                            object x4 = H.Func();
                            try
                            {
                                H.Act();
                            }
                            catch (E2)
                            {
                                x1 = a0;
                                sum = sum * 5 + H.Use2(H.Make(89), H.Pass(H.Func()));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass((H.Rnd(2) == 0 ? H.Make(46) : H.Pass(H.Make(sum & 63)))));
                                sum = sum * 5 + H.Use(x2);
                            }
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                        object x5 = a0;
                        H.Sort();
                    }
                    catch (E1) when (H.Use(a0) != 57)
                    {
                        try
                        {
                            a0 = H.Func();
                        }
                        catch (E2) when (H.Use(x1) != 12)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                            sum = sum * 5 + H.Use(x2);
                        }
                        try
                        {
                            object x7 = H.Pass(H.Pass(H.Pass(H.Make(43))));
                            x1 = H.Func();
                            sum = sum * 5 + H.Use2(x2, x7);
                        }
                        catch (InvalidOperationException) when (H.Use(x1) != 37)
                        {
                            Pair p8 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                            }
                            finally
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x2);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(null, H.Func());
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception) when (H.Use(a0) != 39)
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x2);
                    }
                    C10.Touch();
                    sum = sum * 5 + H.Use(x2);
                    continue;
                }
            }
            catch (Exception) when (H.Use(x1) != 31)
            {
                H.Direct();
                sum = sum * 5 + H.Use2(x2, H.Pass(a0));
            }
            catch (Exception)
            {
                GC.Collect();
                sum = sum * 5 + H.Use(a0);
            }
            H.Act();
            C7.Touch();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(H.Make(36), H.Make(10));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            GC.WaitForPendingFinalizers();
            if (H.Rnd(3) == 0)
            {
                H.Next();
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(a0, a0);
                }
                else
                {
                    H.Next();
                    object x3 = a0;
                }
                try
                {
                    object x4 = H.Make(87);
                    if (H.Rnd(3) == 0)
                    {
                        a0 = H.Make(sum & 63);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x4);
                    }
                    else
                    {
                        H.Sort();
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Next();
                }
                catch (E2)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        object x6 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63));
                        Array.Sort(H.Two, H.Cmp);
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            try
                            {
                                Pair p8 = H.MakePair(H.Pass(H.Func()), a0);
                                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(12));
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Act();
                            object x9 = x6;
                            sum = sum * 5 + H.Use(x1);
                            H.Sort();
                        }
                        Pair p10 = H.MakePair(H.Make(85), a0);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))));
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                }
            }
            else
            {
                Pair p11 = H.MakePair(H.Make(sum & 63), x1);
            }
            sum = sum * 5 + H.Use(a0);
            a0 = H.Make(sum & 63);
            object x12 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            x3 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use(x2);
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    object x6 = H.Make(sum & 63);
                    object x7 = H.Make(sum & 63);
                    object x8 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                }
                try
                {
                    try
                    {
                        object x9 = H.Make(sum & 63);
                        GC.Collect();
                    }
                    catch (E2)
                    {
                        try
                        {
                            try
                            {
                                x1 = H.Make(88);
                            }
                            catch (E2)
                            {
                                object x10 = H.Make(88);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(25));
                                a0 = H.Pass(H.Make(11));
                                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Direct();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(H.Make(75), Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Act();
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), x3);
                    }
                    GC.WaitForPendingFinalizers();
                    if (H.Rnd(3) == 0)
                    {
                        x3 = Array.Find(H.Pairs, H.Find).Item1;
                        a0 = null;
                    }
                    else
                    {
                        x3 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x2);
                    }
                    sum = sum * 5 + H.Use2(H.Make(21), H.Make(77));
                    H.Next();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(x3);
                    H.Next();
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x3 : H.Pass(H.Pass(H.Make(37)))), H.Make(29));
                }
                catch (Exception) when (H.Use(x1) != 31)
                {
                    object x11 = H.Pass(H.Pass(H.Make(90)));
                    sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    throw;
                }
                C7.Touch();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception)
            {
                Pair p12 = H.MakePair(H.Make(sum & 63), x2);
                object x13 = H.Make(60);
                sum = sum * 5 + H.Use(x3);
                throw;
            }
            H.Sort();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(a0);
                Array.Sort(H.Two, H.Cmp);
                x1 = H.Make(37);
            }
            else
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(4))) : H.Func()), H.Pass(x1));
            sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63)));
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
            object x3 = H.Make(95);
        }
        sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                H.Direct();
                for (int i5 = 0; i5 < 3; i5++)
                {
                    C1.Touch();
                    if (H.Rnd(2) == 0)
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            Pair p7 = H.MakePair((H.Rnd(2) == 0 ? null : H.Func()), x1);
                            object x8 = a0;
                        }
                        H.Sort();
                        for (int i9 = 0; i9 < 2; i9++)
                        {
                            try
                            {
                                object x10 = x3;
                                sum = sum * 5 + H.Use(x2);
                                x1 = H.Make(sum & 63);
                            }
                            finally
                            {
                                object x11 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x3);
                            }
                            object x12 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Func() : x1) : H.Make(28));
                            x2 = x2;
                        }
                    }
                    a0 = x2;
                }
                return sum;
            }
            else
            {
                object x13 = H.Make(sum & 63);
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(x2));
                    continue;
                }
            }
            for (int i14 = 0; i14 < 3; i14++)
            {
                if (H.Rnd(2) == 0)
                {
                    for (int i15 = 0; i15 < 3; i15++)
                    {
                        sum = sum * 5 + H.Use(x3);
                        H.Next();
                        GC.Collect();
                        Pair p16 = H.MakePair(H.Make(67), x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                object x17 = Array.Find(H.Pairs, H.Find).Item1;
            }
            Pair p18 = H.MakePair(H.Make(sum & 63), x3);
            Pair p19 = H.MakePair(H.Make(85), x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                sum = sum * 5 + H.Use(x1);
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
            sum = sum * 5 + H.Use(x1);
            object x4 = H.Make(31);
            for (int i5 = 0; i5 < 3; i5++)
            {
                a0 = a0;
                object x6 = (H.Rnd(2) == 0 ? a0 : H.Make(sum & 63));
            }
            try
            {
                sum = sum * 5 + H.Use(x4);
                try
                {
                    sum = sum * 5 + H.Use(x4);
                    if (H.Rnd(3) == 0)
                    {
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(87) : x4), H.Make(39));
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                                GC.Collect();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            H.Act();
                        }
                        H.Next();
                    }
                    else
                    {
                        a0 = H.Make(15);
                    }
                    H.Sort();
                }
                catch (E2)
                {
                    try
                    {
                        try
                        {
                            H.Act();
                            H.Act();
                            try
                            {
                                H.Sort();
                                C13.Touch();
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 46)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x4);
                            }
                            catch (Exception)
                            {
                                C7.Touch();
                                sum = sum * 5 + H.Use(x4);
                            }
                            H.Next();
                        }
                        catch (E2)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Act();
                            }
                            catch (InvalidOperationException)
                            {
                                a0 = H.Pass(H.Pass(x1));
                                object x9 = x1;
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x4);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use(x4);
                            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            throw;
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(x4);
                        H.Sort();
                        GC.WaitForPendingFinalizers();
                    }
                    finally
                    {
                        object x10 = H.Func();
                        sum = sum * 5 + H.Use2(null, H.Func());
                    }
                    sum = sum * 5 + H.Use2(H.Make(8), H.Make(74));
                }
                catch (Exception)
                {
                    Pair p11 = H.MakePair(H.Func(), x1);
                    sum = sum * 5 + H.Use(x4);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
                a0 = H.Pass(H.Pass(H.Make(sum & 63)));
                C1.Touch();
            }
            finally
            {
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x4);
            }
            H.Direct();
            a0 = Array.Find(H.Pairs, H.Find).Item1;
            Pair p12 = H.MakePair(H.Pass(H.Func()), a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            C4.Touch();
            try
            {
                sum = sum * 5 + H.Use2(x1, H.Func());
                H.Direct();
                sum = sum * 5 + H.Use(a0);
                H.Direct();
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use(x3);
                for (int i5 = 0; i5 < 3; i5++)
                {
                    sum = sum * 5 + H.Use(x2);
                    Array.Sort(H.Two, H.Cmp);
                }
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            try
            {
                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                for (int i6 = 0; i6 < 2; i6++)
                {
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        H.Sort();
                    }
                    finally
                    {
                        Array.Sort(H.Two, H.Cmp);
                        x1 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                }
                C5.Touch();
            }
            finally
            {
                try
                {
                    sum = sum * 5 + H.Use(x2);
                    try
                    {
                        x1 = H.Make(65);
                    }
                    catch (E2)
                    {
                        x2 = H.Func();
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                GC.WaitForPendingFinalizers();
                            }
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            Pair p9 = H.MakePair(H.Func(), x2);
                            x3 = x1;
                            for (int i10 = 0; i10 < 2; i10++)
                            {
                                Pair p11 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : H.Make(13)), x3);
                                H.Sort();
                            }
                        }
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    H.Sort();
                    H.Next();
                }
                catch (E2) when (H.Use(x2) != 2)
                {
                    sum = sum * 5 + H.Use(x1);
                    Pair p12 = H.MakePair(H.Make(99), x3);
                    sum = sum * 5 + H.Use2(x2, x3);
                }
                catch (Exception)
                {
                    object x13 = H.Make(sum & 63);
                    object x14 = H.Make(39);
                    sum = sum * 5 + H.Use2(x2, H.Func());
                    throw;
                }
                H.Act();
                sum = sum * 5 + H.Use(x2);
            }
            H.Act();
            GC.Collect();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(3) == 0)
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Pass(x2));
                    try
                    {
                        try
                        {
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(x1);
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                sum = sum * 5 + H.Use(a0);
                                a0 = H.Make(sum & 63);
                                x2 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : H.Make(37));
                                H.Next();
                            }
                            H.Direct();
                        }
                        catch (InvalidOperationException) when (H.Use(x1) != 53)
                        {
                            object x6 = H.Func();
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(x2, null);
                            throw;
                        }
                        catch (Exception)
                        {
                            try
                            {
                                object x7 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x2, H.Make(92));
                            }
                            try
                            {
                                object x8 = H.Make(sum & 63);
                                Pair p9 = H.MakePair(H.Make(39), x8);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(x2, H.Func());
                            }
                            catch (Exception)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(a0, H.Func());
                                throw;
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                        a0 = H.Make(sum & 63);
                        H.Next();
                    }
                    catch (E2)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? a0 : H.Func())), H.Func());
                        }
                        else
                        {
                            sum = sum * 5 + H.Use2(a0, x1);
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            x1 = H.Pass(x2);
                            for (int i10 = 0; i10 < 2; i10++)
                            {
                                Pair p11 = H.MakePair(H.Pass(H.Func()), x1);
                                Pair p12 = H.MakePair(x1, a0);
                                p12 = H.MakePair(x2, H.Make(sum & 63));
                            }
                            x1 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                        }
                        finally
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    GC.WaitForPendingFinalizers();
                    Array.Sort(H.Two, H.Cmp);
                }
                H.Next();
                Pair p13 = H.MakePair(H.Make(29), x1);
            }
            GC.Collect();
            Pair p14 = H.MakePair(x1, x1);
            object x15 = x1;
            GC.Collect();
            Pair p16 = H.MakePair(H.Make(57), x15);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(H.Pass(a0), H.Make(73));
            try
            {
                try
                {
                    Pair p3 = H.MakePair(H.Pass(H.Make(3)), a0);
                    GC.Collect();
                    try
                    {
                        H.Next();
                    }
                    catch (Exception)
                    {
                        try
                        {
                            a0 = H.Make(40);
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                Pair p4 = H.MakePair(H.Make(sum & 63), a0);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x5 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x1, null);
                            }
                            H.Next();
                            H.Direct();
                        }
                        catch (E1)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                object x6 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(p3.A);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Func());
                        throw;
                    }
                    H.Direct();
                    GC.Collect();
                }
                catch (E2) when (H.Use(a0) != 48)
                {
                    object x7 = H.Func();
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? a0 : H.Make(sum & 63)), H.Make(60));
                    sum = sum * 5 + H.Use2(x1, H.Pass(x1));
                    throw;
                }
                catch (Exception)
                {
                    object x8 = H.Make(38);
                    sum = sum * 5 + H.Use(a0);
                }
                Pair p9 = H.MakePair(H.Make(sum & 63), x1);
                H.Sort();
            }
            finally
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Make(94);
            H.Direct();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            x2 = H.Make(sum & 63);
            if (H.Rnd(3) == 0)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        GC.WaitForPendingFinalizers();
                        if (H.Rnd(2) == 0)
                        {
                            H.Next();
                            H.Act();
                            sum = sum * 5 + H.Use(x1);
                            continue;
                        }
                        object x6 = H.Make(sum & 63);
                    }
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            if (H.Rnd(3) == 0)
                            {
                                object x7 = H.Make(25);
                                sum = sum * 5 + H.Use(x1);
                            }
                            else
                            {
                                x1 = H.Make(34);
                            }
                        }
                        catch (E2)
                        {
                            H.Act();
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                x2 = H.Func();
                                sum = sum * 5 + H.Use(x1);
                                x2 = H.Make(sum & 63);
                            }
                            sum = sum * 5 + H.Use2(x2, H.Make(40));
                            C3.Touch();
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                a0 = H.Make(53);
                            }
                            sum = sum * 5 + H.Use2(x2, x2);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Act();
                        if (H.Rnd(3) == 0)
                        {
                            H.Next();
                            a0 = H.Func();
                            GC.WaitForPendingFinalizers();
                            break;
                        }
                    }
                    else
                    {
                        object x9 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x9);
                    }
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(59));
                    H.Sort();
                }
                a0 = x2;
                sum = sum * 5 + H.Use(a0);
                return sum;
            }
            else
            {
                a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63)));
            }
            x2 = x2;
        }
        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use(x1);
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use2(H.Make(4), H.Pass(H.Func()));
                    if (H.Rnd(2) == 0)
                    {
                        x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(5)));
                        x1 = (H.Rnd(2) == 0 ? H.Make(13) : H.Func());
                        x1 = H.Make(18);
                    }
                    else
                    {
                        H.Next();
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                GC.Collect();
                            }
                            catch (E1)
                            {
                                H.Act();
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                Pair p3 = H.MakePair(H.Make(sum & 63), a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            try
                            {
                                a0 = (H.Rnd(2) == 0 ? H.Make(13) : Array.Find(H.Pairs, H.Find).Item1);
                                H.Direct();
                                C5.Touch();
                            }
                            catch (E2) when (H.Use(x1) != 30)
                            {
                                Pair p4 = H.MakePair(H.Make(sum & 63), x1);
                                Pair p5 = H.MakePair(H.Make(sum & 63), a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Act();
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use2(H.Make(16), H.Make(69));
                                object x6 = H.Make(sum & 63);
                                object x7 = H.Make(19);
                                return sum;
                            }
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(a0);
                            object x8 = H.Make(29);
                            sum = sum * 5 + H.Use2(x1, H.Make(94));
                        }
                        GC.Collect();
                    }
                    sum = sum * 5 + H.Use2(x1, a0);
                }
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                        H.Sort();
                        continue;
                    }
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(a0);
                        GC.Collect();
                    }
                    else
                    {
                        Array.Sort(H.Two, H.Cmp);
                    }
                }
                finally
                {
                    Pair p9 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(H.Make(3)) : x1), a0);
                    sum = sum * 5 + H.Use2(H.Func(), x1);
                }
                H.Act();
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                sum = sum * 5 + H.Use(x1);
            }
            C6.Touch();
            H.Next();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Func()));
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Pass((H.Rnd(2) == 0 ? H.Make(27) : null));
            for (int i6 = 0; i6 < 3; i6++)
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x1);
                        x5 = H.Make(60);
                    }
                    else
                    {
                        object x7 = H.Make(sum & 63);
                        H.Next();
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    x3 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)) : H.Func());
                    sum = sum * 5 + H.Use(x5);
                }
                C1.Touch();
                sum = sum * 5 + H.Use(x1);
                object x8 = H.Pass(x1);
                x2 = H.Pass(H.Pass(H.Pass(H.Make(sum & 63))));
            }
            sum = sum * 5 + H.Use(a0);
            try
            {
                try
                {
                    Pair p9 = H.MakePair(H.Pass(x3), x1);
                    H.Act();
                    H.Act();
                }
                finally
                {
                    try
                    {
                        object x10 = (H.Rnd(2) == 0 ? H.Pass(H.Func()) : x5);
                        for (int i11 = 0; i11 < 3; i11++)
                        {
                            x2 = H.Pass(H.Make(62));
                            try
                            {
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                            }
                            finally
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        sum = sum * 5 + H.Use(x3);
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        x1 = H.Make(12);
                        sum = sum * 5 + H.Use2(x5, H.Pass(H.Make(sum & 63)));
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Make(66), x2);
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Sort();
                H.Sort();
            }
            catch (E2) when (H.Use(x2) != 10)
            {
                x3 = (H.Rnd(2) == 0 ? H.Make(89) : H.Make(sum & 63));
                sum = sum * 5 + H.Use(a0);
            }
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(29);
            Pair p6 = H.MakePair(H.Make(0), x5);
            for (int i7 = 0; i7 < 3; i7++)
            {
                Array.Sort(H.Two, H.Cmp);
                try
                {
                    Pair p8 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : H.Make(49)), x2);
                    for (int i9 = 0; i9 < 2; i9++)
                    {
                        object x10 = H.Make(sum & 63);
                        try
                        {
                            x5 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x10);
                            object x11 = H.Make(13);
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                Pair p12 = H.MakePair(H.Make(sum & 63), x10);
                                H.Direct();
                            }
                            catch (E2)
                            {
                                object x13 = H.Make(sum & 63);
                                a0 = (H.Rnd(2) == 0 ? H.Pass(x5) : H.Pass(H.Make(3)));
                                sum = sum * 5 + H.Use(x2);
                                throw;
                            }
                            catch (Exception)
                            {
                                C7.Touch();
                                sum = sum * 5 + H.Use(x10);
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use2(a0, p8.B);
                            throw;
                        }
                        catch (Exception) when (H.Use(x1) != 58)
                        {
                            object x14 = H.Pass(H.Pass(H.Make(68)));
                            x2 = Array.Find(H.Pairs, H.Find).Item1;
                            sum = sum * 5 + H.Use2(H.Pass(x2), H.Pass(H.Pass(H.Func())));
                        }
                        sum = sum * 5 + H.Use2(a0, H.Make(83));
                    }
                }
                finally
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(x3);
                }
                H.Act();
                sum = sum * 5 + H.Use(x5);
                sum = sum * 5 + H.Use(x3);
            }
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    object x3 = Array.Find(H.Pairs, H.Find).Item1;
                }
                else
                {
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Func()));
                        if (H.Rnd(2) == 0)
                        {
                            object x5 = H.Make(93);
                            continue;
                        }
                        else
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(4));
                                Pair p6 = H.MakePair(H.Make(98), a0);
                            }
                            catch (E2)
                            {
                                object x7 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(a0, H.Make(4));
                            }
                        }
                        x1 = H.Make(sum & 63);
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Direct();
                            }
                            else
                            {
                                a0 = H.Make(58);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            H.Next();
                        }
                    }
                }
                x1 = Array.Find(H.Pairs, H.Find).Item1;
                object x9 = Array.Find(H.Pairs, H.Find).Item1;
                continue;
            }
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x1);
            Pair p10 = H.MakePair(H.Make(sum & 63), a0);
        }
        sum = sum * 5 + H.Use2(x1, H.Make(51));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = (H.Rnd(2) == 0 ? H.Pass(H.Make(21)) : x1);
            C1.Touch();
            try
            {
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                GC.Collect();
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Act();
                            object x4 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x1);
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                    }
                    a0 = (H.Rnd(2) == 0 ? x1 : H.Make(sum & 63));
                    H.Next();
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use(a0);
                    a0 = x1;
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        try
                        {
                            object x6 = H.Make(87);
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                C12.Touch();
                                a0 = H.Make(48);
                                a0 = H.Pass(H.Pass(x1));
                                return sum;
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            Pair p7 = H.MakePair(H.Make(37), x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.Collect();
                        Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                        x1 = H.Make(sum & 63);
                        GC.WaitForPendingFinalizers();
                    }
                    sum = sum * 5 + H.Use2(x1, H.Make(24));
                    throw;
                }
                H.Next();
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                sum = sum * 5 + H.Use(a0);
            }
            x1 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Pass(x1)), H.Make(27));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(x1, x1);
            Pair p4 = H.MakePair(H.Make(sum & 63), a0);
            x1 = H.Make(sum & 63);
            for (int i5 = 0; i5 < 3; i5++)
            {
                sum = sum * 5 + H.Use2(x1, H.Make(57));
                p4 = H.MakePair(a0, H.Make(sum & 63));
            }
            if (H.Rnd(3) == 0)
            {
                GC.Collect();
                try
                {
                    try
                    {
                        try
                        {
                            try
                            {
                                Pair p6 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x7 = H.Func();
                                sum = sum * 5 + H.Use2(H.Make(94), H.Pass(H.Make(sum & 63)));
                            }
                            C10.Touch();
                        }
                        catch (Exception) when (H.Use(x1) != 5)
                        {
                            object x8 = H.Func();
                            H.Act();
                            sum = sum * 5 + H.Use2(x1, H.Func());
                        }
                        H.Direct();
                    }
                    catch (InvalidOperationException)
                    {
                        H.Act();
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        GC.Collect();
                        a0 = H.Pass(H.Make(52));
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    C2.Touch();
                    a0 = H.Pass((H.Rnd(2) == 0 ? a0 : H.Func()));
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use(x1);
                    a0 = H.Pass(H.Make(18));
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception) when (H.Use(x1) != 10)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
            }
            Pair p9 = H.MakePair(H.Pass(H.Func()), x1);
            C9.Touch();
        }
        sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Make(60) : H.Pass(null)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                object x4 = x1;
                Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                try
                {
                    x1 = H.Make(33);
                    try
                    {
                        x1 = H.Make(41);
                        try
                        {
                            sum = sum * 5 + H.Use(p5.B);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception) when (H.Use(x4) != 38)
                        {
                            object x6 = x1;
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        p5 = H.MakePair(x4, H.Func());
                        sum = sum * 5 + H.Use2(x1, a0);
                        throw;
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            GC.Collect();
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x4);
                                Pair p7 = H.MakePair(a0, a0);
                                object x8 = x1;
                                continue;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(83));
                            }
                            x1 = H.Make(sum & 63);
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    x4 = (H.Rnd(2) == 0 ? H.Pass(Array.Find(H.Pairs, H.Find).Item1) : H.Pass(H.Pass(H.Make(sum & 63))));
                    GC.Collect();
                }
                catch (E1) when (H.Use(x4) != 11)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(H.Func(), H.Make(51));
                }
                H.Next();
                object x9 = H.Make(26);
                sum = sum * 5 + H.Use2(H.Make(83), H.Make(23));
            }
            try
            {
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1)
            {
                object x10 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(a0, H.Pass(a0));
            }
            a0 = a0;
            H.Next();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Pair p4 = H.MakePair(H.Make(15), x1);
            C11.Touch();
            if (H.Rnd(2) == 0)
            {
                try
                {
                    x1 = H.Make(sum & 63);
                    C1.Touch();
                }
                finally
                {
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            object x5 = H.Func();
                            H.Act();
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                object x7 = H.Make(sum & 63);
                                x1 = H.Make(76);
                                p4 = H.MakePair(p4.B, H.Make(77));
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                        else
                        {
                            object x8 = H.Func();
                        }
                        p4 = H.MakePair(x1, H.Pass(x2));
                        x1 = H.Make(sum & 63);
                    }
                    else
                    {
                        Pair p9 = H.MakePair((H.Rnd(2) == 0 ? H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63))) : H.Make(sum & 63)), x1);
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                H.Act();
                for (int i10 = 0; i10 < 3; i10++)
                {
                    object x11 = H.Pass(H.Make(43));
                    try
                    {
                        p4 = H.MakePair(x11, H.Make(24));
                        p4 = H.MakePair(a0, H.Make(sum & 63));
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    GC.WaitForPendingFinalizers();
                    object x12 = H.Make(42);
                    x12 = H.Make(77);
                }
                x1 = H.Make(sum & 63);
                break;
            }
            else
            {
                object x13 = H.Make(91);
                Pair p14 = H.MakePair(a0, a0);
            }
            x1 = H.Pass(H.Func());
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                x1 = H.Make(sum & 63);
                for (int i5 = 0; i5 < 2; i5++)
                {
                    sum = sum * 5 + H.Use(x3);
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Pair p7 = H.MakePair(H.Pass(x1), a0);
                                Pair p8 = H.MakePair(x2, a0);
                                H.Act();
                            }
                            finally
                            {
                                a0 = H.Make(64);
                                sum = sum * 5 + H.Use2(x3, H.Func());
                            }
                            Pair p9 = H.MakePair(H.Make(19), a0);
                        }
                        if (H.Rnd(3) == 0)
                        {
                            a0 = H.Make(sum & 63);
                            if (H.Rnd(3) == 0)
                            {
                                object x10 = Array.Find(H.Pairs, H.Find).Item1;
                                continue;
                            }
                            object x11 = H.Make(sum & 63);
                            continue;
                        }
                        else
                        {
                            a0 = Array.Find(H.Pairs, H.Find).Item1;
                        }
                        sum = sum * 5 + H.Use(x3);
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                object x12 = x3;
                                object x13 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                            C5.Touch();
                        }
                        finally
                        {
                            try
                            {
                                a0 = H.Make(84);
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                                GC.WaitForPendingFinalizers();
                            }
                            catch (Exception)
                            {
                                object x14 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Direct();
                            object x15 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        object x16 = (H.Rnd(2) == 0 ? H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(85))) : H.Make(sum & 63));
                    }
                    object x17 = x2;
                    Pair p18 = H.MakePair(H.Make(sum & 63), x17);
                }
                x2 = x3;
                return sum;
            }
            else
            {
                object x19 = H.Make(sum & 63);
            }
            sum = sum * 5 + H.Use(x3);
            Pair p20 = H.MakePair(H.Make(41), x1);
            p20 = H.MakePair(a0, H.Func());
            object x21 = H.Make(sum & 63);
            object x22 = H.Make(sum & 63);
            Pair p23 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(91) : H.Make(sum & 63)) : H.Make(sum & 63))), x21);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(H.Func(), H.Make(43));
            sum = sum * 5 + H.Use2(H.Make(26), H.Make(sum & 63));
            Pair p5 = H.MakePair(H.Make(54), a0);
            try
            {
                object x6 = H.Make(sum & 63);
            }
            catch (InvalidOperationException)
            {
                object x7 = H.Make(64);
                sum = sum * 5 + H.Use(x3);
                throw;
            }
            H.Next();
            for (int i8 = 0; i8 < 3; i8++)
            {
                object x9 = H.Make(sum & 63);
                try
                {
                    try
                    {
                        H.Sort();
                    }
                    catch (E1)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(H.Make(10), H.Pass(H.Func()));
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(a0);
                        }
                        Pair p10 = H.MakePair(H.Make(4), x2);
                        sum = sum * 5 + H.Use(x9);
                        throw;
                    }
                    Array.Sort(H.Two, H.Cmp);
                    GC.WaitForPendingFinalizers();
                }
                catch (Exception)
                {
                    try
                    {
                        Pair p11 = H.MakePair(H.Pass(H.Make(sum & 63)), p5.B);
                        x3 = H.Make(sum & 63);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        GC.Collect();
                        object x12 = (H.Rnd(2) == 0 ? x9 : H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x3);
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use2(x3, x2);
                }
                H.Act();
                object x13 = a0;
            }
        }
        sum = sum * 5 + H.Use2(H.Make(85), H.Make(38));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F36(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(98)), H.Make(sum & 63));
                    try
                    {
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            try
                            {
                                a0 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                Pair p6 = H.MakePair(H.Make(sum & 63), x2);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            H.Next();
                            try
                            {
                                sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
                                x1 = H.Make(sum & 63);
                                x2 = H.Make(sum & 63);
                            }
                            finally
                            {
                                object x7 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(a0, H.Pass(x1));
                                sum = sum * 5 + H.Use(x2);
                            }
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        object x8 = a0;
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                }
                object x9 = H.Func();
                sum = sum * 5 + H.Use(a0);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1)
            {
                if (H.Rnd(2) == 0)
                {
                    object x10 = H.Func();
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            H.Direct();
                            x10 = H.Make(sum & 63);
                            object x11 = x10;
                        }
                        catch (E1)
                        {
                            Pair p12 = H.MakePair(H.Func(), x2);
                            sum = sum * 5 + H.Use(p12.A);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            Pair p13 = H.MakePair(H.Pass(H.Make(80)), a0);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x10);
                        }
                        H.Direct();
                    }
                    else
                    {
                        x2 = Array.Find(H.Pairs, H.Find).Item1;
                    }
                    break;
                }
                else
                {
                    GC.WaitForPendingFinalizers();
                    Array.Sort(H.Two, H.Cmp);
                }
                sum = sum * 5 + H.Use2(x2, H.Pass(H.Pass(H.Make(sum & 63))));
            }
            H.Direct();
            x1 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(40))));
            sum = sum * 5 + H.Use(a0);
            H.Act();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x3);
            Array.Sort(H.Two, H.Cmp);
            try
            {
                sum = sum * 5 + H.Use2(H.Make(29), H.Pass(H.Make(sum & 63)));
            }
            finally
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(16)));
                    H.Direct();
                    object x7 = H.Make(sum & 63);
                }
                sum = sum * 5 + H.Use2(x5, H.Make(72));
            }
            try
            {
                try
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1) when (H.Use(a0) != 28)
                            {
                                object x8 = x5;
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x5, H.Make(22));
                            }
                            catch (Exception) when (H.Use(x1) != 7)
                            {
                                object x9 = H.Make(2);
                                x5 = H.Make(36);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                        }
                    }
                    catch (E2)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(a0);
                    }
                }
                finally
                {
                    for (int i10 = 0; i10 < 3; i10++)
                    {
                        try
                        {
                            try
                            {
                                object x11 = x5;
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(x1, null);
                                object x12 = H.Make(40);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(x2));
                            }
                            H.Next();
                            H.Next();
                            Pair p13 = H.MakePair(H.Func(), x2);
                        }
                        catch (E2)
                        {
                            object x14 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        H.Next();
                        sum = sum * 5 + H.Use2(x1, H.Func());
                        x1 = a0;
                        object x15 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x15);
                    }
                    sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(21) : x3));
                }
                H.Next();
            }
            finally
            {
                object x16 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            if (H.Rnd(3) == 0)
            {
                object x5 = H.Pass(null);
                if (H.Rnd(3) == 0)
                {
                    object x6 = H.Make(sum & 63);
                }
            }
            try
            {
                sum = sum * 5 + H.Use(a0);
                GC.Collect();
            }
            catch (InvalidOperationException)
            {
                object x7 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x2);
                throw;
            }
            H.Act();
            object x8 = a0;
            Pair p9 = H.MakePair(H.Make(sum & 63), x2);
            for (int i10 = 0; i10 < 3; i10++)
            {
                sum = sum * 5 + H.Use(x3);
                try
                {
                    object x11 = x1;
                    sum = sum * 5 + H.Use(p9.A);
                    Pair p12 = H.MakePair(H.Make(16), x11);
                    C9.Touch();
                }
                finally
                {
                    object x13 = x2;
                    x2 = H.Make(89);
                    sum = sum * 5 + H.Use2(H.Func(), H.Func());
                }
                Array.Sort(H.Two, H.Cmp);
                if (H.Rnd(3) == 0)
                {
                    H.Next();
                    try
                    {
                        H.Direct();
                        H.Direct();
                    }
                    catch (InvalidOperationException) when (H.Use(x2) != 12)
                    {
                        object x14 = H.Make(62);
                        sum = sum * 5 + H.Use2(p9.A, H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Pass(H.Make(65)) : x2));
                    }
                    catch (Exception)
                    {
                        a0 = H.Make(35);
                        p9 = H.MakePair(a0, H.Make(sum & 63));
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                else
                {
                    Array.Sort(H.Two, H.Cmp);
                }
            }
            C12.Touch();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = H.Func();
            sum = sum * 5 + H.Use(x1);
            try
            {
                try
                {
                    H.Direct();
                }
                finally
                {
                    sum = sum * 5 + H.Use(x1);
                    try
                    {
                        x1 = H.Make(16);
                    }
                    catch (InvalidOperationException)
                    {
                        H.Act();
                        x1 = H.Func();
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        a0 = x1;
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Sort();
            }
            catch (E2) when (H.Use(x1) != 7)
            {
                object x3 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(60));
                try
                {
                    sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), a0);
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(x3);
                        sum = sum * 5 + H.Use(x1);
                    }
                    else
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                    }
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(43));
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(a0);
                }
                GC.Collect();
                sum = sum * 5 + H.Use(x1);
            }
            H.Act();
            a0 = Array.Find(H.Pairs, H.Find).Item1;
            object x4 = a0;
            sum = sum * 5 + H.Use2(H.Make(55), H.Make(3));
        }
        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : a0)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = (H.Rnd(2) == 0 ? H.Make(16) : H.Make(sum & 63));
            sum = sum * 5 + H.Use(x1);
            try
            {
                H.Next();
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                sum = sum * 5 + H.Use2(x1, H.Func());
            }
            object x3 = H.Make(90);
            try
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Make(85)), a0);
            }
            finally
            {
                H.Sort();
                for (int i4 = 0; i4 < 2; i4++)
                {
                    H.Act();
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        object x5 = x3;
                        GC.WaitForPendingFinalizers();
                    }
                    catch (E2)
                    {
                        x1 = H.Make(sum & 63);
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x3);
                            Pair p6 = H.MakePair(H.Func(), x3);
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(a0);
                            H.Next();
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(H.Pass(x1), a0);
                        throw;
                    }
                }
                sum = sum * 5 + H.Use2(a0, null);
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(3) == 0)
            {
                object x4 = H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass(H.Make(42))));
                break;
            }
            else
            {
                try
                {
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    try
                    {
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(a0);
                                Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                            }
                            else
                            {
                                object x7 = Array.Find(H.Pairs, H.Find).Item1;
                            }
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                object x9 = H.Pass(H.Make(62));
                                x1 = H.Pass(H.Make(sum & 63));
                            }
                            a0 = H.Make(44);
                        }
                        if (H.Rnd(3) == 0)
                        {
                            H.Sort();
                            H.Sort();
                            continue;
                        }
                        else
                        {
                            x2 = H.Make(sum & 63);
                            object x10 = H.Make(67);
                        }
                        H.Direct();
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use2(H.Func(), x2);
                            sum = sum * 5 + H.Use2(H.Make(3), H.Make(69));
                            GC.Collect();
                            break;
                        }
                        object x11 = null;
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(51)), H.Func());
                        throw;
                    }
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                }
                H.Next();
            }
            object x12 = H.Make(19);
            object x13 = H.Pass(H.Make(sum & 63));
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(H.Make(39), (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1));
            for (int i3 = 0; i3 < 3; i3++)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                object x5 = H.Pass(H.Func());
                                Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                                object x7 = H.Pass(H.Make(sum & 63));
                                H.Direct();
                            }
                            catch (InvalidOperationException)
                            {
                                object x8 = H.Pass(H.Make(41));
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            C7.Touch();
                            Pair p9 = H.MakePair(H.Make(59), a0);
                        }
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            if (H.Rnd(3) == 0)
                            {
                                x1 = H.Make(91);
                                H.Sort();
                                GC.WaitForPendingFinalizers();
                            }
                            try
                            {
                                H.Act();
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            H.Direct();
                        }
                        catch (E1)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                a0 = H.Make(92);
                                H.Direct();
                            }
                            catch (E1)
                            {
                                Pair p10 = H.MakePair(a0, a0);
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        object x11 = H.Make(sum & 63);
                        H.Direct();
                    }
                    catch (InvalidOperationException)
                    {
                        H.Next();
                        GC.Collect();
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                    Pair p12 = H.MakePair(H.Make(sum & 63), x1);
                    object x13 = H.Make(sum & 63);
                    Array.Sort(H.Two, H.Cmp);
                }
                a0 = H.Pass(H.Make(sum & 63));
            }
            Pair p14 = H.MakePair(H.Func(), x1);
            object x15 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                a0 = H.Make(sum & 63);
                try
                {
                    a0 = H.Pass(H.Make(sum & 63));
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        H.Direct();
                        GC.WaitForPendingFinalizers();
                    }
                    catch (InvalidOperationException)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.WaitForPendingFinalizers();
                }
                catch (Exception)
                {
                    try
                    {
                        a0 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use(a0);
                        H.Direct();
                        GC.WaitForPendingFinalizers();
                    }
                    catch (E1)
                    {
                        object x3 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    try
                    {
                        for (int i4 = 0; i4 < 3; i4++)
                        {
                            sum = sum * 5 + H.Use(a0);
                            H.Act();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(7));
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use(a0);
                        }
                        else
                        {
                            a0 = null;
                            sum = sum * 5 + H.Use(a0);
                        }
                        sum = sum * 5 + H.Use2(H.Make(42), (H.Rnd(2) == 0 ? H.Pass(H.Make(38)) : H.Make(48)));
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                break;
            }
            H.Next();
            object x5 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)) : a0);
            Pair p6 = H.MakePair(H.Make(26), x5);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                try
                {
                    sum = sum * 5 + H.Use2(x1, H.Make(90));
                    H.Direct();
                }
                catch (InvalidOperationException)
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            try
                            {
                                Pair p4 = H.MakePair(H.Make(85), x2);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                object x5 = H.Make(29);
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                object x7 = H.Make(86);
                                C4.Touch();
                                GC.Collect();
                                GC.WaitForPendingFinalizers();
                            }
                            a0 = H.Make(sum & 63);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(a0);
                            Pair p8 = H.MakePair(H.Make(65), x1);
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(7)));
                            throw;
                        }
                        H.Next();
                        x2 = H.Make(11);
                        x2 = H.Make(sum & 63);
                        continue;
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                GC.Collect();
            }
            else
            {
                a0 = H.Make(9);
                sum = sum * 5 + H.Use(x2);
            }
            x2 = H.Pass(H.Make(sum & 63));
            x2 = H.Make(0);
            H.Next();
            a0 = H.Func();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                sum = sum * 5 + H.Use(x2);
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        object x6 = x3;
                        H.Next();
                        continue;
                    }
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                GC.WaitForPendingFinalizers();
                                Array.Sort(H.Two, H.Cmp);
                                H.Act();
                            }
                            catch (E2)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(H.Make(46), H.Pass(H.Make(sum & 63)));
                            }
                            H.Sort();
                            try
                            {
                                x2 = H.Pass(H.Make(54));
                                a0 = H.Make(55);
                                H.Next();
                                H.Next();
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(3));
                                sum = sum * 5 + H.Use2(x1, H.Make(55));
                                sum = sum * 5 + H.Use2(a0, H.Make(21));
                            }
                            GC.WaitForPendingFinalizers();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                x3 = H.Func();
                            }
                            sum = sum * 5 + H.Use2(x3, H.Make(26));
                        }
                        C12.Touch();
                    }
                    sum = sum * 5 + H.Use(x1);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            a0 = H.Make(sum & 63);
                            object x7 = H.Make(sum & 63);
                        }
                        catch (E1) when (H.Use(a0) != 50)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                Pair p8 = H.MakePair(H.Func(), x3);
                                a0 = H.Func();
                            }
                            x2 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(x3, H.Pass(x3));
                        }
                        catch (Exception)
                        {
                            C1.Touch();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(20));
                            sum = sum * 5 + H.Use2(x1, H.Make(72));
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    sum = sum * 5 + H.Use(x2);
                    throw;
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x2);
                }
                H.Next();
                sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Make(sum & 63));
                object x9 = H.Make(61);
            }
            GC.WaitForPendingFinalizers();
            H.Direct();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(H.Func(), x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                a0 = H.Make(59);
                object x5 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(26)));
                H.Direct();
            }
            catch (InvalidOperationException) when (H.Use(a0) != 47)
            {
                try
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            sum = sum * 5 + H.Use(x3);
                            if (H.Rnd(2) == 0)
                            {
                                object x6 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use2(x1, H.Func());
                            }
                            object x7 = H.Make(sum & 63);
                            GC.Collect();
                        }
                        finally
                        {
                            try
                            {
                                object x8 = H.Pass(H.Pass(H.Make(45)));
                                x2 = H.Pass(H.Func());
                                x3 = x2;
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(null, H.Make(50));
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        x2 = H.Make(sum & 63);
                        H.Sort();
                    }
                    finally
                    {
                        x3 = (H.Rnd(2) == 0 ? x1 : H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x1);
                    }
                    object x9 = H.Make(4);
                    x1 = (H.Rnd(2) == 0 ? H.Func() : H.Func());
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? a0 : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func())));
                    sum = sum * 5 + H.Use2(x1, H.Func());
                }
                H.Act();
                sum = sum * 5 + H.Use2(H.Make(10), H.Make(6));
            }
            if (H.Rnd(2) == 0)
            {
                try
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x2);
                        GC.Collect();
                    }
                    finally
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            H.Act();
                        }
                        catch (E1)
                        {
                            try
                            {
                                Pair p10 = H.MakePair(H.Make(96), x1);
                                sum = sum * 5 + H.Use(x2);
                                object x11 = H.Make(sum & 63);
                                H.Direct();
                            }
                            finally
                            {
                                C11.Touch();
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x3);
                            }
                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(x3);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    object x12 = H.Pass(H.Make(sum & 63));
                }
                catch (E2) when (H.Use(x1) != 42)
                {
                    x1 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use(x2);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Direct();
            }
            object x13 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(a0, H.Make(3));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            H.Direct();
            a0 = x1;
            sum = sum * 5 + H.Use(x1);
            H.Next();
            for (int i4 = 0; i4 < 2; i4++)
            {
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                Array.Sort(H.Two, H.Cmp);
                if (H.Rnd(3) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                }
            }
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(2) == 0)
            {
                try
                {
                    for (int i3 = 0; i3 < 2; i3++)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                a0 = H.Make(22);
                                object x4 = H.Make(37);
                                object x5 = null;
                            }
                            if (H.Rnd(3) == 0)
                            {
                                x1 = a0;
                                a0 = H.Make(92);
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                break;
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                a0 = H.Make(36);
                                H.Direct();
                            }
                            catch (E1)
                            {
                                C0.Touch();
                                object x6 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception) when (H.Use(a0) != 15)
                            {
                                a0 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                                throw;
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        Pair p7 = H.MakePair(x1, x1);
                        p7 = H.MakePair(a0, H.Pass(H.Make(16)));
                        a0 = H.Make(75);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        try
                        {
                            H.Direct();
                            if (H.Rnd(2) == 0)
                            {
                                Pair p9 = H.MakePair(H.Make(sum & 63), a0);
                                Pair p10 = H.MakePair(H.Make(sum & 63), a0);
                            }
                            H.Act();
                        }
                        finally
                        {
                            x1 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Make(23), H.Make(sum & 63));
                        sum = sum * 5 + H.Use(a0);
                        C11.Touch();
                    }
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(H.Make(51), H.Make(sum & 63));
                    H.Act();
                    sum = sum * 5 + H.Use2(H.Make(61), Array.Find(H.Pairs, H.Find).Item1);
                }
                H.Next();
                object x11 = H.Make(35);
            }
            sum = sum * 5 + H.Use(x1);
            Array.Sort(H.Two, H.Cmp);
            object x12 = H.Make(65);
            Pair p13 = H.MakePair(H.Make(sum & 63), a0);
            Array.Sort(H.Two, H.Cmp);
            x1 = H.Make(17);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x2);
            for (int i4 = 0; i4 < 3; i4++)
            {
                sum = sum * 5 + H.Use2(H.Make(27), H.Pass(H.Make(sum & 63)));
                if (H.Rnd(3) == 0)
                {
                    object x5 = H.Func();
                    x2 = x2;
                    H.Direct();
                }
                else
                {
                    sum = sum * 5 + H.Use2(H.Pass(H.Pass(x1)), H.Make(sum & 63));
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(40)));
                            sum = sum * 5 + H.Use2(x1, a0);
                            x1 = a0;
                        }
                        catch (Exception)
                        {
                            object x6 = H.Pass(H.Make(30));
                            sum = sum * 5 + H.Use(x1);
                        }
                        C2.Touch();
                    }
                    catch (InvalidOperationException)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        Pair p7 = H.MakePair(x2, a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    C0.Touch();
                }
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(H.Make(34), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                if (H.Rnd(3) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x1);
                        x1 = H.Make(sum & 63);
                        continue;
                    }
                    else
                    {
                        try
                        {
                            for (int i4 = 0; i4 < 2; i4++)
                            {
                                H.Next();
                                H.Direct();
                                object x5 = H.Make(50);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            x1 = x1;
                            sum = sum * 5 + H.Use(a0);
                        }
                        object x6 = H.Make(sum & 63);
                    }
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        sum = sum * 5 + H.Use(a0);
                        if (H.Rnd(2) == 0)
                        {
                            C8.Touch();
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Pass(a0), H.Make(sum & 63));
                                H.Next();
                                H.Next();
                            }
                            catch (E1)
                            {
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(74));
                            }
                            catch (Exception)
                            {
                                object x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Make(44), (H.Rnd(2) == 0 ? H.Pass(H.Make(13)) : H.Make(76)));
                            }
                            C11.Touch();
                            sum = sum * 5 + H.Use(x1);
                            continue;
                        }
                        try
                        {
                            x1 = a0;
                            Pair p10 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : H.Make(53)), a0);
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(x1);
                                Pair p11 = H.MakePair(x1, a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            else
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                        catch (E2) when (H.Use(x1) != 21)
                        {
                            x1 = H.Make(42);
                            H.Next();
                            sum = sum * 5 + H.Use2(a0, H.Pass(a0));
                        }
                        H.Sort();
                    }
                }
                x1 = (H.Rnd(2) == 0 ? H.Make(62) : H.Pass(H.Make(sum & 63)));
                x1 = Array.Find(H.Pairs, H.Find).Item1;
                C1.Touch();
                sum = sum * 5 + H.Use2(a0, H.Func());
            }
            object x12 = a0;
            a0 = H.Make(97);
            a0 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x1);
            H.Next();
            x1 = H.Make(37);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x1);
            try
            {
                object x4 = a0;
                GC.Collect();
            }
            catch (E2)
            {
                try
                {
                    a0 = (H.Rnd(2) == 0 ? x2 : x2);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException) when (H.Use(x1) != 38)
                {
                    object x5 = a0;
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                H.Next();
                sum = sum * 5 + H.Use(x2);
            }
            C8.Touch();
            H.Direct();
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        Pair p6 = H.MakePair(H.Make(65), x1);
                        Pair p7 = H.MakePair(H.Pass(H.Make(99)), x2);
                        H.Next();
                    }
                    catch (E2)
                    {
                        object x8 = x1;
                        try
                        {
                            H.Next();
                            H.Act();
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use2(x8, H.Func());
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Sort();
                    try
                    {
                        x1 = H.Make(sum & 63);
                    }
                    catch (E2) when (H.Use(x2) != 23)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(x1) != 21)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                x1 = H.Make(77);
                                object x9 = a0;
                                object x10 = H.Make(55);
                                continue;
                            }
                            else
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x2);
                            }
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(2)), Array.Find(H.Pairs, H.Find).Item1);
                            if (H.Rnd(3) == 0)
                            {
                                GC.Collect();
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x2);
                            }
                            else
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            break;
                        }
                        else
                        {
                            Pair p11 = H.MakePair(H.Make(17), x1);
                            x1 = x1;
                        }
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                }
            }
            H.Act();
            Pair p12 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), x2);
            H.Next();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(95);
            if (H.Rnd(2) == 0)
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        object x5 = H.Pass(H.Pass(H.Make(85)));
                        sum = sum * 5 + H.Use(x1);
                    }
                    else
                    {
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            Pair p7 = H.MakePair(H.Make(sum & 63), x2);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                            if (H.Rnd(2) == 0)
                            {
                                x1 = H.Pass(H.Make(18));
                                H.Next();
                                p7 = H.MakePair(x2, H.Make(sum & 63));
                            }
                            try
                            {
                                H.Direct();
                                object x8 = x2;
                                object x9 = H.Make(70);
                                H.Next();
                            }
                            catch (E2)
                            {
                                x1 = H.Pass(H.Make(56));
                                p7 = H.MakePair(a0, H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(a0, x2);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            for (int i10 = 0; i10 < 3; i10++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Sort();
                            }
                        }
                        a0 = (H.Rnd(2) == 0 ? H.Make(0) : H.Make(sum & 63));
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                catch (E2) when (H.Use(x2) != 22)
                {
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use2(H.Make(23), null);
                H.Direct();
            }
            else
            {
                Pair p11 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                sum = sum * 5 + H.Use2(H.Make(75), H.Make(70));
            }
            Array.Sort(H.Two, H.Cmp);
            H.Direct();
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            object x12 = H.Make(41);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(6));
                        break;
                    }
                    else
                    {
                        for (int i3 = 0; i3 < 2; i3++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(28));
                            }
                            else
                            {
                                GC.WaitForPendingFinalizers();
                            }
                            sum = sum * 5 + H.Use(x1);
                            for (int i4 = 0; i4 < 3; i4++)
                            {
                                H.Next();
                                Pair p5 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                            }
                            x1 = x1;
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                x1 = H.Func();
                                sum = sum * 5 + H.Use(x1);
                                object x7 = H.Make(7);
                                Pair p8 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                                Pair p9 = H.MakePair(H.Pass(x1), x7);
                            }
                        }
                    }
                    H.Act();
                    C2.Touch();
                }
                else
                {
                    sum = sum * 5 + H.Use(a0);
                    Array.Sort(H.Two, H.Cmp);
                }
                sum = sum * 5 + H.Use(x1);
                continue;
            }
            H.Sort();
            sum = sum * 5 + H.Use2(a0, H.Pass(x1));
            x1 = H.Func();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                H.Next();
                C10.Touch();
            }
            catch (Exception)
            {
                object x5 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x2);
            }
            Array.Sort(H.Two, H.Cmp);
            try
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    try
                    {
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            try
                            {
                                Pair p8 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                                object x9 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                x3 = H.Make(sum & 63);
                                Pair p10 = H.MakePair(H.Make(14), x1);
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(94));
                                C3.Touch();
                                sum = sum * 5 + H.Use(x3);
                                throw;
                            }
                            H.Direct();
                            H.Next();
                            try
                            {
                                object x11 = H.Make(63);
                            }
                            finally
                            {
                                object x12 = H.Pass(H.Func());
                                sum = sum * 5 + H.Use2(x2, H.Make(37));
                            }
                            H.Act();
                            try
                            {
                                H.Direct();
                            }
                            finally
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                            }
                            H.Next();
                        }
                        GC.Collect();
                    }
                    catch (E2)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                        throw;
                    }
                    object x13 = H.Func();
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException)
            {
                object x14 = x1;
                if (H.Rnd(3) == 0)
                {
                    x14 = H.Func();
                }
                else
                {
                    sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(60)));
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use2(a0, H.Pass(null));
            }
            H.Next();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x3);
            sum = sum * 5 + H.Use2(H.Make(29), H.Make(6));
            a0 = x2;
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(3) == 0)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    Pair p5 = H.MakePair(H.Make(sum & 63), a0);
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        Pair p7 = H.MakePair(x1, x2);
                        a0 = a0;
                    }
                }
                GC.Collect();
                continue;
            }
            else
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            object x8 = H.Func();
                            continue;
                        }
                        sum = sum * 5 + H.Use(x2);
                        H.Direct();
                    }
                    catch (InvalidOperationException)
                    {
                        object x9 = H.Make(74);
                        sum = sum * 5 + H.Use2(null, H.Make(sum & 63));
                        throw;
                    }
                    catch (Exception) when (H.Use(x1) != 7)
                    {
                        try
                        {
                            H.Direct();
                            H.Act();
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? null : x2), H.Func());
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(94));
                            throw;
                        }
                        catch (Exception)
                        {
                            H.Sort();
                            sum = sum * 5 + H.Use2(x1, a0);
                        }
                        a0 = H.Pass(H.Make(55));
                        sum = sum * 5 + H.Use(a0);
                    }
                    C5.Touch();
                }
                try
                {
                    H.Sort();
                    object x10 = H.Func();
                }
                finally
                {
                    Pair p11 = H.MakePair(H.Make(sum & 63), x1);
                    sum = sum * 5 + H.Use(x2);
                }
                H.Act();
            }
            sum = sum * 5 + H.Use(x2);
            object x12 = H.Make(45);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = x1;
            object x3 = H.Make(82);
            try
            {
                a0 = H.Pass(a0);
                GC.Collect();
            }
            catch (InvalidOperationException)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use(x1);
            }
            a0 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : Array.Find(H.Pairs, H.Find).Item1);
            sum = sum * 5 + H.Use(x3);
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x4);
            if (H.Rnd(2) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(87)));
                x4 = H.Make(sum & 63);
                return sum;
            }
            try
            {
                Array.Sort(H.Two, H.Cmp);
                try
                {
                    try
                    {
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1) when (H.Use(x1) != 24)
                        {
                            a0 = H.Pass(H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(a0, H.Make(99));
                        }
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                C14.Touch();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x4, H.Func());
                                H.Sort();
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                            }
                            sum = sum * 5 + H.Use(a0);
                            H.Next();
                            object x7 = H.Make(44);
                        }
                        object x8 = H.Pass(H.Make(67));
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        H.Act();
                        sum = sum * 5 + H.Use2(x4, H.Pass(H.Make(15)));
                        sum = sum * 5 + H.Use(x4);
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use2(x2, H.Func());
                    sum = sum * 5 + H.Use(x2);
                }
                finally
                {
                    a0 = H.Make(sum & 63);
                    Pair p9 = H.MakePair(H.Func(), a0);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(sum & 63))));
                }
                H.Direct();
                sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Pass(H.Make(sum & 63)));
                H.Next();
            }
            catch (E2) when (H.Use(x2) != 30)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(x2, H.Make(30));
                sum = sum * 5 + H.Use2(H.Pass(null), H.Make(13));
            }
            catch (Exception)
            {
                object x10 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            H.Next();
            x1 = H.Make(81);
        }
        sum = sum * 5 + H.Use2(H.Pass(x1), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                object x5 = H.Pass(H.Func());
                object x6 = (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63));
                sum = sum * 5 + H.Use(x2);
                try
                {
                    object x7 = H.Pass(x6);
                    H.Direct();
                }
                finally
                {
                    sum = sum * 5 + H.Use(x5);
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(x2);
                        Array.Sort(H.Two, H.Cmp);
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x5);
                            try
                            {
                                Pair p9 = H.MakePair((H.Rnd(2) == 0 ? a0 : H.Pass(H.Make(35))), x2);
                                H.Next();
                            }
                            catch (E1)
                            {
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x2);
                                throw;
                            }
                        }
                    }
                    sum = sum * 5 + H.Use(x2);
                }
                H.Act();
                object x10 = H.Func();
            }
            if (H.Rnd(2) == 0)
            {
                H.Next();
            }
            sum = sum * 5 + H.Use(x1);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(x1, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass(H.Pass(H.Make(80)))), H.Func());
            try
            {
                try
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)));
                        C9.Touch();
                        sum = sum * 5 + H.Use(x3);
                    }
                    sum = sum * 5 + H.Use2(x2, H.Func());
                    H.Sort();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Make(48) : Array.Find(H.Pairs, H.Find).Item1));
                }
            }
            finally
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    H.Act();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    H.Next();
                    object x6 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                }
                GC.Collect();
                x3 = H.Func();
                sum = sum * 5 + H.Use(x2);
            }
            C5.Touch();
            GC.WaitForPendingFinalizers();
            H.Direct();
            sum = sum * 5 + H.Use(a0);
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
