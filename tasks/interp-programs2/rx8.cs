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
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                Pair p5 = H.MakePair(null, x1);
                Array.Sort(H.Two, H.Cmp);
                GC.WaitForPendingFinalizers();
            }
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use(x1);
            for (int i6 = 0; i6 < 3; i6++)
            {
                try
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(x2, a0);
                    }
                    catch (E1) when (H.Use(x2) != 31)
                    {
                        sum = sum * 5 + H.Use(a0);
                        x2 = H.Make(88);
                        sum = sum * 5 + H.Use2(x1, a0);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            H.Direct();
                            try
                            {
                                x1 = H.Make(38);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                a0 = H.Make(1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use(x2);
                            H.Next();
                        }
                        finally
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Sort();
                                object x8 = H.Make(17);
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use(x1);
                    }
                    object x9 = Array.Find(H.Pairs, H.Find).Item1;
                    GC.Collect();
                    H.Sort();
                }
                catch (Exception) when (H.Use(x1) != 52)
                {
                    Pair p10 = H.MakePair(H.Make(92), x2);
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(a0);
                    object x11 = H.Pass(H.Pass(H.Pass(H.Make(46))));
                    sum = sum * 5 + H.Use(x2);
                }
                H.Act();
                a0 = H.Make(sum & 63);
            }
            object x12 = H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass(H.Make(53))));
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Make(38)), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(x2, H.Func());
            if (H.Rnd(3) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
                C4.Touch();
                x3 = H.Pass(H.Make(sum & 63));
            }
            sum = sum * 5 + H.Use2(H.Make(80), H.Make(sum & 63));
            for (int i5 = 0; i5 < 3; i5++)
            {
                Pair p6 = H.MakePair(H.Func(), x1);
                sum = sum * 5 + H.Use2(x3, H.Make(21));
                try
                {
                    object x7 = H.Make(sum & 63);
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass(x2)));
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            H.Next();
                            try
                            {
                                object x9 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                                H.Next();
                            }
                            catch (E2) when (H.Use(x1) != 54)
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(p6.B, H.Make(55));
                            }
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        try
                        {
                            H.Sort();
                            sum = sum * 5 + H.Use2(H.Make(27), H.Func());
                        }
                        finally
                        {
                            object x10 = H.Make(4);
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(a0, H.Make(23));
                        }
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        H.Act();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Sort();
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                }
                H.Next();
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                H.Direct();
                sum = sum * 5 + H.Use(a0);
                H.Act();
                sum = sum * 5 + H.Use(x1);
            }
            for (int i4 = 0; i4 < 3; i4++)
            {
                Array.Sort(H.Two, H.Cmp);
                H.Act();
                a0 = x1;
                Pair p5 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
            }
            for (int i6 = 0; i6 < 2; i6++)
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Pass(a0)), H.Make(27));
                sum = sum * 5 + H.Use(a0);
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        try
                        {
                            object x7 = H.Pass(H.Func());
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(98));
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                        GC.Collect();
                        H.Direct();
                    }
                    catch (E2)
                    {
                        x1 = H.Make(10);
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass(x1)), H.Pass(H.Make(sum & 63)));
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    Pair p8 = H.MakePair(H.Make(40), x1);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception) when (H.Use(a0) != 3)
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception) when (H.Use(a0) != 30)
                {
                    object x9 = H.Make(sum & 63);
                    object x10 = H.Make(90);
                    sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Make(7));
                }
                H.Direct();
                H.Sort();
            }
            H.Next();
        }
        sum = sum * 5 + H.Use2(x1, a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                x1 = H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(51)));
                object x5 = H.Make(91);
                H.Act();
                break;
            }
            if (H.Rnd(3) == 0)
            {
                a0 = x3;
            }
            else
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    sum = sum * 5 + H.Use(a0);
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                    try
                    {
                        x1 = H.Make(16);
                        H.Direct();
                        H.Act();
                    }
                    catch (E1)
                    {
                        try
                        {
                            x3 = H.Make(sum & 63);
                            Pair p7 = H.MakePair(x2, x2);
                            object x8 = H.Make(40);
                        }
                        finally
                        {
                            object x9 = H.Make(sum & 63);
                            H.Direct();
                            sum = sum * 5 + H.Use2(H.Make(18), H.Make(69));
                        }
                        H.Act();
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        throw;
                    }
                }
            }
            Pair p10 = H.MakePair(H.Pass(H.Make(33)), x1);
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x2);
            object x11 = H.Func();
            Pair p12 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(sum & 63))), x1);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                H.Direct();
                object x4 = H.Make(45);
                for (int i5 = 0; i5 < 2; i5++)
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            object x6 = H.Make(sum & 63);
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(a0);
                        }
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Func()), (H.Rnd(2) == 0 ? H.Pass(x4) : H.Make(sum & 63)));
                                H.Direct();
                                H.Direct();
                            }
                            catch (E1)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
                        GC.WaitForPendingFinalizers();
                    }
                    finally
                    {
                        C13.Touch();
                        Pair p7 = H.MakePair(H.Make(63), a0);
                        sum = sum * 5 + H.Use2(H.Func(), H.Func());
                    }
                    C8.Touch();
                    object x8 = H.Make(31);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(68));
                    H.Direct();
                }
            }
            sum = sum * 5 + H.Use(a0);
            Pair p9 = H.MakePair(H.Make(sum & 63), a0);
            H.Sort();
        }
        sum = sum * 5 + H.Use2(a0, a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = (H.Rnd(2) == 0 ? H.Pass(x2) : H.Make(sum & 63));
            if (H.Rnd(2) == 0)
            {
                x2 = H.Make(sum & 63);
                for (int i5 = 0; i5 < 2; i5++)
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(x4, H.Make(70));
                            x4 = H.Make(28);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1) when (H.Use(x2) != 28)
                        {
                            object x7 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            x4 = a0;
                            sum = sum * 5 + H.Use2(x2, H.Make(47));
                        }
                        H.Next();
                        Pair p8 = H.MakePair(H.Make(14), x2);
                    }
                    try
                    {
                        x2 = H.Func();
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use2(x4, H.Make(41));
                            sum = sum * 5 + H.Use(x1);
                            break;
                        }
                        try
                        {
                            object x9 = H.Make(sum & 63);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(x2);
                            try
                            {
                                C0.Touch();
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(a0);
                                x2 = x1;
                                sum = sum * 5 + H.Use2(H.Make(48), H.Make(sum & 63));
                            }
                            catch (Exception) when (H.Use(a0) != 55)
                            {
                                Pair p10 = H.MakePair(a0, x2);
                                sum = sum * 5 + H.Use2(x1, H.Func());
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x4);
                        }
                        H.Direct();
                    }
                    catch (E2)
                    {
                        object x11 = H.Make(21);
                        sum = sum * 5 + H.Use(x4);
                    }
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(5) : x4), Array.Find(H.Pairs, H.Find).Item1);
                }
                C1.Touch();
            }
            else
            {
                object x12 = a0;
            }
            H.Sort();
            sum = sum * 5 + H.Use2(x2, a0);
            Pair p13 = H.MakePair(H.Make(sum & 63), x2);
            p13 = H.MakePair(a0, H.Make(sum & 63));
            x2 = H.Func();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                sum = sum * 5 + H.Use(a0);
                for (int i4 = 0; i4 < 2; i4++)
                {
                    try
                    {
                        try
                        {
                            Pair p5 = H.MakePair(a0, a0);
                            GC.Collect();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x6 = a0;
                            }
                            catch (Exception) when (H.Use(a0) != 10)
                            {
                                a0 = a0;
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use(a0);
                        try
                        {
                            object x7 = H.Make(sum & 63);
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(H.Make(86), Array.Find(H.Pairs, H.Find).Item1);
                            }
                            else
                            {
                                object x8 = H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass(H.Make(sum & 63))));
                                object x9 = x1;
                            }
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        catch (Exception)
                        {
                            Pair p10 = H.MakePair(H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))), a0);
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(x1) : x1), H.Make(80));
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.WaitForPendingFinalizers();
                    H.Direct();
                    GC.Collect();
                    sum = sum * 5 + H.Use2(x1, H.Func());
                }
            }
            H.Act();
            a0 = H.Make(52);
            H.Next();
            x1 = H.Make(22);
            H.Next();
        }
        sum = sum * 5 + H.Use2(H.Make(31), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                GC.Collect();
                sum = sum * 5 + H.Use(x1);
                x1 = H.Make(sum & 63);
            }
            catch (E2)
            {
                try
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                    try
                    {
                        for (int i3 = 0; i3 < 3; i3++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(H.Make(78), x1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            a0 = H.Make(sum & 63);
                        }
                        H.Act();
                    }
                    catch (Exception)
                    {
                        a0 = H.Make(sum & 63);
                        Pair p4 = H.MakePair(H.Func(), x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use(a0);
                    object x5 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception) when (H.Use(a0) != 11)
                {
                    sum = sum * 5 + H.Use(x1);
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
            }
            object x6 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : a0);
            H.Next();
            sum = sum * 5 + H.Use2(x6, H.Func());
            H.Sort();
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(18));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x1);
            a0 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(a0);
            x3 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(94);
            object x6 = a0;
            object x7 = H.Make(sum & 63);
            for (int i8 = 0; i8 < 2; i8++)
            {
                try
                {
                    x1 = H.Pass((H.Rnd(2) == 0 ? x1 : H.Make(sum & 63)));
                    Array.Sort(H.Two, H.Cmp);
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    sum = sum * 5 + H.Use(x7);
                    a0 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use2(H.Pass(a0), H.Pass(H.Pass(H.Make(39))));
                }
                H.Act();
                for (int i9 = 0; i9 < 3; i9++)
                {
                    try
                    {
                        H.Direct();
                        H.Next();
                        try
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(89));
                            x7 = H.Make(sum & 63);
                            H.Direct();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                object x10 = H.Make(81);
                                Pair p11 = H.MakePair(H.Make(86), x5);
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                                H.Sort();
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(null, H.Pass(H.Func()));
                                sum = sum * 5 + H.Use2(x3, x7);
                                throw;
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use(x5);
                            throw;
                        }
                        H.Next();
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(15));
                        sum = sum * 5 + H.Use(x6);
                    }
                    H.Next();
                    x6 = H.Make(sum & 63);
                    x6 = H.Make(sum & 63);
                }
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
            H.Act();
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
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                                GC.WaitForPendingFinalizers();
                            }
                            finally
                            {
                                x1 = x3;
                                Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                            try
                            {
                                a0 = H.Pass(H.Func());
                                object x6 = H.Make(92);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException) when (H.Use(x3) != 46)
                            {
                                object x7 = H.Make(15);
                                Pair p8 = H.MakePair(H.Make(95), x3);
                                sum = sum * 5 + H.Use2(H.Func(), Array.Find(H.Pairs, H.Find).Item1);
                            }
                            H.Direct();
                            object x9 = H.Make(59);
                        }
                        else
                        {
                            GC.WaitForPendingFinalizers();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        break;
                    }
                }
                catch (E1)
                {
                    object x10 = x3;
                    sum = sum * 5 + H.Use2(x3, H.Func());
                }
                H.Sort();
            }
            finally
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(H.Make(34), H.Make(69));
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            GC.Collect();
            sum = sum * 5 + H.Use(x2);
            x1 = H.Func();
            if (H.Rnd(3) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
                object x4 = H.Func();
                return sum;
            }
            else
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    GC.WaitForPendingFinalizers();
                }
                catch (E1)
                {
                    x2 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(58))) : H.Pass(H.Make(sum & 63))));
                    throw;
                }
            }
            try
            {
                Array.Sort(H.Two, H.Cmp);
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(a0);
                        object x5 = H.Pass(H.Make(71));
                        continue;
                    }
                    else
                    {
                        try
                        {
                            try
                            {
                                Pair p6 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
                                object x7 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x7);
                            }
                            finally
                            {
                                H.Next();
                                x2 = H.Pass(x2);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            H.Next();
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                                C8.Touch();
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            Pair p9 = H.MakePair(H.Func(), a0);
                            sum = sum * 5 + H.Use2(x2, H.Func());
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        GC.WaitForPendingFinalizers();
                    }
                    C4.Touch();
                    a0 = H.Pass(H.Make(9));
                    H.Direct();
                }
                catch (InvalidOperationException)
                {
                    H.Direct();
                    sum = sum * 5 + H.Use2(a0, H.Make(85));
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x2);
                }
                Array.Sort(H.Two, H.Cmp);
                C5.Touch();
                GC.Collect();
            }
            catch (E2)
            {
                H.Act();
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(a0);
            }
            GC.Collect();
            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            Pair p10 = H.MakePair(H.Make(13), x1);
        }
        sum = sum * 5 + H.Use2(a0, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            try
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        object x5 = H.Func();
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                Pair p8 = H.MakePair(H.Make(41), x5);
                                sum = sum * 5 + H.Use(x2);
                                Pair p9 = H.MakePair(H.Pass(H.Make(23)), x3);
                                Pair p10 = H.MakePair(H.Make(sum & 63), x2);
                            }
                            x3 = H.Make(0);
                            try
                            {
                                H.Direct();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                object x11 = H.Make(29);
                                sum = sum * 5 + H.Use(x5);
                            }
                            catch (Exception)
                            {
                                x1 = H.Make(32);
                                sum = sum * 5 + H.Use(x5);
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            H.Sort();
                            Pair p12 = H.MakePair(H.Make(sum & 63), x5);
                            try
                            {
                                p12 = H.MakePair(x5, Array.Find(H.Pairs, H.Find).Item1);
                                C7.Touch();
                            }
                            catch (E2)
                            {
                                object x13 = H.Make(33);
                                object x14 = x2;
                                sum = sum * 5 + H.Use(x5);
                            }
                            catch (Exception) when (H.Use(x5) != 42)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(33));
                                sum = sum * 5 + H.Use(x5);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                    }
                    catch (Exception)
                    {
                        x1 = H.Make(9);
                        x1 = H.Pass(H.Pass(x1));
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.Collect();
                    x1 = H.Pass(x2);
                }
                H.Next();
            }
            catch (E1) when (H.Use(x2) != 47)
            {
                Array.Sort(H.Two, H.Cmp);
                H.Next();
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception) when (H.Use(a0) != 60)
            {
                x1 = H.Make(44);
                Pair p15 = H.MakePair(H.Make(sum & 63), x3);
                sum = sum * 5 + H.Use2(x3, H.Make(43));
            }
            H.Direct();
            x1 = H.Make(sum & 63);
            x3 = H.Make(76);
            H.Next();
            Pair p16 = H.MakePair(H.Func(), x2);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            x1 = H.Make(35);
            for (int i5 = 0; i5 < 2; i5++)
            {
                try
                {
                    H.Sort();
                    H.Next();
                    object x6 = x1;
                    H.Next();
                }
                catch (E2)
                {
                    H.Next();
                    try
                    {
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            Pair p8 = H.MakePair(H.Make(sum & 63), x2);
                            if (H.Rnd(3) == 0)
                            {
                                H.Direct();
                                x2 = H.Make(sum & 63);
                            }
                            try
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                a0 = null;
                                p8 = H.MakePair(x3, H.Make(42));
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(68))), x3);
                            }
                        }
                        x3 = H.Pass(H.Pass(H.Func()));
                        Pair p9 = H.MakePair(x1, a0);
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use2(a0, H.Make(79));
                    }
                    catch (Exception)
                    {
                        C5.Touch();
                        GC.Collect();
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use2(a0, H.Func());
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
                Pair p10 = H.MakePair(H.Make(sum & 63), a0);
            }
            x1 = H.Pass(H.Func());
            sum = sum * 5 + H.Use(x1);
            Pair p11 = H.MakePair(x2, a0);
            H.Sort();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                object x4 = H.Make(0);
                if (H.Rnd(2) == 0)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        object x6 = H.Make(49);
                        if (H.Rnd(3) == 0)
                        {
                            C2.Touch();
                            try
                            {
                                C6.Touch();
                                x1 = H.Make(97);
                            }
                            finally
                            {
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x6);
                            }
                            H.Next();
                            try
                            {
                                x4 = H.Make(57);
                                sum = sum * 5 + H.Use(x6);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x6);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Sort();
                        }
                        else
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use2(x4, null);
                            }
                        }
                        Pair p7 = H.MakePair(x2, x4);
                        sum = sum * 5 + H.Use2(x2, H.Make(90));
                    }
                    Pair p8 = H.MakePair(x1, x2);
                    break;
                }
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(x2);
                    x2 = x1;
                    x1 = H.Make(sum & 63);
                }
                else
                {
                    sum = sum * 5 + H.Use2(H.Make(94), (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass(H.Make(50))) : H.Make(sum & 63)));
                }
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            sum = sum * 5 + H.Use2(null, H.Pass((H.Rnd(2) == 0 ? H.Make(79) : H.Make(84))));
            sum = sum * 5 + H.Use(x1);
            x1 = H.Make(29);
            H.Act();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(12) : H.Func()), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    Pair p5 = H.MakePair(x1, x1);
                }
                else
                {
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                    }
                    finally
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x3);
                            }
                        }
                        finally
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                Pair p7 = H.MakePair(a0, x1);
                                GC.Collect();
                                GC.Collect();
                                sum = sum * 5 + H.Use(p7.A);
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Next();
                }
                try
                {
                    try
                    {
                        try
                        {
                            a0 = H.Pass(x1);
                            if (H.Rnd(3) == 0)
                            {
                                H.Direct();
                            }
                            else
                            {
                                H.Act();
                            }
                            object x8 = H.Func();
                        }
                        catch (E1) when (H.Use(x3) != 2)
                        {
                            C9.Touch();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Func())), H.Make(sum & 63));
                                C2.Touch();
                                sum = sum * 5 + H.Use(x3);
                            }
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                object x10 = H.Pass(H.Pass(H.Make(sum & 63)));
                                H.Direct();
                            }
                            catch (E1)
                            {
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(47));
                                sum = sum * 5 + H.Use(x3);
                            }
                            H.Next();
                            break;
                        }
                        H.Next();
                    }
                    finally
                    {
                        object x11 = Array.Find(H.Pairs, H.Find).Item1;
                        x1 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(a0, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                    }
                    sum = sum * 5 + H.Use(x1);
                    x3 = H.Make(sum & 63);
                    C14.Touch();
                }
                catch (Exception) when (H.Use(x1) != 22)
                {
                    object x12 = H.Make(27);
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                catch (Exception) when (H.Use(x3) != 41)
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use2(a0, x1);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
            }
            else
            {
                Pair p13 = H.MakePair(x3, x2);
            }
            sum = sum * 5 + H.Use(x3);
            sum = sum * 5 + H.Use(a0);
            H.Direct();
        }
        sum = sum * 5 + H.Use2(H.Make(34), Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = a0;
            Pair p5 = H.MakePair(H.Pass(H.Func()), a0);
            try
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                        C0.Touch();
                        GC.Collect();
                    }
                    if (H.Rnd(3) == 0)
                    {
                        object x9 = H.Make(29);
                        if (H.Rnd(3) == 0)
                        {
                            H.Sort();
                            H.Next();
                            if (H.Rnd(2) == 0)
                            {
                                a0 = H.Pass(H.Make(sum & 63));
                            }
                            else
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(x9);
                            }
                            break;
                        }
                        object x10 = H.Make(81);
                    }
                    else
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                p5 = H.MakePair(a0, H.Make(sum & 63));
                                H.Next();
                            }
                            finally
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x2);
                            }
                            GC.WaitForPendingFinalizers();
                            object x11 = H.Pass(H.Make(99));
                            break;
                        }
                        try
                        {
                            H.Direct();
                            a0 = Array.Find(H.Pairs, H.Find).Item1;
                            H.Sort();
                        }
                        catch (Exception)
                        {
                            object x12 = x1;
                            for (int i13 = 0; i13 < 2; i13++)
                            {
                                p5 = H.MakePair(x2, H.Pass(H.Make(55)));
                                Pair p14 = H.MakePair(H.Func(), p5.B);
                                Array.Sort(H.Two, H.Cmp);
                                x1 = x2;
                                object x15 = H.Make(sum & 63);
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                    }
                    object x16 = H.Func();
                    H.Act();
                }
                H.Next();
            }
            catch (Exception) when (H.Use(x4) != 10)
            {
                C0.Touch();
                sum = sum * 5 + H.Use2(p5.B, H.Make(12));
                throw;
            }
            Array.Sort(H.Two, H.Cmp);
            C5.Touch();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    try
                    {
                        GC.WaitForPendingFinalizers();
                        try
                        {
                            x1 = H.Pass(H.Pass(H.Make(73)));
                            H.Next();
                        }
                        catch (Exception)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            object x4 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(H.Make(60), null);
                        }
                        H.Direct();
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Pass(H.Make(sum & 63))));
                                continue;
                            }
                        }
                        finally
                        {
                            GC.WaitForPendingFinalizers();
                            try
                            {
                                object x5 = H.Make(22);
                                object x6 = H.Pass(H.Make(sum & 63));
                                object x7 = H.Make(54);
                            }
                            catch (E2) when (H.Use(x1) != 32)
                            {
                                H.Act();
                                Pair p8 = H.MakePair(H.Make(40), x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                a0 = H.Make(1);
                                Pair p9 = H.MakePair(H.Make(72), x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    catch (InvalidOperationException) when (H.Use(x1) != 57)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    object x10 = H.Make(42);
                    x10 = H.Func();
                    GC.WaitForPendingFinalizers();
                    object x11 = H.Pass(H.Pass(a0));
                }
                a0 = x1;
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception) when (H.Use(x1) != 43)
            {
                sum = sum * 5 + H.Use2(a0, H.Func());
                sum = sum * 5 + H.Use2(x1, H.Make(8));
            }
            catch (Exception) when (H.Use(a0) != 13)
            {
                H.Act();
                sum = sum * 5 + H.Use2(x1, H.Func());
            }
            H.Next();
            sum = sum * 5 + H.Use(a0);
            Array.Sort(H.Two, H.Cmp);
            H.Act();
            C0.Touch();
            C0.Touch();
            H.Next();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                H.Next();
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use2(H.Pass(x3), (H.Rnd(2) == 0 ? H.Make(94) : H.Pass(H.Make(84))));
                }
                else
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x2);
                        try
                        {
                            GC.WaitForPendingFinalizers();
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(x1);
                                x1 = H.Make(7);
                            }
                        }
                        catch (Exception)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Next();
                        object x5 = H.Make(sum & 63);
                        H.Next();
                    }
                    catch (Exception)
                    {
                        H.Next();
                        object x6 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(55)));
                    }
                    H.Act();
                }
                sum = sum * 5 + H.Use2(x2, H.Pass(null));
                H.Direct();
            }
            catch (E1)
            {
                H.Act();
                sum = sum * 5 + H.Use2(H.Make(10), H.Make(4));
            }
            H.Sort();
            C9.Touch();
            H.Direct();
            sum = sum * 5 + H.Use2(x3, H.Make(32));
            H.Next();
            object x7 = H.Make(73);
            Pair p8 = H.MakePair(x1, a0);
        }
        sum = sum * 5 + H.Use2(a0, H.Pass(x2));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Pair p4 = H.MakePair(x2, x1);
            GC.WaitForPendingFinalizers();
            if (H.Rnd(2) == 0)
            {
                try
                {
                    H.Direct();
                    Pair p5 = H.MakePair(H.Make(30), x1);
                    try
                    {
                        p5 = H.MakePair(p4.B, H.Make(66));
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                C8.Touch();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            GC.Collect();
                            H.Next();
                        }
                        finally
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(74));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(89)), a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                object x6 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x2);
                                object x7 = H.Func();
                            }
                            catch (InvalidOperationException)
                            {
                                object x8 = H.Make(93);
                                x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(p4.B, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(p4.B);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    catch (E2) when (H.Use(x2) != 25)
                    {
                        sum = sum * 5 + H.Use2(H.Make(8), H.Pass((H.Rnd(2) == 0 ? H.Make(64) : H.Pass(H.Make(10)))));
                        sum = sum * 5 + H.Use2(p4.B, x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    GC.WaitForPendingFinalizers();
                }
                catch (E1) when (H.Use(x1) != 6)
                {
                    H.Next();
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x2);
                }
                catch (Exception)
                {
                    object x9 = x2;
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    sum = sum * 5 + H.Use(a0);
                }
                GC.Collect();
                object x10 = H.Pass(H.Make(sum & 63));
                sum = sum * 5 + H.Use(x2);
            }
            else
            {
                Array.Sort(H.Two, H.Cmp);
            }
            object x11 = H.Pass(H.Make(6));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                try
                {
                    H.Next();
                    object x3 = x1;
                }
                finally
                {
                    try
                    {
                        try
                        {
                            try
                            {
                                object x4 = H.Make(sum & 63);
                                a0 = x1;
                                H.Sort();
                            }
                            catch (InvalidOperationException)
                            {
                                a0 = null;
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Act();
                            try
                            {
                                object x5 = H.Make(19);
                                Pair p6 = H.MakePair(x5, x1);
                                H.Next();
                            }
                            catch (Exception) when (H.Use(a0) != 6)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(39)));
                            }
                            catch (Exception)
                            {
                                object x7 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x1, H.Make(2));
                            }
                            H.Direct();
                            try
                            {
                                object x8 = H.Make(46);
                                sum = sum * 5 + H.Use(x8);
                                H.Direct();
                            }
                            catch (E1) when (H.Use(a0) != 5)
                            {
                                H.Act();
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : Array.Find(H.Pairs, H.Find).Item1)));
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            if (H.Rnd(2) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                a0 = a0;
                            }
                            else
                            {
                                Pair p9 = H.MakePair(H.Make(7), x1);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                        GC.WaitForPendingFinalizers();
                    }
                    catch (Exception)
                    {
                        H.Next();
                        x1 = H.Make(98);
                        sum = sum * 5 + H.Use(x1);
                    }
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                }
                H.Sort();
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                a0 = a0;
                object x10 = H.Pass(H.Make(41));
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            Pair p11 = H.MakePair(H.Func(), a0);
            object x12 = H.Pass(H.Make(sum & 63));
            sum = sum * 5 + H.Use(p11.A);
            x12 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, Array.Find(H.Pairs, H.Find).Item1);
            try
            {
                sum = sum * 5 + H.Use2(H.Make(39), Array.Find(H.Pairs, H.Find).Item1);
                sum = sum * 5 + H.Use(x2);
            }
            catch (InvalidOperationException)
            {
                x3 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(93))));
                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? x1 : H.Make(96)));
            }
            H.Act();
            sum = sum * 5 + H.Use2(x2, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
            H.Direct();
            for (int i5 = 0; i5 < 3; i5++)
            {
                if (H.Rnd(2) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                }
                else
                {
                    sum = sum * 5 + H.Use(x2);
                }
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            sum = sum * 5 + H.Use(x3);
                            Pair p7 = H.MakePair(H.Func(), x2);
                            x3 = H.Make(sum & 63);
                            x1 = H.Pass((H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? H.Make(50) : H.Make(sum & 63))));
                        }
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                            x3 = H.Pass(H.Make(67));
                            x1 = x3;
                        }
                    }
                    catch (E1) when (H.Use(a0) != 17)
                    {
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    H.Next();
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                }
                sum = sum * 5 + H.Use(a0);
            }
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                Pair p4 = H.MakePair(H.Make(44), a0);
                H.Direct();
            }
            sum = sum * 5 + H.Use(a0);
            try
            {
                try
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                object x6 = Array.Find(H.Pairs, H.Find).Item1;
                                GC.Collect();
                            }
                            catch (E1)
                            {
                                x1 = H.Pass(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            C2.Touch();
                            break;
                        }
                        else
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                a0 = H.Make(23);
                            }
                            catch (E1) when (H.Use(a0) != 10)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(x1, x1);
                            }
                            catch (Exception)
                            {
                                a0 = H.Pass(null);
                                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(sum & 63) : null));
                            }
                            H.Sort();
                            object x7 = H.Make(87);
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    try
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        try
                        {
                            try
                            {
                                x1 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                                object x8 = H.Make(69);
                            }
                            catch (Exception) when (H.Use(x1) != 21)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(a0, H.Make(98));
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                            object x9 = H.Make(sum & 63);
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(a0);
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            x1 = H.Make(sum & 63);
                            x1 = x1;
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.Collect();
                    }
                    finally
                    {
                        object x10 = H.Func();
                        sum = sum * 5 + H.Use2(x1, x1);
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                finally
                {
                    Pair p11 = H.MakePair(H.Func(), x1);
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Func(), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                C13.Touch();
            }
            finally
            {
                H.Sort();
                sum = sum * 5 + H.Use(x1);
            }
            H.Sort();
            x1 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                sum = sum * 5 + H.Use2(H.Func(), x1);
                sum = sum * 5 + H.Use(x1);
            }
            try
            {
                sum = sum * 5 + H.Use2(x1, H.Pass(x2));
            }
            catch (E1) when (H.Use(a0) != 60)
            {
                H.Next();
                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            }
            GC.WaitForPendingFinalizers();
            object x6 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
            sum = sum * 5 + H.Use2(a0, H.Make(61));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                try
                {
                    H.Act();
                    try
                    {
                        a0 = H.Make(10);
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            H.Act();
                            H.Next();
                            try
                            {
                                a0 = H.Pass(a0);
                                H.Direct();
                            }
                            finally
                            {
                                object x5 = x2;
                                sum = sum * 5 + H.Use2(H.Make(7), H.Make(93));
                            }
                            break;
                        }
                        else
                        {
                            if (H.Rnd(3) == 0)
                            {
                                Pair p6 = H.MakePair(H.Make(54), x2);
                                H.Next();
                                Pair p7 = H.MakePair(H.Make(67), x1);
                            }
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                    object x8 = H.Make(sum & 63);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException) when (H.Use(a0) != 45)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    object x9 = H.Make(0);
                    sum = sum * 5 + H.Use(x2);
                }
                C4.Touch();
                for (int i10 = 0; i10 < 2; i10++)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use2(x1, H.Make(64));
                    sum = sum * 5 + H.Use2(H.Make(49), (H.Rnd(2) == 0 ? H.Make(55) : H.Make(45)));
                    x1 = H.Make(sum & 63);
                }
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
            }
            C3.Touch();
            sum = sum * 5 + H.Use2(a0, H.Func());
            a0 = H.Make(38);
        }
        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            Pair p4 = H.MakePair(H.Make(sum & 63), x2);
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    x1 = H.Make(2);
                    H.Direct();
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        sum = sum * 5 + H.Use(a0);
                        x1 = H.Pass(null);
                    }
                    sum = sum * 5 + H.Use(x2);
                }
                if (H.Rnd(2) == 0)
                {
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            Array.Sort(H.Two, H.Cmp);
                        }
                        sum = sum * 5 + H.Use(x1);
                        object x8 = H.Pass(H.Make(43));
                        Pair p9 = H.MakePair(H.Make(sum & 63), x8);
                        x8 = H.Make(11);
                    }
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        try
                        {
                            object x10 = H.Make(sum & 63);
                            H.Sort();
                        }
                        catch (E1)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use(x2);
                    }
                    sum = sum * 5 + H.Use(p4.A);
                    continue;
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2)
            {
                object x11 = H.Make(sum & 63);
                Pair p12 = H.MakePair(H.Make(sum & 63), x1);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
            }
            catch (Exception)
            {
                Array.Sort(H.Two, H.Cmp);
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), (H.Rnd(2) == 0 ? H.Make(67) : p4.A));
            }
            H.Sort();
            sum = sum * 5 + H.Use(x1);
            C9.Touch();
        }
        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(80));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                object x4 = H.Pass(H.Make(76));
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(37));
                for (int i5 = 0; i5 < 2; i5++)
                {
                    H.Sort();
                    try
                    {
                        object x6 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1);
                        object x7 = H.Make(94);
                        H.Next();
                    }
                    catch (E2)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(x1);
                            object x8 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(x1));
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(77) : H.Pass(H.Make(sum & 63))), H.Make(75));
                        throw;
                    }
                    Array.Sort(H.Two, H.Cmp);
                    object x9 = H.Pass(H.Pass(H.Make(sum & 63)));
                    try
                    {
                        GC.WaitForPendingFinalizers();
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x10 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x4);
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                C8.Touch();
                            }
                            finally
                            {
                                C6.Touch();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Pass(H.Make(88))));
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            Pair p11 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                            GC.Collect();
                        }
                        catch (E1)
                        {
                            Pair p12 = H.MakePair(H.Func(), x1);
                            sum = sum * 5 + H.Use2(x1, null);
                        }
                        catch (Exception)
                        {
                            object x13 = H.Make(sum & 63);
                            object x14 = H.Make(22);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        GC.Collect();
                    }
                    catch (E1)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x9, H.Make(4));
                    }
                    catch (Exception) when (H.Use(x9) != 48)
                    {
                        sum = sum * 5 + H.Use(x4);
                        sum = sum * 5 + H.Use2(H.Make(83), a0);
                    }
                    GC.WaitForPendingFinalizers();
                }
                object x15 = H.Pass(H.Pass(x4));
            }
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            sum = sum * 5 + H.Use2(H.Make(63), a0);
            sum = sum * 5 + H.Use(x1);
            GC.WaitForPendingFinalizers();
            GC.Collect();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(H.Make(12), x1);
            try
            {
                a0 = H.Pass(H.Make(86));
            }
            catch (InvalidOperationException) when (H.Use(x2) != 28)
            {
                H.Next();
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception) when (H.Use(a0) != 21)
            {
                sum = sum * 5 + H.Use(x2);
                try
                {
                    a0 = H.Make(12);
                    try
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                x1 = H.Make(sum & 63);
                                object x6 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                            a0 = H.Make(49);
                            H.Act();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                x1 = x1;
                                x1 = H.Make(sum & 63);
                                C8.Touch();
                            }
                            catch (InvalidOperationException)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Act();
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Sort();
                        H.Next();
                    }
                    finally
                    {
                        GC.Collect();
                        H.Direct();
                        sum = sum * 5 + H.Use(x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(H.Make(63), H.Pass(H.Make(1)));
                    sum = sum * 5 + H.Use2(x2, H.Make(49));
                    sum = sum * 5 + H.Use2(p5.B, H.Pass(H.Func()));
                }
                sum = sum * 5 + H.Use2(x1, H.Pass(x1));
            }
            C1.Touch();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x3);
            object x7 = H.Make(29);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(98);
            if (H.Rnd(2) == 0)
            {
                x5 = (H.Rnd(2) == 0 ? H.Pass(H.Func()) : H.Pass(H.Make(27)));
                try
                {
                    object x6 = H.Make(38);
                    GC.WaitForPendingFinalizers();
                }
                catch (E1) when (H.Use(x5) != 5)
                {
                    Pair p7 = H.MakePair(H.Make(3), x2);
                    if (H.Rnd(2) == 0)
                    {
                        H.Direct();
                        x1 = H.Func();
                        p7 = H.MakePair(x5, H.Make(86));
                        continue;
                    }
                    else
                    {
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(x2);
                                Pair p9 = H.MakePair(H.Func(), x2);
                                sum = sum * 5 + H.Use(x5);
                                break;
                            }
                            x2 = a0;
                            C4.Touch();
                            x1 = H.Make(sum & 63);
                            H.Act();
                        }
                        GC.WaitForPendingFinalizers();
                    }
                    sum = sum * 5 + H.Use(x5);
                }
                H.Next();
            }
            H.Next();
            sum = sum * 5 + H.Use2(x3, H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(86))));
            x1 = H.Make(sum & 63);
            H.Next();
        }
        sum = sum * 5 + H.Use2(x2, H.Make(13));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                sum = sum * 5 + H.Use(x2);
                for (int i6 = 0; i6 < 2; i6++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                    }
                    else
                    {
                        try
                        {
                            H.Act();
                        }
                        finally
                        {
                            H.Act();
                            sum = sum * 5 + H.Use2(x3, x1);
                        }
                        H.Act();
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? H.Make(8) : H.Make(sum & 63))), H.Make(81));
                                H.Act();
                            }
                            catch (E1) when (H.Use(x2) != 36)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use2(x3, H.Func());
                            }
                            H.Sort();
                            C0.Touch();
                        }
                        catch (E1)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                H.Next();
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Direct();
                    }
                    if (H.Rnd(3) == 0)
                    {
                        a0 = H.Make(sum & 63);
                        object x7 = H.Make(40);
                        sum = sum * 5 + H.Use(x3);
                        continue;
                    }
                    else
                    {
                        sum = sum * 5 + H.Use2(H.Func(), H.Func());
                    }
                    object x8 = H.Make(81);
                    sum = sum * 5 + H.Use(x1);
                    H.Sort();
                }
                x2 = H.Make(17);
                H.Sort();
            }
            Array.Sort(H.Two, H.Cmp);
            H.Sort();
            sum = sum * 5 + H.Use2(x1, H.Make(64));
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(72));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    x1 = H.Make(sum & 63);
                    try
                    {
                        Pair p5 = H.MakePair(H.Make(12), x1);
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            a0 = H.Pass(a0);
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                object x7 = H.Func();
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(H.Make(42), H.Make(32));
                            }
                            H.Next();
                        }
                        x2 = H.Make(sum & 63);
                    }
                    catch (InvalidOperationException)
                    {
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            sum = sum * 5 + H.Use(x1);
                            if (H.Rnd(3) == 0)
                            {
                                object x9 = Array.Find(H.Pairs, H.Find).Item1;
                                H.Sort();
                            }
                        }
                        sum = sum * 5 + H.Use2(x1, a0);
                    }
                    catch (Exception)
                    {
                        C6.Touch();
                        H.Act();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    GC.WaitForPendingFinalizers();
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use2(x3, H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63))));
                    object x10 = H.Make(90);
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    H.Direct();
                    H.Sort();
                    sum = sum * 5 + H.Use(a0);
                }
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use2(x3, H.Pass(a0));
                H.Direct();
            }
            catch (Exception)
            {
                C8.Touch();
                object x11 = x2;
                sum = sum * 5 + H.Use(a0);
            }
            H.Sort();
            x1 = H.Make(74);
            sum = sum * 5 + H.Use(a0);
            object x12 = H.Make(sum & 63);
            object x13 = H.Func();
            Pair p14 = H.MakePair(H.Make(72), a0);
            Pair p15 = H.MakePair(H.Pass(H.Func()), x2);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Pass(H.Make(7))));
                Pair p4 = H.MakePair(a0, a0);
            }
            C12.Touch();
            Pair p5 = H.MakePair(H.Make(sum & 63), x1);
            if (H.Rnd(2) == 0)
            {
                object x6 = H.Make(29);
                break;
            }
            try
            {
                sum = sum * 5 + H.Use2(x1, H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(48)) : H.Pass(H.Make(8)))));
                H.Direct();
            }
            catch (Exception)
            {
                for (int i7 = 0; i7 < 2; i7++)
                {
                    try
                    {
                        try
                        {
                            H.Next();
                            object x8 = Array.Find(H.Pairs, H.Find).Item1;
                            GC.Collect();
                        }
                        catch (Exception) when (H.Use(a0) != 26)
                        {
                            Pair p9 = H.MakePair(null, x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                        x1 = H.Make(sum & 63);
                    }
                    catch (Exception)
                    {
                        x1 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Make(92) : (H.Rnd(2) == 0 ? a0 : x1)));
                    }
                    H.Direct();
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Make(28), H.Pass(H.Func()));
                        H.Direct();
                    }
                    finally
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                    H.Next();
                    H.Next();
                }
                try
                {
                    try
                    {
                        x1 = Array.Find(H.Pairs, H.Find).Item1;
                        H.Act();
                    }
                    catch (E2) when (H.Use(a0) != 6)
                    {
                        object x10 = H.Pass(H.Make(80));
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    catch (Exception)
                    {
                        Pair p11 = H.MakePair((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63)), x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                }
                catch (E1) when (H.Use(x1) != 49)
                {
                    x1 = x1;
                    object x12 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()));
                }
                C8.Touch();
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            C8.Touch();
        }
        sum = sum * 5 + H.Use2(a0, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass(H.Make(68)))), H.Make(47));
                Pair p5 = H.MakePair(H.Make(25), a0);
                H.Next();
            }
            finally
            {
                try
                {
                    sum = sum * 5 + H.Use2(x2, H.Make(91));
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            x3 = (H.Rnd(2) == 0 ? H.Func() : H.Pass(x2));
                            GC.WaitForPendingFinalizers();
                        }
                        finally
                        {
                            object x6 = x1;
                            H.Direct();
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Next();
                        object x7 = H.Pass(H.Func());
                        sum = sum * 5 + H.Use(x1);
                    }
                    else
                    {
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                x3 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x3);
                                H.Direct();
                            }
                            finally
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x3);
                            }
                            GC.Collect();
                        }
                        Pair p9 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1) when (H.Use(x3) != 48)
                {
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(7))), H.Make(27));
                }
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            H.Direct();
            a0 = x2;
            H.Direct();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use(a0);
                C13.Touch();
            }
            catch (InvalidOperationException)
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    C6.Touch();
                    GC.Collect();
                    try
                    {
                        sum = sum * 5 + H.Use2(null, H.Make(3));
                        try
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            object x4 = H.Make(sum & 63);
                            if (H.Rnd(2) == 0)
                            {
                                a0 = H.Make(41);
                                break;
                            }
                            H.Next();
                        }
                        catch (E1) when (H.Use(x1) != 2)
                        {
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x6 = a0;
                                x1 = H.Make(sum & 63);
                                C10.Touch();
                            }
                            if (H.Rnd(3) == 0)
                            {
                                Pair p7 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                                break;
                            }
                            else
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63)));
                            H.Direct();
                        }
                        catch (E1)
                        {
                            a0 = H.Make(3);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                        GC.Collect();
                    }
                    catch (E2)
                    {
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            Pair p9 = H.MakePair(H.Pass(H.Make(60)), x1);
                            sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? x1 : a0));
                            Pair p10 = H.MakePair(H.Pass(H.Func()), x1);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception) when (H.Use(a0) != 60)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Func());
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.WaitForPendingFinalizers();
                    Pair p11 = H.MakePair(H.Pass(H.Make(77)), x1);
                }
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(49)) : H.Pass(H.Make(39))) : x1));
            }
            H.Sort();
            Array.Sort(H.Two, H.Cmp);
            x1 = H.Func();
            sum = sum * 5 + H.Use2(H.Make(15), H.Make(75));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
                GC.Collect();
            }
            finally
            {
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(x1, H.Func());
            }
            H.Direct();
            x1 = H.Make(sum & 63);
            H.Next();
            object x4 = H.Make(95);
            sum = sum * 5 + H.Use2(x1, null);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
            for (int i4 = 0; i4 < 3; i4++)
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(a0);
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        x2 = H.Pass(H.Make(38));
                        try
                        {
                            Pair p6 = H.MakePair(H.Pass(a0), x2);
                        }
                        finally
                        {
                            object x7 = H.Pass(x1);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(86));
                        }
                        H.Next();
                    }
                    break;
                }
                else
                {
                    object x8 = Array.Find(H.Pairs, H.Find).Item1;
                    object x9 = H.Pass(H.Pass(H.Pass(H.Make(74))));
                }
                try
                {
                    GC.Collect();
                }
                catch (Exception)
                {
                    Pair p10 = H.MakePair(H.Make(44), x1);
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                sum = sum * 5 + H.Use(x1);
                try
                {
                    GC.WaitForPendingFinalizers();
                    H.Act();
                }
                finally
                {
                    try
                    {
                        H.Next();
                        C2.Touch();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : x1));
                        try
                        {
                            object x11 = x2;
                            sum = sum * 5 + H.Use(x2);
                            for (int i12 = 0; i12 < 3; i12++)
                            {
                                a0 = a0;
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2) when (H.Use(x2) != 14)
                        {
                            object x13 = H.Make(79);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Act();
                        sum = sum * 5 + H.Use(x1);
                    }
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                }
                H.Direct();
            }
            x1 = H.Make(79);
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
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use2(a0, x2);
                    object x4 = H.Make(sum & 63);
                    if (H.Rnd(3) == 0)
                    {
                        x4 = (H.Rnd(2) == 0 ? H.Func() : x4);
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x6 = H.Make(sum & 63);
                            }
                            C14.Touch();
                            if (H.Rnd(2) == 0)
                            {
                                Pair p7 = H.MakePair(x4, x1);
                            }
                            else
                            {
                                object x8 = H.Make(95);
                                GC.WaitForPendingFinalizers();
                            }
                        }
                    }
                    else
                    {
                        for (int i9 = 0; i9 < 3; i9++)
                        {
                            H.Direct();
                            object x10 = H.Pass(H.Make(77));
                        }
                    }
                }
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use2(x2, H.Make(14));
                    }
                    else
                    {
                        GC.WaitForPendingFinalizers();
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2)
                {
                    x1 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x2);
                }
                H.Direct();
                sum = sum * 5 + H.Use(x2);
            }
            try
            {
                x1 = Array.Find(H.Pairs, H.Find).Item1;
            }
            catch (Exception)
            {
                H.Direct();
                sum = sum * 5 + H.Use(x1);
            }
            x2 = (H.Rnd(2) == 0 ? H.Pass(H.Func()) : H.Make(57));
            object x11 = H.Make(10);
            x2 = H.Make(96);
            object x12 = x2;
            sum = sum * 5 + H.Use(x12);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Next();
            try
            {
                Pair p3 = H.MakePair(H.Make(sum & 63), x1);
                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                GC.Collect();
            }
            catch (InvalidOperationException)
            {
                Pair p4 = H.MakePair(H.Make(76), x1);
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        a0 = H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(58)) : H.Make(24)));
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x7 = Array.Find(H.Pairs, H.Find).Item1;
                                x1 = H.Make(57);
                            }
                            catch (E1)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                p6 = H.MakePair(a0, Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                            if (H.Rnd(2) == 0)
                            {
                                a0 = H.Make(76);
                                sum = sum * 5 + H.Use2(x1, p6.A);
                                Pair p8 = H.MakePair(a0, a0);
                            }
                            else
                            {
                                x1 = H.Make(46);
                            }
                            H.Next();
                        }
                        GC.WaitForPendingFinalizers();
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        GC.Collect();
                        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(64)));
                    }
                    H.Next();
                    try
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                x1 = x1;
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception) when (H.Use(a0) != 56)
                            {
                                H.Next();
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(8)));
                                throw;
                            }
                            C3.Touch();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            p4 = H.MakePair(a0, H.Pass(H.Make(sum & 63)));
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use(x1);
                        }
                        sum = sum * 5 + H.Use2(x1, H.Make(95));
                        C12.Touch();
                    }
                    catch (E2)
                    {
                        x1 = x1;
                        sum = sum * 5 + H.Use2(a0, H.Make(89));
                    }
                    catch (Exception) when (H.Use(p4.A) != 21)
                    {
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(67)), H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x1);
                    }
                    C14.Touch();
                    Pair p9 = H.MakePair(H.Func(), a0);
                }
                else
                {
                    object x10 = H.Func();
                    a0 = x10;
                }
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                object x11 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(35) : Array.Find(H.Pairs, H.Find).Item1) : a0);
                object x12 = H.Pass(a0);
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            a0 = H.Func();
            object x13 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use(x13);
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            x2 = x2;
            for (int i5 = 0; i5 < 3; i5++)
            {
                H.Act();
                Pair p6 = H.MakePair(H.Make(52), a0);
                object x7 = (H.Rnd(2) == 0 ? H.Func() : H.Make(33));
                for (int i8 = 0; i8 < 3; i8++)
                {
                    x2 = H.Pass(H.Pass(H.Pass(H.Make(sum & 63))));
                    object x9 = H.Func();
                    Array.Sort(H.Two, H.Cmp);
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        sum = sum * 5 + H.Use(x9);
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                a0 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use2(x3, H.Func());
                                sum = sum * 5 + H.Use(x3);
                            }
                            else
                            {
                                x9 = H.Make(sum & 63);
                            }
                            try
                            {
                                x7 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use2(H.Pass(a0), x3);
                                object x10 = H.Make(26);
                                GC.Collect();
                            }
                            catch (Exception) when (H.Use(a0) != 56)
                            {
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x7, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                            }
                            catch (Exception)
                            {
                                object x11 = a0;
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Act();
                        }
                        else
                        {
                            Pair p12 = H.MakePair(H.Make(sum & 63), p6.A);
                        }
                        C0.Touch();
                    }
                    catch (Exception) when (H.Use(a0) != 5)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                GC.Collect();
                                break;
                            }
                        }
                        else
                        {
                            Pair p13 = H.MakePair(H.Pass(H.Func()), x3);
                            try
                            {
                                Pair p14 = H.MakePair(H.Make(sum & 63), a0);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                a0 = H.Pass(H.Make(70));
                                sum = sum * 5 + H.Use2(x7, null);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    }
                }
            }
            H.Act();
            sum = sum * 5 + H.Use2(a0, H.Make(69));
            sum = sum * 5 + H.Use2(H.Func(), x1);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            x3 = (H.Rnd(2) == 0 ? H.Make(25) : H.Make(44));
            a0 = H.Make(18);
            Array.Sort(H.Two, H.Cmp);
            x2 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()), H.Make(sum & 63));
                if (H.Rnd(3) == 0)
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        a0 = H.Make(70);
                    }
                    else
                    {
                        x2 = H.Make(67);
                    }
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        x1 = H.Make(sum & 63);
                        C3.Touch();
                    }
                    x2 = H.Make(sum & 63);
                }
                else
                {
                    try
                    {
                        H.Sort();
                        object x5 = H.Make(27);
                        a0 = H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                    }
                    catch (Exception) when (H.Use(x2) != 29)
                    {
                        try
                        {
                            try
                            {
                                Pair p6 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                                H.Direct();
                            }
                            catch (E2) when (H.Use(a0) != 12)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            if (H.Rnd(3) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(a0, x1);
                                sum = sum * 5 + H.Use(x1);
                                break;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use(a0);
                            H.Next();
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                            C5.Touch();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use(x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                continue;
            }
            GC.Collect();
            H.Direct();
            H.Direct();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x2 = H.Make(sum & 63);
            object x4 = H.Pass(null);
            Array.Sort(H.Two, H.Cmp);
            object x5 = H.Pass(H.Pass(H.Make(94)));
            try
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x2);
                        continue;
                    }
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x5);
                        try
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                object x8 = H.Make(sum & 63);
                                object x9 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Pass(H.Make(68)) : x8) : H.Make(57));
                                H.Direct();
                                x9 = null;
                                object x10 = H.Func();
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use2(x4, H.Make(16));
                            C2.Touch();
                        }
                        finally
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(x5);
                        }
                        C14.Touch();
                    }
                    H.Act();
                }
                catch (InvalidOperationException)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x4);
                    throw;
                }
                GC.Collect();
                object x11 = H.Pass(x2);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(x5, H.Make(sum & 63));
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x1);
            }
            H.Act();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            for (int i3 = 0; i3 < 2; i3++)
            {
                object x4 = H.Pass(H.Func());
                sum = sum * 5 + H.Use(a0);
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                x4 = H.Make(71);
                                H.Sort();
                                GC.Collect();
                            }
                            catch (E2) when (H.Use(x4) != 13)
                            {
                                sum = sum * 5 + H.Use2(x1, x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                Pair p5 = H.MakePair(a0, a0);
                                sum = sum * 5 + H.Use(x4);
                            }
                            C0.Touch();
                            H.Act();
                        }
                        catch (E1) when (H.Use(a0) != 12)
                        {
                            object x6 = H.Make(sum & 63);
                            x1 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x4, x1);
                                sum = sum * 5 + H.Use(x1);
                                H.Sort();
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            C13.Touch();
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                        }
                        continue;
                    }
                    else
                    {
                        Array.Sort(H.Two, H.Cmp);
                    }
                    if (H.Rnd(3) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            GC.Collect();
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                a0 = H.Pass(H.Make(sum & 63));
                                H.Direct();
                                Pair p8 = H.MakePair(a0, a0);
                                x4 = H.Pass(H.Make(sum & 63));
                            }
                            a0 = H.Make(sum & 63);
                            break;
                        }
                    }
                    C9.Touch();
                }
                finally
                {
                    object x9 = H.Func();
                    sum = sum * 5 + H.Use(x4);
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Pass(H.Make(89)))), (H.Rnd(2) == 0 ? H.Make(sum & 63) : x4));
                }
                Array.Sort(H.Two, H.Cmp);
            }
            Pair p10 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : H.Make(16)), x1);
            sum = sum * 5 + H.Use2(H.Make(13), x1);
            H.Direct();
            Pair p11 = H.MakePair(H.Pass(H.Pass(H.Make(sum & 63))), x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                H.Direct();
                for (int i4 = 0; i4 < 3; i4++)
                {
                    x1 = (H.Rnd(2) == 0 ? H.Make(12) : H.Make(40));
                    try
                    {
                        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? a0 : H.Pass(H.Make(sum & 63))));
                        C14.Touch();
                    }
                    finally
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            H.Next();
                        }
                        catch (E1)
                        {
                            Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                            sum = sum * 5 + H.Use2(x1, H.Make(70));
                            throw;
                        }
                        catch (Exception)
                        {
                            a0 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(73))) : H.Pass(H.Make(87)));
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Sort();
                }
            }
            try
            {
                C14.Touch();
                GC.Collect();
                H.Next();
            }
            catch (InvalidOperationException) when (H.Use(a0) != 14)
            {
                H.Next();
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception) when (H.Use(x1) != 13)
            {
                sum = sum * 5 + H.Use(x1);
                object x6 = a0;
                sum = sum * 5 + H.Use2(a0, a0);
                throw;
            }
            H.Next();
            sum = sum * 5 + H.Use(x1);
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(x1);
            x1 = H.Make(50);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            GC.Collect();
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    try
                    {
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                a0 = H.Pass(a0);
                                x1 = H.Func();
                            }
                            catch (E2) when (H.Use(x1) != 3)
                            {
                                object x5 = H.Pass(H.Make(sum & 63));
                                H.Next();
                                sum = sum * 5 + H.Use2(a0, H.Func());
                            }
                            catch (Exception)
                            {
                                object x6 = H.Make(44);
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            a0 = null;
                            if (H.Rnd(2) == 0)
                            {
                                object x7 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                                x7 = H.Make(sum & 63);
                                break;
                            }
                            try
                            {
                                H.Next();
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(H.Make(35), x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Sort();
                            x1 = x1;
                        }
                        GC.Collect();
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x1);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                    object x8 = H.Make(96);
                    H.Sort();
                }
                catch (InvalidOperationException) when (H.Use(a0) != 53)
                {
                    x1 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
                try
                {
                    for (int i9 = 0; i9 < 3; i9++)
                    {
                        try
                        {
                            object x10 = H.Make(12);
                            H.Next();
                        }
                        catch (E2) when (H.Use(x1) != 25)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(x1);
                                return sum;
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(a0, a0);
                        }
                        catch (Exception)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Act();
                        Pair p11 = H.MakePair(H.Pass(x1), a0);
                        object x12 = null;
                    }
                    Pair p13 = H.MakePair(H.Make(sum & 63), a0);
                    H.Sort();
                }
                catch (InvalidOperationException)
                {
                    object x14 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                }
                a0 = H.Func();
                x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            object x15 = H.Func();
            Array.Sort(H.Two, H.Cmp);
            Pair p16 = H.MakePair(H.Pass(x15), x15);
            p16 = H.MakePair(a0, Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use2(H.Make(82), H.Pass(H.Func()));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                object x5 = H.Pass(H.Pass(H.Make(sum & 63)));
                try
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(x2);
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
                H.Next();
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x2);
            }
            C1.Touch();
            object x6 = H.Func();
            Array.Sort(H.Two, H.Cmp);
            for (int i7 = 0; i7 < 2; i7++)
            {
                for (int i8 = 0; i8 < 3; i8++)
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(x1);
                        object x9 = x2;
                    }
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        x3 = H.Func();
                        x6 = x6;
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        try
                        {
                            try
                            {
                                object x10 = H.Func();
                                x3 = H.Make(81);
                                H.Direct();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x6);
                            }
                            GC.Collect();
                            object x11 = a0;
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            x3 = H.Make(sum & 63);
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(x6);
                        }
                        catch (Exception) when (H.Use(x6) != 3)
                        {
                            x1 = H.Pass(H.Make(6));
                            sum = sum * 5 + H.Use2(x6, H.Func());
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Direct();
                }
                sum = sum * 5 + H.Use(x3);
                H.Next();
                GC.WaitForPendingFinalizers();
            }
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(a0, H.Func());
            object x3 = H.Make(68);
            object x4 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(a0, a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                H.Direct();
                try
                {
                    object x4 = H.Pass(H.Func());
                    sum = sum * 5 + H.Use2(H.Func(), x4);
                }
                catch (InvalidOperationException)
                {
                    object x5 = x1;
                    if (H.Rnd(3) == 0)
                    {
                        Pair p6 = H.MakePair(H.Make(98), a0);
                        GC.WaitForPendingFinalizers();
                        object x7 = H.Pass(H.Make(96));
                        break;
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        x1 = H.Make(sum & 63);
                    }
                    else
                    {
                        try
                        {
                            try
                            {
                                a0 = H.Func();
                                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(22)));
                                x1 = H.Make(sum & 63);
                            }
                            catch (Exception)
                            {
                                Pair p8 = H.MakePair(x1, x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1)
                        {
                            object x9 = H.Make(38);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception) when (H.Use(a0) != 44)
                        {
                            Pair p10 = H.MakePair(x1, x1);
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use(x1);
                    }
                }
                catch (E2)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(H.Func(), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                }
                catch (Exception)
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use(x1);
                }
                GC.Collect();
            }
            H.Direct();
            sum = sum * 5 + H.Use(x1);
            C1.Touch();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : x1);
            try
            {
                H.Sort();
                try
                {
                    GC.Collect();
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(15));
                    object x4 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        GC.Collect();
                        if (H.Rnd(3) == 0)
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                object x7 = H.Make(sum & 63);
                                H.Direct();
                                object x8 = H.Make(45);
                                x3 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                            }
                        }
                        a0 = H.Func();
                        if (H.Rnd(3) == 0)
                        {
                            H.Next();
                        }
                        Pair p9 = H.MakePair(H.Make(sum & 63), x3);
                    }
                    sum = sum * 5 + H.Use2(a0, H.Make(79));
                    sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                }
                H.Act();
                H.Next();
            }
            catch (E1)
            {
                try
                {
                    a0 = (H.Rnd(2) == 0 ? x1 : H.Make(51));
                }
                catch (Exception) when (H.Use(a0) != 59)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x1);
                }
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception)
            {
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            for (int i10 = 0; i10 < 2; i10++)
            {
                try
                {
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x3 : x1), H.Func());
                    try
                    {
                        x3 = x3;
                        x3 = H.Func();
                        object x11 = x1;
                        H.Act();
                    }
                    catch (E1) when (H.Use(a0) != 17)
                    {
                        object x12 = H.Pass(H.Make(55));
                        Pair p13 = H.MakePair(H.Make(sum & 63), a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        C1.Touch();
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(x1, H.Make(2));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    object x14 = a0;
                }
                catch (Exception) when (H.Use(x3) != 47)
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use2(x1, H.Pass(H.Pass(H.Func())));
                }
                Pair p15 = H.MakePair(H.Pass(H.Func()), a0);
                x3 = H.Make(37);
            }
            H.Next();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(47);
            try
            {
                C5.Touch();
                if (H.Rnd(2) == 0)
                {
                    H.Direct();
                }
                GC.Collect();
            }
            finally
            {
                object x5 = H.Make(95);
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            H.Next();
            H.Direct();
            sum = sum * 5 + H.Use(a0);
            object x6 = x2;
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                H.Next();
                if (H.Rnd(2) == 0)
                {
                    H.Act();
                    return sum;
                }
                else
                {
                    Array.Sort(H.Two, H.Cmp);
                }
                sum = sum * 5 + H.Use(a0);
                object x4 = H.Make(64);
                Pair p5 = H.MakePair(H.Make(36), x1);
            }
            sum = sum * 5 + H.Use(x1);
            x1 = H.Make(sum & 63);
            try
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(16));
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        GC.WaitForPendingFinalizers();
                        a0 = null;
                        break;
                    }
                    else
                    {
                        sum = sum * 5 + H.Use(a0);
                        Array.Sort(H.Two, H.Cmp);
                    }
                }
                finally
                {
                    try
                    {
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            sum = sum * 5 + H.Use(x1);
                            H.Sort();
                            a0 = x1;
                            object x7 = H.Make(48);
                        }
                        x1 = H.Make(77);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(67));
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Make(62) : H.Make(10)));
                    }
                    H.Next();
                    H.Next();
                    sum = sum * 5 + H.Use2(a0, H.Make(40));
                }
                H.Direct();
            }
            catch (E1) when (H.Use(a0) != 39)
            {
                Pair p8 = H.MakePair(H.Make(75), a0);
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(a0, a0);
            for (int i4 = 0; i4 < 2; i4++)
            {
                a0 = H.Pass(H.Make(sum & 63));
                try
                {
                    Pair p5 = H.MakePair(H.Pass(a0), x1);
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    x1 = a0;
                    sum = sum * 5 + H.Use2(p3.A, (H.Rnd(2) == 0 ? H.Make(96) : H.Pass(a0)));
                }
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use2(H.Pass(a0), x1);
            object x6 = H.Make(75);
            sum = sum * 5 + H.Use(a0);
            try
            {
                object x7 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : x6);
                if (H.Rnd(3) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x6);
                        object x8 = Array.Find(H.Pairs, H.Find).Item1;
                    }
                    else
                    {
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                x1 = H.Make(0);
                                Pair p9 = H.MakePair((H.Rnd(2) == 0 ? H.Make(75) : H.Make(sum & 63)), x7);
                                H.Direct();
                            }
                            catch (InvalidOperationException)
                            {
                                a0 = H.Make(18);
                                GC.Collect();
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(null));
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(p3.B);
                                sum = sum * 5 + H.Use2(x7, H.Pass(a0));
                            }
                            GC.Collect();
                            try
                            {
                                object x10 = H.Pass(H.Make(55));
                                C1.Touch();
                            }
                            finally
                            {
                                Pair p11 = H.MakePair(H.Func(), x7);
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                        H.Sort();
                    }
                    object x12 = H.Make(87);
                    H.Sort();
                    break;
                }
            }
            catch (E1) when (H.Use(p3.A) != 33)
            {
                object x13 = H.Make(72);
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception) when (H.Use(a0) != 50)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x6);
            }
            C5.Touch();
            GC.Collect();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(x2, H.Func());
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            for (int i4 = 0; i4 < 2; i4++)
            {
                GC.Collect();
                for (int i5 = 0; i5 < 2; i5++)
                {
                    try
                    {
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        x1 = H.Make(94);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Act();
                    try
                    {
                        object x6 = a0;
                        Array.Sort(H.Two, H.Cmp);
                        C4.Touch();
                    }
                    catch (InvalidOperationException) when (H.Use(a0) != 7)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                x1 = H.Make(sum & 63);
                            }
                            else
                            {
                                a0 = H.Pass(H.Pass(H.Make(2)));
                            }
                            try
                            {
                                object x7 = H.Make(96);
                                x2 = H.Make(55);
                                H.Next();
                            }
                            catch (E1)
                            {
                                x1 = H.Make(sum & 63);
                                C13.Touch();
                                sum = sum * 5 + H.Use2(a0, x2);
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E2) when (H.Use(x2) != 46)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(x2);
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(2)) : H.Func()), H.Func());
                    }
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                }
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            }
            x2 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x1);
            H.Sort();
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Make(14)), null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                try
                {
                    try
                    {
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            H.Act();
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Direct();
                                Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                            }
                            finally
                            {
                                a0 = x2;
                                object x7 = H.Make(77);
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                GC.WaitForPendingFinalizers();
                            }
                            catch (E2)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                            try
                            {
                                H.Direct();
                                C8.Touch();
                            }
                            catch (InvalidOperationException)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x8 = H.Func();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x1, H.Make(33));
                            }
                            GC.Collect();
                            continue;
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        H.Act();
                        object x9 = (H.Rnd(2) == 0 ? x2 : H.Make(42));
                        sum = sum * 5 + H.Use(x2);
                        throw;
                    }
                    Array.Sort(H.Two, H.Cmp);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use2(x2, H.Pass(x1));
                    sum = sum * 5 + H.Use(x1);
                }
                H.Act();
                a0 = H.Pass(H.Func());
                x2 = x2;
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
            }
            Pair p10 = H.MakePair(H.Pass(H.Pass(H.Func())), a0);
            object x11 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1);
            x11 = H.Make(69);
            sum = sum * 5 + H.Use(x11);
            x2 = H.Func();
            a0 = (H.Rnd(2) == 0 ? H.Func() : H.Make(36));
        }
        sum = sum * 5 + H.Use2(a0, null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(25);
            try
            {
                H.Act();
                H.Direct();
            }
            catch (E2)
            {
                GC.Collect();
                sum = sum * 5 + H.Use(x5);
            }
            catch (Exception)
            {
                try
                {
                    x2 = H.Pass(H.Make(sum & 63));
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(x5, H.Make(sum & 63));
                            object x6 = H.Make(38);
                            object x7 = H.Func();
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x3);
                        }
                        catch (Exception) when (H.Use(x3) != 56)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x8 = a0;
                                a0 = H.Make(86);
                            }
                            else
                            {
                                object x9 = H.Func();
                            }
                            object x10 = x3;
                            sum = sum * 5 + H.Use(x2);
                        }
                        GC.Collect();
                        try
                        {
                            GC.WaitForPendingFinalizers();
                            if (H.Rnd(3) == 0)
                            {
                                H.Act();
                                H.Next();
                            }
                            H.Act();
                            H.Act();
                        }
                        catch (E1)
                        {
                            try
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x5);
                                H.Act();
                            }
                            catch (InvalidOperationException)
                            {
                                H.Sort();
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                x2 = H.Make(34);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x3);
                        }
                        catch (Exception) when (H.Use(x2) != 35)
                        {
                            C0.Touch();
                            sum = sum * 5 + H.Use2(x2, H.Pass(H.Func()));
                        }
                        H.Direct();
                        H.Sort();
                    }
                    catch (E1)
                    {
                        H.Direct();
                        object x11 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x1);
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                catch (E1)
                {
                    x5 = H.Func();
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    x1 = H.Pass(H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x5);
                    sum = sum * 5 + H.Use(x2);
                }
                H.Next();
                sum = sum * 5 + H.Use(x2);
            }
            H.Direct();
            GC.Collect();
            object x12 = H.Pass(H.Pass(H.Make(51)));
            object x13 = H.Make(sum & 63);
            x2 = H.Make(37);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = x1;
            object x4 = x3;
            Pair p5 = H.MakePair(x1, x4);
            try
            {
                try
                {
                    x4 = H.Make(5);
                    GC.WaitForPendingFinalizers();
                }
                finally
                {
                    try
                    {
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x4);
                            }
                            if (H.Rnd(2) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            if (H.Rnd(3) == 0)
                            {
                                object x8 = H.Make(52);
                                sum = sum * 5 + H.Use(x8);
                            }
                            else
                            {
                                H.Direct();
                                x1 = H.Make(sum & 63);
                            }
                        }
                        H.Direct();
                    }
                    catch (InvalidOperationException) when (H.Use(x4) != 36)
                    {
                        object x9 = H.Make(85);
                        Pair p10 = H.MakePair(H.Make(93), x3);
                        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Pass(H.Make(sum & 63)))));
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
                if (H.Rnd(2) == 0)
                {
                    H.Next();
                    a0 = H.Make(76);
                }
                for (int i11 = 0; i11 < 2; i11++)
                {
                    try
                    {
                        H.Direct();
                        try
                        {
                            try
                            {
                                x3 = H.Make(39);
                                H.Direct();
                            }
                            finally
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? x3 : H.Make(0)) : x4));
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Sort();
                            Pair p12 = H.MakePair(x1, x4);
                        }
                        catch (E1)
                        {
                            a0 = H.Pass(p5.B);
                            sum = sum * 5 + H.Use(x3);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        object x13 = H.Pass(x1);
                        object x14 = a0;
                        sum = sum * 5 + H.Use(x4);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    Array.Sort(H.Two, H.Cmp);
                    object x15 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x4);
                    x15 = H.Pass((H.Rnd(2) == 0 ? H.Make(28) : H.Pass(H.Make(sum & 63))));
                }
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use(x3);
                throw;
            }
            catch (Exception) when (H.Use(x4) != 37)
            {
                H.Direct();
                GC.Collect();
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1), H.Make(15));
            }
            H.Next();
            Pair p16 = H.MakePair(H.Func(), a0);
            object x17 = a0;
            object x18 = x1;
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(14));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use(a0);
            }
            finally
            {
                x1 = H.Func();
                sum = sum * 5 + H.Use(x1);
            }
            if (H.Rnd(2) == 0)
            {
                Pair p3 = H.MakePair(H.Make(sum & 63), a0);
                for (int i4 = 0; i4 < 3; i4++)
                {
                    object x5 = H.Make(85);
                    sum = sum * 5 + H.Use(x5);
                    if (H.Rnd(2) == 0)
                    {
                        object x6 = a0;
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                continue;
            }
            else
            {
                sum = sum * 5 + H.Use(x1);
            }
            x1 = a0;
            H.Sort();
            a0 = H.Make(93);
            for (int i7 = 0; i7 < 2; i7++)
            {
                object x8 = x1;
                H.Next();
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x8);
            }
            try
            {
                sum = sum * 5 + H.Use2(H.Make(81), x1);
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Func() : H.Make(9)));
                for (int i9 = 0; i9 < 2; i9++)
                {
                    Array.Sort(H.Two, H.Cmp);
                    object x10 = H.Make(sum & 63);
                    if (H.Rnd(3) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            a0 = H.Pass(H.Pass(H.Make(sum & 63)));
                            GC.Collect();
                        }
                        sum = sum * 5 + H.Use2(x1, H.Func());
                    }
                    else
                    {
                        GC.Collect();
                    }
                    object x11 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Make(81), H.Make(9));
                }
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x1 = x1;
            H.Next();
            for (int i4 = 0; i4 < 3; i4++)
            {
                H.Next();
                object x5 = null;
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x2);
                }
                H.Act();
                sum = sum * 5 + H.Use(a0);
            }
            x2 = x1;
            GC.Collect();
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), H.Make(35));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(x1);
                    try
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x6 = x2;
                                sum = sum * 5 + H.Use2(x6, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), x3);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                H.Direct();
                                object x8 = null;
                                x3 = H.Make(5);
                            }
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(14));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Next();
                    }
                    finally
                    {
                        Pair p9 = H.MakePair(x1, x2);
                        x2 = H.Func();
                        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(42) : Array.Find(H.Pairs, H.Find).Item1));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        try
                        {
                            try
                            {
                                H.Act();
                                x3 = H.Func();
                                object x10 = x1;
                                GC.WaitForPendingFinalizers();
                            }
                            catch (InvalidOperationException)
                            {
                                x3 = H.Func();
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(48)), a0);
                                sum = sum * 5 + H.Use2(H.Make(46), x3);
                            }
                            Pair p11 = H.MakePair(H.Func(), x2);
                            GC.WaitForPendingFinalizers();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(x3, null);
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.Collect();
                        H.Next();
                    }
                    catch (E2)
                    {
                        Pair p12 = H.MakePair(H.Func(), x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                }
                Pair p13 = H.MakePair(H.Make(sum & 63), x3);
                Pair p14 = H.MakePair(a0, x2);
            }
            Pair p15 = H.MakePair(H.Func(), a0);
            object x16 = H.Make(sum & 63);
            object x17 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(p15.B);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(H.Make(7), x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                object x4 = H.Make(sum & 63);
                object x5 = H.Make(55);
                sum = sum * 5 + H.Use2(H.Pass(H.Pass(x2)), H.Make(67));
                GC.WaitForPendingFinalizers();
            }
            catch (E2)
            {
                try
                {
                    x1 = H.Make(sum & 63);
                }
                catch (Exception)
                {
                    C1.Touch();
                    Pair p6 = H.MakePair(H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))), x1);
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            }
            H.Next();
            try
            {
                x1 = H.Func();
                sum = sum * 5 + H.Use(a0);
                try
                {
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            x2 = H.Make(sum & 63);
                            continue;
                        }
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Direct();
                                x2 = null;
                                Pair p8 = H.MakePair(H.Make(47), x1);
                            }
                            Pair p9 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                            break;
                        }
                        else
                        {
                            x2 = (H.Rnd(2) == 0 ? H.Make(42) : x1);
                        }
                        object x10 = H.Make(sum & 63);
                    }
                    sum = sum * 5 + H.Use(x1);
                    object x11 = H.Make(sum & 63);
                }
                catch (InvalidOperationException) when (H.Use(a0) != 16)
                {
                    x1 = a0;
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                GC.Collect();
                H.Next();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            }
            catch (Exception)
            {
                C5.Touch();
                x2 = x2;
                sum = sum * 5 + H.Use(x1);
            }
            x1 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x1);
            x1 = H.Make(34);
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
