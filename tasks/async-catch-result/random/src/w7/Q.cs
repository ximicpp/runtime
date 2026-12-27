using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading; using System.Threading.Tasks;
public static class Q
{
    [MethodImpl(MethodImplOptions.NoInlining)] public static void QStart() { }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<byte> A12(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m12"; int st = 0;
        await Task.Yield(); st = 1;
        await Task.Yield(); st = 1;
        await Task.Yield(); st = 1;
        try
        {
            a += c.Arr.Length * 72;
            a /= a - a;
        }
        finally
        {
            H.Move(); H.Moved(ref st);
            try
            {
                try
                {
                    await Task.Yield(); st = 1;
                    if ((a & 3) != 3)
                    {
                        throw new E1(b);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 4))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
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
                    {
                        var c2 = new Ctx { X = c.X }; var t = Slot.T[10].Go(c2, b); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    s = H.Mix(s, H.Show(await Slot.T[2].Go(c, c.X + b))); st = 1;
                }
                H.Move(); H.Moved(ref st);
                await Task.Yield(); st = 1;
                if ((a & 3) != 2)
                {
                    H.Throw(a);
                }
            }
            finally
            {
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Throw(a);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 0)
                    {
                        a += int.Parse("x");
                    }
                    await H.Inline(); st = 1;
                }
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static byte S12(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m12";
        try
        {
            a += c.Arr.Length * 72;
            a /= a - a;
        }
        finally
        {
            H.Move();
            try
            {
                try
                {
                    if ((a & 3) != 3)
                    {
                        throw new E1(b);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 4))
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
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
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[10].GoS(c2, b))); c.X ^= c2.X;
                    }
                    s = H.Mix(s, H.Show(Slot.T[2].GoS(c, c.X + b)));
                }
                H.Move();
                if ((a & 3) != 2)
                {
                    H.Throw(a);
                }
            }
            finally
            {
                try
                {
                    H.Throw(a);
                }
                finally
                {
                    H.Move();
                    if ((a & 3) == 0)
                    {
                        a += int.Parse("x");
                    }
                }
            }
        }
        H.Move();
        return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<long> A13(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m13"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    a += c.Arr.Length * 28;
                }
                a = H.CatchInside(a + 47);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 3) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                a ^= H.Code(e3);
            }
            if ((a & 1) == 1)
            {
                a += c.Null[1];
            }
            for (int i2 = 0; i2 < 2; i2++)
            {
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.ThrowDeep(b, 3);
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    c.X += a + 61;
                    a = H.CatchInside(a + 7);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 25;
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
            }
            a += c.Null[1];
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += int.Parse("x");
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
                    b ^= a + 66;
                }
                if ((a & 3) != 1)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 6))
            {
                H.Caught(ref st); a += e3.V;
                b ^= a + 78;
                if ((b & 7) == 3)
                {
                    H.Hit(st); return ((long)a << 33) ^ b;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((b & 7) == 6)
                {
                    H.Hit(st); return ((long)a << 33) ^ b;
                }
                a ^= H.Code(e3);
            }
            try
            {
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    c.X += a + 97;
                    if ((a & 3) != 2)
                    {
                        a += c.Null[1];
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 3) == 0)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                try
                {
                    s = H.Mix(s, a + "91");
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await Slot.T[8].Go(c, a ^ b))); st = 1;
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    s = H.Mix(s, a + "32");
                }
                s = H.Mix(s, H.Show(await Slot.T[0].Go(c, a))); st = 1;
            }
            catch (E1 e3) when (H.Filter(e3.V, 6))
            {
                H.Caught(ref st); a += e3.V;
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a += c.Arr.Length * 12;
                if ((b & 3) == 0)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    throw new E1(b);
                }
                b ^= a + 69;
                if ((a & 1) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                a ^= H.Code(e3);
            }
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    if ((b & 7) == 0)
                    {
                        H.Hit(st); return ((long)a << 33) ^ b;
                    }
                    H.Move(); H.Moved(ref st);
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
            }
            a ^= H.Code(e2);
        }
        finally
        {
            c.O = s + "45"; s = c.O + "o";
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            for (int i4 = 0; i4 < 2; i4++)
            {
                b ^= a + 8;
                await Task.Yield(); st = 1;
            }
        }
        try
        {
            if ((b & 7) == 3)
            {
                H.Hit(st); return ((long)a << 33) ^ b;
            }
            c.X += a + 99;
            try
            {
                if ((a & 1) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                if ((a & 7) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                if ((a & 3) != 0)
                {
                    a /= a - a;
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                s = H.Mix(s, a + "82");
                a = a * 31 + 76;
                a ^= H.Code(e3);
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 3) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                if ((a & 7) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                H.Move(); H.Moved(ref st);
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long S13(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m13";
        H.Move();
        try
        {
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    a += c.Arr.Length * 28;
                }
                a = H.CatchInside(a + 47);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                if ((a & 3) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                a ^= H.Code(e3);
            }
            if ((a & 1) == 1)
            {
                a += c.Null[1];
            }
            for (int i2 = 0; i2 < 2; i2++)
            {
                H.Move();
                try
                {
                    H.Move();
                    H.ThrowDeep(b, 3);
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    c.X += a + 61;
                    a = H.CatchInside(a + 7);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    a += c.Arr.Length * 25;
                    a ^= H.Code(e4);
                }
                H.Move();
            }
            a += c.Null[1];
        }
        catch (E1 e2)
        {
            a += e2.V;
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
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    b ^= a + 66;
                }
                if ((a & 3) != 1)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 6))
            {
                a += e3.V;
                b ^= a + 78;
                if ((b & 7) == 3)
                {
                    return ((long)a << 33) ^ b;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((b & 7) == 6)
                {
                    return ((long)a << 33) ^ b;
                }
                a ^= H.Code(e3);
            }
            try
            {
                try
                {
                    c.X += a + 97;
                    if ((a & 3) != 2)
                    {
                        a += c.Null[1];
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((b & 3) == 0)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                try
                {
                    s = H.Mix(s, a + "91");
                    H.Move();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    s = H.Mix(s, H.Show(Slot.T[8].GoS(c, a ^ b)));
                    a ^= H.Code(e4);
                }
                finally
                {
                    s = H.Mix(s, a + "32");
                }
                s = H.Mix(s, H.Show(Slot.T[0].GoS(c, a)));
            }
            catch (E1 e3) when (H.Filter(e3.V, 6))
            {
                a += e3.V;
                a += c.Arr.Length * 12;
                if ((b & 3) == 0)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    throw new E1(b);
                }
                b ^= a + 69;
                if ((a & 1) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                a ^= H.Code(e3);
            }
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    if ((b & 7) == 0)
                    {
                        return ((long)a << 33) ^ b;
                    }
                    H.Move();
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            a ^= H.Code(e2);
        }
        finally
        {
            c.O = s + "45"; s = c.O + "o";
            for (int i4 = 0; i4 < 2; i4++)
            {
                b ^= a + 8;
            }
        }
        try
        {
            if ((b & 7) == 3)
            {
                return ((long)a << 33) ^ b;
            }
            c.X += a + 99;
            try
            {
                if ((a & 1) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                if ((a & 7) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                if ((a & 3) != 0)
                {
                    a /= a - a;
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                s = H.Mix(s, a + "82");
                a = a * 31 + 76;
                a ^= H.Code(e3);
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((a & 3) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i5 = 0; i5 < 3; i5++)
            {
                if ((a & 7) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                H.Move();
            }
        }
        H.Move();
        return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<(string, int)> A14(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m14"; int st = 0;
        await H.Inline(); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            await Task.Yield(); st = 1;
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, H.Show(await Slot.T[7].Go(c, b + 3))); st = 1;
            try
            {
                await Task.Yield(); st = 1;
                a += c.Arr[(b & 7) + 3];
            }
            catch (E1 e3) when (H.Filter(e3.V, 5))
            {
                H.Caught(ref st); a += e3.V;
                for (int i1 = 0; i1 < 2; i1++)
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    if ((b & 7) == 2)
                    {
                        H.Hit(st); return (H.Mix(s, "t"), a);
                    }
                }
                if ((b & 7) == 4)
                {
                    H.Hit(st); return (H.Mix(s, "t"), a);
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                if ((a & 7) == 0)
                {
                    s = (string)(object)c;
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    s = (string)(object)c;
                }
                finally
                {
                    a += c.Arr.Length * 35;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 1)
                    {
                        a += int.Parse("x");
                    }
                }
                await H.Inline(); st = 1;
                H.ThrowThrough(a);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            H.Move(); H.Moved(ref st);
        }
        H.Move(); H.Moved(ref st);
        try
        {
            s = H.Mix(s, a + "41");
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                s = H.Mix(s, a + "72");
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, a + "64");
                    a ^= H.Code(e4);
                }
                s = H.Mix(s, H.Show(await Slot.T[9].Go(c, a ^ b))); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    s = H.Mix(s, a + "65");
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                a = H.CatchInside(a + 77);
            }
            a = H.CatchInside(a + 80);
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            a = a * 31 + 39;
            if ((b & 3) == 0)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static (string, int) S14(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m14";
        H.Move();
        try
        {
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            s = H.Mix(s, H.Show(Slot.T[7].GoS(c, b + 3)));
            try
            {
                a += c.Arr[(b & 7) + 3];
            }
            catch (E1 e3) when (H.Filter(e3.V, 5))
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
                if ((b & 7) == 4)
                {
                    return (H.Mix(s, "t"), a);
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                if ((a & 7) == 0)
                {
                    s = (string)(object)c;
                }
                try
                {
                    H.Move();
                    s = (string)(object)c;
                }
                finally
                {
                    a += c.Arr.Length * 35;
                    H.Move();
                    if ((a & 3) == 1)
                    {
                        a += int.Parse("x");
                    }
                }
                H.ThrowThrough(a);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 2))
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
            H.Move();
        }
        H.Move();
        try
        {
            s = H.Mix(s, a + "41");
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                s = H.Mix(s, a + "72");
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    H.Move();
                    H.Move();
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    a += H.Code(e4);
                    s = H.Mix(s, a + "64");
                    a ^= H.Code(e4);
                }
                s = H.Mix(s, H.Show(Slot.T[9].GoS(c, a ^ b)));
                try
                {
                    H.Move();
                    H.Move();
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
                for (int i3 = 0; i3 < 3; i3++)
                {
                    s = H.Mix(s, a + "65");
                    H.Move();
                }
                a = H.CatchInside(a + 77);
            }
            a = H.CatchInside(a + 80);
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            a += H.Code(e2);
            a = a * 31 + 39;
            if ((b & 3) == 0)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<T> A15<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m15"; int st = 0;
        await Task.Yield(); st = 1;
        a += c.Arr.Length * 70;
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[10].Go(c2, a ^ b); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        try
        {
            H.Move(); H.Moved(ref st);
            H.ThrowThrough(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 1) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    await Task.Yield(); st = 1;
                    await Task.Yield(); st = 1;
                }
                finally
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                }
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                    b ^= a + 31;
                    await Task.Yield(); st = 1;
                }
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a += int.Parse("x");
                }
                finally
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                }
                if ((b & 7) == 3)
                {
                    H.Hit(st); return x;
                }
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
            }
            a ^= H.Code(e2);
        }
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S15<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m15";
        a += c.Arr.Length * 70;
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[10].GoS(c2, a ^ b))); c.X ^= c2.X;
        }
        try
        {
            H.Move();
            H.ThrowThrough(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            if ((a & 1) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                }
                finally
                {
                }
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                    b ^= a + 31;
                }
                try
                {
                    a += int.Parse("x");
                }
                finally
                {
                }
                if ((b & 7) == 3)
                {
                    return x;
                }
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
                H.Move();
            }
            a ^= H.Code(e2);
        }
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<string> A16(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m16"; int st = 0;
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            await Task.Yield(); st = 1;
            H.Move(); H.Moved(ref st);
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            await Task.Yield(); st = 1;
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
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a += int.Parse("x");
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                H.Caught(ref st); a += H.Code(e3);
                s = H.Mix(s, H.Show(await Slot.T[5].Go(c, a * 31 + 7).ConfigureAwait(false))); st = 1;
                if ((a & 1) == 0)
                {
                    throw new E1(b);
                }
                a ^= H.Code(e3);
            }
        }
        try
        {
            s = H.Mix(s, H.Show(await Slot.T[4].Go(c, s.Length + a))); st = 1;
            a /= a - a;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            a = a * 31 + 8;
            if ((a & 3) == 1)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        finally
        {
            s = H.Mix(s, a + "16");
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    a = a * 31 + 34;
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 0)
                {
                    s = (string)(object)c;
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 1)
                    {
                        s = (string)(object)c;
                    }
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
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
                    c.O = s + "95"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                for (int i1 = 0; i1 < 2; i1++)
                {
                    if ((a & 3) == 1)
                    {
                        a += int.Parse("x");
                    }
                    H.Move(); H.Moved(ref st);
                }
                for (int i2 = 0; i2 < 3; i2++)
                {
                    c.O = s + "26"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 1)
                    {
                        a += c.Null[1];
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    c.O = s + "44"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    a = H.CatchInside(a + 30);
                    await Task.Yield(); st = 1;
                    if ((a & 1) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "1");
                    H.Throw(a);
                }
                finally
                {
                    c.O = s + "39"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                }
                s = H.Mix(s, a + "56");
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string S16(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m16";
        H.Move();
        try
        {
            H.Move();
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            a += e2.V;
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
            try
            {
                a += int.Parse("x");
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                a += H.Code(e3);
                s = H.Mix(s, H.Show(Slot.T[5].GoS(c, a * 31 + 7)));
                if ((a & 1) == 0)
                {
                    throw new E1(b);
                }
                a ^= H.Code(e3);
            }
        }
        try
        {
            s = H.Mix(s, H.Show(Slot.T[4].GoS(c, s.Length + a)));
            a /= a - a;
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a = a * 31 + 8;
            if ((a & 3) == 1)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        finally
        {
            s = H.Mix(s, a + "16");
            try
            {
                try
                {
                    H.Move();
                    H.Move();
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a = a * 31 + 34;
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 0)
                {
                    s = (string)(object)c;
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                H.Move();
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    if ((a & 7) == 1)
                    {
                        s = (string)(object)c;
                    }
                    H.Move();
                    if ((a & 3) != 0)
                    {
                        c.O = null; s = c.O.ToString();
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
                    H.Move();
                    c.O = s + "95"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                for (int i1 = 0; i1 < 2; i1++)
                {
                    if ((a & 3) == 1)
                    {
                        a += int.Parse("x");
                    }
                    H.Move();
                }
                for (int i2 = 0; i2 < 3; i2++)
                {
                    c.O = s + "26"; s = c.O + "o";
                    H.Move();
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move();
                    if ((a & 7) == 1)
                    {
                        a += c.Null[1];
                    }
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
                    c.O = s + "44"; s = c.O + "o";
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    a = H.CatchInside(a + 30);
                    if ((a & 1) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                try
                {
                    H.Move();
                    s = H.Mix(s, a + "1");
                    H.Throw(a);
                }
                finally
                {
                    c.O = s + "39"; s = c.O + "o";
                    H.Move();
                }
                s = H.Mix(s, a + "56");
            }
        }
        H.Move();
        return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<(string, int)> A17(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m17"; int st = 0;
        await Task.Yield(); st = 1;
        a = a * 31 + 59;
        try
        {
            c.O = s + "42"; s = c.O + "o";
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                try
                {
                    a = H.CatchInside(a + 41);
                    a = a * 31 + 82;
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a += c.Arr.Length * 50;
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                s = H.Mix(s, H.Show(await Slot.T[10].Go(c, a ^ b))); st = 1;
                if ((a & 3) != 2)
                {
                    s = (string)(object)c;
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                s = H.Mix(s, a + "32");
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    b ^= a + 63;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 0)
                    {
                        throw new E2(a + 1);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                await H.Inline(); st = 1;
                a += c.Arr.Length * 78;
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            c.O = s + "53"; s = c.O + "o";
            try
            {
                H.Move(); H.Moved(ref st);
                if ((a & 3) != 1)
                {
                    s = (string)(object)c;
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 6))
            {
                H.Caught(ref st); a += e3.V;
                a = a * 31 + 69;
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                if ((a & 7) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            await H.Inline(); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((b & 7) == 7)
            {
                H.Hit(st); return (H.Mix(s, "t"), a);
            }
            a ^= H.Code(e2);
        }
        a = H.CatchInside(a + 47);
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[6].Go(c2, (a & 255) + v); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        try
        {
            if ((a & 3) == 1)
            {
                throw new E1(b);
            }
            if ((a & 3) != 1)
            {
                H.ThrowThrough(a);
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 3) == 1)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((b & 7) == 1)
            {
                H.Hit(st); return (H.Mix(s, "t"), a);
            }
            try
            {
                c.X += a + 17;
                try
                {
                    if ((a & 1) == 0)
                    {
                        a += int.Parse("x");
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 3)
                    {
                        throw new E1(b);
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a = a * 31 + 1;
                    a ^= H.Code(e4);
                }
                try
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    c.O = s + "43"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a += c.Null[1];
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                H.Caught(ref st); a += H.Code(e3);
                a = H.CatchInside(a + 45);
                a = H.CatchInside(a + 41);
                a ^= H.Code(e3);
            }
            c.O = s + "31"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                H.Move(); H.Moved(ref st);
                try
                {
                    a += c.Arr.Length * 33;
                    a = H.CatchInside(a + 37);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                H.Move(); H.Moved(ref st);
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static (string, int) S17(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m17";
        a = a * 31 + 59;
        try
        {
            c.O = s + "42"; s = c.O + "o";
            try
            {
                try
                {
                    a = H.CatchInside(a + 41);
                    a = a * 31 + 82;
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a += c.Arr.Length * 50;
                    H.Move();
                    a ^= H.Code(e4);
                }
                s = H.Mix(s, H.Show(Slot.T[10].GoS(c, a ^ b)));
                if ((a & 3) != 2)
                {
                    s = (string)(object)c;
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                s = H.Mix(s, a + "32");
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move();
                    b ^= a + 63;
                    H.Move();
                    if ((a & 3) != 0)
                    {
                        throw new E2(a + 1);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
                a += c.Arr.Length * 78;
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            c.O = s + "53"; s = c.O + "o";
            try
            {
                H.Move();
                if ((a & 3) != 1)
                {
                    s = (string)(object)c;
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 6))
            {
                a += e3.V;
                a = a * 31 + 69;
                H.Move();
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 1) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                if ((a & 7) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                H.Move();
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((b & 7) == 7)
            {
                return (H.Mix(s, "t"), a);
            }
            a ^= H.Code(e2);
        }
        a = H.CatchInside(a + 47);
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[6].GoS(c2, (a & 255) + v))); c.X ^= c2.X;
        }
        try
        {
            if ((a & 3) == 1)
            {
                throw new E1(b);
            }
            if ((a & 3) != 1)
            {
                H.ThrowThrough(a);
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((a & 3) == 1)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 3))
        {
            a += H.Code(e2);
            if ((b & 7) == 1)
            {
                return (H.Mix(s, "t"), a);
            }
            try
            {
                c.X += a + 17;
                try
                {
                    if ((a & 1) == 0)
                    {
                        a += int.Parse("x");
                    }
                    H.Move();
                    H.Move();
                    if ((a & 3) != 3)
                    {
                        throw new E1(b);
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a = a * 31 + 1;
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    c.O = s + "43"; s = c.O + "o";
                    H.Move();
                    a ^= H.Code(e4);
                }
                a += c.Null[1];
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                a += H.Code(e3);
                a = H.CatchInside(a + 45);
                a = H.CatchInside(a + 41);
                a ^= H.Code(e3);
            }
            c.O = s + "31"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                H.Move();
                try
                {
                    a += c.Arr.Length * 33;
                    a = H.CatchInside(a + 37);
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
                }
                H.Move();
            }
        }
        H.Move();
        return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<bool> A18(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m18"; int st = 0;
        await Task.Yield(); st = 1;
        if ((a & 7) == 1)
        {
            a += int.Parse("x");
        }
        try
        {
            try
            {
                await Task.Yield(); st = 1;
                H.Move(); H.Moved(ref st);
                throw new E2(a + 1);
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await Slot.T[6].Go(c, (a & 255) + v))); st = 1;
                a = H.CatchInside(a + 61);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    b ^= a + 93;
                    if ((b & 7) == 4)
                    {
                        H.Hit(st); return (a & 1) == 0;
                    }
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 2)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                b ^= a + 99;
                a ^= H.Code(e3);
            }
            s = H.Mix(s, H.Show(await Slot.T[1].Go(c, (a & 255) + v))); st = 1;
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((b & 7) == 4)
                {
                    H.Hit(st); return (a & 1) == 0;
                }
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            if ((b & 3) == 2)
            {
                throw;
            }
            s = H.Mix(s, a + "85");
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            b ^= a + 0;
            try
            {
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                if ((a & 3) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                a /= a - a;
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    a /= a - a;
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            try
            {
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                    a /= a - a;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a = a * 31 + 51;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 0)
                    {
                        H.Throw(a);
                    }
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                await Task.Yield(); st = 1;
                c.O = null; s = c.O.ToString();
            }
            finally
            {
                await Task.Yield(); st = 1;
                await H.Inline(); st = 1;
                try
                {
                    if ((a & 3) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    H.Throw(a);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 3) == 0)
                    {
                        s = (string)(object)c;
                    }
                    if ((a & 7) == 1)
                    {
                        throw new E2(a + 1);
                    }
                }
            }
            b ^= a + 26;
            if ((a & 3) != 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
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
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 3)
                    {
                        H.ThrowThrough(a);
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    c.X += a + 12;
                    if ((a & 3) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 1) == 0)
                {
                    H.ThrowThrough(a);
                }
                throw new E2(a + 1);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    if ((a & 3) == 0)
                    {
                        a += int.Parse("x");
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    c.O = s + "1"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                }
                if ((a & 3) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                if ((a & 1) == 0)
                {
                    a /= a - a;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                await Task.Yield(); st = 1;
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            }
            if ((a & 3) == 1)
            {
                a += c.Null[1];
            }
            try
            {
                H.Move(); H.Moved(ref st);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                a = a * 31 + 62;
                try
                {
                    c.O = s + "78"; s = c.O + "o";
                    H.ThrowDeep(b, 3);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a += c.Arr.Length * 17;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                s = H.Mix(s, a + "19");
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool S18(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m18";
        if ((a & 7) == 1)
        {
            a += int.Parse("x");
        }
        try
        {
            try
            {
                H.Move();
                throw new E2(a + 1);
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                H.Move();
                s = H.Mix(s, H.Show(Slot.T[6].GoS(c, (a & 255) + v)));
                a = H.CatchInside(a + 61);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    b ^= a + 93;
                    if ((b & 7) == 4)
                    {
                        return (a & 1) == 0;
                    }
                    H.Move();
                    if ((a & 3) != 2)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                b ^= a + 99;
                a ^= H.Code(e3);
            }
            s = H.Mix(s, H.Show(Slot.T[1].GoS(c, (a & 255) + v)));
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((b & 7) == 4)
                {
                    return (a & 1) == 0;
                }
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            if ((b & 3) == 2)
            {
                throw;
            }
            s = H.Mix(s, a + "85");
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            b ^= a + 0;
            try
            {
                H.Move();
                H.Move();
                if ((a & 3) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                a /= a - a;
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    a /= a - a;
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            try
            {
                H.Move();
                try
                {
                    H.Move();
                    a /= a - a;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a = a * 31 + 51;
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 0)
                    {
                        H.Throw(a);
                    }
                    H.Move();
                    if ((a & 1) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                c.O = null; s = c.O.ToString();
            }
            finally
            {
                try
                {
                    if ((a & 3) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    H.Throw(a);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 3) == 0)
                    {
                        s = (string)(object)c;
                    }
                    if ((a & 7) == 1)
                    {
                        throw new E2(a + 1);
                    }
                }
            }
            b ^= a + 26;
            if ((a & 3) != 0)
            {
                a += c.Arr[(b & 7) + 3];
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
                    H.Move();
                    if ((a & 3) != 3)
                    {
                        H.ThrowThrough(a);
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    c.X += a + 12;
                    if ((a & 3) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                if ((a & 1) == 0)
                {
                    H.ThrowThrough(a);
                }
                throw new E2(a + 1);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    if ((a & 3) == 0)
                    {
                        a += int.Parse("x");
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    c.O = s + "1"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    H.Move();
                }
                if ((a & 3) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                if ((a & 1) == 0)
                {
                    a /= a - a;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
            }
            if ((a & 3) == 1)
            {
                a += c.Null[1];
            }
            try
            {
                H.Move();
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a = a * 31 + 62;
                try
                {
                    c.O = s + "78"; s = c.O + "o";
                    H.ThrowDeep(b, 3);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a += c.Arr.Length * 17;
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
                s = H.Mix(s, a + "19");
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        H.Move();
        return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int[]> A19(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m19"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            s = H.Mix(s, H.Show(await Slot.T[3].Go(c, a))); st = 1;
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            a = a * 31 + 15;
            try
            {
                s = H.Mix(s, H.Show(await Slot.T[0].Go(c, a ^ b))); st = 1;
                H.ThrowThrough(a);
            }
            catch (E1 e3) when (H.Filter(e3.V, 4))
            {
                H.Caught(ref st); a += e3.V;
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, a + "34");
            a = a * 31 + 25;
            if ((a & 3) == 1)
            {
                a /= a - a;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            c.X += a + 69;
            await H.Inline(); st = 1;
            for (int i1 = 0; i1 < 3; i1++)
            {
                H.Move(); H.Moved(ref st);
                if ((a & 3) == 0)
                {
                    s = (string)(object)c;
                }
            }
        }
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                a = H.CatchInside(a + 64);
                try
                {
                    if ((b & 7) == 6)
                    {
                        H.Hit(st); return new[] { a, b, s.Length };
                    }
                    H.Move(); H.Moved(ref st);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    c.O = s + "71"; s = c.O + "o";
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    if ((a & 3) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 3) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                await Task.Yield(); st = 1;
                H.ThrowDeep(b, 3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((b & 7) == 4)
                {
                    H.Hit(st); return new[] { a, b, s.Length };
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                try
                {
                    if ((a & 3) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    a += c.Arr.Length * 67;
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    s = H.Mix(s, a + "84");
                    H.Move(); H.Moved(ref st);
                    throw new E1(b);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 7) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    c.O = s + "16"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 6))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 7) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    await H.Inline(); st = 1;
                    b ^= a + 39;
                    H.Move(); H.Moved(ref st);
                }
            }
        }
        await H.Inline(); st = 1;
        try
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            c.O = s + "63"; s = c.O + "o";
        }
        catch (E1 e2) when (H.Filter(e2.V, 4))
        {
            H.Caught(ref st); a += e2.V;
            if ((b & 3) == 3)
            {
                throw;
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
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Hit(st); return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int[] S19(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m19";
        try
        {
            s = H.Mix(s, H.Show(Slot.T[3].GoS(c, a)));
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            a += e2.V;
            a = a * 31 + 15;
            try
            {
                s = H.Mix(s, H.Show(Slot.T[0].GoS(c, a ^ b)));
                H.ThrowThrough(a);
            }
            catch (E1 e3) when (H.Filter(e3.V, 4))
            {
                a += e3.V;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            s = H.Mix(s, a + "34");
            a = a * 31 + 25;
            if ((a & 3) == 1)
            {
                a /= a - a;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            c.X += a + 69;
            for (int i1 = 0; i1 < 3; i1++)
            {
                H.Move();
                if ((a & 3) == 0)
                {
                    s = (string)(object)c;
                }
            }
        }
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                a = H.CatchInside(a + 64);
                try
                {
                    if ((b & 7) == 6)
                    {
                        return new[] { a, b, s.Length };
                    }
                    H.Move();
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    c.O = s + "71"; s = c.O + "o";
                    if ((a & 3) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    a += H.Code(e4);
                    if ((a & 3) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                H.ThrowDeep(b, 3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 2))
            {
                a += H.Code(e3);
                if ((b & 7) == 4)
                {
                    return new[] { a, b, s.Length };
                }
                try
                {
                    if ((a & 3) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    a += c.Arr.Length * 67;
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    s = H.Mix(s, a + "84");
                    H.Move();
                    throw new E1(b);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((a & 7) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    c.O = s + "16"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 6))
                {
                    a += H.Code(e4);
                    if ((a & 7) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    b ^= a + 39;
                    H.Move();
                }
            }
        }
        try
        {
            c.O = s + "63"; s = c.O + "o";
        }
        catch (E1 e2) when (H.Filter(e2.V, 4))
        {
            a += e2.V;
            if ((b & 3) == 3)
            {
                throw;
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
            H.Move();
            a ^= H.Code(e2);
        }
        return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<object>> A20(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m20"; int st = 0;
        await H.Inline(); st = 1;
        if ((b & 7) == 5)
        {
            H.Hit(st); return new Pair<object> { A = (object)a, B = b };
        }
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                if ((a & 3) == 0)
                {
                    throw new E1(b);
                }
                if ((a & 3) == 1)
                {
                    s = (string)(object)c;
                }
            }
            throw new E1(b);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            await Task.Yield(); st = 1;
            H.Move(); H.Moved(ref st);
            c.O = s + "37"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            a += c.Arr.Length * 9;
            a ^= H.Code(e2);
        }
        try
        {
            a = a * 31 + 96;
            c.O = null; s = c.O.ToString();
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            c.X += a + 6;
            try
            {
                await Task.Yield(); st = 1;
                H.ThrowThrough(a);
            }
            catch (E1 e3) when (H.Filter(e3.V, 4))
            {
                H.Caught(ref st); a += e3.V;
                if ((b & 7) == 4)
                {
                    H.Hit(st); return new Pair<object> { A = (object)a, B = b };
                }
                {
                    var c2 = new Ctx { X = c.X }; var t = Slot.T[8].Go(c2, s.Length + a); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    await Task.Yield(); st = 1;
                    b ^= a + 68;
                    if ((a & 3) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    if ((a & 3) != 2)
                    {
                        a += c.Null[1];
                    }
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a = a * 31 + 52;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                b ^= a + 56;
                a ^= H.Code(e3);
            }
            finally
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                H.Move(); H.Moved(ref st);
                for (int i2 = 0; i2 < 2; i2++)
                {
                    c.X += a + 81;
                }
            }
            b ^= a + 9;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<object> S20(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m20";
        if ((b & 7) == 5)
        {
            return new Pair<object> { A = (object)a, B = b };
        }
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                if ((a & 3) == 0)
                {
                    throw new E1(b);
                }
                if ((a & 3) == 1)
                {
                    s = (string)(object)c;
                }
            }
            throw new E1(b);
        }
        catch (E1 e2)
        {
            a += e2.V;
            H.Move();
            c.O = s + "37"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a += c.Arr.Length * 9;
            a ^= H.Code(e2);
        }
        try
        {
            a = a * 31 + 96;
            c.O = null; s = c.O.ToString();
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            c.X += a + 6;
            try
            {
                H.ThrowThrough(a);
            }
            catch (E1 e3) when (H.Filter(e3.V, 4))
            {
                a += e3.V;
                if ((b & 7) == 4)
                {
                    return new Pair<object> { A = (object)a, B = b };
                }
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[8].GoS(c2, s.Length + a))); c.X ^= c2.X;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    b ^= a + 68;
                    if ((a & 3) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    if ((a & 3) != 2)
                    {
                        a += c.Null[1];
                    }
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    a += H.Code(e4);
                    a = a * 31 + 52;
                    H.Move();
                    a ^= H.Code(e4);
                }
                b ^= a + 56;
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
                for (int i2 = 0; i2 < 2; i2++)
                {
                    c.X += a + 81;
                }
            }
            b ^= a + 9;
            a ^= H.Code(e2);
        }
        H.Move();
        return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<double> A21(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m21"; int st = 0;
        await Task.Yield(); st = 1;
        await H.Inline(); st = 1;
        try
        {
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    a = a * 31 + 25;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                a /= a - a;
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    a += c.Arr.Length * 57;
                    H.ThrowDeep(b, 3);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    a += c.Arr.Length * 85;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                s = H.Mix(s, a + "28");
                if ((a & 7) == 0)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                if ((b & 7) == 1)
                {
                    H.Hit(st); return a * 0.5 + b;
                }
                s = H.Mix(s, a + "15");
            }
            if ((a & 1) == 0)
            {
                a /= a - a;
            }
            a += int.Parse("x");
        }
        finally
        {
            await H.Inline(); st = 1;
        }
        try
        {
            s = H.Mix(s, H.Show(await Slot.T[1].Go(c, a * 31 + 7))); st = 1;
            H.Move(); H.Moved(ref st);
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    if ((a & 1) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    H.Caught(ref st); a += e4.V;
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 1) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 3) == 0)
                    {
                        H.Throw(a);
                    }
                    a = H.CatchInside(a + 12);
                    a ^= H.Code(e4);
                }
                if ((b & 7) == 6)
                {
                    H.Hit(st); return a * 0.5 + b;
                }
                if ((a & 3) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            if ((a & 3) != 2)
            {
                throw new E2(a + 1);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            a = a * 31 + 13;
            try
            {
                s = H.Mix(s, a + "68");
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a = a * 31 + 62;
                    a ^= H.Code(e4);
                }
                if ((b & 3) == 1)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await Slot.T[4].Go(c, b))); st = 1;
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            if ((b & 7) == 4)
            {
                H.Hit(st); return a * 0.5 + b;
            }
            a ^= H.Code(e2);
        }
        try
        {
            if ((a & 1) == 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
            try
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    H.Move(); H.Moved(ref st);
                }
                a = H.CatchInside(a + 86);
                if ((a & 3) != 1)
                {
                    a += c.Null[1];
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                for (int i5 = 0; i5 < 3; i5++)
                {
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            a += c.Null[1];
        }
        finally
        {
            try
            {
                c.O = s + "44"; s = c.O + "o";
                if ((a & 3) == 1)
                {
                    throw new E2(a + 1);
                }
                a /= a - a;
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                for (int i6 = 0; i6 < 2; i6++)
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                if ((a & 7) == 0)
                {
                    throw new E1(b);
                }
            }
        }
        H.Hit(st); return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static double S21(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m21";
        try
        {
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    a = a * 31 + 25;
                    H.Move();
                    H.Move();
                }
                a /= a - a;
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    a += c.Arr.Length * 57;
                    H.ThrowDeep(b, 3);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a += c.Arr.Length * 85;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                s = H.Mix(s, a + "28");
                if ((a & 7) == 0)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                if ((b & 7) == 1)
                {
                    return a * 0.5 + b;
                }
                s = H.Mix(s, a + "15");
            }
            if ((a & 1) == 0)
            {
                a /= a - a;
            }
            a += int.Parse("x");
        }
        finally
        {
        }
        try
        {
            s = H.Mix(s, H.Show(Slot.T[1].GoS(c, a * 31 + 7)));
            H.Move();
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    if ((a & 1) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    a += e4.V;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 1) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 3) == 0)
                    {
                        H.Throw(a);
                    }
                    a = H.CatchInside(a + 12);
                    a ^= H.Code(e4);
                }
                if ((b & 7) == 6)
                {
                    return a * 0.5 + b;
                }
                if ((a & 3) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            if ((a & 3) != 2)
            {
                throw new E2(a + 1);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            a = a * 31 + 13;
            try
            {
                s = H.Mix(s, a + "68");
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a = a * 31 + 62;
                    a ^= H.Code(e4);
                }
                if ((b & 3) == 1)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                H.Move();
                s = H.Mix(s, H.Show(Slot.T[4].GoS(c, b)));
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            if ((b & 7) == 4)
            {
                return a * 0.5 + b;
            }
            a ^= H.Code(e2);
        }
        try
        {
            if ((a & 1) == 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
            try
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    H.Move();
                }
                a = H.CatchInside(a + 86);
                if ((a & 3) != 1)
                {
                    a += c.Null[1];
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                for (int i5 = 0; i5 < 3; i5++)
                {
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            a += c.Null[1];
        }
        finally
        {
            try
            {
                c.O = s + "44"; s = c.O + "o";
                if ((a & 3) == 1)
                {
                    throw new E2(a + 1);
                }
                a /= a - a;
            }
            finally
            {
                H.Move();
                for (int i6 = 0; i6 < 2; i6++)
                {
                    H.Move();
                    if ((a & 7) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                if ((a & 7) == 0)
                {
                    throw new E1(b);
                }
            }
        }
        return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Big> A22(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m22"; int st = 0;
        await H.Inline(); st = 1;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        s = H.Mix(s, H.Show(await Slot.T[7].Go(c, a).ConfigureAwait(false))); st = 1;
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                H.Move(); H.Moved(ref st);
                c.O = s + "86"; s = c.O + "o";
            }
            try
            {
                if ((b & 7) == 6)
                {
                    H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 60;
                }
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    s = H.Mix(s, a + "11");
                    H.Move(); H.Moved(ref st);
                    c.X += a + 52;
                    if ((a & 3) != 0)
                    {
                        a += c.Null[1];
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Yield(); st = 1;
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
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    if ((b & 7) == 1)
                    {
                        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
                    }
                    if ((a & 3) == 1)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    c.O = s + "63"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                    if ((b & 7) == 0)
                    {
                        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.X += a + 57;
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            s = H.Mix(s, H.Show(await Slot.T[9].Go(c, a).ConfigureAwait(false))); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 6))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 1) == 1)
            {
                H.ThrowThrough(a);
            }
            a = H.CatchInside(a + 52);
            a ^= H.Code(e2);
        }
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S22(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m22";
        s = H.Mix(s, H.Show(Slot.T[7].GoS(c, a)));
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                H.Move();
                c.O = s + "86"; s = c.O + "o";
            }
            try
            {
                if ((b & 7) == 6)
                {
                    return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move();
                    a = a * 31 + 60;
                }
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    s = H.Mix(s, a + "11");
                    H.Move();
                    c.X += a + 52;
                    if ((a & 3) != 0)
                    {
                        a += c.Null[1];
                    }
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
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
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
                finally
                {
                    H.Move();
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    if ((b & 7) == 1)
                    {
                        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
                    }
                    if ((a & 3) == 1)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    a += H.Code(e4);
                    c.O = s + "63"; s = c.O + "o";
                    H.Move();
                    if ((b & 7) == 0)
                    {
                        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.X += a + 57;
                    H.Move();
                }
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            a += e2.V;
            s = H.Mix(s, H.Show(Slot.T[9].GoS(c, a)));
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 6))
        {
            a += H.Code(e2);
            if ((a & 1) == 1)
            {
                H.ThrowThrough(a);
            }
            a = H.CatchInside(a + 52);
            a ^= H.Code(e2);
        }
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<string>> A23(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m23"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            H.Move(); H.Moved(ref st);
            try
            {
                a = H.CatchInside(a + 63);
                try
                {
                    await Task.Yield(); st = 1;
                    await Task.Yield(); st = 1;
                    c.O = s + "66"; s = c.O + "o";
                    H.Throw(a);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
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
                    if ((a & 3) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    c.O = null; s = c.O.ToString();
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
            finally
            {
                c.X += a + 98;
                a = H.CatchInside(a + 89);
                s = H.Mix(s, H.Show(await Slot.T[5].Go(c, (a & 255) + v))); st = 1;
            }
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    throw new E1(b);
                }
                finally
                {
                    if ((a & 7) == 0)
                    {
                        s = (string)(object)c;
                    }
                }
                if ((a & 3) != 2)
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
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    c.O = null; s = c.O.ToString();
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((b & 7) == 6)
                    {
                        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await Slot.T[4].Go(c, a ^ b))); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                for (int i1 = 0; i1 < 3; i1++)
                {
                    c.O = s + "90"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    a = H.CatchInside(a + 77);
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    a = H.CatchInside(a + 9);
                    s = H.Mix(s, a + "27");
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 3) == 0)
                    {
                        H.Throw(a);
                    }
                    if ((a & 3) == 0)
                    {
                        a += int.Parse("x");
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                }
                a ^= H.Code(e3);
            }
            if ((a & 3) != 0)
            {
                a += c.Null[1];
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 6))
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            try
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                H.Move(); H.Moved(ref st);
                if ((a & 3) != 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            finally
            {
                if ((a & 3) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                H.Move(); H.Moved(ref st);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 5))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 1) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            c.X += a + 21;
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            a += c.Arr.Length * 25;
            for (int i3 = 0; i3 < 2; i3++)
            {
                await H.Inline(); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 6))
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Yield(); st = 1;
                    if ((a & 3) == 1)
                    {
                        a /= a - a;
                    }
                    c.O = s + "22"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 19;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
            }
            H.Move(); H.Moved(ref st);
        }
        s = H.Mix(s, a + "40");
        H.Move(); H.Moved(ref st);
        try
        {
            try
            {
                if ((a & 7) == 1)
                {
                    a += c.Null[1];
                }
                await Task.Yield(); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 3) != 3)
                {
                    throw new E2(a + 1);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 6))
            {
                H.Caught(ref st); a += e3.V;
                a += c.Arr.Length * 11;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                if ((a & 3) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                try
                {
                    await H.Inline(); st = 1;
                    H.ThrowDeep(b, 3);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((b & 3) == 3)
            {
                throw;
            }
            c.O = s + "86"; s = c.O + "o";
            try
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 3) != 1)
                {
                    H.Throw(a);
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                for (int i5 = 0; i5 < 2; i5++)
                {
                    b ^= a + 0;
                }
                a = a * 31 + 51;
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 3) == 1)
            {
                H.Throw(a);
            }
            a = a * 31 + 61;
            for (int i6 = 0; i6 < 2; i6++)
            {
                b ^= a + 67;
                a = H.CatchInside(a + 41);
                a += c.Arr.Length * 48;
            }
        }
        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<string> S23(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m23";
        try
        {
            H.Move();
            try
            {
                a = H.CatchInside(a + 63);
                try
                {
                    c.O = s + "66"; s = c.O + "o";
                    H.Throw(a);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    H.Move();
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
                    if ((a & 3) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    c.O = null; s = c.O.ToString();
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
            finally
            {
                c.X += a + 98;
                a = H.CatchInside(a + 89);
                s = H.Mix(s, H.Show(Slot.T[5].GoS(c, (a & 255) + v)));
            }
            try
            {
                try
                {
                    H.Move();
                    throw new E1(b);
                }
                finally
                {
                    if ((a & 7) == 0)
                    {
                        s = (string)(object)c;
                    }
                }
                if ((a & 3) != 2)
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
                    H.Move();
                    H.Move();
                    c.O = null; s = c.O.ToString();
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((b & 7) == 6)
                    {
                        return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                    H.Move();
                    s = H.Mix(s, H.Show(Slot.T[4].GoS(c, a ^ b)));
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                for (int i1 = 0; i1 < 3; i1++)
                {
                    c.O = s + "90"; s = c.O + "o";
                    H.Move();
                }
                try
                {
                    a = H.CatchInside(a + 77);
                    H.Move();
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    a = H.CatchInside(a + 9);
                    s = H.Mix(s, a + "27");
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 3) == 0)
                    {
                        H.Throw(a);
                    }
                    if ((a & 3) == 0)
                    {
                        a += int.Parse("x");
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    H.Move();
                    if ((a & 1) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                }
                a ^= H.Code(e3);
            }
            if ((a & 3) != 0)
            {
                a += c.Null[1];
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 6))
        {
            a += e2.V;
            H.Move();
            try
            {
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move();
                    H.Move();
                }
                H.Move();
                if ((a & 3) != 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            finally
            {
                if ((a & 3) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                H.Move();
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 5))
        {
            a += H.Code(e2);
            if ((a & 1) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            c.X += a + 21;
            a ^= H.Code(e2);
        }
        finally
        {
            a += c.Arr.Length * 25;
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    H.Move();
                    if ((a & 3) != 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 6))
                {
                    a += e4.V;
                    if ((a & 3) == 1)
                    {
                        a /= a - a;
                    }
                    c.O = s + "22"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a = a * 31 + 19;
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            H.Move();
        }
        s = H.Mix(s, a + "40");
        H.Move();
        try
        {
            try
            {
                if ((a & 7) == 1)
                {
                    a += c.Null[1];
                }
                try
                {
                    H.Move();
                }
                finally
                {
                    H.Move();
                    H.Move();
                }
                if ((a & 3) != 3)
                {
                    throw new E2(a + 1);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 6))
            {
                a += e3.V;
                a += c.Arr.Length * 11;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 1) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                if ((a & 3) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                try
                {
                    H.ThrowDeep(b, 3);
                }
                finally
                {
                    H.Move();
                }
                a ^= H.Code(e3);
            }
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            a += H.Code(e2);
            if ((b & 3) == 3)
            {
                throw;
            }
            c.O = s + "86"; s = c.O + "o";
            try
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    H.Move();
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move();
                }
                if ((a & 3) != 1)
                {
                    H.Throw(a);
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 3))
            {
                a += H.Code(e3);
                for (int i5 = 0; i5 < 2; i5++)
                {
                    b ^= a + 0;
                }
                a = a * 31 + 51;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 3) == 1)
            {
                H.Throw(a);
            }
            a = a * 31 + 61;
            for (int i6 = 0; i6 < 2; i6++)
            {
                b ^= a + 67;
                a = H.CatchInside(a + 41);
                a += c.Arr.Length * 48;
            }
        }
        return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A32<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m32"; int st = 0;
        await Task.Yield(); st = 1;
        if ((a & 3) == 0)
        {
            a += c.Null[1];
        }
        try
        {
            if ((a & 3) == 1)
            {
                s = (string)(object)c;
            }
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a /= a - a;
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            c.O = s + "29"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 4))
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                if ((b & 7) == 1)
                {
                    H.Hit(st); return x;
                }
                if ((a & 7) == 0)
                {
                    a += int.Parse("x");
                }
                {
                    var c2 = new Ctx { X = c.X }; var t = Slot.T[27].Go(c2, a); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                if ((a & 3) != 1)
                {
                    H.ThrowThrough(a);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            for (int i2 = 0; i2 < 2; i2++)
            {
                if ((a & 1) == 1)
                {
                    a += c.Null[1];
                }
                await H.Inline(); st = 1;
            }
            a ^= H.Code(e2);
        }
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S32<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m32";
        if ((a & 3) == 0)
        {
            a += c.Null[1];
        }
        try
        {
            if ((a & 3) == 1)
            {
                s = (string)(object)c;
            }
            a /= a - a;
        }
        catch (E1 e2)
        {
            a += e2.V;
            H.Move();
            c.O = s + "29"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 4))
        {
            a += H.Code(e2);
            try
            {
                if ((b & 7) == 1)
                {
                    return x;
                }
                if ((a & 7) == 0)
                {
                    a += int.Parse("x");
                }
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[27].GoS(c2, a))); c.X ^= c2.X;
                }
                if ((a & 3) != 1)
                {
                    H.ThrowThrough(a);
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            for (int i2 = 0; i2 < 2; i2++)
            {
                if ((a & 1) == 1)
                {
                    a += c.Null[1];
                }
            }
            a ^= H.Code(e2);
        }
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<string>> A33(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m33"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            try
            {
                try
                {
                    c.O = s + "70"; s = c.O + "o";
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, H.Show(await Q.A13(c, c.X + b))); st = 1;
                    a ^= H.Code(e4);
                }
                c.O = s + "56"; s = c.O + "o";
                try
                {
                    c.O = s + "33"; s = c.O + "o";
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                    throw new E1(b);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, H.Show(await Q.A14(c, a ^ b))); st = 1;
                    a ^= H.Code(e4);
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((b & 3) == 1)
                {
                    throw;
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            a = a * 31 + 56;
            try
            {
                try
                {
                    if ((b & 7) == 2)
                    {
                        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                    await Task.Yield(); st = 1;
                    if ((a & 7) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a += c.Null[1];
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    if ((a & 3) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    s = H.Mix(s, a + "23");
                    H.Move(); H.Moved(ref st);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    H.ThrowThrough(a);
                }
                a = a * 31 + 45;
                a ^= H.Code(e3);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 5))
        {
            H.Caught(ref st); a += e2.V;
            if ((b & 3) == 3)
            {
                throw;
            }
            if ((a & 3) == 0)
            {
                H.Throw(a);
            }
            a ^= H.Code(e2);
        }
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            await Task.Yield(); st = 1;
            try
            {
                if ((a & 7) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                a += c.Arr[(b & 7) + 3];
            }
            catch (E1 e3) when (H.Filter(e3.V, 6))
            {
                H.Caught(ref st); a += e3.V;
                a = a * 31 + 17;
                try
                {
                    if ((a & 3) == 1)
                    {
                        a += int.Parse("x");
                    }
                    H.Throw(a);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, a + "49");
                    if ((a & 7) == 1)
                    {
                        H.Throw(a);
                    }
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    c.O = s + "48"; s = c.O + "o";
                    H.Throw(a);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    s = H.Mix(s, a + "15");
                    a ^= H.Code(e4);
                }
                try
                {
                    if ((a & 1) == 0)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 7) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a = a * 31 + 4;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    c.X += a + 20;
                    b ^= a + 77;
                }
                a ^= H.Code(e3);
            }
            try
            {
                H.Move(); H.Moved(ref st);
            }
            catch (E1 e3) when (H.Filter(e3.V, 4))
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    if ((a & 7) == 0)
                    {
                        a += int.Parse("x");
                    }
                    if ((a & 7) == 0)
                    {
                        a += int.Parse("x");
                    }
                    if ((a & 3) != 0)
                    {
                        a += int.Parse("x");
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 4))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 7) == 2)
                    {
                        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 1) == 1)
                {
                    s = (string)(object)c;
                }
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                }
                try
                {
                    c.X += a + 24;
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 2)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    a ^= H.Code(e4);
                }
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            for (int i2 = 0; i2 < 3; i2++)
            {
                if ((a & 3) == 0)
                {
                    throw new E1(b);
                }
                if ((a & 1) == 0)
                {
                    s = (string)(object)c;
                }
            }
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        try
        {
            try
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    a += c.Arr.Length * 92;
                }
                a /= a - a;
            }
            catch (E1 e3) when (H.Filter(e3.V, 6))
            {
                H.Caught(ref st); a += e3.V;
                if ((b & 7) == 4)
                {
                    H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
                }
                H.Move(); H.Moved(ref st);
                try
                {
                    if ((b & 7) == 7)
                    {
                        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 2)
                    {
                        H.Throw(a);
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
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
            for (int i4 = 0; i4 < 3; i4++)
            {
                try
                {
                    b ^= a + 82;
                    H.Move(); H.Moved(ref st);
                    b ^= a + 64;
                    a += c.Null[1];
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 0)
                    {
                        throw new E1(b);
                    }
                    H.Move(); H.Moved(ref st);
                    H.Throw(a);
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    c.O = s + "15"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
            }
            try
            {
                H.Move(); H.Moved(ref st);
                if ((a & 7) == 1)
                {
                    throw new E2(a + 1);
                }
                await Task.Yield(); st = 1;
                if ((a & 3) != 1)
                {
                    a += int.Parse("x");
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 5))
            {
                H.Caught(ref st); a += H.Code(e3);
                a += c.Arr.Length * 3;
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                s = H.Mix(s, a + "58");
                a ^= H.Code(e3);
            }
            if ((a & 3) != 2)
            {
                a += int.Parse("x");
            }
        }
        finally
        {
            a += c.Arr.Length * 85;
            for (int i5 = 0; i5 < 3; i5++)
            {
                if ((a & 3) == 1)
                {
                    a += c.Null[1];
                }
            }
            for (int i6 = 0; i6 < 2; i6++)
            {
                a = H.CatchInside(a + 9);
                await Task.Yield(); st = 1;
            }
        }
        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<string> S33(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m33";
        try
        {
            try
            {
                try
                {
                    c.O = s + "70"; s = c.O + "o";
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    s = H.Mix(s, H.Show(Q.S13(c, c.X + b)));
                    a ^= H.Code(e4);
                }
                c.O = s + "56"; s = c.O + "o";
                try
                {
                    c.O = s + "33"; s = c.O + "o";
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                    throw new E1(b);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    a += H.Code(e4);
                    s = H.Mix(s, H.Show(Q.S14(c, a ^ b)));
                    a ^= H.Code(e4);
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 2))
            {
                a += H.Code(e3);
                if ((b & 3) == 1)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            a = a * 31 + 56;
            try
            {
                try
                {
                    if ((b & 7) == 2)
                    {
                        return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                    if ((a & 7) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a += c.Null[1];
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    a += H.Code(e4);
                    if ((a & 3) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    s = H.Mix(s, a + "23");
                    H.Move();
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    H.ThrowThrough(a);
                }
                a = a * 31 + 45;
                a ^= H.Code(e3);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 5))
        {
            a += e2.V;
            if ((b & 3) == 3)
            {
                throw;
            }
            if ((a & 3) == 0)
            {
                H.Throw(a);
            }
            a ^= H.Code(e2);
        }
        try
        {
            try
            {
                if ((a & 7) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                a += c.Arr[(b & 7) + 3];
            }
            catch (E1 e3) when (H.Filter(e3.V, 6))
            {
                a += e3.V;
                a = a * 31 + 17;
                try
                {
                    if ((a & 3) == 1)
                    {
                        a += int.Parse("x");
                    }
                    H.Throw(a);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 4))
                {
                    a += H.Code(e4);
                    s = H.Mix(s, a + "49");
                    if ((a & 7) == 1)
                    {
                        H.Throw(a);
                    }
                    a ^= H.Code(e4);
                }
                H.Move();
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    c.O = s + "48"; s = c.O + "o";
                    H.Throw(a);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    s = H.Mix(s, a + "15");
                    a ^= H.Code(e4);
                }
                try
                {
                    if ((a & 1) == 0)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    a += e4.V;
                    if ((a & 7) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a = a * 31 + 4;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    c.X += a + 20;
                    b ^= a + 77;
                }
                a ^= H.Code(e3);
            }
            try
            {
                H.Move();
            }
            catch (E1 e3) when (H.Filter(e3.V, 4))
            {
                a += e3.V;
                H.Move();
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    if ((a & 7) == 0)
                    {
                        a += int.Parse("x");
                    }
                    if ((a & 7) == 0)
                    {
                        a += int.Parse("x");
                    }
                    if ((a & 3) != 0)
                    {
                        a += int.Parse("x");
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 4))
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((b & 7) == 2)
                    {
                        return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 1) == 1)
                {
                    s = (string)(object)c;
                }
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                    H.Move();
                }
                try
                {
                    c.X += a + 24;
                    H.Move();
                    if ((a & 3) != 2)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    a ^= H.Code(e4);
                }
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            for (int i2 = 0; i2 < 3; i2++)
            {
                if ((a & 3) == 0)
                {
                    throw new E1(b);
                }
                if ((a & 1) == 0)
                {
                    s = (string)(object)c;
                }
            }
            a ^= H.Code(e2);
        }
        H.Move();
        try
        {
            try
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    a += c.Arr.Length * 92;
                }
                a /= a - a;
            }
            catch (E1 e3) when (H.Filter(e3.V, 6))
            {
                a += e3.V;
                if ((b & 7) == 4)
                {
                    return new Pair<string> { A = H.Mix(s, "p"), B = b };
                }
                H.Move();
                try
                {
                    if ((b & 7) == 7)
                    {
                        return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                    H.Move();
                    if ((a & 3) != 2)
                    {
                        H.Throw(a);
                    }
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
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
            for (int i4 = 0; i4 < 3; i4++)
            {
                try
                {
                    b ^= a + 82;
                    H.Move();
                    b ^= a + 64;
                    a += c.Null[1];
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move();
                    if ((a & 3) == 0)
                    {
                        throw new E1(b);
                    }
                    H.Move();
                    H.Throw(a);
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    c.O = s + "15"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            try
            {
                H.Move();
                if ((a & 7) == 1)
                {
                    throw new E2(a + 1);
                }
                if ((a & 3) != 1)
                {
                    a += int.Parse("x");
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 5))
            {
                a += H.Code(e3);
                a += c.Arr.Length * 3;
                s = H.Mix(s, a + "58");
                a ^= H.Code(e3);
            }
            if ((a & 3) != 2)
            {
                a += int.Parse("x");
            }
        }
        finally
        {
            a += c.Arr.Length * 85;
            for (int i5 = 0; i5 < 3; i5++)
            {
                if ((a & 3) == 1)
                {
                    a += c.Null[1];
                }
            }
            for (int i6 = 0; i6 < 2; i6++)
            {
                a = H.CatchInside(a + 9);
            }
        }
        return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<(string, int)> A34(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m34"; int st = 0;
        await Task.Yield(); st = 1;
        await Task.Yield(); st = 1;
        try
        {
            s = H.Mix(s, H.Show(await Slot.T[0].Go(c, b + 3))); st = 1;
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((b & 7) == 6)
                    {
                        H.Hit(st); return (H.Mix(s, "t"), a);
                    }
                    if ((a & 3) != 1)
                    {
                        H.Throw(a);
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
                    s = H.Mix(s, H.Show(await Q.A20(c, s.Length + a).ConfigureAwait(false))); st = 1;
                    H.Move(); H.Moved(ref st);
                    a = H.CatchInside(a + 89);
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            a = a * 31 + 6;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            s = H.Mix(s, a + "32");
            if ((a & 1) == 0)
            {
                throw new E2(a + 1);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                await Task.Yield(); st = 1;
            }
            if ((a & 3) == 1)
            {
                H.ThrowThrough(a);
            }
            for (int i2 = 0; i2 < 2; i2++)
            {
                H.Move(); H.Moved(ref st);
            }
        }
        await Task.Yield(); st = 1;
        await H.Inline(); st = 1;
        try
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                H.Move(); H.Moved(ref st);
                await Task.Yield(); st = 1;
                await Task.Yield(); st = 1;
            }
            H.Throw(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            for (int i4 = 0; i4 < 2; i4++)
            {
                if ((a & 3) == 1)
                {
                    throw new E1(b);
                }
                if ((a & 3) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    if ((a & 3) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                if ((a & 3) != 0)
                {
                    a /= a - a;
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                await Task.Yield(); st = 1;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                b ^= a + 84;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 3) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            await H.Inline(); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move(); H.Moved(ref st);
            try
            {
                a = a * 31 + 7;
                if ((a & 3) != 0)
                {
                    s = (string)(object)c;
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a = a * 31 + 61;
                    H.Throw(a);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, a + "30");
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                H.Move(); H.Moved(ref st);
                for (int i6 = 0; i6 < 3; i6++)
                {
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                a ^= H.Code(e3);
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static (string, int) S34(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m34";
        try
        {
            s = H.Mix(s, H.Show(Slot.T[0].GoS(c, b + 3)));
            try
            {
                try
                {
                    H.Move();
                    if ((b & 7) == 6)
                    {
                        return (H.Mix(s, "t"), a);
                    }
                    if ((a & 3) != 1)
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
                    s = H.Mix(s, H.Show(Q.S20(c, s.Length + a)));
                    H.Move();
                    a = H.CatchInside(a + 89);
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
            a = a * 31 + 6;
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            s = H.Mix(s, a + "32");
            if ((a & 1) == 0)
            {
                throw new E2(a + 1);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
            }
            if ((a & 3) == 1)
            {
                H.ThrowThrough(a);
            }
            for (int i2 = 0; i2 < 2; i2++)
            {
                H.Move();
            }
        }
        try
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                H.Move();
            }
            H.Throw(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            for (int i4 = 0; i4 < 2; i4++)
            {
                if ((a & 3) == 1)
                {
                    throw new E1(b);
                }
                if ((a & 3) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    if ((a & 3) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                if ((a & 3) != 0)
                {
                    a /= a - a;
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                H.Move();
                H.Move();
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                b ^= a + 84;
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 3) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move();
            try
            {
                a = a * 31 + 7;
                if ((a & 3) != 0)
                {
                    s = (string)(object)c;
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    H.Move();
                    a = a * 31 + 61;
                    H.Throw(a);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    a += H.Code(e4);
                    s = H.Mix(s, a + "30");
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    H.Move();
                }
                H.Move();
                for (int i6 = 0; i6 < 3; i6++)
                {
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                a ^= H.Code(e3);
            }
        }
        H.Move();
        return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<object> A35(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m35"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            if ((b & 7) == 0)
            {
                H.Hit(st); return (a & 1) == 0 ? (object)s : a;
            }
            if ((a & 3) != 0)
            {
                a /= a - a;
            }
        }
        finally
        {
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 0)
                    {
                        a += int.Parse("x");
                    }
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    await Task.Yield(); st = 1;
                    if ((a & 7) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                }
                c.X += a + 85;
                a /= a - a;
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                for (int i3 = 0; i3 < 3; i3++)
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "61");
                }
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            try
            {
                await H.Inline(); st = 1;
                s = H.Mix(s, a + "93");
                if ((a & 1) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                a += c.Arr[(b & 7) + 3];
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
                await Task.Yield(); st = 1;
                for (int i4 = 0; i4 < 2; i4++)
                {
                    b ^= a + 34;
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    c.O = null; s = c.O.ToString();
                }
                catch (E1 e4)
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
                    s = H.Mix(s, H.Show(await Slot.T[7].Go(c, b + 3).ConfigureAwait(false))); st = 1;
                    s = H.Mix(s, H.Show(await Q.A16(c, a).ConfigureAwait(false))); st = 1;
                    a ^= H.Code(e4);
                }
            }
        }
        H.Move(); H.Moved(ref st);
        try
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                await Task.Yield(); st = 1;
                if ((a & 1) == 0)
                {
                    H.Throw(a);
                }
            }
            a += c.Null[1];
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 7) == 1)
            {
                throw new E1(b);
            }
            s = H.Mix(s, a + "66");
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static object S35(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m35";
        try
        {
            if ((b & 7) == 0)
            {
                return (a & 1) == 0 ? (object)s : a;
            }
            if ((a & 3) != 0)
            {
                a /= a - a;
            }
        }
        finally
        {
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
                    H.Move();
                    if ((a & 3) == 0)
                    {
                        a += int.Parse("x");
                    }
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    if ((a & 7) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                }
                c.X += a + 85;
                a /= a - a;
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                for (int i3 = 0; i3 < 3; i3++)
                {
                    H.Move();
                    s = H.Mix(s, a + "61");
                }
                a ^= H.Code(e3);
            }
            try
            {
                s = H.Mix(s, a + "93");
                if ((a & 1) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                a += c.Arr[(b & 7) + 3];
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
                for (int i4 = 0; i4 < 2; i4++)
                {
                    b ^= a + 34;
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move();
                    H.Move();
                    c.O = null; s = c.O.ToString();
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
                    s = H.Mix(s, H.Show(Slot.T[7].GoS(c, b + 3)));
                    s = H.Mix(s, H.Show(Q.S16(c, a)));
                    a ^= H.Code(e4);
                }
            }
        }
        H.Move();
        try
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                if ((a & 1) == 0)
                {
                    H.Throw(a);
                }
            }
            a += c.Null[1];
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((a & 7) == 1)
            {
                throw new E1(b);
            }
            s = H.Mix(s, a + "66");
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        H.Move();
        return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int[]> A36(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m36"; int st = 0;
        await H.Inline(); st = 1;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            s = H.Mix(s, H.Show(await Q.A19(c, b + 3).ConfigureAwait(false))); st = 1;
            H.Throw(a);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += int.Parse("x");
                }
                finally
                {
                    await Task.Yield(); st = 1;
                }
                if ((b & 7) == 1)
                {
                    H.Hit(st); return new[] { a, b, s.Length };
                }
                a = a * 31 + 23;
                H.ThrowThrough(a);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    a = H.CatchInside(a + 63);
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 1)
                    {
                        throw new E1(b);
                    }
                    a ^= H.Code(e4);
                }
                try
                {
                    await H.Inline(); st = 1;
                    if ((b & 7) == 1)
                    {
                        H.Hit(st); return new[] { a, b, s.Length };
                    }
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    if ((a & 3) != 1)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    c.X += a + 28;
                }
                a ^= H.Code(e3);
            }
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            if ((b & 7) == 7)
            {
                H.Hit(st); return new[] { a, b, s.Length };
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            b ^= a + 88;
            a ^= H.Code(e2);
        }
        finally
        {
            s = H.Mix(s, H.Show(await Slot.T[10].Go(c, (a & 255) + v))); st = 1;
            if ((a & 1) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            s = H.Mix(s, a + "39");
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int[] S36(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m36";
        H.Move();
        try
        {
            s = H.Mix(s, H.Show(Q.S19(c, b + 3)));
            H.Throw(a);
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                try
                {
                    H.Move();
                    a += int.Parse("x");
                }
                finally
                {
                }
                if ((b & 7) == 1)
                {
                    return new[] { a, b, s.Length };
                }
                a = a * 31 + 23;
                H.ThrowThrough(a);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                a += H.Code(e3);
                try
                {
                    a = H.CatchInside(a + 63);
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    H.Move();
                    if ((a & 7) == 1)
                    {
                        throw new E1(b);
                    }
                    a ^= H.Code(e4);
                }
                try
                {
                    if ((b & 7) == 1)
                    {
                        return new[] { a, b, s.Length };
                    }
                    if ((a & 3) != 1)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    c.X += a + 28;
                }
                a ^= H.Code(e3);
            }
            if ((b & 7) == 7)
            {
                return new[] { a, b, s.Length };
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 3))
        {
            a += H.Code(e2);
            b ^= a + 88;
            a ^= H.Code(e2);
        }
        finally
        {
            s = H.Mix(s, H.Show(Slot.T[10].GoS(c, (a & 255) + v)));
            if ((a & 1) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            s = H.Mix(s, a + "39");
        }
        H.Move();
        return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A37<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m37"; int st = 0;
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            a += c.Arr.Length * 46;
            H.Move(); H.Moved(ref st);
            {
                var c2 = new Ctx { X = c.X }; var t = Slot.T[10].Go(c2, a); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 6))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((b & 3) == 2)
            {
                throw;
            }
            try
            {
                a += c.Arr.Length * 66;
                a += c.Null[1];
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 5))
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    await H.Inline(); st = 1;
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    s = H.Mix(s, a + "85");
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 3) == 0)
                    {
                        H.Throw(a);
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        try
        {
            if ((b & 7) == 7)
            {
                H.Hit(st); return x;
            }
            H.Move(); H.Moved(ref st);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((b & 7) == 6)
                {
                    H.Hit(st); return x;
                }
            }
            a = a * 31 + 27;
            a ^= H.Code(e2);
        }
        for (int i2 = 0; i2 < 3; i2++)
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a += c.Arr.Length * 98;
            try
            {
                await Task.Yield(); st = 1;
                c.X += a + 93;
                try
                {
                    a += c.Arr.Length * 19;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 1)
                    {
                        a += c.Null[1];
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 38;
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 7) == 0)
                    {
                        throw new E2(a + 1);
                    }
                }
                if ((a & 3) != 3)
                {
                    a += int.Parse("x");
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                b ^= a + 65;
                a ^= H.Code(e3);
            }
        }
        try
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            H.Move(); H.Moved(ref st);
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 3) == 0)
            {
                H.Throw(a);
            }
            try
            {
                H.Move(); H.Moved(ref st);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 7) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                s = H.Mix(s, a + "47");
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((b & 7) == 2)
                {
                    H.Hit(st); return x;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                for (int i3 = 0; i3 < 2; i3++)
                {
                    H.Move(); H.Moved(ref st);
                }
                c.O = s + "13"; s = c.O + "o";
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S37<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m37";
        H.Move();
        try
        {
            a += c.Arr.Length * 46;
            H.Move();
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[10].GoS(c2, a))); c.X ^= c2.X;
            }
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 6))
        {
            a += H.Code(e2);
            if ((b & 3) == 2)
            {
                throw;
            }
            try
            {
                a += c.Arr.Length * 66;
                a += c.Null[1];
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 5))
            {
                a += H.Code(e3);
                try
                {
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    s = H.Mix(s, a + "85");
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 3) == 0)
                    {
                        H.Throw(a);
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            H.Move();
            a ^= H.Code(e2);
        }
        try
        {
            if ((b & 7) == 7)
            {
                return x;
            }
            H.Move();
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            for (int i1 = 0; i1 < 2; i1++)
            {
                if ((b & 7) == 6)
                {
                    return x;
                }
            }
            a = a * 31 + 27;
            a ^= H.Code(e2);
        }
        for (int i2 = 0; i2 < 3; i2++)
        {
            a += c.Arr.Length * 98;
            try
            {
                c.X += a + 93;
                try
                {
                    a += c.Arr.Length * 19;
                    H.Move();
                    if ((a & 3) != 1)
                    {
                        a += c.Null[1];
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
                    H.Move();
                    a += c.Arr.Length * 38;
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 7) == 0)
                    {
                        throw new E2(a + 1);
                    }
                }
                if ((a & 3) != 3)
                {
                    a += int.Parse("x");
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                b ^= a + 65;
                a ^= H.Code(e3);
            }
        }
        try
        {
            H.Move();
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((a & 3) == 0)
            {
                H.Throw(a);
            }
            try
            {
                H.Move();
            }
            catch (E1 e3)
            {
                a += e3.V;
                if ((a & 7) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
                s = H.Mix(s, a + "47");
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 2))
            {
                a += H.Code(e3);
                if ((b & 7) == 2)
                {
                    return x;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move();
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
                for (int i3 = 0; i3 < 2; i3++)
                {
                    H.Move();
                }
                c.O = s + "13"; s = c.O + "o";
            }
            a ^= H.Code(e2);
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
    public static async Task<T> A38<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m38"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        if ((a & 7) == 1)
        {
            c.O = null; s = c.O.ToString();
        }
        H.Move(); H.Moved(ref st);
        try
        {
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                try
                {
                    await Task.Yield(); st = 1;
                    {
                        var c2 = new Ctx { X = c.X }; var t = Slot.T[29].Go(c2, a * 31 + 7); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        a += c.Null[1];
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                a /= a - a;
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                a = a * 31 + 85;
                a = a * 31 + 37;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 6))
            {
                H.Caught(ref st); a += H.Code(e3);
                c.O = s + "82"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            finally
            {
                c.O = s + "47"; s = c.O + "o";
                for (int i1 = 0; i1 < 3; i1++)
                {
                    if ((a & 3) == 0)
                    {
                        throw new E1(b);
                    }
                    if ((a & 3) == 1)
                    {
                        a += int.Parse("x");
                    }
                    H.Move(); H.Moved(ref st);
                }
            }
            H.Move(); H.Moved(ref st);
            await Task.Yield(); st = 1;
            s = (string)(object)c;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            c.X += a + 33;
            try
            {
                c.X += a + 97;
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                s = H.Mix(s, H.Show(await Slot.T[26].Go(c, b))); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((b & 3) == 0)
                {
                    throw;
                }
                a += c.Arr.Length * 13;
                a ^= H.Code(e3);
            }
            if ((a & 1) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            a ^= H.Code(e2);
        }
        finally
        {
            a = a * 31 + 19;
            if ((a & 7) == 0)
            {
                throw new E1(b);
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S38<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m38";
        if ((a & 7) == 1)
        {
            c.O = null; s = c.O.ToString();
        }
        H.Move();
        try
        {
            try
            {
                try
                {
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[29].GoS(c2, a * 31 + 7))); c.X ^= c2.X;
                    }
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        a += c.Null[1];
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    if ((a & 1) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                a /= a - a;
            }
            catch (E1 e3)
            {
                a += e3.V;
                a = a * 31 + 85;
                a = a * 31 + 37;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 6))
            {
                a += H.Code(e3);
                c.O = s + "82"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            finally
            {
                c.O = s + "47"; s = c.O + "o";
                for (int i1 = 0; i1 < 3; i1++)
                {
                    if ((a & 3) == 0)
                    {
                        throw new E1(b);
                    }
                    if ((a & 3) == 1)
                    {
                        a += int.Parse("x");
                    }
                    H.Move();
                }
            }
            H.Move();
            s = (string)(object)c;
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            c.X += a + 33;
            try
            {
                c.X += a + 97;
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3)
            {
                a += e3.V;
                s = H.Mix(s, H.Show(Slot.T[26].GoS(c, b)));
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                a += H.Code(e3);
                if ((b & 3) == 0)
                {
                    throw;
                }
                a += c.Arr.Length * 13;
                a ^= H.Code(e3);
            }
            if ((a & 1) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            a ^= H.Code(e2);
        }
        finally
        {
            a = a * 31 + 19;
            if ((a & 7) == 0)
            {
                throw new E1(b);
            }
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<double> A39(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m39"; int st = 0;
        await Task.Yield(); st = 1;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            await Task.Yield(); st = 1;
            s = H.Mix(s, H.Show(await Slot.T[6].Go(c, s.Length + a))); st = 1;
            s = H.Mix(s, H.Show(await Slot.T[7].Go(c, b).ConfigureAwait(false))); st = 1;
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 1) == 1)
            {
                a += int.Parse("x");
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static double S39(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m39";
        H.Move();
        try
        {
            s = H.Mix(s, H.Show(Slot.T[6].GoS(c, s.Length + a)));
            s = H.Mix(s, H.Show(Slot.T[7].GoS(c, b)));
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((a & 1) == 1)
            {
                a += int.Parse("x");
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return a * 0.5 + b;
    }
}
