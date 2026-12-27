using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading; using System.Threading.Tasks;
class Slot0 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A0(c, v, "g" + v)); public override string GoS(Ctx c, int v) => H.Show(P.S0(c, v, "g" + v)); }
class Slot1 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A1(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S1(c, v)); }
class Slot2 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A2(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S2(c, v)); }
class Slot3 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A3(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S3(c, v)); }
class Slot4 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A4(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S4(c, v)); }
class Slot5 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A5(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S5(c, v)); }
class Slot6 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A6(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S6(c, v)); }
class Slot7 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A7(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S7(c, v)); }
class Slot8 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A8(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S8(c, v)); }
class Slot9 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A9(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S9(c, v)); }
class Slot10 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A10(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S10(c, v)); }
class Slot11 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A11(c, v, "g" + v)); public override string GoS(Ctx c, int v) => H.Show(P.S11(c, v, "g" + v)); }
class Slot12 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A12(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S12(c, v)); }
class Slot13 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A13(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S13(c, v)); }
class Slot14 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A14(c, v, "g" + v)); public override string GoS(Ctx c, int v) => H.Show(Q.S14(c, v, "g" + v)); }
class Slot15 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A15(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S15(c, v)); }
class Slot16 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A16(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S16(c, v)); }
class Slot17 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A17(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S17(c, v)); }
class Slot18 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A18(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S18(c, v)); }
class Slot19 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A19(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S19(c, v)); }
class Slot20 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A20(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S20(c, v)); }
class Slot21 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A21(c, v, ("g" + v, v))); public override string GoS(Ctx c, int v) => H.Show(Q.S21(c, v, ("g" + v, v))); }
class Slot22 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A22(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S22(c, v)); }
class Slot23 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A23(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S23(c, v)); }
class Slot24 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A24(c, v, v)); public override string GoS(Ctx c, int v) => H.Show(P.S24(c, v, v)); }
class Slot25 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A25(c, v, v)); public override string GoS(Ctx c, int v) => H.Show(P.S25(c, v, v)); }
class Slot26 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A26(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S26(c, v)); }
class Slot27 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A27(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S27(c, v)); }
class Slot28 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A28(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S28(c, v)); }
class Slot29 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A29(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S29(c, v)); }
class Slot30 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A30(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S30(c, v)); }
class Slot31 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await P.A31(c, v)); public override string GoS(Ctx c, int v) => H.Show(P.S31(c, v)); }
class Slot32 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A32(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S32(c, v)); }
class Slot33 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A33(c, v)); public override string GoS(Ctx c, int v) => H.Show(Q.S33(c, v)); }
class Slot34 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A34(c, v, (object)("g" + v))); public override string GoS(Ctx c, int v) => H.Show(Q.S34(c, v, (object)("g" + v))); }
class Slot35 : Slot { public override async Task<string> Go(Ctx c, int v) => H.Show(await Q.A35(c, v, ("g" + v, v))); public override string GoS(Ctx c, int v) => H.Show(Q.S35(c, v, ("g" + v, v))); }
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
    public static async Task<T> A0<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m0"; int st = 0;
        await Task.Yield(); st = 1;
        await H.Inline(); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            if ((a & 3) == 0)
            {
                a += int.Parse("x");
            }
            a += c.Arr.Length * 46;
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            a = a * 31 + 7;
            a ^= H.Code(e2);
        }
        try
        {
            if ((a & 7) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            if ((a & 3) != 0)
            {
                H.ThrowThrough(a);
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S0<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m0";
        H.Move();
        try
        {
            if ((a & 3) == 0)
            {
                a += int.Parse("x");
            }
            a += c.Arr.Length * 46;
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            a = a * 31 + 7;
            a ^= H.Code(e2);
        }
        try
        {
            if ((a & 7) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            if ((a & 3) != 0)
            {
                H.ThrowThrough(a);
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a ^= H.Code(e2);
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<object> A1(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m1"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        H.Move(); H.Moved(ref st);
        s = H.Mix(s, a + "32");
        try
        {
            if ((a & 1) == 1)
            {
                a /= a - a;
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    b ^= a + 73;
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, a + "80");
                    if ((b & 7) == 0)
                    {
                        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
                    }
                    a ^= H.Code(e4);
                }
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    if ((a & 3) == 0)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 7) == 5)
                    {
                        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                c.O = s + "76"; s = c.O + "o";
            }
            a = H.CatchInside(a + 32);
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static object S1(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m1";
        H.Move();
        s = H.Mix(s, a + "32");
        try
        {
            if ((a & 1) == 1)
            {
                a /= a - a;
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    b ^= a + 73;
                    H.Move();
                }
                try
                {
                    H.Move();
                    if ((a & 3) != 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    s = H.Mix(s, a + "80");
                    if ((b & 7) == 0)
                    {
                        return (a & 1) == 0 ? (object)s : a;
                    }
                    a ^= H.Code(e4);
                }
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    if ((a & 3) == 0)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((b & 7) == 5)
                    {
                        return (a & 1) == 0 ? (object)s : a;
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                c.O = s + "76"; s = c.O + "o";
            }
            a = H.CatchInside(a + 32);
            a ^= H.Code(e2);
        }
        H.Move();
        return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int> A2(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m2"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            a = H.CatchInside(a + 58);
            if ((a & 3) != 2)
            {
                s = (string)(object)c;
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            a = H.CatchInside(a + 46);
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            b ^= a + 81;
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        for (int i1 = 0; i1 < 2; i1++)
        {
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a /= a - a;
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    await H.Inline(); st = 1;
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                H.ThrowDeep(b, 3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 7) == 0)
                {
                    a /= a - a;
                }
                a ^= H.Code(e3);
            }
            H.Move(); H.Moved(ref st);
        }
        if ((a & 3) == 0)
        {
            throw new E1(b);
        }
        try
        {
            if ((a & 1) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            H.Move(); H.Moved(ref st);
            if ((a & 3) != 0)
            {
                H.ThrowThrough(a);
            }
        }
        finally
        {
            try
            {
                a = H.CatchInside(a + 63);
                if ((a & 3) != 0)
                {
                    throw new E1(b);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                if ((a & 3) == 0)
                {
                    a /= a - a;
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S2(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m2";
        try
        {
            a = H.CatchInside(a + 58);
            if ((a & 3) != 2)
            {
                s = (string)(object)c;
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            a = H.CatchInside(a + 46);
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            b ^= a + 81;
            a ^= H.Code(e2);
        }
        for (int i1 = 0; i1 < 2; i1++)
        {
            try
            {
                try
                {
                    H.Move();
                    a /= a - a;
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                H.ThrowDeep(b, 3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 7) == 0)
                {
                    a /= a - a;
                }
                a ^= H.Code(e3);
            }
            H.Move();
        }
        if ((a & 3) == 0)
        {
            throw new E1(b);
        }
        try
        {
            if ((a & 1) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            H.Move();
            if ((a & 3) != 0)
            {
                H.ThrowThrough(a);
            }
        }
        finally
        {
            try
            {
                a = H.CatchInside(a + 63);
                if ((a & 3) != 0)
                {
                    throw new E1(b);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                H.Move();
                if ((a & 3) == 0)
                {
                    a /= a - a;
                }
                H.Move();
                a ^= H.Code(e3);
            }
        }
        H.Move();
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Guid> A3(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m3"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            H.Move(); H.Moved(ref st);
            if ((a & 3) == 0)
            {
                H.ThrowThrough(a);
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            c.O = s + "44"; s = c.O + "o";
            if ((a & 3) == 0)
            {
                a /= a - a;
            }
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            b ^= a + 8;
            a ^= H.Code(e2);
        }
        finally
        {
            a += c.Arr.Length * 74;
        }
        if ((b & 7) == 4)
        {
            H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
        }
        b ^= a + 20;
        try
        {
            await H.Inline(); st = 1;
            c.O = null; s = c.O.ToString();
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 1) == 0)
            {
                H.ThrowThrough(a);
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
        H.Move();
        try
        {
            H.Move();
            if ((a & 3) == 0)
            {
                H.ThrowThrough(a);
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            a += e2.V;
            c.O = s + "44"; s = c.O + "o";
            if ((a & 3) == 0)
            {
                a /= a - a;
            }
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            b ^= a + 8;
            a ^= H.Code(e2);
        }
        finally
        {
            a += c.Arr.Length * 74;
        }
        if ((b & 7) == 4)
        {
            return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
        }
        b ^= a + 20;
        try
        {
            c.O = null; s = c.O.ToString();
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            if ((a & 1) == 0)
            {
                H.ThrowThrough(a);
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<object>> A4(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m4"; int st = 0;
        if ((a & 1) == 0)
        {
            a /= a - a;
        }
        H.Move(); H.Moved(ref st);
        try
        {
            H.Move(); H.Moved(ref st);
            if ((a & 3) != 3)
            {
                H.ThrowThrough(a);
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            a = a * 31 + 35;
            try
            {
                await Task.Yield(); st = 1;
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 3) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                try
                {
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    b ^= a + 40;
                    a ^= H.Code(e4);
                }
                if ((a & 7) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                a = a * 31 + 63;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        H.Hit(st); return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<object> S4(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m4";
        if ((a & 1) == 0)
        {
            a /= a - a;
        }
        H.Move();
        try
        {
            H.Move();
            if ((a & 3) != 3)
            {
                H.ThrowThrough(a);
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a = a * 31 + 35;
            try
            {
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                if ((a & 3) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                try
                {
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move();
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    b ^= a + 40;
                    a ^= H.Code(e4);
                }
                if ((a & 7) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a = a * 31 + 63;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Big> A5(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m5"; int st = 0;
        await Task.Yield(); st = 1;
        for (int i1 = 0; i1 < 2; i1++)
        {
            await Task.Yield(); st = 1;
            b ^= a + 79;
            await Task.Yield(); st = 1;
        }
        try
        {
            c.O = s + "18"; s = c.O + "o";
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            c.X += a + 8;
            a ^= H.Code(e2);
        }
        await H.Inline(); st = 1;
        try
        {
            for (int i2 = 0; i2 < 3; i2++)
            {
                a = a * 31 + 61;
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        a /= a - a;
                    }
                    if ((a & 7) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    a ^= H.Code(e4);
                }
            }
            if ((a & 3) != 1)
            {
                H.ThrowDeep(b, 3);
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            s = H.Mix(s, a + "1");
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 1) == 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S5(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m5";
        for (int i1 = 0; i1 < 2; i1++)
        {
            b ^= a + 79;
        }
        try
        {
            c.O = s + "18"; s = c.O + "o";
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            c.X += a + 8;
            a ^= H.Code(e2);
        }
        try
        {
            for (int i2 = 0; i2 < 3; i2++)
            {
                a = a * 31 + 61;
                try
                {
                    H.Move();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        a /= a - a;
                    }
                    if ((a & 7) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    a ^= H.Code(e4);
                }
            }
            if ((a & 3) != 1)
            {
                H.ThrowDeep(b, 3);
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            H.Move();
            s = H.Mix(s, a + "1");
            H.Move();
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 1) == 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        H.Move();
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<long> A6(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m6"; int st = 0;
        await Task.Yield(); st = 1;
        a += c.Arr.Length * 22;
        try
        {
            a += c.Arr.Length * 23;
            if ((b & 7) == 4)
            {
                H.Hit(st); return ((long)a << 33) ^ b;
            }
            s = H.Mix(s, a + "80");
            if ((a & 3) != 2)
            {
                throw new E2(a + 1);
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                if ((b & 7) == 4)
                {
                    H.Hit(st); return ((long)a << 33) ^ b;
                }
                a += int.Parse("x");
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 3) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                b ^= a + 37;
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 0)
                    {
                        a += c.Null[1];
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a += c.Arr.Length * 88;
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
            }
            try
            {
                a += c.Arr.Length * 78;
                await H.Inline(); st = 1;
                if ((a & 7) == 0)
                {
                    s = (string)(object)c;
                }
                if ((a & 3) != 1)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    if ((a & 7) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    a = H.CatchInside(a + 25);
                    if ((a & 3) != 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a += c.Arr.Length * 6;
                    if ((a & 3) == 0)
                    {
                        H.Throw(a);
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                }
                s = H.Mix(s, a + "67");
            }
            if ((a & 3) == 0)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        await Task.Yield(); st = 1;
        try
        {
            try
            {
                if ((a & 7) == 1)
                {
                    throw new E1(b);
                }
                c.O = s + "43"; s = c.O + "o";
                H.ThrowThrough(a);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 7) == 1)
                {
                    throw new E2(a + 1);
                }
                if ((a & 1) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                a ^= H.Code(e3);
            }
            if ((a & 3) != 3)
            {
                a /= a - a;
            }
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 1) == 1)
            {
                throw new E2(a + 1);
            }
            try
            {
                if ((a & 1) == 0)
                {
                    a /= a - a;
                }
                try
                {
                    if ((a & 7) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    b ^= a + 40;
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 29;
                    a ^= H.Code(e4);
                }
                await Task.Yield(); st = 1;
                a /= a - a;
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    s = (string)(object)c;
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    a = a * 31 + 50;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            if ((a & 7) == 0)
            {
                H.Throw(a);
            }
            await Task.Yield(); st = 1;
            a += int.Parse("x");
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            c.X += a + 67;
            a ^= H.Code(e2);
        }
        finally
        {
            a = a * 31 + 16;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long S6(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m6";
        a += c.Arr.Length * 22;
        try
        {
            a += c.Arr.Length * 23;
            if ((b & 7) == 4)
            {
                return ((long)a << 33) ^ b;
            }
            s = H.Mix(s, a + "80");
            if ((a & 3) != 2)
            {
                throw new E2(a + 1);
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                if ((b & 7) == 4)
                {
                    return ((long)a << 33) ^ b;
                }
                a += int.Parse("x");
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                if ((a & 3) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                H.Move();
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                b ^= a + 37;
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move();
                    H.Move();
                    if ((a & 1) == 0)
                    {
                        a += c.Null[1];
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a += c.Arr.Length * 88;
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move();
                    H.Move();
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
                    a ^= H.Code(e4);
                }
                H.Move();
            }
            try
            {
                a += c.Arr.Length * 78;
                if ((a & 7) == 0)
                {
                    s = (string)(object)c;
                }
                if ((a & 3) != 1)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
                }
                try
                {
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    if ((a & 7) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    a = H.CatchInside(a + 25);
                    if ((a & 3) != 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    a += c.Arr.Length * 6;
                    if ((a & 3) == 0)
                    {
                        H.Throw(a);
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                }
                s = H.Mix(s, a + "67");
            }
            if ((a & 3) == 0)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a ^= H.Code(e2);
        }
        try
        {
            try
            {
                if ((a & 7) == 1)
                {
                    throw new E1(b);
                }
                c.O = s + "43"; s = c.O + "o";
                H.ThrowThrough(a);
            }
            catch (E1 e3)
            {
                a += e3.V;
                H.Move();
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                if ((a & 7) == 1)
                {
                    throw new E2(a + 1);
                }
                if ((a & 1) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                a ^= H.Code(e3);
            }
            if ((a & 3) != 3)
            {
                a /= a - a;
            }
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            if ((a & 1) == 1)
            {
                throw new E2(a + 1);
            }
            try
            {
                if ((a & 1) == 0)
                {
                    a /= a - a;
                }
                try
                {
                    if ((a & 7) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    b ^= a + 40;
                    H.Move();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a = a * 31 + 29;
                    a ^= H.Code(e4);
                }
                a /= a - a;
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    H.Move();
                    H.Move();
                    s = (string)(object)c;
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    a = a * 31 + 50;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            if ((a & 7) == 0)
            {
                H.Throw(a);
            }
            a += int.Parse("x");
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            c.X += a + 67;
            a ^= H.Code(e2);
        }
        finally
        {
            a = a * 31 + 16;
        }
        H.Move();
        return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Guid> A7(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m7"; int st = 0;
        await H.Inline(); st = 1;
        await H.Inline(); st = 1;
        try
        {
            try
            {
                s = H.Mix(s, a + "48");
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                await H.Inline(); st = 1;
                c.O = null; s = c.O.ToString();
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a += int.Parse("x");
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            await H.Inline(); st = 1;
            throw new E2(a + 1);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    if ((a & 1) == 1)
                    {
                        a /= a - a;
                    }
                    if ((a & 7) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    if ((a & 1) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                try
                {
                    a = a * 31 + 29;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 3)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    c.O = s + "81"; s = c.O + "o";
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
                throw new E2(a + 1);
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
        for (int i2 = 0; i2 < 3; i2++)
        {
            if ((a & 1) == 1)
            {
                a /= a - a;
            }
            a += c.Arr.Length * 43;
            try
            {
                try
                {
                    c.O = s + "31"; s = c.O + "o";
                    c.O = s + "49"; s = c.O + "o";
                    if ((a & 3) != 0)
                    {
                        throw new E2(a + 1);
                    }
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    b ^= a + 4;
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 7) == 1)
                    {
                        a += int.Parse("x");
                    }
                    H.Move(); H.Moved(ref st);
                }
                c.O = null; s = c.O.ToString();
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 7) == 1)
                {
                    throw new E1(b);
                }
                a += c.Arr.Length * 24;
                try
                {
                    if ((b & 7) == 6)
                    {
                        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                    }
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    a = H.CatchInside(a + 58);
                    if ((b & 7) == 0)
                    {
                        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                c.X += a + 46;
                if ((a & 1) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
            }
        }
        try
        {
            await Task.Yield(); st = 1;
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 1)
                    {
                        a += c.Null[1];
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    s = H.Mix(s, a + "74");
                    if ((a & 7) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                await Task.Yield(); st = 1;
                a += int.Parse("x");
            }
            finally
            {
                if ((a & 3) == 1)
                {
                    throw new E1(b);
                }
                await Task.Yield(); st = 1;
                if ((a & 7) == 0)
                {
                    throw new E2(a + 1);
                }
            }
            H.Move(); H.Moved(ref st);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 3) == 0)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Guid S7(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m7";
        try
        {
            try
            {
                s = H.Mix(s, a + "48");
                try
                {
                    H.Move();
                    if ((a & 3) != 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                finally
                {
                    H.Move();
                }
                c.O = null; s = c.O.ToString();
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    H.Move();
                    a += int.Parse("x");
                }
                finally
                {
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            throw new E2(a + 1);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    if ((a & 1) == 1)
                    {
                        a /= a - a;
                    }
                    if ((a & 7) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    if ((a & 1) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                try
                {
                    a = a * 31 + 29;
                    H.Move();
                    if ((a & 3) != 3)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    c.O = s + "81"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                throw new E2(a + 1);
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
        for (int i2 = 0; i2 < 3; i2++)
        {
            if ((a & 1) == 1)
            {
                a /= a - a;
            }
            a += c.Arr.Length * 43;
            try
            {
                try
                {
                    c.O = s + "31"; s = c.O + "o";
                    c.O = s + "49"; s = c.O + "o";
                    if ((a & 3) != 0)
                    {
                        throw new E2(a + 1);
                    }
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    b ^= a + 4;
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 7) == 1)
                    {
                        a += int.Parse("x");
                    }
                    H.Move();
                }
                c.O = null; s = c.O.ToString();
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 7) == 1)
                {
                    throw new E1(b);
                }
                a += c.Arr.Length * 24;
                try
                {
                    if ((b & 7) == 6)
                    {
                        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                    }
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    a = H.CatchInside(a + 58);
                    if ((b & 7) == 0)
                    {
                        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                c.X += a + 46;
                if ((a & 1) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
            }
        }
        try
        {
            try
            {
                try
                {
                    H.Move();
                    if ((a & 3) != 1)
                    {
                        a += c.Null[1];
                    }
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    s = H.Mix(s, a + "74");
                    if ((a & 7) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a ^= H.Code(e4);
                }
                a += int.Parse("x");
            }
            finally
            {
                if ((a & 3) == 1)
                {
                    throw new E1(b);
                }
                if ((a & 7) == 0)
                {
                    throw new E2(a + 1);
                }
            }
            H.Move();
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            if ((a & 3) == 0)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a ^= H.Code(e2);
        }
        H.Move();
        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<object>> A8(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m8"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            if ((a & 3) == 1)
            {
                H.Throw(a);
            }
            s = (string)(object)c;
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            c.O = s + "16"; s = c.O + "o";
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
        H.Move(); H.Moved(ref st);
        if ((a & 1) == 0)
        {
            a /= a - a;
        }
        if ((a & 7) == 0)
        {
            throw new E1(b);
        }
        try
        {
            if ((b & 7) == 0)
            {
                H.Hit(st); return new Pair<object> { A = (object)a, B = b };
            }
            try
            {
                await Task.Yield(); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Throw(a);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                if ((a & 3) == 1)
                {
                    throw new E2(a + 1);
                }
            }
            finally
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                await Task.Yield(); st = 1;
            }
            throw new E1(b);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 3) == 0)
                    {
                        a /= a - a;
                    }
                    H.Move(); H.Moved(ref st);
                    if ((b & 3) == 3)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a += c.Arr.Length * 79;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    s = (string)(object)c;
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    a += c.Arr.Length * 32;
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a = H.CatchInside(a + 2);
                    a ^= H.Code(e4);
                }
                finally
                {
                    await Task.Yield(); st = 1;
                    a = H.CatchInside(a + 7);
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                a = H.CatchInside(a + 71);
                c.X += a + 85;
                a ^= H.Code(e3);
            }
            if ((a & 3) == 0)
            {
                throw new E2(a + 1);
            }
            a ^= H.Code(e2);
        }
        H.Hit(st); return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<object> S8(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m8";
        try
        {
            if ((a & 3) == 1)
            {
                H.Throw(a);
            }
            s = (string)(object)c;
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            H.Move();
            c.O = s + "16"; s = c.O + "o";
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
        H.Move();
        if ((a & 1) == 0)
        {
            a /= a - a;
        }
        if ((a & 7) == 0)
        {
            throw new E1(b);
        }
        try
        {
            if ((b & 7) == 0)
            {
                return new Pair<object> { A = (object)a, B = b };
            }
            try
            {
                try
                {
                    H.Move();
                    H.Throw(a);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                if ((a & 3) == 1)
                {
                    throw new E2(a + 1);
                }
            }
            finally
            {
            }
            throw new E1(b);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            try
            {
                try
                {
                    H.Move();
                    if ((a & 3) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    if ((a & 3) == 0)
                    {
                        a /= a - a;
                    }
                    H.Move();
                    if ((b & 3) == 3)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    a += c.Arr.Length * 79;
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    H.Move();
                    s = (string)(object)c;
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    a += c.Arr.Length * 32;
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    a = H.CatchInside(a + 2);
                    a ^= H.Code(e4);
                }
                finally
                {
                    a = H.CatchInside(a + 7);
                }
                H.Move();
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                a = H.CatchInside(a + 71);
                c.X += a + 85;
                a ^= H.Code(e3);
            }
            if ((a & 3) == 0)
            {
                throw new E2(a + 1);
            }
            a ^= H.Code(e2);
        }
        return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<double> A9(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m9"; int st = 0;
        await H.Inline(); st = 1;
        if ((a & 7) == 0)
        {
            throw new E2(a + 1);
        }
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        c.X += a + 16;
        try
        {
            b ^= a + 69;
            for (int i1 = 0; i1 < 3; i1++)
            {
                if ((a & 1) == 1)
                {
                    s = (string)(object)c;
                }
            }
            try
            {
                a = H.CatchInside(a + 38);
                a /= a - a;
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                for (int i2 = 0; i2 < 3; i2++)
                {
                    b ^= a + 78;
                }
                try
                {
                    s = H.Mix(s, a + "21");
                    if ((a & 3) != 2)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 7) == 1)
                    {
                        H.Throw(a);
                    }
                    if ((a & 7) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, a + "82");
                    if ((a & 7) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    if ((a & 3) != 2)
                    {
                        a += int.Parse("x");
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 7) == 1)
                    {
                        throw new E1(b);
                    }
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((b & 3) == 0)
                {
                    throw;
                }
                if ((b & 3) == 1)
                {
                    throw;
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 1) == 0)
                {
                    throw new E2(a + 1);
                }
            }
            a /= a - a;
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                if ((a & 3) == 0)
                {
                    throw new E1(b);
                }
                H.Move(); H.Moved(ref st);
                if ((a & 3) != 3)
                {
                    a /= a - a;
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    H.Move(); H.Moved(ref st);
                    s = (string)(object)c;
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    if ((a & 3) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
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
                b ^= a + 14;
                H.Move(); H.Moved(ref st);
            }
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    c.O = null; s = c.O.ToString();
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
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, a + "72");
            H.Move(); H.Moved(ref st);
            if ((a & 7) == 0)
            {
                a /= a - a;
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static double S9(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m9";
        if ((a & 7) == 0)
        {
            throw new E2(a + 1);
        }
        c.X += a + 16;
        try
        {
            b ^= a + 69;
            for (int i1 = 0; i1 < 3; i1++)
            {
                if ((a & 1) == 1)
                {
                    s = (string)(object)c;
                }
            }
            try
            {
                a = H.CatchInside(a + 38);
                a /= a - a;
            }
            catch (E1 e3)
            {
                a += e3.V;
                for (int i2 = 0; i2 < 3; i2++)
                {
                    b ^= a + 78;
                }
                try
                {
                    s = H.Mix(s, a + "21");
                    if ((a & 3) != 2)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    if ((a & 7) == 1)
                    {
                        H.Throw(a);
                    }
                    if ((a & 7) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    s = H.Mix(s, a + "82");
                    if ((a & 7) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    H.Move();
                }
                try
                {
                    H.Move();
                    if ((a & 7) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    if ((a & 3) != 2)
                    {
                        a += int.Parse("x");
                    }
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 7) == 1)
                    {
                        throw new E1(b);
                    }
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                if ((b & 3) == 0)
                {
                    throw;
                }
                if ((b & 3) == 1)
                {
                    throw;
                }
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 1) == 0)
                {
                    throw new E2(a + 1);
                }
            }
            a /= a - a;
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            try
            {
                if ((a & 3) == 0)
                {
                    throw new E1(b);
                }
                H.Move();
                if ((a & 3) != 3)
                {
                    a /= a - a;
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                try
                {
                    H.Move();
                    s = (string)(object)c;
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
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
                b ^= a + 14;
                H.Move();
            }
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    H.Move();
                    c.O = null; s = c.O.ToString();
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
                    a ^= H.Code(e4);
                }
                finally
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
            s = H.Mix(s, a + "72");
            H.Move();
            if ((a & 7) == 0)
            {
                a /= a - a;
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<(string, int)> A10(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m10"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    c.X += a + 94;
                    if ((a & 3) != 0)
                    {
                        throw new E2(a + 1);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 3) == 0)
                    {
                        a /= a - a;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, a + "25");
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    s = H.Mix(s, a + "77");
                    H.Move(); H.Moved(ref st);
                }
                H.Move(); H.Moved(ref st);
                throw new E1(b);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    if ((b & 7) == 2)
                    {
                        H.Hit(st); return (H.Mix(s, "t"), a);
                    }
                }
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    c.X += a + 74;
                    a += int.Parse("x");
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        a /= a - a;
                    }
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            if ((a & 1) == 1)
            {
                a += int.Parse("x");
            }
            if ((a & 3) == 1)
            {
                throw new E1(b);
            }
            c.O = null; s = c.O.ToString();
        }
        finally
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                H.Move(); H.Moved(ref st);
            }
        }
        H.Move(); H.Moved(ref st);
        for (int i3 = 0; i3 < 3; i3++)
        {
            c.X += a + 81;
        }
        try
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    a = H.CatchInside(a + 93);
                    a += c.Arr.Length * 53;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 7) == 7)
                    {
                        H.Hit(st); return (H.Mix(s, "t"), a);
                    }
                    if ((a & 3) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    if ((b & 7) == 1)
                    {
                        H.Hit(st); return (H.Mix(s, "t"), a);
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    await H.Inline(); st = 1;
                }
                c.X += a + 1;
            }
            if ((a & 3) != 2)
            {
                H.ThrowThrough(a);
            }
        }
        catch (Exception e2) when (H.Filter(v, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                if ((a & 7) == 0)
                {
                    H.Throw(a);
                }
                try
                {
                    a += c.Arr.Length * 12;
                    if ((a & 3) == 1)
                    {
                        H.Throw(a);
                    }
                    H.Move(); H.Moved(ref st);
                    a += int.Parse("x");
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((b & 3) == 1)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        a /= a - a;
                    }
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 1)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                if ((b & 7) == 5)
                {
                    H.Hit(st); return (H.Mix(s, "t"), a);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
            }
            if ((b & 7) == 0)
            {
                H.Hit(st); return (H.Mix(s, "t"), a);
            }
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        try
        {
            s = H.Mix(s, a + "47");
            if ((a & 1) == 0)
            {
                H.ThrowThrough(a);
            }
            a += c.Arr.Length * 43;
            a += c.Null[1];
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                a = H.CatchInside(a + 75);
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 2)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                b ^= a + 40;
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                c.X += a + 35;
                H.Move(); H.Moved(ref st);
                if ((a & 3) == 1)
                {
                    H.ThrowThrough(a);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                c.O = s + "48"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            if ((a & 7) == 1)
            {
                a += int.Parse("x");
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            c.O = s + "8"; s = c.O + "o";
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                a += c.Arr.Length * 47;
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                await H.Inline(); st = 1;
                c.O = s + "10"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            for (int i5 = 0; i5 < 3; i5++)
            {
                b ^= a + 8;
                await Task.Yield(); st = 1;
                if ((a & 1) == 0)
                {
                    s = (string)(object)c;
                }
            }
            a = H.CatchInside(a + 26);
        }
        H.Hit(st); return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static (string, int) S10(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m10";
        try
        {
            try
            {
                try
                {
                    H.Move();
                    c.X += a + 94;
                    if ((a & 3) != 0)
                    {
                        throw new E2(a + 1);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    if ((a & 3) == 0)
                    {
                        a /= a - a;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    s = H.Mix(s, a + "25");
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    s = H.Mix(s, a + "77");
                    H.Move();
                }
                H.Move();
                throw new E1(b);
            }
            catch (E1 e3)
            {
                a += e3.V;
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                    if ((b & 7) == 2)
                    {
                        return (H.Mix(s, "t"), a);
                    }
                }
                H.Move();
                try
                {
                    H.Move();
                    H.Move();
                    c.X += a + 74;
                    a += int.Parse("x");
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        a /= a - a;
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
            if ((a & 1) == 1)
            {
                a += int.Parse("x");
            }
            if ((a & 3) == 1)
            {
                throw new E1(b);
            }
            c.O = null; s = c.O.ToString();
        }
        finally
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                H.Move();
            }
        }
        H.Move();
        for (int i3 = 0; i3 < 3; i3++)
        {
            c.X += a + 81;
        }
        try
        {
            for (int i4 = 0; i4 < 3; i4++)
            {
                try
                {
                    H.Move();
                    a = H.CatchInside(a + 93);
                    a += c.Arr.Length * 53;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((b & 7) == 7)
                    {
                        return (H.Mix(s, "t"), a);
                    }
                    if ((a & 3) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    if ((b & 7) == 1)
                    {
                        return (H.Mix(s, "t"), a);
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                }
                c.X += a + 1;
            }
            if ((a & 3) != 2)
            {
                H.ThrowThrough(a);
            }
        }
        catch (Exception e2) when (H.Filter(v, 2))
        {
            a += H.Code(e2);
            try
            {
                if ((a & 7) == 0)
                {
                    H.Throw(a);
                }
                try
                {
                    a += c.Arr.Length * 12;
                    if ((a & 3) == 1)
                    {
                        H.Throw(a);
                    }
                    H.Move();
                    a += int.Parse("x");
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((b & 3) == 1)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        a /= a - a;
                    }
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 1)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((b & 7) == 5)
                {
                    return (H.Mix(s, "t"), a);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
            }
            if ((b & 7) == 0)
            {
                return (H.Mix(s, "t"), a);
            }
            H.Move();
            a ^= H.Code(e2);
        }
        try
        {
            s = H.Mix(s, a + "47");
            if ((a & 1) == 0)
            {
                H.ThrowThrough(a);
            }
            a += c.Arr.Length * 43;
            a += c.Null[1];
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            try
            {
                a = H.CatchInside(a + 75);
                try
                {
                    H.Move();
                    if ((a & 3) != 2)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                b ^= a + 40;
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                c.X += a + 35;
                H.Move();
                if ((a & 3) == 1)
                {
                    H.ThrowThrough(a);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                c.O = s + "48"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            if ((a & 7) == 1)
            {
                a += int.Parse("x");
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            c.O = s + "8"; s = c.O + "o";
            H.Move();
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                a += c.Arr.Length * 47;
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                c.O = s + "10"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
            for (int i5 = 0; i5 < 3; i5++)
            {
                b ^= a + 8;
                if ((a & 1) == 0)
                {
                    s = (string)(object)c;
                }
            }
            a = H.CatchInside(a + 26);
        }
        return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A11<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m11"; int st = 0;
        await Task.Yield(); st = 1;
        await H.Inline(); st = 1;
        try
        {
            if ((a & 3) == 0)
            {
                throw new E2(a + 1);
            }
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a = H.CatchInside(a + 84);
                if ((a & 7) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                throw new E2(a + 1);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                b ^= a + 53;
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
            throw new E2(a + 1);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 3) != 3)
                {
                    a /= a - a;
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await H.Inline(); st = 1;
                    a = a * 31 + 76;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                try
                {
                    if ((a & 7) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    await H.Inline(); st = 1;
                    s = (string)(object)c;
                }
                finally
                {
                    b ^= a + 7;
                    H.Move(); H.Moved(ref st);
                    a = H.CatchInside(a + 42);
                }
                try
                {
                    a = H.CatchInside(a + 32);
                    H.Move(); H.Moved(ref st);
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, a + "98");
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                    c.O = s + "29"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                if ((b & 7) == 6)
                {
                    H.Hit(st); return x;
                }
                a ^= H.Code(e3);
            }
            if ((a & 3) == 0)
            {
                throw new E2(a + 1);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        await H.Inline(); st = 1;
        try
        {
            try
            {
                await Task.Yield(); st = 1;
                a += c.Arr.Length * 97;
                a += int.Parse("x");
            }
            finally
            {
                await H.Inline(); st = 1;
                await H.Inline(); st = 1;
                await Task.Yield(); st = 1;
            }
            a += c.Null[1];
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 3) == 1)
            {
                a += int.Parse("x");
            }
            if ((a & 7) == 1)
            {
                a += int.Parse("x");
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
        try
        {
            if ((a & 3) == 0)
            {
                throw new E2(a + 1);
            }
            try
            {
                a = H.CatchInside(a + 84);
                if ((a & 7) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                throw new E2(a + 1);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                b ^= a + 53;
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
            throw new E2(a + 1);
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                }
                if ((a & 3) != 3)
                {
                    a /= a - a;
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                try
                {
                    H.Move();
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    a = a * 31 + 76;
                    H.Move();
                    a ^= H.Code(e4);
                }
                try
                {
                    if ((a & 7) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    s = (string)(object)c;
                }
                finally
                {
                    b ^= a + 7;
                    H.Move();
                    a = H.CatchInside(a + 42);
                }
                try
                {
                    a = H.CatchInside(a + 32);
                    H.Move();
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    s = H.Mix(s, a + "98");
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                    c.O = s + "29"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                if ((b & 7) == 6)
                {
                    return x;
                }
                a ^= H.Code(e3);
            }
            if ((a & 3) == 0)
            {
                throw new E2(a + 1);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        try
        {
            try
            {
                a += c.Arr.Length * 97;
                a += int.Parse("x");
            }
            finally
            {
            }
            a += c.Null[1];
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((a & 3) == 1)
            {
                a += int.Parse("x");
            }
            if ((a & 7) == 1)
            {
                a += int.Parse("x");
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A24<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m24"; int st = 0;
        await H.Inline(); st = 1;
        try
        {
            c.X += a + 21;
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            await Task.Yield(); st = 1;
            c.O = s + "19"; s = c.O + "o";
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            a += c.Arr.Length * 35;
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        await H.Inline(); st = 1;
        try
        {
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    if ((a & 7) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 0)
                    {
                        a += c.Null[1];
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                c.X += a + 60;
                b ^= a + 91;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
            }
            a /= a - a;
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            {
                var c2 = new Ctx { X = c.X }; var t = P.A5(c2, c.X + b); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
            s = H.Mix(s, H.Show(await Q.A15(c, s.Length + a).ConfigureAwait(false))); st = 1;
            if ((a & 1) == 1)
            {
                a += int.Parse("x");
            }
            a ^= H.Code(e2);
        }
        if ((a & 7) == 1)
        {
            H.ThrowThrough(a);
        }
        try
        {
            await Task.Yield(); st = 1;
            try
            {
                s = H.Mix(s, a + "9");
                await Task.Yield(); st = 1;
                a = a * 31 + 70;
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 0)
                    {
                        throw new E1(b);
                    }
                    a ^= H.Code(e4);
                }
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            H.ThrowThrough(a);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 3) == 1)
            {
                s = (string)(object)c;
            }
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S24<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m24";
        try
        {
            c.X += a + 21;
        }
        catch (E1 e2)
        {
            a += e2.V;
            c.O = s + "19"; s = c.O + "o";
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a += c.Arr.Length * 35;
            H.Move();
            H.Move();
            a ^= H.Code(e2);
        }
        try
        {
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    if ((a & 7) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                try
                {
                    H.Move();
                    if ((a & 3) != 0)
                    {
                        a += c.Null[1];
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                c.X += a + 60;
                b ^= a + 91;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
            }
            a /= a - a;
        }
        catch (E1 e2)
        {
            a += e2.V;
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(P.S5(c2, c.X + b))); c.X ^= c2.X;
            }
            s = H.Mix(s, H.Show(Q.S15(c, s.Length + a)));
            if ((a & 1) == 1)
            {
                a += int.Parse("x");
            }
            a ^= H.Code(e2);
        }
        if ((a & 7) == 1)
        {
            H.ThrowThrough(a);
        }
        try
        {
            try
            {
                s = H.Mix(s, a + "9");
                a = a * 31 + 70;
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    if ((a & 7) == 0)
                    {
                        throw new E1(b);
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            H.ThrowThrough(a);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((a & 3) == 1)
            {
                s = (string)(object)c;
            }
            H.Move();
            a ^= H.Code(e2);
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A25<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m25"; int st = 0;
        s = H.Mix(s, a + "63");
        await H.Inline(); st = 1;
        if ((a & 7) == 1)
        {
            a += c.Arr[(b & 7) + 3];
        }
        try
        {
            await Task.Yield(); st = 1;
            try
            {
                try
                {
                    s = H.Mix(s, H.Show(await Q.A21(c, (a & 255) + v, (s, a)))); st = 1;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a += c.Null[1];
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
                    a = H.CatchInside(a + 3);
                    c.X += a + 50;
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 3) != 2)
                {
                    a += int.Parse("x");
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                s = H.Mix(s, H.Show(await Q.A22(c, s.Length + a))); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            a /= a - a;
        }
        finally
        {
            await H.Inline(); st = 1;
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    c.X += a + 80;
                    if ((a & 3) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move(); H.Moved(ref st);
                }
                await Task.Yield(); st = 1;
                H.ThrowThrough(a);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                if ((a & 3) == 1)
                {
                    throw new E2(a + 1);
                }
                if ((a & 3) == 1)
                {
                    a /= a - a;
                }
                a ^= H.Code(e3);
            }
            s = H.Mix(s, a + "53");
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S25<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m25";
        s = H.Mix(s, a + "63");
        if ((a & 7) == 1)
        {
            a += c.Arr[(b & 7) + 3];
        }
        try
        {
            try
            {
                try
                {
                    s = H.Mix(s, H.Show(Q.S21(c, (a & 255) + v, (s, a))));
                    a += c.Null[1];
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
                    a = H.CatchInside(a + 3);
                    c.X += a + 50;
                    H.Move();
                }
                if ((a & 3) != 2)
                {
                    a += int.Parse("x");
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                s = H.Mix(s, H.Show(Q.S22(c, s.Length + a)));
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                H.Move();
                H.Move();
                a ^= H.Code(e3);
            }
            a /= a - a;
        }
        finally
        {
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    c.X += a + 80;
                    if ((a & 3) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move();
                }
                H.ThrowThrough(a);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                if ((a & 3) == 1)
                {
                    throw new E2(a + 1);
                }
                if ((a & 3) == 1)
                {
                    a /= a - a;
                }
                a ^= H.Code(e3);
            }
            s = H.Mix(s, a + "53");
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Guid> A26(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m26"; int st = 0;
        await Task.Yield(); st = 1;
        if ((b & 7) == 6)
        {
            H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
        }
        s = H.Mix(s, H.Show(await Q.A18(c, (a & 255) + v))); st = 1;
        try
        {
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                if ((a & 3) != 3)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    s = H.Mix(s, H.Show(await Q.A16(c, a * 31 + 7))); st = 1;
                    await Task.Yield(); st = 1;
                    H.Throw(a);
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
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            s = H.Mix(s, a + "12");
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            if ((a & 7) == 0)
            {
                s = (string)(object)c;
            }
            a ^= H.Code(e2);
        }
        try
        {
            if ((b & 7) == 0)
            {
                H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
            }
            try
            {
                try
                {
                    a = a * 31 + 51;
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 2)
                {
                    a /= a - a;
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    throw new E2(a + 1);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                    a ^= H.Code(e4);
                }
                try
                {
                    if ((a & 1) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    throw new E1(b);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    c.X += a + 67;
                    throw new E2(a + 1);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 1) == 0)
                    {
                        H.Throw(a);
                    }
                    a = a * 31 + 60;
                    if ((a & 1) == 1)
                    {
                        a /= a - a;
                    }
                    a ^= H.Code(e4);
                }
            }
            a += c.Null[1];
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                if ((a & 1) == 0)
                {
                    s = (string)(object)c;
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    throw new E2(a + 1);
                }
                c.X += a + 94;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            if ((a & 1) == 0)
            {
                throw new E2(a + 1);
            }
            await Task.Yield(); st = 1;
            H.Move(); H.Moved(ref st);
            if ((a & 3) != 3)
            {
                s = (string)(object)c;
            }
        }
        finally
        {
            s = H.Mix(s, a + "96");
        }
        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Guid S26(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m26";
        if ((b & 7) == 6)
        {
            return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
        }
        s = H.Mix(s, H.Show(Q.S18(c, (a & 255) + v)));
        try
        {
            try
            {
                if ((a & 3) != 3)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                try
                {
                    s = H.Mix(s, H.Show(Q.S16(c, a * 31 + 7)));
                    H.Throw(a);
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
                    H.Move();
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            s = H.Mix(s, a + "12");
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            if ((a & 7) == 0)
            {
                s = (string)(object)c;
            }
            a ^= H.Code(e2);
        }
        try
        {
            if ((b & 7) == 0)
            {
                return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
            }
            try
            {
                try
                {
                    a = a * 31 + 51;
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 2)
                {
                    a /= a - a;
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    throw new E2(a + 1);
                }
                try
                {
                    H.Move();
                    H.Move();
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                    a ^= H.Code(e4);
                }
                try
                {
                    if ((a & 1) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    throw new E1(b);
                }
                finally
                {
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move();
                }
                try
                {
                    c.X += a + 67;
                    throw new E2(a + 1);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 1) == 0)
                    {
                        H.Throw(a);
                    }
                    a = a * 31 + 60;
                    if ((a & 1) == 1)
                    {
                        a /= a - a;
                    }
                    a ^= H.Code(e4);
                }
            }
            a += c.Null[1];
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                if ((a & 1) == 0)
                {
                    s = (string)(object)c;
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
                if ((a & 1) == 0)
                {
                    throw new E2(a + 1);
                }
                c.X += a + 94;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            if ((a & 1) == 0)
            {
                throw new E2(a + 1);
            }
            H.Move();
            if ((a & 3) != 3)
            {
                s = (string)(object)c;
            }
        }
        finally
        {
            s = H.Mix(s, a + "96");
        }
        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int[]> A27(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m27"; int st = 0;
        s = H.Mix(s, H.Show(await Q.A14(c, (a & 255) + v, s))); st = 1;
        await Task.Yield(); st = 1;
        a += c.Arr.Length * 28;
        try
        {
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                }
                c.X += a + 47;
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                a = H.CatchInside(a + 30);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                a = H.CatchInside(a + 40);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    s = H.Mix(s, a + "71");
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 80;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                for (int i2 = 0; i2 < 3; i2++)
                {
                    s = H.Mix(s, a + "64");
                    H.Move(); H.Moved(ref st);
                    a = H.CatchInside(a + 96);
                }
                H.Move(); H.Moved(ref st);
            }
            H.Move(); H.Moved(ref st);
            a = a * 31 + 3;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            for (int i3 = 0; i3 < 3; i3++)
            {
                if ((a & 1) == 1)
                {
                    a += int.Parse("x");
                }
            }
            a ^= H.Code(e2);
        }
        finally
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            await H.Inline(); st = 1;
            a = H.CatchInside(a + 51);
        }
        H.Move(); H.Moved(ref st);
        await Task.Yield(); st = 1;
        try
        {
            if ((b & 7) == 1)
            {
                H.Hit(st); return new[] { a, b, s.Length };
            }
            H.Move(); H.Moved(ref st);
        }
        finally
        {
            if ((a & 3) == 0)
            {
                a /= a - a;
            }
        }
        H.Hit(st); return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int[] S27(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m27";
        s = H.Mix(s, H.Show(Q.S14(c, (a & 255) + v, s)));
        a += c.Arr.Length * 28;
        try
        {
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
                }
                c.X += a + 47;
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                a = H.CatchInside(a + 30);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a = H.CatchInside(a + 40);
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    s = H.Mix(s, a + "71");
                    H.Move();
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    a = a * 31 + 80;
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                for (int i2 = 0; i2 < 3; i2++)
                {
                    s = H.Mix(s, a + "64");
                    H.Move();
                    a = H.CatchInside(a + 96);
                }
                H.Move();
            }
            H.Move();
            a = a * 31 + 3;
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            for (int i3 = 0; i3 < 3; i3++)
            {
                if ((a & 1) == 1)
                {
                    a += int.Parse("x");
                }
            }
            a ^= H.Code(e2);
        }
        finally
        {
            a = H.CatchInside(a + 51);
        }
        H.Move();
        try
        {
            if ((b & 7) == 1)
            {
                return new[] { a, b, s.Length };
            }
            H.Move();
        }
        finally
        {
            if ((a & 3) == 0)
            {
                a /= a - a;
            }
        }
        return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<object> A28(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m28"; int st = 0;
        try
        {
            try
            {
                try
                {
                    if ((a & 1) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a = H.CatchInside(a + 21);
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 1)
                {
                    s = (string)(object)c;
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 50;
                    if ((b & 7) == 3)
                    {
                        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
                    }
                    H.ThrowThrough(a);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 3) == 3)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    {
                        var c2 = new Ctx { X = c.X }; var t = P.A4(c2, a ^ b); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                }
                a ^= H.Code(e3);
            }
            try
            {
                s = H.Mix(s, H.Show(await Q.A15(c, s.Length + a))); st = 1;
                b ^= a + 71;
                a = a * 31 + 10;
                a /= a - a;
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 7) == 1)
                {
                    throw new E1(b);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                if ((a & 3) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            a += int.Parse("x");
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            if ((b & 7) == 4)
            {
                H.Hit(st); return (a & 1) == 0 ? (object)s : a;
            }
            b ^= a + 2;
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
        H.Move(); H.Moved(ref st);
        try
        {
            if ((a & 3) == 0)
            {
                s = (string)(object)c;
            }
            if ((a & 3) != 3)
            {
                s = (string)(object)c;
            }
        }
        finally
        {
            try
            {
                c.O = s + "67"; s = c.O + "o";
                if ((a & 3) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                if ((a & 3) != 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            finally
            {
                H.Move(); H.Moved(ref st);
            }
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    if ((a & 1) == 1)
                    {
                        a += int.Parse("x");
                    }
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 3) != 0)
                {
                    throw new E2(a + 1);
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    H.Move(); H.Moved(ref st);
                    c.O = null; s = c.O.ToString();
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    a += c.Arr.Length * 66;
                    c.X += a + 33;
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 31;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 3) == 1)
                    {
                        H.Throw(a);
                    }
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static object S28(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m28";
        try
        {
            try
            {
                try
                {
                    if ((a & 1) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    a = H.CatchInside(a + 21);
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 1)
                {
                    s = (string)(object)c;
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    a += c.Arr.Length * 50;
                    if ((b & 7) == 3)
                    {
                        return (a & 1) == 0 ? (object)s : a;
                    }
                    H.ThrowThrough(a);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    if ((b & 3) == 3)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(P.S4(c2, a ^ b))); c.X ^= c2.X;
                    }
                }
                a ^= H.Code(e3);
            }
            try
            {
                s = H.Mix(s, H.Show(Q.S15(c, s.Length + a)));
                b ^= a + 71;
                a = a * 31 + 10;
                a /= a - a;
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                if ((a & 7) == 1)
                {
                    throw new E1(b);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
                if ((a & 3) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            a += int.Parse("x");
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            H.Move();
            if ((b & 7) == 4)
            {
                return (a & 1) == 0 ? (object)s : a;
            }
            b ^= a + 2;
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
        H.Move();
        try
        {
            if ((a & 3) == 0)
            {
                s = (string)(object)c;
            }
            if ((a & 3) != 3)
            {
                s = (string)(object)c;
            }
        }
        finally
        {
            try
            {
                c.O = s + "67"; s = c.O + "o";
                if ((a & 3) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                if ((a & 3) != 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            finally
            {
                H.Move();
            }
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    if ((a & 1) == 1)
                    {
                        a += int.Parse("x");
                    }
                    H.Move();
                }
                if ((a & 3) != 0)
                {
                    throw new E2(a + 1);
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    H.Move();
                    c.O = null; s = c.O.ToString();
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    a += c.Arr.Length * 66;
                    c.X += a + 33;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a += c.Arr.Length * 31;
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 3) == 1)
                    {
                        H.Throw(a);
                    }
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                H.Move();
                H.Move();
                H.Move();
                a ^= H.Code(e3);
            }
        }
        H.Move();
        return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<(string, int)> A29(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m29"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        if ((a & 3) == 0)
        {
            a += c.Null[1];
        }
        try
        {
            try
            {
                H.Move(); H.Moved(ref st);
                try
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    if ((b & 7) == 5)
                    {
                        H.Hit(st); return (H.Mix(s, "t"), a);
                    }
                    a += c.Null[1];
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a += c.Arr[(b & 7) + 3];
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                if ((b & 7) == 3)
                {
                    H.Hit(st); return (H.Mix(s, "t"), a);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                await H.Inline(); st = 1;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    await Task.Yield(); st = 1;
                    a = a * 31 + 92;
                }
                if ((a & 7) == 1)
                {
                    H.ThrowThrough(a);
                }
                if ((a & 3) != 3)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                {
                    var c2 = new Ctx { X = c.X }; var t = P.A9(c2, a); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                a = a * 31 + 62;
                H.Move(); H.Moved(ref st);
                {
                    var c2 = new Ctx { X = c.X }; var t = Q.A18(c2, a * 31 + 7); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                a ^= H.Code(e3);
            }
            try
            {
                if ((b & 7) == 3)
                {
                    H.Hit(st); return (H.Mix(s, "t"), a);
                }
                throw new E2(a + 1);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    throw new E1(b);
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            throw new E1(b);
        }
        finally
        {
            if ((a & 3) == 0)
            {
                s = (string)(object)c;
            }
            try
            {
                for (int i2 = 0; i2 < 3; i2++)
                {
                    c.O = s + "99"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                s = H.Mix(s, a + "27");
                a += int.Parse("x");
            }
            finally
            {
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.ThrowThrough(a);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
            }
            if ((a & 1) == 0)
            {
                throw new E2(a + 1);
            }
        }
        try
        {
            try
            {
                if ((b & 7) == 2)
                {
                    H.Hit(st); return (H.Mix(s, "t"), a);
                }
                throw new E2(a + 1);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 7) == 0)
                {
                    H.ThrowThrough(a);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                await Task.Yield(); st = 1;
                b ^= a + 39;
                a = H.CatchInside(a + 49);
            }
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            await Task.Yield(); st = 1;
            if ((a & 3) != 1)
            {
                a += int.Parse("x");
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 1) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            if ((a & 7) == 0)
            {
                H.ThrowThrough(a);
            }
            if ((b & 7) == 0)
            {
                H.Hit(st); return (H.Mix(s, "t"), a);
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static (string, int) S29(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m29";
        if ((a & 3) == 0)
        {
            a += c.Null[1];
        }
        try
        {
            try
            {
                H.Move();
                try
                {
                    H.Move();
                    if ((b & 7) == 5)
                    {
                        return (H.Mix(s, "t"), a);
                    }
                    a += c.Null[1];
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                a += c.Arr[(b & 7) + 3];
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                if ((b & 7) == 3)
                {
                    return (H.Mix(s, "t"), a);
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
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    a = a * 31 + 92;
                }
                if ((a & 7) == 1)
                {
                    H.ThrowThrough(a);
                }
                if ((a & 3) != 3)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(P.S9(c2, a))); c.X ^= c2.X;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a = a * 31 + 62;
                H.Move();
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Q.S18(c2, a * 31 + 7))); c.X ^= c2.X;
                }
                a ^= H.Code(e3);
            }
            try
            {
                if ((b & 7) == 3)
                {
                    return (H.Mix(s, "t"), a);
                }
                throw new E2(a + 1);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    throw new E1(b);
                }
                a ^= H.Code(e3);
            }
            throw new E1(b);
        }
        finally
        {
            if ((a & 3) == 0)
            {
                s = (string)(object)c;
            }
            try
            {
                for (int i2 = 0; i2 < 3; i2++)
                {
                    c.O = s + "99"; s = c.O + "o";
                    H.Move();
                    H.Move();
                }
                s = H.Mix(s, a + "27");
                a += int.Parse("x");
            }
            finally
            {
                try
                {
                    H.Move();
                    if ((a & 7) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.ThrowThrough(a);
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
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            if ((a & 1) == 0)
            {
                throw new E2(a + 1);
            }
        }
        try
        {
            try
            {
                if ((b & 7) == 2)
                {
                    return (H.Mix(s, "t"), a);
                }
                throw new E2(a + 1);
            }
            catch (E1 e3)
            {
                a += e3.V;
                if ((a & 7) == 0)
                {
                    H.ThrowThrough(a);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                H.Move();
                H.Move();
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                b ^= a + 39;
                a = H.CatchInside(a + 49);
            }
            if ((a & 3) != 1)
            {
                a += int.Parse("x");
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            if ((a & 1) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            if ((a & 7) == 0)
            {
                H.ThrowThrough(a);
            }
            if ((b & 7) == 0)
            {
                return (H.Mix(s, "t"), a);
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<bool> A30(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m30"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        s = H.Mix(s, H.Show(await Q.A13(c, a ^ b))); st = 1;
        await Task.Yield(); st = 1;
        try
        {
            if ((a & 3) == 1)
            {
                throw new E1(b);
            }
            s = H.Mix(s, H.Show(await Q.A23(c, s.Length + a).ConfigureAwait(false))); st = 1;
            if ((a & 3) == 0)
            {
                H.Throw(a);
            }
            if ((a & 3) != 3)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        finally
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    H.ThrowThrough(a);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 3) == 1)
                    {
                        a /= a - a;
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                if ((a & 1) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
        }
        try
        {
            a += c.Arr.Length * 43;
            H.Move(); H.Moved(ref st);
            a += c.Null[1];
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            c.O = s + "63"; s = c.O + "o";
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Throw(a);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 7) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                try
                {
                    await Task.Yield(); st = 1;
                    await H.Inline(); st = 1;
                    await Task.Yield(); st = 1;
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 7) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    await H.Inline(); st = 1;
                    b ^= a + 96;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                b ^= a + 79;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                c.X += a + 99;
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 1)
                    {
                        s = (string)(object)c;
                    }
                }
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
            }
            a ^= H.Code(e2);
        }
        H.Hit(st); return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool S30(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m30";
        s = H.Mix(s, H.Show(Q.S13(c, a ^ b)));
        try
        {
            if ((a & 3) == 1)
            {
                throw new E1(b);
            }
            s = H.Mix(s, H.Show(Q.S23(c, s.Length + a)));
            if ((a & 3) == 0)
            {
                H.Throw(a);
            }
            if ((a & 3) != 3)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        finally
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    H.Move();
                    H.ThrowThrough(a);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((a & 3) == 1)
                    {
                        a /= a - a;
                    }
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                if ((a & 1) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
        }
        try
        {
            a += c.Arr.Length * 43;
            H.Move();
            a += c.Null[1];
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            c.O = s + "63"; s = c.O + "o";
            try
            {
                try
                {
                    H.Move();
                    H.Move();
                    H.Move();
                    H.Throw(a);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((a & 7) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                try
                {
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((a & 7) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    b ^= a + 96;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                b ^= a + 79;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                c.X += a + 99;
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move();
                    H.Move();
                    if ((a & 3) == 1)
                    {
                        s = (string)(object)c;
                    }
                }
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
            }
            a ^= H.Code(e2);
        }
        return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<string>> A31(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m31"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        c.O = s + "26"; s = c.O + "o";
        a += c.Arr.Length * 87;
        if ((a & 7) == 1)
        {
            c.O = null; s = c.O.ToString();
        }
        H.Move(); H.Moved(ref st);
        try
        {
            await Task.Yield(); st = 1;
            try
            {
                s = H.Mix(s, H.Show(await P.A4(c, s.Length + a))); st = 1;
                throw new E1(b);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    H.Move(); H.Moved(ref st);
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                if ((b & 7) == 4)
                {
                    H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
                }
                a ^= H.Code(e3);
            }
            a += int.Parse("x");
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            a = H.CatchInside(a + 87);
            for (int i1 = 0; i1 < 3; i1++)
            {
                a = H.CatchInside(a + 92);
                H.Move(); H.Moved(ref st);
                c.O = s + "71"; s = c.O + "o";
            }
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                if ((a & 3) != 2)
                {
                    H.ThrowThrough(a);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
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
        c.O = s + "26"; s = c.O + "o";
        a += c.Arr.Length * 87;
        if ((a & 7) == 1)
        {
            c.O = null; s = c.O.ToString();
        }
        H.Move();
        try
        {
            try
            {
                s = H.Mix(s, H.Show(P.S4(c, s.Length + a)));
                throw new E1(b);
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    H.Move();
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
                if ((b & 7) == 4)
                {
                    return new Pair<string> { A = H.Mix(s, "p"), B = b };
                }
                a ^= H.Code(e3);
            }
            a += int.Parse("x");
        }
        catch (E1 e2)
        {
            a += e2.V;
            a = H.CatchInside(a + 87);
            for (int i1 = 0; i1 < 3; i1++)
            {
                a = H.CatchInside(a + 92);
                H.Move();
                c.O = s + "71"; s = c.O + "o";
            }
            try
            {
                if ((a & 3) != 2)
                {
                    H.ThrowThrough(a);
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
        H.Move();
        return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
}
