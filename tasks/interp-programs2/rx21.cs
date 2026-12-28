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
            try
            {
                try
                {
                    C0.Touch();
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                object x4 = Array.Find(H.Pairs, H.Find).Item1;
                            }
                            a0 = a0;
                        }
                        catch (E2)
                        {
                            x1 = x1;
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(46) : x1), H.Make(sum & 63));
                        }
                        try
                        {
                            H.Act();
                            GC.Collect();
                        }
                        catch (E1) when (H.Use(x1) != 24)
                        {
                            Pair p5 = H.MakePair(H.Make(22), x2);
                            object x6 = a0;
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            H.Act();
                            try
                            {
                                object x7 = H.Func();
                                Array.Sort(H.Two, H.Cmp);
                                H.Next();
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(x1, H.Func());
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use2(H.Make(68), H.Make(sum & 63));
                        }
                        H.Act();
                        H.Direct();
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(12));
                        object x8 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    H.Direct();
                    H.Direct();
                }
                catch (E2)
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    Pair p9 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Make(89) : H.Pass(H.Make(19)))), x1);
                    sum = sum * 5 + H.Use2(H.Func(), x2);
                }
                H.Act();
                H.Direct();
            }
            finally
            {
                object x10 = H.Func();
                sum = sum * 5 + H.Use2(H.Make(40), H.Make(sum & 63));
            }
            C7.Touch();
            sum = sum * 5 + H.Use2(H.Pass(H.Pass(x1)), H.Make(sum & 63));
            sum = sum * 5 + H.Use(x2);
            H.Act();
            sum = sum * 5 + H.Use(x1);
            x2 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
        }
        sum = sum * 5 + H.Use2(x2, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(a0, H.Make(25));
            try
            {
                H.Next();
                H.Sort();
            }
            catch (Exception)
            {
                for (int i3 = 0; i3 < 2; i3++)
                {
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        try
                        {
                            H.Direct();
                            if (H.Rnd(3) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(80));
                            }
                            object x4 = x1;
                        }
                        finally
                        {
                            try
                            {
                                object x5 = H.Make(58);
                            }
                            finally
                            {
                                object x6 = x1;
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Make(73), (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        C5.Touch();
                        a0 = H.Make(sum & 63);
                    }
                    catch (E1) when (H.Use(a0) != 25)
                    {
                        sum = sum * 5 + H.Use(x1);
                        if (H.Rnd(3) == 0)
                        {
                            object x7 = H.Make(45);
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    GC.Collect();
                    x1 = x1;
                }
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : Array.Find(H.Pairs, H.Find).Item1), Array.Find(H.Pairs, H.Find).Item1);
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(a0, H.Make(68));
            x1 = H.Func();
            GC.WaitForPendingFinalizers();
            Pair p8 = H.MakePair(H.Make(sum & 63), x1);
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : Array.Find(H.Pairs, H.Find).Item1), H.Pass(H.Make(68)));
        }
        sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(a0)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Array.Sort(H.Two, H.Cmp);
            H.Direct();
            Array.Sort(H.Two, H.Cmp);
            object x3 = H.Func();
            C11.Touch();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Pass(x1);
            a0 = (H.Rnd(2) == 0 ? x3 : H.Make(sum & 63));
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                x1 = H.Make(78);
                if (H.Rnd(2) == 0)
                {
                    H.Act();
                    continue;
                }
                H.Next();
            }
            try
            {
                if (H.Rnd(3) == 0)
                {
                    a0 = null;
                }
                Array.Sort(H.Two, H.Cmp);
                H.Sort();
            }
            catch (E2)
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        try
                        {
                            try
                            {
                                object x6 = H.Func();
                                H.Direct();
                            }
                            catch (E2)
                            {
                                object x7 = H.Pass(H.Func());
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            try
                            {
                                object x8 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x9 = H.Make(84);
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            object x10 = H.Pass(H.Make(sum & 63));
                            H.Act();
                        }
                        finally
                        {
                            object x11 = H.Pass(H.Func());
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.WaitForPendingFinalizers();
                        H.Next();
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        object x12 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x1);
                    }
                    x1 = x1;
                    GC.WaitForPendingFinalizers();
                    x1 = a0;
                    a0 = (H.Rnd(2) == 0 ? H.Make(38) : a0);
                }
                H.Next();
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use2(H.Func(), Array.Find(H.Pairs, H.Find).Item1);
            }
            H.Sort();
            sum = sum * 5 + H.Use(x1);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(22);
            if (H.Rnd(3) == 0)
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    sum = sum * 5 + H.Use2(x2, x2);
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                H.Next();
                            }
                            break;
                        }
                        else
                        {
                            try
                            {
                                GC.Collect();
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                x1 = H.Pass(H.Make(sum & 63));
                                H.Direct();
                            }
                            finally
                            {
                                C3.Touch();
                                H.Next();
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x1 : H.Make(78)), Array.Find(H.Pairs, H.Find).Item1);
                            }
                        }
                        object x6 = H.Pass(x1);
                    }
                    catch (E1) when (H.Use(x2) != 35)
                    {
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            try
                            {
                                object x8 = H.Make(77);
                                Array.Sort(H.Two, H.Cmp);
                                GC.Collect();
                            }
                            finally
                            {
                                x1 = H.Make(52);
                                sum = sum * 5 + H.Use(x4);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        sum = sum * 5 + H.Use2(x1, H.Pass(x2));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x2);
                    x1 = Array.Find(H.Pairs, H.Find).Item1;
                }
                H.Next();
            }
            sum = sum * 5 + H.Use(x2);
            object x9 = H.Pass(H.Func());
        }
        sum = sum * 5 + H.Use2(H.Func(), x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                sum = sum * 5 + H.Use2(a0, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                try
                {
                    try
                    {
                        GC.Collect();
                        try
                        {
                            sum = sum * 5 + H.Use2(x2, H.Pass(null));
                            x2 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                            H.Next();
                        }
                        catch (Exception)
                        {
                            x3 = H.Make(38);
                            sum = sum * 5 + H.Use2(x1, H.Make(75));
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        object x5 = null;
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(51));
                    }
                    catch (Exception)
                    {
                        object x6 = H.Func();
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(x6, H.Make(60));
                            sum = sum * 5 + H.Use(x3);
                        }
                        sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Func() : H.Make(36)) : H.Pass(H.Make(sum & 63))));
                    }
                    H.Next();
                    H.Act();
                    C6.Touch();
                }
                catch (InvalidOperationException)
                {
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        H.Sort();
                        Pair p8 = H.MakePair(H.Pass(x3), x1);
                        object x9 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                    }
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                }
                catch (Exception)
                {
                    Pair p10 = H.MakePair(H.Make(sum & 63), x3);
                    sum = sum * 5 + H.Use(x2);
                }
                C13.Touch();
            }
            finally
            {
                C6.Touch();
                sum = sum * 5 + H.Use(x3);
            }
            a0 = x3;
            sum = sum * 5 + H.Use(x3);
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(a0);
            x2 = H.Make(sum & 63);
            object x11 = a0;
        }
        sum = sum * 5 + H.Use2(x1, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(a0);
            GC.Collect();
            try
            {
                sum = sum * 5 + H.Use(x2);
                if (H.Rnd(3) == 0)
                {
                    x2 = H.Make(sum & 63);
                    x1 = H.Func();
                    x2 = x2;
                }
                try
                {
                    x1 = H.Make(85);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2)
                {
                    try
                    {
                        Pair p4 = H.MakePair(H.Make(69), x2);
                        sum = sum * 5 + H.Use(p4.A);
                    }
                    catch (E2)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            a0 = H.Make(39);
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()), a0);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(a0, H.Make(19));
                        }
                        catch (Exception)
                        {
                            Pair p5 = H.MakePair(H.Make(25), x2);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x2, x2);
                            throw;
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        x2 = H.Pass(H.Make(78));
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                    sum = sum * 5 + H.Use(a0);
                }
                GC.Collect();
                C4.Touch();
            }
            catch (E1)
            {
                object x6 = x2;
                sum = sum * 5 + H.Use(x6);
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                H.Direct();
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            H.Direct();
            x1 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(19) : x2) : H.Pass(H.Make(39)));
            object x7 = H.Make(18);
            object x8 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Next();
            object x3 = H.Func();
            object x4 = H.Make(47);
            try
            {
                sum = sum * 5 + H.Use(x3);
                H.Direct();
            }
            finally
            {
                x1 = H.Make(sum & 63);
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x4);
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x6 = H.Make(79);
                                GC.WaitForPendingFinalizers();
                                GC.Collect();
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (InvalidOperationException)
                        {
                            object x7 = H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(16) : H.Make(31))));
                            try
                            {
                                x1 = H.Func();
                                H.Sort();
                            }
                            catch (InvalidOperationException) when (H.Use(x7) != 33)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x4);
                        }
                        GC.Collect();
                    }
                    else
                    {
                        GC.WaitForPendingFinalizers();
                    }
                    object x8 = H.Func();
                }
                else
                {
                    sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
                    H.Direct();
                }
                sum = sum * 5 + H.Use(x3);
            }
            C14.Touch();
            try
            {
                x3 = H.Make(41);
                object x9 = x3;
                H.Next();
            }
            catch (E2) when (H.Use(a0) != 33)
            {
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            GC.Collect();
                        }
                        object x10 = H.Make(sum & 63);
                        H.Next();
                    }
                    catch (E1)
                    {
                        object x11 = (H.Rnd(2) == 0 ? H.Make(87) : H.Func());
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    catch (Exception) when (H.Use(a0) != 33)
                    {
                        object x12 = H.Pass(H.Make(sum & 63));
                        x1 = H.Func();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                }
                else
                {
                    object x13 = H.Func();
                }
                x4 = x3;
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(77)) : H.Make(72)), (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)) : H.Func()));
            }
            catch (Exception)
            {
                object x14 = x1;
                sum = sum * 5 + H.Use2(x3, H.Pass(null));
                throw;
            }
            object x15 = (H.Rnd(2) == 0 ? H.Make(80) : H.Make(54));
            a0 = H.Func();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                object x4 = H.Make(78);
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                x2 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            if (H.Rnd(3) == 0)
            {
                a0 = H.Make(sum & 63);
            }
            try
            {
                if (H.Rnd(2) == 0)
                {
                    H.Sort();
                    try
                    {
                        try
                        {
                            object x5 = H.Make(sum & 63);
                            C2.Touch();
                        }
                        catch (E1)
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                x2 = H.Make(86);
                                sum = sum * 5 + H.Use(a0);
                                H.Direct();
                                object x7 = H.Pass(H.Make(7));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            object x8 = H.Func();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception) when (H.Use(x2) != 22)
                        {
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use2(a0, H.Func());
                        }
                    }
                    finally
                    {
                        H.Direct();
                        if (H.Rnd(3) == 0)
                        {
                            H.Act();
                            a0 = H.Make(sum & 63);
                        }
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(24));
                    }
                }
                else
                {
                    Pair p9 = H.MakePair(H.Make(sum & 63), a0);
                    Pair p10 = H.MakePair(x2, x1);
                }
                Pair p11 = H.MakePair(H.Make(sum & 63), a0);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception) when (H.Use(a0) != 16)
            {
                H.Act();
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Pass(H.Make(sum & 63))));
            }
            H.Next();
            sum = sum * 5 + H.Use2(H.Make(66), H.Make(97));
        }
        sum = sum * 5 + H.Use2(a0, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                x2 = x2;
                try
                {
                    Pair p4 = H.MakePair(H.Func(), x2);
                }
                catch (InvalidOperationException)
                {
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(x2);
                }
                GC.Collect();
            }
            catch (E1)
            {
                object x5 = H.Make(sum & 63);
                a0 = H.Pass(H.Pass(x5));
                sum = sum * 5 + H.Use2(a0, H.Make(1));
            }
            catch (Exception) when (H.Use(x1) != 23)
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    try
                    {
                        GC.Collect();
                    }
                    catch (Exception)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            H.Act();
                        }
                        catch (InvalidOperationException)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use2(a0, H.Func());
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x2, H.Make(97));
                    }
                    H.Direct();
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        object x8 = H.Make(94);
                        if (H.Rnd(3) == 0)
                        {
                            Pair p9 = H.MakePair(H.Pass(H.Make(sum & 63)), x8);
                        }
                    }
                }
                sum = sum * 5 + H.Use(a0);
            }
            H.Direct();
            x2 = H.Make(sum & 63);
            a0 = H.Func();
        }
        sum = sum * 5 + H.Use2(x2, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(x1, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
            sum = sum * 5 + H.Use(x1);
            object x3 = H.Make(91);
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(a0);
            C13.Touch();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            x1 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use2(H.Pass(H.Func()), x2);
            try
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(72));
                    sum = sum * 5 + H.Use2(H.Func(), H.Make(71));
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x5 = H.Make(31);
                                a0 = H.Make(71);
                            }
                            break;
                        }
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                        GC.Collect();
                    }
                    finally
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x6 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                            }
                        }
                        catch (E2) when (H.Use(x2) != 32)
                        {
                            try
                            {
                                H.Next();
                                H.Next();
                            }
                            catch (E1)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                C5.Touch();
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(H.Pass(H.Func()), x2);
                        }
                        catch (Exception)
                        {
                            Pair p7 = H.MakePair(a0, x2);
                            sum = sum * 5 + H.Use(x2);
                        }
                        GC.Collect();
                        object x8 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                        sum = sum * 5 + H.Use(x1);
                    }
                }
                sum = sum * 5 + H.Use(x1);
                GC.WaitForPendingFinalizers();
            }
            catch (E1)
            {
                object x9 = H.Make(sum & 63);
                Pair p10 = H.MakePair(H.Make(12), x9);
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                Pair p3 = H.MakePair(H.Make(sum & 63), x1);
                if (H.Rnd(2) == 0)
                {
                    Pair p4 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                    return sum;
                }
                else
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        H.Sort();
                        H.Direct();
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
            }
            finally
            {
                sum = sum * 5 + H.Use(x1);
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(41) : H.Make(sum & 63)));
                    H.Act();
                }
                catch (Exception)
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            Pair p6 = H.MakePair(a0, x1);
                        }
                        else
                        {
                            C4.Touch();
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                sum = sum * 5 + H.Use(a0);
                                Array.Sort(H.Two, H.Cmp);
                            }
                        }
                        C8.Touch();
                    }
                    finally
                    {
                        try
                        {
                            H.Next();
                            try
                            {
                                H.Next();
                                x1 = H.Make(sum & 63);
                            }
                            catch (E1)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Act();
                        }
                        catch (Exception)
                        {
                            x1 = H.Make(47);
                            sum = sum * 5 + H.Use2(a0, H.Make(31));
                        }
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                    }
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
                    sum = sum * 5 + H.Use2(a0, H.Func());
                    throw;
                }
                H.Next();
                sum = sum * 5 + H.Use(a0);
            }
            Array.Sort(H.Two, H.Cmp);
            GC.WaitForPendingFinalizers();
            H.Act();
            object x8 = H.Make(sum & 63);
            C7.Touch();
        }
        sum = sum * 5 + H.Use2(x1, null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            sum = sum * 5 + H.Use2(H.Make(27), x1);
            try
            {
                sum = sum * 5 + H.Use(x1);
                C2.Touch();
                object x4 = H.Make(60);
                H.Sort();
            }
            finally
            {
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(x2, x2);
            }
            H.Act();
            Pair p5 = H.MakePair(H.Make(sum & 63), x2);
            object x6 = H.Make(69);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            x1 = H.Pass(H.Make(2));
            Array.Sort(H.Two, H.Cmp);
            for (int i3 = 0; i3 < 3; i3++)
            {
                if (H.Rnd(2) == 0)
                {
                    if (H.Rnd(3) == 0)
                    {
                        H.Direct();
                        for (int i4 = 0; i4 < 3; i4++)
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(16)));
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                            }
                            C1.Touch();
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                }
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x1 : H.Make(80)), H.Make(58));
                object x5 = (H.Rnd(2) == 0 ? H.Make(72) : a0);
                sum = sum * 5 + H.Use(x1);
                a0 = H.Func();
            }
            sum = sum * 5 + H.Use(a0);
            x1 = a0;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(H.Make(5), H.Func());
            for (int i5 = 0; i5 < 3; i5++)
            {
                a0 = H.Make(sum & 63);
                H.Direct();
            }
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use2(H.Func(), H.Make(84));
            }
            x2 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use2(x3, H.Make(63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                Pair p4 = H.MakePair(H.Make(20), x2);
                for (int i5 = 0; i5 < 3; i5++)
                {
                    Pair p6 = H.MakePair(H.Make(50), x1);
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            x1 = H.Make(44);
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Pair p8 = H.MakePair(p4.A, x2);
                                a0 = H.Pass(x1);
                                sum = sum * 5 + H.Use(a0);
                                H.Direct();
                            }
                        }
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x1, H.Make(26));
                    }
                    catch (Exception)
                    {
                        for (int i9 = 0; i9 < 2; i9++)
                        {
                            try
                            {
                                Pair p10 = H.MakePair(H.Make(sum & 63), x2);
                                H.Act();
                            }
                            catch (E1)
                            {
                                H.Direct();
                                p4 = H.MakePair(x1, H.Make(85));
                                sum = sum * 5 + H.Use(x1);
                            }
                            x1 = H.Make(74);
                            a0 = H.Func();
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : x1));
                                Pair p11 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? H.Make(92) : H.Make(98))), x2);
                                H.Act();
                            }
                            catch (E1)
                            {
                                object x12 = H.Make(24);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Sort();
                            a0 = H.Pass(H.Pass(H.Pass(H.Make(25))));
                        }
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    H.Act();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(56));
                    x2 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(3))) : Array.Find(H.Pairs, H.Find).Item1);
                }
            }
            catch (E2) when (H.Use(x1) != 20)
            {
                a0 = H.Pass(H.Make(79));
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            catch (Exception) when (H.Use(a0) != 33)
            {
                object x13 = x1;
                sum = sum * 5 + H.Use(x2);
            }
            Array.Sort(H.Two, H.Cmp);
            H.Act();
            object x14 = H.Func();
            H.Direct();
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? a0 : H.Pass(H.Make(47))), H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Next();
            object x3 = H.Pass(H.Pass(H.Func()));
            H.Next();
            H.Direct();
        }
        sum = sum * 5 + H.Use2(H.Make(65), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x2 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Func());
            sum = sum * 5 + H.Use(a0);
            object x4 = x1;
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    H.Act();
                    try
                    {
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            Pair p6 = H.MakePair(H.Make(93), x1);
                            x2 = x1;
                            Pair p7 = H.MakePair(H.Pass(H.Make(82)), x2);
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                x4 = Array.Find(H.Pairs, H.Find).Item1;
                                H.Act();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x4);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(H.Make(95), H.Make(sum & 63));
                        }
                        try
                        {
                            try
                            {
                                x1 = H.Make(83);
                                sum = sum * 5 + H.Use(x1);
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                H.Next();
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(H.Make(60), H.Make(sum & 63));
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (E2) when (H.Use(a0) != 52)
                        {
                            C10.Touch();
                            object x8 = (H.Rnd(2) == 0 ? null : H.Pass(H.Make(sum & 63)));
                            sum = sum * 5 + H.Use(x4);
                        }
                        H.Sort();
                    }
                    finally
                    {
                        object x9 = (H.Rnd(2) == 0 ? H.Make(47) : H.Pass(H.Make(19)));
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                    continue;
                }
                else
                {
                    object x10 = H.Make(sum & 63);
                    Array.Sort(H.Two, H.Cmp);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            else
            {
                object x11 = H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                x4 = H.Make(60);
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = H.Make(sum & 63);
            try
            {
                sum = sum * 5 + H.Use(a0);
            }
            catch (InvalidOperationException)
            {
                H.Act();
                sum = sum * 5 + H.Use(x1);
            }
            if (H.Rnd(2) == 0)
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    a0 = H.Make(45);
                    sum = sum * 5 + H.Use2(a0, H.Make(63));
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Make(31), (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(21) : H.Func()) : H.Pass(H.Pass(H.Make(45)))));
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Pair p4 = H.MakePair(H.Make(sum & 63), x1);
                                GC.Collect();
                                p4 = H.MakePair(x1, H.Make(sum & 63));
                            }
                            object x5 = H.Make(sum & 63);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        H.Act();
                    }
                    catch (Exception) when (H.Use(a0) != 50)
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                GC.WaitForPendingFinalizers();
                                break;
                            }
                            else
                            {
                                x1 = H.Make(sum & 63);
                            }
                            object x7 = H.Make(29);
                            object x8 = Array.Find(H.Pairs, H.Find).Item1;
                            if (H.Rnd(3) == 0)
                            {
                                x8 = H.Make(63);
                            }
                            Pair p9 = H.MakePair(H.Make(sum & 63), x7);
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception) when (H.Use(a0) != 58)
                    {
                        try
                        {
                            object x10 = H.Pass(H.Make(7));
                            GC.WaitForPendingFinalizers();
                            H.Next();
                        }
                        catch (InvalidOperationException) when (H.Use(a0) != 43)
                        {
                            a0 = H.Pass(H.Func());
                            a0 = H.Func();
                            sum = sum * 5 + H.Use2(x1, H.Make(43));
                        }
                        catch (Exception)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            x1 = H.Pass(H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(null, H.Make(72));
                        }
                        Pair p11 = H.MakePair(H.Make(sum & 63), a0);
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    H.Next();
                    x1 = H.Func();
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
                continue;
            }
            else
            {
                object x12 = H.Make(sum & 63);
                a0 = (H.Rnd(2) == 0 ? H.Pass(H.Make(5)) : Array.Find(H.Pairs, H.Find).Item1);
            }
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(H.Make(64), H.Pass(H.Func()));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Pass(x1);
            try
            {
                if (H.Rnd(3) == 0)
                {
                    H.Direct();
                    break;
                }
                sum = sum * 5 + H.Use(x4);
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                try
                {
                    H.Act();
                    C13.Touch();
                    C4.Touch();
                }
                catch (E2)
                {
                    C7.Touch();
                    sum = sum * 5 + H.Use2(x4, (H.Rnd(2) == 0 ? H.Make(7) : Array.Find(H.Pairs, H.Find).Item1));
                    throw;
                }
                H.Direct();
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            object x5 = H.Make(sum & 63);
            H.Next();
        }
        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                H.Next();
                object x4 = H.Pass(H.Make(sum & 63));
                C2.Touch();
            }
            finally
            {
                if (H.Rnd(3) == 0)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            x2 = H.Make(sum & 63);
                            try
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(98));
                                sum = sum * 5 + H.Use2(x1, H.Make(12));
                            }
                            catch (Exception)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Act();
                            try
                            {
                                C14.Touch();
                            }
                            catch (InvalidOperationException)
                            {
                                object x7 = H.Pass(H.Pass(H.Make(sum & 63)));
                                x1 = H.Pass(x2);
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(4)));
                                throw;
                            }
                            C8.Touch();
                        }
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            object x9 = (H.Rnd(2) == 0 ? H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63))) : x2);
                            try
                            {
                                Pair p10 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? H.Func() : x1)), x2);
                                GC.WaitForPendingFinalizers();
                            }
                            finally
                            {
                                object x11 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                            }
                            H.Act();
                        }
                        Array.Sort(H.Two, H.Cmp);
                        a0 = H.Make(sum & 63);
                    }
                    sum = sum * 5 + H.Use2(H.Make(27), Array.Find(H.Pairs, H.Find).Item1);
                }
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? x2 : H.Func()));
            }
            H.Act();
            object x12 = H.Pass(H.Make(sum & 63));
            Pair p13 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x12);
            Pair p14 = H.MakePair(H.Make(63), x2);
            x12 = H.Make(35);
            Array.Sort(H.Two, H.Cmp);
            x2 = H.Pass((H.Rnd(2) == 0 ? H.Make(10) : (H.Rnd(2) == 0 ? H.Make(35) : H.Make(96))));
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(12));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Make(65);
            sum = sum * 5 + H.Use2(x3, H.Make(21));
            try
            {
                try
                {
                    try
                    {
                        x1 = H.Pass(H.Func());
                        sum = sum * 5 + H.Use(a0);
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                a0 = H.Make(36);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                Pair p4 = H.MakePair(H.Make(sum & 63), a0);
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                x1 = H.Make(sum & 63);
                                object x5 = (H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(56))));
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use2(H.Make(52), H.Make(sum & 63));
                            break;
                        }
                        GC.Collect();
                    }
                    catch (E2)
                    {
                        object x6 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x3, H.Pass(H.Make(11)));
                        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                    }
                    catch (Exception)
                    {
                        object x7 = null;
                        sum = sum * 5 + H.Use(x3);
                    }
                    GC.Collect();
                    object x8 = H.Pass(H.Make(45));
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x1);
                    Pair p9 = H.MakePair(H.Make(75), x1);
                    sum = sum * 5 + H.Use(x3);
                }
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1)
            {
                object x10 = H.Func();
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(81)));
                throw;
            }
            catch (Exception)
            {
                a0 = H.Make(72);
                sum = sum * 5 + H.Use(x3);
            }
            C0.Touch();
            sum = sum * 5 + H.Use(x3);
            H.Direct();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Sort();
            sum = sum * 5 + H.Use(x1);
            object x3 = H.Make(sum & 63);
            try
            {
                H.Act();
                H.Sort();
            }
            finally
            {
                Pair p4 = H.MakePair(H.Func(), x1);
                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
            }
            H.Act();
            Pair p5 = H.MakePair((H.Rnd(2) == 0 ? H.Make(2) : H.Make(11)), x3);
            try
            {
                C11.Touch();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException)
            {
                try
                {
                    object x6 = x3;
                    sum = sum * 5 + H.Use(x3);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    try
                    {
                        try
                        {
                            object x7 = H.Make(74);
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(a0);
                            object x8 = x3;
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            Pair p9 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x3);
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                        object x10 = H.Pass(H.Make(68));
                        try
                        {
                            Pair p11 = H.MakePair(H.Make(98), x3);
                            object x12 = H.Func();
                            if (H.Rnd(3) == 0)
                            {
                                H.Direct();
                                x3 = H.Make(sum & 63);
                            }
                            H.Direct();
                        }
                        finally
                        {
                            object x13 = a0;
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.WaitForPendingFinalizers();
                    }
                    catch (InvalidOperationException)
                    {
                        object x14 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.WaitForPendingFinalizers();
                    p5 = H.MakePair(a0, H.Func());
                    sum = sum * 5 + H.Use(x1);
                }
                H.Sort();
                object x15 = H.Make(27);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception) when (H.Use(p5.B) != 16)
            {
                Pair p16 = H.MakePair(H.Make(4), p5.A);
                sum = sum * 5 + H.Use2(null, x1);
            }
            GC.Collect();
        }
        sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Pass(H.Make(sum & 63));
            try
            {
                H.Next();
                H.Sort();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use2(H.Func(), H.Make(62));
                H.Direct();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
            }
            H.Direct();
            try
            {
                Array.Sort(H.Two, H.Cmp);
                H.Sort();
            }
            catch (E1)
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x8 = x2;
                                x5 = a0;
                            }
                            sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        else
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                break;
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        sum = sum * 5 + H.Use2(H.Make(24), a0);
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception) when (H.Use(x5) != 18)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            a0 = H.Pass(x2);
                            sum = sum * 5 + H.Use(a0);
                        }
                        try
                        {
                            x1 = H.Make(65);
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(x5);
                            try
                            {
                                x1 = H.Make(sum & 63);
                            }
                            catch (E2)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(x1, H.Func());
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(92) : H.Make(85)) : H.Pass(H.Make(22))));
                        }
                        catch (Exception)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? x2 : H.Make(sum & 63)));
                        }
                        C10.Touch();
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use2(x5, x1);
                    a0 = H.Pass(null);
                    object x9 = Array.Find(H.Pairs, H.Find).Item1;
                }
                x2 = a0;
                sum = sum * 5 + H.Use(x3);
            }
            object x10 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1);
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Func()) : Array.Find(H.Pairs, H.Find).Item1), H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : x3), H.Pass(x2));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            a0 = H.Make(sum & 63);
            try
            {
                x2 = H.Make(sum & 63);
                H.Next();
            }
            catch (InvalidOperationException)
            {
                if (H.Rnd(3) == 0)
                {
                    x1 = H.Make(sum & 63);
                    Array.Sort(H.Two, H.Cmp);
                    continue;
                }
                else
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                Pair p4 = H.MakePair(x1, x1);
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            H.Next();
                        }
                        finally
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(a0, H.Make(62));
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                                GC.Collect();
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Make(41) : H.Make(sum & 63)));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                        x1 = Array.Find(H.Pairs, H.Find).Item1;
                    }
                    H.Direct();
                }
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception) when (H.Use(x2) != 2)
            {
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                sum = sum * 5 + H.Use2(a0, H.Make(1));
                throw;
            }
            Array.Sort(H.Two, H.Cmp);
            H.Act();
            x1 = H.Pass((H.Rnd(2) == 0 ? H.Make(65) : H.Make(sum & 63)));
            object x5 = Array.Find(H.Pairs, H.Find).Item1;
            GC.Collect();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                try
                {
                    H.Next();
                    sum = sum * 5 + H.Use2(x2, H.Pass(H.Func()));
                    H.Next();
                }
                catch (InvalidOperationException)
                {
                    H.Direct();
                    sum = sum * 5 + H.Use2(a0, x2);
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                GC.WaitForPendingFinalizers();
                object x6 = H.Func();
                a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func());
                sum = sum * 5 + H.Use(x3);
            }
            H.Direct();
            for (int i7 = 0; i7 < 2; i7++)
            {
                for (int i8 = 0; i8 < 2; i8++)
                {
                    object x9 = Array.Find(H.Pairs, H.Find).Item1;
                    object x10 = H.Make(sum & 63);
                }
                sum = sum * 5 + H.Use2(x3, H.Make(43));
                sum = sum * 5 + H.Use(x1);
                H.Next();
            }
            GC.Collect();
            a0 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(a0, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            x1 = H.Func();
            for (int i5 = 0; i5 < 2; i5++)
            {
                if (H.Rnd(2) == 0)
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x7 = H.Make(sum & 63);
                                a0 = H.Pass(H.Pass(H.Make(81)));
                            }
                            H.Direct();
                        }
                        catch (E2)
                        {
                            object x8 = x2;
                            sum = sum * 5 + H.Use(x3);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            x2 = H.Make(57);
                            H.Act();
                        }
                        catch (E2) when (H.Use(x3) != 59)
                        {
                            H.Sort();
                            sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63))), H.Make(97));
                        }
                        catch (Exception)
                        {
                            object x9 = H.Make(91);
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(34)) : H.Make(sum & 63)), H.Func());
                        }
                        H.Next();
                    }
                    Array.Sort(H.Two, H.Cmp);
                    GC.Collect();
                }
                else
                {
                    object x10 = x1;
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            a0 = H.Pass(x1);
            try
            {
                try
                {
                    H.Next();
                    H.Act();
                }
                catch (InvalidOperationException) when (H.Use(a0) != 26)
                {
                    object x11 = (H.Rnd(2) == 0 ? H.Make(63) : H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(15))));
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Make(56) : (H.Rnd(2) == 0 ? x2 : H.Make(sum & 63))));
                    throw;
                }
                H.Next();
                for (int i12 = 0; i12 < 3; i12++)
                {
                    for (int i13 = 0; i13 < 2; i13++)
                    {
                        Pair p14 = H.MakePair(H.Pass(H.Pass(H.Func())), x1);
                        if (H.Rnd(2) == 0)
                        {
                            H.Next();
                            p14 = H.MakePair(x1, H.Make(51));
                            continue;
                        }
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(p14.A);
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                p14 = H.MakePair(x2, H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Next();
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(68));
                        }
                        GC.Collect();
                        object x15 = H.Pass(H.Make(sum & 63));
                        sum = sum * 5 + H.Use(a0);
                    }
                    C5.Touch();
                    object x16 = H.Make(sum & 63);
                }
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                Pair p17 = H.MakePair(H.Func(), x1);
                sum = sum * 5 + H.Use(x3);
            }
            sum = sum * 5 + H.Use(x3);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                if (H.Rnd(2) == 0)
                {
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        Pair p4 = H.MakePair(H.Func(), a0);
                        object x5 = H.Make(74);
                    }
                    try
                    {
                        object x6 = a0;
                        GC.Collect();
                    }
                    catch (Exception) when (H.Use(x1) != 43)
                    {
                        object x7 = x1;
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                a0 = x1;
                                sum = sum * 5 + H.Use(a0);
                                a0 = Array.Find(H.Pairs, H.Find).Item1;
                                C5.Touch();
                                a0 = Array.Find(H.Pairs, H.Find).Item1;
                            }
                            a0 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : a0);
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                }
            }
            catch (InvalidOperationException)
            {
                H.Act();
                C8.Touch();
                sum = sum * 5 + H.Use2(H.Make(21), H.Make(19));
            }
            catch (Exception) when (H.Use(x1) != 31)
            {
                sum = sum * 5 + H.Use2(H.Make(65), x1);
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            sum = sum * 5 + H.Use(a0);
            try
            {
                try
                {
                    object x10 = H.Pass(H.Pass(H.Make(sum & 63)));
                    object x11 = H.Make(65);
                    sum = sum * 5 + H.Use(x11);
                    H.Sort();
                }
                catch (E1)
                {
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        try
                        {
                            for (int i12 = 0; i12 < 2; i12++)
                            {
                                Pair p13 = H.MakePair(x1, a0);
                                sum = sum * 5 + H.Use(a0);
                                object x14 = H.Make(sum & 63);
                                x14 = H.Make(sum & 63);
                                C10.Touch();
                            }
                            H.Next();
                            H.Sort();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(H.Pass(x1), H.Make(51));
                            Pair p15 = H.MakePair(H.Func(), a0);
                            sum = sum * 5 + H.Use2(a0, a0);
                        }
                        H.Act();
                        x1 = null;
                        H.Sort();
                    }
                    catch (E2) when (H.Use(a0) != 57)
                    {
                        C2.Touch();
                        x1 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? x1 : x1) : H.Make(13));
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        C1.Touch();
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Make(96)));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(x1, H.Make(18));
                }
                catch (Exception)
                {
                    object x16 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Sort();
                C4.Touch();
                a0 = H.Func();
                H.Next();
            }
            finally
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Make(71)), (H.Rnd(2) == 0 ? null : H.Make(sum & 63)));
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), a0);
            if (H.Rnd(2) == 0)
            {
                H.Next();
                Pair p4 = H.MakePair(H.Make(sum & 63), x1);
                sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Func());
            }
            else
            {
                if (H.Rnd(2) == 0)
                {
                    GC.WaitForPendingFinalizers();
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(x2);
                    }
                }
            }
            sum = sum * 5 + H.Use(x2);
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (InvalidOperationException)
                            {
                                object x6 = H.Func();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception) when (H.Use(x1) != 23)
                            {
                                sum = sum * 5 + H.Use(a0);
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x2);
                            }
                            GC.WaitForPendingFinalizers();
                            a0 = a0;
                            try
                            {
                                a0 = H.Pass(H.Func());
                                GC.WaitForPendingFinalizers();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x7 = H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)) : H.Make(sum & 63)));
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                        }
                    }
                    finally
                    {
                        object x8 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                    }
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(56) : H.Pass(H.Make(sum & 63))), H.Make(sum & 63));
                }
            }
            else
            {
                sum = sum * 5 + H.Use(x1);
            }
            object x9 = H.Pass(a0);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                Pair p4 = H.MakePair(H.Make(7), x1);
                sum = sum * 5 + H.Use(p4.A);
                C6.Touch();
                GC.WaitForPendingFinalizers();
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            try
            {
                try
                {
                    H.Act();
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        sum = sum * 5 + H.Use(a0);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    try
                    {
                        Pair p6 = H.MakePair(H.Pass(H.Make(32)), x1);
                        sum = sum * 5 + H.Use(x1);
                        H.Next();
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            H.Next();
                            H.Next();
                            if (H.Rnd(2) == 0)
                            {
                                x2 = x1;
                                H.Sort();
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(97));
                                Pair p7 = H.MakePair(H.Make(71), a0);
                            }
                        }
                        else
                        {
                            a0 = Array.Find(H.Pairs, H.Find).Item1;
                        }
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                }
                catch (Exception) when (H.Use(a0) != 43)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                sum = sum * 5 + H.Use(x2);
            }
            GC.Collect();
            sum = sum * 5 + H.Use(a0);
            Array.Sort(H.Two, H.Cmp);
            H.Next();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(2);
            sum = sum * 5 + H.Use(x3);
            try
            {
                object x6 = H.Make(49);
                sum = sum * 5 + H.Use2(H.Make(13), H.Make(sum & 63));
            }
            finally
            {
                sum = sum * 5 + H.Use2(x3, x3);
                sum = sum * 5 + H.Use2(H.Make(62), H.Make(sum & 63));
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(x1);
            }
            else
            {
                sum = sum * 5 + H.Use(x3);
                x3 = H.Pass(H.Pass(H.Pass(H.Make(71))));
            }
            H.Sort();
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        H.Direct();
                        try
                        {
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            try
                            {
                                H.Next();
                                x1 = H.Make(sum & 63);
                                object x6 = H.Pass(H.Make(73));
                                H.Direct();
                            }
                            finally
                            {
                                a0 = H.Make(sum & 63);
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Direct();
                            try
                            {
                                a0 = a0;
                                object x7 = H.Pass(H.Make(sum & 63));
                                a0 = H.Make(0);
                                H.Next();
                            }
                            catch (InvalidOperationException) when (H.Use(x1) != 20)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x3);
                            }
                            H.Direct();
                        }
                        catch (E2)
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                a0 = H.Make(45);
                                sum = sum * 5 + H.Use(x2);
                                x2 = H.Func();
                            }
                            object x9 = Array.Find(H.Pairs, H.Find).Item1;
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(x2);
                            }
                            else
                            {
                                a0 = H.Make(8);
                            }
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Next();
                    }
                    H.Act();
                    try
                    {
                        a0 = H.Func();
                        sum = sum * 5 + H.Use(x2);
                        C13.Touch();
                    }
                    catch (InvalidOperationException) when (H.Use(x3) != 29)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                    object x10 = H.Make(80);
                }
                H.Direct();
                H.Sort();
            }
            catch (E2) when (H.Use(x2) != 41)
            {
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(x1, H.Make(97));
            }
            H.Direct();
            H.Direct();
            object x11 = H.Pass(H.Make(sum & 63));
            object x12 = H.Make(sum & 63);
            GC.Collect();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            C2.Touch();
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : x2), x1);
            a0 = H.Make(sum & 63);
            object x4 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : x1);
            C8.Touch();
        }
        sum = sum * 5 + H.Use2(x2, H.Pass(a0));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                object x4 = H.Make(sum & 63);
                GC.WaitForPendingFinalizers();
            }
            catch (E1)
            {
                H.Sort();
                sum = sum * 5 + H.Use2(a0, null);
            }
            if (H.Rnd(3) == 0)
            {
                x1 = H.Make(sum & 63);
            }
            try
            {
                if (H.Rnd(2) == 0)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        object x6 = H.Pass(a0);
                        H.Next();
                        try
                        {
                            H.Next();
                            C0.Touch();
                            H.Next();
                            H.Sort();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)))), H.Func());
                                sum = sum * 5 + H.Use(a0);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(x6, H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(H.Make(21), H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x2);
                            }
                            object x7 = H.Pass(x2);
                            sum = sum * 5 + H.Use(x6);
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use2(H.Make(30), H.Func());
                    }
                    H.Direct();
                    object x8 = H.Func();
                }
                else
                {
                    x2 = x2;
                }
                Array.Sort(H.Two, H.Cmp);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x2);
            }
            C12.Touch();
            C6.Touch();
            C5.Touch();
            C9.Touch();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F36(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(a0);
                if (H.Rnd(2) == 0)
                {
                    Pair p4 = H.MakePair(H.Make(20), x1);
                    break;
                }
                else
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                continue;
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Direct();
                            }
                            catch (E2)
                            {
                                H.Next();
                                object x6 = x2;
                                sum = sum * 5 + H.Use2(a0, H.Make(57));
                            }
                        }
                        else
                        {
                            if (H.Rnd(3) == 0)
                            {
                                x2 = Array.Find(H.Pairs, H.Find).Item1;
                                object x7 = H.Make(sum & 63);
                            }
                            if (H.Rnd(3) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            else
                            {
                                Pair p8 = H.MakePair(H.Make(80), a0);
                            }
                        }
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                        H.Direct();
                    }
                }
            }
            else
            {
                H.Act();
            }
            object x9 = H.Make(sum & 63);
            a0 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                GC.Collect();
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use(x1);
            try
            {
                Pair p5 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                if (H.Rnd(2) == 0)
                {
                    H.Next();
                    Pair p6 = H.MakePair(H.Func(), x1);
                    try
                    {
                        try
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                x2 = H.Make(sum & 63);
                                object x8 = H.Make(86);
                                Pair p9 = H.MakePair(H.Make(10), x1);
                                H.Sort();
                            }
                            a0 = H.Make(67);
                            try
                            {
                                H.Direct();
                                Pair p10 = H.MakePair(H.Make(99), a0);
                                sum = sum * 5 + H.Use(a0);
                                H.Act();
                            }
                            catch (E2)
                            {
                                object x11 = H.Make(62);
                                sum = sum * 5 + H.Use2(H.Make(36), H.Func());
                            }
                        }
                        catch (InvalidOperationException)
                        {
                            p6 = H.MakePair(x2, (H.Rnd(2) == 0 ? H.Make(77) : Array.Find(H.Pairs, H.Find).Item1));
                            object x12 = H.Make(33);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(54));
                            x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Pass((H.Rnd(2) == 0 ? H.Make(17) : H.Make(58))) : H.Func()));
                        }
                        object x13 = (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63));
                        GC.Collect();
                    }
                    finally
                    {
                        Pair p14 = H.MakePair(H.Make(4), x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                else
                {
                    sum = sum * 5 + H.Use(x1);
                }
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            catch (InvalidOperationException) when (H.Use(x2) != 45)
            {
                Pair p15 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                H.Next();
                sum = sum * 5 + H.Use2(x1, H.Func());
            }
            H.Act();
            H.Next();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(2) == 0)
            {
                Pair p3 = H.MakePair(a0, a0);
                H.Direct();
                continue;
            }
            object x4 = H.Pass(H.Func());
            object x5 = H.Make(86);
            if (H.Rnd(3) == 0)
            {
                try
                {
                    x1 = H.Pass((H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(17))));
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(65)));
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), x4);
                }
                GC.WaitForPendingFinalizers();
                object x6 = H.Func();
                break;
            }
            else
            {
                object x7 = H.Func();
                for (int i8 = 0; i8 < 3; i8++)
                {
                    Pair p9 = H.MakePair(x7, x4);
                    sum = sum * 5 + H.Use(x1);
                }
            }
            if (H.Rnd(2) == 0)
            {
                try
                {
                    try
                    {
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E2)
                        {
                            try
                            {
                                x5 = a0;
                            }
                            finally
                            {
                                Pair p10 = H.MakePair(H.Pass(H.Pass(H.Make(sum & 63))), x4);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            C4.Touch();
                            sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(61)));
                            throw;
                        }
                        catch (Exception)
                        {
                            Pair p11 = H.MakePair(null, x5);
                            for (int i12 = 0; i12 < 3; i12++)
                            {
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x5);
                            Pair p13 = H.MakePair(H.Make(38), a0);
                            return sum;
                        }
                        else
                        {
                            object x14 = x1;
                        }
                        H.Next();
                    }
                    catch (E2) when (H.Use(x1) != 8)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, a0);
                    }
                    catch (Exception) when (H.Use(x4) != 59)
                    {
                        Pair p15 = H.MakePair(H.Make(sum & 63), x1);
                        object x16 = H.Make(96);
                        sum = sum * 5 + H.Use(a0);
                    }
                    C9.Touch();
                    object x17 = H.Make(49);
                    GC.Collect();
                }
                finally
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x5);
                }
                H.Direct();
                object x18 = x4;
            }
            else
            {
                x4 = H.Pass(H.Make(75));
            }
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                try
                {
                    x1 = H.Make(sum & 63);
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        try
                        {
                            a0 = Array.Find(H.Pairs, H.Find).Item1;
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            try
                            {
                                object x6 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(a0, H.Func());
                            }
                            catch (Exception)
                            {
                                Pair p7 = H.MakePair(H.Make(55), x1);
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Func())), H.Make(90));
                            }
                            object x8 = x2;
                            sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(13)));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        Pair p9 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                        try
                        {
                            x2 = Array.Find(H.Pairs, H.Find).Item1;
                            GC.Collect();
                            try
                            {
                                object x10 = H.Make(62);
                                sum = sum * 5 + H.Use2(H.Make(58), Array.Find(H.Pairs, H.Find).Item1);
                                x10 = H.Pass(H.Make(98));
                                H.Act();
                            }
                            finally
                            {
                                a0 = H.Make(33);
                                Pair p11 = H.MakePair(H.Make(sum & 63), x2);
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        catch (E1) when (H.Use(a0) != 56)
                        {
                            try
                            {
                                object x12 = (H.Rnd(2) == 0 ? H.Make(43) : x1);
                            }
                            catch (Exception)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                            }
                            Pair p13 = H.MakePair(x2, a0);
                            sum = sum * 5 + H.Use(x2);
                        }
                        GC.Collect();
                    }
                    a0 = a0;
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    C11.Touch();
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(10) : x2), H.Make(sum & 63));
                }
                Array.Sort(H.Two, H.Cmp);
                GC.Collect();
            }
            object x14 = H.Make(sum & 63);
            Pair p15 = H.MakePair((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass(H.Make(90))), x2);
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use2(a0, H.Make(91));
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
                if (H.Rnd(3) == 0)
                {
                    GC.WaitForPendingFinalizers();
                    object x4 = H.Make(1);
                    continue;
                }
                else
                {
                    sum = sum * 5 + H.Use(a0);
                }
            }
            if (H.Rnd(2) == 0)
            {
                a0 = Array.Find(H.Pairs, H.Find).Item1;
                for (int i5 = 0; i5 < 3; i5++)
                {
                    object x6 = H.Pass(H.Pass(x2));
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        sum = sum * 5 + H.Use2(x6, x2);
                        object x8 = H.Make(46);
                    }
                    x2 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                }
                break;
            }
            else
            {
                sum = sum * 5 + H.Use(x2);
            }
            try
            {
                for (int i9 = 0; i9 < 3; i9++)
                {
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(a0, H.Make(51));
                    sum = sum * 5 + H.Use(a0);
                }
                GC.WaitForPendingFinalizers();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception) when (H.Use(x2) != 16)
            {
                object x10 = H.Func();
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
            }
            H.Direct();
            object x11 = null;
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = a0;
            try
            {
                object x4 = H.Make(47);
                a0 = H.Make(70);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                H.Act();
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(4));
            }
            H.Direct();
            H.Direct();
            a0 = x1;
            a0 = H.Func();
            sum = sum * 5 + H.Use(x1);
            try
            {
                if (H.Rnd(3) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                }
                else
                {
                    try
                    {
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                x3 = H.Make(sum & 63);
                                Pair p6 = H.MakePair(H.Func(), x3);
                                sum = sum * 5 + H.Use(a0);
                            }
                            try
                            {
                                x3 = H.Func();
                                H.Direct();
                            }
                            finally
                            {
                                H.Direct();
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.WaitForPendingFinalizers();
                            H.Next();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(62) : H.Func()), Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use2(H.Func(), Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.Collect();
                        x3 = H.Make(90);
                        GC.Collect();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use(x3);
                        sum = sum * 5 + H.Use(a0);
                    }
                }
                sum = sum * 5 + H.Use(x1);
            }
            finally
            {
                H.Direct();
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : Array.Find(H.Pairs, H.Find).Item1), H.Make(sum & 63));
            }
            H.Act();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                object x4 = H.Make(sum & 63);
                Array.Sort(H.Two, H.Cmp);
                object x5 = H.Make(sum & 63);
                C5.Touch();
            }
            object x6 = x1;
            sum = sum * 5 + H.Use2(x1, H.Func());
            if (H.Rnd(3) == 0)
            {
                for (int i7 = 0; i7 < 3; i7++)
                {
                    H.Sort();
                    if (H.Rnd(3) == 0)
                    {
                        H.Next();
                        return sum;
                    }
                    try
                    {
                        try
                        {
                            try
                            {
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x6);
                                H.Next();
                            }
                            catch (E2) when (H.Use(x1) != 50)
                            {
                                x1 = x6;
                                H.Next();
                                sum = sum * 5 + H.Use(x6);
                            }
                            catch (Exception) when (H.Use(a0) != 21)
                            {
                                x1 = (H.Rnd(2) == 0 ? H.Make(82) : (H.Rnd(2) == 0 ? H.Func() : x1));
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (E2)
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(x6);
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use(x6);
                        }
                        H.Sort();
                        if (H.Rnd(2) == 0)
                        {
                            x1 = H.Make(sum & 63);
                        }
                        else
                        {
                            H.Sort();
                            sum = sum * 5 + H.Use(a0);
                        }
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x1);
                            break;
                        }
                        GC.Collect();
                    }
                    catch (E2)
                    {
                        H.Next();
                        for (int i9 = 0; i9 < 3; i9++)
                        {
                            GC.WaitForPendingFinalizers();
                            object x10 = H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                        }
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), x6);
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        H.Sort();
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
            }
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            Pair p11 = H.MakePair(H.Func(), x1);
            sum = sum * 5 + H.Use2(null, H.Make(4));
        }
        sum = sum * 5 + H.Use2(x1, H.Make(16));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                sum = sum * 5 + H.Use(x2);
                try
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        try
                        {
                            x2 = H.Make(19);
                            if (H.Rnd(3) == 0)
                            {
                                Pair p6 = H.MakePair(x1, x1);
                                object x7 = x1;
                                C7.Touch();
                            }
                            else
                            {
                                object x8 = H.Make(sum & 63);
                                Pair p9 = H.MakePair(H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1)), x1);
                            }
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(a0, H.Make(53));
                        }
                        H.Next();
                        try
                        {
                            try
                            {
                                object x10 = H.Make(9);
                                H.Act();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(x2, H.Func());
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(19) : H.Make(sum & 63)));
                            }
                            C6.Touch();
                            C5.Touch();
                            C5.Touch();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(x2);
                            object x11 = H.Make(82);
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                        }
                        H.Next();
                        a0 = H.Make(29);
                        Pair p12 = H.MakePair(H.Make(sum & 63), x1);
                        GC.WaitForPendingFinalizers();
                    }
                    H.Act();
                    sum = sum * 5 + H.Use(x2);
                }
                catch (E2) when (H.Use(x2) != 19)
                {
                    x2 = x1;
                    sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                    throw;
                }
                object x13 = H.Make(39);
                Pair p14 = H.MakePair(H.Make(88), x1);
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            a0 = x2;
            sum = sum * 5 + H.Use(x2);
            for (int i4 = 0; i4 < 2; i4++)
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        C8.Touch();
                    }
                    catch (InvalidOperationException)
                    {
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            sum = sum * 5 + H.Use(a0);
                            x1 = (H.Rnd(2) == 0 ? H.Make(35) : H.Make(38));
                            GC.Collect();
                            try
                            {
                                C0.Touch();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (E1)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use2(H.Make(43), H.Pass(H.Pass(a0)));
                            }
                            H.Next();
                        }
                        if (H.Rnd(3) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Direct();
                                a0 = (H.Rnd(2) == 0 ? H.Pass(H.Make(27)) : a0);
                            }
                            else
                            {
                                x2 = H.Func();
                            }
                            GC.Collect();
                            GC.Collect();
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    continue;
                }
                object x6 = H.Make(60);
                sum = sum * 5 + H.Use2(x6, H.Make(sum & 63));
                object x7 = H.Pass(H.Make(sum & 63));
                sum = sum * 5 + H.Use2(x7, H.Make(sum & 63));
            }
            H.Direct();
            Pair p8 = H.MakePair(H.Make(sum & 63), a0);
            H.Direct();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    sum = sum * 5 + H.Use(x2);
                    H.Act();
                    Array.Sort(H.Two, H.Cmp);
                    x1 = H.Make(sum & 63);
                }
                if (H.Rnd(3) == 0)
                {
                    x1 = H.Func();
                }
                else
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        GC.Collect();
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            sum = sum * 5 + H.Use2(x2, H.Pass(H.Pass(H.Make(sum & 63))));
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                object x8 = H.Func();
                            }
                            catch (InvalidOperationException)
                            {
                                H.Sort();
                                object x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x3);
                            }
                            H.Direct();
                            try
                            {
                                H.Direct();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(a0, x3);
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                            }
                            H.Direct();
                        }
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x1);
                            a0 = Array.Find(H.Pairs, H.Find).Item1;
                            break;
                        }
                    }
                    sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Make(sum & 63));
                }
                sum = sum * 5 + H.Use(x1);
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                C13.Touch();
                sum = sum * 5 + H.Use(x3);
            }
            sum = sum * 5 + H.Use(a0);
            x1 = a0;
            sum = sum * 5 + H.Use(x1);
            try
            {
                x2 = (H.Rnd(2) == 0 ? H.Pass(Array.Find(H.Pairs, H.Find).Item1) : x1);
            }
            catch (E1)
            {
                try
                {
                    x1 = H.Func();
                    sum = sum * 5 + H.Use2(x2, H.Func());
                    H.Next();
                }
                finally
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x2);
                }
                Array.Sort(H.Two, H.Cmp);
                x3 = x3;
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception)
            {
                H.Direct();
                sum = sum * 5 + H.Use(a0);
            }
            C9.Touch();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = a0;
            if (H.Rnd(3) == 0)
            {
                x1 = H.Func();
                sum = sum * 5 + H.Use2(x3, H.Func());
                break;
            }
            else
            {
                object x4 = (H.Rnd(2) == 0 ? H.Make(46) : H.Make(sum & 63));
            }
            sum = sum * 5 + H.Use(x3);
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    try
                    {
                        x1 = null;
                        if (H.Rnd(2) == 0)
                        {
                            x3 = H.Make(sum & 63);
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Act();
                                object x7 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                Pair p9 = H.MakePair(x1, x1);
                                object x10 = H.Pass(H.Make(sum & 63));
                                H.Direct();
                                GC.Collect();
                                H.Act();
                            }
                            continue;
                        }
                        GC.WaitForPendingFinalizers();
                    }
                    catch (InvalidOperationException)
                    {
                        x3 = H.Make(sum & 63);
                        H.Sort();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x3);
                    object x11 = H.Make(sum & 63);
                }
                sum = sum * 5 + H.Use(x1);
                x3 = H.Func();
            }
            catch (InvalidOperationException)
            {
                H.Act();
                object x12 = H.Make(42);
                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(H.Make(9), H.Make(44));
                H.Next();
                sum = sum * 5 + H.Use(x3);
                throw;
            }
            H.Direct();
            object x13 = H.Make(sum & 63);
            object x14 = H.Pass(H.Make(sum & 63));
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(3) == 0)
            {
                object x4 = H.Make(sum & 63);
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    try
                    {
                        H.Next();
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                x4 = H.Make(90);
                                sum = sum * 5 + H.Use2(H.Make(36), null);
                            }
                            else
                            {
                                Pair p5 = H.MakePair(H.Make(61), a0);
                            }
                            object x6 = H.Func();
                            if (H.Rnd(2) == 0)
                            {
                                object x7 = H.Pass(H.Make(sum & 63));
                            }
                        }
                        catch (InvalidOperationException) when (H.Use(x2) != 46)
                        {
                            try
                            {
                                H.Next();
                            }
                            catch (E1)
                            {
                                Pair p8 = H.MakePair(H.Func(), x2);
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use2(H.Make(62), x4);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                object x9 = H.Func();
                                sum = sum * 5 + H.Use2(x9, H.Make(89));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x4);
                            }
                            object x10 = H.Pass(H.Func());
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                        a0 = H.Make(sum & 63);
                        H.Next();
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use(x4);
                        if (H.Rnd(3) == 0)
                        {
                            x4 = x2;
                            for (int i11 = 0; i11 < 2; i11++)
                            {
                                x4 = x2;
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x2);
                }
                H.Act();
                Pair p12 = H.MakePair(H.Make(57), x4);
            }
            else
            {
                H.Next();
                sum = sum * 5 + H.Use2(a0, a0);
            }
            GC.Collect();
            a0 = H.Make(91);
            H.Sort();
            object x13 = a0;
            object x14 = (H.Rnd(2) == 0 ? H.Make(22) : H.Make(47));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x2 = H.Func();
            a0 = x1;
            sum = sum * 5 + H.Use(x1);
            try
            {
                a0 = H.Make(34);
                H.Act();
            }
            catch (E1)
            {
                if (H.Rnd(3) == 0)
                {
                    Pair p4 = H.MakePair(H.Make(sum & 63), a0);
                    try
                    {
                        a0 = H.Make(sum & 63);
                        H.Next();
                    }
                    catch (E2)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use2(x2, a0);
                    }
                    GC.Collect();
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use2(p4.A, H.Make(22));
                                object x6 = H.Make(84);
                                H.Direct();
                                return sum;
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (E1)
                        {
                            GC.Collect();
                            H.Next();
                            sum = sum * 5 + H.Use2(a0, H.Make(58));
                        }
                        GC.WaitForPendingFinalizers();
                        Pair p7 = H.MakePair(H.Make(58), x2);
                        x2 = H.Func();
                        try
                        {
                            try
                            {
                                a0 = H.Make(sum & 63);
                                C14.Touch();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(25)), H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(x2, H.Func());
                            }
                            catch (Exception)
                            {
                                a0 = H.Func();
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(54)), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                            }
                            H.Direct();
                        }
                        catch (E1)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        H.Direct();
                    }
                }
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                object x8 = H.Func();
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            H.Act();
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(x1);
            }
            for (int i9 = 0; i9 < 3; i9++)
            {
                sum = sum * 5 + H.Use(a0);
                a0 = H.Make(49);
            }
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            C1.Touch();
            if (H.Rnd(2) == 0)
            {
                GC.Collect();
                if (H.Rnd(2) == 0)
                {
                    object x5 = H.Make(19);
                    sum = sum * 5 + H.Use(x5);
                }
                x1 = H.Pass(H.Make(sum & 63));
            }
            else
            {
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Pass(H.Make(30)))), H.Make(74));
            }
            H.Sort();
            for (int i6 = 0; i6 < 3; i6++)
            {
                Pair p7 = H.MakePair(H.Make(74), x2);
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        x2 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(53));
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            object x9 = p7.B;
                            object x10 = H.Make(sum & 63);
                            GC.Collect();
                        }
                        GC.WaitForPendingFinalizers();
                    }
                    finally
                    {
                        H.Next();
                        sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    Pair p11 = H.MakePair(H.Func(), x1);
                }
                object x12 = H.Pass(H.Make(sum & 63));
                object x13 = a0;
            }
            object x14 = H.Pass(H.Make(43));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                H.Sort();
            }
            catch (E1) when (H.Use(x1) != 55)
            {
                object x5 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
            }
            catch (Exception) when (H.Use(x1) != 33)
            {
                H.Next();
                Pair p6 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x3);
                sum = sum * 5 + H.Use(x2);
            }
            sum = sum * 5 + H.Use(x2);
            try
            {
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            H.Next();
            a0 = H.Make(48);
            try
            {
                a0 = x1;
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                try
                {
                    H.Next();
                    H.Act();
                }
                catch (E2)
                {
                    try
                    {
                        Pair p7 = H.MakePair(H.Make(sum & 63), x2);
                    }
                    finally
                    {
                        if (H.Rnd(2) == 0)
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                        }
                        try
                        {
                            a0 = H.Make(38);
                            H.Act();
                            H.Next();
                        }
                        catch (E1)
                        {
                            object x8 = H.Pass(H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(H.Make(26), H.Make(76));
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                        }
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, Array.Find(H.Pairs, H.Find).Item1);
                    }
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
            }
            GC.WaitForPendingFinalizers();
            H.Direct();
            x3 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
            try
            {
                H.Next();
            }
            catch (E2) when (H.Use(a0) != 24)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(27)));
            }
            H.Next();
            for (int i3 = 0; i3 < 3; i3++)
            {
                H.Direct();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(41));
            }
            try
            {
                sum = sum * 5 + H.Use(a0);
                Array.Sort(H.Two, H.Cmp);
                C7.Touch();
            }
            catch (E1)
            {
                a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63)));
                try
                {
                    a0 = H.Func();
                    object x4 = H.Make(97);
                    H.Act();
                }
                catch (Exception)
                {
                    try
                    {
                        object x5 = H.Pass(H.Make(sum & 63));
                        C12.Touch();
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            H.Sort();
                            H.Act();
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                x5 = H.Make(sum & 63);
                                Pair p7 = H.MakePair(x1, a0);
                                H.Sort();
                            }
                            catch (Exception)
                            {
                                object x8 = H.Make(sum & 63);
                                Pair p9 = H.MakePair(H.Make(sum & 63), x5);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            object x10 = x5;
                            sum = sum * 5 + H.Use2(null, H.Make(sum & 63));
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        x1 = H.Make(51);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x1, H.Make(2));
                    }
                    H.Act();
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
                sum = sum * 5 + H.Use(a0);
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Act();
            H.Direct();
            H.Direct();
            try
            {
                a0 = H.Make(73);
                H.Act();
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        H.Next();
                        H.Direct();
                    }
                    catch (InvalidOperationException) when (H.Use(a0) != 5)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(73)), H.Make(21));
                    }
                    catch (Exception) when (H.Use(x2) != 15)
                    {
                        H.Act();
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, x1);
                                object x4 = H.Make(63);
                                H.Act();
                            }
                            catch (E1)
                            {
                                x1 = a0;
                                H.Direct();
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Next();
                            object x5 = H.Make(sum & 63);
                        }
                        finally
                        {
                            GC.Collect();
                            if (H.Rnd(3) == 0)
                            {
                                Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                                H.Direct();
                                sum = sum * 5 + H.Use(x1);
                            }
                            else
                            {
                                H.Next();
                                H.Next();
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                    object x7 = H.Make(96);
                    a0 = Array.Find(H.Pairs, H.Find).Item1;
                }
                else
                {
                    C4.Touch();
                    sum = sum * 5 + H.Use(x2);
                }
                H.Direct();
            }
            catch (E1)
            {
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(H.Func(), x2);
                throw;
            }
            C14.Touch();
            C1.Touch();
            H.Direct();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                object x3 = H.Make(sum & 63);
            }
            else
            {
                if (H.Rnd(2) == 0)
                {
                    H.Next();
                    object x4 = H.Make(sum & 63);
                    x1 = H.Make(59);
                }
                sum = sum * 5 + H.Use(a0);
            }
            sum = sum * 5 + H.Use2(x1, H.Make(62));
            sum = sum * 5 + H.Use(a0);
            for (int i5 = 0; i5 < 3; i5++)
            {
                object x6 = H.Make(sum & 63);
                Pair p7 = H.MakePair(H.Pass(H.Pass(H.Make(75))), a0);
            }
            try
            {
                try
                {
                    try
                    {
                        GC.WaitForPendingFinalizers();
                        H.Next();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use(x1);
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                    Pair p8 = H.MakePair(H.Make(1), x1);
                    object x9 = H.Make(sum & 63);
                    H.Direct();
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(a0, a0);
                    sum = sum * 5 + H.Use2(H.Make(15), H.Make(68));
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x1);
                    throw;
                }
                H.Direct();
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception) when (H.Use(a0) != 11)
            {
                a0 = H.Pass(H.Pass(H.Make(23)));
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
            }
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x1 = x2;
            sum = sum * 5 + H.Use(x2);
            H.Next();
            GC.WaitForPendingFinalizers();
            C8.Touch();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x1);
            x3 = H.Make(34);
            GC.WaitForPendingFinalizers();
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(x2);
                return sum;
            }
            sum = sum * 5 + H.Use(x1);
            H.Act();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    a0 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                }
                catch (InvalidOperationException) when (H.Use(a0) != 43)
                {
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    try
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x4 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                                break;
                            }
                            else
                            {
                                object x5 = a0;
                                object x6 = H.Pass(H.Make(50));
                            }
                            H.Direct();
                        }
                        finally
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                sum = sum * 5 + H.Use2(H.Make(19), H.Pass(H.Make(sum & 63)));
                                object x8 = H.Make(73);
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            if (H.Rnd(2) == 0)
                            {
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                                continue;
                            }
                            if (H.Rnd(3) == 0)
                            {
                                object x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x9);
                                break;
                            }
                            H.Sort();
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(a0);
                            H.Sort();
                        }
                    }
                    finally
                    {
                        GC.WaitForPendingFinalizers();
                        H.Direct();
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(53));
                }
                sum = sum * 5 + H.Use(x1);
            }
            a0 = a0;
            object x10 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : x1));
            sum = sum * 5 + H.Use2(a0, H.Make(71));
            object x11 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : x10);
            Pair p12 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? x10 : H.Pass(H.Make(sum & 63)))), x11);
            object x13 = H.Pass(H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1)), null);
            if (H.Rnd(3) == 0)
            {
                try
                {
                    sum = sum * 5 + H.Use2(null, (H.Rnd(2) == 0 ? H.Func() : H.Func()));
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            object x3 = H.Make(sum & 63);
                            x1 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(x1, H.Make(93));
                        }
                        object x4 = null;
                        sum = sum * 5 + H.Use2(H.Pass(a0), H.Make(sum & 63));
                        throw;
                    }
                    H.Direct();
                }
                catch (E2) when (H.Use(x1) != 18)
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(a0, x1);
                        Pair p5 = H.MakePair(H.Make(44), x1);
                    }
                    catch (InvalidOperationException)
                    {
                        try
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                GC.Collect();
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(a0, H.Pass(x1));
                                H.Act();
                            }
                            H.Next();
                            C11.Touch();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            x1 = a0;
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use2(H.Make(16), a0);
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                object x8 = x1;
                                GC.WaitForPendingFinalizers();
                            }
                        }
                        sum = sum * 5 + H.Use2(a0, a0);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use(x1);
                }
                C9.Touch();
            }
            else
            {
                x1 = H.Make(sum & 63);
            }
            H.Next();
        }
        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Func() : H.Make(3)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Pair p4 = H.MakePair(H.Pass(x1), x2);
            Pair p5 = H.MakePair(H.Make(sum & 63), x2);
            if (H.Rnd(3) == 0)
            {
                a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                GC.Collect();
                                x2 = a0;
                                Pair p6 = H.MakePair(x1, x1);
                            }
                            H.Act();
                            H.Direct();
                        }
                        catch (E1)
                        {
                            Pair p7 = H.MakePair(H.Make(sum & 63), x2);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            x1 = H.Make(68);
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(p4.A);
                        }
                        GC.Collect();
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                        }
                        finally
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(8));
                                H.Act();
                            }
                            finally
                            {
                                object x8 = H.Func();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            try
                            {
                                object x9 = H.Make(sum & 63);
                                H.Next();
                            }
                            catch (E1)
                            {
                                GC.WaitForPendingFinalizers();
                                p4 = H.MakePair(a0, x1);
                                sum = sum * 5 + H.Use(x2);
                                throw;
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Sort();
                    }
                    try
                    {
                        x1 = x1;
                        sum = sum * 5 + H.Use(x1);
                        object x10 = H.Make(96);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                    }
                    C8.Touch();
                    GC.WaitForPendingFinalizers();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    p5 = H.MakePair(x2, H.Pass(H.Make(sum & 63)));
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception) when (H.Use(p5.A) != 45)
                {
                    x1 = x1;
                    object x11 = H.Pass(H.Make(35));
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                }
                Array.Sort(H.Two, H.Cmp);
            }
            else
            {
                object x12 = Array.Find(H.Pairs, H.Find).Item1;
                Pair p13 = H.MakePair(a0, p5.B);
            }
            sum = sum * 5 + H.Use(x1);
            object x14 = H.Make(91);
            object x15 = x2;
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Func());
            }
            catch (Exception)
            {
                for (int i3 = 0; i3 < 2; i3++)
                {
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        C3.Touch();
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        C0.Touch();
                    }
                    catch (InvalidOperationException)
                    {
                        try
                        {
                            for (int i4 = 0; i4 < 3; i4++)
                            {
                                sum = sum * 5 + H.Use2(H.Make(58), H.Make(91));
                                sum = sum * 5 + H.Use2(a0, H.Make(4));
                                Pair p5 = H.MakePair(H.Pass(a0), a0);
                                x1 = H.Make(85);
                                a0 = H.Func();
                            }
                            object x6 = x1;
                            if (H.Rnd(2) == 0)
                            {
                                H.Sort();
                                GC.Collect();
                                sum = sum * 5 + H.Use(a0);
                                break;
                            }
                            H.Direct();
                        }
                        catch (E2)
                        {
                            object x7 = H.Func();
                            object x8 = H.Func();
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        H.Act();
                        object x9 = H.Make(49);
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use2(H.Func(), H.Pass(a0));
                    }
                    H.Act();
                    sum = sum * 5 + H.Use2(x1, null);
                    try
                    {
                        H.Sort();
                        C0.Touch();
                        H.Act();
                    }
                    finally
                    {
                        object x10 = H.Make(72);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    object x11 = H.Make(sum & 63);
                }
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            a0 = H.Pass(x1);
            H.Sort();
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63))), H.Make(52));
            object x12 = H.Make(57);
            sum = sum * 5 + H.Use(a0);
            a0 = H.Pass(H.Pass(H.Pass(H.Make(sum & 63))));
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
