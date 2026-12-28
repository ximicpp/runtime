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
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Make(sum & 63);
            if (H.Rnd(2) == 0)
            {
                object x3 = H.Pass(H.Make(65));
                return sum;
            }
            H.Act();
            if (H.Rnd(3) == 0)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    if (H.Rnd(3) == 0)
                    {
                        object x5 = x1;
                        if (H.Rnd(2) == 0)
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                sum = sum * 5 + H.Use(x5);
                                x5 = H.Make(75);
                                object x7 = (H.Rnd(2) == 0 ? x1 : a0);
                            }
                        }
                        H.Direct();
                        break;
                    }
                    a0 = H.Make(53);
                    object x8 = H.Func();
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                a0 = H.Make(sum & 63);
                            }
                            for (int i10 = 0; i10 < 3; i10++)
                            {
                                a0 = x8;
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Make(43) : H.Func()));
                                H.Act();
                                Pair p11 = H.MakePair(H.Pass(H.Func()), a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(x8, H.Pass(H.Make(sum & 63)));
                        }
                        H.Next();
                        H.Sort();
                        H.Sort();
                        continue;
                    }
                    else
                    {
                        Array.Sort(H.Two, H.Cmp);
                    }
                }
                H.Next();
                sum = sum * 5 + H.Use2(x1, H.Pass(a0));
            }
            object x12 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? x1 : H.Pass(H.Make(40))) : H.Make(38));
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(85));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Pair p4 = H.MakePair(H.Make(18), x1);
            try
            {
                object x5 = H.Make(sum & 63);
                for (int i6 = 0; i6 < 3; i6++)
                {
                    sum = sum * 5 + H.Use(x1);
                    if (H.Rnd(2) == 0)
                    {
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            sum = sum * 5 + H.Use(x1);
                            object x8 = H.Make(sum & 63);
                            try
                            {
                                object x9 = H.Pass(x8);
                                H.Next();
                                object x10 = H.Func();
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use2(x8, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(Array.Find(H.Pairs, H.Find).Item1)));
                            }
                            catch (Exception)
                            {
                                Pair p11 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x5);
                                sum = sum * 5 + H.Use(x8);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            object x12 = H.Pass(x5);
                        }
                    }
                    else
                    {
                        H.Next();
                        try
                        {
                            GC.Collect();
                            GC.Collect();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                Pair p13 = H.MakePair(H.Make(sum & 63), x2);
                            }
                            catch (InvalidOperationException) when (H.Use(x5) != 36)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                            }
                            H.Direct();
                            try
                            {
                                p4 = H.MakePair(a0, H.Make(sum & 63));
                                object x14 = H.Func();
                                H.Sort();
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 55)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(27)))), H.Make(sum & 63));
                        }
                    }
                }
            }
            catch (Exception)
            {
                for (int i15 = 0; i15 < 2; i15++)
                {
                    a0 = H.Make(74);
                    object x16 = x1;
                    if (H.Rnd(2) == 0)
                    {
                        Pair p17 = H.MakePair(H.Func(), x1);
                        break;
                    }
                }
                p4 = H.MakePair(x2, H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))));
                sum = sum * 5 + H.Use(x2);
            }
            H.Next();
            sum = sum * 5 + H.Use(x2);
            Pair p18 = H.MakePair(H.Make(sum & 63), x2);
            Array.Sort(H.Two, H.Cmp);
            object x19 = a0;
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                x2 = H.Make(26);
                for (int i6 = 0; i6 < 3; i6++)
                {
                    object x7 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    object x8 = (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(93)));
                    try
                    {
                        x2 = H.Make(35);
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Func() : x3));
                            sum = sum * 5 + H.Use2(H.Func(), H.Pass(H.Func()));
                            sum = sum * 5 + H.Use(x1);
                        }
                        try
                        {
                            H.Direct();
                            try
                            {
                                sum = sum * 5 + H.Use2(null, H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))));
                                C0.Touch();
                            }
                            catch (Exception)
                            {
                                object x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(16), H.Make(85));
                            }
                            H.Act();
                            H.Act();
                        }
                        catch (Exception)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(a0, H.Make(1));
                        }
                        H.Direct();
                    }
                    catch (E2) when (H.Use(x7) != 14)
                    {
                        x3 = x2;
                        sum = sum * 5 + H.Use(x1);
                    }
                }
            }
            sum = sum * 5 + H.Use(x3);
            GC.WaitForPendingFinalizers();
            object x10 = H.Pass(H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                try
                {
                    try
                    {
                        object x3 = H.Make(sum & 63);
                        H.Act();
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Make(34)));
                    }
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        object x5 = a0;
                        H.Direct();
                        if (H.Rnd(2) == 0)
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                Pair p7 = H.MakePair(H.Make(36), x5);
                                sum = sum * 5 + H.Use(a0);
                                p7 = H.MakePair(p7.B, H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use2(H.Make(25), H.Pass(x5));
                                object x8 = H.Make(sum & 63);
                            }
                            GC.WaitForPendingFinalizers();
                            continue;
                        }
                    }
                    x1 = H.Make(95);
                }
                catch (E2)
                {
                    try
                    {
                        try
                        {
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                object x10 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Make(3) : H.Make(97)));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            H.Direct();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x1);
                        H.Direct();
                    }
                    catch (InvalidOperationException)
                    {
                        x1 = a0;
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(96)));
                    }
                    catch (Exception)
                    {
                        object x11 = H.Make(sum & 63);
                        C0.Touch();
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    for (int i12 = 0; i12 < 3; i12++)
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(88)));
                        Array.Sort(H.Two, H.Cmp);
                        Pair p13 = H.MakePair(a0, a0);
                    }
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                C6.Touch();
            }
            catch (Exception) when (H.Use(x1) != 25)
            {
                H.Next();
                Pair p14 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63)), a0);
                sum = sum * 5 + H.Use2(H.Pass(H.Make(74)), H.Make(79));
            }
            catch (Exception)
            {
                C5.Touch();
                sum = sum * 5 + H.Use2(H.Make(39), H.Make(sum & 63));
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x1);
            H.Direct();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            a0 = H.Make(37);
            sum = sum * 5 + H.Use2(H.Func(), H.Make(57));
            try
            {
                sum = sum * 5 + H.Use2(x1, H.Func());
                object x4 = H.Make(70);
                H.Act();
            }
            catch (E1)
            {
                object x5 = H.Make(64);
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x1);
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                object x5 = null;
                continue;
            }
            else
            {
                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? x1 : H.Make(52)));
            }
            a0 = H.Func();
            sum = sum * 5 + H.Use2(H.Make(64), H.Pass(H.Func()));
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(a0);
            try
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    x1 = H.Make(36);
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Direct();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Next();
                            H.Next();
                        }
                        H.Sort();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1)
                    {
                        object x8 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : x2) : Array.Find(H.Pairs, H.Find).Item1);
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Act();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                    object x9 = H.Make(44);
                    object x10 = H.Make(94);
                }
                sum = sum * 5 + H.Use(x3);
                C13.Touch();
            }
            finally
            {
                Pair p11 = H.MakePair(H.Pass(H.Func()), x2);
                sum = sum * 5 + H.Use(x2);
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(H.Make(sum & 63), x1);
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(46));
            if (H.Rnd(2) == 0)
            {
                x1 = H.Make(sum & 63);
                if (H.Rnd(3) == 0)
                {
                    if (H.Rnd(3) == 0)
                    {
                        H.Next();
                    }
                    try
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x4 = H.Make(sum & 63);
                            }
                        }
                        catch (InvalidOperationException)
                        {
                            Pair p5 = H.MakePair(H.Make(sum & 63), p3.A);
                            H.Act();
                            sum = sum * 5 + H.Use(a0);
                        }
                        Pair p6 = H.MakePair(p3.A, p3.A);
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                a0 = H.Make(95);
                                sum = sum * 5 + H.Use(a0);
                            }
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                H.Next();
                                GC.Collect();
                                a0 = H.Make(74);
                                C11.Touch();
                                GC.WaitForPendingFinalizers();
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(x1, p3.A);
                    }
                    H.Next();
                    object x8 = H.Pass(null);
                }
                else
                {
                    x1 = H.Make(sum & 63);
                    object x9 = H.Make(sum & 63);
                }
                H.Sort();
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Pair p5 = H.MakePair(a0, x1);
            x1 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x2);
            Array.Sort(H.Two, H.Cmp);
            if (H.Rnd(3) == 0)
            {
                H.Act();
                sum = sum * 5 + H.Use(x1);
                x2 = (H.Rnd(2) == 0 ? H.Make(59) : H.Make(89));
            }
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
            GC.Collect();
            x2 = Array.Find(H.Pairs, H.Find).Item1;
            try
            {
                if (H.Rnd(2) == 0)
                {
                    H.Act();
                }
                a0 = x2;
                C6.Touch();
            }
            catch (E1)
            {
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    Array.Sort(H.Two, H.Cmp);
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    H.Next();
                    a0 = a0;
                    sum = sum * 5 + H.Use(x2);
                }
                for (int i4 = 0; i4 < 2; i4++)
                {
                    sum = sum * 5 + H.Use2(x1, H.Func());
                    object x5 = H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(50) : H.Make(sum & 63))));
                    try
                    {
                        try
                        {
                            object x6 = x2;
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
                                x1 = a0;
                                sum = sum * 5 + H.Use(x2);
                                H.Next();
                            }
                            catch (E2)
                            {
                                GC.WaitForPendingFinalizers();
                                Pair p7 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x6);
                                sum = sum * 5 + H.Use2(x5, H.Make(sum & 63));
                            }
                            catch (Exception) when (H.Use(x1) != 30)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Pass(x2));
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(97));
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use(x5);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        catch (Exception)
                        {
                            C10.Touch();
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            try
                            {
                                Pair p9 = H.MakePair(H.Make(49), x2);
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Make(10) : H.Pass(H.Pass(H.Make(7)))));
                                Pair p10 = H.MakePair(H.Make(14), x2);
                                sum = sum * 5 + H.Use2(x5, H.Make(sum & 63));
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        Pair p11 = H.MakePair(null, a0);
                        p11 = H.MakePair(x2, H.Pass(null));
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x2);
                }
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                object x12 = (H.Rnd(2) == 0 ? H.Make(52) : a0);
                sum = sum * 5 + H.Use(a0);
            }
            H.Direct();
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = H.Make(sum & 63);
            object x3 = H.Pass(H.Make(82));
            object x4 = H.Pass(x3);
            sum = sum * 5 + H.Use(x1);
            try
            {
                x3 = H.Make(85);
                try
                {
                    x1 = H.Make(sum & 63);
                    a0 = H.Make(sum & 63);
                    C2.Touch();
                }
                catch (E2)
                {
                    object x5 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                }
                C3.Touch();
            }
            catch (E2)
            {
                x4 = H.Func();
                H.Act();
                sum = sum * 5 + H.Use2(H.Make(76), null);
                throw;
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x4);
                x3 = x3;
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            object x6 = H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(96) : H.Make(sum & 63))));
            try
            {
                sum = sum * 5 + H.Use2(H.Pass(x4), null);
                Array.Sort(H.Two, H.Cmp);
                x1 = H.Make(sum & 63);
                GC.Collect();
            }
            finally
            {
                try
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1) when (H.Use(x6) != 53)
                    {
                        sum = sum * 5 + H.Use2(x4, H.Func());
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        H.Direct();
                        H.Direct();
                        sum = sum * 5 + H.Use(x4);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2)
                {
                    try
                    {
                        GC.Collect();
                        try
                        {
                            sum = sum * 5 + H.Use(x6);
                            try
                            {
                                H.Direct();
                                x3 = x3;
                                Pair p7 = H.MakePair(H.Pass(H.Make(sum & 63)), x6);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(38))), x6);
                            }
                            H.Sort();
                        }
                        catch (InvalidOperationException)
                        {
                            object x8 = (H.Rnd(2) == 0 ? H.Make(42) : H.Pass(H.Make(sum & 63)));
                            x8 = H.Make(89);
                            sum = sum * 5 + H.Use(x6);
                            throw;
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Direct();
                    }
                    finally
                    {
                        object x9 = H.Pass(x4);
                        GC.Collect();
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Next();
                    object x10 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Func(), H.Make(93));
                }
                H.Next();
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : null), x6);
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                try
                {
                    sum = sum * 5 + H.Use2(x2, H.Pass(null));
                    sum = sum * 5 + H.Use(x1);
                    H.Next();
                }
                catch (E1)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x2);
                }
                H.Next();
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(H.Pass(H.Func()), Array.Find(H.Pairs, H.Find).Item1);
            }
            H.Act();
            object x4 = H.Func();
            object x5 = Array.Find(H.Pairs, H.Find).Item1;
            try
            {
                C11.Touch();
                object x6 = H.Func();
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                Array.Sort(H.Two, H.Cmp);
                try
                {
                    try
                    {
                        try
                        {
                            x5 = H.Make(sum & 63);
                            try
                            {
                                object x7 = H.Make(90);
                                sum = sum * 5 + H.Use(x2);
                                H.Next();
                            }
                            finally
                            {
                                H.Sort();
                                object x8 = H.Pass(x1);
                                sum = sum * 5 + H.Use(x4);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x1);
                                x4 = H.Pass(H.Pass(H.Make(0)));
                            }
                            else
                            {
                                H.Next();
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException) when (H.Use(x5) != 25)
                        {
                            x2 = Array.Find(H.Pairs, H.Find).Item1;
                            sum = sum * 5 + H.Use(x5);
                        }
                        H.Sort();
                    }
                    catch (InvalidOperationException)
                    {
                        for (int i9 = 0; i9 < 3; i9++)
                        {
                            x5 = H.Make(85);
                            try
                            {
                                C5.Touch();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E2)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                throw;
                            }
                            catch (Exception)
                            {
                                object x10 = x5;
                                sum = sum * 5 + H.Use2(H.Func(), x5);
                                sum = sum * 5 + H.Use(x5);
                            }
                            C11.Touch();
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        object x11 = H.Func();
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                    }
                    sum = sum * 5 + H.Use(x1);
                    C13.Touch();
                }
                catch (Exception)
                {
                    x4 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(sum & 63));
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(x2, a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(a0);
                object x3 = H.Make(95);
                try
                {
                    Pair p4 = H.MakePair(H.Make(sum & 63), x1);
                    try
                    {
                        H.Next();
                    }
                    catch (E2)
                    {
                        Pair p5 = H.MakePair(H.Make(sum & 63), p4.B);
                        GC.Collect();
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(x1) != 40)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(p4.B);
                    }
                    x1 = H.Make(sum & 63);
                    C4.Touch();
                }
                catch (Exception) when (H.Use(a0) != 9)
                {
                    try
                    {
                        Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                        object x7 = x3;
                        C13.Touch();
                    }
                    catch (E2)
                    {
                        Pair p8 = H.MakePair(x3, x1);
                        for (int i9 = 0; i9 < 2; i9++)
                        {
                            p8 = H.MakePair(x1, H.Make(sum & 63));
                            for (int i10 = 0; i10 < 3; i10++)
                            {
                                Pair p11 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                                object x12 = a0;
                                x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass((H.Rnd(2) == 0 ? H.Make(91) : H.Make(sum & 63))));
                                H.Sort();
                                x12 = a0;
                            }
                            for (int i13 = 0; i13 < 2; i13++)
                            {
                                a0 = H.Pass(H.Pass(H.Make(sum & 63)));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            H.Sort();
                            H.Direct();
                        }
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(80));
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(x3));
                }
                catch (Exception)
                {
                    x3 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(x1, H.Func());
                    sum = sum * 5 + H.Use(x1);
                }
                GC.WaitForPendingFinalizers();
            }
            Pair p14 = H.MakePair(H.Make(37), a0);
            object x15 = H.Pass(H.Make(sum & 63));
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            x1 = H.Func();
            object x5 = H.Make(34);
            H.Direct();
            try
            {
                Array.Sort(H.Two, H.Cmp);
                x1 = a0;
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(a0, x5);
                        H.Act();
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1) when (H.Use(x3) != 42)
                {
                    x5 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1);
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63)), (H.Rnd(2) == 0 ? H.Make(38) : a0));
                    throw;
                }
                GC.Collect();
            }
            catch (E2)
            {
                try
                {
                    try
                    {
                        x3 = H.Make(sum & 63);
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        a0 = H.Make(sum & 63);
                        object x6 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    }
                    GC.Collect();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use2(H.Make(58), H.Make(sum & 63));
                    try
                    {
                        H.Next();
                        object x7 = H.Make(sum & 63);
                        try
                        {
                            Pair p8 = H.MakePair(H.Pass(H.Make(96)), x1);
                            H.Act();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use2(a0, a0);
                                GC.WaitForPendingFinalizers();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception) when (H.Use(x1) != 44)
                            {
                                sum = sum * 5 + H.Use2(x2, a0);
                                x1 = H.Pass(a0);
                                sum = sum * 5 + H.Use2(H.Make(65), null);
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(a0, H.Make(26));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x5);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        a0 = H.Make(20);
                        try
                        {
                            object x9 = H.Make(42);
                            Pair p10 = H.MakePair(x1, a0);
                            object x11 = H.Make(sum & 63);
                        }
                        catch (E2)
                        {
                            C9.Touch();
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        catch (Exception)
                        {
                            x2 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(29) : H.Func()), H.Pass(H.Make(74)));
                }
                C14.Touch();
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception) when (H.Use(x5) != 7)
            {
                H.Next();
                sum = sum * 5 + H.Use(x5);
            }
            GC.Collect();
            sum = sum * 5 + H.Use(x3);
        }
        sum = sum * 5 + H.Use(x2);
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
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    x1 = H.Make(57);
                    H.Sort();
                }
                finally
                {
                    H.Direct();
                    sum = sum * 5 + H.Use(x2);
                }
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                catch (E1)
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            try
                            {
                                H.Act();
                                H.Next();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(x1, H.Make(37));
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(13) : null), H.Make(sum & 63));
                            }
                            H.Direct();
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                object x6 = H.Pass(x1);
                                H.Act();
                                sum = sum * 5 + H.Use(a0);
                                object x7 = H.Make(sum & 63);
                                H.Next();
                            }
                            GC.Collect();
                            H.Act();
                        }
                        catch (InvalidOperationException) when (H.Use(x1) != 11)
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                            a0 = H.Make(71);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                        x1 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                    }
                    Pair p8 = H.MakePair(H.Pass(H.Func()), x1);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(7)));
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
                sum = sum * 5 + H.Use(x1);
                C11.Touch();
            }
            Pair p9 = H.MakePair(H.Make(69), x2);
            object x10 = H.Make(69);
            object x11 = H.Make(96);
            GC.Collect();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                object x3 = Array.Find(H.Pairs, H.Find).Item1;
                for (int i4 = 0; i4 < 3; i4++)
                {
                    H.Direct();
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                        try
                        {
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (E1)
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(H.Make(75), H.Make(29));
                                sum = sum * 5 + H.Use2(x3, H.Pass(x1));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                                H.Act();
                            }
                            catch (E1)
                            {
                                object x6 = H.Pass(H.Func());
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? x3 : a0));
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x3);
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            x3 = H.Make(sum & 63);
                            H.Act();
                        }
                        catch (InvalidOperationException) when (H.Use(x1) != 56)
                        {
                            sum = sum * 5 + H.Use(a0);
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        a0 = H.Make(sum & 63);
                    }
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
            }
            Array.Sort(H.Two, H.Cmp);
            Pair p7 = H.MakePair(H.Make(sum & 63), a0);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(H.Func(), H.Func());
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Make(sum & 63);
            object x4 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Pass(H.Make(12)))));
            for (int i5 = 0; i5 < 2; i5++)
            {
                Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                x4 = H.Make(65);
                try
                {
                    H.Direct();
                    x3 = H.Pass(H.Make(21));
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        sum = sum * 5 + H.Use(a0);
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            x4 = H.Make(sum & 63);
                            H.Next();
                        }
                        catch (E1)
                        {
                            H.Direct();
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (InvalidOperationException) when (H.Use(x4) != 60)
                            {
                                Pair p8 = H.MakePair(H.Make(67), a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x4);
                        }
                        H.Next();
                    }
                    H.Act();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(x3);
                    object x9 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(15))) : H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(54) : H.Make(sum & 63)));
                }
                catch (Exception)
                {
                    object x10 = H.Func();
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            H.Direct();
                            H.Next();
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x3);
                            sum = sum * 5 + H.Use(x3);
                        }
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x4);
                    }
                    else
                    {
                        object x11 = H.Pass(H.Func());
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Func(), null);
                        object x12 = H.Pass(H.Make(12));
                        H.Next();
                        H.Sort();
                    }
                    catch (E2) when (H.Use(x4) != 37)
                    {
                        object x13 = H.Make(97);
                        x1 = H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : Array.Find(H.Pairs, H.Find).Item1));
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    GC.WaitForPendingFinalizers();
                    H.Act();
                    object x14 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : H.Pass(x4));
                }
                else
                {
                    object x15 = a0;
                    object x16 = (H.Rnd(2) == 0 ? H.Pass(H.Make(8)) : H.Make(sum & 63));
                }
            }
            Pair p17 = H.MakePair(H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(65)))), x1);
            x4 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                a0 = H.Make(58);
                GC.Collect();
                a0 = a0;
                return sum;
            }
            try
            {
                for (int i3 = 0; i3 < 2; i3++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(a0);
                        break;
                    }
                    else
                    {
                        for (int i4 = 0; i4 < 3; i4++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                C8.Touch();
                            }
                            catch (E2)
                            {
                                object x5 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(a0, x1);
                            }
                            H.Next();
                            object x6 = H.Make(11);
                            try
                            {
                                x6 = H.Make(sum & 63);
                                GC.Collect();
                            }
                            finally
                            {
                                object x7 = H.Pass(a0);
                                x7 = H.Make(36);
                                sum = sum * 5 + H.Use(x6);
                            }
                        }
                    }
                    a0 = a0;
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        try
                        {
                            try
                            {
                                object x9 = H.Func();
                                Array.Sort(H.Two, H.Cmp);
                                H.Act();
                                GC.WaitForPendingFinalizers();
                            }
                            catch (InvalidOperationException)
                            {
                                C4.Touch();
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Direct();
                            }
                            else
                            {
                                Pair p10 = H.MakePair(H.Make(sum & 63), x1);
                                Pair p11 = H.MakePair(H.Make(sum & 63), a0);
                            }
                            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                            throw;
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                        C8.Touch();
                        C11.Touch();
                    }
                    sum = sum * 5 + H.Use(x1);
                    a0 = H.Make(sum & 63);
                }
                C7.Touch();
            }
            finally
            {
                object x12 = H.Make(90);
                object x13 = H.Pass(H.Pass(x12));
                sum = sum * 5 + H.Use2(H.Pass(x1), x1);
            }
            H.Next();
            sum = sum * 5 + H.Use(a0);
            x1 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass(H.Make(sum & 63)));
            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(4));
            object x14 = a0;
            C3.Touch();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            GC.Collect();
            sum = sum * 5 + H.Use(a0);
            if (H.Rnd(2) == 0)
            {
                a0 = x1;
            }
            sum = sum * 5 + H.Use2(x1, null);
            Array.Sort(H.Two, H.Cmp);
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
            try
            {
                x1 = H.Make(sum & 63);
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    GC.Collect();
                    object x4 = H.Pass(H.Make(sum & 63));
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2)
                {
                    try
                    {
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Func()), H.Make(sum & 63));
                    }
                    catch (InvalidOperationException)
                    {
                        a0 = x1;
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(x1) != 25)
                    {
                        H.Direct();
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            object x6 = H.Func();
                            sum = sum * 5 + H.Use(x1);
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    GC.Collect();
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            C13.Touch();
                        }
                        finally
                        {
                            a0 = H.Func();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Sort();
                        GC.WaitForPendingFinalizers();
                        try
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                sum = sum * 5 + H.Use(x1);
                                C9.Touch();
                                Pair p9 = H.MakePair(x2, a0);
                                x1 = H.Pass(H.Make(sum & 63));
                            }
                            H.Next();
                        }
                        catch (E2) when (H.Use(a0) != 12)
                        {
                            for (int i10 = 0; i10 < 2; i10++)
                            {
                                H.Next();
                                GC.Collect();
                                Pair p11 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), x2);
                                x1 = H.Make(18);
                                sum = sum * 5 + H.Use(x2);
                            }
                            try
                            {
                                object x12 = H.Make(17);
                            }
                            catch (E1) when (H.Use(x1) != 7)
                            {
                                object x13 = H.Make(87);
                                Pair p14 = H.MakePair(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use2(H.Make(48), x2);
                            }
                            C3.Touch();
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        catch (Exception)
                        {
                            Pair p15 = H.MakePair(a0, a0);
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(a0, x2);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
            }
            catch (Exception) when (H.Use(x1) != 19)
            {
                a0 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(a0);
            }
            H.Direct();
            Pair p16 = H.MakePair(x2, x2);
            x1 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
            p16 = H.MakePair(a0, H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            try
            {
                object x5 = H.Make(24);
                sum = sum * 5 + H.Use2(H.Func(), H.Make(45));
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                sum = sum * 5 + H.Use2(H.Make(44), H.Make(30));
                if (H.Rnd(3) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        x3 = H.Make(5);
                    }
                }
                else
                {
                    sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? H.Pass(Array.Find(H.Pairs, H.Find).Item1) : (H.Rnd(2) == 0 ? H.Make(80) : H.Make(sum & 63))));
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        H.Sort();
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1)
                        {
                            x3 = x3;
                            x3 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(x2, H.Make(34));
                        }
                    }
                }
                sum = sum * 5 + H.Use(x2);
            }
            C5.Touch();
            try
            {
                try
                {
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (E2)
                        {
                            object x8 = H.Func();
                            sum = sum * 5 + H.Use(x8);
                            sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? null : H.Pass(H.Make(sum & 63))));
                        }
                        catch (Exception) when (H.Use(x3) != 11)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(H.Pass(H.Func())));
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use(x2);
                            }
                            finally
                            {
                                Pair p9 = H.MakePair(H.Make(sum & 63), x2);
                                H.Act();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            H.Direct();
                            object x10 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        x2 = (H.Rnd(2) == 0 ? H.Func() : x1);
                        a0 = a0;
                        sum = sum * 5 + H.Use(x2);
                    }
                    Pair p11 = H.MakePair(H.Pass((H.Rnd(2) == 0 ? H.Func() : H.Make(92))), x3);
                    H.Direct();
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(72)));
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
                Array.Sort(H.Two, H.Cmp);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1) when (H.Use(x2) != 13)
            {
                H.Next();
                sum = sum * 5 + H.Use(x3);
                throw;
            }
            catch (Exception)
            {
                object x12 = H.Make(51);
                sum = sum * 5 + H.Use(x1);
            }
            GC.WaitForPendingFinalizers();
            H.Direct();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            C9.Touch();
            try
            {
                H.Direct();
                sum = sum * 5 + H.Use2(x3, H.Func());
                H.Next();
            }
            catch (Exception) when (H.Use(x3) != 45)
            {
                try
                {
                    try
                    {
                        x1 = H.Make(sum & 63);
                        Pair p5 = H.MakePair(H.Make(67), x1);
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1)
                    {
                        H.Next();
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                                sum = sum * 5 + H.Use2(x3, x2);
                            }
                            finally
                            {
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x3, H.Pass(H.Make(sum & 63)));
                            }
                            GC.Collect();
                            H.Next();
                            C3.Touch();
                            H.Direct();
                        }
                        finally
                        {
                            try
                            {
                                object x6 = H.Make(59);
                                x1 = H.Func();
                            }
                            catch (InvalidOperationException)
                            {
                                object x7 = x1;
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception) when (H.Use(x3) != 36)
                            {
                                x2 = (H.Rnd(2) == 0 ? H.Pass(null) : H.Pass(H.Make(78)));
                                Pair p8 = H.MakePair(H.Pass(H.Make(sum & 63)), x2);
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                x1 = H.Pass((H.Rnd(2) == 0 ? H.Make(32) : (H.Rnd(2) == 0 ? H.Make(46) : H.Make(sum & 63))));
                                sum = sum * 5 + H.Use(x3);
                                throw;
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Sort();
                    Pair p9 = H.MakePair(H.Make(sum & 63), x2);
                    H.Next();
                    H.Direct();
                }
                catch (InvalidOperationException)
                {
                    object x10 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    H.Sort();
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(24));
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use(x3);
            }
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x2);
            object x11 = H.Pass(H.Pass(x2));
        }
        sum = sum * 5 + H.Use(a0);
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
                if (H.Rnd(2) == 0)
                {
                    object x4 = H.Make(51);
                    try
                    {
                        try
                        {
                            H.Act();
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(26) : H.Pass(H.Pass(H.Make(1)))), H.Make(42));
                            x2 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(63) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : a0)), H.Func());
                            if (H.Rnd(3) == 0)
                            {
                                object x5 = Array.Find(H.Pairs, H.Find).Item1;
                                object x6 = H.Make(82);
                                break;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x2);
                            }
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        catch (Exception) when (H.Use(x1) != 17)
                        {
                            Pair p7 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                            try
                            {
                                sum = sum * 5 + H.Use(p7.A);
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                H.Act();
                            }
                            catch (E1)
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), p7.B);
                                sum = sum * 5 + H.Use(p7.B);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x2);
                        }
                        GC.Collect();
                    }
                    catch (E2)
                    {
                        x1 = H.Make(54);
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(x2);
                    }
                    object x9 = H.Pass(H.Make(21));
                }
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
            }
            sum = sum * 5 + H.Use(x2);
            object x10 = H.Pass(H.Make(sum & 63));
            Array.Sort(H.Two, H.Cmp);
            H.Sort();
            GC.Collect();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Act();
            sum = sum * 5 + H.Use(x3);
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x1);
            Pair p5 = H.MakePair(H.Func(), a0);
            for (int i6 = 0; i6 < 2; i6++)
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        GC.Collect();
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            try
                            {
                                H.Direct();
                                H.Act();
                                p5 = H.MakePair(x1, x3);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Direct();
                            Pair p9 = H.MakePair(H.Make(25), p5.B);
                            x1 = null;
                            GC.WaitForPendingFinalizers();
                        }
                    }
                    H.Next();
                }
                catch (InvalidOperationException)
                {
                    if (H.Rnd(3) == 0)
                    {
                        x1 = H.Pass(H.Pass(H.Func()));
                        for (int i10 = 0; i10 < 2; i10++)
                        {
                            try
                            {
                                GC.Collect();
                                object x11 = Array.Find(H.Pairs, H.Find).Item1;
                                Pair p12 = H.MakePair(H.Make(sum & 63), x11);
                                H.Direct();
                            }
                            finally
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x3, H.Make(87));
                            }
                            GC.Collect();
                            object x13 = x1;
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                            H.Direct();
                        }
                        x3 = H.Make(sum & 63);
                        continue;
                    }
                    C8.Touch();
                    sum = sum * 5 + H.Use(p5.B);
                    throw;
                }
                H.Direct();
                GC.WaitForPendingFinalizers();
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            x1 = H.Make(sum & 63);
            try
            {
                sum = sum * 5 + H.Use2(H.Make(97), H.Make(37));
                a0 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
            }
            finally
            {
                H.Next();
                try
                {
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        sum = sum * 5 + H.Use2(null, H.Make(sum & 63));
                        C7.Touch();
                        object x4 = H.Make(sum & 63);
                        try
                        {
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Direct();
                                Array.Sort(H.Two, H.Cmp);
                                H.Next();
                            }
                            H.Act();
                            a0 = H.Make(66);
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(x4);
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                    }
                    object x6 = H.Pass(H.Make(53));
                    GC.WaitForPendingFinalizers();
                }
                catch (InvalidOperationException)
                {
                    H.Next();
                    sum = sum * 5 + H.Use2(null, H.Make(sum & 63));
                }
                catch (Exception)
                {
                    GC.Collect();
                    H.Sort();
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                sum = sum * 5 + H.Use(a0);
            }
            H.Direct();
            object x7 = H.Make(87);
            object x8 = H.Pass(H.Pass(a0));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                object x5 = x2;
                sum = sum * 5 + H.Use(a0);
                try
                {
                    object x6 = a0;
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(x1);
                    try
                    {
                        GC.Collect();
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use2(H.Make(49), H.Func());
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x1);
                    }
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                    throw;
                }
                H.Direct();
            }
            C3.Touch();
            object x7 = H.Make(sum & 63);
            H.Next();
            sum = sum * 5 + H.Use(x7);
            if (H.Rnd(2) == 0)
            {
                object x8 = H.Make(42);
                for (int i9 = 0; i9 < 2; i9++)
                {
                    GC.WaitForPendingFinalizers();
                    x7 = H.Pass(H.Make(24));
                    if (H.Rnd(3) == 0)
                    {
                        H.Direct();
                        if (H.Rnd(3) == 0)
                        {
                            H.Next();
                            continue;
                        }
                        object x10 = H.Make(52);
                        return sum;
                    }
                    else
                    {
                        try
                        {
                            H.Act();
                            object x11 = x8;
                            sum = sum * 5 + H.Use2(H.Pass(x7), H.Make(45));
                            H.Sort();
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(a0);
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(68));
                        }
                        x1 = H.Make(sum & 63);
                    }
                }
                sum = sum * 5 + H.Use(x8);
            }
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Pass(null);
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        x1 = H.Make(sum & 63);
                        C1.Touch();
                    }
                }
            }
            Pair p4 = H.MakePair(H.Func(), x3);
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                    continue;
                }
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(x3);
                }
                H.Sort();
                try
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(65));
                    a0 = H.Pass(H.Make(sum & 63));
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(27));
                        try
                        {
                            sum = sum * 5 + H.Use2(x3, H.Pass(H.Make(1)));
                            H.Next();
                        }
                        catch (E1) when (H.Use(x3) != 42)
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                object x7 = H.Make(sum & 63);
                                a0 = H.Make(sum & 63);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            H.Next();
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use2(x1, H.Make(0));
                        }
                        H.Act();
                        H.Act();
                        C4.Touch();
                    }
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(p4.B);
                }
                H.Act();
                break;
            }
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Pair p4 = H.MakePair(H.Make(sum & 63), x1);
            object x5 = H.Make(63);
            try
            {
                try
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        object x7 = H.Pass(x1);
                        sum = sum * 5 + H.Use(p4.B);
                    }
                    GC.WaitForPendingFinalizers();
                }
                catch (E1)
                {
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        Pair p9 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
                        a0 = H.Make(89);
                    }
                    x2 = a0;
                    sum = sum * 5 + H.Use(p4.B);
                }
                C11.Touch();
            }
            catch (E2)
            {
                x2 = H.Make(sum & 63);
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(x5, H.Make(13));
                        x5 = x2;
                        object x10 = H.Pass(H.Make(sum & 63));
                        H.Direct();
                    }
                    catch (Exception)
                    {
                        x1 = Array.Find(H.Pairs, H.Find).Item1;
                        try
                        {
                            sum = sum * 5 + H.Use2(a0, H.Func());
                            Pair p11 = H.MakePair(x1, x5);
                            x1 = H.Pass(H.Make(8));
                        }
                        catch (E1)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Pass(p4.A) : Array.Find(H.Pairs, H.Find).Item1));
                                p4 = H.MakePair(x2, p4.B);
                                H.Sort();
                            }
                            finally
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Next();
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use2(x5, H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            x1 = Array.Find(H.Pairs, H.Find).Item1;
                            x2 = H.Pass(H.Make(11));
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    C1.Touch();
                    Array.Sort(H.Two, H.Cmp);
                    H.Direct();
                }
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(75));
                throw;
            }
            object x12 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Func());
        }
        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(H.Make(68), x1);
            H.Act();
            H.Sort();
            try
            {
                object x4 = H.Make(44);
                object x5 = Array.Find(H.Pairs, H.Find).Item1;
            }
            finally
            {
                if (H.Rnd(3) == 0)
                {
                    H.Direct();
                    x1 = H.Func();
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        H.Act();
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            sum = sum * 5 + H.Use(x1);
                            Pair p8 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                            H.Next();
                            x1 = H.Pass(H.Make(sum & 63));
                        }
                        GC.Collect();
                    }
                }
                sum = sum * 5 + H.Use(a0);
            }
            H.Act();
            sum = sum * 5 + H.Use2(x1, H.Pass(x1));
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
            x1 = H.Pass(H.Make(sum & 63));
            a0 = H.Func();
            object x4 = H.Pass(H.Make(sum & 63));
            if (H.Rnd(3) == 0)
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            try
                            {
                                C1.Touch();
                                GC.Collect();
                            }
                            catch (E2)
                            {
                                C14.Touch();
                                a0 = H.Make(2);
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        else
                        {
                            object x7 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        a0 = H.Make(38);
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x2);
                    }
                    x4 = x1;
                    x1 = H.Make(18);
                    H.Next();
                }
                H.Next();
                try
                {
                    object x8 = x2;
                    sum = sum * 5 + H.Use2(H.Func(), H.Func());
                    if (H.Rnd(3) == 0)
                    {
                        object x9 = H.Make(sum & 63);
                    }
                }
                finally
                {
                    try
                    {
                        try
                        {
                            try
                            {
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                                x4 = (H.Rnd(2) == 0 ? H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63))) : H.Func());
                                GC.WaitForPendingFinalizers();
                            }
                            catch (E2) when (H.Use(x4) != 19)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
                            }
                            try
                            {
                                x1 = H.Make(97);
                                C7.Touch();
                            }
                            catch (E2)
                            {
                                object x10 = a0;
                                object x11 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : H.Make(45));
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                            C14.Touch();
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use(x4);
                            object x12 = H.Make(91);
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(7)), H.Func());
                        }
                        GC.WaitForPendingFinalizers();
                        H.Act();
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use(x2);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x2);
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? a0 : H.Make(sum & 63)), H.Make(14));
                }
                H.Next();
            }
            else
            {
                object x13 = H.Make(sum & 63);
            }
            object x14 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(x1);
                    continue;
                }
                else
                {
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                }
            }
            object x4 = H.Make(sum & 63);
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use2(x4, H.Pass(H.Make(sum & 63)));
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.Collect();
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            sum = sum * 5 + H.Use2(H.Pass(x2), H.Func());
            x1 = H.Make(84);
            try
            {
                sum = sum * 5 + H.Use(x3);
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x1);
                        }
                        else
                        {
                            if (H.Rnd(2) == 0)
                            {
                                x1 = H.Make(sum & 63);
                                continue;
                            }
                            else
                            {
                                Pair p5 = H.MakePair(H.Make(80), x3);
                                H.Next();
                            }
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(18)), H.Make(56));
                        }
                        H.Next();
                    }
                    catch (InvalidOperationException)
                    {
                        x2 = H.Make(22);
                        sum = sum * 5 + H.Use2(H.Make(19), (H.Rnd(2) == 0 ? H.Make(31) : Array.Find(H.Pairs, H.Find).Item1));
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                    break;
                }
                else
                {
                    Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                }
                GC.WaitForPendingFinalizers();
                H.Next();
            }
            catch (E2)
            {
                object x7 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(x1, x1);
                throw;
            }
            H.Direct();
            H.Direct();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(a0);
                }
            }
            finally
            {
                sum = sum * 5 + H.Use2(null, H.Pass(H.Func()));
                GC.Collect();
                sum = sum * 5 + H.Use2(H.Func(), a0);
            }
            H.Act();
            H.Sort();
            try
            {
                GC.WaitForPendingFinalizers();
            }
            catch (E2) when (H.Use(x1) != 31)
            {
                try
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use(a0);
                    GC.Collect();
                    C1.Touch();
                }
                catch (E2)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(x1, H.Func());
                    throw;
                }
                catch (Exception)
                {
                    Pair p3 = H.MakePair(x1, a0);
                    sum = sum * 5 + H.Use2(H.Make(55), H.Make(71));
                    sum = sum * 5 + H.Use(a0);
                }
                for (int i4 = 0; i4 < 2; i4++)
                {
                    object x5 = H.Make(sum & 63);
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                sum = sum * 5 + H.Use2(a0, x5);
                                object x7 = H.Pass(a0);
                            }
                            object x8 = Array.Find(H.Pairs, H.Find).Item1;
                            GC.WaitForPendingFinalizers();
                        }
                        catch (Exception)
                        {
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                                x1 = H.Pass(H.Func());
                                sum = sum * 5 + H.Use(a0);
                                object x10 = x1;
                            }
                            for (int i11 = 0; i11 < 2; i11++)
                            {
                                Pair p12 = H.MakePair(H.Pass(H.Make(91)), a0);
                                H.Next();
                                a0 = H.Func();
                                Array.Sort(H.Two, H.Cmp);
                                GC.Collect();
                            }
                            sum = sum * 5 + H.Use(x5);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    object x13 = H.Make(sum & 63);
                    H.Act();
                    object x14 = x1;
                }
                sum = sum * 5 + H.Use2(x1, a0);
            }
            H.Sort();
            H.Direct();
            sum = sum * 5 + H.Use(x1);
            GC.Collect();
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
            if (H.Rnd(2) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
                Pair p4 = H.MakePair(H.Make(sum & 63), a0);
            }
            sum = sum * 5 + H.Use(x1);
            try
            {
                object x5 = (H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? x1 : H.Make(93)));
            }
            catch (InvalidOperationException)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x2);
            }
            try
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : x2), Array.Find(H.Pairs, H.Find).Item1);
                    x2 = H.Make(sum & 63);
                    break;
                }
                else
                {
                    object x6 = H.Func();
                    sum = sum * 5 + H.Use(x2);
                }
                for (int i7 = 0; i7 < 2; i7++)
                {
                    Pair p8 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
                    object x9 = H.Pass(H.Make(23));
                    Pair p10 = H.MakePair(H.Make(sum & 63), x2);
                    Array.Sort(H.Two, H.Cmp);
                }
                a0 = H.Pass(H.Pass(H.Pass(H.Make(sum & 63))));
                H.Next();
            }
            finally
            {
                Pair p11 = H.MakePair(H.Make(sum & 63), a0);
                object x12 = (H.Rnd(2) == 0 ? H.Make(40) : H.Make(70));
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            H.Direct();
            object x13 = H.Make(26);
            H.Act();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                try
                {
                    try
                    {
                        Pair p5 = H.MakePair(null, x1);
                        p5 = H.MakePair(x1, x2);
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(78));
                    }
                    catch (E2) when (H.Use(x2) != 45)
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            H.Act();
                            if (H.Rnd(2) == 0)
                            {
                                object x7 = H.Make(26);
                                break;
                            }
                            Pair p8 = H.MakePair(x1, x2);
                        }
                        object x9 = H.Pass(H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(H.Make(62), a0);
                    }
                    H.Direct();
                    GC.WaitForPendingFinalizers();
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        GC.Collect();
                    }
                    finally
                    {
                        try
                        {
                            try
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(x1, H.Make(83));
                            }
                            catch (Exception)
                            {
                                C9.Touch();
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.Collect();
                        }
                        finally
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Direct();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            for (int i10 = 0; i10 < 2; i10++)
                            {
                                object x11 = H.Func();
                                x1 = H.Make(sum & 63);
                                x1 = H.Pass(H.Make(29));
                            }
                            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Direct();
                }
                catch (InvalidOperationException)
                {
                    H.Sort();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    try
                    {
                        for (int i12 = 0; i12 < 3; i12++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                                H.Act();
                            }
                            catch (E1)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                            }
                            catch (Exception)
                            {
                                H.Direct();
                                H.Next();
                                sum = sum * 5 + H.Use(x2);
                            }
                            GC.Collect();
                        }
                        Array.Sort(H.Two, H.Cmp);
                        C8.Touch();
                    }
                    catch (E1) when (H.Use(a0) != 50)
                    {
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    H.Next();
                    x2 = H.Pass(H.Make(0));
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Func() : H.Make(79)));
                object x13 = H.Make(sum & 63);
                H.Act();
            }
            H.Next();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(a0);
            object x14 = Array.Find(H.Pairs, H.Find).Item1;
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(x1, x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                object x5 = H.Make(60);
            }
            GC.Collect();
            for (int i6 = 0; i6 < 3; i6++)
            {
                try
                {
                    sum = sum * 5 + H.Use2(x1, x3);
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        sum = sum * 5 + H.Use(x3);
                        Pair p8 = H.MakePair(a0, x2);
                    }
                }
                catch (E2)
                {
                    H.Next();
                    C11.Touch();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use2(x1, H.Make(68));
                    sum = sum * 5 + H.Use(x1);
                }
                H.Direct();
            }
            for (int i9 = 0; i9 < 3; i9++)
            {
                object x10 = H.Make(sum & 63);
                for (int i11 = 0; i11 < 2; i11++)
                {
                    Pair p12 = H.MakePair(H.Make(64), x2);
                    x10 = H.Make(sum & 63);
                }
                object x13 = x1;
                sum = sum * 5 + H.Use(x10);
                sum = sum * 5 + H.Use2(H.Func(), x10);
            }
            x2 = H.Make(sum & 63);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(H.Pass(x2), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            C9.Touch();
            try
            {
                sum = sum * 5 + H.Use(a0);
                try
                {
                    try
                    {
                        GC.Collect();
                        if (H.Rnd(3) == 0)
                        {
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                x2 = x1;
                                Pair p6 = H.MakePair(x2, x2);
                                object x7 = H.Pass(H.Make(sum & 63));
                                H.Act();
                            }
                            break;
                        }
                        H.Next();
                    }
                    finally
                    {
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), x3);
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                H.Next();
                                object x9 = H.Make(sum & 63);
                                a0 = H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(72)));
                                H.Next();
                                object x10 = H.Pass(H.Make(sum & 63));
                            }
                            H.Next();
                        }
                        finally
                        {
                            for (int i11 = 0; i11 < 3; i11++)
                            {
                                object x12 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass(H.Make(sum & 63)));
                                H.Direct();
                                sum = sum * 5 + H.Use2(H.Make(9), H.Make(36));
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        C7.Touch();
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                    GC.WaitForPendingFinalizers();
                    H.Direct();
                    H.Next();
                }
                catch (InvalidOperationException) when (H.Use(a0) != 14)
                {
                    sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                    x2 = H.Make(20);
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception) when (H.Use(x1) != 56)
                {
                    Pair p13 = H.MakePair(H.Make(4), x3);
                    x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                object x14 = H.Make(sum & 63);
                GC.Collect();
            }
            finally
            {
                object x15 = x2;
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass((H.Rnd(2) == 0 ? H.Make(83) : H.Make(sum & 63)))));
            }
            H.Act();
            sum = sum * 5 + H.Use(x3);
            Pair p16 = H.MakePair(H.Make(84), x2);
            x1 = H.Pass(H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F36(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            x2 = H.Make(sum & 63);
            Pair p5 = H.MakePair(H.Make(39), x2);
            try
            {
                H.Next();
                C4.Touch();
            }
            catch (E1) when (H.Use(x1) != 2)
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            try
                            {
                                Pair p8 = H.MakePair(H.Pass(H.Pass(H.Pass(H.Make(90)))), x3);
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use2(a0, a0);
                            }
                            catch (Exception)
                            {
                                x1 = H.Make(4);
                                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                            }
                            object x9 = H.Make(sum & 63);
                            try
                            {
                                sum = sum * 5 + H.Use2(p5.B, H.Make(sum & 63));
                            }
                            finally
                            {
                                object x10 = x2;
                                object x11 = H.Make(36);
                                sum = sum * 5 + H.Use(x9);
                            }
                            x3 = H.Make(sum & 63);
                        }
                        H.Next();
                    }
                    catch (E2)
                    {
                        x1 = null;
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(null));
                        sum = sum * 5 + H.Use2(H.Make(61), H.Make(12));
                    }
                    GC.Collect();
                    H.Direct();
                    object x12 = H.Make(sum & 63);
                    object x13 = H.Make(sum & 63);
                }
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            }
            Array.Sort(H.Two, H.Cmp);
            H.Next();
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use2(x2, H.Pass(H.Make(28)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        x2 = H.Make(sum & 63);
                        x2 = H.Make(sum & 63);
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            H.Next();
                            object x6 = H.Make(52);
                        }
                    }
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Direct();
                                a0 = H.Make(49);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            x1 = a0;
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(1));
                            break;
                        }
                        x2 = H.Pass(null);
                    }
                }
                catch (Exception) when (H.Use(a0) != 49)
                {
                    object x7 = x1;
                    sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(40) : H.Make(sum & 63)));
                }
                H.Direct();
                Array.Sort(H.Two, H.Cmp);
                Array.Sort(H.Two, H.Cmp);
            }
            object x8 = (H.Rnd(2) == 0 ? H.Pass(H.Func()) : a0);
            Pair p9 = H.MakePair(H.Pass(H.Pass(x2)), x8);
            x1 = H.Make(43);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(a0);
            if (H.Rnd(2) == 0)
            {
                x1 = H.Make(7);
                try
                {
                    try
                    {
                        H.Sort();
                        H.Direct();
                    }
                    catch (E2)
                    {
                        for (int i3 = 0; i3 < 3; i3++)
                        {
                            try
                            {
                                Pair p4 = H.MakePair(H.Make(sum & 63), x1);
                            }
                            catch (E1) when (H.Use(x1) != 25)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? a0 : H.Make(sum & 63)));
                            }
                            H.Next();
                            GC.Collect();
                            x1 = H.Make(99);
                        }
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    H.Act();
                    try
                    {
                        try
                        {
                            object x5 = H.Pass(H.Pass(x1));
                            object x6 = (H.Rnd(2) == 0 ? H.Make(78) : H.Func());
                            x1 = x1;
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(84)), x1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            object x7 = (H.Rnd(2) == 0 ? H.Make(58) : H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        H.Next();
                        a0 = H.Pass(H.Func());
                        GC.Collect();
                    }
                    finally
                    {
                        Pair p8 = H.MakePair(H.Pass(H.Pass(H.Make(86))), a0);
                        sum = sum * 5 + H.Use(a0);
                    }
                    C1.Touch();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use2(a0, H.Func());
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception) when (H.Use(a0) != 16)
                {
                    sum = sum * 5 + H.Use(x1);
                    Pair p9 = H.MakePair(H.Make(sum & 63), x1);
                    sum = sum * 5 + H.Use2(H.Make(95), (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(12)));
                }
                Array.Sort(H.Two, H.Cmp);
                x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func());
            }
            object x10 = H.Func();
            GC.Collect();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                H.Next();
                if (H.Rnd(2) == 0)
                {
                    object x4 = H.Func();
                }
                else
                {
                    sum = sum * 5 + H.Use(x1);
                }
                sum = sum * 5 + H.Use2(x2, H.Pass(a0));
            }
            catch (InvalidOperationException)
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    H.Next();
                    object x6 = H.Make(39);
                    sum = sum * 5 + H.Use2(H.Make(17), x2);
                    C10.Touch();
                }
                object x7 = H.Make(95);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), H.Pass(H.Make(sum & 63)));
            }
            GC.Collect();
            Pair p8 = H.MakePair((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)), a0);
            if (H.Rnd(2) == 0)
            {
                object x9 = H.Make(0);
                try
                {
                    object x10 = H.Make(sum & 63);
                }
                catch (Exception)
                {
                    H.Sort();
                    sum = sum * 5 + H.Use(p8.A);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
            }
            else
            {
                a0 = H.Func();
            }
            H.Direct();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                sum = sum * 5 + H.Use(a0);
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    H.Next();
                }
                catch (Exception)
                {
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        a0 = H.Pass(H.Make(95));
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            object x5 = x1;
                            H.Next();
                        }
                        catch (E2)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(x1, H.Make(67));
                        }
                        catch (Exception) when (H.Use(x1) != 39)
                        {
                            sum = sum * 5 + H.Use(x1);
                            H.Direct();
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.WaitForPendingFinalizers();
                    }
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                a0 = H.Func();
                x1 = H.Pass(H.Pass(Array.Find(H.Pairs, H.Find).Item1));
            }
            H.Next();
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(H.Pass(H.Make(54)), H.Make(74));
            if (H.Rnd(3) == 0)
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        H.Next();
                    }
                    catch (E2)
                    {
                        Pair p6 = H.MakePair(x1, a0);
                        sum = sum * 5 + H.Use2(x1, H.Make(47));
                    }
                    H.Direct();
                    C13.Touch();
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use(x1);
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                H.Act();
                continue;
            }
            else
            {
                sum = sum * 5 + H.Use(x1);
                object x7 = x1;
            }
            H.Next();
            H.Next();
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Make(86));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                Pair p4 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                sum = sum * 5 + H.Use2(H.Make(11), x1);
                for (int i5 = 0; i5 < 2; i5++)
                {
                    GC.Collect();
                    sum = sum * 5 + H.Use2(a0, H.Make(29));
                    Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                }
            }
            object x7 = a0;
            try
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x7);
                    break;
                }
                else
                {
                    Array.Sort(H.Two, H.Cmp);
                }
                Pair p8 = H.MakePair(H.Make(51), a0);
                H.Direct();
            }
            finally
            {
                if (H.Rnd(2) == 0)
                {
                    for (int i9 = 0; i9 < 2; i9++)
                    {
                        H.Next();
                        x1 = H.Make(89);
                        x1 = H.Func();
                        H.Sort();
                        Array.Sort(H.Two, H.Cmp);
                    }
                }
                else
                {
                    sum = sum * 5 + H.Use2(x7, H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))));
                }
                sum = sum * 5 + H.Use(x7);
            }
            sum = sum * 5 + H.Use(x1);
            x1 = H.Func();
        }
        sum = sum * 5 + H.Use2(H.Make(29), x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                object x4 = H.Make(54);
                return sum;
            }
            else
            {
                object x5 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass(H.Make(sum & 63)));
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(x1);
                    x2 = H.Make(0);
                }
            }
            try
            {
                for (int i6 = 0; i6 < 2; i6++)
                {
                    try
                    {
                        object x7 = (H.Rnd(2) == 0 ? H.Make(99) : H.Pass((H.Rnd(2) == 0 ? H.Make(46) : H.Make(78))));
                        object x8 = H.Make(sum & 63);
                        H.Next();
                    }
                    catch (Exception) when (H.Use(a0) != 59)
                    {
                        for (int i9 = 0; i9 < 2; i9++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                sum = sum * 5 + H.Use(a0);
                                GC.Collect();
                            }
                            catch (E2)
                            {
                                x1 = H.Make(sum & 63);
                                x2 = H.Make(94);
                                sum = sum * 5 + H.Use2(a0, H.Func());
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x2, H.Make(27));
                                H.Direct();
                            }
                            finally
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.WaitForPendingFinalizers();
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                H.Act();
                                break;
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        a0 = (H.Rnd(2) == 0 ? H.Make(8) : (H.Rnd(2) == 0 ? H.Make(3) : H.Func()));
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Next();
                    Pair p10 = H.MakePair(H.Make(0), a0);
                    Pair p11 = H.MakePair(p10.A, a0);
                    object x12 = H.Make(17);
                }
                H.Next();
            }
            finally
            {
                object x13 = x2;
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            Pair p14 = H.MakePair(a0, x2);
            sum = sum * 5 + H.Use(a0);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                x2 = H.Make(sum & 63);
                object x5 = H.Make(50);
                try
                {
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        x2 = H.Pass(H.Make(sum & 63));
                        Pair p7 = H.MakePair(H.Make(77), x1);
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Pair p8 = H.MakePair(H.Pass(H.Make(96)), x2);
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use(p7.B);
                            }
                            catch (Exception) when (H.Use(x2) != 58)
                            {
                                a0 = x1;
                                sum = sum * 5 + H.Use(x3);
                            }
                            H.Direct();
                            break;
                        }
                        Pair p9 = H.MakePair(H.Pass(H.Func()), x2);
                        x5 = (H.Rnd(2) == 0 ? H.Make(61) : H.Make(15));
                    }
                    x1 = H.Make(sum & 63);
                    Array.Sort(H.Two, H.Cmp);
                }
                finally
                {
                    sum = sum * 5 + H.Use(x3);
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            Pair p10 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x5);
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : a0)), (H.Rnd(2) == 0 ? H.Make(74) : H.Make(sum & 63)));
                            sum = sum * 5 + H.Use2(x3, H.Func());
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x3);
                            object x11 = H.Make(77);
                            sum = sum * 5 + H.Use(x5);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    else
                    {
                        x5 = H.Make(79);
                        H.Direct();
                    }
                    sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Make(sum & 63));
                }
                GC.Collect();
            }
            catch (E1)
            {
                x3 = H.Make(65);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(59));
            }
            H.Sort();
            object x12 = H.Func();
            sum = sum * 5 + H.Use2(x12, H.Func());
            Array.Sort(H.Two, H.Cmp);
            GC.Collect();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(H.Func(), x1);
            try
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    object x5 = H.Make(sum & 63);
                    Pair p6 = H.MakePair(H.Pass(H.Make(31)), a0);
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        object x8 = x5;
                        p6 = H.MakePair(x1, H.Make(sum & 63));
                        try
                        {
                            try
                            {
                                H.Next();
                                object x9 = x8;
                            }
                            catch (E2)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception) when (H.Use(x1) != 58)
                            {
                                sum = sum * 5 + H.Use2(p3.A, null);
                                C11.Touch();
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(79) : H.Func()), H.Make(11));
                            }
                            H.Next();
                            C13.Touch();
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E1)
                        {
                            x8 = x1;
                            sum = sum * 5 + H.Use2(H.Pass(a0), H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            GC.Collect();
                            object x10 = H.Make(81);
                            sum = sum * 5 + H.Use(x1);
                        }
                        sum = sum * 5 + H.Use(x1);
                        a0 = H.Make(10);
                    }
                    Pair p11 = H.MakePair((H.Rnd(2) == 0 ? p3.A : H.Make(40)), p6.B);
                    Pair p12 = H.MakePair(H.Func(), x1);
                }
                p3 = H.MakePair(x1, H.Make(sum & 63));
                H.Act();
            }
            finally
            {
                Pair p13 = H.MakePair(H.Make(74), x1);
                a0 = a0;
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? p3.A : H.Pass(H.Make(sum & 63))) : H.Make(sum & 63)), p3.B);
            }
            sum = sum * 5 + H.Use2(p3.A, a0);
            a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(2));
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Direct();
            Pair p5 = H.MakePair(H.Make(13), a0);
            for (int i6 = 0; i6 < 3; i6++)
            {
                object x7 = x1;
                C13.Touch();
            }
            Pair p8 = H.MakePair(x2, a0);
            GC.Collect();
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Make(10);
            x2 = null;
            object x5 = H.Make(sum & 63);
            object x6 = H.Pass(H.Make(sum & 63));
            if (H.Rnd(2) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
                try
                {
                    H.Direct();
                    H.Direct();
                }
                finally
                {
                    H.Direct();
                    sum = sum * 5 + H.Use2(a0, H.Func());
                }
                Array.Sort(H.Two, H.Cmp);
                try
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            Pair p7 = H.MakePair(H.Make(sum & 63), x6);
                            a0 = H.Make(sum & 63);
                        }
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            C2.Touch();
                            try
                            {
                                sum = sum * 5 + H.Use(x6);
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                Array.Sort(H.Two, H.Cmp);
                                H.Sort();
                            }
                            catch (Exception) when (H.Use(a0) != 44)
                            {
                                sum = sum * 5 + H.Use(x4);
                                sum = sum * 5 + H.Use(x2);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                object x10 = H.Func();
                                sum = sum * 5 + H.Use2(a0, H.Make(61));
                                x4 = H.Make(99);
                                GC.WaitForPendingFinalizers();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            try
                            {
                                a0 = H.Make(sum & 63);
                                Array.Sort(H.Two, H.Cmp);
                                GC.Collect();
                            }
                            catch (E1) when (H.Use(x1) != 11)
                            {
                                x5 = H.Pass(H.Func());
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                x2 = H.Pass(H.Make(sum & 63));
                                object x11 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x2, x4);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        GC.WaitForPendingFinalizers();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use2(x5, a0);
                        sum = sum * 5 + H.Use(x1);
                    }
                    sum = sum * 5 + H.Use(x2);
                }
                catch (Exception) when (H.Use(x6) != 43)
                {
                    x2 = H.Make(85);
                    Pair p12 = H.MakePair(H.Pass(H.Func()), x4);
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
            }
            sum = sum * 5 + H.Use2(x6, a0);
            sum = sum * 5 + H.Use(x6);
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Make(6)), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Sort();
            a0 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(sum & 63))) : H.Pass(H.Make(24)));
            if (H.Rnd(2) == 0)
            {
                x1 = x1;
                continue;
            }
            else
            {
                object x3 = H.Make(sum & 63);
            }
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(23));
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Act();
            if (H.Rnd(2) == 0)
            {
                H.Direct();
                for (int i3 = 0; i3 < 2; i3++)
                {
                    try
                    {
                        x1 = H.Make(74);
                    }
                    catch (E1)
                    {
                        H.Sort();
                        H.Next();
                        sum = sum * 5 + H.Use2(x1, x1);
                    }
                    catch (Exception)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(a0, x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Direct();
                    try
                    {
                        try
                        {
                            object x4 = H.Make(sum & 63);
                            try
                            {
                                Pair p5 = H.MakePair(H.Make(sum & 63), x4);
                                H.Next();
                                H.Next();
                            }
                            catch (InvalidOperationException) when (H.Use(x4) != 33)
                            {
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Pass(H.Make(23))));
                            }
                            catch (Exception)
                            {
                                object x6 = null;
                                sum = sum * 5 + H.Use2(x4, H.Make(sum & 63));
                                throw;
                            }
                            H.Next();
                            H.Act();
                        }
                        finally
                        {
                            Pair p7 = H.MakePair(H.Make(sum & 63), x1);
                            sum = sum * 5 + H.Use2(H.Make(44), a0);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use(x1);
                        C8.Touch();
                    }
                    catch (E1)
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Func()));
                        sum = sum * 5 + H.Use(x1);
                    }
                    GC.Collect();
                    GC.Collect();
                    x1 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : x1);
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Func() : H.Func()) : H.Func()), H.Make(sum & 63));
                }
                GC.Collect();
            }
            else
            {
                H.Next();
            }
            H.Sort();
            C3.Touch();
        }
        sum = sum * 5 + H.Use2(null, a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(a0);
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                sum = sum * 5 + H.Use2(H.Make(74), H.Make(38));
                x1 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : a0);
                continue;
            }
            object x3 = H.Make(sum & 63);
            H.Direct();
            for (int i4 = 0; i4 < 2; i4++)
            {
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use(a0);
                for (int i5 = 0; i5 < 3; i5++)
                {
                    H.Direct();
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        H.Direct();
                        try
                        {
                            GC.Collect();
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(x3, x3);
                                x1 = H.Make(sum & 63);
                                return sum;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(x3);
                            }
                            Pair p6 = H.MakePair(H.Func(), x1);
                        }
                        catch (E1)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(x1, H.Pass(H.Pass(x1)));
                            throw;
                        }
                        catch (Exception) when (H.Use(x3) != 12)
                        {
                            H.Next();
                            Pair p7 = H.MakePair(H.Func(), x3);
                            sum = sum * 5 + H.Use2(x1, x3);
                        }
                        H.Sort();
                        GC.WaitForPendingFinalizers();
                    }
                    finally
                    {
                        Pair p8 = H.MakePair(H.Make(20), x1);
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                    }
                    sum = sum * 5 + H.Use2(x1, H.Func());
                    object x9 = H.Make(sum & 63);
                    Pair p10 = H.MakePair(H.Pass(x3), a0);
                }
                object x11 = H.Pass(H.Make(52));
            }
            a0 = Array.Find(H.Pairs, H.Find).Item1;
        }
        sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                if (H.Rnd(3) == 0)
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(a0);
                        if (H.Rnd(2) == 0)
                        {
                            H.Direct();
                            a0 = H.Make(sum & 63);
                            H.Next();
                        }
                        continue;
                    }
                    sum = sum * 5 + H.Use2(H.Make(20), H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(13));
                    break;
                }
                C6.Touch();
                a0 = Array.Find(H.Pairs, H.Find).Item1;
                H.Act();
            }
            catch (E1)
            {
                object x3 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                sum = sum * 5 + H.Use2(x1, H.Make(81));
            }
            catch (Exception)
            {
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        Pair p4 = H.MakePair(H.Make(40), a0);
                        C1.Touch();
                    }
                    catch (E1) when (H.Use(x1) != 50)
                    {
                        try
                        {
                            H.Sort();
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                object x6 = H.Pass(H.Func());
                                sum = sum * 5 + H.Use2(H.Make(35), H.Make(sum & 63));
                            }
                            try
                            {
                                H.Direct();
                                GC.Collect();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            C13.Touch();
                        }
                        catch (E1) when (H.Use(x1) != 24)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        catch (Exception)
                        {
                            Pair p7 = H.MakePair(H.Make(24), a0);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Func());
                        a0 = H.Func();
                        sum = sum * 5 + H.Use2(H.Func(), H.Pass(a0));
                    }
                    H.Direct();
                    GC.Collect();
                    continue;
                }
                sum = sum * 5 + H.Use(a0);
            }
            GC.Collect();
            a0 = H.Make(45);
            object x8 = H.Make(48);
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(a0, a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                try
                {
                    H.Act();
                    GC.WaitForPendingFinalizers();
                }
                finally
                {
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        sum = sum * 5 + H.Use(a0);
                        Array.Sort(H.Two, H.Cmp);
                        object x5 = H.Func();
                    }
                    sum = sum * 5 + H.Use2(x1, x1);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1)
            {
                object x6 = H.Func();
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x1);
            }
            H.Next();
            H.Act();
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use(a0);
            x2 = x1;
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            x2 = H.Pass((H.Rnd(2) == 0 ? H.Make(67) : H.Make(sum & 63)));
            try
            {
                object x5 = H.Make(sum & 63);
                for (int i6 = 0; i6 < 3; i6++)
                {
                    try
                    {
                        Pair p7 = H.MakePair(H.Make(sum & 63), x5);
                        try
                        {
                            Pair p8 = H.MakePair(H.Func(), x1);
                            H.Direct();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                object x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x5);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception) when (H.Use(x1) != 25)
                            {
                                sum = sum * 5 + H.Use(x5);
                                sum = sum * 5 + H.Use(x5);
                            }
                            H.Next();
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Make(3), H.Pass(x2));
                            throw;
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    C11.Touch();
                    sum = sum * 5 + H.Use2(H.Make(87), H.Pass(H.Make(sum & 63)));
                    C13.Touch();
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E1) when (H.Use(x1) != 5)
            {
                Pair p10 = H.MakePair(a0, x2);
                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            }
            H.Direct();
            object x11 = H.Pass(H.Pass(H.Make(sum & 63)));
            x11 = H.Pass(H.Make(sum & 63));
            sum = sum * 5 + H.Use(x3);
            x11 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
            object x12 = x1;
        }
        sum = sum * 5 + H.Use2(x3, x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x2);
            try
            {
                x2 = H.Func();
                object x4 = Array.Find(H.Pairs, H.Find).Item1;
                try
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        sum = sum * 5 + H.Use2(x4, Array.Find(H.Pairs, H.Find).Item1);
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                a0 = Array.Find(H.Pairs, H.Find).Item1;
                                x2 = H.Make(sum & 63);
                                GC.Collect();
                                H.Sort();
                            }
                            catch (E2) when (H.Use(x4) != 58)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(x2);
                            }
                            C8.Touch();
                        }
                        else
                        {
                            H.Next();
                        }
                        H.Sort();
                        x4 = H.Pass(x2);
                        H.Act();
                    }
                    sum = sum * 5 + H.Use(x4);
                    a0 = H.Pass(H.Func());
                    GC.WaitForPendingFinalizers();
                }
                finally
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(H.Func(), a0);
                }
                C3.Touch();
            }
            finally
            {
                H.Sort();
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use(x2);
            }
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Direct();
            try
            {
                sum = sum * 5 + H.Use(x1);
                H.Next();
            }
            catch (E1)
            {
                try
                {
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            object x4 = H.Make(sum & 63);
                            Pair p5 = H.MakePair(x2, x1);
                            sum = sum * 5 + H.Use(x4);
                        }
                        else
                        {
                            sum = sum * 5 + H.Use(a0);
                            try
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use2(null, x2);
                                H.Direct();
                            }
                            finally
                            {
                                H.Sort();
                                object x6 = H.Func();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                        }
                    }
                    catch (InvalidOperationException)
                    {
                        Pair p7 = H.MakePair(a0, a0);
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Make(sum & 63)));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    if (H.Rnd(2) == 0)
                    {
                        object x8 = H.Func();
                        break;
                    }
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use(a0);
                    H.Next();
                    sum = sum * 5 + H.Use(x2);
                }
                H.Direct();
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            object x9 = H.Make(68);
            a0 = H.Func();
            sum = sum * 5 + H.Use(x9);
            object x10 = H.Make(54);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            x3 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x3);
            try
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use2(H.Make(75), H.Make(sum & 63));
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        try
                        {
                            object x6 = H.Make(36);
                            if (H.Rnd(2) == 0)
                            {
                                GC.Collect();
                                H.Direct();
                                continue;
                            }
                            if (H.Rnd(3) == 0)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use2(x6, H.Make(sum & 63));
                                x3 = Array.Find(H.Pairs, H.Find).Item1;
                                continue;
                            }
                            else
                            {
                                GC.Collect();
                                x3 = H.Make(sum & 63);
                            }
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        if (H.Rnd(3) == 0)
                        {
                            H.Direct();
                            Pair p7 = H.MakePair((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass(H.Pass(H.Make(86)))), x3);
                            continue;
                        }
                        a0 = a0;
                        sum = sum * 5 + H.Use2(x3, H.Make(97));
                    }
                }
                else
                {
                    H.Direct();
                }
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception) when (H.Use(x3) != 10)
            {
                object x8 = H.Make(54);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                GC.Collect();
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
            }
            H.Next();
            sum = sum * 5 + H.Use(x3);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(x1, H.Make(60));
            H.Sort();
            try
            {
                Pair p4 = H.MakePair(a0, x2);
                GC.Collect();
            }
            catch (E2)
            {
                H.Direct();
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                try
                {
                    sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                    H.Direct();
                }
                catch (InvalidOperationException)
                {
                    H.Direct();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                }
                catch (Exception)
                {
                    try
                    {
                        x2 = H.Pass(null);
                        object x5 = H.Make(sum & 63);
                        GC.Collect();
                    }
                    catch (InvalidOperationException) when (H.Use(x2) != 43)
                    {
                        try
                        {
                            try
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                                object x6 = Array.Find(H.Pairs, H.Find).Item1;
                                H.Direct();
                            }
                            catch (E1)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            H.Direct();
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                object x8 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x8);
                            }
                        }
                        catch (E1)
                        {
                            a0 = (H.Rnd(2) == 0 ? H.Pass(null) : x2);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            for (int i9 = 0; i9 < 2; i9++)
                            {
                                x1 = H.Func();
                                Pair p10 = H.MakePair(x1, a0);
                                object x11 = H.Make(99);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            x2 = H.Make(26);
                            GC.Collect();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Pass(a0) : H.Make(50)));
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                        }
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(64)), Array.Find(H.Pairs, H.Find).Item1);
                    }
                    H.Act();
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                object x12 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x1);
                throw;
            }
            GC.WaitForPendingFinalizers();
            GC.WaitForPendingFinalizers();
            object x13 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? x2 : H.Func()));
            object x14 = x2;
            a0 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            C8.Touch();
            object x5 = x3;
            sum = sum * 5 + H.Use(x3);
            try
            {
                x2 = H.Pass(H.Make(73));
                C8.Touch();
            }
            finally
            {
                object x6 = H.Make(sum & 63);
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        H.Direct();
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x3, H.Func());
                                GC.Collect();
                            }
                            catch (InvalidOperationException)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            catch (Exception)
                            {
                                H.Act();
                                object x7 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Make(sum & 63)));
                            }
                            H.Direct();
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(57), H.Pass(H.Make(55)));
                                H.Direct();
                            }
                            finally
                            {
                                x6 = H.Make(12);
                                x5 = H.Make(57);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            H.Next();
                        }
                    }
                    finally
                    {
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                x2 = Array.Find(H.Pairs, H.Find).Item1;
                                H.Direct();
                            }
                            catch (E2)
                            {
                                x3 = H.Pass(H.Pass(H.Make(69)));
                                sum = sum * 5 + H.Use(x6);
                            }
                            catch (Exception)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(x3);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        else
                        {
                            if (H.Rnd(3) == 0)
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), x3);
                                H.Next();
                            }
                            else
                            {
                                object x9 = x5;
                                x9 = H.Make(91);
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        H.Direct();
                        sum = sum * 5 + H.Use(x1);
                    }
                    C2.Touch();
                }
                else
                {
                    H.Sort();
                    a0 = H.Func();
                }
                sum = sum * 5 + H.Use(x3);
            }
            GC.Collect();
            object x10 = H.Func();
            object x11 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(87));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = Array.Find(H.Pairs, H.Find).Item1;
            GC.Collect();
            sum = sum * 5 + H.Use(x1);
            object x3 = a0;
            H.Next();
            H.Next();
            x3 = H.Pass(H.Pass(H.Make(sum & 63)));
        }
        sum = sum * 5 + H.Use2(x1, H.Make(93));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(H.Make(sum & 63), a0);
            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(x1));
            try
            {
                x1 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                try
                {
                    sum = sum * 5 + H.Use(a0);
                }
                finally
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(12)), H.Make(85));
                    }
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(H.Make(58)));
                }
                C6.Touch();
                GC.Collect();
            }
            catch (E2)
            {
                try
                {
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        sum = sum * 5 + H.Use(p3.B);
                        sum = sum * 5 + H.Use2(p3.B, H.Make(93));
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            p3 = H.MakePair(a0, H.Make(sum & 63));
                            Array.Sort(H.Two, H.Cmp);
                            p3 = H.MakePair(a0, H.Make(39));
                        }
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        C5.Touch();
                    }
                    sum = sum * 5 + H.Use(x1);
                    H.Direct();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
                sum = sum * 5 + H.Use2(H.Make(3), Array.Find(H.Pairs, H.Find).Item1);
            }
            H.Act();
            try
            {
                sum = sum * 5 + H.Use(x1);
                H.Act();
                Array.Sort(H.Two, H.Cmp);
                GC.Collect();
            }
            catch (E2) when (H.Use(a0) != 22)
            {
                object x6 = H.Pass(H.Pass(H.Pass(H.Make(sum & 63))));
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                p3 = H.MakePair(p3.A, H.Make(sum & 63));
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(p3.A, Array.Find(H.Pairs, H.Find).Item1);
                throw;
            }
            C2.Touch();
            x1 = H.Make(88);
            object x7 = H.Make(70);
            sum = sum * 5 + H.Use(a0);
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
