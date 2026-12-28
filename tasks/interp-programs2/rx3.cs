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
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                H.Next();
                for (int i5 = 0; i5 < 3; i5++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            object x6 = H.Func();
                            x6 = H.Make(sum & 63);
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                H.Sort();
                                Pair p7 = H.MakePair(H.Func(), x1);
                            }
                            catch (E1)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            continue;
                        }
                        else
                        {
                            GC.Collect();
                        }
                    }
                    else
                    {
                        object x8 = H.Make(sum & 63);
                    }
                    object x9 = H.Pass(H.Make(91));
                    H.Sort();
                    sum = sum * 5 + H.Use(a0);
                    object x10 = x1;
                }
            }
            else
            {
                try
                {
                    GC.WaitForPendingFinalizers();
                    Pair p11 = H.MakePair(a0, x2);
                    H.Act();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(x3);
                    H.Direct();
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
            }
            sum = sum * 5 + H.Use(x3);
            object x12 = H.Make(sum & 63);
            H.Direct();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                a0 = Array.Find(H.Pairs, H.Find).Item1;
                x2 = H.Make(sum & 63);
                H.Act();
            }
            catch (E1)
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        H.Next();
                    }
                    finally
                    {
                        try
                        {
                            object x4 = H.Pass(x2);
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                Pair p6 = H.MakePair(H.Make(53), x4);
                                object x7 = H.Make(79);
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(58)), a0);
                                H.Sort();
                                object x8 = H.Make(sum & 63);
                            }
                            try
                            {
                                object x9 = x2;
                                a0 = x9;
                                object x10 = H.Make(69);
                            }
                            finally
                            {
                                Pair p11 = H.MakePair(H.Make(sum & 63), x2);
                                sum = sum * 5 + H.Use2(H.Func(), H.Func());
                            }
                            GC.Collect();
                        }
                        catch (E1) when (H.Use(x2) != 29)
                        {
                            sum = sum * 5 + H.Use2(a0, H.Func());
                            sum = sum * 5 + H.Use(x1);
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    Pair p12 = H.MakePair(H.Make(38), x1);
                }
                else
                {
                    GC.Collect();
                    object x13 = x2;
                }
                Pair p14 = H.MakePair(H.Func(), x1);
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
            }
            Array.Sort(H.Two, H.Cmp);
            Pair p15 = H.MakePair(H.Make(sum & 63), x2);
            object x16 = H.Make(99);
            object x17 = H.Make(12);
            a0 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Func()), Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Next();
            GC.Collect();
            try
            {
                Pair p3 = H.MakePair(H.Make(31), x1);
                GC.Collect();
            }
            catch (InvalidOperationException)
            {
                H.Sort();
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            for (int i4 = 0; i4 < 2; i4++)
            {
                sum = sum * 5 + H.Use(x1);
                try
                {
                    try
                    {
                        try
                        {
                            H.Direct();
                            Pair p5 = H.MakePair(H.Make(61), x1);
                            Pair p6 = H.MakePair(x1, x1);
                        }
                        catch (E2)
                        {
                            H.Act();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                C2.Touch();
                                H.Act();
                            }
                            finally
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(11)));
                            }
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                        Pair p7 = H.MakePair(x1, x1);
                        GC.WaitForPendingFinalizers();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use(x1);
                        object x8 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception) when (H.Use(a0) != 43)
                    {
                        x1 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), a0);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                    x1 = H.Make(sum & 63);
                    H.Direct();
                }
                finally
                {
                    H.Sort();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(a0, H.Make(24));
                }
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
        }
        sum = sum * 5 + H.Use2(a0, a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                try
                {
                    try
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(22));
                                C3.Touch();
                            }
                            catch (E1)
                            {
                                object x4 = H.Make(sum & 63);
                                object x5 = H.Func();
                                sum = sum * 5 + H.Use2(x1, H.Pass(a0));
                            }
                            GC.WaitForPendingFinalizers();
                            if (H.Rnd(2) == 0)
                            {
                                GC.Collect();
                            }
                            C14.Touch();
                        }
                        catch (E1)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        object x6 = (H.Rnd(2) == 0 ? H.Make(62) : H.Make(58));
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    GC.Collect();
                    H.Next();
                    try
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        try
                        {
                            object x7 = x2;
                            GC.WaitForPendingFinalizers();
                        }
                        finally
                        {
                            try
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 39)
                            {
                                object x8 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception) when (H.Use(x1) != 23)
                            {
                                H.Sort();
                                object x9 = H.Make(77);
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use2(a0, H.Func());
                        }
                        H.Sort();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use(x1);
                        a0 = x2;
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    H.Act();
                }
                catch (InvalidOperationException)
                {
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    object x10 = H.Make(13);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Act();
                H.Sort();
                H.Sort();
            }
            catch (E1)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(a0, a0);
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            C10.Touch();
            sum = sum * 5 + H.Use2(x2, H.Make(77));
            H.Direct();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            a0 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : Array.Find(H.Pairs, H.Find).Item1));
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Func()), H.Make(sum & 63));
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
        }
        sum = sum * 5 + H.Use2(x2, H.Make(62));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x1 = H.Make(52);
            object x4 = H.Make(97);
            try
            {
                sum = sum * 5 + H.Use(x4);
                H.Sort();
                Pair p5 = H.MakePair(null, x2);
            }
            finally
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    x1 = a0;
                    object x7 = Array.Find(H.Pairs, H.Find).Item1;
                }
                sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
                sum = sum * 5 + H.Use(a0);
            }
            C7.Touch();
            sum = sum * 5 + H.Use(x4);
            for (int i8 = 0; i8 < 3; i8++)
            {
                object x9 = H.Make(sum & 63);
                try
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        GC.WaitForPendingFinalizers();
                        H.Act();
                    }
                    catch (Exception)
                    {
                        x1 = Array.Find(H.Pairs, H.Find).Item1;
                        Pair p10 = H.MakePair(H.Make(58), x4);
                        sum = sum * 5 + H.Use(x9);
                    }
                    GC.WaitForPendingFinalizers();
                }
                finally
                {
                    object x11 = x4;
                    object x12 = H.Func();
                    sum = sum * 5 + H.Use2(x4, H.Pass(H.Make(65)));
                }
            }
            GC.Collect();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
            x1 = H.Make(10);
            Pair p4 = H.MakePair(H.Make(sum & 63), a0);
            if (H.Rnd(2) == 0)
            {
                try
                {
                    p4 = H.MakePair(x1, p4.B);
                    try
                    {
                        x1 = H.Pass(H.Pass(H.Make(sum & 63)));
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(13));
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(16));
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(40), H.Make(44));
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use(x1);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            try
                            {
                                object x6 = x1;
                            }
                            catch (E2)
                            {
                                object x7 = H.Make(22);
                                H.Next();
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception) when (H.Use(x1) != 15)
                            {
                                Pair p8 = H.MakePair(H.Make(70), x1);
                                sum = sum * 5 + H.Use2(x2, H.Make(38));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(p4.A);
                                object x9 = H.Make(41);
                                a0 = H.Make(93);
                            }
                        }
                        finally
                        {
                            H.Act();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(p4.A);
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    H.Direct();
                }
                catch (Exception)
                {
                    H.Next();
                    try
                    {
                        object x10 = (H.Rnd(2) == 0 ? H.Pass(H.Make(1)) : a0);
                    }
                    catch (InvalidOperationException)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(p4.A);
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use(x2);
                }
                H.Sort();
                x2 = H.Make(sum & 63);
            }
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                GC.WaitForPendingFinalizers();
                a0 = null;
                try
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2)
                {
                    object x4 = Array.Find(H.Pairs, H.Find).Item1;
                    Pair p5 = H.MakePair(H.Make(sum & 63), x4);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception) when (H.Use(x1) != 40)
                {
                    GC.Collect();
                    H.Next();
                    sum = sum * 5 + H.Use2(x1, H.Make(22));
                }
                Array.Sort(H.Two, H.Cmp);
            }
            sum = sum * 5 + H.Use(x1);
            try
            {
                x1 = H.Make(sum & 63);
                H.Next();
            }
            catch (E2)
            {
                try
                {
                    object x6 = H.Make(sum & 63);
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x6);
                            sum = sum * 5 + H.Use(x6);
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), x1);
                                H.Direct();
                                object x9 = (H.Rnd(2) == 0 ? x1 : H.Make(52));
                                object x10 = H.Make(sum & 63);
                                object x11 = H.Pass(H.Make(sum & 63));
                            }
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(x1);
                            Pair p12 = H.MakePair(H.Make(sum & 63), x1);
                            sum = sum * 5 + H.Use(x6);
                        }
                        GC.Collect();
                        H.Next();
                        Pair p13 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                        break;
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    object x14 = a0;
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        object x15 = H.Make(sum & 63);
                    }
                    catch (E2)
                    {
                        x1 = H.Make(sum & 63);
                        H.Act();
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    C11.Touch();
                    object x16 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(x1));
                }
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            x1 = H.Make(27);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(H.Make(sum & 63), x1);
            object x4 = H.Make(sum & 63);
            GC.Collect();
            sum = sum * 5 + H.Use(p3.A);
            x4 = x4;
            sum = sum * 5 + H.Use2(H.Make(75), H.Pass(H.Func()));
            x1 = p3.B;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            Pair p4 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
            if (H.Rnd(2) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
                object x5 = H.Make(37);
                try
                {
                    try
                    {
                        object x6 = null;
                        try
                        {
                            x5 = x6;
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(p4.B);
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use(x5);
                    }
                    catch (E2)
                    {
                        try
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                H.Next();
                                Pair p8 = H.MakePair(H.Make(sum & 63), x5);
                                x5 = x5;
                            }
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                x1 = (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x5);
                                sum = sum * 5 + H.Use(p4.A);
                                GC.WaitForPendingFinalizers();
                            }
                            catch (E1) when (H.Use(a0) != 9)
                            {
                                sum = sum * 5 + H.Use2(H.Make(16), H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x5);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            object x9 = x2;
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.WaitForPendingFinalizers();
                        x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(H.Make(93), H.Make(82));
                    }
                    catch (Exception) when (H.Use(x2) != 54)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(x1);
                    }
                    sum = sum * 5 + H.Use(a0);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    H.Direct();
                    sum = sum * 5 + H.Use(x5);
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    throw;
                }
            }
            else
            {
                GC.Collect();
            }
            object x10 = (H.Rnd(2) == 0 ? p4.B : null);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(a0);
            try
            {
                Array.Sort(H.Two, H.Cmp);
                H.Act();
                x2 = H.Make(sum & 63);
            }
            catch (InvalidOperationException)
            {
                try
                {
                    try
                    {
                        x2 = H.Func();
                        H.Act();
                    }
                    catch (Exception)
                    {
                        a0 = H.Pass(H.Make(13));
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    H.Next();
                }
                finally
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(96))) : H.Make(44)));
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    try
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use2(x1, H.Make(49));
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        object x5 = H.Pass(H.Make(7));
                        C4.Touch();
                        sum = sum * 5 + H.Use2(x2, H.Pass(H.Func()));
                    }
                    try
                    {
                        object x6 = x2;
                        x2 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                        H.Act();
                    }
                    catch (E1)
                    {
                        GC.WaitForPendingFinalizers();
                        if (H.Rnd(3) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Pair p7 = H.MakePair(H.Make(sum & 63), x2);
                                break;
                            }
                            else
                            {
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x2);
                        Pair p9 = H.MakePair(a0, x2);
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        throw;
                    }
                    Array.Sort(H.Two, H.Cmp);
                    object x10 = H.Pass(H.Make(sum & 63));
                    H.Next();
                }
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            object x11 = H.Make(76);
            H.Direct();
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x2);
            H.Next();
        }
        sum = sum * 5 + H.Use2(a0, H.Make(60));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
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
                    try
                    {
                        sum = sum * 5 + H.Use(x2);
                        H.Direct();
                        try
                        {
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                sum = sum * 5 + H.Use(x1);
                                Pair p6 = H.MakePair(a0, a0);
                                sum = sum * 5 + H.Use2(H.Make(74), (H.Rnd(2) == 0 ? H.Make(79) : H.Make(sum & 63)));
                                H.Next();
                                H.Next();
                            }
                            try
                            {
                                Pair p7 = H.MakePair(x4, x2);
                                object x8 = a0;
                                sum = sum * 5 + H.Use(p7.B);
                                H.Direct();
                            }
                            finally
                            {
                                Array.Sort(H.Two, H.Cmp);
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Direct();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                    }
                    catch (E2)
                    {
                        C3.Touch();
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    catch (Exception) when (H.Use(x2) != 45)
                    {
                        x1 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x1, H.Make(62));
                    }
                    GC.WaitForPendingFinalizers();
                    x2 = H.Func();
                    H.Next();
                }
                catch (E2)
                {
                    object x9 = H.Func();
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use2(x1, a0);
                }
                catch (Exception)
                {
                    x4 = Array.Find(H.Pairs, H.Find).Item1;
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(x2);
                    throw;
                }
                GC.WaitForPendingFinalizers();
                H.Sort();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2)
            {
                object x10 = null;
                sum = sum * 5 + H.Use2(H.Make(77), x2);
                throw;
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
            object x11 = H.Make(3);
            sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(32))));
            object x12 = a0;
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = x2;
            try
            {
                if (H.Rnd(3) == 0)
                {
                    Pair p5 = H.MakePair(H.Make(92), x2);
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            x4 = H.Make(90);
                            Array.Sort(H.Two, H.Cmp);
                            GC.Collect();
                        }
                        try
                        {
                            object x8 = H.Func();
                            if (H.Rnd(3) == 0)
                            {
                                object x9 = Array.Find(H.Pairs, H.Find).Item1;
                                continue;
                            }
                            else
                            {
                                p5 = H.MakePair(a0, x1);
                            }
                        }
                        catch (InvalidOperationException)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x10 = (H.Rnd(2) == 0 ? H.Pass(H.Make(52)) : H.Pass(H.Make(sum & 63)));
                                break;
                            }
                            else
                            {
                                p5 = H.MakePair(x1, H.Pass(H.Make(72)));
                                GC.WaitForPendingFinalizers();
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? null : H.Make(41)));
                                GC.Collect();
                            }
                            catch (E1) when (H.Use(x1) != 44)
                            {
                                x4 = H.Func();
                                object x11 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(41), H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                object x12 = H.Pass(H.Pass(H.Make(sum & 63)));
                                C5.Touch();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        for (int i13 = 0; i13 < 2; i13++)
                        {
                            x2 = H.Func();
                            try
                            {
                                Pair p14 = H.MakePair(H.Make(35), p5.B);
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x4);
                            }
                            H.Act();
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x1);
                            }
                            else
                            {
                                object x15 = H.Make(47);
                                x4 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                            }
                        }
                    }
                    GC.Collect();
                }
                H.Act();
            }
            catch (Exception)
            {
                a0 = H.Func();
                sum = sum * 5 + H.Use(x2);
            }
            C1.Touch();
            H.Next();
            sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? x4 : H.Pass(H.Make(sum & 63))));
            Pair p16 = H.MakePair(x2, x2);
            object x17 = H.Pass(H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                object x5 = x2;
                GC.Collect();
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        x2 = H.Func();
                        sum = sum * 5 + H.Use(x5);
                        GC.Collect();
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use2(H.Make(10), H.Make(45));
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use2(x5, x5);
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use2(x5, x1);
                        x2 = H.Make(24);
                    }
                    else
                    {
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            H.Next();
                            H.Direct();
                        }
                        try
                        {
                            H.Next();
                        }
                        finally
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x5, H.Make(26));
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                GC.Collect();
                                x1 = H.Make(46);
                                sum = sum * 5 + H.Use2(a0, H.Make(56));
                            }
                            sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                        }
                    }
                    break;
                }
                else
                {
                    try
                    {
                        GC.WaitForPendingFinalizers();
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x5);
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                                C3.Touch();
                            }
                            catch (E2) when (H.Use(x5) != 21)
                            {
                                sum = sum * 5 + H.Use(x5);
                                sum = sum * 5 + H.Use2(a0, a0);
                            }
                            H.Act();
                        }
                        object x8 = H.Make(sum & 63);
                    }
                    catch (Exception)
                    {
                        x2 = H.Make(77);
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                sum = sum * 5 + H.Use(a0);
            }
            x1 = H.Make(80);
            Pair p9 = H.MakePair(H.Pass(H.Make(sum & 63)), x2);
            p9 = H.MakePair(x2, H.Make(sum & 63));
            GC.Collect();
            H.Direct();
        }
        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(10));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                sum = sum * 5 + H.Use2(x3, H.Make(52));
                x1 = H.Make(sum & 63);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1)
            {
                Pair p5 = H.MakePair(H.Pass(H.Make(74)), x2);
                sum = sum * 5 + H.Use(x3);
            }
            H.Direct();
            for (int i6 = 0; i6 < 3; i6++)
            {
                if (H.Rnd(3) == 0)
                {
                    object x7 = a0;
                    continue;
                }
                sum = sum * 5 + H.Use(a0);
                try
                {
                    H.Act();
                    try
                    {
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                GC.WaitForPendingFinalizers();
                                x3 = null;
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(a0, H.Pass((H.Rnd(2) == 0 ? x2 : H.Pass(H.Make(27)))));
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(60) : x1), H.Make(27));
                                throw;
                            }
                            catch (Exception)
                            {
                                object x8 = H.Make(35);
                                sum = sum * 5 + H.Use(x2);
                            }
                            if (H.Rnd(3) == 0)
                            {
                                x2 = Array.Find(H.Pairs, H.Find).Item1;
                                object x9 = x2;
                                H.Next();
                            }
                            else
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(a0, x2);
                            }
                        }
                        else
                        {
                            GC.WaitForPendingFinalizers();
                            Pair p10 = H.MakePair(x1, a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception) when (H.Use(x1) != 7)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use2(H.Pass(null), H.Make(sum & 63));
                    }
                    H.Direct();
                    x2 = Array.Find(H.Pairs, H.Find).Item1;
                }
                finally
                {
                    x2 = x2;
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                Pair p11 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), a0);
                x1 = a0;
            }
            x3 = a0;
            sum = sum * 5 + H.Use(x3);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
            x3 = null;
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(88);
            Array.Sort(H.Two, H.Cmp);
            try
            {
                if (H.Rnd(2) == 0)
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                    x1 = H.Make(78);
                    break;
                }
                if (H.Rnd(3) == 0)
                {
                    Pair p5 = H.MakePair(H.Make(sum & 63), x2);
                    sum = sum * 5 + H.Use(x2);
                    H.Act();
                    break;
                }
                else
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                sum = sum * 5 + H.Use(x4);
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), null);
                                H.Sort();
                                x1 = H.Make(18);
                                C4.Touch();
                            }
                            try
                            {
                                object x7 = H.Make(89);
                                C4.Touch();
                            }
                            catch (Exception)
                            {
                                a0 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : null);
                                sum = sum * 5 + H.Use2(H.Make(96), H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(H.Make(82), H.Make(sum & 63));
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        else
                        {
                            object x8 = Array.Find(H.Pairs, H.Find).Item1;
                        }
                        object x9 = H.Func();
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (E1) when (H.Use(a0) != 36)
                    {
                        Pair p10 = H.MakePair(H.Pass(a0), x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception) when (H.Use(a0) != 22)
                    {
                        object x11 = H.Make(sum & 63);
                        Pair p12 = H.MakePair(x11, a0);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                    }
                }
                object x13 = H.Make(38);
                GC.Collect();
            }
            catch (E1)
            {
                object x14 = H.Make(sum & 63);
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Make(87) : H.Pass(H.Func())));
            }
            H.Next();
            sum = sum * 5 + H.Use(x2);
            x2 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            if (H.Rnd(3) == 0)
            {
                object x5 = (H.Rnd(2) == 0 ? H.Pass(H.Make(21)) : Array.Find(H.Pairs, H.Find).Item1);
                Array.Sort(H.Two, H.Cmp);
            }
            else
            {
                sum = sum * 5 + H.Use2(a0, a0);
            }
            Pair p6 = H.MakePair(null, a0);
            try
            {
                if (H.Rnd(2) == 0)
                {
                    Pair p7 = H.MakePair(H.Make(22), a0);
                    try
                    {
                        x1 = H.Make(64);
                        H.Sort();
                    }
                    catch (Exception)
                    {
                        x1 = Array.Find(H.Pairs, H.Find).Item1;
                        x1 = a0;
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Next();
                    a0 = (H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? H.Pass(H.Make(53)) : H.Func()));
                }
                else
                {
                    sum = sum * 5 + H.Use(a0);
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        x3 = H.Make(sum & 63);
                        for (int i9 = 0; i9 < 2; i9++)
                        {
                            sum = sum * 5 + H.Use(p6.B);
                            p6 = H.MakePair(p6.B, H.Make(53));
                            Pair p10 = H.MakePair(H.Make(sum & 63), a0);
                            sum = sum * 5 + H.Use(x1);
                            p10 = H.MakePair(a0, H.Make(19));
                        }
                        object x11 = (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63));
                        object x12 = a0;
                        H.Next();
                    }
                }
                H.Act();
            }
            catch (E1)
            {
                GC.WaitForPendingFinalizers();
                for (int i13 = 0; i13 < 3; i13++)
                {
                    p6 = H.MakePair(x1, H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? x3 : x2));
                    Pair p14 = H.MakePair(x1, x3);
                    object x15 = H.Make(sum & 63);
                    a0 = H.Make(sum & 63);
                }
                sum = sum * 5 + H.Use(x2);
            }
            Array.Sort(H.Two, H.Cmp);
            C2.Touch();
            sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(79) : H.Make(86)));
            p6 = H.MakePair(x3, x1);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    H.Direct();
                    H.Direct();
                }
                H.Next();
            }
            catch (E1)
            {
                a0 = x1;
                sum = sum * 5 + H.Use(x2);
            }
            H.Direct();
            for (int i6 = 0; i6 < 2; i6++)
            {
                try
                {
                    C3.Touch();
                    H.Next();
                }
                catch (E1)
                {
                    object x7 = x2;
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                C13.Touch();
            }
            a0 = H.Make(sum & 63);
            if (H.Rnd(2) == 0)
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(x1);
                        try
                        {
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), Array.Find(H.Pairs, H.Find).Item1);
                                a0 = x2;
                                Pair p9 = H.MakePair(H.Make(57), x2);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            try
                            {
                                H.Next();
                            }
                            catch (E1)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x1, H.Func());
                            }
                            H.Next();
                            object x10 = H.Pass(H.Make(sum & 63));
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use(x3);
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                    }
                    else
                    {
                        Pair p11 = H.MakePair(H.Make(sum & 63), a0);
                        Pair p12 = H.MakePair(H.Func(), x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2)
                {
                    object x13 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                catch (Exception) when (H.Use(x2) != 24)
                {
                    sum = sum * 5 + H.Use(a0);
                    H.Sort();
                    sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                }
                H.Next();
                break;
            }
            else
            {
                x2 = H.Func();
                H.Next();
            }
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x1);
            C12.Touch();
            object x5 = H.Make(96);
            sum = sum * 5 + H.Use(a0);
            GC.Collect();
            sum = sum * 5 + H.Use2(H.Func(), H.Func());
            for (int i6 = 0; i6 < 3; i6++)
            {
                sum = sum * 5 + H.Use(x5);
                H.Next();
                object x7 = H.Pass(H.Pass(x2));
            }
        }
        sum = sum * 5 + H.Use2(x3, a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                a0 = H.Func();
                C9.Touch();
            }
            catch (E1)
            {
                H.Next();
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(2));
            }
            H.Direct();
            try
            {
                Pair p3 = H.MakePair(H.Make(35), a0);
                try
                {
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        for (int i4 = 0; i4 < 3; i4++)
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x6 = H.Make(98);
                                H.Direct();
                            }
                            sum = sum * 5 + H.Use2(a0, H.Func());
                            try
                            {
                                p3 = H.MakePair(x1, H.Make(sum & 63));
                                x1 = H.Make(50);
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        GC.Collect();
                    }
                    finally
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use(x1);
                    H.Direct();
                }
                catch (Exception) when (H.Use(x1) != 46)
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(a0);
                    }
                    object x7 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    throw;
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x1);
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            x1 = x1;
                            break;
                        }
                        else
                        {
                            object x9 = H.Make(sum & 63);
                            object x10 = H.Pass(H.Make(sum & 63));
                        }
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        x1 = H.Func();
                        GC.WaitForPendingFinalizers();
                    }
                    sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                }
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
            finally
            {
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                x1 = H.Make(43);
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            object x11 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(H.Func(), null);
            H.Direct();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(2) == 0)
            {
                try
                {
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(59)) : H.Func())), H.Pass((H.Rnd(2) == 0 ? null : H.Make(sum & 63))));
                    H.Direct();
                }
                catch (E2)
                {
                    try
                    {
                        try
                        {
                            a0 = Array.Find(H.Pairs, H.Find).Item1;
                            a0 = a0;
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, a0);
                                C2.Touch();
                                Pair p3 = H.MakePair(H.Make(82), x1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use2(a0, a0);
                            }
                            H.Next();
                            H.Act();
                        }
                        catch (E2)
                        {
                            a0 = H.Pass(x1);
                            for (int i4 = 0; i4 < 2; i4++)
                            {
                                x1 = H.Make(sum & 63);
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            sum = sum * 5 + H.Use2(null, H.Make(19));
                        }
                        C12.Touch();
                    }
                    finally
                    {
                        if (H.Rnd(3) == 0)
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                object x6 = H.Make(74);
                                H.Act();
                                Array.Sort(H.Two, H.Cmp);
                                GC.Collect();
                            }
                            sum = sum * 5 + H.Use(a0);
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                a0 = a0;
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(1)));
                    }
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                catch (Exception) when (H.Use(x1) != 56)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
                object x8 = H.Make(58);
            }
            else
            {
                H.Next();
                object x9 = Array.Find(H.Pairs, H.Find).Item1;
            }
            Pair p10 = H.MakePair(H.Func(), x1);
            Pair p11 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : H.Func()), a0);
            object x12 = H.Make(sum & 63);
            p11 = H.MakePair(a0, x1);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
        }
        sum = sum * 5 + H.Use2(H.Make(63), a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            sum = sum * 5 + H.Use(a0);
            for (int i5 = 0; i5 < 2; i5++)
            {
                try
                {
                    C5.Touch();
                }
                catch (E1)
                {
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x3);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x2);
                    throw;
                }
                try
                {
                    sum = sum * 5 + H.Use(x2);
                    object x6 = H.Make(53);
                    object x7 = H.Make(16);
                }
                catch (E2)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x3);
                }
                H.Direct();
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        H.Next();
                        x3 = H.Pass(H.Make(sum & 63));
                        H.Sort();
                    }
                    catch (E2)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                H.Sort();
                            }
                            finally
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Pair p8 = H.MakePair(H.Make(12), a0);
                                sum = sum * 5 + H.Use(x2);
                            }
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                a0 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? null : H.Make(55)) : H.Make(sum & 63));
                                H.Direct();
                            }
                        }
                        x2 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x1, H.Make(76));
                    }
                    GC.WaitForPendingFinalizers();
                    x2 = H.Make(78);
                    x2 = H.Make(98);
                }
                object x10 = H.Make(64);
                Array.Sort(H.Two, H.Cmp);
            }
            sum = sum * 5 + H.Use(a0);
            H.Direct();
            Pair p11 = H.MakePair(H.Make(63), x1);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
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
                    Pair p5 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : H.Make(11)), x3);
                    if (H.Rnd(2) == 0)
                    {
                        p5 = H.MakePair(x3, H.Pass(a0));
                        sum = sum * 5 + H.Use(x1);
                        object x6 = H.Func();
                        break;
                    }
                    sum = sum * 5 + H.Use2(x2, x1);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                    x3 = H.Make(61);
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                object x7 = H.Make(sum & 63);
            }
            catch (InvalidOperationException)
            {
                try
                {
                    GC.Collect();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1) when (H.Use(x3) != 13)
                {
                    Pair p8 = H.MakePair(H.Make(56), x1);
                    sum = sum * 5 + H.Use(x3);
                    throw;
                }
                catch (Exception)
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            try
                            {
                                Pair p9 = H.MakePair(H.Make(sum & 63), a0);
                                a0 = x1;
                                Pair p10 = H.MakePair(H.Pass(H.Make(38)), x3);
                            }
                            catch (InvalidOperationException)
                            {
                                Pair p11 = H.MakePair(H.Pass(x1), x3);
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63)));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                                C5.Touch();
                            }
                            finally
                            {
                                object x12 = a0;
                                H.Act();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Act();
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(13), H.Make(sum & 63));
                                object x13 = H.Pass(H.Make(36));
                                x13 = H.Make(sum & 63);
                                H.Act();
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 8)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use2(x1, H.Make(3));
                                throw;
                            }
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(86));
                            sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(46)));
                        }
                        catch (Exception) when (H.Use(x1) != 48)
                        {
                            object x14 = H.Pass(H.Pass(H.Make(74)));
                            object x15 = H.Make(36);
                            sum = sum * 5 + H.Use(x3);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    else
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                    }
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                    throw;
                }
                H.Next();
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception) when (H.Use(x3) != 18)
            {
                H.Sort();
                sum = sum * 5 + H.Use(x2);
            }
            H.Sort();
            H.Act();
            GC.Collect();
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Pass(H.Make(97)));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                a0 = Array.Find(H.Pairs, H.Find).Item1;
                H.Next();
            }
            finally
            {
                Array.Sort(H.Two, H.Cmp);
                try
                {
                    H.Direct();
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            object x3 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                            object x4 = H.Pass(x1);
                            a0 = a0;
                            H.Direct();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                x1 = H.Func();
                                object x5 = H.Make(75);
                                H.Next();
                            }
                            catch (E2)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(16)), H.Func());
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use2(H.Func(), x1);
                        }
                        else
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(x1, a0);
                                object x6 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(H.Make(23), H.Pass(H.Make(sum & 63)));
                        a0 = H.Func();
                        x1 = a0;
                    }
                    object x7 = H.Make(92);
                    sum = sum * 5 + H.Use(x1);
                }
                sum = sum * 5 + H.Use(a0);
            }
            GC.WaitForPendingFinalizers();
            object x8 = Array.Find(H.Pairs, H.Find).Item1;
            x8 = H.Make(87);
            sum = sum * 5 + H.Use(x8);
            object x9 = H.Make(60);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(a0);
            }
            else
            {
                Pair p4 = H.MakePair(H.Make(sum & 63), a0);
                object x5 = H.Make(sum & 63);
            }
            try
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    object x7 = H.Make(95);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    sum = sum * 5 + H.Use(a0);
                }
                H.Act();
            }
            catch (Exception)
            {
                x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                sum = sum * 5 + H.Use2(x1, a0);
                sum = sum * 5 + H.Use(x2);
            }
            Array.Sort(H.Two, H.Cmp);
            try
            {
                Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                if (H.Rnd(3) == 0)
                {
                    object x9 = null;
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                a0 = H.Make(97);
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                            }
                        }
                        try
                        {
                            x1 = H.Make(sum & 63);
                            if (H.Rnd(2) == 0)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(p8.B);
                                x1 = H.Pass(H.Make(46));
                                break;
                            }
                            Pair p10 = H.MakePair(a0, x9);
                            C2.Touch();
                        }
                        catch (E1)
                        {
                            H.Sort();
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Make(64), H.Make(98));
                        }
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        try
                        {
                            try
                            {
                                x2 = H.Func();
                                H.Direct();
                                H.Next();
                                H.Act();
                            }
                            catch (InvalidOperationException) when (H.Use(x1) != 50)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                object x11 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x2);
                            }
                            GC.WaitForPendingFinalizers();
                            GC.WaitForPendingFinalizers();
                        }
                        catch (Exception)
                        {
                            C11.Touch();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Act();
                        sum = sum * 5 + H.Use(p8.A);
                        sum = sum * 5 + H.Use(p8.B);
                        throw;
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x9);
                        sum = sum * 5 + H.Use(x9);
                    }
                }
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            finally
            {
                object x12 = H.Make(28);
                sum = sum * 5 + H.Use2(H.Pass(H.Make(62)), H.Make(sum & 63));
                sum = sum * 5 + H.Use(a0);
            }
            Array.Sort(H.Two, H.Cmp);
            Pair p13 = H.MakePair(H.Make(35), a0);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            x2 = a0;
            if (H.Rnd(2) == 0)
            {
                x1 = H.Make(71);
                sum = sum * 5 + H.Use(x1);
                break;
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
        }
        sum = sum * 5 + H.Use2(H.Make(90), H.Pass(H.Make(75)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            a0 = H.Make(97);
            H.Direct();
            sum = sum * 5 + H.Use2(x1, H.Func());
            H.Next();
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            GC.Collect();
            if (H.Rnd(2) == 0)
            {
                try
                {
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (InvalidOperationException) when (H.Use(a0) != 2)
                {
                    H.Direct();
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        object x3 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                    }
                    catch (E2)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            Array.Sort(H.Two, H.Cmp);
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Act();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    try
                    {
                        try
                        {
                            object x4 = a0;
                            x4 = H.Make(6);
                            Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(a0);
                            object x6 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                        x1 = H.Func();
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x1);
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                object x7 = H.Make(94);
                Pair p8 = H.MakePair(H.Pass(H.Make(6)), a0);
                break;
            }
            else
            {
                sum = sum * 5 + H.Use(x1);
                GC.Collect();
            }
            object x9 = H.Pass(H.Make(sum & 63));
            a0 = H.Make(sum & 63);
            a0 = null;
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                try
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        object x3 = x1;
                    }
                    finally
                    {
                        try
                        {
                            C13.Touch();
                            GC.Collect();
                        }
                        catch (InvalidOperationException)
                        {
                            Pair p4 = H.MakePair(H.Make(sum & 63), x1);
                            Pair p5 = H.MakePair(H.Make(2), a0);
                            sum = sum * 5 + H.Use(x1);
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        try
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                                object x6 = H.Make(sum & 63);
                                H.Act();
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 21)
                            {
                                Pair p7 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                                sum = sum * 5 + H.Use2(x1, H.Make(97));
                            }
                            sum = sum * 5 + H.Use(x1);
                            H.Sort();
                        }
                        catch (InvalidOperationException)
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? a0 : H.Make(sum & 63)), H.Pass(H.Pass(x1)));
                                x1 = a0;
                                a0 = x1;
                                Array.Sort(H.Two, H.Cmp);
                                object x9 = H.Func();
                            }
                            object x10 = H.Make(92);
                            sum = sum * 5 + H.Use2(a0, H.Make(55));
                        }
                        object x11 = H.Make(sum & 63);
                        GC.Collect();
                    }
                    catch (Exception)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    H.Next();
                    H.Sort();
                }
                catch (E2)
                {
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception) when (H.Use(x1) != 29)
                {
                    a0 = H.Func();
                    sum = sum * 5 + H.Use(a0);
                }
            }
            else
            {
                H.Act();
            }
            object x12 = a0;
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x12);
            H.Act();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                object x5 = x2;
                try
                {
                    x3 = x5;
                    object x6 = H.Func();
                }
                catch (InvalidOperationException)
                {
                    H.Next();
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                object x7 = a0;
                                object x8 = H.Make(sum & 63);
                                H.Direct();
                            }
                            finally
                            {
                                H.Sort();
                                object x9 = H.Make(56);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Act();
                            sum = sum * 5 + H.Use(x3);
                        }
                    }
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(14)), x1);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x2);
                }
                Pair p10 = H.MakePair(H.Make(sum & 63), a0);
                return sum;
            }
            try
            {
                a0 = (H.Rnd(2) == 0 ? H.Make(87) : null);
            }
            finally
            {
                for (int i11 = 0; i11 < 3; i11++)
                {
                    for (int i12 = 0; i12 < 3; i12++)
                    {
                        x1 = H.Make(sum & 63);
                        try
                        {
                            Pair p13 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(63)), a0);
                            GC.Collect();
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Func()));
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Act();
                        Pair p14 = H.MakePair(H.Make(24), x1);
                    }
                    object x15 = H.Pass(H.Make(17));
                    sum = sum * 5 + H.Use(x3);
                    Array.Sort(H.Two, H.Cmp);
                }
                x3 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
            }
            H.Act();
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Make(77);
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
            Pair p16 = H.MakePair(H.Make(35), x3);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Direct();
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            C4.Touch();
                        }
                    }
                    H.Act();
                }
                finally
                {
                    object x4 = H.Func();
                    sum = sum * 5 + H.Use(x1);
                }
                H.Act();
                Array.Sort(H.Two, H.Cmp);
                H.Next();
                for (int i5 = 0; i5 < 2; i5++)
                {
                    a0 = H.Make(sum & 63);
                    object x6 = H.Pass(H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x1);
                    object x7 = H.Make(sum & 63);
                }
                if (H.Rnd(2) == 0)
                {
                    x1 = H.Make(63);
                    H.Sort();
                }
            }
            Array.Sort(H.Two, H.Cmp);
            x1 = H.Func();
            Pair p8 = H.MakePair(x1, x1);
            sum = sum * 5 + H.Use(p8.A);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Sort();
            for (int i3 = 0; i3 < 2; i3++)
            {
                H.Next();
                for (int i4 = 0; i4 < 3; i4++)
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        object x5 = H.Make(3);
                        try
                        {
                            object x6 = H.Func();
                            try
                            {
                                Pair p7 = H.MakePair(H.Make(11), x6);
                                object x8 = null;
                                H.Direct();
                            }
                            catch (E1)
                            {
                                x1 = H.Make(16);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x9 = H.Make(2);
                                GC.Collect();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                H.Next();
                                Pair p10 = H.MakePair(H.Make(80), x5);
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use2(x5, H.Make(sum & 63));
                        }
                        H.Sort();
                        H.Direct();
                    }
                    catch (Exception)
                    {
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    try
                    {
                        a0 = H.Make(26);
                        try
                        {
                            object x11 = H.Pass(H.Make(sum & 63));
                            H.Sort();
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                        }
                        x1 = (H.Rnd(2) == 0 ? a0 : a0);
                        GC.Collect();
                    }
                    catch (Exception)
                    {
                        a0 = H.Make(sum & 63);
                        object x12 = a0;
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    Pair p13 = H.MakePair(x1, x1);
                    p13 = H.MakePair(a0, a0);
                }
                object x14 = a0;
                sum = sum * 5 + H.Use2(x14, H.Make(3));
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use(x1);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x1);
            H.Direct();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            if (H.Rnd(2) == 0)
            {
                Pair p5 = H.MakePair(H.Func(), x1);
                Pair p6 = H.MakePair(H.Make(15), x3);
                continue;
            }
            if (H.Rnd(2) == 0)
            {
                try
                {
                    try
                    {
                        GC.WaitForPendingFinalizers();
                        H.Sort();
                    }
                    finally
                    {
                        try
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                a0 = H.Func();
                                C6.Touch();
                                sum = sum * 5 + H.Use(x3);
                                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                                Pair p9 = H.MakePair(x1, x3);
                            }
                            try
                            {
                                H.Act();
                                x2 = a0;
                            }
                            catch (E2)
                            {
                                object x10 = H.Make(sum & 63);
                                object x11 = x1;
                                sum = sum * 5 + H.Use(x2);
                            }
                            C5.Touch();
                            H.Direct();
                        }
                        catch (E2)
                        {
                            a0 = Array.Find(H.Pairs, H.Find).Item1;
                            for (int i12 = 0; i12 < 3; i12++)
                            {
                                Pair p13 = H.MakePair(H.Make(27), x2);
                                object x14 = (H.Rnd(2) == 0 ? x3 : H.Pass(a0));
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        object x15 = H.Make(34);
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, null);
                    }
                    GC.WaitForPendingFinalizers();
                    object x16 = H.Make(sum & 63);
                    H.Sort();
                }
                catch (Exception)
                {
                    x1 = H.Make(5);
                    GC.Collect();
                    sum = sum * 5 + H.Use2(x3, H.Make(66));
                }
                C5.Touch();
                Array.Sort(H.Two, H.Cmp);
                object x17 = Array.Find(H.Pairs, H.Find).Item1;
                continue;
            }
            if (H.Rnd(2) == 0)
            {
                GC.Collect();
                x2 = H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(20))));
                Array.Sort(H.Two, H.Cmp);
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            try
            {
                try
                {
                    object x5 = Array.Find(H.Pairs, H.Find).Item1;
                    try
                    {
                        object x6 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                        object x7 = H.Make(7);
                        C7.Touch();
                        H.Act();
                    }
                    catch (InvalidOperationException) when (H.Use(x2) != 31)
                    {
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                            object x9 = H.Make(78);
                        }
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Sort();
                    H.Sort();
                }
                catch (E1) when (H.Use(x1) != 4)
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception) when (H.Use(x1) != 43)
                {
                    try
                    {
                        x2 = H.Make(sum & 63);
                    }
                    catch (E2)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                }
                H.Next();
                H.Next();
            }
            catch (E2) when (H.Use(x3) != 31)
            {
                GC.WaitForPendingFinalizers();
                x2 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use2(H.Make(80), H.Make(75));
            }
            catch (Exception)
            {
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use(x1);
            }
            GC.WaitForPendingFinalizers();
            H.Sort();
            sum = sum * 5 + H.Use(x1);
            x1 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : a0);
            a0 = Array.Find(H.Pairs, H.Find).Item1;
            Pair p10 = H.MakePair((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? x3 : x2) : Array.Find(H.Pairs, H.Find).Item1), x2);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            GC.Collect();
            sum = sum * 5 + H.Use(a0);
            GC.Collect();
            try
            {
                sum = sum * 5 + H.Use(a0);
            }
            catch (E2) when (H.Use(x1) != 18)
            {
                object x4 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                for (int i5 = 0; i5 < 3; i5++)
                {
                    x2 = H.Pass(H.Make(sum & 63));
                    if (H.Rnd(2) == 0)
                    {
                        H.Next();
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            object x6 = H.Make(1);
                            object x7 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        H.Direct();
                        x1 = x2;
                    }
                    else
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1)));
                            if (H.Rnd(3) == 0)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(H.Make(16), H.Pass(H.Make(73)));
                            }
                            else
                            {
                                H.Next();
                                GC.WaitForPendingFinalizers();
                            }
                            C12.Touch();
                        }
                        catch (E1)
                        {
                            Pair p8 = H.MakePair(H.Make(68), x1);
                            C5.Touch();
                            sum = sum * 5 + H.Use2(x1, H.Make(19));
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    object x9 = H.Pass(H.Pass(H.Make(sum & 63)));
                    sum = sum * 5 + H.Use2(x1, x9);
                }
                sum = sum * 5 + H.Use(x2);
                throw;
            }
            C14.Touch();
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use2(null, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))));
            Array.Sort(H.Two, H.Cmp);
            for (int i4 = 0; i4 < 2; i4++)
            {
                if (H.Rnd(2) == 0)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        try
                        {
                            GC.WaitForPendingFinalizers();
                            GC.Collect();
                        }
                        finally
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                H.Sort();
                                object x6 = H.Func();
                                H.Next();
                            }
                            catch (Exception) when (H.Use(x2) != 3)
                            {
                                Pair p7 = H.MakePair(H.Make(sum & 63), x2);
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception) when (H.Use(x2) != 38)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        GC.Collect();
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(68), x1);
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1) when (H.Use(a0) != 34)
                            {
                                object x8 = H.Make(40);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(66)), H.Make(63));
                                throw;
                            }
                            H.Direct();
                            a0 = H.Make(47);
                            x1 = H.Func();
                        }
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? x2 : H.Pass(H.Make(sum & 63))));
                                object x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x9);
                            }
                            catch (InvalidOperationException)
                            {
                                Pair p10 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
                                sum = sum * 5 + H.Use2(x2, x1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(H.Make(46), x1);
                                x1 = a0;
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                    }
                    x1 = H.Make(sum & 63);
                    Pair p11 = H.MakePair(a0, a0);
                }
                C5.Touch();
                sum = sum * 5 + H.Use(x2);
            }
            GC.WaitForPendingFinalizers();
            C6.Touch();
            H.Next();
            Pair p12 = H.MakePair(H.Make(sum & 63), x2);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F36(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                GC.Collect();
            }
            catch (InvalidOperationException)
            {
                Pair p3 = H.MakePair(H.Make(93), a0);
                sum = sum * 5 + H.Use2(H.Make(51), H.Make(83));
            }
            a0 = H.Pass(H.Make(79));
            try
            {
                sum = sum * 5 + H.Use(x1);
            }
            catch (E1)
            {
                object x4 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : x1);
                sum = sum * 5 + H.Use2(a0, a0);
            }
            catch (Exception)
            {
                object x5 = H.Make(15);
                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(86) : H.Make(44)));
                sum = sum * 5 + H.Use(x1);
            }
            x1 = H.Make(sum & 63);
            Pair p6 = H.MakePair(H.Make(16), x1);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(a0, H.Pass(H.Func()));
            try
            {
                try
                {
                    H.Next();
                    object x4 = H.Func();
                    GC.Collect();
                    H.Direct();
                }
                catch (E2)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(a0, H.Make(52));
                }
                GC.Collect();
                for (int i5 = 0; i5 < 2; i5++)
                {
                    GC.WaitForPendingFinalizers();
                    Pair p6 = H.MakePair(H.Make(sum & 63), x2);
                    object x7 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                    x1 = H.Make(sum & 63);
                }
                H.Sort();
            }
            catch (E2)
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                        try
                        {
                            x1 = H.Make(sum & 63);
                            GC.Collect();
                        }
                        finally
                        {
                            Pair p8 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                            if (H.Rnd(3) == 0)
                            {
                                x2 = H.Make(sum & 63);
                                H.Next();
                            }
                            else
                            {
                                a0 = null;
                                object x9 = x2;
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                    }
                    C0.Touch();
                    Array.Sort(H.Two, H.Cmp);
                    GC.WaitForPendingFinalizers();
                }
                catch (Exception)
                {
                    H.Direct();
                    GC.Collect();
                    sum = sum * 5 + H.Use(x1);
                }
                sum = sum * 5 + H.Use2(a0, H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func())));
            }
            catch (Exception) when (H.Use(x1) != 2)
            {
                GC.Collect();
                sum = sum * 5 + H.Use2(H.Func(), a0);
            }
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            x1 = (H.Rnd(2) == 0 ? H.Make(57) : H.Make(11));
        }
        sum = sum * 5 + H.Use2(a0, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                try
                {
                    Pair p5 = H.MakePair(H.Pass(H.Make(96)), x2);
                    Pair p6 = H.MakePair(H.Make(72), x3);
                }
                finally
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(a0, H.Make(41));
                }
                GC.Collect();
            }
            else
            {
                sum = sum * 5 + H.Use(x1);
                if (H.Rnd(2) == 0)
                {
                    H.Next();
                    continue;
                }
                else
                {
                    try
                    {
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            C9.Touch();
                            H.Act();
                            try
                            {
                                x1 = H.Make(59);
                                Pair p8 = H.MakePair(H.Pass(H.Make(49)), a0);
                                H.Next();
                            }
                            catch (E2)
                            {
                                x1 = H.Pass(x3);
                                object x9 = (H.Rnd(2) == 0 ? H.Make(25) : H.Func());
                                sum = sum * 5 + H.Use2(x2, H.Make(97));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use2(H.Make(38), H.Make(45));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            x2 = a0;
                        }
                        C11.Touch();
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (E2) when (H.Use(a0) != 34)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use2(a0, H.Make(55));
                    }
                    catch (Exception)
                    {
                        object x10 = Array.Find(H.Pairs, H.Find).Item1;
                        object x11 = null;
                        sum = sum * 5 + H.Use2(x1, H.Func());
                    }
                    GC.WaitForPendingFinalizers();
                }
            }
            Pair p12 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), a0);
            sum = sum * 5 + H.Use2(H.Make(75), x1);
            object x13 = H.Pass(H.Make(60));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Func());
            C6.Touch();
            sum = sum * 5 + H.Use(x1);
            try
            {
                if (H.Rnd(2) == 0)
                {
                    object x5 = H.Make(61);
                    continue;
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2)
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(x2);
                                C13.Touch();
                                continue;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            Pair p7 = H.MakePair(H.Pass(H.Make(11)), x1);
                            continue;
                        }
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x1);
                            continue;
                        }
                        else
                        {
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                H.Direct();
                                H.Next();
                                C0.Touch();
                            }
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        H.Act();
                        sum = sum * 5 + H.Use2(x1, x2);
                        sum = sum * 5 + H.Use2(x2, H.Make(98));
                        throw;
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? null : H.Func()) : H.Func()));
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                    object x9 = x3;
                    sum = sum * 5 + H.Use2(H.Make(24), H.Pass(H.Make(72)));
                    sum = sum * 5 + H.Use(x9);
                }
                sum = sum * 5 + H.Use2(x3, H.Make(80));
            }
            catch (Exception)
            {
                Pair p10 = H.MakePair(H.Make(86), a0);
                object x11 = null;
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(96)), a0);
                a0 = a0;
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                H.Act();
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            sum = sum * 5 + H.Use2(x1, H.Func());
            Pair p3 = H.MakePair(H.Make(sum & 63), x1);
            object x4 = (H.Rnd(2) == 0 ? H.Func() : null);
        }
        sum = sum * 5 + H.Use2(x1, null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                if (H.Rnd(2) == 0)
                {
                    H.Act();
                    try
                    {
                        H.Act();
                        Pair p3 = H.MakePair(H.Make(sum & 63), a0);
                        H.Direct();
                    }
                    finally
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.WaitForPendingFinalizers();
                    break;
                }
            }
            catch (E2)
            {
                H.Direct();
                sum = sum * 5 + H.Use2(x1, H.Make(8));
            }
            catch (Exception)
            {
                object x4 = H.Func();
                a0 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            if (H.Rnd(2) == 0)
            {
                GC.Collect();
                continue;
            }
            H.Next();
            sum = sum * 5 + H.Use(x1);
            if (H.Rnd(3) == 0)
            {
                object x5 = H.Make(sum & 63);
                if (H.Rnd(2) == 0)
                {
                    object x6 = a0;
                    if (H.Rnd(3) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(63)), H.Make(52));
                            break;
                        }
                    }
                }
            }
            else
            {
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            try
            {
                sum = sum * 5 + H.Use(a0);
                object x7 = H.Func();
                H.Next();
            }
            catch (E1) when (H.Use(x1) != 16)
            {
                Pair p8 = H.MakePair(H.Pass(H.Pass(H.Make(77))), a0);
                sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : Array.Find(H.Pairs, H.Find).Item1));
                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Pass(H.Make(91)))), null);
            }
            H.Act();
        }
        sum = sum * 5 + H.Use2(H.Make(8), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                x1 = (H.Rnd(2) == 0 ? H.Make(15) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(63)));
                Pair p6 = H.MakePair(H.Make(18), x3);
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use(x3);
            }
            object x7 = H.Func();
            H.Direct();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(91));
            x2 = H.Make(42);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = x2;
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    object x6 = x5;
                    x2 = Array.Find(H.Pairs, H.Find).Item1;
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        Pair p8 = H.MakePair(H.Make(70), a0);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x3);
                        try
                        {
                            object x9 = H.Func();
                            C14.Touch();
                            sum = sum * 5 + H.Use2(x2, H.Make(54));
                            H.Sort();
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use(x5);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                        }
                    }
                }
                Pair p10 = H.MakePair((H.Rnd(2) == 0 ? x2 : Array.Find(H.Pairs, H.Find).Item1), x1);
                try
                {
                    H.Next();
                }
                catch (E1)
                {
                    x3 = H.Make(sum & 63);
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use2(null, H.Make(54));
                        sum = sum * 5 + H.Use2(x3, x1);
                        return sum;
                    }
                    sum = sum * 5 + H.Use2(x2, H.Func());
                }
                catch (Exception)
                {
                    Pair p11 = H.MakePair(H.Make(22), p10.A);
                    object x12 = H.Make(23);
                    sum = sum * 5 + H.Use(x2);
                }
                H.Sort();
            }
            C8.Touch();
            if (H.Rnd(2) == 0)
            {
                object x13 = x1;
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x5);
                    object x14 = H.Func();
                }
                else
                {
                    for (int i15 = 0; i15 < 3; i15++)
                    {
                        sum = sum * 5 + H.Use2(H.Make(62), (H.Rnd(2) == 0 ? H.Pass(H.Func()) : H.Make(sum & 63)));
                        Pair p16 = H.MakePair(H.Make(37), x5);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    H.Direct();
                }
                GC.WaitForPendingFinalizers();
            }
            x1 = H.Make(63);
            x2 = H.Pass(H.Pass(H.Make(sum & 63)));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                try
                {
                    object x5 = H.Make(91);
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x5);
                        continue;
                    }
                    H.Sort();
                    H.Next();
                }
                catch (InvalidOperationException)
                {
                    if (H.Rnd(2) == 0)
                    {
                        Array.Sort(H.Two, H.Cmp);
                    }
                    else
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(a0, H.Func());
                            x2 = H.Func();
                            Pair p6 = H.MakePair(H.Make(sum & 63), x3);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x2, x2);
                                GC.WaitForPendingFinalizers();
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Next();
                    }
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        x2 = a0;
                        Pair p8 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                        Pair p9 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : H.Pass((H.Rnd(2) == 0 ? H.Make(92) : H.Make(48)))), x1);
                        H.Sort();
                    }
                    sum = sum * 5 + H.Use2(H.Make(39), H.Pass(a0));
                }
                catch (Exception)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x3);
                    throw;
                }
                H.Sort();
            }
            else
            {
                H.Direct();
            }
            sum = sum * 5 + H.Use2(x3, x1);
            Array.Sort(H.Two, H.Cmp);
            object x10 = x3;
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(a0);
            a0 = H.Make(49);
            sum = sum * 5 + H.Use(a0);
            try
            {
                sum = sum * 5 + H.Use(x1);
            }
            catch (E2)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    H.Next();
                    try
                    {
                        object x6 = H.Pass(H.Make(74));
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                a0 = H.Func();
                                sum = sum * 5 + H.Use(x3);
                                Pair p7 = H.MakePair(H.Make(sum & 63), x6);
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 30)
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception) when (H.Use(x2) != 40)
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                                sum = sum * 5 + H.Use(x2);
                            }
                            GC.Collect();
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        a0 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? H.Pass(H.Make(53)) : H.Pass(H.Make(sum & 63)))), H.Make(44));
                    }
                    catch (Exception)
                    {
                        for (int i9 = 0; i9 < 3; i9++)
                        {
                            sum = sum * 5 + H.Use(a0);
                            object x10 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                            object x11 = H.Func();
                        }
                        sum = sum * 5 + H.Use2(x2, H.Make(42));
                    }
                    H.Act();
                    GC.Collect();
                }
                sum = sum * 5 + H.Use(x1);
            }
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use2(x1, a0);
                break;
            }
            else
            {
                for (int i12 = 0; i12 < 2; i12++)
                {
                    object x13 = x3;
                    try
                    {
                        try
                        {
                            object x14 = H.Func();
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), x2);
                        }
                        catch (Exception) when (H.Use(x2) != 25)
                        {
                            x2 = H.Make(77);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception) when (H.Use(x13) != 41)
                        {
                            Pair p15 = H.MakePair(H.Make(sum & 63), x3);
                            sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Func() : H.Make(23)));
                            throw;
                        }
                        x13 = H.Make(sum & 63);
                        object x16 = H.Make(33);
                    }
                    catch (InvalidOperationException)
                    {
                        H.Act();
                        sum = sum * 5 + H.Use(x2);
                    }
                    C2.Touch();
                    Pair p17 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                    H.Direct();
                }
            }
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                H.Next();
            }
            finally
            {
                x3 = H.Make(15);
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            H.Sort();
            x2 = Array.Find(H.Pairs, H.Find).Item1;
            x1 = H.Make(47);
            try
            {
                sum = sum * 5 + H.Use2(H.Make(47), H.Make(2));
                Pair p7 = H.MakePair(H.Pass(H.Pass(H.Make(90))), x3);
            }
            catch (InvalidOperationException)
            {
                object x8 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : null));
            }
            C2.Touch();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            x2 = H.Func();
            Pair p4 = H.MakePair(H.Pass(H.Make(6)), x1);
            x2 = H.Make(sum & 63);
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        try
                        {
                            object x5 = H.Make(93);
                            x5 = H.Make(35);
                            a0 = H.Make(13);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                GC.Collect();
                            }
                            catch (E2)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use2(H.Func(), Array.Find(H.Pairs, H.Find).Item1);
                            }
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(x2, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                            }
                            sum = sum * 5 + H.Use2(p4.A, H.Func());
                        }
                        H.Next();
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                H.Act();
                            }
                            catch (E1)
                            {
                                H.Act();
                                Pair p6 = H.MakePair(x2, x1);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                Pair p7 = H.MakePair(H.Make(sum & 63), a0);
                                object x8 = H.Make(sum & 63);
                                H.Act();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                                H.Act();
                                sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Pass((H.Rnd(2) == 0 ? H.Make(44) : H.Make(55))) : H.Make(96)));
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(41) : H.Make(sum & 63)), Array.Find(H.Pairs, H.Find).Item1);
                        }
                        else
                        {
                            GC.Collect();
                        }
                        GC.WaitForPendingFinalizers();
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), H.Make(63));
                    }
                }
                else
                {
                    Pair p9 = H.MakePair(H.Make(29), x1);
                    sum = sum * 5 + H.Use(x2);
                }
                H.Act();
                continue;
            }
            Pair p10 = H.MakePair(H.Pass(null), p4.A);
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Make(81)), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            a0 = H.Func();
            if (H.Rnd(2) == 0)
            {
                for (int i3 = 0; i3 < 2; i3++)
                {
                    x1 = H.Make(7);
                    sum = sum * 5 + H.Use(x1);
                    Pair p4 = H.MakePair(H.Make(95), a0);
                    sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? a0 : null)));
                    C7.Touch();
                }
                continue;
            }
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(x1);
            }
            a0 = H.Func();
            object x5 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(x5, H.Make(35));
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                if (H.Rnd(3) == 0)
                {
                    for (int i3 = 0; i3 < 2; i3++)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        for (int i4 = 0; i4 < 3; i4++)
                        {
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                H.Sort();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                a0 = H.Make(99);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x1, null);
                                throw;
                            }
                            GC.Collect();
                        }
                        x1 = a0;
                    }
                }
                H.Direct();
            }
            catch (E2)
            {
                try
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        sum = sum * 5 + H.Use(a0);
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            sum = sum * 5 + H.Use(x1);
                            H.Act();
                            object x7 = H.Pass(H.Make(sum & 63));
                            Array.Sort(H.Two, H.Cmp);
                            object x8 = H.Make(sum & 63);
                        }
                        object x9 = H.Func();
                        object x10 = H.Make(sum & 63);
                        C3.Touch();
                    }
                    sum = sum * 5 + H.Use(x1);
                    H.Sort();
                }
                catch (Exception) when (H.Use(a0) != 36)
                {
                    sum = sum * 5 + H.Use(x1);
                    object x11 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    object x12 = a0;
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(a0);
                }
                Pair p13 = H.MakePair(x1, a0);
                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
            }
            a0 = H.Make(1);
            object x14 = (H.Rnd(2) == 0 ? H.Pass(H.Make(75)) : H.Make(36));
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x1);
            x1 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.WaitForPendingFinalizers();
            a0 = (H.Rnd(2) == 0 ? H.Make(25) : H.Make(sum & 63));
            for (int i5 = 0; i5 < 2; i5++)
            {
                Array.Sort(H.Two, H.Cmp);
                x2 = H.Pass(H.Pass(x2));
            }
            sum = sum * 5 + H.Use2(x3, H.Make(21));
            x2 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use2(x1, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            a0 = H.Make(28);
            a0 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x3);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(80));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.Collect();
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    H.Act();
                    C9.Touch();
                    break;
                }
                sum = sum * 5 + H.Use2(H.Pass(H.Make(96)), H.Make(48));
                break;
            }
            else
            {
                object x5 = H.Make(sum & 63);
            }
            Pair p6 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? H.Func() : x1)), x2);
            H.Next();
            sum = sum * 5 + H.Use(a0);
            C13.Touch();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(sum & 63);
            try
            {
                try
                {
                    object x6 = H.Make(sum & 63);
                    object x7 = x6;
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                sum = sum * 5 + H.Use(x2);
                                x3 = H.Make(sum & 63);
                            }
                            x1 = H.Make(sum & 63);
                        }
                        finally
                        {
                            if (H.Rnd(3) == 0)
                            {
                                a0 = H.Make(45);
                            }
                            sum = sum * 5 + H.Use(x3);
                        }
                        GC.WaitForPendingFinalizers();
                        x3 = H.Make(68);
                        x1 = x5;
                    }
                    else
                    {
                        Pair p9 = H.MakePair(H.Pass(H.Make(59)), x5);
                        H.Next();
                    }
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                catch (Exception)
                {
                    H.Act();
                    sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), H.Pass(H.Make(sum & 63)));
                }
                Array.Sort(H.Two, H.Cmp);
                H.Direct();
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                sum = sum * 5 + H.Use2(x3, H.Make(25));
                throw;
            }
            GC.Collect();
            sum = sum * 5 + H.Use(x5);
            H.Next();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.Collect();
            sum = sum * 5 + H.Use(x3);
            object x5 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
            Pair p6 = H.MakePair(H.Make(sum & 63), x2);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        try
                        {
                            try
                            {
                                Pair p7 = H.MakePair(H.Make(sum & 63), a0);
                                H.Next();
                            }
                            catch (E1)
                            {
                                x1 = a0;
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            C7.Touch();
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                            }
                            finally
                            {
                                Pair p9 = H.MakePair(x2, a0);
                                sum = sum * 5 + H.Use(x3);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Sort();
                        }
                        finally
                        {
                            try
                            {
                                x1 = x1;
                                H.Direct();
                                x2 = H.Make(sum & 63);
                            }
                            finally
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use2(H.Make(99), H.Pass((H.Rnd(2) == 0 ? H.Make(20) : H.Func())));
                        }
                        H.Next();
                        try
                        {
                            a0 = H.Make(78);
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E2)
                        {
                            x2 = H.Pass(H.Func());
                            object x10 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(a0, H.Func());
                        }
                        catch (Exception)
                        {
                            try
                            {
                                Pair p11 = H.MakePair(H.Make(sum & 63), x3);
                                object x12 = H.Make(sum & 63);
                                H.Next();
                            }
                            catch (E2)
                            {
                                x1 = H.Make(85);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception) when (H.Use(a0) != 10)
                            {
                                H.Sort();
                                x3 = H.Make(31);
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(47)), H.Make(sum & 63));
                        }
                        H.Next();
                        x3 = H.Make(61);
                        Pair p13 = H.MakePair(H.Make(64), x3);
                    }
                    H.Direct();
                }
            }
            catch (Exception)
            {
                Pair p14 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
                sum = sum * 5 + H.Use2(x1, H.Make(80));
            }
            a0 = H.Pass(H.Pass(H.Func()));
            Array.Sort(H.Two, H.Cmp);
            Pair p15 = H.MakePair((H.Rnd(2) == 0 ? H.Make(53) : H.Make(44)), x1);
            object x16 = (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(sum & 63)));
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x16);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            try
            {
                object x4 = a0;
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(x2);
                        a0 = H.Make(sum & 63);
                        break;
                    }
                    else
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            object x5 = H.Make(77);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (E1)
                        {
                            try
                            {
                                GC.Collect();
                                x4 = H.Func();
                                object x6 = H.Make(77);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x4);
                                H.Direct();
                                sum = sum * 5 + H.Use(x2);
                            }
                            GC.WaitForPendingFinalizers();
                            try
                            {
                                H.Next();
                            }
                            catch (Exception) when (H.Use(x4) != 22)
                            {
                                x2 = null;
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Act();
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(1)), H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            a0 = H.Pass(H.Func());
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                    }
                    C13.Touch();
                    C4.Touch();
                }
                catch (InvalidOperationException)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(H.Func(), a0);
                    throw;
                }
                H.Next();
            }
            catch (InvalidOperationException) when (H.Use(a0) != 27)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                object x7 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(H.Make(20), x1);
                throw;
            }
            H.Act();
            GC.Collect();
            sum = sum * 5 + H.Use(a0);
            object x8 = H.Make(93);
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            try
            {
                x1 = H.Make(sum & 63);
                try
                {
                    Pair p3 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(H.Make(79)) : H.Func()), x1);
                }
                catch (InvalidOperationException) when (H.Use(x1) != 34)
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(a0, a0);
                        try
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                x1 = H.Make(1);
                                Pair p4 = H.MakePair(H.Make(sum & 63), x1);
                                GC.Collect();
                            }
                            catch (Exception)
                            {
                                object x5 = H.Make(sum & 63);
                                Pair p6 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                                sum = sum * 5 + H.Use2(H.Func(), Array.Find(H.Pairs, H.Find).Item1);
                            }
                            H.Direct();
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(79));
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(a0);
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            catch (Exception)
                            {
                                a0 = a0;
                                sum = sum * 5 + H.Use(x1);
                            }
                            Pair p7 = H.MakePair(H.Func(), a0);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(x1, H.Make(74));
                            sum = sum * 5 + H.Use2(a0, H.Func());
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(a0);
                        H.Next();
                    }
                    catch (Exception)
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use2(H.Pass(x1), H.Make(25));
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                GC.Collect();
            }
            catch (Exception)
            {
                Pair p8 = H.MakePair(H.Make(34), a0);
                Pair p9 = H.MakePair(H.Make(sum & 63), x1);
                sum = sum * 5 + H.Use2(H.Func(), H.Make(0));
            }
            C12.Touch();
            H.Direct();
            x1 = H.Pass(H.Make(38));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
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
                        Pair p3 = H.MakePair(x1, a0);
                    }
                    catch (E2) when (H.Use(a0) != 35)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), null);
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(H.Make(88), a0);
                    }
                    C12.Touch();
                    try
                    {
                        try
                        {
                            object x4 = a0;
                            x1 = H.Make(11);
                            GC.Collect();
                        }
                        catch (Exception) when (H.Use(x1) != 36)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                        }
                        catch (Exception)
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use2(H.Make(32), H.Make(sum & 63));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Next();
                        x1 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(26) : H.Make(64)) : H.Make(sum & 63)) : H.Make(sum & 63));
                        H.Next();
                    }
                    catch (E2)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            H.Next();
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(68));
                                sum = sum * 5 + H.Use2(a0, H.Make(68));
                            }
                            catch (InvalidOperationException)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            try
                            {
                                H.Sort();
                                GC.WaitForPendingFinalizers();
                                GC.Collect();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x1, H.Func());
                            }
                            GC.Collect();
                            break;
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(x1) != 2)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        object x5 = H.Pass(H.Pass(x1));
                        sum = sum * 5 + H.Use(x1);
                    }
                }
                else
                {
                    GC.WaitForPendingFinalizers();
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(36)), x1);
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                    }
                }
                H.Direct();
            }
            finally
            {
                x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : a0));
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), null);
            }
            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(50)));
            sum = sum * 5 + H.Use(x1);
            H.Direct();
        }
        sum = sum * 5 + H.Use2(a0, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            object x3 = H.Make(sum & 63);
            try
            {
                try
                {
                    H.Act();
                    Pair p4 = H.MakePair(H.Make(sum & 63), x3);
                }
                finally
                {
                    Array.Sort(H.Two, H.Cmp);
                    if (H.Rnd(2) == 0)
                    {
                        C6.Touch();
                        H.Direct();
                    }
                    sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
            finally
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    a0 = a0;
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(a0));
                }
                try
                {
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x3);
                            if (H.Rnd(2) == 0)
                            {
                                H.Direct();
                            }
                            else
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Direct();
                            }
                            finally
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            H.Direct();
                            H.Sort();
                        }
                        catch (E1)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                                object x6 = H.Make(sum & 63);
                                H.Next();
                            }
                            catch (E1)
                            {
                                Pair p7 = H.MakePair(H.Make(sum & 63), x1);
                                Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Pair p9 = H.MakePair(H.Make(sum & 63), a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            object x10 = H.Make(41);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x3);
                        GC.Collect();
                    }
                    catch (Exception) when (H.Use(x3) != 4)
                    {
                        object x11 = H.Pass(x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    x3 = H.Make(sum & 63);
                    H.Act();
                }
                finally
                {
                    C10.Touch();
                    x1 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Sort();
                sum = sum * 5 + H.Use(a0);
            }
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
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
