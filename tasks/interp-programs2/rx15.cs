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
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (InvalidOperationException)
                    {
                        Pair p3 = H.MakePair(a0, x1);
                        H.Direct();
                        sum = sum * 5 + H.Use2(a0, a0);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(H.Make(9), H.Pass(null));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (InvalidOperationException)
                {
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(5));
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                H.Next();
                sum = sum * 5 + H.Use2(H.Make(96), H.Pass(H.Make(sum & 63)));
                throw;
            }
            try
            {
                if (H.Rnd(3) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                    object x4 = H.Make(sum & 63);
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        Array.Sort(H.Two, H.Cmp);
                        a0 = H.Pass(H.Make(sum & 63));
                    }
                    finally
                    {
                        Pair p5 = H.MakePair(H.Make(sum & 63), x4);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Direct();
                }
                H.Next();
            }
            catch (E1)
            {
                H.Act();
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                H.Act();
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            H.Next();
            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
            H.Act();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(28));
        }
        sum = sum * 5 + H.Use2(a0, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Sort();
            try
            {
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1)
            {
                H.Direct();
                try
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(40));
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        Pair p4 = H.MakePair(H.Make(97), x2);
                        sum = sum * 5 + H.Use(x1);
                        H.Sort();
                    }
                    catch (InvalidOperationException) when (H.Use(x2) != 16)
                    {
                        x1 = null;
                        if (H.Rnd(2) == 0)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            break;
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    GC.Collect();
                }
                catch (Exception)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        sum = sum * 5 + H.Use(x1);
                        object x6 = H.Make(sum & 63);
                        C2.Touch();
                        if (H.Rnd(3) == 0)
                        {
                            Pair p7 = H.MakePair(x1, x6);
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(45));
                                x2 = x2;
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                C10.Touch();
                                a0 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use(p7.B);
                            }
                            H.Direct();
                            return sum;
                        }
                        else
                        {
                            H.Direct();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        H.Next();
                    }
                    object x8 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(x2, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                }
                sum = sum * 5 + H.Use2(H.Make(42), H.Make(sum & 63));
            }
            sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(32)));
            object x9 = null;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                sum = sum * 5 + H.Use2(x2, H.Make(17));
                H.Next();
            }
            finally
            {
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    if (H.Rnd(3) == 0)
                    {
                        object x5 = H.Pass(H.Make(62));
                        H.Next();
                        Pair p6 = H.MakePair(H.Pass(H.Make(74)), x2);
                    }
                    else
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    object x7 = H.Pass(H.Pass(H.Make(92)));
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use(x3);
            }
            x3 = H.Pass(a0);
            for (int i8 = 0; i8 < 3; i8++)
            {
                try
                {
                    x2 = H.Make(39);
                    C9.Touch();
                }
                finally
                {
                    try
                    {
                        Pair p9 = H.MakePair(x3, x1);
                        x2 = H.Make(47);
                    }
                    finally
                    {
                        Pair p10 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                        sum = sum * 5 + H.Use(x2);
                    }
                    sum = sum * 5 + H.Use(x2);
                }
                H.Next();
                object x11 = H.Func();
                H.Next();
            }
            sum = sum * 5 + H.Use2(x2, H.Func());
            H.Next();
        }
        sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(77)))), (H.Rnd(2) == 0 ? H.Make(24) : H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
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
                    H.Next();
                    Pair p5 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                }
                catch (E2)
                {
                    C3.Touch();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                try
                {
                    Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                }
                catch (InvalidOperationException)
                {
                    try
                    {
                        H.Act();
                        x1 = x2;
                        GC.Collect();
                    }
                    catch (E1)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                                Pair p7 = H.MakePair(H.Func(), a0);
                                Array.Sort(H.Two, H.Cmp);
                                continue;
                            }
                            GC.WaitForPendingFinalizers();
                            try
                            {
                                x1 = H.Func();
                                object x8 = H.Make(sum & 63);
                            }
                            finally
                            {
                                Pair p9 = H.MakePair(H.Make(sum & 63), x2);
                                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x1);
                            }
                            continue;
                        }
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        object x10 = a0;
                        sum = sum * 5 + H.Use2(H.Make(64), H.Make(45));
                    }
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use2(x1, H.Make(4));
                }
                catch (Exception)
                {
                    x1 = (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(sum & 63)));
                    sum = sum * 5 + H.Use(x3);
                }
                GC.Collect();
                sum = sum * 5 + H.Use(a0);
            }
            H.Direct();
            Pair p11 = H.MakePair(H.Make(80), x1);
            Pair p12 = H.MakePair(H.Make(16), x2);
            sum = sum * 5 + H.Use(x1);
            a0 = H.Pass(a0);
        }
        sum = sum * 5 + H.Use2(a0, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(H.Func(), x1);
            object x4 = H.Func();
            x4 = H.Pass(H.Make(27));
            a0 = H.Pass(H.Make(sum & 63));
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        object x6 = Array.Find(H.Pairs, H.Find).Item1;
                        continue;
                    }
                    a0 = H.Make(sum & 63);
                    Array.Sort(H.Two, H.Cmp);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
            finally
            {
                x1 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(x1);
            }
            H.Sort();
            try
            {
                a0 = H.Make(sum & 63);
                H.Sort();
            }
            finally
            {
                sum = sum * 5 + H.Use2(x1, a0);
                sum = sum * 5 + H.Use2(x1, H.Func());
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            H.Next();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                try
                {
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        try
                        {
                            try
                            {
                                object x4 = H.Pass(H.Make(sum & 63));
                                H.Act();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception) when (H.Use(x1) != 13)
                            {
                                x1 = H.Pass(H.Func());
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(H.Make(49), H.Make(9));
                            }
                            sum = sum * 5 + H.Use(a0);
                            H.Next();
                        }
                        catch (E2) when (H.Use(a0) != 10)
                        {
                            sum = sum * 5 + H.Use2(x1, H.Make(69));
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        catch (Exception)
                        {
                            a0 = x1;
                            GC.Collect();
                            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        Pair p5 = H.MakePair(a0, a0);
                        object x6 = H.Func();
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                            try
                            {
                                a0 = H.Make(60);
                                H.Next();
                            }
                            catch (E2) when (H.Use(x1) != 60)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            p5 = H.MakePair(a0, H.Make(73));
                        }
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1) when (H.Use(x1) != 17)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                    throw;
                }
                catch (Exception)
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Pass(x1), H.Pass((H.Rnd(2) == 0 ? a0 : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)))));
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        Pair p8 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    for (int i9 = 0; i9 < 3; i9++)
                    {
                        H.Sort();
                        H.Direct();
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
                H.Sort();
            }
            finally
            {
                sum = sum * 5 + H.Use2(a0, a0);
                GC.Collect();
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
            }
            H.Direct();
            object x10 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? a0 : Array.Find(H.Pairs, H.Find).Item1), H.Make(20));
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(H.Make(90), x1);
            try
            {
                sum = sum * 5 + H.Use(x1);
                p3 = H.MakePair(a0, H.Func());
                H.Direct();
            }
            catch (E2)
            {
                H.Direct();
                if (H.Rnd(3) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                object x4 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                p3 = H.MakePair(x1, (H.Rnd(2) == 0 ? a0 : H.Make(21)));
                                object x5 = H.Make(89);
                                sum = sum * 5 + H.Use2(H.Make(16), p3.A);
                                throw;
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use(x1);
                            continue;
                        }
                        else
                        {
                            Array.Sort(H.Two, H.Cmp);
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                        }
                        Pair p7 = H.MakePair(H.Make(98), x1);
                        H.Next();
                    }
                }
                else
                {
                    object x8 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func());
                }
                sum = sum * 5 + H.Use2(x1, H.Func());
                throw;
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), (H.Rnd(2) == 0 ? a0 : H.Pass(H.Make(34))));
                object x9 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(x1, H.Make(13));
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
            x1 = x1;
        }
        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
            catch (Exception)
            {
                try
                {
                    x1 = x1;
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                            x1 = H.Make(48);
                        }
                        catch (InvalidOperationException)
                        {
                            C4.Touch();
                            GC.Collect();
                            sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                        }
                        catch (Exception)
                        {
                            try
                            {
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x2, H.Make(73));
                            }
                            catch (E2) when (H.Use(a0) != 7)
                            {
                                x1 = (H.Rnd(2) == 0 ? a0 : H.Pass(H.Make(62)));
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                        }
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Pair p5 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), x1);
                                sum = sum * 5 + H.Use(x3);
                                a0 = Array.Find(H.Pairs, H.Find).Item1;
                            }
                            H.Direct();
                        }
                        catch (E2)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x2, x2);
                                object x6 = null;
                                C7.Touch();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x3, H.Make(60));
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x2);
                        }
                        C12.Touch();
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                object x7 = H.Pass(H.Make(sum & 63));
                                object x8 = H.Make(26);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x2);
                            }
                            GC.WaitForPendingFinalizers();
                            continue;
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(x3);
                            sum = sum * 5 + H.Use2(x1, x2);
                        }
                    }
                    finally
                    {
                        a0 = H.Func();
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Next();
                    object x9 = x3;
                    H.Next();
                }
                catch (Exception) when (H.Use(x2) != 11)
                {
                    x1 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(x2, x2);
                }
                catch (Exception) when (H.Use(a0) != 15)
                {
                    sum = sum * 5 + H.Use2(H.Make(26), H.Make(sum & 63));
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            H.Direct();
            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Func());
            object x10 = null;
            sum = sum * 5 + H.Use2(H.Make(78), null);
            x1 = H.Make(sum & 63);
            H.Direct();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(H.Func(), a0);
            try
            {
                Pair p6 = H.MakePair(H.Make(49), x1);
                p6 = H.MakePair(p6.B, x3);
            }
            catch (E1)
            {
                object x7 = H.Make(0);
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x2 : H.Make(99)), H.Func());
            }
            GC.Collect();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x3);
            Pair p8 = H.MakePair(H.Make(sum & 63), x1);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = (H.Rnd(2) == 0 ? H.Make(21) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(56)));
            Pair p3 = H.MakePair(x1, x1);
            p3 = H.MakePair(a0, Array.Find(H.Pairs, H.Find).Item1);
            try
            {
                GC.WaitForPendingFinalizers();
                C9.Touch();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    object x5 = H.Make(96);
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            GC.WaitForPendingFinalizers();
                            H.Direct();
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(p3.B);
                            sum = sum * 5 + H.Use(x5);
                        }
                        sum = sum * 5 + H.Use(x1);
                        if (H.Rnd(3) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Direct();
                                C6.Touch();
                                object x6 = H.Func();
                            }
                            else
                            {
                                GC.Collect();
                            }
                            if (H.Rnd(2) == 0)
                            {
                                H.Direct();
                                H.Direct();
                                continue;
                            }
                            break;
                        }
                        else
                        {
                            Array.Sort(H.Two, H.Cmp);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        object x7 = H.Make(5);
                        sum = sum * 5 + H.Use2(H.Make(22), H.Make(sum & 63));
                    }
                }
                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(x1);
            }
            object x9 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(82));
            sum = sum * 5 + H.Use(x9);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Act();
            sum = sum * 5 + H.Use(x1);
            Pair p3 = H.MakePair(a0, a0);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
            for (int i4 = 0; i4 < 2; i4++)
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    H.Direct();
                }
                finally
                {
                    sum = sum * 5 + H.Use2(x1, null);
                    try
                    {
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            a0 = x1;
                            try
                            {
                                sum = sum * 5 + H.Use(p3.A);
                            }
                            catch (E2)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(80));
                            }
                            catch (Exception)
                            {
                                Pair p6 = H.MakePair(p3.A, p3.A);
                                object x7 = H.Func();
                                sum = sum * 5 + H.Use2(H.Make(19), (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Pass(H.Make(sum & 63)))));
                            }
                            H.Direct();
                        }
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use2(H.Make(51), H.Make(86));
                        x1 = H.Make(90);
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        object x8 = (H.Rnd(2) == 0 ? H.Make(95) : H.Make(26));
                        sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                        throw;
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                }
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use(x1);
                Pair p9 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x2);
            Pair p4 = H.MakePair(H.Make(29), x2);
            C11.Touch();
            try
            {
                sum = sum * 5 + H.Use(x1);
                for (int i5 = 0; i5 < 3; i5++)
                {
                    H.Next();
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        object x7 = H.Func();
                        sum = sum * 5 + H.Use(p4.A);
                        a0 = H.Make(73);
                        x1 = null;
                        H.Act();
                    }
                    Pair p8 = H.MakePair(H.Func(), x2);
                    for (int i9 = 0; i9 < 3; i9++)
                    {
                        object x10 = H.Make(33);
                        H.Direct();
                    }
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                }
                sum = sum * 5 + H.Use(x2);
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                Pair p11 = H.MakePair(H.Func(), x1);
                sum = sum * 5 + H.Use2(null, x2);
            }
            H.Direct();
            Pair p12 = H.MakePair(H.Make(28), x1);
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                sum = sum * 5 + H.Use2(H.Make(80), H.Make(sum & 63));
                try
                {
                    Pair p6 = H.MakePair(H.Pass(H.Make(sum & 63)), x2);
                    Pair p7 = H.MakePair(H.Make(98), x3);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException) when (H.Use(x2) != 8)
                {
                    if (H.Rnd(3) == 0)
                    {
                        object x8 = a0;
                        for (int i9 = 0; i9 < 2; i9++)
                        {
                            object x10 = H.Make(sum & 63);
                            a0 = H.Pass(x10);
                            try
                            {
                                C7.Touch();
                                sum = sum * 5 + H.Use(x3);
                                H.Act();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(H.Make(85), H.Pass(H.Func()));
                                x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x3, H.Func());
                            }
                            catch (Exception)
                            {
                                GC.WaitForPendingFinalizers();
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.Collect();
                        }
                        Array.Sort(H.Two, H.Cmp);
                        break;
                    }
                    else
                    {
                        x3 = x3;
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception) when (H.Use(x2) != 22)
                {
                    sum = sum * 5 + H.Use2(H.Make(39), x2);
                    Pair p11 = H.MakePair(H.Make(sum & 63), x1);
                    sum = sum * 5 + H.Use2(H.Make(48), H.Make(sum & 63));
                }
                H.Act();
            }
            Array.Sort(H.Two, H.Cmp);
            H.Sort();
            Pair p12 = H.MakePair(H.Make(30), x3);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            GC.Collect();
            object x4 = x2;
            object x5 = H.Make(82);
            Array.Sort(H.Two, H.Cmp);
            H.Next();
            sum = sum * 5 + H.Use2(x4, H.Make(73));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                if (H.Rnd(2) == 0)
                {
                    H.Sort();
                    Pair p5 = H.MakePair(H.Make(5), x2);
                }
                try
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : a0)));
                            }
                            finally
                            {
                                object x6 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                a0 = H.Make(sum & 63);
                                Pair p8 = H.MakePair(H.Func(), x1);
                                sum = sum * 5 + H.Use(x2);
                                x1 = H.Func();
                                H.Next();
                            }
                            x2 = H.Pass(H.Make(26));
                            return sum;
                        }
                        else
                        {
                            H.Direct();
                        }
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                        H.Direct();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                    H.Next();
                }
                finally
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                object x9 = H.Make(40);
            }
            object x10 = Array.Find(H.Pairs, H.Find).Item1;
            object x11 = H.Pass(H.Make(sum & 63));
            sum = sum * 5 + H.Use(x11);
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                object x4 = H.Make(92);
                try
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x4);
                        object x5 = H.Make(91);
                        H.Next();
                    }
                    catch (Exception)
                    {
                        try
                        {
                            object x6 = Array.Find(H.Pairs, H.Find).Item1;
                            x1 = Array.Find(H.Pairs, H.Find).Item1;
                        }
                        finally
                        {
                            object x7 = null;
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        H.Next();
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(38));
                    }
                    H.Direct();
                    try
                    {
                        a0 = H.Make(26);
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(29)), H.Make(sum & 63));
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            x4 = H.Func();
                        }
                        x1 = Array.Find(H.Pairs, H.Find).Item1;
                    }
                    finally
                    {
                        try
                        {
                            H.Act();
                            H.Sort();
                            if (H.Rnd(2) == 0)
                            {
                                Pair p9 = H.MakePair(H.Make(53), a0);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Func()));
                                C8.Touch();
                            }
                        }
                        catch (Exception) when (H.Use(x1) != 27)
                        {
                            object x10 = H.Make(33);
                            sum = sum * 5 + H.Use(x4);
                        }
                        C6.Touch();
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Make(sum & 63)));
                        sum = sum * 5 + H.Use2(H.Make(70), H.Make(sum & 63));
                    }
                    H.Direct();
                }
                catch (E1)
                {
                    x1 = H.Pass(x4);
                    sum = sum * 5 + H.Use(x4);
                }
                H.Sort();
            }
            x1 = H.Make(29);
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            Pair p11 = H.MakePair(H.Make(sum & 63), a0);
            Array.Sort(H.Two, H.Cmp);
            a0 = (H.Rnd(2) == 0 ? x1 : H.Func());
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(H.Make(35), H.Make(61));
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
                x1 = x1;
            }
            catch (E2)
            {
                try
                {
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        try
                        {
                            try
                            {
                                object x5 = Array.Find(H.Pairs, H.Find).Item1;
                                object x6 = H.Make(57);
                            }
                            catch (E1)
                            {
                                object x7 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Act();
                            Pair p8 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Pass(H.Make(sum & 63)))), x1);
                            sum = sum * 5 + H.Use(a0);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(H.Make(52), H.Make(31));
                            object x9 = H.Pass(H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                    }
                    try
                    {
                        a0 = H.Make(55);
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(a0);
                        H.Act();
                    }
                    catch (InvalidOperationException) when (H.Use(x1) != 56)
                    {
                        try
                        {
                            object x10 = Array.Find(H.Pairs, H.Find).Item1;
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Act();
                        a0 = H.Pass(H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(H.Make(94), H.Make(37));
                    }
                    catch (Exception) when (H.Use(x1) != 52)
                    {
                        Pair p11 = H.MakePair(H.Make(sum & 63), x2);
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                    GC.Collect();
                }
                catch (E1)
                {
                    Pair p12 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Act();
                try
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(81)));
                    a0 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use2(x2, H.Make(64));
                }
                finally
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x2);
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            sum = sum * 5 + H.Use2(x1, x1);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
            x2 = H.Make(49);
            H.Act();
            Pair p13 = H.MakePair(H.Func(), a0);
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                H.Direct();
                H.Next();
            }
            catch (E1)
            {
                try
                {
                    try
                    {
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            H.Direct();
                            object x5 = H.Pass(H.Make(sum & 63));
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(x5, x2);
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(x2, H.Make(40));
                                continue;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(x2);
                                Pair p6 = H.MakePair(x2, x1);
                            }
                        }
                        try
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                H.Direct();
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                                object x8 = H.Func();
                            }
                            C11.Touch();
                        }
                        finally
                        {
                            Pair p9 = H.MakePair(H.Make(70), x2);
                            p9 = H.MakePair(x1, H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(a0, H.Func());
                        }
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use(a0);
                        object x10 = H.Func();
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use(x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    object x11 = x2;
                    x1 = Array.Find(H.Pairs, H.Find).Item1;
                    H.Next();
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? null : a0));
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    Pair p12 = H.MakePair(H.Make(sum & 63), x1);
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                H.Direct();
                a0 = H.Pass(H.Make(sum & 63));
                sum = sum * 5 + H.Use(x1);
            }
            GC.WaitForPendingFinalizers();
            H.Next();
            object x13 = H.Make(sum & 63);
            object x14 = null;
            H.Next();
        }
        sum = sum * 5 + H.Use2(a0, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(H.Pass(x1), H.Make(sum & 63));
            try
            {
                H.Next();
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                H.Act();
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception) when (H.Use(x3) != 35)
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(x2, H.Func());
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x3, H.Make(50));
                                H.Direct();
                            }
                            catch (E1)
                            {
                                object x6 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                x3 = H.Make(40);
                                sum = sum * 5 + H.Use2(a0, H.Make(27));
                                H.Next();
                            }
                            finally
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            C14.Touch();
                            object x7 = a0;
                            object x8 = null;
                        }
                    }
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(19));
                    sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                }
                catch (Exception)
                {
                    object x9 = a0;
                    sum = sum * 5 + H.Use(x2);
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            GC.WaitForPendingFinalizers();
            x3 = H.Make(91);
            x3 = x2;
            H.Next();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(H.Make(sum & 63), x1);
            sum = sum * 5 + H.Use2(H.Func(), H.Make(7));
            try
            {
                object x6 = H.Make(sum & 63);
            }
            catch (Exception)
            {
                if (H.Rnd(2) == 0)
                {
                    object x7 = x2;
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        C0.Touch();
                    }
                    catch (E1) when (H.Use(x3) != 34)
                    {
                        p5 = H.MakePair(a0, x7);
                        if (H.Rnd(2) == 0)
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                p5 = H.MakePair(x7, H.Make(sum & 63));
                                object x9 = H.Make(94);
                                H.Next();
                                x2 = H.Make(86);
                                x7 = (H.Rnd(2) == 0 ? a0 : H.Func());
                            }
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
                }
                else
                {
                    try
                    {
                        for (int i10 = 0; i10 < 2; i10++)
                        {
                            object x11 = H.Pass(x3);
                            H.Direct();
                            Array.Sort(H.Two, H.Cmp);
                            object x12 = H.Func();
                            try
                            {
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(x12));
                                C1.Touch();
                            }
                            finally
                            {
                                x1 = H.Func();
                                sum = sum * 5 + H.Use2(x12, H.Make(sum & 63));
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        try
                        {
                            sum = sum * 5 + H.Use(x3);
                            GC.WaitForPendingFinalizers();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(x2, H.Func());
                            H.Next();
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Sort();
                        H.Direct();
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Direct();
                }
                sum = sum * 5 + H.Use2(x3, x3);
            }
            GC.Collect();
            GC.WaitForPendingFinalizers();
            object x13 = (H.Rnd(2) == 0 ? a0 : x1);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(null, H.Func());
            object x4 = H.Make(65);
            for (int i5 = 0; i5 < 2; i5++)
            {
                Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                object x7 = null;
                try
                {
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        try
                        {
                            x4 = H.Make(sum & 63);
                            if (H.Rnd(3) == 0)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                                continue;
                            }
                            sum = sum * 5 + H.Use(x1);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use2(x2, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                            try
                            {
                                H.Direct();
                                Pair p9 = H.MakePair(x1, p6.A);
                                H.Direct();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x4);
                                H.Next();
                                sum = sum * 5 + H.Use(x4);
                            }
                            C2.Touch();
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception) when (H.Use(x2) != 32)
                        {
                            try
                            {
                                x2 = H.Make(sum & 63);
                                x1 = x4;
                                H.Direct();
                            }
                            catch (E2)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x7);
                            }
                            catch (Exception)
                            {
                                object x10 = H.Func();
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x4);
                                throw;
                            }
                            H.Act();
                            Pair p11 = H.MakePair(H.Pass(H.Make(75)), x4);
                            sum = sum * 5 + H.Use(x4);
                            throw;
                        }
                        C12.Touch();
                        Pair p12 = H.MakePair(H.Make(sum & 63), x2);
                    }
                    object x13 = H.Make(sum & 63);
                    GC.Collect();
                }
                catch (E1)
                {
                    x2 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                    object x14 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
            H.Direct();
            sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? x1 : H.Make(sum & 63))), H.Make(sum & 63));
            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x1);
            H.Next();
            if (H.Rnd(3) == 0)
            {
                object x4 = H.Func();
                GC.Collect();
                Pair p5 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
            }
            for (int i6 = 0; i6 < 3; i6++)
            {
                sum = sum * 5 + H.Use(x2);
                x2 = (H.Rnd(2) == 0 ? x1 : x1);
            }
            H.Direct();
            H.Act();
            for (int i7 = 0; i7 < 3; i7++)
            {
                sum = sum * 5 + H.Use2(a0, a0);
                if (H.Rnd(3) == 0)
                {
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                object x9 = Array.Find(H.Pairs, H.Find).Item1;
                                object x10 = H.Make(sum & 63);
                                C9.Touch();
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Act();
                            GC.WaitForPendingFinalizers();
                        }
                        finally
                        {
                            x2 = H.Pass(H.Pass(a0));
                            sum = sum * 5 + H.Use(a0);
                        }
                        a0 = H.Pass(H.Pass(x1));
                        sum = sum * 5 + H.Use(a0);
                        object x11 = x2;
                        object x12 = H.Func();
                    }
                    break;
                }
                object x13 = H.Func();
                Pair p14 = H.MakePair((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : x2), a0);
                Array.Sort(H.Two, H.Cmp);
            }
        }
        sum = sum * 5 + H.Use2(H.Make(81), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                sum = sum * 5 + H.Use2(a0, H.Func());
                Pair p4 = H.MakePair(H.Make(sum & 63), x2);
                object x5 = H.Make(44);
                GC.WaitForPendingFinalizers();
            }
            catch (E2)
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                C3.Touch();
                                H.Sort();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            catch (Exception) when (H.Use(x2) != 35)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E2)
                        {
                            try
                            {
                                object x8 = H.Make(sum & 63);
                                object x9 = H.Make(98);
                                H.Act();
                            }
                            finally
                            {
                                object x10 = H.Pass(H.Pass(H.Pass(H.Make(80))));
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(23)));
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Func(), x2);
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x11 = x2;
                                H.Direct();
                                break;
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(a0);
                        H.Direct();
                    }
                    object x12 = null;
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x12);
                }
                object x13 = H.Pass(H.Pass(H.Make(3)));
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Make(50);
            x2 = H.Make(48);
            H.Direct();
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? null : H.Pass(H.Make(sum & 63))), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Act();
            x1 = H.Make(95);
            if (H.Rnd(3) == 0)
            {
                H.Next();
                Array.Sort(H.Two, H.Cmp);
            }
            try
            {
                try
                {
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        sum = sum * 5 + H.Use(a0);
                        H.Next();
                        object x4 = H.Make(sum & 63);
                    }
                    try
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(12));
                        sum = sum * 5 + H.Use(x1);
                        try
                        {
                            try
                            {
                                H.Next();
                                x1 = a0;
                                object x5 = H.Make(sum & 63);
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception) when (H.Use(a0) != 40)
                            {
                                Pair p6 = H.MakePair(H.Pass(H.Pass(a0)), a0);
                                H.Next();
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(86)));
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Make(86), H.Make(57));
                        }
                        catch (E2) when (H.Use(a0) != 2)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(66));
                        }
                        catch (Exception)
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                H.Direct();
                                Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                                p8 = H.MakePair(p8.A, H.Pass(H.Pass(H.Make(63))));
                                H.Next();
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.Collect();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            Pair p9 = H.MakePair(x1, a0);
                            x1 = x1;
                            H.Next();
                            GC.WaitForPendingFinalizers();
                        }
                        catch (Exception)
                        {
                            object x10 = H.Func();
                            GC.Collect();
                            sum = sum * 5 + H.Use2(a0, x1);
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use(x1);
                    }
                    Pair p11 = H.MakePair(H.Pass(H.Func()), a0);
                    H.Next();
                }
                catch (E2) when (H.Use(a0) != 32)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    H.Act();
                    GC.Collect();
                    sum = sum * 5 + H.Use(x1);
                }
                H.Act();
                sum = sum * 5 + H.Use2(a0, H.Make(85));
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                object x12 = a0;
                x12 = H.Make(15);
                sum = sum * 5 + H.Use(a0);
            }
            H.Act();
            object x13 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                GC.Collect();
                C9.Touch();
            }
            catch (InvalidOperationException)
            {
                try
                {
                    object x4 = Array.Find(H.Pairs, H.Find).Item1;
                }
                finally
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            try
                            {
                                Pair p5 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                                object x6 = (H.Rnd(2) == 0 ? H.Make(65) : H.Func());
                                H.Act();
                            }
                            catch (Exception)
                            {
                                Pair p7 = H.MakePair(H.Make(61), x2);
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                x2 = x1;
                            }
                            sum = sum * 5 + H.Use2(a0, x1);
                            throw;
                        }
                        H.Act();
                    }
                    sum = sum * 5 + H.Use(x2);
                }
                H.Direct();
                for (int i8 = 0; i8 < 3; i8++)
                {
                    C1.Touch();
                    object x9 = x2;
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(35));
                                H.Sort();
                            }
                            catch (InvalidOperationException)
                            {
                                GC.Collect();
                                object x10 = H.Pass(H.Make(49));
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        catch (E1)
                        {
                            x2 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x9);
                        }
                        GC.Collect();
                    }
                    catch (InvalidOperationException)
                    {
                        try
                        {
                            try
                            {
                                x1 = H.Pass(H.Make(99));
                                H.Next();
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception) when (H.Use(x1) != 46)
                            {
                                object x11 = H.Func();
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.Collect();
                            GC.Collect();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                Pair p12 = H.MakePair(H.Make(47), x9);
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Next();
                            H.Next();
                            sum = sum * 5 + H.Use2(a0, H.Func());
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                    object x13 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use(x13);
                }
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                Pair p14 = H.MakePair(a0, x1);
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63)));
            }
            object x15 = H.Func();
            sum = sum * 5 + H.Use(x2);
            H.Next();
            object x16 = x2;
            object x17 = x2;
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            C12.Touch();
            for (int i3 = 0; i3 < 3; i3++)
            {
                sum = sum * 5 + H.Use2(x1, H.Func());
                try
                {
                    Pair p4 = H.MakePair(H.Make(sum & 63), x1);
                    H.Direct();
                }
                finally
                {
                    H.Next();
                    C11.Touch();
                    sum = sum * 5 + H.Use(a0);
                }
            }
            if (H.Rnd(3) == 0)
            {
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    GC.WaitForPendingFinalizers();
                }
                finally
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(x1, H.Make(24));
                }
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use(x1);
                if (H.Rnd(3) == 0)
                {
                    x1 = H.Make(sum & 63);
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(x1);
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
                                continue;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        break;
                    }
                    else
                    {
                        a0 = H.Pass((H.Rnd(2) == 0 ? H.Make(9) : H.Make(79)));
                        object x5 = (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63));
                    }
                }
                else
                {
                    C3.Touch();
                }
            }
            else
            {
                a0 = H.Make(sum & 63);
                Pair p6 = H.MakePair(H.Make(sum & 63), x1);
            }
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(1)));
            a0 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(H.Make(69), x2);
            Array.Sort(H.Two, H.Cmp);
            for (int i6 = 0; i6 < 2; i6++)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(a0);
                if (H.Rnd(3) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                    continue;
                }
                object x7 = H.Make(sum & 63);
            }
            try
            {
                try
                {
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception) when (H.Use(x1) != 56)
                            {
                                C6.Touch();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(58));
                                sum = sum * 5 + H.Use2(H.Make(65), H.Pass(H.Func()));
                            }
                            H.Direct();
                            break;
                        }
                        x3 = H.Make(67);
                        try
                        {
                            try
                            {
                                x3 = H.Make(sum & 63);
                                object x9 = H.Func();
                                object x10 = H.Pass(H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                C10.Touch();
                                p5 = H.MakePair(x2, H.Pass(H.Make(62)));
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Direct();
                            for (int i11 = 0; i11 < 2; i11++)
                            {
                                object x12 = H.Pass(H.Make(33));
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x2);
                            }
                            try
                            {
                                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                                object x13 = x1;
                                H.Direct();
                            }
                            catch (E2) when (H.Use(a0) != 38)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use2(x1, H.Make(33));
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(p5.A, H.Func());
                            }
                            GC.Collect();
                        }
                        catch (Exception)
                        {
                            x2 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63));
                            H.Act();
                            sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Make(sum & 63)));
                        }
                        H.Sort();
                    }
                    Pair p14 = H.MakePair(H.Make(84), p5.B);
                    H.Next();
                }
                catch (Exception) when (H.Use(x2) != 41)
                {
                    object x15 = H.Make(59);
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? null : H.Make(72)), x3);
                }
                catch (Exception)
                {
                    object x16 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(x2, H.Make(52));
                    throw;
                }
                H.Next();
                sum = sum * 5 + H.Use(x3);
                object x17 = H.Make(33);
            }
            catch (Exception)
            {
                GC.WaitForPendingFinalizers();
                H.Next();
                sum = sum * 5 + H.Use(x3);
                throw;
            }
            C12.Touch();
            object x18 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = H.Func();
            if (H.Rnd(3) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
            }
            a0 = H.Pass(x1);
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    sum = sum * 5 + H.Use2(a0, H.Func());
                    object x4 = H.Make(sum & 63);
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        try
                        {
                            object x6 = a0;
                            sum = sum * 5 + H.Use(a0);
                            x6 = H.Make(sum & 63);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            Pair p7 = H.MakePair(H.Make(sum & 63), a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        C1.Touch();
                        try
                        {
                            Pair p8 = H.MakePair(x4, x1);
                            C2.Touch();
                        }
                        catch (InvalidOperationException)
                        {
                            C6.Touch();
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Act();
                        object x9 = H.Make(94);
                    }
                    H.Sort();
                }
                catch (E2) when (H.Use(a0) != 8)
                {
                    object x10 = H.Func();
                    sum = sum * 5 + H.Use2(x1, H.Make(91));
                }
                sum = sum * 5 + H.Use(a0);
            }
            object x11 = H.Func();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = H.Func();
            a0 = H.Make(34);
            for (int i3 = 0; i3 < 3; i3++)
            {
                object x4 = H.Make(14);
                try
                {
                    x4 = H.Pass(H.Func());
                    a0 = H.Make(43);
                    H.Act();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(1));
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                }
                catch (Exception)
                {
                    C1.Touch();
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), x1);
                }
                try
                {
                    object x5 = H.Pass(H.Make(3));
                    H.Act();
                    sum = sum * 5 + H.Use(x5);
                    C2.Touch();
                }
                catch (Exception)
                {
                    Pair p6 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                    sum = sum * 5 + H.Use(x4);
                }
                GC.WaitForPendingFinalizers();
                Pair p7 = H.MakePair(a0, x4);
                try
                {
                    x1 = Array.Find(H.Pairs, H.Find).Item1;
                    H.Next();
                }
                catch (InvalidOperationException) when (H.Use(p7.B) != 26)
                {
                    sum = sum * 5 + H.Use(x1);
                    H.Act();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
                    sum = sum * 5 + H.Use(x4);
                }
                H.Act();
            }
            sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? x1 : x1));
            object x8 = H.Pass((H.Rnd(2) == 0 ? H.Make(98) : a0));
            object x9 = H.Make(82);
            H.Next();
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                for (int i3 = 0; i3 < 2; i3++)
                {
                    H.Act();
                    Pair p4 = H.MakePair(H.Make(68), a0);
                    H.Next();
                    try
                    {
                        object x5 = H.Make(sum & 63);
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use(p4.B);
                        H.Act();
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    GC.Collect();
                }
                try
                {
                    a0 = H.Func();
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        try
                        {
                            object x7 = x1;
                            object x8 = H.Make(66);
                            H.Direct();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(H.Make(25), Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(11));
                        }
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
                        sum = sum * 5 + H.Use(x1);
                        a0 = H.Make(sum & 63);
                        object x9 = H.Make(sum & 63);
                    }
                    sum = sum * 5 + H.Use2(H.Func(), x1);
                }
                catch (E2) when (H.Use(x1) != 37)
                {
                    Pair p10 = H.MakePair(H.Make(81), a0);
                    object x11 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Act();
            }
            catch (Exception)
            {
                C0.Touch();
                sum = sum * 5 + H.Use2(a0, null);
            }
            H.Act();
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(null, H.Make(32));
            a0 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
            H.Direct();
            Pair p12 = H.MakePair(x1, x1);
        }
        sum = sum * 5 + H.Use2(H.Make(88), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Func();
            try
            {
                object x4 = H.Pass(H.Make(sum & 63));
                H.Next();
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(H.Make(55), H.Make(83));
            }
            catch (Exception)
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    GC.Collect();
                    object x6 = H.Pass((H.Rnd(2) == 0 ? H.Make(59) : H.Make(sum & 63)));
                }
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
            H.Next();
            H.Next();
        }
        sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    try
                    {
                        object x6 = x1;
                        try
                        {
                            object x7 = H.Pass(x1);
                            H.Direct();
                            H.Sort();
                        }
                        catch (InvalidOperationException)
                        {
                            GC.WaitForPendingFinalizers();
                            H.Sort();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                        if (H.Rnd(2) == 0)
                        {
                            a0 = a0;
                            a0 = H.Func();
                            if (H.Rnd(3) == 0)
                            {
                                C13.Touch();
                                x6 = x6;
                                object x8 = H.Make(sum & 63);
                            }
                            break;
                        }
                        else
                        {
                            object x9 = H.Make(90);
                        }
                        H.Next();
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Func());
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    catch (Exception) when (H.Use(x2) != 5)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Act();
                    x1 = (H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? H.Make(99) : H.Make(sum & 63)));
                    H.Direct();
                    sum = sum * 5 + H.Use(x1);
                }
                x2 = H.Make(39);
                object x10 = x1;
                a0 = H.Func();
            }
            sum = sum * 5 + H.Use(x2);
            object x11 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Func()) : a0);
            sum = sum * 5 + H.Use2(a0, H.Make(49));
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Make(35)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Direct();
            GC.WaitForPendingFinalizers();
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        object x4 = H.Pass(H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(x4, H.Make(35));
                    }
                    catch (InvalidOperationException) when (H.Use(x1) != 15)
                    {
                        sum = sum * 5 + H.Use(x1);
                        if (H.Rnd(3) == 0)
                        {
                            H.Sort();
                            sum = sum * 5 + H.Use(a0);
                            continue;
                        }
                        else
                        {
                            if (H.Rnd(2) == 0)
                            {
                                x2 = H.Make(sum & 63);
                                break;
                            }
                        }
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                    }
                    GC.Collect();
                    object x5 = H.Make(sum & 63);
                    object x6 = H.Pass(x1);
                }
                else
                {
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(95)));
                }
                a0 = H.Make(75);
                H.Next();
                break;
            }
            else
            {
                x2 = H.Pass(H.Make(49));
                x2 = H.Func();
            }
            object x7 = (H.Rnd(2) == 0 ? H.Make(48) : H.Make(sum & 63));
            object x8 = H.Func();
            sum = sum * 5 + H.Use2(x1, H.Make(8));
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            C0.Touch();
            sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63)))), H.Make(sum & 63));
            Pair p4 = H.MakePair(H.Func(), x1);
            p4 = H.MakePair(x1, Array.Find(H.Pairs, H.Find).Item1);
            for (int i5 = 0; i5 < 3; i5++)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
            }
            object x6 = H.Func();
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                C13.Touch();
                H.Next();
            }
            catch (InvalidOperationException)
            {
                H.Direct();
                sum = sum * 5 + H.Use2(a0, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
            }
            Array.Sort(H.Two, H.Cmp);
            Pair p4 = H.MakePair(x2, a0);
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(47)), H.Pass(H.Make(39)));
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        try
                        {
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            H.Direct();
                            object x7 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63))));
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        catch (Exception)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(76));
                            }
                            finally
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(x1, H.Func());
                            }
                            H.Sort();
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(a0);
                                C8.Touch();
                                H.Next();
                            }
                            catch (Exception)
                            {
                                Pair p8 = H.MakePair(H.Pass(H.Make(sum & 63)), x2);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use2(H.Make(43), null);
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(94))), Array.Find(H.Pairs, H.Find).Item1);
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                object x9 = H.Pass(H.Make(sum & 63));
            }
            catch (E2)
            {
                x1 = H.Pass(H.Func());
                p4 = H.MakePair(p4.B, x2);
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Func());
                throw;
            }
            catch (Exception)
            {
                try
                {
                    try
                    {
                        H.Act();
                        object x10 = x1;
                        GC.WaitForPendingFinalizers();
                    }
                    finally
                    {
                        Pair p11 = H.MakePair(H.Make(63), x2);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Sort();
                    try
                    {
                        H.Next();
                        p4 = H.MakePair(a0, H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Make(81) : H.Make(19))) : a0));
                    }
                    catch (E1)
                    {
                        H.Sort();
                        sum = sum * 5 + H.Use(a0);
                    }
                    object x12 = H.Func();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception) when (H.Use(p4.B) != 14)
                {
                    p4 = H.MakePair(x2, x1);
                    sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Make(35) : H.Pass(H.Make(27))));
                }
                H.Act();
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Func());
            }
            Array.Sort(H.Two, H.Cmp);
            H.Direct();
            GC.Collect();
            object x13 = H.Make(15);
            H.Sort();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                object x6 = H.Make(sum & 63);
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use2(x1, H.Make(0));
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(a0);
                        try
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                Pair p8 = H.MakePair(H.Func(), a0);
                                x6 = H.Make(3);
                                H.Sort();
                                H.Act();
                            }
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            H.Direct();
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                x3 = (H.Rnd(2) == 0 ? H.Make(60) : H.Make(sum & 63));
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(19)));
                        }
                        H.Next();
                    }
                    else
                    {
                        sum = sum * 5 + H.Use(x6);
                        for (int i10 = 0; i10 < 3; i10++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(x3);
                                H.Direct();
                                H.Next();
                            }
                            else
                            {
                                object x11 = H.Func();
                            }
                            object x12 = H.Func();
                            Array.Sort(H.Two, H.Cmp);
                            object x13 = null;
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                    }
                    object x14 = (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(sum & 63)));
                    continue;
                }
                else
                {
                    sum = sum * 5 + H.Use2(x2, H.Make(11));
                }
                sum = sum * 5 + H.Use2(H.Make(31), H.Make(sum & 63));
                Array.Sort(H.Two, H.Cmp);
                x2 = Array.Find(H.Pairs, H.Find).Item1;
            }
            H.Sort();
            sum = sum * 5 + H.Use(x3);
            GC.Collect();
            a0 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(H.Func(), x2);
            H.Sort();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F36(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                H.Next();
            }
            finally
            {
                try
                {
                    try
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(x1);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        x1 = H.Make(85);
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), x1);
                    try
                    {
                        C6.Touch();
                        try
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (E2)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception) when (H.Use(a0) != 33)
                            {
                                H.Act();
                                x1 = H.Pass(H.Make(19));
                                sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Pass(H.Make(3)));
                            }
                            C0.Touch();
                        }
                        finally
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                                H.Sort();
                            }
                            catch (InvalidOperationException) when (H.Use(x1) != 19)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        H.Direct();
                    }
                    catch (E2) when (H.Use(x1) != 52)
                    {
                        a0 = H.Make(sum & 63);
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.WaitForPendingFinalizers();
                    H.Next();
                }
                catch (Exception)
                {
                    Pair p3 = H.MakePair(H.Func(), a0);
                    Pair p4 = H.MakePair(a0, x1);
                    sum = sum * 5 + H.Use2(a0, x1);
                }
                H.Direct();
                H.Sort();
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            x1 = H.Make(sum & 63);
            x1 = Array.Find(H.Pairs, H.Find).Item1;
            object x5 = H.Make(sum & 63);
            a0 = x5;
            sum = sum * 5 + H.Use(a0);
            H.Sort();
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                if (H.Rnd(3) == 0)
                {
                    H.Act();
                }
                x3 = H.Make(81);
                if (H.Rnd(3) == 0)
                {
                    x2 = H.Func();
                    a0 = H.Make(41);
                    sum = sum * 5 + H.Use(x2);
                    continue;
                }
            }
            catch (Exception)
            {
                try
                {
                    H.Act();
                    GC.WaitForPendingFinalizers();
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(x2);
                            H.Act();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            try
                            {
                                H.Direct();
                                H.Direct();
                            }
                            finally
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(x3);
                            }
                            C9.Touch();
                            sum = sum * 5 + H.Use2(H.Make(81), H.Pass(x2));
                        }
                        GC.Collect();
                        try
                        {
                            H.Direct();
                            C11.Touch();
                        }
                        catch (E1) when (H.Use(x1) != 13)
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        x2 = H.Func();
                        a0 = H.Make(16);
                        sum = sum * 5 + H.Use(x3);
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Make(13), a0);
                    }
                    GC.Collect();
                    C11.Touch();
                }
                catch (Exception)
                {
                    a0 = H.Func();
                    object x5 = x3;
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            object x6 = H.Make(58);
            sum = sum * 5 + H.Use(x1);
            H.Sort();
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            object x7 = H.Pass((H.Rnd(2) == 0 ? H.Func() : H.Make(9)));
        }
        sum = sum * 5 + H.Use2(x3, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException) when (H.Use(a0) != 17)
            {
                if (H.Rnd(3) == 0)
                {
                    x1 = H.Make(sum & 63);
                    for (int i3 = 0; i3 < 2; i3++)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Direct();
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Act();
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(38));
                            }
                            H.Direct();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                H.Sort();
                                GC.Collect();
                            }
                            catch (E1)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use2(H.Make(88), H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(8)))));
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                        }
                        C8.Touch();
                        GC.Collect();
                        object x4 = H.Func();
                        try
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                H.Act();
                                object x6 = H.Make(15);
                                sum = sum * 5 + H.Use(x6);
                            }
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : a0), H.Make(7));
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.Collect();
                        object x7 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : a0);
                    }
                    GC.WaitForPendingFinalizers();
                    return sum;
                }
                object x8 = H.Make(79);
                sum = sum * 5 + H.Use(a0);
            }
            H.Sort();
            object x9 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x1);
            object x10 = H.Make(15);
            H.Next();
        }
        sum = sum * 5 + H.Use2(H.Make(61), a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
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
                    sum = sum * 5 + H.Use(x1);
                    GC.WaitForPendingFinalizers();
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        try
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Make(70) : a0));
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                            }
                        }
                        catch (Exception) when (H.Use(x2) != 31)
                        {
                            object x6 = H.Pass(H.Func());
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x3);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Direct();
                    }
                    finally
                    {
                        object x7 = x2;
                        sum = sum * 5 + H.Use(x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Next();
                }
                catch (InvalidOperationException) when (H.Use(x2) != 14)
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use2(x2, H.Func());
                        object x8 = H.Make(23);
                    }
                    catch (InvalidOperationException)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            H.Direct();
                            H.Direct();
                        }
                        catch (Exception)
                        {
                            object x9 = H.Make(sum & 63);
                            object x10 = H.Make(4);
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(x3, H.Func());
                    }
                    catch (Exception) when (H.Use(x1) != 35)
                    {
                        for (int i11 = 0; i11 < 2; i11++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Pair p12 = H.MakePair(H.Func(), x1);
                                sum = sum * 5 + H.Use2(H.Make(37), Array.Find(H.Pairs, H.Find).Item1);
                                object x13 = H.Make(19);
                            }
                            sum = sum * 5 + H.Use2(x1, H.Make(14));
                            sum = sum * 5 + H.Use(x3);
                            a0 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                        }
                        sum = sum * 5 + H.Use(x3);
                    }
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            H.Next();
                            H.Act();
                            continue;
                        }
                        object x14 = H.Func();
                    }
                    finally
                    {
                        object x15 = H.Make(59);
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x3);
                    }
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(x1);
                }
                GC.WaitForPendingFinalizers();
            }
            catch (E1) when (H.Use(x3) != 24)
            {
                a0 = x3;
                sum = sum * 5 + H.Use(x2);
            }
            H.Next();
            x2 = H.Make(sum & 63);
            a0 = H.Func();
            sum = sum * 5 + H.Use(x3);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(93);
            try
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(a0);
                        break;
                    }
                    if (H.Rnd(3) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x4);
                                Pair p5 = H.MakePair(H.Make(39), a0);
                                object x6 = H.Make(14);
                                break;
                            }
                            else
                            {
                                object x7 = x4;
                                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                            }
                            return sum;
                        }
                        try
                        {
                            H.Next();
                            H.Direct();
                        }
                        catch (E2) when (H.Use(x4) != 17)
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use2(x2, H.Make(38));
                        }
                        catch (Exception)
                        {
                            object x9 = H.Make(34);
                            for (int i10 = 0; i10 < 2; i10++)
                            {
                                x4 = Array.Find(H.Pairs, H.Find).Item1;
                                H.Sort();
                                H.Act();
                                sum = sum * 5 + H.Use(x9);
                                H.Sort();
                            }
                            sum = sum * 5 + H.Use(x4);
                        }
                        GC.Collect();
                        Array.Sort(H.Two, H.Cmp);
                        return sum;
                    }
                }
                finally
                {
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use2(x2, a0);
                }
                C3.Touch();
                Array.Sort(H.Two, H.Cmp);
                try
                {
                    try
                    {
                        try
                        {
                            for (int i11 = 0; i11 < 2; i11++)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                object x12 = H.Make(sum & 63);
                                x12 = null;
                                H.Next();
                                object x13 = H.Pass(x1);
                            }
                            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                            x4 = H.Func();
                            GC.Collect();
                        }
                        catch (Exception)
                        {
                            x1 = null;
                            sum = sum * 5 + H.Use(x4);
                        }
                        H.Sort();
                        object x14 = Array.Find(H.Pairs, H.Find).Item1;
                        H.Direct();
                    }
                    catch (InvalidOperationException) when (H.Use(x2) != 9)
                    {
                        sum = sum * 5 + H.Use(x2);
                        x2 = H.Make(72);
                        sum = sum * 5 + H.Use(x4);
                        throw;
                    }
                    Array.Sort(H.Two, H.Cmp);
                    GC.WaitForPendingFinalizers();
                }
                catch (InvalidOperationException)
                {
                    H.Next();
                    H.Act();
                    sum = sum * 5 + H.Use(x1);
                }
                H.Act();
            }
            catch (InvalidOperationException)
            {
                GC.WaitForPendingFinalizers();
                H.Direct();
                sum = sum * 5 + H.Use2(x4, H.Make(65));
                throw;
            }
            catch (Exception)
            {
                object x15 = H.Pass(x2);
                sum = sum * 5 + H.Use(a0);
            }
            object x16 = H.Make(sum & 63);
            object x17 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                a0 = H.Make(29);
                H.Direct();
                if (H.Rnd(2) == 0)
                {
                    object x3 = H.Make(sum & 63);
                    Pair p4 = H.MakePair(null, a0);
                    break;
                }
                else
                {
                    Pair p5 = H.MakePair(H.Make(33), a0);
                }
            }
            finally
            {
                H.Direct();
                sum = sum * 5 + H.Use(a0);
            }
            H.Act();
            try
            {
                object x6 = H.Make(76);
                H.Next();
            }
            finally
            {
                if (H.Rnd(3) == 0)
                {
                    x1 = a0;
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(68));
                }
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    try
                    {
                        H.Next();
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, a0);
                                H.Act();
                            }
                            catch (E2)
                            {
                                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                                Pair p9 = H.MakePair(H.Make(40), a0);
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                                throw;
                            }
                            catch (Exception) when (H.Use(x1) != 28)
                            {
                                sum = sum * 5 + H.Use(x1);
                                C1.Touch();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(61));
                            }
                            C9.Touch();
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                object x10 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                sum = sum * 5 + H.Use(a0);
                                GC.Collect();
                            }
                            catch (E2) when (H.Use(x1) != 29)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Make(65), x1);
                            }
                            H.Act();
                        }
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        object x11 = H.Make(70);
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        a0 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                }
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            x1 = H.Pass(H.Make(90));
            Pair p12 = H.MakePair(H.Pass(H.Pass(H.Func())), x1);
        }
        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            x1 = Array.Find(H.Pairs, H.Find).Item1;
            try
            {
                try
                {
                    x2 = H.Pass(H.Make(sum & 63));
                    Array.Sort(H.Two, H.Cmp);
                    C7.Touch();
                }
                catch (E1)
                {
                    try
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x5 = H.Make(sum & 63);
                                object x6 = H.Pass(H.Make(70));
                            }
                            if (H.Rnd(2) == 0)
                            {
                                object x7 = H.Make(19);
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x3);
                                break;
                            }
                        }
                        catch (InvalidOperationException)
                        {
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                x2 = null;
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            sum = sum * 5 + H.Use(x3);
                            sum = sum * 5 + H.Use2(x1, H.Make(59));
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use(a0);
                        C3.Touch();
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use(x1);
                        x3 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        object x10 = H.Pass(x3);
                        x1 = H.Make(31);
                        sum = sum * 5 + H.Use2(a0, x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(a0)));
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                H.Next();
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x3);
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use2(x1, x1);
                sum = sum * 5 + H.Use(a0);
            }
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(x1);
            x3 = H.Func();
            sum = sum * 5 + H.Use2(H.Pass(H.Make(85)), H.Func());
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use2(H.Make(73), H.Make(16));
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
            if (H.Rnd(3) == 0)
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    sum = sum * 5 + H.Use(x1);
                    C2.Touch();
                }
                sum = sum * 5 + H.Use(x2);
                break;
            }
            else
            {
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Act();
            sum = sum * 5 + H.Use(x1);
            if (H.Rnd(3) == 0)
            {
                try
                {
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    GC.Collect();
                    H.Direct();
                }
                finally
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                break;
            }
            else
            {
                try
                {
                    Pair p3 = H.MakePair(null, a0);
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(63));
                                x1 = x1;
                                sum = sum * 5 + H.Use2(x1, H.Make(59));
                                H.Next();
                            }
                            finally
                            {
                                object x5 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(p3.B);
                            }
                            C2.Touch();
                            object x6 = x1;
                        }
                        else
                        {
                            p3 = H.MakePair(x1, H.Make(72));
                            sum = sum * 5 + H.Use(x1);
                        }
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x1);
                        object x7 = H.Make(18);
                    }
                    H.Act();
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            GC.Collect();
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Pass(H.Make(sum & 63));
            sum = sum * 5 + H.Use(x1);
            try
            {
                try
                {
                    try
                    {
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                            }
                            try
                            {
                                x1 = H.Pass(H.Func());
                                H.Direct();
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 21)
                            {
                                x2 = x2;
                                sum = sum * 5 + H.Use(x4);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use(x2);
                            x4 = (H.Rnd(2) == 0 ? x2 : H.Make(sum & 63));
                        }
                        sum = sum * 5 + H.Use(x4);
                        object x6 = H.Make(93);
                    }
                    catch (E2)
                    {
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                            try
                            {
                                a0 = H.Pass(a0);
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (InvalidOperationException)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            catch (Exception) when (H.Use(x2) != 39)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            C14.Touch();
                        }
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            object x9 = H.Make(59);
                            x4 = x9;
                            Pair p10 = H.MakePair(H.Func(), x1);
                        }
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(17)), x4);
                    }
                    H.Next();
                    x4 = H.Make(sum & 63);
                    H.Act();
                }
                catch (E1) when (H.Use(x1) != 53)
                {
                    C4.Touch();
                    x4 = H.Func();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Func() : x2));
                }
                H.Direct();
                Pair p11 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1), x2);
                H.Direct();
            }
            catch (Exception) when (H.Use(x1) != 30)
            {
                sum = sum * 5 + H.Use(x4);
                sum = sum * 5 + H.Use(x4);
            }
            catch (Exception)
            {
                x2 = H.Make(81);
                sum = sum * 5 + H.Use2(a0, H.Make(26));
            }
            sum = sum * 5 + H.Use(a0);
            object x12 = x1;
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(x1, null);
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Make(69)), H.Make(19));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Func();
            if (H.Rnd(2) == 0)
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    object x7 = H.Make(73);
                    if (H.Rnd(3) == 0)
                    {
                        H.Sort();
                    }
                    else
                    {
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                }
                try
                {
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        H.Sort();
                        sum = sum * 5 + H.Use2(a0, x1);
                    }
                    H.Direct();
                }
                catch (Exception)
                {
                    try
                    {
                        try
                        {
                            try
                            {
                                a0 = H.Pass(H.Func());
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Func() : H.Func()));
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x5);
                                GC.Collect();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(13));
                                sum = sum * 5 + H.Use(x2);
                            }
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                x2 = H.Make(sum & 63);
                                H.Next();
                            }
                            object x10 = H.Make(67);
                        }
                        catch (E2)
                        {
                            try
                            {
                                H.Next();
                                Pair p11 = H.MakePair(null, a0);
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                x5 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x3);
                            }
                            sum = sum * 5 + H.Use2(H.Make(65), H.Make(79));
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(x3, H.Pass(H.Pass(x5)));
                        H.Next();
                    }
                    catch (InvalidOperationException) when (H.Use(x5) != 52)
                    {
                        sum = sum * 5 + H.Use2(x2, H.Pass(H.Func()));
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Sort();
                    x2 = H.Pass(H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(a0, null);
                }
                GC.Collect();
                x2 = H.Make(sum & 63);
            }
            H.Direct();
            sum = sum * 5 + H.Use(x3);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            object x5 = H.Make(sum & 63);
            try
            {
                H.Next();
            }
            finally
            {
                H.Direct();
                sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(54)));
            }
            Array.Sort(H.Two, H.Cmp);
            try
            {
                x5 = H.Func();
                H.Next();
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x5);
            }
            H.Next();
            if (H.Rnd(2) == 0)
            {
                H.Next();
                try
                {
                    try
                    {
                        try
                        {
                            C0.Touch();
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (E1) when (H.Use(x2) != 34)
                        {
                            try
                            {
                                object x6 = x1;
                                H.Direct();
                            }
                            catch (E2)
                            {
                                object x7 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Next();
                            H.Next();
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Direct();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use2(x3, H.Make(51));
                        sum = sum * 5 + H.Use(x5);
                    }
                    H.Next();
                }
                catch (E1)
                {
                    try
                    {
                        x1 = H.Make(sum & 63);
                        a0 = Array.Find(H.Pairs, H.Find).Item1;
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        x5 = H.Make(54);
                        try
                        {
                            x3 = x2;
                            H.Sort();
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(13)), Array.Find(H.Pairs, H.Find).Item1);
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Sort();
                    H.Direct();
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
                H.Act();
            }
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x1);
            try
            {
                Array.Sort(H.Two, H.Cmp);
                H.Next();
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use(a0);
            a0 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            if (H.Rnd(3) == 0)
            {
                object x4 = x2;
                sum = sum * 5 + H.Use(a0);
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Make(31) : H.Make(sum & 63)));
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        object x6 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(x1));
                        try
                        {
                            Pair p7 = H.MakePair(H.Pass(H.Func()), x2);
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Act();
                            }
                            catch (E2) when (H.Use(x4) != 25)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x1, x4);
                            }
                            C11.Touch();
                        }
                        finally
                        {
                            if (H.Rnd(2) == 0)
                            {
                                a0 = H.Make(3);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(x6);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x4);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x6);
                        sum = sum * 5 + H.Use(x4);
                        x2 = H.Make(sum & 63);
                    }
                    return sum;
                }
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Array.Sort(H.Two, H.Cmp);
            GC.WaitForPendingFinalizers();
            GC.Collect();
            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
            for (int i3 = 0; i3 < 2; i3++)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    Array.Sort(H.Two, H.Cmp);
                    a0 = a0;
                    sum = sum * 5 + H.Use(x1);
                }
                sum = sum * 5 + H.Use2(x1, H.Make(8));
            }
            sum = sum * 5 + H.Use2(H.Func(), null);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = x1;
            a0 = H.Make(84);
            try
            {
                if (H.Rnd(2) == 0)
                {
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        object x5 = H.Make(51);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(1));
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x7 = H.Make(sum & 63);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                object x8 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
            }
            catch (InvalidOperationException)
            {
                x3 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(null, H.Make(94));
            }
            H.Next();
            H.Direct();
            sum = sum * 5 + H.Use(x3);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = H.Make(sum & 63);
            for (int i3 = 0; i3 < 2; i3++)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(a0, H.Make(51));
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(a0);
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                a0 = H.Make(sum & 63);
                                Pair p5 = H.MakePair(H.Pass(H.Make(26)), a0);
                                a0 = H.Make(sum & 63);
                            }
                        }
                        catch (Exception) when (H.Use(x1) != 48)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, a0);
                                H.Direct();
                                Pair p6 = H.MakePair(H.Pass(H.Func()), a0);
                                H.Direct();
                            }
                            finally
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(H.Make(46), a0);
                        }
                        C9.Touch();
                    }
                }
                for (int i7 = 0; i7 < 3; i7++)
                {
                    object x8 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x8);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
            try
            {
                object x9 = a0;
                sum = sum * 5 + H.Use(x9);
                object x10 = H.Make(73);
            }
            finally
            {
                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(87) : H.Make(61)));
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(67) : H.Make(44)));
            }
            H.Next();
            x1 = H.Pass(H.Make(sum & 63));
            C8.Touch();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                H.Next();
                for (int i5 = 0; i5 < 2; i5++)
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            Pair p6 = H.MakePair(H.Pass(H.Make(99)), x3);
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                H.Direct();
                                Pair p8 = H.MakePair(H.Make(sum & 63), x3);
                                p8 = H.MakePair(a0, (H.Rnd(2) == 0 ? null : H.Make(sum & 63)));
                                GC.WaitForPendingFinalizers();
                                H.Act();
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        sum = sum * 5 + H.Use(x3);
                        object x9 = H.Make(70);
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            for (int i10 = 0; i10 < 3; i10++)
                            {
                                object x11 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? a0 : (H.Rnd(2) == 0 ? H.Make(62) : H.Make(sum & 63))) : x2);
                                H.Direct();
                                H.Direct();
                            }
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(34));
                            continue;
                        }
                        Pair p12 = H.MakePair(x3, x3);
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    C11.Touch();
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            object x13 = H.Pass(H.Pass(x2));
                            H.Sort();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x3);
                                object x14 = H.Make(2);
                                sum = sum * 5 + H.Use2(x1, a0);
                            }
                            object x15 = H.Make(70);
                            sum = sum * 5 + H.Use2(x1, H.Func());
                        }
                        H.Next();
                        break;
                    }
                    else
                    {
                        H.Direct();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                    H.Next();
                }
                GC.Collect();
                C13.Touch();
            }
            catch (E1)
            {
                object x16 = H.Make(99);
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(x2, H.Func());
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(15));
            }
            H.Next();
            object x17 = x1;
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(x3, a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = a0;
            if (H.Rnd(2) == 0)
            {
                x1 = H.Make(70);
                if (H.Rnd(2) == 0)
                {
                    object x3 = H.Make(28);
                }
            }
            else
            {
                try
                {
                    a0 = H.Pass(H.Make(43));
                    H.Next();
                }
                finally
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use2(H.Make(4), H.Func());
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                a0 = H.Make(97);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x1, H.Make(0));
                                H.Next();
                            }
                            catch (E2) when (H.Use(a0) != 2)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(1)));
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use(x1);
                            GC.Collect();
                        }
                    }
                    object x4 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                }
            }
            Array.Sort(H.Two, H.Cmp);
            H.Sort();
        }
        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(4) : H.Pass(H.Make(sum & 63))) : H.Make(97)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            H.Next();
            x1 = H.Make(78);
            try
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        Pair p3 = H.MakePair(H.Func(), x1);
                        if (H.Rnd(2) == 0)
                        {
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                            break;
                        }
                        else
                        {
                            try
                            {
                                x1 = H.Pass(H.Make(sum & 63));
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1) when (H.Use(x1) != 21)
                            {
                                a0 = H.Make(22);
                                object x4 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(p3.A, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            catch (Exception)
                            {
                                Pair p5 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                                sum = sum * 5 + H.Use2(H.Make(20), H.Make(93));
                                throw;
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        try
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x7 = a0;
                            }
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(H.Make(37), (H.Rnd(2) == 0 ? H.Make(sum & 63) : p3.B));
                                object x8 = H.Pass(H.Make(sum & 63));
                                break;
                            }
                        }
                        catch (E2)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Next();
                                GC.WaitForPendingFinalizers();
                                GC.Collect();
                            }
                            catch (E2) when (H.Use(a0) != 4)
                            {
                                p3 = H.MakePair(p3.A, H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.Collect();
                            Pair p9 = H.MakePair(H.Func(), a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.WaitForPendingFinalizers();
                        GC.Collect();
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? a0 : H.Make(9)), H.Make(21));
                        sum = sum * 5 + H.Use2(a0, H.Make(45));
                        throw;
                    }
                    catch (Exception) when (H.Use(a0) != 23)
                    {
                        x1 = H.Make(2);
                        a0 = H.Make(17);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                object x10 = Array.Find(H.Pairs, H.Find).Item1;
                H.Next();
            }
            catch (E2)
            {
                H.Next();
                sum = sum * 5 + H.Use(a0);
            }
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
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
                for (int i5 = 0; i5 < 3; i5++)
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                continue;
                            }
                            H.Next();
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(x1, null);
                            throw;
                        }
                        catch (Exception) when (H.Use(x2) != 37)
                        {
                            H.Act();
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(26)) : H.Make(22)));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Direct();
                    }
                    else
                    {
                        try
                        {
                            try
                            {
                                H.Direct();
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x2);
                                object x6 = H.Make(79);
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(19))) : (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass(H.Make(50)))));
                                sum = sum * 5 + H.Use2(x2, H.Make(24));
                            }
                            H.Act();
                            GC.WaitForPendingFinalizers();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                    }
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                    Pair p7 = H.MakePair(H.Make(61), x2);
                    x1 = H.Func();
                }
                a0 = H.Make(4);
            }
            a0 = H.Make(63);
            object x8 = x1;
            H.Act();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Act();
            for (int i3 = 0; i3 < 2; i3++)
            {
                H.Act();
                object x4 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Pass(H.Make(73))));
                if (H.Rnd(2) == 0)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            x1 = H.Func();
                            sum = sum * 5 + H.Use(x1);
                            object x6 = H.Make(sum & 63);
                        }
                        H.Direct();
                        H.Direct();
                        x1 = a0;
                        sum = sum * 5 + H.Use(a0);
                    }
                }
                GC.Collect();
            }
            H.Next();
            try
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        object x7 = a0;
                    }
                }
                catch (InvalidOperationException)
                {
                    object x8 = x1;
                    try
                    {
                        C11.Touch();
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Direct();
                                x8 = H.Make(sum & 63);
                            }
                            else
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Pair p9 = H.MakePair(H.Make(28), x1);
                            }
                            try
                            {
                                H.Act();
                                object x10 = H.Make(47);
                                GC.Collect();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                x8 = H.Func();
                                sum = sum * 5 + H.Use2(x8, H.Make(69));
                            }
                            H.Direct();
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            object x11 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            x8 = H.Make(50);
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        a0 = H.Make(35);
                        GC.WaitForPendingFinalizers();
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use2(a0, x8);
                        object x12 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                    }
                    catch (Exception) when (H.Use(x1) != 15)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                GC.WaitForPendingFinalizers();
            }
            catch (E2)
            {
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            Pair p13 = H.MakePair(H.Make(sum & 63), a0);
            H.Next();
            object x14 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Make(97));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                if (H.Rnd(2) == 0)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        object x6 = H.Make(60);
                        try
                        {
                            try
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x6);
                                object x7 = H.Make(sum & 63);
                                GC.Collect();
                            }
                            catch (E1)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x6);
                                throw;
                            }
                            catch (Exception)
                            {
                                a0 = (H.Rnd(2) == 0 ? H.Make(50) : H.Pass(a0));
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                        }
                        catch (E1)
                        {
                            try
                            {
                                object x8 = (H.Rnd(2) == 0 ? H.Func() : H.Make(42));
                                Pair p9 = H.MakePair(H.Make(sum & 63), x8);
                            }
                            finally
                            {
                                object x10 = H.Make(sum & 63);
                                a0 = H.Func();
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                    }
                }
                else
                {
                    a0 = H.Func();
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use(x2);
                if (H.Rnd(2) == 0)
                {
                    if (H.Rnd(3) == 0)
                    {
                        x1 = H.Make(sum & 63);
                        for (int i11 = 0; i11 < 2; i11++)
                        {
                            sum = sum * 5 + H.Use(x1);
                            object x12 = H.Pass(H.Make(sum & 63));
                            object x13 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? x12 : H.Make(70)) : H.Pass(H.Pass(H.Make(72))));
                        }
                    }
                    Array.Sort(H.Two, H.Cmp);
                    return sum;
                }
                for (int i14 = 0; i14 < 3; i14++)
                {
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    try
                    {
                        H.Next();
                        Pair p15 = H.MakePair(H.Make(12), x1);
                        H.Direct();
                    }
                    catch (InvalidOperationException) when (H.Use(x1) != 23)
                    {
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    GC.Collect();
                    object x16 = H.Pass(H.Make(62));
                }
                GC.Collect();
            }
            object x17 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : Array.Find(H.Pairs, H.Find).Item1);
            H.Next();
            object x18 = H.Make(97);
            GC.WaitForPendingFinalizers();
            C4.Touch();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                object x5 = H.Make(sum & 63);
                try
                {
                    try
                    {
                        x5 = H.Make(82);
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        if (H.Rnd(3) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                x5 = H.Make(75);
                                H.Sort();
                            }
                            object x6 = H.Make(sum & 63);
                        }
                    }
                    finally
                    {
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            sum = sum * 5 + H.Use(a0);
                            x5 = null;
                        }
                        sum = sum * 5 + H.Use2(x5, H.Func());
                    }
                    Array.Sort(H.Two, H.Cmp);
                    Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                    sum = sum * 5 + H.Use(x1);
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    object x9 = null;
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(44));
                }
                GC.Collect();
                Pair p10 = H.MakePair(H.Make(sum & 63), x1);
            }
            if (H.Rnd(2) == 0)
            {
                x1 = x2;
            }
            else
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    H.Sort();
                    H.Next();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(50) : H.Make(70)), H.Make(79));
                    throw;
                }
                catch (Exception) when (H.Use(a0) != 12)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Sort();
            }
            Pair p11 = H.MakePair(H.Pass(H.Func()), a0);
            C10.Touch();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.WaitForPendingFinalizers();
            try
            {
                sum = sum * 5 + H.Use(a0);
                x2 = x1;
            }
            finally
            {
                sum = sum * 5 + H.Use2(H.Make(48), H.Pass(H.Make(sum & 63)));
                try
                {
                    sum = sum * 5 + H.Use2(x2, H.Make(77));
                    GC.Collect();
                }
                finally
                {
                    object x5 = a0;
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use2(H.Make(6), a0);
                }
                H.Direct();
                sum = sum * 5 + H.Use(a0);
            }
            GC.Collect();
            H.Direct();
            sum = sum * 5 + H.Use(a0);
            try
            {
                try
                {
                    sum = sum * 5 + H.Use(x2);
                    try
                    {
                        a0 = H.Func();
                        object x6 = H.Make(84);
                        H.Direct();
                    }
                    catch (InvalidOperationException) when (H.Use(x1) != 22)
                    {
                        C4.Touch();
                        H.Next();
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        H.Direct();
                        x3 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Act();
                }
                catch (E1) when (H.Use(x3) != 3)
                {
                    H.Next();
                    x3 = H.Make(37);
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                }
                H.Next();
            }
            finally
            {
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(H.Make(68), H.Make(sum & 63));
            }
        }
        sum = sum * 5 + H.Use(x3);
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
