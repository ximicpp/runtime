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
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                GC.Collect();
                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(57))), H.Make(sum & 63));
                a0 = H.Func();
                H.Act();
            }
            catch (E1) when (H.Use(x3) != 58)
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    sum = sum * 5 + H.Use2(H.Make(0), H.Make(48));
                    x1 = H.Make(sum & 63);
                    x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                    Array.Sort(H.Two, H.Cmp);
                    a0 = H.Make(sum & 63);
                }
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            }
            H.Next();
            try
            {
                a0 = H.Pass(H.Func());
                GC.Collect();
            }
            catch (E1) when (H.Use(x2) != 30)
            {
                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                sum = sum * 5 + H.Use(a0);
            }
            Array.Sort(H.Two, H.Cmp);
            object x6 = H.Make(71);
            H.Act();
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Sort();
            H.Next();
            sum = sum * 5 + H.Use2(a0, H.Make(22));
            try
            {
                a0 = H.Make(26);
                sum = sum * 5 + H.Use(x1);
                x1 = H.Make(11);
            }
            finally
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use(x1);
            }
            try
            {
                try
                {
                    a0 = H.Make(sum & 63);
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    H.Sort();
                    object x3 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
            }
            catch (E2)
            {
                object x4 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(31))) : H.Make(93));
                try
                {
                    object x5 = H.Make(52);
                    H.Next();
                    object x6 = H.Func();
                    H.Next();
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use2(x1, x1);
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                    throw;
                }
                H.Next();
                sum = sum * 5 + H.Use2(a0, H.Pass(x1));
            }
            catch (Exception) when (H.Use(a0) != 2)
            {
                sum = sum * 5 + H.Use2(x1, H.Make(32));
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : (H.Rnd(2) == 0 ? null : H.Make(31))));
                    }
                    else
                    {
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                }
                catch (Exception) when (H.Use(a0) != 14)
                {
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        sum = sum * 5 + H.Use(x1);
                        Pair p8 = H.MakePair(a0, x1);
                    }
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    H.Next();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                    throw;
                }
                H.Act();
                sum = sum * 5 + H.Use(x1);
            }
            GC.WaitForPendingFinalizers();
            H.Next();
            if (H.Rnd(3) == 0)
            {
                Pair p9 = H.MakePair((H.Rnd(2) == 0 ? a0 : a0), x1);
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    a0 = H.Pass(H.Make(sum & 63));
                    H.Sort();
                }
                finally
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(a0);
                }
                break;
            }
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                H.Act();
                a0 = (H.Rnd(2) == 0 ? null : H.Make(31));
            }
            catch (E2) when (H.Use(x1) != 44)
            {
                try
                {
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        sum = sum * 5 + H.Use(a0);
                        object x5 = H.Func();
                        Pair p6 = H.MakePair(x2, x1);
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x7 = H.Make(sum & 63);
                                x5 = H.Pass(H.Func());
                                sum = sum * 5 + H.Use2(x5, x7);
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                                H.Direct();
                                H.Next();
                            }
                            catch (Exception)
                            {
                                x1 = p6.A;
                                object x8 = H.Make(90);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            Array.Sort(H.Two, H.Cmp);
                            x1 = x5;
                            H.Act();
                        }
                        catch (InvalidOperationException)
                        {
                            object x9 = Array.Find(H.Pairs, H.Find).Item1;
                            H.Direct();
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                }
                catch (Exception)
                {
                    if (H.Rnd(3) == 0)
                    {
                        H.Direct();
                        object x10 = H.Make(24);
                        break;
                    }
                    else
                    {
                        sum = sum * 5 + H.Use(x1);
                    }
                    sum = sum * 5 + H.Use2(x1, H.Pass((H.Rnd(2) == 0 ? null : x2)));
                }
                H.Direct();
                sum = sum * 5 + H.Use(x2);
            }
            H.Act();
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(a0, H.Make(96));
            object x11 = x2;
            sum = sum * 5 + H.Use2(x11, Array.Find(H.Pairs, H.Find).Item1);
            object x12 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use2(x2, H.Make(0));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            x2 = H.Pass(H.Make(sum & 63));
            try
            {
                sum = sum * 5 + H.Use(x2);
                for (int i5 = 0; i5 < 3; i5++)
                {
                    object x6 = H.Make(57);
                    try
                    {
                        try
                        {
                            try
                            {
                                object x7 = H.Pass(null);
                            }
                            catch (E1) when (H.Use(x2) != 60)
                            {
                                object x8 = (H.Rnd(2) == 0 ? H.Make(80) : H.Make(sum & 63));
                                sum = sum * 5 + H.Use(x3);
                            }
                            catch (Exception)
                            {
                                a0 = H.Make(sum & 63);
                                GC.Collect();
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use(x1);
                            Pair p9 = H.MakePair(H.Func(), x6);
                        }
                        catch (E1) when (H.Use(x2) != 43)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(26));
                                sum = sum * 5 + H.Use(a0);
                                x1 = H.Func();
                                break;
                            }
                            sum = sum * 5 + H.Use2(x3, H.Pass(H.Pass(x3)));
                            throw;
                        }
                        catch (Exception) when (H.Use(x1) != 32)
                        {
                            object x10 = null;
                            H.Direct();
                            sum = sum * 5 + H.Use(x3);
                        }
                        C13.Touch();
                    }
                    catch (InvalidOperationException)
                    {
                        for (int i11 = 0; i11 < 2; i11++)
                        {
                            object x12 = H.Make(0);
                            object x13 = (H.Rnd(2) == 0 ? H.Pass(H.Pass(H.Make(38))) : x1);
                            if (H.Rnd(2) == 0)
                            {
                                object x14 = H.Make(4);
                            }
                        }
                        sum = sum * 5 + H.Use(x6);
                    }
                    catch (Exception)
                    {
                        a0 = H.Make(sum & 63);
                        for (int i15 = 0; i15 < 2; i15++)
                        {
                            try
                            {
                                object x16 = H.Make(0);
                            }
                            catch (E2) when (H.Use(x3) != 36)
                            {
                                x6 = H.Make(sum & 63);
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Direct();
                            Array.Sort(H.Two, H.Cmp);
                            x3 = H.Func();
                            sum = sum * 5 + H.Use(a0);
                        }
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()), x2);
                    }
                    H.Next();
                    Pair p17 = H.MakePair(H.Func(), x2);
                    object x18 = H.Make(33);
                    x2 = Array.Find(H.Pairs, H.Find).Item1;
                }
                object x19 = H.Make(sum & 63);
            }
            catch (E1) when (H.Use(x2) != 17)
            {
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(sum & 63));
                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, x3);
            }
            H.Sort();
            Array.Sort(H.Two, H.Cmp);
            Pair p20 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
            H.Next();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Array.Sort(H.Two, H.Cmp);
            a0 = H.Make(7);
            sum = sum * 5 + H.Use(a0);
            H.Sort();
            if (H.Rnd(3) == 0)
            {
                a0 = a0;
            }
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Func() : H.Make(46)));
                    GC.WaitForPendingFinalizers();
                }
                catch (E1) when (H.Use(a0) != 9)
                {
                    a0 = H.Pass(H.Pass(H.Func()));
                    sum = sum * 5 + H.Use2(H.Pass(H.Pass(x1)), H.Make(65));
                }
                catch (Exception)
                {
                    if (H.Rnd(2) == 0)
                    {
                        object x4 = H.Func();
                        sum = sum * 5 + H.Use(x4);
                        x4 = x4;
                        continue;
                    }
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                GC.Collect();
                try
                {
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63))));
                        object x5 = H.Make(sum & 63);
                    }
                    catch (E1)
                    {
                        Pair p6 = H.MakePair(H.Make(38), x1);
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? null : Array.Find(H.Pairs, H.Find).Item1), H.Make(23));
                    }
                    catch (Exception)
                    {
                        x1 = a0;
                        try
                        {
                            object x7 = null;
                            try
                            {
                                object x8 = H.Func();
                                Array.Sort(H.Two, H.Cmp);
                                H.Next();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Sort();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(a0);
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                }
                finally
                {
                    object x9 = Array.Find(H.Pairs, H.Find).Item1;
                    sum = sum * 5 + H.Use(a0);
                }
                sum = sum * 5 + H.Use(a0);
            }
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Make(sum & 63);
            if (H.Rnd(3) == 0)
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    Pair p7 = H.MakePair(H.Make(sum & 63), x3);
                    sum = sum * 5 + H.Use2(x5, Array.Find(H.Pairs, H.Find).Item1);
                    sum = sum * 5 + H.Use2(x1, H.Pass(H.Pass(H.Make(sum & 63))));
                }
            }
            else
            {
                H.Direct();
            }
            sum = sum * 5 + H.Use(x3);
            if (H.Rnd(2) == 0)
            {
                Pair p8 = H.MakePair(H.Make(31), x1);
                x1 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : Array.Find(H.Pairs, H.Find).Item1);
            }
            object x9 = (H.Rnd(2) == 0 ? x3 : (H.Rnd(2) == 0 ? x5 : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(36))));
            a0 = x1;
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(3) == 0)
            {
                a0 = H.Pass((H.Rnd(2) == 0 ? H.Make(84) : H.Make(sum & 63)));
                sum = sum * 5 + H.Use(x2);
                H.Next();
            }
            else
            {
                GC.WaitForPendingFinalizers();
            }
            H.Act();
            try
            {
                if (H.Rnd(3) == 0)
                {
                    object x4 = x1;
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                            GC.Collect();
                        }
                        finally
                        {
                            x4 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? a0 : H.Func()), H.Func());
                        }
                        GC.Collect();
                        sum = sum * 5 + H.Use(x2);
                    }
                    sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? a0 : H.Make(sum & 63)), H.Make(49));
                }
                GC.Collect();
                H.Next();
            }
            catch (E1) when (H.Use(a0) != 42)
            {
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use2(null, x2);
            }
            catch (Exception) when (H.Use(a0) != 26)
            {
                x2 = H.Func();
                x1 = null;
                sum = sum * 5 + H.Use(a0);
            }
            GC.Collect();
            object x5 = (H.Rnd(2) == 0 ? H.Make(6) : H.Make(sum & 63));
            GC.Collect();
            sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(61) : (H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(76)))));
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Pair p3 = H.MakePair(H.Make(sum & 63), x1);
            try
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    Array.Sort(H.Two, H.Cmp);
                    x1 = H.Make(sum & 63);
                    try
                    {
                        try
                        {
                            object x5 = H.Make(sum & 63);
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x5);
                                Array.Sort(H.Two, H.Cmp);
                                H.Next();
                            }
                            object x6 = Array.Find(H.Pairs, H.Find).Item1;
                            H.Direct();
                        }
                        catch (E2)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use(x1);
                                continue;
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Direct();
                    }
                    finally
                    {
                        try
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x7 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(H.Make(34), x7);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(90));
                            }
                            sum = sum * 5 + H.Use2(a0, null);
                        }
                        catch (InvalidOperationException) when (H.Use(x1) != 48)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        GC.Collect();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Sort();
                    a0 = H.Make(sum & 63);
                    object x8 = H.Pass(H.Make(96));
                }
                Array.Sort(H.Two, H.Cmp);
                a0 = Array.Find(H.Pairs, H.Find).Item1;
                C4.Touch();
            }
            finally
            {
                H.Sort();
                sum = sum * 5 + H.Use2(H.Func(), H.Pass(x1));
            }
            Pair p9 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), x1);
            object x10 = H.Make(63);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            object x3 = H.Func();
            Array.Sort(H.Two, H.Cmp);
            try
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    sum = sum * 5 + H.Use(x3);
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x3);
                            for (int i5 = 0; i5 < 2; i5++)
                            {
                                H.Next();
                                C13.Touch();
                                H.Sort();
                            }
                            continue;
                        }
                        else
                        {
                            a0 = H.Make(sum & 63);
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(69) : H.Make(25)));
                                C5.Touch();
                            }
                        }
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use(x1);
                            continue;
                        }
                        a0 = H.Make(sum & 63);
                        GC.Collect();
                    }
                    catch (Exception)
                    {
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x7 = H.Make(75);
                                sum = sum * 5 + H.Use2(x7, H.Make(56));
                                GC.Collect();
                            }
                            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                            C11.Touch();
                        }
                        sum = sum * 5 + H.Use(x3);
                    }
                    object x8 = (H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? H.Make(53) : H.Make(sum & 63))));
                }
                H.Direct();
            }
            catch (E2) when (H.Use(x1) != 39)
            {
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x1 : H.Make(20)), x1);
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                object x9 = H.Make(31);
                GC.Collect();
                sum = sum * 5 + H.Use(x3);
            }
            Array.Sort(H.Two, H.Cmp);
            x3 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(x1);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(a0, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                if (H.Rnd(2) == 0)
                {
                    sum = sum * 5 + H.Use(x1);
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Pass(a0));
                        sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x1, H.Func());
                                C11.Touch();
                                H.Act();
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                                x1 = a0;
                                sum = sum * 5 + H.Use(a0);
                            }
                            Pair p5 = H.MakePair(H.Make(sum & 63), x1);
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(95));
                                a0 = H.Make(6);
                                Array.Sort(H.Two, H.Cmp);
                                GC.Collect();
                            }
                            catch (E1)
                            {
                                GC.WaitForPendingFinalizers();
                                Pair p6 = H.MakePair(H.Make(72), x1);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Act();
                            Array.Sort(H.Two, H.Cmp);
                        }
                        catch (E1)
                        {
                            a0 = Array.Find(H.Pairs, H.Find).Item1;
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(33) : x1), x1);
                        }
                        H.Act();
                        try
                        {
                            a0 = H.Make(43);
                            GC.WaitForPendingFinalizers();
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            try
                            {
                                H.Act();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 45)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(H.Make(8), H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(5) : H.Make(46)))));
                                throw;
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception) when (H.Use(x1) != 50)
                        {
                            object x7 = x1;
                            sum = sum * 5 + H.Use2(a0, H.Make(2));
                        }
                        H.Sort();
                    }
                }
                else
                {
                    a0 = a0;
                    H.Next();
                }
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(x1, a0);
            }
            H.Direct();
            a0 = H.Make(80);
            sum = sum * 5 + H.Use2(x1, H.Func());
            GC.Collect();
        }
        sum = sum * 5 + H.Use2(H.Pass(H.Pass(x1)), (H.Rnd(2) == 0 ? x1 : Array.Find(H.Pairs, H.Find).Item1));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            C9.Touch();
            x2 = H.Make(sum & 63);
            H.Act();
            try
            {
                try
                {
                    try
                    {
                        H.Next();
                        object x5 = H.Func();
                        try
                        {
                            object x6 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : x2);
                            H.Act();
                        }
                        catch (InvalidOperationException)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Make(29) : H.Make(sum & 63)));
                        throw;
                    }
                    catch (Exception) when (H.Use(x3) != 45)
                    {
                        object x7 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x3, Array.Find(H.Pairs, H.Find).Item1);
                    }
                    C12.Touch();
                    sum = sum * 5 + H.Use(a0);
                }
                finally
                {
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use2(H.Make(31), H.Make(sum & 63));
                }
                Array.Sort(H.Two, H.Cmp);
                C8.Touch();
                a0 = H.Make(sum & 63);
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                sum = sum * 5 + H.Use(x2);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x3);
                sum = sum * 5 + H.Use(x3);
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            a0 = H.Pass(x2);
            try
            {
                sum = sum * 5 + H.Use(x1);
                H.Act();
            }
            catch (InvalidOperationException)
            {
                Pair p5 = H.MakePair(H.Make(sum & 63), x3);
                C6.Touch();
                sum = sum * 5 + H.Use(a0);
            }
            C2.Touch();
            GC.Collect();
            object x6 = H.Make(92);
        }
        sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? x2 : H.Pass((H.Rnd(2) == 0 ? H.Make(17) : H.Make(sum & 63)))));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            x2 = H.Make(16);
            Array.Sort(H.Two, H.Cmp);
            x1 = H.Make(sum & 63);
            for (int i4 = 0; i4 < 2; i4++)
            {
                if (H.Rnd(3) == 0)
                {
                    Pair p5 = H.MakePair(H.Func(), x1);
                    break;
                }
                else
                {
                    try
                    {
                        try
                        {
                            try
                            {
                                x1 = Array.Find(H.Pairs, H.Find).Item1;
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                sum = sum * 5 + H.Use(x1);
                                Pair p6 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x2);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        catch (Exception)
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Next();
                        H.Next();
                    }
                    catch (E2)
                    {
                        try
                        {
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception) when (H.Use(x2) != 37)
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            object x7 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x2);
                            throw;
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(a0, H.Func());
                        throw;
                    }
                    GC.WaitForPendingFinalizers();
                    H.Next();
                }
                sum = sum * 5 + H.Use(a0);
                x2 = H.Pass((H.Rnd(2) == 0 ? H.Make(sum & 63) : x2));
                a0 = Array.Find(H.Pairs, H.Find).Item1;
            }
            object x8 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
            x8 = (H.Rnd(2) == 0 ? H.Pass(H.Make(6)) : H.Func());
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                if (H.Rnd(2) == 0)
                {
                    object x4 = H.Pass(H.Pass(H.Make(sum & 63)));
                    H.Next();
                }
                x2 = H.Pass(H.Make(77));
                x1 = Array.Find(H.Pairs, H.Find).Item1;
            }
            sum = sum * 5 + H.Use(x2);
            object x5 = H.Make(45);
            Pair p6 = H.MakePair(a0, x2);
            if (H.Rnd(2) == 0)
            {
                Array.Sort(H.Two, H.Cmp);
                H.Direct();
                continue;
            }
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(a0);
                for (int i3 = 0; i3 < 2; i3++)
                {
                    x1 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(sum & 63)));
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        try
                        {
                            try
                            {
                                Pair p5 = H.MakePair(H.Func(), x1);
                            }
                            catch (Exception) when (H.Use(a0) != 48)
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Make(sum & 63))), H.Pass(H.Make(5)));
                                sum = sum * 5 + H.Use(x1);
                            }
                            C8.Touch();
                            sum = sum * 5 + H.Use(a0);
                            H.Act();
                        }
                        catch (E2)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                x1 = H.Make(90);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(a0, H.Func());
                            }
                            sum = sum * 5 + H.Use2(x1, a0);
                        }
                        catch (Exception)
                        {
                            H.Act();
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        Array.Sort(H.Two, H.Cmp);
                        C0.Touch();
                        Pair p6 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(11))), a0);
                        sum = sum * 5 + H.Use(x1);
                    }
                    Array.Sort(H.Two, H.Cmp);
                    x1 = H.Make(sum & 63);
                }
                break;
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Func());
            H.Next();
            object x7 = H.Make(sum & 63);
            sum = sum * 5 + H.Use(a0);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(object a0, int sum)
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
                        for (int i3 = 0; i3 < 2; i3++)
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            Array.Sort(H.Two, H.Cmp);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (Exception)
                    {
                        Pair p4 = H.MakePair(H.Make(sum & 63), a0);
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    C12.Touch();
                    H.Act();
                    try
                    {
                        GC.Collect();
                        try
                        {
                            try
                            {
                                a0 = null;
                                sum = sum * 5 + H.Use(a0);
                                H.Next();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? x1 : H.Func()));
                                object x5 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Sort();
                        }
                        catch (InvalidOperationException)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                H.Sort();
                                C4.Touch();
                            }
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Direct();
                            }
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            H.Act();
                            sum = sum * 5 + H.Use(x1);
                        }
                    }
                    catch (E1) when (H.Use(a0) != 26)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Act();
                }
                catch (E1)
                {
                    x1 = H.Make(84);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception) when (H.Use(a0) != 17)
                {
                    sum = sum * 5 + H.Use(x1);
                    GC.Collect();
                    sum = sum * 5 + H.Use2(H.Make(99), H.Make(59));
                    throw;
                }
                H.Direct();
                H.Sort();
            }
            catch (Exception)
            {
                object x7 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(a0);
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(H.Func(), H.Make(99));
            x1 = H.Make(82);
            Pair p8 = H.MakePair(H.Make(sum & 63), a0);
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            C12.Touch();
            try
            {
                try
                {
                    if (H.Rnd(2) == 0)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), null);
                            sum = sum * 5 + H.Use(a0);
                            C9.Touch();
                        }
                        catch (InvalidOperationException) when (H.Use(x1) != 31)
                        {
                            x1 = H.Make(31);
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x1, H.Make(92));
                                Pair p3 = H.MakePair(H.Pass(H.Make(62)), x1);
                                H.Next();
                            }
                            finally
                            {
                                a0 = H.Func();
                                sum = sum * 5 + H.Use2(H.Make(80), H.Make(sum & 63));
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                        }
                        catch (Exception) when (H.Use(x1) != 28)
                        {
                            sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Make(sum & 63));
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(42), H.Func());
                                H.Next();
                            }
                            catch (E1)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(72)), H.Func());
                                throw;
                            }
                            H.Act();
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(57));
                            throw;
                        }
                    }
                    H.Next();
                    sum = sum * 5 + H.Use2(x1, H.Func());
                    H.Direct();
                }
                finally
                {
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        sum = sum * 5 + H.Use(x1);
                        if (H.Rnd(3) == 0)
                        {
                            C13.Touch();
                            for (int i5 = 0; i5 < 3; i5++)
                            {
                                Pair p6 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), Array.Find(H.Pairs, H.Find).Item1);
                                GC.WaitForPendingFinalizers();
                            }
                            if (H.Rnd(3) == 0)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(88)), H.Make(92));
                                break;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                        }
                        Pair p7 = H.MakePair(a0, a0);
                        x1 = H.Make(80);
                    }
                    a0 = (H.Rnd(2) == 0 ? null : (H.Rnd(2) == 0 ? null : H.Func()));
                    sum = sum * 5 + H.Use2(a0, a0);
                }
                H.Direct();
                H.Next();
                H.Act();
                H.Sort();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use(x1);
                a0 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(a0);
                throw;
            }
            H.Direct();
            object x8 = H.Make(0);
            object x9 = x8;
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            try
            {
                try
                {
                    H.Sort();
                }
                finally
                {
                    try
                    {
                        H.Act();
                        x2 = a0;
                        GC.Collect();
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use2(x1, H.Make(94));
                        for (int i4 = 0; i4 < 3; i4++)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                x2 = H.Make(sum & 63);
                            }
                            H.Direct();
                            H.Direct();
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception) when (H.Use(x2) != 6)
                    {
                        H.Next();
                        H.Act();
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        throw;
                    }
                    if (H.Rnd(2) == 0)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            sum = sum * 5 + H.Use2(x1, H.Make(34));
                        }
                        else
                        {
                            Pair p5 = H.MakePair(x2, a0);
                        }
                    }
                    else
                    {
                        x2 = x1;
                        Pair p6 = H.MakePair(H.Pass(x2), x2);
                    }
                    sum = sum * 5 + H.Use(x2);
                }
                sum = sum * 5 + H.Use2(H.Make(35), (H.Rnd(2) == 0 ? H.Make(sum & 63) : (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)) : x2)));
                C10.Touch();
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(a0);
            x1 = a0;
            x2 = H.Func();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = H.Func();
            object x3 = H.Pass(H.Pass(H.Make(12)));
            for (int i4 = 0; i4 < 2; i4++)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    sum = sum * 5 + H.Use(a0);
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        object x6 = H.Make(14);
                        H.Direct();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E1) when (H.Use(x1) != 27)
                    {
                        sum = sum * 5 + H.Use2(x3, H.Pass(H.Pass(H.Make(sum & 63))));
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    catch (Exception)
                    {
                        a0 = H.Make(72);
                        sum = sum * 5 + H.Use2(H.Make(47), H.Make(22));
                    }
                    H.Next();
                }
                if (H.Rnd(3) == 0)
                {
                    try
                    {
                        x1 = H.Pass(H.Pass(H.Make(sum & 63)));
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(x1, Array.Find(H.Pairs, H.Find).Item1);
                            sum = sum * 5 + H.Use(x3);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (InvalidOperationException)
                    {
                        sum = sum * 5 + H.Use2(a0, H.Pass(x1));
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                }
                else
                {
                    H.Direct();
                }
                sum = sum * 5 + H.Use2(H.Make(sum & 63), null);
            }
            for (int i7 = 0; i7 < 3; i7++)
            {
                if (H.Rnd(2) == 0)
                {
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        if (H.Rnd(2) == 0)
                        {
                            x3 = x1;
                            sum = sum * 5 + H.Use(x1);
                        }
                        a0 = H.Make(sum & 63);
                    }
                    catch (Exception) when (H.Use(a0) != 32)
                    {
                        H.Act();
                        H.Next();
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? x3 : H.Make(sum & 63)), H.Pass(H.Pass(H.Make(sum & 63))));
                        throw;
                    }
                    catch (Exception)
                    {
                        Pair p8 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x3);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                    object x9 = H.Make(37);
                    break;
                }
                else
                {
                    H.Sort();
                    GC.Collect();
                }
                sum = sum * 5 + H.Use(a0);
                x1 = H.Make(51);
                x1 = H.Pass(null);
            }
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                x2 = a0;
                                x3 = x3;
                                H.Next();
                            }
                            catch (Exception)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use2(H.Make(72), a0);
                            }
                            Pair p7 = H.MakePair(H.Make(sum & 63), a0);
                        }
                        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(54)), a0);
                    }
                    for (int i8 = 0; i8 < 3; i8++)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use(x1);
                        a0 = H.Make(72);
                    }
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                    try
                    {
                        H.Act();
                        for (int i9 = 0; i9 < 3; i9++)
                        {
                            object x10 = H.Make(sum & 63);
                            object x11 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63));
                            x1 = Array.Find(H.Pairs, H.Find).Item1;
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                H.Next();
                            }
                            catch (E1) when (H.Use(x1) != 14)
                            {
                                object x12 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(x11);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(77));
                            }
                            C9.Touch();
                            H.Direct();
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        object x13 = H.Make(92);
                        sum = sum * 5 + H.Use(x2);
                    }
                    a0 = x1;
                }
                x3 = H.Make(sum & 63);
                H.Next();
            }
            catch (InvalidOperationException)
            {
                Pair p14 = H.MakePair(H.Func(), x3);
                a0 = x2;
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception) when (H.Use(x3) != 54)
            {
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            H.Next();
            object x15 = H.Pass(H.Make(21));
            H.Next();
            x3 = H.Func();
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x3);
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
                H.Next();
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        a0 = x1;
                        sum = sum * 5 + H.Use(a0);
                        sum = sum * 5 + H.Use2(H.Make(99), x2);
                    }
                    catch (InvalidOperationException) when (H.Use(x1) != 9)
                    {
                        if (H.Rnd(3) == 0)
                        {
                            Array.Sort(H.Two, H.Cmp);
                        }
                        else
                        {
                            try
                            {
                                object x4 = x1;
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                            }
                            catch (E1) when (H.Use(a0) != 33)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), a0);
                            }
                            catch (Exception) when (H.Use(a0) != 53)
                            {
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Pass(H.Make(2)))), a0);
                                sum = sum * 5 + H.Use2(H.Make(17), Array.Find(H.Pairs, H.Find).Item1);
                                throw;
                            }
                            H.Sort();
                        }
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    catch (Exception)
                    {
                        try
                        {
                            object x5 = H.Pass(H.Make(77));
                        }
                        catch (E2) when (H.Use(a0) != 12)
                        {
                            Pair p6 = H.MakePair(H.Pass(H.Func()), a0);
                            a0 = H.Make(96);
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x2);
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            try
                            {
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (InvalidOperationException)
                            {
                                object x7 = H.Pass(H.Make(44));
                                sum = sum * 5 + H.Use(x2);
                            }
                            catch (Exception)
                            {
                                object x8 = H.Make(sum & 63);
                                Pair p9 = H.MakePair(H.Func(), a0);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(2));
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x1, H.Make(24));
                        throw;
                    }
                    GC.WaitForPendingFinalizers();
                    Array.Sort(H.Two, H.Cmp);
                }
                else
                {
                    object x10 = x2;
                }
                GC.WaitForPendingFinalizers();
            }
            finally
            {
                sum = sum * 5 + H.Use(a0);
                x1 = H.Make(20);
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            object x11 = x1;
            a0 = H.Pass(x2);
            x11 = H.Make(sum & 63);
            a0 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F21(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                Pair p5 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, x1);
                H.Next();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(H.Make(38), (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()));
                throw;
            }
            Array.Sort(H.Two, H.Cmp);
            C6.Touch();
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use(a0);
            try
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                    }
                    finally
                    {
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                x1 = x1;
                            }
                            catch (E1) when (H.Use(x1) != 16)
                            {
                                x2 = (H.Rnd(2) == 0 ? H.Make(97) : H.Make(57));
                                object x7 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(a0, x2);
                            }
                            a0 = H.Pass(H.Func());
                            sum = sum * 5 + H.Use(x3);
                        }
                        x2 = (H.Rnd(2) == 0 ? H.Make(32) : null);
                        sum = sum * 5 + H.Use(x1);
                    }
                }
                else
                {
                    sum = sum * 5 + H.Use2(x2, x2);
                    H.Act();
                }
                object x8 = H.Make(sum & 63);
                H.Act();
            }
            catch (InvalidOperationException)
            {
                x3 = null;
                sum = sum * 5 + H.Use2(H.Make(85), x3);
                sum = sum * 5 + H.Use(a0);
            }
            GC.WaitForPendingFinalizers();
        }
        sum = sum * 5 + H.Use2(H.Make(89), H.Make(60));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F22(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                try
                {
                    sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                    Pair p5 = H.MakePair(H.Make(10), a0);
                }
                finally
                {
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(x1);
                }
                GC.WaitForPendingFinalizers();
                object x6 = null;
                x2 = H.Pass(H.Pass(x3));
            }
            if (H.Rnd(3) == 0)
            {
                if (H.Rnd(3) == 0)
                {
                    H.Direct();
                    x2 = H.Make(98);
                    Array.Sort(H.Two, H.Cmp);
                }
                else
                {
                    try
                    {
                        a0 = x3;
                        sum = sum * 5 + H.Use2(x3, H.Make(66));
                        C2.Touch();
                    }
                    catch (E1)
                    {
                        sum = sum * 5 + H.Use(x2);
                        H.Direct();
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Direct();
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        a0 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                        Array.Sort(H.Two, H.Cmp);
                        x2 = H.Func();
                    }
                }
                GC.WaitForPendingFinalizers();
            }
            object x8 = H.Make(78);
            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
            H.Direct();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F23(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use2(x1, a0);
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    Array.Sort(H.Two, H.Cmp);
                    try
                    {
                        try
                        {
                            object x4 = x1;
                            Array.Sort(H.Two, H.Cmp);
                        }
                        finally
                        {
                            H.Next();
                            sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                        }
                        C5.Touch();
                        sum = sum * 5 + H.Use(a0);
                        H.Direct();
                    }
                    catch (Exception) when (H.Use(a0) != 32)
                    {
                        sum = sum * 5 + H.Use(a0);
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            x1 = a0;
                            try
                            {
                                x1 = H.Make(sum & 63);
                                Pair p6 = H.MakePair(H.Pass(H.Func()), a0);
                                sum = sum * 5 + H.Use(a0);
                                GC.Collect();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(H.Make(86), H.Pass(H.Make(sum & 63)));
                                sum = sum * 5 + H.Use(x1);
                            }
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    H.Next();
                }
                catch (E1)
                {
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception)
                {
                    object x7 = (H.Rnd(2) == 0 ? H.Pass(x1) : H.Make(sum & 63));
                    object x8 = x7;
                    sum = sum * 5 + H.Use(a0);
                }
                H.Direct();
                Array.Sort(H.Two, H.Cmp);
                H.Next();
                a0 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63));
                sum = sum * 5 + H.Use2(H.Make(sum & 63), null);
            }
            object x9 = H.Make(87);
            sum = sum * 5 + H.Use(x9);
            x1 = H.Func();
            GC.Collect();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F24(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            Pair p4 = H.MakePair(H.Func(), x2);
            object x5 = H.Make(82);
            Array.Sort(H.Two, H.Cmp);
            object x6 = H.Make(sum & 63);
            x1 = H.Func();
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F25(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Direct();
            H.Act();
            H.Next();
            H.Direct();
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F26(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            x2 = H.Func();
            if (H.Rnd(2) == 0)
            {
                try
                {
                    x1 = H.Make(sum & 63);
                    H.Direct();
                    H.Next();
                }
                finally
                {
                    try
                    {
                        sum = sum * 5 + H.Use(a0);
                        object x5 = H.Make(sum & 63);
                    }
                    catch (E1)
                    {
                        try
                        {
                            x1 = H.Make(sum & 63);
                            x3 = H.Make(sum & 63);
                            if (H.Rnd(2) == 0)
                            {
                                H.Sort();
                                Pair p6 = H.MakePair(x2, x1);
                            }
                            else
                            {
                                Pair p7 = H.MakePair((H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(89) : H.Make(26)) : H.Make(sum & 63)), x3);
                                Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                            }
                        }
                        catch (E1)
                        {
                            sum = sum * 5 + H.Use(x1);
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(a0);
                            throw;
                        }
                        catch (Exception) when (H.Use(x1) != 39)
                        {
                            sum = sum * 5 + H.Use(x2);
                            x2 = x2;
                            sum = sum * 5 + H.Use(x3);
                            throw;
                        }
                        sum = sum * 5 + H.Use(x1);
                        throw;
                    }
                    H.Next();
                    sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)));
                }
                Array.Sort(H.Two, H.Cmp);
            }
            else
            {
                sum = sum * 5 + H.Use(a0);
                Array.Sort(H.Two, H.Cmp);
            }
            object x9 = x1;
            Pair p10 = H.MakePair(H.Make(20), x9);
            p10 = H.MakePair(a0, H.Func());
        }
        sum = sum * 5 + H.Use2(x1, H.Func());
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F27(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use(x1);
            for (int i3 = 0; i3 < 3; i3++)
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    try
                    {
                        GC.Collect();
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use(x1);
                        sum = sum * 5 + H.Use2(a0, x1);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            try
                            {
                                object x5 = H.Make(67);
                                sum = sum * 5 + H.Use2(x5, H.Make(74));
                                object x6 = x5;
                            }
                            finally
                            {
                                Pair p7 = H.MakePair(H.Pass(H.Func()), x1);
                                object x8 = H.Make(49);
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.WaitForPendingFinalizers();
                            H.Direct();
                        }
                        finally
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                        }
                        H.Act();
                        try
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use(x1);
                                x1 = H.Pass(H.Func());
                                H.Next();
                            }
                            finally
                            {
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Func())), H.Make(10));
                            }
                            H.Next();
                            object x9 = H.Func();
                            H.Direct();
                        }
                        finally
                        {
                            try
                            {
                                object x10 = H.Make(sum & 63);
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            x1 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        H.Next();
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Act();
                    Array.Sort(H.Two, H.Cmp);
                }
                a0 = a0;
                C10.Touch();
                Pair p11 = H.MakePair(H.Make(sum & 63), a0);
            }
            Pair p12 = H.MakePair((H.Rnd(2) == 0 ? H.Make(17) : H.Make(sum & 63)), a0);
            H.Sort();
        }
        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? a0 : H.Make(21)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F28(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            GC.WaitForPendingFinalizers();
            for (int i4 = 0; i4 < 2; i4++)
            {
                object x5 = H.Func();
                try
                {
                    try
                    {
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            for (int i6 = 0; i6 < 3; i6++)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use2(x1, H.Func());
                            }
                            try
                            {
                                object x7 = H.Make(38);
                                C14.Touch();
                                Array.Sort(H.Two, H.Cmp);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1)
                            {
                                sum = sum * 5 + H.Use(x2);
                                x5 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use(x5);
                            }
                            catch (Exception)
                            {
                                x2 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x1);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            H.Next();
                        }
                        catch (Exception)
                        {
                            Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                            sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                        }
                        sum = sum * 5 + H.Use(x5);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                        C5.Touch();
                    }
                    catch (InvalidOperationException)
                    {
                        a0 = H.Make(94);
                        C4.Touch();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Direct();
                    H.Next();
                }
                catch (InvalidOperationException)
                {
                    H.Sort();
                    H.Next();
                    sum = sum * 5 + H.Use(x1);
                }
                catch (Exception)
                {
                    object x9 = x5;
                    object x10 = null;
                    sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                }
                H.Next();
                sum = sum * 5 + H.Use2(x5, H.Make(sum & 63));
            }
            H.Direct();
            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
            sum = sum * 5 + H.Use(x2);
            Pair p11 = H.MakePair(null, a0);
            Pair p12 = H.MakePair(x1, a0);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F29(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            if (H.Rnd(3) == 0)
            {
                sum = sum * 5 + H.Use(a0);
                a0 = H.Make(sum & 63);
            }
            else
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    if (H.Rnd(2) == 0)
                    {
                        H.Next();
                        x1 = H.Make(sum & 63);
                        object x6 = H.Make(92);
                        break;
                    }
                    else
                    {
                        if (H.Rnd(3) == 0)
                        {
                            GC.Collect();
                            object x7 = x1;
                            Pair p8 = H.MakePair(H.Func(), x3);
                            continue;
                        }
                        for (int i9 = 0; i9 < 2; i9++)
                        {
                            try
                            {
                                a0 = H.Make(sum & 63);
                                object x10 = H.Make(sum & 63);
                            }
                            catch (E1)
                            {
                                object x11 = H.Make(89);
                                Pair p12 = H.MakePair(a0, x2);
                                sum = sum * 5 + H.Use(x3);
                            }
                            H.Direct();
                            try
                            {
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass((H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)))));
                            }
                            catch (E1) when (H.Use(x1) != 14)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use2(x2, H.Func());
                            }
                            a0 = H.Make(sum & 63);
                            x1 = null;
                            try
                            {
                                Pair p13 = H.MakePair(x3, x2);
                                sum = sum * 5 + H.Use2(H.Pass(null), H.Make(64));
                                H.Direct();
                            }
                            catch (E1)
                            {
                                object x14 = H.Make(4);
                                sum = sum * 5 + H.Use(x2);
                                throw;
                            }
                            H.Act();
                        }
                    }
                    H.Sort();
                    x3 = H.Pass(x3);
                }
            }
            sum = sum * 5 + H.Use(x1);
            sum = sum * 5 + H.Use2(a0, x3);
            x1 = H.Make(25);
            sum = sum * 5 + H.Use(x3);
            Pair p15 = H.MakePair(H.Func(), x1);
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : H.Make(75)), H.Make(17));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F30(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            Array.Sort(H.Two, H.Cmp);
            H.Direct();
            a0 = a0;
            if (H.Rnd(2) == 0)
            {
                H.Next();
                if (H.Rnd(3) == 0)
                {
                    a0 = H.Make(12);
                    try
                    {
                        object x3 = x1;
                        x3 = H.Make(73);
                        H.Act();
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use2(x1, a0);
                        try
                        {
                            sum = sum * 5 + H.Use2(H.Make(91), H.Func());
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(9));
                            H.Direct();
                        }
                        catch (E1) when (H.Use(x1) != 52)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x1);
                            throw;
                        }
                        catch (Exception)
                        {
                            Pair p4 = H.MakePair(Array.Find(H.Pairs, H.Find).Item1, a0);
                            sum = sum * 5 + H.Use2(a0, H.Make(60));
                        }
                        H.Act();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Act();
                    H.Act();
                }
            }
            try
            {
                x1 = H.Make(88);
                H.Sort();
            }
            finally
            {
                Pair p5 = H.MakePair(H.Pass(H.Make(29)), a0);
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(H.Make(49), (H.Rnd(2) == 0 ? null : H.Pass(a0)));
            }
            Array.Sort(H.Two, H.Cmp);
            if (H.Rnd(3) == 0)
            {
                try
                {
                    a0 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use(a0);
                }
                catch (E1)
                {
                    x1 = (H.Rnd(2) == 0 ? H.Pass(H.Make(0)) : Array.Find(H.Pairs, H.Find).Item1);
                    sum = sum * 5 + H.Use2(x1, H.Make(77));
                }
                catch (Exception) when (H.Use(a0) != 6)
                {
                    C5.Touch();
                    if (H.Rnd(3) == 0)
                    {
                        H.Next();
                        object x6 = a0;
                        x6 = H.Make(34);
                    }
                    sum = sum * 5 + H.Use2(x1, H.Func());
                }
                Array.Sort(H.Two, H.Cmp);
                if (H.Rnd(3) == 0)
                {
                    H.Sort();
                    x1 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(H.Pass(a0), H.Make(88));
                    continue;
                }
                a0 = H.Make(sum & 63);
            }
        }
        sum = sum * 5 + H.Use2(x1, H.Make(88));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F31(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            object x5 = H.Pass(H.Func());
            try
            {
                a0 = H.Make(58);
                sum = sum * 5 + H.Use(a0);
                H.Sort();
            }
            finally
            {
                H.Next();
                sum = sum * 5 + H.Use(x5);
            }
            GC.Collect();
            sum = sum * 5 + H.Use2(H.Func(), Array.Find(H.Pairs, H.Find).Item1);
            object x6 = H.Make(55);
            H.Next();
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(11));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F32(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            C3.Touch();
            x1 = H.Func();
            sum = sum * 5 + H.Use2(a0, H.Func());
            H.Next();
            GC.WaitForPendingFinalizers();
            try
            {
                Array.Sort(H.Two, H.Cmp);
                H.Next();
            }
            catch (Exception) when (H.Use(a0) != 23)
            {
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x1);
                }
                x1 = H.Make(8);
                sum = sum * 5 + H.Use(a0);
            }
            catch (Exception)
            {
                try
                {
                    for (int i3 = 0; i3 < 2; i3++)
                    {
                        Array.Sort(H.Two, H.Cmp);
                        object x4 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Direct();
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        object x6 = H.Func();
                        Pair p7 = H.MakePair(x6, x1);
                    }
                }
                catch (E1)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(a0, H.Pass(H.Make(sum & 63)));
                }
                H.Next();
                sum = sum * 5 + H.Use(x1);
            }
            GC.Collect();
            C4.Touch();
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F33(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
            try
            {
                Array.Sort(H.Two, H.Cmp);
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception) when (H.Use(a0) != 32)
            {
                x1 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Pass(x2));
            }
            catch (Exception)
            {
                a0 = a0;
                try
                {
                    sum = sum * 5 + H.Use(x1);
                    H.Next();
                }
                catch (Exception)
                {
                    Pair p5 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                    try
                    {
                        x3 = H.Make(sum & 63);
                        GC.Collect();
                    }
                    catch (E1)
                    {
                        try
                        {
                            object x6 = H.Func();
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : x2), H.Make(9));
                            GC.Collect();
                            H.Sort();
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.Collect();
                        H.Direct();
                        sum = sum * 5 + H.Use2(x2, a0);
                    }
                    catch (Exception)
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                }
                H.Next();
                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63)));
            }
            H.Next();
            Pair p7 = H.MakePair((H.Rnd(2) == 0 ? H.Make(58) : H.Make(sum & 63)), x1);
            p7 = H.MakePair(x2, (H.Rnd(2) == 0 ? H.Pass(Array.Find(H.Pairs, H.Find).Item1) : H.Pass(H.Func())));
            object x8 = Array.Find(H.Pairs, H.Find).Item1;
            H.Sort();
            Pair p9 = H.MakePair(H.Pass(x2), x1);
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F34(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            a0 = x3;
            try
            {
                H.Direct();
                sum = sum * 5 + H.Use(x3);
                H.Next();
            }
            finally
            {
                try
                {
                    try
                    {
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            C14.Touch();
                            GC.Collect();
                            try
                            {
                                object x6 = x2;
                                H.Next();
                            }
                            catch (Exception)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            C9.Touch();
                            sum = sum * 5 + H.Use(x3);
                        }
                        Pair p7 = H.MakePair(H.Make(sum & 63), x3);
                        H.Sort();
                    }
                    catch (Exception)
                    {
                        sum = sum * 5 + H.Use(a0);
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    H.Direct();
                }
                catch (E1)
                {
                    x3 = H.Pass(H.Make(sum & 63));
                    sum = sum * 5 + H.Use(x3);
                }
                C14.Touch();
                sum = sum * 5 + H.Use(x2);
            }
            x2 = H.Make(68);
            try
            {
                object x8 = H.Pass(H.Make(sum & 63));
                Array.Sort(H.Two, H.Cmp);
            }
            catch (InvalidOperationException)
            {
                try
                {
                    for (int i9 = 0; i9 < 2; i9++)
                    {
                        try
                        {
                            x3 = a0;
                            x3 = H.Make(sum & 63);
                            GC.Collect();
                        }
                        catch (Exception) when (H.Use(x1) != 43)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception) when (H.Use(x2) != 28)
                        {
                            sum = sum * 5 + H.Use(x1);
                            sum = sum * 5 + H.Use(x3);
                        }
                        C12.Touch();
                        H.Direct();
                        H.Next();
                        sum = sum * 5 + H.Use(x1);
                        x3 = x3;
                    }
                    H.Next();
                }
                catch (E2)
                {
                    GC.WaitForPendingFinalizers();
                    sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                }
                Array.Sort(H.Two, H.Cmp);
                x2 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use(x3);
            }
            catch (Exception)
            {
                object x10 = (H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Func()));
                sum = sum * 5 + H.Use(x2);
            }
            H.Next();
            sum = sum * 5 + H.Use2(a0, H.Func());
            H.Act();
            x1 = null;
        }
        sum = sum * 5 + H.Use(x2);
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
                x1 = a0;
            }
            catch (Exception)
            {
                H.Next();
                Pair p5 = H.MakePair(H.Make(1), x3);
                sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Func() : H.Make(11)), H.Make(54));
            }
            H.Next();
            Array.Sort(H.Two, H.Cmp);
            try
            {
                H.Next();
                H.Direct();
                H.Direct();
            }
            catch (E2) when (H.Use(x3) != 21)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            }
            GC.WaitForPendingFinalizers();
            try
            {
                try
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        sum = sum * 5 + H.Use(x3);
                        try
                        {
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (E2)
                        {
                            for (int i7 = 0; i7 < 2; i7++)
                            {
                                Pair p8 = H.MakePair((H.Rnd(2) == 0 ? H.Make(13) : H.Make(74)), a0);
                                H.Sort();
                                H.Next();
                            }
                            sum = sum * 5 + H.Use2(x1, x3);
                        }
                        catch (Exception)
                        {
                            x2 = H.Pass(H.Make(sum & 63));
                            GC.Collect();
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        x3 = x3;
                    }
                    object x9 = null;
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (Exception)
                {
                    H.Direct();
                    sum = sum * 5 + H.Use(a0);
                }
                H.Next();
                sum = sum * 5 + H.Use(a0);
            }
            finally
            {
                Pair p10 = H.MakePair(H.Make(sum & 63), x3);
                sum = sum * 5 + H.Use2(x3, H.Make(62));
            }
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(H.Make(65), (H.Rnd(2) == 0 ? H.Make(61) : H.Pass((H.Rnd(2) == 0 ? H.Make(81) : H.Make(sum & 63)))));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F36(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            object x4 = H.Pass(H.Pass(H.Func()));
            try
            {
                sum = sum * 5 + H.Use(x2);
                if (H.Rnd(3) == 0)
                {
                    sum = sum * 5 + H.Use(x2);
                    C0.Touch();
                }
                for (int i5 = 0; i5 < 3; i5++)
                {
                    for (int i6 = 0; i6 < 2; i6++)
                    {
                        x4 = H.Make(45);
                        try
                        {
                            H.Next();
                        }
                        catch (Exception)
                        {
                            try
                            {
                                Pair p7 = H.MakePair(H.Func(), x4);
                            }
                            catch (Exception) when (H.Use(a0) != 8)
                            {
                                C8.Touch();
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                H.Next();
                                a0 = (H.Rnd(2) == 0 ? H.Make(87) : a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            GC.WaitForPendingFinalizers();
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x2);
                        }
                        H.Act();
                        try
                        {
                            try
                            {
                                x1 = H.Func();
                                x4 = Array.Find(H.Pairs, H.Find).Item1;
                                a0 = H.Pass(H.Make(34));
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), x4);
                                sum = sum * 5 + H.Use(a0);
                                throw;
                            }
                            C5.Touch();
                        }
                        catch (Exception) when (H.Use(x2) != 54)
                        {
                            try
                            {
                                H.Next();
                            }
                            catch (E1)
                            {
                                H.Sort();
                                sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Pass(H.Make(sum & 63)))), null);
                            }
                            catch (Exception)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use2(H.Make(18), H.Func());
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Act();
                            a0 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(x2);
                            sum = sum * 5 + H.Use(x4);
                        }
                        H.Direct();
                    }
                    H.Act();
                    sum = sum * 5 + H.Use2(x1, H.Make(14));
                    object x9 = H.Pass(a0);
                    Array.Sort(H.Two, H.Cmp);
                }
                H.Direct();
            }
            finally
            {
                object x10 = H.Pass(H.Make(sum & 63));
                sum = sum * 5 + H.Use(x1);
            }
            H.Direct();
            object x11 = H.Make(65);
            H.Sort();
            H.Direct();
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F37(object a0, int sum)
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
                    sum = sum * 5 + H.Use2(x2, H.Make(97));
                    H.Next();
                }
                else
                {
                    object x5 = H.Pass(null);
                }
                sum = sum * 5 + H.Use(x1);
                Array.Sort(H.Two, H.Cmp);
            }
            a0 = (H.Rnd(2) == 0 ? H.Make(16) : H.Make(sum & 63));
            Pair p6 = H.MakePair(H.Pass(H.Make(21)), a0);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F38(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                sum = sum * 5 + H.Use2(H.Pass(x2), a0);
                try
                {
                    try
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x5 = H.Make(sum & 63);
                                Pair p6 = H.MakePair(H.Make(sum & 63), a0);
                                break;
                            }
                            H.Act();
                            Pair p7 = H.MakePair(H.Make(20), a0);
                        }
                        catch (E2)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                object x8 = H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(94) : H.Make(26))));
                            }
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (E2)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                H.Next();
                                sum = sum * 5 + H.Use2(H.Make(96), H.Pass(H.Func()));
                                sum = sum * 5 + H.Use(x1);
                                throw;
                            }
                            x1 = Array.Find(H.Pairs, H.Find).Item1;
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.Collect();
                        H.Next();
                    }
                    catch (Exception) when (H.Use(a0) != 8)
                    {
                        Pair p9 = H.MakePair(H.Func(), x1);
                        Pair p10 = H.MakePair(null, a0);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Make(69)));
                    }
                    catch (Exception)
                    {
                        GC.Collect();
                        Pair p11 = H.MakePair(H.Pass(H.Make(sum & 63)), x2);
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Sort();
                    object x12 = H.Make(sum & 63);
                }
                catch (E2)
                {
                    object x13 = H.Pass(H.Make(sum & 63));
                    Pair p14 = H.MakePair((H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass(H.Make(48))), x2);
                    sum = sum * 5 + H.Use2(x2, x1);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x2);
                    object x15 = H.Func();
                    sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(57)));
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
                H.Sort();
            }
            GC.Collect();
            sum = sum * 5 + H.Use2(x2, (H.Rnd(2) == 0 ? H.Make(57) : (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63)) : x1)));
            Pair p16 = H.MakePair(H.Make(21), a0);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F39(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                sum = sum * 5 + H.Use2(H.Pass(a0), H.Pass(H.Pass(H.Make(sum & 63))));
                H.Sort();
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x3);
                a0 = H.Make(sum & 63);
                sum = sum * 5 + H.Use(x3);
            }
            x1 = H.Func();
            try
            {
                sum = sum * 5 + H.Use2(x2, Array.Find(H.Pairs, H.Find).Item1);
                if (H.Rnd(2) == 0)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        sum = sum * 5 + H.Use(x2);
                        try
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                object x7 = H.Make(9);
                                Pair p8 = H.MakePair(H.Pass(H.Make(7)), x1);
                                H.Next();
                            }
                            GC.Collect();
                            H.Next();
                            C7.Touch();
                        }
                        catch (InvalidOperationException)
                        {
                            sum = sum * 5 + H.Use2(x2, H.Make(94));
                            sum = sum * 5 + H.Use(a0);
                        }
                        Array.Sort(H.Two, H.Cmp);
                    }
                    sum = sum * 5 + H.Use(a0);
                    x3 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                }
                else
                {
                    sum = sum * 5 + H.Use(x2);
                }
                Array.Sort(H.Two, H.Cmp);
            }
            catch (Exception)
            {
                x1 = a0;
                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            }
            Array.Sort(H.Two, H.Cmp);
            object x9 = a0;
            sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), H.Func());
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(a0) : H.Make(38)), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F40(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            try
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    a0 = H.Pass(H.Make(60));
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    Pair p5 = H.MakePair(H.Make(38), x2);
                }
            }
            catch (Exception)
            {
                x1 = H.Make(41);
                object x6 = x1;
                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
            }
            GC.WaitForPendingFinalizers();
            for (int i7 = 0; i7 < 2; i7++)
            {
                try
                {
                    try
                    {
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                            }
                            H.Next();
                            x2 = x1;
                            try
                            {
                                object x9 = H.Make(sum & 63);
                                GC.Collect();
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (E1) when (H.Use(x2) != 35)
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(16));
                                H.Sort();
                                sum = sum * 5 + H.Use(x2);
                            }
                            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                        }
                        object x10 = (H.Rnd(2) == 0 ? null : H.Make(68));
                        Pair p11 = H.MakePair(H.Make(41), x1);
                        H.Act();
                    }
                    catch (E2) when (H.Use(x2) != 17)
                    {
                        object x12 = H.Make(sum & 63);
                        object x13 = H.Make(60);
                        sum = sum * 5 + H.Use(a0);
                    }
                    catch (Exception)
                    {
                        x2 = H.Make(51);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Next();
                    sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, null);
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(79)), H.Make(14));
                }
                catch (E2) when (H.Use(a0) != 6)
                {
                    sum = sum * 5 + H.Use(a0);
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(54)));
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x2);
            }
            H.Direct();
            Pair p14 = H.MakePair(H.Make(63), x2);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F41(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use(a0);
            try
            {
                sum = sum * 5 + H.Use(a0);
                a0 = a0;
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                sum = sum * 5 + H.Use(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            try
            {
                sum = sum * 5 + H.Use(x2);
                H.Next();
                for (int i4 = 0; i4 < 2; i4++)
                {
                    sum = sum * 5 + H.Use2(x2, H.Pass(a0));
                    sum = sum * 5 + H.Use(x2);
                    Array.Sort(H.Two, H.Cmp);
                }
            }
            catch (E1) when (H.Use(x1) != 59)
            {
                sum = sum * 5 + H.Use(x2);
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use2(x2, H.Make(83));
            }
            catch (Exception) when (H.Use(a0) != 55)
            {
                H.Direct();
                object x5 = H.Make(8);
                sum = sum * 5 + H.Use(a0);
            }
            Array.Sort(H.Two, H.Cmp);
            H.Direct();
            H.Next();
        }
        sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Make(sum & 63) : x2), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F42(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(50)));
            sum = sum * 5 + H.Use2(x2, H.Make(27));
            H.Act();
            sum = sum * 5 + H.Use2(H.Make(48), H.Make(sum & 63));
            try
            {
                a0 = x2;
                for (int i5 = 0; i5 < 3; i5++)
                {
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                H.Next();
                            }
                            catch (E1) when (H.Use(x3) != 19)
                            {
                                x1 = a0;
                                sum = sum * 5 + H.Use2(a0, (H.Rnd(2) == 0 ? H.Pass(a0) : H.Pass(H.Make(83))));
                                throw;
                            }
                            H.Act();
                            continue;
                        }
                        else
                        {
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                H.Next();
                                Array.Sort(H.Two, H.Cmp);
                                Pair p7 = H.MakePair(H.Pass(H.Make(99)), x3);
                            }
                            sum = sum * 5 + H.Use(x3);
                        }
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), (H.Rnd(2) == 0 ? H.Func() : H.Make(90)));
                        try
                        {
                            H.Sort();
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                Pair p8 = H.MakePair(H.Make(2), x3);
                                x3 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                            }
                            catch (Exception)
                            {
                                x2 = H.Make(6);
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use(x2);
                            }
                            C1.Touch();
                        }
                        catch (Exception) when (H.Use(x3) != 26)
                        {
                            H.Act();
                            object x9 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(H.Pass((H.Rnd(2) == 0 ? H.Make(54) : x3)), H.Make(sum & 63));
                        }
                        catch (Exception)
                        {
                            H.Next();
                            sum = sum * 5 + H.Use(a0);
                        }
                        GC.Collect();
                        H.Next();
                    }
                    catch (Exception) when (H.Use(x2) != 23)
                    {
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x2);
                    }
                    catch (Exception)
                    {
                        x1 = x3;
                        x2 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(0));
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(sum & 63)), H.Make(15));
                    Array.Sort(H.Two, H.Cmp);
                    x1 = H.Pass(H.Make(sum & 63));
                    a0 = H.Make(74);
                }
                H.Direct();
            }
            catch (InvalidOperationException)
            {
                sum = sum * 5 + H.Use(a0);
                object x10 = H.Make(88);
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                object x11 = H.Make(37);
                sum = sum * 5 + H.Use(a0);
            }
            H.Next();
            x1 = H.Make(31);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F43(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use(a0);
            object x5 = H.Make(sum & 63);
            x3 = H.Pass(null);
            try
            {
                sum = sum * 5 + H.Use2(H.Make(62), H.Pass(H.Make(sum & 63)));
                C5.Touch();
            }
            catch (Exception)
            {
                try
                {
                    if (H.Rnd(3) == 0)
                    {
                        for (int i6 = 0; i6 < 3; i6++)
                        {
                            try
                            {
                                H.Act();
                                sum = sum * 5 + H.Use(x1);
                            }
                            catch (Exception)
                            {
                                object x7 = H.Make(sum & 63);
                                x2 = (H.Rnd(2) == 0 ? H.Make(37) : H.Func());
                                sum = sum * 5 + H.Use(a0);
                            }
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                sum = sum * 5 + H.Use(a0);
                                H.Sort();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x3);
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use(x1);
                        }
                        sum = sum * 5 + H.Use(x3);
                        continue;
                    }
                    Pair p8 = H.MakePair(x2, x1);
                    C5.Touch();
                }
                finally
                {
                    sum = sum * 5 + H.Use(x5);
                    sum = sum * 5 + H.Use(a0);
                    sum = sum * 5 + H.Use(x3);
                }
                sum = sum * 5 + H.Use(x3);
            }
            object x9 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F44(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(3) == 0)
            {
                H.Next();
                try
                {
                    for (int i4 = 0; i4 < 3; i4++)
                    {
                        sum = sum * 5 + H.Use(a0);
                        object x5 = H.Make(48);
                        try
                        {
                            try
                            {
                                Pair p6 = H.MakePair(H.Make(28), x2);
                                H.Direct();
                                H.Next();
                            }
                            catch (InvalidOperationException)
                            {
                                Pair p7 = H.MakePair(H.Make(1), a0);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(98));
                                sum = sum * 5 + H.Use(a0);
                            }
                            sum = sum * 5 + H.Use2((H.Rnd(2) == 0 ? H.Pass(H.Make(44)) : H.Func()), H.Make(52));
                        }
                        catch (Exception)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x5);
                                a0 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                                sum = sum * 5 + H.Use(x2);
                                H.Next();
                            }
                            catch (E2) when (H.Use(x2) != 51)
                            {
                                Pair p8 = H.MakePair(H.Make(sum & 63), a0);
                                sum = sum * 5 + H.Use2(H.Pass(H.Make(17)), H.Pass(Array.Find(H.Pairs, H.Find).Item1));
                            }
                            H.Direct();
                            C8.Touch();
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), x2);
                        }
                        for (int i9 = 0; i9 < 3; i9++)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                                Pair p10 = H.MakePair(H.Func(), a0);
                            }
                            catch (Exception)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(x1, H.Make(53));
                            }
                            GC.Collect();
                            sum = sum * 5 + H.Use(a0);
                            Array.Sort(H.Two, H.Cmp);
                            Array.Sort(H.Two, H.Cmp);
                        }
                    }
                    H.Direct();
                    Array.Sort(H.Two, H.Cmp);
                }
                catch (E1) when (H.Use(x1) != 34)
                {
                    sum = sum * 5 + H.Use(a0);
                    H.Next();
                    sum = sum * 5 + H.Use2(a0, x1);
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
                break;
            }
            else
            {
                object x11 = H.Pass(H.Make(27));
            }
            sum = sum * 5 + H.Use(x1);
            Pair p12 = H.MakePair(H.Make(32), x1);
            a0 = H.Make(sum & 63);
            Pair p13 = H.MakePair(x1, x2);
            sum = sum * 5 + H.Use2(H.Make(63), (H.Rnd(2) == 0 ? x2 : x1));
            p13 = H.MakePair(x2, H.Make(sum & 63));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F45(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            H.Next();
            for (int i4 = 0; i4 < 2; i4++)
            {
                if (H.Rnd(2) == 0)
                {
                    try
                    {
                        x2 = H.Make(sum & 63);
                        H.Next();
                    }
                    catch (Exception)
                    {
                        try
                        {
                            object x5 = H.Make(sum & 63);
                            object x6 = H.Make(15);
                            H.Next();
                        }
                        catch (E2)
                        {
                            x1 = Array.Find(H.Pairs, H.Find).Item1;
                            sum = sum * 5 + H.Use2(a0, H.Func());
                            throw;
                        }
                        catch (Exception)
                        {
                            if (H.Rnd(2) == 0)
                            {
                                H.Next();
                                object x7 = H.Pass(H.Make(sum & 63));
                                a0 = H.Make(73);
                            }
                            else
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use(x1);
                            }
                            x1 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                        sum = sum * 5 + H.Use(x2);
                    }
                    H.Sort();
                    Pair p8 = H.MakePair(H.Make(30), a0);
                }
                object x9 = H.Pass(x1);
            }
            Array.Sort(H.Two, H.Cmp);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use2(x1, x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F46(object a0, int sum)
    {
        object x1 = H.Make(7);
        for (int i2 = 0; i2 < 3; i2++)
        {
            H.Direct();
            try
            {
                if (H.Rnd(2) == 0)
                {
                    for (int i3 = 0; i3 < 3; i3++)
                    {
                        object x4 = H.Pass(H.Make(sum & 63));
                        object x5 = H.Make(sum & 63);
                    }
                    try
                    {
                        if (H.Rnd(3) == 0)
                        {
                            sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                            break;
                        }
                        else
                        {
                            H.Next();
                            for (int i6 = 0; i6 < 2; i6++)
                            {
                                sum = sum * 5 + H.Use2(a0, a0);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                                sum = sum * 5 + H.Use2(a0, H.Make(8));
                                object x7 = H.Pass(a0);
                            }
                        }
                        try
                        {
                            for (int i8 = 0; i8 < 2; i8++)
                            {
                                H.Act();
                                C4.Touch();
                            }
                            if (H.Rnd(3) == 0)
                            {
                                object x9 = x1;
                            }
                        }
                        catch (InvalidOperationException)
                        {
                            try
                            {
                                Pair p10 = H.MakePair((H.Rnd(2) == 0 ? H.Make(14) : x1), x1);
                                a0 = (H.Rnd(2) == 0 ? H.Pass(a0) : H.Func());
                                p10 = H.MakePair(a0, H.Make(58));
                                GC.Collect();
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(x1, H.Pass(x1));
                            }
                            if (H.Rnd(3) == 0)
                            {
                                Pair p11 = H.MakePair(null, x1);
                                break;
                            }
                            sum = sum * 5 + H.Use(a0);
                        }
                        catch (Exception)
                        {
                            C3.Touch();
                            object x12 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use(a0);
                        }
                        C2.Touch();
                    }
                    catch (E1) when (H.Use(a0) != 40)
                    {
                        a0 = a0;
                        object x13 = H.Pass(H.Make(71));
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Act();
                    H.Act();
                }
                sum = sum * 5 + H.Use(a0);
                object x14 = x1;
                H.Next();
            }
            catch (E2)
            {
                H.Next();
                GC.WaitForPendingFinalizers();
                sum = sum * 5 + H.Use(x1);
            }
            Pair p15 = H.MakePair(null, x1);
            object x16 = H.Make(83);
        }
        sum = sum * 5 + H.Use(a0);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F47(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                x2 = H.Make(17);
                try
                {
                    for (int i4 = 0; i4 < 2; i4++)
                    {
                        H.Act();
                        sum = sum * 5 + H.Use2(null, (H.Rnd(2) == 0 ? H.Make(87) : Array.Find(H.Pairs, H.Find).Item1));
                        try
                        {
                            try
                            {
                                Pair p5 = H.MakePair(H.Pass(H.Make(sum & 63)), x1);
                                GC.Collect();
                            }
                            catch (InvalidOperationException) when (H.Use(a0) != 8)
                            {
                                GC.Collect();
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(a0, x2);
                            }
                            H.Next();
                        }
                        catch (E2) when (H.Use(x1) != 2)
                        {
                            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                            if (H.Rnd(3) == 0)
                            {
                                Array.Sort(H.Two, H.Cmp);
                            }
                            sum = sum * 5 + H.Use2(H.Pass(x2), H.Func());
                            throw;
                        }
                        H.Sort();
                        object x6 = x2;
                        H.Next();
                    }
                }
                finally
                {
                    try
                    {
                        object x7 = H.Make(10);
                        for (int i8 = 0; i8 < 3; i8++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                sum = sum * 5 + H.Use(x1);
                                Array.Sort(H.Two, H.Cmp);
                            }
                            try
                            {
                                x7 = (H.Rnd(2) == 0 ? H.Func() : (H.Rnd(2) == 0 ? H.Pass(H.Make(90)) : H.Pass(H.Make(39))));
                                Array.Sort(H.Two, H.Cmp);
                            }
                            catch (Exception)
                            {
                                sum = sum * 5 + H.Use(a0);
                                sum = sum * 5 + H.Use2(x2, H.Func());
                            }
                        }
                        C14.Touch();
                    }
                    finally
                    {
                        a0 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use2(a0, H.Func());
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Next();
                    H.Direct();
                    sum = sum * 5 + H.Use(x2);
                }
                GC.Collect();
                H.Next();
            }
            catch (E1)
            {
                x2 = (H.Rnd(2) == 0 ? H.Make(18) : (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(47)));
                H.Sort();
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                sum = sum * 5 + H.Use(x2);
                sum = sum * 5 + H.Use(x2);
            }
            x1 = H.Pass(H.Make(83));
            H.Direct();
            object x9 = H.Func();
            sum = sum * 5 + H.Use(x2);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use2(H.Make(84), (H.Rnd(2) == 0 ? H.Make(57) : H.Make(13)));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F48(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                x2 = (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Make(sum & 63));
                sum = sum * 5 + H.Use(a0);
            }
            catch (E2) when (H.Use(a0) != 42)
            {
                try
                {
                    Array.Sort(H.Two, H.Cmp);
                    Pair p4 = H.MakePair((H.Rnd(2) == 0 ? H.Func() : H.Make(47)), a0);
                    sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use(x2);
                    sum = sum * 5 + H.Use2(x2, H.Make(77));
                }
                catch (Exception)
                {
                    H.Direct();
                    x1 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(x1, H.Make(71));
                }
                a0 = H.Pass(H.Pass(null));
                sum = sum * 5 + H.Use2(H.Make(47), H.Make(57));
            }
            catch (Exception)
            {
                x1 = H.Func();
                sum = sum * 5 + H.Use(x2);
            }
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x2);
            H.Act();
            x1 = H.Make(46);
        }
        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F49(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            GC.Collect();
            object x3 = H.Func();
            sum = sum * 5 + H.Use(a0);
            try
            {
                sum = sum * 5 + H.Use(x1);
                sum = sum * 5 + H.Use2(H.Func(), H.Make(sum & 63));
                H.Direct();
            }
            catch (E1)
            {
                try
                {
                    Pair p4 = H.MakePair(x1, a0);
                    sum = sum * 5 + H.Use(x1);
                    H.Next();
                    H.Next();
                }
                catch (E1)
                {
                    H.Act();
                    sum = sum * 5 + H.Use(a0);
                }
                catch (Exception) when (H.Use(x1) != 58)
                {
                    for (int i5 = 0; i5 < 3; i5++)
                    {
                        object x6 = (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? Array.Find(H.Pairs, H.Find).Item1 : H.Pass(H.Make(36))) : Array.Find(H.Pairs, H.Find).Item1);
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(sum & 63));
                    }
                    Pair p7 = H.MakePair(H.Pass(Array.Find(H.Pairs, H.Find).Item1), x1);
                    sum = sum * 5 + H.Use2(H.Pass(H.Pass(a0)), H.Make(sum & 63));
                }
                H.Direct();
                try
                {
                    try
                    {
                        try
                        {
                            if (H.Rnd(3) == 0)
                            {
                                object x8 = H.Make(36);
                                H.Direct();
                                GC.WaitForPendingFinalizers();
                            }
                            if (H.Rnd(3) == 0)
                            {
                                object x9 = (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(sum & 63));
                                x3 = (H.Rnd(2) == 0 ? H.Func() : H.Make(sum & 63));
                                H.Sort();
                            }
                            object x10 = H.Pass(H.Make(53));
                            H.Direct();
                        }
                        catch (E2) when (H.Use(a0) != 22)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                x1 = H.Make(sum & 63);
                                object x11 = null;
                                break;
                            }
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Next();
                        object x12 = a0;
                    }
                    catch (E1) when (H.Use(a0) != 26)
                    {
                        object x13 = Array.Find(H.Pairs, H.Find).Item1;
                        sum = sum * 5 + H.Use2(x3, H.Pass(H.Pass(H.Make(sum & 63))));
                    }
                    Array.Sort(H.Two, H.Cmp);
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x3);
                    H.Sort();
                }
                catch (E1)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use(x1);
                    throw;
                }
                Array.Sort(H.Two, H.Cmp);
                sum = sum * 5 + H.Use(x3);
            }
            Array.Sort(H.Two, H.Cmp);
            object x14 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
            x1 = H.Pass(H.Make(57));
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F50(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            x3 = H.Make(8);
            try
            {
                Pair p5 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
            }
            finally
            {
                Pair p6 = H.MakePair(H.Func(), a0);
                try
                {
                    a0 = x1;
                    x3 = H.Make(3);
                    try
                    {
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            sum = sum * 5 + H.Use2(x3, H.Pass(H.Pass(H.Func())));
                            for (int i8 = 0; i8 < 3; i8++)
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(a0);
                                Pair p9 = H.MakePair(null, x3);
                            }
                            sum = sum * 5 + H.Use2(a0, H.Make(44));
                            for (int i10 = 0; i10 < 2; i10++)
                            {
                                object x11 = H.Func();
                                sum = sum * 5 + H.Use(p6.A);
                                sum = sum * 5 + H.Use2(H.Func(), x3);
                                GC.WaitForPendingFinalizers();
                                sum = sum * 5 + H.Use(x11);
                            }
                            sum = sum * 5 + H.Use(p6.B);
                        }
                        for (int i12 = 0; i12 < 3; i12++)
                        {
                            for (int i13 = 0; i13 < 3; i13++)
                            {
                                sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use2(a0, Array.Find(H.Pairs, H.Find).Item1);
                                H.Next();
                                sum = sum * 5 + H.Use(x1);
                            }
                            x3 = H.Make(9);
                        }
                        C9.Touch();
                    }
                    catch (InvalidOperationException)
                    {
                        Pair p14 = H.MakePair(H.Make(25), a0);
                        H.Direct();
                        sum = sum * 5 + H.Use(x1);
                    }
                    catch (Exception)
                    {
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use2(x1, p6.B);
                        sum = sum * 5 + H.Use(x3);
                    }
                    H.Sort();
                }
                catch (E2)
                {
                    sum = sum * 5 + H.Use(x3);
                    sum = sum * 5 + H.Use2(H.Func(), (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Make(sum & 63) : x2) : H.Make(18)));
                }
                sum = sum * 5 + H.Use(x1);
            }
            Pair p15 = H.MakePair(H.Make(sum & 63), a0);
            Array.Sort(H.Two, H.Cmp);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F51(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            H.Next();
            x1 = H.Func();
            for (int i5 = 0; i5 < 3; i5++)
            {
                sum = sum * 5 + H.Use(x2);
                try
                {
                    x2 = H.Func();
                    H.Next();
                }
                catch (E2)
                {
                    try
                    {
                        sum = sum * 5 + H.Use2(H.Func(), H.Make(21));
                        try
                        {
                            x2 = x3;
                            H.Direct();
                        }
                        catch (Exception)
                        {
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                        }
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            object x7 = H.Make(63);
                            object x8 = H.Make(sum & 63);
                        }
                    }
                    finally
                    {
                        try
                        {
                            for (int i9 = 0; i9 < 3; i9++)
                            {
                                x1 = H.Pass(H.Make(48));
                                Pair p10 = H.MakePair(H.Pass(H.Make(50)), x3);
                                sum = sum * 5 + H.Use(p10.B);
                            }
                            try
                            {
                                sum = sum * 5 + H.Use(x2);
                                H.Act();
                            }
                            catch (InvalidOperationException)
                            {
                                object x11 = Array.Find(H.Pairs, H.Find).Item1;
                                H.Direct();
                                sum = sum * 5 + H.Use(x1);
                            }
                            H.Act();
                        }
                        finally
                        {
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use2(a0, H.Func());
                        }
                        GC.Collect();
                        x3 = H.Pass(H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(89)), H.Make(64));
                    }
                    H.Direct();
                    sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                }
                H.Sort();
                sum = sum * 5 + H.Use(x3);
            }
            H.Next();
            object x12 = x1;
            sum = sum * 5 + H.Use(x1);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F52(object a0, int sum)
    {
        object x1 = null;
        for (int i2 = 0; i2 < 3; i2++)
        {
            a0 = a0;
            try
            {
                sum = sum * 5 + H.Use(x1);
            }
            catch (Exception)
            {
                GC.Collect();
                x1 = x1;
                sum = sum * 5 + H.Use(x1);
            }
            sum = sum * 5 + H.Use(a0);
            try
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    try
                    {
                        Pair p4 = H.MakePair(H.Make(sum & 63), x1);
                    }
                    finally
                    {
                        GC.Collect();
                        sum = sum * 5 + H.Use(a0);
                    }
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(65)), H.Make(sum & 63));
                    Array.Sort(H.Two, H.Cmp);
                    H.Direct();
                }
                sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
                try
                {
                    x1 = Array.Find(H.Pairs, H.Find).Item1;
                    try
                    {
                        for (int i5 = 0; i5 < 2; i5++)
                        {
                            sum = sum * 5 + H.Use2(H.Pass(H.Pass(H.Pass(H.Make(sum & 63)))), a0);
                            sum = sum * 5 + H.Use2(H.Make(26), Array.Find(H.Pairs, H.Find).Item1);
                            H.Direct();
                        }
                        H.Direct();
                    }
                    catch (Exception)
                    {
                        try
                        {
                            sum = sum * 5 + H.Use(x1);
                            H.Act();
                        }
                        catch (E2)
                        {
                            object x6 = H.Pass(H.Pass(H.Pass(H.Make(90))));
                            sum = sum * 5 + H.Use2(a0, H.Func());
                        }
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Act();
                }
                catch (Exception)
                {
                    for (int i7 = 0; i7 < 3; i7++)
                    {
                        sum = sum * 5 + H.Use2(H.Make(79), Array.Find(H.Pairs, H.Find).Item1);
                        try
                        {
                            object x8 = H.Make(12);
                            if (H.Rnd(3) == 0)
                            {
                                Pair p9 = H.MakePair(H.Make(45), x1);
                                break;
                            }
                            else
                            {
                                sum = sum * 5 + H.Use2(x8, H.Make(sum & 63));
                                a0 = x8;
                            }
                            x8 = H.Make(sum & 63);
                            H.Next();
                        }
                        catch (E1) when (H.Use(a0) != 5)
                        {
                            x1 = a0;
                            Pair p10 = H.MakePair(H.Make(60), x1);
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(57));
                        }
                        a0 = H.Make(17);
                        H.Next();
                        H.Direct();
                    }
                    sum = sum * 5 + H.Use(a0);
                    throw;
                }
                H.Act();
                H.Direct();
            }
            catch (E1)
            {
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
            }
            catch (Exception)
            {
                object x11 = H.Make(sum & 63);
                sum = sum * 5 + H.Use2(a0, x1);
            }
            H.Sort();
            sum = sum * 5 + H.Use2(a0, H.Make(17));
            Pair p12 = H.MakePair(H.Make(sum & 63), x1);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F53(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(x1));
            for (int i4 = 0; i4 < 2; i4++)
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    try
                    {
                        x2 = H.Make(57);
                    }
                    finally
                    {
                        try
                        {
                            Array.Sort(H.Two, H.Cmp);
                            C7.Touch();
                            sum = sum * 5 + H.Use(x1);
                        }
                        catch (E2)
                        {
                            C12.Touch();
                            Array.Sort(H.Two, H.Cmp);
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                sum = sum * 5 + H.Use(x1);
                                x2 = H.Make(sum & 63);
                            }
                            catch (Exception)
                            {
                                object x6 = H.Make(38);
                                object x7 = H.Make(6);
                                sum = sum * 5 + H.Use2(H.Func(), H.Make(74));
                            }
                            C11.Touch();
                            sum = sum * 5 + H.Use(a0);
                            sum = sum * 5 + H.Use(x1);
                        }
                        GC.Collect();
                        if (H.Rnd(3) == 0)
                        {
                            object x8 = H.Make(sum & 63);
                            try
                            {
                                H.Direct();
                                sum = sum * 5 + H.Use(x8);
                                H.Act();
                                H.Direct();
                            }
                            catch (InvalidOperationException)
                            {
                                object x9 = H.Pass(H.Pass(x2));
                                sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                            }
                            catch (Exception)
                            {
                                object x10 = x2;
                                sum = sum * 5 + H.Use(x1);
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Func()));
                                throw;
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(x1, H.Pass(x1));
                        }
                        sum = sum * 5 + H.Use(x1);
                    }
                    H.Act();
                    try
                    {
                        H.Act();
                    }
                    finally
                    {
                        H.Sort();
                        sum = sum * 5 + H.Use2(x1, H.Pass(H.Make(sum & 63)));
                    }
                    H.Next();
                    object x11 = H.Make(24);
                    sum = sum * 5 + H.Use(x11);
                }
                a0 = (H.Rnd(2) == 0 ? H.Make(13) : H.Make(sum & 63));
                object x12 = x1;
                object x13 = H.Make(sum & 63);
                H.Act();
            }
            GC.Collect();
            sum = sum * 5 + H.Use(a0);
            H.Next();
            H.Sort();
        }
        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F54(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        object x3 = null;
        for (int i4 = 0; i4 < 3; i4++)
        {
            try
            {
                try
                {
                    Pair p5 = H.MakePair(H.Func(), x3);
                    try
                    {
                        Pair p6 = H.MakePair(H.Make(sum & 63), p5.B);
                        sum = sum * 5 + H.Use2(x2, H.Func());
                        Pair p7 = H.MakePair(H.Make(sum & 63), a0);
                    }
                    finally
                    {
                        sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? x1 : H.Func()));
                        GC.WaitForPendingFinalizers();
                        sum = sum * 5 + H.Use(x2);
                    }
                    GC.WaitForPendingFinalizers();
                }
                catch (Exception)
                {
                    try
                    {
                        try
                        {
                            sum = sum * 5 + H.Use2(x3, H.Make(sum & 63));
                            sum = sum * 5 + H.Use(x3);
                        }
                        catch (E1)
                        {
                            GC.Collect();
                            x1 = H.Pass(x1);
                            sum = sum * 5 + H.Use(a0);
                        }
                        a0 = H.Func();
                        Array.Sort(H.Two, H.Cmp);
                    }
                    catch (E2)
                    {
                        sum = sum * 5 + H.Use2(x3, H.Pass(H.Pass((H.Rnd(2) == 0 ? H.Make(12) : H.Make(sum & 63)))));
                        sum = sum * 5 + H.Use2(H.Make(30), H.Make(98));
                    }
                    catch (Exception)
                    {
                        object x8 = H.Func();
                        x3 = H.Pass(H.Make(sum & 63));
                        sum = sum * 5 + H.Use2(a0, H.Pass(H.Func()));
                    }
                    C1.Touch();
                    sum = sum * 5 + H.Use2(x3, H.Make(11));
                }
                GC.Collect();
                object x9 = a0;
                x2 = Array.Find(H.Pairs, H.Find).Item1;
                Array.Sort(H.Two, H.Cmp);
            }
            finally
            {
                for (int i10 = 0; i10 < 2; i10++)
                {
                    Array.Sort(H.Two, H.Cmp);
                    GC.WaitForPendingFinalizers();
                    if (H.Rnd(2) == 0)
                    {
                        x2 = x2;
                        break;
                    }
                    else
                    {
                        sum = sum * 5 + H.Use2(x2, H.Pass((H.Rnd(2) == 0 ? H.Func() : H.Pass(H.Make(90)))));
                    }
                    sum = sum * 5 + H.Use2(x1, H.Func());
                    for (int i11 = 0; i11 < 2; i11++)
                    {
                        GC.WaitForPendingFinalizers();
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                        if (H.Rnd(3) == 0)
                        {
                            a0 = x3;
                            object x12 = H.Make(88);
                            object x13 = H.Make(60);
                            break;
                        }
                        a0 = H.Make(sum & 63);
                    }
                }
                sum = sum * 5 + H.Use(a0);
                sum = sum * 5 + H.Use2(x2, H.Func());
            }
            GC.WaitForPendingFinalizers();
            sum = sum * 5 + H.Use2(x1, H.Func());
            object x14 = a0;
            sum = sum * 5 + H.Use(a0);
            x14 = H.Make(sum & 63);
        }
        sum = sum * 5 + H.Use(x3);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F55(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                sum = sum * 5 + H.Use(x2);
                object x4 = Array.Find(H.Pairs, H.Find).Item1;
                try
                {
                    H.Next();
                }
                finally
                {
                    try
                    {
                        try
                        {
                            try
                            {
                                GC.Collect();
                                H.Direct();
                                Array.Sort(H.Two, H.Cmp);
                                C11.Touch();
                            }
                            catch (Exception)
                            {
                                a0 = H.Make(sum & 63);
                                sum = sum * 5 + H.Use(x2);
                                sum = sum * 5 + H.Use(x4);
                            }
                            GC.Collect();
                            H.Next();
                        }
                        finally
                        {
                            x4 = H.Make(88);
                            x2 = H.Pass(H.Make(71));
                            sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? (H.Rnd(2) == 0 ? H.Pass(H.Make(sum & 63)) : H.Make(5)) : H.Make(82)));
                        }
                        Array.Sort(H.Two, H.Cmp);
                        H.Sort();
                        GC.WaitForPendingFinalizers();
                    }
                    catch (Exception) when (H.Use(x4) != 45)
                    {
                        object x5 = H.Make(sum & 63);
                        sum = sum * 5 + H.Use2(x2, H.Make(sum & 63));
                    }
                    catch (Exception) when (H.Use(a0) != 16)
                    {
                        x1 = H.Pass(x4);
                        object x6 = null;
                        sum = sum * 5 + H.Use2(H.Make(sum & 63), Array.Find(H.Pairs, H.Find).Item1);
                    }
                    GC.Collect();
                    sum = sum * 5 + H.Use(x1);
                    sum = sum * 5 + H.Use2(x4, H.Make(62));
                }
            }
            GC.Collect();
            a0 = H.Make(95);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(x2));
            H.Next();
            Pair p7 = H.MakePair(H.Pass(H.Make(sum & 63)), x2);
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F56(object a0, int sum)
    {
        object x1 = null;
        object x2 = null;
        for (int i3 = 0; i3 < 3; i3++)
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                sum = sum * 5 + H.Use2(H.Make(4), x2);
                try
                {
                    H.Direct();
                    for (int i5 = 0; i5 < 2; i5++)
                    {
                        C12.Touch();
                        H.Act();
                        try
                        {
                            x1 = H.Make(45);
                            H.Act();
                            C8.Touch();
                        }
                        catch (E1)
                        {
                            object x6 = H.Make(sum & 63);
                            sum = sum * 5 + H.Use2(H.Pass(H.Make(51)), a0);
                        }
                        catch (Exception)
                        {
                            sum = sum * 5 + H.Use2(H.Make(sum & 63), x1);
                            sum = sum * 5 + H.Use(x1);
                        }
                        H.Direct();
                    }
                    for (int i7 = 0; i7 < 2; i7++)
                    {
                        if (H.Rnd(2) == 0)
                        {
                            object x8 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
                        }
                        else
                        {
                            Pair p9 = H.MakePair(H.Make(1), x2);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        Array.Sort(H.Two, H.Cmp);
                        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        sum = sum * 5 + H.Use(x2);
                    }
                }
                catch (E2)
                {
                    Array.Sort(H.Two, H.Cmp);
                    sum = sum * 5 + H.Use2(a0, x1);
                }
                catch (Exception)
                {
                    sum = sum * 5 + H.Use(x2);
                    H.Act();
                    sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Pass(H.Pass(H.Make(sum & 63))));
                }
                H.Next();
                GC.Collect();
                sum = sum * 5 + H.Use(a0);
            }
            H.Act();
            sum = sum * 5 + H.Use(x2);
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use(x2);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F57(object a0, int sum)
    {
        object x1 = H.Make(7);
        object x2 = H.Make(7);
        object x3 = H.Make(7);
        for (int i4 = 0; i4 < 3; i4++)
        {
            sum = sum * 5 + H.Use2(a0, H.Make(sum & 63));
            x1 = H.Func();
            Array.Sort(H.Two, H.Cmp);
            object x5 = (H.Rnd(2) == 0 ? H.Make(28) : H.Func());
        }
        sum = sum * 5 + H.Use(x2);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F58(object a0, int sum)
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
                    object x6 = H.Make(6);
                    try
                    {
                        Array.Sort(H.Two, H.Cmp);
                        H.Next();
                    }
                    catch (E1)
                    {
                        for (int i7 = 0; i7 < 3; i7++)
                        {
                            sum = sum * 5 + H.Use2(H.Pass(Array.Find(H.Pairs, H.Find).Item1), Array.Find(H.Pairs, H.Find).Item1);
                            try
                            {
                                Array.Sort(H.Two, H.Cmp);
                                a0 = H.Make(16);
                                H.Direct();
                            }
                            finally
                            {
                                object x8 = Array.Find(H.Pairs, H.Find).Item1;
                                sum = sum * 5 + H.Use2(H.Make(sum & 63), H.Make(44));
                            }
                            H.Sort();
                            try
                            {
                                Pair p9 = H.MakePair(x2, x6);
                                Pair p10 = H.MakePair(x2, x3);
                                GC.WaitForPendingFinalizers();
                            }
                            catch (E1) when (H.Use(x1) != 24)
                            {
                                Array.Sort(H.Two, H.Cmp);
                                sum = sum * 5 + H.Use2(Array.Find(H.Pairs, H.Find).Item1, H.Pass(H.Make(sum & 63)));
                            }
                            catch (Exception) when (H.Use(x3) != 47)
                            {
                                object x11 = H.Make(43);
                                sum = sum * 5 + H.Use2(a0, H.Make(15));
                            }
                            Array.Sort(H.Two, H.Cmp);
                            try
                            {
                                C8.Touch();
                                object x12 = a0;
                            }
                            catch (E1) when (H.Use(x1) != 36)
                            {
                                object x13 = x6;
                                sum = sum * 5 + H.Use2(x1, (H.Rnd(2) == 0 ? H.Make(sum & 63) : Array.Find(H.Pairs, H.Find).Item1));
                            }
                            H.Next();
                        }
                        sum = sum * 5 + H.Use2(H.Pass(H.Make(15)), H.Make(82));
                    }
                    catch (Exception)
                    {
                        try
                        {
                            x2 = H.Pass(Array.Find(H.Pairs, H.Find).Item1);
                            object x14 = x3;
                            x1 = H.Make(sum & 63);
                        }
                        catch (Exception) when (H.Use(x3) != 7)
                        {
                            H.Sort();
                            object x15 = H.Make(84);
                            sum = sum * 5 + H.Use(x2);
                        }
                        catch (Exception)
                        {
                            object x16 = x3;
                            try
                            {
                                object x17 = H.Make(24);
                                sum = sum * 5 + H.Use(a0);
                            }
                            catch (Exception)
                            {
                                H.Act();
                                sum = sum * 5 + H.Use2(a0, x6);
                            }
                            sum = sum * 5 + H.Use(x3);
                        }
                        Array.Sort(H.Two, H.Cmp);
                        if (H.Rnd(2) == 0)
                        {
                            try
                            {
                                GC.WaitForPendingFinalizers();
                                C11.Touch();
                            }
                            finally
                            {
                                Pair p18 = H.MakePair(x1, x6);
                                x1 = H.Func();
                                sum = sum * 5 + H.Use(x2);
                            }
                            C7.Touch();
                        }
                        sum = sum * 5 + H.Use(a0);
                    }
                    H.Sort();
                    sum = sum * 5 + H.Use2(H.Pass(H.Make(43)), H.Make(sum & 63));
                    H.Next();
                    a0 = H.Make(22);
                }
                a0 = H.Pass(H.Pass(H.Pass(H.Make(sum & 63))));
                sum = sum * 5 + H.Use(x1);
                GC.Collect();
            }
            catch (E2)
            {
                a0 = Array.Find(H.Pairs, H.Find).Item1;
                sum = sum * 5 + H.Use2(x2, H.Make(65));
                sum = sum * 5 + H.Use(x3);
            }
            H.Next();
            Pair p19 = H.MakePair(H.Make(sum & 63), x2);
            object x20 = H.Make(84);
            x2 = H.Make(12);
            object x21 = H.Make(21);
            Pair p22 = H.MakePair(H.Make(sum & 63), x1);
            x3 = H.Make(27);
        }
        sum = sum * 5 + H.Use(x1);
        return sum;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F59(object a0, int sum)
    {
        object x1 = null;
        object x2 = H.Make(7);
        for (int i3 = 0; i3 < 3; i3++)
        {
            if (H.Rnd(2) == 0)
            {
                H.Direct();
                for (int i4 = 0; i4 < 3; i4++)
                {
                    x2 = H.Make(sum & 63);
                    if (H.Rnd(3) == 0)
                    {
                        Pair p5 = H.MakePair(H.Pass(x2), x2);
                        for (int i6 = 0; i6 < 2; i6++)
                        {
                            if (H.Rnd(3) == 0)
                            {
                                GC.Collect();
                                object x7 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Pass(H.Make(24)));
                                break;
                            }
                            object x8 = H.Make(1);
                            GC.Collect();
                            H.Next();
                        }
                    }
                }
                try
                {
                    object x9 = H.Make(sum & 63);
                    H.Act();
                    sum = sum * 5 + H.Use(x1);
                    H.Direct();
                }
                catch (E1)
                {
                    for (int i10 = 0; i10 < 2; i10++)
                    {
                        for (int i11 = 0; i11 < 2; i11++)
                        {
                            try
                            {
                                Pair p12 = H.MakePair(H.Make(21), a0);
                                x1 = H.Func();
                                Pair p13 = H.MakePair(H.Pass(H.Make(sum & 63)), a0);
                                C8.Touch();
                            }
                            finally
                            {
                                sum = sum * 5 + H.Use2(x1, H.Make(8));
                                sum = sum * 5 + H.Use(a0);
                            }
                            H.Next();
                            sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
                        }
                        a0 = H.Make(sum & 63);
                    }
                    x1 = H.Make(sum & 63);
                    sum = sum * 5 + H.Use2(x2, H.Func());
                    throw;
                }
                catch (Exception)
                {
                    C1.Touch();
                    Pair p14 = H.MakePair(H.Make(sum & 63), a0);
                    sum = sum * 5 + H.Use(x2);
                }
                H.Act();
            }
            else
            {
                sum = sum * 5 + H.Use(x2);
            }
            object x15 = H.Make(65);
            a0 = (H.Rnd(2) == 0 ? H.Make(sum & 63) : H.Make(sum & 63));
            Array.Sort(H.Two, H.Cmp);
            sum = sum * 5 + H.Use2(H.Make(sum & 63), null);
            sum = sum * 5 + H.Use(x15);
        }
        sum = sum * 5 + H.Use2(x1, H.Make(sum & 63));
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
