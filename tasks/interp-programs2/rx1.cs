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
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    object x7 = H.Func();
                    C0.Touch();
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x3);
                                H.Sort();
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                        catch (E1)
                        {
                            GC.WaitForPendingFinalizers();
                            x2 = x7;
                            sum = sum * 5 + H.Use(x3);
                        }
                        sum = sum * 5 + H.Use(x2);
                        object x8 = H.Pass(H.Make(20));
                    }
                    sum = sum * 5 + H.Use2(H.Pass(x1), x1);
                    GC.WaitForPendingFinalizers();
                }
                Pair p9 = H.MakePair(x2, x2);
                if (H.Rnd(2) == 0)
                {
                    C14.Touch();
                    Array.Sort(H.Two, H.Cmp);
                    break;
                }
                object x10 = (H.Rnd(2) == 0 ? x3 : x2);
                object x11 = x2;
            }
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x2);
            object x12 = null;
            Array.Sort(H.Two, H.Cmp);
            H.Direct();
            x12 = H.Make(sum & 63);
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
            H.Next();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(x3, H.Func());
            object x5 = H.Make(sum & 63);
            for (int i6 = 0; i6 < 2; i6++)
            {
                for (int i7 = 0; i7 < 3; i7++)
                {
                    try
                    {
                        H.Direct();
                        if (H.Rnd(3) == 0)
                        {
                            H.Direct();
                            if (H.Rnd(2) == 0)
                            {
                                x1 = (H.Rnd(2) == 0 ? H.Make(9) : (H.Rnd(2) == 0 ? H.Make(20) : x5));
                                H.Next();
                                H.Sort();
                            }
                            try
                            {
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x8, H.Make(64));
                                object x9 = H.Pass(H.Make(sum & 63));
                                GC.WaitForPendingFinalizers();
                            }
                            catch (E2) when (H.Use(x3) != 37)
                            {
                                C8.Touch();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(H.Make(97), H.Pass(H.Func()));
                            }
                            catch (Exception)
                            {
                                x5 = H.Func();
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x2);
                                throw;
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        else
                        {
                            object x10 = x2;
                            Pair p11 = H.MakePair(H.Make(sum & 63), x2);
                        }
                        object x12 = H.Make(sum & 63);
                    }
                    catch (E1) when (H.Use(a0) != 14)
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Direct();
                    object x13 = H.Func();
                    H.Act();
                }
                x3 = H.Make(sum & 63);
                H.Sort();
                H.Next();
                x5 = H.Func();
            }
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(x1);
            }
            Pair p3 = H.MakePair(H.Make(sum & 63), a0);
            try
            {
                H.Next();
                object x4 = H.Pass(H.Make(45));
                GC.WaitForPendingFinalizers();
            }
            catch (E1)
            {
                H.Act();
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x3);
            Array.Sort(H.Two, H.Cmp);
            try
            {
                try
                {
                    object x5 = H.Pass(H.Make(sum & 63));
                    object x6 = H.Make(sum & 63);
                    H.Sort();
                }
                catch (InvalidOperationException)
                {
                    Pair p7 = H.MakePair(H.Make(67), x3);
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(40)), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                }
                catch (Exception)
                {
                    try
                    {
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            C3.Touch();
                            sum = sum * 5 + H.Use2(x2, H.Make(89));
                            GC.WaitForPendingFinalizers();
                        }
                    }
                    catch (Exception)
                    {
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception) when (H.Use(a0) != 35)
                        {
                            try
                            {
                                H.Next();
                                H.Sort();
                            }
                            catch (E1)
                            {
                                GC.WaitForPendingFinalizers();
                                Pair p9 = H.MakePair((H.Rnd(2) == 0 ? H.Make(79) : null), x3);
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), Array.Find(H.Pairs, H.Find).Item1);
                            }
                            catch (Exception) when (H.Use(x1) != 55)
                            {
                                x2 = H.Make(25);
                                x2 = H.Func();
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                            throw;
                        }
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    H.Act();
                    sum = sum * 5 + H.Use2(a0, H.Make(57));
                }
                C10.Touch();
                H.Next();
            }
            catch (Exception) when (H.Use(x1) != 31)
            {
                try
                {
                    for (int i10 = 0; i10 < 3; i10++)
                    {
                        sum = sum * 5 + H.Use(x3);
                        try
                        {
                            H.Act();
                            try
                            {
                                H.Direct();
                                H.Direct();
                                H.Act();
                            }
                            catch (E2)
                            {
                                C13.Touch();
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(87));
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception) when (H.Use(x1) != 34)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception) when (H.Use(x2) != 31)
                        {
                            x2 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x3);
                        }
                        x1 = H.Make(sum & 63);
                    }
                    H.Next();
                }
                catch (Exception)
                {
                    H.Next();
                    sum = sum * 5 + H.Use2(x3, x1);
                }
                H.Next();
                object x11 = H.Pass(H.Make(96));
                sum = sum * 5 + H.Use(x2);
                throw;
            }
            catch (Exception) when (H.Use(a0) != 13)
            {
                object x12 = x1;
                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
            }
            H.Direct();
            x3 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            GC.WaitForPendingFinalizers();
            try
            {
                try
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                        GC.WaitForPendingFinalizers();
                    }
                    catch (E1)
                    {
                        C14.Touch();
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Direct();
                    a0 = H.Make(sum & 63);
                }
                catch (E2)
                {
                    try
                    {
                        Pair p4 = H.MakePair(a0, x2);
                    }
                    catch (E1)
                    {
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                a0 = H.Make(26);
                                H.Next();
                                object x7 = H.Func();
                                sum = sum * 5 + H.Use(a0);
                            }
                            a0 = H.Make(16);
                        }
                        sum = sum * 5 + H.Use2(x1, H.Make(67));
                        throw;
                    }
                    object x8 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                Array.Sort(H.Two, H.Cmp);
                GC.Collect();
            }
            catch (InvalidOperationException)
            {
                try
                {
                    x1 = x2;
                }
                catch (E1)
                {
                    for (int i9 = 0; i9 < 2; i9++)
                    {
                        Pair p10 = H.MakePair(H.Make(52), a0);
                        object x11 = H.Func();
                        sum = sum * 5 + H.Use(x2);
                        a0 = x2;
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use(x1);
                }
                C14.Touch();
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            GC.Collect();
            C11.Touch();
            sum = sum * 5 + H.Use(x2);
            Pair p12 = H.MakePair(H.Make(76), a0);
            object x13 = H.Make(sum & 63);
            H.Next();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = a0;
            for (int i6 = 0; i6 < 2; i6++)
            {
                Array.Sort(H.Two, H.Cmp);
                GC.WaitForPendingFinalizers();
                C3.Touch();
            }
            try
            {
                H.Act();
                H.Sort();
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x3);
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x5);
            }
            GC.WaitForPendingFinalizers();
            H.Next();
            sum = sum * 5 + H.Use2(a0, H.Func());
            H.Sort();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x2);
            for (int i4 = 0; i4 < 2; i4++)
            {
                if (H.Rnd(3) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        H.Direct();
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                x1 = H.Func();
                                Pair p5 = H.MakePair(H.Pass(x1), x1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                C5.Touch();
                                sum = sum * 5 + H.Use2(x1, H.Make(65));
                            }
                        }
                    }
                    try
                    {
                        object x6 = H.Make(sum & 63);
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception) when (H.Use(x1) != 55)
                    {
                        try
                        {
                            C13.Touch();
                            H.Direct();
                        }
                        catch (E1) when (H.Use(x2) != 34)
                        {
                            try
                            {
                                object x7 = H.Make(sum & 63);
                                x2 = H.Make(68);
                            }
                            catch (E2)
                            {
                                object x8 = H.Func();
                                H.Direct();
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(80)), H.Make(sum & 63));
                            }
                            H.Direct();
                            x1 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            x2 = H.Make(sum & 63);
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x2);
                                break;
                            }
                            Pair p9 = H.MakePair(H.Make(72), a0);
                        }
                        catch (InvalidOperationException) when (H.Use(x1) != 45)
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        H.Next();
                        Pair p10 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
                        a0 = a0;
                    }
                }
                Pair p11 = H.MakePair(H.Pass(H.Pass(x2)), x1);
                GC.Collect();
                sum = sum * 5 + H.Use(a0);
            }
            x1 = H.Make(2);
            sum = sum * 5 + H.Use2(H.Make(16), H.Pass(H.Pass(H.Make(69))));
            sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(39))), H.Pass(H.Make(sum & 63)));
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            object x12 = H.Func();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                object x4 = H.Make(86);
                sum = sum * 5 + H.Use(x1);
                object x5 = x4;
                if (H.Rnd(2) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                }
                H.Sort();
            }
            sum = sum * 5 + H.Use(a0);
            x1 = (H.Rnd(2) == 0 ? H.Make(5) : H.Make(93));
            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(45)));
            for (int i6 = 0; i6 < 3; i6++)
            {
                for (int i7 = 0; i7 < 2; i7++)
                {
                    object x8 = H.Pass((H.Rnd(2) == 0 ? H.Make(82) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(26))));
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(48));
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                H.Next();
                                sum = sum * 5 + H.Use(x8);
                            }
                            H.Act();
                            try
                            {
                                GC.WaitForPendingFinalizers();
                            }
                            catch (InvalidOperationException) when (H.Use(x8) != 12)
                            {
                                Pair p9 = H.MakePair(H.Make(27), a0);
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))), H.Make(99));
                                throw;
                            }
                            Array.Sort(H.Two, H.Cmp);
                            GC.Collect();
                        }
                        catch (Exception)
                        {
                            object x10 = (H.Rnd(2) == 0 ? a0 : x8);
                            sum = sum * 5 + H.Use2(H.Func(), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                        }
                        C7.Touch();
                        try
                        {
                            sum = sum * 5 + H.Use(x8);
                        }
                        catch (InvalidOperationException) when (H.Use(x1) != 26)
                        {
                            H.Next();
                            try
                            {
                                x8 = x1;
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception) when (H.Use(x8) != 36)
                        {
                            try
                            {
                                x8 = H.Pass(H.Make(sum & 63));
                                H.Act();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                            }
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(x8));
                        }
                    }
                    sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                }
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(34)));
                object x11 = H.Func();
                object x12 = a0;
            }
            sum = sum * 5 + H.Use(x1);
            H.Next();
        }
        sum = sum * 5 + H.Use2(x1, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Next();
            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(6));
            object x3 = H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(8)) : H.Make(51)));
            sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
            object x4 = H.Make(95);
            for (int i5 = 0; i5 < 3; i5++)
            {
                try
                {
                    sum = sum * 5 + H.Use2(H.Func(), a0);
                    x3 = H.Make(sum & 63);
                }
                finally
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                }
                H.Next();
                GC.Collect();
            }
            sum = sum * 5 + H.Use2(H.Make(46), (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Func()));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x2);
            Pair p5 = H.MakePair(H.Make(92), x2);
            for (int i6 = 0; i6 < 2; i6++)
            {
                H.Direct();
                sum = sum * 5 + H.Use(p5.A);
            }
            object x7 = H.Make(sum & 63);
            try
            {
                for (int i8 = 0; i8 < 3; i8++)
                {
                    try
                    {
                        H.Sort();
                        H.Act();
                    }
                    catch (Exception) when (H.Use(x2) != 41)
                    {
                        Pair p9 = H.MakePair(null, a0);
                        x7 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x7);
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                    try
                    {
                        H.Next();
                        object x10 = H.Make(80);
                        try
                        {
                            object x11 = H.Make(89);
                            try
                            {
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x11 : H.Func()), H.Pass(H.Make(34)));
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(H.Make(58)));
                                H.Direct();
                                H.Act();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(x3, H.Make(14));
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            GC.Collect();
                        }
                        catch (E1) when (H.Use(p5.A) != 51)
                        {
                            try
                            {
                                object x12 = H.Pass(H.Pass(H.Func()));
                            }
                            catch (InvalidOperationException)
                            {
                                GC.WaitForPendingFinalizers();
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(p5.A);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(x10, (H.Rnd(2) == 0 ? H.Make(90) : H.Make(sum & 63)));
                                sum = sum * 5 + H.Use(x7);
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use(x7);
                        }
                        catch (Exception)
                        {
                            for (int i13 = 0; i13 < 3; i13++)
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(null)), H.Make(sum & 63));
                                object x14 = x1;
                            }
                            a0 = null;
                            sum = sum * 5 + H.Use(p5.A);
                            throw;
                        }
                        H.Direct();
                    }
                    catch (E1)
                    {
                        x7 = x1;
                        a0 = H.Make(71);
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    GC.Collect();
                    H.Direct();
                }
                a0 = H.Make(sum & 63);
                object x15 = H.Make(sum & 63);
            }
            catch (InvalidOperationException) when (H.Use(x1) != 44)
            {
                object x16 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                H.Act();
                C5.Touch();
                sum = sum * 5 + H.Use(x7);
            }
            H.Next();
            C7.Touch();
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(9)) : (H.Rnd(2) == 0 ? x2 : H.Func())), H.Make(58));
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
                x2 = H.Pass(H.Make(10));
                GC.Collect();
            }
            catch (E2)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(23))), x2);
            }
            catch (Exception)
            {
                GC.WaitForPendingFinalizers();
                try
                {
                    try
                    {
                        x1 = H.Make(sum & 63);
                        object x4 = H.Func();
                        sum = sum * 5 + H.Use(a0);
                        H.Direct();
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(65));
                        sum = sum * 5 + H.Use2(H.Make(65), H.Make(sum & 63));
                    }
                    catch (Exception) when (H.Use(a0) != 10)
                    {
                        object x5 = x1;
                        sum = sum * 5 + H.Use(x2);
                    }
                    GC.Collect();
                    x1 = H.Make(sum & 63);
                    Pair p6 = H.MakePair((H.Rnd(2) == 0 ? x1 : x1), x1);
                }
                finally
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(H.Make(84), H.Make(23));
                        Pair p7 = H.MakePair(H.Make(32), x1);
                    }
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x2);
                }
                GC.Collect();
                sum = sum * 5 + H.Use2(x1, H.Make(12));
            }
            if (H.Rnd(2) == 0)
            {
                try
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            object x8 = x1;
                            if (H.Rnd(2) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Pair p9 = H.MakePair(H.Pass(H.Func()), x2);
                                object x10 = H.Pass(H.Func());
                            }
                            a0 = H.Make(sum & 63);
                            continue;
                        }
                        object x11 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                        H.Next();
                    }
                    catch (E2)
                    {
                        a0 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Act();
                    sum = sum * 5 + H.Use(x2);
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x2);
                break;
            }
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Direct();
            sum = sum * 5 + H.Use2(x1, H.Make(52));
            sum = sum * 5 + H.Use(x1);
            try
            {
                H.Direct();
                sum = sum * 5 + H.Use(a0);
            }
            catch (E2) when (H.Use(a0) != 25)
            {
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(19));
                        a0 = x1;
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            try
                            {
                                GC.WaitForPendingFinalizers();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                x1 = (H.Rnd(2) == 0 ? H.Make(89) : H.Pass(H.Make(49)));
                                sum = sum * 5 + H.Use2(a0, H.Make(78));
                            }
                            H.Act();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            a0 = H.Func();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception) when (H.Use(a0) != 11)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        C3.Touch();
                        Pair p4 = H.MakePair(a0, x1);
                        H.Next();
                    }
                    H.Next();
                }
                catch (InvalidOperationException)
                {
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                    throw;
                }
                C13.Touch();
                x1 = H.Make(57);
                sum = sum * 5 + H.Use2(x1, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
            }
            catch (Exception)
            {
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(x1, a0);
                throw;
            }
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(H.Func(), x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                x1 = H.Func();
                sum = sum * 5 + H.Use(a0);
                C9.Touch();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1)
            {
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        try
                        {
                            object x5 = x2;
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            object x6 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x3);
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                x2 = H.Func();
                            }
                            else
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                        C10.Touch();
                        if (H.Rnd(3) == 0)
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                                H.Next();
                                Pair p9 = H.MakePair(H.Func(), x8);
                                H.Next();
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                    }
                    catch (E1)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use2(a0, x2);
                    }
                    H.Act();
                }
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            catch (Exception)
            {
                object x10 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x3);
            }
            GC.Collect();
            x2 = H.Make(2);
            sum = sum * 5 + H.Use(x3);
            H.Next();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(88));
                x2 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
            }
            H.Direct();
            for (int i5 = 0; i5 < 3; i5++)
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    try
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                x2 = H.Make(63);
                                H.Sort();
                            }
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(78));
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(H.Make(19), Array.Find(H.Pairs, H.Find).Item1);
                            }
                            H.Act();
                        }
                        catch (InvalidOperationException)
                        {
                            a0 = H.Make(sum & 63);
                            H.Act();
                            sum = sum * 5 + H.Use2(x1, a0);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        C9.Touch();
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(x2);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(x2, H.Func());
                        throw;
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x2);
                }
                try
                {
                    object x7 = H.Make(sum & 63);
                    x7 = H.Make(14);
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                        x1 = H.Make(66);
                        H.Direct();
                        Pair p9 = H.MakePair(H.Make(sum & 63), x7);
                    }
                    H.Next();
                }
                finally
                {
                    sum = sum * 5 + H.Use(a0);
                    a0 = H.Pass(H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x2);
                }
                Array.Sort(H.Two, H.Cmp);
                H.Sort();
            }
            object x10 = H.Make(sum & 63);
            a0 = x10;
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Func();
            H.Next();
            if (H.Rnd(2) == 0)
            {
                object x5 = H.Make(28);
                sum = sum * 5 + H.Use2(H.Pass(a0), H.Func());
                object x6 = x5;
                break;
            }
            else
            {
                for (int i7 = 0; i7 < 3; i7++)
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        a0 = H.Make(sum & 63);
                        if (H.Rnd(3) == 0)
                        {
                            object x8 = H.Func();
                            try
                            {
                                sum = sum * 5 + H.Use2(null, a0);
                                H.Act();
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                object x9 = H.Make(75);
                                object x10 = H.Func();
                                sum = sum * 5 + H.Use2(H.Pass(H.Func()), Array.Find(H.Pairs, H.Find).Item1);
                            }
                        }
                    }
                    catch (InvalidOperationException) when (H.Use(x4) != 48)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Make(36), H.Make(10));
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x4);
                        sum = sum * 5 + H.Use2(x4, (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(13))) : a0));
                        throw;
                    }
                    H.Direct();
                    x4 = H.Pass(H.Pass(H.Make(sum & 63)));
                }
                try
                {
                    try
                    {
                        H.Next();
                        H.Next();
                    }
                    catch (E1) when (H.Use(x1) != 4)
                    {
                        Pair p11 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x4);
                        a0 = H.Pass(H.Pass(H.Make(65)));
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    catch (Exception)
                    {
                        x4 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
                    }
                    object x12 = H.Pass(H.Make(33));
                    H.Next();
                    H.Direct();
                }
                catch (E1) when (H.Use(x4) != 52)
                {
                    object x13 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception)
                {
                    x1 = H.Func();
                    sum = sum * 5 + H.Use(x4);
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use(x1);
                try
                {
                    object x3 = H.Make(71);
                    try
                    {
                        object x4 = H.Make(92);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        GC.WaitForPendingFinalizers();
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            object x6 = H.Pass(H.Make(sum & 63));
                            if (H.Rnd(3) == 0)
                            {
                                object x7 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x7);
                                x6 = H.Pass(H.Func());
                                continue;
                            }
                            if (H.Rnd(2) == 0)
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), x6);
                                H.Direct();
                                return sum;
                            }
                        }
                        sum = sum * 5 + H.Use2(x3, H.Make(72));
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use2(x1, a0);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(x1);
                    x1 = H.Make(15);
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, Array.Find(H.Pairs, H.Find).Item1);
                }
                H.Direct();
                Pair p9 = H.MakePair(H.Make(sum & 63), a0);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException)
            {
                try
                {
                    x1 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(77) : H.Func()) : H.Func());
                    H.Next();
                }
                catch (E1)
                {
                    try
                    {
                        object x10 = H.Make(sum & 63);
                        for (int i11 = 0; i11 < 3; i11++)
                        {
                            sum = sum * 5 + H.Use(a0);
                            x10 = H.Func();
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Make(sum & 63)));
                            x1 = H.Make(27);
                        }
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use2(H.Make(90), H.Make(16));
                        sum = sum * 5 + H.Use2(x1, H.Make(6));
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
                H.Sort();
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            catch (Exception)
            {
                object x12 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
            }
            C0.Touch();
            x1 = (H.Rnd(2) == 0 ? a0 : (H.Rnd(2) == 0 ? H.Func() : H.Make(25)));
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(a0);
            object x13 = H.Make(50);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        x1 = H.Func();
                        C6.Touch();
                    }
                    sum = sum * 5 + H.Use(x1);
                }
            }
            try
            {
                H.Act();
                try
                {
                    sum = sum * 5 + H.Use(x2);
                    Array.Sort(H.Two, H.Cmp);
                    H.Direct();
                }
                finally
                {
                    sum = sum * 5 + H.Use2(x2, H.Make(33));
                    sum = sum * 5 + H.Use2(H.Make(86), Array.Find(H.Pairs, H.Find).Item1);
                }
                H.Next();
                try
                {
                    Pair p6 = H.MakePair(null, a0);
                    sum = sum * 5 + H.Use(x2);
                    a0 = H.Make(79);
                    H.Sort();
                }
                catch (E2) when (H.Use(x3) != 3)
                {
                    try
                    {
                        try
                        {
                            try
                            {
                                object x7 = H.Make(sum & 63);
                                Pair p8 = H.MakePair(H.Make(sum & 63), x7);
                                sum = sum * 5 + H.Use(a0);
                                GC.Collect();
                            }
                            catch (E2) when (H.Use(x3) != 57)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                        }
                        catch (Exception)
                        {
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x10 = H.Pass(x2);
                                object x11 = H.Make(12);
                            }
                            object x12 = H.Pass(H.Make(99));
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Act();
                        sum = sum * 5 + H.Use2(x1, H.Make(99));
                    }
                    finally
                    {
                        object x13 = H.Make(57);
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(76)), H.Func());
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use(x1);
                }
                GC.Collect();
                GC.Collect();
            }
            finally
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
            }
            Array.Sort(H.Two, H.Cmp);
            GC.WaitForPendingFinalizers();
            H.Sort();
            x2 = H.Make(sum & 63);
            x2 = H.Func();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = x1;
            object x5 = H.Make(0);
            for (int i6 = 0; i6 < 3; i6++)
            {
                for (int i7 = 0; i7 < 3; i7++)
                {
                    try
                    {
                        try
                        {
                            x2 = (H.Rnd(2) == 0 ? a0 : H.Func());
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x5);
                                throw;
                            }
                            catch (Exception)
                            {
                                object x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x5);
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E2) when (H.Use(x4) != 13)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x5);
                            }
                            catch (E2)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                x5 = x5;
                                sum = sum * 5 + H.Use2(x1, x4);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x5);
                        }
                        GC.WaitForPendingFinalizers();
                        try
                        {
                            x4 = x4;
                            x4 = x1;
                        }
                        finally
                        {
                            object x10 = H.Pass(H.Pass(H.Func()));
                            sum = sum * 5 + H.Use2(x10, H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Sort();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        a0 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                        sum = sum * 5 + H.Use(x4);
                    }
                    GC.WaitForPendingFinalizers();
                    object x11 = H.Pass(H.Pass(H.Make(sum & 63)));
                    sum = sum * 5 + H.Use(x1);
                }
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(x1, H.Make(64));
                sum = sum * 5 + H.Use(x4);
                Array.Sort(H.Two, H.Cmp);
            }
            object x12 = H.Make(sum & 63);
            x1 = x12;
            sum = sum * 5 + H.Use2(H.Func(), H.Func());
        }
        sum = sum * 5 + H.Use2(a0, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    object x4 = H.Pass(H.Func());
                    object x5 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use2(x4, null);
                }
                else
                {
                    sum = sum * 5 + H.Use(x1);
                    try
                    {
                        C6.Touch();
                        H.Next();
                    }
                    catch (E2)
                    {
                        try
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                                H.Sort();
                                H.Direct();
                            }
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
                            Pair p7 = H.MakePair(a0, a0);
                            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        catch (Exception) when (H.Use(a0) != 37)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(4));
                                Array.Sort(H.Two, H.Cmp);
                                H.Act();
                                C11.Touch();
                            }
                            catch (Exception)
                            {
                                Pair p8 = H.MakePair(H.Func(), x1);
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            C7.Touch();
                            sum = sum * 5 + H.Use(x2);
                        }
                        C3.Touch();
                        sum = sum * 5 + H.Use(x2);
                    }
                    GC.Collect();
                }
                H.Direct();
                H.Next();
            }
            object x9 = Array.Find(H.Pairs, H.Find).Item1;
            x2 = H.Func();
            sum = sum * 5 + H.Use2(x9, x1);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Pass(H.Make(50));
            Array.Sort(H.Two, H.Cmp);
            if (H.Rnd(2) == 0)
            {
                try
                {
                    H.Act();
                    H.Next();
                    try
                    {
                        x2 = H.Pass(H.Pass(H.Make(74)));
                        object x6 = H.Pass(H.Make(sum & 63));
                        try
                        {
                            GC.WaitForPendingFinalizers();
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, x6);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x7 = H.Make(90);
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                            try
                            {
                                sum = sum * 5 + H.Use(x6);
                                H.Direct();
                                Pair p8 = H.MakePair(H.Make(sum & 63), x3);
                                H.Next();
                            }
                            catch (E1)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(37))), Array.Find(H.Pairs, H.Find).Item1);
                            }
                            C11.Touch();
                            sum = sum * 5 + H.Use(x3);
                            throw;
                        }
                        catch (Exception)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                            }
                            finally
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x1);
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(x6);
                                H.Sort();
                            }
                            catch (InvalidOperationException) when (H.Use(x6) != 45)
                            {
                                sum = sum * 5 + H.Use(x2);
                                x3 = x2;
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(41));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(H.Func(), x1);
                                object x9 = H.Make(31);
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(59));
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Act();
                        H.Act();
                    }
                    catch (Exception)
                    {
                        object x10 = H.Func();
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Direct();
                    H.Sort();
                }
                catch (Exception)
                {
                    x2 = H.Make(36);
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                C4.Touch();
                break;
            }
            C0.Touch();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                sum = sum * 5 + H.Use2(H.Make(60), H.Make(sum & 63));
                sum = sum * 5 + H.Use(a0);
                object x4 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                H.Direct();
            }
            catch (E1) when (H.Use(a0) != 23)
            {
                Pair p5 = H.MakePair(H.Func(), a0);
                sum = sum * 5 + H.Use(x2);
            }
            C8.Touch();
            try
            {
                try
                {
                    sum = sum * 5 + H.Use2(a0, H.Pass((H.Rnd(2) == 0 ? H.Func() : H.Make(62))));
                    GC.Collect();
                }
                catch (Exception)
                {
                    Array.Sort(H.Two, H.Cmp);
                    if (H.Rnd(2) == 0)
                    {
                        object x6 = Array.Find(H.Pairs, H.Find).Item1;
                        x1 = H.Make(49);
                    }
                    else
                    {
                        if (H.Rnd(3) == 0)
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                object x8 = H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(79) : H.Make(sum & 63)) : H.Make(sum & 63)));
                                GC.WaitForPendingFinalizers();
                                object x9 = H.Make(26);
                                Pair p10 = H.MakePair(H.Make(sum & 63), x1);
                            }
                            Pair p11 = H.MakePair(H.Make(54), x2);
                            H.Sort();
                            return sum;
                        }
                    }
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), a0);
                }
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                H.Next();
                C4.Touch();
            }
            finally
            {
                x2 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(a0);
            }
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(a0);
            x2 = a0;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(H.Func(), a0);
            try
            {
                try
                {
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        sum = sum * 5 + H.Use2(p3.B, null);
                        sum = sum * 5 + H.Use(a0);
                        GC.WaitForPendingFinalizers();
                        try
                        {
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                p3 = H.MakePair(x1, H.Make(sum & 63));
                                H.Next();
                                object x6 = H.Make(94);
                            }
                            C14.Touch();
                            if (H.Rnd(3) == 0)
                            {
                                object x7 = Array.Find(H.Pairs, H.Find).Item1;
                                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                                continue;
                            }
                            C13.Touch();
                        }
                        catch (E2)
                        {
                            x1 = H.Pass(H.Make(sum & 63));
                            if (H.Rnd(2) == 0)
                            {
                                a0 = H.Func();
                                GC.WaitForPendingFinalizers();
                                Pair p9 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                            }
                            sum = sum * 5 + H.Use2(p3.A, H.Make(17));
                        }
                        catch (Exception)
                        {
                            object x10 = (H.Rnd(2) == 0 ? x1 : H.Make(47));
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                }
                catch (E2) when (H.Use(x1) != 14)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception) when (H.Use(a0) != 11)
                {
                    sum = sum * 5 + H.Use(p3.A);
                    Pair p11 = H.MakePair(H.Pass(H.Pass(H.Make(13))), x1);
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                object x12 = H.Make(sum & 63);
                object x13 = H.Pass(a0);
            }
            catch (Exception)
            {
                Pair p14 = H.MakePair(H.Pass(H.Make(58)), x1);
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(a0, H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func())));
            }
            p3 = H.MakePair(p3.B, H.Pass(H.Make(39)));
            Pair p15 = H.MakePair(H.Make(41), a0);
            H.Direct();
            H.Direct();
        }
        sum = sum * 5 + H.Use2(x1, H.Make(16));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    sum = sum * 5 + H.Use2(x3, H.Make(33));
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        H.Next();
                    }
                    catch (Exception)
                    {
                        x3 = (H.Rnd(2) == 0 ? x1 : (H.Rnd(2) == 0 ? H.Make(51) : H.Pass(H.Make(sum & 63))));
                        H.Direct();
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(55));
                    }
                    try
                    {
                        object x7 = H.Make(sum & 63);
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use2(H.Make(58), x3);
                            continue;
                        }
                    }
                    catch (E1)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            x3 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(58))) : H.Pass(x3));
                            H.Sort();
                            break;
                        }
                        else
                        {
                            H.Act();
                            try
                            {
                                object x8 = H.Make(62);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                C2.Touch();
                                sum = sum * 5 + H.Use2(H.Make(18), H.Make(sum & 63));
                            }
                            H.Act();
                        }
                        object x9 = H.Func();
                        sum = sum * 5 + H.Use(x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    C7.Touch();
                }
                x3 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(x3);
            }
            H.Direct();
            sum = sum * 5 + H.Use(a0);
            object x10 = Array.Find(H.Pairs, H.Find).Item1;
            object x11 = (H.Rnd(2) == 0 ? H.Make(20) : H.Make(2));
            sum = sum * 5 + H.Use(x3);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                a0 = a0;
                try
                {
                    H.Sort();
                }
                finally
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Func(), H.Func());
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Direct();
                            H.Act();
                        }
                        catch (E1)
                        {
                            H.Act();
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        x1 = H.Make(22);
                    }
                    else
                    {
                        H.Act();
                    }
                    object x4 = H.Pass(H.Func());
                    sum = sum * 5 + H.Use2(null, H.Make(83));
                }
                GC.WaitForPendingFinalizers();
                C0.Touch();
            }
            else
            {
                object x5 = Array.Find(H.Pairs, H.Find).Item1;
                for (int i6 = 0; i6 < 3; i6++)
                {
                    H.Sort();
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(x1);
                        H.Next();
                        sum = sum * 5 + H.Use(x2);
                        break;
                    }
                    x1 = H.Pass(H.Make(sum & 63));
                }
            }
            try
            {
                for (int i7 = 0; i7 < 2; i7++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            H.Direct();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            Pair p8 = H.MakePair(x2, a0);
                            sum = sum * 5 + H.Use2(a0, H.Make(53));
                            throw;
                        }
                    }
                    else
                    {
                        object x9 = H.Make(sum & 63);
                    }
                    for (int i10 = 0; i10 < 3; i10++)
                    {
                        sum = sum * 5 + H.Use(x2);
                        C2.Touch();
                        Pair p11 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), x1);
                        sum = sum * 5 + H.Use(x2);
                        Pair p12 = H.MakePair(H.Make(36), a0);
                    }
                }
                H.Act();
                a0 = H.Func();
            }
            catch (Exception) when (H.Use(x1) != 18)
            {
                H.Next();
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                x2 = H.Make(sum & 63);
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            GC.Collect();
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(x1, H.Make(19));
            object x13 = H.Make(43);
            a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : x13);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                C5.Touch();
                sum = sum * 5 + H.Use2(H.Make(96), H.Make(48));
                x2 = H.Make(14);
                sum = sum * 5 + H.Use(a0);
                Pair p6 = H.MakePair(H.Make(49), x2);
            }
            Pair p7 = H.MakePair(H.Make(sum & 63), x3);
            if (H.Rnd(2) == 0)
            {
                x1 = a0;
            }
            try
            {
                for (int i8 = 0; i8 < 3; i8++)
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use2(p7.A, H.Make(sum & 63));
                    }
                    for (int i9 = 0; i9 < 2; i9++)
                    {
                        H.Next();
                        try
                        {
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                C7.Touch();
                                H.Next();
                            }
                            catch (E2) when (H.Use(x1) != 56)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(45));
                            }
                        }
                        catch (Exception)
                        {
                            object x10 = x1;
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Sort();
                        try
                        {
                            try
                            {
                                C9.Touch();
                                Array.Sort(H.Two, H.Cmp);
                                object x11 = H.Make(sum & 63);
                                H.Next();
                            }
                            catch (E2)
                            {
                                object x12 = H.Make(63);
                                sum = sum * 5 + H.Use(p7.A);
                            }
                            catch (Exception) when (H.Use(x2) != 4)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(p7.A);
                                throw;
                            }
                            GC.Collect();
                        }
                        catch (Exception) when (H.Use(x3) != 6)
                        {
                            try
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), x3);
                                GC.Collect();
                            }
                            finally
                            {
                                object x13 = (H.Rnd(2) == 0 ? x2 : p7.B);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            H.Act();
                            p7 = H.MakePair(x3, H.Make(77));
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            object x14 = x2;
                            sum = sum * 5 + H.Use2(a0, H.Make(29));
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    x2 = x2;
                    H.Direct();
                }
                Pair p15 = H.MakePair(H.Make(78), x1);
                Pair p16 = H.MakePair(H.Make(33), x1);
                H.Next();
            }
            catch (E2)
            {
                Pair p17 = H.MakePair(H.Make(sum & 63), x1);
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception) when (H.Use(x1) != 12)
            {
                sum = sum * 5 + H.Use2(x1, H.Func());
                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
            }
            H.Direct();
            C4.Touch();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                H.Direct();
                Pair p5 = H.MakePair(a0, x3);
                GC.Collect();
                H.Direct();
            }
            catch (Exception)
            {
                H.Act();
                for (int i6 = 0; i6 < 3; i6++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                x3 = H.Pass(a0);
                                H.Direct();
                            }
                            try
                            {
                                x1 = H.Make(43);
                            }
                            catch (Exception)
                            {
                                x3 = H.Make(95);
                                object x8 = H.Func();
                                sum = sum * 5 + H.Use2(x1, H.Make(18));
                            }
                            H.Direct();
                            a0 = H.Make(sum & 63);
                        }
                        else
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1) when (H.Use(a0) != 38)
                            {
                                object x9 = x1;
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception) when (H.Use(x2) != 28)
                            {
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x2);
                            }
                            C4.Touch();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        x1 = H.Pass(H.Make(48));
                    }
                    sum = sum * 5 + H.Use(x2);
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                }
                sum = sum * 5 + H.Use2(x3, H.Func());
                throw;
            }
            H.Sort();
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x1);
            x3 = H.Make(75);
            H.Act();
            x3 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : null);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use(a0);
                H.Direct();
            }
            finally
            {
                try
                {
                    x1 = H.Make(40);
                    try
                    {
                        object x3 = H.Make(sum & 63);
                        for (int i4 = 0; i4 < 3; i4++)
                        {
                            x1 = H.Make(sum & 63);
                            if (H.Rnd(3) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                a0 = x3;
                                continue;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                            }
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                sum = sum * 5 + H.Use(x3);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x3 : H.Make(sum & 63)), H.Make(28));
                                GC.Collect();
                                sum = sum * 5 + H.Use2(a0, H.Make(33));
                            }
                            sum = sum * 5 + H.Use(x1);
                            GC.WaitForPendingFinalizers();
                        }
                    }
                    catch (E2)
                    {
                        a0 = x1;
                        sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))), (H.Rnd(2) == 0 ? H.Func() : H.Make(9)));
                        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    object x6 = x1;
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(18)));
                }
                a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func());
                sum = sum * 5 + H.Use(a0);
            }
            object x7 = H.Make(sum & 63);
            object x8 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
            Pair p9 = H.MakePair(H.Make(sum & 63), x1);
            GC.Collect();
            object x10 = H.Make(84);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.Collect();
            try
            {
                try
                {
                    Pair p5 = H.MakePair(H.Make(22), x3);
                }
                catch (E2) when (H.Use(x1) != 45)
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(64)));
                    throw;
                }
                C11.Touch();
            }
            catch (InvalidOperationException) when (H.Use(a0) != 22)
            {
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(a0, H.Func());
            }
            H.Act();
            H.Act();
            object x6 = a0;
            sum = sum * 5 + H.Use(x1);
            x6 = H.Make(sum & 63);
            H.Direct();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
            GC.Collect();
            C7.Touch();
            for (int i4 = 0; i4 < 3; i4++)
            {
                sum = sum * 5 + H.Use(x3);
                try
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use(x3);
                            object x6 = H.Pass(H.Make(87));
                            try
                            {
                                Pair p7 = H.MakePair(H.Make(62), a0);
                                sum = sum * 5 + H.Use(p7.B);
                                H.Act();
                            }
                            catch (InvalidOperationException)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        else
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(90), H.Make(20));
                            }
                            catch (E1)
                            {
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            try
                            {
                                C5.Touch();
                                sum = sum * 5 + H.Use2(x1, H.Make(72));
                                object x9 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass((H.Rnd(2) == 0 ? H.Make(34) : H.Make(11))));
                                H.Sort();
                            }
                            catch (Exception)
                            {
                                Pair p10 = H.MakePair(H.Make(86), a0);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                throw;
                            }
                        }
                        catch (Exception)
                        {
                            object x11 = H.Make(sum & 63);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(a0, a0);
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(4)));
                    }
                    object x12 = H.Make(81);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                sum = sum * 5 + H.Use(x1);
            }
            object x13 = x3;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x1);
            x1 = H.Make(14);
            x2 = x1;
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                object x7 = H.Make(sum & 63);
                                H.Next();
                            }
                            catch (Exception)
                            {
                                x3 = H.Func();
                                sum = sum * 5 + H.Use2(x2, H.Make(20));
                            }
                            try
                            {
                                H.Sort();
                                H.Next();
                            }
                            finally
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x2, H.Make(72));
                            }
                        }
                        else
                        {
                            try
                            {
                                object x8 = H.Make(sum & 63);
                                Pair p9 = H.MakePair(H.Make(sum & 63), x2);
                            }
                            catch (E2) when (H.Use(x1) != 6)
                            {
                                object x10 = H.Make(sum & 63);
                                object x11 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                object x12 = H.Make(79);
                                object x13 = H.Func();
                                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                                throw;
                            }
                            H.Direct();
                        }
                        try
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Next();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(H.Make(16), a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            H.Direct();
                            H.Act();
                        }
                        catch (Exception)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(a0, H.Make(85));
                H.Next();
            }
            finally
            {
                x1 = H.Func();
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use(x2);
            }
            H.Act();
            sum = sum * 5 + H.Use(x1);
            object x14 = H.Func();
        }
        sum = sum * 5 + H.Use2(x3, H.Pass(H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            try
            {
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1)
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    H.Sort();
                    sum = sum * 5 + H.Use(a0);
                    H.Direct();
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    Pair p6 = H.MakePair(H.Make(sum & 63), x2);
                }
                H.Direct();
                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
            }
            catch (Exception) when (H.Use(x1) != 9)
            {
                if (H.Rnd(2) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                GC.WaitForPendingFinalizers();
                                continue;
                            }
                            else
                            {
                                Pair p7 = H.MakePair(H.Make(8), x2);
                                GC.Collect();
                            }
                            x3 = H.Make(sum & 63);
                        }
                        catch (E1)
                        {
                            try
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                                GC.WaitForPendingFinalizers();
                            }
                            finally
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            H.Direct();
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(x1);
                        }
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    continue;
                }
                else
                {
                    H.Direct();
                }
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x2);
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x3);
            a0 = H.Func();
            Array.Sort(H.Two, H.Cmp);
            GC.Collect();
        }
        sum = sum * 5 + H.Use2(x3, H.Make(90));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            object x3 = H.Make(44);
            if (H.Rnd(3) == 0)
            {
                try
                {
                    H.Next();
                    x3 = x3;
                    object x4 = H.Make(sum & 63);
                }
                catch (E1) when (H.Use(x3) != 31)
                {
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(H.Make(15), H.Make(71));
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                        }
                        finally
                        {
                            object x5 = H.Make(sum & 63);
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(x5));
                                C7.Touch();
                                GC.Collect();
                            }
                            catch (E2)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use2(H.Make(37), H.Make(sum & 63));
                            }
                            catch (Exception) when (H.Use(x1) != 50)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(H.Make(53), H.Pass(H.Func()));
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                        }
                        GC.Collect();
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                    sum = sum * 5 + H.Use(x3);
                }
                catch (Exception) when (H.Use(a0) != 20)
                {
                    object x6 = H.Make(85);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Sort();
                x1 = Array.Find(H.Pairs, H.Find).Item1;
                H.Next();
            }
            Pair p7 = H.MakePair(H.Make(sum & 63), x1);
            Pair p8 = H.MakePair(H.Make(sum & 63), p7.B);
            Array.Sort(H.Two, H.Cmp);
            H.Sort();
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Make(30));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Act();
            for (int i3 = 0; i3 < 2; i3++)
            {
                sum = sum * 5 + H.Use(a0);
                try
                {
                    try
                    {
                        Pair p4 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use2(a0, a0);
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Make(24)));
                        throw;
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use(x1);
                    GC.Collect();
                }
                finally
                {
                    Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x1);
                }
            }
            try
            {
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        Pair p6 = H.MakePair(H.Make(54), x1);
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            H.Next();
                        }
                        catch (E2) when (H.Use(x1) != 44)
                        {
                            a0 = H.Pass(H.Func());
                            H.Sort();
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(94));
                                sum = sum * 5 + H.Use(a0);
                                Pair p8 = H.MakePair(H.Pass(H.Func()), a0);
                            }
                            continue;
                        }
                        sum = sum * 5 + H.Use2(a0, x1);
                    }
                    catch (Exception) when (H.Use(a0) != 45)
                    {
                        object x9 = H.Make(43);
                        GC.Collect();
                        sum = sum * 5 + H.Use2(H.Pass(x1), a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    GC.Collect();
                }
                catch (E2)
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
                H.Act();
            }
            catch (E1) when (H.Use(a0) != 46)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(a0);
            }
            GC.Collect();
            H.Act();
            Array.Sort(H.Two, H.Cmp);
            object x10 = H.Make(22);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                if (H.Rnd(2) == 0)
                {
                    x2 = H.Make(51);
                }
                H.Next();
            }
            catch (E2) when (H.Use(x3) != 30)
            {
                x1 = H.Make(48);
                sum = sum * 5 + H.Use2(H.Pass(a0), H.Make(45));
                sum = sum * 5 + H.Use2(H.Make(31), H.Make(86));
            }
            catch (Exception)
            {
                try
                {
                    try
                    {
                        object x5 = H.Make(sum & 63);
                        object x6 = H.Make(sum & 63);
                    }
                    catch (InvalidOperationException)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Sort();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x1);
                    try
                    {
                        try
                        {
                            try
                            {
                                H.Act();
                                object x7 = Array.Find(H.Pairs, H.Find).Item1;
                                object x8 = H.Make(sum & 63);
                                H.Next();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x3);
                                x3 = x2;
                                sum = sum * 5 + H.Use2(x2, H.Make(97));
                            }
                            x3 = H.Make(98);
                            H.Act();
                        }
                        catch (E1) when (H.Use(x3) != 41)
                        {
                            Pair p9 = H.MakePair(H.Pass(H.Make(6)), a0);
                            x1 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                        for (int i10 = 0; i10 < 2; i10++)
                        {
                            for (int i11 = 0; i11 < 3; i11++)
                            {
                                x3 = H.Func();
                                sum = sum * 5 + H.Use(x3);
                            }
                            a0 = H.Pass(H.Func());
                        }
                        H.Direct();
                    }
                    catch (Exception)
                    {
                        object x12 = H.Make(20);
                        GC.Collect();
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), x3);
                        throw;
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                }
                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            }
            GC.WaitForPendingFinalizers();
            x2 = H.Make(sum & 63);
            object x13 = H.Pass(H.Make(99));
            H.Direct();
            x1 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(0));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    H.Direct();
                    if (H.Rnd(3) == 0)
                    {
                        object x5 = (H.Rnd(2) == 0 ? H.Make(78) : H.Pass(H.Make(sum & 63)));
                    }
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        C11.Touch();
                        sum = sum * 5 + H.Use2(a0, null);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                        GC.Collect();
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Direct();
                }
                a0 = H.Make(54);
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            if (H.Rnd(2) == 0)
            {
                x1 = H.Make(87);
                break;
            }
            try
            {
                try
                {
                    try
                    {
                        H.Next();
                        try
                        {
                            H.Direct();
                            try
                            {
                                object x6 = H.Make(sum & 63);
                                Pair p7 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? H.Make(20) : H.Pass(H.Make(91)))), a0);
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                object x8 = H.Func();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use(a0);
                            H.Direct();
                        }
                        catch (E2)
                        {
                            object x9 = H.Func();
                            sum = sum * 5 + H.Use2(a0, H.Make(40));
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Sort();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (E1)
                {
                    H.Direct();
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(80)), H.Pass(H.Make(78)));
                }
                C14.Touch();
                C9.Touch();
            }
            catch (InvalidOperationException)
            {
                Pair p10 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            H.Next();
            H.Sort();
            H.Next();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(13));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(x1, H.Make(12));
            H.Next();
            H.Next();
            if (H.Rnd(3) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(a0, H.Make(63));
                return sum;
            }
            else
            {
                object x3 = null;
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x3);
                        try
                        {
                            for (int i4 = 0; i4 < 3; i4++)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                H.Direct();
                            }
                            H.Next();
                        }
                        catch (E1)
                        {
                            object x5 = H.Make(sum & 63);
                            x1 = H.Make(32);
                            sum = sum * 5 + H.Use(x3);
                        }
                        catch (Exception) when (H.Use(x3) != 8)
                        {
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x3);
                        }
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                    }
                    GC.WaitForPendingFinalizers();
                    C14.Touch();
                    GC.WaitForPendingFinalizers();
                }
                else
                {
                    sum = sum * 5 + H.Use(x3);
                }
            }
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F36(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            a0 = H.Pass(H.Make(sum & 63));
            if (H.Rnd(3) == 0)
            {
                object x5 = x3;
                C4.Touch();
                try
                {
                    try
                    {
                        object x6 = Array.Find(H.Pairs, H.Find).Item1;
                        C1.Touch();
                    }
                    catch (InvalidOperationException) when (H.Use(x1) != 49)
                    {
                        x1 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x3);
                    }
                    if (H.Rnd(2) == 0)
                    {
                        H.Act();
                        sum = sum * 5 + H.Use2(x5, H.Make(sum & 63));
                        return sum;
                    }
                    else
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(x1, H.Make(20));
                            C5.Touch();
                        }
                        catch (E2)
                        {
                            object x7 = a0;
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(x3, a0);
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (E2)
                            {
                                C0.Touch();
                                x5 = x2;
                                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                Pair p8 = H.MakePair(H.Make(79), x2);
                                sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Func() : H.Make(52)) : H.Make(97)));
                                throw;
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Next();
                        object x9 = H.Func();
                    }
                    H.Next();
                }
                catch (Exception)
                {
                    x1 = H.Func();
                    sum = sum * 5 + H.Use2(a0, x1);
                }
            }
            object x10 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use2(a0, H.Func());
            sum = sum * 5 + H.Use(x2);
            H.Sort();
            object x11 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(a0);
            H.Next();
            Array.Sort(H.Two, H.Cmp);
            if (H.Rnd(2) == 0)
            {
                object x3 = H.Make(sum & 63);
                object x4 = x3;
                continue;
            }
            else
            {
                sum = sum * 5 + H.Use(x1);
            }
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            sum = sum * 5 + H.Use(x3);
            sum = sum * 5 + H.Use2(x2, H.Make(18));
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use(x3);
            Pair p5 = H.MakePair(H.Func(), a0);
            if (H.Rnd(2) == 0)
            {
                C1.Touch();
                break;
            }
            else
            {
                object x6 = H.Make(0);
                for (int i7 = 0; i7 < 3; i7++)
                {
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        x6 = H.Func();
                        try
                        {
                            GC.Collect();
                            try
                            {
                                H.Next();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(19)), H.Pass(H.Make(34)));
                                object x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                Pair p10 = H.MakePair(H.Make(sum & 63), x2);
                                sum = sum * 5 + H.Use2(x3, H.Make(89));
                            }
                            H.Sort();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            object x11 = H.Make(78);
                            x6 = H.Pass(H.Func());
                            sum = sum * 5 + H.Use(x2);
                        }
                    }
                    x1 = H.Pass(H.Func());
                    for (int i12 = 0; i12 < 3; i12++)
                    {
                        a0 = H.Make(56);
                        H.Next();
                        a0 = H.Pass(H.Func());
                    }
                    if (H.Rnd(2) == 0)
                    {
                        object x13 = x1;
                        return sum;
                    }
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(a0);
                        return sum;
                    }
                    else
                    {
                        sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                    }
                }
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(H.Make(71), H.Make(sum & 63));
            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
            x3 = Array.Find(H.Pairs, H.Find).Item1;
            object x5 = H.Pass(H.Make(50));
            Pair p6 = H.MakePair(x1, x2);
            Array.Sort(H.Two, H.Cmp);
            GC.Collect();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Make(sum & 63);
            try
            {
                a0 = null;
                try
                {
                    Pair p3 = H.MakePair(H.Make(65), x1);
                    H.Direct();
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        object x5 = H.Make(sum & 63);
                        if (H.Rnd(3) == 0)
                        {
                            Pair p6 = H.MakePair(H.Make(sum & 63), x5);
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                object x8 = H.Func();
                                Pair p9 = H.MakePair(x8, x5);
                            }
                        }
                    }
                }
                catch (InvalidOperationException)
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        a0 = H.Func();
                        H.Direct();
                    }
                    catch (Exception)
                    {
                        x1 = H.Func();
                        GC.Collect();
                        sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use(a0);
                }
                x1 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Func());
                C6.Touch();
            }
            catch (InvalidOperationException)
            {
                a0 = H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : Array.Find(H.Pairs, H.Find).Item1));
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(70)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                sum = sum * 5 + H.Use(x1);
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(a0, H.Func());
            }
            Pair p4 = H.MakePair(H.Make(72), a0);
            sum = sum * 5 + H.Use(x1);
            if (H.Rnd(2) == 0)
            {
                C0.Touch();
                continue;
            }
            try
            {
                Pair p5 = H.MakePair(H.Pass(H.Pass(H.Make(57))), x1);
                H.Act();
            }
            catch (E2) when (H.Use(x1) != 16)
            {
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
            }
            GC.Collect();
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
                Pair p3 = H.MakePair(H.Make(sum & 63), a0);
                try
                {
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        p3 = H.MakePair(x1, H.Make(sum & 63));
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                                C12.Touch();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            catch (Exception) when (H.Use(a0) != 53)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x1, a0);
                            }
                            a0 = H.Make(91);
                        }
                    }
                    object x6 = H.Pass(H.Make(sum & 63));
                    GC.Collect();
                }
                finally
                {
                    Array.Sort(H.Two, H.Cmp);
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        object x8 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use2(p3.B, (H.Rnd(2) == 0 ? H.Make(29) : H.Make(sum & 63)));
                        p3 = H.MakePair(x1, H.Func());
                        H.Direct();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                GC.Collect();
                H.Next();
            }
            catch (Exception)
            {
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    H.Next();
                }
                finally
                {
                    a0 = H.Make(31);
                    a0 = a0;
                    sum = sum * 5 + H.Use(x1);
                }
                H.Act();
                sum = sum * 5 + H.Use(x1);
            }
            GC.Collect();
            x1 = H.Make(72);
            object x9 = H.Func();
            x9 = null;
            Pair p10 = H.MakePair(H.Func(), x1);
            Pair p11 = H.MakePair(x9, x1);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Next();
            a0 = H.Pass(H.Pass(H.Make(65)));
            sum = sum * 5 + H.Use(x1);
            try
            {
                H.Next();
            }
            catch (E1) when (H.Use(x1) != 9)
            {
                object x3 = H.Func();
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            H.Next();
            GC.Collect();
            for (int i4 = 0; i4 < 2; i4++)
            {
                object x5 = H.Make(sum & 63);
                if (H.Rnd(2) == 0)
                {
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        H.Direct();
                        object x7 = H.Make(sum & 63);
                    }
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            C11.Touch();
                            sum = sum * 5 + H.Use(x1);
                            C14.Touch();
                        }
                        catch (InvalidOperationException)
                        {
                            a0 = H.Func();
                            sum = sum * 5 + H.Use(x5);
                        }
                        catch (Exception) when (H.Use(a0) != 30)
                        {
                            object x8 = Array.Find(H.Pairs, H.Find).Item1;
                            object x9 = x8;
                            sum = sum * 5 + H.Use2(x1, x5);
                        }
                        H.Direct();
                        H.Direct();
                        GC.Collect();
                    }
                    finally
                    {
                        x5 = H.Pass(H.Pass(H.Make(98)));
                        H.Act();
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                }
            }
            a0 = H.Pass(H.Func());
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(53));
            a0 = H.Make(sum & 63);
            object x5 = a0;
            a0 = Array.Find(H.Pairs, H.Find).Item1;
            try
            {
                GC.Collect();
                Array.Sort(H.Two, H.Cmp);
                GC.Collect();
                H.Next();
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use(x2);
                if (H.Rnd(2) == 0)
                {
                    x5 = H.Make(sum & 63);
                }
                else
                {
                    sum = sum * 5 + H.Use(x2);
                }
                sum = sum * 5 + H.Use(x3);
                throw;
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x1);
                Pair p6 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x3);
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            H.Direct();
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), x1);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(6));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x2 = H.Make(sum & 63);
            for (int i4 = 0; i4 < 2; i4++)
            {
                try
                {
                    Pair p5 = H.MakePair(H.Pass(H.Make(91)), x2);
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        if (H.Rnd(2) == 0)
                        {
                            x1 = x2;
                            x2 = H.Make(sum & 63);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception) when (H.Use(a0) != 12)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x6 = H.Make(sum & 63);
                            }
                            else
                            {
                                x2 = H.Make(sum & 63);
                                x2 = (H.Rnd(2) == 0 ? H.Pass(x2) : H.Pass(H.Make(sum & 63)));
                            }
                            try
                            {
                                H.Act();
                                H.Direct();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(95));
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            H.Act();
                            break;
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                    H.Next();
                }
                finally
                {
                    x1 = H.Make(sum & 63);
                    object x7 = H.Make(62);
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use(a0);
                Array.Sort(H.Two, H.Cmp);
            }
            H.Next();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                a0 = H.Pass(H.Func());
                Pair p4 = H.MakePair(x1, a0);
                sum = sum * 5 + H.Use(a0);
                try
                {
                    Pair p5 = H.MakePair(x1, x1);
                }
                catch (E1)
                {
                    try
                    {
                        try
                        {
                            a0 = H.Make(sum & 63);
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                object x6 = H.Make(sum & 63);
                                H.Next();
                            }
                            finally
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(p4.A);
                        }
                        catch (Exception)
                        {
                            object x7 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        if (H.Rnd(3) == 0)
                        {
                            C14.Touch();
                            H.Act();
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                x1 = x1;
                                p4 = H.MakePair(a0, H.Func());
                                object x9 = H.Func();
                            }
                            return sum;
                        }
                        else
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                C11.Touch();
                                x1 = H.Make(38);
                                GC.WaitForPendingFinalizers();
                            }
                            catch (InvalidOperationException)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), (H.Rnd(2) == 0 ? H.Pass(null) : p4.A));
                            }
                        }
                        object x10 = Array.Find(H.Pairs, H.Find).Item1;
                    }
                    catch (InvalidOperationException)
                    {
                        try
                        {
                            for (int i11 = 0; i11 < 3; i11++)
                            {
                                object x12 = x1;
                                p4 = H.MakePair(x1, H.Func());
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                                object x13 = p4.A;
                            }
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            C13.Touch();
                        }
                        catch (E1) when (H.Use(a0) != 41)
                        {
                            x1 = H.Make(36);
                            C8.Touch();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            object x14 = H.Func();
                            object x15 = a0;
                            sum = sum * 5 + H.Use2(p4.B, null);
                        }
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    catch (Exception) when (H.Use(x1) != 32)
                    {
                        sum = sum * 5 + H.Use(a0);
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Act();
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(p4.A);
                    x1 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(p4.A, x1);
                }
                sum = sum * 5 + H.Use(a0);
            }
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(a0);
            object x16 = H.Make(39);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                for (int i7 = 0; i7 < 3; i7++)
                {
                    Pair p8 = H.MakePair(H.Pass(H.Make(88)), x2);
                    p6 = H.MakePair(a0, H.Func());
                    Pair p9 = H.MakePair(H.Make(sum & 63), x1);
                    try
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Sort();
                                H.Direct();
                            }
                            Array.Sort(H.Two, H.Cmp);
                            object x10 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63));
                            H.Next();
                        }
                        catch (Exception)
                        {
                            p9 = H.MakePair(x2, Array.Find(H.Pairs, H.Find).Item1);
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                H.Next();
                            }
                            catch (Exception)
                            {
                                a0 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(x2);
                            }
                            C11.Touch();
                            sum = sum * 5 + H.Use(x2);
                        }
                        GC.WaitForPendingFinalizers();
                        H.Direct();
                    }
                    catch (E1) when (H.Use(a0) != 31)
                    {
                        a0 = H.Func();
                        p8 = H.MakePair(x1, H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))));
                        sum = sum * 5 + H.Use(x2);
                        throw;
                    }
                    catch (Exception)
                    {
                        object x11 = H.Make(sum & 63);
                        a0 = H.Pass(H.Make(94));
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                }
                sum = sum * 5 + H.Use(x1);
            }
            GC.Collect();
            object x12 = H.Make(sum & 63);
            object x13 = Array.Find(H.Pairs, H.Find).Item1;
            object x14 = H.Func();
            H.Direct();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.Collect();
            try
            {
                object x5 = x1;
                H.Next();
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                sum = sum * 5 + H.Use(a0);
                H.Direct();
                sum = sum * 5 + H.Use(x2);
            }
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(x1);
            C6.Touch();
            try
            {
                sum = sum * 5 + H.Use2(x2, x1);
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            H.Next();
                            x1 = Array.Find(H.Pairs, H.Find).Item1;
                            object x7 = x3;
                        }
                    }
                    object x8 = H.Pass(x1);
                    H.Act();
                }
                catch (E2)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                H.Next();
                sum = sum * 5 + H.Use(x2);
                H.Direct();
            }
            catch (E1)
            {
                for (int i9 = 0; i9 < 3; i9++)
                {
                    try
                    {
                        Pair p10 = H.MakePair(H.Make(sum & 63), x2);
                        x2 = H.Pass(p10.A);
                        Pair p11 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, p10.B);
                    }
                    catch (InvalidOperationException)
                    {
                        object x12 = a0;
                        Pair p13 = H.MakePair(H.Func(), x12);
                        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use2(x3, H.Pass(x1));
                    object x14 = H.Pass(H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x3);
                }
                GC.Collect();
                sum = sum * 5 + H.Use(x3);
            }
            GC.Collect();
            H.Act();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                try
                {
                    H.Next();
                    x2 = H.Func();
                    sum = sum * 5 + H.Use2(H.Make(47), H.Make(70));
                }
                finally
                {
                    object x4 = H.Pass(a0);
                    sum = sum * 5 + H.Use(x4);
                    sum = sum * 5 + H.Use(x1);
                }
                GC.WaitForPendingFinalizers();
                H.Act();
            }
            finally
            {
                try
                {
                    try
                    {
                        try
                        {
                            Pair p5 = H.MakePair(H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)))), x2);
                        }
                        catch (InvalidOperationException) when (H.Use(x1) != 58)
                        {
                            try
                            {
                                C13.Touch();
                                sum = sum * 5 + H.Use(x2);
                                Array.Sort(H.Two, H.Cmp);
                                H.Direct();
                            }
                            catch (E2)
                            {
                                H.Next();
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Next();
                    }
                    finally
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(x1, x1);
                            GC.WaitForPendingFinalizers();
                        }
                        catch (Exception)
                        {
                            x2 = H.Make(sum & 63);
                            object x6 = H.Func();
                            sum = sum * 5 + H.Use2(x2, x2);
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                    H.Direct();
                }
                catch (E1)
                {
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        try
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                GC.WaitForPendingFinalizers();
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Act();
                        }
                        catch (InvalidOperationException)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            object x9 = H.Make(27);
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(95) : H.Make(sum & 63)), H.Pass((H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63))));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        x1 = H.Make(13);
                        sum = sum * 5 + H.Use2(a0, H.Make(44));
                    }
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception) when (H.Use(x2) != 60)
                {
                    Pair p10 = H.MakePair(H.Make(sum & 63), a0);
                    sum = sum * 5 + H.Use(x2);
                }
                H.Direct();
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x1);
            object x11 = H.Make(57);
            sum = sum * 5 + H.Use(x11);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                sum = sum * 5 + H.Use2(a0, H.Make(71));
                H.Sort();
            }
            catch (Exception)
            {
                if (H.Rnd(2) == 0)
                {
                    Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                    sum = sum * 5 + H.Use(x2);
                    if (H.Rnd(2) == 0)
                    {
                        C12.Touch();
                        try
                        {
                            sum = sum * 5 + H.Use2(p5.A, H.Pass(H.Make(90)));
                            x1 = x2;
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                object x7 = a0;
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x2, H.Pass(x1));
                                object x9 = H.Make(sum & 63);
                                object x10 = H.Pass(x8);
                            }
                            GC.Collect();
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(x3);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        C5.Touch();
                        sum = sum * 5 + H.Use(x1);
                        break;
                    }
                }
                object x11 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(12));
                sum = sum * 5 + H.Use(a0);
            }
            C13.Touch();
            object x12 = H.Pass(a0);
            Array.Sort(H.Two, H.Cmp);
            x3 = H.Make(36);
            sum = sum * 5 + H.Use2(x12, x3);
        }
        sum = sum * 5 + H.Use2(a0, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(a0);
            try
            {
                try
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            object x4 = H.Make(54);
                            sum = sum * 5 + H.Use2(x4, H.Make(17));
                            try
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 49)
                            {
                                x2 = H.Func();
                                object x5 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                object x6 = x1;
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        try
                        {
                            H.Act();
                            sum = sum * 5 + H.Use(x2);
                            H.Next();
                        }
                        catch (E1)
                        {
                            x1 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(30)), H.Func());
                        }
                        H.Sort();
                        x1 = H.Make(84);
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            x2 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                        }
                        catch (InvalidOperationException)
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                sum = sum * 5 + H.Use2(H.Make(60), Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                                H.Direct();
                                x2 = H.Make(2);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            object x8 = H.Func();
                            x8 = H.Make(10);
                            sum = sum * 5 + H.Use2(null, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(74)));
                    }
                    GC.Collect();
                    object x9 = Array.Find(H.Pairs, H.Find).Item1;
                    object x10 = Array.Find(H.Pairs, H.Find).Item1;
                }
                finally
                {
                    H.Next();
                    object x11 = H.Make(16);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                }
                GC.WaitForPendingFinalizers();
            }
            catch (InvalidOperationException)
            {
                Pair p12 = H.MakePair(H.Make(sum & 63), x2);
                sum = sum * 5 + H.Use2(x2, a0);
                throw;
            }
            H.Direct();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(52));
            sum = sum * 5 + H.Use(a0);
            Array.Sort(H.Two, H.Cmp);
            H.Next();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            Pair p4 = H.MakePair(H.Make(16), x1);
            a0 = Array.Find(H.Pairs, H.Find).Item1;
            if (H.Rnd(3) == 0)
            {
                H.Next();
                object x5 = x2;
            }
            try
            {
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        object x6 = H.Make(17);
                        H.Next();
                    }
                    finally
                    {
                        object x7 = H.Pass(a0);
                        sum = sum * 5 + H.Use(x2);
                    }
                    C4.Touch();
                    a0 = Array.Find(H.Pairs, H.Find).Item1;
                }
                H.Sort();
                p4 = H.MakePair(x2, (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)));
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(22));
            }
        }
        sum = sum * 5 + H.Use2(x1, x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(sum & 63);
            try
            {
                object x6 = H.Make(sum & 63);
                try
                {
                    x3 = H.Make(95);
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                            H.Next();
                        }
                        finally
                        {
                            x3 = H.Pass(H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x5);
                        }
                        H.Act();
                        continue;
                    }
                    sum = sum * 5 + H.Use2(a0, x6);
                }
                finally
                {
                    try
                    {
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        try
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                object x8 = H.Make(2);
                                x6 = a0;
                            }
                            sum = sum * 5 + H.Use(x3);
                            H.Next();
                        }
                        catch (E2)
                        {
                            Pair p9 = H.MakePair(H.Make(sum & 63), x2);
                            try
                            {
                                x2 = H.Make(sum & 63);
                                C11.Touch();
                            }
                            finally
                            {
                                x2 = H.Func();
                                object x10 = H.Make(55);
                                sum = sum * 5 + H.Use(x3);
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1)), Array.Find(H.Pairs, H.Find).Item1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use(a0);
                }
            }
            catch (E2)
            {
                object x11 = H.Make(sum & 63);
                object x12 = H.Make(70);
                sum = sum * 5 + H.Use(x2);
            }
            C14.Touch();
            Pair p13 = H.MakePair(H.Make(89), x3);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(31)));
            x5 = null;
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.Collect();
            try
            {
                try
                {
                    x2 = H.Make(5);
                    H.Sort();
                }
                finally
                {
                    GC.WaitForPendingFinalizers();
                    try
                    {
                        try
                        {
                            H.Direct();
                            H.Sort();
                            C2.Touch();
                        }
                        catch (E2)
                        {
                            object x5 = H.Make(45);
                            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        H.Direct();
                        H.Direct();
                    }
                    catch (Exception)
                    {
                        try
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                x2 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(x2);
                            }
                            object x7 = H.Make(sum & 63);
                            H.Next();
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            H.Act();
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x3);
                }
                H.Sort();
                object x8 = Array.Find(H.Pairs, H.Find).Item1;
            }
            catch (InvalidOperationException)
            {
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            catch (Exception)
            {
                a0 = H.Make(sum & 63);
                Pair p9 = H.MakePair(H.Func(), x1);
                sum = sum * 5 + H.Use2(a0, x2);
            }
            H.Direct();
            object x10 = H.Make(sum & 63);
            H.Direct();
            H.Direct();
            Pair p11 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : x10), x1);
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = (H.Rnd(2) == 0 ? H.Pass(x1) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63))));
            if (H.Rnd(2) == 0)
            {
                try
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(null));
                    x1 = H.Make(sum & 63);
                    C0.Touch();
                }
                catch (E2)
                {
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    object x5 = H.Func();
                    object x6 = x4;
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            else
            {
                H.Sort();
            }
            if (H.Rnd(3) == 0)
            {
                for (int i7 = 0; i7 < 2; i7++)
                {
                    H.Direct();
                    Array.Sort(H.Two, H.Cmp);
                }
            }
            else
            {
                object x8 = H.Make(sum & 63);
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(x1);
                    break;
                }
            }
            if (H.Rnd(3) == 0)
            {
                for (int i9 = 0; i9 < 3; i9++)
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(x1, x1);
                    }
                    catch (E1)
                    {
                        try
                        {
                            for (int i10 = 0; i10 < 2; i10++)
                            {
                                H.Sort();
                                x4 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                            }
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(x4, H.Func());
                        }
                        catch (Exception)
                        {
                            H.Act();
                            sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(86)));
                            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        }
                        GC.Collect();
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x4, H.Make(9));
                    }
                    catch (Exception)
                    {
                        x4 = H.Func();
                        a0 = H.Make(26);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                    x2 = H.Func();
                    Array.Sort(H.Two, H.Cmp);
                    x2 = Array.Find(H.Pairs, H.Find).Item1;
                    H.Next();
                }
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Func());
            }
            else
            {
                sum = sum * 5 + H.Use(a0);
                Pair p11 = H.MakePair(H.Make(40), x1);
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            Pair p4 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? H.Func() : Array.Find(H.Pairs, H.Find).Item1)), x1);
            H.Next();
            if (H.Rnd(3) == 0)
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    a0 = H.Pass(H.Pass(H.Pass(H.Make(sum & 63))));
                    object x6 = p4.B;
                    H.Act();
                    sum = sum * 5 + H.Use(a0);
                }
                try
                {
                    Pair p7 = H.MakePair(H.Make(1), x2);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    try
                    {
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            object x9 = H.Make(sum & 63);
                            for (int i10 = 0; i10 < 3; i10++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                C3.Touch();
                                a0 = H.Make(17);
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Sort();
                            }
                            finally
                            {
                                object x11 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Pass(H.Make(74)) : H.Func()));
                                Pair p12 = H.MakePair(H.Make(97), x11);
                                sum = sum * 5 + H.Use2(null, H.Make(sum & 63));
                            }
                            H.Sort();
                            try
                            {
                                x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x2);
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                object x13 = H.Func();
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(p4.A);
                            }
                            C8.Touch();
                        }
                        a0 = H.Make(64);
                        H.Direct();
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Func());
                        object x14 = null;
                        sum = sum * 5 + H.Use(x2);
                        throw;
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(a0, H.Make(63));
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                    throw;
                }
                GC.WaitForPendingFinalizers();
                object x15 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? null : H.Make(55)) : x2);
            }
            else
            {
                object x16 = H.Make(34);
            }
            H.Act();
            Pair p17 = H.MakePair(H.Make(sum & 63), a0);
            object x18 = H.Make(4);
            H.Direct();
        }
        sum = sum * 5 + H.Use2(x2, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(a0);
                    return sum;
                }
            }
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(x1);
                try
                {
                    try
                    {
                        H.Direct();
                        H.Direct();
                    }
                    catch (E1)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                H.Next();
                                x1 = H.Make(sum & 63);
                                H.Act();
                            }
                            catch (Exception)
                            {
                                x1 = H.Make(sum & 63);
                                object x4 = H.Func();
                                sum = sum * 5 + H.Use(x2);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                H.Direct();
                            }
                            catch (E2)
                            {
                                object x5 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? x2 : H.Pass(H.Pass(H.Make(sum & 63)))));
                                sum = sum * 5 + H.Use2(x1, H.Make(29));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                        }
                        x1 = H.Func();
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    catch (Exception)
                    {
                        object x6 = H.Func();
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use(x1);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    x2 = x1;
                    sum = sum * 5 + H.Use2(x2, a0);
                }
                H.Next();
                break;
            }
            else
            {
                C10.Touch();
                a0 = Array.Find(H.Pairs, H.Find).Item1;
            }
            GC.WaitForPendingFinalizers();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : a0), H.Make(12));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    H.Direct();
                    try
                    {
                        a0 = H.Make(50);
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                                a0 = x1;
                                continue;
                            }
                            break;
                        }
                        else
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(3)))));
                                H.Act();
                                break;
                            }
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        H.Act();
                        sum = sum * 5 + H.Use2(a0, x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                x1 = x1;
                                object x4 = H.Func();
                                H.Act();
                            }
                            finally
                            {
                                GC.WaitForPendingFinalizers();
                                H.Direct();
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            object x5 = H.Make(sum & 63);
                        }
                        Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            H.Direct();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        continue;
                    }
                    else
                    {
                        C8.Touch();
                    }
                }
                catch (Exception)
                {
                    H.Next();
                    H.Direct();
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                H.Direct();
                try
                {
                    GC.WaitForPendingFinalizers();
                    try
                    {
                        C2.Touch();
                        GC.Collect();
                        C12.Touch();
                        H.Next();
                    }
                    finally
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException) when (H.Use(x1) != 8)
                {
                    object x8 = H.Pass(H.Make(sum & 63));
                    object x9 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                }
            }
            object x10 = H.Make(5);
            H.Act();
            object x11 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                try
                {
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        H.Act();
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use(x3);
                        }
                        else
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                x2 = H.Make(29);
                                object x7 = H.Make(78);
                                GC.Collect();
                            }
                            catch (InvalidOperationException)
                            {
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x3);
                            }
                        }
                        Pair p8 = H.MakePair(H.Make(14), a0);
                        H.Sort();
                    }
                    H.Next();
                }
                catch (E1) when (H.Use(x1) != 36)
                {
                    try
                    {
                        for (int i9 = 0; i9 < 3; i9++)
                        {
                            H.Next();
                            H.Next();
                            H.Next();
                        }
                        a0 = a0;
                    }
                    catch (InvalidOperationException) when (H.Use(x2) != 13)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(45));
                        object x10 = x1;
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception) when (H.Use(x3) != 47)
                    {
                        GC.Collect();
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Func() : H.Make(25)));
                    }
                    sum = sum * 5 + H.Use(x2);
                }
                C9.Touch();
                H.Sort();
            }
            a0 = H.Make(40);
            H.Next();
            object x11 = H.Func();
            sum = sum * 5 + H.Use(x1);
            H.Next();
            sum = sum * 5 + H.Use2(x11, H.Pass(H.Pass(H.Make(26))));
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Make(59)), H.Make(sum & 63));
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
