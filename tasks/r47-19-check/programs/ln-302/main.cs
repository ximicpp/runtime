using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Text;
struct S { public int X, Y; }
static class P {
  static long H; static int F0, F1;
  [MethodImpl(MethodImplOptions.NoInlining)] static long Call(long h) => h >> 3;
  static T[] Mk<T>(int n, Func<int, T> f) { var a = new T[n]; for (int i = 0; i < n; i++) a[i] = f(i); return a; }
  static long Sh(object o) => o switch { S s => s.X * 7L + s.Y, int[] x => x.Length, string x => x.Length, double d => (long)d, char ch => ch, byte by => by, _ => Convert.ToInt64(o) };
  static string Show<T>(IEnumerable<T> a) { long h = 0; foreach (T x in a) h = h * 131 + Sh(x); return h.ToString("x"); }
  [MethodImpl(MethodImplOptions.NoInlining)] static void M0(ReadOnlySpan<char> a, ReadOnlySpan<char> b, int n, int m)
  {
    long h = n;
    h += (long)a[n & 3];
    for (int i1 = 1; i1 < Math.Min(n, 9); i1 += 1)
    {
      h = h * 31 + (long)a[a.Length - 1 - i1];
      if (h % 5 != 0)
      {
        h = h * 31 + (long)a[a.Length - 1 - (i1 >> 1)];
      }
      h += (long)a[i1];
      for (int i2 = (n & 15); i2 >= 0; i2 -= 2)
      {
        if (h % 5 != 0)
        {
          h = h * 31 + (long)a[(a.Length >> 1) - i2];
        }
        h = h * 31 + (long)a[a.Length - 4 - i2];
        h += (long)a[i2];
        for (int i3 = 1; i3 < m; i3 += 1)
        {
          if (i3 != 3)
          {
            h = h * 31 + (long)a[a.Length - 3 - i3];
          }
          else h++;
        }
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M1(char[] a, char[] b, int n, int m)
  {
    long h = n;
    h += (long)a[n & 3];
    for (int i1 = 0; i1 < 4; i1 += 3)
    {
      h = h * 31 + (long)a[a.Length - 1 - i1];
      if (i1 != 3)
      {
        h = h * 31 + (long)a[(a.Length >> 1) + i1];
      }
      else h++;
      h += (long)a[i1];
      for (int i2 = (n & 15); i2 > 0; i2 -= 1)
      {
        h = h * 31 + (long)a[a.Length - i2 - 1];
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M2(int[] a, string[] b, int n, int m)
  {
    long h = n;
    if (m != 3) h += a.Length;
    for (int i1 = 1; i1 < m; i1 += 1)
    {
      h = h * 31 + (long)b[b.Length - 1 - i1].Length;
      h = h * 31 + (long)a[a.Length - 1 - i1 * 3];
      if (m > 2)
      {
        h = h * 31 + (long)a[a.Length - i1 - 1];
      }
      a[(a.Length >> 1) - i1] = (int)(h & 1023);
      for (int i2 = 0; i2 < (n & 15); i2 += 1)
      {
        h ^= Call(h);
        if (i2 != 3)
        {
          h = h * 31 + (long)a[a.Length - 1 - (i2 >> 1)];
        }
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M3(S[] a, S[] b, int n, int m)
  {
    long h = n;
    h = h * 31 + b[b.Length - 1 - (n & 3) - (m & 1)].X + b[b.Length - 1 - (n & 3) - (m & 1)].Y;
    int i1 = 0; do
    {
      if (h % 7 == 3) break;
      h = h * 31 + a[a.Length - 1 - i1].X + a[a.Length - 1 - i1].Y;
      for (int i2 = m; i2 >= 0; i2 -= 1)
      {
        if (h % 7 == 3) continue;
        h = h * 31 + a[(a.Length >> 1) + i1].X + a[(a.Length >> 1) + i1].Y;
        a[(int)((uint)a.Length - 1u - (uint)i1)] = a[a.Length - 1 - i2];
      }
    } while (++i1 < n - 1);
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M4(Span<int> a, long[] b, int n, int m)
  {
    long h = n;
    try
    {
      h += (long)a[0];
      for (int i1 = 0; i1 < m; i1 += 1)
      {
        if (m > 2)
        {
          a[a.Length - 1 - i1] += 4;
        }
        h = h * 31 + (long)a[a.Length - 1 - i1];
        h += (long)a[i1];
        for (int i2 = 0; i2 < n; i2 += 1)
        {
          h = h * 31 + (long)a[a.Length - 1 - i2];
        }
      }
    }
    finally { h ^= 0x5555; }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M5(Span<int> a, S[] b, int n, int m)
  {
    long h = n;
    h += (long)a[n & 3];
    for (int i1 = 0; i1 < 10; i1 += 1)
    {
      if (F0 == 0)
      {
        a[a.Length - 1 - i1] = (int)(h & 1023);
      }
      h += (long)a[i1];
      for (int i2 = 0; i2 < m; i2 += 1)
      {
        if ((h ^ m) % 3 != 0)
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
      if (m > 2)
      {
        h = h * 31 + (long)a[(int)((uint)a.Length - 1u - (uint)i1)];
      }
      else h++;
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M6(string a, string b, int n, int m)
  {
    long h = n;
    h += (long)a[m];
    for (int i1 = n; i1 > 0; i1 -= 1)
    {
      if ((h & 3) != 1)
      {
        h = h * 31 + (long)a[a.Length - 2 - i1];
      }
      h += (long)a[i1];
      for (int i2 = 0; i2 < Math.Min(n, 9); i2 += 2)
      {
        h = h * 31 + (long)a[a.Length - i2 - 1];
        if (h % 5 != 0)
        {
          h = h * 31 + (long)a[a.Length - 1 - i2 * 3];
        }
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M7(int[] a, S[] b, int n, int m)
  {
    long h = n;
    h = h * 31 + (long)a[(int)((uint)a.Length - 1u - (uint)m)];
    for (int i1 = 0; i1 < 2; i1 += 1)
    {
      if ((h & 3) != 1)
      {
        h = h * 31 + (long)a[(int)((uint)a.Length - 1u - (uint)i1)];
      }
      if ((h & 3) != 1)
      {
        h = h * 31 + b[b.Length + ~i1].X + b[b.Length + ~i1].Y;
      }
      a[a.Length - 1 + i1 - i1 * 2] += 6;
      for (int i2 = 1; i2 < n; i2 += 3)
      {
        h = h * 31 + (long)a[a.Length - 1 - i1];
        h = h * 31 + (long)a[a.Length - i2 - 1];
        for (int i3 = 2; i3 < n; i3 += 2)
        {
          h = h * 31 + (long)a[a.Length - 1 - i2 * 3];
          h = h * 31 + (long)a[a.Length - 1 - i2];
          h ^= Call(h);
        }
      }
      h = h * 31 + (long)a[a.Length - 1 - i1];
      h ^= Call(h);
    }
    h += a.Length;
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M8(int[][] a, int[][] b, int n, int m)
  {
    long h = n;
    h = h * 31 + (long)a[(m & 1) + 3].Length;
    h = h * 31 + (long)b[^(m + 1)].Length;
    for (int i1 = 0; i1 < n; i1 += 1)
    {
      h = h * 31 + (long)a[a.Length - 1 - i1].Length;
      if (h % 5 != 0)
      {
        h = h * 31 + (long)b[b.Length - 1 - i1 * 3].Length;
      }
      else h++;
      if (h % 7 == 3) break;
      for (int i2 = 2; i2 < n - 1; i2 += 2)
      {
        if (h % 5 != 0)
        {
          h = h * 31 + (long)a[a.Length - 2].Length;
        }
        h = h * 31 + (long)b[b.Length - 1 - i1].Length;
        for (int i3 = 0; i3 < (n & 15); i3 += 1)
        {
          h = h * 31 + (long)b[b.Length - 1 - i1 - i3].Length;
          if (h % 5 != 0)
          {
            h = h * 31 + (long)a[a.Length - 1 - i2].Length;
          }
          else h++;
        }
      }
      h = h * 31 + (long)a[a.Length - 1 + i1 - i1 * 2].Length;
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M9(int[][] a, int[][] b, int n, int m)
  {
    long h = n;
    h += (long)a[0].Length;
    for (long li1 = 0; li1 < n; li1++)
    {
      int i1 = (int)li1;
      if ((h ^ m) % 3 != 0)
      {
        h = h * 31 + (long)a[(a.Length >> 1) + i1].Length;
      }
      else h++;
      h += (long)a[i1].Length;
      for (int i2 = 0; i2 < n; i2 += 2)
      {
        if ((h & 3) != 1)
        {
          h = h * 31 + (long)a[a.Length - 2 - i2].Length;
        }
        else h++;
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M10(int[] a, ReadOnlySpan<char> b, int n, int m)
  {
    long h = n;
    h += (long)a[0];
    for (int i1 = 1; i1 < Math.Min(n, 9); i1 += 2)
    {
      if (h % 5 != 0)
      {
        h = h * 31 + (long)a[a.Length - 1 - i1];
      }
      h += (long)a[i1];
      int i2 = 0; do
      {
        if ((h ^ m) % 3 != 0)
        {
          h = h * 31 + (long)a[a.Length - 1 - i2];
        }
        else h++;
        if (m > 2)
        {
          h = h * 31 + (long)a[a.Length - 1 - i2];
        }
        else h++;
      } while (++i2 < n - 1);
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M11(string a, string b, int n, int m)
  {
    long h = n;
    h = h * 31 + (long)a[a.Length - (m & 1) - 1];
    h = h * 31 + (long)a[a.Length - 1 - m];
    for (int i1 = 0; i1 < n - 1; i1 += 1)
    {
      if (F0 == 0)
      {
        h = h * 31 + (long)a[a.Length - 1 - i1];
      }
      h = h * 31 + (long)a[(int)((uint)a.Length - 1u - (uint)i1)];
      int i2 = 0; do
      {
        h = h * 31 + (long)a[a.Length - i1 - 1];
        if (F0 == 0)
        {
          h = h * 31 + (long)b[b.Length - 1 - i2];
        }
        else h++;
        h = h * 31 + (long)a[a.Length - 1 - i2];
        h = h * 31 + (long)a[a.Length - 1 - i1 * 3];
        int i3 = 0; do
        {
          if ((h ^ m) % 3 != 0)
          {
            h = h * 31 + (long)a[(a.Length >> 1) + i3];
          }
          h = h * 31 + (long)a[a.Length - 1 - i3];
          h = h * 31 + (long)a[i3];
        } while (++i3 < Math.Min(n, 9));
        h = h * 31 + (long)b[b.Length - 1 - i1 * 3];
        if ((h ^ m) % 3 != 0)
        {
          h = h * 31 + (long)a[a.Length - 2 - i2];
        }
        else h++;
      } while (++i2 < n - 1);
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M12(long[] a, long[] b, int n, int m)
  {
    long h = n;
    h += (long)a[n & 3];
    for (int i1 = 1; i1 < n; i1 += 1)
    {
      a[a.Length - 1 - i1] += 2;
      h += (long)a[i1];
      for (int i2 = 0; i2 < m; i2 += 1)
      {
        a[a.Length - 1 - i2] = (long)(h & 1023);
        if (F0 == 0)
        {
          h = h * 31 + (long)a[a.Length - 1 - i2];
        }
        else h++;
        h += (long)a[i2];
        for (long li3 = 0; li3 < (n & 15); li3++)
        {
          int i3 = (int)li3;
          h = h * 31 + (long)a[a.Length - 1 + i3 - i3 * 2];
        }
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M13(string[] a, string[] b, int n, int m)
  {
    long h = n;
    h += (long)a[n & 3].Length;
    for (int i1 = 0; i1 < Math.Min(n, 9); i1 += 1)
    {
      if (m > 2)
      {
        h = h * 31 + (long)a[(a.Length >> 1) + i1].Length;
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M14(int[][] a, int[][] b, int n, int m)
  {
    long h = n;
    h = h * 31 + (long)b[b.Length - 1 - (n & 3)].Length;
    for (int i1 = 0; i1 < n; i1 += 1)
    {
      if ((h & 3) != 1)
      {
        h = h * 31 + (long)a[i1 + 2].Length;
      }
      else h++;
      h = h * 31 + (long)a[a.Length - 1 - i1].Length;
    }
    h = h * 31 + (long)a[a.Length - m - 1].Length;
    for (int i2 = 2; i2 < 4; i2 += 1)
    {
      if (h % 7 == 3) break;
      h = h * 31 + (long)b[b.Length - 1 - i2 * 3].Length;
      for (int i3 = 2; i3 < m; i3 += 1)
      {
        if ((h ^ m) % 3 != 0)
        {
          h = h * 31 + (long)b[(b.Length >> 1) - i2].Length;
        }
        h = h * 31 + (long)a[a.Length - 1 + i2 - i2 * 2].Length;
        h = h * 31 + (long)b[b.Length - 1 - i2].Length;
        h = h * 31 + (long)a[a.Length - 4].Length;
        int i4 = 0; do
        {
          if (h % 5 != 0)
          {
            h = h * 31 + (long)b[b.Length - 1 - i2].Length;
          }
          if (h % 5 != 0)
          {
            h = h * 31 + (long)a[(int)((uint)a.Length - 1u - (uint)i2)].Length;
          }
          if (F0 == 0)
          {
            h = h * 31 + (long)a[(a.Length >> 1) + i3].Length;
          }
          if ((h ^ m) % 3 != 0)
          {
            h = h * 31 + (long)a[a.Length - 1 - i2 - i4].Length;
          }
          else h++;
        } while (++i4 < (n & 15));
        h = h * 31 + (long)a[a.Length - i2 - 1].Length;
        h = h * 31 + (long)a[a.Length - 1 - i2].Length;
        h ^= Call(h);
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M15(List<int> a, List<int> b, int n, int m)
  {
    long h = n;
    h += (long)a[m];
    for (long li1 = 0; li1 < n - 1; li1++)
    {
      int i1 = (int)li1;
      if (m > 2)
      {
        h = h * 31 + (long)a[a.Count - 1 - (i1 >> 1)];
      }
      h += (long)a[i1];
      for (int i2 = 1; i2 < n; i2 += 1)
      {
        if (h % 5 != 0)
        {
          h = h * 31 + (long)a[a.Count - 1 - i2];
        }
        if (F0 == 0)
        {
          h = h * 31 + (long)a[a.Count - i2 - 1];
        }
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M16(double[] a, double[] b, int n, int m)
  {
    long h = n;
    h += (long)a[m];
    int i1 = 0; do
    {
      if (m > 2)
      {
        h = h * 31 + (long)a[a.Length - 4 - i1];
      }
    } while (++i1 < (n & 15));
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M17(Span<int> a, Span<int> b, int n, int m)
  {
    long h = n;
    h += (long)a[m & 1];
    int i1 = 2; while (i1++ < n - 1)
    {
      if (m > 2)
      {
        h = h * 31 + (long)a[a.Length - i1 - 1];
      }
      else h++;
      if (h % 5 != 0)
      {
        h = h * 31 + (long)a[a.Length - 1 - i1];
      }
      h += (long)a[i1];
      int i2 = 0; while (i2++ < n)
      {
        if ((h & 3) != 1)
        {
          a[a.Length - 1 - i1 - i2] += 3;
        }
      }
      a[(int)((uint)a.Length - 1u - (uint)i1)] += 2;
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M18(byte[] a, S[] b, int n, int m)
  {
    long h = n;
    h += (long)a[m & 1];
    for (int i1 = 0; i1 < Math.Min(n, 9); i1 += 2)
    {
      if (m > 2)
      {
        h = h * 31 + (long)a[a.Length - 1 + i1 - i1 * 2];
      }
      if (m > 2)
      {
        h = h * 31 + (long)a[a.Length - 1 - i1];
      }
      else h++;
      h += (long)a[i1];
      for (int i2 = 0; i2 < Math.Min(n, 9); i2 += 1)
      {
        h = h * 31 + (long)a[a.Length - 2 - i2];
        if (m > 2)
        {
          h = h * 31 + (long)a[a.Length - 1 - i1 - i2];
        }
        else h++;
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M19(S[] a, S[] b, int n, int m)
  {
    long h = n;
    for (int i1 = 0; i1 < (n & 15); i1 += 1)
    {
      if (m > 2)
      {
        b[b.Length - i1 - 1] = b[b.Length + ~i1];
      }
      else h++;
      if (h % 5 != 0)
      {
        h = h * 31 + b[b.Length - 1 - i1].X + b[b.Length - 1 - i1].Y;
      }
      if (h % 5 != 0)
      {
        h = h * 31 + b[i1].X + b[i1].Y;
      }
    }
    for (int i2 = 0; i2 < n - 1; i2 += 2)
    {
      if ((h ^ m) % 3 != 0)
      {
        h = h * 31 + a[a.Length - 1 - i2].X + a[a.Length - 1 - i2].Y;
      }
      h = h * 31 + a[a.Length - 1 - i2].X + a[a.Length - 1 - i2].Y;
      if (m > 2)
      {
        b[b.Length - 1 - (i2 >> 1)].X += 3;
      }
      else h++;
      a[a.Length - 1 - i2].X += 3;
      for (int i3 = 1; i3 < m; i3 += 2)
      {
        if (i3 != 3)
        {
          a[a.Length - 2 - i3].X += 3;
        }
        if ((h ^ m) % 3 != 0)
        {
          h = h * 31 + b[(b.Length >> 1) + i2].X + b[(b.Length >> 1) + i2].Y;
        }
        else h++;
        h ^= Call(h);
        b[b.Length - 1 - i3].X += 3;
        if ((h ^ m) % 3 != 0)
        {
          h = h * 31 + a[a.Length - 1 - i3].X + a[a.Length - 1 - i3].Y;
        }
        else h++;
      }
      h ^= Call(h);
      if ((h & 3) != 1)
      {
        h = h * 31 + a[(a.Length >> 1) - i2].X + a[(a.Length >> 1) - i2].Y;
      }
      else h++;
    }
    h += a.Length;
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M20(long[] a, Span<int> b, int n, int m)
  {
    long h = n;
    h += (long)a[m & 1];
    for (int i1 = 2; i1 < n; i1 += 1)
    {
      h = h * 31 + (long)a[a.Length - 1 - i1 * 2];
      if (i1 != 3)
      {
        h = h * 31 + (long)a[a.Length + ~i1];
      }
      h += (long)a[i1];
      for (int i2 = 2; i2 < n; i2 += 1)
      {
        a[(int)((uint)a.Length - 1u - (uint)i2)] += 4;
        h += (long)a[i2];
        for (int i3 = 0; i3 < 5; i3 += 2)
        {
          if (m > 2)
          {
            h = h * 31 + (long)a[a.Length - 1 - i3 * 3];
          }
        }
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M21(string a, string b, int n, int m)
  {
    long h = n;
    h += (long)a[m];
    int i1 = 1; while (i1++ < n - 1)
    {
      if ((h ^ m) % 3 != 0)
      {
        h = h * 31 + (long)a[a.Length - 1 - i1];
      }
      else h++;
      h += (long)a[i1];
      for (int i2 = 2; i2 < n; i2 += 2)
      {
        if (h % 5 != 0)
        {
          h = h * 31 + (long)a[a.Length - i2 - 1];
        }
        else h++;
      }
      h = h * 31 + (long)a[(a.Length >> 1) - i1];
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M22(long[] a, S[] b, int n, int m)
  {
    long h = n;
    h += (long)a[n & 3];
    int i1 = 0; do
    {
      if (h % 5 != 0)
      {
        h = h * 31 + (long)a[^(i1 + 1)];
      }
      else h++;
      h += (long)a[i1];
      for (long li2 = 2; li2 < m; li2++)
      {
        int i2 = (int)li2;
        h = h * 31 + (long)a[a.Length - 4 - i2];
      }
    } while (++i1 < n - 1);
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M23(byte[] a, byte[] b, int n, int m)
  {
    long h = n;
    h = h * 31 + (long)a[a.Length - 3 - (n & 3)];
    try
    {
      h = h * 31 + (long)a[a.Length - 1 - (m >> 1)];
      int i1 = 1; while (i1++ < n - 1)
      {
        a[a.Length - 1 + i1 - i1 * 2] = (byte)(a[a.Length - 1 + i1 - i1 * 2] + 1);
        b[(b.Length >> 1) - i1] = (byte)(b[(b.Length >> 1) - i1] + 1);
        for (int i2 = 2; i2 < n; i2 += 3)
        {
          h ^= Call(h);
          if (h % 5 != 0)
          {
            b[b.Length - 1 - i2] = (byte)(b[b.Length - 1 - i2] + 1);
          }
          h = h * 31 + (long)a[a.Length - 1 - i1];
          for (int i3 = 2; i3 < Math.Min(n, 9); i3 += 1)
          {
            a[i2] = (byte)(a[i2] + 1);
          }
        }
        h = h * 31 + (long)b[b.Length - i1 - 1];
      }
      h = h * 31 + (long)a[(a.Length >> 1) + m];
      int i4 = 0; do
      {
        h ^= Call(h);
        h = h * 31 + (long)a[a.Length + ~i4];
        for (int i5 = (n & 15); i5 >= 0; i5 -= 1)
        {
          if (h % 5 != 0)
          {
            h = h * 31 + (long)a[^(i5 + 1)];
          }
          h = h * 31 + (long)a[a.Length - 1 - (i5 >> 1)];
          if (i5 != 3)
          {
            h = h * 31 + (long)a[a.Length - 1 - i4];
          }
          else h++;
          for (int i6 = 0; i6 < n; i6 += 3)
          {
            if (m > 2)
            {
              b[(int)((uint)b.Length - 1u - (uint)i4)] = (byte)(b[(int)((uint)b.Length - 1u - (uint)i4)] + 1);
            }
            else h++;
          }
        }
      } while (++i4 < n);
    }
    catch (IndexOutOfRangeException) { h += 1000; }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M24(ReadOnlySpan<char> a, char[] b, int n, int m)
  {
    long h = n;
    h += (long)a[0];
    for (int i1 = 0; i1 < n; i1 += 1)
    {
      if ((h & 3) != 1)
      {
        h = h * 31 + (long)a[(int)((uint)a.Length - 1u - (uint)i1)];
      }
      h = h * 31 + (long)a[a.Length - 1 - i1 * 2];
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M25(char[] a, S[] b, int n, int m)
  {
    long h = n;
    h += (long)a[m];
    for (int i1 = 2; i1 < n - 1; i1 += 2)
    {
      h = h * 31 + (long)a[^(i1 + 1)];
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M26(string a, char[] b, int n, int m)
  {
    long h = n;
    h = h * 31 + (long)a[a.Length - 1 - (m & 1)];
    h = h * 31 + (long)a[a.Length - m - 1];
    for (int i1 = 0; i1 < n; i1 += 3)
    {
      if (i1 != 3)
      {
        h = h * 31 + (long)a[a.Length - 1 - (i1 >> 1)];
      }
      if ((h ^ m) % 3 != 0)
      {
        h = h * 31 + (long)a[a.Length - 3 - i1];
      }
      else h++;
      b[b.Length - 1 - i1 * 2] = (char)(b[b.Length - 1 - i1 * 2] + 1);
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M27(int[] a, int[] b, int n, int m)
  {
    long h = n;
    h += (long)a[n & 3];
    for (int i1 = 0; i1 < n - 1; i1 += 1)
    {
      if (h % 5 != 0)
      {
        a[a.Length - 1 - i1 * 3] += 7;
      }
      else h++;
      if (F0 == 0)
      {
        a[a.Length - i1 - 1] += 9;
      }
      h += (long)a[i1];
      for (long li2 = 1; li2 < n; li2++)
      {
        int i2 = (int)li2;
        a[a.Length - 1 - i1 - i2] += 6;
        h = h * 31 + (long)a[a.Length - 1 - i2];
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M28(string[] a, string[] b, int n, int m)
  {
    long h = n;
    h = h * 31 + (long)a[a.Length - 1 - (m & 1)].Length;
    h = h * 31 + (long)a[a.Length - 2].Length;
    for (int i1 = 2; i1 < n - 1; i1 += 2)
    {
      F1 -= i1;
      if (i1 != 3)
      {
        h = h * 31 + (long)a[a.Length - 1 - (i1 >> 1)].Length;
      }
      if ((h & 3) != 1) h += a.Length;
      for (long li2 = 0; li2 < n; li2++)
      {
        int i2 = (int)li2;
        if (m > 2)
        {
          h = h * 31 + (long)a[a.Length - 1 - i2].Length;
        }
        h = h * 31 + (long)a[a.Length - i2 - 1].Length;
        h = h * 31 + (long)a[a.Length - 1 - (i1 >> 1)].Length;
        for (int i3 = 2; i3 < n; i3 += 1)
        {
          h = h * 31 + (long)a[a.Length - i1 - 1].Length;
          if (i3 != 3)
          {
            h = h * 31 + (long)a[a.Length - 1 - i2].Length;
          }
          else h++;
          if (h % 7 == 3) break;
        }
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M29(ReadOnlySpan<char> a, ReadOnlySpan<char> b, int n, int m)
  {
    long h = n;
    h = h * 31 + (long)a[a.Length - 1 - (m & 1)];
    for (int i1 = 0; i1 < 10; i1 += 1)
    {
      h = h * 31 + (long)a[a.Length - 1 + i1 - i1 * 2];
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M30(S[] a, S[] b, int n, int m)
  {
    long h = n;
    h = h * 31 + b[(m & 1) + 0].X + b[(m & 1) + 0].Y;
    try
    {
      h = h * 31 + b[b.Length - 1 - m].X + b[b.Length - 1 - m].Y;
      for (long li1 = 0; li1 < 5; li1++)
      {
        int i1 = (int)li1;
        a[(int)((uint)a.Length - 1u - (uint)i1)].X += 3;
        if ((h & 3) != 1)
        {
          a[a.Length - 1 - (i1 >> 1)].X += 3;
        }
        for (int i2 = 0; i2 < n; i2 += 1)
        {
          if (h % 5 != 0)
          {
            b[b.Length - 1 - (i2 >> 1)].X += 3;
          }
          else h++;
          if ((h ^ m) % 3 != 0)
          {
            h = h * 31 + a[(int)((uint)a.Length - 1u - (uint)i1)].X + a[(int)((uint)a.Length - 1u - (uint)i1)].Y;
          }
          else h++;
          b[b.Length - 1 - i1 - i2] = b[b.Length - i2 - 1];
          for (int i3 = 0; i3 < n; i3 += 3)
          {
            b[b.Length - 1 - i2].X += 3;
            if (h % 7 == 3) continue;
          }
        }
        h ^= Call(h);
      }
    }
    catch (IndexOutOfRangeException) { h += 1000; }
    h += a.Length;
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M31(ReadOnlySpan<char> a, ReadOnlySpan<char> b, int n, int m)
  {
    long h = n;
    h += (long)a[n & 3];
    for (int i1 = 0; i1 < (n & 15); i1 += 1)
    {
      h = h * 31 + (long)a[a.Length - 1 - i1];
      if (F0 == 0)
      {
        h = h * 31 + (long)a[(int)((uint)a.Length - 1u - (uint)i1)];
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M32(long[] a, string[] b, int n, int m)
  {
    long h = n;
    h += (long)a[0];
    for (int i1 = 2; i1 < n - 1; i1 += 1)
    {
      a[a.Length - 1 - i1] = (long)(h & 1023);
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M33(int[] a, int[] b, int n, int m)
  {
    long h = n;
    h += (long)a[0];
    for (int i1 = 2; i1 < m; i1 += 3)
    {
      if (i1 != 3)
      {
        h = h * 31 + (long)a[a.Length - 1 - i1];
      }
      else h++;
      if (i1 != 3)
      {
        h = h * 31 + (long)a[a.Length - i1 - 1];
      }
      else h++;
      h += (long)a[i1];
      for (int i2 = 0; i2 < n; i2 += 2)
      {
        a[a.Length - 1 - i2] += 7;
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M34(int[][] a, int[][] b, int n, int m)
  {
    long h = n;
    h = h * 31 + (long)a[a.Length - 1 - m].Length;
    for (int i1 = n - 1; i1 > 0; i1 -= 1)
    {
      if (m > 2)
      {
        h = h * 31 + (long)a[a.Length - 1 - i1].Length;
      }
      else h++;
      if (m > 2)
      {
        h = h * 31 + (long)b[b.Length - 1 - i1 * 2].Length;
      }
      else h++;
    }
    if (m != 3) h += a.Length;
    for (int i2 = 0; i2 < Math.Min(n, 9); i2 += 1)
    {
      if ((h ^ m) % 3 != 0)
      {
        h = h * 31 + (long)a[(int)((uint)a.Length - 1u - (uint)i2)].Length;
      }
    }
    h += a.Length;
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M35(double[] a, string b, int n, int m)
  {
    long h = n;
    try
    {
      h += (long)a[m];
      for (int i1 = 0; i1 < m; i1 += 3)
      {
        if ((h & 3) != 1)
        {
          h = h * 31 + (long)a[(a.Length >> 1) - i1];
        }
        else h++;
      }
    }
    finally { h ^= 0x5555; }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M36(byte[] a, byte[] b, int n, int m)
  {
    long h = n;
    h += (long)a[n & 3];
    for (int i1 = 2; i1 < n; i1 += 2)
    {
      if ((h ^ m) % 3 != 0)
      {
        h = h * 31 + (long)a[a.Length - 1 - i1];
      }
      else h++;
      h += (long)a[i1];
      for (long li2 = 1; li2 < 12; li2++)
      {
        int i2 = (int)li2;
        if ((h & 3) != 1)
        {
          h = h * 31 + (long)a[a.Length + ~i2];
        }
        h = h * 31 + (long)a[a.Length - i2 - 1];
        h += (long)a[i2];
        for (int i3 = 0; i3 < Math.Min(n, 9); i3 += 2)
        {
          if (F0 == 0)
          {
            h = h * 31 + (long)a[a.Length - 1 - i3];
          }
          a[a.Length - i3 - 1] = (byte)(a[a.Length - i3 - 1] + 1);
        }
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M37(double[] a, double[] b, int n, int m)
  {
    long h = n;
    for (int i1 = 0; i1 < n; i1 += 1)
    {
      h = h * 31 + (long)a[a.Length - 1 - i1 * 2];
      if (h % 5 != 0)
      {
        h = h * 31 + (long)a[a.Length - i1 - 1];
      }
      if (F0 == 0)
      {
        h = h * 31 + (long)b[b.Length - 1 - i1];
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M38(string a, char[] b, int n, int m)
  {
    long h = n;
    if (h % 5 != 0) h += a.Length;
    for (int i1 = n; i1 > 0; i1 -= 3)
    {
      h = h * 31 + (long)a[a.Length - 1 - i1];
      h = h * 31 + (long)a[a.Length - 1 - (i1 >> 1)];
    }
    h = h * 31 + (long)a[a.Length - 1 - m * 3];
    for (int i2 = 1; i2 < n; i2 += 1)
    {
      h = h * 31 + (long)a[(int)((uint)a.Length - 1u - (uint)i2)];
      if (h % 5 != 0)
      {
        h = h * 31 + (long)a[a.Length - 1 - i2];
      }
      if ((h & 3) != 1) h += a.Length;
      int i3 = 2; while (i3++ < n - 1)
      {
        h = h * 31 + (long)a[(int)((uint)a.Length - 1u - (uint)i2)];
        if (m > 2)
        {
          h = h * 31 + (long)a[i3 + 1];
        }
        else h++;
        h = h * 31 + (long)a[(a.Length >> 1) - i3];
        if ((h ^ m) % 3 != 0)
        {
          h = h * 31 + (long)a[(int)((uint)a.Length - 1u - (uint)i3)];
        }
        if (F0 == 0)
        {
          h = h * 31 + (long)a[a.Length - 1 - i2];
        }
        else h++;
      }
    }
    H = h;
  }

  [MethodImpl(MethodImplOptions.NoInlining)] static void M39(string[] a, Span<int> b, int n, int m)
  {
    long h = n;
    h += (long)a[n & 3].Length;
    for (int i1 = (n & 15); i1 > 0; i1 -= 1)
    {
      h = h * 31 + (long)a[a.Length - 1 - i1].Length;
      if ((h ^ m) % 3 != 0)
      {
        h = h * 31 + (long)a[a.Length - i1 - 1].Length;
      }
      else h++;
      h += (long)a[i1].Length;
      for (int i2 = 0; i2 < n; i2 += 1)
      {
        h = h * 31 + (long)a[a.Length - 1 - i1 - i2].Length;
      }
    }
    H = h;
  }

  static void C0(StringBuilder o, int l1, int l2, int n, int m) { string a = new string(Mk(l1, i => (char)(i + 97))); string b = new string(Mk(l2, i => (char)(i + 97))); H = 0; F0 = m & 1; string e = ""; try { M0(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F0 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C1(StringBuilder o, int l1, int l2, int n, int m) { char[] a = Mk(l1, i => (char)(i + 65)); char[] b = Mk(l2, i => (char)(i + 65)); H = 0; F0 = m & 1; string e = ""; try { M1(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F1 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C2(StringBuilder o, int l1, int l2, int n, int m) { int[] a = Mk(l1, i => i * i + 7); string[] b = Mk(l2, i => new string('x', i)); H = 0; F0 = m & 1; string e = ""; try { M2(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F2 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C3(StringBuilder o, int l1, int l2, int n, int m) { S[] a = Mk(l1, i => new S { X = i, Y = i * 3 }); S[] b = Mk(l2, i => new S { X = i, Y = i * 3 }); H = 0; F0 = m & 1; string e = ""; try { M3(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F3 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C4(StringBuilder o, int l1, int l2, int n, int m) { int[] a = Mk(l1, i => i * 5 + 1); long[] b = Mk(l2, i => i * 0x100000007L); H = 0; F0 = m & 1; string e = ""; try { M4(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F4 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C5(StringBuilder o, int l1, int l2, int n, int m) { int[] a = Mk(l1, i => i * 5 + 1); S[] b = Mk(l2, i => new S { X = i, Y = i * 3 }); H = 0; F0 = m & 1; string e = ""; try { M5(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F5 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C6(StringBuilder o, int l1, int l2, int n, int m) { string a = new string(Mk(l1, i => (char)(i + 65))); string b = new string(Mk(l2, i => (char)(i + 65))); H = 0; F0 = m & 1; string e = ""; try { M6(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F6 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C7(StringBuilder o, int l1, int l2, int n, int m) { int[] a = Mk(l1, i => i * i + 7); S[] b = Mk(l2, i => new S { X = i, Y = i * 3 }); H = 0; F0 = m & 1; string e = ""; try { M7(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F7 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C8(StringBuilder o, int l1, int l2, int n, int m) { int[][] a = Mk(l1, i => new int[i]); int[][] b = Mk(l2, i => new int[i]); H = 0; F0 = m & 1; string e = ""; try { M8(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F8 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C9(StringBuilder o, int l1, int l2, int n, int m) { int[][] a = Mk(l1, i => new int[i]); int[][] b = Mk(l2, i => new int[i]); H = 0; F0 = m & 1; string e = ""; try { M9(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F9 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C10(StringBuilder o, int l1, int l2, int n, int m) { int[] a = Mk(l1, i => i * i + 7); string b = new string(Mk(l2, i => (char)(i + 97))); H = 0; F0 = m & 1; string e = ""; try { M10(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F10 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C11(StringBuilder o, int l1, int l2, int n, int m) { string a = new string(Mk(l1, i => (char)(i + 65))); string b = new string(Mk(l2, i => (char)(i + 65))); H = 0; F0 = m & 1; string e = ""; try { M11(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F11 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C12(StringBuilder o, int l1, int l2, int n, int m) { long[] a = Mk(l1, i => i * 0x100000007L); long[] b = Mk(l2, i => i * 0x100000007L); H = 0; F0 = m & 1; string e = ""; try { M12(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F12 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C13(StringBuilder o, int l1, int l2, int n, int m) { string[] a = Mk(l1, i => new string('x', i)); string[] b = Mk(l2, i => new string('x', i)); H = 0; F0 = m & 1; string e = ""; try { M13(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F13 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C14(StringBuilder o, int l1, int l2, int n, int m) { int[][] a = Mk(l1, i => new int[i]); int[][] b = Mk(l2, i => new int[i]); H = 0; F0 = m & 1; string e = ""; try { M14(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F14 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C15(StringBuilder o, int l1, int l2, int n, int m) { List<int> a = new List<int>(Mk(l1, i => i + 9)); List<int> b = new List<int>(Mk(l2, i => i + 9)); H = 0; F0 = m & 1; string e = ""; try { M15(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F15 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C16(StringBuilder o, int l1, int l2, int n, int m) { double[] a = Mk(l1, i => i * 3.0); double[] b = Mk(l2, i => i * 3.0); H = 0; F0 = m & 1; string e = ""; try { M16(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F16 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C17(StringBuilder o, int l1, int l2, int n, int m) { int[] a = Mk(l1, i => i * 5 + 1); int[] b = Mk(l2, i => i * 5 + 1); H = 0; F0 = m & 1; string e = ""; try { M17(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F17 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C18(StringBuilder o, int l1, int l2, int n, int m) { byte[] a = Mk(l1, i => (byte)(i * 7)); S[] b = Mk(l2, i => new S { X = i, Y = i * 3 }); H = 0; F0 = m & 1; string e = ""; try { M18(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F18 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C19(StringBuilder o, int l1, int l2, int n, int m) { S[] a = Mk(l1, i => new S { X = i, Y = i * 3 }); S[] b = Mk(l2, i => new S { X = i, Y = i * 3 }); H = 0; F0 = m & 1; string e = ""; try { M19(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F19 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C20(StringBuilder o, int l1, int l2, int n, int m) { long[] a = Mk(l1, i => i * 0x100000007L); int[] b = Mk(l2, i => i * 5 + 1); H = 0; F0 = m & 1; string e = ""; try { M20(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F20 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C21(StringBuilder o, int l1, int l2, int n, int m) { string a = new string(Mk(l1, i => (char)(i + 65))); string b = new string(Mk(l2, i => (char)(i + 65))); H = 0; F0 = m & 1; string e = ""; try { M21(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F21 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C22(StringBuilder o, int l1, int l2, int n, int m) { long[] a = Mk(l1, i => i * 0x100000007L); S[] b = Mk(l2, i => new S { X = i, Y = i * 3 }); H = 0; F0 = m & 1; string e = ""; try { M22(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F22 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C23(StringBuilder o, int l1, int l2, int n, int m) { byte[] a = Mk(l1, i => (byte)(i * 7)); byte[] b = Mk(l2, i => (byte)(i * 7)); H = 0; F0 = m & 1; string e = ""; try { M23(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F23 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C24(StringBuilder o, int l1, int l2, int n, int m) { string a = new string(Mk(l1, i => (char)(i + 97))); char[] b = Mk(l2, i => (char)(i + 65)); H = 0; F0 = m & 1; string e = ""; try { M24(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F24 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C25(StringBuilder o, int l1, int l2, int n, int m) { char[] a = Mk(l1, i => (char)(i + 65)); S[] b = Mk(l2, i => new S { X = i, Y = i * 3 }); H = 0; F0 = m & 1; string e = ""; try { M25(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F25 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C26(StringBuilder o, int l1, int l2, int n, int m) { string a = new string(Mk(l1, i => (char)(i + 65))); char[] b = Mk(l2, i => (char)(i + 65)); H = 0; F0 = m & 1; string e = ""; try { M26(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F26 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C27(StringBuilder o, int l1, int l2, int n, int m) { int[] a = Mk(l1, i => i * i + 7); int[] b = Mk(l2, i => i * i + 7); H = 0; F0 = m & 1; string e = ""; try { M27(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F27 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C28(StringBuilder o, int l1, int l2, int n, int m) { string[] a = Mk(l1, i => new string('x', i)); string[] b = Mk(l2, i => new string('x', i)); H = 0; F0 = m & 1; string e = ""; try { M28(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F28 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C29(StringBuilder o, int l1, int l2, int n, int m) { string a = new string(Mk(l1, i => (char)(i + 97))); string b = new string(Mk(l2, i => (char)(i + 97))); H = 0; F0 = m & 1; string e = ""; try { M29(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F29 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C30(StringBuilder o, int l1, int l2, int n, int m) { S[] a = Mk(l1, i => new S { X = i, Y = i * 3 }); S[] b = Mk(l2, i => new S { X = i, Y = i * 3 }); H = 0; F0 = m & 1; string e = ""; try { M30(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F30 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C31(StringBuilder o, int l1, int l2, int n, int m) { string a = new string(Mk(l1, i => (char)(i + 97))); string b = new string(Mk(l2, i => (char)(i + 97))); H = 0; F0 = m & 1; string e = ""; try { M31(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F31 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C32(StringBuilder o, int l1, int l2, int n, int m) { long[] a = Mk(l1, i => i * 0x100000007L); string[] b = Mk(l2, i => new string('x', i)); H = 0; F0 = m & 1; string e = ""; try { M32(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F32 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C33(StringBuilder o, int l1, int l2, int n, int m) { int[] a = Mk(l1, i => i * i + 7); int[] b = Mk(l2, i => i * i + 7); H = 0; F0 = m & 1; string e = ""; try { M33(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F33 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C34(StringBuilder o, int l1, int l2, int n, int m) { int[][] a = Mk(l1, i => new int[i]); int[][] b = Mk(l2, i => new int[i]); H = 0; F0 = m & 1; string e = ""; try { M34(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F34 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C35(StringBuilder o, int l1, int l2, int n, int m) { double[] a = Mk(l1, i => i * 3.0); string b = new string(Mk(l2, i => (char)(i + 65))); H = 0; F0 = m & 1; string e = ""; try { M35(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F35 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C36(StringBuilder o, int l1, int l2, int n, int m) { byte[] a = Mk(l1, i => (byte)(i * 7)); byte[] b = Mk(l2, i => (byte)(i * 7)); H = 0; F0 = m & 1; string e = ""; try { M36(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F36 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C37(StringBuilder o, int l1, int l2, int n, int m) { double[] a = Mk(l1, i => i * 3.0); double[] b = Mk(l2, i => i * 3.0); H = 0; F0 = m & 1; string e = ""; try { M37(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F37 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C38(StringBuilder o, int l1, int l2, int n, int m) { string a = new string(Mk(l1, i => (char)(i + 65))); char[] b = Mk(l2, i => (char)(i + 65)); H = 0; F0 = m & 1; string e = ""; try { M38(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F38 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
  static void C39(StringBuilder o, int l1, int l2, int n, int m) { string[] a = Mk(l1, i => new string('x', i)); int[] b = Mk(l2, i => i * 5 + 1); H = 0; F0 = m & 1; string e = ""; try { M39(a, b, n, m); } catch (Exception x) { e = x.GetType().Name; } o.Append("F39 ").Append(H.ToString("x")).Append(' ').Append(e).Append(' ').Append(Show(a)).Append(' ').Append(Show(b)).Append(' ').Append(F1).Append('\n'); }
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
