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
            Pair p4 = H.MakePair(H.Make(84), a0);
            object x5 = H.Make(sum & 63);
            try
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            H.Act();
                            try
                            {
                                a0 = H.Make(sum & 63);
                                H.Direct();
                                H.Sort();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Act();
                            continue;
                        }
                        else
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(5) : H.Make(sum & 63)) : H.Make(sum & 63))), x5);
                            }
                            else
                            {
                                C2.Touch();
                            }
                            try
                            {
                                a0 = H.Make(sum & 63);
                                H.Next();
                            }
                            catch (Exception)
                            {
                                p4 = H.MakePair(p4.B, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                                object x7 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        sum = sum * 5 + H.Use(x5);
                        Pair p8 = H.MakePair(H.Make(2), x2);
                    }
                    finally
                    {
                        for (int i9 = 0; i9 < 3; i9++)
                        {
                            Pair p10 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                            try
                            {
                                H.Direct();
                                C11.Touch();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(p10.B);
                                sum = sum * 5 + H.Use(p4.B);
                            }
                            H.Next();
                            object x11 = H.Make(sum & 63);
                            object x12 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                            x12 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : H.Pass(H.Func()));
                        }
                        sum = sum * 5 + H.Use(x5);
                    }
                    H.Act();
                    GC.WaitForPendingFinalizers();
                }
                H.Next();
            }
            catch (InvalidOperationException)
            {
                object x13 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            }
            H.Next();
            object x14 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
            H.Next();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(H.Make(49), (H.Rnd(2) == 0 ? H.Make(27) : H.Func()));
            if (H.Rnd(3) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
                break;
            }
            try
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                H.Act();
            }
            catch (Exception) when (H.Use(a0) != 10)
            {
                if (H.Rnd(2) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                    H.Sort();
                    C8.Touch();
                    break;
                }
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use2(H.Make(80), H.Make(83));
                throw;
            }
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use2(H.Make(27), Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
            for (int i3 = 0; i3 < 3; i3++)
            {
                sum = sum * 5 + H.Use(a0);
                a0 = H.Func();
                Array.Sort(H.Two, H.Cmp);
            }
            sum = sum * 5 + H.Use2(x1, H.Make(15));
            H.Next();
            try
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(a0);
                Pair p4 = H.MakePair(H.Make(49), a0);
                H.Direct();
            }
            catch (E2)
            {
                object x5 = H.Make(37);
                sum = sum * 5 + H.Use2(x1, H.Make(31));
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(21));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                sum = sum * 5 + H.Use(x2);
                H.Direct();
            }
            finally
            {
                try
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            Pair p4 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(x2) : H.Make(sum & 63)), x1);
                        }
                        else
                        {
                            object x5 = H.Make(39);
                            if (H.Rnd(2) == 0)
                            {
                                object x6 = x2;
                            }
                            else
                            {
                                object x7 = H.Make(6);
                                sum = sum * 5 + H.Use(x7);
                            }
                        }
                        x1 = null;
                        sum = sum * 5 + H.Use(x2);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                                GC.Collect();
                                H.Next();
                            }
                            else
                            {
                                C7.Touch();
                            }
                            H.Direct();
                            H.Direct();
                            H.Sort();
                        }
                        catch (InvalidOperationException)
                        {
                            x2 = H.Make(sum & 63);
                            object x9 = H.Pass(H.Make(sum & 63));
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Act();
                        sum = sum * 5 + H.Use2(x2, a0);
                    }
                    catch (Exception)
                    {
                        Pair p10 = H.MakePair(H.Make(53), a0);
                        sum = sum * 5 + H.Use(x2);
                    }
                    C10.Touch();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    object x11 = x2;
                    x2 = H.Func();
                    sum = sum * 5 + H.Use(x2);
                }
                H.Next();
                sum = sum * 5 + H.Use2(x2, H.Func());
            }
            sum = sum * 5 + H.Use2(x1, null);
            sum = sum * 5 + H.Use(a0);
            Array.Sort(H.Two, H.Cmp);
            x2 = H.Make(sum & 63);
            C11.Touch();
            object x12 = H.Make(86);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            a0 = H.Make(67);
            try
            {
                object x5 = H.Make(73);
                GC.Collect();
            }
            catch (InvalidOperationException)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(H.Make(76), (H.Rnd(2) == 0 ? H.Pass(H.Make(98)) : (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(75))));
                throw;
            }
            Array.Sort(H.Two, H.Cmp);
            try
            {
                object x6 = x3;
            }
            catch (Exception)
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    object x7 = H.Make(44);
                    H.Sort();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(x1, H.Pass(x1));
                    sum = sum * 5 + H.Use(x3);
                }
                H.Next();
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
            }
            H.Act();
            try
            {
                object x8 = H.Make(sum & 63);
                try
                {
                    sum = sum * 5 + H.Use2(x1, x3);
                    H.Next();
                }
                catch (E2) when (H.Use(x8) != 44)
                {
                    object x9 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    H.Act();
                    sum = sum * 5 + H.Use(x2);
                    throw;
                }
                C0.Touch();
            }
            catch (InvalidOperationException)
            {
                try
                {
                    object x10 = H.Pass(H.Make(sum & 63));
                    H.Direct();
                    try
                    {
                        for (int i11 = 0; i11 < 3; i11++)
                        {
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(67)), H.Make(32));
                            GC.Collect();
                            object x12 = x3;
                            sum = sum * 5 + H.Use(x3);
                            object x13 = H.Make(84);
                        }
                        x3 = H.Make(7);
                        GC.Collect();
                    }
                    finally
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use2(a0, H.Make(32));
                        sum = sum * 5 + H.Use2(x10, H.Pass(H.Pass(H.Pass(H.Make(4)))));
                    }
                    GC.Collect();
                    C3.Touch();
                }
                finally
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Act();
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                x2 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use2(x1, H.Make(27));
            }
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
            H.Act();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Direct();
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(x1);
            if (H.Rnd(2) == 0)
            {
                try
                {
                    H.Act();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : null));
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    object x3 = x1;
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Func());
                }
                C13.Touch();
                object x4 = null;
            }
            for (int i5 = 0; i5 < 3; i5++)
            {
                H.Direct();
                GC.Collect();
                C10.Touch();
            }
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                Pair p6 = H.MakePair(H.Make(95), a0);
                try
                {
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                    if (H.Rnd(2) == 0)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use2(null, a0);
                        try
                        {
                            x3 = H.Make(sum & 63);
                            H.Next();
                        }
                        finally
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(x3);
                                H.Next();
                                object x7 = H.Make(48);
                            }
                            else
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Next();
                            }
                            object x8 = H.Make(77);
                            sum = sum * 5 + H.Use2(p6.B, p6.A);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    else
                    {
                        object x9 = H.Make(3);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    H.Next();
                }
                catch (InvalidOperationException)
                {
                    C14.Touch();
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x10 = H.Make(26);
                            }
                            C9.Touch();
                            sum = sum * 5 + H.Use(a0);
                            continue;
                        }
                        x1 = x1;
                        break;
                    }
                    sum = sum * 5 + H.Use2(x1, H.Make(27));
                    throw;
                }
                catch (Exception)
                {
                    object x11 = null;
                    sum = sum * 5 + H.Use(p6.B);
                }
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use(x3);
            }
            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
            sum = sum * 5 + H.Use(x3);
            sum = sum * 5 + H.Use(a0);
            Pair p12 = H.MakePair(H.Make(15), a0);
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(H.Func(), H.Make(85));
        }
        sum = sum * 5 + H.Use2(x3, H.Make(24));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            object x3 = H.Pass(a0);
            for (int i4 = 0; i4 < 3; i4++)
            {
                sum = sum * 5 + H.Use(x1);
                try
                {
                    try
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                C7.Touch();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(28));
                                x1 = H.Pass(H.Func());
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(x3);
                                Pair p5 = H.MakePair(H.Make(sum & 63), a0);
                            }
                            x3 = H.Make(sum & 63);
                            H.Next();
                            H.Next();
                        }
                        catch (E1)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        GC.Collect();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use(x3);
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Func())), x1);
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Direct();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(x1);
                    object x6 = x3;
                    sum = sum * 5 + H.Use(x1);
                }
            }
            Pair p7 = H.MakePair(H.Make(8), a0);
            Pair p8 = H.MakePair(H.Make(75), x1);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(1));
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(x1, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(a0);
            try
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    sum = sum * 5 + H.Use(x1);
                    GC.Collect();
                }
                H.Direct();
                H.Direct();
            }
            finally
            {
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
            }
            H.Next();
            try
            {
                try
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        try
                        {
                            try
                            {
                                GC.Collect();
                                H.Direct();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            C12.Touch();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            object x6 = H.Make(sum & 63);
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                object x7 = null;
                                sum = sum * 5 + H.Use(x2);
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                        GC.WaitForPendingFinalizers();
                        GC.WaitForPendingFinalizers();
                    }
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        a0 = H.Pass(H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                        C2.Touch();
                        C6.Touch();
                        Array.Sort(H.Two, H.Cmp);
                    }
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(x2);
                    Pair p9 = H.MakePair((H.Rnd(2) == 0 ? null : H.Make(sum & 63)), x2);
                    sum = sum * 5 + H.Use2(a0, a0);
                }
                Array.Sort(H.Two, H.Cmp);
                a0 = Array.Find(H.Pairs, H.Find).Item1;
                GC.Collect();
            }
            catch (InvalidOperationException)
            {
                object x10 = H.Pass(H.Make(58));
                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            Pair p11 = H.MakePair(H.Make(86), a0);
            object x12 = H.Pass(a0);
        }
        sum = sum * 5 + H.Use2(x2, H.Make(5));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        object x4 = H.Make(sum & 63);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                        try
                        {
                            H.Next();
                            try
                            {
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(x4);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                x1 = H.Func();
                                sum = sum * 5 + H.Use2(x4, x4);
                            }
                            H.Next();
                        }
                        finally
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Act();
                                object x5 = H.Make(sum & 63);
                            }
                            catch (InvalidOperationException)
                            {
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x4);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            object x6 = H.Make(80);
                            sum = sum * 5 + H.Use(x4);
                        }
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            try
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), x4);
                                Pair p9 = H.MakePair(H.Make(sum & 63), p8.A);
                                H.Next();
                            }
                            finally
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                GC.Collect();
                                a0 = H.Make(sum & 63);
                            }
                            finally
                            {
                                C14.Touch();
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x4);
                            }
                            H.Sort();
                        }
                    }
                    a0 = H.Func();
                    object x10 = H.Make(sum & 63);
                }
            }
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(a0);
            Array.Sort(H.Two, H.Cmp);
            x1 = x1;
            H.Act();
            H.Next();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Direct();
            if (H.Rnd(3) == 0)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    Array.Sort(H.Two, H.Cmp);
                    object x5 = H.Make(sum & 63);
                }
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)));
                        sum = sum * 5 + H.Use(x1);
                    }
                    else
                    {
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.Collect();
                }
                finally
                {
                    H.Direct();
                    x2 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                return sum;
            }
            else
            {
                x2 = a0;
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        object x6 = H.Make(sum & 63);
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x1);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        H.Sort();
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    }
                    H.Sort();
                    x1 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Make(90) : H.Pass(Array.Find(H.Pairs, H.Find).Item1)));
                    continue;
                }
            }
            sum = sum * 5 + H.Use(a0);
            x1 = H.Make(34);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                C5.Touch();
                H.Next();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2)
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x3);
                        continue;
                    }
                    else
                    {
                        GC.Collect();
                    }
                    try
                    {
                        a0 = H.Make(54);
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use(x3);
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(a0, H.Make(98));
                        throw;
                    }
                    GC.Collect();
                    x3 = a0;
                }
                if (H.Rnd(3) == 0)
                {
                    object x7 = H.Make(sum & 63);
                    break;
                }
                else
                {
                    x3 = (H.Rnd(2) == 0 ? H.Make(20) : H.Make(sum & 63));
                }
                sum = sum * 5 + H.Use2(x2, H.Func());
            }
            catch (Exception) when (H.Use(x1) != 36)
            {
                H.Next();
                sum = sum * 5 + H.Use(x2);
            }
            GC.Collect();
            x1 = H.Func();
            sum = sum * 5 + H.Use(a0);
            for (int i8 = 0; i8 < 3; i8++)
            {
                for (int i9 = 0; i9 < 2; i9++)
                {
                    GC.WaitForPendingFinalizers();
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(a0);
                    Array.Sort(H.Two, H.Cmp);
                }
                GC.WaitForPendingFinalizers();
                x3 = H.Make(sum & 63);
            }
            Array.Sort(H.Two, H.Cmp);
            GC.Collect();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                H.Act();
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
                continue;
            }
            else
            {
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use2(a0, x1);
            }
            x3 = H.Pass(H.Make(43));
            try
            {
                if (H.Rnd(2) == 0)
                {
                    object x5 = H.Make(96);
                    Pair p6 = H.MakePair(H.Make(84), x5);
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x1);
                        object x7 = H.Make(28);
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                x5 = Array.Find(H.Pairs, H.Find).Item1;
                                object x9 = x2;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(x5, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Func()));
                            }
                            x1 = H.Pass(H.Make(sum & 63));
                            object x10 = x1;
                            Pair p11 = H.MakePair(H.Make(sum & 63), x2);
                        }
                    }
                    else
                    {
                        Pair p12 = H.MakePair(H.Make(sum & 63), x3);
                    }
                    continue;
                }
                else
                {
                    sum = sum * 5 + H.Use(x2);
                }
                sum = sum * 5 + H.Use2(x1, H.Func());
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                H.Act();
                x3 = H.Make(52);
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            sum = sum * 5 + H.Use2(x3, H.Make(68));
            sum = sum * 5 + H.Use(a0);
            x3 = H.Make(3);
            sum = sum * 5 + H.Use2(H.Pass(H.Make(44)), a0);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Act();
            try
            {
                object x5 = H.Func();
                H.Act();
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use(x2);
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            catch (Exception)
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        x3 = (H.Rnd(2) == 0 ? H.Func() : x3);
                        return sum;
                    }
                    try
                    {
                        try
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Sort();
                            GC.WaitForPendingFinalizers();
                        }
                        catch (Exception) when (H.Use(x2) != 53)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                            H.Act();
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(49));
                        GC.WaitForPendingFinalizers();
                    }
                    catch (E1)
                    {
                        object x7 = H.Pass(a0);
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(H.Make(43), x2);
                        object x8 = H.Make(7);
                        sum = sum * 5 + H.Use2(x2, x1);
                    }
                    GC.Collect();
                    H.Next();
                    H.Next();
                }
                finally
                {
                    C5.Touch();
                    sum = sum * 5 + H.Use2(H.Make(29), H.Make(9));
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use2(a0, x3);
            H.Direct();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                x3 = x2;
                sum = sum * 5 + H.Use(x2);
            }
            H.Next();
            for (int i6 = 0; i6 < 3; i6++)
            {
                try
                {
                    x2 = Array.Find(H.Pairs, H.Find).Item1;
                    try
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                x1 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                                object x7 = H.Make(sum & 63);
                            }
                            H.Next();
                        }
                        catch (E2)
                        {
                            try
                            {
                                object x8 = H.Make(sum & 63);
                                object x9 = H.Make(sum & 63);
                                Pair p10 = H.MakePair(H.Make(55), x9);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), x3);
                                sum = sum * 5 + H.Use(x3);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (InvalidOperationException)
                    {
                        object x11 = (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(0)));
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    H.Direct();
                    H.Sort();
                }
                catch (Exception)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x3);
                }
                x2 = x3;
                object x12 = H.Func();
            }
            x3 = Array.Find(H.Pairs, H.Find).Item1;
            H.Direct();
        }
        sum = sum * 5 + H.Use2(H.Make(68), H.Make(91));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Direct();
            H.Act();
            x1 = H.Pass(H.Make(78));
            object x3 = H.Pass(H.Make(sum & 63));
            try
            {
                sum = sum * 5 + H.Use(a0);
                H.Direct();
                H.Direct();
            }
            catch (E2) when (H.Use(a0) != 17)
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    H.Act();
                }
                finally
                {
                    H.Sort();
                    if (H.Rnd(2) == 0)
                    {
                        object x4 = H.Func();
                    }
                    else
                    {
                        x3 = Array.Find(H.Pairs, H.Find).Item1;
                    }
                    sum = sum * 5 + H.Use(x3);
                }
                H.Direct();
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Func());
            }
            catch (Exception) when (H.Use(a0) != 10)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x1);
            }
            H.Act();
            a0 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : x3);
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    a0 = Array.Find(H.Pairs, H.Find).Item1;
                    x3 = H.Func();
                }
                H.Act();
                GC.Collect();
            }
            catch (E1)
            {
                x1 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : H.Make(sum & 63));
                try
                {
                    Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                    object x7 = x1;
                    x7 = H.Make(sum & 63);
                }
                finally
                {
                    x1 = H.Make(46);
                    object x8 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Sort();
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
        }
        sum = sum * 5 + H.Use2(H.Make(52), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                object x4 = Array.Find(H.Pairs, H.Find).Item1;
            }
            catch (InvalidOperationException)
            {
                Pair p5 = H.MakePair(x1, a0);
                if (H.Rnd(2) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                    if (H.Rnd(3) == 0)
                    {
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            a0 = H.Pass(H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(H.Make(42), H.Make(8));
                        }
                        try
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                object x8 = H.Pass(null);
                                x2 = H.Make(8);
                            }
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                Pair p10 = H.MakePair(H.Make(sum & 63), x1);
                                x2 = H.Make(sum & 63);
                                Pair p11 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), p10.B);
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        finally
                        {
                            object x12 = H.Pass(H.Pass(H.Make(55)));
                            sum = sum * 5 + H.Use(x2);
                        }
                        GC.WaitForPendingFinalizers();
                        try
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x2, H.Make(29));
                            }
                            catch (E1) when (H.Use(x1) != 41)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Make(64), H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x2);
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(p5.A, H.Make(15));
                            }
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(35) : a0), a0);
                            if (H.Rnd(2) == 0)
                            {
                                object x13 = x2;
                                break;
                            }
                            else
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Pair p14 = H.MakePair(H.Make(53), x1);
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E1)
                        {
                            H.Act();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use2(a0, H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : x2)));
                        }
                        GC.WaitForPendingFinalizers();
                    }
                    if (H.Rnd(3) == 0)
                    {
                        x2 = H.Make(75);
                        sum = sum * 5 + H.Use(x2);
                        break;
                    }
                    else
                    {
                        GC.WaitForPendingFinalizers();
                    }
                }
                sum = sum * 5 + H.Use2(a0, H.Pass(x2));
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(x1, H.Make(7));
                sum = sum * 5 + H.Use2(x2, x2);
                throw;
            }
            H.Act();
            object x15 = H.Make(sum & 63);
            object x16 = x1;
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(x15, Array.Find(H.Pairs, H.Find).Item1);
            Pair p17 = H.MakePair(x15, x15);
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63))), a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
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
                    a0 = H.Make(sum & 63);
                    Pair p3 = H.MakePair(H.Make(80), x1);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(96));
                    H.Next();
                }
                catch (Exception) when (H.Use(x1) != 36)
                {
                    try
                    {
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                object x6 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x6);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                            }
                            sum = sum * 5 + H.Use(a0);
                            x1 = H.Make(23);
                        }
                        try
                        {
                            try
                            {
                                a0 = (H.Rnd(2) == 0 ? H.Pass(x1) : H.Make(sum & 63));
                                object x7 = H.Func();
                            }
                            catch (E1) when (H.Use(a0) != 55)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                GC.WaitForPendingFinalizers();
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            Pair p8 = H.MakePair(H.Pass(H.Pass(a0)), x1);
                        }
                        catch (InvalidOperationException)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                                GC.WaitForPendingFinalizers();
                            }
                            finally
                            {
                                H.Act();
                                sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(96) : H.Make(99))), H.Make(79));
                            }
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : Array.Find(H.Pairs, H.Find).Item1), H.Func());
                        }
                        H.Sort();
                        H.Act();
                    }
                    catch (E2)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                a0 = H.Make(60);
                                continue;
                            }
                            sum = sum * 5 + H.Use(x1);
                            continue;
                        }
                        else
                        {
                            object x9 = H.Make(81);
                        }
                        x1 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        throw;
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                H.Next();
                H.Sort();
                sum = sum * 5 + H.Use2(a0, H.Func());
            }
            C11.Touch();
            a0 = H.Func();
            sum = sum * 5 + H.Use(x1);
            a0 = H.Make(15);
            object x10 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass(Array.Find(H.Pairs, H.Find).Item1));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x2);
            GC.WaitForPendingFinalizers();
            Array.Sort(H.Two, H.Cmp);
            H.Direct();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                object x5 = x1;
                try
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        x2 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use(x2);
                            try
                            {
                                x5 = H.Make(sum & 63);
                                H.Direct();
                            }
                            finally
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            H.Next();
                            object x7 = H.Make(sum & 63);
                            continue;
                        }
                        Pair p8 = H.MakePair(H.Make(26), x1);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    try
                    {
                        try
                        {
                            object x9 = H.Pass(H.Make(sum & 63));
                        }
                        catch (E2)
                        {
                            object x10 = H.Make(42);
                            object x11 = x1;
                            sum = sum * 5 + H.Use2(x3, H.Make(62));
                        }
                        catch (Exception) when (H.Use(x1) != 31)
                        {
                            try
                            {
                                x2 = H.Func();
                                Pair p12 = H.MakePair(x1, a0);
                                x2 = H.Pass(H.Make(34));
                                H.Direct();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use2(x5, H.Func());
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            catch (Exception) when (H.Use(x2) != 14)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Act();
                            Pair p13 = H.MakePair(H.Make(sum & 63), x3);
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Next();
                        H.Next();
                    }
                    catch (E1)
                    {
                        x3 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Act();
                }
                catch (Exception) when (H.Use(x2) != 17)
                {
                    object x14 = H.Func();
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
            catch (Exception) when (H.Use(x2) != 25)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
            }
            catch (Exception)
            {
                a0 = H.Make(90);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(65)));
                throw;
            }
            H.Next();
            sum = sum * 5 + H.Use2(x3, H.Make(53));
            Pair p15 = H.MakePair(H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))), x3);
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(48))), H.Make(21));
                x1 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                for (int i3 = 0; i3 < 2; i3++)
                {
                    try
                    {
                        Pair p4 = H.MakePair(H.Make(84), a0);
                        sum = sum * 5 + H.Use(p4.B);
                        if (H.Rnd(3) == 0)
                        {
                            GC.Collect();
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x6 = H.Pass(a0);
                            }
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Sort();
                    }
                    finally
                    {
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x8 = x1;
                                object x9 = H.Pass(H.Make(sum & 63));
                                break;
                            }
                            else
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(a0);
                            }
                            C14.Touch();
                        }
                        sum = sum * 5 + H.Use2(H.Make(11), (H.Rnd(2) == 0 ? H.Make(86) : H.Make(sum & 63)));
                    }
                    H.Direct();
                    Array.Sort(H.Two, H.Cmp);
                }
            }
            catch (E2)
            {
                for (int i10 = 0; i10 < 2; i10++)
                {
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                }
                try
                {
                    H.Direct();
                    GC.Collect();
                }
                catch (E2)
                {
                    try
                    {
                        object x11 = x1;
                        try
                        {
                            try
                            {
                                object x12 = H.Make(sum & 63);
                                H.Direct();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception) when (H.Use(a0) != 52)
                            {
                                object x13 = H.Make(89);
                                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            object x14 = a0;
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception) when (H.Use(a0) != 18)
                        {
                            sum = sum * 5 + H.Use2(x11, H.Make(83));
                            sum = sum * 5 + H.Use(x11);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use2(x1, H.Make(48));
                        H.Next();
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    Pair p15 = H.MakePair(H.Make(87), x1);
                    sum = sum * 5 + H.Use(x1);
                }
                sum = sum * 5 + H.Use2(x1, x1);
            }
            catch (Exception)
            {
                Pair p16 = H.MakePair(a0, x1);
                x1 = H.Func();
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use2(a0, H.Make(99));
            object x17 = H.Make(23);
            sum = sum * 5 + H.Use2(H.Make(78), x1);
            sum = sum * 5 + H.Use(x1);
            H.Direct();
            C14.Touch();
        }
        sum = sum * 5 + H.Use2(a0, H.Make(76));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            C11.Touch();
            try
            {
                Array.Sort(H.Two, H.Cmp);
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(a0);
                        continue;
                    }
                    else
                    {
                        H.Direct();
                        try
                        {
                            H.Direct();
                            Pair p5 = H.MakePair(x2, x3);
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                                a0 = Array.Find(H.Pairs, H.Find).Item1;
                            }
                            catch (InvalidOperationException)
                            {
                                Pair p6 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x3);
                                a0 = (H.Rnd(2) == 0 ? H.Func() : H.Func());
                                sum = sum * 5 + H.Use2(H.Make(18), null);
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E1)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x7 = H.Make(1);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Direct();
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use2(x2, H.Func());
                            }
                            H.Next();
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                x1 = null;
                                H.Next();
                                GC.WaitForPendingFinalizers();
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                }
                catch (InvalidOperationException)
                {
                    object x9 = H.Make(sum & 63);
                    H.Direct();
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    object x10 = H.Func();
                    Pair p11 = H.MakePair(H.Make(sum & 63), x2);
                    sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                }
            }
            catch (InvalidOperationException)
            {
                Pair p12 = H.MakePair(H.Func(), x2);
                x2 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
            }
            C11.Touch();
            Array.Sort(H.Two, H.Cmp);
            object x13 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x3);
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)) : x2), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Pair p4 = H.MakePair(H.Make(72), a0);
            object x5 = H.Make(94);
            x5 = H.Make(24);
            try
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        Pair p6 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass(x1)), x5);
                        continue;
                    }
                    else
                    {
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use(p4.A);
                        }
                        object x8 = H.Make(sum & 63);
                    }
                    sum = sum * 5 + H.Use(p4.A);
                    x5 = H.Make(sum & 63);
                    H.Next();
                }
                catch (InvalidOperationException)
                {
                    x1 = H.Make(65);
                    try
                    {
                        p4 = H.MakePair(x2, (H.Rnd(2) == 0 ? H.Pass((H.Rnd(2) == 0 ? H.Make(52) : H.Make(sum & 63))) : H.Make(45)));
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        try
                        {
                            GC.Collect();
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                x5 = H.Make(sum & 63);
                                x2 = H.Make(sum & 63);
                                C14.Touch();
                            }
                            H.Next();
                        }
                        finally
                        {
                            object x10 = H.Make(sum & 63);
                            if (H.Rnd(3) == 0)
                            {
                                x1 = H.Pass(H.Make(sum & 63));
                                object x11 = x5;
                            }
                            else
                            {
                                x2 = (H.Rnd(2) == 0 ? H.Make(39) : H.Pass(H.Pass(H.Make(sum & 63))));
                                Pair p12 = H.MakePair((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(6) : H.Pass(H.Make(sum & 63))) : Array.Find(H.Pairs, H.Find).Item1), a0);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        if (H.Rnd(3) == 0)
                        {
                            object x13 = H.Func();
                            x1 = H.Func();
                            sum = sum * 5 + H.Use(a0);
                        }
                        else
                        {
                            object x14 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(70));
                            H.Direct();
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception) when (H.Use(a0) != 42)
                    {
                        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        x1 = H.Make(47);
                        sum = sum * 5 + H.Use(x2);
                    }
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(x2);
                }
                object x15 = H.Pass(H.Make(80));
            }
            finally
            {
                H.Direct();
                GC.Collect();
                sum = sum * 5 + H.Use(a0);
            }
            sum = sum * 5 + H.Use(a0);
            object x16 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(a0, H.Make(24));
            sum = sum * 5 + H.Use(a0);
            try
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                try
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use(a0);
                            H.Direct();
                        }
                        catch (E1)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : H.Make(67)), Array.Find(H.Pairs, H.Find).Item1);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            Pair p3 = H.MakePair(H.Make(66), a0);
                            try
                            {
                                H.Act();
                                x1 = H.Make(sum & 63);
                            }
                            catch (E2)
                            {
                                H.Act();
                                C11.Touch();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(51));
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.WaitForPendingFinalizers();
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(a0);
                        H.Sort();
                        sum = sum * 5 + H.Use2(x1, H.Pass(null));
                    }
                    object x4 = Array.Find(H.Pairs, H.Find).Item1;
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass(H.Make(sum & 63)))));
                    sum = sum * 5 + H.Use(x1);
                }
                C5.Touch();
                H.Direct();
            }
            catch (E1) when (H.Use(x1) != 11)
            {
                H.Next();
                object x5 = a0;
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                Pair p6 = H.MakePair(H.Make(23), a0);
                sum = sum * 5 + H.Use2(x1, H.Func());
            }
            Array.Sort(H.Two, H.Cmp);
            object x7 = H.Func();
            sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)) : Array.Find(H.Pairs, H.Find).Item1)), (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : H.Func()));
            object x8 = a0;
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
            Pair p4 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
            if (H.Rnd(3) == 0)
            {
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    if (H.Rnd(2) == 0)
                    {
                        p4 = H.MakePair(x2, x2);
                        continue;
                    }
                }
                catch (Exception)
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                a0 = H.Make(0);
                                object x6 = a0;
                                break;
                            }
                            else
                            {
                                Pair p7 = H.MakePair(H.Make(80), a0);
                                object x8 = H.Make(87);
                            }
                            H.Next();
                        }
                        p4 = H.MakePair(x1, H.Make(sum & 63));
                        x1 = p4.A;
                        H.Next();
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
                H.Next();
                a0 = H.Func();
            }
            sum = sum * 5 + H.Use(x2);
            H.Direct();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            Array.Sort(H.Two, H.Cmp);
            object x4 = H.Make(5);
            try
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        H.Next();
                        H.Direct();
                    }
                    catch (E2) when (H.Use(a0) != 43)
                    {
                        H.Sort();
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            Array.Sort(H.Two, H.Cmp);
                        }
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(22));
                    }
                    H.Direct();
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            Array.Sort(H.Two, H.Cmp);
                        }
                        continue;
                    }
                    else
                    {
                        object x6 = H.Pass(H.Make(28));
                    }
                    continue;
                }
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        object x7 = H.Pass(H.Make(sum & 63));
                        try
                        {
                            Pair p8 = H.MakePair(H.Make(69), x1);
                            x7 = H.Make(sum & 63);
                            GC.Collect();
                        }
                        catch (E1) when (H.Use(x7) != 32)
                        {
                            x1 = H.Make(61);
                            H.Act();
                            sum = sum * 5 + H.Use2(x1, H.Func());
                            throw;
                        }
                        catch (Exception)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                        x2 = x2;
                        H.Direct();
                    }
                    catch (InvalidOperationException) when (H.Use(x2) != 54)
                    {
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x4);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x2);
                }
                else
                {
                    Pair p9 = H.MakePair(H.Make(sum & 63), x2);
                }
                GC.WaitForPendingFinalizers();
            }
            catch (InvalidOperationException)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                H.Direct();
                sum = sum * 5 + H.Use(x4);
            }
            H.Act();
            GC.Collect();
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(a0);
            x1 = null;
            sum = sum * 5 + H.Use(a0);
            try
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    sum = sum * 5 + H.Use(a0);
                    Pair p4 = H.MakePair(H.Func(), a0);
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        sum = sum * 5 + H.Use(x1);
                        Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                        try
                        {
                            H.Sort();
                            if (H.Rnd(3) == 0)
                            {
                                a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(83));
                            }
                            sum = sum * 5 + H.Use(x1);
                            GC.WaitForPendingFinalizers();
                        }
                        catch (InvalidOperationException)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            p6 = H.MakePair(x1, Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        H.Act();
                        try
                        {
                            p6 = H.MakePair(x1, H.Pass(H.Func()));
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x7 = H.Pass(H.Make(25));
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (E1) when (H.Use(x1) != 51)
                            {
                                object x8 = H.Make(sum & 63);
                                Pair p9 = H.MakePair(H.Func(), p4.B);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            H.Sort();
                            GC.Collect();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                x1 = H.Make(69);
                                GC.Collect();
                            }
                            catch (Exception)
                            {
                                H.Act();
                                H.Act();
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.Collect();
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                x1 = H.Make(10);
                                H.Direct();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(a0);
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            throw;
                        }
                        H.Direct();
                    }
                    x1 = a0;
                }
                GC.WaitForPendingFinalizers();
                Pair p10 = H.MakePair(x1, a0);
            }
            catch (E2) when (H.Use(a0) != 12)
            {
                object x11 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            catch (Exception)
            {
                a0 = H.Make(64);
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
            }
            GC.Collect();
            sum = sum * 5 + H.Use(a0);
            x1 = x1;
            H.Next();
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x3);
                }
                else
                {
                    H.Sort();
                }
                sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
                H.Sort();
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use(x1);
                if (H.Rnd(2) == 0)
                {
                    H.Act();
                    object x5 = H.Func();
                    sum = sum * 5 + H.Use(x1);
                }
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            catch (Exception) when (H.Use(x2) != 48)
            {
                try
                {
                    try
                    {
                        x1 = H.Pass(H.Make(sum & 63));
                    }
                    catch (Exception)
                    {
                        H.Direct();
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                a0 = H.Func();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Pass(H.Make(sum & 63))));
                            }
                            if (H.Rnd(2) == 0)
                            {
                                H.Sort();
                            }
                            sum = sum * 5 + H.Use(x1);
                            H.Direct();
                        }
                        finally
                        {
                            C8.Touch();
                            sum = sum * 5 + H.Use2(x2, x1);
                        }
                        H.Act();
                        sum = sum * 5 + H.Use(x2);
                    }
                    C14.Touch();
                    Pair p6 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                    C1.Touch();
                }
                finally
                {
                    object x7 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63)));
                }
                C9.Touch();
                sum = sum * 5 + H.Use2(H.Make(35), x3);
            }
            object x8 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x1);
            H.Next();
            H.Next();
        }
        sum = sum * 5 + H.Use2(x1, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.Collect();
            H.Sort();
            try
            {
                Pair p5 = H.MakePair(H.Make(5), x3);
                H.Sort();
            }
            catch (E1) when (H.Use(x1) != 2)
            {
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
            }
            catch (Exception) when (H.Use(x2) != 30)
            {
                object x6 = (H.Rnd(2) == 0 ? H.Make(70) : H.Pass(H.Make(sum & 63)));
                for (int i7 = 0; i7 < 3; i7++)
                {
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Func());
                        Array.Sort(H.Two, H.Cmp);
                    }
                    H.Next();
                    for (int i9 = 0; i9 < 2; i9++)
                    {
                        H.Next();
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                GC.Collect();
                                continue;
                            }
                            C11.Touch();
                        }
                        catch (E1)
                        {
                            Pair p10 = H.MakePair(H.Make(6), x3);
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    object x11 = H.Make(sum & 63);
                    try
                    {
                        x1 = H.Make(sum & 63);
                    }
                    catch (InvalidOperationException) when (H.Use(x3) != 52)
                    {
                        try
                        {
                            object x12 = H.Pass(H.Pass(H.Make(sum & 63)));
                            try
                            {
                                x6 = H.Pass(x1);
                                GC.WaitForPendingFinalizers();
                            }
                            catch (E1)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x12, H.Make(sum & 63));
                                throw;
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x11);
                            }
                            H.Direct();
                            H.Act();
                        }
                        catch (E2)
                        {
                            x2 = H.Make(18);
                            object x13 = H.Pass(a0);
                            sum = sum * 5 + H.Use(x1);
                        }
                        Pair p14 = H.MakePair((H.Rnd(2) == 0 ? H.Make(77) : (H.Rnd(2) == 0 ? a0 : H.Make(17))), a0);
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    catch (Exception) when (H.Use(x11) != 8)
                    {
                        Pair p15 = H.MakePair(H.Make(sum & 63), a0);
                        sum = sum * 5 + H.Use(x3);
                        sum = sum * 5 + H.Use(x3);
                        throw;
                    }
                }
                sum = sum * 5 + H.Use(x2);
                throw;
            }
            object x16 = H.Func();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Next();
            sum = sum * 5 + H.Use2(H.Make(28), H.Make(sum & 63));
            object x3 = H.Make(88);
            for (int i4 = 0; i4 < 3; i4++)
            {
                H.Next();
                for (int i5 = 0; i5 < 2; i5++)
                {
                    a0 = H.Make(59);
                    if (H.Rnd(3) == 0)
                    {
                        object x6 = H.Make(85);
                        x6 = H.Make(sum & 63);
                        try
                        {
                            try
                            {
                                x6 = H.Func();
                                object x7 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(x1, H.Make(51));
                                GC.Collect();
                            }
                            catch (InvalidOperationException) when (H.Use(x1) != 16)
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use(a0);
                            }
                            C6.Touch();
                            sum = sum * 5 + H.Use(x3);
                            object x8 = H.Func();
                        }
                        catch (E1)
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.Collect();
                        break;
                    }
                    else
                    {
                        a0 = H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : a0));
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                    }
                    x3 = H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(6)) : H.Make(73)));
                    H.Next();
                }
            }
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(65))), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Func();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
            try
            {
                sum = sum * 5 + H.Use2(H.Func(), x3);
                try
                {
                    Pair p6 = H.MakePair(x2, x5);
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        try
                        {
                            x1 = H.Make(18);
                            H.Next();
                            object x8 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : H.Func());
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                x1 = H.Make(sum & 63);
                                H.Direct();
                                x2 = Array.Find(H.Pairs, H.Find).Item1;
                                H.Sort();
                                x2 = H.Make(sum & 63);
                            }
                            sum = sum * 5 + H.Use(x5);
                            throw;
                        }
                        Array.Sort(H.Two, H.Cmp);
                        object x10 = (H.Rnd(2) == 0 ? x3 : H.Make(sum & 63));
                        C3.Touch();
                        sum = sum * 5 + H.Use(x3);
                        sum = sum * 5 + H.Use(p6.A);
                    }
                    H.Direct();
                    H.Next();
                }
                finally
                {
                    H.Direct();
                    sum = sum * 5 + H.Use(x3);
                }
                try
                {
                    x2 = H.Func();
                    object x11 = H.Make(26);
                    a0 = Array.Find(H.Pairs, H.Find).Item1;
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(x3, H.Make(93));
                    sum = sum * 5 + H.Use(x5);
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                object x12 = H.Func();
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(x5, Array.Find(H.Pairs, H.Find).Item1);
            }
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(a0);
            Pair p3 = H.MakePair(H.Make(64), x1);
            try
            {
                sum = sum * 5 + H.Use(x1);
                try
                {
                    sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Func());
                    sum = sum * 5 + H.Use2(x1, H.Make(90));
                    x1 = H.Pass(H.Pass(H.Pass(H.Make(75))));
                    H.Act();
                }
                catch (E1)
                {
                    Pair p4 = H.MakePair(H.Func(), x1);
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                object x5 = H.Make(51);
            }
            catch (E1) when (H.Use(a0) != 7)
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    try
                    {
                        a0 = a0;
                        object x7 = x1;
                        try
                        {
                            try
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), x1);
                                H.Act();
                                H.Act();
                            }
                            finally
                            {
                                x7 = H.Func();
                                sum = sum * 5 + H.Use2(p3.A, x1);
                            }
                            H.Next();
                            object x9 = Array.Find(H.Pairs, H.Find).Item1;
                            C12.Touch();
                        }
                        catch (InvalidOperationException)
                        {
                            object x10 = Array.Find(H.Pairs, H.Find).Item1;
                            sum = sum * 5 + H.Use2(x1, H.Make(50));
                        }
                        catch (Exception) when (H.Use(x7) != 22)
                        {
                            x1 = x1;
                            p3 = H.MakePair(x1, H.Pass(x1));
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.Collect();
                    }
                    finally
                    {
                        GC.WaitForPendingFinalizers();
                        Pair p11 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), x1);
                        sum = sum * 5 + H.Use2(x1, H.Make(34));
                    }
                    H.Next();
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                }
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            object x12 = H.Make(64);
            p3 = H.MakePair(x12, H.Pass(x1));
            x12 = a0;
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            sum = sum * 5 + H.Use(a0);
            a0 = (H.Rnd(2) == 0 ? H.Make(21) : (H.Rnd(2) == 0 ? a0 : (H.Rnd(2) == 0 ? H.Make(41) : H.Make(sum & 63))));
            try
            {
                sum = sum * 5 + H.Use2(x2, H.Make(93));
                H.Direct();
            }
            catch (InvalidOperationException) when (H.Use(x2) != 53)
            {
                if (H.Rnd(2) == 0)
                {
                    Pair p4 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? H.Make(86) : H.Make(sum & 63))), x1);
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        H.Next();
                        H.Next();
                    }
                    finally
                    {
                        object x5 = H.Make(sum & 63);
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                                GC.Collect();
                            }
                            else
                            {
                                a0 = H.Func();
                                H.Act();
                            }
                            Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                            if (H.Rnd(2) == 0)
                            {
                                object x7 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                                x7 = H.Func();
                                H.Sort();
                            }
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        C9.Touch();
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Direct();
                }
                sum = sum * 5 + H.Use2(H.Pass(H.Make(45)), H.Make(36));
                throw;
            }
            catch (Exception)
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            object x8 = H.Make(28);
                            H.Direct();
                        }
                        catch (E2)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            x2 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(42));
                            sum = sum * 5 + H.Use2(H.Pass(H.Pass(a0)), H.Make(94));
                        }
                        C6.Touch();
                        continue;
                    }
                }
                finally
                {
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, a0);
                }
                H.Direct();
                object x9 = H.Func();
                sum = sum * 5 + H.Use(x2);
            }
            Array.Sort(H.Two, H.Cmp);
            H.Next();
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(78)) : H.Func()), H.Make(40));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                C5.Touch();
                for (int i5 = 0; i5 < 3; i5++)
                {
                    H.Direct();
                    x2 = H.Make(32);
                }
                try
                {
                    object x6 = Array.Find(H.Pairs, H.Find).Item1;
                    if (H.Rnd(3) == 0)
                    {
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            H.Sort();
                            try
                            {
                                sum = sum * 5 + H.Use(x3);
                                GC.WaitForPendingFinalizers();
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x8 = x6;
                                sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), Array.Find(H.Pairs, H.Find).Item1);
                            }
                            H.Next();
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                H.Direct();
                                GC.Collect();
                                H.Next();
                                object x10 = H.Func();
                            }
                            sum = sum * 5 + H.Use(x2);
                            if (H.Rnd(2) == 0)
                            {
                                object x11 = H.Make(sum & 63);
                            }
                        }
                    }
                    sum = sum * 5 + H.Use(x1);
                    H.Direct();
                }
                catch (E2)
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Make(13), H.Make(sum & 63));
                        H.Act();
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        H.Act();
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Act();
                    sum = sum * 5 + H.Use(x3);
                }
                catch (Exception)
                {
                    object x12 = H.Make(40);
                    sum = sum * 5 + H.Use2(H.Func(), a0);
                    sum = sum * 5 + H.Use(x3);
                }
                H.Direct();
                break;
            }
            else
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(a0));
                object x13 = H.Make(83);
            }
            H.Sort();
            sum = sum * 5 + H.Use(x3);
            object x14 = x1;
        }
        sum = sum * 5 + H.Use2(x2, H.Make(3));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                H.Next();
                try
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            Pair p5 = H.MakePair(H.Make(sum & 63), x2);
                            continue;
                        }
                        else
                        {
                            try
                            {
                                object x6 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                                object x7 = H.Make(59);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception) when (H.Use(x3) != 42)
                            {
                                x2 = H.Make(6);
                                sum = sum * 5 + H.Use(x3);
                            }
                            H.Direct();
                        }
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x3);
                            x3 = H.Make(63);
                            H.Next();
                        }
                        else
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x3);
                                return sum;
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        object x9 = H.Pass(H.Make(97));
                    }
                    catch (InvalidOperationException)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(x3);
                    }
                    object x10 = null;
                    object x11 = H.Make(sum & 63);
                    C4.Touch();
                }
                catch (Exception) when (H.Use(x3) != 41)
                {
                    sum = sum * 5 + H.Use(a0);
                    C6.Touch();
                    sum = sum * 5 + H.Use(x2);
                }
                object x12 = H.Make(10);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2)
            {
                object x13 = H.Func();
                x13 = H.Func();
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            H.Act();
            object x14 = (H.Rnd(2) == 0 ? a0 : H.Make(40));
            H.Next();
            Pair p15 = H.MakePair(H.Func(), x3);
            H.Sort();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            object x4 = x2;
            H.Next();
            for (int i5 = 0; i5 < 3; i5++)
            {
                try
                {
                    x1 = H.Pass(H.Pass(H.Make(55)));
                    try
                    {
                        object x6 = H.Make(sum & 63);
                        GC.Collect();
                    }
                    catch (E1)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                a0 = H.Make(sum & 63);
                            }
                            finally
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            H.Next();
                        }
                        sum = sum * 5 + H.Use2(H.Pass(x2), null);
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                Pair p7 = H.MakePair(H.Func(), x4);
                                C11.Touch();
                            }
                            catch (E1)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(95))), H.Make(98));
                                sum = sum * 5 + H.Use2(H.Make(54), H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                            }
                            H.Direct();
                            H.Next();
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            break;
                        }
                        else
                        {
                            H.Next();
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(44)));
                                GC.WaitForPendingFinalizers();
                                object x9 = H.Make(sum & 63);
                                a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : x1);
                            }
                        }
                        GC.Collect();
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    H.Next();
                    object x10 = H.Make(sum & 63);
                }
                catch (InvalidOperationException)
                {
                    C9.Touch();
                    H.Direct();
                    sum = sum * 5 + H.Use2(x1, x2);
                }
                H.Next();
                sum = sum * 5 + H.Use(a0);
                C0.Touch();
            }
            object x11 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F36(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            try
            {
                try
                {
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
                    H.Direct();
                }
                catch (E2)
                {
                    object x4 = H.Make(95);
                    if (H.Rnd(3) == 0)
                    {
                        object x5 = H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                        continue;
                    }
                    else
                    {
                        GC.WaitForPendingFinalizers();
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                GC.WaitForPendingFinalizers();
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(x1, H.Make(43));
            }
            catch (Exception)
            {
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                x2 = H.Make(11);
                                sum = sum * 5 + H.Use(a0);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(25));
                                object x7 = H.Make(sum & 63);
                            }
                            H.Direct();
                            object x8 = H.Make(74);
                            C1.Touch();
                            H.Next();
                        }
                        Pair p9 = H.MakePair(H.Make(sum & 63), x1);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1) when (H.Use(a0) != 7)
                    {
                        H.Next();
                        H.Next();
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : x2), Array.Find(H.Pairs, H.Find).Item1);
                    }
                    H.Next();
                    C4.Touch();
                    break;
                }
                sum = sum * 5 + H.Use(a0);
            }
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use2(x1, null);
            sum = sum * 5 + H.Use2(x1, a0);
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Act();
            a0 = H.Func();
            try
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    if (H.Rnd(3) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            object x5 = H.Func();
                            break;
                        }
                        H.Direct();
                    }
                    else
                    {
                        sum = sum * 5 + H.Use(x1);
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                x2 = H.Make(92);
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        if (H.Rnd(3) == 0)
                        {
                            a0 = H.Make(16);
                        }
                        else
                        {
                            object x6 = H.Pass(H.Pass(H.Make(sum & 63)));
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                }
                catch (E2)
                {
                    try
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Direct();
                                H.Next();
                                Pair p7 = H.MakePair(x2, x1);
                                continue;
                            }
                            else
                            {
                                Pair p8 = H.MakePair(H.Pass(a0), a0);
                                p8 = H.MakePair(a0, H.Make(sum & 63));
                            }
                            Pair p9 = H.MakePair(H.Make(46), x1);
                        }
                        catch (E2)
                        {
                            H.Act();
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        GC.Collect();
                        object x10 = null;
                        GC.Collect();
                    }
                    catch (Exception)
                    {
                        x1 = H.Func();
                        sum = sum * 5 + H.Use2(H.Func(), Array.Find(H.Pairs, H.Find).Item1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    Pair p11 = H.MakePair(x1, x1);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    x2 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x2);
                    throw;
                }
                H.Next();
            }
            catch (E1)
            {
                C2.Touch();
                sum = sum * 5 + H.Use2(a0, a0);
                throw;
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(a0);
                Pair p12 = H.MakePair(H.Func(), a0);
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            H.Direct();
            Array.Sort(H.Two, H.Cmp);
            Pair p13 = H.MakePair(H.Make(sum & 63), x2);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                Array.Sort(H.Two, H.Cmp);
                Pair p3 = H.MakePair(H.Make(sum & 63), a0);
                if (H.Rnd(3) == 0)
                {
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        H.Direct();
                        x1 = H.Make(sum & 63);
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(98)), a0);
                            C3.Touch();
                            break;
                        }
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(p3.A);
                            }
                            catch (E1)
                            {
                                x1 = H.Make(sum & 63);
                                Pair p5 = H.MakePair(H.Func(), x1);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(18));
                                throw;
                            }
                            catch (Exception)
                            {
                                H.Next();
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                            H.Next();
                            H.Sort();
                        }
                        catch (E2)
                        {
                            object x6 = H.Make(71);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x1, H.Func());
                            throw;
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    break;
                }
            }
            catch (E2)
            {
                object x7 = H.Pass(H.Make(sum & 63));
                sum = sum * 5 + H.Use(a0);
            }
            H.Act();
            Pair p8 = H.MakePair(H.Make(3), x1);
            p8 = H.MakePair(x1, H.Make(25));
            object x9 = x1;
            H.Sort();
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    sum = sum * 5 + H.Use(x1);
                    try
                    {
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(a0);
                        GC.WaitForPendingFinalizers();
                    }
                    catch (InvalidOperationException) when (H.Use(a0) != 28)
                    {
                        H.Sort();
                        sum = sum * 5 + H.Use2(x2, H.Pass(H.Pass(x2)));
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Act();
                    H.Sort();
                }
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(a0);
                    return sum;
                }
                continue;
            }
            else
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                    sum = sum * 5 + H.Use2(x1, x2);
                    Array.Sort(H.Two, H.Cmp);
                }
            }
            x2 = x1;
            Array.Sort(H.Two, H.Cmp);
            C2.Touch();
            try
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    x2 = a0;
                    object x7 = null;
                    try
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                a0 = null;
                                H.Direct();
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.Collect();
                            C1.Touch();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(x7);
                            x1 = x2;
                            sum = sum * 5 + H.Use(x7);
                        }
                        H.Sort();
                        GC.Collect();
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(85));
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(38)));
                        throw;
                    }
                    GC.Collect();
                    x1 = H.Make(sum & 63);
                }
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception) when (H.Use(a0) != 31)
            {
                object x8 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(H.Make(26), H.Make(sum & 63));
                throw;
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(H.Make(66), H.Func());
                sum = sum * 5 + H.Use(a0);
            }
            a0 = H.Pass(H.Pass(H.Pass(H.Make(70))));
            H.Next();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                H.Sort();
                H.Next();
            }
            catch (E1)
            {
                C13.Touch();
                H.Direct();
                sum = sum * 5 + H.Use2(x1, H.Func());
            }
            catch (Exception)
            {
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        a0 = H.Make(sum & 63);
                        H.Next();
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                x3 = H.Make(44);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                                x1 = H.Make(26);
                                H.Next();
                            }
                            H.Next();
                        }
                        else
                        {
                            a0 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                            GC.Collect();
                        }
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                C6.Touch();
                                H.Next();
                            }
                            C12.Touch();
                        }
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                    }
                    GC.Collect();
                    H.Act();
                    continue;
                }
                else
                {
                    object x8 = H.Make(sum & 63);
                }
                sum = sum * 5 + H.Use(a0);
            }
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            a0 = null;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(x1);
                object x3 = H.Pass(H.Make(sum & 63));
                Array.Sort(H.Two, H.Cmp);
                break;
            }
            else
            {
                H.Next();
            }
            a0 = H.Make(48);
            x1 = H.Make(92);
            x1 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                Pair p3 = H.MakePair(H.Pass(H.Pass(x1)), a0);
                H.Next();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(H.Func(), H.Func());
                throw;
            }
            H.Act();
            for (int i4 = 0; i4 < 3; i4++)
            {
                sum = sum * 5 + H.Use(a0);
                H.Direct();
            }
            object x5 = (H.Rnd(2) == 0 ? H.Make(66) : H.Make(sum & 63));
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(sum & 63);
            x3 = H.Pass(H.Func());
            H.Next();
            Pair p6 = H.MakePair(H.Make(sum & 63), x5);
            try
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(x2, H.Make(19));
                H.Next();
            }
            catch (Exception)
            {
                H.Direct();
                sum = sum * 5 + H.Use(x1);
            }
            x1 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(x1, x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            x1 = H.Pass(H.Make(sum & 63));
            try
            {
                x2 = H.Pass(H.Make(28));
                H.Act();
            }
            finally
            {
                if (H.Rnd(2) == 0)
                {
                    object x5 = H.Make(sum & 63);
                    Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                    sum = sum * 5 + H.Use(x5);
                }
                else
                {
                    H.Next();
                    try
                    {
                        GC.Collect();
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(a0);
                            GC.Collect();
                            object x7 = a0;
                        }
                        object x8 = H.Make(19);
                        H.Direct();
                    }
                    catch (E2)
                    {
                        object x9 = null;
                        sum = sum * 5 + H.Use2(x2, H.Func());
                    }
                    catch (Exception) when (H.Use(x1) != 6)
                    {
                        sum = sum * 5 + H.Use(x2);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Act();
                }
                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : x2));
            }
            sum = sum * 5 + H.Use(a0);
            x3 = H.Make(sum & 63);
            object x10 = H.Make(40);
            H.Next();
            Pair p11 = H.MakePair(H.Func(), x2);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Sort();
            Pair p4 = H.MakePair(H.Make(2), x1);
            Array.Sort(H.Two, H.Cmp);
            try
            {
                object x5 = H.Pass(a0);
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(a0);
            }
            catch (E1)
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(40) : H.Make(sum & 63)), H.Make(sum & 63));
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        a0 = p4.A;
                        try
                        {
                            p4 = H.MakePair(a0, H.Make(93));
                            try
                            {
                                a0 = H.Pass(H.Pass(H.Make(23)));
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                object x7 = H.Func();
                                C2.Touch();
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Act();
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        catch (Exception)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        H.Direct();
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x9 = H.Make(48);
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Make(51), Array.Find(H.Pairs, H.Find).Item1);
                            }
                            catch (Exception)
                            {
                                object x10 = H.Func();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            try
                            {
                                object x11 = H.Make(41);
                                GC.Collect();
                                H.Act();
                            }
                            finally
                            {
                                H.Act();
                                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                            }
                            H.Sort();
                            H.Act();
                            a0 = H.Make(14);
                        }
                        sum = sum * 5 + H.Use2(x1, H.Func());
                    }
                }
                else
                {
                    sum = sum * 5 + H.Use(x2);
                    object x12 = H.Make(59);
                }
                sum = sum * 5 + H.Use2(H.Make(7), H.Make(77));
            }
            H.Next();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Next();
            try
            {
                Pair p3 = H.MakePair(H.Pass(a0), x1);
                H.Act();
                try
                {
                    GC.WaitForPendingFinalizers();
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                                H.Act();
                            }
                            catch (Exception)
                            {
                                object x7 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(a0);
                            }
                            C3.Touch();
                            object x8 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : a0);
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                sum = sum * 5 + H.Use2(x8, H.Func());
                                Array.Sort(H.Two, H.Cmp);
                                x1 = H.Make(42);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                a0 = H.Func();
                                object x9 = H.Make(33);
                                sum = sum * 5 + H.Use2(x1, H.Make(85));
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        H.Sort();
                    }
                }
                finally
                {
                    Pair p10 = H.MakePair(H.Make(sum & 63), x1);
                    p3 = H.MakePair(p3.A, Array.Find(H.Pairs, H.Find).Item1);
                    sum = sum * 5 + H.Use2(a0, H.Func());
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                H.Direct();
                x1 = H.Make(97);
                sum = sum * 5 + H.Use(x1);
            }
            H.Sort();
            H.Act();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            a0 = H.Pass(H.Make(sum & 63));
            sum = sum * 5 + H.Use(a0);
            H.Next();
            Array.Sort(H.Two, H.Cmp);
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    H.Next();
                    if (H.Rnd(3) == 0)
                    {
                        H.Act();
                        if (H.Rnd(2) == 0)
                        {
                            x2 = H.Pass(H.Pass(H.Func()));
                            Pair p4 = H.MakePair(H.Make(sum & 63), x2);
                            if (H.Rnd(2) == 0)
                            {
                                Pair p5 = H.MakePair(x1, a0);
                                object x6 = H.Make(73);
                                a0 = H.Make(sum & 63);
                                break;
                            }
                            return sum;
                        }
                        H.Next();
                    }
                    else
                    {
                        sum = sum * 5 + H.Use(x1);
                    }
                }
                continue;
            }
        }
        sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                sum = sum * 5 + H.Use(x1);
                try
                {
                    object x5 = null;
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            H.Direct();
                        }
                        catch (InvalidOperationException)
                        {
                            x2 = H.Func();
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            object x6 = H.Func();
                            Pair p7 = H.MakePair(H.Pass(x1), x1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use2(H.Make(0), H.Pass(H.Pass(H.Make(sum & 63))));
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        Pair p8 = H.MakePair((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(55) : H.Make(93)) : H.Pass(x5)), x5);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                    }
                    catch (Exception) when (H.Use(a0) != 41)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    x1 = H.Make(52);
                }
                catch (Exception)
                {
                    try
                    {
                        object x9 = H.Pass(H.Pass(x3));
                        x2 = H.Pass(H.Make(71));
                        H.Sort();
                        H.Direct();
                    }
                    catch (InvalidOperationException)
                    {
                        H.Direct();
                        H.Next();
                        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                    throw;
                }
                H.Sort();
            }
            catch (Exception)
            {
                x1 = H.Make(34);
                x1 = H.Make(28);
                sum = sum * 5 + H.Use2(x1, H.Func());
            }
            Pair p10 = H.MakePair(H.Func(), a0);
            object x11 = H.Make(sum & 63);
            object x12 = H.Pass(H.Make(74));
        }
        sum = sum * 5 + H.Use2(x2, H.Make(1));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                H.Act();
                if (H.Rnd(3) == 0)
                {
                    object x5 = H.Make(sum & 63);
                    return sum;
                }
            }
            if (H.Rnd(3) == 0)
            {
                try
                {
                    H.Act();
                    try
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            a0 = H.Pass(x2);
                            object x7 = H.Make(sum & 63);
                        }
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            object x9 = x1;
                            for (int i10 = 0; i10 < 3; i10++)
                            {
                                object x11 = x9;
                                a0 = x2;
                                GC.WaitForPendingFinalizers();
                                a0 = H.Make(sum & 63);
                                Pair p12 = H.MakePair(x1, x1);
                            }
                            try
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(50));
                                H.Direct();
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x9, H.Make(99));
                            }
                            H.Direct();
                            object x13 = H.Func();
                        }
                        C10.Touch();
                    }
                    catch (E2) when (H.Use(x1) != 7)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    catch (Exception)
                    {
                        object x14 = x2;
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.WaitForPendingFinalizers();
                    H.Next();
                }
                catch (E2) when (H.Use(a0) != 58)
                {
                    object x15 = H.Pass(H.Make(sum & 63));
                    Pair p16 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    x1 = x1;
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Sort();
                sum = sum * 5 + H.Use(x2);
                Pair p17 = H.MakePair(H.Make(39), x2);
            }
            else
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
            }
            sum = sum * 5 + H.Use2(x1, H.Make(39));
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x1);
            object x18 = H.Func();
            H.Next();
        }
        sum = sum * 5 + H.Use2(x1, H.Make(75));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(H.Make(44), a0);
            object x6 = H.Make(48);
            Array.Sort(H.Two, H.Cmp);
            for (int i7 = 0; i7 < 2; i7++)
            {
                H.Act();
                try
                {
                    C1.Touch();
                }
                catch (InvalidOperationException)
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x3);
                        if (H.Rnd(2) == 0)
                        {
                            Pair p8 = H.MakePair(H.Make(sum & 63), x3);
                            if (H.Rnd(2) == 0)
                            {
                                object x9 = x1;
                                sum = sum * 5 + H.Use(x6);
                                continue;
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                object x10 = H.Make(81);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                H.Direct();
                                x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                            }
                            GC.Collect();
                        }
                        else
                        {
                            if (H.Rnd(3) == 0)
                            {
                                x2 = H.Pass(H.Make(sum & 63));
                                object x11 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(43) : H.Make(78)) : H.Make(sum & 63)));
                                return sum;
                            }
                        }
                        break;
                    }
                    else
                    {
                        sum = sum * 5 + H.Use(x3);
                    }
                    x1 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    GC.Collect();
                    GC.Collect();
                    sum = sum * 5 + H.Use(a0);
                }
                GC.Collect();
                x6 = H.Make(sum & 63);
                H.Act();
            }
            object x12 = H.Make(sum & 63);
            object x13 = x6;
            H.Sort();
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
            GC.WaitForPendingFinalizers();
            H.Act();
            H.Next();
            try
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(x1);
                        continue;
                    }
                    a0 = H.Make(39);
                    sum = sum * 5 + H.Use(a0);
                    GC.WaitForPendingFinalizers();
                }
                catch (E1)
                {
                    H.Direct();
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                catch (Exception)
                {
                    x1 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
            }
            catch (InvalidOperationException) when (H.Use(x1) != 13)
            {
                H.Direct();
                sum = sum * 5 + H.Use(x2);
            }
            try
            {
                x1 = H.Make(sum & 63);
                try
                {
                    object x4 = H.Pass(H.Make(sum & 63));
                    H.Direct();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(a0);
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(a0);
                        try
                        {
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(85)));
                        }
                        H.Next();
                        H.Next();
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                GC.WaitForPendingFinalizers();
                H.Next();
            }
            finally
            {
                C1.Touch();
                H.Next();
                sum = sum * 5 + H.Use(x2);
            }
            GC.Collect();
            x1 = (H.Rnd(2) == 0 ? H.Make(69) : x1);
        }
        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(sum & 63);
            H.Direct();
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            H.Next();
            H.Next();
        }
        sum = sum * 5 + H.Use2(x1, a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                try
                {
                    x1 = H.Make(sum & 63);
                    H.Direct();
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(x1);
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Make(27), x2);
                            }
                        }
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            sum = sum * 5 + H.Use(x2);
                            a0 = H.Make(45);
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use2(H.Func(), x3);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        continue;
                    }
                    else
                    {
                        x2 = H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                    }
                    H.Direct();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception) when (H.Use(x3) != 2)
                {
                    Array.Sort(H.Two, H.Cmp);
                    x1 = H.Make(28);
                    sum = sum * 5 + H.Use(a0);
                }
                object x7 = H.Pass(H.Pass(H.Pass(H.Make(sum & 63))));
                sum = sum * 5 + H.Use(x7);
                sum = sum * 5 + H.Use(x2);
                H.Act();
            }
            sum = sum * 5 + H.Use(x1);
            x1 = H.Pass(H.Pass(H.Func()));
            Array.Sort(H.Two, H.Cmp);
            a0 = Array.Find(H.Pairs, H.Find).Item1;
            object x8 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
            object x9 = H.Pass(H.Make(35));
        }
        sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                H.Direct();
                Pair p3 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                H.Direct();
            }
            catch (InvalidOperationException) when (H.Use(a0) != 59)
            {
                try
                {
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        x1 = H.Make(sum & 63);
                        x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func());
                        H.Sort();
                    }
                    catch (E2) when (H.Use(a0) != 38)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x1, null);
                    }
                    catch (Exception)
                    {
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            object x5 = H.Make(2);
                            sum = sum * 5 + H.Use(x5);
                            H.Next();
                            x1 = H.Func();
                        }
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                a0 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x1);
                                C4.Touch();
                            }
                            catch (InvalidOperationException)
                            {
                                x1 = H.Make(41);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            a0 = H.Make(69);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                    GC.Collect();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass((H.Rnd(2) == 0 ? H.Func() : x1)));
                    H.Act();
                }
                finally
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Pass(H.Make(33)) : H.Make(13)));
            }
            catch (Exception) when (H.Use(x1) != 45)
            {
                sum = sum * 5 + H.Use(x1);
                Pair p6 = H.MakePair(H.Func(), x1);
                sum = sum * 5 + H.Use2(x1, H.Make(28));
            }
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Pass(H.Make(sum & 63));
            a0 = H.Pass(H.Make(sum & 63));
            a0 = a0;
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use2(H.Func(), a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            a0 = a0;
            for (int i4 = 0; i4 < 2; i4++)
            {
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    object x5 = H.Make(sum & 63);
                    try
                    {
                        Pair p6 = H.MakePair(H.Func(), x5);
                        H.Next();
                    }
                    catch (E2) when (H.Use(x5) != 10)
                    {
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            H.Sort();
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                object x8 = x1;
                                sum = sum * 5 + H.Use(x5);
                            }
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                a0 = H.Func();
                                H.Act();
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.WaitForPendingFinalizers();
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(16));
                            }
                            catch (E1)
                            {
                                Pair p9 = H.MakePair(H.Pass(H.Make(54)), x2);
                                H.Act();
                                sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(86)));
                                throw;
                            }
                            object x10 = H.Make(sum & 63);
                        }
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(22));
                    }
                    GC.WaitForPendingFinalizers();
                    H.Sort();
                }
                finally
                {
                    C11.Touch();
                    GC.Collect();
                    sum = sum * 5 + H.Use2(H.Make(11), H.Make(61));
                }
                H.Next();
                x2 = H.Pass(H.Pass(H.Make(sum & 63)));
                a0 = H.Make(sum & 63);
                object x11 = H.Make(91);
                x1 = H.Func();
            }
            sum = sum * 5 + H.Use(a0);
            x1 = H.Pass(H.Make(19));
            sum = sum * 5 + H.Use2(null, H.Make(sum & 63));
            H.Act();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(53));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.Collect();
            try
            {
                H.Direct();
                object x5 = H.Make(7);
                x5 = x5;
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                H.Next();
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            object x6 = H.Make(62);
            x6 = (H.Rnd(2) == 0 ? H.Pass(H.Make(42)) : H.Make(sum & 63));
            x1 = H.Make(92);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use2(H.Make(75), H.Make(38));
                if (H.Rnd(2) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                    Pair p5 = H.MakePair(H.Make(13), a0);
                }
                break;
            }
            try
            {
                Pair p6 = H.MakePair(H.Func(), x3);
                sum = sum * 5 + H.Use2(p6.A, H.Pass(H.Make(13)));
                H.Direct();
            }
            catch (E2) when (H.Use(x1) != 26)
            {
                try
                {
                    x2 = H.Make(sum & 63);
                }
                catch (E1)
                {
                    try
                    {
                        try
                        {
                            object x7 = (H.Rnd(2) == 0 ? H.Make(25) : H.Make(93));
                            sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        catch (Exception)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            x3 = (H.Rnd(2) == 0 ? H.Pass((H.Rnd(2) == 0 ? H.Make(68) : H.Make(30))) : x1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use(x3);
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                        throw;
                    }
                    catch (Exception)
                    {
                        Pair p8 = H.MakePair(a0, x3);
                        sum = sum * 5 + H.Use(x3);
                    }
                    sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                }
                GC.Collect();
                Pair p9 = H.MakePair(H.Pass(x1), x3);
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use2(H.Make(20), H.Make(sum & 63));
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            x3 = H.Make(84);
            C4.Touch();
            object x10 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                object x3 = H.Pass(x1);
                H.Next();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                if (H.Rnd(3) == 0)
                {
                    x1 = a0;
                    try
                    {
                        H.Act();
                        H.Sort();
                    }
                    finally
                    {
                        a0 = null;
                        sum = sum * 5 + H.Use2(a0, H.Make(79));
                    }
                }
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            try
            {
                Pair p4 = H.MakePair(x1, x1);
                try
                {
                    try
                    {
                        try
                        {
                            C11.Touch();
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x5 = H.Make(77);
                                sum = sum * 5 + H.Use2(H.Make(6), H.Make(sum & 63));
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                x1 = H.Func();
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            H.Sort();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            object x6 = H.Make(84);
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        x1 = x1;
                        H.Direct();
                    }
                    catch (E2) when (H.Use(x1) != 14)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    catch (Exception)
                    {
                        p4 = H.MakePair(x1, H.Make(67));
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    C5.Touch();
                    H.Act();
                }
                catch (Exception)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(x1, H.Make(78));
                    throw;
                }
                H.Next();
            }
            catch (Exception) when (H.Use(x1) != 40)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            C12.Touch();
            H.Direct();
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(x3, x1);
            sum = sum * 5 + H.Use(a0);
            object x6 = H.Func();
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x3);
            p5 = H.MakePair(x2, Array.Find(H.Pairs, H.Find).Item1);
            H.Next();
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
