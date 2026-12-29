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
  [MethodImpl(MethodImplOptions.NoInlining)] static int M100(int[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i100_0_0 = 0; i100_0_0 < Math.Min(m, 16); i100_0_0 += 3)
    {
      r = r * 13 + (int)a0[i100_0_0];
      for (int i100_3_1 = 2; i100_3_1 < n; i100_3_1 += 2)
      {
        r = r * 13 + (int)a0[i100_3_1];
        for (int i100_6_2 = 0; i100_6_2 < Math.Min(m, 15); i100_6_2 += 1)
        {
          if ((int)a0[a0.Length - 2 - i100_6_2] < (int)a0[i100_3_1]) continue;
        }
      }
    }
    for (int i100_12_0 = 2; i100_12_0 < Math.Min(c.A.Length, n); i100_12_0 += 2)
    {
      r = r * 13 + (int)c.A[i100_12_0];
      for (int i100_15_1 = Math.Min(n, 15) - 1; i100_15_1 >= 0; i100_15_1 -= 1)
      {
        r = r * 17 + (int)s[s.Length - 1 - i100_15_1];
        r ^= (int)s[i100_12_0] + (int)c.A[c.A.Length - 1 - i100_12_0] * 7;
      }
    }
    r ^= s.Length * 5;
    int i100_22_0 = -1;
    while (++i100_22_0 < c.A.Length)
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i100_22_0];
      r += a1.Length - i100_22_0;
      int ui100_27_1 = n;
      for (int i100_27_1 = 0; i100_27_1 < ui100_27_1; i100_27_1 += 3)
      {
        a1[a1.Length - 2 - i100_27_1] = unchecked((ushort)(r));
        r = r * 31 + (int)a1[a1.Length - 2 - i100_27_1];
      }
    }
    r ^= a1.Length * 3;
    return r;
  }
  static void R100(int r) { seed = (uint)(100 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M100(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("100 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M101(ushort[] a0, byte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[^((n & 7) + 1)];
    for (int i101_1_0 = 1; i101_1_0 < Math.Min(m, 14); i101_1_0 += 1)
    {
      r = r * 13 + (int)a0[i101_1_0];
      for (int i101_4_1 = 1; i101_4_1 < a1.Length; i101_4_1 += 2)
      {
        r = r * 13 + (int)a0[i101_4_1];
        int ui101_7_2 = Math.Min(a1.Length, m);
        for (int i101_7_2 = 0; i101_7_2 < ui101_7_2; i101_7_2 += 1)
        {
          a0[a0.Length - 1 - i101_7_2] = unchecked((ushort)(r));
          if ((int)a0[a0.Length - 1 - i101_7_2] < (int)a1[(int)((uint)i101_4_1 / 2)]) continue;
        }
      }
    }
    for (int i101_15_0 = 0; i101_15_0 < a0.Length; i101_15_0 += 1)
    {
      r = r * 13 + (int)a1[i101_15_0];
      for (int i101_18_1 = 0; i101_18_1 < Math.Min(n, 16); i101_18_1 += 2)
      {
        r = r * 17 + (int)a1[(a1.Length - 1 - i101_18_1) & 15];
        r = r * 31 + (int)a1[a1.Length - 1 - i101_15_0];
      }
    }
    r ^= a1.Length * 3;
    return r;
  }
  static void R101(int r) { seed = (uint)(101 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M101(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("101 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M102(int[] a0, int[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i102_0_0 = 0; i102_0_0 < n; i102_0_0 += 1)
    {
      r = r * 13 + (int)a0[i102_0_0];
      for (int i102_3_1 = 0; i102_3_1 < c.A.Length; i102_3_1 += 1)
      {
        r = r * 13 + (int)c.A[i102_3_1];
        int ui102_6_2 = Math.Min(a2.Length, m);
        for (int i102_6_2 = 1; i102_6_2 < ui102_6_2; i102_6_2 += 3)
        {
          r = r * 17 + (int)a0[a0.Length - 1 - i102_6_2];
          if ((int)a0[(int)((uint)i102_3_1 / 2)] > i102_3_1) r ^= i102_3_1;
          r += a0.Length - i102_6_2;
          r = r * 31 + (int)a0[a0.Length - 1 - i102_3_1];
        }
      }
    }
    r ^= a0.Length * 5;
    for (int i102_17_0 = 1; i102_17_0 < Math.Min(a0.Length, m); i102_17_0 += 3)
    {
      r = r * 13 + (int)a0[i102_17_0];
      for (int i102_20_1 = 1; i102_20_1 < n; i102_20_1 += 3)
      {
        r ^= (int)a1[a1.Length - 2 - i102_20_1] * 7 + (int)c.A[c.A.Length - 1 - i102_17_0];
        a1[a1.Length - 2 - i102_20_1] += unchecked((int)(r + 1));
      }
    }
    r += (int)a1[(a1.Length - 1 - 0) & 15];
    int ui102_27_0 = Math.Min(m, 14);
    for (int i102_27_0 = 0; i102_27_0 < ui102_27_0; i102_27_0 += 2)
    {
      r = r * 31 + (int)a1[(i102_27_0 + 2) & 15];
      r ^= (int)a1[i102_27_0] + (int)a2[i102_27_0 & 7] * 7;
      r ^= (int)a1[a1.Length - 1 - i102_27_0] + (int)a0[(a0.Length - 1 - i102_27_0) & 15] * 7;
      int ui102_33_1 = c.A.Length;
      for (int i102_33_1 = 2; i102_33_1 < ui102_33_1; i102_33_1 += 1)
      {
        r ^= (int)c.A[i102_33_1] + (int)c.A[c.A.Length - i102_33_1 - 1] * 3;
        a2[a2.Length - 1 - i102_27_0] = unchecked((int)(r + i102_27_0));
        int i102_38_2 = -1;
        while (++i102_38_2 < a2.Length)
        {
          a1[a1.Length - 1 - i102_38_2] += unchecked((int)(r + 1));
        }
      }
    }
    return r;
  }
  static void R102(int r) { seed = (uint)(102 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M102(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("102 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M103(uint[] a0, long[] a1, uint[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i103_0_0 = Math.Min(m, 15) - 1; i103_0_0 >= 0; i103_0_0 -= 2)
    {
      r = r * 13 + (int)a1[i103_0_0];
      for (int i103_3_1 = 2; i103_3_1 < a0.Length; i103_3_1 += 1)
      {
        r = r * 31 + (int)a1[a1.Length - 2 - i103_3_1];
      }
    }
    int ui103_8_0 = Math.Min(a2.Length, n);
    for (int i103_8_0 = 1; i103_8_0 < ui103_8_0; i103_8_0 += 1)
    {
      r = r * 13 + (int)a2[i103_8_0];
      for (int i103_12_1 = 0; i103_12_1 < Math.Min(a1.Length, n); i103_12_1 += 1)
      {
        r = r * 17 + (int)a0[a0.Length - 1 - i103_12_1 / 2];
        r ^= (int)a2[^(i103_12_1 + 1)] + (int)a2[a2.Length - 1 - i103_12_1] * 3;
      }
    }
    for (int i103_18_0 = 2; i103_18_0 < a0.Length; i103_18_0 += 1)
    {
      a1[(a1.Length - 1 - i103_18_0) & 15] = unchecked((long)(r + i103_18_0));
      r ^= (int)a1[a1.Length - i103_18_0 - 1] + (int)a0[a0.Length - i103_18_0 - 1] * 3;
      int i103_22_1 = -1;
      while (++i103_22_1 < Math.Min(a2.Length, n))
      {
        if ((int)a1[a1.Length - 2 - i103_22_1] > (int)a0[i103_18_0 & 7]) continue;
        a1[a1.Length - 2 - i103_22_1] = unchecked((long)(r));
      }
    }
    return r;
  }
  static void R103(int r) { seed = (uint)(103 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M103(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("103 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M104(uint[] a0, byte[] a1, sbyte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 1 - 0];
    int i104_1_0 = -1;
    while (++i104_1_0 < a1.Length)
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i104_1_0];
      a0[a0.Length - 1 - i104_1_0] = unchecked((uint)(r));
      if ((int)a0[a0.Length - 1 - i104_1_0] != r) r += 5;
    }
    r ^= a0.Length * 3;
    return r;
  }
  static void R104(int r) { seed = (uint)(104 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M104(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("104 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M105(long[] a0, byte[] a1, sbyte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i105_0_0 = 0; i105_0_0 < Math.Min(a1.Length, m); i105_0_0 += 1)
    {
      r = r * 13 + (int)a0[i105_0_0];
      r ^= (int)a0[(i105_0_0 + 2) & 15] + (int)a0[i105_0_0] * 7;
      for (int i105_4_1 = 0; i105_4_1 < a2.Length; i105_4_1 += 1)
      {
        r ^= (int)a0[a0.Length - 1 - i105_4_1] * 3 + (int)a0[i105_0_0];
        r = r * 31 + (int)a0[a0.Length - 1 - i105_4_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i105_4_1];
      }
    }
    int i105_11_0 = -1;
    while (++i105_11_0 < a1.Length)
    {
      r = r * 31 + (int)a2[a2.Length - 2 - i105_11_0];
      r = r * 31 + (int)a2[a2.Length - 2 - i105_11_0];
    }
    r += (int)a0[a0.Length - 1 - (n & 7)];
    for (int i105_18_0 = 0; i105_18_0 < a1.Length; i105_18_0 += 1)
    {
      r = r * 13 + (int)a0[i105_18_0];
      r = r * 31 + (int)a0[a0.Length - i105_18_0 - 1];
      int ui105_22_1 = n;
      for (int i105_22_1 = 0; i105_22_1 < ui105_22_1; i105_22_1 += 3)
      {
        r = r * 13 + (int)a0[i105_22_1];
        for (int i105_26_2 = Math.Min(a1.Length, m) - 1; i105_26_2 >= 2; i105_26_2 -= 1)
        {
          a0[a0.Length - 1 - i105_26_2] += unchecked((long)(r + 1));
        }
      }
    }
    r ^= a0.Length * 5;
    return r;
  }
  static void R105(int r) { seed = (uint)(105 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M105(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("105 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M106(uint[] a0, byte[] a1, short[] a2, int[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[0];
    for (int i106_1_0 = 2; i106_1_0 < Math.Min(a3.Length, m); i106_1_0 += 1)
    {
      r ^= (int)a2[a2.Length - 1 - i106_1_0] + (int)a1[(int)((uint)i106_1_0 / 2)] * 7;
      a0[a0.Length - 1 - i106_1_0] += unchecked((uint)(i106_1_0 + 1));
      r = r * 31 + (int)a3[(i106_1_0 + 1) & 15];
      int ui106_6_1 = Math.Min(m, 16);
      for (int i106_6_1 = 0; i106_6_1 < ui106_6_1; i106_6_1 += 1)
      {
        a0[a0.Length - 1 - i106_6_1] += unchecked((uint)(r + 1));
        a0[a0.Length - 1 - i106_6_1] = unchecked((uint)(r));
        c = c.Next;
      }
    }
    r ^= a0.Length * 5;
    int ui106_15_0 = a3.Length;
    for (int i106_15_0 = 2; i106_15_0 < ui106_15_0; i106_15_0 += 1)
    {
      r = r * 13 + (int)a2[i106_15_0];
      int i106_19_1 = -1;
      while (++i106_19_1 < a3.Length)
      {
        r ^= (int)a2[a2.Length - 1 - i106_19_1] * 7 + (int)a2[a2.Length - 1 - i106_15_0];
      }
    }
    return r;
  }
  static void R106(int r) { seed = (uint)(106 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (short)x); var a3 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M106(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("106 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M107(short[] a0, int[] a1, sbyte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)c.A[3];
    int ui107_1_0 = Math.Min(n, 15);
    for (int i107_1_0 = 2; i107_1_0 < ui107_1_0; i107_1_0 += 1)
    {
      r = r * 13 + (int)c.A[i107_1_0];
      r = r * 31 + (int)a0[a0.Length - 1 - i107_1_0];
      for (int i107_6_1 = Math.Min(n, 16) - 1; i107_6_1 >= 1; i107_6_1 -= 2)
      {
        r = r * 31 + (int)c.A[c.A.Length - 1 - i107_6_1];
      }
    }
    r ^= c.A.Length * 5;
    for (int i107_12_0 = 2; i107_12_0 < Math.Min(a2.Length, n); i107_12_0 += 1)
    {
      r = r * 13 + (int)a0[i107_12_0];
      int i107_15_1 = -1;
      while (++i107_15_1 < a2.Length)
      {
        r += n;
        a1[a1.Length - 2 - i107_15_1] = unchecked((int)(r));
        r = r * 31 + (int)a1[a1.Length - 2 - i107_15_1];
      }
    }
    int ui107_23_0 = m;
    for (int i107_23_0 = 0; i107_23_0 < ui107_23_0; i107_23_0 += 1)
    {
      r = r * 13 + (int)c.A[i107_23_0];
      a0[i107_23_0] += unchecked((short)(i107_23_0 + 1));
      a0[a0.Length - i107_23_0 - 1] += unchecked((short)(i107_23_0 + 1));
      for (int i107_29_1 = 0; i107_29_1 < n; i107_29_1 += 2)
      {
        r ^= (int)a2[a2.Length - 1 - i107_29_1] * 3 + (int)c.A[c.A.Length - 1 - i107_23_0];
      }
    }
    return r;
  }
  static void R107(int r) { seed = (uint)(107 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M107(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("107 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M108(ushort[] a0, sbyte[] a1, byte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i108_0_0 = Math.Min(m, 14) - 1; i108_0_0 >= 0; i108_0_0 -= 1)
    {
      r = r * 13 + (int)a2[i108_0_0];
      a0[i108_0_0] += unchecked((ushort)(i108_0_0 + 1));
      r = r * 31 + (int)a2[a2.Length - 1];
      int ui108_5_1 = Math.Min(n, 16);
      for (int i108_5_1 = 0; i108_5_1 < ui108_5_1; i108_5_1 += 2)
      {
        r = r * 31 + (int)a2[a2.Length - 2 - i108_5_1];
        a2[a2.Length - 2 - i108_5_1] += unchecked((byte)(r + 1));
        a2[a2.Length - 2 - i108_5_1] = unchecked((byte)(r));
      }
    }
    return r;
  }
  static void R108(int r) { seed = (uint)(108 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M108(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("108 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M109(long[] a0, short[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[a1.Length - 1 - 0];
    for (int i109_1_0 = 0; i109_1_0 < a0.Length; i109_1_0 += 1)
    {
      r = r * 31 + (int)a1[a1.Length - 1 - i109_1_0];
      if ((int)a1[a1.Length - 1 - i109_1_0] < 3) r += 5;
    }
    return r;
  }
  static void R109(int r) { seed = (uint)(109 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M109(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("109 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M110(int[] a0, long[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int i110_0_0 = -1;
    while (++i110_0_0 < Math.Min(m, 15))
    {
      r = r * 13 + (int)a1[i110_0_0];
      for (int i110_4_1 = 2; i110_4_1 < m; i110_4_1 += 2)
      {
        r = r * 17 + (int)a0[a0.Length - 1 - i110_4_1];
        r = r * 31 + (int)a1[(i110_0_0 + 1) & 15];
        r = r * 31 + (int)a0[a0.Length - 1 - i110_4_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i110_4_1];
      }
    }
    for (int i110_12_0 = 0; i110_12_0 < a2.Length; i110_12_0 += 1)
    {
      r ^= (int)a0[a0.Length - 1 - i110_12_0] * 7 + (int)a1[a1.Length - 1 - (n & 7)];
      r ^= (int)a0[a0.Length - 1 - i110_12_0] * 3 + (int)a0[(n & 7)];
    }
    r ^= a0.Length * 3;
    for (int i110_18_0 = 1; i110_18_0 < m; i110_18_0 += 1)
    {
      r = r * 13 + (int)a1[i110_18_0];
      for (int i110_21_1 = 2; i110_21_1 < a2.Length; i110_21_1 += 1)
      {
        a1[a1.Length - 1 - i110_21_1] = unchecked((long)(r));
        r ^= (int)a1[a1.Length - 1 - i110_21_1] * 7 + (int)a1[a1.Length - 1 - i110_18_0];
      }
    }
    return r;
  }
  static void R110(int r) { seed = (uint)(110 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M110(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("110 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M111(int[] a0, long[] a1, ushort[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i111_0_0 = 1; i111_0_0 < Math.Min(n, 14); i111_0_0 += 3)
    {
      r ^= (int)a2[i111_0_0] + (int)a1[a1.Length - 1 - i111_0_0] * 7;
      int ui111_3_1 = m;
      for (int i111_3_1 = 0; i111_3_1 < ui111_3_1; i111_3_1 += 2)
      {
        r = r * 17 + (int)a1[a1.Length - i111_3_1 - 1];
        a2[a2.Length - 1 - i111_3_1] = unchecked((ushort)(r + i111_3_1));
        if ((int)a1[a1.Length - 1 - i111_0_0] < i111_0_0) r += 5;
      }
    }
    r ^= a1.Length * 3;
    r += (int)a1[n & 7];
    int ui111_13_0 = a0.Length;
    for (int i111_13_0 = 1; i111_13_0 < ui111_13_0; i111_13_0 += 1)
    {
      r = r * 13 + (int)a1[i111_13_0];
      for (int i111_17_1 = 0; i111_17_1 < a2.Length; i111_17_1 += 1)
      {
        r = r * 31 + (int)a0[i111_13_0];
        r += n;
        int i111_21_2 = -1;
        while (++i111_21_2 < Math.Min(n, 15))
        {
          if ((int)a1[a1.Length - 1 - i111_21_2] < r) r--;
          r = r * 31 + (int)a1[a1.Length - 1 - i111_21_2];
        }
      }
    }
    int i111_29_0 = -1;
    while (++i111_29_0 < Math.Min(a1.Length, m))
    {
      r = r * 13 + (int)a0[i111_29_0];
      for (int i111_33_1 = 0; i111_33_1 < Math.Min(a2.Length, m); i111_33_1 += 2)
      {
        r = r * 31 + (int)a0[a0.Length - 1 - i111_33_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i111_33_1];
      }
    }
    return r;
  }
  static void R111(int r) { seed = (uint)(111 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M111(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("111 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M112(long[] a0, sbyte[] a1, ushort[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int ui112_0_0 = Math.Min(a2.Length, n);
    for (int i112_0_0 = 0; i112_0_0 < ui112_0_0; i112_0_0 += 1)
    {
      r = r * 13 + (int)a1[i112_0_0];
      int ui112_4_1 = Math.Min(m, 16);
      for (int i112_4_1 = 1; i112_4_1 < ui112_4_1; i112_4_1 += 3)
      {
        if ((int)a0[a0.Length - 1 - i112_4_1] > r) continue;
        a0[a0.Length - 1 - i112_4_1] = unchecked((long)(r));
      }
    }
    r ^= a0.Length * 5;
    for (int i112_12_0 = 0; i112_12_0 < a1.Length; i112_12_0 += 1)
    {
      r = r * 13 + (int)a2[i112_12_0];
      m ^= 1;
      r += a2.Length - i112_12_0;
      for (int i112_17_1 = (n & 15) - 1; i112_17_1 >= 0; i112_17_1 -= 2)
      {
        if ((int)a2[a2.Length - 1 - i112_17_1] != i112_12_0) continue;
        r = r * 5 + (int)a2[a2.Length - 1 - i112_12_0];
      }
    }
    return r;
  }
  static void R112(int r) { seed = (uint)(112 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M112(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("112 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M113(sbyte[] a0, short[] a1, long[] a2, long[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[n & 7];
    int ui113_1_0 = (n & 15);
    for (int i113_1_0 = 0; i113_1_0 < ui113_1_0; i113_1_0 += 1)
    {
      r = r * 31 + (int)a2[(a2.Length - 1 - i113_1_0) & 15];
      a0[i113_1_0] += unchecked((sbyte)(i113_1_0 + 1));
      for (int i113_6_1 = 0; i113_6_1 < Math.Min(m, 16); i113_6_1 += 2)
      {
        r = r * 31 + (int)a2[(a2.Length - 1 - i113_6_1) & 15];
        for (int i113_9_2 = Math.Min(m, 16) - 1; i113_9_2 >= 0; i113_9_2 -= 1)
        {
          r = r * 31 + (int)a2[a2.Length - 2 - i113_9_2];
          c = c.Next;
        }
      }
    }
    return r;
  }
  static void R113(int r) { seed = (uint)(113 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (long)x); var a3 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M113(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("113 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M114(byte[] a0, int[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 1 - 0];
    int ui114_1_0 = Math.Min(a1.Length, n);
    for (int i114_1_0 = 1; i114_1_0 < ui114_1_0; i114_1_0 += 1)
    {
      r = r * 13 + (int)a0[i114_1_0];
      if ((int)a0[i114_1_0] < r) continue;
      a1[(i114_1_0 + 5) & 15] = unchecked((int)(r + i114_1_0));
      r = r * 31 + (int)a0[a0.Length - 1 - i114_1_0];
      for (int i114_8_1 = 0; i114_8_1 < a2.Length; i114_8_1 += 1)
      {
        r = r * 17 + (int)a0[a0.Length - 1 - i114_8_1];
        if ((int)a2[(i114_8_1 + 5) & 15] != (int)a0[a0.Length - 1 - i114_8_1]) r ^= i114_8_1;
      }
    }
    return r;
  }
  static void R114(int r) { seed = (uint)(114 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M114(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("114 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M115(byte[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[^((n & 7) + 1)];
    int i115_1_0 = -1;
    while (++i115_1_0 < s.Length)
    {
      r = r * 13 + (int)a0[i115_1_0];
      for (int i115_5_1 = 0; i115_5_1 < Math.Min(s.Length, n); i115_5_1 += 1)
      {
        r = r * 17 + (int)a0[^(i115_5_1 + 1)];
        r ^= (int)a0[(i115_5_1 + 1) & 15] + (int)a0[(a0.Length - 1 - i115_5_1) & 15] * 3;
      }
    }
    r += (int)a0[n & 7];
    int i115_12_0 = -1;
    while (++i115_12_0 < m)
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i115_12_0];
      r = r * 31 + (int)a0[a0.Length - 1 - i115_12_0 / 2];
      r = r * 31 + (int)a1[i115_12_0];
      for (int i115_18_1 = 0; i115_18_1 < Math.Min(s.Length, m); i115_18_1 += 1)
      {
        if ((int)a0[a0.Length - 2 - i115_18_1] == r) r += 5;
        a0[a0.Length - 2 - i115_18_1] += unchecked((byte)(r + 1));
      }
    }
    r ^= a0.Length * 5;
    r += (int)s[(int)((uint)n & 7 / 2)];
    int i115_26_0 = -1;
    while (++i115_26_0 < Math.Min(a1.Length, m))
    {
      r ^= (int)s[i115_26_0] + (int)s[s.Length - 1 - i115_26_0] * 7;
      r = r * 31 + (int)a1[i115_26_0];
      for (int i115_31_1 = 1; i115_31_1 < a1.Length; i115_31_1 += 2)
      {
        r = r * 13 + (int)s[i115_31_1];
        for (int i115_34_2 = 2; i115_34_2 < Math.Min(a0.Length, m); i115_34_2 += 1)
        {
          if ((int)s[s.Length - 2 - i115_34_2] > (int)a1[a1.Length - 1 - i115_31_1]) continue;
          r = r * 31 + (int)s[s.Length - 2 - i115_34_2];
          c = c.Next;
        }
      }
    }
    return r;
  }
  static void R115(int r) { seed = (uint)(115 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M115(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("115 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M116(ushort[] a0, ushort[] a1, short[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int ui116_0_0 = a0.Length;
    for (int i116_0_0 = 1; i116_0_0 < ui116_0_0; i116_0_0 += 1)
    {
      r = r * 13 + (int)a1[i116_0_0];
      r = r * 31 + (int)a1[a1.Length - 1 - i116_0_0];
      r ^= (int)a0[a0.Length - 1 - i116_0_0] + (int)a0[i116_0_0] * 7;
      r = r * 31 + (int)a2[a2.Length - 1 - i116_0_0];
      for (int i116_7_1 = 0; i116_7_1 < c.A.Length; i116_7_1 += 2)
      {
        a1[a1.Length - 1 - i116_7_1] = unchecked((ushort)(r));
        r ^= (int)a1[a1.Length - 1 - i116_7_1] * 3 + (int)c.A[c.A.Length - 1 - i116_0_0];
      }
    }
    r += (int)a2[a2.Length - 1 - (n & 7)];
    int i116_14_0 = -1;
    while (++i116_14_0 < Math.Min(a0.Length, m))
    {
      r = r * 13 + (int)a2[i116_14_0];
      int ui116_18_1 = Math.Min(n, 14);
      for (int i116_18_1 = 2; i116_18_1 < ui116_18_1; i116_18_1 += 1)
      {
        r ^= (int)a2[a2.Length - 1 - i116_18_1] + (int)a1[i116_18_1] * 7;
        for (int i116_22_2 = c.A.Length - 1; i116_22_2 >= 1; i116_22_2 -= 1)
        {
          a2[a2.Length - 1 - i116_22_2] = unchecked((short)(r));
          r = r * 31 + (int)a2[a2.Length - 1 - i116_22_2];
        }
      }
    }
    return r;
  }
  static void R116(int r) { seed = (uint)(116 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M116(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("116 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M117(short[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i117_0_0 = 0; i117_0_0 < Math.Min(m, 14); i117_0_0 += 3)
    {
      r ^= (int)a1[a1.Length - 1 - i117_0_0] * 7 + (int)a1[a1.Length - 2];
      r = r * 31 + (int)a1[a1.Length - 1 - i117_0_0];
    }
    for (int i117_5_0 = 1; i117_5_0 < Math.Min(s.Length, n); i117_5_0 += 3)
    {
      a1[a1.Length - 1 - i117_5_0] += unchecked((ushort)(r + 1));
    }
    r += (int)s[s.Length - 3];
    int ui117_10_0 = a1.Length;
    for (int i117_10_0 = 0; i117_10_0 < ui117_10_0; i117_10_0 += 3)
    {
      r = r * 13 + (int)s[i117_10_0];
      for (int i117_14_1 = 1; i117_14_1 < a0.Length; i117_14_1 += 3)
      {
        r ^= (int)s[^(i117_10_0 + 1)] + (int)a1[a1.Length - 1 - i117_10_0] * 3;
        if ((int)a1[a1.Length - 1 - i117_14_1 / 2] != i117_14_1) continue;
        r = r * 31 + (int)s[s.Length - 1 - i117_14_1];
        for (int i117_19_2 = 0; i117_19_2 < Math.Min(m, 15); i117_19_2 += 1)
        {
          r = r * 17 + (int)s[s.Length - 1 - i117_19_2];
          r = r * 31 + (int)s[(int)((uint)i117_14_1 / 2)];
        }
      }
    }
    r ^= s.Length * 3;
    return r;
  }
  static void R117(int r) { seed = (uint)(117 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M117(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("117 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M118(sbyte[] a0, int[] a1, int[] a2, long[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    int i118_0_0 = -1;
    while (++i118_0_0 < n)
    {
      r = r * 31 + (int)a2[a2.Length - i118_0_0 - 1];
      if ((int)a0[a0.Length - 1 - i118_0_0] > i118_0_0) r += 5;
      m -= 1;
      for (int i118_6_1 = 2; i118_6_1 < a3.Length; i118_6_1 += 1)
      {
        if ((int)a0[a0.Length - 1 - i118_6_1] > i118_0_0) continue;
      }
    }
    return r;
  }
  static void R118(int r) { seed = (uint)(118 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (int)x); var a3 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M118(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("118 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M119(int[] a0, sbyte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[a1.Length - 1 - 0];
    int ui119_1_0 = Math.Min(a0.Length, n);
    for (int i119_1_0 = 2; i119_1_0 < ui119_1_0; i119_1_0 += 3)
    {
      r = r * 13 + (int)a1[i119_1_0];
      for (int i119_5_1 = 2; i119_5_1 < Math.Min(m, 15); i119_5_1 += 1)
      {
        r = r * 31 + (int)a1[a1.Length - 1 - i119_5_1];
        if ((int)a0[a0.Length / 2 - i119_1_0 / 4] == r) r ^= i119_1_0;
        int i119_9_2 = -1;
        while (++i119_9_2 < Math.Min(m, 14))
        {
          if ((int)a1[a1.Length - 2 - i119_9_2] > (int)a1[(int)((uint)i119_5_1 / 2)]) r--;
        }
      }
    }
    r ^= a1.Length * 3;
    r += (int)a0[(0 + 1) & 15];
    for (int i119_18_0 = 1; i119_18_0 < Math.Min(a1.Length, n); i119_18_0 += 1)
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i119_18_0];
      r = r * 31 + (int)a0[a0.Length - 1 - i119_18_0];
      r = r * 5 + (int)a0[(int)((uint)3 / 2)];
    }
    return r;
  }
  static void R119(int r) { seed = (uint)(119 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M119(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("119 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M120(uint[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[0];
    for (int i120_1_0 = n - 1; i120_1_0 >= 2; i120_1_0 -= 1)
    {
      r = r * 13 + (int)a0[i120_1_0];
      int i120_4_1 = -1;
      while (++i120_4_1 < Math.Min(n, 16))
      {
        if ((int)a0[a0.Length - 1 - i120_4_1] != r) continue;
      }
    }
    int i120_10_0 = -1;
    while (++i120_10_0 < Math.Min(a0.Length, m))
    {
      a0[a0.Length - 1 - i120_10_0] = unchecked((uint)(r + i120_10_0));
    }
    for (int i120_15_0 = 2; i120_15_0 < Math.Min(n, 16); i120_15_0 += 1)
    {
      r = r * 13 + (int)a0[i120_15_0];
      r = r * 31 + (int)a1[a1.Length - 1 - i120_15_0];
      if ((int)a1[a1.Length - i120_15_0 - 1] > i120_15_0) r ^= i120_15_0;
      for (int i120_20_1 = 2; i120_20_1 < Math.Min(m, 16); i120_20_1 += 1)
      {
        r = r * 31 + (int)a1[a1.Length - 1 - i120_20_1];
        if ((int)a1[a1.Length - 1 - i120_20_1] > r) continue;
        r ^= (int)a1[a1.Length - 1 - i120_20_1] * 7 + (int)a0[i120_15_0];
      }
    }
    return r;
  }
  static void R120(int r) { seed = (uint)(120 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M120(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("120 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M121(long[] a0, byte[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[a2.Length - 1 - (n & 7)];
    for (int i121_1_0 = 2; i121_1_0 < Math.Min(s.Length, m); i121_1_0 += 3)
    {
      r = r * 31 + (int)a2[a2.Length - 1 - i121_1_0];
    }
    for (int i121_5_0 = Math.Min(m, 16) - 1; i121_5_0 >= 2; i121_5_0 -= 1)
    {
      r = r * 13 + (int)s[i121_5_0];
      for (int i121_8_1 = 0; i121_8_1 < (n & 15); i121_8_1 += 1)
      {
        r ^= (int)a0[a0.Length - 1 - i121_8_1] * 7 + (int)a1[a1.Length - 1 - i121_5_0];
        r ^= (int)a0[a0.Length - 1 - i121_8_1] * 7 + (int)a2[a2.Length - 1 - i121_5_0];
      }
    }
    r += (int)s[(s.Length - 1 - 0) & 15];
    for (int i121_15_0 = 0; i121_15_0 < a1.Length; i121_15_0 += 1)
    {
      r = r * 13 + (int)a2[i121_15_0];
      for (int i121_18_1 = 0; i121_18_1 < n; i121_18_1 += 3)
      {
        r = r * 13 + (int)s[i121_18_1];
        for (int i121_21_2 = 2; i121_21_2 < a0.Length; i121_21_2 += 1)
        {
          r = r * 5 + (int)a2[i121_18_1];
          r = r * 5 + (int)a1[(i121_18_1 + 5) & 15];
          r = r * 31 + (int)s[s.Length - 2 - i121_21_2];
        }
      }
    }
    return r;
  }
  static void R121(int r) { seed = (uint)(121 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M121(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("121 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M122(long[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[a1.Length / 2 - (n & 7) / 4];
    int i122_1_0 = -1;
    while (++i122_1_0 < Math.Min(a0.Length, n))
    {
      r = r * 13 + (int)a1[i122_1_0];
      for (int i122_5_1 = 0; i122_5_1 < Math.Min(m, 15); i122_5_1 += 1)
      {
        r ^= (int)a1[a1.Length - 1 - i122_5_1] * 3 + (int)a1[a1.Length - 1 - i122_1_0];
        r ^= (int)a1[a1.Length - 1 - i122_5_1] * 7 + (int)a0[i122_1_0];
        if ((int)a1[a1.Length - 1 - i122_5_1] > r) continue;
      }
    }
    r ^= a1.Length * 3;
    for (int i122_13_0 = 0; i122_13_0 < n; i122_13_0 += 3)
    {
      r = r * 31 + (int)a1[a1.Length - 1 - i122_13_0];
      int i122_16_1 = -1;
      while (++i122_16_1 < Math.Min(a0.Length, n))
      {
        r = r * 13 + (int)a1[i122_16_1];
        for (int i122_20_2 = 0; i122_20_2 < a0.Length; i122_20_2 += 3)
        {
          r = r * 31 + (int)a1[a1.Length - 1 - i122_20_2];
          r = r * 5 + (int)a0[i122_16_1];
          r = r * 31 + (int)a1[a1.Length - 1 - i122_20_2];
        }
      }
    }
    return r;
  }
  static void R122(int r) { seed = (uint)(122 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M122(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("122 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M123(sbyte[] a0, int[] a1, ushort[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[a2.Length - 1 - 0];
    for (int i123_1_0 = 2; i123_1_0 < (n & 15); i123_1_0 += 1)
    {
      r = r * 31 + (int)a2[(i123_1_0 + 2) & 15];
      r ^= (int)a0[a0.Length - 1 - i123_1_0] + (int)a1[(i123_1_0 + 5) & 15] * 7;
      for (int i123_5_1 = 0; i123_5_1 < Math.Min(m, 16); i123_5_1 += 2)
      {
        r += n;
        r = r * 31 + (int)a2[a2.Length - 1 - i123_5_1];
      }
    }
    for (int i123_11_0 = 0; i123_11_0 < Math.Min(a2.Length, m); i123_11_0 += 2)
    {
      r = r * 13 + (int)a1[i123_11_0];
      int ui123_14_1 = Math.Min(a2.Length, m);
      for (int i123_14_1 = 2; i123_14_1 < ui123_14_1; i123_14_1 += 1)
      {
        r += n;
        r = r * 31 + (int)a1[a1.Length - 1 - i123_14_1];
        r ^= (int)a1[a1.Length - 1 - i123_14_1] * 7 + (int)a1[(a1.Length - 1 - i123_11_0) & 15];
      }
    }
    return r;
  }
  static void R123(int r) { seed = (uint)(123 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M123(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("123 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M124(int[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[n & 7];
    for (int i124_1_0 = 0; i124_1_0 < Math.Min(s.Length, m); i124_1_0 += 3)
    {
      r = r * 31 + (int)a0[a0.Length - 2];
      for (int i124_4_1 = 2; i124_4_1 < s.Length; i124_4_1 += 1)
      {
        r = r * 17 + (int)a0[a0.Length - i124_4_1 - 1];
        a1[a1.Length - 1 - i124_1_0] += unchecked((ushort)(i124_1_0 + 1));
        r = r * 31 + (int)s[i124_4_1];
      }
    }
    return r;
  }
  static void R124(int r) { seed = (uint)(124 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M124(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("124 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M125(long[] a0, sbyte[] a1, byte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[a2.Length / 2 - 0 / 4];
    for (int i125_1_0 = 1; i125_1_0 < a0.Length; i125_1_0 += 1)
    {
      r = r * 31 + (int)s[(i125_1_0 + 1) & 15];
      r = r * 31 + (int)a1[a1.Length - 1 - i125_1_0];
      int ui125_5_1 = Math.Min(a0.Length, n);
      for (int i125_5_1 = 0; i125_5_1 < ui125_5_1; i125_5_1 += 1)
      {
        r = r * 31 + (int)a2[a2.Length - 2 - i125_5_1];
      }
    }
    for (int i125_11_0 = a2.Length - 1; i125_11_0 >= 2; i125_11_0 -= 3)
    {
      r = r * 13 + (int)a1[i125_11_0];
      for (int i125_14_1 = a0.Length - 1; i125_14_1 >= 1; i125_14_1 -= 1)
      {
        r = r * 13 + (int)a1[i125_14_1];
        int ui125_17_2 = Math.Min(a2.Length, m);
        for (int i125_17_2 = 2; i125_17_2 < ui125_17_2; i125_17_2 += 1)
        {
          r = r * 31 + (int)a1[a1.Length - 1 - i125_17_2];
        }
      }
    }
    for (int i125_24_0 = s.Length - 1; i125_24_0 >= 1; i125_24_0 -= 3)
    {
      r = r * 13 + (int)a1[i125_24_0];
      int i125_27_1 = -1;
      while (++i125_27_1 < Math.Min(m, 15))
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i125_27_1];
        r = r * 31 + (int)a1[i125_27_1];
      }
    }
    return r;
  }
  static void R125(int r) { seed = (uint)(125 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M125(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("125 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M126(int[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[3];
    for (int i126_1_0 = 1; i126_1_0 < Math.Min(a1.Length, m); i126_1_0 += 1)
    {
      r = r * 13 + (int)a0[i126_1_0];
      int ui126_4_1 = Math.Min(a1.Length, n);
      for (int i126_4_1 = 1; i126_4_1 < ui126_4_1; i126_4_1 += 1)
      {
        r = r * 13 + (int)a0[i126_4_1];
        for (int i126_8_2 = 2; i126_8_2 < Math.Min(m, 16); i126_8_2 += 3)
        {
          r = r * 31 + (int)a0[a0.Length - 1 - i126_8_2];
          if ((int)a0[a0.Length - 1 - i126_8_2] > i126_4_1) r--;
        }
      }
    }
    return r;
  }
  static void R126(int r) { seed = (uint)(126 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M126(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("126 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M127(sbyte[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int i127_0_0 = -1;
    while (++i127_0_0 < (n & 15))
    {
      r ^= (int)s[s.Length - 1 - i127_0_0] + (int)a1[i127_0_0] * 7;
      int i127_4_1 = -1;
      while (++i127_4_1 < Math.Min(m, 16))
      {
        r ^= (int)a0[a0.Length - 1 - i127_4_1] * 3 + (int)a0[a0.Length - 1 - i127_0_0];
        r = r * 31 + (int)a0[a0.Length - 1 - i127_4_1];
        a0[a0.Length - 1 - i127_4_1] = unchecked((sbyte)(r));
      }
    }
    r += (int)a0[3];
    int ui127_13_0 = Math.Min(m, 16);
    for (int i127_13_0 = 1; i127_13_0 < ui127_13_0; i127_13_0 += 1)
    {
      r = r * 13 + (int)a0[i127_13_0];
      r = r * 31 + (int)s[(i127_13_0 + 2) & 15];
      a1[i127_13_0] += unchecked((ushort)(i127_13_0 + 1));
      r ^= (int)a0[i127_13_0] + (int)a0[a0.Length - 1 - i127_13_0] * 3;
      int i127_20_1 = -1;
      while (++i127_20_1 < Math.Min(n, 16))
      {
        r = r * 13 + (int)a0[i127_20_1];
        int ui127_24_2 = Math.Min(m, 15);
        for (int i127_24_2 = 0; i127_24_2 < ui127_24_2; i127_24_2 += 1)
        {
          a0[a0.Length - 1 - i127_24_2] += unchecked((sbyte)(r + 1));
          r = r * 31 + (int)a0[a0.Length - 1 - i127_24_2];
          r = r * 31 + (int)a0[a0.Length - 1 - i127_24_2];
        }
      }
    }
    return r;
  }
  static void R127(int r) { seed = (uint)(127 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M127(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("127 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M128(int[] a0, int[] a1, byte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)s[s.Length - 1 - (n & 7)];
    int ui128_1_0 = Math.Min(m, 16);
    for (int i128_1_0 = 0; i128_1_0 < ui128_1_0; i128_1_0 += 1)
    {
      r = r * 13 + (int)a0[i128_1_0];
      for (int i128_5_1 = 2; i128_5_1 < a2.Length; i128_5_1 += 2)
      {
        r = r * 17 + (int)s[s.Length - 1 - i128_5_1];
        a2[^(i128_1_0 + 1)] += unchecked((byte)(i128_1_0 + 1));
      }
    }
    r += (int)a2[(int)((uint)0 / 2)];
    for (int i128_12_0 = 2; i128_12_0 < 12; i128_12_0 += 1)
    {
      r = r * 31 + (int)a1[a1.Length - 1 - i128_12_0];
      r = r * 31 + (int)a2[a2.Length - 1 - i128_12_0];
      r = r * 31 + (int)a2[a2.Length - i128_12_0 - 1];
      for (int i128_17_1 = 1; i128_17_1 < Math.Min(a1.Length, n); i128_17_1 += 1)
      {
        r += n;
        r = r * 31 + (int)a2[a2.Length - 1 - i128_17_1];
      }
    }
    return r;
  }
  static void R128(int r) { seed = (uint)(128 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M128(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("128 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M129(long[] a0, byte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int i129_0_0 = -1;
    while (++i129_0_0 < Math.Min(m, 14))
    {
      r = r * 13 + (int)a0[i129_0_0];
      int i129_4_1 = -1;
      while (++i129_4_1 < Math.Min(m, 16))
      {
        c = c.Next;
        if ((int)a0[a0.Length - 1 - i129_4_1] < i129_0_0) r--;
        r = r * 31 + (int)a0[a0.Length - 1 - i129_4_1];
      }
    }
    return r;
  }
  static void R129(int r) { seed = (uint)(129 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M129(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("129 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M130(short[] a0, long[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[n & 7 & 3];
    for (int i130_1_0 = 0; i130_1_0 < Math.Min(a2.Length, m); i130_1_0 += 1)
    {
      r = r * 31 + (int)a0[a0.Length / 2 - i130_1_0 / 4];
      r = r * 31 + (int)a0[i130_1_0 & 7];
      for (int i130_5_1 = Math.Min(n, 14) - 1; i130_5_1 >= 2; i130_5_1 -= 1)
      {
        r = r * 31 + (int)a0[a0.Length - 1 - i130_5_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i130_5_1];
      }
    }
    r += (int)a2[a2.Length - 1 - 0];
    for (int i130_12_0 = 1; i130_12_0 < Math.Min(m, 15); i130_12_0 += 1)
    {
      r = r * 31 + (int)s[s.Length - 1 - i130_12_0 / 2];
      m -= 1;
      for (int i130_16_1 = 0; i130_16_1 < (n & 15); i130_16_1 += 1)
      {
        r = r * 31 + (int)a2[a2.Length - 1 - i130_16_1];
        r ^= (int)a2[a2.Length - 1 - i130_16_1] * 7 + (int)a1[a1.Length - 1 - i130_12_0];
      }
    }
    for (int i130_22_0 = Math.Min(n, 16) - 1; i130_22_0 >= 0; i130_22_0 -= 1)
    {
      r = r * 31 + (int)s[s.Length - 2 - i130_22_0];
    }
    r ^= s.Length * 3;
    return r;
  }
  static void R130(int r) { seed = (uint)(130 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M130(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("130 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M131(byte[] a0, short[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int i131_0_0 = -1;
    while (++i131_0_0 < a2.Length)
    {
      r = r * 13 + (int)a1[i131_0_0];
      r = r * 31 + (int)a2[i131_0_0];
      r = r * 31 + (int)a0[^(i131_0_0 + 1)];
      r ^= (int)a1[(i131_0_0 + 1) & 15] + (int)a1[(a1.Length - 1 - i131_0_0) & 15] * 3;
      for (int i131_7_1 = a0.Length - 1; i131_7_1 >= 1; i131_7_1 -= 1)
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i131_7_1];
        a2[(int)((uint)i131_7_1 / 2)] = unchecked((long)(r + i131_7_1));
        if ((int)a0[a0.Length - 1 - i131_7_1] > r) continue;
      }
    }
    for (int i131_14_0 = 1; i131_14_0 < 12; i131_14_0 += 2)
    {
      r = r * 13 + (int)a1[i131_14_0];
      for (int i131_17_1 = 1; i131_17_1 < a2.Length; i131_17_1 += 1)
      {
        a0[a0.Length - 2 - i131_17_1] = unchecked((byte)(r));
        r ^= (int)a0[a0.Length - 2 - i131_17_1] * 3 + (int)a2[a2.Length - i131_14_0 - 1];
      }
    }
    return r;
  }
  static void R131(int r) { seed = (uint)(131 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M131(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("131 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M132(short[] a0, byte[] a1, int[] a2, int[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i132_0_0 = 0; i132_0_0 < m; i132_0_0 += 2)
    {
      r ^= (int)a0[a0.Length - 1 - i132_0_0] * 7 + (int)a2[(a2.Length - 1 - 3) & 15];
    }
    return r;
  }
  static void R132(int r) { seed = (uint)(132 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (int)x); var a3 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M132(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("132 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M133(long[] a0, sbyte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[a1.Length - 1 - 0];
    int ui133_1_0 = (n & 15);
    for (int i133_1_0 = 2; i133_1_0 < ui133_1_0; i133_1_0 += 1)
    {
      r = r * 13 + (int)a1[i133_1_0];
      r = r * 31 + (int)a0[a0.Length - 1 - i133_1_0];
      if ((int)a0[a0.Length - 1 - i133_1_0] > (int)a0[a0.Length - i133_1_0 - 1]) r += 5;
      r ^= (int)a1[(i133_1_0 + 1) & 15] + (int)a1[^(i133_1_0 + 1)] * 3;
      int ui133_8_1 = Math.Min(m, 16);
      for (int i133_8_1 = 0; i133_8_1 < ui133_8_1; i133_8_1 += 1)
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i133_8_1];
        r = r * 31 + (int)a1[a1.Length - 1 - i133_8_1];
        a1[a1.Length - 1 - i133_8_1] = unchecked((sbyte)(r + i133_8_1));
        r = r * 31 + (int)a1[i133_8_1];
      }
    }
    return r;
  }
  static void R133(int r) { seed = (uint)(133 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M133(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("133 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M134(short[] a0, byte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 1 - 0];
    for (int i134_1_0 = 0; i134_1_0 < m; i134_1_0 += 1)
    {
      r = r * 13 + (int)a0[i134_1_0];
      for (int i134_4_1 = Math.Min(n, 14) - 1; i134_4_1 >= 0; i134_4_1 -= 1)
      {
        r = r * 13 + (int)a0[i134_4_1];
        for (int i134_7_2 = 0; i134_7_2 < Math.Min(n, 15); i134_7_2 += 1)
        {
          r = r * 17 + (int)a0[a0.Length - 1 - i134_7_2];
          r += a0.Length - i134_7_2;
          r = r * 31 + (int)a0[(a0.Length - 1 - i134_4_1) & 15];
          r ^= (int)a0[i134_7_2] + (int)a1[a1.Length - 1 - i134_7_2 / 2] * 3;
        }
      }
    }
    return r;
  }
  static void R134(int r) { seed = (uint)(134 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M134(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("134 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M135(long[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[3];
    int i135_1_0 = -1;
    while (++i135_1_0 < Math.Min(a0.Length, m))
    {
      r = r * 13 + (int)a1[i135_1_0];
      for (int i135_5_1 = 2; i135_5_1 < 12; i135_5_1 += 1)
      {
        r = r * 13 + (int)a0[i135_5_1];
        for (int i135_8_2 = 0; i135_8_2 < Math.Min(n, 15); i135_8_2 += 3)
        {
          r = r * 31 + (int)a1[a1.Length - 2 - i135_8_2];
          r = r * 31 + (int)a1[a1.Length - 2 - i135_8_2];
        }
      }
    }
    r ^= a1.Length * 5;
    return r;
  }
  static void R135(int r) { seed = (uint)(135 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M135(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("135 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M136(sbyte[] a0, int[] a1, byte[] a2, long[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    int ui136_0_0 = a1.Length;
    for (int i136_0_0 = 0; i136_0_0 < ui136_0_0; i136_0_0 += 2)
    {
      m += 1;
      for (int i136_4_1 = 2; i136_4_1 < n; i136_4_1 += 2)
      {
        r = r * 31 + (int)a0[a0.Length - 2 - i136_4_1];
        r ^= (int)a0[a0.Length - 2 - i136_4_1] * 3 + (int)a1[a1.Length / 2 - i136_0_0 / 4];
        if ((int)a0[a0.Length - 2 - i136_4_1] > (int)a2[a2.Length - 1 - i136_0_0]) r--;
      }
    }
    return r;
  }
  static void R136(int r) { seed = (uint)(136 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (byte)x); var a3 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M136(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("136 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M137(int[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i137_0_0 = 0; i137_0_0 < Math.Min(a0.Length, n); i137_0_0 += 1)
    {
      r = r * 13 + (int)a1[i137_0_0];
      int ui137_3_1 = a0.Length;
      for (int i137_3_1 = 0; i137_3_1 < ui137_3_1; i137_3_1 += 3)
      {
        r = r * 13 + (int)a1[i137_3_1];
        int i137_7_2 = -1;
        while (++i137_7_2 < a0.Length)
        {
          r = r * 31 + (int)a1[a1.Length - 1 - i137_7_2];
          r = r * 31 + (int)a1[a1.Length - 1 - i137_7_2];
        }
      }
    }
    for (int i137_15_0 = 1; i137_15_0 < Math.Min(a0.Length, m); i137_15_0 += 3)
    {
      r = r * 13 + (int)a1[i137_15_0];
      r = r * 31 + (int)a1[(i137_15_0 + 5) & 15];
      a0[(i137_15_0 + 2) & 15] += unchecked((int)(i137_15_0 + 1));
      r = r * 31 + (int)a1[a1.Length - i137_15_0 - 1];
      int i137_21_1 = -1;
      while (++i137_21_1 < Math.Min(a0.Length, m))
      {
        r = r * 31 + (int)a1[a1.Length - 1 - i137_21_1];
        r += n;
        if ((int)a1[a1.Length - 1 - i137_21_1] == (int)a1[a1.Length - 1 - i137_15_0]) r--;
      }
    }
    return r;
  }
  static void R137(int r) { seed = (uint)(137 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M137(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("137 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M138(ushort[] a0, int[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i138_0_0 = 0; i138_0_0 < m; i138_0_0 += 2)
    {
      r += a2.Length - i138_0_0;
      a1[(a1.Length - 1 - i138_0_0) & 15] += unchecked((int)(i138_0_0 + 1));
      c = c.Next;
      int ui138_5_1 = Math.Min(n, 15);
      for (int i138_5_1 = 2; i138_5_1 < ui138_5_1; i138_5_1 += 1)
      {
        a0[i138_0_0 & 3] = unchecked((ushort)(r + i138_0_0));
        r = r * 31 + (int)a2[i138_5_1];
        a1[a1.Length - 1 - i138_5_1] += unchecked((int)(i138_5_1 + 1));
        int i138_11_2 = -1;
        while (++i138_11_2 < Math.Min(c.A.Length, n))
        {
          r = r * 31 + (int)a0[a0.Length - 1 - i138_11_2];
        }
      }
    }
    for (int i138_18_0 = 2; i138_18_0 < Math.Min(n, 15); i138_18_0 += 2)
    {
      r = r * 13 + (int)a1[i138_18_0];
      r = r * 31 + (int)a1[(i138_18_0 + 1) & 15];
      for (int i138_22_1 = 2; i138_22_1 < c.A.Length; i138_22_1 += 1)
      {
        a1[a1.Length - 2 - i138_22_1] += unchecked((int)(r + 1));
        r ^= (int)a1[a1.Length - 2 - i138_22_1] * 7 + (int)a1[i138_18_0];
      }
    }
    for (int i138_28_0 = 0; i138_28_0 < Math.Min(m, 15); i138_28_0 += 1)
    {
      a2[a2.Length - 1 - i138_28_0] += unchecked((long)(i138_28_0 + 1));
      if ((int)a1[^(i138_28_0 + 1)] > r) r--;
      r = r * 31 + (int)a0[(i138_28_0 + 2) & 15];
      int ui138_33_1 = Math.Min(a1.Length, m);
      for (int i138_33_1 = 0; i138_33_1 < ui138_33_1; i138_33_1 += 2)
      {
        a0[a0.Length - 1 - i138_33_1] = unchecked((ushort)(r));
        a0[a0.Length - 1 - i138_33_1] = unchecked((ushort)(r));
        r ^= (int)a0[a0.Length - 1 - i138_33_1] * 3 + (int)a1[(a1.Length - 1 - i138_28_0) & 15];
      }
    }
    return r;
  }
  static void R138(int r) { seed = (uint)(138 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M138(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("138 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M139(int[] a0, long[] a1, sbyte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i139_0_0 = n - 1; i139_0_0 >= 0; i139_0_0 -= 3)
    {
      r = r * 13 + (int)a1[i139_0_0];
      int ui139_3_1 = Math.Min(a2.Length, n);
      for (int i139_3_1 = 0; i139_3_1 < ui139_3_1; i139_3_1 += 1)
      {
        r = r * 13 + (int)a1[i139_3_1];
        int ui139_7_2 = Math.Min(a2.Length, m);
        for (int i139_7_2 = 0; i139_7_2 < ui139_7_2; i139_7_2 += 1)
        {
          r = r * 17 + (int)a1[^(i139_7_2 + 1)];
          r = r * 31 + (int)a1[i139_7_2];
          r ^= (int)a1[a1.Length - 1 - i139_7_2] + (int)a0[a0.Length - 1 - i139_7_2] * 7;
        }
      }
    }
    r += (int)a1[(n & 7 + 5) & 15];
    int ui139_17_0 = Math.Min(a2.Length, n);
    for (int i139_17_0 = 0; i139_17_0 < ui139_17_0; i139_17_0 += 1)
    {
      r = r * 31 + (int)a1[a1.Length - 1 - i139_17_0];
      a1[a1.Length - 1 - i139_17_0] = unchecked((long)(r));
      r += n;
    }
    return r;
  }
  static void R139(int r) { seed = (uint)(139 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M139(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("139 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M140(ushort[] a0, byte[] a1, int[] a2, ushort[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a3[a3.Length - 1 - 0 / 2];
    int ui140_1_0 = Math.Min(m, 15);
    for (int i140_1_0 = 0; i140_1_0 < ui140_1_0; i140_1_0 += 1)
    {
      r = r * 13 + (int)a3[i140_1_0];
      r ^= (int)a0[^(i140_1_0 + 1)] + (int)a2[i140_1_0] * 7;
      for (int i140_6_1 = Math.Min(a0.Length, n) - 1; i140_6_1 >= 2; i140_6_1 -= 1)
      {
        r = r * 31 + (int)a3[a3.Length - 2 - i140_6_1];
        r ^= (int)a3[a3.Length - 2 - i140_6_1] * 3 + (int)a3[^(i140_1_0 + 1)];
      }
    }
    r ^= a3.Length * 3;
    r += (int)a2[a2.Length - 1 - (n & 7)];
    for (int i140_14_0 = 1; i140_14_0 < Math.Min(m, 14); i140_14_0 += 1)
    {
      r = r * 31 + (int)a2[a2.Length - i140_14_0 - 1];
      int ui140_17_1 = a1.Length;
      for (int i140_17_1 = 0; i140_17_1 < ui140_17_1; i140_17_1 += 2)
      {
        r = r * 17 + (int)a2[a2.Length - 1];
        r ^= (int)a2[a2.Length - 1 - i140_17_1] + (int)a1[a1.Length - 1 - i140_17_1] * 3;
      }
    }
    int ui140_24_0 = n;
    for (int i140_24_0 = 2; i140_24_0 < ui140_24_0; i140_24_0 += 1)
    {
      r = r * 13 + (int)a1[i140_24_0];
      for (int i140_28_1 = Math.Min(m, 16) - 1; i140_28_1 >= 0; i140_28_1 -= 1)
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i140_28_1];
        a3[a3.Length - 1 - i140_28_1] = unchecked((ushort)(r + i140_28_1));
        a1[a1.Length - 1 - i140_28_1] = unchecked((byte)(r + i140_28_1));
      }
    }
    return r;
  }
  static void R140(int r) { seed = (uint)(140 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (int)x); var a3 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M140(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("140 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M141(uint[] a0, long[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[n & 7];
    int i141_1_0 = -1;
    while (++i141_1_0 < a0.Length)
    {
      r = r * 13 + (int)a2[i141_1_0];
      int ui141_5_1 = m;
      for (int i141_5_1 = 1; i141_5_1 < ui141_5_1; i141_5_1 += 1)
      {
        r = r * 31 + (int)a2[a2.Length - 1 - i141_5_1];
        r = r * 31 + (int)a2[a2.Length - 1 - i141_5_1];
        r ^= (int)a2[a2.Length - 1 - i141_5_1] * 7 + (int)a0[(i141_1_0 + 5) & 15];
      }
    }
    for (int i141_13_0 = 0; i141_13_0 < Math.Min(m, 16); i141_13_0 += 3)
    {
      r = r * 13 + (int)a0[i141_13_0];
      for (int i141_16_1 = 2; i141_16_1 < Math.Min(n, 15); i141_16_1 += 1)
      {
        r = r * 13 + (int)a0[i141_16_1];
        if ((int)a0[i141_16_1] > r) r ^= i141_16_1;
        r = r * 31 + (int)a1[a1.Length - 1 - i141_13_0];
        c = c.Next;
        for (int i141_22_2 = 1; i141_22_2 < a1.Length; i141_22_2 += 1)
        {
          r = r * 17 + (int)a0[^(i141_22_2 + 1)];
          r += a0.Length - i141_16_1;
          r = r * 31 + (int)a2[a2.Length - i141_16_1 - 1];
        }
      }
    }
    int i141_30_0 = -1;
    while (++i141_30_0 < a0.Length)
    {
      r ^= (int)a2[a2.Length - 1 - i141_30_0] * 3 + (int)a2[(a2.Length - 1 - (n & 7)) & 15];
      r = r * 31 + (int)a2[a2.Length - 1 - i141_30_0];
    }
    return r;
  }
  static void R141(int r) { seed = (uint)(141 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M141(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("141 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M142(sbyte[] a0, byte[] a1, byte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int i142_0_0 = -1;
    while (++i142_0_0 < Math.Min(m, 14))
    {
      a2[a2.Length - 1 - i142_0_0] = unchecked((byte)(r));
      r = r * 31 + (int)a2[a2.Length - 1 - i142_0_0];
    }
    r ^= a2.Length * 5;
    int ui142_7_0 = Math.Min(n, 15);
    for (int i142_7_0 = 0; i142_7_0 < ui142_7_0; i142_7_0 += 1)
    {
      r = r * 13 + (int)a1[i142_7_0];
      int ui142_11_1 = Math.Min(m, 14);
      for (int i142_11_1 = 1; i142_11_1 < ui142_11_1; i142_11_1 += 1)
      {
        c = c.Next;
        r = r * 31 + (int)a1[a1.Length - 1 - i142_11_1];
      }
    }
    r ^= a1.Length * 5;
    r += (int)a2[0];
    int i142_20_0 = -1;
    while (++i142_20_0 < a1.Length)
    {
      a0[(int)((uint)i142_20_0 / 2)] += unchecked((sbyte)(i142_20_0 + 1));
      for (int i142_24_1 = 2; i142_24_1 < Math.Min(m, 16); i142_24_1 += 1)
      {
        r = r * 31 + (int)a2[a2.Length - 1 - i142_24_1];
        c = c.Next;
        r = r * 31 + (int)a2[a2.Length - 1 - i142_24_1];
      }
    }
    return r;
  }
  static void R142(int r) { seed = (uint)(142 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M142(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("142 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M143(int[] a0, byte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int ui143_0_0 = Math.Min(m, 14);
    for (int i143_0_0 = 0; i143_0_0 < ui143_0_0; i143_0_0 += 2)
    {
      r = r * 13 + (int)a0[i143_0_0];
      for (int i143_4_1 = 1; i143_4_1 < (n & 15); i143_4_1 += 1)
      {
        r = r * 31 + (int)a0[a0.Length - 1 - i143_4_1];
      }
    }
    r ^= a0.Length * 5;
    return r;
  }
  static void R143(int r) { seed = (uint)(143 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M143(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("143 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M144(byte[] a0, sbyte[] a1, long[] a2, long[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i144_0_0 = 0; i144_0_0 < Math.Min(n, 15); i144_0_0 += 1)
    {
      r = r * 13 + (int)a3[i144_0_0];
      if ((int)a3[(i144_0_0 + 2) & 15] != i144_0_0) r += 5;
      int i144_4_1 = -1;
      while (++i144_4_1 < Math.Min(a2.Length, m))
      {
        r ^= (int)a3[a3.Length - 1 - i144_4_1] + (int)a3[i144_4_1] * 3;
        if ((int)a3[i144_0_0] < i144_0_0) continue;
        r += n;
        int i144_10_2 = -1;
        while (++i144_10_2 < Math.Min(a1.Length, m))
        {
          a3[a3.Length - 1 - i144_10_2] += unchecked((long)(r + 1));
          r = r * 31 + (int)a3[a3.Length - 1 - i144_10_2];
        }
      }
    }
    r += (int)a2[3];
    for (int i144_19_0 = Math.Min(n, 16) - 1; i144_19_0 >= 0; i144_19_0 -= 1)
    {
      r = r * 13 + (int)a2[i144_19_0];
      r = r * 31 + (int)a0[(a0.Length - 1 - i144_19_0) & 15];
      r = r * 31 + (int)a0[i144_19_0];
      for (int i144_24_1 = (n & 15) - 1; i144_24_1 >= 0; i144_24_1 -= 1)
      {
        r = r * 5 + (int)a0[a0.Length - 1 - i144_19_0 / 2];
        if ((int)a2[a2.Length - 2 - i144_24_1] == r) r += 5;
      }
    }
    int ui144_30_0 = 12;
    for (int i144_30_0 = 2; i144_30_0 < ui144_30_0; i144_30_0 += 1)
    {
      r = r * 13 + (int)a2[i144_30_0];
      for (int i144_34_1 = Math.Min(m, 15) - 1; i144_34_1 >= 2; i144_34_1 -= 3)
      {
        r = r * 17 + (int)a2[a2.Length - 1 - i144_34_1];
        a0[(i144_30_0 + 2) & 15] = unchecked((byte)(r + i144_30_0));
        r = r * 31 + (int)a2[a2.Length - 1 - i144_30_0];
      }
    }
    r ^= a2.Length * 3;
    return r;
  }
  static void R144(int r) { seed = (uint)(144 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (long)x); var a3 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M144(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("144 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M145(sbyte[] a0, int[] a1, sbyte[] a2, int[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)s[(s.Length - 1 - (n & 7)) & 15];
    int i145_1_0 = -1;
    while (++i145_1_0 < Math.Min(a1.Length, m))
    {
      r = r * 5 + (int)a1[a1.Length - 1 - 3];
      r = r * 31 + (int)s[s.Length - 1 - i145_1_0];
    }
    r ^= s.Length * 3;
    int ui145_8_0 = Math.Min(a2.Length, m);
    for (int i145_8_0 = 0; i145_8_0 < ui145_8_0; i145_8_0 += 1)
    {
      m ^= 1;
      r = r * 31 + (int)a3[i145_8_0];
      for (int i145_13_1 = Math.Min(n, 15) - 1; i145_13_1 >= 2; i145_13_1 -= 2)
      {
        r = r * 13 + (int)s[i145_13_1];
        a2[a2.Length - 1 - i145_13_1] += unchecked((sbyte)(i145_13_1 + 1));
        r ^= (int)a1[i145_8_0] + (int)a0[(i145_8_0 + 5) & 15] * 7;
        for (int i145_18_2 = 0; i145_18_2 < Math.Min(n, 14); i145_18_2 += 1)
        {
          r = r * 17 + (int)s[s.Length - i145_18_2 - 1];
          r += n;
          r = r * 31 + (int)a2[a2.Length - i145_13_1 - 1];
        }
      }
    }
    for (int i145_26_0 = Math.Min(n, 15) - 1; i145_26_0 >= 0; i145_26_0 -= 3)
    {
      r = r * 13 + (int)a0[i145_26_0];
      r ^= (int)a1[a1.Length - 1 - i145_26_0] + (int)a1[a1.Length / 2 - i145_26_0 / 4] * 3;
      a0[a0.Length / 2 - i145_26_0 / 4] = unchecked((sbyte)(r + i145_26_0));
      int ui145_31_1 = a2.Length;
      for (int i145_31_1 = 2; i145_31_1 < ui145_31_1; i145_31_1 += 1)
      {
        r = r * 17 + (int)a0[a0.Length - 1 - i145_31_1];
        r = r * 31 + (int)a3[i145_31_1];
      }
    }
    r ^= a0.Length * 5;
    return r;
  }
  static void R145(int r) { seed = (uint)(145 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (sbyte)x); var a3 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M145(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("145 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M146(uint[] a0, int[] a1, uint[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int ui146_0_0 = Math.Min(c.A.Length, m);
    for (int i146_0_0 = 0; i146_0_0 < ui146_0_0; i146_0_0 += 1)
    {
      r = r * 31 + (int)s[s.Length - 1 - i146_0_0];
    }
    r ^= s.Length * 3;
    for (int i146_6_0 = 1; i146_6_0 < m; i146_6_0 += 1)
    {
      r = r * 13 + (int)a0[i146_6_0];
      r = r * 31 + (int)a0[i146_6_0];
      r ^= (int)c.A[c.A.Length - 3] + (int)s[i146_6_0] * 3;
      c = c.Next;
      int i146_12_1 = -1;
      while (++i146_12_1 < a1.Length)
      {
        r = r * 31 + (int)a0[a0.Length - 1 - i146_12_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i146_12_1];
      }
    }
    r += (int)a0[3];
    for (int i146_20_0 = Math.Min(s.Length, n) - 1; i146_20_0 >= 1; i146_20_0 -= 3)
    {
      r = r * 31 + (int)c.A[c.A.Length - 1 - i146_20_0];
      r = r * 31 + (int)c.A[i146_20_0];
      r ^= (int)a0[^(i146_20_0 + 1)] + (int)a0[i146_20_0] * 7;
    }
    return r;
  }
  static void R146(int r) { seed = (uint)(146 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M146(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("146 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M147(sbyte[] a0, int[] a1, int[] a2, byte[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i147_0_0 = 0; i147_0_0 < Math.Min(a3.Length, n); i147_0_0 += 2)
    {
      n -= 1;
      r = r * 31 + (int)a1[i147_0_0];
      r = r * 31 + (int)a0[^(i147_0_0 + 1)];
    }
    int ui147_6_0 = 12;
    for (int i147_6_0 = 0; i147_6_0 < ui147_6_0; i147_6_0 += 1)
    {
      r = r * 5 + (int)a0[3];
      r = r * 31 + (int)a3[a3.Length - 1 - i147_6_0];
    }
    return r;
  }
  static void R147(int r) { seed = (uint)(147 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (int)x); var a3 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M147(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("147 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M148(short[] a0, uint[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[(0 + 5) & 15];
    int i148_1_0 = -1;
    while (++i148_1_0 < Math.Min(n, 15))
    {
      r = r * 13 + (int)a1[i148_1_0];
      for (int i148_5_1 = 2; i148_5_1 < a0.Length; i148_5_1 += 1)
      {
        r = r * 13 + (int)a1[i148_5_1];
        for (int i148_8_2 = 0; i148_8_2 < a0.Length; i148_8_2 += 2)
        {
          r = r * 17 + (int)a1[a1.Length - 1 - i148_8_2];
          r = r * 31 + (int)a1[a1.Length - 1 - i148_8_2];
          if ((int)a1[i148_5_1] < i148_5_1) r += 5;
        }
      }
    }
    int i148_16_0 = -1;
    while (++i148_16_0 < a1.Length)
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i148_16_0];
      if ((int)a0[a0.Length - 1 - i148_16_0] != (int)a1[a1.Length - 1 - (n & 7)]) r--;
    }
    r ^= a0.Length * 3;
    for (int i148_23_0 = 0; i148_23_0 < 12; i148_23_0 += 1)
    {
      r = r * 13 + (int)a0[i148_23_0];
      int ui148_26_1 = m;
      for (int i148_26_1 = 0; i148_26_1 < ui148_26_1; i148_26_1 += 3)
      {
        a0[a0.Length - 1 - i148_26_1] = unchecked((short)(r));
        r = r * 31 + (int)a0[a0.Length - 1 - i148_26_1];
      }
    }
    return r;
  }
  static void R148(int r) { seed = (uint)(148 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M148(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("148 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M149(short[] a0, ushort[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i149_0_0 = a0.Length - 1; i149_0_0 >= 0; i149_0_0 -= 1)
    {
      m ^= 1;
      if ((int)a1[i149_0_0] != i149_0_0) r--;
      for (int i149_4_1 = Math.Min(m, 14) - 1; i149_4_1 >= 0; i149_4_1 -= 2)
      {
        r = r * 13 + (int)a1[i149_4_1];
        int i149_7_2 = -1;
        while (++i149_7_2 < Math.Min(m, 15))
        {
          r = r * 17 + (int)a1[a1.Length - 1 - i149_7_2];
          a1[^(i149_4_1 + 1)] = unchecked((ushort)(r + i149_4_1));
          r = r * 31 + (int)a1[a1.Length - 1 - i149_4_1];
        }
      }
    }
    return r;
  }
  static void R149(int r) { seed = (uint)(149 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M149(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("149 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M150(byte[] a0, short[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)c.A[3];
    for (int i150_1_0 = 2; i150_1_0 < a0.Length; i150_1_0 += 3)
    {
      c = c.Next;
      r ^= (int)c.A[c.A.Length / 2 - i150_1_0 / 4] + (int)c.A[i150_1_0 & 3] * 7;
      m -= 1;
      for (int i150_6_1 = 0; i150_6_1 < a2.Length; i150_6_1 += 1)
      {
        if ((int)c.A[c.A.Length - 2 - i150_6_1] == r) r += 5;
        r = r * 5 + (int)a1[a1.Length - i150_1_0 - 1];
        r = r * 5 + (int)a1[a1.Length - 1 - i150_1_0 / 2];
      }
    }
    r += (int)a0[^(0 + 1)];
    for (int i150_14_0 = 0; i150_14_0 < Math.Min(n, 16); i150_14_0 += 3)
    {
      r = r * 13 + (int)a0[i150_14_0];
      a0[a0.Length - 2] += unchecked((byte)(i150_14_0 + 1));
      if ((int)a0[a0.Length - 1 - i150_14_0] != i150_14_0) continue;
      int ui150_19_1 = Math.Min(a2.Length, m);
      for (int i150_19_1 = 0; i150_19_1 < ui150_19_1; i150_19_1 += 1)
      {
        r = r * 5 + (int)a1[a1.Length - 1 - i150_14_0];
        a0[a0.Length - 1 - i150_19_1] = unchecked((byte)(r));
      }
    }
    r ^= a0.Length * 3;
    r += (int)a2[(a2.Length - 1 - 0) & 15];
    for (int i150_28_0 = 0; i150_28_0 < n; i150_28_0 += 1)
    {
      r = r * 13 + (int)a2[i150_28_0];
      r = r * 31 + (int)a1[i150_28_0];
      r = r * 31 + (int)a0[i150_28_0 & 7];
      if ((int)c.A[c.A.Length - i150_28_0 - 1] != (int)a0[a0.Length - 1 - i150_28_0]) continue;
      for (int i150_34_1 = Math.Min(m, 15) - 1; i150_34_1 >= 0; i150_34_1 -= 3)
      {
        r = r * 17 + (int)a2[(a2.Length - 1 - i150_34_1) & 15];
        a1[a1.Length - 1 - i150_34_1] += unchecked((short)(i150_34_1 + 1));
      }
    }
    return r;
  }
  static void R150(int r) { seed = (uint)(150 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M150(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("150 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M151(sbyte[] a0, short[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[(int)((uint)0 / 2)];
    for (int i151_1_0 = 0; i151_1_0 < Math.Min(c.A.Length, n); i151_1_0 += 1)
    {
      r = r * 13 + (int)c.A[i151_1_0];
      int i151_4_1 = -1;
      while (++i151_4_1 < c.A.Length)
      {
        r = r * 17 + (int)a0[a0.Length - 1 - i151_4_1];
        r ^= (int)a0[a0.Length - 1 - i151_1_0] + (int)a1[a1.Length - 1 - i151_1_0 / 2] * 3;
        r ^= (int)a0[a0.Length - 1 - i151_1_0] + (int)a0[i151_1_0] * 3;
      }
    }
    r += (int)a1[a1.Length - 1 - (n & 7)];
    int i151_13_0 = -1;
    while (++i151_13_0 < Math.Min(m, 16))
    {
      r = r * 13 + (int)a1[i151_13_0];
      r = r * 31 + (int)a1[a1.Length - 1 - i151_13_0];
      int ui151_18_1 = Math.Min(m, 14);
      for (int i151_18_1 = 0; i151_18_1 < ui151_18_1; i151_18_1 += 2)
      {
        r = r * 13 + (int)a1[i151_18_1];
        for (int i151_22_2 = 0; i151_22_2 < c.A.Length; i151_22_2 += 1)
        {
          a1[a1.Length - 1 - i151_22_2] += unchecked((short)(r + 1));
        }
      }
    }
    for (int i151_28_0 = 0; i151_28_0 < a1.Length; i151_28_0 += 1)
    {
      r ^= (int)a0[a0.Length - 1 - i151_28_0] + (int)a0[a0.Length - 1 - i151_28_0] * 3;
      for (int i151_31_1 = 0; i151_31_1 < a0.Length; i151_31_1 += 1)
      {
        r = r * 13 + (int)c.A[i151_31_1];
        if ((int)c.A[c.A.Length - 1 - i151_28_0] == i151_28_0) r += 5;
        r = r * 31 + (int)c.A[i151_28_0 & 7];
        r += n;
        int i151_37_2 = -1;
        while (++i151_37_2 < Math.Min(n, 15))
        {
          r = r * 17 + (int)c.A[c.A.Length - 1 - i151_37_2];
          r += n;
          r ^= (int)c.A[c.A.Length - 1 - i151_37_2] + (int)a0[i151_37_2] * 3;
        }
      }
    }
    r ^= c.A.Length * 5;
    return r;
  }
  static void R151(int r) { seed = (uint)(151 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M151(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("151 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M152(uint[] a0, int[] a1, long[] a2, byte[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[a2.Length - 1 - 0];
    for (int i152_1_0 = 0; i152_1_0 < Math.Min(m, 15); i152_1_0 += 3)
    {
      a0[a0.Length - 1 - i152_1_0] += unchecked((uint)(i152_1_0 + 1));
      a2[(i152_1_0 + 5) & 15] += unchecked((long)(i152_1_0 + 1));
      for (int i152_5_1 = 0; i152_5_1 < Math.Min(a3.Length, n); i152_5_1 += 2)
      {
        r = r * 17 + (int)a2[a2.Length - 1 - i152_5_1];
        r += a2.Length - i152_1_0;
        a0[a0.Length - 3] += unchecked((uint)(i152_5_1 + 1));
      }
    }
    return r;
  }
  static void R152(int r) { seed = (uint)(152 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (long)x); var a3 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M152(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("152 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M153(ushort[] a0, short[] a1, uint[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[(0 + 5) & 15];
    for (int i153_1_0 = 0; i153_1_0 < a2.Length; i153_1_0 += 3)
    {
      r = r * 31 + (int)a1[a1.Length - 1 - i153_1_0];
      if ((int)a2[i153_1_0] != (int)c.A[c.A.Length - 1 - i153_1_0]) continue;
      r = r * 31 + (int)c.A[c.A.Length - 1 - i153_1_0];
      int i153_6_1 = -1;
      while (++i153_6_1 < Math.Min(c.A.Length, n))
      {
        a1[a1.Length - 1 - i153_6_1] += unchecked((short)(r + 1));
        c = c.Next;
        r = r * 5 + (int)a2[a2.Length - i153_1_0 - 1];
      }
    }
    int ui153_14_0 = Math.Min(n, 16);
    for (int i153_14_0 = 0; i153_14_0 < ui153_14_0; i153_14_0 += 1)
    {
      n -= 1;
      m += 1;
      int i153_19_1 = -1;
      while (++i153_19_1 < Math.Min(m, 14))
      {
        r = r * 13 + (int)a2[i153_19_1];
        int i153_23_2 = -1;
        while (++i153_23_2 < (n & 15))
        {
          r ^= (int)a2[a2.Length - 1 - i153_23_2] * 3 + (int)a2[a2.Length - 1 - i153_19_1];
          if ((int)a2[a2.Length - 1 - i153_23_2] == (int)a1[a1.Length - 1 - i153_19_1]) r += 5;
        }
      }
    }
    return r;
  }
  static void R153(int r) { seed = (uint)(153 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M153(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("153 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M154(byte[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[a1.Length / 2 - (n & 7) / 4];
    for (int i154_1_0 = 2; i154_1_0 < (n & 15); i154_1_0 += 1)
    {
      if ((int)a1[a1.Length - 1 - i154_1_0] == (int)a0[3]) continue;
    }
    r ^= a1.Length * 3;
    return r;
  }
  static void R154(int r) { seed = (uint)(154 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M154(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("154 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M155(uint[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)c.A[(int)((uint)3 / 2)];
    int ui155_1_0 = Math.Min(a1.Length, n);
    for (int i155_1_0 = 0; i155_1_0 < ui155_1_0; i155_1_0 += 1)
    {
      r ^= (int)a0[^(i155_1_0 + 1)] + (int)a1[a1.Length - 2] * 3;
      for (int i155_5_1 = 0; i155_5_1 < n; i155_5_1 += 3)
      {
        r = r * 5 + (int)a1[a1.Length - 1 - i155_1_0];
        c = c.Next;
        r = r * 31 + (int)c.A[c.A.Length - 2 - i155_5_1];
      }
    }
    r += (int)a0[n & 7 & 3];
    int ui155_13_0 = Math.Min(m, 15);
    for (int i155_13_0 = 2; i155_13_0 < ui155_13_0; i155_13_0 += 2)
    {
      a1[a1.Length - i155_13_0 - 1] = unchecked((long)(r + i155_13_0));
      r = r * 31 + (int)a0[^(i155_13_0 + 1)];
      for (int i155_18_1 = 0; i155_18_1 < Math.Min(m, 16); i155_18_1 += 1)
      {
        a1[^(i155_13_0 + 1)] += unchecked((long)(i155_13_0 + 1));
        int ui155_21_2 = m;
        for (int i155_21_2 = 0; i155_21_2 < ui155_21_2; i155_21_2 += 3)
        {
          r = r * 31 + (int)a0[a0.Length - 1 - i155_21_2];
          r = r * 31 + (int)a0[a0.Length - 1 - i155_21_2];
        }
      }
    }
    for (int i155_29_0 = 0; i155_29_0 < m; i155_29_0 += 1)
    {
      r = r * 31 + (int)a1[a1.Length - 1 - i155_29_0];
      c = c.Next;
      r = r * 31 + (int)a1[a1.Length - 1 - i155_29_0];
    }
    return r;
  }
  static void R155(int r) { seed = (uint)(155 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M155(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("155 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M156(byte[] a0, int[] a1, int[] a2, short[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    int ui156_0_0 = a2.Length;
    for (int i156_0_0 = 1; i156_0_0 < ui156_0_0; i156_0_0 += 2)
    {
      a3[(a3.Length - 1 - i156_0_0) & 15] = unchecked((short)(r + i156_0_0));
    }
    r ^= a3.Length * 5;
    r += (int)a3[a3.Length - 1 - 0];
    for (int i156_7_0 = 1; i156_7_0 < a2.Length; i156_7_0 += 1)
    {
      r ^= (int)a2[(i156_7_0 + 5) & 15] + (int)a1[a1.Length - 1 - i156_7_0] * 3;
      r ^= (int)a3[(i156_7_0 + 5) & 15] + (int)a2[a2.Length - 1 - i156_7_0] * 7;
      for (int i156_11_1 = Math.Min(n, 16) - 1; i156_11_1 >= 1; i156_11_1 -= 1)
      {
        r = r * 31 + (int)a3[a3.Length - 2 - i156_11_1];
      }
    }
    r += (int)a0[a0.Length - 1 - 0];
    for (int i156_17_0 = 0; i156_17_0 < a3.Length; i156_17_0 += 1)
    {
      r = r * 13 + (int)a3[i156_17_0];
      int i156_20_1 = -1;
      while (++i156_20_1 < a1.Length)
      {
        r = r * 31 + (int)a0[a0.Length - 2 - i156_20_1];
      }
    }
    r ^= a0.Length * 5;
    return r;
  }
  static void R156(int r) { seed = (uint)(156 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (int)x); var a3 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M156(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("156 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M157(sbyte[] a0, short[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int ui157_0_0 = Math.Min(c.A.Length, n);
    for (int i157_0_0 = 0; i157_0_0 < ui157_0_0; i157_0_0 += 1)
    {
      r = r * 31 + (int)c.A[c.A.Length - 2];
      int i157_4_1 = -1;
      while (++i157_4_1 < c.A.Length)
      {
        r = r * 17 + (int)s[s.Length - 1 - i157_4_1];
        r ^= (int)s[i157_0_0] + (int)c.A[i157_0_0] * 3;
      }
    }
    return r;
  }
  static void R157(int r) { seed = (uint)(157 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M157(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("157 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M158(long[] a0, uint[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int i158_0_0 = -1;
    while (++i158_0_0 < a0.Length)
    {
      if ((int)a2[a2.Length - 1 - i158_0_0] != r) r--;
      r = r * 5 + (int)a0[(n & 7)];
    }
    return r;
  }
  static void R158(int r) { seed = (uint)(158 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (uint)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M158(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("158 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M159(uint[] a0, ushort[] a1, byte[] a2, sbyte[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[a1.Length - 1 - 0 / 2];
    for (int i159_1_0 = 1; i159_1_0 < Math.Min(m, 16); i159_1_0 += 1)
    {
      r = r * 13 + (int)c.A[i159_1_0];
      for (int i159_4_1 = 2; i159_4_1 < a0.Length; i159_4_1 += 1)
      {
        r = r * 31 + (int)a1[a1.Length - 1 - i159_4_1];
        r ^= (int)a1[a1.Length - 1 - i159_4_1] * 3 + (int)s[(s.Length - 1 - i159_1_0) & 15];
      }
    }
    return r;
  }
  static void R159(int r) { seed = (uint)(159 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => (byte)x); var a3 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M159(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("159 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M160(uint[] a0, sbyte[] a1, sbyte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i160_0_0 = Math.Min(a0.Length, n) - 1; i160_0_0 >= 2; i160_0_0 -= 1)
    {
      r = r * 31 + (int)a1[i160_0_0];
      r = r * 31 + (int)s[s.Length / 2 - i160_0_0 / 4];
      for (int i160_4_1 = 0; i160_4_1 < Math.Min(n, 16); i160_4_1 += 1)
      {
        a1[a1.Length - 2 - i160_4_1] = unchecked((sbyte)(r));
        r = r * 5 + (int)a1[a1.Length - 3];
        r ^= (int)a1[a1.Length - 2 - i160_4_1] * 7 + (int)s[i160_0_0];
      }
    }
    r ^= a1.Length * 3;
    for (int i160_12_0 = m - 1; i160_12_0 >= 0; i160_12_0 -= 1)
    {
      r = r * 31 + (int)a2[a2.Length - i160_12_0 - 1];
      r = r * 31 + (int)s[i160_12_0];
      for (int i160_16_1 = 2; i160_16_1 < Math.Min(n, 16); i160_16_1 += 1)
      {
        r = r * 13 + (int)s[i160_16_1];
        for (int i160_19_2 = Math.Min(n, 15) - 1; i160_19_2 >= 2; i160_19_2 -= 1)
        {
          r = r * 31 + (int)s[s.Length - 2 - i160_19_2];
        }
      }
    }
    return r;
  }
  static void R160(int r) { seed = (uint)(160 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M160(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("160 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M161(sbyte[] a0, uint[] a1, ushort[] a2, long[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i161_0_0 = 1; i161_0_0 < Math.Min(c.A.Length, m); i161_0_0 += 1)
    {
      r = r * 13 + (int)a2[i161_0_0];
      int ui161_3_1 = (n & 15);
      for (int i161_3_1 = 0; i161_3_1 < ui161_3_1; i161_3_1 += 3)
      {
        r = r * 31 + (int)a2[a2.Length - 1 - i161_3_1];
        a2[a2.Length - 1 - i161_3_1] = unchecked((ushort)(r));
      }
    }
    for (int i161_10_0 = 0; i161_10_0 < Math.Min(n, 15); i161_10_0 += 1)
    {
      if ((int)c.A[c.A.Length - 1 - i161_10_0] != 3) continue;
      if ((int)c.A[c.A.Length - 1 - i161_10_0] > (int)a2[(3 + 5) & 15]) r--;
    }
    return r;
  }
  static void R161(int r) { seed = (uint)(161 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (uint)x); var a2 = Mk(r, x => (ushort)x); var a3 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M161(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("161 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M162(ushort[] a0, short[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i162_0_0 = 0; i162_0_0 < Math.Min(n, 16); i162_0_0 += 3)
    {
      r = r * 13 + (int)c.A[i162_0_0];
      int i162_3_1 = -1;
      while (++i162_3_1 < 12)
      {
        c = c.Next;
        r = r * 31 + (int)c.A[c.A.Length - 1 - i162_3_1];
      }
    }
    int ui162_10_0 = Math.Min(m, 14);
    for (int i162_10_0 = 2; i162_10_0 < ui162_10_0; i162_10_0 += 1)
    {
      r = r * 13 + (int)a0[i162_10_0];
      for (int i162_14_1 = 2; i162_14_1 < Math.Min(n, 15); i162_14_1 += 2)
      {
        r = r * 13 + (int)a0[i162_14_1];
        for (int i162_17_2 = 0; i162_17_2 < Math.Min(c.A.Length, m); i162_17_2 += 1)
        {
          r = r * 17 + (int)a0[a0.Length - 2];
          if ((int)a0[a0.Length - 1 - i162_14_1] == r) r ^= i162_14_1;
          r = r * 31 + (int)a0[a0.Length - 1 - i162_14_1];
          r = r * 31 + (int)c.A[c.A.Length - 1 - i162_17_2];
        }
      }
    }
    r ^= a0.Length * 5;
    return r;
  }
  static void R162(int r) { seed = (uint)(162 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M162(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("162 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M163(long[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int ui163_0_0 = Math.Min(n, 16);
    for (int i163_0_0 = 1; i163_0_0 < ui163_0_0; i163_0_0 += 2)
    {
      if ((int)a0[i163_0_0] > (int)a0[a0.Length / 2 - i163_0_0 / 4]) r += 5;
      a1[^(i163_0_0 + 1)] = unchecked((long)(r + i163_0_0));
      r = r * 31 + (int)s[s.Length - 3];
      int i163_6_1 = -1;
      while (++i163_6_1 < Math.Min(a1.Length, n))
      {
        r = r * 17 + (int)s[s.Length - 1 - i163_6_1];
        r ^= (int)a0[i163_0_0] + (int)a0[a0.Length - 1 - i163_0_0] * 3;
        r = r * 31 + (int)a1[(int)((uint)i163_0_0 / 2)];
        r ^= (int)s[(int)((uint)i163_0_0 / 2)] + (int)s[s.Length - 1 - i163_0_0] * 3;
      }
    }
    r += (int)a1[a1.Length - 1 - 0];
    int i163_16_0 = -1;
    while (++i163_16_0 < a0.Length)
    {
      r = r * 13 + (int)s[i163_16_0];
      for (int i163_20_1 = 2; i163_20_1 < s.Length; i163_20_1 += 1)
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i163_20_1];
        r += n;
      }
    }
    r += (int)a1[a1.Length - 2];
    int ui163_27_0 = Math.Min(a0.Length, m);
    for (int i163_27_0 = 1; i163_27_0 < ui163_27_0; i163_27_0 += 1)
    {
      r = r * 13 + (int)a1[i163_27_0];
      a1[i163_27_0] = unchecked((long)(r + i163_27_0));
      r = r * 31 + (int)a1[a1.Length - 1 - i163_27_0];
      r = r * 31 + (int)a1[a1.Length - 1 - i163_27_0];
      int ui163_34_1 = (n & 15);
      for (int i163_34_1 = 2; i163_34_1 < ui163_34_1; i163_34_1 += 1)
      {
        r = r * 13 + (int)a0[i163_34_1];
        r += n;
        int ui163_39_2 = m;
        for (int i163_39_2 = 0; i163_39_2 < ui163_39_2; i163_39_2 += 3)
        {
          r = r * 31 + (int)a1[a1.Length - 1 - i163_39_2];
          r = r * 5 + (int)a0[(i163_34_1 + 1) & 15];
        }
      }
    }
    return r;
  }
  static void R163(int r) { seed = (uint)(163 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M163(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("163 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M164(long[] a0, ushort[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 1 - (n & 7)];
    for (int i164_1_0 = 0; i164_1_0 < Math.Min(a2.Length, m); i164_1_0 += 2)
    {
      r = r * 13 + (int)a2[i164_1_0];
      for (int i164_4_1 = Math.Min(n, 14) - 1; i164_4_1 >= 2; i164_4_1 -= 2)
      {
        r = r * 31 + (int)a0[a0.Length - 1 - i164_4_1];
        r = r * 31 + (int)a0[i164_1_0];
        int i164_8_2 = -1;
        while (++i164_8_2 < a1.Length)
        {
          r ^= (int)a0[a0.Length - 2 - i164_8_2] * 7 + (int)a1[i164_4_1 & 7];
          r = r * 31 + (int)a0[a0.Length - 2 - i164_8_2];
        }
      }
    }
    r += (int)a2[0 & 3];
    for (int i164_17_0 = 0; i164_17_0 < Math.Min(m, 15); i164_17_0 += 1)
    {
      r = r * 13 + (int)a2[i164_17_0];
      a0[a0.Length - 3] = unchecked((long)(r + i164_17_0));
      for (int i164_21_1 = m - 1; i164_21_1 >= 0; i164_21_1 -= 2)
      {
        r = r * 13 + (int)a2[i164_21_1];
        int i164_24_2 = -1;
        while (++i164_24_2 < a0.Length)
        {
          r = r * 17 + (int)a2[a2.Length - i164_24_2 - 1];
          r = r * 31 + (int)a2[a2.Length - 1 - i164_21_1];
          if ((int)a2[i164_24_2] != i164_24_2) r ^= i164_24_2;
        }
      }
    }
    return r;
  }
  static void R164(int r) { seed = (uint)(164 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M164(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("164 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M165(ushort[] a0, byte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int i165_0_0 = -1;
    while (++i165_0_0 < Math.Min(m, 14))
    {
      a0[a0.Length - i165_0_0 - 1] = unchecked((ushort)(r + i165_0_0));
      a1[i165_0_0] = unchecked((byte)(r + i165_0_0));
      r = r * 31 + (int)a1[a1.Length - 1 - i165_0_0];
    }
    r += (int)a0[a0.Length - 1 - (n & 7)];
    int i165_8_0 = -1;
    while (++i165_8_0 < 12)
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i165_8_0];
      c = c.Next;
    }
    return r;
  }
  static void R165(int r) { seed = (uint)(165 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M165(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("165 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M166(sbyte[] a0, long[] a1, ushort[] a2, ushort[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[0 & 7];
    int ui166_1_0 = (n & 15);
    for (int i166_1_0 = 2; i166_1_0 < ui166_1_0; i166_1_0 += 1)
    {
      a1[a1.Length - i166_1_0 - 1] = unchecked((long)(r + i166_1_0));
      n ^= 1;
      r = r * 31 + (int)a3[i166_1_0];
      for (int i166_7_1 = Math.Min(a0.Length, n) - 1; i166_7_1 >= 0; i166_7_1 -= 1)
      {
        r = r * 13 + (int)a2[i166_7_1];
        for (int i166_10_2 = 1; i166_10_2 < n; i166_10_2 += 1)
        {
          if ((int)a2[a2.Length - 2 - i166_10_2] > i166_7_1) r += 5;
          r = r * 31 + (int)a2[a2.Length - 2 - i166_10_2];
          r = r * 5 + (int)a0[a0.Length / 2 - i166_7_1 / 4];
        }
      }
    }
    return r;
  }
  static void R166(int r) { seed = (uint)(166 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (ushort)x); var a3 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M166(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("166 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M167(uint[] a0, sbyte[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i167_0_0 = 1; i167_0_0 < a1.Length; i167_0_0 += 2)
    {
      r = r * 13 + (int)a0[i167_0_0];
      int i167_3_1 = -1;
      while (++i167_3_1 < 12)
      {
        r = r * 17 + (int)a0[a0.Length - 1 - i167_3_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i167_0_0];
        r = r * 31 + (int)a0[a0.Length / 2 - i167_3_1 / 4];
        a1[(int)((uint)i167_0_0 / 2)] = unchecked((sbyte)(r + i167_0_0));
      }
    }
    int ui167_12_0 = Math.Min(m, 14);
    for (int i167_12_0 = 2; i167_12_0 < ui167_12_0; i167_12_0 += 1)
    {
      if ((int)a1[i167_12_0] != i167_12_0) continue;
      r ^= (int)a1[a1.Length - 1 - i167_12_0] + (int)a0[i167_12_0] * 3;
      for (int i167_17_1 = 1; i167_17_1 < Math.Min(a2.Length, m); i167_17_1 += 3)
      {
        r = r * 17 + (int)a1[a1.Length - 1];
        a0[(i167_17_1 + 1) & 15] += unchecked((uint)(i167_17_1 + 1));
        r = r * 31 + (int)a0[(int)((uint)i167_17_1 / 2)];
        a1[a1.Length / 2 - i167_17_1 / 4] += unchecked((sbyte)(i167_17_1 + 1));
      }
    }
    return r;
  }
  static void R167(int r) { seed = (uint)(167 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M167(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("167 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M168(int[] a0, int[] a1, long[] a2, int[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 1];
    int i168_1_0 = -1;
    while (++i168_1_0 < Math.Min(m, 15))
    {
      r = r * 31 + (int)a2[a2.Length - 1 - i168_1_0];
      r ^= (int)a3[a3.Length - 1 - i168_1_0] + (int)a2[a2.Length - 1 - i168_1_0] * 3;
      r = r * 31 + (int)a3[a3.Length - 1 - i168_1_0];
      for (int i168_7_1 = Math.Min(n, 15) - 1; i168_7_1 >= 0; i168_7_1 -= 3)
      {
        r = r * 13 + (int)a0[i168_7_1];
        for (int i168_10_2 = 0; i168_10_2 < a3.Length; i168_10_2 += 1)
        {
          a0[a0.Length - 2 - i168_10_2] += unchecked((int)(r + 1));
          r = r * 31 + (int)a0[a0.Length - 2 - i168_10_2];
          r += n;
        }
      }
    }
    r ^= a0.Length * 5;
    return r;
  }
  static void R168(int r) { seed = (uint)(168 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (long)x); var a3 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M168(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("168 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M169(ushort[] a0, long[] a1, sbyte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int i169_0_0 = -1;
    while (++i169_0_0 < Math.Min(n, 16))
    {
      r = r * 13 + (int)s[i169_0_0];
      r += a2.Length - i169_0_0;
      a2[a2.Length - 1 - i169_0_0] = unchecked((sbyte)(r + i169_0_0));
      for (int i169_6_1 = 0; i169_6_1 < Math.Min(a2.Length, n); i169_6_1 += 2)
      {
        r = r * 13 + (int)s[i169_6_1];
        for (int i169_9_2 = 0; i169_9_2 < Math.Min(a2.Length, m); i169_9_2 += 1)
        {
          r = r * 31 + (int)s[s.Length - 1 - i169_9_2];
        }
      }
    }
    return r;
  }
  static void R169(int r) { seed = (uint)(169 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M169(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("169 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M170(int[] a0, long[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i170_0_0 = 0; i170_0_0 < n; i170_0_0 += 1)
    {
      r = r * 5 + (int)a0[3];
      r = r * 5 + (int)a0[(3 + 1) & 15];
      r ^= (int)a0[a0.Length - 1 - i170_0_0] * 3 + (int)a0[a0.Length - 3 - 1];
    }
    r ^= a0.Length * 5;
    r += (int)a2[0];
    int ui170_8_0 = a0.Length;
    for (int i170_8_0 = 2; i170_8_0 < ui170_8_0; i170_8_0 += 3)
    {
      r = r * 31 + (int)a2[a2.Length - 1 - i170_8_0];
      n += 1;
      a0[a0.Length / 2 - i170_8_0 / 4] = unchecked((int)(r + i170_8_0));
      int i170_14_1 = -1;
      while (++i170_14_1 < Math.Min(n, 14))
      {
        a2[a2.Length - 2 - i170_14_1] += unchecked((long)(r + 1));
      }
    }
    r ^= a2.Length * 3;
    return r;
  }
  static void R170(int r) { seed = (uint)(170 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M170(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("170 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M171(ushort[] a0, uint[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    int ui171_0_0 = a2.Length;
    for (int i171_0_0 = 1; i171_0_0 < ui171_0_0; i171_0_0 += 1)
    {
      r = r * 13 + (int)a0[i171_0_0];
      a2[i171_0_0] = unchecked((int)(r + i171_0_0));
      r = r * 31 + (int)a1[i171_0_0 & 7];
      r = r * 31 + (int)a0[a0.Length - 1 - i171_0_0];
      for (int i171_7_1 = 2; i171_7_1 < 12; i171_7_1 += 1)
      {
        r = r * 13 + (int)a2[i171_7_1];
        int i171_10_2 = -1;
        while (++i171_10_2 < a2.Length)
        {
          r = r * 17 + (int)a0[(a0.Length - 1 - i171_10_2) & 15];
          c = c.Next;
        }
      }
    }
    r ^= a0.Length * 5;
    r += (int)a2[(a2.Length - 1 - 0) & 15];
    int ui171_20_0 = Math.Min(a0.Length, n);
    for (int i171_20_0 = 2; i171_20_0 < ui171_20_0; i171_20_0 += 2)
    {
      r = r * 31 + (int)a0[i171_20_0];
      r = r * 31 + (int)a1[(a1.Length - 1 - i171_20_0) & 15];
    }
    int i171_26_0 = -1;
    while (++i171_26_0 < a0.Length)
    {
      r = r * 13 + (int)a1[i171_26_0];
      r = r * 31 + (int)a1[a1.Length - 1 - i171_26_0];
      r = r * 31 + (int)a1[i171_26_0 & 7];
      r = r * 31 + (int)a1[a1.Length - 1 - i171_26_0];
      for (int i171_33_1 = 0; i171_33_1 < a2.Length; i171_33_1 += 1)
      {
        r = r * 31 + (int)a1[a1.Length - 1 - i171_33_1];
      }
    }
    return r;
  }
  static void R171(int r) { seed = (uint)(171 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (uint)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M171(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("171 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M172(int[] a0, sbyte[] a1, long[] a2, int[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    int ui172_0_0 = n;
    for (int i172_0_0 = 2; i172_0_0 < ui172_0_0; i172_0_0 += 1)
    {
      a1[a1.Length - 2 - i172_0_0] = unchecked((sbyte)(r));
      if ((int)a1[a1.Length - 2 - i172_0_0] > r) continue;
    }
    r ^= a1.Length * 3;
    for (int i172_7_0 = 2; i172_7_0 < n; i172_7_0 += 3)
    {
      r = r * 13 + (int)a1[i172_7_0];
      a2[a2.Length - 1 - i172_7_0] += unchecked((long)(i172_7_0 + 1));
      for (int i172_11_1 = Math.Min(m, 14) - 1; i172_11_1 >= 1; i172_11_1 -= 1)
      {
        r = r * 13 + (int)a2[i172_11_1];
        for (int i172_14_2 = 1; i172_14_2 < Math.Min(a2.Length, n); i172_14_2 += 1)
        {
          c = c.Next;
          r = r * 31 + (int)a1[a1.Length - 1 - i172_14_2];
          r = r * 31 + (int)a1[a1.Length - 1 - i172_14_2];
        }
      }
    }
    return r;
  }
  static void R172(int r) { seed = (uint)(172 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (long)x); var a3 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M172(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("172 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M173(sbyte[] a0, byte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int i173_0_0 = -1;
    while (++i173_0_0 < 12)
    {
      r = r * 13 + (int)a0[i173_0_0];
      r = r * 31 + (int)a1[a1.Length / 2 - i173_0_0 / 4];
      r = r * 31 + (int)a0[a0.Length - i173_0_0 - 1];
      a0[(int)((uint)i173_0_0 / 2)] = unchecked((sbyte)(r + i173_0_0));
      for (int i173_7_1 = 1; i173_7_1 < Math.Min(n, 14); i173_7_1 += 1)
      {
        a0[a0.Length - 1 - i173_7_1] += unchecked((sbyte)(r + 1));
        a0[a0.Length - 1 - i173_7_1] = unchecked((sbyte)(r));
        a0[a0.Length - 1 - i173_7_1] = unchecked((sbyte)(r));
      }
    }
    for (int i173_14_0 = Math.Min(n, 14) - 1; i173_14_0 >= 1; i173_14_0 -= 1)
    {
      r = r * 31 + (int)a1[i173_14_0];
      a0[(i173_14_0 + 5) & 15] = unchecked((sbyte)(r + i173_14_0));
      r = r * 31 + (int)a0[a0.Length - 1 - i173_14_0];
      for (int i173_19_1 = 0; i173_19_1 < Math.Min(n, 15); i173_19_1 += 3)
      {
        r = r * 13 + (int)a1[i173_19_1];
        for (int i173_22_2 = Math.Min(m, 16) - 1; i173_22_2 >= 0; i173_22_2 -= 1)
        {
          r = r * 5 + (int)a1[(int)((uint)i173_19_1 / 2)];
          a1[a1.Length - 1 - i173_22_2] += unchecked((byte)(r + 1));
          c = c.Next;
        }
      }
    }
    return r;
  }
  static void R173(int r) { seed = (uint)(173 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M173(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("173 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M174(int[] a0, byte[] a1, sbyte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 1 - (n & 7)];
    int ui174_1_0 = m;
    for (int i174_1_0 = 1; i174_1_0 < ui174_1_0; i174_1_0 += 1)
    {
      r = r * 13 + (int)a0[i174_1_0];
      for (int i174_5_1 = 0; i174_5_1 < n; i174_5_1 += 1)
      {
        r = r * 31 + (int)a0[a0.Length - 1 - i174_5_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i174_5_1];
      }
    }
    r ^= a0.Length * 5;
    r += (int)a1[a1.Length - 1 - (n & 7)];
    int i174_13_0 = -1;
    while (++i174_13_0 < c.A.Length)
    {
      r = r * 13 + (int)a1[i174_13_0];
      r ^= (int)a2[a2.Length - 1 - i174_13_0] + (int)a1[(i174_13_0 + 5) & 15] * 7;
      r += a1.Length - i174_13_0;
      for (int i174_19_1 = 1; i174_19_1 < s.Length; i174_19_1 += 2)
      {
        r = r * 31 + (int)a1[a1.Length - 2 - i174_19_1];
      }
    }
    r ^= a1.Length * 5;
    return r;
  }
  static void R174(int r) { seed = (uint)(174 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M174(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("174 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M175(uint[] a0, short[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int ui175_0_0 = a0.Length;
    for (int i175_0_0 = 0; i175_0_0 < ui175_0_0; i175_0_0 += 2)
    {
      r = r * 31 + (int)a1[(i175_0_0 + 5) & 15];
      if ((int)a1[(i175_0_0 + 5) & 15] < r) r--;
      int i175_5_1 = -1;
      while (++i175_5_1 < 12)
      {
        r = r * 5 + (int)a1[a1.Length - 1 - i175_0_0];
        r = r * 31 + (int)a1[a1.Length - 1 - i175_5_1];
      }
    }
    r += (int)a1[a1.Length - 1 - 0];
    for (int i175_13_0 = a0.Length - 1; i175_13_0 >= 1; i175_13_0 -= 1)
    {
      a1[a1.Length - 1 - i175_13_0] += unchecked((short)(i175_13_0 + 1));
      r ^= (int)a1[a1.Length - 3] + (int)a0[a0.Length / 2 - i175_13_0 / 4] * 7;
      for (int i175_17_1 = 2; i175_17_1 < Math.Min(n, 15); i175_17_1 += 2)
      {
        r = r * 17 + (int)a1[(a1.Length - 1 - i175_17_1) & 15];
        a1[i175_13_0] = unchecked((short)(r + i175_13_0));
        a0[i175_13_0] += unchecked((uint)(i175_13_0 + 1));
        r = r * 31 + (int)a1[(a1.Length - 1 - i175_13_0) & 15];
      }
    }
    r ^= a1.Length * 3;
    return r;
  }
  static void R175(int r) { seed = (uint)(175 * 1000 + r); var a0 = Mk(r, x => (uint)x); var a1 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M175(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("175 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M176(byte[] a0, byte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[(3 + 1) & 15];
    for (int i176_1_0 = 2; i176_1_0 < Math.Min(m, 15); i176_1_0 += 2)
    {
      c = c.Next;
      r = r * 31 + (int)a0[i176_1_0];
      r = r * 31 + (int)s[(s.Length - 1 - i176_1_0) & 15];
      int i176_6_1 = -1;
      while (++i176_6_1 < Math.Min(m, 16))
      {
        r = r * 17 + (int)a0[a0.Length - 3];
        r = r * 31 + (int)a0[a0.Length - 1];
        r = r * 31 + (int)s[i176_1_0];
      }
    }
    int i176_14_0 = -1;
    while (++i176_14_0 < a1.Length)
    {
      r = r * 13 + (int)a0[i176_14_0];
      int i176_18_1 = -1;
      while (++i176_18_1 < Math.Min(n, 14))
      {
        r = r * 31 + (int)a1[a1.Length - 1 - i176_18_1];
        r ^= (int)a0[a0.Length - i176_14_0 - 1] + (int)s[i176_14_0] * 7;
        for (int i176_23_2 = 2; i176_23_2 < s.Length; i176_23_2 += 1)
        {
          c = c.Next;
          a0[a0.Length - 1 - i176_23_2] += unchecked((byte)(r + 1));
        }
      }
    }
    for (int i176_30_0 = 0; i176_30_0 < Math.Min(a0.Length, n); i176_30_0 += 2)
    {
      r = r * 13 + (int)s[i176_30_0];
      r += a0.Length - i176_30_0;
      r ^= (int)a1[(i176_30_0 + 5) & 15] + (int)s[s.Length - i176_30_0 - 1] * 3;
      r = r * 31 + (int)s[(i176_30_0 + 1) & 15];
      for (int i176_36_1 = a1.Length - 1; i176_36_1 >= 0; i176_36_1 -= 3)
      {
        r ^= (int)s[s.Length - 1 - i176_36_1] * 7 + (int)s[s.Length - i176_30_0 - 1];
      }
    }
    r ^= s.Length * 5;
    return r;
  }
  static void R176(int r) { seed = (uint)(176 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M176(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("176 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M177(int[] a0, uint[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i177_0_0 = n - 1; i177_0_0 >= 0; i177_0_0 -= 1)
    {
      r = r * 13 + (int)a0[i177_0_0];
      int i177_3_1 = -1;
      while (++i177_3_1 < Math.Min(a1.Length, m))
      {
        r ^= (int)a0[a0.Length - 1 - i177_3_1] * 7 + (int)a1[^(i177_0_0 + 1)];
        if ((int)a0[a0.Length - 1 - i177_3_1] == r) r += 5;
      }
    }
    for (int i177_10_0 = 0; i177_10_0 < Math.Min(n, 16); i177_10_0 += 1)
    {
      r = r * 13 + (int)a1[i177_10_0];
      int i177_13_1 = -1;
      while (++i177_13_1 < c.A.Length)
      {
        r = r * 31 + (int)a1[a1.Length - 2 - i177_13_1];
        r ^= (int)a1[a1.Length - 2 - i177_13_1] * 7 + (int)a0[a0.Length - 1 - i177_10_0];
        r = r * 31 + (int)a1[a1.Length - 2 - i177_13_1];
      }
    }
    int ui177_21_0 = a1.Length;
    for (int i177_21_0 = 0; i177_21_0 < ui177_21_0; i177_21_0 += 1)
    {
      r = r * 13 + (int)c.A[i177_21_0];
      a1[a1.Length - i177_21_0 - 1] += unchecked((uint)(i177_21_0 + 1));
      a0[(int)((uint)i177_21_0 / 2)] = unchecked((int)(r + i177_21_0));
      r = r * 31 + (int)c.A[c.A.Length - 1 - i177_21_0];
      int ui177_28_1 = m;
      for (int i177_28_1 = 0; i177_28_1 < ui177_28_1; i177_28_1 += 2)
      {
        r ^= (int)c.A[c.A.Length - 2 - i177_28_1] * 7 + (int)c.A[c.A.Length - 1 - i177_21_0];
      }
    }
    return r;
  }
  static void R177(int r) { seed = (uint)(177 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M177(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("177 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M178(short[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[(a1.Length - 1 - (n & 7)) & 15];
    for (int i178_1_0 = 0; i178_1_0 < a0.Length; i178_1_0 += 3)
    {
      r = r * 13 + (int)a1[i178_1_0];
      int i178_4_1 = -1;
      while (++i178_4_1 < a0.Length)
      {
        r = r * 5 + (int)s[i178_1_0];
        r = r * 31 + (int)a1[a1.Length - 2 - i178_4_1];
        r ^= (int)a1[a1.Length - 2 - i178_4_1] * 7 + (int)a1[a1.Length - i178_1_0 - 1];
      }
    }
    int ui178_12_0 = 12;
    for (int i178_12_0 = 0; i178_12_0 < ui178_12_0; i178_12_0 += 1)
    {
      r = r * 13 + (int)a1[i178_12_0];
      int i178_16_1 = -1;
      while (++i178_16_1 < m)
      {
        a1[a1.Length - 1 - i178_16_1] = unchecked((int)(r));
        r = r * 5 + (int)a0[i178_12_0];
      }
    }
    for (int i178_23_0 = 1; i178_23_0 < Math.Min(a0.Length, m); i178_23_0 += 1)
    {
      r = r * 13 + (int)a0[i178_23_0];
      a0[i178_23_0 & 7] += unchecked((short)(i178_23_0 + 1));
      n -= 1;
      for (int i178_28_1 = 2; i178_28_1 < (n & 15); i178_28_1 += 3)
      {
        r = r * 13 + (int)s[i178_28_1];
        for (int i178_31_2 = 2; i178_31_2 < Math.Min(a1.Length, n); i178_31_2 += 2)
        {
          r = r * 31 + (int)s[s.Length - 1 - i178_31_2];
          if ((int)s[s.Length - 1 - i178_31_2] == i178_28_1) r--;
          r = r * 31 + (int)s[s.Length - 1 - i178_31_2];
        }
      }
    }
    r ^= s.Length * 5;
    return r;
  }
  static void R178(int r) { seed = (uint)(178 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M178(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("178 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M179(long[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)c.A[(int)((uint)n & 7 / 2)];
    for (int i179_1_0 = 0; i179_1_0 < Math.Min(a1.Length, m); i179_1_0 += 2)
    {
      r = r * 13 + (int)c.A[i179_1_0];
      for (int i179_4_1 = Math.Min(n, 14) - 1; i179_4_1 >= 0; i179_4_1 -= 1)
      {
        r = r * 13 + (int)a1[i179_4_1];
        a0[a0.Length - 1 - i179_4_1] += unchecked((long)(i179_4_1 + 1));
        if ((int)c.A[c.A.Length - i179_1_0 - 1] < r) continue;
        int i179_9_2 = -1;
        while (++i179_9_2 < Math.Min(n, 16))
        {
          r = r * 31 + (int)c.A[c.A.Length - 1 - i179_9_2];
          r ^= (int)c.A[c.A.Length - 1 - i179_9_2] * 7 + (int)a1[a1.Length - 1];
        }
      }
    }
    return r;
  }
  static void R179(int r) { seed = (uint)(179 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M179(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("179 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M180(byte[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i180_0_0 = a0.Length - 1; i180_0_0 >= 0; i180_0_0 -= 1)
    {
      r = r * 5 + (int)s[s.Length - (n & 7) - 1];
      r = r * 31 + (int)s[s.Length - 1 - i180_0_0];
    }
    r ^= s.Length * 5;
    r += (int)a0[n & 7 & 7];
    int i180_7_0 = -1;
    while (++i180_7_0 < a1.Length)
    {
      r = r * 13 + (int)s[i180_7_0];
      int i180_11_1 = -1;
      while (++i180_11_1 < a1.Length)
      {
        if ((int)a0[a0.Length - 1 - i180_11_1] > i180_7_0) continue;
        r ^= (int)a0[a0.Length - 1 - i180_11_1] * 7 + (int)a1[i180_7_0 & 3];
      }
    }
    r ^= a0.Length * 3;
    for (int i180_19_0 = Math.Min(a0.Length, m) - 1; i180_19_0 >= 1; i180_19_0 -= 2)
    {
      r = r * 13 + (int)s[i180_19_0];
      for (int i180_22_1 = 1; i180_22_1 < Math.Min(a0.Length, m); i180_22_1 += 1)
      {
        r = r * 5 + (int)s[s.Length - 1 - i180_19_0];
        r = r * 31 + (int)s[s.Length - 2 - i180_22_1];
      }
    }
    r ^= s.Length * 5;
    return r;
  }
  static void R180(int r) { seed = (uint)(180 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M180(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("180 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M181(long[] a0, int[] a1, int[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[n & 7];
    for (int i181_1_0 = 1; i181_1_0 < a2.Length; i181_1_0 += 1)
    {
      r ^= (int)a0[a0.Length / 2 - i181_1_0 / 4] + (int)a0[a0.Length - 1 - i181_1_0 / 2] * 3;
      r ^= (int)a1[i181_1_0] + (int)a0[i181_1_0] * 7;
      for (int i181_5_1 = 0; i181_5_1 < Math.Min(c.A.Length, m); i181_5_1 += 2)
      {
        r = r * 17 + (int)a0[a0.Length / 2 - i181_5_1 / 4];
        r = r * 31 + (int)a2[a2.Length - 1 - i181_5_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i181_5_1];
      }
    }
    return r;
  }
  static void R181(int r) { seed = (uint)(181 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M181(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("181 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M182(ushort[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int ui182_0_0 = Math.Min(m, 16);
    for (int i182_0_0 = 2; i182_0_0 < ui182_0_0; i182_0_0 += 1)
    {
      r = r * 13 + (int)a0[i182_0_0];
      for (int i182_4_1 = 0; i182_4_1 < Math.Min(a1.Length, m); i182_4_1 += 1)
      {
        r ^= (int)a0[a0.Length - 1 - i182_4_1] * 7 + (int)s[i182_0_0];
        if ((int)a0[a0.Length - 1 - i182_4_1] < (int)a1[a1.Length - i182_0_0 - 1]) r += 5;
        a0[a0.Length - 1 - i182_4_1] = unchecked((ushort)(r));
      }
    }
    for (int i182_11_0 = 2; i182_11_0 < Math.Min(s.Length, m); i182_11_0 += 2)
    {
      r = r * 13 + (int)a1[i182_11_0];
      for (int i182_14_1 = 2; i182_14_1 < a0.Length; i182_14_1 += 1)
      {
        c = c.Next;
        r = r * 31 + (int)a0[i182_11_0];
        for (int i182_18_2 = 2; i182_18_2 < Math.Min(s.Length, n); i182_18_2 += 1)
        {
          if ((int)a1[a1.Length - 2 - i182_18_2] != (int)a1[a1.Length - 1 - i182_14_1 / 2]) continue;
          r += n;
          r += n;
        }
      }
    }
    return r;
  }
  static void R182(int r) { seed = (uint)(182 * 1000 + r); var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M182(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("182 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M183(long[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int i183_0_0 = -1;
    while (++i183_0_0 < a1.Length)
    {
      r = r * 13 + (int)a0[i183_0_0];
      for (int i183_4_1 = 1; i183_4_1 < a1.Length; i183_4_1 += 2)
      {
        r = r * 13 + (int)a1[i183_4_1];
        for (int i183_7_2 = 2; i183_7_2 < Math.Min(a1.Length, n); i183_7_2 += 1)
        {
          r = r * 17 + (int)a0[a0.Length - 1 - i183_7_2];
          r += a0.Length - i183_4_1;
        }
      }
    }
    r += (int)a1[(int)((uint)n & 7 / 2)];
    int i183_15_0 = -1;
    while (++i183_15_0 < n)
    {
      a0[^(i183_15_0 + 1)] = unchecked((long)(r + i183_15_0));
      r = r * 31 + (int)a1[(i183_15_0 + 2) & 15];
      r ^= (int)a0[(a0.Length - 1 - i183_15_0) & 15] + (int)a1[a1.Length - 1 - i183_15_0] * 7;
      int i183_21_1 = -1;
      while (++i183_21_1 < 12)
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i183_21_1];
        a1[a1.Length / 2 - i183_15_0 / 4] += unchecked((long)(i183_15_0 + 1));
      }
    }
    return r;
  }
  static void R183(int r) { seed = (uint)(183 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M183(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("183 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M184(byte[] a0, byte[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a1[n & 7 & 7];
    int ui184_1_0 = Math.Min(n, 15);
    for (int i184_1_0 = 2; i184_1_0 < ui184_1_0; i184_1_0 += 2)
    {
      r = r * 13 + (int)a0[i184_1_0];
      r ^= (int)a1[a1.Length - 1 - i184_1_0] + (int)a1[i184_1_0] * 7;
      r ^= (int)a1[a1.Length - 1 - i184_1_0] + (int)a0[a0.Length - 1 - i184_1_0] * 7;
      r = r * 31 + (int)a1[a1.Length - 1 - i184_1_0];
      int i184_8_1 = -1;
      while (++i184_8_1 < Math.Min(a0.Length, m))
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i184_8_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i184_1_0];
      }
    }
    for (int i184_15_0 = 0; i184_15_0 < a0.Length; i184_15_0 += 3)
    {
      r = r * 13 + (int)a0[i184_15_0];
      r ^= (int)a1[a1.Length - 1 - i184_15_0] + (int)a1[a1.Length - 1 - i184_15_0] * 7;
      r ^= (int)a0[a0.Length - 1 - i184_15_0 / 2] + (int)a0[i184_15_0 & 3] * 3;
      r += a1.Length - i184_15_0;
      for (int i184_21_1 = 1; i184_21_1 < a0.Length; i184_21_1 += 2)
      {
        r += n;
        a1[a1.Length - 1 - i184_21_1] = unchecked((byte)(r));
      }
    }
    for (int i184_27_0 = 0; i184_27_0 < (n & 15); i184_27_0 += 1)
    {
      r ^= (int)a1[a1.Length - 1 - i184_27_0] * 7 + (int)a0[(n & 7) & 7];
    }
    return r;
  }
  static void R184(int r) { seed = (uint)(184 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M184(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("184 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M185(int[] a0, uint[] a1, byte[] a2, long[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[3];
    for (int i185_1_0 = 0; i185_1_0 < a2.Length; i185_1_0 += 2)
    {
      r = r * 31 + (int)a2[i185_1_0];
      int i185_4_1 = -1;
      while (++i185_4_1 < m)
      {
        if ((int)a0[a0.Length - 1 - i185_4_1] != i185_1_0) r += 5;
        a0[a0.Length - 1 - i185_4_1] = unchecked((int)(r));
      }
    }
    r += (int)a1[n & 7];
    for (int i185_12_0 = 0; i185_12_0 < m; i185_12_0 += 1)
    {
      r ^= (int)a0[i185_12_0 & 7] + (int)a3[a3.Length - i185_12_0 - 1] * 7;
      r += c.A.Length - i185_12_0;
      int i185_16_1 = -1;
      while (++i185_16_1 < Math.Min(n, 14))
      {
        r = r * 13 + (int)a1[i185_16_1];
        for (int i185_20_2 = 0; i185_20_2 < Math.Min(m, 14); i185_20_2 += 2)
        {
          r ^= (int)a1[a1.Length - 1 - i185_20_2] * 3 + (int)s[s.Length - 1 - i185_16_1];
        }
      }
    }
    r += (int)a2[a2.Length / 2 - 0 / 4];
    for (int i185_27_0 = 0; i185_27_0 < Math.Min(a1.Length, n); i185_27_0 += 2)
    {
      r = r * 31 + (int)a3[i185_27_0 & 7];
      r ^= (int)c.A[^(i185_27_0 + 1)] + (int)a2[a2.Length - 1 - i185_27_0] * 7;
      c = c.Next;
      for (int i185_32_1 = 2; i185_32_1 < Math.Min(n, 15); i185_32_1 += 1)
      {
        r = r * 13 + (int)a2[i185_32_1];
        a2[a2.Length - i185_27_0 - 1] = unchecked((byte)(r + i185_27_0));
        for (int i185_36_2 = Math.Min(m, 16) - 1; i185_36_2 >= 0; i185_36_2 -= 1)
        {
          a2[a2.Length - 1 - i185_36_2] += unchecked((byte)(r + 1));
          r = r * 5 + (int)s[(i185_32_1 + 1) & 15];
        }
      }
    }
    r ^= a2.Length * 5;
    return r;
  }
  static void R185(int r) { seed = (uint)(185 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (uint)x); var a2 = Mk(r, x => (byte)x); var a3 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M185(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("185 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M186(byte[] a0, int[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i186_0_0 = 1; i186_0_0 < a1.Length; i186_0_0 += 1)
    {
      r = r * 13 + (int)a0[i186_0_0];
      a0[a0.Length - 1 - i186_0_0] = unchecked((byte)(r + i186_0_0));
      r = r * 31 + (int)a1[a1.Length - 2];
      for (int i186_5_1 = Math.Min(a1.Length, n) - 1; i186_5_1 >= 2; i186_5_1 -= 3)
      {
        r = r * 31 + (int)a0[a0.Length - 2 - i186_5_1];
        c = c.Next;
        a0[a0.Length - 2 - i186_5_1] += unchecked((byte)(r + 1));
      }
    }
    int i186_12_0 = -1;
    while (++i186_12_0 < m)
    {
      r = r * 13 + (int)a1[i186_12_0];
      int ui186_16_1 = a0.Length;
      for (int i186_16_1 = 0; i186_16_1 < ui186_16_1; i186_16_1 += 3)
      {
        a1[a1.Length - 1 - i186_16_1] += unchecked((int)(r + 1));
      }
    }
    r ^= a1.Length * 3;
    return r;
  }
  static void R186(int r) { seed = (uint)(186 * 1000 + r); var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M186(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("186 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M187(short[] a0, uint[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i187_0_0 = Math.Min(n, 16) - 1; i187_0_0 >= 2; i187_0_0 -= 3)
    {
      r = r * 13 + (int)c.A[i187_0_0];
      int i187_3_1 = -1;
      while (++i187_3_1 < a0.Length)
      {
        r ^= (int)c.A[c.A.Length - 1 - i187_3_1] * 7 + (int)a0[i187_0_0];
        r = r * 31 + (int)c.A[c.A.Length - 1 - i187_3_1];
      }
    }
    r ^= c.A.Length * 3;
    int i187_11_0 = -1;
    while (++i187_11_0 < Math.Min(a0.Length, m))
    {
      r = r * 13 + (int)c.A[i187_11_0];
      int ui187_15_1 = 12;
      for (int i187_15_1 = 0; i187_15_1 < ui187_15_1; i187_15_1 += 3)
      {
        r = r * 5 + (int)c.A[(i187_11_0 + 2) & 15];
        r = r * 31 + (int)c.A[c.A.Length - 1 - i187_15_1];
      }
    }
    r ^= c.A.Length * 3;
    return r;
  }
  static void R187(int r) { seed = (uint)(187 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M187(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("187 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M188(sbyte[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[n & 7];
    int ui188_1_0 = Math.Min(n, 14);
    for (int i188_1_0 = 0; i188_1_0 < ui188_1_0; i188_1_0 += 1)
    {
      r ^= (int)a0[a0.Length - 1 - i188_1_0] * 3 + (int)a1[(n & 7)];
      if ((int)a0[a0.Length - 1 - i188_1_0] < (int)a0[((n & 7) + 1) & 15]) r += 5;
    }
    return r;
  }
  static void R188(int r) { seed = (uint)(188 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M188(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("188 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M189(long[] a0, int[] a1, sbyte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[a2.Length - 1 - 0];
    int ui189_1_0 = a1.Length;
    for (int i189_1_0 = 2; i189_1_0 < ui189_1_0; i189_1_0 += 2)
    {
      r = r * 31 + (int)a2[(i189_1_0 + 5) & 15];
      for (int i189_5_1 = 1; i189_5_1 < Math.Min(m, 14); i189_5_1 += 3)
      {
        a1[a1.Length - 1 - i189_5_1] = unchecked((int)(r + i189_5_1));
        for (int i189_8_2 = 1; i189_8_2 < Math.Min(n, 15); i189_8_2 += 1)
        {
          r = r * 17 + (int)a2[a2.Length - 1 - i189_8_2];
          a0[i189_5_1] += unchecked((long)(i189_5_1 + 1));
        }
      }
    }
    r ^= a2.Length * 5;
    int ui189_16_0 = Math.Min(m, 15);
    for (int i189_16_0 = 1; i189_16_0 < ui189_16_0; i189_16_0 += 1)
    {
      r = r * 13 + (int)a1[i189_16_0];
      for (int i189_20_1 = 0; i189_20_1 < s.Length; i189_20_1 += 2)
      {
        r ^= (int)a1[a1.Length - 2 - i189_20_1] * 7 + (int)s[s.Length - 1 - i189_16_0];
      }
    }
    r ^= a1.Length * 3;
    return r;
  }
  static void R189(int r) { seed = (uint)(189 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M189(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("189 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M190(sbyte[] a0, sbyte[] a1, long[] a2, int[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    int ui190_0_0 = m;
    for (int i190_0_0 = 0; i190_0_0 < ui190_0_0; i190_0_0 += 2)
    {
      if ((int)c.A[c.A.Length - i190_0_0 - 1] < i190_0_0) continue;
      a3[a3.Length - 1 - i190_0_0] = unchecked((int)(r + i190_0_0));
      if ((int)a3[(i190_0_0 + 1) & 15] != i190_0_0) continue;
      for (int i190_6_1 = 0; i190_6_1 < c.A.Length; i190_6_1 += 1)
      {
        r = r * 17 + (int)a1[a1.Length - i190_6_1 - 1];
        a3[a3.Length - 1 - i190_0_0] += unchecked((int)(i190_0_0 + 1));
        r += a1.Length - i190_6_1;
      }
    }
    for (int i190_13_0 = 2; i190_13_0 < Math.Min(n, 16); i190_13_0 += 2)
    {
      r ^= (int)a1[a1.Length - 1 - i190_13_0] + (int)c.A[c.A.Length - 1 - i190_13_0 / 2] * 3;
      for (int i190_16_1 = 0; i190_16_1 < Math.Min(c.A.Length, m); i190_16_1 += 2)
      {
        r = r * 13 + (int)a3[i190_16_1];
        for (int i190_19_2 = 2; i190_19_2 < 12; i190_19_2 += 1)
        {
          r = r * 31 + (int)a3[a3.Length - 1 - i190_19_2];
        }
      }
    }
    return r;
  }
  static void R190(int r) { seed = (uint)(190 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (long)x); var a3 = Mk(r, x => (int)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M190(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("190 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M191(sbyte[] a0, uint[] a1, sbyte[] a2, sbyte[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i191_0_0 = 0; i191_0_0 < Math.Min(n, 16); i191_0_0 += 2)
    {
      r += a3.Length - i191_0_0;
      r = r * 31 + (int)a2[i191_0_0];
      n -= 1;
      int ui191_5_1 = Math.Min(m, 15);
      for (int i191_5_1 = 0; i191_5_1 < ui191_5_1; i191_5_1 += 1)
      {
        r = r * 17 + (int)a1[a1.Length - 1 - i191_5_1];
        c = c.Next;
        r = r * 31 + (int)a2[i191_5_1];
      }
    }
    r ^= a1.Length * 5;
    r += (int)a0[0];
    int i191_15_0 = -1;
    while (++i191_15_0 < Math.Min(m, 16))
    {
      a2[a2.Length - 1 - i191_15_0] = unchecked((sbyte)(r + i191_15_0));
    }
    return r;
  }
  static void R191(int r) { seed = (uint)(191 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (uint)x); var a2 = Mk(r, x => (sbyte)x); var a3 = Mk(r, x => (sbyte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M191(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("191 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M192(long[] a0, long[] a1, long[] a2, ushort[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a2[a2.Length - 1 - (n & 7)];
    for (int i192_1_0 = 2; i192_1_0 < Math.Min(n, 15); i192_1_0 += 1)
    {
      r ^= (int)a2[a2.Length - 1 - i192_1_0] + (int)a3[a3.Length / 2 - i192_1_0 / 4] * 7;
      a2[i192_1_0] = unchecked((long)(r + i192_1_0));
    }
    int ui192_6_0 = a1.Length;
    for (int i192_6_0 = 0; i192_6_0 < ui192_6_0; i192_6_0 += 3)
    {
      r = r * 13 + (int)a2[i192_6_0];
      int i192_10_1 = -1;
      while (++i192_10_1 < a0.Length)
      {
        r ^= (int)a2[a2.Length - 1 - i192_10_1] * 3 + (int)a1[a1.Length - 1 - i192_6_0];
        r ^= (int)a2[a2.Length - 1 - i192_10_1] * 7 + (int)a1[a1.Length - 1 - i192_6_0];
        r = r * 31 + (int)a2[a2.Length - 1 - i192_10_1];
      }
    }
    for (int i192_18_0 = a3.Length - 1; i192_18_0 >= 1; i192_18_0 -= 1)
    {
      r = r * 13 + (int)a2[i192_18_0];
      r ^= (int)a2[i192_18_0] + (int)a2[(i192_18_0 + 2) & 15] * 3;
      r = r * 31 + (int)a3[(a3.Length - 1 - i192_18_0) & 15];
      for (int i192_23_1 = a3.Length - 1; i192_23_1 >= 1; i192_23_1 -= 1)
      {
        r += n;
        r = r * 31 + (int)a2[a2.Length - 1 - i192_23_1];
      }
    }
    return r;
  }
  static void R192(int r) { seed = (uint)(192 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (long)x); var a3 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M192(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("192 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M193(short[] a0, short[] a1, uint[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i193_0_0 = 1; i193_0_0 < Math.Min(a2.Length, m); i193_0_0 += 1)
    {
      r = r * 31 + (int)a1[i193_0_0];
      r ^= (int)a1[a1.Length - 1 - i193_0_0] + (int)a0[a0.Length - i193_0_0 - 1] * 7;
      int i193_4_1 = -1;
      while (++i193_4_1 < m)
      {
        r ^= (int)a1[a1.Length - 2 - i193_4_1] * 3 + (int)a0[(i193_0_0 + 5) & 15];
        a1[a1.Length - 2 - i193_4_1] = unchecked((short)(r));
        r ^= (int)a1[a1.Length - 2 - i193_4_1] * 7 + (int)a0[i193_0_0 & 3];
      }
    }
    return r;
  }
  static void R193(int r) { seed = (uint)(193 * 1000 + r); var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (uint)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M193(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("193 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M194(sbyte[] a0, ushort[] a1, byte[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i194_0_0 = 0; i194_0_0 < Math.Min(a2.Length, m); i194_0_0 += 2)
    {
      r = r * 31 + (int)a0[i194_0_0];
      r = r * 31 + (int)a1[a1.Length - 1 - i194_0_0];
    }
    return r;
  }
  static void R194(int r) { seed = (uint)(194 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => (byte)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M194(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("194 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M195(long[] a0, long[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    r += (int)a0[a0.Length - 1 - 0 / 2];
    for (int i195_1_0 = a1.Length - 1; i195_1_0 >= 0; i195_1_0 -= 1)
    {
      r = r * 13 + (int)a0[i195_1_0];
      r = r * 31 + (int)a0[i195_1_0];
      r += a0.Length - i195_1_0;
      r += a0.Length - i195_1_0;
      for (int i195_7_1 = 0; i195_7_1 < Math.Min(c.A.Length, n); i195_7_1 += 1)
      {
        if ((int)a0[a0.Length - 1 - i195_7_1] > i195_1_0) r--;
        r = r * 31 + (int)a0[a0.Length - 1 - i195_7_1];
      }
    }
    r ^= a0.Length * 5;
    for (int i195_14_0 = 0; i195_14_0 < Math.Min(n, 14); i195_14_0 += 1)
    {
      r = r * 13 + (int)a0[i195_14_0];
      for (int i195_17_1 = 0; i195_17_1 < Math.Min(c.A.Length, m); i195_17_1 += 1)
      {
        r = r * 17 + (int)a2[a2.Length - 1 - i195_17_1];
        a0[(i195_14_0 + 1) & 15] += unchecked((long)(i195_14_0 + 1));
        r = r * 31 + (int)s[s.Length - 1 - i195_17_1];
      }
    }
    r ^= a2.Length * 3;
    int i195_25_0 = -1;
    while (++i195_25_0 < a0.Length)
    {
      r = r * 13 + (int)s[i195_25_0];
      for (int i195_29_1 = 0; i195_29_1 < Math.Min(n, 16); i195_29_1 += 1)
      {
        if ((int)s[s.Length - 1 - i195_29_1] < r) r += 5;
      }
    }
    return r;
  }
  static void R195(int r) { seed = (uint)(195 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (long)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M195(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("195 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M196(int[] a0, int[] a1, long[] a2, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i196_0_0 = 0; i196_0_0 < 12; i196_0_0 += 1)
    {
      r ^= (int)a1[(int)((uint)i196_0_0 / 2)] + (int)a2[a2.Length - 1 - i196_0_0 / 2] * 3;
      r += a2.Length - i196_0_0;
    }
    r ^= a0.Length * 3;
    int ui196_6_0 = a1.Length;
    for (int i196_6_0 = 1; i196_6_0 < ui196_6_0; i196_6_0 += 3)
    {
      r = r * 13 + (int)a0[i196_6_0];
      a1[(int)((uint)i196_6_0 / 2)] = unchecked((int)(r + i196_6_0));
      r ^= (int)a0[i196_6_0 & 3] + (int)a1[a1.Length - 1 - i196_6_0] * 3;
      r = r * 31 + (int)a1[a1.Length - 1 - i196_6_0];
      for (int i196_13_1 = Math.Min(n, 15) - 1; i196_13_1 >= 0; i196_13_1 -= 1)
      {
        r = r * 13 + (int)a0[i196_13_1];
        r = r * 31 + (int)a0[^(i196_6_0 + 1)];
        r = r * 31 + (int)a1[(a1.Length - 1 - i196_6_0) & 15];
        int i196_18_2 = -1;
        while (++i196_18_2 < a1.Length)
        {
          r = r * 17 + (int)a0[a0.Length - 1 - i196_18_2];
          r = r * 31 + (int)a0[a0.Length - 1 - i196_13_1];
          r = r * 31 + (int)a1[(i196_18_2 + 1) & 15];
          r = r * 31 + (int)a2[(int)((uint)i196_18_2 / 2)];
        }
      }
    }
    return r;
  }
  static void R196(int r) { seed = (uint)(196 * 1000 + r); var a0 = Mk(r, x => (int)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M196(a0, a1, a2, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("196 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M197(sbyte[] a0, long[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    for (int i197_0_0 = 0; i197_0_0 < a0.Length; i197_0_0 += 1)
    {
      r = r * 13 + (int)a1[i197_0_0];
      for (int i197_3_1 = 0; i197_3_1 < a0.Length; i197_3_1 += 3)
      {
        c = c.Next;
        r = r * 31 + (int)a1[a1.Length - 1 - i197_3_1];
      }
    }
    r += (int)a0[a0.Length - 1 - 0];
    for (int i197_10_0 = a1.Length - 1; i197_10_0 >= 2; i197_10_0 -= 1)
    {
      r = r * 13 + (int)a0[i197_10_0];
      for (int i197_13_1 = 1; i197_13_1 < m; i197_13_1 += 1)
      {
        r = r * 17 + (int)a0[a0.Length - 1 - i197_13_1];
        r = r * 31 + (int)a0[a0.Length - 1 - i197_10_0];
        r ^= (int)a0[a0.Length - 1 - i197_10_0] + (int)a0[a0.Length / 2 - i197_10_0 / 4] * 7;
        a1[a1.Length - 1 - i197_13_1] = unchecked((long)(r + i197_13_1));
      }
    }
    r ^= a0.Length * 5;
    return r;
  }
  static void R197(int r) { seed = (uint)(197 * 1000 + r); var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (long)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M197(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("197 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M198(long[] a0, short[] a1, string s, C c, int n, int m)
  {
    int r = 1;
    int i198_0_0 = -1;
    while (++i198_0_0 < Math.Min(m, 16))
    {
      r = r * 31 + (int)a0[a0.Length - 1 - i198_0_0];
      r = r * 31 + (int)a0[a0.Length - 1 - i198_0_0];
      r = r * 31 + (int)a0[i198_0_0];
    }
    for (int i198_7_0 = 1; i198_7_0 < Math.Min(a0.Length, m); i198_7_0 += 1)
    {
      r = r * 13 + (int)a1[i198_7_0];
      r = r * 31 + (int)a1[i198_7_0];
      r = r * 31 + (int)a0[a0.Length / 2 - i198_7_0 / 4];
      int ui198_12_1 = Math.Min(m, 15);
      for (int i198_12_1 = 1; i198_12_1 < ui198_12_1; i198_12_1 += 2)
      {
        r ^= (int)a1[a1.Length - 1 - i198_12_1] * 7 + (int)a1[(int)((uint)i198_7_0 / 2)];
      }
    }
    return r;
  }
  static void R198(int r) { seed = (uint)(198 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (short)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M198(a0, a1, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("198 " + r + " " + res + " " + (H(a0) ^ H(a1))); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M199(long[] a0, int[] a1, short[] a2, ushort[] a3, string s, C c, int n, int m)
  {
    int r = 1;
    int ui199_0_0 = Math.Min(m, 15);
    for (int i199_0_0 = 1; i199_0_0 < ui199_0_0; i199_0_0 += 3)
    {
      r = r * 13 + (int)a3[i199_0_0];
      for (int i199_4_1 = Math.Min(a0.Length, m) - 1; i199_4_1 >= 1; i199_4_1 -= 2)
      {
        r = r * 5 + (int)a2[^(i199_0_0 + 1)];
        r = r * 31 + (int)a3[a3.Length - 1 - i199_4_1];
      }
    }
    return r;
  }
  static void R199(int r) { seed = (uint)(199 * 1000 + r); var a0 = Mk(r, x => (long)x); var a1 = Mk(r, x => (int)x); var a2 = Mk(r, x => (short)x); var a3 = Mk(r, x => (ushort)x); var s = new string(Mk(r, x => (char)(x & 1023))); var c = MkC(r); c.Next = MkC(r); c.Next.Next = c; int n = Rn(16), m = Rn(16); string res;
    try { res = M199(a0, a1, a2, a3, s, c, n, m).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    Console.WriteLine("199 " + r + " " + res + " " + (H(a0) ^ H(a1) ^ H(a2) ^ H(a3))); }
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
    if (only < 0 || only == 100) R100(r);
    if (only < 0 || only == 101) R101(r);
    if (only < 0 || only == 102) R102(r);
    if (only < 0 || only == 103) R103(r);
    if (only < 0 || only == 104) R104(r);
    if (only < 0 || only == 105) R105(r);
    if (only < 0 || only == 106) R106(r);
    if (only < 0 || only == 107) R107(r);
    if (only < 0 || only == 108) R108(r);
    if (only < 0 || only == 109) R109(r);
    if (only < 0 || only == 110) R110(r);
    if (only < 0 || only == 111) R111(r);
    if (only < 0 || only == 112) R112(r);
    if (only < 0 || only == 113) R113(r);
    if (only < 0 || only == 114) R114(r);
    if (only < 0 || only == 115) R115(r);
    if (only < 0 || only == 116) R116(r);
    if (only < 0 || only == 117) R117(r);
    if (only < 0 || only == 118) R118(r);
    if (only < 0 || only == 119) R119(r);
    if (only < 0 || only == 120) R120(r);
    if (only < 0 || only == 121) R121(r);
    if (only < 0 || only == 122) R122(r);
    if (only < 0 || only == 123) R123(r);
    if (only < 0 || only == 124) R124(r);
    if (only < 0 || only == 125) R125(r);
    if (only < 0 || only == 126) R126(r);
    if (only < 0 || only == 127) R127(r);
    if (only < 0 || only == 128) R128(r);
    if (only < 0 || only == 129) R129(r);
    if (only < 0 || only == 130) R130(r);
    if (only < 0 || only == 131) R131(r);
    if (only < 0 || only == 132) R132(r);
    if (only < 0 || only == 133) R133(r);
    if (only < 0 || only == 134) R134(r);
    if (only < 0 || only == 135) R135(r);
    if (only < 0 || only == 136) R136(r);
    if (only < 0 || only == 137) R137(r);
    if (only < 0 || only == 138) R138(r);
    if (only < 0 || only == 139) R139(r);
    if (only < 0 || only == 140) R140(r);
    if (only < 0 || only == 141) R141(r);
    if (only < 0 || only == 142) R142(r);
    if (only < 0 || only == 143) R143(r);
    if (only < 0 || only == 144) R144(r);
    if (only < 0 || only == 145) R145(r);
    if (only < 0 || only == 146) R146(r);
    if (only < 0 || only == 147) R147(r);
    if (only < 0 || only == 148) R148(r);
    if (only < 0 || only == 149) R149(r);
    if (only < 0 || only == 150) R150(r);
    if (only < 0 || only == 151) R151(r);
    if (only < 0 || only == 152) R152(r);
    if (only < 0 || only == 153) R153(r);
    if (only < 0 || only == 154) R154(r);
    if (only < 0 || only == 155) R155(r);
    if (only < 0 || only == 156) R156(r);
    if (only < 0 || only == 157) R157(r);
    if (only < 0 || only == 158) R158(r);
    if (only < 0 || only == 159) R159(r);
    if (only < 0 || only == 160) R160(r);
    if (only < 0 || only == 161) R161(r);
    if (only < 0 || only == 162) R162(r);
    if (only < 0 || only == 163) R163(r);
    if (only < 0 || only == 164) R164(r);
    if (only < 0 || only == 165) R165(r);
    if (only < 0 || only == 166) R166(r);
    if (only < 0 || only == 167) R167(r);
    if (only < 0 || only == 168) R168(r);
    if (only < 0 || only == 169) R169(r);
    if (only < 0 || only == 170) R170(r);
    if (only < 0 || only == 171) R171(r);
    if (only < 0 || only == 172) R172(r);
    if (only < 0 || only == 173) R173(r);
    if (only < 0 || only == 174) R174(r);
    if (only < 0 || only == 175) R175(r);
    if (only < 0 || only == 176) R176(r);
    if (only < 0 || only == 177) R177(r);
    if (only < 0 || only == 178) R178(r);
    if (only < 0 || only == 179) R179(r);
    if (only < 0 || only == 180) R180(r);
    if (only < 0 || only == 181) R181(r);
    if (only < 0 || only == 182) R182(r);
    if (only < 0 || only == 183) R183(r);
    if (only < 0 || only == 184) R184(r);
    if (only < 0 || only == 185) R185(r);
    if (only < 0 || only == 186) R186(r);
    if (only < 0 || only == 187) R187(r);
    if (only < 0 || only == 188) R188(r);
    if (only < 0 || only == 189) R189(r);
    if (only < 0 || only == 190) R190(r);
    if (only < 0 || only == 191) R191(r);
    if (only < 0 || only == 192) R192(r);
    if (only < 0 || only == 193) R193(r);
    if (only < 0 || only == 194) R194(r);
    if (only < 0 || only == 195) R195(r);
    if (only < 0 || only == 196) R196(r);
    if (only < 0 || only == 197) R197(r);
    if (only < 0 || only == 198) R198(r);
    if (only < 0 || only == 199) R199(r);
  } return 100; }
}