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
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.WaitForPendingFinalizers();
                            for (int i3 = 0; i3 < 3; i3++)
                            {
                                Pair p4 = H.MakePair((H.Rnd(2) == 0 ? H.Make(96) : H.Pass(x1)), x1);
                                sum = sum * 5 + H.Use2(H.Make(58), H.Make(92));
                                sum = sum * 5 + H.Use(a0);
                                GC.Collect();
                            }
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                x1 = H.Make(26);
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                                a0 = H.Pass((H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)));
                                H.Sort();
                            }
                            break;
                        }
                        else
                        {
                            a0 = H.Make(sum & 63);
                            object x6 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(a0));
                        }
                        H.Direct();
                        return sum;
                    }
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use2(x1, H.Func());
                    H.Act();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception) when (H.Use(a0) != 35)
                {
                    sum = sum * 5 + H.Use(x1);
                    x1 = H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
                H.Sort();
                H.Direct();
                H.Direct();
            }
            catch (E2)
            {
                x1 = H.Make(sum & 63);
                object x7 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            H.Direct();
            x1 = x1;
            a0 = H.Pass(H.Make(sum & 63));
            sum = sum * 5 + H.Use(a0);
            H.Act();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(x1, H.Make(87));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                try
                {
                    H.Direct();
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    x1 = H.Make(15);
                    a0 = H.Pass(H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(x1, H.Func());
                }
                Array.Sort(H.Two, H.Cmp);
                C4.Touch();
            }
            catch (Exception)
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    if (H.Rnd(2) == 0)
                    {
                        for (int i3 = 0; i3 < 2; i3++)
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                            try
                            {
                                object x4 = Array.Find(H.Pairs, H.Find).Item1;
                                GC.WaitForPendingFinalizers();
                                a0 = x4;
                            }
                            catch (Exception)
                            {
                                a0 = x1;
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x1, H.Make(3));
                            }
                            H.Act();
                        }
                        H.Act();
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                    }
                    H.Act();
                }
                finally
                {
                    x1 = H.Pass(H.Func());
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
            }
            H.Next();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(a0);
            Pair p5 = H.MakePair((H.Rnd(2) == 0 ? a0 : H.Func()), x1);
            p5 = H.MakePair(p5.B, H.Make(96));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                object x3 = x1;
                GC.WaitForPendingFinalizers();
            }
            catch (Exception)
            {
                if (H.Rnd(3) == 0)
                {
                    GC.WaitForPendingFinalizers();
                    object x4 = H.Func();
                    sum = sum * 5 + H.Use2(x4, H.Pass(x4));
                }
                try
                {
                    object x5 = H.Make(sum & 63);
                    H.Next();
                    x5 = H.Func();
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    sum = sum * 5 + H.Use(x1);
                    H.Direct();
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                }
                H.Direct();
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            try
            {
                try
                {
                    H.Act();
                    x1 = H.Func();
                    H.Sort();
                }
                finally
                {
                    sum = sum * 5 + H.Use2(x1, H.Make(22));
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Next();
                H.Next();
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x1);
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            sum = sum * 5 + H.Use(a0);
            H.Next();
            object x6 = H.Make(sum & 63);
            x6 = H.Func();
            Pair p7 = H.MakePair(H.Func(), x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                sum = sum * 5 + H.Use(x3);
                try
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x2);
                    x2 = H.Make(sum & 63);
                    H.Sort();
                }
                catch (InvalidOperationException)
                {
                    try
                    {
                        GC.Collect();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1)
                    {
                        try
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use(x1);
                            x1 = H.Func();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                H.Act();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(38));
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (E1)
                            {
                                H.Direct();
                                H.Act();
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x5 = H.Func();
                                sum = sum * 5 + H.Use2(H.Func(), x1);
                            }
                            H.Act();
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                H.Direct();
                            }
                            finally
                            {
                                object x6 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Act();
                            sum = sum * 5 + H.Use(x2);
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception) when (H.Use(x3) != 57)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                object x8 = H.Make(80);
                                x8 = H.Pass(x2);
                                Array.Sort(H.Two, H.Cmp);
                                H.Next();
                            }
                            H.Next();
                        }
                        catch (E1)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(x1, H.Make(20));
                            sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? H.Pass(x1) : H.Make(sum & 63)));
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(x1, H.Pass(x1));
                            object x9 = H.Pass(H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(H.Make(60), H.Make(sum & 63));
                            throw;
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x3);
                        sum = sum * 5 + H.Use2(x2, H.Make(65));
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                H.Act();
                object x10 = H.Make(77);
                sum = sum * 5 + H.Use(x2);
            }
            sum = sum * 5 + H.Use2(H.Make(43), H.Func());
            object x11 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
            H.Next();
            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Next();
            if (H.Rnd(2) == 0)
            {
                try
                {
                    object x3 = x1;
                    C2.Touch();
                }
                catch (Exception)
                {
                    try
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x4 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                            }
                            finally
                            {
                                a0 = H.Make(sum & 63);
                                GC.Collect();
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.Collect();
                            if (H.Rnd(2) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            H.Sort();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(x1);
                            x1 = H.Pass(x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        Pair p5 = H.MakePair((H.Rnd(2) == 0 ? H.Make(57) : H.Pass(H.Pass(H.Make(33)))), x1);
                        H.Act();
                    }
                    catch (InvalidOperationException)
                    {
                        H.Direct();
                        a0 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use2(a0, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Act();
                object x6 = H.Make(sum & 63);
                try
                {
                    Pair p7 = H.MakePair(H.Pass(H.Make(42)), x1);
                    H.Act();
                    H.Direct();
                    GC.Collect();
                }
                catch (E2)
                {
                    try
                    {
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            H.Direct();
                            try
                            {
                                H.Next();
                                H.Act();
                                sum = sum * 5 + H.Use2(x6, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            catch (E2)
                            {
                                object x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x6, H.Func());
                                throw;
                            }
                            x6 = H.Make(sum & 63);
                        }
                        object x10 = x1;
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                    }
                    catch (E1)
                    {
                        a0 = a0;
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(a0) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func())), H.Make(sum & 63));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x6);
                }
                catch (Exception)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x6);
                    sum = sum * 5 + H.Use(x6);
                }
                H.Act();
            }
            a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
            Pair p11 = H.MakePair(H.Func(), x1);
            H.Act();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(x1, H.Make(63));
            try
            {
                if (H.Rnd(2) == 0)
                {
                    if (H.Rnd(3) == 0)
                    {
                        C3.Touch();
                    }
                    break;
                }
                else
                {
                    H.Direct();
                }
                H.Direct();
            }
            catch (Exception)
            {
                Pair p3 = H.MakePair(H.Make(sum & 63), x1);
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
            }
            if (H.Rnd(3) == 0)
            {
                object x4 = H.Make(sum & 63);
                try
                {
                    x1 = H.Func();
                }
                catch (E2)
                {
                    H.Sort();
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        try
                        {
                            x4 = x4;
                            a0 = x1;
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            H.Act();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Next();
                        H.Next();
                    }
                    catch (E1) when (H.Use(x1) != 16)
                    {
                        C14.Touch();
                        sum = sum * 5 + H.Use2(H.Make(29), a0);
                        throw;
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(41));
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x1);
                    object x5 = H.Pass(H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                    throw;
                }
                H.Sort();
            }
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = Array.Find(H.Pairs, H.Find).Item1;
            a0 = H.Make(sum & 63);
            try
            {
                GC.WaitForPendingFinalizers();
                H.Next();
                H.Next();
            }
            finally
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        GC.Collect();
                        H.Act();
                    }
                    catch (E2)
                    {
                        try
                        {
                            a0 = H.Make(sum & 63);
                            Pair p3 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                            try
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            H.Next();
                            H.Act();
                        }
                        catch (Exception) when (H.Use(x1) != 10)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                    object x4 = H.Make(14);
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use2(a0, H.Func());
            }
            H.Act();
            sum = sum * 5 + H.Use(a0);
            H.Direct();
            H.Next();
        }
        sum = sum * 5 + H.Use2(a0, H.Pass((H.Rnd(2) == 0 ? H.Func() : a0)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                try
                {
                    try
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                    }
                    finally
                    {
                        x3 = H.Pass(H.Make(7));
                        object x6 = x1;
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                    }
                    try
                    {
                        sum = sum * 5 + H.Use2(x1, H.Func());
                        try
                        {
                            try
                            {
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(H.Make(91), x1);
                            }
                            H.Next();
                            GC.Collect();
                        }
                        finally
                        {
                            x2 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(x1, null);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Sort();
                    }
                    catch (E1)
                    {
                        try
                        {
                            H.Act();
                            H.Direct();
                        }
                        catch (E1) when (H.Use(a0) != 41)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(x2);
                                return sum;
                            }
                            Pair p7 = H.MakePair(a0, x3);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        H.Act();
                        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                        sum = sum * 5 + H.Use(x3);
                    }
                    C0.Touch();
                    H.Next();
                }
                catch (E2)
                {
                    H.Next();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(86));
                }
                H.Next();
                x2 = H.Make(41);
                sum = sum * 5 + H.Use(x1);
            }
            object x8 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : x2), H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(86))));
            H.Direct();
            H.Next();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(sum & 63);
            x1 = H.Make(sum & 63);
            for (int i6 = 0; i6 < 3; i6++)
            {
                H.Next();
                x3 = H.Pass(H.Make(17));
                Pair p7 = H.MakePair(H.Make(4), x2);
                object x8 = x5;
                if (H.Rnd(3) == 0)
                {
                    H.Direct();
                    if (H.Rnd(2) == 0)
                    {
                        GC.Collect();
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                x2 = (H.Rnd(2) == 0 ? H.Make(73) : H.Make(sum & 63));
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(a0, x2);
                            }
                            H.Next();
                        }
                        catch (E2)
                        {
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                x1 = p7.B;
                                x1 = x2;
                                p7 = H.MakePair(x3, H.Pass(H.Pass(H.Make(99))));
                                sum = sum * 5 + H.Use2(x5, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(sum & 63));
                        }
                        catch (Exception) when (H.Use(x8) != 48)
                        {
                            object x10 = a0;
                            H.Direct();
                            sum = sum * 5 + H.Use(x2);
                        }
                        GC.Collect();
                    }
                }
                else
                {
                    try
                    {
                        H.Direct();
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        Pair p11 = H.MakePair(H.Make(sum & 63), x8);
                        sum = sum * 5 + H.Use2(p7.B, (H.Rnd(2) == 0 ? H.Make(45) : H.Make(sum & 63)));
                    }
                    catch (Exception)
                    {
                        C0.Touch();
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(H.Make(52), H.Make(87));
                    }
                    H.Act();
                }
            }
            sum = sum * 5 + H.Use(x5);
            H.Next();
            object x12 = x5;
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            if (H.Rnd(2) == 0)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(x3, x1);
                        try
                        {
                            x1 = H.Pass(H.Make(6));
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            object x6 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        H.Act();
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            try
                            {
                                x1 = null;
                                sum = sum * 5 + H.Use(x3);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                Pair p8 = H.MakePair(x3, x3);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                object x9 = x2;
                                sum = sum * 5 + H.Use2(x2, H.Make(78));
                            }
                            GC.WaitForPendingFinalizers();
                            object x10 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(19)) : H.Pass(H.Func()));
                            try
                            {
                                a0 = H.Func();
                                C3.Touch();
                            }
                            finally
                            {
                                C9.Touch();
                                sum = sum * 5 + H.Use(x2);
                            }
                        }
                        H.Act();
                    }
                    catch (E2)
                    {
                        for (int i11 = 0; i11 < 2; i11++)
                        {
                            try
                            {
                                x3 = H.Make(36);
                                GC.WaitForPendingFinalizers();
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                Pair p12 = H.MakePair(H.Func(), x1);
                                sum = sum * 5 + H.Use2(H.Pass(x2), H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use(a0);
                            object x13 = H.Func();
                            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                            x13 = H.Func();
                        }
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Next();
                    object x14 = a0;
                    x14 = H.Pass(H.Pass(H.Func()));
                    sum = sum * 5 + H.Use(a0);
                }
            }
            object x15 = x1;
            H.Direct();
            H.Next();
            sum = sum * 5 + H.Use(a0);
            GC.Collect();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(sum & 63);
            C7.Touch();
            object x6 = (H.Rnd(2) == 0 ? H.Func() : x2);
            for (int i7 = 0; i7 < 3; i7++)
            {
                sum = sum * 5 + H.Use2(x3, H.Make(34));
                H.Act();
                sum = sum * 5 + H.Use(x1);
                object x8 = (H.Rnd(2) == 0 ? H.Make(72) : H.Make(sum & 63));
            }
        }
        sum = sum * 5 + H.Use2(x2, H.Pass(x2));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    sum = sum * 5 + H.Use2(H.Func(), H.Make(59));
                }
                catch (Exception)
                {
                    Pair p4 = H.MakePair(H.Pass(H.Make(71)), a0);
                    x1 = null;
                    sum = sum * 5 + H.Use(x1);
                }
                GC.Collect();
                object x5 = H.Make(71);
            }
            sum = sum * 5 + H.Use(x1);
            object x6 = H.Func();
            sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
            Pair p7 = H.MakePair(H.Func(), x6);
            GC.Collect();
            try
            {
                x1 = p7.A;
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                GC.Collect();
                for (int i8 = 0; i8 < 2; i8++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        for (int i9 = 0; i9 < 3; i9++)
                        {
                            sum = sum * 5 + H.Use(x6);
                            object x10 = Array.Find(H.Pairs, H.Find).Item1;
                        }
                    }
                    H.Direct();
                }
                sum = sum * 5 + H.Use2(H.Make(1), (H.Rnd(2) == 0 ? x6 : H.Make(81)));
            }
            H.Act();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            GC.Collect();
            x2 = x1;
            try
            {
                H.Next();
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(x2, null);
                        H.Act();
                    }
                    else
                    {
                        a0 = H.Pass(H.Pass(H.Make(sum & 63)));
                        try
                        {
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Func()));
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                Pair p4 = H.MakePair((H.Rnd(2) == 0 ? x1 : H.Pass((H.Rnd(2) == 0 ? H.Make(25) : H.Make(sum & 63)))), x2);
                                object x5 = H.Make(sum & 63);
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            C13.Touch();
                        }
                        catch (E1)
                        {
                            object x6 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    H.Direct();
                }
                finally
                {
                    x1 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(76) : H.Pass(H.Make(sum & 63))) : H.Make(27));
                    sum = sum * 5 + H.Use(x1);
                }
            }
            catch (E1)
            {
                object x7 = x2;
                Pair p8 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            C3.Touch();
            x1 = H.Make(99);
            sum = sum * 5 + H.Use(a0);
            x1 = H.Pass(H.Make(1));
            x1 = H.Pass(H.Pass(H.Pass(H.Make(72))));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                H.Next();
                for (int i3 = 0; i3 < 2; i3++)
                {
                    try
                    {
                        object x4 = H.Func();
                        H.Sort();
                        object x5 = H.Make(20);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                H.Sort();
                                Array.Sort(H.Two, H.Cmp);
                                x1 = H.Pass(H.Make(31));
                                H.Direct();
                            }
                            catch (InvalidOperationException)
                            {
                                object x6 = a0;
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                a0 = H.Make(41);
                                Pair p7 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            sum = sum * 5 + H.Use2(H.Make(67), x1);
                        }
                        try
                        {
                            object x8 = H.Func();
                            C0.Touch();
                        }
                        catch (E2)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Make(59), (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(31))));
                            throw;
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.WaitForPendingFinalizers();
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            GC.Collect();
                            Pair p9 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1), a0);
                        }
                        catch (Exception) when (H.Use(a0) != 49)
                        {
                            sum = sum * 5 + H.Use2(x1, H.Func());
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Sort();
                        continue;
                    }
                    Pair p10 = H.MakePair(H.Make(0), x1);
                    object x11 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63)));
                }
                H.Direct();
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : Array.Find(H.Pairs, H.Find).Item1), H.Make(37));
                object x12 = H.Func();
                sum = sum * 5 + H.Use(a0);
            }
            H.Sort();
            a0 = H.Func();
            sum = sum * 5 + H.Use2(H.Make(67), H.Pass(H.Func()));
            object x13 = Array.Find(H.Pairs, H.Find).Item1;
            object x14 = H.Make(60);
            H.Direct();
            C9.Touch();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
            try
            {
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    a0 = H.Make(94);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException) when (H.Use(p3.B) != 56)
                {
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x5 = H.Pass(H.Make(sum & 63));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(p3.A, H.Pass(H.Make(24)));
                                x1 = H.Make(sum & 63);
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                object x6 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception) when (H.Use(x1) != 38)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(a0, p3.A);
                            }
                            H.Act();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        object x7 = H.Make(sum & 63);
                        H.Next();
                        a0 = H.Make(sum & 63);
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception) when (H.Use(a0) != 48)
                {
                    sum = sum * 5 + H.Use2(a0, a0);
                    C6.Touch();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(90));
                }
                H.Next();
                p3 = H.MakePair(a0, H.Make(sum & 63));
                for (int i8 = 0; i8 < 2; i8++)
                {
                    object x9 = x1;
                    H.Next();
                    x9 = a0;
                }
            }
            finally
            {
                sum = sum * 5 + H.Use2(x1, H.Make(62));
                sum = sum * 5 + H.Use2(p3.A, H.Make(15));
            }
            a0 = H.Make(sum & 63);
            p3 = H.MakePair(a0, H.Make(sum & 63));
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Make(41);
            x1 = H.Pass(H.Pass(H.Make(12)));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
                C9.Touch();
            }
            finally
            {
                try
                {
                    object x3 = Array.Find(H.Pairs, H.Find).Item1;
                    H.Direct();
                    GC.Collect();
                }
                catch (InvalidOperationException)
                {
                    try
                    {
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Direct();
                                Pair p5 = H.MakePair(H.Func(), x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            else
                            {
                                object x6 = a0;
                                H.Next();
                            }
                            sum = sum * 5 + H.Use(a0);
                            Pair p7 = H.MakePair(a0, x1);
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                Pair p9 = H.MakePair(x1, p7.A);
                                p7 = H.MakePair(p7.B, x1);
                            }
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x1);
                                x1 = H.Make(sum & 63);
                            }
                        }
                        x1 = H.Make(1);
                        H.Direct();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x1);
                        x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Func()));
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(27));
                    }
                    C7.Touch();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(x1, H.Make(0));
            }
            sum = sum * 5 + H.Use(x1);
            a0 = H.Func();
            x1 = H.Pass((H.Rnd(2) == 0 ? a0 : H.Func()));
            object x10 = H.Make(sum & 63);
            x10 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(null, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x2);
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use2(x2, null);
                    Pair p5 = H.MakePair(H.Make(sum & 63), a0);
                    p5 = H.MakePair(p5.A, H.Make(sum & 63));
                    break;
                }
            }
            try
            {
                H.Next();
                sum = sum * 5 + H.Use(x3);
                for (int i6 = 0; i6 < 3; i6++)
                {
                    H.Next();
                    H.Sort();
                    x1 = H.Pass(H.Pass(H.Make(sum & 63)));
                    H.Direct();
                }
            }
            catch (E1)
            {
                Array.Sort(H.Two, H.Cmp);
                try
                {
                    try
                    {
                        try
                        {
                            a0 = H.Make(54);
                            sum = sum * 5 + H.Use(x3);
                            Pair p7 = H.MakePair(H.Func(), x1);
                            H.Direct();
                        }
                        catch (InvalidOperationException)
                        {
                            GC.WaitForPendingFinalizers();
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(9));
                                object x8 = H.Make(sum & 63);
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                Pair p9 = H.MakePair(x2, x2);
                                sum = sum * 5 + H.Use(x3);
                                throw;
                            }
                            sum = sum * 5 + H.Use2(H.Pass(a0), H.Make(98));
                        }
                        H.Direct();
                        object x10 = x2;
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException) when (H.Use(a0) != 38)
                    {
                        x1 = x2;
                        sum = sum * 5 + H.Use(x3);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2)
                {
                    if (H.Rnd(2) == 0)
                    {
                        x2 = H.Func();
                        sum = sum * 5 + H.Use(x1);
                        Array.Sort(H.Two, H.Cmp);
                        break;
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(a0);
                }
                GC.Collect();
                sum = sum * 5 + H.Use(a0);
            }
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use2(H.Make(52), H.Make(81));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            H.Act();
                            return sum;
                        }
                    }
                    catch (InvalidOperationException) when (H.Use(a0) != 3)
                    {
                        object x6 = H.Make(sum & 63);
                        try
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(x3);
                            H.Act();
                        }
                        catch (E1)
                        {
                            Pair p7 = H.MakePair(H.Func(), x3);
                            object x8 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x2);
                        }
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        throw;
                    }
                    try
                    {
                        sum = sum * 5 + H.Use(x3);
                        object x9 = H.Pass(H.Make(57));
                        H.Direct();
                    }
                    catch (E1) when (H.Use(x2) != 9)
                    {
                        x3 = H.Make(86);
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Next();
                }
                try
                {
                    x3 = H.Make(sum & 63);
                }
                catch (E1) when (H.Use(x3) != 15)
                {
                    x1 = H.Func();
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(x2, H.Func());
                }
                GC.Collect();
                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                H.Next();
                sum = sum * 5 + H.Use2(null, Array.Find(H.Pairs, H.Find).Item1);
            }
            object x10 = H.Func();
            sum = sum * 5 + H.Use2(H.Make(17), H.Make(sum & 63));
            x2 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(39))) : H.Pass(H.Func()));
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Make(25);
            if (H.Rnd(3) == 0)
            {
                try
                {
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        object x5 = H.Make(88);
                        sum = sum * 5 + H.Use(x3);
                        a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(72)));
                        object x6 = H.Make(sum & 63);
                    }
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                    Pair p7 = H.MakePair(H.Make(sum & 63), x1);
                    H.Next();
                }
                catch (Exception)
                {
                    if (H.Rnd(3) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                sum = sum * 5 + H.Use(x3);
                                C5.Touch();
                                sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Make(80)));
                            }
                            continue;
                        }
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                H.Sort();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException) when (H.Use(x1) != 54)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                                throw;
                            }
                            catch (Exception)
                            {
                                x1 = H.Make(36);
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            Pair p9 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()), x1);
                            continue;
                        }
                        else
                        {
                            a0 = H.Make(sum & 63);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        GC.Collect();
                        continue;
                    }
                    H.Next();
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(89)));
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
            }
            else
            {
                H.Next();
                x1 = H.Pass(H.Make(74));
            }
            object x10 = H.Func();
            sum = sum * 5 + H.Use2(H.Make(51), Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(19)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(H.Make(1), H.Pass(H.Make(90)));
            if (H.Rnd(2) == 0)
            {
                H.Next();
                sum = sum * 5 + H.Use(x2);
            }
            H.Act();
            a0 = x2;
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
                Array.Sort(H.Two, H.Cmp);
                object x3 = H.Make(sum & 63);
                H.Direct();
            }
            catch (Exception)
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                object x4 = x1;
                                H.Act();
                            }
                            finally
                            {
                                object x5 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(7), Array.Find(H.Pairs, H.Find).Item1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            x1 = a0;
                            H.Direct();
                        }
                        try
                        {
                            try
                            {
                                a0 = x1;
                                Pair p6 = H.MakePair(a0, x1);
                                x1 = null;
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                x1 = null;
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), null);
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        finally
                        {
                            object x7 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                        C11.Touch();
                        C7.Touch();
                    }
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(x1, H.Pass(x1));
                }
                catch (Exception) when (H.Use(a0) != 51)
                {
                    object x8 = H.Make(16);
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            object x9 = H.Pass(H.Make(53));
            object x10 = H.Make(81);
            a0 = H.Make(sum & 63);
            H.Direct();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(a0);
            try
            {
                try
                {
                    object x3 = a0;
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x1);
                    H.Next();
                }
                catch (E1)
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use2(x1, null);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    GC.Collect();
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            try
                            {
                                object x6 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(x6);
                                sum = sum * 5 + H.Use(x6);
                                H.Sort();
                            }
                            catch (E1)
                            {
                                H.Next();
                                H.Act();
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(82));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Sort();
                            a0 = H.Make(6);
                            try
                            {
                                H.Act();
                                H.Next();
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(90));
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                x1 = H.Make(56);
                                H.Next();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(H.Func(), Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            catch (Exception)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Make(32), x1);
                                sum = sum * 5 + H.Use2(H.Make(64), H.Make(sum & 63));
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        H.Next();
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                Pair p7 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                H.Act();
                H.Direct();
            }
            catch (E2)
            {
                object x8 = H.Make(47);
                H.Next();
                sum = sum * 5 + H.Use2(H.Make(88), H.Pass(H.Make(56)));
            }
            H.Act();
        }
        sum = sum * 5 + H.Use2(x1, H.Make(59));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Make(7);
            H.Next();
            C3.Touch();
            Pair p4 = H.MakePair(H.Make(78), a0);
        }
        sum = sum * 5 + H.Use2(a0, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(a0);
            Pair p5 = H.MakePair(H.Make(45), x3);
            x2 = H.Pass(H.Func());
            Pair p6 = H.MakePair(a0, x2);
            Pair p7 = H.MakePair(H.Pass(H.Make(97)), a0);
            for (int i8 = 0; i8 < 2; i8++)
            {
                p5 = H.MakePair(a0, H.Pass(H.Make(sum & 63)));
                object x9 = H.Pass(H.Pass(H.Make(3)));
                if (H.Rnd(2) == 0)
                {
                    object x10 = (H.Rnd(2) == 0 ? H.Pass(H.Make(6)) : H.Func());
                    object x11 = H.Make(sum & 63);
                }
                else
                {
                    object x12 = H.Pass(H.Make(33));
                    x9 = H.Make(sum & 63);
                }
                if (H.Rnd(3) == 0)
                {
                    a0 = H.Func();
                    for (int i13 = 0; i13 < 3; i13++)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(34));
                                sum = sum * 5 + H.Use2(x9, H.Make(sum & 63));
                                H.Act();
                            }
                            catch (E2)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(94));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            continue;
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(a0);
                            H.Next();
                        }
                        p7 = H.MakePair(x2, H.Make(10));
                    }
                    sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Pass(H.Make(49)))), H.Make(22));
                    continue;
                }
                else
                {
                    p6 = H.MakePair(x2, H.Make(sum & 63));
                    C1.Touch();
                }
            }
            object x14 = H.Pass(p7.B);
        }
        sum = sum * 5 + H.Use2(H.Make(57), Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            x1 = H.Make(3);
            a0 = H.Make(96);
            sum = sum * 5 + H.Use(x1);
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use(a0);
                C6.Touch();
                return sum;
            }
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    try
                    {
                        x2 = (H.Rnd(2) == 0 ? H.Make(55) : H.Make(sum & 63));
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x6 = H.Make(90);
                                object x7 = x3;
                            }
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                sum = sum * 5 + H.Use(x3);
                                x1 = H.Make(61);
                                H.Direct();
                                H.Next();
                                Pair p9 = H.MakePair(H.Func(), x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception) when (H.Use(x1) != 23)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    catch (E2)
                    {
                        a0 = H.Make(15);
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    x2 = H.Make(79);
                    for (int i10 = 0; i10 < 3; i10++)
                    {
                        x2 = x3;
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                GC.Collect();
                            }
                            else
                            {
                                H.Direct();
                            }
                            x1 = x3;
                            Pair p11 = H.MakePair((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)) : H.Make(60)), x1);
                            C13.Touch();
                        }
                        catch (InvalidOperationException) when (H.Use(a0) != 5)
                        {
                            try
                            {
                                object x12 = H.Make(sum & 63);
                                H.Direct();
                                H.Sort();
                            }
                            finally
                            {
                                object x13 = H.Func();
                                object x14 = H.Make(88);
                                sum = sum * 5 + H.Use(x1);
                            }
                            sum = sum * 5 + H.Use(x3);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        Pair p15 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                    }
                    H.Next();
                    H.Next();
                }
                H.Direct();
                C13.Touch();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use2(H.Make(24), H.Pass(null));
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            catch (Exception)
            {
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? x2 : H.Func()));
            }
            H.Direct();
            sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), x2);
            object x16 = H.Make(74);
            sum = sum * 5 + H.Use2(H.Func(), H.Make(10));
            x3 = H.Pass(H.Make(46));
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            try
            {
                object x3 = H.Pass(H.Make(27));
                C10.Touch();
                H.Next();
            }
            finally
            {
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(92)));
            }
            sum = sum * 5 + H.Use(a0);
            H.Sort();
            sum = sum * 5 + H.Use(a0);
            H.Direct();
            for (int i4 = 0; i4 < 2; i4++)
            {
                try
                {
                    sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(40) : H.Make(86)));
                    a0 = null;
                    H.Next();
                    H.Direct();
                }
                catch (Exception) when (H.Use(a0) != 2)
                {
                    a0 = null;
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(a0, H.Make(56));
                }
                H.Direct();
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
            }
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = (H.Rnd(2) == 0 ? H.Make(51) : H.Make(25));
            for (int i5 = 0; i5 < 2; i5++)
            {
                object x6 = null;
                if (H.Rnd(3) == 0)
                {
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        sum = sum * 5 + H.Use(x1);
                        GC.Collect();
                        sum = sum * 5 + H.Use(x6);
                        sum = sum * 5 + H.Use(x6);
                    }
                    Pair p8 = H.MakePair(H.Make(sum & 63), x6);
                    try
                    {
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                object x9 = H.Make(sum & 63);
                                object x10 = H.Pass(H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use(a0);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                x6 = H.Pass(H.Pass(H.Make(74)));
                                x4 = H.Pass(H.Func());
                                sum = sum * 5 + H.Use(x6);
                            }
                            if (H.Rnd(2) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                        }
                        catch (E1) when (H.Use(p8.A) != 29)
                        {
                            H.Sort();
                            object x11 = H.Make(56);
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            H.Next();
                            x2 = Array.Find(H.Pairs, H.Find).Item1;
                            sum = sum * 5 + H.Use(x6);
                            throw;
                        }
                        H.Sort();
                    }
                    catch (E1) when (H.Use(x6) != 50)
                    {
                        x1 = H.Func();
                        sum = sum * 5 + H.Use(x4);
                    }
                    catch (Exception)
                    {
                        object x12 = (H.Rnd(2) == 0 ? H.Make(36) : H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x12);
                        sum = sum * 5 + H.Use(x4);
                    }
                    GC.Collect();
                    continue;
                }
                sum = sum * 5 + H.Use2(x2, H.Func());
                x6 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(81));
                GC.WaitForPendingFinalizers();
            }
            x4 = H.Make(sum & 63);
            H.Direct();
            Array.Sort(H.Two, H.Cmp);
            Pair p13 = H.MakePair(H.Make(sum & 63), x1);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(2) == 0)
            {
                try
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            object x3 = Array.Find(H.Pairs, H.Find).Item1;
                            try
                            {
                                Pair p4 = H.MakePair(x1, a0);
                                sum = sum * 5 + H.Use2(x3, H.Make(71));
                            }
                            catch (E2)
                            {
                                object x5 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                x1 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(x1, H.Make(39));
                            }
                            H.Next();
                        }
                        else
                        {
                            x1 = H.Make(26);
                            H.Direct();
                        }
                    }
                    finally
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        try
                        {
                            try
                            {
                                a0 = H.Make(36);
                                Array.Sort(H.Two, H.Cmp);
                                x1 = H.Pass(H.Make(27));
                                H.Next();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception) when (H.Use(x1) != 40)
                        {
                            object x6 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                        object x7 = (H.Rnd(2) == 0 ? x1 : H.Func());
                    }
                    catch (Exception) when (H.Use(a0) != 54)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(a0, a0);
                    }
                }
                catch (E2)
                {
                    Array.Sort(H.Two, H.Cmp);
                    H.Act();
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use2(a0, a0);
            }
            a0 = H.Make(14);
            GC.Collect();
            Array.Sort(H.Two, H.Cmp);
            object x8 = H.Make(30);
            C10.Touch();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                sum = sum * 5 + H.Use(x3);
                try
                {
                    object x6 = H.Make(sum & 63);
                    x2 = H.Make(sum & 63);
                    GC.WaitForPendingFinalizers();
                }
                catch (InvalidOperationException)
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(a0, H.Func());
                                GC.Collect();
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 46)
                            {
                                object x7 = H.Func();
                                Pair p8 = H.MakePair(H.Pass(H.Pass(H.Make(25))), x2);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception) when (H.Use(a0) != 48)
                            {
                                x3 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x3);
                            }
                            GC.Collect();
                            H.Act();
                        }
                        catch (InvalidOperationException)
                        {
                            Pair p9 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), x3);
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        catch (Exception) when (H.Use(x1) != 54)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(x3);
                        }
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Direct();
                            }
                            catch (E2) when (H.Use(a0) != 47)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x10 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)) : Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use2(x1, H.Make(95));
                            }
                            catch (Exception) when (H.Use(a0) != 23)
                            {
                                object x11 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                            C8.Touch();
                            Pair p12 = H.MakePair(a0, a0);
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(x2);
                        }
                        break;
                    }
                    sum = sum * 5 + H.Use(x3);
                }
                H.Direct();
                object x13 = H.Pass(H.Make(85));
                sum = sum * 5 + H.Use(x13);
                object x14 = (H.Rnd(2) == 0 ? H.Func() : H.Pass(a0));
            }
            C14.Touch();
            H.Direct();
            H.Next();
            a0 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(H.Func(), H.Pass((H.Rnd(2) == 0 ? x1 : null)));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(2) == 0)
            {
                try
                {
                    sum = sum * 5 + H.Use2(H.Make(16), H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : a0)));
                    object x3 = H.Make(61);
                    try
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            object x4 = H.Make(54);
                        }
                        finally
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x5 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use(a0);
                            }
                            else
                            {
                                object x6 = H.Make(sum & 63);
                            }
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException) when (H.Use(x1) != 47)
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use2(x3, a0);
                        throw;
                    }
                    H.Direct();
                }
                catch (InvalidOperationException)
                {
                    try
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(5) : H.Make(77)))));
                                object x7 = H.Pass((H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)));
                            }
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(51));
                        }
                        H.Next();
                        object x8 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use(x1);
                    }
                    finally
                    {
                        a0 = H.Make(60);
                        sum = sum * 5 + H.Use(x1);
                    }
                    Pair p9 = H.MakePair(H.Make(sum & 63), x1);
                    sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                }
                catch (Exception) when (H.Use(x1) != 21)
                {
                    Array.Sort(H.Two, H.Cmp);
                    object x10 = H.Func();
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                object x11 = H.Make(64);
                sum = sum * 5 + H.Use(x1);
            }
            else
            {
                H.Direct();
                sum = sum * 5 + H.Use(x1);
            }
            H.Act();
            H.Direct();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
                for (int i5 = 0; i5 < 3; i5++)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x3);
                }
            }
            try
            {
                try
                {
                    x1 = H.Make(83);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(43)));
                    throw;
                }
                H.Act();
                try
                {
                    H.Act();
                    Pair p6 = H.MakePair(H.Make(94), x3);
                    H.Next();
                }
                catch (E2) when (H.Use(a0) != 12)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                GC.Collect();
                Pair p7 = H.MakePair(H.Func(), x3);
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                if (H.Rnd(2) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                    H.Direct();
                }
                sum = sum * 5 + H.Use(x3);
            }
            GC.Collect();
            try
            {
                sum = sum * 5 + H.Use(x3);
                GC.Collect();
            }
            catch (InvalidOperationException)
            {
                H.Next();
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use(x1);
            }
            H.Sort();
            H.Direct();
            Pair p8 = H.MakePair(H.Make(31), x1);
        }
        sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Next();
            try
            {
                try
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(94)));
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Make(96)));
                        sum = sum * 5 + H.Use2(a0, H.Make(12));
                        H.Sort();
                    }
                    a0 = H.Make(sum & 63);
                    H.Direct();
                }
                catch (E1)
                {
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x1);
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                H.Next();
                                GC.Collect();
                                sum = sum * 5 + H.Use(a0);
                                object x6 = H.Make(sum & 63);
                                Pair p7 = H.MakePair(H.Make(23), x1);
                            }
                            x1 = a0;
                            if (H.Rnd(3) == 0)
                            {
                                object x8 = H.Make(sum & 63);
                                return sum;
                            }
                        }
                        x1 = H.Make(sum & 63);
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        H.Sort();
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(H.Make(65), H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(x1, H.Pass((H.Rnd(2) == 0 ? a0 : H.Make(23))));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(H.Make(19), a0);
                }
                GC.Collect();
                Array.Sort(H.Two, H.Cmp);
                object x9 = a0;
            }
            catch (Exception)
            {
                GC.Collect();
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : H.Make(sum & 63)));
            }
            H.Sort();
            H.Sort();
            object x10 = H.Make(sum & 63);
            Pair p11 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), x1);
            object x12 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use2(a0, H.Pass(a0));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                Array.Sort(H.Two, H.Cmp);
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                H.Next();
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
            if (H.Rnd(3) == 0)
            {
                Pair p3 = H.MakePair(a0, a0);
                if (H.Rnd(2) == 0)
                {
                    H.Direct();
                    Pair p4 = H.MakePair(H.Make(72), a0);
                    H.Act();
                }
            }
            try
            {
                H.Act();
            }
            catch (Exception)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Func() : H.Func()));
            }
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x1 : H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)))), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(x1, a0);
            for (int i3 = 0; i3 < 2; i3++)
            {
                if (H.Rnd(2) == 0)
                {
                    H.Act();
                    break;
                }
                else
                {
                    GC.WaitForPendingFinalizers();
                    try
                    {
                        object x4 = a0;
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            x4 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x4);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        H.Next();
                        a0 = H.Func();
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                a0 = H.Func();
                try
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            Array.Sort(H.Two, H.Cmp);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        x1 = H.Make(sum & 63);
                        H.Direct();
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? null : H.Make(68)), Array.Find(H.Pairs, H.Find).Item1);
                    }
                    H.Direct();
                    GC.Collect();
                    GC.Collect();
                }
                catch (InvalidOperationException)
                {
                    x1 = H.Make(80);
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                GC.Collect();
                x1 = H.Pass(H.Make(sum & 63));
            }
            Pair p5 = H.MakePair(H.Func(), a0);
            object x6 = H.Make(20);
            sum = sum * 5 + H.Use(x6);
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Make(78));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                object x4 = H.Make(sum & 63);
                x2 = H.Make(sum & 63);
                H.Act();
            }
            catch (E2) when (H.Use(x2) != 18)
            {
                Pair p5 = H.MakePair(H.Make(13), x2);
                try
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        try
                        {
                            Pair p6 = H.MakePair(H.Pass(H.Make(35)), x1);
                        }
                        catch (InvalidOperationException)
                        {
                            p5 = H.MakePair(x1, H.Pass(null));
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        catch (Exception)
                        {
                            H.Next();
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                        }
                        C11.Touch();
                        GC.WaitForPendingFinalizers();
                    }
                    catch (E1)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        H.Next();
                        sum = sum * 5 + H.Use2(x1, x2);
                    }
                    H.Direct();
                }
                catch (E2)
                {
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception) when (H.Use(a0) != 58)
            {
                try
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        C9.Touch();
                    }
                    finally
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                            }
                            object x7 = H.Func();
                            GC.WaitForPendingFinalizers();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                x2 = null;
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception) when (H.Use(x1) != 59)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Act();
                        Pair p8 = H.MakePair(a0, a0);
                        sum = sum * 5 + H.Use2(a0, H.Func());
                    }
                    H.Next();
                    C0.Touch();
                }
                finally
                {
                    a0 = H.Func();
                    sum = sum * 5 + H.Use(a0);
                }
                C3.Touch();
                sum = sum * 5 + H.Use2(x1, H.Func());
            }
            H.Act();
            object x9 = H.Make(sum & 63);
            Pair p10 = H.MakePair(H.Pass(H.Make(sum & 63)), x2);
            sum = sum * 5 + H.Use2(x2, H.Func());
            x2 = H.Make(sum & 63);
            object x11 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
            object x12 = H.Make(27);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F36(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                sum = sum * 5 + H.Use(x2);
                GC.WaitForPendingFinalizers();
            }
            for (int i6 = 0; i6 < 2; i6++)
            {
                Array.Sort(H.Two, H.Cmp);
                H.Next();
                Pair p7 = H.MakePair(a0, a0);
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    break;
                }
                try
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                GC.Collect();
                            }
                            catch (E1)
                            {
                                object x8 = x1;
                                sum = sum * 5 + H.Use(p7.B);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                GC.Collect();
                            }
                            catch (InvalidOperationException)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(p7.A);
                            }
                            catch (Exception)
                            {
                                Pair p9 = H.MakePair(H.Make(72), a0);
                                object x10 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(82));
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Act();
                        }
                        else
                        {
                            x2 = H.Make(sum & 63);
                        }
                        object x11 = x2;
                        H.Sort();
                    }
                    finally
                    {
                        object x12 = H.Make(44);
                        x2 = H.Make(42);
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x2 : H.Make(sum & 63)), H.Make(sum & 63));
                    }
                    H.Act();
                    GC.Collect();
                }
                catch (E2) when (H.Use(x2) != 38)
                {
                    object x13 = H.Make(sum & 63);
                    object x14 = (H.Rnd(2) == 0 ? x2 : H.Func());
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    throw;
                }
            }
            H.Direct();
            H.Next();
        }
        sum = sum * 5 + H.Use2(x1, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Sort();
            Pair p3 = H.MakePair(H.Func(), x1);
            x1 = H.Make(93);
            try
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    try
                    {
                        H.Next();
                        a0 = H.Pass(H.Make(sum & 63));
                    }
                    catch (E2) when (H.Use(x1) != 40)
                    {
                        object x5 = H.Make(50);
                        try
                        {
                            x5 = H.Func();
                            try
                            {
                                C0.Touch();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                                sum = sum * 5 + H.Use2(H.Make(15), H.Make(sum & 63));
                                throw;
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Direct();
                        }
                        catch (InvalidOperationException)
                        {
                            p3 = H.MakePair(x1, H.Make(61));
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x5);
                                H.Direct();
                            }
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        catch (Exception)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            object x7 = H.Make(28);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                        }
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(H.Make(53), H.Make(83));
                    object x8 = a0;
                    object x9 = H.Make(43);
                }
                a0 = x1;
            }
            finally
            {
                C14.Touch();
                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Func())), H.Make(10));
                sum = sum * 5 + H.Use(x1);
            }
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Act();
            H.Next();
            object x3 = H.Make(61);
            C8.Touch();
            try
            {
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? x1 : H.Make(sum & 63)));
                C12.Touch();
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use(x1);
            }
            GC.Collect();
            try
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            for (int i4 = 0; i4 < 3; i4++)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
                                GC.WaitForPendingFinalizers();
                                H.Direct();
                                Pair p5 = H.MakePair(x3, x3);
                            }
                            H.Act();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(90));
                            H.Next();
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : H.Make(sum & 63)));
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        sum = sum * 5 + H.Use(x3);
                        continue;
                    }
                    else
                    {
                        x1 = H.Make(sum & 63);
                        H.Direct();
                    }
                }
                catch (E1) when (H.Use(x3) != 45)
                {
                    Pair p6 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x1);
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(a0);
                }
                C4.Touch();
                object x7 = a0;
                H.Next();
            }
            catch (E2)
            {
                Pair p8 = H.MakePair(H.Pass(H.Pass(H.Make(sum & 63))), x1);
                x1 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(19));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(22) : H.Make(sum & 63)) : H.Pass(H.Make(46))));
            sum = sum * 5 + H.Use(x3);
            for (int i6 = 0; i6 < 3; i6++)
            {
                try
                {
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        H.Next();
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(x3);
                            try
                            {
                                sum = sum * 5 + H.Use(x5);
                                sum = sum * 5 + H.Use(x3);
                            }
                            finally
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(x1, H.Make(11));
                                sum = sum * 5 + H.Use2(H.Pass(x5), H.Make(23));
                            }
                            C10.Touch();
                            sum = sum * 5 + H.Use(x5);
                        }
                        H.Direct();
                        object x9 = a0;
                        Array.Sort(H.Two, H.Cmp);
                    }
                    sum = sum * 5 + H.Use(x1);
                    H.Act();
                }
                catch (E2) when (H.Use(x2) != 11)
                {
                    H.Direct();
                    sum = sum * 5 + H.Use(x2);
                }
                x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : x5);
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x5);
                }
                try
                {
                    x5 = H.Func();
                    H.Sort();
                }
                catch (InvalidOperationException) when (H.Use(x3) != 53)
                {
                    if (H.Rnd(2) == 0)
                    {
                        Pair p10 = H.MakePair(H.Make(sum & 63), x1);
                    }
                    sum = sum * 5 + H.Use2(a0, H.Make(15));
                }
                object x11 = H.Func();
            }
            sum = sum * 5 + H.Use(x1);
            Array.Sort(H.Two, H.Cmp);
            for (int i12 = 0; i12 < 2; i12++)
            {
                GC.Collect();
                a0 = x1;
                GC.WaitForPendingFinalizers();
            }
            x1 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x1);
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                }
                else
                {
                    C12.Touch();
                }
            }
            else
            {
                GC.Collect();
                sum = sum * 5 + H.Use2(x1, H.Func());
            }
            try
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(60));
                    Pair p4 = H.MakePair(x2, a0);
                }
                try
                {
                    Pair p5 = H.MakePair(H.Make(90), x2);
                }
                finally
                {
                    x2 = H.Func();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                GC.Collect();
            }
            catch (E2)
            {
                object x6 = H.Func();
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                for (int i7 = 0; i7 < 3; i7++)
                {
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        a0 = (H.Rnd(2) == 0 ? H.Pass(a0) : H.Make(51));
                        try
                        {
                            sum = sum * 5 + H.Use2(x1, H.Make(37));
                            H.Act();
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception) when (H.Use(x1) != 48)
                        {
                            try
                            {
                                x1 = H.Func();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use2(x2, H.Pass(H.Pass(x1)));
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            H.Direct();
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, a0);
                        object x9 = H.Pass(H.Make(sum & 63));
                        H.Sort();
                    }
                    a0 = H.Pass(H.Make(5));
                    Pair p10 = H.MakePair(x2, x2);
                }
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x1);
            C6.Touch();
        }
        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Func()));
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
            object x5 = a0;
            try
            {
                object x6 = H.Func();
                for (int i7 = 0; i7 < 3; i7++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        H.Act();
                        Pair p8 = H.MakePair(a0, x1);
                        try
                        {
                            x5 = H.Make(sum & 63);
                            x1 = H.Func();
                            sum = sum * 5 + H.Use2(p8.B, H.Func());
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1) when (H.Use(x1) != 33)
                        {
                            try
                            {
                                x1 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : Array.Find(H.Pairs, H.Find).Item1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                Pair p9 = H.MakePair(x3, x1);
                                GC.Collect();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use(p8.B);
                            }
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x6);
                        }
                        catch (Exception)
                        {
                            for (int i10 = 0; i10 < 3; i10++)
                            {
                                x3 = x5;
                                sum = sum * 5 + H.Use(x6);
                                sum = sum * 5 + H.Use2(a0, H.Make(46));
                            }
                            object x11 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Direct();
                        return sum;
                    }
                    x5 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
                    object x12 = H.Pass(H.Make(23));
                    sum = sum * 5 + H.Use(x1);
                }
            }
            catch (InvalidOperationException)
            {
                H.Act();
                sum = sum * 5 + H.Use(x3);
            }
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Direct();
            object x4 = H.Make(96);
            try
            {
                GC.WaitForPendingFinalizers();
                GC.WaitForPendingFinalizers();
            }
            catch (E2)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    try
                    {
                        object x6 = H.Make(77);
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, x6);
                                GC.Collect();
                                x4 = H.Make(56);
                            }
                            catch (InvalidOperationException)
                            {
                                object x7 = H.Make(45);
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(1));
                            }
                            H.Next();
                            object x8 = H.Func();
                        }
                        catch (InvalidOperationException) when (H.Use(x4) != 41)
                        {
                            C13.Touch();
                            sum = sum * 5 + H.Use(x6);
                            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Next();
                                H.Sort();
                            }
                            finally
                            {
                                Pair p9 = H.MakePair(H.Make(32), x2);
                                H.Direct();
                                sum = sum * 5 + H.Use(x6);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), x4);
                            throw;
                        }
                        H.Next();
                        H.Direct();
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use(x1);
                        try
                        {
                            for (int i10 = 0; i10 < 2; i10++)
                            {
                                Pair p11 = H.MakePair(H.Make(sum & 63), x2);
                                Array.Sort(H.Two, H.Cmp);
                                C8.Touch();
                            }
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x2);
                        }
                        finally
                        {
                            object x12 = H.Make(1);
                            sum = sum * 5 + H.Use(x2);
                        }
                        GC.Collect();
                        sum = sum * 5 + H.Use2(x4, H.Func());
                    }
                    catch (Exception)
                    {
                        a0 = x4;
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    x1 = H.Func();
                    H.Act();
                }
                a0 = H.Make(77);
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            H.Act();
            x1 = H.Pass(H.Make(77));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(H.Func(), a0);
            if (H.Rnd(2) == 0)
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    H.Next();
                    Pair p7 = H.MakePair(H.Func(), x2);
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(x2);
                }
                object x8 = H.Make(sum & 63);
                H.Next();
            }
            else
            {
                object x9 = H.Pass(H.Make(7));
                sum = sum * 5 + H.Use2(H.Make(6), H.Make(sum & 63));
            }
            for (int i10 = 0; i10 < 3; i10++)
            {
                try
                {
                    sum = sum * 5 + H.Use2(x2, H.Make(81));
                    C1.Touch();
                    Array.Sort(H.Two, H.Cmp);
                    H.Direct();
                }
                catch (InvalidOperationException) when (H.Use(x2) != 33)
                {
                    Pair p11 = H.MakePair((H.Rnd(2) == 0 ? null : x1), x2);
                    sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        if (H.Rnd(2) == 0)
                        {
                            x1 = H.Make(sum & 63);
                        }
                        try
                        {
                            x3 = H.Make(86);
                            C2.Touch();
                        }
                        catch (E1)
                        {
                            object x12 = H.Make(0);
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception) when (H.Use(x2) != 18)
                        {
                            p5 = H.MakePair(x2, H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x3);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        H.Next();
                        sum = sum * 5 + H.Use2(H.Func(), H.Func());
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Pass(H.Make(41)))), H.Make(sum & 63));
                }
                GC.Collect();
            }
            sum = sum * 5 + H.Use(x1);
            H.Next();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                sum = sum * 5 + H.Use(x1);
                try
                {
                    object x4 = H.Make(sum & 63);
                }
                catch (InvalidOperationException)
                {
                    H.Next();
                    object x5 = H.Make(97);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception) when (H.Use(x1) != 18)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
                H.Sort();
                Array.Sort(H.Two, H.Cmp);
            }
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(a0);
            GC.Collect();
            object x6 = H.Make(32);
            Pair p7 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : x6), x1);
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Sort();
            H.Act();
            try
            {
                Pair p4 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)), a0);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                try
                {
                    try
                    {
                        object x5 = H.Make(sum & 63);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException) when (H.Use(x2) != 17)
                    {
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception) when (H.Use(a0) != 2)
                    {
                        H.Next();
                        H.Direct();
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(90)));
                    sum = sum * 5 + H.Use(x2);
                    GC.Collect();
                }
                catch (InvalidOperationException)
                {
                    H.Direct();
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(a0);
                    x2 = H.Make(9);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63)));
                }
                GC.WaitForPendingFinalizers();
                Pair p6 = H.MakePair(H.Func(), x2);
                sum = sum * 5 + H.Use(x2);
            }
            H.Next();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(x1, a0);
            x2 = H.Func();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                        sum = sum * 5 + H.Use(x2);
                        continue;
                    }
                    object x4 = x2;
                }
                finally
                {
                    H.Act();
                    sum = sum * 5 + H.Use2(x2, x1);
                }
                GC.Collect();
                object x5 = H.Func();
            }
            catch (Exception) when (H.Use(x1) != 42)
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(79));
                sum = sum * 5 + H.Use2(a0, H.Func());
            }
            H.Next();
            H.Direct();
            object x6 = x2;
            if (H.Rnd(2) == 0)
            {
                try
                {
                    sum = sum * 5 + H.Use(x2);
                    if (H.Rnd(2) == 0)
                    {
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            GC.WaitForPendingFinalizers();
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                object x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                                GC.Collect();
                                Pair p10 = H.MakePair(H.Pass(H.Make(sum & 63)), x2);
                            }
                            x1 = H.Pass(null);
                            Pair p11 = H.MakePair(H.Func(), x2);
                            object x12 = H.Make(49);
                        }
                        Pair p13 = H.MakePair(x2, a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    for (int i14 = 0; i14 < 2; i14++)
                    {
                        a0 = H.Make(sum & 63);
                        H.Direct();
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            x6 = H.Make(sum & 63);
                            H.Act();
                        }
                        catch (Exception) when (H.Use(x1) != 26)
                        {
                            object x15 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(x15, H.Make(32));
                            sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(90))), H.Make(sum & 63));
                        }
                        H.Direct();
                    }
                    C8.Touch();
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                H.Direct();
                object x16 = H.Func();
            }
            else
            {
                sum = sum * 5 + H.Use(a0);
                Pair p17 = H.MakePair(H.Make(sum & 63), a0);
            }
            x6 = H.Make(61);
            object x18 = H.Pass(null);
        }
        sum = sum * 5 + H.Use2(x2, x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x2);
            if (H.Rnd(3) == 0)
            {
                try
                {
                    object x4 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(31));
                        if (H.Rnd(3) == 0)
                        {
                            Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                            sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
                        }
                    }
                    a0 = x2;
                    GC.Collect();
                }
                catch (InvalidOperationException)
                {
                    GC.Collect();
                    x1 = H.Func();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                }
                H.Direct();
                try
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        object x7 = H.Make(sum & 63);
                        H.Direct();
                    }
                    catch (E1)
                    {
                        H.Sort();
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x1);
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(x2, null);
                            H.Direct();
                            sum = sum * 5 + H.Use2(a0, x2);
                        }
                        C11.Touch();
                        sum = sum * 5 + H.Use(x2);
                    }
                    Pair p8 = H.MakePair(a0, x1);
                    H.Next();
                }
                catch (E2)
                {
                    object x9 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Act();
                sum = sum * 5 + H.Use(x1);
            }
            else
            {
                x1 = H.Pass(H.Make(sum & 63));
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Direct();
            try
            {
                C3.Touch();
                Pair p5 = H.MakePair(H.Func(), x2);
                H.Next();
            }
            finally
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(x3);
                        GC.WaitForPendingFinalizers();
                    }
                    catch (E2)
                    {
                        x2 = H.Func();
                        x3 = H.Pass(H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        object x6 = H.Make(sum & 63);
                        try
                        {
                            try
                            {
                                Pair p7 = H.MakePair(H.Make(sum & 63), x3);
                                object x8 = H.Make(91);
                            }
                            catch (Exception)
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x6);
                                sum = sum * 5 + H.Use(a0);
                            }
                            x6 = H.Make(sum & 63);
                            Pair p9 = H.MakePair(null, x6);
                            H.Direct();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Next();
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            x2 = H.Make(sum & 63);
                            object x10 = (H.Rnd(2) == 0 ? H.Pass(x1) : H.Func());
                            GC.Collect();
                        }
                        catch (E2) when (H.Use(x2) != 32)
                        {
                            object x11 = (H.Rnd(2) == 0 ? a0 : H.Make(sum & 63));
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                        x1 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(62) : x3) : H.Pass(x1));
                    }
                }
                else
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x3);
                }
                sum = sum * 5 + H.Use(a0);
            }
            Array.Sort(H.Two, H.Cmp);
            H.Sort();
            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
            Pair p12 = H.MakePair(x3, a0);
            x2 = Array.Find(H.Pairs, H.Find).Item1;
            object x13 = x2;
        }
        sum = sum * 5 + H.Use2(H.Make(18), null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : x1);
            for (int i3 = 0; i3 < 3; i3++)
            {
                Array.Sort(H.Two, H.Cmp);
                try
                {
                    Pair p4 = H.MakePair(H.Make(80), a0);
                    Pair p5 = H.MakePair(x1, a0);
                    GC.Collect();
                }
                finally
                {
                    a0 = x1;
                    x1 = a0;
                    sum = sum * 5 + H.Use(a0);
                }
                H.Act();
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x1);
                if (H.Rnd(3) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(a0);
                        Pair p6 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                    }
                    else
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                Pair p7 = H.MakePair(a0, x1);
                                H.Sort();
                            }
                        }
                        catch (E1)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x8 = H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(31)) : H.Make(sum & 63)));
                            }
                            catch (InvalidOperationException)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x1, x1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x9 = H.Pass(H.Make(33));
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        C7.Touch();
                    }
                    try
                    {
                        GC.WaitForPendingFinalizers();
                    }
                    catch (E1)
                    {
                        GC.WaitForPendingFinalizers();
                        object x10 = H.Pass(H.Make(34));
                        sum = sum * 5 + H.Use2(x1, a0);
                    }
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
                }
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
            x1 = H.Pass(H.Make(sum & 63));
            sum = sum * 5 + H.Use(x1);
            GC.Collect();
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x2 = H.Make(75);
            H.Direct();
            try
            {
                H.Next();
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            x2 = H.Make(sum & 63);
                        }
                        catch (Exception)
                        {
                            Pair p4 = H.MakePair(a0, x1);
                            object x5 = H.Make(77);
                            sum = sum * 5 + H.Use2(x2, H.Make(56));
                            throw;
                        }
                        C5.Touch();
                        x2 = H.Func();
                        x1 = a0;
                        break;
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception) when (H.Use(x2) != 26)
                {
                    H.Direct();
                    H.Sort();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    if (H.Rnd(3) == 0)
                    {
                        x2 = H.Make(63);
                        Array.Sort(H.Two, H.Cmp);
                        continue;
                    }
                    x1 = H.Pass(H.Make(81));
                    sum = sum * 5 + H.Use2(null, H.Make(sum & 63));
                    throw;
                }
                H.Sort();
            }
            catch (E1)
            {
                x2 = H.Make(sum & 63);
                try
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            H.Next();
                        }
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            Pair p8 = H.MakePair(H.Make(sum & 63), x1);
                            object x9 = x2;
                            object x10 = H.Make(4);
                            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        }
                    }
                    object x11 = x2;
                }
                catch (E1)
                {
                    object x12 = (H.Rnd(2) == 0 ? H.Make(17) : H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                catch (Exception) when (H.Use(a0) != 58)
                {
                    sum = sum * 5 + H.Use(x1);
                    a0 = a0;
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                sum = sum * 5 + H.Use(x2);
            }
            x2 = H.Func();
        }
        sum = sum * 5 + H.Use2(a0, H.Make(56));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Direct();
            a0 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
            sum = sum * 5 + H.Use2(x3, H.Pass(H.Pass(a0)));
            C4.Touch();
            for (int i5 = 0; i5 < 3; i5++)
            {
                x3 = H.Pass(H.Make(sum & 63));
                Pair p6 = H.MakePair(a0, a0);
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                if (H.Rnd(2) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        H.Next();
                    }
                    else
                    {
                        object x5 = H.Make(93);
                        try
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                x3 = null;
                                object x7 = H.Make(sum & 63);
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x8);
                            }
                            object x9 = H.Func();
                        }
                        finally
                        {
                            try
                            {
                                H.Sort();
                                H.Next();
                                H.Sort();
                            }
                            catch (Exception) when (H.Use(x1) != 28)
                            {
                                sum = sum * 5 + H.Use(x3);
                                Pair p10 = H.MakePair(H.Make(17), a0);
                                sum = sum * 5 + H.Use2(H.Make(92), H.Pass(x3));
                            }
                            H.Act();
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                    }
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use(a0);
                        }
                        for (int i11 = 0; i11 < 2; i11++)
                        {
                            sum = sum * 5 + H.Use(x2);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                            C1.Touch();
                        }
                        x3 = x1;
                    }
                    catch (E1) when (H.Use(x1) != 33)
                    {
                        object x12 = Array.Find(H.Pairs, H.Find).Item1;
                        x1 = H.Make(47);
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Act();
                    Array.Sort(H.Two, H.Cmp);
                    break;
                }
            }
            else
            {
                sum = sum * 5 + H.Use(x2);
            }
            object x13 = Array.Find(H.Pairs, H.Find).Item1;
            a0 = H.Make(16);
            object x14 = H.Pass(H.Make(93));
            C2.Touch();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                C11.Touch();
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                try
                {
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        if (H.Rnd(3) == 0)
                        {
                            object x5 = H.Func();
                        }
                        else
                        {
                            Pair p6 = H.MakePair(x2, x1);
                            sum = sum * 5 + H.Use2(x2, a0);
                        }
                        sum = sum * 5 + H.Use(x2);
                        H.Sort();
                    }
                    catch (InvalidOperationException)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            H.Direct();
                            a0 = (H.Rnd(2) == 0 ? H.Pass(null) : x3);
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            a0 = H.Make(42);
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(38))), H.Make(sum & 63));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : x3));
                            }
                            H.Direct();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1)
                        {
                            x2 = H.Pass(H.Pass(H.Make(66)));
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x7 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x3, H.Func());
                        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Pass(H.Make(sum & 63)))));
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    object x8 = H.Pass(x2);
                    sum = sum * 5 + H.Use(x8);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
                sum = sum * 5 + H.Use2(x1, H.Make(80));
            }
            Array.Sort(H.Two, H.Cmp);
            H.Next();
            object x9 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use(x3);
            object x4 = H.Make(79);
            x1 = H.Func();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(a0);
            H.Next();
            try
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(x1);
                    GC.Collect();
                }
                else
                {
                    try
                    {
                        Pair p5 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            x3 = H.Pass(H.Func());
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                GC.Collect();
                                H.Next();
                                GC.Collect();
                                p5 = H.MakePair(p5.A, H.Make(58));
                                x2 = H.Make(sum & 63);
                            }
                        }
                        H.Sort();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x2);
                    }
                    GC.WaitForPendingFinalizers();
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        Pair p9 = H.MakePair(null, x1);
                        sum = sum * 5 + H.Use(p9.B);
                    }
                }
                H.Sort();
                try
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(x2);
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            object x10 = H.Make(78);
                            Array.Sort(H.Two, H.Cmp);
                            H.Direct();
                        }
                        catch (InvalidOperationException)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x11 = H.Func();
                                break;
                            }
                            else
                            {
                                x1 = H.Pass(x2);
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                            throw;
                        }
                        catch (Exception)
                        {
                            x3 = H.Make(45);
                            object x12 = x1;
                            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        }
                        H.Direct();
                        continue;
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    object x13 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException)
            {
                C12.Touch();
                sum = sum * 5 + H.Use(x3);
                throw;
            }
            Array.Sort(H.Two, H.Cmp);
            x3 = x3;
            sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            C0.Touch();
            if (H.Rnd(3) == 0)
            {
                object x4 = H.Make(sum & 63);
            }
            a0 = H.Make(5);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            for (int i4 = 0; i4 < 2; i4++)
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        try
                        {
                            H.Act();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception) when (H.Use(x1) != 45)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x5 = H.Pass(H.Make(sum & 63));
                                C13.Touch();
                                continue;
                            }
                            else
                            {
                                GC.Collect();
                                object x6 = H.Make(sum & 63);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.Collect();
                        object x7 = x1;
                        object x8 = H.Make(58);
                        H.Next();
                    }
                    finally
                    {
                        object x9 = H.Make(sum & 63);
                        if (H.Rnd(2) == 0)
                        {
                            x3 = H.Make(sum & 63);
                            try
                            {
                                a0 = H.Make(19);
                                object x10 = x3;
                                Pair p11 = H.MakePair(H.Make(70), a0);
                            }
                            catch (E1)
                            {
                                C0.Touch();
                                H.Next();
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use2(H.Make(44), H.Make(sum & 63));
                            }
                            H.Direct();
                            x3 = H.Make(18);
                        }
                        sum = sum * 5 + H.Use2(H.Make(71), (H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Func() : H.Make(40))));
                    }
                    GC.Collect();
                    object x12 = H.Make(5);
                    return sum;
                }
                else
                {
                    object x13 = H.Make(sum & 63);
                    H.Act();
                }
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            a0 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : H.Func()), H.Make(35));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(x2);
                try
                {
                    H.Sort();
                }
                catch (E2) when (H.Use(a0) != 3)
                {
                    a0 = H.Make(8);
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? null : Array.Find(H.Pairs, H.Find).Item1), H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x2);
                }
                x2 = H.Make(sum & 63);
                return sum;
            }
            else
            {
                Pair p4 = H.MakePair(H.Make(sum & 63), x2);
            }
            for (int i5 = 0; i5 < 2; i5++)
            {
                try
                {
                    sum = sum * 5 + H.Use(x2);
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                a0 = null;
                                a0 = H.Pass(H.Func());
                            }
                            else
                            {
                                H.Direct();
                                object x6 = H.Pass(H.Make(48));
                            }
                            GC.WaitForPendingFinalizers();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            GC.Collect();
                            C8.Touch();
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.WaitForPendingFinalizers();
                        return sum;
                    }
                    H.Next();
                }
                finally
                {
                    C1.Touch();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Sort();
                Array.Sort(H.Two, H.Cmp);
                Array.Sort(H.Two, H.Cmp);
            }
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(a0);
            Pair p7 = H.MakePair(H.Make(44), a0);
            x2 = H.Pass(a0);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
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
                    x2 = H.Func();
                }
                catch (InvalidOperationException)
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        try
                        {
                            H.Act();
                            Pair p7 = H.MakePair(H.Make(sum & 63), x1);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            Pair p8 = H.MakePair(null, x2);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception) when (H.Use(a0) != 28)
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                        a0 = H.Func();
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                object x9 = H.Make(46);
                                sum = sum * 5 + H.Use(a0);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception) when (H.Use(a0) != 32)
                            {
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            H.Next();
                            Pair p10 = H.MakePair(H.Func(), x3);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(75)), H.Make(54));
                    }
                    sum = sum * 5 + H.Use2(a0, H.Make(89));
                }
                catch (Exception) when (H.Use(a0) != 52)
                {
                    H.Next();
                    sum = sum * 5 + H.Use2(H.Make(35), (H.Rnd(2) == 0 ? H.Make(45) : x2));
                    sum = sum * 5 + H.Use(x2);
                    throw;
                }
                sum = sum * 5 + H.Use(a0);
                x2 = Array.Find(H.Pairs, H.Find).Item1;
            }
            Pair p11 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
            Pair p12 = H.MakePair(null, x1);
            H.Direct();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(42) : H.Func()), H.Make(sum & 63));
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
