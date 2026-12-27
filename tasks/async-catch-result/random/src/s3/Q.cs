using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading; using System.Threading.Tasks;
public static class Q
{
    [MethodImpl(MethodImplOptions.NoInlining)] public static void QStart() { }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<byte> A12(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m12"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            H.Move(); H.Moved(ref st);
            a += c.Arr.Length * 0;
            c.O = s + "89"; s = c.O + "o";
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                a = H.CatchInside(a + 56);
                try
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    s = (string)(object)c;
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    c.X += a + 3;
                    s = H.Mix(s, H.Show(await Slot.T[3].Go(c, a * 31 + 7).ConfigureAwait(false))); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 1)
                    {
                        a += c.Null[1];
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a += c.Arr.Length * 31;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a = a * 31 + 60;
                if ((a & 1) == 1)
                {
                    H.Throw(a);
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
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            c.O = s + "24"; s = c.O + "o";
            await Task.Yield(); st = 1;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        for (int i1 = 0; i1 < 2; i1++)
        {
            c.O = s + "38"; s = c.O + "o";
            if ((a & 7) == 0)
            {
                a += int.Parse("x");
            }
            c.O = s + "63"; s = c.O + "o";
        }
        try
        {
            if ((b & 7) == 5)
            {
                H.Hit(st); return (byte)a;
            }
            s = H.Mix(s, H.Show(await Slot.T[6].Go(c, s.Length + a).ConfigureAwait(false))); st = 1;
            if ((a & 3) != 2)
            {
                a /= a - a;
            }
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            if ((a & 7) == 1)
            {
                s = (string)(object)c;
            }
            a ^= H.Code(e2);
        }
        await H.Inline(); st = 1;
        try
        {
            b ^= a + 74;
            c.X += a + 30;
            H.Move(); H.Moved(ref st);
            H.ThrowThrough(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            c.O = s + "96"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    c.O = null; s = c.O.ToString();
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
                    H.Move(); H.Moved(ref st);
                    a = H.CatchInside(a + 27);
                    H.Move(); H.Moved(ref st);
                }
                await Task.Yield(); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    c.O = s + "80"; s = c.O + "o";
                    a += int.Parse("x");
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 1) == 0)
                    {
                        a /= a - a;
                    }
                    b ^= a + 49;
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
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                }
            }
            c.O = s + "38"; s = c.O + "o";
        }
        H.Hit(st); return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static byte S12(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m12";
        try
        {
            H.Move();
            a += c.Arr.Length * 0;
            c.O = s + "89"; s = c.O + "o";
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                a = H.CatchInside(a + 56);
                try
                {
                    H.Move();
                    s = (string)(object)c;
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    c.X += a + 3;
                    s = H.Mix(s, H.Show(Slot.T[3].GoS(c, a * 31 + 7)));
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                try
                {
                    H.Move();
                    if ((a & 3) != 1)
                    {
                        a += c.Null[1];
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a += c.Arr.Length * 31;
                    H.Move();
                    a ^= H.Code(e4);
                }
                a = a * 31 + 60;
                if ((a & 1) == 1)
                {
                    H.Throw(a);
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
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            c.O = s + "24"; s = c.O + "o";
            H.Move();
            a ^= H.Code(e2);
        }
        for (int i1 = 0; i1 < 2; i1++)
        {
            c.O = s + "38"; s = c.O + "o";
            if ((a & 7) == 0)
            {
                a += int.Parse("x");
            }
            c.O = s + "63"; s = c.O + "o";
        }
        try
        {
            if ((b & 7) == 5)
            {
                return (byte)a;
            }
            s = H.Mix(s, H.Show(Slot.T[6].GoS(c, s.Length + a)));
            if ((a & 3) != 2)
            {
                a /= a - a;
            }
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            if ((a & 7) == 1)
            {
                s = (string)(object)c;
            }
            a ^= H.Code(e2);
        }
        try
        {
            b ^= a + 74;
            c.X += a + 30;
            H.Move();
            H.ThrowThrough(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            H.Move();
            c.O = s + "96"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            H.Move();
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                try
                {
                    H.Move();
                    if ((a & 7) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    c.O = null; s = c.O.ToString();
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
                    H.Move();
                    a = H.CatchInside(a + 27);
                    H.Move();
                }
                try
                {
                    H.Move();
                    c.O = s + "80"; s = c.O + "o";
                    a += int.Parse("x");
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    if ((a & 1) == 0)
                    {
                        a /= a - a;
                    }
                    b ^= a + 49;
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
                    H.Move();
                }
            }
            c.O = s + "38"; s = c.O + "o";
        }
        return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Guid> A13(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m13"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                await H.Inline(); st = 1;
            }
        }
        finally
        {
            s = H.Mix(s, H.Show(await Slot.T[1].Go(c, c.X + b).ConfigureAwait(false))); st = 1;
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            await H.Inline(); st = 1;
        }
        try
        {
            await Task.Yield(); st = 1;
            await Task.Yield(); st = 1;
            a += c.Arr.Length * 51;
            if ((a & 3) != 1)
            {
                a /= a - a;
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                if ((a & 1) == 1)
                {
                    H.Throw(a);
                }
                s = H.Mix(s, a + "77");
                a += c.Arr[(b & 7) + 3];
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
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
        H.Move(); H.Moved(ref st);
        try
        {
            try
            {
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                a /= a - a;
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                a += c.Arr.Length * 33;
                a ^= H.Code(e3);
            }
            a += c.Null[1];
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            a += c.Arr.Length * 64;
            a ^= H.Code(e2);
        }
        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Guid S13(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m13";
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
            }
        }
        finally
        {
            s = H.Mix(s, H.Show(Slot.T[1].GoS(c, c.X + b)));
        }
        try
        {
            a += c.Arr.Length * 51;
            if ((a & 3) != 1)
            {
                a /= a - a;
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                if ((a & 1) == 1)
                {
                    H.Throw(a);
                }
                s = H.Mix(s, a + "77");
                a += c.Arr[(b & 7) + 3];
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                H.Move();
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
        H.Move();
        try
        {
            try
            {
                H.Move();
                H.Move();
                a /= a - a;
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                a += c.Arr.Length * 33;
                a ^= H.Code(e3);
            }
            a += c.Null[1];
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a += c.Arr.Length * 64;
            a ^= H.Code(e2);
        }
        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Guid> A14(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m14"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        H.Move(); H.Moved(ref st);
        if ((a & 7) == 0)
        {
            throw new E1(b);
        }
        try
        {
            if ((b & 7) == 3)
            {
                H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((b & 3) == 0)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Throw(a);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Yield(); st = 1;
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        a += c.Null[1];
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
            }
            c.O = s + "46"; s = c.O + "o";
        }
        H.Move(); H.Moved(ref st);
        try
        {
            if ((a & 3) == 1)
            {
                H.ThrowDeep(b, 3);
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 33;
                    if ((a & 3) != 2)
                    {
                        H.Throw(a);
                    }
                }
                finally
                {
                    if ((a & 1) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                c.O = null; s = c.O.ToString();
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                await H.Inline(); st = 1;
                c.X += a + 74;
                s = H.Mix(s, H.Show(await Slot.T[4].Go(c, c.X + b))); st = 1;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            s = H.Mix(s, H.Show(await Slot.T[5].Go(c, b))); st = 1;
        }
        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Guid S14(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m14";
        H.Move();
        if ((a & 7) == 0)
        {
            throw new E1(b);
        }
        try
        {
            if ((b & 7) == 3)
            {
                return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
            }
        }
        catch (Exception e2)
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
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    H.Move();
                    H.Throw(a);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    H.Move();
                    if ((a & 7) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move();
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        a += c.Null[1];
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            c.O = s + "46"; s = c.O + "o";
        }
        H.Move();
        try
        {
            if ((a & 3) == 1)
            {
                H.ThrowDeep(b, 3);
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                try
                {
                    H.Move();
                    a += c.Arr.Length * 33;
                    if ((a & 3) != 2)
                    {
                        H.Throw(a);
                    }
                }
                finally
                {
                    if ((a & 1) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                c.O = null; s = c.O.ToString();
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
                c.X += a + 74;
                s = H.Mix(s, H.Show(Slot.T[4].GoS(c, c.X + b)));
            }
            a ^= H.Code(e2);
        }
        finally
        {
            s = H.Mix(s, H.Show(Slot.T[5].GoS(c, b)));
        }
        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Pair<object>> A15(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m15"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        await Task.Yield(); st = 1;
        try
        {
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                }
                await H.Inline(); st = 1;
                a += c.Null[1];
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                c.X += a + 85;
                if ((b & 3) == 0)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            H.Move(); H.Moved(ref st);
            c.O = s + "89"; s = c.O + "o";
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
            c.X += a + 5;
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        finally
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            for (int i2 = 0; i2 < 2; i2++)
            {
                if ((a & 7) == 0)
                {
                    s = (string)(object)c;
                }
                H.Move(); H.Moved(ref st);
                await Task.Yield(); st = 1;
            }
            await Task.Yield(); st = 1;
        }
        s = H.Mix(s, H.Show(await Slot.T[10].Go(c, s.Length + a))); st = 1;
        try
        {
            if ((a & 3) == 1)
            {
                a += c.Null[1];
            }
            if ((a & 3) != 3)
            {
                throw new E2(a + 1);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            await Task.Yield(); st = 1;
            await H.Inline(); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<object> S15(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m15";
        try
        {
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                }
                a += c.Null[1];
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                c.X += a + 85;
                if ((b & 3) == 0)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            H.Move();
            c.O = s + "89"; s = c.O + "o";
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
            c.X += a + 5;
            H.Move();
            H.Move();
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                if ((a & 7) == 0)
                {
                    s = (string)(object)c;
                }
                H.Move();
            }
        }
        s = H.Mix(s, H.Show(Slot.T[10].GoS(c, s.Length + a)));
        try
        {
            if ((a & 3) == 1)
            {
                a += c.Null[1];
            }
            if ((a & 3) != 3)
            {
                throw new E2(a + 1);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            H.Move();
            a ^= H.Code(e2);
        }
        H.Move();
        return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Guid> A16(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m16"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    if ((b & 7) == 6)
                    {
                        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                    }
                    if ((a & 1) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    await H.Inline(); st = 1;
                }
                H.Move(); H.Moved(ref st);
                if ((a & 3) != 0)
                {
                    H.ThrowThrough(a);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                {
                    var c2 = new Ctx { X = c.X }; var t = Slot.T[4].Go(c2, b + 3); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                await Task.Yield(); st = 1;
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            H.Move(); H.Moved(ref st);
            H.ThrowThrough(a);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    c.X += a + 55;
                    H.Move(); H.Moved(ref st);
                    a /= a - a;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "56");
                    a ^= H.Code(e4);
                }
                a += c.Null[1];
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                a = a * 31 + 73;
                b ^= a + 79;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                a += c.Arr.Length * 11;
                a = H.CatchInside(a + 58);
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                }
                catch (E1 e4)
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
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    s = H.Mix(s, H.Show(await Slot.T[2].Go(c, a ^ b))); st = 1;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    a += c.Arr.Length * 29;
                    if ((a & 7) == 1)
                    {
                        throw new E1(b);
                    }
                    if ((a & 1) == 0)
                    {
                        a += int.Parse("x");
                    }
                }
            }
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    if ((a & 3) == 0)
                    {
                        a /= a - a;
                    }
                    a += int.Parse("x");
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
                    if ((a & 7) == 0)
                    {
                        throw new E1(b);
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    b ^= a + 30;
                    await H.Inline(); st = 1;
                }
                a /= a - a;
            }
            catch (Exception e3) when (H.Filter(v, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                s = H.Mix(s, a + "40");
                b ^= a + 33;
                a += c.Arr.Length * 36;
                a ^= H.Code(e3);
            }
        }
        if ((a & 3) == 0)
        {
            s = (string)(object)c;
        }
        for (int i2 = 0; i2 < 3; i2++)
        {
            await Task.Yield(); st = 1;
        }
        try
        {
            await Task.Yield(); st = 1;
            await H.Inline(); st = 1;
            if ((a & 7) == 1)
            {
                throw new E2(a + 1);
            }
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                try
                {
                    if ((a & 3) == 0)
                    {
                        a += c.Null[1];
                    }
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 1)
                    {
                        throw new E2(a + 1);
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                if ((a & 3) != 3)
                {
                    a /= a - a;
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    if ((a & 3) == 1)
                    {
                        a /= a - a;
                    }
                    b ^= a + 58;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((b & 3) == 2)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                }
                a ^= H.Code(e3);
            }
            a = a * 31 + 5;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Guid S16(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m16";
        try
        {
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    if ((b & 7) == 6)
                    {
                        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                    }
                    if ((a & 1) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                }
                H.Move();
                if ((a & 3) != 0)
                {
                    H.ThrowThrough(a);
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[4].GoS(c2, b + 3))); c.X ^= c2.X;
                }
                a ^= H.Code(e3);
            }
            H.Move();
            H.ThrowThrough(a);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                try
                {
                    H.Move();
                    c.X += a + 55;
                    H.Move();
                    a /= a - a;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    s = H.Mix(s, a + "56");
                    a ^= H.Code(e4);
                }
                a += c.Null[1];
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                a = a * 31 + 73;
                b ^= a + 79;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a += c.Arr.Length * 11;
                a = H.CatchInside(a + 58);
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move();
                }
                catch (E1 e4)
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
                    s = H.Mix(s, H.Show(Slot.T[2].GoS(c, a ^ b)));
                    a ^= H.Code(e4);
                }
                finally
                {
                    a += c.Arr.Length * 29;
                    if ((a & 7) == 1)
                    {
                        throw new E1(b);
                    }
                    if ((a & 1) == 0)
                    {
                        a += int.Parse("x");
                    }
                }
            }
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                try
                {
                    H.Move();
                    if ((a & 3) == 0)
                    {
                        a /= a - a;
                    }
                    a += int.Parse("x");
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
                    if ((a & 7) == 0)
                    {
                        throw new E1(b);
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    b ^= a + 30;
                }
                a /= a - a;
            }
            catch (Exception e3) when (H.Filter(v, 3))
            {
                a += H.Code(e3);
                s = H.Mix(s, a + "40");
                b ^= a + 33;
                a += c.Arr.Length * 36;
                a ^= H.Code(e3);
            }
        }
        if ((a & 3) == 0)
        {
            s = (string)(object)c;
        }
        for (int i2 = 0; i2 < 3; i2++)
        {
        }
        try
        {
            if ((a & 7) == 1)
            {
                throw new E2(a + 1);
            }
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                try
                {
                    if ((a & 3) == 0)
                    {
                        a += c.Null[1];
                    }
                    H.Move();
                    if ((a & 3) != 1)
                    {
                        throw new E2(a + 1);
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a ^= H.Code(e4);
                }
                H.Move();
                H.Move();
                if ((a & 3) != 3)
                {
                    a /= a - a;
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    if ((a & 3) == 1)
                    {
                        a /= a - a;
                    }
                    b ^= a + 58;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    if ((b & 3) == 2)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            a = a * 31 + 5;
            a ^= H.Code(e2);
        }
        H.Move();
        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A17<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m17"; int st = 0;
        s = H.Mix(s, H.Show(await Slot.T[7].Go(c, s.Length + a))); st = 1;
        for (int i1 = 0; i1 < 2; i1++)
        {
            H.Move(); H.Moved(ref st);
        }
        try
        {
            b ^= a + 89;
            if ((b & 7) == 5)
            {
                H.Hit(st); return x;
            }
            c.O = null; s = c.O.ToString();
        }
        finally
        {
            if ((a & 7) == 0)
            {
                a /= a - a;
            }
            H.Move(); H.Moved(ref st);
            a += c.Arr.Length * 75;
        }
        await H.Inline(); st = 1;
        try
        {
            await Task.Yield(); st = 1;
        }
        finally
        {
            a += c.Arr.Length * 41;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S17<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m17";
        s = H.Mix(s, H.Show(Slot.T[7].GoS(c, s.Length + a)));
        for (int i1 = 0; i1 < 2; i1++)
        {
            H.Move();
        }
        try
        {
            b ^= a + 89;
            if ((b & 7) == 5)
            {
                return x;
            }
            c.O = null; s = c.O.ToString();
        }
        finally
        {
            if ((a & 7) == 0)
            {
                a /= a - a;
            }
            H.Move();
            a += c.Arr.Length * 75;
        }
        try
        {
        }
        finally
        {
            a += c.Arr.Length * 41;
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<double> A18(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m18"; int st = 0;
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            c.X += a + 31;
            a += c.Arr.Length * 64;
            a = a * 31 + 14;
            a += c.Arr[(b & 7) + 3];
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                c.O = s + "89"; s = c.O + "o";
                await Task.Yield(); st = 1;
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                await Task.Yield(); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Null[1];
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 7) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    a = a * 31 + 24;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                {
                    var c2 = new Ctx { X = c.X }; var t = Slot.T[4].Go(c2, (a & 255) + v); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await Slot.T[1].Go(c, a ^ b))); st = 1;
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        a += c.Arr.Length * 22;
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                    if ((b & 7) == 4)
                    {
                        H.Hit(st); return a * 0.5 + b;
                    }
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
            }
            if ((a & 3) == 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            if ((b & 7) == 0)
            {
                H.Hit(st); return a * 0.5 + b;
            }
            await H.Inline(); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            c.X += a + 86;
            a ^= H.Code(e2);
        }
        finally
        {
            await H.Inline(); st = 1;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static double S18(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m18";
        H.Move();
        try
        {
            c.X += a + 31;
            a += c.Arr.Length * 64;
            a = a * 31 + 14;
            a += c.Arr[(b & 7) + 3];
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                c.O = s + "89"; s = c.O + "o";
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                try
                {
                    H.Move();
                    a += c.Null[1];
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    if ((a & 7) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    a = a * 31 + 24;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[4].GoS(c2, (a & 255) + v))); c.X ^= c2.X;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                H.Move();
                s = H.Mix(s, H.Show(Slot.T[1].GoS(c, a ^ b)));
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        a += c.Arr.Length * 22;
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                try
                {
                    H.Move();
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                    if ((b & 7) == 4)
                    {
                        return a * 0.5 + b;
                    }
                    a ^= H.Code(e4);
                }
                H.Move();
            }
            if ((a & 3) == 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((b & 7) == 0)
            {
                return a * 0.5 + b;
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            c.X += a + 86;
            a ^= H.Code(e2);
        }
        finally
        {
        }
        H.Move();
        return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<object> A19(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m19"; int st = 0;
        await H.Inline(); st = 1;
        H.Move(); H.Moved(ref st);
        for (int i1 = 0; i1 < 3; i1++)
        {
            try
            {
                a = H.CatchInside(a + 99);
                b ^= a + 65;
                c.X += a + 33;
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                if ((b & 7) == 1)
                {
                    H.Hit(st); return (a & 1) == 0 ? (object)s : a;
                }
                a ^= H.Code(e3);
            }
        }
        for (int i2 = 0; i2 < 2; i2++)
        {
            H.Move(); H.Moved(ref st);
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            try
            {
                H.Move(); H.Moved(ref st);
                if ((a & 3) != 2)
                {
                    a /= a - a;
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    b ^= a + 77;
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
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    if ((a & 7) == 0)
                    {
                        a += int.Parse("x");
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
        }
        try
        {
            try
            {
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await Slot.T[4].Go(c, a))); st = 1;
                    if ((a & 3) != 2)
                    {
                        throw new E2(a + 1);
                    }
                }
                finally
                {
                    await H.Inline(); st = 1;
                    a = a * 31 + 2;
                }
                s = H.Mix(s, H.Show(await Slot.T[9].Go(c, s.Length + a))); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                if ((b & 3) == 0)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            H.Move(); H.Moved(ref st);
            throw new E2(a + 1);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 3) == 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
            try
            {
                await Task.Yield(); st = 1;
                if ((a & 1) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
                throw new E1(b);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                try
                {
                    await Task.Yield(); st = 1;
                    if ((b & 7) == 5)
                    {
                        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
                    }
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    c.O = s + "35"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            a = a * 31 + 54;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(v, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 3) == 1)
            {
                a += int.Parse("x");
            }
            await H.Inline(); st = 1;
            a = a * 31 + 6;
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move(); H.Moved(ref st);
            if ((a & 7) == 1)
            {
                H.Throw(a);
            }
        }
        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static object S19(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m19";
        H.Move();
        for (int i1 = 0; i1 < 3; i1++)
        {
            try
            {
                a = H.CatchInside(a + 99);
                b ^= a + 65;
                c.X += a + 33;
            }
            catch (E1 e3)
            {
                a += e3.V;
                if ((b & 7) == 1)
                {
                    return (a & 1) == 0 ? (object)s : a;
                }
                a ^= H.Code(e3);
            }
        }
        for (int i2 = 0; i2 < 2; i2++)
        {
            H.Move();
            try
            {
                H.Move();
                if ((a & 3) != 2)
                {
                    a /= a - a;
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    b ^= a + 77;
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        a += int.Parse("x");
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
        }
        try
        {
            try
            {
                H.Move();
                H.Move();
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                try
                {
                    H.Move();
                    s = H.Mix(s, H.Show(Slot.T[4].GoS(c, a)));
                    if ((a & 3) != 2)
                    {
                        throw new E2(a + 1);
                    }
                }
                finally
                {
                    a = a * 31 + 2;
                }
                s = H.Mix(s, H.Show(Slot.T[9].GoS(c, s.Length + a)));
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                H.Move();
                H.Move();
                if ((b & 3) == 0)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            H.Move();
            throw new E2(a + 1);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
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
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
                throw new E1(b);
            }
            catch (E1 e3)
            {
                a += e3.V;
                H.Move();
                try
                {
                    if ((b & 7) == 5)
                    {
                        return (a & 1) == 0 ? (object)s : a;
                    }
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    c.O = s + "35"; s = c.O + "o";
                    H.Move();
                    a ^= H.Code(e4);
                }
                H.Move();
                a ^= H.Code(e3);
            }
            a = a * 31 + 54;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(v, 3))
        {
            a += H.Code(e2);
            if ((a & 3) == 1)
            {
                a += int.Parse("x");
            }
            a = a * 31 + 6;
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move();
            if ((a & 7) == 1)
            {
                H.Throw(a);
            }
        }
        return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<object> A20(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m20"; int st = 0;
        await Task.Yield(); st = 1;
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[7].Go(c2, b + 3); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        s = H.Mix(s, H.Show(await Slot.T[3].Go(c, (a & 255) + v).ConfigureAwait(false))); st = 1;
        try
        {
            if ((a & 3) == 0)
            {
                a += c.Null[1];
            }
            if ((a & 3) != 1)
            {
                throw new E2(a + 1);
            }
        }
        finally
        {
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                    H.Move(); H.Moved(ref st);
                }
                H.Move(); H.Moved(ref st);
                a += int.Parse("x");
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "15");
                    s = H.Mix(s, a + "80");
                }
            }
        }
        try
        {
            await Task.Yield(); st = 1;
            if ((b & 7) == 5)
            {
                H.Hit(st); return (a & 1) == 0 ? (object)s : a;
            }
            try
            {
                if ((a & 1) == 1)
                {
                    a /= a - a;
                }
                if ((a & 3) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                a = a * 31 + 39;
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                s = H.Mix(s, a + "35");
                if ((a & 7) == 1)
                {
                    throw new E1(b);
                }
                s = H.Mix(s, a + "72");
                a ^= H.Code(e3);
            }
            finally
            {
                a = H.CatchInside(a + 81);
                await Task.Yield(); st = 1;
                await Task.Yield(); st = 1;
            }
            throw new E1(b);
        }
        catch (Exception e2) when (H.Filter(v, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            a = H.CatchInside(a + 7);
            try
            {
                if ((a & 3) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                H.ThrowDeep(b, 3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                for (int i4 = 0; i4 < 3; i4++)
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            try
            {
                await Task.Yield(); st = 1;
                if ((a & 3) != 1)
                {
                    a /= a - a;
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((b & 7) == 6)
                {
                    H.Hit(st); return (a & 1) == 0 ? (object)s : a;
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.ThrowDeep(b, 3);
                }
                finally
                {
                    a = H.CatchInside(a + 69);
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move(); H.Moved(ref st);
            await H.Inline(); st = 1;
        }
        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static object S20(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m20";
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[7].GoS(c2, b + 3))); c.X ^= c2.X;
        }
        s = H.Mix(s, H.Show(Slot.T[3].GoS(c, (a & 255) + v)));
        try
        {
            if ((a & 3) == 0)
            {
                a += c.Null[1];
            }
            if ((a & 3) != 1)
            {
                throw new E2(a + 1);
            }
        }
        finally
        {
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                    H.Move();
                }
                H.Move();
                a += int.Parse("x");
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move();
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    H.Move();
                    s = H.Mix(s, a + "15");
                    s = H.Mix(s, a + "80");
                }
            }
        }
        try
        {
            if ((b & 7) == 5)
            {
                return (a & 1) == 0 ? (object)s : a;
            }
            try
            {
                if ((a & 1) == 1)
                {
                    a /= a - a;
                }
                if ((a & 3) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                a = a * 31 + 39;
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                s = H.Mix(s, a + "35");
                if ((a & 7) == 1)
                {
                    throw new E1(b);
                }
                s = H.Mix(s, a + "72");
                a ^= H.Code(e3);
            }
            finally
            {
                a = H.CatchInside(a + 81);
            }
            throw new E1(b);
        }
        catch (Exception e2) when (H.Filter(v, 3))
        {
            a += H.Code(e2);
            a = H.CatchInside(a + 7);
            try
            {
                if ((a & 3) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                H.ThrowDeep(b, 3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                for (int i4 = 0; i4 < 3; i4++)
                {
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            try
            {
                if ((a & 3) != 1)
                {
                    a /= a - a;
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((b & 7) == 6)
                {
                    return (a & 1) == 0 ? (object)s : a;
                }
                try
                {
                    H.Move();
                    H.Move();
                    H.ThrowDeep(b, 3);
                }
                finally
                {
                    a = H.CatchInside(a + 69);
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move();
        }
        return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Bytes> A21(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m21"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            H.Move(); H.Moved(ref st);
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    b ^= a + 30;
                    if ((a & 3) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    if ((a & 3) != 1)
                    {
                        throw new E2(a + 1);
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    c.O = s + "41"; s = c.O + "o";
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    if ((a & 7) == 0)
                    {
                        throw new E1(b);
                    }
                }
                await H.Inline(); st = 1;
                await Task.Yield(); st = 1;
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                if ((a & 1) == 0)
                {
                    H.Throw(a);
                }
                a = H.CatchInside(a + 77);
            }
            c.O = null; s = c.O.ToString();
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            s = H.Mix(s, a + "85");
            a ^= H.Code(e2);
        }
        await H.Inline(); st = 1;
        try
        {
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            throw new E1(b);
        }
        finally
        {
            try
            {
                await Task.Yield(); st = 1;
                if ((a & 3) != 2)
                {
                    throw new E2(a + 1);
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 1) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                a = H.CatchInside(a + 2);
                s = H.Mix(s, H.Show(await Slot.T[7].Go(c, a * 31 + 7).ConfigureAwait(false))); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            H.Move(); H.Moved(ref st);
        }
        try
        {
            try
            {
                await H.Inline(); st = 1;
                b ^= a + 10;
                for (int i3 = 0; i3 < 2; i3++)
                {
                    H.Move(); H.Moved(ref st);
                }
                throw new E1(b);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                s = H.Mix(s, a + "38");
                try
                {
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 24;
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 1) == 1)
                {
                    a /= a - a;
                }
            }
            a = a * 31 + 22;
            s = (string)(object)c;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            for (int i4 = 0; i4 < 3; i4++)
            {
                try
                {
                    if ((a & 7) == 0)
                    {
                        a += c.Null[1];
                    }
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    if ((a & 3) != 2)
                    {
                        H.ThrowThrough(a);
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((b & 7) == 1)
                    {
                        H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                    }
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    await H.Inline(); st = 1;
                    await H.Inline(); st = 1;
                }
                c.O = s + "68"; s = c.O + "o";
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a += c.Null[1];
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 3) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
            }
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                a = H.CatchInside(a + 43);
                H.Throw(a);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                a += c.Arr.Length * 83;
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            {
                var c2 = new Ctx { X = c.X }; var t = Slot.T[10].Go(c2, (a & 255) + v); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
            for (int i5 = 0; i5 < 3; i5++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    c.X += a + 91;
                }
                finally
                {
                    if ((a & 1) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 21;
                    H.Move(); H.Moved(ref st);
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                await H.Inline(); st = 1;
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Bytes S21(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m21";
        try
        {
            H.Move();
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    b ^= a + 30;
                    if ((a & 3) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    if ((a & 3) != 1)
                    {
                        throw new E2(a + 1);
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    c.O = s + "41"; s = c.O + "o";
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    if ((a & 7) == 0)
                    {
                        throw new E1(b);
                    }
                }
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                if ((a & 1) == 0)
                {
                    H.Throw(a);
                }
                a = H.CatchInside(a + 77);
            }
            c.O = null; s = c.O.ToString();
        }
        catch (E1 e2)
        {
            a += e2.V;
            H.Move();
            s = H.Mix(s, a + "85");
            a ^= H.Code(e2);
        }
        try
        {
            H.Move();
            H.Move();
            H.Move();
            throw new E1(b);
        }
        finally
        {
            try
            {
                if ((a & 3) != 2)
                {
                    throw new E2(a + 1);
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                if ((a & 1) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                a = H.CatchInside(a + 2);
                s = H.Mix(s, H.Show(Slot.T[7].GoS(c, a * 31 + 7)));
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                a ^= H.Code(e3);
            }
            H.Move();
        }
        try
        {
            try
            {
                b ^= a + 10;
                for (int i3 = 0; i3 < 2; i3++)
                {
                    H.Move();
                }
                throw new E1(b);
            }
            catch (E1 e3)
            {
                a += e3.V;
                s = H.Mix(s, a + "38");
                try
                {
                    H.Move();
                    a = a * 31 + 24;
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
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
            finally
            {
                if ((a & 1) == 1)
                {
                    a /= a - a;
                }
            }
            a = a * 31 + 22;
            s = (string)(object)c;
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            for (int i4 = 0; i4 < 3; i4++)
            {
                try
                {
                    if ((a & 7) == 0)
                    {
                        a += c.Null[1];
                    }
                    if ((a & 3) != 2)
                    {
                        H.ThrowThrough(a);
                    }
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((b & 7) == 1)
                    {
                        return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                    }
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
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
                }
                c.O = s + "68"; s = c.O + "o";
                try
                {
                    H.Move();
                    H.Move();
                    H.Move();
                    a += c.Null[1];
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    if ((a & 3) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                a = H.CatchInside(a + 43);
                H.Throw(a);
            }
            catch (E1 e3)
            {
                a += e3.V;
                a += c.Arr.Length * 83;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
                H.Move();
                a ^= H.Code(e3);
            }
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[10].GoS(c2, (a & 255) + v))); c.X ^= c2.X;
            }
            for (int i5 = 0; i5 < 3; i5++)
            {
                try
                {
                    H.Move();
                    H.Move();
                    c.X += a + 91;
                }
                finally
                {
                    if ((a & 1) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    H.Move();
                }
                try
                {
                    H.Move();
                    a = a * 31 + 21;
                    H.Move();
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
        }
        H.Move();
        return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<object> A22(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m22"; int st = 0;
        await H.Inline(); st = 1;
        s = H.Mix(s, H.Show(await Slot.T[9].Go(c, b + 3))); st = 1;
        H.Move(); H.Moved(ref st);
        H.Move(); H.Moved(ref st);
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[7].Go(c2, b + 3); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        try
        {
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                throw new E1(b);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                if ((b & 3) == 2)
                {
                    throw;
                }
                try
                {
                    if ((a & 1) == 1)
                    {
                        a += int.Parse("x");
                    }
                    if ((a & 3) == 1)
                    {
                        H.Throw(a);
                    }
                    H.Move(); H.Moved(ref st);
                    s = (string)(object)c;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await H.Inline(); st = 1;
                    if ((b & 7) == 3)
                    {
                        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
                    }
                    c.X += a + 65;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((b & 7) == 7)
                {
                    H.Hit(st); return (a & 1) == 0 ? (object)s : a;
                }
                c.X += a + 88;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            c.O = null; s = c.O.ToString();
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            c.X += a + 12;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static object S22(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m22";
        s = H.Mix(s, H.Show(Slot.T[9].GoS(c, b + 3)));
        H.Move();
        H.Move();
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[7].GoS(c2, b + 3))); c.X ^= c2.X;
        }
        try
        {
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                    H.Move();
                    H.Move();
                }
                throw new E1(b);
            }
            catch (E1 e3)
            {
                a += e3.V;
                H.Move();
                if ((b & 3) == 2)
                {
                    throw;
                }
                try
                {
                    if ((a & 1) == 1)
                    {
                        a += int.Parse("x");
                    }
                    if ((a & 3) == 1)
                    {
                        H.Throw(a);
                    }
                    H.Move();
                    s = (string)(object)c;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((b & 7) == 3)
                    {
                        return (a & 1) == 0 ? (object)s : a;
                    }
                    c.X += a + 65;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((b & 7) == 7)
                {
                    return (a & 1) == 0 ? (object)s : a;
                }
                c.X += a + 88;
                H.Move();
                a ^= H.Code(e3);
            }
            c.O = null; s = c.O.ToString();
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            c.X += a + 12;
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
    public static async ValueTask<bool> A23(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m23"; int st = 0;
        await Task.Yield(); st = 1;
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((b & 7) == 3)
            {
                H.Hit(st); return (a & 1) == 0;
            }
            if ((a & 1) == 1)
            {
                throw new E2(a + 1);
            }
        }
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 5;
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                if ((a & 1) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                if ((b & 7) == 0)
                {
                    H.Hit(st); return (a & 1) == 0;
                }
                c.O = null; s = c.O.ToString();
            }
            finally
            {
                if ((a & 1) == 0)
                {
                    a /= a - a;
                }
                await H.Inline(); st = 1;
            }
        }
        try
        {
            H.Move(); H.Moved(ref st);
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            if ((a & 3) != 0)
            {
                s = (string)(object)c;
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((b & 7) == 5)
            {
                H.Hit(st); return (a & 1) == 0;
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        try
        {
            try
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    if ((a & 3) == 1)
                    {
                        H.Throw(a);
                    }
                    b ^= a + 47;
                }
                s = H.Mix(s, H.Show(await Slot.T[9].Go(c, s.Length + a))); st = 1;
                b ^= a + 20;
                if ((a & 3) != 1)
                {
                    a /= a - a;
                }
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    if ((b & 7) == 0)
                    {
                        H.Hit(st); return (a & 1) == 0;
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    {
                        var c2 = new Ctx { X = c.X }; var t = Slot.T[10].Go(c2, (a & 255) + v); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                s = H.Mix(s, a + "30");
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            H.ThrowThrough(a);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            if ((a & 3) == 0)
            {
                throw new E2(a + 1);
            }
            c.X += a + 26;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool S23(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m23";
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((b & 7) == 3)
            {
                return (a & 1) == 0;
            }
            if ((a & 1) == 1)
            {
                throw new E2(a + 1);
            }
        }
        for (int i2 = 0; i2 < 3; i2++)
        {
            try
            {
                try
                {
                    H.Move();
                    a = a * 31 + 5;
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                if ((a & 1) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                if ((b & 7) == 0)
                {
                    return (a & 1) == 0;
                }
                c.O = null; s = c.O.ToString();
            }
            finally
            {
                if ((a & 1) == 0)
                {
                    a /= a - a;
                }
            }
        }
        try
        {
            H.Move();
            if ((a & 3) != 0)
            {
                s = (string)(object)c;
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((b & 7) == 5)
            {
                return (a & 1) == 0;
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
                    if ((a & 3) == 1)
                    {
                        H.Throw(a);
                    }
                    b ^= a + 47;
                }
                s = H.Mix(s, H.Show(Slot.T[9].GoS(c, s.Length + a)));
                b ^= a + 20;
                if ((a & 3) != 1)
                {
                    a /= a - a;
                }
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                try
                {
                    if ((b & 7) == 0)
                    {
                        return (a & 1) == 0;
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[10].GoS(c2, (a & 255) + v))); c.X ^= c2.X;
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                s = H.Mix(s, a + "30");
                H.Move();
                a ^= H.Code(e3);
            }
            H.ThrowThrough(a);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            if ((a & 3) == 0)
            {
                throw new E2(a + 1);
            }
            c.X += a + 26;
            a ^= H.Code(e2);
        }
        H.Move();
        return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<object>> A32(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m32"; int st = 0;
        try
        {
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            await Task.Yield(); st = 1;
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            for (int i1 = 0; i1 < 3; i1++)
            {
                await Task.Yield(); st = 1;
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        try
        {
            try
            {
                await H.Inline(); st = 1;
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    a /= a - a;
                }
                a += c.Arr.Length * 59;
                s = H.Mix(s, H.Show(await Slot.T[25].Go(c, a ^ b))); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 8;
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 7) == 1)
                    {
                        a += int.Parse("x");
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    {
                        var c2 = new Ctx { X = c.X }; var t = Q.A18(c2, b + 3); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                    H.ThrowThrough(a);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
            }
            await Task.Yield(); st = 1;
            if ((a & 1) == 0)
            {
                H.Throw(a);
            }
            if ((a & 3) != 0)
            {
                H.ThrowThrough(a);
            }
        }
        finally
        {
            for (int i2 = 0; i2 < 3; i2++)
            {
                if ((a & 3) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 3)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 28;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
            }
        }
        H.Hit(st); return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<object> S32(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m32";
        try
        {
            H.Move();
            H.Move();
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            for (int i1 = 0; i1 < 3; i1++)
            {
            }
            a ^= H.Code(e2);
        }
        H.Move();
        try
        {
            try
            {
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    a /= a - a;
                }
                a += c.Arr.Length * 59;
                s = H.Mix(s, H.Show(Slot.T[25].GoS(c, a ^ b)));
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
                try
                {
                    H.Move();
                    a += c.Arr.Length * 8;
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    if ((a & 7) == 1)
                    {
                        a += int.Parse("x");
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Q.S18(c2, b + 3))); c.X ^= c2.X;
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
                    H.Move();
                    H.ThrowThrough(a);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            if ((a & 1) == 0)
            {
                H.Throw(a);
            }
            if ((a & 3) != 0)
            {
                H.ThrowThrough(a);
            }
        }
        finally
        {
            for (int i2 = 0; i2 < 3; i2++)
            {
                if ((a & 3) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                try
                {
                    H.Move();
                    if ((a & 3) != 3)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a += c.Arr.Length * 28;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
            }
        }
        return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<long> A33(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m33"; int st = 0;
        await H.Inline(); st = 1;
        await Task.Yield(); st = 1;
        await H.Inline(); st = 1;
        try
        {
            s = H.Mix(s, H.Show(await Q.A13(c, (a & 255) + v))); st = 1;
            c.O = null; s = c.O.ToString();
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, H.Show(await Slot.T[4].Go(c, a ^ b))); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                a += c.Arr.Length * 64;
                for (int i1 = 0; i1 < 2; i1++)
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                await Task.Yield(); st = 1;
                if ((a & 7) == 0)
                {
                    H.Throw(a);
                }
                try
                {
                    if ((a & 3) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 0)
                    {
                        a /= a - a;
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 38;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                c.O = s + "54"; s = c.O + "o";
                b ^= a + 42;
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 3) == 0)
                {
                    H.ThrowThrough(a);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Throw(a);
                }
                finally
                {
                    if ((a & 1) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    await Task.Yield(); st = 1;
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 1) == 0)
                    {
                        a += int.Parse("x");
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long S33(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m33";
        try
        {
            s = H.Mix(s, H.Show(Q.S13(c, (a & 255) + v)));
            c.O = null; s = c.O.ToString();
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            s = H.Mix(s, H.Show(Slot.T[4].GoS(c, a ^ b)));
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                a += c.Arr.Length * 64;
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                    H.Move();
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                if ((a & 7) == 0)
                {
                    H.Throw(a);
                }
                try
                {
                    if ((a & 3) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move();
                    if ((a & 3) != 0)
                    {
                        a /= a - a;
                    }
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    a = a * 31 + 38;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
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
                H.Move();
                c.O = s + "54"; s = c.O + "o";
                b ^= a + 42;
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 3) == 0)
                {
                    H.ThrowThrough(a);
                }
                try
                {
                    H.Move();
                    H.Throw(a);
                }
                finally
                {
                    if ((a & 1) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                }
                try
                {
                    H.Move();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 1) == 0)
                    {
                        a += int.Parse("x");
                    }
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
        return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<object>> A34(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m34"; int st = 0;
        await H.Inline(); st = 1;
        if ((a & 1) == 1)
        {
            H.ThrowDeep(b, 3);
        }
        a = H.CatchInside(a + 77);
        try
        {
            a += c.Arr.Length * 13;
            if ((b & 7) == 5)
            {
                H.Hit(st); return new Pair<object> { A = (object)a, B = b };
            }
            H.Move(); H.Moved(ref st);
            c.O = null; s = c.O.ToString();
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                try
                {
                    c.O = s + "70"; s = c.O + "o";
                    if ((a & 3) != 2)
                    {
                        throw new E1(b);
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
                if ((a & 3) != 1)
                {
                    a += c.Null[1];
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                c.O = s + "26"; s = c.O + "o";
                a = a * 31 + 49;
                a ^= H.Code(e3);
            }
            finally
            {
                s = H.Mix(s, H.Show(await Slot.T[2].Go(c, b))); st = 1;
                c.O = s + "90"; s = c.O + "o";
            }
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        try
        {
            await H.Inline(); st = 1;
            if ((a & 3) != 2)
            {
                throw new E1(b);
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            await H.Inline(); st = 1;
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a = a * 31 + 36;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await Slot.T[30].Go(c, (a & 255) + v).ConfigureAwait(false))); st = 1;
            await H.Inline(); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<object> S34(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m34";
        if ((a & 1) == 1)
        {
            H.ThrowDeep(b, 3);
        }
        a = H.CatchInside(a + 77);
        try
        {
            a += c.Arr.Length * 13;
            if ((b & 7) == 5)
            {
                return new Pair<object> { A = (object)a, B = b };
            }
            H.Move();
            c.O = null; s = c.O.ToString();
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            try
            {
                try
                {
                    c.O = s + "70"; s = c.O + "o";
                    if ((a & 3) != 2)
                    {
                        throw new E1(b);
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
                if ((a & 3) != 1)
                {
                    a += c.Null[1];
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                c.O = s + "26"; s = c.O + "o";
                a = a * 31 + 49;
                a ^= H.Code(e3);
            }
            finally
            {
                s = H.Mix(s, H.Show(Slot.T[2].GoS(c, b)));
                c.O = s + "90"; s = c.O + "o";
            }
            H.Move();
            a ^= H.Code(e2);
        }
        try
        {
            if ((a & 3) != 2)
            {
                throw new E1(b);
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            a = a * 31 + 36;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            s = H.Mix(s, H.Show(Slot.T[30].GoS(c, (a & 255) + v)));
            a ^= H.Code(e2);
        }
        H.Move();
        return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<string> A35(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m35"; int st = 0;
        s = H.Mix(s, a + "37");
        try
        {
            c.X += a + 90;
            try
            {
                if ((a & 3) == 1)
                {
                    a /= a - a;
                }
                a = a * 31 + 63;
                a = a * 31 + 65;
                H.ThrowThrough(a);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((b & 7) == 5)
                {
                    H.Hit(st); return H.Mix(s, a + "," + b);
                }
                if ((a & 3) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                a ^= H.Code(e3);
            }
            await H.Inline(); st = 1;
            throw new E2(a + 1);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            {
                var c2 = new Ctx { X = c.X }; var t = Q.A15(c2, c.X + b).AsTask(); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
            if ((b & 7) == 2)
            {
                H.Hit(st); return H.Mix(s, a + "," + b);
            }
            if ((b & 3) == 2)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        for (int i1 = 0; i1 < 3; i1++)
        {
            if ((a & 1) == 1)
            {
                a += c.Null[1];
            }
        }
        if ((a & 1) == 0)
        {
            a += c.Arr[(b & 7) + 3];
        }
        try
        {
            a = H.CatchInside(a + 8);
        }
        finally
        {
            H.Move(); H.Moved(ref st);
        }
        H.Hit(st); return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string S35(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m35";
        s = H.Mix(s, a + "37");
        try
        {
            c.X += a + 90;
            try
            {
                if ((a & 3) == 1)
                {
                    a /= a - a;
                }
                a = a * 31 + 63;
                a = a * 31 + 65;
                H.ThrowThrough(a);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((b & 7) == 5)
                {
                    return H.Mix(s, a + "," + b);
                }
                if ((a & 3) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                a ^= H.Code(e3);
            }
            throw new E2(a + 1);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Q.S15(c2, c.X + b))); c.X ^= c2.X;
            }
            if ((b & 7) == 2)
            {
                return H.Mix(s, a + "," + b);
            }
            if ((b & 3) == 2)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        for (int i1 = 0; i1 < 3; i1++)
        {
            if ((a & 1) == 1)
            {
                a += c.Null[1];
            }
        }
        if ((a & 1) == 0)
        {
            a += c.Arr[(b & 7) + 3];
        }
        try
        {
            a = H.CatchInside(a + 8);
        }
        finally
        {
            H.Move();
        }
        return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<string> A36(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m36"; int st = 0;
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[3].Go(c2, c.X + b); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        await Task.Yield(); st = 1;
        c.O = s + "6"; s = c.O + "o";
        H.Move(); H.Moved(ref st);
        H.Move(); H.Moved(ref st);
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 0)
                    {
                        throw new E2(a + 1);
                    }
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 32;
                }
                throw new E1(b);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    a += c.Arr.Length * 5;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 2)
                    {
                        a /= a - a;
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
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            if ((b & 7) == 5)
            {
                H.Hit(st); return H.Mix(s, a + "," + b);
            }
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    if ((a & 7) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    c.O = s + "91"; s = c.O + "o";
                }
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move(); H.Moved(ref st);
                }
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                b ^= a + 39;
                b ^= a + 91;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string S36(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m36";
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[3].GoS(c2, c.X + b))); c.X ^= c2.X;
        }
        c.O = s + "6"; s = c.O + "o";
        H.Move();
        H.Move();
        try
        {
            try
            {
                try
                {
                    H.Move();
                    if ((a & 3) != 0)
                    {
                        throw new E2(a + 1);
                    }
                }
                finally
                {
                    H.Move();
                    a = a * 31 + 32;
                }
                throw new E1(b);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    a += c.Arr.Length * 5;
                    H.Move();
                    if ((a & 3) != 2)
                    {
                        a /= a - a;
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
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            if ((b & 7) == 5)
            {
                return H.Mix(s, a + "," + b);
            }
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    if ((a & 7) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    c.O = s + "91"; s = c.O + "o";
                }
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move();
                }
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                b ^= a + 39;
                b ^= a + 91;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<bool> A37(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m37"; int st = 0;
        await Task.Yield(); st = 1;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        for (int i1 = 0; i1 < 2; i1++)
        {
            s = H.Mix(s, a + "59");
        }
        try
        {
            a += c.Arr.Length * 32;
            await H.Inline(); st = 1;
            try
            {
                s = H.Mix(s, H.Show(await Q.A23(c, b).ConfigureAwait(false))); st = 1;
                H.Move(); H.Moved(ref st);
                await Task.Yield(); st = 1;
                if ((a & 3) != 3)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    H.Move(); H.Moved(ref st);
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a = H.CatchInside(a + 7);
                    a ^= H.Code(e4);
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a = a * 31 + 34;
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
            if ((a & 3) != 0)
            {
                H.ThrowThrough(a);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            try
            {
                await Task.Yield(); st = 1;
                H.Move(); H.Moved(ref st);
                H.Throw(a);
            }
            finally
            {
                try
                {
                    {
                        var c2 = new Ctx { X = c.X }; var t = Q.A20(c2, a).AsTask(); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    H.Move(); H.Moved(ref st);
                    a += c.Null[1];
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    a = H.CatchInside(a + 44);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a = H.CatchInside(a + 16);
                    b ^= a + 96;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                if ((a & 1) == 0)
                {
                    H.ThrowThrough(a);
                }
                H.Move(); H.Moved(ref st);
            }
            a += c.Arr.Length * 12;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            await H.Inline(); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool S37(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m37";
        for (int i1 = 0; i1 < 2; i1++)
        {
            s = H.Mix(s, a + "59");
        }
        try
        {
            a += c.Arr.Length * 32;
            try
            {
                s = H.Mix(s, H.Show(Q.S23(c, b)));
                H.Move();
                if ((a & 3) != 3)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                try
                {
                    H.Move();
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    a = H.CatchInside(a + 7);
                    a ^= H.Code(e4);
                }
                a = a * 31 + 34;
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
            if ((a & 3) != 0)
            {
                H.ThrowThrough(a);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            H.Move();
            try
            {
                H.Move();
                H.Throw(a);
            }
            finally
            {
                try
                {
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Q.S20(c2, a))); c.X ^= c2.X;
                    }
                    H.Move();
                    a += c.Null[1];
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    a = H.CatchInside(a + 44);
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    a = H.CatchInside(a + 16);
                    b ^= a + 96;
                    H.Move();
                    a ^= H.Code(e4);
                }
                if ((a & 1) == 0)
                {
                    H.ThrowThrough(a);
                }
                H.Move();
            }
            a += c.Arr.Length * 12;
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
    public static async ValueTask<byte> A38(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m38"; int st = 0;
        await Task.Yield(); st = 1;
        if ((b & 7) == 4)
        {
            H.Hit(st); return (byte)a;
        }
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[0].Go(c2, b + 3); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        a += c.Arr.Length * 54;
        try
        {
            try
            {
                if ((b & 7) == 7)
                {
                    H.Hit(st); return (byte)a;
                }
                s = H.Mix(s, a + "73");
                await Task.Yield(); st = 1;
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                s = H.Mix(s, H.Show(await Q.A20(c, a ^ b))); st = 1;
                a += c.Arr.Length * 69;
                a ^= H.Code(e3);
            }
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a += c.Null[1];
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static byte S38(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m38";
        if ((b & 7) == 4)
        {
            return (byte)a;
        }
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[0].GoS(c2, b + 3))); c.X ^= c2.X;
        }
        a += c.Arr.Length * 54;
        try
        {
            try
            {
                if ((b & 7) == 7)
                {
                    return (byte)a;
                }
                s = H.Mix(s, a + "73");
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                s = H.Mix(s, H.Show(Q.S20(c, a ^ b)));
                a += c.Arr.Length * 69;
                a ^= H.Code(e3);
            }
            a += c.Null[1];
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a ^= H.Code(e2);
        }
        H.Move();
        return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A39<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m39"; int st = 0;
        await H.Inline(); st = 1;
        H.Move(); H.Moved(ref st);
        {
            var c2 = new Ctx { X = c.X }; var t = Q.A17(c2, a ^ b, (object)s); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        try
        {
            b ^= a + 22;
            a = a * 31 + 97;
            try
            {
                H.Move(); H.Moved(ref st);
                for (int i1 = 0; i1 < 3; i1++)
                {
                    a = H.CatchInside(a + 91);
                }
                s = H.Mix(s, H.Show(await Q.A15(c, a))); st = 1;
                c.O = null; s = c.O.ToString();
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
                    if ((a & 7) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Throw(a);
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
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            a = a * 31 + 55;
            await Task.Yield(); st = 1;
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Throw(a);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 7) == 4)
                    {
                        H.Hit(st); return x;
                    }
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a = H.CatchInside(a + 97);
                await Task.Yield(); st = 1;
            }
            finally
            {
                await H.Inline(); st = 1;
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                try
                {
                    b ^= a + 82;
                    await H.Inline(); st = 1;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    b ^= a + 44;
                    a = a * 31 + 89;
                    a ^= H.Code(e4);
                }
            }
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                c.O = s + "55"; s = c.O + "o";
                if ((a & 3) != 1)
                {
                    s = (string)(object)c;
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    if ((a & 3) == 0)
                    {
                        a += int.Parse("x");
                    }
                    if ((a & 3) != 1)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a += c.Arr.Length * 71;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S39<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m39";
        H.Move();
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Q.S17(c2, a ^ b, (object)s))); c.X ^= c2.X;
        }
        try
        {
            b ^= a + 22;
            a = a * 31 + 97;
            try
            {
                H.Move();
                for (int i1 = 0; i1 < 3; i1++)
                {
                    a = H.CatchInside(a + 91);
                }
                s = H.Mix(s, H.Show(Q.S15(c, a)));
                c.O = null; s = c.O.ToString();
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
                    if ((a & 7) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move();
                    H.Move();
                    H.Throw(a);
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
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            a = a * 31 + 55;
            try
            {
                try
                {
                    H.Move();
                    H.Move();
                    H.Throw(a);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    if ((b & 7) == 4)
                    {
                        return x;
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                a = H.CatchInside(a + 97);
            }
            finally
            {
                try
                {
                    b ^= a + 82;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    b ^= a + 44;
                    a = a * 31 + 89;
                    a ^= H.Code(e4);
                }
            }
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                c.O = s + "55"; s = c.O + "o";
                if ((a & 3) != 1)
                {
                    s = (string)(object)c;
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    if ((a & 3) == 0)
                    {
                        a += int.Parse("x");
                    }
                    if ((a & 3) != 1)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a += c.Arr.Length * 71;
                    H.Move();
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
        }
        H.Move();
        return x;
    }
}
