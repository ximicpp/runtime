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
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    sum = sum * 5 + H.Use(a0);
                    Array.Sort(H.Two, H.Cmp);
                    H.Act();
                    if (H.Rnd(2) == 0)
                    {
                        object x6 = H.Make(sum & 63);
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            H.Next();
                            Pair p8 = H.MakePair(H.Make(sum & 63), x2);
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                C6.Touch();
                            }
                            catch (E1)
                            {
                                a0 = x3;
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                        }
                        object x9 = x6;
                        break;
                    }
                    for (int i10 = 0; i10 < 3; i10++)
                    {
                        x3 = null;
                        try
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            H.Next();
                            if (H.Rnd(3) == 0)
                            {
                                object x11 = H.Make(sum & 63);
                                object x12 = H.Make(79);
                                continue;
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Next();
                        object x13 = H.Make(65);
                        Pair p14 = H.MakePair(H.Pass(H.Make(76)), x1);
                    }
                }
                H.Sort();
                object x15 = a0;
                GC.WaitForPendingFinalizers();
            }
            catch (E2) when (H.Use(x1) != 5)
            {
                x2 = a0;
                sum = sum * 5 + H.Use(x2);
            }
            GC.Collect();
            object x16 = H.Make(2);
            H.Act();
            H.Next();
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(x1, null);
            H.Next();
            if (H.Rnd(3) == 0)
            {
                object x4 = H.Make(sum & 63);
                try
                {
                    sum = sum * 5 + H.Use2(H.Pass(a0), x2);
                    if (H.Rnd(3) == 0)
                    {
                        Pair p5 = H.MakePair(H.Pass(x4), a0);
                    }
                    C5.Touch();
                }
                finally
                {
                    H.Direct();
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(H.Make(74), H.Make(17));
                }
                GC.WaitForPendingFinalizers();
                object x6 = H.Make(sum & 63);
                continue;
            }
            else
            {
                try
                {
                    H.Direct();
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(45)));
                        if (H.Rnd(2) == 0)
                        {
                            x1 = H.Make(98);
                            Pair p7 = H.MakePair(H.Make(sum & 63), x2);
                            GC.Collect();
                            return sum;
                        }
                        else
                        {
                            sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(34)));
                            H.Sort();
                        }
                        H.Sort();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(92));
                        sum = sum * 5 + H.Use(x2);
                    }
                    object x8 = x2;
                }
                catch (InvalidOperationException)
                {
                    object x9 = (H.Rnd(2) == 0 ? H.Func() : null);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(x2, H.Make(56));
                    C7.Touch();
                    sum = sum * 5 + H.Use2(H.Make(8), H.Func());
                }
                C2.Touch();
            }
            H.Sort();
            try
            {
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (InvalidOperationException)
                    {
                        a0 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use(x2);
                        throw;
                    }
                    catch (Exception) when (H.Use(x2) != 4)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(68));
                        Pair p10 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    object x11 = H.Make(sum & 63);
                    object x12 = H.Make(1);
                }
                object x13 = H.Pass(H.Make(65));
                H.Act();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Pass((H.Rnd(2) == 0 ? H.Make(94) : H.Make(40))) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(33)))));
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                Pair p14 = H.MakePair(H.Pass(H.Make(25)), x1);
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            object x15 = H.Make(4);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Next();
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(x1);
                continue;
            }
            else
            {
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    object x3 = H.Func();
                    H.Next();
                }
                catch (Exception) when (H.Use(x1) != 53)
                {
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        try
                        {
                            for (int i4 = 0; i4 < 3; i4++)
                            {
                                H.Next();
                                Pair p5 = H.MakePair(x1, a0);
                                x1 = H.Make(84);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Sort();
                        }
                        catch (E2)
                        {
                            a0 = H.Pass(H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(a0, H.Make(32));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(21));
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(a0, x1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                        }
                        catch (Exception)
                        {
                            object x6 = (H.Rnd(2) == 0 ? H.Make(61) : null);
                            sum = sum * 5 + H.Use2(H.Pass(a0), H.Pass(H.Make(79)));
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.Collect();
                    }
                    catch (Exception)
                    {
                        H.Act();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Func()));
                }
                H.Sort();
            }
            GC.WaitForPendingFinalizers();
            object x7 = H.Make(34);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.Collect();
            sum = sum * 5 + H.Use(x2);
            H.Next();
            try
            {
                try
                {
                    H.Act();
                    H.Next();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    H.Direct();
                    sum = sum * 5 + H.Use(x3);
                }
                C0.Touch();
                object x5 = H.Make(sum & 63);
            }
            finally
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    try
                    {
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            sum = sum * 5 + H.Use(x2);
                            C4.Touch();
                        }
                        H.Direct();
                        try
                        {
                            Pair p8 = H.MakePair(H.Make(sum & 63), x3);
                            C11.Touch();
                            C8.Touch();
                            GC.Collect();
                        }
                        catch (E2)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x3);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(x3, H.Make(28));
                            }
                            catch (Exception)
                            {
                                Pair p9 = H.MakePair(H.Make(sum & 63), a0);
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x2);
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use2(H.Pass(a0), H.Make(sum & 63));
                        }
                        catch (Exception) when (H.Use(x1) != 22)
                        {
                            Pair p10 = H.MakePair(a0, a0);
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1) when (H.Use(x1) != 40)
                    {
                        sum = sum * 5 + H.Use(x2);
                        Pair p11 = H.MakePair((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : Array.Find(H.Pairs, H.Find).Item1), x3);
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : a0), H.Make(17));
                    }
                    catch (Exception)
                    {
                        H.Next();
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x3 : H.Pass(H.Make(20))), H.Make(sum & 63));
                    }
                    a0 = H.Make(sum & 63);
                    object x12 = H.Func();
                    C1.Touch();
                }
                Pair p13 = H.MakePair(H.Pass(x3), x2);
                sum = sum * 5 + H.Use(x1);
            }
            object x14 = H.Func();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(x4, H.Pass(H.Pass(H.Func())));
            x4 = H.Make(48);
            Pair p5 = H.MakePair(a0, x1);
            try
            {
                sum = sum * 5 + H.Use(x2);
                for (int i6 = 0; i6 < 2; i6++)
                {
                    x4 = H.Pass(H.Make(35));
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                GC.Collect();
                                object x8 = H.Make(sum & 63);
                            }
                            else
                            {
                                H.Next();
                                x1 = H.Func();
                            }
                            H.Direct();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                x1 = H.Make(83);
                                object x9 = H.Make(65);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            H.Sort();
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                        }
                        H.Act();
                        x2 = H.Make(15);
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x2);
                    }
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x2);
                }
                H.Next();
                H.Next();
            }
            catch (E1)
            {
                x4 = H.Pass(H.Pass(H.Func()));
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            catch (Exception)
            {
                x1 = H.Make(72);
                object x10 = H.Func();
                sum = sum * 5 + H.Use2(x4, Array.Find(H.Pairs, H.Find).Item1);
            }
            GC.Collect();
            sum = sum * 5 + H.Use2(x4, (H.Rnd(2) == 0 ? x4 : H.Func()));
            object x11 = H.Make(67);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    x1 = H.Make(sum & 63);
                    H.Next();
                }
                finally
                {
                    H.Act();
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : (H.Rnd(2) == 0 ? H.Make(69) : x1)), a0);
                }
                H.Next();
                try
                {
                    object x4 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x4);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2) when (H.Use(x1) != 22)
                {
                    x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(45));
                    object x5 = H.Pass(H.Pass(a0));
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    try
                    {
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x7 = H.Make(sum & 63);
                                H.Next();
                                break;
                            }
                            sum = sum * 5 + H.Use(a0);
                            H.Direct();
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), a0);
                        }
                        H.Next();
                        H.Direct();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x1);
                        C10.Touch();
                        sum = sum * 5 + H.Use2(H.Pass(a0), H.Make(sum & 63));
                    }
                    H.Direct();
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        H.Direct();
                        Array.Sort(H.Two, H.Cmp);
                        object x9 = x1;
                        H.Next();
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                H.Act();
                H.Next();
                object x10 = H.Make(sum & 63);
            }
            sum = sum * 5 + H.Use(x1);
            H.Act();
            C7.Touch();
            object x11 = H.Func();
            x1 = H.Make(63);
            object x12 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(a0, a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x2);
            H.Sort();
            try
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    sum = sum * 5 + H.Use(x3);
                    object x6 = H.Make(39);
                    try
                    {
                        object x7 = H.Make(sum & 63);
                    }
                    finally
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    }
                    try
                    {
                        Pair p8 = H.MakePair(x3, x1);
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                            if (H.Rnd(2) == 0)
                            {
                                x3 = x1;
                                x2 = H.Make(93);
                                object x9 = H.Make(sum & 63);
                            }
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x3);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception) when (H.Use(x3) != 27)
                    {
                        Pair p10 = H.MakePair((H.Rnd(2) == 0 ? H.Make(37) : H.Make(sum & 63)), a0);
                        sum = sum * 5 + H.Use2(a0, H.Func());
                    }
                    catch (Exception)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use2(x2, H.Make(80));
                        throw;
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                object x11 = H.Make(42);
                sum = sum * 5 + H.Use(x3);
                C5.Touch();
            }
            catch (E2)
            {
                Array.Sort(H.Two, H.Cmp);
                x2 = H.Pass(H.Make(sum & 63));
                sum = sum * 5 + H.Use(x3);
            }
            C4.Touch();
            sum = sum * 5 + H.Use(a0);
            object x12 = H.Make(47);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Pass(H.Make(sum & 63));
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(x4);
                sum = sum * 5 + H.Use2(H.Make(17), H.Make(46));
                try
                {
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1)));
                        x4 = H.Func();
                        continue;
                    }
                    else
                    {
                        Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(p5.B, H.Make(32));
                                sum = sum * 5 + H.Use2(x2, H.Make(87));
                                GC.WaitForPendingFinalizers();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(x2);
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Act();
                        }
                        finally
                        {
                            p5 = H.MakePair(x4, H.Make(sum & 63));
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    sum = sum * 5 + H.Use(a0);
                }
            }
            else
            {
                try
                {
                    Pair p6 = H.MakePair(H.Pass(H.Make(18)), x1);
                    C2.Touch();
                    C8.Touch();
                }
                finally
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        GC.Collect();
                        a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(H.Make(52), H.Make(44));
                    }
                    catch (Exception) when (H.Use(x2) != 19)
                    {
                        try
                        {
                            H.Sort();
                            object x7 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass(H.Make(3)));
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            object x8 = H.Make(98);
                            sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Make(sum & 63)));
                        }
                        sum = sum * 5 + H.Use(x4);
                    }
                    object x9 = x4;
                    sum = sum * 5 + H.Use2(x2, H.Func());
                }
                GC.Collect();
                sum = sum * 5 + H.Use(x2);
            }
            H.Direct();
            Pair p10 = H.MakePair(H.Make(sum & 63), x1);
            a0 = H.Make(47);
            a0 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = x1;
            H.Sort();
            Pair p4 = H.MakePair(H.Make(sum & 63), a0);
            if (H.Rnd(3) == 0)
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        Pair p7 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(94)) : H.Make(59))), x3);
                        Pair p8 = H.MakePair(H.Pass(a0), x1);
                    }
                    GC.Collect();
                    H.Sort();
                }
                continue;
            }
            else
            {
                for (int i9 = 0; i9 < 3; i9++)
                {
                    for (int i10 = 0; i10 < 3; i10++)
                    {
                        try
                        {
                            a0 = H.Func();
                            if (H.Rnd(2) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                return sum;
                            }
                        }
                        catch (InvalidOperationException)
                        {
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(x3);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            try
                            {
                                H.Next();
                                C2.Touch();
                                object x11 = H.Make(sum & 63);
                            }
                            finally
                            {
                                Pair p12 = H.MakePair(H.Pass(H.Make(87)), a0);
                                sum = sum * 5 + H.Use(x3);
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(H.Make(43), H.Func());
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Func());
                        }
                        GC.Collect();
                    }
                    object x13 = H.Make(33);
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use2(x1, H.Func());
            }
            a0 = H.Pass(H.Make(78));
            a0 = x1;
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        GC.WaitForPendingFinalizers();
                    }
                    catch (Exception)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(92));
                    }
                }
                else
                {
                    H.Direct();
                }
            }
            catch (E1)
            {
                H.Direct();
                H.Next();
                sum = sum * 5 + H.Use(x1);
            }
            GC.Collect();
            C8.Touch();
            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use2(x1, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(a0);
            x1 = a0;
            for (int i4 = 0; i4 < 2; i4++)
            {
                try
                {
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException) when (H.Use(x1) != 5)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                H.Act();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                Pair p5 = H.MakePair(H.Make(27), x2);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : x1)));
                            }
                            catch (Exception)
                            {
                                a0 = H.Make(61);
                                Pair p6 = H.MakePair(H.Make(sum & 63), x2);
                                sum = sum * 5 + H.Use(x2);
                            }
                            if (H.Rnd(3) == 0)
                            {
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                            }
                            else
                            {
                                object x7 = x1;
                            }
                        }
                        Pair p8 = H.MakePair(H.Func(), a0);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException) when (H.Use(x1) != 53)
                    {
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use2(H.Func(), x2);
                }
                GC.Collect();
                C2.Touch();
                Array.Sort(H.Two, H.Cmp);
                Array.Sort(H.Two, H.Cmp);
            }
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Func()), Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                object x5 = H.Make(sum & 63);
                continue;
            }
            object x6 = H.Make(sum & 63);
            if (H.Rnd(3) == 0)
            {
                C8.Touch();
                for (int i7 = 0; i7 < 2; i7++)
                {
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        object x9 = H.Func();
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
                                object x10 = x2;
                            }
                            catch (E1) when (H.Use(x3) != 17)
                            {
                                sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? x1 : H.Make(sum & 63)));
                                sum = sum * 5 + H.Use2(x1, H.Make(89));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x2);
                                H.Next();
                                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : x2));
                            }
                            H.Sort();
                            try
                            {
                                H.Next();
                                Pair p11 = H.MakePair(H.Make(32), x6);
                                object x12 = x2;
                            }
                            catch (E2) when (H.Use(x1) != 41)
                            {
                                sum = sum * 5 + H.Use2(x9, H.Pass(x2));
                                sum = sum * 5 + H.Use(x2);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            if (H.Rnd(3) == 0)
                            {
                                x9 = x2;
                                H.Next();
                                sum = sum * 5 + H.Use(x9);
                                break;
                            }
                            else
                            {
                                x2 = H.Make(sum & 63);
                            }
                        }
                        else
                        {
                            H.Sort();
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(17) : H.Make(88)), H.Make(sum & 63));
                                continue;
                            }
                            else
                            {
                                H.Sort();
                            }
                        }
                        try
                        {
                            H.Sort();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Make(14), (H.Rnd(2) == 0 ? null : H.Make(sum & 63)));
                            sum = sum * 5 + H.Use(x1);
                        }
                    }
                    Array.Sort(H.Two, H.Cmp);
                    Pair p13 = H.MakePair(H.Make(sum & 63), x6);
                }
            }
            Pair p14 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), x1);
            x3 = H.Make(sum & 63);
            x6 = H.Make(66);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        Pair p5 = H.MakePair(H.Make(17), a0);
                        try
                        {
                            try
                            {
                                H.Direct();
                                Array.Sort(H.Two, H.Cmp);
                                a0 = a0;
                                H.Next();
                            }
                            catch (E1) when (H.Use(p5.B) != 16)
                            {
                                Pair p6 = H.MakePair(null, a0);
                                a0 = H.Pass(H.Make(92));
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            catch (Exception)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(a0);
                            }
                            C7.Touch();
                            try
                            {
                                object x7 = H.Make(9);
                            }
                            catch (E2)
                            {
                                x1 = H.Make(62);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception) when (H.Use(x1) != 36)
                            {
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(54), H.Pass(H.Make(sum & 63)));
                            }
                            H.Sort();
                            C8.Touch();
                        }
                        finally
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                                object x8 = x1;
                                sum = sum * 5 + H.Use(x1);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                    }
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(63)));
                }
                object x9 = H.Make(81);
            }
            object x10 = H.Make(3);
            sum = sum * 5 + H.Use(a0);
            x1 = H.Func();
            x10 = x10;
            object x11 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                x1 = H.Pass(H.Func());
                                H.Act();
                            }
                            catch (E2)
                            {
                                C12.Touch();
                                H.Next();
                                sum = sum * 5 + H.Use(x3);
                            }
                            object x6 = (H.Rnd(2) == 0 ? x1 : H.Pass(H.Func()));
                        }
                        if (H.Rnd(3) == 0)
                        {
                            H.Act();
                            object x7 = H.Make(sum & 63);
                        }
                        H.Sort();
                    }
                    catch (InvalidOperationException)
                    {
                        x1 = a0;
                        object x8 = H.Pass(H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    try
                    {
                        H.Act();
                        for (int i9 = 0; i9 < 3; i9++)
                        {
                            try
                            {
                                a0 = H.Pass(H.Make(34));
                                C0.Touch();
                            }
                            catch (E1)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            catch (Exception)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Pass(H.Make(sum & 63))));
                                sum = sum * 5 + H.Use(x3);
                                throw;
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x3);
                            GC.WaitForPendingFinalizers();
                            GC.Collect();
                            Pair p10 = H.MakePair(H.Make(92), x1);
                        }
                        C11.Touch();
                    }
                    catch (InvalidOperationException)
                    {
                        x3 = H.Make(sum & 63);
                        Pair p11 = H.MakePair(H.Make(sum & 63), x3);
                        sum = sum * 5 + H.Use2(x3, H.Pass(x3));
                    }
                    catch (Exception) when (H.Use(x1) != 48)
                    {
                        sum = sum * 5 + H.Use2(a0, x2);
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use2(x3, H.Make(50));
                    }
                    GC.WaitForPendingFinalizers();
                    object x12 = x3;
                    sum = sum * 5 + H.Use(x2);
                }
                H.Act();
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use(x3);
            sum = sum * 5 + H.Use(x3);
            sum = sum * 5 + H.Use(x3);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = x1;
            try
            {
                a0 = x4;
                x2 = H.Pass(H.Func());
            }
            catch (E2) when (H.Use(a0) != 49)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(x2, H.Make(90));
            }
            catch (Exception)
            {
                try
                {
                    C9.Touch();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException) when (H.Use(x1) != 43)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        try
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                sum = sum * 5 + H.Use(x2);
                                H.Direct();
                                Pair p7 = H.MakePair(H.Make(sum & 63), a0);
                                H.Act();
                            }
                            try
                            {
                                object x8 = H.Make(62);
                                object x9 = H.Make(sum & 63);
                                H.Next();
                            }
                            catch (E2)
                            {
                                H.Direct();
                                object x10 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            C7.Touch();
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)), H.Make(49));
                                sum = sum * 5 + H.Use(x1);
                                continue;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Sort();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(x4, x1);
                            object x11 = H.Make(42);
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Sort();
                        object x12 = null;
                        object x13 = H.Make(sum & 63);
                    }
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? a0 : x4), H.Pass(H.Make(sum & 63)));
                    sum = sum * 5 + H.Use2(H.Pass(H.Func()), Array.Find(H.Pairs, H.Find).Item1);
                }
                catch (Exception) when (H.Use(x1) != 40)
                {
                    x2 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                    throw;
                }
                C2.Touch();
                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Pass(Array.Find(H.Pairs, H.Find).Item1) : (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : null)));
            }
            C4.Touch();
            Pair p14 = H.MakePair(H.Pass(H.Make(sum & 63)), x2);
            x1 = H.Pass(H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = x2;
            object x6 = H.Make(77);
            Array.Sort(H.Two, H.Cmp);
            try
            {
                x5 = H.Make(sum & 63);
                Array.Sort(H.Two, H.Cmp);
                object x7 = x1;
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                for (int i8 = 0; i8 < 2; i8++)
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                H.Next();
                                H.Sort();
                            }
                            catch (E1) when (H.Use(x3) != 9)
                            {
                                x6 = x5;
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                        }
                        else
                        {
                            C13.Touch();
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        try
                        {
                            object x9 = H.Make(sum & 63);
                            C11.Touch();
                            GC.Collect();
                        }
                        catch (InvalidOperationException) when (H.Use(x6) != 28)
                        {
                            sum = sum * 5 + H.Use2(x5, (H.Rnd(2) == 0 ? H.Make(29) : H.Pass(null)));
                            Pair p10 = H.MakePair(x6, x6);
                            sum = sum * 5 + H.Use(x5);
                        }
                        H.Act();
                        H.Next();
                        sum = sum * 5 + H.Use(x5);
                    }
                    catch (Exception)
                    {
                        Pair p11 = H.MakePair(H.Pass(H.Pass(H.Make(sum & 63))), x6);
                        sum = sum * 5 + H.Use(x6);
                        throw;
                    }
                    GC.WaitForPendingFinalizers();
                    H.Next();
                    sum = sum * 5 + H.Use(x2);
                    x3 = H.Make(92);
                }
                sum = sum * 5 + H.Use2(x6, null);
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            H.Sort();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                object x4 = H.Pass(x2);
                H.Next();
            }
            catch (InvalidOperationException)
            {
                try
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(x1, H.Make(56));
                            try
                            {
                                object x6 = H.Make(sum & 63);
                                Pair p7 = H.MakePair(H.Make(12), x6);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                object x8 = H.Make(89);
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x1);
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            H.Next();
                            H.Next();
                        }
                        catch (E1)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Act();
                        H.Next();
                        H.Sort();
                    }
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        H.Direct();
                    }
                    finally
                    {
                        H.Sort();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                }
                catch (E1) when (H.Use(x2) != 36)
                {
                    x2 = x2;
                    C5.Touch();
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                }
                H.Direct();
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                Pair p9 = H.MakePair(H.Pass(H.Make(52)), x1);
                Pair p10 = H.MakePair(H.Make(sum & 63), x1);
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            Array.Sort(H.Two, H.Cmp);
            object x11 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()));
            C4.Touch();
            H.Next();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            GC.Collect();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Direct();
            x2 = Array.Find(H.Pairs, H.Find).Item1;
            H.Next();
            try
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(x2);
                    continue;
                }
                for (int i4 = 0; i4 < 2; i4++)
                {
                    x1 = H.Pass(H.Make(67));
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                C1.Touch();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                C0.Touch();
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            C9.Touch();
                        }
                        else
                        {
                            H.Next();
                        }
                        object x5 = x2;
                        x5 = H.Make(27);
                    }
                    catch (Exception)
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use2(H.Make(0), H.Func());
                                return sum;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                Pair p7 = H.MakePair(H.Make(10), a0);
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(a0, H.Make(1));
                                sum = sum * 5 + H.Use2(x2, H.Func());
                            }
                            x1 = H.Make(sum & 63);
                        }
                        sum = sum * 5 + H.Use2(x1, a0);
                    }
                    C14.Touch();
                    sum = sum * 5 + H.Use(a0);
                    x1 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Make(75), H.Make(sum & 63));
                }
                object x8 = H.Make(37);
                H.Next();
            }
            catch (Exception) when (H.Use(x1) != 30)
            {
                sum = sum * 5 + H.Use2(x1, x2);
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                H.Next();
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x1);
            }
            object x9 = H.Make(sum & 63);
            object x10 = H.Make(71);
            object x11 = H.Make(34);
        }
        sum = sum * 5 + H.Use2(x2, H.Make(38));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(H.Make(72), H.Make(96));
            x2 = H.Func();
            H.Direct();
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    sum = sum * 5 + H.Use(a0);
                    object x6 = a0;
                }
                Array.Sort(H.Two, H.Cmp);
                C2.Touch();
                H.Act();
            }
            catch (E1)
            {
                H.Next();
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(x3, H.Pass(H.Make(37)));
            }
            catch (Exception) when (H.Use(a0) != 44)
            {
                object x7 = H.Make(10);
                sum = sum * 5 + H.Use(x2);
            }
            H.Act();
        }
        sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            a0 = Array.Find(H.Pairs, H.Find).Item1;
            try
            {
                H.Next();
                for (int i5 = 0; i5 < 2; i5++)
                {
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x3);
                            }
                            if (H.Rnd(2) == 0)
                            {
                                object x6 = H.Make(sum & 63);
                                continue;
                            }
                            H.Next();
                        }
                        catch (E1)
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                object x8 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(x3, x8);
                                sum = sum * 5 + H.Use(x2);
                                Pair p9 = H.MakePair(H.Make(41), x8);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        sum = sum * 5 + H.Use(x2);
                        GC.Collect();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use2(x2, H.Pass(H.Pass(H.Make(65))));
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Direct();
                }
            }
            finally
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(52))), (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Func()));
                try
                {
                    for (int i10 = 0; i10 < 2; i10++)
                    {
                        a0 = H.Func();
                        try
                        {
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            Array.Sort(H.Two, H.Cmp);
                            x3 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x2);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Sort();
                        sum = sum * 5 + H.Use(x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    a0 = H.Func();
                    sum = sum * 5 + H.Use(x3);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
                sum = sum * 5 + H.Use(x2);
            }
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Make(11);
            object x11 = H.Make(6);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            a0 = H.Make(sum & 63);
            Pair p5 = H.MakePair(H.Make(sum & 63), x1);
            Array.Sort(H.Two, H.Cmp);
            x1 = p5.A;
            object x6 = H.Make(sum & 63);
            try
            {
                try
                {
                    Pair p7 = H.MakePair((H.Rnd(2) == 0 ? H.Make(45) : H.Make(sum & 63)), x2);
                    H.Next();
                    C4.Touch();
                }
                catch (E1)
                {
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        Pair p9 = H.MakePair(H.Make(61), a0);
                        H.Direct();
                        try
                        {
                            try
                            {
                                Pair p10 = H.MakePair(null, x6);
                                a0 = H.Make(sum & 63);
                                Pair p11 = H.MakePair(H.Func(), x3);
                                GC.Collect();
                            }
                            finally
                            {
                                a0 = x6;
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            try
                            {
                                C3.Touch();
                                x1 = H.Make(97);
                                H.Sort();
                            }
                            catch (InvalidOperationException)
                            {
                                GC.WaitForPendingFinalizers();
                                H.Direct();
                                sum = sum * 5 + H.Use2(p5.A, H.Make(10));
                            }
                            catch (Exception) when (H.Use(p9.B) != 34)
                            {
                                H.Sort();
                                object x12 = H.Pass(H.Func());
                                sum = sum * 5 + H.Use2(x1, H.Make(10));
                                throw;
                            }
                            H.Next();
                            object x13 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(Array.Find(H.Pairs, H.Find).Item1) : p9.B), H.Make(sum & 63));
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(1) : x6), H.Make(95));
                }
                H.Direct();
                H.Act();
            }
            catch (E2)
            {
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            object x14 = H.Func();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            x2 = H.Make(82);
            try
            {
                if (H.Rnd(2) == 0)
                {
                    x1 = H.Func();
                    Array.Sort(H.Two, H.Cmp);
                }
                GC.Collect();
            }
            catch (E2)
            {
                try
                {
                    object x5 = H.Make(58);
                    x5 = H.Make(29);
                }
                finally
                {
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x3);
                }
                H.Next();
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                C4.Touch();
                sum = sum * 5 + H.Use2(x1, H.Make(18));
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            H.Act();
            if (H.Rnd(3) == 0)
            {
                C10.Touch();
                H.Act();
                H.Next();
            }
            try
            {
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
            }
            catch (E1)
            {
                try
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        sum = sum * 5 + H.Use(x3);
                        try
                        {
                            H.Direct();
                            try
                            {
                                Pair p7 = H.MakePair(x1, x2);
                                sum = sum * 5 + H.Use(x1);
                                GC.Collect();
                            }
                            catch (InvalidOperationException)
                            {
                                x2 = H.Make(55);
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                Pair p8 = H.MakePair(x3, x1);
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Make(6), Array.Find(H.Pairs, H.Find).Item1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                object x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(47)), x3);
                                sum = sum * 5 + H.Use(x3);
                                GC.Collect();
                            }
                            catch (E1) when (H.Use(x3) != 46)
                            {
                                x2 = H.Func();
                                sum = sum * 5 + H.Use2(H.Make(61), H.Make(sum & 63));
                            }
                        }
                        catch (E1) when (H.Use(x2) != 52)
                        {
                            x3 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use(x3);
                            sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(0))));
                        }
                        catch (Exception)
                        {
                            a0 = a0;
                            Pair p10 = H.MakePair(H.Func(), x3);
                            sum = sum * 5 + H.Use(x2);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Direct();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    sum = sum * 5 + H.Use2(H.Make(40), H.Pass(x2));
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    object x11 = H.Pass(H.Make(sum & 63));
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                sum = sum * 5 + H.Use(x3);
            }
            H.Direct();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(x3, H.Pass(x3));
            C5.Touch();
            try
            {
                try
                {
                    x2 = H.Make(sum & 63);
                    GC.Collect();
                    H.Direct();
                    H.Act();
                }
                catch (E2)
                {
                    object x5 = a0;
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            Pair p7 = H.MakePair(H.Make(29), a0);
                            try
                            {
                                H.Next();
                                H.Sort();
                                H.Direct();
                                GC.WaitForPendingFinalizers();
                            }
                            catch (E1)
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(x2, H.Func());
                            }
                            H.Next();
                            break;
                        }
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, x3);
                                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                                x5 = H.Pass((H.Rnd(2) == 0 ? x3 : H.Make(5)));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                GC.Collect();
                                sum = sum * 5 + H.Use2(x2, H.Pass(H.Pass(H.Make(55))));
                            }
                            catch (Exception)
                            {
                                x2 = H.Make(42);
                                sum = sum * 5 + H.Use(x3);
                            }
                            C4.Touch();
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                H.Act();
                                GC.WaitForPendingFinalizers();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            return sum;
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(x3);
                            object x10 = H.Make(sum & 63);
                        }
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x3);
                        x5 = H.Make(42);
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    H.Act();
                    GC.Collect();
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                C14.Touch();
                object x11 = H.Make(93);
                object x12 = H.Make(sum & 63);
                C8.Touch();
            }
            finally
            {
                Pair p13 = H.MakePair(H.Make(4), a0);
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x2);
            }
            sum = sum * 5 + H.Use2(x3, H.Make(82));
            sum = sum * 5 + H.Use2(x2, x3);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(4);
            try
            {
                try
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                x4 = a0;
                                H.Act();
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(65));
                                C7.Touch();
                            }
                            catch (E1) when (H.Use(x1) != 57)
                            {
                                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use(x4);
                            }
                            GC.WaitForPendingFinalizers();
                            H.Sort();
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception) when (H.Use(a0) != 44)
                            {
                                x4 = null;
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            H.Next();
                        }
                        GC.Collect();
                        sum = sum * 5 + H.Use(x1);
                        C13.Touch();
                    }
                    catch (Exception) when (H.Use(a0) != 55)
                    {
                        try
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                H.Direct();
                                object x6 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : x4);
                                sum = sum * 5 + H.Use2(x2, x2);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(85));
                                GC.WaitForPendingFinalizers();
                                GC.WaitForPendingFinalizers();
                                a0 = H.Make(sum & 63);
                                H.Next();
                            }
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Sort();
                    x4 = H.Make(sum & 63);
                }
                catch (Exception)
                {
                    Array.Sort(H.Two, H.Cmp);
                    x1 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
                }
                H.Direct();
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
            }
            finally
            {
                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                sum = sum * 5 + H.Use(a0);
            }
            C10.Touch();
            sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
            Pair p8 = H.MakePair(H.Make(sum & 63), x4);
            x1 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(80));
            object x9 = x4;
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(x1, a0);
            GC.Collect();
            x1 = H.Make(sum & 63);
            object x3 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63)));
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    sum = sum * 5 + H.Use(x2);
                    H.Next();
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use(x1);
                        H.Next();
                        sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? x2 : (H.Rnd(2) == 0 ? H.Make(14) : H.Make(16))));
                    }
                }
            }
            finally
            {
                a0 = H.Make(sum & 63);
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use2(a0, H.Pass((H.Rnd(2) == 0 ? x3 : x2)));
            }
            H.Next();
            H.Direct();
            sum = sum * 5 + H.Use(x1);
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    object x6 = H.Pass(null);
                    sum = sum * 5 + H.Use2(x6, H.Pass(H.Make(88)));
                    continue;
                }
                H.Next();
                break;
            }
            else
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(7));
            }
            object x7 = H.Make(62);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(H.Make(86), H.Make(sum & 63));
            sum = sum * 5 + H.Use(a0);
            try
            {
                if (H.Rnd(2) == 0)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        H.Sort();
                        object x6 = H.Make(sum & 63);
                        H.Sort();
                    }
                    break;
                }
                if (H.Rnd(2) == 0)
                {
                    x2 = H.Pass(H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x1);
                    H.Next();
                    break;
                }
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        try
                        {
                            Pair p7 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
                            if (H.Rnd(3) == 0)
                            {
                                object x8 = H.Make(66);
                                object x9 = H.Func();
                                H.Next();
                            }
                            H.Direct();
                        }
                        catch (Exception)
                        {
                            Pair p10 = H.MakePair(H.Make(sum & 63), x2);
                            object x11 = H.Make(44);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                        H.Act();
                    }
                    finally
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.Collect();
                    object x12 = H.Make(sum & 63);
                    H.Next();
                    return sum;
                }
                else
                {
                    x3 = H.Func();
                }
            }
            catch (E1) when (H.Use(x3) != 22)
            {
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x2);
                throw;
            }
            catch (Exception)
            {
                H.Next();
                sum = sum * 5 + H.Use(x2);
                throw;
            }
            sum = sum * 5 + H.Use2(x3, x1);
            C3.Touch();
            object x13 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            GC.WaitForPendingFinalizers();
            try
            {
                x1 = H.Pass(H.Pass(H.Func()));
            }
            catch (Exception)
            {
                try
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use2(x1, H.Pass(x1));
                            H.Next();
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, H.Func());
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            continue;
                        }
                        sum = sum * 5 + H.Use(a0);
                        x1 = H.Pass(x2);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            for (int i4 = 0; i4 < 2; i4++)
                            {
                                object x5 = H.Func();
                                H.Next();
                                object x6 = (H.Rnd(2) == 0 ? H.Make(26) : H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x5);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        else
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                                a0 = x1;
                                sum = sum * 5 + H.Use(x1);
                                GC.Collect();
                            }
                            H.Sort();
                        }
                        object x8 = (H.Rnd(2) == 0 ? H.Pass(x2) : (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)));
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Make(11)));
                        throw;
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(20));
                        sum = sum * 5 + H.Use2(a0, H.Func());
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Act();
                    object x9 = x2;
                }
                finally
                {
                    sum = sum * 5 + H.Use2(x1, H.Func());
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? x2 : H.Pass(H.Make(sum & 63)))), H.Make(sum & 63));
                }
                sum = sum * 5 + H.Use(x2);
            }
            H.Next();
            object x10 = Array.Find(H.Pairs, H.Find).Item1;
            H.Next();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                try
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        H.Next();
                        GC.WaitForPendingFinalizers();
                        try
                        {
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(a0);
                                object x6 = H.Make(sum & 63);
                                H.Act();
                            }
                            catch (E1) when (H.Use(x1) != 37)
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(23));
                            }
                            H.Act();
                            if (H.Rnd(2) == 0)
                            {
                                H.Direct();
                                H.Sort();
                                continue;
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2) when (H.Use(x2) != 4)
                        {
                            object x7 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        C5.Touch();
                        object x8 = H.Make(sum & 63);
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (E2)
                        {
                            H.Act();
                            object x9 = x8;
                            sum = sum * 5 + H.Use(x2);
                        }
                        C10.Touch();
                    }
                    Pair p10 = H.MakePair(H.Make(1), x1);
                    sum = sum * 5 + H.Use(x1);
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    H.Direct();
                    sum = sum * 5 + H.Use(a0);
                }
                object x11 = x1;
            }
            sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? x1 : a0));
            sum = sum * 5 + H.Use(x2);
            object x12 = H.Make(91);
        }
        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                x2 = x1;
                H.Direct();
                try
                {
                    object x5 = x2;
                    x5 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use2(x2, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                    H.Act();
                }
                catch (E1)
                {
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x2);
                                object x7 = x1;
                            }
                            if (H.Rnd(2) == 0)
                            {
                                x1 = H.Make(58);
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                x2 = Array.Find(H.Pairs, H.Find).Item1;
                                break;
                            }
                        }
                        catch (Exception) when (H.Use(x2) != 18)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x2);
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception) when (H.Use(x2) != 30)
                        {
                            sum = sum * 5 + H.Use(a0);
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                        }
                        C0.Touch();
                        Array.Sort(H.Two, H.Cmp);
                        H.Direct();
                    }
                    catch (InvalidOperationException)
                    {
                        a0 = a0;
                        Pair p9 = H.MakePair(H.Make(sum & 63), x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        x2 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63)));
                        object x10 = a0;
                        sum = sum * 5 + H.Use2(H.Make(34), x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    sum = sum * 5 + H.Use(a0);
                }
                C0.Touch();
            }
            x1 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(a0);
            GC.WaitForPendingFinalizers();
            a0 = H.Func();
            H.Direct();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            sum = sum * 5 + H.Use2(H.Make(29), H.Func());
            sum = sum * 5 + H.Use2(H.Pass(H.Pass(x2)), null);
            sum = sum * 5 + H.Use(x1);
            a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : x3);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(H.Pass(H.Make(66)), H.Make(55));
            x2 = x2;
            GC.WaitForPendingFinalizers();
            try
            {
                try
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        object x6 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)) : H.Func());
                        sum = sum * 5 + H.Use(x2);
                        if (H.Rnd(3) == 0)
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                H.Next();
                                object x8 = (H.Rnd(2) == 0 ? H.Pass(H.Make(82)) : x6);
                                sum = sum * 5 + H.Use2(x2, x1);
                                Array.Sort(H.Two, H.Cmp);
                                H.Sort();
                            }
                            sum = sum * 5 + H.Use(x6);
                        }
                        C1.Touch();
                        sum = sum * 5 + H.Use(x1);
                    }
                    try
                    {
                        x2 = H.Make(13);
                        try
                        {
                            H.Act();
                        }
                        finally
                        {
                            object x9 = x2;
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        object x10 = null;
                    }
                    catch (E2) when (H.Use(a0) != 53)
                    {
                        try
                        {
                            GC.Collect();
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        C12.Touch();
                        x1 = x1;
                        sum = sum * 5 + H.Use(x3);
                    }
                    sum = sum * 5 + H.Use(x3);
                }
                catch (InvalidOperationException)
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            try
                            {
                                object x11 = H.Func();
                                Pair p12 = H.MakePair(H.Make(78), a0);
                            }
                            catch (E1)
                            {
                                C6.Touch();
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                Pair p13 = H.MakePair(H.Make(sum & 63), a0);
                                GC.Collect();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                                throw;
                            }
                            H.Act();
                            H.Direct();
                        }
                        finally
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        break;
                    }
                    else
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use2(x3, H.Func());
                    }
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func())));
                    throw;
                }
                catch (Exception)
                {
                    GC.Collect();
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x3);
                }
                H.Next();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                Pair p14 = H.MakePair(H.Make(sum & 63), x1);
                H.Sort();
            }
            catch (E2)
            {
                GC.Collect();
                sum = sum * 5 + H.Use(x3);
            }
            H.Next();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                Pair p3 = H.MakePair(H.Func(), a0);
                try
                {
                    a0 = H.Make(32);
                    x1 = H.Pass(x1);
                    H.Act();
                }
                catch (E1)
                {
                    try
                    {
                        try
                        {
                            try
                            {
                                H.Next();
                                GC.WaitForPendingFinalizers();
                            }
                            finally
                            {
                                object x4 = H.Make(42);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Direct();
                            a0 = Array.Find(H.Pairs, H.Find).Item1;
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException) when (H.Use(a0) != 17)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(a0, H.Func());
                        }
                        catch (Exception) when (H.Use(a0) != 54)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        object x5 = H.Make(sum & 63);
                        H.Direct();
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(65) : H.Make(sum & 63)) : H.Pass(H.Make(sum & 63)))));
                        a0 = H.Make(11);
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    catch (Exception)
                    {
                        object x6 = H.Func();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Act();
                    x1 = H.Make(31);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    x1 = x1;
                    p3 = H.MakePair(a0, H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x1);
                }
                Pair p7 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), x1);
                H.Act();
            }
            catch (E2)
            {
                Array.Sort(H.Two, H.Cmp);
                object x8 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
            }
            sum = sum * 5 + H.Use(a0);
            H.Sort();
            sum = sum * 5 + H.Use2(x1, H.Func());
            H.Direct();
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Make(1));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = null;
            if (H.Rnd(3) == 0)
            {
                try
                {
                    try
                    {
                        H.Next();
                        for (int i3 = 0; i3 < 3; i3++)
                        {
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                C7.Touch();
                                H.Sort();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x4 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x1, H.Func());
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(a0, H.Func());
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Direct();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                        }
                        H.Direct();
                    }
                    catch (E1)
                    {
                        x1 = H.Make(40);
                        if (H.Rnd(3) == 0)
                        {
                            Pair p5 = H.MakePair(H.Make(68), x1);
                            try
                            {
                                a0 = H.Make(36);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            finally
                            {
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(85), H.Make(82));
                            }
                            GC.Collect();
                        }
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(99)), H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1)));
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), null);
                    }
                    C14.Touch();
                    a0 = H.Make(sum & 63);
                    H.Direct();
                }
                catch (InvalidOperationException)
                {
                    object x6 = H.Make(sum & 63);
                    Pair p7 = H.MakePair(H.Make(43), a0);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception) when (H.Use(x1) != 19)
                {
                    C2.Touch();
                    a0 = H.Pass(H.Pass(H.Make(60)));
                    sum = sum * 5 + H.Use(x1);
                }
                GC.Collect();
                object x8 = H.Make(41);
                H.Sort();
                continue;
            }
            Pair p9 = H.MakePair(x1, a0);
            object x10 = H.Make(sum & 63);
            object x11 = H.Func();
            object x12 = (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63));
            x1 = H.Make(1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            x1 = a0;
            H.Direct();
            sum = sum * 5 + H.Use(a0);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x2);
            H.Act();
            object x4 = H.Make(35);
            a0 = a0;
            if (H.Rnd(3) == 0)
            {
                H.Next();
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use2(H.Make(39), H.Make(30));
                    a0 = x2;
                    continue;
                }
                try
                {
                    x4 = H.Make(14);
                    C8.Touch();
                }
                finally
                {
                    x1 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                }
            }
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use2(H.Make(47), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F36(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        x1 = H.Make(34);
                    }
                    sum = sum * 5 + H.Use(x2);
                    try
                    {
                        try
                        {
                            object x6 = H.Make(sum & 63);
                            try
                            {
                                object x7 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                                GC.Collect();
                            }
                            catch (Exception) when (H.Use(x6) != 17)
                            {
                                x3 = H.Func();
                                H.Next();
                                sum = sum * 5 + H.Use(x6);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(x2, H.Make(29));
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Act();
                        H.Act();
                    }
                    catch (Exception)
                    {
                        GC.Collect();
                        try
                        {
                            try
                            {
                                object x8 = x2;
                                x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                            }
                            catch (Exception)
                            {
                                Pair p9 = H.MakePair(H.Make(61), a0);
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Func()));
                            }
                            H.Direct();
                        }
                        catch (Exception)
                        {
                            H.Act();
                            C2.Touch();
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x3);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                }
                catch (Exception) when (H.Use(x1) != 30)
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        H.Act();
                    }
                    catch (InvalidOperationException)
                    {
                        Pair p10 = H.MakePair(H.Make(sum & 63), x2);
                        Pair p11 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, p10.A);
                        sum = sum * 5 + H.Use(x3);
                    }
                    catch (Exception)
                    {
                        H.Next();
                        if (H.Rnd(3) == 0)
                        {
                            object x12 = Array.Find(H.Pairs, H.Find).Item1;
                            break;
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    sum = sum * 5 + H.Use(x3);
                }
                H.Direct();
                H.Next();
                a0 = H.Make(sum & 63);
                C8.Touch();
            }
            sum = sum * 5 + H.Use(a0);
            H.Next();
            sum = sum * 5 + H.Use2(H.Make(58), H.Make(sum & 63));
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x1);
            x1 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            try
            {
                object x4 = H.Make(64);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception) when (H.Use(x1) != 17)
            {
                GC.Collect();
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            H.Act();
            try
            {
                if (H.Rnd(3) == 0)
                {
                    x2 = x2;
                    if (H.Rnd(2) == 0)
                    {
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                                C3.Touch();
                                H.Next();
                                return sum;
                            }
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Sort();
                            }
                            finally
                            {
                                Pair p6 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), a0);
                                p6 = H.MakePair(x2, Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                            }
                            H.Sort();
                            GC.WaitForPendingFinalizers();
                        }
                        try
                        {
                            try
                            {
                                H.Next();
                                object x7 = H.Make(86);
                                C4.Touch();
                                H.Next();
                            }
                            catch (E2)
                            {
                                Pair p8 = H.MakePair(H.Func(), x1);
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), a0);
                            }
                            H.Sort();
                            H.Direct();
                        }
                        catch (Exception)
                        {
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                H.Sort();
                                object x10 = H.Make(sum & 63);
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                                a0 = (H.Rnd(2) == 0 ? H.Make(59) : H.Func());
                            }
                            a0 = H.Make(81);
                            sum = sum * 5 + H.Use2(x1, H.Pass(H.Pass(x1)));
                        }
                        break;
                    }
                    else
                    {
                        object x11 = x1;
                        x11 = H.Make(19);
                    }
                }
                GC.Collect();
                sum = sum * 5 + H.Use(x1);
                H.Act();
            }
            catch (E1)
            {
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                sum = sum * 5 + H.Use(x2);
                throw;
            }
            H.Sort();
            H.Direct();
            H.Act();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x1);
            H.Direct();
            try
            {
                sum = sum * 5 + H.Use(a0);
                C14.Touch();
            }
            catch (InvalidOperationException)
            {
                object x4 = (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63));
                for (int i5 = 0; i5 < 3; i5++)
                {
                    x2 = a0;
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        H.Act();
                        sum = sum * 5 + H.Use(x2);
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(74));
                }
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            try
            {
                x2 = x2;
            }
            catch (E2) when (H.Use(x2) != 34)
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        H.Sort();
                    }
                }
                catch (InvalidOperationException)
                {
                    try
                    {
                        x2 = H.Make(56);
                        GC.Collect();
                    }
                    finally
                    {
                        Pair p7 = H.MakePair(H.Make(sum & 63), x2);
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    object x8 = H.Pass(H.Pass(H.Make(sum & 63)));
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                sum = sum * 5 + H.Use(x2);
            }
            H.Next();
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(92) : H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Array.Sort(H.Two, H.Cmp);
            try
            {
                try
                {
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        object x4 = a0;
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            sum = sum * 5 + H.Use(a0);
                            object x6 = x1;
                            object x7 = H.Func();
                            try
                            {
                                GC.Collect();
                                Pair p8 = H.MakePair((H.Rnd(2) == 0 ? x1 : H.Make(sum & 63)), a0);
                                H.Direct();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                Pair p9 = H.MakePair((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? a0 : H.Make(75)) : H.Make(sum & 63)), x7);
                                sum = sum * 5 + H.Use2(x7, H.Make(20));
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                catch (E1) when (H.Use(a0) != 46)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                sum = sum * 5 + H.Use(x1);
            }
            catch (E1)
            {
                Array.Sort(H.Two, H.Cmp);
                H.Next();
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                C13.Touch();
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use2(null, H.Make(9));
            }
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x1);
            try
            {
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    x1 = H.Func();
                    H.Direct();
                }
                catch (E2)
                {
                    H.Direct();
                    H.Direct();
                    sum = sum * 5 + H.Use2(a0, H.Func());
                    throw;
                }
                catch (Exception)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
                H.Next();
            }
            finally
            {
                H.Next();
                object x10 = H.Make(83);
                sum = sum * 5 + H.Use2(a0, H.Pass(null));
            }
            GC.Collect();
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Make(17)), x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    sum = sum * 5 + H.Use(x1);
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        H.Act();
                        x1 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(38)));
                        H.Next();
                    }
                    sum = sum * 5 + H.Use(x1);
                    Pair p5 = H.MakePair(a0, x1);
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            try
                            {
                                object x7 = H.Pass(a0);
                                H.Direct();
                            }
                            finally
                            {
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(p5.A);
                            }
                            H.Next();
                            object x9 = H.Make(42);
                            x1 = H.Make(sum & 63);
                        }
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                        sum = sum * 5 + H.Use(p5.B);
                    }
                    catch (Exception)
                    {
                        object x10 = H.Make(sum & 63);
                        x1 = a0;
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                }
                Array.Sort(H.Two, H.Cmp);
                GC.Collect();
            }
            else
            {
                Pair p11 = H.MakePair(H.Make(sum & 63), a0);
            }
            for (int i12 = 0; i12 < 3; i12++)
            {
                for (int i13 = 0; i13 < 2; i13++)
                {
                    a0 = H.Make(20);
                    Array.Sort(H.Two, H.Cmp);
                    object x14 = H.Make(sum & 63);
                    Pair p15 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                }
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(87)));
            H.Sort();
            H.Sort();
        }
        sum = sum * 5 + H.Use2(H.Make(2), x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(x2, H.Pass(H.Func()));
            C7.Touch();
            Pair p5 = H.MakePair(H.Pass(null), x2);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                H.Next();
                sum = sum * 5 + H.Use(a0);
                if (H.Rnd(2) == 0)
                {
                    Pair p5 = H.MakePair(x1, a0);
                    C9.Touch();
                    C13.Touch();
                    break;
                }
                Array.Sort(H.Two, H.Cmp);
                a0 = x1;
            }
            x2 = (H.Rnd(2) == 0 ? H.Func() : H.Pass(x2));
            H.Direct();
            try
            {
                Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                a0 = (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63));
                H.Next();
            }
            finally
            {
                object x7 = H.Make(5);
                sum = sum * 5 + H.Use2(x1, H.Make(87));
            }
            for (int i8 = 0; i8 < 2; i8++)
            {
                try
                {
                    object x9 = H.Func();
                    for (int i10 = 0; i10 < 2; i10++)
                    {
                        try
                        {
                            try
                            {
                                H.Act();
                                H.Act();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(H.Make(17), H.Pass(H.Func()));
                                a0 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use2(H.Make(75), H.Make(sum & 63));
                            }
                            x1 = Array.Find(H.Pairs, H.Find).Item1;
                            sum = sum * 5 + H.Use(a0);
                            H.Next();
                        }
                        catch (Exception)
                        {
                            Pair p11 = H.MakePair(H.Make(sum & 63), x9);
                            try
                            {
                                p11 = H.MakePair(a0, H.Make(99));
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use2(x9, H.Func());
                        }
                        GC.Collect();
                        sum = sum * 5 + H.Use(a0);
                        Array.Sort(H.Two, H.Cmp);
                        C0.Touch();
                        a0 = H.Make(48);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    object x12 = H.Make(62);
                    sum = sum * 5 + H.Use2(x2, x1);
                }
                catch (Exception) when (H.Use(x2) != 37)
                {
                    H.Sort();
                    sum = sum * 5 + H.Use2(a0, a0);
                }
                C9.Touch();
                a0 = Array.Find(H.Pairs, H.Find).Item1;
                Pair p13 = H.MakePair(x2, x2);
            }
            object x14 = H.Pass(null);
            object x15 = H.Make(22);
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(12)), H.Make(50));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Act();
            for (int i4 = 0; i4 < 3; i4++)
            {
                object x5 = H.Make(71);
                try
                {
                    GC.Collect();
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(H.Make(13), H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1)));
                                GC.Collect();
                            }
                            catch (E1)
                            {
                                object x7 = x5;
                                sum = sum * 5 + H.Use2(x1, H.Func());
                            }
                            GC.Collect();
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Sort();
                            }
                            finally
                            {
                                H.Direct();
                                Pair p8 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            Pair p9 = H.MakePair(H.Make(51), a0);
                            break;
                        }
                        else
                        {
                            if (H.Rnd(2) == 0)
                            {
                                a0 = Array.Find(H.Pairs, H.Find).Item1;
                                Array.Sort(H.Two, H.Cmp);
                                continue;
                            }
                            GC.Collect();
                        }
                        if (H.Rnd(2) == 0)
                        {
                            GC.WaitForPendingFinalizers();
                            object x10 = H.Make(78);
                            sum = sum * 5 + H.Use(x10);
                        }
                        else
                        {
                            x1 = H.Make(35);
                        }
                    }
                    try
                    {
                        Pair p11 = H.MakePair(H.Pass(H.Pass(x2)), a0);
                        object x12 = (H.Rnd(2) == 0 ? H.Make(4) : H.Pass(H.Make(sum & 63)));
                        for (int i13 = 0; i13 < 3; i13++)
                        {
                            x5 = H.Make(44);
                            x5 = x2;
                            C9.Touch();
                            sum = sum * 5 + H.Use(x5);
                            x12 = H.Make(49);
                        }
                    }
                    catch (E2)
                    {
                        C6.Touch();
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(16));
                        sum = sum * 5 + H.Use(x5);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException) when (H.Use(a0) != 25)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(H.Func(), H.Func());
                }
                H.Direct();
                H.Act();
            }
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, (H.Rnd(2) == 0 ? x2 : H.Make(sum & 63)));
            object x14 = H.Pass(H.Pass(H.Make(sum & 63)));
            sum = sum * 5 + H.Use(a0);
            Pair p15 = H.MakePair(a0, a0);
        }
        sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x1);
            H.Next();
            H.Direct();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63)));
            object x3 = H.Make(sum & 63);
            for (int i4 = 0; i4 < 3; i4++)
            {
                try
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(30));
                            if (H.Rnd(3) == 0)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                        }
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            x1 = x1;
                        }
                        else
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            H.Sort();
                        }
                        H.Next();
                        sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x3);
                    C1.Touch();
                }
                catch (Exception) when (H.Use(a0) != 15)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                H.Sort();
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            x3 = H.Make(sum & 63);
                            try
                            {
                                a0 = (H.Rnd(2) == 0 ? H.Make(48) : H.Make(sum & 63));
                                x1 = H.Make(sum & 63);
                                object x6 = H.Func();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(65));
                            }
                            catch (Exception)
                            {
                                x3 = H.Make(40);
                                sum = sum * 5 + H.Use2(x1, H.Func());
                            }
                            H.Sort();
                            try
                            {
                                object x7 = H.Make(50);
                                GC.Collect();
                                GC.WaitForPendingFinalizers();
                            }
                            catch (E1)
                            {
                                a0 = H.Make(67);
                                x3 = (H.Rnd(2) == 0 ? H.Pass(H.Make(6)) : H.Make(56));
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Sort();
                            GC.WaitForPendingFinalizers();
                            x3 = H.Make(43);
                        }
                        Pair p8 = H.MakePair(H.Make(35), a0);
                        GC.Collect();
                    }
                    catch (E1)
                    {
                        object x9 = H.Func();
                        sum = sum * 5 + H.Use2(a0, H.Func());
                    }
                    C2.Touch();
                    sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(53)));
                    continue;
                }
                else
                {
                    H.Direct();
                }
                object x10 = H.Make(43);
                object x11 = H.Make(sum & 63);
            }
            H.Direct();
            object x12 = H.Make(95);
            H.Direct();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(x1, x1);
            x1 = H.Make(96);
            Array.Sort(H.Two, H.Cmp);
            x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Pass(H.Make(sum & 63))));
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
            object x4 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
            sum = sum * 5 + H.Use2(x4, H.Pass(H.Pass(H.Make(50))));
            object x5 = Array.Find(H.Pairs, H.Find).Item1;
            for (int i6 = 0; i6 < 2; i6++)
            {
                object x7 = H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass(H.Make(97))));
                for (int i8 = 0; i8 < 3; i8++)
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            H.Act();
                            continue;
                        }
                        else
                        {
                            sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(16) : H.Func())), H.Make(98));
                        }
                    }
                    catch (Exception) when (H.Use(a0) != 42)
                    {
                        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(x4, H.Make(9));
                    }
                    H.Direct();
                    GC.Collect();
                    try
                    {
                        try
                        {
                            object x9 = null;
                        }
                        catch (InvalidOperationException)
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Act();
                        object x10 = (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(sum & 63)));
                        H.Next();
                    }
                    catch (E2) when (H.Use(a0) != 28)
                    {
                        try
                        {
                            Pair p11 = H.MakePair(x7, x1);
                            try
                            {
                                object x12 = H.Func();
                                GC.Collect();
                                sum = sum * 5 + H.Use(x5);
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 42)
                            {
                                GC.Collect();
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Make(22) : H.Pass(H.Pass(H.Make(sum & 63)))));
                                throw;
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x4);
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        catch (Exception)
                        {
                            GC.WaitForPendingFinalizers();
                            H.Sort();
                            sum = sum * 5 + H.Use(x2);
                        }
                        C12.Touch();
                        x1 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : x2) : H.Make(97));
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        object x13 = H.Make(40);
                        object x14 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x5);
                        throw;
                    }
                    C11.Touch();
                }
                Pair p15 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
            }
            sum = sum * 5 + H.Use2(H.Make(41), H.Pass(H.Make(sum & 63)));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Func()));
            try
            {
                try
                {
                    try
                    {
                        H.Next();
                    }
                    catch (E2)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(5));
                            if (H.Rnd(3) == 0)
                            {
                                object x5 = H.Make(sum & 63);
                                break;
                            }
                            H.Direct();
                        }
                        catch (E1)
                        {
                            Pair p6 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                            H.Direct();
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        Pair p7 = H.MakePair(x4, a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Direct();
                    H.Sort();
                    H.Direct();
                }
                finally
                {
                    try
                    {
                        object x8 = (H.Rnd(2) == 0 ? H.Make(97) : H.Func());
                        C0.Touch();
                    }
                    catch (E1) when (H.Use(x4) != 20)
                    {
                        sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(62));
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Act();
                    sum = sum * 5 + H.Use(x4);
                }
            }
            catch (Exception)
            {
                x1 = H.Pass(H.Make(93));
                sum = sum * 5 + H.Use(x4);
            }
            object x9 = x4;
            GC.Collect();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = H.Func();
            try
            {
                if (H.Rnd(3) == 0)
                {
                    Pair p3 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), x1);
                }
                try
                {
                    try
                    {
                        H.Next();
                        for (int i4 = 0; i4 < 3; i4++)
                        {
                            try
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                                Pair p5 = H.MakePair(a0, x1);
                                H.Act();
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 11)
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(x1, H.Make(3));
                                sum = sum * 5 + H.Use2(x1, a0);
                            }
                            catch (Exception)
                            {
                                a0 = H.Make(76);
                                sum = sum * 5 + H.Use(a0);
                            }
                            x1 = H.Func();
                            a0 = x1;
                        }
                        C11.Touch();
                    }
                    finally
                    {
                        Pair p6 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                    a0 = H.Make(31);
                    object x7 = H.Func();
                    H.Direct();
                }
                catch (InvalidOperationException)
                {
                    object x8 = a0;
                    Pair p9 = H.MakePair(H.Make(sum & 63), a0);
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                H.Sort();
                H.Act();
                C9.Touch();
            }
            catch (Exception)
            {
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
            }
            GC.Collect();
            Array.Sort(H.Two, H.Cmp);
            object x10 = H.Make(57);
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(H.Func()));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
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
                        x1 = x1;
                        x1 = H.Pass((H.Rnd(2) == 0 ? H.Make(76) : H.Make(13)));
                        H.Act();
                    }
                    catch (InvalidOperationException) when (H.Use(x1) != 34)
                    {
                        object x4 = (H.Rnd(2) == 0 ? H.Pass(a0) : H.Make(sum & 63));
                        Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                        sum = sum * 5 + H.Use2(a0, a0);
                    }
                    try
                    {
                        try
                        {
                            object x6 = H.Pass(H.Make(77));
                            a0 = H.Func();
                        }
                        catch (Exception)
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                object x8 = x1;
                                x1 = H.Make(92);
                                sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(H.Make(17))));
                                a0 = (H.Rnd(2) == 0 ? H.Make(37) : x8);
                                object x9 = H.Make(sum & 63);
                            }
                            if (H.Rnd(2) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                x1 = H.Pass(H.Make(49));
                                H.Next();
                                continue;
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    try
                    {
                        Pair p10 = H.MakePair(H.Make(sum & 63), a0);
                        H.Direct();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                    }
                    H.Direct();
                    try
                    {
                        Pair p11 = H.MakePair(H.Make(sum & 63), x1);
                        H.Direct();
                    }
                    catch (E2)
                    {
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(sum & 63));
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.WaitForPendingFinalizers();
                    Array.Sort(H.Two, H.Cmp);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Direct();
            }
            catch (InvalidOperationException) when (H.Use(x1) != 54)
            {
                object x12 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use2(H.Make(51), H.Pass(H.Pass(H.Func())));
            }
            H.Next();
            Pair p13 = H.MakePair(H.Make(sum & 63), a0);
            object x14 = Array.Find(H.Pairs, H.Find).Item1;
            x1 = H.Pass(H.Pass(H.Make(44)));
            a0 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = x1;
            GC.Collect();
            GC.WaitForPendingFinalizers();
            try
            {
                Pair p3 = H.MakePair(H.Pass(H.Func()), a0);
                object x4 = H.Func();
                GC.WaitForPendingFinalizers();
                H.Sort();
            }
            finally
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            object x5 = H.Func();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            try
            {
                object x5 = H.Make(sum & 63);
                if (H.Rnd(3) == 0)
                {
                    H.Direct();
                }
                H.Next();
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Pass(H.Make(sum & 63)));
                throw;
            }
            catch (Exception) when (H.Use(a0) != 30)
            {
                GC.Collect();
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                    C5.Touch();
                    return sum;
                }
                else
                {
                    a0 = H.Make(30);
                }
                sum = sum * 5 + H.Use(x2);
            }
            if (H.Rnd(2) == 0)
            {
                try
                {
                    x1 = (H.Rnd(2) == 0 ? H.Func() : Array.Find(H.Pairs, H.Find).Item1);
                }
                finally
                {
                    GC.Collect();
                    H.Act();
                    sum = sum * 5 + H.Use(x3);
                }
                H.Next();
                break;
            }
            C11.Touch();
            sum = sum * 5 + H.Use(x2);
            Pair p6 = H.MakePair(H.Make(sum & 63), x3);
            sum = sum * 5 + H.Use2(x1, H.Pass(x1));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(sum & 63);
            Pair p5 = H.MakePair(H.Make(sum & 63), x1);
            x4 = H.Pass(H.Make(sum & 63));
            sum = sum * 5 + H.Use(a0);
            object x6 = H.Func();
            sum = sum * 5 + H.Use2(x6, H.Make(29));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
            catch (E1) when (H.Use(x1) != 24)
            {
                H.Next();
                sum = sum * 5 + H.Use(x1);
            }
            H.Sort();
            object x4 = H.Make(sum & 63);
            try
            {
                sum = sum * 5 + H.Use(x2);
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                try
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                }
                catch (E2)
                {
                    a0 = x2;
                    sum = sum * 5 + H.Use2(null, H.Make(sum & 63));
                }
                catch (Exception)
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Pass(H.Make(42)) : x4));
                                sum = sum * 5 + H.Use(x4);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (E2)
                            {
                                object x7 = x1;
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                throw;
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(88)), x2);
                                sum = sum * 5 + H.Use(x4);
                            }
                            C10.Touch();
                            C12.Touch();
                            sum = sum * 5 + H.Use(x1);
                            x1 = H.Make(sum & 63);
                        }
                    }
                    catch (E1)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use2(null, (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass((H.Rnd(2) == 0 ? H.Make(98) : H.Make(16)))));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                x2 = null;
                sum = sum * 5 + H.Use(x1);
            }
            H.Sort();
            H.Next();
            a0 = Array.Find(H.Pairs, H.Find).Item1;
            object x8 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(22));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x2);
            }
            try
            {
                sum = sum * 5 + H.Use(x2);
                for (int i5 = 0; i5 < 3; i5++)
                {
                    x2 = x1;
                    H.Next();
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x2);
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(a0, x1);
                            H.Direct();
                            C10.Touch();
                        }
                        catch (Exception)
                        {
                            a0 = H.Make(57);
                            H.Next();
                            sum = sum * 5 + H.Use(x2);
                        }
                        C12.Touch();
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            object x7 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(x1);
                        }
                    }
                    catch (E2)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x2);
                        throw;
                    }
                }
            }
            catch (InvalidOperationException)
            {
                object x8 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
            }
            H.Act();
            x1 = H.Make(sum & 63);
            H.Direct();
            x2 = x1;
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use2(x1, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            for (int i4 = 0; i4 < 3; i4++)
            {
                try
                {
                    object x5 = x2;
                    GC.Collect();
                }
                catch (E2)
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(45) : H.Pass(H.Make(11))), a0);
                        throw;
                    }
                    H.Direct();
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        try
                        {
                            try
                            {
                                x2 = H.Make(sum & 63);
                                H.Next();
                            }
                            catch (E2) when (H.Use(x1) != 52)
                            {
                                Pair p7 = H.MakePair(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                object x8 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? H.Make(80) : H.Make(sum & 63))) : (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)) : (H.Rnd(2) == 0 ? H.Make(19) : H.Make(sum & 63))));
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? a0 : H.Make(27)), H.Make(sum & 63));
                                throw;
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        catch (Exception)
                        {
                            x1 = H.Make(77);
                            H.Direct();
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.WaitForPendingFinalizers();
                    }
                    sum = sum * 5 + H.Use2(x2, H.Func());
                }
                catch (Exception)
                {
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                Pair p9 = H.MakePair(x2, a0);
                Pair p10 = H.MakePair(H.Make(0), p9.B);
            }
            Array.Sort(H.Two, H.Cmp);
            a0 = a0;
            x1 = a0;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(H.Func(), a0);
            H.Act();
            sum = sum * 5 + H.Use(x2);
            GC.WaitForPendingFinalizers();
            Pair p6 = H.MakePair(H.Func(), x2);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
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
                    object x5 = H.Make(55);
                    H.Next();
                }
                catch (E1) when (H.Use(x2) != 11)
                {
                    a0 = H.Make(31);
                    sum = sum * 5 + H.Use2(a0, x3);
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
                x3 = (H.Rnd(2) == 0 ? a0 : H.Make(36));
            }
            catch (E1)
            {
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x3);
                throw;
            }
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            Pair p6 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
            object x7 = H.Make(22);
            try
            {
                sum = sum * 5 + H.Use(x2);
                H.Direct();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1)
            {
                try
                {
                    sum = sum * 5 + H.Use2(x7, H.Pass(H.Make(88)));
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    object x8 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(null, H.Make(sum & 63));
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)), H.Make(sum & 63));
            }
            H.Direct();
            sum = sum * 5 + H.Use2(H.Make(45), H.Make(91));
            a0 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(H.Make(30), Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                H.Next();
                x2 = null;
                C13.Touch();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                object x4 = (H.Rnd(2) == 0 ? H.Func() : x2);
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
            object x5 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : x2);
            H.Next();
            a0 = H.Make(49);
            Pair p6 = H.MakePair(H.Make(77), x5);
            GC.Collect();
        }
        sum = sum * 5 + H.Use2(H.Make(44), H.Make(sum & 63));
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
