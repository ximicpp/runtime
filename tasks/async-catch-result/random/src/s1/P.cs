using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading; using System.Threading.Tasks;
class Slot0 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A0(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S0(c, v)); }
class Slot1 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A1(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S1(c, v)); }
class Slot2 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A2(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S2(c, v)); }
class Slot3 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A3(c, v, "g" + v)); public override string GoS(Ctx c, int v) => H.Show(P.S3(c, v, "g" + v)); }
class Slot4 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A4(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S4(c, v)); }
class Slot5 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A5(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S5(c, v)); }
class Slot6 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A6(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S6(c, v)); }
class Slot7 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A7(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S7(c, v)); }
class Slot8 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A8(c, v, ("g" + v, v))); public override string GoS(Ctx c, int v) => H.Show(P.S8(c, v, ("g" + v, v))); }
class Slot9 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A9(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S9(c, v)); }
class Slot10 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A10(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S10(c, v)); }
class Slot11 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A11(c, v, "g" + v)); public override string GoS(Ctx c, int v) => H.Show(P.S11(c, v, "g" + v)); }
class Slot12 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A12(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S12(c, v)); }
class Slot13 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A13(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S13(c, v)); }
class Slot14 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A14(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S14(c, v)); }
class Slot15 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A15(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S15(c, v)); }
class Slot16 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A16(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S16(c, v)); }
class Slot17 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A17(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S17(c, v)); }
class Slot18 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A18(c, v, ("g" + v, v))); public override string GoS(Ctx c, int v) => H.Show(Q.S18(c, v, ("g" + v, v))); }
class Slot19 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A19(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S19(c, v)); }
class Slot20 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A20(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S20(c, v)); }
class Slot21 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A21(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S21(c, v)); }
class Slot22 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A22(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S22(c, v)); }
class Slot23 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A23(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S23(c, v)); }
class Slot24 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A24(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S24(c, v)); }
class Slot25 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A25(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S25(c, v)); }
class Slot26 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A26(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S26(c, v)); }
class Slot27 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A27(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S27(c, v)); }
class Slot28 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A28(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S28(c, v)); }
class Slot29 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A29(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S29(c, v)); }
class Slot30 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A30(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S30(c, v)); }
class Slot31 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A31(c, v, "g" + v)); public override string GoS(Ctx c, int v) => H.Show(P.S31(c, v, "g" + v)); }
class Slot32 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A32(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S32(c, v)); }
class Slot33 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A33(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S33(c, v)); }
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
    public static async ValueTask<long> A0(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m0"; int st = 0;
        H.Move(); H.Moved(ref st);
        try
        {
            if ((a & 1) == 0)
            {
                s = (string)(object)c;
            }
            try
            {
                try
                {
                    if ((a & 7) == 1)
                    {
                        a += int.Parse("x");
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.ThrowDeep(b, 3);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 1) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    a ^= H.Code(e4);
                }
                try
                {
                    c.O = s + "9"; s = c.O + "o";
                    a = a * 31 + 57;
                    if ((a & 3) != 1)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, a + "67");
                    a ^= H.Code(e4);
                }
                a /= a - a;
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            H.Move(); H.Moved(ref st);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            if ((b & 3) == 3)
            {
                throw;
            }
            if ((a & 1) == 1)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 3) == 1)
            {
                H.Throw(a);
            }
            H.Move(); H.Moved(ref st);
            b ^= a + 6;
            a ^= H.Code(e2);
        }
        try
        {
            await H.Inline(); st = 1;
            a /= a - a;
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                H.Move(); H.Moved(ref st);
                try
                {
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                    await Task.Yield(); st = 1;
                    if ((a & 3) == 0)
                    {
                        a += int.Parse("x");
                    }
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    a += c.Arr.Length * 41;
                    a ^= H.Code(e4);
                }
                c.X += a + 27;
                s = (string)(object)c;
            }
            finally
            {
                try
                {
                    if ((a & 7) == 0)
                    {
                        throw new E1(b);
                    }
                    H.Move(); H.Moved(ref st);
                    b ^= a + 21;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await H.Inline(); st = 1;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a += c.Arr.Length * 18;
                }
                try
                {
                    a = H.CatchInside(a + 48);
                    a = H.CatchInside(a + 28);
                    if ((a & 3) != 2)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
            }
            a ^= H.Code(e2);
        }
        finally
        {
            c.X += a + 14;
            try
            {
                a += c.Arr.Length * 75;
                throw new E2(a + 1);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    b ^= a + 79;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    throw new E1(b);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 3) == 0)
                    {
                        s = (string)(object)c;
                    }
                    H.Move(); H.Moved(ref st);
                    b ^= a + 40;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 7) == 0)
                {
                    a += c.Null[1];
                }
            }
            await Task.Yield(); st = 1;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long S0(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m0";
        H.Move();
        try
        {
            if ((a & 1) == 0)
            {
                s = (string)(object)c;
            }
            try
            {
                try
                {
                    if ((a & 7) == 1)
                    {
                        a += int.Parse("x");
                    }
                    H.Move();
                    H.Move();
                    H.ThrowDeep(b, 3);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    if ((a & 1) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    a ^= H.Code(e4);
                }
                try
                {
                    c.O = s + "9"; s = c.O + "o";
                    a = a * 31 + 57;
                    if ((a & 3) != 1)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    s = H.Mix(s, a + "67");
                    a ^= H.Code(e4);
                }
                a /= a - a;
            }
            catch (E1 e3)
            {
                a += e3.V;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a ^= H.Code(e3);
            }
            H.Move();
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((b & 3) == 3)
            {
                throw;
            }
            if ((a & 1) == 1)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((a & 3) == 1)
            {
                H.Throw(a);
            }
            H.Move();
            b ^= a + 6;
            a ^= H.Code(e2);
        }
        try
        {
            a /= a - a;
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            try
            {
                H.Move();
                try
                {
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                    if ((a & 3) == 0)
                    {
                        a += int.Parse("x");
                    }
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    a += c.Arr.Length * 41;
                    a ^= H.Code(e4);
                }
                c.X += a + 27;
                s = (string)(object)c;
            }
            finally
            {
                try
                {
                    if ((a & 7) == 0)
                    {
                        throw new E1(b);
                    }
                    H.Move();
                    b ^= a + 21;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    a += c.Arr.Length * 18;
                }
                try
                {
                    a = H.CatchInside(a + 48);
                    a = H.CatchInside(a + 28);
                    if ((a & 3) != 2)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            a ^= H.Code(e2);
        }
        finally
        {
            c.X += a + 14;
            try
            {
                a += c.Arr.Length * 75;
                throw new E2(a + 1);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                try
                {
                    H.Move();
                    H.Move();
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    b ^= a + 79;
                    H.Move();
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move();
                    throw new E1(b);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((a & 3) == 0)
                    {
                        s = (string)(object)c;
                    }
                    H.Move();
                    b ^= a + 40;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 7) == 0)
                {
                    a += c.Null[1];
                }
            }
        }
        H.Move();
        return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<object>> A1(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m1"; int st = 0;
        await Task.Yield(); st = 1;
        c.O = s + "1"; s = c.O + "o";
        await H.Inline(); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            a += c.Arr.Length * 41;
            if ((a & 3) != 1)
            {
                throw new E2(a + 1);
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((b & 3) == 2)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            c.O = s + "4"; s = c.O + "o";
        }
        try
        {
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((b & 7) == 2)
                    {
                        H.Hit(st); return new Pair<object> { A = (object)a, B = b };
                    }
                    H.Throw(a);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
                await H.Inline(); st = 1;
                if ((a & 3) != 3)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                a += c.Arr.Length * 35;
                a ^= H.Code(e3);
            }
            H.Move(); H.Moved(ref st);
            H.Throw(a);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<object> S1(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m1";
        c.O = s + "1"; s = c.O + "o";
        H.Move();
        try
        {
            a += c.Arr.Length * 41;
            if ((a & 3) != 1)
            {
                throw new E2(a + 1);
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((b & 3) == 2)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            c.O = s + "4"; s = c.O + "o";
        }
        try
        {
            try
            {
                try
                {
                    H.Move();
                    H.Move();
                    if ((b & 7) == 2)
                    {
                        return new Pair<object> { A = (object)a, B = b };
                    }
                    H.Throw(a);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    if ((a & 7) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    a ^= H.Code(e4);
                }
                H.Move();
                if ((a & 3) != 3)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                a += c.Arr.Length * 35;
                a ^= H.Code(e3);
            }
            H.Move();
            H.Throw(a);
        }
        catch (E1 e2)
        {
            a += e2.V;
            a ^= H.Code(e2);
        }
        H.Move();
        return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int[]> A2(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m2"; int st = 0;
        await H.Inline(); st = 1;
        await Task.Yield(); st = 1;
        for (int i1 = 0; i1 < 3; i1++)
        {
            if ((a & 1) == 1)
            {
                a /= a - a;
            }
        }
        if ((b & 7) == 5)
        {
            H.Hit(st); return new[] { a, b, s.Length };
        }
        c.O = s + "94"; s = c.O + "o";
        try
        {
            if ((a & 1) == 1)
            {
                throw new E2(a + 1);
            }
            c.X += a + 27;
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((b & 3) == 2)
            {
                throw;
            }
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int[] S2(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m2";
        for (int i1 = 0; i1 < 3; i1++)
        {
            if ((a & 1) == 1)
            {
                a /= a - a;
            }
        }
        if ((b & 7) == 5)
        {
            return new[] { a, b, s.Length };
        }
        c.O = s + "94"; s = c.O + "o";
        try
        {
            if ((a & 1) == 1)
            {
                throw new E2(a + 1);
            }
            c.X += a + 27;
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            if ((b & 3) == 2)
            {
                throw;
            }
            H.Move();
            a ^= H.Code(e2);
        }
        H.Move();
        return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A3<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m3"; int st = 0;
        await Task.Yield(); st = 1;
        if ((a & 3) == 0)
        {
            throw new E2(a + 1);
        }
        try
        {
            try
            {
                if ((b & 7) == 1)
                {
                    H.Hit(st); return x;
                }
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 3)
                    {
                        throw new E2(a + 1);
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 3) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    c.O = s + "77"; s = c.O + "o";
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    b ^= a + 34;
                    await H.Inline(); st = 1;
                }
            }
            catch (Exception e3) when (H.Filter(v, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                try
                {
                    if ((a & 3) == 0)
                    {
                        a /= a - a;
                    }
                }
                finally
                {
                    c.O = s + "1"; s = c.O + "o";
                }
                a ^= H.Code(e3);
            }
            try
            {
                try
                {
                    s = H.Mix(s, a + "73");
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                if ((a & 3) != 3)
                {
                    a += c.Null[1];
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    c.X += a + 74;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                }
                if ((a & 3) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                a ^= H.Code(e3);
            }
            H.Move(); H.Moved(ref st);
            throw new E1(b);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            if ((b & 7) == 4)
            {
                H.Hit(st); return x;
            }
            a += c.Arr.Length * 33;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        try
        {
            await Task.Yield(); st = 1;
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            c.O = s + "88"; s = c.O + "o";
            await H.Inline(); st = 1;
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            a += c.Arr.Length * 66;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S3<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m3";
        if ((a & 3) == 0)
        {
            throw new E2(a + 1);
        }
        try
        {
            try
            {
                if ((b & 7) == 1)
                {
                    return x;
                }
                H.Move();
                try
                {
                    H.Move();
                    H.Move();
                    if ((a & 3) != 3)
                    {
                        throw new E2(a + 1);
                    }
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((a & 3) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    c.O = s + "77"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                finally
                {
                    b ^= a + 34;
                }
            }
            catch (Exception e3) when (H.Filter(v, 2))
            {
                a += H.Code(e3);
                H.Move();
                try
                {
                    if ((a & 3) == 0)
                    {
                        a /= a - a;
                    }
                }
                finally
                {
                    c.O = s + "1"; s = c.O + "o";
                }
                a ^= H.Code(e3);
            }
            try
            {
                try
                {
                    s = H.Mix(s, a + "73");
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 3)
                {
                    a += c.Null[1];
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    H.Move();
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    c.X += a + 74;
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                }
                if ((a & 3) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                a ^= H.Code(e3);
            }
            H.Move();
            throw new E1(b);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            if ((b & 7) == 4)
            {
                return x;
            }
            a += c.Arr.Length * 33;
            a ^= H.Code(e2);
        }
        H.Move();
        try
        {
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            a += e2.V;
            c.O = s + "88"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a += c.Arr.Length * 66;
            a ^= H.Code(e2);
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<string> A4(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m4"; int st = 0;
        await Task.Yield(); st = 1;
        await H.Inline(); st = 1;
        await Task.Yield(); st = 1;
        try
        {
            if ((a & 1) == 1)
            {
                a /= a - a;
            }
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 79;
                }
                H.Move(); H.Moved(ref st);
            }
            finally
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            a += c.Arr.Length * 17;
            try
            {
                H.Move(); H.Moved(ref st);
                for (int i3 = 0; i3 < 2; i3++)
                {
                    H.Move(); H.Moved(ref st);
                }
                throw new E1(b);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                a = H.CatchInside(a + 2);
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
            }
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string S4(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m4";
        try
        {
            if ((a & 1) == 1)
            {
                a /= a - a;
            }
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
                    H.Move();
                    a += c.Arr.Length * 79;
                }
                H.Move();
            }
            finally
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a += c.Arr.Length * 17;
            try
            {
                H.Move();
                for (int i3 = 0; i3 < 2; i3++)
                {
                    H.Move();
                }
                throw new E1(b);
            }
            catch (E1 e3)
            {
                a += e3.V;
                a = H.CatchInside(a + 2);
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
            }
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<object>> A5(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m5"; int st = 0;
        await Task.Yield(); st = 1;
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                try
                {
                    if ((a & 3) == 0)
                    {
                        a += int.Parse("x");
                    }
                    H.Move(); H.Moved(ref st);
                    a += c.Null[1];
                }
                finally
                {
                    a = a * 31 + 61;
                }
            }
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            b ^= a + 85;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            c.O = s + "38"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<object> S5(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m5";
        H.Move();
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                try
                {
                    if ((a & 3) == 0)
                    {
                        a += int.Parse("x");
                    }
                    H.Move();
                    a += c.Null[1];
                }
                finally
                {
                    a = a * 31 + 61;
                }
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            b ^= a + 85;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            c.O = s + "38"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        H.Move();
        return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<byte> A6(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m6"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            H.Move(); H.Moved(ref st);
            throw new E2(a + 1);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            if ((a & 3) == 0)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        finally
        {
            c.X += a + 77;
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((a & 7) == 0)
                {
                    H.ThrowThrough(a);
                }
                H.Move(); H.Moved(ref st);
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                try
                {
                    b ^= a + 54;
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    c.X += a + 97;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 49;
                }
                s = H.Mix(s, a + "40");
            }
        }
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                try
                {
                    if ((a & 3) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, a + "49");
                    if ((a & 1) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a = a * 31 + 5;
                    a ^= H.Code(e4);
                }
                try
                {
                    await H.Inline(); st = 1;
                    await H.Inline(); st = 1;
                    await Task.Yield(); st = 1;
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 0)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                if ((b & 3) == 2)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            b ^= a + 32;
        }
        try
        {
            await Task.Yield(); st = 1;
            try
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 3) != 1)
                {
                    a /= a - a;
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 1)
                {
                    H.Throw(a);
                }
                a ^= H.Code(e3);
            }
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 1) == 1)
                {
                    a += int.Parse("x");
                }
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                a = H.CatchInside(a + 98);
                a ^= H.Code(e3);
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                s = H.Mix(s, a + "89");
                if ((b & 7) == 0)
                {
                    H.Hit(st); return (byte)a;
                }
                if ((a & 3) != 2)
                {
                    H.ThrowThrough(a);
                }
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 7) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                if ((a & 3) == 1)
                {
                    a /= a - a;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 7) == 0)
                {
                    a /= a - a;
                }
                if ((a & 3) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                a = a * 31 + 11;
                try
                {
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 3)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                H.Move(); H.Moved(ref st);
                if ((a & 3) != 3)
                {
                    a /= a - a;
                }
            }
            finally
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    b ^= a + 26;
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    c.O = s + "92"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 1) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    a = H.CatchInside(a + 86);
                    H.Move(); H.Moved(ref st);
                }
            }
            for (int i7 = 0; i7 < 2; i7++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.X += a + 78;
                    H.Move(); H.Moved(ref st);
                }
                await H.Inline(); st = 1;
            }
            H.Move(); H.Moved(ref st);
        }
        H.Hit(st); return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static byte S6(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m6";
        try
        {
            H.Move();
            throw new E2(a + 1);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            H.Move();
            if ((a & 3) == 0)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        finally
        {
            c.X += a + 77;
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((a & 7) == 0)
                {
                    H.ThrowThrough(a);
                }
                H.Move();
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                try
                {
                    b ^= a + 54;
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    c.X += a + 97;
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    a = a * 31 + 49;
                }
                s = H.Mix(s, a + "40");
            }
        }
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                try
                {
                    if ((a & 3) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move();
                    H.Move();
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    s = H.Mix(s, a + "49");
                    if ((a & 1) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a = a * 31 + 5;
                    a ^= H.Code(e4);
                }
                try
                {
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 0)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                if ((b & 3) == 2)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                H.Move();
                a ^= H.Code(e3);
            }
            b ^= a + 32;
        }
        try
        {
            try
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    H.Move();
                }
                if ((a & 3) != 1)
                {
                    a /= a - a;
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 1) == 1)
                {
                    H.Throw(a);
                }
                a ^= H.Code(e3);
            }
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    H.Move();
                }
                if ((a & 1) == 1)
                {
                    a += int.Parse("x");
                }
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a = H.CatchInside(a + 98);
                a ^= H.Code(e3);
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                s = H.Mix(s, a + "89");
                if ((b & 7) == 0)
                {
                    return (byte)a;
                }
                if ((a & 3) != 2)
                {
                    H.ThrowThrough(a);
                }
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                if ((a & 7) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                if ((a & 3) == 1)
                {
                    a /= a - a;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 7) == 0)
                {
                    a /= a - a;
                }
                if ((a & 3) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            H.Move();
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                a = a * 31 + 11;
                try
                {
                    H.Move();
                    if ((a & 3) != 3)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                H.Move();
                if ((a & 3) != 3)
                {
                    a /= a - a;
                }
            }
            finally
            {
                for (int i6 = 0; i6 < 3; i6++)
                {
                }
                try
                {
                    H.Move();
                    b ^= a + 26;
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    c.O = s + "92"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 1) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    a = H.CatchInside(a + 86);
                    H.Move();
                }
            }
            for (int i7 = 0; i7 < 2; i7++)
            {
                try
                {
                    H.Move();
                    if ((a & 3) != 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.X += a + 78;
                    H.Move();
                }
            }
            H.Move();
        }
        return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Bytes> A7(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m7"; int st = 0;
        try
        {
            try
            {
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a += c.Arr.Length * 93;
                    if ((a & 7) == 1)
                    {
                        H.Throw(a);
                    }
                    throw new E1(b);
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    b ^= a + 52;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        a /= a - a;
                    }
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 1) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                }
                a = H.CatchInside(a + 41);
                if ((a & 1) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                throw new E1(b);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 7) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                a = H.CatchInside(a + 84);
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    await Task.Yield(); st = 1;
                    await H.Inline(); st = 1;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    throw new E2(a + 1);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a = a * 31 + 11;
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "31");
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
            }
            c.X += a + 47;
            try
            {
                if ((b & 7) == 1)
                {
                    H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                }
                if ((b & 7) == 4)
                {
                    H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                }
                s = H.Mix(s, a + "14");
                if ((a & 3) != 1)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                }
            }
            H.Throw(a);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            await Task.Yield(); st = 1;
            await H.Inline(); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move(); H.Moved(ref st);
        }
        s = H.Mix(s, a + "8");
        if ((a & 7) == 1)
        {
            H.ThrowThrough(a);
        }
        try
        {
            try
            {
                if ((a & 7) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                await Task.Yield(); st = 1;
                a = H.CatchInside(a + 18);
                if ((a & 3) != 3)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                try
                {
                    await Task.Yield(); st = 1;
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    a += int.Parse("x");
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            if ((b & 7) == 0)
            {
                H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
            }
            try
            {
                a = H.CatchInside(a + 97);
                await H.Inline(); st = 1;
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                }
                if ((a & 3) != 1)
                {
                    throw new E1(b);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                if ((a & 3) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            H.ThrowThrough(a);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 3) == 1)
            {
                throw new E1(b);
            }
            try
            {
                H.Move(); H.Moved(ref st);
                throw new E2(a + 1);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 7) == 1)
                {
                    a += int.Parse("x");
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                c.X += a + 34;
                a ^= H.Code(e3);
            }
            c.X += a + 53;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Bytes S7(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m7";
        try
        {
            try
            {
                try
                {
                    a += c.Arr.Length * 93;
                    if ((a & 7) == 1)
                    {
                        H.Throw(a);
                    }
                    throw new E1(b);
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    b ^= a + 52;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        a /= a - a;
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 1) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                }
                a = H.CatchInside(a + 41);
                if ((a & 1) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                throw new E1(b);
            }
            catch (E1 e3)
            {
                a += e3.V;
                if ((a & 7) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a = H.CatchInside(a + 84);
                H.Move();
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    throw new E2(a + 1);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    a = a * 31 + 11;
                    H.Move();
                    s = H.Mix(s, a + "31");
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
            }
            c.X += a + 47;
            try
            {
                if ((b & 7) == 1)
                {
                    return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                }
                if ((b & 7) == 4)
                {
                    return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                }
                s = H.Mix(s, a + "14");
                if ((a & 3) != 1)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            finally
            {
                H.Move();
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
                    H.Move();
                }
            }
            H.Throw(a);
        }
        catch (E1 e2)
        {
            a += e2.V;
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move();
        }
        s = H.Mix(s, a + "8");
        if ((a & 7) == 1)
        {
            H.ThrowThrough(a);
        }
        try
        {
            try
            {
                if ((a & 7) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                a = H.CatchInside(a + 18);
                if ((a & 3) != 3)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                H.Move();
                try
                {
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    a += int.Parse("x");
                }
                H.Move();
                a ^= H.Code(e3);
            }
            if ((b & 7) == 0)
            {
                return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
            }
            try
            {
                a = H.CatchInside(a + 97);
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move();
                }
                if ((a & 3) != 1)
                {
                    throw new E1(b);
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 3) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                a ^= H.Code(e3);
            }
            H.ThrowThrough(a);
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((a & 3) == 1)
            {
                throw new E1(b);
            }
            try
            {
                H.Move();
                throw new E2(a + 1);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                if ((a & 7) == 1)
                {
                    a += int.Parse("x");
                }
                H.Move();
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                c.X += a + 34;
                a ^= H.Code(e3);
            }
            c.X += a + 53;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        H.Move();
        return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A8<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m8"; int st = 0;
        try
        {
            try
            {
                H.Move(); H.Moved(ref st);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a += c.Arr.Length * 31;
                try
                {
                    if ((b & 7) == 5)
                    {
                        H.Hit(st); return x;
                    }
                    H.ThrowThrough(a);
                }
                finally
                {
                    a = H.CatchInside(a + 2);
                }
                a ^= H.Code(e3);
            }
            if ((a & 3) != 1)
            {
                H.ThrowThrough(a);
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((a & 3) == 0)
                {
                    H.ThrowThrough(a);
                }
                a += c.Arr.Length * 61;
                a = H.CatchInside(a + 30);
            }
            for (int i2 = 0; i2 < 2; i2++)
            {
                H.Move(); H.Moved(ref st);
                try
                {
                    if ((a & 7) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    if ((a & 3) != 3)
                    {
                        H.ThrowThrough(a);
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 7) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
            }
            a ^= H.Code(e2);
        }
        finally
        {
            b ^= a + 32;
            await Task.Yield(); st = 1;
        }
        try
        {
            if ((a & 7) == 1)
            {
                a += c.Null[1];
            }
            if ((a & 7) == 1)
            {
                s = (string)(object)c;
            }
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 3)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.X += a + 68;
                    await H.Inline(); st = 1;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                }
                a += c.Arr.Length * 79;
                if ((a & 7) == 1)
                {
                    a += int.Parse("x");
                }
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 1) == 0)
            {
                H.ThrowThrough(a);
            }
            if ((a & 1) == 0)
            {
                s = (string)(object)c;
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(v, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            if ((b & 3) == 1)
            {
                throw;
            }
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        try
        {
            H.Move(); H.Moved(ref st);
            if ((a & 3) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            c.O = s + "70"; s = c.O + "o";
            if ((a & 3) != 2)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 3) == 0)
            {
                a += int.Parse("x");
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            c.O = s + "5"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S8<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m8";
        try
        {
            try
            {
                H.Move();
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                H.Move();
                a += c.Arr.Length * 31;
                try
                {
                    if ((b & 7) == 5)
                    {
                        return x;
                    }
                    H.ThrowThrough(a);
                }
                finally
                {
                    a = H.CatchInside(a + 2);
                }
                a ^= H.Code(e3);
            }
            if ((a & 3) != 1)
            {
                H.ThrowThrough(a);
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((a & 3) == 0)
                {
                    H.ThrowThrough(a);
                }
                a += c.Arr.Length * 61;
                a = H.CatchInside(a + 30);
            }
            for (int i2 = 0; i2 < 2; i2++)
            {
                H.Move();
                try
                {
                    if ((a & 7) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    if ((a & 3) != 3)
                    {
                        H.ThrowThrough(a);
                    }
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 7) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            a ^= H.Code(e2);
        }
        finally
        {
            b ^= a + 32;
        }
        try
        {
            if ((a & 7) == 1)
            {
                a += c.Null[1];
            }
            if ((a & 7) == 1)
            {
                s = (string)(object)c;
            }
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    H.Move();
                    if ((a & 3) != 3)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.X += a + 68;
                }
                a += c.Arr.Length * 79;
                if ((a & 7) == 1)
                {
                    a += int.Parse("x");
                }
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((a & 1) == 0)
            {
                H.ThrowThrough(a);
            }
            if ((a & 1) == 0)
            {
                s = (string)(object)c;
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(v, 2))
        {
            a += H.Code(e2);
            if ((b & 3) == 1)
            {
                throw;
            }
            H.Move();
            a ^= H.Code(e2);
        }
        try
        {
            H.Move();
            if ((a & 3) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            c.O = s + "70"; s = c.O + "o";
            if ((a & 3) != 2)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((a & 3) == 0)
            {
                a += int.Parse("x");
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            c.O = s + "5"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Big> A9(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m9"; int st = 0;
        await Task.Yield(); st = 1;
        if ((a & 7) == 1)
        {
            H.ThrowThrough(a);
        }
        H.Move(); H.Moved(ref st);
        await Task.Yield(); st = 1;
        await Task.Yield(); st = 1;
        try
        {
            a = H.CatchInside(a + 22);
            try
            {
                H.Move(); H.Moved(ref st);
                if ((a & 1) == 1)
                {
                    throw new E1(b);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 61;
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                for (int i1 = 0; i1 < 2; i1++)
                {
                    if ((a & 1) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                a ^= H.Code(e3);
            }
            c.O = null; s = c.O.ToString();
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 7) == 0)
            {
                throw new E2(a + 1);
            }
            try
            {
                await Task.Yield(); st = 1;
                if ((a & 3) == 1)
                {
                    H.ThrowThrough(a);
                }
                a += c.Arr[(b & 7) + 3];
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                await Task.Yield(); st = 1;
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, a + "70");
            if ((b & 3) == 2)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S9(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m9";
        if ((a & 7) == 1)
        {
            H.ThrowThrough(a);
        }
        H.Move();
        try
        {
            a = H.CatchInside(a + 22);
            try
            {
                H.Move();
                if ((a & 1) == 1)
                {
                    throw new E1(b);
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    a += c.Arr.Length * 61;
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                for (int i1 = 0; i1 < 2; i1++)
                {
                    if ((a & 1) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                a ^= H.Code(e3);
            }
            c.O = null; s = c.O.ToString();
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            if ((a & 7) == 0)
            {
                throw new E2(a + 1);
            }
            try
            {
                if ((a & 3) == 1)
                {
                    H.ThrowThrough(a);
                }
                a += c.Arr[(b & 7) + 3];
            }
            finally
            {
                H.Move();
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move();
                    H.Move();
                }
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            s = H.Mix(s, a + "70");
            if ((b & 3) == 2)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        finally
        {
        }
        H.Move();
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<object> A10(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m10"; int st = 0;
        await Task.Yield(); st = 1;
        s = H.Mix(s, a + "43");
        try
        {
            c.X += a + 46;
            for (int i1 = 0; i1 < 2; i1++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    b ^= a + 75;
                    a ^= H.Code(e4);
                }
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                    if ((a & 3) != 0)
                    {
                        H.Throw(a);
                    }
                }
                finally
                {
                    a = H.CatchInside(a + 5);
                }
            }
            if ((a & 3) != 0)
            {
                H.ThrowThrough(a);
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            if ((a & 3) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 7) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            H.Move(); H.Moved(ref st);
            a = a * 31 + 13;
            a ^= H.Code(e2);
        }
        if ((a & 7) == 1)
        {
            H.ThrowDeep(b, 3);
        }
        await Task.Yield(); st = 1;
        try
        {
            H.Move(); H.Moved(ref st);
            for (int i3 = 0; i3 < 3; i3++)
            {
                if ((a & 7) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                if ((b & 7) == 7)
                {
                    H.Hit(st); return (a & 1) == 0 ? (object)s : a;
                }
                if ((a & 1) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            try
            {
                if ((a & 3) == 1)
                {
                    a /= a - a;
                }
                await Task.Yield(); st = 1;
                a += c.Arr[(b & 7) + 3];
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Arr[(b & 7) + 3];
                }
                finally
                {
                    await Task.Yield(); st = 1;
                }
                await Task.Yield(); st = 1;
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                a = a * 31 + 85;
                H.Move(); H.Moved(ref st);
                if ((a & 1) == 1)
                {
                    s = (string)(object)c;
                }
                a ^= H.Code(e3);
            }
            if ((a & 3) != 1)
            {
                H.ThrowThrough(a);
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            if ((a & 3) == 0)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static object S10(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m10";
        s = H.Mix(s, a + "43");
        try
        {
            c.X += a + 46;
            for (int i1 = 0; i1 < 2; i1++)
            {
                try
                {
                    H.Move();
                    H.Move();
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    b ^= a + 75;
                    a ^= H.Code(e4);
                }
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                try
                {
                    H.Move();
                    if ((a & 3) != 0)
                    {
                        H.Throw(a);
                    }
                }
                finally
                {
                    a = H.CatchInside(a + 5);
                }
            }
            if ((a & 3) != 0)
            {
                H.ThrowThrough(a);
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((a & 3) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((a & 7) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            H.Move();
            a = a * 31 + 13;
            a ^= H.Code(e2);
        }
        if ((a & 7) == 1)
        {
            H.ThrowDeep(b, 3);
        }
        try
        {
            H.Move();
            for (int i3 = 0; i3 < 3; i3++)
            {
                if ((a & 7) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                if ((b & 7) == 7)
                {
                    return (a & 1) == 0 ? (object)s : a;
                }
                if ((a & 1) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            try
            {
                if ((a & 3) == 1)
                {
                    a /= a - a;
                }
                a += c.Arr[(b & 7) + 3];
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                try
                {
                    H.Move();
                    a += c.Arr[(b & 7) + 3];
                }
                finally
                {
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a = a * 31 + 85;
                H.Move();
                if ((a & 1) == 1)
                {
                    s = (string)(object)c;
                }
                a ^= H.Code(e3);
            }
            if ((a & 3) != 1)
            {
                H.ThrowThrough(a);
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            if ((a & 3) == 0)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<T> A11<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m11"; int st = 0;
        await Task.Yield(); st = 1;
        for (int i1 = 0; i1 < 3; i1++)
        {
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        c.O = s + "87"; s = c.O + "o";
        try
        {
            H.Move(); H.Moved(ref st);
            b ^= a + 3;
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            c.O = s + "37"; s = c.O + "o";
            try
            {
                await Task.Yield(); st = 1;
                try
                {
                    if ((a & 1) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    if ((a & 3) != 2)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                H.Move(); H.Moved(ref st);
                H.Throw(a);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                b ^= a + 60;
                await H.Inline(); st = 1;
                if ((a & 7) == 1)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 56;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    if ((a & 3) == 0)
                    {
                        a += c.Null[1];
                    }
                    a += c.Null[1];
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
            }
            if ((a & 1) == 0)
            {
                a /= a - a;
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S11<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m11";
        for (int i1 = 0; i1 < 3; i1++)
        {
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        c.O = s + "87"; s = c.O + "o";
        try
        {
            H.Move();
            b ^= a + 3;
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            c.O = s + "37"; s = c.O + "o";
            try
            {
                try
                {
                    if ((a & 1) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    if ((a & 3) != 2)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                H.Move();
                H.Throw(a);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                b ^= a + 60;
                if ((a & 7) == 1)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move();
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a += c.Arr.Length * 56;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                try
                {
                    if ((a & 3) == 0)
                    {
                        a += c.Null[1];
                    }
                    a += c.Null[1];
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            if ((a & 1) == 0)
            {
                a /= a - a;
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<decimal> A24(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m24"; int st = 0;
        await H.Inline(); st = 1;
        if ((b & 7) == 0)
        {
            H.Hit(st); return a * 1.5m;
        }
        if ((a & 3) == 0)
        {
            a /= a - a;
        }
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((a & 3) == 0)
                {
                    H.ThrowThrough(a);
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                if ((b & 7) == 0)
                {
                    H.Hit(st); return a * 1.5m;
                }
            }
            {
                var c2 = new Ctx { X = c.X }; var t = Q.A21(c2, c.X + b).AsTask(); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
            s = (string)(object)c;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, H.Show(await P.A11(c, a ^ b, s).ConfigureAwait(false))); st = 1;
            for (int i2 = 0; i2 < 2; i2++)
            {
                if ((a & 7) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                a = H.CatchInside(a + 60);
            }
            if ((b & 3) == 2)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a * 1.5m;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static decimal S24(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m24";
        if ((b & 7) == 0)
        {
            return a * 1.5m;
        }
        if ((a & 3) == 0)
        {
            a /= a - a;
        }
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((a & 3) == 0)
                {
                    H.ThrowThrough(a);
                }
                if ((b & 7) == 0)
                {
                    return a * 1.5m;
                }
            }
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Q.S21(c2, c.X + b))); c.X ^= c2.X;
            }
            s = (string)(object)c;
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            s = H.Mix(s, H.Show(P.S11(c, a ^ b, s)));
            for (int i2 = 0; i2 < 2; i2++)
            {
                if ((a & 7) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                a = H.CatchInside(a + 60);
            }
            if ((b & 3) == 2)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return a * 1.5m;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<string>> A25(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m25"; int st = 0;
        try
        {
            try
            {
                c.X += a + 73;
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((b & 7) == 1)
                    {
                        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    if ((a & 3) != 2)
                    {
                        throw new E2(a + 1);
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
            }
            finally
            {
                H.Move(); H.Moved(ref st);
            }
            b ^= a + 30;
            throw new E1(b);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            try
            {
                a += c.Arr.Length * 49;
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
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
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                s = H.Mix(s, a + "70");
                await H.Inline(); st = 1;
                H.Move(); H.Moved(ref st);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            await Task.Yield(); st = 1;
            s = H.Mix(s, H.Show(await Q.A23(c, a))); st = 1;
            try
            {
                c.X += a + 86;
                a = a * 31 + 47;
                if ((a & 3) != 2)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    if ((a & 3) == 1)
                    {
                        s = (string)(object)c;
                    }
                    H.Move(); H.Moved(ref st);
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 35;
                }
                a = a * 31 + 54;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
        }
        s = H.Mix(s, a + "46");
        try
        {
            await H.Inline(); st = 1;
            s = H.Mix(s, H.Show(await P.A4(c, a))); st = 1;
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 1) == 0)
            {
                s = (string)(object)c;
            }
            if ((b & 7) == 5)
            {
                H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
            }
            a ^= H.Code(e2);
        }
        a = a * 31 + 50;
        try
        {
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                for (int i2 = 0; i2 < 3; i2++)
                {
                    if ((a & 3) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move(); H.Moved(ref st);
                }
                await H.Inline(); st = 1;
                H.ThrowThrough(a);
            }
            finally
            {
                if ((a & 1) == 1)
                {
                    a /= a - a;
                }
            }
            throw new E1(b);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                a += c.Arr.Length * 82;
                try
                {
                    if ((a & 1) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    c.O = null; s = c.O.ToString();
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    await H.Inline(); st = 1;
                    a = H.CatchInside(a + 73);
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 3) == 0)
                {
                    H.ThrowThrough(a);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 44;
                    await H.Inline(); st = 1;
                    if ((a & 3) != 1)
                    {
                        H.ThrowThrough(a);
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 1)
                    {
                        a /= a - a;
                    }
                    if ((a & 1) == 0)
                    {
                        a += int.Parse("x");
                    }
                    H.Move(); H.Moved(ref st);
                }
            }
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 7) == 5)
                    {
                        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                for (int i3 = 0; i3 < 2; i3++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                c.O = s + "53"; s = c.O + "o";
                H.Throw(a);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                if ((b & 7) == 4)
                {
                    H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
                }
                a += c.Arr.Length * 6;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                c.O = s + "51"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            if ((a & 3) == 0)
            {
                s = (string)(object)c;
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<string> S25(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m25";
        try
        {
            try
            {
                c.X += a + 73;
                try
                {
                    H.Move();
                    if ((b & 7) == 1)
                    {
                        return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    if ((a & 3) != 2)
                    {
                        throw new E2(a + 1);
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
            }
            finally
            {
                H.Move();
            }
            b ^= a + 30;
            throw new E1(b);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            try
            {
                a += c.Arr.Length * 49;
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                H.Move();
                try
                {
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
                }
                a ^= H.Code(e3);
            }
            finally
            {
                s = H.Mix(s, a + "70");
                H.Move();
            }
            a ^= H.Code(e2);
        }
        finally
        {
            s = H.Mix(s, H.Show(Q.S23(c, a)));
            try
            {
                c.X += a + 86;
                a = a * 31 + 47;
                if ((a & 3) != 2)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    if ((a & 3) == 1)
                    {
                        s = (string)(object)c;
                    }
                    H.Move();
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                    a += c.Arr.Length * 35;
                }
                a = a * 31 + 54;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                H.Move();
                H.Move();
                a ^= H.Code(e3);
            }
        }
        s = H.Mix(s, a + "46");
        try
        {
            s = H.Mix(s, H.Show(P.S4(c, a)));
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((a & 1) == 0)
            {
                s = (string)(object)c;
            }
            if ((b & 7) == 5)
            {
                return new Pair<string> { A = H.Mix(s, "p"), B = b };
            }
            a ^= H.Code(e2);
        }
        a = a * 31 + 50;
        try
        {
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            try
            {
                for (int i2 = 0; i2 < 3; i2++)
                {
                    if ((a & 3) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move();
                }
                H.ThrowThrough(a);
            }
            finally
            {
                if ((a & 1) == 1)
                {
                    a /= a - a;
                }
            }
            throw new E1(b);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                a += c.Arr.Length * 82;
                try
                {
                    if ((a & 1) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move();
                    H.Move();
                    c.O = null; s = c.O.ToString();
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    a = H.CatchInside(a + 73);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                if ((a & 3) == 0)
                {
                    H.ThrowThrough(a);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move();
                    a = a * 31 + 44;
                    if ((a & 3) != 1)
                    {
                        H.ThrowThrough(a);
                    }
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 1)
                    {
                        a /= a - a;
                    }
                    if ((a & 1) == 0)
                    {
                        a += int.Parse("x");
                    }
                    H.Move();
                }
            }
            try
            {
                try
                {
                    H.Move();
                    if ((a & 3) != 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    if ((b & 7) == 5)
                    {
                        return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                for (int i3 = 0; i3 < 2; i3++)
                {
                    H.Move();
                    H.Move();
                    H.Move();
                }
                c.O = s + "53"; s = c.O + "o";
                H.Throw(a);
            }
            catch (E1 e3)
            {
                a += e3.V;
                if ((b & 7) == 4)
                {
                    return new Pair<string> { A = H.Mix(s, "p"), B = b };
                }
                a += c.Arr.Length * 6;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                c.O = s + "51"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            if ((a & 3) == 0)
            {
                s = (string)(object)c;
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<long> A26(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m26"; int st = 0;
        await Task.Yield(); st = 1;
        c.O = s + "87"; s = c.O + "o";
        s = H.Mix(s, H.Show(await Q.A12(c, a))); st = 1;
        try
        {
            if ((b & 7) == 0)
            {
                H.Hit(st); return ((long)a << 33) ^ b;
            }
            s = H.Mix(s, H.Show(await Q.A19(c, a ^ b))); st = 1;
            if ((a & 3) != 3)
            {
                a += c.Null[1];
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            if ((b & 7) == 3)
            {
                H.Hit(st); return ((long)a << 33) ^ b;
            }
            if ((a & 3) == 1)
            {
                a += c.Null[1];
            }
            if ((b & 7) == 4)
            {
                H.Hit(st); return ((long)a << 33) ^ b;
            }
            a ^= H.Code(e2);
        }
        H.Hit(st); return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long S26(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m26";
        c.O = s + "87"; s = c.O + "o";
        s = H.Mix(s, H.Show(Q.S12(c, a)));
        try
        {
            if ((b & 7) == 0)
            {
                return ((long)a << 33) ^ b;
            }
            s = H.Mix(s, H.Show(Q.S19(c, a ^ b)));
            if ((a & 3) != 3)
            {
                a += c.Null[1];
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            if ((b & 7) == 3)
            {
                return ((long)a << 33) ^ b;
            }
            if ((a & 3) == 1)
            {
                a += c.Null[1];
            }
            if ((b & 7) == 4)
            {
                return ((long)a << 33) ^ b;
            }
            a ^= H.Code(e2);
        }
        return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Pair<string>> A27(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m27"; int st = 0;
        await H.Inline(); st = 1;
        if ((a & 1) == 0)
        {
            throw new E1(b);
        }
        await Task.Yield(); st = 1;
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((a & 1) == 0)
            {
                s = (string)(object)c;
            }
        }
        await Task.Yield(); st = 1;
        try
        {
            await Task.Yield(); st = 1;
            for (int i2 = 0; i2 < 2; i2++)
            {
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
            }
            await Task.Yield(); st = 1;
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    await Task.Yield(); st = 1;
                    c.O = s + "20"; s = c.O + "o";
                    if ((a & 3) != 3)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    await Task.Yield(); st = 1;
                }
            }
            if ((b & 7) == 5)
            {
                H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            {
                var c2 = new Ctx { X = c.X }; var t = P.A5(c2, a); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
            b ^= a + 97;
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                s = H.Mix(s, a + "36");
                try
                {
                    s = H.Mix(s, a + "84");
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    {
                        var c2 = new Ctx { X = c.X }; var t = Q.A15(c2, a ^ b); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    c.X += a + 31;
                    a ^= H.Code(e4);
                }
                finally
                {
                    b ^= a + 78;
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                    H.Move(); H.Moved(ref st);
                }
                for (int i4 = 0; i4 < 3; i4++)
                {
                    await H.Inline(); st = 1;
                }
                s = (string)(object)c;
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 3) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a += c.Null[1];
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    b ^= a + 54;
                    a ^= H.Code(e4);
                }
            }
            for (int i5 = 0; i5 < 3; i5++)
            {
                try
                {
                    await Task.Yield(); st = 1;
                    await H.Inline(); st = 1;
                    a += int.Parse("x");
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    c.X += a + 20;
                    H.Move(); H.Moved(ref st);
                    c.X += a + 62;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        a += c.Null[1];
                    }
                    if ((a & 1) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                await Task.Yield(); st = 1;
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<string> S27(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m27";
        if ((a & 1) == 0)
        {
            throw new E1(b);
        }
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((a & 1) == 0)
            {
                s = (string)(object)c;
            }
        }
        try
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                H.Move();
                H.Move();
                try
                {
                    H.Move();
                    H.Move();
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    c.O = s + "20"; s = c.O + "o";
                    if ((a & 3) != 3)
                    {
                        s = (string)(object)c;
                    }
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
                }
            }
            if ((b & 7) == 5)
            {
                return new Pair<string> { A = H.Mix(s, "p"), B = b };
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(P.S5(c2, a))); c.X ^= c2.X;
            }
            b ^= a + 97;
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                s = H.Mix(s, a + "36");
                try
                {
                    s = H.Mix(s, a + "84");
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Q.S15(c2, a ^ b))); c.X ^= c2.X;
                    }
                    c.X += a + 31;
                    a ^= H.Code(e4);
                }
                finally
                {
                    b ^= a + 78;
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                    H.Move();
                }
                for (int i4 = 0; i4 < 3; i4++)
                {
                }
                s = (string)(object)c;
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 3) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move();
                    H.Move();
                    H.Move();
                    a += c.Null[1];
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    b ^= a + 54;
                    a ^= H.Code(e4);
                }
            }
            for (int i5 = 0; i5 < 3; i5++)
            {
                try
                {
                    a += int.Parse("x");
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    c.X += a + 20;
                    H.Move();
                    c.X += a + 62;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        a += c.Null[1];
                    }
                    if ((a & 1) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
        }
        H.Move();
        return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int> A28(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m28"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        a = H.CatchInside(a + 48);
        if ((b & 7) == 1)
        {
            H.Hit(st); return a ^ b;
        }
        try
        {
            if ((b & 7) == 6)
            {
                H.Hit(st); return a ^ b;
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                await H.Inline(); st = 1;
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                a += c.Arr.Length * 72;
                try
                {
                    if ((a & 1) == 0)
                    {
                        a += int.Parse("x");
                    }
                    throw new E2(a + 1);
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    b ^= a + 74;
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    await Task.Yield(); st = 1;
                    await Task.Yield(); st = 1;
                }
                a ^= H.Code(e3);
            }
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Arr[(b & 7) + 3];
                }
                finally
                {
                    await H.Inline(); st = 1;
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a = a * 31 + 39;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                s = H.Mix(s, H.Show(await Q.A18(c, b + 3, (s, a)))); st = 1;
                b ^= a + 99;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S28(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m28";
        a = H.CatchInside(a + 48);
        if ((b & 7) == 1)
        {
            return a ^ b;
        }
        try
        {
            if ((b & 7) == 6)
            {
                return a ^ b;
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a += c.Arr.Length * 72;
                try
                {
                    if ((a & 1) == 0)
                    {
                        a += int.Parse("x");
                    }
                    throw new E2(a + 1);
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
                    b ^= a + 74;
                    a ^= H.Code(e4);
                }
                finally
                {
                }
                a ^= H.Code(e3);
            }
            try
            {
                try
                {
                    H.Move();
                    a += c.Arr[(b & 7) + 3];
                }
                finally
                {
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                a = a * 31 + 39;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                s = H.Mix(s, H.Show(Q.S18(c, b + 3, (s, a))));
                b ^= a + 99;
                H.Move();
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int> A29(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m29"; int st = 0;
        try
        {
            s = H.Mix(s, H.Show(await Q.A17(c, a ^ b))); st = 1;
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            s = H.Mix(s, H.Show(await P.A8(c, (a & 255) + v, (s, a)))); st = 1;
            a ^= H.Code(e2);
        }
        a += c.Arr.Length * 58;
        try
        {
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            if ((b & 7) == 6)
            {
                H.Hit(st); return a ^ b;
            }
            a += int.Parse("x");
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S29(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m29";
        try
        {
            s = H.Mix(s, H.Show(Q.S17(c, a ^ b)));
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            a += e2.V;
            s = H.Mix(s, H.Show(P.S8(c, (a & 255) + v, (s, a))));
            a ^= H.Code(e2);
        }
        a += c.Arr.Length * 58;
        try
        {
            H.Move();
            H.Move();
            if ((b & 7) == 6)
            {
                return a ^ b;
            }
            a += int.Parse("x");
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a ^= H.Code(e2);
        }
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<object> A30(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m30"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            try
            {
                if ((a & 3) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                try
                {
                    await Task.Yield(); st = 1;
                    s = H.Mix(s, a + "44");
                    a += c.Arr.Length * 71;
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    a = a * 31 + 45;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                try
                {
                    c.X += a + 55;
                    await Task.Yield(); st = 1;
                    if ((b & 7) == 4)
                    {
                        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
                    }
                    if ((a & 3) != 2)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 3)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            finally
            {
                c.O = s + "65"; s = c.O + "o";
            }
            if ((a & 1) == 1)
            {
                H.Throw(a);
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 3) == 0)
            {
                a += int.Parse("x");
            }
            H.Move(); H.Moved(ref st);
            a += c.Arr.Length * 46;
            a ^= H.Code(e2);
        }
        for (int i1 = 0; i1 < 2; i1++)
        {
            H.Move(); H.Moved(ref st);
            if ((b & 7) == 3)
            {
                H.Hit(st); return (a & 1) == 0 ? (object)s : a;
            }
            H.Move(); H.Moved(ref st);
        }
        try
        {
            s = H.Mix(s, H.Show(await P.A11(c, a ^ b, s))); st = 1;
            a += c.Arr[(b & 7) + 3];
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            b ^= a + 0;
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static object S30(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m30";
        try
        {
            try
            {
                if ((a & 3) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                try
                {
                    s = H.Mix(s, a + "44");
                    a += c.Arr.Length * 71;
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a = a * 31 + 45;
                    H.Move();
                    a ^= H.Code(e4);
                }
                try
                {
                    c.X += a + 55;
                    if ((b & 7) == 4)
                    {
                        return (a & 1) == 0 ? (object)s : a;
                    }
                    if ((a & 3) != 2)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 3)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            finally
            {
                c.O = s + "65"; s = c.O + "o";
            }
            if ((a & 1) == 1)
            {
                H.Throw(a);
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((a & 3) == 0)
            {
                a += int.Parse("x");
            }
            H.Move();
            a += c.Arr.Length * 46;
            a ^= H.Code(e2);
        }
        for (int i1 = 0; i1 < 2; i1++)
        {
            H.Move();
            if ((b & 7) == 3)
            {
                return (a & 1) == 0 ? (object)s : a;
            }
            H.Move();
        }
        try
        {
            s = H.Mix(s, H.Show(P.S11(c, a ^ b, s)));
            a += c.Arr[(b & 7) + 3];
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            b ^= a + 0;
            a ^= H.Code(e2);
        }
        return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A31<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m31"; int st = 0;
        await Task.Yield(); st = 1;
        await H.Inline(); st = 1;
        await Task.Yield(); st = 1;
        c.X += a + 45;
        {
            var c2 = new Ctx { X = c.X }; var t = P.A1(c2, a); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        try
        {
            c.O = s + "40"; s = c.O + "o";
            await H.Inline(); st = 1;
            if ((a & 3) != 3)
            {
                a /= a - a;
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            a = a * 31 + 26;
            a = a * 31 + 31;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move(); H.Moved(ref st);
            {
                var c2 = new Ctx { X = c.X }; var t = Q.A22(c2, a * 31 + 7).AsTask(); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S31<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m31";
        c.X += a + 45;
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(P.S1(c2, a))); c.X ^= c2.X;
        }
        try
        {
            c.O = s + "40"; s = c.O + "o";
            if ((a & 3) != 3)
            {
                a /= a - a;
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            a = a * 31 + 26;
            a = a * 31 + 31;
            H.Move();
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
            H.Move();
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Q.S22(c2, a * 31 + 7))); c.X ^= c2.X;
            }
        }
        H.Move();
        return x;
    }
}
