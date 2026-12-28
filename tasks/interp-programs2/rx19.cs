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
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                H.Next();
                H.Sort();
            }
            catch (E1)
            {
                H.Direct();
                sum = sum * 5 + H.Use(x3);
            }
            try
            {
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        sum = sum * 5 + H.Use(a0);
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            x3 = H.Func();
                            Array.Sort(H.Two, H.Cmp);
                            H.Next();
                            H.Next();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(x2);
                            try
                            {
                                Pair p7 = H.MakePair(H.Pass(a0), x2);
                                sum = sum * 5 + H.Use2(p7.B, a0);
                                GC.Collect();
                            }
                            catch (E1) when (H.Use(x3) != 55)
                            {
                                x3 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(49));
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x1);
                            }
                            catch (Exception)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x3);
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Act();
                    }
                    x3 = H.Func();
                    GC.WaitForPendingFinalizers();
                }
                sum = sum * 5 + H.Use(a0);
            }
            x3 = H.Pass(H.Pass(H.Make(23)));
            H.Direct();
            GC.Collect();
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
            for (int i5 = 0; i5 < 2; i5++)
            {
                H.Next();
                if (H.Rnd(3) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                    break;
                }
                else
                {
                    x3 = H.Make(88);
                    sum = sum * 5 + H.Use(a0);
                }
            }
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use2(H.Make(57), H.Make(sum & 63));
            }
            sum = sum * 5 + H.Use(x3);
            object x6 = H.Make(sum & 63);
            if (H.Rnd(2) == 0)
            {
                for (int i7 = 0; i7 < 3; i7++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        H.Act();
                    }
                    GC.Collect();
                    try
                    {
                        try
                        {
                            Pair p8 = H.MakePair(H.Make(66), x3);
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(x6, null);
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Next();
                    }
                    catch (E1) when (H.Use(x3) != 46)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), null);
                        sum = sum * 5 + H.Use(x3);
                        sum = sum * 5 + H.Use(x3);
                        throw;
                    }
                }
            }
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Pass(a0);
            x3 = H.Make(sum & 63);
            for (int i4 = 0; i4 < 2; i4++)
            {
                x3 = x1;
                Pair p5 = H.MakePair(H.Make(76), a0);
                sum = sum * 5 + H.Use(a0);
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        H.Next();
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? H.Pass(H.Make(99)) : (H.Rnd(2) == 0 ? H.Make(73) : H.Make(16))));
                                object x6 = H.Pass(H.Make(sum & 63));
                                return sum;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63)));
                            }
                        }
                        finally
                        {
                            C4.Touch();
                            sum = sum * 5 + H.Use(x3);
                        }
                        H.Act();
                    }
                    else
                    {
                        H.Next();
                    }
                    GC.Collect();
                }
                finally
                {
                    Array.Sort(H.Two, H.Cmp);
                    H.Sort();
                    sum = sum * 5 + H.Use2(x1, a0);
                }
                H.Sort();
            }
            Pair p7 = H.MakePair(H.Make(25), x1);
        }
        sum = sum * 5 + H.Use2(H.Make(48), H.Make(41));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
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
                    GC.Collect();
                }
                catch (InvalidOperationException)
                {
                    try
                    {
                        try
                        {
                            x1 = H.Func();
                            try
                            {
                                GC.Collect();
                                H.Direct();
                                x2 = H.Make(sum & 63);
                                C14.Touch();
                            }
                            catch (E2) when (H.Use(x3) != 49)
                            {
                                x2 = x2;
                                sum = sum * 5 + H.Use(a0);
                            }
                            C12.Touch();
                        }
                        finally
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x3);
                                H.Act();
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(x2);
                        }
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x7 = H.Make(sum & 63);
                                x2 = H.Func();
                                object x8 = H.Func();
                                continue;
                            }
                            H.Direct();
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                sum = sum * 5 + H.Use2(a0, x1);
                                H.Sort();
                                H.Sort();
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                            }
                            Pair p10 = H.MakePair(H.Make(68), x2);
                            try
                            {
                                x1 = H.Make(sum & 63);
                            }
                            finally
                            {
                                p10 = H.MakePair(x1, H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use(x2);
                            }
                        }
                        H.Act();
                    }
                    finally
                    {
                        object x11 = Array.Find(H.Pairs, H.Find).Item1;
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x3);
                }
                catch (Exception) when (H.Use(a0) != 25)
                {
                    sum = sum * 5 + H.Use2(H.Make(13), H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(40));
                    throw;
                }
                H.Act();
                a0 = x2;
            }
            sum = sum * 5 + H.Use(x2);
            object x12 = H.Func();
            GC.Collect();
            x3 = H.Pass(H.Make(sum & 63));
            x12 = H.Make(39);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            C11.Touch();
            a0 = H.Pass(H.Pass(H.Make(sum & 63)));
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                C2.Touch();
            }
            else
            {
                try
                {
                    sum = sum * 5 + H.Use(x2);
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        }
                        else
                        {
                            try
                            {
                                object x5 = H.Pass(H.Make(68));
                            }
                            catch (Exception)
                            {
                                object x6 = H.Make(83);
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
                                throw;
                            }
                            H.Sort();
                            Pair p7 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                        }
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            try
                            {
                                object x9 = x2;
                                Array.Sort(H.Two, H.Cmp);
                                GC.WaitForPendingFinalizers();
                            }
                            catch (E2)
                            {
                                Pair p10 = H.MakePair(H.Pass(H.Make(sum & 63)), x2);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(68)));
                                sum = sum * 5 + H.Use(x1);
                            }
                            C3.Touch();
                            x1 = H.Make(sum & 63);
                            try
                            {
                                object x11 = H.Pass(H.Func());
                                Pair p12 = H.MakePair(H.Func(), x11);
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(67) : H.Make(sum & 63)), H.Make(sum & 63));
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(x2);
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            catch (Exception) when (H.Use(a0) != 20)
                            {
                                a0 = H.Make(sum & 63);
                                H.Act();
                                sum = sum * 5 + H.Use2(H.Make(83), x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(x1));
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(x2);
                    object x13 = a0;
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception) when (H.Use(a0) != 58)
                {
                    H.Sort();
                    sum = sum * 5 + H.Use2(x2, H.Make(29));
                }
                sum = sum * 5 + H.Use2(a0, x2);
            }
            x2 = H.Make(72);
            C9.Touch();
            Pair p14 = H.MakePair(H.Make(sum & 63), a0);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(2)), H.Make(60));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
            }
            else
            {
                object x4 = null;
                Array.Sort(H.Two, H.Cmp);
            }
            try
            {
                H.Direct();
                for (int i5 = 0; i5 < 2; i5++)
                {
                    H.Act();
                    H.Sort();
                }
                GC.Collect();
            }
            catch (InvalidOperationException) when (H.Use(a0) != 26)
            {
                if (H.Rnd(2) == 0)
                {
                    x2 = H.Pass(null);
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        Pair p7 = H.MakePair(H.Make(sum & 63), x2);
                        H.Act();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    continue;
                }
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(25));
            }
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(H.Make(85), H.Make(73));
            object x8 = H.Make(sum & 63);
            object x9 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(x2, H.Make(60));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Make(11)));
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        x2 = Array.Find(H.Pairs, H.Find).Item1;
                        Pair p4 = H.MakePair(null, x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Sort();
                    continue;
                }
                H.Next();
            }
            catch (Exception)
            {
                try
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(a0, a0);
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            sum = sum * 5 + H.Use(a0);
                            if (H.Rnd(2) == 0)
                            {
                                object x7 = a0;
                                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                            }
                        }
                        try
                        {
                            a0 = H.Pass(null);
                            Array.Sort(H.Two, H.Cmp);
                            H.Act();
                        }
                        finally
                        {
                            x2 = H.Make(81);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                    }
                    C11.Touch();
                    GC.Collect();
                }
                finally
                {
                    Array.Sort(H.Two, H.Cmp);
                    H.Direct();
                    sum = sum * 5 + H.Use2(x2, H.Func());
                }
                sum = sum * 5 + H.Use(x1);
            }
            GC.WaitForPendingFinalizers();
            GC.Collect();
            object x9 = x2;
            H.Sort();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                try
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            GC.Collect();
                            object x6 = null;
                        }
                        Array.Sort(H.Two, H.Cmp);
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            try
                            {
                                x1 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                x2 = a0;
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                object x8 = x1;
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(53) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(3)))), H.Make(sum & 63));
                            }
                            try
                            {
                                x1 = a0;
                                sum = sum * 5 + H.Use(x1);
                                GC.Collect();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(x3, x3);
                                H.Act();
                                sum = sum * 5 + H.Use(x2);
                            }
                            try
                            {
                                GC.Collect();
                            }
                            finally
                            {
                                Pair p9 = H.MakePair(H.Make(44), x2);
                                sum = sum * 5 + H.Use2(x3, H.Make(48));
                            }
                            GC.WaitForPendingFinalizers();
                            C0.Touch();
                        }
                        object x10 = x1;
                        if (H.Rnd(2) == 0)
                        {
                            for (int i11 = 0; i11 < 3; i11++)
                            {
                                H.Next();
                                H.Next();
                                object x12 = a0;
                                Pair p13 = H.MakePair(H.Make(58), a0);
                                p13 = H.MakePair(x12, H.Func());
                            }
                            object x14 = (H.Rnd(2) == 0 ? H.Pass(x1) : x3);
                            sum = sum * 5 + H.Use(x10);
                            break;
                        }
                    }
                    C3.Touch();
                    H.Next();
                }
                catch (Exception)
                {
                    object x15 = H.Make(62);
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(10)), H.Pass(null));
                    sum = sum * 5 + H.Use(x2);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            x3 = (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63));
            x2 = H.Make(50);
            sum = sum * 5 + H.Use(x3);
            H.Next();
            GC.Collect();
            object x16 = (H.Rnd(2) == 0 ? H.Pass(Array.Find(H.Pairs, H.Find).Item1) : H.Make(69));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Pair p4 = H.MakePair(H.Make(sum & 63), a0);
            GC.WaitForPendingFinalizers();
            if (H.Rnd(2) == 0)
            {
                try
                {
                    try
                    {
                        H.Direct();
                        H.Next();
                    }
                    catch (E1)
                    {
                        object x5 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(a0, x2);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Pass(H.Make(92)));
                        try
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                Pair p7 = H.MakePair(H.Func(), x2);
                                object x8 = H.Make(sum & 63);
                                object x9 = H.Pass(H.Make(sum & 63));
                                H.Act();
                                object x10 = Array.Find(H.Pairs, H.Find).Item1;
                            }
                            H.Direct();
                            object x11 = H.Make(56);
                            GC.Collect();
                        }
                        catch (E1)
                        {
                            try
                            {
                                C9.Touch();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            catch (Exception)
                            {
                                object x12 = H.Make(26);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x2);
                            }
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                        }
                        GC.Collect();
                        sum = sum * 5 + H.Use(x1);
                    }
                    C3.Touch();
                    for (int i13 = 0; i13 < 2; i13++)
                    {
                        x2 = x1;
                        Pair p14 = H.MakePair(H.Pass(H.Pass(H.Make(sum & 63))), x2);
                        object x15 = Array.Find(H.Pairs, H.Find).Item1;
                        H.Direct();
                        H.Act();
                    }
                    Pair p16 = H.MakePair(H.Make(18), x1);
                }
                catch (E2)
                {
                    H.Direct();
                    sum = sum * 5 + H.Use2(x2, H.Make(63));
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception) when (H.Use(p4.B) != 30)
                {
                    Pair p17 = H.MakePair(H.Make(86), a0);
                    sum = sum * 5 + H.Use(x2);
                }
                H.Next();
            }
            else
            {
                GC.Collect();
                object x18 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
            }
            a0 = H.Make(85);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(a0);
            object x3 = H.Func();
            try
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(15));
            }
            catch (InvalidOperationException)
            {
                object x4 = H.Make(29);
                sum = sum * 5 + H.Use2(a0, null);
            }
            H.Direct();
            try
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        H.Sort();
                        sum = sum * 5 + H.Use(x3);
                        try
                        {
                            H.Direct();
                            C7.Touch();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x3);
                                Pair p7 = H.MakePair(H.Make(88), x1);
                                x3 = H.Make(13);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 37)
                            {
                                object x8 = x1;
                                sum = sum * 5 + H.Use2(a0, H.Make(44));
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                a0 = H.Make(57);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                        x3 = H.Make(sum & 63);
                    }
                }
                object x9 = H.Make(sum & 63);
                H.Next();
            }
            catch (InvalidOperationException)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                x3 = H.Make(sum & 63);
                x1 = x3;
                sum = sum * 5 + H.Use(x3);
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            x3 = H.Make(sum & 63);
            try
            {
                object x5 = null;
                sum = sum * 5 + H.Use2(H.Func(), H.Func());
            }
            catch (E1)
            {
                H.Act();
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63))), x3);
            }
            catch (Exception)
            {
                object x6 = H.Make(21);
                sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? a0 : x2));
            }
            H.Next();
            try
            {
                x2 = H.Func();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                try
                {
                    try
                    {
                        object x7 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x1, x7);
                    }
                    catch (InvalidOperationException) when (H.Use(x1) != 39)
                    {
                        try
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                Pair p9 = H.MakePair(a0, x1);
                                object x10 = H.Pass(H.Make(38));
                                sum = sum * 5 + H.Use2(x3, H.Pass(H.Make(sum & 63)));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            for (int i11 = 0; i11 < 3; i11++)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                                x1 = H.Pass(x2);
                                Pair p12 = H.MakePair(H.Make(sum & 63), x2);
                                H.Sort();
                            }
                            H.Next();
                        }
                        catch (E2) when (H.Use(x3) != 39)
                        {
                            object x13 = H.Pass(H.Pass(H.Pass(H.Make(sum & 63))));
                            H.Direct();
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception) when (H.Use(x1) != 17)
                        {
                            x1 = H.Make(35);
                            sum = sum * 5 + H.Use(x2);
                        }
                        GC.WaitForPendingFinalizers();
                        for (int i14 = 0; i14 < 3; i14++)
                        {
                            object x15 = (H.Rnd(2) == 0 ? H.Make(51) : H.Make(sum & 63));
                            Array.Sort(H.Two, H.Cmp);
                            a0 = H.Pass(H.Make(sum & 63));
                            H.Sort();
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        x2 = H.Make(sum & 63);
                        C12.Touch();
                        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Act();
                }
                catch (Exception)
                {
                    Pair p16 = H.MakePair(H.Make(sum & 63), x1);
                    Pair p17 = H.MakePair(H.Make(sum & 63), p16.B);
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(84)));
            }
            Array.Sort(H.Two, H.Cmp);
            object x18 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            for (int i4 = 0; i4 < 2; i4++)
            {
                x2 = H.Make(53);
                for (int i5 = 0; i5 < 3; i5++)
                {
                    if (H.Rnd(3) == 0)
                    {
                        x2 = H.Make(sum & 63);
                    }
                    else
                    {
                        if (H.Rnd(2) == 0)
                        {
                            Pair p6 = H.MakePair(x2, x1);
                        }
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                C7.Touch();
                try
                {
                    Pair p7 = H.MakePair(H.Make(44), x1);
                    H.Act();
                }
                catch (E1) when (H.Use(x1) != 22)
                {
                    x2 = H.Pass(H.Make(86));
                    sum = sum * 5 + H.Use(a0);
                }
                C12.Touch();
            }
            H.Next();
            a0 = H.Make(sum & 63);
            try
            {
                if (H.Rnd(3) == 0)
                {
                    x1 = a0;
                    break;
                }
                C14.Touch();
            }
            catch (E2)
            {
                object x8 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x2);
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(a0);
            object x3 = a0;
            try
            {
                object x4 = H.Make(21);
                C5.Touch();
                sum = sum * 5 + H.Use(x3);
            }
            catch (E1)
            {
                object x5 = H.Func();
                object x6 = x5;
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            H.Direct();
            if (H.Rnd(2) == 0)
            {
                object x7 = H.Pass(H.Make(55));
                sum = sum * 5 + H.Use2(H.Make(84), null);
            }
            else
            {
                for (int i8 = 0; i8 < 3; i8++)
                {
                    for (int i9 = 0; i9 < 3; i9++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            Pair p10 = H.MakePair(H.Make(39), x1);
                        }
                        try
                        {
                            object x11 = H.Make(sum & 63);
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(x1));
                            }
                            catch (Exception)
                            {
                                x11 = H.Make(77);
                                sum = sum * 5 + H.Use(x3);
                            }
                            H.Act();
                            H.Direct();
                        }
                        catch (E2)
                        {
                            C9.Touch();
                            try
                            {
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                GC.Collect();
                                sum = sum * 5 + H.Use(x3);
                                H.Act();
                            }
                            finally
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                        }
                        H.Next();
                        Pair p12 = H.MakePair(H.Make(sum & 63), a0);
                        x3 = H.Make(sum & 63);
                        Pair p13 = H.MakePair(H.Make(88), a0);
                    }
                    GC.WaitForPendingFinalizers();
                }
            }
            object x14 = H.Pass(x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        try
                        {
                            try
                            {
                                object x5 = a0;
                                C7.Touch();
                            }
                            catch (InvalidOperationException)
                            {
                                a0 = H.Func();
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x6 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                        }
                        finally
                        {
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(x1, x1);
                                H.Next();
                            }
                            catch (E2)
                            {
                                a0 = H.Func();
                                C0.Touch();
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            H.Next();
                            object x7 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        C3.Touch();
                        sum = sum * 5 + H.Use(a0);
                        x1 = a0;
                        sum = sum * 5 + H.Use(x1);
                        H.Sort();
                    }
                    H.Act();
                }
            }
            catch (E1)
            {
                a0 = H.Make(97);
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(a0, H.Func());
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(x1, H.Make(87));
                sum = sum * 5 + H.Use(a0);
            }
            H.Sort();
            a0 = H.Make(sum & 63);
            H.Direct();
            object x8 = H.Make(17);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                Pair p4 = H.MakePair(H.Make(sum & 63), x2);
            }
            catch (InvalidOperationException)
            {
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x1);
                try
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        try
                        {
                            object x6 = H.Pass(H.Pass(H.Make(sum & 63)));
                            object x7 = H.Make(89);
                        }
                        catch (E2) when (H.Use(a0) != 56)
                        {
                            object x8 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(H.Make(71), H.Make(35));
                        }
                        catch (Exception)
                        {
                            try
                            {
                                a0 = H.Make(sum & 63);
                                H.Next();
                            }
                            catch (Exception)
                            {
                                Pair p9 = H.MakePair(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use(a0);
                        x1 = H.Make(36);
                        for (int i10 = 0; i10 < 2; i10++)
                        {
                            sum = sum * 5 + H.Use(x1);
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                            }
                            object x11 = H.Make(96);
                        }
                        try
                        {
                            sum = sum * 5 + H.Use2(x2, x1);
                            try
                            {
                                H.Next();
                                H.Next();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(a0, H.Func());
                            }
                            try
                            {
                                GC.Collect();
                                Pair p12 = H.MakePair(H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))), x1);
                                H.Next();
                                H.Direct();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            H.Act();
                            H.Act();
                        }
                        catch (E2)
                        {
                            C4.Touch();
                            H.Act();
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception) when (H.Use(x2) != 50)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Act();
                    }
                    C6.Touch();
                }
                finally
                {
                    x2 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
                sum = sum * 5 + H.Use2(H.Pass(H.Make(10)), H.Func());
            }
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Make(sum & 63);
            object x13 = H.Make(9);
            H.Next();
            object x14 = H.Make(7);
            a0 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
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
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x1);
                    break;
                }
                sum = sum * 5 + H.Use(a0);
                if (H.Rnd(3) == 0)
                {
                    Pair p4 = H.MakePair(H.Make(98), a0);
                    a0 = H.Func();
                }
            }
            for (int i5 = 0; i5 < 3; i5++)
            {
                H.Act();
                sum = sum * 5 + H.Use(a0);
            }
            Pair p6 = H.MakePair(H.Make(43), a0);
            if (H.Rnd(2) == 0)
            {
                x1 = H.Pass(H.Make(16));
                sum = sum * 5 + H.Use2(a0, H.Make(49));
                continue;
            }
            else
            {
                H.Direct();
            }
            Pair p7 = H.MakePair(H.Make(sum & 63), a0);
            object x8 = H.Func();
            sum = sum * 5 + H.Use2(x8, H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                sum = sum * 5 + H.Use2(H.Make(29), H.Make(sum & 63));
                H.Sort();
                sum = sum * 5 + H.Use(x1);
                H.Act();
            }
            catch (InvalidOperationException)
            {
                Pair p3 = H.MakePair(H.Func(), a0);
                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                sum = sum * 5 + H.Use2(a0, H.Make(67));
                throw;
            }
            Array.Sort(H.Two, H.Cmp);
            for (int i4 = 0; i4 < 3; i4++)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    H.Direct();
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                C7.Touch();
                                sum = sum * 5 + H.Use(x1);
                            }
                            sum = sum * 5 + H.Use(x1);
                            H.Act();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(H.Make(15))));
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Sort();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException) when (H.Use(a0) != 26)
                    {
                        sum = sum * 5 + H.Use(x1);
                        H.Direct();
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                object x6 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(6))) : H.Make(10));
                object x7 = H.Func();
            }
            H.Next();
            object x8 = H.Make(sum & 63);
            H.Act();
        }
        sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63))), H.Make(93));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
            H.Act();
            H.Act();
            object x4 = Array.Find(H.Pairs, H.Find).Item1;
            if (H.Rnd(2) == 0)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    object x6 = H.Pass(H.Func());
                    object x7 = H.Func();
                    object x8 = H.Make(sum & 63);
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            object x9 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x9);
                            C11.Touch();
                        }
                        catch (InvalidOperationException)
                        {
                            x4 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(x1, H.Make(57));
                        }
                        catch (Exception) when (H.Use(a0) != 37)
                        {
                            try
                            {
                                x7 = H.Make(66);
                                Pair p10 = H.MakePair(H.Make(sum & 63), x2);
                                x8 = H.Make(sum & 63);
                                H.Direct();
                            }
                            finally
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x4);
                                sum = sum * 5 + H.Use(x6);
                            }
                            C7.Touch();
                            sum = sum * 5 + H.Use(x4);
                            sum = sum * 5 + H.Use(x8);
                        }
                        H.Direct();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use2(x7, H.Pass(H.Make(22)));
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, Array.Find(H.Pairs, H.Find).Item1);
                    }
                    H.Direct();
                }
            }
            else
            {
                for (int i11 = 0; i11 < 2; i11++)
                {
                    for (int i12 = 0; i12 < 2; i12++)
                    {
                        sum = sum * 5 + H.Use(x2);
                        Array.Sort(H.Two, H.Cmp);
                        x2 = H.Func();
                        Pair p13 = H.MakePair(H.Func(), a0);
                    }
                    sum = sum * 5 + H.Use(x4);
                    sum = sum * 5 + H.Use2(x1, H.Make(14));
                    sum = sum * 5 + H.Use2(x4, Array.Find(H.Pairs, H.Find).Item1);
                }
            }
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(3) == 0)
            {
                x2 = Array.Find(H.Pairs, H.Find).Item1;
                Array.Sort(H.Two, H.Cmp);
            }
            else
            {
                object x4 = H.Make(41);
            }
            try
            {
                try
                {
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                    object x5 = H.Func();
                }
                catch (E1)
                {
                    a0 = (H.Rnd(2) == 0 ? H.Make(90) : null);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(a0, x1);
                    sum = sum * 5 + H.Use(x1);
                }
                C9.Touch();
            }
            catch (Exception)
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    H.Sort();
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        H.Direct();
                        try
                        {
                            object x8 = H.Pass(x2);
                        }
                        finally
                        {
                            try
                            {
                                x2 = H.Make(12);
                                object x9 = a0;
                                GC.Collect();
                            }
                            catch (InvalidOperationException) when (H.Use(x2) != 13)
                            {
                                sum = sum * 5 + H.Use2(H.Make(93), H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x2);
                                H.Direct();
                                sum = sum * 5 + H.Use(x1);
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Act();
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                            H.Act();
                        }
                        catch (E2) when (H.Use(x2) != 14)
                        {
                            try
                            {
                                x2 = H.Make(sum & 63);
                            }
                            catch (E2)
                            {
                                H.Act();
                                H.Direct();
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), H.Make(86));
                            }
                            H.Next();
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            finally
                            {
                                x1 = H.Pass(x2);
                                sum = sum * 5 + H.Use(a0);
                            }
                            C12.Touch();
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        Pair p10 = H.MakePair(x2, x2);
                    }
                    object x11 = H.Func();
                    Pair p12 = H.MakePair(x2, x2);
                }
                object x13 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
            }
            H.Direct();
            x2 = x1;
            H.Sort();
            x1 = H.Make(sum & 63);
            x2 = H.Pass(a0);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
            try
            {
                if (H.Rnd(2) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                                continue;
                            }
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                H.Direct();
                                continue;
                            }
                        }
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            object x4 = H.Pass(H.Pass(a0));
                            H.Next();
                            GC.Collect();
                        }
                        catch (E2)
                        {
                            object x5 = x2;
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                a0 = H.Make(4);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x1, H.Make(11));
                            }
                            catch (Exception)
                            {
                                object x6 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use2(H.Make(52), H.Func());
                            throw;
                        }
                    }
                    else
                    {
                        object x7 = H.Make(sum & 63);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    continue;
                }
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(x1, H.Make(90));
                a0 = (H.Rnd(2) == 0 ? H.Make(60) : H.Make(sum & 63));
                sum = sum * 5 + H.Use(a0);
            }
            Array.Sort(H.Two, H.Cmp);
            H.Act();
            sum = sum * 5 + H.Use2(H.Pass(H.Make(6)), H.Pass(H.Make(35)));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Next();
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        for (int i3 = 0; i3 < 2; i3++)
                        {
                            object x4 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(H.Make(7), x1);
                            GC.Collect();
                        }
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            try
                            {
                                C6.Touch();
                                x1 = a0;
                                H.Act();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(a0);
                                x1 = a0;
                                sum = sum * 5 + H.Use2(H.Make(16), H.Make(sum & 63));
                            }
                            H.Next();
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (InvalidOperationException)
                    {
                        x1 = H.Make(29);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            try
                            {
                                a0 = H.Make(45);
                            }
                            catch (InvalidOperationException)
                            {
                                GC.WaitForPendingFinalizers();
                                object x6 = H.Pass(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            C7.Touch();
                            sum = sum * 5 + H.Use(a0);
                            GC.Collect();
                        }
                        catch (Exception) when (H.Use(a0) != 53)
                        {
                            object x7 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(58));
                            Pair p8 = H.MakePair(H.Make(sum & 63), x7);
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        catch (Exception)
                        {
                            a0 = H.Make(sum & 63);
                            GC.Collect();
                            sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), H.Make(sum & 63));
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                GC.Collect();
            }
            else
            {
                a0 = H.Make(44);
                object x9 = a0;
            }
            sum = sum * 5 + H.Use(x1);
            object x10 = null;
            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use(x1);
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
            for (int i5 = 0; i5 < 3; i5++)
            {
                if (H.Rnd(2) == 0)
                {
                    if (H.Rnd(3) == 0)
                    {
                        object x6 = (H.Rnd(2) == 0 ? H.Pass(H.Func()) : H.Func());
                    }
                    else
                    {
                        C1.Touch();
                        x1 = H.Make(17);
                    }
                    a0 = H.Pass(H.Func());
                }
                for (int i7 = 0; i7 < 3; i7++)
                {
                    H.Act();
                    sum = sum * 5 + H.Use(a0);
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(x3);
                        try
                        {
                            object x8 = H.Pass(H.Make(sum & 63));
                            H.Next();
                        }
                        catch (E2)
                        {
                            H.Act();
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x3);
                                H.Sort();
                            }
                            catch (Exception) when (H.Use(x2) != 13)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(null, null);
                            }
                            catch (Exception) when (H.Use(a0) != 28)
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x9 = H.Func();
                                sum = sum * 5 + H.Use(x2);
                            }
                            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            throw;
                        }
                        catch (Exception)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Pass(H.Pass(H.Make(sum & 63))));
                        }
                        GC.Collect();
                        continue;
                    }
                    Pair p10 = H.MakePair(H.Func(), a0);
                    object x11 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1);
                }
                GC.Collect();
                if (H.Rnd(2) == 0)
                {
                    object x12 = H.Pass(H.Pass(a0));
                    break;
                }
                else
                {
                    sum = sum * 5 + H.Use(a0);
                    if (H.Rnd(3) == 0)
                    {
                        object x13 = H.Pass(H.Make(sum & 63));
                        object x14 = H.Func();
                    }
                }
            }
            H.Direct();
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, (H.Rnd(2) == 0 ? x1 : (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass(H.Make(68)))));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(98);
            x1 = x5;
            a0 = H.Make(44);
            C3.Touch();
            sum = sum * 5 + H.Use2(x2, null);
            try
            {
                Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                try
                {
                    C8.Touch();
                    H.Next();
                }
                catch (Exception)
                {
                    if (H.Rnd(3) == 0)
                    {
                        object x7 = H.Pass(x1);
                        break;
                    }
                    x3 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(x5, H.Func());
                }
                C2.Touch();
                for (int i8 = 0; i8 < 3; i8++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        object x9 = H.Make(sum & 63);
                        break;
                    }
                    else
                    {
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            H.Direct();
                            Pair p10 = H.MakePair(H.Make(sum & 63), x1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Sort();
                        x3 = H.Func();
                    }
                    Pair p11 = H.MakePair(H.Make(sum & 63), x1);
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(66)), H.Make(sum & 63));
                }
            }
            finally
            {
                object x12 = H.Make(90);
                sum = sum * 5 + H.Use(x2);
            }
            H.Act();
            x5 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Func();
            GC.WaitForPendingFinalizers();
            for (int i5 = 0; i5 < 3; i5++)
            {
                if (H.Rnd(3) == 0)
                {
                    x2 = H.Make(sum & 63);
                    if (H.Rnd(2) == 0)
                    {
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            x4 = H.Make(sum & 63);
                            x2 = H.Make(15);
                        }
                        break;
                    }
                    else
                    {
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            try
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x2);
                                object x8 = H.Pass(H.Make(sum & 63));
                                H.Act();
                            }
                            catch (E1)
                            {
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(31), x1);
                                sum = sum * 5 + H.Use2(x2, H.Func());
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(32));
                                x4 = x1;
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(24));
                            }
                            H.Act();
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), x1);
                            }
                            catch (Exception)
                            {
                                H.Next();
                                H.Next();
                                sum = sum * 5 + H.Use(x4);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                            try
                            {
                                Pair p9 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(53))), x2);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x4);
                                Pair p10 = H.MakePair(null, x4);
                                sum = sum * 5 + H.Use(x4);
                            }
                            object x11 = H.Make(11);
                        }
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                H.Direct();
                x2 = H.Make(20);
                Array.Sort(H.Two, H.Cmp);
            }
            x2 = x1;
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use2(x1, H.Make(8));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x3);
                if (H.Rnd(2) == 0)
                {
                    H.Act();
                    Pair p5 = H.MakePair(H.Make(sum & 63), x2);
                }
                break;
            }
            else
            {
                Pair p6 = H.MakePair(H.Func(), x1);
                try
                {
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        sum = sum * 5 + H.Use2(x3, H.Pass(x1));
                        GC.Collect();
                        if (H.Rnd(3) == 0)
                        {
                            GC.Collect();
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(a0, a0);
                            continue;
                        }
                        else
                        {
                            object x8 = H.Make(sum & 63);
                            if (H.Rnd(2) == 0)
                            {
                                object x9 = p6.B;
                                Array.Sort(H.Two, H.Cmp);
                                H.Next();
                            }
                        }
                        sum = sum * 5 + H.Use(x3);
                        x1 = x2;
                    }
                    try
                    {
                        object x10 = H.Make(42);
                        a0 = H.Make(72);
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                    }
                    finally
                    {
                        H.Direct();
                        H.Next();
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Direct();
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    Pair p11 = H.MakePair(H.Make(80), a0);
                    sum = sum * 5 + H.Use(x2);
                }
            }
            object x12 = H.Make(91);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            object x13 = H.Make(72);
            sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(21))), H.Make(28));
            Pair p14 = H.MakePair(H.Make(sum & 63), x13);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Direct();
            sum = sum * 5 + H.Use(x1);
            H.Next();
            sum = sum * 5 + H.Use(x2);
            for (int i5 = 0; i5 < 2; i5++)
            {
                a0 = x1;
                GC.WaitForPendingFinalizers();
                for (int i6 = 0; i6 < 2; i6++)
                {
                    Pair p7 = H.MakePair(H.Make(45), a0);
                    p7 = H.MakePair(p7.B, H.Make(sum & 63));
                    object x8 = Array.Find(H.Pairs, H.Find).Item1;
                    try
                    {
                        H.Next();
                        try
                        {
                            x1 = H.Make(sum & 63);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                x2 = p7.B;
                                sum = sum * 5 + H.Use(a0);
                                x8 = H.Make(sum & 63);
                            }
                            catch (Exception)
                            {
                                object x9 = H.Make(70);
                                sum = sum * 5 + H.Use(x3);
                                throw;
                            }
                            sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63))), H.Make(72));
                            sum = sum * 5 + H.Use(x3);
                        }
                        C2.Touch();
                    }
                    catch (E2)
                    {
                        Pair p10 = H.MakePair((H.Rnd(2) == 0 ? H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63))) : Array.Find(H.Pairs, H.Find).Item1), x1);
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(a0, null);
                        sum = sum * 5 + H.Use2(x1, x1);
                    }
                    C6.Touch();
                }
                try
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            H.Act();
                            H.Next();
                            break;
                        }
                        else
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                        }
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use(x1);
                        x3 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(H.Make(31), H.Pass(H.Make(43)));
                    }
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use2(a0, null);
                    sum = sum * 5 + H.Use2(x1, H.Make(55));
                }
                catch (Exception)
                {
                    object x11 = H.Pass(H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(x2, x2);
                }
                H.Next();
            }
            Pair p12 = H.MakePair(H.Make(sum & 63), x2);
            Pair p13 = H.MakePair(x2, x3);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = null;
            if (H.Rnd(3) == 0)
            {
                try
                {
                    try
                    {
                        Pair p6 = H.MakePair(x5, x3);
                        try
                        {
                            sum = sum * 5 + H.Use(p6.A);
                            sum = sum * 5 + H.Use(x3);
                            if (H.Rnd(2) == 0)
                            {
                                object x7 = H.Make(50);
                                GC.Collect();
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1) : H.Make(sum & 63)), H.Make(sum & 63));
                            }
                            H.Direct();
                        }
                        finally
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x8 = H.Pass(H.Pass(H.Func()));
                                sum = sum * 5 + H.Use(x5);
                            }
                            x5 = x2;
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Act();
                        H.Next();
                    }
                    catch (E2)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use(x3);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x3);
                        sum = sum * 5 + H.Use(x5);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x5);
                    sum = sum * 5 + H.Use(x3);
                    GC.Collect();
                }
                finally
                {
                    try
                    {
                        GC.Collect();
                        try
                        {
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            object x10 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                        }
                        catch (Exception) when (H.Use(a0) != 23)
                        {
                            try
                            {
                                object x11 = H.Make(70);
                                Array.Sort(H.Two, H.Cmp);
                                object x12 = H.Func();
                                H.Direct();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            }
                            catch (Exception) when (H.Use(a0) != 49)
                            {
                                a0 = x2;
                                H.Sort();
                                sum = sum * 5 + H.Use(x2);
                                throw;
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(50) : H.Make(sum & 63)));
                        }
                        object x13 = (H.Rnd(2) == 0 ? H.Make(44) : H.Make(81));
                    }
                    catch (InvalidOperationException)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        x2 = (H.Rnd(2) == 0 ? x3 : x3);
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x2);
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use2(x5, H.Func());
                }
                H.Next();
            }
            object x14 = H.Make(sum & 63);
            H.Next();
            H.Direct();
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use2(H.Make(46), H.Pass(H.Pass(H.Func())));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(38);
            if (H.Rnd(2) == 0)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    GC.Collect();
                    try
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            try
                            {
                                H.Direct();
                            }
                            catch (Exception) when (H.Use(x1) != 18)
                            {
                                sum = sum * 5 + H.Use2(x4, H.Make(12));
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                x1 = H.Func();
                                Pair p7 = H.MakePair(H.Pass(x2), a0);
                                sum = sum * 5 + H.Use2(x1, H.Make(6));
                            }
                            try
                            {
                                sum = sum * 5 + H.Use2(x4, H.Make(96));
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(x4);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Act();
                            H.Direct();
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use2(x4, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass(H.Pass(H.Make(43)))));
                                x1 = H.Make(67);
                                sum = sum * 5 + H.Use(x4);
                                continue;
                            }
                        }
                    }
                    finally
                    {
                        object x8 = null;
                        object x9 = H.Make(13);
                        sum = sum * 5 + H.Use2(H.Make(65), x4);
                    }
                }
                try
                {
                    Pair p10 = H.MakePair(H.Make(sum & 63), x2);
                }
                catch (Exception)
                {
                    if (H.Rnd(2) == 0)
                    {
                        x1 = H.Make(59);
                    }
                    else
                    {
                        sum = sum * 5 + H.Use(x2);
                        x2 = H.Make(10);
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x4);
                break;
            }
            else
            {
                sum = sum * 5 + H.Use(x2);
            }
            sum = sum * 5 + H.Use2(x1, a0);
            object x11 = H.Make(39);
            GC.Collect();
        }
        sum = sum * 5 + H.Use(a0);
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
                if (H.Rnd(3) == 0)
                {
                    Pair p4 = H.MakePair(x1, x2);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Sort();
            }
            finally
            {
                if (H.Rnd(3) == 0)
                {
                    GC.WaitForPendingFinalizers();
                }
                else
                {
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x2);
                }
                sum = sum * 5 + H.Use(x2);
            }
            GC.WaitForPendingFinalizers();
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    Array.Sort(H.Two, H.Cmp);
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Func());
                        H.Next();
                        try
                        {
                            H.Act();
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(x1, x2);
                                sum = sum * 5 + H.Use(x1);
                            }
                            else
                            {
                                Pair p6 = H.MakePair((H.Rnd(2) == 0 ? x1 : (H.Rnd(2) == 0 ? H.Make(81) : H.Make(sum & 63))), x1);
                                x2 = H.Make(sum & 63);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        C6.Touch();
                        continue;
                    }
                    sum = sum * 5 + H.Use(a0);
                    Pair p7 = H.MakePair(H.Make(sum & 63), x1);
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        GC.WaitForPendingFinalizers();
                    }
                    catch (E2)
                    {
                        object x8 = Array.Find(H.Pairs, H.Find).Item1;
                        x1 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
                    }
                }
                H.Next();
                Pair p9 = H.MakePair(H.Make(sum & 63), a0);
            }
            catch (InvalidOperationException)
            {
                GC.Collect();
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                H.Direct();
                C5.Touch();
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            GC.Collect();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Pass(H.Make(94));
            x3 = H.Pass(H.Make(76));
            Array.Sort(H.Two, H.Cmp);
            GC.Collect();
            GC.Collect();
            Pair p4 = H.MakePair(H.Pass(x1), a0);
            try
            {
                x1 = H.Pass(H.Make(27));
                H.Act();
            }
            catch (E1)
            {
                x1 = H.Pass(H.Make(sum & 63));
                sum = sum * 5 + H.Use(x3);
            }
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                sum = sum * 5 + H.Use(x2);
            }
            finally
            {
                if (H.Rnd(2) == 0)
                {
                    H.Next();
                    Pair p5 = H.MakePair(H.Func(), x2);
                }
                else
                {
                    try
                    {
                        H.Sort();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        try
                        {
                            try
                            {
                                a0 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1) : (H.Rnd(2) == 0 ? x1 : a0));
                                x3 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                Pair p6 = H.MakePair(x2, x1);
                                sum = sum * 5 + H.Use(x2);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63)));
                            try
                            {
                                H.Act();
                                a0 = a0;
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(13) : H.Make(sum & 63)) : H.Make(sum & 63)) : H.Make(40)));
                                H.Direct();
                            }
                            catch (InvalidOperationException)
                            {
                                H.Next();
                                H.Act();
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            }
                            catch (Exception) when (H.Use(a0) != 45)
                            {
                                a0 = (H.Rnd(2) == 0 ? H.Make(6) : (H.Rnd(2) == 0 ? H.Func() : H.Make(32)));
                                Pair p7 = H.MakePair(H.Make(24), x2);
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(48) : H.Make(sum & 63)), x3);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x3);
                        }
                        catch (Exception)
                        {
                            GC.Collect();
                            Pair p8 = H.MakePair(x1, x1);
                            sum = sum * 5 + H.Use(x3);
                            throw;
                        }
                        H.Sort();
                        object x9 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                    }
                    C13.Touch();
                }
                H.Direct();
                sum = sum * 5 + H.Use(x3);
            }
            GC.WaitForPendingFinalizers();
            Array.Sort(H.Two, H.Cmp);
            H.Sort();
            sum = sum * 5 + H.Use(x2);
            H.Next();
            object x10 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? null : H.Make(sum & 63)) : Array.Find(H.Pairs, H.Find).Item1), H.Make(sum & 63));
                Array.Sort(H.Two, H.Cmp);
                C9.Touch();
            }
            catch (Exception)
            {
                a0 = a0;
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            object x4 = null;
            try
            {
                x2 = H.Make(5);
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                try
                {
                    GC.Collect();
                    object x5 = null;
                    GC.Collect();
                    H.Direct();
                }
                catch (Exception)
                {
                    object x6 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(12) : H.Make(45)));
                }
                H.Next();
                sum = sum * 5 + H.Use(a0);
            }
            Array.Sort(H.Two, H.Cmp);
            H.Next();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(H.Func(), x3);
            object x6 = H.Make(sum & 63);
            object x7 = Array.Find(H.Pairs, H.Find).Item1;
            try
            {
                x3 = x1;
                H.Act();
            }
            catch (Exception)
            {
                x7 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(H.Func(), H.Func());
            }
            H.Next();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    try
                    {
                        Pair p4 = H.MakePair(H.Make(42), a0);
                        C0.Touch();
                        try
                        {
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            if (H.Rnd(2) == 0)
                            {
                                object x5 = H.Make(sum & 63);
                            }
                            else
                            {
                                GC.Collect();
                            }
                            H.Direct();
                        }
                        catch (InvalidOperationException)
                        {
                            object x6 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        GC.Collect();
                    }
                    catch (E2) when (H.Use(a0) != 40)
                    {
                        a0 = H.Func();
                        object x7 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(0)));
                    }
                    C2.Touch();
                    H.Direct();
                }
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                for (int i8 = 0; i8 < 3; i8++)
                {
                    GC.Collect();
                    H.Sort();
                }
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        C11.Touch();
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                H.Act();
                                sum = sum * 5 + H.Use2(H.Make(87), H.Pass(H.Pass(a0)));
                            }
                            catch (E1)
                            {
                                x1 = H.Pass((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)) : H.Pass(H.Make(sum & 63))));
                                H.Next();
                                sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(H.Make(sum & 63))));
                            }
                            catch (Exception)
                            {
                                Pair p9 = H.MakePair(H.Make(10), a0);
                                object x10 = H.Make(48);
                                sum = sum * 5 + H.Use2(null, null);
                            }
                        }
                        C9.Touch();
                    }
                    H.Next();
                    GC.WaitForPendingFinalizers();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                catch (Exception) when (H.Use(x1) != 53)
                {
                    sum = sum * 5 + H.Use(a0);
                    H.Direct();
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(57))) : x1), H.Make(sum & 63));
            }
            Array.Sort(H.Two, H.Cmp);
            H.Next();
            x1 = H.Pass(H.Make(71));
            object x11 = H.Pass(x1);
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(10) : H.Make(0)));
            object x3 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(48));
            try
            {
                sum = sum * 5 + H.Use(x3);
                H.Next();
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
            }
            H.Act();
            Array.Sort(H.Two, H.Cmp);
            if (H.Rnd(3) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
            }
            else
            {
                object x4 = H.Make(sum & 63);
            }
        }
        sum = sum * 5 + H.Use2(H.Make(94), H.Pass(H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                if (H.Rnd(2) == 0)
                {
                    a0 = H.Make(sum & 63);
                    try
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                GC.WaitForPendingFinalizers();
                                Pair p5 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(x2) : H.Make(44)), a0);
                                continue;
                            }
                            try
                            {
                                sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? H.Pass(H.Func()) : Array.Find(H.Pairs, H.Find).Item1));
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x3);
                                C7.Touch();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                object x6 = H.Pass(a0);
                                sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Make(74)));
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            try
                            {
                                object x7 = (H.Rnd(2) == 0 ? H.Pass(H.Func()) : H.Make(89));
                                x2 = H.Make(95);
                                Pair p8 = H.MakePair(H.Pass(H.Make(sum & 63)), x7);
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use2(x3, H.Func());
                                object x9 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(79) : H.Pass(H.Make(sum & 63))) : x2);
                                sum = sum * 5 + H.Use2(H.Make(18), H.Func());
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x2);
                                H.Direct();
                                sum = sum * 5 + H.Use2(H.Make(98), x1);
                            }
                            object x10 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x2);
                        }
                        C8.Touch();
                        C11.Touch();
                        GC.Collect();
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x3);
                        throw;
                    }
                    GC.WaitForPendingFinalizers();
                    H.Sort();
                }
                else
                {
                    Pair p11 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x3);
                    H.Next();
                }
            }
            finally
            {
                GC.WaitForPendingFinalizers();
                a0 = H.Pass(x1);
                sum = sum * 5 + H.Use(x2);
            }
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
            H.Next();
            object x12 = H.Func();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F36(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x1);
                    object x4 = (H.Rnd(2) == 0 ? x1 : H.Pass(H.Make(17)));
                    x4 = x1;
                    break;
                }
                H.Direct();
                if (H.Rnd(2) == 0)
                {
                    H.Sort();
                    sum = sum * 5 + H.Use(x1);
                    try
                    {
                        x1 = x1;
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                sum = sum * 5 + H.Use2(p5.A, a0);
            }
            try
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x1);
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                x1 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                                GC.Collect();
                                x1 = H.Func();
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.WaitForPendingFinalizers();
                    }
                    catch (Exception)
                    {
                        C7.Touch();
                        Pair p8 = H.MakePair(H.Make(24), x1);
                        sum = sum * 5 + H.Use2(x1, H.Func());
                    }
                    H.Direct();
                    a0 = H.Make(12);
                }
                sum = sum * 5 + H.Use(a0);
                Pair p9 = H.MakePair(H.Make(sum & 63), a0);
                H.Direct();
            }
            catch (E1)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                throw;
            }
            catch (Exception) when (H.Use(a0) != 11)
            {
                sum = sum * 5 + H.Use2(H.Make(63), H.Make(64));
                H.Act();
                sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Make(84));
            }
            H.Direct();
            object x10 = H.Pass(H.Make(sum & 63));
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            C9.Touch();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            if (H.Rnd(2) == 0)
            {
                try
                {
                    sum = sum * 5 + H.Use2(x1, H.Func());
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x1);
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                object x4 = null;
                                sum = sum * 5 + H.Use(a0);
                            }
                            C9.Touch();
                            if (H.Rnd(3) == 0)
                            {
                                Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                        }
                        catch (InvalidOperationException) when (H.Use(x1) != 35)
                        {
                            try
                            {
                                Pair p6 = H.MakePair(null, x1);
                                GC.Collect();
                            }
                            catch (E2)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                Pair p7 = H.MakePair(H.Make(sum & 63), a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x8 = x1;
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                    }
                    H.Act();
                    GC.WaitForPendingFinalizers();
                }
                catch (E1)
                {
                    H.Act();
                    sum = sum * 5 + H.Use2(H.Make(27), Array.Find(H.Pairs, H.Find).Item1);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(a0);
                    for (int i9 = 0; i9 < 2; i9++)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x1);
                        H.Direct();
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
                object x10 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x10);
            }
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            sum = sum * 5 + H.Use(x1);
            C3.Touch();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), H.Make(sum & 63));
            sum = sum * 5 + H.Use(x2);
            for (int i5 = 0; i5 < 2; i5++)
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    a0 = H.Pass(H.Make(96));
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            H.Direct();
                            try
                            {
                                Pair p7 = H.MakePair(H.Make(sum & 63), x1);
                            }
                            catch (InvalidOperationException)
                            {
                                object x8 = H.Make(79);
                                sum = sum * 5 + H.Use(x2);
                            }
                            GC.WaitForPendingFinalizers();
                            H.Act();
                        }
                        else
                        {
                            Pair p9 = H.MakePair(x3, x2);
                            try
                            {
                                C5.Touch();
                                H.Next();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x2);
                            }
                        }
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use(x3);
                        H.Act();
                        sum = sum * 5 + H.Use2(x2, H.Make(70));
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            H.Sort();
                            try
                            {
                                x1 = x3;
                                a0 = H.Make(52);
                                H.Direct();
                            }
                            finally
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x3);
                            }
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Direct();
                }
                Pair p10 = H.MakePair(a0, x2);
            }
            sum = sum * 5 + H.Use(x3);
            object x11 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(null, H.Make(59));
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
            for (int i5 = 0; i5 < 2; i5++)
            {
                try
                {
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                a0 = H.Pass(x1);
                            }
                            H.Next();
                            GC.Collect();
                        }
                        GC.Collect();
                        try
                        {
                            try
                            {
                                H.Act();
                                GC.Collect();
                            }
                            catch (E1) when (H.Use(x3) != 28)
                            {
                                object x7 = a0;
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                        finally
                        {
                            object x8 = H.Make(23);
                            x8 = Array.Find(H.Pairs, H.Find).Item1;
                            sum = sum * 5 + H.Use2(H.Pass(H.Pass(null)), H.Make(sum & 63));
                        }
                        H.Next();
                        object x9 = (H.Rnd(2) == 0 ? H.Make(99) : (H.Rnd(2) == 0 ? H.Make(72) : H.Pass(H.Make(71))));
                        sum = sum * 5 + H.Use2(x3, H.Make(42));
                    }
                    object x10 = H.Func();
                    Array.Sort(H.Two, H.Cmp);
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    if (H.Rnd(3) == 0)
                    {
                        object x11 = x1;
                    }
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                H.Next();
                object x12 = H.Pass(H.Make(sum & 63));
                for (int i13 = 0; i13 < 3; i13++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        GC.Collect();
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x12 : H.Pass(H.Make(74))), H.Make(sum & 63));
                    try
                    {
                        x1 = H.Pass(H.Make(29));
                        if (H.Rnd(3) == 0)
                        {
                            object x14 = (H.Rnd(2) == 0 ? a0 : H.Make(sum & 63));
                        }
                        sum = sum * 5 + H.Use(x3);
                        GC.WaitForPendingFinalizers();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x12);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    GC.Collect();
                }
                H.Direct();
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x3);
            x1 = a0;
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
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
                    if (H.Rnd(3) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use(x1);
                        }
                        return sum;
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                finally
                {
                    try
                    {
                        x2 = H.Make(sum & 63);
                    }
                    catch (E2) when (H.Use(x1) != 3)
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            try
                            {
                                Pair p7 = H.MakePair(H.Func(), x2);
                                x1 = x1;
                                x3 = H.Func();
                            }
                            catch (Exception) when (H.Use(a0) != 51)
                            {
                                object x8 = H.Func();
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use(x2);
                            object x9 = x2;
                            try
                            {
                                sum = sum * 5 + H.Use(x9);
                                object x10 = H.Make(96);
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                GC.WaitForPendingFinalizers();
                                object x11 = x1;
                                sum = sum * 5 + H.Use2(x9, H.Make(12));
                            }
                            H.Sort();
                        }
                        if (H.Rnd(2) == 0)
                        {
                            x3 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use(x3);
                            sum = sum * 5 + H.Use(x3);
                        }
                        else
                        {
                            x2 = (H.Rnd(2) == 0 ? H.Make(1) : H.Make(60));
                            sum = sum * 5 + H.Use2(x2, H.Make(35));
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x2);
                        object x12 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : H.Make(71));
                        sum = sum * 5 + H.Use2(H.Make(51), x2);
                    }
                    H.Next();
                    H.Direct();
                    sum = sum * 5 + H.Use2(null, (H.Rnd(2) == 0 ? H.Make(67) : H.Pass(H.Pass(H.Make(55)))));
                }
                H.Next();
                H.Direct();
                C8.Touch();
            }
            object x13 = H.Make(61);
            Pair p14 = H.MakePair(H.Make(41), a0);
            x13 = (H.Rnd(2) == 0 ? H.Make(21) : H.Make(sum & 63));
            p14 = H.MakePair(x13, H.Pass((H.Rnd(2) == 0 ? a0 : H.Make(21))));
            H.Direct();
            object x15 = null;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            Array.Sort(H.Two, H.Cmp);
            a0 = Array.Find(H.Pairs, H.Find).Item1;
            Pair p3 = H.MakePair(H.Pass(H.Func()), a0);
            Pair p4 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63))), x1);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Make(81);
            if (H.Rnd(2) == 0)
            {
                H.Next();
                H.Next();
                continue;
            }
            try
            {
                H.Act();
            }
            finally
            {
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            H.Act();
            H.Next();
            sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use2(a0, H.Pass((H.Rnd(2) == 0 ? H.Func() : H.Make(90))));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                H.Next();
                try
                {
                    try
                    {
                        try
                        {
                            x2 = null;
                            sum = sum * 5 + H.Use2(H.Make(73), x3);
                            sum = sum * 5 + H.Use2(H.Make(20), H.Func());
                        }
                        catch (E2)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(x2, H.Pass(a0));
                            throw;
                        }
                        H.Direct();
                        try
                        {
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                object x6 = x1;
                                C9.Touch();
                                sum = sum * 5 + H.Use(a0);
                                object x7 = H.Make(39);
                                object x8 = x1;
                            }
                            try
                            {
                                object x9 = H.Make(69);
                                H.Next();
                            }
                            finally
                            {
                                object x10 = x3;
                                sum = sum * 5 + H.Use(x2);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            for (int i11 = 0; i11 < 3; i11++)
                            {
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(x3) : H.Make(36)), H.Make(sum & 63));
                                H.Sort();
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(82)));
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                    }
                    catch (E1)
                    {
                        for (int i12 = 0; i12 < 2; i12++)
                        {
                            for (int i13 = 0; i13 < 2; i13++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                x1 = H.Make(63);
                                H.Next();
                            }
                            H.Act();
                            object x14 = null;
                            GC.Collect();
                            sum = sum * 5 + H.Use2(x2, H.Make(92));
                        }
                        object x15 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x3);
                        throw;
                    }
                    C5.Touch();
                    object x16 = (H.Rnd(2) == 0 ? x2 : H.Make(sum & 63));
                    C6.Touch();
                }
                finally
                {
                    x2 = H.Func();
                    Pair p17 = H.MakePair(H.Pass(H.Make(33)), a0);
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            x3 = H.Func();
            x1 = H.Pass(H.Make(sum & 63));
            x2 = H.Make(7);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                x2 = H.Make(sum & 63);
                x2 = H.Make(sum & 63);
                H.Direct();
            }
            else
            {
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            x1 = x1;
            if (H.Rnd(2) == 0)
            {
                H.Next();
                break;
            }
            else
            {
                Pair p5 = H.MakePair(H.Make(12), x3);
                x2 = H.Make(84);
            }
            try
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(a0);
                    H.Direct();
                    sum = sum * 5 + H.Use2(x3, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                }
                else
                {
                    try
                    {
                        Pair p6 = H.MakePair(H.Make(70), x2);
                        C4.Touch();
                        GC.Collect();
                    }
                    catch (Exception) when (H.Use(a0) != 46)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(94));
                        object x7 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x2);
                        throw;
                    }
                }
                C1.Touch();
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2)
            {
                try
                {
                    try
                    {
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            x3 = x3;
                            try
                            {
                                x3 = H.Make(30);
                                sum = sum * 5 + H.Use(x2);
                                H.Next();
                            }
                            finally
                            {
                                a0 = H.Make(36);
                                H.Direct();
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(40)), x1);
                            }
                            sum = sum * 5 + H.Use2(a0, a0);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(56));
                        }
                        GC.Collect();
                    }
                    catch (Exception)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x3);
                        throw;
                    }
                    C4.Touch();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException)
                {
                    object x9 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x3);
                }
                catch (Exception)
                {
                    Pair p10 = H.MakePair(H.Make(sum & 63), x2);
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(x1, x1);
                }
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use(x1);
            }
            H.Sort();
            sum = sum * 5 + H.Use(x2);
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
            try
            {
                try
                {
                    H.Sort();
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            for (int i4 = 0; i4 < 3; i4++)
                            {
                                object x5 = H.Pass(H.Make(33));
                                sum = sum * 5 + H.Use(x2);
                                x2 = Array.Find(H.Pairs, H.Find).Item1;
                                Pair p6 = H.MakePair(H.Make(sum & 63), x5);
                                C13.Touch();
                            }
                            Pair p7 = H.MakePair(H.Func(), a0);
                        }
                        else
                        {
                            H.Direct();
                            try
                            {
                                Pair p8 = H.MakePair(H.Make(18), x2);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                Pair p9 = H.MakePair(H.Make(67), x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception) when (H.Use(a0) != 60)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x2, H.Func());
                            }
                            GC.Collect();
                        }
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(90));
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        Pair p10 = H.MakePair(H.Make(sum & 63), x2);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                }
                finally
                {
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(a0);
                }
                GC.WaitForPendingFinalizers();
                Pair p11 = H.MakePair(x2, x1);
                sum = sum * 5 + H.Use(a0);
                H.Direct();
            }
            finally
            {
                H.Act();
                sum = sum * 5 + H.Use(x2);
            }
            H.Sort();
            object x12 = x1;
            C10.Touch();
            object x13 = H.Make(sum & 63);
            H.Next();
            x1 = x13;
        }
        sum = sum * 5 + H.Use2(x2, H.Make(34));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    H.Next();
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Make(22), H.Pass(x1));
                        object x5 = H.Make(sum & 63);
                        H.Sort();
                    }
                    catch (E1)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                    }
                    catch (Exception)
                    {
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Act();
                                H.Act();
                            }
                            catch (E2) when (H.Use(a0) != 4)
                            {
                                H.Act();
                                object x6 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException) when (H.Use(x1) != 37)
                        {
                            H.Direct();
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), a0);
                        throw;
                    }
                    H.Direct();
                }
                sum = sum * 5 + H.Use(x1);
                Array.Sort(H.Two, H.Cmp);
                C0.Touch();
            }
            sum = sum * 5 + H.Use(a0);
            GC.Collect();
            Pair p7 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
            sum = sum * 5 + H.Use(x1);
            a0 = (H.Rnd(2) == 0 ? H.Make(95) : H.Make(sum & 63));
            x1 = H.Make(99);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Array.Sort(H.Two, H.Cmp);
            for (int i3 = 0; i3 < 3; i3++)
            {
                Array.Sort(H.Two, H.Cmp);
                try
                {
                    try
                    {
                        object x4 = H.Make(sum & 63);
                        try
                        {
                            a0 = x1;
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Func())), (H.Rnd(2) == 0 ? a0 : H.Make(61)));
                            }
                            finally
                            {
                                x4 = H.Func();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(a0, a0);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            object x5 = H.Make(69);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Sort();
                        GC.Collect();
                    }
                    catch (E1)
                    {
                        H.Sort();
                        object x6 = H.Pass(H.Make(83));
                        sum = sum * 5 + H.Use2(x1, H.Func());
                    }
                    catch (Exception)
                    {
                        object x7 = H.Make(15);
                        for (int i8 = 0; i8 < 2; i8++)
                        {
                            H.Direct();
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x7);
                            sum = sum * 5 + H.Use(x1);
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Direct();
                    sum = sum * 5 + H.Use(x1);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    Pair p9 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                    sum = sum * 5 + H.Use(a0);
                }
                a0 = H.Pass(H.Make(sum & 63));
            }
            H.Next();
            Array.Sort(H.Two, H.Cmp);
            object x10 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x10);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use(a0);
            for (int i4 = 0; i4 < 2; i4++)
            {
                GC.WaitForPendingFinalizers();
                try
                {
                    try
                    {
                        try
                        {
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                H.Direct();
                                object x6 = a0;
                                C4.Touch();
                                sum = sum * 5 + H.Use(a0);
                                x1 = H.Pass(H.Make(sum & 63));
                            }
                            object x7 = null;
                        }
                        catch (E2) when (H.Use(x2) != 20)
                        {
                            H.Sort();
                            sum = sum * 5 + H.Use2(H.Make(42), x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2) when (H.Use(a0) != 45)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                a0 = (H.Rnd(2) == 0 ? H.Func() : H.Func());
                                Pair p8 = H.MakePair(H.Make(sum & 63), x1);
                            }
                            else
                            {
                                C12.Touch();
                            }
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                            H.Next();
                        }
                        catch (Exception)
                        {
                            object x9 = null;
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(75));
                        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(x2);
                    H.Next();
                }
                finally
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(x1, H.Make(66));
                }
                H.Sort();
            }
            object x10 = H.Pass(H.Make(65));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            GC.Collect();
            H.Sort();
            try
            {
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            catch (Exception) when (H.Use(x1) != 7)
            {
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    Pair p3 = H.MakePair(H.Make(69), a0);
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                }
                try
                {
                    sum = sum * 5 + H.Use2(H.Pass(null), H.Make(28));
                    try
                    {
                        Pair p4 = H.MakePair(H.Make(21), a0);
                        H.Direct();
                    }
                    catch (E2) when (H.Use(x1) != 54)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            Pair p5 = H.MakePair(H.Func(), x1);
                            p5 = H.MakePair(p5.B, H.Func());
                        }
                        else
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x1);
                                break;
                            }
                            else
                            {
                                x1 = H.Make(sum & 63);
                            }
                            sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                        }
                        sum = sum * 5 + H.Use2(x1, H.Make(0));
                    }
                    H.Next();
                    a0 = H.Make(96);
                    H.Act();
                }
                catch (InvalidOperationException) when (H.Use(x1) != 21)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(H.Make(43), H.Make(31));
                }
                catch (Exception) when (H.Use(a0) != 2)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x1);
                }
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            H.Direct();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(H.Func(), x1);
            p3 = H.MakePair(x1, H.Make(sum & 63));
            H.Act();
            for (int i4 = 0; i4 < 3; i4++)
            {
                Pair p5 = H.MakePair(H.Pass(x1), a0);
                object x6 = null;
                try
                {
                    try
                    {
                        try
                        {
                            try
                            {
                                x6 = Array.Find(H.Pairs, H.Find).Item1;
                                x6 = H.Make(sum & 63);
                            }
                            catch (E2)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(p5.A);
                                sum = sum * 5 + H.Use(x6);
                            }
                            catch (Exception)
                            {
                                object x7 = H.Make(60);
                                x7 = H.Func();
                                sum = sum * 5 + H.Use(p5.B);
                            }
                            H.Next();
                            if (H.Rnd(3) == 0)
                            {
                                H.Direct();
                                a0 = H.Make(sum & 63);
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        finally
                        {
                            GC.Collect();
                            Pair p8 = H.MakePair(x1, a0);
                            sum = sum * 5 + H.Use(p5.B);
                        }
                        C1.Touch();
                        a0 = H.Make(sum & 63);
                        H.Next();
                    }
                    catch (E1) when (H.Use(x1) != 38)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        Pair p9 = H.MakePair(x6, x6);
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception) when (H.Use(a0) != 28)
                    {
                        object x10 = H.Pass(H.Pass(H.Func()));
                        Pair p11 = H.MakePair(H.Func(), x10);
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.Collect();
                    object x12 = H.Pass(x1);
                    object x13 = H.Make(57);
                }
                catch (E2)
                {
                    object x14 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                }
                H.Direct();
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
            }
            sum = sum * 5 + H.Use2(H.Make(16), (H.Rnd(2) == 0 ? H.Pass(H.Make(32)) : H.Pass(H.Make(32))));
            x1 = H.Func();
            H.Direct();
        }
        sum = sum * 5 + H.Use2(x1, H.Make(57));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                H.Next();
                sum = sum * 5 + H.Use2(H.Make(64), H.Make(sum & 63));
                if (H.Rnd(2) == 0)
                {
                    object x5 = Array.Find(H.Pairs, H.Find).Item1;
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x5);
                            x3 = H.Pass(H.Pass(H.Make(sum & 63)));
                            break;
                        }
                        else
                        {
                            try
                            {
                                H.Next();
                                GC.Collect();
                                x5 = H.Func();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use2(x1, H.Func());
                            }
                            try
                            {
                                x3 = H.Make(sum & 63);
                                x3 = Array.Find(H.Pairs, H.Find).Item1;
                                GC.Collect();
                            }
                            finally
                            {
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x3);
                            }
                            H.Direct();
                        }
                        sum = sum * 5 + H.Use(x5);
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            H.Next();
                            x2 = a0;
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2) when (H.Use(x2) != 25)
                    {
                        sum = sum * 5 + H.Use(x2);
                        H.Direct();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                }
            }
            x2 = null;
            sum = sum * 5 + H.Use(x2);
            for (int i7 = 0; i7 < 2; i7++)
            {
                if (H.Rnd(3) == 0)
                {
                    object x8 = H.Make(sum & 63);
                    return sum;
                }
                else
                {
                    H.Direct();
                }
                object x9 = Array.Find(H.Pairs, H.Find).Item1;
                H.Next();
                H.Act();
            }
            H.Next();
            GC.Collect();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(H.Make(10), H.Pass(H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                try
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                sum = sum * 5 + H.Use(x1);
                                GC.WaitForPendingFinalizers();
                                GC.WaitForPendingFinalizers();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            x1 = Array.Find(H.Pairs, H.Find).Item1;
                            continue;
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(x2);
                        }
                        object x6 = H.Make(90);
                        H.Sort();
                    }
                    catch (Exception)
                    {
                        x1 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    try
                    {
                        try
                        {
                            try
                            {
                                Pair p7 = H.MakePair(H.Make(79), a0);
                                p7 = H.MakePair(p7.B, H.Make(19));
                                H.Sort();
                            }
                            catch (E1)
                            {
                                object x8 = H.Make(19);
                                sum = sum * 5 + H.Use2(x2, x2);
                                throw;
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(x2, null);
                            object x9 = H.Make(sum & 63);
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        if (H.Rnd(2) == 0)
                        {
                            x2 = x2;
                            Array.Sort(H.Two, H.Cmp);
                            object x10 = H.Pass(H.Make(13));
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                    object x11 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func());
                    H.Act();
                }
                catch (E1) when (H.Use(a0) != 23)
                {
                    C8.Touch();
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                H.Direct();
                C0.Touch();
                sum = sum * 5 + H.Use(x2);
                H.Direct();
                Pair p12 = H.MakePair(x1, x1);
            }
            x2 = H.Pass(H.Make(sum & 63));
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
            H.Direct();
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Make(21)), a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                x2 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x2);
                C10.Touch();
            }
            catch (E1) when (H.Use(a0) != 57)
            {
                object x4 = x1;
                sum = sum * 5 + H.Use2(a0, x1);
            }
            catch (Exception)
            {
                try
                {
                    x2 = H.Make(sum & 63);
                    C7.Touch();
                    sum = sum * 5 + H.Use(x1);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (InvalidOperationException) when (H.Use(x1) != 50)
                {
                    if (H.Rnd(3) == 0)
                    {
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                object x6 = H.Pass(x2);
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(x2, H.Func());
                                C2.Touch();
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Act();
                            if (H.Rnd(3) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                        }
                        continue;
                    }
                    else
                    {
                        x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : x2);
                        x2 = H.Make(26);
                    }
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                catch (Exception) when (H.Use(x2) != 31)
                {
                    Pair p7 = H.MakePair(H.Make(55), a0);
                    object x8 = x2;
                    sum = sum * 5 + H.Use2(a0, H.Func());
                }
                GC.Collect();
                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
            }
            object x9 = H.Func();
            Pair p10 = H.MakePair(H.Make(sum & 63), x2);
            object x11 = H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1));
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Array.Sort(H.Two, H.Cmp);
            H.Direct();
            if (H.Rnd(2) == 0)
            {
                for (int i3 = 0; i3 < 2; i3++)
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(x1);
                        C1.Touch();
                    }
                    else
                    {
                        if (H.Rnd(3) == 0)
                        {
                            x1 = H.Pass(H.Make(18));
                            continue;
                        }
                        else
                        {
                            H.Direct();
                        }
                    }
                    H.Sort();
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use2(a0, a0);
                        }
                        else
                        {
                            object x4 = H.Func();
                            Array.Sort(H.Two, H.Cmp);
                        }
                    }
                    finally
                    {
                        Pair p5 = H.MakePair(H.Make(57), a0);
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.WaitForPendingFinalizers();
                    a0 = H.Make(23);
                }
            }
            else
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
            }
            H.Direct();
            object x6 = H.Pass(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                a0 = H.Make(sum & 63);
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    H.Next();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x1);
                }
                try
                {
                    try
                    {
                        a0 = H.Make(sum & 63);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        a0 = H.Make(sum & 63);
                        try
                        {
                            a0 = x1;
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            C8.Touch();
                        }
                        catch (E2)
                        {
                            C4.Touch();
                            object x3 = H.Make(4);
                            sum = sum * 5 + H.Use2(a0, H.Pass(null));
                        }
                        catch (Exception) when (H.Use(x1) != 24)
                        {
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            try
                            {
                                Pair p4 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                            }
                            finally
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(a0, H.Make(7));
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use(a0);
                    }
                    C5.Touch();
                    C1.Touch();
                }
                catch (E2)
                {
                    x1 = H.Pass(H.Make(71));
                    try
                    {
                        object x5 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x5, x1);
                        x5 = H.Make(53);
                        GC.Collect();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(65));
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? a0 : H.Make(sum & 63)), H.Make(sum & 63));
                    }
                    H.Next();
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x1 : Array.Find(H.Pairs, H.Find).Item1), H.Make(79));
                    throw;
                }
                catch (Exception)
                {
                    a0 = H.Make(39);
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                GC.Collect();
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use(a0);
                H.Next();
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                object x6 = H.Make(sum & 63);
                object x7 = H.Make(25);
                sum = sum * 5 + H.Use(a0);
            }
            H.Direct();
            sum = sum * 5 + H.Use(a0);
            object x8 = H.Make(sum & 63);
            Pair p9 = H.MakePair(H.Make(sum & 63), a0);
            p9 = H.MakePair(x8, (H.Rnd(2) == 0 ? H.Make(21) : H.Make(sum & 63)));
            object x10 = Array.Find(H.Pairs, H.Find).Item1;
            object x11 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(3) == 0)
            {
                H.Act();
                try
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            a0 = x2;
                            H.Sort();
                            break;
                        }
                        else
                        {
                            for (int i4 = 0; i4 < 3; i4++)
                            {
                                Pair p5 = H.MakePair(null, x1);
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                C6.Touch();
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        x1 = a0;
                        H.Next();
                    }
                    catch (E1) when (H.Use(a0) != 25)
                    {
                        x2 = a0;
                        sum = sum * 5 + H.Use2(H.Make(68), H.Func());
                    }
                    catch (Exception)
                    {
                        C5.Touch();
                        if (H.Rnd(2) == 0)
                        {
                            H.Next();
                            Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                            sum = sum * 5 + H.Use(a0);
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    C9.Touch();
                    sum = sum * 5 + H.Use(x1);
                    H.Direct();
                }
                catch (InvalidOperationException)
                {
                    H.Act();
                    sum = sum * 5 + H.Use2(x2, x1);
                }
                H.Next();
            }
            H.Sort();
            H.Next();
            x1 = H.Pass(H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                GC.Collect();
                break;
            }
            try
            {
                x1 = H.Make(74);
                Pair p3 = H.MakePair(H.Func(), a0);
                for (int i4 = 0; i4 < 3; i4++)
                {
                    x1 = H.Make(sum & 63);
                    H.Act();
                    a0 = x1;
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        H.Act();
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use2(x1, null);
                        object x5 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x1, H.Make(39));
                    }
                    catch (Exception)
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            sum = sum * 5 + H.Use(p3.B);
                            try
                            {
                                object x7 = Array.Find(H.Pairs, H.Find).Item1;
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                Array.Sort(H.Two, H.Cmp);
                                x1 = H.Pass(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                sum = sum * 5 + H.Use(p3.A);
                                x1 = x1;
                                object x8 = H.Func();
                            }
                            finally
                            {
                                p3 = H.MakePair(x1, H.Make(sum & 63));
                                Pair p9 = H.MakePair(H.Func(), x1);
                                sum = sum * 5 + H.Use2(a0, H.Func());
                            }
                            sum = sum * 5 + H.Use(p3.B);
                            try
                            {
                                object x10 = H.Func();
                                x1 = (H.Rnd(2) == 0 ? null : H.Make(sum & 63));
                                H.Direct();
                                C14.Touch();
                            }
                            catch (E1) when (H.Use(x1) != 19)
                            {
                                Pair p11 = H.MakePair(H.Make(sum & 63), x1);
                                Pair p12 = H.MakePair(H.Pass(H.Make(56)), p3.B);
                                sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Func());
                            }
                            H.Act();
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException) when (H.Use(a0) != 52)
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Make(95)), H.Make(16));
                object x13 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
            }
            Array.Sort(H.Two, H.Cmp);
            Pair p14 = H.MakePair(H.Make(69), a0);
            object x15 = H.Make(sum & 63);
            GC.Collect();
            sum = sum * 5 + H.Use(a0);
            H.Sort();
        }
        sum = sum * 5 + H.Use2(x1, H.Make(7));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Pass((H.Rnd(2) == 0 ? H.Func() : H.Make(53)));
            Pair p4 = H.MakePair(H.Make(49), a0);
            H.Next();
            try
            {
                x1 = H.Make(sum & 63);
                Pair p5 = H.MakePair(H.Func(), p4.B);
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                x3 = H.Func();
                sum = sum * 5 + H.Use2(x1, H.Pass(null));
            }
            try
            {
                sum = sum * 5 + H.Use(a0);
            }
            catch (InvalidOperationException)
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        H.Direct();
                        break;
                    }
                    x1 = H.Func();
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    object x7 = H.Make(42);
                }
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(a0, H.Make(14));
            }
            catch (Exception) when (H.Use(x1) != 16)
            {
                sum = sum * 5 + H.Use2(x1, H.Pass(x3));
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x3);
            }
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(x1, H.Func());
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
                break;
            }
            for (int i3 = 0; i3 < 2; i3++)
            {
                Pair p4 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(74))), x1);
                try
                {
                    try
                    {
                        try
                        {
                            Pair p5 = H.MakePair(H.Make(73), a0);
                            H.Direct();
                        }
                        catch (E1)
                        {
                            x1 = a0;
                            object x6 = H.Make(98);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                a0 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : p4.A));
                                C0.Touch();
                            }
                            catch (E2)
                            {
                                Pair p7 = H.MakePair(H.Make(51), a0);
                                p4 = H.MakePair(x1, H.Func());
                                sum = sum * 5 + H.Use(p4.B);
                            }
                            sum = sum * 5 + H.Use2(x1, H.Func());
                            throw;
                        }
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use(x1);
                            a0 = a0;
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                p4 = H.MakePair(x1, Array.Find(H.Pairs, H.Find).Item1);
                                H.Direct();
                                H.Direct();
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        else
                        {
                            try
                            {
                                a0 = H.Make(sum & 63);
                                p4 = H.MakePair(x1, H.Pass((H.Rnd(2) == 0 ? H.Make(64) : x1)));
                                Pair p9 = H.MakePair(H.Make(30), x1);
                                H.Next();
                            }
                            catch (E2)
                            {
                                H.Next();
                                object x10 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                object x11 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Sort();
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(p4.A);
                }
                catch (E2)
                {
                    object x12 = H.Pass(a0);
                    sum = sum * 5 + H.Use(p4.B);
                }
                catch (Exception) when (H.Use(a0) != 32)
                {
                    Pair p13 = H.MakePair(H.Make(sum & 63), a0);
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                C8.Touch();
            }
            object x14 = H.Func();
        }
        sum = sum * 5 + H.Use2(a0, H.Func());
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
