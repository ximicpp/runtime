using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading; using System.Threading.Tasks;
public static class Q
{
    [MethodImpl(MethodImplOptions.NoInlining)] public static void QStart() { }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A12<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m12"; int st = 0;
        await Task.Yield(); st = 1;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        a = a * 31 + 64;
        try
        {
            H.Move(); H.Moved(ref st);
            for (int i1 = 0; i1 < 3; i1++)
            {
                H.Move(); H.Moved(ref st);
                if ((b & 7) == 6)
                {
                    H.Hit(st); return x;
                }
            }
            b ^= a + 76;
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            s = H.Mix(s, H.Show(await Slot.T[10].Go(c, c.X + b))); st = 1;
            if ((b & 7) == 6)
            {
                H.Hit(st); return x;
            }
            s = H.Mix(s, H.Show(await Slot.T[1].Go(c, (a & 255) + v))); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 3) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            a ^= H.Code(e2);
        }
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S12<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m12";
        a = a * 31 + 64;
        try
        {
            H.Move();
            for (int i1 = 0; i1 < 3; i1++)
            {
                H.Move();
                if ((b & 7) == 6)
                {
                    return x;
                }
            }
            b ^= a + 76;
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            a += e2.V;
            s = H.Mix(s, H.Show(Slot.T[10].GoS(c, c.X + b)));
            if ((b & 7) == 6)
            {
                return x;
            }
            s = H.Mix(s, H.Show(Slot.T[1].GoS(c, (a & 255) + v)));
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            a += H.Code(e2);
            if ((a & 3) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            a ^= H.Code(e2);
        }
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<string> A13(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m13"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        s = H.Mix(s, H.Show(await Slot.T[4].Go(c, s.Length + a).ConfigureAwait(false))); st = 1;
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                try
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 4))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    if ((b & 3) == 1)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                if ((a & 1) == 0)
                {
                    H.ThrowThrough(a);
                }
            }
            if ((a & 3) != 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            c.X += a + 88;
            a ^= H.Code(e2);
        }
        finally
        {
            await H.Inline(); st = 1;
            H.Move(); H.Moved(ref st);
            await Task.Yield(); st = 1;
        }
        try
        {
            H.Move(); H.Moved(ref st);
            H.Throw(a);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            {
                var c2 = new Ctx { X = c.X }; var t = Slot.T[2].Go(c2, a * 31 + 7); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string S13(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m13";
        s = H.Mix(s, H.Show(Slot.T[4].GoS(c, s.Length + a)));
        try
        {
            for (int i1 = 0; i1 < 2; i1++)
            {
                try
                {
                    H.Move();
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 4))
                {
                    a += e4.V;
                    H.Move();
                    if ((b & 3) == 1)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                if ((a & 1) == 0)
                {
                    H.ThrowThrough(a);
                }
            }
            if ((a & 3) != 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            c.X += a + 88;
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move();
        }
        try
        {
            H.Move();
            H.Throw(a);
        }
        catch (E1 e2)
        {
            a += e2.V;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[2].GoS(c2, a * 31 + 7))); c.X ^= c2.X;
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int> A14(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m14"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            if ((a & 3) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 4))
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 2)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a += c.Arr.Length * 5;
                    a ^= H.Code(e4);
                }
                s = H.Mix(s, a + "99");
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                b ^= a + 52;
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            if ((b & 3) == 2)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        s = H.Mix(s, H.Show(await Slot.T[2].Go(c, a).ConfigureAwait(false))); st = 1;
        try
        {
            await Task.Yield(); st = 1;
            if ((a & 3) != 2)
            {
                throw new E2(a + 1);
            }
        }
        finally
        {
            H.Move(); H.Moved(ref st);
            await H.Inline(); st = 1;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S14(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m14";
        try
        {
            if ((a & 3) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 4))
        {
            a += H.Code(e2);
            try
            {
                try
                {
                    H.Move();
                    H.Move();
                    if ((a & 3) != 2)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a += c.Arr.Length * 5;
                    a ^= H.Code(e4);
                }
                s = H.Mix(s, a + "99");
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                H.Move();
                b ^= a + 52;
                a ^= H.Code(e3);
            }
            if ((b & 3) == 2)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        s = H.Mix(s, H.Show(Slot.T[2].GoS(c, a)));
        try
        {
            if ((a & 3) != 2)
            {
                throw new E2(a + 1);
            }
        }
        finally
        {
            H.Move();
        }
        H.Move();
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Big> A15(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m15"; int st = 0;
        s = H.Mix(s, H.Show(await Slot.T[4].Go(c, a))); st = 1;
        if ((a & 7) == 0)
        {
            a += int.Parse("x");
        }
        try
        {
            try
            {
                H.Move(); H.Moved(ref st);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                if ((b & 7) == 2)
                {
                    H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                H.Caught(ref st); a += H.Code(e3);
                a = H.CatchInside(a + 17);
                a ^= H.Code(e3);
            }
            s = H.Mix(s, H.Show(await Slot.T[8].Go(c, s.Length + a))); st = 1;
            s = (string)(object)c;
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 4))
        {
            H.Caught(ref st); a += H.Code(e2);
            c.O = s + "29"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S15(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m15";
        s = H.Mix(s, H.Show(Slot.T[4].GoS(c, a)));
        if ((a & 7) == 0)
        {
            a += int.Parse("x");
        }
        try
        {
            try
            {
                H.Move();
            }
            catch (E1 e3)
            {
                a += e3.V;
                H.Move();
                if ((b & 7) == 2)
                {
                    return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 4))
            {
                a += H.Code(e3);
                a = H.CatchInside(a + 17);
                a ^= H.Code(e3);
            }
            s = H.Mix(s, H.Show(Slot.T[8].GoS(c, s.Length + a)));
            s = (string)(object)c;
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 4))
        {
            a += H.Code(e2);
            c.O = s + "29"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        H.Move();
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<T> A16<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m16"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        await Task.Yield(); st = 1;
        await H.Inline(); st = 1;
        s = H.Mix(s, H.Show(await Slot.T[3].Go(c, (a & 255) + v))); st = 1;
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    b ^= a + 58;
                }
                catch (E1 e4) when (H.Filter(e4.V, 4))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.O = s + "62"; s = c.O + "o";
                }
                a = H.CatchInside(a + 85);
                if ((a & 1) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            if ((a & 3) != 2)
            {
                a /= a - a;
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            c.O = s + "82"; s = c.O + "o";
            c.O = s + "2"; s = c.O + "o";
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S16<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m16";
        s = H.Mix(s, H.Show(Slot.T[3].GoS(c, (a & 255) + v)));
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    H.Move();
                    H.Move();
                    b ^= a + 58;
                }
                catch (E1 e4) when (H.Filter(e4.V, 4))
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.O = s + "62"; s = c.O + "o";
                }
                a = H.CatchInside(a + 85);
                if ((a & 1) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            if ((a & 3) != 2)
            {
                a /= a - a;
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            c.O = s + "82"; s = c.O + "o";
            c.O = s + "2"; s = c.O + "o";
            H.Move();
            a ^= H.Code(e2);
        }
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<string> A17(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m17"; int st = 0;
        await H.Inline(); st = 1;
        if ((a & 1) == 1)
        {
            H.ThrowThrough(a);
        }
        try
        {
            await Task.Yield(); st = 1;
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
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
                    c.O = s + "35"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
            }
            a += int.Parse("x");
        }
        catch (E1 e2) when (H.Filter(e2.V, 4))
        {
            H.Caught(ref st); a += e2.V;
            for (int i2 = 0; i2 < 3; i2++)
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                await Task.Yield(); st = 1;
                c.O = s + "34"; s = c.O + "o";
            }
            b ^= a + 2;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                c.X += a + 24;
                if ((a & 3) != 3)
                {
                    H.ThrowThrough(a);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                if ((b & 3) == 1)
                {
                    throw;
                }
                await Task.Yield(); st = 1;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        try
        {
            b ^= a + 53;
            if ((a & 7) == 0)
            {
                throw new E2(a + 1);
            }
            H.Move(); H.Moved(ref st);
            a /= a - a;
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 0)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    if ((b & 7) == 3)
                    {
                        H.Hit(st); return H.Mix(s, a + "," + b);
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    await Task.Yield(); st = 1;
                }
            }
            s = H.Mix(s, H.Show(await Slot.T[4].Go(c, b))); st = 1;
            c.X += a + 23;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            await H.Inline(); st = 1;
            if ((b & 3) == 1)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string S17(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m17";
        if ((a & 1) == 1)
        {
            H.ThrowThrough(a);
        }
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    H.Move();
                    H.Move();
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
                    c.O = s + "35"; s = c.O + "o";
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            a += int.Parse("x");
        }
        catch (E1 e2) when (H.Filter(e2.V, 4))
        {
            a += e2.V;
            for (int i2 = 0; i2 < 3; i2++)
            {
                c.O = s + "34"; s = c.O + "o";
            }
            b ^= a + 2;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 3))
        {
            a += H.Code(e2);
            try
            {
                c.X += a + 24;
                if ((a & 3) != 3)
                {
                    H.ThrowThrough(a);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                if ((b & 3) == 1)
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
            b ^= a + 53;
            if ((a & 7) == 0)
            {
                throw new E2(a + 1);
            }
            H.Move();
            a /= a - a;
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    H.Move();
                    H.Move();
                    if ((a & 3) != 0)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    if ((b & 7) == 3)
                    {
                        return H.Mix(s, a + "," + b);
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
            }
            s = H.Mix(s, H.Show(Slot.T[4].GoS(c, b)));
            c.X += a + 23;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            a += H.Code(e2);
            H.Move();
            if ((b & 3) == 1)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<long> A18(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m18"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        s = H.Mix(s, H.Show(await Slot.T[3].Go(c, s.Length + a))); st = 1;
        a += c.Arr.Length * 45;
        a = H.CatchInside(a + 88);
        try
        {
            a += c.Arr.Length * 36;
            await Task.Yield(); st = 1;
            if ((a & 3) != 3)
            {
                s = (string)(object)c;
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            for (int i1 = 0; i1 < 2; i1++)
            {
                H.Move(); H.Moved(ref st);
                c.X += a + 86;
            }
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            a = H.CatchInside(a + 21);
            s = H.Mix(s, a + "44");
            a ^= H.Code(e2);
        }
        H.Hit(st); return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long S18(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m18";
        s = H.Mix(s, H.Show(Slot.T[3].GoS(c, s.Length + a)));
        a += c.Arr.Length * 45;
        a = H.CatchInside(a + 88);
        try
        {
            a += c.Arr.Length * 36;
            if ((a & 3) != 3)
            {
                s = (string)(object)c;
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            for (int i1 = 0; i1 < 2; i1++)
            {
                H.Move();
                c.X += a + 86;
            }
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a = H.CatchInside(a + 21);
            s = H.Mix(s, a + "44");
            a ^= H.Code(e2);
        }
        return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Bytes> A19(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m19"; int st = 0;
        await H.Inline(); st = 1;
        H.Move(); H.Moved(ref st);
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[6].Go(c2, a * 31 + 7); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        H.Move(); H.Moved(ref st);
        if ((b & 7) == 2)
        {
            H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
        }
        try
        {
            s = H.Mix(s, H.Show(await Slot.T[9].Go(c, s.Length + a).ConfigureAwait(false))); st = 1;
            s = H.Mix(s, a + "84");
            a /= a - a;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Bytes S19(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m19";
        H.Move();
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[6].GoS(c2, a * 31 + 7))); c.X ^= c2.X;
        }
        H.Move();
        if ((b & 7) == 2)
        {
            return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
        }
        try
        {
            s = H.Mix(s, H.Show(Slot.T[9].GoS(c, s.Length + a)));
            s = H.Mix(s, a + "84");
            a /= a - a;
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a ^= H.Code(e2);
        }
        return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A20<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m20"; int st = 0;
        H.Move(); H.Moved(ref st);
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[4].Go(c2, b + 3); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        try
        {
            await Task.Yield(); st = 1;
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    if ((a & 7) == 0)
                    {
                        a += c.Null[1];
                    }
                    if ((b & 7) == 4)
                    {
                        H.Hit(st); return x;
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 4))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
            }
            if ((a & 3) != 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            for (int i2 = 0; i2 < 3; i2++)
            {
                c.O = s + "33"; s = c.O + "o";
                try
                {
                    c.O = s + "72"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                    s = (string)(object)c;
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((b & 7) == 3)
                    {
                        H.Hit(st); return x;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    b ^= a + 95;
                    a ^= H.Code(e4);
                }
                try
                {
                    if ((a & 1) == 0)
                    {
                        s = (string)(object)c;
                    }
                    s = (string)(object)c;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a = H.CatchInside(a + 18);
                    a ^= H.Code(e4);
                }
            }
            a ^= H.Code(e2);
        }
        try
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    a = H.CatchInside(a + 76);
                    if ((a & 3) != 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 3) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 7) == 0)
                    {
                        H.Hit(st); return x;
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a += c.Arr.Length * 19;
                await H.Inline(); st = 1;
            }
            H.Move(); H.Moved(ref st);
            if ((a & 3) != 1)
            {
                H.ThrowDeep(b, 3);
            }
        }
        finally
        {
            if ((a & 1) == 0)
            {
                a += int.Parse("x");
            }
            await H.Inline(); st = 1;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S20<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m20";
        H.Move();
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[4].GoS(c2, b + 3))); c.X ^= c2.X;
        }
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    if ((a & 7) == 0)
                    {
                        a += c.Null[1];
                    }
                    if ((b & 7) == 4)
                    {
                        return x;
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 4))
                {
                    a += e4.V;
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            if ((a & 3) != 1)
            {
                a += c.Arr[(b & 7) + 3];
            }
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            a += H.Code(e2);
            for (int i2 = 0; i2 < 3; i2++)
            {
                c.O = s + "33"; s = c.O + "o";
                try
                {
                    c.O = s + "72"; s = c.O + "o";
                    H.Move();
                    s = (string)(object)c;
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((b & 7) == 3)
                    {
                        return x;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    b ^= a + 95;
                    a ^= H.Code(e4);
                }
                try
                {
                    if ((a & 1) == 0)
                    {
                        s = (string)(object)c;
                    }
                    s = (string)(object)c;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a = H.CatchInside(a + 18);
                    a ^= H.Code(e4);
                }
            }
            a ^= H.Code(e2);
        }
        try
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                try
                {
                    a = H.CatchInside(a + 76);
                    if ((a & 3) != 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    a += e4.V;
                    if ((a & 3) == 0)
                    {
                        H.ThrowThrough(a);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((b & 7) == 0)
                    {
                        return x;
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                a += c.Arr.Length * 19;
            }
            H.Move();
            if ((a & 3) != 1)
            {
                H.ThrowDeep(b, 3);
            }
        }
        finally
        {
            if ((a & 1) == 0)
            {
                a += int.Parse("x");
            }
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<T> A21<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m21"; int st = 0;
        await Task.Yield(); st = 1;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            s = H.Mix(s, H.Show(await Slot.T[4].Go(c, a).ConfigureAwait(false))); st = 1;
            await Task.Yield(); st = 1;
            for (int i1 = 0; i1 < 3; i1++)
            {
                s = H.Mix(s, a + "23");
            }
            c.O = null; s = c.O.ToString();
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, H.Show(await Slot.T[11].Go(c, a * 31 + 7))); st = 1;
            b ^= a + 17;
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S21<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m21";
        H.Move();
        try
        {
            s = H.Mix(s, H.Show(Slot.T[4].GoS(c, a)));
            for (int i1 = 0; i1 < 3; i1++)
            {
                s = H.Mix(s, a + "23");
            }
            c.O = null; s = c.O.ToString();
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            s = H.Mix(s, H.Show(Slot.T[11].GoS(c, a * 31 + 7)));
            b ^= a + 17;
            a ^= H.Code(e2);
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<string>> A22(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m22"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            s = H.Mix(s, H.Show(await Slot.T[4].Go(c, a))); st = 1;
            H.Move(); H.Moved(ref st);
            if ((a & 3) != 1)
            {
                a += c.Null[1];
            }
        }
        finally
        {
            s = H.Mix(s, a + "92");
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        }
        H.Move(); H.Moved(ref st);
        a = a * 31 + 33;
        a = H.CatchInside(a + 95);
        try
        {
            s = H.Mix(s, H.Show(await Slot.T[3].Go(c, a * 31 + 7))); st = 1;
            H.ThrowThrough(a);
        }
        finally
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                await H.Inline(); st = 1;
                await Task.Yield(); st = 1;
                try
                {
                    await H.Inline(); st = 1;
                    c.O = s + "97"; s = c.O + "o";
                    if ((a & 3) != 3)
                    {
                        a += int.Parse("x");
                    }
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 6))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a += c.Arr.Length * 69;
                    a ^= H.Code(e4);
                }
            }
        }
        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<string> S22(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m22";
        try
        {
            s = H.Mix(s, H.Show(Slot.T[4].GoS(c, a)));
            H.Move();
            if ((a & 3) != 1)
            {
                a += c.Null[1];
            }
        }
        finally
        {
            s = H.Mix(s, a + "92");
        }
        H.Move();
        a = a * 31 + 33;
        a = H.CatchInside(a + 95);
        try
        {
            s = H.Mix(s, H.Show(Slot.T[3].GoS(c, a * 31 + 7)));
            H.ThrowThrough(a);
        }
        finally
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                try
                {
                    c.O = s + "97"; s = c.O + "o";
                    if ((a & 3) != 3)
                    {
                        a += int.Parse("x");
                    }
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 6))
                {
                    a += H.Code(e4);
                    a += c.Arr.Length * 69;
                    a ^= H.Code(e4);
                }
            }
        }
        return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<(string, int)> A23(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m23"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        a = a * 31 + 2;
        c.X += a + 47;
        try
        {
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.ThrowThrough(a);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 6))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    {
                        var c2 = new Ctx { X = c.X }; var t = Slot.T[4].Go(c2, (a & 255) + v); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    a ^= H.Code(e4);
                }
                try
                {
                    a = a * 31 + 22;
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await Slot.T[7].Go(c, a ^ b))); st = 1;
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 3)
                {
                    a /= a - a;
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                if ((a & 3) == 0)
                {
                    a += c.Null[1];
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
            }
            H.Throw(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 5))
        {
            H.Caught(ref st); a += e2.V;
            a = H.CatchInside(a + 99);
            a += c.Arr.Length * 0;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                a = a * 31 + 66;
                H.Move(); H.Moved(ref st);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                a = a * 31 + 48;
                try
                {
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            c.O = s + "99"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                c.X += a + 42;
                H.Move(); H.Moved(ref st);
            }
            if ((a & 3) == 1)
            {
                throw new E2(a + 1);
            }
            for (int i2 = 0; i2 < 2; i2++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a += c.Null[1];
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, a + "26");
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    a += c.Arr.Length * 74;
                    b ^= a + 19;
                }
            }
        }
        H.Hit(st); return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static (string, int) S23(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m23";
        a = a * 31 + 2;
        c.X += a + 47;
        try
        {
            try
            {
                try
                {
                    H.Move();
                    H.Move();
                    H.ThrowThrough(a);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 6))
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[4].GoS(c2, (a & 255) + v))); c.X ^= c2.X;
                    }
                    a ^= H.Code(e4);
                }
                try
                {
                    a = a * 31 + 22;
                    H.Move();
                    s = H.Mix(s, H.Show(Slot.T[7].GoS(c, a ^ b)));
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 3)
                {
                    a /= a - a;
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 3) == 0)
                {
                    a += c.Null[1];
                }
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
            }
            H.Throw(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 5))
        {
            a += e2.V;
            a = H.CatchInside(a + 99);
            a += c.Arr.Length * 0;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 3))
        {
            a += H.Code(e2);
            try
            {
                a = a * 31 + 66;
                H.Move();
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a = a * 31 + 48;
                try
                {
                    H.Move();
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    if ((a & 1) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            c.O = s + "99"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                c.X += a + 42;
                H.Move();
            }
            if ((a & 3) == 1)
            {
                throw new E2(a + 1);
            }
            for (int i2 = 0; i2 < 2; i2++)
            {
                try
                {
                    H.Move();
                    H.Move();
                    a += c.Null[1];
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    s = H.Mix(s, a + "26");
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    a += c.Arr.Length * 74;
                    b ^= a + 19;
                }
            }
        }
        return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<object> A32(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m32"; int st = 0;
        await H.Inline(); st = 1;
        try
        {
            a = a * 31 + 31;
            try
            {
                await Task.Yield(); st = 1;
                s = H.Mix(s, H.Show(await Slot.T[1].Go(c, a * 31 + 7))); st = 1;
                try
                {
                    s = H.Mix(s, H.Show(await Q.A17(c, a * 31 + 7))); st = 1;
                    a = H.CatchInside(a + 94);
                    c.O = null; s = c.O.ToString();
                }
                finally
                {
                    c.X += a + 33;
                    a += c.Arr.Length * 22;
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    c.O = s + "77"; s = c.O + "o";
                    if ((a & 3) != 2)
                    {
                        throw new E1(b);
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 1) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    a = a * 31 + 20;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 7) == 6)
                    {
                        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
                    }
                    a ^= H.Code(e4);
                }
                c.O = s + "42"; s = c.O + "o";
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                a = H.CatchInside(a + 70);
            }
            H.Move(); H.Moved(ref st);
            a += int.Parse("x");
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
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
            a = a * 31 + 0;
        }
        if ((a & 7) == 1)
        {
            a += c.Arr[(b & 7) + 3];
        }
        a += c.Arr.Length * 44;
        try
        {
            s = H.Mix(s, a + "64");
            H.Move(); H.Moved(ref st);
            await Task.Yield(); st = 1;
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            a += c.Arr.Length * 41;
            if ((b & 3) == 1)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static object S32(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m32";
        try
        {
            a = a * 31 + 31;
            try
            {
                s = H.Mix(s, H.Show(Slot.T[1].GoS(c, a * 31 + 7)));
                try
                {
                    s = H.Mix(s, H.Show(Q.S17(c, a * 31 + 7)));
                    a = H.CatchInside(a + 94);
                    c.O = null; s = c.O.ToString();
                }
                finally
                {
                    c.X += a + 33;
                    a += c.Arr.Length * 22;
                }
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 3))
            {
                a += H.Code(e3);
                try
                {
                    c.O = s + "77"; s = c.O + "o";
                    if ((a & 3) != 2)
                    {
                        throw new E1(b);
                    }
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((a & 1) == 0)
                    {
                        H.ThrowDeep(b, 3);
                    }
                    a = a * 31 + 20;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((b & 7) == 6)
                    {
                        return (a & 1) == 0 ? (object)s : a;
                    }
                    a ^= H.Code(e4);
                }
                c.O = s + "42"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            finally
            {
                a = H.CatchInside(a + 70);
            }
            H.Move();
            a += int.Parse("x");
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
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
            a = a * 31 + 0;
        }
        if ((a & 7) == 1)
        {
            a += c.Arr[(b & 7) + 3];
        }
        a += c.Arr.Length * 44;
        try
        {
            s = H.Mix(s, a + "64");
            H.Move();
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            a += H.Code(e2);
            a += c.Arr.Length * 41;
            if ((b & 3) == 1)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return (a & 1) == 0 ? (object)s : a;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<(string, int)> A33(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m33"; int st = 0;
        if ((a & 1) == 1)
        {
            throw new E2(a + 1);
        }
        if ((a & 7) == 1)
        {
            a += c.Arr[(b & 7) + 3];
        }
        a = H.CatchInside(a + 5);
        if ((a & 3) == 0)
        {
            s = (string)(object)c;
        }
        try
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            c.O = null; s = c.O.ToString();
        }
        catch (E1 e2) when (H.Filter(e2.V, 4))
        {
            H.Caught(ref st); a += e2.V;
            s = H.Mix(s, H.Show(await Slot.T[29].Go(c, s.Length + a).ConfigureAwait(false))); st = 1;
            b ^= a + 12;
            for (int i1 = 0; i1 < 2; i1++)
            {
                a += c.Arr.Length * 39;
                H.Move(); H.Moved(ref st);
                c.X += a + 74;
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            c.O = s + "96"; s = c.O + "o";
            s = H.Mix(s, a + "53");
            a ^= H.Code(e2);
        }
        finally
        {
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static (string, int) S33(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m33";
        if ((a & 1) == 1)
        {
            throw new E2(a + 1);
        }
        if ((a & 7) == 1)
        {
            a += c.Arr[(b & 7) + 3];
        }
        a = H.CatchInside(a + 5);
        if ((a & 3) == 0)
        {
            s = (string)(object)c;
        }
        try
        {
            c.O = null; s = c.O.ToString();
        }
        catch (E1 e2) when (H.Filter(e2.V, 4))
        {
            a += e2.V;
            s = H.Mix(s, H.Show(Slot.T[29].GoS(c, s.Length + a)));
            b ^= a + 12;
            for (int i1 = 0; i1 < 2; i1++)
            {
                a += c.Arr.Length * 39;
                H.Move();
                c.X += a + 74;
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            c.O = s + "96"; s = c.O + "o";
            s = H.Mix(s, a + "53");
            a ^= H.Code(e2);
        }
        finally
        {
        }
        H.Move();
        return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<object>> A34(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m34"; int st = 0;
        await H.Inline(); st = 1;
        s = H.Mix(s, H.Show(await Q.A21(c, b, a))); st = 1;
        await H.Inline(); st = 1;
        for (int i1 = 0; i1 < 3; i1++)
        {
            H.Move(); H.Moved(ref st);
            await Task.Yield(); st = 1;
            a = H.CatchInside(a + 92);
        }
        try
        {
            s = H.Mix(s, H.Show(await Q.A18(c, b + 3))); st = 1;
            if ((b & 7) == 1)
            {
                H.Hit(st); return new Pair<object> { A = (object)a, B = b };
            }
            if ((a & 7) == 0)
            {
                H.Throw(a);
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                if ((a & 1) == 1)
                {
                    throw new E1(b);
                }
                if ((a & 3) != 2)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                for (int i2 = 0; i2 < 2; i2++)
                {
                    if ((a & 7) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                c.O = s + "14"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            await Task.Yield(); st = 1;
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<object> S34(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m34";
        s = H.Mix(s, H.Show(Q.S21(c, b, a)));
        for (int i1 = 0; i1 < 3; i1++)
        {
            H.Move();
            a = H.CatchInside(a + 92);
        }
        try
        {
            s = H.Mix(s, H.Show(Q.S18(c, b + 3)));
            if ((b & 7) == 1)
            {
                return new Pair<object> { A = (object)a, B = b };
            }
            if ((a & 7) == 0)
            {
                H.Throw(a);
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            a ^= H.Code(e2);
        }
        finally
        {
            try
            {
                if ((a & 1) == 1)
                {
                    throw new E1(b);
                }
                if ((a & 3) != 2)
                {
                    c.O = null; s = c.O.ToString();
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                for (int i2 = 0; i2 < 2; i2++)
                {
                    if ((a & 7) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                c.O = s + "14"; s = c.O + "o";
                a ^= H.Code(e3);
            }
        }
        H.Move();
        return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<string> A35(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m35"; int st = 0;
        await H.Inline(); st = 1;
        if ((b & 7) == 2)
        {
            H.Hit(st); return H.Mix(s, a + "," + b);
        }
        H.Move(); H.Moved(ref st);
        try
        {
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                H.Throw(a);
            }
            finally
            {
                {
                    var c2 = new Ctx { X = c.X }; var t = Slot.T[1].Go(c2, s.Length + a); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                H.Move(); H.Moved(ref st);
            }
            a += c.Arr.Length * 66;
            a = a * 31 + 42;
            H.Throw(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            for (int i2 = 0; i2 < 3; i2++)
            {
                H.Move(); H.Moved(ref st);
            }
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a += c.Arr[(b & 7) + 3];
                }
                finally
                {
                    await H.Inline(); st = 1;
                    await Task.Yield(); st = 1;
                }
                H.Move(); H.Moved(ref st);
            }
            try
            {
                try
                {
                    s = H.Mix(s, H.Show(await Q.A17(c, (a & 255) + v))); st = 1;
                    await Task.Yield(); st = 1;
                    c.O = s + "20"; s = c.O + "o";
                    if ((a & 3) != 3)
                    {
                        a += int.Parse("x");
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a += c.Arr.Length * 44;
                    c.X += a + 9;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                c.O = s + "59"; s = c.O + "o";
                a += c.Null[1];
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    c.O = s + "31"; s = c.O + "o";
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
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
                if ((a & 1) == 1)
                {
                    s = (string)(object)c;
                }
                await H.Inline(); st = 1;
            }
            catch (E1 e3) when (H.Filter(e3.V, 4))
            {
                H.Caught(ref st); a += e3.V;
                if ((a & 7) == 0)
                {
                    throw new E2(a + 1);
                }
                a += c.Arr.Length * 51;
                if ((b & 3) == 3)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                await H.Inline(); st = 1;
                for (int i4 = 0; i4 < 2; i4++)
                {
                    if ((a & 3) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 7) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                }
                a ^= H.Code(e3);
            }
            try
            {
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 2)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 7) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    await H.Inline(); st = 1;
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 1)
                {
                    a += int.Parse("x");
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                for (int i5 = 0; i5 < 3; i5++)
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i6 = 0; i6 < 2; i6++)
            {
                try
                {
                    await Task.Yield(); st = 1;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 4))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                b ^= a + 60;
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string S35(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m35";
        if ((b & 7) == 2)
        {
            return H.Mix(s, a + "," + b);
        }
        H.Move();
        try
        {
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                    H.Move();
                }
                H.Throw(a);
            }
            finally
            {
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[1].GoS(c2, s.Length + a))); c.X ^= c2.X;
                }
                H.Move();
            }
            a += c.Arr.Length * 66;
            a = a * 31 + 42;
            H.Throw(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            for (int i2 = 0; i2 < 3; i2++)
            {
                H.Move();
            }
            for (int i3 = 0; i3 < 3; i3++)
            {
                try
                {
                    H.Move();
                    H.Move();
                    a += c.Arr[(b & 7) + 3];
                }
                finally
                {
                }
                H.Move();
            }
            try
            {
                try
                {
                    s = H.Mix(s, H.Show(Q.S17(c, (a & 255) + v)));
                    c.O = s + "20"; s = c.O + "o";
                    if ((a & 3) != 3)
                    {
                        a += int.Parse("x");
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a += c.Arr.Length * 44;
                    c.X += a + 9;
                    H.Move();
                    a ^= H.Code(e4);
                }
                c.O = s + "59"; s = c.O + "o";
                a += c.Null[1];
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    c.O = s + "31"; s = c.O + "o";
                    H.Move();
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 3))
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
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
                if ((a & 1) == 1)
                {
                    s = (string)(object)c;
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 4))
            {
                a += e3.V;
                if ((a & 7) == 0)
                {
                    throw new E2(a + 1);
                }
                a += c.Arr.Length * 51;
                if ((b & 3) == 3)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(H.Code(e3), 2))
            {
                a += H.Code(e3);
                for (int i4 = 0; i4 < 2; i4++)
                {
                    if ((a & 3) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    if ((a & 7) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                }
                a ^= H.Code(e3);
            }
            try
            {
                H.Move();
                try
                {
                    H.Move();
                    H.Move();
                    if ((a & 3) != 2)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 5))
                {
                    a += e4.V;
                    if ((a & 7) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    a += H.Code(e4);
                    if ((a & 7) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 1)
                {
                    a += int.Parse("x");
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                for (int i5 = 0; i5 < 3; i5++)
                {
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i6 = 0; i6 < 2; i6++)
            {
                try
                {
                    H.Move();
                    a /= a - a;
                }
                catch (E1 e4) when (H.Filter(e4.V, 4))
                {
                    a += e4.V;
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                b ^= a + 60;
            }
        }
        H.Move();
        return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<long> A36(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m36"; int st = 0;
        await Task.Yield(); st = 1;
        a = a * 31 + 72;
        c.O = s + "63"; s = c.O + "o";
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[29].Go(c2, (a & 255) + v); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        if ((a & 3) == 1)
        {
            a += c.Null[1];
        }
        try
        {
            b ^= a + 78;
            b ^= a + 46;
            for (int i1 = 0; i1 < 2; i1++)
            {
                c.X += a + 1;
                a += c.Arr.Length * 39;
            }
            a /= a - a;
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, H.Show(await Slot.T[29].Go(c, a ^ b))); st = 1;
            a ^= H.Code(e2);
        }
        H.Hit(st); return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long S36(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m36";
        a = a * 31 + 72;
        c.O = s + "63"; s = c.O + "o";
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[29].GoS(c2, (a & 255) + v))); c.X ^= c2.X;
        }
        if ((a & 3) == 1)
        {
            a += c.Null[1];
        }
        try
        {
            b ^= a + 78;
            b ^= a + 46;
            for (int i1 = 0; i1 < 2; i1++)
            {
                c.X += a + 1;
                a += c.Arr.Length * 39;
            }
            a /= a - a;
        }
        catch (Exception e2) when (H.Filter(H.Code(e2), 2))
        {
            a += H.Code(e2);
            s = H.Mix(s, H.Show(Slot.T[29].GoS(c, a ^ b)));
            a ^= H.Code(e2);
        }
        return ((long)a << 33) ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<double> A37(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m37"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        if ((a & 3) == 1)
        {
            throw new E1(b);
        }
        s = H.Mix(s, H.Show(await Q.A18(c, a * 31 + 7))); st = 1;
        try
        {
            if ((a & 7) == 0)
            {
                a /= a - a;
            }
            a = a * 31 + 41;
            s = H.Mix(s, a + "37");
            throw new E2(a + 1);
        }
        catch (E1 e2) when (H.Filter(e2.V, 4))
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 7) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            a ^= H.Code(e2);
        }
        try
        {
            if ((a & 1) == 0)
            {
                H.ThrowDeep(b, 3);
            }
            await Task.Yield(); st = 1;
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            a = H.CatchInside(a + 73);
            c.O = s + "55"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move(); H.Moved(ref st);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static double S37(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m37";
        if ((a & 3) == 1)
        {
            throw new E1(b);
        }
        s = H.Mix(s, H.Show(Q.S18(c, a * 31 + 7)));
        try
        {
            if ((a & 7) == 0)
            {
                a /= a - a;
            }
            a = a * 31 + 41;
            s = H.Mix(s, a + "37");
            throw new E2(a + 1);
        }
        catch (E1 e2) when (H.Filter(e2.V, 4))
        {
            a += e2.V;
            if ((a & 7) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            a ^= H.Code(e2);
        }
        try
        {
            if ((a & 1) == 0)
            {
                H.ThrowDeep(b, 3);
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a = H.CatchInside(a + 73);
            c.O = s + "55"; s = c.O + "o";
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move();
        }
        H.Move();
        return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int[]> A38(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m38"; int st = 0;
        await Task.Yield(); st = 1;
        a += c.Arr.Length * 35;
        a = H.CatchInside(a + 19);
        H.Move(); H.Moved(ref st);
        H.Move(); H.Moved(ref st);
        s = H.Mix(s, H.Show(await Slot.T[10].Go(c, (a & 255) + v))); st = 1;
        try
        {
            c.O = s + "43"; s = c.O + "o";
            H.ThrowThrough(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            c.X += a + 84;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int[] S38(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m38";
        a += c.Arr.Length * 35;
        a = H.CatchInside(a + 19);
        H.Move();
        H.Move();
        s = H.Mix(s, H.Show(Slot.T[10].GoS(c, (a & 255) + v)));
        try
        {
            c.O = s + "43"; s = c.O + "o";
            H.ThrowThrough(a);
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            c.X += a + 84;
            a ^= H.Code(e2);
        }
        H.Move();
        return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Bytes> A39(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m39"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        s = H.Mix(s, H.Show(await Q.A18(c, s.Length + a).ConfigureAwait(false))); st = 1;
        {
            var c2 = new Ctx { X = c.X }; var t = Q.A12(c2, c.X + b, (object)s); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                await Task.Yield(); st = 1;
                c.O = s + "17"; s = c.O + "o";
            }
            try
            {
                try
                {
                    a = H.CatchInside(a + 65);
                    a /= a - a;
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a = a * 31 + 95;
                    a ^= H.Code(e4);
                }
                await Task.Yield(); st = 1;
                a += c.Arr[(b & 7) + 3];
            }
            finally
            {
                try
                {
                    c.O = s + "59"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 3)
                    {
                        H.Throw(a);
                    }
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a += c.Arr.Length * 58;
                    c.O = s + "23"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    c.O = s + "51"; s = c.O + "o";
                    H.Throw(a);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
            }
            await H.Inline(); st = 1;
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Yield(); st = 1;
            await H.Inline(); st = 1;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Bytes S39(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m39";
        s = H.Mix(s, H.Show(Q.S18(c, s.Length + a)));
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Q.S12(c2, c.X + b, (object)s))); c.X ^= c2.X;
        }
        try
        {
            for (int i1 = 0; i1 < 3; i1++)
            {
                c.O = s + "17"; s = c.O + "o";
            }
            try
            {
                try
                {
                    a = H.CatchInside(a + 65);
                    a /= a - a;
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    a += H.Code(e4);
                    a = a * 31 + 95;
                    a ^= H.Code(e4);
                }
                a += c.Arr[(b & 7) + 3];
            }
            finally
            {
                try
                {
                    c.O = s + "59"; s = c.O + "o";
                    H.Move();
                    if ((a & 3) != 3)
                    {
                        H.Throw(a);
                    }
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 2))
                {
                    a += H.Code(e4);
                    a += c.Arr.Length * 58;
                    c.O = s + "23"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move();
                    c.O = s + "51"; s = c.O + "o";
                    H.Throw(a);
                }
                catch (Exception e4) when (H.Filter(H.Code(e4), 5))
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        H.Move();
        return new Bytes { X = (byte)a, Y = (byte)b, Z = 7 };
    }
}
