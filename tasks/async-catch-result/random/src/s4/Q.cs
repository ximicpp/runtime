using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading; using System.Threading.Tasks;
public static class Q
{
    [MethodImpl(MethodImplOptions.NoInlining)] public static void QStart() { }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Bytes> A12(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m12"; int st = 0;
        await Task.Yield(); st = 1;
        c.X += a + 43;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                    a += c.Arr.Length * 8;
                    if ((a & 3) != 0)
                    {
                        a += c.Null[1];
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                    a = a * 31 + 63;
                    c.O = s + "17"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                }
            }
            s = H.Mix(s, H.Show(await Slot.T[1].Go(c, c.X + b))); st = 1;
            for (int i2 = 0; i2 < 3; i2++)
            {
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            a += c.Arr.Length * 67;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(v, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, H.Show(await Slot.T[0].Go(c, b + 3))); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Bytes S12(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m12";
        c.X += a + 43;
        H.Move();
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                try
                {
                    H.Move();
                    a += c.Arr.Length * 8;
                    if ((a & 3) != 0)
                    {
                        a += c.Null[1];
                    }
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                    a = a * 31 + 63;
                    c.O = s + "17"; s = c.O + "o";
                    a ^= H.Code(e4);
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
                }
            }
            s = H.Mix(s, H.Show(Slot.T[1].GoS(c, c.X + b)));
            for (int i2 = 0; i2 < 3; i2++)
            {
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            a += c.Arr.Length * 67;
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(v, 3))
        {
            a += H.Code(e2);
            s = H.Mix(s, H.Show(Slot.T[0].GoS(c, b + 3)));
            a ^= H.Code(e2);
        }
        H.Move();
        return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Big> A13(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m13"; int st = 0;
        await Task.Yield(); st = 1;
        await Task.Yield(); st = 1;
        try
        {
            a = H.CatchInside(a + 7);
            c.O = s + "77"; s = c.O + "o";
            throw new E1(b);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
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
                    if ((b & 7) == 2)
                    {
                        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
                    }
                    if ((a & 3) == 1)
                    {
                        H.Throw(a);
                    }
                    throw new E1(b);
                }
                finally
                {
                    s = H.Mix(s, H.Show(await Slot.T[11].Go(c, a))); st = 1;
                }
                if ((a & 3) == 1)
                {
                    a /= a - a;
                }
                s = (string)(object)c;
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                for (int i2 = 0; i2 < 2; i2++)
                {
                    await Task.Yield(); st = 1;
                }
                a ^= H.Code(e3);
            }
            a = a * 31 + 24;
            await H.Inline(); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, H.Show(await Slot.T[9].Go(c, b + 3))); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                if ((a & 7) == 1)
                {
                    a /= a - a;
                }
                a /= a - a;
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 1) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                s = H.Mix(s, a + "28");
                a ^= H.Code(e3);
            }
            H.Move(); H.Moved(ref st);
        }
        c.X += a + 57;
        try
        {
            s = H.Mix(s, a + "52");
            if ((a & 3) == 0)
            {
                throw new E2(a + 1);
            }
            H.ThrowThrough(a);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            c.O = s + "13"; s = c.O + "o";
            a += c.Arr.Length * 70;
            await H.Inline(); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 33;
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        a /= a - a;
                    }
                    s = H.Mix(s, a + "99");
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
            }
            c.O = s + "89"; s = c.O + "o";
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S13(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m13";
        try
        {
            a = H.CatchInside(a + 7);
            c.O = s + "77"; s = c.O + "o";
            throw new E1(b);
        }
        catch (E1 e2)
        {
            a += e2.V;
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
                    if ((b & 7) == 2)
                    {
                        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
                    }
                    if ((a & 3) == 1)
                    {
                        H.Throw(a);
                    }
                    throw new E1(b);
                }
                finally
                {
                    s = H.Mix(s, H.Show(Slot.T[11].GoS(c, a)));
                }
                if ((a & 3) == 1)
                {
                    a /= a - a;
                }
                s = (string)(object)c;
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                for (int i2 = 0; i2 < 2; i2++)
                {
                }
                a ^= H.Code(e3);
            }
            a = a * 31 + 24;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            s = H.Mix(s, H.Show(Slot.T[9].GoS(c, b + 3)));
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                if ((a & 7) == 1)
                {
                    a /= a - a;
                }
                a /= a - a;
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                if ((a & 1) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                s = H.Mix(s, a + "28");
                a ^= H.Code(e3);
            }
            H.Move();
        }
        c.X += a + 57;
        try
        {
            s = H.Mix(s, a + "52");
            if ((a & 3) == 0)
            {
                throw new E2(a + 1);
            }
            H.ThrowThrough(a);
        }
        catch (E1 e2)
        {
            a += e2.V;
            c.O = s + "13"; s = c.O + "o";
            a += c.Arr.Length * 70;
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                H.Move();
                try
                {
                    H.Move();
                    a = a * 31 + 33;
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        a /= a - a;
                    }
                    s = H.Mix(s, a + "99");
                    a ^= H.Code(e4);
                }
                H.Move();
            }
            c.O = s + "89"; s = c.O + "o";
        }
        H.Move();
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A14<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m14"; int st = 0;
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        if ((b & 7) == 5)
        {
            H.Hit(st); return x;
        }
        try
        {
            if ((a & 7) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            s = H.Mix(s, a + "15");
            if ((a & 1) == 1)
            {
                H.ThrowThrough(a);
            }
        }
        finally
        {
            await H.Inline(); st = 1;
            c.O = s + "13"; s = c.O + "o";
        }
        c.O = s + "35"; s = c.O + "o";
        try
        {
            s = H.Mix(s, a + "11");
            if ((a & 3) != 1)
            {
                throw new E1(b);
            }
        }
        catch (E1 e2)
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
        finally
        {
            try
            {
                await Task.Yield(); st = 1;
                H.ThrowDeep(b, 3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    s = H.Mix(s, a + "66");
                    H.Move(); H.Moved(ref st);
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    {
                        var c2 = new Ctx { X = c.X }; var t = Slot.T[11].Go(c2, b + 3); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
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
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    a /= a - a;
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 3) == 0)
                    {
                        a += c.Null[1];
                    }
                    await Task.Yield(); st = 1;
                    b ^= a + 66;
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    throw new E1(b);
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
            }
            for (int i2 = 0; i2 < 2; i2++)
            {
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a += c.Arr.Length * 59;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 50;
                }
                try
                {
                    s = H.Mix(s, a + "7");
                    c.X += a + 4;
                    a += c.Null[1];
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
            }
        }
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S14<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m14";
        H.Move();
        if ((b & 7) == 5)
        {
            return x;
        }
        try
        {
            if ((a & 7) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            s = H.Mix(s, a + "15");
            if ((a & 1) == 1)
            {
                H.ThrowThrough(a);
            }
        }
        finally
        {
            c.O = s + "13"; s = c.O + "o";
        }
        c.O = s + "35"; s = c.O + "o";
        try
        {
            s = H.Mix(s, a + "11");
            if ((a & 3) != 1)
            {
                throw new E1(b);
            }
        }
        catch (E1 e2)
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
        finally
        {
            try
            {
                H.ThrowDeep(b, 3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                try
                {
                    s = H.Mix(s, a + "66");
                    H.Move();
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[11].GoS(c2, b + 3))); c.X ^= c2.X;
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
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    H.Move();
                    a /= a - a;
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((a & 3) == 0)
                    {
                        a += c.Null[1];
                    }
                    b ^= a + 66;
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move();
                    throw new E1(b);
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    if ((a & 1) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
            }
            for (int i2 = 0; i2 < 2; i2++)
            {
                H.Move();
                try
                {
                    H.Move();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a += c.Arr.Length * 59;
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    a += c.Arr.Length * 50;
                }
                try
                {
                    s = H.Mix(s, a + "7");
                    c.X += a + 4;
                    a += c.Null[1];
                }
                finally
                {
                    H.Move();
                }
            }
        }
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Guid> A15(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m15"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            try
            {
                {
                    var c2 = new Ctx { X = c.X }; var t = Slot.T[8].Go(c2, a * 31 + 7); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                if ((a & 3) != 1)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            a += int.Parse("x");
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                }
                b ^= a + 19;
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                if ((b & 7) == 0)
                {
                    H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            try
            {
                await Task.Yield(); st = 1;
                if ((a & 3) != 0)
                {
                    throw new E2(a + 1);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 3) == 0)
                {
                    a += c.Null[1];
                }
                for (int i2 = 0; i2 < 3; i2++)
                {
                    if ((a & 3) == 0)
                    {
                        H.Throw(a);
                    }
                    await Task.Yield(); st = 1;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                s = H.Mix(s, H.Show(await Slot.T[4].Go(c, s.Length + a).ConfigureAwait(false))); st = 1;
                c.O = s + "33"; s = c.O + "o";
            }
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 7) == 0)
            {
                throw new E1(b);
            }
            for (int i4 = 0; i4 < 3; i4++)
            {
                await H.Inline(); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    s = (string)(object)c;
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
            }
        }
        await Task.Yield(); st = 1;
        if ((a & 1) == 1)
        {
            throw new E1(b);
        }
        if ((a & 3) == 0)
        {
            a += int.Parse("x");
        }
        try
        {
            if ((a & 1) == 0)
            {
                throw new E1(b);
            }
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            b ^= a + 51;
            if ((a & 3) == 0)
            {
                H.Throw(a);
            }
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Guid S15(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m15";
        try
        {
            try
            {
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[8].GoS(c2, a * 31 + 7))); c.X ^= c2.X;
                }
                if ((a & 3) != 1)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
            a += int.Parse("x");
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
                }
                b ^= a + 19;
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((b & 7) == 0)
                {
                    return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                }
                a ^= H.Code(e3);
            }
            try
            {
                if ((a & 3) != 0)
                {
                    throw new E2(a + 1);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                if ((a & 3) == 0)
                {
                    a += c.Null[1];
                }
                for (int i2 = 0; i2 < 3; i2++)
                {
                    if ((a & 3) == 0)
                    {
                        H.Throw(a);
                    }
                }
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i3 = 0; i3 < 3; i3++)
                {
                    H.Move();
                    H.Move();
                    H.Move();
                }
                s = H.Mix(s, H.Show(Slot.T[4].GoS(c, s.Length + a)));
                c.O = s + "33"; s = c.O + "o";
            }
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 7) == 0)
            {
                throw new E1(b);
            }
            for (int i4 = 0; i4 < 3; i4++)
            {
                try
                {
                    H.Move();
                    H.Move();
                    s = (string)(object)c;
                }
                finally
                {
                    H.Move();
                    H.Move();
                    H.Move();
                }
            }
        }
        if ((a & 1) == 1)
        {
            throw new E1(b);
        }
        if ((a & 3) == 0)
        {
            a += int.Parse("x");
        }
        try
        {
            if ((a & 1) == 0)
            {
                throw new E1(b);
            }
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            b ^= a + 51;
            if ((a & 3) == 0)
            {
                H.Throw(a);
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<string> A16(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m16"; int st = 0;
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            await H.Inline(); st = 1;
            if ((b & 7) == 5)
            {
                H.Hit(st); return H.Mix(s, a + "," + b);
            }
            H.ThrowThrough(a);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        for (int i1 = 0; i1 < 2; i1++)
        {
            s = H.Mix(s, a + "57");
        }
        s = H.Mix(s, H.Show(await Slot.T[7].Go(c, s.Length + a))); st = 1;
        try
        {
            await Task.Yield(); st = 1;
            try
            {
                s = H.Mix(s, H.Show(await Slot.T[2].Go(c, a ^ b))); st = 1;
                H.Move(); H.Moved(ref st);
                b ^= a + 95;
                throw new E1(b);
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
                for (int i2 = 0; i2 < 3; i2++)
                {
                    if ((a & 1) == 1)
                    {
                        throw new E2(a + 1);
                    }
                }
            }
            H.Move(); H.Moved(ref st);
            if ((a & 3) != 2)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        H.Hit(st); return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string S16(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m16";
        H.Move();
        try
        {
            if ((b & 7) == 5)
            {
                return H.Mix(s, a + "," + b);
            }
            H.ThrowThrough(a);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        for (int i1 = 0; i1 < 2; i1++)
        {
            s = H.Mix(s, a + "57");
        }
        s = H.Mix(s, H.Show(Slot.T[7].GoS(c, s.Length + a)));
        try
        {
            try
            {
                s = H.Mix(s, H.Show(Slot.T[2].GoS(c, a ^ b)));
                H.Move();
                b ^= a + 95;
                throw new E1(b);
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
                for (int i2 = 0; i2 < 3; i2++)
                {
                    if ((a & 1) == 1)
                    {
                        throw new E2(a + 1);
                    }
                }
            }
            H.Move();
            if ((a & 3) != 2)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a ^= H.Code(e2);
        }
        return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Guid> A17(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m17"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((a & 7) == 1)
            {
                H.Throw(a);
            }
            try
            {
                c.X += a + 50;
                H.ThrowThrough(a);
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    if ((a & 1) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a = H.CatchInside(a + 79);
                    H.Move(); H.Moved(ref st);
                    throw new E2(a + 1);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    c.X += a + 63;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 3) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                try
                {
                    a = H.CatchInside(a + 67);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a += int.Parse("x");
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 0)
                    {
                        a += c.Null[1];
                    }
                    await Task.Yield(); st = 1;
                }
                await H.Inline(); st = 1;
            }
        }
        if ((b & 7) == 6)
        {
            H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
        }
        for (int i2 = 0; i2 < 2; i2++)
        {
            try
            {
                try
                {
                    if ((a & 3) == 0)
                    {
                        a /= a - a;
                    }
                    H.ThrowDeep(b, 3);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    s = H.Mix(s, a + "53");
                    if ((a & 3) == 1)
                    {
                        a /= a - a;
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.X += a + 10;
                    a = H.CatchInside(a + 30);
                    if ((a & 1) == 1)
                    {
                        a += int.Parse("x");
                    }
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    H.Move(); H.Moved(ref st);
                    c.O = s + "94"; s = c.O + "o";
                    if ((a & 1) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    throw new E1(b);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        a += c.Null[1];
                    }
                    a = H.CatchInside(a + 98);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 32;
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                await H.Inline(); st = 1;
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    H.ThrowThrough(a);
                }
                finally
                {
                    if ((a & 7) == 1)
                    {
                        H.Throw(a);
                    }
                    a = H.CatchInside(a + 97);
                    H.Move(); H.Moved(ref st);
                }
            }
            try
            {
                await H.Inline(); st = 1;
                try
                {
                    await H.Inline(); st = 1;
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    H.ThrowDeep(b, 3);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    a += c.Arr.Length * 18;
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                throw new E2(a + 1);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            s = H.Mix(s, a + "58");
        }
        try
        {
            await Task.Yield(); st = 1;
            await Task.Yield(); st = 1;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((b & 7) == 6)
            {
                H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
            }
            H.Move(); H.Moved(ref st);
            try
            {
                if ((a & 3) == 0)
                {
                    a += c.Null[1];
                }
                H.Move(); H.Moved(ref st);
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 0)
                    {
                        throw new E1(b);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                b ^= a + 92;
                c.X += a + 69;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                s = H.Mix(s, H.Show(await Slot.T[11].Go(c, (a & 255) + v))); st = 1;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.ThrowDeep(b, 3);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
                a = a * 31 + 66;
            }
            H.Move(); H.Moved(ref st);
            await Task.Yield(); st = 1;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Guid S17(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m17";
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((a & 7) == 1)
            {
                H.Throw(a);
            }
            try
            {
                c.X += a + 50;
                H.ThrowThrough(a);
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                try
                {
                    if ((a & 1) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a = H.CatchInside(a + 79);
                    H.Move();
                    throw new E2(a + 1);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    c.X += a + 63;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 3) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                try
                {
                    a = H.CatchInside(a + 67);
                    H.Move();
                    H.Move();
                    a += int.Parse("x");
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    H.Move();
                    if ((a & 1) == 1)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 0)
                    {
                        a += c.Null[1];
                    }
                }
            }
        }
        if ((b & 7) == 6)
        {
            return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
        }
        for (int i2 = 0; i2 < 2; i2++)
        {
            try
            {
                try
                {
                    if ((a & 3) == 0)
                    {
                        a /= a - a;
                    }
                    H.ThrowDeep(b, 3);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    s = H.Mix(s, a + "53");
                    if ((a & 3) == 1)
                    {
                        a /= a - a;
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.X += a + 10;
                    a = H.CatchInside(a + 30);
                    if ((a & 1) == 1)
                    {
                        a += int.Parse("x");
                    }
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                try
                {
                    H.Move();
                    c.O = s + "94"; s = c.O + "o";
                    if ((a & 1) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    throw new E1(b);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        a += c.Null[1];
                    }
                    a = H.CatchInside(a + 98);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    a += c.Arr.Length * 32;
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
            finally
            {
                try
                {
                    H.Move();
                    H.ThrowThrough(a);
                }
                finally
                {
                    if ((a & 7) == 1)
                    {
                        H.Throw(a);
                    }
                    a = H.CatchInside(a + 97);
                    H.Move();
                }
            }
            try
            {
                try
                {
                    H.Move();
                    H.ThrowDeep(b, 3);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    a += c.Arr.Length * 18;
                    a ^= H.Code(e4);
                }
                throw new E2(a + 1);
            }
            catch (E1 e3)
            {
                a += e3.V;
                a ^= H.Code(e3);
            }
            s = H.Mix(s, a + "58");
        }
        try
        {
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((b & 7) == 6)
            {
                return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
            }
            H.Move();
            try
            {
                if ((a & 3) == 0)
                {
                    a += c.Null[1];
                }
                H.Move();
                try
                {
                    H.Move();
                    if ((a & 3) != 0)
                    {
                        throw new E1(b);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    a ^= H.Code(e4);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                b ^= a + 92;
                c.X += a + 69;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                s = H.Mix(s, H.Show(Slot.T[11].GoS(c, (a & 255) + v)));
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    H.Move();
                    H.ThrowDeep(b, 3);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                H.Move();
                a = a * 31 + 66;
            }
            H.Move();
        }
        H.Move();
        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Big> A18(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m18"; int st = 0;
        await Task.Yield(); st = 1;
        a = a * 31 + 11;
        a = a * 31 + 57;
        s = H.Mix(s, H.Show(await Slot.T[0].Go(c, s.Length + a))); st = 1;
        try
        {
            a = a * 31 + 83;
            s = H.Mix(s, H.Show(await Slot.T[9].Go(c, a ^ b))); st = 1;
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            if ((a & 3) != 1)
            {
                H.ThrowDeep(b, 3);
            }
        }
        finally
        {
            try
            {
                try
                {
                    if ((a & 7) == 0)
                    {
                        a += c.Null[1];
                    }
                    throw new E2(a + 1);
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 0)
                    {
                        H.ThrowThrough(a);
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
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                }
                throw new E1(b);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                for (int i2 = 0; i2 < 3; i2++)
                {
                    a = a * 31 + 58;
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    if ((a & 3) == 1)
                    {
                        s = (string)(object)c;
                    }
                    if ((a & 3) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    H.Move(); H.Moved(ref st);
                    H.ThrowDeep(b, 3);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    c.X += a + 61;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a = H.CatchInside(a + 93);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    throw new E2(a + 1);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                    b ^= a + 96;
                    a ^= H.Code(e4);
                }
                await H.Inline(); st = 1;
            }
            try
            {
                await Task.Yield(); st = 1;
                H.Move(); H.Moved(ref st);
                try
                {
                    if ((a & 7) == 0)
                    {
                        throw new E1(b);
                    }
                    a += int.Parse("x");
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
                }
                if ((a & 3) != 3)
                {
                    throw new E1(b);
                }
            }
            catch (Exception e3) when (H.Filter(v, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
        }
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S18(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m18";
        a = a * 31 + 11;
        a = a * 31 + 57;
        s = H.Mix(s, H.Show(Slot.T[0].GoS(c, s.Length + a)));
        try
        {
            a = a * 31 + 83;
            s = H.Mix(s, H.Show(Slot.T[9].GoS(c, a ^ b)));
            if ((a & 3) != 1)
            {
                H.ThrowDeep(b, 3);
            }
        }
        finally
        {
            try
            {
                try
                {
                    if ((a & 7) == 0)
                    {
                        a += c.Null[1];
                    }
                    throw new E2(a + 1);
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    if ((a & 1) == 0)
                    {
                        H.ThrowThrough(a);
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
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                }
                throw new E1(b);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                for (int i2 = 0; i2 < 3; i2++)
                {
                    a = a * 31 + 58;
                    H.Move();
                }
                try
                {
                    if ((a & 3) == 1)
                    {
                        s = (string)(object)c;
                    }
                    if ((a & 3) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    H.Move();
                    H.ThrowDeep(b, 3);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    c.X += a + 61;
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    H.Move();
                    a = H.CatchInside(a + 93);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move();
                    throw new E2(a + 1);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                    b ^= a + 96;
                    a ^= H.Code(e4);
                }
            }
            try
            {
                H.Move();
                try
                {
                    if ((a & 7) == 0)
                    {
                        throw new E1(b);
                    }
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
                }
                if ((a & 3) != 3)
                {
                    throw new E1(b);
                }
            }
            catch (Exception e3) when (H.Filter(v, 3))
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
        }
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Bytes> A19(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m19"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            try
            {
                await Task.Yield(); st = 1;
                try
                {
                    if ((b & 7) == 0)
                    {
                        H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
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
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                for (int i1 = 0; i1 < 2; i1++)
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 1) == 0)
                {
                    a /= a - a;
                }
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, a + "3");
                    await Task.Yield(); st = 1;
                    b ^= a + 2;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            await Task.Yield(); st = 1;
            a = H.CatchInside(a + 60);
            if ((a & 3) != 0)
            {
                a += c.Null[1];
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        try
        {
            try
            {
                H.Move(); H.Moved(ref st);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.ThrowDeep(b, 3);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await Slot.T[3].Go(c, a * 31 + 7).ConfigureAwait(false))); st = 1;
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.X += a + 13;
                }
                await Task.Yield(); st = 1;
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
            }
            H.Throw(a);
        }
        finally
        {
            H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await Slot.T[6].Go(c, s.Length + a))); st = 1;
        }
        try
        {
            try
            {
                H.Move(); H.Moved(ref st);
                s = (string)(object)c;
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                c.X += a + 85;
                if ((a & 3) == 0)
                {
                    H.ThrowThrough(a);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                a += c.Arr.Length * 23;
                if ((b & 7) == 6)
                {
                    H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                }
                a ^= H.Code(e3);
            }
            s = (string)(object)c;
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                if ((a & 3) == 1)
                {
                    a += int.Parse("x");
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 7) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    b ^= a + 39;
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                for (int i3 = 0; i3 < 3; i3++)
                {
                    c.X += a + 99;
                }
                if ((a & 1) == 0)
                {
                    H.ThrowThrough(a);
                }
            }
            try
            {
                if ((a & 3) == 0)
                {
                    a += c.Null[1];
                }
                c.O = s + "80"; s = c.O + "o";
                H.ThrowThrough(a);
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                a += c.Arr.Length * 22;
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 7) == 1)
                {
                    a += int.Parse("x");
                }
                a ^= H.Code(e3);
            }
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            a += c.Arr.Length * 76;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Bytes S19(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m19";
        try
        {
            try
            {
                try
                {
                    if ((b & 7) == 0)
                    {
                        return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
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
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                }
                if ((a & 1) == 0)
                {
                    a /= a - a;
                }
                try
                {
                    H.Move();
                    H.Move();
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    s = H.Mix(s, a + "3");
                    b ^= a + 2;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            a = H.CatchInside(a + 60);
            if ((a & 3) != 0)
            {
                a += c.Null[1];
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            a ^= H.Code(e2);
        }
        try
        {
            try
            {
                H.Move();
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    H.ThrowDeep(b, 3);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    s = H.Mix(s, H.Show(Slot.T[3].GoS(c, a * 31 + 7)));
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.X += a + 13;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
            }
            H.Throw(a);
        }
        finally
        {
            H.Move();
            s = H.Mix(s, H.Show(Slot.T[6].GoS(c, s.Length + a)));
        }
        try
        {
            try
            {
                H.Move();
                s = (string)(object)c;
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                H.Move();
                c.X += a + 85;
                if ((a & 3) == 0)
                {
                    H.ThrowThrough(a);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                a += c.Arr.Length * 23;
                if ((b & 7) == 6)
                {
                    return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                }
                a ^= H.Code(e3);
            }
            s = (string)(object)c;
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                if ((a & 3) == 1)
                {
                    a += int.Parse("x");
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move();
                    H.Move();
                    if ((a & 3) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                if ((a & 7) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    b ^= a + 39;
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
                for (int i3 = 0; i3 < 3; i3++)
                {
                    c.X += a + 99;
                }
                if ((a & 1) == 0)
                {
                    H.ThrowThrough(a);
                }
            }
            try
            {
                if ((a & 3) == 0)
                {
                    a += c.Null[1];
                }
                c.O = s + "80"; s = c.O + "o";
                H.ThrowThrough(a);
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                H.Move();
                a += c.Arr.Length * 22;
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                if ((a & 7) == 1)
                {
                    a += int.Parse("x");
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            a += c.Arr.Length * 76;
            a ^= H.Code(e2);
        }
        H.Move();
        return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<long> A20(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m20"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            {
                var c2 = new Ctx { X = c.X }; var t = Slot.T[0].Go(c2, (a & 255) + v); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
            if ((a & 3) != 2)
            {
                H.ThrowDeep(b, 3);
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    a /= a - a;
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    c.X += a + 35;
                    a ^= H.Code(e4);
                }
                finally
                {
                    await Task.Yield(); st = 1;
                    if ((a & 7) == 1)
                    {
                        a += int.Parse("x");
                    }
                    s = H.Mix(s, a + "22");
                }
                a = a * 31 + 52;
            }
            a ^= H.Code(e2);
        }
        s = H.Mix(s, a + "88");
        for (int i2 = 0; i2 < 2; i2++)
        {
            try
            {
                await Task.Yield(); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 50;
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 7) == 1)
                    {
                        a += c.Null[1];
                    }
                    a ^= H.Code(e4);
                }
                a += c.Null[1];
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                if ((b & 3) == 2)
                {
                    throw;
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    a = a * 31 + 70;
                    if ((a & 3) != 3)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        throw new E1(b);
                    }
                    a = H.CatchInside(a + 28);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
                if ((a & 3) == 0)
                {
                    a += c.Null[1];
                }
            }
        }
        c.O = s + "59"; s = c.O + "o";
        try
        {
            if ((a & 3) == 0)
            {
                a /= a - a;
            }
            s = (string)(object)c;
        }
        finally
        {
            H.Move(); H.Moved(ref st);
        }
        H.Hit(st); return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long S20(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m20";
        try
        {
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[0].GoS(c2, (a & 255) + v))); c.X ^= c2.X;
            }
            if ((a & 3) != 2)
            {
                H.ThrowDeep(b, 3);
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            H.Move();
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    H.Move();
                    a /= a - a;
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    c.X += a + 35;
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 7) == 1)
                    {
                        a += int.Parse("x");
                    }
                    s = H.Mix(s, a + "22");
                }
                a = a * 31 + 52;
            }
            a ^= H.Code(e2);
        }
        s = H.Mix(s, a + "88");
        for (int i2 = 0; i2 < 2; i2++)
        {
            try
            {
                try
                {
                    H.Move();
                    a += c.Arr.Length * 50;
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 7) == 1)
                    {
                        a += c.Null[1];
                    }
                    a ^= H.Code(e4);
                }
                a += c.Null[1];
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                if ((b & 3) == 2)
                {
                    throw;
                }
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    a = a * 31 + 70;
                    if ((a & 3) != 3)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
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
                        throw new E1(b);
                    }
                    a = H.CatchInside(a + 28);
                    H.Move();
                    a ^= H.Code(e4);
                }
                H.Move();
                if ((a & 3) == 0)
                {
                    a += c.Null[1];
                }
            }
        }
        c.O = s + "59"; s = c.O + "o";
        try
        {
            if ((a & 3) == 0)
            {
                a /= a - a;
            }
            s = (string)(object)c;
        }
        finally
        {
            H.Move();
        }
        return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A21<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m21"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        await Task.Yield(); st = 1;
        if ((b & 7) == 4)
        {
            H.Hit(st); return x;
        }
        a += c.Arr.Length * 63;
        try
        {
            s = H.Mix(s, H.Show(await Slot.T[0].Go(c, b + 3))); st = 1;
            c.X += a + 61;
            s = (string)(object)c;
        }
        finally
        {
            try
            {
                if ((a & 1) == 0)
                {
                    a += int.Parse("x");
                }
                H.Move(); H.Moved(ref st);
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                c.O = s + "90"; s = c.O + "o";
                if ((a & 3) == 1)
                {
                    H.ThrowThrough(a);
                }
            }
            c.X += a + 45;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S21<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m21";
        if ((b & 7) == 4)
        {
            return x;
        }
        a += c.Arr.Length * 63;
        try
        {
            s = H.Mix(s, H.Show(Slot.T[0].GoS(c, b + 3)));
            c.X += a + 61;
            s = (string)(object)c;
        }
        finally
        {
            try
            {
                if ((a & 1) == 0)
                {
                    a += int.Parse("x");
                }
                H.Move();
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                c.O = s + "90"; s = c.O + "o";
                if ((a & 3) == 1)
                {
                    H.ThrowThrough(a);
                }
            }
            c.X += a + 45;
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<int[]> A22(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m22"; int st = 0;
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        s = H.Mix(s, H.Show(await Slot.T[5].Go(c, a ^ b).ConfigureAwait(false))); st = 1;
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[11].Go(c2, s.Length + a); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        for (int i1 = 0; i1 < 3; i1++)
        {
            await H.Inline(); st = 1;
            try
            {
                b ^= a + 47;
                try
                {
                    if ((a & 1) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    c.X += a + 66;
                    if ((a & 3) != 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 3) == 1)
                    {
                        throw;
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    b ^= a + 17;
                }
                await H.Inline(); st = 1;
            }
            finally
            {
                a = a * 31 + 31;
            }
            try
            {
                H.Move(); H.Moved(ref st);
                if ((a & 3) != 1)
                {
                    throw new E1(b);
                }
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
        }
        try
        {
            try
            {
                a = H.CatchInside(a + 71);
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                    await H.Inline(); st = 1;
                    s = (string)(object)c;
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 1)
                    {
                        throw new E1(b);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                await Task.Yield(); st = 1;
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 0)
                    {
                        a /= a - a;
                    }
                    H.Move(); H.Moved(ref st);
                }
            }
            H.Move(); H.Moved(ref st);
            for (int i3 = 0; i3 < 2; i3++)
            {
                if ((a & 1) == 0)
                {
                    throw new E2(a + 1);
                }
            }
            throw new E2(a + 1);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a /= a - a;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
                s = H.Mix(s, a + "61");
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 81;
                    H.ThrowThrough(a);
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                for (int i4 = 0; i4 < 3; i4++)
                {
                    if ((a & 7) == 0)
                    {
                        a /= a - a;
                    }
                    H.Move(); H.Moved(ref st);
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            c.O = s + "7"; s = c.O + "o";
            if ((a & 1) == 1)
            {
                a += int.Parse("x");
            }
            a ^= H.Code(e2);
        }
        H.Hit(st); return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int[] S22(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m22";
        H.Move();
        s = H.Mix(s, H.Show(Slot.T[5].GoS(c, a ^ b)));
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[11].GoS(c2, s.Length + a))); c.X ^= c2.X;
        }
        for (int i1 = 0; i1 < 3; i1++)
        {
            try
            {
                b ^= a + 47;
                try
                {
                    if ((a & 1) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    c.X += a + 66;
                    if ((a & 3) != 0)
                    {
                        c.O = null; s = c.O.ToString();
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
                    if ((b & 3) == 1)
                    {
                        throw;
                    }
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    b ^= a + 17;
                }
            }
            finally
            {
                a = a * 31 + 31;
            }
            try
            {
                H.Move();
                if ((a & 3) != 1)
                {
                    throw new E1(b);
                }
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
        }
        try
        {
            try
            {
                a = H.CatchInside(a + 71);
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 1) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                    s = (string)(object)c;
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    if ((a & 3) == 1)
                    {
                        throw new E1(b);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move();
                    if ((a & 3) == 0)
                    {
                        a /= a - a;
                    }
                    H.Move();
                }
            }
            H.Move();
            for (int i3 = 0; i3 < 2; i3++)
            {
                if ((a & 1) == 0)
                {
                    throw new E2(a + 1);
                }
            }
            throw new E2(a + 1);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            try
            {
                try
                {
                    H.Move();
                    if ((a & 1) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a /= a - a;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                H.Move();
                s = H.Mix(s, a + "61");
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    a += c.Arr.Length * 81;
                    H.ThrowThrough(a);
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                for (int i4 = 0; i4 < 3; i4++)
                {
                    if ((a & 7) == 0)
                    {
                        a /= a - a;
                    }
                    H.Move();
                }
                H.Move();
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            c.O = s + "7"; s = c.O + "o";
            if ((a & 1) == 1)
            {
                a += int.Parse("x");
            }
            a ^= H.Code(e2);
        }
        return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Big> A23(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m23"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            await Task.Yield(); st = 1;
            s = (string)(object)c;
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, a + "72");
            for (int i1 = 0; i1 < 3; i1++)
            {
                a = a * 31 + 55;
                try
                {
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    if ((a & 1) == 0)
                    {
                        throw new E2(a + 1);
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    c.X += a + 98;
                    H.Move(); H.Moved(ref st);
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
                    a = a * 31 + 48;
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 1) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            a ^= H.Code(e2);
        }
        for (int i2 = 0; i2 < 3; i2++)
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        }
        if ((a & 1) == 1)
        {
            throw new E2(a + 1);
        }
        try
        {
            await Task.Yield(); st = 1;
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            c.X += a + 14;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, H.Show(await Slot.T[2].Go(c, (a & 255) + v))); st = 1;
            await Task.Yield(); st = 1;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S23(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m23";
        try
        {
            s = (string)(object)c;
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            s = H.Mix(s, a + "72");
            for (int i1 = 0; i1 < 3; i1++)
            {
                a = a * 31 + 55;
                try
                {
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    if ((a & 1) == 0)
                    {
                        throw new E2(a + 1);
                    }
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    c.X += a + 98;
                    H.Move();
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
                    a = a * 31 + 48;
                    H.Move();
                }
                if ((a & 1) == 0)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            a ^= H.Code(e2);
        }
        for (int i2 = 0; i2 < 3; i2++)
        {
        }
        if ((a & 1) == 1)
        {
            throw new E2(a + 1);
        }
        try
        {
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            c.X += a + 14;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            s = H.Mix(s, H.Show(Slot.T[2].GoS(c, (a & 255) + v)));
            H.Move();
            a ^= H.Code(e2);
        }
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Bytes> A32(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m32"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            try
            {
                if ((a & 3) == 0)
                {
                    H.ThrowThrough(a);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 3) == 0)
                    {
                        throw;
                    }
                    if ((b & 7) == 7)
                    {
                        H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                    }
                    c.X += a + 42;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            for (int i2 = 0; i2 < 2; i2++)
            {
                try
                {
                    s = H.Mix(s, a + "31");
                    b ^= a + 7;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 3)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 7) == 7)
                    {
                        H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                    }
                    await Task.Yield(); st = 1;
                    if ((a & 7) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
            }
            throw new E1(b);
        }
        catch (Exception e2) when (H.Filter(v, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            c.O = s + "58"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move(); H.Moved(ref st);
        }
        b ^= a + 81;
        H.Move(); H.Moved(ref st);
        try
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    a += c.Arr.Length * 84;
                    H.Move(); H.Moved(ref st);
                    H.ThrowDeep(b, 3);
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 1) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 1)
                    {
                        a += c.Null[1];
                    }
                    a ^= H.Code(e4);
                }
                a = H.CatchInside(a + 34);
            }
            a /= a - a;
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                a = a * 31 + 25;
                a /= a - a;
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                a += c.Arr.Length * 48;
                a ^= H.Code(e3);
            }
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        s = H.Mix(s, H.Show(await Q.A17(c, b).ConfigureAwait(false))); st = 1;
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Bytes S32(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m32";
        try
        {
            try
            {
                if ((a & 3) == 0)
                {
                    H.ThrowThrough(a);
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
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
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    if ((b & 3) == 0)
                    {
                        throw;
                    }
                    if ((b & 7) == 7)
                    {
                        return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                    }
                    c.X += a + 42;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            for (int i2 = 0; i2 < 2; i2++)
            {
                try
                {
                    s = H.Mix(s, a + "31");
                    b ^= a + 7;
                    H.Move();
                    if ((a & 3) != 3)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    if ((b & 7) == 7)
                    {
                        return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                    }
                    if ((a & 7) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    H.Move();
                }
            }
            throw new E1(b);
        }
        catch (Exception e2) when (H.Filter(v, 3))
        {
            a += H.Code(e2);
            c.O = s + "58"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move();
        }
        b ^= a + 81;
        H.Move();
        try
        {
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    a += c.Arr.Length * 84;
                    H.Move();
                    H.ThrowDeep(b, 3);
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    if ((a & 1) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    H.Move();
                    if ((a & 3) == 1)
                    {
                        a += c.Null[1];
                    }
                    a ^= H.Code(e4);
                }
                a = H.CatchInside(a + 34);
            }
            a /= a - a;
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                a = a * 31 + 25;
                a /= a - a;
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                a += c.Arr.Length * 48;
                a ^= H.Code(e3);
            }
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            a ^= H.Code(e2);
        }
        s = H.Mix(s, H.Show(Q.S17(c, b)));
        H.Move();
        return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int> A33(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m33"; int st = 0;
        await Task.Yield(); st = 1;
        if ((a & 7) == 0)
        {
            throw new E1(b);
        }
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((a & 7) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            if ((a & 7) == 0)
            {
                a += c.Null[1];
            }
        }
        try
        {
            a += c.Arr.Length * 31;
            try
            {
                await H.Inline(); st = 1;
                H.Move(); H.Moved(ref st);
                if ((a & 3) != 2)
                {
                    s = (string)(object)c;
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                try
                {
                    a = H.CatchInside(a + 96);
                    H.ThrowDeep(b, 3);
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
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
                    {
                        var c2 = new Ctx { X = c.X }; var t = Slot.T[7].Go(c2, a); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                }
                if ((b & 7) == 3)
                {
                    H.Hit(st); return a ^ b;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "48");
                    if ((a & 1) == 1)
                    {
                        a += int.Parse("x");
                    }
                }
                for (int i3 = 0; i3 < 3; i3++)
                {
                    H.Move(); H.Moved(ref st);
                }
            }
            a /= a - a;
        }
        catch (Exception e2) when (H.Filter(v, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            for (int i4 = 0; i4 < 2; i4++)
            {
                a = H.CatchInside(a + 53);
                if ((a & 3) == 1)
                {
                    throw new E2(a + 1);
                }
                a += c.Arr.Length * 6;
            }
            if ((b & 3) == 1)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S33(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m33";
        if ((a & 7) == 0)
        {
            throw new E1(b);
        }
        for (int i1 = 0; i1 < 2; i1++)
        {
            if ((a & 7) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            if ((a & 7) == 0)
            {
                a += c.Null[1];
            }
        }
        try
        {
            a += c.Arr.Length * 31;
            try
            {
                H.Move();
                if ((a & 3) != 2)
                {
                    s = (string)(object)c;
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                H.Move();
                try
                {
                    a = H.CatchInside(a + 96);
                    H.ThrowDeep(b, 3);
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
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[7].GoS(c2, a))); c.X ^= c2.X;
                    }
                }
                if ((b & 7) == 3)
                {
                    return a ^ b;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move();
                    s = H.Mix(s, a + "48");
                    if ((a & 1) == 1)
                    {
                        a += int.Parse("x");
                    }
                }
                for (int i3 = 0; i3 < 3; i3++)
                {
                    H.Move();
                }
            }
            a /= a - a;
        }
        catch (Exception e2) when (H.Filter(v, 3))
        {
            a += H.Code(e2);
            for (int i4 = 0; i4 < 2; i4++)
            {
                a = H.CatchInside(a + 53);
                if ((a & 3) == 1)
                {
                    throw new E2(a + 1);
                }
                a += c.Arr.Length * 6;
            }
            if ((b & 3) == 1)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A34<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m34"; int st = 0;
        H.Move(); H.Moved(ref st);
        for (int i1 = 0; i1 < 3; i1++)
        {
            try
            {
                try
                {
                    await Task.Yield(); st = 1;
                    throw new E2(a + 1);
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
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "89");
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    if ((a & 1) == 1)
                    {
                        s = (string)(object)c;
                    }
                    await Task.Yield(); st = 1;
                    if ((a & 3) != 3)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a += c.Arr.Length * 43;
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
                    H.Move(); H.Moved(ref st);
                }
                a += int.Parse("x");
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "93");
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a = H.CatchInside(a + 58);
                    a ^= H.Code(e4);
                }
            }
        }
        try
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                if ((a & 7) == 0)
                {
                    throw new E1(b);
                }
            }
            try
            {
                c.X += a + 76;
                H.Move(); H.Moved(ref st);
                c.O = s + "75"; s = c.O + "o";
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                a = a * 31 + 16;
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                c.O = s + "39"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                a = a * 31 + 17;
            }
            throw new E1(b);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            await Task.Yield(); st = 1;
            for (int i3 = 0; i3 < 2; i3++)
            {
                c.X += a + 38;
                a = H.CatchInside(a + 35);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    H.Move(); H.Moved(ref st);
                }
                b ^= a + 20;
                a += c.Arr.Length * 53;
                a += c.Arr[(b & 7) + 3];
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                for (int i5 = 0; i5 < 3; i5++)
                {
                    c.X += a + 37;
                    if ((a & 3) == 1)
                    {
                        H.Throw(a);
                    }
                    if ((a & 7) == 0)
                    {
                        s = (string)(object)c;
                    }
                }
                for (int i6 = 0; i6 < 2; i6++)
                {
                    if ((a & 1) == 1)
                    {
                        a /= a - a;
                    }
                }
                s = H.Mix(s, a + "72");
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                c.X += a + 61;
                a ^= H.Code(e3);
            }
            finally
            {
                c.X += a + 34;
                s = H.Mix(s, H.Show(await Q.A21(c, b, (s, a)))); st = 1;
            }
        }
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S34<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m34";
        H.Move();
        for (int i1 = 0; i1 < 3; i1++)
        {
            try
            {
                try
                {
                    throw new E2(a + 1);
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
                    H.Move();
                    s = H.Mix(s, a + "89");
                    H.Move();
                    a ^= H.Code(e4);
                }
                try
                {
                    if ((a & 1) == 1)
                    {
                        s = (string)(object)c;
                    }
                    if ((a & 3) != 3)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a += c.Arr.Length * 43;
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
                    H.Move();
                }
                a += int.Parse("x");
            }
            finally
            {
                H.Move();
                try
                {
                    H.Move();
                    H.Move();
                    s = H.Mix(s, a + "93");
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a = H.CatchInside(a + 58);
                    a ^= H.Code(e4);
                }
            }
        }
        try
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                if ((a & 7) == 0)
                {
                    throw new E1(b);
                }
            }
            try
            {
                c.X += a + 76;
                H.Move();
                c.O = s + "75"; s = c.O + "o";
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                a = a * 31 + 16;
                c.O = s + "39"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
                a = a * 31 + 17;
            }
            throw new E1(b);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            for (int i3 = 0; i3 < 2; i3++)
            {
                c.X += a + 38;
                a = H.CatchInside(a + 35);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                for (int i4 = 0; i4 < 3; i4++)
                {
                    H.Move();
                }
                b ^= a + 20;
                a += c.Arr.Length * 53;
                a += c.Arr[(b & 7) + 3];
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                for (int i5 = 0; i5 < 3; i5++)
                {
                    c.X += a + 37;
                    if ((a & 3) == 1)
                    {
                        H.Throw(a);
                    }
                    if ((a & 7) == 0)
                    {
                        s = (string)(object)c;
                    }
                }
                for (int i6 = 0; i6 < 2; i6++)
                {
                    if ((a & 1) == 1)
                    {
                        a /= a - a;
                    }
                }
                s = H.Mix(s, a + "72");
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                c.X += a + 61;
                a ^= H.Code(e3);
            }
            finally
            {
                c.X += a + 34;
                s = H.Mix(s, H.Show(Q.S21(c, b, (s, a))));
            }
        }
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<T> A35<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m35"; int st = 0;
        await Task.Yield(); st = 1;
        b ^= a + 28;
        if ((a & 1) == 1)
        {
            throw new E2(a + 1);
        }
        try
        {
            await H.Inline(); st = 1;
        }
        finally
        {
            s = H.Mix(s, H.Show(await Slot.T[29].Go(c, b).ConfigureAwait(false))); st = 1;
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                c.X += a + 6;
                if ((a & 3) != 3)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
        }
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S35<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m35";
        b ^= a + 28;
        if ((a & 1) == 1)
        {
            throw new E2(a + 1);
        }
        try
        {
        }
        finally
        {
            s = H.Mix(s, H.Show(Slot.T[29].GoS(c, b)));
            try
            {
                c.X += a + 6;
                if ((a & 3) != 3)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
        }
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<byte> A36(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m36"; int st = 0;
        await Task.Yield(); st = 1;
        c.X += a + 35;
        try
        {
            try
            {
                s = H.Mix(s, a + "71");
                throw new E1(b);
            }
            finally
            {
                await H.Inline(); st = 1;
            }
            H.Move(); H.Moved(ref st);
            try
            {
                c.O = s + "51"; s = c.O + "o";
                s = H.Mix(s, a + "97");
                for (int i1 = 0; i1 < 3; i1++)
                {
                    s = H.Mix(s, a + "31");
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                await Task.Yield(); st = 1;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            if ((a & 3) != 2)
            {
                a /= a - a;
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            if ((b & 3) == 0)
            {
                throw;
            }
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a = a * 31 + 68;
            a ^= H.Code(e2);
        }
        try
        {
            try
            {
                c.X += a + 59;
                {
                    var c2 = new Ctx { X = c.X }; var t = Slot.T[30].Go(c2, a); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                H.ThrowDeep(b, 3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                if ((a & 1) == 1)
                {
                    a += c.Null[1];
                }
                b ^= a + 64;
                a ^= H.Code(e3);
            }
            if ((b & 7) == 6)
            {
                H.Hit(st); return (byte)a;
            }
            if ((a & 3) != 2)
            {
                a /= a - a;
            }
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                b ^= a + 79;
                if ((a & 1) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                await H.Inline(); st = 1;
                await Task.Yield(); st = 1;
                a += c.Arr.Length * 80;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                s = H.Mix(s, H.Show(await Q.A13(c, b))); st = 1;
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            b ^= a + 64;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Hit(st); return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static byte S36(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m36";
        c.X += a + 35;
        try
        {
            try
            {
                s = H.Mix(s, a + "71");
                throw new E1(b);
            }
            finally
            {
            }
            H.Move();
            try
            {
                c.O = s + "51"; s = c.O + "o";
                s = H.Mix(s, a + "97");
                for (int i1 = 0; i1 < 3; i1++)
                {
                    s = H.Mix(s, a + "31");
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
                H.Move();
                H.Move();
                a ^= H.Code(e3);
            }
            if ((a & 3) != 2)
            {
                a /= a - a;
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            if ((b & 3) == 0)
            {
                throw;
            }
            H.Move();
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            a = a * 31 + 68;
            a ^= H.Code(e2);
        }
        try
        {
            try
            {
                c.X += a + 59;
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[30].GoS(c2, a))); c.X ^= c2.X;
                }
                H.ThrowDeep(b, 3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 1) == 1)
                {
                    a += c.Null[1];
                }
                b ^= a + 64;
                a ^= H.Code(e3);
            }
            if ((b & 7) == 6)
            {
                return (byte)a;
            }
            if ((a & 3) != 2)
            {
                a /= a - a;
            }
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            try
            {
                b ^= a + 79;
                if ((a & 1) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                a += c.Arr.Length * 80;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                s = H.Mix(s, H.Show(Q.S13(c, b)));
                H.Move();
                H.Move();
                a ^= H.Code(e3);
            }
            b ^= a + 64;
            H.Move();
            a ^= H.Code(e2);
        }
        return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<bool> A37(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m37"; int st = 0;
        await Task.Yield(); st = 1;
        s = H.Mix(s, a + "95");
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                if ((b & 7) == 3)
                {
                    H.Hit(st); return (a & 1) == 0;
                }
            }
            s = (string)(object)c;
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            await Task.Yield(); st = 1;
            try
            {
                a = H.CatchInside(a + 88);
                s = H.Mix(s, a + "50");
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    throw new E2(a + 1);
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    a = a * 31 + 61;
                    a += c.Arr.Length * 92;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 7) == 1)
                    {
                        H.Hit(st); return (a & 1) == 0;
                    }
                    c.X += a + 83;
                    a ^= H.Code(e4);
                }
                H.Throw(a);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                c.O = s + "2"; s = c.O + "o";
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 0)
                    {
                        a += int.Parse("x");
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
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 3) == 1)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                c.O = s + "88"; s = c.O + "o";
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            a += c.Arr.Length * 42;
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
                await Task.Yield(); st = 1;
                for (int i2 = 0; i2 < 2; i2++)
                {
                    c.O = s + "78"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    c.X += a + 63;
                    await Task.Yield(); st = 1;
                    if ((a & 3) != 3)
                    {
                        H.ThrowThrough(a);
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    c.X += a + 29;
                    if ((b & 7) == 1)
                    {
                        H.Hit(st); return (a & 1) == 0;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, H.Show(await Q.A19(c, a ^ b))); st = 1;
                    a ^= H.Code(e4);
                }
                s = (string)(object)c;
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                b ^= a + 58;
                a ^= H.Code(e3);
            }
            a += int.Parse("x");
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            if ((b & 7) == 2)
            {
                H.Hit(st); return (a & 1) == 0;
            }
            await Task.Yield(); st = 1;
            s = H.Mix(s, a + "28");
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool S37(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m37";
        s = H.Mix(s, a + "95");
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                if ((b & 7) == 3)
                {
                    return (a & 1) == 0;
                }
            }
            s = (string)(object)c;
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            try
            {
                a = H.CatchInside(a + 88);
                s = H.Mix(s, a + "50");
                try
                {
                    H.Move();
                    H.Move();
                    H.Move();
                    throw new E2(a + 1);
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    a = a * 31 + 61;
                    a += c.Arr.Length * 92;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((b & 7) == 1)
                    {
                        return (a & 1) == 0;
                    }
                    c.X += a + 83;
                    a ^= H.Code(e4);
                }
                H.Throw(a);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                c.O = s + "2"; s = c.O + "o";
                try
                {
                    H.Move();
                    if ((a & 3) != 0)
                    {
                        a += int.Parse("x");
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
                    H.Move();
                    H.Move();
                }
                if ((a & 3) == 1)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                c.O = s + "88"; s = c.O + "o";
                H.Move();
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            a += c.Arr.Length * 42;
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
                for (int i2 = 0; i2 < 2; i2++)
                {
                    c.O = s + "78"; s = c.O + "o";
                    H.Move();
                }
                try
                {
                    H.Move();
                    c.X += a + 63;
                    if ((a & 3) != 3)
                    {
                        H.ThrowThrough(a);
                    }
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    c.X += a + 29;
                    if ((b & 7) == 1)
                    {
                        return (a & 1) == 0;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    s = H.Mix(s, H.Show(Q.S19(c, a ^ b)));
                    a ^= H.Code(e4);
                }
                s = (string)(object)c;
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                b ^= a + 58;
                a ^= H.Code(e3);
            }
            a += int.Parse("x");
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((b & 7) == 2)
            {
                return (a & 1) == 0;
            }
            s = H.Mix(s, a + "28");
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        H.Move();
        return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<bool> A38(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m38"; int st = 0;
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            s = H.Mix(s, H.Show(await Q.A22(c, s.Length + a))); st = 1;
            try
            {
                await H.Inline(); st = 1;
                H.Move(); H.Moved(ref st);
                if ((a & 3) == 0)
                {
                    H.Throw(a);
                }
                a += c.Arr[(b & 7) + 3];
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 3) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                try
                {
                    b ^= a + 80;
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 12;
                    a += c.Null[1];
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((b & 3) == 0)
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
                if ((b & 3) == 1)
                {
                    throw;
                }
                s = H.Mix(s, H.Show(await Slot.T[5].Go(c, a).ConfigureAwait(false))); st = 1;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            H.Throw(a);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            try
            {
                H.Move(); H.Moved(ref st);
                if ((a & 3) != 1)
                {
                    a += c.Null[1];
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                a += c.Arr.Length * 68;
                try
                {
                    H.Move(); H.Moved(ref st);
                    c.O = s + "80"; s = c.O + "o";
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    a = H.CatchInside(a + 49);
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
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                try
                {
                    a = H.CatchInside(a + 9);
                    a += c.Arr.Length * 56;
                    H.Move(); H.Moved(ref st);
                    a += int.Parse("x");
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 0)
                    {
                        a += c.Null[1];
                    }
                }
            }
            if ((a & 3) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            c.O = s + "77"; s = c.O + "o";
            H.Move(); H.Moved(ref st);
            if ((a & 1) == 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                if ((a & 7) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 1)
                    {
                        H.Throw(a);
                    }
                    if ((a & 3) != 0)
                    {
                        H.ThrowDeep(b, 3);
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
                    s = H.Mix(s, a + "7");
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
            }
        }
        if ((b & 7) == 2)
        {
            H.Hit(st); return (a & 1) == 0;
        }
        try
        {
            try
            {
                a = H.CatchInside(a + 95);
                try
                {
                    if ((a & 1) == 0)
                    {
                        s = (string)(object)c;
                    }
                    await Task.Yield(); st = 1;
                    throw new E1(b);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((b & 7) == 2)
                    {
                        H.Hit(st); return (a & 1) == 0;
                    }
                    if ((a & 3) == 1)
                    {
                        a += int.Parse("x");
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    a ^= H.Code(e4);
                }
                c.X += a + 47;
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                c.O = s + "76"; s = c.O + "o";
                a = H.CatchInside(a + 68);
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    if ((a & 3) == 0)
                    {
                        a /= a - a;
                    }
                    a += int.Parse("x");
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    c.O = s + "10"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
                try
                {
                    c.X += a + 66;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 77;
                    a ^= H.Code(e4);
                }
            }
            H.Throw(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            await H.Inline(); st = 1;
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
        finally
        {
            await Task.Yield(); st = 1;
            await Task.Yield(); st = 1;
            a = H.CatchInside(a + 8);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool S38(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m38";
        H.Move();
        try
        {
            s = H.Mix(s, H.Show(Q.S22(c, s.Length + a)));
            try
            {
                H.Move();
                if ((a & 3) == 0)
                {
                    H.Throw(a);
                }
                a += c.Arr[(b & 7) + 3];
            }
            catch (E1 e3)
            {
                a += e3.V;
                if ((a & 3) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                try
                {
                    b ^= a + 80;
                    H.Move();
                    a += c.Arr.Length * 12;
                    a += c.Null[1];
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    if ((b & 3) == 0)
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
                if ((b & 3) == 1)
                {
                    throw;
                }
                s = H.Mix(s, H.Show(Slot.T[5].GoS(c, a)));
                H.Move();
                a ^= H.Code(e3);
            }
            H.Throw(a);
        }
        catch (E1 e2)
        {
            a += e2.V;
            H.Move();
            try
            {
                H.Move();
                if ((a & 3) != 1)
                {
                    a += c.Null[1];
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                H.Move();
                a += c.Arr.Length * 68;
                try
                {
                    H.Move();
                    c.O = s + "80"; s = c.O + "o";
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    a = H.CatchInside(a + 49);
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
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                H.Move();
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
                try
                {
                    a = H.CatchInside(a + 9);
                    a += c.Arr.Length * 56;
                    H.Move();
                    a += int.Parse("x");
                }
                finally
                {
                    H.Move();
                    if ((a & 3) == 0)
                    {
                        a += c.Null[1];
                    }
                }
            }
            if ((a & 3) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            c.O = s + "77"; s = c.O + "o";
            H.Move();
            if ((a & 1) == 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                if ((a & 7) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                try
                {
                    H.Move();
                    if ((a & 1) == 1)
                    {
                        H.Throw(a);
                    }
                    if ((a & 3) != 0)
                    {
                        H.ThrowDeep(b, 3);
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
                    s = H.Mix(s, a + "7");
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
        }
        if ((b & 7) == 2)
        {
            return (a & 1) == 0;
        }
        try
        {
            try
            {
                a = H.CatchInside(a + 95);
                try
                {
                    if ((a & 1) == 0)
                    {
                        s = (string)(object)c;
                    }
                    throw new E1(b);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((b & 7) == 2)
                    {
                        return (a & 1) == 0;
                    }
                    if ((a & 3) == 1)
                    {
                        a += int.Parse("x");
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    if ((a & 7) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    a ^= H.Code(e4);
                }
                c.X += a + 47;
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                c.O = s + "76"; s = c.O + "o";
                a = H.CatchInside(a + 68);
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    if ((a & 3) == 0)
                    {
                        a /= a - a;
                    }
                    a += int.Parse("x");
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    c.O = s + "10"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                H.Move();
                try
                {
                    c.X += a + 66;
                    H.Move();
                    H.Move();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a = a * 31 + 77;
                    a ^= H.Code(e4);
                }
            }
            H.Throw(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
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
        finally
        {
            a = H.CatchInside(a + 8);
        }
        H.Move();
        return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<object> A39(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m39"; int st = 0;
        if ((a & 7) == 0)
        {
            H.ThrowThrough(a);
        }
        try
        {
            a = a * 31 + 38;
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    b ^= a + 93;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 99;
                    a ^= H.Code(e4);
                }
                finally
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 1)
                    {
                        a /= a - a;
                    }
                }
                H.ThrowThrough(a);
            }
            catch (Exception e3) when (H.Filter(v, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                b ^= a + 78;
                if ((a & 7) == 1)
                {
                    H.Throw(a);
                }
                a ^= H.Code(e3);
            }
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            throw new E2(a + 1);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            s = H.Mix(s, H.Show(await Slot.T[25].Go(c, c.X + b))); st = 1;
            await Task.Yield(); st = 1;
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    s = H.Mix(s, H.Show(await Slot.T[6].Go(c, c.X + b))); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 3) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    a ^= H.Code(e4);
                }
                if ((a & 7) == 1)
                {
                    a /= a - a;
                }
                if ((a & 3) != 2)
                {
                    a /= a - a;
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                a = H.CatchInside(a + 52);
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a += c.Null[1];
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    c.X += a + 55;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                a += c.Arr.Length * 64;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            await Task.Yield(); st = 1;
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        try
        {
            if ((a & 3) == 0)
            {
                a += int.Parse("x");
            }
            a = a * 31 + 9;
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            if ((b & 7) == 3)
            {
                H.Hit(st); return (a & 1) == 0 ? (object)s : a;
            }
            if ((b & 3) == 2)
            {
                throw;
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
            H.Move(); H.Moved(ref st);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static object S39(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m39";
        if ((a & 7) == 0)
        {
            H.ThrowThrough(a);
        }
        try
        {
            a = a * 31 + 38;
            try
            {
                try
                {
                    H.Move();
                    b ^= a + 93;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a = a * 31 + 99;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    if ((a & 3) == 1)
                    {
                        a /= a - a;
                    }
                }
                H.ThrowThrough(a);
            }
            catch (Exception e3) when (H.Filter(v, 3))
            {
                a += H.Code(e3);
                b ^= a + 78;
                if ((a & 7) == 1)
                {
                    H.Throw(a);
                }
                a ^= H.Code(e3);
            }
            throw new E2(a + 1);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            s = H.Mix(s, H.Show(Slot.T[25].GoS(c, c.X + b)));
            try
            {
                try
                {
                    H.Move();
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    s = H.Mix(s, H.Show(Slot.T[6].GoS(c, c.X + b)));
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 3) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    a ^= H.Code(e4);
                }
                if ((a & 7) == 1)
                {
                    a /= a - a;
                }
                if ((a & 3) != 2)
                {
                    a /= a - a;
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                a = H.CatchInside(a + 52);
                try
                {
                    a += c.Null[1];
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    c.X += a + 55;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a += c.Arr.Length * 64;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        try
        {
            if ((a & 3) == 0)
            {
                a += int.Parse("x");
            }
            a = a * 31 + 9;
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            if ((b & 7) == 3)
            {
                return (a & 1) == 0 ? (object)s : a;
            }
            if ((b & 3) == 2)
            {
                throw;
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
            H.Move();
        }
        H.Move();
        return (a & 1) == 0 ? (object)s : a;
    }
}
