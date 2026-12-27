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
class Slot9 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A9(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S9(c, v)); }
class Slot10 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A10(c, v, ("g" + v, v))); public override string GoS(Ctx c, int v) => H.Show(P.S10(c, v, ("g" + v, v))); }
class Slot11 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A11(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S11(c, v)); }
class Slot12 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A12(c, v, (object)("g" + v))); public override string GoS(Ctx c, int v) => H.Show(Q.S12(c, v, (object)("g" + v))); }
class Slot13 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A13(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S13(c, v)); }
class Slot14 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A14(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S14(c, v)); }
class Slot15 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A15(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S15(c, v)); }
class Slot16 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A16(c, v, (object)("g" + v))); public override string GoS(Ctx c, int v) => H.Show(Q.S16(c, v, (object)("g" + v))); }
class Slot17 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A17(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S17(c, v)); }
class Slot18 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A18(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S18(c, v)); }
class Slot19 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A19(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S19(c, v)); }
class Slot20 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A20(c, v, ("g" + v, v))); public override string GoS(Ctx c, int v) => H.Show(Q.S20(c, v, ("g" + v, v))); }
class Slot21 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A21(c, v, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S21(c, v, v)); }
class Slot22 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A22(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S22(c, v)); }
class Slot23 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A23(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S23(c, v)); }
class Slot24 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A24(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S24(c, v)); }
class Slot25 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A25(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S25(c, v)); }
class Slot26 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A26(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S26(c, v)); }
class Slot27 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A27(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S27(c, v)); }
class Slot28 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A28(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S28(c, v)); }
class Slot29 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A29(c, v, v)); public override string GoS(Ctx c, int v) => H.Show(P.S29(c, v, v)); }
class Slot30 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A30(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S30(c, v)); }
class Slot31 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A31(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S31(c, v)); }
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
    public static async Task<double> A0(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m0"; int st = 0;
        await Task.Yield(); st = 1;
        a = H.CatchInside(a + 67);
        H.Move(); H.Moved(ref st);
        try
        {
            H.Move(); H.Moved(ref st);
            a = H.CatchInside(a + 8);
            b ^= a + 43;
            a /= a - a;
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            try
            {
                s = H.Mix(s, a + "55");
                H.Move(); H.Moved(ref st);
                a = H.CatchInside(a + 28);
                throw new E2(a + 1);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                if ((b & 3) == 3)
                {
                    throw;
                }
                if ((a & 3) == 1)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                c.O = s + "0"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        s = H.Mix(s, a + "55");
        try
        {
            c.O = s + "96"; s = c.O + "o";
            if ((a & 7) == 0)
            {
                H.ThrowThrough(a);
            }
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            H.Throw(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            await H.Inline(); st = 1;
            c.X += a + 95;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 4))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 3) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            try
            {
                H.Move(); H.Moved(ref st);
                a /= a - a;
            }
            catch (E1 e3) when (H.Filter(e3.V, 5))
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 3) == 1)
                {
                    a += c.Null[1];
                }
                H.Move(); H.Moved(ref st);
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 3) == 1)
                {
                    a /= a - a;
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static double S0(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m0";
        a = H.CatchInside(a + 67);
        H.Move();
        try
        {
            H.Move();
            a = H.CatchInside(a + 8);
            b ^= a + 43;
            a /= a - a;
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            a += H.Code(e2);
            try
            {
                s = H.Mix(s, a + "55");
                H.Move();
                a = H.CatchInside(a + 28);
                throw new E2(a + 1);
            }
            catch (E1 e3)
            {
                a += e3.V;
                H.Move();
                if ((b & 3) == 3)
                {
                    throw;
                }
                if ((a & 3) == 1)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                c.O = s + "0"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        s = H.Mix(s, a + "55");
        try
        {
            c.O = s + "96"; s = c.O + "o";
            if ((a & 7) == 0)
            {
                H.ThrowThrough(a);
            }
            H.Throw(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            c.X += a + 95;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 4))
        {
            a += H.Code(e2);
            if ((a & 3) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            try
            {
                H.Move();
                a /= a - a;
            }
            catch (E1 e3) when (H.Filter(e3.V, 5))
            {
                a += e3.V;
                if ((a & 3) == 1)
                {
                    a += c.Null[1];
                }
                H.Move();
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 3) == 1)
                {
                    a /= a - a;
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<long> A1(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m1"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                try
                {
                    if ((a & 1) == 1)
                    {
                        a += int.Parse("x");
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.ThrowDeep(b, 3);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
            }
            a = H.CatchInside(a + 24);
            if ((b & 7) == 1)
            {
                H.Hit(st); return ((long)a << 33) ^ b;
            }
            c.O = null; s = c.O.ToString();
        }
        finally
        {
            a = H.CatchInside(a + 45);
            try
            {
                a += c.Arr.Length * 4;
                try
                {
                    H.Move(); H.Moved(ref st);
                    throw new E1(b);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                a = a * 31 + 92;
                throw new E2(a + 1);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                a += c.Arr.Length * 94;
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 3) == 1)
                {
                    a += c.Null[1];
                }
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                if ((a & 1) == 0)
                {
                    throw new E2(a + 1);
                }
            }
        }
        await Task.Yield(); st = 1;
        try
        {
            b ^= a + 97;
            H.Move(); H.Moved(ref st);
            c.O = null; s = c.O.ToString();
        }
        catch (E1 e2) when (H.Filter(e2.V, 5))
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            for (int i3 = 0; i3 < 2; i3++)
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 2)
                    {
                        a += c.Null[1];
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    s = H.Mix(s, a + "64");
                    a ^= H.Code(e4);
                }
            }
            if ((b & 7) == 2)
            {
                H.Hit(st); return ((long)a << 33) ^ b;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move(); H.Moved(ref st);
        }
        H.Hit(st); return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long S1(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m1";
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                try
                {
                    if ((a & 1) == 1)
                    {
                        a += int.Parse("x");
                    }
                    H.Move();
                    H.Move();
                    H.ThrowDeep(b, 3);
                }
                finally
                {
                    H.Move();
                }
            }
            a = H.CatchInside(a + 24);
            if ((b & 7) == 1)
            {
                return ((long)a << 33) ^ b;
            }
            c.O = null; s = c.O.ToString();
        }
        finally
        {
            a = H.CatchInside(a + 45);
            try
            {
                a += c.Arr.Length * 4;
                try
                {
                    H.Move();
                    throw new E1(b);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
                a = a * 31 + 92;
                throw new E2(a + 1);
            }
            catch (E1 e3)
            {
                a += e3.V;
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a += c.Arr.Length * 94;
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 3) == 1)
                {
                    a += c.Null[1];
                }
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                if ((a & 1) == 0)
                {
                    throw new E2(a + 1);
                }
            }
        }
        try
        {
            b ^= a + 97;
            H.Move();
            c.O = null; s = c.O.ToString();
        }
        catch (E1 e2) when (H.Filter(e2.V, 5))
        {
            a += e2.V;
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    H.Move();
                    H.Move();
                    if ((a & 3) != 2)
                    {
                        a += c.Null[1];
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    H.Move();
                    s = H.Mix(s, a + "64");
                    a ^= H.Code(e4);
                }
            }
            if ((b & 7) == 2)
            {
                return ((long)a << 33) ^ b;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move();
        }
        return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int> A2(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m2"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        if ((a & 1) == 1)
        {
            H.ThrowThrough(a);
        }
        a = H.CatchInside(a + 91);
        if ((a & 3) == 0)
        {
            a += c.Arr[(b & 7) + 3];
        }
        if ((a & 3) == 0)
        {
            c.O = null; s = c.O.ToString();
        }
        try
        {
            H.Move(); H.Moved(ref st);
            if ((a & 3) != 3)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                b ^= a + 65;
                H.Move(); H.Moved(ref st);
                a /= a - a;
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                await H.Inline(); st = 1;
                H.Move(); H.Moved(ref st);
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            if ((a & 3) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            c.O = s + "13"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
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
        a = H.CatchInside(a + 91);
        if ((a & 3) == 0)
        {
            a += c.Arr[(b & 7) + 3];
        }
        if ((a & 3) == 0)
        {
            c.O = null; s = c.O.ToString();
        }
        try
        {
            H.Move();
            if ((a & 3) != 3)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 3))
        {
            a += H.Code(e2);
            try
            {
                b ^= a + 65;
                H.Move();
                a /= a - a;
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                H.Move();
                a ^= H.Code(e3);
            }
            if ((a & 3) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            c.O = s + "13"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        H.Move();
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Big> A3(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m3"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        H.Move(); H.Moved(ref st);
        if ((a & 7) == 0)
        {
            throw new E2(a + 1);
        }
        if ((a & 1) == 0)
        {
            H.ThrowThrough(a);
        }
        for (int i1 = 0; i1 < 3; i1++)
        {
            c.X += a + 32;
        }
        try
        {
            try
            {
                c.O = s + "27"; s = c.O + "o";
                H.Throw(a);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                try
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 7) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                }
                await Task.Yield(); st = 1;
            }
            a /= a - a;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            for (int i3 = 0; i3 < 2; i3++)
            {
                a += c.Arr.Length * 83;
            }
            try
            {
                a += c.Arr.Length * 40;
                await Task.Yield(); st = 1;
                if ((a & 3) != 3)
                {
                    a += int.Parse("x");
                }
            }
            finally
            {
                if ((a & 7) == 0)
                {
                    a += int.Parse("x");
                }
                a = H.CatchInside(a + 43);
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S3(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m3";
        H.Move();
        if ((a & 7) == 0)
        {
            throw new E2(a + 1);
        }
        if ((a & 1) == 0)
        {
            H.ThrowThrough(a);
        }
        for (int i1 = 0; i1 < 3; i1++)
        {
            c.X += a + 32;
        }
        try
        {
            try
            {
                c.O = s + "27"; s = c.O + "o";
                H.Throw(a);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 7) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                }
            }
            a /= a - a;
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            for (int i3 = 0; i3 < 2; i3++)
            {
                a += c.Arr.Length * 83;
            }
            try
            {
                a += c.Arr.Length * 40;
                if ((a & 3) != 3)
                {
                    a += int.Parse("x");
                }
            }
            finally
            {
                if ((a & 7) == 0)
                {
                    a += int.Parse("x");
                }
                a = H.CatchInside(a + 43);
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<string> A4(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m4"; int st = 0;
        await Task.Yield(); st = 1;
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((b & 7) == 4)
            {
                H.Hit(st); return H.Mix(s, a + "," + b);
            }
            s = H.Mix(s, a + "73");
        }
        b ^= a + 92;
        if ((a & 1) == 1)
        {
            s = (string)(object)c;
        }
        try
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                H.Move(); H.Moved(ref st);
            }
            try
            {
                try
                {
                    if ((a & 3) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move(); H.Moved(ref st);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    if ((b & 7) == 5)
                    {
                        H.Hit(st); return H.Mix(s, a + "," + b);
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    throw new E1(b);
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
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    if ((a & 3) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a += c.Arr.Length * 59;
                H.ThrowThrough(a);
            }
            finally
            {
                a += c.Arr.Length * 65;
                if ((a & 3) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                a = a * 31 + 73;
            }
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 4))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 3) == 0)
            {
                a += int.Parse("x");
            }
            if ((a & 3) == 0)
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
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((b & 7) == 4)
            {
                return H.Mix(s, a + "," + b);
            }
            s = H.Mix(s, a + "73");
        }
        b ^= a + 92;
        if ((a & 1) == 1)
        {
            s = (string)(object)c;
        }
        try
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                H.Move();
            }
            try
            {
                try
                {
                    if ((a & 3) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move();
                }
                finally
                {
                    H.Move();
                }
                try
                {
                    if ((b & 7) == 5)
                    {
                        return H.Mix(s, a + "," + b);
                    }
                    H.Move();
                    H.Move();
                    throw new E1(b);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                a += c.Arr.Length * 59;
                H.ThrowThrough(a);
            }
            finally
            {
                a += c.Arr.Length * 65;
                if ((a & 3) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                a = a * 31 + 73;
            }
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 4))
        {
            a += H.Code(e2);
            if ((a & 3) == 0)
            {
                a += int.Parse("x");
            }
            if ((a & 3) == 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<object> A5(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m5"; int st = 0;
        await H.Inline(); st = 1;
        try
        {
            try
            {
                H.Move(); H.Moved(ref st);
                await Task.Yield(); st = 1;
                H.Move(); H.Moved(ref st);
                a /= a - a;
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                c.X += a + 41;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                for (int i1 = 0; i1 < 2; i1++)
                {
                    await Task.Yield(); st = 1;
                    if ((a & 3) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    c.O = s + "47"; s = c.O + "o";
                }
                a ^= H.Code(e3);
            }
            finally
            {
                a += c.Arr.Length * 62;
            }
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2) when (H.Filter(e2.V, 4))
        {
            H.Caught(ref st); a += e2.V;
            c.X += a + 60;
            try
            {
                H.Move(); H.Moved(ref st);
                a = a * 31 + 92;
                c.X += a + 25;
                c.O = null; s = c.O.ToString();
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.ThrowThrough(a);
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
                    a += c.Arr.Length * 20;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            try
            {
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                await Task.Yield(); st = 1;
                if ((a & 3) != 3)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 7) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move(); H.Moved(ref st);
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                if ((a & 7) == 1)
                {
                    throw new E1(b);
                }
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            c.X += a + 40;
        }
        s = H.Mix(s, a + "28");
        try
        {
            try
            {
                if ((a & 7) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                await H.Inline(); st = 1;
                H.Throw(a);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                a = H.CatchInside(a + 97);
                if ((a & 3) == 1)
                {
                    a += int.Parse("x");
                }
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 7) == 1)
            {
                throw new E1(b);
            }
            if ((a & 7) == 0)
            {
                a /= a - a;
            }
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 7) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static object S5(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m5";
        try
        {
            try
            {
                H.Move();
                H.Move();
                a /= a - a;
            }
            catch (E1 e3)
            {
                a += e3.V;
                c.X += a + 41;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                for (int i1 = 0; i1 < 2; i1++)
                {
                    if ((a & 3) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    c.O = s + "47"; s = c.O + "o";
                }
                a ^= H.Code(e3);
            }
            finally
            {
                a += c.Arr.Length * 62;
            }
            H.Move();
            H.Move();
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2) when (H.Filter(e2.V, 4))
        {
            a += e2.V;
            c.X += a + 60;
            try
            {
                H.Move();
                a = a * 31 + 92;
                c.X += a + 25;
                c.O = null; s = c.O.ToString();
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 3))
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    H.Move();
                    H.ThrowThrough(a);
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
                    a += c.Arr.Length * 20;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            try
            {
                H.Move();
                H.Move();
                if ((a & 3) != 3)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                if ((a & 7) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move();
                    if ((a & 1) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move();
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    a ^= H.Code(e4);
                }
                if ((a & 7) == 1)
                {
                    throw new E1(b);
                }
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 3))
        {
            a += H.Code(e2);
            a ^= H.Code(e2);
        }
        finally
        {
            c.X += a + 40;
        }
        s = H.Mix(s, a + "28");
        try
        {
            try
            {
                if ((a & 7) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                H.Throw(a);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                a += H.Code(e3);
                a ^= H.Code(e3);
            }
            finally
            {
                a = H.CatchInside(a + 97);
                if ((a & 3) == 1)
                {
                    a += int.Parse("x");
                }
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move();
                    H.Move();
                }
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 3))
        {
            a += H.Code(e2);
            if ((a & 7) == 1)
            {
                throw new E1(b);
            }
            if ((a & 7) == 0)
            {
                a /= a - a;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 7) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A6<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m6"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            s = H.Mix(s, a + "42");
            if ((a & 7) == 0)
            {
                s = (string)(object)c;
            }
            if ((a & 1) == 1)
            {
                a += int.Parse("x");
            }
            H.ThrowThrough(a);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 5))
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                if ((a & 7) == 0)
                {
                    H.ThrowThrough(a);
                }
                try
                {
                    b ^= a + 71;
                    c.X += a + 40;
                    await H.Inline(); st = 1;
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a ^= H.Code(e4);
                }
                H.Throw(a);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                if ((a & 7) == 0)
                {
                    throw new E2(a + 1);
                }
                for (int i1 = 0; i1 < 3; i1++)
                {
                    c.X += a + 10;
                }
            }
            a ^= H.Code(e2);
        }
        c.O = s + "65"; s = c.O + "o";
        try
        {
            await Task.Yield(); st = 1;
            for (int i2 = 0; i2 < 2; i2++)
            {
                try
                {
                    s = H.Mix(s, a + "44");
                    H.Move(); H.Moved(ref st);
                    c.O = s + "73"; s = c.O + "o";
                    throw new E2(a + 1);
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    if ((b & 7) == 5)
                    {
                        H.Hit(st); return x;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    b ^= a + 42;
                    a = H.CatchInside(a + 51);
                }
                s = H.Mix(s, a + "30");
                await H.Inline(); st = 1;
            }
            try
            {
                a = a * 31 + 54;
                for (int i3 = 0; i3 < 2; i3++)
                {
                    a = H.CatchInside(a + 13);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                throw new E2(a + 1);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                await Task.Yield(); st = 1;
                if ((a & 3) == 0)
                {
                    a /= a - a;
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            a += c.Null[1];
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    H.Move(); H.Moved(ref st);
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                if ((a & 3) != 3)
                {
                    s = (string)(object)c;
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await H.Inline(); st = 1;
                a = H.CatchInside(a + 73);
                b ^= a + 4;
                a ^= H.Code(e3);
            }
            b ^= a + 67;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                H.Move(); H.Moved(ref st);
                try
                {
                    await H.Inline(); st = 1;
                    await Task.Yield(); st = 1;
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    if ((b & 7) == 3)
                    {
                        H.Hit(st); return x;
                    }
                    if ((a & 1) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    a ^= H.Code(e4);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
                if ((a & 7) == 1)
                {
                    throw new E1(b);
                }
                a ^= H.Code(e3);
            }
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            s = H.Mix(s, a + "12");
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 1) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            s = H.Mix(s, a + "5");
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S6<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m6";
        try
        {
            s = H.Mix(s, a + "42");
            if ((a & 7) == 0)
            {
                s = (string)(object)c;
            }
            if ((a & 1) == 1)
            {
                a += int.Parse("x");
            }
            H.ThrowThrough(a);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 5))
        {
            a += H.Code(e2);
            try
            {
                if ((a & 7) == 0)
                {
                    H.ThrowThrough(a);
                }
                try
                {
                    b ^= a + 71;
                    c.X += a + 40;
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    a += e4.V;
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a ^= H.Code(e4);
                }
                H.Throw(a);
            }
            finally
            {
                H.Move();
                if ((a & 7) == 0)
                {
                    throw new E2(a + 1);
                }
                for (int i1 = 0; i1 < 3; i1++)
                {
                    c.X += a + 10;
                }
            }
            a ^= H.Code(e2);
        }
        c.O = s + "65"; s = c.O + "o";
        try
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                try
                {
                    s = H.Mix(s, a + "44");
                    H.Move();
                    c.O = s + "73"; s = c.O + "o";
                    throw new E2(a + 1);
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    a += e4.V;
                    H.Move();
                    if ((b & 7) == 5)
                    {
                        return x;
                    }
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
                    b ^= a + 42;
                    a = H.CatchInside(a + 51);
                }
                s = H.Mix(s, a + "30");
            }
            try
            {
                a = a * 31 + 54;
                for (int i3 = 0; i3 < 2; i3++)
                {
                    a = H.CatchInside(a + 13);
                    H.Move();
                    H.Move();
                }
                throw new E2(a + 1);
            }
            catch (E1 e3)
            {
                a += e3.V;
                if ((a & 3) == 0)
                {
                    a /= a - a;
                }
                H.Move();
                a ^= H.Code(e3);
            }
            a += c.Null[1];
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            try
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    H.Move();
                }
                if ((a & 3) != 3)
                {
                    s = (string)(object)c;
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                H.Move();
                H.Move();
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a = H.CatchInside(a + 73);
                b ^= a + 4;
                a ^= H.Code(e3);
            }
            b ^= a + 67;
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                H.Move();
                try
                {
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    if ((b & 7) == 3)
                    {
                        return x;
                    }
                    if ((a & 1) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    a ^= H.Code(e4);
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
                if ((a & 7) == 1)
                {
                    throw new E1(b);
                }
                a ^= H.Code(e3);
            }
            s = H.Mix(s, a + "12");
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 1) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            s = H.Mix(s, a + "5");
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<double> A7(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m7"; int st = 0;
        try
        {
            try
            {
                if ((b & 7) == 2)
                {
                    H.Hit(st); return a * 0.5 + b;
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                await H.Inline(); st = 1;
                a += c.Null[1];
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                await Task.Yield(); st = 1;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 6))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                try
                {
                    a = H.CatchInside(a + 52);
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    s = (string)(object)c;
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    s = H.Mix(s, a + "71");
                }
            }
            if ((b & 7) == 3)
            {
                H.Hit(st); return a * 0.5 + b;
            }
            if ((a & 3) == 0)
            {
                a += int.Parse("x");
            }
            if ((a & 3) != 2)
            {
                H.ThrowDeep(b, 3);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 5))
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 3) == 0)
            {
                s = (string)(object)c;
            }
            await H.Inline(); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            c.X += a + 98;
            a ^= H.Code(e2);
        }
        if ((a & 3) == 0)
        {
            a += c.Arr[(b & 7) + 3];
        }
        try
        {
            s = H.Mix(s, a + "32");
            if ((b & 7) == 2)
            {
                H.Hit(st); return a * 0.5 + b;
            }
            a = H.CatchInside(a + 41);
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            b ^= a + 91;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static double S7(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m7";
        try
        {
            try
            {
                if ((b & 7) == 2)
                {
                    return a * 0.5 + b;
                }
                a += c.Null[1];
            }
            catch (E1 e3)
            {
                a += e3.V;
                H.Move();
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 6))
            {
                a += H.Code(e3);
                H.Move();
                try
                {
                    a = H.CatchInside(a + 52);
                    H.Move();
                    s = (string)(object)c;
                }
                finally
                {
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    s = H.Mix(s, a + "71");
                }
            }
            if ((b & 7) == 3)
            {
                return a * 0.5 + b;
            }
            if ((a & 3) == 0)
            {
                a += int.Parse("x");
            }
            if ((a & 3) != 2)
            {
                H.ThrowDeep(b, 3);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 5))
        {
            a += e2.V;
            if ((a & 3) == 0)
            {
                s = (string)(object)c;
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            c.X += a + 98;
            a ^= H.Code(e2);
        }
        if ((a & 3) == 0)
        {
            a += c.Arr[(b & 7) + 3];
        }
        try
        {
            s = H.Mix(s, a + "32");
            if ((b & 7) == 2)
            {
                return a * 0.5 + b;
            }
            a = H.CatchInside(a + 41);
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            a += e2.V;
            b ^= a + 91;
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a ^= H.Code(e2);
        }
        H.Move();
        return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Big> A8(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m8"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        await Task.Yield(); st = 1;
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((b & 7) == 6)
            {
                H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
            }
            H.Move(); H.Moved(ref st);
            if ((a & 7) == 1)
            {
                H.Throw(a);
            }
        }
        if ((a & 3) == 1)
        {
            throw new E2(a + 1);
        }
        try
        {
            if ((a & 7) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            if ((a & 3) != 1)
            {
                H.Throw(a);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 1) == 0)
            {
                a += int.Parse("x");
            }
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                if ((a & 3) == 1)
                {
                    a /= a - a;
                }
                H.Move(); H.Moved(ref st);
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S8(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m8";
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((b & 7) == 6)
            {
                return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
            }
            H.Move();
            if ((a & 7) == 1)
            {
                H.Throw(a);
            }
        }
        if ((a & 3) == 1)
        {
            throw new E2(a + 1);
        }
        try
        {
            if ((a & 7) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            if ((a & 3) != 1)
            {
                H.Throw(a);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            if ((a & 1) == 0)
            {
                a += int.Parse("x");
            }
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                if ((a & 3) == 1)
                {
                    a /= a - a;
                }
                H.Move();
            }
        }
        H.Move();
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Guid> A9(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m9"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        a += c.Arr.Length * 51;
        H.Move(); H.Moved(ref st);
        try
        {
            a = a * 31 + 56;
            H.ThrowThrough(a);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                a = a * 31 + 77;
                H.Move(); H.Moved(ref st);
                if ((a & 1) == 1)
                {
                    a += c.Null[1];
                }
                a += c.Null[1];
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 6))
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                await Task.Yield(); st = 1;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 3) != 2)
                    {
                        throw new E2(a + 1);
                    }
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
                    c.X += a + 90;
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    a += c.Arr.Length * 94;
                    a += c.Arr.Length * 3;
                }
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Guid S9(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m9";
        a += c.Arr.Length * 51;
        H.Move();
        try
        {
            a = a * 31 + 56;
            H.ThrowThrough(a);
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                a = a * 31 + 77;
                H.Move();
                if ((a & 1) == 1)
                {
                    a += c.Null[1];
                }
                a += c.Null[1];
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 6))
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    a ^= H.Code(e4);
                }
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move();
                    H.Move();
                    if ((a & 3) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 3) != 2)
                    {
                        throw new E2(a + 1);
                    }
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
                    c.X += a + 90;
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    a += c.Arr.Length * 94;
                    a += c.Arr.Length * 3;
                }
                H.Move();
                H.Move();
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A10<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m10"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            try
            {
                try
                {
                    a += c.Arr.Length * 38;
                    if ((a & 7) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move(); H.Moved(ref st);
                    H.ThrowThrough(a);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 1)
                    {
                        throw new E1(b);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 12;
                    a ^= H.Code(e4);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                for (int i1 = 0; i1 < 2; i1++)
                {
                    s = H.Mix(s, a + "4");
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                }
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            a = a * 31 + 71;
            await H.Inline(); st = 1;
            throw new E1(b);
        }
        finally
        {
            if ((a & 3) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        a = H.CatchInside(a + 83);
        try
        {
            if ((b & 7) == 2)
            {
                H.Hit(st); return x;
            }
            a += c.Arr[(b & 7) + 3];
        }
        finally
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                if ((a & 1) == 1)
                {
                    H.Throw(a);
                }
                await Task.Yield(); st = 1;
            }
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 0)
                    {
                        a /= a - a;
                    }
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 7) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a ^= H.Code(e4);
                }
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a = a * 31 + 64;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                a += c.Arr.Length * 67;
                a += c.Arr.Length * 50;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
        }
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S10<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m10";
        H.Move();
        try
        {
            try
            {
                try
                {
                    a += c.Arr.Length * 38;
                    if ((a & 7) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move();
                    H.ThrowThrough(a);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    if ((a & 7) == 1)
                    {
                        throw new E1(b);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    a += c.Arr.Length * 12;
                    a ^= H.Code(e4);
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                for (int i1 = 0; i1 < 2; i1++)
                {
                    s = H.Mix(s, a + "4");
                }
                a ^= H.Code(e3);
            }
            a = a * 31 + 71;
            throw new E1(b);
        }
        finally
        {
            if ((a & 3) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        a = H.CatchInside(a + 83);
        try
        {
            if ((b & 7) == 2)
            {
                return x;
            }
            a += c.Arr[(b & 7) + 3];
        }
        finally
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                if ((a & 1) == 1)
                {
                    H.Throw(a);
                }
            }
            try
            {
                try
                {
                    H.Move();
                    H.Move();
                    if ((a & 3) == 0)
                    {
                        a /= a - a;
                    }
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 7) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a ^= H.Code(e4);
                }
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                try
                {
                    H.Move();
                    if ((a & 7) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                a = a * 31 + 64;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 2))
            {
                a += H.Code(e3);
                a += c.Arr.Length * 67;
                a += c.Arr.Length * 50;
                H.Move();
                a ^= H.Code(e3);
            }
        }
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<decimal> A11(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m11"; int st = 0;
        try
        {
            if ((a & 1) == 1)
            {
                throw new E1(b);
            }
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += int.Parse("x");
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        a += c.Null[1];
                    }
                    s = H.Mix(s, a + "67");
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                }
                a = a * 31 + 33;
                s = (string)(object)c;
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 3) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                try
                {
                    a += c.Arr.Length * 95;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                finally
                {
                    await H.Inline(); st = 1;
                }
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                b ^= a + 30;
            }
            for (int i3 = 0; i3 < 2; i3++)
            {
                if ((a & 3) == 0)
                {
                    throw new E1(b);
                }
                c.O = s + "54"; s = c.O + "o";
            }
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 3) == 1)
            {
                throw new E2(a + 1);
            }
        }
        for (int i4 = 0; i4 < 2; i4++)
        {
            H.Move(); H.Moved(ref st);
        }
        await Task.Yield(); st = 1;
        await Task.Yield(); st = 1;
        try
        {
            a = H.CatchInside(a + 53);
            try
            {
                H.Move(); H.Moved(ref st);
                a /= a - a;
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    if ((a & 7) == 1)
                    {
                        a += int.Parse("x");
                    }
                    if ((b & 7) == 1)
                    {
                        H.Hit(st); return a * 1.5m;
                    }
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            try
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    if ((a & 7) == 1)
                    {
                        a += c.Null[1];
                    }
                    if ((a & 1) == 0)
                    {
                        a += c.Null[1];
                    }
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    a = H.CatchInside(a + 26);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 6))
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                if ((a & 7) == 0)
                {
                    throw new E2(a + 1);
                }
                if ((a & 7) == 0)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                for (int i6 = 0; i6 < 2; i6++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
                if ((a & 1) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i7 = 0; i7 < 3; i7++)
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                }
                H.Move(); H.Moved(ref st);
            }
            c.O = null; s = c.O.ToString();
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 3) == 0)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move(); H.Moved(ref st);
            await Task.Yield(); st = 1;
            s = H.Mix(s, a + "19");
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a * 1.5m;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static decimal S11(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m11";
        try
        {
            if ((a & 1) == 1)
            {
                throw new E1(b);
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
                }
                try
                {
                    H.Move();
                    a += int.Parse("x");
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        a += c.Null[1];
                    }
                    s = H.Mix(s, a + "67");
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                a = a * 31 + 33;
                s = (string)(object)c;
            }
            catch (E1 e3)
            {
                a += e3.V;
                if ((a & 3) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                try
                {
                    a += c.Arr.Length * 95;
                    H.Move();
                    H.Move();
                }
                finally
                {
                }
                a ^= H.Code(e3);
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                b ^= a + 30;
            }
            for (int i3 = 0; i3 < 2; i3++)
            {
                if ((a & 3) == 0)
                {
                    throw new E1(b);
                }
                c.O = s + "54"; s = c.O + "o";
            }
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 3) == 1)
            {
                throw new E2(a + 1);
            }
        }
        for (int i4 = 0; i4 < 2; i4++)
        {
            H.Move();
        }
        try
        {
            a = H.CatchInside(a + 53);
            try
            {
                H.Move();
                a /= a - a;
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    if ((a & 7) == 1)
                    {
                        a += int.Parse("x");
                    }
                    if ((b & 7) == 1)
                    {
                        return a * 1.5m;
                    }
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            try
            {
                for (int i5 = 0; i5 < 2; i5++)
                {
                    H.Move();
                }
                try
                {
                    if ((a & 7) == 1)
                    {
                        a += c.Null[1];
                    }
                    if ((a & 1) == 0)
                    {
                        a += c.Null[1];
                    }
                    throw new E2(a + 1);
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
                    a ^= H.Code(e4);
                }
                finally
                {
                    a = H.CatchInside(a + 26);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 6))
            {
                a += e3.V;
                H.Move();
                if ((a & 7) == 0)
                {
                    throw new E2(a + 1);
                }
                if ((a & 7) == 0)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                for (int i6 = 0; i6 < 2; i6++)
                {
                    H.Move();
                    H.Move();
                    H.Move();
                }
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
                if ((a & 1) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i7 = 0; i7 < 3; i7++)
                {
                    H.Move();
                }
                H.Move();
            }
            c.O = null; s = c.O.ToString();
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((a & 3) == 0)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move();
            s = H.Mix(s, a + "19");
        }
        H.Move();
        return a * 1.5m;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<double> A24(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m24"; int st = 0;
        await H.Inline(); st = 1;
        if ((a & 3) == 1)
        {
            a += int.Parse("x");
        }
        s = H.Mix(s, H.Show(await Q.A18(c, b + 3))); st = 1;
        b ^= a + 89;
        try
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            if ((a & 7) == 0)
            {
                H.ThrowDeep(b, 3);
            }
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((a & 7) == 0)
                {
                    H.Throw(a);
                }
                if ((a & 1) == 1)
                {
                    H.Throw(a);
                }
                if ((a & 1) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            s = (string)(object)c;
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 5))
        {
            H.Caught(ref st); a += H.Code(e2);
            c.X += a + 64;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static double S24(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m24";
        if ((a & 3) == 1)
        {
            a += int.Parse("x");
        }
        s = H.Mix(s, H.Show(Q.S18(c, b + 3)));
        b ^= a + 89;
        try
        {
            if ((a & 7) == 0)
            {
                H.ThrowDeep(b, 3);
            }
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((a & 7) == 0)
                {
                    H.Throw(a);
                }
                if ((a & 1) == 1)
                {
                    H.Throw(a);
                }
                if ((a & 1) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            s = (string)(object)c;
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 5))
        {
            a += H.Code(e2);
            c.X += a + 64;
            a ^= H.Code(e2);
        }
        H.Move();
        return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Big> A25(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m25"; int st = 0;
        await Task.Yield(); st = 1;
        if ((b & 7) == 7)
        {
            H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
        }
        H.Move(); H.Moved(ref st);
        for (int i1 = 0; i1 < 2; i1++)
        {
            await H.Inline(); st = 1;
            await Task.Yield(); st = 1;
            b ^= a + 60;
        }
        try
        {
            c.O = s + "67"; s = c.O + "o";
            a = H.CatchInside(a + 58);
            throw new E2(a + 1);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            s = H.Mix(s, H.Show(await Q.A23(c, b))); st = 1;
            if ((b & 3) == 2)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S25(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m25";
        if ((b & 7) == 7)
        {
            return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
        }
        H.Move();
        for (int i1 = 0; i1 < 2; i1++)
        {
            b ^= a + 60;
        }
        try
        {
            c.O = s + "67"; s = c.O + "o";
            a = H.CatchInside(a + 58);
            throw new E2(a + 1);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            s = H.Mix(s, H.Show(Q.S23(c, b)));
            if ((b & 3) == 2)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<int> A26(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m26"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            a += c.Arr.Length * 89;
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    c.O = s + "39"; s = c.O + "o";
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    s = (string)(object)c;
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    b ^= a + 20;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                c.O = s + "61"; s = c.O + "o";
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    a += int.Parse("x");
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 98;
                    if ((a & 3) != 3)
                    {
                        H.ThrowThrough(a);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    b ^= a + 82;
                    a ^= H.Code(e4);
                }
                finally
                {
                    {
                        var c2 = new Ctx { X = c.X }; var t = P.A1(c2, a); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                if ((a & 3) == 0)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            s = H.Mix(s, a + "65");
        }
        finally
        {
            b ^= a + 18;
            await Task.Yield(); st = 1;
            try
            {
                try
                {
                    s = H.Mix(s, a + "31");
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                {
                    var c2 = new Ctx { X = c.X }; var t = P.A0(c2, b); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                a /= a - a;
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    await Task.Yield(); st = 1;
                    if ((a & 3) != 3)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    c.X += a + 94;
                }
                await H.Inline(); st = 1;
                b ^= a + 94;
                a ^= H.Code(e3);
            }
            finally
            {
                a += c.Arr.Length * 45;
                a = a * 31 + 96;
                try
                {
                    H.Move(); H.Moved(ref st);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
            }
        }
        if ((a & 7) == 0)
        {
            c.O = null; s = c.O.ToString();
        }
        H.Move(); H.Moved(ref st);
        try
        {
            await Task.Yield(); st = 1;
            if ((b & 7) == 5)
            {
                H.Hit(st); return a ^ b;
            }
            s = H.Mix(s, a + "34");
            a += c.Null[1];
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                await Task.Yield(); st = 1;
                H.Throw(a);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    await H.Inline(); st = 1;
                    if ((a & 1) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    H.Move(); H.Moved(ref st);
                    H.ThrowDeep(b, 3);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    c.O = s + "20"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a ^= H.Code(e4);
                }
                try
                {
                    a = a * 31 + 42;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    c.O = s + "47"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            if ((b & 3) == 0)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S26(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m26";
        try
        {
            a += c.Arr.Length * 89;
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
                    c.O = s + "39"; s = c.O + "o";
                }
                try
                {
                    H.Move();
                    H.Move();
                    s = (string)(object)c;
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    b ^= a + 20;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                c.O = s + "61"; s = c.O + "o";
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    a += int.Parse("x");
                }
                try
                {
                    H.Move();
                    a += c.Arr.Length * 98;
                    if ((a & 3) != 3)
                    {
                        H.ThrowThrough(a);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    a += H.Code(e4);
                    H.Move();
                    b ^= a + 82;
                    a ^= H.Code(e4);
                }
                finally
                {
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(P.S1(c2, a))); c.X ^= c2.X;
                    }
                    H.Move();
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                if ((a & 3) == 0)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            s = H.Mix(s, a + "65");
        }
        finally
        {
            b ^= a + 18;
            try
            {
                try
                {
                    s = H.Mix(s, a + "31");
                    H.Move();
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move();
                    H.Move();
                }
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(P.S0(c2, b))); c.X ^= c2.X;
                }
                a /= a - a;
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    if ((a & 3) != 3)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                finally
                {
                    H.Move();
                    H.Move();
                    c.X += a + 94;
                }
                b ^= a + 94;
                a ^= H.Code(e3);
            }
            finally
            {
                a += c.Arr.Length * 45;
                a = a * 31 + 96;
                try
                {
                    H.Move();
                }
                finally
                {
                    H.Move();
                    H.Move();
                }
            }
        }
        if ((a & 7) == 0)
        {
            c.O = null; s = c.O.ToString();
        }
        H.Move();
        try
        {
            if ((b & 7) == 5)
            {
                return a ^ b;
            }
            s = H.Mix(s, a + "34");
            a += c.Null[1];
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            a += H.Code(e2);
            try
            {
                H.Throw(a);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 2))
            {
                a += H.Code(e3);
                try
                {
                    if ((a & 1) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    H.Move();
                    H.ThrowDeep(b, 3);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    a += H.Code(e4);
                    c.O = s + "20"; s = c.O + "o";
                    H.Move();
                    if ((a & 7) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a ^= H.Code(e4);
                }
                try
                {
                    a = a * 31 + 42;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    c.O = s + "47"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            if ((b & 3) == 0)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Big> A27(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m27"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        c.X += a + 91;
        b ^= a + 38;
        try
        {
            a = a * 31 + 18;
            s = H.Mix(s, H.Show(await P.A6(c, a * 31 + 7, a))); st = 1;
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                H.Move(); H.Moved(ref st);
                try
                {
                    if ((a & 3) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await P.A6(c, s.Length + a, a))); st = 1;
                    a ^= H.Code(e4);
                }
                try
                {
                    a += c.Arr.Length * 23;
                    H.Move(); H.Moved(ref st);
                    a += int.Parse("x");
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    b ^= a + 41;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 3) != 0)
                {
                    H.Throw(a);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    if ((a & 1) == 0)
                    {
                        a /= a - a;
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((b & 3) == 2)
                    {
                        throw;
                    }
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 5;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a = H.CatchInside(a + 55);
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 5))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((b & 7) == 3)
            {
                H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
            }
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            await H.Inline(); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S27(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m27";
        c.X += a + 91;
        b ^= a + 38;
        try
        {
            a = a * 31 + 18;
            s = H.Mix(s, H.Show(P.S6(c, a * 31 + 7, a)));
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            try
            {
                H.Move();
                try
                {
                    if ((a & 3) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move();
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    s = H.Mix(s, H.Show(P.S6(c, s.Length + a, a)));
                    a ^= H.Code(e4);
                }
                try
                {
                    a += c.Arr.Length * 23;
                    H.Move();
                    a += int.Parse("x");
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    b ^= a + 41;
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    H.Move();
                }
                if ((a & 3) != 0)
                {
                    H.Throw(a);
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    if ((a & 1) == 0)
                    {
                        a /= a - a;
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    a += e4.V;
                    if ((b & 3) == 2)
                    {
                        throw;
                    }
                    H.Move();
                    a = a * 31 + 5;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a = H.CatchInside(a + 55);
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 5))
        {
            a += H.Code(e2);
            if ((b & 7) == 3)
            {
                return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
            }
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Guid> A28(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m28"; int st = 0;
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        for (int i1 = 0; i1 < 3; i1++)
        {
            try
            {
                H.Move(); H.Moved(ref st);
                s = (string)(object)c;
            }
            catch (E1 e3) when (H.Filter(e3.V, 6))
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                try
                {
                    if ((a & 1) == 0)
                    {
                        a += c.Null[1];
                    }
                    await Task.Yield(); st = 1;
                    s = (string)(object)c;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a = a * 31 + 4;
                    b ^= a + 21;
                    b ^= a + 25;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a += c.Null[1];
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
        }
        a = H.CatchInside(a + 82);
        c.O = s + "41"; s = c.O + "o";
        try
        {
            c.X += a + 6;
            try
            {
                if ((a & 3) == 1)
                {
                    throw new E2(a + 1);
                }
                {
                    var c2 = new Ctx { X = c.X }; var t = P.A0(c2, s.Length + a); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                c.O = null; s = c.O.ToString();
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 3) == 1)
                {
                    throw new E1(b);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 0)
                    {
                        a += c.Null[1];
                    }
                    H.Move(); H.Moved(ref st);
                }
                b ^= a + 25;
                if ((a & 3) == 0)
                {
                    s = (string)(object)c;
                }
            }
            a = a * 31 + 87;
            if ((a & 3) != 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    s = H.Mix(s, a + "23");
                    throw new E1(b);
                }
                finally
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                await Task.Yield(); st = 1;
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Guid S28(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m28";
        H.Move();
        for (int i1 = 0; i1 < 3; i1++)
        {
            try
            {
                H.Move();
                s = (string)(object)c;
            }
            catch (E1 e3) when (H.Filter(e3.V, 6))
            {
                a += e3.V;
                H.Move();
                try
                {
                    if ((a & 1) == 0)
                    {
                        a += c.Null[1];
                    }
                    s = (string)(object)c;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a = a * 31 + 4;
                    b ^= a + 21;
                    b ^= a + 25;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                H.Move();
                try
                {
                    H.Move();
                    H.Move();
                    a += c.Null[1];
                }
                finally
                {
                    H.Move();
                }
                a ^= H.Code(e3);
            }
        }
        a = H.CatchInside(a + 82);
        c.O = s + "41"; s = c.O + "o";
        try
        {
            c.X += a + 6;
            try
            {
                if ((a & 3) == 1)
                {
                    throw new E2(a + 1);
                }
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(P.S0(c2, s.Length + a))); c.X ^= c2.X;
                }
                c.O = null; s = c.O.ToString();
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 3) == 1)
                {
                    throw new E1(b);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move();
                    if ((a & 7) == 0)
                    {
                        a += c.Null[1];
                    }
                    H.Move();
                }
                b ^= a + 25;
                if ((a & 3) == 0)
                {
                    s = (string)(object)c;
                }
            }
            a = a * 31 + 87;
            if ((a & 3) != 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    s = H.Mix(s, a + "23");
                    throw new E1(b);
                }
                finally
                {
                    H.Move();
                }
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A29<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m29"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            await H.Inline(); st = 1;
            if ((b & 7) == 3)
            {
                H.Hit(st); return x;
            }
            a += c.Null[1];
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        finally
        {
            c.X += a + 15;
            H.Move(); H.Moved(ref st);
        }
        a = H.CatchInside(a + 13);
        try
        {
            if ((a & 3) == 1)
            {
                s = (string)(object)c;
            }
            s = H.Mix(s, H.Show(await Q.A12(c, a, (object)s))); st = 1;
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            a = a * 31 + 81;
            try
            {
                a += c.Arr.Length * 85;
                if ((a & 3) != 1)
                {
                    H.Throw(a);
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                c.X += a + 91;
                try
                {
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await P.A4(c, a * 31 + 7))); st = 1;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 1)
                    {
                        throw new E1(b);
                    }
                }
                finally
                {
                    c.X += a + 3;
                    if ((a & 1) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 5))
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                c.O = s + "76"; s = c.O + "o";
                throw new E1(b);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((b & 7) == 7)
                {
                    H.Hit(st); return x;
                }
                a = H.CatchInside(a + 49);
                a ^= H.Code(e3);
            }
            c.X += a + 66;
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move(); H.Moved(ref st);
            a = H.CatchInside(a + 9);
            for (int i1 = 0; i1 < 3; i1++)
            {
                b ^= a + 57;
                H.Move(); H.Moved(ref st);
                if ((a & 7) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S29<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m29";
        try
        {
            if ((b & 7) == 3)
            {
                return x;
            }
            a += c.Null[1];
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            H.Move();
            a ^= H.Code(e2);
        }
        finally
        {
            c.X += a + 15;
            H.Move();
        }
        a = H.CatchInside(a + 13);
        try
        {
            if ((a & 3) == 1)
            {
                s = (string)(object)c;
            }
            s = H.Mix(s, H.Show(Q.S12(c, a, (object)s)));
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            a += e2.V;
            a = a * 31 + 81;
            try
            {
                a += c.Arr.Length * 85;
                if ((a & 3) != 1)
                {
                    H.Throw(a);
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                c.X += a + 91;
                try
                {
                    H.Move();
                    s = H.Mix(s, H.Show(P.S4(c, a * 31 + 7)));
                    H.Move();
                    if ((a & 3) != 1)
                    {
                        throw new E1(b);
                    }
                }
                finally
                {
                    c.X += a + 3;
                    if ((a & 1) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 5))
        {
            a += H.Code(e2);
            try
            {
                c.O = s + "76"; s = c.O + "o";
                throw new E1(b);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((b & 7) == 7)
                {
                    return x;
                }
                a = H.CatchInside(a + 49);
                a ^= H.Code(e3);
            }
            c.X += a + 66;
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move();
            a = H.CatchInside(a + 9);
            for (int i1 = 0; i1 < 3; i1++)
            {
                b ^= a + 57;
                H.Move();
                if ((a & 7) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<byte> A30(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m30"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            if ((a & 3) == 0)
            {
                H.ThrowThrough(a);
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await H.Inline(); st = 1;
            a ^= H.Code(e2);
        }
        if ((a & 3) == 1)
        {
            a /= a - a;
        }
        try
        {
            s = H.Mix(s, H.Show(await Q.A20(c, b, (s, a)))); st = 1;
            b ^= a + 81;
            try
            {
                c.O = s + "40"; s = c.O + "o";
                try
                {
                    b ^= a + 7;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 1) == 1)
                {
                    throw new E1(b);
                }
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await Q.A12(c, (a & 255) + v, (object)s).ConfigureAwait(false))); st = 1;
                    await Task.Yield(); st = 1;
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Yield(); st = 1;
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    a += c.Null[1];
                }
                a += c.Arr.Length * 95;
                a += c.Arr.Length * 62;
                a ^= H.Code(e3);
            }
            if ((a & 3) != 1)
            {
                H.Throw(a);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 4))
        {
            H.Caught(ref st); a += e2.V;
            await H.Inline(); st = 1;
            try
            {
                a = H.CatchInside(a + 33);
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move(); H.Moved(ref st);
                }
                H.ThrowThrough(a);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 6))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    H.Throw(a);
                }
                a = H.CatchInside(a + 71);
                if ((a & 7) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 7) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            if ((a & 7) == 1)
            {
                s = (string)(object)c;
            }
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "77");
                    H.ThrowDeep(b, 3);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    if ((b & 7) == 1)
                    {
                        H.Hit(st); return (byte)a;
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                if ((a & 1) == 0)
                {
                    a += int.Parse("x");
                }
                H.Move(); H.Moved(ref st);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                for (int i2 = 0; i2 < 2; i2++)
                {
                    b ^= a + 61;
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.ThrowDeep(b, 3);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 7) == 1)
                {
                    a += c.Null[1];
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                H.Move(); H.Moved(ref st);
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static byte S30(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m30";
        try
        {
            if ((a & 3) == 0)
            {
                H.ThrowThrough(a);
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a ^= H.Code(e2);
        }
        if ((a & 3) == 1)
        {
            a /= a - a;
        }
        try
        {
            s = H.Mix(s, H.Show(Q.S20(c, b, (s, a))));
            b ^= a + 81;
            try
            {
                c.O = s + "40"; s = c.O + "o";
                try
                {
                    b ^= a + 7;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                if ((a & 1) == 1)
                {
                    throw new E1(b);
                }
                H.Move();
                try
                {
                    H.Move();
                    s = H.Mix(s, H.Show(Q.S12(c, (a & 255) + v, (object)s)));
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    a += c.Null[1];
                }
                a += c.Arr.Length * 95;
                a += c.Arr.Length * 62;
                a ^= H.Code(e3);
            }
            if ((a & 3) != 1)
            {
                H.Throw(a);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 4))
        {
            a += e2.V;
            try
            {
                a = H.CatchInside(a + 33);
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
                }
                H.ThrowThrough(a);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 6))
            {
                a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    H.Throw(a);
                }
                a = H.CatchInside(a + 71);
                if ((a & 7) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            a += H.Code(e2);
            if ((a & 7) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            if ((a & 7) == 1)
            {
                s = (string)(object)c;
            }
            try
            {
                try
                {
                    H.Move();
                    s = H.Mix(s, a + "77");
                    H.ThrowDeep(b, 3);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((b & 7) == 1)
                    {
                        return (byte)a;
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                if ((a & 1) == 0)
                {
                    a += int.Parse("x");
                }
                H.Move();
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                for (int i2 = 0; i2 < 2; i2++)
                {
                    b ^= a + 61;
                    H.Move();
                }
                try
                {
                    H.Move();
                    H.ThrowDeep(b, 3);
                }
                finally
                {
                    H.Move();
                    H.Move();
                    H.Move();
                }
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 7) == 1)
                {
                    a += c.Null[1];
                }
                H.Move();
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<string>> A31(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m31"; int st = 0;
        await H.Inline(); st = 1;
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((a & 3) == 0)
                {
                    s = (string)(object)c;
                }
                a += c.Arr.Length * 1;
            }
            try
            {
                try
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    {
                        var c2 = new Ctx { X = c.X }; var t = Q.A13(c2, a); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    s = H.Mix(s, H.Show(await P.A6(c, s.Length + a, a))); st = 1;
                    a ^= H.Code(e4);
                }
                c.X += a + 20;
                c.O = s + "68"; s = c.O + "o";
                s = (string)(object)c;
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 6))
            {
                H.Caught(ref st); a += H.Code(e3);
                b ^= a + 30;
                if ((b & 7) == 3)
                {
                    H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
                }
                if ((b & 3) == 3)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            H.Throw(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            a = H.CatchInside(a + 59);
            a += c.Arr.Length * 61;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                if ((a & 1) == 0)
                {
                    a += c.Null[1];
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move(); H.Moved(ref st);
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    H.ThrowThrough(a);
                }
                if ((b & 3) == 3)
                {
                    throw;
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            await H.Inline(); st = 1;
            a ^= H.Code(e2);
        }
        try
        {
            c.O = s + "37"; s = c.O + "o";
            if ((a & 3) != 2)
            {
                H.ThrowDeep(b, 3);
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 6))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    await Task.Yield(); st = 1;
                    s = (string)(object)c;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    b ^= a + 80;
                    a += c.Arr.Length * 76;
                    a ^= H.Code(e4);
                }
                finally
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 28;
                }
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 6))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 1) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            try
            {
                c.X += a + 62;
                H.Throw(a);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.ThrowDeep(b, 3);
                }
                catch (E1 e4) when (H.Filter(e4.V, 6))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    b ^= a + 64;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            H.Move(); H.Moved(ref st);
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                finally
                {
                    a = H.CatchInside(a + 44);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 1)
                    {
                        a += c.Null[1];
                    }
                }
                try
                {
                    a = H.CatchInside(a + 12);
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 7) == 2)
                    {
                        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                    if ((a & 7) == 1)
                    {
                        H.Throw(a);
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            }
            s = (string)(object)c;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        try
        {
            try
            {
                H.Move(); H.Moved(ref st);
                a += int.Parse("x");
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                a = a * 31 + 66;
                try
                {
                    if ((a & 3) == 0)
                    {
                        throw new E1(b);
                    }
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 1)
                    {
                        throw new E1(b);
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            a /= a - a;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            for (int i4 = 0; i4 < 2; i4++)
            {
                a += c.Arr.Length * 35;
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<string> S31(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m31";
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((a & 3) == 0)
                {
                    s = (string)(object)c;
                }
                a += c.Arr.Length * 1;
            }
            try
            {
                try
                {
                    H.Move();
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    a += H.Code(e4);
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Q.S13(c2, a))); c.X ^= c2.X;
                    }
                    s = H.Mix(s, H.Show(P.S6(c, s.Length + a, a)));
                    a ^= H.Code(e4);
                }
                c.X += a + 20;
                c.O = s + "68"; s = c.O + "o";
                s = (string)(object)c;
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 6))
            {
                a += H.Code(e3);
                b ^= a + 30;
                if ((b & 7) == 3)
                {
                    return new Pair<string> { A = H.Mix(s, "p"), B = b };
                }
                if ((b & 3) == 3)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            H.Throw(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            a = H.CatchInside(a + 59);
            a += c.Arr.Length * 61;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                if ((a & 1) == 0)
                {
                    a += c.Null[1];
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move();
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 3))
            {
                a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    H.ThrowThrough(a);
                }
                if ((b & 3) == 3)
                {
                    throw;
                }
                H.Move();
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            c.O = s + "37"; s = c.O + "o";
            if ((a & 3) != 2)
            {
                H.ThrowDeep(b, 3);
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    H.Move();
                    H.Move();
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 6))
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    H.Move();
                    H.Move();
                }
                try
                {
                    s = (string)(object)c;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    b ^= a + 80;
                    a += c.Arr.Length * 76;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    a = a * 31 + 28;
                }
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 6))
        {
            a += H.Code(e2);
            if ((a & 1) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            try
            {
                c.X += a + 62;
                H.Throw(a);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    H.ThrowDeep(b, 3);
                }
                catch (E1 e4) when (H.Filter(e4.V, 6))
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move();
                    H.Move();
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    b ^= a + 64;
                    H.Move();
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            H.Move();
            try
            {
                try
                {
                    H.Move();
                    H.Move();
                }
                finally
                {
                    a = H.CatchInside(a + 44);
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    if ((a & 3) != 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                finally
                {
                    H.Move();
                    if ((a & 7) == 1)
                    {
                        a += c.Null[1];
                    }
                }
                try
                {
                    a = H.CatchInside(a + 12);
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((b & 7) == 2)
                    {
                        return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                    if ((a & 7) == 1)
                    {
                        H.Throw(a);
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
            }
            s = (string)(object)c;
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        H.Move();
        try
        {
            try
            {
                H.Move();
                a += int.Parse("x");
            }
            catch (E1 e3)
            {
                a += e3.V;
                a = a * 31 + 66;
                try
                {
                    if ((a & 3) == 0)
                    {
                        throw new E1(b);
                    }
                    H.Move();
                    if ((a & 3) != 1)
                    {
                        throw new E1(b);
                    }
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a ^= H.Code(e3);
            }
            a /= a - a;
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            for (int i4 = 0; i4 < 2; i4++)
            {
                a += c.Arr.Length * 35;
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
}
