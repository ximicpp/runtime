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
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
            H.Direct();
            p3 = H.MakePair(a0, (H.Rnd(2) == 0 ? null : H.Make(94)));
            H.Direct();
            if (H.Rnd(3) == 0)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    sum = sum * 5 + H.Use(x1);
                    GC.Collect();
                }
            }
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(a0);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(H.Func(), a0);
            Array.Sort(H.Two, H.Cmp);
            Pair p3 = H.MakePair(H.Make(sum & 63), x1);
        }
        sum = sum * 5 + H.Use2(a0, null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x2);
            for (int i4 = 0; i4 < 2; i4++)
            {
                sum = sum * 5 + H.Use2(H.Make(16), Array.Find(H.Pairs, H.Find).Item1);
                object x5 = a0;
                if (H.Rnd(3) == 0)
                {
                    GC.Collect();
                }
                for (int i6 = 0; i6 < 3; i6++)
                {
                    GC.Collect();
                    try
                    {
                        Pair p7 = H.MakePair((H.Rnd(2) == 0 ? H.Make(47) : a0), x1);
                    }
                    finally
                    {
                        try
                        {
                            x1 = H.Make(sum & 63);
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x5, H.Func());
                                H.Direct();
                            }
                            catch (InvalidOperationException)
                            {
                                object x8 = H.Pass(H.Make(13));
                                H.Direct();
                                sum = sum * 5 + H.Use2(H.Func(), a0);
                            }
                            catch (Exception)
                            {
                                object x9 = null;
                                Pair p10 = H.MakePair(x9, x9);
                                sum = sum * 5 + H.Use2(x2, x1);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            x5 = H.Make(67);
                            sum = sum * 5 + H.Use2(x1, H.Make(17));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x2);
                    }
                    GC.Collect();
                    x2 = H.Pass(H.Pass(H.Make(sum & 63)));
                    object x11 = null;
                    H.Next();
                }
            }
            object x12 = x1;
            sum = sum * 5 + H.Use(x12);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Pass(H.Make(18));
            object x5 = x2;
            try
            {
                try
                {
                    object x6 = H.Make(4);
                    Pair p7 = H.MakePair(H.Make(sum & 63), x6);
                    GC.Collect();
                }
                catch (E2)
                {
                    try
                    {
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            sum = sum * 5 + H.Use(x2);
                            try
                            {
                                H.Direct();
                                Pair p9 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x5);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(x4, H.Make(59));
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x2);
                            }
                            try
                            {
                                a0 = H.Pass(null);
                            }
                            catch (Exception)
                            {
                                object x10 = H.Func();
                                C13.Touch();
                                sum = sum * 5 + H.Use2(H.Make(78), x1);
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(8));
                        }
                        sum = sum * 5 + H.Use(x2);
                        Array.Sort(H.Two, H.Cmp);
                        GC.Collect();
                    }
                    catch (E2) when (H.Use(x1) != 26)
                    {
                        sum = sum * 5 + H.Use2(H.Make(38), H.Func());
                        sum = sum * 5 + H.Use2(x2, H.Make(89));
                    }
                    catch (Exception) when (H.Use(x2) != 23)
                    {
                        for (int i11 = 0; i11 < 2; i11++)
                        {
                            for (int i12 = 0; i12 < 2; i12++)
                            {
                                H.Act();
                                object x13 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Make(84));
                            }
                            H.Next();
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x2);
                }
                C10.Touch();
                H.Act();
            }
            catch (E1)
            {
                try
                {
                    x2 = H.Make(sum & 63);
                    object x14 = a0;
                    try
                    {
                        H.Direct();
                        object x15 = x5;
                        GC.Collect();
                        C8.Touch();
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x5);
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                }
                catch (E2) when (H.Use(x2) != 19)
                {
                    sum = sum * 5 + H.Use2(x2, H.Pass(H.Pass(H.Make(31))));
                    sum = sum * 5 + H.Use(x4);
                    throw;
                }
                GC.Collect();
                x4 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), x5);
            }
            x1 = H.Make(5);
            sum = sum * 5 + H.Use(x4);
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Make(10)), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                object x5 = H.Pass(x3);
            }
            x3 = x2;
            GC.WaitForPendingFinalizers();
            for (int i6 = 0; i6 < 2; i6++)
            {
                sum = sum * 5 + H.Use(x1);
                try
                {
                    try
                    {
                        try
                        {
                            object x7 = H.Make(84);
                        }
                        catch (Exception) when (H.Use(x2) != 57)
                        {
                            GC.WaitForPendingFinalizers();
                            object x8 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(H.Pass(x2), H.Make(27));
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(a0);
                            x3 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        GC.Collect();
                    }
                    catch (Exception)
                    {
                        object x9 = H.Pass(H.Make(sum & 63));
                        for (int i10 = 0; i10 < 3; i10++)
                        {
                            x1 = x1;
                            try
                            {
                                x3 = x3;
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
                                H.Next();
                            }
                            catch (E2) when (H.Use(x2) != 2)
                            {
                                sum = sum * 5 + H.Use2(x3, a0);
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63)), H.Make(83));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                x2 = x9;
                                x1 = x2;
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Pass(H.Func()) : Array.Find(H.Pairs, H.Find).Item1));
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                GC.Collect();
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            H.Direct();
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                }
                catch (E1) when (H.Use(x1) != 18)
                {
                    x3 = H.Func();
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(84));
                }
                catch (Exception) when (H.Use(x3) != 46)
                {
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(x2, H.Func());
                }
                object x11 = a0;
                object x12 = H.Func();
            }
            object x13 = x3;
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(34) : H.Pass((H.Rnd(2) == 0 ? H.Make(64) : H.Make(sum & 63)))), H.Func());
            x1 = H.Pass(x13);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                    return sum;
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                object x5 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63));
                sum = sum * 5 + H.Use(x2);
            }
            for (int i6 = 0; i6 < 3; i6++)
            {
                sum = sum * 5 + H.Use(x1);
                if (H.Rnd(2) == 0)
                {
                    H.Sort();
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        a0 = H.Pass(H.Pass(null));
                        Array.Sort(H.Two, H.Cmp);
                    }
                    return sum;
                }
                else
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(x2, H.Make(93));
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use2(H.Make(40), (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(0) : H.Make(sum & 63)) : H.Pass(a0)));
                            H.Next();
                            GC.Collect();
                            break;
                        }
                        else
                        {
                            H.Act();
                            GC.Collect();
                        }
                        GC.Collect();
                    }
                    finally
                    {
                        object x8 = H.Make(sum & 63);
                        object x9 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x2, x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
            }
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x3);
            Pair p10 = H.MakePair(H.Make(sum & 63), a0);
            H.Next();
            H.Next();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Direct();
            a0 = H.Pass(x1);
            object x3 = H.Make(63);
            sum = sum * 5 + H.Use(a0);
            if (H.Rnd(2) == 0)
            {
                a0 = H.Pass(H.Make(82));
                try
                {
                    object x4 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2)
                {
                    x3 = H.Pass(H.Make(51));
                    sum = sum * 5 + H.Use2(a0, H.Func());
                }
                H.Sort();
            }
            object x5 = H.Make(sum & 63);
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
            Pair p5 = H.MakePair(H.Make(40), x1);
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(a0);
                object x6 = x1;
                break;
            }
            else
            {
                for (int i7 = 0; i7 < 2; i7++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                a0 = x3;
                                sum = sum * 5 + H.Use2(a0, H.Make(30));
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(p5.A);
                                H.Direct();
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(x3, p5.A);
                                p5 = H.MakePair(x1, H.Pass(H.Make(56)));
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Next();
                            object x8 = H.Pass(H.Make(sum & 63));
                        }
                    }
                    try
                    {
                        Pair p9 = H.MakePair(H.Make(92), x1);
                        x1 = H.Pass(x2);
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Func());
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        H.Act();
                        if (H.Rnd(3) == 0)
                        {
                            object x10 = p5.B;
                            try
                            {
                                object x11 = H.Pass(H.Make(sum & 63));
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x10);
                            }
                            catch (Exception)
                            {
                                Pair p12 = H.MakePair(H.Func(), p5.A);
                                H.Sort();
                                sum = sum * 5 + H.Use2(H.Func(), x3);
                            }
                            try
                            {
                                x10 = null;
                            }
                            catch (Exception) when (H.Use(x10) != 31)
                            {
                                object x13 = H.Make(49);
                                H.Act();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                            }
                            catch (Exception) when (H.Use(x2) != 57)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(p5.A);
                            }
                            H.Act();
                            continue;
                        }
                        sum = sum * 5 + H.Use(x3);
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        Pair p14 = H.MakePair(H.Func(), x2);
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                    }
                    H.Act();
                    Pair p15 = H.MakePair(x3, x3);
                    H.Next();
                    sum = sum * 5 + H.Use(x3);
                }
            }
            H.Next();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    Pair p4 = H.MakePair(H.Make(62), x1);
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            x1 = H.Pass(H.Make(sum & 63));
                            H.Sort();
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x1, H.Make(23));
                                GC.WaitForPendingFinalizers();
                            }
                            catch (E2)
                            {
                                a0 = null;
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                object x6 = H.Make(11);
                                sum = sum * 5 + H.Use2(H.Make(61), H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))));
                                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.Collect();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use(p4.A);
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    GC.Collect();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(x1, a0);
                }
                H.Act();
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? null : (H.Rnd(2) == 0 ? H.Make(sum & 63) : x1)));
            }
            x1 = (H.Rnd(2) == 0 ? H.Func() : H.Make(81));
            x1 = H.Make(10);
            x1 = H.Make(sum & 63);
            object x7 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(H.Make(91), H.Func());
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(2));
            Pair p4 = H.MakePair(H.Make(24), x1);
            H.Direct();
            a0 = H.Pass(H.Make(90));
            Array.Sort(H.Two, H.Cmp);
            try
            {
                C0.Touch();
                object x5 = H.Pass(H.Make(sum & 63));
            }
            catch (E1) when (H.Use(a0) != 20)
            {
                sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? x1 : H.Func()));
                try
                {
                    p4 = H.MakePair(x2, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(56))));
                    sum = sum * 5 + H.Use2(p4.A, H.Make(69));
                }
                finally
                {
                    H.Sort();
                    x1 = H.Func();
                    sum = sum * 5 + H.Use2(H.Make(36), H.Make(14));
                }
                sum = sum * 5 + H.Use(x2);
                throw;
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                H.Next();
                H.Next();
            }
            catch (InvalidOperationException) when (H.Use(x3) != 22)
            {
                sum = sum * 5 + H.Use2(H.Make(69), H.Pass(H.Make(5)));
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use(x3);
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(x2, x2);
            for (int i5 = 0; i5 < 2; i5++)
            {
                try
                {
                    x1 = Array.Find(H.Pairs, H.Find).Item1;
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x7 = x2;
                                object x8 = H.Make(87);
                            }
                            try
                            {
                                object x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x1, H.Make(79));
                                GC.Collect();
                                H.Sort();
                            }
                            catch (E2) when (H.Use(a0) != 29)
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(44));
                                sum = sum * 5 + H.Use2(x1, H.Func());
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception) when (H.Use(x1) != 31)
                            {
                                x1 = H.Make(58);
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.Collect();
                            H.Act();
                        }
                        catch (E1)
                        {
                            try
                            {
                                Pair p10 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                                Pair p11 = H.MakePair(H.Make(sum & 63), x3);
                                a0 = a0;
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use2(x3, x1);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Pass(x1), a0);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        catch (Exception) when (H.Use(x2) != 26)
                        {
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(85)));
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        Pair p12 = H.MakePair(H.Make(0), x3);
                        x2 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use(x2);
                        x1 = x1;
                    }
                    H.Direct();
                    H.Next();
                }
                catch (InvalidOperationException)
                {
                    C5.Touch();
                    Pair p13 = H.MakePair(H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)))), x1);
                    sum = sum * 5 + H.Use2(null, null);
                }
                catch (Exception) when (H.Use(x2) != 21)
                {
                    object x14 = H.Pass(H.Pass(H.Make(sum & 63)));
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x2);
                object x15 = H.Make(70);
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(86) : H.Pass(H.Make(sum & 63))) : H.Make(sum & 63)));
            }
            sum = sum * 5 + H.Use(a0);
            object x16 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Pass(H.Make(sum & 63))));
            Array.Sort(H.Two, H.Cmp);
            x3 = H.Make(57);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
            }
            else
            {
                object x5 = H.Make(89);
                try
                {
                    sum = sum * 5 + H.Use(x2);
                    H.Next();
                }
                catch (E1) when (H.Use(x3) != 36)
                {
                    H.Sort();
                    sum = sum * 5 + H.Use2(H.Make(66), H.Pass(H.Make(sum & 63)));
                }
                catch (Exception) when (H.Use(x2) != 5)
                {
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(80));
                    sum = sum * 5 + H.Use(x5);
                }
                GC.Collect();
            }
            H.Direct();
            try
            {
                try
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            object x6 = Array.Find(H.Pairs, H.Find).Item1;
                            if (H.Rnd(2) == 0)
                            {
                                Pair p7 = H.MakePair(H.Make(sum & 63), a0);
                                object x8 = H.Make(83);
                                sum = sum * 5 + H.Use(a0);
                                break;
                            }
                            continue;
                        }
                        try
                        {
                            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        }
                        catch (InvalidOperationException) when (H.Use(a0) != 60)
                        {
                            a0 = x1;
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x3);
                                a0 = H.Make(39);
                            }
                            sum = sum * 5 + H.Use2(x2, H.Make(25));
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x2);
                            if (H.Rnd(2) == 0)
                            {
                                object x9 = H.Make(25);
                                continue;
                            }
                            sum = sum * 5 + H.Use2(x1, H.Make(91));
                        }
                        C8.Touch();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    catch (Exception) when (H.Use(a0) != 18)
                    {
                        sum = sum * 5 + H.Use(x1);
                        object x10 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Act();
                    H.Sort();
                }
                catch (InvalidOperationException)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x2);
                }
                H.Next();
            }
            catch (E2)
            {
                H.Direct();
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            H.Direct();
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            x2 = H.Make(sum & 63);
            if (H.Rnd(3) == 0)
            {
                try
                {
                    try
                    {
                        H.Sort();
                    }
                    finally
                    {
                        H.Sort();
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x2);
                    }
                    GC.Collect();
                    Pair p5 = H.MakePair(H.Make(sum & 63), x3);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    a0 = Array.Find(H.Pairs, H.Find).Item1;
                    a0 = x2;
                    sum = sum * 5 + H.Use(x2);
                    throw;
                }
                H.Direct();
            }
            try
            {
                if (H.Rnd(3) == 0)
                {
                    object x6 = H.Make(64);
                    continue;
                }
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        object x7 = H.Make(sum & 63);
                        object x8 = H.Pass(H.Make(sum & 63));
                        GC.WaitForPendingFinalizers();
                    }
                    finally
                    {
                        GC.WaitForPendingFinalizers();
                        x1 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x2);
                    }
                    GC.Collect();
                }
                else
                {
                    H.Next();
                }
                H.Act();
            }
            catch (InvalidOperationException) when (H.Use(x1) != 36)
            {
                H.Next();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                sum = sum * 5 + H.Use2(x2, H.Make(65));
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(H.Func()));
            }
            Array.Sort(H.Two, H.Cmp);
            x1 = H.Make(50);
        }
        sum = sum * 5 + H.Use2(a0, H.Pass(x1));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                object x3 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : a0);
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                try
                {
                    Pair p4 = H.MakePair(H.Pass(x1), a0);
                    if (H.Rnd(2) == 0)
                    {
                        C7.Touch();
                        object x5 = x1;
                    }
                }
                catch (Exception)
                {
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (InvalidOperationException)
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                a0 = H.Make(12);
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                                Pair p8 = H.MakePair(H.Make(94), a0);
                            }
                            Pair p9 = H.MakePair(null, a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            x1 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        C8.Touch();
                        object x10 = H.Make(sum & 63);
                        for (int i11 = 0; i11 < 3; i11++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                                H.Act();
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                object x12 = H.Make(15);
                                sum = sum * 5 + H.Use(x1);
                            }
                            Pair p13 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                            object x14 = H.Make(sum & 63);
                            x10 = (H.Rnd(2) == 0 ? x14 : H.Func());
                            sum = sum * 5 + H.Use2(x14, a0);
                        }
                    }
                    sum = sum * 5 + H.Use2(a0, a0);
                }
                C0.Touch();
                a0 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(x1);
            }
            H.Sort();
            H.Direct();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(3))), H.Pass(H.Pass(H.Make(13))));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            a0 = H.Make(12);
            C11.Touch();
            for (int i4 = 0; i4 < 3; i4++)
            {
                object x5 = H.Func();
                if (H.Rnd(2) == 0)
                {
                    object x6 = H.Pass(H.Pass(H.Pass(H.Make(0))));
                    continue;
                }
                else
                {
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : H.Make(20)), H.Func());
                        H.Act();
                        H.Direct();
                        H.Next();
                    }
                    try
                    {
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            sum = sum * 5 + H.Use(x2);
                            if (H.Rnd(3) == 0)
                            {
                                object x9 = H.Make(90);
                                H.Next();
                            }
                            else
                            {
                                object x10 = H.Make(72);
                            }
                        }
                        for (int i11 = 0; i11 < 3; i11++)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x5);
                            H.Direct();
                            sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Pass(H.Make(32)))));
                        }
                        for (int i12 = 0; i12 < 2; i12++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x5);
                                x2 = H.Make(sum & 63);
                                object x13 = H.Make(97);
                                H.Direct();
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(a0);
                                a0 = H.Func();
                                sum = sum * 5 + H.Use(x5);
                            }
                            object x14 = H.Make(sum & 63);
                            a0 = H.Make(sum & 63);
                            x5 = Array.Find(H.Pairs, H.Find).Item1;
                            C0.Touch();
                        }
                    }
                    finally
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, Array.Find(H.Pairs, H.Find).Item1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.Collect();
                }
            }
            GC.Collect();
            sum = sum * 5 + H.Use2(H.Make(94), H.Make(57));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x1 = H.Make(33);
            object x4 = H.Make(25);
            sum = sum * 5 + H.Use(x4);
            if (H.Rnd(2) == 0)
            {
                try
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                finally
                {
                    Pair p5 = H.MakePair(H.Make(82), x1);
                    Pair p6 = H.MakePair(H.Func(), p5.B);
                    sum = sum * 5 + H.Use(x1);
                }
                C3.Touch();
                continue;
            }
            else
            {
                try
                {
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        try
                        {
                            object x8 = a0;
                            object x9 = H.Pass(H.Make(sum & 63));
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                                x2 = a0;
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x2);
                            }
                            for (int i10 = 0; i10 < 3; i10++)
                            {
                                a0 = x2;
                                H.Direct();
                                x2 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Pass(H.Make(79))));
                            }
                            sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
                        }
                        GC.Collect();
                        for (int i11 = 0; i11 < 3; i11++)
                        {
                            object x12 = null;
                            H.Next();
                            try
                            {
                                object x13 = H.Func();
                                sum = sum * 5 + H.Use(x4);
                                object x14 = H.Make(sum & 63);
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x12);
                                x12 = H.Make(74);
                                sum = sum * 5 + H.Use(x12);
                            }
                            catch (Exception)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x12);
                            }
                            H.Next();
                            if (H.Rnd(2) == 0)
                            {
                                Pair p15 = H.MakePair(H.Make(sum & 63), x1);
                            }
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(17)), H.Make(sum & 63));
                        }
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception) when (H.Use(x4) != 40)
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                    sum = sum * 5 + H.Use(a0);
                }
                H.Sort();
                Array.Sort(H.Two, H.Cmp);
            }
            object x16 = Array.Find(H.Pairs, H.Find).Item1;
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
            try
            {
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException)
            {
                try
                {
                    object x4 = (H.Rnd(2) == 0 ? null : H.Make(sum & 63));
                    try
                    {
                        object x5 = H.Make(42);
                        C5.Touch();
                    }
                    finally
                    {
                        object x6 = H.Pass(a0);
                        sum = sum * 5 + H.Use2(H.Make(79), H.Make(51));
                    }
                    H.Next();
                    GC.Collect();
                }
                catch (Exception)
                {
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x1);
                        H.Next();
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
            }
            catch (Exception)
            {
                try
                {
                    sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                    try
                    {
                        try
                        {
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                object x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(a0, a0);
                                H.Sort();
                            }
                            a0 = Array.Find(H.Pairs, H.Find).Item1;
                        }
                        catch (Exception) when (H.Use(a0) != 27)
                        {
                            H.Sort();
                            x1 = H.Make(75);
                            sum = sum * 5 + H.Use2(x2, H.Make(36));
                            throw;
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(x1, a0);
                            object x10 = H.Make(61);
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        H.Sort();
                        H.Direct();
                    }
                    catch (E2)
                    {
                        x2 = H.Pass(H.Make(sum & 63));
                        Pair p11 = H.MakePair(H.Make(58), x2);
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        Pair p12 = H.MakePair(H.Make(sum & 63), a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    C14.Touch();
                    sum = sum * 5 + H.Use(a0);
                    H.Next();
                }
                catch (InvalidOperationException)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
                sum = sum * 5 + H.Use2(H.Make(40), x2);
            }
            GC.Collect();
            x1 = (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(25)));
            x2 = H.Func();
            sum = sum * 5 + H.Use(x2);
            x2 = a0;
            H.Sort();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(97));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                object x5 = H.Func();
                if (H.Rnd(2) == 0)
                {
                    object x6 = H.Make(sum & 63);
                    try
                    {
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(x6, H.Pass(H.Make(sum & 63)));
                        object x7 = Array.Find(H.Pairs, H.Find).Item1;
                    }
                    finally
                    {
                        Array.Sort(H.Two, H.Cmp);
                        Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Act();
                    if (H.Rnd(3) == 0)
                    {
                        for (int i9 = 0; i9 < 3; i9++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x10 = Array.Find(H.Pairs, H.Find).Item1;
                                return sum;
                            }
                            try
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(82) : H.Func())), H.Make(96));
                                x6 = H.Func();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x5);
                            }
                            H.Next();
                        }
                    }
                }
                else
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                }
            }
            sum = sum * 5 + H.Use2(H.Pass(x2), H.Make(sum & 63));
            sum = sum * 5 + H.Use(x1);
            object x11 = H.Func();
            object x12 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                if (H.Rnd(2) == 0)
                {
                    x1 = x1;
                }
                else
                {
                    Array.Sort(H.Two, H.Cmp);
                }
                if (H.Rnd(3) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                    x1 = H.Make(81);
                }
                sum = sum * 5 + H.Use(x1);
                H.Next();
            }
            catch (E2)
            {
                object x3 = H.Make(34);
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
            }
            GC.Collect();
            for (int i4 = 0; i4 < 2; i4++)
            {
                H.Next();
                if (H.Rnd(2) == 0)
                {
                    a0 = null;
                    H.Next();
                    try
                    {
                        x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                        try
                        {
                            object x5 = H.Pass(H.Func());
                        }
                        catch (Exception) when (H.Use(a0) != 34)
                        {
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Act();
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))), H.Make(sum & 63));
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    catch (E2)
                    {
                        H.Next();
                        GC.Collect();
                        sum = sum * 5 + H.Use(a0);
                    }
                }
                else
                {
                    object x6 = H.Make(93);
                    Array.Sort(H.Two, H.Cmp);
                }
                a0 = H.Func();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            a0 = Array.Find(H.Pairs, H.Find).Item1;
            object x7 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(x1, H.Make(78));
            sum = sum * 5 + H.Use(x1);
            object x8 = H.Func();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            GC.WaitForPendingFinalizers();
            x1 = H.Pass(H.Pass(H.Make(36)));
            try
            {
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
            catch (Exception)
            {
                object x3 = H.Make(99);
                sum = sum * 5 + H.Use2(x3, H.Pass(H.Pass(H.Make(67))));
                sum = sum * 5 + H.Use(x1);
            }
            H.Act();
            Pair p4 = H.MakePair(H.Func(), x1);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(16));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = x1;
            for (int i4 = 0; i4 < 3; i4++)
            {
                object x5 = H.Make(49);
                sum = sum * 5 + H.Use(x5);
                try
                {
                    H.Direct();
                    H.Act();
                }
                catch (InvalidOperationException) when (H.Use(x3) != 10)
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x5);
                            }
                            catch (E2)
                            {
                                x1 = H.Make(sum & 63);
                                H.Act();
                                sum = sum * 5 + H.Use(x3);
                                throw;
                            }
                            catch (Exception)
                            {
                                H.Next();
                                C8.Touch();
                                sum = sum * 5 + H.Use(a0);
                            }
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                GC.Collect();
                                object x7 = null;
                            }
                            H.Direct();
                        }
                        H.Direct();
                    }
                    catch (InvalidOperationException)
                    {
                        try
                        {
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                                a0 = H.Make(13);
                            }
                            Pair p9 = H.MakePair(H.Make(sum & 63), x3);
                            H.Next();
                        }
                        catch (E2)
                        {
                            Pair p10 = H.MakePair(H.Make(sum & 63), a0);
                            sum = sum * 5 + H.Use2(H.Func(), x5);
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x11 = H.Make(sum & 63);
                                object x12 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        GC.Collect();
                        sum = sum * 5 + H.Use2(H.Make(72), H.Pass(H.Make(sum & 63)));
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x5);
                }
                catch (Exception)
                {
                    H.Direct();
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(H.Make(69), H.Pass(H.Make(sum & 63)));
                }
                Array.Sort(H.Two, H.Cmp);
            }
            H.Direct();
            object x13 = H.Func();
        }
        sum = sum * 5 + H.Use2(x1, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            try
            {
                GC.Collect();
                C13.Touch();
                H.Sort();
            }
            catch (InvalidOperationException)
            {
                H.Direct();
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                x3 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(29));
                a0 = H.Make(77);
                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            }
            Array.Sort(H.Two, H.Cmp);
            H.Act();
            object x5 = (H.Rnd(2) == 0 ? H.Pass(H.Make(41)) : H.Pass(H.Make(sum & 63)));
            Pair p6 = H.MakePair(H.Func(), x1);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(86));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    try
                    {
                        try
                        {
                            object x6 = H.Make(39);
                            H.Act();
                        }
                        catch (E1)
                        {
                            try
                            {
                                C6.Touch();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (E2) when (H.Use(x1) != 49)
                            {
                                GC.Collect();
                                C5.Touch();
                                sum = sum * 5 + H.Use2(a0, H.Func());
                            }
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        GC.Collect();
                    }
                    catch (Exception) when (H.Use(x1) != 57)
                    {
                        try
                        {
                            try
                            {
                                H.Next();
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x1 : (H.Rnd(2) == 0 ? H.Pass(H.Make(3)) : H.Make(sum & 63))), x1);
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            try
                            {
                                object x7 = H.Pass(H.Make(87));
                                H.Sort();
                                x7 = H.Make(sum & 63);
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            C8.Touch();
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                                break;
                            }
                            else
                            {
                                object x8 = H.Make(sum & 63);
                            }
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x9 = H.Make(sum & 63);
                                C2.Touch();
                            }
                            else
                            {
                                Pair p10 = H.MakePair(H.Make(sum & 63), x2);
                                sum = sum * 5 + H.Use2(H.Pass(H.Func()), null);
                            }
                            try
                            {
                                Pair p11 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : x1) : (H.Rnd(2) == 0 ? H.Func() : H.Make(77))), x2);
                            }
                            catch (Exception) when (H.Use(a0) != 11)
                            {
                                object x12 = H.Pass(H.Pass(H.Pass(H.Make(82))));
                                sum = sum * 5 + H.Use2(H.Func(), H.Func());
                            }
                            object x13 = (H.Rnd(2) == 0 ? H.Pass(H.Make(55)) : x2);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(x2, H.Func());
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Next();
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    x1 = H.Make(41);
                    H.Next();
                }
                Array.Sort(H.Two, H.Cmp);
            }
            Array.Sort(H.Two, H.Cmp);
            H.Direct();
            Pair p14 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), x2);
        }
        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                try
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Make(43), H.Make(sum & 63));
                                Pair p5 = H.MakePair(H.Func(), x3);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        else
                        {
                            try
                            {
                                object x6 = H.Make(sum & 63);
                                object x7 = H.Make(sum & 63);
                                H.Direct();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                        }
                        object x8 = H.Pass(H.Func());
                        C11.Touch();
                    }
                    catch (E1)
                    {
                        Pair p9 = H.MakePair(H.Make(67), x2);
                        object x10 = H.Func();
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
                        throw;
                    }
                    catch (Exception)
                    {
                        H.Act();
                        x3 = x2;
                        sum = sum * 5 + H.Use(x2);
                    }
                    GC.Collect();
                    H.Sort();
                }
                catch (Exception)
                {
                    object x11 = H.Make(11);
                    sum = sum * 5 + H.Use(x2);
                }
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use(x1);
            }
            finally
            {
                object x12 = H.Pass(H.Make(68));
                sum = sum * 5 + H.Use(a0);
            }
            H.Direct();
            object x13 = H.Make(55);
            sum = sum * 5 + H.Use2(H.Make(21), H.Make(93));
            C4.Touch();
            object x14 = H.Make(92);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(x3, null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                x2 = H.Make(32);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1) when (H.Use(x1) != 9)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    try
                    {
                        x2 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(88));
                        if (H.Rnd(3) == 0)
                        {
                            object x5 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x1);
                            break;
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(x1);
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Make(4) : H.Make(52)))));
                                C0.Touch();
                                object x7 = x2;
                            }
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        x2 = H.Pass(H.Func());
                        try
                        {
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : Array.Find(H.Pairs, H.Find).Item1), H.Make(8));
                            H.Direct();
                        }
                        catch (E2)
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                object x9 = H.Make(13);
                                sum = sum * 5 + H.Use2(x1, a0);
                                H.Act();
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x2 : (H.Rnd(2) == 0 ? H.Make(sum & 63) : x1)), x2);
                        }
                        catch (Exception) when (H.Use(x2) != 11)
                        {
                            object x10 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : H.Func());
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        sum = sum * 5 + H.Use2(a0, H.Func());
                    }
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(x2, H.Func());
                }
                H.Direct();
                sum = sum * 5 + H.Use2(a0, H.Func());
            }
            H.Direct();
            sum = sum * 5 + H.Use2(a0, x1);
            object x11 = H.Make(sum & 63);
            object x12 = H.Make(15);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(16))), H.Pass(a0));
            for (int i5 = 0; i5 < 2; i5++)
            {
                Pair p6 = H.MakePair(H.Pass(x1), x2);
                H.Act();
                try
                {
                    p6 = H.MakePair(x3, H.Func());
                    a0 = H.Make(46);
                    H.Next();
                }
                finally
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(x2);
                    }
                    try
                    {
                        object x7 = H.Pass(H.Make(sum & 63));
                        x1 = p6.A;
                        try
                        {
                            x7 = H.Make(sum & 63);
                        }
                        finally
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                GC.WaitForPendingFinalizers();
                                a0 = H.Func();
                                object x9 = H.Make(85);
                            }
                            sum = sum * 5 + H.Use2(H.Make(75), H.Func());
                        }
                        H.Next();
                    }
                    finally
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                    }
                    sum = sum * 5 + H.Use(x3);
                }
            }
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x2);
                }
                else
                {
                    H.Direct();
                    object x10 = H.Make(sum & 63);
                }
                continue;
            }
            else
            {
                for (int i11 = 0; i11 < 3; i11++)
                {
                    Pair p12 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), a0);
                    GC.WaitForPendingFinalizers();
                    x1 = H.Make(sum & 63);
                }
                try
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        H.Direct();
                    }
                    finally
                    {
                        object x13 = H.Make(22);
                        object x14 = (H.Rnd(2) == 0 ? H.Make(87) : H.Make(17));
                        sum = sum * 5 + H.Use2(x1, a0);
                    }
                    H.Next();
                    object x15 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(a0, x1);
                    H.Direct();
                }
                finally
                {
                    a0 = H.Make(sum & 63);
                    H.Act();
                    sum = sum * 5 + H.Use(x2);
                }
                H.Next();
            }
            a0 = (H.Rnd(2) == 0 ? H.Func() : H.Func());
            object x16 = H.Make(sum & 63);
            Pair p17 = H.MakePair(H.Func(), a0);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (E2)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(a0);
                            if (H.Rnd(2) == 0)
                            {
                                object x5 = H.Func();
                                a0 = H.Func();
                            }
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            a0 = H.Make(43);
                            H.Act();
                            Array.Sort(H.Two, H.Cmp);
                            C3.Touch();
                        }
                        catch (E2) when (H.Use(x1) != 16)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            finally
                            {
                                C9.Touch();
                                object x6 = H.Make(77);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Make(5), a0);
                    }
                    H.Direct();
                    H.Next();
                    sum = sum * 5 + H.Use2(a0, H.Func());
                }
                Pair p7 = H.MakePair(x1, x1);
            }
            a0 = x1;
            sum = sum * 5 + H.Use2(H.Make(sum & 63), null);
            object x8 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x8);
            H.Next();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                Pair p5 = H.MakePair(H.Make(94), x3);
                try
                {
                    try
                    {
                        p5 = H.MakePair(x1, x1);
                        H.Next();
                        Pair p6 = H.MakePair(H.Pass(H.Make(5)), p5.A);
                        GC.Collect();
                    }
                    catch (E1)
                    {
                        a0 = H.Make(1);
                        sum = sum * 5 + H.Use2(x3, a0);
                        sum = sum * 5 + H.Use(p5.A);
                    }
                    catch (Exception)
                    {
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(x2);
                            try
                            {
                                x1 = H.Make(sum & 63);
                                p5 = H.MakePair(x1, H.Make(sum & 63));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                x1 = x1;
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            catch (Exception) when (H.Use(x2) != 40)
                            {
                                a0 = (H.Rnd(2) == 0 ? H.Func() : H.Pass(a0));
                                object x8 = H.Make(32);
                                sum = sum * 5 + H.Use2(H.Make(63), H.Make(sum & 63));
                            }
                            GC.Collect();
                            object x9 = H.Make(14);
                            sum = sum * 5 + H.Use(x9);
                        }
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    Pair p10 = H.MakePair(H.Pass(x3), a0);
                }
                finally
                {
                    object x11 = H.Func();
                    object x12 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                }
                H.Direct();
            }
            else
            {
                H.Next();
                try
                {
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), (H.Rnd(2) == 0 ? x2 : x1));
                    sum = sum * 5 + H.Use(x2);
                    x2 = (H.Rnd(2) == 0 ? H.Make(97) : H.Func());
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(x3);
                }
                H.Next();
            }
            if (H.Rnd(3) == 0)
            {
                H.Act();
            }
            for (int i13 = 0; i13 < 2; i13++)
            {
                try
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                    Array.Sort(H.Two, H.Cmp);
                    Pair p14 = H.MakePair(H.Make(sum & 63), x2);
                }
                catch (E2)
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    C1.Touch();
                    sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                }
                H.Next();
            }
            Pair p15 = H.MakePair(H.Make(79), x2);
            H.Next();
        }
        sum = sum * 5 + H.Use2(x3, x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                sum = sum * 5 + H.Use2(x1, H.Make(6));
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        H.Act();
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(x1, H.Pass(a0));
                    }
                    catch (InvalidOperationException) when (H.Use(x2) != 55)
                    {
                        try
                        {
                            x1 = H.Make(14);
                        }
                        finally
                        {
                            object x4 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x2);
                        }
                        C13.Touch();
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(a0, H.Make(98));
                    }
                    GC.Collect();
                    return sum;
                }
                else
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                }
                try
                {
                    x1 = H.Func();
                    C0.Touch();
                    object x5 = H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(45)) : H.Make(90)));
                }
                catch (Exception)
                {
                    try
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Pair p6 = H.MakePair(H.Pass(H.Make(99)), x2);
                                continue;
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception) when (H.Use(x2) != 5)
                        {
                            sum = sum * 5 + H.Use2(a0, a0);
                            a0 = H.Pass(H.Make(sum & 63));
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.Collect();
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use2(x2, H.Make(80));
                }
                GC.Collect();
            }
            catch (InvalidOperationException)
            {
                object x7 = a0;
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(a0, x2);
                sum = sum * 5 + H.Use2(H.Make(86), H.Func());
            }
            C8.Touch();
            x2 = H.Make(sum & 63);
            H.Direct();
            H.Next();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            a0 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x1);
            x2 = x2;
            object x4 = (H.Rnd(2) == 0 ? x2 : H.Make(sum & 63));
            object x5 = H.Make(64);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            H.Next();
            if (H.Rnd(2) == 0)
            {
                object x3 = H.Func();
                sum = sum * 5 + H.Use(a0);
            }
            sum = sum * 5 + H.Use(a0);
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(H.Make(89), H.Pass(H.Func()));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use2(x2, H.Make(66));
            }
            else
            {
                object x4 = Array.Find(H.Pairs, H.Find).Item1;
            }
            try
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x1);
                        H.Direct();
                        sum = sum * 5 + H.Use(x2);
                        return sum;
                    }
                    Array.Sort(H.Two, H.Cmp);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2) when (H.Use(x2) != 49)
                {
                    try
                    {
                        a0 = H.Make(sum & 63);
                        C10.Touch();
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(a0, H.Make(17));
                }
                catch (Exception) when (H.Use(x2) != 7)
                {
                    C2.Touch();
                    sum = sum * 5 + H.Use(x2);
                }
                Array.Sort(H.Two, H.Cmp);
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use2(x2, H.Make(79));
                    Pair p5 = H.MakePair(H.Make(sum & 63), x2);
                    sum = sum * 5 + H.Use2(x2, H.Pass((H.Rnd(2) == 0 ? H.Make(83) : H.Make(sum & 63))));
                }
                for (int i6 = 0; i6 < 2; i6++)
                {
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                    object x7 = H.Func();
                    H.Next();
                    x2 = x7;
                }
                H.Direct();
            }
            catch (E1)
            {
                object x8 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x2);
            }
            x1 = a0;
            object x9 = a0;
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(2) == 0)
            {
                a0 = H.Make(sum & 63);
                continue;
            }
            else
            {
                sum = sum * 5 + H.Use(x1);
                try
                {
                    Pair p3 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), a0);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)))));
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            object x4 = H.Func();
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                                H.Sort();
                            }
                            else
                            {
                                GC.Collect();
                            }
                            sum = sum * 5 + H.Use2(H.Make(0), Array.Find(H.Pairs, H.Find).Item1);
                        }
                    }
                    catch (E1) when (H.Use(a0) != 10)
                    {
                        GC.Collect();
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, a0);
                                a0 = H.Func();
                                x1 = H.Pass((H.Rnd(2) == 0 ? a0 : H.Make(73)));
                            }
                            catch (InvalidOperationException)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                H.Next();
                                H.Sort();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Direct();
                            H.Next();
                            H.Act();
                        }
                        catch (InvalidOperationException)
                        {
                            x1 = H.Make(78);
                            sum = sum * 5 + H.Use2(H.Make(79), H.Make(49));
                        }
                        H.Act();
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    H.Next();
                    sum = sum * 5 + H.Use2(a0, H.Pass(a0));
                }
                catch (Exception)
                {
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    throw;
                }
                H.Direct();
            }
            object x5 = (H.Rnd(2) == 0 ? H.Pass((H.Rnd(2) == 0 ? H.Make(84) : H.Make(sum & 63))) : H.Make(sum & 63));
            H.Direct();
            a0 = H.Pass(H.Func());
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x1);
            x3 = H.Make(36);
            sum = sum * 5 + H.Use(a0);
            if (H.Rnd(3) == 0)
            {
                try
                {
                    x2 = H.Make(82);
                    GC.Collect();
                }
                finally
                {
                    Pair p5 = H.MakePair(a0, x2);
                    x2 = H.Make(6);
                    sum = sum * 5 + H.Use(x1);
                }
                GC.Collect();
                for (int i6 = 0; i6 < 2; i6++)
                {
                    C3.Touch();
                    sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(43))), (H.Rnd(2) == 0 ? x2 : H.Make(sum & 63)));
                }
                try
                {
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            object x8 = x1;
                            object x9 = H.Make(31);
                            if (H.Rnd(2) == 0)
                            {
                                C10.Touch();
                                sum = sum * 5 + H.Use(a0);
                                return sum;
                            }
                            break;
                        }
                        object x10 = x2;
                        sum = sum * 5 + H.Use(a0);
                        object x11 = H.Make(sum & 63);
                        object x12 = H.Make(sum & 63);
                    }
                    x2 = H.Func();
                }
                catch (InvalidOperationException) when (H.Use(x2) != 46)
                {
                    object x13 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Make(64), H.Make(sum & 63));
                    throw;
                }
                catch (Exception)
                {
                    x1 = H.Make(26);
                    sum = sum * 5 + H.Use2(H.Func(), H.Make(31));
                }
                H.Next();
            }
            sum = sum * 5 + H.Use(x2);
            Array.Sort(H.Two, H.Cmp);
            object x14 = H.Make(60);
        }
        sum = sum * 5 + H.Use2(x1, H.Make(36));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                H.Direct();
                if (H.Rnd(2) == 0)
                {
                    x2 = x2;
                    break;
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                try
                {
                    a0 = (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63));
                }
                finally
                {
                    try
                    {
                        try
                        {
                            a0 = H.Make(1);
                            Pair p5 = H.MakePair(H.Pass(H.Make(19)), a0);
                            try
                            {
                                H.Next();
                                H.Act();
                                Pair p6 = H.MakePair(H.Pass(H.Make(sum & 63)), x3);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                object x7 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                            }
                            C13.Touch();
                            H.Next();
                        }
                        catch (E2) when (H.Use(x1) != 51)
                        {
                            sum = sum * 5 + H.Use(x3);
                            H.Direct();
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        H.Act();
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(59));
                        H.Direct();
                    }
                    catch (Exception)
                    {
                        Pair p8 = H.MakePair(H.Make(sum & 63), x2);
                        H.Sort();
                        sum = sum * 5 + H.Use2(H.Make(11), H.Make(67));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                }
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use2(a0, H.Make(62));
                sum = sum * 5 + H.Use2(x1, H.Make(50));
            }
            Array.Sort(H.Two, H.Cmp);
            Pair p9 = H.MakePair(H.Make(sum & 63), x2);
            object x10 = H.Pass(H.Func());
            x2 = H.Pass(p9.B);
            sum = sum * 5 + H.Use(p9.A);
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Make(93)), H.Make(sum & 63));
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
                try
                {
                    H.Next();
                    object x4 = H.Make(sum & 63);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2)
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                        H.Next();
                    }
                    catch (E2)
                    {
                        H.Act();
                        sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? null : H.Make(35))), H.Make(45));
                    }
                    catch (Exception) when (H.Use(x1) != 3)
                    {
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            x2 = H.Make(56);
                            object x6 = H.Make(33);
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    if (H.Rnd(2) == 0)
                    {
                        H.Direct();
                        x2 = H.Make(58);
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(x2);
                                object x8 = H.Func();
                                object x9 = (H.Rnd(2) == 0 ? null : H.Make(sum & 63));
                                x2 = H.Pass(H.Make(2));
                            }
                        }
                        catch (Exception)
                        {
                            object x10 = H.Make(57);
                            sum = sum * 5 + H.Use(x10);
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                    }
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(3))) : H.Func()));
                }
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use(x2);
                Pair p11 = H.MakePair(H.Func(), a0);
                sum = sum * 5 + H.Use2(H.Pass(H.Make(12)), H.Make(88));
            }
            H.Act();
            Pair p12 = H.MakePair(H.Func(), x1);
            x2 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(a0);
            a0 = H.Make(23);
            H.Next();
            x1 = H.Make(25);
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
            object x4 = H.Make(73);
            GC.WaitForPendingFinalizers();
            for (int i5 = 0; i5 < 2; i5++)
            {
                object x6 = (H.Rnd(2) == 0 ? H.Func() : H.Make(97));
                try
                {
                    H.Act();
                }
                catch (E2)
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Func(), H.Func());
                        C2.Touch();
                        Pair p7 = H.MakePair(H.Make(4), a0);
                        H.Sort();
                    }
                    finally
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x6);
                        sum = sum * 5 + H.Use(a0);
                    }
                    if (H.Rnd(3) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            x1 = H.Make(sum & 63);
                            try
                            {
                                x6 = H.Make(sum & 63);
                                H.Direct();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                x4 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x6, H.Pass(H.Make(51)));
                                sum = sum * 5 + H.Use(x6);
                                throw;
                            }
                            H.Next();
                            break;
                        }
                        try
                        {
                            Pair p8 = H.MakePair(H.Make(sum & 63), x2);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Pair p9 = H.MakePair(H.Make(sum & 63), x4);
                                object x10 = H.Make(sum & 63);
                                x4 = (H.Rnd(2) == 0 ? H.Func() : H.Make(65));
                                break;
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    else
                    {
                        x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func());
                        sum = sum * 5 + H.Use(x1);
                    }
                    sum = sum * 5 + H.Use2(x4, H.Make(99));
                }
                catch (Exception)
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(H.Make(31), H.Func());
                }
                H.Direct();
            }
            try
            {
                object x11 = H.Make(49);
                H.Next();
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                sum = sum * 5 + H.Use2(x4, H.Func());
            }
            catch (Exception)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            H.Act();
            sum = sum * 5 + H.Use(x4);
        }
        sum = sum * 5 + H.Use2(null, Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            x1 = H.Func();
            H.Sort();
            object x5 = a0;
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(x2);
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(4)));
                        GC.WaitForPendingFinalizers();
                    }
                    x1 = H.Make(9);
                }
                catch (E2) when (H.Use(x2) != 26)
                {
                    x3 = H.Func();
                    sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Make(56) : H.Make(10)));
                    throw;
                }
                catch (Exception)
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(a0);
                        }
                        else
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                x1 = (H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63))));
                            }
                        }
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        x5 = x2;
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x1);
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                x5 = H.Pass(H.Func());
                                x1 = H.Func();
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                            }
                            catch (E1) when (H.Use(x3) != 57)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                                object x7 = H.Make(15);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                Pair p8 = H.MakePair(H.Func(), x2);
                                sum = sum * 5 + H.Use(x3);
                                throw;
                            }
                            C10.Touch();
                            continue;
                        }
                        else
                        {
                            object x9 = H.Make(6);
                            GC.Collect();
                        }
                        sum = sum * 5 + H.Use2(x1, H.Make(28));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            object x10 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            try
            {
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(9)));
                object x3 = Array.Find(H.Pairs, H.Find).Item1;
                x3 = x1;
                H.Direct();
            }
            finally
            {
                object x4 = H.Make(74);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            }
            sum = sum * 5 + H.Use(a0);
            Array.Sort(H.Two, H.Cmp);
            if (H.Rnd(3) == 0)
            {
                a0 = H.Pass(H.Make(sum & 63));
                break;
            }
            Pair p5 = H.MakePair(H.Pass(a0), x1);
            C2.Touch();
        }
        sum = sum * 5 + H.Use2(H.Make(4), a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            C4.Touch();
            sum = sum * 5 + H.Use2(H.Make(50), H.Pass(H.Make(32)));
            C7.Touch();
            sum = sum * 5 + H.Use2(x1, H.Func());
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(a0);
                GC.WaitForPendingFinalizers();
            }
            else
            {
                H.Direct();
                try
                {
                    GC.WaitForPendingFinalizers();
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        GC.Collect();
                        H.Act();
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(48)), H.Func());
                    }
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        object x7 = x1;
                        x7 = H.Make(sum & 63);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException) when (H.Use(a0) != 53)
                {
                    Pair p8 = H.MakePair(H.Make(sum & 63), x1);
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Direct();
            sum = sum * 5 + H.Use(x1);
            object x3 = H.Make(sum & 63);
            try
            {
                object x4 = H.Make(sum & 63);
                if (H.Rnd(3) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                x4 = H.Make(31);
                                a0 = H.Make(6);
                                H.Next();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x4);
                            }
                            break;
                        }
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(98), H.Make(sum & 63));
                                GC.Collect();
                                sum = sum * 5 + H.Use2(H.Make(87), H.Make(sum & 63));
                                H.Next();
                            }
                            catch (E2) when (H.Use(x4) != 28)
                            {
                                sum = sum * 5 + H.Use(x3);
                                x4 = x4;
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            GC.Collect();
                            if (H.Rnd(3) == 0)
                            {
                                object x6 = H.Make(59);
                                break;
                            }
                            else
                            {
                                x1 = H.Pass(H.Make(sum & 63));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            sum = sum * 5 + H.Use2(x4, x4);
                            x3 = x3;
                        }
                        x1 = H.Make(65);
                    }
                    Pair p7 = H.MakePair(H.Make(50), x4);
                    sum = sum * 5 + H.Use2(H.Make(70), Array.Find(H.Pairs, H.Find).Item1);
                }
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x3);
            }
            H.Direct();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
            H.Direct();
            Array.Sort(H.Two, H.Cmp);
            x1 = a0;
            object x3 = H.Make(11);
            if (H.Rnd(2) == 0)
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    try
                    {
                        H.Sort();
                        a0 = H.Make(39);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        object x4 = H.Func();
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            GC.WaitForPendingFinalizers();
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, H.Func());
                                H.Direct();
                            }
                            catch (E1)
                            {
                                x4 = H.Make(73);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                GC.WaitForPendingFinalizers();
                                x4 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        catch (InvalidOperationException)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                                break;
                            }
                            try
                            {
                                H.Direct();
                                object x6 = H.Make(8);
                                GC.Collect();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x3);
                            }
                            sum = sum * 5 + H.Use(x4);
                        }
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Sort();
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        sum = sum * 5 + H.Use(a0);
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            H.Next();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(94));
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(8));
                        }
                        H.Next();
                        Pair p8 = H.MakePair((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(15) : H.Func()) : H.Make(sum & 63)), a0);
                        x3 = H.Make(80);
                        x3 = H.Make(sum & 63);
                    }
                }
                catch (E1) when (H.Use(x1) != 9)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
                Pair p9 = H.MakePair(H.Make(43), a0);
            }
            else
            {
                Array.Sort(H.Two, H.Cmp);
            }
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    try
                    {
                        object x6 = Array.Find(H.Pairs, H.Find).Item1;
                        GC.Collect();
                    }
                    catch (InvalidOperationException)
                    {
                        Pair p7 = H.MakePair(x2, x1);
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            try
                            {
                                object x9 = a0;
                                Array.Sort(H.Two, H.Cmp);
                                p7 = H.MakePair(p7.A, H.Pass(H.Make(43)));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                object x10 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use2(x2, a0);
                                throw;
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(42));
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            H.Direct();
                            try
                            {
                                x1 = H.Make(sum & 63);
                                H.Sort();
                            }
                            catch (InvalidOperationException) when (H.Use(x3) != 18)
                            {
                                sum = sum * 5 + H.Use(p7.A);
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    }
                    C12.Touch();
                    Pair p11 = H.MakePair(H.Pass(H.Make(sum & 63)), x3);
                    try
                    {
                        Pair p12 = H.MakePair(H.Pass(p11.A), x2);
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                x1 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                Pair p13 = H.MakePair(H.Make(sum & 63), p12.A);
                                GC.Collect();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                Pair p14 = H.MakePair(H.Pass(H.Pass(H.Make(sum & 63))), x1);
                                sum = sum * 5 + H.Use2(H.Func(), a0);
                            }
                        }
                        catch (E2)
                        {
                            object x15 = H.Make(98);
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? H.Make(18) : H.Make(sum & 63)));
                        }
                        catch (Exception)
                        {
                            p12 = H.MakePair(x2, H.Pass(H.Make(sum & 63)));
                            try
                            {
                                Pair p16 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                                C13.Touch();
                                object x17 = x1;
                                GC.Collect();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x18 = H.Make(23);
                                sum = sum * 5 + H.Use(p12.B);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Direct();
                    }
                    catch (E1)
                    {
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x3, H.Pass(H.Make(sum & 63)));
                    }
                    p11 = H.MakePair(x2, H.Make(sum & 63));
                }
                sum = sum * 5 + H.Use2(a0, H.Make(41));
                H.Next();
            }
            finally
            {
                x2 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63)));
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            GC.WaitForPendingFinalizers();
            a0 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
            H.Next();
            x2 = Array.Find(H.Pairs, H.Find).Item1;
            object x19 = H.Pass(H.Make(sum & 63));
            object x20 = x1;
        }
        sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(x1)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Make(7);
            for (int i4 = 0; i4 < 2; i4++)
            {
                x3 = H.Make(19);
                x1 = H.Make(36);
                a0 = H.Make(sum & 63);
            }
            x3 = H.Make(34);
            object x5 = H.Make(2);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(52));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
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
                    try
                    {
                        try
                        {
                            object x5 = null;
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                H.Sort();
                                object x7 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x7);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                        catch (E1)
                        {
                            try
                            {
                                object x8 = H.Pass(H.Make(sum & 63));
                                object x9 = H.Make(89);
                                H.Act();
                            }
                            catch (E1)
                            {
                                object x10 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)));
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                H.Next();
                                object x11 = x3;
                                sum = sum * 5 + H.Use(x3);
                            }
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? x2 : Array.Find(H.Pairs, H.Find).Item1));
                            throw;
                        }
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            object x12 = H.Make(64);
                            sum = sum * 5 + H.Use(a0);
                            GC.Collect();
                            H.Direct();
                        }
                        catch (Exception)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(x3));
                        }
                        H.Sort();
                    }
                    catch (E1)
                    {
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(a0, x3);
                    }
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(x2);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                }
                H.Sort();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x3);
                throw;
            }
            catch (Exception) when (H.Use(x3) != 35)
            {
                sum = sum * 5 + H.Use2(x3, H.Make(75));
                sum = sum * 5 + H.Use(x3);
            }
            sum = sum * 5 + H.Use2(H.Func(), H.Make(72));
            object x13 = H.Make(sum & 63);
            x1 = H.Make(51);
            H.Next();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(a0);
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    object x4 = H.Make(33);
                }
                catch (InvalidOperationException) when (H.Use(x1) != 50)
                {
                    x1 = H.Make(61);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(a0, H.Func());
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                for (int i5 = 0; i5 < 3; i5++)
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2) when (H.Use(x1) != 9)
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            C12.Touch();
                            try
                            {
                                H.Next();
                                x1 = H.Make(42);
                                sum = sum * 5 + H.Use2(H.Make(32), H.Make(77));
                                H.Sort();
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Direct();
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                            }
                            H.Next();
                            break;
                        }
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                    }
                    GC.WaitForPendingFinalizers();
                    object x6 = H.Make(sum & 63);
                    x6 = H.Make(sum & 63);
                    H.Next();
                    x6 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(26))) : (H.Rnd(2) == 0 ? x1 : H.Make(32)));
                }
                sum = sum * 5 + H.Use2(a0, H.Make(82));
                object x7 = a0;
                sum = sum * 5 + H.Use2(x1, H.Func());
            }
            GC.WaitForPendingFinalizers();
            H.Next();
            sum = sum * 5 + H.Use(x1);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            Pair p4 = H.MakePair(H.Pass(H.Make(38)), x1);
            p4 = H.MakePair(x1, Array.Find(H.Pairs, H.Find).Item1);
            H.Direct();
            C0.Touch();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                try
                {
                    object x5 = H.Make(55);
                    GC.Collect();
                }
                catch (InvalidOperationException)
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        try
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(x2);
                                object x9 = H.Make(95);
                                Array.Sort(H.Two, H.Cmp);
                            }
                        }
                        catch (E1)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            if (H.Rnd(3) == 0)
                            {
                                H.Direct();
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                                return sum;
                            }
                            else
                            {
                                H.Direct();
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (E1)
                            {
                                object x10 = H.Make(sum & 63);
                                object x11 = H.Make(8);
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                throw;
                            }
                            H.Direct();
                            object x12 = H.Make(10);
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(0)), x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x2);
                        GC.WaitForPendingFinalizers();
                        for (int i13 = 0; i13 < 3; i13++)
                        {
                            try
                            {
                                GC.WaitForPendingFinalizers();
                            }
                            finally
                            {
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x3);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(H.Make(10), H.Make(sum & 63));
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(x2, H.Make(73));
                            }
                            else
                            {
                                x3 = H.Make(18);
                            }
                            Pair p14 = H.MakePair(H.Pass(H.Make(59)), x3);
                        }
                    }
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    a0 = H.Pass(H.Pass(H.Make(sum & 63)));
                    sum = sum * 5 + H.Use(x3);
                }
                H.Act();
            }
            else
            {
                x1 = x1;
            }
            C12.Touch();
            x2 = H.Pass(H.Make(sum & 63));
            Pair p15 = H.MakePair(H.Pass(H.Func()), x3);
            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
            H.Next();
            object x16 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(H.Make(68), x2);
            object x6 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : a0);
            p5 = H.MakePair(p5.A, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
            for (int i7 = 0; i7 < 2; i7++)
            {
                for (int i8 = 0; i8 < 3; i8++)
                {
                    sum = sum * 5 + H.Use2(x3, H.Make(97));
                    if (H.Rnd(3) == 0)
                    {
                        H.Sort();
                        C8.Touch();
                    }
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            object x9 = H.Make(94);
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                object x10 = x1;
                                Pair p11 = H.MakePair(H.Func(), x1);
                            }
                            catch (E2)
                            {
                                object x12 = H.Make(33);
                                sum = sum * 5 + H.Use(p5.A);
                            }
                            catch (Exception)
                            {
                                Pair p13 = H.MakePair(H.Make(0), x2);
                                object x14 = H.Func();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(48));
                            }
                            H.Next();
                            H.Direct();
                        }
                        catch (Exception)
                        {
                            object x15 = H.Make(24);
                            sum = sum * 5 + H.Use(p5.B);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        break;
                    }
                    sum = sum * 5 + H.Use(a0);
                    object x16 = H.Make(sum & 63);
                }
                a0 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(17));
                H.Next();
                sum = sum * 5 + H.Use(p5.A);
            }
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
            H.Next();
            H.Next();
            object x4 = H.Pass(H.Pass(H.Make(1)));
            try
            {
                try
                {
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x4);
                    }
                    catch (E2) when (H.Use(x1) != 23)
                    {
                        sum = sum * 5 + H.Use2(a0, null);
                        sum = sum * 5 + H.Use2(H.Make(41), Array.Find(H.Pairs, H.Find).Item1);
                        throw;
                    }
                    catch (Exception) when (H.Use(x4) != 26)
                    {
                        sum = sum * 5 + H.Use2(H.Make(67), H.Pass(H.Make(sum & 63)));
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                                H.Direct();
                                H.Act();
                            }
                            catch (Exception)
                            {
                                Pair p5 = H.MakePair(H.Make(sum & 63), x4);
                                sum = sum * 5 + H.Use(x4);
                            }
                            GC.WaitForPendingFinalizers();
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? a0 : H.Make(36)));
                                H.Sort();
                                object x6 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(99)));
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x4);
                                sum = sum * 5 + H.Use(x2);
                                throw;
                            }
                            catch (Exception)
                            {
                                a0 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x4, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            H.Next();
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                    C12.Touch();
                }
                catch (E1)
                {
                    x1 = H.Make(95);
                    sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    try
                    {
                        object x7 = H.Make(sum & 63);
                    }
                    finally
                    {
                        object x8 = H.Pass(H.Make(sum & 63));
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.Collect();
                    try
                    {
                        C11.Touch();
                        H.Sort();
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        try
                        {
                            x1 = H.Pass(H.Make(sum & 63));
                        }
                        catch (E2) when (H.Use(a0) != 32)
                        {
                            try
                            {
                                H.Direct();
                            }
                            catch (InvalidOperationException)
                            {
                                object x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x2, x9);
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            GC.Collect();
                            x4 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(20));
                            sum = sum * 5 + H.Use(a0);
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
                }
                C4.Touch();
                Pair p10 = H.MakePair(a0, x4);
                GC.WaitForPendingFinalizers();
            }
            catch (InvalidOperationException)
            {
                H.Act();
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                Pair p11 = H.MakePair(H.Make(79), x1);
                object x12 = H.Func();
                sum = sum * 5 + H.Use2(a0, H.Func());
            }
            Array.Sort(H.Two, H.Cmp);
            GC.WaitForPendingFinalizers();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : x1), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            try
            {
                H.Direct();
                object x5 = x2;
                GC.Collect();
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(a0);
                Pair p6 = H.MakePair(H.Make(21), a0);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                throw;
            }
            GC.Collect();
            sum = sum * 5 + H.Use2(a0, x1);
            sum = sum * 5 + H.Use(x2);
            if (H.Rnd(3) == 0)
            {
                for (int i7 = 0; i7 < 2; i7++)
                {
                    try
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                Pair p8 = H.MakePair(H.Make(79), x2);
                                sum = sum * 5 + H.Use(x3);
                            }
                            else
                            {
                                object x9 = H.Make(sum & 63);
                            }
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(x3);
                            object x10 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            object x11 = H.Pass(x2);
                            x11 = x11;
                            H.Direct();
                            continue;
                        }
                        else
                        {
                            sum = sum * 5 + H.Use2(x2, H.Make(61));
                        }
                        object x12 = H.Make(58);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    x3 = x1;
                    sum = sum * 5 + H.Use2(x2, H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))));
                    x3 = H.Pass(H.Func());
                    H.Act();
                }
                Array.Sort(H.Two, H.Cmp);
                continue;
            }
            else
            {
                Array.Sort(H.Two, H.Cmp);
                Array.Sort(H.Two, H.Cmp);
            }
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Pass(null);
            H.Sort();
            a0 = H.Pass(x3);
            for (int i4 = 0; i4 < 2; i4++)
            {
                Array.Sort(H.Two, H.Cmp);
                H.Direct();
            }
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use(a0);
            }
            finally
            {
                a0 = H.Pass(a0);
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            if (H.Rnd(3) == 0)
            {
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
                continue;
            }
            else
            {
                object x3 = Array.Find(H.Pairs, H.Find).Item1;
            }
            try
            {
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    Pair p4 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                    try
                    {
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x1, H.Make(78));
                        }
                        catch (E2)
                        {
                            a0 = H.Func();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            x1 = H.Make(76);
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.WaitForPendingFinalizers();
                        try
                        {
                            sum = sum * 5 + H.Use(p4.A);
                            a0 = null;
                            H.Next();
                        }
                        finally
                        {
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                        x1 = H.Make(45);
                        H.Next();
                    }
                    finally
                    {
                        a0 = H.Make(69);
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                    }
                    H.Direct();
                    H.Sort();
                }
                finally
                {
                    H.Next();
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
                H.Direct();
                object x5 = H.Make(sum & 63);
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                H.Sort();
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            C8.Touch();
            sum = sum * 5 + H.Use(x1);
            object x6 = a0;
            Pair p7 = H.MakePair(H.Make(40), x1);
        }
        sum = sum * 5 + H.Use2(H.Make(54), (H.Rnd(2) == 0 ? x1 : H.Func()));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(52));
            for (int i4 = 0; i4 < 2; i4++)
            {
                if (H.Rnd(3) == 0)
                {
                    GC.Collect();
                    object x5 = H.Make(sum & 63);
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        try
                        {
                            x5 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(98));
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                            }
                            else
                            {
                                GC.Collect();
                                H.Direct();
                            }
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x2);
                        }
                        C9.Touch();
                        C5.Touch();
                    }
                    catch (E2)
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x6 = Array.Find(H.Pairs, H.Find).Item1;
                                x2 = H.Make(49);
                                sum = sum * 5 + H.Use(a0);
                            }
                            else
                            {
                                H.Act();
                            }
                        }
                        finally
                        {
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(H.Make(65), H.Make(41));
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        x2 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x2);
                    }
                }
                H.Direct();
            }
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.Collect();
            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x3);
            try
            {
                sum = sum * 5 + H.Use(a0);
                Pair p5 = H.MakePair(H.Make(43), x2);
                if (H.Rnd(3) == 0)
                {
                    object x6 = a0;
                    try
                    {
                        object x7 = H.Pass(H.Make(44));
                        Pair p8 = H.MakePair(H.Make(2), a0);
                        try
                        {
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                                Pair p10 = H.MakePair(H.Make(61), x1);
                            }
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                GC.Collect();
                            }
                            catch (InvalidOperationException)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(p8.A);
                            }
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use2(H.Make(66), H.Pass(H.Make(53)));
                            H.Next();
                            sum = sum * 5 + H.Use2(x3, H.Func());
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException) when (H.Use(x1) != 5)
                    {
                        p5 = H.MakePair(a0, null);
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    a0 = Array.Find(H.Pairs, H.Find).Item1;
                }
            }
            catch (Exception) when (H.Use(x1) != 38)
            {
                H.Sort();
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x2);
            }
            H.Next();
            x1 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
            H.Sort();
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
            if (H.Rnd(3) == 0)
            {
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(H.Make(96), H.Func());
                break;
            }
            H.Direct();
            try
            {
                sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(92) : H.Make(sum & 63))), H.Func());
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                try
                {
                    try
                    {
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x6 = H.Make(sum & 63);
                                object x7 = x6;
                                object x8 = (H.Rnd(2) == 0 ? null : H.Make(95));
                                break;
                            }
                            else
                            {
                                GC.Collect();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            try
                            {
                                Pair p9 = H.MakePair(H.Func(), x2);
                                sum = sum * 5 + H.Use2(p9.B, x3);
                                H.Next();
                            }
                            catch (InvalidOperationException) when (H.Use(x2) != 28)
                            {
                                object x10 = H.Make(48);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use2(x3, H.Make(29));
                            }
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use(x1);
                        C8.Touch();
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x1);
                        for (int i11 = 0; i11 < 3; i11++)
                        {
                            try
                            {
                                Pair p12 = H.MakePair(H.Make(sum & 63), x3);
                                H.Next();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? x2 : H.Make(44)));
                                sum = sum * 5 + H.Use2(x2, H.Make(73));
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            object x13 = H.Pass(H.Make(46));
                            H.Next();
                            H.Act();
                        }
                        continue;
                    }
                    object x14 = x3;
                    sum = sum * 5 + H.Use(a0);
                }
                GC.Collect();
                object x15 = H.Func();
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            object x16 = H.Pass(H.Pass(H.Make(sum & 63)));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Next();
            for (int i3 = 0; i3 < 3; i3++)
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    H.Sort();
                    GC.WaitForPendingFinalizers();
                    C14.Touch();
                    try
                    {
                        a0 = H.Pass(H.Func());
                        H.Sort();
                        object x5 = a0;
                    }
                    catch (Exception)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            H.Next();
                        }
                        catch (E1)
                        {
                            Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                a0 = H.Make(71);
                object x7 = a0;
            }
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(a0);
            H.Next();
            try
            {
                object x8 = H.Func();
                sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(86)));
                object x9 = (H.Rnd(2) == 0 ? H.Make(75) : H.Pass(H.Make(72)));
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                a0 = H.Make(0);
                object x10 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(80) : H.Pass(x1)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(x1, H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func())));
            }
            H.Direct();
            Pair p3 = H.MakePair(H.Make(86), a0);
            for (int i4 = 0; i4 < 2; i4++)
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    sum = sum * 5 + H.Use(x1);
                    H.Sort();
                    GC.Collect();
                    H.Act();
                    try
                    {
                        Pair p6 = H.MakePair(H.Make(41), a0);
                        if (H.Rnd(3) == 0)
                        {
                            p3 = H.MakePair(x1, H.Pass(a0));
                            if (H.Rnd(2) == 0)
                            {
                                Pair p7 = H.MakePair(H.Make(84), x1);
                            }
                            continue;
                        }
                        H.Next();
                    }
                    catch (E1)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(a0, H.Pass(x1));
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        object x8 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use(p3.A);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x1);
                        H.Act();
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Sort();
                }
                object x9 = H.Pass((H.Rnd(2) == 0 ? H.Make(48) : H.Make(61)));
                sum = sum * 5 + H.Use(x1);
                Pair p10 = H.MakePair(H.Make(sum & 63), x9);
            }
            H.Act();
            sum = sum * 5 + H.Use2(a0, H.Func());
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.Collect();
            for (int i5 = 0; i5 < 2; i5++)
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        Pair p7 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
                    }
                    else
                    {
                        try
                        {
                            H.Act();
                            a0 = a0;
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Sort();
                            }
                            catch (Exception) when (H.Use(x1) != 48)
                            {
                                sum = sum * 5 + H.Use(x2);
                                x2 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : x3);
                                sum = sum * 5 + H.Use2(x3, H.Pass(x3));
                            }
                            H.Next();
                        }
                        catch (E1)
                        {
                            x1 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass(H.Make(33)));
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Pair p8 = H.MakePair(H.Pass(H.Make(38)), x2);
                            }
                            catch (InvalidOperationException)
                            {
                                x2 = H.Func();
                                C1.Touch();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x3);
                            }
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : H.Make(1)), H.Make(sum & 63));
                            throw;
                        }
                        GC.Collect();
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use2(x3, H.Func());
                H.Direct();
                object x9 = H.Pass((H.Rnd(2) == 0 ? H.Make(88) : H.Make(2)));
            }
            H.Direct();
            x1 = x1;
            object x10 = (H.Rnd(2) == 0 ? x3 : H.Make(83));
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = null;
            try
            {
                a0 = (H.Rnd(2) == 0 ? H.Make(83) : H.Make(10));
                x2 = H.Make(sum & 63);
            }
            catch (E1)
            {
                object x6 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x2);
            }
            Array.Sort(H.Two, H.Cmp);
            try
            {
                H.Direct();
                H.Sort();
            }
            catch (Exception)
            {
                x3 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x3);
            }
            H.Direct();
            H.Act();
            H.Direct();
            if (H.Rnd(3) == 0)
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            Pair p7 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(x2, H.Func());
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Act();
                        GC.Collect();
                        return sum;
                    }
                    try
                    {
                        H.Act();
                        try
                        {
                            Pair p8 = H.MakePair(H.Pass(x1), x2);
                            Pair p9 = H.MakePair(H.Pass(H.Pass(a0)), x2);
                            x3 = H.Make(39);
                            GC.Collect();
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(x5);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        for (int i10 = 0; i10 < 3; i10++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x11 = H.Pass(H.Func());
                                break;
                            }
                            H.Direct();
                            object x12 = (H.Rnd(2) == 0 ? H.Make(25) : H.Func());
                            H.Direct();
                        }
                        sum = sum * 5 + H.Use(x3);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Direct();
                }
                catch (Exception)
                {
                    try
                    {
                        x1 = H.Func();
                        C7.Touch();
                        C12.Touch();
                    }
                    catch (InvalidOperationException)
                    {
                        x3 = H.Func();
                        H.Sort();
                        sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                    }
                    catch (Exception) when (H.Use(x1) != 47)
                    {
                        sum = sum * 5 + H.Use(x3);
                        sum = sum * 5 + H.Use(x3);
                    }
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(48) : H.Make(sum & 63)), (H.Rnd(2) == 0 ? H.Make(10) : x3));
                    throw;
                }
                x1 = H.Make(72);
            }
            else
            {
                x5 = Array.Find(H.Pairs, H.Find).Item1;
            }
        }
        sum = sum * 5 + H.Use(x2);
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
