using System; using System.Runtime.CompilerServices;
#pragma warning disable
public class C { public int[] A; public short[] B; public C Next; }
public static class P {
  static uint seed; static int Rn(int n) { seed = seed * 1664525 + 1013904223; return (int)((seed >> 8) % (uint)n); }
  static T[] Mk<T>(int r, Func<int, T> f) { var a = new T[r < 9 ? 16 : r < 11 ? 17 : 16 + Rn(3)]; for (int i = 0; i < a.Length; i++) a[i] = f(Rn(i % 3 == 0 ? 1000000 : 100)); return a; }
  static C MkC(int r) => new C { A = Mk(r, x => x), B = Mk(r, x => (short)x) };
  static long H(Array a) { long h = 17; foreach (object o in a) h = h * 31 + Convert.ToInt64(o); return h; }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M0(ushort[] a0, uint[] a1, byte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i0_0_0 = Math.Min(n, 16) - 1; i0_0_0 >= 1; i0_0_0 -= 1)
    {
      r = r * 13 + (int)a0[i0_0_0];
      r ^= (int)a0[a0.Length - 3] + (int)a0[i0_0_0] * 3;
      int ui0_4_1 = a1.Length;
      for (int i0_4_1 = 0; i0_4_1 < ui0_4_1; i0_4_1 += 2)
      {
        r = r * 31 + (int)a0[a0.Length - 1 - i0_4_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i0_4_1];
      }
    }
    return r;
  }
  static void R0(int r) { seed = (uint)(0 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (uint)x); var a2 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M0(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("0 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M1(uint[] a0, short[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i1_0_0 = 0; i1_0_0 < Math.Min(a1.Length, m); i1_0_0 += 2)
    {
      r = r * 13 + (int)c.A[i1_0_0];
      int ui1_3_1 = Math.Min(n, 15);
      for (int i1_3_1 = 0; i1_3_1 < ui1_3_1; i1_3_1 += 2)
      {
        r = r * 13 + (int)c.A[i1_3_1];
        for (int i1_7_2 = 1; i1_7_2 < a1.Length; i1_7_2 += 2)
        {
          r = r * 17 + (int)c.A[c.A.Length - 1 - i1_7_2];
          r = r * 31 + (int)c.A[(i1_7_2 + 5) & 15];
        }
      }
    }
    r ^= c.A.Length * 3;
    r += (int)a1[(int)((uint)0 / 2)];
    for (int i1_16_0 = 2; i1_16_0 < Math.Min(a0.Length, m); i1_16_0 += 2)
    {
      r = r * 13 + (int)a1[i1_16_0];
      int ui1_19_1 = Math.Min(n, 15);
      for (int i1_19_1 = 0; i1_19_1 < ui1_19_1; i1_19_1 += 1)
      {
        c = c.Next;
        r = r * 31 + (int)a1[a1.Length - 1 - i1_19_1];
      }
    }
    return r;
  }
  static void R1(int r) { seed = (uint)(1 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M1(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("1 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M2(sbyte[] a0, long[] a1, short[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int ui2_0_0 = Math.Min(a2.Length, m);
    for (int i2_0_0 = 0; i2_0_0 < ui2_0_0; i2_0_0 += 2)
    {
      r = r * 13 + (int)a1[i2_0_0];
      int ui2_4_1 = a2.Length;
      for (int i2_4_1 = 2; i2_4_1 < ui2_4_1; i2_4_1 += 1)
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i2_4_1];
        r ^= (int)a1[^(i2_4_1 + 1)] + (int)a2[a2.Length - i2_4_1 - 1] * 3;
      }
    }
    for (int i2_11_0 = Math.Min(a2.Length, n) - 1; i2_11_0 >= 0; i2_11_0 -= 1)
    {
      r = r * 13 + (int)a1[i2_11_0];
      for (int i2_14_1 = 1; i2_14_1 < Math.Min(m, 14); i2_14_1 += 3)
      {
        r ^= (int)a0[a0.Length - 1 - i2_14_1] * 7 + (int)a1[a1.Length - 1 - i2_11_0];
      }
    }
    r ^= a0.Length * 3;
    int ui2_20_0 = m;
    for (int i2_20_0 = 1; i2_20_0 < ui2_20_0; i2_20_0 += 3)
    {
      r += a0.Length - i2_20_0;
      int ui2_24_1 = Math.Min(m, 15);
      for (int i2_24_1 = 0; i2_24_1 < ui2_24_1; i2_24_1 += 3)
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i2_24_1];
        r = r * 31 + (int)a1[i2_20_0];
        a2[a2.Length - 1 - i2_24_1] = unchecked((short)(r + i2_24_1));
      }
    }
    r ^= a1.Length * 3;
    return r;
  }
  static void R2(int r) { seed = (uint)(2 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M2(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("2 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M3(int[] a0, int[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[n & 7];
    for (int i3_1_0 = 0; i3_1_0 < a0.Length; i3_1_0 += 1)
    {
      r = r * 13 + (int)a2[i3_1_0];
      int ui3_4_1 = n;
      for (int i3_4_1 = 1; i3_4_1 < ui3_4_1; i3_4_1 += 1)
      {
        r = r * 5 + (int)a0[(i3_1_0 + 2) & 15];
        r = r * 31 + (int)a2[a2.Length - 1 - i3_4_1];
        r = r * 31 + (int)a2[a2.Length - 1 - i3_4_1];
      }
    }
    r ^= a2.Length * 3;
    r += (int)a2[(a2.Length - 1 - 0) & 15];
    int ui3_14_0 = a1.Length;
    for (int i3_14_0 = 0; i3_14_0 < ui3_14_0; i3_14_0 += 1)
    {
      c = c.Next;
      m += 1;
      int i3_19_1 = -1;
      while (++i3_19_1 < a1.Length)
      {
        a2[a2.Length - 2 - i3_19_1] = unchecked((long)(r));
        a2[a2.Length - 2 - i3_19_1] = unchecked((long)(r));
      }
    }
    int ui3_26_0 = a2.Length;
    for (int i3_26_0 = 1; i3_26_0 < ui3_26_0; i3_26_0 += 1)
    {
      r = r * 13 + (int)a1[i3_26_0];
      for (int i3_30_1 = 0; i3_30_1 < Math.Min(a2.Length, m); i3_30_1 += 2)
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i3_30_1];
        r = r * 31 + (int)a1[(i3_30_1 + 1) & 15];
        r = r * 31 + (int)a1[i3_30_1];
      }
    }
    return r;
  }
  static void R3(int r) { seed = (uint)(3 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M3(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("3 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M4(long[] a0, long[] a1, byte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)s[3];
    for (int i4_1_0 = Math.Min(n, 16) - 1; i4_1_0 >= 0; i4_1_0 -= 1)
    {
      if ((int)s[(s.Length - 1 - i4_1_0) & 15] > (int)a1[a1.Length - 1 - i4_1_0]) r ^= i4_1_0;
      r = r * 31 + (int)s[(int)((uint)i4_1_0 / 2)];
    }
    r ^= s.Length * 3;
    return r;
  }
  static void R4(int r) { seed = (uint)(4 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M4(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("4 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M5(long[] a0, short[] a1, int[] a2, ushort[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[a2.Length - 1 - (n & 7)];
    int i5_1_0 = -1;
    while (++i5_1_0 < a1.Length)
    {
      if ((int)a2[i5_1_0] > (int)a3[i5_1_0]) r ^= i5_1_0;
      a3[i5_1_0 & 3] = unchecked((ushort)(r + i5_1_0));
      r ^= (int)a3[a3.Length - 1 - i5_1_0] + (int)a1[a1.Length - i5_1_0 - 1] * 3;
      for (int i5_7_1 = 0; i5_7_1 < Math.Min(n, 15); i5_7_1 += 1)
      {
        r = r * 31 + (int)a2[a2.Length - 1 - i5_7_1];
      }
    }
    return r;
  }
  static void R5(int r) { seed = (uint)(5 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (int)x); var a3 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M5(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("5 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M6(sbyte[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int i6_0_0 = -1;
    while (++i6_0_0 < m)
    {
      r = r * 13 + (int)a0[i6_0_0];
      int ui6_4_1 = Math.Min(a1.Length, n);
      for (int i6_4_1 = 0; i6_4_1 < ui6_4_1; i6_4_1 += 1)
      {
        r = r * 5 + (int)a0[a0.Length - 2];
        a0[a0.Length - 1 - i6_4_1] = unchecked((sbyte)(r));
      }
    }
    for (int i6_11_0 = 0; i6_11_0 < Math.Min(m, 16); i6_11_0 += 1)
    {
      r = r * 13 + (int)a1[i6_11_0];
      int i6_14_1 = -1;
      while (++i6_14_1 < Math.Min(m, 15))
      {
        r = r * 13 + (int)a1[i6_14_1];
        r = r * 31 + (int)a1[a1.Length - i6_11_0 - 1];
        int ui6_19_2 = a0.Length;
        for (int i6_19_2 = 2; i6_19_2 < ui6_19_2; i6_19_2 += 2)
        {
          r = r * 17 + (int)a1[a1.Length - 1 - i6_19_2];
          r = r * 31 + (int)a1[a1.Length - 1 - i6_14_1];
          r = r * 31 + (int)a1[i6_19_2];
          r += n;
        }
      }
    }
    return r;
  }
  static void R6(int r) { seed = (uint)(6 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M6(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("6 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M7(ushort[] a0, byte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i7_0_0 = 0; i7_0_0 < Math.Min(m, 16); i7_0_0 += 1)
    {
      r ^= (int)a1[a1.Length - 1 - i7_0_0] * 7 + (int)a0[(3 + 2) & 15];
      r = r * 31 + (int)a1[a1.Length - 1 - i7_0_0];
    }
    return r;
  }
  static void R7(int r) { seed = (uint)(7 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M7(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("7 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M8(byte[] a0, byte[] a1, short[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i8_0_0 = 2; i8_0_0 < Math.Min(m, 14); i8_0_0 += 3)
    {
      r = r * 13 + (int)a0[i8_0_0];
      for (int i8_3_1 = 0; i8_3_1 < Math.Min(n, 15); i8_3_1 += 2)
      {
        c = c.Next;
        r = r * 31 + (int)a0[a0.Length - 1 - i8_3_1];
      }
    }
    r ^= a0.Length * 5;
    int i8_10_0 = -1;
    while (++i8_10_0 < a0.Length)
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i8_10_0];
      a0[a0.Length - 1 - i8_10_0] += unchecked((byte)(i8_10_0 + 1));
      int ui8_15_1 = Math.Min(a0.Length, m);
      for (int i8_15_1 = 0; i8_15_1 < ui8_15_1; i8_15_1 += 2)
      {
        r = r * 17 + (int)a2[a2.Length - 1 - i8_15_1];
        r ^= (int)a2[^(i8_15_1 + 1)] + (int)a0[(i8_15_1 + 5) & 15] * 3;
        r += a0.Length - i8_10_0;
        r = r * 31 + (int)a2[^(i8_10_0 + 1)];
      }
    }
    r ^= a2.Length * 5;
    return r;
  }
  static void R8(int r) { seed = (uint)(8 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M8(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("8 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M9(int[] a0, short[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[0 & 7];
    for (int i9_1_0 = 0; i9_1_0 < a1.Length; i9_1_0 += 3)
    {
      if ((int)a0[a0.Length - 2 - i9_1_0] != (n & 7)) continue;
      r = r * 31 + (int)a0[a0.Length - 2 - i9_1_0];
    }
    r ^= a0.Length * 5;
    return r;
  }
  static void R9(int r) { seed = (uint)(9 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M9(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("9 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M10(uint[] a0, int[] a1, uint[] a2, short[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)c.A[3];
    int i10_1_0 = -1;
    while (++i10_1_0 < 12)
    {
      r = r * 5 + (int)a0[3 & 7];
      r = r * 31 + (int)c.A[c.A.Length - 1 - i10_1_0];
      r = r * 5 + (int)a3[a3.Length - 1 - 3];
    }
    r ^= c.A.Length * 3;
    for (int i10_9_0 = 2; i10_9_0 < a0.Length; i10_9_0 += 1)
    {
      if ((int)a1[a1.Length - 1 - i10_9_0] < (n & 7)) r--;
      a1[a1.Length - 1 - i10_9_0] += unchecked((int)(r + 1));
      if ((int)a1[a1.Length - 1 - i10_9_0] == (int)a3[((n & 7) + 5) & 15]) r += 5;
    }
    r ^= a1.Length * 5;
    int i10_16_0 = -1;
    while (++i10_16_0 < (n & 15))
    {
      r = r * 13 + (int)a0[i10_16_0];
      for (int i10_20_1 = a2.Length - 1; i10_20_1 >= 1; i10_20_1 -= 1)
      {
        r ^= (int)a0[a0.Length - 1 - i10_20_1] * 3 + (int)a3[(i10_16_0 + 5) & 15];
        a0[a0.Length - 1 - i10_20_1] += unchecked((uint)(r + 1));
      }
    }
    return r;
  }
  static void R10(int r) { seed = (uint)(10 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (uint)x); var a3 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M10(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("10 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M11(int[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)c.A[c.A.Length - 1 - (n & 7)];
    int i11_1_0 = -1;
    while (++i11_1_0 < a1.Length)
    {
      r = r * 13 + (int)c.A[i11_1_0];
      a0[a0.Length - 1 - i11_1_0] = unchecked((int)(r + i11_1_0));
      r = r * 31 + (int)c.A[c.A.Length - 1 - i11_1_0];
      int ui11_7_1 = Math.Min(a1.Length, m);
      for (int i11_7_1 = 1; i11_7_1 < ui11_7_1; i11_7_1 += 2)
      {
        r = r * 17 + (int)c.A[c.A.Length - 1 - i11_7_1];
        r = r * 31 + (int)c.A[i11_7_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i11_1_0];
      }
    }
    r ^= c.A.Length * 3;
    for (int i11_16_0 = 0; i11_16_0 < Math.Min(m, 14); i11_16_0 += 3)
    {
      r = r * 13 + (int)c.A[i11_16_0];
      int i11_19_1 = -1;
      while (++i11_19_1 < a1.Length)
      {
        r += n;
        r = r * 31 + (int)c.A[c.A.Length - 2 - i11_19_1];
        r = r * 31 + (int)c.A[c.A.Length - 2 - i11_19_1];
      }
    }
    r ^= c.A.Length * 3;
    return r;
  }
  static void R11(int r) { seed = (uint)(11 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M11(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("11 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M12(long[] a0, ushort[] a1, int[] a2, long[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    int ui12_0_0 = a2.Length;
    for (int i12_0_0 = 0; i12_0_0 < ui12_0_0; i12_0_0 += 1)
    {
      r = r * 31 + (int)a2[a2.Length - i12_0_0 - 1];
      r = r * 31 + (int)a0[a0.Length - 1 - i12_0_0];
      a1[a1.Length - 1 - i12_0_0] = unchecked((ushort)(r + i12_0_0));
      for (int i12_6_1 = 0; i12_6_1 < a0.Length; i12_6_1 += 1)
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i12_6_1];
        r += a3.Length - i12_6_1;
        r = r * 31 + (int)a0[a0.Length - 1 - i12_6_1];
        a0[i12_6_1] = unchecked((long)(r + i12_6_1));
      }
    }
    for (int i12_14_0 = 2; i12_14_0 < a0.Length; i12_14_0 += 1)
    {
      r = r * 13 + (int)a1[i12_14_0];
      for (int i12_17_1 = 1; i12_17_1 < (n & 15); i12_17_1 += 1)
      {
        r = r * 31 + (int)a1[a1.Length - 1 - i12_17_1];
        c = c.Next;
      }
    }
    r += (int)a3[0];
    for (int i12_24_0 = 0; i12_24_0 < a1.Length; i12_24_0 += 1)
    {
      r = r * 31 + (int)a3[a3.Length - 1 - i12_24_0];
      r = r * 31 + (int)a3[i12_24_0];
      r ^= (int)a3[a3.Length - 1 - i12_24_0] + (int)a0[a0.Length - 1] * 3;
      int i12_29_1 = -1;
      while (++i12_29_1 < m)
      {
        r = r * 17 + (int)a3[(a3.Length - 1 - i12_29_1) & 15];
        r = r * 31 + (int)a3[(a3.Length - 1 - i12_24_0) & 15];
      }
    }
    return r;
  }
  static void R12(int r) { seed = (uint)(12 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => (int)x); var a3 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M12(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("12 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M13(byte[] a0, uint[] a1, ushort[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int ui13_0_0 = Math.Min(m, 15);
    for (int i13_0_0 = 2; i13_0_0 < ui13_0_0; i13_0_0 += 1)
    {
      r = r * 31 + (int)c.A[c.A.Length - 2 - i13_0_0];
      r = r * 5 + (int)a2[(int)((uint)(n & 7) / 2)];
    }
    int ui13_6_0 = Math.Min(n, 15);
    for (int i13_6_0 = 2; i13_6_0 < ui13_6_0; i13_6_0 += 1)
    {
      r = r * 13 + (int)c.A[i13_6_0];
      for (int i13_10_1 = 2; i13_10_1 < a2.Length; i13_10_1 += 1)
      {
        a1[a1.Length - 2 - i13_10_1] += unchecked((uint)(r + 1));
        r ^= (int)a1[a1.Length - 2 - i13_10_1] * 3 + (int)a1[a1.Length - 1 - i13_6_0];
      }
    }
    r ^= a1.Length * 5;
    for (int i13_17_0 = 0; i13_17_0 < Math.Min(n, 15); i13_17_0 += 1)
    {
      r = r * 13 + (int)c.A[i13_17_0];
      int ui13_20_1 = Math.Min(m, 14);
      for (int i13_20_1 = 2; i13_20_1 < ui13_20_1; i13_20_1 += 1)
      {
        r = r * 31 + (int)a2[a2.Length - 1 - i13_20_1];
      }
    }
    return r;
  }
  static void R13(int r) { seed = (uint)(13 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (uint)x); var a2 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M13(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("13 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M14(int[] a0, long[] a1, sbyte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i14_0_0 = 0; i14_0_0 < a0.Length; i14_0_0 += 1)
    {
      r = r * 13 + (int)a1[i14_0_0];
      int i14_3_1 = -1;
      while (++i14_3_1 < Math.Min(a2.Length, m))
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i14_3_1];
        r ^= (int)a0[(a0.Length - 1 - i14_0_0) & 15] + (int)a2[a2.Length - 1 - i14_0_0] * 3;
      }
    }
    for (int i14_10_0 = m - 1; i14_10_0 >= 0; i14_10_0 -= 3)
    {
      r = r * 13 + (int)a2[i14_10_0];
      for (int i14_13_1 = 0; i14_13_1 < a0.Length; i14_13_1 += 2)
      {
        r = r * 17 + (int)a2[a2.Length - 1 - i14_13_1 / 2];
        r ^= (int)a0[a0.Length - 1 - i14_10_0] + (int)a2[a2.Length - 1 - i14_10_0] * 7;
        a2[i14_13_1] = unchecked((sbyte)(r + i14_13_1));
        r = r * 31 + (int)a1[i14_13_1];
      }
    }
    return r;
  }
  static void R14(int r) { seed = (uint)(14 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M14(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("14 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M15(byte[] a0, int[] a1, uint[] a2, sbyte[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    int ui15_0_0 = Math.Min(n, 16);
    for (int i15_0_0 = 2; i15_0_0 < ui15_0_0; i15_0_0 += 1)
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i15_0_0];
      a0[a0.Length - 1 - i15_0_0] = unchecked((byte)(r));
      r ^= (int)a0[a0.Length - 1 - i15_0_0] * 7 + (int)a2[^(3 + 1)];
    }
    int ui15_7_0 = (n & 15);
    for (int i15_7_0 = 2; i15_7_0 < ui15_7_0; i15_7_0 += 3)
    {
      a2[a2.Length - 2 - i15_7_0] = unchecked((uint)(r));
      r = r * 31 + (int)a2[a2.Length - 2 - i15_7_0];
    }
    r += (int)a3[n & 7];
    for (int i15_14_0 = 2; i15_14_0 < 12; i15_14_0 += 1)
    {
      r = r * 13 + (int)a1[i15_14_0];
      for (int i15_17_1 = 1; i15_17_1 < Math.Min(a1.Length, n); i15_17_1 += 1)
      {
        a3[a3.Length - 1 - i15_17_1] += unchecked((sbyte)(r + 1));
        a3[a3.Length - 1 - i15_17_1] += unchecked((sbyte)(r + 1));
        r ^= (int)a3[a3.Length - 1 - i15_17_1] * 3 + (int)a1[i15_14_0];
      }
    }
    r ^= a3.Length * 3;
    return r;
  }
  static void R15(int r) { seed = (uint)(15 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (uint)x); var a3 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M15(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("15 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M16(long[] a0, long[] a1, uint[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i16_0_0 = a0.Length - 1; i16_0_0 >= 0; i16_0_0 -= 1)
    {
      a2[a2.Length - 1 - i16_0_0] += unchecked((uint)(r + 1));
      r = r * 31 + (int)a2[a2.Length - 1 - i16_0_0];
    }
    r += (int)a2[a2.Length - 1 - (n & 7)];
    for (int i16_6_0 = 0; i16_6_0 < Math.Min(a0.Length, m); i16_6_0 += 1)
    {
      r = r * 13 + (int)a1[i16_6_0];
      int ui16_9_1 = a1.Length;
      for (int i16_9_1 = 0; i16_9_1 < ui16_9_1; i16_9_1 += 3)
      {
        r = r * 17 + (int)a2[a2.Length - i16_9_1 - 1];
        r = r * 31 + (int)a2[^(i16_6_0 + 1)];
      }
    }
    r ^= a2.Length * 5;
    return r;
  }
  static void R16(int r) { seed = (uint)(16 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M16(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("16 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M17(int[] a0, sbyte[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[n & 7];
    int ui17_1_0 = a2.Length;
    for (int i17_1_0 = 1; i17_1_0 < ui17_1_0; i17_1_0 += 2)
    {
      r += a0.Length - i17_1_0;
      if ((int)a1[i17_1_0] < r) r += 5;
      r ^= (int)a1[i17_1_0 & 7] + (int)s[^(i17_1_0 + 1)] * 3;
      int ui17_7_1 = n;
      for (int i17_7_1 = 1; i17_7_1 < ui17_7_1; i17_7_1 += 1)
      {
        r = r * 17 + (int)a0[a0.Length - i17_7_1 - 1];
        a0[^(i17_1_0 + 1)] = unchecked((int)(r + i17_1_0));
        r = r * 31 + (int)a0[a0.Length - i17_1_0 - 1];
      }
    }
    int ui17_15_0 = Math.Min(m, 14);
    for (int i17_15_0 = 0; i17_15_0 < ui17_15_0; i17_15_0 += 1)
    {
      r = r * 13 + (int)a0[i17_15_0];
      for (int i17_19_1 = 0; i17_19_1 < 12; i17_19_1 += 1)
      {
        r = r * 13 + (int)a0[i17_19_1];
        int ui17_22_2 = a2.Length;
        for (int i17_22_2 = 0; i17_22_2 < ui17_22_2; i17_22_2 += 3)
        {
          r = r * 31 + (int)a0[a0.Length - 1 - i17_22_2];
        }
      }
    }
    for (int i17_29_0 = 0; i17_29_0 < Math.Min(a1.Length, m); i17_29_0 += 1)
    {
      r = r * 13 + (int)a2[i17_29_0];
      for (int i17_32_1 = 0; i17_32_1 < Math.Min(s.Length, m); i17_32_1 += 1)
      {
        r = r * 17 + (int)a2[a2.Length - 1 - i17_32_1 / 2];
        a1[a1.Length - i17_32_1 - 1] += unchecked((sbyte)(i17_32_1 + 1));
        a1[a1.Length - 1 - i17_29_0] += unchecked((sbyte)(i17_29_0 + 1));
        if ((int)a2[i17_29_0] < i17_29_0) r += 5;
      }
    }
    return r;
  }
  static void R17(int r) { seed = (uint)(17 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M17(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("17 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M18(byte[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int ui18_0_0 = Math.Min(n, 15);
    for (int i18_0_0 = 1; i18_0_0 < ui18_0_0; i18_0_0 += 2)
    {
      a0[a0.Length - 1 - i18_0_0] += unchecked((byte)(i18_0_0 + 1));
      r = r * 31 + (int)a1[a1.Length - 1 - i18_0_0 / 2];
      r = r * 31 + (int)a0[(i18_0_0 + 5) & 15];
      for (int i18_6_1 = 0; i18_6_1 < n; i18_6_1 += 1)
      {
        a1[a1.Length - 1 - i18_6_1] = unchecked((ushort)(r));
        r = r * 5 + (int)a1[a1.Length - 1 - i18_0_0];
      }
    }
    for (int i18_12_0 = 0; i18_12_0 < a1.Length; i18_12_0 += 3)
    {
      c = c.Next;
      r = r * 31 + (int)a0[a0.Length - 1 - i18_12_0];
      r ^= (int)a0[a0.Length - 1 - i18_12_0] * 3 + (int)a0[(n & 7)];
    }
    return r;
  }
  static void R18(int r) { seed = (uint)(18 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M18(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("18 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M19(ushort[] a0, uint[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[a2.Length - 1 - 0];
    for (int i19_1_0 = 1; i19_1_0 < a1.Length; i19_1_0 += 2)
    {
      r = r * 13 + (int)a2[i19_1_0];
      for (int i19_4_1 = 0; i19_4_1 < Math.Min(m, 14); i19_4_1 += 1)
      {
        r = r * 13 + (int)a2[i19_4_1];
        for (int i19_7_2 = 0; i19_7_2 < m; i19_7_2 += 1)
        {
          r = r * 31 + (int)a2[a2.Length - 1 - i19_7_2];
        }
      }
    }
    r ^= a2.Length * 3;
    int ui19_14_0 = Math.Min(n, 16);
    for (int i19_14_0 = 0; i19_14_0 < ui19_14_0; i19_14_0 += 1)
    {
      r = r * 13 + (int)a1[i19_14_0];
      for (int i19_18_1 = 0; i19_18_1 < Math.Min(n, 15); i19_18_1 += 1)
      {
        r = r * 13 + (int)a2[i19_18_1];
        r = r * 31 + (int)a2[a2.Length / 2 - i19_14_0 / 4];
        int ui19_22_2 = Math.Min(n, 16);
        for (int i19_22_2 = 1; i19_22_2 < ui19_22_2; i19_22_2 += 1)
        {
          r = r * 17 + (int)a1[a1.Length - 1 - i19_22_2];
          r = r * 31 + (int)a1[(a1.Length - 1 - i19_22_2) & 15];
          r = r * 31 + (int)a0[a0.Length / 2 - i19_22_2 / 4];
          r += a0.Length - i19_22_2;
        }
      }
    }
    r ^= a1.Length * 3;
    return r;
  }
  static void R19(int r) { seed = (uint)(19 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (uint)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M19(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("19 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M20(long[] a0, int[] a1, long[] a2, long[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)s[3];
    for (int i20_1_0 = 2; i20_1_0 < Math.Min(m, 14); i20_1_0 += 1)
    {
      r = r * 13 + (int)a0[i20_1_0];
      int ui20_4_1 = Math.Min(n, 14);
      for (int i20_4_1 = 1; i20_4_1 < ui20_4_1; i20_4_1 += 1)
      {
        r = r * 13 + (int)a0[i20_4_1];
        for (int i20_8_2 = 2; i20_8_2 < n; i20_8_2 += 2)
        {
          r = r * 5 + (int)a1[a1.Length - 1 - i20_4_1];
          r = r * 31 + (int)s[s.Length - 1 - i20_8_2];
        }
      }
    }
    return r;
  }
  static void R20(int r) { seed = (uint)(20 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (long)x); var a3 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M20(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("20 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M21(uint[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int i21_0_0 = -1;
    while (++i21_0_0 < (n & 15))
    {
      r = r * 13 + (int)s[i21_0_0];
      for (int i21_4_1 = 0; i21_4_1 < Math.Min(m, 15); i21_4_1 += 3)
      {
        r = r * 31 + (int)a1[a1.Length - 1 - i21_4_1];
        int i21_7_2 = -1;
        while (++i21_7_2 < Math.Min(a1.Length, m))
        {
          r = r * 17 + (int)s[s.Length - i21_7_2 - 1];
          r = r * 31 + (int)s[i21_4_1];
          r = r * 31 + (int)a1[a1.Length - 1 - i21_7_2];
        }
      }
    }
    for (int i21_16_0 = 2; i21_16_0 < a0.Length; i21_16_0 += 1)
    {
      r = r * 13 + (int)s[i21_16_0];
      for (int i21_19_1 = 0; i21_19_1 < n; i21_19_1 += 3)
      {
        r = r * 13 + (int)s[i21_19_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i21_19_1];
        for (int i21_23_2 = 2; i21_23_2 < a0.Length; i21_23_2 += 1)
        {
          r ^= (int)s[s.Length - 1 - i21_23_2] * 7 + (int)a0[i21_19_1];
        }
      }
    }
    r += (int)a0[a0.Length - 1 - (n & 7) / 2];
    int i21_30_0 = -1;
    while (++i21_30_0 < Math.Min(m, 14))
    {
      r = r * 13 + (int)a0[i21_30_0];
      r = r * 31 + (int)a0[a0.Length - 1];
      r = r * 31 + (int)a0[i21_30_0];
      a0[a0.Length - 1 - i21_30_0 / 2] = unchecked((uint)(r + i21_30_0));
      for (int i21_37_1 = 0; i21_37_1 < Math.Min(m, 14); i21_37_1 += 2)
      {
        r += n;
        r = r * 31 + (int)a0[a0.Length - 2 - i21_37_1];
      }
    }
    return r;
  }
  static void R21(int r) { seed = (uint)(21 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M21(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("21 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M22(short[] a0, sbyte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int i22_0_0 = -1;
    while (++i22_0_0 < a0.Length)
    {
      r += n;
      c = c.Next;
      r = r * 31 + (int)c.A[c.A.Length - 2 - i22_0_0];
    }
    return r;
  }
  static void R22(int r) { seed = (uint)(22 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M22(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("22 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M23(long[] a0, uint[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 2];
    for (int i23_1_0 = Math.Min(m, 14) - 1; i23_1_0 >= 0; i23_1_0 -= 2)
    {
      r = r * 13 + (int)a0[i23_1_0];
      int ui23_4_1 = Math.Min(a1.Length, n);
      for (int i23_4_1 = 0; i23_4_1 < ui23_4_1; i23_4_1 += 1)
      {
        a0[a0.Length - 2 - i23_4_1] += unchecked((long)(r + 1));
      }
    }
    r ^= a0.Length * 3;
    r += (int)a1[n & 7];
    for (int i23_12_0 = 2; i23_12_0 < n; i23_12_0 += 1)
    {
      r = r * 13 + (int)a1[i23_12_0];
      r = r * 31 + (int)a1[a1.Length - 1 - i23_12_0 / 2];
      r = r * 31 + (int)a1[(a1.Length - 1 - i23_12_0) & 15];
      for (int i23_17_1 = Math.Min(n, 16) - 1; i23_17_1 >= 0; i23_17_1 -= 3)
      {
        r = r * 31 + (int)a1[a1.Length - 1 - i23_17_1];
        r = r * 31 + (int)a1[a1.Length - 1 - i23_17_1];
      }
    }
    return r;
  }
  static void R23(int r) { seed = (uint)(23 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M23(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("23 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M24(long[] a0, short[] a1, ushort[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i24_0_0 = 0; i24_0_0 < Math.Min(n, 16); i24_0_0 += 1)
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i24_0_0];
      r += n;
      r = r * 31 + (int)a0[a0.Length - 1 - i24_0_0];
    }
    r += (int)a0[(a0.Length - 1 - (n & 7)) & 15];
    for (int i24_7_0 = 0; i24_7_0 < n; i24_7_0 += 1)
    {
      r = r * 13 + (int)a0[i24_7_0];
      for (int i24_10_1 = 0; i24_10_1 < a1.Length; i24_10_1 += 2)
      {
        r = r * 13 + (int)a0[i24_10_1];
        int i24_13_2 = -1;
        while (++i24_13_2 < a1.Length)
        {
          r ^= (int)a0[a0.Length - 1 - i24_13_2] * 7 + (int)a2[a2.Length - 1 - i24_10_1];
        }
      }
    }
    return r;
  }
  static void R24(int r) { seed = (uint)(24 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M24(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("24 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M25(short[] a0, ushort[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i25_0_0 = 2; i25_0_0 < Math.Min(m, 15); i25_0_0 += 1)
    {
      r = r * 13 + (int)a0[i25_0_0];
      for (int i25_3_1 = 1; i25_3_1 < m; i25_3_1 += 1)
      {
        a1[i25_3_1] = unchecked((ushort)(r + i25_3_1));
        for (int i25_6_2 = 0; i25_6_2 < n; i25_6_2 += 1)
        {
          r = r * 5 + (int)a1[(i25_3_1 + 5) & 15];
          r = r * 31 + (int)a0[a0.Length - 1 - i25_6_2];
          r = r * 31 + (int)a0[a0.Length - 1 - i25_6_2];
        }
      }
    }
    return r;
  }
  static void R25(int r) { seed = (uint)(25 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M25(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("25 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M26(long[] a0, short[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i26_0_0 = 2; i26_0_0 < Math.Min(s.Length, m); i26_0_0 += 2)
    {
      r = r * 31 + (int)a1[a1.Length - 1 - i26_0_0];
      r = r * 31 + (int)a1[a1.Length - 1 - i26_0_0];
    }
    r += (int)a0[a0.Length - 1 - (n & 7)];
    for (int i26_6_0 = 0; i26_6_0 < s.Length; i26_6_0 += 1)
    {
      a0[i26_6_0] = unchecked((long)(r + i26_6_0));
      for (int i26_9_1 = 2; i26_9_1 < Math.Min(m, 15); i26_9_1 += 1)
      {
        r = r * 17 + (int)a0[a0.Length - 2];
        a1[a1.Length - 1 - i26_6_0] += unchecked((short)(i26_6_0 + 1));
        a0[(a0.Length - 1 - i26_9_1) & 15] = unchecked((long)(r + i26_9_1));
        r = r * 31 + (int)a1[i26_9_1];
      }
    }
    r += (int)c.A[3];
    for (int i26_18_0 = Math.Min(m, 15) - 1; i26_18_0 >= 2; i26_18_0 -= 3)
    {
      r = r * 31 + (int)c.A[c.A.Length / 2 - i26_18_0 / 4];
      if ((int)a1[i26_18_0] < i26_18_0) continue;
      r ^= (int)c.A[c.A.Length - i26_18_0 - 1] + (int)a0[(int)((uint)i26_18_0 / 2)] * 7;
      for (int i26_23_1 = 1; i26_23_1 < (n & 15); i26_23_1 += 1)
      {
        r = r * 17 + (int)c.A[c.A.Length - 1 - i26_23_1 / 2];
        r += c.A.Length - i26_18_0;
        r += n;
      }
    }
    r ^= c.A.Length * 3;
    return r;
  }
  static void R26(int r) { seed = (uint)(26 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M26(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("26 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M27(sbyte[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int ui27_0_0 = a0.Length;
    for (int i27_0_0 = 0; i27_0_0 < ui27_0_0; i27_0_0 += 2)
    {
      r = r * 13 + (int)a1[i27_0_0];
      int ui27_4_1 = Math.Min(n, 15);
      for (int i27_4_1 = 0; i27_4_1 < ui27_4_1; i27_4_1 += 1)
      {
        r = r * 13 + (int)a1[i27_4_1];
        for (int i27_8_2 = 0; i27_8_2 < Math.Min(a0.Length, n); i27_8_2 += 1)
        {
          r ^= (int)a1[a1.Length - 1 - i27_8_2] * 7 + (int)a1[i27_4_1];
        }
      }
    }
    int i27_14_0 = -1;
    while (++i27_14_0 < (n & 15))
    {
      r ^= (int)a0[a0.Length - 1 - i27_14_0] + (int)a1[i27_14_0] * 7;
    }
    return r;
  }
  static void R27(int r) { seed = (uint)(27 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M27(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("27 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M28(int[] a0, byte[] a1, long[] a2, byte[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    int ui28_0_0 = s.Length;
    for (int i28_0_0 = 1; i28_0_0 < ui28_0_0; i28_0_0 += 2)
    {
      r = r * 13 + (int)a3[i28_0_0];
      for (int i28_4_1 = 1; i28_4_1 < Math.Min(m, 15); i28_4_1 += 1)
      {
        r = r * 31 + (int)a3[a3.Length - 1 - i28_4_1];
        r = r * 31 + (int)a3[a3.Length - 1 - i28_4_1];
      }
    }
    r ^= a3.Length * 3;
    return r;
  }
  static void R28(int r) { seed = (uint)(28 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (long)x); var a3 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M28(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("28 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M29(long[] a0, sbyte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 3];
    for (int i29_1_0 = (n & 15) - 1; i29_1_0 >= 0; i29_1_0 -= 1)
    {
      r = r * 13 + (int)a1[i29_1_0];
      r = r * 31 + (int)a0[(i29_1_0 + 1) & 15];
      a1[a1.Length - 1 - i29_1_0] = unchecked((sbyte)(r + i29_1_0));
      r ^= (int)a0[a0.Length - 1 - i29_1_0] + (int)a0[a0.Length - 1 - i29_1_0 / 2] * 3;
      for (int i29_7_1 = 0; i29_7_1 < (n & 15); i29_7_1 += 3)
      {
        r = r * 17 + (int)a0[a0.Length - 1 - i29_7_1 / 2];
        a0[i29_7_1] = unchecked((long)(r + i29_7_1));
        r = r * 31 + (int)a1[i29_7_1];
      }
    }
    r ^= a0.Length * 5;
    for (int i29_15_0 = 1; i29_15_0 < Math.Min(n, 16); i29_15_0 += 1)
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i29_15_0];
      r += a1.Length - i29_15_0;
      for (int i29_19_1 = Math.Min(n, 14) - 1; i29_19_1 >= 0; i29_19_1 -= 1)
      {
        r = r * 31 + (int)a1[a1.Length - 1 - i29_19_1];
      }
    }
    return r;
  }
  static void R29(int r) { seed = (uint)(29 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M29(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("29 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M30(long[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i30_0_0 = 1; i30_0_0 < n; i30_0_0 += 2)
    {
      r ^= (int)a1[a1.Length - 1 - i30_0_0] * 3 + (int)c.A[3];
      if ((int)a1[a1.Length - 1 - i30_0_0] != 3) continue;
      a1[a1.Length - 1 - i30_0_0] = unchecked((long)(r));
    }
    r += (int)a1[(a1.Length - 1 - (n & 7)) & 15];
    for (int i30_7_0 = Math.Min(n, 14) - 1; i30_7_0 >= 1; i30_7_0 -= 1)
    {
      r ^= (int)c.A[c.A.Length - 1 - i30_7_0] + (int)c.A[c.A.Length - 1 - i30_7_0 / 2] * 7;
      if ((int)a1[(a1.Length - 1 - i30_7_0) & 15] == (int)c.A[c.A.Length - 1 - i30_7_0]) r += 5;
      r = r * 31 + (int)a1[a1.Length - i30_7_0 - 1];
    }
    return r;
  }
  static void R30(int r) { seed = (uint)(30 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M30(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("30 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M31(ushort[] a0, short[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i31_0_0 = Math.Min(m, 16) - 1; i31_0_0 >= 0; i31_0_0 -= 2)
    {
      r = r * 13 + (int)a1[i31_0_0];
      r ^= (int)a1[a1.Length - 1] + (int)c.A[c.A.Length - 1 - i31_0_0] * 7;
      r ^= (int)a0[(i31_0_0 + 2) & 15] + (int)c.A[c.A.Length / 2 - i31_0_0 / 4] * 3;
      r = r * 31 + (int)a1[a1.Length - 1 - i31_0_0];
      int i31_6_1 = -1;
      while (++i31_6_1 < Math.Min(n, 14))
      {
        r = r * 13 + (int)a1[i31_6_1];
        r ^= (int)a1[i31_6_1] + (int)c.A[c.A.Length - 1 - i31_6_1] * 3;
        for (int i31_11_2 = 1; i31_11_2 < Math.Min(m, 14); i31_11_2 += 1)
        {
          r = r * 17 + (int)a1[a1.Length - 1 - i31_11_2];
          if ((int)a1[i31_6_1] == i31_6_1) r += 5;
          a0[i31_6_1] = unchecked((ushort)(r + i31_6_1));
        }
      }
    }
    int ui31_19_0 = 12;
    for (int i31_19_0 = 1; i31_19_0 < ui31_19_0; i31_19_0 += 1)
    {
      if ((int)a1[i31_19_0] != (int)c.A[c.A.Length - 1 - i31_19_0]) continue;
      r += c.A.Length - i31_19_0;
      int i31_24_1 = -1;
      while (++i31_24_1 < Math.Min(n, 15))
      {
        r = r * 31 + (int)c.A[c.A.Length - 1 - i31_24_1];
        r = r * 31 + (int)c.A[c.A.Length - 1 - i31_24_1];
      }
    }
    r ^= c.A.Length * 3;
    for (int i31_32_0 = 1; i31_32_0 < Math.Min(n, 14); i31_32_0 += 1)
    {
      r = r * 13 + (int)a1[i31_32_0];
      int ui31_35_1 = a1.Length;
      for (int i31_35_1 = 0; i31_35_1 < ui31_35_1; i31_35_1 += 1)
      {
        r = r * 13 + (int)a0[i31_35_1];
        a1[i31_32_0] += unchecked((short)(i31_32_0 + 1));
        r ^= (int)a0[i31_32_0 & 3] + (int)a0[i31_32_0] * 3;
        r = r * 31 + (int)a0[i31_32_0];
        for (int i31_42_2 = 0; i31_42_2 < a1.Length; i31_42_2 += 3)
        {
          r ^= (int)a0[a0.Length - 1 - i31_42_2] * 7 + (int)a1[a1.Length / 2 - i31_35_1 / 4];
          r ^= (int)a0[a0.Length - 1 - i31_42_2] * 7 + (int)a0[(a0.Length - 1 - i31_35_1) & 15];
        }
      }
    }
    return r;
  }
  static void R31(int r) { seed = (uint)(31 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M31(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("31 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M32(sbyte[] a0, short[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[a2.Length - 1 - (n & 7)];
    for (int i32_1_0 = 0; i32_1_0 < Math.Min(m, 16); i32_1_0 += 2)
    {
      r = r * 13 + (int)a2[i32_1_0];
      for (int i32_4_1 = 1; i32_4_1 < Math.Min(m, 16); i32_4_1 += 2)
      {
        a2[a2.Length - 1 - i32_4_1] += unchecked((int)(r + 1));
        r = r * 31 + (int)a2[a2.Length - 1 - i32_4_1];
      }
    }
    r += (int)c.A[3 & 7];
    for (int i32_11_0 = 0; i32_11_0 < m; i32_11_0 += 1)
    {
      a0[a0.Length - i32_11_0 - 1] = unchecked((sbyte)(r + i32_11_0));
      m ^= 1;
      for (int i32_15_1 = 0; i32_15_1 < Math.Min(n, 15); i32_15_1 += 2)
      {
        r = r * 13 + (int)c.A[i32_15_1];
        for (int i32_18_2 = 0; i32_18_2 < s.Length; i32_18_2 += 1)
        {
          r = r * 31 + (int)c.A[c.A.Length - 1 - i32_18_2];
          r = r * 5 + (int)a1[i32_15_1 & 7];
        }
      }
    }
    return r;
  }
  static void R32(int r) { seed = (uint)(32 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M32(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("32 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M33(ushort[] a0, short[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i33_0_0 = 0; i33_0_0 < Math.Min(c.A.Length, m); i33_0_0 += 1)
    {
      r = r * 31 + (int)a1[i33_0_0];
      int i33_3_1 = -1;
      while (++i33_3_1 < Math.Min(a2.Length, n))
      {
        a1[a1.Length - 1 - i33_3_1] += unchecked((short)(r + 1));
      }
    }
    r ^= a1.Length * 3;
    int ui33_10_0 = Math.Min(m, 15);
    for (int i33_10_0 = 0; i33_10_0 < ui33_10_0; i33_10_0 += 1)
    {
      r = r * 13 + (int)a2[i33_10_0];
      r += a0.Length - i33_10_0;
      r = r * 31 + (int)a2[a2.Length - 1 - i33_10_0];
      r = r * 31 + (int)a0[(int)((uint)i33_10_0 / 2)];
      int i33_17_1 = -1;
      while (++i33_17_1 < a1.Length)
      {
        r += a1.Length - i33_17_1;
        int i33_21_2 = -1;
        while (++i33_21_2 < 12)
        {
          r += n;
          r = r * 31 + (int)a2[a2.Length - 1 - i33_21_2];
        }
      }
    }
    return r;
  }
  static void R33(int r) { seed = (uint)(33 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M33(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("33 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M34(long[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i34_0_0 = 2; i34_0_0 < Math.Min(s.Length, m); i34_0_0 += 1)
    {
      r = r * 31 + (int)a1[a1.Length - 1 - i34_0_0];
    }
    int i34_4_0 = -1;
    while (++i34_4_0 < Math.Min(s.Length, m))
    {
      r = r * 31 + (int)a1[a1.Length - 1 - i34_4_0];
    }
    r ^= a1.Length * 5;
    int ui34_10_0 = s.Length;
    for (int i34_10_0 = 0; i34_10_0 < ui34_10_0; i34_10_0 += 3)
    {
      r = r * 13 + (int)s[i34_10_0];
      for (int i34_14_1 = Math.Min(n, 16) - 1; i34_14_1 >= 1; i34_14_1 -= 1)
      {
        r = r * 31 + (int)a0[a0.Length - 2 - i34_14_1];
        r = r * 31 + (int)a0[a0.Length - 2 - i34_14_1];
      }
    }
    return r;
  }
  static void R34(int r) { seed = (uint)(34 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M34(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("34 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M35(ushort[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i35_0_0 = 1; i35_0_0 < Math.Min(m, 15); i35_0_0 += 1)
    {
      if ((int)a1[a1.Length - 1 - i35_0_0] == 3) r += 5;
    }
    r += (int)a0[3];
    int i35_5_0 = -1;
    while (++i35_5_0 < c.A.Length)
    {
      r = r * 13 + (int)a1[i35_5_0];
      a1[(int)((uint)i35_5_0 / 2)] = unchecked((int)(r + i35_5_0));
      int ui35_10_1 = Math.Min(n, 14);
      for (int i35_10_1 = 1; i35_10_1 < ui35_10_1; i35_10_1 += 3)
      {
        a0[a0.Length - 1 - i35_10_1] += unchecked((ushort)(r + 1));
      }
    }
    return r;
  }
  static void R35(int r) { seed = (uint)(35 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M35(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("35 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M36(sbyte[] a0, short[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 1];
    int i36_1_0 = -1;
    while (++i36_1_0 < Math.Min(m, 15))
    {
      a0[a0.Length - 2 - i36_1_0] += unchecked((sbyte)(r + 1));
      if ((int)a0[a0.Length - 2 - i36_1_0] == r) r--;
      c = c.Next;
    }
    return r;
  }
  static void R36(int r) { seed = (uint)(36 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M36(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("36 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M37(sbyte[] a0, sbyte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i37_0_0 = 0; i37_0_0 < Math.Min(m, 15); i37_0_0 += 1)
    {
      r = r * 31 + (int)a1[i37_0_0];
      r ^= (int)a0[a0.Length - 1 - i37_0_0] + (int)a0[a0.Length - 1 - i37_0_0] * 7;
      for (int i37_4_1 = 1; i37_4_1 < m; i37_4_1 += 2)
      {
        r += n;
        r = r * 5 + (int)a0[i37_0_0];
        r = r * 31 + (int)a0[a0.Length - 2 - i37_4_1];
      }
    }
    int i37_11_0 = -1;
    while (++i37_11_0 < Math.Min(m, 15))
    {
      r = r * 13 + (int)a0[i37_11_0];
      r = r * 31 + (int)a0[a0.Length - 1 - i37_11_0];
      r ^= (int)a1[a1.Length - 1 - i37_11_0] + (int)a0[i37_11_0] * 7;
      r = r * 31 + (int)a1[a1.Length - 1 - i37_11_0];
      int ui37_18_1 = (n & 15);
      for (int i37_18_1 = 1; i37_18_1 < ui37_18_1; i37_18_1 += 3)
      {
        r = r * 13 + (int)a1[i37_18_1];
        if ((int)a1[i37_11_0] > r) r ^= i37_11_0;
        r = r * 31 + (int)a0[a0.Length - 1 - i37_18_1];
        for (int i37_24_2 = 0; i37_24_2 < Math.Min(a1.Length, n); i37_24_2 += 3)
        {
          r = r * 17 + (int)a0[a0.Length - 1 - i37_24_2];
          r = r * 31 + (int)a1[i37_18_1];
        }
      }
    }
    for (int i37_31_0 = 0; i37_31_0 < Math.Min(a1.Length, n); i37_31_0 += 1)
    {
      if ((int)a0[a0.Length - 1 - i37_31_0] < (int)a0[a0.Length - 1 - i37_31_0]) r--;
      for (int i37_34_1 = 0; i37_34_1 < Math.Min(m, 15); i37_34_1 += 1)
      {
        if ((int)a0[a0.Length / 2 - i37_34_1 / 4] == r) r ^= i37_34_1;
        int ui37_37_2 = Math.Min(n, 16);
        for (int i37_37_2 = 0; i37_37_2 < ui37_37_2; i37_37_2 += 1)
        {
          r = r * 17 + (int)a0[a0.Length - 1 - i37_37_2];
          r = r * 31 + (int)a1[i37_34_1];
          r ^= (int)a0[a0.Length - 1 - i37_34_1] + (int)a1[a1.Length - 1 - i37_34_1 / 2] * 7;
          r ^= (int)a0[a0.Length - 1 - i37_37_2] + (int)a0[a0.Length - 1 - i37_37_2] * 3;
        }
      }
    }
    return r;
  }
  static void R37(int r) { seed = (uint)(37 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M37(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("37 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M38(long[] a0, uint[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[^(0 + 1)];
    for (int i38_1_0 = 0; i38_1_0 < Math.Min(a1.Length, n); i38_1_0 += 2)
    {
      r = r * 13 + (int)a0[i38_1_0];
      for (int i38_4_1 = 2; i38_4_1 < Math.Min(m, 14); i38_4_1 += 2)
      {
        a0[a0.Length - 1 - i38_4_1] = unchecked((long)(r));
        r ^= (int)a0[a0.Length - 1 - i38_4_1] * 7 + (int)a1[a1.Length - 1 - i38_1_0];
      }
    }
    r ^= a0.Length * 3;
    int i38_11_0 = -1;
    while (++i38_11_0 < Math.Min(a0.Length, n))
    {
      r = r * 13 + (int)a1[i38_11_0];
      for (int i38_15_1 = 2; i38_15_1 < Math.Min(a0.Length, n); i38_15_1 += 2)
      {
        a1[a1.Length - 1 - i38_15_1] += unchecked((uint)(r + 1));
      }
    }
    return r;
  }
  static void R38(int r) { seed = (uint)(38 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M38(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("38 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M39(long[] a0, uint[] a1, byte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[0];
    int i39_1_0 = -1;
    while (++i39_1_0 < a1.Length)
    {
      r = r * 31 + (int)a2[a2.Length - 1 - i39_1_0];
      a2[a2.Length - i39_1_0 - 1] += unchecked((byte)(i39_1_0 + 1));
      m ^= 1;
      for (int i39_7_1 = 0; i39_7_1 < a1.Length; i39_7_1 += 3)
      {
        r = r * 31 + (int)a2[a2.Length - 1 - i39_7_1];
        r = r * 31 + (int)a2[a2.Length - 1 - i39_7_1];
      }
    }
    r += (int)a0[n & 7];
    int ui39_14_0 = Math.Min(m, 16);
    for (int i39_14_0 = 0; i39_14_0 < ui39_14_0; i39_14_0 += 1)
    {
      r = r * 13 + (int)a0[i39_14_0];
      r = r * 31 + (int)a0[i39_14_0 & 3];
      r ^= (int)a0[a0.Length - 1 - i39_14_0] + (int)a0[a0.Length - 1 - i39_14_0] * 3;
      a0[a0.Length - 1 - i39_14_0] += unchecked((long)(i39_14_0 + 1));
      for (int i39_21_1 = Math.Min(a1.Length, n) - 1; i39_21_1 >= 0; i39_21_1 -= 1)
      {
        r = r * 13 + (int)a0[i39_21_1];
        c = c.Next;
        if ((int)a0[(i39_14_0 + 1) & 15] != (int)a0[i39_14_0]) r += 5;
        int i39_26_2 = -1;
        while (++i39_26_2 < Math.Min(m, 14))
        {
          r = r * 31 + (int)a0[a0.Length - 1 - i39_26_2];
          r = r * 31 + (int)a0[a0.Length - 1 - i39_26_2];
        }
      }
    }
    return r;
  }
  static void R39(int r) { seed = (uint)(39 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (uint)x); var a2 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M39(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("39 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M40(sbyte[] a0, short[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i40_0_0 = 0; i40_0_0 < Math.Min(a1.Length, m); i40_0_0 += 1)
    {
      if ((int)a0[a0.Length - 1 - i40_0_0] == 3) r--;
    }
    return r;
  }
  static void R40(int r) { seed = (uint)(40 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M40(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("40 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M41(uint[] a0, long[] a1, uint[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i41_0_0 = Math.Min(a0.Length, n) - 1; i41_0_0 >= 1; i41_0_0 -= 1)
    {
      r = r * 13 + (int)a1[i41_0_0];
      for (int i41_3_1 = 2; i41_3_1 < a0.Length; i41_3_1 += 3)
      {
        r = r * 31 + (int)a1[a1.Length - 2 - i41_3_1];
        r = r * 5 + (int)a0[(i41_0_0 + 1) & 15];
        r ^= (int)a1[a1.Length - 2 - i41_3_1] * 7 + (int)a1[i41_0_0];
      }
    }
    int i41_10_0 = -1;
    while (++i41_10_0 < Math.Min(a0.Length, m))
    {
      r = r * 13 + (int)a2[i41_10_0];
      for (int i41_14_1 = 0; i41_14_1 < Math.Min(n, 16); i41_14_1 += 1)
      {
        a2[a2.Length - 1 - i41_14_1] = unchecked((uint)(r));
        a2[a2.Length - 1 - i41_14_1] = unchecked((uint)(r));
      }
    }
    return r;
  }
  static void R41(int r) { seed = (uint)(41 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M41(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("41 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M42(byte[] a0, long[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i42_0_0 = 1; i42_0_0 < Math.Min(n, 16); i42_0_0 += 2)
    {
      r ^= (int)a1[i42_0_0] + (int)a0[(a0.Length - 1 - i42_0_0) & 15] * 7;
    }
    int ui42_4_0 = a2.Length;
    for (int i42_4_0 = 2; i42_4_0 < ui42_4_0; i42_4_0 += 1)
    {
      r = r * 13 + (int)a1[i42_4_0];
      for (int i42_8_1 = 0; i42_8_1 < Math.Min(m, 16); i42_8_1 += 3)
      {
        r = r * 31 + (int)a1[i42_8_1];
        r += n;
        int ui42_12_2 = Math.Min(m, 15);
        for (int i42_12_2 = 2; i42_12_2 < ui42_12_2; i42_12_2 += 2)
        {
          if ((int)a1[a1.Length - 1 - i42_12_2] != (int)a1[a1.Length - 1 - i42_8_1]) r += 5;
          r += n;
        }
      }
    }
    r ^= a1.Length * 5;
    return r;
  }
  static void R42(int r) { seed = (uint)(42 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M42(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("42 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M43(int[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int ui43_0_0 = c.A.Length;
    for (int i43_0_0 = 1; i43_0_0 < ui43_0_0; i43_0_0 += 1)
    {
      r = r * 13 + (int)a1[i43_0_0];
      for (int i43_4_1 = 0; i43_4_1 < Math.Min(a0.Length, m); i43_4_1 += 2)
      {
        r = r * 17 + (int)a1[a1.Length - 3];
        if ((int)a1[a1.Length - 1 - i43_0_0] != r) break;
      }
    }
    int i43_10_0 = -1;
    while (++i43_10_0 < Math.Min(a1.Length, m))
    {
      r = r * 13 + (int)c.A[i43_10_0];
      for (int i43_14_1 = Math.Min(n, 15) - 1; i43_14_1 >= 0; i43_14_1 -= 1)
      {
        r = r * 13 + (int)c.A[i43_14_1];
        for (int i43_17_2 = 0; i43_17_2 < Math.Min(n, 16); i43_17_2 += 2)
        {
          r += n;
          r = r * 31 + (int)c.A[c.A.Length - 1 - i43_17_2];
        }
      }
    }
    r ^= c.A.Length * 5;
    return r;
  }
  static void R43(int r) { seed = (uint)(43 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M43(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("43 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M44(long[] a0, byte[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[n & 7];
    for (int i44_1_0 = 0; i44_1_0 < n; i44_1_0 += 3)
    {
      r = r * 13 + (int)a1[i44_1_0];
      r ^= (int)s[s.Length - 1 - i44_1_0] + (int)a0[i44_1_0] * 7;
      a1[i44_1_0] = unchecked((byte)(r + i44_1_0));
      for (int i44_6_1 = 2; i44_6_1 < a1.Length; i44_6_1 += 1)
      {
        a2[a2.Length - 1 - i44_6_1] = unchecked((int)(r));
        r ^= (int)a2[a2.Length - 1 - i44_6_1] * 7 + (int)s[s.Length - 1 - i44_1_0];
        if ((int)a2[a2.Length - 1 - i44_6_1] < i44_1_0) r += 5;
      }
    }
    r += (int)a1[(n & 7 + 1) & 15];
    for (int i44_14_0 = 1; i44_14_0 < (n & 15); i44_14_0 += 1)
    {
      r = r * 31 + (int)a1[i44_14_0];
      r = r * 31 + (int)a1[a1.Length - 3];
      for (int i44_18_1 = Math.Min(n, 15) - 1; i44_18_1 >= 1; i44_18_1 -= 1)
      {
        r = r * 31 + (int)a1[a1.Length - 1 - i44_18_1];
        r = r * 31 + (int)a1[a1.Length - 1 - i44_18_1];
        r = r * 31 + (int)a1[a1.Length - 1 - i44_18_1];
      }
    }
    r += (int)a2[a2.Length - 1];
    for (int i44_26_0 = Math.Min(n, 14) - 1; i44_26_0 >= 1; i44_26_0 -= 1)
    {
      m -= 1;
      for (int i44_29_1 = 1; i44_29_1 < m; i44_29_1 += 1)
      {
        r = r * 13 + (int)a2[i44_29_1];
        r += n;
        r = r * 31 + (int)a2[(i44_26_0 + 2) & 15];
        r += a2.Length - i44_29_1;
        int ui44_35_2 = n;
        for (int i44_35_2 = 0; i44_35_2 < ui44_35_2; i44_35_2 += 1)
        {
          r = r * 31 + (int)a2[a2.Length - 1 - i44_35_2];
          r = r * 31 + (int)a2[a2.Length - 1 - i44_35_2];
          c = c.Next;
        }
      }
    }
    r ^= a2.Length * 5;
    return r;
  }
  static void R44(int r) { seed = (uint)(44 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M44(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("44 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M45(sbyte[] a0, short[] a1, uint[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i45_0_0 = 2; i45_0_0 < n; i45_0_0 += 3)
    {
      r = r * 31 + (int)s[s.Length - 1 - i45_0_0];
      if ((int)a1[a1.Length - 1 - i45_0_0] < i45_0_0) r--;
      r ^= (int)a0[a0.Length - 1 - i45_0_0] + (int)a0[(i45_0_0 + 2) & 15] * 3;
      for (int i45_5_1 = a1.Length - 1; i45_5_1 >= 2; i45_5_1 -= 3)
      {
        r ^= (int)a2[a2.Length - 2 - i45_5_1] * 3 + (int)s[i45_0_0];
      }
    }
    return r;
  }
  static void R45(int r) { seed = (uint)(45 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M45(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("45 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M46(byte[] a0, int[] a1, sbyte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int i46_0_0 = -1;
    while (++i46_0_0 < Math.Min(n, 14))
    {
      r = r * 13 + (int)c.A[i46_0_0];
      for (int i46_4_1 = Math.Min(n, 14) - 1; i46_4_1 >= 2; i46_4_1 -= 1)
      {
        r = r * 17 + (int)c.A[c.A.Length / 2 - i46_4_1 / 4];
        a2[i46_0_0] = unchecked((sbyte)(r + i46_0_0));
      }
    }
    for (int i46_10_0 = 0; i46_10_0 < Math.Min(a2.Length, n); i46_10_0 += 2)
    {
      r = r * 13 + (int)a0[i46_10_0];
      for (int i46_13_1 = 0; i46_13_1 < (n & 15); i46_13_1 += 2)
      {
        r = r * 5 + (int)a0[(a0.Length - 1 - i46_10_0) & 15];
        r = r * 31 + (int)a0[a0.Length - 1 - i46_13_1];
      }
    }
    r += (int)a2[a2.Length - 1 - 0];
    for (int i46_20_0 = 1; i46_20_0 < a1.Length; i46_20_0 += 2)
    {
      r ^= (int)a2[(a2.Length - 1 - i46_20_0) & 15] + (int)a2[i46_20_0] * 7;
      r += c.A.Length - i46_20_0;
      int i46_24_1 = -1;
      while (++i46_24_1 < a1.Length)
      {
        r = r * 31 + (int)a2[i46_24_1 & 3];
        r ^= (int)a1[a1.Length - 1 - i46_20_0 / 2] + (int)a1[i46_20_0] * 7;
        int ui46_29_2 = a1.Length;
        for (int i46_29_2 = 1; i46_29_2 < ui46_29_2; i46_29_2 += 2)
        {
          r = r * 31 + (int)a2[a2.Length - 1 - i46_29_2];
          r ^= (int)a2[a2.Length - 1 - i46_29_2] * 7 + (int)a1[i46_24_1];
          r = r * 31 + (int)a2[a2.Length - 1 - i46_29_2];
        }
      }
    }
    return r;
  }
  static void R46(int r) { seed = (uint)(46 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M46(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("46 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M47(byte[] a0, sbyte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i47_0_0 = 1; i47_0_0 < a1.Length; i47_0_0 += 1)
    {
      r = r * 13 + (int)a0[i47_0_0];
      for (int i47_3_1 = Math.Min(a1.Length, n) - 1; i47_3_1 >= 0; i47_3_1 -= 1)
      {
        r = r * 13 + (int)a1[i47_3_1];
        int ui47_6_2 = 12;
        for (int i47_6_2 = 2; i47_6_2 < ui47_6_2; i47_6_2 += 2)
        {
          a0[a0.Length - 2 - i47_6_2] += unchecked((byte)(r + 1));
          if ((int)a0[a0.Length - 2 - i47_6_2] < r) r += 5;
        }
      }
    }
    r ^= a0.Length * 3;
    for (int i47_15_0 = 0; i47_15_0 < Math.Min(n, 14); i47_15_0 += 1)
    {
      r = r * 13 + (int)a0[i47_15_0];
      r += a0.Length - i47_15_0;
      a1[a1.Length - 1 - i47_15_0] = unchecked((sbyte)(r + i47_15_0));
      for (int i47_20_1 = 0; i47_20_1 < a1.Length; i47_20_1 += 2)
      {
        if ((int)a0[a0.Length - 2 - i47_20_1] > (int)a1[a1.Length - 1 - i47_15_0]) r--;
        c = c.Next;
        if ((int)a0[a0.Length - 2 - i47_20_1] < r) continue;
      }
    }
    r ^= a0.Length * 3;
    return r;
  }
  static void R47(int r) { seed = (uint)(47 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M47(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("47 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M48(sbyte[] a0, byte[] a1, uint[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[0];
    for (int i48_1_0 = m - 1; i48_1_0 >= 1; i48_1_0 -= 1)
    {
      c = c.Next;
      for (int i48_4_1 = 2; i48_4_1 < Math.Min(n, 15); i48_4_1 += 1)
      {
        r = r * 5 + (int)a0[^(i48_1_0 + 1)];
        r = r * 31 + (int)a2[a2.Length - 2 - i48_4_1];
      }
    }
    return r;
  }
  static void R48(int r) { seed = (uint)(48 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M48(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("48 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M49(byte[] a0, long[] a1, long[] a2, uint[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[a2.Length - 1 - (n & 7)];
    int ui49_1_0 = Math.Min(n, 15);
    for (int i49_1_0 = 0; i49_1_0 < ui49_1_0; i49_1_0 += 1)
    {
      r = r * 13 + (int)a2[i49_1_0];
      a3[(int)((uint)i49_1_0 / 2)] = unchecked((uint)(r + i49_1_0));
      a3[a3.Length - 1 - i49_1_0] += unchecked((uint)(i49_1_0 + 1));
      if ((int)a2[i49_1_0] > r) r--;
      for (int i49_8_1 = 1; i49_8_1 < m; i49_8_1 += 2)
      {
        r = r * 31 + (int)a2[a2.Length - 1 - i49_8_1];
        a2[a2.Length - 1 - i49_8_1] += unchecked((long)(r + 1));
      }
    }
    for (int i49_14_0 = Math.Min(a3.Length, n) - 1; i49_14_0 >= 0; i49_14_0 -= 1)
    {
      r += n;
      r ^= (int)a0[a0.Length - 1 - i49_14_0] * 3 + (int)a2[(int)((uint)(n & 7) / 2)];
    }
    return r;
  }
  static void R49(int r) { seed = (uint)(49 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (long)x); var a3 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M49(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("49 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M50(sbyte[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i50_0_0 = 2; i50_0_0 < Math.Min(m, 15); i50_0_0 += 1)
    {
      c = c.Next;
      r = r * 31 + (int)a0[a0.Length - 2 - i50_0_0];
    }
    r += (int)a0[n & 7];
    for (int i50_6_0 = 0; i50_6_0 < Math.Min(a1.Length, m); i50_6_0 += 1)
    {
      r = r * 13 + (int)a1[i50_6_0];
      for (int i50_9_1 = 2; i50_9_1 < Math.Min(a1.Length, n); i50_9_1 += 1)
      {
        r = r * 31 + (int)a0[a0.Length - 1 - i50_9_1];
      }
    }
    for (int i50_14_0 = 0; i50_14_0 < Math.Min(n, 14); i50_14_0 += 1)
    {
      r = r * 13 + (int)a0[i50_14_0];
      int i50_17_1 = -1;
      while (++i50_17_1 < s.Length)
      {
        a0[a0.Length - 1 - i50_17_1] = unchecked((sbyte)(r));
        a0[a0.Length - 1 - i50_17_1] = unchecked((sbyte)(r));
        if ((int)a0[a0.Length - 1 - i50_17_1] == i50_14_0) r--;
      }
    }
    r ^= a0.Length * 5;
    return r;
  }
  static void R50(int r) { seed = (uint)(50 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M50(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("50 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M51(long[] a0, byte[] a1, ushort[] a2, short[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a3[(0 + 5) & 15];
    for (int i51_1_0 = 0; i51_1_0 < Math.Min(a0.Length, m); i51_1_0 += 2)
    {
      c = c.Next;
      r ^= (int)a3[a3.Length - 1 - i51_1_0] + (int)a1[i51_1_0 & 3] * 7;
    }
    return r;
  }
  static void R51(int r) { seed = (uint)(51 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (ushort)x); var a3 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M51(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("51 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M52(int[] a0, byte[] a1, short[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)s[(int)((uint)n & 7 / 2)];
    for (int i52_1_0 = Math.Min(m, 15) - 1; i52_1_0 >= 0; i52_1_0 -= 3)
    {
      r = r * 13 + (int)s[i52_1_0];
      for (int i52_4_1 = a2.Length - 1; i52_4_1 >= 0; i52_4_1 -= 2)
      {
        if ((int)s[s.Length - 1 - i52_4_1] > i52_1_0) continue;
        if ((int)s[s.Length - 1 - i52_4_1] == i52_1_0) r += 5;
        r = r * 31 + (int)s[s.Length - 1 - i52_4_1];
      }
    }
    int i52_11_0 = -1;
    while (++i52_11_0 < Math.Min(n, 16))
    {
      r ^= (int)a2[a2.Length - 2 - i52_11_0] * 3 + (int)a1[(n & 7)];
    }
    r += (int)s[0];
    int ui52_17_0 = Math.Min(a0.Length, m);
    for (int i52_17_0 = 0; i52_17_0 < ui52_17_0; i52_17_0 += 1)
    {
      r = r * 13 + (int)s[i52_17_0];
      c = c.Next;
      r = r * 31 + (int)s[i52_17_0];
      for (int i52_23_1 = 0; i52_23_1 < Math.Min(a0.Length, n); i52_23_1 += 1)
      {
        r ^= (int)s[s.Length - 1 - i52_23_1] * 3 + (int)s[i52_17_0];
      }
    }
    return r;
  }
  static void R52(int r) { seed = (uint)(52 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M52(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("52 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M53(long[] a0, short[] a1, uint[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 1 - (n & 7)];
    for (int i53_1_0 = 0; i53_1_0 < Math.Min(n, 14); i53_1_0 += 3)
    {
      r = r * 13 + (int)a0[i53_1_0];
      for (int i53_4_1 = 0; i53_4_1 < s.Length; i53_4_1 += 2)
      {
        if ((int)a0[a0.Length - 1 - i53_4_1] < r) r += 5;
      }
    }
    return r;
  }
  static void R53(int r) { seed = (uint)(53 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M53(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("53 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M54(uint[] a0, sbyte[] a1, int[] a2, int[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    int i54_0_0 = -1;
    while (++i54_0_0 < a0.Length)
    {
      c = c.Next;
      r = r * 31 + (int)a1[a1.Length - 1 - i54_0_0];
    }
    for (int i54_6_0 = 0; i54_6_0 < m; i54_6_0 += 2)
    {
      a3[a3.Length - 1 - i54_6_0] = unchecked((int)(r));
      r = r * 31 + (int)a3[a3.Length - 1 - i54_6_0];
    }
    r ^= a3.Length * 5;
    return r;
  }
  static void R54(int r) { seed = (uint)(54 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (int)x); var a3 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M54(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("54 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M55(long[] a0, long[] a1, byte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int ui55_0_0 = a1.Length;
    for (int i55_0_0 = 0; i55_0_0 < ui55_0_0; i55_0_0 += 1)
    {
      r = r * 13 + (int)a0[i55_0_0];
      if ((int)a0[i55_0_0 & 7] > r) break;
      r = r * 31 + (int)a0[i55_0_0];
      int ui55_6_1 = a1.Length;
      for (int i55_6_1 = 0; i55_6_1 < ui55_6_1; i55_6_1 += 1)
      {
        a0[a0.Length - 1 - i55_6_1] += unchecked((long)(r + 1));
      }
    }
    for (int i55_12_0 = 1; i55_12_0 < a1.Length; i55_12_0 += 1)
    {
      r = r * 13 + (int)a2[i55_12_0];
      for (int i55_15_1 = 0; i55_15_1 < a1.Length; i55_15_1 += 1)
      {
        r = r * 31 + (int)a2[a2.Length - 1 - i55_15_1];
      }
    }
    return r;
  }
  static void R55(int r) { seed = (uint)(55 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M55(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("55 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M56(byte[] a0, short[] a1, long[] a2, ushort[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i56_0_0 = a2.Length - 1; i56_0_0 >= 2; i56_0_0 -= 1)
    {
      r = r * 31 + (int)a0[a0.Length - 2 - i56_0_0];
      r ^= (int)a0[a0.Length - 2 - i56_0_0] * 3 + (int)a0[(n & 7)];
      a0[a0.Length - 2 - i56_0_0] += unchecked((byte)(r + 1));
    }
    r ^= a0.Length * 5;
    r += (int)a2[^(0 + 1)];
    for (int i56_8_0 = 1; i56_8_0 < Math.Min(a3.Length, n); i56_8_0 += 3)
    {
      r = r * 13 + (int)a0[i56_8_0];
      int ui56_11_1 = a1.Length;
      for (int i56_11_1 = 0; i56_11_1 < ui56_11_1; i56_11_1 += 1)
      {
        r = r * 31 + (int)a2[a2.Length - 1 - i56_11_1];
      }
    }
    return r;
  }
  static void R56(int r) { seed = (uint)(56 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (long)x); var a3 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M56(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("56 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M57(ushort[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 1 - 0];
    int i57_1_0 = -1;
    while (++i57_1_0 < Math.Min(m, 15))
    {
      r = r * 13 + (int)a0[i57_1_0];
      for (int i57_5_1 = 0; i57_5_1 < Math.Min(a1.Length, n); i57_5_1 += 1)
      {
        r = r * 31 + (int)a0[^(i57_5_1 + 1)];
        a1[(i57_1_0 + 5) & 15] = unchecked((long)(r + i57_1_0));
        r = r * 31 + (int)a1[(i57_5_1 + 2) & 15];
        int ui57_10_2 = 12;
        for (int i57_10_2 = 2; i57_10_2 < ui57_10_2; i57_10_2 += 3)
        {
          if ((int)a0[a0.Length - 1 - i57_10_2] != i57_5_1) r += 5;
          r = r * 5 + (int)a0[i57_5_1];
          r = r * 5 + (int)a0[a0.Length - 1 - i57_5_1];
        }
      }
    }
    return r;
  }
  static void R57(int r) { seed = (uint)(57 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M57(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("57 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M58(uint[] a0, short[] a1, sbyte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int ui58_0_0 = a0.Length;
    for (int i58_0_0 = 0; i58_0_0 < ui58_0_0; i58_0_0 += 2)
    {
      r = r * 13 + (int)a1[i58_0_0];
      int ui58_4_1 = a0.Length;
      for (int i58_4_1 = 0; i58_4_1 < ui58_4_1; i58_4_1 += 2)
      {
        r = r * 31 + (int)a1[a1.Length - 2 - i58_4_1];
      }
    }
    for (int i58_10_0 = 0; i58_10_0 < Math.Min(n, 15); i58_10_0 += 1)
    {
      r = r * 13 + (int)a0[i58_10_0];
      int i58_13_1 = -1;
      while (++i58_13_1 < Math.Min(n, 15))
      {
        r = r * 31 + (int)a0[a0.Length - 1 - i58_13_1];
      }
    }
    for (int i58_19_0 = 0; i58_19_0 < a1.Length; i58_19_0 += 1)
    {
      r = r * 31 + (int)s[s.Length - 1 - i58_19_0];
      r = r * 31 + (int)s[s.Length - 1 - i58_19_0];
      r = r * 31 + (int)a1[a1.Length - i58_19_0 - 1];
      for (int i58_24_1 = 0; i58_24_1 < a2.Length; i58_24_1 += 1)
      {
        r = r * 17 + (int)s[s.Length - 1 - i58_24_1];
        a1[a1.Length - i58_19_0 - 1] += unchecked((short)(i58_19_0 + 1));
      }
    }
    return r;
  }
  static void R58(int r) { seed = (uint)(58 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M58(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("58 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M59(long[] a0, uint[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[0];
    for (int i59_1_0 = 1; i59_1_0 < Math.Min(m, 15); i59_1_0 += 2)
    {
      r = r * 13 + (int)a2[i59_1_0];
      a0[a0.Length - 1 - i59_1_0] += unchecked((long)(i59_1_0 + 1));
      r += a2.Length - i59_1_0;
      r = r * 31 + (int)a0[a0.Length - 1 - i59_1_0 / 2];
      for (int i59_7_1 = 2; i59_7_1 < 12; i59_7_1 += 1)
      {
        a2[a2.Length - 1 - i59_7_1] = unchecked((int)(r));
        if ((int)a2[a2.Length - 1 - i59_7_1] != r) continue;
        r = r * 31 + (int)a2[a2.Length - 1 - i59_7_1];
      }
    }
    r ^= a2.Length * 3;
    r += (int)a0[3];
    for (int i59_16_0 = 1; i59_16_0 < n; i59_16_0 += 3)
    {
      r = r * 13 + (int)a1[i59_16_0];
      for (int i59_19_1 = 0; i59_19_1 < a2.Length; i59_19_1 += 3)
      {
        r = r * 31 + (int)a0[a0.Length - 1 - i59_19_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i59_19_1];
      }
    }
    r += (int)a0[a0.Length - 1 - (n & 7)];
    for (int i59_26_0 = 2; i59_26_0 < a2.Length; i59_26_0 += 2)
    {
      r ^= (int)a0[a0.Length - 1 - i59_26_0] * 3 + (int)a1[((n & 7) + 5) & 15];
      r = r * 31 + (int)a0[a0.Length - 1 - i59_26_0];
    }
    return r;
  }
  static void R59(int r) { seed = (uint)(59 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (uint)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M59(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("59 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M60(ushort[] a0, byte[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[0];
    int ui60_1_0 = a2.Length;
    for (int i60_1_0 = 2; i60_1_0 < ui60_1_0; i60_1_0 += 1)
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i60_1_0];
      r = r * 31 + (int)a1[a1.Length - 1 - i60_1_0 / 2];
      r += a0.Length - i60_1_0;
      for (int i60_7_1 = a2.Length - 1; i60_7_1 >= 0; i60_7_1 -= 1)
      {
        r = r * 31 + (int)a1[a1.Length - 1 - i60_7_1];
        r ^= (int)a1[a1.Length - 1 - i60_7_1] * 7 + (int)a2[a2.Length - i60_1_0 - 1];
        r = r * 31 + (int)a1[a1.Length - 1 - i60_7_1];
      }
    }
    return r;
  }
  static void R60(int r) { seed = (uint)(60 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M60(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("60 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M61(long[] a0, sbyte[] a1, byte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[n & 7];
    for (int i61_1_0 = 0; i61_1_0 < (n & 15); i61_1_0 += 2)
    {
      if ((int)a0[a0.Length - 1 - i61_1_0] > i61_1_0) continue;
      r = r * 31 + (int)a0[a0.Length - 1 - i61_1_0];
      for (int i61_5_1 = 2; i61_5_1 < n; i61_5_1 += 1)
      {
        r = r * 31 + (int)a1[a1.Length - 2 - i61_5_1];
      }
    }
    r += (int)a0[a0.Length - 0 - 1];
    for (int i61_11_0 = 0; i61_11_0 < n; i61_11_0 += 3)
    {
      r = r * 13 + (int)a2[i61_11_0];
      for (int i61_14_1 = 2; i61_14_1 < Math.Min(a2.Length, n); i61_14_1 += 1)
      {
        r = r * 13 + (int)a0[i61_14_1];
        for (int i61_17_2 = Math.Min(m, 14) - 1; i61_17_2 >= 0; i61_17_2 -= 1)
        {
          r = r * 17 + (int)a0[a0.Length / 2 - i61_17_2 / 4];
          r += a0.Length - i61_14_1;
          r = r * 31 + (int)a2[a2.Length - 1 - i61_17_2];
        }
      }
    }
    for (int i61_25_0 = 0; i61_25_0 < Math.Min(n, 15); i61_25_0 += 1)
    {
      r = r * 13 + (int)a1[i61_25_0];
      for (int i61_28_1 = 1; i61_28_1 < Math.Min(a0.Length, n); i61_28_1 += 1)
      {
        r = r * 31 + (int)s[s.Length - 2];
        for (int i61_31_2 = 0; i61_31_2 < Math.Min(m, 16); i61_31_2 += 1)
        {
          c = c.Next;
          r = r * 31 + (int)a2[a2.Length - 2 - i61_31_2];
        }
      }
    }
    return r;
  }
  static void R61(int r) { seed = (uint)(61 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M61(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("61 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M62(int[] a0, long[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)c.A[3];
    for (int i62_1_0 = 2; i62_1_0 < 12; i62_1_0 += 1)
    {
      r = r * 13 + (int)a1[i62_1_0];
      for (int i62_4_1 = 0; i62_4_1 < Math.Min(n, 14); i62_4_1 += 1)
      {
        r = r * 13 + (int)c.A[i62_4_1];
        int ui62_7_2 = Math.Min(n, 14);
        for (int i62_7_2 = 0; i62_7_2 < ui62_7_2; i62_7_2 += 1)
        {
          r = r * 31 + (int)c.A[c.A.Length - 2 - i62_7_2];
          r = r * 31 + (int)c.A[c.A.Length - 2 - i62_7_2];
        }
      }
    }
    r += (int)a2[0];
    for (int i62_16_0 = 2; i62_16_0 < m; i62_16_0 += 1)
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i62_16_0];
    }
    r += (int)c.A[(int)((uint)n & 7 / 2)];
    int ui62_21_0 = a1.Length;
    for (int i62_21_0 = 1; i62_21_0 < ui62_21_0; i62_21_0 += 1)
    {
      r = r * 13 + (int)a2[i62_21_0];
      for (int i62_25_1 = 0; i62_25_1 < Math.Min(m, 15); i62_25_1 += 3)
      {
        r = r * 17 + (int)c.A[c.A.Length - 1 - i62_25_1];
        a0[i62_21_0] = unchecked((int)(r + i62_21_0));
        r ^= (int)c.A[i62_21_0] + (int)a2[a2.Length - 1 - i62_21_0 / 2] * 7;
        r = r * 31 + (int)a0[i62_25_1];
      }
    }
    return r;
  }
  static void R62(int r) { seed = (uint)(62 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M62(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("62 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M63(short[] a0, short[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int ui63_0_0 = Math.Min(n, 14);
    for (int i63_0_0 = 0; i63_0_0 < ui63_0_0; i63_0_0 += 1)
    {
      r = r * 13 + (int)c.A[i63_0_0];
      for (int i63_4_1 = c.A.Length - 1; i63_4_1 >= 0; i63_4_1 -= 1)
      {
        a1[a1.Length - 1 - i63_4_1] += unchecked((short)(r + 1));
      }
    }
    r += (int)c.A[n & 7 & 3];
    for (int i63_10_0 = a1.Length - 1; i63_10_0 >= 1; i63_10_0 -= 1)
    {
      r ^= (int)a0[(a0.Length - 1 - i63_10_0) & 15] + (int)a2[a2.Length - 1 - i63_10_0 / 2] * 7;
    }
    r ^= c.A.Length * 5;
    return r;
  }
  static void R63(int r) { seed = (uint)(63 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M63(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("63 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M64(uint[] a0, long[] a1, int[] a2, int[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i64_0_0 = 2; i64_0_0 < Math.Min(a0.Length, m); i64_0_0 += 1)
    {
      r = r * 13 + (int)a3[i64_0_0];
      int i64_3_1 = -1;
      while (++i64_3_1 < Math.Min(a2.Length, m))
      {
        a3[a3.Length - 2 - i64_3_1] = unchecked((int)(r));
      }
    }
    r ^= a3.Length * 3;
    for (int i64_10_0 = 1; i64_10_0 < Math.Min(a3.Length, m); i64_10_0 += 1)
    {
      r = r * 31 + (int)a2[a2.Length / 2 - i64_10_0 / 4];
    }
    r ^= a2.Length * 3;
    return r;
  }
  static void R64(int r) { seed = (uint)(64 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (int)x); var a3 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M64(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("64 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M65(ushort[] a0, int[] a1, sbyte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[3];
    int ui65_1_0 = Math.Min(n, 14);
    for (int i65_1_0 = 1; i65_1_0 < ui65_1_0; i65_1_0 += 1)
    {
      r = r * 31 + (int)a1[i65_1_0];
      n += 1;
      r ^= (int)a2[i65_1_0] + (int)a1[i65_1_0] * 7;
      for (int i65_7_1 = 0; i65_7_1 < Math.Min(m, 16); i65_7_1 += 1)
      {
        r = r * 13 + (int)a2[i65_7_1];
        int ui65_10_2 = a1.Length;
        for (int i65_10_2 = 0; i65_10_2 < ui65_10_2; i65_10_2 += 2)
        {
          r = r * 17 + (int)a2[(a2.Length - 1 - i65_10_2) & 15];
          r ^= (int)a2[a2.Length - 1 - i65_7_1] + (int)a0[i65_7_1] * 3;
          a1[a1.Length - 1 - i65_10_2] += unchecked((int)(i65_10_2 + 1));
          r = r * 31 + (int)a2[i65_7_1];
        }
      }
    }
    return r;
  }
  static void R65(int r) { seed = (uint)(65 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M65(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("65 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M66(int[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length / 2 - (n & 7) / 4];
    int i66_1_0 = -1;
    while (++i66_1_0 < (n & 15))
    {
      r = r * 13 + (int)c.A[i66_1_0];
      for (int i66_5_1 = 1; i66_5_1 < n; i66_5_1 += 1)
      {
        r = r * 13 + (int)a0[i66_5_1];
        int i66_8_2 = -1;
        while (++i66_8_2 < n)
        {
          r ^= (int)a0[a0.Length - 2 - i66_8_2] * 3 + (int)c.A[i66_5_1];
          r = r * 5 + (int)a0[i66_5_1];
          r = r * 31 + (int)a0[a0.Length - 2 - i66_8_2];
        }
      }
    }
    for (int i66_17_0 = Math.Min(c.A.Length, n) - 1; i66_17_0 >= 0; i66_17_0 -= 3)
    {
      r = r * 13 + (int)a0[i66_17_0];
      for (int i66_20_1 = 0; i66_20_1 < m; i66_20_1 += 1)
      {
        r = r * 17 + (int)a0[(a0.Length - 1 - i66_20_1) & 15];
        a1[a1.Length - 1 - i66_20_1 / 2] = unchecked((long)(r + i66_20_1));
      }
    }
    r += (int)a0[n & 7];
    int ui66_27_0 = Math.Min(a1.Length, m);
    for (int i66_27_0 = 2; i66_27_0 < ui66_27_0; i66_27_0 += 2)
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i66_27_0];
      r ^= (int)c.A[(i66_27_0 + 5) & 15] + (int)a0[i66_27_0 & 3] * 3;
      for (int i66_32_1 = n - 1; i66_32_1 >= 0; i66_32_1 -= 3)
      {
        if ((int)a0[a0.Length - 1 - i66_32_1] != (int)c.A[(c.A.Length - 1 - i66_27_0) & 15]) continue;
        a0[a0.Length - 1 - i66_32_1] = unchecked((int)(r));
        r = r * 31 + (int)a0[a0.Length - 1 - i66_32_1];
      }
    }
    return r;
  }
  static void R66(int r) { seed = (uint)(66 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M66(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("66 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M67(int[] a0, long[] a1, byte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[a2.Length - (n & 7) - 1];
    int i67_1_0 = -1;
    while (++i67_1_0 < Math.Min(a0.Length, m))
    {
      r = r * 13 + (int)a2[i67_1_0];
      for (int i67_5_1 = n - 1; i67_5_1 >= 1; i67_5_1 -= 2)
      {
        r = r * 17 + (int)a2[a2.Length - 1 - i67_5_1];
        r = r * 31 + (int)a1[i67_5_1];
        r = r * 31 + (int)a1[i67_1_0];
      }
    }
    r += (int)a1[(a1.Length - 1 - 0) & 15];
    for (int i67_13_0 = 1; i67_13_0 < m; i67_13_0 += 1)
    {
      r = r * 13 + (int)a1[i67_13_0];
      r ^= (int)a1[a1.Length - 1 - i67_13_0] + (int)a0[a0.Length - 2] * 7;
      r = r * 31 + (int)a1[i67_13_0];
      int ui67_18_1 = Math.Min(n, 15);
      for (int i67_18_1 = 0; i67_18_1 < ui67_18_1; i67_18_1 += 1)
      {
        r = r * 13 + (int)a1[i67_18_1];
        int ui67_22_2 = (n & 15);
        for (int i67_22_2 = 2; i67_22_2 < ui67_22_2; i67_22_2 += 3)
        {
          r = r * 31 + (int)a1[a1.Length - 1 - i67_22_2];
          r += n;
        }
      }
    }
    return r;
  }
  static void R67(int r) { seed = (uint)(67 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M67(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("67 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M68(sbyte[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int ui68_0_0 = Math.Min(m, 15);
    for (int i68_0_0 = 0; i68_0_0 < ui68_0_0; i68_0_0 += 1)
    {
      r = r * 13 + (int)a0[i68_0_0];
      for (int i68_4_1 = 1; i68_4_1 < a1.Length; i68_4_1 += 1)
      {
        r = r * 13 + (int)a0[i68_4_1];
        for (int i68_7_2 = 1; i68_7_2 < a1.Length; i68_7_2 += 1)
        {
          r = r * 31 + (int)a0[a0.Length - 1 - i68_7_2];
          a0[a0.Length - 1 - i68_7_2] = unchecked((sbyte)(r));
        }
      }
    }
    r ^= a0.Length * 3;
    r += (int)a1[(a1.Length - 1 - 0) & 15];
    for (int i68_16_0 = 12 - 1; i68_16_0 >= 0; i68_16_0 -= 1)
    {
      r = r * 13 + (int)a1[i68_16_0];
      for (int i68_19_1 = 0; i68_19_1 < Math.Min(m, 14); i68_19_1 += 3)
      {
        r ^= (int)a1[a1.Length - 1 - i68_19_1] * 7 + (int)a1[i68_16_0 & 7];
      }
    }
    r ^= a1.Length * 3;
    return r;
  }
  static void R68(int r) { seed = (uint)(68 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M68(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("68 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M69(uint[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[3];
    int ui69_1_0 = Math.Min(n, 15);
    for (int i69_1_0 = 2; i69_1_0 < ui69_1_0; i69_1_0 += 1)
    {
      r += a0.Length - i69_1_0;
      a1[(i69_1_0 + 1) & 15] = unchecked((int)(r + i69_1_0));
      for (int i69_6_1 = 1; i69_6_1 < Math.Min(m, 15); i69_6_1 += 3)
      {
        r = r * 13 + (int)a0[i69_6_1];
        r = r * 31 + (int)a1[a1.Length - 1 - i69_1_0];
        if ((int)a1[a1.Length - 1 - i69_1_0] < i69_1_0) r--;
        r = r * 31 + (int)a0[a0.Length - 1 - i69_1_0];
        for (int i69_12_2 = 1; i69_12_2 < Math.Min(m, 15); i69_12_2 += 1)
        {
          r = r * 31 + (int)a1[a1.Length - 1 - i69_12_2];
          r ^= (int)a1[a1.Length - 1 - i69_12_2] * 7 + (int)a0[a0.Length - i69_6_1 - 1];
        }
      }
    }
    return r;
  }
  static void R69(int r) { seed = (uint)(69 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M69(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("69 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M70(short[] a0, sbyte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int i70_0_0 = -1;
    while (++i70_0_0 < Math.Min(n, 14))
    {
      r = r * 13 + (int)a1[i70_0_0];
      for (int i70_4_1 = 1; i70_4_1 < Math.Min(n, 16); i70_4_1 += 1)
      {
        r = r * 5 + (int)a0[i70_0_0 & 3];
        r = r * 31 + (int)a1[a1.Length - 1 - i70_4_1];
      }
    }
    return r;
  }
  static void R70(int r) { seed = (uint)(70 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M70(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("70 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M71(long[] a0, uint[] a1, sbyte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i71_0_0 = 1; i71_0_0 < a1.Length; i71_0_0 += 1)
    {
      r = r * 13 + (int)a0[i71_0_0];
      int i71_3_1 = -1;
      while (++i71_3_1 < Math.Min(n, 16))
      {
        if ((int)a2[a2.Length - 1 - i71_3_1] > r) r += 5;
        a2[a2.Length - 1 - i71_3_1] = unchecked((sbyte)(r));
      }
    }
    r += (int)s[s.Length - 1 - (n & 7)];
    for (int i71_11_0 = 1; i71_11_0 < Math.Min(a2.Length, m); i71_11_0 += 1)
    {
      n -= 1;
      int ui71_14_1 = Math.Min(m, 15);
      for (int i71_14_1 = 2; i71_14_1 < ui71_14_1; i71_14_1 += 1)
      {
        r += n;
        r += n;
        r = r * 31 + (int)s[s.Length - 2 - i71_14_1];
      }
    }
    for (int i71_22_0 = 0; i71_22_0 < Math.Min(m, 15); i71_22_0 += 1)
    {
      r = r * 13 + (int)a0[i71_22_0];
      int ui71_25_1 = s.Length;
      for (int i71_25_1 = 2; i71_25_1 < ui71_25_1; i71_25_1 += 1)
      {
        a0[a0.Length - 1 - i71_25_1] += unchecked((long)(r + 1));
        r = r * 31 + (int)a0[a0.Length - 1 - i71_25_1];
      }
    }
    r ^= a0.Length * 5;
    return r;
  }
  static void R71(int r) { seed = (uint)(71 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (uint)x); var a2 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M71(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("71 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M72(int[] a0, sbyte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[3];
    int ui72_1_0 = a1.Length;
    for (int i72_1_0 = 1; i72_1_0 < ui72_1_0; i72_1_0 += 1)
    {
      a0[a0.Length - 1 - i72_1_0] += unchecked((int)(r + 1));
      r = r * 5 + (int)a1[^((n & 7) + 1)];
      if ((int)a0[a0.Length - 1 - i72_1_0] > (int)a0[((n & 7) + 1) & 15]) continue;
    }
    r ^= a0.Length * 3;
    int ui72_9_0 = Math.Min(n, 16);
    for (int i72_9_0 = 0; i72_9_0 < ui72_9_0; i72_9_0 += 1)
    {
      r = r * 13 + (int)a1[i72_9_0];
      int ui72_13_1 = a0.Length;
      for (int i72_13_1 = 0; i72_13_1 < ui72_13_1; i72_13_1 += 1)
      {
        r += a1.Length - i72_13_1;
        for (int i72_17_2 = 0; i72_17_2 < n; i72_17_2 += 3)
        {
          r = r * 31 + (int)a1[a1.Length - 1 - i72_17_2];
          r ^= (int)a1[a1.Length - 1 - i72_17_2] * 7 + (int)a1[a1.Length - 1 - i72_13_1];
          r = r * 5 + (int)a0[i72_13_1];
        }
      }
    }
    r += (int)a0[(a0.Length - 1 - (n & 7)) & 15];
    int ui72_26_0 = (n & 15);
    for (int i72_26_0 = 1; i72_26_0 < ui72_26_0; i72_26_0 += 1)
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i72_26_0];
    }
    return r;
  }
  static void R72(int r) { seed = (uint)(72 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M72(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("72 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M73(int[] a0, uint[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int i73_0_0 = -1;
    while (++i73_0_0 < (n & 15))
    {
      r = r * 13 + (int)a0[i73_0_0];
      int i73_4_1 = -1;
      while (++i73_4_1 < a0.Length)
      {
        r = r * 13 + (int)a1[i73_4_1];
        for (int i73_8_2 = 1; i73_8_2 < Math.Min(a1.Length, n); i73_8_2 += 1)
        {
          r = r * 17 + (int)a2[a2.Length - 1 - i73_8_2];
          a0[a0.Length - 1 - i73_4_1] = unchecked((int)(r + i73_4_1));
          if ((int)a2[a2.Length - 2] < i73_4_1) break;
          r = r * 31 + (int)a2[a2.Length - 3];
        }
      }
    }
    return r;
  }
  static void R73(int r) { seed = (uint)(73 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (uint)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M73(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("73 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M74(int[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 3];
    int ui74_1_0 = n;
    for (int i74_1_0 = 1; i74_1_0 < ui74_1_0; i74_1_0 += 3)
    {
      n -= 1;
      r = r * 31 + (int)a0[i74_1_0];
      for (int i74_6_1 = 0; i74_6_1 < a1.Length; i74_6_1 += 3)
      {
        r = r * 31 + (int)a0[a0.Length - 1 - i74_6_1];
      }
    }
    r ^= a0.Length * 5;
    return r;
  }
  static void R74(int r) { seed = (uint)(74 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M74(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("74 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M75(long[] a0, uint[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[(int)((uint)n & 7 / 2)];
    for (int i75_1_0 = 0; i75_1_0 < Math.Min(a1.Length, n); i75_1_0 += 1)
    {
      r += a0.Length - i75_1_0;
      r = r * 31 + (int)a0[a0.Length - 1 - i75_1_0];
      r = r * 31 + (int)a0[i75_1_0];
      for (int i75_6_1 = 0; i75_6_1 < Math.Min(a1.Length, n); i75_6_1 += 2)
      {
        c = c.Next;
        r = r * 31 + (int)a0[a0.Length - 1 - i75_6_1];
      }
    }
    r ^= a0.Length * 3;
    for (int i75_13_0 = 1; i75_13_0 < Math.Min(m, 16); i75_13_0 += 1)
    {
      r = r * 13 + (int)a0[i75_13_0];
      for (int i75_16_1 = a1.Length - 1; i75_16_1 >= 0; i75_16_1 -= 1)
      {
        r = r * 31 + (int)a0[a0.Length - 1 - i75_16_1];
      }
    }
    int i75_21_0 = -1;
    while (++i75_21_0 < m)
    {
      r = r * 13 + (int)a0[i75_21_0];
      a0[^(i75_21_0 + 1)] = unchecked((long)(r + i75_21_0));
      for (int i75_26_1 = 0; i75_26_1 < a1.Length; i75_26_1 += 2)
      {
        r = r * 17 + (int)a0[(a0.Length - 1 - i75_26_1) & 15];
        r = r * 31 + (int)a1[(int)((uint)i75_21_0 / 2)];
        r ^= (int)a1[a1.Length - 1 - i75_26_1] + (int)a1[(a1.Length - 1 - i75_26_1) & 15] * 7;
      }
    }
    return r;
  }
  static void R75(int r) { seed = (uint)(75 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M75(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("75 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M76(byte[] a0, uint[] a1, long[] a2, byte[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i76_0_0 = 0; i76_0_0 < a0.Length; i76_0_0 += 1)
    {
      r += n;
      r = r * 31 + (int)a1[a1.Length - 1 - i76_0_0];
    }
    for (int i76_5_0 = 0; i76_5_0 < Math.Min(n, 15); i76_5_0 += 2)
    {
      a1[a1.Length - 1 - i76_5_0] = unchecked((uint)(r + i76_5_0));
      int i76_8_1 = -1;
      while (++i76_8_1 < a0.Length)
      {
        c = c.Next;
        if ((int)a1[a1.Length - 1 - i76_8_1] != r) r += 5;
        if ((int)a1[a1.Length - 1 - i76_8_1] == r) r += 5;
      }
    }
    return r;
  }
  static void R76(int r) { seed = (uint)(76 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (uint)x); var a2 = Mk(r, x => (long)x); var a3 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M76(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("76 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M77(long[] a0, long[] a1, int[] a2, long[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i77_0_0 = 2; i77_0_0 < Math.Min(a3.Length, m); i77_0_0 += 1)
    {
      r = r * 31 + (int)a0[a0.Length - 2];
      r ^= (int)a1[a1.Length - 1 - i77_0_0] + (int)a1[i77_0_0] * 7;
      for (int i77_4_1 = 0; i77_4_1 < a0.Length; i77_4_1 += 3)
      {
        r = r * 17 + (int)a2[a2.Length - i77_4_1 - 1];
        if ((int)s[i77_4_1 & 7] == i77_4_1) continue;
        r = r * 31 + (int)a3[a3.Length - 2];
      }
    }
    int i77_11_0 = -1;
    while (++i77_11_0 < Math.Min(a1.Length, n))
    {
      r = r * 31 + (int)a0[a0.Length - 2 - i77_11_0];
      r = r * 5 + (int)a2[a2.Length - 1 - (n & 7)];
    }
    int i77_17_0 = -1;
    while (++i77_17_0 < a1.Length)
    {
      r = r * 31 + (int)a3[a3.Length - 2 - i77_17_0];
      r = r * 31 + (int)a3[a3.Length - 2 - i77_17_0];
    }
    return r;
  }
  static void R77(int r) { seed = (uint)(77 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (int)x); var a3 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M77(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("77 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M78(int[] a0, sbyte[] a1, byte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[3];
    int i78_1_0 = -1;
    while (++i78_1_0 < Math.Min(n, 15))
    {
      r = r * 13 + (int)a1[i78_1_0];
      r ^= (int)a1[a1.Length - 1 - i78_1_0 / 2] + (int)a2[i78_1_0] * 3;
      for (int i78_6_1 = 2; i78_6_1 < Math.Min(a1.Length, m); i78_6_1 += 2)
      {
        r = r * 5 + (int)a1[i78_1_0];
        a2[a2.Length - 1 - i78_6_1] = unchecked((byte)(r));
        r ^= (int)a2[a2.Length - 1 - i78_6_1] * 7 + (int)a2[a2.Length - 1 - i78_1_0];
      }
    }
    r += (int)a1[n & 7];
    int i78_14_0 = -1;
    while (++i78_14_0 < Math.Min(a2.Length, n))
    {
      r = r * 13 + (int)a1[i78_14_0];
      r += a1.Length - i78_14_0;
      r = r * 31 + (int)a1[^(i78_14_0 + 1)];
      r = r * 31 + (int)a1[a1.Length - 1 - i78_14_0];
      int i78_21_1 = -1;
      while (++i78_21_1 < a2.Length)
      {
        r = r * 31 + (int)a1[a1.Length - 1 - i78_21_1];
        r = r * 31 + (int)a1[a1.Length - 1 - i78_21_1];
      }
    }
    return r;
  }
  static void R78(int r) { seed = (uint)(78 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M78(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("78 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M79(int[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 1 - (n & 7)];
    int i79_1_0 = -1;
    while (++i79_1_0 < Math.Min(m, 15))
    {
      r = r * 13 + (int)a0[i79_1_0];
      a0[a0.Length - 1 - i79_1_0] = unchecked((int)(r + i79_1_0));
      r ^= (int)a0[(int)((uint)i79_1_0 / 2)] + (int)a1[a1.Length - 1 - i79_1_0] * 3;
      r += a0.Length - i79_1_0;
      int ui79_8_1 = Math.Min(m, 14);
      for (int i79_8_1 = 0; i79_8_1 < ui79_8_1; i79_8_1 += 1)
      {
        r ^= (int)a0[a0.Length - 1 - i79_8_1] * 7 + (int)a0[(int)((uint)i79_1_0 / 2)];
      }
    }
    int i79_14_0 = -1;
    while (++i79_14_0 < Math.Min(n, 15))
    {
      r = r * 13 + (int)a0[i79_14_0];
      for (int i79_18_1 = 2; i79_18_1 < a1.Length; i79_18_1 += 3)
      {
        r = r * 13 + (int)a0[i79_18_1];
        r += n;
        int ui79_22_2 = 12;
        for (int i79_22_2 = 0; i79_22_2 < ui79_22_2; i79_22_2 += 3)
        {
          if ((int)a0[a0.Length - 1 - i79_22_2] == i79_18_1) continue;
          if ((int)a0[a0.Length - 1 - i79_22_2] > r) r--;
          a0[a0.Length - 1 - i79_22_2] = unchecked((int)(r));
        }
      }
    }
    r ^= a0.Length * 3;
    for (int i79_32_0 = 1; i79_32_0 < Math.Min(a1.Length, m); i79_32_0 += 2)
    {
      r = r * 13 + (int)a0[i79_32_0];
      int i79_35_1 = -1;
      while (++i79_35_1 < Math.Min(m, 15))
      {
        r = r * 17 + (int)a0[a0.Length - 1 - i79_35_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i79_35_1];
      }
    }
    return r;
  }
  static void R79(int r) { seed = (uint)(79 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M79(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("79 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M80(uint[] a0, int[] a1, uint[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[(n & 7 + 2) & 15];
    int ui80_1_0 = a1.Length;
    for (int i80_1_0 = 1; i80_1_0 < ui80_1_0; i80_1_0 += 1)
    {
      r = r * 31 + (int)a2[a2.Length - 1 - i80_1_0];
    }
    r ^= a2.Length * 3;
    return r;
  }
  static void R80(int r) { seed = (uint)(80 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M80(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("80 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M81(sbyte[] a0, int[] a1, long[] a2, int[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a3[0];
    for (int i81_1_0 = 0; i81_1_0 < Math.Min(m, 15); i81_1_0 += 1)
    {
      r = r * 13 + (int)a3[i81_1_0];
      for (int i81_4_1 = Math.Min(n, 15) - 1; i81_4_1 >= 2; i81_4_1 -= 2)
      {
        a3[a3.Length - 2 - i81_4_1] += unchecked((int)(r + 1));
        r ^= (int)a3[a3.Length - 2 - i81_4_1] * 3 + (int)a2[(i81_1_0 + 5) & 15];
      }
    }
    r += (int)a0[(a0.Length - 1 - 0) & 15];
    for (int i81_11_0 = 2; i81_11_0 < 12; i81_11_0 += 2)
    {
      r = r * 13 + (int)a1[i81_11_0];
      int ui81_14_1 = Math.Min(n, 14);
      for (int i81_14_1 = 0; i81_14_1 < ui81_14_1; i81_14_1 += 2)
      {
        if ((int)a0[a0.Length - 1 - i81_14_1] < i81_11_0) r += 5;
        r ^= (int)a0[a0.Length - 1 - i81_14_1] * 7 + (int)a2[a2.Length - 1 - i81_11_0];
      }
    }
    int ui81_21_0 = Math.Min(n, 15);
    for (int i81_21_0 = 2; i81_21_0 < ui81_21_0; i81_21_0 += 1)
    {
      a1[a1.Length - 1 - i81_21_0] += unchecked((int)(i81_21_0 + 1));
      r = r * 31 + (int)a1[a1.Length - 1 - i81_21_0];
      r = r * 31 + (int)a2[^(i81_21_0 + 1)];
      for (int i81_27_1 = 2; i81_27_1 < a1.Length; i81_27_1 += 1)
      {
        r = r * 17 + (int)a3[a3.Length - 1 - i81_27_1];
        r = r * 31 + (int)a3[a3.Length - 1 - i81_21_0];
        if ((int)a3[a3.Length - 1 - i81_27_1] != (int)a2[(i81_27_1 + 2) & 15]) r--;
        r ^= (int)a3[a3.Length - 1 - i81_27_1] + (int)a1[a1.Length - 1 - i81_27_1] * 3;
      }
    }
    return r;
  }
  static void R81(int r) { seed = (uint)(81 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (long)x); var a3 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M81(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("81 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M82(long[] a0, long[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i82_0_0 = 1; i82_0_0 < Math.Min(a0.Length, n); i82_0_0 += 2)
    {
      r = r * 31 + (int)a2[a2.Length - 1 - i82_0_0];
      r ^= (int)a2[a2.Length - 1 - i82_0_0] * 7 + (int)a2[3];
      r ^= (int)a2[a2.Length - 1 - i82_0_0] * 3 + (int)c.A[c.A.Length - 3 - 1];
    }
    r ^= a2.Length * 5;
    int ui82_7_0 = 12;
    for (int i82_7_0 = 1; i82_7_0 < ui82_7_0; i82_7_0 += 1)
    {
      if ((int)a2[a2.Length - 1 - i82_7_0] == (int)a1[3]) continue;
    }
    r += (int)c.A[0];
    for (int i82_13_0 = 1; i82_13_0 < Math.Min(a1.Length, n); i82_13_0 += 2)
    {
      r = r * 31 + (int)c.A[c.A.Length - 1 - i82_13_0];
    }
    return r;
  }
  static void R82(int r) { seed = (uint)(82 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M82(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("82 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M83(byte[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 1 - 0 / 2];
    for (int i83_1_0 = Math.Min(m, 15) - 1; i83_1_0 >= 2; i83_1_0 -= 2)
    {
      r = r * 13 + (int)a0[i83_1_0];
      r ^= (int)a1[a1.Length - 1 - i83_1_0] + (int)a0[i83_1_0] * 7;
      if ((int)a1[a1.Length - 1 - i83_1_0] < i83_1_0) r ^= i83_1_0;
      int ui83_6_1 = Math.Min(n, 14);
      for (int i83_6_1 = 0; i83_6_1 < ui83_6_1; i83_6_1 += 2)
      {
        a0[a0.Length - 1 - i83_6_1] = unchecked((byte)(r));
        c = c.Next;
      }
    }
    r += (int)a1[a1.Length - 1 - (n & 7)];
    int ui83_14_0 = a0.Length;
    for (int i83_14_0 = 1; i83_14_0 < ui83_14_0; i83_14_0 += 2)
    {
      r = r * 13 + (int)a1[i83_14_0];
      for (int i83_18_1 = 1; i83_18_1 < Math.Min(m, 15); i83_18_1 += 1)
      {
        r = r * 13 + (int)a1[i83_18_1];
        r = r * 31 + (int)a1[(int)((uint)i83_14_0 / 2)];
        r = r * 31 + (int)a1[a1.Length - 1 - i83_14_0];
        r = r * 31 + (int)a1[a1.Length - 1 - i83_14_0];
        for (int i83_24_2 = 1; i83_24_2 < a0.Length; i83_24_2 += 1)
        {
          r = r * 17 + (int)a1[a1.Length - 1 - i83_24_2 / 2];
          r = r * 31 + (int)a1[a1.Length - 1 - i83_24_2];
          a1[a1.Length - 1 - i83_18_1] = unchecked((int)(r + i83_18_1));
          a0[a0.Length - 1 - i83_18_1] = unchecked((byte)(r + i83_18_1));
        }
      }
    }
    r += (int)a1[n & 7];
    for (int i83_34_0 = 2; i83_34_0 < Math.Min(n, 14); i83_34_0 += 2)
    {
      r = r * 31 + (int)a1[(i83_34_0 + 2) & 15];
      a0[a0.Length - 1 - i83_34_0] = unchecked((byte)(r + i83_34_0));
      int ui83_38_1 = Math.Min(n, 15);
      for (int i83_38_1 = 1; i83_38_1 < ui83_38_1; i83_38_1 += 3)
      {
        a1[a1.Length - 1 - i83_38_1] = unchecked((int)(r));
      }
    }
    return r;
  }
  static void R83(int r) { seed = (uint)(83 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M83(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("83 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M84(ushort[] a0, short[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i84_0_0 = 0; i84_0_0 < Math.Min(m, 15); i84_0_0 += 1)
    {
      r = r * 13 + (int)a0[i84_0_0];
      for (int i84_3_1 = Math.Min(a1.Length, m) - 1; i84_3_1 >= 1; i84_3_1 -= 1)
      {
        r ^= (int)a0[a0.Length - 1 - i84_3_1] * 3 + (int)a1[a1.Length - 1 - i84_0_0];
      }
    }
    return r;
  }
  static void R84(int r) { seed = (uint)(84 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M84(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("84 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M85(byte[] a0, long[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int i85_0_0 = -1;
    while (++i85_0_0 < a0.Length)
    {
      r = r * 13 + (int)a1[i85_0_0];
      int ui85_4_1 = Math.Min(m, 15);
      for (int i85_4_1 = 1; i85_4_1 < ui85_4_1; i85_4_1 += 1)
      {
        r = r * 17 + (int)a2[a2.Length - 1];
        r ^= (int)a2[(i85_0_0 + 2) & 15] + (int)a2[a2.Length - 1 - i85_0_0] * 7;
        r = r * 31 + (int)a2[i85_0_0];
      }
    }
    for (int i85_12_0 = Math.Min(n, 15) - 1; i85_12_0 >= 1; i85_12_0 -= 1)
    {
      r = r * 13 + (int)a0[i85_12_0];
      for (int i85_15_1 = 0; i85_15_1 < 12; i85_15_1 += 2)
      {
        r += n;
        r = r * 31 + (int)a0[a0.Length - 1 - i85_15_1];
      }
    }
    for (int i85_21_0 = 0; i85_21_0 < n; i85_21_0 += 1)
    {
      r = r * 13 + (int)a2[i85_21_0];
      for (int i85_24_1 = 1; i85_24_1 < Math.Min(m, 15); i85_24_1 += 1)
      {
        r = r * 13 + (int)a2[i85_24_1];
        int i85_27_2 = -1;
        while (++i85_27_2 < a1.Length)
        {
          a2[a2.Length - 2 - i85_27_2] += unchecked((int)(r + 1));
          r = r * 31 + (int)a2[a2.Length - 2 - i85_27_2];
        }
      }
    }
    r ^= a2.Length * 3;
    return r;
  }
  static void R85(int r) { seed = (uint)(85 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M85(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("85 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M86(byte[] a0, long[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[^((n & 7) + 1)];
    for (int i86_1_0 = 0; i86_1_0 < a0.Length; i86_1_0 += 1)
    {
      r = r * 31 + (int)a1[(a1.Length - 1 - i86_1_0) & 15];
      a2[(a2.Length - 1 - i86_1_0) & 15] += unchecked((long)(i86_1_0 + 1));
    }
    for (int i86_6_0 = 0; i86_6_0 < a2.Length; i86_6_0 += 1)
    {
      r = r * 5 + (int)a2[a2.Length - 1];
      r = r * 31 + (int)a1[a1.Length - 1 - i86_6_0];
    }
    r += (int)a2[a2.Length - 1 - 0 / 2];
    int i86_12_0 = -1;
    while (++i86_12_0 < m)
    {
      r = r * 31 + (int)a0[(i86_12_0 + 1) & 15];
      if ((int)a2[i86_12_0] != (int)a0[(i86_12_0 + 2) & 15]) r ^= i86_12_0;
      r ^= (int)a2[i86_12_0] + (int)a2[(i86_12_0 + 2) & 15] * 7;
      for (int i86_18_1 = a0.Length - 1; i86_18_1 >= 0; i86_18_1 -= 1)
      {
        r = r * 13 + (int)a2[i86_18_1];
        r ^= (int)a2[i86_18_1] + (int)a2[a2.Length - 1 - i86_18_1] * 7;
        if ((int)a1[a1.Length - 1 - i86_12_0] < i86_12_0) r += 5;
        r += n;
        for (int i86_24_2 = 0; i86_24_2 < Math.Min(m, 16); i86_24_2 += 1)
        {
          r = r * 17 + (int)a2[(a2.Length - 1 - i86_24_2) & 15];
          r = r * 31 + (int)a1[(i86_24_2 + 2) & 15];
        }
      }
    }
    r ^= a2.Length * 3;
    return r;
  }
  static void R86(int r) { seed = (uint)(86 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M86(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("86 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M87(sbyte[] a0, short[] a1, byte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i87_0_0 = 2; i87_0_0 < Math.Min(m, 16); i87_0_0 += 3)
    {
      r = r * 13 + (int)s[i87_0_0];
      r = r * 31 + (int)s[s.Length - 1 - i87_0_0];
      if ((int)a2[a2.Length - 1 - i87_0_0] > (int)s[i87_0_0]) continue;
      for (int i87_5_1 = Math.Min(n, 14) - 1; i87_5_1 >= 2; i87_5_1 -= 1)
      {
        r = r * 31 + (int)a2[^(i87_0_0 + 1)];
        r = r * 31 + (int)s[i87_0_0];
        int i87_9_2 = -1;
        while (++i87_9_2 < Math.Min(a2.Length, m))
        {
          r ^= (int)s[s.Length - 1 - i87_9_2] * 3 + (int)a1[i87_5_1];
          r ^= (int)s[s.Length - 1 - i87_9_2] * 7 + (int)s[i87_5_1];
          if ((int)s[s.Length - 1 - i87_9_2] != (int)s[s.Length - 1 - i87_5_1 / 2]) r--;
        }
      }
    }
    int i87_18_0 = -1;
    while (++i87_18_0 < a0.Length)
    {
      r = r * 13 + (int)a1[i87_18_0];
      a0[(a0.Length - 1 - i87_18_0) & 15] = unchecked((sbyte)(r + i87_18_0));
      r = r * 31 + (int)a0[i87_18_0];
      r = r * 31 + (int)a1[a1.Length - 1 - i87_18_0];
      for (int i87_25_1 = 2; i87_25_1 < a2.Length; i87_25_1 += 1)
      {
        r = r * 31 + (int)a1[a1.Length - 2 - i87_25_1];
        r = r * 5 + (int)a2[i87_18_0];
        r = r * 31 + (int)a1[a1.Length - 2 - i87_25_1];
      }
    }
    return r;
  }
  static void R87(int r) { seed = (uint)(87 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M87(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("87 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M88(byte[] a0, uint[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[0];
    for (int i88_1_0 = 2; i88_1_0 < a1.Length; i88_1_0 += 1)
    {
      a1[(int)((uint)i88_1_0 / 2)] += unchecked((uint)(i88_1_0 + 1));
      int i88_4_1 = -1;
      while (++i88_4_1 < Math.Min(a1.Length, n))
      {
        if ((int)a0[a0.Length - 1 - i88_4_1] < r) r += 5;
        r = r * 5 + (int)a0[a0.Length - 2];
      }
    }
    r ^= a0.Length * 3;
    int i88_12_0 = -1;
    while (++i88_12_0 < Math.Min(a1.Length, n))
    {
      r = r * 13 + (int)a0[i88_12_0];
      for (int i88_16_1 = 2; i88_16_1 < m; i88_16_1 += 1)
      {
        r = r * 31 + (int)a0[a0.Length - 2 - i88_16_1];
      }
    }
    return r;
  }
  static void R88(int r) { seed = (uint)(88 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M88(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("88 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M89(long[] a0, ushort[] a1, uint[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[n & 7];
    for (int i89_1_0 = Math.Min(m, 14) - 1; i89_1_0 >= 2; i89_1_0 -= 1)
    {
      r = r * 13 + (int)a0[i89_1_0];
      r = r * 31 + (int)a0[a0.Length - 1 - i89_1_0];
      r += a2.Length - i89_1_0;
      r ^= (int)a0[i89_1_0] + (int)a1[(i89_1_0 + 5) & 15] * 3;
      for (int i89_7_1 = 2; i89_7_1 < Math.Min(a2.Length, n); i89_7_1 += 2)
      {
        r = r * 17 + (int)a0[a0.Length - 1 - i89_7_1 / 2];
        r ^= (int)a2[i89_7_1] + (int)a0[(i89_7_1 + 5) & 15] * 7;
      }
    }
    r ^= a0.Length * 3;
    return r;
  }
  static void R89(int r) { seed = (uint)(89 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M89(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("89 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M90(long[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i90_0_0 = 0; i90_0_0 < s.Length; i90_0_0 += 3)
    {
      r = r * 13 + (int)s[i90_0_0];
      r = r * 31 + (int)a0[a0.Length - 1 - i90_0_0];
      a0[a0.Length - i90_0_0 - 1] += unchecked((long)(i90_0_0 + 1));
      r += a0.Length - i90_0_0;
      for (int i90_6_1 = a1.Length - 1; i90_6_1 >= 1; i90_6_1 -= 1)
      {
        r = r * 17 + (int)a0[a0.Length - 1];
        r = r * 31 + (int)s[s.Length - 1 - i90_0_0];
        a0[(i90_0_0 + 5) & 15] = unchecked((long)(r + i90_0_0));
        r = r * 31 + (int)a0[a0.Length - 1 - i90_6_1];
      }
    }
    for (int i90_14_0 = 1; i90_14_0 < Math.Min(m, 14); i90_14_0 += 1)
    {
      r = r * 13 + (int)a0[i90_14_0];
      int ui90_17_1 = Math.Min(m, 16);
      for (int i90_17_1 = 0; i90_17_1 < ui90_17_1; i90_17_1 += 1)
      {
        if ((int)a0[a0.Length - 1 - i90_17_1] == r) r--;
        a0[a0.Length - 1 - i90_17_1] = unchecked((long)(r));
      }
    }
    return r;
  }
  static void R90(int r) { seed = (uint)(90 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M90(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("90 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M91(long[] a0, byte[] a1, ushort[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i91_0_0 = 0; i91_0_0 < n; i91_0_0 += 1)
    {
      r = r * 13 + (int)a0[i91_0_0];
      int ui91_3_1 = a1.Length;
      for (int i91_3_1 = 0; i91_3_1 < ui91_3_1; i91_3_1 += 1)
      {
        r = r * 17 + (int)a0[a0.Length / 2 - i91_3_1 / 4];
        r = r * 31 + (int)a1[i91_3_1];
        r = r * 31 + (int)a2[i91_3_1];
        if ((int)a1[a1.Length - 1 - i91_0_0] != (int)a0[a0.Length - 1 - i91_0_0]) r--;
      }
    }
    return r;
  }
  static void R91(int r) { seed = (uint)(91 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M91(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("91 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M92(short[] a0, short[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i92_0_0 = 0; i92_0_0 < a1.Length; i92_0_0 += 3)
    {
      r = r * 13 + (int)a0[i92_0_0];
      for (int i92_3_1 = 2; i92_3_1 < a1.Length; i92_3_1 += 1)
      {
        c = c.Next;
        a0[a0.Length - 1 - i92_3_1] = unchecked((short)(r));
        if ((int)a0[a0.Length - 1 - i92_3_1] == r) r += 5;
      }
    }
    for (int i92_10_0 = 1; i92_10_0 < m; i92_10_0 += 1)
    {
      r = r * 13 + (int)a0[i92_10_0];
      for (int i92_13_1 = 0; i92_13_1 < a1.Length; i92_13_1 += 1)
      {
        r = r * 13 + (int)a0[i92_13_1];
        for (int i92_16_2 = 1; i92_16_2 < Math.Min(n, 15); i92_16_2 += 1)
        {
          a0[a0.Length - 1 - i92_16_2] = unchecked((short)(r));
        }
      }
    }
    r += (int)a1[n & 7];
    int i92_23_0 = -1;
    while (++i92_23_0 < a0.Length)
    {
      r = r * 13 + (int)a1[i92_23_0];
      int i92_27_1 = -1;
      while (++i92_27_1 < n)
      {
        r ^= (int)a1[a1.Length - 2 - i92_27_1] * 7 + (int)a0[a0.Length - 1 - i92_23_0];
      }
    }
    return r;
  }
  static void R92(int r) { seed = (uint)(92 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M92(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("92 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M93(short[] a0, sbyte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i93_0_0 = 1; i93_0_0 < Math.Min(a1.Length, n); i93_0_0 += 1)
    {
      r = r * 31 + (int)a0[(a0.Length - 1 - i93_0_0) & 15];
      r ^= (int)a1[a1.Length - 1 - i93_0_0] + (int)a1[i93_0_0] * 7;
      for (int i93_4_1 = 0; i93_4_1 < Math.Min(m, 14); i93_4_1 += 1)
      {
        r = r * 17 + (int)a0[a0.Length - 1 - i93_4_1];
        c = c.Next;
        r = r * 31 + (int)a0[a0.Length - 1 - i93_4_1 / 2];
        r ^= (int)a1[a1.Length - 1 - i93_4_1] + (int)a0[i93_4_1] * 3;
      }
    }
    return r;
  }
  static void R93(int r) { seed = (uint)(93 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M93(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("93 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M94(ushort[] a0, int[] a1, uint[] a2, long[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    int i94_0_0 = -1;
    while (++i94_0_0 < Math.Min(n, 14))
    {
      r = r * 13 + (int)a2[i94_0_0];
      for (int i94_4_1 = 0; i94_4_1 < a0.Length; i94_4_1 += 3)
      {
        a2[a2.Length - 1 - i94_4_1] += unchecked((uint)(r + 1));
        a2[a2.Length - 1 - i94_4_1] = unchecked((uint)(r));
        a2[a2.Length - 1 - i94_4_1] += unchecked((uint)(r + 1));
      }
    }
    r += (int)a2[n & 7];
    for (int i94_12_0 = 1; i94_12_0 < Math.Min(n, 16); i94_12_0 += 1)
    {
      c = c.Next;
      r = r * 31 + (int)a2[a2.Length - 2 - i94_12_0];
    }
    int ui94_17_0 = Math.Min(a2.Length, n);
    for (int i94_17_0 = 1; i94_17_0 < ui94_17_0; i94_17_0 += 1)
    {
      r = r * 13 + (int)a1[i94_17_0];
      for (int i94_21_1 = 0; i94_21_1 < a3.Length; i94_21_1 += 3)
      {
        a1[a1.Length - 1 - i94_21_1] = unchecked((int)(r));
      }
    }
    r ^= a1.Length * 5;
    return r;
  }
  static void R94(int r) { seed = (uint)(94 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (uint)x); var a3 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M94(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("94 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M95(short[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i95_0_0 = 2; i95_0_0 < a1.Length; i95_0_0 += 1)
    {
      r = r * 13 + (int)a0[i95_0_0];
      for (int i95_3_1 = 0; i95_3_1 < Math.Min(m, 15); i95_3_1 += 1)
      {
        r = r * 31 + (int)a0[a0.Length - 1 - i95_3_1];
      }
    }
    int ui95_8_0 = Math.Min(m, 15);
    for (int i95_8_0 = 1; i95_8_0 < ui95_8_0; i95_8_0 += 1)
    {
      r = r * 13 + (int)a0[i95_8_0];
      for (int i95_12_1 = 1; i95_12_1 < Math.Min(n, 15); i95_12_1 += 1)
      {
        a0[a0.Length - 2 - i95_12_1] += unchecked((short)(r + 1));
        r ^= (int)a0[a0.Length - 2 - i95_12_1] * 7 + (int)a0[(int)((uint)i95_8_0 / 2)];
      }
    }
    return r;
  }
  static void R95(int r) { seed = (uint)(95 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M95(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("95 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M96(ushort[] a0, ushort[] a1, long[] a2, ushort[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i96_0_0 = Math.Min(a0.Length, n) - 1; i96_0_0 >= 0; i96_0_0 -= 1)
    {
      r ^= (int)a3[^(i96_0_0 + 1)] + (int)a2[i96_0_0] * 7;
      int ui96_3_1 = Math.Min(m, 15);
      for (int i96_3_1 = 0; i96_3_1 < ui96_3_1; i96_3_1 += 1)
      {
        r = r * 31 + (int)a2[a2.Length - 1 - i96_3_1];
        r = r * 31 + (int)a2[a2.Length - 1 - i96_3_1];
        a2[a2.Length - 1 - i96_3_1] = unchecked((long)(r));
      }
    }
    r += (int)s[0 & 3];
    for (int i96_12_0 = 0; i96_12_0 < Math.Min(n, 15); i96_12_0 += 2)
    {
      if ((int)a3[(int)((uint)i96_12_0 / 2)] == i96_12_0) r--;
      if ((int)a1[(i96_12_0 + 2) & 15] < r) continue;
      if ((int)a2[a2.Length - i96_12_0 - 1] > (int)c.A[^(i96_12_0 + 1)]) r ^= i96_12_0;
      int i96_17_1 = -1;
      while (++i96_17_1 < a3.Length)
      {
        r = r * 5 + (int)a1[i96_12_0];
        r = r * 31 + (int)s[s.Length - 2 - i96_17_1];
        if ((int)s[s.Length - 2 - i96_17_1] == r) continue;
      }
    }
    return r;
  }
  static void R96(int r) { seed = (uint)(96 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => (long)x); var a3 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M96(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("96 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M97(int[] a0, long[] a1, byte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i97_0_0 = 0; i97_0_0 < (n & 15); i97_0_0 += 1)
    {
      r = r * 13 + (int)s[i97_0_0];
      for (int i97_3_1 = 2; i97_3_1 < 12; i97_3_1 += 1)
      {
        r = r * 17 + (int)s[^(i97_3_1 + 1)];
        r = r * 31 + (int)s[i97_3_1];
        a0[a0.Length - 1 - i97_3_1] += unchecked((int)(i97_3_1 + 1));
      }
    }
    r ^= s.Length * 5;
    return r;
  }
  static void R97(int r) { seed = (uint)(97 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M97(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("97 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M98(long[] a0, ushort[] a1, short[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[0];
    int ui98_1_0 = Math.Min(m, 15);
    for (int i98_1_0 = 1; i98_1_0 < ui98_1_0; i98_1_0 += 1)
    {
      r = r * 13 + (int)a0[i98_1_0];
      for (int i98_5_1 = 0; i98_5_1 < Math.Min(a1.Length, m); i98_5_1 += 1)
      {
        a0[a0.Length - 2 - i98_5_1] = unchecked((long)(r));
        a0[a0.Length - 2 - i98_5_1] = unchecked((long)(r));
      }
    }
    for (int i98_11_0 = 2; i98_11_0 < Math.Min(a0.Length, m); i98_11_0 += 3)
    {
      r = r * 31 + (int)a1[^(i98_11_0 + 1)];
      int ui98_14_1 = a0.Length;
      for (int i98_14_1 = 0; i98_14_1 < ui98_14_1; i98_14_1 += 1)
      {
        r = r * 17 + (int)a1[a1.Length - 1];
        r = r * 31 + (int)a2[i98_14_1];
        r = r * 31 + (int)a1[(i98_14_1 + 1) & 15];
        r = r * 31 + (int)a2[i98_11_0];
      }
    }
    r ^= a1.Length * 5;
    for (int i98_24_0 = 0; i98_24_0 < 12; i98_24_0 += 2)
    {
      r = r * 13 + (int)a1[i98_24_0];
      for (int i98_27_1 = 0; i98_27_1 < Math.Min(a0.Length, n); i98_27_1 += 1)
      {
        r ^= (int)a1[a1.Length - 1 - i98_27_1] * 7 + (int)a0[(a0.Length - 1 - i98_24_0) & 15];
      }
    }
    r ^= a1.Length * 5;
    return r;
  }
  static void R98(int r) { seed = (uint)(98 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M98(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("98 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M99(byte[] a0, long[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[3];
    for (int i99_1_0 = 0; i99_1_0 < n; i99_1_0 += 3)
    {
      r = r * 13 + (int)a1[i99_1_0];
      int i99_4_1 = -1;
      while (++i99_4_1 < c.A.Length)
      {
        if ((int)a1[a1.Length - 2 - i99_4_1] != i99_1_0) continue;
        if ((int)a1[a1.Length - 2 - i99_4_1] != r) r--;
      }
    }
    r ^= a1.Length * 3;
    return r;
  }
  static void R99(int r) { seed = (uint)(99 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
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