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
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                try
                {
                    try
                    {
                        H.Next();
                        H.Direct();
                    }
                    catch (Exception)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            a0 = H.Make(sum & 63);
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use(a0);
                    H.Direct();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use2(x1, x1);
                    sum = sum * 5 + H.Use2(H.Make(95), H.Func());
                    throw;
                }
                sum = sum * 5 + H.Use(a0);
            }
            for (int i5 = 0; i5 < 2; i5++)
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use(x1);
                    try
                    {
                        Pair p7 = H.MakePair(a0, x2);
                        H.Direct();
                    }
                    catch (InvalidOperationException)
                    {
                        try
                        {
                            a0 = H.Make(76);
                            object x8 = H.Pass(H.Make(32));
                        }
                        catch (E2)
                        {
                            try
                            {
                                object x9 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                            }
                            catch (E1)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                Pair p10 = H.MakePair(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use2(H.Make(62), x2);
                            }
                            sum = sum * 5 + H.Use2(x2, H.Make(39));
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Make(1));
                            H.Direct();
                            sum = sum * 5 + H.Use2(x2, H.Pass(H.Func()));
                        }
                        H.Act();
                        sum = sum * 5 + H.Use2(H.Make(22), Array.Find(H.Pairs, H.Find).Item1);
                    }
                    catch (Exception)
                    {
                        x1 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use2(x2, H.Make(78));
                    }
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use2(H.Make(75), H.Pass(H.Make(sum & 63)));
                }
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        a0 = x1;
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1) when (H.Use(a0) != 24)
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x2);
                            }
                        }
                        finally
                        {
                            Pair p11 = H.MakePair(x1, x2);
                            Pair p12 = H.MakePair(a0, x1);
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(72));
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x1 : x1), Array.Find(H.Pairs, H.Find).Item1);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                    continue;
                }
                else
                {
                    H.Direct();
                    a0 = H.Pass(H.Make(63));
                }
            }
            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(16) : H.Make(90)) : H.Pass(H.Pass(H.Make(44)))), H.Pass(H.Func()));
            object x13 = H.Make(70);
            sum = sum * 5 + H.Use(x1);
            object x14 = H.Func();
            sum = sum * 5 + H.Use(x13);
        }
        sum = sum * 5 + H.Use2(H.Func(), x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                GC.Collect();
                H.Direct();
                H.Act();
            }
            catch (Exception)
            {
                C1.Touch();
                for (int i4 = 0; i4 < 3; i4++)
                {
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        try
                        {
                            try
                            {
                                x2 = H.Func();
                                GC.WaitForPendingFinalizers();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Next();
                            H.Act();
                        }
                        finally
                        {
                            object x6 = H.Make(87);
                            sum = sum * 5 + H.Use(x1);
                        }
                        x1 = H.Make(80);
                        try
                        {
                            Pair p7 = H.MakePair(H.Make(30), x1);
                            H.Next();
                            Pair p8 = H.MakePair(H.Make(94), x2);
                            H.Direct();
                        }
                        catch (E1) when (H.Use(a0) != 26)
                        {
                            H.Direct();
                            try
                            {
                                Pair p9 = H.MakePair(H.Func(), x1);
                                sum = sum * 5 + H.Use(p9.A);
                                object x10 = H.Pass(H.Make(30));
                                GC.Collect();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            object x11 = H.Make(47);
                            sum = sum * 5 + H.Use2(a0, H.Make(20));
                        }
                        GC.WaitForPendingFinalizers();
                        Pair p12 = H.MakePair(H.Func(), a0);
                    }
                    sum = sum * 5 + H.Use2(a0, H.Make(85));
                }
                sum = sum * 5 + H.Use(x2);
            }
            H.Act();
            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
            sum = sum * 5 + H.Use2(H.Make(7), H.Func());
            Pair p13 = H.MakePair(H.Make(70), x2);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            C0.Touch();
            sum = sum * 5 + H.Use(a0);
            try
            {
                x2 = H.Pass(H.Make(sum & 63));
            }
            finally
            {
                object x4 = null;
                sum = sum * 5 + H.Use(x2);
            }
            Array.Sort(H.Two, H.Cmp);
            GC.Collect();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x1 = H.Make(98);
            try
            {
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                object x4 = H.Pass(H.Make(25));
                try
                {
                    H.Direct();
                }
                finally
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1)
                    {
                        x4 = x2;
                        x2 = a0;
                        sum = sum * 5 + H.Use(a0);
                        throw;
                    }
                    H.Next();
                    sum = sum * 5 + H.Use(a0);
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            try
            {
                x2 = H.Make(97);
                for (int i5 = 0; i5 < 2; i5++)
                {
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                    H.Direct();
                    Array.Sort(H.Two, H.Cmp);
                }
                sum = sum * 5 + H.Use(x1);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                H.Next();
                H.Direct();
                sum = sum * 5 + H.Use2(x2, H.Make(25));
            }
            GC.Collect();
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(x2));
        }
        sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            }
            if (H.Rnd(2) == 0)
            {
                GC.WaitForPendingFinalizers();
                Pair p5 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
            }
            H.Direct();
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(null) : H.Make(37)), H.Func());
                for (int i6 = 0; i6 < 2; i6++)
                {
                    object x7 = H.Make(sum & 63);
                    if (H.Rnd(3) == 0)
                    {
                        Pair p8 = H.MakePair(x1, x2);
                        object x9 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                    }
                    else
                    {
                        for (int i10 = 0; i10 < 2; i10++)
                        {
                            object x11 = x1;
                            GC.Collect();
                            H.Direct();
                            sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                            Pair p12 = H.MakePair(H.Func(), x3);
                        }
                        C12.Touch();
                    }
                    x7 = Array.Find(H.Pairs, H.Find).Item1;
                }
            }
            else
            {
                x2 = H.Make(sum & 63);
            }
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = a0;
            H.Sort();
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    x1 = H.Make(37);
                    if (H.Rnd(2) == 0)
                    {
                        x1 = H.Make(8);
                        object x4 = H.Make(30);
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use(a0);
                        }
                        continue;
                    }
                    else
                    {
                        object x5 = H.Func();
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                finally
                {
                    object x6 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                }
                C7.Touch();
                H.Next();
            }
            sum = sum * 5 + H.Use2(a0, H.Make(53));
            try
            {
                try
                {
                    try
                    {
                        H.Sort();
                    }
                    catch (E2) when (H.Use(x1) != 20)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                sum = sum * 5 + H.Use(a0);
                                a0 = H.Pass(x1);
                            }
                            break;
                        }
                        else
                        {
                            try
                            {
                                H.Next();
                                H.Act();
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 20)
                            {
                                object x8 = H.Make(38);
                                sum = sum * 5 + H.Use2(a0, null);
                                throw;
                            }
                            Array.Sort(H.Two, H.Cmp);
                            a0 = H.Make(sum & 63);
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception) when (H.Use(a0) != 46)
                    {
                        C8.Touch();
                        x1 = H.Make(15);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                }
                catch (E1) when (H.Use(x1) != 8)
                {
                    Array.Sort(H.Two, H.Cmp);
                    Pair p9 = H.MakePair(a0, a0);
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                Pair p10 = H.MakePair(H.Make(35), a0);
                C10.Touch();
            }
            finally
            {
                Pair p11 = H.MakePair(H.Pass(H.Make(33)), a0);
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(a0);
            }
            GC.Collect();
            sum = sum * 5 + H.Use2(x1, H.Make(92));
        }
        sum = sum * 5 + H.Use2(a0, H.Pass(H.Pass(x1)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                sum = sum * 5 + H.Use(x3);
                H.Next();
                Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                sum = sum * 5 + H.Use(x3);
                x1 = (H.Rnd(2) == 0 ? H.Make(64) : Array.Find(H.Pairs, H.Find).Item1);
            }
            object x7 = H.Make(72);
            H.Sort();
            Pair p8 = H.MakePair(H.Make(21), x2);
            try
            {
                x3 = H.Make(66);
                H.Act();
            }
            catch (E1) when (H.Use(x2) != 8)
            {
                try
                {
                    x7 = H.Make(81);
                    for (int i9 = 0; i9 < 3; i9++)
                    {
                        sum = sum * 5 + H.Use(p8.B);
                        for (int i10 = 0; i10 < 3; i10++)
                        {
                            object x11 = H.Make(sum & 63);
                            try
                            {
                                Pair p12 = H.MakePair(p8.A, x7);
                                a0 = H.Pass(H.Make(sum & 63));
                                p8 = H.MakePair(x1, H.Make(sum & 63));
                                H.Sort();
                            }
                            finally
                            {
                                p8 = H.MakePair(x3, Array.Find(H.Pairs, H.Find).Item1);
                                x7 = null;
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            H.Next();
                            Array.Sort(H.Two, H.Cmp);
                            p8 = H.MakePair(x11, H.Pass(x11));
                            sum = sum * 5 + H.Use(x11);
                        }
                    }
                    C7.Touch();
                }
                catch (E2)
                {
                    x3 = (H.Rnd(2) == 0 ? H.Make(89) : H.Make(74));
                    sum = sum * 5 + H.Use2(x7, H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x3);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x7);
                    p8 = H.MakePair(x1, H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x2);
                }
                H.Direct();
                sum = sum * 5 + H.Use2(x7, x7);
            }
            GC.Collect();
            sum = sum * 5 + H.Use(x3);
            H.Next();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                x1 = H.Pass(H.Make(sum & 63));
                Pair p3 = H.MakePair(H.Make(8), x1);
                Pair p4 = H.MakePair(H.Make(71), a0);
            }
            else
            {
                object x5 = H.Make(sum & 63);
                x1 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? a0 : H.Make(89)) : H.Func());
            }
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    Pair p6 = H.MakePair(H.Make(sum & 63), x1);
                    try
                    {
                        object x7 = H.Make(sum & 63);
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            a0 = (H.Rnd(2) == 0 ? H.Pass(H.Make(51)) : H.Make(3));
                            C11.Touch();
                            if (H.Rnd(3) == 0)
                            {
                                GC.WaitForPendingFinalizers();
                            }
                            if (H.Rnd(3) == 0)
                            {
                                x1 = a0;
                                x7 = null;
                                sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                    }
                    catch (InvalidOperationException)
                    {
                        object x9 = H.Make(7);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x1, H.Make(54));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    object x10 = x1;
                    continue;
                }
                else
                {
                    Pair p11 = H.MakePair(H.Make(sum & 63), a0);
                    GC.WaitForPendingFinalizers();
                }
            }
            object x12 = a0;
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(a0, x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(a0, x1);
            sum = sum * 5 + H.Use2(x2, H.Make(65));
            sum = sum * 5 + H.Use(x1);
            a0 = H.Make(4);
        }
        sum = sum * 5 + H.Use2(x2, H.Make(1));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(80);
            sum = sum * 5 + H.Use2(x3, H.Make(88));
            H.Sort();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            x1 = H.Make(sum & 63);
            sum = sum * 5 + H.Use2(null, H.Pass(H.Pass(a0)));
            try
            {
                sum = sum * 5 + H.Use(x1);
                try
                {
                    sum = sum * 5 + H.Use(x2);
                    H.Act();
                }
                catch (E1)
                {
                    object x4 = H.Make(sum & 63);
                    try
                    {
                        H.Direct();
                        H.Next();
                    }
                    catch (E2)
                    {
                        Pair p5 = H.MakePair(a0, a0);
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(43), H.Make(99));
                                x4 = H.Make(92);
                                C7.Touch();
                            }
                            catch (E1)
                            {
                                Pair p6 = H.MakePair(a0, a0);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                        }
                        catch (E1)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            p5 = H.MakePair(x2, x1);
                            sum = sum * 5 + H.Use(p5.A);
                        }
                        H.Act();
                        sum = sum * 5 + H.Use(x1);
                    }
                    sum = sum * 5 + H.Use(x2);
                }
                H.Direct();
                H.Direct();
                GC.Collect();
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(null, H.Make(sum & 63));
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(H.Pass(H.Make(24)), x2);
                throw;
            }
            object x7 = a0;
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    H.Direct();
                    Array.Sort(H.Two, H.Cmp);
                    continue;
                }
                continue;
            }
            object x4 = x1;
            H.Next();
            C10.Touch();
            if (H.Rnd(3) == 0)
            {
                try
                {
                    C10.Touch();
                    C3.Touch();
                }
                finally
                {
                    Array.Sort(H.Two, H.Cmp);
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        try
                        {
                            Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                            x4 = H.Pass(x1);
                            object x7 = H.Pass(H.Pass(H.Make(sum & 63)));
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
                                H.Sort();
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x2);
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use(x2);
                        }
                        C3.Touch();
                        H.Next();
                        H.Sort();
                        Pair p8 = H.MakePair(H.Make(27), x2);
                        x1 = H.Make(sum & 63);
                    }
                    sum = sum * 5 + H.Use2(H.Make(31), H.Make(71));
                }
                Array.Sort(H.Two, H.Cmp);
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
                }
                sum = sum * 5 + H.Use(x4);
            }
            else
            {
                sum = sum * 5 + H.Use(x1);
                Pair p9 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x4);
            }
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(3) == 0)
            {
                x2 = H.Pass(a0);
                for (int i4 = 0; i4 < 2; i4++)
                {
                    if (H.Rnd(3) == 0)
                    {
                        try
                        {
                            Pair p5 = H.MakePair(H.Make(63), x1);
                            H.Next();
                            object x6 = (H.Rnd(2) == 0 ? x2 : H.Make(85));
                        }
                        catch (E2)
                        {
                            Pair p7 = H.MakePair(H.Make(8), x1);
                            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x1);
                        }
                        catch (Exception)
                        {
                            x1 = H.Make(59);
                            if (H.Rnd(3) == 0)
                            {
                                H.Act();
                                object x8 = H.Make(83);
                                H.Act();
                                continue;
                            }
                            else
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                    }
                    object x9 = (H.Rnd(2) == 0 ? H.Make(25) : H.Func());
                }
                if (H.Rnd(3) == 0)
                {
                    for (int i10 = 0; i10 < 3; i10++)
                    {
                        sum = sum * 5 + H.Use(x1);
                        try
                        {
                            x1 = H.Make(39);
                            a0 = (H.Rnd(2) == 0 ? null : x2);
                            H.Sort();
                        }
                        finally
                        {
                            x2 = H.Make(89);
                            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        GC.Collect();
                    }
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                }
            }
            else
            {
                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            }
            sum = sum * 5 + H.Use2(x1, H.Make(79));
            H.Direct();
            x1 = H.Make(36);
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use2(a0, x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            a0 = H.Make(sum & 63);
                            for (int i4 = 0; i4 < 3; i4++)
                            {
                                object x5 = H.Func();
                                x5 = H.Make(9);
                            }
                        }
                        catch (E1)
                        {
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.Collect();
                        try
                        {
                            object x6 = H.Make(52);
                            a0 = H.Make(4);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Sort();
                    }
                    try
                    {
                        object x7 = H.Make(sum & 63);
                        if (H.Rnd(2) == 0)
                        {
                            x1 = H.Make(44);
                            continue;
                        }
                        else
                        {
                            object x8 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    H.Next();
                }
                finally
                {
                    a0 = H.Func();
                    GC.Collect();
                    sum = sum * 5 + H.Use(a0);
                }
                GC.WaitForPendingFinalizers();
            }
            try
            {
                if (H.Rnd(2) == 0)
                {
                    Pair p9 = H.MakePair(H.Make(sum & 63), x1);
                    sum = sum * 5 + H.Use(x1);
                    H.Direct();
                    break;
                }
                GC.Collect();
            }
            catch (Exception)
            {
                Pair p10 = H.MakePair(H.Make(69), a0);
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(a0, H.Make(69));
            }
            H.Direct();
            Pair p11 = H.MakePair(H.Make(87), a0);
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? null : H.Make(94)), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Direct();
            for (int i3 = 0; i3 < 3; i3++)
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    object x5 = H.Make(29);
                    a0 = H.Pass(H.Pass(x5));
                }
                if (H.Rnd(2) == 0)
                {
                    for (int i6 = 0; i6 < 3; i6++)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Func());
                        C3.Touch();
                        try
                        {
                            try
                            {
                                GC.Collect();
                                a0 = Array.Find(H.Pairs, H.Find).Item1;
                                H.Sort();
                            }
                            catch (E1) when (H.Use(a0) != 60)
                            {
                                H.Act();
                                x1 = H.Make(36);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(73));
                            }
                            catch (Exception) when (H.Use(x1) != 12)
                            {
                                Pair p7 = H.MakePair(H.Func(), a0);
                                x1 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x1, H.Make(71));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            if (H.Rnd(3) == 0)
                            {
                                x1 = x1;
                            }
                            else
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(54)));
                        }
                        H.Act();
                        try
                        {
                            object x8 = H.Make(94);
                            H.Next();
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : Array.Find(H.Pairs, H.Find).Item1), H.Func());
                            GC.Collect();
                        }
                        catch (InvalidOperationException) when (H.Use(x1) != 23)
                        {
                            object x9 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use2(x1, a0);
                        }
                        H.Next();
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                x1 = H.Make(sum & 63);
                                Pair p10 = H.MakePair(x1, a0);
                                continue;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            GC.WaitForPendingFinalizers();
                        }
                        catch (Exception)
                        {
                            x1 = H.Func();
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                    }
                    object x11 = H.Make(93);
                    continue;
                }
                else
                {
                    Pair p12 = H.MakePair(H.Func(), x1);
                }
                H.Next();
            }
            a0 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63));
            x1 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use2(a0, H.Pass(a0));
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(H.Make(39), H.Make(sum & 63));
            H.Next();
            object x5 = x2;
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
            x3 = H.Func();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                try
                {
                    H.Sort();
                    H.Sort();
                }
                finally
                {
                    Pair p6 = H.MakePair(H.Make(sum & 63), x3);
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        Pair p8 = H.MakePair((H.Rnd(2) == 0 ? x2 : x2), x3);
                        H.Next();
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Act();
                            }
                            catch (E2)
                            {
                                object x9 = H.Func();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception) when (H.Use(x1) != 47)
                            {
                                sum = sum * 5 + H.Use(x1);
                                C9.Touch();
                                sum = sum * 5 + H.Use(x3);
                            }
                            H.Next();
                            object x10 = Array.Find(H.Pairs, H.Find).Item1;
                        }
                    }
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(50)), Array.Find(H.Pairs, H.Find).Item1);
                }
                C10.Touch();
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use2(x3, x2);
                    sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                    a0 = H.Make(sum & 63);
                }
                else
                {
                    H.Next();
                }
                Array.Sort(H.Two, H.Cmp);
                object x11 = H.Make(64);
                object x12 = x2;
            }
            Pair p13 = H.MakePair(H.Func(), x3);
            Pair p14 = H.MakePair(H.Pass(H.Make(sum & 63)), x2);
            object x15 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x15);
        }
        sum = sum * 5 + H.Use2(x2, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Next();
            sum = sum * 5 + H.Use2(x1, x1);
            for (int i3 = 0; i3 < 3; i3++)
            {
                H.Direct();
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    object x4 = H.Make(58);
                    try
                    {
                        a0 = H.Func();
                        GC.Collect();
                        H.Act();
                    }
                    finally
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(x4, x4);
                            H.Act();
                        }
                        catch (Exception)
                        {
                            H.Sort();
                            sum = sum * 5 + H.Use(a0);
                        }
                        for (int i5 = 0; i5 < 3; i5++)
                        {
                            object x6 = a0;
                            H.Act();
                            if (H.Rnd(2) == 0)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(a0);
                                object x7 = H.Make(sum & 63);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        sum = sum * 5 + H.Use(x4);
                    }
                    H.Sort();
                }
                finally
                {
                    sum = sum * 5 + H.Use(a0);
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Next();
                H.Direct();
                x1 = H.Make(95);
                H.Next();
            }
            object x8 = a0;
            object x9 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    a0 = x1;
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), null);
                            try
                            {
                                a0 = H.Func();
                                GC.WaitForPendingFinalizers();
                            }
                            finally
                            {
                                Pair p5 = H.MakePair((H.Rnd(2) == 0 ? a0 : H.Make(sum & 63)), x1);
                                x1 = null;
                                sum = sum * 5 + H.Use(a0);
                            }
                            a0 = H.Make(21);
                            C0.Touch();
                        }
                        finally
                        {
                            try
                            {
                                GC.Collect();
                                GC.Collect();
                            }
                            catch (E1) when (H.Use(a0) != 43)
                            {
                                x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(55));
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                        }
                        try
                        {
                            object x6 = H.Make(sum & 63);
                            Array.Sort(H.Two, H.Cmp);
                            object x7 = H.Make(2);
                        }
                        catch (E1)
                        {
                            H.Next();
                            try
                            {
                                GC.Collect();
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                                GC.WaitForPendingFinalizers();
                            }
                            catch (InvalidOperationException)
                            {
                                H.Direct();
                                a0 = H.Make(31);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                C9.Touch();
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                        a0 = H.Make(52);
                    }
                    sum = sum * 5 + H.Use(a0);
                    object x8 = null;
                }
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                a0 = H.Make(99);
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x1);
            }
            GC.Collect();
            H.Direct();
            object x9 = H.Make(sum & 63);
            a0 = H.Make(68);
            Pair p10 = H.MakePair(H.Make(82), a0);
            H.Sort();
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            GC.WaitForPendingFinalizers();
            C6.Touch();
            sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            for (int i5 = 0; i5 < 3; i5++)
            {
                object x6 = H.Pass(a0);
                try
                {
                    try
                    {
                        for (int i7 = 0; i7 < 2; i7++)
                        {
                            object x8 = H.Make(93);
                            object x9 = H.Make(sum & 63);
                        }
                        H.Act();
                        for (int i10 = 0; i10 < 2; i10++)
                        {
                            Pair p11 = H.MakePair(H.Pass(H.Make(76)), x6);
                            try
                            {
                                object x12 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(a0, x12);
                                H.Sort();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use2(x2, H.Pass(x3));
                                sum = sum * 5 + H.Use(x6);
                            }
                            GC.WaitForPendingFinalizers();
                            object x13 = H.Make(15);
                        }
                        H.Sort();
                    }
                    catch (E2) when (H.Use(a0) != 37)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use2(x6, (H.Rnd(2) == 0 ? H.Pass(x3) : H.Make(sum & 63)));
                                object x14 = H.Make(75);
                                break;
                            }
                            else
                            {
                                object x15 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                            object x16 = H.Func();
                        }
                        x3 = H.Pass(H.Make(19));
                        sum = sum * 5 + H.Use2(x3, H.Make(92));
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(H.Make(12), H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use2(a0, H.Make(61));
                    H.Sort();
                }
                finally
                {
                    try
                    {
                        try
                        {
                            object x17 = x2;
                            sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Pass((H.Rnd(2) == 0 ? H.Make(91) : H.Make(sum & 63))) : H.Make(78)));
                            x17 = H.Make(sum & 63);
                        }
                        catch (E2)
                        {
                            object x18 = H.Make(85);
                            object x19 = H.Func();
                            sum = sum * 5 + H.Use2(x1, H.Make(10));
                        }
                        Pair p20 = H.MakePair(x6, x1);
                    }
                    finally
                    {
                        object x21 = H.Make(19);
                        sum = sum * 5 + H.Use(x6);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    x1 = H.Pass(H.Pass(a0));
                    sum = sum * 5 + H.Use2(H.Make(10), H.Make(sum & 63));
                }
                H.Act();
                C3.Touch();
                Array.Sort(H.Two, H.Cmp);
            }
            H.Next();
            sum = sum * 5 + H.Use(a0);
            Pair p22 = H.MakePair(H.Pass(H.Make(68)), a0);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F20(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Func();
            sum = sum * 5 + H.Use2(x5, H.Func());
            H.Sort();
            x3 = H.Func();
            sum = sum * 5 + H.Use(x3);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                try
                {
                    try
                    {
                        Pair p5 = H.MakePair(a0, x3);
                        object x6 = Array.Find(H.Pairs, H.Find).Item1;
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            H.Direct();
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                                GC.Collect();
                            }
                            catch (Exception)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        x2 = x1;
                        for (int i9 = 0; i9 < 3; i9++)
                        {
                            object x10 = H.Pass(H.Func());
                            sum = sum * 5 + H.Use(x1);
                        }
                        sum = sum * 5 + H.Use(x3);
                        throw;
                    }
                    Array.Sort(H.Two, H.Cmp);
                    C13.Touch();
                }
                catch (InvalidOperationException)
                {
                    try
                    {
                        x2 = H.Func();
                    }
                    catch (E2) when (H.Use(x1) != 26)
                    {
                        object x11 = H.Make(77);
                        sum = sum * 5 + H.Use(x11);
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        object x12 = (H.Rnd(2) == 0 ? H.Pass(H.Make(21)) : H.Make(3));
                        Pair p13 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                }
                catch (Exception)
                {
                    Pair p14 = H.MakePair(a0, x3);
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
                object x15 = H.Make(85);
            }
            else
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            }
            sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
            object x16 = H.Make(83);
            a0 = H.Make(sum & 63);
            H.Next();
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use2(x1, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Direct();
            x1 = H.Pass(x1);
            x1 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Func() : H.Make(39)) : Array.Find(H.Pairs, H.Find).Item1);
            H.Next();
            try
            {
                Pair p3 = H.MakePair(H.Func(), a0);
                object x4 = x1;
                C13.Touch();
            }
            catch (InvalidOperationException)
            {
                if (H.Rnd(3) == 0)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        H.Act();
                        H.Direct();
                    }
                    a0 = H.Pass(H.Make(sum & 63));
                }
                else
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        a0 = H.Make(77);
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                }
                sum = sum * 5 + H.Use(a0);
            }
            GC.Collect();
        }
        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(89)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Array.Sort(H.Two, H.Cmp);
            H.Next();
            if (H.Rnd(2) == 0)
            {
                a0 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(93))) : a0);
                object x3 = null;
            }
            else
            {
                if (H.Rnd(2) == 0)
                {
                    a0 = H.Func();
                    break;
                }
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    H.Direct();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
            }
            x1 = H.Make(89);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                x3 = H.Make(39);
                GC.Collect();
            }
            catch (Exception)
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use(a0);
                    }
                    x1 = H.Func();
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Make(25), H.Make(78));
                        object x6 = Array.Find(H.Pairs, H.Find).Item1;
                        H.Direct();
                    }
                    finally
                    {
                        try
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use(x3);
                            object x7 = H.Pass(H.Make(sum & 63));
                            H.Sort();
                        }
                        catch (E2)
                        {
                            a0 = H.Make(37);
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                                object x8 = (H.Rnd(2) == 0 ? H.Func() : H.Make(29));
                                object x9 = H.Func();
                                C12.Touch();
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use2(x2, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        GC.Collect();
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            H.Next();
                        }
                        catch (Exception) when (H.Use(a0) != 19)
                        {
                            x2 = (H.Rnd(2) == 0 ? H.Make(42) : H.Pass(x2));
                            sum = sum * 5 + H.Use2(x3, H.Pass(H.Make(84)));
                        }
                        catch (Exception)
                        {
                            x3 = Array.Find(H.Pairs, H.Find).Item1;
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use2(x1, x2);
                        }
                        C10.Touch();
                        sum = sum * 5 + H.Use(a0);
                    }
                    GC.WaitForPendingFinalizers();
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use(x1);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x1);
                        break;
                    }
                    else
                    {
                        Array.Sort(H.Two, H.Cmp);
                    }
                }
                object x10 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x1);
            }
            C7.Touch();
            H.Direct();
            H.Next();
            H.Direct();
            H.Direct();
            GC.WaitForPendingFinalizers();
            x1 = H.Pass(H.Func());
        }
        sum = sum * 5 + H.Use2(x3, H.Pass(H.Make(88)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x2);
            object x4 = H.Make(44);
            try
            {
                H.Next();
                for (int i5 = 0; i5 < 2; i5++)
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                        C11.Touch();
                    }
                    catch (E2) when (H.Use(x2) != 56)
                    {
                        H.Direct();
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            sum = sum * 5 + H.Use2(x1, H.Func());
                            if (H.Rnd(2) == 0)
                            {
                                GC.WaitForPendingFinalizers();
                                H.Next();
                                break;
                            }
                            else
                            {
                                object x7 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass(H.Pass(H.Make(sum & 63))));
                                H.Sort();
                            }
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(28))), H.Func());
                                GC.WaitForPendingFinalizers();
                            }
                            catch (Exception)
                            {
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(sum & 63)));
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                x2 = H.Make(57);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                Pair p8 = H.MakePair(H.Pass(H.Pass(x2)), x1);
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                object x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x2, a0);
                            }
                            H.Act();
                            x2 = H.Make(sum & 63);
                        }
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(77)), x4);
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Direct();
                    for (int i10 = 0; i10 < 2; i10++)
                    {
                        try
                        {
                            try
                            {
                                Pair p11 = H.MakePair(H.Make(sum & 63), x2);
                                Pair p12 = H.MakePair(H.Pass(H.Make(sum & 63)), x2);
                                sum = sum * 5 + H.Use(x1);
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                H.Next();
                                object x13 = a0;
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Act();
                            sum = sum * 5 + H.Use(a0);
                            x4 = H.Func();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (InvalidOperationException)
                        {
                            object x14 = H.Make(sum & 63);
                            Pair p15 = H.MakePair((H.Rnd(2) == 0 ? x2 : H.Make(30)), x14);
                            sum = sum * 5 + H.Use2(x4, H.Make(90));
                        }
                        catch (Exception) when (H.Use(a0) != 8)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            x1 = H.Func();
                            sum = sum * 5 + H.Use2(H.Func(), a0);
                            throw;
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x2);
                        a0 = H.Make(sum & 63);
                    }
                }
                H.Next();
            }
            catch (E1)
            {
                x4 = x4;
                sum = sum * 5 + H.Use(x2);
                throw;
            }
            H.Sort();
            x2 = H.Make(sum & 63);
            GC.WaitForPendingFinalizers();
            x4 = x1;
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(2) == 0)
            {
                try
                {
                    object x3 = H.Pass(H.Make(47));
                    H.Act();
                }
                catch (Exception)
                {
                    object x4 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Act();
            }
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
            if (H.Rnd(3) == 0)
            {
                x1 = x1;
                sum = sum * 5 + H.Use(a0);
                break;
            }
            try
            {
                object x5 = H.Pass(H.Make(sum & 63));
                object x6 = H.Func();
                GC.WaitForPendingFinalizers();
                H.Next();
            }
            catch (E1) when (H.Use(a0) != 59)
            {
                object x7 = H.Make(31);
                H.Next();
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            catch (Exception) when (H.Use(a0) != 23)
            {
                H.Sort();
                sum = sum * 5 + H.Use2(a0, H.Pass(H.Func()));
            }
            H.Act();
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Make(16)), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                sum = sum * 5 + H.Use(a0);
                object x5 = H.Pass(H.Make(70));
                H.Next();
            }
            finally
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x3);
                }
                sum = sum * 5 + H.Use(x3);
            }
            GC.WaitForPendingFinalizers();
            if (H.Rnd(2) == 0)
            {
                for (int i7 = 0; i7 < 3; i7++)
                {
                    H.Act();
                    try
                    {
                        try
                        {
                            try
                            {
                                x2 = H.Make(11);
                                GC.Collect();
                            }
                            catch (E2)
                            {
                                x3 = H.Pass(H.Func());
                                H.Direct();
                                sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(39) : Array.Find(H.Pairs, H.Find).Item1)), H.Make(sum & 63));
                            }
                            H.Direct();
                            sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(84))), H.Make(sum & 63));
                            H.Act();
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x3);
                            object x8 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x3);
                            throw;
                        }
                        H.Direct();
                        x2 = H.Make(54);
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    a0 = x1;
                }
                Pair p9 = H.MakePair(x1, x2);
                break;
            }
            else
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Make(58)), H.Func());
                Pair p10 = H.MakePair(H.Func(), a0);
            }
            x3 = null;
            object x11 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : Array.Find(H.Pairs, H.Find).Item1);
            H.Next();
            object x12 = H.Func();
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                if (H.Rnd(3) == 0)
                {
                    if (H.Rnd(2) == 0)
                    {
                        H.Direct();
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                sum = sum * 5 + H.Use(x2);
                                x2 = H.Make(28);
                                a0 = H.Pass(H.Make(sum & 63));
                            }
                            H.Act();
                        }
                        catch (E2) when (H.Use(x1) != 29)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Pair p7 = H.MakePair(H.Make(68), a0);
                            }
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            x1 = H.Pass(H.Pass(H.Make(7)));
                            x2 = H.Make(46);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Act();
                    }
                    try
                    {
                        C5.Touch();
                        C14.Touch();
                        H.Direct();
                    }
                    finally
                    {
                        Pair p8 = H.MakePair(a0, x1);
                        for (int i9 = 0; i9 < 3; i9++)
                        {
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(p8.A));
                            H.Act();
                            sum = sum * 5 + H.Use(x3);
                            H.Direct();
                            try
                            {
                                H.Next();
                                H.Sort();
                                object x10 = Array.Find(H.Pairs, H.Find).Item1;
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1) when (H.Use(a0) != 60)
                            {
                                GC.Collect();
                                object x11 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            }
                        }
                        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Pass(H.Make(17)) : H.Make(sum & 63)) : H.Make(46)));
                    }
                    H.Sort();
                }
                sum = sum * 5 + H.Use(a0);
                x1 = null;
            }
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            Array.Sort(H.Two, H.Cmp);
            x2 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                sum = sum * 5 + H.Use(x3);
                try
                {
                    H.Act();
                    C6.Touch();
                    H.Direct();
                }
                catch (Exception)
                {
                    GC.WaitForPendingFinalizers();
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Make(45), H.Make(sum & 63));
                }
                C1.Touch();
                continue;
            }
            else
            {
                H.Next();
                x2 = H.Make(31);
            }
            Pair p6 = H.MakePair(H.Pass(H.Pass(H.Pass(H.Make(56)))), a0);
            for (int i7 = 0; i7 < 3; i7++)
            {
                H.Direct();
                try
                {
                    object x8 = H.Pass(H.Make(54));
                    try
                    {
                        object x9 = H.Make(sum & 63);
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use2(x2, H.Make(97));
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(35));
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Sort();
                    H.Direct();
                }
                catch (InvalidOperationException) when (H.Use(p6.B) != 20)
                {
                    p6 = H.MakePair(x1, H.Pass(H.Make(sum & 63)));
                    sum = sum * 5 + H.Use(p6.B);
                }
                catch (Exception)
                {
                    Pair p10 = H.MakePair(H.Make(sum & 63), a0);
                    sum = sum * 5 + H.Use(x2);
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(a0);
                object x11 = x3;
            }
            x1 = H.Make(94);
            sum = sum * 5 + H.Use(x1);
            H.Next();
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use2(a0, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x2 = x1;
            x1 = H.Pass(x1);
            x2 = H.Make(12);
            object x4 = x2;
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Pass(H.Make(23));
            Array.Sort(H.Two, H.Cmp);
            a0 = (H.Rnd(2) == 0 ? H.Func() : H.Func());
            x2 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(x2, null);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x2);
                    try
                    {
                        Pair p4 = H.MakePair(H.Make(sum & 63), x2);
                        H.Sort();
                    }
                    catch (Exception) when (H.Use(x1) != 20)
                    {
                        a0 = a0;
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        H.Next();
                        x2 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? a0 : H.Pass(H.Make(sum & 63)))), Array.Find(H.Pairs, H.Find).Item1);
                        throw;
                    }
                }
                object x5 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                if (H.Rnd(2) == 0)
                {
                    GC.WaitForPendingFinalizers();
                    if (H.Rnd(2) == 0)
                    {
                        H.Act();
                        C3.Touch();
                    }
                }
                else
                {
                    sum = sum * 5 + H.Use2(x2, x2);
                }
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        object x6 = H.Pass(H.Func());
                    }
                    try
                    {
                        x2 = H.Make(sum & 63);
                        GC.Collect();
                    }
                    catch (E1)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception) when (H.Use(a0) != 11)
                            {
                                sum = sum * 5 + H.Use(x2);
                                H.Next();
                                sum = sum * 5 + H.Use(x2);
                            }
                            object x7 = H.Make(sum & 63);
                            return sum;
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    try
                    {
                        object x8 = H.Pass(H.Make(50));
                        H.Sort();
                    }
                    catch (E2)
                    {
                        H.Direct();
                        GC.Collect();
                        sum = sum * 5 + H.Use2(H.Make(80), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                    }
                    H.Act();
                    sum = sum * 5 + H.Use(x2);
                }
                H.Next();
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                x1 = (H.Rnd(2) == 0 ? H.Make(53) : H.Make(sum & 63));
                Pair p9 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
                sum = sum * 5 + H.Use(a0);
            }
            GC.Collect();
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x2);
            GC.WaitForPendingFinalizers();
            C5.Touch();
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Make(sum & 63)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                try
                {
                    GC.Collect();
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        GC.WaitForPendingFinalizers();
                        H.Next();
                        if (H.Rnd(3) == 0)
                        {
                            for (int i4 = 0; i4 < 3; i4++)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                Pair p5 = H.MakePair(H.Make(80), x1);
                                H.Next();
                            }
                            continue;
                        }
                        else
                        {
                            Pair p6 = H.MakePair(H.Func(), x1);
                            a0 = H.Func();
                        }
                        Pair p7 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1)), x1);
                        sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                    }
                }
                finally
                {
                    sum = sum * 5 + H.Use2(H.Make(21), H.Make(sum & 63));
                    sum = sum * 5 + H.Use2(a0, a0);
                }
                for (int i8 = 0; i8 < 3; i8++)
                {
                    try
                    {
                        GC.Collect();
                        x1 = H.Pass(H.Make(sum & 63));
                        object x9 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                        H.Next();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x1);
                    Pair p10 = H.MakePair(H.Make(9), x1);
                }
                H.Next();
            }
            catch (E1)
            {
                a0 = (H.Rnd(2) == 0 ? H.Make(41) : H.Make(sum & 63));
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Func());
            H.Next();
            sum = sum * 5 + H.Use2(x1, H.Func());
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            object x5 = H.Pass(H.Make(82));
            try
            {
                sum = sum * 5 + H.Use2(x3, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : x2));
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), (H.Rnd(2) == 0 ? H.Make(sum & 63) : x5));
                sum = sum * 5 + H.Use2(x1, H.Pass(a0));
            }
            C13.Touch();
            try
            {
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
            catch (InvalidOperationException)
            {
                Pair p6 = H.MakePair(H.Make(sum & 63), x3);
                sum = sum * 5 + H.Use2(H.Make(16), Array.Find(H.Pairs, H.Find).Item1);
            }
            Array.Sort(H.Two, H.Cmp);
            Pair p7 = H.MakePair(H.Pass(H.Pass(H.Make(sum & 63))), x5);
            sum = sum * 5 + H.Use(x3);
        }
        sum = sum * 5 + H.Use2(x2, H.Pass((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(39))));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F35(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Pass(H.Func());
            if (H.Rnd(3) == 0)
            {
                try
                {
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x4 = H.Func();
                            }
                            else
                            {
                                C10.Touch();
                                sum = sum * 5 + H.Use(x3);
                            }
                        }
                    }
                    finally
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                GC.Collect();
                                GC.WaitForPendingFinalizers();
                            }
                            catch (InvalidOperationException) when (H.Use(x1) != 48)
                            {
                                object x5 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                x3 = H.Make(90);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            try
                            {
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : H.Func()), null);
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(H.Make(58), H.Make(13));
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Act();
                        }
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(96));
                    }
                    H.Next();
                    Array.Sort(H.Two, H.Cmp);
                    a0 = x1;
                }
                catch (Exception)
                {
                    object x6 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(x1);
                }
                H.Act();
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(6) : H.Pass(H.Pass(H.Make(40)))), H.Make(76));
            }
            else
            {
                C7.Touch();
                H.Next();
            }
            object x7 = H.Make(11);
            sum = sum * 5 + H.Use(x7);
            sum = sum * 5 + H.Use(x7);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F36(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            object x4 = H.Make(37);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                try
                {
                    a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                    GC.WaitForPendingFinalizers();
                }
                catch (E2)
                {
                    for (int i3 = 0; i3 < 2; i3++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            for (int i4 = 0; i4 < 3; i4++)
                            {
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(82));
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                                GC.Collect();
                            }
                            break;
                        }
                        try
                        {
                            object x5 = H.Pass(H.Pass(H.Make(41)));
                            H.Direct();
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                object x6 = H.Make(64);
                                H.Direct();
                                sum = sum * 5 + H.Use(x6);
                                H.Direct();
                            }
                            catch (E1) when (H.Use(a0) != 20)
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                H.Direct();
                                sum = sum * 5 + H.Use2(H.Pass(a0), H.Make(29));
                            }
                            GC.Collect();
                            H.Direct();
                            sum = sum * 5 + H.Use2(a0, H.Make(15));
                        }
                        H.Next();
                        a0 = H.Make(sum & 63);
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    object x7 = a0;
                    sum = sum * 5 + H.Use2(x7, (H.Rnd(2) == 0 ? H.Make(28) : (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)) : H.Pass(H.Make(88)))));
                    sum = sum * 5 + H.Use(a0);
                }
                H.Act();
                return sum;
            }
            x1 = H.Make(sum & 63);
            object x8 = H.Make(sum & 63);
            object x9 = H.Make(sum & 63);
            GC.Collect();
            sum = sum * 5 + H.Use(x1);
            x1 = H.Pass(H.Pass(x1));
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
                object x3 = H.Make(14);
                GC.Collect();
                H.Sort();
            }
            catch (InvalidOperationException)
            {
                H.Direct();
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            try
            {
                object x4 = H.Func();
                x4 = H.Pass(H.Make(65));
                for (int i5 = 0; i5 < 3; i5++)
                {
                    sum = sum * 5 + H.Use2(x4, Array.Find(H.Pairs, H.Find).Item1);
                    try
                    {
                        a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(0));
                        Pair p6 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                        try
                        {
                            object x7 = a0;
                            H.Direct();
                        }
                        catch (E2) when (H.Use(a0) != 45)
                        {
                            H.Sort();
                            x4 = a0;
                            sum = sum * 5 + H.Use2(x4, H.Pass(H.Make(sum & 63)));
                        }
                        H.Next();
                        H.Act();
                    }
                    catch (Exception)
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                GC.Collect();
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))), (H.Rnd(2) == 0 ? H.Make(1) : H.Make(84)));
                                a0 = a0;
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (InvalidOperationException)
                        {
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                Pair p9 = H.MakePair(H.Make(sum & 63), a0);
                                GC.WaitForPendingFinalizers();
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use2(null, H.Make(43));
                        }
                        H.Sort();
                        sum = sum * 5 + H.Use2(x4, H.Func());
                    }
                    GC.WaitForPendingFinalizers();
                    x4 = H.Make(98);
                    sum = sum * 5 + H.Use2(x1, H.Pass(H.Pass(H.Make(70))));
                    object x10 = x4;
                }
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                object x11 = H.Make(72);
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
            }
            sum = sum * 5 + H.Use(x1);
            Pair p12 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
            a0 = H.Make(76);
            object x13 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(x1);
            for (int i4 = 0; i4 < 3; i4++)
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    C12.Touch();
                    try
                    {
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                        GC.Collect();
                    }
                    catch (E2)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Next();
                    x1 = null;
                    Array.Sort(H.Two, H.Cmp);
                }
                if (H.Rnd(2) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                    if (H.Rnd(3) == 0)
                    {
                        object x6 = H.Make(38);
                        continue;
                    }
                }
                if (H.Rnd(3) == 0)
                {
                    Pair p7 = H.MakePair(x1, a0);
                }
            }
            sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? a0 : x1));
            a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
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
            for (int i4 = 0; i4 < 3; i4++)
            {
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(70)), H.Pass(H.Make(57)));
                try
                {
                    H.Direct();
                    GC.Collect();
                }
                catch (InvalidOperationException)
                {
                    if (H.Rnd(2) == 0)
                    {
                        H.Next();
                        object x5 = H.Make(sum & 63);
                    }
                    else
                    {
                        try
                        {
                            try
                            {
                                H.Next();
                                H.Direct();
                            }
                            catch (Exception)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                        }
                        catch (E2)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(2) : H.Make(sum & 63)))));
                                Pair p6 = H.MakePair(H.Make(7), x2);
                                C0.Touch();
                                continue;
                            }
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                                break;
                            }
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        H.Sort();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    try
                    {
                        H.Next();
                        C8.Touch();
                    }
                    catch (InvalidOperationException)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                sum = sum * 5 + H.Use(x1);
                                object x8 = H.Func();
                                x2 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(52));
                                H.Next();
                                H.Act();
                            }
                        }
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    C9.Touch();
                    object x9 = H.Make(4);
                    sum = sum * 5 + H.Use2(a0, a0);
                }
                GC.Collect();
                C10.Touch();
            }
            object x10 = H.Pass(H.Make(4));
            object x11 = Array.Find(H.Pairs, H.Find).Item1;
            H.Direct();
            Pair p12 = H.MakePair(H.Make(sum & 63), x1);
            GC.Collect();
        }
        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            x1 = Array.Find(H.Pairs, H.Find).Item1;
            try
            {
                a0 = H.Make(sum & 63);
                GC.Collect();
            }
            catch (E2)
            {
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                sum = sum * 5 + H.Use(x1);
            }
            object x3 = H.Make(sum & 63);
            H.Sort();
            try
            {
                sum = sum * 5 + H.Use2(x3, H.Pass(a0));
                if (H.Rnd(2) == 0)
                {
                    object x4 = H.Make(17);
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        object x6 = H.Make(20);
                        Array.Sort(H.Two, H.Cmp);
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            for (int i7 = 0; i7 < 3; i7++)
                            {
                                Pair p8 = H.MakePair(x3, x3);
                                object x9 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x6);
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(x4);
                                H.Next();
                                H.Act();
                            }
                            finally
                            {
                                C10.Touch();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                            }
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1)
                        {
                            for (int i10 = 0; i10 < 3; i10++)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                Pair p11 = H.MakePair(H.Func(), a0);
                                x6 = H.Make(sum & 63);
                                x1 = a0;
                            }
                            sum = sum * 5 + H.Use(x3);
                        }
                        catch (Exception)
                        {
                            H.Next();
                            object x12 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x4);
                        }
                        GC.WaitForPendingFinalizers();
                    }
                }
                H.Next();
            }
            catch (InvalidOperationException)
            {
                H.Direct();
                sum = sum * 5 + H.Use2(a0, H.Make(72));
            }
            catch (Exception)
            {
                x1 = H.Pass(H.Make(sum & 63));
                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
            }
            GC.WaitForPendingFinalizers();
            H.Direct();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Func();
            H.Direct();
            try
            {
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        Pair p4 = H.MakePair(H.Make(sum & 63), x3);
                        H.Act();
                    }
                    finally
                    {
                        H.Direct();
                        sum = sum * 5 + H.Use2(x3, H.Make(3));
                    }
                    sum = sum * 5 + H.Use(x3);
                    break;
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception) when (H.Use(x3) != 24)
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x1);
                        H.Next();
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use2(x1, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                    sum = sum * 5 + H.Use2(H.Pass(H.Func()), H.Func());
                }
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                GC.Collect();
                sum = sum * 5 + H.Use(a0);
            }
            if (H.Rnd(3) == 0)
            {
                try
                {
                    x3 = (H.Rnd(2) == 0 ? H.Make(46) : H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(6))));
                    H.Act();
                }
                catch (InvalidOperationException)
                {
                    sum = sum * 5 + H.Use2(x1, null);
                    x1 = H.Func();
                    sum = sum * 5 + H.Use(x3);
                }
                H.Direct();
                sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                object x5 = H.Pass((H.Rnd(2) == 0 ? x3 : H.Func()));
            }
            a0 = H.Make(61);
            x1 = x3;
            Pair p6 = H.MakePair(H.Make(55), x3);
        }
        sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                object x5 = H.Make(9);
                try
                {
                    sum = sum * 5 + H.Use2(x2, a0);
                    try
                    {
                        sum = sum * 5 + H.Use2(x2, x2);
                        H.Next();
                    }
                    catch (E1)
                    {
                        object x6 = H.Make(89);
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    }
                    catch (Exception) when (H.Use(x1) != 24)
                    {
                        try
                        {
                            H.Act();
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E2)
                        {
                            object x7 = x2;
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        catch (Exception)
                        {
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                sum = sum * 5 + H.Use(x5);
                                x2 = H.Make(sum & 63);
                                x1 = x5;
                                object x9 = H.Func();
                            }
                            x1 = x5;
                            sum = sum * 5 + H.Use2(x2, H.Make(90));
                            throw;
                        }
                        H.Act();
                        Pair p10 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? x5 : H.Pass(H.Func())));
                    }
                    Pair p11 = H.MakePair(a0, a0);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1)
                {
                    H.Next();
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x1);
                }
                Array.Sort(H.Two, H.Cmp);
                x5 = H.Make(sum & 63);
            }
            a0 = H.Make(51);
            sum = sum * 5 + H.Use2(H.Make(13), x2);
            H.Next();
            object x12 = H.Pass(x1);
            x2 = H.Make(sum & 63);
            object x13 = H.Pass(H.Pass(H.Make(15)));
        }
        sum = sum * 5 + H.Use2(a0, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                Pair p4 = H.MakePair(a0, x2);
                if (H.Rnd(2) == 0)
                {
                    a0 = null;
                    H.Direct();
                    x2 = H.Make(sum & 63);
                }
                object x5 = null;
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? null : H.Make(sum & 63)), a0);
            }
            H.Direct();
            GC.Collect();
            sum = sum * 5 + H.Use2(a0, x2);
            x2 = H.Func();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            C4.Touch();
            x1 = H.Make(99);
            sum = sum * 5 + H.Use(x3);
            x2 = H.Make(1);
            sum = sum * 5 + H.Use(x2);
            x3 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(H.Make(72), H.Make(84));
            x3 = H.Func();
            Pair p5 = H.MakePair(H.Func(), x1);
            x3 = x3;
            try
            {
                if (H.Rnd(2) == 0)
                {
                    Pair p6 = H.MakePair(H.Make(sum & 63), x2);
                }
                for (int i7 = 0; i7 < 3; i7++)
                {
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        try
                        {
                            try
                            {
                                Pair p9 = H.MakePair(H.Make(sum & 63), a0);
                                H.Act();
                                object x10 = H.Make(2);
                            }
                            catch (Exception)
                            {
                                Pair p11 = H.MakePair(H.Func(), x1);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x2);
                            }
                            GC.Collect();
                        }
                        catch (E1) when (H.Use(a0) != 19)
                        {
                            object x12 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(p5.A);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x3);
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.Collect();
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x3);
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                object x13 = H.Make(sum & 63);
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x2);
                                C3.Touch();
                                sum = sum * 5 + H.Use(a0);
                            }
                            object x14 = H.Func();
                            x3 = Array.Find(H.Pairs, H.Find).Item1;
                        }
                        else
                        {
                            GC.Collect();
                            p5 = H.MakePair(x3, H.Func());
                        }
                        H.Act();
                        H.Next();
                    }
                    sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                    Pair p15 = H.MakePair(H.Make(sum & 63), a0);
                    Array.Sort(H.Two, H.Cmp);
                }
                H.Next();
                GC.Collect();
            }
            finally
            {
                H.Direct();
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
            }
            H.Direct();
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                x1 = a0;
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        x1 = x1;
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1)
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x2);
                        sum = sum * 5 + H.Use(x3);
                        throw;
                    }
                    catch (Exception) when (H.Use(x2) != 46)
                    {
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(H.Make(0), H.Pass((H.Rnd(2) == 0 ? x1 : H.Func())));
                    }
                    try
                    {
                        H.Next();
                        sum = sum * 5 + H.Use2(x3, a0);
                    }
                    catch (E2) when (H.Use(x2) != 39)
                    {
                        object x5 = H.Pass(H.Pass(a0));
                        try
                        {
                            try
                            {
                                H.Direct();
                                H.Sort();
                                sum = sum * 5 + H.Use2(x2, H.Pass(null));
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x5);
                            }
                            H.Sort();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            Pair p6 = H.MakePair(H.Make(89), x5);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), x5);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), x3);
                    }
                    H.Direct();
                }
            }
            finally
            {
                Array.Sort(H.Two, H.Cmp);
                x2 = a0;
                sum = sum * 5 + H.Use(x3);
            }
            C6.Touch();
            sum = sum * 5 + H.Use(a0);
            sum = sum * 5 + H.Use(x1);
            Array.Sort(H.Two, H.Cmp);
            object x7 = H.Make(16);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x2 = H.Func();
            a0 = H.Make(72);
            H.Act();
            try
            {
                H.Direct();
                try
                {
                    H.Direct();
                }
                finally
                {
                    object x4 = a0;
                    sum = sum * 5 + H.Use(x1);
                }
                GC.Collect();
                if (H.Rnd(3) == 0)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        try
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                            x2 = (H.Rnd(2) == 0 ? H.Make(77) : H.Func());
                            H.Next();
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use(x1);
                            if (H.Rnd(3) == 0)
                            {
                                object x6 = H.Make(69);
                            }
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        GC.Collect();
                        Pair p7 = H.MakePair((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(12))) : H.Make(40)), x1);
                    }
                    break;
                }
                else
                {
                    sum = sum * 5 + H.Use(x1);
                }
                GC.Collect();
            }
            catch (E1)
            {
                try
                {
                    for (int i8 = 0; i8 < 2; i8++)
                    {
                        x2 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(x1);
                    }
                    sum = sum * 5 + H.Use(a0);
                    H.Direct();
                }
                catch (Exception) when (H.Use(a0) != 12)
                {
                    H.Act();
                    GC.Collect();
                    sum = sum * 5 + H.Use2(x1, H.Make(95));
                }
                catch (Exception)
                {
                    a0 = H.Func();
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                }
                GC.Collect();
                object x9 = H.Pass(H.Make(57));
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            catch (Exception) when (H.Use(x2) != 55)
            {
                H.Sort();
                sum = sum * 5 + H.Use(x2);
            }
            GC.WaitForPendingFinalizers();
            object x10 = H.Func();
        }
        sum = sum * 5 + H.Use2(a0, H.Make(26));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            for (int i4 = 0; i4 < 2; i4++)
            {
                x2 = null;
                try
                {
                    Pair p5 = H.MakePair(H.Pass(H.Func()), a0);
                    try
                    {
                        H.Direct();
                        GC.WaitForPendingFinalizers();
                        try
                        {
                            H.Next();
                            H.Next();
                        }
                        finally
                        {
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                H.Next();
                            }
                            finally
                            {
                                x1 = H.Make(68);
                                H.Sort();
                                sum = sum * 5 + H.Use(a0);
                            }
                            if (H.Rnd(2) == 0)
                            {
                                GC.Collect();
                                C8.Touch();
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                        H.Direct();
                    }
                    catch (Exception)
                    {
                        H.Next();
                        a0 = p5.A;
                        sum = sum * 5 + H.Use(x2);
                    }
                    C14.Touch();
                }
                finally
                {
                    object x6 = H.Make(sum & 63);
                    H.Act();
                    sum = sum * 5 + H.Use(x2);
                }
                H.Sort();
                x1 = H.Make(11);
                H.Next();
            }
            Pair p7 = H.MakePair(H.Func(), x1);
            p7 = H.MakePair(x2, H.Make(1));
            a0 = p7.B;
            Pair p8 = H.MakePair(H.Func(), a0);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use2(x2, H.Make(40));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                object x5 = H.Make(sum & 63);
            }
            catch (E2) when (H.Use(a0) != 39)
            {
                x1 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                x1 = H.Make(70);
                sum = sum * 5 + H.Use(x2);
            }
            C11.Touch();
            try
            {
                object x6 = H.Func();
                C10.Touch();
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use2(a0, x3);
                sum = sum * 5 + H.Use(x2);
            }
            try
            {
                try
                {
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        try
                        {
                            object x8 = a0;
                        }
                        finally
                        {
                            try
                            {
                                GC.Collect();
                                H.Sort();
                                x1 = H.Make(sum & 63);
                            }
                            catch (E2)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x3);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        Pair p9 = H.MakePair(x1, x2);
                        Pair p10 = H.MakePair(H.Make(sum & 63), x1);
                    }
                    Pair p11 = H.MakePair(H.Make(sum & 63), x1);
                    H.Act();
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x2);
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use2(x1, H.Func());
                }
                Array.Sort(H.Two, H.Cmp);
                a0 = x1;
                GC.WaitForPendingFinalizers();
            }
            catch (E2) when (H.Use(a0) != 25)
            {
                Pair p12 = H.MakePair(H.Make(sum & 63), x3);
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use(x2);
            }
            H.Next();
            GC.Collect();
            H.Direct();
            Array.Sort(H.Two, H.Cmp);
            object x13 = (H.Rnd(2) == 0 ? a0 : H.Make(40));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Direct();
            x1 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x1);
            for (int i3 = 0; i3 < 2; i3++)
            {
                H.Next();
                x1 = a0;
                H.Sort();
                sum = sum * 5 + H.Use2(a0, H.Func());
            }
            for (int i4 = 0; i4 < 3; i4++)
            {
                Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                sum = sum * 5 + H.Use2(p5.B, null);
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : H.Make(51)), a0);
            sum = sum * 5 + H.Use(x1);
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(a0);
                H.Act();
                break;
            }
            else
            {
                Pair p4 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                object x5 = (H.Rnd(2) == 0 ? H.Make(13) : H.Make(48));
            }
            H.Next();
            object x6 = p3.B;
            H.Act();
            H.Direct();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(x1);
            if (H.Rnd(2) == 0)
            {
                a0 = H.Make(sum & 63);
                H.Next();
                sum = sum * 5 + H.Use(x2);
            }
            else
            {
                H.Sort();
            }
            x2 = Array.Find(H.Pairs, H.Find).Item1;
            object x5 = H.Pass(a0);
            sum = sum * 5 + H.Use(x2);
            C6.Touch();
        }
        sum = sum * 5 + H.Use2(x1, x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(sum & 63);
            if (H.Rnd(2) == 0)
            {
                object x6 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x3);
                GC.Collect();
                continue;
            }
            else
            {
                H.Sort();
                GC.Collect();
            }
            if (H.Rnd(3) == 0)
            {
                object x7 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1);
            }
            sum = sum * 5 + H.Use(x1);
            x1 = H.Func();
            object x8 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Direct();
            for (int i5 = 0; i5 < 2; i5++)
            {
                object x6 = (H.Rnd(2) == 0 ? H.Make(36) : x3);
                sum = sum * 5 + H.Use(x6);
                sum = sum * 5 + H.Use(x6);
                sum = sum * 5 + H.Use(x6);
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        try
                        {
                            try
                            {
                                x1 = H.Make(54);
                                sum = sum * 5 + H.Use2(x1, H.Make(14));
                                H.Direct();
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x6);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                Pair p7 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                                object x8 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(x6, H.Pass(null));
                                throw;
                            }
                            Array.Sort(H.Two, H.Cmp);
                            object x9 = H.Pass(H.Func());
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E2)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            H.Act();
                            sum = sum * 5 + H.Use(x3);
                        }
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                Pair p10 = H.MakePair(H.Pass(H.Func()), x1);
                                H.Act();
                            }
                            catch (Exception) when (H.Use(a0) != 57)
                            {
                                sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Pass(H.Func()) : H.Make(88)));
                                sum = sum * 5 + H.Use(x6);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            break;
                        }
                        else
                        {
                            try
                            {
                                object x11 = a0;
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException) when (H.Use(x2) != 58)
                            {
                                Pair p12 = H.MakePair(H.Make(sum & 63), x2);
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception) when (H.Use(x1) != 14)
                            {
                                x3 = x1;
                                a0 = H.Func();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                object x13 = x3;
                                continue;
                            }
                            else
                            {
                                H.Sort();
                            }
                        }
                        C1.Touch();
                    }
                    catch (Exception)
                    {
                        object x14 = (H.Rnd(2) == 0 ? H.Pass(H.Make(38)) : a0);
                        sum = sum * 5 + H.Use(x6);
                    }
                    object x15 = H.Make(77);
                    x15 = H.Make(65);
                }
                else
                {
                    x3 = H.Make(78);
                    x2 = H.Func();
                }
            }
            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
            object x16 = H.Make(93);
            sum = sum * 5 + H.Use(a0);
            object x17 = x1;
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(x1);
            }
            try
            {
                H.Direct();
                try
                {
                    try
                    {
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (InvalidOperationException)
                    {
                        Pair p4 = H.MakePair(H.Make(sum & 63), x2);
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                Pair p5 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), x1);
                                sum = sum * 5 + H.Use(x2);
                                GC.Collect();
                            }
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                sum = sum * 5 + H.Use(a0);
                                object x7 = (H.Rnd(2) == 0 ? H.Pass(H.Make(75)) : H.Func());
                                C12.Touch();
                            }
                        }
                        catch (Exception)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                Pair p8 = H.MakePair(x1, x2);
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                Pair p9 = H.MakePair(H.Pass(H.Make(5)), p4.B);
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                            }
                            catch (Exception) when (H.Use(x2) != 4)
                            {
                                a0 = H.Pass(H.Make(83));
                                p4 = H.MakePair(x1, Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : x2), H.Make(sum & 63));
                                throw;
                            }
                            H.Sort();
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                    }
                    catch (Exception)
                    {
                        for (int i10 = 0; i10 < 3; i10++)
                        {
                            object x11 = x1;
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x11);
                                H.Direct();
                            }
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    x2 = a0;
                    H.Direct();
                }
                catch (Exception)
                {
                    H.Direct();
                    a0 = x1;
                    sum = sum * 5 + H.Use(x1);
                }
                x2 = Array.Find(H.Pairs, H.Find).Item1;
                H.Act();
            }
            finally
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(a0);
            }
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            C14.Touch();
            sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), H.Make(sum & 63));
            try
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        x2 = H.Make(89);
                        GC.Collect();
                    }
                    finally
                    {
                        try
                        {
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                x3 = H.Pass(H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x2);
                                Pair p7 = H.MakePair(H.Make(77), x1);
                            }
                            C2.Touch();
                            GC.Collect();
                        }
                        finally
                        {
                            if (H.Rnd(3) == 0)
                            {
                                C12.Touch();
                            }
                            else
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
                    }
                    H.Next();
                }
                try
                {
                    sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                    a0 = H.Pass(H.Func());
                }
                finally
                {
                    if (H.Rnd(2) == 0)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use(x3);
                }
                GC.Collect();
                C14.Touch();
            }
            finally
            {
                x3 = H.Make(25);
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Make(sum & 63));
            }
            H.Act();
            try
            {
                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                if (H.Rnd(2) == 0)
                {
                    a0 = x3;
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                }
                else
                {
                    H.Next();
                    H.Direct();
                }
                Pair p8 = H.MakePair(H.Make(29), x1);
                H.Next();
            }
            finally
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(a0, x2);
            }
            x2 = H.Make(28);
        }
        sum = sum * 5 + H.Use2(H.Func(), H.Make(2));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Act();
            for (int i4 = 0; i4 < 3; i4++)
            {
                sum = sum * 5 + H.Use(a0);
                x1 = H.Pass(H.Pass(H.Make(sum & 63)));
            }
            for (int i5 = 0; i5 < 3; i5++)
            {
                sum = sum * 5 + H.Use2(x1, a0);
                H.Next();
                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Pass((H.Rnd(2) == 0 ? H.Make(69) : H.Make(sum & 63))) : H.Make(13)));
                for (int i6 = 0; i6 < 3; i6++)
                {
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(x2, x1);
                            object x7 = x2;
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            Pair p8 = H.MakePair(H.Pass(H.Make(42)), x2);
                            object x9 = H.Pass(H.Make(38));
                            sum = sum * 5 + H.Use2(x1, H.Func());
                        }
                        GC.WaitForPendingFinalizers();
                        H.Direct();
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x10 = H.Func();
                                sum = sum * 5 + H.Use(x1);
                                continue;
                            }
                            C0.Touch();
                            H.Next();
                            C1.Touch();
                        }
                        catch (E2)
                        {
                            GC.WaitForPendingFinalizers();
                            try
                            {
                                x1 = H.Make(89);
                                object x11 = H.Make(95);
                                object x12 = H.Make(95);
                            }
                            catch (InvalidOperationException)
                            {
                                object x13 = a0;
                                sum = sum * 5 + H.Use2(H.Make(24), a0);
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(x2, H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                        }
                        H.Direct();
                    }
                    catch (E2)
                    {
                        H.Next();
                        H.Sort();
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        object x14 = H.Make(93);
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Sort();
                    GC.Collect();
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
            }
            sum = sum * 5 + H.Use2(null, H.Make(sum & 63));
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            Array.Sort(H.Two, H.Cmp);
            try
            {
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x2);
                    x2 = H.Make(82);
                }
                catch (E1)
                {
                    H.Next();
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(x2);
                    throw;
                }
                H.Direct();
                H.Next();
            }
            catch (E2)
            {
                x1 = H.Make(54);
                object x5 = H.Pass(H.Pass(H.Make(sum & 63)));
                sum = sum * 5 + H.Use2(x3, H.Make(40));
            }
            catch (Exception)
            {
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    x3 = H.Pass(H.Make(sum & 63));
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E2)
                {
                    try
                    {
                        object x6 = H.Make(51);
                        GC.Collect();
                        GC.Collect();
                    }
                    finally
                    {
                        C10.Touch();
                        object x7 = H.Pass(x2);
                        sum = sum * 5 + H.Use(a0);
                    }
                    object x8 = H.Func();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(x3);
                }
                object x9 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass((H.Rnd(2) == 0 ? x2 : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(23)))));
            }
            H.Next();
            x3 = x2;
            object x10 = H.Func();
            object x11 = Array.Find(H.Pairs, H.Find).Item1;
            sum = sum * 5 + H.Use(x2);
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
