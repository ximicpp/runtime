using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading; using System.Threading.Tasks;
public static class Q
{
    [MethodImpl(MethodImplOptions.NoInlining)] public static void QStart() { }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<double> A12(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m12"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        H.Move(); H.Moved(ref st);
        H.Move(); H.Moved(ref st);
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            if ((a & 1) == 0)
            {
                throw new E1(b);
            }
            a /= a - a;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        try
        {
            b ^= a + 38;
            a = H.CatchInside(a + 16);
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    if ((a & 1) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    a = H.CatchInside(a + 32);
                }
                await H.Inline(); st = 1;
                a += c.Arr.Length * 60;
                H.ThrowThrough(a);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                await Task.Yield(); st = 1;
                H.Move(); H.Moved(ref st);
                a = a * 31 + 92;
                a ^= H.Code(e3);
            }
            a += c.Arr[(b & 7) + 3];
        }
        finally
        {
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            if ((a & 1) == 1)
            {
                H.Throw(a);
            }
            try
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                    await H.Inline(); st = 1;
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                await Task.Yield(); st = 1;
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                s = H.Mix(s, H.Show(await Slot.T[4].Go(c, a ^ b))); st = 1;
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                s = H.Mix(s, H.Show(await Slot.T[2].Go(c, (a & 255) + v))); st = 1;
                H.Move(); H.Moved(ref st);
                b ^= a + 29;
                a ^= H.Code(e3);
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static double S12(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m12";
        H.Move();
        H.Move();
        try
        {
            if ((a & 1) == 0)
            {
                throw new E1(b);
            }
            a /= a - a;
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        try
        {
            b ^= a + 38;
            a = H.CatchInside(a + 16);
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    if ((a & 1) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    a = H.CatchInside(a + 32);
                }
                a += c.Arr.Length * 60;
                H.ThrowThrough(a);
            }
            catch (E1 e3)
            {
                a += e3.V;
                H.Move();
                a = a * 31 + 92;
                a ^= H.Code(e3);
            }
            a += c.Arr[(b & 7) + 3];
        }
        finally
        {
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            if ((a & 1) == 1)
            {
                H.Throw(a);
            }
            try
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                }
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3)
            {
                a += e3.V;
                s = H.Mix(s, H.Show(Slot.T[4].GoS(c, a ^ b)));
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                s = H.Mix(s, H.Show(Slot.T[2].GoS(c, (a & 255) + v)));
                H.Move();
                b ^= a + 29;
                a ^= H.Code(e3);
            }
        }
        H.Move();
        return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Big> A13(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m13"; int st = 0;
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        s = H.Mix(s, a + "10");
        if ((a & 7) == 0)
        {
            throw new E1(b);
        }
        try
        {
            if ((a & 1) == 1)
            {
                throw new E2(a + 1);
            }
            s = H.Mix(s, H.Show(await Slot.T[10].Go(c, a))); st = 1;
            H.Throw(a);
        }
        finally
        {
            H.Move(); H.Moved(ref st);
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S13(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m13";
        H.Move();
        s = H.Mix(s, a + "10");
        if ((a & 7) == 0)
        {
            throw new E1(b);
        }
        try
        {
            if ((a & 1) == 1)
            {
                throw new E2(a + 1);
            }
            s = H.Mix(s, H.Show(Slot.T[10].GoS(c, a)));
            H.Throw(a);
        }
        finally
        {
            H.Move();
        }
        H.Move();
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<(string, int)> A14(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m14"; int st = 0;
        await H.Inline(); st = 1;
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        H.Move(); H.Moved(ref st);
        a = a * 31 + 84;
        try
        {
            try
            {
                try
                {
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a += int.Parse("x");
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    c.X += a + 78;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    {
                        var c2 = new Ctx { X = c.X }; var t = Slot.T[9].Go(c2, b + 3); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    await Task.Yield(); st = 1;
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    s = H.Mix(s, H.Show(await Slot.T[9].Go(c, a * 31 + 7).ConfigureAwait(false))); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                a += c.Null[1];
            }
            catch (Exception e3) when (H.Filter(v, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                a = H.CatchInside(a + 60);
                a ^= H.Code(e3);
            }
            if ((b & 7) == 2)
            {
                H.Hit(st); return (H.Mix(s, "t"), a);
            }
            if ((a & 3) == 1)
            {
                H.Throw(a);
            }
            if ((a & 3) != 3)
            {
                throw new E2(a + 1);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            await H.Inline(); st = 1;
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    c.X += a + 5;
                }
                try
                {
                    await Task.Yield(); st = 1;
                    if ((a & 3) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    await Task.Yield(); st = 1;
                    a += c.Null[1];
                }
                finally
                {
                    s = H.Mix(s, a + "17");
                    H.Move(); H.Moved(ref st);
                }
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 3) == 0)
                {
                    H.ThrowThrough(a);
                }
                if ((a & 3) == 0)
                {
                    a /= a - a;
                }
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
        catch (Exception e2) when (H.Filter(v, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            if ((a & 3) == 0)
            {
                H.Throw(a);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            c.X += a + 17;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static (string, int) S14(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m14";
        H.Move();
        H.Move();
        a = a * 31 + 84;
        try
        {
            try
            {
                try
                {
                    H.Move();
                    a += int.Parse("x");
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    c.X += a + 78;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[9].GoS(c2, b + 3))); c.X ^= c2.X;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    s = H.Mix(s, H.Show(Slot.T[9].GoS(c, a * 31 + 7)));
                    H.Move();
                }
                a += c.Null[1];
            }
            catch (Exception e3) when (H.Filter(v, 2))
            {
                a += H.Code(e3);
                a = H.CatchInside(a + 60);
                a ^= H.Code(e3);
            }
            if ((b & 7) == 2)
            {
                return (H.Mix(s, "t"), a);
            }
            if ((a & 3) == 1)
            {
                H.Throw(a);
            }
            if ((a & 3) != 3)
            {
                throw new E2(a + 1);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    c.X += a + 5;
                }
                try
                {
                    if ((a & 3) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    a += c.Null[1];
                }
                finally
                {
                    s = H.Mix(s, a + "17");
                    H.Move();
                }
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                if ((a & 3) == 0)
                {
                    H.ThrowThrough(a);
                }
                if ((a & 3) == 0)
                {
                    a /= a - a;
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
        catch (Exception e2) when (H.Filter(v, 2))
        {
            a += H.Code(e2);
            H.Move();
            if ((a & 3) == 0)
            {
                H.Throw(a);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            c.X += a + 17;
        }
        H.Move();
        return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<byte> A15(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m15"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            s = H.Mix(s, H.Show(await Slot.T[9].Go(c, c.X + b).ConfigureAwait(false))); st = 1;
            if ((a & 3) != 1)
            {
                H.ThrowDeep(b, 3);
            }
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            for (int i1 = 0; i1 < 2; i1++)
            {
                await H.Inline(); st = 1;
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                    s = (string)(object)c;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 0)
                    {
                        a += int.Parse("x");
                    }
                }
            }
            a ^= H.Code(e2);
        }
        c.O = s + "13"; s = c.O + "o";
        H.Move(); H.Moved(ref st);
        H.Move(); H.Moved(ref st);
        try
        {
            s = H.Mix(s, H.Show(await Slot.T[4].Go(c, s.Length + a))); st = 1;
            H.Move(); H.Moved(ref st);
            a /= a - a;
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, a + "40");
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Hit(st); return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static byte S15(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m15";
        try
        {
            s = H.Mix(s, H.Show(Slot.T[9].GoS(c, c.X + b)));
            if ((a & 3) != 1)
            {
                H.ThrowDeep(b, 3);
            }
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            for (int i1 = 0; i1 < 2; i1++)
            {
                H.Move();
                try
                {
                    H.Move();
                    s = (string)(object)c;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    if ((a & 3) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 0)
                    {
                        a += int.Parse("x");
                    }
                }
            }
            a ^= H.Code(e2);
        }
        c.O = s + "13"; s = c.O + "o";
        H.Move();
        H.Move();
        try
        {
            s = H.Mix(s, H.Show(Slot.T[4].GoS(c, s.Length + a)));
            H.Move();
            a /= a - a;
        }
        catch (E1 e2)
        {
            a += e2.V;
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            s = H.Mix(s, a + "40");
            H.Move();
            H.Move();
            a ^= H.Code(e2);
        }
        return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Guid> A16(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m16"; int st = 0;
        await H.Inline(); st = 1;
        s = H.Mix(s, H.Show(await Slot.T[7].Go(c, (a & 255) + v).ConfigureAwait(false))); st = 1;
        if ((b & 7) == 3)
        {
            H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
        }
        a = H.CatchInside(a + 25);
        try
        {
            s = H.Mix(s, a + "79");
            H.Throw(a);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                H.Move(); H.Moved(ref st);
                if ((b & 7) == 2)
                {
                    H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                }
                a += c.Arr[(b & 7) + 3];
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "18");
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await Slot.T[4].Go(c, a * 31 + 7))); st = 1;
                    a = H.CatchInside(a + 20);
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    if ((a & 3) != 1)
                    {
                        a += c.Null[1];
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    c.X += a + 72;
                    a ^= H.Code(e4);
                }
            }
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            if ((a & 1) == 0)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                await Task.Yield(); st = 1;
            }
            throw new E1(b);
        }
        finally
        {
            c.O = s + "73"; s = c.O + "o";
            if ((a & 7) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Guid S16(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m16";
        s = H.Mix(s, H.Show(Slot.T[7].GoS(c, (a & 255) + v)));
        if ((b & 7) == 3)
        {
            return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
        }
        a = H.CatchInside(a + 25);
        try
        {
            s = H.Mix(s, a + "79");
            H.Throw(a);
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                H.Move();
                if ((b & 7) == 2)
                {
                    return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                }
                a += c.Arr[(b & 7) + 3];
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    H.Move();
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    s = H.Mix(s, a + "18");
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    s = H.Mix(s, H.Show(Slot.T[4].GoS(c, a * 31 + 7)));
                    a = H.CatchInside(a + 20);
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                try
                {
                    H.Move();
                    H.Move();
                    if ((a & 3) != 1)
                    {
                        a += c.Null[1];
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    c.X += a + 72;
                    a ^= H.Code(e4);
                }
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            if ((a & 1) == 0)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
            }
            throw new E1(b);
        }
        finally
        {
            c.O = s + "73"; s = c.O + "o";
            if ((a & 7) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        H.Move();
        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int> A17(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m17"; int st = 0;
        await H.Inline(); st = 1;
        H.Move(); H.Moved(ref st);
        H.Move(); H.Moved(ref st);
        s = H.Mix(s, H.Show(await Slot.T[3].Go(c, a * 31 + 7))); st = 1;
        try
        {
            await Task.Yield(); st = 1;
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S17(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m17";
        H.Move();
        H.Move();
        s = H.Mix(s, H.Show(Slot.T[3].GoS(c, a * 31 + 7)));
        try
        {
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            a += e2.V;
            H.Move();
            a ^= H.Code(e2);
        }
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A18<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m18"; int st = 0;
        s = H.Mix(s, H.Show(await Slot.T[0].Go(c, c.X + b))); st = 1;
        if ((b & 7) == 5)
        {
            H.Hit(st); return x;
        }
        s = H.Mix(s, H.Show(await Slot.T[5].Go(c, b))); st = 1;
        try
        {
            if ((a & 3) == 0)
            {
                H.Throw(a);
            }
            H.Move(); H.Moved(ref st);
            a = a * 31 + 60;
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                try
                {
                    if ((a & 3) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a += c.Null[1];
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                    c.X += a + 78;
                    c.X += a + 71;
                }
                await Task.Yield(); st = 1;
                if ((b & 7) == 0)
                {
                    H.Hit(st); return x;
                }
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    a += int.Parse("x");
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            a = H.CatchInside(a + 84);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S18<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m18";
        s = H.Mix(s, H.Show(Slot.T[0].GoS(c, c.X + b)));
        if ((b & 7) == 5)
        {
            return x;
        }
        s = H.Mix(s, H.Show(Slot.T[5].GoS(c, b)));
        try
        {
            if ((a & 3) == 0)
            {
                H.Throw(a);
            }
            H.Move();
            a = a * 31 + 60;
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                try
                {
                    if ((a & 3) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move();
                    H.Move();
                    a += c.Null[1];
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                    c.X += a + 78;
                    c.X += a + 71;
                }
                if ((b & 7) == 0)
                {
                    return x;
                }
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    a += int.Parse("x");
                }
                H.Move();
                a ^= H.Code(e3);
            }
            a = H.CatchInside(a + 84);
            H.Move();
            a ^= H.Code(e2);
        }
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<bool> A19(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m19"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        for (int i1 = 0; i1 < 2; i1++)
        {
            b ^= a + 63;
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                    throw new E2(a + 1);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 3) != 2)
                {
                    throw new E2(a + 1);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                    s = (string)(object)c;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a = a * 31 + 78;
                    a ^= H.Code(e4);
                }
                finally
                {
                    a = H.CatchInside(a + 39);
                }
                try
                {
                    b ^= a + 29;
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    a = H.CatchInside(a + 31);
                    a = H.CatchInside(a + 33);
                    a = a * 31 + 55;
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
                    c.O = s + "96"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
        }
        try
        {
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                if ((b & 7) == 6)
                {
                    H.Hit(st); return (a & 1) == 0;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a += c.Arr.Length * 63;
                if ((a & 3) == 1)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            b ^= a + 62;
            a += c.Arr[(b & 7) + 3];
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                s = (string)(object)c;
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await Slot.T[1].Go(c, (a & 255) + v))); st = 1;
                {
                    var c2 = new Ctx { X = c.X }; var t = Slot.T[8].Go(c2, b + 3); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                await Task.Yield(); st = 1;
                H.Move(); H.Moved(ref st);
            }
            try
            {
                H.Move(); H.Moved(ref st);
                if ((a & 3) != 3)
                {
                    a += int.Parse("x");
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                c.X += a + 10;
                await Task.Yield(); st = 1;
                await Task.Yield(); st = 1;
            }
            a += c.Arr.Length * 5;
            a ^= H.Code(e2);
        }
        await Task.Yield(); st = 1;
        try
        {
            H.Move(); H.Moved(ref st);
            await H.Inline(); st = 1;
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await H.Inline(); st = 1;
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                throw new E2(a + 1);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    c.X += a + 90;
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a /= a - a;
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 29;
                    c.X += a + 91;
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
                if ((a & 1) == 1)
                {
                    s = (string)(object)c;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            a /= a - a;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            c.X += a + 84;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool S19(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m19";
        for (int i1 = 0; i1 < 2; i1++)
        {
            b ^= a + 63;
            try
            {
                try
                {
                    H.Move();
                    throw new E2(a + 1);
                }
                finally
                {
                    H.Move();
                }
                if ((a & 3) != 2)
                {
                    throw new E2(a + 1);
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
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a = a * 31 + 78;
                    a ^= H.Code(e4);
                }
                finally
                {
                    a = H.CatchInside(a + 39);
                }
                try
                {
                    b ^= a + 29;
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    a = H.CatchInside(a + 31);
                    a = H.CatchInside(a + 33);
                    a = a * 31 + 55;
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
                    c.O = s + "96"; s = c.O + "o";
                    H.Move();
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a ^= H.Code(e3);
            }
        }
        try
        {
            try
            {
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3)
            {
                a += e3.V;
                if ((b & 7) == 6)
                {
                    return (a & 1) == 0;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                a += c.Arr.Length * 63;
                if ((a & 3) == 1)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            b ^= a + 62;
            a += c.Arr[(b & 7) + 3];
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                s = (string)(object)c;
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                H.Move();
                s = H.Mix(s, H.Show(Slot.T[1].GoS(c, (a & 255) + v)));
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[8].GoS(c2, b + 3))); c.X ^= c2.X;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move();
                    H.Move();
                }
                H.Move();
            }
            try
            {
                H.Move();
                if ((a & 3) != 3)
                {
                    a += int.Parse("x");
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                c.X += a + 10;
            }
            a += c.Arr.Length * 5;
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
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                throw new E2(a + 1);
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    c.X += a + 90;
                    H.Move();
                    a /= a - a;
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    a = a * 31 + 29;
                    c.X += a + 91;
                    a ^= H.Code(e4);
                }
                H.Move();
                if ((a & 1) == 1)
                {
                    s = (string)(object)c;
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
            c.X += a + 84;
            a ^= H.Code(e2);
        }
        H.Move();
        return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Big> A20(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m20"; int st = 0;
        c.O = s + "17"; s = c.O + "o";
        if ((a & 7) == 0)
        {
            a += int.Parse("x");
        }
        try
        {
            b ^= a + 60;
            a = H.CatchInside(a + 1);
            await Task.Yield(); st = 1;
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            {
                var c2 = new Ctx { X = c.X }; var t = Slot.T[5].Go(c2, b + 3); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S20(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m20";
        c.O = s + "17"; s = c.O + "o";
        if ((a & 7) == 0)
        {
            a += int.Parse("x");
        }
        try
        {
            b ^= a + 60;
            a = H.CatchInside(a + 1);
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[5].GoS(c2, b + 3))); c.X ^= c2.X;
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Guid> A21(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m21"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        a += c.Arr.Length * 61;
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[2].Go(c2, a * 31 + 7); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        a = a * 31 + 40;
        try
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            c.X += a + 69;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Guid S21(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m21";
        a += c.Arr.Length * 61;
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[2].GoS(c2, a * 31 + 7))); c.X ^= c2.X;
        }
        a = a * 31 + 40;
        try
        {
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            c.X += a + 69;
            a ^= H.Code(e2);
        }
        H.Move();
        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<byte> A22(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m22"; int st = 0;
        await Task.Yield(); st = 1;
        for (int i1 = 0; i1 < 3; i1++)
        {
            a = H.CatchInside(a + 34);
            a = H.CatchInside(a + 94);
            if ((a & 1) == 0)
            {
                throw new E1(b);
            }
        }
        await Task.Yield(); st = 1;
        a += c.Arr.Length * 51;
        try
        {
            a += c.Arr.Length * 12;
            try
            {
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                c.O = null; s = c.O.ToString();
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                await Task.Yield(); st = 1;
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            }
            s = (string)(object)c;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        s = H.Mix(s, H.Show(await Slot.T[9].Go(c, (a & 255) + v))); st = 1;
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static byte S22(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m22";
        for (int i1 = 0; i1 < 3; i1++)
        {
            a = H.CatchInside(a + 34);
            a = H.CatchInside(a + 94);
            if ((a & 1) == 0)
            {
                throw new E1(b);
            }
        }
        a += c.Arr.Length * 51;
        try
        {
            a += c.Arr.Length * 12;
            try
            {
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move();
                    H.Move();
                }
                c.O = null; s = c.O.ToString();
            }
            finally
            {
                H.Move();
            }
            s = (string)(object)c;
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        s = H.Mix(s, H.Show(Slot.T[9].GoS(c, (a & 255) + v)));
        H.Move();
        return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<int[]> A23(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m23"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            try
            {
                if ((a & 1) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                s = H.Mix(s, H.Show(await Slot.T[5].Go(c, a))); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    b ^= a + 55;
                    if ((a & 3) != 1)
                    {
                        a += int.Parse("x");
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Yield(); st = 1;
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a ^= H.Code(e4);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            s = H.Mix(s, H.Show(await Slot.T[9].Go(c, (a & 255) + v))); st = 1;
            a += c.Null[1];
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 3) == 0)
            {
                throw new E2(a + 1);
            }
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            a = H.CatchInside(a + 79);
            if ((a & 1) == 1)
            {
                a += c.Null[1];
            }
        }
        try
        {
            if ((b & 7) == 7)
            {
                H.Hit(st); return new[] { a, b, s.Length };
            }
            a = a * 31 + 77;
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            await Task.Yield(); st = 1;
            a += c.Arr.Length * 93;
            a ^= H.Code(e2);
        }
        finally
        {
            a = H.CatchInside(a + 65);
            for (int i1 = 0; i1 < 2; i1++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    s = (string)(object)c;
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
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.X += a + 14;
                }
                await Task.Yield(); st = 1;
            }
        }
        try
        {
            a = a * 31 + 12;
            H.Move(); H.Moved(ref st);
            H.Throw(a);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 1) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            try
            {
                H.Move(); H.Moved(ref st);
                a += c.Arr.Length * 92;
                H.Move(); H.Moved(ref st);
                s = (string)(object)c;
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    if ((a & 3) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 3) != 0)
                    {
                        H.ThrowThrough(a);
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        a += c.Null[1];
                    }
                    await Task.Yield(); st = 1;
                    if ((a & 3) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a ^= H.Code(e4);
                }
                a = a * 31 + 3;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                if ((a & 3) == 1)
                {
                    a += int.Parse("x");
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            a = a * 31 + 3;
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i2 = 0; i2 < 3; i2++)
            {
                if ((a & 3) == 1)
                {
                    H.ThrowThrough(a);
                }
                H.Move(); H.Moved(ref st);
                c.X += a + 59;
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int[] S23(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m23";
        try
        {
            try
            {
                if ((a & 1) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                s = H.Mix(s, H.Show(Slot.T[5].GoS(c, a)));
                try
                {
                    H.Move();
                    H.Move();
                    b ^= a + 55;
                    if ((a & 3) != 1)
                    {
                        a += int.Parse("x");
                    }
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
                    if ((a & 3) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a ^= H.Code(e4);
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a ^= H.Code(e3);
            }
            s = H.Mix(s, H.Show(Slot.T[9].GoS(c, (a & 255) + v)));
            a += c.Null[1];
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((a & 3) == 0)
            {
                throw new E2(a + 1);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            a = H.CatchInside(a + 79);
            if ((a & 1) == 1)
            {
                a += c.Null[1];
            }
        }
        try
        {
            if ((b & 7) == 7)
            {
                return new[] { a, b, s.Length };
            }
            a = a * 31 + 77;
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            a += c.Arr.Length * 93;
            a ^= H.Code(e2);
        }
        finally
        {
            a = H.CatchInside(a + 65);
            for (int i1 = 0; i1 < 2; i1++)
            {
                try
                {
                    H.Move();
                    H.Move();
                    H.Move();
                    s = (string)(object)c;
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
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.X += a + 14;
                }
            }
        }
        try
        {
            a = a * 31 + 12;
            H.Move();
            H.Throw(a);
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((a & 1) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            try
            {
                H.Move();
                a += c.Arr.Length * 92;
                H.Move();
                s = (string)(object)c;
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                try
                {
                    if ((a & 3) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 3) != 0)
                    {
                        H.ThrowThrough(a);
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        a += c.Null[1];
                    }
                    if ((a & 3) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a ^= H.Code(e4);
                }
                a = a * 31 + 3;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                if ((a & 3) == 1)
                {
                    a += int.Parse("x");
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            H.Move();
            a = a * 31 + 3;
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i2 = 0; i2 < 3; i2++)
            {
                if ((a & 3) == 1)
                {
                    H.ThrowThrough(a);
                }
                H.Move();
                c.X += a + 59;
            }
        }
        H.Move();
        return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Pair<string>> A32(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m32"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            try
            {
                await H.Inline(); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 1)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                throw new E1(b);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await Slot.T[29].Go(c, b + 3))); st = 1;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((b & 7) == 5)
                {
                    H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
                }
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                {
                    var c2 = new Ctx { X = c.X }; var t = Slot.T[30].Go(c2, b + 3); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
            }
            if ((a & 3) == 1)
            {
                a += int.Parse("x");
            }
            s = H.Mix(s, a + "57");
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            s = H.Mix(s, a + "90");
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                a = a * 31 + 21;
            }
        }
        H.Move(); H.Moved(ref st);
        try
        {
            H.Move(); H.Moved(ref st);
            for (int i2 = 0; i2 < 2; i2++)
            {
                if ((a & 3) == 0)
                {
                    a /= a - a;
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    s = (string)(object)c;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 3) == 0)
                    {
                        H.Throw(a);
                    }
                    a ^= H.Code(e4);
                }
            }
            await Task.Yield(); st = 1;
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 3) == 1)
            {
                throw new E2(a + 1);
            }
            try
            {
                await Task.Yield(); st = 1;
                try
                {
                    b ^= a + 49;
                    if ((a & 3) != 3)
                    {
                        throw new E2(a + 1);
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        s = (string)(object)c;
                    }
                    if ((a & 3) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    if ((a & 3) == 0)
                    {
                        throw new E1(b);
                    }
                    a ^= H.Code(e4);
                }
                if ((a & 3) == 0)
                {
                    a += int.Parse("x");
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                await Task.Yield(); st = 1;
                c.X += a + 32;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    s = (string)(object)c;
                }
                s = H.Mix(s, a + "99");
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            s = H.Mix(s, a + "14");
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        finally
        {
            b ^= a + 42;
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    a += int.Parse("x");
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
                }
                try
                {
                    c.X += a + 64;
                    c.O = null; s = c.O.ToString();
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
                }
                await Task.Yield(); st = 1;
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<string> S32(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m32";
        try
        {
            try
            {
                try
                {
                    H.Move();
                    if ((a & 7) == 1)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
                throw new E1(b);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                try
                {
                    H.Move();
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    s = H.Mix(s, H.Show(Slot.T[29].GoS(c, b + 3)));
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((b & 7) == 5)
                {
                    return new Pair<string> { A = H.Mix(s, "p"), B = b };
                }
                H.Move();
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[30].GoS(c2, b + 3))); c.X ^= c2.X;
                }
            }
            if ((a & 3) == 1)
            {
                a += int.Parse("x");
            }
            s = H.Mix(s, a + "57");
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            s = H.Mix(s, a + "90");
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                a = a * 31 + 21;
            }
        }
        H.Move();
        try
        {
            H.Move();
            for (int i2 = 0; i2 < 2; i2++)
            {
                if ((a & 3) == 0)
                {
                    a /= a - a;
                }
                try
                {
                    H.Move();
                    s = (string)(object)c;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 3) == 0)
                    {
                        H.Throw(a);
                    }
                    a ^= H.Code(e4);
                }
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            if ((a & 3) == 1)
            {
                throw new E2(a + 1);
            }
            try
            {
                try
                {
                    b ^= a + 49;
                    if ((a & 3) != 3)
                    {
                        throw new E2(a + 1);
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        s = (string)(object)c;
                    }
                    if ((a & 3) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    if ((a & 3) == 0)
                    {
                        throw new E1(b);
                    }
                    a ^= H.Code(e4);
                }
                if ((a & 3) == 0)
                {
                    a += int.Parse("x");
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                c.X += a + 32;
                H.Move();
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    s = (string)(object)c;
                }
                s = H.Mix(s, a + "99");
                H.Move();
                a ^= H.Code(e3);
            }
            s = H.Mix(s, a + "14");
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        finally
        {
            b ^= a + 42;
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move();
                    if ((a & 3) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    a += int.Parse("x");
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                try
                {
                    c.X += a + 64;
                    c.O = null; s = c.O.ToString();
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
                }
            }
        }
        H.Move();
        return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<object> A33(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m33"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        if ((a & 7) == 0)
        {
            a += c.Arr[(b & 7) + 3];
        }
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            a = H.CatchInside(a + 81);
        }
        try
        {
            if ((b & 7) == 6)
            {
                H.Hit(st); return (a & 1) == 0 ? (object)s : a;
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                s = H.Mix(s, H.Show(await Slot.T[3].Go(c, a * 31 + 7).ConfigureAwait(false))); st = 1;
                a += c.Arr[(b & 7) + 3];
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            c.X += a + 98;
            H.Move(); H.Moved(ref st);
            if ((b & 3) == 1)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                try
                {
                    c.O = s + "79"; s = c.O + "o";
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                    throw new E2(a + 1);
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
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                a = H.CatchInside(a + 78);
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                b ^= a + 48;
                a ^= H.Code(e3);
            }
            await Task.Yield(); st = 1;
            try
            {
                await Task.Yield(); st = 1;
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                if ((a & 3) == 1)
                {
                    a += int.Parse("x");
                }
                a ^= H.Code(e3);
            }
        }
        try
        {
            H.Move(); H.Moved(ref st);
        }
        finally
        {
            s = H.Mix(s, H.Show(await Q.A14(c, a ^ b).ConfigureAwait(false))); st = 1;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static object S33(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m33";
        if ((a & 7) == 0)
        {
            a += c.Arr[(b & 7) + 3];
        }
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            a = H.CatchInside(a + 81);
        }
        try
        {
            if ((b & 7) == 6)
            {
                return (a & 1) == 0 ? (object)s : a;
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                s = H.Mix(s, H.Show(Slot.T[3].GoS(c, a * 31 + 7)));
                a += c.Arr[(b & 7) + 3];
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            c.X += a + 98;
            H.Move();
            if ((b & 3) == 1)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                try
                {
                    c.O = s + "79"; s = c.O + "o";
                    H.Move();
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
                    if ((a & 1) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                a = H.CatchInside(a + 78);
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                b ^= a + 48;
                a ^= H.Code(e3);
            }
            try
            {
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                if ((a & 3) == 1)
                {
                    a += int.Parse("x");
                }
                a ^= H.Code(e3);
            }
        }
        try
        {
            H.Move();
        }
        finally
        {
            s = H.Mix(s, H.Show(Q.S14(c, a ^ b)));
        }
        H.Move();
        return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Big> A34(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m34"; int st = 0;
        await H.Inline(); st = 1;
        await Task.Yield(); st = 1;
        try
        {
            a = a * 31 + 27;
            H.Move(); H.Moved(ref st);
            a += int.Parse("x");
        }
        finally
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                c.O = s + "33"; s = c.O + "o";
                a = H.CatchInside(a + 97);
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                await Task.Yield(); st = 1;
            }
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a += c.Arr.Length * 39;
                if ((a & 3) == 0)
                {
                    H.Throw(a);
                }
                if ((a & 3) != 2)
                {
                    a /= a - a;
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                for (int i3 = 0; i3 < 2; i3++)
                {
                    if ((a & 3) == 1)
                    {
                        a += int.Parse("x");
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                b ^= a + 76;
                a ^= H.Code(e3);
            }
        }
        b ^= a + 25;
        try
        {
            c.X += a + 51;
            {
                var c2 = new Ctx { X = c.X }; var t = Slot.T[5].Go(c2, a); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
            if ((a & 3) != 2)
            {
                a /= a - a;
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                H.Move(); H.Moved(ref st);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S34(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m34";
        try
        {
            a = a * 31 + 27;
            H.Move();
            a += int.Parse("x");
        }
        finally
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                c.O = s + "33"; s = c.O + "o";
                a = H.CatchInside(a + 97);
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
            }
            try
            {
                a += c.Arr.Length * 39;
                if ((a & 3) == 0)
                {
                    H.Throw(a);
                }
                if ((a & 3) != 2)
                {
                    a /= a - a;
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                for (int i3 = 0; i3 < 2; i3++)
                {
                    if ((a & 3) == 1)
                    {
                        a += int.Parse("x");
                    }
                    H.Move();
                    H.Move();
                }
                b ^= a + 76;
                a ^= H.Code(e3);
            }
        }
        b ^= a + 25;
        try
        {
            c.X += a + 51;
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[5].GoS(c2, a))); c.X ^= c2.X;
            }
            if ((a & 3) != 2)
            {
                a /= a - a;
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                H.Move();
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
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<object>> A35(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m35"; int st = 0;
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        b ^= a + 94;
        b ^= a + 53;
        try
        {
            s = H.Mix(s, H.Show(await Slot.T[8].Go(c, b))); st = 1;
            await H.Inline(); st = 1;
            s = (string)(object)c;
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            a = H.CatchInside(a + 95);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<object> S35(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m35";
        H.Move();
        b ^= a + 94;
        b ^= a + 53;
        try
        {
            s = H.Mix(s, H.Show(Slot.T[8].GoS(c, b)));
            s = (string)(object)c;
        }
        catch (E1 e2)
        {
            a += e2.V;
            a = H.CatchInside(a + 95);
            H.Move();
            a ^= H.Code(e2);
        }
        H.Move();
        return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<decimal> A36(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m36"; int st = 0;
        await H.Inline(); st = 1;
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[25].Go(c2, (a & 255) + v); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        H.Move(); H.Moved(ref st);
        if ((a & 3) == 1)
        {
            H.Throw(a);
        }
        try
        {
            s = H.Mix(s, a + "41");
            try
            {
                a = a * 31 + 27;
                a /= a - a;
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 7) == 7)
                    {
                        H.Hit(st); return a * 1.5m;
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    a = a * 31 + 26;
                }
                if ((a & 7) == 1)
                {
                    a += int.Parse("x");
                }
                a ^= H.Code(e3);
            }
            for (int i1 = 0; i1 < 2; i1++)
            {
                a += c.Arr.Length * 5;
                c.O = s + "94"; s = c.O + "o";
                if ((b & 7) == 4)
                {
                    H.Hit(st); return a * 1.5m;
                }
            }
            if ((a & 3) != 2)
            {
                a /= a - a;
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            if ((b & 3) == 1)
            {
                throw;
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                if ((a & 7) == 1)
                {
                    s = (string)(object)c;
                }
                try
                {
                    if ((a & 3) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 3)
                    {
                        throw new E2(a + 1);
                    }
                }
                finally
                {
                    await Task.Yield(); st = 1;
                }
            }
            if ((b & 7) == 5)
            {
                H.Hit(st); return a * 1.5m;
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
        }
        try
        {
            H.Move(); H.Moved(ref st);
            throw new E2(a + 1);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Hit(st); return a * 1.5m;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static decimal S36(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m36";
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[25].GoS(c2, (a & 255) + v))); c.X ^= c2.X;
        }
        H.Move();
        if ((a & 3) == 1)
        {
            H.Throw(a);
        }
        try
        {
            s = H.Mix(s, a + "41");
            try
            {
                a = a * 31 + 27;
                a /= a - a;
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                try
                {
                    H.Move();
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    if ((b & 7) == 7)
                    {
                        return a * 1.5m;
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    a = a * 31 + 26;
                }
                if ((a & 7) == 1)
                {
                    a += int.Parse("x");
                }
                a ^= H.Code(e3);
            }
            for (int i1 = 0; i1 < 2; i1++)
            {
                a += c.Arr.Length * 5;
                c.O = s + "94"; s = c.O + "o";
                if ((b & 7) == 4)
                {
                    return a * 1.5m;
                }
            }
            if ((a & 3) != 2)
            {
                a /= a - a;
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            if ((b & 3) == 1)
            {
                throw;
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                if ((a & 7) == 1)
                {
                    s = (string)(object)c;
                }
                try
                {
                    if ((a & 3) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move();
                    if ((a & 3) != 3)
                    {
                        throw new E2(a + 1);
                    }
                }
                finally
                {
                }
            }
            if ((b & 7) == 5)
            {
                return a * 1.5m;
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            if ((a & 7) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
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
            throw new E2(a + 1);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        return a * 1.5m;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Big> A37(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m37"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        a = a * 31 + 27;
        a = H.CatchInside(a + 40);
        H.Move(); H.Moved(ref st);
        try
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, a + "26");
            try
            {
                a += c.Arr.Length * 93;
                await H.Inline(); st = 1;
                try
                {
                    c.X += a + 37;
                    s = H.Mix(s, H.Show(await Q.A23(c, a ^ b).ConfigureAwait(false))); st = 1;
                    a += int.Parse("x");
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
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
                if ((a & 7) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S37(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m37";
        a = a * 31 + 27;
        a = H.CatchInside(a + 40);
        H.Move();
        try
        {
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            s = H.Mix(s, a + "26");
            try
            {
                a += c.Arr.Length * 93;
                try
                {
                    c.X += a + 37;
                    s = H.Mix(s, H.Show(Q.S23(c, a ^ b)));
                    a += int.Parse("x");
                }
                finally
                {
                    H.Move();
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
                if ((a & 7) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Bytes> A38(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m38"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        H.Move(); H.Moved(ref st);
        H.Move(); H.Moved(ref st);
        b ^= a + 44;
        {
            var c2 = new Ctx { X = c.X }; var t = Q.A23(c2, s.Length + a).AsTask(); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        try
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a = H.CatchInside(a + 16);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                c.O = s + "71"; s = c.O + "o";
                await Task.Yield(); st = 1;
                throw new E1(b);
            }
            finally
            {
                s = H.Mix(s, a + "15");
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Bytes S38(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m38";
        H.Move();
        H.Move();
        b ^= a + 44;
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Q.S23(c2, s.Length + a))); c.X ^= c2.X;
        }
        try
        {
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            H.Move();
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            H.Move();
            a = H.CatchInside(a + 16);
            H.Move();
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                c.O = s + "71"; s = c.O + "o";
                throw new E1(b);
            }
            finally
            {
                s = H.Mix(s, a + "15");
            }
        }
        H.Move();
        return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<byte> A39(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m39"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        H.Move(); H.Moved(ref st);
        for (int i1 = 0; i1 < 3; i1++)
        {
            H.Move(); H.Moved(ref st);
            if ((a & 1) == 1)
            {
                H.ThrowDeep(b, 3);
            }
        }
        s = H.Mix(s, H.Show(await Slot.T[25].Go(c, b))); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            await Task.Yield(); st = 1;
            await Task.Yield(); st = 1;
            if ((a & 3) != 0)
            {
                H.Throw(a);
            }
        }
        finally
        {
            c.X += a + 56;
            if ((a & 1) == 1)
            {
                H.ThrowThrough(a);
            }
        }
        try
        {
            H.Move(); H.Moved(ref st);
            try
            {
                b ^= a + 30;
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                    throw new E2(a + 1);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a += int.Parse("x");
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                a = H.CatchInside(a + 59);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            for (int i2 = 0; i2 < 2; i2++)
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 62;
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    c.X += a + 15;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            await Task.Yield(); st = 1;
            c.X += a + 19;
            b ^= a + 39;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Hit(st); return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static byte S39(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m39";
        H.Move();
        for (int i1 = 0; i1 < 3; i1++)
        {
            H.Move();
            if ((a & 1) == 1)
            {
                H.ThrowDeep(b, 3);
            }
        }
        s = H.Mix(s, H.Show(Slot.T[25].GoS(c, b)));
        H.Move();
        try
        {
            if ((a & 3) != 0)
            {
                H.Throw(a);
            }
        }
        finally
        {
            c.X += a + 56;
            if ((a & 1) == 1)
            {
                H.ThrowThrough(a);
            }
        }
        try
        {
            H.Move();
            try
            {
                b ^= a + 30;
                try
                {
                    H.Move();
                    H.Move();
                    throw new E2(a + 1);
                }
                catch (Exception e4) when (H.Filter(a, 2))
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
                try
                {
                    H.Move();
                    H.Move();
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                }
                finally
                {
                    H.Move();
                }
                a = H.CatchInside(a + 59);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
            for (int i2 = 0; i2 < 2; i2++)
            {
                H.Move();
                try
                {
                    H.Move();
                    H.Move();
                    a = a * 31 + 62;
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    c.X += a + 15;
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    H.Move();
                }
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            c.X += a + 19;
            b ^= a + 39;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            H.Move();
            H.Move();
            a ^= H.Code(e2);
        }
        return (byte)a;
    }
}
