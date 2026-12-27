using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading; using System.Threading.Tasks;
public static class Q
{
    [MethodImpl(MethodImplOptions.NoInlining)] public static void QStart() { }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<long> A12(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m12"; int st = 0;
        await H.Inline(); st = 1;
        try
        {
            H.Move(); H.Moved(ref st);
            {
                var c2 = new Ctx { X = c.X }; var t = Slot.T[10].Go(c2, b); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
            a = H.CatchInside(a + 29);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            c.X += a + 24;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, a + "39");
            a ^= H.Code(e2);
        }
        await H.Inline(); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            try
            {
                try
                {
                    b ^= a + 37;
                    H.ThrowThrough(a);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    a = a * 31 + 53;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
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
                c.O = s + "35"; s = c.O + "o";
                s = H.Mix(s, H.Show(await Slot.T[8].Go(c, b + 3))); st = 1;
                if ((a & 3) != 2)
                {
                    a += c.Null[1];
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                c.O = s + "58"; s = c.O + "o";
                H.Move(); H.Moved(ref st);
                if ((a & 7) == 0)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            c.O = s + "35"; s = c.O + "o";
            if ((a & 3) != 0)
            {
                throw new E2(a + 1);
            }
        }
        finally
        {
            H.Move(); H.Moved(ref st);
        }
        H.Hit(st); return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long S12(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m12";
        try
        {
            H.Move();
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[10].GoS(c2, b))); c.X ^= c2.X;
            }
            a = H.CatchInside(a + 29);
        }
        catch (E1 e2)
        {
            a += e2.V;
            c.X += a + 24;
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            s = H.Mix(s, a + "39");
            a ^= H.Code(e2);
        }
        H.Move();
        try
        {
            try
            {
                try
                {
                    b ^= a + 37;
                    H.ThrowThrough(a);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    a = a * 31 + 53;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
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
                c.O = s + "35"; s = c.O + "o";
                s = H.Mix(s, H.Show(Slot.T[8].GoS(c, b + 3)));
                if ((a & 3) != 2)
                {
                    a += c.Null[1];
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                c.O = s + "58"; s = c.O + "o";
                H.Move();
                if ((a & 7) == 0)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            c.O = s + "35"; s = c.O + "o";
            if ((a & 3) != 0)
            {
                throw new E2(a + 1);
            }
        }
        finally
        {
            H.Move();
        }
        return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<long> A13(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m13"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            await Task.Yield(); st = 1;
            c.X += a + 56;
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            if ((b & 3) == 1)
            {
                throw;
            }
            try
            {
                s = H.Mix(s, H.Show(await Slot.T[0].Go(c, s.Length + a))); st = 1;
                s = H.Mix(s, a + "38");
                if ((a & 3) != 1)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            finally
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 1) == 0)
                    {
                        H.Throw(a);
                    }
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
            }
            a ^= H.Code(e2);
        }
        try
        {
            s = H.Mix(s, a + "31");
            a /= a - a;
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            for (int i1 = 0; i1 < 3; i1++)
            {
                c.X += a + 67;
            }
            if ((a & 7) == 0)
            {
                s = (string)(object)c;
            }
            c.X += a + 67;
            a ^= H.Code(e2);
        }
        finally
        {
            await Task.Yield(); st = 1;
        }
        H.Hit(st); return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long S13(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m13";
        try
        {
            c.X += a + 56;
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            if ((b & 3) == 1)
            {
                throw;
            }
            try
            {
                s = H.Mix(s, H.Show(Slot.T[0].GoS(c, s.Length + a)));
                s = H.Mix(s, a + "38");
                if ((a & 3) != 1)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            finally
            {
                try
                {
                    H.Move();
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((a & 1) == 0)
                    {
                        H.Throw(a);
                    }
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
            a ^= H.Code(e2);
        }
        try
        {
            s = H.Mix(s, a + "31");
            a /= a - a;
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            for (int i1 = 0; i1 < 3; i1++)
            {
                c.X += a + 67;
            }
            if ((a & 7) == 0)
            {
                s = (string)(object)c;
            }
            c.X += a + 67;
            a ^= H.Code(e2);
        }
        finally
        {
        }
        return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Big> A14(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m14"; int st = 0;
        s = H.Mix(s, a + "92");
        for (int i1 = 0; i1 < 3; i1++)
        {
            try
            {
                try
                {
                    if ((a & 1) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 7) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    if ((a & 1) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
                if ((b & 7) == 7)
                {
                    H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
                }
                H.ThrowThrough(a);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            H.Move(); H.Moved(ref st);
            try
            {
                await Task.Yield(); st = 1;
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                await H.Inline(); st = 1;
                s = H.Mix(s, a + "86");
                if ((b & 3) == 1)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
        }
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        s = H.Mix(s, H.Show(await Slot.T[8].Go(c, b + 3))); st = 1;
        try
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            if ((a & 3) != 1)
            {
                throw new E1(b);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            try
            {
                try
                {
                    c.X += a + 68;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 0)
                    {
                        H.Throw(a);
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        a += c.Null[1];
                    }
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
                s = (string)(object)c;
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                b ^= a + 41;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S14(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m14";
        s = H.Mix(s, a + "92");
        for (int i1 = 0; i1 < 3; i1++)
        {
            try
            {
                try
                {
                    if ((a & 1) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move();
                    if ((a & 3) != 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    if ((a & 7) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    if ((a & 1) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                if ((b & 7) == 7)
                {
                    return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
                }
                H.ThrowThrough(a);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                H.Move();
                a ^= H.Code(e3);
            }
            H.Move();
            try
            {
            }
            catch (E1 e3)
            {
                a += e3.V;
                s = H.Mix(s, a + "86");
                if ((b & 3) == 1)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
        }
        s = H.Mix(s, H.Show(Slot.T[8].GoS(c, b + 3)));
        try
        {
            H.Move();
            H.Move();
            if ((a & 3) != 1)
            {
                throw new E1(b);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            H.Move();
            try
            {
                try
                {
                    c.X += a + 68;
                    H.Move();
                    if ((a & 3) != 0)
                    {
                        H.Throw(a);
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        a += c.Null[1];
                    }
                    a ^= H.Code(e4);
                }
                H.Move();
                s = (string)(object)c;
            }
            catch (E1 e3)
            {
                a += e3.V;
                b ^= a + 41;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Big> A15(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m15"; int st = 0;
        await Task.Yield(); st = 1;
        c.X += a + 84;
        s = H.Mix(s, a + "17");
        try
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            try
            {
                try
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a += int.Parse("x");
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    if ((a & 1) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    await H.Inline(); st = 1;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a = a * 31 + 23;
                }
                try
                {
                    await Task.Yield(); st = 1;
                    if ((a & 3) != 0)
                    {
                        throw new E1(b);
                    }
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    {
                        var c2 = new Ctx { X = c.X }; var t = Slot.T[7].Go(c2, c.X + b); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    H.Move(); H.Moved(ref st);
                }
                s = H.Mix(s, H.Show(await Slot.T[4].Go(c, a ^ b).ConfigureAwait(false))); st = 1;
                if ((a & 3) != 3)
                {
                    throw new E2(a + 1);
                }
            }
            finally
            {
                if ((a & 7) == 1)
                {
                    a /= a - a;
                }
            }
            if ((a & 3) != 2)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((b & 7) == 3)
            {
                H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
            }
            if ((a & 3) == 1)
            {
                H.ThrowThrough(a);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                if ((a & 1) == 0)
                {
                    H.Throw(a);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    a = H.CatchInside(a + 96);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 3) == 0)
                    {
                        s = (string)(object)c;
                    }
                    H.Move(); H.Moved(ref st);
                    b ^= a + 31;
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
            }
            await Task.Yield(); st = 1;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S15(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m15";
        c.X += a + 84;
        s = H.Mix(s, a + "17");
        try
        {
            try
            {
                try
                {
                    H.Move();
                    a += int.Parse("x");
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    a = a * 31 + 23;
                }
                try
                {
                    if ((a & 3) != 0)
                    {
                        throw new E1(b);
                    }
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[7].GoS(c2, c.X + b))); c.X ^= c2.X;
                    }
                    H.Move();
                }
                s = H.Mix(s, H.Show(Slot.T[4].GoS(c, a ^ b)));
                if ((a & 3) != 3)
                {
                    throw new E2(a + 1);
                }
            }
            finally
            {
                if ((a & 7) == 1)
                {
                    a /= a - a;
                }
            }
            if ((a & 3) != 2)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((b & 7) == 3)
            {
                return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
            }
            if ((a & 3) == 1)
            {
                H.ThrowThrough(a);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                if ((a & 1) == 0)
                {
                    H.Throw(a);
                }
                try
                {
                    H.Move();
                    H.Move();
                    H.Move();
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    a = H.CatchInside(a + 96);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    if ((a & 3) == 0)
                    {
                        s = (string)(object)c;
                    }
                    H.Move();
                    b ^= a + 31;
                    a ^= H.Code(e4);
                }
                H.Move();
            }
        }
        H.Move();
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Guid> A16(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m16"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a += c.Null[1];
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                H.Move(); H.Moved(ref st);
                a += int.Parse("x");
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                s = H.Mix(s, H.Show(await Slot.T[8].Go(c, b))); st = 1;
                {
                    var c2 = new Ctx { X = c.X }; var t = Slot.T[2].Go(c2, (a & 255) + v); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                await H.Inline(); st = 1;
                if ((b & 7) == 6)
                {
                    H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            await Task.Yield(); st = 1;
            try
            {
                if ((b & 7) == 6)
                {
                    H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                }
                if ((a & 1) == 1)
                {
                    a += int.Parse("x");
                }
                try
                {
                    c.X += a + 59;
                    H.Move(); H.Moved(ref st);
                    c.O = s + "84"; s = c.O + "o";
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 7) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 1)
                {
                    a += c.Null[1];
                }
            }
            finally
            {
                if ((a & 1) == 0)
                {
                    H.Throw(a);
                }
            }
            a += int.Parse("x");
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            a += c.Arr.Length * 71;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            b ^= a + 89;
            a ^= H.Code(e2);
        }
        finally
        {
            b ^= a + 43;
            c.O = s + "97"; s = c.O + "o";
        }
        try
        {
            if ((a & 3) == 0)
            {
                H.ThrowThrough(a);
            }
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((a & 7) == 0)
                {
                    a += int.Parse("x");
                }
            }
            a = H.CatchInside(a + 51);
            H.Throw(a);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Guid S16(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m16";
        try
        {
            a += c.Null[1];
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                H.Move();
                a += int.Parse("x");
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                s = H.Mix(s, H.Show(Slot.T[8].GoS(c, b)));
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[2].GoS(c2, (a & 255) + v))); c.X ^= c2.X;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                if ((b & 7) == 6)
                {
                    return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            try
            {
                if ((b & 7) == 6)
                {
                    return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                }
                if ((a & 1) == 1)
                {
                    a += int.Parse("x");
                }
                try
                {
                    c.X += a + 59;
                    H.Move();
                    c.O = s + "84"; s = c.O + "o";
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    if ((a & 7) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 1)
                {
                    a += c.Null[1];
                }
            }
            finally
            {
                if ((a & 1) == 0)
                {
                    H.Throw(a);
                }
            }
            a += int.Parse("x");
        }
        catch (E1 e2)
        {
            a += e2.V;
            H.Move();
            a += c.Arr.Length * 71;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            b ^= a + 89;
            a ^= H.Code(e2);
        }
        finally
        {
            b ^= a + 43;
            c.O = s + "97"; s = c.O + "o";
        }
        try
        {
            if ((a & 3) == 0)
            {
                H.ThrowThrough(a);
            }
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((a & 7) == 0)
                {
                    a += int.Parse("x");
                }
            }
            a = H.CatchInside(a + 51);
            H.Throw(a);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Pair<string>> A17(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m17"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        if ((a & 3) == 0)
        {
            a += c.Null[1];
        }
        H.Move(); H.Moved(ref st);
        a = H.CatchInside(a + 82);
        try
        {
            s = H.Mix(s, H.Show(await Slot.T[2].Go(c, a).ConfigureAwait(false))); st = 1;
            H.Move(); H.Moved(ref st);
            try
            {
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                await H.Inline(); st = 1;
                if ((a & 3) != 3)
                {
                    a /= a - a;
                }
            }
            finally
            {
                a += c.Arr.Length * 54;
            }
            a /= a - a;
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 3) == 0)
            {
                throw new E1(b);
            }
            await Task.Yield(); st = 1;
            try
            {
                s = H.Mix(s, H.Show(await Slot.T[3].Go(c, a))); st = 1;
                if ((a & 3) != 3)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                a += c.Arr.Length * 30;
                H.Move(); H.Moved(ref st);
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 7) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            s = H.Mix(s, a + "46");
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<string> S17(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m17";
        if ((a & 3) == 0)
        {
            a += c.Null[1];
        }
        H.Move();
        a = H.CatchInside(a + 82);
        try
        {
            s = H.Mix(s, H.Show(Slot.T[2].GoS(c, a)));
            H.Move();
            try
            {
                H.Move();
                H.Move();
                if ((a & 3) != 3)
                {
                    a /= a - a;
                }
            }
            finally
            {
                a += c.Arr.Length * 54;
            }
            a /= a - a;
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            if ((a & 3) == 0)
            {
                throw new E1(b);
            }
            try
            {
                s = H.Mix(s, H.Show(Slot.T[3].GoS(c, a)));
                if ((a & 3) != 3)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                a += c.Arr.Length * 30;
                H.Move();
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 7) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            s = H.Mix(s, a + "46");
        }
        H.Move();
        return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<object>> A18(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m18"; int st = 0;
        await Task.Yield(); st = 1;
        if ((b & 7) == 5)
        {
            H.Hit(st); return new Pair<object> { A = (object)a, B = b };
        }
        for (int i1 = 0; i1 < 2; i1++)
        {
            await H.Inline(); st = 1;
            a += c.Arr.Length * 3;
        }
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[2].Go(c2, a ^ b); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        try
        {
            c.X += a + 95;
            a = H.CatchInside(a + 80);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            c.X += a + 36;
            a += c.Arr.Length * 99;
            a ^= H.Code(e2);
        }
        H.Hit(st); return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<object> S18(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m18";
        if ((b & 7) == 5)
        {
            return new Pair<object> { A = (object)a, B = b };
        }
        for (int i1 = 0; i1 < 2; i1++)
        {
            a += c.Arr.Length * 3;
        }
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[2].GoS(c2, a ^ b))); c.X ^= c2.X;
        }
        try
        {
            c.X += a + 95;
            a = H.CatchInside(a + 80);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            c.X += a + 36;
            a += c.Arr.Length * 99;
            a ^= H.Code(e2);
        }
        return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<bool> A19(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m19"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a += int.Parse("x");
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Yield(); st = 1;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, a + "34");
                    {
                        var c2 = new Ctx { X = c.X }; var t = Slot.T[0].Go(c2, (a & 255) + v); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    s = H.Mix(s, H.Show(await Slot.T[11].Go(c, a))); st = 1;
                    if ((a & 3) == 0)
                    {
                        a /= a - a;
                    }
                }
                s = H.Mix(s, a + "51");
                if ((a & 3) != 1)
                {
                    a += int.Parse("x");
                }
            }
            catch (Exception e3) when (H.Filter(v, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    await H.Inline(); st = 1;
                    a /= a - a;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                if ((b & 3) == 3)
                {
                    throw;
                }
                try
                {
                    if ((a & 1) == 0)
                    {
                        a /= a - a;
                    }
                    if ((a & 3) == 1)
                    {
                        throw new E1(b);
                    }
                    if ((a & 3) != 2)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                finally
                {
                    a = H.CatchInside(a + 74);
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            try
            {
                a = H.CatchInside(a + 68);
                try
                {
                    if ((a & 7) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    if ((a & 1) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move(); H.Moved(ref st);
                    a += int.Parse("x");
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a = H.CatchInside(a + 80);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                s = (string)(object)c;
            }
            finally
            {
                H.Move(); H.Moved(ref st);
            }
            H.Move(); H.Moved(ref st);
            s = (string)(object)c;
        }
        finally
        {
            H.Move(); H.Moved(ref st);
        }
        if ((a & 1) == 1)
        {
            throw new E1(b);
        }
        await H.Inline(); st = 1;
        await Task.Yield(); st = 1;
        try
        {
            s = H.Mix(s, a + "3");
            H.Move(); H.Moved(ref st);
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a = H.CatchInside(a + 4);
                }
                if ((a & 3) == 1)
                {
                    throw new E2(a + 1);
                }
                a += c.Arr.Length * 60;
                throw new E1(b);
            }
            finally
            {
                await H.Inline(); st = 1;
                await Task.Yield(); st = 1;
            }
            if ((a & 3) != 0)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        catch (Exception e2) when (H.Filter(v, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            a = H.CatchInside(a + 23);
            if ((b & 7) == 1)
            {
                H.Hit(st); return (a & 1) == 0;
            }
            a ^= H.Code(e2);
        }
        H.Hit(st); return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool S19(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m19";
        try
        {
            try
            {
                try
                {
                    H.Move();
                    H.Move();
                    H.Move();
                    a += int.Parse("x");
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    s = H.Mix(s, a + "34");
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[0].GoS(c2, (a & 255) + v))); c.X ^= c2.X;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    s = H.Mix(s, H.Show(Slot.T[11].GoS(c, a)));
                    if ((a & 3) == 0)
                    {
                        a /= a - a;
                    }
                }
                s = H.Mix(s, a + "51");
                if ((a & 3) != 1)
                {
                    a += int.Parse("x");
                }
            }
            catch (Exception e3) when (H.Filter(v, 2))
            {
                a += H.Code(e3);
                try
                {
                    a /= a - a;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
                if ((b & 3) == 3)
                {
                    throw;
                }
                try
                {
                    if ((a & 1) == 0)
                    {
                        a /= a - a;
                    }
                    if ((a & 3) == 1)
                    {
                        throw new E1(b);
                    }
                    if ((a & 3) != 2)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                finally
                {
                    a = H.CatchInside(a + 74);
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            try
            {
                a = H.CatchInside(a + 68);
                try
                {
                    if ((a & 7) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    if ((a & 1) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move();
                    a += int.Parse("x");
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    H.Move();
                    a = H.CatchInside(a + 80);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    if ((a & 7) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                s = (string)(object)c;
            }
            finally
            {
                H.Move();
            }
            H.Move();
            s = (string)(object)c;
        }
        finally
        {
            H.Move();
        }
        if ((a & 1) == 1)
        {
            throw new E1(b);
        }
        try
        {
            s = H.Mix(s, a + "3");
            H.Move();
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
                    H.Move();
                    a = H.CatchInside(a + 4);
                }
                if ((a & 3) == 1)
                {
                    throw new E2(a + 1);
                }
                a += c.Arr.Length * 60;
                throw new E1(b);
            }
            finally
            {
            }
            if ((a & 3) != 0)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        catch (Exception e2) when (H.Filter(v, 2))
        {
            a += H.Code(e2);
            a = H.CatchInside(a + 23);
            if ((b & 7) == 1)
            {
                return (a & 1) == 0;
            }
            a ^= H.Code(e2);
        }
        return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int[]> A20(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m20"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[4].Go(c2, a); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            a = H.CatchInside(a + 50);
            throw new E2(a + 1);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            a += c.Arr.Length * 53;
            c.X += a + 65;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            {
                var c2 = new Ctx { X = c.X }; var t = Slot.T[3].Go(c2, (a & 255) + v); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
            a = H.CatchInside(a + 5);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        try
        {
            a = H.CatchInside(a + 20);
            throw new E1(b);
        }
        finally
        {
            try
            {
                H.Move(); H.Moved(ref st);
                a += c.Null[1];
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    s = H.Mix(s, a + "53");
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 3) == 0)
                {
                    a /= a - a;
                }
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
            }
            try
            {
                H.Move(); H.Moved(ref st);
                for (int i2 = 0; i2 < 3; i2++)
                {
                    await H.Inline(); st = 1;
                }
                if ((a & 3) != 0)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                for (int i3 = 0; i3 < 2; i3++)
                {
                    if ((a & 1) == 0)
                    {
                        a += int.Parse("x");
                    }
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                c.O = s + "44"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
            }
            a += c.Arr.Length * 50;
        }
        H.Hit(st); return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int[] S20(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m20";
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[4].GoS(c2, a))); c.X ^= c2.X;
        }
        H.Move();
        try
        {
            a = H.CatchInside(a + 50);
            throw new E2(a + 1);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            a += c.Arr.Length * 53;
            c.X += a + 65;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[3].GoS(c2, (a & 255) + v))); c.X ^= c2.X;
            }
            a = H.CatchInside(a + 5);
            H.Move();
            a ^= H.Code(e2);
        }
        try
        {
            a = H.CatchInside(a + 20);
            throw new E1(b);
        }
        finally
        {
            try
            {
                H.Move();
                a += c.Null[1];
            }
            catch (E1 e3)
            {
                a += e3.V;
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    s = H.Mix(s, a + "53");
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                H.Move();
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 3) == 0)
                {
                    a /= a - a;
                }
                H.Move();
                H.Move();
            }
            try
            {
                H.Move();
                for (int i2 = 0; i2 < 3; i2++)
                {
                }
                if ((a & 3) != 0)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                for (int i3 = 0; i3 < 2; i3++)
                {
                    if ((a & 1) == 0)
                    {
                        a += int.Parse("x");
                    }
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                c.O = s + "44"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
                H.Move();
            }
            a += c.Arr.Length * 50;
        }
        return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<object> A21(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m21"; int st = 0;
        H.Move(); H.Moved(ref st);
        for (int i1 = 0; i1 < 2; i1++)
        {
            try
            {
                if ((a & 3) == 0)
                {
                    H.Throw(a);
                }
                throw new E2(a + 1);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    if ((a & 3) == 0)
                    {
                        a += c.Null[1];
                    }
                }
                finally
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                }
                if ((b & 7) == 6)
                {
                    H.Hit(st); return (a & 1) == 0 ? (object)s : a;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
            }
        }
        try
        {
            await Task.Yield(); st = 1;
        }
        finally
        {
            if ((a & 3) == 1)
            {
                throw new E2(a + 1);
            }
            s = H.Mix(s, H.Show(await Slot.T[1].Go(c, s.Length + a))); st = 1;
            try
            {
                s = H.Mix(s, a + "50");
                {
                    var c2 = new Ctx { X = c.X }; var t = Slot.T[2].Go(c2, b); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                if ((a & 3) != 1)
                {
                    a += c.Null[1];
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await H.Inline(); st = 1;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static object S21(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m21";
        H.Move();
        for (int i1 = 0; i1 < 2; i1++)
        {
            try
            {
                if ((a & 3) == 0)
                {
                    H.Throw(a);
                }
                throw new E2(a + 1);
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    if ((a & 3) == 0)
                    {
                        a += c.Null[1];
                    }
                }
                finally
                {
                }
                if ((b & 7) == 6)
                {
                    return (a & 1) == 0 ? (object)s : a;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
            }
        }
        try
        {
        }
        finally
        {
            if ((a & 3) == 1)
            {
                throw new E2(a + 1);
            }
            s = H.Mix(s, H.Show(Slot.T[1].GoS(c, s.Length + a)));
            try
            {
                s = H.Mix(s, a + "50");
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[2].GoS(c2, b))); c.X ^= c2.X;
                }
                if ((a & 3) != 1)
                {
                    a += c.Null[1];
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
        }
        H.Move();
        return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<(string, int)> A22(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m22"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            if ((b & 7) == 6)
            {
                H.Hit(st); return (H.Mix(s, "t"), a);
            }
            try
            {
                a = H.CatchInside(a + 52);
                try
                {
                    await H.Inline(); st = 1;
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    a += c.Arr.Length * 19;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 55;
                    a ^= H.Code(e4);
                }
                try
                {
                    b ^= a + 52;
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
            }
            finally
            {
                s = H.Mix(s, H.Show(await Slot.T[3].Go(c, a))); st = 1;
                for (int i1 = 0; i1 < 3; i1++)
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    c.X += a + 83;
                }
            }
            try
            {
                {
                    var c2 = new Ctx { X = c.X }; var t = Slot.T[2].Go(c2, b); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                await Task.Yield(); st = 1;
                if ((a & 7) == 0)
                {
                    a += int.Parse("x");
                }
                H.ThrowThrough(a);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await H.Inline(); st = 1;
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                a = H.CatchInside(a + 34);
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    if ((a & 7) == 0)
                    {
                        a += int.Parse("x");
                    }
                    if ((a & 3) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    if ((a & 3) != 2)
                    {
                        H.Throw(a);
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    a += c.Arr.Length * 89;
                }
            }
            H.ThrowDeep(b, 3);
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
            for (int i3 = 0; i3 < 2; i3++)
            {
                if ((a & 1) == 0)
                {
                    a += int.Parse("x");
                }
                if ((a & 7) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                try
                {
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    s = H.Mix(s, a + "28");
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 20;
                    a ^= H.Code(e4);
                }
            }
            for (int i4 = 0; i4 < 3; i4++)
            {
                a = a * 31 + 58;
                c.X += a + 10;
            }
            a /= a - a;
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 3) == 0)
            {
                a += int.Parse("x");
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static (string, int) S22(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m22";
        try
        {
            if ((b & 7) == 6)
            {
                return (H.Mix(s, "t"), a);
            }
            try
            {
                a = H.CatchInside(a + 52);
                try
                {
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    a += c.Arr.Length * 19;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    a += c.Arr.Length * 55;
                    a ^= H.Code(e4);
                }
                try
                {
                    b ^= a + 52;
                    H.Move();
                }
                finally
                {
                    H.Move();
                    H.Move();
                    if ((a & 3) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
            }
            finally
            {
                s = H.Mix(s, H.Show(Slot.T[3].GoS(c, a)));
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
                    c.X += a + 83;
                }
            }
            try
            {
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[2].GoS(c2, b))); c.X ^= c2.X;
                }
                if ((a & 7) == 0)
                {
                    a += int.Parse("x");
                }
                H.ThrowThrough(a);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move();
                    H.Move();
                }
                a = H.CatchInside(a + 34);
                try
                {
                    if ((a & 7) == 0)
                    {
                        a += int.Parse("x");
                    }
                    if ((a & 3) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    if ((a & 3) != 2)
                    {
                        H.Throw(a);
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
                    a += c.Arr.Length * 89;
                }
            }
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a ^= H.Code(e2);
        }
        try
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                if ((a & 1) == 0)
                {
                    a += int.Parse("x");
                }
                if ((a & 7) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                try
                {
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    s = H.Mix(s, a + "28");
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a = a * 31 + 20;
                    a ^= H.Code(e4);
                }
            }
            for (int i4 = 0; i4 < 3; i4++)
            {
                a = a * 31 + 58;
                c.X += a + 10;
            }
            a /= a - a;
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            if ((a & 3) == 0)
            {
                a += int.Parse("x");
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<byte> A23(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m23"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                if ((a & 3) != 1)
                {
                    throw new E2(a + 1);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    await Task.Yield(); st = 1;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 3) == 3)
                    {
                        throw;
                    }
                    if ((b & 7) == 2)
                    {
                        H.Hit(st); return (byte)a;
                    }
                    b ^= a + 80;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Throw(a);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a = a * 31 + 22;
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await Slot.T[6].Go(c, (a & 255) + v).ConfigureAwait(false))); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 7) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                c.X += a + 32;
                await Task.Yield(); st = 1;
                a = a * 31 + 79;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                if ((b & 7) == 5)
                {
                    H.Hit(st); return (byte)a;
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        if ((b & 7) == 1)
        {
            H.Hit(st); return (byte)a;
        }
        try
        {
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    s = (string)(object)c;
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    a = a * 31 + 38;
                    a ^= H.Code(e4);
                }
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    await H.Inline(); st = 1;
                    c.O = s + "73"; s = c.O + "o";
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    a += c.Arr.Length * 31;
                    s = H.Mix(s, a + "85");
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a ^= H.Code(e4);
                }
                throw new E1(b);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                s = H.Mix(s, a + "10");
                a = H.CatchInside(a + 95);
                a ^= H.Code(e3);
            }
            finally
            {
                c.O = s + "85"; s = c.O + "o";
            }
            b ^= a + 0;
            if ((a & 3) != 2)
            {
                H.Throw(a);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static byte S23(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m23";
        try
        {
            try
            {
                if ((a & 3) != 1)
                {
                    throw new E2(a + 1);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                try
                {
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((b & 3) == 3)
                    {
                        throw;
                    }
                    if ((b & 7) == 2)
                    {
                        return (byte)a;
                    }
                    b ^= a + 80;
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
            a += c.Arr[(b & 7) + 3];
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                try
                {
                    H.Move();
                    H.Throw(a);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a = a * 31 + 22;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    s = H.Mix(s, H.Show(Slot.T[6].GoS(c, (a & 255) + v)));
                    H.Move();
                }
                if ((a & 7) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                c.X += a + 32;
                a = a * 31 + 79;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                if ((b & 7) == 5)
                {
                    return (byte)a;
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        if ((b & 7) == 1)
        {
            return (byte)a;
        }
        try
        {
            try
            {
                try
                {
                    H.Move();
                    s = (string)(object)c;
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    a = a * 31 + 38;
                    a ^= H.Code(e4);
                }
                try
                {
                    c.O = s + "73"; s = c.O + "o";
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    a += c.Arr.Length * 31;
                    s = H.Mix(s, a + "85");
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    if ((a & 1) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a ^= H.Code(e4);
                }
                throw new E1(b);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                s = H.Mix(s, a + "10");
                a = H.CatchInside(a + 95);
                a ^= H.Code(e3);
            }
            finally
            {
                c.O = s + "85"; s = c.O + "o";
            }
            b ^= a + 0;
            if ((a & 3) != 2)
            {
                H.Throw(a);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        H.Move();
        return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Big> A32(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m32"; int st = 0;
        await Task.Yield(); st = 1;
        for (int i1 = 0; i1 < 3; i1++)
        {
            if ((b & 7) == 2)
            {
                H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
            }
            if ((a & 1) == 0)
            {
                H.Throw(a);
            }
            c.O = s + "39"; s = c.O + "o";
        }
        H.Move(); H.Moved(ref st);
        try
        {
            c.X += a + 39;
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            s = H.Mix(s, H.Show(await Q.A22(c, s.Length + a).ConfigureAwait(false))); st = 1;
            try
            {
                s = H.Mix(s, H.Show(await Slot.T[1].Go(c, c.X + b))); st = 1;
                try
                {
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 3)
                    {
                        a += int.Parse("x");
                    }
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a += c.Arr.Length * 73;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                await Task.Yield(); st = 1;
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    a = a * 31 + 23;
                    H.Move(); H.Moved(ref st);
                    H.ThrowThrough(a);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a += c.Arr.Length * 76;
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "79");
                    a ^= H.Code(e4);
                }
                await Task.Yield(); st = 1;
                if ((a & 7) == 1)
                {
                    s = (string)(object)c;
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            c.O = s + "7"; s = c.O + "o";
            a = a * 31 + 89;
            a ^= H.Code(e2);
        }
        finally
        {
            b ^= a + 76;
            try
            {
                if ((a & 1) == 0)
                {
                    H.ThrowThrough(a);
                }
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 0)
                    {
                        s = (string)(object)c;
                    }
                    if ((a & 3) != 1)
                    {
                        H.Throw(a);
                    }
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
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.O = s + "76"; s = c.O + "o";
                }
                H.Throw(a);
            }
            finally
            {
                s = H.Mix(s, a + "32");
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S32(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m32";
        for (int i1 = 0; i1 < 3; i1++)
        {
            if ((b & 7) == 2)
            {
                return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
            }
            if ((a & 1) == 0)
            {
                H.Throw(a);
            }
            c.O = s + "39"; s = c.O + "o";
        }
        H.Move();
        try
        {
            c.X += a + 39;
        }
        catch (E1 e2)
        {
            a += e2.V;
            s = H.Mix(s, H.Show(Q.S22(c, s.Length + a)));
            try
            {
                s = H.Mix(s, H.Show(Slot.T[1].GoS(c, c.X + b)));
                try
                {
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move();
                    H.Move();
                    if ((a & 3) != 3)
                    {
                        a += int.Parse("x");
                    }
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    a += c.Arr.Length * 73;
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    a = a * 31 + 23;
                    H.Move();
                    H.ThrowThrough(a);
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
                    a += c.Arr.Length * 76;
                    H.Move();
                    s = H.Mix(s, a + "79");
                    a ^= H.Code(e4);
                }
                if ((a & 7) == 1)
                {
                    s = (string)(object)c;
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            c.O = s + "7"; s = c.O + "o";
            a = a * 31 + 89;
            a ^= H.Code(e2);
        }
        finally
        {
            b ^= a + 76;
            try
            {
                if ((a & 1) == 0)
                {
                    H.ThrowThrough(a);
                }
                H.Move();
                try
                {
                    H.Move();
                    H.Move();
                    if ((a & 3) == 0)
                    {
                        s = (string)(object)c;
                    }
                    if ((a & 3) != 1)
                    {
                        H.Throw(a);
                    }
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
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.O = s + "76"; s = c.O + "o";
                }
                H.Throw(a);
            }
            finally
            {
                s = H.Mix(s, a + "32");
            }
        }
        H.Move();
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Bytes> A33(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m33"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            try
            {
                a = a * 31 + 75;
                s = H.Mix(s, a + "82");
                if ((a & 7) == 1)
                {
                    H.ThrowThrough(a);
                }
                a += int.Parse("x");
            }
            finally
            {
                if ((a & 3) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            }
            c.X += a + 29;
            await Task.Yield(); st = 1;
            a += int.Parse("x");
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                await H.Inline(); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((b & 3) == 0)
                    {
                        throw;
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                {
                    var c2 = new Ctx { X = c.X }; var t = Slot.T[26].Go(c2, c.X + b); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                s = (string)(object)c;
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    b ^= a + 26;
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Yield(); st = 1;
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, H.Show(await Slot.T[26].Go(c, c.X + b))); st = 1;
                    if ((b & 3) == 3)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a += int.Parse("x");
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    c.O = s + "58"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    a ^= H.Code(e4);
                }
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
            }
            s = H.Mix(s, a + "83");
            s = H.Mix(s, a + "76");
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, a + "17");
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 7) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            await Task.Yield(); st = 1;
        }
        H.Move(); H.Moved(ref st);
        try
        {
            await H.Inline(); st = 1;
            s = H.Mix(s, a + "18");
            if ((a & 3) != 3)
            {
                H.ThrowThrough(a);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            for (int i2 = 0; i2 < 2; i2++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                    H.Throw(a);
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    c.O = s + "32"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                a = a * 31 + 39;
            }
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
            await Task.Yield(); st = 1;
            await Task.Yield(); st = 1;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Bytes S33(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m33";
        try
        {
            try
            {
                a = a * 31 + 75;
                s = H.Mix(s, a + "82");
                if ((a & 7) == 1)
                {
                    H.ThrowThrough(a);
                }
                a += int.Parse("x");
            }
            finally
            {
                if ((a & 3) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            c.X += a + 29;
            a += int.Parse("x");
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                try
                {
                    H.Move();
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    if ((b & 3) == 0)
                    {
                        throw;
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[26].GoS(c2, c.X + b))); c.X ^= c2.X;
                }
                s = (string)(object)c;
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    H.Move();
                    b ^= a + 26;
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
                    s = H.Mix(s, H.Show(Slot.T[26].GoS(c, c.X + b)));
                    if ((b & 3) == 3)
                    {
                        throw;
                    }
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
                    a += int.Parse("x");
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    c.O = s + "58"; s = c.O + "o";
                    H.Move();
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    a ^= H.Code(e4);
                }
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
                    H.Move();
                    H.Move();
                }
            }
            s = H.Mix(s, a + "83");
            s = H.Mix(s, a + "76");
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            s = H.Mix(s, a + "17");
            H.Move();
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 7) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        H.Move();
        try
        {
            s = H.Mix(s, a + "18");
            if ((a & 3) != 3)
            {
                H.ThrowThrough(a);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            for (int i2 = 0; i2 < 2; i2++)
            {
                try
                {
                    H.Move();
                    H.Throw(a);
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
                    c.O = s + "32"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                a = a * 31 + 39;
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
        }
        H.Move();
        return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<string>> A34(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m34"; int st = 0;
        await H.Inline(); st = 1;
        s = H.Mix(s, H.Show(await Slot.T[9].Go(c, (a & 255) + v).ConfigureAwait(false))); st = 1;
        await Task.Yield(); st = 1;
        await H.Inline(); st = 1;
        await Task.Yield(); st = 1;
        try
        {
            H.Move(); H.Moved(ref st);
            await H.Inline(); st = 1;
            try
            {
                a = a * 31 + 65;
                for (int i1 = 0; i1 < 3; i1++)
                {
                    if ((b & 7) == 7)
                    {
                        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                }
                a += c.Arr.Length * 52;
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                c.O = s + "83"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            finally
            {
                c.X += a + 68;
                a = a * 31 + 93;
                {
                    var c2 = new Ctx { X = c.X }; var t = Slot.T[1].Go(c2, b); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
            }
            if ((a & 3) != 3)
            {
                H.ThrowThrough(a);
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 1) == 1)
            {
                H.Throw(a);
            }
            if ((b & 3) == 1)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(v, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i2 = 0; i2 < 3; i2++)
            {
                await Task.Yield(); st = 1;
                await Task.Yield(); st = 1;
            }
            for (int i3 = 0; i3 < 3; i3++)
            {
                await Task.Yield(); st = 1;
                s = H.Mix(s, a + "40");
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<string> S34(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m34";
        s = H.Mix(s, H.Show(Slot.T[9].GoS(c, (a & 255) + v)));
        try
        {
            H.Move();
            try
            {
                a = a * 31 + 65;
                for (int i1 = 0; i1 < 3; i1++)
                {
                    if ((b & 7) == 7)
                    {
                        return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                }
                a += c.Arr.Length * 52;
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                c.O = s + "83"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            finally
            {
                c.X += a + 68;
                a = a * 31 + 93;
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[1].GoS(c2, b))); c.X ^= c2.X;
                }
            }
            if ((a & 3) != 3)
            {
                H.ThrowThrough(a);
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((a & 1) == 1)
            {
                H.Throw(a);
            }
            if ((b & 3) == 1)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(v, 2))
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i2 = 0; i2 < 3; i2++)
            {
            }
            for (int i3 = 0; i3 < 3; i3++)
            {
                s = H.Mix(s, a + "40");
            }
        }
        H.Move();
        return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<bool> A35(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m35"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            s = H.Mix(s, H.Show(await Q.A20(c, b + 3))); st = 1;
            for (int i1 = 0; i1 < 2; i1++)
            {
                try
                {
                    c.O = s + "58"; s = c.O + "o";
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    c.O = s + "41"; s = c.O + "o";
                    a += c.Arr.Length * 37;
                    a ^= H.Code(e4);
                }
                b ^= a + 18;
                a += c.Arr.Length * 66;
            }
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                try
                {
                    await H.Inline(); st = 1;
                    s = H.Mix(s, H.Show(await Slot.T[4].Go(c, a ^ b).ConfigureAwait(false))); st = 1;
                    await Task.Yield(); st = 1;
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 3) == 1)
                {
                    throw new E1(b);
                }
                if ((a & 3) != 2)
                {
                    s = (string)(object)c;
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 1)
                    {
                        throw new E1(b);
                    }
                    await Task.Yield(); st = 1;
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            if ((a & 3) == 1)
            {
                throw new E1(b);
            }
            a ^= H.Code(e2);
        }
        if ((a & 1) == 1)
        {
            H.Throw(a);
        }
        try
        {
            try
            {
                c.X += a + 92;
                if ((a & 3) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                if ((a & 3) != 3)
                {
                    a += int.Parse("x");
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            await H.Inline(); st = 1;
            a = a * 31 + 94;
            a += c.Null[1];
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 1) == 1)
            {
                throw new E1(b);
            }
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
                if ((a & 3) != 2)
                {
                    H.Throw(a);
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                s = H.Mix(s, a + "7");
                c.X += a + 90;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            if ((a & 3) == 1)
            {
                a /= a - a;
            }
            if ((a & 3) == 1)
            {
                H.Throw(a);
            }
        }
        if ((a & 1) == 0)
        {
            H.Throw(a);
        }
        try
        {
            if ((a & 3) == 1)
            {
                throw new E2(a + 1);
            }
            a = H.CatchInside(a + 6);
            try
            {
                try
                {
                    c.O = s + "61"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 0)
                    {
                        a += c.Arr[(b & 7) + 3];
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
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 40;
                }
                c.O = s + "2"; s = c.O + "o";
                if ((a & 3) != 2)
                {
                    H.Throw(a);
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    if ((b & 7) == 1)
                    {
                        H.Hit(st); return (a & 1) == 0;
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    b ^= a + 83;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    if ((b & 7) == 1)
                    {
                        H.Hit(st); return (a & 1) == 0;
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                await Task.Yield(); st = 1;
            }
            a += c.Arr[(b & 7) + 3];
        }
        finally
        {
            a += c.Arr.Length * 6;
            try
            {
                try
                {
                    b ^= a + 35;
                    a += c.Arr.Length * 59;
                    if ((a & 1) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 22;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 3) != 2)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (Exception e3) when (H.Filter(v, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool S35(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m35";
        try
        {
            s = H.Mix(s, H.Show(Q.S20(c, b + 3)));
            for (int i1 = 0; i1 < 2; i1++)
            {
                try
                {
                    c.O = s + "58"; s = c.O + "o";
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    c.O = s + "41"; s = c.O + "o";
                    a += c.Arr.Length * 37;
                    a ^= H.Code(e4);
                }
                b ^= a + 18;
                a += c.Arr.Length * 66;
            }
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            try
            {
                try
                {
                    s = H.Mix(s, H.Show(Slot.T[4].GoS(c, a ^ b)));
                }
                finally
                {
                    H.Move();
                }
                if ((a & 3) == 1)
                {
                    throw new E1(b);
                }
                if ((a & 3) != 2)
                {
                    s = (string)(object)c;
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move();
                    if ((a & 3) == 1)
                    {
                        throw new E1(b);
                    }
                }
                H.Move();
                a ^= H.Code(e3);
            }
            if ((a & 3) == 1)
            {
                throw new E1(b);
            }
            a ^= H.Code(e2);
        }
        if ((a & 1) == 1)
        {
            H.Throw(a);
        }
        try
        {
            try
            {
                c.X += a + 92;
                if ((a & 3) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                if ((a & 3) != 3)
                {
                    a += int.Parse("x");
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                H.Move();
                a ^= H.Code(e3);
            }
            a = a * 31 + 94;
            a += c.Null[1];
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((a & 1) == 1)
            {
                throw new E1(b);
            }
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
                if ((a & 3) != 2)
                {
                    H.Throw(a);
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                s = H.Mix(s, a + "7");
                c.X += a + 90;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
            if ((a & 3) == 1)
            {
                a /= a - a;
            }
            if ((a & 3) == 1)
            {
                H.Throw(a);
            }
        }
        if ((a & 1) == 0)
        {
            H.Throw(a);
        }
        try
        {
            if ((a & 3) == 1)
            {
                throw new E2(a + 1);
            }
            a = H.CatchInside(a + 6);
            try
            {
                try
                {
                    c.O = s + "61"; s = c.O + "o";
                    H.Move();
                    H.Move();
                    if ((a & 3) != 0)
                    {
                        a += c.Arr[(b & 7) + 3];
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
                finally
                {
                    H.Move();
                    H.Move();
                    a += c.Arr.Length * 40;
                }
                c.O = s + "2"; s = c.O + "o";
                if ((a & 3) != 2)
                {
                    H.Throw(a);
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    if ((b & 7) == 1)
                    {
                        return (a & 1) == 0;
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    H.Move();
                    b ^= a + 83;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    if ((b & 7) == 1)
                    {
                        return (a & 1) == 0;
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
            }
            a += c.Arr[(b & 7) + 3];
        }
        finally
        {
            a += c.Arr.Length * 6;
            try
            {
                try
                {
                    b ^= a + 35;
                    a += c.Arr.Length * 59;
                    if ((a & 1) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a = a * 31 + 22;
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                    H.Move();
                }
                if ((a & 3) != 2)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (Exception e3) when (H.Filter(v, 3))
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
        }
        H.Move();
        return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int> A36(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m36"; int st = 0;
        H.Move(); H.Moved(ref st);
        await Task.Yield(); st = 1;
        try
        {
            a = H.CatchInside(a + 83);
            try
            {
                try
                {
                    {
                        var c2 = new Ctx { X = c.X }; var t = Q.A23(c2, c.X + b); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 41;
                    if ((a & 3) != 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    b ^= a + 30;
                    a ^= H.Code(e4);
                }
                a += c.Null[1];
            }
            finally
            {
                s = H.Mix(s, H.Show(await Q.A22(c, a))); st = 1;
                a = a * 31 + 50;
            }
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    if ((a & 3) == 0)
                    {
                        a += c.Null[1];
                    }
                }
                if ((a & 3) != 2)
                {
                    throw new E1(b);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            throw new E1(b);
        }
        finally
        {
            H.Move(); H.Moved(ref st);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S36(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m36";
        H.Move();
        try
        {
            a = H.CatchInside(a + 83);
            try
            {
                try
                {
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Q.S23(c2, c.X + b))); c.X ^= c2.X;
                    }
                    H.Move();
                    a = a * 31 + 41;
                    if ((a & 3) != 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    b ^= a + 30;
                    a ^= H.Code(e4);
                }
                a += c.Null[1];
            }
            finally
            {
                s = H.Mix(s, H.Show(Q.S22(c, a)));
                a = a * 31 + 50;
            }
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    if ((a & 3) == 0)
                    {
                        a += c.Null[1];
                    }
                }
                if ((a & 3) != 2)
                {
                    throw new E1(b);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                H.Move();
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
            throw new E1(b);
        }
        finally
        {
            H.Move();
        }
        H.Move();
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Guid> A37(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m37"; int st = 0;
        await Task.Yield(); st = 1;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        if ((b & 7) == 0)
        {
            H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
        }
        for (int i1 = 0; i1 < 2; i1++)
        {
            try
            {
                c.X += a + 49;
                await H.Inline(); st = 1;
                throw new E1(b);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                try
                {
                    c.X += a + 68;
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Yield(); st = 1;
                    if ((b & 7) == 6)
                    {
                        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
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
                a ^= H.Code(e3);
            }
        }
        {
            var c2 = new Ctx { X = c.X }; var t = Q.A12(c2, b + 3); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        try
        {
            try
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                    await Task.Yield(); st = 1;
                }
                s = H.Mix(s, H.Show(await Q.A13(c, (a & 255) + v))); st = 1;
                s = (string)(object)c;
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                c.X += a + 10;
                if ((a & 1) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                if ((b & 7) == 6)
                {
                    H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                }
                a ^= H.Code(e3);
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 3) == 1)
            {
                H.ThrowThrough(a);
            }
            try
            {
                try
                {
                    if ((a & 1) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    if ((a & 7) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                if ((b & 7) == 1)
                {
                    H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                }
                a += c.Arr.Length * 17;
                a += int.Parse("x");
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                a = H.CatchInside(a + 68);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
            }
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Guid S37(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m37";
        if ((b & 7) == 0)
        {
            return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
        }
        for (int i1 = 0; i1 < 2; i1++)
        {
            try
            {
                c.X += a + 49;
                throw new E1(b);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                try
                {
                    c.X += a + 68;
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((b & 7) == 6)
                    {
                        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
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
                a ^= H.Code(e3);
            }
        }
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Q.S12(c2, b + 3))); c.X ^= c2.X;
        }
        try
        {
            try
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                }
                s = H.Mix(s, H.Show(Q.S13(c, (a & 255) + v)));
                s = (string)(object)c;
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                c.X += a + 10;
                if ((a & 1) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                if ((b & 7) == 6)
                {
                    return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                }
                a ^= H.Code(e3);
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            if ((a & 3) == 1)
            {
                H.ThrowThrough(a);
            }
            try
            {
                try
                {
                    if ((a & 1) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    if ((a & 7) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                if ((b & 7) == 1)
                {
                    return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                }
                a += c.Arr.Length * 17;
                a += int.Parse("x");
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                a = H.CatchInside(a + 68);
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int> A38(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m38"; int st = 0;
        c.X += a + 81;
        b ^= a + 29;
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[2].Go(c2, c.X + b); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        c.O = s + "77"; s = c.O + "o";
        try
        {
            c.O = s + "85"; s = c.O + "o";
            H.Move(); H.Moved(ref st);
            c.O = s + "48"; s = c.O + "o";
            if ((a & 3) != 3)
            {
                a /= a - a;
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            a = a * 31 + 27;
            a = H.CatchInside(a + 50);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S38(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m38";
        c.X += a + 81;
        b ^= a + 29;
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[2].GoS(c2, c.X + b))); c.X ^= c2.X;
        }
        c.O = s + "77"; s = c.O + "o";
        try
        {
            c.O = s + "85"; s = c.O + "o";
            H.Move();
            c.O = s + "48"; s = c.O + "o";
            if ((a & 3) != 3)
            {
                a /= a - a;
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a = a * 31 + 27;
            a = H.CatchInside(a + 50);
            H.Move();
            a ^= H.Code(e2);
        }
        H.Move();
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<string> A39(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m39"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            try
            {
                if ((b & 7) == 6)
                {
                    H.Hit(st); return H.Mix(s, a + "," + b);
                }
                H.Move(); H.Moved(ref st);
                a += c.Arr[(b & 7) + 3];
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                for (int i1 = 0; i1 < 2; i1++)
                {
                    await Task.Yield(); st = 1;
                }
                H.Move(); H.Moved(ref st);
            }
            c.X += a + 62;
            if ((a & 3) != 1)
            {
                H.Throw(a);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                s = H.Mix(s, a + "99");
                H.ThrowThrough(a);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 1)
                    {
                        throw new E1(b);
                    }
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                await H.Inline(); st = 1;
            }
            a ^= H.Code(e2);
        }
        await H.Inline(); st = 1;
        try
        {
            try
            {
                H.Move(); H.Moved(ref st);
                await Task.Yield(); st = 1;
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                s = H.Mix(s, a + "17");
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i3 = 0; i3 < 2; i3++)
                {
                    c.O = s + "15"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                for (int i4 = 0; i4 < 2; i4++)
                {
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "71");
                }
                try
                {
                    if ((a & 7) == 1)
                    {
                        s = (string)(object)c;
                    }
                    if ((a & 3) != 2)
                    {
                        H.ThrowThrough(a);
                    }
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
                    c.X += a + 98;
                    a ^= H.Code(e4);
                }
            }
            try
            {
                a = H.CatchInside(a + 32);
                await Task.Yield(); st = 1;
                s = H.Mix(s, a + "23");
                H.ThrowThrough(a);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                s = H.Mix(s, H.Show(await Q.A22(c, a).ConfigureAwait(false))); st = 1;
                a = H.CatchInside(a + 28);
                a ^= H.Code(e3);
            }
            try
            {
                await H.Inline(); st = 1;
                s = H.Mix(s, H.Show(await Q.A12(c, a))); st = 1;
                throw new E2(a + 1);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    await Task.Yield(); st = 1;
                    a += c.Null[1];
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 14;
                    if ((a & 7) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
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
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            a /= a - a;
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                a = a * 31 + 82;
                try
                {
                    if ((b & 7) == 7)
                    {
                        H.Hit(st); return H.Mix(s, a + "," + b);
                    }
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a = H.CatchInside(a + 29);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                a += c.Arr.Length * 10;
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 1) == 1)
                {
                    a += c.Null[1];
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    a = H.CatchInside(a + 58);
                    a += int.Parse("x");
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
                    if ((b & 3) == 1)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 7) == 1)
                {
                    a += int.Parse("x");
                }
                a += c.Arr.Length * 70;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 88;
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                b ^= a + 80;
            }
            b ^= a + 32;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string S39(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m39";
        try
        {
            try
            {
                if ((b & 7) == 6)
                {
                    return H.Mix(s, a + "," + b);
                }
                H.Move();
                a += c.Arr[(b & 7) + 3];
            }
            finally
            {
                H.Move();
                for (int i1 = 0; i1 < 2; i1++)
                {
                }
                H.Move();
            }
            c.X += a + 62;
            if ((a & 3) != 1)
            {
                H.Throw(a);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            H.Move();
            try
            {
                s = H.Mix(s, a + "99");
                H.ThrowThrough(a);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move();
                    if ((a & 3) == 1)
                    {
                        throw new E1(b);
                    }
                }
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
            }
            a ^= H.Code(e2);
        }
        try
        {
            try
            {
                H.Move();
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                s = H.Mix(s, a + "17");
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i3 = 0; i3 < 2; i3++)
                {
                    c.O = s + "15"; s = c.O + "o";
                    H.Move();
                    H.Move();
                }
                for (int i4 = 0; i4 < 2; i4++)
                {
                    H.Move();
                    s = H.Mix(s, a + "71");
                }
                try
                {
                    if ((a & 7) == 1)
                    {
                        s = (string)(object)c;
                    }
                    if ((a & 3) != 2)
                    {
                        H.ThrowThrough(a);
                    }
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
                    c.X += a + 98;
                    a ^= H.Code(e4);
                }
            }
            try
            {
                a = H.CatchInside(a + 32);
                s = H.Mix(s, a + "23");
                H.ThrowThrough(a);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                s = H.Mix(s, H.Show(Q.S22(c, a)));
                a = H.CatchInside(a + 28);
                a ^= H.Code(e3);
            }
            try
            {
                s = H.Mix(s, H.Show(Q.S12(c, a)));
                throw new E2(a + 1);
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    a += c.Null[1];
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a += c.Arr.Length * 14;
                    if ((a & 7) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    a ^= H.Code(e4);
                }
                H.Move();
                try
                {
                    H.Move();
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
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                a ^= H.Code(e3);
            }
            a /= a - a;
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            try
            {
                a = a * 31 + 82;
                try
                {
                    if ((b & 7) == 7)
                    {
                        return H.Mix(s, a + "," + b);
                    }
                    H.Move();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a = H.CatchInside(a + 29);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                a += c.Arr.Length * 10;
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                if ((a & 1) == 1)
                {
                    a += c.Null[1];
                }
                try
                {
                    H.Move();
                    a = H.CatchInside(a + 58);
                    a += int.Parse("x");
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
                    if ((b & 3) == 1)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 7) == 1)
                {
                    a += int.Parse("x");
                }
                a += c.Arr.Length * 70;
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                try
                {
                    H.Move();
                    a += c.Arr.Length * 88;
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                b ^= a + 80;
            }
            b ^= a + 32;
            a ^= H.Code(e2);
        }
        H.Move();
        return H.Mix(s, a + "," + b);
    }
}
