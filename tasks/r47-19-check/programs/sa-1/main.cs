using System; using System.Runtime.CompilerServices; using System.Runtime.Intrinsics;
#pragma warning disable
public static class P {
  static long[] AL = new long[8];
  static Q4 MkQ4(long x) => new Q4 { A = unchecked((long)((x * 1 + 0) & 63)), B = unchecked((long)((x * 2 + 1) & 63)), C = unchecked((long)((x * 3 + 2) & 63)), D = unchecked((long)((x * 4 + 3) & 63)) };
  static Q4[] AQ4 = new Q4[4];
  static long IQ4(Q4 s) => 3 * (long)s.A + 4 * (long)s.B + 5 * (long)s.C + 6 * (long)s.D;
  [MethodImpl(MethodImplOptions.NoInlining)] static long JQ4(Q4 s) { long r = 3 * (long)s.A + 4 * (long)s.B + 5 * (long)s.C + 6 * (long)s.D; s.A = (long)(-6); s.B = (long)(-9); s.C = (long)(-12); s.D = (long)(-15); return r; }
  [MethodImpl(MethodImplOptions.NoInlining)] static void MQ4(ref Q4 s) { s.A += 1; }
  static M3 MkM3(long x) => new M3 { A = unchecked((int)((x * 1 + 0) & 63)), B = unchecked((double)((x * 2 + 1) & 63)), C = unchecked((short)((x * 3 + 2) & 63)), D = unchecked((long)((x * 4 + 3) & 63)) };
  static M3[] AM3 = new M3[4];
  static long IM3(M3 s) => 3 * (long)s.A + 4 * (long)s.B + 5 * (long)s.C + 6 * (long)s.D;
  [MethodImpl(MethodImplOptions.NoInlining)] static long JM3(M3 s) { long r = 3 * (long)s.A + 4 * (long)s.B + 5 * (long)s.C + 6 * (long)s.D; s.A = (int)(-6); s.B = (double)(-9); s.C = (short)(-12); s.D = (long)(-15); return r; }
  [MethodImpl(MethodImplOptions.NoInlining)] static void MM3(ref M3 s) { s.A += 1; }
  static I5 MkI5(long x) => new I5 { A = unchecked((int)((x * 1 + 0) & 63)), B = unchecked((int)((x * 2 + 1) & 63)), C = unchecked((int)((x * 3 + 2) & 63)), D = unchecked((int)((x * 4 + 3) & 63)), E = unchecked((int)((x * 5 + 4) & 63)) };
  static I5[] AI5 = new I5[4];
  static long II5(I5 s) => 3 * (long)s.A + 4 * (long)s.B + 5 * (long)s.C + 6 * (long)s.D + 7 * (long)s.E;
  [MethodImpl(MethodImplOptions.NoInlining)] static long JI5(I5 s) { long r = 3 * (long)s.A + 4 * (long)s.B + 5 * (long)s.C + 6 * (long)s.D + 7 * (long)s.E; s.A = (int)(-6); s.B = (int)(-9); s.C = (int)(-12); s.D = (int)(-15); s.E = (int)(-18); return r; }
  [MethodImpl(MethodImplOptions.NoInlining)] static void MI5(ref I5 s) { s.A += 1; }
  static D5 MkD5(long x) => new D5 { A = unchecked((double)((x * 1 + 0) & 63)), B = unchecked((double)((x * 2 + 1) & 63)), C = unchecked((double)((x * 3 + 2) & 63)), D = unchecked((double)((x * 4 + 3) & 63)), E = unchecked((double)((x * 5 + 4) & 63)) };
  static D5[] AD5 = new D5[4];
  static long ID5(D5 s) => 3 * (long)s.A + 4 * (long)s.B + 5 * (long)s.C + 6 * (long)s.D + 7 * (long)s.E;
  [MethodImpl(MethodImplOptions.NoInlining)] static long JD5(D5 s) { long r = 3 * (long)s.A + 4 * (long)s.B + 5 * (long)s.C + 6 * (long)s.D + 7 * (long)s.E; s.A = (double)(-6); s.B = (double)(-9); s.C = (double)(-12); s.D = (double)(-15); s.E = (double)(-18); return r; }
  [MethodImpl(MethodImplOptions.NoInlining)] static void MD5(ref D5 s) { s.A += 1; }
  static F4 MkF4(long x) => new F4 { A = unchecked((float)((x * 1 + 0) & 63)), B = unchecked((float)((x * 2 + 1) & 63)), C = unchecked((float)((x * 3 + 2) & 63)), D = unchecked((float)((x * 4 + 3) & 63)) };
  static F4[] AF4 = new F4[4];
  static long IF4(F4 s) => 3 * (long)s.A + 4 * (long)s.B + 5 * (long)s.C + 6 * (long)s.D;
  [MethodImpl(MethodImplOptions.NoInlining)] static long JF4(F4 s) { long r = 3 * (long)s.A + 4 * (long)s.B + 5 * (long)s.C + 6 * (long)s.D; s.A = (float)(-6); s.B = (float)(-9); s.C = (float)(-12); s.D = (float)(-15); return r; }
  [MethodImpl(MethodImplOptions.NoInlining)] static void MF4(ref F4 s) { s.A += 1; }
  static W2 MkW2(long x) => new W2 { A = unchecked((long)((x * 1 + 0) & 63)), B = unchecked((long)((x * 2 + 1) & 63)) };
  static W2[] AW2 = new W2[4];
  static long IW2(W2 s) => 3 * (long)s.A + 4 * (long)s.B;
  [MethodImpl(MethodImplOptions.NoInlining)] static long JW2(W2 s) { long r = 3 * (long)s.A + 4 * (long)s.B; s.A = (long)(-6); s.B = (long)(-9); return r; }
  [MethodImpl(MethodImplOptions.NoInlining)] static void MW2(ref W2 s) { s.A += 1; }
  static B7 MkB7(long x) => new B7 { A = unchecked((byte)((x * 1 + 0) & 63)), B = unchecked((long)((x * 2 + 1) & 63)), C = unchecked((byte)((x * 3 + 2) & 63)), D = unchecked((int)((x * 4 + 3) & 63)), E = unchecked((short)((x * 5 + 4) & 63)), F = unchecked((long)((x * 6 + 5) & 63)), G = unchecked((byte)((x * 7 + 6) & 63)) };
  static B7[] AB7 = new B7[4];
  static long IB7(B7 s) => 3 * (long)s.A + 4 * (long)s.B + 5 * (long)s.C + 6 * (long)s.D + 7 * (long)s.E + 8 * (long)s.F + 9 * (long)s.G;
  [MethodImpl(MethodImplOptions.NoInlining)] static long JB7(B7 s) { long r = 3 * (long)s.A + 4 * (long)s.B + 5 * (long)s.C + 6 * (long)s.D + 7 * (long)s.E + 8 * (long)s.F + 9 * (long)s.G; s.A = (byte)(90); s.B = (long)(-9); s.C = (byte)(92); s.D = (int)(-15); s.E = (short)(-18); s.F = (long)(-21); s.G = (byte)(96); return r; }
  [MethodImpl(MethodImplOptions.NoInlining)] static void MB7(ref B7 s) { s.A += 1; }
  static R3 MkR3(long x) => new R3 { A = unchecked((long)((x * 1 + 0) & 63)), B = unchecked((long)((x * 2 + 1) & 63)), C = unchecked((int)((x * 3 + 2) & 63)), O = "0123456789".Substring((int)(x & 7)) };
  static R3[] AR3 = new R3[4];
  static long IR3(R3 s) => 3 * (long)s.A + 4 * (long)s.B + 5 * (long)s.C + (s.O == null ? 1 : s.O.Length);
  [MethodImpl(MethodImplOptions.NoInlining)] static long JR3(R3 s) { long r = 3 * (long)s.A + 4 * (long)s.B + 5 * (long)s.C + (s.O == null ? 1 : s.O.Length); s.A = (long)(-6); s.B = (long)(-9); s.C = (int)(-12); s.O = null; return r; }
  [MethodImpl(MethodImplOptions.NoInlining)] static void MR3(ref R3 s) { s.A += 1; }
  static V2 MkV2(long x) => new V2 { A = unchecked((long)((x * 1 + 0) & 63)), B = unchecked((int)((x * 2 + 1) & 63)), V = Vector128.Create((int)x, 2, 3, 4) };
  static V2[] AV2 = new V2[4];
  static long IV2(V2 s) => 3 * (long)s.A + 4 * (long)s.B + s.V.GetElement(1) * 5L;
  [MethodImpl(MethodImplOptions.NoInlining)] static long JV2(V2 s) { long r = 3 * (long)s.A + 4 * (long)s.B + s.V.GetElement(1) * 5L; s.A = (long)(-6); s.B = (int)(-9); s.V = Vector128<int>.AllBitsSet; return r; }
  [MethodImpl(MethodImplOptions.NoInlining)] static void MV2(ref V2 s) { s.A += 1; }
  static U3 MkU3(long x) => new U3 { A = unchecked((float)((x * 1 + 0) & 63)), B = unchecked((float)((x * 2 + 1) & 63)), C = unchecked((double)((x * 3 + 2) & 63)), D = unchecked((int)((x * 4 + 3) & 63)) };
  static U3[] AU3 = new U3[4];
  static long IU3(U3 s) => 3 * (long)s.A + 4 * (long)s.B + 5 * (long)s.C + 6 * (long)s.D;
  [MethodImpl(MethodImplOptions.NoInlining)] static long JU3(U3 s) { long r = 3 * (long)s.A + 4 * (long)s.B + 5 * (long)s.C + 6 * (long)s.D; s.A = (float)(-6); s.B = (float)(-9); s.C = (double)(-12); s.D = (int)(-15); return r; }
  [MethodImpl(MethodImplOptions.NoInlining)] static void MU3(ref U3 s) { s.A += 1; }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T0(I5 p0, B7 p1, F4 p2, long x, long y)
  {
    for (long i1 = 0; i1 < 2; i1++)
    {
      p1 = L.F47(L.F52(33, MkD5(L.F32(MkW2(x), MkM3(y), x)), L.F51(MkW2((long)p2.B), MkU3((long)p0.A), (x - (long)p2.C), L.F48(MkQ4((long)p1.G), MkM3(y))), L.F1(MkQ4(i1), ((long)p1.B + 21))), L.F51(L.F42(MkW2((long)p0.D), MkR3(x), MkB7(x), x), MkU3((long)p2.A), (long)p0.D, ((i1 + x) - 63)), (long)p0.B, 74);
      p2 = p2;
      x += (long)p0.D;
    }
    B7 v2 = L.F47((97 > II5(p0) ? p2 : p2), L.F13(L.F31((long)p0.E, MkD5((long)p1.G), (long)p0.D), L.F51(MkW2(24), MkU3((long)p1.C), (long)p0.E, L.F41(MkR3(81))), (L.F21(MkU3(x), x) * (long)p0.B)), (long)p1.G, L.F57(L.F6(MkU3((long)p2.A), (long)p1.G), L.F34(p2, MkW2(y)), y, (long)p1.G));
    p2 = p2;
    x -= (L.F48(MkQ4(L.F10(67, MkR3(89), 37)), L.F29(MkQ4((long)v2.C), (long)p2.C, MkQ4((long)p2.C))) & L.F11(p0, L.F53(MkF4(46), (x - (long)v2.E), MkI5((long)p1.F)), L.F38(p0, y), L.F49(p0)));
    y ^= (long)p2.B;
    x ^= II5(p0);
    try
    {
      p0 = p0;
      p0.A = unchecked((int)((IB7(p1)) & 63));
      y += L.F59(MkD5((long)p1.E));
    }
    catch (InvalidOperationException)
    {
      y ^= JI5(p0);
    }
    return x * 3 + y + JB7(p1) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T1(B7 p0, long x, long y)
  {
    p0.A = unchecked((byte)((x) & 63));
    p0 = L.F22(p0, L.F46(MkF4(L.F33(MkV2(y), y)), 17));
    if (((long)p0.D & (long)p0.D) == ((L.F9(y, MkD5(47), y, (long)p0.B) ^ (long)p0.G) * 16))
    {
      try
      {
        p0 = L.F47(L.F34(L.F34(MkF4(x), MkW2((long)p0.B)), L.F15(MkI5(y), (long)p0.A, ((long)p0.E ^ (long)p0.F))), L.F13(L.F2(L.F20(MkQ4(x)), MkM3((long)p0.A), (long)p0.D), L.F13(MkQ4(x), MkU3((long)p0.G), (27 * x)), L.F41(MkR3(x))), x, (long)p0.D);
        p0 = p0;
      }
      catch (InvalidOperationException)
      {
        try
        {
          p0 = p0;
          y ^= (long)p0.F;
        }
        finally
        {
          x -= L.F12(L.F35(L.F37(MkW2((long)p0.F)), L.F1(MkQ4(6), (long)p0.E), (x * ((long)p0.C * (long)p0.A))));
          p0 = p0;
        }
      }
      for (long i1 = 0; i1 < 2; i1++)
      {
        y += (long)p0.C;
        F4 v2 = L.F34(L.F18(MkQ4(y), L.F13(MkQ4(x), MkU3(y), (86 & i1)), L.F12(MkW2(y)), x), L.F42(MkW2((long)p0.D), L.F46(MkF4(x), y), p0, (i1 * ((long)p0.G ^ y))));
        p0 = p0;
      }
    }
    return x * 3 + y + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T2(V2 p0, M3 p1, R3 p2, long x, long y)
  {
    p1 = p1;
    p1 = p1;
    p1 = L.F14(L.F14(p1, L.F31(((long)p2.A + x), MkD5((long)p2.B), L.F30(p2, MkD5(y), p1, MkB7(81))), L.F18(MkQ4((long)p2.A), MkU3(43), L.F57(p0, MkF4(50), (long)p1.B, y), IR3(p2))), L.F31(L.F32(MkW2((long)p1.D), p1, (48 & x)), MkD5(L.F10((long)p1.B, p2, y)), L.F40(MkB7((long)p2.C), MkQ4((long)p2.A))), L.F34(L.F18(MkQ4(89), MkU3(x), IV2(p0), L.F57(p0, MkF4((long)p1.D), x, 40)), L.F55(MkI5(y), (y - (long)p1.B), L.F44(p2, (long)p1.C))));
    x ^= (((long)p0.A & 30) - L.F48(L.F2((long)p2.A, p1, L.F48(MkQ4(86), p1)), p1));
    for (long i1 = 0; i1 < 2; i1++)
    {
      p2 = MkR3(y);
      p0 = p0;
    }
    p1 = p1;
    p2 = p2;
    JM3(p1);
    p0 = MkV2(L.F10(x, L.F46(MkF4(x), x), L.F0(MkM3(97), p2)));
    x -= (long)p0.A;
    return x * 3 + y + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T3(F4 p0, R3 p1, long x, long y)
  {
    p0 = p0;
    x = (long)p1.A;
    p0 = L.F34(p0, L.F35(L.F37(MkW2((long)p1.C)), L.F1(MkQ4((long)p0.B), (x & y)), 65));
    p1.B = unchecked((long)(((6 ^ (long)p1.C)) & 63));
    JF4(p0);
    V2 v1 = L.F6(L.F51(L.F42(MkW2(x), MkR3(62), MkB7(42), L.F19(p0)), L.F51(MkW2((long)p1.C), MkU3(y), (long)p0.B, (long)p1.C), IF4(p0), ((y & x) - (long)p1.A)), (long)p0.A);
    y -= ((long)p1.B + (long)p1.B);
    v1 = AV2[y & 3];
    try
    {
      v1 = v1;
    }
    catch (InvalidOperationException)
    {
      p0 = p0;
      U3 v2 = L.F1(MkQ4(L.F0(MkM3((long)p1.C), p1)), (long)p0.A);
    }
    finally
    {
      p1 = p1;
    }
    return x * 3 + y + JV2(v1) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T4(D5 p0, long x, long y)
  {
    p0.E = unchecked((double)((y) & 63));
    p0 = (L.F50(MkD5(x)) != (long)p0.E ? p0 : p0);
    p0.C = unchecked((double)((L.F38(L.F37(L.F42(MkW2((long)p0.D), MkR3(y), MkB7(42), (long)p0.A)), y)) & 63));
    AD5[y & 3] = p0;
    F4 v1 = L.F18(L.F2(L.F8(MkF4(52)), L.F14(MkM3(23), MkQ4(y), MkF4(x)), 29), L.F1(L.F2(x, MkM3((long)p0.A), L.F53(MkF4(y), (long)p0.C, MkI5((long)p0.E))), x), (long)p0.E, L.F30(L.F46(MkF4(65), (long)p0.A), p0, L.F14(MkM3((long)p0.C), MkQ4(x), MkF4((long)p0.B)), L.F47(MkF4((long)p0.A), MkU3(2), L.F20(MkQ4((long)p0.A)), ((long)p0.B - (long)p0.C))));
    p0 = p0;
    p0.A = unchecked((double)(((long)p0.A) & 63));
    try
    {
      v1 = L.F52((long)p0.C, ((long)v1.D != (x ^ 22) ? ((long)v1.C == y ? p0 : p0) : MkD5(L.F44(MkR3((long)p0.E), (long)v1.B))), L.F1(L.F31(L.F19(v1), p0, L.F39(p0, MkQ4(19), (long)p0.D)), (L.F21(MkU3(46), 64) * (long)p0.B)), MkU3((long)v1.B));
      v1 = v1;
      p0 = p0;
    }
    catch (InvalidOperationException)
    {
      p0 = p0;
    }
    finally
    {
      p0 = p0;
    }
    for (long i2 = 0; i2 < 3; i2++)
    {
      x -= (long)p0.C;
      p0 = p0;
      v1 = v1;
    }
    return x * 3 + y + JF4(v1) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T5(D5 p0, M3 p1, R3 p2, long x, long y)
  {
    p0.E = unchecked((double)(((long)p2.C) & 63));
    if (L.F3((L.F7(MkI5(x), MkW2(85), MkV2(39), MkI5(y)) * y), L.F39(p0, MkQ4((long)p1.C), (y - x)), ((long)p1.D & (long)p1.B), p2) < 66)
    {
      R3 v1 = p2;
    }
    p2 = L.F46(L.F18(L.F31(L.F19(MkF4(y)), p0, L.F39(p0, MkQ4(y), (long)p2.C)), L.F1(MkQ4(x), ((long)p1.C - x)), (L.F53(MkF4(y), (long)p0.C, MkI5(94)) & (long)p2.C), y), L.F38(L.F27(p1, MkB7(x)), L.F20(MkQ4(y))));
    D5 v2 = p0;
    v2 = v2;
    v2 = p0;
    y = x;
    for (long i3 = 0; i3 < 3; i3++)
    {
      for (long i4 = 0; i4 < 2; i4++)
      {
        p0 = MkD5(L.F53(L.F34(MkF4(x), MkW2((long)v2.D)), (long)v2.E, L.F37(MkW2((long)p2.A))));
        p1.B = unchecked((double)(((L.F16(p0, L.F34(MkF4(i3), MkW2(i4)), L.F30(p2, p0, p1, MkB7(y)), p0) & (long)v2.E)) & 63));
        try
        {
          AV2[(int)p2.C & 3] = L.F56(L.F54(MkB7(y), p1), MkM3(i3), p2);
          JR3(p2);
        }
        catch (InvalidOperationException)
        {
          p2 = ((long)v2.B < 44 ? L.F46(L.F52((long)p2.A, v2, MkU3(x), MkU3(i3)), 69) : MkR3(((long)p1.B & (long)p1.A)));
          x = (long)p2.C;
        }
      }
    }
    return x * 3 + y + JD5(v2) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T6(D5 p0, long x, long y)
  {
    p0 = p0;
    try
    {
      p0 = p0;
    }
    catch (InvalidOperationException)
    {
      p0 = MkD5(3);
    }
    x ^= (long)p0.C;
    p0 = p0;
    if (JD5(p0) == (long)p0.C)
    {
      y = 47;
    }
    p0 = p0;
    p0 = p0;
    x ^= (((long)p0.C ^ (long)p0.C) ^ JD5(p0));
    return x * 3 + y + JD5(p0) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T7(U3 p0, Q4 p1, long x, long y)
  {
    D5 v1 = MkD5((long)p0.A);
    I5 v2 = L.F37(L.F43(L.F47(MkF4(x), p0, L.F49(MkI5(y)), (long)p0.A), L.F29(p1, L.F39(v1, p1, (long)p1.B), p1), p1));
    y += L.F3(L.F53(L.F34(MkF4(56), MkW2(95)), (long)p1.C, v2), L.F49(MkI5(L.F48(p1, MkM3((long)p1.D)))), (((long)v1.E * (long)p1.D) + 93), MkR3(L.F12(MkW2((long)p1.C))));
    p0.D = unchecked((int)(((long)v1.E) & 63));
    v2.A = unchecked((int)(((long)v1.E) & 63));
    v2.A = unchecked((int)((L.F40(L.F22(L.F22(MkB7(15), MkR3(x)), L.F46(MkF4((long)v1.E), L.F33(MkV2((long)v1.A), (long)v1.D))), p1)) & 63));
    p0 = ((JI5(v2) * L.F16(v1, MkF4(x), (long)p1.B, v1)) < 93 ? p0 : p0);
    try
    {
      if (L.F45(JI5(v2), L.F14(MkM3(x), MkQ4(x), MkF4((long)p1.D)), (long)v1.E) != x)
      {
        try
        {
          x -= 55;
        }
        catch (InvalidOperationException)
        {
          y -= L.F10((L.F30(MkR3(3), MkD5(y), MkM3(x), MkB7(x)) ^ L.F12(MkW2(y))), L.F46(L.F34(MkF4(x), MkW2(y)), (long)p0.A), (long)v1.C);
          V2 v3 = L.F36(L.F22(L.F47(MkF4((long)p1.B), MkU3(y), (long)v1.E, x), L.F46(MkF4((long)v2.B), (x * x))));
        }
        v2 = v2;
      }
    }
    catch (InvalidOperationException)
    {
      AF4[(int)v1.D & 3] = L.F52((x + (long)p1.A), v1, p0, p0);
    }
    return x * 3 + y + JQ4(p1) + JD5(v1) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T8(F4 p0, F4 p1, F4 p2, long x, long y)
  {
    try
    {
      p0 = L.F52(((long)p0.C ^ L.F11(MkI5(x), (87 + x), ((long)p2.A - (long)p0.B), L.F30(MkR3((long)p1.C), MkD5(51), MkM3(x), MkB7(17)))), MkD5((long)p0.C), L.F13(L.F31(L.F8(p0), MkD5(49), (long)p0.C), L.F13(MkQ4((long)p2.C), MkU3(x), (long)p0.A), x), L.F1(L.F2(x, MkM3(13), (long)p0.C), y));
      x = (long)p1.C;
    }
    catch (InvalidOperationException)
    {
      U3 v1 = L.F1(L.F31(y, MkD5(IF4(p0)), L.F40(MkB7((long)p2.C), MkQ4((long)p2.C))), L.F59(MkD5((long)p2.C)));
    }
    p1 = p0;
    V2 v2 = L.F24(L.F6(L.F13(MkQ4(57), MkU3(13), (long)p2.A), (long)p1.C));
    v2 = v2;
    p2 = p0;
    Q4 v3 = L.F2(((long)v2.A - (long)v2.A), L.F29(L.F31((5 ^ y), MkD5((long)p0.A), L.F49(MkI5(69))), L.F20(MkQ4(y)), MkQ4((50 ^ (long)p2.B))), ((long)v2.A * (((long)p0.B ^ (long)p1.A) ^ (long)p0.A)));
    y += (long)p0.D;
    for (long i4 = 0; i4 < 4; i4++)
    {
      R3 v5 = L.F46(L.F52((long)v2.B, MkD5(93), L.F1(v3, L.F40(MkB7((long)v3.C), v3)), L.F1(v3, L.F48(v3, MkM3((long)v3.B)))), (long)p1.D);
    }
    y += L.F3((long)v2.B, (long)v3.C, ((long)v3.A - (L.F57(v2, p0, (long)v2.B, 89) * L.F10(9, MkR3((long)v3.A), y))), L.F46(L.F34(p0, MkW2((long)v2.A)), L.F10(L.F3(71, y, (long)p2.D, MkR3((long)v3.D)), MkR3(y), (long)v2.B)));
    for (long i6 = 0; i6 < 3; i6++)
    {
      x += L.F48(v3, L.F29(v3, L.F20(v3), v3));
    }
    return x * 3 + y + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T9(D5 p0, D5 p1, long x, long y)
  {
    p0 = p0;
    AL[(int)p0.B & 7] += L.F9((long)p0.C, p0, (long)p1.E, L.F26(MkW2(y), p1, 72));
    x += (((long)p1.A + ((long)p1.E * L.F30(MkR3((long)p0.C), p0, MkM3(y), MkB7(55)))) - (long)p1.C);
    p0 = AD5[x & 3];
    try
    {
      p1 = p0;
    }
    catch (InvalidOperationException)
    {
      y += (long)p1.E;
      D5 v1 = p0;
    }
    return x * 3 + y + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T10(V2 p0, I5 p1, long x, long y)
  {
    y += L.F32(L.F15(p1, L.F49(p1), L.F23(MkD5((long)p1.C), L.F16(MkD5((long)p1.E), MkF4((long)p0.A), y, MkD5(x)), (long)p1.C)), L.F29(L.F31(JI5(p1), MkD5(x), (x + x)), (long)p1.C, L.F2((long)p0.B, MkM3(y), L.F19(MkF4(27)))), L.F5(L.F42(MkW2((long)p1.D), MkR3((long)p1.B), MkB7((long)p1.D), (long)p1.C), (long)p1.D, (11 - ((long)p1.A ^ 79))));
    AL[(int)p0.A & 7] ^= L.F7(p1, MkW2(30), p0, p1);
    x -= (L.F23(MkD5(x), 69, (long)p1.D) + ((long)p1.E - L.F9(L.F20(MkQ4((long)p1.A)), MkD5(x), (long)p0.B, (long)p1.D)));
    p1.A = unchecked((int)(((long)p0.B) & 63));
    p1 = p1;
    p1 = p1;
    return x * 3 + y + JV2(p0) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T11(I5 p0, U3 p1, long x, long y)
  {
    p0.B = unchecked((int)((IU3(p1)) & 63));
    p1 = L.F51(L.F43(L.F22(MkB7(50), MkR3((long)p0.E)), L.F29(MkQ4(24), ((long)p1.C - y), MkQ4((long)p0.B)), L.F2((long)p1.B, MkM3(x), (long)p1.D)), p1, L.F50(MkD5((45 - (long)p1.C))), L.F21(p1, x));
    M3 v1 = L.F29(L.F31((long)p0.E, MkD5(y), (L.F21(p1, (long)p0.C) * L.F45(y, MkM3((long)p0.D), 28))), (long)p1.B, L.F31((long)p0.B, MkD5((long)p0.A), ((long)p1.B - (long)p0.E)));
    I5 v2 = p0;
    try
    {
      p1.D = unchecked((int)((L.F59(MkD5((long)v2.B))) & 63));
    }
    catch (InvalidOperationException)
    {
      p1 = p1;
    }
    return x * 3 + y + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T12(M3 p0, W2 p1, long x, long y)
  {
    x = 71;
    AM3[(int)p0.C & 3] = L.F14(p0, MkQ4((long)p1.B), MkF4(y));
    p0.A = unchecked((int)((JM3(p0)) & 63));
    for (long i1 = 0; i1 < 3; i1++)
    {
      p1.B = unchecked((long)((y) & 63));
    }
    y ^= (long)p0.C;
    p0 = L.F29(L.F31((long)p0.A, MkD5((long)p0.D), JW2(p1)), (long)p0.D, MkQ4(((long)p1.B * L.F50(MkD5(y)))));
    D5 v2 = MkD5((long)p0.B);
    p1.A = unchecked((long)((((x ^ (long)p1.B) + L.F8(L.F34(MkF4(4), p1)))) & 63));
    try
    {
      v2 = MkD5((long)v2.C);
    }
    finally
    {
      AM3[y & 3] = p0;
    }
    v2 = AD5[x & 3];
    x = L.F5(L.F35(L.F37(p1), L.F13(MkQ4((long)p1.B), MkU3((long)p1.B), L.F10(y, MkR3((long)v2.B), x)), (long)p0.D), L.F32(L.F55(MkI5((long)p0.B), ((long)p1.B * x), (long)p1.A), p0, L.F0(p0, MkR3((long)p1.A))), (((long)v2.B & L.F16(v2, MkF4(x), x, v2)) & (long)p1.B));
    p0 = L.F14(p0, MkQ4(y), L.F34(L.F34(MkF4((long)p1.A), MkW2((long)p0.A)), p1));
    return x * 3 + y + JM3(p0) + JD5(v2) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T13(D5 p0, I5 p1, B7 p2, long x, long y)
  {
    if (L.F45((L.F20(MkQ4((long)p1.C)) + (long)p2.B), L.F29(MkQ4(55), ((long)p0.C - 63), MkQ4(x)), L.F40(p2, MkQ4(79))) < (long)p1.C)
    {
      M3 v1 = L.F14(L.F29(L.F2(L.F5(MkW2(7), x, x), MkM3(y), 37), (long)p1.B, L.F2((long)p2.G, MkM3(7), (long)p0.B)), L.F31((long)p0.A, p0, ((long)p0.B & (long)p1.C)), MkF4((long)p1.D));
      Q4 v2 = L.F31(L.F38((y == y ? MkI5(87) : p1), (long)p0.B), p0, ((long)p2.C ^ 71));
    }
    p1 = p1;
    p1 = L.F37(L.F42(L.F43(MkB7(y), MkM3(x), MkQ4(y)), L.F46(MkF4(88), (long)p1.D), p2, ((y * 8) - (long)p0.E)));
    y -= (long)p0.A;
    AW2[(int)p1.E & 3] = L.F55(p1, (long)p2.C, (x ^ y));
    F4 v3 = L.F18(L.F31(L.F33(MkV2(29), (long)p0.B), p0, L.F9(x, p0, (long)p0.B, y)), L.F1(L.F31((long)p0.A, MkD5((long)p2.C), L.F16(p0, MkF4(x), (long)p0.C, p0)), L.F23(p0, L.F30(MkR3((long)p0.A), p0, MkM3((long)p1.C), p2), L.F9(x, p0, 78, (long)p2.G))), JB7(p2), (L.F45((y ^ x), MkM3((long)p1.C), L.F49(p1)) + (long)p1.B));
    for (long i4 = 0; i4 < 3; i4++)
    {
      p2 = p2;
    }
    if ((long)p1.E == (long)p1.C)
    {
      p2 = p2;
    }
    y = 98;
    y ^= (((long)p1.C - L.F16(p0, MkF4(x), L.F45(54, MkM3(y), 85), p0)) * L.F12(L.F35(MkI5(x), MkU3((long)p1.C), L.F59(p0))));
    if (L.F8(L.F52(L.F8(v3), MkD5(16), MkU3((long)v3.C), MkU3(x))) > x)
    {
      y += (((long)v3.B - (long)p1.D) & (long)p2.F);
      I5 v5 = p1;
    }
    else
    {
      p0.B = unchecked((double)(((long)p1.C) & 63));
    }
    return x * 3 + y + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T14(I5 p0, long x, long y)
  {
    p0 = L.F27(L.F14(L.F29(MkQ4((long)p0.E), L.F32(MkW2((long)p0.D), MkM3((long)p0.C), x), MkQ4((long)p0.D)), L.F2((x * y), MkM3(x), II5(p0)), L.F52(x, MkD5((long)p0.A), MkU3((long)p0.D), MkU3(84))), L.F47(L.F18(MkQ4(16), MkU3((long)p0.B), (x - y), ((long)p0.B + 31)), L.F1(MkQ4(y), (long)p0.D), ((y + (long)p0.B) ^ (long)p0.D), ((long)p0.E * (long)p0.C)));
    try
    {
      for (long i1 = 0; i1 < 2; i1++)
      {
        F4 v2 = L.F52((long)p0.D, MkD5(L.F26(MkW2((long)p0.B), MkD5(y), L.F12(MkW2((long)p0.E)))), L.F13(L.F2(L.F16(MkD5(95), MkF4(x), i1, MkD5((long)p0.D)), MkM3((long)p0.C), ((long)p0.B * i1)), L.F51(MkW2((long)p0.E), MkU3(y), i1, L.F12(MkW2((long)p0.E))), L.F57(MkV2(y), MkF4((long)p0.C), L.F44(MkR3(60), 79), (long)p0.C)), L.F51(L.F55(p0, L.F49(p0), L.F11(p0, 82, y, (long)p0.E)), L.F13(MkQ4(i1), MkU3(83), (50 + y)), (long)p0.A, ((long)p0.E ^ (y + (long)p0.C))));
      }
      p0.D = unchecked((int)(((long)p0.A) & 63));
    }
    catch (InvalidOperationException)
    {
      F4 v3 = L.F34(L.F34(L.F52((long)p0.A, MkD5((long)p0.E), MkU3((long)p0.C), MkU3(37)), L.F35(p0, MkU3(x), (x * (long)p0.B))), MkW2((long)p0.E));
      try
      {
        y = y;
        x -= ((long)v3.D * (long)p0.A);
        if (y == y)
        {
          AW2[(int)p0.B & 3] = L.F55(p0, ((long)v3.A - x), 93);
          x += L.F11(((long)v3.A == x ? p0 : p0), 69, L.F45((long)p0.C, MkM3((long)p0.A), (long)p0.B), L.F3(L.F11(MkI5(x), (y - (long)p0.E), (long)p0.B, L.F21(MkU3(y), y)), L.F49(MkI5(34)), (long)v3.A, L.F46(v3, 97)));
        }
        else
        {
          x += L.F48(L.F31(L.F59(MkD5((long)p0.D)), MkD5(II5(p0)), L.F57(MkV2((long)p0.B), MkF4(y), (long)v3.D, ((long)v3.B - (long)v3.A))), L.F14(L.F29(MkQ4((long)v3.A), (x + 69), MkQ4(y)), MkQ4(((long)v3.A - (long)p0.A)), v3));
        }
      }
      finally
      {
        p0 = L.F27(L.F14(L.F29(MkQ4(x), L.F33(MkV2(78), (long)v3.B), MkQ4(y)), MkQ4((long)v3.C), v3), MkB7(L.F7(p0, MkW2((long)p0.C), MkV2(y), p0)));
        v3 = L.F18(L.F2((44 & ((long)p0.B + y)), L.F29(MkQ4(99), (y - x), MkQ4(x)), ((long)v3.D + (long)v3.D)), L.F13(L.F31(L.F39(MkD5((long)p0.D), MkQ4(x), y), MkD5((long)v3.B), L.F23(MkD5(32), (long)v3.B, (long)p0.D)), L.F1(MkQ4(x), 79), (long)p0.E), (48 * (long)p0.E), (L.F30(MkR3(y), MkD5(y), MkM3(y), MkB7(x)) * (L.F40(MkB7(y), MkQ4(x)) ^ L.F5(MkW2(y), (long)p0.D, 68))));
      }
    }
    return x * 3 + y + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T15(B7 p0, D5 p1, W2 p2, long x, long y)
  {
    try
    {
      p1 = p1;
      p2 = L.F43(p0, L.F29(L.F31(L.F0(MkM3(x), MkR3(y)), p1, L.F26(p2, p1, (long)p1.B)), (long)p1.C, L.F2((long)p2.B, MkM3(70), L.F54(p0, MkM3(y)))), L.F2((long)p1.E, L.F29(MkQ4(y), (long)p0.E, MkQ4(72)), (long)p0.G));
    }
    catch (InvalidOperationException)
    {
      for (long i1 = 0; i1 < 3; i1++)
      {
        p1 = p1;
      }
    }
    p0 = L.F47(L.F18(L.F2((long)p2.B, MkM3(85), (long)p1.A), L.F51(p2, MkU3(x), ((long)p1.A + (long)p0.E), L.F5(p2, 9, x)), (39 + (long)p1.E), L.F23(p1, L.F59(p1), L.F39(p1, MkQ4((long)p2.B), 47))), MkU3(((x - 31) * (x + y))), (L.F9((long)p2.B, p1, (long)p1.B, L.F59(p1)) - (long)p0.B), x);
    D5 v2 = ((long)p2.A != L.F5(p2, (long)p0.C, L.F26(p2, p1, 97)) ? p1 : p1);
    for (long i3 = 0; i3 < 2; i3++)
    {
      v2 = p1;
      AL[(int)p1.B & 7] += L.F26(MkW2(y), p1, (i3 - 62));
    }
    y += (long)p1.D;
    p0 = L.F47(L.F52(JB7(p0), p1, L.F51(p2, MkU3(y), L.F33(MkV2(x), x), (long)p1.A), L.F13(MkQ4(x), MkU3((long)v2.D), (long)p1.B)), L.F13(L.F31(L.F53(MkF4((long)p2.B), y, MkI5(99)), p1, L.F23(p1, y, (long)p0.D)), L.F1(MkQ4((long)v2.B), L.F9(x, v2, 66, x)), x), (((y ^ (long)p1.E) + (long)v2.C) - L.F49(MkI5((long)p0.G))), L.F20(L.F31(((long)p1.C & (long)p2.B), MkD5(x), 45)));
    Q4 v4 = L.F2((long)p2.A, L.F29(L.F31(L.F23(p1, x, (long)v2.C), MkD5(y), ((long)v2.B * x)), L.F3(y, (long)p0.E, (long)p0.C, MkR3(78)), L.F2((y - x), MkM3((long)p0.B), L.F59(v2))), y);
    if ((L.F40(p0, v4) + (long)v2.A) < x)
    {
      v4.C = unchecked((long)((y) & 63));
    }
    for (long i5 = 0; i5 < 2; i5++)
    {
      for (long i6 = 0; i6 < 2; i6++)
      {
        v2 = v2;
        x -= (JQ4(v4) - L.F50(p1));
        p0 = AB7[x & 3];
      }
      v4 = L.F31((L.F54(p0, MkM3(x)) - i5), (L.F28(MkV2((long)p2.A), MkM3(y), y, MkF4(i5)) < L.F26(p2, v2, y) ? v2 : (y < (long)v2.C ? MkD5((long)p1.A) : MkD5((long)p0.D))), y);
    }
    return x * 3 + y + JW2(p2) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T16(B7 p0, long x, long y)
  {
    y = (long)p0.B;
    B7 v1 = p0;
    B7 v2 = p0;
    v1.B = unchecked((long)(((long)v1.C) & 63));
    JB7(p0);
    AL[(int)v1.B & 7] += L.F30(MkR3(x), MkD5((long)p0.A), MkM3((long)p0.G), v1);
    v1 = v2;
    p0 = v2;
    try
    {
      p0 = v1;
    }
    catch (InvalidOperationException)
    {
      p0 = v2;
    }
    if (L.F50(MkD5(L.F53(MkF4(10), x, MkI5((long)p0.F)))) != IB7(v1))
    {
      x = (L.F16(MkD5(L.F11(MkI5(2), x, 22, (long)v1.A)), MkF4((long)v2.C), (long)v2.A, MkD5((long)v2.F)) - (long)p0.E);
    }
    return x * 3 + y + JB7(p0) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T17(V2 p0, long x, long y)
  {
    p0.B = unchecked((int)((x) & 63));
    p0 = p0;
    p0 = p0;
    x ^= 44;
    for (long i1 = 0; i1 < 3; i1++)
    {
      p0 = p0;
      p0 = p0;
      y -= 96;
    }
    if ((y & (long)p0.B) < L.F48(L.F31(L.F39(MkD5(y), MkQ4((long)p0.B), (long)p0.A), MkD5(x), ((long)p0.A & y)), L.F29(MkQ4(y), (long)p0.B, MkQ4(y))))
    {
      p0.B = unchecked((int)((L.F23(MkD5(((long)p0.B * (long)p0.A)), 75, (long)p0.B)) & 63));
    }
    p0 = p0;
    x = (long)p0.B;
    p0 = L.F36(L.F47(L.F18(MkQ4(y), MkU3(69), L.F45(x, MkM3((long)p0.B), 82), (long)p0.B), L.F1(MkQ4((long)p0.A), (long)p0.A), y, (long)p0.A));
    return x * 3 + y + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T18(D5 p0, V2 p1, B7 p2, long x, long y)
  {
    if ((((long)p0.D - y) + L.F33(p1, L.F57(p1, MkF4((long)p2.G), y, y))) == (IV2(p1) * JD5(p0)))
    {
      D5 v1 = p0;
    }
    p0 = p0;
    y += y;
    p2 = p2;
    B7 v2 = p2;
    y = IV2(p1);
    x += L.F38(L.F37(L.F55(MkI5(34), (long)p2.B, L.F26(MkW2(x), p0, y))), 63);
    return x * 3 + y + JD5(p0) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T19(W2 p0, F4 p1, F4 p2, long x, long y)
  {
    p2 = L.F52((IF4(p1) * (long)p1.B), MkD5(86), L.F51(p0, MkU3(L.F45(0, MkM3((long)p1.A), 56)), L.F12(p0), (x - (long)p1.B)), L.F13(L.F2(L.F0(MkM3((long)p2.D), MkR3(x)), MkM3(x), L.F21(MkU3(x), x)), L.F1(MkQ4(x), JF4(p2)), (long)p2.B));
    x ^= y;
    x ^= (long)p0.A;
    x -= (long)p2.B;
    p0 = p0;
    V2 v1 = L.F17(L.F37(p0), L.F27(L.F29(MkQ4(56), (x ^ (long)p2.B), MkQ4(22)), L.F47(p2, MkU3((long)p1.C), (long)p1.B, L.F28(MkV2(x), MkM3((long)p0.B), x, p2))));
    if (L.F11(L.F37(MkW2(31)), ((long)p2.C + L.F44(MkR3(x), 57)), (long)p0.B, x) != L.F41(MkR3(x)))
    {
      v1 = v1;
    }
    else
    {
      try
      {
        p2 = L.F18(MkQ4((long)p0.A), L.F51(L.F43(MkB7((long)p1.C), MkM3((long)v1.A), MkQ4(5)), L.F1(MkQ4(x), ((long)p2.B + 88)), L.F45(y, MkM3(y), y), 15), (((x * 16) & JW2(p0)) - (long)p1.B), (L.F40(MkB7(32), MkQ4((long)p0.A)) + L.F9((long)p1.A, MkD5(91), (long)v1.B, (long)p1.B)));
      }
      catch (InvalidOperationException)
      {
        x = (long)p0.B;
        R3 v2 = L.F46(L.F18(L.F31((long)v1.A, MkD5(69), (long)p0.A), L.F51(p0, MkU3(x), L.F0(MkM3(y), MkR3((long)v1.B)), L.F5(p0, (long)p2.A, y)), L.F19(MkF4(65)), ((long)p0.B - IV2(v1))), (long)p2.D);
      }
      finally
      {
        if (L.F21(L.F51(MkW2((long)p0.A), MkU3(y), ((long)p2.A & (long)v1.A), y), (long)p0.A) != y)
        {
          x = 83;
          y += (IV2(v1) - L.F21(L.F13(MkQ4(57), MkU3((long)p2.B), (x - y)), (long)p1.B));
        }
      }
      Q4 v3 = L.F2((long)p0.A, L.F14(L.F14(MkM3((long)p0.B), MkQ4(x), MkF4(28)), L.F31(L.F3(y, 14, (long)p0.A, MkR3((long)p2.B)), MkD5(y), (long)v1.B), p2), (long)p0.B);
    }
    return x * 3 + y + JF4(p1) + JV2(v1) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T20(W2 p0, W2 p1, long x, long y)
  {
    for (long i1 = 0; i1 < 4; i1++)
    {
      p0 = p1;
    }
    p1 = p1;
    p0.A = unchecked((long)(((long)p1.A) & 63));
    try
    {
      if (y < (long)p0.A)
      {
        try
        {
          x += L.F26(p1, MkD5(L.F54(MkB7(x), MkM3(x))), L.F12(p1));
        }
        catch (InvalidOperationException)
        {
          p1.B = unchecked((long)(((long)p1.B) & 63));
        }
      }
      else
      {
        p0 = L.F43(L.F47(L.F52(6, MkD5(43), MkU3((long)p1.B), MkU3(x)), L.F51(p0, MkU3(33), L.F44(MkR3(y), (long)p0.B), (long)p0.A), y, (L.F12(p1) * L.F41(MkR3(y)))), L.F14(L.F14(MkM3((long)p1.A), MkQ4(x), MkF4(x)), L.F2(L.F7(MkI5(87), p0, MkV2(y), MkI5((long)p0.A)), MkM3((long)p0.B), IW2(p1)), L.F18(MkQ4(x), MkU3(y), (long)p1.B, L.F0(MkM3((long)p1.A), MkR3(y)))), L.F31((long)p0.B, MkD5((y & y)), (long)p0.A));
        if ((long)p1.A < L.F7(L.F37(p1), p0, L.F56((y & x), MkM3((long)p1.B), MkR3((long)p1.A)), L.F27(MkM3(23), MkB7(95))))
        {
          p1 = L.F15(L.F37(L.F35(MkI5((long)p0.A), MkU3(y), L.F49(MkI5(x)))), L.F0(L.F29(MkQ4((long)p0.B), (y + x), MkQ4((long)p1.A)), L.F46(MkF4((long)p1.A), y)), 30);
        }
        else
        {
          p0 = p0;
        }
      }
      y = L.F40(L.F47(L.F18(MkQ4(38), MkU3((long)p1.B), L.F20(MkQ4((long)p0.B)), L.F12(p0)), L.F51(p1, MkU3(x), L.F32(p1, MkM3(96), x), L.F26(p1, MkD5(14), 6)), y, (long)p0.B), L.F31((long)p0.A, MkD5((long)p0.A), L.F48(MkQ4(y), MkM3(x))));
      R3 v2 = L.F46(L.F18(L.F31(((long)p1.B & (long)p1.A), MkD5(5), L.F33(MkV2((long)p1.A), x)), L.F1(MkQ4(78), 13), L.F54(MkB7(x), MkM3(65)), L.F28(MkV2(x), MkM3((long)p0.A), ((long)p1.A + 16), MkF4(y))), (long)p0.A);
    }
    catch (InvalidOperationException)
    {
      x += JW2(p0);
      try
      {
        AW2[y & 3] = p1;
        W2 v3 = L.F55(L.F37(p1), (41 & x), (long)p1.B);
        U3 v4 = L.F1(MkQ4(((y & y) ^ (long)p1.A)), ((long)p0.B * (long)p1.B));
      }
      finally
      {
        y += x;
      }
    }
    return x * 3 + y + JW2(p1) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T21(D5 p0, R3 p1, D5 p2, long x, long y)
  {
    y += (long)p0.A;
    try
    {
      V2 v1 = L.F24(L.F17(L.F27(MkM3((long)p0.B), MkB7(y)), MkI5(((long)p0.D & (long)p0.D))));
      p2 = p0;
      p2.E = unchecked((double)((L.F33(v1, L.F33(v1, (long)p1.A))) & 63));
    }
    finally
    {
      R3 v2 = L.F46(L.F18(MkQ4(22), L.F13(MkQ4((long)p2.C), MkU3(92), (long)p1.C), L.F9(((long)p0.B * (long)p1.A), MkD5((long)p1.A), (long)p2.B, (long)p0.E), (long)p0.E), y);
    }
    p1 = p1;
    return x * 3 + y + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T22(M3 p0, long x, long y)
  {
    p0 = L.F14(L.F29(L.F31(JM3(p0), MkD5((long)p0.D), (long)p0.D), (long)p0.D, L.F2((long)p0.A, p0, L.F30(MkR3((long)p0.B), MkD5(x), p0, MkB7(34)))), L.F2((y - (long)p0.C), p0, L.F0(p0, MkR3((long)p0.B))), L.F52((JM3(p0) - L.F3((long)p0.A, x, 22, MkR3(41))), MkD5(x), L.F1(MkQ4(y), y), L.F51(MkW2((long)p0.D), MkU3((long)p0.C), ((long)p0.D & (long)p0.D), L.F23(MkD5(54), 72, x))));
    if (L.F16(MkD5((long)p0.B), L.F52(((long)p0.A * (long)p0.C), MkD5((long)p0.C), MkU3((long)p0.A), MkU3((long)p0.A)), (long)p0.A, MkD5(JM3(p0))) != L.F19(L.F52((x * 31), MkD5((long)p0.B), MkU3((long)p0.D), MkU3(66))))
    {
      p0 = L.F14(p0, L.F2((long)p0.D, L.F14(MkM3((long)p0.D), MkQ4(39), MkF4(x)), (long)p0.B), L.F18(L.F31(20, MkD5((long)p0.C), L.F5(MkW2(y), 87, 42)), L.F51(MkW2((long)p0.B), MkU3(x), (93 ^ x), 67), L.F8(MkF4((long)p0.B)), x));
      if ((long)p0.D > y)
      {
        p0 = p0;
        try
        {
          p0.C = unchecked((short)(((long)p0.D) & 63));
          y += L.F26(L.F42(MkW2((long)p0.C), L.F46(MkF4(x), 37), MkB7(IM3(p0)), IM3(p0)), MkD5(L.F23(MkD5((long)p0.C), 63, x)), 0);
        }
        catch (InvalidOperationException)
        {
          p0 = L.F14(p0, L.F31(((x * (long)p0.A) + L.F23(MkD5((long)p0.D), 0, (long)p0.B)), MkD5(JM3(p0)), ((long)p0.D * L.F21(MkU3((long)p0.C), y))), L.F18(L.F2((long)p0.A, p0, L.F48(MkQ4((long)p0.B), p0)), L.F1(MkQ4((long)p0.C), (long)p0.B), L.F16(MkD5(x), MkF4(y), 54, MkD5((long)p0.A)), L.F48(MkQ4(39), MkM3(x))));
          p0.B = unchecked((double)(((long)p0.B) & 63));
        }
      }
    }
    p0 = p0;
    p0 = p0;
    return x * 3 + y + JM3(p0) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T23(R3 p0, long x, long y)
  {
    if (x == (long)p0.B)
    {
      p0 = MkR3(74);
      for (long i1 = 0; i1 < 2; i1++)
      {
        p0 = p0;
        try
        {
          p0 = L.F46(L.F34(L.F18(MkQ4((long)p0.B), MkU3((long)p0.B), (long)p0.A, i1), L.F35(MkI5((long)p0.B), MkU3(35), (long)p0.B)), i1);
          x -= IR3(p0);
          y += (long)p0.B;
        }
        catch (InvalidOperationException)
        {
          W2 v2 = MkW2((long)p0.C);
          R3 v3 = MkR3(y);
        }
      }
    }
    else
    {
      y -= 10;
    }
    return x * 3 + y + JR3(p0) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T24(Q4 p0, Q4 p1, V2 p2, long x, long y)
  {
    if (((long)p2.B * (long)p0.A) == L.F10(42, L.F46(MkF4((long)p2.A), JV2(p2)), (long)p2.B))
    {
      p2 = p2;
    }
    B7 v1 = L.F22(L.F47(L.F18(MkQ4((long)p2.A), MkU3((long)p0.A), JQ4(p0), (15 + (long)p1.C)), L.F13(p0, MkU3((long)p1.D), L.F40(MkB7(x), p0)), L.F0(MkM3(22), MkR3(69)), (long)p2.A), L.F46(L.F52(((long)p0.A & (long)p0.D), MkD5((long)p2.A), MkU3((long)p1.D), MkU3(y)), (long)p0.C));
    for (long i2 = 0; i2 < 2; i2++)
    {
      p2 = p2;
      p1 = p1;
    }
    p0 = p1;
    return x * 3 + y + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T25(F4 p0, long x, long y)
  {
    JF4(p0);
    if (38 > JF4(p0))
    {
      y += 69;
    }
    if ((L.F23(MkD5(17), JF4(p0), (long)p0.A) ^ (long)p0.B) < y)
    {
      if ((long)p0.C == (long)p0.B)
      {
        p0 = MkF4((long)p0.D);
      }
      else
      {
        p0.D = unchecked((float)(((L.F0(L.F29(MkQ4(45), 25, MkQ4((long)p0.D)), L.F46(MkF4(x), y)) - L.F8(p0))) & 63));
        B7 v1 = L.F22(L.F22(L.F47(p0, MkU3(y), (long)p0.D, (long)p0.D), L.F46(p0, y)), L.F46(p0, (long)p0.C));
      }
    }
    else
    {
      try
      {
        U3 v2 = L.F51(L.F35(L.F27(MkM3(x), MkB7(x)), L.F1(MkQ4((long)p0.D), 75), (long)p0.B), MkU3((L.F11(MkI5((long)p0.C), x, x, (long)p0.D) ^ x)), 11, L.F48(L.F31(JF4(p0), MkD5(26), IF4(p0)), L.F14(MkM3(y), MkQ4((long)p0.A), MkF4(79))));
        v2 = MkU3((long)v2.D);
        U3 v3 = v2;
      }
      catch (InvalidOperationException)
      {
        p0.C = unchecked((float)(((long)p0.D) & 63));
      }
      try
      {
        p0 = p0;
        try
        {
          y -= L.F48(L.F31((long)p0.C, MkD5(7), ((long)p0.C * (long)p0.C)), L.F29(L.F31(x, MkD5(y), L.F44(MkR3((long)p0.D), x)), (long)p0.D, L.F2(((long)p0.C - (long)p0.C), MkM3(x), L.F59(MkD5(x)))));
          y += 68;
          p0 = L.F18(MkQ4(IF4(p0)), L.F13(L.F31(y, MkD5(32), (long)p0.C), L.F1(MkQ4(16), x), y), (long)p0.A, (long)p0.A);
        }
        catch (InvalidOperationException)
        {
          x ^= L.F44(MkR3(x), (long)p0.C);
        }
      }
      catch (InvalidOperationException)
      {
        V2 v4 = L.F25(L.F27(L.F14(MkM3((long)p0.C), MkQ4(y), p0), L.F22(MkB7((long)p0.B), MkR3(x))));
      }
      finally
      {
        y = L.F41(L.F46(p0, L.F28(MkV2((long)p0.C), MkM3(x), (long)p0.D, p0)));
      }
    }
    return x * 3 + y + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T26(U3 p0, long x, long y)
  {
    if (L.F39(MkD5(L.F38(MkI5(67), x)), L.F31((long)p0.C, MkD5(y), (y & 20)), (long)p0.D) == (long)p0.B)
    {
      V2 v1 = L.F17(L.F27(L.F14(MkM3((long)p0.D), MkQ4(42), MkF4((long)p0.B)), L.F47(MkF4((long)p0.A), MkU3((long)p0.B), L.F12(MkW2(x)), (y ^ 59))), L.F37(L.F42(MkW2(y), MkR3((long)p0.C), MkB7((long)p0.B), (x * (long)p0.D))));
    }
    try
    {
      Q4 v2 = L.F31(L.F41(L.F46(MkF4((long)p0.D), L.F54(MkB7((long)p0.A), MkM3((long)p0.C)))), MkD5(((long)p0.B + (long)p0.B)), y);
      AB7[(int)p0.A & 3] = L.F47(MkF4((long)p0.B), p0, (y - 37), (long)p0.B);
    }
    catch (InvalidOperationException)
    {
      p0 = AU3[x & 3];
    }
    for (long i3 = 0; i3 < 2; i3++)
    {
      p0.B = unchecked((float)((L.F33(MkV2(L.F50(MkD5(19))), L.F12(MkW2((long)p0.B)))) & 63));
      try
      {
        p0 = p0;
        y += ((y & (JU3(p0) + (y - i3))) & x);
        x = (((long)p0.A * L.F28(MkV2(86), MkM3(y), 2, MkF4(94))) * (long)p0.B);
      }
      catch (InvalidOperationException)
      {
        p0.A = unchecked((float)(((x - L.F16(MkD5((long)p0.B), L.F52((long)p0.B, MkD5(24), MkU3((long)p0.B), p0), (((long)p0.D & (long)p0.D) * L.F49(MkI5(32))), MkD5((long)p0.A)))) & 63));
        p0 = L.F13(L.F2((long)p0.C, L.F14(MkM3(46), MkQ4((long)p0.D), MkF4(y)), (long)p0.B), p0, (long)p0.A);
      }
      x ^= x;
    }
    return x * 3 + y + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T27(D5 p0, long x, long y)
  {
    p0 = p0;
    p0 = p0;
    x -= L.F26(L.F43(MkB7(L.F32(MkW2(y), MkM3((long)p0.E), 75)), L.F14(MkM3((long)p0.A), MkQ4((long)p0.A), MkF4(x)), L.F2(x, MkM3((long)p0.C), (long)p0.C)), p0, L.F9(97, p0, (long)p0.B, 88));
    p0 = p0;
    p0 = p0;
    U3 v1 = L.F13(L.F2(ID5(p0), L.F29(MkQ4((long)p0.D), L.F16(p0, MkF4(63), (long)p0.E, p0), MkQ4((long)p0.B)), ((long)p0.D - y)), L.F13(L.F2((long)p0.E, MkM3(28), L.F30(MkR3(y), p0, MkM3((long)p0.E), MkB7(36))), MkU3(x), ((long)p0.A - (long)p0.B)), 99);
    v1 = L.F1(MkQ4(L.F41(MkR3(y))), L.F10((long)v1.C, L.F46(MkF4((long)v1.B), L.F5(MkW2((long)p0.A), y, (long)p0.A)), ((long)p0.A ^ (long)v1.C)));
    p0.B = unchecked((double)(((long)v1.A) & 63));
    v1.D = unchecked((int)((L.F20(L.F31(((long)p0.B + (y * (long)v1.D)), (x == (long)p0.B ? p0 : p0), 10))) & 63));
    for (long i2 = 0; i2 < 3; i2++)
    {
      x += (long)v1.B;
      if (ID5(p0) != L.F3(IU3(v1), (long)v1.A, y, L.F46(MkF4((long)v1.B), (i2 ^ (long)v1.A))))
      {
        try
        {
          v1 = v1;
          D5 v3 = (((long)p0.C ^ i2) < x ? p0 : p0);
        }
        catch (InvalidOperationException)
        {
          MD5(ref p0);
        }
        p0 = p0;
      }
      else
      {
        JU3(v1);
      }
    }
    return x * 3 + y + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T28(F4 p0, F4 p1, long x, long y)
  {
    AL[(int)p0.B & 7] += L.F19(p0);
    Q4 v1 = L.F2((long)p0.A, L.F14(L.F29(MkQ4(42), JF4(p1), MkQ4(x)), L.F31(L.F28(MkV2((long)p1.B), MkM3(y), 66, p0), MkD5(y), JF4(p0)), MkF4((long)p0.D)), 84);
    p1 = L.F18(L.F31(((long)p0.A - (long)v1.C), MkD5((long)p1.C), IF4(p1)), L.F51(L.F43(MkB7(51), MkM3(45), v1), L.F1(v1, (long)v1.A), 94, L.F5(MkW2(x), L.F45((long)p1.C, MkM3((long)p0.A), x), 40)), L.F28(L.F58(x, MkF4(y), ((long)p1.C + (long)p0.D), MkV2(x)), L.F29(v1, (y - x), v1), (long)v1.B, p1), (long)v1.C);
    V2 v2 = L.F25(L.F27(MkM3(L.F20(v1)), L.F22(MkB7(x), MkR3((long)p0.B))));
    try
    {
      for (long i3 = 0; i3 < 4; i3++)
      {
        p1 = p0;
        Q4 v4 = v1;
        x ^= (L.F12(L.F43(MkB7((long)v1.D), MkM3((long)v1.A), v1)) * (long)v2.B);
      }
      v1 = v1;
    }
    catch (InvalidOperationException)
    {
      if (JV2(v2) < (long)p1.C)
      {
        Q4 v5 = v1;
        W2 v6 = L.F55(L.F27(L.F29(MkQ4(x), L.F7(MkI5((long)v2.B), MkW2(89), v2, MkI5(83)), MkQ4(12)), L.F47(p0, MkU3(y), L.F45(x, MkM3(x), x), L.F57(v2, p0, y, 92))), (long)p1.B, (x - (((long)p0.D & (long)p1.D) - ((long)v1.D ^ 53))));
      }
      else
      {
        v2 = v2;
        Q4 v7 = L.F31((long)v2.B, MkD5(L.F59(MkD5((long)p0.B))), ((long)v2.A + (long)v1.B));
      }
      for (long i8 = 0; i8 < 3; i8++)
      {
        p1.B = unchecked((float)(((long)v1.D) & 63));
        v2.B = unchecked((int)((((long)v1.C - ((long)p0.C & (long)v2.B))) & 63));
        x ^= ((long)v2.B - ((long)v1.B - (long)p1.D));
      }
    }
    return x * 3 + y + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T29(B7 p0, Q4 p1, long x, long y)
  {
    D5 v1 = MkD5(y);
    x ^= (y * (long)p1.C);
    I5 v2 = L.F37(L.F43(p0, L.F14(MkM3(x), p1, MkF4(y)), p1));
    p1 = L.F2(L.F11(v2, (long)p1.B, L.F7(v2, MkW2(33), MkV2(x), v2), (long)p1.C), MkM3(L.F16(MkD5((long)v1.B), MkF4(x), L.F12(MkW2((long)v1.C)), MkD5(y))), (long)v1.A);
    v1.C = unchecked((double)((((long)p0.F + L.F21(L.F13(p1, MkU3(12), L.F39(v1, p1, (long)p1.B)), 29))) & 63));
    for (long i3 = 0; i3 < 3; i3++)
    {
      I5 v4 = v2;
    }
    x -= L.F3((long)p1.B, (long)p1.D, L.F10(L.F45((long)p1.D, MkM3(x), (y + y)), L.F46(MkF4((long)p0.D), y), ((long)v1.D & L.F5(MkW2((long)p0.F), (long)p0.G, (long)v2.E))), L.F46(L.F18(MkQ4(x), MkU3(47), IB7(p0), L.F32(MkW2(x), MkM3(y), (long)p1.C)), (long)p0.A));
    y -= L.F20(p1);
    v1 = v1;
    p1 = p1;
    if (L.F0(L.F14(MkM3(y), p1, MkF4(x)), L.F46(MkF4((long)p1.B), (long)p1.B)) > L.F5(L.F42(MkW2((long)v1.D), MkR3(x), p0, (long)p1.A), y, (long)v1.C))
    {
      MI5(ref v2);
      JD5(v1);
    }
    else
    {
      B7 v5 = p0;
    }
    return x * 3 + y + JQ4(p1) + JD5(v1) + JI5(v2) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T30(U3 p0, B7 p1, long x, long y)
  {
    y -= L.F41(L.F46(L.F34(MkF4(17), MkW2(3)), JU3(p0)));
    p1.F = unchecked((long)((L.F21(MkU3((long)p0.A), (long)p1.G)) & 63));
    try
    {
      p0.B = unchecked((float)(((long)p0.A) & 63));
    }
    finally
    {
      p0 = p0;
      B7 v1 = L.F22(p1, L.F46(L.F18(MkQ4(x), MkU3(85), (long)p1.B, x), (long)p0.A));
    }
    x += L.F5(L.F42(L.F35(MkI5((long)p0.A), p0, x), MkR3(L.F54(p1, MkM3(y))), p1, x), (long)p0.B, (long)p1.F);
    return x * 3 + y + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T31(D5 p0, U3 p1, W2 p2, long x, long y)
  {
    p1 = ((((long)p0.A * y) ^ 44) < JW2(p2) ? (95 == (long)p0.D ? L.F1(MkQ4(y), L.F32(p2, MkM3(y), x)) : MkU3((long)p2.A)) : p1);
    p1 = p1;
    p1 = L.F1(MkQ4(L.F21(p1, L.F21(p1, x))), L.F11(L.F27(MkM3((long)p2.A), MkB7(x)), (long)p1.B, (x ^ (long)p0.E), y));
    for (long i1 = 0; i1 < 2; i1++)
    {
      if ((long)p0.B == L.F44(MkR3(L.F16(p0, MkF4((long)p2.A), (long)p0.E, p0)), L.F54(MkB7(i1), MkM3((long)p0.C))))
      {
        Q4 v2 = L.F2(51, L.F14(L.F29(MkQ4(i1), (long)p2.B, MkQ4(y)), L.F31((68 & 88), p0, (long)p0.C), MkF4((long)p0.A)), L.F21(p1, L.F21(p1, (long)p0.C)));
        p0 = MkD5((L.F12(MkW2((long)p1.C)) + y));
      }
      for (long i3 = 0; i3 < 4; i3++)
      {
        p1 = L.F51(p2, p1, 93, L.F21(p1, (long)p2.B));
      }
    }
    if (L.F5(L.F35(MkI5(x), p1, L.F21(p1, (long)p0.E)), ((y ^ (long)p2.B) & (long)p2.B), x) == (L.F30(MkR3((long)p0.B), p0, MkM3(33), MkB7(y)) & (long)p0.E))
    {
      AF4[(int)p0.D & 3] = L.F52((long)p0.D, p0, p1, MkU3((long)p2.A));
      y -= L.F16(((long)p1.A < (long)p0.A ? p0 : ((long)p1.C != y ? MkD5((long)p1.B) : p0)), L.F34(L.F34(MkF4(x), p2), p2), (L.F44(MkR3((long)p0.A), L.F38(MkI5((long)p1.D), x)) * (long)p2.A), ((long)p1.D > L.F54(MkB7(x), MkM3(26)) ? (99 != (long)p1.C ? p0 : p0) : p0));
    }
    else
    {
      p2 = p2;
      p1 = MkU3((long)p1.A);
    }
    AW2[(int)p1.B & 3] = L.F35(MkI5(x), p1, (long)p0.C);
    p0.E = unchecked((double)((L.F40(L.F22(MkB7((long)p1.D), L.F46(MkF4((long)p1.C), L.F5(p2, x, (long)p0.C))), L.F31(((y * 47) - (long)p1.A), p0, L.F26(p2, p0, x)))) & 63));
    return x * 3 + y + JD5(p0) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T32(I5 p0, D5 p1, D5 p2, long x, long y)
  {
    D5 v1 = p2;
    V2 v2 = L.F17(p0, L.F27(L.F29(MkQ4(x), L.F39(v1, MkQ4(y), (long)p0.C), MkQ4(y)), L.F22(MkB7((long)p1.E), MkR3((long)p1.E))));
    AV2[(int)v2.B & 3] = L.F24(v2);
    try
    {
      AL[(int)p2.A & 7] += L.F50(p2);
      v1 = v1;
    }
    catch (InvalidOperationException)
    {
      if (x != (long)v2.B)
      {
        v2 = MkV2(JV2(v2));
      }
      U3 v3 = L.F51(L.F35(p0, L.F1(MkQ4((long)v1.E), (long)p0.C), ((y - y) & L.F49(p0))), L.F13(L.F2(L.F19(MkF4((long)p0.B)), MkM3(y), 36), L.F1(MkQ4((long)p0.A), y), L.F0(MkM3(y), MkR3(y))), ID5(p1), (L.F11(MkI5(x), ((long)p2.D + (long)p1.E), x, (long)p1.A) * L.F3((x - x), (long)p0.C, (long)v1.A, MkR3((long)p0.D))));
    }
    p0 = p0;
    v1.A = unchecked((double)(((long)v2.A) & 63));
    x -= (long)p2.A;
    p2 = v1;
    x -= L.F9((long)p0.A, (L.F16(p2, MkF4(71), x, v1) == JD5(v1) ? p2 : p1), L.F16(p1, L.F52((long)v1.C, p2, MkU3(2), MkU3((long)p1.B)), ((long)p2.A - ((long)p2.B * (long)p1.A)), p2), (long)v1.B);
    y ^= L.F23(((81 ^ x) != L.F32(MkW2(y), MkM3(75), (long)v1.E) ? p2 : v1), ((long)p0.D & L.F26(MkW2(x), p1, L.F26(MkW2(y), p1, y))), (long)p2.C);
    for (long i4 = 0; i4 < 4; i4++)
    {
      p2 = MkD5((long)p0.C);
      p0.D = unchecked((int)((JD5(p2)) & 63));
    }
    return x * 3 + y + JI5(p0) + JD5(v1) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T33(Q4 p0, W2 p1, long x, long y)
  {
    for (long i1 = 0; i1 < 2; i1++)
    {
      p1 = p1;
      R3 v2 = L.F46(L.F34(L.F52((long)p1.B, MkD5(x), MkU3((long)p1.A), MkU3((long)p0.A)), p1), L.F41(L.F46(MkF4((long)p0.A), (long)p0.D)));
      U3 v3 = L.F13(p0, MkU3(((long)v2.C * JQ4(p0))), L.F40(MkB7((long)p1.B), p0));
    }
    for (long i4 = 0; i4 < 4; i4++)
    {
      p0 = L.F2(L.F5(p1, L.F32(p1, MkM3(4), (long)p0.B), (long)p1.A), L.F29(p0, (L.F48(p0, MkM3(40)) * L.F19(MkF4((long)p0.A))), p0), i4);
      y += (long)p0.C;
    }
    R3 v5 = L.F46(L.F18(p0, L.F1(p0, 88), L.F39(MkD5(x), p0, (long)p0.B), L.F39(MkD5(x), p0, 30)), ((long)p0.D * ((long)p0.D + y)));
    x -= (long)v5.A;
    p0.D = unchecked((long)((x) & 63));
    p0 = p0;
    return x * 3 + y + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T34(D5 p0, long x, long y)
  {
    p0.E = unchecked((double)(((((long)p0.D ^ x) & (L.F28(MkV2(y), MkM3((long)p0.C), (long)p0.E, MkF4(x)) - L.F5(MkW2(y), 93, x)))) & 63));
    x ^= (long)p0.B;
    R3 v1 = L.F46(L.F18(L.F31(L.F53(MkF4(y), y, MkI5((long)p0.C)), MkD5(y), L.F39(p0, MkQ4((long)p0.B), y)), L.F1(MkQ4(1), L.F53(MkF4(y), x, MkI5((long)p0.A))), (long)p0.E, (long)p0.B), L.F3((long)p0.B, (81 * (long)p0.B), (long)p0.A, L.F46(MkF4(x), L.F38(MkI5(x), (long)p0.D))));
    v1 = v1;
    for (long i2 = 0; i2 < 4; i2++)
    {
      x ^= L.F33(L.F56(L.F48(MkQ4(32), MkM3((long)v1.B)), L.F14(MkM3(y), MkQ4(y), MkF4(63)), v1), (49 * (long)v1.B));
    }
    if (JR3(v1) != IR3(v1))
    {
      M3 v3 = L.F29(L.F31((long)v1.B, p0, L.F59(p0)), (long)v1.B, L.F2(ID5(p0), L.F29(MkQ4(y), (long)v1.A, MkQ4((long)p0.A)), L.F23(MkD5(33), L.F9(93, p0, x, y), L.F9((long)v1.B, p0, 66, y))));
      p0.E = unchecked((double)((((long)v1.C + L.F20(L.F2(L.F23(p0, (long)p0.C, 70), v3, (long)v3.A)))) & 63));
    }
    return x * 3 + y + JD5(p0) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T35(U3 p0, U3 p1, B7 p2, long x, long y)
  {
    p0 = L.F1(L.F2(L.F44(MkR3((long)p1.B), L.F20(MkQ4(14))), L.F14(MkM3((long)p1.A), MkQ4(y), MkF4(10)), L.F54(MkB7(y), MkM3(x))), (long)p2.A);
    I5 v1 = MkI5(L.F5(L.F42(MkW2(15), MkR3(7), MkB7(x), x), (long)p2.B, (L.F59(MkD5(y)) + (long)p1.C)));
    v1 = v1;
    p2 = p2;
    AW2[(int)v1.D & 3] = L.F35(v1, p1, L.F40(p2, MkQ4(y)));
    if ((long)p1.A == (long)p1.B)
    {
      p1 = p1;
      F4 v2 = L.F34(L.F52((long)p2.A, MkD5(L.F32(MkW2((long)v1.B), MkM3(1), y)), MkU3(L.F16(MkD5(44), MkF4((long)p2.F), 96, MkD5(12))), p0), L.F43(L.F22(p2, MkR3(y)), L.F29(MkQ4(x), L.F7(v1, MkW2(57), MkV2((long)p0.B), v1), MkQ4(x)), L.F31((long)p0.D, MkD5(y), L.F32(MkW2(73), MkM3(x), (long)p2.B))));
    }
    else
    {
      p2 = p2;
    }
    return x * 3 + y + JB7(p2) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T36(U3 p0, W2 p1, long x, long y)
  {
    try
    {
      p0 = L.F13(L.F2((L.F8(MkF4(x)) - 18), L.F29(MkQ4(x), (long)p0.B, MkQ4((long)p0.B)), (long)p1.A), L.F13(L.F2((y & 26), MkM3(45), (long)p1.A), p0, (long)p0.D), 48);
    }
    catch (InvalidOperationException)
    {
      y += (long)p1.A;
      p1 = MkW2((L.F33(MkV2(y), L.F53(MkF4(x), y, MkI5((long)p0.C))) & L.F20(MkQ4((long)p1.A))));
    }
    x -= (L.F40(L.F47(MkF4((long)p0.A), MkU3((long)p1.B), (x & y), L.F40(MkB7(y), MkQ4(y))), L.F2((x * y), MkM3(56), (long)p0.D)) + L.F26(L.F42(p1, MkR3(x), MkB7(x), L.F32(p1, MkM3(y), y)), MkD5(IU3(p0)), L.F19(MkF4(y))));
    p1 = p1;
    p1 = p1;
    AW2[(int)p0.D & 3] = L.F35(MkI5((long)p0.A), p0, x);
    p1 = MkW2(22);
    W2 v1 = p1;
    return x * 3 + y + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T37(B7 p0, long x, long y)
  {
    AB7[(int)p0.A & 3] = L.F22(p0, MkR3((long)p0.B));
    for (long i1 = 0; i1 < 4; i1++)
    {
      p0 = p0;
      p0 = L.F22(p0, L.F46(L.F34(MkF4((long)p0.E), MkW2(i1)), (long)p0.D));
    }
    U3 v2 = L.F1(L.F31(L.F19(MkF4(y)), MkD5(L.F5(MkW2(y), (long)p0.F, 98)), (JB7(p0) - (long)p0.A)), L.F39(MkD5((long)p0.G), L.F31(((long)p0.A * y), MkD5(x), (long)p0.A), ((long)p0.E + (long)p0.E)));
    y ^= (L.F3((long)v2.A, L.F41(MkR3(38)), 66, L.F46(MkF4((long)v2.A), (long)p0.B)) ^ x);
    p0 = p0;
    D5 v3 = MkD5(((long)v2.A * ((long)p0.A ^ (long)v2.B)));
    y += L.F44(L.F46(L.F34(MkF4(y), MkW2((long)v2.C)), L.F38(MkI5((long)p0.F), L.F8(MkF4(64)))), ((long)v2.C & y));
    p0.B = unchecked((long)((L.F40(L.F22(L.F22(MkB7(y), MkR3((long)v3.A)), L.F46(MkF4((long)v2.A), IB7(p0))), L.F31(((y & y) + L.F33(MkV2(x), y)), v3, L.F9((long)p0.B, v3, y, (long)v3.D)))) & 63));
    Q4 v4 = L.F2(L.F45(L.F3((long)v3.C, L.F20(MkQ4(y)), (17 & (long)v2.B), MkR3(y)), L.F29(MkQ4(y), (y * (long)v3.C), MkQ4(x)), ((5 * y) & x)), L.F14(L.F29(MkQ4(y), L.F48(MkQ4((long)v2.C), MkM3(46)), MkQ4(x)), L.F31((long)v2.C, MkD5(25), L.F54(p0, MkM3(15))), L.F52((long)p0.C, MkD5((long)p0.F), v2, v2)), ((long)v2.A - (long)v2.A));
    v3 = ((long)v2.D != (long)p0.G ? v3 : v3);
    v4 = MkQ4((JD5(v3) ^ L.F39(v3, v4, L.F39(v3, v4, y))));
    v2 = L.F51(L.F55(L.F27(MkM3((long)v3.B), p0), (long)v3.B, L.F53(MkF4(y), (long)v4.C, MkI5(y))), L.F51(L.F35(MkI5((long)v3.E), MkU3(x), (81 * 82)), v2, ID5(v3), L.F32(MkW2(23), MkM3(20), L.F0(MkM3((long)v3.D), MkR3((long)v3.B)))), (long)v2.D, (y ^ (31 + (y ^ y))));
    try
    {
      v2 = L.F13(L.F31((long)v4.C, ((long)v4.A == y ? v3 : v3), (long)v3.D), v2, x);
    }
    catch (InvalidOperationException)
    {
      v2.B = unchecked((float)(((long)v4.D) & 63));
      V2 v5 = L.F56((long)p0.B, MkM3(L.F45(((long)v2.B - (long)v2.B), MkM3(x), L.F32(MkW2((long)p0.C), MkM3(12), x))), L.F46(L.F34(MkF4(y), MkW2((long)v3.A)), y));
    }
    return x * 3 + y + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T38(M3 p0, M3 p1, long x, long y)
  {
    y -= (L.F28(L.F25(MkI5((long)p0.C)), L.F29(MkQ4((long)p1.B), L.F32(MkW2((long)p0.A), p0, (long)p1.C), MkQ4(20)), y, MkF4((y ^ 18))) * IM3(p1));
    B7 v1 = L.F22(L.F47(L.F52((long)p1.D, MkD5(24), MkU3(x), MkU3(61)), L.F51(MkW2(x), MkU3((long)p1.C), JM3(p1), L.F44(MkR3(35), 70)), (L.F12(MkW2((long)p1.A)) + ((long)p1.B * 63)), ((83 - y) - (9 ^ (long)p0.A))), L.F46(L.F52(63, MkD5(x), MkU3((long)p1.C), MkU3(36)), (y - (long)p1.B)));
    v1 = L.F22(v1, L.F46(L.F52(x, MkD5(81), MkU3(y), MkU3((long)p1.C)), L.F32(MkW2(x), p0, L.F30(MkR3(x), MkD5(x), p0, v1))));
    v1 = L.F22(L.F22(L.F22(v1, MkR3((long)p0.B)), L.F46(MkF4((long)v1.D), L.F7(MkI5(x), MkW2(x), MkV2((long)p1.C), MkI5((long)v1.B)))), L.F46(L.F18(MkQ4(y), MkU3(x), y, x), (long)v1.G));
    for (long i2 = 0; i2 < 4; i2++)
    {
      v1.A = unchecked((byte)((L.F12(L.F55(L.F37(MkW2((long)v1.G)), 64, L.F30(MkR3(x), MkD5(93), p0, v1)))) & 63));
    }
    p0 = AM3[x & 3];
    return x * 3 + y + JM3(p0) + JM3(p1) + AL[(int)x & 7];
  }
  [MethodImpl(MethodImplOptions.NoInlining)] static long T39(Q4 p0, M3 p1, long x, long y)
  {
    p1.B = unchecked((double)((L.F3((long)p1.B, 32, (long)p1.A, L.F46(L.F34(MkF4((long)p0.C), MkW2((long)p1.D)), (long)p1.B))) & 63));
    y ^= L.F50(MkD5((long)p0.B));
    try
    {
      D5 v1 = MkD5((long)p1.C);
    }
    catch (InvalidOperationException)
    {
      p0 = L.F2(L.F19(L.F34(MkF4(2), MkW2((long)p1.C))), MkM3(L.F16(MkD5(y), MkF4((long)p1.D), x, MkD5((long)p1.D))), L.F16(MkD5(L.F3(34, (long)p0.A, y, MkR3(13))), L.F18(MkQ4(x), MkU3(66), 12, IQ4(p0)), (long)p0.B, MkD5((x * x))));
    }
    x = (long)p1.A;
    for (long i2 = 0; i2 < 4; i2++)
    {
      if (L.F39(MkD5((long)p1.B), p0, L.F39(MkD5(x), p0, x)) != L.F8(L.F34(MkF4((long)p1.D), MkW2(x))))
      {
        try
        {
          p0 = p0;
          p1 = p1;
          p0 = p0;
        }
        catch (InvalidOperationException)
        {
          p0 = L.F2(x, p1, L.F30(MkR3((long)p1.A), MkD5((long)p0.A), p1, MkB7((long)p0.B)));
        }
        y -= L.F10(L.F23(MkD5(IM3(p1)), (L.F11(MkI5((long)p1.C), (long)p0.A, (long)p1.A, (long)p0.D) - y), (L.F7(MkI5(i2), MkW2(i2), MkV2(x), MkI5((long)p1.C)) * L.F9((long)p1.D, MkD5(x), 71, (long)p0.B))), L.F46(L.F52((long)p0.C, MkD5((long)p0.D), MkU3((long)p1.B), MkU3(x)), L.F44(MkR3(i2), (x - (long)p0.C))), L.F7(L.F27(p1, MkB7(y)), L.F43(MkB7((long)p0.D), p1, p0), MkV2(JM3(p1)), L.F37(MkW2(i2))));
      }
      else
      {
        p1 = L.F14(p1, L.F31((long)p1.B, MkD5((8 * (long)p1.B)), (long)p1.B), L.F34(L.F52((long)p0.B, MkD5(i2), MkU3((long)p0.A), MkU3(x)), L.F42(MkW2(y), MkR3((long)p1.C), MkB7(x), (long)p1.A)));
      }
    }
    return x * 3 + y + JQ4(p0) + AL[(int)x & 7];
  }
  static int Main(string[] a) {
    for (int r = 0; r < 12; r++) {
      { string s; try { s = T0(MkI5(r * 3 + 0), MkB7(r * 4 + 0), MkF4(r * 5 + 0), r, 0).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("0 " + r + " " + s); }
      { string s; try { s = T1(MkB7(r * 3 + 1), r, 1).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("1 " + r + " " + s); }
      { string s; try { s = T2(MkV2(r * 3 + 2), MkM3(r * 4 + 2), MkR3(r * 5 + 2), r, 2).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("2 " + r + " " + s); }
      { string s; try { s = T3(MkF4(r * 3 + 3), MkR3(r * 4 + 3), r, 3).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("3 " + r + " " + s); }
      { string s; try { s = T4(MkD5(r * 3 + 4), r, 4).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("4 " + r + " " + s); }
      { string s; try { s = T5(MkD5(r * 3 + 5), MkM3(r * 4 + 5), MkR3(r * 5 + 5), r, 5).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("5 " + r + " " + s); }
      { string s; try { s = T6(MkD5(r * 3 + 6), r, 6).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("6 " + r + " " + s); }
      { string s; try { s = T7(MkU3(r * 3 + 0), MkQ4(r * 4 + 0), r, 7).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("7 " + r + " " + s); }
      { string s; try { s = T8(MkF4(r * 3 + 1), MkF4(r * 4 + 1), MkF4(r * 5 + 1), r, 8).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("8 " + r + " " + s); }
      { string s; try { s = T9(MkD5(r * 3 + 2), MkD5(r * 4 + 2), r, 9).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("9 " + r + " " + s); }
      { string s; try { s = T10(MkV2(r * 3 + 3), MkI5(r * 4 + 3), r, 10).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("10 " + r + " " + s); }
      { string s; try { s = T11(MkI5(r * 3 + 4), MkU3(r * 4 + 4), r, 11).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("11 " + r + " " + s); }
      { string s; try { s = T12(MkM3(r * 3 + 5), MkW2(r * 4 + 5), r, 12).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("12 " + r + " " + s); }
      { string s; try { s = T13(MkD5(r * 3 + 6), MkI5(r * 4 + 6), MkB7(r * 5 + 6), r, 13).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("13 " + r + " " + s); }
      { string s; try { s = T14(MkI5(r * 3 + 0), r, 14).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("14 " + r + " " + s); }
      { string s; try { s = T15(MkB7(r * 3 + 1), MkD5(r * 4 + 1), MkW2(r * 5 + 1), r, 15).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("15 " + r + " " + s); }
      { string s; try { s = T16(MkB7(r * 3 + 2), r, 16).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("16 " + r + " " + s); }
      { string s; try { s = T17(MkV2(r * 3 + 3), r, 17).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("17 " + r + " " + s); }
      { string s; try { s = T18(MkD5(r * 3 + 4), MkV2(r * 4 + 4), MkB7(r * 5 + 4), r, 18).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("18 " + r + " " + s); }
      { string s; try { s = T19(MkW2(r * 3 + 5), MkF4(r * 4 + 5), MkF4(r * 5 + 5), r, 19).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("19 " + r + " " + s); }
      { string s; try { s = T20(MkW2(r * 3 + 6), MkW2(r * 4 + 6), r, 20).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("20 " + r + " " + s); }
      { string s; try { s = T21(MkD5(r * 3 + 0), MkR3(r * 4 + 0), MkD5(r * 5 + 0), r, 21).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("21 " + r + " " + s); }
      { string s; try { s = T22(MkM3(r * 3 + 1), r, 22).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("22 " + r + " " + s); }
      { string s; try { s = T23(MkR3(r * 3 + 2), r, 23).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("23 " + r + " " + s); }
      { string s; try { s = T24(MkQ4(r * 3 + 3), MkQ4(r * 4 + 3), MkV2(r * 5 + 3), r, 24).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("24 " + r + " " + s); }
      { string s; try { s = T25(MkF4(r * 3 + 4), r, 25).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("25 " + r + " " + s); }
      { string s; try { s = T26(MkU3(r * 3 + 5), r, 26).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("26 " + r + " " + s); }
      { string s; try { s = T27(MkD5(r * 3 + 6), r, 27).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("27 " + r + " " + s); }
      { string s; try { s = T28(MkF4(r * 3 + 0), MkF4(r * 4 + 0), r, 28).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("28 " + r + " " + s); }
      { string s; try { s = T29(MkB7(r * 3 + 1), MkQ4(r * 4 + 1), r, 29).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("29 " + r + " " + s); }
      { string s; try { s = T30(MkU3(r * 3 + 2), MkB7(r * 4 + 2), r, 30).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("30 " + r + " " + s); }
      { string s; try { s = T31(MkD5(r * 3 + 3), MkU3(r * 4 + 3), MkW2(r * 5 + 3), r, 31).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("31 " + r + " " + s); }
      { string s; try { s = T32(MkI5(r * 3 + 4), MkD5(r * 4 + 4), MkD5(r * 5 + 4), r, 32).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("32 " + r + " " + s); }
      { string s; try { s = T33(MkQ4(r * 3 + 5), MkW2(r * 4 + 5), r, 33).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("33 " + r + " " + s); }
      { string s; try { s = T34(MkD5(r * 3 + 6), r, 34).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("34 " + r + " " + s); }
      { string s; try { s = T35(MkU3(r * 3 + 0), MkU3(r * 4 + 0), MkB7(r * 5 + 0), r, 35).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("35 " + r + " " + s); }
      { string s; try { s = T36(MkU3(r * 3 + 1), MkW2(r * 4 + 1), r, 36).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("36 " + r + " " + s); }
      { string s; try { s = T37(MkB7(r * 3 + 2), r, 37).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("37 " + r + " " + s); }
      { string s; try { s = T38(MkM3(r * 3 + 3), MkM3(r * 4 + 3), r, 38).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("38 " + r + " " + s); }
      { string s; try { s = T39(MkQ4(r * 3 + 4), MkM3(r * 4 + 4), r, 39).ToString(); } catch (InvalidOperationException) { s = "threw"; } Console.WriteLine("39 " + r + " " + s); }
    }
    return 100;
  }
}
