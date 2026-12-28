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
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                x2 = H.Func();
            }
            catch (E1)
            {
                try
                {
                    try
                    {
                        try
                        {
                            for (int i4 = 0; i4 < 3; i4++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                GC.Collect();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x2);
                            }
                        }
                        catch (Exception)
                        {
                            H.Act();
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        if (H.Rnd(3) == 0)
                        {
                            GC.Collect();
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(63));
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : H.Make(80)), x2);
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                            }
                            object x5 = a0;
                        }
                        else
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                x1 = H.Pass(a0);
                                C10.Touch();
                                object x7 = H.Make(sum & 63);
                            }
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    object x8 = H.Make(63);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Act();
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x2);
                a0 = H.Pass(H.Make(40));
                sum = sum * 5 + H.Use(a0);
            }
            C3.Touch();
            sum = sum * 5 + H.Use2(H.Make(7), a0);
            H.Next();
            H.Direct();
            x1 = H.Make(sum & 63);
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
            a0 = H.Make(sum & 63);
            try
            {
                x1 = null;
                sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                x1 = H.Pass(H.Func());
            }
            finally
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x1);
                    object x4 = H.Make(sum & 63);
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        try
                        {
                            GC.Collect();
                            try
                            {
                                H.Next();
                                object x6 = H.Make(49);
                                H.Next();
                            }
                            catch (E2) when (H.Use(x2) != 19)
                            {
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                Pair p7 = H.MakePair(H.Make(97), x1);
                                sum = sum * 5 + H.Use(x4);
                            }
                            catch (Exception)
                            {
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                H.Next();
                                H.Next();
                            }
                            sum = sum * 5 + H.Use2(H.Make(6), null);
                        }
                        GC.Collect();
                        Pair p9 = H.MakePair(x4, x2);
                        if (H.Rnd(2) == 0)
                        {
                            for (int i10 = 0; i10 < 3; i10++)
                            {
                                H.Act();
                                object x11 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Func());
                                sum = sum * 5 + H.Use2(x11, H.Make(sum & 63));
                            }
                            x1 = p9.A;
                            for (int i12 = 0; i12 < 3; i12++)
                            {
                                sum = sum * 5 + H.Use(x4);
                                object x13 = (H.Rnd(2) == 0 ? x4 : H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(53))));
                                C11.Touch();
                                p9 = H.MakePair(a0, H.Make(sum & 63));
                                object x14 = H.Make(sum & 63);
                            }
                        }
                        object x15 = H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(8)) : H.Pass(H.Make(sum & 63))));
                    }
                }
                sum = sum * 5 + H.Use(x2);
            }
            x2 = H.Make(10);
            H.Next();
            object x16 = H.Pass(x2);
            x16 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Pass(H.Make(15));
            x1 = H.Pass(H.Make(63));
            H.Next();
            try
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    sum = sum * 5 + H.Use(x4);
                    object x6 = H.Make(34);
                    object x7 = Array.Find(H.Pairs, H.Find).Item1;
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x2);
                    }
                    x7 = H.Make(21);
                }
            }
            catch (Exception)
            {
                try
                {
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(x4, H.Make(68));
                        for (int i9 = 0; i9 < 2; i9++)
                        {
                            object x10 = null;
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                object x11 = H.Func();
                                sum = sum * 5 + H.Use(x4);
                                x11 = H.Pass(a0);
                                H.Next();
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x4);
                                throw;
                            }
                            H.Next();
                        }
                        for (int i12 = 0; i12 < 3; i12++)
                        {
                            Pair p13 = H.MakePair(H.Make(sum & 63), a0);
                            sum = sum * 5 + H.Use(x4);
                            H.Next();
                        }
                        a0 = H.Make(8);
                    }
                    x4 = Array.Find(H.Pairs, H.Find).Item1;
                    GC.Collect();
                }
                catch (E2)
                {
                    for (int i14 = 0; i14 < 2; i14++)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Func() : a0));
                        sum = sum * 5 + H.Use(x4);
                    }
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                    throw;
                }
                catch (Exception)
                {
                    C2.Touch();
                    sum = sum * 5 + H.Use(x4);
                }
                GC.Collect();
                sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(16)) : H.Make(sum & 63))), H.Pass(H.Make(sum & 63)));
            }
            H.Next();
            H.Next();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            if (H.Rnd(3) == 0)
            {
                try
                {
                    H.Sort();
                    GC.Collect();
                }
                finally
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use2(x3, H.Make(9));
                }
                H.Next();
                break;
            }
            object x5 = H.Pass(H.Make(15));
            object x6 = null;
            x2 = H.Make(37);
            object x7 = H.Make(87);
            object x8 = H.Make(96);
        }
        sum = sum * 5 + H.Use2(x1, H.Make(92));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use2(x1, H.Func());
            }
            catch (E1)
            {
                try
                {
                    for (int i3 = 0; i3 < 2; i3++)
                    {
                        sum = sum * 5 + H.Use(x1);
                        H.Next();
                    }
                    GC.Collect();
                    try
                    {
                        a0 = H.Make(sum & 63);
                    }
                    catch (InvalidOperationException) when (H.Use(a0) != 7)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(a0, a0);
                            C9.Touch();
                        }
                        catch (E1)
                        {
                            for (int i4 = 0; i4 < 3; i4++)
                            {
                                object x5 = H.Make(92);
                                GC.WaitForPendingFinalizers();
                                object x6 = H.Pass(H.Make(80));
                            }
                            sum = sum * 5 + H.Use2(x1, x1);
                            sum = sum * 5 + H.Use2(a0, H.Func());
                        }
                        H.Next();
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                H.Sort();
                            }
                            catch (InvalidOperationException)
                            {
                                object x7 = H.Make(73);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Func());
                            }
                            H.Next();
                            a0 = a0;
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    GC.Collect();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(26)));
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                catch (Exception)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                H.Next();
                H.Act();
                sum = sum * 5 + H.Use2(x1, H.Make(59));
            }
            catch (Exception) when (H.Use(a0) != 60)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(H.Make(37), H.Make(sum & 63));
            }
            Array.Sort(H.Two, H.Cmp);
            object x8 = H.Make(85);
            sum = sum * 5 + H.Use(a0);
            x8 = H.Pass(H.Make(sum & 63));
            a0 = H.Make(9);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Pass(H.Pass(H.Pass(H.Make(12))));
            if (H.Rnd(3) == 0)
            {
                GC.Collect();
                for (int i5 = 0; i5 < 2; i5++)
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x4);
                        a0 = H.Make(sum & 63);
                    }
                    catch (Exception)
                    {
                        object x6 = H.Make(82);
                        sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(43)) : H.Make(1))), x2);
                    }
                    C1.Touch();
                    object x7 = H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63)));
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Func());
                        continue;
                    }
                    else
                    {
                        object x8 = H.Make(81);
                        H.Act();
                    }
                    if (H.Rnd(3) == 0)
                    {
                        Pair p9 = H.MakePair(H.Func(), x1);
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                Pair p10 = H.MakePair(H.Make(sum & 63), p9.B);
                            }
                            catch (E1) when (H.Use(x4) != 7)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x11 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass(H.Make(69)));
                                sum = sum * 5 + H.Use2(x7, H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                x1 = (H.Rnd(2) == 0 ? H.Pass((H.Rnd(2) == 0 ? H.Make(74) : H.Make(33))) : H.Pass(H.Make(sum & 63)));
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x7);
                            }
                            GC.WaitForPendingFinalizers();
                            return sum;
                        }
                        else
                        {
                            x4 = H.Make(sum & 63);
                        }
                    }
                }
            }
            Pair p12 = H.MakePair(a0, x1);
            H.Sort();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(26)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                try
                {
                    H.Act();
                }
                catch (E1) when (H.Use(x2) != 33)
                {
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use2(a0, H.Make(19));
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                Pair p5 = H.MakePair(null, x2);
                                H.Direct();
                            }
                            catch (E2)
                            {
                                GC.Collect();
                                x1 = H.Make(91);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(18), H.Make(sum & 63));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                object x6 = x2;
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Sort();
                            H.Sort();
                        }
                        else
                        {
                            x1 = H.Make(sum & 63);
                        }
                    }
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use2(H.Make(66), a0);
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x2);
                            }
                            sum = sum * 5 + H.Use2(H.Make(36), H.Pass(H.Func()));
                            break;
                        }
                    }
                    catch (E2)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                            }
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(87));
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    if (H.Rnd(3) == 0)
                    {
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Func()), (H.Rnd(2) == 0 ? H.Make(83) : H.Make(sum & 63)));
                            H.Direct();
                        }
                    }
                    sum = sum * 5 + H.Use2(H.Make(6), H.Make(74));
                }
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
            }
            else
            {
                H.Act();
            }
            x2 = H.Make(75);
            sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(98)));
            H.Act();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            x2 = H.Make(82);
            for (int i4 = 0; i4 < 2; i4++)
            {
                if (H.Rnd(2) == 0)
                {
                    GC.Collect();
                }
                C9.Touch();
                H.Sort();
                for (int i5 = 0; i5 < 3; i5++)
                {
                    object x6 = H.Make(46);
                    object x7 = Array.Find(H.Pairs, H.Find).Item1;
                    Pair p8 = H.MakePair(H.Pass(H.Make(sum & 63)), x6);
                }
            }
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.WaitForPendingFinalizers();
            object x5 = H.Make(sum & 63);
            if (H.Rnd(2) == 0)
            {
                C6.Touch();
            }
            try
            {
                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                object x6 = H.Func();
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception) when (H.Use(x1) != 9)
            {
                object x7 = H.Make(50);
                if (H.Rnd(3) == 0)
                {
                    H.Direct();
                    object x8 = Array.Find(H.Pairs, H.Find).Item1;
                    object x9 = H.Make(sum & 63);
                }
                sum = sum * 5 + H.Use2(x1, H.Make(93));
            }
            Array.Sort(H.Two, H.Cmp);
            x5 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : H.Make(74)), x3);
            Array.Sort(H.Two, H.Cmp);
            try
            {
                try
                {
                    H.Sort();
                }
                catch (E1)
                {
                    object x5 = H.Make(99);
                    sum = sum * 5 + H.Use2(x2, H.Make(26));
                }
                catch (Exception)
                {
                    try
                    {
                        H.Direct();
                        H.Next();
                    }
                    finally
                    {
                        Pair p6 = H.MakePair(H.Pass(H.Pass(H.Func())), x2);
                        object x7 = H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(54) : H.Make(sum & 63)) : a0));
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Direct();
                    Pair p8 = H.MakePair(H.Make(sum & 63), x1);
                    sum = sum * 5 + H.Use2(x3, x2);
                }
                H.Next();
                object x9 = H.Pass(H.Make(42));
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception) when (H.Use(a0) != 13)
            {
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                C1.Touch();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(21));
            }
            catch (Exception)
            {
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            if (H.Rnd(2) == 0)
            {
                x1 = Array.Find(H.Pairs, H.Find).Item1;
                Array.Sort(H.Two, H.Cmp);
                for (int i10 = 0; i10 < 3; i10++)
                {
                    try
                    {
                        x3 = x2;
                        H.Next();
                        H.Direct();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? x1 : H.Pass(H.Make(sum & 63))));
                        sum = sum * 5 + H.Use(x2);
                    }
                    object x11 = H.Pass(H.Make(sum & 63));
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                }
            }
            else
            {
                H.Next();
            }
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(a0);
            try
            {
                x1 = x1;
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException)
            {
                try
                {
                    x2 = H.Make(17);
                    GC.WaitForPendingFinalizers();
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            x2 = H.Pass(H.Make(86));
                            H.Direct();
                            if (H.Rnd(3) == 0)
                            {
                                H.Sort();
                                H.Next();
                                GC.Collect();
                            }
                        }
                        catch (Exception) when (H.Use(a0) != 8)
                        {
                            Pair p4 = H.MakePair(H.Make(63), a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        Pair p5 = H.MakePair(a0, x1);
                        H.Direct();
                    }
                    else
                    {
                        object x6 = a0;
                        sum = sum * 5 + H.Use2(x2, H.Make(94));
                    }
                    sum = sum * 5 + H.Use2(x2, H.Make(4));
                }
                H.Direct();
                Pair p7 = H.MakePair(H.Make(sum & 63), x2);
                sum = sum * 5 + H.Use2(H.Make(89), H.Make(sum & 63));
            }
            catch (Exception)
            {
                object x8 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            }
            GC.Collect();
            H.Next();
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Act();
            x2 = x1;
            object x5 = H.Make(sum & 63);
            try
            {
                sum = sum * 5 + H.Use(x1);
                H.Direct();
                GC.Collect();
            }
            finally
            {
                object x6 = H.Pass(H.Make(33));
                sum = sum * 5 + H.Use(x5);
            }
            H.Next();
            x3 = H.Make(sum & 63);
            object x7 = H.Pass(x2);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
                for (int i3 = 0; i3 < 3; i3++)
                {
                    try
                    {
                        try
                        {
                            for (int i4 = 0; i4 < 2; i4++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                                H.Act();
                            }
                            object x5 = H.Make(sum & 63);
                            x1 = H.Pass(H.Make(22));
                            H.Direct();
                        }
                        catch (Exception) when (H.Use(a0) != 6)
                        {
                            object x6 = H.Make(17);
                            x1 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Func()));
                            throw;
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Direct();
                    }
                    catch (Exception) when (H.Use(a0) != 30)
                    {
                        try
                        {
                            try
                            {
                                object x7 = H.Make(sum & 63);
                            }
                            finally
                            {
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            object x8 = H.Func();
                            H.Act();
                        }
                        finally
                        {
                            a0 = H.Make(99);
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(null, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                    }
                    C3.Touch();
                    Pair p9 = H.MakePair(a0, x1);
                    object x10 = H.Make(64);
                }
                a0 = H.Pass(H.Make(sum & 63));
                break;
            }
            H.Next();
            object x11 = H.Make(sum & 63);
            object x12 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(a0);
            x12 = H.Make(sum & 63);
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
            for (int i5 = 0; i5 < 3; i5++)
            {
                H.Next();
                try
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        object x7 = H.Make(sum & 63);
                        try
                        {
                            sum = sum * 5 + H.Use(x7);
                        }
                        catch (Exception)
                        {
                            object x8 = H.Make(40);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(24));
                        }
                        H.Next();
                        object x9 = H.Make(sum & 63);
                        try
                        {
                            x1 = H.Make(19);
                            sum = sum * 5 + H.Use2(x1, H.Make(4));
                            x1 = H.Func();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1) when (H.Use(x7) != 8)
                        {
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass(Array.Find(H.Pairs, H.Find).Item1)), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use2(x7, H.Make(33));
                    }
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
                }
                catch (Exception)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(x2, H.Make(33));
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(69)), H.Make(53));
                }
                object x10 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : x3);
                object x11 = H.Make(sum & 63);
            }
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(21)));
            object x12 = a0;
            object x13 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(H.Pass(H.Func()), Array.Find(H.Pairs, H.Find).Item1);
            C4.Touch();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                x2 = H.Pass((H.Rnd(2) == 0 ? x2 : H.Pass(H.Make(sum & 63))));
                Pair p5 = H.MakePair(H.Make(84), x1);
                sum = sum * 5 + H.Use(a0);
            }
            try
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        GC.WaitForPendingFinalizers();
                    }
                    finally
                    {
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use2(x3, a0);
                            }
                            H.Next();
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                C10.Touch();
                                a0 = a0;
                                x3 = H.Func();
                                H.Sort();
                                Pair p8 = H.MakePair(H.Make(sum & 63), x1);
                            }
                            if (H.Rnd(2) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Next();
                    H.Sort();
                    break;
                }
                Pair p9 = H.MakePair(H.Make(92), x2);
            }
            catch (InvalidOperationException)
            {
                GC.Collect();
                H.Sort();
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                throw;
            }
            catch (Exception)
            {
                Pair p10 = H.MakePair(H.Make(98), x3);
                a0 = H.Pass(H.Make(sum & 63));
                sum = sum * 5 + H.Use(x3);
                throw;
            }
            Array.Sort(H.Two, H.Cmp);
            object x11 = H.Make(54);
            C3.Touch();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.Collect();
            object x5 = H.Pass(x3);
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(83) : H.Make(sum & 63)), x2);
            Pair p6 = H.MakePair(H.Pass(a0), x1);
            if (H.Rnd(2) == 0)
            {
                H.Next();
                for (int i7 = 0; i7 < 3; i7++)
                {
                    x3 = (H.Rnd(2) == 0 ? H.Pass(H.Make(41)) : H.Make(sum & 63));
                    Array.Sort(H.Two, H.Cmp);
                    GC.Collect();
                }
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use2(x5, H.Pass(H.Make(43)));
                    try
                    {
                        GC.Collect();
                        if (H.Rnd(2) == 0)
                        {
                            object x8 = H.Pass(x2);
                            if (H.Rnd(2) == 0)
                            {
                                x8 = H.Make(sum & 63);
                            }
                            sum = sum * 5 + H.Use(a0);
                            break;
                        }
                        H.Next();
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use2(x5, H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        Pair p9 = H.MakePair(x1, x1);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    object x10 = x2;
                }
                else
                {
                    p6 = H.MakePair(p6.B, p6.A);
                    Array.Sort(H.Two, H.Cmp);
                }
            }
            sum = sum * 5 + H.Use(p6.B);
            object x11 = H.Pass(H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                object x5 = H.Make(0);
                object x6 = H.Make(62);
            }
            object x7 = a0;
            object x8 = H.Pass(H.Make(sum & 63));
            H.Next();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(10));
        }
        sum = sum * 5 + H.Use2(H.Pass(x1), null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                x3 = H.Make(27);
                sum = sum * 5 + H.Use2(H.Make(0), a0);
                Pair p6 = H.MakePair(x2, x3);
                x1 = x3;
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(x1);
                }
            }
            if (H.Rnd(2) == 0)
            {
                H.Next();
                sum = sum * 5 + H.Use2(x3, H.Make(38));
                GC.Collect();
            }
            try
            {
                H.Next();
                GC.Collect();
            }
            catch (E1) when (H.Use(x1) != 58)
            {
                Pair p7 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                sum = sum * 5 + H.Use(x3);
                throw;
            }
            GC.WaitForPendingFinalizers();
            try
            {
                object x8 = H.Make(sum & 63);
                Array.Sort(H.Two, H.Cmp);
                object x9 = H.Make(sum & 63);
                H.Direct();
            }
            catch (InvalidOperationException) when (H.Use(x1) != 12)
            {
                try
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        x2 = x2;
                        H.Act();
                    }
                    catch (Exception)
                    {
                        for (int i10 = 0; i10 < 2; i10++)
                        {
                            x2 = Array.Find(H.Pairs, H.Find).Item1;
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                        }
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(45));
                    }
                    H.Next();
                    H.Sort();
                }
                catch (E2) when (H.Use(x1) != 45)
                {
                    H.Act();
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x1);
                    object x11 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                }
                H.Sort();
                H.Sort();
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                throw;
            }
            C11.Touch();
            a0 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(3) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
            else
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            object x5 = a0;
                            if (H.Rnd(2) == 0)
                            {
                                Pair p6 = H.MakePair(x5, x1);
                                sum = sum * 5 + H.Use(x5);
                                H.Direct();
                            }
                            else
                            {
                                H.Sort();
                                H.Direct();
                            }
                            x1 = x5;
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                                C8.Touch();
                            }
                            catch (InvalidOperationException)
                            {
                                Pair p7 = H.MakePair(H.Make(51), x1);
                                sum = sum * 5 + H.Use2(H.Make(17), H.Func());
                            }
                            catch (Exception) when (H.Use(a0) != 51)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x2);
                                throw;
                            }
                            Array.Sort(H.Two, H.Cmp);
                            C9.Touch();
                            sum = sum * 5 + H.Use2(null, H.Make(sum & 63));
                        }
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            a0 = H.Make(5);
                            H.Direct();
                            C7.Touch();
                            H.Next();
                            a0 = H.Make(sum & 63);
                        }
                        sum = sum * 5 + H.Use(a0);
                        continue;
                    }
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                    H.Direct();
                }
                x1 = H.Make(45);
            }
            H.Next();
            Array.Sort(H.Two, H.Cmp);
            GC.Collect();
            object x9 = H.Pass(H.Make(32));
            H.Act();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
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
                        sum = sum * 5 + H.Use(a0);
                        Pair p3 = H.MakePair(a0, a0);
                    }
                    H.Next();
                }
                catch (InvalidOperationException)
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use(x1);
                            H.Next();
                            break;
                        }
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(70));
                        H.Sort();
                    }
                    catch (E1)
                    {
                        a0 = H.Pass(H.Make(66));
                        GC.Collect();
                        sum = sum * 5 + H.Use(x1);
                    }
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(a0);
                }
                GC.WaitForPendingFinalizers();
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(82));
                        Pair p4 = H.MakePair(H.Make(37), a0);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    else
                    {
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            Pair p6 = H.MakePair(H.Make(16), x1);
                            sum = sum * 5 + H.Use(a0);
                            x1 = H.Pass(H.Pass(H.Make(47)));
                            x1 = a0;
                        }
                    }
                    try
                    {
                        Pair p7 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? H.Func() : H.Make(61))), x1);
                        H.Direct();
                    }
                    finally
                    {
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            object x9 = H.Make(sum & 63);
                            for (int i10 = 0; i10 < 2; i10++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                            }
                            object x11 = H.Make(sum & 63);
                        }
                        H.Act();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    H.Direct();
                }
                finally
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(H.Make(87), a0);
                }
                C7.Touch();
            }
            finally
            {
                C3.Touch();
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            Pair p12 = H.MakePair(H.Make(sum & 63), x1);
            a0 = H.Make(61);
            H.Sort();
        }
        sum = sum * 5 + H.Use2(null, (H.Rnd(2) == 0 ? x1 : x1));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                object x4 = H.Make(sum & 63);
                C7.Touch();
            }
            finally
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    sum = sum * 5 + H.Use(a0);
                    object x6 = H.Pass(H.Make(sum & 63));
                    H.Next();
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                }
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(H.Func(), H.Make(93));
            }
            if (H.Rnd(3) == 0)
            {
                x2 = H.Make(sum & 63);
                H.Next();
                x2 = H.Make(42);
            }
            else
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            try
                            {
                                x1 = H.Func();
                                H.Act();
                            }
                            catch (Exception)
                            {
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x2);
                            }
                            if (H.Rnd(2) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(H.Make(57), H.Func());
                            }
                        }
                        sum = sum * 5 + H.Use(x1);
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                    }
                }
                catch (E2) when (H.Use(x2) != 28)
                {
                    sum = sum * 5 + H.Use2(H.Make(20), H.Func());
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(70));
                }
                H.Sort();
            }
            object x9 = H.Make(sum & 63);
            x1 = (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(sum & 63)));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
                if (H.Rnd(3) == 0)
                {
                    object x3 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                    Pair p4 = H.MakePair(H.Func(), a0);
                    break;
                }
            }
            else
            {
                if (H.Rnd(2) == 0)
                {
                    object x5 = H.Func();
                    x1 = H.Make(94);
                    try
                    {
                        Pair p6 = H.MakePair(H.Pass(H.Make(4)), x5);
                    }
                    catch (Exception)
                    {
                        x1 = H.Func();
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Act();
                }
            }
            sum = sum * 5 + H.Use(x1);
            try
            {
                object x7 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x7);
                H.Next();
                H.Direct();
            }
            catch (E1) when (H.Use(x1) != 29)
            {
                for (int i8 = 0; i8 < 3; i8++)
                {
                    Pair p9 = H.MakePair(H.Pass(H.Func()), x1);
                    object x10 = H.Make(25);
                    GC.Collect();
                    sum = sum * 5 + H.Use2(a0, null);
                }
                Pair p11 = H.MakePair(a0, x1);
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            H.Next();
            try
            {
                GC.Collect();
                H.Next();
            }
            finally
            {
                sum = sum * 5 + H.Use(x1);
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(x1, a0);
                        sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), H.Make(4));
                    }
                    object x12 = H.Make(sum & 63);
                    H.Act();
                }
                catch (E1) when (H.Use(a0) != 57)
                {
                    object x13 = H.Make(50);
                    sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(77) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63))));
                    throw;
                }
                GC.Collect();
                sum = sum * 5 + H.Use(a0);
            }
            H.Sort();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x1);
            try
            {
                if (H.Rnd(2) == 0)
                {
                    object x5 = H.Func();
                }
                else
                {
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        if (H.Rnd(2) == 0)
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                Pair p7 = H.MakePair(H.Make(7), a0);
                                a0 = H.Pass(H.Make(57));
                            }
                            H.Act();
                            continue;
                        }
                        C5.Touch();
                    }
                    catch (Exception)
                    {
                        object x8 = H.Func();
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    }
                    H.Direct();
                    Pair p9 = H.MakePair(H.Make(14), x3);
                }
                object x10 = H.Make(80);
                try
                {
                    Pair p11 = H.MakePair(H.Make(sum & 63), x10);
                    H.Direct();
                }
                catch (InvalidOperationException)
                {
                    object x12 = H.Make(sum & 63);
                    try
                    {
                        try
                        {
                            x2 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(95) : H.Func()) : H.Make(14));
                            x12 = H.Make(sum & 63);
                            try
                            {
                                a0 = H.Make(sum & 63);
                                C7.Touch();
                                object x13 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x12);
                                throw;
                            }
                            H.Sort();
                        }
                        finally
                        {
                            x12 = a0;
                            sum = sum * 5 + H.Use(x12);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                    }
                    catch (E1)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), null);
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                GC.WaitForPendingFinalizers();
            }
            catch (E1)
            {
                try
                {
                    object x14 = H.Make(2);
                }
                finally
                {
                    if (H.Rnd(3) == 0)
                    {
                        Pair p15 = H.MakePair(H.Pass(H.Pass(H.Make(sum & 63))), a0);
                        object x16 = H.Make(sum & 63);
                    }
                    else
                    {
                        x1 = H.Func();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    C13.Touch();
                    sum = sum * 5 + H.Use(x3);
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(a0, x2);
            }
            catch (Exception)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(79))), H.Make(60));
                sum = sum * 5 + H.Use(x3);
            }
            GC.Collect();
            Pair p17 = H.MakePair(H.Pass(H.Pass(H.Make(14))), a0);
            H.Next();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                object x4 = H.Pass(H.Make(sum & 63));
                H.Act();
            }
            catch (E2) when (H.Use(x1) != 14)
            {
                object x5 = Array.Find(H.Pairs, H.Find).Item1;
                if (H.Rnd(2) == 0)
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            x5 = H.Make(27);
                            H.Next();
                        }
                        catch (E2)
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                GC.Collect();
                                a0 = H.Func();
                                Pair p7 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass(H.Make(sum & 63)))), x2);
                                Pair p8 = H.MakePair(H.Make(sum & 63), x2);
                            }
                            try
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(x1);
                                Pair p9 = H.MakePair(x2, x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception) when (H.Use(x2) != 25)
                        {
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(x5);
                            sum = sum * 5 + H.Use2(H.Func(), H.Func());
                        }
                        object x10 = H.Make(28);
                    }
                    Pair p11 = H.MakePair(H.Func(), x1);
                }
                else
                {
                    Pair p12 = H.MakePair(H.Pass(H.Make(sum & 63)), x5);
                }
                sum = sum * 5 + H.Use(a0);
            }
            Pair p13 = H.MakePair(a0, x1);
            p13 = H.MakePair(a0, H.Make(77));
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x2 = x2;
            Pair p4 = H.MakePair(a0, a0);
            for (int i5 = 0; i5 < 2; i5++)
            {
                p4 = H.MakePair(x1, p4.A);
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(x2);
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            try
                            {
                                object x7 = a0;
                                Array.Sort(H.Two, H.Cmp);
                                C11.Touch();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                            p4 = H.MakePair(a0, H.Make(35));
                        }
                    }
                    C5.Touch();
                    try
                    {
                        a0 = x1;
                        object x8 = H.Pass(x1);
                        x2 = (H.Rnd(2) == 0 ? H.Make(0) : Array.Find(H.Pairs, H.Find).Item1);
                        H.Act();
                    }
                    catch (E2)
                    {
                        object x9 = H.Make(45);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    C12.Touch();
                }
                catch (Exception) when (H.Use(a0) != 9)
                {
                    H.Direct();
                    object x10 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()) : Array.Find(H.Pairs, H.Find).Item1), H.Func());
                }
                catch (Exception) when (H.Use(p4.B) != 35)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Sort();
                sum = sum * 5 + H.Use(x1);
                x1 = H.Pass(H.Make(73));
                H.Act();
            }
            H.Direct();
            p4 = H.MakePair(p4.A, H.Pass(H.Func()));
        }
        sum = sum * 5 + H.Use(x2);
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
                    x2 = H.Make(sum & 63);
                    try
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x5 = a0;
                                sum = sum * 5 + H.Use(a0);
                                return sum;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                            }
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(x1, H.Make(77));
                            H.Act();
                        }
                        catch (E2)
                        {
                            object x6 = H.Func();
                            object x7 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        catch (Exception) when (H.Use(a0) != 28)
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Sort();
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(25));
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        throw;
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                    object x8 = H.Make(sum & 63);
                }
                GC.Collect();
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(73) : H.Func()));
                sum = sum * 5 + H.Use(x2);
            }
            sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(19) : a0) : H.Make(sum & 63)));
            sum = sum * 5 + H.Use(a0);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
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
                    try
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            try
                            {
                                object x7 = H.Make(sum & 63);
                                GC.Collect();
                                H.Next();
                            }
                            catch (Exception)
                            {
                                a0 = H.Make(26);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            H.Next();
                            H.Next();
                        }
                        Pair p8 = H.MakePair(H.Make(4), x3);
                        object x9 = H.Make(sum & 63);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            GC.Collect();
                            break;
                        }
                        a0 = H.Func();
                        sum = sum * 5 + H.Use2(x3, H.Make(34));
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use2(a0, H.Make(68));
                }
                object x10 = H.Make(sum & 63);
                C1.Touch();
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x2);
            }
            H.Next();
            H.Direct();
            Pair p11 = H.MakePair(H.Func(), x2);
            Pair p12 = H.MakePair(H.Func(), x3);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            x3 = H.Make(sum & 63);
            x2 = H.Make(75);
            try
            {
                if (H.Rnd(3) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                    x3 = a0;
                    return sum;
                }
                H.Next();
            }
            finally
            {
                H.Direct();
                H.Direct();
                sum = sum * 5 + H.Use(x2);
            }
            GC.WaitForPendingFinalizers();
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    object x5 = H.Make(40);
                    H.Sort();
                    break;
                }
                continue;
            }
            else
            {
                H.Direct();
                object x6 = H.Make(sum & 63);
            }
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(a0, x1);
            if (H.Rnd(3) == 0)
            {
                object x4 = a0;
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                x1 = x4;
                break;
            }
            Pair p5 = H.MakePair(H.Func(), a0);
            for (int i6 = 0; i6 < 2; i6++)
            {
                try
                {
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        a0 = (H.Rnd(2) == 0 ? H.Make(61) : H.Make(19));
                        x1 = H.Make(sum & 63);
                        object x8 = a0;
                    }
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            x1 = H.Func();
                            Pair p9 = H.MakePair(H.Pass(H.Pass(H.Make(sum & 63))), a0);
                            sum = sum * 5 + H.Use2(H.Func(), x1);
                            continue;
                        }
                        else
                        {
                            Pair p10 = H.MakePair(H.Make(32), a0);
                        }
                        p3 = H.MakePair(a0, H.Pass(null));
                        try
                        {
                            try
                            {
                                object x11 = H.Pass((H.Rnd(2) == 0 ? H.Make(49) : H.Make(sum & 63)));
                                object x12 = a0;
                                C12.Touch();
                            }
                            catch (E1)
                            {
                                H.Act();
                                Pair p13 = H.MakePair(H.Make(sum & 63), a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                object x14 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(a0) : H.Make(36)), H.Pass(H.Func()));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                object x15 = H.Make(39);
                                sum = sum * 5 + H.Use(p3.A);
                                H.Act();
                            }
                            catch (E1)
                            {
                                Pair p16 = H.MakePair(H.Make(87), x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            GC.WaitForPendingFinalizers();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.Collect();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        object x17 = H.Pass(H.Pass(H.Func()));
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(p5.B);
                    }
                    C3.Touch();
                    H.Sort();
                }
                catch (InvalidOperationException)
                {
                    object x18 = H.Func();
                    sum = sum * 5 + H.Use(p3.B);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(p5.A, H.Make(77));
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                H.Next();
                sum = sum * 5 + H.Use(a0);
                H.Next();
                sum = sum * 5 + H.Use(x1);
            }
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(a0);
            Array.Sort(H.Two, H.Cmp);
            try
            {
                if (H.Rnd(3) == 0)
                {
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                }
                H.Sort();
                H.Next();
            }
            catch (E1) when (H.Use(a0) != 50)
            {
                H.Next();
                object x3 = H.Pass(H.Make(15));
                sum = sum * 5 + H.Use2(H.Make(8), H.Make(sum & 63));
            }
            catch (Exception)
            {
                x1 = H.Make(11);
                C1.Touch();
                sum = sum * 5 + H.Use2(x1, x1);
            }
            H.Sort();
            for (int i4 = 0; i4 < 2; i4++)
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    sum = sum * 5 + H.Use2(x1, H.Make(64));
                    a0 = Array.Find(H.Pairs, H.Find).Item1;
                    H.Direct();
                    sum = sum * 5 + H.Use2(H.Make(48), H.Make(sum & 63));
                    try
                    {
                        a0 = (H.Rnd(2) == 0 ? H.Make(8) : H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                object x6 = H.Make(sum & 63);
                                x1 = a0;
                                x6 = a0;
                            }
                            catch (E1)
                            {
                                a0 = H.Pass(x1);
                                a0 = x1;
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                H.Direct();
                            }
                            break;
                        }
                        GC.Collect();
                    }
                    catch (Exception)
                    {
                        try
                        {
                            x1 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(39) : H.Make(sum & 63)), H.Make(sum & 63));
                            a0 = a0;
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(68));
                        sum = sum * 5 + H.Use2(a0, H.Make(95));
                    }
                    H.Act();
                }
                a0 = H.Make(sum & 63);
                H.Next();
            }
            object x7 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(null));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            a0 = H.Make(sum & 63);
            for (int i4 = 0; i4 < 3; i4++)
            {
                try
                {
                    H.Act();
                }
                finally
                {
                    H.Sort();
                    x1 = x2;
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(54)), H.Make(95));
                }
                GC.WaitForPendingFinalizers();
                H.Direct();
            }
            try
            {
                object x5 = H.Func();
                try
                {
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(x1, H.Make(0));
                            GC.Collect();
                            try
                            {
                                object x6 = (H.Rnd(2) == 0 ? H.Make(35) : H.Make(sum & 63));
                                a0 = H.Make(sum & 63);
                                H.Next();
                            }
                            catch (E1)
                            {
                                H.Act();
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x1, null);
                            }
                        }
                        catch (E1) when (H.Use(x2) != 50)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use2(x5, H.Make(sum & 63));
                        }
                        catch (Exception) when (H.Use(x1) != 48)
                        {
                            object x7 = H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(48)));
                            sum = sum * 5 + H.Use2(x7, x2);
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Act();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(H.Make(3), H.Make(37));
                    }
                    x5 = (H.Rnd(2) == 0 ? H.Make(79) : H.Make(sum & 63));
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x5);
                        GC.WaitForPendingFinalizers();
                    }
                    finally
                    {
                        try
                        {
                            H.Act();
                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                        }
                        catch (Exception)
                        {
                            x1 = H.Func();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), x5);
                            sum = sum * 5 + H.Use2(a0, x5);
                            throw;
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                Pair p8 = H.MakePair(x1, a0);
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                H.Next();
                object x9 = a0;
                sum = sum * 5 + H.Use(x1);
            }
            H.Sort();
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x3);
            Pair p5 = H.MakePair(H.Make(sum & 63), x3);
            try
            {
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        try
                        {
                            try
                            {
                                Pair p6 = H.MakePair(H.Make(9), a0);
                            }
                            catch (Exception)
                            {
                                a0 = p5.B;
                                sum = sum * 5 + H.Use(x3);
                                throw;
                            }
                            C11.Touch();
                            GC.Collect();
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x3);
                        }
                        GC.WaitForPendingFinalizers();
                        H.Direct();
                    }
                    catch (E2) when (H.Use(x2) != 14)
                    {
                        object x7 = H.Func();
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Direct();
                    break;
                }
                else
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                    }
                    finally
                    {
                        try
                        {
                            try
                            {
                                H.Next();
                                p5 = H.MakePair(a0, Array.Find(H.Pairs, H.Find).Item1);
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(a0, H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63)))));
                            }
                            catch (Exception) when (H.Use(p5.B) != 15)
                            {
                                Pair p8 = H.MakePair(H.Func(), x3);
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.Collect();
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use(p5.A);
                            sum = sum * 5 + H.Use2(a0, H.Pass(a0));
                            sum = sum * 5 + H.Use(x2);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                    x2 = H.Make(sum & 63);
                }
                object x9 = Array.Find(H.Pairs, H.Find).Item1;
                GC.Collect();
            }
            finally
            {
                sum = sum * 5 + H.Use2(H.Make(23), H.Func());
                object x10 = H.Make(61);
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            object x11 = H.Func();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            sum = sum * 5 + H.Use(x2);
            try
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    if (H.Rnd(3) == 0)
                    {
                        object x5 = H.Make(sum & 63);
                        H.Direct();
                        object x6 = Array.Find(H.Pairs, H.Find).Item1;
                    }
                    sum = sum * 5 + H.Use(x2);
                    x2 = H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(93) : H.Make(36))));
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x1);
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use(x1);
                        }
                        else
                        {
                            try
                            {
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(a0, H.Make(98));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                object x7 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use2(H.Pass(a0), (H.Rnd(2) == 0 ? H.Make(62) : H.Make(sum & 63)));
                            }
                            H.Next();
                            object x8 = H.Make(6);
                        }
                        Pair p9 = H.MakePair(null, x1);
                        break;
                    }
                    else
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(x2);
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                object x10 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(x10);
            }
            finally
            {
                Pair p11 = H.MakePair(H.Pass(H.Make(13)), x1);
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(a0, H.Func());
            }
            GC.Collect();
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Make(67);
            x1 = H.Pass(H.Pass(H.Make(sum & 63)));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            GC.WaitForPendingFinalizers();
            for (int i4 = 0; i4 < 3; i4++)
            {
                sum = sum * 5 + H.Use2(x1, H.Make(14));
                sum = sum * 5 + H.Use2(x1, a0);
                for (int i5 = 0; i5 < 3; i5++)
                {
                    sum = sum * 5 + H.Use(x2);
                    x2 = H.Make(sum & 63);
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        H.Act();
                        H.Next();
                    }
                    catch (Exception)
                    {
                        object x6 = a0;
                        sum = sum * 5 + H.Use(x2);
                    }
                    object x7 = H.Func();
                }
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
            }
            H.Direct();
            object x8 = H.Make(97);
            H.Next();
        }
        sum = sum * 5 + H.Use2(x2, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(a0);
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        sum = sum * 5 + H.Use(x2);
                        try
                        {
                            try
                            {
                                x3 = H.Make(sum & 63);
                            }
                            catch (Exception)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x3);
                        }
                        C3.Touch();
                    }
                    if (H.Rnd(3) == 0)
                    {
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use2(a0, x2);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), x3);
                            }
                            sum = sum * 5 + H.Use(x2);
                            try
                            {
                                x2 = a0;
                                H.Direct();
                            }
                            finally
                            {
                                x3 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(x2);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        H.Act();
                    }
                    H.Next();
                }
                else
                {
                    try
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use2(H.Make(27), H.Make(sum & 63));
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        object x7 = x1;
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception) when (H.Use(x2) != 19)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            x2 = H.Make(sum & 63);
                            return sum;
                        }
                        else
                        {
                            H.Sort();
                            object x8 = x1;
                        }
                        sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                    }
                    H.Direct();
                    C6.Touch();
                }
            }
            else
            {
                H.Direct();
            }
            GC.Collect();
            H.Sort();
            sum = sum * 5 + H.Use(a0);
            object x9 = H.Make(46);
            sum = sum * 5 + H.Use(x9);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use2(a0, H.Func());
                object x3 = x1;
                Array.Sort(H.Two, H.Cmp);
                H.Act();
            }
            catch (E2) when (H.Use(a0) != 8)
            {
                try
                {
                    a0 = a0;
                    x1 = H.Make(63);
                }
                catch (Exception)
                {
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x1);
                        H.Sort();
                        H.Next();
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use(x1);
                            x1 = H.Make(sum & 63);
                            C5.Touch();
                        }
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            a0 = H.Func();
            sum = sum * 5 + H.Use(a0);
            H.Next();
            H.Next();
            object x6 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(84));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F36(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Pass(H.Pass(H.Pass(H.Make(sum & 63))));
            object x6 = H.Pass(H.Make(sum & 63));
            H.Act();
            for (int i7 = 0; i7 < 3; i7++)
            {
                sum = sum * 5 + H.Use(x3);
                H.Next();
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x5);
                                GC.Collect();
                            }
                            catch (Exception) when (H.Use(x5) != 2)
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x5);
                            }
                            catch (Exception)
                            {
                                x6 = H.Pass(H.Make(25));
                                sum = sum * 5 + H.Use(x3);
                            }
                            x3 = Array.Find(H.Pairs, H.Find).Item1;
                            try
                            {
                                H.Next();
                                x2 = H.Make(sum & 63);
                                H.Direct();
                            }
                            finally
                            {
                                a0 = Array.Find(H.Pairs, H.Find).Item1;
                                object x9 = (H.Rnd(2) == 0 ? H.Make(96) : H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Act();
                        object x10 = H.Make(79);
                    }
                    GC.Collect();
                }
                catch (InvalidOperationException)
                {
                    Array.Sort(H.Two, H.Cmp);
                    GC.Collect();
                    sum = sum * 5 + H.Use2(x2, H.Func());
                }
                H.Next();
            }
            a0 = H.Make(40);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                object x3 = H.Pass(H.Make(48));
                for (int i4 = 0; i4 < 3; i4++)
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(H.Make(66), H.Make(66));
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Sort();
                                Pair p5 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), x1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x3);
                            }
                            continue;
                        }
                    }
                    catch (Exception)
                    {
                        try
                        {
                            try
                            {
                                x3 = H.Make(sum & 63);
                            }
                            finally
                            {
                                object x6 = x1;
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                            }
                            GC.WaitForPendingFinalizers();
                            if (H.Rnd(2) == 0)
                            {
                                H.Sort();
                                x1 = H.Make(86);
                                break;
                            }
                            try
                            {
                                object x7 = Array.Find(H.Pairs, H.Find).Item1;
                                H.Next();
                                H.Sort();
                                H.Next();
                            }
                            catch (E1) when (H.Use(a0) != 2)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), null);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x3);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Act();
                        sum = sum * 5 + H.Use(x3);
                    }
                    a0 = H.Make(22);
                    H.Sort();
                    sum = sum * 5 + H.Use(x1);
                    object x8 = a0;
                }
            }
            sum = sum * 5 + H.Use(a0);
            H.Direct();
            H.Direct();
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    GC.Collect();
                    try
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            Pair p7 = H.MakePair(H.Make(sum & 63), x3);
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(p7.A);
                            if (H.Rnd(3) == 0)
                            {
                                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(a0);
                                x2 = H.Make(sum & 63);
                            }
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(p7.A);
                                H.Act();
                                C6.Touch();
                                continue;
                            }
                            else
                            {
                                object x9 = H.Make(62);
                                x9 = H.Make(64);
                            }
                        }
                        H.Next();
                    }
                    catch (E2) when (H.Use(x2) != 8)
                    {
                        try
                        {
                            GC.WaitForPendingFinalizers();
                            GC.Collect();
                            Array.Sort(H.Two, H.Cmp);
                            H.Act();
                        }
                        catch (E1)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            object x10 = null;
                            sum = sum * 5 + H.Use2(x2, x1);
                            throw;
                        }
                        C6.Touch();
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        C10.Touch();
                        sum = sum * 5 + H.Use2(x2, H.Make(20));
                        throw;
                    }
                    GC.Collect();
                    object x11 = Array.Find(H.Pairs, H.Find).Item1;
                    GC.Collect();
                }
                object x12 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(50)));
            }
            else
            {
                object x13 = H.Make(18);
                Array.Sort(H.Two, H.Cmp);
            }
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(60));
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(a0);
            object x14 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Next();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(a0, H.Make(47));
            object x3 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
            try
            {
                x1 = H.Make(sum & 63);
                x3 = H.Make(34);
                Pair p4 = H.MakePair(x1, x3);
            }
            finally
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    if (H.Rnd(3) == 0)
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x7 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass((H.Rnd(2) == 0 ? H.Make(56) : H.Make(sum & 63))));
                                H.Sort();
                            }
                            finally
                            {
                                x3 = H.Func();
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Direct();
                            Pair p8 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(79))), x3);
                            object x9 = H.Func();
                            Array.Sort(H.Two, H.Cmp);
                            H.Next();
                        }
                    }
                    else
                    {
                        C5.Touch();
                        sum = sum * 5 + H.Use(x3);
                    }
                    sum = sum * 5 + H.Use(a0);
                    a0 = Array.Find(H.Pairs, H.Find).Item1;
                }
                sum = sum * 5 + H.Use2(a0, H.Make(86));
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(23)));
            x3 = H.Make(sum & 63);
            try
            {
                try
                {
                    try
                    {
                        try
                        {
                            Pair p5 = H.MakePair(H.Func(), x3);
                            H.Next();
                        }
                        finally
                        {
                            try
                            {
                                H.Next();
                                H.Direct();
                            }
                            finally
                            {
                                object x6 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x2, a0);
                            }
                            try
                            {
                                H.Sort();
                                H.Act();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException) when (H.Use(x2) != 8)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x1, H.Func());
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                        GC.Collect();
                    }
                    catch (InvalidOperationException) when (H.Use(x2) != 2)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(39)));
                        throw;
                    }
                    catch (Exception) when (H.Use(x1) != 47)
                    {
                        H.Act();
                        sum = sum * 5 + H.Use2(H.Make(95), (H.Rnd(2) == 0 ? H.Make(10) : H.Pass(H.Make(68))));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    x1 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                    object x7 = H.Make(42);
                    GC.Collect();
                }
                catch (InvalidOperationException)
                {
                    GC.Collect();
                    H.Sort();
                    sum = sum * 5 + H.Use2(x1, H.Make(93));
                }
                catch (Exception) when (H.Use(a0) != 24)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x2);
                }
            }
            catch (InvalidOperationException) when (H.Use(a0) != 36)
            {
                C1.Touch();
                object x8 = H.Pass(H.Make(sum & 63));
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception)
            {
                GC.Collect();
                sum = sum * 5 + H.Use(x2);
            }
            H.Next();
            Pair p9 = H.MakePair(H.Func(), x1);
            H.Next();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.Collect();
            for (int i5 = 0; i5 < 2; i5++)
            {
                sum = sum * 5 + H.Use(a0);
                for (int i6 = 0; i6 < 3; i6++)
                {
                    try
                    {
                        H.Next();
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(19), H.Pass(H.Make(55)));
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                x3 = H.Pass(H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                Pair p7 = H.MakePair(H.Func(), x1);
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use(x3);
                            }
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        C11.Touch();
                        GC.Collect();
                    }
                    catch (Exception) when (H.Use(x3) != 33)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                }
            }
            object x8 = H.Make(sum & 63);
            x3 = H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(24)) : H.Func()));
            GC.Collect();
            Pair p9 = H.MakePair(H.Pass(a0), x8);
            sum = sum * 5 + H.Use2(x8, null);
        }
        sum = sum * 5 + H.Use2(x1, H.Make(56));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                H.Sort();
                sum = sum * 5 + H.Use(x1);
                H.Direct();
            }
            catch (E1)
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use(x3);
            }
            GC.Collect();
            GC.Collect();
            for (int i5 = 0; i5 < 2; i5++)
            {
                GC.Collect();
                H.Act();
                H.Direct();
            }
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use2(a0, x1);
            try
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(x3);
                    GC.WaitForPendingFinalizers();
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        x1 = H.Make(60);
                        sum = sum * 5 + H.Use2(H.Pass(x3), H.Make(sum & 63));
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(91)));
                        x1 = H.Pass(H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x3);
                        sum = sum * 5 + H.Use(x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    break;
                }
                H.Next();
                GC.Collect();
            }
            catch (Exception)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), Array.Find(H.Pairs, H.Find).Item1);
            }
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                Array.Sort(H.Two, H.Cmp);
                for (int i5 = 0; i5 < 3; i5++)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(x1, a0);
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            GC.Collect();
                            GC.Collect();
                            if (H.Rnd(2) == 0)
                            {
                                x1 = H.Pass(H.Func());
                                GC.Collect();
                                continue;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(x2, H.Pass(x1));
                            }
                            H.Next();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                x1 = x2;
                                object x6 = H.Make(11);
                                H.Act();
                            }
                            finally
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x7 = a0;
                                sum = sum * 5 + H.Use2(H.Make(90), H.Make(sum & 63));
                            }
                            sum = sum * 5 + H.Use2(x1, H.Make(26));
                        }
                    }
                    try
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            else
                            {
                                H.Act();
                                H.Direct();
                            }
                            Pair p8 = H.MakePair(a0, x1);
                            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                            H.Direct();
                        }
                        catch (E1) when (H.Use(x2) != 24)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
                            throw;
                        }
                        H.Next();
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        x2 = H.Func();
                        H.Direct();
                        sum = sum * 5 + H.Use(x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
            }
            object x9 = H.Pass(H.Make(61));
            sum = sum * 5 + H.Use2(x9, H.Pass(H.Pass(H.Func())));
            H.Sort();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                H.Direct();
            }
            catch (E2) when (H.Use(x1) != 30)
            {
                try
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            x1 = H.Make(sum & 63);
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x7 = x2;
                                object x8 = H.Make(16);
                                H.Direct();
                            }
                            catch (InvalidOperationException)
                            {
                                x3 = H.Pass(null);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(H.Make(36), H.Make(sum & 63));
                            }
                            H.Sort();
                            object x9 = H.Pass(H.Func());
                            if (H.Rnd(3) == 0)
                            {
                                GC.Collect();
                                x3 = H.Pass((H.Rnd(2) == 0 ? H.Func() : H.Func()));
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                        sum = sum * 5 + H.Use(x2);
                        for (int i10 = 0; i10 < 3; i10++)
                        {
                            Pair p11 = H.MakePair(x3, x1);
                            try
                            {
                                H.Act();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                a0 = H.Pass(H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x12 = Array.Find(H.Pairs, H.Find).Item1;
                                p11 = H.MakePair(p11.A, x2);
                                return sum;
                            }
                        }
                        x2 = x3;
                        object x13 = Array.Find(H.Pairs, H.Find).Item1;
                    }
                    object x14 = x2;
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    Pair p15 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                    sum = sum * 5 + H.Use(x3);
                }
                H.Next();
                object x16 = a0;
                sum = sum * 5 + H.Use(a0);
            }
            H.Act();
            Array.Sort(H.Two, H.Cmp);
            H.Direct();
            x3 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Func() : H.Func()));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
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
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (E1) when (H.Use(x2) != 12)
                    {
                        sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(97)));
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            for (int i4 = 0; i4 < 2; i4++)
                            {
                                sum = sum * 5 + H.Use(a0);
                                Pair p5 = H.MakePair((H.Rnd(2) == 0 ? H.Make(82) : null), a0);
                                H.Next();
                                H.Act();
                                Pair p6 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), x1);
                            }
                            sum = sum * 5 + H.Use(x1);
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                object x8 = H.Make(83);
                                H.Act();
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x8);
                                H.Act();
                            }
                            H.Next();
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(x1, a0);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
                    }
                    H.Direct();
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(82));
                            H.Sort();
                        }
                        catch (InvalidOperationException)
                        {
                            object x9 = x2;
                            object x10 = x1;
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            x1 = H.Make(37);
                            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        GC.Collect();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                        throw;
                    }
                    catch (Exception)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Sort();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use2(x1, x1);
                    sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x2);
                }
                Array.Sort(H.Two, H.Cmp);
                object x11 = H.Func();
                H.Next();
            }
            catch (E2) when (H.Use(x1) != 44)
            {
                object x12 = (H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? x2 : H.Make(sum & 63)));
                sum = sum * 5 + H.Use(x1);
            }
            H.Act();
            sum = sum * 5 + H.Use2(H.Make(4), H.Pass(H.Make(20)));
            H.Next();
            H.Next();
            H.Direct();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = a0;
            H.Direct();
            Pair p4 = H.MakePair(H.Make(sum & 63), x1);
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    C5.Touch();
                    object x5 = H.Make(sum & 63);
                    break;
                }
                else
                {
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        try
                        {
                            C1.Touch();
                            sum = sum * 5 + H.Use(x3);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1) when (H.Use(p4.A) != 60)
                        {
                            Pair p7 = H.MakePair(H.Make(sum & 63), x1);
                            sum = sum * 5 + H.Use2(H.Make(97), Array.Find(H.Pairs, H.Find).Item1);
                        }
                        sum = sum * 5 + H.Use2(x3, H.Func());
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                p4 = H.MakePair(p4.A, p4.B);
                                object x8 = x3;
                            }
                            object x9 = H.Make(sum & 63);
                        }
                        catch (InvalidOperationException)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    GC.Collect();
                }
                GC.Collect();
                a0 = H.Make(46);
                return sum;
            }
            else
            {
                for (int i10 = 0; i10 < 3; i10++)
                {
                    object x11 = H.Make(sum & 63);
                    if (H.Rnd(2) == 0)
                    {
                        Pair p12 = H.MakePair(H.Make(sum & 63), x1);
                        object x13 = H.Pass(H.Make(sum & 63));
                    }
                    sum = sum * 5 + H.Use(x1);
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), x3);
                        object x14 = x11;
                    }
                    else
                    {
                        x3 = H.Make(sum & 63);
                        GC.Collect();
                    }
                }
                sum = sum * 5 + H.Use2(x1, H.Make(49));
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            H.Sort();
            if (H.Rnd(2) == 0)
            {
                C14.Touch();
                sum = sum * 5 + H.Use(x1);
                Pair p4 = H.MakePair(H.Make(sum & 63), x1);
            }
            else
            {
                H.Next();
                object x5 = null;
            }
            object x6 = H.Func();
            H.Act();
            for (int i7 = 0; i7 < 3; i7++)
            {
                sum = sum * 5 + H.Use2(x2, a0);
                try
                {
                    sum = sum * 5 + H.Use(x6);
                    x6 = x1;
                    GC.WaitForPendingFinalizers();
                }
                finally
                {
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(75), H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1)));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            object x9 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(x9, H.Make(29));
                        }
                        catch (E1)
                        {
                            Pair p10 = H.MakePair(x1, x1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            C7.Touch();
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(x2, H.Make(40));
                        }
                        H.Next();
                        object x11 = H.Pass(H.Pass(H.Make(sum & 63)));
                        sum = sum * 5 + H.Use(x1);
                        H.Direct();
                    }
                    catch (E2)
                    {
                        C8.Touch();
                        H.Direct();
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                sum = sum * 5 + H.Use(x2);
                H.Act();
                x6 = H.Func();
            }
            a0 = H.Make(61);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x1);
            H.Next();
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(H.Pass(x1), H.Make(47));
        }
        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
            GC.WaitForPendingFinalizers();
            H.Direct();
            H.Next();
            x2 = H.Make(38);
            try
            {
                Array.Sort(H.Two, H.Cmp);
                H.Sort();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1)
            {
                x3 = H.Func();
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    H.Next();
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            H.Direct();
            try
            {
                x2 = H.Func();
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                H.Next();
                H.Act();
                sum = sum * 5 + H.Use2(H.Pass(a0), Array.Find(H.Pairs, H.Find).Item1);
            }
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                Array.Sort(H.Two, H.Cmp);
                for (int i3 = 0; i3 < 3; i3++)
                {
                    sum = sum * 5 + H.Use2(H.Make(96), H.Func());
                    try
                    {
                        object x4 = H.Make(4);
                    }
                    catch (E2)
                    {
                        try
                        {
                            try
                            {
                                object x5 = H.Make(48);
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            try
                            {
                                H.Direct();
                                H.Direct();
                                sum = sum * 5 + H.Use2(a0, H.Pass(H.Func()));
                            }
                            finally
                            {
                                a0 = H.Make(sum & 63);
                                a0 = H.Make(91);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                            H.Next();
                        }
                        catch (E1)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(63));
                                x1 = H.Pass(H.Make(sum & 63));
                                H.Act();
                                H.Act();
                            }
                            finally
                            {
                                x1 = H.Make(sum & 63);
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                            }
                            C2.Touch();
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                                H.Direct();
                            }
                            finally
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                x1 = H.Pass(H.Make(84));
                                object x7 = H.Make(67);
                                H.Act();
                            }
                            finally
                            {
                                x1 = x1;
                                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(79)));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                        object x8 = a0;
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(x1) != 39)
                    {
                        sum = sum * 5 + H.Use(x1);
                        Pair p9 = H.MakePair(H.Make(16), x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Sort();
                    object x10 = H.Pass(H.Make(sum & 63));
                    H.Direct();
                }
                H.Next();
                H.Next();
            }
            finally
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(94));
                H.Next();
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            object x11 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(43)));
            Pair p12 = H.MakePair(H.Func(), x1);
            sum = sum * 5 + H.Use(x11);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x2);
            try
            {
                try
                {
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(x2, a0);
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1) when (H.Use(a0) != 54)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Pass(x1));
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Next();
                            try
                            {
                                object x5 = x1;
                            }
                            finally
                            {
                                Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                                x2 = H.Pass(H.Make(86));
                                sum = sum * 5 + H.Use2(a0, H.Make(60));
                            }
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use(x1);
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        object x8 = H.Make(sum & 63);
                        object x9 = H.Make(sum & 63);
                    }
                }
                finally
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x2);
                        C0.Touch();
                    }
                    finally
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use(x1);
                    }
                    C9.Touch();
                    C10.Touch();
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
            }
            catch (Exception) when (H.Use(a0) != 20)
            {
                H.Next();
                a0 = x2;
                sum = sum * 5 + H.Use2(a0, H.Pass(a0));
            }
            catch (Exception)
            {
                try
                {
                    for (int i10 = 0; i10 < 3; i10++)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(61));
                    }
                    H.Next();
                }
                catch (Exception) when (H.Use(x1) != 5)
                {
                    sum = sum * 5 + H.Use(x1);
                    H.Act();
                    sum = sum * 5 + H.Use(x2);
                }
                H.Sort();
                sum = sum * 5 + H.Use(x2);
            }
            object x11 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x2);
            object x12 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(H.Func(), H.Func());
            x2 = H.Make(sum & 63);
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
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    sum = sum * 5 + H.Use(x1);
                    H.Act();
                    object x6 = H.Make(sum & 63);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use2(H.Func(), H.Make(19));
            }
            H.Sort();
            object x7 = H.Make(sum & 63);
            for (int i8 = 0; i8 < 3; i8++)
            {
                if (H.Rnd(2) == 0)
                {
                    for (int i9 = 0; i9 < 3; i9++)
                    {
                        sum = sum * 5 + H.Use(a0);
                        try
                        {
                            try
                            {
                                object x10 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(78));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x7, H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(0) : H.Make(sum & 63)))));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1) when (H.Use(x2) != 16)
                            {
                                object x11 = a0;
                                H.Act();
                                sum = sum * 5 + H.Use(x2);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Act();
                        }
                        catch (Exception)
                        {
                            object x12 = H.Func();
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        H.Act();
                        sum = sum * 5 + H.Use(x7);
                        x7 = H.Func();
                        sum = sum * 5 + H.Use2(a0, H.Func());
                    }
                }
                sum = sum * 5 + H.Use(x7);
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use(x1);
            object x13 = H.Func();
            object x14 = H.Make(41);
            C13.Touch();
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            C11.Touch();
            if (H.Rnd(2) == 0)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    H.Sort();
                    try
                    {
                        a0 = H.Make(sum & 63);
                        Pair p5 = H.MakePair(H.Pass(H.Func()), x1);
                    }
                    finally
                    {
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(x2, H.Func());
                                object x7 = H.Make(94);
                                sum = sum * 5 + H.Use(x2);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                            if (H.Rnd(3) == 0)
                            {
                                Pair p8 = H.MakePair(H.Func(), a0);
                                H.Direct();
                                H.Direct();
                            }
                            H.Next();
                        }
                        object x9 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : a0);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Act();
                }
                if (H.Rnd(2) == 0)
                {
                    x2 = H.Pass(H.Make(sum & 63));
                    x1 = Array.Find(H.Pairs, H.Find).Item1;
                }
                return sum;
            }
            else
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(50));
            }
            H.Sort();
            H.Next();
            H.Direct();
            Pair p10 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        try
                        {
                            try
                            {
                                x2 = (H.Rnd(2) == 0 ? x2 : x1);
                                object x6 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                Pair p7 = H.MakePair(H.Make(44), a0);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            C13.Touch();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, a0);
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(44));
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(H.Func(), H.Func());
                                object x8 = H.Make(96);
                                sum = sum * 5 + H.Use(x2);
                                throw;
                            }
                            H.Act();
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? null : H.Make(40)));
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.WaitForPendingFinalizers();
                        a0 = H.Pass(H.Make(22));
                    }
                    Pair p9 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : a0), a0);
                }
            }
            catch (Exception)
            {
                x2 = x1;
                GC.Collect();
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x1 : H.Make(sum & 63)), H.Func());
            }
            GC.Collect();
            Array.Sort(H.Two, H.Cmp);
            GC.Collect();
            object x10 = H.Make(47);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(x1) : H.Make(15)), x1);
            for (int i6 = 0; i6 < 3; i6++)
            {
                try
                {
                    sum = sum * 5 + H.Use(x2);
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                H.Next();
                                H.Direct();
                            }
                            catch (E1)
                            {
                                GC.Collect();
                                p5 = H.MakePair(x2, H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(H.Make(19), H.Make(46));
                                throw;
                            }
                            H.Direct();
                            object x8 = H.Func();
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception) when (H.Use(a0) != 59)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception) when (H.Use(x2) != 60)
                            {
                                H.Act();
                                C10.Touch();
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(H.Pass(x3), H.Make(74));
                                x1 = H.Func();
                                sum = sum * 5 + H.Use(x1);
                            }
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, null);
                        }
                        try
                        {
                            try
                            {
                                Pair p9 = H.MakePair(H.Make(46), x1);
                                sum = sum * 5 + H.Use2(x2, H.Func());
                                GC.Collect();
                            }
                            catch (Exception)
                            {
                                object x10 = H.Make(95);
                                sum = sum * 5 + H.Use(x3);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Next();
                        }
                        finally
                        {
                            object x11 = H.Make(sum & 63);
                            object x12 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        GC.Collect();
                        x3 = H.Make(88);
                        try
                        {
                            H.Next();
                            H.Direct();
                        }
                        finally
                        {
                            Pair p13 = H.MakePair(H.Make(sum & 63), x2);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                        }
                        H.Act();
                    }
                }
                catch (E2)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception) when (H.Use(x2) != 43)
                {
                    GC.Collect();
                    x2 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(a0, H.Make(0));
                }
                GC.WaitForPendingFinalizers();
                Pair p14 = H.MakePair(H.Make(58), x3);
                sum = sum * 5 + H.Use(x2);
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use2(x2, H.Make(73));
            }
            Pair p15 = H.MakePair(x3, a0);
            x3 = H.Make(85);
            sum = sum * 5 + H.Use(x1);
            H.Direct();
        }
        sum = sum * 5 + H.Use2(null, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                sum = sum * 5 + H.Use2(H.Make(22), Array.Find(H.Pairs, H.Find).Item1);
            }
            catch (E2)
            {
                try
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
                    H.Direct();
                }
                finally
                {
                    H.Next();
                    sum = sum * 5 + H.Use2(H.Pass(H.Func()), x1);
                }
                GC.Collect();
                try
                {
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception) when (H.Use(a0) != 50)
                {
                    a0 = H.Func();
                    GC.Collect();
                    sum = sum * 5 + H.Use(x2);
                }
                H.Next();
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            catch (Exception)
            {
                try
                {
                    try
                    {
                        try
                        {
                            Pair p4 = H.MakePair(null, x2);
                            H.Act();
                        }
                        catch (Exception)
                        {
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                        GC.WaitForPendingFinalizers();
                        H.Next();
                    }
                    catch (Exception)
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x2);
                                break;
                            }
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        finally
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        Pair p6 = H.MakePair((H.Rnd(2) == 0 ? H.Make(67) : H.Func()), a0);
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    H.Next();
                }
                catch (E2) when (H.Use(a0) != 47)
                {
                    if (H.Rnd(2) == 0)
                    {
                        C8.Touch();
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    H.Sort();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                }
                GC.WaitForPendingFinalizers();
                object x7 = a0;
                sum = sum * 5 + H.Use(a0);
            }
            C14.Touch();
            sum = sum * 5 + H.Use(x1);
            GC.Collect();
            object x8 = Array.Find(H.Pairs, H.Find).Item1;
            x8 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(a0)));
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(a0, x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Act();
            sum = sum * 5 + H.Use(x3);
            x3 = a0;
            H.Sort();
            if (H.Rnd(2) == 0)
            {
                x2 = H.Make(sum & 63);
            }
            else
            {
                object x5 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x3);
            }
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            object x4 = H.Pass(H.Pass(H.Make(88)));
            H.Sort();
            object x5 = H.Make(99);
            sum = sum * 5 + H.Use2(H.Func(), a0);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use2(H.Make(92), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                H.Next();
                for (int i5 = 0; i5 < 2; i5++)
                {
                    x2 = H.Make(sum & 63);
                    try
                    {
                        x1 = H.Make(sum & 63);
                        GC.Collect();
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? null : (H.Rnd(2) == 0 ? H.Make(75) : Array.Find(H.Pairs, H.Find).Item1)));
                        sum = sum * 5 + H.Use(x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Next();
                    a0 = H.Make(58);
                    x1 = H.Func();
                }
            }
            for (int i6 = 0; i6 < 3; i6++)
            {
                try
                {
                    x2 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Make(86), H.Make(5));
                    H.Next();
                }
                catch (Exception)
                {
                    H.Direct();
                    sum = sum * 5 + H.Use(a0);
                }
                GC.Collect();
                C9.Touch();
            }
            sum = sum * 5 + H.Use(x2);
            x2 = H.Pass(H.Make(sum & 63));
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x1);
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
