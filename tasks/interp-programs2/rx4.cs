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
            a0 = H.Make(70);
            try
            {
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                sum = sum * 5 + H.Use2(H.Make(82), H.Func());
                sum = sum * 5 + H.Use(x2);
            }
            try
            {
                object x4 = H.Pass(H.Pass(x1));
                sum = sum * 5 + H.Use2(H.Func(), Array.Find(H.Pairs, H.Find).Item1);
                H.Direct();
            }
            finally
            {
                try
                {
                    H.Direct();
                    H.Direct();
                    C1.Touch();
                }
                catch (E1)
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        object x6 = (H.Rnd(2) == 0 ? H.Pass(H.Make(23)) : H.Make(75));
                        if (H.Rnd(2) == 0)
                        {
                            a0 = H.Pass(H.Make(sum & 63));
                            x1 = H.Make(sum & 63);
                        }
                        else
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                x2 = Array.Find(H.Pairs, H.Find).Item1;
                                Pair p8 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
                            }
                            if (H.Rnd(3) == 0)
                            {
                                object x9 = H.Make(20);
                                sum = sum * 5 + H.Use(x2);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x10 = H.Make(sum & 63);
                            }
                        }
                        sum = sum * 5 + H.Use2(H.Pass(x2), null);
                    }
                    sum = sum * 5 + H.Use2(a0, x1);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
                GC.Collect();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
            }
            sum = sum * 5 + H.Use2(H.Make(37), H.Func());
            sum = sum * 5 + H.Use2(x2, H.Func());
            Pair p11 = H.MakePair(H.Make(sum & 63), x1);
            H.Act();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    object x7 = (H.Rnd(2) == 0 ? H.Make(98) : (H.Rnd(2) == 0 ? x1 : H.Make(77)));
                    try
                    {
                        try
                        {
                            object x8 = x2;
                        }
                        catch (E2) when (H.Use(a0) != 21)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x3);
                                x3 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Func() : H.Make(55)));
                                C1.Touch();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(19));
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x2, H.Make(14));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Direct();
                                C9.Touch();
                            }
                            else
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(x7, H.Make(sum & 63));
                            }
                            sum = sum * 5 + H.Use(x7);
                        }
                        GC.Collect();
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            C1.Touch();
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Pass(H.Pass(H.Make(84)))));
                            H.Act();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(29));
                        }
                        catch (Exception)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            Pair p9 = H.MakePair(H.Func(), x3);
                            sum = sum * 5 + H.Use(x7);
                        }
                        C6.Touch();
                    }
                    catch (E1) when (H.Use(x2) != 40)
                    {
                        C7.Touch();
                        x3 = (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        object x10 = H.Make(sum & 63);
                        x2 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Pass(H.Make(19)))), Array.Find(H.Pairs, H.Find).Item1);
                    }
                    H.Act();
                    GC.Collect();
                }
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use(x2);
            }
            sum = sum * 5 + H.Use(x3);
            x3 = H.Make(3);
            H.Next();
            H.Next();
            object x11 = H.Func();
            H.Direct();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            x2 = H.Make(82);
            if (H.Rnd(2) == 0)
            {
                Pair p5 = H.MakePair(x2, x3);
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use(a0);
                            a0 = x1;
                            object x6 = H.Pass(H.Make(sum & 63));
                        }
                    }
                    finally
                    {
                        object x7 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(null, H.Pass(H.Make(31)));
                    }
                    continue;
                }
                sum = sum * 5 + H.Use(a0);
            }
            else
            {
                for (int i8 = 0; i8 < 3; i8++)
                {
                    a0 = x2;
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x2);
                    if (H.Rnd(2) == 0)
                    {
                        for (int i9 = 0; i9 < 2; i9++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                                object x10 = H.Make(sum & 63);
                            }
                            H.Next();
                            try
                            {
                                H.Act();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(x2, null);
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Sort();
                        }
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(a0);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                Pair p11 = H.MakePair(x1, x2);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                        }
                        sum = sum * 5 + H.Use(x3);
                        continue;
                    }
                }
                Pair p12 = H.MakePair(H.Make(sum & 63), x3);
            }
            x2 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            C2.Touch();
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        for (int i4 = 0; i4 < 3; i4++)
                        {
                            H.Sort();
                            object x5 = H.Make(sum & 63);
                            C1.Touch();
                            try
                            {
                                object x6 = H.Pass(x1);
                            }
                            catch (E1) when (H.Use(a0) != 36)
                            {
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x5, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                            }
                            H.Next();
                        }
                        GC.WaitForPendingFinalizers();
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                a0 = H.Func();
                                break;
                            }
                            object x7 = H.Make(37);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(x1);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(98));
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                    }
                    x1 = x1;
                    continue;
                }
                return sum;
            }
            try
            {
                if (H.Rnd(3) == 0)
                {
                    a0 = H.Make(38);
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                        sum = sum * 5 + H.Use2(H.Make(12), H.Make(sum & 63));
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            try
                            {
                                object x9 = H.Func();
                                object x10 = H.Make(0);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                H.Next();
                                Pair p11 = H.MakePair(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            H.Direct();
                            object x12 = H.Make(sum & 63);
                            H.Act();
                        }
                        catch (Exception)
                        {
                            H.Act();
                            H.Direct();
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.Collect();
                    }
                }
                else
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                }
                sum = sum * 5 + H.Use2(a0, H.Func());
                sum = sum * 5 + H.Use(x1);
                H.Direct();
            }
            catch (E2)
            {
                C7.Touch();
                H.Act();
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(a0, H.Func());
                sum = sum * 5 + H.Use2(a0, H.Make(29));
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            object x13 = H.Make(sum & 63);
            x13 = H.Make(sum & 63);
            a0 = (H.Rnd(2) == 0 ? a0 : x1);
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(x1, H.Make(7));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Pass(H.Make(sum & 63));
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    try
                    {
                        object x6 = H.Pass(x4);
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use(x2);
                        try
                        {
                            try
                            {
                                H.Sort();
                            }
                            catch (Exception) when (H.Use(x1) != 37)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                GC.Collect();
                                x2 = H.Make(51);
                            }
                            H.Next();
                            GC.WaitForPendingFinalizers();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), x4);
                            }
                            catch (InvalidOperationException) when (H.Use(x4) != 54)
                            {
                                Pair p9 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x1, H.Pass(x1));
                                sum = sum * 5 + H.Use2(x1, H.Make(91));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(a0, a0);
                            throw;
                        }
                        H.Act();
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Next();
                    H.Next();
                    Pair p10 = H.MakePair(H.Make(21), x2);
                    H.Next();
                    H.Next();
                }
                sum = sum * 5 + H.Use(a0);
                H.Act();
            }
            catch (E1)
            {
                H.Next();
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            C4.Touch();
            sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Pass(H.Make(94)) : H.Make(2)));
            x2 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(x3, H.Func());
            Array.Sort(H.Two, H.Cmp);
            try
            {
                H.Direct();
                sum = sum * 5 + H.Use(x3);
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(x2, H.Make(29));
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception)
            {
                GC.Collect();
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(82)))), a0);
                sum = sum * 5 + H.Use(x2);
            }
            GC.Collect();
            object x5 = H.Make(92);
            for (int i6 = 0; i6 < 2; i6++)
            {
                H.Next();
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        x2 = H.Make(16);
                    }
                    try
                    {
                        Pair p7 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                        H.Direct();
                    }
                    catch (E2)
                    {
                        try
                        {
                            try
                            {
                                Pair p8 = H.MakePair(null, x2);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(x1, x1);
                            }
                            GC.WaitForPendingFinalizers();
                            x2 = a0;
                            sum = sum * 5 + H.Use2(x2, H.Make(0));
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(x5);
                            sum = sum * 5 + H.Use2(x3, x3);
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception) when (H.Use(x3) != 9)
                {
                    H.Act();
                    sum = sum * 5 + H.Use2(a0, H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1)));
                }
                catch (Exception)
                {
                    x2 = H.Make(90);
                    sum = sum * 5 + H.Use(x5);
                }
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x1 : H.Make(56)), H.Pass(H.Func()));
            }
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use2(x3, H.Make(18));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                a0 = x1;
                C8.Touch();
                H.Act();
                C13.Touch();
            }
            catch (E2) when (H.Use(a0) != 12)
            {
                C2.Touch();
                sum = sum * 5 + H.Use(a0);
            }
            Pair p3 = H.MakePair(H.Pass(a0), a0);
            try
            {
                H.Sort();
                GC.WaitForPendingFinalizers();
            }
            catch (E1)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    a0 = H.Func();
                    GC.WaitForPendingFinalizers();
                    H.Act();
                }
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                                a0 = H.Pass(H.Make(37));
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(18));
                            }
                            Pair p6 = H.MakePair(a0, x1);
                        }
                        catch (E2)
                        {
                            a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(38));
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception) when (H.Use(x1) != 3)
                        {
                            H.Sort();
                            Pair p7 = H.MakePair(H.Make(76), x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        a0 = H.Func();
                        try
                        {
                            try
                            {
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x8, H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                                H.Act();
                            }
                            finally
                            {
                                H.Next();
                                p3 = H.MakePair(p3.B, x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        catch (Exception)
                        {
                            H.Act();
                            object x9 = H.Make(44);
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    x1 = a0;
                }
                finally
                {
                    object x10 = H.Func();
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                H.Next();
                object x11 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
            }
            H.Direct();
            object x12 = a0;
            sum = sum * 5 + H.Use(p3.A);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x3);
            sum = sum * 5 + H.Use(a0);
            Pair p5 = H.MakePair(H.Make(22), x1);
            object x6 = H.Make(sum & 63);
            for (int i7 = 0; i7 < 3; i7++)
            {
                for (int i8 = 0; i8 < 2; i8++)
                {
                    object x9 = H.Func();
                    x9 = H.Pass(H.Pass(H.Func()));
                    p5 = H.MakePair(x9, H.Func());
                    try
                    {
                        H.Direct();
                    }
                    finally
                    {
                        object x10 = null;
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(51)), H.Make(sum & 63));
                    }
                    H.Act();
                    object x11 = H.Make(sum & 63);
                }
                x3 = x6;
                Array.Sort(H.Two, H.Cmp);
                H.Direct();
            }
            p5 = H.MakePair(x3, H.Make(sum & 63));
            x2 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Pass(H.Pass(H.Make(29)));
            Pair p6 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(8)), x5);
            try
            {
                object x7 = a0;
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(x5);
                    x2 = H.Func();
                    continue;
                }
                else
                {
                    object x8 = x2;
                    for (int i9 = 0; i9 < 3; i9++)
                    {
                        H.Next();
                        try
                        {
                            GC.Collect();
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(x8);
                            throw;
                        }
                        try
                        {
                            H.Direct();
                            H.Next();
                        }
                        catch (Exception) when (H.Use(x5) != 50)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            H.Sort();
                            sum = sum * 5 + H.Use(x5);
                            throw;
                        }
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x5);
                    }
                }
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                sum = sum * 5 + H.Use(a0);
                H.Act();
                sum = sum * 5 + H.Use(x5);
            }
            C0.Touch();
            try
            {
                H.Direct();
                if (H.Rnd(2) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            for (int i10 = 0; i10 < 2; i10++)
                            {
                                object x11 = H.Pass(H.Make(sum & 63));
                                H.Next();
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            sum = sum * 5 + H.Use(x3);
                        }
                        else
                        {
                            try
                            {
                                C4.Touch();
                                H.Next();
                            }
                            finally
                            {
                                p6 = H.MakePair(p6.A, H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(x3, H.Make(37));
                            }
                            H.Sort();
                            GC.Collect();
                        }
                    }
                }
                H.Direct();
            }
            catch (E1) when (H.Use(x3) != 30)
            {
                H.Direct();
                x5 = null;
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
            }
            catch (Exception)
            {
                x1 = H.Make(5);
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            object x12 = H.Make(78);
            p6 = H.MakePair(x5, H.Make(95));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                Array.Sort(H.Two, H.Cmp);
                object x5 = H.Func();
                H.Next();
            }
            catch (InvalidOperationException)
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    try
                    {
                        a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(a0, H.Make(25));
                    }
                    catch (Exception) when (H.Use(x1) != 42)
                    {
                        sum = sum * 5 + H.Use2(a0, null);
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Direct();
                                object x7 = a0;
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                            }
                            else
                            {
                                x2 = H.Make(sum & 63);
                            }
                            return sum;
                        }
                        else
                        {
                            try
                            {
                                C9.Touch();
                                H.Act();
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 9)
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), x3);
                                sum = sum * 5 + H.Use2(x3, H.Pass(H.Make(sum & 63)));
                            }
                            catch (Exception)
                            {
                                Pair p9 = H.MakePair(H.Make(sum & 63), x3);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use(a0);
                        }
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    x2 = (H.Rnd(2) == 0 ? H.Make(33) : H.Make(58));
                    sum = sum * 5 + H.Use(a0);
                    object x10 = H.Pass(H.Make(sum & 63));
                }
                sum = sum * 5 + H.Use(x3);
            }
            GC.WaitForPendingFinalizers();
            H.Sort();
            a0 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            x1 = H.Func();
            if (H.Rnd(3) == 0)
            {
                a0 = H.Make(sum & 63);
            }
            else
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                if (H.Rnd(3) == 0)
                {
                    Pair p5 = H.MakePair(H.Make(86), x1);
                }
            }
            for (int i6 = 0; i6 < 3; i6++)
            {
                try
                {
                    try
                    {
                        try
                        {
                            x2 = H.Make(20);
                            H.Next();
                            try
                            {
                                H.Next();
                            }
                            catch (E1) when (H.Use(x2) != 60)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(35)), x2);
                            }
                            catch (Exception) when (H.Use(x1) != 10)
                            {
                                x1 = H.Make(sum & 63);
                                object x7 = a0;
                                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            H.Direct();
                        }
                        catch (E2) when (H.Use(x2) != 41)
                        {
                            object x8 = H.Pass(a0);
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(27));
                        }
                        catch (Exception)
                        {
                            H.Act();
                            H.Sort();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                    }
                    catch (Exception)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use2(H.Make(59), H.Make(11));
                        throw;
                    }
                    H.Sort();
                    x1 = (H.Rnd(2) == 0 ? x1 : H.Pass(H.Make(sum & 63)));
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1) when (H.Use(a0) != 58)
                {
                    x3 = Array.Find(H.Pairs, H.Find).Item1;
                    x2 = H.Make(57);
                    sum = sum * 5 + H.Use(x3);
                }
                catch (Exception)
                {
                    H.Direct();
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(H.Make(99), x1);
                }
                H.Next();
                Pair p9 = H.MakePair(H.Func(), x1);
                sum = sum * 5 + H.Use2(H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1)), H.Make(sum & 63));
                Pair p10 = H.MakePair(H.Pass(H.Make(sum & 63)), x3);
                p9 = H.MakePair(a0, H.Make(20));
            }
            x2 = H.Func();
            GC.WaitForPendingFinalizers();
            Pair p11 = H.MakePair(H.Pass(x3), x3);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x3);
            try
            {
                Array.Sort(H.Two, H.Cmp);
                for (int i5 = 0; i5 < 2; i5++)
                {
                    H.Direct();
                    GC.Collect();
                    object x6 = H.Make(73);
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        object x8 = Array.Find(H.Pairs, H.Find).Item1;
                        try
                        {
                            GC.WaitForPendingFinalizers();
                            try
                            {
                                sum = sum * 5 + H.Use(x3);
                                object x9 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(72))) : H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x8);
                                C0.Touch();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(x8);
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use2(x6, x8);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use2(H.Make(40), H.Make(55));
                            object x10 = H.Make(62);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            H.Direct();
                            H.Direct();
                            sum = sum * 5 + H.Use2(H.Make(63), (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(84) : H.Make(sum & 63)) : H.Make(sum & 63)));
                        }
                        H.Act();
                        H.Sort();
                        object x11 = H.Func();
                        Pair p12 = H.MakePair(H.Pass(H.Func()), a0);
                    }
                    H.Act();
                }
                Pair p13 = H.MakePair(H.Make(sum & 63), x1);
                GC.Collect();
            }
            catch (E2) when (H.Use(x3) != 43)
            {
                object x14 = H.Make(51);
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                object x15 = H.Pass(H.Func());
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(a0);
            }
            H.Act();
            sum = sum * 5 + H.Use2(x1, a0);
            H.Next();
            Pair p16 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(38))), a0);
            H.Sort();
        }
        sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : x2));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
            }
            else
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    try
                    {
                        x1 = H.Make(20);
                        sum = sum * 5 + H.Use2(H.Make(73), H.Make(53));
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(32));
                        }
                    }
                    catch (InvalidOperationException)
                    {
                        try
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                x2 = x1;
                                Pair p8 = H.MakePair(H.Make(sum & 63), x1);
                                GC.Collect();
                            }
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                object x10 = H.Func();
                                H.Next();
                                x2 = H.Func();
                            }
                            H.Next();
                        }
                        catch (InvalidOperationException) when (H.Use(x1) != 40)
                        {
                            x3 = H.Pass(H.Make(sum & 63));
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            for (int i11 = 0; i11 < 3; i11++)
                            {
                                object x12 = null;
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                x2 = x12;
                                a0 = (H.Rnd(2) == 0 ? H.Make(67) : H.Make(94));
                                Pair p13 = H.MakePair(H.Func(), x12);
                            }
                            object x14 = x1;
                            sum = sum * 5 + H.Use2(H.Make(48), H.Func());
                        }
                        GC.WaitForPendingFinalizers();
                        C1.Touch();
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? x1 : H.Func()));
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x2);
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(a0, a0);
                    C6.Touch();
                    sum = sum * 5 + H.Use2(x3, null);
                }
                x1 = a0;
            }
            object x15 = (H.Rnd(2) == 0 ? a0 : H.Make(sum & 63));
            x3 = H.Make(sum & 63);
            object x16 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use(x3);
            GC.Collect();
            object x17 = H.Pass(H.Func());
        }
        sum = sum * 5 + H.Use2(x1, H.Make(67));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                try
                {
                    for (int i3 = 0; i3 < 2; i3++)
                    {
                        a0 = H.Make(74);
                        x1 = H.Func();
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            H.Next();
                            x1 = a0;
                        }
                    }
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        object x6 = H.Make(96);
                        object x7 = H.Pass(H.Make(45));
                    }
                    if (H.Rnd(3) == 0)
                    {
                        object x8 = H.Make(89);
                        if (H.Rnd(3) == 0)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            a0 = H.Make(40);
                            return sum;
                        }
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    for (int i9 = 0; i9 < 3; i9++)
                    {
                        for (int i10 = 0; i10 < 2; i10++)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Make(17)));
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.WaitForPendingFinalizers();
                            try
                            {
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                                a0 = H.Make(37);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(a0);
                                a0 = H.Func();
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Direct();
                            H.Act();
                            a0 = a0;
                        }
                        H.Act();
                        x1 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : H.Make(sum & 63));
                        x1 = H.Pass(H.Make(sum & 63));
                        a0 = H.Make(sum & 63);
                    }
                    sum = sum * 5 + H.Use2(a0, H.Make(77));
                    sum = sum * 5 + H.Use2(a0, H.Func());
                }
                H.Next();
                Array.Sort(H.Two, H.Cmp);
                H.Sort();
            }
            finally
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
            }
            sum = sum * 5 + H.Use(a0);
            GC.Collect();
            object x11 = a0;
            C12.Touch();
            object x12 = H.Make(72);
            H.Direct();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(0));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Direct();
            object x3 = H.Make(sum & 63);
            H.Next();
            try
            {
                sum = sum * 5 + H.Use(x1);
                try
                {
                    object x4 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x3);
                }
                finally
                {
                    object x5 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                    try
                    {
                        GC.Collect();
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            try
                            {
                                x3 = H.Pass(H.Make(sum & 63));
                                Pair p7 = H.MakePair(H.Make(67), x5);
                            }
                            catch (InvalidOperationException)
                            {
                                GC.Collect();
                                a0 = H.Pass(H.Make(80));
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                a0 = H.Make(16);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            C0.Touch();
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                object x9 = H.Make(83);
                                x9 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                            }
                        }
                        sum = sum * 5 + H.Use(x3);
                        H.Direct();
                    }
                    catch (Exception)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
                H.Next();
            }
            finally
            {
                H.Next();
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
            }
            sum = sum * 5 + H.Use(a0);
            object x10 = H.Make(sum & 63);
            object x11 = x3;
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = a0;
            if (H.Rnd(2) == 0)
            {
                object x5 = H.Make(sum & 63);
            }
            Pair p6 = H.MakePair(H.Func(), x4);
            Array.Sort(H.Two, H.Cmp);
            x2 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x1 : H.Pass(H.Pass(H.Make(92)))), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                x1 = H.Pass(H.Make(sum & 63));
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    x1 = H.Make(26);
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        C0.Touch();
                        GC.WaitForPendingFinalizers();
                    }
                    catch (E2) when (H.Use(x1) != 45)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(86)));
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(H.Make(25), H.Make(21));
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(H.Make(92), H.Make(49));
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                catch (Exception)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                }
                for (int i4 = 0; i4 < 3; i4++)
                {
                    try
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(47)), H.Pass(H.Make(sum & 63)));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception) when (H.Use(x1) != 4)
                            {
                                H.Sort();
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(sum & 63))), H.Make(25));
                            }
                            C12.Touch();
                            H.Next();
                            object x5 = H.Make(sum & 63);
                            H.Act();
                        }
                        finally
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x1);
                        H.Next();
                    }
                    catch (E2)
                    {
                        Pair p6 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? x1 : H.Make(11))), x1);
                        p6 = H.MakePair(a0, H.Make(32));
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                    x1 = H.Pass(H.Make(sum & 63));
                }
            }
            C14.Touch();
            GC.Collect();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = H.Pass(H.Make(sum & 63));
            try
            {
                sum = sum * 5 + H.Use(x1);
                try
                {
                    try
                    {
                        for (int i3 = 0; i3 < 2; i3++)
                        {
                            Pair p4 = H.MakePair(H.Make(23), x1);
                            try
                            {
                                H.Sort();
                                Pair p5 = H.MakePair(H.Func(), a0);
                            }
                            finally
                            {
                                x1 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            if (H.Rnd(3) == 0)
                            {
                                p4 = H.MakePair(a0, H.Make(98));
                            }
                            else
                            {
                                H.Sort();
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                    }
                    catch (E1) when (H.Use(a0) != 16)
                    {
                        try
                        {
                            object x6 = H.Pass(null);
                            H.Next();
                            C4.Touch();
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(x1);
                            H.Sort();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(72));
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(69) : null));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    GC.WaitForPendingFinalizers();
                    C8.Touch();
                }
                catch (E1)
                {
                    a0 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? a0 : x1) : H.Make(sum & 63));
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(H.Func(), H.Make(31));
                }
                catch (Exception) when (H.Use(x1) != 12)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(x1, a0);
                }
                H.Act();
                H.Sort();
            }
            catch (InvalidOperationException) when (H.Use(x1) != 24)
            {
                H.Act();
                object x7 = H.Make(73);
                sum = sum * 5 + H.Use2(x1, null);
            }
            catch (Exception)
            {
                object x8 = H.Make(97);
                sum = sum * 5 + H.Use2(x1, H.Make(0));
            }
            H.Next();
            sum = sum * 5 + H.Use(x1);
            H.Act();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(a0);
            x2 = H.Func();
            try
            {
                try
                {
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                                a0 = H.Make(sum & 63);
                                a0 = x1;
                                sum = sum * 5 + H.Use(a0);
                            }
                            Pair p7 = H.MakePair(H.Func(), a0);
                        }
                        object x8 = H.Make(99);
                        H.Direct();
                        if (H.Rnd(3) == 0)
                        {
                            Pair p9 = H.MakePair(H.Make(57), a0);
                            Pair p10 = H.MakePair(x8, x2);
                            Array.Sort(H.Two, H.Cmp);
                            continue;
                        }
                        else
                        {
                            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                            H.Direct();
                        }
                        x2 = Array.Find(H.Pairs, H.Find).Item1;
                    }
                    Pair p11 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                    H.Act();
                    H.Act();
                }
                finally
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(38) : H.Make(75)));
                }
                H.Next();
                object x12 = Array.Find(H.Pairs, H.Find).Item1;
                Array.Sort(H.Two, H.Cmp);
                H.Act();
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use(x1);
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
            }
            x2 = x2;
            object x13 = H.Make(80);
            H.Direct();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            sum = sum * 5 + H.Use(a0);
            Array.Sort(H.Two, H.Cmp);
            H.Sort();
            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(66));
            Pair p5 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : x3), x1);
        }
        sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Make(44) : H.Pass(H.Make(74))));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Direct();
            if (H.Rnd(2) == 0)
            {
                try
                {
                    try
                    {
                        a0 = H.Make(78);
                    }
                    catch (E1)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                object x3 = (H.Rnd(2) == 0 ? null : H.Make(45));
                                H.Direct();
                            }
                            finally
                            {
                                C0.Touch();
                                Pair p4 = H.MakePair(H.Make(61), a0);
                                sum = sum * 5 + H.Use2(H.Make(26), H.Make(54));
                            }
                        }
                        else
                        {
                            C0.Touch();
                            sum = sum * 5 + H.Use(x1);
                        }
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1)));
                    }
                    H.Next();
                }
                finally
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(61));
                        object x6 = H.Pass(H.Pass(H.Func()));
                        sum = sum * 5 + H.Use(a0);
                        object x7 = H.Pass(H.Pass(H.Make(2)));
                    }
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Act();
            }
            H.Direct();
            GC.Collect();
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = (H.Rnd(2) == 0 ? H.Func() : H.Make(69));
            a0 = H.Make(56);
            H.Next();
            if (H.Rnd(2) == 0)
            {
                a0 = H.Make(19);
            }
            else
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use(x3);
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        x3 = H.Make(sum & 63);
                        try
                        {
                            H.Act();
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E2)
                        {
                            object x5 = a0;
                            a0 = H.Make(71);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                object x6 = H.Func();
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(49)), H.Make(sum & 63));
                            }
                            else
                            {
                                object x7 = (H.Rnd(2) == 0 ? x1 : x1);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    catch (Exception)
                    {
                        object x8 = x3;
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                Pair p9 = H.MakePair(H.Make(sum & 63), x1);
            }
        }
        sum = sum * 5 + H.Use2(x1, null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Func();
            sum = sum * 5 + H.Use2(H.Func(), Array.Find(H.Pairs, H.Find).Item1);
            x2 = H.Make(sum & 63);
            try
            {
                sum = sum * 5 + H.Use(a0);
            }
            catch (E1)
            {
                H.Next();
                sum = sum * 5 + H.Use2(H.Make(54), H.Func());
            }
            catch (Exception)
            {
                x4 = H.Pass(x1);
                sum = sum * 5 + H.Use(x1);
            }
            if (H.Rnd(2) == 0)
            {
                object x5 = (H.Rnd(2) == 0 ? x1 : H.Make(72));
                try
                {
                    H.Sort();
                    x1 = H.Func();
                    H.Next();
                }
                catch (E1)
                {
                    H.Act();
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x5);
                }
                sum = sum * 5 + H.Use(a0);
            }
            GC.Collect();
            Pair p6 = H.MakePair(H.Make(8), x4);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Act();
            try
            {
                try
                {
                    for (int i3 = 0; i3 < 2; i3++)
                    {
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(12));
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Act();
                                Pair p4 = H.MakePair((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63)), x1);
                            }
                            else
                            {
                                GC.WaitForPendingFinalizers();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            try
                            {
                                object x5 = H.Make(34);
                                x5 = null;
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception) when (H.Use(a0) != 32)
                            {
                                a0 = H.Func();
                                sum = sum * 5 + H.Use2(x1, a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            if (H.Rnd(3) == 0)
                            {
                                object x6 = H.Func();
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            else
                            {
                                Pair p7 = H.MakePair(H.Pass(H.Func()), x1);
                            }
                            C12.Touch();
                        }
                        catch (Exception) when (H.Use(x1) != 25)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use2(x1, x1);
                        }
                        C1.Touch();
                        object x8 = H.Pass(H.Make(sum & 63));
                        try
                        {
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                a0 = H.Make(0);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(75)));
                                x8 = H.Func();
                            }
                            try
                            {
                                object x10 = H.Make(8);
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                            GC.WaitForPendingFinalizers();
                        }
                        finally
                        {
                            object x11 = H.Func();
                            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        object x12 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(6) : H.Pass(H.Make(sum & 63))) : H.Func());
                    }
                    a0 = x1;
                }
                catch (E2) when (H.Use(x1) != 39)
                {
                    object x13 = x1;
                    sum = sum * 5 + H.Use(a0);
                }
                H.Act();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1)
            {
                object x14 = H.Pass(H.Make(sum & 63));
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                object x15 = a0;
                sum = sum * 5 + H.Use(a0);
            }
            Array.Sort(H.Two, H.Cmp);
            H.Next();
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(3) == 0)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(x2);
                                object x5 = H.Make(50);
                                GC.Collect();
                                break;
                            }
                            object x6 = H.Func();
                            x6 = H.Pass(H.Make(63));
                            continue;
                        }
                    }
                    catch (E1)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(87));
                                sum = sum * 5 + H.Use(x2);
                                H.Direct();
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(34) : x2), H.Pass(H.Make(94)));
                            }
                        }
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(x2);
                            Array.Sort(H.Two, H.Cmp);
                            Pair p9 = H.MakePair(H.Func(), x2);
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(a0) != 18)
                    {
                        object x10 = H.Make(89);
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(99) : H.Make(sum & 63)));
                    }
                    GC.Collect();
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    }
                    object x11 = H.Make(96);
                    sum = sum * 5 + H.Use2(H.Func(), x11);
                    a0 = H.Make(sum & 63);
                }
                object x12 = H.Make(50);
                object x13 = Array.Find(H.Pairs, H.Find).Item1;
            }
            x1 = H.Func();
            object x14 = H.Make(40);
            H.Direct();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
            for (int i3 = 0; i3 < 3; i3++)
            {
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        a0 = a0;
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    H.Direct();
                }
                else
                {
                    GC.Collect();
                }
                a0 = H.Make(23);
                C5.Touch();
                for (int i4 = 0; i4 < 3; i4++)
                {
                    object x5 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            C1.Touch();
                        }
                        else
                        {
                            object x6 = H.Make(63);
                            try
                            {
                                object x7 = x6;
                                H.Sort();
                            }
                            catch (E2)
                            {
                                a0 = Array.Find(H.Pairs, H.Find).Item1;
                                object x8 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(x6, H.Pass(H.Pass(x6)));
                                throw;
                            }
                            H.Sort();
                        }
                        Pair p9 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                        H.Sort();
                        H.Act();
                    }
                    finally
                    {
                        object x10 = H.Make(7);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                }
                H.Act();
            }
            sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(38)));
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use2(x1, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    if (H.Rnd(3) == 0)
                    {
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                            if (H.Rnd(2) == 0)
                            {
                                H.Sort();
                                x1 = x1;
                            }
                        }
                        if (H.Rnd(2) == 0)
                        {
                            H.Act();
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        else
                        {
                            x1 = H.Make(89);
                        }
                        sum = sum * 5 + H.Use(a0);
                        continue;
                    }
                }
                finally
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            x1 = H.Make(90);
                        }
                        else
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                            }
                        }
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                x1 = H.Func();
                            }
                            Pair p5 = H.MakePair(H.Pass(H.Make(11)), x1);
                            p5 = H.MakePair(a0, H.Make(sum & 63));
                        }
                        catch (E2)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            x1 = H.Pass(H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Act();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        x1 = H.Func();
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x1);
                }
                x1 = H.Func();
                C4.Touch();
                H.Direct();
                sum = sum * 5 + H.Use(a0);
            }
            sum = sum * 5 + H.Use(a0);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
            Pair p6 = H.MakePair(x1, x1);
            a0 = a0;
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(a0, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use(a0);
                x1 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(96)));
                C8.Touch();
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                try
                {
                    object x3 = H.Pass(H.Make(sum & 63));
                    x1 = H.Pass(H.Func());
                }
                catch (E1)
                {
                    try
                    {
                        object x4 = a0;
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                                object x6 = H.Pass(H.Make(sum & 63));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x4);
                            }
                            x1 = H.Make(sum & 63);
                        }
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                                object x9 = H.Make(30);
                            }
                            try
                            {
                                H.Sort();
                                Pair p10 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                                object x11 = H.Make(53);
                            }
                            finally
                            {
                                x1 = H.Make(58);
                                sum = sum * 5 + H.Use2(x4, H.Make(50));
                            }
                            H.Direct();
                            x4 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63));
                            Pair p12 = H.MakePair(H.Make(45), a0);
                        }
                        H.Sort();
                    }
                    finally
                    {
                        x1 = H.Make(55);
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use2(x1, H.Make(32));
                }
                sum = sum * 5 + H.Use(x1);
            }
            H.Sort();
            x1 = H.Make(sum & 63);
            Pair p13 = H.MakePair(H.Func(), x1);
            Pair p14 = H.MakePair(H.Func(), p13.B);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(58) : H.Make(sum & 63)), H.Pass(H.Make(48)));
            for (int i3 = 0; i3 < 2; i3++)
            {
                object x4 = H.Func();
                Pair p5 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                object x6 = a0;
                Array.Sort(H.Two, H.Cmp);
            }
            try
            {
                Pair p7 = H.MakePair(H.Func(), x1);
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            try
            {
                Array.Sort(H.Two, H.Cmp);
                H.Next();
                Array.Sort(H.Two, H.Cmp);
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        a0 = a0;
                    }
                    finally
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(a0);
                            H.Sort();
                        }
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use2(a0, null);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(82)));
                throw;
            }
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            H.Sort();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                sum = sum * 5 + H.Use(x3);
                try
                {
                    x3 = H.Make(36);
                    sum = sum * 5 + H.Use(x1);
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        H.Next();
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Pass(H.Func()) : H.Make(sum & 63)));
                                sum = sum * 5 + H.Use(x3);
                                H.Next();
                            }
                        }
                        else
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x3);
                                GC.WaitForPendingFinalizers();
                                GC.Collect();
                            }
                            finally
                            {
                                object x7 = H.Make(91);
                                object x8 = H.Make(23);
                                sum = sum * 5 + H.Use(a0);
                            }
                            C5.Touch();
                            try
                            {
                                sum = sum * 5 + H.Use2(x2, null);
                                H.Sort();
                                object x9 = H.Make(sum & 63);
                            }
                            catch (InvalidOperationException)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                object x10 = H.Make(sum & 63);
                                object x11 = H.Make(88);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Sort();
                        }
                    }
                    H.Next();
                }
                finally
                {
                    if (H.Rnd(2) == 0)
                    {
                        for (int i12 = 0; i12 < 3; i12++)
                        {
                            object x13 = H.Make(91);
                            GC.Collect();
                            x3 = H.Make(44);
                        }
                    }
                    else
                    {
                        sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
                    }
                    object x14 = H.Make(24);
                    sum = sum * 5 + H.Use(a0);
                }
                x3 = H.Make(61);
                sum = sum * 5 + H.Use2(H.Pass(H.Make(27)), null);
            }
            x2 = H.Pass(H.Make(97));
            x3 = Array.Find(H.Pairs, H.Find).Item1;
            object x15 = Array.Find(H.Pairs, H.Find).Item1;
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(2) == 0)
            {
                for (int i3 = 0; i3 < 2; i3++)
                {
                    Array.Sort(H.Two, H.Cmp);
                    Array.Sort(H.Two, H.Cmp);
                    object x4 = (H.Rnd(2) == 0 ? a0 : x1);
                    try
                    {
                        try
                        {
                            try
                            {
                                H.Sort();
                            }
                            catch (Exception)
                            {
                                x4 = H.Make(21);
                                H.Next();
                                sum = sum * 5 + H.Use(x4);
                            }
                            sum = sum * 5 + H.Use(x4);
                            try
                            {
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                GC.WaitForPendingFinalizers();
                            }
                            finally
                            {
                                object x5 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Make(48) : H.Make(59)));
                                sum = sum * 5 + H.Use(x4);
                            }
                            GC.Collect();
                            C14.Touch();
                        }
                        catch (E1)
                        {
                            try
                            {
                                object x6 = x4;
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                Pair p7 = H.MakePair(H.Make(86), x1);
                                sum = sum * 5 + H.Use2(x4, x1);
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
                        }
                        catch (Exception) when (H.Use(x1) != 54)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                a0 = x4;
                                return sum;
                            }
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                Pair p9 = H.MakePair(H.Func(), x1);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Sort();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                        x4 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x1, x1);
                    }
                    catch (Exception)
                    {
                        H.Act();
                        object x10 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Func()));
                    }
                    H.Sort();
                }
                sum = sum * 5 + H.Use(a0);
                if (H.Rnd(3) == 0)
                {
                    object x11 = a0;
                }
            }
            H.Direct();
            sum = sum * 5 + H.Use(x1);
            object x12 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
            object x13 = (H.Rnd(2) == 0 ? H.Func() : H.Make(9));
        }
        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(4)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(2) == 0)
            {
                x1 = a0;
            }
            sum = sum * 5 + H.Use(x1);
            if (H.Rnd(2) == 0)
            {
                a0 = x1;
                Pair p3 = H.MakePair(H.Make(8), a0);
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    C13.Touch();
                }
                catch (E1)
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(a0);
                            a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func());
                            H.Direct();
                            continue;
                        }
                        for (int i4 = 0; i4 < 3; i4++)
                        {
                            H.Sort();
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(96)), H.Pass(H.Func()));
                            object x5 = Array.Find(H.Pairs, H.Find).Item1;
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                        H.Direct();
                    }
                    catch (InvalidOperationException)
                    {
                        try
                        {
                            H.Next();
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                sum = sum * 5 + H.Use(a0);
                                GC.WaitForPendingFinalizers();
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                                H.Act();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Sort();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            try
                            {
                                object x7 = H.Func();
                                H.Next();
                            }
                            catch (E2)
                            {
                                x1 = H.Pass((H.Rnd(2) == 0 ? a0 : x1));
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                object x8 = H.Make(75);
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(95));
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    C13.Touch();
                    Pair p9 = H.MakePair(H.Func(), x1);
                    sum = sum * 5 + H.Use(x1);
                }
            }
            sum = sum * 5 + H.Use2(a0, H.Make(10));
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(a0, H.Make(28));
            a0 = (H.Rnd(2) == 0 ? H.Make(99) : H.Pass(H.Make(sum & 63)));
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(15)), H.Make(64));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                H.Direct();
                try
                {
                    object x4 = H.Func();
                    sum = sum * 5 + H.Use2(null, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()));
                    H.Act();
                }
                catch (Exception)
                {
                    object x5 = H.Make(7);
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        H.Next();
                        if (H.Rnd(2) == 0)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            object x7 = H.Make(67);
                            if (H.Rnd(3) == 0)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                                continue;
                            }
                            else
                            {
                                object x8 = null;
                                H.Sort();
                            }
                        }
                        else
                        {
                            object x9 = H.Make(15);
                        }
                        try
                        {
                            for (int i10 = 0; i10 < 3; i10++)
                            {
                                object x11 = H.Make(sum & 63);
                                H.Next();
                                sum = sum * 5 + H.Use(x11);
                                sum = sum * 5 + H.Use(x11);
                            }
                        }
                        finally
                        {
                            Pair p12 = H.MakePair(H.Make(87), x2);
                            sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                            sum = sum * 5 + H.Use(x1);
                        }
                        object x13 = H.Pass(H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(x13, Array.Find(H.Pairs, H.Find).Item1);
                    }
                    sum = sum * 5 + H.Use(x2);
                }
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                object x14 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x2);
            }
            H.Next();
            H.Act();
            GC.WaitForPendingFinalizers();
            Array.Sort(H.Two, H.Cmp);
            object x15 = x2;
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            sum = sum * 5 + H.Use2(a0, x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            GC.Collect();
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                a0 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            try
                            {
                                object x5 = H.Pass(H.Make(sum & 63));
                                H.Act();
                            }
                            finally
                            {
                                Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                                Pair p7 = H.MakePair(H.Func(), a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            C13.Touch();
                            return sum;
                        }
                        else
                        {
                            try
                            {
                                object x8 = (H.Rnd(2) == 0 ? H.Make(25) : H.Make(88));
                            }
                            catch (E2)
                            {
                                C12.Touch();
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            catch (Exception)
                            {
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            H.Next();
                        }
                        sum = sum * 5 + H.Use(x1);
                        object x9 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use2(a0, a0);
                    sum = sum * 5 + H.Use2(H.Make(43), H.Make(sum & 63));
                    throw;
                }
                catch (Exception)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                H.Direct();
                x1 = null;
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x1);
            }
            x1 = x1;
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x1);
                try
                {
                    C11.Touch();
                    GC.WaitForPendingFinalizers();
                    a0 = x1;
                    GC.Collect();
                }
                catch (InvalidOperationException) when (H.Use(a0) != 36)
                {
                    Pair p4 = H.MakePair(H.Make(sum & 63), a0);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    throw;
                }
                catch (Exception) when (H.Use(x1) != 18)
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            GC.WaitForPendingFinalizers();
                            try
                            {
                                H.Next();
                                H.Next();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, x1);
                                H.Next();
                            }
                            catch (InvalidOperationException) when (H.Use(x1) != 40)
                            {
                                object x5 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(a0, H.Func());
                            }
                            H.Direct();
                            H.Direct();
                        }
                        catch (Exception) when (H.Use(x1) != 17)
                        {
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        continue;
                    }
                    sum = sum * 5 + H.Use2(x1, null);
                }
                C12.Touch();
            }
            try
            {
                a0 = H.Make(43);
                try
                {
                    Pair p6 = H.MakePair(H.Make(88), a0);
                    try
                    {
                        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(85) : a0));
                        Pair p7 = H.MakePair(H.Func(), a0);
                        try
                        {
                            a0 = H.Make(sum & 63);
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                x1 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()));
                                object x9 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63)));
                            }
                            H.Sort();
                        }
                        catch (E2)
                        {
                            try
                            {
                                p7 = H.MakePair(a0, H.Make(49));
                            }
                            finally
                            {
                                Pair p10 = H.MakePair(H.Func(), a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        H.Act();
                        H.Direct();
                    }
                    catch (E1)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    H.Direct();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : a0));
                    sum = sum * 5 + H.Use2(x1, H.Make(7));
                }
                catch (Exception) when (H.Use(a0) != 38)
                {
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                    x1 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(x1, H.Make(8));
                }
            }
            catch (InvalidOperationException)
            {
                a0 = H.Pass(a0);
                sum = sum * 5 + H.Use2(H.Make(71), H.Make(sum & 63));
            }
            H.Direct();
            sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(94)));
            H.Sort();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(x1, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            C0.Touch();
            H.Sort();
            if (H.Rnd(2) == 0)
            {
                H.Next();
                x3 = x1;
                try
                {
                    try
                    {
                        H.Next();
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            object x6 = H.Pass(H.Func());
                            sum = sum * 5 + H.Use(x6);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        x1 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Sort();
                    a0 = H.Func();
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x3);
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use(x3);
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    catch (E1) when (H.Use(x1) != 54)
                    {
                        Pair p7 = H.MakePair(H.Make(58), x3);
                        sum = sum * 5 + H.Use2(a0, x1);
                    }
                    catch (Exception)
                    {
                        C12.Touch();
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(x3);
                    }
                    GC.Collect();
                }
                catch (Exception)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
            }
            else
            {
                x3 = (H.Rnd(2) == 0 ? H.Pass(x2) : H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63))));
            }
            C9.Touch();
            object x8 = H.Pass(H.Func());
            GC.Collect();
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
            sum = sum * 5 + H.Use(x1);
            try
            {
                sum = sum * 5 + H.Use2(x1, H.Make(70));
                H.Next();
                for (int i4 = 0; i4 < 3; i4++)
                {
                    GC.Collect();
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                }
                H.Next();
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                try
                {
                    object x5 = H.Pass(H.Make(92));
                    object x6 = H.Make(0);
                    H.Act();
                }
                finally
                {
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(58));
                    sum = sum * 5 + H.Use(x1);
                }
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            try
            {
                try
                {
                    C13.Touch();
                    sum = sum * 5 + H.Use(a0);
                }
                catch (E2)
                {
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                            Array.Sort(H.Two, H.Cmp);
                            if (H.Rnd(2) == 0)
                            {
                                H.Act();
                                Pair p8 = H.MakePair(H.Func(), x2);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            x2 = H.Func();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        x1 = a0;
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            object x9 = H.Pass(H.Pass(H.Func()));
                            if (H.Rnd(2) == 0)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x9);
                            }
                            C0.Touch();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(1));
                            object x10 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(x2, H.Func());
                        }
                    }
                    sum = sum * 5 + H.Use(a0);
                }
            }
            finally
            {
                sum = sum * 5 + H.Use(x2);
                Pair p11 = H.MakePair(x2, x1);
                sum = sum * 5 + H.Use(x2);
            }
            H.Next();
            sum = sum * 5 + H.Use2(x2, H.Make(88));
            H.Direct();
            H.Direct();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(64));
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        a0 = a0;
                        try
                        {
                            for (int i3 = 0; i3 < 3; i3++)
                            {
                                H.Direct();
                                C14.Touch();
                                H.Direct();
                                Pair p4 = H.MakePair(H.Make(76), a0);
                            }
                            a0 = H.Pass(H.Make(94));
                            sum = sum * 5 + H.Use(x1);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        H.Direct();
                        break;
                    }
                    else
                    {
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            sum = sum * 5 + H.Use(a0);
                            GC.Collect();
                            H.Next();
                            Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                        }
                    }
                    sum = sum * 5 + H.Use(x1);
                    Pair p7 = H.MakePair(H.Pass(H.Pass(H.Make(91))), x1);
                    C6.Touch();
                }
                catch (E1)
                {
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        a0 = H.Make(sum & 63);
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            Pair p9 = H.MakePair(H.Make(sum & 63), x1);
                            sum = sum * 5 + H.Use(p9.B);
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception) when (H.Use(x1) != 15)
                        {
                            C9.Touch();
                            object x10 = H.Make(16);
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        GC.WaitForPendingFinalizers();
                        H.Direct();
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(H.Make(77), H.Func());
                }
                catch (Exception) when (H.Use(a0) != 13)
                {
                    H.Sort();
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(36)), H.Func());
                }
                H.Next();
            }
            x1 = H.Func();
            sum = sum * 5 + H.Use(x1);
            object x11 = x1;
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            try
            {
                GC.WaitForPendingFinalizers();
                for (int i4 = 0; i4 < 2; i4++)
                {
                    try
                    {
                        GC.Collect();
                        H.Sort();
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use(a0);
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        sum = sum * 5 + H.Use(x2);
                        try
                        {
                            GC.WaitForPendingFinalizers();
                        }
                        finally
                        {
                            try
                            {
                                x1 = H.Func();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            catch (Exception)
                            {
                                x2 = Array.Find(H.Pairs, H.Find).Item1;
                                object x6 = (H.Rnd(2) == 0 ? H.Make(37) : x1);
                                sum = sum * 5 + H.Use2(H.Make(68), H.Func());
                            }
                            if (H.Rnd(3) == 0)
                            {
                                object x7 = H.Make(93);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            Array.Sort(H.Two, H.Cmp);
                            a0 = H.Make(sum & 63);
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            object x8 = H.Make(sum & 63);
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        }
                        H.Direct();
                        C6.Touch();
                    }
                }
                a0 = H.Func();
                C7.Touch();
            }
            finally
            {
                Pair p9 = H.MakePair(H.Pass(H.Make(sum & 63)), x2);
                sum = sum * 5 + H.Use(x2);
            }
            sum = sum * 5 + H.Use(x2);
            object x10 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x2 = H.Func();
            x2 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use(a0);
            for (int i4 = 0; i4 < 3; i4++)
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    GC.WaitForPendingFinalizers();
                    a0 = H.Make(84);
                    GC.Collect();
                }
                catch (InvalidOperationException)
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                x1 = null;
                                H.Next();
                                H.Direct();
                            }
                            finally
                            {
                                object x5 = H.Make(sum & 63);
                                C12.Touch();
                                sum = sum * 5 + H.Use2(x2, H.Func());
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(x2);
                        try
                        {
                            GC.Collect();
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                a0 = Array.Find(H.Pairs, H.Find).Item1;
                                object x7 = null;
                                object x8 = H.Make(60);
                                Pair p9 = H.MakePair(H.Make(80), x1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(x2);
                            H.Next();
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            x2 = H.Make(0);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                    }
                    else
                    {
                        sum = sum * 5 + H.Use2(x2, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                    }
                    sum = sum * 5 + H.Use2(H.Make(57), H.Make(5));
                    throw;
                }
                catch (Exception)
                {
                    H.Direct();
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
                H.Next();
                H.Next();
                Pair p10 = H.MakePair(H.Make(sum & 63), x2);
                a0 = H.Make(sum & 63);
            }
            object x11 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x1);
            x1 = H.Make(72);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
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
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        H.Direct();
                        object x6 = Array.Find(H.Pairs, H.Find).Item1;
                        GC.WaitForPendingFinalizers();
                    }
                }
                finally
                {
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(x4);
                }
                GC.Collect();
                sum = sum * 5 + H.Use(x1);
            }
            else
            {
                sum = sum * 5 + H.Use(x1);
            }
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use2(x1, H.Make(97));
                object x7 = x1;
            }
            H.Next();
            sum = sum * 5 + H.Use(a0);
            a0 = x2;
            H.Act();
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                H.Direct();
                GC.Collect();
            }
            catch (Exception) when (H.Use(a0) != 53)
            {
                H.Next();
                sum = sum * 5 + H.Use(a0);
            }
            C3.Touch();
            object x4 = H.Make(sum & 63);
            object x5 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                object x3 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(x3, null);
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(a0);
                    H.Direct();
                    a0 = H.Func();
                }
            }
            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
            x1 = H.Pass(H.Make(sum & 63));
            sum = sum * 5 + H.Use(x1);
            H.Next();
            try
            {
                sum = sum * 5 + H.Use(x1);
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        H.Act();
                        sum = sum * 5 + H.Use(a0);
                        for (int i4 = 0; i4 < 3; i4++)
                        {
                            H.Direct();
                            try
                            {
                                object x5 = H.Pass(H.Func());
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2) when (H.Use(x1) != 19)
                            {
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                a0 = (H.Rnd(2) == 0 ? H.Make(63) : H.Make(34));
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        H.Next();
                    }
                    catch (Exception) when (H.Use(x1) != 45)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            H.Direct();
                            H.Next();
                            H.Act();
                        }
                        else
                        {
                            object x6 = H.Make(81);
                            H.Sort();
                        }
                        object x7 = H.Make(50);
                        sum = sum * 5 + H.Use2(H.Pass(a0), H.Make(sum & 63));
                        throw;
                    }
                    H.Act();
                    Pair p8 = H.MakePair(H.Func(), a0);
                }
                else
                {
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                sum = sum * 5 + H.Use(a0);
                H.Direct();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use(x1);
                object x9 = H.Func();
                sum = sum * 5 + H.Use(a0);
            }
            C13.Touch();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(a0, x1);
            Pair p6 = H.MakePair(H.Make(sum & 63), x1);
            for (int i7 = 0; i7 < 3; i7++)
            {
                try
                {
                    try
                    {
                        object x8 = H.Make(79);
                        H.Next();
                    }
                    catch (E1)
                    {
                        a0 = H.Make(50);
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    H.Direct();
                    C6.Touch();
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use2(x2, H.Func());
                    sum = sum * 5 + H.Use(x2);
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x3);
                H.Direct();
                try
                {
                    p5 = H.MakePair(x1, H.Make(2));
                    try
                    {
                        Pair p9 = H.MakePair(H.Func(), x3);
                        H.Next();
                    }
                    finally
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), null);
                            GC.Collect();
                        }
                        finally
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Act();
                        sum = sum * 5 + H.Use(x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Act();
                }
                catch (E1)
                {
                    H.Direct();
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                }
                catch (Exception)
                {
                    for (int i10 = 0; i10 < 3; i10++)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(71)) : H.Make(sum & 63))), H.Make(61));
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(x1);
                            Pair p11 = H.MakePair(H.Pass(H.Func()), a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x3);
                            sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(52) : H.Make(22))), H.Make(11));
                        }
                        H.Act();
                        if (H.Rnd(2) == 0)
                        {
                            x1 = H.Pass(H.Make(37));
                        }
                    }
                    sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                }
                H.Sort();
                GC.WaitForPendingFinalizers();
            }
            if (H.Rnd(3) == 0)
            {
                a0 = H.Make(sum & 63);
                x2 = a0;
                H.Sort();
                break;
            }
            object x12 = H.Make(sum & 63);
            C9.Touch();
            Pair p13 = H.MakePair(H.Make(sum & 63), a0);
        }
        sum = sum * 5 + H.Use2(H.Make(82), H.Make(64));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(x2, a0);
            sum = sum * 5 + H.Use2(x1, H.Make(50));
            try
            {
                object x4 = H.Make(sum & 63);
                Pair p5 = H.MakePair(H.Func(), x1);
                H.Direct();
            }
            catch (E2)
            {
                try
                {
                    try
                    {
                        try
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x2);
                                object x7 = H.Make(87);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                        }
                        finally
                        {
                            C3.Touch();
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                        C6.Touch();
                    }
                    catch (Exception) when (H.Use(x1) != 11)
                    {
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Pair p9 = H.MakePair((H.Rnd(2) == 0 ? H.Make(46) : a0), x2);
                                H.Act();
                                GC.WaitForPendingFinalizers();
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(a0, a0);
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            object x10 = H.Make(sum & 63);
                            if (H.Rnd(3) == 0)
                            {
                                x2 = a0;
                                H.Act();
                                sum = sum * 5 + H.Use(x2);
                            }
                            else
                            {
                                H.Next();
                            }
                            if (H.Rnd(3) == 0)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x2);
                                continue;
                            }
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                    H.Sort();
                }
                catch (E1)
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            H.Act();
                            object x11 = H.Func();
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Func());
                            sum = sum * 5 + H.Use2(H.Make(24), Array.Find(H.Pairs, H.Find).Item1);
                        }
                        catch (Exception)
                        {
                            object x12 = a0;
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(x1));
                        }
                        H.Next();
                        sum = sum * 5 + H.Use2(a0, H.Make(84));
                        object x13 = H.Make(sum & 63);
                        continue;
                    }
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x2);
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(x2, x1);
            }
            H.Direct();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(H.Pass(x2), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(a0);
            Array.Sort(H.Two, H.Cmp);
            C0.Touch();
            object x3 = x1;
            a0 = H.Make(33);
        }
        sum = sum * 5 + H.Use(x1);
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
                Pair p5 = H.MakePair(H.Make(38), x3);
                try
                {
                    sum = sum * 5 + H.Use(x2);
                }
                catch (InvalidOperationException)
                {
                    x2 = (H.Rnd(2) == 0 ? H.Func() : H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(6))));
                    sum = sum * 5 + H.Use(x3);
                }
                catch (Exception) when (H.Use(x1) != 33)
                {
                    sum = sum * 5 + H.Use(a0);
                    H.Next();
                    sum = sum * 5 + H.Use(x2);
                    throw;
                }
                sum = sum * 5 + H.Use(x2);
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                H.Direct();
                sum = sum * 5 + H.Use(x2);
                throw;
            }
            catch (Exception)
            {
                C4.Touch();
                sum = sum * 5 + H.Use2(H.Pass(H.Make(34)), H.Make(42));
            }
            Array.Sort(H.Two, H.Cmp);
            try
            {
                H.Next();
            }
            finally
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(62)));
            }
            H.Direct();
            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
            for (int i6 = 0; i6 < 2; i6++)
            {
                object x7 = H.Make(sum & 63);
                x3 = H.Pass(null);
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                object x8 = H.Make(sum & 63);
            }
        }
        sum = sum * 5 + H.Use2(H.Make(37), H.Make(77));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = x1;
            sum = sum * 5 + H.Use(x3);
            GC.WaitForPendingFinalizers();
            H.Sort();
            Pair p4 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(78)), x1);
            for (int i5 = 0; i5 < 2; i5++)
            {
                Pair p6 = H.MakePair(x3, p4.A);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(77));
                Pair p7 = H.MakePair(H.Make(49), x1);
                sum = sum * 5 + H.Use2(a0, H.Func());
                if (H.Rnd(3) == 0)
                {
                    H.Direct();
                    H.Next();
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            object x8 = H.Pass(H.Make(0));
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        Pair p9 = H.MakePair(H.Make(sum & 63), x3);
                        break;
                    }
                    else
                    {
                        x1 = null;
                    }
                }
                else
                {
                    x1 = H.Make(sum & 63);
                    object x10 = x1;
                }
            }
            H.Direct();
        }
        sum = sum * 5 + H.Use2(a0, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
            try
            {
                H.Next();
            }
            finally
            {
                try
                {
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x5 = null;
                                break;
                            }
                            if (H.Rnd(2) == 0)
                            {
                                x1 = H.Make(47);
                                GC.WaitForPendingFinalizers();
                                Pair p6 = H.MakePair(H.Func(), a0);
                                break;
                            }
                            H.Act();
                        }
                        catch (E2)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(88));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Next();
                        if (H.Rnd(2) == 0)
                        {
                            Pair p7 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                            object x8 = H.Make(63);
                            object x9 = H.Pass(H.Make(45));
                        }
                        C3.Touch();
                        if (H.Rnd(2) == 0)
                        {
                            C12.Touch();
                            try
                            {
                                object x10 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                Pair p11 = H.MakePair(H.Make(12), x1);
                                sum = sum * 5 + H.Use2(H.Make(43), H.Make(sum & 63));
                            }
                            H.Direct();
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                                object x12 = H.Pass(H.Pass(a0));
                                GC.WaitForPendingFinalizers();
                            }
                            catch (E2) when (H.Use(p3.B) != 16)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                object x13 = a0;
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(a0, H.Make(90));
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                    }
                    object x14 = a0;
                }
                catch (E1)
                {
                    Array.Sort(H.Two, H.Cmp);
                    x1 = H.Make(27);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception) when (H.Use(x1) != 19)
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                GC.Collect();
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            H.Next();
            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Func());
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(45));
            a0 = a0;
            x1 = a0;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                x1 = H.Make(51);
                if (H.Rnd(3) == 0)
                {
                    object x3 = H.Make(sum & 63);
                }
                else
                {
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        try
                        {
                            x1 = H.Make(69);
                            a0 = H.Make(51);
                            if (H.Rnd(2) == 0)
                            {
                                x1 = H.Make(sum & 63);
                            }
                            else
                            {
                                object x4 = H.Make(46);
                            }
                            H.Act();
                        }
                        catch (E2)
                        {
                            H.Direct();
                            x1 = H.Pass(H.Make(79));
                            sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(44) : null));
                        }
                        catch (Exception)
                        {
                            GC.Collect();
                            H.Direct();
                            sum = sum * 5 + H.Use(a0);
                        }
                        C2.Touch();
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            object x6 = a0;
                            if (H.Rnd(3) == 0)
                            {
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                                break;
                            }
                        }
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x1);
                            break;
                        }
                        else
                        {
                            object x7 = H.Func();
                        }
                    }
                    catch (Exception)
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                a0 = x1;
                                continue;
                            }
                            else
                            {
                                GC.Collect();
                            }
                            H.Next();
                            H.Next();
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(x1, a0);
                        throw;
                    }
                }
            }
            finally
            {
                object x8 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Func() : a0) : x1);
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            object x9 = H.Make(sum & 63);
            x9 = H.Make(sum & 63);
            x9 = H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(24)) : H.Func()));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = (H.Rnd(2) == 0 ? H.Make(63) : x1);
            try
            {
                try
                {
                    try
                    {
                        H.Next();
                        x1 = H.Pass(H.Make(15));
                        try
                        {
                            try
                            {
                                Pair p3 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : x1), a0);
                                a0 = H.Pass(H.Pass(H.Func()));
                                GC.Collect();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(a0)), H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : a0));
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use(a0);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                object x4 = x1;
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.Collect();
                            a0 = x1;
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                    }
                    catch (InvalidOperationException)
                    {
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            H.Direct();
                            if (H.Rnd(2) == 0)
                            {
                                object x6 = H.Make(88);
                                H.Next();
                                x6 = H.Make(3);
                                continue;
                            }
                            else
                            {
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                            }
                            object x7 = H.Make(27);
                            object x8 = x7;
                        }
                        sum = sum * 5 + H.Use2(H.Make(61), H.Make(73));
                        throw;
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x9 = H.Pass(H.Pass(H.Make(sum & 63)));
                            }
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            finally
                            {
                                a0 = H.Make(29);
                                H.Direct();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            break;
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    x1 = x1;
                    sum = sum * 5 + H.Use2(x1, H.Make(62));
                    H.Sort();
                }
                catch (InvalidOperationException)
                {
                    Pair p10 = H.MakePair(H.Pass(H.Func()), a0);
                    sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                a0 = H.Make(sum & 63);
                GC.Collect();
            }
            catch (Exception) when (H.Use(x1) != 10)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                Pair p11 = H.MakePair(x1, a0);
                C10.Touch();
                sum = sum * 5 + H.Use2(a0, H.Func());
            }
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Make(29);
            C6.Touch();
            a0 = H.Make(sum & 63);
            H.Next();
            object x12 = a0;
        }
        sum = sum * 5 + H.Use2(x1, H.Make(93));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            Array.Sort(H.Two, H.Cmp);
            try
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        H.Act();
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Func(), H.Func());
                                H.Sort();
                                Pair p5 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                            }
                            catch (E2)
                            {
                                H.Sort();
                                a0 = H.Func();
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.Collect();
                        }
                        else
                        {
                            C1.Touch();
                            sum = sum * 5 + H.Use(a0);
                        }
                        Pair p6 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                        C6.Touch();
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                p6 = H.MakePair(x1, H.Make(16));
                                object x7 = H.Make(sum & 63);
                                C12.Touch();
                            }
                            else
                            {
                                object x8 = H.Make(sum & 63);
                            }
                        }
                        catch (E2) when (H.Use(a0) != 34)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x1);
                            }
                            else
                            {
                                Pair p9 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                                H.Act();
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use2(p6.B, H.Make(69));
                        }
                        H.Next();
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                GC.WaitForPendingFinalizers();
            }
            catch (E1) when (H.Use(a0) != 30)
            {
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Func());
                GC.Collect();
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
            H.Act();
        }
        sum = sum * 5 + H.Use2(x1, H.Make(30));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(x2, H.Pass(null));
            sum = sum * 5 + H.Use2(H.Func(), H.Func());
            object x4 = a0;
            x2 = x1;
            sum = sum * 5 + H.Use(x1);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                sum = sum * 5 + H.Use2(H.Make(27), H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(36)))));
                object x4 = x1;
                x2 = H.Func();
                C7.Touch();
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use2(a0, H.Make(19));
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            catch (Exception)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                }
                sum = sum * 5 + H.Use2(x2, a0);
            }
            Array.Sort(H.Two, H.Cmp);
            object x6 = H.Func();
            sum = sum * 5 + H.Use(a0);
            object x7 = H.Make(62);
            try
            {
                for (int i8 = 0; i8 < 3; i8++)
                {
                    Pair p9 = H.MakePair(H.Make(sum & 63), x7);
                    sum = sum * 5 + H.Use(x7);
                }
                H.Act();
            }
            catch (InvalidOperationException)
            {
                if (H.Rnd(2) == 0)
                {
                    a0 = H.Func();
                    try
                    {
                        H.Act();
                        x7 = H.Make(sum & 63);
                        H.Act();
                        H.Direct();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
                        sum = sum * 5 + H.Use(x6);
                    }
                    GC.Collect();
                }
                else
                {
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x6);
                }
                sum = sum * 5 + H.Use2(H.Make(10), H.Make(57));
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(7);
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use2(a0, H.Make(91));
            }
            else
            {
                H.Next();
            }
            C11.Touch();
            x1 = null;
        }
        sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(H.Make(sum & 63), a0);
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(x1, H.Make(95));
            Pair p4 = H.MakePair(H.Make(sum & 63), a0);
            x1 = a0;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            Pair p4 = H.MakePair(null, a0);
            for (int i5 = 0; i5 < 2; i5++)
            {
                H.Next();
                GC.Collect();
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        GC.Collect();
                        x2 = H.Make(23);
                        H.Next();
                        break;
                    }
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                            }
                            else
                            {
                                H.Sort();
                            }
                            Pair p7 = H.MakePair(H.Make(sum & 63), x1);
                            try
                            {
                                object x8 = H.Make(89);
                            }
                            catch (Exception)
                            {
                                Pair p9 = H.MakePair(H.Make(67), a0);
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.Collect();
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(a0, a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        x1 = Array.Find(H.Pairs, H.Find).Item1;
                    }
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(32));
                    sum = sum * 5 + H.Use2(p4.B, H.Make(sum & 63));
                }
                catch (Exception)
                {
                    H.Sort();
                    a0 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use2(p4.B, H.Make(90));
                }
            }
            object x10 = H.Make(96);
            x1 = null;
            sum = sum * 5 + H.Use(x10);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                H.Act();
                H.Direct();
                sum = sum * 5 + H.Use2(x2, H.Make(73));
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            if (H.Rnd(3) == 0)
            {
                H.Direct();
            }
            else
            {
                x1 = H.Make(82);
            }
            for (int i4 = 0; i4 < 3; i4++)
            {
                H.Direct();
                object x5 = H.Pass(H.Make(17));
                sum = sum * 5 + H.Use(x2);
                x5 = H.Pass(H.Make(sum & 63));
            }
            x2 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x2);
            object x6 = H.Func();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            a0 = H.Pass(x2);
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(75));
                            try
                            {
                                x1 = H.Func();
                                a0 = a0;
                                sum = sum * 5 + H.Use(a0);
                            }
                            finally
                            {
                                Pair p6 = H.MakePair(x1, a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use2(H.Make(70), H.Make(sum & 63));
                        }
                        H.Direct();
                        object x7 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                        break;
                    }
                    sum = sum * 5 + H.Use2(x2, x1);
                }
                GC.Collect();
                H.Direct();
                object x8 = a0;
                H.Sort();
            }
            sum = sum * 5 + H.Use2(x2, H.Make(2));
            sum = sum * 5 + H.Use2(x1, H.Func());
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(56));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                if (H.Rnd(3) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        for (int i3 = 0; i3 < 2; i3++)
                        {
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                object x4 = H.Func();
                                H.Next();
                                H.Direct();
                            }
                            catch (E1)
                            {
                                a0 = null;
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            catch (Exception)
                            {
                                GC.Collect();
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use2(H.Make(43), H.Func());
                            }
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Pass(H.Make(81)) : H.Make(42)));
                                sum = sum * 5 + H.Use(x1);
                                Pair p6 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                            }
                            H.Direct();
                        }
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use2(x1, H.Func());
                            sum = sum * 5 + H.Use(x1);
                            x1 = H.Make(sum & 63);
                        }
                        sum = sum * 5 + H.Use2(a0, H.Make(83));
                    }
                    break;
                }
                sum = sum * 5 + H.Use(x1);
                H.Direct();
            }
            catch (E1) when (H.Use(x1) != 25)
            {
                try
                {
                    try
                    {
                        H.Direct();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(37));
                        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : x1));
                    }
                    Pair p7 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                    H.Next();
                }
                catch (E1)
                {
                    object x8 = H.Pass(H.Func());
                    sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(12) : (H.Rnd(2) == 0 ? H.Make(79) : H.Make(sum & 63)))), H.Make(sum & 63));
                }
                catch (Exception)
                {
                    H.Next();
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(50)), H.Pass(H.Pass(x1)));
                }
                sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Make(43) : H.Pass(H.Func())));
            }
            catch (Exception)
            {
                GC.Collect();
                H.Next();
                sum = sum * 5 + H.Use(x1);
            }
            x1 = a0;
            x1 = H.Make(sum & 63);
            x1 = H.Pass(a0);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(x1);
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
