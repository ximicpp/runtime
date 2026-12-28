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
            object x3 = H.Make(75);
            try
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    try
                    {
                        try
                        {
                            x3 = H.Pass(H.Pass(H.Pass(H.Make(11))));
                            H.Next();
                        }
                        catch (Exception)
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                GC.Collect();
                                x3 = (H.Rnd(2) == 0 ? a0 : x3);
                            }
                            sum = sum * 5 + H.Use2(x3, H.Make(77));
                        }
                        H.Next();
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                x3 = H.Make(sum & 63);
                                break;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(49));
                                object x6 = null;
                            }
                            H.Act();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Func(), x3);
                                H.Sort();
                                H.Act();
                            }
                            catch (Exception)
                            {
                                object x7 = x1;
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use2(x1, H.Pass(x1));
                        }
                        H.Act();
                    }
                    catch (Exception)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                            }
                            catch (E2)
                            {
                                C8.Touch();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? x3 : H.Make(24)) : x3), H.Make(sum & 63));
                            }
                            else
                            {
                                H.Next();
                                H.Direct();
                            }
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    H.Act();
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    }
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        object x8 = H.Make(sum & 63);
                        GC.Collect();
                        H.Direct();
                    }
                    catch (Exception) when (H.Use(x3) != 37)
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), null);
                    }
                    H.Next();
                    object x9 = H.Func();
                    object x10 = H.Pass(H.Make(sum & 63));
                }
                object x11 = H.Make(sum & 63);
            }
            catch (InvalidOperationException) when (H.Use(a0) != 12)
            {
                object x12 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x12);
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            catch (Exception) when (H.Use(x3) != 49)
            {
                H.Next();
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(8));
            object x13 = H.Func();
            object x14 = x1;
            object x15 = x13;
        }
        sum = sum * 5 + H.Use2(H.Make(66), null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = a0;
            H.Next();
            Array.Sort(H.Two, H.Cmp);
            try
            {
                C3.Touch();
                try
                {
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        sum = sum * 5 + H.Use(x1);
                        H.Act();
                    }
                    C2.Touch();
                }
                finally
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(a0, x1);
                }
                try
                {
                    GC.WaitForPendingFinalizers();
                    if (H.Rnd(2) == 0)
                    {
                        a0 = a0;
                        try
                        {
                            for (int i4 = 0; i4 < 2; i4++)
                            {
                                H.Act();
                                object x5 = H.Make(sum & 63);
                            }
                            a0 = H.Make(16);
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                H.Next();
                                H.Next();
                            }
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                Pair p8 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                            }
                            Pair p9 = H.MakePair(H.Func(), a0);
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(57) : H.Make(16)), H.Make(sum & 63));
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    else
                    {
                        x1 = a0;
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use2(a0, H.Make(26));
                    H.Direct();
                }
                catch (InvalidOperationException)
                {
                    a0 = x1;
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
            }
            catch (E1)
            {
                a0 = x1;
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(97)));
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                throw;
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
            object x10 = H.Pass(H.Make(sum & 63));
            H.Direct();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(32)) : H.Make(93)));
            for (int i3 = 0; i3 < 2; i3++)
            {
                object x4 = H.Make(27);
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use2(a0, a0);
                        sum = sum * 5 + H.Use(x4);
                        break;
                    }
                    Pair p5 = H.MakePair(H.Make(31), x4);
                    GC.Collect();
                }
                finally
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x4);
                }
                H.Direct();
                Array.Sort(H.Two, H.Cmp);
            }
            a0 = H.Make(54);
            try
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                H.Next();
                                a0 = H.Make(sum & 63);
                                C3.Touch();
                            }
                            catch (InvalidOperationException)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            H.Next();
                            object x6 = H.Make(sum & 63);
                        }
                        sum = sum * 5 + H.Use(a0);
                        break;
                    }
                    H.Direct();
                }
                catch (Exception)
                {
                    H.Act();
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                }
                GC.WaitForPendingFinalizers();
                H.Next();
                H.Act();
            }
            catch (E2)
            {
                GC.WaitForPendingFinalizers();
                a0 = H.Func();
                sum = sum * 5 + H.Use2(x1, H.Make(72));
            }
            H.Direct();
            Pair p7 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(69))) : H.Make(sum & 63)), a0);
            sum = sum * 5 + H.Use2(H.Make(89), H.Pass(null));
            x1 = H.Make(6);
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
            if (H.Rnd(3) == 0)
            {
                a0 = H.Make(28);
                H.Next();
                Pair p5 = H.MakePair(H.Make(sum & 63), a0);
            }
            else
            {
                try
                {
                    sum = sum * 5 + H.Use(x2);
                }
                catch (E1)
                {
                    Pair p6 = H.MakePair(H.Make(3), x1);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                catch (Exception) when (H.Use(x1) != 40)
                {
                    sum = sum * 5 + H.Use(a0);
                    x3 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x2);
                }
                H.Sort();
            }
            H.Direct();
            if (H.Rnd(3) == 0)
            {
                C0.Touch();
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            H.Sort();
                            a0 = H.Make(sum & 63);
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(x3);
                        }
                        continue;
                    }
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        H.Next();
                        GC.Collect();
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            H.Direct();
                        }
                        catch (E2) when (H.Use(x3) != 31)
                        {
                            Pair p8 = H.MakePair(a0, x1);
                            sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Make(55) : H.Make(sum & 63)));
                            throw;
                        }
                        C1.Touch();
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    try
                    {
                        object x9 = H.Make(sum & 63);
                        H.Direct();
                    }
                    finally
                    {
                        a0 = a0;
                        sum = sum * 5 + H.Use2(x3, H.Make(3));
                    }
                    H.Next();
                    sum = sum * 5 + H.Use2(H.Make(18), H.Make(72));
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                    a0 = H.Make(0);
                    sum = sum * 5 + H.Use(x1);
                }
                C12.Touch();
                H.Next();
            }
            x1 = H.Make(sum & 63);
            a0 = H.Pass(H.Func());
            x3 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Direct();
            a0 = H.Func();
            try
            {
                x1 = x1;
                sum = sum * 5 + H.Use(x1);
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    try
                    {
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            a0 = x1;
                            if (H.Rnd(2) == 0)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Make(70) : (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63))));
                            }
                            else
                            {
                                object x5 = H.Make(sum & 63);
                                object x6 = H.Make(sum & 63);
                            }
                            H.Direct();
                        }
                        try
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                GC.Collect();
                                object x8 = H.Make(sum & 63);
                            }
                            if (H.Rnd(2) == 0)
                            {
                                GC.WaitForPendingFinalizers();
                                a0 = x1;
                                H.Direct();
                                break;
                            }
                            object x9 = H.Make(13);
                        }
                        catch (E1) when (H.Use(a0) != 3)
                        {
                            object x10 = (H.Rnd(2) == 0 ? H.Make(38) : x1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception) when (H.Use(x1) != 15)
                        {
                            C14.Touch();
                            Pair p11 = H.MakePair(H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(32)))), x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Act();
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(x1) != 25)
                    {
                        a0 = H.Make(65);
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                    }
                    catch (Exception)
                    {
                        object x12 = (H.Rnd(2) == 0 ? H.Make(5) : H.Make(sum & 63));
                        x1 = H.Func();
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.WaitForPendingFinalizers();
                    a0 = H.Func();
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x1);
            Pair p13 = H.MakePair(H.Make(25), x1);
            a0 = a0;
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            GC.Collect();
            object x4 = H.Make(8);
            sum = sum * 5 + H.Use2(x1, H.Func());
            sum = sum * 5 + H.Use(a0);
            try
            {
                try
                {
                    try
                    {
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(a0);
                        H.Next();
                        H.Next();
                    }
                    catch (E1) when (H.Use(x2) != 12)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(x1) != 27)
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use(a0);
                    }
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        H.Direct();
                        if (H.Rnd(2) == 0)
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                x4 = H.Make(sum & 63);
                                H.Act();
                            }
                            sum = sum * 5 + H.Use2(x1, H.Make(31));
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                object x7 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(a0);
                                GC.WaitForPendingFinalizers();
                            }
                            catch (Exception)
                            {
                                GC.Collect();
                                H.Sort();
                                sum = sum * 5 + H.Use(x2);
                            }
                            C10.Touch();
                        }
                        sum = sum * 5 + H.Use(x4);
                    }
                    H.Next();
                    H.Direct();
                }
                catch (InvalidOperationException)
                {
                    object x8 = H.Make(sum & 63);
                    x2 = H.Func();
                    sum = sum * 5 + H.Use(x4);
                }
                H.Direct();
            }
            catch (Exception) when (H.Use(a0) != 3)
            {
                H.Next();
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(11));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                Pair p6 = H.MakePair(H.Make(86), x2);
                            }
                            catch (E1) when (H.Use(x3) != 41)
                            {
                                Pair p7 = H.MakePair(H.Func(), x3);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            else
                            {
                                object x8 = H.Pass(H.Pass(a0));
                            }
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                            throw;
                        }
                        H.Act();
                    }
                    catch (InvalidOperationException) when (H.Use(x2) != 27)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Direct();
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Direct();
                            }
                        }
                        catch (Exception)
                        {
                            try
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(x1, x3);
                                H.Sort();
                            }
                            finally
                            {
                                x1 = H.Make(65);
                                C12.Touch();
                                sum = sum * 5 + H.Use(x2);
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                x1 = H.Func();
                                Pair p9 = H.MakePair(a0, x2);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                x2 = H.Make(12);
                                x2 = H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(42)) : a0));
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Func() : H.Func()));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                                throw;
                            }
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        H.Next();
                        C4.Touch();
                        sum = sum * 5 + H.Use(x3);
                    }
                    catch (Exception)
                    {
                        x1 = null;
                        sum = sum * 5 + H.Use(x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Act();
                }
            }
            finally
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(H.Make(35), H.Make(12));
            }
            x2 = H.Make(sum & 63);
            H.Act();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                sum = sum * 5 + H.Use2(x3, H.Make(6));
                x1 = H.Func();
            }
            catch (E1)
            {
                H.Next();
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
            }
            Array.Sort(H.Two, H.Cmp);
            x2 = H.Make(62);
            object x5 = H.Make(sum & 63);
            try
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        H.Sort();
                        H.Direct();
                        break;
                    }
                    else
                    {
                        a0 = H.Make(32);
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x6 = H.Pass(a0);
                                H.Direct();
                                break;
                            }
                            else
                            {
                                object x7 = H.Make(sum & 63);
                            }
                            C10.Touch();
                        }
                        catch (E2)
                        {
                            Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            x3 = x1;
                            sum = sum * 5 + H.Use2(x3, H.Pass(H.Make(93)));
                            throw;
                        }
                        GC.Collect();
                    }
                    GC.Collect();
                }
                finally
                {
                    object x9 = H.Func();
                    object x10 = H.Make(63);
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                object x11 = H.Make(35);
            }
            catch (E1) when (H.Use(x2) != 9)
            {
                object x12 = H.Make(76);
                H.Direct();
                sum = sum * 5 + H.Use(x2);
                throw;
            }
            sum = sum * 5 + H.Use(x3);
            Pair p13 = H.MakePair(H.Make(66), x3);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = H.Make(78);
            H.Sort();
            if (H.Rnd(3) == 0)
            {
                GC.Collect();
                continue;
            }
            H.Act();
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    try
                    {
                        for (int i4 = 0; i4 < 3; i4++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(15));
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 2)
                            {
                                object x5 = null;
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                                throw;
                            }
                            catch (Exception) when (H.Use(a0) != 21)
                            {
                                a0 = a0;
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(41));
                                sum = sum * 5 + H.Use2(a0, H.Func());
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                        }
                        object x6 = H.Make(sum & 63);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        object x7 = H.Pass(H.Make(52));
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(a0);
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                }
                catch (E2)
                {
                    H.Act();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                }
                catch (Exception)
                {
                    x1 = H.Func();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
            }
            x1 = x1;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(x1);
                object x3 = H.Func();
                break;
            }
            try
            {
                a0 = H.Make(sum & 63);
            }
            catch (E1)
            {
                try
                {
                    sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        sum = sum * 5 + H.Use(a0);
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            try
                            {
                                x1 = H.Pass(H.Make(sum & 63));
                                H.Next();
                            }
                            finally
                            {
                                a0 = (H.Rnd(2) == 0 ? H.Func() : H.Func());
                                H.Act();
                                sum = sum * 5 + H.Use(a0);
                            }
                            object x6 = H.Make(sum & 63);
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                H.Direct();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(x6, (H.Rnd(2) == 0 ? x6 : H.Make(sum & 63)));
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                            }
                            catch (Exception) when (H.Use(a0) != 46)
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x7 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use2(H.Pass(x1), H.Pass(H.Make(59)));
                            }
                            GC.Collect();
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                C14.Touch();
                            }
                            catch (Exception) when (H.Use(a0) != 14)
                            {
                                sum = sum * 5 + H.Use2(x6, H.Func());
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Act();
                        }
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                H.Direct();
                                H.Direct();
                                object x8 = a0;
                                H.Sort();
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x1);
                                GC.Collect();
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        else
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                H.Act();
                            }
                            catch (E1)
                            {
                                GC.Collect();
                                H.Next();
                                sum = sum * 5 + H.Use2(a0, x1);
                            }
                            Pair p9 = H.MakePair(H.Make(52), x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(a0, H.Func());
                    sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                }
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                sum = sum * 5 + H.Use2(a0, H.Make(83));
                throw;
            }
            catch (Exception)
            {
                H.Next();
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            GC.Collect();
            Array.Sort(H.Two, H.Cmp);
            x1 = x1;
            object x10 = a0;
        }
        sum = sum * 5 + H.Use2(a0, H.Make(8));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x1);
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        GC.Collect();
                        object x3 = x1;
                        x3 = H.Pass(H.Make(21));
                        H.Next();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use(x1);
                        try
                        {
                            object x4 = H.Make(sum & 63);
                        }
                        catch (E2)
                        {
                            try
                            {
                                Pair p5 = H.MakePair(H.Make(7), x1);
                                p5 = H.MakePair(a0, H.Make(sum & 63));
                                Pair p6 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : H.Make(56)), x1);
                                GC.WaitForPendingFinalizers();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Pass(null), H.Func());
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Pass(H.Func()) : H.Pass(H.Make(sum & 63))));
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(H.Pass(a0), H.Make(21));
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                object x7 = H.Make(9);
            }
            finally
            {
                x1 = a0;
                sum = sum * 5 + H.Use(x1);
            }
            a0 = H.Make(97);
            H.Direct();
            C1.Touch();
            object x8 = a0;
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
            object x5 = H.Make(46);
            object x6 = H.Make(sum & 63);
            C10.Touch();
            sum = sum * 5 + H.Use2(x6, H.Pass(H.Pass(H.Make(sum & 63))));
            Pair p7 = H.MakePair(x2, a0);
            if (H.Rnd(3) == 0)
            {
                for (int i8 = 0; i8 < 3; i8++)
                {
                    sum = sum * 5 + H.Use(x5);
                    if (H.Rnd(3) == 0)
                    {
                        object x9 = H.Make(sum & 63);
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            C12.Touch();
                        }
                        finally
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x9);
                            }
                            sum = sum * 5 + H.Use(p7.A);
                        }
                        for (int i10 = 0; i10 < 3; i10++)
                        {
                            object x11 = H.Make(93);
                            try
                            {
                                H.Next();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x9);
                                sum = sum * 5 + H.Use2(a0, H.Func());
                            }
                            x2 = H.Func();
                            object x12 = (H.Rnd(2) == 0 ? null : H.Func());
                        }
                    }
                }
                continue;
            }
            else
            {
                Array.Sort(H.Two, H.Cmp);
            }
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
            try
            {
                if (H.Rnd(3) == 0)
                {
                    x2 = a0;
                    if (H.Rnd(3) == 0)
                    {
                        H.Direct();
                        H.Next();
                        object x4 = (H.Rnd(2) == 0 ? H.Make(94) : H.Make(20));
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                a0 = H.Func();
            }
            catch (E2) when (H.Use(a0) != 25)
            {
                try
                {
                    H.Next();
                    GC.WaitForPendingFinalizers();
                    GC.WaitForPendingFinalizers();
                }
                finally
                {
                    H.Direct();
                    try
                    {
                        H.Direct();
                    }
                    catch (E2)
                    {
                        C1.Touch();
                        sum = sum * 5 + H.Use(x2);
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use(x1);
                }
                H.Act();
                object x5 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
            }
            C3.Touch();
            object x6 = H.Pass(a0);
            x6 = x2;
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(56);
            a0 = (H.Rnd(2) == 0 ? H.Make(75) : H.Make(sum & 63));
            for (int i6 = 0; i6 < 2; i6++)
            {
                x5 = H.Make(6);
                try
                {
                    try
                    {
                        H.Next();
                        object x7 = H.Func();
                        GC.WaitForPendingFinalizers();
                    }
                    finally
                    {
                        H.Direct();
                        x2 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x5);
                    }
                    sum = sum * 5 + H.Use2(H.Func(), H.Make(45));
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x2);
                                H.Direct();
                            }
                            catch (InvalidOperationException)
                            {
                                H.Act();
                                H.Act();
                                sum = sum * 5 + H.Use2(x3, H.Make(59));
                            }
                            C11.Touch();
                            GC.Collect();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(x3);
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Next();
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            object x8 = H.Make(79);
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use(x3);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            x3 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(H.Make(92), H.Make(sum & 63));
                        }
                    }
                }
                catch (E1)
                {
                    C1.Touch();
                    sum = sum * 5 + H.Use(x3);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(89) : x3), H.Pass(a0));
                }
                H.Direct();
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x5);
            }
            object x9 = H.Make(27);
            Pair p10 = H.MakePair(H.Pass(H.Make(50)), x3);
        }
        sum = sum * 5 + H.Use2(x3, H.Make(1));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    object x5 = H.Make(12);
                    object x6 = H.Pass(null);
                    H.Direct();
                    if (H.Rnd(2) == 0)
                    {
                        x1 = H.Pass(H.Func());
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(x5);
                                continue;
                            }
                            else
                            {
                                object x7 = a0;
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(x5);
                            }
                            finally
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                            }
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use2(x1, H.Make(32));
                            sum = sum * 5 + H.Use(x6);
                        }
                        catch (Exception) when (H.Use(a0) != 49)
                        {
                            x2 = Array.Find(H.Pairs, H.Find).Item1;
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                    }
                    else
                    {
                        sum = sum * 5 + H.Use2(x2, H.Make(83));
                    }
                    H.Act();
                }
                for (int i8 = 0; i8 < 3; i8++)
                {
                    Pair p9 = H.MakePair(H.Make(sum & 63), a0);
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(20));
                        }
                        catch (E2)
                        {
                            object x10 = p9.A;
                            sum = sum * 5 + H.Use2(x2, null);
                            throw;
                        }
                        H.Sort();
                        a0 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : a0);
                        sum = sum * 5 + H.Use(x2);
                        GC.Collect();
                    }
                    finally
                    {
                        object x11 = H.Make(28);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                }
                H.Next();
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                Array.Sort(H.Two, H.Cmp);
                x1 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63));
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            catch (Exception) when (H.Use(x2) != 58)
            {
                a0 = H.Func();
                Pair p12 = H.MakePair(H.Pass(null), x2);
                sum = sum * 5 + H.Use(x2);
            }
            sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
            object x13 = H.Func();
            sum = sum * 5 + H.Use(x2);
            object x14 = (H.Rnd(2) == 0 ? H.Make(65) : H.Pass(H.Make(sum & 63)));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = H.Pass(H.Pass(H.Make(70)));
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(a0);
            }
            try
            {
                sum = sum * 5 + H.Use(x1);
                GC.Collect();
                if (H.Rnd(3) == 0)
                {
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                    }
                    break;
                }
                else
                {
                    sum = sum * 5 + H.Use(x1);
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                                GC.Collect();
                                H.Sort();
                            }
                            catch (Exception) when (H.Use(a0) != 20)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                object x5 = x1;
                                x5 = H.Make(43);
                                sum = sum * 5 + H.Use(a0);
                            }
                            if (H.Rnd(3) == 0)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                        H.Next();
                    }
                    catch (E1)
                    {
                        object x6 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x1);
                    }
                }
                C11.Touch();
            }
            catch (E2)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(H.Pass(H.Make(6)), H.Make(10));
            }
            C0.Touch();
            try
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(H.Make(90), Array.Find(H.Pairs, H.Find).Item1);
                    x1 = H.Make(sum & 63);
                    break;
                }
                a0 = H.Make(sum & 63);
                GC.Collect();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x1);
            }
            GC.Collect();
            x1 = H.Func();
            H.Next();
            H.Act();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Make(57);
            x3 = H.Make(40);
            sum = sum * 5 + H.Use2(x3, a0);
            try
            {
                object x4 = H.Make(32);
                if (H.Rnd(3) == 0)
                {
                    Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                }
                for (int i6 = 0; i6 < 2; i6++)
                {
                    sum = sum * 5 + H.Use2(x1, H.Pass(H.Pass(x1)));
                    try
                    {
                        object x7 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use2(H.Make(56), H.Pass(H.Pass(x4)));
                        H.Sort();
                    }
                    finally
                    {
                        x3 = H.Make(96);
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(77));
                    }
                    H.Next();
                    x3 = null;
                }
                H.Sort();
            }
            catch (InvalidOperationException)
            {
                a0 = x3;
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception) when (H.Use(x1) != 56)
            {
                H.Sort();
                for (int i8 = 0; i8 < 2; i8++)
                {
                    for (int i9 = 0; i9 < 3; i9++)
                    {
                        H.Direct();
                        GC.Collect();
                    }
                    H.Direct();
                    H.Sort();
                    H.Direct();
                }
                sum = sum * 5 + H.Use2(H.Make(68), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                throw;
            }
            H.Next();
            object x10 = H.Make(77);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            a0 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass(H.Pass(H.Make(91))));
            object x4 = H.Make(84);
            object x5 = H.Make(69);
            try
            {
                Pair p6 = H.MakePair(x1, x1);
                C5.Touch();
                x4 = (H.Rnd(2) == 0 ? H.Make(32) : (H.Rnd(2) == 0 ? x5 : H.Pass(H.Make(sum & 63))));
                H.Sort();
            }
            finally
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(x2);
                    H.Direct();
                    object x7 = H.Make(46);
                }
                sum = sum * 5 + H.Use(x2);
            }
            Array.Sort(H.Two, H.Cmp);
            H.Direct();
            sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                try
                {
                    Pair p6 = H.MakePair(H.Make(17), x3);
                    p6 = H.MakePair(a0, H.Make(11));
                    H.Act();
                }
                finally
                {
                    try
                    {
                        try
                        {
                            object x7 = H.Make(79);
                            C1.Touch();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(x1);
                            object x8 = x3;
                            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Direct();
                    }
                    catch (E1)
                    {
                        try
                        {
                            a0 = H.Func();
                            H.Act();
                        }
                        catch (E2)
                        {
                            try
                            {
                                object x9 = a0;
                                sum = sum * 5 + H.Use(x1);
                                Pair p10 = H.MakePair(H.Make(85), x3);
                                GC.Collect();
                            }
                            catch (E2)
                            {
                                x1 = H.Pass(H.Make(sum & 63));
                                H.Next();
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            Pair p11 = H.MakePair(H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))), a0);
                            sum = sum * 5 + H.Use(x3);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Act();
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    sum = sum * 5 + H.Use2(x2, H.Make(74));
                    sum = sum * 5 + H.Use(x2);
                }
                H.Next();
                H.Act();
                sum = sum * 5 + H.Use(x2);
                H.Direct();
            }
            sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(85));
            GC.Collect();
            a0 = H.Make(sum & 63);
            x1 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = a0;
            Array.Sort(H.Two, H.Cmp);
            object x3 = H.Make(sum & 63);
            object x4 = H.Make(sum & 63);
            if (H.Rnd(3) == 0)
            {
                object x5 = H.Make(55);
            }
        }
        sum = sum * 5 + H.Use2(H.Make(38), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Array.Sort(H.Two, H.Cmp);
            for (int i3 = 0; i3 < 2; i3++)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    try
                    {
                        object x5 = H.Make(sum & 63);
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                            }
                            catch (E2)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                                object x6 = H.Make(sum & 63);
                                GC.Collect();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x7 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x5);
                                throw;
                            }
                            H.Sort();
                            try
                            {
                                x1 = x5;
                                object x8 = H.Pass(x5);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), null);
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.WaitForPendingFinalizers();
                            H.Direct();
                        }
                        finally
                        {
                            object x9 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x5);
                        }
                        H.Next();
                    }
                    catch (E1)
                    {
                        object x10 = H.Func();
                        object x11 = a0;
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        object x12 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(H.Make(2), H.Make(22));
                    }
                    H.Next();
                    C12.Touch();
                    object x13 = (H.Rnd(2) == 0 ? H.Make(62) : H.Make(sum & 63));
                }
                sum = sum * 5 + H.Use(a0);
            }
            Pair p14 = H.MakePair(H.Make(sum & 63), a0);
            H.Act();
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(H.Pass(H.Make(7))));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                H.Direct();
                object x4 = H.Pass(H.Make(91));
            }
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(x1);
            }
            x1 = H.Func();
            for (int i5 = 0; i5 < 3; i5++)
            {
                try
                {
                    GC.Collect();
                }
                finally
                {
                    object x6 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    H.Next();
                }
                catch (InvalidOperationException) when (H.Use(x1) != 32)
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                a0 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(53)) : H.Make(sum & 63));
                                Array.Sort(H.Two, H.Cmp);
                                return sum;
                            }
                            x1 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (E2) when (H.Use(a0) != 50)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use(x1);
                }
                C4.Touch();
                sum = sum * 5 + H.Use(a0);
                a0 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? a0 : H.Make(sum & 63)) : H.Pass(H.Make(65)));
                object x8 = H.Pass(H.Func());
            }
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
            sum = sum * 5 + H.Use(x3);
            try
            {
                try
                {
                    try
                    {
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(x1, H.Make(8));
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException) when (H.Use(x3) != 56)
                    {
                        sum = sum * 5 + H.Use2(a0, x3);
                        if (H.Rnd(3) == 0)
                        {
                            object x5 = H.Make(69);
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                H.Next();
                                x5 = x1;
                            }
                        }
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                    }
                    x2 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass(a0));
                    H.Direct();
                }
                finally
                {
                    object x7 = H.Make(96);
                    sum = sum * 5 + H.Use2(a0, H.Func());
                }
                Array.Sort(H.Two, H.Cmp);
                if (H.Rnd(3) == 0)
                {
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        a0 = (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63));
                        if (H.Rnd(3) == 0)
                        {
                            object x9 = H.Make(24);
                        }
                        else
                        {
                            sum = sum * 5 + H.Use2(H.Pass(H.Pass(x1)), H.Func());
                        }
                        for (int i10 = 0; i10 < 2; i10++)
                        {
                            try
                            {
                                x3 = H.Func();
                                H.Next();
                                x3 = H.Make(54);
                                H.Next();
                            }
                            catch (Exception)
                            {
                                C2.Touch();
                                Pair p11 = H.MakePair(x1, x3);
                                sum = sum * 5 + H.Use2(H.Func(), a0);
                                throw;
                            }
                            GC.Collect();
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Direct();
                                object x12 = H.Make(sum & 63);
                                H.Act();
                            }
                            finally
                            {
                                object x13 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                Pair p14 = H.MakePair(x2, a0);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(x3, H.Make(56));
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Next();
                        }
                        GC.WaitForPendingFinalizers();
                        GC.WaitForPendingFinalizers();
                    }
                    break;
                }
                else
                {
                    object x15 = H.Func();
                }
                sum = sum * 5 + H.Use(a0);
                H.Next();
            }
            catch (E2)
            {
                x1 = H.Make(29);
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(H.Func(), x2);
            }
            catch (Exception)
            {
                object x16 = H.Make(17);
                object x17 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : x3);
                sum = sum * 5 + H.Use2(x3, H.Make(39));
            }
            H.Next();
            object x18 = H.Pass(H.Make(sum & 63));
            H.Direct();
            sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? H.Pass(Array.Find(H.Pairs, H.Find).Item1) : H.Make(sum & 63)));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Pass(H.Make(92));
            Pair p6 = H.MakePair(H.Make(25), x1);
            try
            {
                x1 = H.Make(4);
                x5 = H.Make(56);
                H.Next();
            }
            catch (InvalidOperationException) when (H.Use(x3) != 54)
            {
                try
                {
                    p6 = H.MakePair(x2, x3);
                    H.Direct();
                }
                finally
                {
                    sum = sum * 5 + H.Use2(a0, H.Func());
                    p6 = H.MakePair(x5, H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                }
                H.Direct();
                H.Next();
                sum = sum * 5 + H.Use2(a0, null);
            }
            catch (Exception)
            {
                Pair p7 = H.MakePair(x3, x1);
                try
                {
                    x1 = H.Make(sum & 63);
                    Array.Sort(H.Two, H.Cmp);
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        x5 = H.Pass(H.Make(49));
                        sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(H.Make(76))));
                        try
                        {
                            try
                            {
                                object x9 = H.Func();
                                sum = sum * 5 + H.Use2(H.Func(), Array.Find(H.Pairs, H.Find).Item1);
                                H.Next();
                            }
                            catch (InvalidOperationException) when (H.Use(x3) != 54)
                            {
                                C2.Touch();
                                sum = sum * 5 + H.Use2(H.Pass(a0), x2);
                            }
                            GC.Collect();
                            for (int i10 = 0; i10 < 2; i10++)
                            {
                                GC.WaitForPendingFinalizers();
                                H.Act();
                                H.Next();
                                Pair p11 = H.MakePair(H.Make(57), a0);
                            }
                            sum = sum * 5 + H.Use(x5);
                            H.Direct();
                        }
                        catch (InvalidOperationException)
                        {
                            p7 = H.MakePair(x5, H.Make(95));
                            H.Next();
                            sum = sum * 5 + H.Use(x3);
                            throw;
                        }
                        H.Direct();
                    }
                }
                catch (Exception)
                {
                    x2 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? x3 : H.Make(sum & 63)) : H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
                sum = sum * 5 + H.Use(x5);
                throw;
            }
            H.Act();
            Pair p12 = H.MakePair((H.Rnd(2) == 0 ? x2 : x2), x2);
            Pair p13 = H.MakePair(x1, x1);
            H.Next();
            p13 = H.MakePair(x3, x1);
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(73) : a0), x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                try
                {
                    x1 = null;
                    sum = sum * 5 + H.Use(x1);
                    try
                    {
                        sum = sum * 5 + H.Use(x2);
                        try
                        {
                            C12.Touch();
                            sum = sum * 5 + H.Use(x2);
                            try
                            {
                                sum = sum * 5 + H.Use2(x2, null);
                                GC.Collect();
                            }
                            catch (Exception)
                            {
                                x2 = H.Make(86);
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                                throw;
                            }
                            H.Next();
                        }
                        catch (E1)
                        {
                            for (int i4 = 0; i4 < 3; i4++)
                            {
                                object x5 = H.Pass(a0);
                                Pair p6 = H.MakePair(H.Make(90), x5);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x2);
                                object x7 = H.Pass(H.Make(21));
                            }
                            x2 = H.Func();
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            x1 = H.Make(sum & 63);
                            x2 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Direct();
                    }
                    catch (E2)
                    {
                        Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Sort();
                }
                catch (Exception)
                {
                    H.Direct();
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(2)));
                }
                H.Next();
                object x9 = H.Make(37);
                continue;
            }
            else
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(x1, H.Func());
            }
            Array.Sort(H.Two, H.Cmp);
            C11.Touch();
            sum = sum * 5 + H.Use(a0);
            Pair p10 = H.MakePair(null, x2);
            a0 = H.Make(sum & 63);
            x2 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = x1;
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(x1);
            }
            else
            {
                x1 = x3;
            }
            a0 = H.Make(sum & 63);
            if (H.Rnd(3) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
                if (H.Rnd(3) == 0)
                {
                    if (H.Rnd(3) == 0)
                    {
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            try
                            {
                                a0 = H.Pass(H.Pass(H.Func()));
                                sum = sum * 5 + H.Use2(x3, H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63))));
                                C4.Touch();
                            }
                            catch (E1) when (H.Use(x3) != 17)
                            {
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x3 : H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(38)))), H.Make(6));
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                            }
                            catch (Exception) when (H.Use(x3) != 54)
                            {
                                sum = sum * 5 + H.Use(x1);
                                GC.Collect();
                                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                            }
                            GC.WaitForPendingFinalizers();
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Act();
                                a0 = H.Func();
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                object x5 = Array.Find(H.Pairs, H.Find).Item1;
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x3);
                            }
                            H.Act();
                            object x6 = null;
                            object x7 = H.Pass(H.Pass(H.Func()));
                        }
                        a0 = H.Make(sum & 63);
                        H.Sort();
                    }
                    else
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(64));
                        x3 = H.Pass(x1);
                    }
                    C14.Touch();
                    Pair p8 = H.MakePair(H.Pass(null), x1);
                }
                Pair p9 = H.MakePair(H.Func(), a0);
            }
            else
            {
                GC.Collect();
                Pair p10 = H.MakePair(H.Make(sum & 63), a0);
            }
            sum = sum * 5 + H.Use(x3);
            sum = sum * 5 + H.Use(a0);
            Pair p11 = H.MakePair(H.Pass(H.Make(58)), x1);
        }
        sum = sum * 5 + H.Use2(x1, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                try
                {
                    a0 = (H.Rnd(2) == 0 ? H.Make(43) : H.Make(51));
                    H.Act();
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Sort();
                GC.Collect();
            }
            catch (E1)
            {
                H.Sort();
                sum = sum * 5 + H.Use(a0);
            }
            H.Sort();
            a0 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(12) : H.Pass(H.Make(sum & 63))) : H.Make(sum & 63));
            H.Direct();
            try
            {
                Pair p3 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        p3 = H.MakePair(a0, H.Make(97));
                        object x4 = H.Func();
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            x4 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : Array.Find(H.Pairs, H.Find).Item1);
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E2)
                        {
                            Pair p5 = H.MakePair(H.Pass(H.Func()), a0);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(H.Make(63), H.Func());
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x4 : H.Make(44)), Array.Find(H.Pairs, H.Find).Item1);
                            throw;
                        }
                        H.Next();
                        H.Next();
                    }
                    catch (InvalidOperationException) when (H.Use(x1) != 40)
                    {
                        try
                        {
                            p3 = H.MakePair(a0, Array.Find(H.Pairs, H.Find).Item1);
                            H.Direct();
                        }
                        catch (InvalidOperationException)
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                                Pair p7 = H.MakePair(H.Make(sum & 63), a0);
                            }
                            object x8 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(x1, H.Pass(x1));
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use(a0);
                    }
                    C8.Touch();
                    a0 = a0;
                    break;
                }
                object x9 = H.Make(sum & 63);
            }
            catch (E2)
            {
                object x10 = H.Make(98);
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            catch (Exception)
            {
                GC.Collect();
                Pair p11 = H.MakePair(H.Make(6), x1);
                sum = sum * 5 + H.Use2(a0, H.Make(0));
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x1);
            object x12 = H.Make(85);
            C14.Touch();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            object x4 = H.Make(76);
            H.Act();
            C8.Touch();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Direct();
            try
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    Array.Sort(H.Two, H.Cmp);
                    H.Next();
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                object x5 = H.Func();
                                H.Sort();
                            }
                            catch (E2)
                            {
                                object x6 = H.Make(10);
                                sum = sum * 5 + H.Use(x6);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Direct();
                            try
                            {
                                object x7 = x1;
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1) when (H.Use(x1) != 54)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(H.Make(30)));
                            }
                            C14.Touch();
                            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        sum = sum * 5 + H.Use2(H.Make(87), H.Make(sum & 63));
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException) when (H.Use(x1) != 16)
                    {
                        sum = sum * 5 + H.Use(a0);
                        Pair p8 = H.MakePair(H.Make(sum & 63), x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.WaitForPendingFinalizers();
                    x1 = H.Pass((H.Rnd(2) == 0 ? H.Make(29) : H.Pass(H.Make(70))));
                }
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), a0);
                a0 = H.Make(sum & 63);
                H.Direct();
            }
            catch (E1)
            {
                H.Next();
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            object x9 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(23));
            x9 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(x1, a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x1);
            try
            {
                if (H.Rnd(2) == 0)
                {
                    H.Act();
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                    continue;
                }
                sum = sum * 5 + H.Use2(x1, H.Make(7));
                GC.Collect();
            }
            finally
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(x1, H.Pass((H.Rnd(2) == 0 ? x1 : H.Pass(H.Make(sum & 63)))));
            }
            a0 = H.Make(50);
            object x3 = H.Func();
            object x4 = H.Make(3);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(sum & 63);
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
                H.Next();
            }
            else
            {
                object x6 = H.Make(19);
                try
                {
                    object x7 = H.Make(64);
                    try
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                x5 = Array.Find(H.Pairs, H.Find).Item1;
                                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                            }
                            sum = sum * 5 + H.Use(x5);
                        }
                        catch (E2)
                        {
                            x1 = H.Make(sum & 63);
                            x6 = x1;
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Direct();
                        x5 = H.Make(sum & 63);
                        try
                        {
                            H.Sort();
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                x7 = H.Make(19);
                                x5 = H.Make(37);
                                object x10 = H.Func();
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, null);
                            }
                            x5 = Array.Find(H.Pairs, H.Find).Item1;
                            H.Act();
                        }
                        finally
                        {
                            try
                            {
                                object x11 = H.Pass((H.Rnd(2) == 0 ? x1 : H.Make(79)));
                                H.Next();
                            }
                            catch (Exception)
                            {
                                x1 = H.Func();
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), x5);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Direct();
                    }
                    finally
                    {
                        object x12 = H.Make(22);
                        GC.Collect();
                        sum = sum * 5 + H.Use(x6);
                    }
                    GC.Collect();
                    x6 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                    GC.Collect();
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(a0);
                }
            }
            for (int i13 = 0; i13 < 2; i13++)
            {
                x1 = H.Pass(H.Pass(H.Make(65)));
                object x14 = H.Make(sum & 63);
                x3 = H.Make(sum & 63);
                Array.Sort(H.Two, H.Cmp);
                object x15 = H.Make(34);
            }
            object x16 = H.Make(45);
            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
            sum = sum * 5 + H.Use2(H.Make(sum & 63), x5);
            C4.Touch();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Func();
            if (H.Rnd(2) == 0)
            {
                try
                {
                    object x4 = H.Func();
                    x3 = H.Func();
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Act();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), x1);
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    a0 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x3);
                            object x5 = H.Make(sum & 63);
                            H.Sort();
                        }
                        finally
                        {
                            x3 = null;
                            sum = sum * 5 + H.Use2(x1, H.Make(56));
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x3);
                        try
                        {
                            try
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), H.Func());
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(x1);
                                Pair p6 = H.MakePair(H.Pass(x1), x1);
                                sum = sum * 5 + H.Use(x3);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            if (H.Rnd(2) == 0)
                            {
                                x1 = a0;
                                sum = sum * 5 + H.Use(x3);
                                continue;
                            }
                        }
                        catch (Exception)
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                a0 = H.Make(38);
                                sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? a0 : x1));
                                C13.Touch();
                                H.Act();
                            }
                            H.Act();
                            sum = sum * 5 + H.Use(x1);
                        }
                        C9.Touch();
                        continue;
                    }
                    else
                    {
                        sum = sum * 5 + H.Use(x1);
                        H.Direct();
                    }
                    sum = sum * 5 + H.Use2(H.Func(), x3);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
            GC.Collect();
            sum = sum * 5 + H.Use(a0);
            a0 = x3;
            sum = sum * 5 + H.Use(x1);
            Pair p8 = H.MakePair(H.Make(sum & 63), a0);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            x1 = H.Make(99);
            for (int i4 = 0; i4 < 3; i4++)
            {
                object x5 = a0;
                for (int i6 = 0; i6 < 3; i6++)
                {
                    H.Direct();
                    object x7 = H.Make(sum & 63);
                    try
                    {
                        C11.Touch();
                        sum = sum * 5 + H.Use2(H.Make(17), H.Make(sum & 63));
                        Pair p8 = H.MakePair(x7, x1);
                        H.Direct();
                    }
                    catch (Exception)
                    {
                        try
                        {
                            a0 = H.Func();
                            try
                            {
                                H.Direct();
                                Pair p9 = H.MakePair(H.Make(sum & 63), x1);
                                H.Act();
                            }
                            catch (Exception)
                            {
                                Pair p10 = H.MakePair(H.Func(), x5);
                                sum = sum * 5 + H.Use(x7);
                            }
                            GC.Collect();
                            H.Next();
                        }
                        catch (Exception) when (H.Use(x2) != 56)
                        {
                            try
                            {
                                x7 = H.Func();
                                sum = sum * 5 + H.Use2(x7, H.Make(71));
                                sum = sum * 5 + H.Use(x1);
                                H.Sort();
                            }
                            catch (Exception) when (H.Use(x1) != 38)
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x7, H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                x1 = x5;
                                sum = sum * 5 + H.Use2(x2, H.Make(53));
                                throw;
                            }
                            H.Act();
                            object x11 = Array.Find(H.Pairs, H.Find).Item1;
                            sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(sum & 63));
                        }
                        sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Make(54));
                    }
                    H.Next();
                    H.Act();
                    sum = sum * 5 + H.Use(x2);
                }
            }
            C11.Touch();
            object x12 = H.Pass(null);
            H.Next();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(70));
            x12 = H.Make(33);
        }
        sum = sum * 5 + H.Use2(x2, H.Func());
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
                    sum = sum * 5 + H.Use(x1);
                }
                catch (InvalidOperationException)
                {
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(x1);
                }
                C11.Touch();
                H.Sort();
                H.Next();
            }
            catch (Exception)
            {
                try
                {
                    try
                    {
                        try
                        {
                            Pair p4 = H.MakePair(H.Func(), x1);
                        }
                        catch (E2) when (H.Use(a0) != 53)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Direct();
                    }
                    finally
                    {
                        try
                        {
                            x2 = H.Make(sum & 63);
                            a0 = H.Pass(H.Make(sum & 63));
                            H.Sort();
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x5 = H.Pass(H.Make(51));
                            }
                            sum = sum * 5 + H.Use2(x2, null);
                        }
                        H.Sort();
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                    }
                    C6.Touch();
                    sum = sum * 5 + H.Use(x1);
                    H.Next();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, a0);
            }
            object x7 = H.Pass(H.Pass(x2));
            sum = sum * 5 + H.Use(x7);
            Pair p8 = H.MakePair(H.Func(), x1);
        }
        sum = sum * 5 + H.Use2(H.Make(45), H.Make(40));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x3);
            try
            {
                try
                {
                    try
                    {
                        C5.Touch();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use(x2);
                        H.Next();
                        sum = sum * 5 + H.Use(x3);
                    }
                    catch (Exception)
                    {
                        object x5 = H.Make(48);
                        try
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                x1 = H.Make(84);
                                sum = sum * 5 + H.Use2(null, H.Make(83));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(x2, H.Func());
                                GC.Collect();
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, null);
                            }
                            H.Next();
                            x3 = H.Make(87);
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), x3);
                            H.Sort();
                        }
                        catch (E1) when (H.Use(x5) != 56)
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), x3);
                            sum = sum * 5 + H.Use2(x3, H.Make(48));
                        }
                        H.Act();
                        sum = sum * 5 + H.Use(x2);
                        throw;
                    }
                    C7.Touch();
                    H.Act();
                    sum = sum * 5 + H.Use(x3);
                    H.Direct();
                }
                catch (Exception)
                {
                    x1 = H.Make(47);
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(x3);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception) when (H.Use(a0) != 55)
            {
                H.Next();
                sum = sum * 5 + H.Use2(a0, H.Func());
            }
            catch (Exception) when (H.Use(a0) != 54)
            {
                object x6 = H.Make(84);
                GC.Collect();
                sum = sum * 5 + H.Use(x1);
            }
            GC.WaitForPendingFinalizers();
            object x7 = H.Func();
            H.Act();
            a0 = H.Make(76);
            GC.WaitForPendingFinalizers();
            object x8 = H.Func();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(sum & 63);
            if (H.Rnd(2) == 0)
            {
                try
                {
                    object x5 = H.Make(sum & 63);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    H.Act();
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        try
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                x1 = H.Make(34);
                            }
                            finally
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Direct();
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x2);
                                H.Next();
                            }
                        }
                        catch (E2) when (H.Use(x1) != 17)
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                H.Next();
                                H.Sort();
                                sum = sum * 5 + H.Use2(x2, H.Func());
                            }
                            sum = sum * 5 + H.Use2(a0, H.Make(84));
                        }
                        catch (Exception) when (H.Use(x1) != 44)
                        {
                            C3.Touch();
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use2(x4, x2);
                    }
                    sum = sum * 5 + H.Use(x2);
                }
                break;
            }
            try
            {
                sum = sum * 5 + H.Use(x4);
                for (int i8 = 0; i8 < 3; i8++)
                {
                    for (int i9 = 0; i9 < 3; i9++)
                    {
                        object x10 = H.Func();
                        Pair p11 = H.MakePair(H.Make(0), x2);
                        x4 = H.Make(sum & 63);
                        object x12 = x1;
                    }
                    sum = sum * 5 + H.Use(x4);
                    object x13 = H.Func();
                    GC.Collect();
                    Array.Sort(H.Two, H.Cmp);
                }
                H.Direct();
                H.Direct();
            }
            catch (E1)
            {
                H.Direct();
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x2);
            }
            x4 = null;
            sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
            Pair p14 = H.MakePair(null, x1);
            p14 = H.MakePair(x4, H.Pass(H.Make(sum & 63)));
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
            try
            {
                sum = sum * 5 + H.Use2(a0, x1);
                try
                {
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        Pair p5 = H.MakePair(x2, a0);
                        Pair p6 = H.MakePair(H.Make(8), x1);
                        Pair p7 = H.MakePair(x1, p5.B);
                    }
                    try
                    {
                        H.Act();
                        H.Next();
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use(x1);
                        object x8 = (H.Rnd(2) == 0 ? x2 : H.Make(62));
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                    C4.Touch();
                }
                finally
                {
                    sum = sum * 5 + H.Use2(a0, x1);
                    sum = sum * 5 + H.Use(x2);
                }
                H.Act();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2) when (H.Use(x1) != 8)
            {
                for (int i9 = 0; i9 < 3; i9++)
                {
                    sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(3) : H.Make(16)));
                    sum = sum * 5 + H.Use(x1);
                    for (int i10 = 0; i10 < 2; i10++)
                    {
                        try
                        {
                            GC.WaitForPendingFinalizers();
                            H.Sort();
                        }
                        catch (Exception)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            Pair p11 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
                            sum = sum * 5 + H.Use(x2);
                        }
                        try
                        {
                            Pair p12 = H.MakePair(H.Make(sum & 63), a0);
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                        }
                        finally
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                                H.Act();
                                x1 = H.Make(sum & 63);
                                H.Direct();
                            }
                            catch (E1) when (H.Use(a0) != 4)
                            {
                                object x13 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                            C6.Touch();
                            sum = sum * 5 + H.Use(x2);
                        }
                    }
                }
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            catch (Exception)
            {
                for (int i14 = 0; i14 < 3; i14++)
                {
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x2);
                    a0 = H.Make(sum & 63);
                    a0 = a0;
                    H.Next();
                }
                sum = sum * 5 + H.Use(x2);
            }
            H.Next();
            C1.Touch();
            object x15 = H.Make(38);
            H.Sort();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                object x6 = Array.Find(H.Pairs, H.Find).Item1;
                for (int i7 = 0; i7 < 2; i7++)
                {
                    try
                    {
                        try
                        {
                            H.Act();
                        }
                        catch (Exception) when (H.Use(x3) != 55)
                        {
                            try
                            {
                                x1 = H.Func();
                                Array.Sort(H.Two, H.Cmp);
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                object x8 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63)));
                                object x9 = (H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? H.Make(10) : H.Pass(H.Make(sum & 63))));
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                        object x10 = x6;
                        H.Direct();
                    }
                    catch (Exception) when (H.Use(x3) != 45)
                    {
                        object x11 = H.Make(78);
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(40));
                    }
                    catch (Exception) when (H.Use(x1) != 57)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            C6.Touch();
                        }
                        catch (InvalidOperationException)
                        {
                            H.Direct();
                            object x12 = Array.Find(H.Pairs, H.Find).Item1;
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use2(x2, null);
                    }
                    H.Sort();
                    try
                    {
                        sum = sum * 5 + H.Use2(x6, x6);
                        x6 = H.Make(77);
                        object x13 = H.Func();
                    }
                    catch (InvalidOperationException)
                    {
                        x6 = Array.Find(H.Pairs, H.Find).Item1;
                        GC.Collect();
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(67) : H.Make(sum & 63)), H.Pass((H.Rnd(2) == 0 ? H.Func() : H.Make(69))));
                    }
                    catch (Exception)
                    {
                        GC.Collect();
                        Pair p14 = H.MakePair(H.Pass(H.Pass(H.Make(sum & 63))), x6);
                        sum = sum * 5 + H.Use2(H.Make(0), H.Func());
                    }
                    Array.Sort(H.Two, H.Cmp);
                    x2 = H.Make(0);
                    GC.Collect();
                    object x15 = H.Make(82);
                }
                H.Next();
                a0 = H.Make(38);
            }
            Array.Sort(H.Two, H.Cmp);
            object x16 = H.Make(46);
            sum = sum * 5 + H.Use(x16);
            C6.Touch();
        }
        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            C11.Touch();
            for (int i4 = 0; i4 < 2; i4++)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    object x6 = null;
                    H.Act();
                    sum = sum * 5 + H.Use(x6);
                    object x7 = (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63));
                }
                for (int i8 = 0; i8 < 2; i8++)
                {
                    C2.Touch();
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        object x9 = x2;
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use2(H.Make(25), x1);
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    finally
                    {
                        H.Act();
                        Pair p10 = H.MakePair(H.Func(), x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x2);
                    a0 = null;
                }
                try
                {
                    H.Sort();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    object x11 = H.Make(55);
                    try
                    {
                        for (int i12 = 0; i12 < 3; i12++)
                        {
                            try
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x11);
                                sum = sum * 5 + H.Use2(x11, x2);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x2, H.Make(49));
                                throw;
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Next();
                        }
                        sum = sum * 5 + H.Use(x1);
                        a0 = x2;
                        H.Direct();
                    }
                    catch (E2)
                    {
                        x1 = H.Pass(H.Func());
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(12));
                        sum = sum * 5 + H.Use2(H.Make(43), H.Make(99));
                    }
                    H.Act();
                    sum = sum * 5 + H.Use(x2);
                }
                H.Next();
            }
            object x13 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : a0));
            x2 = H.Func();
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Next();
            sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
            GC.Collect();
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    H.Direct();
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        H.Next();
                        object x5 = x1;
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(75));
                    }
                }
                catch (E1)
                {
                    try
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            x1 = H.Make(49);
                            a0 = H.Make(54);
                            a0 = H.Make(sum & 63);
                            object x7 = H.Pass(H.Pass(H.Func()));
                            try
                            {
                                C5.Touch();
                                GC.WaitForPendingFinalizers();
                            }
                            finally
                            {
                                x7 = H.Make(86);
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            }
                        }
                        H.Direct();
                    }
                    finally
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
                if (H.Rnd(3) == 0)
                {
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        a0 = H.Make(sum & 63);
                        Pair p9 = H.MakePair(H.Make(sum & 63), a0);
                        object x10 = H.Make(45);
                        if (H.Rnd(2) == 0)
                        {
                            H.Sort();
                            H.Next();
                            return sum;
                        }
                        else
                        {
                            Pair p11 = H.MakePair(x10, a0);
                            sum = sum * 5 + H.Use(x1);
                        }
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                GC.WaitForPendingFinalizers();
                                C1.Touch();
                                C2.Touch();
                            }
                            catch (InvalidOperationException)
                            {
                                object x12 = x10;
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Act();
                        }
                        finally
                        {
                            Pair p13 = H.MakePair(x1, x10);
                            object x14 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use(x10);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                }
            }
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(a0);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(H.Func(), a0);
            try
            {
                Array.Sort(H.Two, H.Cmp);
                Pair p6 = H.MakePair(H.Make(sum & 63), p5.B);
            }
            finally
            {
                p5 = H.MakePair(x3, H.Make(50));
                C7.Touch();
                sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(90)));
            }
            H.Next();
            for (int i7 = 0; i7 < 2; i7++)
            {
                object x8 = null;
                if (H.Rnd(3) == 0)
                {
                    H.Sort();
                }
                else
                {
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                }
                x1 = a0;
                try
                {
                    sum = sum * 5 + H.Use2(H.Make(34), H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x3);
                }
                catch (E2) when (H.Use(a0) != 25)
                {
                    H.Act();
                    H.Direct();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(H.Make(37), H.Make(27));
                    object x9 = x2;
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
                sum = sum * 5 + H.Use(x8);
            }
            for (int i10 = 0; i10 < 2; i10++)
            {
                try
                {
                    object x11 = H.Make(sum & 63);
                    H.Act();
                }
                catch (Exception)
                {
                    p5 = H.MakePair(x1, Array.Find(H.Pairs, H.Find).Item1);
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(x2);
                }
                H.Direct();
                Array.Sort(H.Two, H.Cmp);
            }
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
            x2 = H.Make(sum & 63);
            x1 = H.Make(sum & 63);
            for (int i4 = 0; i4 < 3; i4++)
            {
                C7.Touch();
                H.Act();
            }
            try
            {
                try
                {
                    object x5 = H.Make(sum & 63);
                    H.Sort();
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
                    sum = sum * 5 + H.Use(x2);
                }
                H.Next();
                x2 = H.Make(sum & 63);
            }
            catch (InvalidOperationException)
            {
                object x6 = H.Func();
                Pair p7 = H.MakePair(x6, a0);
                sum = sum * 5 + H.Use(a0);
            }
            Array.Sort(H.Two, H.Cmp);
            try
            {
                if (H.Rnd(3) == 0)
                {
                    object x8 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass(H.Make(sum & 63)));
                }
                else
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63))));
                }
                object x9 = null;
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use2(H.Func(), x1);
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            sum = sum * 5 + H.Use2(x2, x1);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            x1 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x1);
            C4.Touch();
            H.Next();
            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
            sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? H.Func() : x2)));
            if (H.Rnd(2) == 0)
            {
                x3 = H.Make(sum & 63);
                object x5 = x3;
                sum = sum * 5 + H.Use(x3);
            }
            else
            {
                H.Next();
                x1 = H.Make(sum & 63);
            }
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                H.Act();
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
            }
            H.Direct();
            for (int i5 = 0; i5 < 2; i5++)
            {
                object x6 = H.Make(sum & 63);
                H.Next();
                try
                {
                    try
                    {
                        object x7 = H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(21) : H.Make(30))));
                        GC.Collect();
                    }
                    catch (Exception) when (H.Use(x6) != 20)
                    {
                        H.Act();
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(x2, H.Pass(H.Pass(H.Pass(H.Make(18)))));
                        sum = sum * 5 + H.Use2(H.Make(89), x1);
                    }
                    H.Next();
                    H.Direct();
                    try
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                a0 = H.Make(18);
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Pass(H.Make(90)))), H.Pass(H.Make(99)));
                                continue;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))), H.Make(sum & 63));
                            }
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                            C12.Touch();
                        }
                        finally
                        {
                            H.Sort();
                            x2 = H.Pass(H.Make(59));
                            sum = sum * 5 + H.Use(x2);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Pass(H.Make(sum & 63))));
                        x1 = H.Func();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use(x2);
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                    C1.Touch();
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x6);
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
                H.Next();
            }
            x2 = x2;
            H.Next();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                if (H.Rnd(3) == 0)
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        a0 = H.Make(sum & 63);
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            Pair p6 = H.MakePair(H.Make(8), x2);
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            C1.Touch();
                        }
                        catch (E1)
                        {
                            a0 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Next();
                    }
                }
                else
                {
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        C2.Touch();
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            try
                            {
                                object x8 = H.Pass(H.Make(30));
                                GC.Collect();
                            }
                            catch (Exception) when (H.Use(a0) != 48)
                            {
                                x1 = (H.Rnd(2) == 0 ? H.Func() : Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Next();
                            Pair p9 = H.MakePair(H.Make(24), x1);
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Direct();
                        if (H.Rnd(3) == 0)
                        {
                            H.Act();
                            if (H.Rnd(2) == 0)
                            {
                                Pair p10 = H.MakePair(H.Pass(H.Pass(H.Make(sum & 63))), x2);
                                continue;
                            }
                            else
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(a0);
                        }
                        sum = sum * 5 + H.Use(x1);
                        x1 = H.Func();
                    }
                }
                object x11 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63));
                Pair p12 = H.MakePair(x11, x1);
            }
            x2 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(84) : H.Make(28)) : H.Func());
            sum = sum * 5 + H.Use2(x1, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
            a0 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                x3 = x2;
            }
            finally
            {
                object x5 = null;
                sum = sum * 5 + H.Use2(H.Make(81), H.Make(73));
            }
            Array.Sort(H.Two, H.Cmp);
            try
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                        C14.Touch();
                    }
                    GC.Collect();
                    try
                    {
                        try
                        {
                            object x7 = a0;
                            H.Direct();
                            sum = sum * 5 + H.Use(x2);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException) when (H.Use(x1) != 22)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(x2);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        object x8 = a0;
                    }
                    catch (Exception)
                    {
                        x3 = (H.Rnd(2) == 0 ? H.Func() : H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63))));
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Next();
                    GC.WaitForPendingFinalizers();
                }
                finally
                {
                    Pair p9 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(85)), x1);
                    sum = sum * 5 + H.Use2(a0, H.Make(23));
                }
                H.Next();
                C7.Touch();
            }
            finally
            {
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            x2 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
            H.Next();
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use2(H.Make(59), H.Make(63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                Pair p5 = H.MakePair(H.Func(), x3);
                x2 = H.Make(66);
                object x6 = x2;
                H.Next();
            }
            catch (Exception) when (H.Use(x1) != 39)
            {
                if (H.Rnd(2) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                x3 = (H.Rnd(2) == 0 ? H.Pass(x1) : H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (E1)
                            {
                                a0 = (H.Rnd(2) == 0 ? H.Make(42) : H.Func());
                                object x7 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                H.Direct();
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                x2 = H.Make(84);
                                sum = sum * 5 + H.Use(x3);
                            }
                        }
                        else
                        {
                            object x8 = x1;
                        }
                    }
                    else
                    {
                        Pair p9 = H.MakePair(H.Make(sum & 63), x2);
                        x3 = H.Pass(H.Pass(H.Make(sum & 63)));
                    }
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            H.Next();
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                C4.Touch();
                                sum = sum * 5 + H.Use(x3);
                            }
                            Pair p10 = H.MakePair(H.Func(), x1);
                        }
                        Pair p11 = H.MakePair(H.Make(89), x2);
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            GC.Collect();
                        }
                        finally
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                a0 = p11.A;
                            }
                            else
                            {
                                Pair p12 = H.MakePair(H.Pass(x2), a0);
                                x1 = H.Make(75);
                            }
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, null);
                        }
                        GC.WaitForPendingFinalizers();
                    }
                    catch (Exception)
                    {
                        GC.Collect();
                        x2 = x2;
                        sum = sum * 5 + H.Use(x1);
                    }
                    Pair p13 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                }
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(80) : null), H.Make(sum & 63));
            }
            x3 = x1;
            sum = sum * 5 + H.Use(x1);
            x1 = a0;
            x3 = null;
            x1 = H.Func();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                H.Next();
                H.Next();
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        object x5 = H.Make(59);
                        x3 = H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63)));
                    }
                }
                catch (E1)
                {
                    if (H.Rnd(3) == 0)
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use2(x3, H.Func());
                        }
                    }
                    sum = sum * 5 + H.Use(x3);
                }
                catch (Exception)
                {
                    try
                    {
                        x2 = H.Make(89);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        if (H.Rnd(3) == 0)
                        {
                            C3.Touch();
                            sum = sum * 5 + H.Use(x3);
                            try
                            {
                                H.Act();
                                GC.Collect();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use2(x1, x2);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception) when (H.Use(x2) != 46)
                            {
                                object x7 = (H.Rnd(2) == 0 ? x3 : H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x3);
                                throw;
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        else
                        {
                            try
                            {
                                Pair p8 = H.MakePair(H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(99) : H.Make(88)))), x2);
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(x2);
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x9 = H.Pass(H.Pass(null));
                                sum = sum * 5 + H.Use(a0);
                            }
                            Pair p10 = H.MakePair(H.Make(sum & 63), x1);
                        }
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
            }
            else
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x3);
            }
            C4.Touch();
            C4.Touch();
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : x1), a0);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                sum = sum * 5 + H.Use2(a0, a0);
                for (int i4 = 0; i4 < 3; i4++)
                {
                    x1 = H.Make(91);
                    Pair p5 = H.MakePair(x1, x1);
                }
                for (int i6 = 0; i6 < 3; i6++)
                {
                    H.Act();
                    try
                    {
                        object x7 = H.Make(sum & 63);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(73));
                        sum = sum * 5 + H.Use2(H.Make(18), H.Make(sum & 63));
                    }
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                x1 = H.Make(sum & 63);
                            }
                            else
                            {
                                H.Next();
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            Pair p8 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()), x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        try
                        {
                            try
                            {
                                x1 = H.Make(68);
                                a0 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                x1 = H.Pass(H.Func());
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(99)), H.Pass(a0));
                            }
                            H.Act();
                        }
                        finally
                        {
                            Pair p9 = H.MakePair(H.Make(21), a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        sum = sum * 5 + H.Use(a0);
                        continue;
                    }
                    else
                    {
                        object x10 = H.Pass(H.Make(sum & 63));
                        Pair p11 = H.MakePair(H.Make(sum & 63), x1);
                    }
                }
            }
            sum = sum * 5 + H.Use(a0);
            if (H.Rnd(3) == 0)
            {
                H.Direct();
            }
            else
            {
                for (int i12 = 0; i12 < 3; i12++)
                {
                    object x13 = null;
                    try
                    {
                        object x14 = H.Func();
                    }
                    finally
                    {
                        object x15 = H.Pass(H.Make(50));
                        x13 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : (H.Rnd(2) == 0 ? null : H.Make(sum & 63)));
                        sum = sum * 5 + H.Use(a0);
                    }
                    x13 = H.Make(36);
                    H.Sort();
                }
                Pair p16 = H.MakePair(x1, a0);
            }
            Pair p17 = H.MakePair(H.Pass(H.Func()), x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    C8.Touch();
                    try
                    {
                        try
                        {
                            C0.Touch();
                            try
                            {
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                                object x5 = H.Make(36);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(50));
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            object x6 = H.Pass(H.Make(12));
                            H.Act();
                        }
                        catch (E2)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(45));
                            }
                            catch (E2)
                            {
                                object x7 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use2(null, H.Pass(H.Make(49)));
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x1, a0);
                        throw;
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
                sum = sum * 5 + H.Use(a0);
            }
            Pair p8 = H.MakePair(H.Pass(x1), x1);
            Array.Sort(H.Two, H.Cmp);
            object x9 = p8.B;
            object x10 = x9;
            C8.Touch();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(35));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(sum & 63);
            object x5 = H.Pass(H.Func());
            a0 = (H.Rnd(2) == 0 ? x1 : H.Func());
            try
            {
                a0 = H.Make(sum & 63);
                try
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(x2, H.Make(73));
                        sum = sum * 5 + H.Use(x4);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                    Pair p6 = H.MakePair(H.Make(3), a0);
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(x1);
                    x4 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Make(97), x4);
                }
                catch (Exception)
                {
                    if (H.Rnd(2) == 0)
                    {
                        GC.WaitForPendingFinalizers();
                    }
                    else
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(x4, H.Make(3));
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                x5 = H.Pass(H.Func());
                                x4 = H.Make(sum & 63);
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x5);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                            object x7 = x2;
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(x1, H.Func());
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x4);
                        }
                        C12.Touch();
                        x5 = H.Func();
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x4);
                }
                H.Next();
            }
            catch (E2)
            {
                object x8 = H.Func();
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                x2 = H.Make(16);
                sum = sum * 5 + H.Use(x5);
                throw;
            }
            GC.Collect();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                if (H.Rnd(3) == 0)
                {
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        for (int i4 = 0; i4 < 3; i4++)
                        {
                            GC.Collect();
                            H.Sort();
                            a0 = x1;
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Direct();
                                GC.Collect();
                            }
                            catch (InvalidOperationException) when (H.Use(x1) != 44)
                            {
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(55));
                                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                a0 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Sort();
                        }
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                Array.Sort(H.Two, H.Cmp);
                                Pair p5 = H.MakePair(H.Make(63), x1);
                            }
                            catch (E1)
                            {
                                object x6 = H.Func();
                                sum = sum * 5 + H.Use2(x1, H.Make(50));
                            }
                            catch (Exception)
                            {
                                x1 = H.Make(60);
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Make(53), x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(7));
                                a0 = H.Make(10);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(a0, x8);
                            }
                        }
                        catch (E2)
                        {
                            Pair p9 = H.MakePair(H.Func(), x1);
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        catch (Exception) when (H.Use(a0) != 8)
                        {
                            Pair p10 = H.MakePair(H.Make(sum & 63), a0);
                            p10 = H.MakePair(a0, H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x1);
                        for (int i11 = 0; i11 < 3; i11++)
                        {
                            sum = sum * 5 + H.Use(x1);
                            Pair p12 = H.MakePair(H.Make(sum & 63), a0);
                            H.Direct();
                            a0 = a0;
                            x1 = H.Make(93);
                        }
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()));
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use(a0);
            }
            catch (E2)
            {
                object x13 = H.Make(sum & 63);
                H.Act();
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(a0);
            object x14 = (H.Rnd(2) == 0 ? H.Pass(a0) : x1);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x1);
            Pair p5 = H.MakePair(H.Make(89), x2);
            object x6 = x1;
            try
            {
                object x7 = H.Make(58);
                for (int i8 = 0; i8 < 2; i8++)
                {
                    H.Direct();
                    GC.Collect();
                    Array.Sort(H.Two, H.Cmp);
                }
                H.Next();
                H.Direct();
            }
            catch (InvalidOperationException) when (H.Use(x3) != 22)
            {
                H.Next();
                object x9 = H.Make(84);
                sum = sum * 5 + H.Use(p5.B);
            }
            catch (Exception)
            {
                for (int i10 = 0; i10 < 2; i10++)
                {
                    sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(40) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(96))));
                    try
                    {
                        try
                        {
                            object x11 = Array.Find(H.Pairs, H.Find).Item1;
                            H.Direct();
                            object x12 = H.Make(sum & 63);
                            H.Sort();
                        }
                        catch (InvalidOperationException) when (H.Use(x2) != 21)
                        {
                            sum = sum * 5 + H.Use(x2);
                            p5 = H.MakePair(a0, H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(p5.B, H.Func());
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x6);
                    }
                    catch (E2)
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use2(H.Make(26), H.Make(94));
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x2);
                    p5 = H.MakePair(p5.A, H.Make(28));
                }
                sum = sum * 5 + H.Use(a0);
            }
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
            for (int i4 = 0; i4 < 3; i4++)
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(x1);
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(x2, H.Func());
                    continue;
                }
                H.Next();
                object x5 = a0;
            }
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(x1);
                object x6 = null;
                object x7 = H.Make(sum & 63);
                break;
            }
            object x8 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : x2);
            try
            {
                if (H.Rnd(3) == 0)
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use2(x8, Array.Find(H.Pairs, H.Find).Item1);
                        Pair p9 = H.MakePair(a0, a0);
                    }
                    H.Act();
                    try
                    {
                        H.Act();
                    }
                    finally
                    {
                        H.Sort();
                        Pair p10 = H.MakePair(x2, x2);
                        sum = sum * 5 + H.Use(x2);
                    }
                    continue;
                }
                H.Act();
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                H.Act();
            }
            catch (E2)
            {
                x2 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(43)));
                sum = sum * 5 + H.Use2(H.Make(26), H.Make(51));
            }
            catch (Exception)
            {
                H.Direct();
                sum = sum * 5 + H.Use2(x1, x8);
                throw;
            }
            Array.Sort(H.Two, H.Cmp);
            object x11 = null;
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = H.Make(7);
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
                        try
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                object x6 = H.Pass(H.Pass(x3));
                                GC.WaitForPendingFinalizers();
                                Pair p7 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? H.Make(35) : H.Make(59))), x1);
                            }
                            H.Next();
                            GC.Collect();
                        }
                        finally
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Act();
                        a0 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                        H.Next();
                    }
                    catch (Exception)
                    {
                        H.Next();
                        if (H.Rnd(2) == 0)
                        {
                            object x8 = Array.Find(H.Pairs, H.Find).Item1;
                            x3 = H.Pass(a0);
                            H.Direct();
                            continue;
                        }
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Next();
                }
                else
                {
                    for (int i9 = 0; i9 < 2; i9++)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, a0);
                                x1 = H.Func();
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 4)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x1, x1);
                            }
                            catch (Exception)
                            {
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use2(x3, H.Pass(null));
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        finally
                        {
                            C1.Touch();
                            Pair p10 = H.MakePair(H.Pass(a0), x3);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Act();
                        sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Make(sum & 63)));
                        sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Pass(H.Make(22)));
                    }
                }
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x1);
                C0.Touch();
            }
            catch (Exception) when (H.Use(x2) != 16)
            {
                object x11 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : x1));
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                x2 = H.Make(59);
                sum = sum * 5 + H.Use2(null, H.Make(sum & 63));
            }
            sum = sum * 5 + H.Use(x1);
            object x12 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(62));
            object x13 = H.Func();
            H.Act();
        }
        sum = sum * 5 + H.Use2(a0, a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            Array.Sort(H.Two, H.Cmp);
            GC.WaitForPendingFinalizers();
            try
            {
                try
                {
                    GC.WaitForPendingFinalizers();
                }
                catch (E1)
                {
                    for (int i3 = 0; i3 < 2; i3++)
                    {
                        sum = sum * 5 + H.Use2(x1, a0);
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(H.Pass(x1), H.Make(60));
                        for (int i4 = 0; i4 < 2; i4++)
                        {
                            GC.WaitForPendingFinalizers();
                            C3.Touch();
                            H.Act();
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()), H.Make(sum & 63));
                        }
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception) when (H.Use(a0) != 24)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                H.Act();
                object x5 = H.Make(sum & 63);
                GC.WaitForPendingFinalizers();
            }
            catch (InvalidOperationException)
            {
                try
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            object x7 = H.Make(sum & 63);
                            object x8 = (H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)) : H.Pass(H.Make(90))));
                        }
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        C1.Touch();
                        sum = sum * 5 + H.Use2(a0, H.Func());
                    }
                    H.Next();
                    object x9 = H.Pass(H.Make(98));
                }
                finally
                {
                    object x10 = H.Pass(H.Make(19));
                    object x11 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x1);
                }
                GC.Collect();
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(43)));
            }
            Array.Sort(H.Two, H.Cmp);
            GC.Collect();
            H.Direct();
            object x12 = H.Make(37);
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
            try
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(H.Make(39), H.Pass((H.Rnd(2) == 0 ? a0 : a0)));
                H.Next();
            }
            catch (Exception) when (H.Use(a0) != 23)
            {
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    GC.Collect();
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            GC.WaitForPendingFinalizers();
                            x2 = H.Make(17);
                        }
                        try
                        {
                            x2 = x2;
                            sum = sum * 5 + H.Use2(a0, H.Func());
                            object x6 = H.Make(sum & 63);
                            H.Next();
                        }
                        catch (E2)
                        {
                            H.Act();
                            x2 = x1;
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Func())), H.Make(sum & 63));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        GC.WaitForPendingFinalizers();
                    }
                }
                finally
                {
                    Pair p7 = H.MakePair(H.Make(95), x2);
                    H.Direct();
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Direct();
                sum = sum * 5 + H.Use(x2);
            }
            C11.Touch();
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            Pair p8 = H.MakePair(H.Make(sum & 63), x1);
            H.Next();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    H.Next();
                }
                catch (InvalidOperationException)
                {
                    Array.Sort(H.Two, H.Cmp);
                    x1 = H.Pass(a0);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    for (int i3 = 0; i3 < 2; i3++)
                    {
                        object x4 = H.Make(48);
                        x1 = H.Func();
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use2(H.Make(84), H.Make(27));
                }
                H.Direct();
                C14.Touch();
                for (int i5 = 0; i5 < 3; i5++)
                {
                    try
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                                object x6 = H.Make(12);
                                break;
                            }
                            H.Sort();
                        }
                        catch (E1)
                        {
                            try
                            {
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))), a0);
                                H.Act();
                            }
                            catch (E2)
                            {
                                a0 = a0;
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            catch (Exception) when (H.Use(x1) != 52)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                a0 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use2(H.Make(60), H.Make(60));
                            }
                            H.Sort();
                            H.Direct();
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(37));
                        }
                        catch (Exception)
                        {
                            Pair p7 = H.MakePair(H.Make(sum & 63), x1);
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Func()));
                        }
                        H.Next();
                        H.Sort();
                    }
                    catch (Exception)
                    {
                        a0 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use2(x1, a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Direct();
                    Pair p8 = H.MakePair(a0, a0);
                }
            }
            catch (E2)
            {
                object x9 = H.Func();
                H.Sort();
                sum = sum * 5 + H.Use2(a0, x1);
            }
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use2(x1, H.Func());
            object x10 = H.Func();
            object x11 = H.Make(74);
            H.Act();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                try
                {
                    x2 = H.Make(33);
                    Pair p4 = H.MakePair(H.Make(68), x2);
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            try
                            {
                                H.Sort();
                                H.Next();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use2(a0, H.Make(84));
                                throw;
                            }
                            C3.Touch();
                            H.Act();
                            x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(74));
                            H.Next();
                        }
                        finally
                        {
                            object x5 = H.Make(sum & 63);
                            try
                            {
                                x2 = x1;
                                GC.WaitForPendingFinalizers();
                                object x6 = Array.Find(H.Pairs, H.Find).Item1;
                                H.Next();
                            }
                            finally
                            {
                                object x7 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(x5);
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Sort();
                    }
                    H.Next();
                }
                catch (E1)
                {
                    try
                    {
                        x2 = H.Pass(H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(67));
                        a0 = H.Func();
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        Pair p8 = H.MakePair(H.Func(), x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    C13.Touch();
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(H.Make(98), null);
                }
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), a0);
                    if (H.Rnd(2) == 0)
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                        return sum;
                    }
                    else
                    {
                        H.Sort();
                    }
                    break;
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Pass(x1) : H.Make(37)));
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            H.Next();
            x1 = H.Make(19);
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(a0);
            for (int i4 = 0; i4 < 2; i4++)
            {
                C1.Touch();
                Pair p5 = H.MakePair(H.Make(sum & 63), a0);
                x2 = H.Make(sum & 63);
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                sum = sum * 5 + H.Use(p5.B);
                                p5 = H.MakePair(a0, H.Make(78));
                                p5 = H.MakePair(x2, null);
                                sum = sum * 5 + H.Use2(p5.A, H.Make(52));
                            }
                            x2 = x2;
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(x2, x2);
                            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            Pair p7 = H.MakePair(H.Pass(H.Make(24)), p5.A);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        GC.Collect();
                    }
                    else
                    {
                        object x8 = H.Make(7);
                        sum = sum * 5 + H.Use2(p5.A, H.Make(sum & 63));
                    }
                    Pair p9 = H.MakePair(H.Make(sum & 63), a0);
                    Pair p10 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), x2);
                    H.Act();
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x1);
                    H.Act();
                    sum = sum * 5 + H.Use2(H.Func(), x2);
                }
                H.Act();
                H.Act();
            }
            object x11 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
            a0 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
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
