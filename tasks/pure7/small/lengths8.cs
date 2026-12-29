using System; using System.Runtime.CompilerServices;
#pragma warning disable
public class C { public int[] A; public short[] B; public C Next; }
public static class P {
  static uint seed; static int Rn(int n) { seed = seed * 1664525 + 1013904223; return (int)((seed >> 8) % (uint)n); }
  static T[] Mk<T>(int r, Func<int, T> f) { var a = new T[r < 9 ? 16 : r < 11 ? 17 : 16 + Rn(3)]; for (int i = 0; i < a.Length; i++) a[i] = f(Rn(i % 3 == 0 ? 1000000 : 100)); return a; }
  static C MkC(int r) => new C { A = Mk(r, x => x), B = Mk(r, x => (short)x) };
  static long H(Array a) { long h = 17; foreach (object o in a) h = h * 31 + Convert.ToInt64(o); return h; }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M0(byte[] a0, long[] a1, int[] a2, int[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i0_0_0 = 1; i0_0_0 < m; i0_0_0 += 1)
    {
      r = r * 13 + (int)s[i0_0_0];
      for (int i0_3_1 = Math.Min(c.A.Length, n) - 1; i0_3_1 >= 0; i0_3_1 -= 3)
      {
        if ((int)s[s.Length - 1 - i0_3_1] == r) continue;
        r = r * 5 + (int)a0[i0_0_0];
      }
    }
    r += (int)a3[(int)((uint)3 / 2)];
    for (int i0_10_0 = 0; i0_10_0 < Math.Min(a0.Length, m); i0_10_0 += 2)
    {
      r ^= (int)s[s.Length - 1 - i0_10_0] + (int)a1[a1.Length - 1 - i0_10_0] * 7;
      r += a3.Length - i0_10_0;
      a2[a2.Length - 1 - i0_10_0] = unchecked((int)(r + i0_10_0));
      for (int i0_15_1 = s.Length - 1; i0_15_1 >= 2; i0_15_1 -= 1)
      {
        r = r * 17 + (int)a3[(a3.Length - 1 - i0_15_1) & 15];
        r += a0.Length - i0_10_0;
        if ((int)a1[a1.Length - 1 - i0_10_0 / 2] == (int)a3[a3.Length - 1 - i0_10_0 / 2]) continue;
        r = r * 31 + (int)a1[i0_10_0];
      }
    }
    r ^= a3.Length * 3;
    int ui0_24_0 = Math.Min(a0.Length, m);
    for (int i0_24_0 = 2; i0_24_0 < ui0_24_0; i0_24_0 += 1)
    {
      r = r * 13 + (int)a3[i0_24_0];
      r = r * 31 + (int)a3[i0_24_0];
      r = r * 31 + (int)a3[a3.Length - i0_24_0 - 1];
      n ^= 1;
      for (int i0_31_1 = 0; i0_31_1 < Math.Min(a2.Length, n); i0_31_1 += 3)
      {
        r = r * 5 + (int)s[s.Length / 2 - i0_24_0 / 4];
        if ((int)a3[a3.Length - 2 - i0_31_1] != i0_24_0) continue;
      }
    }
    r ^= a3.Length * 5;
    return r;
  }
  static void R0(int r) { seed = (uint)(0 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (int)x); var a3 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M0(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("0 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M1(long[] a0, byte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 1 - (n & 7)];
    int i1_1_0 = -1;
    while (++i1_1_0 < a1.Length)
    {
      r ^= (int)a1[(i1_1_0 + 5) & 15] + (int)a0[i1_1_0] * 7;
      r = r * 31 + (int)a0[a0.Length - 1 - i1_1_0];
    }
    r += (int)a0[n & 7];
    int i1_8_0 = -1;
    while (++i1_8_0 < Math.Min(a1.Length, n))
    {
      r = r * 13 + (int)a0[i1_8_0];
      for (int i1_12_1 = 0; i1_12_1 < 12; i1_12_1 += 2)
      {
        r += n;
        r = r * 31 + (int)a0[a0.Length - 1 - i1_12_1];
      }
    }
    int ui1_18_0 = Math.Min(a0.Length, m);
    for (int i1_18_0 = 2; i1_18_0 < ui1_18_0; i1_18_0 += 1)
    {
      r = r * 13 + (int)a1[i1_18_0];
      int ui1_22_1 = a0.Length;
      for (int i1_22_1 = 2; i1_22_1 < ui1_22_1; i1_22_1 += 1)
      {
        r = r * 17 + (int)a1[(a1.Length - 1 - i1_22_1) & 15];
        r ^= (int)a1[i1_18_0] + (int)a0[i1_18_0] * 3;
      }
    }
    return r;
  }
  static void R1(int r) { seed = (uint)(1 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M1(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("1 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M2(byte[] a0, sbyte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 1 - 0];
    for (int i2_1_0 = 2; i2_1_0 < Math.Min(m, 14); i2_1_0 += 3)
    {
      r = r * 13 + (int)s[i2_1_0];
      int ui2_4_1 = Math.Min(n, 15);
      for (int i2_4_1 = 0; i2_4_1 < ui2_4_1; i2_4_1 += 1)
      {
        r = r * 31 + (int)a0[a0.Length - 2 - i2_4_1];
      }
    }
    for (int i2_10_0 = 0; i2_10_0 < a0.Length; i2_10_0 += 1)
    {
      c = c.Next;
      for (int i2_13_1 = 1; i2_13_1 < Math.Min(m, 15); i2_13_1 += 1)
      {
        r = r * 5 + (int)a1[a1.Length - i2_10_0 - 1];
        r = r * 31 + (int)a1[a1.Length - 1 - i2_13_1];
      }
    }
    r ^= a1.Length * 3;
    return r;
  }
  static void R2(int r) { seed = (uint)(2 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M2(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("2 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M3(long[] a0, byte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 1 - (n & 7)];
    for (int i3_1_0 = 2; i3_1_0 < Math.Min(s.Length, n); i3_1_0 += 1)
    {
      r = r * 13 + (int)a0[i3_1_0];
      int i3_4_1 = -1;
      while (++i3_4_1 < c.A.Length)
      {
        r = r * 31 + (int)a0[a0.Length - 2 - i3_4_1];
        r = r * 31 + (int)a0[a0.Length - 2 - i3_4_1];
      }
    }
    return r;
  }
  static void R3(int r) { seed = (uint)(3 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M3(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("3 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M4(sbyte[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[(int)((uint)n & 7 / 2)];
    for (int i4_1_0 = 0; i4_1_0 < a1.Length; i4_1_0 += 1)
    {
      r = r * 31 + (int)a0[^(i4_1_0 + 1)];
      for (int i4_4_1 = Math.Min(a1.Length, m) - 1; i4_4_1 >= 0; i4_4_1 -= 2)
      {
        if ((int)a0[a0.Length - 2 - i4_4_1] < r) r += 5;
      }
    }
    return r;
  }
  static void R4(int r) { seed = (uint)(4 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M4(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("4 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M5(long[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int i5_0_0 = -1;
    while (++i5_0_0 < Math.Min(a1.Length, m))
    {
      r = r * 13 + (int)a1[i5_0_0];
      a1[i5_0_0] += unchecked((int)(i5_0_0 + 1));
      for (int i5_5_1 = 2; i5_5_1 < Math.Min(a1.Length, n); i5_5_1 += 2)
      {
        r += n;
        r = r * 31 + (int)s[s.Length - 1 - i5_5_1];
      }
    }
    r ^= s.Length * 3;
    return r;
  }
  static void R5(int r) { seed = (uint)(5 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M5(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("5 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M6(long[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i6_0_0 = 1; i6_0_0 < Math.Min(n, 14); i6_0_0 += 2)
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i6_0_0];
      m -= 1;
      for (int i6_4_1 = 0; i6_4_1 < Math.Min(a0.Length, n); i6_4_1 += 1)
      {
        r = r * 17 + (int)a1[a1.Length / 2 - i6_4_1 / 4];
        r = r * 31 + (int)a1[^(i6_0_0 + 1)];
      }
    }
    return r;
  }
  static void R6(int r) { seed = (uint)(6 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M6(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("6 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M7(ushort[] a0, long[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[3];
    int i7_1_0 = -1;
    while (++i7_1_0 < Math.Min(m, 14))
    {
      r = r * 13 + (int)a1[i7_1_0];
      int ui7_5_1 = Math.Min(s.Length, m);
      for (int i7_5_1 = 1; i7_5_1 < ui7_5_1; i7_5_1 += 1)
      {
        r = r * 31 + (int)a1[a1.Length - 2 - i7_5_1];
      }
    }
    return r;
  }
  static void R7(int r) { seed = (uint)(7 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M7(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("7 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M8(int[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i8_0_0 = s.Length - 1; i8_0_0 >= 1; i8_0_0 -= 1)
    {
      a0[a0.Length - 1 - i8_0_0 / 2] += unchecked((int)(i8_0_0 + 1));
      a0[^(i8_0_0 + 1)] = unchecked((int)(r + i8_0_0));
      for (int i8_4_1 = 0; i8_4_1 < Math.Min(n, 15); i8_4_1 += 2)
      {
        a0[a0.Length - 1 - i8_4_1] += unchecked((int)(r + 1));
        c = c.Next;
        r += n;
      }
    }
    return r;
  }
  static void R8(int r) { seed = (uint)(8 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M8(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("8 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M9(ushort[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i9_0_0 = 0; i9_0_0 < 12; i9_0_0 += 1)
    {
      r ^= (int)a0[(i9_0_0 + 1) & 15] + (int)c.A[i9_0_0] * 3;
      if ((int)c.A[(i9_0_0 + 2) & 15] == (int)a1[i9_0_0]) continue;
      r = r * 31 + (int)a1[i9_0_0 & 7];
      int i9_5_1 = -1;
      while (++i9_5_1 < n)
      {
        r = r * 5 + (int)a0[a0.Length - i9_0_0 - 1];
        r = r * 5 + (int)a0[(a0.Length - 1 - i9_0_0) & 15];
        r ^= (int)c.A[c.A.Length - 2 - i9_5_1] * 7 + (int)a1[(int)((uint)i9_0_0 / 2)];
      }
    }
    r += (int)a0[n & 7];
    for (int i9_14_0 = n - 1; i9_14_0 >= 0; i9_14_0 -= 2)
    {
      r = r * 13 + (int)a0[i9_14_0];
      r = r * 31 + (int)c.A[c.A.Length - 1];
      if ((int)a0[i9_14_0] < i9_14_0) continue;
      for (int i9_19_1 = 1; i9_19_1 < (n & 15); i9_19_1 += 2)
      {
        r = r * 17 + (int)a0[(a0.Length - 1 - i9_19_1) & 15];
        a1[a1.Length - 1 - i9_14_0] += unchecked((int)(i9_14_0 + 1));
        r = r * 31 + (int)c.A[(c.A.Length - 1 - i9_19_1) & 15];
      }
    }
    r ^= a0.Length * 5;
    return r;
  }
  static void R9(int r) { seed = (uint)(9 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M9(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("9 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M10(sbyte[] a0, int[] a1, byte[] a2, uint[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[(a1.Length - 1 - 0) & 15];
    int i10_1_0 = -1;
    while (++i10_1_0 < 12)
    {
      a0[i10_1_0] += unchecked((sbyte)(i10_1_0 + 1));
      r = r * 31 + (int)a3[a3.Length - 1 - i10_1_0];
      a1[a1.Length - i10_1_0 - 1] = unchecked((int)(r + i10_1_0));
      for (int i10_7_1 = 2; i10_7_1 < a0.Length; i10_7_1 += 1)
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i10_7_1];
        r ^= (int)a2[a2.Length - 1 - i10_7_1] + (int)a3[(a3.Length - 1 - i10_7_1) & 15] * 3;
      }
    }
    int i10_13_0 = -1;
    while (++i10_13_0 < n)
    {
      r = r * 31 + (int)a0[i10_13_0 & 3];
    }
    r ^= a0.Length * 3;
    r += (int)a1[0];
    for (int i10_20_0 = a2.Length - 1; i10_20_0 >= 0; i10_20_0 -= 1)
    {
      r = r * 13 + (int)a1[i10_20_0];
      a2[a2.Length - 1 - i10_20_0] += unchecked((byte)(i10_20_0 + 1));
      int i10_24_1 = -1;
      while (++i10_24_1 < Math.Min(n, 14))
      {
        if ((int)a1[a1.Length - 1 - i10_24_1] < i10_20_0) r += 5;
        r = r * 31 + (int)a1[a1.Length - 1 - i10_24_1];
        r = r * 31 + (int)a1[a1.Length - 1 - i10_24_1];
      }
    }
    return r;
  }
  static void R10(int r) { seed = (uint)(10 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (byte)x); var a3 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M10(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("10 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M11(int[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[n & 7];
    int i11_1_0 = -1;
    while (++i11_1_0 < m)
    {
      r = r * 31 + (int)a0[a0.Length - i11_1_0 - 1];
      r = r * 31 + (int)a0[a0.Length - 1 - i11_1_0];
      a1[i11_1_0] += unchecked((ushort)(i11_1_0 + 1));
      for (int i11_7_1 = a1.Length - 1; i11_7_1 >= 0; i11_7_1 -= 1)
      {
        r = r * 13 + (int)a0[i11_7_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i11_7_1];
        if ((int)a0[a0.Length - 1 - i11_7_1] < i11_7_1) r ^= i11_7_1;
        if ((int)a0[a0.Length - i11_1_0 - 1] != (int)a0[(int)((uint)i11_1_0 / 2)]) continue;
        for (int i11_13_2 = 2; i11_13_2 < Math.Min(m, 14); i11_13_2 += 1)
        {
          r ^= (int)a0[a0.Length - 1 - i11_13_2] * 7 + (int)a0[a0.Length / 2 - i11_7_1 / 4];
          r = r * 31 + (int)a0[a0.Length - 1 - i11_13_2];
        }
      }
    }
    for (int i11_20_0 = 0; i11_20_0 < a0.Length; i11_20_0 += 1)
    {
      r = r * 13 + (int)a1[i11_20_0];
      int i11_23_1 = -1;
      while (++i11_23_1 < n)
      {
        r = r * 31 + (int)a1[a1.Length - 1 - i11_23_1];
        r = r * 5 + (int)a0[i11_20_0];
      }
    }
    r ^= a1.Length * 5;
    return r;
  }
  static void R11(int r) { seed = (uint)(11 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M11(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("11 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M12(long[] a0, uint[] a1, uint[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int ui12_0_0 = a0.Length;
    for (int i12_0_0 = 1; i12_0_0 < ui12_0_0; i12_0_0 += 3)
    {
      r = r * 31 + (int)a1[i12_0_0];
      n ^= 1;
      r ^= (int)a1[a1.Length / 2 - i12_0_0 / 4] + (int)a0[i12_0_0] * 3;
      int ui12_6_1 = (n & 15);
      for (int i12_6_1 = 1; i12_6_1 < ui12_6_1; i12_6_1 += 1)
      {
        r ^= (int)a1[a1.Length - 2 - i12_6_1] * 7 + (int)a1[(i12_0_0 + 5) & 15];
        a1[a1.Length - 2 - i12_6_1] = unchecked((uint)(r));
        if ((int)a1[a1.Length - 2 - i12_6_1] > i12_0_0) r--;
      }
    }
    r ^= a1.Length * 3;
    r += (int)a2[(a2.Length - 1 - 0) & 15];
    int ui12_16_0 = 12;
    for (int i12_16_0 = 0; i12_16_0 < ui12_16_0; i12_16_0 += 1)
    {
      r = r * 13 + (int)a2[i12_16_0];
      a2[a2.Length - 1 - i12_16_0] += unchecked((uint)(i12_16_0 + 1));
      r ^= (int)a2[i12_16_0] + (int)a1[a1.Length - 1 - i12_16_0 / 2] * 3;
      r = r * 31 + (int)a1[a1.Length - 1 - i12_16_0];
      for (int i12_23_1 = 1; i12_23_1 < a0.Length; i12_23_1 += 1)
      {
        r = r * 17 + (int)a2[a2.Length - 1 - i12_23_1];
        a1[(a1.Length - 1 - i12_16_0) & 15] += unchecked((uint)(i12_16_0 + 1));
        r = r * 31 + (int)a2[a2.Length - 1 - i12_23_1];
      }
    }
    for (int i12_30_0 = 2; i12_30_0 < n; i12_30_0 += 2)
    {
      r += a1.Length - i12_30_0;
      r ^= (int)a1[a1.Length - 1 - i12_30_0] + (int)a0[i12_30_0] * 7;
      r = r * 31 + (int)a1[a1.Length - 1 - i12_30_0];
      int ui12_35_1 = Math.Min(m, 14);
      for (int i12_35_1 = 0; i12_35_1 < ui12_35_1; i12_35_1 += 1)
      {
        r = r * 17 + (int)a1[a1.Length - i12_35_1 - 1];
        r = r * 31 + (int)a1[a1.Length - i12_30_0 - 1];
      }
    }
    r ^= a1.Length * 5;
    return r;
  }
  static void R12(int r) { seed = (uint)(12 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (uint)x); var a2 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M12(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("12 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M13(byte[] a0, long[] a1, sbyte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)s[3 & 7];
    for (int i13_1_0 = Math.Min(a2.Length, n) - 1; i13_1_0 >= 0; i13_1_0 -= 2)
    {
      r = r * 31 + (int)s[i13_1_0];
      r = r * 31 + (int)c.A[c.A.Length - 1 - i13_1_0];
      m ^= 1;
      int i13_6_1 = -1;
      while (++i13_6_1 < Math.Min(a1.Length, n))
      {
        r = r * 5 + (int)a1[a1.Length - 1];
        r = r * 31 + (int)s[s.Length - 1 - i13_6_1];
      }
    }
    r += (int)a2[a2.Length - 1 - (n & 7) / 2];
    for (int i13_14_0 = 2; i13_14_0 < a0.Length; i13_14_0 += 1)
    {
      r = r * 13 + (int)a2[i13_14_0];
      a2[i13_14_0 & 7] += unchecked((sbyte)(i13_14_0 + 1));
      for (int i13_18_1 = 0; i13_18_1 < a0.Length; i13_18_1 += 2)
      {
        r = r * 17 + (int)a2[a2.Length - 1 - i13_18_1];
        r = r * 31 + (int)a2[a2.Length - 1 - i13_14_0];
        r = r * 31 + (int)a0[i13_14_0];
      }
    }
    for (int i13_25_0 = (n & 15) - 1; i13_25_0 >= 0; i13_25_0 -= 1)
    {
      r = r * 13 + (int)a0[i13_25_0];
      for (int i13_28_1 = 1; i13_28_1 < Math.Min(m, 14); i13_28_1 += 1)
      {
        r ^= (int)a0[a0.Length - 2 - i13_28_1] * 7 + (int)a0[a0.Length - 1 - i13_25_0];
      }
    }
    return r;
  }
  static void R13(int r) { seed = (uint)(13 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M13(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("13 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M14(short[] a0, ushort[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i14_0_0 = 2; i14_0_0 < Math.Min(n, 14); i14_0_0 += 2)
    {
      r = r * 13 + (int)c.A[i14_0_0];
      for (int i14_3_1 = 0; i14_3_1 < m; i14_3_1 += 2)
      {
        c = c.Next;
        r = r * 31 + (int)c.A[c.A.Length - 1 - i14_3_1];
      }
    }
    r ^= c.A.Length * 3;
    return r;
  }
  static void R14(int r) { seed = (uint)(14 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M14(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("14 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M15(int[] a0, long[] a1, short[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[0];
    for (int i15_1_0 = 0; i15_1_0 < a1.Length; i15_1_0 += 1)
    {
      r = r * 13 + (int)a0[i15_1_0];
      int ui15_4_1 = c.A.Length;
      for (int i15_4_1 = 0; i15_4_1 < ui15_4_1; i15_4_1 += 2)
      {
        r = r * 31 + (int)a0[a0.Length - 1 - i15_4_1];
        if ((int)a0[a0.Length - 1 - i15_4_1] < i15_1_0) r--;
        r ^= (int)a0[a0.Length - 1 - i15_4_1] * 7 + (int)a0[i15_1_0];
      }
    }
    return r;
  }
  static void R15(int r) { seed = (uint)(15 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M15(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("15 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M16(int[] a0, short[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[0];
    int i16_1_0 = -1;
    while (++i16_1_0 < Math.Min(n, 16))
    {
      if ((int)a1[a1.Length - 1 - i16_1_0] > r) r--;
      r = r * 31 + (int)a1[a1.Length - 1 - i16_1_0];
      r = r * 31 + (int)a1[a1.Length - 1 - i16_1_0];
    }
    int ui16_8_0 = Math.Min(a0.Length, n);
    for (int i16_8_0 = 2; i16_8_0 < ui16_8_0; i16_8_0 += 2)
    {
      r = r * 13 + (int)c.A[i16_8_0];
      int i16_12_1 = -1;
      while (++i16_12_1 < a0.Length)
      {
        r = r * 13 + (int)c.A[i16_12_1];
        r = r * 31 + (int)a1[a1.Length - 1 - i16_8_0 / 2];
        int i16_17_2 = -1;
        while (++i16_17_2 < Math.Min(m, 16))
        {
          r = r * 17 + (int)c.A[c.A.Length - 1 - i16_17_2];
          a0[a0.Length - 2] = unchecked((int)(r + i16_12_1));
          r = r * 31 + (int)c.A[c.A.Length - 1 - i16_12_1];
        }
      }
    }
    r ^= c.A.Length * 3;
    int i16_27_0 = -1;
    while (++i16_27_0 < a0.Length)
    {
      r = r * 13 + (int)c.A[i16_27_0];
      int i16_31_1 = -1;
      while (++i16_31_1 < m)
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i16_31_1];
        r += n;
        r = r * 31 + (int)c.A[c.A.Length - 1 - i16_27_0];
      }
    }
    return r;
  }
  static void R16(int r) { seed = (uint)(16 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M16(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("16 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M17(int[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)c.A[3];
    for (int i17_1_0 = 1; i17_1_0 < a1.Length; i17_1_0 += 1)
    {
      r ^= (int)c.A[c.A.Length - 1 - i17_1_0] + (int)c.A[^(i17_1_0 + 1)] * 7;
      r = r * 31 + (int)a0[a0.Length - 1 - i17_1_0];
      a0[i17_1_0] = unchecked((int)(r + i17_1_0));
      int ui17_6_1 = Math.Min(n, 14);
      for (int i17_6_1 = 1; i17_6_1 < ui17_6_1; i17_6_1 += 1)
      {
        r = r * 13 + (int)a1[i17_6_1];
        int ui17_10_2 = Math.Min(n, 16);
        for (int i17_10_2 = 0; i17_10_2 < ui17_10_2; i17_10_2 += 1)
        {
          r = r * 31 + (int)c.A[c.A.Length - 1 - i17_10_2];
        }
      }
    }
    r += (int)c.A[0];
    for (int i17_18_0 = 0; i17_18_0 < Math.Min(a0.Length, n); i17_18_0 += 3)
    {
      a1[(i17_18_0 + 1) & 15] = unchecked((long)(r + i17_18_0));
      for (int i17_21_1 = 2; i17_21_1 < Math.Min(m, 15); i17_21_1 += 1)
      {
        r = r * 17 + (int)c.A[c.A.Length - i17_21_1 - 1];
        r ^= (int)s[(i17_21_1 + 5) & 15] + (int)a0[a0.Length - 1 - i17_21_1] * 7;
        r ^= (int)c.A[i17_18_0] + (int)s[i17_18_0] * 3;
      }
    }
    return r;
  }
  static void R17(int r) { seed = (uint)(17 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M17(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("17 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M18(short[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[(n & 7 + 1) & 15];
    int i18_1_0 = -1;
    while (++i18_1_0 < c.A.Length)
    {
      r = r * 5 + (int)c.A[c.A.Length - 1 - 3];
      r = r * 31 + (int)a0[a0.Length - 1 - i18_1_0];
    }
    for (int i18_7_0 = 2; i18_7_0 < a1.Length; i18_7_0 += 3)
    {
      r = r * 13 + (int)a0[i18_7_0];
      for (int i18_10_1 = c.A.Length - 1; i18_10_1 >= 0; i18_10_1 -= 1)
      {
        r = r * 13 + (int)a0[i18_10_1];
        r += n;
        a0[(i18_7_0 + 1) & 15] += unchecked((short)(i18_7_0 + 1));
        for (int i18_15_2 = 0; i18_15_2 < (n & 15); i18_15_2 += 1)
        {
          r = r * 31 + (int)a0[a0.Length - 1 - i18_15_2];
          r = r * 5 + (int)c.A[i18_10_1];
        }
      }
    }
    return r;
  }
  static void R18(int r) { seed = (uint)(18 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M18(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("18 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M19(long[] a0, sbyte[] a1, short[] a2, ushort[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    int i19_0_0 = -1;
    while (++i19_0_0 < Math.Min(n, 15))
    {
      n ^= 1;
      r = r * 31 + (int)a0[a0.Length - i19_0_0 - 1];
      r = r * 31 + (int)a0[i19_0_0];
      int i19_6_1 = -1;
      while (++i19_6_1 < Math.Min(n, 16))
      {
        r = r * 31 + (int)a1[a1.Length - 1 - i19_6_1];
        a1[a1.Length - 1 - i19_6_1] = unchecked((sbyte)(r));
        a1[a1.Length - 1 - i19_6_1] += unchecked((sbyte)(r + 1));
      }
    }
    r ^= a1.Length * 5;
    return r;
  }
  static void R19(int r) { seed = (uint)(19 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (short)x); var a3 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M19(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("19 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M20(int[] a0, int[] a1, uint[] a2, int[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i20_0_0 = Math.Min(a2.Length, m) - 1; i20_0_0 >= 2; i20_0_0 -= 1)
    {
      c = c.Next;
      if ((int)a3[i20_0_0] != (int)a0[a0.Length - 1 - i20_0_0 / 2]) r += 5;
      for (int i20_4_1 = 12 - 1; i20_4_1 >= 1; i20_4_1 -= 1)
      {
        r = r * 31 + (int)a0[a0.Length - 2 - i20_4_1];
        r = r * 31 + (int)a0[a0.Length - 2 - i20_4_1];
        r = r * 31 + (int)a0[a0.Length - 2 - i20_4_1];
      }
    }
    for (int i20_11_0 = 0; i20_11_0 < (n & 15); i20_11_0 += 3)
    {
      a0[a0.Length - 1 - i20_11_0] += unchecked((int)(r + 1));
    }
    int ui20_15_0 = 12;
    for (int i20_15_0 = 0; i20_15_0 < ui20_15_0; i20_15_0 += 1)
    {
      r = r * 31 + (int)a3[(i20_15_0 + 2) & 15];
      a3[a3.Length - 1 - i20_15_0] = unchecked((int)(r + i20_15_0));
      r = r * 31 + (int)a3[i20_15_0];
      for (int i20_21_1 = Math.Min(a2.Length, m) - 1; i20_21_1 >= 0; i20_21_1 -= 1)
      {
        r = r * 17 + (int)a3[a3.Length - 1 - i20_21_1];
        r = r * 31 + (int)a3[i20_21_1];
        r += n;
        a0[(int)((uint)i20_21_1 / 2)] += unchecked((int)(i20_21_1 + 1));
      }
    }
    return r;
  }
  static void R20(int r) { seed = (uint)(20 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (uint)x); var a3 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M20(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("20 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M21(ushort[] a0, ushort[] a1, uint[] a2, long[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i21_0_0 = 0; i21_0_0 < Math.Min(m, 14); i21_0_0 += 1)
    {
      r = r * 13 + (int)s[i21_0_0];
      for (int i21_3_1 = 1; i21_3_1 < Math.Min(c.A.Length, m); i21_3_1 += 1)
      {
        r ^= (int)s[s.Length - 1 - i21_3_1] * 3 + (int)a0[a0.Length - 1 - i21_0_0];
        r ^= (int)s[s.Length - 1 - i21_3_1] * 3 + (int)a1[a1.Length - 1 - i21_0_0];
      }
    }
    r += (int)a2[0];
    for (int i21_10_0 = 0; i21_10_0 < Math.Min(m, 16); i21_10_0 += 2)
    {
      r = r * 13 + (int)a3[i21_10_0];
      int ui21_13_1 = Math.Min(m, 16);
      for (int i21_13_1 = 2; i21_13_1 < ui21_13_1; i21_13_1 += 1)
      {
        r = r * 31 + (int)a2[a2.Length - 1 - i21_13_1];
        r = r * 31 + (int)a2[a2.Length - 1 - i21_13_1];
        a2[a2.Length - 1 - i21_13_1] += unchecked((uint)(r + 1));
      }
    }
    for (int i21_21_0 = 1; i21_21_0 < 12; i21_21_0 += 1)
    {
      a1[a1.Length - 1 - i21_21_0] += unchecked((ushort)(r + 1));
      r ^= (int)a1[a1.Length - 1 - i21_21_0] * 3 + (int)c.A[(3 + 2) & 15];
      c = c.Next;
    }
    r ^= a1.Length * 5;
    return r;
  }
  static void R21(int r) { seed = (uint)(21 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => (uint)x); var a3 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M21(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("21 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M22(byte[] a0, long[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[3];
    for (int i22_1_0 = a0.Length - 1; i22_1_0 >= 0; i22_1_0 -= 2)
    {
      r = r * 13 + (int)a1[i22_1_0];
      for (int i22_4_1 = 2; i22_4_1 < n; i22_4_1 += 1)
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i22_4_1];
        r = r * 31 + (int)a1[a1.Length - i22_1_0 - 1];
        a0[a0.Length - 1 - i22_1_0] += unchecked((byte)(i22_1_0 + 1));
      }
    }
    r += (int)a0[0];
    for (int i22_12_0 = 0; i22_12_0 < a1.Length; i22_12_0 += 1)
    {
      if ((int)s[(s.Length - 1 - i22_12_0) & 15] < i22_12_0) r--;
      r = r * 31 + (int)a2[i22_12_0 & 3];
      r = r * 31 + (int)a2[^(i22_12_0 + 1)];
    }
    r ^= a0.Length * 5;
    r += (int)a0[a0.Length - 1 - 0 / 2];
    for (int i22_20_0 = 0; i22_20_0 < (n & 15); i22_20_0 += 2)
    {
      r = r * 13 + (int)a0[i22_20_0];
      int ui22_23_1 = Math.Min(n, 14);
      for (int i22_23_1 = 1; i22_23_1 < ui22_23_1; i22_23_1 += 1)
      {
        r += n;
        r = r * 31 + (int)a0[a0.Length - 1 - i22_23_1];
      }
    }
    return r;
  }
  static void R22(int r) { seed = (uint)(22 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M22(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("22 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M23(int[] a0, long[] a1, byte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[^((n & 7) + 1)];
    int i23_1_0 = -1;
    while (++i23_1_0 < Math.Min(a0.Length, m))
    {
      a0[(i23_1_0 + 5) & 15] += unchecked((int)(i23_1_0 + 1));
      int ui23_5_1 = 12;
      for (int i23_5_1 = 0; i23_5_1 < ui23_5_1; i23_5_1 += 2)
      {
        r = r * 31 + (int)a1[a1.Length - 2 - i23_5_1];
        r ^= (int)a1[a1.Length - 2 - i23_5_1] * 7 + (int)a2[i23_1_0];
        r = r * 31 + (int)a1[a1.Length - 2 - i23_5_1];
      }
    }
    r += (int)a1[a1.Length - 1 - 0];
    for (int i23_14_0 = Math.Min(a0.Length, m) - 1; i23_14_0 >= 0; i23_14_0 -= 3)
    {
      r = r * 13 + (int)a1[i23_14_0];
      for (int i23_17_1 = 0; i23_17_1 < (n & 15); i23_17_1 += 1)
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i23_17_1];
        r = r * 31 + (int)a1[i23_14_0 & 7];
        r = r * 31 + (int)a1[i23_14_0 & 7];
        r ^= (int)a2[a2.Length - 1 - i23_14_0 / 2] + (int)a1[(i23_14_0 + 5) & 15] * 7;
      }
    }
    r ^= a1.Length * 5;
    r += (int)a2[a2.Length - 1 - 0];
    for (int i23_27_0 = 0; i23_27_0 < a1.Length; i23_27_0 += 1)
    {
      r = r * 5 + (int)a0[a0.Length - 1 - (n & 7)];
      a2[a2.Length - 2 - i23_27_0] = unchecked((byte)(r));
      a2[a2.Length - 2 - i23_27_0] += unchecked((byte)(r + 1));
    }
    r ^= a2.Length * 5;
    return r;
  }
  static void R23(int r) { seed = (uint)(23 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M23(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("23 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M24(byte[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[(n & 7 + 1) & 15];
    int ui24_1_0 = Math.Min(a0.Length, m);
    for (int i24_1_0 = 0; i24_1_0 < ui24_1_0; i24_1_0 += 1)
    {
      r = r * 13 + (int)a1[i24_1_0];
      m -= 1;
      r ^= (int)a1[a1.Length / 2 - i24_1_0 / 4] + (int)a0[a0.Length - 1 - i24_1_0 / 2] * 7;
      r ^= (int)a1[a1.Length - i24_1_0 - 1] + (int)a0[i24_1_0] * 3;
      for (int i24_8_1 = 0; i24_8_1 < a0.Length; i24_8_1 += 3)
      {
        r ^= (int)a1[a1.Length - 2 - i24_8_1] * 7 + (int)a0[a0.Length - 1 - i24_1_0];
        r = r * 5 + (int)a1[a1.Length - 1 - i24_1_0];
        r = r * 31 + (int)a1[a1.Length - 2 - i24_8_1];
      }
    }
    for (int i24_15_0 = 1; i24_15_0 < (n & 15); i24_15_0 += 1)
    {
      r = r * 13 + (int)a1[i24_15_0];
      for (int i24_18_1 = 2; i24_18_1 < m; i24_18_1 += 3)
      {
        r = r * 17 + (int)a0[a0.Length - 1 - i24_18_1];
        r ^= (int)a1[i24_15_0] + (int)a0[a0.Length - 1 - i24_15_0] * 3;
        r = r * 31 + (int)a1[a1.Length - 1 - i24_15_0];
        a0[i24_18_1] = unchecked((byte)(r + i24_18_1));
      }
    }
    r += (int)a1[a1.Length - 1 - 0];
    for (int i24_27_0 = 2; i24_27_0 < Math.Min(a0.Length, n); i24_27_0 += 1)
    {
      r = r * 13 + (int)a1[i24_27_0];
      int ui24_30_1 = Math.Min(n, 15);
      for (int i24_30_1 = 2; i24_30_1 < ui24_30_1; i24_30_1 += 2)
      {
        a0[a0.Length - 1 - i24_27_0 / 2] = unchecked((byte)(r + i24_27_0));
        for (int i24_34_2 = 1; i24_34_2 < Math.Min(a0.Length, n); i24_34_2 += 1)
        {
          if ((int)a1[a1.Length - 2 - i24_34_2] < i24_30_1) r += 5;
        }
      }
    }
    return r;
  }
  static void R24(int r) { seed = (uint)(24 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M24(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("24 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M25(int[] a0, long[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int i25_0_0 = -1;
    while (++i25_0_0 < a1.Length)
    {
      r = r * 13 + (int)a0[i25_0_0];
      for (int i25_4_1 = 0; i25_4_1 < (n & 15); i25_4_1 += 1)
      {
        if ((int)a0[a0.Length - 1 - i25_4_1] > i25_0_0) continue;
        a0[a0.Length - 1 - i25_4_1] += unchecked((int)(r + 1));
      }
    }
    for (int i25_10_0 = Math.Min(m, 15) - 1; i25_10_0 >= 1; i25_10_0 -= 1)
    {
      r = r * 13 + (int)a2[i25_10_0];
      int i25_13_1 = -1;
      while (++i25_13_1 < a1.Length)
      {
        r ^= (int)a2[a2.Length - 1 - i25_10_0] + (int)a0[^(i25_10_0 + 1)] * 7;
        a1[i25_13_1] = unchecked((long)(r + i25_13_1));
        for (int i25_18_2 = 0; i25_18_2 < Math.Min(a0.Length, n); i25_18_2 += 2)
        {
          a2[a2.Length - 2 - i25_18_2] = unchecked((int)(r));
          r = r * 31 + (int)a2[a2.Length - 2 - i25_18_2];
        }
      }
    }
    return r;
  }
  static void R25(int r) { seed = (uint)(25 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M25(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("25 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M26(ushort[] a0, int[] a1, uint[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int i26_0_0 = -1;
    while (++i26_0_0 < n)
    {
      if ((int)a1[a1.Length - 1 - i26_0_0] != r) r += 5;
      a1[a1.Length - 1 - i26_0_0] += unchecked((int)(r + 1));
      if ((int)a1[a1.Length - 1 - i26_0_0] < 3) continue;
    }
    return r;
  }
  static void R26(int r) { seed = (uint)(26 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M26(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("26 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M27(short[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int i27_0_0 = -1;
    while (++i27_0_0 < Math.Min(m, 16))
    {
      r = r * 13 + (int)s[i27_0_0];
      r = r * 31 + (int)s[s.Length - 1 - i27_0_0];
      r = r * 31 + (int)a0[(i27_0_0 + 5) & 15];
      if ((int)a0[i27_0_0] != i27_0_0) r ^= i27_0_0;
      for (int i27_7_1 = Math.Min(a0.Length, m) - 1; i27_7_1 >= 0; i27_7_1 -= 1)
      {
        r = r * 31 + (int)s[s.Length - 2 - i27_7_1];
      }
    }
    int ui27_12_0 = Math.Min(n, 15);
    for (int i27_12_0 = 0; i27_12_0 < ui27_12_0; i27_12_0 += 2)
    {
      r = r * 13 + (int)s[i27_12_0];
      for (int i27_16_1 = 0; i27_16_1 < Math.Min(a0.Length, n); i27_16_1 += 1)
      {
        if ((int)s[s.Length - 1 - i27_16_1] == r) r--;
        r ^= (int)s[s.Length - 1 - i27_16_1] * 7 + (int)a1[i27_12_0];
      }
    }
    r ^= s.Length * 5;
    for (int i27_23_0 = 0; i27_23_0 < s.Length; i27_23_0 += 1)
    {
      a1[a1.Length - i27_23_0 - 1] = unchecked((int)(r + i27_23_0));
      r ^= (int)a0[i27_23_0 & 3] + (int)a0[^(i27_23_0 + 1)] * 3;
      a0[i27_23_0] = unchecked((short)(r + i27_23_0));
      for (int i27_28_1 = 1; i27_28_1 < a1.Length; i27_28_1 += 1)
      {
        c = c.Next;
        r = r * 31 + (int)a0[i27_23_0];
        for (int i27_32_2 = 0; i27_32_2 < s.Length; i27_32_2 += 1)
        {
          r = r * 31 + (int)a0[a0.Length - 1 - i27_32_2];
          c = c.Next;
          if ((int)a0[a0.Length - 1 - i27_32_2] < (int)a1[a1.Length - i27_28_1 - 1]) r += 5;
        }
      }
    }
    return r;
  }
  static void R27(int r) { seed = (uint)(27 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M27(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("27 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M28(int[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int i28_0_0 = -1;
    while (++i28_0_0 < (n & 15))
    {
      a1[a1.Length - 1 - i28_0_0] = unchecked((ushort)(r));
      if ((int)a1[a1.Length - 1 - i28_0_0] != (n & 7)) continue;
      if ((int)a1[a1.Length - 1 - i28_0_0] == (int)a1[(n & 7)]) r--;
    }
    r ^= a1.Length * 5;
    return r;
  }
  static void R28(int r) { seed = (uint)(28 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M28(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("28 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M29(int[] a0, int[] a1, ushort[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)c.A[(0 + 1) & 15];
    int ui29_1_0 = a1.Length;
    for (int i29_1_0 = 1; i29_1_0 < ui29_1_0; i29_1_0 += 1)
    {
      r ^= (int)c.A[c.A.Length - 2 - i29_1_0] * 3 + (int)a1[a1.Length / 2 - 3 / 4];
    }
    return r;
  }
  static void R29(int r) { seed = (uint)(29 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M29(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("29 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M30(sbyte[] a0, uint[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int ui30_0_0 = Math.Min(n, 16);
    for (int i30_0_0 = 2; i30_0_0 < ui30_0_0; i30_0_0 += 1)
    {
      r = r * 31 + (int)a0[a0.Length / 2 - i30_0_0 / 4];
      n -= 1;
      r ^= (int)a1[a1.Length - 1 - i30_0_0] + (int)a1[a1.Length - 1 - i30_0_0] * 3;
      for (int i30_6_1 = 1; i30_6_1 < Math.Min(a1.Length, m); i30_6_1 += 1)
      {
        r ^= (int)a0[a0.Length - 1 - i30_6_1] * 7 + (int)a0[i30_0_0];
        a0[a0.Length - 1 - i30_6_1] = unchecked((sbyte)(r));
        r = r * 31 + (int)a0[a0.Length - 1 - i30_6_1];
      }
    }
    return r;
  }
  static void R30(int r) { seed = (uint)(30 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M30(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("30 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M31(uint[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)c.A[c.A.Length - 1 - 0];
    for (int i31_1_0 = 1; i31_1_0 < Math.Min(a1.Length, m); i31_1_0 += 2)
    {
      r = r * 5 + (int)a0[a0.Length - 3 - 1];
      r = r * 31 + (int)c.A[c.A.Length - 1 - i31_1_0];
    }
    r ^= c.A.Length * 3;
    for (int i31_7_0 = 1; i31_7_0 < Math.Min(m, 14); i31_7_0 += 1)
    {
      r = r * 13 + (int)a0[i31_7_0];
      for (int i31_10_1 = 1; i31_10_1 < Math.Min(m, 14); i31_10_1 += 1)
      {
        r ^= (int)a0[a0.Length - 1 - i31_7_0] + (int)a1[a1.Length - 1 - i31_7_0] * 3;
        a1[(a1.Length - 1 - i31_7_0) & 15] += unchecked((ushort)(i31_7_0 + 1));
        if ((int)a0[i31_10_1 & 3] != i31_10_1) continue;
        for (int i31_15_2 = 2; i31_15_2 < Math.Min(m, 16); i31_15_2 += 1)
        {
          r = r * 31 + (int)a0[a0.Length - 1 - i31_15_2];
        }
      }
    }
    r += (int)a0[(n & 7 + 5) & 15];
    for (int i31_22_0 = 0; i31_22_0 < Math.Min(a1.Length, m); i31_22_0 += 3)
    {
      r = r * 13 + (int)c.A[i31_22_0];
      int i31_25_1 = -1;
      while (++i31_25_1 < a1.Length)
      {
        a0[a0.Length - 1 - i31_25_1] = unchecked((uint)(r));
        if ((int)a0[a0.Length - 1 - i31_25_1] != r) r += 5;
        r = r * 31 + (int)a0[a0.Length - 1 - i31_25_1];
      }
    }
    return r;
  }
  static void R31(int r) { seed = (uint)(31 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M31(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("31 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M32(uint[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[3];
    for (int i32_1_0 = 2; i32_1_0 < Math.Min(a0.Length, m); i32_1_0 += 3)
    {
      a0[i32_1_0] += unchecked((uint)(i32_1_0 + 1));
      r = r * 31 + (int)a1[a1.Length - 1 - i32_1_0 / 2];
      for (int i32_5_1 = 0; i32_5_1 < Math.Min(a0.Length, m); i32_5_1 += 1)
      {
        r ^= (int)a1[a1.Length - 1 - i32_5_1] * 7 + (int)a0[i32_1_0];
      }
    }
    return r;
  }
  static void R32(int r) { seed = (uint)(32 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M32(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("32 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M33(sbyte[] a0, byte[] a1, uint[] a2, short[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[3];
    for (int i33_1_0 = 0; i33_1_0 < c.A.Length; i33_1_0 += 3)
    {
      r = r * 31 + (int)a2[a2.Length - 2 - i33_1_0];
      r = r * 5 + (int)a1[a1.Length - 1 - (n & 7)];
    }
    for (int i33_6_0 = a1.Length - 1; i33_6_0 >= 0; i33_6_0 -= 1)
    {
      r = r * 13 + (int)a1[i33_6_0];
      for (int i33_9_1 = Math.Min(m, 16) - 1; i33_9_1 >= 0; i33_9_1 -= 1)
      {
        r = r * 5 + (int)a2[i33_6_0];
        r = r * 31 + (int)c.A[c.A.Length - 2 - i33_9_1];
        r = r * 31 + (int)c.A[c.A.Length - 2 - i33_9_1];
      }
    }
    r += (int)a0[(a0.Length - 1 - 0) & 15];
    int i33_17_0 = -1;
    while (++i33_17_0 < Math.Min(m, 16))
    {
      r = r * 13 + (int)a0[i33_17_0];
      for (int i33_21_1 = 2; i33_21_1 < 12; i33_21_1 += 2)
      {
        r = r * 5 + (int)a1[a1.Length - 1 - i33_17_0];
        r = r * 31 + (int)a0[a0.Length - 1 - i33_21_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i33_21_1];
      }
    }
    r ^= a0.Length * 5;
    return r;
  }
  static void R33(int r) { seed = (uint)(33 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (uint)x); var a3 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M33(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("33 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M34(int[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 3];
    int i34_1_0 = -1;
    while (++i34_1_0 < (n & 15))
    {
      r = r * 31 + (int)a0[a0.Length - i34_1_0 - 1];
      int i34_5_1 = -1;
      while (++i34_5_1 < (n & 15))
      {
        r ^= (int)a0[a0.Length - 1 - i34_5_1] * 3 + (int)a0[a0.Length - 1 - i34_1_0];
      }
    }
    int i34_11_0 = -1;
    while (++i34_11_0 < a1.Length)
    {
      r = r * 13 + (int)a0[i34_11_0];
      for (int i34_15_1 = 0; i34_15_1 < a1.Length; i34_15_1 += 1)
      {
        r = r * 31 + (int)a0[a0.Length - 2 - i34_15_1];
      }
    }
    r += (int)a0[(n & 7 + 2) & 15];
    for (int i34_21_0 = 0; i34_21_0 < Math.Min(a1.Length, m); i34_21_0 += 1)
    {
      r = r * 31 + (int)a0[(a0.Length - 1 - i34_21_0) & 15];
      for (int i34_24_1 = 0; i34_24_1 < 12; i34_24_1 += 1)
      {
        r += n;
        r += a1.Length - i34_24_1;
        for (int i34_28_2 = 1; i34_28_2 < Math.Min(m, 15); i34_28_2 += 3)
        {
          r = r * 31 + (int)a0[a0.Length - 2 - i34_28_2];
        }
      }
    }
    r ^= a0.Length * 3;
    return r;
  }
  static void R34(int r) { seed = (uint)(34 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M34(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("34 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M35(short[] a0, uint[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[a1.Length / 2 - (n & 7) / 4];
    for (int i35_1_0 = 2; i35_1_0 < c.A.Length; i35_1_0 += 3)
    {
      r = r * 13 + (int)a1[i35_1_0];
      int ui35_4_1 = Math.Min(m, 16);
      for (int i35_4_1 = 1; i35_4_1 < ui35_4_1; i35_4_1 += 2)
      {
        a1[a1.Length - 2 - i35_4_1] += unchecked((uint)(r + 1));
      }
    }
    r ^= a1.Length * 5;
    for (int i35_11_0 = 0; i35_11_0 < a1.Length; i35_11_0 += 1)
    {
      r += a1.Length - i35_11_0;
      for (int i35_14_1 = 1; i35_14_1 < a1.Length; i35_14_1 += 2)
      {
        r = r * 17 + (int)a0[a0.Length - 1 - i35_14_1];
        r = r * 31 + (int)a0[(i35_11_0 + 1) & 15];
        r ^= (int)a0[a0.Length - 1 - i35_11_0 / 2] + (int)a1[i35_11_0] * 3;
      }
    }
    r ^= a0.Length * 3;
    r += (int)a0[n & 7];
    int ui35_23_0 = (n & 15);
    for (int i35_23_0 = 0; i35_23_0 < ui35_23_0; i35_23_0 += 2)
    {
      r ^= (int)a0[a0.Length - 1 - i35_23_0] + (int)a0[a0.Length - 1 - i35_23_0] * 7;
      m ^= 1;
      int i35_28_1 = -1;
      while (++i35_28_1 < (n & 15))
      {
        r = r * 17 + (int)a0[a0.Length - 2];
        a0[a0.Length - 1 - i35_23_0] = unchecked((short)(r + i35_23_0));
        a1[i35_23_0] = unchecked((uint)(r + i35_23_0));
      }
    }
    return r;
  }
  static void R35(int r) { seed = (uint)(35 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M35(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("35 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M36(sbyte[] a0, uint[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i36_0_0 = 0; i36_0_0 < (n & 15); i36_0_0 += 1)
    {
      r = r * 13 + (int)a1[i36_0_0];
      int ui36_3_1 = Math.Min(n, 15);
      for (int i36_3_1 = 1; i36_3_1 < ui36_3_1; i36_3_1 += 1)
      {
        r = r * 31 + (int)a1[a1.Length - 1 - i36_3_1];
        a1[a1.Length - 1 - i36_3_1] += unchecked((uint)(r + 1));
      }
    }
    r += (int)a1[n & 7];
    int ui36_11_0 = m;
    for (int i36_11_0 = 2; i36_11_0 < ui36_11_0; i36_11_0 += 3)
    {
      r = r * 13 + (int)a1[i36_11_0];
      for (int i36_15_1 = 0; i36_15_1 < Math.Min(m, 14); i36_15_1 += 1)
      {
        if ((int)a1[a1.Length - 1 - i36_15_1] > i36_11_0) r += 5;
        r = r * 31 + (int)a1[a1.Length - 1 - i36_15_1];
        if ((int)a1[a1.Length - 1 - i36_15_1] < i36_11_0) continue;
      }
    }
    r ^= a1.Length * 5;
    for (int i36_23_0 = 0; i36_23_0 < a1.Length; i36_23_0 += 2)
    {
      a1[a1.Length - 1 - i36_23_0] += unchecked((uint)(i36_23_0 + 1));
      r ^= (int)a0[a0.Length - 3] + (int)a0[a0.Length - 1 - i36_23_0 / 2] * 7;
      int ui36_27_1 = a1.Length;
      for (int i36_27_1 = 1; i36_27_1 < ui36_27_1; i36_27_1 += 1)
      {
        r = r * 31 + (int)a0[a0.Length - 1 - i36_27_1];
        a0[a0.Length - 1 - i36_27_1] = unchecked((sbyte)(r));
        r += n;
      }
    }
    return r;
  }
  static void R36(int r) { seed = (uint)(36 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M36(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("36 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M37(sbyte[] a0, sbyte[] a1, uint[] a2, long[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a3[a3.Length - 1 - 0 / 2];
    for (int i37_1_0 = 0; i37_1_0 < 12; i37_1_0 += 1)
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i37_1_0];
      a2[(i37_1_0 + 2) & 15] = unchecked((uint)(r + i37_1_0));
      for (int i37_5_1 = Math.Min(m, 15) - 1; i37_5_1 >= 1; i37_5_1 -= 2)
      {
        r = r * 31 + (int)a3[a3.Length - 1 - i37_5_1];
      }
    }
    r += (int)a2[a2.Length - 1 - (n & 7)];
    int i37_11_0 = -1;
    while (++i37_11_0 < Math.Min(n, 15))
    {
      r = r * 13 + (int)a2[i37_11_0];
      if ((int)a3[a3.Length - 1 - i37_11_0] > r) r--;
      r ^= (int)a3[a3.Length - 1 - i37_11_0] + (int)a1[i37_11_0] * 7;
      for (int i37_17_1 = 0; i37_17_1 < a3.Length; i37_17_1 += 2)
      {
        if ((int)a2[a2.Length - 1 - i37_17_1] == (int)a3[i37_11_0 & 7]) continue;
      }
    }
    r += (int)a1[a1.Length - 1 - (n & 7)];
    for (int i37_23_0 = 0; i37_23_0 < a3.Length; i37_23_0 += 1)
    {
      r = r * 31 + (int)a1[a1.Length - 1 - i37_23_0];
      if ((int)a1[a1.Length - 1 - i37_23_0] == r) continue;
    }
    return r;
  }
  static void R37(int r) { seed = (uint)(37 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (uint)x); var a3 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M37(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("37 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M38(uint[] a0, long[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int i38_0_0 = -1;
    while (++i38_0_0 < c.A.Length)
    {
      if ((int)a0[a0.Length - 1 - i38_0_0] != (int)a0[(n & 7) & 7]) continue;
      r ^= (int)a0[a0.Length - 1 - i38_0_0] * 3 + (int)a0[a0.Length - 3];
      r += n;
    }
    r ^= a0.Length * 3;
    r += (int)a1[0];
    for (int i38_9_0 = 2; i38_9_0 < (n & 15); i38_9_0 += 1)
    {
      r = r * 13 + (int)a1[i38_9_0];
      for (int i38_12_1 = 0; i38_12_1 < Math.Min(m, 16); i38_12_1 += 1)
      {
        c = c.Next;
        for (int i38_15_2 = 0; i38_15_2 < Math.Min(c.A.Length, n); i38_15_2 += 1)
        {
          r = r * 17 + (int)a1[a1.Length - 1 - i38_15_2];
          r = r * 31 + (int)a0[(int)((uint)i38_15_2 / 2)];
          r = r * 31 + (int)a1[i38_15_2];
        }
      }
    }
    r += (int)s[s.Length / 2 - 0 / 4];
    for (int i38_24_0 = 0; i38_24_0 < (n & 15); i38_24_0 += 3)
    {
      r = r * 13 + (int)s[i38_24_0];
      for (int i38_27_1 = 0; i38_27_1 < a2.Length; i38_27_1 += 1)
      {
        r = r * 31 + (int)s[s.Length - 2 - i38_27_1];
      }
    }
    return r;
  }
  static void R38(int r) { seed = (uint)(38 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M38(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("38 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M39(byte[] a0, ushort[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i39_0_0 = 0; i39_0_0 < Math.Min(a1.Length, m); i39_0_0 += 1)
    {
      r = r * 13 + (int)a2[i39_0_0];
      r = r * 31 + (int)a1[a1.Length - 1 - i39_0_0];
      int ui39_4_1 = Math.Min(n, 15);
      for (int i39_4_1 = 0; i39_4_1 < ui39_4_1; i39_4_1 += 1)
      {
        r = r * 13 + (int)a2[i39_4_1];
        int ui39_8_2 = a1.Length;
        for (int i39_8_2 = 2; i39_8_2 < ui39_8_2; i39_8_2 += 1)
        {
          r = r * 31 + (int)a2[a2.Length - 2 - i39_8_2];
        }
      }
    }
    r ^= a2.Length * 5;
    for (int i39_16_0 = 1; i39_16_0 < Math.Min(n, 16); i39_16_0 += 3)
    {
      r = r * 31 + (int)a1[i39_16_0];
      r = r * 31 + (int)a2[(i39_16_0 + 2) & 15];
      r = r * 31 + (int)a1[a1.Length - 1 - i39_16_0 / 2];
    }
    r += (int)a2[(a2.Length - 1 - 0) & 15];
    int ui39_23_0 = Math.Min(m, 16);
    for (int i39_23_0 = 2; i39_23_0 < ui39_23_0; i39_23_0 += 1)
    {
      r = r * 13 + (int)a2[i39_23_0];
      int i39_27_1 = -1;
      while (++i39_27_1 < Math.Min(a0.Length, n))
      {
        if ((int)a2[a2.Length - 1 - i39_27_1] != r) r--;
        r = r * 31 + (int)a2[a2.Length - 1 - i39_27_1];
        a2[a2.Length - 1 - i39_27_1] = unchecked((long)(r));
      }
    }
    return r;
  }
  static void R39(int r) { seed = (uint)(39 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M39(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("39 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M40(int[] a0, byte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i40_0_0 = 2; i40_0_0 < Math.Min(n, 16); i40_0_0 += 1)
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i40_0_0];
      for (int i40_3_1 = Math.Min(m, 14) - 1; i40_3_1 >= 0; i40_3_1 -= 3)
      {
        r = r * 31 + (int)a0[a0.Length - 1 - i40_3_1];
        if ((int)a0[a0.Length - 1 - i40_3_1] > (int)a0[(i40_0_0 + 1) & 15]) r--;
        r ^= (int)a0[a0.Length - 1 - i40_3_1] * 7 + (int)a1[a1.Length - 1 - i40_0_0];
      }
    }
    for (int i40_10_0 = 0; i40_10_0 < Math.Min(m, 16); i40_10_0 += 1)
    {
      r = r * 13 + (int)a0[i40_10_0];
      r = r * 31 + (int)a0[a0.Length - 1 - i40_10_0];
      int ui40_14_1 = (n & 15);
      for (int i40_14_1 = 1; i40_14_1 < ui40_14_1; i40_14_1 += 1)
      {
        a0[a0.Length - 1 - i40_14_1] += unchecked((int)(r + 1));
        r ^= (int)a0[a0.Length - 1 - i40_14_1] * 7 + (int)a0[i40_10_0];
      }
    }
    r ^= a0.Length * 3;
    r += (int)a1[(0 + 1) & 15];
    int i40_23_0 = -1;
    while (++i40_23_0 < a0.Length)
    {
      a1[a1.Length - 1 - i40_23_0] += unchecked((byte)(r + 1));
    }
    return r;
  }
  static void R40(int r) { seed = (uint)(40 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M40(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("40 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M41(long[] a0, uint[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i41_0_0 = 1; i41_0_0 < Math.Min(m, 16); i41_0_0 += 1)
    {
      r = r * 13 + (int)a1[i41_0_0];
      r ^= (int)s[i41_0_0] + (int)s[i41_0_0] * 7;
      r = r * 31 + (int)a1[a1.Length - 2];
      r = r * 31 + (int)s[^(i41_0_0 + 1)];
      for (int i41_6_1 = Math.Min(n, 16) - 1; i41_6_1 >= 2; i41_6_1 -= 3)
      {
        r = r * 13 + (int)a1[i41_6_1];
        for (int i41_9_2 = 0; i41_9_2 < 12; i41_9_2 += 1)
        {
          r = r * 17 + (int)a1[a1.Length - 1 - i41_9_2];
          r = r * 31 + (int)a1[(i41_9_2 + 1) & 15];
        }
      }
    }
    return r;
  }
  static void R41(int r) { seed = (uint)(41 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M41(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("41 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M42(ushort[] a0, sbyte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int i42_0_0 = -1;
    while (++i42_0_0 < Math.Min(a0.Length, n))
    {
      if ((int)a1[a1.Length - 1 - i42_0_0] < 3) r += 5;
      r = r * 31 + (int)a1[a1.Length - 1 - i42_0_0];
    }
    return r;
  }
  static void R42(int r) { seed = (uint)(42 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M42(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("42 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M43(int[] a0, ushort[] a1, ushort[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[(0 + 5) & 15];
    for (int i43_1_0 = 1; i43_1_0 < s.Length; i43_1_0 += 1)
    {
      r = r * 13 + (int)a0[i43_1_0];
      int ui43_4_1 = a2.Length;
      for (int i43_4_1 = 0; i43_4_1 < ui43_4_1; i43_4_1 += 2)
      {
        a0[a0.Length - 1 - i43_4_1] = unchecked((int)(r));
      }
    }
    r ^= a0.Length * 3;
    int i43_11_0 = -1;
    while (++i43_11_0 < Math.Min(a1.Length, m))
    {
      r = r * 31 + (int)a2[a2.Length - 1 - i43_11_0];
      r = r * 31 + (int)a1[i43_11_0];
      a0[^(i43_11_0 + 1)] += unchecked((int)(i43_11_0 + 1));
      int i43_17_1 = -1;
      while (++i43_17_1 < 12)
      {
        r = r * 17 + (int)s[s.Length - 1 - i43_17_1];
        if ((int)a0[i43_11_0 & 7] < i43_11_0) continue;
        a2[i43_17_1] += unchecked((ushort)(i43_17_1 + 1));
      }
    }
    r ^= s.Length * 5;
    return r;
  }
  static void R43(int r) { seed = (uint)(43 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M43(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("43 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M44(short[] a0, byte[] a1, short[] a2, int[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[3];
    int i44_1_0 = -1;
    while (++i44_1_0 < Math.Min(m, 14))
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i44_1_0];
    }
    return r;
  }
  static void R44(int r) { seed = (uint)(44 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (short)x); var a3 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M44(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("44 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M45(long[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[(n & 7 + 5) & 15];
    for (int i45_1_0 = 0; i45_1_0 < Math.Min(n, 15); i45_1_0 += 1)
    {
      r = r * 13 + (int)a1[i45_1_0];
      for (int i45_4_1 = a0.Length - 1; i45_4_1 >= 0; i45_4_1 -= 3)
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i45_4_1];
        r = r * 31 + (int)a1[a1.Length - 1 - i45_1_0];
        r = r * 31 + (int)a1[(i45_4_1 + 2) & 15];
      }
    }
    return r;
  }
  static void R45(int r) { seed = (uint)(45 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M45(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("45 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M46(short[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int i46_0_0 = -1;
    while (++i46_0_0 < Math.Min(a0.Length, n))
    {
      r = r * 13 + (int)a1[i46_0_0];
      r = r * 31 + (int)a0[i46_0_0];
      if ((int)a0[i46_0_0 & 7] == r) r ^= i46_0_0;
      for (int i46_6_1 = 0; i46_6_1 < Math.Min(n, 15); i46_6_1 += 1)
      {
        r = r * 13 + (int)a1[i46_6_1];
        r ^= (int)a0[(int)((uint)i46_0_0 / 2)] + (int)a0[i46_0_0] * 7;
        for (int i46_10_2 = 0; i46_10_2 < Math.Min(a0.Length, m); i46_10_2 += 1)
        {
          c = c.Next;
          r ^= (int)a1[a1.Length - 1 - i46_10_2] * 3 + (int)a1[a1.Length - 1 - i46_6_1 / 2];
          a1[a1.Length - 1 - i46_10_2] = unchecked((ushort)(r));
        }
      }
    }
    return r;
  }
  static void R46(int r) { seed = (uint)(46 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M46(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("46 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M47(byte[] a0, sbyte[] a1, byte[] a2, int[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i47_0_0 = 0; i47_0_0 < a3.Length; i47_0_0 += 3)
    {
      r = r * 31 + (int)a2[a2.Length - 3];
      r ^= (int)a0[i47_0_0] + (int)a3[a3.Length - 1 - i47_0_0] * 7;
      if ((int)a1[i47_0_0] != (int)a1[a1.Length - 1 - i47_0_0]) r--;
      for (int i47_5_1 = 0; i47_5_1 < a0.Length; i47_5_1 += 1)
      {
        r = r * 31 + (int)a2[a2.Length - 1 - i47_5_1];
      }
    }
    return r;
  }
  static void R47(int r) { seed = (uint)(47 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (byte)x); var a3 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M47(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("47 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M48(ushort[] a0, byte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 1 - (n & 7)];
    int ui48_1_0 = s.Length;
    for (int i48_1_0 = 2; i48_1_0 < ui48_1_0; i48_1_0 += 3)
    {
      r = r * 13 + (int)a1[i48_1_0];
      for (int i48_5_1 = 2; i48_5_1 < s.Length; i48_5_1 += 2)
      {
        c = c.Next;
        c = c.Next;
        r = r * 31 + (int)a0[a0.Length - 1 - i48_5_1];
      }
    }
    return r;
  }
  static void R48(int r) { seed = (uint)(48 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M48(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("48 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M49(long[] a0, short[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[n & 7];
    int ui49_1_0 = Math.Min(a1.Length, m);
    for (int i49_1_0 = 0; i49_1_0 < ui49_1_0; i49_1_0 += 1)
    {
      m -= 1;
      if ((int)s[s.Length / 2 - i49_1_0 / 4] == r) r ^= i49_1_0;
      a1[a1.Length - 1 - i49_1_0] = unchecked((short)(r + i49_1_0));
      for (int i49_7_1 = Math.Min(n, 15) - 1; i49_7_1 >= 0; i49_7_1 -= 1)
      {
        c = c.Next;
        if ((int)a2[a2.Length - 1 - i49_7_1] > r) continue;
        a2[a2.Length - 1 - i49_7_1] += unchecked((int)(r + 1));
      }
    }
    return r;
  }
  static void R49(int r) { seed = (uint)(49 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M49(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("49 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M50(sbyte[] a0, long[] a1, short[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i50_0_0 = 0; i50_0_0 < Math.Min(m, 15); i50_0_0 += 1)
    {
      r = r * 31 + (int)c.A[(c.A.Length - 1 - i50_0_0) & 15];
      for (int i50_3_1 = 2; i50_3_1 < a0.Length; i50_3_1 += 2)
      {
        r = r * 31 + (int)c.A[c.A.Length - 1 - i50_3_1];
      }
    }
    return r;
  }
  static void R50(int r) { seed = (uint)(50 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M50(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("50 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M51(uint[] a0, byte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[a1.Length - 1 - 0];
    for (int i51_1_0 = a0.Length - 1; i51_1_0 >= 0; i51_1_0 -= 2)
    {
      a1[a1.Length - 1 - i51_1_0] += unchecked((byte)(i51_1_0 + 1));
      a1[a1.Length - 1 - i51_1_0] = unchecked((byte)(r + i51_1_0));
      int i51_5_1 = -1;
      while (++i51_5_1 < a0.Length)
      {
        r = r * 17 + (int)a1[a1.Length - 3];
        if ((int)a1[(i51_5_1 + 2) & 15] > (int)a0[a0.Length - 1 - i51_5_1]) continue;
        r ^= (int)a1[^(i51_1_0 + 1)] + (int)a0[(a0.Length - 1 - i51_1_0) & 15] * 3;
        r = r * 31 + (int)a1[a1.Length - 1 - i51_5_1];
      }
    }
    for (int i51_14_0 = 0; i51_14_0 < Math.Min(n, 15); i51_14_0 += 1)
    {
      r = r * 13 + (int)a1[i51_14_0];
      for (int i51_17_1 = 2; i51_17_1 < Math.Min(m, 14); i51_17_1 += 2)
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i51_17_1];
        r = r * 31 + (int)a1[i51_17_1];
      }
    }
    r ^= a1.Length * 5;
    return r;
  }
  static void R51(int r) { seed = (uint)(51 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M51(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("51 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M52(uint[] a0, ushort[] a1, int[] a2, byte[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 1 - (n & 7)];
    int ui52_1_0 = Math.Min(a2.Length, m);
    for (int i52_1_0 = 0; i52_1_0 < ui52_1_0; i52_1_0 += 1)
    {
      r = r * 13 + (int)a2[i52_1_0];
      int ui52_5_1 = n;
      for (int i52_5_1 = 1; i52_5_1 < ui52_5_1; i52_5_1 += 1)
      {
        r = r * 31 + (int)a0[a0.Length / 2 - i52_1_0 / 4];
        r += a2.Length - i52_5_1;
        for (int i52_10_2 = 0; i52_10_2 < n; i52_10_2 += 3)
        {
          r ^= (int)a0[a0.Length - 2 - i52_10_2] * 3 + (int)a3[(int)((uint)i52_5_1 / 2)];
        }
      }
    }
    r ^= a0.Length * 3;
    int i52_17_0 = -1;
    while (++i52_17_0 < a3.Length)
    {
      r = r * 13 + (int)a0[i52_17_0];
      for (int i52_21_1 = 0; i52_21_1 < Math.Min(a2.Length, m); i52_21_1 += 2)
      {
        r = r * 17 + (int)a0[a0.Length - 1 - i52_21_1];
        r = r * 31 + (int)a0[(a0.Length - 1 - i52_17_0) & 15];
      }
    }
    return r;
  }
  static void R52(int r) { seed = (uint)(52 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => (int)x); var a3 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M52(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("52 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M53(byte[] a0, uint[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i53_0_0 = 0; i53_0_0 < 12; i53_0_0 += 1)
    {
      r = r * 13 + (int)a1[i53_0_0];
      for (int i53_3_1 = 1; i53_3_1 < c.A.Length; i53_3_1 += 3)
      {
        r = r * 31 + (int)a0[a0.Length - 1 - i53_3_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i53_3_1];
      }
    }
    r += (int)c.A[0];
    int i53_10_0 = -1;
    while (++i53_10_0 < Math.Min(n, 15))
    {
      r = r * 13 + (int)c.A[i53_10_0];
      r = r * 31 + (int)a0[i53_10_0];
      for (int i53_15_1 = 2; i53_15_1 < 12; i53_15_1 += 1)
      {
        r += n;
        r = r * 31 + (int)c.A[c.A.Length - 2 - i53_15_1];
      }
    }
    r ^= c.A.Length * 3;
    return r;
  }
  static void R53(int r) { seed = (uint)(53 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M53(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("53 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M54(byte[] a0, sbyte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int ui54_0_0 = Math.Min(n, 15);
    for (int i54_0_0 = 2; i54_0_0 < ui54_0_0; i54_0_0 += 1)
    {
      r ^= (int)a0[^(i54_0_0 + 1)] + (int)a0[a0.Length - 1 - i54_0_0] * 7;
      r = r * 31 + (int)a0[(i54_0_0 + 5) & 15];
      a1[a1.Length / 2 - i54_0_0 / 4] = unchecked((sbyte)(r + i54_0_0));
      int ui54_6_1 = Math.Min(a1.Length, n);
      for (int i54_6_1 = 1; i54_6_1 < ui54_6_1; i54_6_1 += 1)
      {
        r = r * 13 + (int)a0[i54_6_1];
        for (int i54_10_2 = 0; i54_10_2 < 12; i54_10_2 += 2)
        {
          a0[a0.Length - 2 - i54_10_2] += unchecked((byte)(r + 1));
          r = r * 31 + (int)a0[a0.Length - 2 - i54_10_2];
          r = r * 31 + (int)a0[a0.Length - 2 - i54_10_2];
        }
      }
    }
    return r;
  }
  static void R54(int r) { seed = (uint)(54 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M54(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("54 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M55(int[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i55_0_0 = c.A.Length - 1; i55_0_0 >= 0; i55_0_0 -= 1)
    {
      r = r * 13 + (int)a1[i55_0_0];
      a1[(i55_0_0 + 1) & 15] += unchecked((int)(i55_0_0 + 1));
      r = r * 31 + (int)c.A[c.A.Length - 1 - i55_0_0];
      a0[a0.Length - 1 - i55_0_0] += unchecked((int)(i55_0_0 + 1));
      int ui55_6_1 = (n & 15);
      for (int i55_6_1 = 0; i55_6_1 < ui55_6_1; i55_6_1 += 1)
      {
        r = r * 13 + (int)a1[i55_6_1];
        for (int i55_10_2 = 2; i55_10_2 < Math.Min(n, 15); i55_10_2 += 1)
        {
          r ^= (int)a1[a1.Length - 1 - i55_10_2] * 3 + (int)s[i55_6_1];
          if ((int)a1[a1.Length - 1 - i55_10_2] == r) continue;
        }
      }
    }
    r += (int)a0[3];
    for (int i55_18_0 = 0; i55_18_0 < (n & 15); i55_18_0 += 2)
    {
      if ((int)s[s.Length - 1 - i55_18_0] == r) r ^= i55_18_0;
      r = r * 31 + (int)a0[a0.Length - 1 - i55_18_0];
      a0[i55_18_0] = unchecked((int)(r + i55_18_0));
      int ui55_23_1 = s.Length;
      for (int i55_23_1 = 0; i55_23_1 < ui55_23_1; i55_23_1 += 1)
      {
        r = r * 31 + (int)a0[a0.Length - 2 - i55_23_1];
        r ^= (int)a0[a0.Length - 2 - i55_23_1] * 3 + (int)c.A[c.A.Length - 1 - i55_18_0];
      }
    }
    r += (int)c.A[c.A.Length - 0 - 1];
    for (int i55_31_0 = 0; i55_31_0 < Math.Min(m, 15); i55_31_0 += 1)
    {
      r = r * 13 + (int)a0[i55_31_0];
      a1[a1.Length - 1 - i55_31_0] = unchecked((int)(r + i55_31_0));
      m += 1;
      for (int i55_36_1 = 1; i55_36_1 < Math.Min(m, 14); i55_36_1 += 2)
      {
        r = r * 5 + (int)a0[i55_31_0];
        r = r * 5 + (int)s[s.Length - 1 - i55_31_0];
        r = r * 31 + (int)c.A[c.A.Length - 1 - i55_36_1];
      }
    }
    r ^= c.A.Length * 3;
    return r;
  }
  static void R55(int r) { seed = (uint)(55 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M55(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("55 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M56(ushort[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[n & 7 & 3];
    int ui56_1_0 = c.A.Length;
    for (int i56_1_0 = 0; i56_1_0 < ui56_1_0; i56_1_0 += 1)
    {
      r = r * 13 + (int)a0[i56_1_0];
      for (int i56_5_1 = 2; i56_5_1 < a1.Length; i56_5_1 += 1)
      {
        r = r * 17 + (int)a0[a0.Length - 1 - i56_5_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i56_5_1 / 2];
      }
    }
    int ui56_11_0 = Math.Min(a0.Length, n);
    for (int i56_11_0 = 0; i56_11_0 < ui56_11_0; i56_11_0 += 1)
    {
      r = r * 13 + (int)a1[i56_11_0];
      for (int i56_15_1 = 2; i56_15_1 < c.A.Length; i56_15_1 += 1)
      {
        r += n;
        if ((int)a1[a1.Length - 1 - i56_15_1] == r) continue;
        r = r * 5 + (int)c.A[^(i56_11_0 + 1)];
      }
    }
    return r;
  }
  static void R56(int r) { seed = (uint)(56 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M56(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("56 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M57(short[] a0, uint[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)c.A[3];
    for (int i57_1_0 = 0; i57_1_0 < (n & 15); i57_1_0 += 2)
    {
      r = r * 13 + (int)c.A[i57_1_0];
      r ^= (int)c.A[c.A.Length - 1 - i57_1_0] + (int)a1[i57_1_0] * 7;
      r = r * 31 + (int)a0[a0.Length - i57_1_0 - 1];
      for (int i57_6_1 = 2; i57_6_1 < Math.Min(a0.Length, m); i57_6_1 += 2)
      {
        r = r * 17 + (int)c.A[c.A.Length - 1 - i57_6_1];
        r = r * 31 + (int)c.A[(i57_6_1 + 1) & 15];
        r = r * 31 + (int)a1[a1.Length - 1 - i57_1_0];
        r ^= (int)a1[a1.Length - 1 - i57_6_1 / 2] + (int)s[s.Length - i57_6_1 - 1] * 3;
      }
    }
    r += (int)a1[(n & 7 + 2) & 15];
    for (int i57_15_0 = 0; i57_15_0 < a0.Length; i57_15_0 += 1)
    {
      r = r * 13 + (int)a1[i57_15_0];
      for (int i57_18_1 = 2; i57_18_1 < Math.Min(n, 14); i57_18_1 += 1)
      {
        a1[a1.Length - 1 - i57_18_1] = unchecked((uint)(r));
      }
    }
    for (int i57_23_0 = 2; i57_23_0 < (n & 15); i57_23_0 += 1)
    {
      r += c.A.Length - i57_23_0;
      r ^= (int)s[s.Length - 1 - i57_23_0] + (int)s[s.Length - 1 - i57_23_0] * 3;
      for (int i57_27_1 = 1; i57_27_1 < Math.Min(a0.Length, m); i57_27_1 += 1)
      {
        r = r * 5 + (int)s[i57_23_0];
        r = r * 5 + (int)c.A[c.A.Length - 1 - i57_23_0];
        r = r * 31 + (int)c.A[c.A.Length - 1 - i57_27_1];
      }
    }
    return r;
  }
  static void R57(int r) { seed = (uint)(57 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M57(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("57 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M58(int[] a0, long[] a1, sbyte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[0];
    int ui58_1_0 = a0.Length;
    for (int i58_1_0 = 1; i58_1_0 < ui58_1_0; i58_1_0 += 2)
    {
      r = r * 13 + (int)a1[i58_1_0];
      r ^= (int)a1[a1.Length - 1 - i58_1_0] + (int)a1[(i58_1_0 + 5) & 15] * 7;
      for (int i58_6_1 = 0; i58_6_1 < 12; i58_6_1 += 2)
      {
        a1[a1.Length - 1 - i58_6_1] += unchecked((long)(r + 1));
      }
    }
    r ^= a1.Length * 3;
    for (int i58_12_0 = 0; i58_12_0 < Math.Min(a0.Length, n); i58_12_0 += 1)
    {
      r = r * 13 + (int)a0[i58_12_0];
      int i58_15_1 = -1;
      while (++i58_15_1 < Math.Min(a0.Length, m))
      {
        r = r * 13 + (int)a1[i58_15_1];
        int ui58_19_2 = Math.Min(m, 16);
        for (int i58_19_2 = 1; i58_19_2 < ui58_19_2; i58_19_2 += 2)
        {
          r = r * 31 + (int)a1[a1.Length - 1 - i58_19_2];
          if ((int)a1[a1.Length - 1 - i58_19_2] > i58_15_1) r += 5;
          r = r * 5 + (int)a1[(a1.Length - 1 - i58_15_1) & 15];
        }
      }
    }
    return r;
  }
  static void R58(int r) { seed = (uint)(58 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M58(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("58 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M59(byte[] a0, long[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int ui59_0_0 = Math.Min(c.A.Length, m);
    for (int i59_0_0 = 1; i59_0_0 < ui59_0_0; i59_0_0 += 1)
    {
      r = r * 13 + (int)a1[i59_0_0];
      for (int i59_4_1 = 2; i59_4_1 < (n & 15); i59_4_1 += 2)
      {
        r ^= (int)a1[a1.Length - 1 - i59_4_1] * 7 + (int)a1[a1.Length - 1 - i59_0_0];
        r ^= (int)a1[a1.Length - 1 - i59_4_1] * 3 + (int)c.A[(i59_0_0 + 2) & 15];
        r = r * 31 + (int)a1[a1.Length - 1 - i59_4_1];
      }
    }
    for (int i59_11_0 = 2; i59_11_0 < a0.Length; i59_11_0 += 1)
    {
      r = r * 31 + (int)a0[a0.Length - i59_11_0 - 1];
      r ^= (int)a2[a2.Length - 3] + (int)a2[a2.Length - 1 - i59_11_0] * 3;
      r += a2.Length - i59_11_0;
      int ui59_16_1 = c.A.Length;
      for (int i59_16_1 = 1; i59_16_1 < ui59_16_1; i59_16_1 += 1)
      {
        r = r * 17 + (int)a2[a2.Length - i59_16_1 - 1];
        r = r * 31 + (int)c.A[c.A.Length - i59_16_1 - 1];
        if ((int)a2[i59_16_1] != r) r ^= i59_16_1;
      }
    }
    r ^= a2.Length * 5;
    return r;
  }
  static void R59(int r) { seed = (uint)(59 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M59(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("59 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M60(long[] a0, int[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i60_0_0 = 0; i60_0_0 < Math.Min(m, 14); i60_0_0 += 3)
    {
      r = r * 13 + (int)a2[i60_0_0];
      a2[i60_0_0] += unchecked((long)(i60_0_0 + 1));
      if ((int)a1[i60_0_0 & 7] != r) r--;
      for (int i60_5_1 = 0; i60_5_1 < a2.Length; i60_5_1 += 2)
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i60_5_1];
        r ^= (int)a2[^(i60_0_0 + 1)] + (int)a2[a2.Length - 1 - i60_0_0] * 3;
        r = r * 31 + (int)a0[i60_0_0];
        r += n;
      }
    }
    return r;
  }
  static void R60(int r) { seed = (uint)(60 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M60(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("60 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M61(byte[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i61_0_0 = 0; i61_0_0 < (n & 15); i61_0_0 += 2)
    {
      if ((int)a1[a1.Length - 1 - i61_0_0] == r) r ^= i61_0_0;
      for (int i61_3_1 = 1; i61_3_1 < Math.Min(n, 14); i61_3_1 += 1)
      {
        r = r * 13 + (int)c.A[i61_3_1];
        int ui61_6_2 = m;
        for (int i61_6_2 = 0; i61_6_2 < ui61_6_2; i61_6_2 += 3)
        {
          if ((int)a1[a1.Length - 1 - i61_6_2] < r) r += 5;
          r ^= (int)a1[a1.Length - 1 - i61_6_2] * 3 + (int)a0[(int)((uint)i61_3_1 / 2)];
        }
      }
    }
    int ui61_14_0 = Math.Min(m, 15);
    for (int i61_14_0 = 2; i61_14_0 < ui61_14_0; i61_14_0 += 3)
    {
      r = r * 31 + (int)a1[a1.Length - 1 - i61_14_0];
      if ((int)c.A[i61_14_0] == i61_14_0) r += 5;
      r = r * 31 + (int)a0[a0.Length - i61_14_0 - 1];
      int i61_20_1 = -1;
      while (++i61_20_1 < c.A.Length)
      {
        r = r * 31 + (int)a1[a1.Length - 1 - i61_20_1];
        r = r * 31 + (int)a1[a1.Length - 1 - i61_20_1];
        c = c.Next;
      }
    }
    return r;
  }
  static void R61(int r) { seed = (uint)(61 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M61(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("61 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M62(uint[] a0, int[] a1, int[] a2, long[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[n & 7];
    int i62_1_0 = -1;
    while (++i62_1_0 < a1.Length)
    {
      r = r * 13 + (int)a2[i62_1_0];
      if ((int)a1[^(i62_1_0 + 1)] == r) r += 5;
      r = r * 31 + (int)a1[a1.Length - 1 - i62_1_0];
      r = r * 31 + (int)a2[a2.Length - 1 - i62_1_0 / 2];
      for (int i62_8_1 = 0; i62_8_1 < Math.Min(a1.Length, m); i62_8_1 += 2)
      {
        r = r * 17 + (int)a2[a2.Length / 2 - i62_8_1 / 4];
        if ((int)a1[i62_8_1] < r) r ^= i62_8_1;
        r = r * 31 + (int)a1[i62_1_0];
        r = r * 31 + (int)a3[a3.Length / 2 - i62_1_0 / 4];
      }
    }
    return r;
  }
  static void R62(int r) { seed = (uint)(62 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (int)x); var a3 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M62(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("62 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M63(long[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i63_0_0 = 0; i63_0_0 < (n & 15); i63_0_0 += 3)
    {
      r = r * 13 + (int)a0[i63_0_0];
      for (int i63_3_1 = Math.Min(n, 14) - 1; i63_3_1 >= 1; i63_3_1 -= 2)
      {
        r = r * 31 + (int)a1[a1.Length - 2 - i63_3_1];
        c = c.Next;
        r = r * 31 + (int)a1[a1.Length - 2 - i63_3_1];
      }
    }
    for (int i63_10_0 = 0; i63_10_0 < (n & 15); i63_10_0 += 3)
    {
      r = r * 13 + (int)a0[i63_10_0];
      int i63_13_1 = -1;
      while (++i63_13_1 < Math.Min(m, 16))
      {
        r = r * 13 + (int)a1[i63_13_1];
        for (int i63_17_2 = 2; i63_17_2 < Math.Min(n, 14); i63_17_2 += 2)
        {
          r = r * 17 + (int)a0[a0.Length - 1 - i63_17_2 / 2];
          r = r * 31 + (int)a0[a0.Length - i63_13_1 - 1];
          r = r * 31 + (int)a0[(a0.Length - 1 - i63_13_1) & 15];
          if ((int)a1[^(i63_13_1 + 1)] < (int)a0[(int)((uint)i63_13_1 / 2)]) continue;
        }
      }
    }
    return r;
  }
  static void R63(int r) { seed = (uint)(63 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M63(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("63 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M64(int[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int i64_0_0 = -1;
    while (++i64_0_0 < Math.Min(n, 16))
    {
      r = r * 31 + (int)a1[a1.Length - 2 - i64_0_0];
      r ^= (int)a1[a1.Length - 2 - i64_0_0] * 3 + (int)a0[a0.Length - 3 - 1];
      r += n;
    }
    for (int i64_7_0 = Math.Min(a1.Length, m) - 1; i64_7_0 >= 0; i64_7_0 -= 1)
    {
      r = r * 13 + (int)c.A[i64_7_0];
      m ^= 1;
      r ^= (int)c.A[c.A.Length / 2 - i64_7_0 / 4] + (int)c.A[c.A.Length - 1 - i64_7_0] * 7;
      int ui64_12_1 = Math.Min(a1.Length, m);
      for (int i64_12_1 = 2; i64_12_1 < ui64_12_1; i64_12_1 += 2)
      {
        r = r * 5 + (int)a1[i64_7_0];
        r = r * 5 + (int)c.A[c.A.Length - 1 - i64_7_0];
        r = r * 5 + (int)c.A[c.A.Length - 1 - i64_7_0];
        r = r * 31 + (int)c.A[c.A.Length - 2 - i64_12_1];
      }
    }
    return r;
  }
  static void R64(int r) { seed = (uint)(64 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M64(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("64 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M65(ushort[] a0, long[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int i65_0_0 = -1;
    while (++i65_0_0 < Math.Min(m, 14))
    {
      r = r * 13 + (int)a0[i65_0_0];
      for (int i65_4_1 = 2; i65_4_1 < s.Length; i65_4_1 += 3)
      {
        a1[(a1.Length - 1 - i65_0_0) & 15] += unchecked((long)(i65_0_0 + 1));
        r ^= (int)a0[a0.Length - 1 - i65_4_1] + (int)a1[i65_4_1] * 3;
        int ui65_8_2 = Math.Min(n, 14);
        for (int i65_8_2 = 0; i65_8_2 < ui65_8_2; i65_8_2 += 2)
        {
          r = r * 17 + (int)a0[(a0.Length - 1 - i65_8_2) & 15];
          r = r * 31 + (int)a0[a0.Length - 1 - i65_4_1];
        }
      }
    }
    r += (int)s[n & 7];
    for (int i65_17_0 = 2; i65_17_0 < a0.Length; i65_17_0 += 1)
    {
      r = r * 31 + (int)s[^(i65_17_0 + 1)];
      for (int i65_20_1 = 1; i65_20_1 < a1.Length; i65_20_1 += 1)
      {
        r ^= (int)s[s.Length - 2 - i65_20_1] * 3 + (int)a1[i65_17_0];
      }
    }
    r ^= s.Length * 5;
    for (int i65_26_0 = 0; i65_26_0 < (n & 15); i65_26_0 += 1)
    {
      r = r * 13 + (int)a2[i65_26_0];
      for (int i65_29_1 = 2; i65_29_1 < m; i65_29_1 += 1)
      {
        r = r * 13 + (int)a2[i65_29_1];
        int ui65_32_2 = a1.Length;
        for (int i65_32_2 = 2; i65_32_2 < ui65_32_2; i65_32_2 += 1)
        {
          r += n;
          r = r * 31 + (int)a2[a2.Length - 2 - i65_32_2];
        }
      }
    }
    r ^= a2.Length * 3;
    return r;
  }
  static void R65(int r) { seed = (uint)(65 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M65(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("65 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M66(uint[] a0, int[] a1, byte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int i66_0_0 = -1;
    while (++i66_0_0 < a0.Length)
    {
      r = r * 31 + (int)a1[a1.Length - 1 - i66_0_0 / 2];
      r = r * 31 + (int)a1[a1.Length - 1 - i66_0_0];
      r = r * 31 + (int)a1[i66_0_0];
    }
    r ^= a1.Length * 3;
    return r;
  }
  static void R66(int r) { seed = (uint)(66 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M66(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("66 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M67(uint[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int i67_0_0 = -1;
    while (++i67_0_0 < n)
    {
      r = r * 13 + (int)a0[i67_0_0];
      for (int i67_4_1 = 0; i67_4_1 < Math.Min(m, 15); i67_4_1 += 1)
      {
        r = r * 17 + (int)a0[a0.Length - 1 - i67_4_1];
        r = r * 31 + (int)c.A[c.A.Length - 1 - i67_0_0];
        r = r * 31 + (int)c.A[c.A.Length - 1 - i67_0_0];
        r = r * 31 + (int)a0[^(i67_0_0 + 1)];
      }
    }
    return r;
  }
  static void R67(int r) { seed = (uint)(67 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M67(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("67 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M68(int[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[(a0.Length - 1 - (n & 7)) & 15];
    for (int i68_1_0 = 0; i68_1_0 < a1.Length; i68_1_0 += 1)
    {
      r = r * 13 + (int)a0[i68_1_0];
      for (int i68_4_1 = 1; i68_4_1 < a1.Length; i68_4_1 += 1)
      {
        r = r * 31 + (int)a0[a0.Length - 1 - i68_4_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i68_4_1];
      }
    }
    for (int i68_10_0 = 1; i68_10_0 < Math.Min(m, 15); i68_10_0 += 1)
    {
      r = r * 13 + (int)a0[i68_10_0];
      for (int i68_13_1 = 0; i68_13_1 < Math.Min(m, 16); i68_13_1 += 1)
      {
        a0[a0.Length - 1 - i68_13_1] += unchecked((int)(r + 1));
        r = r * 31 + (int)a0[a0.Length - 1 - i68_13_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i68_13_1];
      }
    }
    r += (int)a0[n & 7];
    for (int i68_21_0 = 0; i68_21_0 < Math.Min(m, 16); i68_21_0 += 2)
    {
      r = r * 13 + (int)a0[i68_21_0];
      for (int i68_24_1 = 0; i68_24_1 < a1.Length; i68_24_1 += 1)
      {
        r = r * 13 + (int)a1[i68_24_1];
        for (int i68_27_2 = 1; i68_27_2 < Math.Min(m, 15); i68_27_2 += 1)
        {
          r = r * 17 + (int)a0[a0.Length - 1 - i68_27_2 / 2];
          r = r * 31 + (int)a0[a0.Length - 1 - i68_27_2];
        }
      }
    }
    return r;
  }
  static void R68(int r) { seed = (uint)(68 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M68(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("68 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M69(int[] a0, int[] a1, uint[] a2, int[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    int i69_0_0 = -1;
    while (++i69_0_0 < a2.Length)
    {
      r += a0.Length - i69_0_0;
      r ^= (int)a1[^(i69_0_0 + 1)] + (int)a3[i69_0_0] * 3;
      a3[a3.Length - 1 - i69_0_0] = unchecked((int)(r + i69_0_0));
    }
    r += (int)a3[a3.Length - 1 - 0];
    int ui69_8_0 = Math.Min(a1.Length, m);
    for (int i69_8_0 = 0; i69_8_0 < ui69_8_0; i69_8_0 += 1)
    {
      r = r * 13 + (int)a3[i69_8_0];
      for (int i69_12_1 = 0; i69_12_1 < (n & 15); i69_12_1 += 1)
      {
        r = r * 17 + (int)a3[a3.Length - 1 - i69_12_1 / 2];
        r += n;
      }
    }
    return r;
  }
  static void R69(int r) { seed = (uint)(69 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (uint)x); var a3 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M69(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("69 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M70(long[] a0, uint[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[(3 + 1) & 15];
    for (int i70_1_0 = 0; i70_1_0 < Math.Min(a0.Length, m); i70_1_0 += 1)
    {
      m -= 1;
      for (int i70_4_1 = 2; i70_4_1 < a0.Length; i70_4_1 += 1)
      {
        c = c.Next;
        a1[a1.Length - 2 - i70_4_1] += unchecked((uint)(r + 1));
      }
    }
    return r;
  }
  static void R70(int r) { seed = (uint)(70 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M70(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("70 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M71(byte[] a0, ushort[] a1, long[] a2, byte[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i71_0_0 = 2; i71_0_0 < Math.Min(m, 14); i71_0_0 += 3)
    {
      r = r * 13 + (int)a0[i71_0_0];
      int ui71_3_1 = Math.Min(a3.Length, m);
      for (int i71_3_1 = 2; i71_3_1 < ui71_3_1; i71_3_1 += 3)
      {
        r = r * 17 + (int)a0[a0.Length - 3];
        a1[(a1.Length - 1 - i71_3_1) & 15] += unchecked((ushort)(i71_3_1 + 1));
      }
    }
    r ^= a0.Length * 3;
    int i71_11_0 = -1;
    while (++i71_11_0 < Math.Min(a1.Length, m))
    {
      r = r * 13 + (int)a3[i71_11_0];
      for (int i71_15_1 = Math.Min(n, 16) - 1; i71_15_1 >= 2; i71_15_1 -= 1)
      {
        r = r * 13 + (int)a3[i71_15_1];
        int ui71_18_2 = (n & 15);
        for (int i71_18_2 = 2; i71_18_2 < ui71_18_2; i71_18_2 += 3)
        {
          r = r * 31 + (int)a3[a3.Length - 2 - i71_18_2];
          r = r * 31 + (int)a3[a3.Length - 2 - i71_18_2];
          c = c.Next;
        }
      }
    }
    return r;
  }
  static void R71(int r) { seed = (uint)(71 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => (long)x); var a3 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M71(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("71 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M72(uint[] a0, uint[] a1, byte[] a2, uint[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i72_0_0 = 1; i72_0_0 < a0.Length; i72_0_0 += 1)
    {
      r = r * 13 + (int)a1[i72_0_0];
      for (int i72_3_1 = 1; i72_3_1 < Math.Min(a0.Length, n); i72_3_1 += 2)
      {
        c = c.Next;
        r = r * 31 + (int)a1[a1.Length - 1 - i72_3_1];
      }
    }
    r ^= a1.Length * 5;
    int i72_10_0 = -1;
    while (++i72_10_0 < a3.Length)
    {
      c = c.Next;
      r = r * 31 + (int)a0[a0.Length - 2 - i72_10_0];
    }
    r ^= a0.Length * 5;
    r += (int)a1[(0 + 2) & 15];
    int ui72_18_0 = n;
    for (int i72_18_0 = 2; i72_18_0 < ui72_18_0; i72_18_0 += 1)
    {
      r = r * 13 + (int)a3[i72_18_0];
      for (int i72_22_1 = 0; i72_22_1 < Math.Min(n, 16); i72_22_1 += 1)
      {
        if ((int)a1[a1.Length - 1 - i72_22_1] < r) r--;
      }
    }
    return r;
  }
  static void R72(int r) { seed = (uint)(72 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (uint)x); var a2 = Mk(r, x => (byte)x); var a3 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M72(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("72 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M73(ushort[] a0, long[] a1, int[] a2, long[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    int i73_0_0 = -1;
    while (++i73_0_0 < Math.Min(s.Length, m))
    {
      if ((int)a3[a3.Length - 2 - i73_0_0] == r) r += 5;
      r ^= (int)a3[a3.Length - 2 - i73_0_0] * 7 + (int)a0[(a0.Length - 1 - 3) & 15];
      r ^= (int)a3[a3.Length - 2 - i73_0_0] * 7 + (int)a0[3];
    }
    return r;
  }
  static void R73(int r) { seed = (uint)(73 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (int)x); var a3 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M73(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("73 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M74(long[] a0, long[] a1, long[] a2, byte[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i74_0_0 = 1; i74_0_0 < Math.Min(m, 14); i74_0_0 += 2)
    {
      r ^= (int)a2[(i74_0_0 + 5) & 15] + (int)a2[a2.Length - 1 - i74_0_0 / 2] * 3;
      r = r * 31 + (int)a2[a2.Length / 2 - i74_0_0 / 4];
      r = r * 31 + (int)a2[a2.Length - 1 - i74_0_0];
    }
    r += (int)a2[^(0 + 1)];
    for (int i74_7_0 = 0; i74_7_0 < Math.Min(n, 15); i74_7_0 += 1)
    {
      r = r * 31 + (int)a2[i74_7_0];
    }
    return r;
  }
  static void R74(int r) { seed = (uint)(74 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (long)x); var a3 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M74(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("74 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M75(int[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i75_0_0 = 1; i75_0_0 < Math.Min(a1.Length, n); i75_0_0 += 1)
    {
      r = r * 13 + (int)s[i75_0_0];
      for (int i75_3_1 = 2; i75_3_1 < a0.Length; i75_3_1 += 3)
      {
        r = r * 13 + (int)s[i75_3_1];
        for (int i75_6_2 = 0; i75_6_2 < a1.Length; i75_6_2 += 1)
        {
          r = r * 5 + (int)s[i75_3_1];
          r = r * 31 + (int)s[s.Length - 2 - i75_6_2];
        }
      }
    }
    for (int i75_13_0 = 2; i75_13_0 < s.Length; i75_13_0 += 1)
    {
      r = r * 13 + (int)a0[i75_13_0];
      for (int i75_16_1 = 1; i75_16_1 < a1.Length; i75_16_1 += 1)
      {
        a0[a0.Length - 1 - i75_16_1] = unchecked((int)(r));
        a0[a0.Length - 1 - i75_16_1] = unchecked((int)(r));
      }
    }
    r += (int)a1[0];
    int i75_23_0 = -1;
    while (++i75_23_0 < s.Length)
    {
      r = r * 31 + (int)a1[a1.Length - 1 - i75_23_0];
      m -= 1;
    }
    r ^= a1.Length * 5;
    return r;
  }
  static void R75(int r) { seed = (uint)(75 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M75(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("75 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M76(short[] a0, sbyte[] a1, sbyte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int i76_0_0 = -1;
    while (++i76_0_0 < Math.Min(a2.Length, m))
    {
      r = r * 13 + (int)a0[i76_0_0];
      for (int i76_4_1 = 0; i76_4_1 < a0.Length; i76_4_1 += 1)
      {
        if ((int)a1[a1.Length - 1 - i76_4_1] < (int)a2[i76_0_0]) continue;
      }
    }
    r ^= a1.Length * 3;
    return r;
  }
  static void R76(int r) { seed = (uint)(76 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M76(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("76 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M77(byte[] a0, int[] a1, uint[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i77_0_0 = 1; i77_0_0 < Math.Min(n, 14); i77_0_0 += 3)
    {
      r = r * 13 + (int)a0[i77_0_0];
      r = r * 31 + (int)a1[(a1.Length - 1 - i77_0_0) & 15];
      int ui77_4_1 = Math.Min(a1.Length, m);
      for (int i77_4_1 = 0; i77_4_1 < ui77_4_1; i77_4_1 += 1)
      {
        c = c.Next;
        r = r * 31 + (int)a2[a2.Length - 1 - i77_4_1];
      }
    }
    r ^= a2.Length * 5;
    for (int i77_12_0 = 2; i77_12_0 < a0.Length; i77_12_0 += 3)
    {
      r = r * 31 + (int)a0[i77_12_0];
      int ui77_15_1 = Math.Min(m, 14);
      for (int i77_15_1 = 0; i77_15_1 < ui77_15_1; i77_15_1 += 2)
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i77_15_1];
        r ^= (int)a1[a1.Length - 1 - i77_15_1 / 2] + (int)a0[(i77_15_1 + 1) & 15] * 3;
        r ^= (int)a1[^(i77_12_0 + 1)] + (int)a0[i77_12_0] * 7;
        a2[a2.Length - 1 - i77_15_1] = unchecked((uint)(r + i77_15_1));
      }
    }
    r ^= a1.Length * 5;
    return r;
  }
  static void R77(int r) { seed = (uint)(77 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M77(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("77 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M78(ushort[] a0, sbyte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[^((n & 7) + 1)];
    int i78_1_0 = -1;
    while (++i78_1_0 < Math.Min(n, 16))
    {
      r = r * 13 + (int)a1[i78_1_0];
      r ^= (int)a1[(i78_1_0 + 5) & 15] + (int)s[i78_1_0] * 7;
      if ((int)s[i78_1_0] == i78_1_0) r += 5;
      if ((int)s[s.Length - 1 - i78_1_0 / 2] != i78_1_0) break;
      int ui78_8_1 = s.Length;
      for (int i78_8_1 = 0; i78_8_1 < ui78_8_1; i78_8_1 += 1)
      {
        r = r * 31 + (int)a1[a1.Length - 1 - i78_8_1];
        r = r * 5 + (int)a1[i78_1_0];
      }
    }
    int ui78_15_0 = c.A.Length;
    for (int i78_15_0 = 1; i78_15_0 < ui78_15_0; i78_15_0 += 1)
    {
      if ((int)a1[a1.Length - 1 - i78_15_0] > 3) continue;
      r = r * 31 + (int)a1[a1.Length - 1 - i78_15_0];
      r += n;
    }
    int ui78_22_0 = (n & 15);
    for (int i78_22_0 = 0; i78_22_0 < ui78_22_0; i78_22_0 += 1)
    {
      r = r * 31 + (int)s[s.Length - 1 - i78_22_0];
    }
    return r;
  }
  static void R78(int r) { seed = (uint)(78 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M78(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("78 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M79(int[] a0, sbyte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int ui79_0_0 = a0.Length;
    for (int i79_0_0 = 1; i79_0_0 < ui79_0_0; i79_0_0 += 2)
    {
      r = r * 13 + (int)a1[i79_0_0];
      for (int i79_4_1 = 0; i79_4_1 < a0.Length; i79_4_1 += 3)
      {
        r = r * 13 + (int)a1[i79_4_1];
        for (int i79_7_2 = 0; i79_7_2 < a0.Length; i79_7_2 += 1)
        {
          r = r * 31 + (int)a1[a1.Length - 2 - i79_7_2];
          a1[a1.Length - 2 - i79_7_2] = unchecked((sbyte)(r));
          a1[a1.Length - 2 - i79_7_2] = unchecked((sbyte)(r));
        }
      }
    }
    r += (int)a1[3];
    int ui79_16_0 = (n & 15);
    for (int i79_16_0 = 1; i79_16_0 < ui79_16_0; i79_16_0 += 1)
    {
      r = r * 13 + (int)a1[i79_16_0];
      int i79_20_1 = -1;
      while (++i79_20_1 < a0.Length)
      {
        r = r * 31 + (int)a1[a1.Length - 2 - i79_20_1];
      }
    }
    return r;
  }
  static void R79(int r) { seed = (uint)(79 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M79(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("79 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M80(uint[] a0, int[] a1, ushort[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int i80_0_0 = -1;
    while (++i80_0_0 < Math.Min(m, 15))
    {
      r = r * 31 + (int)a1[i80_0_0];
      for (int i80_4_1 = 0; i80_4_1 < a1.Length; i80_4_1 += 1)
      {
        r = r * 13 + (int)a0[i80_4_1];
        for (int i80_7_2 = 0; i80_7_2 < a1.Length; i80_7_2 += 2)
        {
          if ((int)a0[a0.Length - 1 - i80_7_2] == i80_4_1) r--;
          a0[a0.Length - 1 - i80_7_2] = unchecked((uint)(r));
          r = r * 5 + (int)a1[i80_4_1];
        }
      }
    }
    int ui80_15_0 = Math.Min(a0.Length, n);
    for (int i80_15_0 = 2; i80_15_0 < ui80_15_0; i80_15_0 += 3)
    {
      r = r * 13 + (int)a2[i80_15_0];
      r = r * 31 + (int)a1[a1.Length - 1 - i80_15_0];
      for (int i80_20_1 = 0; i80_20_1 < Math.Min(n, 14); i80_20_1 += 1)
      {
        r = r * 17 + (int)a1[a1.Length - 1];
        r = r * 31 + (int)a2[i80_15_0];
      }
    }
    for (int i80_26_0 = Math.Min(n, 15) - 1; i80_26_0 >= 2; i80_26_0 -= 3)
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i80_26_0];
      r = r * 31 + (int)a0[a0.Length - 1 - i80_26_0];
      r = r * 31 + (int)a0[a0.Length - 1 - i80_26_0];
    }
    return r;
  }
  static void R80(int r) { seed = (uint)(80 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M80(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("80 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M81(int[] a0, int[] a1, int[] a2, sbyte[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i81_0_0 = 2; i81_0_0 < a3.Length; i81_0_0 += 3)
    {
      a2[i81_0_0] += unchecked((int)(i81_0_0 + 1));
      r = r * 31 + (int)a2[a2.Length - i81_0_0 - 1];
      r += c.A.Length - i81_0_0;
      for (int i81_5_1 = 2; i81_5_1 < a1.Length; i81_5_1 += 1)
      {
        if ((int)a2[a2.Length - 1 - i81_5_1] == (int)a3[(int)((uint)i81_0_0 / 2)]) r += 5;
        a2[a2.Length - 1 - i81_5_1] = unchecked((int)(r));
        r = r * 31 + (int)a2[a2.Length - 1 - i81_5_1];
      }
    }
    r ^= a2.Length * 5;
    return r;
  }
  static void R81(int r) { seed = (uint)(81 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (int)x); var a3 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M81(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("81 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M82(long[] a0, long[] a1, long[] a2, byte[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i82_0_0 = m - 1; i82_0_0 >= 0; i82_0_0 -= 3)
    {
      a3[a3.Length - 1 - i82_0_0] = unchecked((byte)(r));
      if ((int)a3[a3.Length - 1 - i82_0_0] == (int)a0[(a0.Length - 1 - (n & 7)) & 15]) continue;
    }
    int i82_5_0 = -1;
    while (++i82_5_0 < a1.Length)
    {
      r = r * 13 + (int)a2[i82_5_0];
      for (int i82_9_1 = 2; i82_9_1 < Math.Min(a1.Length, m); i82_9_1 += 1)
      {
        a2[a2.Length - 1 - i82_9_1] = unchecked((long)(r));
        if ((int)a2[a2.Length - 1 - i82_9_1] < i82_5_0) continue;
        c = c.Next;
      }
    }
    return r;
  }
  static void R82(int r) { seed = (uint)(82 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (long)x); var a3 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M82(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("82 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M83(int[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i83_0_0 = 0; i83_0_0 < s.Length; i83_0_0 += 2)
    {
      r = r * 13 + (int)a1[i83_0_0];
      a0[i83_0_0] += unchecked((int)(i83_0_0 + 1));
      r = r * 31 + (int)a1[a1.Length - 1 - i83_0_0];
      for (int i83_5_1 = 0; i83_5_1 < Math.Min(a0.Length, m); i83_5_1 += 1)
      {
        r = r * 31 + (int)c.A[c.A.Length - 1 - i83_5_1];
        r = r * 5 + (int)a0[i83_0_0];
      }
    }
    return r;
  }
  static void R83(int r) { seed = (uint)(83 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M83(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("83 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M84(short[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i84_0_0 = 1; i84_0_0 < Math.Min(a0.Length, n); i84_0_0 += 2)
    {
      r = r * 13 + (int)a1[i84_0_0];
      int ui84_3_1 = 12;
      for (int i84_3_1 = 0; i84_3_1 < ui84_3_1; i84_3_1 += 1)
      {
        r = r * 31 + (int)a1[a1.Length - 1 - i84_3_1];
      }
    }
    return r;
  }
  static void R84(int r) { seed = (uint)(84 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M84(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("84 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M85(byte[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int ui85_0_0 = Math.Min(a0.Length, n);
    for (int i85_0_0 = 0; i85_0_0 < ui85_0_0; i85_0_0 += 3)
    {
      r ^= (int)a1[a1.Length - 1 - i85_0_0] * 7 + (int)a1[a1.Length - 1 - (n & 7)];
    }
    return r;
  }
  static void R85(int r) { seed = (uint)(85 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M85(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("85 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M86(long[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i86_0_0 = m - 1; i86_0_0 >= 2; i86_0_0 -= 2)
    {
      r = r * 31 + (int)s[i86_0_0];
      r = r * 31 + (int)c.A[i86_0_0];
      a0[a0.Length - 1 - i86_0_0] += unchecked((long)(i86_0_0 + 1));
      int ui86_5_1 = a0.Length;
      for (int i86_5_1 = 2; i86_5_1 < ui86_5_1; i86_5_1 += 2)
      {
        r ^= (int)c.A[c.A.Length - 1 - i86_5_1] * 3 + (int)s[i86_0_0 & 3];
        r = r * 31 + (int)c.A[c.A.Length - 1 - i86_5_1];
      }
    }
    r ^= c.A.Length * 3;
    r += (int)a1[(n & 7 + 5) & 15];
    for (int i86_14_0 = 0; i86_14_0 < s.Length; i86_14_0 += 1)
    {
      if ((int)a1[a1.Length - 1 - i86_14_0] == (int)c.A[c.A.Length - 1 - i86_14_0]) continue;
      r ^= (int)a1[i86_14_0 & 3] + (int)s[s.Length / 2 - i86_14_0 / 4] * 3;
      n ^= 1;
    }
    return r;
  }
  static void R86(int r) { seed = (uint)(86 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M86(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("86 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M87(uint[] a0, long[] a1, short[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[a2.Length - (n & 7) - 1];
    int i87_1_0 = -1;
    while (++i87_1_0 < a1.Length)
    {
      r = r * 13 + (int)a2[i87_1_0];
      int i87_5_1 = -1;
      while (++i87_5_1 < Math.Min(a1.Length, m))
      {
        r = r * 17 + (int)a2[^(i87_5_1 + 1)];
        r += a2.Length - i87_5_1;
        r += a2.Length - i87_1_0;
        a1[(i87_5_1 + 1) & 15] = unchecked((long)(r + i87_5_1));
      }
    }
    r += (int)a0[n & 7 & 3];
    for (int i87_15_0 = 2; i87_15_0 < Math.Min(m, 15); i87_15_0 += 2)
    {
      r += n;
      a0[a0.Length - 1 - i87_15_0] = unchecked((uint)(r));
      r = r * 31 + (int)a0[a0.Length - 1 - i87_15_0];
    }
    return r;
  }
  static void R87(int r) { seed = (uint)(87 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M87(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("87 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M88(byte[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i88_0_0 = 2; i88_0_0 < Math.Min(a0.Length, m); i88_0_0 += 2)
    {
      a1[a1.Length - 1 - i88_0_0] = unchecked((int)(r));
      r ^= (int)a1[a1.Length - 1 - i88_0_0] * 7 + (int)a0[((n & 7) + 5) & 15];
      r = r * 5 + (int)a0[(n & 7)];
    }
    return r;
  }
  static void R88(int r) { seed = (uint)(88 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M88(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("88 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M89(uint[] a0, byte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[a1.Length - 1 - (n & 7)];
    for (int i89_1_0 = 1; i89_1_0 < Math.Min(m, 16); i89_1_0 += 1)
    {
      r = r * 13 + (int)a1[i89_1_0];
      for (int i89_4_1 = 2; i89_4_1 < Math.Min(a0.Length, n); i89_4_1 += 3)
      {
        r = r * 31 + (int)a1[a1.Length - 2 - i89_4_1];
      }
    }
    r += (int)a0[0];
    for (int i89_10_0 = 0; i89_10_0 < Math.Min(m, 15); i89_10_0 += 1)
    {
      a1[a1.Length - 1 - i89_10_0] = unchecked((byte)(r + i89_10_0));
      a0[a0.Length - 1 - i89_10_0] += unchecked((uint)(i89_10_0 + 1));
      for (int i89_14_1 = 2; i89_14_1 < Math.Min(a1.Length, m); i89_14_1 += 1)
      {
        r = r * 13 + (int)a0[i89_14_1];
        int i89_17_2 = -1;
        while (++i89_17_2 < a1.Length)
        {
          r ^= (int)a0[a0.Length - 2 - i89_17_2] * 7 + (int)a1[i89_14_1];
        }
      }
    }
    return r;
  }
  static void R89(int r) { seed = (uint)(89 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M89(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("89 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M90(uint[] a0, int[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[(int)((uint)0 / 2)];
    for (int i90_1_0 = 2; i90_1_0 < Math.Min(a0.Length, m); i90_1_0 += 1)
    {
      r = r * 13 + (int)a0[i90_1_0];
      for (int i90_4_1 = 0; i90_4_1 < (n & 15); i90_4_1 += 2)
      {
        a1[a1.Length - 1 - i90_4_1] += unchecked((int)(r + 1));
        r += n;
      }
    }
    return r;
  }
  static void R90(int r) { seed = (uint)(90 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M90(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("90 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M91(long[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i91_0_0 = 1; i91_0_0 < Math.Min(a0.Length, m); i91_0_0 += 3)
    {
      r = r * 13 + (int)s[i91_0_0];
      int ui91_3_1 = s.Length;
      for (int i91_3_1 = 2; i91_3_1 < ui91_3_1; i91_3_1 += 1)
      {
        r = r * 13 + (int)a0[i91_3_1];
        r = r * 31 + (int)a1[a1.Length - 1 - i91_0_0];
        int i91_8_2 = -1;
        while (++i91_8_2 < n)
        {
          a1[a1.Length - 1 - i91_8_2] = unchecked((int)(r));
          r ^= (int)a1[a1.Length - 1 - i91_8_2] * 7 + (int)a1[(i91_3_1 + 1) & 15];
        }
      }
    }
    int i91_16_0 = -1;
    while (++i91_16_0 < Math.Min(a1.Length, m))
    {
      r = r * 13 + (int)a1[i91_16_0];
      a1[i91_16_0] += unchecked((int)(i91_16_0 + 1));
      int i91_21_1 = -1;
      while (++i91_21_1 < m)
      {
        r = r * 5 + (int)a1[(i91_16_0 + 1) & 15];
        r ^= (int)s[s.Length - 1 - i91_21_1] * 7 + (int)s[s.Length - 1 - i91_16_0];
        r = r * 5 + (int)s[s.Length - 1 - i91_16_0];
      }
    }
    r ^= s.Length * 3;
    r += (int)s[s.Length - 2];
    for (int i91_31_0 = 0; i91_31_0 < Math.Min(n, 14); i91_31_0 += 1)
    {
      r = r * 13 + (int)s[i91_31_0];
      a1[a1.Length - 1 - i91_31_0] += unchecked((int)(i91_31_0 + 1));
      r = r * 31 + (int)a0[a0.Length / 2 - i91_31_0 / 4];
      int ui91_36_1 = Math.Min(n, 15);
      for (int i91_36_1 = 0; i91_36_1 < ui91_36_1; i91_36_1 += 1)
      {
        r = r * 17 + (int)s[s.Length - 1 - i91_36_1 / 2];
        r = r * 31 + (int)s[s.Length - 1 - i91_36_1];
      }
    }
    return r;
  }
  static void R91(int r) { seed = (uint)(91 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M91(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("91 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M92(short[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int i92_0_0 = -1;
    while (++i92_0_0 < Math.Min(a1.Length, n))
    {
      r = r * 13 + (int)a0[i92_0_0];
      int ui92_4_1 = Math.Min(a1.Length, n);
      for (int i92_4_1 = 1; i92_4_1 < ui92_4_1; i92_4_1 += 3)
      {
        r = r * 13 + (int)a0[i92_4_1];
        r = r * 31 + (int)a1[i92_0_0];
        r = r * 31 + (int)a0[a0.Length - 1 - i92_0_0];
        int ui92_10_2 = Math.Min(n, 14);
        for (int i92_10_2 = 0; i92_10_2 < ui92_10_2; i92_10_2 += 1)
        {
          if ((int)a0[a0.Length - 2 - i92_10_2] == (int)a0[a0.Length - i92_4_1 - 1]) continue;
          r = r * 31 + (int)a0[a0.Length - 2 - i92_10_2];
        }
      }
    }
    for (int i92_18_0 = 0; i92_18_0 < n; i92_18_0 += 1)
    {
      r = r * 13 + (int)a1[i92_18_0];
      r = r * 31 + (int)a1[a1.Length - 1 - i92_18_0];
      for (int i92_22_1 = 0; i92_22_1 < (n & 15); i92_22_1 += 1)
      {
        r = r * 17 + (int)a1[a1.Length - 1];
        r = r * 31 + (int)a1[(int)((uint)i92_18_0 / 2)];
        r += n;
      }
    }
    return r;
  }
  static void R92(int r) { seed = (uint)(92 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M92(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("92 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M93(ushort[] a0, short[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[a1.Length - 1 - (n & 7) / 2];
    int i93_1_0 = -1;
    while (++i93_1_0 < a0.Length)
    {
      r = r * 13 + (int)a0[i93_1_0];
      r = r * 31 + (int)a0[i93_1_0];
      for (int i93_6_1 = 0; i93_6_1 < Math.Min(a0.Length, n); i93_6_1 += 3)
      {
        r = r * 17 + (int)a1[a1.Length - 1];
        r = r * 31 + (int)a1[^(i93_1_0 + 1)];
        a1[a1.Length - 1 - i93_1_0] += unchecked((short)(i93_1_0 + 1));
      }
    }
    for (int i93_13_0 = 0; i93_13_0 < a1.Length; i93_13_0 += 3)
    {
      r = r * 31 + (int)a1[(i93_13_0 + 5) & 15];
      a0[i93_13_0] = unchecked((ushort)(r + i93_13_0));
      for (int i93_17_1 = 2; i93_17_1 < (n & 15); i93_17_1 += 1)
      {
        c = c.Next;
        r = r * 31 + (int)a0[a0.Length - 1 - i93_17_1];
      }
    }
    r ^= a0.Length * 5;
    return r;
  }
  static void R93(int r) { seed = (uint)(93 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M93(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("93 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M94(long[] a0, short[] a1, byte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[(n & 7 + 2) & 15];
    int i94_1_0 = -1;
    while (++i94_1_0 < a0.Length)
    {
      a2[a2.Length - 1 - i94_1_0] = unchecked((byte)(r + i94_1_0));
      for (int i94_5_1 = 0; i94_5_1 < a0.Length; i94_5_1 += 1)
      {
        r = r * 17 + (int)a2[a2.Length - 1 - i94_5_1];
        r = r * 31 + (int)a2[(a2.Length - 1 - i94_5_1) & 15];
      }
    }
    r ^= a2.Length * 5;
    return r;
  }
  static void R94(int r) { seed = (uint)(94 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M94(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("94 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M95(int[] a0, sbyte[] a1, ushort[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)s[s.Length - 1 - 0];
    int i95_1_0 = -1;
    while (++i95_1_0 < a0.Length)
    {
      r = r * 13 + (int)a1[i95_1_0];
      for (int i95_5_1 = 0; i95_5_1 < Math.Min(m, 16); i95_5_1 += 1)
      {
        r = r * 13 + (int)s[i95_5_1];
        c = c.Next;
        int ui95_9_2 = Math.Min(a2.Length, m);
        for (int i95_9_2 = 0; i95_9_2 < ui95_9_2; i95_9_2 += 1)
        {
          r = r * 17 + (int)s[s.Length - 1 - i95_9_2];
          if ((int)a1[^(i95_5_1 + 1)] > r) r += 5;
          r = r * 31 + (int)a0[a0.Length - 1 - i95_5_1];
          r ^= (int)a2[i95_9_2] + (int)a2[a2.Length - 1 - i95_9_2] * 7;
        }
      }
    }
    r ^= s.Length * 5;
    return r;
  }
  static void R95(int r) { seed = (uint)(95 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M95(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("95 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M96(long[] a0, short[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i96_0_0 = a2.Length - 1; i96_0_0 >= 2; i96_0_0 -= 2)
    {
      r = r * 31 + (int)a0[(a0.Length - 1 - i96_0_0) & 15];
      r = r * 31 + (int)a0[a0.Length - i96_0_0 - 1];
      r ^= (int)a0[a0.Length - 1 - i96_0_0] + (int)a2[a2.Length - 1 - i96_0_0] * 7;
      for (int i96_5_1 = 0; i96_5_1 < 12; i96_5_1 += 1)
      {
        r = r * 31 + (int)a0[a0.Length - 1 - i96_5_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i96_5_1];
      }
    }
    r += (int)a0[a0.Length - 2];
    int ui96_12_0 = 12;
    for (int i96_12_0 = 0; i96_12_0 < ui96_12_0; i96_12_0 += 3)
    {
      a0[a0.Length - 1 - i96_12_0] += unchecked((long)(r + 1));
    }
    r ^= a0.Length * 5;
    return r;
  }
  static void R96(int r) { seed = (uint)(96 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M96(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("96 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M97(int[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[3];
    for (int i97_1_0 = 0; i97_1_0 < c.A.Length; i97_1_0 += 1)
    {
      a0[^(i97_1_0 + 1)] = unchecked((int)(r + i97_1_0));
      int ui97_4_1 = Math.Min(c.A.Length, m);
      for (int i97_4_1 = 0; i97_4_1 < ui97_4_1; i97_4_1 += 2)
      {
        if ((int)a1[a1.Length - 1 - i97_4_1] < (int)a0[a0.Length / 2 - i97_1_0 / 4]) continue;
        r ^= (int)a1[a1.Length - 1 - i97_4_1] * 7 + (int)a0[a0.Length - 1 - i97_1_0];
        r = r * 5 + (int)c.A[(i97_1_0 + 1) & 15];
      }
    }
    for (int i97_12_0 = 2; i97_12_0 < Math.Min(a1.Length, n); i97_12_0 += 2)
    {
      r = r * 31 + (int)c.A[c.A.Length - 1 - i97_12_0];
    }
    r ^= c.A.Length * 3;
    return r;
  }
  static void R97(int r) { seed = (uint)(97 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M97(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("97 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M98(uint[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[3];
    int ui98_1_0 = m;
    for (int i98_1_0 = 1; i98_1_0 < ui98_1_0; i98_1_0 += 2)
    {
      r = r * 13 + (int)a1[i98_1_0];
      for (int i98_5_1 = a0.Length - 1; i98_5_1 >= 1; i98_5_1 -= 3)
      {
        r += a1.Length - i98_1_0;
        for (int i98_8_2 = 0; i98_8_2 < Math.Min(n, 15); i98_8_2 += 1)
        {
          r = r * 17 + (int)a1[(a1.Length - 1 - i98_8_2) & 15];
          r += n;
          a0[a0.Length - 1] = unchecked((uint)(r + i98_5_1));
          r = r * 31 + (int)a1[(i98_5_1 + 1) & 15];
        }
      }
    }
    r += (int)a1[(a1.Length - 1 - (n & 7)) & 15];
    for (int i98_18_0 = 0; i98_18_0 < Math.Min(m, 14); i98_18_0 += 1)
    {
      r = r * 13 + (int)a1[i98_18_0];
      r ^= (int)a1[a1.Length - 1 - i98_18_0] + (int)a0[a0.Length - i98_18_0 - 1] * 3;
      for (int i98_22_1 = 0; i98_22_1 < a0.Length; i98_22_1 += 1)
      {
        r ^= (int)a1[a1.Length - 1 - i98_22_1] * 7 + (int)a0[a0.Length - 1 - i98_18_0 / 2];
      }
    }
    return r;
  }
  static void R98(int r) { seed = (uint)(98 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M98(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("98 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M99(byte[] a0, sbyte[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i99_0_0 = 0; i99_0_0 < Math.Min(n, 16); i99_0_0 += 3)
    {
      r = r * 13 + (int)a2[i99_0_0];
      r = r * 31 + (int)a2[i99_0_0];
      r = r * 31 + (int)a2[a2.Length - i99_0_0 - 1];
      r = r * 31 + (int)a1[i99_0_0];
      for (int i99_6_1 = a1.Length - 1; i99_6_1 >= 0; i99_6_1 -= 3)
      {
        r += n;
        r = r * 31 + (int)a2[a2.Length - 1 - i99_6_1];
      }
    }
    return r;
  }
  static void R99(int r) { seed = (uint)(99 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M99(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("99 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  static int Main(string[] args) { int only = args.Length > 0 ? int.Parse(args[0]) : -1; for (int r = 0; r < 14; r++) {
    if (only < 0 || only == 0) R0(r);
    if (only < 0 || only == 1) R1(r);
    if (only < 0 || only == 2) R2(r);
    if (only < 0 || only == 3) R3(r);
    if (only < 0 || only == 4) R4(r);
    if (only < 0 || only == 5) R5(r);
    if (only < 0 || only == 6) R6(r);
    if (only < 0 || only == 7) R7(r);
    if (only < 0 || only == 8) R8(r);
    if (only < 0 || only == 9) R9(r);
    if (only < 0 || only == 10) R10(r);
    if (only < 0 || only == 11) R11(r);
    if (only < 0 || only == 12) R12(r);
    if (only < 0 || only == 13) R13(r);
    if (only < 0 || only == 14) R14(r);
    if (only < 0 || only == 15) R15(r);
    if (only < 0 || only == 16) R16(r);
    if (only < 0 || only == 17) R17(r);
    if (only < 0 || only == 18) R18(r);
    if (only < 0 || only == 19) R19(r);
    if (only < 0 || only == 20) R20(r);
    if (only < 0 || only == 21) R21(r);
    if (only < 0 || only == 22) R22(r);
    if (only < 0 || only == 23) R23(r);
    if (only < 0 || only == 24) R24(r);
    if (only < 0 || only == 25) R25(r);
    if (only < 0 || only == 26) R26(r);
    if (only < 0 || only == 27) R27(r);
    if (only < 0 || only == 28) R28(r);
    if (only < 0 || only == 29) R29(r);
    if (only < 0 || only == 30) R30(r);
    if (only < 0 || only == 31) R31(r);
    if (only < 0 || only == 32) R32(r);
    if (only < 0 || only == 33) R33(r);
    if (only < 0 || only == 34) R34(r);
    if (only < 0 || only == 35) R35(r);
    if (only < 0 || only == 36) R36(r);
    if (only < 0 || only == 37) R37(r);
    if (only < 0 || only == 38) R38(r);
    if (only < 0 || only == 39) R39(r);
    if (only < 0 || only == 40) R40(r);
    if (only < 0 || only == 41) R41(r);
    if (only < 0 || only == 42) R42(r);
    if (only < 0 || only == 43) R43(r);
    if (only < 0 || only == 44) R44(r);
    if (only < 0 || only == 45) R45(r);
    if (only < 0 || only == 46) R46(r);
    if (only < 0 || only == 47) R47(r);
    if (only < 0 || only == 48) R48(r);
    if (only < 0 || only == 49) R49(r);
    if (only < 0 || only == 50) R50(r);
    if (only < 0 || only == 51) R51(r);
    if (only < 0 || only == 52) R52(r);
    if (only < 0 || only == 53) R53(r);
    if (only < 0 || only == 54) R54(r);
    if (only < 0 || only == 55) R55(r);
    if (only < 0 || only == 56) R56(r);
    if (only < 0 || only == 57) R57(r);
    if (only < 0 || only == 58) R58(r);
    if (only < 0 || only == 59) R59(r);
    if (only < 0 || only == 60) R60(r);
    if (only < 0 || only == 61) R61(r);
    if (only < 0 || only == 62) R62(r);
    if (only < 0 || only == 63) R63(r);
    if (only < 0 || only == 64) R64(r);
    if (only < 0 || only == 65) R65(r);
    if (only < 0 || only == 66) R66(r);
    if (only < 0 || only == 67) R67(r);
    if (only < 0 || only == 68) R68(r);
    if (only < 0 || only == 69) R69(r);
    if (only < 0 || only == 70) R70(r);
    if (only < 0 || only == 71) R71(r);
    if (only < 0 || only == 72) R72(r);
    if (only < 0 || only == 73) R73(r);
    if (only < 0 || only == 74) R74(r);
    if (only < 0 || only == 75) R75(r);
    if (only < 0 || only == 76) R76(r);
    if (only < 0 || only == 77) R77(r);
    if (only < 0 || only == 78) R78(r);
    if (only < 0 || only == 79) R79(r);
    if (only < 0 || only == 80) R80(r);
    if (only < 0 || only == 81) R81(r);
    if (only < 0 || only == 82) R82(r);
    if (only < 0 || only == 83) R83(r);
    if (only < 0 || only == 84) R84(r);
    if (only < 0 || only == 85) R85(r);
    if (only < 0 || only == 86) R86(r);
    if (only < 0 || only == 87) R87(r);
    if (only < 0 || only == 88) R88(r);
    if (only < 0 || only == 89) R89(r);
    if (only < 0 || only == 90) R90(r);
    if (only < 0 || only == 91) R91(r);
    if (only < 0 || only == 92) R92(r);
    if (only < 0 || only == 93) R93(r);
    if (only < 0 || only == 94) R94(r);
    if (only < 0 || only == 95) R95(r);
    if (only < 0 || only == 96) R96(r);
    if (only < 0 || only == 97) R97(r);
    if (only < 0 || only == 98) R98(r);
    if (only < 0 || only == 99) R99(r);
  } return 100; }
}