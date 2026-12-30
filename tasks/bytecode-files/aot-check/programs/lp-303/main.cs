using System; using System.Runtime.CompilerServices; using System.Threading.Tasks; using System.Collections.Generic;
#pragma warning disable
public struct S { public int A; public long B; public byte C; }
public class C { public int[] A; public S[] B; public string Str; public byte[] By; public double[] D; public C Next; public int F; }
public static class P {
  static int[] SA; static long[] SL; static int SI; static readonly int[] RO = { 3, 1, 4, 1, 5, 9, 2, 6, 5, 3, 5, 8, 9, 7, 9, 3 };
  [MethodImpl(MethodImplOptions.NoInlining)] static int H1(int x) { SI += x; return x ^ 5; }
  static int H2(int x) => x + SI;
  [MethodImpl(MethodImplOptions.NoInlining)] static void Mix(C c) { if ((SI & 3) == 1) c.A = SA; else c.F++; if ((c.F & 255) == 3) c.By = null; if (GCNow) GC.Collect(0); }
  static async Task<int> Y1(int x) { await Task.Yield(); return x + 1; }
  static async Task<int> Y2(int x) => x - 1;
  static async Task Y3(C c) { if ((c.F & 1) == 0) await Task.Yield(); c.F++; }
  static bool GCNow;
  static ulong h; static void Add(long x) { h = (h ^ (ulong)x) * 1099511628211; h ^= h >> 29; }
  static void AddA(Array a) { if (a == null) { Add(-77); return; } Add(a.Length); foreach (object o in a) AddO(o); }
  static void AddO(object o) { switch (o) { case null: Add(-5); break; case int i: Add(i); break; case byte i: Add(i); break; case sbyte i: Add(i); break; case short i: Add(i); break; case ushort i: Add(i); break; case uint i: Add(i); break; case long i: Add(i); break;
    case double d: Add(double.IsNaN(d) ? 99 : BitConverter.DoubleToInt64Bits(d)); break; case S s: Add(s.A); Add(s.B); Add(s.C); break; case string s: Add(s.Length); foreach (char x in s) Add(x); break; case Array a: AddA(a); break; case C c: Add(c.F); break; default: Add(1); break; } }
  static void AddC(C c, int d) { for (; d > 0; d--, c = c.Next) { Add(c.F); AddA(c.A); AddA(c.B); AddA(c.By); AddA(c.D); AddO(c.Str); } }
  static uint seed; static int Rn(int n) { seed = seed * 1664525 + 1013904223; return (int)((seed >> 8) % (uint)n); }
  static int Len(int r) { if (r % 3 != 0) return Rn(150) == 0 ? 15 : 16; int k = Rn(12); return k == 0 ? 0 : k == 1 ? 1 : Rn(14) + 1; }
  static T[] Mk<T>(int r, Func<int, T> f) { if (Rn(25) == 0 && r % 3 == 0) return null; var a = new T[Len(r)]; for (int i = 0; i < a.Length; i++) a[i] = f(Rn(i % 3 == 0 ? 1000000 : 9)); return a; }
  static C MkC(int r) => new C { A = Mk(r, x => x), B = Mk(r, x => new S { A = x, B = x * 5L, C = (byte)x }), By = Mk(r, x => (byte)x), D = Mk(r, x => x / 2.0), Str = r % 3 != 0 ? "hello world, abc" : Rn(20) == 0 ? null : "hello world, abc".Substring(Rn(5)), F = Rn(50) };
  static Task<int> T(int x) => Task.FromResult(x);
  static async Task<int> Main(string[] args) { int rounds = args.Length > 0 ? int.Parse(args[0]) : 14; GCNow = args.Length > 1; int only = args.Length > 2 ? int.Parse(args[2]) : -1;
    for (int r = 0; r < rounds; r++) {
      if (only < 0 || only == 0) await R0(r);
      if (only < 0 || only == 1) await R1(r);
      if (only < 0 || only == 2) await R2(r);
      if (only < 0 || only == 3) await R3(r);
      if (only < 0 || only == 4) await R4(r);
      if (only < 0 || only == 5) await R5(r);
      if (only < 0 || only == 6) await R6(r);
      if (only < 0 || only == 7) await R7(r);
      if (only < 0 || only == 8) await R8(r);
      if (only < 0 || only == 9) await R9(r);
      if (only < 0 || only == 10) await R10(r);
      if (only < 0 || only == 11) await R11(r);
      if (only < 0 || only == 12) await R12(r);
      if (only < 0 || only == 13) await R13(r);
      if (only < 0 || only == 14) await R14(r);
      if (only < 0 || only == 15) await R15(r);
      if (only < 0 || only == 16) await R16(r);
      if (only < 0 || only == 17) await R17(r);
      if (only < 0 || only == 18) await R18(r);
      if (only < 0 || only == 19) await R19(r);
      if (only < 0 || only == 20) await R20(r);
      if (only < 0 || only == 21) await R21(r);
      if (only < 0 || only == 22) await R22(r);
      if (only < 0 || only == 23) await R23(r);
      if (only < 0 || only == 24) await R24(r);
      if (only < 0 || only == 25) await R25(r);
      if (only < 0 || only == 26) await R26(r);
      if (only < 0 || only == 27) await R27(r);
      if (only < 0 || only == 28) await R28(r);
      if (only < 0 || only == 29) await R29(r);
      if (only < 0 || only == 30) await R30(r);
      if (only < 0 || only == 31) await R31(r);
      if (only < 0 || only == 32) await R32(r);
      if (only < 0 || only == 33) await R33(r);
      if (only < 0 || only == 34) await R34(r);
      if (only < 0 || only == 35) await R35(r);
      if (only < 0 || only == 36) await R36(r);
      if (only < 0 || only == 37) await R37(r);
      if (only < 0 || only == 38) await R38(r);
      if (only < 0 || only == 39) await R39(r);
    }
    return 100;
  }
  static async Task R0(int r) { seed = (uint)(0 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M0(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("0 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M0(string a0, byte[] a1, string[] a2, C c, int n, int m)
  {
    for (int i1 = 2; i1 < c.Str.Length; i1 += 3)
    {
      S v2 = c.B[i1]; v2.A += (int)unchecked((ushort)(c.B[i1].A)); c.B[i1] = v2; m ^= v2.A;
    }
    for (int i3 = 0, u3 = (n & 15); i3 < u3; i3++)
    {
      a2[(m) & 15] = "x";
      for (int i4 = 2; i4 < c.Str.Length - 1; i4 += 3)
      {
        for (int i5 = 0; i5 < a2.Length; i5 += 3)
        {
          {
            ref byte r6 = ref a1[i5];
            a1 = a1;
            r6 += unchecked((byte)(c.F)); m += (int)r6;
          }
        }
        a2 = a2;
      }
    }
    a0 = a0;
    for (int i7 = 1; i7 < (n & 15); i7 += 1)
    {
      string v8 = a0;
      for (int i9 = SL.Length - 1; i9 >= 0; i9--)
      {
        a2[(i9 + i9) & 15] = "x";
        S v10 = c.B[i7]; v10.A += a0[(i9 & 7)]; c.B[i7] = v10; m ^= v10.A;
      }
    }
    return m;
  }
  static async Task R1(int r) { seed = (uint)(1 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x / 4.0); var a1 = Mk(r, x => Mk(r, y => y + x)); var a2 = Mk(r, x => (sbyte)x); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M1(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("1 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M1(double[] a0, int[][] a1, sbyte[] a2, Span<int> a3, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < Math.Min(a3.Length, n) - 1)
    {
      foreach (var e2 in a3)
      {
        int v3 = e2;
        int i4 = 0; while (i4++ < Math.Min(n, 15) - 1)
        {
          string v5 = c.Str;
        }
      }
      long v6 = c.B[(n - 1) & 15].B;
      try
      {
        for (int i7 = 0; i7 < a0.Length - 1; i7 += 1)
        {
          Span<int> v8 = a3;
          m += a1[i7][i7 + 1];
          RO[(m + m) & 15] = -1;
        }
        if (m == a2.Length) return m + (int)v6;
        for (int i9 = 0, u9 = (n & 15); i9 < u9; i9++)
        {
          for (int i10 = 0; i10 < SL.Length - 1; i10 += 2)
          {
            a0[(m) & 15] += (255 + (m * i9));
            {
              ref double r11 = ref a0[i1];
              r11 += c.F; m += (int)r11;
            }
          }
        }
      }
      catch (DivideByZeroException)
      {
        a2[(m) & 15] = unchecked((sbyte)((int)unchecked((byte)((m ^ n)))));
        S v12 = c.B[i1]; v12.A += m; c.B[i1] = v12; m ^= v12.A;
      }
      S v13 = c.B[i1]; v13.A += a1.Length; c.B[(i1 * 2) & 15] = v13; m ^= v13.A;
    }
    return m;
  }
  static async Task R2(int r) { seed = (uint)(2 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x / 4.0); var a1 = Mk(r, x => x); var a2 = Mk(r, x => x * 3L); var a3 = Mk(r, x => (byte)x); var a4 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M2(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("2 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M2(double[] a0, int[] a1, long[] a2, ReadOnlySpan<byte> a3, string a4, C c, int n, int m)
  {
    for (int i1 = 2; i1 < (m & 7); i1 += 1)
    {
      S v2 = c.B[i1]; v2.A += (m << 22); c.B[(n + 1) & 15] = v2; m ^= v2.A;
      for (int i3 = a0.Length + 1 - 1; i3 >= 0; i3--)
      {
        try
        {
          for (int i4 = c.A.Length - 1; i4 >= 0; i4--)
          {
            S v5 = c.B[(int)((uint)i3 / 2) & 15]; v5.A += (i1 ^ a4.Length); c.B[(m) & 15] = v5; m ^= v5.A;
            a0 = a0;
            c.D[(i1 + i4) & 15] += a2.Length;
            m = ((7 + a4.Length) >> 22);
          }
          byte[] v6 = c.By;
          for (int i7 = 2; i7 < Math.Min(a1.Length, n); i7 += 3)
          {
            if ((uint)i3 < (uint)RO.Length) continue;
            if (v6[(i1 - 1) & 15] >= SI) continue;
          }
        }
        finally
        {
          long[] v8 = a2;
        }
      }
    }
    for (int i9 = 0; i9 < Math.Min(n, 15); i9 += 1)
    {
      if (a1 != null)
      {
        {
          ref int r10 = ref SA[(m) & 15];
          r10 += (i9 >> 10); m += (int)r10;
        }
      }
      else
      {
        if (a4[i9] >= ((int)unchecked((short)(i9)) | m))
        {
          m += a1[(m) & 15];
          if (((i9 & n) << 29) > m)
          {
            int v11 = a3[i9];
            a0[i9] += 100;
          }
          else
          {
            c.By[c.By.Length - 1 - i9] = unchecked((byte)(a1.Length));
          }
        }
        int v12 = (-1 | m);
      }
      {
        ref int r13 = ref SA[(m) & 15];
        r13 += m; m += (int)r13;
      }
      int v14 = (int)unchecked((sbyte)((int)unchecked((short)((i9 & i9)))));
      long v15 = a2[(m + v14) & 15];
    }
    return m;
  }
  static async Task R3(int r) { seed = (uint)(3 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x / 4.0); var a1 = Mk(r, x => Mk(r, y => y + x)); var a2 = Mk(r, x => (uint)x * 4000); var a3 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a4 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M3(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("3 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M3(double[] a0, int[][] a1, uint[] a2, string[] a3, ReadOnlySpan<byte> a4, C c, int n, int m)
  {
    int i1 = -1; while (++i1 < SL.Length)
    {
      int i2 = 0; while (i2++ < (n & 15))
      {
        long v3 = ((long)(m / (m | 1)) ^ ((a2[i2] - a2[(i2 - 1) & 15]) - a2[a2.Length - 1 - (n & 7)]));
      }
      if (c.Str[i1] < SA[i1])
      {
        int[][] v4 = a1;
      }
      else
      {
        int i5 = -1; while (++i5 < a3.Length)
        {
          a0 = a0;
          n += ((int)c.B[(n) & 15].B >> 10);
          for (int i6 = 0, u6 = a2.Length; i6 < u6; i6++)
          {
            c.Next.A[i1] = i6;
          }
        }
      }
    }
    if (H2(((n == n) ? (int)n : m)) > (n ^ c.F))
    {
      m ^= n;
      try
      {
        for (int i7 = 2; i7 < a2.Length; i7 += 3)
        {
          for (int i8 = 0, u8 = (m & 7); i8 < u8; i8++)
          {
            m += a4[i7];
            m += a2.Length;
            c.B[(n) & 15].A = (int)a2[i8];
          }
        }
        string[] v9 = a3;
        S v10 = c.B[(n) & 15]; v10.A += ((a0[(m) & 15] < 1.5) ? (int)n : (m * m)); c.B[3] = v10; m ^= v10.A;
      }
      catch (Exception)
      {
        a2[(m) & 15] = unchecked((uint)(a1.Length));
      }
      finally
      {
        if (a3[(n) & 15] != null) m += 3;
      }
    }
    else
    {
      c.A[(n) & 15] = n;
      a2[(n) & 15] ^= unchecked((uint)(a1[(m) & 15].Length));
    }
    return m;
  }
  static async Task R4(int r) { seed = (uint)(4 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x / 4.0); var a1 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M4(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("4 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M4(double[] a0, int[] a1, C c, int n, int m)
  {
    for (int i1 = 0; i1 < (m & 7); i1 += 1)
    {
      long v2 = (SL[(n) & 15] ^ (SL[(n + 1) & 15] * (c.B[^1].B * c.B[(n) & 15].B)));
      foreach (var e3 in c.A)
      {
        int v4 = e3;
        v4 += 7;
        S v5 = c.B[i1]; v5.A += H2(255); c.B[(i1 & 0x7fffffff) % (c.B.Length | 1)] = v5; m ^= v5.A;
      }
      int v6 = n;
      if (v6 <= 100) continue;
    }
    for (int i7 = 0; i7 < a0.Length; i7 += 3)
    {
      int i8 = 0; while (i8++ < (n & 15) - 1)
      {
        if (n < n) return m + a1.Length;
        for (int i9 = 0; i9 < a1.Length; i9 += 1)
        {
          S v10 = c.B[i9]; v10.A += ((int)unchecked((short)(i8)) + a1[i7]); c.B[c.B.Length - 1 - i8] = v10; m ^= v10.A;
          m += n;
        }
        for (int i11 = 0; i11 < Math.Min(n, 15); i11 += 1)
        {
          a1[i11] = c.F;
          n ^= a1[(i11 - 1) & 15];
          a1[(i7 + 1) & 15] = a1[i8];
          int v12 = c.Next.A[i8];
        }
      }
    }
    if ((a1[(n & 0x7fffffff) % (a1.Length | 1)] == a1[(n) & 15] || a1[(m) & 15] > (n ^ n))) return m + a1[a1.Length - 1 - (n & 7)];
    double[] v13 = a0;
    if ((int)SL[(m) & 15] > ((m * n) - n)) a1 = a1;
    for (int i14 = 0; i14 < Math.Min(n, 14); i14 += 1)
    {
      if (i14 >= m) break;
    }
    return m;
  }
  static async Task R5(int r) { seed = (uint)(5 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x); var a2 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M5(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("5 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M5(int[] a0, int[] a1, S[] a2, C c, int n, int m)
  {
    for (int i1 = 0; i1 < Math.Min(a1.Length, n); i1 += 1)
    {
      a1[i1] -= (int)unchecked((ushort)(n));
    }
    for (int i2 = 1; i2 < a1.Length; i2 += 1)
    {
      int[] v3 = a0;
      a1[(n) & 15] = a0.Length;
      for (int i4 = 2; i4 < (n & 15); i4 += 1)
      {
        if ((uint)i4 < (uint)a1.Length) a0 = a0;
        int i5 = 0; while (i5++ < a1.Length)
        {
          m += ((SA == null) ? (int)(int)unchecked((ushort)(1)) : (int)a2[i5].B);
          if (c.D[(n) & 15] >= 1.5) a0 = v3;
          m += a0[i4];
        }
      }
      a1[(n) & 15] -= ((int)(long)n / (c.Str[i2] | 1));
    }
    a1[(m) & 15] -= a1[(m) & 15];
    m += c.Next.A.Length;
    return m;
  }
  static async Task R6(int r) { seed = (uint)(6 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x * 3L); var a1 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a2 = Mk(r, x => (byte)x); var a3 = Mk(r, x => x); var a4 = Mk(r, x => (ushort)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M6(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("6 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M6(long[] a0, S[] a1, ReadOnlySpan<byte> a2, int[] a3, ushort[] a4, C c, int n, int m)
  {
    for (int i1 = 2; i1 < Math.Min(n, 14); i1 += 1)
    {
      c.D[i1] += ((i1 >= m) ? (int)(n ^ i1) : 100);
      a1[i1].B = a0[i1];
      int[] v2 = a3;
    }
    for (int i3 = 2; i3 < Math.Min(SL.Length, n); i3 += 1)
    {
      {
        ref byte r4 = ref c.By[i3];
        r4 += unchecked((byte)(a3[(m) & 15])); m += (int)r4;
      }
      {
        ref int r5 = ref RO[(n - 1) & 15];
        r5 += c.Next.A[i3]; m += (int)r5;
      }
      a1 = a1;
    }
    for (int i6 = 0; i6 < a3.Length; i6 += 1)
    {
      m = n;
      m -= a4[(m) & 15];
    }
    if (2 != a3.Length)
    {
      m = a1[(m + 1) & 15].C;
    }
    a3[(n) & 15] = a2.Length;
    int[] v7 = c.A;
    for (int i8 = 2; i8 < Math.Min(n, 14); i8 += 2)
    {
      S v9 = a1[i8]; v9.A += v7.Length; a1[i8] = v9; m ^= v9.A;
      int i10 = 0; while (i10++ < Math.Min(n, 15) - 1)
      {
        m ^= 1;
        a1[i10].B += (a1[1].B ^ c.B[i8].B);
        {
          ref int r11 = ref a3[i10];
          r11 += a1.Length; m += (int)r11;
        }
      }
      S v12 = a1[i8]; v12.A += a2[(i8 & 0x7fffffff) % (a2.Length | 1)]; a1[i8] = v12; m ^= v12.A;
      int v13 = a2[(n) & 15];
    }
    a3[(m) & 15] -= (m << 25);
    RO[^2] -= c.By[(n) & 15];
    SA[(m) & 15] ^= ((c.D[(m) & 15] != 1.5) ? (int)(n >> 11) : c.Next.A[(m) & 15]);
    return m;
  }
  static async Task R7(int r) { seed = (uint)(7 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a1 = Mk(r, x => x); var a2 = Mk(r, x => (sbyte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M7(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("7 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M7(string[] a0, int[] a1, sbyte[] a2, C c, int n, int m)
  {
    foreach (var e1 in c.Next.A)
    {
      int v2 = e1;
      m += a2.Length;
    }
    int i3 = 0; while (i3++ < a0.Length - 1)
    {
      a0 = a0;
      a2[i3] -= unchecked((sbyte)(7));
      int i4 = -1; while (++i4 < a2.Length)
      {
        c.Next.A[i3 + 1] = (a2[(m & 7)] + 1);
        SL[i4] = c.B[(n * 2) & 15].B;
      }
      c.By[^2] += unchecked((byte)(a1[a1.Length - 1 - (m & 7)]));
    }
    n = SI;
    int i5 = 0; while (i5++ < a0.Length)
    {
      if ((uint)i5 < (uint)a1.Length)
      {
        a2[i5 + 1] = unchecked((sbyte)(a1[i5]));
      }
      a1[i5] = -1;
    }
    return m;
  }
  static async Task R8(int r) { seed = (uint)(8 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (uint)x * 4000); var a1 = Mk(r, x => x); var a2 = Mk(r, x => (ushort)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M8(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("8 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M8(uint[] a0, int[] a1, ushort[] a2, C c, int n, int m)
  {
    foreach (var e1 in a1)
    {
      int v2 = e1;
      c.D[(v2) & 15] += c.Next.A[c.Next.A.Length - 1 - (m & 7)];
      for (int i3 = c.Next.A.Length - 1 - 1; i3 >= 0; i3--)
      {
        n = a1.Length;
      }
    }
    int i4 = -1; while (++i4 < Math.Min(n, 15))
    {
      int i5 = 0; while (i5++ < Math.Min(n, 15) - 1)
      {
        try
        {
          for (int i6 = (m & 7) - 1; i6 >= 0; i6--)
          {
            a2 = a2;
            m += a1.Length;
          }
          c.A[i5] -= 255;
        }
        catch (Exception)
        {
          a2 = a2;
          int i7 = 0; while (i7++ < Math.Min(a0.Length, n) - 1)
          {
            long v8 = a0[i5];
            m += c.By[(i5 - 1) & 15];
            m += a2[m];
            int v9 = ((a0.Length > i4) ? (int)SI : a1[i7]);
          }
        }
        int v10 = i4;
      }
      if (a2[(n + 1) & 15] < (int)a0[i4]) continue;
      try
      {
        a1 = a1;
        try
        {
          a1 = new int[16];
        }
        catch (NullReferenceException)
        {
          n = c.By[(n) & 15];
          m += (m >> 10);
        }
      }
      catch (DivideByZeroException)
      {
        for (int i11 = 0; i11 < Math.Min(n, 15); i11 += 2)
        {
          for (int i12 = 2; i12 < a0.Length; i12 += 1)
          {
            m += a2.Length;
          }
          int[] v13 = a1;
        }
      }
      int i14 = 0; while (i14++ < Math.Min(n, 14) - 1)
      {
        n = m;
        if ((uint)i4 < (uint)a1.Length) continue;
        a2[(n) & 15] = unchecked((ushort)((100 + (int)a0[i4])));
      }
    }
    return m;
  }
  static async Task R9(int r) { seed = (uint)(9 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M9(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("9 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M9(byte[] a0, ushort[] a1, ReadOnlySpan<byte> a2, C c, int n, int m)
  {
    for (int i1 = a1.Length - 1 - 1; i1 >= 0; i1--)
    {
      n += SI;
      a0[i1] = unchecked((byte)(i1));
    }
    for (int i2 = a2.Length - 1; i2 >= 0; i2--)
    {
      for (int i3 = 0; i3 < Math.Min(n, 15); i3 += 1)
      {
        n += c.Next.F;
        foreach (var e4 in a0)
        {
          int v5 = e4;
          a1[i2] = unchecked((ushort)((int)(SL[i2] ^ SL[m + 1])));
          v5 = c.Next.F;
        }
        int i6 = -1; while (++i6 < a0.Length)
        {
          a1[i6] -= unchecked((ushort)(n));
          m += c.A[i2];
        }
      }
      for (int i7 = 0; i7 < (m & 7); i7 += 1)
      {
        int v8 = ((i7 + SI) << 23);
      }
      ReadOnlySpan<byte> v9 = a2;
    }
    c.By[(int)((uint)m / 2) & 15] = unchecked((byte)(((m % (n | 1)) >> 33)));
    m = (c.F + c.A[m]);
    SA = c.A;
    a0[n - 1] ^= unchecked((byte)((a2[(m) & 15] + H2(m))));
    ushort[] v10 = a1;
    return m;
  }
  static async Task R10(int r) { seed = (uint)(10 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a1 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M10(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("10 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M10(string[] a0, ReadOnlySpan<byte> a1, C c, int n, int m)
  {
    for (int i1 = 0; i1 < (m & 7); i1 += 2)
    {
      c.A[(m + 1) & 15] ^= ((n ^ i1) << 29);
      c = c.Next;
      m ^= c.Next.F;
      S v2 = c.B[(i1 + 1) & 15]; v2.A += a0.Length; c.B[(m + m) & 15] = v2; m ^= v2.A;
    }
    c.By[(n) & 15] -= unchecked((byte)(c.By[^2]));
    m -= (((uint)n < (uint)c.A.Length) ? (int)((int)(long)m & SI) : a1.Length);
    for (int i3 = 0, u3 = (m & 7); i3 < u3; i3++)
    {
      RO[^1] = i3;
      int v4 = a1[(m) & 15];
      if (c.A[1] <= a1[(i3 + 1) & 15]) a0 = a0;
      a0 = a0;
    }
    n ^= n;
    if ((SA[(n + 1) & 15] * n) <= a1[(m) & 15]) return m + a1[(m) & 15];
    c.Next.F++;
    if (m > n) return m + c.B[(m + 1) & 15].A;
    if (((int)c.B[(n) & 15].B < a1[(m) & 15] || ((m != n) ? (int)n : m) >= a1[(m - 1) & 15])) return m + a1[(m) & 15];
    foreach (var e5 in a1)
    {
      int v6 = e5;
      n += 255;
      int v7 = v6;
    }
    int v8 = 2;
    return m;
  }
  static async Task R11(int r) { seed = (uint)(11 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a2 = Mk(r, x => (sbyte)x); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M11(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("11 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M11(ReadOnlySpan<byte> a0, string[] a1, sbyte[] a2, int[] a3, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < a2.Length + 1)
    {
      for (int i2 = 0, u2 = Math.Min(n, 15); i2 < u2; i2++)
      {
        if (((uint)i2 < (uint)a3.Length || (n << 32) == (int)c.B[i1].B)) continue;
        int i3 = -1; while (++i3 < c.B.Length)
        {
          S v4 = c.B[(i1 - 1) & 15]; v4.A += n; c.B[(n - 1) & 15] = v4; m ^= v4.A;
          SA[^2] ^= 2;
        }
        S[] v5 = c.B;
        c.A = SA;
      }
      for (int i6 = 0, u6 = (n & 15); i6 < u6; i6++)
      {
        n -= c.Next.F;
        m ^= (((i6 + i1) + a0[(n) & 15]) | c.Str[i1]);
        Mix(c);
        sbyte[] v7 = a2;
      }
      m ^= m;
    }
    {
      ref int r8 = ref a3[(m) & 15];
      r8 += H2(RO[RO.Length - 1 - (m & 7)]); m += (int)r8;
    }
    m = (a2.Length / (m | 1));
    for (int i9 = a1.Length - 1; i9 >= 0; i9--)
    {
      try
      {
        int[] v10 = c.A;
        v10[i9] += c.B[(i9 + 1) & 15].C;
        if ((uint)i9 < (uint)a3.Length) continue;
      }
      catch (IndexOutOfRangeException)
      {
        n += ((a0[(m + 1) & 15] >> 10) + (int)unchecked((short)(a2[i9])));
        if (c.D[i9] < 1.5) return m + (((n < i9) ? (int)i9 : n) << 5);
      }
      for (int i11 = 0, u11 = c.By.Length; i11 < u11; i11++)
      {
        if (a0[(m + i9) & 15] > (int)unchecked((sbyte)((n / (i11 | 1))))) break;
        c.A = SA;
      }
      SA[(n) & 15] -= SI;
      if (2 < ((i9 != m) ? (int)a0[(m) & 15] : n))
      {
        try
        {
          for (int i12 = 2; i12 < (m & 7); i12 += 1)
          {
            a3[(i12 & 7)] = m;
            SA = c.A;
            {
              ref int r13 = ref a3[(m) & 15];
              r13 += a0[(i9 + m) & 15]; m += (int)r13;
            }
            if (a3[i9] != c.A[i9]) a1 = a1;
          }
          m -= c.A[i9];
          int i14 = -1; while (++i14 < Math.Min(n, 15))
          {
            a3[(int)((uint)i14 / 2) & 15] = ((i9 << 33) + c.Str[i9]);
          }
        }
        finally
        {
          a3[(i9 - 1) & 15] = m;
          string[] v15 = a1;
        }
      }
      else
      {
        SL[(i9 - 1) & 15] = SL[i9];
        a3[(i9 & 7)] = (a2[(m) & 15] ^ (m << 25));
      }
    }
    return m;
  }
  static async Task R12(int r) { seed = (uint)(12 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x / 4.0); var a1 = Mk(r, x => x * 3L); var a2 = Mk(r, x => Mk(r, y => y + x)); var a3 = Mk(r, x => (byte)x); var a4 = Mk(r, x => (sbyte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M12(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("12 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M12(double[] a0, long[] a1, int[][] a2, ReadOnlySpan<byte> a3, sbyte[] a4, C c, int n, int m)
  {
    foreach (var e1 in a2)
    {
      int v2 = (RO[(n + 1) & 15] << 6);
      for (int i3 = 0; i3 < (n & 15); i3 += 1)
      {
        int i4 = 0; while (i4++ < Math.Min(c.Next.A.Length, n))
        {
          ReadOnlySpan<byte> v5 = a3.Slice(0);
        }
        if (c.A == null) a0 = null;
      }
      for (int i6 = a2.Length - 1; i6 >= 0; i6--)
      {
        double[] v7 = a0;
      }
    }
    for (int i8 = 0; i8 < Math.Min(n, 14); i8 += 1)
    {
      n = (int)unchecked((byte)(a3[i8]));
    }
    if (c.D[(n) & 15] < 1.5) return m + m;
    if ((a4[(m) & 15] >> 19) <= 3)
    {
      for (int i9 = a1.Length - 1; i9 >= 0; i9--)
      {
        int i10 = -1; while (++i10 < (m & 7))
        {
          try
          {
            n = 1;
          }
          catch (NullReferenceException)
          {
            c.A[(n & 0x7fffffff) % (c.A.Length | 1)] = a3[i10];
            m += (int)a1[i10];
          }
          for (int i11 = 2; i11 < a1.Length - 1; i11 += 3)
          {
            m += c.By[i9];
          }
          for (int i12 = 0; i12 < Math.Min(a3.Length, n); i12 += 1)
          {
            long v13 = a1[(i12 & 7)];
          }
          if (c.A == null) continue;
        }
        for (int i14 = 0, u14 = a4.Length; i14 < u14; i14++)
        {
          a1[i9] = ((long)n ^ (long)i14);
          if ((int)SL[i9] < c.Str[(n + 1) & 15]) continue;
          a1[i14] ^= a1[(i9 + i9) & 15];
        }
      }
      SA = c.A;
    }
    return m;
  }
  static async Task R13(int r) { seed = (uint)(13 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a1 = Mk(r, x => x / 4.0); var a2 = Mk(r, x => x * 3L); var a3 = Mk(r, x => x % 3 == 0 ? null : (object)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M13(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("13 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M13(S[] a0, double[] a1, long[] a2, object[] a3, C c, int n, int m)
  {
    foreach (var e1 in c.A)
    {
      int v2 = e1;
      for (int i3 = 1; i3 < (m & 7); i3 += 2)
      {
        a0[(i3 + v2) & 15].B = a0[(n) & 15].B;
      }
      for (int i4 = 1; i4 < (m & 7); i4 += 1)
      {
        v2 += 3;
      }
    }
    for (int i5 = 0; i5 < (m & 7); i5 += 1)
    {
      for (int i6 = 0, u6 = c.Next.A.Length + 1; i6 < u6; i6++)
      {
        for (int i7 = Math.Min(n, 15) - 1; i7 >= 0; i7--)
        {
          if (RO[i5] >= i5)
          {
            if (a0[(i7 & 0x7fffffff) % (a0.Length | 1)].C <= (n << 26)) continue;
            SA = c.A;
          }
          m ^= (int)unchecked((ushort)(n));
          a0[a0.Length - 1 - i5].C = unchecked((byte)(m));
          a1[(i6 & 0x7fffffff) % (a1.Length | 1)] += a0[(i6 & 0x7fffffff) % (a0.Length | 1)].A;
        }
        m -= c.Str[i5];
      }
    }
    a3[(n) & 15] = c.Str;
    for (int i8 = 0; i8 < SA.Length; i8 += 1)
    {
      c.Next.A[i8] = a0[i8].A;
      n += H1(a0[(int)((uint)i8 / 2) & 15].A);
      foreach (var e9 in SA)
      {
        int v10 = e9;
        if (a0[(m * 2) & 15].A < a3.Length)
        {
          a2[(i8 - 1) & 15] = (a0[a0.Length - 1 - (n & 7)].B ^ a0[a0.Length - 1 - i8].B);
          if ((uint)i8 < (uint)a1.Length)
          {
            m += (((int)unchecked((sbyte)(n)) * a0[(i8 - 1) & 15].A) << 9);
          }
          else
          {
            v10 ^= m;
            m += i8;
          }
        }
        else
        {
          for (int i11 = 0; i11 < a1.Length; i11 += 1)
          {
            RO[i8] = c.A.Length;
          }
        }
        a1[i8] = 255;
        int i12 = -1; while (++i12 < Math.Min(SL.Length, n))
        {
          m += i8;
          if (H1(a3.Length) == (int)a0[i8].B) continue;
          m += c.Next.A.Length;
          try
          {
            m += H1(SI);
          }
          finally
          {
            m += a0[(i12 & 7)].A;
          }
        }
      }
    }
    return m;
  }
  static async Task R14(int r) { seed = (uint)(14 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a1 = Mk(r, x => (short)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M14(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("14 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M14(S[] a0, short[] a1, C c, int n, int m)
  {
    for (int i1 = 0, u1 = (n & 15); i1 < u1; i1++)
    {
      S[] v2 = a0;
    }
    a0[(m) & 15].B = a0[a0.Length - 1 - (m & 7)].B;
    n += a0[(m) & 15].C;
    c.A = SA;
    c.F = n;
    a1[(m + 1) & 15] ^= unchecked((short)(a0[(m) & 15].A));
    n -= c.Next.F;
    int i3 = -1; while (++i3 < a1.Length - 1)
    {
      a1 = a1;
      try
      {
        try
        {
          if (c.A[i3] <= n)
          {
            if (a0[i3].C <= 2) a0 = a0;
            a1[i3] += unchecked((short)((RO[(i3 * 2) & 15] << 14)));
          }
          if (c.D[i3] != 1.5) a0 = c.B;
        }
        catch (Exception)
        {
          a1[(n & 0x7fffffff) % (a1.Length | 1)] = unchecked((short)(i3));
        }
        a1 = a1;
      }
      finally
      {
        n ^= a0[i3 + 1].A;
        long v4 = a0[(i3 - 1) & 15].B;
      }
    }
    return m;
  }
  static async Task R15(int r) { seed = (uint)(15 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a1 = Mk(r, x => (uint)x * 4000); var a2 = Mk(r, x => x); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M15(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("15 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M15(C[] a0, uint[] a1, int[] a2, Span<int> a3, C c, int n, int m)
  {
    for (int i1 = 1; i1 < (m & 7); i1 += 3)
    {
      for (int i2 = 0, u2 = (m & 7); i2 < u2; i2++)
      {
        try
        {
          for (int i3 = 1; i3 < Math.Min(n, 14); i3 += 1)
          {
            if (a2.Length <= a3[i2]) break;
          }
          for (int i4 = -1; i4 < a2.Length; i4 += 1)
          {
            m += a2[(i2 & 7)];
            if (a0[i4].F < ((i1 > i4) ? (int)a0[(i1 & 7)].F : m)) break;
          }
        }
        catch (DivideByZeroException)
        {
          int v5 = n;
          try
          {
            a1[(m) & 15] = unchecked((uint)(a3[(i2 - 1) & 15]));
            if (c.F == a2[(i1 & 7)]) continue;
          }
          catch (DivideByZeroException)
          {
            S v6 = c.B[i2]; v6.A += ((v5 > m) ? (int)(int)(long)i2 : (int)unchecked((short)(m))); c.B[i1] = v6; m ^= v6.A;
          }
          finally
          {
            SL[(i2 + 1) & 15] += (c.B[(i2 + i2) & 15].B + ((long)i1 + (long)m));
          }
        }
        a1[(n) & 15] += unchecked((uint)(i2));
        c.By[i2] = unchecked((byte)(a3[i1]));
        Mix(c);
      }
      a1[i1] = unchecked((uint)(a3[i1]));
    }
    for (int i7 = 0; i7 < c.Str.Length; i7 += 1)
    {
      try
      {
        int v8 = a3.Length;
      }
      catch (DivideByZeroException)
      {
        if (RO[(n + 1) & 15] <= (c.A[i7] % ((int)unchecked((byte)(n)) | 1))) continue;
      }
      finally
      {
        if (c.Str[(i7 - 1) & 15] != m) a2 = a2;
        try
        {
          for (int i9 = 0; i9 < a1.Length; i9 += 1)
          {
            m = i9;
            a1 = a1;
            SI = 3;
          }
          for (int i10 = 2; i10 < Math.Min(n, 15); i10 += 1)
          {
            a3[(i7 + i10) & 15] = c.Next.A[i10];
          }
        }
        finally
        {
          for (int i11 = 2; i11 < a0.Length; i11 += 1)
          {
            m += a3[i11];
            n += c.A[(m) & 15];
            m += H2((int)unchecked((short)(i11)));
          }
          Span<int> v12 = a3.Slice(0);
        }
      }
    }
    return m;
  }
  static async Task R16(int r) { seed = (uint)(16 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a1 = Mk(r, x => (sbyte)x); var a2 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a3 = Mk(r, x => x * 3L); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M16(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("16 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M16(object[] a0, sbyte[] a1, string a2, long[] a3, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a3.Length; i1 += 3)
    {
      for (int i2 = 0; i2 < (m & 7); i2 += 1)
      {
        try
        {
          int v3 = (int)unchecked((sbyte)(a2[i2]));
          n += a3.Length;
          a1[i2] = unchecked((sbyte)(a1.Length));
        }
        catch (Exception)
        {
          int i4 = 0; while (i4++ < (m & 7) - 1)
          {
            m += c.Next.F;
            {
              ref long r5 = ref a3[(i4 + 1) & 15];
              r5 += SI; m += (int)r5;
            }
          }
          S v6 = c.B[(i1 - 1) & 15]; v6.A += c.Next.F; c.B[(i2 + m) & 15] = v6; m ^= v6.A;
        }
        finally
        {
          int i7 = 0; while (i7++ < Math.Min(n, 15) - 1)
          {
            m += (int)unchecked((sbyte)((a1[i2] >> 27)));
            m += a2[(int)((uint)n / 2) & 15];
            {
              ref long r8 = ref a3[(i2 & 7)];
              r8 += a2[i7]; m += (int)r8;
            }
            {
              ref long r9 = ref a3[i7];
              r9 += SI; m += (int)r9;
            }
          }
        }
      }
    }
    foreach (var e10 in a1)
    {
      int v11 = e10;
      c.D[(m) & 15] = SA[(m + 1) & 15];
    }
    return m;
  }
  static async Task R17(int r) { seed = (uint)(17 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => Mk(r, y => y + x)); var a2 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a3 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M17(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("17 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M17(Span<int> a0, int[][] a1, string[] a2, S[] a3, C c, int n, int m)
  {
    for (int i1 = 0; i1 < c.Next.A.Length + 1; i1 += 1)
    {
      int v2 = ((int)unchecked((sbyte)(i1)) / (c.F & 0));
      if ((uint)i1 < (uint)a3.Length)
      {
        S v3 = a3[(i1 + 1) & 15]; v3.A += a0[(n) & 15]; a3[(n) & 15] = v3; m ^= v3.A;
        if ((uint)i1 < (uint)c.By.Length) break;
      }
      else
      {
        for (int i4 = 2; i4 < (n & 15); i4 += 1)
        {
          v2 -= a1[i1].Length;
          m += RO[3];
          int v5 = SA[(v2) & 15];
          if ((c.F & a3[(m) & 15].C) <= i1)
          {
            string[] v6 = a2;
          }
        }
      }
      a1 = a1;
      a1[a1.Length - 1 - i1][(int)((uint)i1 / 2) & 15] -= m;
    }
    return m;
  }
  static async Task R18(int r) { seed = (uint)(18 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M18(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("18 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M18(C[] a0, ushort[] a1, int[] a2, C c, int n, int m)
  {
    for (int i1 = 2; i1 < c.A.Length; i1 += 1)
    {
      m ^= i1;
      int i2 = -1; while (++i2 < Math.Min(SA.Length, n))
      {
        c.By[i2] = unchecked((byte)((int)unchecked((ushort)(0))));
        S v3 = c.B[(n) & 15]; v3.A += i2; c.B[i2 * 2] = v3; m ^= v3.A;
      }
      {
        ref int r4 = ref a2[i1];
        a2 = a2;
        r4 += ((int)unchecked((ushort)(n)) + a0[i1].F); m += (int)r4;
      }
    }
    for (int i5 = 2; i5 < Math.Min(n, 15); i5 += 1)
    {
      ushort[] v6 = a1;
      c.F = (m | H2(n));
    }
    for (int i7 = 0; i7 < c.By.Length - 1; i7 += 1)
    {
      if (i7 <= i7)
      {
        a2[i7 + 1] = m;
      }
      else
      {
        for (int i8 = a2.Length - 1 - 1; i8 >= 0; i8--)
        {
          if (a1[i7] != (int)unchecked((ushort)(n))) return m + RO[(n) & 15];
          for (int i9 = Math.Min(a2.Length, n) - 1; i9 >= 0; i9--)
          {
            a0[i8].F = a1[i8];
            long v10 = c.B[(i7 & 7)].B;
          }
          n += a1[i7];
        }
      }
      S v11 = c.B[i7]; v11.A += (((i7 == m) ? (int)n : n) / (a2[i7 - 1] | 1)); c.B[1] = v11; m ^= v11.A;
      m += ((c.F << 4) + H2(n));
      c.Next.F++;
    }
    return m;
  }
  static async Task R19(int r) { seed = (uint)(19 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (short)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M19(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("19 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M19(S[] a0, byte[] a1, short[] a2, C c, int n, int m)
  {
    foreach (var e1 in a0)
    {
      a0 = c.B;
      string v2 = c.Str;
    }
    for (int i3 = 1; i3 < SA.Length; i3 += 1)
    {
      if ((n * a2[i3]) > a2[i3])
      {
        a1[(m) & 15] += unchecked((byte)(n));
        byte[] v4 = a1;
      }
    }
    a2[(m) & 15] = unchecked((short)(7));
    n -= n;
    a0 = a0;
    a1[(m) & 15] = unchecked((byte)(((m >= n) ? (int)a2.Length : (m << 23))));
    int v5 = n;
    c.A[(n) & 15] = c.Str[(v5) & 15];
    a1[(v5 + n) & 15] += unchecked((byte)(c.B[c.B.Length - 1 - (m & 7)].C));
    c.Next.F++;
    if (((m <= v5) ? (int)a2[(n + 1) & 15] : c.B[(v5 + 1) & 15].C) >= (a1[m + 1] ^ c.Str[(v5 & 7)])) return m + H2(m);
    c.Next.A[(v5 & 0x7fffffff) % (c.Next.A.Length | 1)] = SA[(n) & 15];
    a0[(m & 0x7fffffff) % (a0.Length | 1)].C = unchecked((byte)(((m == v5) ? (int)c.A[(n) & 15] : RO.Length)));
    S v6 = a0[a0.Length - 1 - (n & 7)]; v6.A += 0; a0[(v5) & 15] = v6; m ^= v6.A;
    return m;
  }
  static async Task R20(int r) { seed = (uint)(20 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => x / 4.0); var a3 = Mk(r, x => (uint)x * 4000); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M20(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("20 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M20(short[] a0, ReadOnlySpan<byte> a1, double[] a2, uint[] a3, C c, int n, int m)
  {
    for (int i1 = 0, u1 = Math.Min(n, 15); i1 < u1; i1++)
    {
      S v2 = c.B[(n) & 15]; v2.A += a0[i1]; c.B[i1] = v2; m ^= v2.A;
      for (int i3 = 0; i3 < (n & 15); i3 += 1)
      {
        S v4 = c.B[(i1 - 1) & 15]; v4.A += a0[i1]; c.B[(n) & 15] = v4; m ^= v4.A;
        try
        {
          m = RO[(n + m) & 15];
        }
        catch (DivideByZeroException)
        {
          short[] v5 = a0;
        }
        a0[i1] = unchecked((short)(RO.Length));
        m = a0[(int)((uint)n / 2) & 15];
      }
      int i6 = 0; while (i6++ < (m & 7) - 1)
      {
        for (int i7 = 1; i7 < a3.Length + 1; i7 += 1)
        {
          m += a0[i7];
          c.Next.A[i7] = (a0[1] - (int)a3[(m + m) & 15]);
          a1 = a1;
        }
        m -= ((int)a3[i1] / (a0[i1] | 1));
        {
          ref double r8 = ref a2[a2.Length - 1 - i6];
          r8 += n; m += (int)r8;
        }
      }
    }
    foreach (var e9 in a3)
    {
      if (SI != a0[(n - 1) & 15]) break;
      for (int i10 = 1; i10 < Math.Min(n, 15); i10 += 1)
      {
        n += a1[i10];
        long v11 = a3[i10];
        a3[i10] = unchecked((uint)(m));
      }
    }
    string v12 = c.Str;
    for (int i13 = 0, u13 = c.D.Length - 1; i13 < u13; i13++)
    {
      S v14 = c.B[(m - 1) & 15]; v14.A += a0[i13]; c.B[i13 - 1] = v14; m ^= v14.A;
    }
    for (int i15 = c.Next.A.Length - 1; i15 >= 0; i15--)
    {
      m += ((a0[0] % (n | 1)) / (a1[(n) & 15] | 1));
    }
    return m;
  }
  static async Task R21(int r) { seed = (uint)(21 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (uint)x * 4000); var a1 = Mk(r, x => Mk(r, y => y + x)); var a2 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a3 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M21(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("21 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M21(uint[] a0, int[][] a1, object[] a2, byte[] a3, C c, int n, int m)
  {
    for (int i1 = 0, u1 = (m & 7); i1 < u1; i1++)
    {
      for (int i2 = 0, u2 = a3.Length; i2 < u2; i2++)
      {
        int[] v3 = c.Next.A;
        a1[i1][n - 1 - i2] += SA[(n - 1) & 15];
        if (n >= -1)
        {
          long[] v4 = SL;
          int i5 = 0; while (i5++ < a1.Length - 1 - 1)
          {
            m += SA[(i2 + 1) & 15];
            a1[i5][(n & 0x7fffffff) % (n | 1)] = c.A[i5];
            S v6 = c.B[c.B.Length - 1 - i5]; v6.A += i5; c.B[i1 - 1] = v6; m ^= v6.A;
          }
        }
        else
        {
          n += i2;
        }
        if (2 < 3) continue;
      }
      for (int i7 = 0; i7 < Math.Min(n, 15); i7 += 1)
      {
        for (int i8 = 0; i8 < a0.Length; i8 += 1)
        {
          try
          {
            {
              ref int r9 = ref RO[(i1 + 1) & 15];
              r9 += (int)unchecked((short)(a3[i8])); m += (int)r9;
            }
            {
              ref byte r10 = ref c.By[i7];
              r10 += unchecked((byte)(a3[i8])); m += (int)r10;
            }
            uint[] v11 = a0;
          }
          catch (IndexOutOfRangeException)
          {
            m += 100;
          }
          {
            ref S r12 = ref c.B[i8];
            r12.B += a1[(n) & 15][i1]; m += (int)r12.B;
          }
          if (RO[i7] <= a3[i1])
          {
            m += a1[i7][i8];
          }
        }
        a2[(n) & 15] = c.Str;
        {
          ref byte r13 = ref a3[(n) & 15];
          r13 += unchecked((byte)(i7)); m += (int)r13;
        }
      }
      int[] v14 = SA;
      double[] v15 = c.D;
    }
    return m;
  }
  static async Task R22(int r) { seed = (uint)(22 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a2 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M22(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("22 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M22(C[] a0, string a1, ReadOnlySpan<byte> a2, C c, int n, int m)
  {
    for (int i1 = 0; i1 < (n & 15); i1 += 1)
    {
      for (int i2 = 2; i2 < RO.Length; i2 += 2)
      {
        m += (n + m);
        for (int i3 = 0; i3 < SA.Length; i3 += 1)
        {
          a0[(i2 & 7)].F = a2[i2];
          m += a0.Length;
          m = a1[(m + 1) & 15];
        }
      }
      c.B[(i1 & 7)].A = c.Str[(n) & 15];
      if (a1[(m) & 15] == (i1 >> 4))
      {
        c.F = c.Next.A[(n * 2) & 15];
        for (int i4 = 0; i4 < Math.Min(c.By.Length, n); i4 += 1)
        {
          int v5 = 0;
        }
      }
      for (int i6 = Math.Min(a2.Length, n) - 1; i6 >= 0; i6--)
      {
        a0[i1].F = m;
        m += (int)SL[i1];
        a0[i6].F += (n + c.F);
      }
    }
    int i7 = 0; while (i7++ < a2.Length - 1)
    {
      ReadOnlySpan<byte> v8 = a2.Slice(0);
      n -= v8[i7];
      SA[(m) & 15] = 31;
      a0[(n) & 15].F = RO[i7];
    }
    for (int i9 = 2; i9 < Math.Min(n, 15); i9 += 1)
    {
      try
      {
        foreach (var e10 in c.D)
        {
          for (int i11 = 0, u11 = Math.Min(a1.Length, n); i11 < u11; i11++)
          {
            S v12 = c.B[i9]; v12.A += (int)c.B[(i9 & 7)].B; c.B[i9] = v12; m ^= v12.A;
          }
          if (a0[(m) & 15].F <= (int)SL[i9]) return m + m;
        }
      }
      catch (IndexOutOfRangeException)
      {
        a2 = a2;
      }
      int i13 = -1; while (++i13 < Math.Min(a0.Length, n))
      {
        n += c.Next.A[(i13 & 0x7fffffff) % (c.Next.A.Length | 1)];
        if (i9 > a0[(n * 2) & 15].F) continue;
        a0[(m & 0x7fffffff) % (a0.Length | 1)].F = c.Next.A.Length;
        for (int i14 = 0, u14 = a0.Length; i14 < u14; i14++)
        {
          n ^= i14;
          int v15 = (a1[i9] / ((c.A.Length >> 32) | 1));
          if ((int)unchecked((short)(1)) == i9)
          {
            if (c.D[(n) & 15] >= 1.5) break;
            a1 = c.Str;
          }
        }
      }
      try
      {
        int v16 = c.B.Length;
        n += 255;
      }
      catch (Exception)
      {
        int i17 = -1; while (++i17 < Math.Min(c.Next.A.Length, n))
        {
          int[] v18 = c.A;
          long v19 = (c.B[(i9 & 0x7fffffff) % (c.B.Length | 1)].B + SL[(i9 + 1) & 15]);
        }
      }
      n -= (a2[(i9 + 1) & 15] % (i9 | 1));
    }
    return m;
  }
  static async Task R23(int r) { seed = (uint)(23 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a2 = Mk(r, x => (sbyte)x); var a3 = Mk(r, x => Mk(r, y => y + x)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M23(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("23 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M23(Span<int> a0, object[] a1, sbyte[] a2, int[][] a3, C c, int n, int m)
  {
    for (int i1 = Math.Min(n, 15) - 1; i1 >= 0; i1--)
    {
      n ^= ((int)SL[i1] << 31);
      m += n;
      a3 = a3;
    }
    n = (m * a2.Length);
    for (int i2 = 1; i2 < Math.Min(n, 15); i2 += 1)
    {
      n -= a2.Length;
      a0 = a0;
      if (a0[(n) & 15] < a3.Length) a3 = a3;
      int i3 = -1; while (++i3 < Math.Min(a1.Length, n))
      {
        for (int i4 = 0, u4 = Math.Min(n, 14); i4 < u4; i4++)
        {
          m += (a0[(m) & 15] * (int)SL[i2]);
          m += (c.B[c.B.Length - 1 - i2].A | (i3 << 28));
        }
        int v5 = H2(c.B[(i2 & 7)].A);
        v5 += a2.Length;
      }
    }
    return m;
  }
  static async Task R24(int r) { seed = (uint)(24 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a1 = Mk(r, x => (ushort)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M24(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("24 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M24(string a0, ushort[] a1, C c, int n, int m)
  {
    foreach (var e1 in a0)
    {
      int v2 = e1;
      for (int i3 = 0; i3 < a0.Length; i3 += 1)
      {
        m ^= v2;
      }
      a1[(int)((uint)n / 2) & 15] = unchecked((ushort)((int)unchecked((short)(v2))));
    }
    for (int i4 = 0; i4 < (n & 15); i4 += 2)
    {
      try
      {
        a1[i4] ^= unchecked((ushort)(a0.Length));
      }
      catch (Exception)
      {
        a1[i4] = unchecked((ushort)(c.Next.A[^1]));
      }
      finally
      {
        S v5 = c.B[i4]; v5.A += H1((int)(long)m); c.B[i4] = v5; m ^= v5.A;
      }
    }
    for (int i6 = Math.Min(n, 15) - 1; i6 >= 0; i6--)
    {
      SL[(i6 + 1) & 15] = c.B[(i6 & 0x7fffffff) % (c.B.Length | 1)].B;
    }
    a1[(m) & 15] ^= unchecked((ushort)(SL.Length));
    try
    {
      foreach (var e7 in a0)
      {
        int v8 = e7;
        for (int i9 = 2; i9 < a1.Length - 1; i9 += 3)
        {
          a1[i9] = unchecked((ushort)(7));
          for (int i10 = Math.Min(n, 15) - 1; i10 >= 0; i10--)
          {
            if ((i10 / (m | 1)) != a1[(n) & 15]) break;
            a1[(m) & 15] = unchecked((ushort)(a0[i9]));
          }
          if (a1[i9] <= H2(v8))
          {
            if (((v8 == m) ? (int)v8 : (v8 + m)) != 2) return m + a0[i9];
            n += v8;
          }
          else
          {
            m += c.A.Length;
          }
          S v11 = c.B[(v8 & 0x7fffffff) % (c.B.Length | 1)]; v11.A += a0.Length; c.B[i9] = v11; m ^= v11.A;
        }
        if (((v8 >> 19) % (31 | 1)) >= a0[(v8) & 15])
        {
          m -= ((m / (2 | 1)) & RO[(n) & 15]);
        }
        else
        {
          try
          {
            a1[(v8) & 15] = unchecked((ushort)(a1[(v8) & 15]));
            m += a1[a1.Length - 1 - (v8 & 7)];
          }
          catch (Exception)
          {
            if ((uint)v8 < (uint)a0.Length) continue;
            if (H2(v8) != c.B[(n - 1) & 15].A) continue;
          }
          finally
          {
            m += ((a0[(n) & 15] < 7) ? (int)a0[a0.Length - 1 - (v8 & 7)] : v8);
            m += ((a0.Length | n) >> 15);
          }
        }
      }
      a1 = a1;
    }
    catch (Exception)
    {
      int v12 = a0[(n & 7)];
      a1[0] ^= unchecked((ushort)(m));
    }
    finally
    {
      a0 = c.Str;
    }
    return m;
  }
  static async Task R25(int r) { seed = (uint)(25 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => Mk(r, y => y + x)); var a1 = Mk(r, x => (uint)x * 4000); var a2 = Mk(r, x => x / 4.0); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M25(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("25 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M25(int[][] a0, uint[] a1, double[] a2, C c, int n, int m)
  {
    for (int i1 = 0; i1 < Math.Min(n, 15); i1 += 1)
    {
      m ^= a0.Length;
      RO[(i1 * 2) & 15] = (((uint)i1 < (uint)c.A.Length) ? (int)(int)unchecked((short)(n)) : SA[(i1 & 7)]);
    }
    foreach (var e2 in c.A)
    {
      int v3 = e2;
      RO[(n * 2) & 15] = n;
      long v4 = a1[(n + 1) & 15];
      m -= a0[(n & 0x7fffffff) % (a0.Length | 1)][(m) & 15];
    }
    a2 = c.D;
    a1[(m) & 15] = unchecked((uint)(255));
    byte[] v5 = c.By;
    for (int i6 = 0; i6 < Math.Min(n, 14); i6 += 1)
    {
      c.Next.A[i6] = a0[i6 - 1].Length;
    }
    a2 = c.D;
    a0 = a0;
    return m;
  }
  static async Task R26(int r) { seed = (uint)(26 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a1 = Mk(r, x => x * 3L); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M26(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("26 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M26(C[] a0, long[] a1, C c, int n, int m)
  {
    for (int i1 = a1.Length - 1; i1 >= 0; i1--)
    {
      for (int i2 = 2; i2 < (m & 7); i2 += 1)
      {
        for (int i3 = 0; i3 < (n & 15); i3 += 2)
        {
          m += m;
          c.Next.A[(m) & 15] = a0[(n * 2) & 15].F;
          SI = i2;
        }
        for (int i4 = 0; i4 < (m & 7); i4 += 1)
        {
          c.Next.F++;
        }
      }
      if (n <= a0[i1].F) break;
    }
    for (int i5 = 0, u5 = a1.Length; i5 < u5; i5++)
    {
      for (int i6 = 0, u6 = (m & 7); i6 < u6; i6++)
      {
        for (int i7 = 1; i7 < (m & 7); i7 += 3)
        {
          if ((uint)i5 < (uint)SA.Length)
          {
            m += (n | c.A[1]);
          }
          a1[(n * 2) & 15] = (long)a1.Length;
          m ^= (int)unchecked((ushort)(n));
          m += c.Next.F;
        }
      }
    }
    for (int i8 = 0; i8 < (m & 7); i8 += 1)
    {
      for (int i9 = 0, u9 = a1.Length; i9 < u9; i9++)
      {
        int v10 = c.Next.F;
        SA = c.A;
        for (int i11 = 0, u11 = a1.Length; i11 < u11; i11++)
        {
          int v12 = a1.Length;
          if ((uint)i11 < (uint)c.Next.A.Length)
          {
            long[] v13 = a1;
          }
          c.D[i9 + 1] += a0[(m + 1) & 15].F;
        }
        int v14 = ((n != a0[i8].F) ? (int)100 : v10);
      }
    }
    a1[(n) & 15] = ((long)m * a1[(n) & 15]);
    a0[(n) & 15].F ^= a0[(m - 1) & 15].F;
    n ^= H2(2);
    try
    {
      C[] v15 = a0;
      v15[(m) & 15].F += v15[m + 1].F;
      n = c.Next.F;
    }
    finally
    {
      a0[(m & 7)].F += n;
    }
    return m;
  }
  static async Task R27(int r) { seed = (uint)(27 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => Mk(r, y => y + x)); var a1 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M27(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("27 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M27(int[][] a0, string[] a1, C c, int n, int m)
  {
    for (int i1 = a0.Length - 1 - 1; i1 >= 0; i1--)
    {
      {
        ref byte r2 = ref c.By[i1];
        r2 += unchecked((byte)(c.Next.A[i1])); m += (int)r2;
      }
      int v3 = (a0.Length / (i1 | 1));
    }
    for (int i4 = 2; i4 < a1.Length; i4 += 1)
    {
      foreach (var e5 in a0)
      {
        foreach (var e6 in c.D)
        {
          a0 = a0;
          m += a0[i4][n - 1 - i4];
          try
          {
            m = 100;
            n = a0[i4][i4];
          }
          finally
          {
            m ^= ((a0[i4][i4] / ((m ^ m) | 1)) & c.A.Length);
          }
        }
      }
      for (int i7 = 0; i7 < a0.Length; i7 += 1)
      {
        int v8 = (int)unchecked((sbyte)(SI));
        for (int i9 = 0, u9 = a0.Length; i9 < u9; i9++)
        {
          a0[i7 - 1][i7] += (int)(SL[(i9 & 7)] + (long)i4);
        }
        a0[i4][i4] = 255;
        try
        {
          a0[(i4 - 1) & 15][(v8) & 15] -= ((n ^ m) % (n | 1));
          a0[(i7 * 2) & 15][(n) & 15] += a0.Length;
        }
        catch (Exception)
        {
          a0[(m) & 15][i4] -= c.Str[i4];
        }
      }
    }
    return m;
  }
  static async Task R28(int r) { seed = (uint)(28 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => (short)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M28(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("28 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M28(int[] a0, short[] a1, C c, int n, int m)
  {
    for (int i1 = a0.Length - 1; i1 >= 0; i1--)
    {
      for (int i2 = 0; i2 < Math.Min(n, 14); i2 += 2)
      {
        for (int i3 = 2; i3 < a1.Length; i3 += 1)
        {
          m += c.F;
          n ^= a1[3];
          c.A[i1 - 1] = a1[(i3 * 2) & 15];
        }
      }
    }
    for (int i4 = a1.Length - 1; i4 >= 0; i4--)
    {
      c.D[(i4 & 7)] = (c.F % (m | 1));
      if (a0 == null) break;
      a1[i4] = unchecked((short)(c.F));
      foreach (var e5 in a0)
      {
        int v6 = e5;
        if ((H1(n) <= c.Next.A[i4] && (m + i4) < (i4 % (v6 | 1)))) a0 = a0;
      }
    }
    m -= (int)(c.B[(m) & 15].B * SL[(n) & 15]);
    return m;
  }
  static async Task R29(int r) { seed = (uint)(29 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (uint)x * 4000); var a1 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a2 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M29(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("29 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M29(uint[] a0, object[] a1, C[] a2, C c, int n, int m)
  {
    int i1 = -1; while (++i1 < SL.Length)
    {
      try
      {
        if (i1 >= a2[(n & 0x7fffffff) % (a2.Length | 1)].F) continue;
        S v2 = c.B[i1]; v2.A += a2[a2.Length - 1 - (n & 7)].F; c.B[(i1 - 1) & 15] = v2; m ^= v2.A;
        if ((uint)i1 < (uint)c.By.Length) a2 = null;
      }
      catch (Exception)
      {
        {
          ref long r3 = ref SL[i1];
          r3 += (a1.Length & (i1 >> 17)); m += (int)r3;
        }
        object[] v4 = a1;
      }
      long v5 = a0[i1];
      m -= c.Next.F;
      c = c.Next;
    }
    a0 = a0;
    m = m;
    if (c.D[(m) & 15] >= 1.5) return m + a2[(m + 1) & 15].F;
    n = n;
    n = a2[(m + 1) & 15].F;
    for (int i6 = 0, u6 = Math.Min(n, 14); i6 < u6; i6++)
    {
      {
        ref int r7 = ref c.Next.A[(m) & 15];
        r7 += n; m += (int)r7;
      }
      a2 = a2;
    }
    long v8 = (a0[(n) & 15] ^ c.B[(m) & 15].B);
    for (int i9 = 0, u9 = Math.Min(n, 14); i9 < u9; i9++)
    {
      a2 = a2;
      c.A = SA;
      for (int i10 = 1; i10 < a2.Length; i10 += 3)
      {
        m = RO[RO.Length - 1 - i10];
        a0[^1] -= unchecked((uint)((int)unchecked((sbyte)(a1.Length))));
        try
        {
          c.A[(n) & 15] += H1(c.B[i10].C);
        }
        finally
        {
          m ^= n;
        }
      }
    }
    return m;
  }
  static async Task R30(int r) { seed = (uint)(30 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a1 = Mk(r, x => x * 3L); var a2 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M30(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("30 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M30(C[] a0, long[] a1, int[] a2, C c, int n, int m)
  {
    for (int i1 = 1; i1 < a1.Length - 1; i1 += 1)
    {
      a1[i1] = a1[i1];
    }
    n -= c.A[(n + n) & 15];
    a1[(n) & 15] -= a1[(n) & 15];
    m = ((c.Next.A[m - 1] != (n * n)) ? (int)n : a2.Length);
    a1[^1] = a1[(n + m) & 15];
    for (int i2 = 0; i2 < Math.Min(a2.Length, n); i2 += 3)
    {
      for (int i3 = 0, u3 = Math.Min(a0.Length, n); i3 < u3; i3++)
      {
        a2[i3] += a1.Length;
        try
        {
          m ^= c.Next.A[i2];
        }
        catch (NullReferenceException)
        {
          int i4 = -1; while (++i4 < c.A.Length - 1)
          {
            m += a0[(m) & 15].F;
            S v5 = c.B[(int)((uint)i2 / 2) & 15]; v5.A += a0[i2].F; c.B[(i2 + n) & 15] = v5; m ^= v5.A;
            m += a0.Length;
          }
          a2 = a2;
        }
      }
    }
    try
    {
      a1[(m) & 15] = a1[(m * 2) & 15];
      a2[(m * 2) & 15] -= (((m < m) ? (int)m : n) - (n ^ n));
    }
    catch (Exception)
    {
      a0[(n) & 15].F = m;
      S v6 = c.B[c.B.Length - 1 - (m & 7)]; v6.A += c.A[(n) & 15]; c.B[(m) & 15] = v6; m ^= v6.A;
    }
    RO[(m) & 15] += (int)(SL[(n) & 15] ^ SL[(m) & 15]);
    a2[(m) & 15] = (a2[(m * 2) & 15] ^ n);
    if (a0[(n) & 15].F <= n)
    {
      if (c.Str != null)
      {
        n -= a2[(m) & 15];
        a0[(n) & 15].F += a0[(n) & 15].F;
      }
      else
      {
        C[] v7 = a0;
      }
    }
    return m;
  }
  static async Task R31(int r) { seed = (uint)(31 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M31(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("31 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M31(byte[] a0, int[] a1, C c, int n, int m)
  {
    for (int i1 = 0; i1 < c.Next.A.Length - 1; i1 += 2)
    {
      a0[i1] ^= unchecked((byte)(a0[i1]));
    }
    SA[(n) & 15] ^= n;
    for (int i2 = 0, u2 = a0.Length; i2 < u2; i2++)
    {
      for (int i3 = 0; i3 < Math.Min(n, 15); i3 += 1)
      {
        m += H1(c.F);
      }
      m ^= c.B.Length;
    }
    c.A = SA;
    try
    {
      byte[] v4 = c.By;
      n += c.By[(m) & 15];
      Mix(c);
    }
    catch (NullReferenceException)
    {
      int i5 = -1; while (++i5 < a1.Length)
      {
        n = 255;
      }
      m += (int)(((long)m * SL[(m + 1) & 15]) ^ ((long)m + SL[(m) & 15]));
    }
    for (int i6 = 0; i6 < c.D.Length; i6 += 2)
    {
      a1[i6] = c.Next.A.Length;
    }
    c.D[(m) & 15] = n;
    int v7 = m;
    n += (int)c.B[(n & 0x7fffffff) % (c.B.Length | 1)].B;
    n = ((a1 == null) ? (int)a0[(n) & 15] : a0.Length);
    if (0 != a0.Length) return m + (c.F % (a1.Length | 1));
    if ((a1[(v7 & 0x7fffffff) % (a1.Length | 1)] + a1[(m - 1) & 15]) <= a1.Length)
    {
      try
      {
        {
          ref double r8 = ref c.D[c.D.Length - 1 - (v7 & 7)];
          r8 += (int)unchecked((short)(v7)); m += (int)r8;
        }
        for (int i9 = 2; i9 < a0.Length; i9 += 1)
        {
          foreach (var e10 in a1)
          {
            int v11 = e10;
            if (v11 != ((i9 / (n | 1)) ^ (v11 & m))) continue;
          }
          m ^= 0;
          SL[i9] ^= (c.B[(i9 + m) & 15].B * c.B[c.B.Length - 1 - i9].B);
          m = a1[i9];
        }
      }
      finally
      {
        try
        {
          SA[(m) & 15] = a1[(v7 + 1) & 15];
        }
        catch (IndexOutOfRangeException)
        {
          if ((uint)v7 < (uint)a1.Length)
          {
            a0[(n + n) & 15] ^= unchecked((byte)(H1(((RO == null) ? (int)n : v7))));
            SL[(m) & 15] = ((long)m * (c.B[(m) & 15].B * SL[(v7) & 15]));
          }
          int v12 = m;
        }
      }
    }
    return m;
  }
  static async Task R32(int r) { seed = (uint)(32 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a2 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M32(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("32 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M32(sbyte[] a0, object[] a1, byte[] a2, C c, int n, int m)
  {
    for (int i1 = 0, u1 = (m & 7); i1 < u1; i1++)
    {
      try
      {
        if (((i1 << 2) + (i1 + n)) != a0[a0.Length - 1 - i1]) break;
      }
      finally
      {
        long v2 = c.B[(m) & 15].B;
      }
      for (int i3 = 0; i3 < a2.Length; i3 += 1)
      {
        {
          ref byte r4 = ref a2[i3];
          r4 += unchecked((byte)(c.F)); m += (int)r4;
        }
        try
        {
          if (((m <= n) ? (int)i1 : i3) < c.Str[i1]) continue;
          for (int i5 = 0, u5 = (n & 15); i5 < u5; i5++)
          {
            n -= a2[(i1 + 1) & 15];
            n = c.Str[(m) & 15];
            m -= 7;
            RO[i5] = a1.Length;
          }
          for (int i6 = 0, u6 = Math.Min(a1.Length, n); i6 < u6; i6++)
          {
            m += a0[i1];
            a2 = c.By;
            a1 = a1;
          }
        }
        catch (DivideByZeroException)
        {
          {
            ref byte r7 = ref a2[i1];
            r7 += unchecked((byte)(a2[(m) & 15])); m += (int)r7;
          }
          int i8 = 0; while (i8++ < c.Next.A.Length + 1)
          {
            m += c.Next.F;
          }
        }
        finally
        {
          S v9 = c.B[(i3 & 7)]; v9.A += c.A[i1]; c.B[i3] = v9; m ^= v9.A;
        }
        int v10 = (((n != i3) ? (int)i3 : 0) << 31);
      }
      int i11 = -1; while (++i11 < Math.Min(n, 15))
      {
        try
        {
          byte[] v12 = a2;
          byte[] v13 = a2;
          int v14 = i1;
        }
        finally
        {
          long v15 = c.B[c.B.Length - 1 - i11].B;
          byte[] v16 = a2;
        }
        n += c.Next.A.Length;
        m -= H1((H2(i11) % c.B.Length));
        a0[i1] += unchecked((sbyte)((a0[i11] ^ c.Str[i11])));
      }
      n = a2.Length;
    }
    for (int i17 = 0; i17 < c.Str.Length - 1; i17 += 1)
    {
      S v18 = c.B[i17]; v18.A += a0[(i17 - 1) & 15]; c.B[i17] = v18; m ^= v18.A;
      a0[(m) & 15] = unchecked((sbyte)(n));
      for (int i19 = 0; i19 < c.A.Length; i19 += 1)
      {
        int i20 = -1; while (++i20 < Math.Min(a0.Length, n))
        {
          long v21 = c.B[(m) & 15].B;
          m += (i19 + 1);
          a2[i19] ^= unchecked((byte)(a2[i20]));
        }
        a0[(n) & 15] = unchecked((sbyte)(a2[(i19 & 7)]));
        if (a2 == null) break;
        {
          ref byte r22 = ref a2[(n) & 15];
          a2 = a2;
          r22 += unchecked((byte)(a2[i17])); m += (int)r22;
        }
      }
      a0[(i17 + n) & 15] = unchecked((sbyte)((m - m)));
    }
    return m;
  }
  static async Task R33(int r) { seed = (uint)(33 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => Mk(r, y => y + x)); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => (byte)x); var a3 = Mk(r, x => (byte)x); var a4 = Mk(r, x => x % 3 == 0 ? null : (object)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M33(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("33 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M33(int[][] a0, ushort[] a1, ReadOnlySpan<byte> a2, byte[] a3, object[] a4, C c, int n, int m)
  {
    int i1 = -1; while (++i1 < (n & 15))
    {
      a4[i1] = "x";
      a0[a0.Length - 1 - i1][(i1 + 1) & 15] -= 1;
      for (int i2 = 0; i2 < RO.Length - 1; i2 += 1)
      {
        c.Next.A[0] = c.By[(i2 & 0x7fffffff) % (c.By.Length | 1)];
        {
          ref byte r3 = ref a3[(m) & 15];
          r3 += unchecked((byte)(a0[i1].Length)); m += (int)r3;
        }
        int i4 = 0; while (i4++ < a0.Length)
        {
          try
          {
            m += SI;
          }
          finally
          {
            int v5 = a1[(i2 * 2) & 15];
            m += a3[i2];
          }
        }
      }
    }
    long v6 = SL[(n) & 15];
    n -= n;
    a2 = a2;
    a1 = a1;
    for (int i7 = 1; i7 < a1.Length; i7 += 2)
    {
      long[] v8 = SL;
      ushort[] v9 = a1;
      object[] v10 = a4;
    }
    a3[(m) & 15] -= unchecked((byte)(a1.Length));
    if (a4[(m) & 15] != null) m += 3;
    a0[(m) & 15][(n + n) & 15] = (n % (n | 1));
    if (c.D[(m) & 15] != 1.5) return m + SI;
    {
      ref int r11 = ref SA[(n) & 15];
      r11 += (int)(long)m; m += (int)r11;
    }
    int i12 = -1; while (++i12 < (m & 7))
    {
      int i13 = -1; while (++i13 < (n & 15))
      {
        for (int i14 = a1.Length - 1; i14 >= 0; i14--)
        {
          a3[a3.Length - 1 - (m & 7)] = unchecked((byte)(c.By[i13]));
          m += -1;
        }
        m += c.By[(i12 + i12) & 15];
        a0[(n) & 15][i13] = 2;
        if ((H1(i12) + i12) < a0[(n) & 15][i12])
        {
          for (int i15 = 0, u15 = Math.Min(n, 15); i15 < u15; i15++)
          {
            a0 = a0;
            m += (int)unchecked((ushort)(m));
            a3[i12 + n] += unchecked((byte)(a2[(i13 * 2) & 15]));
            m += 100;
          }
        }
      }
      m = n;
      a1[a1.Length - 1 - i12] = unchecked((ushort)((n + i12)));
      a4[(m + 1) & 15] = null;
    }
    return m;
  }
  static async Task R34(int r) { seed = (uint)(34 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a3 = Mk(r, x => x / 4.0); var a4 = Mk(r, x => Mk(r, y => y + x)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M34(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("34 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M34(Span<int> a0, short[] a1, string[] a2, double[] a3, int[][] a4, C c, int n, int m)
  {
    for (int i1 = 2; i1 < a4.Length; i1 += 1)
    {
      for (int i2 = 0; i2 < c.B.Length + 1; i2 += 2)
      {
        int[][] v3 = a4;
        int v4 = m;
        if (a2[i1] != null) m += 3;
      }
    }
    long v5 = (SL[^1] - c.B[(n) & 15].B);
    long v6 = ((long)c.Str.Length + ((long)m * v5));
    n = c.By[(n) & 15];
    a0[(m) & 15] ^= a4[(n) & 15][(n + 1) & 15];
    SA = c.A;
    if (a4[(m) & 15][(m) & 15] != (int)unchecked((byte)(a4[a4.Length - 1 - (n & 7)][n - 1 - (n & 7)]))) return m + c.F;
    c.By[(m) & 15] ^= unchecked((byte)((a0[a0.Length - 1 - (m & 7)] << 24)));
    {
      ref double r7 = ref a3[(n) & 15];
      r7 += (int)(long)n; m += (int)r7;
    }
    return m;
  }
  static async Task R35(int r) { seed = (uint)(35 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M35(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("35 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M35(short[] a0, string[] a1, C c, int n, int m)
  {
    for (int i1 = 0, u1 = Math.Min(a1.Length, n); i1 < u1; i1++)
    {
      a0[i1] = unchecked((short)(a0.Length));
    }
    SA = c.A;
    a0[(m + 1) & 15] = unchecked((short)(a1.Length));
    if (H2(m) > n)
    {
      {
        ref int r2 = ref c.A[(m) & 15];
        r2 += m; m += (int)r2;
      }
    }
    else
    {
      m -= RO[(n) & 15];
      n ^= a1.Length;
    }
    for (int i3 = 0, u3 = (n & 15); i3 < u3; i3++)
    {
      if (a0.Length == (int)unchecked((sbyte)(m)))
      {
        if (m <= i3) break;
        m ^= i3;
      }
      n += a0[(int)((uint)i3 / 2) & 15];
      SI = a0[i3];
      if ((i3 + c.Next.F) != ((i3 & n) << 22)) return m + 3;
    }
    return m;
  }
  static async Task R36(int r) { seed = (uint)(36 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x / 4.0); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a3 = Mk(r, x => x * 3L); var a4 = Mk(r, x => (ushort)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M36(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("36 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M36(double[] a0, ReadOnlySpan<byte> a1, object[] a2, long[] a3, ushort[] a4, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a1.Length; i1 += 3)
    {
      n -= (m / (H2(H1(i1)) | 1));
      int i2 = 0; while (i2++ < a0.Length - 1 - 1)
      {
        foreach (var e3 in a0)
        {
          n += a1[(i2 + 1) & 15];
        }
        for (int i4 = 0, u4 = (m & 7); i4 < u4; i4++)
        {
          if (a2[i4] != null) m += 3;
          m += (RO[(i1 & 7)] + i2);
          if ((i1 % ((n & i4) | 1)) == (a1[i1] ^ a4[i2])) return m + a1[(n) & 15];
          n -= a4[(m) & 15];
        }
        for (int i5 = 2; i5 < Math.Min(n, 14); i5 += 1)
        {
          a4 = a4;
        }
      }
    }
    int i6 = 0; while (i6++ < (n & 15) - 1)
    {
      a4[(n) & 15] = unchecked((ushort)(a4[i6]));
      try
      {
        int i7 = -1; while (++i7 < a2.Length - 1)
        {
          try
          {
            int[] v8 = c.A;
            a0[(m) & 15] += c.F;
          }
          catch (Exception)
          {
            n -= ((int)c.B[i7].B << 28);
            m += a1[(m) & 15];
          }
        }
        a0[i6] = a4[(n) & 15];
      }
      finally
      {
        m += H1(((i6 & m) >> 4));
      }
    }
    return m;
  }
  static async Task R37(int r) { seed = (uint)(37 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a1 = Mk(r, x => x); var a2 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M37(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("37 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M37(string[] a0, int[] a1, Span<int> a2, C c, int n, int m)
  {
    int i1 = -1; while (++i1 < a0.Length)
    {
      m += a0.Length;
      for (int i2 = 1; i2 < a1.Length; i2 += 1)
      {
        a2[(m & 0x7fffffff) % (a2.Length | 1)] = ((c.D[(m - 1) & 15] >= 1.5) ? (int)c.A.Length : a2.Length);
        SI = H2(c.F);
      }
      m -= c.Str[i1];
      S v3 = c.B[i1]; v3.A += a2[i1]; c.B[i1] = v3; m ^= v3.A;
    }
    foreach (var e4 in a2)
    {
      int v5 = e4;
      n += RO[RO.Length - 1 - (v5 & 7)];
    }
    m = a2.Length;
    n ^= n;
    m -= (int)((SL[(m) & 15] * c.B[(m) & 15].B) ^ c.B[(n) & 15].B);
    a0 = a0;
    int v6 = a1[(m) & 15];
    int v7 = (v6 ^ a2.Length);
    v6 += H2(n);
    for (int i8 = 2; i8 < a1.Length; i8 += 3)
    {
      a0[(n) & 15] = "x";
      SL[i8] = (SL[(v6 - 1) & 15] ^ SL[i8]);
      m -= c.Str[(i8 * 2) & 15];
    }
    if (v6 != a2[(v6) & 15])
    {
      int v9 = a2[(v6) & 15];
    }
    if (a0 == null)
    {
      v6 ^= v7;
      a2[(v7) & 15] = SA[(n) & 15];
    }
    else
    {
      if (c.By[(v7 + 1) & 15] > c.A.Length) return m + n;
    }
    for (int i10 = a0.Length - 1; i10 >= 0; i10--)
    {
      try
      {
        if ((int)c.B[i10].B >= 7) return m + a2[i10];
        if (a0.Length < (a1[(i10 + 1) & 15] + (n >> 16))) break;
      }
      catch (NullReferenceException)
      {
        if (n < v7) break;
      }
      c.Next.A[i10] ^= n;
    }
    return m;
  }
  static async Task R38(int r) { seed = (uint)(38 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x * 3L); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (byte)x); var a3 = Mk(r, x => (uint)x * 4000); var a4 = Mk(r, x => (ushort)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M38(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("38 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M38(long[] a0, sbyte[] a1, byte[] a2, uint[] a3, ushort[] a4, C c, int n, int m)
  {
    for (int i1 = 0, u1 = c.Str.Length; i1 < u1; i1++)
    {
      a3[i1] = unchecked((uint)(c.A[(i1 + m) & 15]));
      int i2 = -1; while (++i2 < c.A.Length)
      {
        a2[(i1 & 0x7fffffff) % (a2.Length | 1)] = unchecked((byte)(a4[i1]));
      }
      int[] v3 = SA;
      foreach (var e4 in a4)
      {
        int v5 = e4;
        for (int i6 = 1; i6 < Math.Min(c.A.Length, n); i6 += 1)
        {
          c.By[(i1 - 1) & 15] += unchecked((byte)(v3[i1 + 1]));
        }
      }
    }
    for (int i7 = 0; i7 < a2.Length - 1; i7 += 2)
    {
      SL[SL.Length - 1 - i7] = a3[i7];
    }
    for (int i8 = 0; i8 < Math.Min(a3.Length, n); i8 += 1)
    {
      n ^= (int)(long)(m - i8);
    }
    for (int i9 = 2; i9 < Math.Min(n, 14); i9 += 2)
    {
      try
      {
        m += (int)a3[(i9 + n) & 15];
        for (int i10 = 0, u10 = a4.Length; i10 < u10; i10++)
        {
          a2[(n & 0x7fffffff) % (a2.Length | 1)] += unchecked((byte)(i9));
          c.F = (int)a0[i10];
          S v11 = c.B[(n + i9) & 15]; v11.A += 1; c.B[i9] = v11; m ^= v11.A;
          for (int i12 = 0, u12 = a1.Length; i12 < u12; i12++)
          {
            m += a2[a2.Length - 1 - i12];
            if ((int)a3[a3.Length - 1 - i10] >= a3.Length) a2 = a2;
          }
        }
      }
      catch (DivideByZeroException)
      {
        if ((uint)i9 < (uint)SA.Length) break;
        a3[a3.Length - 1 - i9] = unchecked((uint)(c.B[i9].A));
      }
      long v13 = (c.B[(i9 + 1) & 15].B ^ a3[i9]);
      foreach (var e14 in c.Str)
      {
        int v15 = e14;
        a2[(v15) & 15] -= unchecked((byte)((int)SL[i9]));
      }
    }
    return m;
  }
  static async Task R39(int r) { seed = (uint)(39 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a1 = Mk(r, x => x); var a2 = Mk(r, x => (byte)x); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M39(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("39 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M39(object[] a0, int[] a1, byte[] a2, int[] a3, C c, int n, int m)
  {
    for (int i1 = 0; i1 < c.D.Length; i1 += 1)
    {
      a3[i1] = a1[(m & 0x7fffffff) % (a1.Length | 1)];
      c.A = SA;
      int i2 = -1; while (++i2 < a0.Length)
      {
        if (((n * i2) + a0.Length) == (a2[(n + 1) & 15] | (((uint)i1 < (uint)SA.Length) ? (int)m : n)))
        {
          if (a1.Length >= RO.Length)
          {
            c.By[(i2 - 1) & 15] = unchecked((byte)((a3[i2 + 1] / (a1[i1] | 1))));
          }
        }
        else
        {
          c.D[(int)((uint)i1 / 2) & 15] = m;
          int[] v3 = a3;
        }
        int[] v4 = SA;
      }
    }
    m += (int)unchecked((byte)(m));
    for (int i5 = 1; i5 < RO.Length; i5 += 1)
    {
      int v6 = (c.Next.F >> 19);
    }
    for (int i7 = 0; i7 < Math.Min(a1.Length, n); i7 += 3)
    {
      int v8 = a1[i7];
      n += c.Str[v8 + 1];
      if ((c.Next.F > SA[i7] && m >= SA[i7]))
      {
        int v9 = a3[i7];
      }
    }
    n -= H1(a1[(m & 7)]);
    a2[(n & 7)] ^= unchecked((byte)((c.F + (m >> 10))));
    return m;
  }
}
