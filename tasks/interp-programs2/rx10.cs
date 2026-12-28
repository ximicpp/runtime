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
            H.Direct();
            try
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    object x3 = (H.Rnd(2) == 0 ? H.Pass(H.Make(36)) : x1);
                    C3.Touch();
                }
                catch (Exception) when (H.Use(a0) != 14)
                {
                    C3.Touch();
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(a0, H.Func());
                }
                H.Next();
                sum = sum * 5 + H.Use2(a0, H.Make(72));
                try
                {
                    H.Sort();
                    H.Direct();
                }
                catch (Exception)
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(a0);
                    }
                    else
                    {
                        Pair p4 = H.MakePair(x1, x1);
                        GC.Collect();
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
            finally
            {
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    H.Next();
                    H.Sort();
                    H.Next();
                }
                catch (E1) when (H.Use(a0) != 8)
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x1);
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                H.Sort();
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (E2) when (H.Use(a0) != 45)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Act();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                x1 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Func()) : H.Make(46));
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                Pair p5 = H.MakePair(H.Pass(x1), a0);
                                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(77) : H.Pass(H.Make(93))));
                                object x6 = H.Make(sum & 63);
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 37)
                            {
                                a0 = null;
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(H.Func(), Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        catch (Exception)
                        {
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(H.Make(54), Array.Find(H.Pairs, H.Find).Item1);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    object x7 = null;
                    sum = sum * 5 + H.Use(x1);
                }
                GC.WaitForPendingFinalizers();
                Pair p8 = H.MakePair(H.Func(), a0);
                sum = sum * 5 + H.Use(x1);
            }
            a0 = H.Make(22);
            object x9 = H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1));
            H.Direct();
            sum = sum * 5 + H.Use2(x9, H.Pass((H.Rnd(2) == 0 ? H.Make(66) : H.Pass(H.Make(sum & 63)))));
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = (H.Rnd(2) == 0 ? H.Pass(x3) : H.Func());
            object x6 = H.Func();
            sum = sum * 5 + H.Use2(H.Pass(H.Make(80)), null);
            Pair p7 = H.MakePair(H.Make(sum & 63), x3);
            if (H.Rnd(3) == 0)
            {
                for (int i8 = 0; i8 < 2; i8++)
                {
                    a0 = H.Pass(H.Func());
                    x6 = H.Make(1);
                }
                for (int i9 = 0; i9 < 2; i9++)
                {
                    try
                    {
                        for (int i10 = 0; i10 < 3; i10++)
                        {
                            sum = sum * 5 + H.Use(x3);
                            try
                            {
                                object x11 = H.Make(sum & 63);
                                p7 = H.MakePair(x5, H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (InvalidOperationException)
                            {
                                H.Next();
                                object x12 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x2);
                            }
                            object x13 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x6);
                            object x14 = H.Make(19);
                        }
                    }
                    catch (E2)
                    {
                        object x15 = x6;
                        sum = sum * 5 + H.Use(x5);
                    }
                    catch (Exception)
                    {
                        object x16 = H.Pass(H.Make(sum & 63));
                        object x17 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                    }
                    object x18 = Array.Find(H.Pairs, H.Find).Item1;
                    p7 = H.MakePair(x6, H.Pass(H.Make(8)));
                    Array.Sort(H.Two, H.Cmp);
                    x1 = H.Func();
                }
                Pair p19 = H.MakePair(H.Pass(H.Make(sum & 63)), x3);
                continue;
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass((H.Rnd(2) == 0 ? x3 : x1)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use(x1);
            object x4 = H.Pass(x2);
            object x5 = H.Pass(a0);
            try
            {
                x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1);
            }
            catch (InvalidOperationException)
            {
                H.Next();
                sum = sum * 5 + H.Use(x1);
            }
            H.Sort();
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(x1);
                Pair p6 = H.MakePair(x2, x5);
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception) when (H.Use(x1) != 35)
                {
                    C13.Touch();
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception) when (H.Use(x2) != 4)
                {
                    object x7 = H.Make(62);
                    sum = sum * 5 + H.Use2(p6.B, H.Make(sum & 63));
                    throw;
                }
                GC.WaitForPendingFinalizers();
                continue;
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Act();
            sum = sum * 5 + H.Use2(a0, H.Make(24));
            sum = sum * 5 + H.Use(x3);
            for (int i5 = 0; i5 < 2; i5++)
            {
                x3 = H.Make(15);
                Pair p6 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                GC.WaitForPendingFinalizers();
            }
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.WaitForPendingFinalizers();
            H.Act();
            for (int i5 = 0; i5 < 3; i5++)
            {
                x2 = x1;
                try
                {
                    object x6 = H.Pass(H.Pass(H.Make(10)));
                    if (H.Rnd(2) == 0)
                    {
                        H.Direct();
                        try
                        {
                            try
                            {
                                GC.Collect();
                                H.Next();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                                sum = sum * 5 + H.Use(x6);
                                sum = sum * 5 + H.Use2(x1, H.Make(60));
                                throw;
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(56)));
                            H.Direct();
                        }
                        catch (InvalidOperationException) when (H.Use(x2) != 6)
                        {
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(54)));
                            sum = sum * 5 + H.Use(x6);
                        }
                        catch (Exception)
                        {
                            C5.Touch();
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        object x7 = x3;
                    }
                    object x8 = H.Pass(H.Func());
                }
                catch (E1) when (H.Use(x1) != 38)
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x2);
                }
                H.Sort();
                Pair p9 = H.MakePair((H.Rnd(2) == 0 ? x1 : H.Func()), x1);
                Pair p10 = H.MakePair(H.Make(sum & 63), a0);
                object x11 = H.Make(sum & 63);
            }
            sum = sum * 5 + H.Use2(a0, x1);
            Pair p12 = H.MakePair(H.Make(sum & 63), a0);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Sort();
            H.Next();
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(x3);
                if (H.Rnd(2) == 0)
                {
                    GC.WaitForPendingFinalizers();
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            try
                            {
                                x3 = H.Make(sum & 63);
                                Pair p5 = H.MakePair(H.Func(), a0);
                            }
                            finally
                            {
                                object x6 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x3);
                            }
                            H.Next();
                            GC.Collect();
                        }
                        finally
                        {
                            if (H.Rnd(3) == 0)
                            {
                                x3 = H.Make(16);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(a0, a0);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        C8.Touch();
                    }
                }
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(47));
            }
            Array.Sort(H.Two, H.Cmp);
            H.Next();
            sum = sum * 5 + H.Use(x3);
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Pass(H.Make(41)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                Pair p4 = H.MakePair(H.Make(sum & 63), x1);
                x2 = H.Pass(H.Make(sum & 63));
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1)
            {
                try
                {
                    try
                    {
                        try
                        {
                            a0 = H.Make(44);
                            sum = sum * 5 + H.Use2(x2, H.Make(86));
                            Pair p5 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), x2);
                            H.Next();
                        }
                        catch (E1) when (H.Use(x2) != 56)
                        {
                            try
                            {
                                a0 = x1;
                                a0 = a0;
                                GC.Collect();
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use2(H.Make(14), H.Pass(H.Make(16)));
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Func(), H.Func());
                        }
                        catch (Exception)
                        {
                            try
                            {
                                object x6 = H.Make(sum & 63);
                                object x7 = H.Pass(H.Make(sum & 63));
                                H.Next();
                                H.Act();
                            }
                            catch (E1) when (H.Use(x1) != 5)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                            }
                            Pair p8 = H.MakePair(H.Make(sum & 63), x2);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Sort();
                        if (H.Rnd(2) == 0)
                        {
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                Pair p10 = H.MakePair(x2, x1);
                                x2 = H.Func();
                                x1 = H.Make(96);
                            }
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            object x11 = H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                        }
                        else
                        {
                            sum = sum * 5 + H.Use2(a0, a0);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        C3.Touch();
                    }
                    catch (Exception) when (H.Use(a0) != 10)
                    {
                        object x12 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(H.Func(), H.Func());
                        throw;
                    }
                    catch (Exception)
                    {
                        H.Sort();
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(67)), H.Make(sum & 63));
                    H.Direct();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    object x13 = x2;
                    Pair p14 = H.MakePair(H.Make(9), x2);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Sort();
                object x15 = H.Func();
                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(93)));
            }
            GC.Collect();
            H.Direct();
            x1 = H.Make(sum & 63);
            a0 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
            H.Sort();
        }
        sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                C6.Touch();
                Array.Sort(H.Two, H.Cmp);
            }
            if (H.Rnd(2) == 0)
            {
                GC.WaitForPendingFinalizers();
                try
                {
                    x2 = H.Pass(H.Make(sum & 63));
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                break;
            }
            else
            {
                try
                {
                    H.Act();
                    GC.Collect();
                    x2 = H.Make(sum & 63);
                    GC.Collect();
                }
                catch (E1)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(66))), H.Make(77));
                        H.Next();
                    }
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use2(x1, H.Func());
                }
                catch (Exception) when (H.Use(x1) != 33)
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            object x6 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : x1));
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (E2)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                sum = sum * 5 + H.Use2(x2, x1);
                                x6 = x6;
                                x6 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63))));
                                C9.Touch();
                            }
                        }
                        finally
                        {
                            object x8 = H.Make(5);
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                    }
                    sum = sum * 5 + H.Use(x2);
                }
            }
            sum = sum * 5 + H.Use(x2);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x1 = null;
            try
            {
                object x4 = H.Make(99);
                try
                {
                    object x5 = x1;
                    GC.Collect();
                    x4 = H.Pass(H.Make(50));
                    H.Direct();
                }
                catch (Exception)
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            object x6 = Array.Find(H.Pairs, H.Find).Item1;
                            H.Next();
                        }
                        finally
                        {
                            C7.Touch();
                            x2 = H.Make(14);
                            sum = sum * 5 + H.Use(x4);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    else
                    {
                        H.Next();
                    }
                    x4 = H.Make(38);
                    sum = sum * 5 + H.Use(x4);
                }
                H.Direct();
            }
            catch (InvalidOperationException) when (H.Use(x2) != 17)
            {
                Pair p7 = H.MakePair(H.Make(70), x2);
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(H.Func(), H.Make(90));
            }
            catch (Exception)
            {
                Pair p8 = H.MakePair(H.Make(sum & 63), x2);
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        for (int i9 = 0; i9 < 3; i9++)
                        {
                            object x10 = H.Make(sum & 63);
                            object x11 = H.Make(12);
                        }
                    }
                    H.Direct();
                }
                finally
                {
                    x2 = x2;
                    GC.Collect();
                    sum = sum * 5 + H.Use(x2);
                }
                C7.Touch();
                sum = sum * 5 + H.Use2(H.Make(73), H.Pass(H.Make(46)));
            }
            sum = sum * 5 + H.Use2(a0, H.Make(73));
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                sum = sum * 5 + H.Use2(x3, H.Make(31));
                                H.Act();
                                sum = sum * 5 + H.Use(x3);
                                Pair p6 = H.MakePair(H.Func(), a0);
                                x3 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : x1);
                            }
                            x2 = H.Pass(H.Make(58));
                        }
                        catch (InvalidOperationException) when (H.Use(x2) != 22)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(x3);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                H.Next();
                                Pair p7 = H.MakePair(x1, x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 50)
                            {
                                x2 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(H.Make(33), H.Make(46));
                                sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                            }
                            GC.Collect();
                            object x8 = x2;
                            sum = sum * 5 + H.Use(x3);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    else
                    {
                        try
                        {
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                object x10 = H.Make(46);
                                Array.Sort(H.Two, H.Cmp);
                                H.Sort();
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : Array.Find(H.Pairs, H.Find).Item1), H.Make(76));
                            }
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(x3, H.Make(2));
                            sum = sum * 5 + H.Use(x3);
                        }
                    }
                    sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), Array.Find(H.Pairs, H.Find).Item1);
                    for (int i11 = 0; i11 < 2; i11++)
                    {
                        sum = sum * 5 + H.Use(x2);
                        GC.Collect();
                        try
                        {
                            for (int i12 = 0; i12 < 3; i12++)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(23));
                                sum = sum * 5 + H.Use2(x2, H.Make(21));
                                object x13 = H.Pass(H.Make(33));
                            }
                        }
                        catch (E2)
                        {
                            x2 = Array.Find(H.Pairs, H.Find).Item1;
                            sum = sum * 5 + H.Use2(x2, H.Pass(x2));
                        }
                        C3.Touch();
                    }
                }
                else
                {
                    object x14 = H.Make(sum & 63);
                }
                GC.Collect();
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            Pair p15 = H.MakePair(H.Make(sum & 63), x2);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Func()));
            object x16 = H.Make(6);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(43));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Make(sum & 63);
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception) when (H.Use(x1) != 48)
                        {
                            H.Act();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (E2) when (H.Use(x1) != 58)
                            {
                                x1 = H.Make(22);
                                sum = sum * 5 + H.Use2(a0, x1);
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(x1, H.Make(50));
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            throw;
                        }
                        H.Sort();
                        Pair p4 = H.MakePair(H.Make(37), x1);
                    }
                    catch (Exception) when (H.Use(a0) != 5)
                    {
                        H.Next();
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            object x6 = x1;
                            sum = sum * 5 + H.Use(a0);
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        object x7 = H.Make(86);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    Pair p8 = H.MakePair(H.Pass(H.Func()), a0);
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use2(a0, a0);
                        }
                        else
                        {
                            try
                            {
                                object x9 = H.Make(47);
                                object x10 = H.Make(sum & 63);
                                C6.Touch();
                            }
                            catch (E1)
                            {
                                x1 = null;
                                H.Sort();
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                        }
                        object x11 = a0;
                        a0 = H.Make(41);
                    }
                    catch (Exception)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception) when (H.Use(x1) != 17)
                {
                    sum = sum * 5 + H.Use2(x1, H.Pass((H.Rnd(2) == 0 ? H.Make(6) : x1)));
                    a0 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : null));
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                Array.Sort(H.Two, H.Cmp);
                H.Direct();
                Pair p12 = H.MakePair(H.Pass(H.Make(30)), x1);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
            }
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Pass(H.Make(sum & 63));
            x1 = a0;
            a0 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x3);
            try
            {
                object x5 = x3;
                sum = sum * 5 + H.Use(x1);
                H.Next();
            }
            catch (Exception) when (H.Use(x2) != 3)
            {
                H.Next();
                Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception) when (H.Use(x2) != 25)
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    try
                    {
                        try
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                object x8 = a0;
                                x8 = null;
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(x2, x1);
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Next();
                        x2 = H.Func();
                    }
                    catch (E2)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    GC.Collect();
                }
                catch (E1) when (H.Use(x3) != 2)
                {
                    sum = sum * 5 + H.Use(a0);
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    a0 = H.Func();
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use2(x1, H.Make(90));
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            H.Act();
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x1);
            object x9 = H.Make(sum & 63);
            x9 = H.Func();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                if (H.Rnd(2) == 0)
                {
                    if (H.Rnd(3) == 0)
                    {
                        H.Act();
                    }
                    else
                    {
                        sum = sum * 5 + H.Use(x3);
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x2);
                                H.Direct();
                                C5.Touch();
                            }
                            GC.Collect();
                        }
                        catch (E1)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x3);
                                object x6 = H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Func()));
                                Pair p7 = H.MakePair(H.Pass(H.Pass(H.Func())), a0);
                                H.Next();
                            }
                            catch (E1) when (H.Use(x3) != 47)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x1, H.Make(1));
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception) when (H.Use(a0) != 30)
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x3);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            a0 = H.Func();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                    }
                    sum = sum * 5 + H.Use(x2);
                }
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(H.Make(56), H.Func());
                sum = sum * 5 + H.Use(a0);
            }
            object x8 = (H.Rnd(2) == 0 ? x2 : H.Make(sum & 63));
            object x9 = H.Make(32);
            C8.Touch();
            sum = sum * 5 + H.Use(x3);
            x1 = x9;
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x3);
            object x5 = H.Make(29);
            Pair p6 = H.MakePair(H.Make(55), x5);
            sum = sum * 5 + H.Use2(x2, H.Func());
            x1 = H.Func();
            if (H.Rnd(3) == 0)
            {
                try
                {
                    H.Direct();
                }
                catch (E2)
                {
                    if (H.Rnd(3) == 0)
                    {
                        x5 = H.Make(60);
                        GC.Collect();
                        try
                        {
                            H.Direct();
                            object x7 = H.Make(sum & 63);
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(H.Make(3), (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)));
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        H.Sort();
                        return sum;
                    }
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2) when (H.Use(a0) != 50)
                    {
                        sum = sum * 5 + H.Use(x5);
                        try
                        {
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                GC.WaitForPendingFinalizers();
                                p6 = H.MakePair(a0, a0);
                                a0 = x5;
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2) when (H.Use(p6.A) != 35)
                        {
                            sum = sum * 5 + H.Use2(H.Func(), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x3);
                            sum = sum * 5 + H.Use2(x2, H.Pass(x3));
                        }
                        H.Act();
                        sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                        throw;
                    }
                    catch (Exception) when (H.Use(x1) != 41)
                    {
                        try
                        {
                            GC.WaitForPendingFinalizers();
                            x5 = H.Func();
                            x1 = x2;
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x5);
                        }
                        sum = sum * 5 + H.Use(p6.B);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                }
            }
            else
            {
                object x9 = x1;
            }
            x3 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(a0);
            a0 = H.Make(87);
            try
            {
                try
                {
                    try
                    {
                        a0 = H.Func();
                    }
                    catch (E2)
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        H.Sort();
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Act();
                    GC.WaitForPendingFinalizers();
                }
                catch (E1)
                {
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        object x4 = x1;
                        try
                        {
                            object x5 = H.Make(sum & 63);
                            object x6 = H.Pass(x1);
                            try
                            {
                                object x7 = H.Make(61);
                                object x8 = H.Make(94);
                                object x9 = H.Make(sum & 63);
                                H.Act();
                            }
                            catch (InvalidOperationException)
                            {
                                object x10 = H.Make(95);
                                H.Sort();
                                sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Make(sum & 63) : null));
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            H.Direct();
                            object x11 = H.Make(13);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Act();
                    }
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(H.Make(59), H.Pass(H.Pass(H.Make(53))));
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x12 = H.Pass(H.Pass(H.Pass(H.Make(93))));
                                Pair p13 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                            }
                            sum = sum * 5 + H.Use2(a0, a0);
                        }
                        C14.Touch();
                        C12.Touch();
                    }
                    catch (InvalidOperationException)
                    {
                        try
                        {
                            H.Direct();
                            H.Act();
                            a0 = H.Make(61);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            a0 = H.Func();
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        x1 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    catch (Exception) when (H.Use(a0) != 36)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Func());
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Make(87));
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                catch (Exception)
                {
                    C8.Touch();
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x1);
                }
                sum = sum * 5 + H.Use(a0);
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use2(null, H.Make(17));
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x1);
            }
            GC.Collect();
            Pair p14 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
            sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Func() : null)), (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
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
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                            break;
                        }
                        sum = sum * 5 + H.Use2(x3, H.Make(66));
                        x1 = H.Make(66);
                        object x6 = H.Make(sum & 63);
                        x3 = null;
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                    C11.Touch();
                }
                catch (E1) when (H.Use(x1) != 58)
                {
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                    GC.Collect();
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    try
                    {
                        Pair p7 = H.MakePair(H.Make(41), x1);
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        a0 = H.Make(sum & 63);
                        object x8 = H.Func();
                        sum = sum * 5 + H.Use(x1);
                    }
                    object x9 = H.Make(64);
                    sum = sum * 5 + H.Use(x1);
                }
                return sum;
            }
            else
            {
                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                H.Next();
            }
            GC.WaitForPendingFinalizers();
            x1 = Array.Find(H.Pairs, H.Find).Item1;
            H.Sort();
            object x10 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(H.Make(32), x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(sum & 63);
            x4 = (H.Rnd(2) == 0 ? H.Pass(H.Func()) : Array.Find(H.Pairs, H.Find).Item1);
            H.Next();
            sum = sum * 5 + H.Use(x2);
            if (H.Rnd(3) == 0)
            {
                x4 = a0;
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(2) == 0)
            {
                H.Direct();
                try
                {
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        sum = sum * 5 + H.Use(x1);
                        Array.Sort(H.Two, H.Cmp);
                        H.Sort();
                    }
                    sum = sum * 5 + H.Use(a0);
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(x1, x1);
                            sum = sum * 5 + H.Use(a0);
                            H.Act();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(x1, H.Func());
                            GC.Collect();
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), a0);
                        }
                        H.Direct();
                    }
                    H.Next();
                }
                catch (InvalidOperationException)
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            x1 = H.Make(19);
                        }
                        object x5 = (H.Rnd(2) == 0 ? H.Pass(Array.Find(H.Pairs, H.Find).Item1) : H.Make(sum & 63));
                        GC.WaitForPendingFinalizers();
                    }
                    catch (Exception)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                x1 = H.Make(sum & 63);
                                GC.Collect();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Pass(null));
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            GC.Collect();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                H.Direct();
                                object x6 = H.Pass(x1);
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                                GC.WaitForPendingFinalizers();
                            }
                            catch (E2)
                            {
                                Pair p7 = H.MakePair(H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))), a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(a0, H.Make(59));
                            }
                            H.Direct();
                            object x9 = null;
                            sum = sum * 5 + H.Use(a0);
                        }
                        C6.Touch();
                        sum = sum * 5 + H.Use(a0);
                    }
                    C10.Touch();
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x1);
                    H.Direct();
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                }
                H.Next();
            }
            else
            {
                object x10 = a0;
                object x11 = H.Func();
            }
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
            H.Next();
            x1 = H.Make(73);
            a0 = H.Make(46);
            sum = sum * 5 + H.Use(x1);
            a0 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                try
                {
                    object x5 = H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : x1));
                    a0 = H.Make(34);
                    H.Sort();
                }
                catch (E1)
                {
                    object x6 = H.Make(sum & 63);
                    x6 = x2;
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception) when (H.Use(x3) != 13)
                {
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        object x8 = H.Func();
                        sum = sum * 5 + H.Use(x1);
                        Array.Sort(H.Two, H.Cmp);
                        object x9 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                        try
                        {
                            try
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x3);
                                C14.Touch();
                            }
                            catch (E2)
                            {
                                Pair p10 = H.MakePair(H.Make(89), x8);
                                sum = sum * 5 + H.Use2(H.Pass(x9), H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(2) : H.Make(sum & 63)))));
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x8 : H.Make(sum & 63)), H.Make(56));
                            }
                            object x11 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                            a0 = H.Make(79);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            x8 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(x9, Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use2(H.Make(7), H.Make(45));
                            throw;
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Direct();
                    }
                    object x12 = H.Make(14);
                    sum = sum * 5 + H.Use2(x2, H.Pass(x1));
                    throw;
                }
                H.Next();
            }
            finally
            {
                H.Act();
                H.Act();
                sum = sum * 5 + H.Use2(H.Make(85), H.Make(1));
            }
            GC.Collect();
            x3 = H.Make(57);
            C11.Touch();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(x2, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x2);
            C14.Touch();
            if (H.Rnd(3) == 0)
            {
                x1 = x3;
                sum = sum * 5 + H.Use(x2);
                continue;
            }
            Pair p5 = H.MakePair(H.Make(67), x2);
            try
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        GC.Collect();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use(x2);
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                Pair p7 = H.MakePair(H.Pass(H.Make(sum & 63)), p5.B);
                                sum = sum * 5 + H.Use2(H.Make(31), x3);
                            }
                            continue;
                        }
                        else
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(x2, H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))));
                        }
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            sum = sum * 5 + H.Use(a0);
                            a0 = H.Make(sum & 63);
                            H.Sort();
                            if (H.Rnd(2) == 0)
                            {
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            object x9 = H.Make(24);
                        }
                        sum = sum * 5 + H.Use(x3);
                    }
                    catch (Exception)
                    {
                        H.Direct();
                        object x10 = H.Pass(H.Func());
                        sum = sum * 5 + H.Use2(p5.A, H.Make(47));
                    }
                    Pair p11 = H.MakePair(H.Pass(H.Func()), x2);
                    continue;
                }
                x3 = H.Make(79);
                H.Sort();
            }
            catch (InvalidOperationException)
            {
                Pair p12 = H.MakePair(H.Func(), x3);
                sum = sum * 5 + H.Use(x1);
            }
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(p5.A);
            sum = sum * 5 + H.Use2(x2, H.Make(8));
        }
        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(33)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = a0;
            try
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(30)));
                        a0 = H.Make(28);
                        a0 = H.Make(sum & 63);
                    }
                    try
                    {
                        Pair p5 = H.MakePair(x1, x1);
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException) when (H.Use(x1) != 43)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                a0 = H.Pass(H.Pass(H.Make(sum & 63)));
                H.Next();
                H.Sort();
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use(x1);
            }
            for (int i6 = 0; i6 < 3; i6++)
            {
                for (int i7 = 0; i7 < 3; i7++)
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                    if (H.Rnd(3) == 0)
                    {
                        object x8 = Array.Find(H.Pairs, H.Find).Item1;
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                object x9 = H.Make(87);
                                C0.Touch();
                            }
                            catch (InvalidOperationException)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x1, H.Make(28));
                            }
                            H.Direct();
                            H.Direct();
                            continue;
                        }
                        else
                        {
                            GC.Collect();
                            try
                            {
                                Pair p10 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                                GC.Collect();
                            }
                            catch (Exception)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(78));
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                    }
                    else
                    {
                        Pair p11 = H.MakePair(H.Pass(H.Make(57)), a0);
                        a0 = H.Make(50);
                    }
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(a0);
                    a0 = x1;
                }
                Array.Sort(H.Two, H.Cmp);
                object x12 = H.Make(sum & 63);
            }
            H.Sort();
            sum = sum * 5 + H.Use(a0);
            H.Next();
        }
        sum = sum * 5 + H.Use2(x1, H.Make(6));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = x1;
            sum = sum * 5 + H.Use2(H.Pass(x1), H.Make(sum & 63));
            sum = sum * 5 + H.Use(x1);
            H.Next();
        }
        sum = sum * 5 + H.Use2(a0, null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(83));
            try
            {
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(0)));
                H.Sort();
            }
            catch (InvalidOperationException)
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                }
                catch (E2) when (H.Use(x1) != 58)
                {
                    try
                    {
                        H.Act();
                        try
                        {
                            for (int i3 = 0; i3 < 3; i3++)
                            {
                                H.Sort();
                                Array.Sort(H.Two, H.Cmp);
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            for (int i4 = 0; i4 < 3; i4++)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(88));
                                object x5 = H.Make(18);
                                object x6 = H.Pass(x1);
                                H.Act();
                            }
                            sum = sum * 5 + H.Use2(x1, null);
                            throw;
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use(a0);
                        H.Next();
                    }
                    catch (E1)
                    {
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            try
                            {
                                a0 = H.Pass(x1);
                                H.Direct();
                                object x8 = x1;
                            }
                            catch (InvalidOperationException)
                            {
                                object x9 = H.Make(4);
                                sum = sum * 5 + H.Use2(H.Make(30), H.Make(55));
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            catch (Exception) when (H.Use(a0) != 9)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use(x1);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        x1 = H.Make(37);
                        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(34)));
                    }
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                H.Direct();
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, a0);
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            x1 = H.Make(85);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                try
                {
                    x3 = H.Make(51);
                }
                catch (Exception)
                {
                    try
                    {
                        x3 = H.Make(sum & 63);
                        Pair p5 = H.MakePair(x1, x1);
                    }
                    catch (E1)
                    {
                        try
                        {
                            a0 = H.Func();
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                object x7 = x3;
                                sum = sum * 5 + H.Use(x3);
                            }
                            Pair p8 = H.MakePair(H.Func(), x2);
                        }
                        catch (E1)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Act();
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x9 = H.Func();
                                sum = sum * 5 + H.Use(x3);
                                Pair p10 = H.MakePair(x3, x3);
                            }
                            else
                            {
                                object x11 = a0;
                            }
                            Pair p12 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(null) : H.Make(sum & 63)), x2);
                            GC.Collect();
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? a0 : x3));
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(a0);
                            H.Direct();
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Act();
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(19)), H.Func());
                        throw;
                    }
                    catch (Exception)
                    {
                        Pair p13 = H.MakePair(H.Make(sum & 63), a0);
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(48));
                        sum = sum * 5 + H.Use2(x1, H.Make(4));
                    }
                    H.Act();
                    object x14 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use2(x2, H.Make(66));
            }
            object x15 = x2;
            sum = sum * 5 + H.Use(x15);
            H.Direct();
            object x16 = Array.Find(H.Pairs, H.Find).Item1;
            object x17 = H.Make(79);
            H.Next();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Next();
            GC.Collect();
            H.Direct();
            try
            {
                try
                {
                    try
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            object x3 = Array.Find(H.Pairs, H.Find).Item1;
                            try
                            {
                                object x4 = H.Make(5);
                                sum = sum * 5 + H.Use(x1);
                                object x5 = H.Make(63);
                            }
                            catch (Exception) when (H.Use(x1) != 47)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Make(74)));
                            }
                            object x6 = H.Pass(x1);
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                a0 = H.Pass(H.Func());
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(a0);
                                a0 = H.Func();
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            throw;
                        }
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                H.Act();
                                sum = sum * 5 + H.Use2(H.Make(80), H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                                H.Act();
                            }
                            catch (E2) when (H.Use(x1) != 13)
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Direct();
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                GC.Collect();
                                Pair p8 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? H.Make(79) : H.Make(sum & 63))), x1);
                            }
                            GC.Collect();
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use2(H.Make(19), null);
                    H.Act();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use2(null, H.Make(56));
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                catch (Exception)
                {
                    H.Sort();
                    sum = sum * 5 + H.Use(a0);
                }
                Pair p9 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass(H.Make(sum & 63)))), x1);
                object x10 = a0;
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                H.Sort();
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x1);
            C4.Touch();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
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
                    H.Direct();
                    H.Direct();
                    GC.Collect();
                }
                catch (E2)
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x3);
                                object x6 = H.Pass(H.Make(sum & 63));
                                C8.Touch();
                            }
                            catch (E1)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x2);
                        }
                    }
                    catch (InvalidOperationException)
                    {
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            object x8 = x2;
                            try
                            {
                                x2 = null;
                                sum = sum * 5 + H.Use(x8);
                                H.Act();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(x8, H.Func());
                                sum = sum * 5 + H.Use(x2);
                            }
                            C8.Touch();
                            x3 = null;
                        }
                        GC.Collect();
                        sum = sum * 5 + H.Use(x1);
                    }
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            H.Next();
                            if (H.Rnd(3) == 0)
                            {
                                x2 = H.Make(9);
                                sum = sum * 5 + H.Use(a0);
                                object x9 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1);
                                continue;
                            }
                            H.Direct();
                            H.Direct();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                H.Direct();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x10 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                                throw;
                            }
                            Array.Sort(H.Two, H.Cmp);
                            object x11 = x3;
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Next();
                        Pair p12 = H.MakePair(H.Func(), x2);
                    }
                    else
                    {
                        a0 = H.Pass(H.Make(49));
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(H.Make(9), H.Make(sum & 63));
                    sum = sum * 5 + H.Use(a0);
                }
                a0 = a0;
                sum = sum * 5 + H.Use(a0);
            }
            sum = sum * 5 + H.Use(a0);
            H.Next();
            GC.Collect();
            C13.Touch();
            GC.Collect();
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Make(0));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                x2 = H.Pass(H.Make(sum & 63));
                sum = sum * 5 + H.Use2(H.Pass(a0), H.Make(sum & 63));
            }
            try
            {
                Pair p5 = H.MakePair(H.Make(sum & 63), a0);
                GC.Collect();
            }
            finally
            {
                Pair p6 = H.MakePair(x2, x1);
                try
                {
                    object x7 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(47));
                    try
                    {
                        Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                        try
                        {
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                H.Direct();
                                p6 = H.MakePair(x1, H.Make(sum & 63));
                            }
                            sum = sum * 5 + H.Use2(H.Make(67), H.Make(53));
                            GC.Collect();
                        }
                        catch (InvalidOperationException)
                        {
                            C13.Touch();
                            H.Direct();
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use(p8.B);
                        }
                        GC.Collect();
                        H.Next();
                    }
                    catch (E2)
                    {
                        C14.Touch();
                        GC.Collect();
                        sum = sum * 5 + H.Use2(p6.A, H.Pass(H.Make(51)));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Act();
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use(a0);
                    x2 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(51) : H.Make(42)));
                }
                catch (Exception) when (H.Use(a0) != 39)
                {
                    Pair p10 = H.MakePair(x1, x1);
                    sum = sum * 5 + H.Use2(x2, H.Func());
                }
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            sum = sum * 5 + H.Use(a0);
            GC.WaitForPendingFinalizers();
            a0 = H.Make(28);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                if (H.Rnd(3) == 0)
                {
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            H.Direct();
                            H.Next();
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.Collect();
                        a0 = H.Func();
                        Pair p5 = H.MakePair(H.Make(sum & 63), a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                else
                {
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                try
                {
                    x1 = H.Func();
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            a0 = H.Func();
                        }
                        finally
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(H.Make(89), H.Make(81));
                        sum = sum * 5 + H.Use(a0);
                        break;
                    }
                    H.Act();
                }
                finally
                {
                    if (H.Rnd(2) == 0)
                    {
                        object x6 = H.Make(sum & 63);
                        try
                        {
                            a0 = H.Make(19);
                            sum = sum * 5 + H.Use2(x6, H.Make(sum & 63));
                        }
                        catch (InvalidOperationException)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                    }
                    Pair p7 = H.MakePair(H.Make(83), a0);
                    sum = sum * 5 + H.Use2(a0, a0);
                }
                C7.Touch();
                object x8 = H.Make(94);
                object x9 = H.Make(sum & 63);
            }
            x1 = H.Pass(H.Make(27));
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(H.Func(), Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    object x4 = H.Make(47);
                    a0 = H.Make(28);
                }
                x1 = H.Pass(H.Make(28));
            }
            else
            {
                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
            }
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(69));
            Pair p5 = H.MakePair(null, a0);
            for (int i6 = 0; i6 < 3; i6++)
            {
                Array.Sort(H.Two, H.Cmp);
                if (H.Rnd(3) == 0)
                {
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        p5 = H.MakePair(a0, H.Make(76));
                        p5 = H.MakePair(a0, H.Make(2));
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.WaitForPendingFinalizers();
                    return sum;
                }
            }
            sum = sum * 5 + H.Use(p5.B);
            p5 = H.MakePair(x1, H.Func());
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(H.Make(59), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                break;
                            }
                            sum = sum * 5 + H.Use(x1);
                            GC.Collect();
                        }
                        catch (Exception) when (H.Use(x3) != 53)
                        {
                            x3 = H.Make(89);
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception) when (H.Use(x1) != 20)
                        {
                            x3 = H.Pass(H.Make(48));
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            sum = sum * 5 + H.Use(x3);
                            try
                            {
                                H.Act();
                                x3 = H.Func();
                                H.Next();
                            }
                            catch (Exception)
                            {
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use(a0);
                            H.Next();
                        }
                        finally
                        {
                            Pair p7 = H.MakePair(H.Pass(H.Make(31)), x2);
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    H.Next();
                }
                catch (E2)
                {
                    x1 = H.Make(sum & 63);
                    object x8 = H.Func();
                    sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                    throw;
                }
                H.Act();
                object x9 = H.Make(sum & 63);
            }
            object x10 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(a0);
            x10 = Array.Find(H.Pairs, H.Find).Item1;
            C10.Touch();
            x1 = H.Make(92);
        }
        sum = sum * 5 + H.Use2(null, x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                try
                {
                    object x5 = H.Make(45);
                    H.Next();
                }
                catch (E2)
                {
                    if (H.Rnd(2) == 0)
                    {
                        object x6 = H.Func();
                        x6 = H.Make(89);
                        break;
                    }
                    object x7 = (H.Rnd(2) == 0 ? a0 : H.Make(54));
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    object x8 = H.Make(66);
                    H.Next();
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                }
                H.Next();
                x2 = H.Func();
                Pair p9 = H.MakePair(H.Make(92), x2);
                GC.Collect();
                H.Act();
            }
            for (int i10 = 0; i10 < 2; i10++)
            {
                try
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(99));
                    C6.Touch();
                }
                finally
                {
                    if (H.Rnd(3) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            H.Next();
                        }
                    }
                    sum = sum * 5 + H.Use2(a0, x2);
                }
                GC.WaitForPendingFinalizers();
                x1 = H.Func();
                sum = sum * 5 + H.Use(a0);
                x1 = H.Make(sum & 63);
                object x11 = H.Make(93);
            }
            H.Direct();
            Array.Sort(H.Two, H.Cmp);
            object x12 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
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
                    if (H.Rnd(2) == 0)
                    {
                        H.Act();
                        try
                        {
                            H.Sort();
                            try
                            {
                                H.Direct();
                            }
                            finally
                            {
                                x2 = H.Func();
                                H.Act();
                                sum = sum * 5 + H.Use2(H.Make(74), H.Make(24));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E1)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(97) : H.Func()) : H.Func()));
                            throw;
                        }
                        GC.WaitForPendingFinalizers();
                        x1 = H.Make(sum & 63);
                    }
                }
                else
                {
                    GC.Collect();
                    object x5 = a0;
                }
            }
            catch (E2)
            {
                H.Direct();
                Pair p6 = H.MakePair(x2, a0);
                sum = sum * 5 + H.Use2(H.Make(70), H.Make(43));
            }
            catch (Exception)
            {
                for (int i7 = 0; i7 < 3; i7++)
                {
                    GC.Collect();
                    x1 = Array.Find(H.Pairs, H.Find).Item1;
                    if (H.Rnd(2) == 0)
                    {
                        C5.Touch();
                    }
                    Pair p8 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                }
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            H.Direct();
            sum = sum * 5 + H.Use(x2);
            object x9 = H.Make(sum & 63);
            x2 = H.Make(66);
            x9 = H.Func();
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            x2 = H.Func();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(18));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                object x3 = H.Make(sum & 63);
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(x3);
                    x3 = Array.Find(H.Pairs, H.Find).Item1;
                    x1 = H.Make(69);
                }
                else
                {
                    sum = sum * 5 + H.Use(a0);
                    a0 = H.Make(sum & 63);
                }
                H.Sort();
            }
            for (int i4 = 0; i4 < 2; i4++)
            {
                sum = sum * 5 + H.Use(x1);
                Array.Sort(H.Two, H.Cmp);
                GC.Collect();
                if (H.Rnd(2) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            object x5 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Pass(H.Make(1))));
                            Array.Sort(H.Two, H.Cmp);
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception) when (H.Use(a0) != 47)
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            a0 = H.Pass(H.Pass(H.Make(81)));
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        C5.Touch();
                        return sum;
                    }
                    else
                    {
                        sum = sum * 5 + H.Use2(H.Make(60), H.Make(45));
                    }
                    break;
                }
                else
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(48) : x1));
                }
            }
            sum = sum * 5 + H.Use2(x1, x1);
            GC.WaitForPendingFinalizers();
            a0 = H.Make(47);
            sum = sum * 5 + H.Use(a0);
            Pair p7 = H.MakePair(H.Make(sum & 63), x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                try
                {
                    object x4 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception) when (H.Use(a0) != 23)
                {
                    object x5 = Array.Find(H.Pairs, H.Find).Item1;
                    try
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                            }
                            catch (Exception) when (H.Use(x2) != 50)
                            {
                                H.Direct();
                                object x6 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x2, H.Pass(H.Pass(H.Func())));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            object x7 = H.Make(57);
                        }
                        catch (E1)
                        {
                            H.Direct();
                            x1 = (H.Rnd(2) == 0 ? H.Func() : H.Func());
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            H.Act();
                            if (H.Rnd(3) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x8 = null;
                                sum = sum * 5 + H.Use(x2);
                            }
                            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                            throw;
                        }
                        Array.Sort(H.Two, H.Cmp);
                        object x9 = H.Func();
                    }
                    catch (E1)
                    {
                        try
                        {
                            object x10 = H.Pass(H.Make(57));
                            H.Act();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2) when (H.Use(x5) != 56)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                x2 = H.Pass(null);
                                object x11 = H.Make(87);
                                a0 = H.Pass(a0);
                            }
                            finally
                            {
                                a0 = x2;
                                x5 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x5);
                            }
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            throw;
                        }
                        H.Act();
                        H.Direct();
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        x1 = H.Func();
                        sum = sum * 5 + H.Use(x1);
                    }
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                H.Sort();
                x1 = Array.Find(H.Pairs, H.Find).Item1;
                H.Direct();
            }
            catch (Exception)
            {
                Array.Sort(H.Two, H.Cmp);
                x2 = H.Pass(H.Pass(H.Pass(H.Make(71))));
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            H.Act();
            C6.Touch();
            sum = sum * 5 + H.Use(x1);
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(48));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            sum = sum * 5 + H.Use2(a0, H.Func());
            H.Sort();
            object x4 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
            try
            {
                a0 = H.Make(sum & 63);
                H.Act();
            }
            catch (InvalidOperationException)
            {
                if (H.Rnd(2) == 0)
                {
                    H.Direct();
                    continue;
                }
                for (int i5 = 0; i5 < 3; i5++)
                {
                    try
                    {
                        H.Next();
                        GC.WaitForPendingFinalizers();
                    }
                    catch (InvalidOperationException) when (H.Use(x2) != 21)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x2);
                        }
                        try
                        {
                            object x6 = a0;
                            x4 = H.Pass(H.Pass(H.Make(sum & 63)));
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            Pair p7 = H.MakePair(H.Make(27), x4);
                            object x8 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x1, H.Func());
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use2(H.Make(7), (H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? H.Pass(H.Make(78)) : H.Make(51))));
                    C12.Touch();
                }
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            catch (Exception) when (H.Use(x1) != 44)
            {
                sum = sum * 5 + H.Use2(x4, Array.Find(H.Pairs, H.Find).Item1);
                H.Next();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(52));
            }
            H.Next();
            object x9 = H.Func();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                sum = sum * 5 + H.Use(a0);
                x2 = Array.Find(H.Pairs, H.Find).Item1;
                Pair p4 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63))), x1);
            }
            catch (E2)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
            }
            object x5 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(93));
            sum = sum * 5 + H.Use2(a0, H.Make(91));
            if (H.Rnd(3) == 0)
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x6 = H.Make(19);
                                H.Next();
                                H.Direct();
                                break;
                            }
                            Pair p7 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                            C8.Touch();
                        }
                        catch (E1)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Direct();
                            }
                            catch (E1)
                            {
                                object x8 = H.Make(59);
                                sum = sum * 5 + H.Use(x5);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(H.Func(), x2);
                                sum = sum * 5 + H.Use(x5);
                                sum = sum * 5 + H.Use2(H.Make(74), Array.Find(H.Pairs, H.Find).Item1);
                                throw;
                            }
                            sum = sum * 5 + H.Use2(x2, H.Make(9));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        for (int i9 = 0; i9 < 2; i9++)
                        {
                            try
                            {
                                x5 = H.Make(sum & 63);
                                object x10 = H.Make(74);
                                C9.Touch();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Sort();
                            for (int i11 = 0; i11 < 2; i11++)
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Direct();
                                x2 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? x2 : H.Pass(H.Make(69))) : H.Make(sum & 63));
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Act();
                            C3.Touch();
                        }
                        GC.Collect();
                    }
                    else
                    {
                        a0 = H.Make(sum & 63);
                        object x12 = x2;
                    }
                    x5 = H.Pass(H.Make(56));
                    Pair p13 = H.MakePair(H.Make(sum & 63), x5);
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x5);
                    sum = sum * 5 + H.Use(x5);
                }
                catch (Exception)
                {
                    object x14 = H.Make(71);
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x5);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Direct();
                C6.Touch();
                continue;
            }
            object x15 = H.Func();
            Pair p16 = H.MakePair(H.Make(sum & 63), a0);
        }
        sum = sum * 5 + H.Use2(a0, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F36(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                GC.Collect();
                object x5 = a0;
                sum = sum * 5 + H.Use(a0);
                continue;
            }
            object x6 = x3;
            Pair p7 = H.MakePair(x1, x1);
            Pair p8 = H.MakePair(H.Make(sum & 63), x1);
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Make(59));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = H.Make(91);
            x1 = H.Make(sum & 63);
            try
            {
                sum = sum * 5 + H.Use(a0);
                Pair p3 = H.MakePair(H.Make(72), x1);
            }
            finally
            {
                if (H.Rnd(2) == 0)
                {
                    GC.Collect();
                    GC.Collect();
                }
                object x4 = a0;
                sum = sum * 5 + H.Use(a0);
            }
            GC.WaitForPendingFinalizers();
            x1 = x1;
            try
            {
                C9.Touch();
                H.Next();
            }
            finally
            {
                a0 = H.Func();
                sum = sum * 5 + H.Use2(a0, null);
            }
            Array.Sort(H.Two, H.Cmp);
            try
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x1);
                }
            }
            finally
            {
                x1 = H.Pass(H.Make(sum & 63));
                object x5 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Func()));
            }
            GC.Collect();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(4));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            x2 = H.Pass(H.Make(sum & 63));
            sum = sum * 5 + H.Use2(x2, x2);
            H.Direct();
            sum = sum * 5 + H.Use(a0);
            x1 = H.Make(8);
            H.Next();
            try
            {
                H.Direct();
                a0 = H.Make(81);
                H.Next();
            }
            catch (InvalidOperationException)
            {
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
        }
        sum = sum * 5 + H.Use2(x2, null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x2);
            object x4 = H.Make(6);
            object x5 = H.Make(67);
            try
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    object x7 = H.Make(23);
                    object x8 = H.Pass(H.Func());
                    H.Direct();
                    for (int i9 = 0; i9 < 2; i9++)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(x1, H.Func());
                            try
                            {
                                H.Act();
                                H.Next();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x5);
                                throw;
                            }
                            catch (Exception) when (H.Use(x7) != 52)
                            {
                                a0 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x7);
                            }
                            H.Direct();
                        }
                        catch (Exception)
                        {
                            object x10 = H.Pass(H.Func());
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        sum = sum * 5 + H.Use(x4);
                    }
                }
                object x11 = H.Make(sum & 63);
                x11 = x11;
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
            }
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Pass(H.Make(71));
            GC.Collect();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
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
                        sum = sum * 5 + H.Use2(a0, H.Make(18));
                        sum = sum * 5 + H.Use(x3);
                        x2 = H.Pass(H.Make(77));
                        H.Sort();
                    }
                    finally
                    {
                        object x5 = H.Pass(H.Make(23));
                        sum = sum * 5 + H.Use2(H.Make(20), Array.Find(H.Pairs, H.Find).Item1);
                    }
                    GC.WaitForPendingFinalizers();
                    C2.Touch();
                }
                catch (E2)
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use(x3);
                }
                catch (Exception)
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x3);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        Pair p6 = H.MakePair(x2, x3);
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(H.Make(8), H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use(x2);
                }
                H.Direct();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2)
            {
                if (H.Rnd(2) == 0)
                {
                    if (H.Rnd(3) == 0)
                    {
                        object x7 = H.Func();
                        continue;
                    }
                    Pair p8 = H.MakePair(H.Pass(a0), a0);
                    continue;
                }
                else
                {
                    GC.WaitForPendingFinalizers();
                }
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(x3, H.Pass(null));
                object x9 = H.Make(83);
                sum = sum * 5 + H.Use(a0);
            }
            H.Direct();
            sum = sum * 5 + H.Use(x2);
            x2 = x2;
            if (H.Rnd(2) == 0)
            {
                x1 = H.Make(sum & 63);
                x2 = H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(64) : H.Make(12))));
                GC.Collect();
            }
            sum = sum * 5 + H.Use2(H.Func(), H.Make(70));
            GC.WaitForPendingFinalizers();
            C0.Touch();
        }
        sum = sum * 5 + H.Use2(H.Make(69), H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        C9.Touch();
                        C5.Touch();
                    }
                    finally
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                            H.Sort();
                        }
                        catch (E1)
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                                C0.Touch();
                                x1 = H.Make(54);
                                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                                object x6 = H.Pass((H.Rnd(2) == 0 ? x1 : x1));
                            }
                            sum = sum * 5 + H.Use2(H.Make(96), H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Sort();
                        sum = sum * 5 + H.Use2(x2, null);
                    }
                    C0.Touch();
                }
            }
            catch (InvalidOperationException)
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(x3);
                    x2 = a0;
                }
                try
                {
                    object x7 = H.Make(sum & 63);
                    try
                    {
                        x7 = H.Make(10);
                        C2.Touch();
                    }
                    finally
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            else
                            {
                                H.Next();
                            }
                            H.Next();
                        }
                        catch (Exception)
                        {
                            a0 = a0;
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.Collect();
                        sum = sum * 5 + H.Use2(x7, H.Make(sum & 63));
                    }
                    C12.Touch();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2)
                {
                    x1 = H.Func();
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x3);
                    H.Sort();
                    sum = sum * 5 + H.Use(x3);
                }
                H.Next();
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception)
            {
                C2.Touch();
                sum = sum * 5 + H.Use(x3);
            }
            H.Next();
            a0 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            object x4 = x2;
            sum = sum * 5 + H.Use(x4);
            sum = sum * 5 + H.Use(a0);
            H.Next();
            Pair p5 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Sort();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(a0);
            Pair p5 = H.MakePair(H.Make(71), x1);
            x3 = H.Make(31);
        }
        sum = sum * 5 + H.Use2(a0, H.Pass(x1));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                sum = sum * 5 + H.Use(a0);
                for (int i5 = 0; i5 < 2; i5++)
                {
                    Pair p6 = H.MakePair(x3, x3);
                    C8.Touch();
                    C9.Touch();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), x3);
                }
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        H.Sort();
                        x3 = Array.Find(H.Pairs, H.Find).Item1;
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                            if (H.Rnd(2) == 0)
                            {
                                H.Act();
                                object x7 = a0;
                                break;
                            }
                            sum = sum * 5 + H.Use2(x3, H.Func());
                        }
                        catch (InvalidOperationException) when (H.Use(a0) != 12)
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x2);
                            }
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use2(H.Make(96), H.Make(35));
                        }
                        catch (Exception)
                        {
                            try
                            {
                                H.Next();
                                GC.Collect();
                            }
                            finally
                            {
                                x2 = H.Make(42);
                                Pair p9 = H.MakePair(H.Pass(H.Make(sum & 63)), x3);
                                sum = sum * 5 + H.Use(x3);
                            }
                            sum = sum * 5 + H.Use(x3);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        break;
                    }
                    GC.Collect();
                }
                finally
                {
                    for (int i10 = 0; i10 < 2; i10++)
                    {
                        object x11 = H.Func();
                        try
                        {
                            Pair p12 = H.MakePair(x2, a0);
                            GC.Collect();
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(x11);
                        }
                        H.Direct();
                        H.Sort();
                        C8.Touch();
                        sum = sum * 5 + H.Use(x3);
                    }
                    x2 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(89));
                }
                H.Next();
                H.Next();
            }
            finally
            {
                H.Sort();
                x2 = a0;
                sum = sum * 5 + H.Use2(H.Pass(H.Make(88)), H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(3)) : H.Pass(H.Make(2)))));
            }
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use2(x2, H.Pass(H.Pass(H.Make(sum & 63))));
            H.Act();
        }
        sum = sum * 5 + H.Use2(x2, H.Pass(x1));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Sort();
            object x5 = H.Make(75);
            H.Next();
            object x6 = H.Make(38);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            C8.Touch();
            if (H.Rnd(2) == 0)
            {
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
                break;
            }
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    x1 = a0;
                    H.Sort();
                    continue;
                }
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    H.Direct();
                }
                catch (Exception)
                {
                    if (H.Rnd(3) == 0)
                    {
                        a0 = H.Pass(H.Make(53));
                        a0 = x1;
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(a0, a0);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    GC.WaitForPendingFinalizers();
                }
                finally
                {
                    try
                    {
                        object x3 = x1;
                        H.Next();
                    }
                    finally
                    {
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use2(H.Make(79), H.Pass(H.Pass(H.Make(1))));
                        }
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x1 : a0), x1);
                    }
                    GC.WaitForPendingFinalizers();
                    object x4 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use(a0);
                }
                H.Sort();
            }
            sum = sum * 5 + H.Use(x1);
            object x5 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                try
                {
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        object x5 = Array.Find(H.Pairs, H.Find).Item1;
                        C10.Touch();
                        object x6 = H.Pass(H.Make(sum & 63));
                        H.Next();
                    }
                    C9.Touch();
                    H.Direct();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x2);
                }
                GC.Collect();
                for (int i7 = 0; i7 < 3; i7++)
                {
                    H.Direct();
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        x1 = H.Pass(H.Make(sum & 63));
                        try
                        {
                            Pair p9 = H.MakePair(x1, x2);
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                x2 = H.Make(sum & 63);
                                H.Act();
                            }
                            catch (InvalidOperationException)
                            {
                                x2 = H.Pass(H.Pass(a0));
                                sum = sum * 5 + H.Use2(x1, x2);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Direct();
                            H.Direct();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            Pair p10 = H.MakePair(H.Make(98), a0);
                            sum = sum * 5 + H.Use(x1);
                        }
                    }
                }
                for (int i11 = 0; i11 < 3; i11++)
                {
                    object x12 = H.Make(69);
                    try
                    {
                        C10.Touch();
                    }
                    catch (InvalidOperationException) when (H.Use(a0) != 2)
                    {
                        Pair p13 = H.MakePair(x12, x12);
                        sum = sum * 5 + H.Use2(x12, H.Make(78));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Next();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(86)));
                }
            }
            catch (E2)
            {
                H.Direct();
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception) when (H.Use(a0) != 40)
            {
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                object x14 = H.Pass(H.Make(sum & 63));
                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? H.Make(sum & 63) : x1)));
            }
            GC.Collect();
            a0 = a0;
            sum = sum * 5 + H.Use(x1);
            a0 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func());
            sum = sum * 5 + H.Use(a0);
            x1 = x3;
            x1 = H.Make(97);
        }
        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(H.Make(71), a0);
            GC.Collect();
            object x6 = H.Make(64);
            try
            {
                sum = sum * 5 + H.Use2(x3, H.Make(3));
            }
            catch (E2) when (H.Use(x6) != 32)
            {
                Array.Sort(H.Two, H.Cmp);
                x6 = H.Pass(H.Func());
                sum = sum * 5 + H.Use2(x6, H.Make(sum & 63));
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x6);
                sum = sum * 5 + H.Use(x6);
            }
            H.Next();
            object x7 = H.Pass(H.Pass(H.Make(sum & 63)));
            try
            {
                if (H.Rnd(3) == 0)
                {
                    H.Act();
                    GC.WaitForPendingFinalizers();
                    continue;
                }
                try
                {
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), x7);
                    try
                    {
                        x6 = H.Make(33);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception) when (H.Use(x6) != 51)
                    {
                        GC.Collect();
                        try
                        {
                            GC.WaitForPendingFinalizers();
                            Pair p8 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)), a0);
                            a0 = H.Make(sum & 63);
                            GC.Collect();
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(x6);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        catch (Exception)
                        {
                            object x9 = H.Make(sum & 63);
                            H.Direct();
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.Collect();
                        sum = sum * 5 + H.Use(x7);
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        H.Sort();
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Func()));
                    }
                    H.Sort();
                    p5 = H.MakePair(x1, H.Func());
                }
                catch (E1)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x7);
                    object x10 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use(x2);
                    throw;
                }
                GC.Collect();
                sum = sum * 5 + H.Use2(p5.A, H.Make(sum & 63));
                H.Sort();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Make(32));
                x1 = null;
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(96)));
            }
            catch (Exception)
            {
                x2 = H.Make(44);
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            H.Act();
            Pair p11 = H.MakePair(H.Make(sum & 63), x7);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Make(sum & 63);
            try
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    try
                    {
                        Pair p5 = H.MakePair(H.Pass(H.Pass(H.Make(sum & 63))), x1);
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x7 = H.Make(sum & 63);
                                Pair p8 = H.MakePair(p5.A, a0);
                                object x9 = H.Make(10);
                            }
                            try
                            {
                                H.Next();
                            }
                            finally
                            {
                                object x10 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                sum = sum * 5 + H.Use(a0);
                            }
                            try
                            {
                                H.Next();
                            }
                            catch (E1)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(p5.A);
                                sum = sum * 5 + H.Use(x3);
                            }
                            sum = sum * 5 + H.Use(x1);
                            if (H.Rnd(2) == 0)
                            {
                                x3 = H.Func();
                                object x11 = H.Make(56);
                                return sum;
                            }
                            else
                            {
                                x3 = H.Make(56);
                                H.Sort();
                            }
                        }
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        x1 = a0;
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Next();
                    GC.Collect();
                    object x12 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x12);
                }
                sum = sum * 5 + H.Use(a0);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException) when (H.Use(x1) != 38)
            {
                Pair p13 = H.MakePair(H.Func(), x3);
                sum = sum * 5 + H.Use(x3);
                throw;
            }
            Array.Sort(H.Two, H.Cmp);
            C9.Touch();
            sum = sum * 5 + H.Use2(a0, H.Make(60));
            H.Sort();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                sum = sum * 5 + H.Use2(x1, H.Make(55));
                a0 = H.Func();
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Direct();
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? a0 : a0), x1);
                            }
                            catch (Exception) when (H.Use(x1) != 44)
                            {
                                sum = sum * 5 + H.Use2(H.Func(), null);
                                object x4 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(20), H.Func());
                            }
                            catch (Exception)
                            {
                                H.Next();
                                H.Direct();
                                sum = sum * 5 + H.Use(x2);
                            }
                        }
                        H.Next();
                    }
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(x2, H.Pass(H.Pass(H.Pass(H.Make(4)))));
                            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        }
                        catch (InvalidOperationException) when (H.Use(a0) != 39)
                        {
                            try
                            {
                                H.Act();
                                Pair p6 = H.MakePair(H.Make(15), a0);
                                H.Act();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                sum = sum * 5 + H.Use(x2);
                                object x8 = H.Make(12);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.WaitForPendingFinalizers();
                        if (H.Rnd(2) == 0)
                        {
                            H.Next();
                            object x9 = H.Make(51);
                            object x10 = H.Make(51);
                        }
                        else
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x11 = Array.Find(H.Pairs, H.Find).Item1;
                                object x12 = (H.Rnd(2) == 0 ? H.Make(27) : H.Pass(H.Make(33)));
                                H.Direct();
                            }
                            object x13 = H.Pass(a0);
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(a0);
                    x2 = a0;
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
                H.Act();
            }
            catch (InvalidOperationException) when (H.Use(a0) != 46)
            {
                H.Direct();
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            catch (Exception) when (H.Use(x2) != 9)
            {
                Array.Sort(H.Two, H.Cmp);
                x1 = H.Pass(H.Pass(H.Make(sum & 63)));
                sum = sum * 5 + H.Use(x2);
            }
            H.Direct();
            H.Direct();
            object x14 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x14);
            x2 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                try
                {
                    sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                    object x5 = H.Make(73);
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    try
                    {
                        Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                        Pair p7 = H.MakePair(p6.B, x3);
                        try
                        {
                            p6 = H.MakePair(x3, H.Make(20));
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x3);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(87));
                            throw;
                        }
                        H.Next();
                    }
                    catch (E1) when (H.Use(x1) != 24)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        object x8 = H.Make(16);
                        for (int i9 = 0; i9 < 3; i9++)
                        {
                            Pair p10 = H.MakePair(H.Make(sum & 63), x1);
                            H.Next();
                            try
                            {
                                x3 = x3;
                                H.Sort();
                            }
                            catch (InvalidOperationException) when (H.Use(x2) != 2)
                            {
                                object x11 = H.Make(2);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(12));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x8);
                                object x12 = (H.Rnd(2) == 0 ? H.Make(24) : H.Func());
                                sum = sum * 5 + H.Use2(H.Make(76), a0);
                            }
                            H.Sort();
                            object x13 = H.Make(54);
                            object x14 = H.Make(sum & 63);
                        }
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    H.Direct();
                    x1 = H.Func();
                    sum = sum * 5 + H.Use2(H.Make(18), H.Pass(H.Make(sum & 63)));
                }
                H.Next();
                sum = sum * 5 + H.Use(x2);
                H.Next();
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x3);
            }
            H.Act();
            sum = sum * 5 + H.Use(x1);
            object x15 = H.Make(sum & 63);
            a0 = H.Func();
            H.Next();
            sum = sum * 5 + H.Use(x15);
            H.Act();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                object x5 = x1;
                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(57) : H.Make(sum & 63)));
            }
            try
            {
                try
                {
                    Pair p6 = H.MakePair(H.Make(58), x1);
                    C0.Touch();
                    H.Direct();
                }
                finally
                {
                    x2 = H.Make(47);
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                                C8.Touch();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x2);
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(a0);
                                H.Direct();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Act();
                                sum = sum * 5 + H.Use(x1);
                            }
                            C0.Touch();
                            sum = sum * 5 + H.Use(x1);
                        }
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (E1)
                            {
                                x2 = H.Make(sum & 63);
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                x2 = H.Make(69);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Direct();
                            object x9 = H.Make(sum & 63);
                            H.Act();
                        }
                        catch (InvalidOperationException)
                        {
                            x2 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Func());
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(x2, H.Make(7));
                            sum = sum * 5 + H.Use2(x2, H.Func());
                            sum = sum * 5 + H.Use(a0);
                        }
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(H.Make(23), (H.Rnd(2) == 0 ? H.Make(7) : H.Make(91)));
                    }
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, (H.Rnd(2) == 0 ? H.Pass(H.Make(37)) : H.Pass(H.Make(sum & 63))));
                }
                GC.Collect();
                C1.Touch();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use2(x2, H.Make(99));
                sum = sum * 5 + H.Use(x2);
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x2);
            H.Next();
            GC.WaitForPendingFinalizers();
            GC.WaitForPendingFinalizers();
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
                sum = sum * 5 + H.Use2(a0, H.Pass(x2));
                object x4 = Array.Find(H.Pairs, H.Find).Item1;
                H.Next();
            }
            finally
            {
                C11.Touch();
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            if (H.Rnd(3) == 0)
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    if (H.Rnd(3) == 0)
                    {
                        object x6 = H.Make(13);
                        x1 = x1;
                    }
                    GC.WaitForPendingFinalizers();
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Func());
                        GC.Collect();
                        try
                        {
                            try
                            {
                                object x8 = a0;
                                H.Direct();
                                H.Next();
                            }
                            finally
                            {
                                object x9 = H.Make(77);
                                Pair p10 = H.MakePair(H.Make(sum & 63), a0);
                                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            if (H.Rnd(2) == 0)
                            {
                                object x11 = H.Make(56);
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            object x12 = a0;
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        }
                        catch (Exception) when (H.Use(x2) != 33)
                        {
                            a0 = H.Make(86);
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Act();
                                x2 = a0;
                                object x13 = H.Make(36);
                            }
                            try
                            {
                                a0 = H.Func();
                                Pair p14 = H.MakePair(H.Func(), a0);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception) when (H.Use(x1) != 52)
                            {
                                GC.WaitForPendingFinalizers();
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            C6.Touch();
                        }
                        catch (E2) when (H.Use(a0) != 24)
                        {
                            object x15 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            C13.Touch();
                            sum = sum * 5 + H.Use(x2);
                        }
                    }
                    H.Next();
                    sum = sum * 5 + H.Use2(x2, H.Make(57));
                }
            }
            H.Next();
            C9.Touch();
            Array.Sort(H.Two, H.Cmp);
            x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                Array.Sort(H.Two, H.Cmp);
                try
                {
                    object x4 = H.Make(53);
                    object x5 = Array.Find(H.Pairs, H.Find).Item1;
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    if (H.Rnd(3) == 0)
                    {
                        H.Direct();
                    }
                    else
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception) when (H.Use(a0) != 40)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception) when (H.Use(x1) != 15)
                        {
                            H.Act();
                            H.Next();
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        GC.Collect();
                        a0 = a0;
                    }
                    object x6 = H.Func();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(12));
                }
                H.Sort();
                for (int i7 = 0; i7 < 3; i7++)
                {
                    sum = sum * 5 + H.Use(x1);
                    object x8 = a0;
                    sum = sum * 5 + H.Use(x8);
                }
                for (int i9 = 0; i9 < 2; i9++)
                {
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                    Array.Sort(H.Two, H.Cmp);
                }
                H.Act();
            }
            try
            {
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        GC.Collect();
                        if (H.Rnd(3) == 0)
                        {
                            x1 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                            for (int i10 = 0; i10 < 3; i10++)
                            {
                                x1 = null;
                                Pair p11 = H.MakePair(H.Make(30), a0);
                                a0 = Array.Find(H.Pairs, H.Find).Item1;
                                p11 = H.MakePair(a0, x1);
                                object x12 = H.Func();
                            }
                        }
                        object x13 = H.Pass(H.Pass(H.Pass(H.Make(31))));
                    }
                    catch (E2) when (H.Use(a0) != 45)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        x1 = a0;
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    H.Sort();
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(x1, H.Func());
                }
                else
                {
                    sum = sum * 5 + H.Use(a0);
                }
                x1 = Array.Find(H.Pairs, H.Find).Item1;
                H.Next();
            }
            finally
            {
                object x14 = H.Make(82);
                a0 = (H.Rnd(2) == 0 ? H.Make(38) : H.Make(sum & 63));
                sum = sum * 5 + H.Use(a0);
            }
            C2.Touch();
            object x15 = H.Pass(H.Pass(H.Make(53)));
            sum = sum * 5 + H.Use2(x1, x15);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x2 = H.Pass(H.Pass(H.Pass(H.Make(55))));
            Pair p4 = H.MakePair(H.Pass(H.Make(sum & 63)), x2);
            for (int i5 = 0; i5 < 2; i5++)
            {
                x1 = H.Make(90);
                sum = sum * 5 + H.Use(x1);
                object x6 = H.Pass(H.Make(sum & 63));
            }
            H.Next();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    a0 = H.Func();
                    sum = sum * 5 + H.Use2(a0, a0);
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                }
                try
                {
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Pass(H.Make(sum & 63))));
                        Pair p5 = H.MakePair(H.Func(), a0);
                    }
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x1);
                        return sum;
                    }
                    H.Next();
                }
                catch (E1)
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception) when (H.Use(a0) != 57)
                {
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            H.Sort();
                            H.Direct();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                H.Next();
                                object x6 = H.Make(49);
                                Pair p7 = H.MakePair(x6, x6);
                                H.Direct();
                            }
                            catch (E1) when (H.Use(x1) != 52)
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use2(a0, H.Make(83));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(a0, x1);
                                H.Sort();
                                sum = sum * 5 + H.Use2(x1, H.Func());
                                throw;
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                        object x9 = H.Make(sum & 63);
                        H.Direct();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                }
                C4.Touch();
                H.Next();
            }
            catch (Exception) when (H.Use(a0) != 12)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
            }
            Array.Sort(H.Two, H.Cmp);
            x1 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(null, H.Func());
            sum = sum * 5 + H.Use2(x1, H.Func());
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(a0);
            try
            {
                GC.Collect();
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                    H.Next();
                    try
                    {
                        Pair p3 = H.MakePair(H.Make(1), a0);
                        H.Direct();
                    }
                    catch (Exception)
                    {
                        try
                        {
                            object x4 = H.Pass(null);
                            try
                            {
                                object x5 = H.Make(51);
                                H.Direct();
                            }
                            catch (E2)
                            {
                                object x6 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x4);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2) when (H.Use(x1) != 28)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x7 = H.Make(sum & 63);
                                x7 = H.Make(sum & 63);
                                H.Direct();
                            }
                            catch (InvalidOperationException)
                            {
                                x1 = x1;
                                object x8 = H.Func();
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(32)) : H.Make(sum & 63)), H.Make(sum & 63));
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                        try
                        {
                            try
                            {
                                Pair p9 = H.MakePair(a0, x1);
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Act();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                a0 = (H.Rnd(2) == 0 ? x1 : H.Make(sum & 63));
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(30)) : a0), H.Make(sum & 63));
                            }
                            C8.Touch();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(x1);
                            object x10 = H.Pass(H.Func());
                            sum = sum * 5 + H.Use(a0);
                        }
                        C2.Touch();
                        sum = sum * 5 + H.Use(x1);
                    }
                }
                else
                {
                    H.Next();
                    C12.Touch();
                }
                H.Sort();
            }
            finally
            {
                sum = sum * 5 + H.Use2(a0, x1);
                sum = sum * 5 + H.Use2(null, H.Make(5));
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(72)));
            x1 = a0;
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(x1, a0);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        try
                        {
                            H.Direct();
                            x1 = H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(44)));
                        }
                        finally
                        {
                            for (int i3 = 0; i3 < 2; i3++)
                            {
                                C2.Touch();
                                a0 = null;
                                x1 = H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                C1.Touch();
                                H.Sort();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                Pair p4 = H.MakePair(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.Collect();
                            x1 = H.Make(sum & 63);
                            object x5 = H.Make(sum & 63);
                        }
                        try
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                object x7 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            object x8 = (H.Rnd(2) == 0 ? H.Pass(Array.Find(H.Pairs, H.Find).Item1) : H.Make(51));
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x8);
                                break;
                            }
                            else
                            {
                                x8 = H.Make(sum & 63);
                                x1 = x1;
                            }
                            H.Direct();
                        }
                        finally
                        {
                            object x9 = H.Pass(H.Make(47));
                            H.Act();
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    catch (E2)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        x1 = H.Make(83);
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(71));
                    }
                }
                H.Direct();
            }
            else
            {
                Pair p10 = H.MakePair(H.Make(30), x1);
            }
            sum = sum * 5 + H.Use(a0);
            H.Act();
            sum = sum * 5 + H.Use(x1);
            H.Next();
            object x11 = H.Pass(H.Pass(H.Pass(H.Make(58))));
            object x12 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(a0, x1);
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
