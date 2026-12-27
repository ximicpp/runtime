using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading; using System.Threading.Tasks;
public static class Q
{
    [MethodImpl(MethodImplOptions.NoInlining)] public static void QStart() { }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<string> A12(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m12"; int st = 0;
        await Task.Yield(); st = 1;
        if ((a & 7) == 1)
        {
            a /= a - a;
        }
        if ((a & 7) == 0)
        {
            a += int.Parse("x");
        }
        try
        {
            await H.Inline(); st = 1;
            H.ThrowThrough(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            {
                var c2 = new Ctx { X = c.X }; var t = Slot.T[10].Go(c2, c.X + b); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
            try
            {
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                s = H.Mix(s, H.Show(await Slot.T[4].Go(c, s.Length + a))); st = 1;
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 3)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                finally
                {
                    if ((a & 7) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 7) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move(); H.Moved(ref st);
                }
                for (int i1 = 0; i1 < 3; i1++)
                {
                    await Task.Yield(); st = 1;
                }
                a ^= H.Code(e3);
            }
            b ^= a + 21;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string S12(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m12";
        if ((a & 7) == 1)
        {
            a /= a - a;
        }
        if ((a & 7) == 0)
        {
            a += int.Parse("x");
        }
        try
        {
            H.ThrowThrough(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[10].GoS(c2, c.X + b))); c.X ^= c2.X;
            }
            try
            {
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                s = H.Mix(s, H.Show(Slot.T[4].GoS(c, s.Length + a)));
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    H.Move();
                    if ((a & 3) != 3)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                finally
                {
                    if ((a & 7) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 7) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    H.Move();
                }
                for (int i1 = 0; i1 < 3; i1++)
                {
                }
                a ^= H.Code(e3);
            }
            b ^= a + 21;
            a ^= H.Code(e2);
        }
        H.Move();
        return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<double> A13(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m13"; int st = 0;
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            await Task.Yield(); st = 1;
            await Task.Yield(); st = 1;
            s = H.Mix(s, H.Show(await Slot.T[11].Go(c, (a & 255) + v).ConfigureAwait(false))); st = 1;
            throw new E1(b);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, a + "67");
            try
            {
                H.Move(); H.Moved(ref st);
                a += c.Null[1];
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                await Task.Yield(); st = 1;
                a += c.Arr.Length * 89;
                a ^= H.Code(e3);
            }
            try
            {
                if ((a & 7) == 0)
                {
                    H.Throw(a);
                }
                if ((a & 3) == 0)
                {
                    throw new E1(b);
                }
                if ((b & 7) == 3)
                {
                    H.Hit(st); return a * 0.5 + b;
                }
                throw new E1(b);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                b ^= a + 51;
                H.Move(); H.Moved(ref st);
                a = a * 31 + 35;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        if ((b & 7) == 4)
        {
            H.Hit(st); return a * 0.5 + b;
        }
        try
        {
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 1)
                    {
                        a += c.Null[1];
                    }
                    await H.Inline(); st = 1;
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move(); H.Moved(ref st);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    H.ThrowThrough(a);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    a = H.CatchInside(a + 59);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 0)
                    {
                        a += int.Parse("x");
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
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
                await H.Inline(); st = 1;
            }
            H.ThrowThrough(a);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            for (int i3 = 0; i3 < 3; i3++)
            {
                await Task.Yield(); st = 1;
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(v, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static double S13(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m13";
        H.Move();
        try
        {
            s = H.Mix(s, H.Show(Slot.T[11].GoS(c, (a & 255) + v)));
            throw new E1(b);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            s = H.Mix(s, a + "67");
            try
            {
                H.Move();
                a += c.Null[1];
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                a += c.Arr.Length * 89;
                a ^= H.Code(e3);
            }
            try
            {
                if ((a & 7) == 0)
                {
                    H.Throw(a);
                }
                if ((a & 3) == 0)
                {
                    throw new E1(b);
                }
                if ((b & 7) == 3)
                {
                    return a * 0.5 + b;
                }
                throw new E1(b);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                b ^= a + 51;
                H.Move();
                a = a * 31 + 35;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        if ((b & 7) == 4)
        {
            return a * 0.5 + b;
        }
        try
        {
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
                    if ((a & 7) == 1)
                    {
                        a += c.Null[1];
                    }
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move();
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 1) == 0)
                {
                    H.ThrowThrough(a);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    a = H.CatchInside(a + 59);
                    H.Move();
                    H.Move();
                    if ((a & 3) != 0)
                    {
                        a += int.Parse("x");
                    }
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
            }
            H.ThrowThrough(a);
        }
        catch (E1 e2)
        {
            a += e2.V;
            for (int i3 = 0; i3 < 3; i3++)
            {
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(v, 2))
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        H.Move();
        return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<byte> A14(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m14"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            H.Move(); H.Moved(ref st);
            a += int.Parse("x");
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, H.Show(await Slot.T[1].Go(c, s.Length + a))); st = 1;
            a ^= H.Code(e2);
        }
        c.O = s + "54"; s = c.O + "o";
        s = H.Mix(s, a + "26");
        await Task.Yield(); st = 1;
        try
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            if ((a & 3) != 1)
            {
                a /= a - a;
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            {
                var c2 = new Ctx { X = c.X }; var t = Slot.T[7].Go(c2, s.Length + a); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
            c.O = s + "51"; s = c.O + "o";
            try
            {
                c.X += a + 41;
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 7) == 0)
                {
                    throw new E1(b);
                }
            }
            a ^= H.Code(e2);
        }
        finally
        {
            await Task.Yield(); st = 1;
            c.X += a + 37;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static byte S14(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m14";
        try
        {
            H.Move();
            a += int.Parse("x");
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            s = H.Mix(s, H.Show(Slot.T[1].GoS(c, s.Length + a)));
            a ^= H.Code(e2);
        }
        c.O = s + "54"; s = c.O + "o";
        s = H.Mix(s, a + "26");
        try
        {
            if ((a & 3) != 1)
            {
                a /= a - a;
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[7].GoS(c2, s.Length + a))); c.X ^= c2.X;
            }
            c.O = s + "51"; s = c.O + "o";
            try
            {
                c.X += a + 41;
            }
            catch (E1 e3)
            {
                a += e3.V;
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 7) == 0)
                {
                    throw new E1(b);
                }
            }
            a ^= H.Code(e2);
        }
        finally
        {
            c.X += a + 37;
        }
        H.Move();
        return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Big> A15(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m15"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        s = H.Mix(s, H.Show(await Slot.T[11].Go(c, c.X + b))); st = 1;
        if ((a & 1) == 0)
        {
            a += c.Arr[(b & 7) + 3];
        }
        H.Move(); H.Moved(ref st);
        await Task.Yield(); st = 1;
        try
        {
            H.Move(); H.Moved(ref st);
            if ((a & 3) != 2)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        finally
        {
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S15(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m15";
        s = H.Mix(s, H.Show(Slot.T[11].GoS(c, c.X + b)));
        if ((a & 1) == 0)
        {
            a += c.Arr[(b & 7) + 3];
        }
        H.Move();
        try
        {
            H.Move();
            if ((a & 3) != 2)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        finally
        {
            H.Move();
            H.Move();
        }
        H.Move();
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<long> A16(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m16"; int st = 0;
        s = H.Mix(s, H.Show(await Slot.T[11].Go(c, a * 31 + 7).ConfigureAwait(false))); st = 1;
        await Task.Yield(); st = 1;
        c.O = s + "51"; s = c.O + "o";
        await Task.Yield(); st = 1;
        if ((a & 3) == 1)
        {
            throw new E1(b);
        }
        try
        {
            H.Move(); H.Moved(ref st);
            b ^= a + 84;
            H.ThrowDeep(b, 3);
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
            a ^= H.Code(e2);
        }
        finally
        {
            await Task.Yield(); st = 1;
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 97;
                }
                c.O = s + "39"; s = c.O + "o";
                if ((a & 3) != 0)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            finally
            {
                for (int i2 = 0; i2 < 3; i2++)
                {
                    s = H.Mix(s, a + "39");
                    b ^= a + 30;
                }
                for (int i3 = 0; i3 < 3; i3++)
                {
                    H.Move(); H.Moved(ref st);
                }
            }
            H.Move(); H.Moved(ref st);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long S16(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m16";
        s = H.Mix(s, H.Show(Slot.T[11].GoS(c, a * 31 + 7)));
        c.O = s + "51"; s = c.O + "o";
        if ((a & 3) == 1)
        {
            throw new E1(b);
        }
        try
        {
            H.Move();
            b ^= a + 84;
            H.ThrowDeep(b, 3);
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
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                    a = a * 31 + 97;
                }
                c.O = s + "39"; s = c.O + "o";
                if ((a & 3) != 0)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            finally
            {
                for (int i2 = 0; i2 < 3; i2++)
                {
                    s = H.Mix(s, a + "39");
                    b ^= a + 30;
                }
                for (int i3 = 0; i3 < 3; i3++)
                {
                    H.Move();
                }
            }
            H.Move();
        }
        H.Move();
        return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Guid> A17(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m17"; int st = 0;
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        if ((b & 7) == 0)
        {
            H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
        }
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[3].Go(c2, c.X + b); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        H.Move(); H.Moved(ref st);
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                H.Move(); H.Moved(ref st);
                try
                {
                    c.O = s + "95"; s = c.O + "o";
                    s = H.Mix(s, a + "66");
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 7) == 3)
                    {
                        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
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
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            a = H.CatchInside(a + 78);
            a ^= H.Code(e2);
        }
        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Guid S17(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m17";
        H.Move();
        if ((b & 7) == 0)
        {
            return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
        }
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[3].GoS(c2, c.X + b))); c.X ^= c2.X;
        }
        H.Move();
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                H.Move();
                try
                {
                    c.O = s + "95"; s = c.O + "o";
                    s = H.Mix(s, a + "66");
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((b & 7) == 3)
                    {
                        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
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
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a = H.CatchInside(a + 78);
            a ^= H.Code(e2);
        }
        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<bool> A18(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m18"; int st = 0;
        await H.Inline(); st = 1;
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[9].Go(c2, c.X + b); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        if ((a & 7) == 1)
        {
            H.ThrowDeep(b, 3);
        }
        try
        {
            try
            {
                await Task.Yield(); st = 1;
                a /= a - a;
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            a = a * 31 + 78;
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
            await Task.Yield(); st = 1;
            if ((a & 1) == 0)
            {
                a /= a - a;
            }
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Hit(st); return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool S18(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m18";
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[9].GoS(c2, c.X + b))); c.X ^= c2.X;
        }
        if ((a & 7) == 1)
        {
            H.ThrowDeep(b, 3);
        }
        try
        {
            try
            {
                a /= a - a;
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
            a = a * 31 + 78;
        }
        catch (E1 e2)
        {
            a += e2.V;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((a & 1) == 0)
            {
                a /= a - a;
            }
            H.Move();
            a ^= H.Code(e2);
        }
        return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A19<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m19"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    if ((a & 1) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    if ((a & 1) == 1)
                    {
                        s = (string)(object)c;
                    }
                    if ((a & 7) == 0)
                    {
                        s = (string)(object)c;
                    }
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
                a ^= H.Code(e3);
            }
            try
            {
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 3) != 2)
                {
                    a += c.Null[1];
                }
            }
            finally
            {
                c.X += a + 83;
            }
            H.Throw(a);
        }
        finally
        {
            c.O = s + "78"; s = c.O + "o";
        }
        try
        {
            if ((b & 7) == 1)
            {
                H.Hit(st); return x;
            }
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    s = (string)(object)c;
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                H.ThrowThrough(a);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    s = H.Mix(s, a + "35");
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, H.Show(await Slot.T[7].Go(c, a * 31 + 7))); st = 1;
                    a ^= H.Code(e4);
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i3 = 0; i3 < 2; i3++)
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
            }
            await Task.Yield(); st = 1;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, H.Show(await Slot.T[4].Go(c, a))); st = 1;
            if ((b & 7) == 1)
            {
                H.Hit(st); return x;
            }
            s = H.Mix(s, a + "98");
            a ^= H.Code(e2);
        }
        finally
        {
            await Task.Yield(); st = 1;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S19<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m19";
        H.Move();
        try
        {
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    if ((a & 1) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    if ((a & 1) == 1)
                    {
                        s = (string)(object)c;
                    }
                    if ((a & 7) == 0)
                    {
                        s = (string)(object)c;
                    }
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
            try
            {
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move();
                    H.Move();
                }
                if ((a & 3) != 2)
                {
                    a += c.Null[1];
                }
            }
            finally
            {
                c.X += a + 83;
            }
            H.Throw(a);
        }
        finally
        {
            c.O = s + "78"; s = c.O + "o";
        }
        try
        {
            if ((b & 7) == 1)
            {
                return x;
            }
            try
            {
                try
                {
                    H.Move();
                    H.Move();
                    s = (string)(object)c;
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                H.ThrowThrough(a);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    s = H.Mix(s, a + "35");
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    s = H.Mix(s, H.Show(Slot.T[7].GoS(c, a * 31 + 7)));
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                for (int i3 = 0; i3 < 2; i3++)
                {
                    H.Move();
                }
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            s = H.Mix(s, H.Show(Slot.T[4].GoS(c, a)));
            if ((b & 7) == 1)
            {
                return x;
            }
            s = H.Mix(s, a + "98");
            a ^= H.Code(e2);
        }
        finally
        {
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<byte> A20(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m20"; int st = 0;
        H.Move(); H.Moved(ref st);
        a += c.Arr.Length * 67;
        for (int i1 = 0; i1 < 2; i1++)
        {
            s = H.Mix(s, a + "71");
        }
        try
        {
            c.O = s + "80"; s = c.O + "o";
            a = H.CatchInside(a + 38);
            H.ThrowThrough(a);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            s = H.Mix(s, H.Show(await Slot.T[1].Go(c, a * 31 + 7).ConfigureAwait(false))); st = 1;
            a = H.CatchInside(a + 30);
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((b & 7) == 7)
            {
                H.Hit(st); return (byte)a;
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static byte S20(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m20";
        H.Move();
        a += c.Arr.Length * 67;
        for (int i1 = 0; i1 < 2; i1++)
        {
            s = H.Mix(s, a + "71");
        }
        try
        {
            c.O = s + "80"; s = c.O + "o";
            a = H.CatchInside(a + 38);
            H.ThrowThrough(a);
        }
        catch (E1 e2)
        {
            a += e2.V;
            s = H.Mix(s, H.Show(Slot.T[1].GoS(c, a * 31 + 7)));
            a = H.CatchInside(a + 30);
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            if ((b & 7) == 7)
            {
                return (byte)a;
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Bytes> A21(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m21"; int st = 0;
        await Task.Yield(); st = 1;
        c.X += a + 52;
        c.O = s + "59"; s = c.O + "o";
        try
        {
            s = H.Mix(s, H.Show(await Slot.T[5].Go(c, c.X + b))); st = 1;
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            throw new E1(b);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            c.X += a + 6;
            if ((b & 7) == 0)
            {
                H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
            }
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                s = H.Mix(s, a + "30");
                for (int i1 = 0; i1 < 3; i1++)
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                }
                s = H.Mix(s, H.Show(await Slot.T[2].Go(c, c.X + b))); st = 1;
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await H.Inline(); st = 1;
                try
                {
                    await H.Inline(); st = 1;
                    if ((a & 3) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    if ((a & 7) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a += c.Null[1];
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                b ^= a + 94;
            }
            H.Move(); H.Moved(ref st);
            if ((a & 3) == 0)
            {
                s = (string)(object)c;
            }
        }
        H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Bytes S21(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m21";
        c.X += a + 52;
        c.O = s + "59"; s = c.O + "o";
        try
        {
            s = H.Mix(s, H.Show(Slot.T[5].GoS(c, c.X + b)));
            throw new E1(b);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            c.X += a + 6;
            if ((b & 7) == 0)
            {
                return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
            }
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                s = H.Mix(s, a + "30");
                for (int i1 = 0; i1 < 3; i1++)
                {
                }
                s = H.Mix(s, H.Show(Slot.T[2].GoS(c, c.X + b)));
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    if ((a & 3) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    if ((a & 7) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a += c.Null[1];
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                b ^= a + 94;
            }
            H.Move();
            if ((a & 3) == 0)
            {
                s = (string)(object)c;
            }
        }
        return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int> A22(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m22"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        s = H.Mix(s, H.Show(await Slot.T[6].Go(c, (a & 255) + v))); st = 1;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            await H.Inline(); st = 1;
            H.Move(); H.Moved(ref st);
            if ((a & 3) != 0)
            {
                a += int.Parse("x");
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            b ^= a + 77;
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    throw new E2(a + 1);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                {
                    var c2 = new Ctx { X = c.X }; var t = Slot.T[6].Go(c2, b); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                throw new E2(a + 1);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    a = H.CatchInside(a + 61);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 7) == 0)
                    {
                        a /= a - a;
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    a = H.CatchInside(a + 47);
                    a /= a - a;
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    a += c.Arr.Length * 76;
                    H.Move(); H.Moved(ref st);
                }
                for (int i1 = 0; i1 < 3; i1++)
                {
                    a += c.Arr.Length * 9;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                c.O = s + "0"; s = c.O + "o";
                a = H.CatchInside(a + 26);
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S22(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m22";
        s = H.Mix(s, H.Show(Slot.T[6].GoS(c, (a & 255) + v)));
        try
        {
            H.Move();
            if ((a & 3) != 0)
            {
                a += int.Parse("x");
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            b ^= a + 77;
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                try
                {
                    H.Move();
                    if ((a & 7) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    throw new E2(a + 1);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[6].GoS(c2, b))); c.X ^= c2.X;
                }
                throw new E2(a + 1);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    a = H.CatchInside(a + 61);
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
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
                    if ((a & 7) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                try
                {
                    H.Move();
                    a = H.CatchInside(a + 47);
                    a /= a - a;
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    a += c.Arr.Length * 76;
                    H.Move();
                }
                for (int i1 = 0; i1 < 3; i1++)
                {
                    a += c.Arr.Length * 9;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
                c.O = s + "0"; s = c.O + "o";
                a = H.CatchInside(a + 26);
            }
        }
        H.Move();
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<byte> A23(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m23"; int st = 0;
        s = H.Mix(s, H.Show(await Slot.T[6].Go(c, c.X + b))); st = 1;
        b ^= a + 70;
        try
        {
            if ((a & 7) == 1)
            {
                H.Throw(a);
            }
            if ((a & 7) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            s = (string)(object)c;
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            await H.Inline(); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            a = H.CatchInside(a + 94);
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        finally
        {
            s = H.Mix(s, H.Show(await Slot.T[2].Go(c, (a & 255) + v))); st = 1;
            for (int i1 = 0; i1 < 3; i1++)
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            }
            a = a * 31 + 87;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static byte S23(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m23";
        s = H.Mix(s, H.Show(Slot.T[6].GoS(c, c.X + b)));
        b ^= a + 70;
        try
        {
            if ((a & 7) == 1)
            {
                H.Throw(a);
            }
            if ((a & 7) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            s = (string)(object)c;
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            H.Move();
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a = H.CatchInside(a + 94);
            H.Move();
            H.Move();
            a ^= H.Code(e2);
        }
        finally
        {
            s = H.Mix(s, H.Show(Slot.T[2].GoS(c, (a & 255) + v)));
            for (int i1 = 0; i1 < 3; i1++)
            {
            }
            a = a * 31 + 87;
        }
        H.Move();
        return (byte)a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Guid> A32(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m32"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        a = a * 31 + 7;
        H.Move(); H.Moved(ref st);
        try
        {
            if ((a & 3) == 0)
            {
                H.ThrowThrough(a);
            }
            try
            {
                try
                {
                    if ((a & 1) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    H.ThrowThrough(a);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    {
                        var c2 = new Ctx { X = c.X }; var t = Q.A20(c2, a ^ b).AsTask(); H.Move(); H.Moved(ref st);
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
                b ^= a + 84;
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 0)
                    {
                        a += c.Null[1];
                    }
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                }
                s = (string)(object)c;
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                {
                    var c2 = new Ctx { X = c.X }; var t = Slot.T[0].Go(c2, a); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                c.O = s + "16"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                if ((a & 7) == 1)
                {
                    s = (string)(object)c;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    H.Throw(a);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
            }
        }
        finally
        {
            b ^= a + 3;
        }
        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Guid S32(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m32";
        a = a * 31 + 7;
        H.Move();
        try
        {
            if ((a & 3) == 0)
            {
                H.ThrowThrough(a);
            }
            try
            {
                try
                {
                    if ((a & 1) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    H.ThrowThrough(a);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Q.S20(c2, a ^ b))); c.X ^= c2.X;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    H.Move();
                }
                b ^= a + 84;
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                    if ((a & 1) == 0)
                    {
                        a += c.Null[1];
                    }
                }
                s = (string)(object)c;
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[0].GoS(c2, a))); c.X ^= c2.X;
                }
                c.O = s + "16"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                if ((a & 7) == 1)
                {
                    s = (string)(object)c;
                }
                a ^= H.Code(e3);
            }
            finally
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
                    a ^= H.Code(e4);
                }
                H.Move();
            }
        }
        finally
        {
            b ^= a + 3;
        }
        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<bool> A33(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m33"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            a = a * 31 + 22;
            b ^= a + 99;
            try
            {
                s = H.Mix(s, a + "55");
                H.Move(); H.Moved(ref st);
                a = H.CatchInside(a + 14);
                throw new E1(b);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                for (int i1 = 0; i1 < 2; i1++)
                {
                    a += c.Arr.Length * 68;
                }
                a ^= H.Code(e3);
            }
            if ((a & 3) != 0)
            {
                throw new E1(b);
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            c.O = s + "76"; s = c.O + "o";
            if ((a & 3) == 0)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        if ((a & 1) == 0)
        {
            H.Throw(a);
        }
        if ((a & 1) == 1)
        {
            a += c.Null[1];
        }
        s = H.Mix(s, H.Show(await Q.A17(c, a))); st = 1;
        try
        {
            a += c.Arr.Length * 0;
            await Task.Yield(); st = 1;
            if ((a & 3) == 0)
            {
                a /= a - a;
            }
            a += c.Null[1];
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            for (int i2 = 0; i2 < 2; i2++)
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                s = H.Mix(s, a + "67");
                if ((a & 3) == 0)
                {
                    a /= a - a;
                }
            }
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            if ((b & 7) == 2)
            {
                H.Hit(st); return (a & 1) == 0;
            }
            a ^= H.Code(e2);
        }
        H.Hit(st); return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool S33(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m33";
        try
        {
            a = a * 31 + 22;
            b ^= a + 99;
            try
            {
                s = H.Mix(s, a + "55");
                H.Move();
                a = H.CatchInside(a + 14);
                throw new E1(b);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                for (int i1 = 0; i1 < 2; i1++)
                {
                    a += c.Arr.Length * 68;
                }
                a ^= H.Code(e3);
            }
            if ((a & 3) != 0)
            {
                throw new E1(b);
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            c.O = s + "76"; s = c.O + "o";
            if ((a & 3) == 0)
            {
                a += c.Null[1];
            }
            a ^= H.Code(e2);
        }
        if ((a & 1) == 0)
        {
            H.Throw(a);
        }
        if ((a & 1) == 1)
        {
            a += c.Null[1];
        }
        s = H.Mix(s, H.Show(Q.S17(c, a)));
        try
        {
            a += c.Arr.Length * 0;
            if ((a & 3) == 0)
            {
                a /= a - a;
            }
            a += c.Null[1];
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            for (int i2 = 0; i2 < 2; i2++)
            {
                s = H.Mix(s, a + "67");
                if ((a & 3) == 0)
                {
                    a /= a - a;
                }
            }
            if ((b & 7) == 2)
            {
                return (a & 1) == 0;
            }
            a ^= H.Code(e2);
        }
        return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int[]> A34(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m34"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        if ((b & 7) == 7)
        {
            H.Hit(st); return new[] { a, b, s.Length };
        }
        a = H.CatchInside(a + 54);
        for (int i1 = 0; i1 < 2; i1++)
        {
            try
            {
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    if ((a & 3) != 0)
                    {
                        a += int.Parse("x");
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
                finally
                {
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 13;
                    if ((a & 7) == 1)
                    {
                        H.Throw(a);
                    }
                }
                H.Move(); H.Moved(ref st);
                throw new E2(a + 1);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    if ((a & 7) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    a += c.Arr.Length * 82;
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    c.O = null; s = c.O.ToString();
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 7) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                finally
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            finally
            {
                a = H.CatchInside(a + 22);
            }
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    a = H.CatchInside(a + 9);
                    a += int.Parse("x");
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 40;
                    a ^= H.Code(e4);
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                try
                {
                    await Task.Yield(); st = 1;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    H.ThrowDeep(b, 3);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    if ((b & 7) == 3)
                    {
                        H.Hit(st); return new[] { a, b, s.Length };
                    }
                    if ((b & 7) == 0)
                    {
                        H.Hit(st); return new[] { a, b, s.Length };
                    }
                    if ((a & 3) != 0)
                    {
                        H.ThrowThrough(a);
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, a + "80");
                    a ^= H.Code(e4);
                }
                c.X += a + 98;
                a = a * 31 + 66;
                a ^= H.Code(e3);
            }
        }
        try
        {
            await Task.Yield(); st = 1;
            a = H.CatchInside(a + 20);
        }
        finally
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    if ((a & 3) != 3)
                    {
                        a += int.Parse("x");
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                await Task.Yield(); st = 1;
            }
            for (int i3 = 0; i3 < 2; i3++)
            {
                if ((a & 3) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
            }
        }
        s = H.Mix(s, H.Show(await Q.A20(c, b))); st = 1;
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int[] S34(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m34";
        if ((b & 7) == 7)
        {
            return new[] { a, b, s.Length };
        }
        a = H.CatchInside(a + 54);
        for (int i1 = 0; i1 < 2; i1++)
        {
            try
            {
                try
                {
                    if ((a & 3) != 0)
                    {
                        a += int.Parse("x");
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
                    H.Move();
                    a = a * 31 + 13;
                    if ((a & 7) == 1)
                    {
                        H.Throw(a);
                    }
                }
                H.Move();
                throw new E2(a + 1);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    if ((a & 7) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    H.Move();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
                finally
                {
                    a += c.Arr.Length * 82;
                    H.Move();
                }
                try
                {
                    H.Move();
                    c.O = null; s = c.O.ToString();
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    if ((a & 7) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move();
                    H.Move();
                    H.Move();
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
                a = H.CatchInside(a + 22);
            }
            try
            {
                try
                {
                    H.Move();
                    a = H.CatchInside(a + 9);
                    a += int.Parse("x");
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    a += c.Arr.Length * 40;
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move();
                    H.ThrowDeep(b, 3);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                try
                {
                    if ((b & 7) == 3)
                    {
                        return new[] { a, b, s.Length };
                    }
                    if ((b & 7) == 0)
                    {
                        return new[] { a, b, s.Length };
                    }
                    if ((a & 3) != 0)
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
                    s = H.Mix(s, a + "80");
                    a ^= H.Code(e4);
                }
                c.X += a + 98;
                a = a * 31 + 66;
                a ^= H.Code(e3);
            }
        }
        try
        {
            a = H.CatchInside(a + 20);
        }
        finally
        {
            for (int i2 = 0; i2 < 2; i2++)
            {
                try
                {
                    if ((a & 3) != 3)
                    {
                        a += int.Parse("x");
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            for (int i3 = 0; i3 < 2; i3++)
            {
                if ((a & 3) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                H.Move();
                H.Move();
            }
        }
        s = H.Mix(s, H.Show(Q.S20(c, b)));
        H.Move();
        return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<object>> A35(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m35"; int st = 0;
        for (int i1 = 0; i1 < 2; i1++)
        {
            c.X += a + 44;
            H.Move(); H.Moved(ref st);
            try
            {
                H.Move(); H.Moved(ref st);
                a += c.Arr.Length * 43;
                if ((a & 3) != 0)
                {
                    throw new E1(b);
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
                H.Move(); H.Moved(ref st);
                if ((a & 7) == 1)
                {
                    H.Throw(a);
                }
                a ^= H.Code(e3);
            }
        }
        s = H.Mix(s, H.Show(await Q.A20(c, c.X + b))); st = 1;
        s = H.Mix(s, H.Show(await Slot.T[4].Go(c, a * 31 + 7).ConfigureAwait(false))); st = 1;
        try
        {
            if ((a & 1) == 1)
            {
                a += c.Null[1];
            }
            try
            {
                try
                {
                    if ((a & 1) == 0)
                    {
                        throw new E1(b);
                    }
                    if ((a & 7) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 3) == 1)
                    {
                        a += c.Null[1];
                    }
                    throw new E2(a + 1);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                if ((a & 3) != 2)
                {
                    H.ThrowThrough(a);
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                if ((a & 7) == 1)
                {
                    a += c.Null[1];
                }
                try
                {
                    await Task.Yield(); st = 1;
                    a += c.Arr.Length * 91;
                    if ((a & 3) != 3)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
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
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                if ((a & 3) == 1)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            finally
            {
                a = H.CatchInside(a + 92);
                if ((a & 3) == 0)
                {
                    a += int.Parse("x");
                }
                await Task.Yield(); st = 1;
            }
            H.Move(); H.Moved(ref st);
            throw new E2(a + 1);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            b ^= a + 90;
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<object> S35(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m35";
        for (int i1 = 0; i1 < 2; i1++)
        {
            c.X += a + 44;
            H.Move();
            try
            {
                H.Move();
                a += c.Arr.Length * 43;
                if ((a & 3) != 0)
                {
                    throw new E1(b);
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
                if ((a & 7) == 1)
                {
                    H.Throw(a);
                }
                a ^= H.Code(e3);
            }
        }
        s = H.Mix(s, H.Show(Q.S20(c, c.X + b)));
        s = H.Mix(s, H.Show(Slot.T[4].GoS(c, a * 31 + 7)));
        try
        {
            if ((a & 1) == 1)
            {
                a += c.Null[1];
            }
            try
            {
                try
                {
                    if ((a & 1) == 0)
                    {
                        throw new E1(b);
                    }
                    if ((a & 7) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 3) == 1)
                    {
                        a += c.Null[1];
                    }
                    throw new E2(a + 1);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                H.Move();
                if ((a & 3) != 2)
                {
                    H.ThrowThrough(a);
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                H.Move();
                if ((a & 7) == 1)
                {
                    a += c.Null[1];
                }
                try
                {
                    a += c.Arr.Length * 91;
                    if ((a & 3) != 3)
                    {
                        s = (string)(object)c;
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
                    H.Move();
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                H.Move();
                if ((a & 3) == 1)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            finally
            {
                a = H.CatchInside(a + 92);
                if ((a & 3) == 0)
                {
                    a += int.Parse("x");
                }
            }
            H.Move();
            throw new E2(a + 1);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            b ^= a + 90;
            a ^= H.Code(e2);
        }
        H.Move();
        return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<string> A36(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m36"; int st = 0;
        await H.Inline(); st = 1;
        try
        {
            if ((a & 7) == 0)
            {
                a += int.Parse("x");
            }
            s = H.Mix(s, H.Show(await Q.A18(c, c.X + b).ConfigureAwait(false))); st = 1;
            try
            {
                try
                {
                    a = a * 31 + 39;
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 7;
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        a /= a - a;
                    }
                    await H.Inline(); st = 1;
                    {
                        var c2 = new Ctx { X = c.X }; var t = Slot.T[7].Go(c2, a ^ b); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    a ^= H.Code(e4);
                }
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                c.X += a + 95;
                for (int i1 = 0; i1 < 3; i1++)
                {
                    if ((a & 1) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 3)
                    {
                        a /= a - a;
                    }
                }
                finally
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                }
                a ^= H.Code(e3);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            a = a * 31 + 76;
            a ^= H.Code(e2);
        }
        if ((a & 3) == 0)
        {
            throw new E2(a + 1);
        }
        H.Move(); H.Moved(ref st);
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            if ((a & 7) == 0)
            {
                a += c.Null[1];
            }
            if ((a & 3) != 3)
            {
                throw new E2(a + 1);
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            if ((b & 3) == 3)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                if ((a & 3) == 0)
                {
                    a /= a - a;
                }
                await Task.Yield(); st = 1;
                c.O = null; s = c.O.ToString();
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 7) == 1)
                {
                    a /= a - a;
                }
                a ^= H.Code(e3);
            }
            c.X += a + 2;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string S36(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m36";
        try
        {
            if ((a & 7) == 0)
            {
                a += int.Parse("x");
            }
            s = H.Mix(s, H.Show(Q.S18(c, c.X + b)));
            try
            {
                try
                {
                    a = a * 31 + 39;
                    H.Move();
                    a = a * 31 + 7;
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
                    if ((a & 1) == 1)
                    {
                        a /= a - a;
                    }
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[7].GoS(c2, a ^ b))); c.X ^= c2.X;
                    }
                    a ^= H.Code(e4);
                }
                a += c.Null[1];
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                c.X += a + 95;
                for (int i1 = 0; i1 < 3; i1++)
                {
                    if ((a & 1) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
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
                    H.Move();
                }
                a ^= H.Code(e3);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            a = a * 31 + 76;
            a ^= H.Code(e2);
        }
        if ((a & 3) == 0)
        {
            throw new E2(a + 1);
        }
        H.Move();
        try
        {
            if ((a & 7) == 0)
            {
                a += c.Null[1];
            }
            if ((a & 3) != 3)
            {
                throw new E2(a + 1);
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            if ((b & 3) == 3)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                if ((a & 3) == 0)
                {
                    a /= a - a;
                }
                c.O = null; s = c.O.ToString();
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 7) == 1)
                {
                    a /= a - a;
                }
                a ^= H.Code(e3);
            }
            c.X += a + 2;
        }
        H.Move();
        return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int> A37(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m37"; int st = 0;
        await H.Inline(); st = 1;
        H.Move(); H.Moved(ref st);
        await Task.Yield(); st = 1;
        try
        {
            try
            {
                try
                {
                    s = H.Mix(s, a + "59");
                    a = H.CatchInside(a + 83);
                    H.Move(); H.Moved(ref st);
                    H.ThrowThrough(a);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 49;
                    c.X += a + 64;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, H.Show(await Q.A22(c, s.Length + a))); st = 1;
                    s = H.Mix(s, H.Show(await Slot.T[3].Go(c, b + 3))); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                }
                H.Move(); H.Moved(ref st);
                a += c.Arr.Length * 69;
                if ((a & 3) != 3)
                {
                    H.ThrowThrough(a);
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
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
                    c.O = s + "14"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(v, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                a += c.Arr.Length * 54;
            }
            if ((a & 1) == 1)
            {
                a /= a - a;
            }
            c.O = null; s = c.O.ToString();
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, a + "65");
            try
            {
                await Task.Yield(); st = 1;
                try
                {
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 0)
                    {
                        H.ThrowThrough(a);
                    }
                }
                finally
                {
                    c.X += a + 6;
                    a = a * 31 + 90;
                    await Task.Yield(); st = 1;
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 1)
                {
                    a += c.Null[1];
                }
                c.O = s + "10"; s = c.O + "o";
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            if ((b & 7) == 4)
            {
                H.Hit(st); return a ^ b;
            }
            b ^= a + 17;
            try
            {
                await H.Inline(); st = 1;
                if ((a & 3) != 0)
                {
                    a += c.Null[1];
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
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            }
            if ((a & 3) != 2)
            {
                s = (string)(object)c;
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            if ((b & 3) == 0)
            {
                throw;
            }
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 3) != 0)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    H.Throw(a);
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    c.O = s + "49"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, a + "26");
                    a = a * 31 + 21;
                    if ((a & 3) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                H.Move(); H.Moved(ref st);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            b ^= a + 49;
            H.Move(); H.Moved(ref st);
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S37(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m37";
        H.Move();
        try
        {
            try
            {
                try
                {
                    s = H.Mix(s, a + "59");
                    a = H.CatchInside(a + 83);
                    H.Move();
                    H.ThrowThrough(a);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    a = a * 31 + 49;
                    c.X += a + 64;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    s = H.Mix(s, H.Show(Q.S22(c, s.Length + a)));
                    s = H.Mix(s, H.Show(Slot.T[3].GoS(c, b + 3)));
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                H.Move();
                a += c.Arr.Length * 69;
                if ((a & 3) != 3)
                {
                    H.ThrowThrough(a);
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                H.Move();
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
                    c.O = s + "14"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(v, 3))
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                a += c.Arr.Length * 54;
            }
            if ((a & 1) == 1)
            {
                a /= a - a;
            }
            c.O = null; s = c.O.ToString();
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            s = H.Mix(s, a + "65");
            try
            {
                try
                {
                    H.Move();
                    H.Move();
                    if ((a & 3) != 0)
                    {
                        H.ThrowThrough(a);
                    }
                }
                finally
                {
                    c.X += a + 6;
                    a = a * 31 + 90;
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 1) == 1)
                {
                    a += c.Null[1];
                }
                c.O = s + "10"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            if ((b & 7) == 4)
            {
                return a ^ b;
            }
            b ^= a + 17;
            try
            {
                if ((a & 3) != 0)
                {
                    a += c.Null[1];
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
            }
            if ((a & 3) != 2)
            {
                s = (string)(object)c;
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((b & 3) == 0)
            {
                throw;
            }
            try
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    H.Move();
                }
                if ((a & 3) != 0)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    H.Throw(a);
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    c.O = s + "49"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    s = H.Mix(s, a + "26");
                    a = a * 31 + 21;
                    if ((a & 3) == 1)
                    {
                        throw new E2(a + 1);
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                H.Move();
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            b ^= a + 49;
            H.Move();
            a ^= H.Code(e2);
        }
        H.Move();
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Bytes> A38(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m38"; int st = 0;
        s = H.Mix(s, H.Show(await Q.A16(c, b + 3))); st = 1;
        if ((a & 3) == 0)
        {
            H.ThrowThrough(a);
        }
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[29].Go(c2, a * 31 + 7); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                await Task.Yield(); st = 1;
                await H.Inline(); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((b & 7) == 2)
                    {
                        H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 3) == 0)
                    {
                        H.ThrowDeep(b, 3);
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
            }
            if ((a & 1) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            c.O = null; s = c.O.ToString();
        }
        finally
        {
            H.Move(); H.Moved(ref st);
            s = H.Mix(s, a + "83");
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Bytes S38(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m38";
        s = H.Mix(s, H.Show(Q.S16(c, b + 3)));
        if ((a & 3) == 0)
        {
            H.ThrowThrough(a);
        }
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[29].GoS(c2, a * 31 + 7))); c.X ^= c2.X;
        }
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                try
                {
                    H.Move();
                    if ((b & 7) == 2)
                    {
                        return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    if ((a & 3) == 0)
                    {
                        H.ThrowDeep(b, 3);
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
            }
            if ((a & 1) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            c.O = null; s = c.O.ToString();
        }
        finally
        {
            H.Move();
            s = H.Mix(s, a + "83");
        }
        H.Move();
        return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<bool> A39(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m39"; int st = 0;
        await Task.Yield(); st = 1;
        b ^= a + 96;
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[31].Go(c2, a ^ b); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        s = H.Mix(s, a + "69");
        await H.Inline(); st = 1;
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                    if ((a & 1) == 0)
                    {
                        H.Throw(a);
                    }
                    await H.Inline(); st = 1;
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 3) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 3) == 0)
                    {
                        s = (string)(object)c;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 0)
                    {
                        a += int.Parse("x");
                    }
                    a ^= H.Code(e4);
                }
                if ((a & 7) == 0)
                {
                    throw new E2(a + 1);
                }
                c.X += a + 98;
            }
            H.Move(); H.Moved(ref st);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await Slot.T[3].Go(c, s.Length + a))); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                H.Move(); H.Moved(ref st);
                await H.Inline(); st = 1;
                a += c.Null[1];
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                a += c.Arr.Length * 79;
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool S39(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m39";
        b ^= a + 96;
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[31].GoS(c2, a ^ b))); c.X ^= c2.X;
        }
        s = H.Mix(s, a + "69");
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                    if ((a & 1) == 0)
                    {
                        H.Throw(a);
                    }
                    a += c.Arr[(b & 7) + 3];
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    if ((a & 3) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 3) == 0)
                    {
                        s = (string)(object)c;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    if ((a & 1) == 0)
                    {
                        a += int.Parse("x");
                    }
                    a ^= H.Code(e4);
                }
                if ((a & 7) == 0)
                {
                    throw new E2(a + 1);
                }
                c.X += a + 98;
            }
            H.Move();
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            s = H.Mix(s, H.Show(Slot.T[3].GoS(c, s.Length + a)));
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                H.Move();
                a += c.Null[1];
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                a += c.Arr.Length * 79;
                a ^= H.Code(e3);
            }
        }
        H.Move();
        return (a & 1) == 0;
    }
}
