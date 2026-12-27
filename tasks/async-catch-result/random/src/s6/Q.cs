using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading; using System.Threading.Tasks;
public static class Q
{
    [MethodImpl(MethodImplOptions.NoInlining)] public static void QStart() { }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<object>> A12(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m12"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            if ((b & 7) == 3)
            {
                H.Hit(st); return new Pair<object> { A = (object)a, B = b };
            }
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            for (int i1 = 0; i1 < 2; i1++)
            {
                s = H.Mix(s, a + "1");
                if ((a & 7) == 1)
                {
                    a += int.Parse("x");
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    b ^= a + 25;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a = a * 31 + 76;
                    a ^= H.Code(e4);
                }
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 0)
                    {
                        throw new E1(b);
                    }
                    if ((a & 3) != 3)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
            }
            a ^= H.Code(e2);
        }
        try
        {
            a = a * 31 + 13;
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            H.Move(); H.Moved(ref st);
            for (int i3 = 0; i3 < 2; i3++)
            {
                await Task.Yield(); st = 1;
            }
            try
            {
                try
                {
                    if ((a & 7) == 1)
                    {
                        throw new E1(b);
                    }
                    H.Move(); H.Moved(ref st);
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    s = H.Mix(s, H.Show(await Slot.T[11].Go(c, (a & 255) + v))); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                a /= a - a;
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, H.Show(await Slot.T[7].Go(c, (a & 255) + v))); st = 1;
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 3) == 0)
            {
                throw new E2(a + 1);
            }
            try
            {
                try
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a += c.Arr.Length * 10;
                    s = (string)(object)c;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    if ((a & 7) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a += c.Null[1];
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
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                s = H.Mix(s, a + "39");
                if ((a & 3) != 1)
                {
                    a += int.Parse("x");
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                c.X += a + 91;
                await H.Inline(); st = 1;
                try
                {
                    await Task.Yield(); st = 1;
                    throw new E1(b);
                }
                finally
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            for (int i4 = 0; i4 < 3; i4++)
            {
                b ^= a + 83;
                c.X += a + 87;
                try
                {
                    c.O = s + "56"; s = c.O + "o";
                    await H.Inline(); st = 1;
                    s = H.Mix(s, a + "91");
                    c.O = null; s = c.O.ToString();
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    b ^= a + 86;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    b ^= a + 72;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
            }
        }
        try
        {
            if ((a & 1) == 0)
            {
                s = (string)(object)c;
            }
            if ((a & 3) != 1)
            {
                a += int.Parse("x");
            }
        }
        finally
        {
            s = H.Mix(s, a + "79");
            try
            {
                if ((a & 7) == 1)
                {
                    a += c.Null[1];
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 0)
                    {
                        a /= a - a;
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    c.X += a + 23;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 7) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                c.O = s + "66"; s = c.O + "o";
                a += c.Arr[(b & 7) + 3];
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    c.O = s + "43"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                    await Task.Yield(); st = 1;
                }
                H.Move(); H.Moved(ref st);
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                H.Move(); H.Moved(ref st);
                if ((a & 3) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                try
                {
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                    s = (string)(object)c;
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
                    s = H.Mix(s, a + "8");
                    a = H.CatchInside(a + 57);
                    a ^= H.Code(e4);
                }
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
            finally
            {
                s = H.Mix(s, a + "11");
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            }
        }
        try
        {
            try
            {
                a = a * 31 + 67;
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                    b ^= a + 57;
                    H.Move(); H.Moved(ref st);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a /= a - a;
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                for (int i6 = 0; i6 < 3; i6++)
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a = H.CatchInside(a + 82);
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                a = a * 31 + 7;
                if ((b & 3) == 2)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            for (int i7 = 0; i7 < 2; i7++)
            {
                a += c.Arr.Length * 83;
            }
            if ((a & 7) == 0)
            {
                a /= a - a;
            }
            H.ThrowThrough(a);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 7) == 0)
            {
                a += int.Parse("x");
            }
            await Task.Yield(); st = 1;
            try
            {
                await Task.Yield(); st = 1;
                if ((a & 3) != 1)
                {
                    throw new E1(b);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                for (int i8 = 0; i8 < 3; i8++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                await H.Inline(); st = 1;
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        H.Hit(st); return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<object> S12(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m12";
        try
        {
            if ((b & 7) == 3)
            {
                return new Pair<object> { A = (object)a, B = b };
            }
            H.ThrowDeep(b, 3);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            for (int i1 = 0; i1 < 2; i1++)
            {
                s = H.Mix(s, a + "1");
                if ((a & 7) == 1)
                {
                    a += int.Parse("x");
                }
                try
                {
                    H.Move();
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    b ^= a + 25;
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    a = a * 31 + 76;
                    a ^= H.Code(e4);
                }
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                try
                {
                    H.Move();
                    H.Move();
                    if ((a & 1) == 0)
                    {
                        throw new E1(b);
                    }
                    if ((a & 3) != 3)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            a ^= H.Code(e2);
        }
        try
        {
            a = a * 31 + 13;
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            H.Move();
            for (int i3 = 0; i3 < 2; i3++)
            {
            }
            try
            {
                try
                {
                    if ((a & 7) == 1)
                    {
                        throw new E1(b);
                    }
                    H.Move();
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    s = H.Mix(s, H.Show(Slot.T[11].GoS(c, (a & 255) + v)));
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    H.Move();
                }
                a /= a - a;
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                H.Move();
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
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
            s = H.Mix(s, H.Show(Slot.T[7].GoS(c, (a & 255) + v)));
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 3) == 0)
            {
                throw new E2(a + 1);
            }
            try
            {
                try
                {
                    a += c.Arr.Length * 10;
                    s = (string)(object)c;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    if ((a & 7) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                try
                {
                    H.Move();
                    H.Move();
                    a += c.Null[1];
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
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                s = H.Mix(s, a + "39");
                if ((a & 3) != 1)
                {
                    a += int.Parse("x");
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                c.X += a + 91;
                try
                {
                    throw new E1(b);
                }
                finally
                {
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            for (int i4 = 0; i4 < 3; i4++)
            {
                b ^= a + 83;
                c.X += a + 87;
                try
                {
                    c.O = s + "56"; s = c.O + "o";
                    s = H.Mix(s, a + "91");
                    c.O = null; s = c.O.ToString();
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    b ^= a + 86;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    b ^= a + 72;
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
        }
        try
        {
            if ((a & 1) == 0)
            {
                s = (string)(object)c;
            }
            if ((a & 3) != 1)
            {
                a += int.Parse("x");
            }
        }
        finally
        {
            s = H.Mix(s, a + "79");
            try
            {
                if ((a & 7) == 1)
                {
                    a += c.Null[1];
                }
                try
                {
                    H.Move();
                    H.Move();
                    if ((a & 3) != 0)
                    {
                        a /= a - a;
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    H.Move();
                    c.X += a + 23;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 7) == 1)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                c.O = s + "66"; s = c.O + "o";
                a += c.Arr[(b & 7) + 3];
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    c.O = s + "43"; s = c.O + "o";
                    H.Move();
                    a ^= H.Code(e4);
                }
                a ^= H.Code(e3);
            }
            try
            {
                for (int i5 = 0; i5 < 3; i5++)
                {
                }
                H.Move();
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3)
            {
                a += e3.V;
                H.Move();
                if ((a & 3) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                try
                {
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                    s = (string)(object)c;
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
                    s = H.Mix(s, a + "8");
                    a = H.CatchInside(a + 57);
                    a ^= H.Code(e4);
                }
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
            finally
            {
                s = H.Mix(s, a + "11");
            }
        }
        try
        {
            try
            {
                a = a * 31 + 67;
                H.Move();
                try
                {
                    H.Move();
                    b ^= a + 57;
                    H.Move();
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
                    H.Move();
                    a ^= H.Code(e4);
                }
                a /= a - a;
            }
            catch (E1 e3)
            {
                a += e3.V;
                for (int i6 = 0; i6 < 3; i6++)
                {
                    H.Move();
                    a = H.CatchInside(a + 82);
                }
                H.Move();
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a = a * 31 + 7;
                if ((b & 3) == 2)
                {
                    throw;
                }
                a ^= H.Code(e3);
            }
            for (int i7 = 0; i7 < 2; i7++)
            {
                a += c.Arr.Length * 83;
            }
            if ((a & 7) == 0)
            {
                a /= a - a;
            }
            H.ThrowThrough(a);
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((a & 7) == 0)
            {
                a += int.Parse("x");
            }
            try
            {
                if ((a & 3) != 1)
                {
                    throw new E1(b);
                }
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                for (int i8 = 0; i8 < 3; i8++)
                {
                    H.Move();
                    H.Move();
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        return new Pair<object> { A = (object)a, B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int> A13(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m13"; int st = 0;
        await Task.Yield(); st = 1;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            if ((b & 7) == 2)
            {
                H.Hit(st); return a ^ b;
            }
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 7) == 1)
            {
                throw new E2(a + 1);
            }
            try
            {
                H.Move(); H.Moved(ref st);
                try
                {
                    {
                        var c2 = new Ctx { X = c.X }; var t = Slot.T[6].Go(c2, (a & 255) + v); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 64;
                    H.ThrowThrough(a);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                throw new E1(b);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    a += c.Arr.Length * 93;
                    H.Move(); H.Moved(ref st);
                    c.X += a + 91;
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                for (int i1 = 0; i1 < 3; i1++)
                {
                    b ^= a + 42;
                    if ((a & 1) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move(); H.Moved(ref st);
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
                c.O = s + "75"; s = c.O + "o";
                try
                {
                    H.Move(); H.Moved(ref st);
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 1) == 1)
                    {
                        H.Throw(a);
                    }
                    await H.Inline(); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, H.Show(await Slot.T[3].Go(c, c.X + b).ConfigureAwait(false))); st = 1;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a = H.CatchInside(a + 24);
            }
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        if ((a & 3) == 0)
        {
            s = (string)(object)c;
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
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a += c.Arr.Length * 12;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 1) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                a += int.Parse("x");
            }
            finally
            {
                try
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, a + "21");
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            await H.Inline(); st = 1;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a = a * 31 + 70;
            if ((a & 1) == 0)
            {
                a += int.Parse("x");
            }
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 7) == 1)
            {
                H.ThrowThrough(a);
            }
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            H.Move(); H.Moved(ref st);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S13(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m13";
        try
        {
            if ((b & 7) == 2)
            {
                return a ^ b;
            }
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            if ((a & 7) == 1)
            {
                throw new E2(a + 1);
            }
            try
            {
                H.Move();
                try
                {
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[6].GoS(c2, (a & 255) + v))); c.X ^= c2.X;
                    }
                    H.Move();
                    a += c.Arr.Length * 64;
                    H.ThrowThrough(a);
                }
                finally
                {
                    H.Move();
                }
                throw new E1(b);
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    a += c.Arr.Length * 93;
                    H.Move();
                    c.X += a + 91;
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                for (int i1 = 0; i1 < 3; i1++)
                {
                    b ^= a + 42;
                    if ((a & 1) == 0)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move();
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
                c.O = s + "75"; s = c.O + "o";
                try
                {
                    H.Move();
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((a & 1) == 1)
                    {
                        H.Throw(a);
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    s = H.Mix(s, H.Show(Slot.T[3].GoS(c, c.X + b)));
                    H.Move();
                    a ^= H.Code(e4);
                }
                a = H.CatchInside(a + 24);
            }
            H.Move();
            a ^= H.Code(e2);
        }
        if ((a & 3) == 0)
        {
            s = (string)(object)c;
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
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a += c.Arr.Length * 12;
                    H.Move();
                    a ^= H.Code(e4);
                }
                for (int i2 = 0; i2 < 3; i2++)
                {
                    H.Move();
                }
                if ((a & 1) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                a += int.Parse("x");
            }
            finally
            {
                try
                {
                    H.Move();
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    s = H.Mix(s, a + "21");
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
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
            H.Move();
            a = a * 31 + 70;
            if ((a & 1) == 0)
            {
                a += int.Parse("x");
            }
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 7) == 1)
            {
                H.ThrowThrough(a);
            }
            H.Move();
        }
        H.Move();
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A14<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m14"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        b ^= a + 22;
        a = a * 31 + 39;
        for (int i1 = 0; i1 < 3; i1++)
        {
            try
            {
                if ((a & 3) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                try
                {
                    if ((a & 1) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    c.O = s + "85"; s = c.O + "o";
                    if ((a & 3) != 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((b & 7) == 3)
                    {
                        H.Hit(st); return x;
                    }
                    a ^= H.Code(e4);
                }
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                s = H.Mix(s, a + "71");
                a ^= H.Code(e3);
            }
            finally
            {
                b ^= a + 30;
                H.Move(); H.Moved(ref st);
                try
                {
                    if ((a & 7) == 0)
                    {
                        a /= a - a;
                    }
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    throw new E1(b);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
            }
        }
        try
        {
            for (int i2 = 0; i2 < 3; i2++)
            {
                await Task.Yield(); st = 1;
                c.O = s + "53"; s = c.O + "o";
                H.Move(); H.Moved(ref st);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            s = H.Mix(s, H.Show(await Slot.T[1].Go(c, c.X + b))); st = 1;
            await Task.Yield(); st = 1;
            s = H.Mix(s, H.Show(await Slot.T[0].Go(c, a * 31 + 7))); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S14<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m14";
        b ^= a + 22;
        a = a * 31 + 39;
        for (int i1 = 0; i1 < 3; i1++)
        {
            try
            {
                if ((a & 3) == 1)
                {
                    H.ThrowDeep(b, 3);
                }
                try
                {
                    if ((a & 1) == 0)
                    {
                        throw new E2(a + 1);
                    }
                    c.O = s + "85"; s = c.O + "o";
                    if ((a & 3) != 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    if ((b & 7) == 3)
                    {
                        return x;
                    }
                    a ^= H.Code(e4);
                }
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                s = H.Mix(s, a + "71");
                a ^= H.Code(e3);
            }
            finally
            {
                b ^= a + 30;
                H.Move();
                try
                {
                    if ((a & 7) == 0)
                    {
                        a /= a - a;
                    }
                    H.Move();
                    throw new E1(b);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
            }
        }
        try
        {
            for (int i2 = 0; i2 < 3; i2++)
            {
                c.O = s + "53"; s = c.O + "o";
                H.Move();
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            s = H.Mix(s, H.Show(Slot.T[1].GoS(c, c.X + b)));
            s = H.Mix(s, H.Show(Slot.T[0].GoS(c, a * 31 + 7)));
            a ^= H.Code(e2);
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<string> A15(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m15"; int st = 0;
        await Task.Yield(); st = 1;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        s = H.Mix(s, H.Show(await Slot.T[11].Go(c, a ^ b))); st = 1;
        H.Move(); H.Moved(ref st);
        try
        {
            try
            {
                if ((a & 1) == 1)
                {
                    s = (string)(object)c;
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                if ((b & 3) == 2)
                {
                    throw;
                }
                b ^= a + 44;
                s = H.Mix(s, H.Show(await Slot.T[9].Go(c, b + 3))); st = 1;
                a ^= H.Code(e3);
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                if ((a & 3) != 2)
                {
                    throw new E1(b);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                await Task.Yield(); st = 1;
                a = H.CatchInside(a + 32);
                if ((a & 1) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            await Task.Yield(); st = 1;
            c.X += a + 89;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string S15(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m15";
        s = H.Mix(s, H.Show(Slot.T[11].GoS(c, a ^ b)));
        H.Move();
        try
        {
            try
            {
                if ((a & 1) == 1)
                {
                    s = (string)(object)c;
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                if ((b & 3) == 2)
                {
                    throw;
                }
                b ^= a + 44;
                s = H.Mix(s, H.Show(Slot.T[9].GoS(c, b + 3)));
                a ^= H.Code(e3);
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            try
            {
                H.Move();
                H.Move();
                if ((a & 3) != 2)
                {
                    throw new E1(b);
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                a ^= H.Code(e3);
            }
            finally
            {
                a = H.CatchInside(a + 32);
                if ((a & 1) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
            }
            c.X += a + 89;
            a ^= H.Code(e2);
        }
        H.Move();
        return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<decimal> A16(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m16"; int st = 0;
        await Task.Yield(); st = 1;
        try
        {
            try
            {
                try
                {
                    {
                        var c2 = new Ctx { X = c.X }; var t = Slot.T[7].Go(c2, a * 31 + 7); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    throw new E1(b);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                try
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await H.Inline(); st = 1;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                b ^= a + 11;
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                a += c.Arr.Length * 97;
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    await H.Inline(); st = 1;
                    if ((a & 3) != 3)
                    {
                        a += c.Null[1];
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    a = a * 31 + 22;
                }
            }
            a += c.Null[1];
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            if ((b & 7) == 5)
            {
                H.Hit(st); return a * 1.5m;
            }
            a ^= H.Code(e2);
        }
        for (int i1 = 0; i1 < 3; i1++)
        {
            s = H.Mix(s, a + "13");
        }
        try
        {
            s = H.Mix(s, a + "19");
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            H.Move(); H.Moved(ref st);
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            s = H.Mix(s, H.Show(await Slot.T[3].Go(c, c.X + b))); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            H.Move(); H.Moved(ref st);
            if ((b & 3) == 2)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            a = H.CatchInside(a + 80);
        }
        H.Hit(st); return a * 1.5m;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static decimal S16(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m16";
        try
        {
            try
            {
                try
                {
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[7].GoS(c2, a * 31 + 7))); c.X ^= c2.X;
                    }
                    throw new E1(b);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move();
                    a += c.Arr[(b & 7) + 3];
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                b ^= a + 11;
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                a += c.Arr.Length * 97;
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    if ((a & 3) != 3)
                    {
                        a += c.Null[1];
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    a = a * 31 + 22;
                }
            }
            a += c.Null[1];
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((b & 7) == 5)
            {
                return a * 1.5m;
            }
            a ^= H.Code(e2);
        }
        for (int i1 = 0; i1 < 3; i1++)
        {
            s = H.Mix(s, a + "13");
        }
        try
        {
            s = H.Mix(s, a + "19");
            H.Move();
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            a += e2.V;
            s = H.Mix(s, H.Show(Slot.T[3].GoS(c, c.X + b)));
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            H.Move();
            if ((b & 3) == 2)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        finally
        {
            a = H.CatchInside(a + 80);
        }
        return a * 1.5m;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int[]> A17(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m17"; int st = 0;
        s = H.Mix(s, a + "85");
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[5].Go(c2, a ^ b); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        await Task.Yield(); st = 1;
        try
        {
            b ^= a + 59;
            c.O = null; s = c.O.ToString();
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, H.Show(await Slot.T[9].Go(c, c.X + b))); st = 1;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int[] S17(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m17";
        s = H.Mix(s, a + "85");
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[5].GoS(c2, a ^ b))); c.X ^= c2.X;
        }
        try
        {
            b ^= a + 59;
            c.O = null; s = c.O.ToString();
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            s = H.Mix(s, H.Show(Slot.T[9].GoS(c, c.X + b)));
            a ^= H.Code(e2);
        }
        H.Move();
        return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<(string, int)> A18(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m18"; int st = 0;
        await H.Inline(); st = 1;
        if ((a & 3) == 0)
        {
            a /= a - a;
        }
        a += c.Arr.Length * 3;
        s = H.Mix(s, H.Show(await Slot.T[9].Go(c, a ^ b))); st = 1;
        try
        {
            s = H.Mix(s, H.Show(await Slot.T[0].Go(c, c.X + b).ConfigureAwait(false))); st = 1;
            if ((a & 3) != 0)
            {
                s = (string)(object)c;
            }
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            H.Move(); H.Moved(ref st);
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
                H.Move(); H.Moved(ref st);
                a = H.CatchInside(a + 27);
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                try
                {
                    await H.Inline(); st = 1;
                    throw new E1(b);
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
                try
                {
                    H.Move(); H.Moved(ref st);
                    a += int.Parse("x");
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static (string, int) S18(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m18";
        if ((a & 3) == 0)
        {
            a /= a - a;
        }
        a += c.Arr.Length * 3;
        s = H.Mix(s, H.Show(Slot.T[9].GoS(c, a ^ b)));
        try
        {
            s = H.Mix(s, H.Show(Slot.T[0].GoS(c, c.X + b)));
            if ((a & 3) != 0)
            {
                s = (string)(object)c;
            }
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            H.Move();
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
                H.Move();
                a = H.CatchInside(a + 27);
            }
            for (int i2 = 0; i2 < 3; i2++)
            {
                try
                {
                    throw new E1(b);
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
                try
                {
                    H.Move();
                    a += int.Parse("x");
                }
                finally
                {
                    H.Move();
                }
            }
        }
        H.Move();
        return (H.Mix(s, "t"), a);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Big> A19(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m19"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            try
            {
                await H.Inline(); st = 1;
                if ((a & 1) == 1)
                {
                    a += int.Parse("x");
                }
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
                    if ((a & 3) != 0)
                    {
                        H.Throw(a);
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a += c.Arr.Length * 29;
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                {
                    var c2 = new Ctx { X = c.X }; var t = Slot.T[0].Go(c2, b + 3); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                }
            }
            a += int.Parse("x");
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            a = a * 31 + 47;
            s = H.Mix(s, H.Show(await Slot.T[6].Go(c, s.Length + a))); st = 1;
            try
            {
                H.Move(); H.Moved(ref st);
                if ((a & 3) != 3)
                {
                    H.Throw(a);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((a & 1) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                c.X += a + 46;
            }
            a ^= H.Code(e2);
        }
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                if ((a & 3) != 2)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    c.X += a + 91;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    c.O = s + "11"; s = c.O + "o";
                    if ((a & 1) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                if ((a & 7) == 0)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
        }
        try
        {
            if ((a & 1) == 1)
            {
                a += int.Parse("x");
            }
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 3) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            c.X += a + 50;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S19(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m19";
        try
        {
            try
            {
                if ((a & 1) == 1)
                {
                    a += int.Parse("x");
                }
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
                    if ((a & 3) != 0)
                    {
                        H.Throw(a);
                    }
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
                    H.Move();
                    a += c.Arr.Length * 29;
                    a ^= H.Code(e4);
                }
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[0].GoS(c2, b + 3))); c.X ^= c2.X;
                }
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                }
            }
            a += int.Parse("x");
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a = a * 31 + 47;
            s = H.Mix(s, H.Show(Slot.T[6].GoS(c, s.Length + a)));
            try
            {
                H.Move();
                if ((a & 3) != 3)
                {
                    H.Throw(a);
                }
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                if ((a & 1) == 1)
                {
                    c.O = null; s = c.O.ToString();
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            finally
            {
                c.X += a + 46;
            }
            a ^= H.Code(e2);
        }
        for (int i3 = 0; i3 < 3; i3++)
        {
            try
            {
                if ((a & 3) != 2)
                {
                    H.ThrowDeep(b, 3);
                }
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    c.X += a + 91;
                    H.Move();
                    H.Move();
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    H.Move();
                    c.O = s + "11"; s = c.O + "o";
                    if ((a & 1) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                    H.Move();
                    H.Move();
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                if ((a & 7) == 0)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
        }
        try
        {
            if ((a & 1) == 1)
            {
                a += int.Parse("x");
            }
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            if ((a & 3) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            c.X += a + 50;
            a ^= H.Code(e2);
        }
        H.Move();
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<double> A20(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m20"; int st = 0;
        await H.Inline(); st = 1;
        H.Move(); H.Moved(ref st);
        H.Move(); H.Moved(ref st);
        H.Move(); H.Moved(ref st);
        try
        {
            {
                var c2 = new Ctx { X = c.X }; var t = Slot.T[4].Go(c2, a * 31 + 7); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
            if ((a & 7) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            {
                var c2 = new Ctx { X = c.X }; var t = Slot.T[9].Go(c2, s.Length + a); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                if ((a & 7) == 0)
                {
                    a /= a - a;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                await Task.Yield(); st = 1;
                try
                {
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    throw new E1(b);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    if ((a & 1) == 1)
                    {
                        H.Throw(a);
                    }
                    c.O = s + "48"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                }
            }
            if ((a & 1) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            try
            {
                if ((b & 7) == 4)
                {
                    H.Hit(st); return a * 0.5 + b;
                }
                if ((a & 1) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                throw new E1(b);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                a = H.CatchInside(a + 7);
                if ((b & 7) == 5)
                {
                    H.Hit(st); return a * 0.5 + b;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 1) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                H.Move(); H.Moved(ref st);
                a = H.CatchInside(a + 93);
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static double S20(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m20";
        H.Move();
        H.Move();
        H.Move();
        try
        {
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[4].GoS(c2, a * 31 + 7))); c.X ^= c2.X;
            }
            if ((a & 7) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[9].GoS(c2, s.Length + a))); c.X ^= c2.X;
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                    H.Move();
                }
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
            finally
            {
                try
                {
                    if ((a & 7) == 1)
                    {
                        a /= a - a;
                    }
                    throw new E1(b);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        H.Throw(a);
                    }
                    c.O = s + "48"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    H.Move();
                }
            }
            if ((a & 1) == 0)
            {
                c.O = null; s = c.O.ToString();
            }
            try
            {
                if ((b & 7) == 4)
                {
                    return a * 0.5 + b;
                }
                if ((a & 1) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                throw new E1(b);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                a = H.CatchInside(a + 7);
                if ((b & 7) == 5)
                {
                    return a * 0.5 + b;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                if ((a & 1) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                H.Move();
                a = H.CatchInside(a + 93);
            }
            a ^= H.Code(e2);
        }
        H.Move();
        return a * 0.5 + b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<T> A21<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m21"; int st = 0;
        await Task.Yield(); st = 1;
        await Task.Yield(); st = 1;
        s = H.Mix(s, a + "8");
        try
        {
            c.X += a + 88;
            try
            {
                await Task.Yield(); st = 1;
                try
                {
                    await H.Inline(); st = 1;
                    if ((a & 3) != 3)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    b ^= a + 53;
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 2)
                {
                    throw new E1(b);
                }
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 3)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    a = a * 31 + 61;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                a += c.Arr.Length * 3;
            }
            if ((a & 7) == 1)
            {
                H.Throw(a);
            }
            H.ThrowDeep(b, 3);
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
            b ^= a + 5;
            s = H.Mix(s, H.Show(await Slot.T[1].Go(c, a ^ b))); st = 1;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        try
        {
            {
                var c2 = new Ctx { X = c.X }; var t = Slot.T[8].Go(c2, c.X + b); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
            b ^= a + 9;
            H.Move(); H.Moved(ref st);
            s = (string)(object)c;
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            c.X += a + 77;
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((b & 7) == 1)
            {
                H.Hit(st); return x;
            }
            a = H.CatchInside(a + 4);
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
    public static T S21<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m21";
        s = H.Mix(s, a + "8");
        try
        {
            c.X += a + 88;
            try
            {
                try
                {
                    if ((a & 3) != 3)
                    {
                        a /= a - a;
                    }
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    b ^= a + 53;
                    a ^= H.Code(e4);
                }
                if ((a & 3) != 2)
                {
                    throw new E1(b);
                }
            }
            finally
            {
                H.Move();
                try
                {
                    H.Move();
                    H.Move();
                    H.Move();
                    if ((a & 3) != 3)
                    {
                        H.ThrowDeep(b, 3);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    a = a * 31 + 61;
                    H.Move();
                    a ^= H.Code(e4);
                }
                a += c.Arr.Length * 3;
            }
            if ((a & 7) == 1)
            {
                H.Throw(a);
            }
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            a += e2.V;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            b ^= a + 5;
            s = H.Mix(s, H.Show(Slot.T[1].GoS(c, a ^ b)));
            H.Move();
            a ^= H.Code(e2);
        }
        try
        {
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[8].GoS(c2, c.X + b))); c.X ^= c2.X;
            }
            b ^= a + 9;
            H.Move();
            s = (string)(object)c;
        }
        catch (E1 e2)
        {
            a += e2.V;
            c.X += a + 77;
            a ^= H.Code(e2);
        }
        catch (Exception e2) when (H.Filter(a, 3))
        {
            a += H.Code(e2);
            if ((b & 7) == 1)
            {
                return x;
            }
            a = H.CatchInside(a + 4);
            a ^= H.Code(e2);
        }
        finally
        {
        }
        H.Move();
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<Big> A22(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m22"; int st = 0;
        await Task.Yield(); st = 1;
        c.X += a + 69;
        H.Move(); H.Moved(ref st);
        a = a * 31 + 84;
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[8].Go(c2, b); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        try
        {
            b ^= a + 49;
            if ((a & 3) != 3)
            {
                H.ThrowThrough(a);
            }
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                try
                {
                    await H.Inline(); st = 1;
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((b & 3) == 2)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    if ((b & 7) == 7)
                    {
                        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
                    }
                    a ^= H.Code(e4);
                }
                a += c.Arr.Length * 65;
                try
                {
                    H.Move(); H.Moved(ref st);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((b & 7) == 7)
                    {
                        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
                    }
                    a = H.CatchInside(a + 40);
                    a += c.Arr.Length * 66;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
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
            finally
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    b ^= a + 63;
                    H.Move(); H.Moved(ref st);
                }
            }
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            a = a * 31 + 95;
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S22(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m22";
        c.X += a + 69;
        H.Move();
        a = a * 31 + 84;
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[8].GoS(c2, b))); c.X ^= c2.X;
        }
        try
        {
            b ^= a + 49;
            if ((a & 3) != 3)
            {
                H.ThrowThrough(a);
            }
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                try
                {
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    if ((b & 3) == 2)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    if ((b & 7) == 7)
                    {
                        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
                    }
                    a ^= H.Code(e4);
                }
                a += c.Arr.Length * 65;
                try
                {
                    H.Move();
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    if ((b & 7) == 7)
                    {
                        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
                    }
                    a = H.CatchInside(a + 40);
                    a += c.Arr.Length * 66;
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    H.Move();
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
            finally
            {
                for (int i1 = 0; i1 < 3; i1++)
                {
                    b ^= a + 63;
                    H.Move();
                }
            }
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a = a * 31 + 95;
            a ^= H.Code(e2);
        }
        H.Move();
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<int> A23(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m23"; int st = 0;
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        await Task.Yield(); st = 1;
        try
        {
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    a /= a - a;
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
                    if ((b & 7) == 5)
                    {
                        H.Hit(st); return a ^ b;
                    }
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
                throw new E2(a + 1);
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                await Task.Yield(); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    c.O = s + "52"; s = c.O + "o";
                    if ((b & 3) == 2)
                    {
                        throw;
                    }
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
                finally
                {
                    await Task.Yield(); st = 1;
                }
                c.O = s + "48"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a = H.CatchInside(a + 45);
                    H.ThrowThrough(a);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                }
                a += int.Parse("x");
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((b & 7) == 1)
                {
                    H.Hit(st); return a ^ b;
                }
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    c.O = null; s = c.O.ToString();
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
                    if ((a & 1) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                }
                H.Move(); H.Moved(ref st);
            }
            a = a * 31 + 1;
            try
            {
                H.Move(); H.Moved(ref st);
                if ((a & 3) != 1)
                {
                    H.Throw(a);
                }
            }
            finally
            {
                s = H.Mix(s, H.Show(await Slot.T[4].Go(c, b))); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    {
                        var c2 = new Ctx { X = c.X }; var t = Slot.T[9].Go(c2, b + 3); H.Move(); H.Moved(ref st);
                        s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                    }
                    if ((a & 7) == 0)
                    {
                        throw new E1(b);
                    }
                    if ((a & 3) != 2)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a = H.CatchInside(a + 55);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 3) == 1)
            {
                s = (string)(object)c;
            }
            if ((a & 3) == 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
            a ^= H.Code(e2);
        }
        finally
        {
            await Task.Yield(); st = 1;
            H.Move(); H.Moved(ref st);
            a = H.CatchInside(a + 35);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S23(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m23";
        H.Move();
        try
        {
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                }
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
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    if ((b & 7) == 5)
                    {
                        return a ^ b;
                    }
                    a ^= H.Code(e4);
                }
                H.Move();
                throw new E2(a + 1);
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                try
                {
                    H.Move();
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    c.O = s + "52"; s = c.O + "o";
                    if ((b & 3) == 2)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                }
                c.O = s + "48"; s = c.O + "o";
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                try
                {
                    H.Move();
                    a = H.CatchInside(a + 45);
                    H.ThrowThrough(a);
                }
                finally
                {
                    H.Move();
                    H.Move();
                    H.Move();
                }
                a += int.Parse("x");
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                if ((b & 7) == 1)
                {
                    return a ^ b;
                }
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move();
                    c.O = null; s = c.O.ToString();
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    if ((a & 1) == 1)
                    {
                        H.ThrowThrough(a);
                    }
                }
                H.Move();
            }
            a = a * 31 + 1;
            try
            {
                H.Move();
                if ((a & 3) != 1)
                {
                    H.Throw(a);
                }
            }
            finally
            {
                s = H.Mix(s, H.Show(Slot.T[4].GoS(c, b)));
                try
                {
                    H.Move();
                    {
                        var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[9].GoS(c2, b + 3))); c.X ^= c2.X;
                    }
                    if ((a & 7) == 0)
                    {
                        throw new E1(b);
                    }
                    if ((a & 3) != 2)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a = H.CatchInside(a + 55);
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((a & 3) == 1)
            {
                s = (string)(object)c;
            }
            if ((a & 3) == 0)
            {
                a += c.Arr[(b & 7) + 3];
            }
            a ^= H.Code(e2);
        }
        finally
        {
            H.Move();
            a = H.CatchInside(a + 35);
        }
        H.Move();
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<string> A32(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m32"; int st = 0;
        await H.Inline(); st = 1;
        H.Move(); H.Moved(ref st);
        await Task.Yield(); st = 1;
        H.Move(); H.Moved(ref st);
        H.Move(); H.Moved(ref st);
        try
        {
            await Task.Yield(); st = 1;
            if ((b & 7) == 0)
            {
                H.Hit(st); return H.Mix(s, a + "," + b);
            }
        }
        finally
        {
            b ^= a + 68;
            a = H.CatchInside(a + 67);
            try
            {
                if ((a & 7) == 0)
                {
                    throw new E2(a + 1);
                }
                {
                    var c2 = new Ctx { X = c.X }; var t = Slot.T[24].Go(c2, c.X + b); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                H.Throw(a);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                s = H.Mix(s, a + "47");
                c.O = s + "97"; s = c.O + "o";
                a = H.CatchInside(a + 25);
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move(); H.Moved(ref st);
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
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 1) == 0)
                {
                    s = (string)(object)c;
                }
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string S32(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m32";
        H.Move();
        H.Move();
        H.Move();
        try
        {
            if ((b & 7) == 0)
            {
                return H.Mix(s, a + "," + b);
            }
        }
        finally
        {
            b ^= a + 68;
            a = H.CatchInside(a + 67);
            try
            {
                if ((a & 7) == 0)
                {
                    throw new E2(a + 1);
                }
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[24].GoS(c2, c.X + b))); c.X ^= c2.X;
                }
                H.Throw(a);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                s = H.Mix(s, a + "47");
                c.O = s + "97"; s = c.O + "o";
                a = H.CatchInside(a + 25);
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    H.Move();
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
                    H.Move();
                    a ^= H.Code(e4);
                }
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                }
                if ((a & 1) == 0)
                {
                    s = (string)(object)c;
                }
            }
        }
        H.Move();
        return H.Mix(s, a + "," + b);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<T> A33<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m33"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            try
            {
                try
                {
                    a = a * 31 + 70;
                    s = H.Mix(s, H.Show(await Slot.T[30].Go(c, a).ConfigureAwait(false))); st = 1;
                    H.ThrowThrough(a);
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                    a = H.CatchInside(a + 79);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        throw new E1(b);
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                await Task.Yield(); st = 1;
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                H.Caught(ref st); a += e3.V;
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    a = H.CatchInside(a + 68);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            finally
            {
                await Task.Yield(); st = 1;
            }
            b ^= a + 38;
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            try
            {
                for (int i2 = 0; i2 < 3; i2++)
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                }
                try
                {
                    s = H.Mix(s, H.Show(await Q.A21(c, s.Length + a, (s, a)))); st = 1;
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    c.O = s + "97"; s = c.O + "o";
                    c.O = s + "90"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                if ((a & 7) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                H.ThrowThrough(a);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                a += c.Arr.Length * 42;
                a ^= H.Code(e3);
            }
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        for (int i3 = 0; i3 < 2; i3++)
        {
            try
            {
                if ((a & 1) == 0)
                {
                    throw new E2(a + 1);
                }
                H.Move(); H.Moved(ref st);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a /= a - a;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                try
                {
                    await Task.Yield(); st = 1;
                    if ((a & 1) == 0)
                    {
                        H.Throw(a);
                    }
                    if ((b & 7) == 0)
                    {
                        H.Hit(st); return x;
                    }
                    s = (string)(object)c;
                }
                finally
                {
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    if ((a & 7) == 0)
                    {
                        throw new E2(a + 1);
                    }
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 1)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    c.X += a + 21;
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
                await Task.Yield(); st = 1;
                s = H.Mix(s, a + "49");
            }
        }
        if ((a & 1) == 0)
        {
            H.ThrowThrough(a);
        }
        if ((a & 1) == 0)
        {
            throw new E1(b);
        }
        try
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                }
                try
                {
                    c.O = s + "66"; s = c.O + "o";
                    if ((a & 3) != 3)
                    {
                        throw new E1(b);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    H.Caught(ref st); a += e4.V;
                    if ((a & 3) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 2)
                    {
                        H.Throw(a);
                    }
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
                    c.O = s + "17"; s = c.O + "o";
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
            }
            if ((b & 7) == 4)
            {
                H.Hit(st); return x;
            }
            throw new E1(b);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    throw new E1(b);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    c.O = s + "7"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                c.O = s + "34"; s = c.O + "o";
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 0)
                    {
                        throw new E1(b);
                    }
                    if ((a & 7) == 0)
                    {
                        throw new E1(b);
                    }
                    if ((a & 3) != 0)
                    {
                        H.ThrowThrough(a);
                    }
                }
                finally
                {
                    H.Move(); H.Moved(ref st);
                    await H.Inline(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
            }
            for (int i6 = 0; i6 < 2; i6++)
            {
                try
                {
                    a = a * 31 + 18;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    s = H.Mix(s, a + "59");
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        throw new E1(b);
                    }
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                if ((a & 3) == 0)
                {
                    a /= a - a;
                }
                await Task.Yield(); st = 1;
            }
            try
            {
                if ((a & 3) == 0)
                {
                    H.Throw(a);
                }
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    a += c.Arr.Length * 95;
                    a += c.Arr.Length * 81;
                    s = H.Mix(s, a + "47");
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                finally
                {
                    a += c.Arr.Length * 7;
                    H.Move(); H.Moved(ref st);
                }
                a = H.CatchInside(a + 4);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                try
                {
                    if ((a & 1) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a = a * 31 + 70;
                    a += int.Parse("x");
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    c.X += a + 3;
                    a += c.Arr.Length * 19;
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
            }
        }
        H.Hit(st); return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static T S33<T>(Ctx c, int v, T x)
    {
        int a = v, b = c.X; string s = "m33";
        try
        {
            try
            {
                try
                {
                    a = a * 31 + 70;
                    s = H.Mix(s, H.Show(Slot.T[30].GoS(c, a)));
                    H.ThrowThrough(a);
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    H.Move();
                    a = H.CatchInside(a + 79);
                    a ^= H.Code(e4);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        throw new E1(b);
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3) when (H.Filter(e3.V, 3))
            {
                a += e3.V;
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                    a = H.CatchInside(a + 68);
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
            finally
            {
            }
            b ^= a + 38;
            H.ThrowDeep(b, 3);
        }
        catch (E1 e2)
        {
            a += e2.V;
            try
            {
                for (int i2 = 0; i2 < 3; i2++)
                {
                }
                try
                {
                    s = H.Mix(s, H.Show(Q.S21(c, s.Length + a, (s, a))));
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    c.O = s + "97"; s = c.O + "o";
                    c.O = s + "90"; s = c.O + "o";
                    H.Move();
                    a ^= H.Code(e4);
                }
                if ((a & 7) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                H.ThrowThrough(a);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                a += c.Arr.Length * 42;
                a ^= H.Code(e3);
            }
            H.Move();
            a ^= H.Code(e2);
        }
        for (int i3 = 0; i3 < 2; i3++)
        {
            try
            {
                if ((a & 1) == 0)
                {
                    throw new E2(a + 1);
                }
                H.Move();
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    if ((a & 1) == 1)
                    {
                        throw new E1(b);
                    }
                    H.Move();
                    H.Move();
                    a /= a - a;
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
                    if ((a & 1) == 0)
                    {
                        H.Throw(a);
                    }
                    if ((b & 7) == 0)
                    {
                        return x;
                    }
                    s = (string)(object)c;
                }
                finally
                {
                    if ((a & 7) == 0)
                    {
                        throw new E2(a + 1);
                    }
                }
                try
                {
                    H.Move();
                    H.Move();
                    H.Move();
                    if ((a & 3) != 1)
                    {
                        s = (string)(object)c;
                    }
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    c.X += a + 21;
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
                s = H.Mix(s, a + "49");
            }
        }
        if ((a & 1) == 0)
        {
            H.ThrowThrough(a);
        }
        if ((a & 1) == 0)
        {
            throw new E1(b);
        }
        try
        {
            for (int i4 = 0; i4 < 2; i4++)
            {
                try
                {
                    H.Move();
                }
                finally
                {
                    H.Move();
                }
                try
                {
                    c.O = s + "66"; s = c.O + "o";
                    if ((a & 3) != 3)
                    {
                        throw new E1(b);
                    }
                }
                catch (E1 e4) when (H.Filter(e4.V, 2))
                {
                    a += e4.V;
                    if ((a & 3) == 1)
                    {
                        s = (string)(object)c;
                    }
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                }
                try
                {
                    H.Move();
                    if ((a & 3) != 2)
                    {
                        H.Throw(a);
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
                    c.O = s + "17"; s = c.O + "o";
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
            if ((b & 7) == 4)
            {
                return x;
            }
            throw new E1(b);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        finally
        {
            for (int i5 = 0; i5 < 2; i5++)
            {
                try
                {
                    H.Move();
                    throw new E1(b);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    c.O = s + "7"; s = c.O + "o";
                    a ^= H.Code(e4);
                }
                finally
                {
                    H.Move();
                    H.Move();
                }
                c.O = s + "34"; s = c.O + "o";
                try
                {
                    H.Move();
                    if ((a & 3) == 0)
                    {
                        throw new E1(b);
                    }
                    if ((a & 7) == 0)
                    {
                        throw new E1(b);
                    }
                    if ((a & 3) != 0)
                    {
                        H.ThrowThrough(a);
                    }
                }
                finally
                {
                    H.Move();
                    H.Move();
                }
            }
            for (int i6 = 0; i6 < 2; i6++)
            {
                try
                {
                    a = a * 31 + 18;
                    s = H.Mix(s, a + "59");
                    H.ThrowThrough(a);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 3) == 1)
                    {
                        throw new E1(b);
                    }
                    H.Move();
                    a ^= H.Code(e4);
                }
                if ((a & 3) == 0)
                {
                    a /= a - a;
                }
            }
            try
            {
                if ((a & 3) == 0)
                {
                    H.Throw(a);
                }
                c.O = null; s = c.O.ToString();
            }
            catch (E1 e3)
            {
                a += e3.V;
                try
                {
                    a += c.Arr.Length * 95;
                    a += c.Arr.Length * 81;
                    s = H.Mix(s, a + "47");
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
                finally
                {
                    a += c.Arr.Length * 7;
                    H.Move();
                }
                a = H.CatchInside(a + 4);
                H.Move();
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
                try
                {
                    if ((a & 1) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    a = a * 31 + 70;
                    a += int.Parse("x");
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    c.X += a + 3;
                    a += c.Arr.Length * 19;
                    a ^= H.Code(e4);
                }
            }
        }
        return x;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<int[]> A34(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m34"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        try
        {
            a = H.CatchInside(a + 98);
            if ((a & 3) != 1)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 3) == 0)
            {
                H.ThrowDeep(b, 3);
            }
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                s = H.Mix(s, H.Show(await Slot.T[24].Go(c, s.Length + a))); st = 1;
                s = H.Mix(s, H.Show(await Q.A20(c, a ^ b))); st = 1;
                a += c.Arr[(b & 7) + 3];
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                try
                {
                    H.Move(); H.Moved(ref st);
                    a /= a - a;
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "50");
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.X += a + 76;
                    H.Move(); H.Moved(ref st);
                }
                if ((a & 3) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            await Task.Yield(); st = 1;
            if ((a & 7) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            a += c.Arr.Length * 75;
            a /= a - a;
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            for (int i2 = 0; i2 < 2; i2++)
            {
                a += c.Arr.Length * 20;
                try
                {
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    throw new E2(a + 1);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    c.X += a + 75;
                    a ^= H.Code(e4);
                }
                if ((b & 7) == 7)
                {
                    H.Hit(st); return new[] { a, b, s.Length };
                }
            }
            a ^= H.Code(e2);
        }
        try
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                H.Move(); H.Moved(ref st);
                if ((b & 7) == 7)
                {
                    H.Hit(st); return new[] { a, b, s.Length };
                }
            }
            s = (string)(object)c;
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            c.X += a + 19;
            await Task.Yield(); st = 1;
            if ((b & 3) == 1)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        try
        {
            a = a * 31 + 28;
        }
        finally
        {
            try
            {
                await H.Inline(); st = 1;
                for (int i4 = 0; i4 < 2; i4++)
                {
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                }
                throw new E1(b);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                for (int i5 = 0; i5 < 2; i5++)
                {
                    if ((a & 3) == 0)
                    {
                        s = (string)(object)c;
                    }
                }
                a ^= H.Code(e3);
            }
            for (int i6 = 0; i6 < 3; i6++)
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    c.X += a + 61;
                    H.Move(); H.Moved(ref st);
                    H.Throw(a);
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
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, a + "25");
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Throw(a);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
            }
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int[] S34(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m34";
        try
        {
            a = H.CatchInside(a + 98);
            if ((a & 3) != 1)
            {
                c.O = null; s = c.O.ToString();
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((a & 3) == 0)
            {
                H.ThrowDeep(b, 3);
            }
            try
            {
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                    H.Move();
                }
                s = H.Mix(s, H.Show(Slot.T[24].GoS(c, s.Length + a)));
                s = H.Mix(s, H.Show(Q.S20(c, a ^ b)));
                a += c.Arr[(b & 7) + 3];
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                try
                {
                    H.Move();
                    a /= a - a;
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    H.Move();
                    s = H.Mix(s, a + "50");
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.X += a + 76;
                    H.Move();
                }
                if ((a & 3) == 0)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                H.Move();
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        try
        {
            if ((a & 7) == 1)
            {
                c.O = null; s = c.O.ToString();
            }
            a += c.Arr.Length * 75;
            a /= a - a;
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            for (int i2 = 0; i2 < 2; i2++)
            {
                a += c.Arr.Length * 20;
                try
                {
                    H.Move();
                    if ((a & 3) == 0)
                    {
                        c.O = null; s = c.O.ToString();
                    }
                    throw new E2(a + 1);
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    c.X += a + 75;
                    a ^= H.Code(e4);
                }
                if ((b & 7) == 7)
                {
                    return new[] { a, b, s.Length };
                }
            }
            a ^= H.Code(e2);
        }
        try
        {
            for (int i3 = 0; i3 < 2; i3++)
            {
                H.Move();
                if ((b & 7) == 7)
                {
                    return new[] { a, b, s.Length };
                }
            }
            s = (string)(object)c;
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            c.X += a + 19;
            if ((b & 3) == 1)
            {
                throw;
            }
            a ^= H.Code(e2);
        }
        H.Move();
        try
        {
            a = a * 31 + 28;
        }
        finally
        {
            try
            {
                for (int i4 = 0; i4 < 2; i4++)
                {
                    H.Move();
                    H.Move();
                }
                throw new E1(b);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                for (int i5 = 0; i5 < 2; i5++)
                {
                    if ((a & 3) == 0)
                    {
                        s = (string)(object)c;
                    }
                }
                a ^= H.Code(e3);
            }
            for (int i6 = 0; i6 < 3; i6++)
            {
                try
                {
                    H.Move();
                    c.X += a + 61;
                    H.Move();
                    H.Throw(a);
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
                    H.Move();
                    s = H.Mix(s, a + "25");
                    H.Move();
                    a ^= H.Code(e4);
                }
                try
                {
                    H.Move();
                    H.Throw(a);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    H.Move();
                    a ^= H.Code(e4);
                }
            }
        }
        H.Move();
        return new[] { a, b, s.Length };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async ValueTask<int> A35(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m35"; int st = 0;
        await Task.Yield(); st = 1;
        if ((b & 7) == 1)
        {
            H.Hit(st); return a ^ b;
        }
        c.X += a + 46;
        try
        {
            H.Move(); H.Moved(ref st);
            if ((b & 7) == 2)
            {
                H.Hit(st); return a ^ b;
            }
            await Task.Yield(); st = 1;
            if ((a & 3) != 2)
            {
                a += c.Null[1];
            }
        }
        finally
        {
            c.X += a + 17;
            try
            {
                a = a * 31 + 53;
                c.O = s + "50"; s = c.O + "o";
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                s = H.Mix(s, H.Show(await Slot.T[25].Go(c, b + 3))); st = 1;
                await Task.Yield(); st = 1;
                b ^= a + 6;
                a ^= H.Code(e3);
            }
        }
        try
        {
            if ((a & 1) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            try
            {
                await Task.Yield(); st = 1;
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
                    a = H.CatchInside(a + 24);
                    H.Throw(a);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    b ^= a + 96;
                    a += c.Arr.Length * 55;
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
                s = H.Mix(s, H.Show(await Slot.T[28].Go(c, b))); st = 1;
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 7) == 1)
            {
                H.Throw(a);
            }
            for (int i1 = 0; i1 < 3; i1++)
            {
                await Task.Yield(); st = 1;
                a = a * 31 + 70;
                c.O = s + "8"; s = c.O + "o";
            }
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((a & 7) == 1)
            {
                H.ThrowThrough(a);
            }
            a ^= H.Code(e2);
        }
        H.Hit(st); return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int S35(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m35";
        if ((b & 7) == 1)
        {
            return a ^ b;
        }
        c.X += a + 46;
        try
        {
            H.Move();
            if ((b & 7) == 2)
            {
                return a ^ b;
            }
            if ((a & 3) != 2)
            {
                a += c.Null[1];
            }
        }
        finally
        {
            c.X += a + 17;
            try
            {
                a = a * 31 + 53;
                c.O = s + "50"; s = c.O + "o";
                a += int.Parse("x");
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                s = H.Mix(s, H.Show(Slot.T[25].GoS(c, b + 3)));
                b ^= a + 6;
                a ^= H.Code(e3);
            }
        }
        try
        {
            if ((a & 1) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            try
            {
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
                    a = H.CatchInside(a + 24);
                    H.Throw(a);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    a += H.Code(e4);
                    b ^= a + 96;
                    a += c.Arr.Length * 55;
                    H.Move();
                    a ^= H.Code(e4);
                }
                s = H.Mix(s, H.Show(Slot.T[28].GoS(c, b)));
                a ^= H.Code(e3);
            }
            catch (Exception e3)
            {
                a += H.Code(e3);
                H.Move();
                a ^= H.Code(e3);
            }
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            if ((a & 7) == 1)
            {
                H.Throw(a);
            }
            for (int i1 = 0; i1 < 3; i1++)
            {
                a = a * 31 + 70;
                c.O = s + "8"; s = c.O + "o";
            }
            H.Move();
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((a & 7) == 1)
            {
                H.ThrowThrough(a);
            }
            a ^= H.Code(e2);
        }
        return a ^ b;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Guid> A36(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m36"; int st = 0;
        await Task.Yield(); st = 1;
        await Task.Yield(); st = 1;
        try
        {
            a += c.Arr.Length * 83;
            if ((a & 3) != 1)
            {
                a += int.Parse("x");
            }
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            if ((b & 7) == 5)
            {
                H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
            }
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        finally
        {
            b ^= a + 79;
            H.Move(); H.Moved(ref st);
        }
        if ((b & 7) == 5)
        {
            H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
        }
        b ^= a + 47;
        try
        {
            s = H.Mix(s, a + "19");
            a = H.CatchInside(a + 34);
            H.Move(); H.Moved(ref st);
            throw new E2(a + 1);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            H.Caught(ref st); a += H.Code(e2);
            try
            {
                try
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    throw new E1(b);
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    H.Caught(ref st); a += e4.V;
                    c.X += a + 4;
                    H.Move(); H.Moved(ref st);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    s = H.Mix(s, H.Show(await Slot.T[10].Go(c, b + 3).ConfigureAwait(false))); st = 1;
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move(); H.Moved(ref st);
                    b ^= a + 57;
                }
                if ((a & 3) != 0)
                {
                    H.Throw(a);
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
                c.O = s + "51"; s = c.O + "o";
                H.Move(); H.Moved(ref st);
                a += c.Arr.Length * 90;
                a ^= H.Code(e3);
            }
            finally
            {
                {
                    var c2 = new Ctx { X = c.X }; var t = Slot.T[30].Go(c2, s.Length + a); H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    a = H.CatchInside(a + 84);
                }
                b ^= a + 49;
            }
            try
            {
                await H.Inline(); st = 1;
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.ThrowDeep(b, 3);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    if ((b & 3) == 3)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
            }
            catch (Exception e3)
            {
                H.Caught(ref st); a += H.Code(e3);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            a ^= H.Code(e2);
        }
        H.Hit(st); return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Guid S36(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m36";
        try
        {
            a += c.Arr.Length * 83;
            if ((a & 3) != 1)
            {
                a += int.Parse("x");
            }
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            if ((b & 7) == 5)
            {
                return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            b ^= a + 79;
            H.Move();
        }
        if ((b & 7) == 5)
        {
            return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
        }
        b ^= a + 47;
        try
        {
            s = H.Mix(s, a + "19");
            a = H.CatchInside(a + 34);
            H.Move();
            throw new E2(a + 1);
        }
        catch (Exception e2) when (H.Filter(a, 2))
        {
            a += H.Code(e2);
            try
            {
                try
                {
                    H.Move();
                    throw new E1(b);
                }
                catch (E1 e4) when (H.Filter(e4.V, 3))
                {
                    a += e4.V;
                    c.X += a + 4;
                    H.Move();
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    s = H.Mix(s, H.Show(Slot.T[10].GoS(c, b + 3)));
                    H.Move();
                    a ^= H.Code(e4);
                }
                for (int i1 = 0; i1 < 2; i1++)
                {
                    H.Move();
                    b ^= a + 57;
                }
                if ((a & 3) != 0)
                {
                    H.Throw(a);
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
                c.O = s + "51"; s = c.O + "o";
                H.Move();
                a += c.Arr.Length * 90;
                a ^= H.Code(e3);
            }
            finally
            {
                {
                    var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[30].GoS(c2, s.Length + a))); c.X ^= c2.X;
                }
                for (int i2 = 0; i2 < 2; i2++)
                {
                    a = H.CatchInside(a + 84);
                }
                b ^= a + 49;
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
                    if ((b & 3) == 3)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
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
        return new Guid(b, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<decimal> A37(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m37"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        for (int i1 = 0; i1 < 2; i1++)
        {
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                }
                catch (Exception e4) when (H.Filter(a, 3))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await H.Inline(); st = 1;
                    if ((b & 3) == 0)
                    {
                        throw;
                    }
                    a ^= H.Code(e4);
                }
                try
                {
                    if ((b & 7) == 1)
                    {
                        H.Hit(st); return a * 1.5m;
                    }
                    if ((a & 3) != 3)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    a ^= H.Code(e4);
                }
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
                H.Move(); H.Moved(ref st);
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move(); H.Moved(ref st);
                await Task.Yield(); st = 1;
                await H.Inline(); st = 1;
            }
        }
        try
        {
            {
                var c2 = new Ctx { X = c.X }; var t = Slot.T[27].Go(c2, s.Length + a); H.Move(); H.Moved(ref st);
                s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
            }
            c.O = null; s = c.O.ToString();
        }
        finally
        {
            a = H.CatchInside(a + 28);
            a += c.Arr.Length * 82;
            await Task.Yield(); st = 1;
        }
        c.X += a + 20;
        s = H.Mix(s, H.Show(await Q.A13(c, (a & 255) + v))); st = 1;
        try
        {
            try
            {
                if ((a & 3) == 1)
                {
                    H.Throw(a);
                }
                await H.Inline(); st = 1;
                H.Move(); H.Moved(ref st);
                throw new E2(a + 1);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                H.Caught(ref st); a += e3.V;
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    await Task.Yield(); st = 1;
                }
                finally
                {
                    a += c.Arr.Length * 73;
                }
                if ((a & 3) == 1)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                H.Caught(ref st); a += H.Code(e3);
                if ((b & 3) == 0)
                {
                    throw;
                }
                H.Move(); H.Moved(ref st);
                await Task.Yield(); st = 1;
                a ^= H.Code(e3);
            }
            if ((a & 1) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            if ((a & 7) == 0)
            {
                H.ThrowThrough(a);
            }
            a /= a - a;
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            H.Caught(ref st); a += e2.V;
            await H.Inline(); st = 1;
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            a = H.CatchInside(a + 88);
            if ((a & 7) == 0)
            {
                H.Throw(a);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 1) == 1)
            {
                throw new E1(b);
            }
            if ((a & 1) == 0)
            {
                s = (string)(object)c;
            }
            H.Move(); H.Moved(ref st);
        }
        H.Hit(st); return a * 1.5m;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static decimal S37(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m37";
        for (int i1 = 0; i1 < 2; i1++)
        {
            try
            {
                try
                {
                    H.Move();
                }
                catch (Exception e4) when (H.Filter(a, 3))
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
                    if ((b & 7) == 1)
                    {
                        return a * 1.5m;
                    }
                    if ((a & 3) != 3)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    if ((a & 1) == 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                    H.Move();
                    H.Move();
                    a ^= H.Code(e4);
                }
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
                H.Move();
                a ^= H.Code(e3);
            }
            finally
            {
                H.Move();
            }
        }
        try
        {
            {
                var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[27].GoS(c2, s.Length + a))); c.X ^= c2.X;
            }
            c.O = null; s = c.O.ToString();
        }
        finally
        {
            a = H.CatchInside(a + 28);
            a += c.Arr.Length * 82;
        }
        c.X += a + 20;
        s = H.Mix(s, H.Show(Q.S13(c, (a & 255) + v)));
        try
        {
            try
            {
                if ((a & 3) == 1)
                {
                    H.Throw(a);
                }
                H.Move();
                throw new E2(a + 1);
            }
            catch (E1 e3) when (H.Filter(e3.V, 2))
            {
                a += e3.V;
                try
                {
                    H.Move();
                    H.Move();
                }
                finally
                {
                    a += c.Arr.Length * 73;
                }
                if ((a & 3) == 1)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 3))
            {
                a += H.Code(e3);
                if ((b & 3) == 0)
                {
                    throw;
                }
                H.Move();
                a ^= H.Code(e3);
            }
            if ((a & 1) == 1)
            {
                H.ThrowDeep(b, 3);
            }
            if ((a & 7) == 0)
            {
                H.ThrowThrough(a);
            }
            a /= a - a;
        }
        catch (E1 e2) when (H.Filter(e2.V, 2))
        {
            a += e2.V;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            a = H.CatchInside(a + 88);
            if ((a & 7) == 0)
            {
                H.Throw(a);
            }
            a ^= H.Code(e2);
        }
        finally
        {
            if ((a & 1) == 1)
            {
                throw new E1(b);
            }
            if ((a & 1) == 0)
            {
                s = (string)(object)c;
            }
            H.Move();
        }
        return a * 1.5m;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Big> A38(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m38"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        b ^= a + 86;
        try
        {
            try
            {
                try
                {
                    H.Move(); H.Moved(ref st);
                    H.Move(); H.Moved(ref st);
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    a ^= H.Code(e4);
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    H.Move(); H.Moved(ref st);
                    s = H.Mix(s, H.Show(await Slot.T[24].Go(c, a))); st = 1;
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
                s = H.Mix(s, H.Show(await Slot.T[30].Go(c, b + 3).ConfigureAwait(false))); st = 1;
                if ((b & 3) == 0)
                {
                    throw;
                }
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                H.Caught(ref st); a += H.Code(e3);
                await Task.Yield(); st = 1;
                H.Move(); H.Moved(ref st);
                H.Move(); H.Moved(ref st);
                a ^= H.Code(e3);
            }
            await Task.Yield(); st = 1;
            a /= a - a;
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 7) == 0)
            {
                H.ThrowThrough(a);
            }
            try
            {
                try
                {
                    await Task.Yield(); st = 1;
                    H.Move(); H.Moved(ref st);
                    if ((a & 1) == 0)
                    {
                        a += c.Null[1];
                    }
                    if ((a & 3) != 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    H.Caught(ref st); a += H.Code(e4);
                    await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
                    await Task.Yield(); st = 1;
                    a ^= H.Code(e4);
                }
                H.Move(); H.Moved(ref st);
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3)
            {
                H.Caught(ref st); a += e3.V;
                s = H.Mix(s, a + "48");
                if ((a & 7) == 1)
                {
                    H.ThrowThrough(a);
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
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            await H.Inline(); st = 1;
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        try
        {
            a = a * 31 + 51;
            for (int i1 = 0; i1 < 3; i1++)
            {
                H.Move(); H.Moved(ref st);
                await Task.Yield(); st = 1;
                a += c.Arr.Length * 63;
            }
            await Task.Yield(); st = 1;
            a += c.Null[1];
        }
        catch (E1 e2)
        {
            H.Caught(ref st); a += e2.V;
            if ((a & 1) == 1)
            {
                a /= a - a;
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Hit(st); return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Big S38(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m38";
        b ^= a + 86;
        try
        {
            try
            {
                try
                {
                    H.Move();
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
                    s = H.Mix(s, H.Show(Slot.T[24].GoS(c, a)));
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
                s = H.Mix(s, H.Show(Slot.T[30].GoS(c, b + 3)));
                if ((b & 3) == 0)
                {
                    throw;
                }
                if ((a & 1) == 1)
                {
                    throw new E2(a + 1);
                }
                a ^= H.Code(e3);
            }
            catch (Exception e3) when (H.Filter(a, 2))
            {
                a += H.Code(e3);
                H.Move();
                H.Move();
                a ^= H.Code(e3);
            }
            a /= a - a;
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((a & 7) == 0)
            {
                H.ThrowThrough(a);
            }
            try
            {
                try
                {
                    H.Move();
                    if ((a & 1) == 0)
                    {
                        a += c.Null[1];
                    }
                    if ((a & 3) != 1)
                    {
                        a += c.Arr[(b & 7) + 3];
                    }
                }
                catch (Exception e4) when (H.Filter(a, 2))
                {
                    a += H.Code(e4);
                    a ^= H.Code(e4);
                }
                H.Move();
                if ((a & 3) == 0)
                {
                    throw new E2(a + 1);
                }
                H.ThrowDeep(b, 3);
            }
            catch (E1 e3)
            {
                a += e3.V;
                s = H.Mix(s, a + "48");
                if ((a & 7) == 1)
                {
                    H.ThrowThrough(a);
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
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            H.Move();
            a ^= H.Code(e2);
        }
        try
        {
            a = a * 31 + 51;
            for (int i1 = 0; i1 < 3; i1++)
            {
                H.Move();
                a += c.Arr.Length * 63;
            }
            a += c.Null[1];
        }
        catch (E1 e2)
        {
            a += e2.V;
            if ((a & 1) == 1)
            {
                a /= a - a;
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            H.Move();
            a ^= H.Code(e2);
        }
        return new Big { A = s, B = a, C = b, D = new Guid(a, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10), E = H.Mix(s, "e") };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Pair<string>> A39(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m39"; int st = 0;
        await Task.Run(() => H.Move()).ConfigureAwait(false); st = 1;
        H.Move(); H.Moved(ref st);
        if ((a & 1) == 0)
        {
            a /= a - a;
        }
        for (int i1 = 0; i1 < 3; i1++)
        {
            H.Move(); H.Moved(ref st);
            try
            {
                if ((a & 1) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                if ((a & 7) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                a += int.Parse("x");
            }
            finally
            {
                a += c.Arr.Length * 63;
            }
        }
        {
            var c2 = new Ctx { X = c.X }; var t = Slot.T[28].Go(c2, b + 3); H.Move(); H.Moved(ref st);
            s = H.Mix(s, H.Show(await t)); st = 1; c.X ^= c2.X;
        }
        try
        {
            await Task.Yield(); st = 1;
            H.Move(); H.Moved(ref st);
            for (int i2 = 0; i2 < 2; i2++)
            {
                try
                {
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                    if ((b & 7) == 1)
                    {
                        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) != 1)
                    {
                        throw new E1(b);
                    }
                }
                catch (Exception e4)
                {
                    H.Caught(ref st); a += H.Code(e4);
                    a = a * 31 + 96;
                    H.Move(); H.Moved(ref st);
                    if ((a & 3) == 0)
                    {
                        s = (string)(object)c;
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
                    if ((b & 7) == 7)
                    {
                        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                    H.Move(); H.Moved(ref st);
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    H.Caught(ref st); a += e4.V;
                    H.Move(); H.Moved(ref st);
                    a = a * 31 + 8;
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.X += a + 15;
                }
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            H.Caught(ref st); a += e2.V;
            for (int i3 = 0; i3 < 2; i3++)
            {
                if ((b & 7) == 2)
                {
                    H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
                }
            }
            await Task.Yield(); st = 1;
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            H.Caught(ref st); a += H.Code(e2);
            s = H.Mix(s, H.Show(await Slot.T[3].Go(c, a ^ b))); st = 1;
            if ((b & 3) == 3)
            {
                throw;
            }
            H.Move(); H.Moved(ref st);
            a ^= H.Code(e2);
        }
        H.Move(); H.Moved(ref st);
        H.Hit(st); return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Pair<string> S39(Ctx c, int v)
    {
        int a = v, b = c.X; string s = "m39";
        H.Move();
        if ((a & 1) == 0)
        {
            a /= a - a;
        }
        for (int i1 = 0; i1 < 3; i1++)
        {
            H.Move();
            try
            {
                if ((a & 1) == 1)
                {
                    a += c.Arr[(b & 7) + 3];
                }
                if ((a & 7) == 0)
                {
                    c.O = null; s = c.O.ToString();
                }
                a += int.Parse("x");
            }
            finally
            {
                a += c.Arr.Length * 63;
            }
        }
        {
            var c2 = new Ctx { X = c.X }; s = H.Mix(s, H.Show(Slot.T[28].GoS(c2, b + 3))); c.X ^= c2.X;
        }
        try
        {
            H.Move();
            for (int i2 = 0; i2 < 2; i2++)
            {
                try
                {
                    if ((a & 1) == 1)
                    {
                        a += c.Null[1];
                    }
                    if ((b & 7) == 1)
                    {
                        return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                    H.Move();
                    if ((a & 3) != 1)
                    {
                        throw new E1(b);
                    }
                }
                catch (Exception e4)
                {
                    a += H.Code(e4);
                    a = a * 31 + 96;
                    H.Move();
                    if ((a & 3) == 0)
                    {
                        s = (string)(object)c;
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
                    if ((b & 7) == 7)
                    {
                        return new Pair<string> { A = H.Mix(s, "p"), B = b };
                    }
                    H.Move();
                    throw new E2(a + 1);
                }
                catch (E1 e4)
                {
                    a += e4.V;
                    H.Move();
                    a = a * 31 + 8;
                    a ^= H.Code(e4);
                }
                finally
                {
                    c.X += a + 15;
                }
            }
            a += c.Arr[(b & 7) + 3];
        }
        catch (E1 e2) when (H.Filter(e2.V, 3))
        {
            a += e2.V;
            for (int i3 = 0; i3 < 2; i3++)
            {
                if ((b & 7) == 2)
                {
                    return new Pair<string> { A = H.Mix(s, "p"), B = b };
                }
            }
            a ^= H.Code(e2);
        }
        catch (Exception e2)
        {
            a += H.Code(e2);
            s = H.Mix(s, H.Show(Slot.T[3].GoS(c, a ^ b)));
            if ((b & 3) == 3)
            {
                throw;
            }
            H.Move();
            a ^= H.Code(e2);
        }
        H.Move();
        return new Pair<string> { A = H.Mix(s, "p"), B = b };
    }
}
