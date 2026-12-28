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
            a0 = H.Pass((H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)));
            sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(2)));
            sum = sum * 5 + H.Use(a0);
            if (H.Rnd(3) == 0)
            {
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
                break;
            }
            sum = sum * 5 + H.Use(x1);
            if (H.Rnd(2) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
                object x3 = x1;
            }
            object x4 = H.Make(12);
        }
        sum = sum * 5 + H.Use2(a0, a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Direct();
            sum = sum * 5 + H.Use(a0);
            object x3 = H.Make(sum & 63);
            if (H.Rnd(2) == 0)
            {
                a0 = H.Func();
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                object x4 = x1;
                GC.Collect();
            }
            catch (Exception) when (H.Use(a0) != 24)
            {
                try
                {
                    try
                    {
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            sum = sum * 5 + H.Use(x2);
                            try
                            {
                                GC.Collect();
                                x1 = H.Pass(H.Make(88));
                                H.Direct();
                            }
                            catch (E2)
                            {
                                x2 = H.Make(3);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                x1 = H.Func();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Sort();
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x2);
                                x1 = H.Make(20);
                            }
                        }
                        try
                        {
                            H.Direct();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(48));
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1)
                    {
                        x2 = H.Pass(H.Func());
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(38));
                    }
                    GC.Collect();
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        try
                        {
                            object x7 = H.Make(65);
                            if (H.Rnd(2) == 0)
                            {
                                a0 = null;
                                continue;
                            }
                            else
                            {
                                GC.WaitForPendingFinalizers();
                                object x8 = H.Make(50);
                            }
                            x7 = H.Make(sum & 63);
                        }
                        finally
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                GC.Collect();
                                H.Direct();
                            }
                            catch (E2) when (H.Use(a0) != 34)
                            {
                                object x9 = H.Make(sum & 63);
                                GC.Collect();
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(a0, a0);
                        sum = sum * 5 + H.Use(x2);
                        Pair p10 = H.MakePair(x1, x1);
                    }
                    C4.Touch();
                }
                catch (E2) when (H.Use(x2) != 20)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            H.Act();
            object x11 = H.Func();
            sum = sum * 5 + H.Use2(H.Make(13), a0);
            object x12 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            object x5 = x3;
            H.Direct();
            for (int i6 = 0; i6 < 3; i6++)
            {
                try
                {
                    object x7 = H.Make(sum & 63);
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                H.Sort();
                                x5 = H.Make(71);
                                object x9 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : (H.Rnd(2) == 0 ? H.Pass(H.Make(20)) : Array.Find(H.Pairs, H.Find).Item1));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            break;
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use(a0);
                        object x10 = H.Make(33);
                        sum = sum * 5 + H.Use2(x7, H.Make(77));
                    }
                    catch (Exception)
                    {
                        H.Sort();
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(58)), H.Make(sum & 63));
                }
                catch (E1)
                {
                    H.Direct();
                    sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                }
                H.Act();
                object x11 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func());
                GC.WaitForPendingFinalizers();
            }
        }
        sum = sum * 5 + H.Use2(x2, H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(a0);
            try
            {
                sum = sum * 5 + H.Use(a0);
                for (int i3 = 0; i3 < 2; i3++)
                {
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                        }
                        finally
                        {
                            Pair p5 = H.MakePair(a0, x1);
                            H.Act();
                            sum = sum * 5 + H.Use2(a0, H.Make(66));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(H.Make(sum & 63)));
                    }
                    C13.Touch();
                    sum = sum * 5 + H.Use2(H.Func(), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        H.Act();
                    }
                    catch (E1)
                    {
                        Pair p6 = H.MakePair(H.Make(11), x1);
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    catch (Exception)
                    {
                        x1 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                        H.Act();
                        sum = sum * 5 + H.Use(x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Next();
                }
                H.Direct();
            }
            catch (E1) when (H.Use(a0) != 32)
            {
                for (int i7 = 0; i7 < 2; i7++)
                {
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        H.Next();
                        H.Next();
                    }
                    catch (Exception)
                    {
                        C8.Touch();
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    H.Next();
                    object x8 = H.Make(sum & 63);
                }
                H.Next();
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            try
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        try
                        {
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                object x10 = Array.Find(H.Pairs, H.Find).Item1;
                                H.Direct();
                                object x11 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                                Pair p12 = H.MakePair(null, x1);
                                GC.Collect();
                            }
                            sum = sum * 5 + H.Use(x1);
                            C4.Touch();
                        }
                        catch (Exception) when (H.Use(x1) != 48)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                        }
                        catch (Exception)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x1);
                        }
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    a0 = H.Make(55);
                    object x13 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Make(97) : H.Make(sum & 63))));
                    continue;
                }
                sum = sum * 5 + H.Use(x1);
                GC.WaitForPendingFinalizers();
            }
            catch (InvalidOperationException)
            {
                x1 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : null);
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            H.Sort();
            object x14 = H.Pass(H.Make(35));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = null;
            sum = sum * 5 + H.Use(a0);
            for (int i3 = 0; i3 < 2; i3++)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    try
                    {
                        x1 = H.Func();
                        H.Next();
                    }
                    catch (E1)
                    {
                        Pair p5 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                    }
                    H.Next();
                    if (H.Rnd(3) == 0)
                    {
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? a0 : null));
                        continue;
                    }
                }
                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Func())), H.Func());
                try
                {
                    x1 = (H.Rnd(2) == 0 ? H.Pass(x1) : H.Pass(H.Make(sum & 63)));
                    object x6 = H.Make(sum & 63);
                    H.Next();
                }
                catch (InvalidOperationException)
                {
                    Pair p7 = H.MakePair(H.Func(), x1);
                    object x8 = H.Make(47);
                    sum = sum * 5 + H.Use(a0);
                }
            }
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            for (int i9 = 0; i9 < 2; i9++)
            {
                try
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    C9.Touch();
                }
                catch (Exception)
                {
                    H.Direct();
                    x1 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(a0, H.Make(83));
                    throw;
                }
                H.Sort();
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
            }
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Direct();
            sum = sum * 5 + H.Use(a0);
            for (int i5 = 0; i5 < 3; i5++)
            {
                H.Next();
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            Pair p6 = H.MakePair(H.Pass(H.Make(46)), a0);
                            Array.Sort(H.Two, H.Cmp);
                            object x7 = a0;
                        }
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(46));
                            }
                            finally
                            {
                                H.Act();
                                object x9 = x3;
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use2(null, H.Make(sum & 63));
                        }
                        GC.WaitForPendingFinalizers();
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        x2 = x3;
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Func() : H.Func()));
                    }
                    H.Direct();
                    x2 = H.Make(14);
                    break;
                }
                H.Next();
            }
            sum = sum * 5 + H.Use(x2);
            H.Direct();
            sum = sum * 5 + H.Use(x2);
            Pair p10 = H.MakePair(H.Pass(H.Make(66)), a0);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            a0 = H.Make(48);
            x1 = x1;
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use2(a0, H.Make(80));
                Array.Sort(H.Two, H.Cmp);
                continue;
            }
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x1);
            try
            {
                try
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        object x4 = H.Make(sum & 63);
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            object x6 = Array.Find(H.Pairs, H.Find).Item1;
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                GC.Collect();
                            }
                            finally
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(x2, H.Make(2));
                            }
                        }
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (InvalidOperationException)
                            {
                                object x7 = H.Make(47);
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                object x8 = H.Make(64);
                                object x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(36)));
                                throw;
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use2(x2, H.Func());
                            return sum;
                        }
                        else
                        {
                            Array.Sort(H.Two, H.Cmp);
                            H.Next();
                        }
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Sort();
                    H.Act();
                    H.Next();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                }
                H.Sort();
                H.Next();
                object x10 = H.Make(sum & 63);
            }
            catch (E2)
            {
                object x11 = H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use(x2);
            }
            H.Sort();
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
            for (int i4 = 0; i4 < 3; i4++)
            {
                H.Next();
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(a0);
                    object x5 = (H.Rnd(2) == 0 ? H.Make(17) : H.Make(9));
                    break;
                }
                object x6 = H.Make(sum & 63);
                H.Direct();
            }
            Array.Sort(H.Two, H.Cmp);
            GC.Collect();
            sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(0)));
            H.Sort();
            try
            {
                sum = sum * 5 + H.Use2(a0, null);
            }
            catch (Exception)
            {
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            sum = sum * 5 + H.Use(x1);
                            a0 = H.Func();
                            object x8 = H.Make(37);
                        }
                        try
                        {
                            object x9 = H.Pass(H.Func());
                            GC.WaitForPendingFinalizers();
                        }
                        catch (InvalidOperationException)
                        {
                            C7.Touch();
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Func()));
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Act();
                    }
                    catch (E1)
                    {
                        H.Act();
                        Pair p10 = H.MakePair(H.Make(sum & 63), a0);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use(a0);
                }
                else
                {
                    H.Direct();
                    sum = sum * 5 + H.Use2(a0, H.Pass((H.Rnd(2) == 0 ? H.Func() : H.Make(23))));
                }
                sum = sum * 5 + H.Use2(H.Make(40), H.Make(sum & 63));
            }
            H.Next();
            H.Next();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.Collect();
            try
            {
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
            finally
            {
                try
                {
                    object x5 = H.Make(78);
                    GC.WaitForPendingFinalizers();
                    object x6 = x5;
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x2);
                        try
                        {
                            object x7 = H.Make(56);
                            sum = sum * 5 + H.Use2(H.Make(28), H.Pass(H.Pass(H.Pass(H.Make(73)))));
                            object x8 = H.Pass((H.Rnd(2) == 0 ? x2 : H.Make(43)));
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(x3);
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(62));
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                            }
                            sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        catch (Exception)
                        {
                            H.Act();
                            H.Act();
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1), H.Pass(H.Make(sum & 63)));
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(x3) != 49)
                    {
                        H.Sort();
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x3);
                }
                H.Act();
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            H.Next();
            Pair p10 = H.MakePair(H.Func(), x2);
            GC.Collect();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                H.Direct();
                for (int i4 = 0; i4 < 3; i4++)
                {
                    x2 = H.Pass(H.Pass(H.Pass(H.Make(sum & 63))));
                    try
                    {
                        x2 = H.Make(sum & 63);
                    }
                    catch (E2)
                    {
                        H.Next();
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        object x5 = x2;
                        try
                        {
                            object x6 = H.Make(sum & 63);
                        }
                        catch (InvalidOperationException) when (H.Use(x5) != 36)
                        {
                            H.Next();
                            H.Act();
                            sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        catch (Exception)
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                object x8 = a0;
                                object x9 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Func());
                            }
                            sum = sum * 5 + H.Use(x5);
                            sum = sum * 5 + H.Use2(x1, H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1)));
                            throw;
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                }
                if (H.Rnd(3) == 0)
                {
                    C4.Touch();
                    x2 = H.Pass(H.Make(sum & 63));
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(x1);
                                x1 = H.Make(98);
                            }
                            finally
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x1, H.Func());
                            }
                            H.Direct();
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(21));
                                continue;
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        else
                        {
                            H.Next();
                        }
                    }
                    finally
                    {
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Direct();
                }
                else
                {
                    sum = sum * 5 + H.Use(a0);
                }
            }
            catch (E1)
            {
                a0 = H.Pass(H.Pass(x1));
                sum = sum * 5 + H.Use2(a0, x1);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
            }
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                Array.Sort(H.Two, H.Cmp);
                GC.WaitForPendingFinalizers();
            }
            catch (E2)
            {
                C10.Touch();
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            Pair p3 = H.MakePair(H.Pass(H.Make(4)), a0);
            H.Direct();
            H.Direct();
            sum = sum * 5 + H.Use(a0);
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(a0);
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        a0 = H.Func();
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            try
                            {
                                C2.Touch();
                                a0 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                                H.Next();
                            }
                            finally
                            {
                                a0 = H.Make(sum & 63);
                                object x5 = H.Pass(x1);
                                sum = sum * 5 + H.Use2(x1, x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            GC.Collect();
                            Pair p6 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                a0 = (H.Rnd(2) == 0 ? H.Make(18) : H.Pass(H.Make(51)));
                                C4.Touch();
                                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use2(x1, H.Make(44));
                                Pair p8 = H.MakePair(H.Pass(a0), x1);
                            }
                            sum = sum * 5 + H.Use2(x1, H.Make(29));
                        }
                        GC.Collect();
                    }
                    finally
                    {
                        if (H.Rnd(2) == 0)
                        {
                            Array.Sort(H.Two, H.Cmp);
                        }
                        else
                        {
                            x1 = H.Make(sum & 63);
                        }
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(p3.A, H.Make(sum & 63));
                }
                else
                {
                    x1 = x1;
                }
            }
            else
            {
                H.Act();
                H.Next();
            }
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
            object x5 = H.Make(89);
            sum = sum * 5 + H.Use(a0);
            object x6 = H.Make(63);
            C6.Touch();
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                H.Next();
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(H.Make(82), H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x3);
                    }
                }
                catch (E1) when (H.Use(x1) != 28)
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x2);
                        try
                        {
                            try
                            {
                                object x5 = x1;
                                x3 = H.Pass(x1);
                                H.Next();
                            }
                            finally
                            {
                                a0 = H.Func();
                                H.Sort();
                                sum = sum * 5 + H.Use(x3);
                            }
                            H.Next();
                            x1 = H.Func();
                        }
                        finally
                        {
                            try
                            {
                                x1 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x1);
                            }
                            C2.Touch();
                            if (H.Rnd(2) == 0)
                            {
                                object x6 = H.Func();
                                sum = sum * 5 + H.Use2(H.Make(36), H.Make(77));
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(x3);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        return sum;
                    }
                    else
                    {
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use(x3);
                }
            }
            x2 = H.Pass(H.Func());
            object x7 = H.Make(56);
            H.Sort();
            object x8 = H.Make(30);
            object x9 = H.Make(3);
            sum = sum * 5 + H.Use(x8);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(H.Make(54), H.Pass(H.Make(sum & 63)));
            x2 = H.Make(sum & 63);
            try
            {
                try
                {
                    H.Next();
                    GC.WaitForPendingFinalizers();
                }
                catch (Exception)
                {
                    try
                    {
                        try
                        {
                            x2 = H.Func();
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                                x1 = H.Make(sum & 63);
                                break;
                            }
                            else
                            {
                                object x4 = H.Make(94);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            object x5 = H.Make(72);
                            H.Act();
                        }
                        catch (Exception) when (H.Use(x2) != 8)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            Pair p6 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(H.Make(53)) : H.Make(12)), a0);
                            sum = sum * 5 + H.Use2(a0, H.Make(18));
                        }
                        H.Direct();
                        H.Next();
                    }
                    catch (Exception)
                    {
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(a0, H.Make(10));
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use(x1);
                }
                C9.Touch();
                sum = sum * 5 + H.Use2(x2, H.Make(39));
                sum = sum * 5 + H.Use(x1);
            }
            catch (InvalidOperationException) when (H.Use(x2) != 29)
            {
                x1 = H.Func();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(47));
                throw;
            }
            catch (Exception)
            {
                x2 = H.Pass(H.Pass(H.Pass(H.Make(sum & 63))));
                object x7 = x2;
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use(x1);
            GC.Collect();
            a0 = H.Make(5);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x3);
                    GC.Collect();
                    try
                    {
                        try
                        {
                            x1 = a0;
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (E2)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? H.Make(26) : H.Pass(x1)));
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x2);
                                x3 = H.Make(sum & 63);
                            }
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x2 : H.Pass(H.Pass(H.Make(78)))), x3);
                        }
                        H.Next();
                        H.Next();
                    }
                    catch (InvalidOperationException) when (H.Use(x2) != 43)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            H.Sort();
                        }
                        catch (E2)
                        {
                            a0 = a0;
                            if (H.Rnd(2) == 0)
                            {
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            sum = sum * 5 + H.Use2(H.Make(10), x1);
                        }
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(98));
                    }
                    x2 = H.Make(45);
                }
                object x7 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1);
                Array.Sort(H.Two, H.Cmp);
            }
            try
            {
                for (int i8 = 0; i8 < 3; i8++)
                {
                    Array.Sort(H.Two, H.Cmp);
                    for (int i9 = 0; i9 < 2; i9++)
                    {
                        try
                        {
                            try
                            {
                                Pair p10 = H.MakePair(H.Pass(H.Pass(H.Make(12))), a0);
                                H.Sort();
                            }
                            finally
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(x3);
                            }
                            sum = sum * 5 + H.Use2(x1, null);
                            Pair p11 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? H.Make(39) : x3)), x1);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Func())));
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(1));
                        Pair p12 = H.MakePair(H.Func(), x2);
                        GC.Collect();
                        Pair p13 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                    }
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), x3);
                }
                sum = sum * 5 + H.Use2(x2, H.Make(2));
                sum = sum * 5 + H.Use(x2);
                C9.Touch();
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use(a0);
                a0 = H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(42) : H.Make(sum & 63))));
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception) when (H.Use(a0) != 54)
            {
                H.Sort();
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            C11.Touch();
            x1 = H.Make(24);
            object x14 = x3;
            object x15 = H.Make(93);
            sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Make(1));
        }
        sum = sum * 5 + H.Use2(null, H.Pass(H.Func()));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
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
                        GC.WaitForPendingFinalizers();
                        object x4 = (H.Rnd(2) == 0 ? H.Func() : H.Make(79));
                        x4 = Array.Find(H.Pairs, H.Find).Item1;
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            H.Act();
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(H.Func())));
                                H.Act();
                            }
                            catch (E1)
                            {
                                a0 = H.Make(57);
                                sum = sum * 5 + H.Use2(x4, H.Func());
                            }
                            catch (Exception)
                            {
                                x1 = x1;
                                H.Direct();
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Func());
                            }
                            H.Act();
                        }
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            a0 = H.Func();
                            x1 = H.Make(sum & 63);
                            a0 = H.Make(4);
                            x4 = x1;
                            object x7 = H.Make(97);
                        }
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                catch (E2)
                {
                    H.Direct();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception) when (H.Use(a0) != 59)
                {
                    sum = sum * 5 + H.Use(x1);
                    x1 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Sort();
                a0 = H.Make(36);
            }
            catch (Exception)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Pass(x1)));
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            a0 = H.Make(sum & 63);
            object x8 = a0;
            H.Next();
            x8 = H.Make(56);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(13);
            try
            {
                Pair p5 = H.MakePair(H.Make(80), a0);
                try
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            try
                            {
                                x4 = H.Pass(H.Func());
                                x4 = x2;
                                p5 = H.MakePair(p5.A, H.Func());
                            }
                            catch (InvalidOperationException) when (H.Use(x4) != 30)
                            {
                                p5 = H.MakePair(x1, H.Make(62));
                                sum = sum * 5 + H.Use2(x2, H.Make(1));
                            }
                            catch (Exception) when (H.Use(x4) != 29)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            H.Sort();
                            Array.Sort(H.Two, H.Cmp);
                            C3.Touch();
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x1);
                            }
                            else
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                                object x9 = H.Make(74);
                            }
                        }
                        sum = sum * 5 + H.Use(x4);
                    }
                    sum = sum * 5 + H.Use2(H.Pass(null), a0);
                    C13.Touch();
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(x2, H.Func());
                }
                catch (Exception) when (H.Use(p5.A) != 41)
                {
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(66)), H.Make(71));
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(a0, H.Make(77));
                }
                C13.Touch();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(x2, a0);
                throw;
            }
            GC.Collect();
            Pair p10 = H.MakePair(H.Make(77), x4);
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Pass(x2);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Make(38);
            sum = sum * 5 + H.Use2(H.Make(48), Array.Find(H.Pairs, H.Find).Item1);
            H.Next();
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    try
                    {
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            sum = sum * 5 + H.Use(a0);
                            object x5 = x1;
                            sum = sum * 5 + H.Use2(a0, a0);
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            catch (Exception)
                            {
                                Pair p6 = H.MakePair(H.Make(39), x1);
                                Pair p7 = H.MakePair(H.Make(31), p6.A);
                                sum = sum * 5 + H.Use2(a0, x5);
                            }
                            H.Next();
                            if (H.Rnd(3) == 0)
                            {
                                object x8 = H.Make(sum & 63);
                            }
                        }
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1)
                        {
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Sort();
                        H.Next();
                    }
                    finally
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(a0);
                    }
                }
                catch (Exception) when (H.Use(a0) != 32)
                {
                    sum = sum * 5 + H.Use2(H.Make(57), (H.Rnd(2) == 0 ? null : H.Make(sum & 63)));
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    Pair p9 = H.MakePair(H.Make(sum & 63), a0);
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                GC.WaitForPendingFinalizers();
                object x10 = H.Make(sum & 63);
            }
        }
        sum = sum * 5 + H.Use2(H.Make(69), H.Pass(H.Make(14)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                object x4 = H.Make(sum & 63);
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                        }
                        finally
                        {
                            object x5 = H.Make(94);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use2(null, H.Pass(x4));
                    }
                    catch (E2)
                    {
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            try
                            {
                                x2 = H.Make(52);
                                H.Act();
                                sum = sum * 5 + H.Use2(x4, null);
                                H.Sort();
                            }
                            catch (Exception) when (H.Use(x4) != 20)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x4);
                            }
                            GC.Collect();
                            object x7 = x2;
                            Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                            if (H.Rnd(2) == 0)
                            {
                                object x9 = H.Make(95);
                                p8 = H.MakePair(x7, H.Make(sum & 63));
                                H.Next();
                                continue;
                            }
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                    object x10 = H.Func();
                    for (int i11 = 0; i11 < 3; i11++)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                sum = sum * 5 + H.Use(x10);
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                                x10 = x1;
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception) when (H.Use(x4) != 27)
                            {
                                sum = sum * 5 + H.Use2(x10, H.Func());
                                object x12 = a0;
                                sum = sum * 5 + H.Use(x4);
                            }
                            H.Act();
                            sum = sum * 5 + H.Use(x10);
                        }
                        catch (E1)
                        {
                            GC.Collect();
                            object x13 = H.Pass(a0);
                            sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                            throw;
                        }
                        H.Act();
                        C0.Touch();
                        sum = sum * 5 + H.Use(a0);
                        x2 = H.Func();
                        sum = sum * 5 + H.Use2(H.Make(10), Array.Find(H.Pairs, H.Find).Item1);
                    }
                    continue;
                }
                Pair p14 = H.MakePair(H.Make(sum & 63), x1);
                H.Direct();
            }
            catch (Exception) when (H.Use(a0) != 46)
            {
                object x15 = H.Make(97);
                sum = sum * 5 + H.Use2(H.Pass(x2), H.Make(sum & 63));
            }
            H.Act();
            H.Sort();
            sum = sum * 5 + H.Use(a0);
            x1 = null;
            Pair p16 = H.MakePair(H.Make(92), x2);
            Array.Sort(H.Two, H.Cmp);
            Pair p17 = H.MakePair(H.Make(22), x1);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(x3, x3);
            x2 = H.Make(64);
            x3 = H.Make(44);
            sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass(H.Make(74))));
            x2 = H.Func();
            try
            {
                object x6 = a0;
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            x6 = Array.Find(H.Pairs, H.Find).Item1;
                            if (H.Rnd(2) == 0)
                            {
                                x3 = H.Pass(H.Make(68));
                                object x8 = H.Pass(x1);
                                return sum;
                            }
                            x2 = H.Make(75);
                            x3 = (H.Rnd(2) == 0 ? H.Make(84) : H.Func());
                        }
                        p5 = H.MakePair(x1, a0);
                        GC.WaitForPendingFinalizers();
                    }
                    catch (E2)
                    {
                        H.Act();
                        sum = sum * 5 + H.Use2(x3, H.Func());
                    }
                    Array.Sort(H.Two, H.Cmp);
                    continue;
                }
                x2 = H.Pass(x6);
            }
            catch (E2)
            {
                x2 = H.Make(33);
                for (int i9 = 0; i9 < 2; i9++)
                {
                    x3 = H.Make(31);
                    for (int i10 = 0; i10 < 3; i10++)
                    {
                        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        p5 = H.MakePair(x1, H.Pass(H.Make(30)));
                    }
                    object x11 = H.Make(sum & 63);
                    H.Direct();
                    x1 = x1;
                }
                sum = sum * 5 + H.Use2(H.Make(39), H.Pass(H.Func()));
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            GC.Collect();
            for (int i3 = 0; i3 < 3; i3++)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    object x5 = x1;
                    H.Direct();
                    x1 = Array.Find(H.Pairs, H.Find).Item1;
                    a0 = H.Pass(H.Make(23));
                }
                x1 = H.Pass(H.Pass(H.Make(23)));
                Pair p6 = H.MakePair(H.Make(58), a0);
            }
            object x7 = H.Make(sum & 63);
            H.Direct();
            try
            {
                for (int i8 = 0; i8 < 3; i8++)
                {
                    H.Next();
                    H.Next();
                }
            }
            finally
            {
                x1 = null;
                try
                {
                    Pair p9 = H.MakePair(H.Func(), x1);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    for (int i10 = 0; i10 < 3; i10++)
                    {
                        H.Direct();
                        for (int i11 = 0; i11 < 3; i11++)
                        {
                            x7 = H.Make(sum & 63);
                            x7 = H.Pass(H.Make(sum & 63));
                            Pair p12 = H.MakePair(H.Make(75), a0);
                            H.Direct();
                            H.Sort();
                        }
                    }
                    sum = sum * 5 + H.Use2(H.Make(38), x7);
                }
                catch (Exception) when (H.Use(x1) != 22)
                {
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        object x13 = H.Pass(a0);
                        Pair p14 = H.MakePair(H.Make(sum & 63), x7);
                        H.Act();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x7 : Array.Find(H.Pairs, H.Find).Item1), H.Pass(H.Make(36)));
                        object x15 = H.Func();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                }
                H.Direct();
                sum = sum * 5 + H.Use2(null, H.Func());
            }
            H.Direct();
            object x16 = H.Make(sum & 63);
            H.Direct();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                if (H.Rnd(2) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                H.Direct();
                                x1 = H.Pass(H.Pass(H.Make(sum & 63)));
                            }
                            return sum;
                        }
                        else
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                H.Direct();
                            }
                            catch (E2)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Pass(H.Func())));
                            }
                            H.Act();
                        }
                        GC.Collect();
                    }
                    if (H.Rnd(2) == 0)
                    {
                        H.Direct();
                    }
                    Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                }
            }
            catch (InvalidOperationException)
            {
                GC.Collect();
                sum = sum * 5 + H.Use2(H.Make(71), H.Make(23));
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception) when (H.Use(a0) != 38)
            {
                sum = sum * 5 + H.Use(x2);
                for (int i7 = 0; i7 < 2; i7++)
                {
                    x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func());
                    x3 = H.Func();
                    Pair p8 = H.MakePair(H.Make(sum & 63), x3);
                    sum = sum * 5 + H.Use(p8.B);
                }
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use2(x2, H.Make(47));
            object x9 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(sum & 63)));
            H.Next();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x1);
            object x5 = a0;
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(9));
            try
            {
                x2 = x5;
                object x6 = x3;
                H.Sort();
            }
            catch (E1)
            {
                GC.Collect();
                sum = sum * 5 + H.Use(x5);
            }
            H.Direct();
            for (int i7 = 0; i7 < 2; i7++)
            {
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x5);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                object x8 = H.Make(62);
                                C11.Touch();
                            }
                            catch (Exception)
                            {
                                object x9 = H.Func();
                                object x10 = H.Func();
                                sum = sum * 5 + H.Use(x5);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(H.Pass(a0), H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                            sum = sum * 5 + H.Use(x3);
                        }
                        GC.Collect();
                    }
                    finally
                    {
                        object x11 = H.Func();
                        x3 = H.Make(26);
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(24));
                    }
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    break;
                }
                sum = sum * 5 + H.Use(a0);
                H.Direct();
                sum = sum * 5 + H.Use(x1);
                object x12 = H.Make(sum & 63);
            }
            H.Sort();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                try
                {
                    object x3 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(70));
                    try
                    {
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                object x6 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x3, H.Pass(H.Make(sum & 63)));
                                x6 = H.Func();
                                a0 = a0;
                                x3 = H.Make(sum & 63);
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                GC.Collect();
                                H.Next();
                            }
                            catch (Exception)
                            {
                                Pair p7 = H.MakePair(H.Func(), x1);
                                a0 = H.Pass(H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            sum = sum * 5 + H.Use(x3);
                            a0 = H.Pass(H.Make(sum & 63));
                        }
                    }
                    finally
                    {
                        try
                        {
                            GC.WaitForPendingFinalizers();
                            x3 = H.Make(40);
                            GC.Collect();
                        }
                        catch (Exception)
                        {
                            a0 = H.Pass(H.Func());
                            sum = sum * 5 + H.Use2(x3, H.Make(98));
                        }
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                x1 = H.Func();
                                GC.WaitForPendingFinalizers();
                            }
                            catch (E1)
                            {
                                object x8 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                        }
                        else
                        {
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            Pair p9 = H.MakePair(x3, a0);
                        }
                        sum = sum * 5 + H.Use2(x3, H.Make(48));
                    }
                    H.Sort();
                    object x10 = Array.Find(H.Pairs, H.Find).Item1;
                }
                catch (E2)
                {
                    Pair p11 = H.MakePair(H.Make(sum & 63), x1);
                    Pair p12 = H.MakePair(H.Func(), p11.B);
                    sum = sum * 5 + H.Use(a0);
                }
                GC.WaitForPendingFinalizers();
            }
            else
            {
                a0 = H.Make(9);
            }
            x1 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Pass(H.Make(18)) : H.Make(sum & 63)) : a0);
            a0 = x1;
            H.Act();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(a0, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
            }
            catch (E2) when (H.Use(x1) != 16)
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    a0 = H.Make(sum & 63);
                    try
                    {
                        Pair p3 = H.MakePair(H.Pass(H.Make(1)), x1);
                        sum = sum * 5 + H.Use(x1);
                        try
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(48));
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception) when (H.Use(a0) != 30)
                        {
                            object x4 = H.Make(sum & 63);
                            Pair p5 = H.MakePair(H.Make(sum & 63), a0);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        catch (Exception) when (H.Use(x1) != 55)
                        {
                            object x6 = H.Func();
                            try
                            {
                                H.Next();
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use2(x1, p3.B);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                Pair p7 = H.MakePair(H.Func(), x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(17));
                        }
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(x1, a0);
                    }
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1) when (H.Use(x1) != 55)
                {
                    Pair p8 = H.MakePair(H.Pass(H.Make(58)), x1);
                    x1 = x1;
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use2(H.Func(), H.Make(44));
            }
            catch (Exception)
            {
                H.Direct();
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            H.Direct();
            sum = sum * 5 + H.Use(x1);
            object x9 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x1);
            object x10 = Array.Find(H.Pairs, H.Find).Item1;
            H.Act();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            C11.Touch();
            if (H.Rnd(3) == 0)
            {
                a0 = H.Make(26);
                if (H.Rnd(2) == 0)
                {
                    x2 = a0;
                    return sum;
                }
            }
            else
            {
                H.Act();
            }
            sum = sum * 5 + H.Use(a0);
            GC.Collect();
            object x4 = H.Make(35);
            if (H.Rnd(2) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
                object x5 = H.Make(77);
                GC.WaitForPendingFinalizers();
            }
            else
            {
                H.Direct();
            }
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Pair p4 = H.MakePair(H.Func(), a0);
            sum = sum * 5 + H.Use2(a0, H.Func());
            sum = sum * 5 + H.Use2(x2, H.Make(25));
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(a0);
            try
            {
                try
                {
                    Pair p5 = H.MakePair(a0, x2);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    x1 = x1;
                    object x6 = H.Pass(H.Make(13));
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    try
                    {
                        Pair p7 = H.MakePair(x1, x2);
                        try
                        {
                            object x8 = p7.A;
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Pair p9 = H.MakePair(H.Func(), x1);
                                return sum;
                            }
                            else
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            Pair p10 = H.MakePair(H.Make(13), a0);
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Act();
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (E1)
                    {
                        try
                        {
                            try
                            {
                                Pair p11 = H.MakePair(H.Make(5), a0);
                                a0 = H.Make(1);
                                object x12 = H.Func();
                                GC.Collect();
                            }
                            catch (E2)
                            {
                                Pair p13 = H.MakePair(a0, p4.B);
                                p4 = H.MakePair(a0, (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(97)));
                                sum = sum * 5 + H.Use2(a0, null);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Sort();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                p4 = H.MakePair(x2, H.Make(77));
                            }
                            catch (E2) when (H.Use(x2) != 55)
                            {
                                C10.Touch();
                                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            catch (Exception)
                            {
                                C13.Touch();
                                Pair p14 = H.MakePair(H.Make(sum & 63), p4.A);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Direct();
                            x1 = Array.Find(H.Pairs, H.Find).Item1;
                            sum = sum * 5 + H.Use2(a0, H.Func());
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Direct();
                        sum = sum * 5 + H.Use(x2);
                        throw;
                    }
                    x2 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Pass(x1), p4.A);
                }
                H.Next();
                object x15 = H.Make(sum & 63);
                H.Direct();
            }
            finally
            {
                x1 = H.Pass(H.Pass(H.Make(40)));
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use2(x2, H.Func());
            }
            H.Direct();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(a0, H.Make(32));
            H.Act();
            object x5 = H.Pass(H.Pass(x2));
            Array.Sort(H.Two, H.Cmp);
            for (int i6 = 0; i6 < 2; i6++)
            {
                H.Sort();
                try
                {
                    try
                    {
                        H.Next();
                        GC.WaitForPendingFinalizers();
                    }
                    catch (E1) when (H.Use(a0) != 29)
                    {
                        sum = sum * 5 + H.Use(x5);
                        sum = sum * 5 + H.Use(x2);
                        throw;
                    }
                }
                catch (E2)
                {
                    try
                    {
                        object x7 = H.Func();
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x5);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x2, x3);
                                throw;
                            }
                            H.Direct();
                        }
                        x5 = H.Pass(H.Make(sum & 63));
                        C10.Touch();
                    }
                    catch (Exception)
                    {
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use2(x5, H.Func());
                            Pair p8 = H.MakePair(H.Func(), x3);
                            sum = sum * 5 + H.Use2(x1, H.Make(37));
                        }
                        H.Sort();
                        x5 = (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(sum & 63)));
                        sum = sum * 5 + H.Use2(a0, H.Make(37));
                        throw;
                    }
                    H.Act();
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            Array.Sort(H.Two, H.Cmp);
            try
            {
                try
                {
                    object x9 = H.Func();
                    H.Sort();
                }
                catch (Exception)
                {
                    object x10 = H.Make(12);
                    sum = sum * 5 + H.Use(x2);
                    throw;
                }
                GC.Collect();
                x5 = H.Make(sum & 63);
                H.Next();
            }
            finally
            {
                x3 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(x2);
            }
            H.Act();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x3);
                    continue;
                }
                H.Act();
                sum = sum * 5 + H.Use(a0);
                break;
            }
            try
            {
                H.Act();
                for (int i5 = 0; i5 < 2; i5++)
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        try
                        {
                            try
                            {
                                object x7 = x2;
                            }
                            catch (InvalidOperationException)
                            {
                                Pair p8 = H.MakePair(H.Make(95), x3);
                                H.Sort();
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E1)
                        {
                            H.Sort();
                            x1 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            object x9 = H.Pass(H.Pass(H.Make(77)));
                            Pair p10 = H.MakePair(H.Pass(x1), x9);
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                        }
                        try
                        {
                            x1 = H.Make(32);
                            a0 = (H.Rnd(2) == 0 ? x2 : (H.Rnd(2) == 0 ? H.Pass(H.Make(66)) : H.Make(sum & 63)));
                            sum = sum * 5 + H.Use(x3);
                            C13.Touch();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x3);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use2(x2, H.Make(29));
                    }
                    try
                    {
                        C12.Touch();
                    }
                    catch (InvalidOperationException)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(10)), H.Make(sum & 63));
                                object x11 = a0;
                                H.Direct();
                            }
                            catch (E2) when (H.Use(a0) != 3)
                            {
                                x1 = H.Func();
                                x2 = H.Func();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception) when (H.Use(x3) != 30)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x1);
                            }
                            sum = sum * 5 + H.Use(x3);
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(x3);
                        }
                        C14.Touch();
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception) when (H.Use(x1) != 54)
                    {
                        a0 = (H.Rnd(2) == 0 ? null : H.Func());
                        object x12 = H.Make(21);
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    H.Act();
                    x3 = H.Make(sum & 63);
                    Pair p13 = H.MakePair(H.Pass(H.Make(89)), x3);
                    a0 = H.Make(sum & 63);
                }
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException)
            {
                object x14 = H.Make(87);
                x2 = H.Make(23);
                sum = sum * 5 + H.Use2(H.Make(73), H.Make(sum & 63));
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x1);
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x3);
                throw;
            }
            H.Act();
            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
            Pair p15 = H.MakePair(H.Pass(null), x1);
            H.Sort();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x2);
            try
            {
                try
                {
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        try
                        {
                            for (int i4 = 0; i4 < 2; i4++)
                            {
                                x1 = H.Make(sum & 63);
                                H.Direct();
                                GC.Collect();
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1) when (H.Use(x2) != 7)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Sort();
                                C12.Touch();
                                break;
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x2, a0);
                    }
                    catch (Exception)
                    {
                        object x5 = H.Make(18);
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    try
                    {
                        x2 = H.Make(99);
                        sum = sum * 5 + H.Use(x1);
                        if (H.Rnd(3) == 0)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                object x7 = H.Make(sum & 63);
                                object x8 = H.Make(50);
                                Pair p9 = H.MakePair(H.Make(sum & 63), x1);
                            }
                            return sum;
                        }
                        else
                        {
                            a0 = H.Pass(x2);
                        }
                        H.Direct();
                    }
                    catch (E1)
                    {
                        try
                        {
                            try
                            {
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                a0 = H.Make(sum & 63);
                            }
                            catch (E2)
                            {
                                x1 = H.Pass(H.Pass(H.Make(sum & 63)));
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                            }
                            H.Act();
                            H.Direct();
                            sum = sum * 5 + H.Use(x2);
                            H.Direct();
                        }
                        catch (E1) when (H.Use(x1) != 44)
                        {
                            C10.Touch();
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(x1, H.Make(14));
                        }
                        catch (Exception)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        H.Next();
                        object x10 = H.Pass(a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? null : H.Pass(H.Make(sum & 63))) : H.Make(sum & 63)));
                    throw;
                }
                H.Next();
                x2 = H.Make(sum & 63);
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                object x11 = null;
                sum = sum * 5 + H.Use2(a0, H.Make(21));
            }
            catch (Exception) when (H.Use(x1) != 50)
            {
                a0 = a0;
                C6.Touch();
                sum = sum * 5 + H.Use(x2);
            }
            H.Next();
            H.Act();
            object x12 = H.Func();
            sum = sum * 5 + H.Use2(H.Make(43), H.Func());
            Pair p13 = H.MakePair(H.Make(74), x2);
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
            if (H.Rnd(2) == 0)
            {
                x1 = H.Pass(H.Make(sum & 63));
                H.Next();
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        try
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                x1 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(54)) : H.Make(sum & 63)) : H.Make(55));
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x3);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            if (H.Rnd(3) == 0)
                            {
                                object x6 = H.Make(80);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(22));
                                return sum;
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                H.Next();
                                x2 = x2;
                                sum = sum * 5 + H.Use(a0);
                                object x8 = x3;
                                x3 = (H.Rnd(2) == 0 ? H.Pass((H.Rnd(2) == 0 ? H.Make(47) : H.Make(94))) : H.Func());
                            }
                            object x9 = H.Make(83);
                            sum = sum * 5 + H.Use(x3);
                        }
                        catch (Exception)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(a0, x1);
                            throw;
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use2(a0, H.Make(73));
                        a0 = H.Pass(H.Pass(H.Make(sum & 63)));
                    }
                    catch (E2)
                    {
                        Pair p10 = H.MakePair(H.Make(25), x3);
                        sum = sum * 5 + H.Use2(a0, x3);
                        sum = sum * 5 + H.Use(x3);
                    }
                    catch (Exception)
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Next();
                    H.Next();
                }
                else
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            for (int i11 = 0; i11 < 3; i11++)
                            {
                                H.Direct();
                                Pair p12 = H.MakePair(H.Make(sum & 63), x1);
                            }
                        }
                        catch (InvalidOperationException) when (H.Use(x2) != 47)
                        {
                            sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : x3));
                            H.Direct();
                            sum = sum * 5 + H.Use(x2);
                        }
                        Pair p13 = H.MakePair(H.Make(sum & 63), a0);
                        break;
                    }
                    x3 = (H.Rnd(2) == 0 ? H.Func() : H.Make(11));
                }
            }
            GC.Collect();
            sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
            object x14 = (H.Rnd(2) == 0 ? H.Make(92) : H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63))));
            H.Next();
            Pair p15 = H.MakePair((H.Rnd(2) == 0 ? null : null), a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                try
                {
                    H.Direct();
                }
                catch (Exception)
                {
                    if (H.Rnd(3) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            H.Next();
                            break;
                        }
                    }
                    else
                    {
                        sum = sum * 5 + H.Use(a0);
                        x3 = H.Make(sum & 63);
                    }
                    sum = sum * 5 + H.Use(x3);
                }
                object x6 = H.Make(sum & 63);
            }
            try
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        x1 = x1;
                        x3 = (H.Rnd(2) == 0 ? null : H.Func());
                    }
                    finally
                    {
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            Pair p8 = H.MakePair(x3, a0);
                            Pair p9 = H.MakePair(H.Func(), a0);
                            a0 = H.Make(sum & 63);
                            H.Next();
                            object x10 = Array.Find(H.Pairs, H.Find).Item1;
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Direct();
                }
                else
                {
                    Pair p11 = H.MakePair(x2, x1);
                    Pair p12 = H.MakePair(x2, p11.A);
                }
                H.Direct();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(x2, x2);
            }
            catch (Exception)
            {
                object x13 = H.Pass(H.Make(67));
                sum = sum * 5 + H.Use2(x1, H.Make(61));
            }
            H.Direct();
            GC.WaitForPendingFinalizers();
            H.Direct();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x1);
                GC.Collect();
                H.Sort();
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        object x4 = H.Make(sum & 63);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                H.Next();
                                H.Next();
                                object x6 = H.Make(92);
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Make(68), a0);
                            }
                            GC.Collect();
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Sort();
                                object x7 = H.Func();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1)), H.Func());
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Sort();
                            try
                            {
                                H.Next();
                                GC.Collect();
                                object x8 = H.Make(sum & 63);
                                C0.Touch();
                            }
                            finally
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            Pair p9 = H.MakePair(H.Make(9), x1);
                        }
                        sum = sum * 5 + H.Use2(a0, H.Make(30));
                        sum = sum * 5 + H.Use2(x1, a0);
                    }
                    H.Next();
                }
            }
            C7.Touch();
            x1 = H.Pass((H.Rnd(2) == 0 ? null : H.Pass(H.Make(46))));
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                try
                {
                    Pair p4 = H.MakePair(H.Make(71), a0);
                    H.Next();
                }
                finally
                {
                    Pair p5 = H.MakePair(H.Make(1), x2);
                    C5.Touch();
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use(x2);
                GC.Collect();
            }
            catch (E1) when (H.Use(a0) != 10)
            {
                sum = sum * 5 + H.Use2(H.Make(47), H.Make(sum & 63));
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, Array.Find(H.Pairs, H.Find).Item1);
                    Array.Sort(H.Two, H.Cmp);
                    if (H.Rnd(3) == 0)
                    {
                        H.Next();
                    }
                    else
                    {
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                            H.Next();
                        }
                        catch (E2)
                        {
                            x1 = H.Make(sum & 63);
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                    }
                }
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))));
            }
            H.Next();
            C2.Touch();
            Pair p6 = H.MakePair(H.Make(sum & 63), a0);
            a0 = Array.Find(H.Pairs, H.Find).Item1;
            x1 = H.Make(17);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Act();
            for (int i3 = 0; i3 < 2; i3++)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(a0, H.Make(76));
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        a0 = H.Make(75);
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                x1 = x1;
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            catch (E2)
                            {
                                C11.Touch();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            try
                            {
                                x1 = a0;
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(86));
                                C8.Touch();
                            }
                            catch (E2)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(53) : H.Make(43)));
                                throw;
                            }
                            catch (Exception)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Direct();
                        }
                        catch (E1)
                        {
                            object x4 = H.Func();
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x1);
                        }
                    }
                    else
                    {
                        try
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                H.Sort();
                                x1 = a0;
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            object x6 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            a0 = Array.Find(H.Pairs, H.Find).Item1;
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(x1, a0);
                        }
                        H.Next();
                        x1 = H.Func();
                    }
                    H.Sort();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(H.Make(37), H.Make(sum & 63));
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(x1, H.Func());
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            object x7 = H.Func();
            object x8 = null;
        }
        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F36(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            x2 = H.Make(sum & 63);
            for (int i4 = 0; i4 < 2; i4++)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : x1));
                    }
                    catch (E1) when (H.Use(a0) != 9)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                Pair p6 = H.MakePair(H.Make(19), x1);
                                object x7 = H.Make(sum & 63);
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(x2, H.Func());
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                GC.Collect();
                            }
                            finally
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        else
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x8 = H.Pass(H.Pass(H.Make(sum & 63)));
                                GC.Collect();
                            }
                            else
                            {
                                H.Act();
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, a0);
                    }
                    H.Next();
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(x2, H.Func());
                    }
                    finally
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                            try
                            {
                                object x9 = H.Func();
                                x9 = H.Make(sum & 63);
                                H.Direct();
                            }
                            finally
                            {
                                x2 = H.Make(sum & 63);
                                x2 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Next();
                            H.Direct();
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(77));
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    object x10 = H.Pass(H.Make(93));
                }
                x2 = H.Make(sum & 63);
            }
            H.Sort();
            H.Direct();
            a0 = H.Make(83);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                H.Direct();
                if (H.Rnd(2) == 0)
                {
                    Pair p3 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                    Pair p4 = H.MakePair((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : x1) : p3.A), a0);
                }
                if (H.Rnd(3) == 0)
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                        H.Next();
                        object x6 = x1;
                        object x7 = H.Make(sum & 63);
                    }
                    if (H.Rnd(3) == 0)
                    {
                        object x8 = H.Make(56);
                        break;
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                H.Act();
            }
            finally
            {
                H.Sort();
                sum = sum * 5 + H.Use(a0);
            }
            H.Direct();
            try
            {
                sum = sum * 5 + H.Use(a0);
                try
                {
                    H.Sort();
                }
                catch (Exception)
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        x1 = H.Func();
                        sum = sum * 5 + H.Use2(a0, x1);
                    }
                    catch (E1) when (H.Use(x1) != 37)
                    {
                        GC.Collect();
                        if (H.Rnd(3) == 0)
                        {
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use2(x1, H.Make(65));
                                object x10 = H.Pass(H.Pass(H.Make(36)));
                                x1 = x1;
                            }
                        }
                        else
                        {
                            try
                            {
                                x1 = x1;
                                x1 = H.Make(sum & 63);
                                C9.Touch();
                            }
                            catch (E2)
                            {
                                Pair p11 = H.MakePair(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Direct();
                            GC.WaitForPendingFinalizers();
                        }
                        sum = sum * 5 + H.Use2(H.Make(71), a0);
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            C9.Touch();
            object x12 = a0;
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                sum = sum * 5 + H.Use(x3);
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        object x6 = H.Func();
                    }
                    finally
                    {
                        if (H.Rnd(3) == 0)
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                sum = sum * 5 + H.Use2(x3, x3);
                                sum = sum * 5 + H.Use2(H.Make(3), H.Make(50));
                            }
                            x2 = H.Make(89);
                            try
                            {
                                object x8 = H.Pass(H.Pass(H.Pass(H.Make(sum & 63))));
                                H.Sort();
                            }
                            finally
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(x1, H.Make(80));
                            }
                            H.Next();
                        }
                        else
                        {
                            if (H.Rnd(3) == 0)
                            {
                                x3 = H.Make(64);
                                sum = sum * 5 + H.Use(a0);
                            }
                            else
                            {
                                object x9 = H.Make(62);
                            }
                            C3.Touch();
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    x1 = x1;
                    x1 = H.Pass(H.Pass(H.Pass(H.Make(sum & 63))));
                    break;
                }
                else
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Func(), H.Func());
                        try
                        {
                            object x10 = H.Make(27);
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                Pair p11 = H.MakePair(H.Make(38), x1);
                                a0 = x10;
                                H.Direct();
                            }
                            catch (E2)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(x10);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(96));
                        }
                        GC.Collect();
                        object x12 = H.Make(53);
                    }
                    catch (Exception)
                    {
                        object x13 = H.Pass(x1);
                        x1 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Direct();
                }
            }
            H.Sort();
            sum = sum * 5 + H.Use2(a0, H.Make(77));
            object x14 = (H.Rnd(2) == 0 ? H.Make(37) : H.Pass(H.Make(sum & 63)));
            Pair p15 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? H.Make(24) : a0)), x3);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                sum = sum * 5 + H.Use(a0);
            }
            finally
            {
                object x4 = x2;
                sum = sum * 5 + H.Use(x2);
            }
            H.Direct();
            try
            {
                x2 = H.Make(47);
                a0 = H.Pass(H.Make(sum & 63));
                GC.Collect();
            }
            finally
            {
                sum = sum * 5 + H.Use2(a0, H.Make(93));
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    }
                    else
                    {
                        try
                        {
                            try
                            {
                                Pair p5 = H.MakePair(H.Func(), x1);
                                object x6 = H.Func();
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                            }
                            finally
                            {
                                x1 = H.Make(sum & 63);
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Func() : H.Make(44)));
                            }
                            H.Next();
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        H.Next();
                    }
                }
                catch (InvalidOperationException)
                {
                    object x7 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception) when (H.Use(x1) != 56)
                {
                    H.Next();
                    a0 = null;
                    sum = sum * 5 + H.Use2(H.Make(36), H.Make(sum & 63));
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
            }
            H.Next();
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
            object x8 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
            x2 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(94));
            C2.Touch();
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
                Array.Sort(H.Two, H.Cmp);
                object x5 = H.Func();
                Array.Sort(H.Two, H.Cmp);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException)
            {
                GC.Collect();
                sum = sum * 5 + H.Use2(a0, null);
            }
            H.Direct();
            if (H.Rnd(3) == 0)
            {
                try
                {
                    try
                    {
                        C13.Touch();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                x3 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? a0 : H.Make(sum & 63)));
                                H.Direct();
                            }
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use2(x3, a0);
                        }
                        object x8 = a0;
                        sum = sum * 5 + H.Use(x1);
                    }
                }
                catch (Exception)
                {
                    x2 = H.Make(42);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(84);
            sum = sum * 5 + H.Use(x4);
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x2);
            for (int i5 = 0; i5 < 3; i5++)
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    Pair p7 = H.MakePair(H.Make(sum & 63), x2);
                    H.Act();
                    sum = sum * 5 + H.Use2(p7.A, H.Make(sum & 63));
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1)
                    {
                        Pair p8 = H.MakePair(null, x4);
                        sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(50)));
                        throw;
                    }
                }
                GC.Collect();
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(x2);
                try
                {
                    GC.WaitForPendingFinalizers();
                    H.Act();
                }
                catch (E2)
                {
                    try
                    {
                        H.Sort();
                        try
                        {
                            try
                            {
                                x1 = x1;
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x2);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, a0);
                            }
                            GC.Collect();
                            Pair p4 = H.MakePair(H.Pass(a0), a0);
                            H.Next();
                        }
                        catch (Exception) when (H.Use(x2) != 55)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                GC.WaitForPendingFinalizers();
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException) when (H.Use(x1) != 60)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        object x5 = H.Make(7);
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                    }
                    C13.Touch();
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        object x7 = H.Make(sum & 63);
                        H.Next();
                        Pair p8 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(Array.Find(H.Pairs, H.Find).Item1) : H.Make(9)), x1);
                    }
                    sum = sum * 5 + H.Use2(x1, H.Make(47));
                }
                H.Next();
                continue;
            }
            sum = sum * 5 + H.Use2(x2, H.Pass(x2));
            H.Next();
            H.Next();
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Func()));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            Pair p5 = H.MakePair(H.Make(sum & 63), x1);
            object x6 = H.Make(60);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(x6, H.Func());
            H.Act();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            try
            {
                H.Direct();
                try
                {
                    a0 = x1;
                }
                finally
                {
                    object x3 = H.Make(58);
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(47)), H.Make(64));
                }
                H.Act();
                GC.Collect();
                H.Sort();
            }
            catch (Exception)
            {
                try
                {
                    a0 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                                GC.Collect();
                                object x6 = x1;
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            sum = sum * 5 + H.Use(a0);
                            H.Sort();
                        }
                        H.Act();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1)
                    {
                        x1 = H.Make(87);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Direct();
                    H.Act();
                }
                finally
                {
                    sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(77) : H.Make(63)), a0);
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            x1 = H.Make(43);
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Make(62)), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            GC.Collect();
            H.Direct();
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    H.Sort();
                    return sum;
                }
                else
                {
                    object x4 = H.Make(sum & 63);
                    H.Direct();
                }
                continue;
            }
            else
            {
                sum = sum * 5 + H.Use(x2);
            }
            x2 = H.Make(45);
            Pair p5 = H.MakePair(H.Make(sum & 63), x1);
            object x6 = H.Make(sum & 63);
            a0 = x1;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            object x4 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use2(x4, (H.Rnd(2) == 0 ? H.Make(7) : H.Make(93)));
            try
            {
                if (H.Rnd(2) == 0)
                {
                    object x5 = x4;
                }
            }
            finally
            {
                Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                sum = sum * 5 + H.Use(x2);
            }
            H.Direct();
            try
            {
                sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
            }
            catch (InvalidOperationException)
            {
                x4 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(H.Make(50), H.Pass(H.Pass(H.Make(95))));
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(H.Pass(H.Make(sum & 63)), x2);
            if (H.Rnd(2) == 0)
            {
                try
                {
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    GC.Collect();
                }
                catch (InvalidOperationException) when (H.Use(x2) != 16)
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        try
                        {
                            Pair p7 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), x3);
                            H.Next();
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E1)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                p5 = H.MakePair(p5.B, x1);
                                x2 = H.Make(sum & 63);
                            }
                            try
                            {
                                object x8 = H.Func();
                                H.Direct();
                                H.Next();
                            }
                            catch (Exception)
                            {
                                object x9 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(64)) : H.Make(52));
                                sum = sum * 5 + H.Use2(H.Make(42), x2);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x2);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use2(null, H.Make(77));
                }
                x3 = H.Make(sum & 63);
            }
            else
            {
                try
                {
                    H.Sort();
                    if (H.Rnd(3) == 0)
                    {
                        x2 = H.Make(98);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception) when (H.Use(x3) != 42)
                {
                    try
                    {
                        try
                        {
                            for (int i10 = 0; i10 < 2; i10++)
                            {
                                object x11 = Array.Find(H.Pairs, H.Find).Item1;
                                H.Act();
                                object x12 = x2;
                            }
                            x1 = x3;
                            C0.Touch();
                        }
                        finally
                        {
                            Array.Sort(H.Two, H.Cmp);
                            Pair p13 = H.MakePair((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass(H.Pass(H.Make(79)))), x3);
                            sum = sum * 5 + H.Use(p5.A);
                        }
                        H.Sort();
                    }
                    catch (InvalidOperationException)
                    {
                        x3 = H.Make(sum & 63);
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1)));
                    }
                    sum = sum * 5 + H.Use2(p5.A, (H.Rnd(2) == 0 ? p5.A : Array.Find(H.Pairs, H.Find).Item1));
                }
                x1 = H.Make(sum & 63);
            }
            sum = sum * 5 + H.Use(x3);
            object x14 = H.Make(sum & 63);
            x3 = H.Pass(H.Make(sum & 63));
            x1 = H.Make(52);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            Pair p5 = H.MakePair((H.Rnd(2) == 0 ? x3 : (H.Rnd(2) == 0 ? H.Pass(H.Make(56)) : H.Make(sum & 63))), x1);
            sum = sum * 5 + H.Use(p5.A);
            for (int i6 = 0; i6 < 2; i6++)
            {
                if (H.Rnd(2) == 0)
                {
                    try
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
                                object x7 = H.Pass(H.Pass(x3));
                                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                            }
                            finally
                            {
                                object x9 = H.Make(51);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                        }
                        GC.WaitForPendingFinalizers();
                        x2 = p5.A;
                        p5 = H.MakePair(x2, H.Make(64));
                        H.Direct();
                    }
                    finally
                    {
                        x2 = a0;
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(50));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    a0 = H.Make(sum & 63);
                }
                else
                {
                    p5 = H.MakePair(x3, a0);
                }
                H.Sort();
                sum = sum * 5 + H.Use(a0);
            }
            a0 = H.Make(39);
            GC.Collect();
            sum = sum * 5 + H.Use2(x1, H.Make(74));
        }
        sum = sum * 5 + H.Use2(a0, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use(x1);
                GC.WaitForPendingFinalizers();
            }
            catch (InvalidOperationException) when (H.Use(x1) != 24)
            {
                H.Direct();
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(a0, H.Make(12));
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            if (H.Rnd(2) == 0)
            {
                a0 = x1;
            }
            else
            {
                try
                {
                    try
                    {
                        C0.Touch();
                        sum = sum * 5 + H.Use(a0);
                        object x3 = H.Make(87);
                    }
                    finally
                    {
                        GC.Collect();
                        H.Direct();
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                }
                catch (InvalidOperationException) when (H.Use(a0) != 10)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
            }
            sum = sum * 5 + H.Use(a0);
            try
            {
                try
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    a0 = x1;
                    Pair p4 = H.MakePair(x1, x1);
                    H.Act();
                }
                catch (Exception)
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                Array.Sort(H.Two, H.Cmp);
                try
                {
                    try
                    {
                        object x5 = H.Make(sum & 63);
                        x5 = H.Pass(H.Make(47));
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(H.Make(72), H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                    }
                    H.Next();
                }
                catch (E2)
                {
                    object x6 = H.Pass(a0);
                    sum = sum * 5 + H.Use2(a0, H.Make(10));
                }
                H.Next();
            }
            catch (E1)
            {
                Pair p7 = H.MakePair(H.Make(83), a0);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                Pair p8 = H.MakePair(H.Func(), a0);
                H.Next();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            }
            Pair p9 = H.MakePair(H.Make(sum & 63), a0);
            a0 = x1;
        }
        sum = sum * 5 + H.Use2(a0, H.Make(98));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(x2, H.Make(43));
            GC.WaitForPendingFinalizers();
            for (int i5 = 0; i5 < 3; i5++)
            {
                try
                {
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(x2) : H.Make(6)), H.Pass(H.Make(sum & 63)));
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Func())), Array.Find(H.Pairs, H.Find).Item1);
                    GC.Collect();
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception) when (H.Use(a0) != 34)
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            H.Next();
                            break;
                        }
                        else
                        {
                            Pair p8 = H.MakePair(H.Make(7), x1);
                            Pair p9 = H.MakePair(H.Make(60), x3);
                        }
                        object x10 = H.Func();
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Make(31) : H.Make(sum & 63)));
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x3);
                    throw;
                }
                C10.Touch();
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(81)));
                object x11 = H.Pass(x1);
                sum = sum * 5 + H.Use2(x1, x1);
            }
            object x12 = H.Make(41);
            sum = sum * 5 + H.Use2(x1, H.Make(82));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(60));
                    Pair p3 = H.MakePair(H.Make(sum & 63), a0);
                }
                else
                {
                    GC.WaitForPendingFinalizers();
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        object x6 = H.Make(7);
                        H.Act();
                        x1 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Direct();
                    x1 = H.Pass(H.Make(55));
                    Pair p7 = H.MakePair(H.Make(51), a0);
                    p7 = H.MakePair(x1, H.Make(sum & 63));
                }
                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
            }
            H.Sort();
            C1.Touch();
            object x8 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
            Pair p9 = H.MakePair(H.Make(sum & 63), x8);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            GC.Collect();
            Array.Sort(H.Two, H.Cmp);
            H.Direct();
            sum = sum * 5 + H.Use(a0);
            H.Act();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            sum = sum * 5 + H.Use(a0);
            try
            {
                if (H.Rnd(2) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        a0 = H.Func();
                        continue;
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                object x4 = (H.Rnd(2) == 0 ? H.Make(25) : x3);
                for (int i5 = 0; i5 < 2; i5++)
                {
                    try
                    {
                        try
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                                sum = sum * 5 + H.Use(a0);
                                object x7 = x3;
                                GC.Collect();
                            }
                            a0 = H.Make(82);
                            sum = sum * 5 + H.Use2(x3, H.Make(9));
                            H.Direct();
                        }
                        catch (E1)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? H.Make(66) : H.Pass(x4)));
                        }
                        catch (Exception)
                        {
                            GC.WaitForPendingFinalizers();
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Act();
                    H.Direct();
                }
                H.Act();
            }
            catch (Exception) when (H.Use(x3) != 59)
            {
                sum = sum * 5 + H.Use(x3);
                Pair p8 = H.MakePair(H.Make(sum & 63), x3);
                sum = sum * 5 + H.Use(x3);
            }
            GC.Collect();
            object x9 = Array.Find(H.Pairs, H.Find).Item1;
            x3 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                sum = sum * 5 + H.Use(a0);
                x2 = H.Pass(H.Make(44));
                H.Direct();
            }
            H.Next();
            sum = sum * 5 + H.Use2(x3, a0);
            sum = sum * 5 + H.Use(x3);
            try
            {
                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                for (int i6 = 0; i6 < 3; i6++)
                {
                    sum = sum * 5 + H.Use(x1);
                    if (H.Rnd(2) == 0)
                    {
                        x1 = H.Make(sum & 63);
                        object x7 = H.Make(sum & 63);
                    }
                    else
                    {
                        GC.WaitForPendingFinalizers();
                    }
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(56))), null);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            sum = sum * 5 + H.Use(x3);
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Func(), x3);
                                a0 = H.Func();
                                H.Direct();
                            }
                            finally
                            {
                                H.Act();
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                            }
                            H.Direct();
                            H.Next();
                            sum = sum * 5 + H.Use(x2);
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Next();
                }
            }
            catch (E2)
            {
                x1 = x3;
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x3);
                object x9 = (H.Rnd(2) == 0 ? H.Pass(H.Make(23)) : H.Func());
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(61));
            }
            H.Next();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                H.Direct();
                x2 = a0;
                sum = sum * 5 + H.Use(x2);
                try
                {
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        object x7 = H.Pass(a0);
                        object x8 = H.Func();
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    object x9 = H.Make(sum & 63);
                    if (H.Rnd(2) == 0)
                    {
                        for (int i10 = 0; i10 < 3; i10++)
                        {
                            x2 = H.Pass(x9);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                            Array.Sort(H.Two, H.Cmp);
                            x3 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                        }
                        for (int i11 = 0; i11 < 3; i11++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Pair p12 = H.MakePair(H.Pass(H.Pass(H.Make(sum & 63))), x9);
                                break;
                            }
                            try
                            {
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                                C6.Touch();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(H.Make(30), H.Make(61));
                                C6.Touch();
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                        }
                    }
                    sum = sum * 5 + H.Use(x3);
                }
            }
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            H.Direct();
            Pair p13 = H.MakePair(H.Make(15), x3);
        }
        sum = sum * 5 + H.Use2(x3, H.Make(8));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
            sum = sum * 5 + H.Use(a0);
            Pair p4 = H.MakePair(H.Make(56), a0);
            H.Sort();
        }
        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(39)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = (H.Rnd(2) == 0 ? null : H.Make(sum & 63));
            x1 = H.Make(sum & 63);
            try
            {
                sum = sum * 5 + H.Use(x2);
                H.Next();
            }
            catch (InvalidOperationException)
            {
                try
                {
                    sum = sum * 5 + H.Use(x3);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    object x6 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(52) : H.Make(78)) : H.Make(sum & 63)));
                }
                catch (Exception)
                {
                    try
                    {
                        x2 = H.Make(sum & 63);
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            sum = sum * 5 + H.Use2(x2, H.Make(33));
                            H.Direct();
                            try
                            {
                                object x8 = x2;
                                object x9 = H.Func();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Pair p10 = H.MakePair(H.Func(), x3);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x5);
                                C9.Touch();
                                sum = sum * 5 + H.Use(x2);
                            }
                        }
                        H.Next();
                    }
                    catch (InvalidOperationException) when (H.Use(x2) != 17)
                    {
                        sum = sum * 5 + H.Use2(x5, (H.Rnd(2) == 0 ? H.Make(24) : H.Make(30)));
                        C12.Touch();
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    H.Direct();
                    H.Act();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(H.Make(40), (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
            }
            H.Act();
            sum = sum * 5 + H.Use(x5);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(x2, H.Make(13));
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x1);
            H.Direct();
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                try
                {
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(48) : H.Func()), H.Make(15));
                    object x3 = null;
                    H.Sort();
                }
                catch (E2)
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(x1);
                    }
                    else
                    {
                        try
                        {
                            try
                            {
                                a0 = H.Make(sum & 63);
                                GC.Collect();
                                H.Direct();
                            }
                            catch (E2)
                            {
                                object x4 = H.Func();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                object x5 = H.Make(37);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                Pair p7 = H.MakePair(x1, x1);
                                object x8 = H.Make(sum & 63);
                                Pair p9 = H.MakePair(H.Make(sum & 63), x8);
                                H.Sort();
                            }
                            sum = sum * 5 + H.Use2(x1, a0);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            for (int i10 = 0; i10 < 2; i10++)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                                object x11 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                                x11 = Array.Find(H.Pairs, H.Find).Item1;
                            }
                            sum = sum * 5 + H.Use2(H.Make(7), H.Make(sum & 63));
                        }
                        H.Direct();
                        for (int i12 = 0; i12 < 2; i12++)
                        {
                            H.Next();
                            H.Act();
                            try
                            {
                                a0 = H.Func();
                                H.Act();
                                object x13 = H.Make(25);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(H.Make(82), H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Func()));
                }
                H.Next();
                GC.Collect();
            }
            catch (E2)
            {
                H.Direct();
                object x14 = H.Make(67);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                Pair p15 = H.MakePair(H.Make(sum & 63), x1);
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(x1, a0);
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(x1, x1);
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
