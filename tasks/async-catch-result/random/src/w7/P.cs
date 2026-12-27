using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading; using System.Threading.Tasks;
class Slot0 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A0(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S0(c, v)); }
class Slot1 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A1(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S1(c, v)); }
class Slot2 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A2(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S2(c, v)); }
class Slot3 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A3(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S3(c, v)); }
class Slot4 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A4(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S4(c, v)); }
class Slot5 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A5(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S5(c, v)); }
class Slot6 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A6(c, v, v)); public override string GoS(Ctx c, int v) => H.Show(P.S6(c, v, v)); }
class Slot7 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A7(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S7(c, v)); }
class Slot8 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A8(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S8(c, v)); }
class Slot9 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A9(c, v, "g" + v)); public override string GoS(Ctx c, int v) => H.Show(P.S9(c, v, "g" + v)); }
class Slot10 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A10(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S10(c, v)); }
class Slot11 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A11(c, v, "g" + v)); public override string GoS(Ctx c, int v) => H.Show(P.S11(c, v, "g" + v)); }
class Slot12 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A12(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S12(c, v)); }
class Slot13 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A13(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S13(c, v)); }
class Slot14 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A14(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S14(c, v)); }
class Slot15 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A15(c, v, "g" + v)); public override string GoS(Ctx c, int v) => H.Show(Q.S15(c, v, "g" + v)); }
class Slot16 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A16(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S16(c, v)); }
class Slot17 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A17(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S17(c, v)); }
class Slot18 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A18(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S18(c, v)); }
class Slot19 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A19(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S19(c, v)); }
class Slot20 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A20(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S20(c, v)); }
class Slot21 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A21(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S21(c, v)); }
class Slot22 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A22(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S22(c, v)); }
class Slot23 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A23(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S23(c, v)); }
class Slot24 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A24(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S24(c, v)); }
class Slot25 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A25(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S25(c, v)); }
class Slot26 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A26(c, v, v)); public override string GoS(Ctx c, int v) => H.Show(P.S26(c, v, v)); }
class Slot27 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A27(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S27(c, v)); }
class Slot28 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A28(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S28(c, v)); }
class Slot29 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A29(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S29(c, v)); }
class Slot30 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A30(c, v, ("g" + v, v))); public override string GoS(Ctx c, int v) => H.Show(P.S30(c, v, ("g" + v, v))); }
class Slot31 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A31(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S31(c, v)); }
class Slot32 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A32(c, v, "g" + v)); public override string GoS(Ctx c, int v) => H.Show(Q.S32(c, v, "g" + v)); }
class Slot33 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A33(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S33(c, v)); }
class Slot34 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A34(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S34(c, v)); }
class Slot35 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A35(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S35(c, v)); }
class Slot36 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A36(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S36(c, v)); }
class Slot37 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A37(c, v, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S37(c, v, v)); }
class Slot38 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A38(c, v, (object)("g" + v))); public override string GoS(Ctx c, int v) => H.Show(Q.S38(c, v, (object)("g" + v))); }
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
    public static async Task<bool> A0(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m0"; int st = 0;
        c.X += a + 70;
        await Task.Yield(); st = 1;
        try
        {
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    b ^= a + 19;
                }
                await Task.Yield(); st = 1;
                if ((a & 3) != 1)
                {
                    a /= a - a;
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 6))
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 1) == 0)
                {
                    a += int.Parse("x");
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Throw(a);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    a = a * 31 + 46;
                    if ((a & 1) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 3) == 1)
                {
                    a += int.Parse("x");
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a = a * 31 + 95;
                a ^= H.Code(e3);
            }
            await Task.Yield(); st = 1;
            H.ThrowThrough(a);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                if ((b & 7) == 4)
                {
                    H.Hit(st); return (a & 1) == 0;
                }
                if ((a & 3) != 2)
                {
                    a += c.Null[1];
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    s = (string)(object)c;
                }
                a ^= H.Code(e3);
            }
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool S0(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m0";
        c.X += a + 70;
        try
        {
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
                    H.Move();
                    b ^= a + 19;
                }
                if ((a & 3) != 1)
                {
                    a /= a - a;
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 6))
            {
                a += e3.V;
                if ((a & 1) == 0)
                {
                    a += int.Parse("x");
                }
                try
                {
                    H.Move();
                    H.Move();
                    H.Move();
                    H.Throw(a);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
                finally
                {
                    a = a * 31 + 46;
                    if ((a & 1) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move();
                }
                if ((a & 3) == 1)
                {
                    a += int.Parse("x");
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                a = a * 31 + 95;
                a ^= H.Code(e3);
            }
            H.ThrowThrough(a);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            a += H.Code(e2);
            try
            {
                if ((b & 7) == 4)
                {
                    return (a & 1) == 0;
                }
                if ((a & 3) != 2)
                {
                    a += c.Null[1];
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    s = (string)(object)c;
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<string> A1(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m1"; int st = 0;
        await H.Inline(); st = 1;
        await H.Inline(); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            try
            {
                a = a * 31 + 29;
                H.Move(); H.Moved(ref st);
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                c.X += a + 91;
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 1) == 1)
                {
                    a += int.Parse("x");
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                b ^= a + 3;
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    if ((a & 7) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        s = (string)(object)c;
                    }
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 27;
                    a ^= H.Code(e4);
                }
                finally
                {
                    await Task.Yield(); st = 1;
                }
                for (int i2 = 0; i2 < 3; i2++)
                {
                    if ((a & 1) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move(); H.Moved(ref st);
                }
            }
            if ((b & 7) == 6)
            {
                H.Hit(st); return H.Mix(s, a + "," + b);
            }
        }
        finally
        {
            if ((a & 7) == 0)
            {
                a += int.Parse("x");
            }
        }
        try
        {
            if ((a & 1) == 0)
            {
                throw new E2(a + 1);
            }
            if ((a & 3) != 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            b ^= a + 35;
            a = a * 31 + 64;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move(); H.Moved(ref st);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string S1(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m1";
        H.Move();
        try
        {
            try
            {
                a = a * 31 + 29;
                H.Move();
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3)
            {
                a += e3.V;
                c.X += a + 91;
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
                }
                if ((a & 1) == 1)
                {
                    a += int.Parse("x");
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 2))
            {
                a += H.Code(e3);
                b ^= a + 3;
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    if ((a & 7) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        s = (string)(object)c;
                    }
                    H.Move();
                    a += c.Arr.Length * 27;
                    a ^= H.Code(e4);
                }
                finally
                {
                }
                for (int i2 = 0; i2 < 3; i2++)
                {
                    if ((a & 1) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move();
                }
            }
            if ((b & 7) == 6)
            {
                return H.Mix(s, a + "," + b);
            }
        }
        finally
        {
            if ((a & 7) == 0)
            {
                a += int.Parse("x");
            }
        }
        try
        {
            if ((a & 1) == 0)
            {
                throw new E2(a + 1);
            }
            if ((a & 3) != 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            b ^= a + 35;
            a = a * 31 + 64;
            H.Move();
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move();
        }
        H.Move();
        return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int> A2(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m2"; int st = 0;
        await Task.Yield(); st = 1;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        if ((a & 1) == 1)
        {
            H.ThrowThrough(a);
        }
        try
        {
            try
            {
                H.Move(); H.Moved(ref st);
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    if ((b & 7) == 2)
                    {
                        H.Hit(st); return a ^ b;
                    }
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 3)
                    {
                        a += int.Parse("x");
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 1)
                    {
                        a += c.Null[1];
                    }
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((b & 3) == 3)
                {
                    throw;
                }
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            if ((a & 3) != 1)
            {
                throw new E1(b);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    a += c.Arr.Length * 28;
                    a += c.Arr.Length * 15;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                }
                await H.Inline(); st = 1;
                if ((a & 7) == 0)
                {
                    a /= a - a;
                }
                a /= a - a;
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                a = H.CatchInside(a + 70);
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                if ((a & 7) == 1)
                {
                    H.ThrowThrough(a);
                }
                await Task.Yield(); st = 1;
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    c.O = s + "94"; s = c.O + "o";
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    H.Caught(ref st); a += e4.V;
                    await H.Inline(); st = 1;
                    b ^= a + 20;
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await H.Inline(); st = 1;
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    s = H.Mix(s, a + "64");
                    if ((a & 1) == 0)
                    {
                        throw new E1(b);
                    }
                }
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                a = a * 31 + 38;
                await Task.Yield(); st = 1;
                a = H.CatchInside(a + 96);
            }
            c.O = s + "76"; s = c.O + "o";
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        try
        {
            await Task.Yield(); st = 1;
            if ((a & 3) != 3)
            {
                H.ThrowThrough(a);
            }
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 6))
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    b ^= a + 81;
                }
                H.Move(); H.Moved(ref st);
                a += c.Arr.Length * 57;
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                for (int i2 = 0; i2 < 2; i2++)
                {
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                c.O = s + "36"; s = c.O + "o";
                for (int i3 = 0; i3 < 2; i3++)
                {
                    if ((a & 3) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            c.X += a + 7;
            H.Move(); H.Moved(ref st);
            try
            {
                if ((b & 7) == 7)
                {
                    H.Hit(st); return a ^ b;
                }
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    c.X += a + 9;
                    H.Move(); H.Moved(ref st);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 1) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 3) == 1)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                try
                {
                    a = a * 31 + 62;
                    if ((b & 7) == 6)
                    {
                        H.Hit(st); return a ^ b;
                    }
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.X += a + 75;
                    c.X += a + 96;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                await Task.Yield(); st = 1;
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 1) == 1)
            {
                s = (string)(object)c;
            }
            try
            {
                H.Move(); H.Moved(ref st);
                try
                {
                    if ((a & 7) == 0)
                    {
                        H.Throw(a);
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a /= a - a;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                await H.Inline(); st = 1;
                a += int.Parse("x");
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                if ((a & 1) == 0)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move(); H.Moved(ref st);
        }
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S2(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m2";
        if ((a & 1) == 1)
        {
            H.ThrowThrough(a);
        }
        try
        {
            try
            {
                H.Move();
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    if ((b & 7) == 2)
                    {
                        return a ^ b;
                    }
                    H.Move();
                    if ((a & 3) != 3)
                    {
                        a += int.Parse("x");
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    if ((a & 3) == 1)
                    {
                        a += c.Null[1];
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((b & 3) == 3)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            if ((a & 3) != 1)
            {
                throw new E1(b);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            try
            {
                try
                {
                    H.Move();
                    if ((a & 7) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    a += c.Arr.Length * 28;
                    a += c.Arr.Length * 15;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                if ((a & 7) == 0)
                {
                    a /= a - a;
                }
                a /= a - a;
            }
            catch (E1 e3)
            {
                a += e3.V;
                a = H.CatchInside(a + 70);
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                if ((a & 7) == 1)
                {
                    H.ThrowThrough(a);
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    c.O = s + "94"; s = c.O + "o";
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    a += e4.V;
                    b ^= a + 20;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
                finally
                {
                    s = H.Mix(s, a + "64");
                    if ((a & 1) == 0)
                    {
                        throw new E1(b);
                    }
                }
                a ^= H.Code(e3);
            }
            finally
            {
                a = a * 31 + 38;
                a = H.CatchInside(a + 96);
            }
            c.O = s + "76"; s = c.O + "o";
            H.Move();
            a ^= H.Code(e2);
        }
        try
        {
            if ((a & 3) != 3)
            {
                H.ThrowThrough(a);
            }
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 6))
        {
            a += H.Code(e2);
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    b ^= a + 81;
                }
                H.Move();
                a += c.Arr.Length * 57;
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3)
            {
                a += e3.V;
                for (int i2 = 0; i2 < 2; i2++)
                {
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    H.Move();
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                c.O = s + "36"; s = c.O + "o";
                for (int i3 = 0; i3 < 2; i3++)
                {
                    if ((a & 3) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            c.X += a + 7;
            H.Move();
            try
            {
                if ((b & 7) == 7)
                {
                    return a ^ b;
                }
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    c.X += a + 9;
                    H.Move();
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((a & 1) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((b & 3) == 1)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                try
                {
                    a = a * 31 + 62;
                    if ((b & 7) == 6)
                    {
                        return a ^ b;
                    }
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.X += a + 75;
                    c.X += a + 96;
                }
                a ^= H.Code(e3);
            }
            finally
            {
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((a & 1) == 1)
            {
                s = (string)(object)c;
            }
            try
            {
                H.Move();
                try
                {
                    if ((a & 7) == 0)
                    {
                        H.Throw(a);
                    }
                    H.Move();
                    H.Move();
                    a /= a - a;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                a += int.Parse("x");
            }
            catch (E1 e3)
            {
                a += e3.V;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                if ((a & 1) == 0)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move();
        }
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Guid> A3(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m3"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            H.Move(); H.Moved(ref st);
            if ((a & 3) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            H.ThrowDeep(b, 3);
        }
        finally
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                await Task.Yield(); st = 1;
            }
        }
        H.Move(); H.Moved(ref st);
        if ((a & 3) == 1)
        {
            H.Throw(a);
        }
        c.X += a + 90;
        try
        {
            try
            {
                c.X += a + 67;
                try
                {
                    await Task.Yield(); st = 1;
                    await Task.Yield(); st = 1;
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    b ^= a + 29;
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 1)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            await Task.Yield(); st = 1;
            a += int.Parse("x");
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            await Task.Yield(); st = 1;
            c.X += a + 90;
            if ((a & 1) == 0)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            try
            {
                H.Move(); H.Moved(ref st);
                if ((a & 3) != 2)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await H.Inline(); st = 1;
                a = H.CatchInside(a + 63);
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Guid S3(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m3";
        try
        {
            H.Move();
            if ((a & 3) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            H.ThrowDeep(b, 3);
        }
        finally
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
            }
        }
        H.Move();
        if ((a & 3) == 1)
        {
            H.Throw(a);
        }
        c.X += a + 90;
        try
        {
            try
            {
                c.X += a + 67;
                try
                {
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    a += H.Code(e4);
                    b ^= a + 29;
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 1)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a ^= H.Code(e3);
            }
            a += int.Parse("x");
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            c.X += a + 90;
            if ((a & 1) == 0)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                H.Move();
                if ((a & 3) != 2)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                H.Move();
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a = H.CatchInside(a + 63);
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int> A4(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m4"; int st = 0;
        try
        {
            try
            {
                await Task.Yield(); st = 1;
                if ((a & 3) != 1)
                {
                    s = (string)(object)c;
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    await Task.Yield(); st = 1;
                    a += int.Parse("x");
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 35;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 26;
                }
                a ^= H.Code(e3);
            }
            s = (string)(object)c;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    await Task.Yield(); st = 1;
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    if ((b & 7) == 4)
                    {
                        H.Hit(st); return a ^ b;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 6))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    b ^= a + 13;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            H.Move(); H.Moved(ref st);
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        c.X += a + 23;
        try
        {
            try
            {
                await Task.Yield(); st = 1;
                if ((a & 3) == 1)
                {
                    a += int.Parse("x");
                }
                H.Move(); H.Moved(ref st);
                a += c.Null[1];
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                a = H.CatchInside(a + 69);
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                try
                {
                    await Task.Yield(); st = 1;
                    a += int.Parse("x");
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 7) == 0)
                    {
                        a /= a - a;
                    }
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    b ^= a + 19;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                s = H.Mix(s, a + "31");
                if ((a & 1) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                a ^= H.Code(e3);
            }
            a += c.Null[1];
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            b ^= a + 76;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S4(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m4";
        try
        {
            try
            {
                if ((a & 3) != 1)
                {
                    s = (string)(object)c;
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                a += H.Code(e3);
                try
                {
                    a += int.Parse("x");
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a = a * 31 + 35;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    a += c.Arr.Length * 26;
                }
                a ^= H.Code(e3);
            }
            s = (string)(object)c;
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                try
                {
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    if ((b & 7) == 4)
                    {
                        return a ^ b;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 6))
                {
                    a += H.Code(e4);
                    b ^= a + 13;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            H.Move();
            a ^= H.Code(e2);
        }
        c.X += a + 23;
        try
        {
            try
            {
                if ((a & 3) == 1)
                {
                    a += int.Parse("x");
                }
                H.Move();
                a += c.Null[1];
            }
            catch (E1 e3)
            {
                a += e3.V;
                a = H.CatchInside(a + 69);
                try
                {
                    a += int.Parse("x");
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((a & 7) == 0)
                    {
                        a /= a - a;
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    b ^= a + 19;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                s = H.Mix(s, a + "31");
                if ((a & 1) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                a ^= H.Code(e3);
            }
            a += c.Null[1];
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            b ^= a + 76;
            a ^= H.Code(e2);
        }
        H.Move();
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<double> A5(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m5"; int st = 0;
        if ((a & 1) == 1)
        {
            H.ThrowDeep(b, 3);
        }
        await Task.Yield(); st = 1;
        a = H.CatchInside(a + 90);
        try
        {
            await Task.Yield(); st = 1;
            H.Move(); H.Moved(ref st);
            b ^= a + 32;
            if ((a & 3) != 1)
            {
                H.Throw(a);
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            await Task.Yield(); st = 1;
            c.X += a + 70;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 5))
        {
            H.Caught(ref st); a += H.Code(e2);
            a = H.CatchInside(a + 11);
            if ((a & 3) == 1)
            {
                s = (string)(object)c;
            }
            try
            {
                await Task.Yield(); st = 1;
                await H.Inline(); st = 1;
                H.Move(); H.Moved(ref st);
                if ((a & 3) != 2)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    a = a * 31 + 51;
                    if ((a & 3) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    throw new E2(a + 1);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "36");
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                c.X += a + 96;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static double S5(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m5";
        if ((a & 1) == 1)
        {
            H.ThrowDeep(b, 3);
        }
        a = H.CatchInside(a + 90);
        try
        {
            H.Move();
            b ^= a + 32;
            if ((a & 3) != 1)
            {
                H.Throw(a);
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            c.X += a + 70;
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 5))
        {
            a += H.Code(e2);
            a = H.CatchInside(a + 11);
            if ((a & 3) == 1)
            {
                s = (string)(object)c;
            }
            try
            {
                H.Move();
                if ((a & 3) != 2)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    a = a * 31 + 51;
                    if ((a & 3) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    throw new E2(a + 1);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    s = H.Mix(s, a + "36");
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                c.X += a + 96;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<T> A6<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m6"; int st = 0;
        await Task.Yield(); st = 1;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        c.O = s + "79"; s = c.O + "o";
        if ((b & 7) == 2)
        {
            H.Hit(st); return x;
        }
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                H.Move(); H.Moved(ref st);
                try
                {
                    b ^= a + 5;
                    H.Move(); H.Moved(ref st);
                    throw new E1(b);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    if ((b & 7) == 5)
                    {
                        H.Hit(st); return x;
                    }
                    a = H.CatchInside(a + 58);
                    a ^= H.Code(e4);
                }
                if ((a & 3) == 1)
                {
                    a /= a - a;
                }
            }
            if ((a & 3) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            H.Move(); H.Moved(ref st);
            H.Throw(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            for (int i2 = 0; i2 < 3; i2++)
            {
                try
                {
                    b ^= a + 45;
                    H.Move(); H.Moved(ref st);
                    H.ThrowThrough(a);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Yield(); st = 1;
                    a = H.CatchInside(a + 48);
                    if ((a & 1) == 0)
                    {
                        throw new E1(b);
                    }
                    a ^= H.Code(e4);
                }
            }
            try
            {
                c.X += a + 36;
            }
            finally
            {
                for (int i3 = 0; i3 < 2; i3++)
                {
                    H.Move(); H.Moved(ref st);
                }
            }
            if ((a & 3) == 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
            a ^= H.Code(e2);
        }
        finally
        {
            a = H.CatchInside(a + 61);
            await H.Inline(); st = 1;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S6<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m6";
        c.O = s + "79"; s = c.O + "o";
        if ((b & 7) == 2)
        {
            return x;
        }
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                H.Move();
                try
                {
                    b ^= a + 5;
                    H.Move();
                    throw new E1(b);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    if ((b & 7) == 5)
                    {
                        return x;
                    }
                    a = H.CatchInside(a + 58);
                    a ^= H.Code(e4);
                }
                if ((a & 3) == 1)
                {
                    a /= a - a;
                }
            }
            if ((a & 3) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            H.Move();
            H.Throw(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            for (int i2 = 0; i2 < 3; i2++)
            {
                try
                {
                    b ^= a + 45;
                    H.Move();
                    H.ThrowThrough(a);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    a = H.CatchInside(a + 48);
                    if ((a & 1) == 0)
                    {
                        throw new E1(b);
                    }
                    a ^= H.Code(e4);
                }
            }
            try
            {
                c.X += a + 36;
            }
            finally
            {
                for (int i3 = 0; i3 < 2; i3++)
                {
                    H.Move();
                }
            }
            if ((a & 3) == 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
            a ^= H.Code(e2);
        }
        finally
        {
            a = H.CatchInside(a + 61);
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<double> A7(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m7"; int st = 0;
        await H.Inline(); st = 1;
        c.X += a + 20;
        if ((a & 3) == 1)
        {
            s = (string)(object)c;
        }
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    if ((a & 3) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    throw new E1(b);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await H.Inline(); st = 1;
                    if ((a & 3) == 1)
                    {
                        throw new E1(b);
                    }
                    a ^= H.Code(e4);
                }
            }
            if ((a & 3) != 0)
            {
                a /= a - a;
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 6))
        {
            H.Caught(ref st); a += e2.V;
            a = a * 31 + 28;
            a = H.CatchInside(a + 80);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            a = a * 31 + 72;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static double S7(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m7";
        c.X += a + 20;
        if ((a & 3) == 1)
        {
            s = (string)(object)c;
        }
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    if ((a & 3) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    throw new E1(b);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        throw new E1(b);
                    }
                    a ^= H.Code(e4);
                }
            }
            if ((a & 3) != 0)
            {
                a /= a - a;
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 6))
        {
            a += e2.V;
            a = a * 31 + 28;
            a = H.CatchInside(a + 80);
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a = a * 31 + 72;
            a ^= H.Code(e2);
        }
        H.Move();
        return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<string> A8(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m8"; int st = 0;
        await Task.Yield(); st = 1;
        if ((a & 7) == 0)
        {
            a += c.Null[1];
        }
        H.Move(); H.Moved(ref st);
        try
        {
            a += c.Arr.Length * 31;
            throw new E1(b);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                if ((a & 7) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                H.ThrowThrough(a);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 3) == 0)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    s = (string)(object)c;
                }
                a = H.CatchInside(a + 82);
                if ((a & 7) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                c.O = s + "6"; s = c.O + "o";
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 55;
                    c.O = null; s = c.O.ToString();
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 1) == 1)
                    {
                        a /= a - a;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
            }
            try
            {
                if ((a & 1) == 0)
                {
                    H.ThrowThrough(a);
                }
                s = H.Mix(s, a + "30");
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                await Task.Yield(); st = 1;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            H.Move(); H.Moved(ref st);
            try
            {
                a = a * 31 + 55;
                try
                {
                    if ((a & 3) == 0)
                    {
                        s = (string)(object)c;
                    }
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    if ((b & 3) == 0)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 68;
                    H.Move(); H.Moved(ref st);
                }
                a += c.Arr.Length * 96;
            }
            finally
            {
                await Task.Yield(); st = 1;
            }
            a = a * 31 + 96;
            if ((a & 3) != 2)
            {
                a += int.Parse("x");
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            await H.Inline(); st = 1;
            s = H.Mix(s, a + "36");
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 3) == 0)
            {
                s = (string)(object)c;
            }
            a = H.CatchInside(a + 98);
            c.X += a + 90;
            a ^= H.Code(e2);
        }
        finally
        {
            await Task.Yield(); st = 1;
            if ((a & 3) == 0)
            {
                s = (string)(object)c;
            }
            b ^= a + 36;
        }
        H.Hit(st); return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string S8(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m8";
        if ((a & 7) == 0)
        {
            a += c.Null[1];
        }
        H.Move();
        try
        {
            a += c.Arr.Length * 31;
            throw new E1(b);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                if ((a & 7) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                H.ThrowThrough(a);
            }
            catch (E1 e3)
            {
                a += e3.V;
                if ((a & 3) == 0)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    s = (string)(object)c;
                }
                a = H.CatchInside(a + 82);
                if ((a & 7) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                c.O = s + "6"; s = c.O + "o";
                try
                {
                    H.Move();
                    H.Move();
                    a += c.Arr.Length * 55;
                    c.O = null; s = c.O.ToString();
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    if ((a & 1) == 1)
                    {
                        a /= a - a;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    H.Move();
                    H.Move();
                }
            }
            try
            {
                if ((a & 1) == 0)
                {
                    H.ThrowThrough(a);
                }
                s = H.Mix(s, a + "30");
            }
            catch (E1 e3)
            {
                a += e3.V;
                H.Move();
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            H.Move();
            try
            {
                a = a * 31 + 55;
                try
                {
                    if ((a & 3) == 0)
                    {
                        s = (string)(object)c;
                    }
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    if ((b & 3) == 0)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    a += c.Arr.Length * 68;
                    H.Move();
                }
                a += c.Arr.Length * 96;
            }
            finally
            {
            }
            a = a * 31 + 96;
            if ((a & 3) != 2)
            {
                a += int.Parse("x");
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            s = H.Mix(s, a + "36");
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((a & 3) == 0)
            {
                s = (string)(object)c;
            }
            a = H.CatchInside(a + 98);
            c.X += a + 90;
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 3) == 0)
            {
                s = (string)(object)c;
            }
            b ^= a + 36;
        }
        return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A9<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m9"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        H.Move(); H.Moved(ref st);
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((a & 7) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            try
            {
                try
                {
                    await Task.Yield(); st = 1;
                    c.O = s + "98"; s = c.O + "o";
                    a += c.Arr.Length * 89;
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    b ^= a + 38;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 6))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                if ((b & 7) == 5)
                {
                    H.Hit(st); return x;
                }
                c.X += a + 88;
                a ^= H.Code(e3);
            }
        }
        try
        {
            await Task.Yield(); st = 1;
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 1) == 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    c.O = s + "13"; s = c.O + "o";
                    b ^= a + 18;
                    if ((a & 3) != 3)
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
                a += c.Arr.Length * 55;
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3) when (H.Filter(e3.V, 4))
            {
                H.Caught(ref st); a += e3.V;
                for (int i2 = 0; i2 < 3; i2++)
                {
                    if ((a & 7) == 1)
                    {
                        a += c.Null[1];
                    }
                    if ((b & 7) == 3)
                    {
                        H.Hit(st); return x;
                    }
                    if ((b & 7) == 1)
                    {
                        H.Hit(st); return x;
                    }
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((b & 3) == 3)
                {
                    throw;
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                if ((b & 3) == 1)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                a += c.Arr.Length * 52;
            }
            if ((a & 7) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                a = H.CatchInside(a + 27);
                if ((a & 3) != 1)
                {
                    H.ThrowThrough(a);
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 5))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((b & 3) == 0)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                await Task.Yield(); st = 1;
                H.Move(); H.Moved(ref st);
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3) when (H.Filter(e3.V, 4))
            {
                H.Caught(ref st); a += e3.V;
                a = a * 31 + 53;
                try
                {
                    if ((b & 7) == 5)
                    {
                        H.Hit(st); return x;
                    }
                    if ((a & 1) == 0)
                    {
                        a /= a - a;
                    }
                    H.Move(); H.Moved(ref st);
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    H.Caught(ref st); a += e4.V;
                    a += c.Arr.Length * 8;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 6))
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S9<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m9";
        H.Move();
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((a & 7) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            try
            {
                try
                {
                    c.O = s + "98"; s = c.O + "o";
                    a += c.Arr.Length * 89;
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    b ^= a + 38;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 6))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3)
            {
                a += e3.V;
                if ((b & 7) == 5)
                {
                    return x;
                }
                c.X += a + 88;
                a ^= H.Code(e3);
            }
        }
        try
        {
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            if ((a & 1) == 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
            try
            {
                try
                {
                    H.Move();
                    c.O = s + "13"; s = c.O + "o";
                    b ^= a + 18;
                    if ((a & 3) != 3)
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
                a += c.Arr.Length * 55;
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3) when (H.Filter(e3.V, 4))
            {
                a += e3.V;
                for (int i2 = 0; i2 < 3; i2++)
                {
                    if ((a & 7) == 1)
                    {
                        a += c.Null[1];
                    }
                    if ((b & 7) == 3)
                    {
                        return x;
                    }
                    if ((b & 7) == 1)
                    {
                        return x;
                    }
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((b & 3) == 3)
                {
                    throw;
                }
                if ((b & 3) == 1)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
                a += c.Arr.Length * 52;
            }
            if ((a & 7) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                a = H.CatchInside(a + 27);
                if ((a & 3) != 1)
                {
                    H.ThrowThrough(a);
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 5))
            {
                a += H.Code(e3);
                if ((b & 3) == 0)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            try
            {
                H.Move();
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3) when (H.Filter(e3.V, 4))
            {
                a += e3.V;
                a = a * 31 + 53;
                try
                {
                    if ((b & 7) == 5)
                    {
                        return x;
                    }
                    if ((a & 1) == 0)
                    {
                        a /= a - a;
                    }
                    H.Move();
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    a += e4.V;
                    a += c.Arr.Length * 8;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 6))
            {
                a += H.Code(e3);
                try
                {
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<decimal> A10(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m10"; int st = 0;
        await H.Inline(); st = 1;
        await H.Inline(); st = 1;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            s = H.Mix(s, a + "19");
            try
            {
                a += c.Arr.Length * 72;
                try
                {
                    if ((a & 3) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    if ((a & 3) != 2)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 0)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            finally
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move(); H.Moved(ref st);
                }
                await Task.Yield(); st = 1;
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 1)
                    {
                        a += c.Null[1];
                    }
                    H.Move(); H.Moved(ref st);
                }
            }
            H.Move(); H.Moved(ref st);
            throw new E2(a + 1);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                if ((b & 7) == 7)
                {
                    H.Hit(st); return a * 1.5m;
                }
                if ((b & 7) == 7)
                {
                    H.Hit(st); return a * 1.5m;
                }
                c.O = null; s = c.O.ToString();
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                c.O = s + "42"; s = c.O + "o";
                try
                {
                    if ((a & 3) == 0)
                    {
                        H.Throw(a);
                    }
                    throw new E2(a + 1);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a ^= H.Code(e4);
                }
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 3) == 1)
            {
                a += c.Null[1];
            }
            if ((a & 1) == 1)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a * 1.5m;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static decimal S10(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m10";
        H.Move();
        try
        {
            s = H.Mix(s, a + "19");
            try
            {
                a += c.Arr.Length * 72;
                try
                {
                    if ((a & 3) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    if ((a & 3) != 2)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 0)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            finally
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
                }
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move();
                    if ((a & 3) == 1)
                    {
                        a += c.Null[1];
                    }
                    H.Move();
                }
            }
            H.Move();
            throw new E2(a + 1);
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                if ((b & 7) == 7)
                {
                    return a * 1.5m;
                }
                if ((b & 7) == 7)
                {
                    return a * 1.5m;
                }
                c.O = null; s = c.O.ToString();
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                c.O = s + "42"; s = c.O + "o";
                try
                {
                    if ((a & 3) == 0)
                    {
                        H.Throw(a);
                    }
                    throw new E2(a + 1);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    if ((a & 1) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((a & 3) == 1)
            {
                a += c.Null[1];
            }
            if ((a & 1) == 1)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return a * 1.5m;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<T> A11<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m11"; int st = 0;
        await Task.Yield(); st = 1;
        for (int i1 = 0; i1 < 3; i1++)
        {
            if ((a & 3) == 1)
            {
                throw new E1(b);
            }
            b ^= a + 60;
            if ((a & 7) == 0)
            {
                H.ThrowThrough(a);
            }
        }
        try
        {
            H.Move(); H.Moved(ref st);
            c.O = s + "89"; s = c.O + "o";
            if ((b & 7) == 1)
            {
                H.Hit(st); return x;
            }
            a += int.Parse("x");
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            for (int i2 = 0; i2 < 2; i2++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    if ((b & 7) == 6)
                    {
                        H.Hit(st); return x;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        a += int.Parse("x");
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                c.X += a + 27;
            }
            try
            {
                a = a * 31 + 1;
                if ((b & 7) == 1)
                {
                    H.Hit(st); return x;
                }
                try
                {
                    await Task.Yield(); st = 1;
                    H.ThrowDeep(b, 3);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    if ((b & 3) == 1)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                a = a * 31 + 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "39");
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 3)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 6))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((b & 7) == 2)
                    {
                        H.Hit(st); return x;
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 7) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 3) == 1)
            {
                a += c.Null[1];
            }
        }
        H.Move(); H.Moved(ref st);
        try
        {
            H.Move(); H.Moved(ref st);
            for (int i3 = 0; i3 < 2; i3++)
            {
                await Task.Yield(); st = 1;
                await H.Inline(); st = 1;
            }
            H.Move(); H.Moved(ref st);
            if ((a & 3) != 0)
            {
                a /= a - a;
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                if ((b & 7) == 7)
                {
                    H.Hit(st); return x;
                }
                await Task.Yield(); st = 1;
                if ((a & 3) == 1)
                {
                    a += c.Null[1];
                }
                if ((a & 3) != 1)
                {
                    a /= a - a;
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 5))
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 0)
                    {
                        a += c.Null[1];
                    }
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 0)
                    {
                        a += c.Null[1];
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 0)
                    {
                        H.Throw(a);
                    }
                }
                a ^= H.Code(e3);
            }
            H.Move(); H.Moved(ref st);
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
            if ((a & 3) == 1)
            {
                throw new E1(b);
            }
            b ^= a + 60;
            if ((a & 7) == 0)
            {
                H.ThrowThrough(a);
            }
        }
        try
        {
            H.Move();
            c.O = s + "89"; s = c.O + "o";
            if ((b & 7) == 1)
            {
                return x;
            }
            a += int.Parse("x");
        }
        catch (E1 e2)
        {
            a += e2.V;
            for (int i2 = 0; i2 < 2; i2++)
            {
                try
                {
                    H.Move();
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    if ((b & 7) == 6)
                    {
                        return x;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        a += int.Parse("x");
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                c.X += a + 27;
            }
            try
            {
                a = a * 31 + 1;
                if ((b & 7) == 1)
                {
                    return x;
                }
                try
                {
                    H.ThrowDeep(b, 3);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    if ((b & 3) == 1)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a = a * 31 + 1;
                try
                {
                    H.Move();
                    s = H.Mix(s, a + "39");
                    H.Move();
                    if ((a & 3) != 3)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 6))
                {
                    a += e4.V;
                    if ((b & 7) == 2)
                    {
                        return x;
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 7) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 3) == 1)
            {
                a += c.Null[1];
            }
        }
        H.Move();
        try
        {
            H.Move();
            for (int i3 = 0; i3 < 2; i3++)
            {
            }
            H.Move();
            if ((a & 3) != 0)
            {
                a /= a - a;
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                if ((b & 7) == 7)
                {
                    return x;
                }
                if ((a & 3) == 1)
                {
                    a += c.Null[1];
                }
                if ((a & 3) != 1)
                {
                    a /= a - a;
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 5))
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    H.Move();
                    H.Move();
                    if ((a & 3) != 0)
                    {
                        a += c.Null[1];
                    }
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    a += H.Code(e4);
                    H.Move();
                    if ((a & 1) == 0)
                    {
                        a += c.Null[1];
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    if ((a & 1) == 0)
                    {
                        H.Throw(a);
                    }
                }
                a ^= H.Code(e3);
            }
            H.Move();
            a ^= H.Code(e2);
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int> A24(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m24"; int st = 0;
        await Task.Yield(); st = 1;
        if ((a & 1) == 0)
        {
            H.Throw(a);
        }
        if ((b & 7) == 4)
        {
            H.Hit(st); return a ^ b;
        }
        H.Move(); H.Moved(ref st);
        if ((b & 7) == 3)
        {
            H.Hit(st); return a ^ b;
        }
        try
        {
            a = H.CatchInside(a + 58);
            if ((a & 3) != 1)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            c.O = s + "30"; s = c.O + "o";
            try
            {
                s = H.Mix(s, a + "38");
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                a = a * 31 + 87;
                a ^= H.Code(e3);
            }
            s = H.Mix(s, H.Show(await Q.A16(c, s.Length + a).ConfigureAwait(false))); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S24(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m24";
        if ((a & 1) == 0)
        {
            H.Throw(a);
        }
        if ((b & 7) == 4)
        {
            return a ^ b;
        }
        H.Move();
        if ((b & 7) == 3)
        {
            return a ^ b;
        }
        try
        {
            a = H.CatchInside(a + 58);
            if ((a & 3) != 1)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            c.O = s + "30"; s = c.O + "o";
            try
            {
                s = H.Mix(s, a + "38");
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a = a * 31 + 87;
                a ^= H.Code(e3);
            }
            s = H.Mix(s, H.Show(Q.S16(c, s.Length + a)));
            a ^= H.Code(e2);
        }
        H.Move();
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<long> A25(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m25"; int st = 0;
        s = H.Mix(s, H.Show(await P.A2(c, (a & 255) + v))); st = 1;
        await Task.Yield(); st = 1;
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                try
                {
                    s = H.Mix(s, a + "56");
                    a /= a - a;
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    s = (string)(object)c;
                }
                catch (E1 e4) when (H.Filter(e4.V, 6))
                {
                    H.Caught(ref st); a += e4.V;
                    a += c.Arr.Length * 99;
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
            }
            a += c.Arr.Length * 40;
            H.Move(); H.Moved(ref st);
            throw new E1(b);
        }
        finally
        {
            await Task.Yield(); st = 1;
        }
        if ((a & 7) == 0)
        {
            s = (string)(object)c;
        }
        try
        {
            if ((b & 7) == 1)
            {
                H.Hit(st); return ((long)a << 33) ^ b;
            }
            if ((a & 1) == 1)
            {
                H.Throw(a);
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                b ^= a + 78;
                H.Move(); H.Moved(ref st);
                if ((b & 7) == 4)
                {
                    H.Hit(st); return ((long)a << 33) ^ b;
                }
            }
            a /= a - a;
        }
        finally
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                await Task.Yield(); st = 1;
                if ((a & 7) == 0)
                {
                    s = (string)(object)c;
                }
                await Task.Yield(); st = 1;
            }
        }
        H.Hit(st); return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long S25(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m25";
        s = H.Mix(s, H.Show(P.S2(c, (a & 255) + v)));
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                try
                {
                    s = H.Mix(s, a + "56");
                    a /= a - a;
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move();
                    H.Move();
                    H.Move();
                    s = (string)(object)c;
                }
                catch (E1 e4) when (H.Filter(e4.V, 6))
                {
                    a += e4.V;
                    a += c.Arr.Length * 99;
                    a ^= H.Code(e4);
                }
            }
            a += c.Arr.Length * 40;
            H.Move();
            throw new E1(b);
        }
        finally
        {
        }
        if ((a & 7) == 0)
        {
            s = (string)(object)c;
        }
        try
        {
            if ((b & 7) == 1)
            {
                return ((long)a << 33) ^ b;
            }
            if ((a & 1) == 1)
            {
                H.Throw(a);
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                b ^= a + 78;
                H.Move();
                if ((b & 7) == 4)
                {
                    return ((long)a << 33) ^ b;
                }
            }
            a /= a - a;
        }
        finally
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                if ((a & 7) == 0)
                {
                    s = (string)(object)c;
                }
            }
        }
        return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A26<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m26"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            try
            {
                a = a * 31 + 32;
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                throw new E1(b);
            }
            finally
            {
                await Task.Yield(); st = 1;
                a += c.Arr.Length * 28;
            }
            b ^= a + 44;
            if ((b & 7) == 4)
            {
                H.Hit(st); return x;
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
            a = a * 31 + 7;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        s = H.Mix(s, H.Show(await P.A7(c, a))); st = 1;
        await H.Inline(); st = 1;
        try
        {
            try
            {
                H.Move(); H.Moved(ref st);
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                }
                a += c.Null[1];
            }
            finally
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        }
        try
        {
            H.Move(); H.Moved(ref st);
            a = H.CatchInside(a + 91);
            a += int.Parse("x");
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            b ^= a + 8;
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 4))
        {
            H.Caught(ref st); a += H.Code(e2);
            b ^= a + 61;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S26<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m26";
        try
        {
            try
            {
                a = a * 31 + 32;
                throw new E1(b);
            }
            finally
            {
                a += c.Arr.Length * 28;
            }
            b ^= a + 44;
            if ((b & 7) == 4)
            {
                return x;
            }
            if ((a & 3) != 0)
            {
                throw new E1(b);
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a = a * 31 + 7;
            H.Move();
            a ^= H.Code(e2);
        }
        s = H.Mix(s, H.Show(P.S7(c, a)));
        try
        {
            try
            {
                H.Move();
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                }
                a += c.Null[1];
            }
            finally
            {
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move();
            H.Move();
        }
        try
        {
            H.Move();
            a = H.CatchInside(a + 91);
            a += int.Parse("x");
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            b ^= a + 8;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 4))
        {
            a += H.Code(e2);
            b ^= a + 61;
            a ^= H.Code(e2);
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<(string, int)> A27(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m27"; int st = 0;
        c.X += a + 67;
        a = H.CatchInside(a + 21);
        s = H.Mix(s, H.Show(await P.A10(c, a * 31 + 7))); st = 1;
        try
        {
            H.Move(); H.Moved(ref st);
            if ((a & 3) != 1)
            {
                throw new E1(b);
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((b & 7) == 5)
            {
                H.Hit(st); return (H.Mix(s, "t"), a);
            }
            c.O = s + "60"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static (string, int) S27(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m27";
        c.X += a + 67;
        a = H.CatchInside(a + 21);
        s = H.Mix(s, H.Show(P.S10(c, a * 31 + 7)));
        try
        {
            H.Move();
            if ((a & 3) != 1)
            {
                throw new E1(b);
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((b & 7) == 5)
            {
                return (H.Mix(s, "t"), a);
            }
            c.O = s + "60"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        H.Move();
        return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Bytes> A28(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m28"; int st = 0;
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((b & 7) == 2)
            {
                H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
            }
            if ((a & 1) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        s = H.Mix(s, H.Show(await Q.A21(c, c.X + b))); st = 1;
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                if ((b & 7) == 0)
                {
                    H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                }
                if ((a & 3) != 0)
                {
                    a += int.Parse("x");
                }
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
                if ((b & 7) == 0)
                {
                    H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                }
                a ^= H.Code(e3);
            }
            H.Move(); H.Moved(ref st);
            s = H.Mix(s, a + "65");
        }
        try
        {
            H.Move(); H.Moved(ref st);
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 3)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    c.X += a + 85;
                    if ((b & 3) == 2)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                await Task.Yield(); st = 1;
                a += c.Arr.Length * 33;
                H.ThrowThrough(a);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    H.Move(); H.Moved(ref st);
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
                    H.Move(); H.Moved(ref st);
                    if ((b & 7) == 2)
                    {
                        H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                    }
                    a ^= H.Code(e4);
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    await Task.Yield(); st = 1;
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 3) == 0)
                    {
                        throw;
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            H.Move(); H.Moved(ref st);
            s = (string)(object)c;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                if ((a & 3) == 1)
                {
                    H.ThrowThrough(a);
                }
                await Task.Yield(); st = 1;
                c.O = null; s = c.O.ToString();
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            b ^= a + 69;
            H.Move(); H.Moved(ref st);
        }
        finally
        {
            H.Move(); H.Moved(ref st);
        }
        H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Bytes S28(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m28";
        H.Move();
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((b & 7) == 2)
            {
                return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
            }
            if ((a & 1) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        s = H.Mix(s, H.Show(Q.S21(c, c.X + b)));
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                if ((b & 7) == 0)
                {
                    return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                }
                if ((a & 3) != 0)
                {
                    a += int.Parse("x");
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((b & 7) == 0)
                {
                    return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                }
                a ^= H.Code(e3);
            }
            H.Move();
            s = H.Mix(s, a + "65");
        }
        try
        {
            H.Move();
            try
            {
                try
                {
                    H.Move();
                    if ((a & 3) != 3)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    c.X += a + 85;
                    if ((b & 3) == 2)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                a += c.Arr.Length * 33;
                H.ThrowThrough(a);
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    H.Move();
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
                    H.Move();
                    if ((b & 7) == 2)
                    {
                        return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    a += H.Code(e4);
                    if ((b & 3) == 0)
                    {
                        throw;
                    }
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            H.Move();
            s = (string)(object)c;
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                if ((a & 3) == 1)
                {
                    H.ThrowThrough(a);
                }
                c.O = null; s = c.O.ToString();
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            b ^= a + 69;
            H.Move();
        }
        finally
        {
            H.Move();
        }
        return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<bool> A29(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m29"; int st = 0;
        await Task.Yield(); st = 1;
        await H.Inline(); st = 1;
        a = H.CatchInside(a + 17);
        try
        {
            H.Move(); H.Moved(ref st);
            a = H.CatchInside(a + 58);
            try
            {
                s = H.Mix(s, H.Show(await P.A11(c, s.Length + a, s))); st = 1;
                c.X += a + 88;
                c.O = s + "99"; s = c.O + "o";
                c.O = null; s = c.O.ToString();
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((b & 3) == 1)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                a = a * 31 + 76;
                s = H.Mix(s, H.Show(await Q.A23(c, b + 3))); st = 1;
                a = a * 31 + 22;
                throw new E2(a + 1);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                a = a * 31 + 25;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await H.Inline(); st = 1;
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    a = a * 31 + 8;
                    if ((a & 7) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 3) != 2)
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
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
            }
            a = H.CatchInside(a + 19);
            c.O = s + "57"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        await Task.Yield(); st = 1;
        try
        {
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            a = H.CatchInside(a + 27);
            a += c.Null[1];
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 6))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((b & 3) == 0)
            {
                throw;
            }
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            if ((a & 1) == 0)
            {
                a /= a - a;
            }
        }
        H.Hit(st); return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool S29(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m29";
        a = H.CatchInside(a + 17);
        try
        {
            H.Move();
            a = H.CatchInside(a + 58);
            try
            {
                s = H.Mix(s, H.Show(P.S11(c, s.Length + a, s)));
                c.X += a + 88;
                c.O = s + "99"; s = c.O + "o";
                c.O = null; s = c.O.ToString();
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 3))
            {
                a += H.Code(e3);
                if ((b & 3) == 1)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            try
            {
                a = a * 31 + 76;
                s = H.Mix(s, H.Show(Q.S23(c, b + 3)));
                a = a * 31 + 22;
                throw new E2(a + 1);
            }
            catch (E1 e3)
            {
                a += e3.V;
                a = a * 31 + 25;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    a = a * 31 + 8;
                    if ((a & 7) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 3) != 2)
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
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
            }
            a = H.CatchInside(a + 19);
            c.O = s + "57"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        try
        {
            H.Move();
            H.Move();
            a = H.CatchInside(a + 27);
            a += c.Null[1];
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 6))
        {
            a += H.Code(e2);
            if ((b & 3) == 0)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 1) == 0)
            {
                a /= a - a;
            }
        }
        return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A30<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m30"; int st = 0;
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        await H.Inline(); st = 1;
        s = H.Mix(s, H.Show(await Q.A16(c, b + 3))); st = 1;
        try
        {
            await H.Inline(); st = 1;
            a = H.CatchInside(a + 40);
            H.ThrowThrough(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            a = a * 31 + 64;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S30<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m30";
        H.Move();
        s = H.Mix(s, H.Show(Q.S16(c, b + 3)));
        try
        {
            a = H.CatchInside(a + 40);
            H.ThrowThrough(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            a = a * 31 + 64;
            a ^= H.Code(e2);
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int> A31(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m31"; int st = 0;
        s = H.Mix(s, H.Show(await P.A3(c, b))); st = 1;
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        H.Move(); H.Moved(ref st);
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 1) == 1)
                {
                    throw new E1(b);
                }
                H.Throw(a);
            }
            finally
            {
                c.X += a + 87;
                if ((a & 3) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                for (int i2 = 0; i2 < 3; i2++)
                {
                    c.X += a + 89;
                    c.O = s + "6"; s = c.O + "o";
                    a += c.Arr.Length * 85;
                }
            }
            a = a * 31 + 89;
            H.ThrowThrough(a);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            for (int i3 = 0; i3 < 3; i3++)
            {
                await Task.Yield(); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "94");
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                try
                {
                    await Task.Yield(); st = 1;
                    a = H.CatchInside(a + 60);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 2)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 1) == 0)
                    {
                        a += c.Null[1];
                    }
                    a ^= H.Code(e4);
                }
            }
            a += c.Arr.Length * 32;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    if ((a & 3) != 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((b & 3) == 1)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                await H.Inline(); st = 1;
                if ((a & 3) != 1)
                {
                    a += c.Null[1];
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    H.Move(); H.Moved(ref st);
                }
                finally
                {
                    if ((a & 1) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S31(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m31";
        s = H.Mix(s, H.Show(P.S3(c, b)));
        H.Move();
        H.Move();
        H.Move();
        try
        {
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
                    H.Move();
                    H.Move();
                }
                if ((a & 1) == 1)
                {
                    throw new E1(b);
                }
                H.Throw(a);
            }
            finally
            {
                c.X += a + 87;
                if ((a & 3) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                for (int i2 = 0; i2 < 3; i2++)
                {
                    c.X += a + 89;
                    c.O = s + "6"; s = c.O + "o";
                    a += c.Arr.Length * 85;
                }
            }
            a = a * 31 + 89;
            H.ThrowThrough(a);
        }
        catch (E1 e2)
        {
            a += e2.V;
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    H.Move();
                    s = H.Mix(s, a + "94");
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                try
                {
                    a = H.CatchInside(a + 60);
                    H.Move();
                    if ((a & 3) != 2)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    a += H.Code(e4);
                    if ((a & 1) == 0)
                    {
                        a += c.Null[1];
                    }
                    a ^= H.Code(e4);
                }
            }
            a += c.Arr.Length * 32;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                try
                {
                    H.Move();
                    if ((a & 3) != 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    if ((b & 3) == 1)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 1)
                {
                    a += c.Null[1];
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                try
                {
                    H.Move();
                }
                finally
                {
                    if ((a & 1) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move();
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return a ^ b;
    }
}
