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
            for (int i5 = 0; i5 < 3; i5++)
            {
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use2(H.Make(40), H.Func());
                sum = sum * 5 + H.Use2(x1, x1);
                object x6 = H.Make(76);
            }
            object x7 = H.Make(48);
            H.Sort();
            try
            {
                if (H.Rnd(2) == 0)
                {
                    GC.Collect();
                    a0 = H.Pass(x2);
                    H.Direct();
                }
                else
                {
                    sum = sum * 5 + H.Use(x3);
                }
                x7 = x1;
                Array.Sort(H.Two, H.Cmp);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1)
            {
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    Array.Sort(H.Two, H.Cmp);
                    Pair p8 = H.MakePair(x2, x7);
                    sum = sum * 5 + H.Use(x3);
                }
                object x9 = H.Make(24);
                sum = sum * 5 + H.Use(x7);
            }
            catch (Exception)
            {
                H.Next();
                C0.Touch();
                sum = sum * 5 + H.Use(x2);
            }
            H.Act();
            x2 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(54));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = H.Pass(H.Make(33));
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(x1, x1);
            Pair p3 = H.MakePair(H.Make(sum & 63), a0);
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : Array.Find(H.Pairs, H.Find).Item1), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(a0);
            try
            {
                try
                {
                    object x5 = H.Func();
                    H.Next();
                }
                finally
                {
                    try
                    {
                        GC.WaitForPendingFinalizers();
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            object x7 = H.Make(sum & 63);
                            C11.Touch();
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Direct();
                            }
                            finally
                            {
                                object x8 = H.Make(72);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use2(x1, H.Func());
                        }
                        H.Act();
                    }
                    catch (E2)
                    {
                        for (int i9 = 0; i9 < 2; i9++)
                        {
                            a0 = H.Make(11);
                            GC.Collect();
                            object x10 = H.Pass(H.Pass(H.Pass(H.Make(54))));
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(x1) != 26)
                    {
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(x2);
                        throw;
                    }
                    Array.Sort(H.Two, H.Cmp);
                    C7.Touch();
                    sum = sum * 5 + H.Use2(a0, H.Pass(x2));
                }
                H.Act();
                H.Sort();
            }
            catch (E2) when (H.Use(x1) != 59)
            {
                GC.Collect();
                C2.Touch();
                sum = sum * 5 + H.Use(x2);
            }
            H.Sort();
            object x11 = H.Make(sum & 63);
            x1 = H.Make(sum & 63);
            H.Direct();
            sum = sum * 5 + H.Use(x11);
            H.Next();
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? a0 : H.Make(71)));
            sum = sum * 5 + H.Use(x2);
            x2 = H.Func();
            x3 = Array.Find(H.Pairs, H.Find).Item1;
            if (H.Rnd(2) == 0)
            {
                H.Next();
                object x5 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(43)));
            }
        }
        sum = sum * 5 + H.Use2(x1, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(H.Pass(H.Pass(H.Make(sum & 63))), x1);
            sum = sum * 5 + H.Use(x1);
            for (int i6 = 0; i6 < 3; i6++)
            {
                try
                {
                    sum = sum * 5 + H.Use(p5.A);
                    C6.Touch();
                }
                catch (InvalidOperationException)
                {
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        H.Act();
                        if (H.Rnd(2) == 0)
                        {
                            H.Act();
                            try
                            {
                                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                                p5 = H.MakePair(x8, H.Make(sum & 63));
                            }
                            catch (E1)
                            {
                                x3 = Array.Find(H.Pairs, H.Find).Item1;
                                Pair p9 = H.MakePair(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            catch (Exception)
                            {
                                x3 = (H.Rnd(2) == 0 ? x3 : H.Make(sum & 63));
                                object x10 = null;
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, p5.A);
                                throw;
                            }
                            H.Sort();
                            try
                            {
                                a0 = H.Make(sum & 63);
                                a0 = a0;
                                object x11 = H.Make(sum & 63);
                            }
                            catch (Exception) when (H.Use(x3) != 41)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Func());
                                throw;
                            }
                            catch (Exception)
                            {
                                object x12 = H.Pass(H.Func());
                                sum = sum * 5 + H.Use2(x1, H.Make(34));
                            }
                        }
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x3);
                                H.Sort();
                            }
                            catch (InvalidOperationException)
                            {
                                object x13 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(p5.B);
                                throw;
                            }
                            catch (Exception)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            try
                            {
                                H.Direct();
                                H.Act();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, null);
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(p5.B, H.Make(15));
                            }
                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E2)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Next();
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                Pair p14 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(H.Make(10)) : x1), x3);
            }
            sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(49));
            a0 = H.Make(70);
            x1 = H.Make(21);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x3);
            x1 = x3;
            sum = sum * 5 + H.Use2(H.Make(61), H.Make(sum & 63));
            object x5 = H.Func();
            try
            {
                H.Sort();
            }
            catch (E2) when (H.Use(x1) != 4)
            {
                try
                {
                    H.Act();
                    H.Next();
                }
                catch (E1) when (H.Use(x2) != 32)
                {
                    x2 = H.Make(sum & 63);
                    H.Direct();
                    sum = sum * 5 + H.Use(x5);
                }
                catch (Exception)
                {
                    x3 = H.Func();
                    sum = sum * 5 + H.Use(x5);
                }
                GC.WaitForPendingFinalizers();
                try
                {
                    H.Sort();
                    Pair p6 = H.MakePair(H.Make(sum & 63), x3);
                    sum = sum * 5 + H.Use2(H.Func(), H.Func());
                    H.Next();
                }
                catch (E1) when (H.Use(a0) != 38)
                {
                    H.Direct();
                    x2 = x1;
                    sum = sum * 5 + H.Use2(H.Func(), H.Make(77));
                }
                catch (Exception)
                {
                    object x7 = x3;
                    if (H.Rnd(3) == 0)
                    {
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                object x10 = H.Pass(H.Func());
                                sum = sum * 5 + H.Use(x3);
                                object x11 = Array.Find(H.Pairs, H.Find).Item1;
                                object x12 = Array.Find(H.Pairs, H.Find).Item1;
                                x12 = H.Make(sum & 63);
                            }
                            H.Direct();
                            GC.Collect();
                            Pair p13 = H.MakePair(x5, a0);
                        }
                    }
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(51)) : x2), null);
                }
                C5.Touch();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
                throw;
            }
            catch (Exception) when (H.Use(a0) != 8)
            {
                x2 = H.Make(80);
                sum = sum * 5 + H.Use(x1);
            }
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(a0);
            object x14 = null;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    sum = sum * 5 + H.Use(x1);
                    H.Direct();
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Make(41) : null));
                            try
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(47));
                            }
                            catch (E1)
                            {
                                object x6 = H.Pass(H.Func());
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x2);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            a0 = H.Pass(H.Make(93));
                        }
                        catch (Exception) when (H.Use(a0) != 26)
                        {
                            x2 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(x2, x1);
                        }
                        catch (Exception)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(H.Make(sum & 63))));
                    }
                }
                sum = sum * 5 + H.Use(x1);
                H.Next();
                H.Sort();
                H.Next();
            }
            Pair p7 = H.MakePair(H.Make(44), x2);
            p7 = H.MakePair(x1, H.Pass(H.Func()));
            object x8 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(p7.A);
            H.Next();
        }
        sum = sum * 5 + H.Use2(a0, H.Make(40));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            a0 = H.Func();
            H.Direct();
            sum = sum * 5 + H.Use(x2);
            x1 = H.Make(34);
            Pair p5 = H.MakePair(H.Pass(H.Make(38)), x2);
        }
        sum = sum * 5 + H.Use2(x2, H.Make(99));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            x1 = H.Make(33);
            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x2);
            try
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Pass(H.Make(sum & 63))));
                x2 = H.Func();
                sum = sum * 5 + H.Use2(H.Make(94), x1);
            }
            finally
            {
                sum = sum * 5 + H.Use(a0);
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                C0.Touch();
                                sum = sum * 5 + H.Use2(H.Make(54), H.Pass(H.Pass(H.Make(35))));
                                H.Act();
                                H.Direct();
                            }
                            catch (E1)
                            {
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(a0, x2);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use2(H.Make(5), H.Make(64));
                            }
                            C14.Touch();
                            H.Next();
                            a0 = H.Make(sum & 63);
                        }
                        else
                        {
                            object x4 = H.Make(sum & 63);
                        }
                        GC.Collect();
                    }
                    H.Next();
                    x2 = (H.Rnd(2) == 0 ? H.Pass(a0) : a0);
                    H.Act();
                }
                finally
                {
                    sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x1);
                }
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use(x2);
            }
            H.Act();
            C5.Touch();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(x1);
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
                sum = sum * 5 + H.Use(a0);
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x1);
                    }
                    else
                    {
                        x1 = H.Make(69);
                    }
                }
                finally
                {
                    sum = sum * 5 + H.Use2(null, H.Pass(H.Make(40)));
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        sum = sum * 5 + H.Use(x2);
                        if (H.Rnd(3) == 0)
                        {
                            x2 = x1;
                            C11.Touch();
                            object x6 = H.Pass(a0);
                            break;
                        }
                        object x7 = H.Make(sum & 63);
                        x7 = (H.Rnd(2) == 0 ? H.Make(46) : H.Make(2));
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x9 = H.Make(19);
                            }
                            try
                            {
                                H.Direct();
                                x3 = (H.Rnd(2) == 0 ? H.Make(19) : H.Func());
                                H.Next();
                            }
                            finally
                            {
                                object x10 = H.Pass(H.Func());
                                sum = sum * 5 + H.Use2(x2, H.Func());
                                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                            }
                        }
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                H.Act();
                sum = sum * 5 + H.Use(x2);
                H.Next();
            }
            catch (InvalidOperationException) when (H.Use(x1) != 3)
            {
                for (int i11 = 0; i11 < 2; i11++)
                {
                    x3 = H.Pass(x3);
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                                break;
                            }
                            continue;
                        }
                        else
                        {
                            sum = sum * 5 + H.Use2(x1, H.Make(95));
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (E1) when (H.Use(x2) != 29)
                    {
                        x3 = H.Func();
                        x2 = H.Pass(x2);
                        sum = sum * 5 + H.Use2(x2, H.Make(85));
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(H.Make(91), H.Make(21));
                        object x12 = (H.Rnd(2) == 0 ? H.Make(35) : H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x2);
                    }
                }
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception) when (H.Use(a0) != 50)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            x1 = H.Make(sum & 63);
            x2 = H.Make(99);
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(x1);
            object x13 = H.Make(13);
        }
        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Pass(H.Make(3)) : H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                x2 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x2);
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use(x2);
            }
            try
            {
                try
                {
                    x2 = H.Func();
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            for (int i4 = 0; i4 < 3; i4++)
                            {
                                object x5 = H.Make(sum & 63);
                                Pair p6 = H.MakePair(x1, x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            GC.Collect();
                            continue;
                        }
                        C14.Touch();
                    }
                    finally
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (InvalidOperationException)
                            {
                                x2 = H.Make(52);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(94));
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception) when (H.Use(x1) != 13)
                            {
                                x1 = x1;
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.Collect();
                            x2 = null;
                            GC.WaitForPendingFinalizers();
                        }
                        catch (InvalidOperationException)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Direct();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                H.Direct();
                Pair p7 = H.MakePair(H.Make(sum & 63), x1);
            }
            finally
            {
                H.Next();
                C6.Touch();
                sum = sum * 5 + H.Use(x1);
            }
            H.Act();
            object x8 = H.Pass(H.Make(sum & 63));
            H.Act();
            sum = sum * 5 + H.Use(x8);
            sum = sum * 5 + H.Use2(H.Make(75), (H.Rnd(2) == 0 ? H.Make(83) : H.Func()));
            object x9 = H.Pass((H.Rnd(2) == 0 ? H.Make(41) : H.Make(sum & 63)));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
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
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                            x1 = H.Pass(H.Make(75));
                            if (H.Rnd(3) == 0)
                            {
                                GC.Collect();
                            }
                            else
                            {
                                x3 = x2;
                                object x6 = H.Func();
                            }
                            H.Next();
                        }
                        catch (E2) when (H.Use(a0) != 2)
                        {
                            object x7 = Array.Find(H.Pairs, H.Find).Item1;
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
                                C10.Touch();
                                sum = sum * 5 + H.Use(x7);
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 52)
                            {
                                x1 = H.Make(20);
                                sum = sum * 5 + H.Use2(x7, H.Make(19));
                                throw;
                            }
                            catch (Exception)
                            {
                                H.Act();
                                H.Next();
                                sum = sum * 5 + H.Use2(x1, H.Func());
                                throw;
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Sort();
                        H.Next();
                        H.Act();
                        Array.Sort(H.Two, H.Cmp);
                        if (H.Rnd(2) == 0)
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use(x2);
                            break;
                        }
                        else
                        {
                            if (H.Rnd(2) == 0)
                            {
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Func(), Array.Find(H.Pairs, H.Find).Item1);
                                C6.Touch();
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(4));
                            }
                            object x8 = H.Make(1);
                        }
                    }
                }
                catch (InvalidOperationException)
                {
                    H.Act();
                    object x9 = H.Make(16);
                    sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                    throw;
                }
                GC.WaitForPendingFinalizers();
                object x10 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(x2, x3);
            }
            H.Next();
            x1 = H.Pass(H.Make(6));
            H.Next();
            x1 = (H.Rnd(2) == 0 ? a0 : x3);
            a0 = H.Make(7);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Direct();
            a0 = H.Make(sum & 63);
            object x3 = null;
            try
            {
                try
                {
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x3);
                            for (int i4 = 0; i4 < 2; i4++)
                            {
                                object x5 = H.Pass(H.Pass(H.Pass(H.Make(sum & 63))));
                                Pair p6 = H.MakePair(H.Make(12), x3);
                                x1 = x5;
                                H.Direct();
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        catch (InvalidOperationException)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(33) : H.Make(8)), Array.Find(H.Pairs, H.Find).Item1);
                        }
                        catch (Exception) when (H.Use(a0) != 35)
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                x3 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(33)))));
                    }
                    catch (Exception)
                    {
                        x3 = H.Make(16);
                        object x8 = H.Make(19);
                        sum = sum * 5 + H.Use2(a0, H.Func());
                    }
                    H.Next();
                }
                catch (Exception)
                {
                    x1 = x1;
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException)
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        for (int i9 = 0; i9 < 2; i9++)
                        {
                            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            H.Next();
                        }
                        x3 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), (H.Rnd(2) == 0 ? H.Func() : H.Func()));
                        continue;
                    }
                    else
                    {
                        sum = sum * 5 + H.Use(a0);
                        object x10 = H.Make(24);
                    }
                    a0 = H.Pass(H.Make(34));
                    H.Sort();
                }
                catch (E1)
                {
                    object x11 = x1;
                    sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(a0, H.Make(91));
                }
                H.Act();
                C0.Touch();
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(H.Make(67), H.Make(55));
            }
            Array.Sort(H.Two, H.Cmp);
            H.Next();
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
            try
            {
                H.Act();
                H.Direct();
            }
            catch (E1)
            {
                object x4 = H.Pass(H.Make(26));
                try
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        a0 = x1;
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(37)));
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                                GC.WaitForPendingFinalizers();
                                H.Next();
                            }
                            catch (InvalidOperationException) when (H.Use(x4) != 41)
                            {
                                object x6 = H.Make(7);
                                sum = sum * 5 + H.Use(x2);
                                throw;
                            }
                            catch (Exception)
                            {
                                object x7 = H.Func();
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(64)), x2);
                            }
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            try
                            {
                                GC.Collect();
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x2);
                                H.Direct();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                x2 = H.Func();
                                sum = sum * 5 + H.Use(x2);
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(x4);
                        }
                        H.Next();
                    }
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x4);
                        return sum;
                    }
                    else
                    {
                        sum = sum * 5 + H.Use(x2);
                        H.Direct();
                    }
                    object x8 = H.Make(50);
                    C11.Touch();
                }
                catch (Exception)
                {
                    a0 = H.Make(sum & 63);
                    object x9 = (H.Rnd(2) == 0 ? H.Make(93) : x1);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                }
                H.Direct();
                sum = sum * 5 + H.Use2(a0, H.Make(25));
            }
            H.Next();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(43));
            sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Make(sum & 63) : x1));
            object x10 = H.Make(61);
            x10 = H.Pass((H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(35))));
            H.Next();
            Pair p11 = H.MakePair(H.Make(sum & 63), a0);
        }
        sum = sum * 5 + H.Use2(x2, x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(a0);
            try
            {
                x1 = H.Make(sum & 63);
            }
            finally
            {
                for (int i3 = 0; i3 < 2; i3++)
                {
                    H.Direct();
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                        H.Next();
                    }
                    catch (Exception)
                    {
                        H.Act();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Act();
                    object x4 = H.Func();
                    Array.Sort(H.Two, H.Cmp);
                }
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            H.Act();
            H.Direct();
            object x5 = (H.Rnd(2) == 0 ? H.Make(47) : x1);
            if (H.Rnd(3) == 0)
            {
                try
                {
                    H.Direct();
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            try
                            {
                                object x6 = H.Pass(H.Func());
                            }
                            catch (Exception)
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(H.Make(67), H.Pass(x5));
                            }
                            H.Direct();
                        }
                        finally
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        C2.Touch();
                        if (H.Rnd(2) == 0)
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                GC.Collect();
                                a0 = (H.Rnd(2) == 0 ? H.Make(47) : H.Make(sum & 63));
                                Pair p8 = H.MakePair((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : x1) : H.Make(24)), a0);
                            }
                            H.Act();
                        }
                        Pair p9 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x5);
                    }
                    a0 = a0;
                    H.Direct();
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                    GC.Collect();
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                catch (Exception)
                {
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x5);
                }
                H.Direct();
                object x10 = H.Make(14);
                break;
            }
            else
            {
                Array.Sort(H.Two, H.Cmp);
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                H.Act();
                try
                {
                    Pair p4 = H.MakePair(H.Make(sum & 63), x1);
                    H.Direct();
                    x1 = H.Make(sum & 63);
                }
                finally
                {
                    sum = sum * 5 + H.Use(a0);
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        try
                        {
                            H.Act();
                            object x6 = x2;
                            H.Direct();
                        }
                        catch (E2)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x7 = H.Make(6);
                                Array.Sort(H.Two, H.Cmp);
                                object x8 = (H.Rnd(2) == 0 ? H.Func() : x7);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                Pair p9 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), a0);
                                object x10 = H.Make(43);
                                GC.Collect();
                            }
                            catch (E1) when (H.Use(x1) != 23)
                            {
                                sum = sum * 5 + H.Use2(H.Make(84), H.Pass(H.Make(46)));
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(11)), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                                Pair p11 = H.MakePair(H.Make(47), x2);
                                sum = sum * 5 + H.Use2(a0, H.Make(55));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(x1);
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Func())), (H.Rnd(2) == 0 ? H.Make(53) : H.Pass(H.Make(71))));
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        try
                        {
                            Pair p12 = H.MakePair(H.Make(sum & 63), a0);
                            for (int i13 = 0; i13 < 2; i13++)
                            {
                                GC.WaitForPendingFinalizers();
                                p12 = H.MakePair(x1, H.Make(57));
                            }
                            a0 = H.Make(61);
                            GC.Collect();
                        }
                        catch (E2)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Pass(H.Make(3)));
                            sum = sum * 5 + H.Use(a0);
                        }
                        sum = sum * 5 + H.Use(a0);
                        x1 = H.Make(55);
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
                Pair p14 = H.MakePair(x1, x1);
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                object x15 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(3));
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(H.Make(84)));
            }
            H.Sort();
            object x16 = H.Make(85);
            H.Direct();
            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use2(x2, H.Make(31));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            Array.Sort(H.Two, H.Cmp);
            x1 = H.Func();
            Pair p5 = H.MakePair(H.Make(sum & 63), x2);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                x2 = H.Func();
                return sum;
            }
            object x4 = H.Make(61);
            for (int i5 = 0; i5 < 3; i5++)
            {
                object x6 = H.Make(sum & 63);
                try
                {
                    object x7 = (H.Rnd(2) == 0 ? H.Make(31) : H.Pass(H.Func()));
                    try
                    {
                        object x8 = H.Make(sum & 63);
                        H.Sort();
                    }
                    catch (E1)
                    {
                        C8.Touch();
                        sum = sum * 5 + H.Use2(x7, H.Pass(H.Func()));
                    }
                    GC.WaitForPendingFinalizers();
                }
                catch (InvalidOperationException) when (H.Use(x2) != 37)
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        object x9 = H.Pass(H.Make(10));
                        sum = sum * 5 + H.Use(x1);
                        C8.Touch();
                    }
                    finally
                    {
                        for (int i10 = 0; i10 < 2; i10++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                                a0 = Array.Find(H.Pairs, H.Find).Item1;
                                GC.WaitForPendingFinalizers();
                            }
                            catch (InvalidOperationException)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x2, H.Make(54));
                            }
                            H.Direct();
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            else
                            {
                                C11.Touch();
                            }
                        }
                        object x11 = H.Make(95);
                        sum = sum * 5 + H.Use2(x4, x1);
                    }
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(x4, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Pass(H.Make(sum & 63)))));
                        a0 = x4;
                        GC.Collect();
                    }
                    catch (InvalidOperationException)
                    {
                        x4 = H.Func();
                        sum = sum * 5 + H.Use(x4);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x4);
                }
                H.Act();
                object x12 = H.Make(6);
                Array.Sort(H.Two, H.Cmp);
                x2 = H.Make(15);
            }
            Pair p13 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : H.Make(31)), x1);
            H.Direct();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? a0 : H.Func()));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = (H.Rnd(2) == 0 ? H.Pass(H.Make(21)) : H.Make(71));
            Pair p4 = H.MakePair(H.Pass(H.Make(7)), x1);
            sum = sum * 5 + H.Use2(x3, p4.A);
            C4.Touch();
            x3 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use2(H.Func(), a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            for (int i4 = 0; i4 < 3; i4++)
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    H.Next();
                    H.Next();
                }
                catch (E1)
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        Pair p5 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                H.Act();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(x1, x2);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            H.Act();
                            Array.Sort(H.Two, H.Cmp);
                        }
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            GC.Collect();
                            continue;
                        }
                        else
                        {
                            Pair p7 = H.MakePair(H.Make(0), x2);
                            H.Next();
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    C9.Touch();
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            Pair p8 = H.MakePair(H.Pass(H.Pass(H.Make(61))), x1);
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (E2)
                            {
                                object x9 = H.Make(sum & 63);
                                H.Act();
                                sum = sum * 5 + H.Use2(p8.B, x2);
                            }
                            H.Sort();
                            H.Act();
                        }
                        catch (Exception) when (H.Use(x1) != 7)
                        {
                            try
                            {
                                object x10 = H.Make(4);
                                GC.WaitForPendingFinalizers();
                            }
                            catch (E2)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                a0 = H.Make(48);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(H.Make(61), H.Pass(H.Pass(H.Func())));
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(50) : H.Pass(null)), H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), (H.Rnd(2) == 0 ? H.Make(74) : H.Make(sum & 63)));
                        }
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    else
                    {
                        sum = sum * 5 + H.Use(x2);
                    }
                    sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))), H.Pass(H.Make(29)));
                }
                H.Direct();
            }
            C5.Touch();
            object x11 = (H.Rnd(2) == 0 ? H.Make(8) : H.Pass(H.Make(sum & 63)));
            C13.Touch();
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
            x2 = Array.Find(H.Pairs, H.Find).Item1;
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            H.Next();
            H.Act();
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
            try
            {
                H.Act();
            }
            catch (E1) when (H.Use(x2) != 50)
            {
                try
                {
                    H.Next();
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            for (int i4 = 0; i4 < 3; i4++)
                            {
                                GC.Collect();
                                Pair p5 = H.MakePair(H.Func(), x1);
                                x1 = a0;
                                sum = sum * 5 + H.Use(a0);
                            }
                            a0 = H.Make(78);
                            return sum;
                        }
                        else
                        {
                            x1 = H.Make(91);
                            sum = sum * 5 + H.Use(a0);
                        }
                        object x6 = H.Pass(H.Make(14));
                        x2 = H.Pass(H.Pass(a0));
                        GC.Collect();
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? a0 : H.Make(24)), H.Make(sum & 63));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x2);
                    H.Sort();
                }
                catch (Exception) when (H.Use(x1) != 29)
                {
                    GC.WaitForPendingFinalizers();
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x2);
                            Pair p7 = H.MakePair(H.Func(), a0);
                        }
                        C9.Touch();
                    }
                    catch (Exception)
                    {
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            x2 = H.Pass(H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x2);
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Direct();
                        }
                        Pair p10 = H.MakePair(H.Make(sum & 63), a0);
                        sum = sum * 5 + H.Use(x2);
                    }
                    sum = sum * 5 + H.Use(x2);
                }
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                x2 = H.Pass(H.Make(29));
                Pair p11 = H.MakePair(H.Make(sum & 63), x1);
                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Func() : H.Func()));
            }
            GC.Collect();
            sum = sum * 5 + H.Use(a0);
            object x12 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x12);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                object x7 = H.Make(sum & 63);
                x7 = H.Make(sum & 63);
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        x3 = x1;
                    }
                }
                catch (InvalidOperationException) when (H.Use(x7) != 19)
                {
                    H.Act();
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception) when (H.Use(x3) != 60)
                {
                    if (H.Rnd(2) == 0)
                    {
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            p6 = H.MakePair(x7, p6.B);
                            try
                            {
                                sum = sum * 5 + H.Use(x3);
                                p6 = H.MakePair(x2, a0);
                                H.Next();
                            }
                            catch (E2)
                            {
                                Pair p9 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                x3 = p6.B;
                                sum = sum * 5 + H.Use(x7);
                            }
                            GC.Collect();
                        }
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(19));
                        continue;
                    }
                    else
                    {
                        object x10 = H.Make(sum & 63);
                        H.Direct();
                    }
                    sum = sum * 5 + H.Use(x2);
                }
                GC.Collect();
            }
            H.Direct();
            x1 = x3;
            H.Next();
            H.Sort();
            Array.Sort(H.Two, H.Cmp);
            H.Next();
        }
        sum = sum * 5 + H.Use2(H.Make(56), H.Make(19));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            try
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                for (int i5 = 0; i5 < 2; i5++)
                {
                    try
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            try
                            {
                                x2 = Array.Find(H.Pairs, H.Find).Item1;
                                a0 = null;
                            }
                            catch (E2)
                            {
                                Pair p7 = H.MakePair(H.Pass(H.Make(13)), x1);
                                x2 = H.Pass(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                                break;
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                                x2 = H.Make(72);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.Collect();
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception) when (H.Use(a0) != 55)
                    {
                        C5.Touch();
                        Pair p8 = H.MakePair(a0, a0);
                        sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(H.Make(77))));
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x1);
                        x1 = H.Make(65);
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    H.Act();
                    sum = sum * 5 + H.Use(x1);
                }
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x2);
            }
            H.Sort();
            H.Act();
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(61));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = a0;
            x3 = H.Func();
            sum = sum * 5 + H.Use2(H.Make(36), H.Make(sum & 63));
            object x4 = (H.Rnd(2) == 0 ? H.Make(21) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(49))));
            try
            {
                try
                {
                    try
                    {
                        x1 = H.Make(31);
                        object x5 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63));
                        C6.Touch();
                    }
                    catch (E1) when (H.Use(x3) != 27)
                    {
                        H.Act();
                        GC.Collect();
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Make(63), H.Make(sum & 63));
                    }
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(x3);
                        sum = sum * 5 + H.Use(a0);
                    }
                    else
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            sum = sum * 5 + H.Use(x1);
                            GC.Collect();
                            object x7 = x3;
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x7);
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    C4.Touch();
                    GC.WaitForPendingFinalizers();
                }
                catch (Exception)
                {
                    C5.Touch();
                    sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                }
                Array.Sort(H.Two, H.Cmp);
                x4 = H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(15))));
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                a0 = H.Pass(null);
                GC.Collect();
                sum = sum * 5 + H.Use2(x3, H.Make(74));
            }
            H.Act();
            H.Next();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use2(x1, H.Make(5));
                H.Next();
            }
            finally
            {
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use(x1);
            }
            try
            {
                H.Next();
                if (H.Rnd(2) == 0)
                {
                    H.Sort();
                    break;
                }
                try
                {
                    try
                    {
                        H.Act();
                        if (H.Rnd(3) == 0)
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                GC.WaitForPendingFinalizers();
                                Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                                GC.Collect();
                                p6 = H.MakePair(x2, H.Make(sum & 63));
                            }
                            Pair p7 = H.MakePair(H.Func(), x1);
                        }
                        else
                        {
                            H.Next();
                            x1 = x3;
                        }
                        GC.Collect();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        object x8 = x3;
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                    }
                    catch (Exception)
                    {
                        H.Direct();
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Act();
                    sum = sum * 5 + H.Use(x1);
                    H.Act();
                }
                catch (E2)
                {
                    Pair p9 = H.MakePair((H.Rnd(2) == 0 ? H.Make(66) : H.Make(sum & 63)), x3);
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(40)), H.Func());
                }
                catch (Exception)
                {
                    x2 = H.Pass(H.Pass(x1));
                    sum = sum * 5 + H.Use2(H.Make(68), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                }
                H.Next();
            }
            catch (Exception)
            {
                H.Direct();
                sum = sum * 5 + H.Use2(x1, H.Make(71));
            }
            H.Next();
            Pair p10 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
            object x11 = H.Make(69);
            sum = sum * 5 + H.Use(a0);
            object x12 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            x1 = H.Func();
            try
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                            C5.Touch();
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                GC.Collect();
                            }
                            catch (Exception)
                            {
                                Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.Collect();
                        }
                        finally
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x3);
                                GC.WaitForPendingFinalizers();
                                object x6 = x2;
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(1)));
                                H.Act();
                                sum = sum * 5 + H.Use2(x1, x3);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(36)), x1);
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    H.Sort();
                    GC.Collect();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x1);
                }
            }
            catch (Exception)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x2);
                throw;
            }
            C10.Touch();
            object x7 = null;
            C10.Touch();
            H.Next();
            x2 = H.Pass(H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(45);
            for (int i6 = 0; i6 < 3; i6++)
            {
                sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(56) : H.Make(64)))));
                object x7 = H.Make(sum & 63);
            }
            H.Act();
            for (int i8 = 0; i8 < 2; i8++)
            {
                for (int i9 = 0; i9 < 3; i9++)
                {
                    Array.Sort(H.Two, H.Cmp);
                    x5 = H.Pass(H.Make(60));
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        GC.Collect();
                        C6.Touch();
                    }
                    catch (Exception)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x3);
                                x5 = H.Pass(H.Make(sum & 63));
                                H.Direct();
                            }
                            catch (E1)
                            {
                                H.Direct();
                                object x10 = H.Make(52);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x5);
                                C9.Touch();
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            object x11 = x2;
                            if (H.Rnd(2) == 0)
                            {
                                object x12 = H.Func();
                                continue;
                            }
                            else
                            {
                                object x13 = H.Make(sum & 63);
                            }
                        }
                        catch (E1)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                GC.Collect();
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                            }
                            sum = sum * 5 + H.Use(x3);
                        }
                        catch (Exception) when (H.Use(x2) != 31)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Make(12), H.Make(sum & 63));
                            throw;
                        }
                        H.Next();
                        object x14 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x3, H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(35)) : H.Func())));
                        throw;
                    }
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                    object x15 = null;
                }
                sum = sum * 5 + H.Use(x3);
                H.Act();
                sum = sum * 5 + H.Use(x5);
            }
            a0 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? null : H.Make(38)));
            }
            else
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    try
                    {
                        try
                        {
                            try
                            {
                                GC.Collect();
                                H.Act();
                                sum = sum * 5 + H.Use(x2);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                Pair p6 = H.MakePair(H.Pass(H.Pass(H.Make(sum & 63))), x3);
                                Pair p7 = H.MakePair(H.Make(79), x1);
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                Pair p8 = H.MakePair(H.Make(19), x2);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Sort();
                            H.Act();
                        }
                        catch (InvalidOperationException) when (H.Use(x1) != 30)
                        {
                            H.Next();
                            object x9 = H.Func();
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        H.Next();
                        H.Direct();
                    }
                    finally
                    {
                        Array.Sort(H.Two, H.Cmp);
                        x1 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : x3);
                        sum = sum * 5 + H.Use(x2);
                    }
                    C9.Touch();
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        try
                        {
                            H.Direct();
                            H.Direct();
                        }
                        catch (E2) when (H.Use(x3) != 19)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Direct();
                                break;
                            }
                            x2 = x3;
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x2);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x2);
                        H.Direct();
                    }
                    catch (Exception)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x3);
                            sum = sum * 5 + H.Use2(x3, H.Make(48));
                            H.Next();
                        }
                        finally
                        {
                            C6.Touch();
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Act();
                        sum = sum * 5 + H.Use2(x2, null);
                        sum = sum * 5 + H.Use(x3);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    object x10 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(25)));
                    x10 = H.Make(41);
                }
                H.Sort();
            }
            object x11 = Array.Find(H.Pairs, H.Find).Item1;
            Pair p12 = H.MakePair(H.Make(50), x2);
            sum = sum * 5 + H.Use(x2);
            Pair p13 = H.MakePair(H.Make(18), x3);
            x3 = H.Pass(H.Make(60));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                object x4 = H.Pass(H.Pass(H.Make(sum & 63)));
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        GC.WaitForPendingFinalizers();
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    if (H.Rnd(2) == 0)
                    {
                        object x5 = H.Func();
                        return sum;
                    }
                    sum = sum * 5 + H.Use2(null, H.Make(31));
                }
                H.Sort();
                sum = sum * 5 + H.Use(a0);
                try
                {
                    x1 = H.Make(sum & 63);
                    object x6 = H.Make(72);
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x6);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                            C7.Touch();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(70));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                H.Next();
                                x4 = H.Make(80);
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x4);
                                x6 = H.Func();
                                sum = sum * 5 + H.Use2(null, H.Make(91));
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use(x4);
                            sum = sum * 5 + H.Use2(H.Make(76), (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63)));
                        }
                        catch (Exception) when (H.Use(x1) != 49)
                        {
                            object x9 = Array.Find(H.Pairs, H.Find).Item1;
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x4);
                        }
                        H.Direct();
                        Pair p10 = H.MakePair(a0, a0);
                    }
                }
                catch (Exception)
                {
                    object x11 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Func());
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            H.Direct();
            H.Direct();
            object x12 = H.Pass(H.Func());
            sum = sum * 5 + H.Use(x12);
            object x13 = null;
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Func()) : H.Pass(x1)), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        GC.Collect();
                        x1 = a0;
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? a0 : H.Make(sum & 63)), Array.Find(H.Pairs, H.Find).Item1);
                    }
                    finally
                    {
                        x2 = H.Pass(H.Pass(H.Make(39)));
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        try
                        {
                            H.Direct();
                            if (H.Rnd(2) == 0)
                            {
                                Pair p5 = H.MakePair(a0, x2);
                                Array.Sort(H.Two, H.Cmp);
                                continue;
                            }
                        }
                        catch (E1)
                        {
                            object x6 = H.Func();
                            a0 = H.Pass(H.Make(75));
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use2(H.Make(56), H.Make(sum & 63));
                        H.Act();
                    }
                    catch (Exception)
                    {
                        object x7 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    continue;
                }
                else
                {
                    try
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Pass(H.Make(40))));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception) when (H.Use(x2) != 59)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                                C13.Touch();
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.Collect();
                        }
                        catch (InvalidOperationException) when (H.Use(a0) != 57)
                        {
                            a0 = H.Make(30);
                            if (H.Rnd(3) == 0)
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), x1);
                            }
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(83)));
                        }
                        GC.WaitForPendingFinalizers();
                        C7.Touch();
                        x2 = H.Make(sum & 63);
                        GC.WaitForPendingFinalizers();
                    }
                    catch (Exception)
                    {
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(H.Make(74), H.Make(59));
                    }
                }
                sum = sum * 5 + H.Use2(H.Make(71), x1);
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            Pair p9 = H.MakePair((H.Rnd(2) == 0 ? H.Make(21) : x2), x2);
            sum = sum * 5 + H.Use(x1);
            H.Sort();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            x3 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? H.Make(72) : (H.Rnd(2) == 0 ? H.Make(83) : H.Make(sum & 63))));
            GC.Collect();
            try
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use(x1);
                        GC.Collect();
                    }
                    catch (InvalidOperationException)
                    {
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            sum = sum * 5 + H.Use(x2);
                            try
                            {
                                Pair p6 = H.MakePair(x2, x1);
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use2(H.Func(), x1);
                            sum = sum * 5 + H.Use(a0);
                            GC.Collect();
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(H.Make(82), H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(37))));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    GC.Collect();
                }
                H.Next();
                try
                {
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        try
                        {
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                Pair p9 = H.MakePair(H.Func(), a0);
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                                H.Next();
                            }
                            H.Direct();
                            a0 = x1;
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(a0));
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(48)), H.Make(sum & 63));
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(x3);
                        H.Direct();
                    }
                    Array.Sort(H.Two, H.Cmp);
                    Pair p10 = H.MakePair(H.Pass(H.Func()), x3);
                    H.Direct();
                }
                catch (E2)
                {
                    object x11 = x3;
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
                H.Direct();
            }
            catch (Exception)
            {
                GC.Collect();
                H.Next();
                sum = sum * 5 + H.Use2(x3, H.Pass(a0));
            }
            GC.Collect();
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(92) : H.Make(sum & 63)), (H.Rnd(2) == 0 ? H.Make(76) : a0));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                Pair p3 = H.MakePair(H.Make(87), x1);
                Pair p4 = H.MakePair(H.Make(67), p3.A);
                for (int i5 = 0; i5 < 2; i5++)
                {
                    a0 = H.Pass(H.Make(18));
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            try
                            {
                                H.Direct();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Pass(H.Make(sum & 63))));
                            }
                            H.Act();
                            H.Direct();
                        }
                        finally
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                x1 = H.Make(41);
                            }
                            catch (E1) when (H.Use(x1) != 55)
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x6 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                        break;
                    }
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(a0);
                        H.Sort();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
                    }
                    GC.WaitForPendingFinalizers();
                }
                H.Direct();
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
            }
            GC.Collect();
            Pair p7 = H.MakePair(H.Pass(H.Make(5)), a0);
            sum = sum * 5 + H.Use(a0);
            p7 = H.MakePair(x1, H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(42) : H.Make(54)))));
            sum = sum * 5 + H.Use2(x1, H.Make(72));
            x1 = H.Make(sum & 63);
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
            object x4 = H.Make(92);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
            object x5 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(x4, null);
            try
            {
                try
                {
                    object x6 = x4;
                    try
                    {
                        try
                        {
                            object x7 = H.Make(sum & 63);
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                H.Sort();
                                H.Direct();
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x1);
                                x2 = (H.Rnd(2) == 0 ? H.Pass(H.Make(69)) : H.Pass(H.Make(sum & 63)));
                            }
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(x4);
                            object x9 = null;
                            sum = sum * 5 + H.Use(x6);
                        }
                        GC.WaitForPendingFinalizers();
                        Pair p10 = H.MakePair(a0, x5);
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use(a0);
                        object x11 = H.Pass(H.Func());
                        sum = sum * 5 + H.Use(x6);
                    }
                }
                catch (InvalidOperationException)
                {
                    object x12 = H.Make(25);
                    object x13 = H.Pass(H.Func());
                    sum = sum * 5 + H.Use2(null, H.Pass(H.Make(sum & 63)));
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
                H.Direct();
                H.Next();
            }
            catch (E2)
            {
                Pair p14 = H.MakePair(H.Make(49), a0);
                sum = sum * 5 + H.Use2(a0, H.Make(91));
            }
            GC.WaitForPendingFinalizers();
            if (H.Rnd(2) == 0)
            {
                C5.Touch();
                break;
            }
            else
            {
                x4 = H.Make(sum & 63);
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Direct();
            try
            {
                for (int i3 = 0; i3 < 2; i3++)
                {
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(45)), H.Make(sum & 63));
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        try
                        {
                            Pair p4 = H.MakePair(H.Pass(H.Make(60)), a0);
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(p4.A);
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            else
                            {
                                H.Act();
                                H.Direct();
                            }
                            Pair p5 = H.MakePair(H.Make(sum & 63), a0);
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E2)
                        {
                            a0 = H.Make(sum & 63);
                            if (H.Rnd(3) == 0)
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    H.Act();
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                }
                GC.WaitForPendingFinalizers();
                for (int i6 = 0; i6 < 2; i6++)
                {
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(H.Make(1), x1);
                    try
                    {
                        Pair p7 = H.MakePair(H.Func(), x1);
                        sum = sum * 5 + H.Use2(a0, H.Func());
                        H.Direct();
                    }
                    finally
                    {
                        object x8 = a0;
                        for (int i9 = 0; i9 < 2; i9++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, (H.Rnd(2) == 0 ? H.Make(84) : H.Pass(a0)));
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            C9.Touch();
                            H.Next();
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    x1 = H.Make(97);
                }
                H.Act();
            }
            finally
            {
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            x1 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            H.Direct();
            object x10 = x1;
            x10 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            x2 = Array.Find(H.Pairs, H.Find).Item1;
            object x5 = H.Pass(H.Make(sum & 63));
            sum = sum * 5 + H.Use(x1);
            H.Next();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F36(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x2);
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            try
            {
                object x5 = a0;
            }
            finally
            {
                x3 = H.Pass(H.Pass(H.Func()));
                sum = sum * 5 + H.Use2(x3, H.Func());
            }
            object x6 = Array.Find(H.Pairs, H.Find).Item1;
            try
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(45));
                    try
                    {
                        x2 = x3;
                        H.Next();
                    }
                    finally
                    {
                        Pair p7 = H.MakePair(H.Make(49), x2);
                        sum = sum * 5 + H.Use2(x6, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Func() : H.Func()) : H.Pass(H.Make(17))));
                    }
                    GC.Collect();
                }
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                H.Direct();
                x3 = x3;
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                Pair p8 = H.MakePair(H.Pass(H.Pass(H.Pass(H.Make(95)))), x6);
                sum = sum * 5 + H.Use2(H.Make(64), x2);
                throw;
            }
            sum = sum * 5 + H.Use(x3);
            a0 = H.Make(23);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(H.Pass(x1), x3);
            x1 = H.Make(sum & 63);
            try
            {
                H.Next();
                C13.Touch();
            }
            catch (E2)
            {
                GC.Collect();
                C12.Touch();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            }
            catch (Exception) when (H.Use(p5.B) != 26)
            {
                sum = sum * 5 + H.Use(x1);
                for (int i6 = 0; i6 < 3; i6++)
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (E1)
                    {
                        try
                        {
                            try
                            {
                                Pair p7 = H.MakePair(x2, a0);
                            }
                            catch (InvalidOperationException)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(p5.A);
                            }
                            H.Next();
                            object x8 = H.Make(sum & 63);
                        }
                        catch (InvalidOperationException)
                        {
                            Pair p9 = H.MakePair(H.Make(sum & 63), x3);
                            x2 = H.Make(80);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            p5 = H.MakePair(x3, H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(p5.A);
                        }
                        H.Next();
                        Pair p10 = H.MakePair(H.Make(68), x3);
                        sum = sum * 5 + H.Use(p5.A);
                    }
                    catch (Exception) when (H.Use(x2) != 7)
                    {
                        a0 = H.Pass(H.Make(sum & 63));
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(50));
                    }
                    H.Next();
                    H.Act();
                    x2 = H.Func();
                }
                sum = sum * 5 + H.Use(p5.B);
            }
            H.Next();
            object x11 = H.Make(sum & 63);
            GC.Collect();
        }
        sum = sum * 5 + H.Use2(a0, x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x1);
            try
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    x3 = H.Make(46);
                    if (H.Rnd(2) == 0)
                    {
                        Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                        try
                        {
                            H.Next();
                            GC.Collect();
                            if (H.Rnd(3) == 0)
                            {
                                C6.Touch();
                                a0 = H.Pass(H.Func());
                            }
                        }
                        catch (Exception) when (H.Use(x3) != 34)
                        {
                            object x6 = H.Make(sum & 63);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                    }
                    H.Next();
                    H.Direct();
                }
                object x7 = H.Pass(H.Func());
                GC.Collect();
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(0) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(11)))), H.Make(sum & 63));
                a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                sum = sum * 5 + H.Use(x3);
            }
        }
        sum = sum * 5 + H.Use2(x1, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x2 = H.Make(48);
            sum = sum * 5 + H.Use2(H.Func(), x1);
            C1.Touch();
            sum = sum * 5 + H.Use(x2);
            GC.WaitForPendingFinalizers();
            Pair p4 = H.MakePair(a0, x1);
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(a0);
                Array.Sort(H.Two, H.Cmp);
                continue;
            }
            else
            {
                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
            }
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(H.Make(69), H.Make(86));
            Pair p5 = H.MakePair(H.Func(), x1);
            try
            {
                x2 = H.Func();
            }
            catch (Exception)
            {
                a0 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(x2);
            }
            H.Sort();
            x3 = H.Make(86);
            object x6 = H.Make(10);
            sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(1));
            object x7 = x1;
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(16));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x1);
            if (H.Rnd(2) == 0)
            {
                GC.WaitForPendingFinalizers();
                try
                {
                    Pair p4 = H.MakePair(H.Func(), x1);
                    C4.Touch();
                    try
                    {
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            sum = sum * 5 + H.Use(x2);
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                Pair p7 = H.MakePair(H.Make(83), x1);
                                object x8 = H.Func();
                                Pair p9 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
                                x1 = H.Pass(H.Make(sum & 63));
                            }
                            object x10 = a0;
                        }
                        x2 = H.Pass(x2);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        x2 = H.Func();
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            C14.Touch();
                        }
                        catch (Exception)
                        {
                            x2 = H.Pass(H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(a0, H.Make(73));
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(42), H.Make(sum & 63));
                                H.Next();
                                H.Act();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(86));
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                object x11 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x2);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Direct();
                            Pair p12 = H.MakePair(a0, a0);
                            GC.Collect();
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use2(H.Make(77), H.Make(sum & 63));
                            for (int i13 = 0; i13 < 2; i13++)
                            {
                                sum = sum * 5 + H.Use(x2);
                                H.Act();
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(p4.A);
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Next();
                    H.Act();
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use(x2);
                    H.Direct();
                    sum = sum * 5 + H.Use2(x1, a0);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                a0 = H.Make(sum & 63);
                break;
            }
            else
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            }
            sum = sum * 5 + H.Use2(H.Make(41), H.Pass(H.Make(50)));
            x1 = x2;
            H.Next();
            C7.Touch();
            H.Next();
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? a0 : H.Func()), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                GC.Collect();
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            x1 = H.Make(12);
                            try
                            {
                                H.Direct();
                                a0 = a0;
                                H.Next();
                            }
                            catch (E1) when (H.Use(x1) != 24)
                            {
                                H.Sort();
                                Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Direct();
                        }
                        catch (Exception)
                        {
                            object x6 = Array.Find(H.Pairs, H.Find).Item1;
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        object x7 = H.Make(95);
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            try
                            {
                                Pair p9 = H.MakePair(H.Make(sum & 63), a0);
                                Pair p10 = H.MakePair(x1, x3);
                                p9 = H.MakePair(x3, a0);
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                Pair p11 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(28)), x2);
                                a0 = p11.B;
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                object x12 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            x7 = (H.Rnd(2) == 0 ? H.Make(60) : H.Func());
                            GC.Collect();
                            sum = sum * 5 + H.Use2(x3, H.Func());
                        }
                    }
                    sum = sum * 5 + H.Use(a0);
                    H.Direct();
                    GC.Collect();
                }
                finally
                {
                    object x13 = H.Make(54);
                    sum = sum * 5 + H.Use(x3);
                }
                GC.WaitForPendingFinalizers();
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                H.Act();
                sum = sum * 5 + H.Use(x2);
            }
            H.Direct();
            sum = sum * 5 + H.Use2(x3, H.Make(12));
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(36));
            object x14 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x14);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x3);
                break;
            }
            else
            {
                Pair p5 = H.MakePair(H.Make(85), x1);
            }
            try
            {
                C1.Touch();
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        a0 = Array.Find(H.Pairs, H.Find).Item1;
                        C4.Touch();
                        H.Act();
                    }
                    catch (InvalidOperationException)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            else
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Sort();
                        }
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                }
                else
                {
                    if (H.Rnd(2) == 0)
                    {
                        GC.WaitForPendingFinalizers();
                        object x6 = x3;
                    }
                    else
                    {
                        x2 = H.Make(45);
                    }
                }
            }
            catch (E1) when (H.Use(x1) != 11)
            {
                a0 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                for (int i7 = 0; i7 < 2; i7++)
                {
                    try
                    {
                        object x8 = (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Func()));
                        if (H.Rnd(3) == 0)
                        {
                            C9.Touch();
                            Pair p9 = H.MakePair(x3, x3);
                            x1 = H.Make(sum & 63);
                        }
                        for (int i10 = 0; i10 < 2; i10++)
                        {
                            sum = sum * 5 + H.Use(x3);
                            try
                            {
                                sum = sum * 5 + H.Use(x8);
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x3);
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                            Pair p11 = H.MakePair(H.Func(), x1);
                        }
                        GC.WaitForPendingFinalizers();
                    }
                    catch (InvalidOperationException)
                    {
                        object x12 = H.Make(65);
                        H.Direct();
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    GC.WaitForPendingFinalizers();
                }
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x3);
                throw;
            }
            Array.Sort(H.Two, H.Cmp);
            Pair p13 = H.MakePair(H.Make(sum & 63), x2);
            x1 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(a0);
            x2 = H.Make(56);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Make(68);
            H.Next();
            object x4 = null;
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x1);
            try
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use2(x4, x1);
                    object x5 = H.Func();
                    try
                    {
                        try
                        {
                            object x6 = H.Make(sum & 63);
                            x4 = H.Make(sum & 63);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            x1 = H.Make(82);
                            GC.Collect();
                            sum = sum * 5 + H.Use(x5);
                            throw;
                        }
                        GC.WaitForPendingFinalizers();
                        x4 = x5;
                        Pair p7 = H.MakePair(H.Make(sum & 63), x1);
                    }
                    finally
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(x5);
                        sum = sum * 5 + H.Use(x1);
                    }
                }
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(26)), a0);
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                H.Next();
                x3 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x4);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                sum = sum * 5 + H.Use(x3);
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x1 = H.Make(89);
            try
            {
                H.Direct();
                sum = sum * 5 + H.Use2(H.Make(74), (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(10))) : H.Make(sum & 63)));
                GC.Collect();
                H.Act();
            }
            catch (E2)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            sum = sum * 5 + H.Use(a0);
                            H.Direct();
                            try
                            {
                                x1 = (H.Rnd(2) == 0 ? H.Func() : H.Func());
                                object x6 = H.Make(95);
                                a0 = H.Make(91);
                            }
                            finally
                            {
                                x2 = H.Pass(H.Func());
                                sum = sum * 5 + H.Use(x2);
                            }
                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception) when (H.Use(x1) != 13)
                            {
                                C5.Touch();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                                throw;
                            }
                            catch (Exception)
                            {
                                object x7 = x1;
                                x1 = x2;
                                sum = sum * 5 + H.Use2(H.Make(14), H.Pass(H.Make(sum & 63)));
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        x2 = H.Make(sum & 63);
                        GC.WaitForPendingFinalizers();
                    }
                    catch (E2)
                    {
                        Pair p8 = H.MakePair(H.Func(), x1);
                        sum = sum * 5 + H.Use2(x1, x2);
                    }
                    catch (Exception)
                    {
                        object x9 = H.Make(73);
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Act();
                    H.Sort();
                    x1 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    H.Next();
                }
                sum = sum * 5 + H.Use2(x1, H.Func());
            }
            Array.Sort(H.Two, H.Cmp);
            object x10 = H.Make(89);
            sum = sum * 5 + H.Use(x10);
            sum = sum * 5 + H.Use2(a0, H.Pass(H.Func()));
            x1 = H.Pass(H.Make(47));
            object x11 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    GC.WaitForPendingFinalizers();
                    try
                    {
                        sum = sum * 5 + H.Use(x2);
                        try
                        {
                            C5.Touch();
                            H.Next();
                        }
                        catch (Exception) when (H.Use(x1) != 56)
                        {
                            try
                            {
                                object x6 = H.Func();
                                object x7 = H.Make(61);
                            }
                            catch (Exception)
                            {
                                object x8 = H.Make(sum & 63);
                                x1 = H.Pass(H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(97));
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x1);
                        H.Next();
                    }
                    catch (InvalidOperationException) when (H.Use(x2) != 10)
                    {
                        x1 = H.Make(sum & 63);
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x1);
                    }
                }
                Pair p9 = H.MakePair(x2, x2);
                H.Act();
            }
            sum = sum * 5 + H.Use(x2);
            try
            {
                H.Next();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
                for (int i10 = 0; i10 < 2; i10++)
                {
                    try
                    {
                        GC.Collect();
                    }
                    catch (E2) when (H.Use(x1) != 52)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x11 = H.Make(85);
                                H.Direct();
                                sum = sum * 5 + H.Use(x11);
                            }
                            else
                            {
                                H.Next();
                                H.Direct();
                            }
                            x2 = H.Make(32);
                            C4.Touch();
                        }
                        catch (E1)
                        {
                            Pair p12 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                            a0 = p12.B;
                            sum = sum * 5 + H.Use(x2);
                        }
                        C0.Touch();
                        object x13 = null;
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        throw;
                    }
                    C1.Touch();
                    GC.Collect();
                    object x14 = H.Pass(H.Make(sum & 63));
                }
                H.Direct();
            }
            catch (Exception)
            {
                object x15 = H.Func();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(45));
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(x2, x2);
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            GC.Collect();
            for (int i3 = 0; i3 < 3; i3++)
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    H.Sort();
                    x1 = H.Make(sum & 63);
                    object x5 = H.Func();
                }
                try
                {
                    try
                    {
                        H.Next();
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                a0 = H.Func();
                                x1 = H.Make(58);
                                continue;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(78));
                                H.Sort();
                            }
                            C0.Touch();
                        }
                        finally
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x1, x1);
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(54))), H.Make(70));
                            }
                            if (H.Rnd(2) == 0)
                            {
                                object x7 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(44));
                                object x8 = H.Make(sum & 63);
                                H.Act();
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(39));
                        C6.Touch();
                    }
                    catch (InvalidOperationException) when (H.Use(a0) != 44)
                    {
                        a0 = H.Pass(a0);
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception) when (H.Use(x1) != 46)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                }
                finally
                {
                    object x9 = (H.Rnd(2) == 0 ? x1 : H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x9);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                object x10 = x1;
            }
            Pair p11 = H.MakePair(H.Make(sum & 63), a0);
            object x12 = Array.Find(H.Pairs, H.Find).Item1;
            GC.Collect();
            x12 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use(x1);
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
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
                    }
                    else
                    {
                        a0 = H.Pass(H.Make(sum & 63));
                    }
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(H.Make(77), H.Make(sum & 63));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Next();
                            return sum;
                        }
                        try
                        {
                            sum = sum * 5 + H.Use2(H.Make(52), H.Make(3));
                            a0 = (H.Rnd(2) == 0 ? H.Make(70) : (H.Rnd(2) == 0 ? H.Make(88) : x2));
                            C6.Touch();
                        }
                        finally
                        {
                            x2 = x1;
                            try
                            {
                                GC.WaitForPendingFinalizers();
                            }
                            finally
                            {
                                Pair p7 = H.MakePair(H.Make(sum & 63), x2);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(a0, x3);
                            }
                            sum = sum * 5 + H.Use(x3);
                        }
                        Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                    }
                    H.Next();
                    Pair p9 = H.MakePair(H.Pass(x2), x2);
                }
                sum = sum * 5 + H.Use2(a0, x1);
                sum = sum * 5 + H.Use(a0);
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                C3.Touch();
                sum = sum * 5 + H.Use2(a0, H.Pass(H.Func()));
            }
            Array.Sort(H.Two, H.Cmp);
            GC.Collect();
            x3 = H.Func();
            H.Next();
            Pair p10 = H.MakePair(a0, x3);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x3);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                H.Direct();
                sum = sum * 5 + H.Use(x3);
            }
            catch (InvalidOperationException) when (H.Use(x2) != 3)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                sum = sum * 5 + H.Use2(x2, H.Pass(H.Pass(H.Pass(H.Make(23)))));
            }
            Array.Sort(H.Two, H.Cmp);
            try
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(5) : H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(21)))), null);
                    try
                    {
                        object x6 = H.Make(51);
                        H.Next();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use2(x2, x3);
                        sum = sum * 5 + H.Use(a0);
                    }
                    C7.Touch();
                }
            }
            catch (E2)
            {
                if (H.Rnd(2) == 0)
                {
                    GC.WaitForPendingFinalizers();
                }
                else
                {
                    H.Next();
                }
                x1 = H.Func();
                sum = sum * 5 + H.Use(x1);
            }
            try
            {
                H.Direct();
                H.Next();
            }
            catch (InvalidOperationException)
            {
                x3 = H.Make(82);
                sum = sum * 5 + H.Use2(H.Make(28), H.Func());
                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(40) : H.Pass(H.Func())));
                throw;
            }
            catch (Exception)
            {
                x1 = null;
                sum = sum * 5 + H.Use(a0);
            }
            H.Sort();
            x2 = a0;
            GC.Collect();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                GC.WaitForPendingFinalizers();
                Pair p5 = H.MakePair(H.Make(sum & 63), x1);
            }
            catch (E2)
            {
                GC.Collect();
                sum = sum * 5 + H.Use2(x2, H.Make(40));
            }
            Array.Sort(H.Two, H.Cmp);
            try
            {
                try
                {
                    object x6 = H.Make(29);
                    H.Direct();
                }
                catch (E1) when (H.Use(a0) != 40)
                {
                    x1 = x3;
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        H.Direct();
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            object x9 = a0;
                            x3 = H.Make(15);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                    }
                    sum = sum * 5 + H.Use2(a0, x3);
                }
                H.Direct();
                GC.WaitForPendingFinalizers();
            }
            catch (Exception) when (H.Use(x3) != 17)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(x3, H.Pass(H.Pass(H.Make(32))));
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            C12.Touch();
            object x10 = x2;
            x1 = H.Pass(x3);
            x2 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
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
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                sum = sum * 5 + H.Use(x2);
                                object x6 = H.Make(84);
                                sum = sum * 5 + H.Use2(H.Make(62), H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x6);
                                H.Act();
                            }
                            break;
                        }
                        H.Next();
                    }
                    finally
                    {
                        object x7 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(28) : x1), H.Func());
                    }
                    C10.Touch();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(x3);
                    a0 = H.Pass(H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x1);
                }
                H.Act();
                try
                {
                    sum = sum * 5 + H.Use(x2);
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                Pair p9 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? H.Make(9) : H.Make(sum & 63))), x3);
                                H.Next();
                            }
                            finally
                            {
                                object x10 = a0;
                                sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Make(96) : a0));
                            }
                            H.Sort();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2) when (H.Use(x2) != 49)
                        {
                            Pair p11 = H.MakePair((H.Rnd(2) == 0 ? H.Make(11) : null), x3);
                            C6.Touch();
                            sum = sum * 5 + H.Use(a0);
                        }
                        x3 = H.Make(49);
                    }
                    H.Next();
                }
                catch (InvalidOperationException)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    x1 = H.Make(23);
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Act();
            }
            catch (Exception)
            {
                object x12 = x1;
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(12));
            }
            H.Next();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x3);
            H.Next();
            H.Next();
            x2 = H.Pass(H.Make(36));
            sum = sum * 5 + H.Use2(x2, H.Func());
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
            x1 = H.Make(2);
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                    H.Next();
                    try
                    {
                        sum = sum * 5 + H.Use2(x1, x2);
                    }
                    catch (E1) when (H.Use(x1) != 3)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                C14.Touch();
                                sum = sum * 5 + H.Use2(x2, H.Make(97));
                                object x4 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                            }
                            else
                            {
                                x1 = x2;
                                H.Direct();
                            }
                            H.Direct();
                            H.Direct();
                        }
                        catch (InvalidOperationException)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x5 = x2;
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                                break;
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        sum = sum * 5 + H.Use2(x1, H.Make(5));
                    }
                    catch (Exception)
                    {
                        a0 = H.Func();
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            x1 = H.Make(84);
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                object x8 = a0;
                                sum = sum * 5 + H.Use(a0);
                                H.Act();
                                a0 = x2;
                            }
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Sort();
                }
                else
                {
                    if (H.Rnd(2) == 0)
                    {
                        Pair p9 = H.MakePair(H.Make(94), x2);
                        continue;
                    }
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        H.Direct();
                    }
                    catch (InvalidOperationException) when (H.Use(x1) != 37)
                    {
                        x2 = H.Make(sum & 63);
                        H.Next();
                        sum = sum * 5 + H.Use2(H.Make(80), H.Make(sum & 63));
                    }
                    catch (Exception)
                    {
                        x1 = H.Pass(x2);
                        x2 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(63)), H.Make(64));
                        throw;
                    }
                    H.Next();
                }
                object x10 = H.Make(22);
                break;
            }
            GC.Collect();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            try
            {
                object x5 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(77));
                H.Sort();
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                sum = sum * 5 + H.Use(x3);
            }
            H.Direct();
            GC.Collect();
            sum = sum * 5 + H.Use(x2);
            Array.Sort(H.Two, H.Cmp);
            try
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    Array.Sort(H.Two, H.Cmp);
                    H.Sort();
                }
                catch (E2)
                {
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        C7.Touch();
                        object x7 = H.Make(80);
                        object x8 = H.Pass(x7);
                        if (H.Rnd(2) == 0)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            if (H.Rnd(3) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                x1 = H.Make(sum & 63);
                                x2 = H.Make(sum & 63);
                                break;
                            }
                            else
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use2(x3, H.Make(4));
                            }
                            break;
                        }
                        else
                        {
                            object x9 = H.Make(sum & 63);
                        }
                    }
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(x2, x3);
                }
                Array.Sort(H.Two, H.Cmp);
                Pair p10 = H.MakePair(H.Make(19), x3);
                C5.Touch();
            }
            catch (E2)
            {
                object x11 = H.Pass(H.Make(sum & 63));
                x11 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                try
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(74));
                        x3 = x1;
                        H.Next();
                    }
                    finally
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x3);
                    }
                    sum = sum * 5 + H.Use(x1);
                    H.Sort();
                }
                catch (InvalidOperationException)
                {
                    object x12 = H.Func();
                    object x13 = x12;
                    sum = sum * 5 + H.Use2(x1, H.Pass(a0));
                }
                x3 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use2(x1, H.Pass(x3));
            }
            H.Direct();
            sum = sum * 5 + H.Use2(x3, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(3) == 0)
            {
                x2 = H.Pass(H.Func());
            }
            else
            {
                object x4 = H.Make(sum & 63);
            }
            try
            {
                object x5 = H.Make(94);
                if (H.Rnd(3) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        Pair p6 = H.MakePair(null, x1);
                        if (H.Rnd(3) == 0)
                        {
                            p6 = H.MakePair(x5, H.Func());
                            sum = sum * 5 + H.Use(x5);
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x7 = H.Func();
                                object x8 = x2;
                            }
                            catch (E1) when (H.Use(x2) != 2)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(86));
                                sum = sum * 5 + H.Use(p6.B);
                                throw;
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x2);
                                Pair p9 = H.MakePair(H.Make(25), x5);
                                sum = sum * 5 + H.Use2(x5, H.Pass(H.Func()));
                            }
                            return sum;
                        }
                        sum = sum * 5 + H.Use2(H.Make(90), H.Func());
                    }
                    else
                    {
                        for (int i10 = 0; i10 < 2; i10++)
                        {
                            H.Direct();
                            if (H.Rnd(2) == 0)
                            {
                                x5 = H.Make(sum & 63);
                            }
                            else
                            {
                                object x11 = H.Func();
                            }
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(x5);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(x5);
                                x1 = a0;
                            }
                            object x12 = H.Func();
                        }
                        object x13 = (H.Rnd(2) == 0 ? H.Make(99) : x5);
                    }
                    object x14 = H.Pass(H.Make(36));
                    sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Make(48) : H.Make(10)));
                }
                a0 = H.Make(39);
                H.Act();
            }
            catch (InvalidOperationException)
            {
                object x15 = H.Make(9);
                H.Next();
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception) when (H.Use(a0) != 39)
            {
                object x16 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use(a0);
            a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(0));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                sum = sum * 5 + H.Use(x3);
                object x5 = H.Make(30);
                try
                {
                    object x6 = H.Func();
                    sum = sum * 5 + H.Use2(x1, H.Func());
                    sum = sum * 5 + H.Use(x1);
                    H.Next();
                }
                catch (Exception) when (H.Use(x5) != 10)
                {
                    Array.Sort(H.Two, H.Cmp);
                    Pair p7 = H.MakePair(H.Make(sum & 63), a0);
                    sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Func() : H.Func()));
                }
                GC.Collect();
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                H.Direct();
                H.Next();
                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), null);
            }
            catch (Exception)
            {
                H.Act();
                try
                {
                    sum = sum * 5 + H.Use(x2);
                    H.Next();
                    try
                    {
                        sum = sum * 5 + H.Use(x2);
                        GC.Collect();
                        H.Direct();
                        H.Direct();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x2);
                        throw;
                    }
                    catch (Exception)
                    {
                        object x8 = H.Pass(a0);
                        object x9 = H.Pass(x2);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    H.Next();
                    sum = sum * 5 + H.Use(x3);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(H.Make(68), x2);
                    Pair p10 = H.MakePair(H.Make(92), x1);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
                sum = sum * 5 + H.Use(x3);
            }
            H.Sort();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(58)));
            object x11 = H.Make(4);
            H.Next();
            H.Direct();
            Pair p12 = H.MakePair(x3, x11);
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Make(82));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x3);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            x3 = H.Pass(H.Make(32));
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Make(33) : H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Pair p4 = H.MakePair(H.Make(sum & 63), a0);
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(2)), H.Pass(a0));
            for (int i5 = 0; i5 < 3; i5++)
            {
                sum = sum * 5 + H.Use2(H.Make(47), H.Pass(H.Pass(H.Pass(H.Make(60)))));
                try
                {
                    sum = sum * 5 + H.Use2(x2, null);
                    GC.Collect();
                }
                catch (E1)
                {
                    H.Next();
                    object x6 = H.Make(55);
                    sum = sum * 5 + H.Use(x2);
                }
                H.Act();
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63)));
                x2 = H.Make(85);
            }
            x1 = H.Make(64);
            try
            {
                if (H.Rnd(2) == 0)
                {
                    Pair p7 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                    a0 = H.Make(sum & 63);
                    break;
                }
                else
                {
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            x2 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(p4.A);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        object x8 = H.Make(34);
                    }
                    catch (Exception)
                    {
                        object x9 = null;
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                    }
                    H.Direct();
                }
            }
            finally
            {
                x1 = H.Make(98);
                sum = sum * 5 + H.Use2(p4.B, H.Make(19));
                sum = sum * 5 + H.Use(x1);
            }
            object x10 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = x1;
            Pair p6 = H.MakePair(H.Make(sum & 63), x3);
            object x7 = x3;
            try
            {
                x5 = x3;
                sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                object x8 = H.Make(27);
            }
            catch (Exception)
            {
                Pair p9 = H.MakePair(H.Pass(H.Make(sum & 63)), x2);
                sum = sum * 5 + H.Use2(p6.A, Array.Find(H.Pairs, H.Find).Item1);
            }
            H.Next();
            object x10 = H.Make(32);
            sum = sum * 5 + H.Use(a0);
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
