using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Text;
struct S { public int X, Y; }
static class P {
  static long H; static int F0, F1;
  [MethodImpl(MethodImplOptions.NoInlining)] static long Call(long h) => h >> 3;
  static T[] Mk<T>(int n, Func<int, T> f) { var a = new T[n]; for (int i = 0; i < n; i++) a[i] = f(i); return a; }
  static long Sh(object o) => o switch { S s => s.X * 7L + s.Y, int[] x => x.Length, string x => x.Length, double d => (long)d, char ch => ch, byte by => by, _ => Convert.ToInt64(o) };
  static string Show<T>(IEnumerable<T> a) { long h = 0; foreach (T x in a) h = h * 131 + Sh(x); return h.ToString("x"); }
  [MethodImpl(MethodImplOptions.NoInlining)] static void M0(string a, string b, int n, int m)
  {
    long h = n;
    h += (long)a[m & 1];
    int i1 = 0; do
    {
      h = h * 31 + (long)a[a.Length + ~i1];
    } while (++i1 < (n & 15));
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M1(double[] a, double[] b, int n, int m)
  {
    long h = n;
    h = h * 31 + (long)a[a.Length - 1 - (n & 3) - (m & 1)];
    h = h * 31 + (long)a[a.Length - 1 - m];
    int i1 = 2; while (i1++ < n - 1)
    {
      if ((h & 3) != 1)
      {
        h = h * 31 + (long)b[(int)((uint)b.Length - 1u - (uint)i1)];
      }
      else h++;
      h = h * 31 + (long)a[i1];
      for (int i2 = 1; i2 < m; i2 += 1)
      {
        F1 -= i1;
        if (h % 5 != 0)
        {
          h = h * 31 + (long)a[a.Length - 1 - (i1 >> 1)];
        }
      }
      if ((h & 3) != 1)
      {
        h = h * 31 + (long)b[(b.Length >> 1) - i1];
      }
      else h++;
      if (F0 == 0)
      {
        h = h * 31 + (long)a[a.Length - 4 - i1];
      }
      if (h % 7 == 3) continue;
    }
    h += a.Length;
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M2(int[] a, int[] b, int n, int m)
  {
    long h = n;
    h += (long)a[m];
    int i1 = 0; while (i1++ < Math.Min(n, 9))
    {
      h = h * 31 + (long)a[a.Length - 3 - i1];
      h = h * 31 + (long)a[(a.Length >> 1) - i1];
      h += (long)a[i1];
      for (int i2 = 2; i2 < Math.Min(n, 9); i2 += 1)
      {
        h = h * 31 + (long)a[a.Length - 1 - i2];
      }
      if (h % 5 != 0)
      {
        a[(a.Length >> 1) - i1] += 3;
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M3(double[] a, double[] b, int n, int m)
  {
    long h = n;
    h = h * 31 + (long)a[a.Length - 1 - (m & 1)];
    for (int i1 = 2; i1 < 6; i1 += 1)
    {
      if (F0 == 0)
      {
        a[a.Length + ~i1] = (double)(h & 1023);
      }
      else h++;
      h = h * 31 + (long)a[a.Length - 1 - (i1 >> 1)];
      if (i1 != 3)
      {
        h = h * 31 + (long)a[a.Length - i1 - 1];
      }
      h = h * 31 + (long)a[a.Length - 2];
      if (h % 5 != 0)
      {
        a[i1] = (double)(h & 1023);
      }
      else h++;
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M4(byte[] a, S[] b, int n, int m)
  {
    long h = n;
    a[(a.Length >> 1) + (m & 1)] = (byte)(a[(a.Length >> 1) + (m & 1)] + 1);
    b[(int)((uint)b.Length - 1u - (uint)m)] = b[(b.Length >> 1) + m];
    for (int i1 = (n & 15); i1 > 0; i1 -= 1)
    {
      a[(a.Length >> 1) + i1] = (byte)(a[(a.Length >> 1) + i1] + 1);
      h = h * 31 + b[b.Length - i1 - 1].X + b[b.Length - i1 - 1].Y;
      if ((h & 3) != 1)
      {
        h = h * 31 + b[(b.Length >> 1) + i1].X + b[(b.Length >> 1) + i1].Y;
      }
      else h++;
      int i2 = 0; while (i2++ < n)
      {
        h = h * 31 + (long)a[a.Length - 1 - i2];
        if (h % 5 != 0)
        {
          a[(a.Length >> 1) - i1] = (byte)(a[(a.Length >> 1) - i1] + 1);
        }
        else h++;
        h = h * 31 + (long)a[a.Length - 4];
        a[a.Length + ~i2] = (byte)(a[a.Length + ~i2] + 1);
        for (int i3 = n; i3 > 0; i3 -= 1)
        {
          if (h % 7 == 3) continue;
        }
        if (h % 5 != 0)
        {
          h = h * 31 + b[(b.Length >> 1) - i1].X + b[(b.Length >> 1) - i1].Y;
        }
        else h++;
      }
      F1 -= i1;
      if (h % 7 == 3) break;
      if (m > 2)
      {
        h = h * 31 + (long)a[i1 + 1];
      }
    }
    for (int i4 = m; i4 > 0; i4 -= 3)
    {
      if ((h ^ m) % 3 != 0)
      {
        h = h * 31 + (long)a[a.Length - 1 - i4];
      }
      else h++;
      if (h % 7 == 3) break;
      h = h * 31 + b[b.Length - 1 - i4].X + b[b.Length - 1 - i4].Y;
      for (int i5 = 1; i5 < Math.Min(n, 9); i5 += 1)
      {
        if ((h ^ m) % 3 != 0)
        {
          h = h * 31 + (long)a[a.Length + ~i4];
        }
        b[b.Length - 1 - (i5 >> 1)].X += 3;
      }
    }
    h += a.Length;
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M5(string[] a, string[] b, int n, int m)
  {
    long h = n;
    h += (long)a[n & 3].Length;
    for (int i1 = 0; i1 < m; i1 += 2)
    {
      h = h * 31 + (long)a[a.Length - 1 - i1].Length;
      if (F0 == 0)
      {
        h = h * 31 + (long)a[a.Length - 1 + i1 - i1 * 2].Length;
      }
      else h++;
      h += (long)a[i1].Length;
      for (int i2 = 2; i2 < n - 1; i2 += 1)
      {
        if ((h & 3) != 1)
        {
          h = h * 31 + (long)a[(a.Length >> 1) + i2].Length;
        }
        h += (long)a[i2].Length;
        for (int i3 = 1; i3 < 12; i3 += 1)
        {
          h = h * 31 + (long)a[a.Length - 1 - i3].Length;
        }
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M6(Span<int> a, Span<int> b, int n, int m)
  {
    long h = n;
    h = h * 31 + (long)b[m + 1];
    for (int i1 = n; i1 > 0; i1 -= 1)
    {
      if (i1 != 3)
      {
        h = h * 31 + (long)a[a.Length - 1 + i1 - i1 * 2];
      }
      if (i1 != 3)
      {
        a[(a.Length >> 1) + i1] = (int)(h & 1023);
      }
      if (i1 != 3)
      {
        a[a.Length - 1 - i1] = (int)(h & 1023);
      }
    }
    h = h * 31 + (long)a[a.Length - 1 - (m >> 1)];
    int i2 = 0; while (i2++ < n)
    {
      if (h % 5 != 0)
      {
        h = h * 31 + (long)a[(a.Length >> 1) - i2];
      }
      else h++;
      a[a.Length - 1 + i2 - i2 * 2] += 2;
      h = h * 31 + (long)b[(b.Length >> 1) - i2];
      int i3 = 0; while (i3++ < n - 1)
      {
        h ^= Call(h);
        h = h * 31 + (long)a[a.Length - 1 - i3];
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M7(double[] a, string b, int n, int m)
  {
    long h = n;
    a[a.Length - 3 - m] = (double)(h & 1023);
    for (int i1 = 0; i1 < n; i1 += 1)
    {
      h = h * 31 + (long)a[a.Length - 1 - i1];
      h = h * 31 + (long)b[b.Length - i1 - 1];
      if (m > 2) h += a.Length;
      int i2 = 0; while (i2++ < 2)
      {
        if ((h ^ m) % 3 != 0)
        {
          h = h * 31 + (long)b[b.Length - i1 - 1];
        }
        else h++;
        h = h * 31 + (long)b[b.Length - 1 - i1];
        for (int i3 = 2; i3 < n; i3 += 1)
        {
          if (h % 5 != 0)
          {
            h = h * 31 + (long)a[(int)((uint)a.Length - 1u - (uint)i3)];
          }
          if ((h & 3) != 1)
          {
            h = h * 31 + (long)a[(a.Length >> 1) + i3];
          }
          else h++;
          if (h % 7 == 3) continue;
        }
        h ^= Call(h);
      }
    }
    h = h * 31 + (long)a[a.Length - 1 - m];
    for (long li4 = 0; li4 < 9; li4++)
    {
      int i4 = (int)li4;
      if (h % 5 != 0)
      {
        a[(int)((uint)a.Length - 1u - (uint)i4)] += 3;
      }
      int i5 = 0; do
      {
        if (h % 5 != 0)
        {
          h = h * 31 + (long)b[b.Length - 4];
        }
      } while (++i5 < (n & 15));
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M8(List<int> a, List<int> b, int n, int m)
  {
    long h = n;
    for (int i1 = 1; i1 < m; i1 += 1)
    {
      if (h % 5 != 0)
      {
        h = h * 31 + (long)a[a.Count - 1 - i1];
      }
      else h++;
      if (m > 2)
      {
        h = h * 31 + (long)a[(a.Count >> 1) + i1];
      }
      else h++;
      if (h % 5 != 0)
      {
        h = h * 31 + (long)b[b.Count - 2 - i1];
      }
      else h++;
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M9(string[] a, string[] b, int n, int m)
  {
    long h = n;
    h = h * 31 + (long)a[a.Length - 1 - (n & 3) - (m & 1)].Length;
    for (int i1 = 1; i1 < Math.Min(n, 9); i1 += 1)
    {
      if ((h ^ m) % 3 != 0)
      {
        h = h * 31 + (long)b[(b.Length >> 1) + i1].Length;
      }
      h = h * 31 + (long)a[a.Length - 1 - i1].Length;
      if (m > 2)
      {
        h = h * 31 + (long)b[b.Length - 1 - i1].Length;
      }
      else h++;
    }
    h = h * 31 + (long)a[a.Length - 4 - m].Length;
    for (int i2 = 0; i2 < 8; i2 += 1)
    {
      h = h * 31 + (long)b[(int)((uint)b.Length - 1u - (uint)i2)].Length;
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M10(byte[] a, byte[] b, int n, int m)
  {
    long h = n;
    h += (long)a[m];
    for (int i1 = (n & 15); i1 >= 0; i1 -= 2)
    {
      if (h % 5 != 0)
      {
        h = h * 31 + (long)a[(int)((uint)a.Length - 1u - (uint)i1)];
      }
      if (i1 != 3)
      {
        a[a.Length - 1 - i1] = (byte)(a[a.Length - 1 - i1] + 1);
      }
      h += (long)a[i1];
      for (int i2 = 0; i2 < m; i2 += 2)
      {
        if (m > 2)
        {
          h = h * 31 + (long)a[a.Length - 1 - i2];
        }
        else h++;
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M11(int[] a, int[] b, int n, int m)
  {
    long h = n;
    try
    {
      h += (long)a[0];
      for (int i1 = 9; i1 > 0; i1 -= 1)
      {
        if ((h ^ m) % 3 != 0)
        {
          h = h * 31 + (long)a[a.Length - i1 - 1];
        }
      }
    }
    catch (Exception) when (h != 0) { h -= 77; }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M12(string[] a, string[] b, int n, int m)
  {
    long h = n;
    h += (long)a[0].Length;
    for (int i1 = 0; i1 < n; i1 += 3)
    {
      if (F0 == 0)
      {
        h = h * 31 + (long)a[a.Length - 2 - i1].Length;
      }
      h += (long)a[i1].Length;
      for (int i2 = 0; i2 < (n & 15); i2 += 3)
      {
        h = h * 31 + (long)a[(a.Length >> 1) + i2].Length;
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M13(byte[] a, byte[] b, int n, int m)
  {
    long h = n;
    int len = a.Length;
    h = h * 31 + (long)a[a.Length - (m & 1) - 1];
    h = h * 31 + (long)a[(len >> 1) - m];
    for (int i1 = 2; i1 < Math.Min(n, 9); i1 += 1)
    {
      F1 -= i1;
      h = h * 31 + (long)a[a.Length - 1 - (i1 >> 1)];
      for (int i2 = 0; i2 < n - 1; i2 += 2)
      {
        h = h * 31 + (long)b[^(i1 + 1)];
        h ^= Call(h);
      }
    }
    h = h * 31 + (long)a[a.Length - 4 - m];
    for (long li3 = 0; li3 < Math.Min(n, 9); li3++)
    {
      int i3 = (int)li3;
      if (m > 2)
      {
        h = h * 31 + (long)a[len - 1 - i3];
      }
      int i4 = 2; while (i4++ < 11)
      {
        if (m > 2)
        {
          h = h * 31 + (long)a[a.Length - 1 - i4];
        }
        b[b.Length + ~i4] = (byte)(b[b.Length + ~i4] + 1);
        if (h % 5 != 0)
        {
          h = h * 31 + (long)a[a.Length - 1 - i3];
        }
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M14(ReadOnlySpan<char> a, Span<int> b, int n, int m)
  {
    long h = n;
    h += (long)a[m & 1];
    for (int i1 = 0; i1 < n; i1 += 2)
    {
      h = h * 31 + (long)a[a.Length - 1 + i1 - i1 * 2];
      if (h % 5 != 0)
      {
        h = h * 31 + (long)a[a.Length - 1 - i1];
      }
      else h++;
      h += (long)a[i1];
      for (int i2 = (n & 15); i2 > 0; i2 -= 2)
      {
        if (m > 2)
        {
          h = h * 31 + (long)a[a.Length - 1 - i2];
        }
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M15(byte[] a, S[] b, int n, int m)
  {
    long h = n;
    int i1 = 0; while (i1++ < Math.Min(n, 9))
    {
      h = h * 31 + (long)a[a.Length - i1 - 1];
      F1 -= i1;
      h = h * 31 + (long)a[a.Length - 1 - i1];
      for (int i2 = 0; i2 < Math.Min(n, 9); i2 += 1)
      {
        if (h % 5 != 0)
        {
          h = h * 31 + (long)a[(a.Length >> 1) + i1];
        }
        else h++;
        if (F0 == 0)
        {
          a[a.Length - 1 - i2] = (byte)(a[a.Length - 1 - i2] + 1);
        }
        if (i2 != 3)
        {
          a[a.Length - 1 - i1 * 3] = (byte)(a[a.Length - 1 - i1 * 3] + 1);
        }
        else h++;
        if ((h & 3) != 1)
        {
          a[a.Length - i1 - 1] = (byte)(a[a.Length - i1 - 1] + 1);
        }
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M16(char[] a, ReadOnlySpan<char> b, int n, int m)
  {
    long h = n;
    h += (long)a[n & 3];
    for (int i1 = 0; i1 < n - 1; i1 += 1)
    {
      if (i1 != 3)
      {
        a[a.Length - 1 - i1] = (char)(a[a.Length - 1 - i1] + 1);
      }
      else h++;
      if (i1 != 3)
      {
        a[a.Length - 1 - i1] = (char)(a[a.Length - 1 - i1] + 1);
      }
      h += (long)a[i1];
      int i2 = 0; while (i2++ < m)
      {
        if ((h & 3) != 1)
        {
          h = h * 31 + (long)a[(a.Length >> 1) - i2];
        }
        else h++;
        if (m > 2)
        {
          h = h * 31 + (long)a[a.Length - i2 - 1];
        }
        else h++;
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M17(int[] a, int[] b, int n, int m)
  {
    long h = n;
    h = h * 31 + (long)a[(a.Length >> 1) - m];
    for (int i1 = 0; i1 < m; i1 += 1)
    {
      if ((h & 3) != 1)
      {
        h = h * 31 + (long)a[(int)((uint)a.Length - 1u - (uint)i1)];
      }
      if (i1 != 3)
      {
        h = h * 31 + (long)b[b.Length - 1 - i1];
      }
      else h++;
      h = h * 31 + (long)a[a.Length - 1 - i1];
      for (int i2 = 0; i2 < n; i2 += 3)
      {
        if ((h & 3) != 1)
        {
          h = h * 31 + (long)a[a.Length - 1 - i1];
        }
        b[b.Length - 1 - i1] += 4;
        int i3 = 0; do
        {
          if (h % 5 != 0)
          {
            h = h * 31 + (long)a[a.Length - 1 - (i3 >> 1)];
          }
        } while (++i3 < m);
      }
      h = h * 31 + (long)a[(a.Length >> 1) - i1];
      if (F0 == 0)
      {
        h = h * 31 + (long)a[a.Length - 1 - (i1 >> 1)];
      }
      else h++;
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M18(byte[] a, byte[] b, int n, int m)
  {
    long h = n;
    h += (long)a[m];
    for (int i1 = 1; i1 < n; i1 += 1)
    {
      if ((h ^ m) % 3 != 0)
      {
        h = h * 31 + (long)a[(int)((uint)a.Length - 1u - (uint)i1)];
      }
      h += (long)a[i1];
      int i2 = 2; while (i2++ < n)
      {
        if ((h & 3) != 1)
        {
          h = h * 31 + (long)a[a.Length - i2 - 1];
        }
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M19(int[] a, Span<int> b, int n, int m)
  {
    long h = n;
    h += (long)a[n & 3];
    for (int i1 = 2; i1 < n; i1 += 1)
    {
      h = h * 31 + (long)a[a.Length - 1 - i1];
      if (F0 == 0)
      {
        h = h * 31 + (long)a[(int)((uint)a.Length - 1u - (uint)i1)];
      }
      h += (long)a[i1];
      for (int i2 = n; i2 > 0; i2 -= 1)
      {
        a[^(i2 + 1)] = (int)(h & 1023);
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M20(byte[] a, byte[] b, int n, int m)
  {
    long h = n;
    h = h * 31 + (long)a[a.Length - 1 - (m & 1)];
    if ((h ^ m) % 3 != 0) h += a.Length;
    for (int i1 = 0; i1 < n; i1 += 1)
    {
      h = h * 31 + (long)a[a.Length - i1 - 1];
      if (i1 != 3)
      {
        h = h * 31 + (long)a[(int)((uint)a.Length - 1u - (uint)i1)];
      }
      else h++;
      if ((h ^ m) % 3 != 0)
      {
        h = h * 31 + (long)a[i1];
      }
      if ((h ^ m) % 3 != 0)
      {
        a[a.Length - 1 - i1] = (byte)(a[a.Length - 1 - i1] + 1);
      }
      if (h % 5 != 0)
      {
        b[b.Length - 1 - i1] = (byte)(b[b.Length - 1 - i1] + 1);
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M21(byte[] a, byte[] b, int n, int m)
  {
    long h = n;
    h += (long)a[m & 1];
    int i1 = 0; while (i1++ < Math.Min(n, 9))
    {
      if (F0 == 0)
      {
        h = h * 31 + (long)a[a.Length - i1 - 1];
      }
      else h++;
      h = h * 31 + (long)a[a.Length + ~i1];
      h += (long)a[i1];
      for (int i2 = 1; i2 < n; i2 += 1)
      {
        h = h * 31 + (long)a[a.Length - 1 - i2];
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M22(int[][] a, int[][] b, int n, int m)
  {
    long h = n;
    h += (long)a[n & 3].Length;
    for (int i1 = 2; i1 < m; i1 += 2)
    {
      if ((h & 3) != 1)
      {
        h = h * 31 + (long)a[a.Length - 1 - i1 * 3].Length;
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M23(long[] a, long[] b, int n, int m)
  {
    long h = n;
    h += (long)a[0];
    for (int i1 = 0; i1 < n; i1 += 1)
    {
      if (h % 5 != 0)
      {
        a[a.Length + ~i1] = (long)(h & 1023);
      }
      else h++;
      if (h % 5 != 0)
      {
        h = h * 31 + (long)a[a.Length - 1 - i1];
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M24(double[] a, double[] b, int n, int m)
  {
    long h = n;
    h += (long)a[0];
    for (int i1 = 0; i1 < m; i1 += 1)
    {
      if ((h & 3) != 1)
      {
        h = h * 31 + (long)a[(a.Length >> 1) - i1];
      }
      h += (long)a[i1];
      for (int i2 = 0; i2 < 4; i2 += 1)
      {
        if (F0 == 0)
        {
          h = h * 31 + (long)a[(a.Length >> 1) - i2];
        }
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M25(ReadOnlySpan<char> a, ReadOnlySpan<char> b, int n, int m)
  {
    long h = n;
    h += (long)a[m & 1];
    for (int i1 = 0; i1 < 8; i1 += 1)
    {
      if ((h & 3) != 1)
      {
        h = h * 31 + (long)a[a.Length - 4 - i1];
      }
      else h++;
      h += (long)a[i1];
      int i2 = 0; do
      {
        if (m > 2)
        {
          h = h * 31 + (long)a[a.Length - 1 - i2 * 3];
        }
      } while (++i2 < n - 1);
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M26(List<int> a, List<int> b, int n, int m)
  {
    long h = n;
    h += (long)a[0];
    for (int i1 = 0; i1 < n; i1 += 1)
    {
      if (F0 == 0)
      {
        h = h * 31 + (long)a[a.Count - 1 - i1 * 2];
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M27(string[] a, string[] b, int n, int m)
  {
    long h = n;
    try
    {
      h += (long)a[m].Length;
      for (int i1 = 0; i1 < n; i1 += 1)
      {
        if ((h ^ m) % 3 != 0)
        {
          h = h * 31 + (long)a[(int)((uint)a.Length - 1u - (uint)i1)].Length;
        }
        h = h * 31 + (long)a[(int)((uint)a.Length - 1u - (uint)i1)].Length;
      }
    }
    catch (Exception) when (h != 0) { h -= 77; }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M28(ReadOnlySpan<char> a, ReadOnlySpan<char> b, int n, int m)
  {
    long h = n;
    h += (long)a[m];
    for (int i1 = 0; i1 < 8; i1 += 1)
    {
      if (h % 5 != 0)
      {
        h = h * 31 + (long)a[a.Length - 1 - i1];
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M29(char[] a, char[] b, int n, int m)
  {
    long h = n;
    h += (long)a[m & 1];
    for (int i1 = Math.Min(n, 9); i1 > 0; i1 -= 1)
    {
      if ((h ^ m) % 3 != 0)
      {
        h = h * 31 + (long)a[(a.Length >> 1) + i1];
      }
      else h++;
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M30(string a, string b, int n, int m)
  {
    long h = n;
    h = h * 31 + (long)b[b.Length - (n & 3) - 1];
    for (int i1 = 2; i1 < 12; i1 += 1)
    {
      if (h % 5 != 0)
      {
        h = h * 31 + (long)a[(a.Length >> 1) - i1];
      }
      if (i1 != 3)
      {
        h = h * 31 + (long)a[a.Length - i1 - 1];
      }
      else h++;
      if ((h ^ m) % 3 != 0)
      {
        h = h * 31 + (long)a[a.Length - 1 - i1];
      }
      else h++;
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M31(char[] a, char[] b, int n, int m)
  {
    long h = n;
    h = h * 31 + (long)a[a.Length - 1 - (n & 3)];
    int i1 = 0; while (i1++ < Math.Min(n, 9))
    {
      if (h % 5 != 0)
      {
        a[(a.Length >> 1) + i1] = (char)(a[(a.Length >> 1) + i1] + 1);
      }
      a[(a.Length >> 1) + i1] = (char)(a[(a.Length >> 1) + i1] + 1);
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M32(double[] a, double[] b, int n, int m)
  {
    long h = n;
    h += (long)a[0];
    for (int i1 = 2; i1 < n; i1 += 1)
    {
      if (h % 5 != 0)
      {
        h = h * 31 + (long)a[a.Length - 1 - i1];
      }
      h += (long)a[i1];
      for (int i2 = 1; i2 < 3; i2 += 1)
      {
        if (F0 == 0)
        {
          h = h * 31 + (long)a[a.Length - 1 - i2];
        }
        if ((h & 3) != 1)
        {
          a[(a.Length >> 1) - i2] += 4;
        }
        else h++;
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M33(int[][] a, int[] b, int n, int m)
  {
    long h = n;
    h += (long)a[n & 3].Length;
    for (int i1 = 0; i1 < n - 1; i1 += 1)
    {
      if ((h ^ m) % 3 != 0)
      {
        h = h * 31 + (long)a[(a.Length >> 1) + i1].Length;
      }
      else h++;
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M34(Span<int> a, Span<int> b, int n, int m)
  {
    long h = n;
    b[(b.Length >> 1) - (n & 3)] += 7;
    for (int i1 = 2; i1 < n - 1; i1 += 2)
    {
      if (h % 7 == 3) continue;
      a[a.Length - 1 - i1] += 4;
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M35(S[] a, string b, int n, int m)
  {
    long h = n;
    h += a[m].X + a[m].Y;
    for (int i1 = 0; i1 < m; i1 += 1)
    {
      if (i1 != 3)
      {
        a[a.Length - i1 - 1] = a[a.Length - 1 - i1];
      }
      a[a.Length - 1 - i1 * 2].X += 3;
      h += a[i1].X + a[i1].Y;
      for (int i2 = 0; i2 < n; i2 += 1)
      {
        a[a.Length - i2 - 1] = a[a.Length - 2 - i2];
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M36(int[][] a, int[][] b, int n, int m)
  {
    long h = n;
    h += (long)a[m & 1].Length;
    for (int i1 = 2; i1 < n; i1 += 1)
    {
      h = h * 31 + (long)a[^(i1 + 1)].Length;
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M37(int[][] a, int[][] b, int n, int m)
  {
    long h = n;
    h += (long)a[0].Length;
    for (int i1 = 0; i1 < (n & 15); i1 += 1)
    {
      if (h % 5 != 0)
      {
        h = h * 31 + (long)a[a.Length - 1 - i1].Length;
      }
      else h++;
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M38(List<int> a, char[] b, int n, int m)
  {
    long h = n;
    h += (long)a[n & 3];
    for (int i1 = 0; i1 < (n & 15); i1 += 1)
    {
      h = h * 31 + (long)a[a.Count - 1 + i1 - i1 * 2];
      if (F0 == 0)
      {
        a[a.Count - 1 - i1 * 3] = (int)(h & 1023);
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M39(char[] a, char[] b, int n, int m)
  {
    long h = n;
    h += (long)a[m & 1];
    for (int i1 = 0; i1 < n; i1 += 1)
    {
      if (h % 5 != 0)
      {
        h = h * 31 + (long)a[a.Length - 1 - i1];
      }
      h += (long)a[i1];
      for (int i2 = 0; i2 < (n & 15); i2 += 2)
      {
        if ((h ^ m) % 3 != 0)
        {
          a[a.Length - 1 - i2] = (char)(a[a.Length - 1 - i2] + 1);
        }
        else h++;
        h += (long)a[i2];
        for (int i3 = 0; i3 < m; i3 += 2)
        {
          if (m > 2)
          {
            a[a.Length - 1 - i3] = (char)(a[a.Length - 1 - i3] + 1);
          }
          h = h * 31 + (long)a[a.Length - 1 - i3];
        }
      }
    }
    H = h;
  }

  static void C0(StringBuilder o, int l1, int l2, int n, int m) { string a = new string(Mk(l1, i => (char)(i + 65))); string b = new string(Mk(l2, i => (char)(i + 65))); H = 0; F0 = m & 1; string e = ""; try { M0(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F0 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C1(StringBuilder o, int l1, int l2, int n, int m) { double[] a = Mk(l1, i => i * 3.0); double[] b = Mk(l2, i => i * 3.0); H = 0; F0 = m & 1; string e = ""; try { M1(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F1 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C2(StringBuilder o, int l1, int l2, int n, int m) { int[] a = Mk(l1, i => i * i + 7); int[] b = Mk(l2, i => i * i + 7); H = 0; F0 = m & 1; string e = ""; try { M2(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F2 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C3(StringBuilder o, int l1, int l2, int n, int m) { double[] a = Mk(l1, i => i * 3.0); double[] b = Mk(l2, i => i * 3.0); H = 0; F0 = m & 1; string e = ""; try { M3(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F3 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C4(StringBuilder o, int l1, int l2, int n, int m) { byte[] a = Mk(l1, i => (byte)(i * 7)); S[] b = Mk(l2, i => new S { X = i, Y = i * 3 }); H = 0; F0 = m & 1; string e = ""; try { M4(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F4 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C5(StringBuilder o, int l1, int l2, int n, int m) { string[] a = Mk(l1, i => new string('x', i)); string[] b = Mk(l2, i => new string('x', i)); H = 0; F0 = m & 1; string e = ""; try { M5(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F5 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C6(StringBuilder o, int l1, int l2, int n, int m) { int[] a = Mk(l1, i => i * 5 + 1); int[] b = Mk(l2, i => i * 5 + 1); H = 0; F0 = m & 1; string e = ""; try { M6(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F6 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C7(StringBuilder o, int l1, int l2, int n, int m) { double[] a = Mk(l1, i => i * 3.0); string b = new string(Mk(l2, i => (char)(i + 65))); H = 0; F0 = m & 1; string e = ""; try { M7(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F7 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C8(StringBuilder o, int l1, int l2, int n, int m) { List<int> a = new List<int>(Mk(l1, i => i + 9)); List<int> b = new List<int>(Mk(l2, i => i + 9)); H = 0; F0 = m & 1; string e = ""; try { M8(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F8 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C9(StringBuilder o, int l1, int l2, int n, int m) { string[] a = Mk(l1, i => new string('x', i)); string[] b = Mk(l2, i => new string('x', i)); H = 0; F0 = m & 1; string e = ""; try { M9(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F9 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C10(StringBuilder o, int l1, int l2, int n, int m) { byte[] a = Mk(l1, i => (byte)(i * 7)); byte[] b = Mk(l2, i => (byte)(i * 7)); H = 0; F0 = m & 1; string e = ""; try { M10(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F10 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C11(StringBuilder o, int l1, int l2, int n, int m) { int[] a = Mk(l1, i => i * i + 7); int[] b = Mk(l2, i => i * i + 7); H = 0; F0 = m & 1; string e = ""; try { M11(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F11 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C12(StringBuilder o, int l1, int l2, int n, int m) { string[] a = Mk(l1, i => new string('x', i)); string[] b = Mk(l2, i => new string('x', i)); H = 0; F0 = m & 1; string e = ""; try { M12(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F12 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C13(StringBuilder o, int l1, int l2, int n, int m) { byte[] a = Mk(l1, i => (byte)(i * 7)); byte[] b = Mk(l2, i => (byte)(i * 7)); H = 0; F0 = m & 1; string e = ""; try { M13(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F13 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C14(StringBuilder o, int l1, int l2, int n, int m) { string a = new string(Mk(l1, i => (char)(i + 97))); int[] b = Mk(l2, i => i * 5 + 1); H = 0; F0 = m & 1; string e = ""; try { M14(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F14 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C15(StringBuilder o, int l1, int l2, int n, int m) { byte[] a = Mk(l1, i => (byte)(i * 7)); S[] b = Mk(l2, i => new S { X = i, Y = i * 3 }); H = 0; F0 = m & 1; string e = ""; try { M15(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F15 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C16(StringBuilder o, int l1, int l2, int n, int m) { char[] a = Mk(l1, i => (char)(i + 65)); string b = new string(Mk(l2, i => (char)(i + 97))); H = 0; F0 = m & 1; string e = ""; try { M16(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F16 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C17(StringBuilder o, int l1, int l2, int n, int m) { int[] a = Mk(l1, i => i * i + 7); int[] b = Mk(l2, i => i * i + 7); H = 0; F0 = m & 1; string e = ""; try { M17(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F17 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C18(StringBuilder o, int l1, int l2, int n, int m) { byte[] a = Mk(l1, i => (byte)(i * 7)); byte[] b = Mk(l2, i => (byte)(i * 7)); H = 0; F0 = m & 1; string e = ""; try { M18(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F18 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C19(StringBuilder o, int l1, int l2, int n, int m) { int[] a = Mk(l1, i => i * i + 7); int[] b = Mk(l2, i => i * 5 + 1); H = 0; F0 = m & 1; string e = ""; try { M19(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F19 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C20(StringBuilder o, int l1, int l2, int n, int m) { byte[] a = Mk(l1, i => (byte)(i * 7)); byte[] b = Mk(l2, i => (byte)(i * 7)); H = 0; F0 = m & 1; string e = ""; try { M20(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F20 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C21(StringBuilder o, int l1, int l2, int n, int m) { byte[] a = Mk(l1, i => (byte)(i * 7)); byte[] b = Mk(l2, i => (byte)(i * 7)); H = 0; F0 = m & 1; string e = ""; try { M21(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F21 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C22(StringBuilder o, int l1, int l2, int n, int m) { int[][] a = Mk(l1, i => new int[i]); int[][] b = Mk(l2, i => new int[i]); H = 0; F0 = m & 1; string e = ""; try { M22(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F22 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C23(StringBuilder o, int l1, int l2, int n, int m) { long[] a = Mk(l1, i => i * 0x100000007L); long[] b = Mk(l2, i => i * 0x100000007L); H = 0; F0 = m & 1; string e = ""; try { M23(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F23 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C24(StringBuilder o, int l1, int l2, int n, int m) { double[] a = Mk(l1, i => i * 3.0); double[] b = Mk(l2, i => i * 3.0); H = 0; F0 = m & 1; string e = ""; try { M24(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F24 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C25(StringBuilder o, int l1, int l2, int n, int m) { string a = new string(Mk(l1, i => (char)(i + 97))); string b = new string(Mk(l2, i => (char)(i + 97))); H = 0; F0 = m & 1; string e = ""; try { M25(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F25 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C26(StringBuilder o, int l1, int l2, int n, int m) { List<int> a = new List<int>(Mk(l1, i => i + 9)); List<int> b = new List<int>(Mk(l2, i => i + 9)); H = 0; F0 = m & 1; string e = ""; try { M26(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F26 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C27(StringBuilder o, int l1, int l2, int n, int m) { string[] a = Mk(l1, i => new string('x', i)); string[] b = Mk(l2, i => new string('x', i)); H = 0; F0 = m & 1; string e = ""; try { M27(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F27 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C28(StringBuilder o, int l1, int l2, int n, int m) { string a = new string(Mk(l1, i => (char)(i + 97))); string b = new string(Mk(l2, i => (char)(i + 97))); H = 0; F0 = m & 1; string e = ""; try { M28(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F28 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C29(StringBuilder o, int l1, int l2, int n, int m) { char[] a = Mk(l1, i => (char)(i + 65)); char[] b = Mk(l2, i => (char)(i + 65)); H = 0; F0 = m & 1; string e = ""; try { M29(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F29 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C30(StringBuilder o, int l1, int l2, int n, int m) { string a = new string(Mk(l1, i => (char)(i + 65))); string b = new string(Mk(l2, i => (char)(i + 65))); H = 0; F0 = m & 1; string e = ""; try { M30(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F30 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C31(StringBuilder o, int l1, int l2, int n, int m) { char[] a = Mk(l1, i => (char)(i + 65)); char[] b = Mk(l2, i => (char)(i + 65)); H = 0; F0 = m & 1; string e = ""; try { M31(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F31 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C32(StringBuilder o, int l1, int l2, int n, int m) { double[] a = Mk(l1, i => i * 3.0); double[] b = Mk(l2, i => i * 3.0); H = 0; F0 = m & 1; string e = ""; try { M32(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F32 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C33(StringBuilder o, int l1, int l2, int n, int m) { int[][] a = Mk(l1, i => new int[i]); int[] b = Mk(l2, i => i * i + 7); H = 0; F0 = m & 1; string e = ""; try { M33(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F33 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C34(StringBuilder o, int l1, int l2, int n, int m) { int[] a = Mk(l1, i => i * 5 + 1); int[] b = Mk(l2, i => i * 5 + 1); H = 0; F0 = m & 1; string e = ""; try { M34(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F34 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C35(StringBuilder o, int l1, int l2, int n, int m) { S[] a = Mk(l1, i => new S { X = i, Y = i * 3 }); string b = new string(Mk(l2, i => (char)(i + 65))); H = 0; F0 = m & 1; string e = ""; try { M35(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F35 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C36(StringBuilder o, int l1, int l2, int n, int m) { int[][] a = Mk(l1, i => new int[i]); int[][] b = Mk(l2, i => new int[i]); H = 0; F0 = m & 1; string e = ""; try { M36(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F36 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C37(StringBuilder o, int l1, int l2, int n, int m) { int[][] a = Mk(l1, i => new int[i]); int[][] b = Mk(l2, i => new int[i]); H = 0; F0 = m & 1; string e = ""; try { M37(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F37 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C38(StringBuilder o, int l1, int l2, int n, int m) { List<int> a = new List<int>(Mk(l1, i => i + 9)); char[] b = Mk(l2, i => (char)(i + 65)); H = 0; F0 = m & 1; string e = ""; try { M38(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F38 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C39(StringBuilder o, int l1, int l2, int n, int m) { char[] a = Mk(l1, i => (char)(i + 65)); char[] b = Mk(l2, i => (char)(i + 65)); H = 0; F0 = m & 1; string e = ""; try { M39(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F39 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static readonly (int, int, int, int)[] In = { (40, 40, 12, 3), (25, 40, 7, 6), (17, 9, 5, 2), (3, 30, 9, 1), (64, 64, 0, 4), (0, 5, 3, 7), (31, 31, 15, 5) };
  static int Main(string[] args) { int warm = args.Length > 0 ? int.Parse(args[0]) : 40; var o = new StringBuilder(); for (int r = 0; r < warm; r++) { if (r % 6 == 0) o.Clear(); var (x, y, n, m) = In[r % In.Length];
    C0(o, x, y, n, m);
    C1(o, x, y, n, m);
    C2(o, x, y, n, m);
    C3(o, x, y, n, m);
    C4(o, x, y, n, m);
    C5(o, x, y, n, m);
    C6(o, x, y, n, m);
    C7(o, x, y, n, m);
    C8(o, x, y, n, m);
    C9(o, x, y, n, m);
    C10(o, x, y, n, m);
    C11(o, x, y, n, m);
    C12(o, x, y, n, m);
    C13(o, x, y, n, m);
    C14(o, x, y, n, m);
    C15(o, x, y, n, m);
    C16(o, x, y, n, m);
    C17(o, x, y, n, m);
    C18(o, x, y, n, m);
    C19(o, x, y, n, m);
    C20(o, x, y, n, m);
    C21(o, x, y, n, m);
    C22(o, x, y, n, m);
    C23(o, x, y, n, m);
    C24(o, x, y, n, m);
    C25(o, x, y, n, m);
    C26(o, x, y, n, m);
    C27(o, x, y, n, m);
    C28(o, x, y, n, m);
    C29(o, x, y, n, m);
    C30(o, x, y, n, m);
    C31(o, x, y, n, m);
    C32(o, x, y, n, m);
    C33(o, x, y, n, m);
    C34(o, x, y, n, m);
    C35(o, x, y, n, m);
    C36(o, x, y, n, m);
    C37(o, x, y, n, m);
    C38(o, x, y, n, m);
    C39(o, x, y, n, m);
    if (r % 6 == 5 || r == warm - 1) Console.Write(o); } return 100; }
}
