using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading; using System.Threading.Tasks;
class Slot0 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A0(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S0(c, v)); }
class Slot1 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A1(c, v, (object)("g" + v))); public override string GoS(Ctx c, int v) => H.Show(P.S1(c, v, (object)("g" + v))); }
class Slot2 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A2(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S2(c, v)); }
class Slot3 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A3(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S3(c, v)); }
class Slot4 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A4(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S4(c, v)); }
class Slot5 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A5(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S5(c, v)); }
class Slot6 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A6(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S6(c, v)); }
class Slot7 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A7(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S7(c, v)); }
class Slot8 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A8(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S8(c, v)); }
class Slot9 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A9(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S9(c, v)); }
class Slot10 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A10(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S10(c, v)); }
class Slot11 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A11(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S11(c, v)); }
class Slot12 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A12(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S12(c, v)); }
class Slot13 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A13(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S13(c, v)); }
class Slot14 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A14(c, v, ("g" + v, v))); public override string GoS(Ctx c, int v) => H.Show(Q.S14(c, v, ("g" + v, v))); }
class Slot15 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A15(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S15(c, v)); }
class Slot16 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A16(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S16(c, v)); }
class Slot17 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A17(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S17(c, v)); }
class Slot18 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A18(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S18(c, v)); }
class Slot19 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A19(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S19(c, v)); }
class Slot20 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A20(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S20(c, v)); }
class Slot21 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A21(c, v, ("g" + v, v))); public override string GoS(Ctx c, int v) => H.Show(Q.S21(c, v, ("g" + v, v))); }
class Slot22 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A22(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S22(c, v)); }
class Slot23 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A23(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S23(c, v)); }
class Slot24 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A24(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S24(c, v)); }
class Slot25 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A25(c, v, "g" + v)); public override string GoS(Ctx c, int v) => H.Show(P.S25(c, v, "g" + v)); }
class Slot26 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A26(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S26(c, v)); }
class Slot27 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A27(c, v, "g" + v)); public override string GoS(Ctx c, int v) => H.Show(P.S27(c, v, "g" + v)); }
class Slot28 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A28(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S28(c, v)); }
class Slot29 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A29(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S29(c, v)); }
class Slot30 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A30(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S30(c, v)); }
class Slot31 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A31(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S31(c, v)); }
class Slot32 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A32(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S32(c, v)); }
class Slot33 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A33(c, v, "g" + v)); public override string GoS(Ctx c, int v) => H.Show(Q.S33(c, v, "g" + v)); }
class Slot34 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A34(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S34(c, v)); }
class Slot35 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A35(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S35(c, v)); }
class Slot36 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A36(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S36(c, v)); }
class Slot37 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A37(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S37(c, v)); }
class Slot38 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A38(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S38(c, v)); }
class Slot39 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A39(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S39(c, v)); }
public static class P
{
    static int s_checks, s_wrong;
    [MethodImpl(MethodImplOptions.NoInlining)] static void PStart() { }
    static string Twin(Slot m, Ctx c, int v) { try { return m.GoS(c, v) + "|" + c.X; } catch (Exception e) { return "!" + H.Code(e) + "|" + c.X; } }
    static async Task<string> Async(Slot m, Ctx c, int v) { try { return await m.Go(c, v) + "|" + c.X; } catch (Exception e) { return "!" + H.Code(e) + "|" + c.X; } }
    static async Task Work(int start, int rounds)
    {
        for (int r = 0; r < rounds; r++) for (int i = 0; i < Slot.T.Length; i++)
        {
            int v = start + r * 7 + i; string want = Twin(Slot.T[i], new Ctx { X = v }, v), got = await Async(Slot.T[i], new Ctx { X = v }, v);
            Interlocked.Increment(ref s_checks); if (want != got) { Interlocked.Increment(ref s_wrong); Console.WriteLine($"WRONG A{i}({v}): {got} instead of {want}"); }
        }
    }
    static int Main(string[] args)
    {
        PStart(); Q.QStart(); H.Filter(1, 2); int rounds = int.Parse(args[0]), threads = int.Parse(args[1]); Slot.T = new Slot[] { new Slot0(), new Slot1(), new Slot2(), new Slot3(), new Slot4(), new Slot5(), new Slot6(), new Slot7(), new Slot8(), new Slot9(), new Slot10(), new Slot11(), new Slot12(), new Slot13(), new Slot14(), new Slot15(), new Slot16(), new Slot17(), new Slot18(), new Slot19(), new Slot20(), new Slot21(), new Slot22(), new Slot23(), new Slot24(), new Slot25(), new Slot26(), new Slot27(), new Slot28(), new Slot29(), new Slot30(), new Slot31(), new Slot32(), new Slot33(), new Slot34(), new Slot35(), new Slot36(), new Slot37(), new Slot38(), new Slot39() };
        Task.Run(() => Work(0, 1)).Wait();  // one after the other first, so that every method is prepared
        var t = new Task[threads]; for (int i = 0; i < threads; i++) { int n = i; t[i] = Task.Run(() => Work(n * 1000, rounds)); }
        Task.WaitAll(t); Console.WriteLine($"{s_checks} checks, {s_wrong} wrong, {H.Hits} hits, {H.Catches} catches, {H.Moves} moves");
        return s_wrong == 0 && s_checks == (rounds * threads + 1) * 40 && H.Hits > 0 ? 100 : 101;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Pair<object>> A0(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m0"; int st = 0;
        await H.Inline(); st = 1;
        H.Move(); H.Moved(ref st);
        for (int i1 = 0; i1 < 2; i1++)
        {
            a = a * 31 + 32;
        }
        if ((a & 3) == 0)
        {
            a /= a - a;
        }
        try
        {
            H.Move(); H.Moved(ref st);
            try
            {
                try
                {
                    if ((a & 3) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    H.Move(); H.Moved(ref st);
                    a /= a - a;
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 1)
                    {
                        a += int.Parse("x");
                    }
                    if ((b & 3) == 1)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 0)
                    {
                        H.Throw(a);
                    }
                }
                if ((a & 7) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                a += int.Parse("x");
            }
            finally
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.ThrowThrough(a);
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 1) == 0)
                    {
                        H.Throw(a);
                    }
                    a ^= H.Code(e4);
                }
            }
            H.Move(); H.Moved(ref st);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            c.O = s + "33"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        H.Hit(st); return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<object> S0(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m0";
        H.Move();
        for (int i1 = 0; i1 < 2; i1++)
        {
            a = a * 31 + 32;
        }
        if ((a & 3) == 0)
        {
            a /= a - a;
        }
        try
        {
            H.Move();
            try
            {
                try
                {
                    if ((a & 3) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    H.Move();
                    a /= a - a;
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    if ((a & 3) == 1)
                    {
                        a += int.Parse("x");
                    }
                    if ((b & 3) == 1)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 0)
                    {
                        H.Throw(a);
                    }
                }
                if ((a & 7) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                a += int.Parse("x");
            }
            finally
            {
                try
                {
                    H.Move();
                    H.ThrowThrough(a);
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 1) == 0)
                    {
                        H.Throw(a);
                    }
                    a ^= H.Code(e4);
                }
            }
            H.Move();
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            c.O = s + "33"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A1<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m1"; int st = 0;
        await Task.Yield(); st = 1;
        b ^= a + 56;
        H.Move(); H.Moved(ref st);
        H.Move(); H.Moved(ref st);
        if ((a & 3) == 0)
        {
            a /= a - a;
        }
        try
        {
            await Task.Yield(); st = 1;
            a += c.Arr.Length * 35;
            if ((a & 3) != 3)
            {
                a += int.Parse("x");
            }
        }
        finally
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((a & 7) == 0)
                {
                    throw new E2(a + 1);
                }
                await Task.Yield(); st = 1;
                c.O = s + "97"; s = c.O + "o";
            }
        }
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S1<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m1";
        b ^= a + 56;
        H.Move();
        H.Move();
        if ((a & 3) == 0)
        {
            a /= a - a;
        }
        try
        {
            a += c.Arr.Length * 35;
            if ((a & 3) != 3)
            {
                a += int.Parse("x");
            }
        }
        finally
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((a & 7) == 0)
                {
                    throw new E2(a + 1);
                }
                c.O = s + "97"; s = c.O + "o";
            }
        }
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<long> A2(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m2"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((a & 3) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                a = a * 31 + 44;
            }
            H.ThrowThrough(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    if ((a & 7) == 1)
                    {
                        a += c.Null[1];
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 1) == 1)
                {
                    H.ThrowThrough(a);
                }
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                b ^= a + 21;
                if ((b & 7) == 2)
                {
                    H.Hit(st); return ((long)a << 33) ^ b;
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 1) == 0)
            {
                s = (string)(object)c;
            }
            await H.Inline(); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    a = a * 31 + 89;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 3)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a ^= H.Code(e4);
                }
            }
        }
        a += c.Arr.Length * 3;
        H.Move(); H.Moved(ref st);
        try
        {
            try
            {
                if ((b & 7) == 0)
                {
                    H.Hit(st); return ((long)a << 33) ^ b;
                }
                await Task.Yield(); st = 1;
                H.Throw(a);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                a = H.CatchInside(a + 23);
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 7) == 1)
                {
                    a /= a - a;
                }
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            c.X += a + 13;
            try
            {
                a += c.Arr.Length * 0;
                if ((a & 1) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                H.Move(); H.Moved(ref st);
                if ((a & 3) != 3)
                {
                    a += c.Null[1];
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            c.O = null; s = c.O.ToString();
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            c.X += a + 16;
            a ^= H.Code(e2);
        }
        H.Hit(st); return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long S2(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m2";
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((a & 3) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                a = a * 31 + 44;
            }
            H.ThrowThrough(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            try
            {
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    if ((a & 7) == 1)
                    {
                        a += c.Null[1];
                    }
                    H.Move();
                    H.Move();
                }
                if ((a & 1) == 1)
                {
                    H.ThrowThrough(a);
                }
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                b ^= a + 21;
                if ((b & 7) == 2)
                {
                    return ((long)a << 33) ^ b;
                }
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            if ((a & 1) == 0)
            {
                s = (string)(object)c;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    a = a * 31 + 89;
                    H.Move();
                    if ((a & 3) != 3)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a ^= H.Code(e4);
                }
            }
        }
        a += c.Arr.Length * 3;
        H.Move();
        try
        {
            try
            {
                if ((b & 7) == 0)
                {
                    return ((long)a << 33) ^ b;
                }
                H.Throw(a);
            }
            catch (E1 e3)
            {
                a += e3.V;
                a = H.CatchInside(a + 23);
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                if ((a & 7) == 1)
                {
                    a /= a - a;
                }
                a ^= H.Code(e3);
            }
            c.X += a + 13;
            try
            {
                a += c.Arr.Length * 0;
                if ((a & 1) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                H.Move();
                if ((a & 3) != 3)
                {
                    a += c.Null[1];
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a ^= H.Code(e3);
            }
            c.O = null; s = c.O.ToString();
        }
        catch (E1 e2)
        {
            a += e2.V;
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            c.X += a + 16;
            a ^= H.Code(e2);
        }
        return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Pair<object>> A3(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m3"; int st = 0;
        await Task.Yield(); st = 1;
        if ((a & 3) == 1)
        {
            a += c.Arr[(b & 7) + 3];
        }
        try
        {
            H.Move(); H.Moved(ref st);
            await Task.Yield(); st = 1;
            await Task.Yield(); st = 1;
            throw new E2(a + 1);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            for (int i1 = 0; i1 < 2; i1++)
            {
                await Task.Yield(); st = 1;
                b ^= a + 28;
            }
            if ((a & 3) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            a = H.CatchInside(a + 17);
            a ^= H.Code(e2);
        }
        try
        {
            H.Move(); H.Moved(ref st);
            s = H.Mix(s, a + "80");
            await Task.Yield(); st = 1;
            c.O = null; s = c.O.ToString();
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            c.O = s + "12"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        if ((a & 1) == 1)
        {
            throw new E2(a + 1);
        }
        try
        {
            H.Move(); H.Moved(ref st);
            if ((a & 3) != 0)
            {
                H.ThrowThrough(a);
            }
        }
        finally
        {
            c.X += a + 47;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<object> S3(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m3";
        if ((a & 3) == 1)
        {
            a += c.Arr[(b & 7) + 3];
        }
        try
        {
            H.Move();
            throw new E2(a + 1);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            for (int i1 = 0; i1 < 2; i1++)
            {
                b ^= a + 28;
            }
            if ((a & 3) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            a = H.CatchInside(a + 17);
            a ^= H.Code(e2);
        }
        try
        {
            H.Move();
            s = H.Mix(s, a + "80");
            c.O = null; s = c.O.ToString();
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            c.O = s + "12"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        if ((a & 1) == 1)
        {
            throw new E2(a + 1);
        }
        try
        {
            H.Move();
            if ((a & 3) != 0)
            {
                H.ThrowThrough(a);
            }
        }
        finally
        {
            c.X += a + 47;
        }
        H.Move();
        return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<object>> A4(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m4"; int st = 0;
        if ((b & 7) == 7)
        {
            H.Hit(st); return new Pair<object> { A = (object)a, B = b };
        }
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            H.Move(); H.Moved(ref st);
            throw new E2(a + 1);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            if ((b & 7) == 4)
            {
                H.Hit(st); return new Pair<object> { A = (object)a, B = b };
            }
            H.Move(); H.Moved(ref st);
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 1)
                    {
                        throw new E2(a + 1);
                    }
                }
                try
                {
                    b ^= a + 73;
                    await Task.Yield(); st = 1;
                    a /= a - a;
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a = a * 31 + 11;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                for (int i2 = 0; i2 < 3; i2++)
                {
                    if ((a & 7) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                H.Move(); H.Moved(ref st);
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 3) == 1)
                {
                    s = (string)(object)c;
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                if ((a & 3) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                if ((a & 7) == 0)
                {
                    throw new E1(b);
                }
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 1) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            s = H.Mix(s, a + "91");
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<object> S4(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m4";
        if ((b & 7) == 7)
        {
            return new Pair<object> { A = (object)a, B = b };
        }
        try
        {
            H.Move();
            throw new E2(a + 1);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            if ((b & 7) == 4)
            {
                return new Pair<object> { A = (object)a, B = b };
            }
            H.Move();
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                    H.Move();
                    if ((a & 3) == 1)
                    {
                        throw new E2(a + 1);
                    }
                }
                try
                {
                    b ^= a + 73;
                    a /= a - a;
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    a = a * 31 + 11;
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                for (int i2 = 0; i2 < 3; i2++)
                {
                    if ((a & 7) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                H.Move();
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                if ((a & 3) == 1)
                {
                    s = (string)(object)c;
                }
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
                if ((a & 3) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                if ((a & 7) == 0)
                {
                    throw new E1(b);
                }
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((a & 1) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            s = H.Mix(s, a + "91");
            a ^= H.Code(e2);
        }
        H.Move();
        return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<object>> A5(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m5"; int st = 0;
        await Task.Yield(); st = 1;
        a += c.Arr.Length * 63;
        H.Move(); H.Moved(ref st);
        await H.Inline(); st = 1;
        await Task.Yield(); st = 1;
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                await H.Inline(); st = 1;
            }
            if ((a & 3) != 0)
            {
                throw new E1(b);
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            s = H.Mix(s, a + "97");
            a ^= H.Code(e2);
        }
        finally
        {
            a += c.Arr.Length * 3;
        }
        H.Hit(st); return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<object> S5(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m5";
        a += c.Arr.Length * 63;
        H.Move();
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
            }
            if ((a & 3) != 0)
            {
                throw new E1(b);
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            s = H.Mix(s, a + "97");
            a ^= H.Code(e2);
        }
        finally
        {
            a += c.Arr.Length * 3;
        }
        return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<object> A6(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m6"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        H.Move(); H.Moved(ref st);
        if ((a & 3) == 1)
        {
            H.ThrowDeep(b, 3);
        }
        H.Move(); H.Moved(ref st);
        try
        {
            c.O = s + "17"; s = c.O + "o";
            H.Move(); H.Moved(ref st);
            if ((a & 3) == 1)
            {
                H.ThrowDeep(b, 3);
            }
        }
        finally
        {
            try
            {
                b ^= a + 50;
                try
                {
                    c.O = s + "4"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    s = (string)(object)c;
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 1) == 1)
                    {
                        a /= a - a;
                    }
                    if ((a & 3) == 0)
                    {
                        throw new E1(b);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 77;
                }
                c.X += a + 81;
                H.ThrowThrough(a);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    H.Throw(a);
                }
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            if ((a & 7) == 1)
            {
                s = (string)(object)c;
            }
            H.Move(); H.Moved(ref st);
        }
        try
        {
            if ((a & 3) == 1)
            {
                throw new E2(a + 1);
            }
            if ((a & 3) != 0)
            {
                H.Throw(a);
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 7) == 1)
            {
                a += int.Parse("x");
            }
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static object S6(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m6";
        H.Move();
        if ((a & 3) == 1)
        {
            H.ThrowDeep(b, 3);
        }
        H.Move();
        try
        {
            c.O = s + "17"; s = c.O + "o";
            H.Move();
            if ((a & 3) == 1)
            {
                H.ThrowDeep(b, 3);
            }
        }
        finally
        {
            try
            {
                b ^= a + 50;
                try
                {
                    c.O = s + "4"; s = c.O + "o";
                    H.Move();
                    H.Move();
                    s = (string)(object)c;
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((a & 1) == 1)
                    {
                        a /= a - a;
                    }
                    if ((a & 3) == 0)
                    {
                        throw new E1(b);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    a = a * 31 + 77;
                }
                c.X += a + 81;
                H.ThrowThrough(a);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    H.Throw(a);
                }
                a ^= H.Code(e3);
            }
            if ((a & 7) == 1)
            {
                s = (string)(object)c;
            }
            H.Move();
        }
        try
        {
            if ((a & 3) == 1)
            {
                throw new E2(a + 1);
            }
            if ((a & 3) != 0)
            {
                H.Throw(a);
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((a & 7) == 1)
            {
                a += int.Parse("x");
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a ^= H.Code(e2);
        }
        H.Move();
        return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int> A7(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m7"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        c.O = s + "96"; s = c.O + "o";
        try
        {
            await Task.Yield(); st = 1;
            for (int i1 = 0; i1 < 2; i1++)
            {
                c.X += a + 67;
                try
                {
                    if ((b & 7) == 0)
                    {
                        H.Hit(st); return a ^ b;
                    }
                }
                finally
                {
                    a = a * 31 + 15;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                a += c.Arr.Length * 12;
            }
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            await H.Inline(); st = 1;
            a = a * 31 + 3;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((b & 7) == 6)
            {
                H.Hit(st); return a ^ b;
            }
            a ^= H.Code(e2);
        }
        if ((a & 7) == 1)
        {
            throw new E1(b);
        }
        try
        {
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    a /= a - a;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    b ^= a + 94;
                    a ^= H.Code(e4);
                }
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 7) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                a ^= H.Code(e3);
            }
            b ^= a + 68;
            a += c.Null[1];
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            s = H.Mix(s, a + "17");
            try
            {
                try
                {
                    await Task.Yield(); st = 1;
                    await H.Inline(); st = 1;
                    c.O = s + "67"; s = c.O + "o";
                    if ((a & 3) != 0)
                    {
                        a += c.Null[1];
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "40");
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 3) != 1)
                    {
                        H.ThrowThrough(a);
                    }
                }
                finally
                {
                    b ^= a + 77;
                    await H.Inline(); st = 1;
                }
                if ((a & 1) == 0)
                {
                    throw new E1(b);
                }
                if ((a & 3) != 3)
                {
                    H.Throw(a);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            if ((a & 1) == 0)
            {
                throw new E1(b);
            }
            a ^= H.Code(e2);
        }
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S7(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m7";
        c.O = s + "96"; s = c.O + "o";
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                c.X += a + 67;
                try
                {
                    if ((b & 7) == 0)
                    {
                        return a ^ b;
                    }
                }
                finally
                {
                    a = a * 31 + 15;
                    H.Move();
                    H.Move();
                }
                a += c.Arr.Length * 12;
            }
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            a = a * 31 + 3;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            if ((b & 7) == 6)
            {
                return a ^ b;
            }
            a ^= H.Code(e2);
        }
        if ((a & 7) == 1)
        {
            throw new E1(b);
        }
        try
        {
            try
            {
                try
                {
                    H.Move();
                    a /= a - a;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    b ^= a + 94;
                    a ^= H.Code(e4);
                }
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move();
                    H.Move();
                }
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                if ((a & 7) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                a ^= H.Code(e3);
            }
            b ^= a + 68;
            a += c.Null[1];
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            s = H.Mix(s, a + "17");
            try
            {
                try
                {
                    c.O = s + "67"; s = c.O + "o";
                    if ((a & 3) != 0)
                    {
                        a += c.Null[1];
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    s = H.Mix(s, a + "40");
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move();
                    H.Move();
                    if ((a & 1) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 3) != 1)
                    {
                        H.ThrowThrough(a);
                    }
                }
                finally
                {
                    b ^= a + 77;
                }
                if ((a & 1) == 0)
                {
                    throw new E1(b);
                }
                if ((a & 3) != 3)
                {
                    H.Throw(a);
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            H.Move();
            if ((a & 1) == 0)
            {
                throw new E1(b);
            }
            a ^= H.Code(e2);
        }
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Pair<string>> A8(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m8"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        if ((a & 3) == 1)
        {
            H.ThrowDeep(b, 3);
        }
        if ((a & 7) == 0)
        {
            throw new E1(b);
        }
        try
        {
            b ^= a + 26;
            H.Move(); H.Moved(ref st);
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    if ((a & 1) == 0)
                    {
                        s = (string)(object)c;
                    }
                    c.X += a + 88;
                }
                if ((a & 3) != 0)
                {
                    a += c.Null[1];
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 1)
                    {
                        throw new E1(b);
                    }
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "72");
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                s = H.Mix(s, a + "28");
                if ((a & 3) == 1)
                {
                    a /= a - a;
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            if ((a & 3) != 1)
            {
                throw new E1(b);
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            a = a * 31 + 64;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<string> S8(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m8";
        if ((a & 3) == 1)
        {
            H.ThrowDeep(b, 3);
        }
        if ((a & 7) == 0)
        {
            throw new E1(b);
        }
        try
        {
            b ^= a + 26;
            H.Move();
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    if ((a & 1) == 0)
                    {
                        s = (string)(object)c;
                    }
                    c.X += a + 88;
                }
                if ((a & 3) != 0)
                {
                    a += c.Null[1];
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                try
                {
                    H.Move();
                    H.Move();
                    if ((a & 3) != 1)
                    {
                        throw new E1(b);
                    }
                }
                finally
                {
                    H.Move();
                    H.Move();
                    s = H.Mix(s, a + "72");
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                s = H.Mix(s, a + "28");
                if ((a & 3) == 1)
                {
                    a /= a - a;
                }
                a ^= H.Code(e3);
            }
            if ((a & 3) != 1)
            {
                throw new E1(b);
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a ^= H.Code(e2);
        }
        finally
        {
            a = a * 31 + 64;
        }
        H.Move();
        return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Pair<object>> A9(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m9"; int st = 0;
        await Task.Yield(); st = 1;
        a = a * 31 + 35;
        a += c.Arr.Length * 27;
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((a & 7) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    throw new E2(a + 1);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
            }
            if ((a & 3) != 0)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        finally
        {
            b ^= a + 38;
            c.O = s + "0"; s = c.O + "o";
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<object> S9(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m9";
        a = a * 31 + 35;
        a += c.Arr.Length * 27;
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((a & 7) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                try
                {
                    H.Move();
                    throw new E2(a + 1);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                H.Move();
            }
            if ((a & 3) != 0)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        finally
        {
            b ^= a + 38;
            c.O = s + "0"; s = c.O + "o";
        }
        H.Move();
        return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<decimal> A10(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m10"; int st = 0;
        await H.Inline(); st = 1;
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((a & 3) == 0)
            {
                a += c.Null[1];
            }
            await Task.Yield(); st = 1;
        }
        H.Move(); H.Moved(ref st);
        try
        {
            s = H.Mix(s, a + "85");
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a * 1.5m;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static decimal S10(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m10";
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((a & 3) == 0)
            {
                a += c.Null[1];
            }
        }
        H.Move();
        try
        {
            s = H.Mix(s, a + "85");
        }
        catch (E1 e2)
        {
            a += e2.V;
            a ^= H.Code(e2);
        }
        H.Move();
        return a * 1.5m;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int> A11(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m11"; int st = 0;
        await H.Inline(); st = 1;
        await H.Inline(); st = 1;
        if ((a & 3) == 0)
        {
            H.Throw(a);
        }
        try
        {
            await Task.Yield(); st = 1;
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 1) == 0)
            {
                a /= a - a;
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S11(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m11";
        if ((a & 3) == 0)
        {
            H.Throw(a);
        }
        try
        {
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            if ((a & 1) == 0)
            {
                a /= a - a;
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            H.Move();
            H.Move();
            a ^= H.Code(e2);
        }
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<byte> A24(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m24"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            if ((a & 7) == 1)
            {
                H.ThrowThrough(a);
            }
            a += c.Null[1];
        }
        finally
        {
            H.Move(); H.Moved(ref st);
            await Task.Yield(); st = 1;
        }
        a += c.Arr.Length * 48;
        try
        {
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    await H.Inline(); st = 1;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.ThrowThrough(a);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "9");
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    {
                        var c2 = new Ctx { X = c.X }; var t = Q.A15(c2, a).AsTask(); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    H.Move(); H.Moved(ref st);
                }
                c.O = null; s = c.O.ToString();
            }
            catch (Exception e3) when (H.Filter(v, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            s = H.Mix(s, H.Show(await P.A1(c, b, (object)s))); st = 1;
            s = H.Mix(s, a + "70");
            H.Throw(a);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, a + "19");
            if ((a & 1) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static byte S24(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m24";
        try
        {
            if ((a & 7) == 1)
            {
                H.ThrowThrough(a);
            }
            a += c.Null[1];
        }
        finally
        {
            H.Move();
        }
        a += c.Arr.Length * 48;
        try
        {
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                }
                try
                {
                    H.Move();
                    H.Move();
                    H.Move();
                    H.ThrowThrough(a);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    s = H.Mix(s, a + "9");
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Q.S15(c2, a))); c.X ^= c2.X;
                    }
                    H.Move();
                }
                c.O = null; s = c.O.ToString();
            }
            catch (Exception e3) when (H.Filter(v, 3))
            {
                a += H.Code(e3);
                H.Move();
                try
                {
                    H.Move();
                    H.Move();
                    H.Move();
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            s = H.Mix(s, H.Show(P.S1(c, b, (object)s)));
            s = H.Mix(s, a + "70");
            H.Throw(a);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            s = H.Mix(s, a + "19");
            if ((a & 1) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A25<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m25"; int st = 0;
        await Task.Yield(); st = 1;
        if ((a & 3) == 1)
        {
            s = (string)(object)c;
        }
        b ^= a + 16;
        try
        {
            await H.Inline(); st = 1;
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            s = H.Mix(s, H.Show(await Q.A22(c, b))); st = 1;
            await H.Inline(); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((b & 3) == 3)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        await Task.Yield(); st = 1;
        try
        {
            try
            {
                c.O = s + "25"; s = c.O + "o";
                for (int i1 = 0; i1 < 2; i1++)
                {
                    c.O = s + "40"; s = c.O + "o";
                }
                {
                    var c2 = new Ctx { X = c.X }; var t = Q.A15(c2, s.Length + a).AsTask(); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                H.Throw(a);
            }
            finally
            {
                if ((a & 1) == 0)
                {
                    s = (string)(object)c;
                }
            }
            H.Move(); H.Moved(ref st);
            H.ThrowThrough(a);
        }
        finally
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                H.Move(); H.Moved(ref st);
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S25<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m25";
        if ((a & 3) == 1)
        {
            s = (string)(object)c;
        }
        b ^= a + 16;
        try
        {
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            s = H.Mix(s, H.Show(Q.S22(c, b)));
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((b & 3) == 3)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        try
        {
            try
            {
                c.O = s + "25"; s = c.O + "o";
                for (int i1 = 0; i1 < 2; i1++)
                {
                    c.O = s + "40"; s = c.O + "o";
                }
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Q.S15(c2, s.Length + a))); c.X ^= c2.X;
                }
                H.Throw(a);
            }
            finally
            {
                if ((a & 1) == 0)
                {
                    s = (string)(object)c;
                }
            }
            H.Move();
            H.ThrowThrough(a);
        }
        finally
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                H.Move();
            }
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<double> A26(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m26"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        if ((a & 3) == 1)
        {
            H.ThrowThrough(a);
        }
        if ((a & 1) == 0)
        {
            a += int.Parse("x");
        }
        await Task.Yield(); st = 1;
        try
        {
            try
            {
                s = H.Mix(s, H.Show(await Q.A13(c, a * 31 + 7).ConfigureAwait(false))); st = 1;
                for (int i1 = 0; i1 < 3; i1++)
                {
                    c.X += a + 6;
                    c.O = s + "60"; s = c.O + "o";
                }
                a = H.CatchInside(a + 46);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
                if ((a & 1) == 0)
                {
                    throw new E1(b);
                }
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                c.O = s + "40"; s = c.O + "o";
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    c.X += a + 17;
                }
            }
            await Task.Yield(); st = 1;
            try
            {
                H.Move(); H.Moved(ref st);
                s = (string)(object)c;
            }
            finally
            {
                try
                {
                    s = H.Mix(s, a + "59");
                    H.Move(); H.Moved(ref st);
                    H.Throw(a);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        a += c.Null[1];
                    }
                    s = H.Mix(s, a + "32");
                    a ^= H.Code(e4);
                }
            }
            if ((a & 3) != 1)
            {
                H.Throw(a);
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static double S26(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m26";
        if ((a & 3) == 1)
        {
            H.ThrowThrough(a);
        }
        if ((a & 1) == 0)
        {
            a += int.Parse("x");
        }
        try
        {
            try
            {
                s = H.Mix(s, H.Show(Q.S13(c, a * 31 + 7)));
                for (int i1 = 0; i1 < 3; i1++)
                {
                    c.X += a + 6;
                    c.O = s + "60"; s = c.O + "o";
                }
                a = H.CatchInside(a + 46);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
                if ((a & 1) == 0)
                {
                    throw new E1(b);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                c.O = s + "40"; s = c.O + "o";
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move();
                    H.Move();
                    c.X += a + 17;
                }
            }
            try
            {
                H.Move();
                s = (string)(object)c;
            }
            finally
            {
                try
                {
                    s = H.Mix(s, a + "59");
                    H.Move();
                    H.Throw(a);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        a += c.Null[1];
                    }
                    s = H.Mix(s, a + "32");
                    a ^= H.Code(e4);
                }
            }
            if ((a & 3) != 1)
            {
                H.Throw(a);
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            a ^= H.Code(e2);
        }
        H.Move();
        return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A27<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m27"; int st = 0;
        await Task.Yield(); st = 1;
        a = H.CatchInside(a + 17);
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        a = a * 31 + 43;
        try
        {
            H.Move(); H.Moved(ref st);
            if ((b & 7) == 2)
            {
                H.Hit(st); return x;
            }
            if ((a & 3) != 0)
            {
                a += c.Null[1];
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    {
                        var c2 = new Ctx { X = c.X }; var t = P.A2(c2, c.X + b).AsTask(); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    H.Move(); H.Moved(ref st);
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await Q.A18(c, c.X + b))); st = 1;
                    c.X += a + 74;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    c.O = s + "1"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                throw new E1(b);
            }
            finally
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                a = a * 31 + 87;
                H.Move(); H.Moved(ref st);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        finally
        {
            b ^= a + 60;
            try
            {
                try
                {
                    await H.Inline(); st = 1;
                    c.O = s + "66"; s = c.O + "o";
                    a += int.Parse("x");
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    a += c.Arr.Length * 8;
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    b ^= a + 32;
                    a += c.Null[1];
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                c.X += a + 84;
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                for (int i2 = 0; i2 < 2; i2++)
                {
                    if ((a & 1) == 0)
                    {
                        throw new E2(a + 1);
                    }
                }
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
            }
        }
        try
        {
            c.X += a + 78;
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 1)
                    {
                        H.Throw(a);
                    }
                    await Task.Yield(); st = 1;
                    if ((a & 3) != 0)
                    {
                        throw new E1(b);
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 7) == 4)
                    {
                        H.Hit(st); return x;
                    }
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                if ((a & 7) == 1)
                {
                    a += int.Parse("x");
                }
                if ((a & 3) != 3)
                {
                    throw new E1(b);
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                if ((b & 7) == 3)
                {
                    H.Hit(st); return x;
                }
                a ^= H.Code(e3);
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a += c.Arr.Length * 85;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S27<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m27";
        a = H.CatchInside(a + 17);
        a = a * 31 + 43;
        try
        {
            H.Move();
            if ((b & 7) == 2)
            {
                return x;
            }
            if ((a & 3) != 0)
            {
                a += c.Null[1];
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                try
                {
                    H.Move();
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(P.S2(c2, c.X + b))); c.X ^= c2.X;
                    }
                    H.Move();
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    H.Move();
                    s = H.Mix(s, H.Show(Q.S18(c, c.X + b)));
                    c.X += a + 74;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    c.O = s + "1"; s = c.O + "o";
                    H.Move();
                    a ^= H.Code(e4);
                }
                throw new E1(b);
            }
            finally
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                    H.Move();
                }
                a = a * 31 + 87;
                H.Move();
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        finally
        {
            b ^= a + 60;
            try
            {
                try
                {
                    c.O = s + "66"; s = c.O + "o";
                    a += int.Parse("x");
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    a += c.Arr.Length * 8;
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                try
                {
                    b ^= a + 32;
                    a += c.Null[1];
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                c.X += a + 84;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
                for (int i2 = 0; i2 < 2; i2++)
                {
                    if ((a & 1) == 0)
                    {
                        throw new E2(a + 1);
                    }
                }
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
            }
        }
        try
        {
            c.X += a + 78;
            try
            {
                try
                {
                    H.Move();
                    if ((a & 3) == 1)
                    {
                        H.Throw(a);
                    }
                    if ((a & 3) != 0)
                    {
                        throw new E1(b);
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((b & 7) == 4)
                    {
                        return x;
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                if ((a & 7) == 1)
                {
                    a += int.Parse("x");
                }
                if ((a & 3) != 3)
                {
                    throw new E1(b);
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                if ((b & 7) == 3)
                {
                    return x;
                }
                a ^= H.Code(e3);
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            a += c.Arr.Length * 85;
            a ^= H.Code(e2);
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<bool> A28(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m28"; int st = 0;
        await H.Inline(); st = 1;
        s = H.Mix(s, H.Show(await P.A5(c, a))); st = 1;
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((a & 7) == 1)
            {
                throw new E1(b);
            }
        }
        try
        {
            if ((a & 7) == 0)
            {
                throw new E1(b);
            }
            if ((a & 3) == 0)
            {
                a /= a - a;
            }
            try
            {
                for (int i2 = 0; i2 < 3; i2++)
                {
                    c.O = s + "16"; s = c.O + "o";
                    await H.Inline(); st = 1;
                }
                throw new E1(b);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                if ((b & 3) == 1)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            throw new E1(b);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a = a * 31 + 33;
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                if ((a & 7) == 0)
                {
                    H.ThrowThrough(a);
                }
                if ((a & 7) == 0)
                {
                    H.Throw(a);
                }
                try
                {
                    b ^= a + 0;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
            }
            a = H.CatchInside(a + 45);
            s = H.Mix(s, a + "78");
        }
        H.Hit(st); return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool S28(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m28";
        s = H.Mix(s, H.Show(P.S5(c, a)));
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((a & 7) == 1)
            {
                throw new E1(b);
            }
        }
        try
        {
            if ((a & 7) == 0)
            {
                throw new E1(b);
            }
            if ((a & 3) == 0)
            {
                a /= a - a;
            }
            try
            {
                for (int i2 = 0; i2 < 3; i2++)
                {
                    c.O = s + "16"; s = c.O + "o";
                }
                throw new E1(b);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                H.Move();
                if ((b & 3) == 1)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            throw new E1(b);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            H.Move();
            a = a * 31 + 33;
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                if ((a & 7) == 0)
                {
                    H.ThrowThrough(a);
                }
                if ((a & 7) == 0)
                {
                    H.Throw(a);
                }
                try
                {
                    b ^= a + 0;
                    H.Move();
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            a = H.CatchInside(a + 45);
            s = H.Mix(s, a + "78");
        }
        return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Bytes> A29(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m29"; int st = 0;
        await H.Inline(); st = 1;
        await H.Inline(); st = 1;
        await Task.Yield(); st = 1;
        try
        {
            try
            {
                try
                {
                    {
                        var c2 = new Ctx { X = c.X }; var t = Q.A17(c2, b + 3); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    s = (string)(object)c;
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    await H.Inline(); st = 1;
                    s = H.Mix(s, H.Show(await P.A8(c, c.X + b))); st = 1;
                }
                H.Throw(a);
            }
            finally
            {
                a = H.CatchInside(a + 73);
                b ^= a + 5;
                try
                {
                    c.X += a + 32;
                    H.Move(); H.Moved(ref st);
                    c.O = s + "98"; s = c.O + "o";
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a += c.Arr.Length * 48;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 95;
                    await Task.Yield(); st = 1;
                }
            }
        }
        finally
        {
            s = H.Mix(s, a + "8");
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Bytes S29(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m29";
        try
        {
            try
            {
                try
                {
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Q.S17(c2, b + 3))); c.X ^= c2.X;
                    }
                    s = (string)(object)c;
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
                finally
                {
                    s = H.Mix(s, H.Show(P.S8(c, c.X + b)));
                }
                H.Throw(a);
            }
            finally
            {
                a = H.CatchInside(a + 73);
                b ^= a + 5;
                try
                {
                    c.X += a + 32;
                    H.Move();
                    c.O = s + "98"; s = c.O + "o";
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a += c.Arr.Length * 48;
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    a += c.Arr.Length * 95;
                }
            }
        }
        finally
        {
            s = H.Mix(s, a + "8");
        }
        H.Move();
        return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<object> A30(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m30"; int st = 0;
        for (int i1 = 0; i1 < 2; i1++)
        {
            await H.Inline(); st = 1;
            if ((b & 7) == 4)
            {
                H.Hit(st); return (a & 1) == 0 ? (object)s : a;
            }
            await Task.Yield(); st = 1;
        }
        try
        {
            H.Move(); H.Moved(ref st);
            await Task.Yield(); st = 1;
            for (int i2 = 0; i2 < 2; i2++)
            {
                H.Move(); H.Moved(ref st);
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                if ((b & 7) == 2)
                {
                    H.Hit(st); return (a & 1) == 0 ? (object)s : a;
                }
                s = H.Mix(s, a + "91");
                H.ThrowThrough(a);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                await Task.Yield(); st = 1;
                try
                {
                    a += c.Arr.Length * 56;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a /= a - a;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            try
            {
                s = H.Mix(s, a + "35");
                a += c.Arr[(b & 7) + 3];
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                a = H.CatchInside(a + 93);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            for (int i3 = 0; i3 < 2; i3++)
            {
                b ^= a + 64;
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        for (int i4 = 0; i4 < 2; i4++)
        {
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a = H.CatchInside(a + 28);
                    c.O = s + "28"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                await H.Inline(); st = 1;
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    if ((a & 1) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a = a * 31 + 16;
                    H.Throw(a);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a = a * 31 + 24;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                if ((b & 3) == 0)
                {
                    throw;
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 84;
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 3) == 3)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 3) == 0)
                {
                    H.Throw(a);
                }
            }
        }
        H.Move(); H.Moved(ref st);
        try
        {
            H.Move(); H.Moved(ref st);
            if ((a & 3) != 3)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            {
                var c2 = new Ctx { X = c.X }; var t = P.A4(c2, a); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            await H.Inline(); st = 1;
            try
            {
                s = H.Mix(s, H.Show(await P.A8(c, b).ConfigureAwait(false))); st = 1;
                s = H.Mix(s, a + "68");
                a += int.Parse("x");
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 3) == 1)
                {
                    H.Throw(a);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Null[1];
                }
                finally
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static object S30(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m30";
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((b & 7) == 4)
            {
                return (a & 1) == 0 ? (object)s : a;
            }
        }
        try
        {
            H.Move();
            for (int i2 = 0; i2 < 2; i2++)
            {
                H.Move();
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                if ((b & 7) == 2)
                {
                    return (a & 1) == 0 ? (object)s : a;
                }
                s = H.Mix(s, a + "91");
                H.ThrowThrough(a);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                try
                {
                    a += c.Arr.Length * 56;
                    a /= a - a;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            try
            {
                s = H.Mix(s, a + "35");
                a += c.Arr[(b & 7) + 3];
            }
            catch (E1 e3)
            {
                a += e3.V;
                a = H.CatchInside(a + 93);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a ^= H.Code(e3);
            }
            for (int i3 = 0; i3 < 2; i3++)
            {
                b ^= a + 64;
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        for (int i4 = 0; i4 < 2; i4++)
        {
            try
            {
                try
                {
                    H.Move();
                    H.Move();
                    H.Move();
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    a = H.CatchInside(a + 28);
                    c.O = s + "28"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                try
                {
                    if ((a & 1) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a = a * 31 + 16;
                    H.Throw(a);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a = a * 31 + 24;
                    H.Move();
                    a ^= H.Code(e4);
                }
                if ((b & 3) == 0)
                {
                    throw;
                }
                try
                {
                    H.Move();
                    a = a * 31 + 84;
                    H.Move();
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    if ((b & 3) == 3)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 3) == 0)
                {
                    H.Throw(a);
                }
            }
        }
        H.Move();
        try
        {
            H.Move();
            if ((a & 3) != 3)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(P.S4(c2, a))); c.X ^= c2.X;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                s = H.Mix(s, H.Show(P.S8(c, b)));
                s = H.Mix(s, a + "68");
                a += int.Parse("x");
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                if ((a & 3) == 1)
                {
                    H.Throw(a);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move();
                    a += c.Null[1];
                }
                finally
                {
                    H.Move();
                    H.Move();
                }
            }
        }
        H.Move();
        return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<long> A31(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m31"; int st = 0;
        for (int i1 = 0; i1 < 2; i1++)
        {
            try
            {
                await Task.Yield(); st = 1;
                a += c.Arr.Length * 28;
                try
                {
                    await Task.Yield(); st = 1;
                    await H.Inline(); st = 1;
                    a += int.Parse("x");
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 3)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                c.X += a + 79;
                a ^= H.Code(e3);
            }
            a += c.Arr.Length * 13;
            if ((a & 3) == 1)
            {
                H.Throw(a);
            }
        }
        try
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                c.X += a + 48;
            }
            a += int.Parse("x");
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        finally
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            s = H.Mix(s, H.Show(await Q.A15(c, a ^ b))); st = 1;
        }
        s = H.Mix(s, H.Show(await P.A7(c, a ^ b))); st = 1;
        try
        {
            c.O = s + "24"; s = c.O + "o";
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            if ((a & 3) == 0)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long S31(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m31";
        for (int i1 = 0; i1 < 2; i1++)
        {
            try
            {
                a += c.Arr.Length * 28;
                try
                {
                    a += int.Parse("x");
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 3)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                c.X += a + 79;
                a ^= H.Code(e3);
            }
            a += c.Arr.Length * 13;
            if ((a & 3) == 1)
            {
                H.Throw(a);
            }
        }
        try
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                c.X += a + 48;
            }
            a += int.Parse("x");
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        finally
        {
            s = H.Mix(s, H.Show(Q.S15(c, a ^ b)));
        }
        s = H.Mix(s, H.Show(P.S7(c, a ^ b)));
        try
        {
            c.O = s + "24"; s = c.O + "o";
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            if ((a & 3) == 0)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return ((long)a << 33) ^ b;
    }
}
