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
            object x3 = a0;
            try
            {
                H.Next();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(H.Make(17), H.Make(sum & 63));
            }
            H.Act();
            x3 = H.Pass(H.Make(sum & 63));
            GC.Collect();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                Array.Sort(H.Two, H.Cmp);
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        H.Next();
                    }
                    try
                    {
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(x3, H.Make(11));
                        H.Act();
                        H.Act();
                    }
                    catch (Exception)
                    {
                        object x6 = a0;
                        H.Direct();
                        sum = sum * 5 + H.Use(x3);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    GC.WaitForPendingFinalizers();
                }
                catch (Exception)
                {
                    try
                    {
                        try
                        {
                            x1 = H.Make(sum & 63);
                            H.Next();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                H.Act();
                                Array.Sort(H.Two, H.Cmp);
                                H.Sort();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use2(x2, x3);
                            sum = sum * 5 + H.Use2(a0, H.Make(95));
                        }
                        H.Act();
                        H.Direct();
                    }
                    catch (InvalidOperationException)
                    {
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), x2);
                                sum = sum * 5 + H.Use2(x1, H.Func());
                                H.Act();
                                continue;
                            }
                            else
                            {
                                C7.Touch();
                            }
                            x2 = H.Make(92);
                        }
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(25));
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Func());
                        sum = sum * 5 + H.Use(x1);
                    }
                    C5.Touch();
                    object x9 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
            }
            object x10 = (H.Rnd(2) == 0 ? H.Func() : H.Make(76));
            sum = sum * 5 + H.Use(x1);
            object x11 = H.Func();
            H.Next();
        }
        sum = sum * 5 + H.Use2(x1, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            C0.Touch();
            try
            {
                if (H.Rnd(3) == 0)
                {
                    a0 = x1;
                    for (int i3 = 0; i3 < 2; i3++)
                    {
                        x1 = H.Pass(H.Make(7));
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                a0 = a0;
                                GC.Collect();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(x1);
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            H.Next();
                            break;
                        }
                        else
                        {
                            for (int i4 = 0; i4 < 2; i4++)
                            {
                                object x5 = (H.Rnd(2) == 0 ? null : Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(55));
                                Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                                Pair p7 = H.MakePair(x1, x5);
                            }
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        try
                        {
                            try
                            {
                                H.Direct();
                                object x8 = (H.Rnd(2) == 0 ? a0 : H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x8);
                                H.Direct();
                            }
                            finally
                            {
                                object x9 = (H.Rnd(2) == 0 ? x1 : null);
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                        catch (InvalidOperationException) when (H.Use(x1) != 35)
                        {
                            a0 = H.Make(2);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception) when (H.Use(x1) != 44)
                        {
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(29));
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(H.Make(80), H.Make(sum & 63));
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    GC.Collect();
                    return sum;
                }
                else
                {
                    sum = sum * 5 + H.Use(x1);
                    x1 = H.Make(sum & 63);
                }
                Pair p10 = H.MakePair(H.Make(sum & 63), a0);
                C2.Touch();
            }
            catch (Exception)
            {
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(x1, H.Func());
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Pass(H.Make(91))));
            }
            object x11 = a0;
            GC.Collect();
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            for (int i4 = 0; i4 < 2; i4++)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    try
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                                H.Direct();
                                break;
                            }
                            else
                            {
                                x2 = H.Pass(H.Make(sum & 63));
                            }
                            object x6 = H.Make(sum & 63);
                            if (H.Rnd(3) == 0)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(x1, H.Make(10));
                                continue;
                            }
                            else
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Sort();
                            }
                            H.Next();
                        }
                        catch (InvalidOperationException) when (H.Use(x2) != 19)
                        {
                            try
                            {
                                Pair p7 = H.MakePair(H.Make(62), x2);
                                object x8 = H.Make(sum & 63);
                            }
                            catch (E1)
                            {
                                object x9 = Array.Find(H.Pairs, H.Find).Item1;
                                H.Direct();
                                sum = sum * 5 + H.Use(x2);
                                throw;
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                object x10 = H.Pass(H.Pass(H.Make(34)));
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(x2, a0);
                        }
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                    }
                    finally
                    {
                        object x11 = null;
                        H.Direct();
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Act();
                    sum = sum * 5 + H.Use(a0);
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                        break;
                    }
                    else
                    {
                        Pair p12 = H.MakePair(H.Make(30), x2);
                    }
                    a0 = H.Pass(H.Make(sum & 63));
                }
                Pair p13 = H.MakePair(H.Make(7), x1);
            }
            object x14 = a0;
            object x15 = (H.Rnd(2) == 0 ? H.Make(82) : H.Make(sum & 63));
            object x16 = H.Make(97);
        }
        sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? null : H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(sum & 63);
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                        object x7 = x2;
                    }
                    try
                    {
                        H.Direct();
                        H.Sort();
                    }
                    catch (InvalidOperationException) when (H.Use(x3) != 7)
                    {
                        Pair p8 = H.MakePair(H.Make(sum & 63), x2);
                        for (int i9 = 0; i9 < 3; i9++)
                        {
                            x2 = H.Pass(x1);
                            sum = sum * 5 + H.Use2(H.Make(28), H.Func());
                            sum = sum * 5 + H.Use2(x1, a0);
                            try
                            {
                                object x10 = H.Make(sum & 63);
                                Pair p11 = H.MakePair(H.Pass(H.Make(57)), a0);
                            }
                            catch (InvalidOperationException)
                            {
                                object x12 = H.Pass(H.Make(47));
                                p8 = H.MakePair(p8.A, H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x2);
                            }
                            object x13 = H.Make(80);
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(a0) != 59)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x3);
                    }
                    C12.Touch();
                    sum = sum * 5 + H.Use(x3);
                    continue;
                }
            }
            else
            {
                C9.Touch();
                object x14 = H.Make(sum & 63);
            }
            Pair p15 = H.MakePair(H.Make(4), x2);
            x3 = (H.Rnd(2) == 0 ? null : H.Make(12));
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            GC.WaitForPendingFinalizers();
            Pair p3 = H.MakePair(a0, x1);
            sum = sum * 5 + H.Use(x1);
            a0 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(H.Make(8), H.Make(sum & 63));
            if (H.Rnd(2) == 0)
            {
                H.Next();
                object x4 = (H.Rnd(2) == 0 ? H.Make(57) : H.Make(sum & 63));
                a0 = H.Pass(H.Func());
                break;
            }
            else
            {
                H.Direct();
            }
            for (int i5 = 0; i5 < 2; i5++)
            {
                if (H.Rnd(3) == 0)
                {
                    object x6 = H.Make(sum & 63);
                    return sum;
                }
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    Pair p7 = H.MakePair(H.Func(), a0);
                    C10.Touch();
                }
                finally
                {
                    if (H.Rnd(2) == 0)
                    {
                        x1 = H.Make(36);
                        sum = sum * 5 + H.Use(x1);
                        Pair p8 = H.MakePair(H.Make(98), x1);
                    }
                    sum = sum * 5 + H.Use(p3.B);
                }
                H.Next();
            }
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                H.Sort();
            }
            else
            {
                H.Sort();
            }
            x1 = H.Func();
            for (int i3 = 0; i3 < 2; i3++)
            {
                a0 = Array.Find(H.Pairs, H.Find).Item1;
                object x4 = Array.Find(H.Pairs, H.Find).Item1;
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                        sum = sum * 5 + H.Use(a0);
                        x4 = H.Func();
                        break;
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    if (H.Rnd(3) == 0)
                    {
                        Pair p5 = H.MakePair(H.Make(47), a0);
                        object x6 = H.Pass(x4);
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            try
                            {
                                object x8 = H.Make(11);
                                H.Act();
                            }
                            catch (E1) when (H.Use(a0) != 5)
                            {
                                sum = sum * 5 + H.Use2(p5.A, H.Make(62));
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            C2.Touch();
                            x4 = (H.Rnd(2) == 0 ? x6 : H.Make(sum & 63));
                            a0 = H.Make(sum & 63);
                        }
                    }
                    else
                    {
                        x1 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x4);
                    }
                    sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
                a0 = H.Make(sum & 63);
            }
            x1 = H.Make(74);
            H.Act();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(H.Pass(H.Make(0)), x2);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x3);
            a0 = null;
            a0 = H.Make(18);
            sum = sum * 5 + H.Use(p5.B);
            if (H.Rnd(3) == 0)
            {
                a0 = H.Make(sum & 63);
            }
            else
            {
                object x6 = x1;
            }
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    object x4 = H.Pass(H.Make(13));
                    Pair p5 = H.MakePair(H.Make(42), x1);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), Array.Find(H.Pairs, H.Find).Item1);
                    sum = sum * 5 + H.Use2(H.Make(30), (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(68))) : a0));
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                }
                GC.Collect();
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
                a0 = H.Pass(H.Pass(H.Make(75)));
                a0 = (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(sum & 63)));
            }
            Pair p6 = H.MakePair(H.Make(sum & 63), x1);
            H.Next();
        }
        sum = sum * 5 + H.Use2(x1, H.Make(54));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        object x6 = x1;
                        try
                        {
                            try
                            {
                                H.Next();
                                object x7 = H.Make(sum & 63);
                                object x8 = x1;
                            }
                            finally
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Sort();
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                H.Next();
                                x2 = H.Make(sum & 63);
                                GC.WaitForPendingFinalizers();
                            }
                            catch (E2) when (H.Use(a0) != 24)
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(56));
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            object x9 = H.Pass(H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(x6, H.Make(sum & 63));
                        }
                        return sum;
                    }
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x1);
                    object x10 = H.Make(55);
                }
                H.Act();
                sum = sum * 5 + H.Use2(H.Pass(a0), H.Pass(x2));
                GC.WaitForPendingFinalizers();
            }
            x1 = H.Pass(H.Pass(H.Make(54)));
            sum = sum * 5 + H.Use2(x2, H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(1) : H.Make(sum & 63)) : H.Make(sum & 63))));
            H.Sort();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            try
            {
                a0 = H.Pass(H.Pass(H.Pass(H.Make(48))));
                object x5 = H.Make(53);
                H.Next();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2)
            {
                Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                GC.Collect();
                sum = sum * 5 + H.Use(x2);
            }
            for (int i7 = 0; i7 < 3; i7++)
            {
                try
                {
                    x3 = H.Make(29);
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                x2 = H.Make(62);
                                sum = sum * 5 + H.Use(x1);
                            }
                            finally
                            {
                                object x9 = H.Func();
                                C2.Touch();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                            continue;
                        }
                        else
                        {
                            GC.WaitForPendingFinalizers();
                        }
                        x3 = H.Make(sum & 63);
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(a0, x1);
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        finally
                        {
                            Pair p10 = H.MakePair(H.Make(sum & 63), x2);
                            GC.Collect();
                            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        if (H.Rnd(2) == 0)
                        {
                            object x11 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                            object x12 = x1;
                            object x13 = H.Pass(H.Pass(H.Make(84)));
                        }
                        H.Direct();
                    }
                    Pair p14 = H.MakePair(H.Make(6), x3);
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    H.Direct();
                    x3 = H.Func();
                    sum = sum * 5 + H.Use(x2);
                }
                H.Sort();
                object x15 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(x3);
                a0 = H.Make(sum & 63);
                GC.WaitForPendingFinalizers();
            }
            sum = sum * 5 + H.Use2(a0, H.Make(85));
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(a0);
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
            object x5 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
            try
            {
                GC.WaitForPendingFinalizers();
                H.Next();
                GC.Collect();
            }
            finally
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
            }
            if (H.Rnd(3) == 0)
            {
                object x6 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                break;
            }
            else
            {
                sum = sum * 5 + H.Use(x1);
            }
            try
            {
                for (int i7 = 0; i7 < 2; i7++)
                {
                    sum = sum * 5 + H.Use(x2);
                    try
                    {
                        object x8 = H.Make(sum & 63);
                        H.Direct();
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use2(H.Pass(a0), H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(x3, H.Func());
                    }
                    C5.Touch();
                }
                sum = sum * 5 + H.Use(x5);
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                H.Act();
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x5);
                throw;
            }
            for (int i9 = 0; i9 < 3; i9++)
            {
                Array.Sort(H.Two, H.Cmp);
                Array.Sort(H.Two, H.Cmp);
                for (int i10 = 0; i10 < 2; i10++)
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                x5 = x5;
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                x1 = H.Make(89);
                                sum = sum * 5 + H.Use(x3);
                            }
                            try
                            {
                                Pair p11 = H.MakePair(H.Make(80), x1);
                                a0 = H.Make(sum & 63);
                                H.Direct();
                            }
                            catch (Exception) when (H.Use(x2) != 29)
                            {
                                C13.Touch();
                                sum = sum * 5 + H.Use2(a0, H.Make(23));
                                throw;
                            }
                            GC.Collect();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        object x12 = Array.Find(H.Pairs, H.Find).Item1;
                        break;
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x2);
                    H.Act();
                }
                sum = sum * 5 + H.Use2(H.Make(18), H.Func());
            }
            H.Act();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            x1 = H.Make(sum & 63);
            try
            {
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                try
                {
                    try
                    {
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            try
                            {
                                H.Direct();
                                a0 = H.Pass(H.Make(sum & 63));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2) when (H.Use(a0) != 11)
                            {
                                x1 = H.Make(21);
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(x2, x1);
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            H.Direct();
                            try
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x2);
                                object x5 = H.Make(67);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x2);
                                throw;
                            }
                            H.Direct();
                            if (H.Rnd(2) == 0)
                            {
                                a0 = H.Make(93);
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x2);
                            }
                            object x6 = (H.Rnd(2) == 0 ? x1 : H.Make(72));
                            object x7 = H.Pass(x2);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        x2 = H.Make(41);
                        sum = sum * 5 + H.Use(x1);
                    }
                    try
                    {
                        object x8 = H.Func();
                        x1 = null;
                        a0 = H.Make(sum & 63);
                        H.Sort();
                    }
                    catch (E2)
                    {
                        H.Act();
                        a0 = H.Pass(H.Make(15));
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    catch (Exception) when (H.Use(x2) != 39)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use(a0);
                    H.Sort();
                }
                catch (InvalidOperationException) when (H.Use(x1) != 55)
                {
                    C0.Touch();
                    a0 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use(x2);
                    throw;
                }
                catch (Exception) when (H.Use(x1) != 29)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                }
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
            }
            H.Sort();
            x1 = H.Make(sum & 63);
            object x9 = Array.Find(H.Pairs, H.Find).Item1;
            H.Next();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? a0 : H.Pass(H.Make(sum & 63))) : H.Pass(H.Make(90))));
            sum = sum * 5 + H.Use(x9);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(69));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                C5.Touch();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use2(a0, H.Pass(H.Func()));
                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
            }
            GC.Collect();
            for (int i4 = 0; i4 < 3; i4++)
            {
                object x5 = H.Func();
                Array.Sort(H.Two, H.Cmp);
            }
            try
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        else
                        {
                            sum = sum * 5 + H.Use2(H.Func(), null);
                            GC.WaitForPendingFinalizers();
                        }
                        object x6 = H.Make(72);
                        continue;
                    }
                    try
                    {
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            H.Next();
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x1);
                            }
                            a0 = Array.Find(H.Pairs, H.Find).Item1;
                            GC.Collect();
                            try
                            {
                                H.Next();
                                Pair p8 = H.MakePair(H.Make(9), a0);
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Next();
                        }
                        sum = sum * 5 + H.Use2(x2, x1);
                        try
                        {
                            object x9 = H.Make(98);
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(a0);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1) when (H.Use(x1) != 54)
                        {
                            sum = sum * 5 + H.Use2(H.Make(1), H.Make(30));
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        catch (Exception) when (H.Use(a0) != 30)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use2(H.Make(58), H.Make(32));
                        }
                        H.Act();
                    }
                    catch (E2)
                    {
                        object x10 = (H.Rnd(2) == 0 ? H.Make(21) : H.Make(0));
                        Pair p11 = H.MakePair(H.Make(42), a0);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(59));
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x2);
                        object x12 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Act();
                    Pair p13 = H.MakePair(null, x2);
                    GC.WaitForPendingFinalizers();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x1);
                }
                object x14 = H.Pass(H.Make(1));
            }
            catch (E2) when (H.Use(a0) != 6)
            {
                C3.Touch();
                object x15 = H.Make(28);
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use2(a0, null);
            Pair p16 = H.MakePair(H.Func(), x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(a0);
            for (int i4 = 0; i4 < 2; i4++)
            {
                object x5 = H.Make(25);
                a0 = x1;
                H.Direct();
                Array.Sort(H.Two, H.Cmp);
                try
                {
                    sum = sum * 5 + H.Use(x2);
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                x2 = H.Pass(H.Make(88));
                                GC.Collect();
                                break;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(x5);
                                sum = sum * 5 + H.Use2(x1, x2);
                            }
                            break;
                        }
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                Pair p6 = H.MakePair(H.Make(sum & 63), x5);
                                sum = sum * 5 + H.Use(x5);
                                GC.Collect();
                            }
                            catch (InvalidOperationException)
                            {
                                Pair p7 = H.MakePair(H.Func(), x1);
                                sum = sum * 5 + H.Use2(x5, H.Func());
                            }
                            catch (Exception) when (H.Use(a0) != 25)
                            {
                                a0 = (H.Rnd(2) == 0 ? H.Make(14) : H.Make(sum & 63));
                                x5 = a0;
                                sum = sum * 5 + H.Use(x5);
                                throw;
                            }
                        }
                        else
                        {
                            Array.Sort(H.Two, H.Cmp);
                            H.Direct();
                        }
                        Pair p8 = H.MakePair(H.Make(36), a0);
                        H.Next();
                    }
                    finally
                    {
                        H.Direct();
                        x1 = H.Make(92);
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(29)));
                    }
                    GC.WaitForPendingFinalizers();
                    H.Direct();
                    H.Next();
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    object x9 = H.Pass(H.Make(5));
                    sum = sum * 5 + H.Use(x2);
                    throw;
                }
            }
            C6.Touch();
            object x10 = H.Make(7);
            H.Next();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                a0 = x1;
                try
                {
                    try
                    {
                        object x4 = H.Func();
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x2, x1);
                            Pair p6 = H.MakePair(H.Pass(H.Pass(H.Make(74))), x4);
                            sum = sum * 5 + H.Use(x2);
                        }
                        x1 = null;
                    }
                    finally
                    {
                        try
                        {
                            x2 = H.Make(sum & 63);
                            H.Direct();
                        }
                        catch (E1)
                        {
                            try
                            {
                                object x7 = a0;
                                sum = sum * 5 + H.Use2(x7, x1);
                                C2.Touch();
                            }
                            catch (InvalidOperationException) when (H.Use(x1) != 4)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use2(x2, H.Make(93));
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Direct();
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        object x9 = a0;
                        object x10 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(74)));
                        object x11 = H.Make(sum & 63);
                        H.Next();
                    }
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(x2, H.Func());
                }
                Array.Sort(H.Two, H.Cmp);
                object x12 = Array.Find(H.Pairs, H.Find).Item1;
                H.Next();
            }
            catch (E1)
            {
                H.Sort();
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                x1 = H.Pass(H.Make(59));
                sum = sum * 5 + H.Use2(H.Make(42), H.Make(sum & 63));
            }
            object x13 = H.Make(sum & 63);
            x2 = H.Make(33);
            sum = sum * 5 + H.Use(a0);
            GC.WaitForPendingFinalizers();
            object x14 = H.Make(sum & 63);
            Pair p15 = H.MakePair(H.Make(sum & 63), x2);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(70));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use(x1);
                a0 = H.Make(85);
                sum = sum * 5 + H.Use(a0);
                H.Next();
            }
            finally
            {
                sum = sum * 5 + H.Use(x1);
                object x3 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
            }
            C6.Touch();
            for (int i4 = 0; i4 < 2; i4++)
            {
                sum = sum * 5 + H.Use(a0);
                for (int i5 = 0; i5 < 3; i5++)
                {
                    try
                    {
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (E2) when (H.Use(x1) != 48)
                    {
                        object x6 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    H.Act();
                    sum = sum * 5 + H.Use(a0);
                    object x7 = H.Pass(H.Func());
                }
                try
                {
                    try
                    {
                        H.Sort();
                        object x8 = H.Pass(H.Pass(H.Make(sum & 63)));
                        H.Next();
                    }
                    catch (E1)
                    {
                        GC.Collect();
                        H.Act();
                        sum = sum * 5 + H.Use2(x1, H.Func());
                    }
                    catch (Exception) when (H.Use(x1) != 37)
                    {
                        sum = sum * 5 + H.Use(x1);
                        object x9 = x1;
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    a0 = a0;
                    GC.Collect();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(27) : H.Func()));
                    throw;
                }
                H.Next();
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use(x1);
            }
            Pair p10 = H.MakePair((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63)), x1);
            x1 = H.Make(97);
            sum = sum * 5 + H.Use(a0);
            C7.Touch();
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                GC.WaitForPendingFinalizers();
                continue;
            }
            else
            {
                a0 = null;
                object x3 = H.Make(sum & 63);
            }
            try
            {
                sum = sum * 5 + H.Use2(x1, H.Make(43));
                try
                {
                    H.Direct();
                }
                finally
                {
                    object x4 = x1;
                    sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                }
                x1 = Array.Find(H.Pairs, H.Find).Item1;
                H.Direct();
            }
            catch (E2)
            {
                C14.Touch();
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x1);
            H.Act();
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(40)) : H.Make(19)), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        try
                        {
                            object x3 = H.Pass(H.Make(82));
                            H.Direct();
                            try
                            {
                                sum = sum * 5 + H.Use(x3);
                                H.Direct();
                                sum = sum * 5 + H.Use2(x3, H.Make(67));
                            }
                            catch (InvalidOperationException)
                            {
                                C4.Touch();
                                sum = sum * 5 + H.Use2(x3, a0);
                                throw;
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? H.Make(48) : H.Func()));
                            }
                            H.Next();
                            H.Next();
                        }
                        finally
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        H.Direct();
                        H.Direct();
                    }
                    catch (InvalidOperationException)
                    {
                        try
                        {
                            H.Next();
                            x1 = H.Pass(H.Make(5));
                            sum = sum * 5 + H.Use(x1);
                            GC.Collect();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x4 = H.Make(50);
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(75));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x1, x1);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception) when (H.Use(a0) != 38)
                        {
                            object x5 = H.Pass(H.Pass(x1));
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Sort();
                        x1 = x1;
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                }
                H.Direct();
                a0 = H.Make(83);
            }
            object x6 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use2(x6, H.Make(sum & 63));
            Pair p7 = H.MakePair(x1, x1);
            x6 = H.Make(75);
        }
        sum = sum * 5 + H.Use(a0);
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
                    H.Next();
                    for (int i3 = 0; i3 < 2; i3++)
                    {
                        Pair p4 = H.MakePair(H.Pass(H.Pass(H.Func())), a0);
                        a0 = a0;
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            Pair p6 = H.MakePair(H.Func(), x1);
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                continue;
                            }
                            else
                            {
                                C11.Touch();
                            }
                            H.Next();
                            try
                            {
                                object x7 = H.Func();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            try
                            {
                                H.Sort();
                                H.Direct();
                            }
                            catch (InvalidOperationException)
                            {
                                x1 = (H.Rnd(2) == 0 ? a0 : H.Make(60));
                                sum = sum * 5 + H.Use2(a0, a0);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        sum = sum * 5 + H.Use(a0);
                        H.Next();
                    }
                    object x8 = H.Make(sum & 63);
                    GC.Collect();
                }
                catch (Exception) when (H.Use(x1) != 6)
                {
                    H.Act();
                    Pair p9 = H.MakePair(H.Pass(H.Make(0)), x1);
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Direct();
            }
            catch (E1)
            {
                a0 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(6) : H.Func()));
            }
            H.Act();
            object x10 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(x10, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
            H.Next();
            Pair p11 = H.MakePair(H.Make(sum & 63), x1);
            object x12 = H.Func();
            sum = sum * 5 + H.Use(x12);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                try
                {
                    object x4 = a0;
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        try
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                sum = sum * 5 + H.Use2(x4, H.Make(88));
                                H.Act();
                                C9.Touch();
                                object x7 = H.Make(81);
                            }
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                C4.Touch();
                                C3.Touch();
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use2(x2, H.Func());
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use2(x4, H.Make(77));
                    }
                    H.Direct();
                }
                finally
                {
                    object x9 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                }
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
                H.Direct();
            }
            catch (E2) when (H.Use(x2) != 58)
            {
                x1 = Array.Find(H.Pairs, H.Find).Item1;
                H.Next();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            }
            catch (Exception)
            {
                H.Act();
                H.Act();
                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
            }
            GC.Collect();
            sum = sum * 5 + H.Use2(H.Make(84), Array.Find(H.Pairs, H.Find).Item1);
            object x10 = H.Pass(a0);
            object x11 = H.Func();
            sum = sum * 5 + H.Use(x11);
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(41))), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    Array.Sort(H.Two, H.Cmp);
                    object x6 = Array.Find(H.Pairs, H.Find).Item1;
                    H.Sort();
                    sum = sum * 5 + H.Use2(H.Make(73), H.Func());
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        Pair p8 = H.MakePair(H.Func(), x2);
                        try
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x3);
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                Pair p9 = H.MakePair(H.Make(60), p8.B);
                                sum = sum * 5 + H.Use2(x1, H.Make(68));
                                sum = sum * 5 + H.Use2(x3, H.Func());
                            }
                            H.Direct();
                        }
                        catch (InvalidOperationException) when (H.Use(x6) != 21)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                GC.WaitForPendingFinalizers();
                                H.Next();
                            }
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Func())), H.Make(95));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                Pair p10 = H.MakePair(H.Make(18), x2);
                                object x11 = H.Make(8);
                                sum = sum * 5 + H.Use(p8.B);
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Func()) : H.Pass((H.Rnd(2) == 0 ? H.Make(90) : H.Make(sum & 63)))), H.Func());
                            sum = sum * 5 + H.Use2(x6, H.Make(28));
                            throw;
                        }
                        H.Sort();
                        Array.Sort(H.Two, H.Cmp);
                    }
                }
                sum = sum * 5 + H.Use(x2);
                continue;
            }
            object x12 = H.Make(7);
            sum = sum * 5 + H.Use(x12);
            H.Next();
            x2 = Array.Find(H.Pairs, H.Find).Item1;
            x12 = H.Func();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Next();
            if (H.Rnd(2) == 0)
            {
                x1 = a0;
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        object x3 = x1;
                        try
                        {
                            H.Direct();
                            x1 = H.Make(sum & 63);
                            object x4 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func());
                        }
                        finally
                        {
                            Pair p5 = H.MakePair(H.Func(), x1);
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                object x7 = H.Make(1);
                                sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                    }
                    catch (E1)
                    {
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(13), x1);
                                sum = sum * 5 + H.Use2(H.Make(35), H.Func());
                            }
                            finally
                            {
                                C2.Touch();
                                sum = sum * 5 + H.Use(x1);
                            }
                            C12.Touch();
                            object x9 = H.Func();
                            Pair p10 = H.MakePair(x1, x9);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        Pair p11 = H.MakePair(H.Make(sum & 63), x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use2(a0, H.Pass(a0));
                        throw;
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                else
                {
                    H.Direct();
                }
                object x12 = a0;
                return sum;
            }
            sum = sum * 5 + H.Use(x1);
            object x13 = H.Func();
            object x14 = Array.Find(H.Pairs, H.Find).Item1;
            x1 = H.Pass(H.Make(65));
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Direct();
            x3 = H.Make(sum & 63);
            if (H.Rnd(2) == 0)
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        Pair p5 = H.MakePair((H.Rnd(2) == 0 ? null : H.Make(39)), x2);
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            object x7 = H.Make(sum & 63);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(sum & 63))));
                    }
                    x2 = H.Make(sum & 63);
                    H.Direct();
                }
                catch (InvalidOperationException)
                {
                    H.Sort();
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                }
                catch (Exception) when (H.Use(x2) != 60)
                {
                    object x8 = H.Func();
                    Pair p9 = H.MakePair(H.Make(sum & 63), x2);
                    sum = sum * 5 + H.Use(a0);
                }
                a0 = H.Pass(x3);
                Array.Sort(H.Two, H.Cmp);
            }
            a0 = H.Pass(H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use2(x1, H.Pass(H.Pass(H.Func())));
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
                sum = sum * 5 + H.Use2(H.Pass(x2), H.Make(50));
                object x4 = H.Pass(a0);
                a0 = H.Pass(H.Pass(x4));
                break;
            }
            else
            {
                sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? a0 : H.Make(sum & 63)) : (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(sum & 63)))));
                object x5 = H.Make(84);
            }
            if (H.Rnd(2) == 0)
            {
                a0 = H.Func();
                continue;
            }
            H.Direct();
            object x6 = H.Make(16);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            Pair p5 = H.MakePair(H.Func(), x3);
            try
            {
                x1 = H.Func();
                try
                {
                    p5 = H.MakePair(p5.B, H.Make(3));
                    H.Next();
                    H.Act();
                }
                catch (E1)
                {
                    try
                    {
                        a0 = H.Make(56);
                        H.Direct();
                    }
                    catch (E1) when (H.Use(x3) != 9)
                    {
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            H.Next();
                        }
                        catch (Exception)
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                GC.Collect();
                                object x7 = H.Make(sum & 63);
                            }
                            x3 = a0;
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(H.Make(sum & 63))));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            Pair p8 = H.MakePair(a0, a0);
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                            try
                            {
                                object x9 = H.Make(sum & 63);
                                object x10 = H.Make(95);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (E2)
                            {
                                x2 = H.Make(22);
                                Pair p11 = H.MakePair(H.Pass(x1), a0);
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                object x12 = H.Make(15);
                                H.Next();
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Direct();
                            continue;
                        }
                        x1 = (H.Rnd(2) == 0 ? null : Array.Find(H.Pairs, H.Find).Item1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    C10.Touch();
                    GC.Collect();
                    sum = sum * 5 + H.Use(x2);
                }
                a0 = x3;
                H.Act();
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use(x3);
                x2 = H.Func();
                sum = sum * 5 + H.Use(x1);
            }
            H.Sort();
            H.Next();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            x1 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(58))));
            Array.Sort(H.Two, H.Cmp);
            for (int i5 = 0; i5 < 3; i5++)
            {
                x3 = H.Pass(H.Pass(H.Func()));
                sum = sum * 5 + H.Use(x2);
                try
                {
                    Pair p6 = H.MakePair(x2, x2);
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                H.Direct();
                                object x7 = H.Make(sum & 63);
                            }
                            catch (E1) when (H.Use(x1) != 3)
                            {
                                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                H.Direct();
                                sum = sum * 5 + H.Use(p6.B);
                                throw;
                            }
                        }
                        else
                        {
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                a0 = H.Make(9);
                                object x10 = x3;
                                C3.Touch();
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                object x11 = H.Pass(H.Make(33));
                            }
                        }
                    }
                    else
                    {
                        for (int i12 = 0; i12 < 2; i12++)
                        {
                            Pair p13 = H.MakePair(H.Pass(x1), x2);
                            try
                            {
                                object x14 = H.Make(98);
                            }
                            finally
                            {
                                Pair p15 = H.MakePair(x2, p6.B);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    object x16 = H.Make(49);
                    H.Direct();
                }
                catch (E2)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63)));
                }
                catch (Exception) when (H.Use(x2) != 29)
                {
                    object x17 = H.Pass(H.Pass(H.Pass(H.Make(sum & 63))));
                    sum = sum * 5 + H.Use(x2);
                }
                C2.Touch();
                x3 = H.Func();
            }
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x3);
            sum = sum * 5 + H.Use2(H.Pass(H.Make(59)), H.Pass(H.Pass(H.Make(24))));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use(x1);
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Func()));
                        try
                        {
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            try
                            {
                                GC.Collect();
                                C10.Touch();
                                H.Sort();
                            }
                            catch (E2)
                            {
                                Pair p3 = H.MakePair(H.Func(), x1);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()), H.Func());
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            x1 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63))) : (H.Rnd(2) == 0 ? H.Pass(H.Make(61)) : H.Make(80)));
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.WaitForPendingFinalizers();
                        H.Sort();
                    }
                    finally
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(46)), Array.Find(H.Pairs, H.Find).Item1);
                    }
                }
                H.Next();
                H.Sort();
            }
            catch (E2)
            {
                a0 = H.Make(94);
                a0 = null;
                sum = sum * 5 + H.Use(a0);
            }
            object x4 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63));
            try
            {
                a0 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Pass(H.Make(27)) : Array.Find(H.Pairs, H.Find).Item1) : H.Make(80));
            }
            catch (Exception)
            {
                a0 = a0;
                C14.Touch();
                sum = sum * 5 + H.Use2(a0, a0);
            }
            H.Act();
            H.Direct();
            H.Sort();
            object x5 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                Pair p4 = H.MakePair(H.Make(20), x1);
                sum = sum * 5 + H.Use(a0);
                x2 = H.Make(64);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    H.Direct();
                }
                catch (InvalidOperationException)
                {
                    x2 = H.Make(45);
                    if (H.Rnd(3) == 0)
                    {
                        H.Next();
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            H.Act();
                            if (H.Rnd(3) == 0)
                            {
                                x2 = H.Pass(H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use2(x1, x1);
                                H.Next();
                            }
                            else
                            {
                                C0.Touch();
                            }
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x1, H.Make(32));
                            }
                            object x6 = H.Func();
                        }
                        object x7 = H.Func();
                        return sum;
                    }
                    sum = sum * 5 + H.Use(x2);
                }
                H.Direct();
                H.Next();
                sum = sum * 5 + H.Use(x1);
            }
            GC.WaitForPendingFinalizers();
            GC.Collect();
            H.Next();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                a0 = H.Make(sum & 63);
                H.Next();
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use2(H.Make(50), H.Make(29));
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
            }
            catch (Exception)
            {
                GC.Collect();
                sum = sum * 5 + H.Use2(H.Func(), a0);
            }
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? a0 : H.Pass(H.Make(sum & 63))) : x2), x1);
                sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
                sum = sum * 5 + H.Use(a0);
            }
            try
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x1);
                    try
                    {
                        try
                        {
                            H.Next();
                            H.Direct();
                        }
                        finally
                        {
                            for (int i4 = 0; i4 < 2; i4++)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            object x5 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Act();
                        sum = sum * 5 + H.Use(x2);
                    }
                    finally
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(86)));
                                object x7 = Array.Find(H.Pairs, H.Find).Item1;
                            }
                            else
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                            }
                            try
                            {
                                x2 = x2;
                                C9.Touch();
                            }
                            finally
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                            }
                            a0 = H.Make(sum & 63);
                            object x8 = Array.Find(H.Pairs, H.Find).Item1;
                            H.Next();
                        }
                        Pair p9 = H.MakePair(H.Pass(null), x1);
                        sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(59))), H.Func());
                    }
                    H.Next();
                }
                a0 = (H.Rnd(2) == 0 ? x2 : H.Make(70));
            }
            catch (InvalidOperationException)
            {
                Pair p10 = H.MakePair(H.Make(17), x1);
                Pair p11 = H.MakePair(a0, x1);
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                x2 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            H.Act();
            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Make(6)));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Sort();
            try
            {
                try
                {
                    H.Direct();
                    try
                    {
                        object x5 = x3;
                        x2 = a0;
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                Pair p6 = H.MakePair(H.Make(17), x2);
                                break;
                            }
                            else
                            {
                                object x7 = x1;
                            }
                            sum = sum * 5 + H.Use(x3);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                object x9 = null;
                                Array.Sort(H.Two, H.Cmp);
                                C9.Touch();
                                Pair p10 = H.MakePair(H.Make(sum & 63), x9);
                                H.Next();
                            }
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                    }
                    catch (InvalidOperationException)
                    {
                        object x11 = H.Func();
                        sum = sum * 5 + H.Use2(x3, H.Make(13));
                        sum = sum * 5 + H.Use2(x1, H.Func());
                    }
                    H.Next();
                    object x12 = x1;
                    H.Next();
                }
                catch (E2)
                {
                    x3 = H.Make(28);
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x2);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
            catch (Exception)
            {
                C7.Touch();
                sum = sum * 5 + H.Use(x3);
                throw;
            }
            H.Act();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            object x13 = x2;
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = H.Make(92);
            try
            {
                if (H.Rnd(3) == 0)
                {
                    x1 = H.Make(sum & 63);
                    x1 = H.Make(39);
                    try
                    {
                        try
                        {
                            for (int i3 = 0; i3 < 2; i3++)
                            {
                                sum = sum * 5 + H.Use(x1);
                                Pair p4 = H.MakePair(x1, a0);
                                sum = sum * 5 + H.Use(a0);
                                object x5 = H.Make(15);
                            }
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(a0);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(a0);
                                H.Sort();
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(7)));
                                Pair p8 = H.MakePair(H.Make(77), a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            H.Next();
                            object x9 = H.Make(53);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception) when (H.Use(x1) != 5)
                        {
                            a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func());
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.Collect();
                        a0 = H.Make(23);
                        H.Act();
                        H.Direct();
                    }
                    catch (E2)
                    {
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    Array.Sort(H.Two, H.Cmp);
                    return sum;
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception) when (H.Use(x1) != 27)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use2(H.Make(48), H.Make(sum & 63));
            C8.Touch();
            H.Next();
            H.Sort();
            H.Act();
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), H.Make(55));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                H.Next();
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x2);
                C9.Touch();
            }
            catch (InvalidOperationException)
            {
                x2 = H.Func();
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x2);
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
            try
            {
                object x4 = H.Make(41);
                if (H.Rnd(3) == 0)
                {
                    H.Next();
                    x1 = H.Pass(H.Make(sum & 63));
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        sum = sum * 5 + H.Use(a0);
                        x2 = H.Make(sum & 63);
                        if (H.Rnd(3) == 0)
                        {
                            x2 = x1;
                            try
                            {
                                object x6 = H.Pass(x1);
                                C2.Touch();
                            }
                            catch (E1)
                            {
                                object x7 = H.Func();
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                                throw;
                            }
                            catch (Exception)
                            {
                                object x8 = H.Make(35);
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Func()) : H.Make(sum & 63)), H.Pass(H.Make(11)));
                            }
                            x4 = H.Make(sum & 63);
                        }
                        else
                        {
                            x2 = H.Make(sum & 63);
                        }
                        Pair p9 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x4);
                    }
                    continue;
                }
                x4 = H.Pass(H.Pass(H.Make(sum & 63)));
                H.Next();
            }
            catch (E2) when (H.Use(x1) != 38)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(a0);
            }
            try
            {
                GC.Collect();
            }
            catch (E2) when (H.Use(a0) != 52)
            {
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    H.Next();
                    a0 = H.Make(82);
                    H.Next();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(x2, H.Make(44));
                throw;
            }
            H.Next();
            x1 = a0;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(H.Make(23), H.Make(sum & 63));
            sum = sum * 5 + H.Use2(a0, H.Func());
            try
            {
                x1 = H.Func();
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)), a0);
                    try
                    {
                        object x3 = H.Make(sum & 63);
                        GC.Collect();
                    }
                    catch (E2)
                    {
                        try
                        {
                            for (int i4 = 0; i4 < 2; i4++)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(92));
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                object x6 = H.Pass(null);
                                GC.WaitForPendingFinalizers();
                            }
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x1, H.Func());
                                sum = sum * 5 + H.Use2(a0, H.Make(49));
                            }
                            GC.Collect();
                        }
                        catch (E2)
                        {
                            object x8 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(13)));
                        }
                        catch (Exception)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        GC.Collect();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    throw;
                }
                H.Act();
                sum = sum * 5 + H.Use2(x1, H.Make(73));
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException)
            {
                object x9 = x1;
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            }
            H.Next();
            H.Next();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                GC.Collect();
                return sum;
            }
            else
            {
                sum = sum * 5 + H.Use(x2);
                H.Sort();
            }
            sum = sum * 5 + H.Use2(x1, H.Make(18));
            try
            {
                Pair p4 = H.MakePair(H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1)), x1);
            }
            catch (Exception)
            {
                try
                {
                    try
                    {
                        object x5 = (H.Rnd(2) == 0 ? a0 : x2);
                        C5.Touch();
                    }
                    catch (InvalidOperationException)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                        }
                        finally
                        {
                            try
                            {
                                x2 = H.Make(90);
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                            }
                            catch (E1) when (H.Use(a0) != 42)
                            {
                                sum = sum * 5 + H.Use2(H.Make(69), H.Make(sum & 63));
                                x2 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Act();
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x2);
                            }
                            finally
                            {
                                a0 = x1;
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                            }
                            Array.Sort(H.Two, H.Cmp);
                            object x6 = H.Make(61);
                            H.Next();
                        }
                        catch (E2)
                        {
                            Pair p7 = H.MakePair(H.Make(62), x2);
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(7));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(p7.B);
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use2(x1, H.Make(53));
                    }
                    catch (Exception) when (H.Use(a0) != 24)
                    {
                        Pair p8 = H.MakePair(H.Make(sum & 63), x2);
                        x2 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x2);
                    }
                }
                finally
                {
                    x2 = H.Make(sum & 63);
                    object x9 = H.Pass(H.Pass(H.Func()));
                    sum = sum * 5 + H.Use(a0);
                }
                x1 = H.Func();
                sum = sum * 5 + H.Use2(x2, H.Func());
            }
            GC.WaitForPendingFinalizers();
            H.Next();
            sum = sum * 5 + H.Use2(null, H.Make(67));
            H.Next();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            x1 = Array.Find(H.Pairs, H.Find).Item1;
            object x5 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? x3 : H.Func()) : H.Func());
            Pair p6 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
            object x7 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func());
        }
        sum = sum * 5 + H.Use2(x2, null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F36(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(a0);
            if (H.Rnd(3) == 0)
            {
                Pair p4 = H.MakePair(H.Pass(H.Pass(H.Make(99))), x1);
            }
            if (H.Rnd(2) == 0)
            {
                x1 = H.Make(sum & 63);
                Pair p5 = H.MakePair(null, x1);
                break;
            }
            object x6 = Array.Find(H.Pairs, H.Find).Item1;
            x6 = H.Make(30);
            for (int i7 = 0; i7 < 3; i7++)
            {
                if (H.Rnd(2) == 0)
                {
                    object x8 = H.Make(sum & 63);
                    Pair p9 = H.MakePair(H.Make(sum & 63), x6);
                }
                else
                {
                    GC.Collect();
                }
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    H.Next();
                    GC.WaitForPendingFinalizers();
                }
                catch (InvalidOperationException) when (H.Use(a0) != 27)
                {
                    sum = sum * 5 + H.Use(x6);
                    sum = sum * 5 + H.Use2(H.Make(99), H.Pass(H.Pass(H.Make(sum & 63))));
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x6);
                }
                H.Act();
                object x10 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                x2 = x6;
            }
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            Pair p4 = H.MakePair(H.Pass(x1), x1);
            try
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(a0, x2);
                        return sum;
                    }
                    H.Direct();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(x1);
                    Pair p5 = H.MakePair(H.Make(62), p4.B);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception) when (H.Use(x1) != 47)
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            sum = sum * 5 + H.Use(a0);
                            if (H.Rnd(2) == 0)
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), p4.B);
                                a0 = a0;
                                H.Direct();
                            }
                            try
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(98));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2) when (H.Use(a0) != 22)
                            {
                                H.Act();
                                x2 = H.Func();
                                sum = sum * 5 + H.Use2(x2, H.Pass(H.Func()));
                            }
                            catch (Exception)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                        a0 = H.Make(93);
                        x2 = H.Make(12);
                        p4 = H.MakePair(x1, null);
                        for (int i9 = 0; i9 < 3; i9++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                x1 = H.Func();
                            }
                            else
                            {
                                x2 = (H.Rnd(2) == 0 ? H.Make(27) : H.Make(47));
                                object x10 = H.Make(sum & 63);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            x2 = a0;
                            Pair p11 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : x1), a0);
                        }
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                x2 = H.Make(66);
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            Array.Sort(H.Two, H.Cmp);
            H.Sort();
            sum = sum * 5 + H.Use(x1);
            object x12 = H.Make(97);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                a0 = H.Pass(a0);
            }
            finally
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(a0);
            }
            object x3 = Array.Find(H.Pairs, H.Find).Item1;
            try
            {
                sum = sum * 5 + H.Use(x1);
                a0 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : null);
            }
            catch (E1) when (H.Use(x1) != 40)
            {
                sum = sum * 5 + H.Use(x1);
                H.Direct();
                sum = sum * 5 + H.Use(a0);
            }
            GC.Collect();
            if (H.Rnd(3) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
            }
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
            for (int i5 = 0; i5 < 2; i5++)
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    H.Sort();
                    sum = sum * 5 + H.Use(x2);
                    GC.WaitForPendingFinalizers();
                }
                Array.Sort(H.Two, H.Cmp);
                try
                {
                    object x7 = H.Make(sum & 63);
                    H.Next();
                }
                catch (E1)
                {
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        x3 = H.Func();
                        x2 = x2;
                        try
                        {
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                a0 = a0;
                                object x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x3);
                                H.Direct();
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 27)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(89)) : H.Make(sum & 63))), H.Make(sum & 63));
                            }
                            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                        }
                    }
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
            }
            Pair p10 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
            H.Direct();
            try
            {
                try
                {
                    H.Sort();
                    for (int i11 = 0; i11 < 2; i11++)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(x2, H.Func());
                            H.Direct();
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E2)
                        {
                            try
                            {
                                H.Next();
                                x3 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2) when (H.Use(x2) != 27)
                            {
                                H.Next();
                                Pair p12 = H.MakePair(H.Make(82), x2);
                                sum = sum * 5 + H.Use2(x2, H.Func());
                                throw;
                            }
                            C8.Touch();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use2(x2, H.Make(13));
                        sum = sum * 5 + H.Use(x2);
                    }
                    C10.Touch();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(x1, x2);
                }
                a0 = H.Make(99);
                GC.Collect();
            }
            catch (E2)
            {
                x2 = H.Pass(H.Make(sum & 63));
                object x13 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(x2, H.Make(21));
            }
            object x14 = H.Make(30);
            sum = sum * 5 + H.Use(x3);
            Array.Sort(H.Two, H.Cmp);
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
            for (int i4 = 0; i4 < 2; i4++)
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Func());
                sum = sum * 5 + H.Use(x1);
                x1 = H.Make(sum & 63);
                x1 = H.Make(sum & 63);
            }
            sum = sum * 5 + H.Use2(H.Make(42), (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : x2));
            try
            {
                object x5 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : x2);
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x5);
                    C5.Touch();
                }
                catch (InvalidOperationException)
                {
                    try
                    {
                        H.Act();
                        sum = sum * 5 + H.Use(x5);
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x5);
                    }
                    H.Sort();
                    object x6 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(H.Pass(x2), null);
                            try
                            {
                                sum = sum * 5 + H.Use(x5);
                                C5.Touch();
                                H.Next();
                            }
                            catch (Exception) when (H.Use(x5) != 22)
                            {
                                x5 = H.Pass(H.Make(68));
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        finally
                        {
                            try
                            {
                                Pair p7 = H.MakePair(H.Make(sum & 63), x5);
                                H.Act();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x2);
                            }
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : x2), H.Make(sum & 63));
                        }
                        GC.Collect();
                    }
                    finally
                    {
                        H.Next();
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            C1.Touch();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(27));
                            H.Sort();
                        }
                        catch (InvalidOperationException) when (H.Use(x2) != 6)
                        {
                            H.Direct();
                            H.Next();
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(x5);
                    }
                    H.Sort();
                    object x8 = H.Pass(H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(x5, H.Make(sum & 63));
                }
                H.Direct();
                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Func())), H.Make(sum & 63));
                H.Sort();
            }
            catch (E1)
            {
                Pair p9 = H.MakePair(H.Make(75), a0);
                sum = sum * 5 + H.Use2(x1, H.Func());
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : a0), H.Make(sum & 63));
            }
            catch (Exception) when (H.Use(a0) != 42)
            {
                object x10 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                object x5 = H.Pass(H.Make(60));
                if (H.Rnd(3) == 0)
                {
                    x5 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                    continue;
                }
                Array.Sort(H.Two, H.Cmp);
            }
            for (int i6 = 0; i6 < 2; i6++)
            {
                Pair p7 = H.MakePair(H.Func(), a0);
                sum = sum * 5 + H.Use(x2);
                try
                {
                    object x8 = H.Make(4);
                    x1 = H.Make(44);
                    H.Direct();
                }
                finally
                {
                    H.Direct();
                    sum = sum * 5 + H.Use2(p7.B, H.Pass(H.Func()));
                }
                H.Act();
            }
            object x9 = H.Pass(null);
            try
            {
                for (int i10 = 0; i10 < 3; i10++)
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x9);
                        x2 = H.Func();
                        Array.Sort(H.Two, H.Cmp);
                        GC.WaitForPendingFinalizers();
                    }
                    catch (E1)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    catch (Exception) when (H.Use(a0) != 46)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        x2 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                    }
                    C5.Touch();
                    H.Direct();
                }
                sum = sum * 5 + H.Use2(H.Make(5), H.Pass(x9));
                H.Next();
            }
            finally
            {
                sum = sum * 5 + H.Use(a0);
                GC.Collect();
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                Pair p5 = H.MakePair(H.Make(38), x1);
                object x6 = Array.Find(H.Pairs, H.Find).Item1;
            }
            catch (E1) when (H.Use(x2) != 26)
            {
                C10.Touch();
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception)
            {
                object x7 = H.Func();
                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(60)));
            }
            H.Next();
            try
            {
                object x8 = H.Make(sum & 63);
            }
            catch (Exception)
            {
                try
                {
                    object x9 = H.Func();
                    x2 = H.Make(72);
                    H.Next();
                }
                finally
                {
                    H.Act();
                    Pair p10 = H.MakePair(H.Make(12), x1);
                    sum = sum * 5 + H.Use(x1);
                }
                GC.Collect();
                sum = sum * 5 + H.Use(x1);
            }
            Pair p11 = H.MakePair(H.Make(sum & 63), x2);
            if (H.Rnd(2) == 0)
            {
                object x12 = null;
            }
            for (int i13 = 0; i13 < 2; i13++)
            {
                Pair p14 = H.MakePair(x2, x3);
                GC.Collect();
                try
                {
                    for (int i15 = 0; i15 < 2; i15++)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(54)));
                            try
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x3);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                object x16 = p11.B;
                                p14 = H.MakePair(x2, x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1)
                        {
                            x2 = H.Make(72);
                            sum = sum * 5 + H.Use(p11.B);
                            sum = sum * 5 + H.Use2(x1, a0);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x2);
                            x1 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.WaitForPendingFinalizers();
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(p11.B);
                        sum = sum * 5 + H.Use(p14.B);
                    }
                    H.Next();
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(H.Make(61), p14.A);
                    sum = sum * 5 + H.Use(a0);
                }
                GC.WaitForPendingFinalizers();
                object x17 = H.Make(17);
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                Pair p4 = H.MakePair(H.Make(19), a0);
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    H.Direct();
                }
                catch (Exception)
                {
                    object x5 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                H.Next();
                sum = sum * 5 + H.Use2(a0, x2);
            }
            try
            {
                if (H.Rnd(2) == 0)
                {
                    a0 = H.Make(sum & 63);
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            H.Next();
                            break;
                        }
                        else
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x6 = H.Make(73);
                                break;
                            }
                            else
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(x2);
                            }
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x2, H.Func());
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                else
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        if (H.Rnd(3) == 0)
                        {
                            object x7 = H.Func();
                            return sum;
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                x2 = H.Make(28);
                            }
                            catch (Exception)
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(86));
                            }
                            H.Next();
                        }
                        C10.Touch();
                    }
                    catch (Exception) when (H.Use(x1) != 56)
                    {
                        sum = sum * 5 + H.Use2(x1, x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                }
                sum = sum * 5 + H.Use(x2);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2) when (H.Use(x2) != 26)
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(a0);
                    break;
                }
                sum = sum * 5 + H.Use(a0);
            }
            try
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(74));
                H.Next();
            }
            catch (Exception) when (H.Use(a0) != 50)
            {
                GC.WaitForPendingFinalizers();
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(74));
            }
            H.Next();
            H.Next();
        }
        sum = sum * 5 + H.Use2(x1, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                x1 = H.Make(sum & 63);
                for (int i5 = 0; i5 < 3; i5++)
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(19));
                    object x6 = H.Pass(H.Pass(x2));
                }
                H.Next();
            }
            H.Act();
            sum = sum * 5 + H.Use(x2);
            H.Next();
            try
            {
                sum = sum * 5 + H.Use(a0);
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                x1 = H.Make(sum & 63);
                            }
                            catch (InvalidOperationException)
                            {
                                object x7 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Make(2), H.Make(sum & 63));
                                throw;
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                            if (H.Rnd(2) == 0)
                            {
                                H.Direct();
                                Pair p8 = H.MakePair(H.Func(), x2);
                                return sum;
                            }
                        }
                        else
                        {
                            x2 = H.Make(sum & 63);
                        }
                        GC.Collect();
                    }
                    catch (E1)
                    {
                        object x9 = (H.Rnd(2) == 0 ? H.Make(17) : H.Pass(x2));
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    catch (Exception)
                    {
                        object x10 = x2;
                        sum = sum * 5 + H.Use2(H.Make(49), (H.Rnd(2) == 0 ? x1 : x2));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    object x11 = H.Make(sum & 63);
                }
                else
                {
                    H.Act();
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                x2 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Func()));
                H.Next();
                sum = sum * 5 + H.Use(x1);
            }
            x2 = x2;
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                object x4 = H.Make(18);
                a0 = (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63));
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x5 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                object x6 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1);
                                H.Sort();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                            }
                            GC.Collect();
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x4);
                        }
                        catch (Exception) when (H.Use(x4) != 50)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(90));
                    object x7 = Array.Find(H.Pairs, H.Find).Item1;
                }
                catch (Exception) when (H.Use(x4) != 4)
                {
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                        H.Next();
                    }
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                H.Next();
                H.Direct();
                for (int i9 = 0; i9 < 2; i9++)
                {
                    sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
                    Pair p10 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : H.Func()), x1);
                    sum = sum * 5 + H.Use(p10.B);
                    sum = sum * 5 + H.Use(x4);
                    Array.Sort(H.Two, H.Cmp);
                }
            }
            Pair p11 = H.MakePair(H.Func(), a0);
            object x12 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(p11.A);
            object x13 = H.Func();
            sum = sum * 5 + H.Use(x12);
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x1);
            try
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use2(x3, H.Make(61));
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                object x8 = (H.Rnd(2) == 0 ? x2 : (H.Rnd(2) == 0 ? H.Make(85) : H.Make(sum & 63)));
                                H.Next();
                            }
                            catch (E1) when (H.Use(x2) != 37)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            H.Direct();
                            GC.WaitForPendingFinalizers();
                            H.Act();
                        }
                        for (int i9 = 0; i9 < 3; i9++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Make(93), (H.Rnd(2) == 0 ? x1 : H.Make(sum & 63)));
                                continue;
                            }
                            else
                            {
                                x2 = H.Make(sum & 63);
                            }
                            sum = sum * 5 + H.Use2(x5, H.Func());
                        }
                        a0 = (H.Rnd(2) == 0 ? x1 : H.Make(sum & 63));
                        for (int i10 = 0; i10 < 3; i10++)
                        {
                            sum = sum * 5 + H.Use2(x2, H.Make(36));
                            if (H.Rnd(2) == 0)
                            {
                                GC.Collect();
                                H.Direct();
                                a0 = H.Make(69);
                            }
                        }
                        H.Act();
                    }
                    break;
                }
                else
                {
                    sum = sum * 5 + H.Use(x5);
                    Pair p11 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : Array.Find(H.Pairs, H.Find).Item1), x5);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                a0 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)) : x2);
                sum = sum * 5 + H.Use(x3);
            }
            H.Sort();
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use(x5);
            object x12 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                sum = sum * 5 + H.Use2(H.Make(57), H.Pass(H.Make(0)));
                sum = sum * 5 + H.Use(x2);
                try
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        try
                        {
                            H.Act();
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x1);
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    try
                    {
                        x2 = Array.Find(H.Pairs, H.Find).Item1;
                        C1.Touch();
                        sum = sum * 5 + H.Use(x1);
                    }
                    finally
                    {
                        x1 = x1;
                        sum = sum * 5 + H.Use(x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(H.Pass(a0), H.Make(sum & 63));
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63)), H.Make(1));
                }
                catch (Exception)
                {
                    try
                    {
                        x2 = H.Make(sum & 63);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        object x6 = H.Make(sum & 63);
                        a0 = x1;
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                C8.Touch();
            }
            sum = sum * 5 + H.Use(x1);
            object x7 = x2;
            a0 = x7;
            Array.Sort(H.Two, H.Cmp);
            H.Act();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Direct();
            sum = sum * 5 + H.Use(x1);
            x2 = H.Make(sum & 63);
            try
            {
                GC.Collect();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(H.Pass(x2), H.Make(31));
                sum = sum * 5 + H.Use2(a0, H.Func());
            }
            for (int i4 = 0; i4 < 3; i4++)
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        Pair p5 = H.MakePair(H.Make(sum & 63), x2);
                        object x6 = Array.Find(H.Pairs, H.Find).Item1;
                        try
                        {
                            Pair p7 = H.MakePair(H.Make(sum & 63), x1);
                            H.Sort();
                        }
                        catch (E1)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), x1);
                                H.Act();
                            }
                            sum = sum * 5 + H.Use2(a0, x6);
                            throw;
                        }
                        catch (Exception)
                        {
                            try
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use2(a0, H.Make(63));
                                C0.Touch();
                            }
                            catch (E2)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Func()));
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use2(a0, H.Make(23));
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                            throw;
                        }
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        H.Sort();
                        x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(80));
                        sum = sum * 5 + H.Use(x1);
                    }
                    C14.Touch();
                }
                else
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                    Array.Sort(H.Two, H.Cmp);
                }
                sum = sum * 5 + H.Use(a0);
                object x8 = null;
            }
            GC.Collect();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = a0;
            if (H.Rnd(2) == 0)
            {
                GC.Collect();
                continue;
            }
            else
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                        a0 = H.Make(64);
                    }
                    else
                    {
                        Pair p4 = H.MakePair(H.Make(sum & 63), x1);
                    }
                    H.Act();
                }
                catch (E1)
                {
                    try
                    {
                        try
                        {
                            GC.WaitForPendingFinalizers();
                            object x5 = H.Func();
                            if (H.Rnd(3) == 0)
                            {
                                object x6 = H.Make(50);
                                continue;
                            }
                            C12.Touch();
                        }
                        catch (Exception)
                        {
                            Pair p7 = H.MakePair(x1, x1);
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Next();
                        try
                        {
                            Pair p8 = H.MakePair(null, a0);
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            object x9 = a0;
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, (H.Rnd(2) == 0 ? H.Make(77) : H.Make(sum & 63)));
                        }
                        object x10 = H.Pass(x1);
                        H.Act();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    C10.Touch();
                    sum = sum * 5 + H.Use(x3);
                }
                Array.Sort(H.Two, H.Cmp);
                object x11 = H.Func();
            }
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(a0);
            object x12 = H.Make(40);
            sum = sum * 5 + H.Use(a0);
            x3 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(H.Make(61), H.Make(15));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x2 = Array.Find(H.Pairs, H.Find).Item1;
            H.Sort();
            try
            {
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        try
                        {
                            object x5 = x2;
                            H.Next();
                        }
                        finally
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Sort();
                                Pair p6 = H.MakePair(H.Make(sum & 63), x2);
                            }
                            sum = sum * 5 + H.Use2(x2, H.Make(7));
                        }
                        H.Next();
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            x2 = H.Make(57);
                            sum = sum * 5 + H.Use(x2);
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                H.Act();
                                a0 = H.Pass(H.Func());
                                H.Sort();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(35) : H.Pass(H.Make(66))));
                                object x8 = H.Func();
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        object x9 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x9);
                    }
                    H.Next();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), (H.Rnd(2) == 0 ? H.Make(15) : H.Make(53)));
                    object x10 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    Pair p11 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? H.Make(67) : H.Make(98))), x1);
                    Pair p12 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(26));
                }
                H.Act();
                H.Next();
                H.Next();
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
            }
            Array.Sort(H.Two, H.Cmp);
            x2 = H.Make(sum & 63);
            x1 = null;
            x2 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(H.Make(28), H.Make(56));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            x1 = H.Make(sum & 63);
            GC.Collect();
            x1 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63))) : H.Make(38));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        Pair p5 = H.MakePair(H.Make(33), x1);
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            x1 = a0;
                            a0 = H.Make(sum & 63);
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(72));
                            }
                            finally
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x2);
                            }
                            GC.Collect();
                            Pair p7 = H.MakePair(H.Pass(H.Func()), p5.B);
                        }
                    }
                    catch (Exception)
                    {
                        try
                        {
                            Pair p8 = H.MakePair(H.Make(sum & 63), x1);
                            if (H.Rnd(2) == 0)
                            {
                                H.Act();
                                x1 = x1;
                                Array.Sort(H.Two, H.Cmp);
                            }
                            try
                            {
                                Pair p9 = H.MakePair(x2, x2);
                            }
                            catch (InvalidOperationException)
                            {
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x2, H.Make(49));
                            }
                            C4.Touch();
                        }
                        catch (InvalidOperationException) when (H.Use(x2) != 5)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x2);
                            }
                            finally
                            {
                                H.Act();
                                C11.Touch();
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Act();
                            sum = sum * 5 + H.Use2(x2, H.Make(82));
                        }
                        H.Next();
                        if (H.Rnd(3) == 0)
                        {
                            for (int i10 = 0; i10 < 3; i10++)
                            {
                                sum = sum * 5 + H.Use(x1);
                                GC.WaitForPendingFinalizers();
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        else
                        {
                            object x11 = H.Make(34);
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                    x2 = x1;
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    a0 = H.Pass(H.Make(sum & 63));
                }
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                C10.Touch();
                sum = sum * 5 + H.Use(x2);
            }
            Array.Sort(H.Two, H.Cmp);
            Pair p12 = H.MakePair(H.Func(), x1);
            sum = sum * 5 + H.Use(x1);
            p12 = H.MakePair(a0, H.Make(sum & 63));
            sum = sum * 5 + H.Use(p12.A);
        }
        sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(H.Make(29))));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    GC.Collect();
                    x2 = x2;
                    GC.WaitForPendingFinalizers();
                    H.Direct();
                }
                for (int i6 = 0; i6 < 2; i6++)
                {
                    try
                    {
                        try
                        {
                            object x7 = H.Pass(x1);
                            try
                            {
                                a0 = a0;
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                            }
                            catch (E2) when (H.Use(a0) != 49)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                C5.Touch();
                                sum = sum * 5 + H.Use(x1);
                            }
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                H.Next();
                            }
                            finally
                            {
                                object x8 = H.Func();
                                sum = sum * 5 + H.Use2(x1, H.Pass(x2));
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(6), H.Make(sum & 63));
                                C6.Touch();
                            }
                            catch (E1)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)));
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use2(H.Make(48), H.Make(98));
                            throw;
                        }
                        try
                        {
                            H.Direct();
                            object x9 = H.Pass(H.Pass(H.Pass(H.Make(19))));
                            H.Sort();
                        }
                        catch (E1)
                        {
                            x2 = H.Make(62);
                            sum = sum * 5 + H.Use2(H.Make(92), a0);
                        }
                        catch (Exception)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Next();
                        H.Next();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(96)));
                        sum = sum * 5 + H.Use2(x2, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                    }
                    C6.Touch();
                    sum = sum * 5 + H.Use(x2);
                    object x10 = H.Make(84);
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x10);
                }
            }
            H.Next();
            sum = sum * 5 + H.Use2(x2, a0);
            sum = sum * 5 + H.Use(x2);
            x1 = H.Make(6);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            try
            {
                x2 = H.Make(33);
                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                H.Next();
            }
            catch (Exception)
            {
                if (H.Rnd(3) == 0)
                {
                    x2 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(a0, H.Make(59));
                    continue;
                }
                sum = sum * 5 + H.Use2(H.Pass(H.Make(75)), H.Make(12));
            }
            sum = sum * 5 + H.Use(x1);
            for (int i5 = 0; i5 < 2; i5++)
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    try
                    {
                        try
                        {
                            try
                            {
                                x2 = x3;
                                object x7 = H.Make(sum & 63);
                            }
                            finally
                            {
                                a0 = H.Func();
                                sum = sum * 5 + H.Use2(a0, x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            x1 = H.Make(86);
                            C9.Touch();
                        }
                        catch (Exception)
                        {
                            x2 = Array.Find(H.Pairs, H.Find).Item1;
                            x2 = (H.Rnd(2) == 0 ? H.Pass(x3) : H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                        object x8 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                        H.Direct();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use(x1);
                        x2 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                    object x9 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                    H.Direct();
                }
                object x10 = H.Make(76);
                Pair p11 = H.MakePair(H.Make(sum & 63), x1);
            }
            Pair p12 = H.MakePair(H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))), x2);
            sum = sum * 5 + H.Use(x3);
            x3 = H.Pass((H.Rnd(2) == 0 ? H.Make(8) : H.Func()));
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                try
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        try
                        {
                            H.Direct();
                            x2 = H.Func();
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                object x6 = H.Make(sum & 63);
                                Pair p7 = H.MakePair(a0, a0);
                                sum = sum * 5 + H.Use(x6);
                                Pair p8 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            GC.Collect();
                        }
                        catch (E1) when (H.Use(a0) != 28)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use2(x1, H.Make(64));
                        }
                        if (H.Rnd(2) == 0)
                        {
                            H.Direct();
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                H.Direct();
                            }
                            catch (Exception) when (H.Use(x2) != 43)
                            {
                                a0 = x2;
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            return sum;
                        }
                        try
                        {
                            H.Next();
                            H.Sort();
                            GC.Collect();
                        }
                        catch (InvalidOperationException)
                        {
                            object x9 = H.Make(56);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Act();
                    }
                    catch (E1) when (H.Use(x2) != 17)
                    {
                        object x10 = H.Make(13);
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.Collect();
                }
                finally
                {
                    object x11 = H.Make(9);
                    x11 = a0;
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(51)), H.Func());
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
                H.Next();
                H.Next();
            }
            x2 = H.Make(4);
            H.Next();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(x1, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                sum = sum * 5 + H.Use2(H.Make(15), H.Make(sum & 63));
                Pair p4 = H.MakePair(H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))), a0);
                x1 = x1;
                if (H.Rnd(2) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        sum = sum * 5 + H.Use2(H.Make(97), Array.Find(H.Pairs, H.Find).Item1);
                        x1 = H.Make(49);
                        p4 = H.MakePair(x1, H.Func());
                        Pair p6 = H.MakePair(H.Pass(H.Make(52)), a0);
                        sum = sum * 5 + H.Use2(x1, H.Make(3));
                    }
                }
            }
            H.Direct();
            try
            {
                object x7 = H.Make(96);
                H.Next();
            }
            catch (Exception)
            {
                if (H.Rnd(3) == 0)
                {
                    x1 = a0;
                    continue;
                }
                sum = sum * 5 + H.Use(a0);
            }
            GC.Collect();
            C8.Touch();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Act();
            Array.Sort(H.Two, H.Cmp);
            try
            {
                object x3 = H.Make(sum & 63);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
            }
            H.Act();
            GC.Collect();
            H.Sort();
            try
            {
                H.Act();
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                else
                {
                    sum = sum * 5 + H.Use(x1);
                }
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
            }
            catch (E2) when (H.Use(a0) != 34)
            {
                Pair p4 = H.MakePair(H.Pass(H.Pass(H.Make(sum & 63))), x1);
                H.Sort();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            }
            H.Act();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            a0 = (H.Rnd(2) == 0 ? H.Make(37) : H.Make(sum & 63));
            x1 = H.Func();
            if (H.Rnd(3) == 0)
            {
                try
                {
                    Pair p4 = H.MakePair(H.Make(95), a0);
                    GC.Collect();
                }
                catch (Exception)
                {
                    a0 = H.Func();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                object x5 = (H.Rnd(2) == 0 ? H.Make(15) : H.Make(sum & 63));
            }
            else
            {
                try
                {
                    object x6 = Array.Find(H.Pairs, H.Find).Item1;
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Make(97) : H.Make(sum & 63)));
                    sum = sum * 5 + H.Use(a0);
                }
                GC.Collect();
            }
            x1 = (H.Rnd(2) == 0 ? H.Make(16) : a0);
            object x7 = H.Pass(H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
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
                    try
                    {
                        x3 = H.Func();
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x3);
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            GC.Collect();
                            if (H.Rnd(2) == 0)
                            {
                                x2 = x1;
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x3);
                            }
                            else
                            {
                                Pair p7 = H.MakePair(H.Func(), x3);
                            }
                        }
                        sum = sum * 5 + H.Use2(H.Make(74), H.Make(62));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        x2 = H.Pass(H.Make(sum & 63));
                        x2 = H.Func();
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                x3 = H.Make(sum & 63);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            x1 = Array.Find(H.Pairs, H.Find).Item1;
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                Pair p9 = H.MakePair(H.Make(47), x2);
                                a0 = a0;
                                sum = sum * 5 + H.Use(x2);
                                H.Direct();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Next();
                        H.Next();
                    }
                    catch (Exception) when (H.Use(x2) != 36)
                    {
                        try
                        {
                            x3 = H.Make(60);
                        }
                        catch (Exception)
                        {
                            H.Sort();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        sum = sum * 5 + H.Use(x2);
                        throw;
                    }
                    catch (Exception)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use2(H.Make(68), Array.Find(H.Pairs, H.Find).Item1);
                    }
                    H.Act();
                    H.Act();
                    sum = sum * 5 + H.Use(x2);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1) when (H.Use(x2) != 6)
            {
                sum = sum * 5 + H.Use2(x3, H.Make(61));
                object x10 = H.Pass(H.Make(8));
                sum = sum * 5 + H.Use(a0);
            }
            C7.Touch();
            a0 = H.Make(sum & 63);
            C2.Touch();
            Array.Sort(H.Two, H.Cmp);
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
