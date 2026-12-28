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
            object x4 = H.Make(35);
            if (H.Rnd(2) == 0)
            {
                object x5 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                sum = sum * 5 + H.Use(x1);
                object x6 = H.Pass(H.Make(sum & 63));
                break;
            }
            if (H.Rnd(2) == 0)
            {
                try
                {
                    x4 = Array.Find(H.Pairs, H.Find).Item1;
                    try
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x2);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception) when (H.Use(x2) != 25)
                            {
                                object x7 = H.Func();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Direct();
                            if (H.Rnd(2) == 0)
                            {
                                object x8 = H.Make(55);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                H.Direct();
                            }
                            catch (InvalidOperationException)
                            {
                                a0 = a0;
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(41));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                        try
                        {
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x10 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(7));
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(H.Func(), x2);
                            }
                            if (H.Rnd(3) == 0)
                            {
                                object x11 = H.Pass(H.Make(sum & 63));
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(34)));
                            }
                        }
                        catch (Exception) when (H.Use(a0) != 45)
                        {
                            object x12 = H.Make(39);
                            sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Next();
                        H.Sort();
                    }
                    catch (InvalidOperationException) when (H.Use(x1) != 35)
                    {
                        sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(x4) != 35)
                    {
                        sum = sum * 5 + H.Use2(x2, H.Func());
                        object x13 = H.Func();
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Func());
                        throw;
                    }
                    Array.Sort(H.Two, H.Cmp);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    object x14 = H.Make(4);
                    Pair p15 = H.MakePair(H.Pass(H.Make(52)), x4);
                    sum = sum * 5 + H.Use2(H.Make(26), H.Make(sum & 63));
                }
                catch (Exception)
                {
                    GC.WaitForPendingFinalizers();
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(a0);
                }
                C3.Touch();
                continue;
            }
            C8.Touch();
            GC.Collect();
            object x16 = H.Pass(a0);
            sum = sum * 5 + H.Use2(x4, H.Make(49));
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                object x6 = H.Make(sum & 63);
                try
                {
                    x6 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                }
                finally
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use2(H.Pass(x6), H.Func());
                }
                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                try
                {
                    x3 = H.Pass(H.Pass(H.Make(sum & 63)));
                    H.Act();
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(43))), H.Make(sum & 63));
                    try
                    {
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            sum = sum * 5 + H.Use(x3);
                            x6 = H.Make(79);
                            sum = sum * 5 + H.Use(x2);
                            try
                            {
                                x3 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass((H.Rnd(2) == 0 ? H.Make(43) : H.Make(82))));
                                H.Direct();
                            }
                            catch (E1)
                            {
                                object x8 = x2;
                                x3 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            Pair p9 = H.MakePair(x6, x6);
                        }
                        catch (InvalidOperationException)
                        {
                            object x10 = H.Pass(H.Make(86));
                            sum = sum * 5 + H.Use2(H.Make(66), x3);
                        }
                        catch (Exception) when (H.Use(a0) != 35)
                        {
                            Pair p11 = H.MakePair(H.Make(99), x2);
                            if (H.Rnd(2) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use2(H.Make(69), x6);
                    }
                    catch (Exception) when (H.Use(x3) != 59)
                    {
                        object x12 = H.Func();
                        sum = sum * 5 + H.Use(x2);
                    }
                    C11.Touch();
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(a0);
                    object x13 = H.Func();
                    sum = sum * 5 + H.Use(x6);
                }
                C13.Touch();
            }
            Pair p14 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
            x3 = H.Pass(H.Func());
            C4.Touch();
            p14 = H.MakePair(a0, Array.Find(H.Pairs, H.Find).Item1);
            x3 = H.Make(45);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(x1, a0);
            try
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Func()) : H.Pass(x1)), x3);
                                sum = sum * 5 + H.Use(x1);
                                H.Act();
                            }
                            H.Next();
                        }
                        catch (E2) when (H.Use(a0) != 22)
                        {
                            try
                            {
                                object x8 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63))));
                                GC.Collect();
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (E2) when (H.Use(x1) != 11)
                            {
                                H.Sort();
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use2(H.Make(25), H.Func());
                            }
                            H.Act();
                            object x9 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                        try
                        {
                            C1.Touch();
                        }
                        catch (Exception)
                        {
                            a0 = H.Make(97);
                            sum = sum * 5 + H.Use(a0);
                        }
                        C1.Touch();
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            object x10 = H.Make(89);
                        }
                        catch (InvalidOperationException)
                        {
                            object x11 = H.Make(sum & 63);
                            x3 = H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(89) : H.Make(sum & 63)) : H.Pass(H.Make(95))));
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                    }
                    x3 = x1;
                    C6.Touch();
                    object x12 = H.Pass(null);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException) when (H.Use(x1) != 19)
            {
                object x13 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                throw;
            }
            catch (Exception)
            {
                Pair p14 = H.MakePair(H.Make(sum & 63), p5.B);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
            }
            C14.Touch();
            object x15 = p5.B;
            H.Sort();
            object x16 = H.Make(sum & 63);
            a0 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(H.Make(82), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(x1, H.Func());
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            Pair p4 = H.MakePair(H.Func(), a0);
            x2 = H.Func();
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    x2 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? a0 : Array.Find(H.Pairs, H.Find).Item1) : H.Make(sum & 63));
                }
                try
                {
                    GC.Collect();
                    H.Act();
                }
                catch (E1)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(p4.B, H.Make(sum & 63));
                    x1 = H.Make(85);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Sort();
                Pair p5 = H.MakePair(a0, x2);
                break;
            }
            else
            {
                C6.Touch();
            }
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Act();
            try
            {
                Pair p3 = H.MakePair(a0, x1);
            }
            catch (InvalidOperationException) when (H.Use(x1) != 50)
            {
                object x4 = H.Make(sum & 63);
                x4 = H.Func();
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(62));
            }
            catch (Exception)
            {
                try
                {
                    sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Func() : H.Make(97)));
                    x1 = x1;
                }
                catch (E2)
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        a0 = H.Pass(H.Func());
                        object x6 = H.Make(sum & 63);
                        if (H.Rnd(3) == 0)
                        {
                            Pair p7 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                            try
                            {
                                x1 = (H.Rnd(2) == 0 ? x1 : H.Make(sum & 63));
                                H.Direct();
                            }
                            catch (InvalidOperationException)
                            {
                                p7 = H.MakePair(x6, H.Pass(H.Pass(null)));
                                sum = sum * 5 + H.Use(x6);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x6);
                                x6 = H.Pass(H.Pass(a0));
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                        }
                        else
                        {
                            x6 = H.Pass(H.Make(11));
                        }
                        Pair p8 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(28)), x1);
                        p8 = H.MakePair(x6, H.Make(35));
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
                sum = sum * 5 + H.Use(x1);
            }
            H.Act();
            sum = sum * 5 + H.Use(x1);
            Pair p9 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63))), a0);
            object x10 = a0;
            C10.Touch();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(65));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.Collect();
            try
            {
                sum = sum * 5 + H.Use(x3);
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    if (H.Rnd(2) == 0)
                    {
                        GC.Collect();
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                x2 = x2;
                                object x5 = H.Make(sum & 63);
                                object x6 = null;
                            }
                            if (H.Rnd(2) == 0)
                            {
                                x3 = H.Pass(x3);
                                Pair p7 = H.MakePair(x2, x3);
                                C14.Touch();
                            }
                            sum = sum * 5 + H.Use2(a0, H.Make(12));
                        }
                        break;
                    }
                    H.Direct();
                }
                catch (E1)
                {
                    object x8 = H.Make(67);
                    object x9 = H.Pass(H.Make(sum & 63));
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    a0 = (H.Rnd(2) == 0 ? H.Func() : x2);
                    sum = sum * 5 + H.Use(x2);
                }
                H.Next();
                sum = sum * 5 + H.Use(x3);
            }
            catch (E1)
            {
                H.Next();
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(24)));
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            sum = sum * 5 + H.Use2(H.Make(65), H.Make(41));
            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            H.Next();
            sum = sum * 5 + H.Use(x3);
            object x10 = H.Pass(x3);
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Make(73));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    object x3 = H.Make(42);
                    sum = sum * 5 + H.Use(x3);
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            x3 = (H.Rnd(2) == 0 ? H.Func() : Array.Find(H.Pairs, H.Find).Item1);
                            GC.WaitForPendingFinalizers();
                        }
                        catch (Exception)
                        {
                            x1 = H.Make(sum & 63);
                            if (H.Rnd(3) == 0)
                            {
                                x1 = H.Pass(H.Make(33));
                            }
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        H.Next();
                    }
                    else
                    {
                        H.Next();
                    }
                    break;
                }
                x1 = H.Make(sum & 63);
            }
            H.Direct();
            for (int i4 = 0; i4 < 2; i4++)
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    object x6 = H.Func();
                    Pair p7 = H.MakePair(H.Make(sum & 63), x1);
                }
                Array.Sort(H.Two, H.Cmp);
                a0 = Array.Find(H.Pairs, H.Find).Item1;
                object x8 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
            }
            a0 = H.Make(sum & 63);
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(96));
                continue;
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = H.Func();
            if (H.Rnd(3) == 0)
            {
                H.Next();
                a0 = x1;
                try
                {
                    try
                    {
                        for (int i3 = 0; i3 < 3; i3++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                Pair p4 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), x1);
                                object x5 = Array.Find(H.Pairs, H.Find).Item1;
                                Array.Sort(H.Two, H.Cmp);
                            }
                            try
                            {
                                Pair p6 = H.MakePair((H.Rnd(2) == 0 ? H.Make(54) : H.Make(sum & 63)), x1);
                                object x7 = H.Make(sum & 63);
                            }
                            catch (E2)
                            {
                                C6.Touch();
                                sum = sum * 5 + H.Use2(null, H.Make(39));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.Collect();
                            object x8 = H.Make(sum & 63);
                            object x9 = H.Make(sum & 63);
                            x8 = H.Func();
                        }
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                        }
                        finally
                        {
                            H.Act();
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                        H.Direct();
                    }
                    finally
                    {
                        Array.Sort(H.Two, H.Cmp);
                        for (int i10 = 0; i10 < 2; i10++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x11 = H.Make(67);
                                break;
                            }
                            else
                            {
                                H.Next();
                            }
                            object x12 = H.Make(46);
                        }
                        sum = sum * 5 + H.Use2(a0, H.Make(28));
                    }
                    H.Next();
                    GC.WaitForPendingFinalizers();
                    Pair p13 = H.MakePair(H.Make(sum & 63), a0);
                    C6.Touch();
                }
                catch (Exception)
                {
                    H.Sort();
                    object x14 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Act();
            }
            else
            {
                sum = sum * 5 + H.Use(x1);
            }
            object x15 = Array.Find(H.Pairs, H.Find).Item1;
            x15 = Array.Find(H.Pairs, H.Find).Item1;
            x1 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(95)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Pass(H.Pass(H.Make(sum & 63)));
            C9.Touch();
            GC.WaitForPendingFinalizers();
            try
            {
                sum = sum * 5 + H.Use(x2);
                C13.Touch();
            }
            catch (E2) when (H.Use(x5) != 38)
            {
                if (H.Rnd(3) == 0)
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        try
                        {
                            x5 = H.Make(62);
                            H.Act();
                        }
                        finally
                        {
                            try
                            {
                                object x7 = H.Make(sum & 63);
                                H.Next();
                            }
                            catch (E2) when (H.Use(a0) != 58)
                            {
                                Pair p8 = H.MakePair(x3, x3);
                                H.Act();
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            catch (Exception)
                            {
                                object x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(41));
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x2 : H.Make(2)), Array.Find(H.Pairs, H.Find).Item1);
                        }
                        GC.WaitForPendingFinalizers();
                        try
                        {
                            Pair p10 = H.MakePair(H.Func(), a0);
                            x1 = H.Func();
                            Array.Sort(H.Two, H.Cmp);
                            H.Sort();
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Direct();
                        for (int i11 = 0; i11 < 3; i11++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                x5 = H.Pass(H.Pass(null));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x3);
                            }
                            H.Sort();
                            try
                            {
                                object x12 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x5);
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                                throw;
                            }
                            Array.Sort(H.Two, H.Cmp);
                            a0 = Array.Find(H.Pairs, H.Find).Item1;
                            H.Next();
                        }
                        H.Direct();
                    }
                }
                else
                {
                    Pair p13 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(x1) : H.Make(sum & 63)), x5);
                    object x14 = Array.Find(H.Pairs, H.Find).Item1;
                }
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception)
            {
                object x15 = H.Make(sum & 63);
                a0 = H.Func();
                sum = sum * 5 + H.Use(x2);
                throw;
            }
            H.Act();
        }
        sum = sum * 5 + H.Use2(a0, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        object x3 = H.Make(sum & 63);
                        a0 = H.Make(60);
                        break;
                    }
                    try
                    {
                        try
                        {
                            a0 = H.Make(77);
                            GC.Collect();
                        }
                        catch (E1)
                        {
                            GC.WaitForPendingFinalizers();
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(9)));
                        }
                        catch (Exception)
                        {
                            object x4 = x1;
                            sum = sum * 5 + H.Use2(a0, H.Func());
                        }
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                x1 = H.Pass(H.Make(42));
                                sum = sum * 5 + H.Use(x1);
                                a0 = H.Make(31);
                            }
                            x1 = H.Make(sum & 63);
                        }
                        finally
                        {
                            try
                            {
                                Pair p5 = H.MakePair(H.Make(50), a0);
                                sum = sum * 5 + H.Use2(a0, H.Make(92));
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Act();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                GC.WaitForPendingFinalizers();
                                GC.Collect();
                                sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63))), Array.Find(H.Pairs, H.Find).Item1);
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(7));
                        }
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use2(a0, x1);
                        sum = sum * 5 + H.Use2(x1, H.Make(18));
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), H.Make(85));
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    H.Direct();
                }
                catch (InvalidOperationException)
                {
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(x1, H.Make(5));
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : x1) : (H.Rnd(2) == 0 ? H.Make(67) : H.Make(sum & 63))));
                }
                H.Direct();
                C8.Touch();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            object x6 = H.Func();
            sum = sum * 5 + H.Use2(x6, H.Make(84));
            sum = sum * 5 + H.Use(x6);
            a0 = H.Make(27);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        sum = sum * 5 + H.Use(x2);
                        H.Next();
                    }
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(x1, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), (H.Rnd(2) == 0 ? H.Make(25) : H.Make(33)));
                                sum = sum * 5 + H.Use(x2);
                                Pair p5 = H.MakePair(H.Pass(H.Func()), x2);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(H.Make(76), H.Func());
                            sum = sum * 5 + H.Use(x2);
                        }
                        C9.Touch();
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        Pair p6 = H.MakePair(H.Make(25), a0);
                        sum = sum * 5 + H.Use2(H.Make(54), H.Func());
                        throw;
                    }
                    break;
                }
                else
                {
                    sum = sum * 5 + H.Use(x1);
                    if (H.Rnd(3) == 0)
                    {
                        object x7 = H.Make(70);
                        continue;
                    }
                    else
                    {
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x10 = H.Make(sum & 63);
                            }
                            sum = sum * 5 + H.Use(x1);
                            for (int i11 = 0; i11 < 3; i11++)
                            {
                                H.Act();
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(a0);
                            }
                            Pair p12 = H.MakePair(H.Make(17), x1);
                        }
                        C6.Touch();
                    }
                }
            }
            else
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x2);
                    GC.Collect();
                }
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            object x13 = x1;
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
            x13 = H.Make(sum & 63);
            C2.Touch();
            sum = sum * 5 + H.Use(x13);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Func();
            x2 = H.Pass(H.Make(6));
            sum = sum * 5 + H.Use(x2);
            x5 = H.Pass(H.Make(14));
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        for (int i4 = 0; i4 < 3; i4++)
                        {
                            object x5 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                            try
                            {
                                H.Act();
                                GC.Collect();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception) when (H.Use(x5) != 34)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x5);
                            }
                            catch (Exception) when (H.Use(x2) != 41)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        try
                        {
                            x1 = H.Pass(H.Make(sum & 63));
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                object x6 = H.Make(13);
                                H.Direct();
                            }
                            finally
                            {
                                C13.Touch();
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                            object x7 = H.Pass(H.Func());
                        }
                        catch (Exception)
                        {
                            a0 = H.Func();
                            sum = sum * 5 + H.Use2(x2, H.Pass(H.Func()));
                        }
                        a0 = H.Make(sum & 63);
                        H.Next();
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use2(a0, x2);
                    }
                    GC.Collect();
                    break;
                }
                Array.Sort(H.Two, H.Cmp);
                object x8 = H.Make(62);
            }
            finally
            {
                H.Direct();
                Pair p9 = H.MakePair(H.Make(28), x2);
                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
            }
            H.Sort();
            x1 = H.Pass(H.Make(47));
            object x10 = x2;
            x2 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x10);
            object x11 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            for (int i3 = 0; i3 < 3; i3++)
            {
                if (H.Rnd(3) == 0)
                {
                    if (H.Rnd(3) == 0)
                    {
                        for (int i4 = 0; i4 < 3; i4++)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Next();
                            }
                            catch (Exception) when (H.Use(a0) != 50)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            C9.Touch();
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                break;
                            }
                        }
                        try
                        {
                            C13.Touch();
                        }
                        catch (E1)
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                H.Act();
                                H.Act();
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.WaitForPendingFinalizers();
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            H.Direct();
                        }
                        catch (E1)
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                x1 = H.Make(50);
                                H.Sort();
                            }
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        catch (Exception) when (H.Use(a0) != 48)
                        {
                            sum = sum * 5 + H.Use2(x1, a0);
                            sum = sum * 5 + H.Use2(x1, H.Make(1));
                        }
                    }
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            H.Direct();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        sum = sum * 5 + H.Use(a0);
                        break;
                    }
                    else
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    object x7 = H.Make(sum & 63);
                }
                else
                {
                    x1 = Array.Find(H.Pairs, H.Find).Item1;
                    object x8 = H.Func();
                }
                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                sum = sum * 5 + H.Use2(H.Make(43), Array.Find(H.Pairs, H.Find).Item1);
                H.Direct();
                C6.Touch();
            }
            object x9 = H.Pass(H.Make(sum & 63));
            x1 = H.Func();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                GC.Collect();
                H.Next();
            }
            catch (E1)
            {
                Pair p5 = H.MakePair(H.Make(48), x3);
                object x6 = H.Make(3);
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            if (H.Rnd(3) == 0)
            {
                object x7 = H.Make(65);
                H.Next();
                break;
            }
            else
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    Pair p8 = H.MakePair(H.Make(22), x2);
                }
                catch (InvalidOperationException)
                {
                    H.Sort();
                    sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(23) : H.Pass(H.Make(41))) : H.Make(96)));
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(73)));
                }
                H.Direct();
                x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(85));
            }
            H.Direct();
            for (int i9 = 0; i9 < 3; i9++)
            {
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            Pair p10 = H.MakePair(H.Make(sum & 63), x2);
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(x1);
                            if (H.Rnd(3) == 0)
                            {
                                H.Direct();
                            }
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        GC.WaitForPendingFinalizers();
                        a0 = x1;
                        try
                        {
                            sum = sum * 5 + H.Use2(H.Make(23), (H.Rnd(2) == 0 ? H.Pass(H.Make(97)) : H.Make(sum & 63)));
                            H.Next();
                            H.Next();
                            H.Next();
                        }
                        catch (Exception)
                        {
                            x1 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1)
                    {
                        x1 = H.Make(55);
                        sum = sum * 5 + H.Use(x2);
                        throw;
                    }
                    H.Direct();
                    continue;
                }
                else
                {
                    object x11 = H.Make(sum & 63);
                    H.Next();
                }
                sum = sum * 5 + H.Use(x2);
                H.Next();
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Pair p4 = H.MakePair(H.Pass(a0), x1);
            H.Next();
            H.Sort();
            sum = sum * 5 + H.Use(a0);
            H.Direct();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use2(H.Make(19), H.Make(66));
                    object x4 = H.Make(sum & 63);
                    break;
                }
                if (H.Rnd(2) == 0)
                {
                    Pair p5 = H.MakePair(x1, x1);
                    sum = sum * 5 + H.Use2(x1, H.Func());
                }
            }
            try
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    try
                    {
                        object x7 = H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                        try
                        {
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                            H.Sort();
                        }
                        catch (E1) when (H.Use(x1) != 42)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                x7 = H.Make(25);
                                C12.Touch();
                                C2.Touch();
                            }
                            else
                            {
                                a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func());
                            }
                            sum = sum * 5 + H.Use2(x1, H.Pass(a0));
                        }
                        catch (Exception)
                        {
                            try
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), x7);
                            }
                            catch (InvalidOperationException)
                            {
                                a0 = (H.Rnd(2) == 0 ? a0 : H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                C14.Touch();
                                sum = sum * 5 + H.Use2(null, H.Func());
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use(x7);
                        }
                        H.Direct();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? x1 : H.Make(91)));
                        sum = sum * 5 + H.Use(x1);
                    }
                    try
                    {
                        object x9 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func());
                        for (int i10 = 0; i10 < 2; i10++)
                        {
                            C5.Touch();
                            H.Direct();
                            Pair p11 = H.MakePair(H.Make(13), a0);
                        }
                        for (int i12 = 0; i12 < 3; i12++)
                        {
                            object x13 = H.Pass(H.Make(88));
                            sum = sum * 5 + H.Use2(x13, H.Make(35));
                            sum = sum * 5 + H.Use(x13);
                            H.Next();
                        }
                        H.Direct();
                    }
                    catch (E2)
                    {
                        Pair p14 = H.MakePair(H.Make(15), x1);
                        object x15 = H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(67)));
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(a0) != 47)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(a0);
                }
            }
            catch (E2)
            {
                x1 = H.Make(sum & 63);
                a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func());
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            C9.Touch();
            Pair p16 = H.MakePair(x1, x1);
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Func();
            try
            {
                x5 = H.Make(sum & 63);
                object x6 = x3;
                Array.Sort(H.Two, H.Cmp);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2)
            {
                H.Next();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                sum = sum * 5 + H.Use(x1);
            }
            H.Sort();
            try
            {
                GC.WaitForPendingFinalizers();
                for (int i7 = 0; i7 < 3; i7++)
                {
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                    H.Sort();
                }
                H.Act();
            }
            finally
            {
                x5 = H.Func();
                x3 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(x5);
            }
            x2 = x5;
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x2);
            C4.Touch();
            sum = sum * 5 + H.Use(x1);
            try
            {
                if (H.Rnd(3) == 0)
                {
                    a0 = H.Make(58);
                    continue;
                }
                sum = sum * 5 + H.Use2(H.Make(32), H.Make(sum & 63));
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), null);
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use(x3);
            }
            H.Next();
            try
            {
                Pair p5 = H.MakePair((H.Rnd(2) == 0 ? H.Make(79) : H.Make(21)), a0);
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    H.Next();
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            a0 = H.Pass(H.Make(56));
                            H.Next();
                            H.Sort();
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(a0);
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                break;
                            }
                            sum = sum * 5 + H.Use2(x3, H.Make(82));
                        }
                        catch (Exception)
                        {
                            object x7 = H.Make(sum & 63);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        H.Next();
                        break;
                    }
                    else
                    {
                        H.Direct();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    GC.Collect();
                }
                sum = sum * 5 + H.Use(x2);
            }
            H.Next();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Array.Sort(H.Two, H.Cmp);
            Pair p3 = H.MakePair(H.Make(65), a0);
            for (int i4 = 0; i4 < 3; i4++)
            {
                a0 = x1;
                sum = sum * 5 + H.Use2(H.Pass(x1), H.Make(35));
                try
                {
                    H.Next();
                    if (H.Rnd(2) == 0)
                    {
                        a0 = H.Make(sum & 63);
                        object x5 = H.Pass(a0);
                        continue;
                    }
                }
                catch (Exception)
                {
                    object x6 = H.Make(69);
                    x1 = H.Func();
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            for (int i7 = 0; i7 < 3; i7++)
            {
                H.Next();
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        H.Sort();
                    }
                    catch (E2)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(a0);
                    }
                    C4.Touch();
                }
                Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
            }
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            C12.Touch();
            C14.Touch();
            try
            {
                object x4 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63)));
                if (H.Rnd(2) == 0)
                {
                    H.Sort();
                    return sum;
                }
                else
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(44));
                                x1 = H.Pass(H.Pass(H.Pass(H.Make(sum & 63))));
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Next();
                        }
                        finally
                        {
                            object x5 = H.Make(sum & 63);
                            H.Sort();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                        }
                        GC.Collect();
                        continue;
                    }
                    else
                    {
                        x1 = H.Make(sum & 63);
                    }
                }
            }
            finally
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(H.Make(77), (H.Rnd(2) == 0 ? H.Pass(x2) : H.Make(sum & 63)));
            }
            GC.Collect();
            sum = sum * 5 + H.Use(a0);
            x2 = H.Pass(H.Make(19));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                Pair p4 = H.MakePair(H.Func(), x2);
                try
                {
                    H.Act();
                    H.Next();
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                            try
                            {
                                p4 = H.MakePair(x2, H.Func());
                                sum = sum * 5 + H.Use(x1);
                                object x5 = H.Make(4);
                            }
                            catch (InvalidOperationException)
                            {
                                object x6 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x6);
                                sum = sum * 5 + H.Use(x1);
                            }
                            return sum;
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use2(H.Make(19), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                        }
                        H.Next();
                    }
                    catch (E2)
                    {
                        a0 = p4.B;
                        sum = sum * 5 + H.Use(p4.A);
                        sum = sum * 5 + H.Use2(a0, H.Func());
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2)
                {
                    try
                    {
                        try
                        {
                            object x7 = H.Make(sum & 63);
                            x1 = null;
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), H.Make(sum & 63));
                        sum = sum * 5 + H.Use(p4.B);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    GC.Collect();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception) when (H.Use(x1) != 3)
                {
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(10) : null));
                }
                H.Next();
                H.Act();
                break;
            }
            else
            {
                Pair p8 = H.MakePair(H.Make(77), x1);
            }
            H.Act();
            H.Next();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(H.Make(45), H.Pass(H.Pass(a0)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                object x5 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : (H.Rnd(2) == 0 ? H.Make(56) : H.Make(70)));
                Pair p6 = H.MakePair(H.Make(47), x2);
                GC.WaitForPendingFinalizers();
            }
            catch (Exception)
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use2(H.Make(13), x3);
                    }
                    else
                    {
                        a0 = (H.Rnd(2) == 0 ? H.Pass(H.Make(69)) : H.Func());
                    }
                    sum = sum * 5 + H.Use(a0);
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                }
                sum = sum * 5 + H.Use(x2);
            }
            H.Next();
            if (H.Rnd(2) == 0)
            {
                object x7 = H.Make(84);
                try
                {
                    C2.Touch();
                    Pair p8 = H.MakePair(H.Make(50), x1);
                    Pair p9 = H.MakePair(H.Make(59), x1);
                    H.Sort();
                }
                finally
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(x7, H.Func());
                }
                H.Direct();
            }
            else
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(x1);
                        Pair p10 = H.MakePair(H.Pass(null), x2);
                        for (int i11 = 0; i11 < 2; i11++)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(89) : H.Make(85)), H.Make(sum & 63));
                                return sum;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(x2);
                            }
                            try
                            {
                                p10 = H.MakePair(x2, H.Make(sum & 63));
                                object x12 = H.Func();
                                C11.Touch();
                                H.Next();
                            }
                            catch (E2)
                            {
                                H.Next();
                                H.Direct();
                                sum = sum * 5 + H.Use2(x3, H.Pass(H.Make(69)));
                            }
                            catch (Exception)
                            {
                                object x13 = H.Pass(H.Make(78));
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            GC.WaitForPendingFinalizers();
                        }
                    }
                    H.Direct();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(x2);
                    object x14 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                catch (Exception)
                {
                    object x15 = H.Make(85);
                    sum = sum * 5 + H.Use(x1);
                }
                GC.WaitForPendingFinalizers();
            }
            H.Sort();
            object x16 = H.Func();
            x3 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use2(H.Func(), a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use(x1);
                H.Act();
            }
            finally
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            try
            {
                Pair p3 = H.MakePair(H.Make(sum & 63), a0);
                H.Sort();
                if (H.Rnd(2) == 0)
                {
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        try
                        {
                            C1.Touch();
                        }
                        catch (Exception) when (H.Use(a0) != 41)
                        {
                            object x5 = Array.Find(H.Pairs, H.Find).Item1;
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                H.Direct();
                                Array.Sort(H.Two, H.Cmp);
                                a0 = H.Pass(H.Pass(x1));
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                        try
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                Pair p8 = H.MakePair(H.Make(89), a0);
                                object x9 = H.Make(sum & 63);
                            }
                            H.Direct();
                        }
                        catch (E1)
                        {
                            a0 = H.Make(sum & 63);
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Pair p10 = H.MakePair(H.Make(sum & 63), a0);
                                return sum;
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            p3 = H.MakePair(a0, H.Make(46));
                        }
                        finally
                        {
                            p3 = H.MakePair(x1, H.Func());
                            x1 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                        p3 = H.MakePair(x1, H.Pass(null));
                    }
                    sum = sum * 5 + H.Use(x1);
                    GC.WaitForPendingFinalizers();
                }
            }
            catch (InvalidOperationException)
            {
                a0 = H.Pass(H.Pass(H.Func()));
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(x1, H.Pass(x1));
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(a0, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = x1;
            sum = sum * 5 + H.Use(x1);
            if (H.Rnd(2) == 0)
            {
                Pair p3 = H.MakePair(H.Make(97), a0);
                x1 = H.Pass((H.Rnd(2) == 0 ? x1 : H.Make(sum & 63)));
            }
            try
            {
                x1 = H.Make(65);
                sum = sum * 5 + H.Use(a0);
                if (H.Rnd(3) == 0)
                {
                    GC.Collect();
                    break;
                }
                else
                {
                    H.Next();
                    H.Direct();
                }
                H.Sort();
            }
            finally
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            H.Direct();
                            object x6 = null;
                            try
                            {
                                x6 = H.Pass(H.Func());
                                object x7 = Array.Find(H.Pairs, H.Find).Item1;
                                GC.Collect();
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x6);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                object x8 = H.Make(10);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x6, H.Make(8));
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use(x6);
                            sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), H.Pass(H.Make(76)));
                        }
                        GC.Collect();
                        a0 = H.Make(sum & 63);
                    }
                    catch (Exception) when (H.Use(x1) != 53)
                    {
                        object x9 = H.Pass(H.Func());
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        Pair p10 = H.MakePair(H.Make(48), x1);
                        sum = sum * 5 + H.Use2(a0, H.Func());
                        throw;
                    }
                    H.Sort();
                    Pair p11 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                }
                H.Direct();
                sum = sum * 5 + H.Use2(x1, H.Make(44));
            }
            H.Sort();
            a0 = H.Pass(null);
            object x12 = H.Pass(x1);
        }
        sum = sum * 5 + H.Use2(a0, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    try
                    {
                        H.Direct();
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            try
                            {
                                x1 = H.Func();
                                H.Direct();
                            }
                            finally
                            {
                                x2 = H.Make(7);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            x1 = H.Make(85);
                            H.Act();
                            try
                            {
                                GC.Collect();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
                                sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Make(50)));
                            }
                            catch (Exception) when (H.Use(x1) != 5)
                            {
                                H.Act();
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            try
                            {
                                Pair p6 = H.MakePair(H.Make(43), a0);
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x2);
                            }
                        }
                        H.Next();
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        H.Sort();
                        x2 = H.Make(66);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use(a0);
                H.Act();
                sum = sum * 5 + H.Use(a0);
            }
            H.Sort();
            sum = sum * 5 + H.Use(x1);
            H.Next();
            GC.Collect();
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(22)) : H.Make(83)), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(82)));
                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(42)));
                Array.Sort(H.Two, H.Cmp);
                GC.Collect();
            }
            catch (E2)
            {
                C7.Touch();
                for (int i5 = 0; i5 < 3; i5++)
                {
                    object x6 = (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63));
                    x6 = H.Func();
                }
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            catch (Exception)
            {
                H.Direct();
                for (int i7 = 0; i7 < 3; i7++)
                {
                    sum = sum * 5 + H.Use(x3);
                    try
                    {
                        sum = sum * 5 + H.Use2(x3, H.Make(83));
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x3);
                            H.Direct();
                        }
                        catch (E2) when (H.Use(a0) != 11)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                GC.Collect();
                                x3 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            else
                            {
                                object x8 = H.Make(83);
                                Pair p9 = H.MakePair(x3, a0);
                            }
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(H.Make(74)));
                        }
                        catch (Exception)
                        {
                            object x10 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Pass(H.Make(11))));
                            sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Func() : Array.Find(H.Pairs, H.Find).Item1));
                        }
                        object x11 = H.Func();
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                    x3 = H.Func();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), null);
                }
                sum = sum * 5 + H.Use(x1);
            }
            object x12 = H.Make(45);
            x1 = H.Make(17);
            x3 = H.Pass(H.Pass(H.Make(sum & 63)));
            a0 = H.Make(91);
            object x13 = H.Pass(x2);
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            GC.Collect();
            if (H.Rnd(2) == 0)
            {
                x1 = a0;
                object x3 = Array.Find(H.Pairs, H.Find).Item1;
                return sum;
            }
            else
            {
                H.Act();
                for (int i4 = 0; i4 < 2; i4++)
                {
                    try
                    {
                        x1 = H.Make(28);
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use(a0);
                        H.Sort();
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        object x5 = H.Func();
                        sum = sum * 5 + H.Use2(x1, H.Make(87));
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use(x1);
                    try
                    {
                        H.Next();
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            x1 = H.Make(sum & 63);
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                H.Next();
                                object x7 = H.Func();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))), a0);
                        }
                        H.Next();
                    }
                    finally
                    {
                        x1 = a0;
                        H.Act();
                        sum = sum * 5 + H.Use(a0);
                    }
                }
            }
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x1);
            a0 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x1);
            H.Next();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Direct();
            try
            {
                sum = sum * 5 + H.Use(a0);
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                Pair p4 = H.MakePair(H.Pass(H.Func()), a0);
                sum = sum * 5 + H.Use(x2);
            }
            x1 = (H.Rnd(2) == 0 ? H.Pass(H.Make(68)) : H.Make(sum & 63));
            object x5 = H.Make(9);
            try
            {
                object x6 = x5;
                H.Next();
            }
            finally
            {
                Pair p7 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : H.Pass(x2)), x2);
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        x2 = x1;
                        object x8 = H.Make(sum & 63);
                        p7 = H.MakePair(x2, Array.Find(H.Pairs, H.Find).Item1);
                    }
                    else
                    {
                        try
                        {
                            p7 = H.MakePair(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                        }
                        catch (Exception)
                        {
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Make(95)));
                                object x10 = H.Make(93);
                                object x11 = H.Make(23);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Sort();
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (E2)
                            {
                                object x12 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(31), H.Pass(H.Pass(H.Make(59))));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                    }
                    object x13 = (H.Rnd(2) == 0 ? H.Make(5) : H.Make(16));
                }
                catch (E2)
                {
                    object x14 = H.Make(sum & 63);
                    H.Next();
                    sum = sum * 5 + H.Use(x5);
                }
                catch (Exception)
                {
                    object x15 = H.Func();
                    sum = sum * 5 + H.Use2(x5, a0);
                }
                H.Act();
                sum = sum * 5 + H.Use2(H.Make(22), H.Make(sum & 63));
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(x2);
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use2(x2, x2);
            }
            Pair p4 = H.MakePair(H.Pass(x2), x1);
            H.Direct();
            a0 = H.Make(sum & 63);
            if (H.Rnd(2) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
                try
                {
                    sum = sum * 5 + H.Use2(a0, H.Func());
                    try
                    {
                        x2 = (H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(54))));
                        try
                        {
                            try
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(p4.B, H.Pass(null));
                                sum = sum * 5 + H.Use(a0);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                a0 = H.Func();
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Sort();
                            GC.WaitForPendingFinalizers();
                            GC.WaitForPendingFinalizers();
                        }
                        finally
                        {
                            GC.WaitForPendingFinalizers();
                            H.Act();
                            sum = sum * 5 + H.Use2(H.Func(), H.Func());
                        }
                        H.Direct();
                    }
                    finally
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    sum = sum * 5 + H.Use2(x2, null);
                    sum = sum * 5 + H.Use(x1);
                }
                continue;
            }
            sum = sum * 5 + H.Use(x2);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    object x3 = a0;
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use2(x1, H.Func());
                    x1 = H.Make(70);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    object x4 = H.Make(sum & 63);
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            x4 = H.Make(sum & 63);
                            break;
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1) when (H.Use(x1) != 54)
                    {
                        try
                        {
                            H.Next();
                            H.Next();
                        }
                        finally
                        {
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                object x5 = H.Pass(H.Make(sum & 63));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(15)));
                                sum = sum * 5 + H.Use(x4);
                            }
                            H.Next();
                            try
                            {
                                object x6 = Array.Find(H.Pairs, H.Find).Item1;
                                object x7 = H.Pass(H.Make(sum & 63));
                                H.Direct();
                            }
                            catch (E1) when (H.Use(x4) != 6)
                            {
                                object x8 = H.Pass(H.Make(49));
                                sum = sum * 5 + H.Use2(x8, H.Pass(H.Func()));
                                sum = sum * 5 + H.Use(x4);
                                throw;
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x1, H.Make(81));
                                throw;
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use2(x4, (H.Rnd(2) == 0 ? H.Pass((H.Rnd(2) == 0 ? H.Make(22) : H.Make(4))) : a0));
                        }
                        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use(x1);
                }
                sum = sum * 5 + H.Use(a0);
                GC.Collect();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                a0 = H.Pass(H.Func());
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))));
            }
            H.Next();
            a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass((H.Rnd(2) == 0 ? H.Make(0) : H.Make(sum & 63))));
            object x9 = H.Func();
            a0 = (H.Rnd(2) == 0 ? H.Make(95) : H.Make(sum & 63));
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Make(12)), H.Make(41));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(x1, H.Pass(a0));
            GC.Collect();
            try
            {
                sum = sum * 5 + H.Use(a0);
                x2 = H.Pass(H.Pass(H.Make(2)));
                Array.Sort(H.Two, H.Cmp);
                H.Direct();
            }
            finally
            {
                Pair p4 = H.MakePair(H.Func(), x2);
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(21) : H.Make(sum & 63)));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(a0, x1);
            try
            {
                object x3 = H.Make(sum & 63);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2)
            {
                Pair p4 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                sum = sum * 5 + H.Use(x1);
            }
            object x5 = Array.Find(H.Pairs, H.Find).Item1;
            try
            {
                try
                {
                    H.Next();
                    object x6 = H.Pass(H.Make(sum & 63));
                }
                catch (Exception)
                {
                    if (H.Rnd(2) == 0)
                    {
                        H.Next();
                        break;
                    }
                    else
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                Pair p7 = H.MakePair(x1, x1);
                                H.Direct();
                                break;
                            }
                            sum = sum * 5 + H.Use(x5);
                            H.Next();
                        }
                        catch (E1)
                        {
                            a0 = H.Make(59);
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        H.Act();
                        sum = sum * 5 + H.Use2(x5, H.Func());
                    }
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                H.Sort();
                sum = sum * 5 + H.Use2(H.Pass(H.Make(20)), H.Make(37));
                H.Sort();
            }
            catch (E1)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(H.Make(30), H.Func());
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Pass(H.Make(sum & 63))));
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(H.Make(91), null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            a0 = x1;
            Pair p5 = H.MakePair(H.Make(sum & 63), x1);
            x1 = H.Make(9);
            H.Direct();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    x1 = H.Make(48);
                    try
                    {
                        sum = sum * 5 + H.Use(x3);
                        sum = sum * 5 + H.Use2(H.Make(76), H.Make(sum & 63));
                        H.Direct();
                    }
                    catch (E1)
                    {
                        Pair p7 = H.MakePair(H.Make(sum & 63), x2);
                        sum = sum * 5 + H.Use2(H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1)), H.Make(sum & 63));
                    }
                    catch (Exception)
                    {
                        Pair p8 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                        try
                        {
                            object x9 = p8.B;
                            try
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                                throw;
                            }
                            GC.Collect();
                            object x10 = H.Make(74);
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            x2 = H.Make(3);
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                }
                a0 = H.Func();
                object x11 = H.Func();
                object x12 = H.Make(52);
                object x13 = x11;
            }
            x3 = H.Pass(H.Make(56));
            H.Direct();
            sum = sum * 5 + H.Use(x3);
            x1 = H.Func();
            Pair p14 = H.MakePair(H.Make(24), x3);
            Pair p15 = H.MakePair((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63)))), p14.B);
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
            if (H.Rnd(2) == 0)
            {
                GC.Collect();
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(66));
                continue;
            }
            else
            {
                x1 = H.Pass(H.Make(sum & 63));
                for (int i4 = 0; i4 < 2; i4++)
                {
                    sum = sum * 5 + H.Use(x2);
                    if (H.Rnd(3) == 0)
                    {
                        object x5 = H.Pass(a0);
                        sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(sum & 63));
                        if (H.Rnd(3) == 0)
                        {
                            GC.Collect();
                            H.Next();
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x6 = H.Pass(x2);
                                GC.WaitForPendingFinalizers();
                                H.Next();
                            }
                            catch (Exception)
                            {
                                H.Act();
                                Pair p7 = H.MakePair(H.Make(66), x5);
                                sum = sum * 5 + H.Use2(x1, H.Pass(x5));
                            }
                            continue;
                        }
                    }
                }
            }
            Array.Sort(H.Two, H.Cmp);
            Pair p8 = H.MakePair(H.Func(), x2);
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x2);
            a0 = H.Func();
            sum = sum * 5 + H.Use2(H.Make(67), H.Make(sum & 63));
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
            a0 = x2;
            Pair p4 = H.MakePair(H.Func(), x1);
            sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(96)));
            H.Direct();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    H.Act();
                }
                catch (E2)
                {
                    try
                    {
                        C4.Touch();
                        H.Sort();
                    }
                    catch (E1) when (H.Use(x1) != 39)
                    {
                        object x4 = H.Make(sum & 63);
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(null, H.Pass(H.Make(sum & 63)));
                        throw;
                    }
                    catch (Exception)
                    {
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            H.Act();
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                            Pair p6 = H.MakePair(x2, x2);
                            sum = sum * 5 + H.Use2(H.Make(21), H.Func());
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Sort();
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        H.Sort();
                    }
                    catch (E1)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        object x7 = H.Make(40);
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(40));
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use2(x1, x2);
                }
                catch (Exception) when (H.Use(x1) != 46)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Act();
                sum = sum * 5 + H.Use(x2);
                a0 = (H.Rnd(2) == 0 ? H.Make(92) : a0);
                GC.Collect();
            }
            catch (E2) when (H.Use(x1) != 24)
            {
                Pair p8 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(16)))), x1);
                a0 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
            }
            Array.Sort(H.Two, H.Cmp);
            H.Next();
            sum = sum * 5 + H.Use2(H.Make(73), x1);
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : a0), H.Pass(H.Make(sum & 63)));
            H.Next();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Direct();
            if (H.Rnd(2) == 0)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    x1 = H.Make(sum & 63);
                    try
                    {
                        sum = sum * 5 + H.Use2(x1, null);
                        object x5 = a0;
                        if (H.Rnd(2) == 0)
                        {
                            object x6 = H.Make(30);
                            H.Next();
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                C2.Touch();
                                x1 = H.Make(79);
                                x1 = H.Make(73);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                C5.Touch();
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                    }
                    catch (InvalidOperationException)
                    {
                        x2 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(a0, H.Make(39));
                    }
                    a0 = H.Make(17);
                    sum = sum * 5 + H.Use(a0);
                    x1 = H.Make(21);
                }
                H.Act();
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            object x7 = H.Func();
            H.Act();
            object x8 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
                object x6 = H.Make(sum & 63);
                try
                {
                    try
                    {
                        object x7 = H.Make(1);
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use(x3);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(59));
                            H.Direct();
                        }
                        try
                        {
                            a0 = H.Make(4);
                            Array.Sort(H.Two, H.Cmp);
                            H.Next();
                        }
                        catch (E2)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x3);
                                C7.Touch();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(x3);
                                a0 = a0;
                                sum = sum * 5 + H.Use2(H.Make(94), H.Pass(x1));
                                throw;
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(x6);
                        }
                        H.Direct();
                        H.Direct();
                    }
                    catch (E2)
                    {
                        try
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                GC.Collect();
                                object x9 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use2(x1, H.Make(37));
                                x3 = H.Make(25);
                            }
                            H.Direct();
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use2(H.Pass(a0), H.Pass(H.Func()));
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.Collect();
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Act();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception) when (H.Use(a0) != 59)
                {
                    sum = sum * 5 + H.Use(x2);
                    H.Next();
                    sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? x3 : H.Make(21)));
                }
                catch (Exception)
                {
                    x6 = x1;
                    sum = sum * 5 + H.Use2(H.Make(64), Array.Find(H.Pairs, H.Find).Item1);
                }
                H.Direct();
                Pair p10 = H.MakePair(H.Make(20), x6);
            }
            H.Next();
            H.Direct();
            sum = sum * 5 + H.Use2(H.Make(30), H.Func());
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            try
                            {
                                H.Next();
                                object x7 = (H.Rnd(2) == 0 ? H.Make(30) : H.Make(95));
                                GC.WaitForPendingFinalizers();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x8 = x1;
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            try
                            {
                                GC.Collect();
                                C5.Touch();
                                H.Act();
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                                sum = sum * 5 + H.Use2(x3, H.Pass(H.Make(sum & 63)));
                            }
                            catch (Exception)
                            {
                                H.Act();
                                object x9 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                        }
                    }
                    else
                    {
                        H.Sort();
                        Pair p10 = H.MakePair(x1, a0);
                    }
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Sort();
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : Array.Find(H.Pairs, H.Find).Item1), H.Make(8));
                a0 = H.Pass(H.Make(sum & 63));
                C5.Touch();
                GC.Collect();
            }
            x3 = H.Make(sum & 63);
            x3 = H.Make(sum & 63);
            object x11 = H.Func();
            x3 = H.Make(25);
        }
        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(74))) : H.Pass(H.Make(32))));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use(x3);
            object x5 = null;
            GC.Collect();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(a0);
            try
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            object x5 = H.Make(61);
                            sum = sum * 5 + H.Use(x4);
                        }
                        else
                        {
                            try
                            {
                                x1 = H.Pass(a0);
                                Pair p6 = H.MakePair(H.Make(70), x4);
                                H.Act();
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x4);
                                throw;
                            }
                            H.Act();
                        }
                        try
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            H.Direct();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(x2, H.Func());
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        Pair p7 = H.MakePair(H.Make(80), x1);
                        sum = sum * 5 + H.Use2(x1, x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x4);
                    break;
                }
                object x8 = H.Pass(H.Pass(H.Pass(H.Make(sum & 63))));
                x8 = H.Make(sum & 63);
                GC.Collect();
            }
            finally
            {
                H.Next();
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(a0, x4);
            }
            H.Sort();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? x1 : H.Func()));
            sum = sum * 5 + H.Use(x1);
            object x9 = H.Pass(H.Make(46));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                object x4 = H.Make(sum & 63);
            }
            else
            {
                H.Next();
            }
            H.Next();
            H.Sort();
            object x5 = Array.Find(H.Pairs, H.Find).Item1;
            try
            {
                try
                {
                    H.Act();
                    if (H.Rnd(2) == 0)
                    {
                        object x6 = H.Func();
                        try
                        {
                            try
                            {
                                x2 = H.Func();
                                sum = sum * 5 + H.Use(a0);
                            }
                            finally
                            {
                                Pair p7 = H.MakePair(x5, x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            Pair p8 = H.MakePair(H.Pass(H.Pass(null)), a0);
                            a0 = H.Make(sum & 63);
                            H.Act();
                        }
                        catch (E2)
                        {
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                x6 = (H.Rnd(2) == 0 ? x5 : H.Make(sum & 63));
                                Array.Sort(H.Two, H.Cmp);
                                Pair p10 = H.MakePair((H.Rnd(2) == 0 ? H.Make(32) : H.Make(24)), x6);
                            }
                            sum = sum * 5 + H.Use(x6);
                            throw;
                        }
                        catch (Exception)
                        {
                            try
                            {
                                GC.Collect();
                                H.Direct();
                            }
                            finally
                            {
                                Pair p11 = H.MakePair(H.Make(5), x5);
                                Pair p12 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x6, null);
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use(x5);
                    }
                    else
                    {
                        object x13 = H.Func();
                        H.Next();
                    }
                }
                catch (E2) when (H.Use(x5) != 13)
                {
                    x5 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Make(5) : H.Make(31)));
                }
                catch (Exception)
                {
                    try
                    {
                        a0 = H.Pass(H.Make(30));
                        object x14 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (E1)
                    {
                        x2 = x5;
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception) when (H.Use(a0) != 46)
                    {
                        sum = sum * 5 + H.Use(x2);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x2);
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use2(x2, null);
                }
                H.Next();
                object x15 = H.Pass(H.Pass(x5));
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use(x2);
                object x16 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x5);
            }
            catch (Exception)
            {
                H.Direct();
                sum = sum * 5 + H.Use(a0);
            }
            GC.Collect();
            sum = sum * 5 + H.Use(x5);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(72));
            sum = sum * 5 + H.Use2(x3, x1);
            if (H.Rnd(2) == 0)
            {
                try
                {
                    object x6 = x5;
                    H.Sort();
                    H.Next();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use2(H.Func(), a0);
                    try
                    {
                        try
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : Array.Find(H.Pairs, H.Find).Item1));
                        }
                        catch (E2)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x7 = x1;
                                Pair p8 = H.MakePair(H.Make(94), x1);
                                H.Next();
                                break;
                            }
                            x2 = H.Make(8);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        H.Next();
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                        x1 = x5;
                        sum = sum * 5 + H.Use(x5);
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use(x2);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Act();
                x1 = H.Make(81);
            }
            else
            {
                x5 = H.Make(40);
                GC.WaitForPendingFinalizers();
            }
            C9.Touch();
            H.Next();
            GC.Collect();
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Pass(a0));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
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
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            try
                            {
                                C13.Touch();
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                Pair p7 = H.MakePair((H.Rnd(2) == 0 ? H.Make(46) : H.Make(84)), x3);
                                sum = sum * 5 + H.Use2(a0, H.Make(81));
                                throw;
                            }
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                object x8 = H.Make(sum & 63);
                                H.Direct();
                                GC.Collect();
                                C9.Touch();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                            }
                            try
                            {
                                H.Direct();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(a0);
                                C1.Touch();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Sort();
                        }
                        H.Next();
                    }
                    object x9 = H.Make(sum & 63);
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x3);
                }
                H.Next();
                Pair p10 = H.MakePair(H.Func(), a0);
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use(a0);
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            }
            H.Next();
            Pair p11 = H.MakePair(H.Make(99), x1);
            GC.Collect();
            object x12 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Func() : Array.Find(H.Pairs, H.Find).Item1) : H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(98);
            try
            {
                try
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        sum = sum * 5 + H.Use(x2);
                        object x6 = H.Make(sum & 63);
                        object x7 = x6;
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use2(x4, a0);
                    }
                    if (H.Rnd(3) == 0)
                    {
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x2);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(x4);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                    }
                    else
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(x4));
                                sum = sum * 5 + H.Use(x4);
                                GC.Collect();
                                GC.WaitForPendingFinalizers();
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 43)
                            {
                                x4 = H.Make(sum & 63);
                                x4 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), null);
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(a0, H.Func());
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                            GC.Collect();
                        }
                        catch (E2)
                        {
                            x2 = H.Make(sum & 63);
                            Pair p9 = H.MakePair(H.Make(sum & 63), a0);
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            object x10 = H.Pass(H.Make(46));
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x1, x2);
                            throw;
                        }
                        x4 = x4;
                    }
                    sum = sum * 5 + H.Use(x2);
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use2(H.Make(80), H.Pass(H.Func()));
                    sum = sum * 5 + H.Use(x4);
                }
                catch (Exception) when (H.Use(x2) != 13)
                {
                    object x11 = H.Pass(H.Make(87));
                    H.Next();
                    sum = sum * 5 + H.Use(x4);
                }
                H.Next();
                Pair p12 = H.MakePair(x4, x4);
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
                sum = sum * 5 + H.Use(x4);
            }
            H.Act();
            GC.WaitForPendingFinalizers();
            x2 = H.Make(0);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(a0);
            H.Next();
            GC.WaitForPendingFinalizers();
            a0 = H.Pass(H.Func());
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                object x4 = H.Pass(null);
                Pair p5 = H.MakePair(H.Pass(x2), x4);
                GC.Collect();
            }
            finally
            {
                H.Sort();
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            sum = sum * 5 + H.Use2(a0, H.Make(4));
            try
            {
                try
                {
                    a0 = Array.Find(H.Pairs, H.Find).Item1;
                    object x6 = H.Make(32);
                }
                finally
                {
                    object x7 = H.Pass(H.Func());
                    sum = sum * 5 + H.Use2(x2, x1);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2) when (H.Use(a0) != 50)
            {
                object x8 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            H.Act();
            x2 = H.Make(sum & 63);
            C9.Touch();
        }
        sum = sum * 5 + H.Use2(H.Make(78), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(H.Func(), x1);
            Array.Sort(H.Two, H.Cmp);
            try
            {
                try
                {
                    try
                    {
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            object x5 = Array.Find(H.Pairs, H.Find).Item1;
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                H.Act();
                                C3.Touch();
                                H.Sort();
                                H.Next();
                                object x7 = x5;
                            }
                            object x8 = H.Make(62);
                        }
                        p3 = H.MakePair(a0, H.Make(sum & 63));
                        object x9 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                        GC.WaitForPendingFinalizers();
                    }
                    finally
                    {
                        for (int i10 = 0; i10 < 2; i10++)
                        {
                            a0 = H.Make(sum & 63);
                            H.Next();
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                                x1 = x1;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            a0 = H.Pass((H.Rnd(2) == 0 ? H.Make(47) : H.Make(sum & 63)));
                            object x11 = H.Pass(H.Make(sum & 63));
                        }
                        sum = sum * 5 + H.Use2(a0, a0);
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Make(11)));
                    object x12 = a0;
                }
                catch (E2)
                {
                    Pair p13 = H.MakePair(H.Make(15), a0);
                    object x14 = H.Make(9);
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                catch (Exception) when (H.Use(x1) != 3)
                {
                    H.Direct();
                    H.Act();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use(p3.B);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                Pair p15 = H.MakePair(H.Pass(H.Make(sum & 63)), p3.B);
                sum = sum * 5 + H.Use(x1);
            }
            GC.Collect();
            GC.WaitForPendingFinalizers();
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x2);
            Pair p4 = H.MakePair(x2, a0);
            for (int i5 = 0; i5 < 3; i5++)
            {
                GC.Collect();
                a0 = H.Make(79);
                p4 = H.MakePair(x1, H.Make(sum & 63));
                for (int i6 = 0; i6 < 3; i6++)
                {
                    x1 = H.Make(87);
                    C12.Touch();
                    a0 = H.Make(sum & 63);
                }
            }
            H.Act();
            for (int i7 = 0; i7 < 3; i7++)
            {
                try
                {
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            try
                            {
                                H.Act();
                            }
                            finally
                            {
                                object x9 = H.Make(60);
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            GC.Collect();
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Func());
                        }
                        H.Next();
                        sum = sum * 5 + H.Use2(x2, H.Func());
                        try
                        {
                            try
                            {
                                C14.Touch();
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                                H.Direct();
                            }
                            catch (E2) when (H.Use(p4.B) != 13)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(p4.B);
                            }
                            catch (Exception) when (H.Use(x1) != 17)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), x1);
                            }
                            H.Sort();
                            C8.Touch();
                        }
                        finally
                        {
                            x1 = H.Make(sum & 63);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        }
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x2);
                    }
                    GC.Collect();
                    H.Next();
                }
                catch (E2)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception) when (H.Use(a0) != 48)
                {
                    a0 = H.Make(53);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(80));
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
                p4 = H.MakePair(x2, x1);
                H.Next();
            }
            H.Direct();
            H.Next();
        }
        sum = sum * 5 + H.Use2(H.Pass(null), H.Pass(x1));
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
                GC.Collect();
                GC.Collect();
            }
            H.Sort();
            H.Next();
            H.Next();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                x2 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(x2, H.Make(55));
            }
            try
            {
                H.Next();
                object x5 = H.Make(sum & 63);
                x5 = H.Make(32);
            }
            catch (Exception) when (H.Use(x2) != 49)
            {
                GC.Collect();
                try
                {
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x2);
                    }
                    x1 = H.Make(sum & 63);
                    GC.WaitForPendingFinalizers();
                }
                catch (E1)
                {
                    GC.WaitForPendingFinalizers();
                    x3 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Make(78), H.Func());
                }
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                for (int i7 = 0; i7 < 2; i7++)
                {
                    sum = sum * 5 + H.Use(x2);
                    H.Act();
                    sum = sum * 5 + H.Use(a0);
                    H.Direct();
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x9 = H.Pass(H.Make(68));
                                H.Sort();
                            }
                            catch (E1)
                            {
                                Pair p10 = H.MakePair(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use2(x2, a0);
                            }
                            catch (Exception)
                            {
                                object x11 = H.Make(40);
                                sum = sum * 5 + H.Use2(H.Make(96), x1);
                            }
                            sum = sum * 5 + H.Use(x3);
                        }
                        else
                        {
                            x3 = H.Pass(x2);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(x3);
                    }
                }
                Pair p12 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                sum = sum * 5 + H.Use(x2);
            }
            object x13 = H.Make(32);
            Pair p14 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
            GC.WaitForPendingFinalizers();
            p14 = H.MakePair(x3, H.Make(sum & 63));
            x1 = H.Make(21);
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(4)) : H.Make(sum & 63)), H.Func());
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
                    Array.Sort(H.Two, H.Cmp);
                    GC.Collect();
                }
                finally
                {
                    x1 = H.Make(sum & 63);
                    H.Next();
                    sum = sum * 5 + H.Use(x2);
                }
                H.Next();
                sum = sum * 5 + H.Use2(x2, H.Make(55));
                object x5 = H.Make(58);
            }
            object x6 = null;
            x2 = H.Pass(H.Make(95));
            if (H.Rnd(3) == 0)
            {
                try
                {
                    try
                    {
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            try
                            {
                                H.Next();
                                object x8 = H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(94)));
                                object x9 = H.Make(13);
                                H.Sort();
                            }
                            catch (InvalidOperationException)
                            {
                                object x10 = H.Make(sum & 63);
                                Pair p11 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x6);
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                            object x12 = x2;
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1)
                    {
                        H.Next();
                        try
                        {
                            object x13 = H.Make(2);
                            H.Direct();
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        catch (Exception)
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use(x2);
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(x2) != 29)
                    {
                        try
                        {
                            try
                            {
                                Pair p14 = H.MakePair(H.Make(45), x2);
                                object x15 = H.Make(85);
                                GC.WaitForPendingFinalizers();
                            }
                            finally
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use2(x2, H.Make(12));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Direct();
                        }
                        catch (Exception) when (H.Use(x6) != 7)
                        {
                            Pair p16 = H.MakePair(H.Make(sum & 63), x1);
                            x2 = H.Make(79);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                        H.Direct();
                        sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                    }
                    a0 = x1;
                    GC.WaitForPendingFinalizers();
                }
                catch (InvalidOperationException)
                {
                    H.Next();
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    a0 = H.Make(51);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                H.Act();
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use2(x1, H.Func());
                a0 = null;
                continue;
            }
            a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func());
            Array.Sort(H.Two, H.Cmp);
            for (int i3 = 0; i3 < 2; i3++)
            {
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
            for (int i4 = 0; i4 < 2; i4++)
            {
                GC.WaitForPendingFinalizers();
                object x5 = (H.Rnd(2) == 0 ? H.Make(52) : H.Pass(H.Make(sum & 63)));
                if (H.Rnd(2) == 0)
                {
                    Pair p6 = H.MakePair(x5, x1);
                    p6 = H.MakePair(p6.B, x5);
                }
                else
                {
                    a0 = H.Make(23);
                }
            }
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(a0);
            H.Act();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(H.Make(25), H.Func());
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(a0);
            x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func());
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use2(x3, H.Make(40));
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use2(H.Func(), H.Func());
                        x2 = H.Make(37);
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            x2 = H.Make(sum & 63);
                            a0 = H.Func();
                            try
                            {
                                object x5 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                                object x6 = H.Pass(H.Make(sum & 63));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(a0);
                                C3.Touch();
                                sum = sum * 5 + H.Use(x1);
                            }
                            C1.Touch();
                        }
                        catch (InvalidOperationException)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        object x7 = H.Make(sum & 63);
                    }
                }
                H.Next();
            }
            else
            {
                x1 = a0;
                object x8 = H.Make(55);
            }
            sum = sum * 5 + H.Use2(x3, H.Make(23));
            x1 = (H.Rnd(2) == 0 ? null : H.Make(59));
            object x9 = H.Make(98);
            sum = sum * 5 + H.Use(x2);
            GC.Collect();
            object x10 = H.Func();
        }
        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Pass(a0) : H.Func()));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    for (int i3 = 0; i3 < 2; i3++)
                    {
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            x1 = H.Make(sum & 63);
                            x1 = H.Make(0);
                            H.Act();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                        try
                        {
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(88));
                                object x6 = H.Make(sum & 63);
                                a0 = H.Pass(x1);
                                Pair p7 = H.MakePair(H.Make(sum & 63), x6);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        try
                        {
                            try
                            {
                                H.Next();
                                x1 = H.Func();
                                GC.Collect();
                            }
                            catch (E1)
                            {
                                H.Next();
                                H.Direct();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception) when (H.Use(a0) != 33)
                            {
                                object x8 = a0;
                                sum = sum * 5 + H.Use2(H.Make(27), H.Make(34));
                            }
                            H.Sort();
                        }
                        catch (E2) when (H.Use(a0) != 41)
                        {
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Sort();
                    }
                    object x9 = H.Make(26);
                    GC.WaitForPendingFinalizers();
                }
                x1 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(87))) : H.Make(sum & 63));
                Pair p10 = H.MakePair(x1, x1);
            }
            sum = sum * 5 + H.Use(x1);
            H.Direct();
            object x11 = H.Func();
            H.Next();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(26)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            if (H.Rnd(3) == 0)
            {
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x2);
                break;
            }
            else
            {
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        H.Direct();
                    }
                    catch (E1)
                    {
                        object x5 = (H.Rnd(2) == 0 ? a0 : a0);
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        a0 = H.Make(34);
                        try
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                H.Next();
                                x1 = H.Pass(H.Make(45));
                                C6.Touch();
                                object x7 = H.Make(sum & 63);
                                object x8 = H.Make(sum & 63);
                            }
                            x3 = H.Make(49);
                        }
                        catch (Exception)
                        {
                            object x9 = a0;
                            H.Direct();
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Act();
                        sum = sum * 5 + H.Use(x3);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    for (int i10 = 0; i10 < 3; i10++)
                    {
                        x1 = H.Make(sum & 63);
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            GC.Collect();
                        }
                        catch (E1)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x11 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                                H.Direct();
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Make(74)));
                            }
                            sum = sum * 5 + H.Use(x3);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Pair p12 = H.MakePair(H.Make(53), x2);
                            }
                            catch (InvalidOperationException)
                            {
                                H.Next();
                                object x13 = H.Func();
                                sum = sum * 5 + H.Use2(x2, H.Make(68));
                            }
                            catch (Exception)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x2, H.Func());
                                throw;
                            }
                            sum = sum * 5 + H.Use2(x1, H.Make(53));
                        }
                        H.Act();
                        x1 = H.Make(67);
                        object x14 = (H.Rnd(2) == 0 ? x2 : H.Make(1));
                        a0 = x2;
                    }
                    H.Next();
                }
                catch (E1)
                {
                    Pair p15 = H.MakePair(H.Func(), a0);
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                }
            }
            sum = sum * 5 + H.Use(a0);
            x3 = H.Make(22);
            H.Direct();
        }
        sum = sum * 5 + H.Use(a0);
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
                object x4 = H.Func();
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                H.Act();
                sum = sum * 5 + H.Use(x2);
            }
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
            try
            {
                try
                {
                    object x5 = x1;
                    sum = sum * 5 + H.Use(x5);
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    try
                    {
                        try
                        {
                            a0 = H.Make(sum & 63);
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                            }
                            else
                            {
                                x2 = H.Pass(H.Func());
                            }
                            a0 = null;
                            H.Sort();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                object x6 = H.Make(88);
                                object x7 = H.Make(40);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                a0 = H.Make(14);
                                sum = sum * 5 + H.Use2(H.Make(53), H.Make(90));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.WaitForPendingFinalizers();
                    }
                    finally
                    {
                        x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63)));
                        H.Act();
                        sum = sum * 5 + H.Use2(a0, x2);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                }
                H.Direct();
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                object x8 = H.Func();
                object x9 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x2);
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
