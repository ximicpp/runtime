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
      if (only < 0 || only == 40) await R40(r);
      if (only < 0 || only == 41) await R41(r);
      if (only < 0 || only == 42) await R42(r);
      if (only < 0 || only == 43) await R43(r);
      if (only < 0 || only == 44) await R44(r);
      if (only < 0 || only == 45) await R45(r);
      if (only < 0 || only == 46) await R46(r);
      if (only < 0 || only == 47) await R47(r);
      if (only < 0 || only == 48) await R48(r);
      if (only < 0 || only == 49) await R49(r);
      if (only < 0 || only == 50) await R50(r);
      if (only < 0 || only == 51) await R51(r);
      if (only < 0 || only == 52) await R52(r);
      if (only < 0 || only == 53) await R53(r);
      if (only < 0 || only == 54) await R54(r);
      if (only < 0 || only == 55) await R55(r);
      if (only < 0 || only == 56) await R56(r);
      if (only < 0 || only == 57) await R57(r);
      if (only < 0 || only == 58) await R58(r);
      if (only < 0 || only == 59) await R59(r);
      if (only < 0 || only == 60) await R60(r);
      if (only < 0 || only == 61) await R61(r);
      if (only < 0 || only == 62) await R62(r);
      if (only < 0 || only == 63) await R63(r);
      if (only < 0 || only == 64) await R64(r);
      if (only < 0 || only == 65) await R65(r);
      if (only < 0 || only == 66) await R66(r);
      if (only < 0 || only == 67) await R67(r);
      if (only < 0 || only == 68) await R68(r);
      if (only < 0 || only == 69) await R69(r);
      if (only < 0 || only == 70) await R70(r);
      if (only < 0 || only == 71) await R71(r);
      if (only < 0 || only == 72) await R72(r);
      if (only < 0 || only == 73) await R73(r);
      if (only < 0 || only == 74) await R74(r);
      if (only < 0 || only == 75) await R75(r);
      if (only < 0 || only == 76) await R76(r);
      if (only < 0 || only == 77) await R77(r);
      if (only < 0 || only == 78) await R78(r);
      if (only < 0 || only == 79) await R79(r);
      if (only < 0 || only == 80) await R80(r);
      if (only < 0 || only == 81) await R81(r);
      if (only < 0 || only == 82) await R82(r);
      if (only < 0 || only == 83) await R83(r);
      if (only < 0 || only == 84) await R84(r);
      if (only < 0 || only == 85) await R85(r);
      if (only < 0 || only == 86) await R86(r);
      if (only < 0 || only == 87) await R87(r);
      if (only < 0 || only == 88) await R88(r);
      if (only < 0 || only == 89) await R89(r);
      if (only < 0 || only == 90) await R90(r);
      if (only < 0 || only == 91) await R91(r);
      if (only < 0 || only == 92) await R92(r);
      if (only < 0 || only == 93) await R93(r);
      if (only < 0 || only == 94) await R94(r);
      if (only < 0 || only == 95) await R95(r);
      if (only < 0 || only == 96) await R96(r);
      if (only < 0 || only == 97) await R97(r);
      if (only < 0 || only == 98) await R98(r);
      if (only < 0 || only == 99) await R99(r);
      if (only < 0 || only == 100) await R100(r);
      if (only < 0 || only == 101) await R101(r);
      if (only < 0 || only == 102) await R102(r);
      if (only < 0 || only == 103) await R103(r);
      if (only < 0 || only == 104) await R104(r);
      if (only < 0 || only == 105) await R105(r);
      if (only < 0 || only == 106) await R106(r);
      if (only < 0 || only == 107) await R107(r);
      if (only < 0 || only == 108) await R108(r);
      if (only < 0 || only == 109) await R109(r);
      if (only < 0 || only == 110) await R110(r);
      if (only < 0 || only == 111) await R111(r);
      if (only < 0 || only == 112) await R112(r);
      if (only < 0 || only == 113) await R113(r);
      if (only < 0 || only == 114) await R114(r);
      if (only < 0 || only == 115) await R115(r);
      if (only < 0 || only == 116) await R116(r);
      if (only < 0 || only == 117) await R117(r);
      if (only < 0 || only == 118) await R118(r);
      if (only < 0 || only == 119) await R119(r);
      if (only < 0 || only == 120) await R120(r);
      if (only < 0 || only == 121) await R121(r);
      if (only < 0 || only == 122) await R122(r);
      if (only < 0 || only == 123) await R123(r);
      if (only < 0 || only == 124) await R124(r);
      if (only < 0 || only == 125) await R125(r);
      if (only < 0 || only == 126) await R126(r);
      if (only < 0 || only == 127) await R127(r);
      if (only < 0 || only == 128) await R128(r);
      if (only < 0 || only == 129) await R129(r);
      if (only < 0 || only == 130) await R130(r);
      if (only < 0 || only == 131) await R131(r);
      if (only < 0 || only == 132) await R132(r);
      if (only < 0 || only == 133) await R133(r);
      if (only < 0 || only == 134) await R134(r);
      if (only < 0 || only == 135) await R135(r);
      if (only < 0 || only == 136) await R136(r);
      if (only < 0 || only == 137) await R137(r);
      if (only < 0 || only == 138) await R138(r);
      if (only < 0 || only == 139) await R139(r);
      if (only < 0 || only == 140) await R140(r);
      if (only < 0 || only == 141) await R141(r);
      if (only < 0 || only == 142) await R142(r);
      if (only < 0 || only == 143) await R143(r);
      if (only < 0 || only == 144) await R144(r);
      if (only < 0 || only == 145) await R145(r);
      if (only < 0 || only == 146) await R146(r);
      if (only < 0 || only == 147) await R147(r);
      if (only < 0 || only == 148) await R148(r);
      if (only < 0 || only == 149) await R149(r);
      if (only < 0 || only == 150) await R150(r);
      if (only < 0 || only == 151) await R151(r);
      if (only < 0 || only == 152) await R152(r);
      if (only < 0 || only == 153) await R153(r);
      if (only < 0 || only == 154) await R154(r);
      if (only < 0 || only == 155) await R155(r);
      if (only < 0 || only == 156) await R156(r);
      if (only < 0 || only == 157) await R157(r);
      if (only < 0 || only == 158) await R158(r);
      if (only < 0 || only == 159) await R159(r);
      if (only < 0 || only == 160) await R160(r);
      if (only < 0 || only == 161) await R161(r);
      if (only < 0 || only == 162) await R162(r);
      if (only < 0 || only == 163) await R163(r);
      if (only < 0 || only == 164) await R164(r);
      if (only < 0 || only == 165) await R165(r);
      if (only < 0 || only == 166) await R166(r);
      if (only < 0 || only == 167) await R167(r);
      if (only < 0 || only == 168) await R168(r);
      if (only < 0 || only == 169) await R169(r);
      if (only < 0 || only == 170) await R170(r);
      if (only < 0 || only == 171) await R171(r);
      if (only < 0 || only == 172) await R172(r);
      if (only < 0 || only == 173) await R173(r);
      if (only < 0 || only == 174) await R174(r);
      if (only < 0 || only == 175) await R175(r);
      if (only < 0 || only == 176) await R176(r);
      if (only < 0 || only == 177) await R177(r);
      if (only < 0 || only == 178) await R178(r);
      if (only < 0 || only == 179) await R179(r);
      if (only < 0 || only == 180) await R180(r);
      if (only < 0 || only == 181) await R181(r);
      if (only < 0 || only == 182) await R182(r);
      if (only < 0 || only == 183) await R183(r);
      if (only < 0 || only == 184) await R184(r);
      if (only < 0 || only == 185) await R185(r);
      if (only < 0 || only == 186) await R186(r);
      if (only < 0 || only == 187) await R187(r);
      if (only < 0 || only == 188) await R188(r);
      if (only < 0 || only == 189) await R189(r);
      if (only < 0 || only == 190) await R190(r);
      if (only < 0 || only == 191) await R191(r);
      if (only < 0 || only == 192) await R192(r);
      if (only < 0 || only == 193) await R193(r);
      if (only < 0 || only == 194) await R194(r);
      if (only < 0 || only == 195) await R195(r);
      if (only < 0 || only == 196) await R196(r);
      if (only < 0 || only == 197) await R197(r);
      if (only < 0 || only == 198) await R198(r);
      if (only < 0 || only == 199) await R199(r);
    }
    return 100;
  }
  static async Task R0(int r) { seed = (uint)(0 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x * 3L); var a1 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a2 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M0(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("0 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M0(long[] a0, string[] a1, C[] a2, C c, int n, int m)
  {
    for (int i1 = 1; i1 < c.B.Length; i1 += 1)
    {
      Mix(c);
    }
    long v2 = a0[(n & 7)];
    try
    {
      for (int i3 = 1; i3 < Math.Min(n, 15); i3 += 1)
      {
        for (int i4 = (m & 7) - 1; i4 >= 0; i4--)
        {
          m -= (int)v2;
          {
            ref double r5 = ref c.D[(i3 + n) & 15];
            r5 += RO.Length; m += (int)r5;
          }
        }
        if (100 < (m ^ c.By[(n) & 15])) return m + a2[i3].F;
        for (int i6 = a0.Length - 1 - 1; i6 >= 0; i6--)
        {
          a0[i6] = v2;
          n += c.A[c.A.Length - 1 - i6];
        }
      }
    }
    catch (NullReferenceException)
    {
      c.A[(n) & 15] += (int)a0[(m) & 15];
    }
    finally
    {
      c.By[(m) & 15] += unchecked((byte)(c.Next.A.Length));
    }
    return m;
  }
  static async Task R1(int r) { seed = (uint)(1 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => x); var a3 = Mk(r, x => (short)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M1(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("1 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M1(byte[] a0, ushort[] a1, Span<int> a2, short[] a3, C c, int n, int m)
  {
    for (int i1 = Math.Min(n, 15) - 1; i1 >= 0; i1--)
    {
      n = SA[i1];
      try
      {
        try
        {
          c.Next.A[(i1 & 7)] ^= a1.Length;
        }
        finally
        {
          a0 = a0;
          try
          {
            a0[(m) & 15] += unchecked((byte)((int)c.B[(i1 & 0x7fffffff) % (c.B.Length | 1)].B));
            {
              ref int r2 = ref RO[i1 + 1];
              r2 += i1; m += (int)r2;
            }
            c.By[i1] = unchecked((byte)(((int)c.B[i1].B >> 24)));
          }
          catch (NullReferenceException)
          {
            S v3 = c.B[c.B.Length - 1 - i1]; v3.A += i1; c.B[(n) & 15] = v3; m ^= v3.A;
            c = c.Next;
          }
        }
      }
      catch (NullReferenceException)
      {
        n += a3[a3.Length - 1 - i1];
        for (int i4 = 0, u4 = c.D.Length + 1; i4 < u4; i4++)
        {
          try
          {
            long v5 = c.B[^2].B;
            int[] v6 = c.Next.A;
          }
          catch (DivideByZeroException)
          {
            m += a0[i1];
            n += i1;
          }
          finally
          {
            a0[i4] = unchecked((byte)(m));
          }
        }
      }
      for (int i7 = Math.Min(n, 14) - 1; i7 >= 0; i7--)
      {
        try
        {
          n += ((SI > c.Str[i1]) ? (int)(int)unchecked((byte)((m - n))) : (int)unchecked((byte)(m)));
          int i8 = 0; while (i8++ < a2.Length + 1 - 1)
          {
            int v9 = a3.Length;
            m += c.By[c.By.Length - 1 - i8];
          }
        }
        catch (NullReferenceException)
        {
          if ((uint)i7 < (uint)a0.Length) break;
          a3[i1] = unchecked((short)(c.Next.A.Length));
        }
        for (int i10 = 0; i10 < (n & 15); i10 += 1)
        {
          ushort[] v11 = a1;
          m += (v11.Length - (c.F % (a0[(m) & 15] | 1)));
        }
        int i12 = 0; while (i12++ < a3.Length - 1)
        {
          m = c.Next.F;
          a2[i12] = -1;
          m += (int)unchecked((sbyte)(n));
          m += RO[(n & 7)];
        }
      }
      foreach (var e13 in a1)
      {
        int v14 = e13;
        if ((uint)i1 < (uint)a2.Length)
        {
          if ((int)SL[i1] != i1)
          {
            m += a3[a3.Length - 1 - i1];
            m += (((int)(long)v14 != 3) ? (int)c.B[(i1 & 0x7fffffff) % (c.B.Length | 1)].C : a0[(i1 + 1) & 15]);
          }
          else
          {
            m += a0[i1];
          }
        }
        else
        {
          foreach (var e15 in a1)
          {
            int v16 = e15;
            a2[(i1 - 1) & 15] = m;
            int v17 = c.By.Length;
            c.By[(i1 * 2) & 15] += unchecked((byte)(c.B[(i1 * 2) & 15].A));
          }
          v14 = RO[(m) & 15];
        }
        a2[(i1 & 0x7fffffff) % (a2.Length | 1)] = 1;
      }
    }
    return m;
  }
  static async Task R2(int r) { seed = (uint)(2 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a2 = Mk(r, x => x); var a3 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M2(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("2 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M2(byte[] a0, object[] a1, int[] a2, string a3, C c, int n, int m)
  {
    for (int i1 = (m & 7) - 1; i1 >= 0; i1--)
    {
      if ((uint)i1 < (uint)a3.Length) return m + a0[i1];
    }
    n += a2[(m) & 15];
    n += c.Next.F;
    {
      ref byte r2 = ref a0[(m) & 15];
      r2 += unchecked((byte)(m)); m += (int)r2;
    }
    a0[(n) & 15] ^= unchecked((byte)(c.B[(n) & 15].C));
    n += a2[(int)((uint)m / 2) & 15];
    {
      ref int r3 = ref a2[(m * 2) & 15];
      a2 = a2;
      r3 += m; m += (int)r3;
    }
    return m;
  }
  static async Task R3(int r) { seed = (uint)(3 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a1 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M3(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("3 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M3(string a0, Span<int> a1, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < Math.Min(a0.Length, n) - 1)
    {
      c.Next.F++;
      c.Next.A[i1] = a0[(i1 & 0x7fffffff) % (a0.Length | 1)];
      n -= -1;
    }
    int i2 = -1; while (++i2 < Math.Min(n, 15))
    {
      m += a1[(i2 & 0x7fffffff) % (a1.Length | 1)];
      a1[i2] -= a1.Length;
    }
    try
    {
      c.By[(m) & 15] -= unchecked((byte)(c.A[c.A.Length - 1 - (n & 7)]));
    }
    catch (Exception)
    {
      m += -1;
      for (int i3 = 0; i3 < Math.Min(a0.Length, n); i3 += 3)
      {
        for (int i4 = 0, u4 = SA.Length + 1; i4 < u4; i4++)
        {
          foreach (var e5 in SA)
          {
            int v6 = e5;
            m += RO[(i3 + 1) & 15];
            c.A = SA;
            a0 = a0;
          }
          for (int i7 = 1; i7 < a0.Length - 1; i7 += 1)
          {
            m ^= a1[i3];
            m += ((a0[(i7 + 1) & 15] * RO[i4]) + (i4 | a0.Length));
          }
        }
        n -= a0[(i3 & 0x7fffffff) % (a0.Length | 1)];
        if (a0 != null) continue;
        a1 = a1;
      }
    }
    m = n;
    if ((uint)n < (uint)a0.Length)
    {
      n += n;
    }
    a1 = a1;
    m -= (int)c.B[c.B.Length - 1 - (n & 7)].B;
    c = c.Next;
    a1 = a1;
    S v8 = c.B[(n) & 15]; v8.A += m; c.B[(m) & 15] = v8; m ^= v8.A;
    return m;
  }
  static async Task R4(int r) { seed = (uint)(4 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => x * 3L); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M4(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("4 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M4(ushort[] a0, long[] a1, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a1.Length; i1 += 3)
    {
      m ^= 255;
      a0 = a0;
      SA = c.A;
      for (int i2 = 0; i2 < (n & 15); i2 += 1)
      {
        if (c.D[i2] >= 1.5) break;
        m += a0[(i2 + 1) & 15];
        for (int i3 = 0, u3 = (n & 15); i3 < u3; i3++)
        {
          m += 255;
        }
        for (int i4 = 0; i4 < a0.Length; i4 += 2)
        {
          try
          {
            m += (i2 << 26);
            if ((((n < n) ? (int)n : m) ^ SI) >= (int)(a1[i1] ^ SL[(int)((uint)m / 2) & 15])) a0 = a0;
          }
          catch (NullReferenceException)
          {
            {
              ref long r5 = ref a1[(i1 & 7)];
              a1 = a1;
              r5 += i2; m += (int)r5;
            }
            m += (a0[i1] | m);
          }
          try
          {
            a1 = a1;
            m = n;
          }
          catch (DivideByZeroException)
          {
            m += (int)(c.B[i1].B + a1[i1]);
          }
          m = c.F;
        }
      }
    }
    for (int i6 = 0; i6 < (m & 7); i6 += 1)
    {
      {
        ref long r7 = ref a1[^2];
        r7 += (m - a0[i6]); m += (int)r7;
      }
      try
      {
        n = (((uint)i6 < (uint)c.Str.Length) ? (int)SI : a0[(i6 + 1) & 15]);
        int i8 = 0; while (i8++ < Math.Min(c.D.Length, n) - 1)
        {
          {
            ref long r9 = ref a1[i6];
            a1 = a1;
            r9 += a0[a0.Length - 1 - i6]; m += (int)r9;
          }
          if (i8 >= SA.Length) break;
          if (a0[(int)((uint)i8 / 2) & 15] != ((n % (i8 | 1)) / (a0[i6] | 1))) a1 = a1;
        }
      }
      catch (NullReferenceException)
      {
        int v10 = (n ^ 3);
        m += n;
      }
    }
    return m;
  }
  static async Task R5(int r) { seed = (uint)(5 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (uint)x * 4000); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M5(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("5 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M5(uint[] a0, short[] a1, S[] a2, C c, int n, int m)
  {
    for (int i1 = 0, u1 = Math.Min(n, 14); i1 < u1; i1++)
    {
      a1[i1] = unchecked((short)(255));
      a2[(n) & 15].A = SA[(m) & 15];
      c.Next.F++;
      if ((255 != H1(n) && H2(n) < (int)a2[i1].B))
      {
        a1[i1] ^= unchecked((short)(m));
        a1[i1] = unchecked((short)(c.A[i1]));
      }
    }
    n += (RO[(n) & 15] / (((int)a2[a2.Length - 1 - (n & 7)].B / (a1[(m & 7)] | 1)) | 1));
    long v2 = (a0[(n + 1) & 15] * a2[(n) & 15].B);
    m += m;
    if ((m & a1[a1.Length - 1 - (m & 7)]) > (int)unchecked((short)(m)))
    {
      int i3 = -1; while (++i3 < a1.Length)
      {
        if (a2[(m) & 15].C >= H1((i3 ^ i3))) a2 = c.B;
      }
    }
    n += H1(m);
    int v4 = a2.Length;
    long v5 = (v2 + (v2 * v2));
    if (a2[(n) & 15].A != (255 / ((v4 + v4) | 1))) return m + ((n == m) ? (int)(int)v5 : a1.Length);
    return m;
  }
  static async Task R6(int r) { seed = (uint)(6 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M6(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("6 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M6(byte[] a0, string[] a1, C c, int n, int m)
  {
    for (int i1 = 0, u1 = (n & 15); i1 < u1; i1++)
    {
      int i2 = -1; while (++i2 < (m & 7))
      {
        int i3 = -1; while (++i3 < Math.Min(n, 14))
        {
          m += m;
          m += ((a0[(i1 - 1) & 15] - 255) | a0.Length);
          long[] v4 = SL;
          a0[(i3 + 1) & 15] = unchecked((byte)(a0[(n) & 15]));
        }
      }
    }
    for (int i5 = (n & 15) - 1; i5 >= 0; i5--)
    {
      for (int i6 = Math.Min(n, 15) - 1; i6 >= 0; i6--)
      {
        if (a0[2] > a0[(int)((uint)i6 / 2) & 15]) return m + a0[i6];
      }
      for (int i7 = 2; i7 < a0.Length; i7 += 1)
      {
        if (H1(H2(i5)) >= n) break;
      }
    }
    n = a0[(n) & 15];
    a0[(m) & 15] ^= unchecked((byte)(c.A.Length));
    a0[(m) & 15] = unchecked((byte)(n));
    if (((n >= m) ? (int)(m / (m | 1)) : m) < (int)unchecked((sbyte)((int)c.B[n].B)))
    {
      try
      {
        foreach (var e8 in a0)
        {
          int v9 = e8;
          m += n;
          int v10 = ((int)unchecked((ushort)(v9)) % (a1.Length | 1));
          int v11 = (((int)unchecked((ushort)(v10)) > c.F) ? (int)SI : H2((int)unchecked((sbyte)(m))));
        }
        string[] v12 = a1;
        if (((uint)m < (uint)c.Next.A.Length || (m - n) < a0[a0.Length - 1 - (n & 7)]))
        {
          SA = c.A;
        }
        else
        {
          for (int i13 = 0, u13 = Math.Min(n, 14); i13 < u13; i13++)
          {
            {
              ref byte r14 = ref a0[i13];
              r14 += unchecked((byte)(a0[(i13 + i13) & 15])); m += (int)r14;
            }
            c.A = SA;
            c.B[(int)((uint)m / 2) & 15].B = c.B[(n + m) & 15].B;
          }
        }
      }
      finally
      {
        a0[n] = unchecked((byte)(m));
      }
      if (n >= H1(c.F)) a1 = a1;
    }
    return m;
  }
  static async Task R7(int r) { seed = (uint)(7 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a3 = Mk(r, x => (byte)x); var a4 = Mk(r, x => (uint)x * 4000); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M7(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("7 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M7(Span<int> a0, ushort[] a1, S[] a2, byte[] a3, uint[] a4, C c, int n, int m)
  {
    for (int i1 = a2.Length + 1 - 1; i1 >= 0; i1--)
    {
      a0[i1] = 100;
      for (int i2 = 0; i2 < (n & 15); i2 += 1)
      {
        c.D[i1] = c.By[i2];
        try
        {
          a0[3] += c.Next.A[(m) & 15];
          a2[(m) & 15].C += unchecked((byte)(a0[(m & 7)]));
          a1[(m) & 15] = unchecked((ushort)(a0[(i2 - 1) & 15]));
        }
        catch (IndexOutOfRangeException)
        {
          if (a0.Length == a3.Length) return m + a3.Length;
        }
        a1[i2] = unchecked((ushort)(n));
        for (int i3 = Math.Min(n, 15) - 1; i3 >= 0; i3--)
        {
          m += 0;
          m += (i1 | a2[i1].A);
        }
      }
      S[] v4 = c.B;
      c.Next.F++;
    }
    return m;
  }
  static async Task R8(int r) { seed = (uint)(8 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M8(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("8 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M8(Span<int> a0, ReadOnlySpan<byte> a1, C c, int n, int m)
  {
    for (int i1 = 1; i1 < a1.Length; i1 += 1)
    {
      n -= 31;
      if (c.By == null) continue;
    }
    for (int i2 = 0, u2 = Math.Min(n, 15); i2 < u2; i2++)
    {
      a1 = a1;
    }
    n += ((int)(SL[(m) & 15] * c.B[(n) & 15].B) & c.F);
    m += (((n >> 29) % (a0.Length | 1)) | m);
    m -= c.F;
    for (int i3 = 0, u3 = c.D.Length; i3 < u3; i3++)
    {
      {
        ref double r4 = ref c.D[i3];
        r4 += m; m += (int)r4;
      }
      {
        ref double r5 = ref c.D[(m) & 15];
        r5 += ((m & i3) - a0[3]); m += (int)r5;
      }
      a0[(n) & 15] -= ((m << 28) ^ a1.Length);
    }
    {
      ref S r6 = ref c.B[(n + 1) & 15];
      r6.B += a0[(m) & 15]; m += (int)r6.B;
    }
    return m;
  }
  static async Task R9(int r) { seed = (uint)(9 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x % 3 == 0 ? null : (object)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M9(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("9 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M9(int[] a0, object[] a1, C c, int n, int m)
  {
    for (int i1 = 0, u1 = Math.Min(a1.Length, n); i1 < u1; i1++)
    {
      m = 3;
      try
      {
        for (int i2 = Math.Min(n, 15) - 1; i2 >= 0; i2--)
        {
          a0[i2] = (int)unchecked((byte)(a1.Length));
          if (RO[(i1 - 1) & 15] >= m) break;
          if (255 <= m) a1 = a1;
          n = (int)unchecked((sbyte)(a1.Length));
        }
        n += a0[a0.Length - 1 - (n & 7)];
      }
      catch (NullReferenceException)
      {
        if ((a0[^2] >> 32) > a0[i1])
        {
          for (int i3 = 0; i3 < (m & 7); i3 += 1)
          {
            m += a1.Length;
            m += a1.Length;
            m += i3;
            int[] v4 = a0;
          }
          try
          {
            m += (c.By[i1] + c.B[c.B.Length - 1 - i1].C);
            int v5 = c.Next.F;
          }
          finally
          {
            m ^= a0[0];
          }
        }
        else
        {
          n += a0[(n) & 15];
          Mix(c);
        }
        c = c.Next;
      }
      finally
      {
        for (int i6 = 1; i6 < (n & 15); i6 += 2)
        {
          m += (c.B[i6].A + a0[i6]);
          {
            ref int r7 = ref a0[i6];
            r7 += a0.Length; m += (int)r7;
          }
          a0[i1] -= c.F;
        }
      }
      {
        ref byte r8 = ref c.By[i1];
        r8 += unchecked((byte)(a0[i1])); m += (int)r8;
      }
    }
    return m;
  }
  static async Task R10(int r) { seed = (uint)(10 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => Mk(r, y => y + x)); var a1 = Mk(r, x => (ushort)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M10(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("10 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M10(int[][] a0, ushort[] a1, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < (n & 15) - 1)
    {
      double[] v2 = c.D;
      v2[i1] += (1 | i1);
      c.Next.F++;
    }
    int[][] v3 = a0;
    if (c.Next.A[(n) & 15] > n)
    {
      n ^= (((int)c.B[(m - 1) & 15].B >= c.Next.A.Length) ? (int)a0[(m * 2) & 15].Length : ((m >= n) ? (int)7 : v3[(n) & 15][(m) & 15]));
    }
    try
    {
      try
      {
        RO[(n) & 15] = (c.Str[(n) & 15] + a1.Length);
      }
      catch (IndexOutOfRangeException)
      {
        a0[(n) & 15][(n) & 15] = m;
        n += v3[(m) & 15].Length;
      }
      for (int i4 = 0, u4 = Math.Min(n, 14); i4 < u4; i4++)
      {
        a1[i4] += unchecked((ushort)((i4 - (int)unchecked((ushort)(n)))));
        {
          ref int r5 = ref RO[(n) & 15];
          r5 += (c.Str[(n) & 15] + c.Next.F); m += (int)r5;
        }
      }
    }
    catch (DivideByZeroException)
    {
      m = n;
    }
    return m;
  }
  static async Task R11(int r) { seed = (uint)(11 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M11(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("11 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M11(Span<int> a0, int[] a1, C c, int n, int m)
  {
    for (int i1 = 1; i1 < c.B.Length; i1 += 1)
    {
      int v2 = (int)SL[(n) & 15];
      for (int i3 = (m & 7) - 1; i3 >= 0; i3--)
      {
        try
        {
          for (int i4 = 1; i4 < (n & 15); i4 += 1)
          {
            m += 7;
            a1 = new int[16];
            a1 = new int[16];
            a0[^2] = a1[(n) & 15];
          }
          for (int i5 = 2; i5 < c.By.Length; i5 += 1)
          {
            Span<int> v6 = a0.Slice(1);
            v2 += H2(v6[i5]);
            v6[v6.Length - 1 - i5] += ((int)c.B[(v2) & 15].B | a0[i3]);
          }
        }
        finally
        {
          int v7 = v2;
          int[] v8 = a1;
        }
      }
      SL[(i1 & 0x7fffffff) % (SL.Length | 1)] = (c.B[(n * 2) & 15].B - SL[(i1 & 7)]);
    }
    for (int i9 = (m & 7) - 1; i9 >= 0; i9--)
    {
      for (int i10 = 0; i10 < Math.Min(c.Next.A.Length, n); i10 += 1)
      {
        a1[(m) & 15] = c.A.Length;
      }
    }
    if (n > c.Next.F) a1 = a1;
    for (int i11 = 1; i11 < Math.Min(n, 15); i11 += 1)
    {
      S v12 = c.B[i11]; v12.A += a1[1]; c.B[i11] = v12; m ^= v12.A;
      {
        ref int r13 = ref a1[i11];
        r13 += ((i11 == n) ? (int)a0.Length : ((n >= m) ? (int)m : n)); m += (int)r13;
      }
      SL[i11] ^= (long)(n - m);
      foreach (var e14 in c.Next.A)
      {
        int v15 = e14;
        n = (n << 3);
        a0 = a0;
        S v16 = c.B[(int)((uint)i11 / 2) & 15]; v16.A += a1[i11]; c.B[i11] = v16; m ^= v16.A;
      }
    }
    return m;
  }
  static async Task R12(int r) { seed = (uint)(12 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => x * 3L); var a2 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a3 = Mk(r, x => (sbyte)x); var a4 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M12(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("12 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M12(ReadOnlySpan<byte> a0, long[] a1, string a2, sbyte[] a3, S[] a4, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < (m & 7) - 1)
    {
      a4 = c.B;
      int v2 = 7;
      for (int i3 = 0, u3 = Math.Min(n, 15); i3 < u3; i3++)
      {
        a1[i3] = a1[(i1 + m) & 15];
        for (int i4 = 0, u4 = (n & 15); i4 < u4; i4++)
        {
          long v5 = a1[(n) & 15];
        }
        n ^= (c.F ^ 7);
      }
    }
    {
      ref S r6 = ref a4[a4.Length - 1 - (n & 7)];
      r6.A += 7; m += (int)r6.A;
    }
    foreach (var e7 in a3)
    {
      int v8 = e7;
      long v9 = (long)a0.Length;
      for (int i10 = 0, u10 = (n & 15); i10 < u10; i10++)
      {
        c.Next.F++;
        n += c.B[i10].C;
        sbyte[] v11 = a3;
        foreach (var e12 in a3)
        {
          int v13 = e12;
          v11[(v8 - 1) & 15] += unchecked((sbyte)((c.By[(i10 & 7)] & a4[i10].A)));
          if (c.Str[(v13) & 15] < a2[i10]) return m + a4[(m & 7)].A;
        }
      }
    }
    a1[(n + m) & 15] ^= a4[^2].B;
    for (int i14 = 0; i14 < c.A.Length - 1; i14 += 1)
    {
      c.D[i14] += (n << 2);
    }
    n = H2(c.B[(n) & 15].A);
    for (int i15 = 0, u15 = (m & 7); i15 < u15; i15++)
    {
      int v16 = i15;
    }
    return m;
  }
  static async Task R13(int r) { seed = (uint)(13 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x * 3L); var a2 = Mk(r, x => (sbyte)x); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M13(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("13 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M13(Span<int> a0, long[] a1, sbyte[] a2, int[] a3, C c, int n, int m)
  {
    for (int i1 = Math.Min(n, 14) - 1; i1 >= 0; i1--)
    {
      long v2 = ((a1[i1] ^ (SL[i1] + (long)n)) - SL[SL.Length - 1 - i1]);
      if (SA[1] >= a3[(n) & 15]) break;
      try
      {
        SL[(i1 + 1) & 15] = ((v2 ^ (long)i1) ^ ((long)m ^ v2));
      }
      finally
      {
        int i3 = -1; while (++i3 < a1.Length)
        {
          c.A = SA;
        }
        try
        {
          if (a3[(m) & 15] > (int)unchecked((byte)(a3[i1])))
          {
            n ^= ((SI < i1) ? (int)a3.Length : H1(a2[^1]));
          }
        }
        catch (DivideByZeroException)
        {
          {
            ref int r4 = ref a3[i1];
            a3 = a3;
            r4 += ((m + n) * a3[(n) & 15]); m += (int)r4;
          }
          m += i1;
        }
      }
    }
    for (int i5 = 0, u5 = a1.Length; i5 < u5; i5++)
    {
      for (int i6 = 0; i6 < a3.Length; i6 += 1)
      {
        try
        {
          a0[i5] = c.Next.F;
          double[] v7 = c.D;
          long[] v8 = a1;
        }
        finally
        {
          for (int i9 = 0, u9 = Math.Min(n, 15); i9 < u9; i9++)
          {
            m += a2[(n - 1) & 15];
            RO[(m) & 15] = i9;
          }
        }
        a0 = a0;
        m += (((m >> 0) > n) ? (int)c.Str[c.Str.Length - 1 - i5] : (int)unchecked((sbyte)(i6)));
      }
      try
      {
        int v10 = ((n | a1.Length) | a0[(i5 + 1) & 15]);
      }
      finally
      {
        int[] v11 = a3;
      }
      int i12 = -1; while (++i12 < c.Str.Length - 1)
      {
        if ((int)unchecked((sbyte)(H1(n))) < (int)a1[a1.Length - 1 - i5])
        {
          {
            ref int r13 = ref a3[i12];
            a3 = a3;
            r13 += c.Next.F; m += (int)r13;
          }
          for (int i14 = 2; i14 < a3.Length - 1; i14 += 1)
          {
            if (i14 > SI) return m + i5;
            SL[0] = (a1[i12] - c.B[3].B);
            m += SI;
          }
        }
        else
        {
          for (int i15 = 1; i15 < a1.Length - 1; i15 += 3)
          {
            if (SA == null) continue;
            a3[(n) & 15] = m;
            m += H2((int)unchecked((short)(a3[(m) & 15])));
          }
        }
        m ^= RO[m - 1];
      }
      m += a0[a0.Length - 1 - i5];
    }
    return m;
  }
  static async Task R14(int r) { seed = (uint)(14 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => (sbyte)x); var a3 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M14(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("14 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M14(ReadOnlySpan<byte> a0, ushort[] a1, sbyte[] a2, S[] a3, C c, int n, int m)
  {
    for (int i1 = 0, u1 = (n & 15); i1 < u1; i1++)
    {
      foreach (var e2 in a0)
      {
        int v3 = e2;
        try
        {
          v3 ^= a2.Length;
          c = c.Next;
          int v4 = SL.Length;
        }
        catch (NullReferenceException)
        {
          n ^= a1[i1];
        }
        a2[(i1 - 1) & 15] = unchecked((sbyte)((a3.Length / (c.By[i1] | 1))));
      }
      c.Next.F++;
      a1[i1] -= unchecked((ushort)(i1));
    }
    int i5 = 0; while (i5++ < Math.Min(a1.Length, n) - 1)
    {
      if (a1[(m) & 15] >= SA[i5 - 1]) return m + a1[(m) & 15];
      for (int i6 = 0; i6 < c.By.Length; i6 += 1)
      {
        n ^= (c.Next.A[i5] & a2[i5]);
      }
    }
    S v7 = a3[(m) & 15]; v7.A += a1[(n & 0x7fffffff) % (a1.Length | 1)]; a3[(m - 1) & 15] = v7; m ^= v7.A;
    int v8 = 1;
    for (int i9 = (n & 15) - 1; i9 >= 0; i9--)
    {
      {
        ref S r10 = ref a3[(m) & 15];
        r10.B += ((int)a3[i9].B & m); m += (int)r10.B;
      }
      for (int i11 = 0; i11 < (m & 7); i11 += 2)
      {
        try
        {
          int i12 = -1; while (++i12 < a2.Length)
          {
            {
              ref S r13 = ref a3[i12];
              r13.A += a2[i12]; m += (int)r13.A;
            }
          }
        }
        finally
        {
          a3[2].A ^= a3.Length;
          SA = c.A;
        }
        v8 += a1.Length;
        RO[i11] = RO[i11];
        a3[(n) & 15].B -= a3[i9].B;
      }
      a3[i9].B -= a3[(m + 1) & 15].B;
    }
    S v14 = a3[(n) & 15]; v14.A += a1[(v8) & 15]; a3[a3.Length - 1 - (v8 & 7)] = v14; m ^= v14.A;
    return m;
  }
  static async Task R15(int r) { seed = (uint)(15 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a1 = Mk(r, x => x / 4.0); var a2 = Mk(r, x => x); var a3 = Mk(r, x => (ushort)x); var a4 = Mk(r, x => (short)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M15(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("15 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M15(object[] a0, double[] a1, int[] a2, ushort[] a3, short[] a4, C c, int n, int m)
  {
    for (int i1 = c.Str.Length - 1; i1 >= 0; i1--)
    {
      foreach (var e2 in a3)
      {
        int v3 = e2;
        for (int i4 = 1; i4 < c.By.Length; i4 += 1)
        {
          {
            ref double r5 = ref a1[i1];
            a1 = a1;
            r5 += (a4[i4] - c.A[i1]); m += (int)r5;
          }
          int v6 = ((a4[(i1 + m) & 15] <= a4.Length) ? (int)((i1 << 5) - ((v3 >= i1) ? (int)m : v3)) : (H1(i1) / ((v3 | v3) | 1)));
          a3[(m) & 15] = unchecked((ushort)(H1(a4.Length)));
          c.B[i4].C = unchecked((byte)(c.Next.F));
        }
        if (c.By[i1] >= (int)unchecked((sbyte)(a4[i1])))
        {
          for (int i7 = 0; i7 < a4.Length - 1; i7 += 2)
          {
            c.Next.A[(v3) & 15] = (i1 / (n | 1));
            m += a3.Length;
            a1[i7] = c.F;
          }
          for (int i8 = c.Next.A.Length - 1 - 1; i8 >= 0; i8--)
          {
            int v9 = n;
            int v10 = (a4[i1] & v9);
            v9 += i8;
            SA[(int)((uint)i8 / 2) & 15] = (c.B.Length ^ v3);
          }
        }
        else
        {
          for (int i11 = 2; i11 < Math.Min(n, 15); i11 += 3)
          {
            m += (int)SL[i11];
            if ((a4[i11] * a4[i11]) == n) continue;
            c.A[i11] += a2[i11];
          }
        }
      }
    }
    return m;
  }
  static async Task R16(int r) { seed = (uint)(16 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a2 = Mk(r, x => x / 4.0); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M16(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("16 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M16(sbyte[] a0, C[] a1, double[] a2, Span<int> a3, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < Math.Min(n, 15) - 1)
    {
      sbyte[] v2 = a0;
    }
    for (int i3 = 1; i3 < (m & 7); i3 += 1)
    {
      for (int i4 = 0, u4 = a0.Length; i4 < u4; i4++)
      {
        m += (int)unchecked((short)(((n < i4) ? (int)a1[a1.Length - 1 - i3].F : H1(i3))));
        if (c.F != a3[i4])
        {
          {
            ref int r5 = ref RO[i3];
            r5 += c.By[(i4 - 1) & 15]; m += (int)r5;
          }
          long v6 = c.B[i3].B;
        }
        n -= (a0[i3] + a1[i4].F);
        a0[i3] = unchecked((sbyte)(a3[(n + n) & 15]));
      }
      n ^= (i3 ^ a3[(i3 - 1) & 15]);
      n += a0[(m) & 15];
    }
    if (a1[(m) & 15].F > SA[0])
    {
      m ^= (n ^ m);
      n += n;
    }
    else
    {
      for (int i7 = 0; i7 < (m & 7); i7 += 1)
      {
        int i8 = 0; while (i8++ < Math.Min(a2.Length, n) - 1)
        {
          try
          {
            a1[i7].F = a3[i8];
          }
          finally
          {
            m += i7;
            {
              ref double r9 = ref a2[i7];
              a2 = a2;
              r9 += a3[(m) & 15]; m += (int)r9;
            }
          }
          n ^= (int)(SL[^1] + c.B[(i7 - 1) & 15].B);
          if ((int)unchecked((short)((i7 & i8))) >= i7)
          {
            m += 100;
          }
          for (int i10 = 0, u10 = (m & 7); i10 < u10; i10++)
          {
            a1[(n + 1) & 15].F = 0;
            int v11 = n;
            a0[(i10 + 1) & 15] = unchecked((sbyte)(-1));
          }
        }
        a2[(i7 - 1) & 15] = m;
        int i12 = -1; while (++i12 < a1.Length)
        {
          for (int i13 = 0, u13 = Math.Min(a1.Length, n); i13 < u13; i13++)
          {
            if ((uint)i7 < (uint)a2.Length) continue;
            m += a3[i7 + 1];
            c.D[i13] = (int)unchecked((short)((i13 + i12)));
          }
          {
            ref int r14 = ref c.Next.A[i12];
            r14 += (c.Next.F % (-1 | 1)); m += (int)r14;
          }
        }
      }
      C[] v15 = a1;
    }
    return m;
  }
  static async Task R17(int r) { seed = (uint)(17 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a1 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a2 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a3 = Mk(r, x => (uint)x * 4000); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M17(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("17 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M17(object[] a0, C[] a1, string[] a2, uint[] a3, C c, int n, int m)
  {
    for (int i1 = 0; i1 < Math.Min(n, 14); i1 += 1)
    {
      try
      {
        n -= 3;
      }
      finally
      {
        if (a1 == null) a1 = a1;
      }
    }
    int i2 = -1; while (++i2 < c.D.Length)
    {
      if ((c.D[(m) & 15] != 1.5 || a1[i2].F < (i2 / (i2 | 1)))) break;
      a3[i2] = unchecked((uint)(m));
    }
    for (int i3 = 0; i3 < a2.Length; i3 += 3)
    {
      if (c.Next.A.Length != a1[(m) & 15].F) continue;
      try
      {
        if (a2[i3] != null) m += 3;
      }
      catch (NullReferenceException)
      {
        for (int i4 = 0; i4 < (n & 15); i4 += 1)
        {
          a3[i3] = unchecked((uint)(a1[i4].F));
        }
        a3[(n) & 15] = unchecked((uint)(RO[^2]));
      }
      for (int i5 = 0, u5 = (m & 7); i5 < u5; i5++)
      {
        a1 = a1;
        for (int i6 = 0; i6 < a0.Length; i6 += 1)
        {
          SA = c.A;
        }
        a1[i3].F -= m;
      }
      if (c.Next.A == null) break;
    }
    return m;
  }
  static async Task R18(int r) { seed = (uint)(18 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (uint)x * 4000); var a2 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a3 = Mk(r, x => (byte)x); var a4 = Mk(r, x => Mk(r, y => y + x)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M18(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("18 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M18(ReadOnlySpan<byte> a0, uint[] a1, S[] a2, byte[] a3, int[][] a4, C c, int n, int m)
  {
    foreach (var e1 in a3)
    {
      int v2 = e1;
      if ((a2[(n) & 15].A < c.Next.A[(m + v2) & 15] && (n >> 23) == v2)) break;
      m -= a0.Length;
    }
    for (int i3 = 0; i3 < (n & 15); i3 += 1)
    {
      if (c.D[i3] < 1.5)
      {
        ReadOnlySpan<byte> v4 = a0;
      }
      else
      {
        c.By[(n) & 15] = unchecked((byte)(SI));
      }
    }
    for (int i5 = 0, u5 = c.By.Length; i5 < u5; i5++)
    {
      long v6 = (long)(int)c.B[(n * 2) & 15].B;
      int i7 = -1; while (++i7 < (m & 7))
      {
        ReadOnlySpan<byte> v8 = a0;
        a4[i7][(i5) & 15] ^= n;
        n ^= ((a1.Length + a2[i7].A) % (m | 1));
        byte[] v9 = a3;
      }
      a1[(i5 + m) & 15] = unchecked((uint)(SA[i5]));
      a3 = a3;
    }
    int i10 = -1; while (++i10 < (n & 15))
    {
      n += ((a1.Length <= n) ? (int)(int)unchecked((sbyte)(m)) : ((i10 <= i10) ? (int)(int)a2[i10].B : 1));
      try
      {
        m = a3[(i10 & 7)];
      }
      finally
      {
        try
        {
          a3[i10] = unchecked((byte)(i10));
          n += a3[(m) & 15];
          for (int i11 = Math.Min(n, 14) - 1; i11 >= 0; i11--)
          {
            a1[(i11 + i10) & 15] = unchecked((uint)((a0[i11] / (i10 | 1))));
            a2[(i11 & 0x7fffffff) % (a2.Length | 1)].A = m;
            m = c.By[i11];
          }
        }
        finally
        {
          int v12 = SA.Length;
          for (int i13 = 0, u13 = SA.Length; i13 < u13; i13++)
          {
            c.A = SA;
            v12 += a2[(n) & 15].A;
          }
        }
        c.By[c.By.Length - 1 - i10] = unchecked((byte)((0 + m)));
      }
      a2 = a2;
    }
    return m;
  }
  static async Task R19(int r) { seed = (uint)(19 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (uint)x * 4000); var a1 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a2 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M19(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("19 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M19(uint[] a0, S[] a1, string a2, C c, int n, int m)
  {
    foreach (var e1 in a1)
    {
      if (n == a2[(n) & 15])
      {
        a0[(m) & 15] = unchecked((uint)(a0.Length));
        foreach (var e2 in c.Str)
        {
          int v3 = e2;
          for (int i4 = 0; i4 < a1.Length - 1; i4 += 1)
          {
            m += c.Next.A.Length;
            S v5 = a1[(i4 & 7)]; v5.A += a1[^1].A; a1[i4] = v5; m ^= v5.A;
          }
          int v6 = m;
          a0[^1] -= unchecked((uint)(31));
        }
      }
    }
    for (int i7 = 0; i7 < a0.Length - 1; i7 += 1)
    {
      a0[^2] = unchecked((uint)(c.F));
    }
    S[] v8 = a1;
    int v9 = a2.Length;
    a0[(m) & 15] = unchecked((uint)(H2(m)));
    m = v8[(v9) & 15].C;
    if (n == RO.Length) return m + (v8[(n) & 15].C & H1(m));
    for (int i10 = 1; i10 < Math.Min(v8.Length, n); i10 += 1)
    {
      try
      {
        int i11 = -1; while (++i11 < (m & 7))
        {
          string v12 = a2;
          a0[(i11 + i10) & 15] = unchecked((uint)(c.By[i10]));
          a1[i11].C = unchecked((byte)(2));
          if ((v12[(m - 1) & 15] > RO[i11] || (uint)i11 < (uint)c.Next.A.Length))
          {
            long v13 = a0[(n) & 15];
          }
        }
      }
      catch (Exception)
      {
        S v14 = a1[i10]; v14.A += RO.Length; a1[i10] = v14; m ^= v14.A;
      }
      n ^= a1[a1.Length - 1 - i10].A;
    }
    S v15 = a1[(n) & 15]; v15.A += ((v9 == n) ? (int)((v9 >= m) ? (int)v9 : n) : H2(m)); a1[(n) & 15] = v15; m ^= v15.A;
    int v16 = (int)SL[v9 + 1];
    return m;
  }
  static async Task R20(int r) { seed = (uint)(20 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x % 3 == 0 ? null : (object)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M20(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("20 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M20(int[] a0, object[] a1, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < a1.Length - 1)
    {
      a0[i1] = 31;
      m -= n;
    }
    foreach (var e2 in a1)
    {
      n = ((RO != null) ? (int)H2((n - m)) : n);
    }
    a0 = a0;
    if (((m != m) ? (int)a0[(n + m) & 15] : (m >> 1)) < n)
    {
      m -= a0[(int)((uint)m / 2) & 15];
      a0 = a0;
    }
    else
    {
      m = n;
    }
    {
      ref int r3 = ref a0[(m * 2) & 15];
      r3 += c.Str[(m) & 15]; m += (int)r3;
    }
    SI = a1.Length;
    for (int i4 = 1; i4 < SA.Length - 1; i4 += 3)
    {
      if ((int)unchecked((sbyte)(n)) < 1)
      {
        for (int i5 = 0, u5 = a1.Length; i5 < u5; i5++)
        {
          int i6 = -1; while (++i6 < Math.Min(n, 14))
          {
            n += (int)SL[i6];
          }
        }
      }
      for (int i7 = 0; i7 < (m & 7); i7 += 3)
      {
        if (i7 < a0[(n) & 15])
        {
          for (int i8 = 0; i8 < a0.Length; i8 += 3)
          {
            int[] v9 = a0;
            n ^= ((int)SL[(n + i7) & 15] >> 4);
            {
              ref int r10 = ref c.A[i7];
              r10 += a0.Length; m += (int)r10;
            }
            v9[(m) & 15] -= v9[i7];
          }
          m += (a1.Length | a0[(n + 1) & 15]);
        }
        n ^= (a0.Length | a0[(n) & 15]);
        foreach (var e11 in a1)
        {
          if (a1 != null)
          {
            SI = (int)SL[i7];
            m -= m;
          }
          a0[(n) & 15] = m;
        }
      }
      for (int i12 = a1.Length - 1; i12 >= 0; i12--)
      {
        a0 = a0;
        S v13 = c.B[(i4 & 7)]; v13.A += a0[i12]; c.B[(n + i12) & 15] = v13; m ^= v13.A;
        if ((0 / (a0[(i12 - 1) & 15] | 1)) <= (int)unchecked((short)((int)unchecked((byte)(m)))))
        {
          for (int i14 = 0; i14 < a1.Length; i14 += 1)
          {
            m += a0[i4];
            if ((uint)i4 < (uint)RO.Length) continue;
            m += c.Next.A[i14];
            {
              ref int r15 = ref a0[i4];
              r15 += (c.A[i4] & a0[a0.Length - 1 - i4]); m += (int)r15;
            }
          }
        }
        S v16 = c.B[i4]; v16.A += (int)unchecked((byte)(((c.D[c.D.Length - 1 - i4] < 1.5) ? (int)i12 : n))); c.B[(n + 1) & 15] = v16; m ^= v16.A;
      }
      m ^= a0[i4];
    }
    return m;
  }
  static async Task R21(int r) { seed = (uint)(21 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a2 = Mk(r, x => (ushort)x); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M21(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("21 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M21(ReadOnlySpan<byte> a0, string a1, ushort[] a2, int[] a3, C c, int n, int m)
  {
    for (int i1 = 1; i1 < (m & 7); i1 += 1)
    {
      if (a2[3] > n) return m + (int)unchecked((ushort)(i1));
      for (int i2 = 2; i2 < a0.Length - 1; i2 += 2)
      {
        c.F = (int)unchecked((sbyte)(3));
      }
      {
        ref int r3 = ref a3[(i1 * 2) & 15];
        r3 += (a1[(m + 1) & 15] | (n >> 8)); m += (int)r3;
      }
    }
    n += a3[(n) & 15];
    for (int i4 = 0, u4 = a0.Length; i4 < u4; i4++)
    {
      long v5 = ((c.B[(i4 + i4) & 15].B + c.B[i4].B) * c.B[(i4 & 7)].B);
    }
    n += (int)unchecked((byte)(H2(a3.Length)));
    {
      ref int r6 = ref a3[(n + 1) & 15];
      r6 += c.A[(m) & 15]; m += (int)r6;
    }
    m += (c.Next.A[(n - 1) & 15] % (a1[(n) & 15] | 1));
    n ^= (((n >= n) ? (int)c.B.Length : (int)unchecked((short)(m))) >> 15);
    n += n;
    a2[(n * 2) & 15] = unchecked((ushort)((n * n)));
    n ^= (int)((c.B[(n) & 15].B * SL[SL.Length - 1 - (m & 7)]) - c.B[(m + 1) & 15].B);
    a2[n - 1] = unchecked((ushort)((H1(m) & c.By[(m) & 15])));
    for (int i7 = 0; i7 < a0.Length - 1; i7 += 3)
    {
      c.B[3].A = i7;
    }
    {
      ref int r8 = ref a3[(int)((uint)n / 2) & 15];
      r8 += a3[(n) & 15]; m += (int)r8;
    }
    m = 0;
    a2[(m & 7)] = unchecked((ushort)(H1(a0[(n - 1) & 15])));
    c.B[(m) & 15].B = c.B[(m) & 15].B;
    a3[(n + 1) & 15] = ((m % n) - a3[(m) & 15]);
    ReadOnlySpan<byte> v9 = a0.Slice(0);
    ushort[] v10 = a2;
    {
      ref int r11 = ref c.Next.A[(m & 7)];
      r11 += a1.Length; m += (int)r11;
    }
    long v12 = (long)a0[(n + n) & 15];
    return m;
  }
  static async Task R22(int r) { seed = (uint)(22 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (uint)x * 4000); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a3 = Mk(r, x => x); var a4 = Mk(r, x => Mk(r, y => y + x)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M22(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("22 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M22(uint[] a0, sbyte[] a1, S[] a2, int[] a3, int[][] a4, C c, int n, int m)
  {
    for (int i1 = 0; i1 < (m & 7); i1 += 1)
    {
      if ((uint)i1 < (uint)a3.Length) break;
      int i2 = -1; while (++i2 < a1.Length + 1)
      {
        m = (int)unchecked((byte)(c.Next.F));
        if (a2[i2].A < a1.Length)
        {
          n = c.D.Length;
        }
        if (a0.Length == c.A[i1]) a4 = a4;
        m += (int)unchecked((sbyte)(n));
      }
    }
    for (int i3 = a1.Length - 1; i3 >= 0; i3--)
    {
      for (int i4 = 0; i4 < (n & 15); i4 += 1)
      {
        for (int i5 = 2; i5 < a2.Length + 1; i5 += 1)
        {
          if (((n | n) / (((i4 > n) ? (int)m : i4) | 1)) != a1.Length)
          {
            m += a1[(n) & 15];
          }
          a4 = a4;
        }
        {
          ref int r6 = ref RO[i3];
          r6 += SL.Length; m += (int)r6;
        }
      }
    }
    for (int i7 = 0, u7 = Math.Min(n, 15); i7 < u7; i7++)
    {
      a4 = a4;
      a2 = a2;
      n += c.Next.A[i7];
      for (int i8 = 0; i8 < Math.Min(n, 15); i8 += 3)
      {
        c.B[i8].C = unchecked((byte)(((int)a0[(n) & 15] - i8)));
      }
    }
    a1[(m) & 15] += unchecked((sbyte)(a1[(n & 0x7fffffff) % (a1.Length | 1)]));
    n ^= n;
    int i9 = -1; while (++i9 < a3.Length)
    {
      if (a1[i9] == a4.Length) return m + ((int)c.B[(i9 - 1) & 15].B % 1);
    }
    for (int i10 = a3.Length - 1; i10 >= 0; i10--)
    {
      m -= (a1[i10] / (i10 | 1));
      n = H2(n);
      for (int i11 = 0; i11 < a1.Length; i11 += 1)
      {
        a1[i11] = unchecked((sbyte)(a1[a1.Length - 1 - i10]));
        for (int i12 = 0; i12 < (m & 7); i12 += 1)
        {
          m += a2[i11].A;
          a0[(m & 7)] = unchecked((uint)((H2(i10) + a1[i11])));
          int[] v13 = a3;
        }
        m -= a3[i11];
      }
      RO[RO.Length - 1 - i10] ^= a3[i10];
    }
    return m;
  }
  static async Task R23(int r) { seed = (uint)(23 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x / 4.0); var a2 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M23(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("23 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M23(Span<int> a0, double[] a1, object[] a2, int[] a3, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < (m & 7) - 1)
    {
      a0 = a0;
      n ^= a3[(i1 - 1) & 15];
      a1[(n & 0x7fffffff) % (a1.Length | 1)] += a3[i1];
      for (int i2 = 0, u2 = a1.Length; i2 < u2; i2++)
      {
        int i3 = 0; while (i3++ < (n & 15) - 1)
        {
          if ((uint)i2 < (uint)a1.Length) a1 = c.D;
          int[] v4 = a3;
          n -= a3[(m) & 15];
        }
      }
    }
    int i5 = 0; while (i5++ < a2.Length - 1)
    {
      SA[SA.Length - 1 - i5] = n;
      S v6 = c.B[(i5 * 2) & 15]; v6.A += c.F; c.B[(int)((uint)i5 / 2) & 15] = v6; m ^= v6.A;
      for (int i7 = 0; i7 < Math.Min(n, 15); i7 += 2)
      {
        a0[(m) & 15] = i5;
      }
    }
    return m;
  }
  static async Task R24(int r) { seed = (uint)(24 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a1 = Mk(r, x => x); var a2 = Mk(r, x => (ushort)x); var a3 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a4 = Mk(r, x => (short)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M24(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("24 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M24(object[] a0, Span<int> a1, ushort[] a2, string a3, short[] a4, C c, int n, int m)
  {
    for (int i1 = Math.Min(a0.Length, n) - 1; i1 >= 0; i1--)
    {
      m += ((a4.Length >> 26) << 17);
      {
        ref int r2 = ref c.Next.A[i1];
        r2 += a4[(m) & 15]; m += (int)r2;
      }
      for (int i3 = 2; i3 < (m & 7); i3 += 1)
      {
        try
        {
          a4[i1] = unchecked((short)(a1[i3]));
          n += (SL.Length >> 6);
        }
        finally
        {
          int i4 = -1; while (++i4 < Math.Min(a0.Length, n))
          {
            m -= a2[(n) & 15];
            int[] v5 = c.Next.A;
            if (a0[i4] != null) m += 3;
            SA = v5;
          }
          int i6 = -1; while (++i6 < Math.Min(a0.Length, n))
          {
            a2[(m) & 15] = unchecked((ushort)(i1));
            {
              ref S r7 = ref c.B[i6];
              r7.B += a4.Length; m += (int)r7.B;
            }
            if (i6 >= a3[(i1 & 0x7fffffff) % (a3.Length | 1)]) continue;
          }
        }
        for (int i8 = (m & 7) - 1; i8 >= 0; i8--)
        {
          {
            ref long r9 = ref SL[i1];
            r9 += (int)unchecked((sbyte)(a2[i1])); m += (int)r9;
          }
          m += H1(i1);
          {
            ref long r10 = ref SL[i3];
            r10 += c.Next.A.Length; m += (int)r10;
          }
          long[] v11 = SL;
        }
        long v12 = c.B[i1].B;
        c.D[(i1 + i1) & 15] = (((uint)i3 < (uint)c.By.Length) ? (int)a4[a4.Length - 1 - i3] : a1.Length);
      }
      a1[i1] ^= n;
    }
    m -= a4[(m) & 15];
    return m;
  }
  static async Task R25(int r) { seed = (uint)(25 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => x); var a2 = Mk(r, x => x * 3L); var a3 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a4 = Mk(r, x => x % 3 == 0 ? null : (object)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M25(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("25 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M25(short[] a0, int[] a1, long[] a2, string a3, object[] a4, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < Math.Min(n, 14) - 1)
    {
      for (int i2 = 0, u2 = Math.Min(n, 15); i2 < u2; i2++)
      {
        for (int i3 = 0, u3 = a0.Length + 1; i3 < u3; i3++)
        {
          m += a0[(m & 0x7fffffff) % (a0.Length | 1)];
          a0[(n & 7)] = unchecked((short)(-1));
          a0[(i3 + m) & 15] = unchecked((short)(((a3 == null) ? (int)(i2 ^ n) : i1)));
          if (c.D[(n + 1) & 15] >= 1.5)
          {
            m += i1;
            c.Next.A[i3] = (a1.Length ^ (i1 ^ n));
          }
        }
        int v4 = (a1[i1] & ((i1 == m) ? (int)a0[i2] : (int)unchecked((ushort)(n))));
        a1[(i1 * 2) & 15] = m;
        try
        {
          int[] v5 = RO;
        }
        catch (Exception)
        {
          n = c.B[(i1 & 7)].C;
          object[] v6 = a4;
        }
      }
      byte[] v7 = c.By;
      string v8 = a3;
      for (int i9 = 2; i9 < v7.Length - 1; i9 += 1)
      {
        if ((uint)i9 < (uint)a1.Length) v7 = v7;
      }
    }
    return m;
  }
  static async Task R26(int r) { seed = (uint)(26 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a1 = Mk(r, x => x); var a2 = Mk(r, x => (sbyte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M26(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("26 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M26(object[] a0, int[] a1, sbyte[] a2, C c, int n, int m)
  {
    for (int i1 = 1; i1 < a1.Length - 1; i1 += 1)
    {
      if (a0.Length >= m) a2 = a2;
      long v2 = c.B[i1].B;
    }
    for (int i3 = 1; i3 < Math.Min(n, 15); i3 += 1)
    {
      S v4 = c.B[i3]; v4.A += a2[^1]; c.B[^2] = v4; m ^= v4.A;
    }
    a2[(m) & 15] -= unchecked((sbyte)((int)c.B[(m * 2) & 15].B));
    a1[(n) & 15] = n;
    m = n;
    a2[(n) & 15] = unchecked((sbyte)((int)unchecked((sbyte)(m))));
    a2[a2.Length - 1 - (n & 7)] = unchecked((sbyte)((int)c.B[(n) & 15].B));
    if ((c.Next.A[(n * 2) & 15] << 23) != a2[(n & 7)]) a0 = a0;
    int[] v5 = c.Next.A;
    a1[(n) & 15] = c.F;
    m -= a2[(n) & 15];
    n -= m;
    foreach (var e6 in SA)
    {
      int v7 = e6;
      int v8 = 0;
      a0 = a0;
      v8 ^= v5.Length;
    }
    try
    {
      int i9 = -1; while (++i9 < v5.Length)
      {
        n ^= (((n >= i9) ? (int)c.F : a0.Length) - v5[i9]);
        a1[(i9 + 1) & 15] += (RO[i9] >> 13);
        m = n;
        c.A[i9] ^= ((i9 != i9) ? (int)RO[i9] : n);
      }
      m ^= (n + a2[(n - 1) & 15]);
      v5[(m) & 15] = a1.Length;
    }
    finally
    {
      int v10 = a1[(m * 2) & 15];
      for (int i11 = 0, u11 = c.By.Length; i11 < u11; i11++)
      {
        int v12 = (int)c.B[(v10) & 15].B;
        SA[^2] -= m;
        if (i11 > H1(c.A[(i11 * 2) & 15])) a2 = a2;
        a0 = a0;
      }
    }
    return m;
  }
  static async Task R27(int r) { seed = (uint)(27 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => (uint)x * 4000); var a2 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M27(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("27 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M27(int[] a0, uint[] a1, Span<int> a2, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < Math.Min(a1.Length, n) - 1)
    {
      a1[i1] = unchecked((uint)((a1.Length | c.A[(i1 + i1) & 15])));
    }
    for (int i2 = 0, u2 = (m & 7); i2 < u2; i2++)
    {
      for (int i3 = 2; i3 < Math.Min(a0.Length, n); i3 += 1)
      {
        if (c.F <= a2[(m) & 15])
        {
          int v4 = a0[i2];
          {
            ref int r5 = ref a0[(n) & 15];
            a0 = a0;
            r5 += 100; m += (int)r5;
          }
        }
        for (int i6 = 0; i6 < RO.Length; i6 += 1)
        {
          c.By[i6] += unchecked((byte)(c.Next.A[i6]));
          a0[(i6 + m) & 15] -= SI;
        }
        n = (int)a1[a1.Length - 1 - (n & 7)];
      }
      a1[i2] ^= unchecked((uint)(((m | m) << 20)));
    }
    c.B[(m & 0x7fffffff) % (c.B.Length | 1)].A -= c.Next.A.Length;
    a0 = a0;
    for (int i7 = 1; i7 < a1.Length; i7 += 1)
    {
      m -= i7;
      SA = a0;
      if ((uint)i7 < (uint)c.A.Length) a1 = a1;
      {
        ref int r8 = ref a0[(i7 & 7)];
        r8 += m; m += (int)r8;
      }
    }
    try
    {
      for (int i9 = 0; i9 < Math.Min(a2.Length, n); i9 += 3)
      {
        m ^= c.Next.F;
      }
      for (int i10 = 0; i10 < a1.Length; i10 += 1)
      {
        int i11 = 0; while (i11++ < Math.Min(c.Str.Length, n) - 1)
        {
          foreach (var e12 in a0)
          {
            int v13 = e12;
            a0[i10] -= a0[i11];
            S v14 = c.B[c.B.Length - 1 - i10]; v14.A += i10; c.B[i11] = v14; m ^= v14.A;
          }
        }
        for (int i15 = a1.Length - 1; i15 >= 0; i15--)
        {
          int v16 = i10;
        }
        Span<int> v17 = a2.Slice(0);
      }
    }
    catch (Exception)
    {
      n = n;
    }
    return m;
  }
  static async Task R28(int r) { seed = (uint)(28 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a1 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M28(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("28 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M28(string[] a0, C[] a1, C c, int n, int m)
  {
    for (int i1 = 0, u1 = (n & 15); i1 < u1; i1++)
    {
      int i2 = 0; while (i2++ < a0.Length - 1)
      {
        {
          ref double r3 = ref c.D[i2];
          r3 += a1.Length; m += (int)r3;
        }
        int i4 = -1; while (++i4 < Math.Min(n, 15))
        {
          if (((i1 >= i2) ? (int)((i1 != i1) ? (int)n : i4) : a1.Length) < a0.Length)
          {
            if (a1[(i1 * 2) & 15].F < a1[i2].F) continue;
            int v5 = a0.Length;
          }
          else
          {
            a1[^1].F = -1;
            a1[i4].F = a1[(n) & 15].F;
          }
          c.A = SA;
        }
      }
    }
    for (int i6 = 0; i6 < a1.Length; i6 += 1)
    {
      if ((i6 < c.B[i6].A || (uint)i6 < (uint)c.Next.A.Length))
      {
        for (int i7 = 1; i7 < a0.Length; i7 += 1)
        {
          n = 0;
          a1[(n) & 15].F = n;
          m = (int)unchecked((byte)(a1[(i7 & 7)].F));
        }
        n -= a1[i6].F;
      }
      int v8 = SI;
      for (int i9 = 0, u9 = (n & 15); i9 < u9; i9++)
      {
        if (a1[(m) & 15].F <= i6) a0 = a0;
        try
        {
          for (int i10 = 1; i10 < Math.Min(n, 15); i10 += 2)
          {
            RO[i10] -= (a1[i6].F / (a0.Length | 1));
            m += H1(i10);
            S[] v11 = c.B;
          }
          a1[a1.Length - 1 - i9].F ^= a1[i6].F;
          foreach (var e12 in a0)
          {
            a1[i6].F -= 255;
            {
              ref double r13 = ref c.D[^2];
              r13 += (m + (i9 << 2)); m += (int)r13;
            }
          }
        }
        finally
        {
          int v14 = (m >> 29);
          S[] v15 = c.B;
        }
        if (a1[i9].F <= (H2(m) % (c.D.Length | 1))) a0 = a0;
        for (int i16 = 2; i16 < c.A.Length; i16 += 1)
        {
          S v17 = c.B[i16]; v17.A += m; c.B[^2] = v17; m ^= v17.A;
        }
      }
    }
    return m;
  }
  static async Task R29(int r) { seed = (uint)(29 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a1 = Mk(r, x => (uint)x * 4000); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M29(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("29 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M29(C[] a0, uint[] a1, C c, int n, int m)
  {
    for (int i1 = Math.Min(n, 14) - 1; i1 >= 0; i1--)
    {
      for (int i2 = 2; i2 < c.D.Length; i2 += 1)
      {
        {
          ref int r3 = ref RO[i1];
          r3 += a0[(n) & 15].F; m += (int)r3;
        }
      }
      n ^= a0[a0.Length - 1 - i1].F;
      a1[i1] += unchecked((uint)(((n - m) % (a0[i1].F | 1))));
      n = a0[0].F;
    }
    if (n > a0[(n + m) & 15].F) a0 = a0;
    a0[a0.Length - 1 - (m & 7)].F = ((m > n) ? (int)(int)(long)n : (m + m));
    for (int i4 = 0, u4 = a0.Length - 1; i4 < u4; i4++)
    {
      m -= (a0[i4].F % (i4 | 1));
      for (int i5 = 0; i5 < Math.Min(a0.Length, n); i5 += 1)
      {
        long v6 = a1[i5];
        if ((uint)i5 < (uint)c.D.Length) break;
      }
      a0[i4].F += c.Next.F;
    }
    return m;
  }
  static async Task R30(int r) { seed = (uint)(30 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M30(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("30 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M30(int[] a0, string a1, C c, int n, int m)
  {
    for (int i1 = 0, u1 = Math.Min(n, 14); i1 < u1; i1++)
    {
      if ((uint)i1 < (uint)a1.Length)
      {
        for (int i2 = 0; i2 < SA.Length - 1; i2 += 1)
        {
          int[] v3 = a0;
          RO[RO.Length - 1 - i2] ^= 255;
        }
      }
      n ^= c.Str[i1];
      for (int i4 = 2; i4 < a1.Length; i4 += 3)
      {
        a0 = a0;
        if (i4 != a1[(i1 * 2) & 15]) a0 = null;
      }
    }
    a0[(m - 1) & 15] = (int)c.B[(n) & 15].B;
    {
      ref int r5 = ref a0[^2];
      r5 += a1[(m) & 15]; m += (int)r5;
    }
    m ^= (a0[(n) & 15] ^ a0.Length);
    if (a0 == null) return m + a1.Length;
    n -= (m >> 24);
    a0[(m + 1) & 15] = c.Next.A[(m) & 15];
    if (n < (a0[(n) & 15] ^ (n * m))) a0 = RO;
    a0[(m) & 15] -= (int)c.B[c.B.Length - 1 - (n & 7)].B;
    long v6 = SL[(n) & 15];
    a1 = a1;
    SA[2] = 2;
    S v7 = c.B[c.B.Length - 1 - (m & 7)]; v7.A += ((n <= m) ? (int)a1[^2] : (m << 30)); c.B[(n) & 15] = v7; m ^= v7.A;
    n += a0[(n + 1) & 15];
    return m;
  }
  static async Task R31(int r) { seed = (uint)(31 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x / 4.0); var a1 = Mk(r, x => Mk(r, y => y + x)); var a2 = Mk(r, x => (uint)x * 4000); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M31(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("31 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M31(double[] a0, int[][] a1, uint[] a2, C c, int n, int m)
  {
    for (int i1 = SL.Length - 1 - 1; i1 >= 0; i1--)
    {
      byte[] v2 = c.By;
      c.B[(i1 - 1) & 15].A = SI;
    }
    for (int i3 = 0; i3 < Math.Min(n, 15); i3 += 2)
    {
      m = i3;
      SA[i3] ^= a1[(n) & 15].Length;
    }
    a0[(n - 1) & 15] = n;
    n -= a1[(n) & 15].Length;
    c.B[(m) & 15].B = (long)a1[(n) & 15].Length;
    c.By[(n + 1) & 15] = unchecked((byte)((a1[(m + n) & 15].Length + (n % (n | 1)))));
    a0[m + 1] = (int)a2[(n) & 15];
    int v4 = n;
    for (int i5 = 1; i5 < RO.Length; i5 += 2)
    {
      {
        ref double r6 = ref a0[i5];
        a0 = a0;
        r6 += (a0.Length >> 3); m += (int)r6;
      }
    }
    n = 255;
    a1[(m + 1) & 15][(v4 + 1) & 15] = a1[(m - 1) & 15][(v4 + 1) & 15];
    a0 = a0;
    if ((uint)m < (uint)a0.Length) return m + (c.A[(n) & 15] + m);
    for (int i7 = 0; i7 < a0.Length - 1; i7 += 1)
    {
      for (int i8 = 2; i8 < Math.Min(a1.Length, n); i8 += 2)
      {
        if (2 < a1[i8][i7]) return m + H2((i7 / (m | 1)));
        S v9 = c.B[(i7 - 1) & 15]; v9.A += SI; c.B[i8] = v9; m ^= v9.A;
      }
      {
        ref double r10 = ref a0[(i7 & 7)];
        a0 = a0;
        r10 += a1[i7].Length; m += (int)r10;
      }
    }
    int v11 = (int)unchecked((short)(v4));
    a2 = a2;
    v11 = a2.Length;
    return m;
  }
  static async Task R32(int r) { seed = (uint)(32 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x * 3L); var a1 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a2 = Mk(r, x => x); var a3 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a4 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M32(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("32 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M32(long[] a0, string[] a1, int[] a2, S[] a3, C[] a4, C c, int n, int m)
  {
    for (int i1 = 0; i1 < (n & 15); i1 += 1)
    {
      int i2 = 0; while (i2++ < (m & 7) - 1)
      {
        for (int i3 = 0, u3 = Math.Min(a2.Length, n); i3 < u3; i3++)
        {
          a3 = new S[16];
          a4[(m) & 15].F = i2;
          a0 = new long[n & 15];
        }
        {
          ref int r4 = ref a2[i1];
          r4 += c.Next.F; m += (int)r4;
        }
        for (int i5 = 0; i5 < a4.Length; i5 += 1)
        {
          m ^= a2[2];
          a3[i2].B -= c.B[i2].B;
        }
      }
      int v6 = m;
      if (((uint)i1 < (uint)a2.Length && a2[i1] == H1(n))) return m + a4.Length;
      a2[i1] = 100;
    }
    for (int i7 = a0.Length + 1 - 1; i7 >= 0; i7--)
    {
      a2[(n) & 15] ^= i7;
      {
        ref long r8 = ref a0[i7];
        r8 += a1.Length; m += (int)r8;
      }
      for (int i9 = a2.Length - 1 - 1; i9 >= 0; i9--)
      {
        if ((i7 >> 21) < c.Next.F) break;
      }
      C[] v10 = a4;
    }
    return m;
  }
  static async Task R33(int r) { seed = (uint)(33 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M33(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("33 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M33(ushort[] a0, int[] a1, C c, int n, int m)
  {
    for (int i1 = 0, u1 = Math.Min(a1.Length, n); i1 < u1; i1++)
    {
      try
      {
        m ^= 3;
        if (SL.Length <= ((i1 == n) ? (int)c.A.Length : i1)) a0 = a0;
        for (int i2 = 1; i2 < Math.Min(n, 14); i2 += 1)
        {
          a1 = new int[16];
          a1[(n) & 15] = -1;
          a1[i2] = 7;
          a0[i1] -= unchecked((ushort)(m));
        }
      }
      catch (Exception)
      {
        int v3 = a1[i1];
        SI = a0.Length;
      }
    }
    RO[(n) & 15] = c.F;
    SA = a1;
    m = 2;
    int i4 = -1; while (++i4 < RO.Length - 1)
    {
      a1[i4] = -1;
    }
    n -= ((a0.Length + a1[a1.Length - 1 - (n & 7)]) * c.Next.F);
    m = a1[a1.Length - 1 - (m & 7)];
    c = c.Next;
    if ((uint)n < (uint)a1.Length)
    {
      for (int i5 = Math.Min(a0.Length, n) - 1; i5 >= 0; i5--)
      {
        m += c.Str[(i5 + 1) & 15];
        ushort[] v6 = a0;
        n = (int)SL[(i5 + i5) & 15];
        m += n;
      }
    }
    else
    {
      m -= 1;
      for (int i7 = 0, u7 = a0.Length; i7 < u7; i7++)
      {
        for (int i8 = a0.Length - 1; i8 >= 0; i8--)
        {
          long v9 = SL[(m) & 15];
        }
        a0 = a0;
        int v10 = a1[(i7 + i7) & 15];
        int[] v11 = a1;
      }
    }
    return m;
  }
  static async Task R34(int r) { seed = (uint)(34 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => Mk(r, y => y + x)); var a1 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M34(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("34 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M34(int[][] a0, int[] a1, C c, int n, int m)
  {
    foreach (var e1 in a0)
    {
      a1[(m) & 15] = (c.By[(m) & 15] % (n | 1));
    }
    for (int i2 = 1; i2 < a0.Length; i2 += 1)
    {
      if (a1.Length > a0[(i2 + i2) & 15][(i2 - 1) & 15]) break;
      for (int i3 = 0; i3 < (m & 7); i3 += 2)
      {
        for (int i4 = 1; i4 < (m & 7); i4 += 1)
        {
          m += a0.Length;
        }
        m = c.By[i3];
        for (int i5 = SL.Length - 1; i5 >= 0; i5--)
        {
          SI = (int)unchecked((short)(a1.Length));
          S[] v6 = c.B;
        }
        m = n;
      }
      {
        ref int r7 = ref a1[i2];
        r7 += c.Str[(n + i2) & 15]; m += (int)r7;
      }
      a1[(n & 7)] ^= n;
    }
    try
    {
      n ^= ((c.F >= a1[(n) & 15]) ? (int)(int)SL[(n) & 15] : a0[(m) & 15][(n) & 15]);
      for (int i8 = 0; i8 < a1.Length; i8 += 1)
      {
        for (int i9 = 0, u9 = a0.Length; i9 < u9; i9++)
        {
          S v10 = c.B[(m + 1) & 15]; v10.A += m; c.B[(m) & 15] = v10; m ^= v10.A;
          a0[i9][(n + 1) & 15] = a1.Length;
          long v11 = SL[i9];
        }
        int[][] v12 = a0;
        {
          ref int r13 = ref a1[i8];
          r13 += a1.Length; m += (int)r13;
        }
        for (int i14 = 0; i14 < v12.Length + 1; i14 += 3)
        {
          S[] v15 = c.B;
          v15 = c.B;
          for (int i16 = 2; i16 < Math.Min(v15.Length, n); i16 += 1)
          {
            m += i8;
          }
          a1[i14] -= m;
        }
      }
      foreach (var e17 in a0)
      {
        m -= (m / (((m >> 24) + 2) | 1));
        S v18 = c.B[(m) & 15]; v18.A += -1; c.B[(m) & 15] = v18; m ^= v18.A;
      }
    }
    catch (DivideByZeroException)
    {
      n -= (c.F << 30);
    }
    finally
    {
      int i19 = -1; while (++i19 < (m & 7))
      {
        int[][] v20 = a0;
        a1[i19] = a1[i19];
      }
      long v21 = (SL[(n) & 15] - SL[(m) & 15]);
    }
    return m;
  }
  static async Task R35(int r) { seed = (uint)(35 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a3 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a4 = Mk(r, x => (uint)x * 4000); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M35(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("35 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M35(Span<int> a0, byte[] a1, C[] a2, string[] a3, uint[] a4, C c, int n, int m)
  {
    for (int i1 = 0; i1 < (m & 7); i1 += 1)
    {
      a0[(i1 + 1) & 15] = m;
      if (n > ((i1 < m) ? (int)(m ^ i1) : a3.Length)) a1 = c.By;
      c.Next.F++;
    }
    int i2 = 0; while (i2++ < a1.Length - 1)
    {
      a2[(i2 - 1) & 15].F = SA[(n) & 15];
      int v3 = a1[i2];
      for (int i4 = Math.Min(a2.Length, n) - 1; i4 >= 0; i4--)
      {
        {
          ref byte r5 = ref a1[(int)((uint)i2 / 2) & 15];
          r5 += unchecked((byte)(a3.Length)); m += (int)r5;
        }
        for (int i6 = 1; i6 < a1.Length; i6 += 1)
        {
          a3 = a3;
          a1 = a1;
          v3 ^= c.Next.A.Length;
          {
            ref byte r7 = ref a1[i4];
            r7 += unchecked((byte)(a0[(i4 & 7)])); m += (int)r7;
          }
        }
        for (int i8 = 0, u8 = a4.Length; i8 < u8; i8++)
        {
          int v9 = a4.Length;
          if (i2 != (int)unchecked((short)(((v9 < i2) ? (int)m : i4)))) return m + SL.Length;
          n += a4.Length;
        }
      }
    }
    if (m <= a2[(n) & 15].F)
    {
      int i10 = -1; while (++i10 < a0.Length)
      {
        a1[i10] += unchecked((byte)(a0[i10]));
        try
        {
          a0[a0.Length - 1 - i10] -= a2[a2.Length - 1 - (n & 7)].F;
          m += SI;
        }
        finally
        {
          if (a3[i10 - 1] != null) m += 3;
        }
        int v11 = a1[i10];
        for (int i12 = 0; i12 < Math.Min(a0.Length, n); i12 += 1)
        {
          {
            ref byte r13 = ref c.By[(i12 & 0x7fffffff) % (c.By.Length | 1)];
            r13 += unchecked((byte)(c.A.Length)); m += (int)r13;
          }
          foreach (var e14 in c.D)
          {
            if (a3[(i12 & 0x7fffffff) % (a3.Length | 1)] != null) m += 3;
          }
        }
      }
    }
    return m;
  }
  static async Task R36(int r) { seed = (uint)(36 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a2 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a3 = Mk(r, x => (uint)x * 4000); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M36(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("36 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M36(int[] a0, string a1, object[] a2, uint[] a3, C c, int n, int m)
  {
    for (int i1 = 2; i1 < a1.Length; i1 += 1)
    {
      a3[(i1 + 1) & 15] += unchecked((uint)(a0[n]));
    }
    int i2 = 0; while (i2++ < (n & 15) - 1)
    {
      c.B[i2].B = a3[^1];
      a3[i2 + 1] = unchecked((uint)(0));
      try
      {
        int i3 = -1; while (++i3 < c.A.Length - 1)
        {
          long v4 = (a3[i2] - a3[i2]);
        }
      }
      finally
      {
        m ^= a0[(i2 - 1) & 15];
      }
      n ^= 0;
    }
    c.Next.F++;
    c.A[(n * 2) & 15] = c.F;
    for (int i5 = 0; i5 < (m & 7); i5 += 1)
    {
      n += (int)(c.B[i5].B ^ SL[(m) & 15]);
      SA[i5] = (m | m);
    }
    return m;
  }
  static async Task R37(int r) { seed = (uint)(37 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a1 = Mk(r, x => x); var a2 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a3 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a4 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M37(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("37 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M37(C[] a0, int[] a1, object[] a2, string[] a3, byte[] a4, C c, int n, int m)
  {
    foreach (var e1 in a0)
    {
      a0[(m) & 15].F = (a3.Length * c.B.Length);
      if (n <= (a4.Length >> 26))
      {
        a4 = a4;
        for (int i2 = 0; i2 < a3.Length; i2 += 3)
        {
          for (int i3 = 1; i3 < a3.Length; i3 += 3)
          {
            m += ((c.Str[(int)((uint)i2 / 2) & 15] != i3) ? (int)c.Next.A[(i2 - 1) & 15] : 7);
            m += a0[i2].F;
            n += c.Next.F;
            m += i2;
          }
          for (int i4 = 0; i4 < Math.Min(n, 14); i4 += 1)
          {
            {
              ref int r5 = ref a1[a1.Length - 1 - i4];
              a1 = a1;
              r5 += (c.By[(m) & 15] - a1[(i2 & 7)]); m += (int)r5;
            }
            m = a4.Length;
            a1[i2] = a1.Length;
          }
        }
      }
      S v6 = c.B[(n) & 15]; v6.A += n; c.B[(n) & 15] = v6; m ^= v6.A;
    }
    for (int i7 = 0; i7 < a2.Length; i7 += 2)
    {
      a1 = a1;
    }
    return m;
  }
  static async Task R38(int r) { seed = (uint)(38 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (uint)x * 4000); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M38(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("38 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M38(ushort[] a0, uint[] a1, C c, int n, int m)
  {
    for (int i1 = a1.Length + 1 - 1; i1 >= 0; i1--)
    {
      if ((uint)i1 < (uint)c.Next.A.Length)
      {
        c.By[i1] -= unchecked((byte)(7));
        S v2 = c.B[(m) & 15]; v2.A += (SI * i1); c.B[(n) & 15] = v2; m ^= v2.A;
      }
      for (int i3 = 2; i3 < a0.Length; i3 += 2)
      {
        n += (i3 << 21);
        for (int i4 = 0; i4 < a0.Length; i4 += 1)
        {
          int v5 = 1;
        }
        for (int i6 = 1; i6 < Math.Min(a1.Length, n); i6 += 2)
        {
          a0[(m) & 15] = unchecked((ushort)(a0[(i6 + 1) & 15]));
          try
          {
            if (a0[(i3 & 7)] >= c.Str[^1]) a0 = a0;
            if ((uint)i6 < (uint)RO.Length) continue;
            n ^= ((SI >= ((i6 == i1) ? (int)m : i6)) ? (int)(i6 << 31) : c.Str[i3]);
          }
          catch (Exception)
          {
            if ((H1(n) == a0[(m) & 15] && a0[i6] < a0[i3])) a1 = a1;
            a0[(i6 * 2) & 15] -= unchecked((ushort)((a0[i1] + n)));
          }
          finally
          {
            m -= 7;
            S v7 = c.B[n - 1]; v7.A += H2(m); c.B[(i6 + 1) & 15] = v7; m ^= v7.A;
          }
          m += (c.A[i1] << 7);
        }
      }
      c.A = SA;
      for (int i8 = 2; i8 < c.By.Length; i8 += 1)
      {
        a0[(int)((uint)i1 / 2) & 15] ^= unchecked((ushort)(c.B[1].C));
        try
        {
          c = c.Next;
          int i9 = -1; while (++i9 < Math.Min(a0.Length, n))
          {
            if (c.Next.A[i1] >= (n >> 20)) continue;
            S v10 = c.B[(i8 + i8) & 15]; v10.A += a0[i8]; c.B[(n) & 15] = v10; m ^= v10.A;
            int v11 = c.F;
            a1[0] = unchecked((uint)((1 * (v11 ^ i9))));
          }
        }
        catch (DivideByZeroException)
        {
          n += H1(H2(c.Next.F));
          for (int i12 = a0.Length - 1; i12 >= 0; i12--)
          {
            m += SI;
            a1[i1] = unchecked((uint)(m));
            if (((uint)i8 < (uint)RO.Length || a0[(i12 & 7)] == i1)) break;
          }
        }
        {
          ref long r13 = ref SL[(n) & 15];
          r13 += a0[i8]; m += (int)r13;
        }
      }
    }
    foreach (var e14 in a1)
    {
      ushort[] v15 = a0;
      for (int i16 = 0; i16 < (m & 7); i16 += 2)
      {
        n += (v15.Length ^ c.Next.A[(i16 + 1) & 15]);
        v15[(i16 & 7)] ^= unchecked((ushort)(a0[2]));
        RO[(n) & 15] ^= (c.A.Length | SA.Length);
        m ^= RO[(i16 + 1) & 15];
      }
      m = c.B[(n) & 15].C;
    }
    return m;
  }
  static async Task R39(int r) { seed = (uint)(39 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => Mk(r, y => y + x)); var a1 = Mk(r, x => x * 3L); var a2 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M39(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("39 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M39(int[][] a0, long[] a1, int[] a2, C c, int n, int m)
  {
    for (int i1 = 0, u1 = a2.Length - 1; i1 < u1; i1++)
    {
      int[] v2 = a2;
      if (1 > c.F) break;
      c.Next.A[i1] = c.B[(i1 - 1) & 15].C;
    }
    int i3 = -1; while (++i3 < Math.Min(a2.Length, n))
    {
      int i4 = 0; while (i4++ < a2.Length - 1)
      {
        try
        {
          S v5 = c.B[i3]; v5.A += 255; c.B[i4] = v5; m ^= v5.A;
          for (int i6 = 1; i6 < Math.Min(n, 15); i6 += 1)
          {
            int v7 = i4;
            if (c.Str.Length >= (v7 - (v7 | i3))) continue;
            m += a2[i6];
          }
        }
        catch (NullReferenceException)
        {
          SI = i4;
        }
        finally
        {
          {
            ref long r8 = ref SL[(n & 7)];
            r8 += i3; m += (int)r8;
          }
        }
        try
        {
          c.B[(i4 - 1) & 15].C -= unchecked((byte)(a2[i4]));
          n += (int)((a1[i4] + (long)i4) + (long)i4);
          {
            ref int r9 = ref c.A[(n) & 15];
            r9 += a0[i3].Length; m += (int)r9;
          }
        }
        finally
        {
          foreach (var e10 in c.By)
          {
            int v11 = e10;
            {
              ref int r12 = ref a2[3];
              r12 += a0[a0.Length - 1 - i3].Length; m += (int)r12;
            }
            if ((int)c.B[(i3 - 1) & 15].B < i4) break;
            v11 -= ((a2[i4] | (i3 + i3)) % (n | 1));
          }
          int v13 = (n >> 13);
        }
        m ^= a2[(i4 & 0x7fffffff) % (a2.Length | 1)];
        a2 = a2;
      }
      int v14 = 3;
      m ^= ((int)unchecked((short)(n)) / (H2((v14 + i3)) | 1));
      int i15 = -1; while (++i15 < (m & 7))
      {
        m += (100 / (1 | 1));
        SA = c.A;
        SA[i3] ^= RO.Length;
        if (m == ((int)unchecked((byte)(m)) + m)) break;
      }
    }
    return m;
  }
  static async Task R40(int r) { seed = (uint)(40 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a2 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a3 = Mk(r, x => (uint)x * 4000); var a4 = Mk(r, x => x / 4.0); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M40(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("40 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M40(Span<int> a0, string a1, C[] a2, uint[] a3, double[] a4, C c, int n, int m)
  {
    for (int i1 = 0; i1 < SA.Length; i1 += 1)
    {
      try
      {
        foreach (var e2 in a2)
        {
          int v3 = c.B[i1].C;
        }
        n -= c.Next.F;
        a0[i1] = H1(a2.Length);
      }
      finally
      {
        if (((n < i1) ? (int)(int)unchecked((sbyte)(i1)) : (int)c.B[i1].B) <= 3)
        {
          m += c.F;
          for (int i4 = Math.Min(n, 14) - 1; i4 >= 0; i4--)
          {
            m += 1;
            m += (int)a3[i1];
          }
        }
      }
      SA = c.A;
    }
    for (int i5 = 0; i5 < (n & 15); i5 += 1)
    {
      c.A = SA;
      int i6 = 0; while (i6++ < (n & 15) - 1)
      {
        string v7 = a1;
        try
        {
          if ((int)unchecked((ushort)(i6)) <= n)
          {
            {
              ref double r8 = ref a4[a4.Length - 1 - i5];
              a4 = a4;
              r8 += ((int)unchecked((sbyte)(i6)) + ((i6 <= m) ? (int)i6 : n)); m += (int)r8;
            }
            m += SA.Length;
          }
          else
          {
            m += a0[i5];
          }
        }
        finally
        {
          int i9 = -1; while (++i9 < a2.Length)
          {
            if (a0[(m) & 15] > i5) continue;
          }
        }
      }
      for (int i10 = 0; i10 < a0.Length; i10 += 1)
      {
        Mix(c);
      }
    }
    return m;
  }
  static async Task R41(int r) { seed = (uint)(41 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a1 = Mk(r, x => x); var a2 = Mk(r, x => x / 4.0); var a3 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M41(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("41 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M41(string a0, int[] a1, double[] a2, C[] a3, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a1.Length; i1 += 1)
    {
      for (int i2 = a2.Length - 1; i2 >= 0; i2--)
      {
        m ^= (a3.Length % (a3[i1].F | 1));
      }
      if (a2[i1] < 1.5) continue;
    }
    int i3 = 0; while (i3++ < (n & 15) - 1)
    {
      for (int i4 = 0; i4 < (n & 15); i4 += 1)
      {
        try
        {
          m += n;
          a3[(n + 1) & 15].F = a3[(int)((uint)n / 2) & 15].F;
        }
        finally
        {
          {
            ref double r5 = ref a2[(m - 1) & 15];
            r5 += i4; m += (int)r5;
          }
        }
      }
    }
    for (int i6 = 0; i6 < Math.Min(n, 15); i6 += 1)
    {
      for (int i7 = 2; i7 < a3.Length; i7 += 1)
      {
        for (int i8 = 0; i8 < a1.Length - 1; i8 += 2)
        {
          if (a0.Length != (int)unchecked((sbyte)(i6))) return m + a1[(i8 + 1) & 15];
          c.A = SA;
        }
        try
        {
          n ^= c.Str[i7];
          for (int i9 = a2.Length - 1; i9 >= 0; i9--)
          {
            SL[(i7 - 1) & 15] = SL[i9];
            {
              ref double r10 = ref a2[i6];
              a2 = a2;
              r10 += (m << 2); m += (int)r10;
            }
          }
          for (int i11 = 0, u11 = a1.Length; i11 < u11; i11++)
          {
            double[] v12 = a2;
          }
        }
        catch (DivideByZeroException)
        {
          long v13 = SL[i6];
          c.Next.A[i7] = a3[i6].F;
        }
      }
    }
    long v14 = c.B[c.B.Length - 1 - (m & 7)].B;
    return m;
  }
  static async Task R42(int r) { seed = (uint)(42 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => x / 4.0); var a3 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M42(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("42 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M42(S[] a0, ushort[] a1, double[] a2, string a3, C c, int n, int m)
  {
    int i1 = -1; while (++i1 < Math.Min(n, 14))
    {
      foreach (var e2 in a3)
      {
        int v3 = e2;
        c.Next.A[(n) & 15] = (H1(i1) + c.A.Length);
      }
      if (i1 < c.Next.A[(i1 & 7)]) break;
      S v4 = a0[i1]; v4.A += (int)c.B[(n) & 15].B; a0[i1] = v4; m ^= v4.A;
      if (i1 < a3[i1]) a1 = a1;
    }
    long[] v5 = SL;
    int v6 = m;
    try
    {
      long[] v7 = v5;
    }
    catch (IndexOutOfRangeException)
    {
      for (int i8 = v5.Length - 1; i8 >= 0; i8--)
      {
        if (2 == m) break;
        a2[(m) & 15] += a2.Length;
        a0[(i8 & 7)].C ^= unchecked((byte)(((v6 | i8) - ((i8 < m) ? (int)m : m))));
        if (a3[(i8 - 1) & 15] > -1) break;
      }
    }
    if (c.Str[^2] < a0[(v6 + 1) & 15].A) return m + a1[(v6) & 15];
    a0 = c.B;
    if ((int)unchecked((short)(255)) == a3[(v6) & 15]) return m + 100;
    SA = c.A;
    for (int i9 = 1; i9 < Math.Min(RO.Length, n); i9 += 1)
    {
      if (SA.Length >= a3[i9]) break;
    }
    c.D[(m) & 15] = a3[a3.Length - 1 - (m & 7)];
    foreach (var e10 in a2)
    {
      int i11 = -1; while (++i11 < a2.Length)
      {
        int i12 = -1; while (++i12 < a0.Length - 1)
        {
          {
            ref S r13 = ref a0[(n) & 15];
            a0 = a0;
            r13.A += (int)unchecked((ushort)(a0[i11].A)); m += (int)r13.A;
          }
          if (a3[i12] >= (int)unchecked((ushort)(i12)))
          {
            if (n != 1) continue;
            n = a1[i12];
          }
        }
        c.By[(i11 & 0x7fffffff) % (c.By.Length | 1)] -= unchecked((byte)(a3[0]));
        m ^= 2;
        if ((uint)i11 < (uint)c.Next.A.Length)
        {
          for (int i14 = 0, u14 = c.Str.Length; i14 < u14; i14++)
          {
            S v15 = c.B[(m) & 15]; v15.A += v6; c.B[(i14 + i14) & 15] = v15; m ^= v15.A;
            n ^= (((int)unchecked((short)(i14)) - (n % (i14 | 1))) * a1[(m) & 15]);
          }
          a2[i11 + 1] = SI;
        }
      }
      foreach (var e16 in a0)
      {
        a2 = a2;
        a2[(m) & 15] = (int)unchecked((ushort)((int)unchecked((byte)(n))));
      }
    }
    return m;
  }
  static async Task R43(int r) { seed = (uint)(43 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a2 = Mk(r, x => (short)x); var a3 = Mk(r, x => x * 3L); var a4 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M43(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("43 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M43(sbyte[] a0, C[] a1, short[] a2, long[] a3, string a4, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a0.Length - 1; i1 += 1)
    {
      string v2 = a4;
      n = c.A[i1];
    }
    for (int i3 = 0; i3 < a4.Length; i3 += 1)
    {
      m -= a0[a0.Length - 1 - (n & 7)];
      int v4 = a2[i3];
    }
    for (int i5 = 0; i5 < a4.Length; i5 += 3)
    {
      a2[i5] += unchecked((short)(n));
      a1 = new C[16];
    }
    int i6 = -1; while (++i6 < a1.Length)
    {
      SA[0] -= i6;
      n -= 2;
      for (int i7 = 2; i7 < Math.Min(n, 15); i7 += 3)
      {
        {
          ref long r8 = ref a3[i6];
          a3 = a3;
          r8 += a0[i6]; m += (int)r8;
        }
        for (int i9 = 0, u9 = Math.Min(c.A.Length, n); i9 < u9; i9++)
        {
          S v10 = c.B[(m) & 15]; v10.A += n; c.B[i7] = v10; m ^= v10.A;
          c = c.Next;
          if ((uint)i7 < (uint)c.B.Length)
          {
            if (((i9 >= i9) ? (int)(int)unchecked((sbyte)(i7)) : a0[a0.Length - 1 - i7]) == (int)a3[a3.Length - 1 - i9]) continue;
            m ^= (i7 + a4[(int)((uint)i7 / 2) & 15]);
          }
        }
      }
    }
    m -= m;
    long v11 = (long)a0[(n - 1) & 15];
    foreach (var e12 in a2)
    {
      int v13 = e12;
      a2[(n) & 15] += unchecked((short)(a4[(n) & 15]));
      v13 += n;
      for (int i14 = 1; i14 < Math.Min(n, 15); i14 += 1)
      {
        m = v13;
        m = a0[(i14 + 1) & 15];
        m += a2[(i14 + v13) & 15];
        SI = a2[i14 - 1];
      }
    }
    return m;
  }
  static async Task R44(int r) { seed = (uint)(44 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (uint)x * 4000); var a1 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a2 = Mk(r, x => (short)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M44(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("44 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M44(uint[] a0, string[] a1, short[] a2, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < Math.Min(n, 14))
    {
      try
      {
        n ^= 3;
        c.D[i1] = (a0.Length ^ a2[i1]);
      }
      finally
      {
        a0[i1] = unchecked((uint)(100));
        if (a1[a1.Length - 1 - i1] != null) m += 3;
      }
      c.By[i1] = unchecked((byte)(a1.Length));
      for (int i2 = 0; i2 < a2.Length; i2 += 3)
      {
        int i3 = 0; while (i3++ < (m & 7) - 1)
        {
          a0[(m) & 15] -= unchecked((uint)(-1));
          c = c.Next;
          n += (a2[a2.Length - 1 - i3] + a2[i1]);
          if (n < i3)
          {
            if (n < a2.Length) continue;
            a2[a2.Length - 1 - (n & 7)] ^= unchecked((short)(c.F));
          }
          else
          {
            a0 = new uint[16];
          }
        }
        foreach (var e4 in a1)
        {
          if ((3 + (i2 + i2)) != (((uint)i2 < (uint)c.D.Length) ? (int)(i1 << 0) : ((i1 >= m) ? (int)i1 : i2))) break;
          a1 = new string[16];
          c.Next.A[i1] += (c.By[i2] & a2[i2]);
        }
      }
    }
    SA = c.A;
    if (a2[(m) & 15] > a2[(m + 1) & 15]) return m + a2[(n + m) & 15];
    c.D[^1] = 100;
    a2[2] = unchecked((short)(((n >> 29) | n)));
    int v5 = H2(a0.Length);
    for (int i6 = 2; i6 < (m & 7); i6 += 1)
    {
      SA[i6] = n;
    }
    a0[(n) & 15] = unchecked((uint)((a2.Length % (a2[(m) & 15] | 1))));
    try
    {
      m += a2[(n * 2) & 15];
    }
    catch (IndexOutOfRangeException)
    {
      a0[(n) & 15] = unchecked((uint)(a2[(v5) & 15]));
    }
    return m;
  }
  static async Task R45(int r) { seed = (uint)(45 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => x * 3L); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M45(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("45 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M45(short[] a0, ReadOnlySpan<byte> a1, long[] a2, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a0.Length; i1 += 1)
    {
      a0[i1] = unchecked((short)((int)a2[i1]));
      c.Next.F++;
      m += SI;
      for (int i2 = 1; i2 < (m & 7); i2 += 3)
      {
        a2[(i1 - 1) & 15] = (long)100;
        int v3 = (a0[i1] / (c.F | 1));
        long[] v4 = a2;
      }
    }
    if (a1[^2] > (int)unchecked((ushort)(1)))
    {
      S v5 = c.B[(n) & 15]; v5.A += n; c.B[c.B.Length - 1 - (m & 7)] = v5; m ^= v5.A;
      if (a0[(m) & 15] >= m) return m + n;
    }
    if ((int)unchecked((byte)(a1[(m) & 15])) < c.Next.F) return m + (int)unchecked((sbyte)((m + n)));
    return m;
  }
  static async Task R46(int r) { seed = (uint)(46 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a2 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a3 = Mk(r, x => (ushort)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M46(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("46 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M46(Span<int> a0, object[] a1, C[] a2, ushort[] a3, C c, int n, int m)
  {
    for (int i1 = 0; i1 < Math.Min(a1.Length, n); i1 += 1)
    {
      int i2 = -1; while (++i2 < a2.Length)
      {
        foreach (var e3 in a1)
        {
          if (a0[(i2 + m) & 15] > 2) a1 = null;
          a0[i2] = H2(SA[SA.Length - 1 - (n & 7)]);
        }
      }
      if (n >= a3[a3.Length - 1 - i1]) return m + (m % (a0[i1] | 1));
    }
    long v4 = c.B[(n) & 15].B;
    a0[(m + n) & 15] = a2[(m) & 15].F;
    for (int i5 = 0; i5 < a0.Length; i5 += 1)
    {
      try
      {
        C[] v6 = a2;
      }
      catch (Exception)
      {
        int[] v7 = RO;
      }
      int v8 = H2(a1.Length);
    }
    m += c.D.Length;
    SA = c.A;
    a2[(m) & 15].F = a2[(n) & 15].F;
    C[] v9 = a2;
    m += 2;
    n += a0.Length;
    try
    {
      n = (a3[(n) & 15] + H2(m));
      long v10 = c.B[(m) & 15].B;
    }
    catch (Exception)
    {
      for (int i11 = 0; i11 < (m & 7); i11 += 2)
      {
        m -= 2;
        S v12 = c.B[^1]; v12.A += i11; c.B[c.B.Length - 1 - i11] = v12; m ^= v12.A;
        if (((int)v4 > (int)unchecked((byte)(n)) && (n - n) >= i11))
        {
          a0[(i11 + i11) & 15] = (int)unchecked((sbyte)((m << 17)));
        }
        else
        {
          c.By[i11] = unchecked((byte)(SA[i11]));
        }
        S v13 = c.B[(i11 & 0x7fffffff) % (c.B.Length | 1)]; v13.A += ((c.D[i11] >= 1.5) ? (int)(n / (m | 1)) : (i11 | n)); c.B[i11] = v13; m ^= v13.A;
      }
      for (int i14 = SL.Length - 1; i14 >= 0; i14--)
      {
        for (int i15 = a1.Length - 1; i15 >= 0; i15--)
        {
          m += (n + RO[3]);
          n -= a3[i14];
        }
        try
        {
          n ^= n;
        }
        catch (DivideByZeroException)
        {
          for (int i16 = 0; i16 < SL.Length; i16 += 1)
          {
            int v17 = ((c.A[i14] % (i14 | 1)) - ((a2 != null) ? (int)a2[(i14 + i16) & 15].F : c.Next.F));
          }
        }
        S v18 = c.B[(m) & 15]; v18.A += m; c.B[i14] = v18; m ^= v18.A;
        c.A = SA;
      }
    }
    finally
    {
      object[] v19 = a1;
      a2 = a2;
    }
    return m;
  }
  static async Task R47(int r) { seed = (uint)(47 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a1 = Mk(r, x => (uint)x * 4000); var a2 = Mk(r, x => (short)x); var a3 = Mk(r, x => (sbyte)x); var a4 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M47(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("47 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M47(C[] a0, uint[] a1, short[] a2, sbyte[] a3, ReadOnlySpan<byte> a4, C c, int n, int m)
  {
    for (int i1 = a3.Length + 1 - 1; i1 >= 0; i1--)
    {
      n += RO[(i1 + 1) & 15];
      a0[(i1 + m) & 15].F = SA[SA.Length - 1 - (m & 7)];
      long[] v2 = SL;
      if ((RO[i1] & n) == ((n == i1) ? (int)a2[2] : H2(n))) continue;
    }
    if (c.Next.F <= m) return m + (int)SL[(n) & 15];
    try
    {
      int[] v3 = SA;
      for (int i4 = 0; i4 < a1.Length; i4 += 3)
      {
        m += c.By[(i4 * 2) & 15];
        if (c.Next.F != SA[i4])
        {
          foreach (var e5 in a4)
          {
            int v6 = e5;
            m += c.Next.F;
            ReadOnlySpan<byte> v7 = a4;
            c.F = v6;
          }
          long v8 = c.B[i4].B;
        }
        else
        {
          SL[i4] = a1[^1];
          a4 = a4;
        }
        m ^= 3;
      }
    }
    catch (IndexOutOfRangeException)
    {
      m -= c.F;
    }
    return m;
  }
  static async Task R48(int r) { seed = (uint)(48 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a1 = Mk(r, x => x); var a2 = Mk(r, x => x); var a3 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a4 = Mk(r, x => Mk(r, y => y + x)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M48(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("48 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M48(S[] a0, Span<int> a1, int[] a2, object[] a3, int[][] a4, C c, int n, int m)
  {
    for (int i1 = 0; i1 < (m & 7); i1 += 1)
    {
      for (int i2 = c.B.Length - 1; i2 >= 0; i2--)
      {
        if (i2 < a4[(i2 - 1) & 15][(n) & 15])
        {
          m -= (int)a0[(n) & 15].B;
          try
          {
            if ((int)c.B[i1].B > 100) break;
          }
          catch (Exception)
          {
            m += ((a1.Length + (i1 + i2)) / (n | 1));
            n -= c.By[i2];
          }
        }
      }
    }
    try
    {
      int i3 = -1; while (++i3 < a2.Length - 1)
      {
        for (int i4 = 0; i4 < (n & 15); i4 += 2)
        {
          m += a2[(m) & 15];
          a2[(n) & 15] = (int)unchecked((ushort)((n / (n | 1))));
        }
        a1[(n) & 15] = m;
      }
    }
    catch (Exception)
    {
      int i5 = 0; while (i5++ < Math.Min(n, 15) - 1)
      {
        int i6 = 0; while (i6++ < a1.Length - 1)
        {
          if (100 != (c.F * a0[i6].C))
          {
            m += (H1((int)c.B[i5].B) >> 32);
          }
          else
          {
            if (n < a3.Length) continue;
          }
          {
            ref int r7 = ref RO[i6];
            r7 += a2[(int)((uint)i6 / 2) & 15]; m += (int)r7;
          }
          {
            ref S r8 = ref c.B[i5 + 1];
            r8.A += (int)c.B[c.B.Length - 1 - (n & 7)].B; m += (int)r8.A;
          }
          SI = c.Next.F;
        }
        int i9 = -1; while (++i9 < a2.Length)
        {
          m += m;
          a1 = a1;
          if (i5 >= n)
          {
            m += H1(a1[(i9 & 7)]);
          }
          else
          {
            a2[(m & 7)] += a0[(m + i9) & 15].A;
          }
        }
        int[] v10 = a2;
      }
    }
    finally
    {
      Mix(c);
      int v11 = (int)(((long)n + c.B[(n) & 15].B) * a0[(n - 1) & 15].B);
    }
    return m;
  }
  static async Task R49(int r) { seed = (uint)(49 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a1 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M49(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("49 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M49(string[] a0, int[] a1, C c, int n, int m)
  {
    for (int i1 = a0.Length - 1; i1 >= 0; i1--)
    {
      m += RO.Length;
      S v2 = c.B[i1]; v2.A += a1[i1]; c.B[i1 + 1] = v2; m ^= v2.A;
    }
    a1[(m) & 15] = (int)unchecked((byte)((m - m)));
    {
      ref int r3 = ref a1[(m + m) & 15];
      r3 += H2(a1[(n - 1) & 15]); m += (int)r3;
    }
    if (a1[(n & 7)] == H2(H2(n)))
    {
      a1[(m) & 15] -= c.Str.Length;
      a1[(m & 0x7fffffff) % (a1.Length | 1)] -= (int)unchecked((sbyte)(c.B.Length));
    }
    else
    {
      m ^= (int)(long)(m << 28);
      int i4 = 0; while (i4++ < (n & 15))
      {
        for (int i5 = Math.Min(n, 14) - 1; i5 >= 0; i5--)
        {
          Mix(c);
        }
      }
    }
    return m;
  }
  static async Task R50(int r) { seed = (uint)(50 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x / 4.0); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a2 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M50(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("50 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M50(double[] a0, string a1, C[] a2, C c, int n, int m)
  {
    for (int i1 = 0; i1 < Math.Min(n, 15); i1 += 3)
    {
      m -= m;
      m ^= RO[(m) & 15];
      SA[(m) & 15] += a2[(n - 1) & 15].F;
      for (int i2 = 0, u2 = Math.Min(a2.Length, n); i2 < u2; i2++)
      {
        int v3 = (i1 / (i2 | 1));
        n ^= a2[(i1 & 0x7fffffff) % (a2.Length | 1)].F;
        v3 = (int)c.B[(m * 2) & 15].B;
        for (int i4 = 0; i4 < Math.Min(a0.Length, n); i4 += 1)
        {
          S v5 = c.B[i4]; v5.A += m; c.B[i2] = v5; m ^= v5.A;
          try
          {
            int v6 = a2.Length;
            string v7 = a1;
          }
          finally
          {
            m += a2.Length;
            S v8 = c.B[i4]; v8.A += a1[(v3) & 15]; c.B[(i2 + v3) & 15] = v8; m ^= v8.A;
          }
        }
      }
    }
    foreach (var e9 in a0)
    {
      int i10 = 0; while (i10++ < Math.Min(n, 14) - 1)
      {
        a0[i10] = H1((n ^ n));
        Mix(c);
      }
      for (int i11 = 0; i11 < a1.Length; i11 += 1)
      {
        foreach (var e12 in a1)
        {
          int v13 = e12;
          a2[(i11 & 7)].F = c.Next.A[(v13) & 15];
          v13 -= a1[(i11 - 1) & 15];
        }
      }
    }
    if (c.D != null)
    {
      m ^= 3;
      if (H2((m >> 9)) >= H2(a1[(n) & 15])) a0 = a0;
    }
    int i14 = 0; while (i14++ < (n & 15) - 1)
    {
      {
        ref int r15 = ref c.A[i14];
        r15 += c.A[(i14 + i14) & 15]; m += (int)r15;
      }
      int i16 = 0; while (i16++ < Math.Min(n, 14) - 1)
      {
        for (int i17 = 0; i17 < a2.Length; i17 += 1)
        {
          if (n >= m) return m + n;
          try
          {
            c.A = SA;
            double[] v18 = a0;
          }
          catch (IndexOutOfRangeException)
          {
            a0[(i17 - 1) & 15] = (int)unchecked((short)(31));
          }
          m += a1[1];
        }
        n += (SI ^ m);
        try
        {
          if (i16 != a2[(i16 * 2) & 15].F) continue;
          a0[i14] = c.A.Length;
        }
        catch (Exception)
        {
          double[] v19 = a0;
          double[] v20 = v19;
        }
      }
      int[] v21 = c.Next.A;
    }
    return m;
  }
  static async Task R51(int r) { seed = (uint)(51 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (sbyte)x); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a2 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a3 = Mk(r, x => (uint)x * 4000); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M51(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("51 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M51(sbyte[] a0, string a1, C[] a2, uint[] a3, C c, int n, int m)
  {
    for (int i1 = 2; i1 < Math.Min(n, 15); i1 += 1)
    {
      n -= (int)unchecked((short)(a2.Length));
      byte[] v2 = c.By;
    }
    for (int i3 = a0.Length - 1; i3 >= 0; i3--)
    {
      foreach (var e4 in a0)
      {
        int v5 = e4;
        m = a2.Length;
      }
      a3[i3] ^= unchecked((uint)(c.Next.F));
      if (a0[(i3 - 1) & 15] <= n) break;
      n += a1[i3];
    }
    return m;
  }
  static async Task R52(int r) { seed = (uint)(52 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => x); var a2 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M52(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("52 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M52(ushort[] a0, int[] a1, string a2, C c, int n, int m)
  {
    foreach (var e1 in a0)
    {
      int v2 = e1;
      try
      {
        S v3 = c.B[c.B.Length - 1 - (v2 & 7)]; v3.A += a2[(v2) & 15]; c.B[(v2) & 15] = v3; m ^= v3.A;
      }
      catch (IndexOutOfRangeException)
      {
        n = n;
        SL[SL.Length - 1 - (m & 7)] = (long)a0[(n + 1) & 15];
      }
      finally
      {
        SA[(m + n) & 15] = 100;
        try
        {
          if ((a1[v2] % a2[(n) & 15]) != SI) a0 = a0;
        }
        catch (NullReferenceException)
        {
          for (int i4 = 1; i4 < Math.Min(n, 14); i4 += 2)
          {
            ushort[] v5 = a0;
          }
          v2 ^= (m | v2);
        }
      }
    }
    for (int i6 = 2; i6 < SA.Length; i6 += 2)
    {
      n ^= a0.Length;
      a1[(i6 - 1) & 15] += (c.Next.A[i6] ^ i6);
      if (a1[i6] > c.B[c.B.Length - 1 - i6].A)
      {
        m ^= SI;
      }
      S v7 = c.B[(i6 + 1) & 15]; v7.A += a0.Length; c.B[i6 + 1] = v7; m ^= v7.A;
    }
    c.F = a0.Length;
    if ((255 * H2(n)) > a0[(m) & 15]) a1 = a1;
    for (int i8 = (n & 15) - 1; i8 >= 0; i8--)
    {
      n = (c.A[(i8 + 1) & 15] >> 25);
      a0[i8] = unchecked((ushort)(a0[(i8 & 7)]));
      RO[RO.Length - 1 - i8] = a2[(m) & 15];
      for (int i9 = Math.Min(a2.Length, n) - 1; i9 >= 0; i9--)
      {
        if (m != m)
        {
          if (c.D[(i8 + n) & 15] < 1.5) break;
          if ((uint)i9 < (uint)a2.Length)
          {
            n += n;
          }
        }
        else
        {
          ushort[] v10 = a0;
        }
      }
    }
    return m;
  }
  static async Task R53(int r) { seed = (uint)(53 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a1 = Mk(r, x => (short)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M53(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("53 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M53(string[] a0, short[] a1, C c, int n, int m)
  {
    for (int i1 = 2; i1 < Math.Min(n, 15); i1 += 1)
    {
      S v2 = c.B[i1]; v2.A += m; c.B[(i1 + m) & 15] = v2; m ^= v2.A;
      for (int i3 = 0, u3 = (n & 15); i3 < u3; i3++)
      {
        for (int i4 = 0; i4 < Math.Min(a1.Length, n); i4 += 2)
        {
          n -= (a1[(i1 - 1) & 15] - SI);
          {
            ref byte r5 = ref c.By[i1];
            r5 += unchecked((byte)(m)); m += (int)r5;
          }
          a1[(n) & 15] = unchecked((short)((i3 % (a1[i1] | 1))));
        }
      }
      c.F = c.Next.A[(i1 & 0x7fffffff) % (c.Next.A.Length | 1)];
    }
    return m;
  }
  static async Task R54(int r) { seed = (uint)(54 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => x); var a3 = Mk(r, x => x / 4.0); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M54(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("54 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M54(object[] a0, byte[] a1, int[] a2, double[] a3, C c, int n, int m)
  {
    for (int i1 = (m & 7) - 1; i1 >= 0; i1--)
    {
      for (int i2 = 2; i2 < Math.Min(n, 15); i2 += 3)
      {
        if (31 < i2) a0 = a0;
        a1[i2] = unchecked((byte)(n));
        int i3 = 0; while (i3++ < SA.Length - 1 - 1)
        {
          m += ((c.Next.F <= i3) ? (int)i1 : SA[(n * 2) & 15]);
        }
      }
      if (i1 != c.By[c.By.Length - 1 - i1]) a2 = a2;
      S v4 = c.B[(m) & 15]; v4.A += a1[i1]; c.B[i1] = v4; m ^= v4.A;
      foreach (var e5 in a2)
      {
        int v6 = e5;
        if (a2.Length == a1[i1]) return m + c.B[(n) & 15].C;
        int i7 = -1; while (++i7 < Math.Min(n, 15))
        {
          v6 = a1[i7];
          a2[(m) & 15] = a3.Length;
          a3[i1] = a1[(i1 & 7)];
        }
      }
    }
    int i8 = 0; while (i8++ < a0.Length - 1)
    {
      int i9 = 0; while (i9++ < Math.Min(n, 15) - 1)
      {
        if (a2[(n) & 15] != ((i9 / (i8 | 1)) >> 17))
        {
          if (a0[(i9 & 0x7fffffff) % (a0.Length | 1)] != null) m += 3;
          if (n < (int)c.B[i8].B)
          {
            int v10 = SI;
            RO[i8] = RO.Length;
          }
        }
      }
      m -= m;
      RO[(m) & 15] = c.Str[i8];
    }
    return m;
  }
  static async Task R55(int r) { seed = (uint)(55 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => Mk(r, y => y + x)); var a1 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a2 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M55(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("55 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M55(int[][] a0, C[] a1, string[] a2, C c, int n, int m)
  {
    foreach (var e1 in a2)
    {
      a1[(m - 1) & 15].F = (int)unchecked((ushort)(H2(n)));
    }
    int i2 = -1; while (++i2 < Math.Min(n, 14))
    {
      if (a2[(n) & 15] != null) m += 3;
      for (int i3 = a1.Length - 1; i3 >= 0; i3--)
      {
        a0[i2][(i3 + 1) & 15] = (int)unchecked((sbyte)(m));
        c.A = SA;
      }
    }
    for (int i4 = 0; i4 < (m & 7); i4 += 1)
    {
      a1[a1.Length - 1 - i4].F = a0[(i4 * 2) & 15][i4];
      for (int i5 = 2; i5 < (n & 15); i5 += 1)
      {
        a0[i4][i4] = a2.Length;
        m = ((a1.Length >= c.Next.F) ? (int)i5 : a0[i5][i4]);
        {
          ref S r6 = ref c.B[^1];
          r6.B += a1[i4].F; m += (int)r6.B;
        }
      }
      for (int i7 = 0, u7 = Math.Min(c.D.Length, n); i7 < u7; i7++)
      {
        a0[(i7 + i4) & 15][(i7 + i7) & 15] ^= (a1.Length + a0[(int)((uint)i4 / 2) & 15][(i4 & 7)]);
        a1[i4].F -= i7;
      }
    }
    try
    {
      int[] v8 = RO;
    }
    finally
    {
      n += a0.Length;
    }
    return m;
  }
  static async Task R56(int r) { seed = (uint)(56 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x / 4.0); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M56(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("56 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M56(int[] a0, double[] a1, C c, int n, int m)
  {
    for (int i1 = Math.Min(n, 15) - 1; i1 >= 0; i1--)
    {
      for (int i2 = 0, u2 = Math.Min(a0.Length, n); i2 < u2; i2++)
      {
        a1[i2] = (n >> 31);
        m ^= SI;
        c.B[i2].B ^= c.B[i1].B;
        if ((uint)i2 < (uint)a1.Length) return m + i2;
      }
      {
        ref double r3 = ref a1[i1];
        r3 += a0[a0.Length - 1 - i1]; m += (int)r3;
      }
    }
    try
    {
      n = n;
      a1[(m) & 15] = 7;
      long v4 = c.B[(m * 2) & 15].B;
    }
    catch (Exception)
    {
      long v5 = (c.B[(m) & 15].B + SL[(m * 2) & 15]);
      if (m == a0[(m - 1) & 15])
      {
        for (int i6 = (m & 7) - 1; i6 >= 0; i6--)
        {
          if (m >= (int)unchecked((sbyte)(a0[i6]))) return m + ((i6 >> 16) | (n + m));
          a0[a0.Length - 1 - i6] -= 7;
          {
            ref long r7 = ref SL[(i6 - 1) & 15];
            r7 += (int)c.B[i6].B; m += (int)r7;
          }
          a0[i6] += a0[(i6 & 0x7fffffff) % (a0.Length | 1)];
        }
        for (int i8 = a1.Length - 1; i8 >= 0; i8--)
        {
          {
            ref double r9 = ref a1[i8];
            r9 += a0[(n + 1) & 15]; m += (int)r9;
          }
        }
      }
    }
    return m;
  }
  static async Task R57(int r) { seed = (uint)(57 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a2 = Mk(r, x => (sbyte)x); var a3 = Mk(r, x => x * 3L); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M57(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("57 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M57(Span<int> a0, string[] a1, sbyte[] a2, long[] a3, C c, int n, int m)
  {
    foreach (var e1 in RO)
    {
      int v2 = e1;
      int i3 = -1; while (++i3 < Math.Min(n, 14))
      {
        for (int i4 = 1; i4 < a2.Length; i4 += 1)
        {
          m += c.B[(i3 * 2) & 15].A;
        }
      }
      try
      {
        try
        {
          foreach (var e5 in c.Str)
          {
            int v6 = e5;
            if (H2(a2[(m) & 15]) != SI) continue;
            a0[(v6) & 15] = n;
            long v7 = a3[3];
          }
        }
        catch (IndexOutOfRangeException)
        {
          m = a3.Length;
          if (((v2 >> 18) % (m | 1)) == (int)a3[(n) & 15])
          {
            a0 = a0;
            S v8 = c.B[(m) & 15]; v8.A += n; c.B[^1] = v8; m ^= v8.A;
          }
          else
          {
            a2[(m) & 15] = unchecked((sbyte)(n));
            m += n;
          }
        }
        SL[(m) & 15] = a3[(v2) & 15];
        for (int i9 = 0, u9 = Math.Min(a0.Length, n); i9 < u9; i9++)
        {
          for (int i10 = 0; i10 < a2.Length - 1; i10 += 1)
          {
            v2 -= i9;
          }
          a0[i9] = ((n >= n) ? (int)c.B[(m) & 15].A : c.By[c.By.Length - 1 - i9]);
          a3[(int)((uint)i9 / 2) & 15] -= a3[i9];
        }
      }
      catch (Exception)
      {
        a3[(v2) & 15] = SL[(n) & 15];
        c.A[0] = ((n - n) + c.By.Length);
      }
      int v11 = a0[(n) & 15];
    }
    return m;
  }
  static async Task R58(int r) { seed = (uint)(58 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a1 = Mk(r, x => (sbyte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M58(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("58 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M58(object[] a0, sbyte[] a1, C c, int n, int m)
  {
    for (int i1 = 0; i1 < Math.Min(a0.Length, n); i1 += 1)
    {
      a1[i1] = unchecked((sbyte)((int)(long)m));
    }
    {
      ref int r2 = ref RO[RO.Length - 1 - (n & 7)];
      r2 += ((n != n) ? (int)c.By[(n) & 15] : ((m == m) ? (int)m : m)); m += (int)r2;
    }
    for (int i3 = 0; i3 < Math.Min(n, 15); i3 += 1)
    {
      c.Next.F++;
      m -= a1[i3];
      a1[^1] = unchecked((sbyte)((1 >> 11)));
    }
    m ^= (a1[(n) & 15] & 0);
    int v4 = ((a1[(m) & 15] & (m << 10)) % (a1[(m) & 15] | 1));
    if (a1[(v4) & 15] == a1[(v4 + 1) & 15]) a0 = a0;
    if (n < a1.Length) a0 = a0;
    foreach (var e5 in a0)
    {
      int i6 = -1; while (++i6 < c.By.Length + 1)
      {
        for (int i7 = a1.Length - 1; i7 >= 0; i7--)
        {
          n ^= H1((int)SL[(m - 1) & 15]);
          m += 100;
          m += a1[i6];
          m += (i7 / (((m <= m) ? (int)n : a1[(m) & 15]) | 1));
        }
        for (int i8 = 0; i8 < a0.Length - 1; i8 += 1)
        {
          RO[i6] = a1[(i8 & 0x7fffffff) % (a1.Length | 1)];
          a1[a1.Length - 1 - (m & 7)] = unchecked((sbyte)(a1[i8]));
          try
          {
            if ((uint)i8 < (uint)SA.Length) return m + (int)unchecked((short)((int)unchecked((sbyte)(i8))));
            if (a1[i6] < (int)unchecked((short)((n & n)))) continue;
            a1[i6] = unchecked((sbyte)(c.By[(i8 + 1) & 15]));
          }
          catch (DivideByZeroException)
          {
            a0 = a0;
            S v9 = c.B[(i8 + 1) & 15]; v9.A += (int)unchecked((short)((int)unchecked((ushort)(i8)))); c.B[(i6 & 7)] = v9; m ^= v9.A;
          }
        }
      }
      for (int i10 = 0; i10 < c.Str.Length; i10 += 1)
      {
        for (int i11 = 0; i11 < Math.Min(a0.Length, n); i11 += 2)
        {
          m += ((a1[i10] >= (m | i10)) ? (int)((((uint)i10 < (uint)c.Str.Length) ? (int)n : i11) >> 23) : (int)unchecked((sbyte)(a1.Length)));
          m += n;
        }
      }
    }
    return m;
  }
  static async Task R59(int r) { seed = (uint)(59 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => (ushort)x); var a2 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M59(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("59 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M59(int[] a0, ushort[] a1, string a2, C c, int n, int m)
  {
    for (int i1 = 1; i1 < (m & 7); i1 += 1)
    {
      n -= i1;
      for (int i2 = 0, u2 = a2.Length; i2 < u2; i2++)
      {
        a2 = a2;
        m += H1(255);
        string v3 = a2;
        for (int i4 = 0, u4 = (n & 15); i4 < u4; i4++)
        {
          n = (int)unchecked((sbyte)((int)(long)n));
          S v5 = c.B[(m) & 15]; v5.A += a0[(int)((uint)i1 / 2) & 15]; c.B[(i2 & 7)] = v5; m ^= v5.A;
        }
      }
    }
    for (int i6 = 0; i6 < (m & 7); i6 += 3)
    {
      try
      {
        m += H1(a2[(i6 + n) & 15]);
      }
      catch (Exception)
      {
        for (int i7 = 1; i7 < a0.Length + 1; i7 += 1)
        {
          foreach (var e8 in c.By)
          {
            int v9 = e8;
            a0[2] += (int)unchecked((short)(31));
          }
        }
      }
      int v10 = ((a2.Length * (int)SL[i6]) >> 8);
      v10 += a1[i6];
      a2 = a2;
    }
    int v11 = SL.Length;
    foreach (var e12 in c.D)
    {
      SA[(n) & 15] = (v11 & m);
    }
    a0[a0.Length - 1 - (m & 7)] -= -1;
    a1[(v11) & 15] = unchecked((ushort)((int)c.B[(n) & 15].B));
    int[] v13 = a0;
    try
    {
      a0[(n) & 15] += (int)c.B[(m) & 15].B;
      int v14 = a1[(v11 + v11) & 15];
    }
    catch (DivideByZeroException)
    {
      SA[(m - 1) & 15] = a0[(m) & 15];
    }
    return m;
  }
  static async Task R60(int r) { seed = (uint)(60 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M60(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("60 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M60(C[] a0, ReadOnlySpan<byte> a1, S[] a2, C c, int n, int m)
  {
    foreach (var e1 in a1)
    {
      int v2 = e1;
      a2[(n) & 15].C -= unchecked((byte)(v2));
      int v3 = c.Next.F;
      v2 += (-1 / (((v3 < m) ? (int)(int)a2[(v3) & 15].B : v3) | 1));
    }
    a0[(m + 1) & 15].F = m;
    a0[0].F = (SI + m);
    for (int i4 = (m & 7) - 1; i4 >= 0; i4--)
    {
      if (i4 <= (SA[^2] ^ (int)a2[(i4 & 0x7fffffff) % (a2.Length | 1)].B))
      {
        a1 = a1;
        if (a2 == null)
        {
          try
          {
            int v5 = c.Str[i4];
            a0[(v5) & 15].F = (int)unchecked((short)(v5));
          }
          catch (IndexOutOfRangeException)
          {
            m += 1;
            m += n;
          }
        }
        else
        {
          S v6 = a2[(i4 + m) & 15]; v6.A += m; a2[a2.Length - 1 - (n & 7)] = v6; m ^= v6.A;
          a0[i4].F = a0[^2].F;
        }
      }
      int v7 = (((i4 >> 27) % ((m / (i4 | 1)) | 1)) + i4);
    }
    return m;
  }
  static async Task R61(int r) { seed = (uint)(61 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (sbyte)x); var a3 = Mk(r, x => (byte)x); var a4 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M61(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("61 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M61(short[] a0, ReadOnlySpan<byte> a1, sbyte[] a2, byte[] a3, string[] a4, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a4.Length - 1; i1 += 1)
    {
      int i2 = 0; while (i2++ < a1.Length - 1)
      {
        if (31 <= n) continue;
      }
      if (n < (int)c.B[(n & 7)].B)
      {
        a1 = a1;
      }
      a2[(i1 + n) & 15] = unchecked((sbyte)((int)unchecked((byte)((n << 26)))));
    }
    for (int i3 = a4.Length - 1; i3 >= 0; i3--)
    {
      {
        ref byte r4 = ref a3[i3];
        r4 += unchecked((byte)((100 - a0[i3]))); m += (int)r4;
      }
      short[] v5 = a0;
    }
    if (c.Str.Length >= 3)
    {
      if (a4[(m & 0x7fffffff) % (a4.Length | 1)] != null) m += 3;
      m -= 0;
    }
    c.D[(m) & 15] = a3.Length;
    int v6 = n;
    c.A = SA;
    n -= c.F;
    if ((uint)m < (uint)c.D.Length) return m + n;
    try
    {
      m += (int)unchecked((byte)(a2[(v6 + n) & 15]));
    }
    catch (Exception)
    {
      for (int i7 = 0, u7 = a3.Length - 1; i7 < u7; i7++)
      {
        SL[i7] += SL[i7 - 1];
        a1 = a1;
        for (int i8 = 1; i8 < Math.Min(c.Next.A.Length, n); i8 += 1)
        {
          for (int i9 = 0; i9 < a1.Length; i9 += 1)
          {
            int v10 = SI;
          }
          try
          {
            if (i7 == a0[(i7 & 7)]) break;
            m += c.F;
          }
          catch (NullReferenceException)
          {
            c.D[(v6) & 15] += i8;
          }
          finally
          {
            S v11 = c.B[i8]; v11.A += c.A[i8]; c.B[(i8 & 7)] = v11; m ^= v11.A;
          }
          a2[2] = unchecked((sbyte)(a2[i8]));
          c.A = SA;
        }
      }
    }
    finally
    {
      m -= (int)unchecked((short)(a2.Length));
      n -= n;
    }
    return m;
  }
  static async Task R62(int r) { seed = (uint)(62 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M62(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("62 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M62(Span<int> a0, ReadOnlySpan<byte> a1, S[] a2, C c, int n, int m)
  {
    for (int i1 = 0, u1 = Math.Min(n, 15); i1 < u1; i1++)
    {
      long v2 = SL[(n) & 15];
      for (int i3 = 0, u3 = (m & 7); i3 < u3; i3++)
      {
        for (int i4 = 0; i4 < a0.Length; i4 += 3)
        {
          a0 = a0;
        }
      }
    }
    for (int i5 = 0; i5 < Math.Min(n, 14); i5 += 1)
    {
      {
        ref S r6 = ref a2[(m) & 15];
        a2 = a2;
        r6.A += c.A[i5]; m += (int)r6.A;
      }
      for (int i7 = -1; i7 < Math.Min(a1.Length, n); i7 += 1)
      {
        c.B[(n & 7)].C = unchecked((byte)(a0[1]));
        if (c.B.Length >= a2[(n) & 15].A)
        {
          n += c.Next.F;
          int i8 = -1; while (++i8 < (n & 15))
          {
            SA[(i7 & 0x7fffffff) % (SA.Length | 1)] = (a0[a0.Length - 1 - i8] * c.Next.A[i8]);
            a0[(n) & 15] = a2.Length;
            a0 = a0;
          }
        }
      }
      {
        ref S r9 = ref a2[(i5 & 7)];
        r9.A += n; m += (int)r9.A;
      }
      a2[i5].A += n;
    }
    n ^= (int)a2[(n) & 15].B;
    for (int i10 = 0; i10 < a0.Length; i10 += 1)
    {
      foreach (var e11 in a1)
      {
        int v12 = e11;
        a2[(v12 - 1) & 15].A = n;
        c.F = a2.Length;
      }
      Mix(c);
    }
    int i13 = 0; while (i13++ < (m & 7) - 1)
    {
      n += (SA[i13] >> 6);
    }
    c = c.Next;
    S[] v14 = a2;
    c.Next.A[(m) & 15] = RO[(m) & 15];
    v14[(m) & 15].B = SL[(m) & 15];
    return m;
  }
  static async Task R63(int r) { seed = (uint)(63 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a1 = Mk(r, x => (uint)x * 4000); var a2 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a3 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M63(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("63 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M63(C[] a0, uint[] a1, object[] a2, string[] a3, C c, int n, int m)
  {
    foreach (var e1 in a2)
    {
      if ((uint)n < (uint)c.A.Length)
      {
        a0[(n) & 15].F ^= 31;
      }
      else
      {
        a0[(m * 2) & 15].F = H2((n + n));
        for (int i2 = 0, u2 = RO.Length - 1; i2 < u2; i2++)
        {
          n += c.Next.A[i2];
          a2[i2] = "x";
          m += -1;
        }
      }
    }
    a0[(m) & 15].F = m;
    foreach (var e3 in SA)
    {
      int v4 = e3;
      if (n >= (int)SL[(n) & 15])
      {
        int i5 = -1; while (++i5 < (n & 15))
        {
          a1[(i5 & 7)] -= unchecked((uint)(v4));
        }
        n ^= (a0[(m) & 15].F ^ m);
      }
      a0[a0.Length - 1 - (n & 7)].F = SA[(m) & 15];
      int v6 = (int)a1[(int)((uint)m / 2) & 15];
    }
    n += 1;
    c.A[(n) & 15] = c.Str.Length;
    c.By[^2] += unchecked((byte)(-1));
    a1[(n) & 15] = unchecked((uint)(255));
    m -= 2;
    a2[n + 1] = null;
    if ((uint)n < (uint)c.A.Length)
    {
      int v7 = (H2(a0[(m) & 15].F) << 18);
      n += c.Next.F;
    }
    else
    {
      a0 = a0;
      for (int i8 = 0; i8 < a2.Length - 1; i8 += 1)
      {
        for (int i9 = 1; i9 < (n & 15); i9 += 1)
        {
          for (int i10 = 0; i10 < a0.Length; i10 += 3)
          {
            long v11 = a1[i8];
            if (a2 == null) continue;
          }
          C[] v12 = a0;
          C[] v13 = a0;
        }
        S v14 = c.B[i8]; v14.A += n; c.B[c.B.Length - 1 - i8] = v14; m ^= v14.A;
        {
          ref int r15 = ref c.A[i8];
          r15 += (int)unchecked((byte)(c.B.Length)); m += (int)r15;
        }
        a0[(i8 & 7)].F = a3.Length;
      }
    }
    return m;
  }
  static async Task R64(int r) { seed = (uint)(64 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => x % 3 == 0 ? null : (object)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M64(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("64 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M64(S[] a0, short[] a1, object[] a2, C c, int n, int m)
  {
    for (int i1 = 0, u1 = a2.Length; i1 < u1; i1++)
    {
      Mix(c);
      for (int i2 = 0; i2 < Math.Min(n, 14); i2 += 1)
      {
        int v3 = a0[i2].A;
      }
      if ((n >> 23) > (int)unchecked((short)(7))) continue;
    }
    int i4 = 0; while (i4++ < a1.Length - 1)
    {
      a1[i4] -= unchecked((short)(255));
      foreach (var e5 in a2)
      {
        a0[i4].B -= SL[i4];
        {
          ref S r6 = ref a0[i4];
          r6.B += a0[i4].A; m += (int)r6.B;
        }
      }
    }
    for (int i7 = a0.Length - 1; i7 >= 0; i7--)
    {
      m -= a1[i7];
    }
    return m;
  }
  static async Task R65(int r) { seed = (uint)(65 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a2 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a3 = Mk(r, x => Mk(r, y => y + x)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M65(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("65 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M65(sbyte[] a0, object[] a1, string a2, int[][] a3, C c, int n, int m)
  {
    foreach (var e1 in SL)
    {
      Mix(c);
    }
    int i2 = 0; while (i2++ < a1.Length - 1)
    {
      a0 = new sbyte[16];
      m += i2;
      long v3 = SL[SL.Length - 1 - i2];
    }
    try
    {
      long v4 = ((long)H1(m) ^ SL[(m) & 15]);
      a3[(m) & 15][(int)((uint)m / 2) & 15] += RO[(n) & 15];
    }
    catch (NullReferenceException)
    {
      n -= c.Str[c.Str.Length - 1 - (m & 7)];
    }
    n -= a0.Length;
    c.Next.F++;
    {
      ref int r5 = ref SA[SA.Length - 1 - (n & 7)];
      r5 += 0; m += (int)r5;
    }
    c.By[(n & 0x7fffffff) % (c.By.Length | 1)] = unchecked((byte)((((m >= n) ? (int)m : m) % (H2(m) | 1))));
    SL[(n) & 15] = c.B[(n + n) & 15].B;
    SI = (1 - a0[(m) & 15]);
    return m;
  }
  static async Task R66(int r) { seed = (uint)(66 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a1 = Mk(r, x => x * 3L); var a2 = Mk(r, x => (uint)x * 4000); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M66(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("66 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M66(S[] a0, long[] a1, uint[] a2, C c, int n, int m)
  {
    for (int i1 = 0; i1 < SA.Length; i1 += 1)
    {
      int i2 = 0; while (i2++ < (m & 7) - 1)
      {
        c.Next.A[i2] = ((n & i1) - a0[(m & 7)].A);
        int v3 = i2;
      }
      int i4 = 0; while (i4++ < (m & 7) - 1)
      {
        for (int i5 = 0; i5 < Math.Min(n, 15); i5 += 1)
        {
          m += a0[i4].A;
          SA[i1] = i5;
          byte[] v6 = c.By;
          n = (int)a2[(n) & 15];
        }
        int i7 = 0; while (i7++ < (m & 7) - 1)
        {
          c = c.Next;
          a0[i4].A += 7;
          m += (((i1 + n) != H2(n)) ? (int)(int)SL[i4] : (int)unchecked((short)(i7)));
          a1[(m + 1) & 15] = a2[i1];
        }
        m += ((c.D[i1] != 1.5) ? (int)((i1 % (n | 1)) ^ c.F) : 1);
      }
    }
    int i8 = -1; while (++i8 < a2.Length)
    {
      n -= a0[i8].A;
      {
        ref long r9 = ref a1[i8];
        r9 += c.Next.F; m += (int)r9;
      }
    }
    return m;
  }
  static async Task R67(int r) { seed = (uint)(67 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x); var a2 = Mk(r, x => (sbyte)x); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M67(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("67 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M67(int[] a0, int[] a1, sbyte[] a2, Span<int> a3, C c, int n, int m)
  {
    for (int i1 = 0; i1 < Math.Min(n, 15); i1 += 1)
    {
      if (m >= ((i1 >= m) ? (int)7 : a0[(i1 + i1) & 15])) continue;
      a2[(int)((uint)i1 / 2) & 15] ^= unchecked((sbyte)((0 - c.Next.A.Length)));
    }
    for (int i2 = 0; i2 < a1.Length; i2 += 3)
    {
      c.A = a1;
    }
    m += ((int)unchecked((byte)(a0.Length)) * (a2[(n) & 15] << 23));
    m += (H1(a1[(m) & 15]) ^ a1[(n & 7)]);
    a1 = new int[16];
    int v3 = (int)c.B[c.B.Length - 1 - (n & 7)].B;
    try
    {
      a2[(n + n) & 15] ^= unchecked((sbyte)(H2(m)));
    }
    catch (IndexOutOfRangeException)
    {
      int v4 = (((m >= m) ? (int)c.A[(n - 1) & 15] : n) * (c.D.Length & c.A[(m + 1) & 15]));
    }
    try
    {
      a2[(n - 1) & 15] = unchecked((sbyte)(a0[(v3) & 15]));
      SA[(m) & 15] ^= v3;
    }
    catch (IndexOutOfRangeException)
    {
      int i5 = 0; while (i5++ < Math.Min(n, 15) - 1)
      {
        a3[(i5 - 1) & 15] -= a0.Length;
        {
          ref int r6 = ref a0[(v3) & 15];
          r6 += a3[(i5 + n) & 15]; m += (int)r6;
        }
      }
    }
    finally
    {
      m -= (int)SL[(m) & 15];
    }
    int i7 = 0; while (i7++ < Math.Min(n, 15) - 1)
    {
      int v8 = v3;
    }
    a2[(v3) & 15] += unchecked((sbyte)(m));
    for (int i9 = 0, u9 = c.Next.A.Length; i9 < u9; i9++)
    {
      {
        ref int r10 = ref a0[(i9 + m) & 15];
        r10 += 100; m += (int)r10;
      }
    }
    try
    {
      sbyte[] v11 = a2;
    }
    finally
    {
      a3[(m + 1) & 15] = a1[(v3 - 1) & 15];
      foreach (var e12 in a1)
      {
        int v13 = e12;
        a3[a3.Length - 1 - (v3 & 7)] = (c.Next.F * a1.Length);
        a0[(m & 7)] -= a1.Length;
        S[] v14 = c.B;
      }
    }
    return m;
  }
  static async Task R68(int r) { seed = (uint)(68 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (uint)x * 4000); var a3 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a4 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M68(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("68 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M68(Span<int> a0, short[] a1, uint[] a2, S[] a3, ReadOnlySpan<byte> a4, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a4.Length - 1; i1 += 3)
    {
      for (int i2 = 0; i2 < a0.Length - 1; i2 += 1)
      {
        int v3 = ((int)unchecked((ushort)(c.Next.F)) / (a1.Length | 1));
        for (int i4 = 0; i4 < Math.Min(n, 15); i4 += 1)
        {
          try
          {
            if (a1.Length <= a4[i2]) a1 = a1;
            if (a1[i1] < v3) return m + (int)a2[i4];
            a2[(v3) & 15] = unchecked((uint)(a3.Length));
          }
          catch (IndexOutOfRangeException)
          {
            m += (n << 6);
          }
          try
          {
            if (H1(a4.Length) != a0[i2]) return m + (int)unchecked((sbyte)(v3));
            m += n;
          }
          catch (Exception)
          {
            S v5 = a3[i4]; v5.A += i4; a3[(i4 + i1) & 15] = v5; m ^= v5.A;
            long[] v6 = SL;
          }
          finally
          {
            S v7 = a3[(v3) & 15]; v7.A += RO[i4]; a3[i1] = v7; m ^= v7.A;
          }
          a1[(n) & 15] -= unchecked((short)(a4.Length));
          m += (H2(H1(n)) / (a1[i1] | 1));
        }
      }
      c.A = SA;
    }
    int i8 = 0; while (i8++ < a3.Length - 1)
    {
      {
        ref S r9 = ref a3[(n + 1) & 15];
        r9.A += n; m += (int)r9.A;
      }
      if ((int)unchecked((sbyte)((int)unchecked((short)(n)))) == c.By[(m) & 15])
      {
        a3 = a3;
      }
      else
      {
        a1[3] -= unchecked((short)(a4.Length));
      }
      long v10 = ((SL[(n) & 15] - (long)i8) + SL[i8]);
      a1[(m & 7)] = unchecked((short)((int)unchecked((sbyte)((int)unchecked((sbyte)(n))))));
    }
    for (int i11 = -1; i11 < Math.Min(n, 15); i11 += 1)
    {
      for (int i12 = 0, u12 = c.B.Length; i12 < u12; i12++)
      {
        n += a0[a0.Length - 1 - i11];
        int v13 = (int)unchecked((byte)(a2.Length));
        if (H1(H2(m)) == RO[i11]) a3 = c.B;
        if (c.Str[(i11 + n) & 15] == a3[i12].A) continue;
      }
    }
    return m;
  }
  static async Task R69(int r) { seed = (uint)(69 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => (uint)x * 4000); var a2 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a3 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a4 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M69(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("69 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M69(int[] a0, uint[] a1, C[] a2, object[] a3, byte[] a4, C c, int n, int m)
  {
    for (int i1 = 0, u1 = Math.Min(a2.Length, n); i1 < u1; i1++)
    {
      c.A = SA;
      {
        ref int r2 = ref a0[(m) & 15];
        r2 += i1; m += (int)r2;
      }
      n = a0[i1];
    }
    if (a2[(m - 1) & 15].F <= a0[(n & 0x7fffffff) % (a0.Length | 1)])
    {
      m = c.Str[(n) & 15];
      if (a4[(m) & 15] > (int)(a1[a1.Length - 1 - (m & 7)] * (long)n)) return m + a2[(m + 1) & 15].F;
    }
    else
    {
      a3[(n) & 15] = c.Str;
    }
    for (int i3 = 1; i3 < SL.Length; i3 += 2)
    {
      a1[(i3 * 2) & 15] += unchecked((uint)((c.A[i3 + 1] ^ H2(m))));
      if (a2.Length > a1.Length) return m + H2(n);
      n ^= c.Next.F;
      if (a3[i3] != null) m += 3;
    }
    a3[(m + 1) & 15] = "x";
    int v4 = 7;
    c.A[c.A.Length - 1 - (m & 7)] += a2.Length;
    a2 = a2;
    SA = c.A;
    int i5 = 0; while (i5++ < (m & 7) - 1)
    {
      a1[i5] ^= unchecked((uint)(a4.Length));
      SA[3] += m;
      if ((a3.Length & (n ^ i5)) >= a4[i5]) return m + a4[(n - 1) & 15];
      {
        ref S r6 = ref c.B[c.B.Length - 1 - (n & 7)];
        r6.A += a4[a4.Length - 1 - (v4 & 7)]; m += (int)r6.A;
      }
    }
    return m;
  }
  static async Task R70(int r) { seed = (uint)(70 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x * 3L); var a1 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M70(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("70 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M70(long[] a0, C[] a1, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a1.Length; i1 += 2)
    {
      for (int i2 = 0; i2 < c.A.Length - 1; i2 += 2)
      {
        a1[a1.Length - 1 - i1].F ^= n;
        c.Next.A[^1] = (i1 + a1[(n) & 15].F);
        a1[(i1 + i2) & 15].F = (int)a0[i1];
      }
      foreach (var e3 in RO)
      {
        int v4 = e3;
        c.Next.F++;
        c.By[(n) & 15] = unchecked((byte)((int)unchecked((byte)(c.Str[(i1 - 1) & 15]))));
        m ^= (((uint)i1 < (uint)SA.Length) ? (int)i1 : SI);
      }
      if (SA.Length <= (RO[i1] % ((int)unchecked((sbyte)(n)) | 1))) a1 = a1;
      a1 = a1;
    }
    for (int i5 = 0; i5 < c.D.Length; i5 += 1)
    {
      if (((int)(long)m >= a1[(i5 & 7)].F || (uint)i5 < (uint)c.Str.Length)) return m + a1[i5].F;
      for (int i6 = Math.Min(n, 15) - 1; i6 >= 0; i6--)
      {
        a0[i6] = (long)(i5 / (i6 | 1));
        int i7 = -1; while (++i7 < Math.Min(n, 15))
        {
          m += (int)unchecked((byte)(i7));
          m += H2(a1[i7].F);
        }
        SA[i6] = c.A[i6];
      }
      if (c.Str.Length < m) a1 = a1;
    }
    return m;
  }
  static async Task R71(int r) { seed = (uint)(71 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => Mk(r, y => y + x)); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M71(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("71 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M71(int[][] a0, short[] a1, int[] a2, C c, int n, int m)
  {
    foreach (var e1 in a0)
    {
      for (int i2 = 0, u2 = a1.Length; i2 < u2; i2++)
      {
        long v3 = c.B[(i2 + 1) & 15].B;
      }
    }
    n += n;
    a2[^2] = 100;
    for (int i4 = 2; i4 < Math.Min(c.By.Length, n); i4 += 1)
    {
      a0[(i4 & 7)][(n) & 15] = a1[i4];
    }
    if (255 > a0[(m) & 15][(m) & 15]) a0 = a0;
    a1[(n) & 15] = unchecked((short)(a2[(m) & 15]));
    a1[(m) & 15] = unchecked((short)(a0[(m) & 15][(m + 1) & 15]));
    a1[(n & 7)] += unchecked((short)(m));
    for (int i5 = (m & 7) - 1; i5 >= 0; i5--)
    {
      for (int i6 = 0; i6 < Math.Min(a0.Length, n); i6 += 2)
      {
        m += c.Next.F;
        short[] v7 = a1;
      }
      c.Next.A[i5] = a1[(m & 0x7fffffff) % (a1.Length | 1)];
      int v8 = ((c.Str.Length ^ a1[(n + 1) & 15]) % (a1[i5] | 1));
    }
    return m;
  }
  static async Task R72(int r) { seed = (uint)(72 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a1 = Mk(r, x => x / 4.0); var a2 = Mk(r, x => (short)x); var a3 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a4 = Mk(r, x => Mk(r, y => y + x)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M72(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("72 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M72(C[] a0, double[] a1, short[] a2, string[] a3, int[][] a4, C c, int n, int m)
  {
    for (int i1 = 0; i1 < c.Str.Length; i1 += 3)
    {
      a0[i1].F ^= a2[(i1 + 1) & 15];
      m -= 31;
      string[] v2 = a3;
      c.D[i1] = m;
    }
    int i3 = 0; while (i3++ < (m & 7) - 1)
    {
      a2[(m * 2) & 15] ^= unchecked((short)((int)SL[SL.Length - 1 - i3]));
      if ((int)unchecked((short)(a0[(i3 & 7)].F)) >= a2[i3]) return m + H1(-1);
    }
    if (a2[(m & 7)] > c.F)
    {
      m ^= n;
    }
    else
    {
      int i4 = -1; while (++i4 < a4.Length)
      {
        a2 = a2;
        m ^= H1(SA[i4]);
      }
    }
    int i5 = -1; while (++i5 < (m & 7))
    {
      int i6 = 0; while (i6++ < (n & 15) - 1)
      {
        SI = a2.Length;
      }
      a2[(m) & 15] = unchecked((short)((a2[i5] * (int)unchecked((short)(i5)))));
      c.Next.F++;
    }
    S v7 = c.B[(n) & 15]; v7.A += 7; c.B[(m) & 15] = v7; m ^= v7.A;
    for (int i8 = 0, u8 = a2.Length; i8 < u8; i8++)
    {
      a4 = a4;
    }
    if ((uint)n < (uint)a1.Length)
    {
      a4[(n + 1) & 15][(m) & 15] = m;
      C[] v9 = a0;
    }
    return m;
  }
  static async Task R73(int r) { seed = (uint)(73 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x * 3L); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => (byte)x); var a3 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a4 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M73(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("73 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M73(long[] a0, sbyte[] a1, byte[] a2, C[] a3, S[] a4, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < a3.Length)
    {
      a2[i1] = unchecked((byte)(RO[(n * 2) & 15]));
      foreach (var e2 in c.A)
      {
        int v3 = e2;
        a1[(i1 & 7)] += unchecked((sbyte)(c.B.Length));
        if (a2.Length < a2.Length)
        {
          n ^= c.Next.F;
        }
      }
    }
    if (a3[(int)((uint)n / 2) & 15].F > c.F)
    {
      a0[1] = c.B[^2].B;
      try
      {
        if (a2[(m) & 15] == ((c.D[(int)((uint)m / 2) & 15] < 1.5) ? (int)n : a3.Length)) return m + n;
      }
      catch (IndexOutOfRangeException)
      {
        n -= a1[(n) & 15];
        a3[(m) & 15].F -= SI;
      }
    }
    sbyte[] v4 = a1;
    n = 255;
    c.D[(n) & 15] += (c.Next.A[(n) & 15] * v4[1]);
    v4 = new sbyte[16];
    c.Next.A[(n) & 15] -= v4[(m) & 15];
    S[] v5 = a4;
    int i6 = 0; while (i6++ < (m & 7) - 1)
    {
      m ^= a2[a2.Length - 1 - (n & 7)];
      try
      {
        for (int i7 = 0; i7 < Math.Min(v5.Length, n); i7 += 1)
        {
          for (int i8 = a3.Length - 1; i8 >= 0; i8--)
          {
            m += (int)((a4[(i7 & 0x7fffffff) % (a4.Length | 1)].B + c.B[c.B.Length - 1 - i6].B) - (long)i6);
            m += v5[i6].A;
            string v9 = c.Str;
          }
          c.B[i6].B ^= a4[(i7 & 7)].B;
          a2[i6] -= unchecked((byte)(m));
          if ((int)unchecked((ushort)(a3.Length)) < a1.Length) continue;
        }
      }
      finally
      {
        for (int i10 = 0, u10 = c.Str.Length - 1; i10 < u10; i10++)
        {
          if (1 <= v4[i10]) continue;
          a4[(i6 + i10) & 15].B = (a0[(n) & 15] * a4[(i10 * 2) & 15].B);
        }
      }
    }
    return m;
  }
  static async Task R74(int r) { seed = (uint)(74 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a2 = Mk(r, x => (byte)x); var a3 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a4 = Mk(r, x => Mk(r, y => y + x)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M74(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("74 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M74(int[] a0, string a1, ReadOnlySpan<byte> a2, S[] a3, int[][] a4, C c, int n, int m)
  {
    for (int i1 = Math.Min(a3.Length, n) - 1; i1 >= 0; i1--)
    {
      int v2 = ((c.A.Length >= m) ? (int)a4[i1].Length : a2[i1]);
      int[] v3 = a0;
    }
    for (int i4 = (m & 7) - 1; i4 >= 0; i4--)
    {
      int i5 = -1; while (++i5 < (n & 15))
      {
        try
        {
          n += (a0[i5] | (a1.Length >> 16));
        }
        catch (NullReferenceException)
        {
          {
            ref S r6 = ref a3[i5];
            r6.B += c.By.Length; m += (int)r6.B;
          }
          for (int i7 = 2; i7 < (n & 15); i7 += 3)
          {
            a4[m + 1][(n) & 15] = (a2[(n) & 15] - H1(i7));
            m += a2[i5];
            if ((uint)i7 < (uint)a0.Length) return m + 0;
          }
        }
        SI = m;
        int i8 = 0; while (i8++ < a2.Length - 1)
        {
          ReadOnlySpan<byte> v9 = a2;
          a4[(m) & 15][i4] = c.F;
        }
        {
          ref S r10 = ref a3[i4];
          a3 = a3;
          r10.A += i4; m += (int)r10.A;
        }
      }
      for (int i11 = 2; i11 < (n & 15); i11 += 1)
      {
        a4[i11][i4] ^= c.Str[0];
        c.B[c.B.Length - 1 - i11].B = a3[i4].B;
      }
      for (int i12 = 0; i12 < Math.Min(n, 15); i12 += 1)
      {
        for (int i13 = (n & 15) - 1; i13 >= 0; i13--)
        {
          m += i13;
          {
            ref int r14 = ref a0[i4];
            r14 += a3[i12].A; m += (int)r14;
          }
          a3[(m) & 15].B = (a3[(n + 1) & 15].B + a3[i13].B);
        }
        a1 = a1;
        try
        {
          for (int i15 = 2; i15 < Math.Min(n, 14); i15 += 3)
          {
            m += (H2(SI) + (H1(i4) << 9));
            if (a4 != null) break;
            int v16 = a1[(i4 + 1) & 15];
            Mix(c);
          }
          c.A[i4] ^= c.Next.F;
        }
        catch (Exception)
        {
          int i17 = 0; while (i17++ < a2.Length - 1)
          {
            m += SL.Length;
            c.Next.F++;
          }
          c.Next.A[i4] = a0.Length;
        }
        finally
        {
          n ^= n;
          a0[i12] = a3.Length;
        }
        for (int i18 = (m & 7) - 1; i18 >= 0; i18--)
        {
          a4[(i12 + n) & 15][(n) & 15] = (c.Str.Length ^ a0[i18]);
          a0[(i12 + n) & 15] = a1[i4];
        }
      }
    }
    return m;
  }
  static async Task R75(int r) { seed = (uint)(75 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x * 3L); var a1 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M75(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("75 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M75(long[] a0, byte[] a1, C c, int n, int m)
  {
    for (int i1 = 0, u1 = (m & 7); i1 < u1; i1++)
    {
      for (int i2 = 1; i2 < a0.Length; i2 += 1)
      {
        try
        {
          try
          {
            m += a1[(n) & 15];
            m += 31;
            {
              ref int r3 = ref c.A[i2];
              r3 += c.Str.Length; m += (int)r3;
            }
          }
          finally
          {
            long[] v4 = a0;
          }
          {
            ref byte r5 = ref a1[(m & 7)];
            a1 = a1;
            r5 += unchecked((byte)(RO.Length)); m += (int)r5;
          }
        }
        finally
        {
          for (int i6 = 1; i6 < Math.Min(n, 15); i6 += 3)
          {
            int v7 = (int)a0[i1];
            v7 ^= H1(a1.Length);
            n += c.Next.A[i1];
          }
          int v8 = (int)a0[(i1 * 2) & 15];
        }
        for (int i9 = 0, u9 = a1.Length; i9 < u9; i9++)
        {
          m += 255;
          m += a1[i2 - 1];
          int v10 = i1;
          a0 = new long[m & 7];
        }
      }
    }
    for (int i11 = 1; i11 < c.By.Length; i11 += 1)
    {
      n = c.Str.Length;
      m = m;
      S v12 = c.B[i11]; v12.A += a1[a1.Length - 1 - (n & 7)]; c.B[i11] = v12; m ^= v12.A;
      long v13 = a0[1];
    }
    return m;
  }
  static async Task R76(int r) { seed = (uint)(76 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a1 = Mk(r, x => x); var a2 = Mk(r, x => x); var a3 = Mk(r, x => (ushort)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M76(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("76 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M76(string a0, int[] a1, int[] a2, ushort[] a3, C c, int n, int m)
  {
    for (int i1 = (n & 15) - 1; i1 >= 0; i1--)
    {
      if (a0[i1] >= H1(m)) return m + n;
    }
    for (int i2 = 0; i2 < c.D.Length; i2 += 2)
    {
      SL[i2] ^= (c.B[i2].B ^ SL[(i2 & 7)]);
      foreach (var e3 in a3)
      {
        int v4 = e3;
        for (int i5 = a0.Length - 1; i5 >= 0; i5--)
        {
          S v6 = c.B[c.B.Length - 1 - i5]; v6.A += a2[i2]; c.B[i5] = v6; m ^= v6.A;
          string v7 = a0;
          a1[i2] = v4;
          a2[i5] -= SA[(v4) & 15];
        }
        if (255 != ((i2 <= m) ? (int)a3[i2] : (v4 >> 10))) continue;
      }
    }
    for (int i8 = 0; i8 < a1.Length; i8 += 1)
    {
      {
        ref int r9 = ref a2[i8];
        r9 += (int)unchecked((short)(n)); m += (int)r9;
      }
      n += (int)unchecked((ushort)(a0.Length));
      int[] v10 = a1;
      ushort[] v11 = a3;
    }
    a3 = a3;
    m -= 0;
    m -= (c.A.Length << 1);
    if (a0[(n) & 15] >= H1(m))
    {
      for (int i12 = c.A.Length - 1; i12 >= 0; i12--)
      {
        for (int i13 = 1; i13 < Math.Min(a1.Length, n); i13 += 1)
        {
          for (int i14 = 2; i14 < a2.Length; i14 += 1)
          {
            m += 1;
            SL[(n) & 15] -= SL[(i12 - 1) & 15];
            m += RO.Length;
            long v15 = SL[(i14 - 1) & 15];
          }
        }
      }
    }
    SL[(m) & 15] -= SL[(m) & 15];
    return m;
  }
  static async Task R77(int r) { seed = (uint)(77 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a1 = Mk(r, x => (uint)x * 4000); var a2 = Mk(r, x => (byte)x); var a3 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a4 = Mk(r, x => x / 4.0); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M77(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("77 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M77(S[] a0, uint[] a1, byte[] a2, string a3, double[] a4, C c, int n, int m)
  {
    for (int i1 = 0; i1 < Math.Min(n, 15); i1 += 3)
    {
      a4[i1] = n;
      c.A[(n & 7)] = i1;
    }
    foreach (var e2 in a4)
    {
      c = c.Next;
    }
    int v3 = c.By.Length;
    RO[(m) & 15] -= a1.Length;
    S v4 = c.B[c.B.Length - 1 - (v3 & 7)]; v4.A += (int)a1[(m) & 15]; c.B[(m) & 15] = v4; m ^= v4.A;
    a3 = a3;
    if (a2.Length < RO[(v3) & 15]) return m + H1(c.Str.Length);
    int v5 = v3;
    int v6 = 7;
    for (int i7 = 0, u7 = a1.Length; i7 < u7; i7++)
    {
      a0[i7].A = (v3 | a3[(v5) & 15]);
      {
        ref byte r8 = ref a2[i7];
        r8 += unchecked((byte)(((v5 == v3) ? (int)(v3 & v6) : (m % (i7 | 1))))); m += (int)r8;
      }
    }
    a2 = a2;
    int v9 = c.Next.F;
    uint[] v10 = a1;
    n = m;
    for (int i11 = 0; i11 < (m & 7); i11 += 1)
    {
      for (int i12 = 0; i12 < Math.Min(SL.Length, n); i12 += 3)
      {
        uint[] v13 = a1;
        c.A[i11] ^= a0[(i11 + 1) & 15].A;
        m ^= 2;
        for (int i14 = Math.Min(n, 15) - 1; i14 >= 0; i14--)
        {
          v6 = (int)unchecked((ushort)((i11 << 14)));
          c.D[(i14 + m) & 15] = c.B[3].A;
          a2[a2.Length - 1 - i12] = unchecked((byte)((H2(i11) + i11)));
          v13[(i12 - 1) & 15] -= unchecked((uint)(c.By[(v6) & 15]));
        }
      }
    }
    return m;
  }
  static async Task R78(int r) { seed = (uint)(78 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x * 3L); var a1 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a2 = Mk(r, x => x); var a3 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a4 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M78(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("78 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M78(long[] a0, string[] a1, Span<int> a2, object[] a3, ReadOnlySpan<byte> a4, C c, int n, int m)
  {
    foreach (var e1 in a1)
    {
      if (a0.Length >= a4[(n) & 15]) continue;
    }
    for (int i2 = 0; i2 < a1.Length - 1; i2 += 1)
    {
      {
        ref long r3 = ref a0[(i2 + 1) & 15];
        r3 += ((int)unchecked((sbyte)(m)) * a1.Length); m += (int)r3;
      }
      for (int i4 = 0, u4 = (n & 15); i4 < u4; i4++)
      {
        if (c.Str.Length > c.Str[(i2 + 1) & 15])
        {
          m += c.By[i4];
        }
        else
        {
          try
          {
            long v5 = a0[i4];
            if (31 == a4[a4.Length - 1 - (m & 7)]) return m + c.By.Length;
          }
          finally
          {
            if (c.Next.A[(i4 & 7)] >= (a4[(int)((uint)i2 / 2) & 15] ^ (int)a0[i4])) a0 = a0;
            a1[a1.Length - 1 - i2] = c.Str;
          }
          m = ((a0.Length - a2[i2]) * a3.Length);
        }
        int i6 = -1; while (++i6 < a3.Length + 1)
        {
          n = (100 / ((int)unchecked((ushort)(m)) | 1));
        }
      }
      for (int i7 = a3.Length - 1; i7 >= 0; i7--)
      {
        m += (a2[(n) & 15] + (int)unchecked((sbyte)((n + i2))));
      }
    }
    int i8 = 0; while (i8++ < (m & 7) - 1)
    {
      {
        ref int r9 = ref c.Next.A[(i8 - 1) & 15];
        r9 += c.Next.F; m += (int)r9;
      }
    }
    a0[(m - 1) & 15] = a0[(n + m) & 15];
    {
      ref long r10 = ref a0[a0.Length - 1 - (m & 7)];
      a0 = a0;
      r10 += n; m += (int)r10;
    }
    m ^= c.Next.F;
    int v11 = a2[(n) & 15];
    return m;
  }
  static async Task R79(int r) { seed = (uint)(79 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x * 3L); var a1 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a2 = Mk(r, x => x); var a3 = Mk(r, x => (uint)x * 4000); var a4 = Mk(r, x => (ushort)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M79(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("79 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M79(long[] a0, C[] a1, Span<int> a2, uint[] a3, ushort[] a4, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < Math.Min(n, 15) - 1)
    {
      a4[(i1 - 1) & 15] = unchecked((ushort)(a2.Length));
      a0[i1] = a0[(m) & 15];
      S v2 = c.B[i1]; v2.A += SI; c.B[i1] = v2; m ^= v2.A;
      if ((a4.Length << 11) != i1)
      {
        a1[(i1 & 7)].F = m;
        try
        {
          a0 = a0;
          a4 = a4;
        }
        catch (Exception)
        {
          for (int i3 = 2; i3 < Math.Min(a1.Length, n); i3 += 1)
          {
            m += m;
            a1[(m) & 15].F = c.F;
          }
          SA[0] = m;
        }
      }
    }
    a2 = a2;
    foreach (var e4 in a0)
    {
      a3[(n) & 15] = unchecked((uint)(c.B.Length));
    }
    a0 = a0;
    long v5 = a3[(n) & 15];
    a3[a3.Length - 1 - (m & 7)] = unchecked((uint)((m << 31)));
    m += a4[(int)((uint)m / 2) & 15];
    for (int i6 = 0, u6 = Math.Min(SA.Length, n); i6 < u6; i6++)
    {
      if (a4[i6] >= a4[(i6 + 1) & 15])
      {
        m += c.Next.A[i6];
      }
      for (int i7 = 0; i7 < Math.Min(n, 14); i7 += 1)
      {
        n += a1[^1].F;
      }
      int v8 = a2[i6];
      c.Next.F++;
    }
    try
    {
      n += a1[(m) & 15].F;
      try
      {
        Mix(c);
      }
      catch (NullReferenceException)
      {
        a0[(n) & 15] = a3[(n) & 15];
        for (int i9 = 2; i9 < a3.Length - 1; i9 += 3)
        {
          for (int i10 = 0, u10 = (m & 7); i10 < u10; i10++)
          {
            m += a1[a1.Length - 1 - i10].F;
            if ((c.F + (i10 / (m | 1))) != a1[(m & 7)].F) break;
            c.Next.A[(i9 & 7)] += i9;
          }
          SA[i9] = ((m % (i9 | 1)) - H1(m));
          foreach (var e11 in a3)
          {
            C[] v12 = a1;
            if (v12 == null) a4 = a4;
            m += H1(H1(3));
          }
        }
      }
      finally
      {
        a4[(m) & 15] += unchecked((ushort)((int)unchecked((byte)(a4[(m) & 15]))));
        int v13 = H1(((int)v5 - H2(n)));
      }
      c.A = SA;
    }
    catch (NullReferenceException)
    {
      a4[^1] = unchecked((ushort)(a2[(m) & 15]));
    }
    return m;
  }
  static async Task R80(int r) { seed = (uint)(80 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a1 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a2 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M80(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("80 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M80(string a0, C[] a1, string[] a2, int[] a3, C c, int n, int m)
  {
    foreach (var e1 in a2)
    {
      a3[(m) & 15] = (int)c.B[(m) & 15].B;
    }
    m -= ((int)unchecked((sbyte)((n >> 13))) % (a3[(m) & 15] | 1));
    for (int i2 = 0; i2 < (m & 7); i2 += 1)
    {
      a1[i2].F = a0[i2];
      int i3 = -1; while (++i3 < a2.Length + 1)
      {
        a0 = c.Str;
      }
    }
    C[] v4 = a1;
    for (int i5 = 0, u5 = c.Str.Length; i5 < u5; i5++)
    {
      v4[i5].F = H1((int)c.B[i5].B);
    }
    c = c.Next;
    a3[3] = ((int)c.B[(n) & 15].B | (int)unchecked((ushort)(m)));
    for (int i6 = 1; i6 < (n & 15); i6 += 1)
    {
      a3[i6] ^= ((m >= n) ? (int)a3[(m + 1) & 15] : (n / (n | 1)));
      if ((uint)i6 < (uint)a0.Length)
      {
        if (255 < (i6 + ((i6 < i6) ? (int)i6 : m)))
        {
          n += i6;
        }
        a3[^2] = v4[(m & 7)].F;
      }
    }
    SA[(n) & 15] = (m * ((m >= m) ? (int)m : n));
    if (v4.Length >= (a1[(m) & 15].F | c.B[(n) & 15].A))
    {
      c.B[(n) & 15].A += a3[(int)((uint)m / 2) & 15];
      S v7 = c.B[(n) & 15]; v7.A += c.By[(m & 7)]; c.B[(int)((uint)m / 2) & 15] = v7; m ^= v7.A;
    }
    long v8 = SL[(n) & 15];
    if (v4.Length != m) return m + 1;
    try
    {
      m += c.A[(n + 1) & 15];
    }
    catch (Exception)
    {
      a0 = a0;
    }
    finally
    {
      S v9 = c.B[(m) & 15]; v9.A += a0[(n) & 15]; c.B[(n) & 15] = v9; m ^= v9.A;
    }
    a0 = a0;
    for (int i10 = 1; i10 < a0.Length; i10 += 1)
    {
      if (v4.Length != (int)v8) continue;
      v4[i10].F = a0[i10];
    }
    return m;
  }
  static async Task R81(int r) { seed = (uint)(81 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => Mk(r, y => y + x)); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a2 = Mk(r, x => x / 4.0); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M81(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("81 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M81(int[][] a0, string a1, double[] a2, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a1.Length - 1; i1 += 1)
    {
      for (int i2 = 1; i2 < (m & 7); i2 += 3)
      {
        foreach (var e3 in a0)
        {
          if (-1 != c.F) a0 = a0;
          m ^= (int)(c.B[(n + 1) & 15].B * c.B[i2].B);
        }
        int[][] v4 = a0;
      }
      int v5 = c.Str[(i1 + 1) & 15];
      foreach (var e6 in a0)
      {
        for (int i7 = 0; i7 < (n & 15); i7 += 2)
        {
          c.D[i1] += 2;
          {
            ref double r8 = ref a2[i1];
            r8 += a1[i1]; m += (int)r8;
          }
        }
      }
      c.A[i1] = (-1 % (a2.Length | 1));
    }
    for (int i9 = 1; i9 < c.A.Length; i9 += 1)
    {
      Mix(c);
      if (a0[(i9 * 2) & 15][i9] >= n) a2 = a2;
      if ((uint)i9 < (uint)a2.Length)
      {
        for (int i10 = 2; i10 < a0.Length; i10 += 1)
        {
          {
            ref int r11 = ref SA[i10];
            r11 += (int)(c.B[(n * 2) & 15].B * (long)i9); m += (int)r11;
          }
        }
      }
    }
    int i12 = 0; while (i12++ < a0.Length - 1)
    {
      a0[(i12 + i12) & 15][(i12 + i12) & 15] += a1[a1.Length - 1 - (m & 7)];
    }
    n += a1[m - 1];
    m -= c.Next.A[(m) & 15];
    int v13 = ((((n == m) ? (int)m : m) != SA[(m) & 15]) ? (int)SI : n);
    for (int i14 = a2.Length - 1; i14 >= 0; i14--)
    {
      for (int i15 = (m & 7) - 1; i15 >= 0; i15--)
      {
        int v16 = n;
      }
      for (int i17 = Math.Min(n, 14) - 1; i17 >= 0; i17--)
      {
        for (int i18 = 0, u18 = (n & 15); i18 < u18; i18++)
        {
          if (a1[i14] >= a0[a0.Length - 1 - i17][(m * 2) & 15]) break;
          m += a1[i18];
        }
        if (a0[i17].Length < a1[i14])
        {
          if ((SA[(i14 - 1) & 15] << 7) < RO[RO.Length - 1 - i17]) continue;
          SA[SA.Length - 1 - i17] = H1((v13 % (n | 1)));
        }
        else
        {
          a2[i14] = a1.Length;
          a2 = a2;
        }
        for (int i19 = 2; i19 < (n & 15); i19 += 1)
        {
          string v20 = a1;
          c.D[v13 - 1] += (H2(i14) + 0);
          int[] v21 = SA;
        }
        int[][] v22 = a0;
      }
      a1 = a1;
      for (int i23 = 1; i23 < Math.Min(a0.Length, n); i23 += 1)
      {
        double[] v24 = a2;
        int v25 = (255 ^ 100);
        a2[(m * 2) & 15] = a1[(i23 + 1) & 15];
        v25 += a0.Length;
      }
    }
    return m;
  }
  static async Task R82(int r) { seed = (uint)(82 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => x * 3L); var a2 = Mk(r, x => x / 4.0); var a3 = Mk(r, x => Mk(r, y => y + x)); var a4 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M82(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("82 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M82(byte[] a0, long[] a1, double[] a2, int[][] a3, ReadOnlySpan<byte> a4, C c, int n, int m)
  {
    foreach (var e1 in a1)
    {
      a2[a2.Length - 1 - (n & 7)] += RO[(n) & 15];
      for (int i2 = 0; i2 < Math.Min(n, 14); i2 += 1)
      {
        int i3 = 0; while (i3++ < (m & 7))
        {
          m += a4[(int)((uint)i2 / 2) & 15];
          int v4 = a3[i2][i2];
        }
        long v5 = (long)a3[i2][(i2 & 0x7fffffff) % (n | 1)];
        n += c.D.Length;
      }
      c.D[(n) & 15] = a0[^2];
    }
    for (int i6 = 0; i6 < a3.Length; i6 += 1)
    {
      a4 = a4;
    }
    return m;
  }
  static async Task R83(int r) { seed = (uint)(83 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => Mk(r, y => y + x)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M83(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("83 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M83(int[] a0, int[][] a1, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a1.Length - 1; i1 += 3)
    {
      for (int i2 = a0.Length - 1; i2 >= 0; i2--)
      {
        int[][] v3 = a1;
        {
          ref int r4 = ref a0[(m) & 15];
          a0 = a0;
          r4 += (v3.Length << 24); m += (int)r4;
        }
        n = 31;
      }
      int v5 = a1[(i1 + i1) & 15][i1];
      SA[(i1 + 1) & 15] += a0[i1];
      if (a1[i1].Length != (c.Str.Length + (i1 ^ v5))) continue;
    }
    for (int i6 = (n & 15) - 1; i6 >= 0; i6--)
    {
      m ^= c.Next.F;
      if (a0[1] >= a1[i6][(n) & 15]) a1 = a1;
      a0[(m * 2) & 15] = (SA[SA.Length - 1 - i6] + (i6 * n));
    }
    a0[(n) & 15] ^= m;
    for (int i7 = -1; i7 < Math.Min(a0.Length, n); i7 += 1)
    {
      try
      {
        if ((((uint)i7 < (uint)c.A.Length) ? (int)2 : (m + i7)) >= RO[3])
        {
          S[] v8 = c.B;
          {
            ref int r9 = ref a0[(i7 + i7) & 15];
            r9 += 100; m += (int)r9;
          }
        }
        c.Next.A[(i7 + n) & 15] = c.A[i7];
      }
      catch (IndexOutOfRangeException)
      {
        int v10 = a0.Length;
      }
      {
        ref int r11 = ref a0[(n) & 15];
        a0 = a0;
        r11 += a1.Length; m += (int)r11;
      }
      a0[(i7 - 1) & 15] = c.Str[(n) & 15];
    }
    m ^= a0[(n) & 15];
    return m;
  }
  static async Task R84(int r) { seed = (uint)(84 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (sbyte)x); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a2 = Mk(r, x => (byte)x); var a3 = Mk(r, x => (short)x); var a4 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M84(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("84 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M84(sbyte[] a0, string a1, ReadOnlySpan<byte> a2, short[] a3, C[] a4, C c, int n, int m)
  {
    foreach (var e1 in SA)
    {
      int v2 = e1;
      for (int i3 = 0; i3 < a4.Length; i3 += 1)
      {
        for (int i4 = 0, u4 = (n & 15); i4 < u4; i4++)
        {
          m += c.Next.A[i3];
          m = a4.Length;
          long v5 = SL[i4];
          m += (c.A[(i4 + i3) & 15] | ((i3 << 26) - a1.Length));
        }
        for (int i6 = 0; i6 < SA.Length - 1; i6 += 1)
        {
          a3[i6] = unchecked((short)(a3[(i6 & 7)]));
          m += a1[i6];
          try
          {
            m += (int)SL[(i6 + 1) & 15];
          }
          catch (Exception)
          {
            c.D[i3] = a0.Length;
          }
        }
        m ^= a3.Length;
      }
      if (m <= a1[(v2 & 7)]) a3 = a3;
      v2 += a2.Length;
    }
    for (int i7 = 0, u7 = a3.Length; i7 < u7; i7++)
    {
      a3[i7] += unchecked((short)(m));
    }
    try
    {
      n += c.By[(m) & 15];
      for (int i8 = 0; i8 < SL.Length - 1; i8 += 3)
      {
        C[] v9 = a4;
        SI = (int)SL[(i8 & 0x7fffffff) % (SL.Length | 1)];
        {
          ref int r10 = ref c.Next.A[(n) & 15];
          r10 += (c.A.Length - (m >> 6)); m += (int)r10;
        }
      }
      m ^= H1(c.Str.Length);
    }
    catch (DivideByZeroException)
    {
      m ^= a3[(n) & 15];
      S v11 = c.B[(m) & 15]; v11.A += a1.Length; c.B[^1] = v11; m ^= v11.A;
    }
    return m;
  }
  static async Task R85(int r) { seed = (uint)(85 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => Mk(r, y => y + x)); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (byte)x); var a3 = Mk(r, x => x * 3L); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M85(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("85 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M85(int[][] a0, ReadOnlySpan<byte> a1, byte[] a2, long[] a3, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a3.Length; i1 += 3)
    {
      n -= a0[(m + i1) & 15].Length;
      try
      {
        a2[(i1 + 1) & 15] = unchecked((byte)((a1[i1] << 0)));
        ReadOnlySpan<byte> v2 = a1.Slice(0);
      }
      finally
      {
        int[][] v3 = a0;
      }
    }
    for (int i4 = 0; i4 < a1.Length - 1; i4 += 1)
    {
      foreach (var e5 in SA)
      {
        int v6 = e5;
        a3[(n) & 15] = SL[(v6) & 15];
        n -= 2;
        if (c.Next.A[i4 - 1] <= a1[i4])
        {
          S v7 = c.B[i4]; v7.A += c.Next.A.Length; c.B[i4] = v7; m ^= v7.A;
          byte[] v8 = a2;
        }
      }
      for (int i9 = 1; i9 < (n & 15); i9 += 1)
      {
        n ^= a2[(i4 + i4) & 15];
        byte[] v10 = a2;
        for (int i11 = 0; i11 < Math.Min(n, 14); i11 += 1)
        {
          a2[i4] += unchecked((byte)(a0[^2][(m) & 15]));
          a0 = a0;
          int[][] v12 = a0;
          n -= a0.Length;
        }
      }
    }
    return m;
  }
  static async Task R86(int r) { seed = (uint)(86 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (uint)x * 4000); var a2 = Mk(r, x => x); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M86(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("86 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M86(byte[] a0, uint[] a1, int[] a2, int[] a3, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < (m & 7) - 1)
    {
      a1 = a1;
      m -= SI;
      for (int i2 = 0; i2 < (m & 7); i2 += 1)
      {
        S v3 = c.B[c.B.Length - 1 - (n & 7)]; v3.A += 31; c.B[(i2 - 1) & 15] = v3; m ^= v3.A;
        if ((a2[i1] + H1(n)) <= a3[i1])
        {
          a0[i1] = unchecked((byte)((int)unchecked((sbyte)(RO[(i1 & 0x7fffffff) % (RO.Length | 1)]))));
          int v4 = (i2 * a3.Length);
        }
        m -= a2[i1];
      }
      a0[i1] += unchecked((byte)(i1));
    }
    for (int i5 = 0; i5 < a2.Length; i5 += 1)
    {
      byte[] v6 = a0;
      int v7 = SA[i5];
      a3[(v7) & 15] -= (((m == v7) ? (int)n : v7) - v6[(m) & 15]);
      a2[i5] ^= (int)a1[3];
    }
    a2 = new int[m & 7];
    for (int i8 = 0; i8 < Math.Min(n, 15); i8 += 1)
    {
      {
        ref int r9 = ref a3[i8];
        r9 += i8; m += (int)r9;
      }
      a3[i8] = c.A[i8];
      for (int i10 = 0; i10 < (n & 15); i10 += 1)
      {
        n = 0;
      }
    }
    n += (H1((m & m)) - a1.Length);
    a2[(m) & 15] = H2(255);
    for (int i11 = 0, u11 = a2.Length - 1; i11 < u11; i11++)
    {
      for (int i12 = 0, u12 = RO.Length; i12 < u12; i12++)
      {
        S v13 = c.B[(n) & 15]; v13.A += i11; c.B[(m) & 15] = v13; m ^= v13.A;
        a0 = a0;
        if (((int)a1[i11] / (a3[(i12 & 7)] | 1)) <= (int)(c.B[(int)((uint)i11 / 2) & 15].B - (long)i12)) a2 = null;
        a3[i11] = a0[i11];
      }
    }
    return m;
  }
  static async Task R87(int r) { seed = (uint)(87 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a1 = Mk(r, x => (uint)x * 4000); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M87(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("87 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M87(S[] a0, uint[] a1, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < a1.Length - 1 - 1)
    {
      a0[i1].C += unchecked((byte)((m * RO.Length)));
      a1[i1] ^= unchecked((uint)(n));
      a0[(n) & 15].A -= (int)SL[i1];
    }
    try
    {
      if (7 <= RO.Length) return m + 1;
      foreach (var e2 in c.A)
      {
        int v3 = e2;
        v3 += n;
      }
      if (c.D[(m & 0x7fffffff) % (c.D.Length | 1)] >= 1.5)
      {
        c = c.Next;
      }
    }
    catch (IndexOutOfRangeException)
    {
      m += c.Str[2];
    }
    {
      ref long r4 = ref SL[(n + n) & 15];
      r4 += n; m += (int)r4;
    }
    n += (H1(a1.Length) + a0[a0.Length - 1 - (n & 7)].C);
    a0[(m) & 15].A = a1.Length;
    foreach (var e5 in a1)
    {
      c.F = a0[(n) & 15].C;
      int i6 = -1; while (++i6 < (m & 7))
      {
        for (int i7 = 2; i7 < (n & 15); i7 += 1)
        {
          m += 255;
          a0 = new S[n & 15];
          int[] v8 = c.Next.A;
        }
        c.B[i6].A = (a0[i6].A * SI);
        S[] v9 = a0;
        c.A[(int)((uint)m / 2) & 15] = c.Next.A.Length;
      }
    }
    long[] v10 = SL;
    int v11 = (a0[(m * 2) & 15].A * a0[^1].A);
    Mix(c);
    for (int i12 = 0, u12 = Math.Min(n, 15); i12 < u12; i12++)
    {
      n += (int)unchecked((ushort)(m));
      if (((v11 <= m) ? (int)(int)unchecked((short)(m)) : n) < (int)SL[(i12 + 1) & 15]) continue;
    }
    return m;
  }
  static async Task R88(int r) { seed = (uint)(88 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x / 4.0); var a1 = Mk(r, x => (sbyte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M88(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("88 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M88(double[] a0, sbyte[] a1, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < Math.Min(n, 15) - 1)
    {
      if (a1[i1] > SA[(n) & 15]) a1 = a1;
      a0[(n & 0x7fffffff) % (a0.Length | 1)] += i1;
    }
    for (int i2 = 1; i2 < Math.Min(n, 14); i2 += 1)
    {
      a0[i2] = a1.Length;
    }
    if (SA[SA.Length - 1 - (n & 7)] < c.D.Length) return m + ((m - m) ^ n);
    c.Next.A[3] = H1(m);
    a1[(m) & 15] = unchecked((sbyte)(H2(m)));
    for (int i3 = (m & 7) - 1; i3 >= 0; i3--)
    {
      m ^= 3;
      for (int i4 = 0, u4 = a1.Length + 1; i4 < u4; i4++)
      {
        n += c.B[i4].A;
        for (int i5 = 2; i5 < RO.Length; i5 += 1)
        {
          {
            ref double r6 = ref a0[a0.Length - 1 - i5];
            r6 += (m * a1[i3]); m += (int)r6;
          }
        }
        SA[i4] = c.A[i4];
        int v7 = 3;
      }
      a0 = a0;
      for (int i8 = a1.Length - 1 - 1; i8 >= 0; i8--)
      {
        try
        {
          int i9 = -1; while (++i9 < Math.Min(n, 14))
          {
            m += ((a1[i3] < a1[i8]) ? (int)a1[a1.Length - 1 - i9] : ((i3 >= i8) ? (int)a0.Length : a1[(m) & 15]));
            m += ((int)SL[i8] << 29);
            m ^= a1[i9];
            m += a1[i3];
          }
          for (int i10 = 0; i10 < Math.Min(n, 15); i10 += 1)
          {
            m += a0.Length;
          }
          foreach (var e11 in a0)
          {
            a0[i3] = a1[i8];
            if (m >= ((n < m) ? (int)a1.Length : i8)) a1 = a1;
            m += a1[i3];
          }
        }
        catch (Exception)
        {
          for (int i12 = 1; i12 < (m & 7); i12 += 1)
          {
            m += a1.Length;
            m += (int)SL[i12];
            if ((a0.Length >= a1[(i8 & 0x7fffffff) % (a1.Length | 1)] || (i12 == m && i3 == m))) break;
          }
          S v13 = c.B[i3]; v13.A += (int)SL[i3]; c.B[i8] = v13; m ^= v13.A;
        }
        finally
        {
          a0 = a0;
          double[] v14 = a0;
        }
        a0[(i8 + n) & 15] = c.F;
        for (int i15 = 1; i15 < Math.Min(n, 14); i15 += 1)
        {
          S v16 = c.B[i8]; v16.A += i15; c.B[i15] = v16; m ^= v16.A;
          S v17 = c.B[(n) & 15]; v17.A += (255 / (c.F | 1)); c.B[(int)((uint)i15 / 2) & 15] = v17; m ^= v17.A;
          m = i3;
        }
      }
    }
    return m;
  }
  static async Task R89(int r) { seed = (uint)(89 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => Mk(r, y => y + x)); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M89(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("89 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M89(int[][] a0, short[] a1, S[] a2, C c, int n, int m)
  {
    foreach (var e1 in a2)
    {
      long v2 = a2[(n) & 15].B;
    }
    {
      ref int r3 = ref RO[m];
      r3 += c.B[(n + m) & 15].A; m += (int)r3;
    }
    n += m;
    if ((SI % (((n < n) ? (int)m : n) | 1)) == (RO.Length - c.Next.F)) return m + c.F;
    int i4 = -1; while (++i4 < a0.Length + 1)
    {
      try
      {
        try
        {
          if (a2[i4].A >= (int)a2[i4].B)
          {
            if (a1 == null) break;
            if (a1.Length < a2[i4].A) a0 = null;
          }
        }
        catch (NullReferenceException)
        {
          for (int i5 = 0, u5 = Math.Min(n, 15); i5 < u5; i5++)
          {
            m += c.Next.F;
          }
          n += (a0[i4].Length % (0 | 1));
        }
      }
      catch (IndexOutOfRangeException)
      {
        for (int i6 = (m & 7) - 1; i6 >= 0; i6--)
        {
          n ^= a1[i6];
          n += i6;
        }
      }
      finally
      {
        short[] v7 = a1;
      }
      RO[i4] = m;
      a0[i4][(m) & 15] = c.Str[c.Str.Length - 1 - i4];
    }
    a2[(n & 7)].C = unchecked((byte)(c.F));
    n += m;
    {
      ref S r8 = ref a2[(m) & 15];
      r8.A += (int)(long)n; m += (int)r8.A;
    }
    c.A = SA;
    int[] v9 = RO;
    return m;
  }
  static async Task R90(int r) { seed = (uint)(90 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => x * 3L); var a3 = Mk(r, x => x); var a4 = Mk(r, x => (ushort)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M90(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("90 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M90(string a0, byte[] a1, long[] a2, Span<int> a3, ushort[] a4, C c, int n, int m)
  {
    for (int i1 = 1; i1 < a2.Length; i1 += 1)
    {
      c = c.Next;
      if ((int)a2[i1] > c.F) a1 = null;
      string v2 = a0;
      n = SA[i1];
    }
    int i3 = 0; while (i3++ < (n & 15) - 1)
    {
      if (c.D[i3] >= 1.5) return m + i3;
      a1 = new byte[m & 7];
    }
    a3 = a3;
    a4[(m) & 15] = unchecked((ushort)(a1[(m) & 15]));
    a4[(m) & 15] = unchecked((ushort)(H1(((n <= n) ? (int)n : m))));
    a1[a1.Length - 1 - (m & 7)] = unchecked((byte)(((n >= m) ? (int)((n < n) ? (int)m : n) : a4[n])));
    a3[(m) & 15] ^= c.By[^2];
    if (m > a3[(n * 2) & 15]) a2 = a2;
    try
    {
      m -= (a0[(n) & 15] + a4.Length);
    }
    catch (IndexOutOfRangeException)
    {
      n -= m;
    }
    finally
    {
      S v4 = c.B[(m) & 15]; v4.A += RO[(n) & 15]; c.B[(m) & 15] = v4; m ^= v4.A;
      for (int i5 = 1; i5 < Math.Min(a0.Length, n); i5 += 1)
      {
        {
          ref long r6 = ref a2[(n) & 15];
          r6 += c.A.Length; m += (int)r6;
        }
      }
    }
    return m;
  }
  static async Task R91(int r) { seed = (uint)(91 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (short)x); var a2 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a3 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a4 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M91(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("91 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M91(byte[] a0, short[] a1, string a2, C[] a3, S[] a4, C c, int n, int m)
  {
    for (int i1 = 1; i1 < Math.Min(n, 15); i1 += 3)
    {
      c.A[(i1 & 0x7fffffff) % (c.A.Length | 1)] = n;
      SA[(n - 1) & 15] = a3[i1].F;
      c.Next.F++;
      if (a3[^2].F < ((int)unchecked((ushort)(m)) % (2 | 1)))
      {
        c.A = SA;
        for (int i2 = 0, u2 = a4.Length - 1; i2 < u2; i2++)
        {
          n ^= a3[i2].F;
        }
      }
      else
      {
        a3[(i1 - 1) & 15].F -= (int)a4[a4.Length - 1 - i1].B;
      }
    }
    int i3 = 0; while (i3++ < (m & 7))
    {
      for (int i4 = 0; i4 < (m & 7); i4 += 1)
      {
        n -= a4[i4].C;
        c.Next.F++;
      }
      a1 = a1;
    }
    return m;
  }
  static async Task R92(int r) { seed = (uint)(92 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => Mk(r, y => y + x)); var a3 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M92(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("92 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M92(ReadOnlySpan<byte> a0, short[] a1, int[][] a2, string a3, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a0.Length; i1 += 3)
    {
      if ((SA[i1] + m) <= m) a2 = null;
      for (int i2 = 0; i2 < (n & 15); i2 += 1)
      {
        int i3 = -1; while (++i3 < Math.Min(n, 15))
        {
          a1[(i2 + 1) & 15] = unchecked((short)(0));
          a2 = a2;
        }
        if ((int)unchecked((short)(m)) != a1[(i1 & 7)])
        {
          m ^= i1;
        }
        else
        {
          a2[^2][i1] = c.F;
        }
      }
      int v4 = a1[i1];
      a2[i1][(i1 * 2) & 15] = H2(0);
    }
    foreach (var e5 in a1)
    {
      int v6 = e5;
      v6 -= m;
    }
    return m;
  }
  static async Task R93(int r) { seed = (uint)(93 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => x); var a2 = Mk(r, x => Mk(r, y => y + x)); var a3 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M93(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("93 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M93(short[] a0, int[] a1, int[][] a2, byte[] a3, C c, int n, int m)
  {
    foreach (var e1 in a1)
    {
      int v2 = e1;
      if ((((uint)m < (uint)SA.Length) ? (int)(m / (m | 1)) : a2[a2.Length - 1 - (m & 7)][(n) & 15]) > a3[(n & 7)]) a3 = a3;
    }
    m ^= SA[(n) & 15];
    if (c.Next.F == a3[(n - 1) & 15])
    {
      m += (int)c.B[0].B;
      int v3 = (a2.Length + n);
    }
    n -= a1[(n) & 15];
    string v4 = c.Str;
    a1[(m) & 15] -= 31;
    a1[(m) & 15] = a2[(m) & 15].Length;
    n ^= -1;
    for (int i5 = 0; i5 < (n & 15); i5 += 1)
    {
      c.D[(n) & 15] = a1[i5];
      m = a2[^1].Length;
    }
    n += n;
    n ^= (int)c.B[(n) & 15].B;
    try
    {
      c.A[2] ^= a0[(n) & 15];
      v4 = v4;
    }
    catch (DivideByZeroException)
    {
      if (H2(n) == c.B[(n) & 15].C) return m + a2[(m) & 15].Length;
      n ^= a0[(n) & 15];
    }
    finally
    {
      short[] v6 = a0;
      {
        ref byte r7 = ref a3[(m - 1) & 15];
        r7 += unchecked((byte)(v4[(n) & 15])); m += (int)r7;
      }
    }
    return m;
  }
  static async Task R94(int r) { seed = (uint)(94 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x * 3L); var a1 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M94(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("94 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M94(long[] a0, int[] a1, C c, int n, int m)
  {
    foreach (var e1 in a0)
    {
      {
        ref long r2 = ref a0[(m + m) & 15];
        r2 += ((m <= n) ? (int)(n % (n | 1)) : (int)unchecked((byte)(n))); m += (int)r2;
      }
      c.A = a1;
      int[] v3 = c.A;
    }
    for (int i4 = 0; i4 < c.Next.A.Length + 1; i4 += 1)
    {
      c.Next.A[i4] = ((i4 <= n) ? (int)(i4 ^ m) : (m | m));
      for (int i5 = 0, u5 = a0.Length; i5 < u5; i5++)
      {
        long v6 = a0[(m * 2) & 15];
        a0[a0.Length - 1 - (n & 7)] += v6;
        S v7 = c.B[i4]; v7.A += m; c.B[(i5 & 0x7fffffff) % (c.B.Length | 1)] = v7; m ^= v7.A;
        long[] v8 = a0;
      }
      a0[i4] = a0[(m) & 15];
    }
    m += n;
    if (a1[(m & 7)] >= a1[(n) & 15])
    {
      int i9 = 0; while (i9++ < Math.Min(n, 14) - 1)
      {
        n += n;
        int v10 = a1.Length;
        v10 ^= m;
        for (int i11 = 0; i11 < (m & 7); i11 += 1)
        {
          for (int i12 = 0, u12 = (m & 7); i12 < u12; i12++)
          {
            S v13 = c.B[(n) & 15]; v13.A += c.Next.A[(m) & 15]; c.B[i11] = v13; m ^= v13.A;
            long v14 = (a0[3] * c.B[(n) & 15].B);
            if (c.Next.F != (int)a0[i12]) break;
          }
          if (c.Next.F > a1[(v10 - 1) & 15]) continue;
        }
      }
    }
    return m;
  }
  static async Task R95(int r) { seed = (uint)(95 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a1 = Mk(r, x => Mk(r, y => y + x)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M95(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("95 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M95(C[] a0, int[][] a1, C c, int n, int m)
  {
    for (int i1 = (n & 15) - 1; i1 >= 0; i1--)
    {
      try
      {
        SA[i1] = a0[i1].F;
        foreach (var e2 in c.B)
        {
          m ^= a0[0].F;
          S v3 = c.B[(n) & 15]; v3.A += a0[i1].F; c.B[i1] = v3; m ^= v3.A;
        }
        a0 = a0;
      }
      catch (IndexOutOfRangeException)
      {
        long v4 = c.B[(n) & 15].B;
        c.B[2].B = v4;
      }
      long v5 = SL[SL.Length - 1 - i1];
      foreach (var e6 in c.B)
      {
        m = a1[(m + i1) & 15].Length;
      }
    }
    foreach (var e7 in c.B)
    {
      {
        ref int r8 = ref c.Next.A[(n) & 15];
        r8 += m; m += (int)r8;
      }
      n ^= ((c.Next.A[(n) & 15] < ((n == m) ? (int)m : n)) ? (int)m : (int)unchecked((ushort)(m)));
      if (SI < (m + (int)unchecked((sbyte)(m)))) break;
    }
    return m;
  }
  static async Task R96(int r) { seed = (uint)(96 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x / 4.0); var a1 = Mk(r, x => (short)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M96(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("96 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M96(double[] a0, short[] a1, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < a0.Length - 1)
    {
      if ((uint)i1 < (uint)c.D.Length) continue;
      for (int i2 = Math.Min(n, 14) - 1; i2 >= 0; i2--)
      {
        m -= c.By.Length;
      }
    }
    {
      ref double r3 = ref a0[(m) & 15];
      r3 += a0.Length; m += (int)r3;
    }
    n += a1.Length;
    for (int i4 = 0; i4 < Math.Min(n, 15); i4 += 1)
    {
      try
      {
        int i5 = 0; while (i5++ < Math.Min(n, 15))
        {
          {
            ref long r6 = ref SL[SL.Length - 1 - i5];
            r6 += a1[(i4 * 2) & 15]; m += (int)r6;
          }
          int i7 = 0; while (i7++ < Math.Min(a0.Length, n) - 1)
          {
            int v8 = (a1[i5] | i4);
            m += i7;
          }
          a0[a0.Length - 1 - (n & 7)] = c.By[i5];
        }
        c.A = SA;
      }
      catch (Exception)
      {
        for (int i9 = 0; i9 < a1.Length; i9 += 3)
        {
          a1[i4] = unchecked((short)((int)unchecked((byte)((int)c.B[i9].B))));
        }
      }
      finally
      {
        {
          ref int r10 = ref c.Next.A[3];
          r10 += n; m += (int)r10;
        }
      }
      foreach (var e11 in a0)
      {
        m ^= a1[(n) & 15];
      }
    }
    return m;
  }
  static async Task R97(int r) { seed = (uint)(97 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => Mk(r, y => y + x)); var a2 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a3 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M97(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("97 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M97(ReadOnlySpan<byte> a0, int[][] a1, string[] a2, C[] a3, C c, int n, int m)
  {
    for (int i1 = c.B.Length - 1 - 1; i1 >= 0; i1--)
    {
      if (a1[i1].Length < (int)unchecked((ushort)(a1.Length))) return m + a3[(n) & 15].F;
      for (int i2 = (n & 15) - 1; i2 >= 0; i2--)
      {
        for (int i3 = 0; i3 < a1.Length + 1; i3 += 2)
        {
          int[][] v4 = a1;
          if ((uint)i2 < (uint)c.B.Length)
          {
            if ((uint)i3 < (uint)RO.Length) v4 = a1;
            v4 = a1;
          }
          c.D[(m) & 15] += m;
        }
        a3[(i2 + 1) & 15].F = (0 >> 1);
        for (int i5 = a0.Length - 1 - 1; i5 >= 0; i5--)
        {
          a1[(m + 1) & 15][(n) & 15] = c.B[c.B.Length - 1 - (n & 7)].C;
          c.F = a3[i2].F;
          m += a1[(i5 + 1) & 15][(n + m) & 15];
          m += ((H1(i1) <= 7) ? (int)a3[i1].F : i2);
        }
        c.D[2] = RO[i2];
      }
      long v6 = SL[i1];
    }
    for (int i7 = 0, u7 = Math.Min(n, 15); i7 < u7; i7++)
    {
      n -= m;
      if (i7 > i7) a3 = a3;
    }
    a0 = a0;
    a3[(n & 0x7fffffff) % (a3.Length | 1)].F = m;
    n ^= n;
    a3[1].F = a0[(m + n) & 15];
    return m;
  }
  static async Task R98(int r) { seed = (uint)(98 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a2 = Mk(r, x => x / 4.0); var a3 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M98(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("98 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M98(int[] a0, S[] a1, double[] a2, string a3, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a0.Length; i1 += 2)
    {
      foreach (var e2 in a3)
      {
        int v3 = e2;
        RO[i1] = (int)unchecked((ushort)((m ^ n)));
        n += SI;
      }
      for (int i4 = 0, u4 = Math.Min(n, 14); i4 < u4; i4++)
      {
        n = i4;
        if (i1 > (int)a1[i4].B) return m + a3.Length;
      }
      m ^= a2.Length;
      c.F = (m % (100 | 1));
    }
    a2 = a2;
    a2 = a2;
    m += c.Str[(n - 1) & 15];
    long[] v5 = SL;
    c.Next.A[(m) & 15] += a0[(n) & 15];
    {
      ref byte r6 = ref c.By[(n) & 15];
      r6 += unchecked((byte)(3)); m += (int)r6;
    }
    if (((int)unchecked((short)(n)) << 4) <= c.Next.F) return m + a1[(n + n) & 15].C;
    int i7 = -1; while (++i7 < (m & 7))
    {
      for (int i8 = 1; i8 < a1.Length; i8 += 3)
      {
        S v9 = a1[i8]; v9.A += ((i8 == i8) ? (int)(i8 + n) : c.Next.F); a1[i7] = v9; m ^= v9.A;
        c.F = (int)a1[i7].B;
      }
    }
    foreach (var e10 in a3)
    {
      int v11 = e10;
      a2[(m) & 15] = c.F;
      for (int i12 = 0; i12 < v5.Length; i12 += 2)
      {
        n -= c.Str.Length;
      }
      int v13 = n;
    }
    return m;
  }
  static async Task R99(int r) { seed = (uint)(99 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x / 4.0); var a1 = Mk(r, x => x); var a2 = Mk(r, x => (sbyte)x); var a3 = Mk(r, x => x * 3L); var a4 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M99(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("99 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M99(double[] a0, int[] a1, sbyte[] a2, long[] a3, string a4, C c, int n, int m)
  {
    for (int i1 = 0, u1 = Math.Min(a3.Length, n); i1 < u1; i1++)
    {
      c.D[(i1 & 7)] += (int)a3[i1];
      for (int i2 = 0, u2 = a3.Length; i2 < u2; i2++)
      {
        m += a2[(i2 + n) & 15];
        if ((uint)i2 < (uint)a0.Length)
        {
          a3[i2] = c.B[i2].B;
        }
        else
        {
          for (int i3 = Math.Min(a2.Length, n) - 1; i3 >= 0; i3--)
          {
            a1[i1] = a2[(i1 * 2) & 15];
          }
          string v4 = a4;
        }
        n += -1;
        a1[i2] = (int)(a3[i2] - (long)i1);
      }
      a3[i1] += c.B[i1].B;
    }
    int i5 = 0; while (i5++ < c.By.Length - 1 - 1)
    {
      a0[(m) & 15] = a4.Length;
      if (RO[(n) & 15] < ((n > m) ? (int)((m == m) ? (int)i5 : n) : a4[i5])) break;
    }
    for (int i6 = 0; i6 < Math.Min(n, 15); i6 += 1)
    {
      {
        ref double r7 = ref a0[(n) & 15];
        r7 += n; m += (int)r7;
      }
    }
    return m;
  }
  static async Task R100(int r) { seed = (uint)(100 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a2 = Mk(r, x => (byte)x); var a3 = Mk(r, x => x); var a4 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M100(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("100 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M100(S[] a0, string a1, ReadOnlySpan<byte> a2, Span<int> a3, int[] a4, C c, int n, int m)
  {
    for (int i1 = 0; i1 < c.B.Length - 1; i1 += 3)
    {
      a1 = a1;
      Span<int> v2 = a3;
      m += (v2.Length % (SI | 1));
      try
      {
        {
          ref S r3 = ref c.B[i1];
          r3.B += a3[i1]; m += (int)r3.B;
        }
      }
      finally
      {
        c.B[c.B.Length - 1 - i1].C = unchecked((byte)(255));
      }
    }
    for (int i4 = a0.Length - 1; i4 >= 0; i4--)
    {
      m -= (int)SL[i4];
      S v5 = c.B[(int)((uint)i4 / 2) & 15]; v5.A += c.By.Length; c.B[(i4 + 1) & 15] = v5; m ^= v5.A;
    }
    m -= m;
    return m;
  }
  static async Task R101(int r) { seed = (uint)(101 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a1 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a2 = Mk(r, x => (byte)x); var a3 = Mk(r, x => (sbyte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M101(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("101 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M101(object[] a0, C[] a1, ReadOnlySpan<byte> a2, sbyte[] a3, C c, int n, int m)
  {
    for (int i1 = 1; i1 < c.Str.Length; i1 += 1)
    {
      int v2 = c.A[i1];
      int v3 = SI;
    }
    a3[(m) & 15] = unchecked((sbyte)(n));
    for (int i4 = 0; i4 < Math.Min(n, 15); i4 += 1)
    {
      n += c.By[i4];
      for (int i5 = 0; i5 < (n & 15); i5 += 1)
      {
        m += (int)c.B[(m) & 15].B;
        sbyte[] v6 = a3;
        SL[i5] ^= (SL[(m * 2) & 15] * ((long)n - SL[(m) & 15]));
      }
    }
    a1[(m) & 15].F += SL.Length;
    SA[(m) & 15] = c.B[1].A;
    int v7 = (c.By.Length - a3[(n) & 15]);
    c = c.Next;
    return m;
  }
  static async Task R102(int r) { seed = (uint)(102 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a2 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M102(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("102 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M102(int[] a0, string a1, C[] a2, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < SL.Length - 1 - 1)
    {
      SA[(i1 + m) & 15] = (int)unchecked((sbyte)(c.F));
      int i2 = -1; while (++i2 < a0.Length)
      {
        {
          ref int r3 = ref a0[(m) & 15];
          r3 += a0[i2]; m += (int)r3;
        }
        int[] v4 = a0;
      }
    }
    m -= (m ^ (int)unchecked((sbyte)(RO[(n + n) & 15])));
    for (int i5 = 1; i5 < Math.Min(n, 14); i5 += 1)
    {
      a2[(n + i5) & 15].F = c.Next.F;
    }
    long v6 = SL[(m) & 15];
    if (a0[(m) & 15] == c.Next.F)
    {
      S v7 = c.B[(n) & 15]; v7.A += m; c.B[c.B.Length - 1 - (m & 7)] = v7; m ^= v7.A;
      for (int i8 = 1; i8 < (m & 7); i8 += 1)
      {
        m += (((n != m) ? (int)H2(i8) : a0[i8]) + a2.Length);
        m -= (m ^ ((i8 | m) ^ (i8 % (i8 | 1))));
      }
    }
    else
    {
      a1 = a1;
      a2[(m + 1) & 15].F = (c.F | (int)c.B[m + 1].B);
    }
    c = c.Next;
    try
    {
      int v9 = (int)unchecked((sbyte)(a2[(n) & 15].F));
    }
    finally
    {
      c.B[(n) & 15].A -= 2;
    }
    a2[(m & 7)].F += n;
    m -= (int)unchecked((short)(a1[(m) & 15]));
    S v10 = c.B[(n) & 15]; v10.A += a0.Length; c.B[(n & 7)] = v10; m ^= v10.A;
    if (a2[(m) & 15].F >= a2.Length)
    {
      m = (int)unchecked((ushort)(m));
    }
    int v11 = m;
    string v12 = a1;
    n = a0.Length;
    return m;
  }
  static async Task R103(int r) { seed = (uint)(103 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M103(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("103 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M103(byte[] a0, int[] a1, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a0.Length; i1 += 1)
    {
      foreach (var e2 in SA)
      {
        int v3 = e2;
        n ^= (a0.Length / 3);
        double[] v4 = c.D;
        if (((v3 + i1) + c.Next.A[i1]) <= a0[a0.Length - 1 - i1]) return m + (int)unchecked((short)((int)SL[(v3) & 15]));
      }
      a0[i1] = unchecked((byte)(a0[(i1 + 1) & 15]));
    }
    for (int i5 = 2; i5 < (m & 7); i5 += 1)
    {
      foreach (var e6 in a0)
      {
        int v7 = e6;
        m ^= m;
        c.A[(v7) & 15] += a1[i5];
      }
      try
      {
        for (int i8 = 1; i8 < Math.Min(n, 15); i8 += 1)
        {
          if (a1[(int)((uint)i5 / 2) & 15] == i8)
          {
            if (3 <= 255) return m + 3;
          }
          m -= ((c.F + c.Next.F) & ((int)unchecked((ushort)(i5)) + m));
          c = c.Next;
          for (int i9 = 2; i9 < a1.Length; i9 += 2)
          {
            if ((uint)i9 < (uint)RO.Length) continue;
            if (c.D[(int)((uint)n / 2) & 15] >= 1.5) continue;
            {
              ref byte r10 = ref a0[(n) & 15];
              a0 = a0;
              r10 += unchecked((byte)(a1[i5])); m += (int)r10;
            }
            a1 = a1;
          }
        }
        for (int i11 = 0; i11 < Math.Min(c.B.Length, n); i11 += 1)
        {
          c.D[(n) & 15] = c.Next.A[i5];
          for (int i12 = 0, u12 = (m & 7); i12 < u12; i12++)
          {
            if ((a0[(int)((uint)i12 / 2) & 15] | ((i5 < i12) ? (int)m : i12)) < (2 + c.Str[(i12 + 1) & 15])) break;
            if (H1(((m <= i5) ? (int)n : n)) >= 2) return m + n;
          }
        }
        for (int i13 = 2; i13 < a1.Length - 1; i13 += 1)
        {
          for (int i14 = 0; i14 < Math.Min(a1.Length, n); i14 += 1)
          {
            if ((-1 != (n & i5) && m > c.A.Length)) continue;
          }
        }
      }
      catch (Exception)
      {
        S v15 = c.B[c.B.Length - 1 - i5]; v15.A += (int)SL[(i5 * 2) & 15]; c.B[(n) & 15] = v15; m ^= v15.A;
      }
      finally
      {
        double[] v16 = c.D;
      }
      for (int i17 = 1; i17 < a0.Length; i17 += 2)
      {
        for (int i18 = (m & 7) - 1; i18 >= 0; i18--)
        {
          a0[i18] = unchecked((byte)(a0[i5]));
          SI = m;
        }
        for (int i19 = 1; i19 < a0.Length; i19 += 1)
        {
          int[] v20 = a1;
          m ^= (a1[i17] | (c.F / H1(n)));
        }
        a1[1] ^= a0[(i5 * 2) & 15];
      }
      m = 0;
    }
    return m;
  }
  static async Task R104(int r) { seed = (uint)(104 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a2 = Mk(r, x => (short)x); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M104(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("104 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M104(sbyte[] a0, C[] a1, short[] a2, Span<int> a3, C c, int n, int m)
  {
    for (int i1 = 1; i1 < a3.Length; i1 += 3)
    {
      a1[a1.Length - 1 - i1].F -= (int)unchecked((byte)((int)unchecked((short)(i1))));
      n += (int)unchecked((short)(((int)(long)n >> 20)));
      for (int i2 = 0, u2 = (m & 7); i2 < u2; i2++)
      {
        for (int i3 = 1; i3 < a0.Length; i3 += 1)
        {
          m ^= a0[(i3 + m) & 15];
          m += (int)unchecked((short)(a0[(i2 & 7)]));
          a3[a3.Length - 1 - i2] -= a2[(m + 1) & 15];
        }
        short[] v4 = a2;
      }
    }
    if (100 != 1) a1 = null;
    m += c.A[c.A.Length - 1 - (m & 7)];
    a2[(n) & 15] ^= unchecked((short)((int)(long)n));
    a1[(m - 1) & 15].F = m;
    a1[(n) & 15].F = (255 >> 18);
    m ^= (((m | n) >> 16) - c.D.Length);
    Span<int> v5 = a3.Slice(0);
    int i6 = -1; while (++i6 < Math.Min(c.Str.Length, n))
    {
      n = a2[i6 + 1];
      for (int i7 = a0.Length - 1; i7 >= 0; i7--)
      {
        S v8 = c.B[(n) & 15]; v8.A += i6; c.B[m - 1] = v8; m ^= v8.A;
        a1[i7].F = c.Next.F;
        int i9 = 0; while (i9++ < a1.Length - 1)
        {
          SA = c.A;
          m += v5[(int)((uint)i9 / 2) & 15];
          S[] v10 = c.B;
        }
      }
      foreach (var e11 in c.Str)
      {
        int v12 = e11;
        if ((int)c.B[i6].B != n)
        {
          {
            ref double r13 = ref c.D[(i6 + 1) & 15];
            r13 += ((m * n) >> 24); m += (int)r13;
          }
          for (int i14 = a0.Length - 1 - 1; i14 >= 0; i14--)
          {
            {
              ref long r15 = ref SL[(m) & 15];
              r15 += (int)unchecked((byte)(v5.Length)); m += (int)r15;
            }
          }
        }
        for (int i16 = 0; i16 < Math.Min(n, 14); i16 += 2)
        {
          if (H2(i6) > v5[(m) & 15])
          {
            long v17 = SL[i16];
          }
          c.Next.A[0] = n;
          v12 = 0;
        }
      }
    }
    return m;
  }
  static async Task R105(int r) { seed = (uint)(105 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a1 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a2 = Mk(r, x => (sbyte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M105(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("105 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M105(S[] a0, object[] a1, sbyte[] a2, C c, int n, int m)
  {
    for (int i1 = Math.Min(n, 15) - 1; i1 >= 0; i1--)
    {
      if (m != i1)
      {
        for (int i2 = 1; i2 < (m & 7); i2 += 3)
        {
          n ^= a2[i1];
          S v3 = a0[(i2 + i1) & 15]; v3.A += 7; a0[(i2 - 1) & 15] = v3; m ^= v3.A;
        }
      }
      else
      {
        for (int i4 = 2; i4 < (n & 15); i4 += 1)
        {
          a1 = a1;
          try
          {
            if ((a0.Length - a2[i4]) >= (int)unchecked((sbyte)((m << 0)))) break;
          }
          finally
          {
            m += (i4 + a0[(n) & 15].C);
            a1 = a1;
          }
        }
        {
          ref S r5 = ref a0[i1];
          a0 = a0;
          r5.A += (a2[i1] >> 26); m += (int)r5.A;
        }
      }
      try
      {
        if ((int)(a0[(i1 + 1) & 15].B * a0[(n) & 15].B) > (int)a0[(m) & 15].B)
        {
          m += (int)unchecked((ushort)(a0[i1].A));
        }
        {
          ref S r6 = ref a0[(m) & 15];
          r6.A += a0[i1].A; m += (int)r6.A;
        }
      }
      finally
      {
        a2[(n) & 15] = unchecked((sbyte)(SA[SA.Length - 1 - i1]));
        long v7 = a0[i1].B;
      }
      n = m;
      a0[m].C = unchecked((byte)(RO[i1]));
    }
    foreach (var e8 in a2)
    {
      int v9 = e8;
      a0[(v9 & 7)].A = H1(v9);
      try
      {
        if (SL != null) break;
      }
      catch (NullReferenceException)
      {
        m ^= (int)(a0[(v9) & 15].B ^ a0[(m - 1) & 15].B);
        for (int i10 = 0, u10 = a2.Length; i10 < u10; i10++)
        {
          a1 = a1;
          S[] v11 = a0;
        }
      }
      if (H1(a2[0]) >= ((n == m) ? (int)(int)a0[(m) & 15].B : c.F))
      {
        for (int i12 = 0; i12 < c.Next.A.Length + 1; i12 += 1)
        {
          long v13 = a0[i12].B;
          a0[(i12 & 7)].A = (((uint)i12 < (uint)c.B.Length) ? (int)a2[(n) & 15] : n);
          a0[i12].A = 100;
          a0 = c.B;
        }
      }
      else
      {
        SI = a2[(v9 + 1) & 15];
        v9 += c.By[m];
      }
    }
    return m;
  }
  static async Task R106(int r) { seed = (uint)(106 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => Mk(r, y => y + x)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M106(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("106 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M106(byte[] a0, int[][] a1, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < Math.Min(c.A.Length, n) - 1)
    {
      for (int i2 = 0; i2 < Math.Min(n, 15); i2 += 1)
      {
        a0[(i1 * 2) & 15] = unchecked((byte)(a1[i2].Length));
        for (int i3 = 0, u3 = Math.Min(n, 14); i3 < u3; i3++)
        {
          {
            ref byte r4 = ref a0[i1];
            r4 += unchecked((byte)((int)SL[i1])); m += (int)r4;
          }
          m += a1[(n) & 15][(m) & 15];
        }
        long[] v5 = SL;
        if (H1(a0[i2]) != (H1(m) + 1)) continue;
      }
      a1[i1][i1] -= a1.Length;
      n = a0.Length;
      if (c.Next.A[(i1 & 7)] < a1[i1].Length) return m + 1;
    }
    return m;
  }
  static async Task R107(int r) { seed = (uint)(107 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M107(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("107 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M107(string[] a0, ushort[] a1, int[] a2, C c, int n, int m)
  {
    for (int i1 = 0; i1 < SA.Length; i1 += 3)
    {
      m += a1[i1];
    }
    c.B[(m) & 15].B = SL[m + 1];
    if ((SA[SA.Length - 1 - (m & 7)] << 17) != a2[(m) & 15]) return m + (n % (a1[(int)((uint)n / 2) & 15] | 1));
    for (int i2 = 0, u2 = (m & 7); i2 < u2; i2++)
    {
      n = a2[(n + 1) & 15];
      a2[(n) & 15] = SI;
    }
    c.A = a2;
    int i3 = 0; while (i3++ < (m & 7) - 1)
    {
      long v4 = SL[i3];
      try
      {
        string[] v5 = a0;
        try
        {
          foreach (var e6 in v5)
          {
            m += c.D.Length;
            a1[i3] += unchecked((ushort)(a1[i3]));
            c.A = a2;
          }
          a0 = new string[16];
          if (SA[(n) & 15] < a1[i3]) return m + 100;
        }
        catch (DivideByZeroException)
        {
          try
          {
            string[] v7 = v5;
          }
          catch (IndexOutOfRangeException)
          {
            m += a2[i3];
          }
        }
        finally
        {
          for (int i8 = (n & 15) - 1; i8 >= 0; i8--)
          {
            int v9 = 0;
            a2[i3] ^= n;
          }
          n += 1;
        }
      }
      finally
      {
        a2[3] ^= a2[i3];
        c.By[(m) & 15] += unchecked((byte)(c.B[(i3 - 1) & 15].A));
      }
    }
    return m;
  }
  static async Task R108(int r) { seed = (uint)(108 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x / 4.0); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => x); var a3 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M108(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("108 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M108(double[] a0, byte[] a1, int[] a2, C[] a3, C c, int n, int m)
  {
    for (int i1 = 0; i1 < Math.Min(a3.Length, n); i1 += 1)
    {
      for (int i2 = 0; i2 < Math.Min(a0.Length, n); i2 += 1)
      {
        try
        {
          m = 1;
        }
        catch (IndexOutOfRangeException)
        {
          c.D[i1] = a3[(i2 - 1) & 15].F;
          a1[i1] += unchecked((byte)((a2.Length * (i1 - i2))));
        }
      }
    }
    for (int i3 = a0.Length - 1 - 1; i3 >= 0; i3--)
    {
      a1[i3] = unchecked((byte)(H1(255)));
      a1[(n) & 15] = unchecked((byte)((n / (a2[i3] | 1))));
      a0[i3] = 31;
    }
    foreach (var e4 in a2)
    {
      int v5 = e4;
      c.F = m;
      foreach (var e6 in a3)
      {
        c.D[(m) & 15] += (a3[(n * 2) & 15].F * a1[(v5) & 15]);
        if ((((m == m) ? (int)v5 : m) ^ c.By[(m + 1) & 15]) <= c.F) a3 = a3;
      }
      n -= 3;
    }
    return m;
  }
  static async Task R109(int r) { seed = (uint)(109 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => x); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M109(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("109 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M109(string[] a0, sbyte[] a1, int[] a2, int[] a3, C c, int n, int m)
  {
    for (int i1 = 0; i1 < Math.Min(n, 15); i1 += 1)
    {
      m = (a1.Length / (n | 1));
      if ((uint)i1 < (uint)a3.Length) a0 = a0;
      for (int i2 = 0; i2 < a0.Length; i2 += 1)
      {
        n += ((H2(m) / ((i1 ^ i1) | 1)) + H2(a1.Length));
      }
    }
    for (int i3 = 0, u3 = a3.Length + 1; i3 < u3; i3++)
    {
      a2[i3] = ((n <= n) ? (int)(int)unchecked((short)(m)) : a2.Length);
      a3[i3] -= (a2.Length >> 0);
      n += n;
    }
    m -= (a2[(n) & 15] | a1.Length);
    a2 = new int[16];
    foreach (var e4 in a3)
    {
      int v5 = e4;
      for (int i6 = a3.Length - 1; i6 >= 0; i6--)
      {
        if (a3 == null) continue;
      }
      n += H1(H2(c.Next.F));
    }
    int i7 = -1; while (++i7 < Math.Min(a3.Length, n))
    {
      a1[i7] = unchecked((sbyte)((int)SL[i7]));
      if (a0[(i7 + 1) & 15] != null) m += 3;
    }
    int[] v8 = a2;
    for (int i9 = a0.Length + 1 - 1; i9 >= 0; i9--)
    {
      n -= 100;
      v8[(m + i9) & 15] = c.F;
    }
    v8[(m) & 15] = (m / (v8[(n + n) & 15] | 1));
    int v10 = c.Next.A[c.Next.A.Length - 1 - (m & 7)];
    if (c.Next.A[(m) & 15] <= v10)
    {
      a2[a2.Length - 1 - (n & 7)] = 31;
    }
    else
    {
      for (int i11 = 1; i11 < Math.Min(a3.Length, n); i11 += 2)
      {
        int[] v12 = RO;
        int i13 = 0; while (i13++ < (m & 7) - 1)
        {
          S v14 = c.B[i13]; v14.A += (m << 7); c.B[(i13 & 7)] = v14; m ^= v14.A;
          a0[(i13 & 0x7fffffff) % (a0.Length | 1)] = "x";
        }
      }
    }
    return m;
  }
  static async Task R110(int r) { seed = (uint)(110 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M110(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("110 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M110(Span<int> a0, string a1, C c, int n, int m)
  {
    for (int i1 = 0, u1 = Math.Min(n, 14); i1 < u1; i1++)
    {
      a0 = a0;
    }
    for (int i2 = 1; i2 < c.By.Length; i2 += 3)
    {
      if (a0.Length == a0[a0.Length - 1 - i2]) continue;
      if (i2 < a1[i2]) continue;
    }
    SA = c.A;
    for (int i3 = 0; i3 < c.By.Length; i3 += 1)
    {
      if ((uint)i3 < (uint)a1.Length) break;
      c.Next.A[(n) & 15] -= a1.Length;
      n -= m;
    }
    a0[n + 1] ^= 1;
    m += a1[(m) & 15];
    if (m <= (a0[a0.Length - 1 - (m & 7)] + H1(m))) return m + a0[1];
    a0[a0.Length - 1 - (n & 7)] = a1[(m) & 15];
    n ^= n;
    SL[m] -= (long)(n % (n | 1));
    a0[(m) & 15] = a0[(m) & 15];
    a0[(m) & 15] = (int)unchecked((sbyte)((n | n)));
    for (int i4 = 0; i4 < Math.Min(n, 15); i4 += 1)
    {
      {
        ref long r5 = ref SL[(m & 0x7fffffff) % (SL.Length | 1)];
        r5 += (((uint)i4 < (uint)a1.Length) ? (int)a0.Length : a0.Length); m += (int)r5;
      }
      for (int i6 = 0; i6 < (n & 15); i6 += 1)
      {
        for (int i7 = 2; i7 < a1.Length - 1; i7 += 1)
        {
          try
          {
            SI = 255;
            a0[i4] -= n;
          }
          catch (NullReferenceException)
          {
            a0[0] ^= (((uint)i4 < (uint)a0.Length) ? (int)SA[(n) & 15] : i7);
            m += i4;
          }
          a1 = a1;
          m += i4;
        }
        foreach (var e8 in a1)
        {
          int v9 = e8;
          a0 = a0;
          a0[(i6 + n) & 15] = H2((m % (i6 | 1)));
          m += a0[i4];
        }
        for (int i10 = 2; i10 < Math.Min(a1.Length, n); i10 += 2)
        {
          m += (i10 % c.Next.F);
          if (c.D[i4] >= 1.5) break;
        }
        RO[RO.Length - 1 - i6] = i6;
      }
      m -= a1[i4];
    }
    return m;
  }
  static async Task R111(int r) { seed = (uint)(111 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => (sbyte)x); var a2 = Mk(r, x => x * 3L); var a3 = Mk(r, x => x); var a4 = Mk(r, x => (ushort)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M111(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("111 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M111(int[] a0, sbyte[] a1, long[] a2, Span<int> a3, ushort[] a4, C c, int n, int m)
  {
    for (int i1 = (m & 7) - 1; i1 >= 0; i1--)
    {
      a4[^2] += unchecked((ushort)(a3[(i1 - 1) & 15]));
      a4 = a4;
      for (int i2 = 2; i2 < SA.Length - 1; i2 += 2)
      {
        a1[(int)((uint)n / 2) & 15] = unchecked((sbyte)((a4[1] + a3[i2 + 1])));
        S v3 = c.B[(i1 + i1) & 15]; v3.A += m; c.B[0] = v3; m ^= v3.A;
      }
      Mix(c);
    }
    for (int i4 = (n & 15) - 1; i4 >= 0; i4--)
    {
      for (int i5 = 0; i5 < (m & 7); i5 += 1)
      {
        S v6 = c.B[i5]; v6.A += H1(i4); c.B[(n + 1) & 15] = v6; m ^= v6.A;
        {
          ref int r7 = ref a0[i5];
          a0 = a0;
          r7 += a0[i5]; m += (int)r7;
        }
        m -= a3[(n) & 15];
      }
      S v8 = c.B[(i4 - 1) & 15]; v8.A += (1 + n); c.B[i4] = v8; m ^= v8.A;
      int[] v9 = a0;
    }
    long v10 = a2[(m) & 15];
    for (int i11 = 1; i11 < a0.Length; i11 += 1)
    {
      for (int i12 = 0; i12 < a4.Length; i12 += 1)
      {
        try
        {
          m = m;
        }
        catch (IndexOutOfRangeException)
        {
          a3[i12] = (255 & SL.Length);
          if (c.D[i11] != 1.5)
          {
            m += a0.Length;
            int v13 = c.A[i11];
          }
          else
          {
            m = a1.Length;
          }
        }
        c.F = ((a4[(m) & 15] != m) ? (int)a0[i11] : (c.Str[(int)((uint)n / 2) & 15] | c.Next.F));
        int i14 = -1; while (++i14 < c.D.Length - 1)
        {
          a0[(n) & 15] = (((i11 <= i12) ? (int)i11 : m) + (int)unchecked((byte)(n)));
          m -= a3[^1];
          a2[i14] += a2[i14];
        }
        for (int i15 = a3.Length - 1; i15 >= 0; i15--)
        {
          c.A[i11] = c.B[(i11 - 1) & 15].A;
        }
      }
      Span<int> v16 = a3;
      v16[(i11 - 1) & 15] = m;
      foreach (var e17 in a4)
      {
        int v18 = e17;
        a2[i11] -= SL[(i11 + 1) & 15];
        S v19 = c.B[(v18) & 15]; v19.A += v16[(int)((uint)m / 2) & 15]; c.B[i11] = v19; m ^= v19.A;
      }
    }
    return m;
  }
  static async Task R112(int r) { seed = (uint)(112 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a1 = Mk(r, x => x); var a2 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M112(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("112 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M112(string[] a0, Span<int> a1, S[] a2, C c, int n, int m)
  {
    for (int i1 = a0.Length - 1; i1 >= 0; i1--)
    {
      c.Next.A[i1] = m;
    }
    if (c.B[(m & 7)].A == RO[(m) & 15]) return m + (int)(a2[(n) & 15].B + a2[(m) & 15].B);
    foreach (var e2 in RO)
    {
      int v3 = e2;
      a0 = new string[16];
      for (int i4 = 0; i4 < Math.Min(n, 15); i4 += 1)
      {
        v3 += a1[i4];
        a1[^2] = a1[2];
        a0[i4] = "x";
      }
    }
    long v5 = (long)m;
    for (int i6 = a0.Length - 1; i6 >= 0; i6--)
    {
      foreach (var e7 in a1)
      {
        int v8 = e7;
        int i9 = 0; while (i9++ < a2.Length - 1)
        {
          a1[(i6 * 2) & 15] ^= a2[(n) & 15].A;
          {
            ref S r10 = ref a2[i9 - 1];
            r10.A += a2[(n) & 15].A; m += (int)r10.A;
          }
        }
      }
      a2[(m) & 15].C = unchecked((byte)(a1[i6]));
      n += a0.Length;
    }
    if (c.D[n + 1] != 1.5) return m + a1[^2];
    {
      ref S r11 = ref a2[(n & 7)];
      a2 = a2;
      r11.A += a1[0]; m += (int)r11.A;
    }
    return m;
  }
  static async Task R113(int r) { seed = (uint)(113 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (uint)x * 4000); var a1 = Mk(r, x => Mk(r, y => y + x)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M113(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("113 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M113(uint[] a0, int[][] a1, C c, int n, int m)
  {
    for (int i1 = (m & 7) - 1; i1 >= 0; i1--)
    {
      for (int i2 = 0; i2 < (n & 15); i2 += 3)
      {
        a0[(i2 * 2) & 15] = unchecked((uint)((n << 10)));
        if ((int)unchecked((ushort)(c.B.Length)) != m)
        {
          int i3 = 0; while (i3++ < Math.Min(RO.Length, n) - 1)
          {
            if ((uint)i2 < (uint)c.Next.A.Length) continue;
            m += n;
            long v4 = a0[i3];
            m += (int)unchecked((short)(a1.Length));
          }
        }
        n = a1.Length;
      }
    }
    int i5 = 0; while (i5++ < Math.Min(SL.Length, n) - 1)
    {
      for (int i6 = Math.Min(a1.Length, n) - 1; i6 >= 0; i6--)
      {
        try
        {
          int i7 = 0; while (i7++ < a1.Length - 1)
          {
            int v8 = (int)unchecked((sbyte)(n));
            m += ((c.D[(int)((uint)i5 / 2) & 15] != 1.5) ? (int)(v8 ^ m) : (i7 ^ 1));
            a0[1] = unchecked((uint)(a1[i6][i7]));
            a1[i5][(i7 + 1) & 15] += a1[i7].Length;
          }
          c.B[i6].B = a0[(m) & 15];
        }
        finally
        {
          n -= a1[i5].Length;
          a1[(n) & 15][(i5 + i5) & 15] = a0.Length;
        }
        m += a1[i6].Length;
        for (int i9 = a0.Length - 1; i9 >= 0; i9--)
        {
          int v10 = n;
          if (c.Str.Length != (a1[a1.Length - 1 - i9][(i6 & 0x7fffffff) % (n | 1)] + n))
          {
            a0[3] -= unchecked((uint)(m));
            m += c.By[(v10) & 15];
          }
          a1[(n * 2) & 15][i5] ^= (int)unchecked((sbyte)(a1[a1.Length - 1 - i6][i9]));
        }
      }
      RO[(i5 & 7)] += a1[i5].Length;
      n += a1[a1.Length - 1 - i5].Length;
    }
    return m;
  }
  static async Task R114(int r) { seed = (uint)(114 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a2 = Mk(r, x => (short)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M114(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("114 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M114(ushort[] a0, string[] a1, short[] a2, C c, int n, int m)
  {
    for (int i1 = 2; i1 < a2.Length + 1; i1 += 1)
    {
      m += ((1 < a0.Length) ? (int)i1 : c.Next.A[i1]);
      int i2 = 0; while (i2++ < a1.Length - 1)
      {
        c.A = SA;
        m ^= (int)SL[i1];
        int i3 = 0; while (i3++ < a0.Length - 1)
        {
          m = a2[(i3 & 7)];
          m += c.A[i1];
          if (c.A.Length < 100)
          {
            m += (int)unchecked((ushort)(i1));
          }
          else
          {
            ushort[] v4 = a0;
            a0[i3] += unchecked((ushort)(i2));
          }
        }
      }
      {
        ref double r5 = ref c.D[i1];
        r5 += m; m += (int)r5;
      }
    }
    n += a2[^2];
    m = a2[(n & 7)];
    return m;
  }
  static async Task R115(int r) { seed = (uint)(115 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x * 3L); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M115(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("115 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M115(Span<int> a0, long[] a1, C c, int n, int m)
  {
    for (int i1 = SA.Length - 1; i1 >= 0; i1--)
    {
      for (int i2 = 0; i2 < Math.Min(n, 15); i2 += 1)
      {
        if ((uint)i2 < (uint)a0.Length) break;
        if ((uint)i1 < (uint)a0.Length) break;
        m ^= m;
        n -= ((n << 21) & ((i2 != i1) ? (int)(i2 - i2) : a0.Length));
      }
      n ^= (c.A.Length << 26);
      long[] v3 = a1;
      for (int i4 = 1; i4 < a1.Length - 1; i4 += 3)
      {
        m += c.D.Length;
      }
    }
    if (n > (RO.Length | a0[(m + 1) & 15])) return m + ((n == m) ? (int)c.F : a0[(m & 7)]);
    long v5 = c.B[c.B.Length - 1 - (m & 7)].B;
    a0[(n & 7)] = -1;
    m += a0.Length;
    {
      ref long r6 = ref a1[(m) & 15];
      r6 += a0[(n + n) & 15]; m += (int)r6;
    }
    n += a0[(n) & 15];
    Span<int> v7 = a0.Slice(1);
    for (int i8 = 1; i8 < a0.Length; i8 += 1)
    {
      Span<int> v9 = a0;
      c.Next.F++;
    }
    if (c.B != null)
    {
      a1[3] = a1[(m + 1) & 15];
    }
    for (int i10 = 1; i10 < Math.Min(n, 14); i10 += 2)
    {
      a0[(i10 & 7)] = (int)unchecked((sbyte)(m));
      try
      {
        c.Next.A[i10] = i10;
      }
      catch (Exception)
      {
        c.Next.A[i10] += (int)unchecked((byte)(c.Next.F));
      }
      long[] v11 = a1;
    }
    return m;
  }
  static async Task R116(int r) { seed = (uint)(116 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M116(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("116 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M116(ushort[] a0, ReadOnlySpan<byte> a1, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < a0.Length - 1)
    {
      if (a1[(n) & 15] != a1[(m) & 15])
      {
        for (int i2 = 0; i2 < Math.Min(c.B.Length, n); i2 += 1)
        {
          a0[(i1 & 0x7fffffff) % (a0.Length | 1)] = unchecked((ushort)(a0[i2]));
          if ((uint)i2 < (uint)c.Next.A.Length)
          {
            a0[i2] = unchecked((ushort)(3));
            a0[i2] += unchecked((ushort)(n));
          }
          ushort[] v3 = a0;
        }
        int v4 = a0[(n) & 15];
      }
      else
      {
        a0[(m) & 15] -= unchecked((ushort)((int)((long)i1 - c.B[1].B)));
      }
    }
    for (int i5 = 2; i5 < SL.Length; i5 += 1)
    {
      Mix(c);
      ushort[] v6 = a0;
      try
      {
        m += a1[i5];
        if (m <= ((n - m) / ((i5 << 28) | 1))) continue;
        try
        {
          int v7 = SA[(i5 & 0x7fffffff) % (SA.Length | 1)];
          try
          {
            m -= m;
            S v8 = c.B[i5]; v8.A += v7; c.B[i5] = v8; m ^= v8.A;
          }
          catch (NullReferenceException)
          {
            v7 += c.Str[(n + 1) & 15];
          }
          finally
          {
            m += v6[i5];
            m += v7;
          }
        }
        catch (DivideByZeroException)
        {
          a0[i5] -= unchecked((ushort)(v6.Length));
        }
      }
      finally
      {
        v6[(i5 + 1) & 15] = unchecked((ushort)(1));
        m += (int)unchecked((byte)(i5));
      }
    }
    return m;
  }
  static async Task R117(int r) { seed = (uint)(117 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => Mk(r, y => y + x)); var a1 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M117(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("117 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M117(int[][] a0, ReadOnlySpan<byte> a1, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < a0.Length)
    {
      int v2 = i1;
      for (int i3 = 0; i3 < a1.Length; i3 += 1)
      {
        int i4 = -1; while (++i4 < a1.Length)
        {
          ReadOnlySpan<byte> v5 = a1;
          m += a0[i4][i4];
        }
        if ((a0[i1][(int)((uint)i1 / 2) & 15] / a0[i3].Length) == ((n ^ v2) % (c.B.Length | 1))) return m + c.F;
      }
      if (v2 <= a1[i1]) break;
    }
    for (int i6 = 0; i6 < a0.Length - 1; i6 += 1)
    {
      a0[(n - 1) & 15][i6] = c.B[i6].C;
      int i7 = -1; while (++i7 < (n & 15))
      {
        for (int i8 = 0; i8 < a1.Length; i8 += 1)
        {
          if (a0[i7][(n & 7)] != m)
          {
            if ((2 != m || a0[i8][(m) & 15] > ((c.D[c.D.Length - 1 - i8] != 1.5) ? (int)i6 : i8))) a0 = null;
          }
          n += a0[i7][i8];
          c = c.Next;
        }
        n += ((SA.Length != i6) ? (int)a1[(int)((uint)i6 / 2) & 15] : 3);
        if ((uint)i6 < (uint)c.By.Length) a0 = a0;
        m ^= a0.Length;
      }
      if (c.F >= c.D.Length)
      {
        if (c.F != i6)
        {
          m += H1(((int)unchecked((ushort)(i6)) + m));
        }
        else
        {
          for (int i9 = 0; i9 < (n & 15); i9 += 2)
          {
            m += H2((int)(long)i9);
            m += 255;
            S[] v10 = c.B;
          }
          a0[i6][(m + m) & 15] -= (int)SL[SL.Length - 1 - i6];
        }
        a0[i6][i6] = SI;
      }
      a1 = a1;
    }
    a0[(m) & 15][(m) & 15] = c.F;
    return m;
  }
  static async Task R118(int r) { seed = (uint)(118 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x); var a2 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M118(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("118 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M118(int[] a0, Span<int> a1, S[] a2, C c, int n, int m)
  {
    for (int i1 = 0, u1 = a1.Length; i1 < u1; i1++)
    {
      a1[(m) & 15] = RO[i1 - 1];
      S v2 = a2[i1]; v2.A += RO[i1]; a2[1] = v2; m ^= v2.A;
      c = c.Next;
    }
    a2[(n) & 15].B = c.B[(n - 1) & 15].B;
    for (int i3 = 1; i3 < (n & 15); i3 += 1)
    {
      int[] v4 = a0;
      foreach (var e5 in v4)
      {
        int v6 = e5;
        long v7 = a2[i3].B;
        try
        {
          int v8 = ((c.D[(i3 + 1) & 15] < 1.5) ? (int)a1[i3] : SA.Length);
        }
        finally
        {
          int i9 = 0; while (i9++ < a0.Length - 1 - 1)
          {
            if (v6 <= 100) continue;
            m += a1.Length;
            if (a0.Length <= a1[i9]) continue;
          }
        }
      }
      n = 3;
      for (int i10 = 1; i10 < a2.Length; i10 += 3)
      {
        m ^= c.B[c.B.Length - 1 - (m & 7)].C;
        a2[i10].B = (SL[(i3 + 1) & 15] - a2[(m) & 15].B);
        if (((int)unchecked((sbyte)(n)) << 16) != (a1[i3] - n)) return m + n;
        a2[(i3 + 1) & 15].A += c.Str[(i10 + i10) & 15];
      }
    }
    {
      ref byte r11 = ref c.By[(m) & 15];
      r11 += unchecked((byte)(7)); m += (int)r11;
    }
    c.A = SA;
    a2 = new S[m & 7];
    m += m;
    try
    {
      if (m > a1[(n) & 15]) return m + (int)a2[(n) & 15].B;
    }
    finally
    {
      c.Next.F++;
    }
    return m;
  }
  static async Task R119(int r) { seed = (uint)(119 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a1 = Mk(r, x => x % 3 == 0 ? null : (object)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M119(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("119 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M119(S[] a0, object[] a1, C c, int n, int m)
  {
    for (int i1 = 1; i1 < a0.Length; i1 += 2)
    {
      a1 = a1;
    }
    for (int i2 = 2; i2 < c.D.Length; i2 += 3)
    {
      m += ((int)unchecked((sbyte)(SA.Length)) / (a0[(i2 + 1) & 15].A | 1));
      a0[i2].A = c.A[(i2 + m) & 15];
      a0[i2].C ^= unchecked((byte)(SA.Length));
    }
    m += a0[(m) & 15].A;
    c.By[(n) & 15] = unchecked((byte)(1));
    for (int i3 = 2; i3 < Math.Min(c.By.Length, n); i3 += 3)
    {
      n ^= H1(a0[i3].A);
      n = H2(a0[(i3 & 7)].C);
    }
    for (int i4 = (m & 7) - 1; i4 >= 0; i4--)
    {
      a0[(n) & 15].A = m;
      if ((SI / (a0[(m & 7)].A | 1)) <= 31) return m + c.B.Length;
      m += (n ^ c.Next.F);
      if (i4 <= H2((n & n)))
      {
        int i5 = -1; while (++i5 < (n & 15))
        {
          if (a1[i4] != null) m += 3;
        }
      }
      else
      {
        if (a1[2] != null) m += 3;
        if (a1[(n * 2) & 15] != null) m += 3;
      }
    }
    return m;
  }
  static async Task R120(int r) { seed = (uint)(120 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x / 4.0); var a1 = Mk(r, x => Mk(r, y => y + x)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M120(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("120 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M120(double[] a0, int[][] a1, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a1.Length; i1 += 1)
    {
      a1 = a1;
    }
    for (int i2 = 1; i2 < Math.Min(n, 15); i2 += 1)
    {
      S v3 = c.B[(i2 + 1) & 15]; v3.A += (a1[i2].Length & RO[(n) & 15]); c.B[i2] = v3; m ^= v3.A;
      for (int i4 = SL.Length - 1; i4 >= 0; i4--)
      {
        int[] v5 = SA;
        S v6 = c.B[n]; v6.A += 7; c.B[i4] = v6; m ^= v6.A;
      }
      n ^= n;
    }
    if (c.Next.F <= (int)unchecked((short)(31))) a0 = a0;
    m -= n;
    return m;
  }
  static async Task R121(int r) { seed = (uint)(121 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x / 4.0); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => (short)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M121(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("121 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M121(double[] a0, ushort[] a1, short[] a2, C c, int n, int m)
  {
    for (int i1 = 2; i1 < a0.Length; i1 += 1)
    {
      a2[i1] -= unchecked((short)(a1[0]));
    }
    for (int i2 = Math.Min(n, 15) - 1; i2 >= 0; i2--)
    {
      n += (a2[i2] | c.A[i2]);
      try
      {
        if ((uint)i2 < (uint)c.B.Length) continue;
        c.Next.F++;
        for (int i3 = (n & 15) - 1; i3 >= 0; i3--)
        {
          c.D[i3] += (a2[(i2 & 0x7fffffff) % (a2.Length | 1)] << 6);
        }
      }
      catch (DivideByZeroException)
      {
        try
        {
          int v4 = H2(i2);
          a0 = c.D;
        }
        finally
        {
          a1[i2] = unchecked((ushort)(c.Str[i2]));
          try
          {
            m += m;
            m += (a1[a1.Length - 1 - (n & 7)] ^ RO[(n) & 15]);
            n ^= i2;
          }
          catch (DivideByZeroException)
          {
            m += c.B[(i2 - 1) & 15].A;
          }
        }
        double[] v5 = a0;
      }
      finally
      {
        a0[(i2 & 7)] = n;
        a2[(m) & 15] = unchecked((short)(n));
      }
      m += n;
    }
    return m;
  }
  static async Task R122(int r) { seed = (uint)(122 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a2 = Mk(r, x => x); var a3 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M122(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("122 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M122(byte[] a0, string a1, int[] a2, S[] a3, C c, int n, int m)
  {
    for (int i1 = c.Str.Length - 1; i1 >= 0; i1--)
    {
      {
        ref int r2 = ref c.A[i1];
        r2 += a0.Length; m += (int)r2;
      }
      int v3 = (int)a3[a3.Length - 1 - i1].B;
    }
    try
    {
      c.B[(m) & 15].A = a2[(n - 1) & 15];
      if (a3 == null) a0 = c.By;
      long v4 = (long)(m >> 8);
    }
    finally
    {
      try
      {
        int v5 = -1;
        c.F = (m & (int)unchecked((short)((int)a3[(v5) & 15].B)));
        int i6 = 0; while (i6++ < (m & 7) - 1)
        {
          c.F = n;
          S[] v7 = a3;
          m -= a2[(i6 & 7)];
        }
      }
      catch (NullReferenceException)
      {
        m ^= (a1[(n + 1) & 15] % c.A[(m) & 15]);
        n ^= c.By[(m) & 15];
      }
    }
    try
    {
      if (a3.Length > (((uint)m < (uint)c.D.Length) ? (int)a0[a0.Length - 1 - (n & 7)] : a1[(m & 7)]))
      {
        RO[(n) & 15] += H1((n << 1));
      }
    }
    catch (Exception)
    {
      {
        ref S r8 = ref a3[(n) & 15];
        a3 = a3;
        r8.B += H1(c.A.Length); m += (int)r8.B;
      }
    }
    finally
    {
      c.A = a2;
      for (int i9 = 0; i9 < (m & 7); i9 += 1)
      {
        a2 = a2;
        a3[2].C += unchecked((byte)(i9));
      }
    }
    a1 = c.Str;
    try
    {
      m -= (n % (1 | 1));
      foreach (var e10 in a3)
      {
        int[] v11 = a2;
        m += m;
        for (int i12 = 0; i12 < (m & 7); i12 += 1)
        {
          int i13 = -1; while (++i13 < (n & 15))
          {
            a0[i12] = unchecked((byte)(a0.Length));
          }
          n -= 31;
          n += RO[i12];
        }
      }
      {
        ref byte r14 = ref a0[(n & 0x7fffffff) % (a0.Length | 1)];
        a0 = a0;
        r14 += unchecked((byte)(a3[(m & 7)].A)); m += (int)r14;
      }
    }
    catch (DivideByZeroException)
    {
      S v15 = a3[(m) & 15]; v15.A += a1[(n) & 15]; a3[1] = v15; m ^= v15.A;
    }
    return m;
  }
  static async Task R123(int r) { seed = (uint)(123 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a1 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a2 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a3 = Mk(r, x => (uint)x * 4000); var a4 = Mk(r, x => (sbyte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M123(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("123 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M123(object[] a0, S[] a1, C[] a2, uint[] a3, sbyte[] a4, C c, int n, int m)
  {
    for (int i1 = 0; i1 < Math.Min(n, 15); i1 += 2)
    {
      n ^= a0.Length;
      SI = (((uint)i1 < (uint)a1.Length) ? (int)31 : m);
    }
    if (m <= (a4.Length | (n - m))) return m + a2[(m) & 15].F;
    a1[(n) & 15].C = unchecked((byte)(a0.Length));
    if (c.D != null) return m + a2.Length;
    for (int i2 = 0, u2 = a4.Length - 1; i2 < u2; i2++)
    {
      if (a4[(int)((uint)n / 2) & 15] <= m)
      {
        {
          ref S r3 = ref a1[(i2 & 7)];
          r3.B += -1; m += (int)r3.B;
        }
      }
    }
    {
      ref S r4 = ref a1[(n) & 15];
      a1 = a1;
      r4.B += (a2[(m) & 15].F * m); m += (int)r4.B;
    }
    m -= a2[(n & 0x7fffffff) % (a2.Length | 1)].F;
    return m;
  }
  static async Task R124(int r) { seed = (uint)(124 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x / 4.0); var a1 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a2 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M124(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("124 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M124(double[] a0, S[] a1, ReadOnlySpan<byte> a2, C c, int n, int m)
  {
    for (int i1 = 1; i1 < a1.Length - 1; i1 += 1)
    {
      int i2 = -1; while (++i2 < (n & 15))
      {
        m ^= 3;
        a1[i1].B ^= a1[^1].B;
        int i3 = -1; while (++i3 < a2.Length)
        {
          a0[i3] = n;
          {
            ref double r4 = ref a0[i3];
            a0 = a0;
            r4 += ((m < i2) ? (int)7 : H2(n)); m += (int)r4;
          }
          m += a2[a2.Length - 1 - (n & 7)];
          a0 = new double[m & 7];
        }
      }
      a0[a0.Length - 1 - i1] = c.B[i1].C;
    }
    for (int i5 = a1.Length - 1; i5 >= 0; i5--)
    {
      for (int i6 = 0; i6 < a0.Length; i6 += 1)
      {
        {
          ref double r7 = ref a0[i6];
          a0 = a0;
          r7 += a1[(i6 + 1) & 15].A; m += (int)r7;
        }
        for (int i8 = Math.Min(n, 15) - 1; i8 >= 0; i8--)
        {
          n += a2[i5];
        }
        for (int i9 = 0; i9 < c.Next.A.Length; i9 += 1)
        {
          S v10 = a1[(n) & 15]; v10.A += (i5 % (H2(i5) | 1)); a1[i9] = v10; m ^= v10.A;
          n ^= a0.Length;
          int v11 = c.Next.A[i6];
        }
        if (c.F >= a1[i5].A) return m + c.Str[i5];
      }
      {
        ref double r12 = ref a0[2];
        r12 += a2[i5]; m += (int)r12;
      }
    }
    return m;
  }
  static async Task R125(int r) { seed = (uint)(125 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => x % 3 == 0 ? null : (object)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M125(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("125 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M125(ReadOnlySpan<byte> a0, object[] a1, C c, int n, int m)
  {
    int i1 = -1; while (++i1 < (n & 15))
    {
      {
        ref int r2 = ref c.A[(n) & 15];
        r2 += (SI >> 21); m += (int)r2;
      }
      int v3 = (a0[(i1 - 1) & 15] ^ n);
      try
      {
        c.By[i1] = unchecked((byte)(a1.Length));
        m -= SA[i1];
      }
      catch (DivideByZeroException)
      {
        for (int i4 = 0, u4 = a0.Length; i4 < u4; i4++)
        {
          if (a1[i4] != null) m += 3;
          v3 ^= (RO[i4] << 8);
          SI = a0[(i4 * 2) & 15];
          if ((c.Next.A[i4] * i4) <= m) return m + v3;
        }
      }
      a0 = a0;
    }
    int i5 = 0; while (i5++ < a1.Length - 1)
    {
      SA[(i5 * 2) & 15] = c.By[i5];
    }
    S v6 = c.B[(m) & 15]; v6.A += a0[(m) & 15]; c.B[(m) & 15] = v6; m ^= v6.A;
    m += H2(c.Next.A[(n - 1) & 15]);
    c.A[(m) & 15] += m;
    a1 = a1;
    c.A[(m) & 15] = a0[(n) & 15];
    int[] v7 = SA;
    for (int i8 = 0; i8 < v7.Length + 1; i8 += 1)
    {
      v7[(i8 & 7)] = (SI * a0[^2]);
      if (v7 == null) return m + v7.Length;
      try
      {
        m ^= v7[i8];
        for (int i9 = Math.Min(n, 14) - 1; i9 >= 0; i9--)
        {
          v7[v7.Length - 1 - (n & 7)] ^= i8;
        }
        SA = c.A;
      }
      finally
      {
        for (int i10 = 2; i10 < Math.Min(n, 14); i10 += 1)
        {
          try
          {
            if (a1[i10] != null) m += 3;
            v7[i8] -= a0.Length;
            a1[(m) & 15] = c.Str;
          }
          catch (NullReferenceException)
          {
            n ^= (H1(v7[(m) & 15]) - v7[(n) & 15]);
            m += SA.Length;
          }
          n += c.Next.F;
        }
        c = c.Next;
      }
    }
    return m;
  }
  static async Task R126(int r) { seed = (uint)(126 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (uint)x * 4000); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M126(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("126 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M126(ReadOnlySpan<byte> a0, uint[] a1, C c, int n, int m)
  {
    for (int i1 = Math.Min(a0.Length, n) - 1; i1 >= 0; i1--)
    {
      Mix(c);
      for (int i2 = 0, u2 = Math.Min(n, 15); i2 < u2; i2++)
      {
        a1[2] = unchecked((uint)(a0.Length));
        c.B[(int)((uint)n / 2) & 15].C = unchecked((byte)((((uint)i2 < (uint)c.A.Length) ? (int)H2(i1) : n)));
      }
    }
    for (int i3 = 0; i3 < (m & 7); i3 += 1)
    {
      m = n;
      n -= (int)(((long)n * c.B[(i3 & 7)].B) - a1[a1.Length - 1 - i3]);
    }
    S v4 = c.B[(m) & 15]; v4.A += (int)unchecked((ushort)(c.Next.F)); c.B[c.B.Length - 1 - (n & 7)] = v4; m ^= v4.A;
    for (int i5 = 0; i5 < Math.Min(n, 15); i5 += 1)
    {
      a1 = a1;
      a1[a1.Length - 1 - (m & 7)] = unchecked((uint)(m));
      m -= a0[a0.Length - 1 - i5];
    }
    if (((m << 7) >> 4) > n)
    {
      n ^= a1.Length;
    }
    c.Next.F++;
    S v6 = c.B[(n - 1) & 15]; v6.A += (a1.Length - n); c.B[(n) & 15] = v6; m ^= v6.A;
    a1 = a1;
    m += (n * a1.Length);
    for (int i7 = 2; i7 < (m & 7); i7 += 1)
    {
      foreach (var e8 in a0)
      {
        int v9 = e8;
        S v10 = c.B[(i7 + m) & 15]; v10.A += c.Str[(v9) & 15]; c.B[n - 1] = v10; m ^= v10.A;
        for (int i11 = 0, u11 = a1.Length + 1; i11 < u11; i11++)
        {
          if (c.D[(n) & 15] >= 1.5) return m + (c.F << 21);
          m += a1.Length;
          long v12 = a1[i7];
          v9 += a0[i11];
        }
      }
    }
    return m;
  }
  static async Task R127(int r) { seed = (uint)(127 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x / 4.0); var a1 = Mk(r, x => (ushort)x); var a2 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M127(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("127 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M127(double[] a0, ushort[] a1, string a2, int[] a3, C c, int n, int m)
  {
    int i1 = -1; while (++i1 < a0.Length)
    {
      c.A[i1] = 3;
    }
    SL[(int)((uint)n / 2) & 15] = c.B[1].B;
    int i2 = -1; while (++i2 < a1.Length)
    {
      string v3 = a2;
      m = 1;
      try
      {
        a1[i2] += unchecked((ushort)(a3.Length));
        n += (int)unchecked((byte)(c.Str[(n) & 15]));
        if (a2 != null) a3 = SA;
      }
      catch (DivideByZeroException)
      {
        a3[i2] = c.Next.A[(i2 + 1) & 15];
        if (c.By[(n + 1) & 15] == v3[i2]) break;
      }
      a0[(i2 + m) & 15] += a0.Length;
    }
    string v4 = a2;
    return m;
  }
  static async Task R128(int r) { seed = (uint)(128 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => Mk(r, y => y + x)); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (byte)x); var a3 = Mk(r, x => x / 4.0); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M128(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("128 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M128(int[][] a0, short[] a1, ReadOnlySpan<byte> a2, double[] a3, C c, int n, int m)
  {
    for (int i1 = 0, u1 = a2.Length - 1; i1 < u1; i1++)
    {
      n += n;
      if ((a0[i1].Length | i1) == c.F)
      {
        double[] v2 = a3;
      }
      else
      {
        {
          ref double r3 = ref a3[i1];
          r3 += m; m += (int)r3;
        }
        c.A = SA;
      }
      a1[(n) & 15] ^= unchecked((short)((i1 - c.A.Length)));
      try
      {
        int v4 = H1(a1[i1]);
        try
        {
          a2 = a2;
        }
        catch (IndexOutOfRangeException)
        {
          int v5 = i1;
          for (int i6 = 2; i6 < (n & 15); i6 += 1)
          {
            if (((m | m) | v4) >= (c.Str[i6] ^ a0[(i1 & 7)][(v5) & 15])) continue;
            c.A[i6] ^= c.Next.F;
          }
        }
        finally
        {
          for (int i7 = 1; i7 < (n & 15); i7 += 1)
          {
            m += (H2(a2[^2]) ^ i1);
            m += c.Next.A.Length;
            if (a2.Length > H2(a0.Length)) continue;
          }
          int v8 = c.Next.F;
        }
        ReadOnlySpan<byte> v9 = a2.Slice(0);
      }
      catch (NullReferenceException)
      {
        a3[i1] = a0[1][(i1 - 1) & 15];
        for (int i10 = 0; i10 < (n & 15); i10 += 1)
        {
          S v11 = c.B[i1]; v11.A += n; c.B[i1] = v11; m ^= v11.A;
          for (int i12 = a0.Length - 1; i12 >= 0; i12--)
          {
            if ((uint)i12 < (uint)RO.Length) continue;
          }
          for (int i13 = 0, u13 = (n & 15); i13 < u13; i13++)
          {
            m += a0[(i1 * 2) & 15][(n) & 15];
          }
        }
      }
    }
    return m;
  }
  static async Task R129(int r) { seed = (uint)(129 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x * 3L); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a3 = Mk(r, x => (uint)x * 4000); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M129(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("129 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M129(long[] a0, short[] a1, string[] a2, uint[] a3, C c, int n, int m)
  {
    for (int i1 = 0, u1 = Math.Min(n, 14); i1 < u1; i1++)
    {
      m -= a2.Length;
      double[] v2 = c.D;
    }
    c.Next.F++;
    c.Next.A[c.Next.A.Length - 1 - (n & 7)] -= m;
    c.F = -1;
    int v3 = (SI - 100);
    if ((a1[(m) & 15] <= n && 7 < (n & v3))) return m + v3;
    long v4 = a3[(n) & 15];
    n -= a1[(m & 0x7fffffff) % (a1.Length | 1)];
    if ((int)(long)m > H1((v3 - m))) return m + a1[(n) & 15];
    v3 += m;
    int i5 = -1; while (++i5 < (n & 15))
    {
      n -= (c.Next.A[i5] - v3);
      a3 = a3;
      try
      {
        a1[i5] ^= unchecked((short)(RO[i5]));
      }
      finally
      {
        a1[i5] = unchecked((short)((3 - (i5 / (i5 | 1)))));
        try
        {
          SA[i5] = v3;
          try
          {
            int v6 = c.Next.F;
            S v7 = c.B[i5]; v7.A += a1[i5]; c.B[i5] = v7; m ^= v7.A;
            a2[2] = "x";
          }
          finally
          {
            a2[i5] = "x";
            c.By[i5] -= unchecked((byte)(7));
          }
          a3[(n) & 15] = unchecked((uint)(i5));
        }
        catch (DivideByZeroException)
        {
          for (int i8 = 2; i8 < Math.Min(n, 14); i8 += 3)
          {
            string[] v9 = a2;
            a0[(v3 + v3) & 15] = (a0[i8 - 1] - a0[i8]);
            a3 = a3;
          }
          try
          {
            c.D[c.D.Length - 1 - i5] = H2(c.D.Length);
            if (a2[i5] != null) m += 3;
          }
          catch (IndexOutOfRangeException)
          {
            a0[(m) & 15] = a0[a0.Length - 1 - i5];
          }
        }
        finally
        {
          SL[(n + 1) & 15] = (long)a2.Length;
          foreach (var e10 in a0)
          {
            S v11 = c.B[i5]; v11.A += a1[i5]; c.B[i5] = v11; m ^= v11.A;
            a2[i5] = c.Str;
            m += 0;
          }
        }
      }
    }
    return m;
  }
  static async Task R130(int r) { seed = (uint)(130 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a2 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M130(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("130 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M130(ReadOnlySpan<byte> a0, string a1, byte[] a2, C c, int n, int m)
  {
    foreach (var e1 in c.Next.A)
    {
      int v2 = e1;
      {
        ref byte r3 = ref a2[(m) & 15];
        a2 = a2;
        r3 += unchecked((byte)(a2.Length)); m += (int)r3;
      }
      long v4 = ((long)v2 - SL[^1]);
      foreach (var e5 in c.A)
      {
        int v6 = e5;
        m ^= RO[(v2) & 15];
      }
    }
    a2[(n & 0x7fffffff) % (a2.Length | 1)] ^= unchecked((byte)(a0[(m - 1) & 15]));
    n -= 31;
    a2[(m) & 15] = unchecked((byte)(a0[(n) & 15]));
    a2[(m) & 15] = unchecked((byte)(((m <= m) ? (int)a1[(m) & 15] : a2[(m) & 15])));
    try
    {
      Mix(c);
    }
    catch (Exception)
    {
      a2[(m) & 15] = unchecked((byte)((a2[(m) & 15] | (int)SL[SL.Length - 1 - (m & 7)])));
      if (((n + m) ^ 2) < a1[(m) & 15])
      {
        for (int i7 = (n & 15) - 1; i7 >= 0; i7--)
        {
          a2[3] ^= unchecked((byte)(c.D.Length));
          int v8 = c.A[(m) & 15];
        }
      }
      else
      {
        c.A = SA;
      }
    }
    return m;
  }
  static async Task R131(int r) { seed = (uint)(131 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x % 3 == 0 ? null : (object)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M131(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("131 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M131(int[] a0, object[] a1, C c, int n, int m)
  {
    for (int i1 = 0, u1 = SA.Length; i1 < u1; i1++)
    {
      long v2 = ((long)a1.Length + SL[i1]);
      a0[i1] = (n + (int)unchecked((ushort)(m)));
      a0[i1] = c.Str[i1];
      for (int i3 = 2; i3 < a1.Length; i3 += 1)
      {
        m += c.Next.A[i3];
        a0[(i3 * 2) & 15] = (int)v2;
        for (int i4 = 1; i4 < Math.Min(a0.Length, n); i4 += 1)
        {
          a1 = a1;
          n = m;
          n -= i1;
        }
        c.Next.F++;
      }
    }
    foreach (var e5 in c.Str)
    {
      int v6 = e5;
      if ((uint)m < (uint)a0.Length) return m + v6;
      c.Next.F++;
    }
    return m;
  }
  static async Task R132(int r) { seed = (uint)(132 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => Mk(r, y => y + x)); var a1 = Mk(r, x => x / 4.0); var a2 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M132(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("132 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M132(int[][] a0, double[] a1, string[] a2, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a2.Length; i1 += 1)
    {
      foreach (var e2 in a2)
      {
        a0[3][i1] = H1(a2.Length);
        for (int i3 = 1; i3 < (n & 15); i3 += 2)
        {
          a0[0][i1] = (a0[(i3 - 1) & 15].Length | a0[a0.Length - 1 - i1].Length);
        }
        RO[i1] ^= m;
      }
      try
      {
        for (int i4 = 0, u4 = RO.Length; i4 < u4; i4++)
        {
          a1[i1] = (int)unchecked((sbyte)(c.By[c.By.Length - 1 - i4]));
        }
        if (((RO != null) ? (int)m : (i1 - n)) > c.Next.A.Length) a0 = a0;
      }
      catch (DivideByZeroException)
      {
        n = (int)unchecked((short)(a2.Length));
      }
      finally
      {
        a0[i1][(n) & 15] ^= (int)c.B[(i1 & 7)].B;
      }
      for (int i5 = 0; i5 < (n & 15); i5 += 1)
      {
        m += c.F;
        c.B[c.B.Length - 1 - i5].B = (SL[i5] * (long)i1);
        for (int i6 = 0, u6 = Math.Min(n, 15); i6 < u6; i6++)
        {
          int[][] v7 = a0;
          m += m;
          {
            ref double r8 = ref a1[(m) & 15];
            r8 += a0[i1][(m) & 15]; m += (int)r8;
          }
          m ^= 100;
        }
        a1[(i5 & 0x7fffffff) % (a1.Length | 1)] = a0.Length;
      }
      for (int i9 = 0; i9 < a0.Length + 1; i9 += 1)
      {
        if (a0[(n) & 15][(i1 - 1) & 15] < a0[(i9 + i9) & 15].Length) return m + (int)unchecked((sbyte)(c.Next.F));
      }
    }
    for (int i10 = 0; i10 < Math.Min(n, 14); i10 += 1)
    {
      if ((uint)i10 < (uint)a1.Length) continue;
      for (int i11 = 0; i11 < (m & 7); i11 += 1)
      {
        a1 = c.D;
        for (int i12 = 0; i12 < a0.Length; i12 += 1)
        {
          m ^= i12;
          if (a0[i11][(m) & 15] >= a0[1][i12]) a2 = a2;
          a0[(n & 0x7fffffff) % (a0.Length | 1)][i11] = i11;
          int v13 = i10;
        }
        for (int i14 = 2; i14 < a2.Length - 1; i14 += 1)
        {
          c = c.Next;
          a1[a1.Length - 1 - i14] = i10;
          m += ((c.B[(int)((uint)i10 / 2) & 15].C + (n << 8)) ^ a1.Length);
        }
      }
      if (a2 == null)
      {
        n += RO[i10];
      }
    }
    return m;
  }
  static async Task R133(int r) { seed = (uint)(133 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a2 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M133(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("133 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M133(ushort[] a0, object[] a1, S[] a2, C c, int n, int m)
  {
    int i1 = -1; while (++i1 < a1.Length - 1)
    {
      if (SA == null) break;
    }
    for (int i2 = 1; i2 < (m & 7); i2 += 1)
    {
      foreach (var e3 in c.D)
      {
        for (int i4 = 0, u4 = a0.Length; i4 < u4; i4++)
        {
          m += SA.Length;
          m += a2[i2].C;
          if (a0 == null) a2 = a2;
        }
      }
      {
        ref S r5 = ref a2[(n * 2) & 15];
        a2 = a2;
        r5.B += (int)unchecked((short)((m | m))); m += (int)r5.B;
      }
    }
    a0[(m) & 15] -= unchecked((ushort)(31));
    S[] v6 = a2;
    v6[(m & 7)].C = unchecked((byte)(a0[(m) & 15]));
    a2[(n) & 15].B = a2[(n) & 15].B;
    return m;
  }
  static async Task R134(int r) { seed = (uint)(134 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x * 3L); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M134(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("134 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M134(long[] a0, short[] a1, Span<int> a2, C c, int n, int m)
  {
    for (int i1 = 0, u1 = (m & 7); i1 < u1; i1++)
    {
      c.B[i1].A = a2.Length;
      Mix(c);
      int v2 = ((c.Next.F != 7) ? (int)H1((i1 >> 7)) : c.D.Length);
    }
    foreach (var e3 in c.Str)
    {
      int v4 = e3;
      RO[(v4) & 15] = 1;
    }
    for (int i5 = 0; i5 < c.Next.A.Length; i5 += 1)
    {
      short[] v6 = a1;
      if (v6 != null)
      {
        {
          ref long r7 = ref a0[(i5 & 7)];
          r7 += SI; m += (int)r7;
        }
        Mix(c);
      }
      a2 = a2;
      short[] v8 = a1;
    }
    return m;
  }
  static async Task R135(int r) { seed = (uint)(135 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M135(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("135 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M135(Span<int> a0, S[] a1, C c, int n, int m)
  {
    for (int i1 = (m & 7) - 1; i1 >= 0; i1--)
    {
      int v2 = (int)unchecked((ushort)(((i1 % (i1 | 1)) + a1[i1].A)));
    }
    try
    {
      c.Next.A[(n + 1) & 15] ^= (a0[(n) & 15] + a1[(n) & 15].C);
    }
    catch (NullReferenceException)
    {
      try
      {
        a1 = a1;
        a1[(n & 7)].C ^= unchecked((byte)((100 % (((n <= m) ? (int)m : n) | 1))));
        m += m;
      }
      catch (DivideByZeroException)
      {
        foreach (var e3 in SA)
        {
          int v4 = e3;
          SA[(m) & 15] = c.Next.A.Length;
        }
        c.B[0].B = (long)(m + m);
      }
    }
    n += a1[(n + m) & 15].A;
    m += (a0[(n) & 15] + a0[(m) & 15]);
    SI = n;
    a0[(n & 0x7fffffff) % (a0.Length | 1)] = a0[m];
    S v5 = c.B[(m) & 15]; v5.A += (n / ((n + m) | 1)); c.B[(m + 1) & 15] = v5; m ^= v5.A;
    RO[(n) & 15] = m;
    for (int i6 = 1; i6 < Math.Min(a0.Length, n); i6 += 2)
    {
      int v7 = m;
    }
    try
    {
      a0[(n & 0x7fffffff) % (a0.Length | 1)] = H2(SA[(n & 7)]);
      a0[(m) & 15] = a1.Length;
      for (int i8 = 1; i8 < Math.Min(RO.Length, n); i8 += 1)
      {
        m ^= a0[i8];
        m += (int)(long)(int)unchecked((byte)(m));
      }
    }
    catch (IndexOutOfRangeException)
    {
      m += c.By[(m) & 15];
    }
    return m;
  }
  static async Task R136(int r) { seed = (uint)(136 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a1 = Mk(r, x => x); var a2 = Mk(r, x => x % 3 == 0 ? null : (object)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M136(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("136 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M136(string[] a0, int[] a1, object[] a2, C c, int n, int m)
  {
    for (int i1 = 0, u1 = c.B.Length; i1 < u1; i1++)
    {
      if (H1((i1 + n)) > (c.A[(i1 & 7)] % ((m & i1) | 1)))
      {
        for (int i2 = 2; i2 < a2.Length; i2 += 2)
        {
          int v3 = 2;
          for (int i4 = (n & 15) - 1; i4 >= 0; i4--)
          {
            m += c.Next.F;
          }
        }
      }
      else
      {
        a1[i1] += SI;
        m -= a2.Length;
      }
    }
    for (int i5 = 0, u5 = c.Next.A.Length; i5 < u5; i5++)
    {
      int v6 = n;
    }
    return m;
  }
  static async Task R137(int r) { seed = (uint)(137 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x * 3L); var a2 = Mk(r, x => (short)x); var a3 = Mk(r, x => x); var a4 = Mk(r, x => x / 4.0); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M137(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("137 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M137(Span<int> a0, long[] a1, short[] a2, int[] a3, double[] a4, C c, int n, int m)
  {
    for (int i1 = a2.Length - 1; i1 >= 0; i1--)
    {
      for (int i2 = 0; i2 < c.D.Length; i2 += 1)
      {
        a4[i1] += ((i2 != n) ? (int)H2(i1) : (m & m));
        a0 = a0;
        for (int i3 = 1; i3 < Math.Min(n, 15); i3 += 3)
        {
          m += c.F;
          m += (int)a1[(n) & 15];
          a2[i2] = unchecked((short)(a2.Length));
        }
      }
    }
    int i4 = -1; while (++i4 < (m & 7))
    {
      for (int i5 = 0, u5 = a4.Length; i5 < u5; i5++)
      {
        int v6 = i4;
        int v7 = (m + i5);
        a0[i4 - 1] = a3[i4];
      }
    }
    for (int i8 = 0, u8 = (n & 15); i8 < u8; i8++)
    {
      a4[i8] = (SA[i8] << 16);
      a4[i8] += c.Str[(int)((uint)n / 2) & 15];
    }
    n ^= H1(c.By[(m) & 15]);
    a0[(n + 1) & 15] = 255;
    if (a3[(n) & 15] != a0[(m) & 15])
    {
      a1[(n - 1) & 15] = c.B[(n) & 15].B;
      a4 = new double[16];
    }
    else
    {
      a2 = a2;
    }
    return m;
  }
  static async Task R138(int r) { seed = (uint)(138 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a1 = Mk(r, x => x % 3 == 0 ? null : (object)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M138(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("138 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M138(C[] a0, object[] a1, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < a0.Length - 1 - 1)
    {
      a0[i1].F += (int)unchecked((byte)(SA[i1]));
      for (int i2 = 0, u2 = Math.Min(n, 14); i2 < u2; i2++)
      {
        int v3 = c.By[i2];
        if (100 > (0 & a1.Length)) return m + (a0[i1].F % (a0[i1].F | 1));
        v3 ^= H1(100);
        int v4 = a0[i2].F;
      }
    }
    for (int i5 = 0; i5 < Math.Min(n, 15); i5 += 2)
    {
      int i6 = -1; while (++i6 < a0.Length)
      {
        for (int i7 = 2; i7 < a1.Length; i7 += 1)
        {
          object[] v8 = a1;
          v8 = new object[m & 7];
          m += i6;
          c.By[i5] = unchecked((byte)(a1.Length));
        }
        if (a1[(m) & 15] != null) m += 3;
        int i9 = -1; while (++i9 < Math.Min(n, 15))
        {
          m += a0[i6].F;
          RO[i9] += c.By[i5];
        }
        c = c.Next;
      }
      a0 = a0;
      n ^= n;
    }
    int[] v10 = SA;
    n += RO.Length;
    for (int i11 = 0, u11 = Math.Min(n, 15); i11 < u11; i11++)
    {
      a0[(m) & 15].F -= (int)((long)n - (long)i11);
      {
        ref int r12 = ref RO[i11];
        r12 += c.Str[i11]; m += (int)r12;
      }
    }
    n = (int)unchecked((ushort)(c.By[(n) & 15]));
    foreach (var e13 in SA)
    {
      int v14 = e13;
      long v15 = ((SL[(n) & 15] * SL[(v14) & 15]) + c.B[(v14 * 2) & 15].B);
    }
    n += SI;
    a0 = a0;
    return m;
  }
  static async Task R139(int r) { seed = (uint)(139 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x / 4.0); var a1 = Mk(r, x => x); var a2 = Mk(r, x => Mk(r, y => y + x)); var a3 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M139(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("139 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M139(double[] a0, Span<int> a1, int[][] a2, byte[] a3, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a3.Length + 1; i1 += 1)
    {
      for (int i2 = 0; i2 < (n & 15); i2 += 2)
      {
        {
          ref byte r3 = ref a3[i1];
          r3 += unchecked((byte)((int)unchecked((ushort)(a1[(i2 * 2) & 15])))); m += (int)r3;
        }
      }
      n += n;
      if (a3 == null)
      {
        a3 = new byte[16];
        a1[i1] = a3[i1];
      }
    }
    for (int i4 = 0; i4 < Math.Min(n, 15); i4 += 1)
    {
      for (int i5 = 0; i5 < (m & 7); i5 += 1)
      {
        long v6 = (c.B[i5].B ^ (SL[i5] - c.B[i5].B));
        c.Next.F++;
      }
      long v7 = c.B[i4].B;
      m += (int)unchecked((sbyte)(a1[i4]));
    }
    try
    {
      foreach (var e8 in a0)
      {
        long[] v9 = SL;
      }
      for (int i10 = 0; i10 < Math.Min(n, 14); i10 += 1)
      {
        for (int i11 = 0; i11 < a3.Length; i11 += 3)
        {
          a0[a0.Length - 1 - i10] = c.Str[i10];
          SI = a3[(i11 - 1) & 15];
          for (int i12 = 0; i12 < SL.Length; i12 += 1)
          {
            n = a3[2];
            RO[i12] += i11;
            byte[] v13 = a3;
          }
          for (int i14 = 0; i14 < Math.Min(n, 15); i14 += 2)
          {
            m ^= i10;
            m += (c.A[(m) & 15] | SI);
            S v15 = c.B[c.B.Length - 1 - i14]; v15.A += c.B[i10].A; c.B[(n) & 15] = v15; m ^= v15.A;
          }
        }
        for (int i16 = 0; i16 < Math.Min(n, 14); i16 += 1)
        {
          if (a2.Length > m)
          {
            m += m;
          }
          if (a3[(n) & 15] > 100)
          {
            a0[i10] = a3.Length;
            byte[] v17 = c.By;
          }
          else
          {
            c = c.Next;
            a1 = a1;
          }
          if (i16 >= c.F) a0 = null;
        }
        m ^= H1(n);
        SA[(i10 & 7)] -= a3[i10];
      }
    }
    catch (Exception)
    {
      for (int i18 = 1; i18 < c.B.Length; i18 += 2)
      {
        m += ((int)unchecked((ushort)(n)) - a3.Length);
        for (int i19 = 1; i19 < (m & 7); i19 += 1)
        {
          n -= ((c.Next.F >= c.Next.A.Length) ? (int)(0 ^ (m << 15)) : a1[i19]);
          S v20 = c.B[i19]; v20.A += (int)c.B[i19].B; c.B[i19] = v20; m ^= v20.A;
          int v21 = a0.Length;
        }
        for (int i22 = 2; i22 < Math.Min(n, 15); i22 += 3)
        {
          for (int i23 = 2; i23 < c.B.Length; i23 += 1)
          {
            m ^= (c.Next.F - a3[i22]);
            if (RO == null) break;
          }
          int i24 = -1; while (++i24 < a2.Length + 1)
          {
            m += a0.Length;
            a3[i22] = unchecked((byte)((int)c.B[(i22 - 1) & 15].B));
          }
        }
        if (a1[(m) & 15] >= SI) a3 = c.By;
      }
    }
    finally
    {
      byte[] v25 = a3;
    }
    return m;
  }
  static async Task R140(int r) { seed = (uint)(140 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a2 = Mk(r, x => (ushort)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M140(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("140 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M140(int[] a0, string a1, ushort[] a2, C c, int n, int m)
  {
    for (int i1 = 0; i1 < Math.Min(a1.Length, n); i1 += 1)
    {
      c.B[i1].B = ((long)n * SL[i1]);
      n = c.F;
      a2[i1] = unchecked((ushort)((-1 % ((int)unchecked((ushort)(i1)) | 1))));
    }
    try
    {
      foreach (var e2 in a1)
      {
        int v3 = e2;
        for (int i4 = a2.Length - 1; i4 >= 0; i4--)
        {
          long v5 = (c.B[(i4 + 1) & 15].B ^ c.B[i4].B);
        }
      }
    }
    finally
    {
      if ((int)c.B[(n) & 15].B < n) a2 = null;
      for (int i6 = 0; i6 < Math.Min(n, 15); i6 += 2)
      {
        a1 = c.Str;
      }
    }
    int i7 = -1; while (++i7 < a1.Length)
    {
      a2[i7 + 1] = unchecked((ushort)(c.B[(i7 + 1) & 15].A));
    }
    long v8 = c.B[(m & 7)].B;
    if (n >= (int)SL[^1]) return m + (int)v8;
    for (int i9 = 1; i9 < a0.Length; i9 += 1)
    {
      for (int i10 = 0; i10 < a2.Length; i10 += 3)
      {
        for (int i11 = Math.Min(n, 15) - 1; i11 >= 0; i11--)
        {
          c.F = (i10 >> 12);
          m += (a0.Length % ((int)unchecked((byte)((n ^ i9))) | 1));
        }
        m += ((int)v8 ^ a1[i10]);
        a0[i10] -= a0[i9];
      }
      for (int i12 = 1; i12 < a2.Length - 1; i12 += 1)
      {
        n += (a0.Length | a0[i9]);
        int[] v13 = c.Next.A;
        foreach (var e14 in SA)
        {
          int v15 = e14;
          m ^= (int)unchecked((byte)((a0[i12] / (SA.Length | 1))));
        }
        c.A[(i12 & 7)] = c.Next.A[i12];
      }
    }
    if (a0[(m - 1) & 15] != m) a2 = a2;
    for (int i16 = Math.Min(n, 15) - 1; i16 >= 0; i16--)
    {
      a0[i16] += a1[i16];
      for (int i17 = 0; i17 < c.A.Length; i17 += 1)
      {
        c.Next.A[i17] = ((n % (m | 1)) % (a2[i17] | 1));
        try
        {
          c.A[i16] ^= a0.Length;
        }
        catch (Exception)
        {
          try
          {
            m = a1[(i16 & 0x7fffffff) % (a1.Length | 1)];
            {
              ref double r18 = ref c.D[i16];
              r18 += H1(a1[(n) & 15]); m += (int)r18;
            }
            if ((SI <= a1[a1.Length - 1 - i16] || (i17 / (i17 | 1)) < a1[(i17 * 2) & 15])) break;
          }
          catch (DivideByZeroException)
          {
            {
              ref int r19 = ref c.A[c.A.Length - 1 - i16];
              r19 += (c.Next.F >> 33); m += (int)r19;
            }
            c.A[(n + i16) & 15] = c.Next.F;
          }
          finally
          {
            long v20 = (v8 + SL[i16]);
            m += a0[i16];
          }
        }
      }
      a1 = c.Str;
    }
    return m;
  }
  static async Task R141(int r) { seed = (uint)(141 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a1 = Mk(r, x => x * 3L); var a2 = Mk(r, x => (ushort)x); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M141(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("141 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M141(object[] a0, long[] a1, ushort[] a2, int[] a3, C c, int n, int m)
  {
    for (int i1 = 0, u1 = Math.Min(a0.Length, n); i1 < u1; i1++)
    {
      {
        ref int r2 = ref a3[i1];
        a3 = a3;
        r2 += c.Str[i1]; m += (int)r2;
      }
      n -= a2[i1];
    }
    foreach (var e3 in a0)
    {
      a1[(m) & 15] -= (long)a2.Length;
      m = a3[(n) & 15];
      m += c.Next.F;
    }
    S v4 = c.B[(n + m) & 15]; v4.A += a3[(n) & 15]; c.B[(n) & 15] = v4; m ^= v4.A;
    if (100 < (a1.Length ^ H1(n)))
    {
      a1[(n) & 15] -= SL[(m) & 15];
      int v5 = H2((n + a3[(m * 2) & 15]));
    }
    for (int i6 = 0; i6 < SL.Length; i6 += 1)
    {
      try
      {
        int v7 = c.Next.A.Length;
      }
      catch (IndexOutOfRangeException)
      {
        n -= SI;
        for (int i8 = 0; i8 < a2.Length - 1; i8 += 1)
        {
          for (int i9 = 0, u9 = Math.Min(a0.Length, n); i9 < u9; i9++)
          {
            if (c.By[i8] <= m) continue;
            {
              ref double r10 = ref c.D[i9 - 1];
              r10 += a2[i6]; m += (int)r10;
            }
            m += (int)a1[a1.Length - 1 - i8];
            m += H1((int)unchecked((short)((i9 + i9))));
          }
          S v11 = c.B[i6 + 1]; v11.A += a3[(i8 + 1) & 15]; c.B[^2] = v11; m ^= v11.A;
          {
            ref int r12 = ref a3[(i6 + 1) & 15];
            r12 += (i8 >> 14); m += (int)r12;
          }
        }
      }
      {
        ref int r13 = ref a3[(i6 * 2) & 15];
        a3 = a3;
        r13 += ((m ^ i6) & a2[(i6 * 2) & 15]); m += (int)r13;
      }
    }
    a0 = a0;
    return m;
  }
  static async Task R142(int r) { seed = (uint)(142 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => (short)x); var a2 = Mk(r, x => (sbyte)x); var a3 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M142(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("142 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M142(ushort[] a0, short[] a1, sbyte[] a2, C[] a3, C c, int n, int m)
  {
    foreach (var e1 in a1)
    {
      int v2 = e1;
      for (int i3 = 0, u3 = (m & 7); i3 < u3; i3++)
      {
        int v4 = n;
        {
          ref int r5 = ref c.Next.A[(v4) & 15];
          r5 += c.A[(i3 * 2) & 15]; m += (int)r5;
        }
        n = n;
        foreach (var e6 in a0)
        {
          int v7 = e6;
          int v8 = (a1[i3] & (int)unchecked((sbyte)((v2 >> 2))));
          Mix(c);
          m += (a2[(i3 - 1) & 15] & (c.Str[(m) & 15] ^ ((c.Next.A == null) ? (int)i3 : v7)));
        }
      }
      if ((int)unchecked((sbyte)(a0.Length)) >= 3) return m + a3[(n) & 15].F;
    }
    for (int i9 = (n & 15) - 1; i9 >= 0; i9--)
    {
      for (int i10 = 0; i10 < (n & 15); i10 += 1)
      {
        c.B[(int)((uint)i10 / 2) & 15].A = 0;
        n += a1[i10];
      }
      int[] v11 = c.Next.A;
      a1[(i9 * 2) & 15] = unchecked((short)(((m == i9) ? (int)a0[(n - 1) & 15] : (i9 * i9))));
      if (c.Str[i9] < 2)
      {
        int i12 = 0; while (i12++ < a1.Length)
        {
          for (int i13 = 2; i13 < Math.Min(n, 15); i13 += 1)
          {
            n ^= (a1[(m - 1) & 15] & (n + 3));
            if (a1[i12] > n) continue;
            n ^= v11[(i9 + i13) & 15];
          }
          for (int i14 = 0, u14 = (n & 15); i14 < u14; i14++)
          {
            m += (SA[(n) & 15] << 23);
            n -= c.Next.A[(n) & 15];
            n ^= ((a1[a1.Length - 1 - i12] < 0) ? (int)7 : m);
            m += c.Next.F;
          }
          a3[(n) & 15].F -= v11[i12];
        }
        v11[(i9 & 0x7fffffff) % (v11.Length | 1)] = c.F;
      }
      else
      {
        short[] v15 = a1;
      }
    }
    return m;
  }
  static async Task R143(int r) { seed = (uint)(143 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a2 = Mk(r, x => (sbyte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M143(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("143 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M143(byte[] a0, C[] a1, sbyte[] a2, C c, int n, int m)
  {
    foreach (var e1 in a1)
    {
      if (a2.Length >= a0[(n) & 15])
      {
        n = (int)SL[(n - 1) & 15];
      }
    }
    {
      ref byte r2 = ref a0[(n) & 15];
      a0 = a0;
      r2 += unchecked((byte)(((m | n) << 33))); m += (int)r2;
    }
    for (int i3 = 1; i3 < a2.Length; i3 += 1)
    {
      int v4 = m;
    }
    RO[(m) & 15] -= n;
    a2[(m) & 15] = unchecked((sbyte)(a1[(n) & 15].F));
    if (a2.Length >= ((n != m) ? (int)(m + m) : m)) return m + RO[(m) & 15];
    for (int i5 = 0, u5 = c.Str.Length; i5 < u5; i5++)
    {
      if (a1.Length <= a0.Length) a0 = a0;
    }
    RO[(n) & 15] ^= (int)unchecked((sbyte)(n));
    return m;
  }
  static async Task R144(int r) { seed = (uint)(144 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M144(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("144 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M144(sbyte[] a0, int[] a1, C c, int n, int m)
  {
    for (int i1 = 0, u1 = Math.Min(n, 14); i1 < u1; i1++)
    {
      foreach (var e2 in a0)
      {
        int v3 = e2;
        SI = n;
      }
      if (a1[a1.Length - 1 - i1] == m) return m + a1.Length;
      int i4 = -1; while (++i4 < RO.Length - 1)
      {
        a1 = a1;
      }
      a1[i1] = c.B[i1].A;
    }
    for (int i5 = 0, u5 = (m & 7); i5 < u5; i5++)
    {
      for (int i6 = 0; i6 < Math.Min(n, 15); i6 += 1)
      {
        a1[a1.Length - 1 - i5] = c.By[(i6 * 2) & 15];
        try
        {
          {
            ref int r7 = ref a1[i6];
            r7 += a0[(n) & 15]; m += (int)r7;
          }
          a1[(i6 * 2) & 15] = a1.Length;
        }
        catch (DivideByZeroException)
        {
          a0[(n) & 15] += unchecked((sbyte)(c.B[(n) & 15].A));
          foreach (var e8 in a1)
          {
            int v9 = e8;
            c.A[i6] = ((int)(long)i6 * SI);
          }
        }
        finally
        {
          int i10 = 0; while (i10++ < a0.Length - 1)
          {
            m += a0[i10];
            m += -1;
          }
        }
        if (((int)unchecked((ushort)(m)) | a1[i5]) > a0[a0.Length - 1 - i6]) continue;
        c.A = SA;
      }
      for (int i11 = 0, u11 = Math.Min(a1.Length, n); i11 < u11; i11++)
      {
        a0[i5] = unchecked((sbyte)((RO[i5] % ((m / (m | 1)) | 1))));
      }
      S v12 = c.B[i5]; v12.A += a0[a0.Length - 1 - (n & 7)]; c.B[i5] = v12; m ^= v12.A;
      for (int i13 = a1.Length - 1; i13 >= 0; i13--)
      {
        foreach (var e14 in a1)
        {
          int v15 = e14;
          if (c.B.Length >= (c.F / (a1.Length | 1))) return m + m;
        }
        int[] v16 = c.A;
        for (int i17 = 1; i17 < (n & 15); i17 += 1)
        {
          c.A[(n) & 15] = (int)c.B[(i5 & 0x7fffffff) % (c.B.Length | 1)].B;
          if (a0[(n) & 15] > SA[i5]) break;
          if (i5 >= c.Next.F)
          {
            a1[i5] += v16[(i13 * 2) & 15];
          }
        }
        a0[(i13 & 7)] -= unchecked((sbyte)(n));
      }
    }
    return m;
  }
  static async Task R145(int r) { seed = (uint)(145 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x * 3L); var a1 = Mk(r, x => x); var a2 = Mk(r, x => x % 3 == 0 ? null : (object)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M145(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("145 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M145(long[] a0, int[] a1, object[] a2, C c, int n, int m)
  {
    for (int i1 = 0; i1 < Math.Min(a0.Length, n); i1 += 1)
    {
      a2[a2.Length - 1 - (n & 7)] = null;
      try
      {
        int[] v2 = a1;
        try
        {
          a0[i1] = ((long)n * (long)i1);
          a0[(i1 + i1) & 15] = ((a0[(n) & 15] - a0[a0.Length - 1 - i1]) * ((long)m + a0[(i1 & 0x7fffffff) % (a0.Length | 1)]));
          int[] v3 = a1;
        }
        finally
        {
          if (c.D[i1] >= 1.5)
          {
            {
              ref long r4 = ref a0[i1];
              r4 += (int)unchecked((byte)((i1 | n))); m += (int)r4;
            }
          }
          if (n <= RO[(m + 1) & 15])
          {
            int v5 = (a1[i1] + a1[(n + m) & 15]);
            v2 = new int[16];
          }
        }
      }
      catch (DivideByZeroException)
      {
        if ((int)c.B[i1].B <= a1.Length) a2 = a2;
      }
      m = H1(((i1 ^ n) - (int)unchecked((byte)(i1))));
    }
    int i6 = 0; while (i6++ < SL.Length - 1)
    {
      a0[(m) & 15] = c.B[i6].B;
      m += n;
      int i7 = -1; while (++i7 < (m & 7))
      {
        for (int i8 = a0.Length - 1 - 1; i8 >= 0; i8--)
        {
          m ^= H2(a1[(i6 & 0x7fffffff) % (a1.Length | 1)]);
          try
          {
            if (a1[i7] < a1[i7]) return m + (int)unchecked((ushort)(n));
          }
          catch (Exception)
          {
            if (a2[(i8 + 1) & 15] != null) m += 3;
          }
          m += i6;
        }
        for (int i9 = (m & 7) - 1; i9 >= 0; i9--)
        {
          object[] v10 = a2;
          if (((i7 < n) ? (int)(i6 >> 19) : i6) < (a1[i6 + 1] << 20)) break;
          int[] v11 = a1;
        }
        a1[a1.Length - 1 - i7] -= (int)unchecked((short)(i6));
      }
      a0[(m & 7)] = ((long)n ^ a0[i6]);
    }
    return m;
  }
  static async Task R146(int r) { seed = (uint)(146 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a1 = Mk(r, x => (uint)x * 4000); var a2 = Mk(r, x => x / 4.0); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M146(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("146 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M146(C[] a0, uint[] a1, double[] a2, C c, int n, int m)
  {
    foreach (var e1 in a1)
    {
      a2[(m) & 15] += (int)SL[SL.Length - 1 - (m & 7)];
      try
      {
        try
        {
          m = a1.Length;
          for (int i2 = 0; i2 < Math.Min(n, 15); i2 += 1)
          {
            string v3 = c.Str;
            m -= v3[(n) & 15];
            v3 = v3;
            S v4 = c.B[(n) & 15]; v4.A += v3[i2]; c.B[(i2 & 7)] = v4; m ^= v4.A;
          }
        }
        catch (DivideByZeroException)
        {
          for (int i5 = 1; i5 < RO.Length; i5 += 1)
          {
            c.A = SA;
            a2[i5] = i5;
            m += (((uint)i5 < (uint)a2.Length) ? (int)SI : RO[i5]);
          }
          m += (int)a1[(m) & 15];
        }
        finally
        {
          int i6 = 0; while (i6++ < (m & 7) - 1)
          {
            m += 2;
          }
        }
        n = (a0[(n) & 15].F >> 26);
      }
      catch (DivideByZeroException)
      {
        c.D[^2] += c.Next.A[(m) & 15];
        c.F = ((n / (n | 1)) + a0[(m - 1) & 15].F);
      }
    }
    foreach (var e7 in a1)
    {
      for (int i8 = 0; i8 < a2.Length; i8 += 1)
      {
        try
        {
          for (int i9 = 0, u9 = a0.Length - 1; i9 < u9; i9++)
          {
            a1 = a1;
            if (255 != m) break;
            SA[i8] = a0[(n) & 15].F;
            m += 100;
          }
          a1[i8] += unchecked((uint)((100 * SI)));
          n -= 255;
        }
        catch (IndexOutOfRangeException)
        {
          S v10 = c.B[i8]; v10.A += a0[i8].F; c.B[i8] = v10; m ^= v10.A;
        }
        n ^= (a0[(n) & 15].F / (m | 1));
        a0 = a0;
      }
      try
      {
        int i11 = 0; while (i11++ < Math.Min(n, 15) - 1)
        {
          {
            ref double r12 = ref a2[a2.Length - 1 - (n & 7)];
            a2 = a2;
            r12 += a0[(n) & 15].F; m += (int)r12;
          }
        }
        n -= (int)unchecked((short)(((n != n) ? (int)n : n)));
        for (int i13 = 0; i13 < (m & 7); i13 += 3)
        {
          for (int i14 = 0, u14 = (n & 15); i14 < u14; i14++)
          {
            m += 3;
            n ^= c.Str[i14];
          }
          a2[(n) & 15] += n;
          for (int i15 = 2; i15 < Math.Min(n, 15); i15 += 3)
          {
            {
              ref double r16 = ref a2[i13];
              r16 += (a2.Length + a0[(m) & 15].F); m += (int)r16;
            }
          }
        }
      }
      catch (DivideByZeroException)
      {
        m ^= ((((a2[(m) & 15] >= 1.5) ? (int)n : m) >> 17) + (int)a1[(m + 1) & 15]);
      }
      c.By[(int)((uint)m / 2) & 15] += unchecked((byte)(m));
    }
    return m;
  }
  static async Task R147(int r) { seed = (uint)(147 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => Mk(r, y => y + x)); var a1 = Mk(r, x => x % 3 == 0 ? null : (object)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M147(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("147 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M147(int[][] a0, object[] a1, C c, int n, int m)
  {
    int i1 = -1; while (++i1 < Math.Min(c.A.Length, n))
    {
      int v2 = a0.Length;
      for (int i3 = 0; i3 < Math.Min(n, 15); i3 += 1)
      {
        SA[i3] ^= ((i1 >> 17) + H2(n));
        int v4 = m;
      }
    }
    for (int i5 = 1; i5 < (m & 7); i5 += 2)
    {
      c.A[i5] += c.Str[(int)((uint)i5 / 2) & 15];
      c.D[i5 + 1] = (c.B.Length ^ c.Next.A[i5]);
      a0[i5][(i5 - 1) & 15] += (int)c.B[i5].B;
      try
      {
        m += -1;
      }
      catch (NullReferenceException)
      {
        a0[i5][i5] = (a0[(i5 + m) & 15].Length / (a0[i5].Length | 1));
        n += a0[i5].Length;
      }
      finally
      {
        int[] v6 = SA;
        n -= (int)unchecked((sbyte)(v6[(i5 & 7)]));
      }
    }
    return m;
  }
  static async Task R148(int r) { seed = (uint)(148 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => (ushort)x); var a2 = Mk(r, x => x % 3 == 0 ? null : (object)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M148(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("148 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M148(int[] a0, ushort[] a1, object[] a2, C c, int n, int m)
  {
    for (int i1 = 0; i1 < Math.Min(n, 14); i1 += 1)
    {
      object[] v2 = a2;
      a1[i1] = unchecked((ushort)(RO[(i1 - 1) & 15]));
    }
    ushort[] v3 = a1;
    v3[(n) & 15] = unchecked((ushort)(c.Next.F));
    for (int i4 = 0, u4 = v3.Length - 1; i4 < u4; i4++)
    {
      v3 = a1;
      if (a1 != null) break;
      for (int i5 = a0.Length - 1; i5 >= 0; i5--)
      {
        for (int i6 = 0; i6 < (m & 7); i6 += 1)
        {
          v3 = v3;
          if ((SA[i6] >> 30) <= a1[(m) & 15])
          {
            c.A = SA;
          }
          else
          {
            m += SL.Length;
          }
          if (c.B[i6].A != -1)
          {
            if (v3[i4] == i4) v3 = a1;
            n += v3[(n) & 15];
          }
          else
          {
            n += i4;
            a1[(n + 1) & 15] += unchecked((ushort)(a0[i4]));
          }
        }
        a1[i4] = unchecked((ushort)(n));
      }
    }
    if ((uint)n < (uint)c.A.Length) return m + (int)((long)n ^ SL[(n) & 15]);
    try
    {
      try
      {
        a0[(m & 7)] -= ((int)c.B[(n) & 15].B >> 22);
      }
      catch (DivideByZeroException)
      {
        m = m;
        if (n < -1) return m + a1[(n) & 15];
      }
      long v7 = (c.B[(n & 0x7fffffff) % (c.B.Length | 1)].B ^ (long)n);
      for (int i8 = a1.Length - 1; i8 >= 0; i8--)
      {
        for (int i9 = Math.Min(RO.Length, n) - 1; i9 >= 0; i9--)
        {
          SA[SA.Length - 1 - i9] += v3[i9];
        }
        {
          ref int r10 = ref a0[a0.Length - 1 - i8];
          r10 += m; m += (int)r10;
        }
        {
          ref int r11 = ref a0[(int)((uint)i8 / 2) & 15];
          r11 += i8; m += (int)r11;
        }
        S v12 = c.B[(m) & 15]; v12.A += i8; c.B[0] = v12; m ^= v12.A;
      }
    }
    catch (DivideByZeroException)
    {
      for (int i13 = 0, u13 = a1.Length - 1; i13 < u13; i13++)
      {
        n += 1;
        try
        {
          try
          {
            m += c.A[(i13 & 7)];
            if (m < (int)unchecked((byte)(H2(n)))) continue;
          }
          catch (NullReferenceException)
          {
            S v14 = c.B[(i13 * 2) & 15]; v14.A += a1[i13]; c.B[i13] = v14; m ^= v14.A;
            S v15 = c.B[(i13 + 1) & 15]; v15.A += c.By[i13]; c.B[i13] = v15; m ^= v15.A;
          }
          finally
          {
            m += a1.Length;
            ushort[] v16 = a1;
          }
          {
            ref int r17 = ref a0[(i13 + 1) & 15];
            r17 += m; m += (int)r17;
          }
          int i18 = -1; while (++i18 < (n & 15))
          {
            m += v3[(n) & 15];
            m += c.Str[i13];
            a0[a0.Length - 1 - i18] ^= i18;
          }
        }
        catch (DivideByZeroException)
        {
          m += v3[i13];
          a0[(i13 & 7)] += v3.Length;
        }
      }
      if (c.D[(m - 1) & 15] >= 1.5) return m + m;
    }
    return m;
  }
  static async Task R149(int r) { seed = (uint)(149 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => Mk(r, y => y + x)); var a2 = Mk(r, x => x); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M149(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("149 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M149(sbyte[] a0, int[][] a1, int[] a2, Span<int> a3, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < (m & 7) - 1)
    {
      for (int i2 = 1; i2 < a3.Length - 1; i2 += 1)
      {
        a0 = a0;
        a3[i1] += ((m < i1) ? (int)(n | n) : i2);
      }
      if (a1[(i1 + 1) & 15].Length >= a3[i1]) return m + a0[(int)((uint)i1 / 2) & 15];
      sbyte[] v3 = a0;
      if (a1.Length > (int)unchecked((sbyte)(c.F)))
      {
        a3[i1] = a0[i1];
      }
    }
    for (int i4 = a2.Length - 1; i4 >= 0; i4--)
    {
      m -= H2(i4);
      if (((uint)i4 < (uint)c.B.Length || (int)(long)n >= a2.Length))
      {
        for (int i5 = 0; i5 < Math.Min(n, 15); i5 += 1)
        {
          m -= i5;
          try
          {
            a3[(n) & 15] ^= a0.Length;
          }
          catch (DivideByZeroException)
          {
            long v6 = c.B[(m - 1) & 15].B;
          }
          a1[(i4 + 1) & 15][i5] += m;
          m = c.Next.F;
        }
      }
      int i7 = 0; while (i7++ < a1.Length - 1)
      {
        for (int i8 = 0; i8 < Math.Min(n, 14); i8 += 1)
        {
          int[][] v9 = a1;
        }
        S[] v10 = c.B;
      }
    }
    if (a0 == null)
    {
      n += a3.Length;
      if (SI < c.Next.F) return m + c.B[(n) & 15].A;
    }
    foreach (var e11 in a3)
    {
      int v12 = e11;
      if (a0.Length <= H2((int)unchecked((ushort)(m))))
      {
        v12 += (255 - (a1[(n) & 15].Length + a2.Length));
      }
      else
      {
        m += a2.Length;
        if (a1 == null) a1 = a1;
      }
    }
    return m;
  }
  static async Task R150(int r) { seed = (uint)(150 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a1 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a2 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M150(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("150 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M150(string[] a0, object[] a1, int[] a2, C c, int n, int m)
  {
    for (int i1 = Math.Min(c.Next.A.Length, n) - 1; i1 >= 0; i1--)
    {
      if (H1(a0.Length) != m)
      {
        a2[i1] -= -1;
        int i2 = 0; while (i2++ < Math.Min(n, 14) - 1)
        {
          m -= a2[(i2 & 7)];
          n += m;
          a2[(i2 + 1) & 15] = a2[(i2 & 7)];
          if (m == i1)
          {
            n = SL.Length;
          }
          else
          {
            S v3 = c.B[(n & 7)]; v3.A += ((i2 >> 33) >> 22); c.B[(n) & 15] = v3; m ^= v3.A;
          }
        }
      }
      n -= c.Next.F;
      c.By[(i1 + 1) & 15] = unchecked((byte)(c.Next.A[(i1 * 2) & 15]));
      n ^= n;
    }
    for (int i4 = 0; i4 < a1.Length; i4 += 1)
    {
      for (int i5 = c.A.Length - 1 - 1; i5 >= 0; i5--)
      {
        for (int i6 = 0, u6 = (m & 7); i6 < u6; i6++)
        {
          m += a2[(int)((uint)i6 / 2) & 15];
          m ^= (c.Next.F / (a2[i5] | 1));
          int v7 = a2[i4];
        }
        foreach (var e8 in a2)
        {
          int v9 = e8;
          c.F = (a2[(i4 & 0x7fffffff) % (a2.Length | 1)] & c.F);
        }
        int[] v10 = a2;
        if (-1 < 0) break;
      }
      int v11 = i4;
    }
    if (7 > a2.Length)
    {
      n = c.Next.F;
      for (int i12 = 0; i12 < Math.Min(n, 15); i12 += 2)
      {
        c.Next.F++;
        for (int i13 = 1; i13 < (m & 7); i13 += 1)
        {
          for (int i14 = c.Next.A.Length - 1; i14 >= 0; i14--)
          {
            if ((int)unchecked((ushort)(c.B[(n & 0x7fffffff) % (c.B.Length | 1)].A)) >= m) break;
            m += n;
            a2[(i14 + 1) & 15] += a2[(i12 + m) & 15];
          }
        }
        a2[(m) & 15] ^= ((m >= i12) ? (int)a2[i12] : (i12 % (i12 | 1)));
      }
    }
    return m;
  }
  static async Task R151(int r) { seed = (uint)(151 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x); var a2 = Mk(r, x => (byte)x); var a3 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M151(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("151 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M151(int[] a0, Span<int> a1, ReadOnlySpan<byte> a2, byte[] a3, C c, int n, int m)
  {
    foreach (var e1 in a1)
    {
      int v2 = e1;
      a3[1] = unchecked((byte)(v2));
    }
    for (int i3 = 0; i3 < Math.Min(n, 15); i3 += 3)
    {
      SI = (a0[i3] >> 33);
    }
    for (int i4 = 0; i4 < Math.Min(n, 15); i4 += 1)
    {
      m += SL.Length;
    }
    if (a3.Length >= a1[a1.Length - 1 - (m & 7)]) return m + n;
    a3[(n) & 15] = unchecked((byte)(c.B[(m) & 15].A));
    n ^= (int)unchecked((byte)(((n / (m | 1)) - a2[(n) & 15])));
    int v5 = a1[(m) & 15];
    a2 = a2;
    SA[(n + 1) & 15] = a1[(v5) & 15];
    c.A[0] = n;
    a0[(m) & 15] = c.Next.A.Length;
    if (a0 == null) return m + n;
    for (int i6 = 0; i6 < SA.Length - 1; i6 += 1)
    {
      int v7 = a1[i6];
      {
        ref double r8 = ref c.D[i6];
        r8 += a0[i6 + 1]; m += (int)r8;
      }
    }
    m += (v5 - 1);
    n ^= n;
    a3 = a3;
    c.B[0].B = SL[(m * 2) & 15];
    a0[(m) & 15] = n;
    int[] v9 = c.A;
    n -= (int)unchecked((byte)(a1.Length));
    S v10 = c.B[(v5 & 7)]; v10.A += c.Next.A[(m) & 15]; c.B[(v5) & 15] = v10; m ^= v10.A;
    return m;
  }
  static async Task R152(int r) { seed = (uint)(152 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a2 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M152(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("152 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M152(int[] a0, C[] a1, string[] a2, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < Math.Min(a2.Length, n) - 1)
    {
      m += c.Next.F;
      for (int i2 = (m & 7) - 1; i2 >= 0; i2--)
      {
        int i3 = -1; while (++i3 < (n & 15))
        {
          a1[(i2 & 7)].F = a1[(i3 - 1) & 15].F;
          m += a1[(n) & 15].F;
          c.Next.F++;
        }
        n -= (int)unchecked((short)((((uint)i2 < (uint)a0.Length) ? (int)m : (int)c.B[(m) & 15].B)));
        a2 = a2;
      }
    }
    for (int i4 = 0; i4 < Math.Min(a0.Length, n); i4 += 2)
    {
      int v5 = c.B[(i4 - 1) & 15].A;
      if (c.D.Length <= a0.Length) a2 = a2;
      n += m;
      {
        ref int r6 = ref a0[i4];
        a0 = a0;
        r6 += c.By.Length; m += (int)r6;
      }
    }
    long v7 = SL[(n) & 15];
    c.A = SA;
    for (int i8 = 1; i8 < a1.Length + 1; i8 += 3)
    {
      S v9 = c.B[i8]; v9.A += m; c.B[(m) & 15] = v9; m ^= v9.A;
    }
    if (a1.Length == (a2.Length << 9)) return m + a2.Length;
    if ((a1[(m) & 15].F < m || a1.Length > c.D.Length)) a2 = a2;
    if (c.D.Length == m) a2 = a2;
    int v10 = a0.Length;
    for (int i11 = 0; i11 < Math.Min(n, 14); i11 += 2)
    {
      a1 = new C[16];
    }
    c.D[(n) & 15] += c.A[(m) & 15];
    return m;
  }
  static async Task R153(int r) { seed = (uint)(153 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => Mk(r, y => y + x)); var a2 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M153(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("153 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M153(byte[] a0, int[][] a1, Span<int> a2, C c, int n, int m)
  {
    for (int i1 = 1; i1 < Math.Min(n, 15); i1 += 1)
    {
      for (int i2 = 0; i2 < a2.Length + 1; i2 += 1)
      {
        a1[m + 1][i1] -= 255;
        try
        {
          int[][] v3 = a1;
          {
            ref byte r4 = ref a0[i2];
            r4 += unchecked((byte)(((int)unchecked((byte)(n)) + n))); m += (int)r4;
          }
        }
        catch (NullReferenceException)
        {
          n += (m / (2 | 1));
          int i5 = -1; while (++i5 < a1.Length - 1)
          {
            c.Next.A[2] = a0[i1];
          }
        }
        int i6 = 0; while (i6++ < a0.Length - 1)
        {
          m += 100;
        }
      }
    }
    for (int i7 = (m & 7) - 1; i7 >= 0; i7--)
    {
      a2[(i7 * 2) & 15] ^= (int)SL[i7];
      n -= -1;
      a1 = a1;
      m += a1[(n) & 15][i7];
    }
    int v8 = c.Next.A[n];
    int[] v9 = RO;
    if (a1 == null) return m + m;
    a2 = a2;
    c.Next.F++;
    {
      ref byte r10 = ref a0[(n) & 15];
      a0 = a0;
      r10 += unchecked((byte)(v8)); m += (int)r10;
    }
    a1[a1.Length - 1 - (m & 7)][(m) & 15] += a0.Length;
    int v11 = c.A.Length;
    m -= (a2[(v11) & 15] % (c.B[(int)((uint)v11 / 2) & 15].A | 1));
    a2[(m & 0x7fffffff) % (a2.Length | 1)] ^= (int)unchecked((byte)((n + m)));
    if ((int)unchecked((short)(H1(v11))) == (RO[(v11 & 0x7fffffff) % (RO.Length | 1)] << 9)) return m + m;
    v9[(v8) & 15] ^= 100;
    return m;
  }
  static async Task R154(int r) { seed = (uint)(154 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => Mk(r, y => y + x)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M154(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("154 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M154(sbyte[] a0, int[][] a1, C c, int n, int m)
  {
    for (int i1 = 0, u1 = c.A.Length; i1 < u1; i1++)
    {
      S v2 = c.B[i1]; v2.A += a1[i1].Length; c.B[i1] = v2; m ^= v2.A;
      Mix(c);
      a1[i1][i1] = (int)unchecked((sbyte)(i1));
    }
    int i3 = 0; while (i3++ < Math.Min(SL.Length, n) - 1)
    {
      try
      {
        m ^= i3;
        a1 = a1;
      }
      catch (Exception)
      {
        long v4 = (SL[i3] ^ SL[i3]);
        a0[i3] = unchecked((sbyte)((RO[i3 - 1] & c.Next.A[(i3 & 0x7fffffff) % (c.Next.A.Length | 1)])));
      }
      n += RO[(i3 & 0x7fffffff) % (RO.Length | 1)];
      if ((int)unchecked((byte)(a1[i3][(n) & 15])) > a0[^1]) return m + a1[i3][(i3) & 15];
      a0[i3] ^= unchecked((sbyte)(((i3 < i3) ? (int)a0.Length : a1.Length)));
    }
    int v5 = a0[(n) & 15];
    a0[(n) & 15] -= unchecked((sbyte)(((m / (m | 1)) << 19)));
    c.F = m;
    return m;
  }
  static async Task R155(int r) { seed = (uint)(155 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => x); var a2 = Mk(r, x => Mk(r, y => y + x)); var a3 = Mk(r, x => (sbyte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M155(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("155 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M155(ushort[] a0, int[] a1, int[][] a2, sbyte[] a3, C c, int n, int m)
  {
    foreach (var e1 in a3)
    {
      int v2 = e1;
      if (a0.Length > 0)
      {
        c.Next.A[(m + 1) & 15] -= (a1[(n) & 15] + n);
        int i3 = -1; while (++i3 < Math.Min(n, 14))
        {
          a3[(i3 + m) & 15] = unchecked((sbyte)(c.F));
        }
      }
      else
      {
        if (((m << 20) - a3[a3.Length - 1 - (v2 & 7)]) == a2[(n) & 15].Length) break;
        int v4 = 2;
      }
      foreach (var e5 in a1)
      {
        int v6 = e5;
        foreach (var e7 in c.Str)
        {
          int v8 = e7;
          a3[(v8 * 2) & 15] = unchecked((sbyte)(a1.Length));
          a1[a1.Length - 1 - (n & 7)] = a1[(v8) & 15];
        }
        c.A = a1;
      }
    }
    a3 = a3;
    for (int i9 = 0, u9 = a1.Length; i9 < u9; i9++)
    {
      ushort[] v10 = a0;
      a2 = a2;
      c.A = SA;
    }
    long v11 = SL[(m) & 15];
    {
      ref int r12 = ref a1[(m) & 15];
      a1 = a1;
      r12 += a0.Length; m += (int)r12;
    }
    return m;
  }
  static async Task R156(int r) { seed = (uint)(156 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => Mk(r, y => y + x)); var a2 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M156(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("156 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M156(byte[] a0, int[][] a1, Span<int> a2, C c, int n, int m)
  {
    for (int i1 = 0, u1 = (n & 15); i1 < u1; i1++)
    {
      m += a1[i1][(m + 1) & 15];
      m -= a0[(m) & 15];
      n += H1(a2[i1]);
    }
    foreach (var e2 in a0)
    {
      int v3 = e2;
      a2[(m) & 15] = (int)unchecked((sbyte)(c.Next.F));
      foreach (var e4 in c.By)
      {
        int v5 = e4;
        int i6 = 0; while (i6++ < a1.Length - 1)
        {
          {
            ref byte r7 = ref a0[(i6 + 1) & 15];
            a0 = a0;
            r7 += unchecked((byte)(a2.Length)); m += (int)r7;
          }
          if ((uint)i6 < (uint)a2.Length) break;
          a1[2][i6] += RO[i6];
          m += ((7 | c.Str[(n) & 15]) ^ (a0.Length ^ v3));
        }
        a0[(v5) & 15] += unchecked((byte)(m));
      }
      int i8 = 0; while (i8++ < c.Next.A.Length - 1)
      {
        try
        {
          int[][] v9 = a1;
        }
        catch (Exception)
        {
          foreach (var e10 in a2)
          {
            int v11 = e10;
            long v12 = (SL[i8] * (((long)v11 - c.B[i8].B) + c.B[(n + n) & 15].B));
            m += RO[i8];
          }
          if (c.D[i8] >= 1.5)
          {
            m += (int)c.B[(i8 + v3) & 15].B;
          }
        }
        if (a0[(m) & 15] != m) continue;
        int i13 = 0; while (i13++ < (m & 7) - 1)
        {
          a2[(i8 + 1) & 15] = 7;
        }
      }
    }
    a2 = a2;
    a2[(m) & 15] = ((m < n) ? (int)c.Str[(m) & 15] : a2[(n) & 15]);
    for (int i14 = 0, u14 = a0.Length; i14 < u14; i14++)
    {
      foreach (var e15 in c.A)
      {
        int v16 = e15;
        {
          ref byte r17 = ref a0[(i14 + i14) & 15];
          a0 = a0;
          r17 += unchecked((byte)(a0[i14])); m += (int)r17;
        }
        SA = c.A;
      }
      m += a1[(i14 - 1) & 15].Length;
    }
    return m;
  }
  static async Task R157(int r) { seed = (uint)(157 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => Mk(r, y => y + x)); var a1 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M157(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("157 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M157(int[][] a0, string[] a1, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < Math.Min(a1.Length, n) - 1)
    {
      if (a0 == null) a1 = a1;
      a0[i1][n - 1 - i1] = SI;
      for (int i2 = 0; i2 < a0.Length + 1; i2 += 1)
      {
        m = c.Str[i1];
        if (a1[i2] != null) m += 3;
        a0 = a0;
        {
          ref int r3 = ref RO[(n) & 15];
          r3 += a0.Length; m += (int)r3;
        }
      }
      m += i1;
    }
    for (int i4 = 1; i4 < a1.Length; i4 += 1)
    {
      a0 = a0;
      c.F = (int)SL[(n + 1) & 15];
    }
    int[] v5 = RO;
    {
      ref int r6 = ref RO[RO.Length - 1 - (m & 7)];
      r6 += c.B[(m + 1) & 15].A; m += (int)r6;
    }
    int[] v7 = v5;
    c.By[(n + 1) & 15] = unchecked((byte)(n));
    v7[(m) & 15] ^= (m % (n | 1));
    if ((v7 != null || v7[(m) & 15] != n))
    {
      if ((a0[n + 1].Length + c.Str[c.Str.Length - 1 - (n & 7)]) <= c.By[(n) & 15]) a0 = null;
      S v8 = c.B[(n) & 15]; v8.A += a0[(m) & 15].Length; c.B[(n) & 15] = v8; m ^= v8.A;
    }
    {
      ref int r9 = ref c.A[c.A.Length - 1 - (m & 7)];
      r9 += m; m += (int)r9;
    }
    for (int i10 = 0; i10 < Math.Min(c.B.Length, n); i10 += 3)
    {
      c.A = v5;
      c.D[(m) & 15] += i10;
    }
    if (a0.Length == (3 + (int)unchecked((ushort)(m)))) a0 = a0;
    n -= m;
    if ((n >> 1) == (int)unchecked((sbyte)((int)unchecked((ushort)(n)))))
    {
      n = n;
      S v11 = c.B[(m) & 15]; v11.A += v5[(m) & 15]; c.B[(n) & 15] = v11; m ^= v11.A;
    }
    else
    {
      for (int i12 = 0; i12 < a0.Length; i12 += 1)
      {
        n ^= ((v7[(i12 & 7)] + v7[i12]) | c.By.Length);
        try
        {
          double[] v13 = c.D;
          for (int i14 = 0; i14 < v7.Length; i14 += 1)
          {
            c = c.Next;
            int v15 = H1(((n <= i12) ? (int)i12 : (m % (i14 | 1))));
            a0[i14][(v15) & 15] = a0[i12][i14];
            v15 ^= m;
          }
        }
        finally
        {
          try
          {
            v7[(i12 & 0x7fffffff) % (v7.Length | 1)] -= (i12 << 20);
            if (a1[i12] != null) m += 3;
            m += 2;
          }
          catch (IndexOutOfRangeException)
          {
            m += i12;
          }
        }
        int[] v16 = v5;
        a1 = new string[16];
      }
    }
    return m;
  }
  static async Task R158(int r) { seed = (uint)(158 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M158(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("158 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M158(ushort[] a0, int[] a1, C c, int n, int m)
  {
    for (int i1 = (m & 7) - 1; i1 >= 0; i1--)
    {
      long v2 = c.B[(i1 * 2) & 15].B;
      a1[i1] = (m * m);
    }
    foreach (var e3 in a1)
    {
      int v4 = e3;
      c.Next.F++;
    }
    m += n;
    a1[(n) & 15] = (int)SL[(n) & 15];
    m ^= (((n + m) > c.F) ? (int)a0.Length : c.Next.A[(n) & 15]);
    if (c.F <= n)
    {
      try
      {
        S v5 = c.B[(m) & 15]; v5.A += a0.Length; c.B[(m) & 15] = v5; m ^= v5.A;
        a0[(n) & 15] -= unchecked((ushort)((RO[(n) & 15] << 23)));
      }
      catch (Exception)
      {
        m = (int)c.B[^2].B;
      }
    }
    c.F = c.B[(n - 1) & 15].A;
    foreach (var e6 in c.Str)
    {
      int v7 = e6;
      SA = c.A;
    }
    for (int i8 = 0; i8 < (m & 7); i8 += 3)
    {
      a0[(int)((uint)n / 2) & 15] = unchecked((ushort)((int)unchecked((byte)(c.B[(m) & 15].C))));
      int i9 = -1; while (++i9 < (m & 7))
      {
        int i10 = -1; while (++i10 < a0.Length)
        {
          if ((uint)i9 < (uint)a1.Length)
          {
            m += c.Next.F;
            ushort[] v11 = a0;
          }
          else
          {
            ushort[] v12 = a0;
          }
          a0[(i9 & 7)] = unchecked((ushort)((m & a1[(i9 + 1) & 15])));
          try
          {
            Mix(c);
            RO[i9] = a1[i9];
          }
          catch (NullReferenceException)
          {
            m += ((c.Str == null) ? (int)(m >> 3) : a1.Length);
            a1[(m + i8) & 15] ^= SI;
          }
          a0[a0.Length - 1 - i8] += unchecked((ushort)((i9 & c.F)));
        }
        m -= a0[i9];
      }
      int i13 = 0; while (i13++ < Math.Min(n, 15) - 1)
      {
        m += c.Next.A.Length;
        n = c.By[i8];
      }
    }
    return m;
  }
  static async Task R159(int r) { seed = (uint)(159 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (uint)x * 4000); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a3 = Mk(r, x => x); var a4 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M159(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("159 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M159(uint[] a0, ReadOnlySpan<byte> a1, C[] a2, int[] a3, int[] a4, C c, int n, int m)
  {
    for (int i1 = 2; i1 < Math.Min(n, 15); i1 += 1)
    {
      for (int i2 = Math.Min(n, 15) - 1; i2 >= 0; i2--)
      {
        a4[i1] = a3[i2];
        c.Next.F++;
        for (int i3 = 2; i3 < a4.Length; i3 += 1)
        {
          int[] v4 = RO;
          if (v4.Length > (v4[i2] & n)) continue;
          a4[^2] ^= c.F;
          m += v4[i1];
        }
        for (int i5 = 2; i5 < Math.Min(n, 15); i5 += 1)
        {
          m += a2[(n) & 15].F;
          if (a4[i2] == i2) return m + a3[(m & 0x7fffffff) % (a3.Length | 1)];
        }
      }
      a1 = a1;
      a3[(n) & 15] = c.B[i1].A;
      a4[i1] ^= ((n >> 18) - RO[i1]);
    }
    for (int i6 = 0, u6 = SL.Length; i6 < u6; i6++)
    {
      a2[i6].F = (int)a0[(i6 & 7)];
    }
    a0 = a0;
    for (int i7 = a4.Length - 1 - 1; i7 >= 0; i7--)
    {
      for (int i8 = (n & 15) - 1; i8 >= 0; i8--)
      {
        a2[(i7 * 2) & 15].F ^= (m % (c.F | 1));
        try
        {
          for (int i9 = (m & 7) - 1; i9 >= 0; i9--)
          {
            a4 = a4;
            a1 = a1;
          }
          RO[RO.Length - 1 - i7] += i7;
          int v10 = ((i8 < (m + i7)) ? (int)a1[(i8 + m) & 15] : 0);
        }
        catch (DivideByZeroException)
        {
          int i11 = -1; while (++i11 < a0.Length - 1)
          {
            ReadOnlySpan<byte> v12 = a1;
            n -= a4[0];
          }
        }
        finally
        {
          for (int i13 = 0; i13 < (n & 15); i13 += 1)
          {
            m += n;
          }
          int v14 = (a1[i7] - c.By[^1]);
        }
      }
      n -= m;
      try
      {
        a0 = a0;
        m -= c.Str[i7];
        if (((m & n) / (((n > m) ? (int)i7 : n) | 1)) > c.F)
        {
          m += (a3[i7] | a1[0]);
        }
        else
        {
          {
            ref int r15 = ref a4[(n + i7) & 15];
            a4 = a3;
            r15 += (int)a0[(n) & 15]; m += (int)r15;
          }
          n = a3[i7];
        }
      }
      finally
      {
        for (int i16 = 0; i16 < a1.Length; i16 += 1)
        {
          a3[(n) & 15] = a3[i7];
          S v17 = c.B[i7]; v17.A += (H1(i16) % (a2[i7].F | 1)); c.B[(i16 + 1) & 15] = v17; m ^= v17.A;
        }
      }
    }
    return m;
  }
  static async Task R160(int r) { seed = (uint)(160 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a1 = Mk(r, x => Mk(r, y => y + x)); var a2 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M160(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("160 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M160(object[] a0, int[][] a1, C[] a2, C c, int n, int m)
  {
    for (int i1 = 0; i1 < c.D.Length; i1 += 1)
    {
      a1[(i1 & 0x7fffffff) % (a1.Length | 1)][(n) & 15] -= a1[^1][i1];
      C[] v2 = a2;
    }
    c.By[(m) & 15] -= unchecked((byte)(a1[a1.Length - 1 - (n & 7)].Length));
    c.By[^2] = unchecked((byte)(0));
    if (n <= a1[(m) & 15].Length)
    {
      n -= n;
      n += c.Next.A[(n) & 15];
    }
    else
    {
      c.A = SA;
    }
    if (m >= SI) return m + (-1 / (n | 1));
    m ^= ((c.By.Length <= a2[(n & 0x7fffffff) % (a2.Length | 1)].F) ? (int)c.F : 3);
    for (int i3 = 0, u3 = Math.Min(n, 14); i3 < u3; i3++)
    {
      S v4 = c.B[i3]; v4.A += (int)unchecked((sbyte)(3)); c.B[(i3 + m) & 15] = v4; m ^= v4.A;
      n -= (a2[i3].F << 30);
      for (int i5 = 0; i5 < Math.Min(n, 14); i5 += 1)
      {
        n += (i5 ^ c.B[m].A);
        a2[(i5 + 1) & 15].F = (int)unchecked((byte)(2));
      }
    }
    return m;
  }
  static async Task R161(int r) { seed = (uint)(161 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x); var a2 = Mk(r, x => x * 3L); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M161(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("161 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M161(int[] a0, Span<int> a1, long[] a2, C c, int n, int m)
  {
    for (int i1 = 0; i1 < SA.Length - 1; i1 += 1)
    {
      int i2 = 0; while (i2++ < SA.Length + 1)
      {
        for (int i3 = 2; i3 < a1.Length; i3 += 1)
        {
          m += (c.Next.A[(n) & 15] + c.B[i2].C);
          SA[i1] += (int)a2[i2];
          a2[(i2 & 7)] = (a2[i1] + a2[i1]);
        }
        m -= (((uint)i2 < (uint)a1.Length) ? (int)100 : a0.Length);
        for (int i4 = 1; i4 < c.D.Length; i4 += 3)
        {
          long[] v5 = a2;
          {
            ref int r6 = ref SA[(i4 + 1) & 15];
            r6 += a1[i4]; m += (int)r6;
          }
          m += a0[i4];
        }
      }
    }
    int i7 = 0; while (i7++ < a2.Length - 1)
    {
      for (int i8 = 0; i8 < (m & 7); i8 += 2)
      {
        int v9 = (int)(a2[i8] * SL[(n) & 15]);
        a2 = a2;
      }
      if (3 == (n | a0.Length)) a0 = a0;
      int[] v10 = c.Next.A;
      int i11 = -1; while (++i11 < (n & 15))
      {
        int v12 = v10.Length;
        for (int i13 = 1; i13 < c.B.Length; i13 += 1)
        {
          n -= (int)a2[(i13 + 1) & 15];
          {
            ref int r14 = ref v10[(i13 - 1) & 15];
            v10 = v10;
            r14 += ((i11 << 14) - H1(i11)); m += (int)r14;
          }
          if ((uint)i7 < (uint)a1.Length)
          {
            n += (v10[i7] ^ SA[i13]);
          }
        }
        a0[i11] -= i11;
      }
    }
    return m;
  }
  static async Task R162(int r) { seed = (uint)(162 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => Mk(r, y => y + x)); var a1 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a2 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M162(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("162 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M162(int[][] a0, S[] a1, string a2, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < a1.Length)
    {
      a1[(m) & 15].B = a1[n + 1].B;
      a0 = a0;
      a0[(i1 * 2) & 15][n - 1 - i1] = 2;
      if (255 == ((i1 < i1) ? (int)c.By[(m) & 15] : c.B[(i1 + m) & 15].A))
      {
        n -= n;
      }
      else
      {
        n -= a2[i1];
      }
    }
    S[] v2 = a1;
    n += (int)a1[0].B;
    int i3 = 0; while (i3++ < Math.Min(n, 14) - 1)
    {
      v2[(i3 + n) & 15].C ^= unchecked((byte)(((m * i3) - v2[i3].A)));
      a1[i3].B = v2[(i3 & 0x7fffffff) % (v2.Length | 1)].B;
      n = c.Next.F;
    }
    try
    {
      int i4 = 0; while (i4++ < Math.Min(n, 14) - 1)
      {
        for (int i5 = 1; i5 < a0.Length + 1; i5 += 1)
        {
          if (n < a0[a0.Length - 1 - i4].Length) a0 = a0;
          S[] v6 = a1;
          for (int i7 = 0, u7 = (n & 15); i7 < u7; i7++)
          {
            m += (a2[i4] << 19);
            Mix(c);
            m += (((int)unchecked((short)(i7)) >= a1[i4].A) ? (int)i7 : i4);
            v2[i5].B = c.B[i5].B;
          }
        }
        int v8 = (int)unchecked((sbyte)(m));
        try
        {
          a2 = a2;
          for (int i9 = 0, u9 = Math.Min(n, 15); i9 < u9; i9++)
          {
            if (i9 != m) break;
            v8 = (int)unchecked((short)(c.Str.Length));
          }
        }
        catch (IndexOutOfRangeException)
        {
          c.A = SA;
          c.A[(i4 - 1) & 15] = 255;
        }
        a1[0].A = a1[(i4 & 7)].A;
      }
      n -= (int)unchecked((ushort)(((m + m) * RO[(n + 1) & 15])));
      n += m;
    }
    catch (DivideByZeroException)
    {
      a1 = v2;
    }
    return m;
  }
  static async Task R163(int r) { seed = (uint)(163 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (ushort)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M163(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("163 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M163(ReadOnlySpan<byte> a0, byte[] a1, ushort[] a2, C c, int n, int m)
  {
    for (int i1 = 0, u1 = a2.Length - 1; i1 < u1; i1++)
    {
      for (int i2 = 1; i2 < a0.Length; i2 += 2)
      {
        ushort[] v3 = a2;
        a2 = v3;
      }
      if (m != (((n >= n) ? (int)m : i1) % (c.Str[(m) & 15] | 1))) break;
      int v4 = a0[(m & 7)];
    }
    if (n < a2[(m) & 15])
    {
      n = ((int)c.B[(m) & 15].B + c.B[c.B.Length - 1 - (n & 7)].A);
    }
    a2[a2.Length - 1 - (n & 7)] += unchecked((ushort)(((m > m) ? (int)a1.Length : n)));
    S v5 = c.B[(m) & 15]; v5.A += a2.Length; c.B[(n) & 15] = v5; m ^= v5.A;
    S v6 = c.B[(int)((uint)n / 2) & 15]; v6.A += m; c.B[(n) & 15] = v6; m ^= v6.A;
    {
      ref byte r7 = ref a1[(n) & 15];
      r7 += unchecked((byte)(((m ^ n) + a1.Length))); m += (int)r7;
    }
    return m;
  }
  static async Task R164(int r) { seed = (uint)(164 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (short)x); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a2 = Mk(r, x => (ushort)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M164(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("164 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M164(short[] a0, string a1, ushort[] a2, C c, int n, int m)
  {
    for (int i1 = 0; i1 < c.A.Length; i1 += 2)
    {
      for (int i2 = 2; i2 < a1.Length - 1; i2 += 1)
      {
        c.Next.A[c.Next.A.Length - 1 - i1] += a0[i2 - 1];
      }
      if ((int)unchecked((byte)(i1)) < i1) continue;
    }
    for (int i3 = 0; i3 < a0.Length; i3 += 3)
    {
      n += ((int)unchecked((ushort)(a0[a0.Length - 1 - (n & 7)])) | a1[i3]);
    }
    if (a1.Length != ((m >= m) ? (int)n : n)) return m + a1.Length;
    SA[(m - 1) & 15] = (a0[(n) & 15] | n);
    if (a0 == null)
    {
      for (int i4 = 0, u4 = a2.Length; i4 < u4; i4++)
      {
        SL[(i4 + n) & 15] = c.B[i4].B;
      }
      int v5 = a1[(m) & 15];
    }
    for (int i6 = 0; i6 < (m & 7); i6 += 3)
    {
      foreach (var e7 in a0)
      {
        int v8 = e7;
        string v9 = a1;
        string v10 = v9;
        int i11 = -1; while (++i11 < (n & 15))
        {
          a0 = a0;
          int v12 = n;
        }
      }
      S v13 = c.B[(i6 + m) & 15]; v13.A += (int)SL[i6]; c.B[(int)((uint)i6 / 2) & 15] = v13; m ^= v13.A;
      if (c.Next.A[i6] != a2[a2.Length - 1 - (n & 7)])
      {
        short[] v14 = a0;
      }
    }
    n ^= c.Str.Length;
    RO[(n) & 15] += H2(c.A.Length);
    a2 = new ushort[16];
    c.D[(m) & 15] = a1.Length;
    foreach (var e15 in a2)
    {
      int v16 = e15;
      a0[(v16 & 7)] = unchecked((short)(m));
    }
    {
      ref S r17 = ref c.B[(n + n) & 15];
      r17.A += (a1[(m * 2) & 15] >> 7); m += (int)r17.A;
    }
    return m;
  }
  static async Task R165(int r) { seed = (uint)(165 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x * 3L); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => x / 4.0); var a3 = Mk(r, x => x); var a4 = Mk(r, x => (ushort)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M165(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("165 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M165(long[] a0, byte[] a1, double[] a2, Span<int> a3, ushort[] a4, C c, int n, int m)
  {
    for (int i1 = 0; i1 < SL.Length - 1; i1 += 1)
    {
      for (int i2 = 0, u2 = a1.Length - 1; i2 < u2; i2++)
      {
        m -= H1(i1);
        for (int i3 = 1; i3 < (m & 7); i3 += 1)
        {
          m += a1[i3];
        }
      }
      for (int i4 = 0; i4 < c.D.Length + 1; i4 += 3)
      {
        ushort[] v5 = a4;
        m += 255;
        if (c.A[(i1 & 0x7fffffff) % (c.A.Length | 1)] >= 0) continue;
      }
      long[] v6 = a0;
      if (a3[(m) & 15] <= a4.Length) v6 = v6;
    }
    foreach (var e7 in a1)
    {
      int v8 = e7;
      a0[(v8) & 15] = a0[(m) & 15];
    }
    a3[(m) & 15] -= 255;
    S v9 = c.B[(m) & 15]; v9.A += (a3[(m) & 15] / (n | 1)); c.B[(m) & 15] = v9; m ^= v9.A;
    m -= (a4[(m & 7)] * n);
    a3 = a3;
    return m;
  }
  static async Task R166(int r) { seed = (uint)(166 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (sbyte)x); var a1 = Mk(r, x => (ushort)x); var a2 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a3 = Mk(r, x => (byte)x); var a4 = Mk(r, x => x * 3L); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M166(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("166 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M166(sbyte[] a0, ushort[] a1, string a2, ReadOnlySpan<byte> a3, long[] a4, C c, int n, int m)
  {
    int i1 = -1; while (++i1 < (m & 7))
    {
      if (i1 == SA[SA.Length - 1 - i1]) continue;
      try
      {
        a4[(n) & 15] -= (long)(n % (i1 | 1));
        int v2 = m;
      }
      catch (DivideByZeroException)
      {
        if (a2[i1] >= n)
        {
          {
            ref long r3 = ref a4[i1];
            a4 = a4;
            r3 += (m << 8); m += (int)r3;
          }
          a1[i1 - 1] = unchecked((ushort)(a1.Length));
        }
      }
    }
    int v4 = (((int)a4[a4.Length - 1 - (m & 7)] >= RO[(n) & 15]) ? (int)1 : ((n & n) & a1[(n) & 15]));
    int v5 = a4.Length;
    int v6 = c.Next.A[m];
    n = a1[(v4 * 2) & 15];
    a3 = a3;
    c.By[(n & 7)] = unchecked((byte)(((v5 + n) >> 21)));
    SA[(v5 - 1) & 15] -= n;
    if (a3[(m) & 15] <= c.B[(v4 & 7)].A) return m + SL.Length;
    int v7 = a0[(n) & 15];
    a1[(v4 + 1) & 15] += unchecked((ushort)(a3[(v7) & 15]));
    {
      ref long r8 = ref SL[(v5) & 15];
      r8 += a2[(m & 0x7fffffff) % (a2.Length | 1)]; m += (int)r8;
    }
    return m;
  }
  static async Task R167(int r) { seed = (uint)(167 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => x * 3L); var a2 = Mk(r, x => (ushort)x); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M167(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("167 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M167(ReadOnlySpan<byte> a0, long[] a1, ushort[] a2, int[] a3, C c, int n, int m)
  {
    for (int i1 = (m & 7) - 1; i1 >= 0; i1--)
    {
      if (a3[i1] != c.Next.A[i1]) break;
      S v2 = c.B[(n) & 15]; v2.A += c.By[i1]; c.B[i1] = v2; m ^= v2.A;
    }
    for (int i3 = Math.Min(n, 15) - 1; i3 >= 0; i3--)
    {
      m -= a0[a0.Length - 1 - i3];
      int i4 = 0; while (i4++ < Math.Min(n, 15) - 1)
      {
        {
          ref int r5 = ref c.A[i4];
          r5 += a0[i4]; m += (int)r5;
        }
        m -= c.A[(m) & 15];
      }
    }
    if (a3.Length != (0 * SI)) return m + c.A[(n) & 15];
    n += a3[(m & 0x7fffffff) % (a3.Length | 1)];
    int[] v6 = c.Next.A;
    n -= a3.Length;
    c.D[(m) & 15] += (m >> 0);
    for (int i7 = 0, u7 = (n & 15); i7 < u7; i7++)
    {
      int[] v8 = a3;
      RO[i7] = 255;
    }
    for (int i9 = 0; i9 < Math.Min(n, 15); i9 += 1)
    {
      try
      {
        try
        {
          for (int i10 = Math.Min(a1.Length, n) - 1; i10 >= 0; i10--)
          {
            {
              ref int r11 = ref v6[(m) & 15];
              v6 = a3;
              r11 += n; m += (int)r11;
            }
            {
              ref int r12 = ref a3[i10];
              r12 += (int)unchecked((ushort)(c.By[c.By.Length - 1 - i10])); m += (int)r12;
            }
            a2[i9] ^= unchecked((ushort)(-1));
          }
        }
        catch (Exception)
        {
          v6[(i9 & 7)] = i9;
          a3[3] = (m << 18);
        }
        if (3 != (n + 31))
        {
          for (int i13 = 0; i13 < v6.Length; i13 += 1)
          {
            m += a0.Length;
          }
          a1[i9] = a1[i9];
        }
        else
        {
          c.Next.A[i9] ^= c.B[i9].C;
        }
        for (int i14 = 0, u14 = Math.Min(n, 14); i14 < u14; i14++)
        {
          for (int i15 = 0, u15 = RO.Length + 1; i15 < u15; i15++)
          {
            a1 = a1;
          }
          for (int i16 = 0; i16 < a1.Length - 1; i16 += 1)
          {
            a2[i14] += unchecked((ushort)(i14));
            a1 = a1;
            int v17 = 7;
          }
          if (v6[i14] == (int)unchecked((short)(a2.Length))) return m + (a0[2] & 2);
        }
      }
      catch (IndexOutOfRangeException)
      {
        {
          ref int r18 = ref SA[(i9 - 1) & 15];
          r18 += ((m <= n) ? (int)a0[(m) & 15] : m); m += (int)r18;
        }
      }
      finally
      {
        a2 = a2;
        a1[(i9 & 7)] = (long)i9;
      }
    }
    return m;
  }
  static async Task R168(int r) { seed = (uint)(168 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a1 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a2 = Mk(r, x => (sbyte)x); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M168(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("168 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M168(S[] a0, string[] a1, sbyte[] a2, int[] a3, C c, int n, int m)
  {
    for (int i1 = 1; i1 < a3.Length - 1; i1 += 1)
    {
      n += (int)unchecked((sbyte)(m));
      Mix(c);
      a0[i1].C ^= unchecked((byte)(-1));
    }
    a3 = new int[n & 15];
    if ((int)a0[(n + 1) & 15].B < m)
    {
      a3[(m + 1) & 15] = a3[(m) & 15];
      S v2 = c.B[(m) & 15]; v2.A += a0[^1].A; c.B[n] = v2; m ^= v2.A;
    }
    {
      ref int r3 = ref c.A[(m) & 15];
      r3 += (a3[0] + a2[(n) & 15]); m += (int)r3;
    }
    string[] v4 = a1;
    if (100 != a2.Length) a2 = null;
    {
      ref int r5 = ref a3[^2];
      a3 = a3;
      r5 += c.Next.F; m += (int)r5;
    }
    if (c.D[(n) & 15] < 1.5) a2 = a2;
    SA[(int)((uint)m / 2) & 15] = 7;
    m += SA[(m) & 15];
    return m;
  }
  static async Task R169(int r) { seed = (uint)(169 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => x); var a2 = Mk(r, x => (sbyte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M169(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("169 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M169(ushort[] a0, Span<int> a1, sbyte[] a2, C c, int n, int m)
  {
    foreach (var e1 in SA)
    {
      int v2 = e1;
      c.By[(n) & 15] = unchecked((byte)((int)unchecked((sbyte)(a1[(m + n) & 15]))));
      try
      {
        for (int i3 = a1.Length - 1; i3 >= 0; i3--)
        {
          for (int i4 = 0, u4 = SA.Length; i4 < u4; i4++)
          {
            a1[i4 - 1] = (a2[(m) & 15] % (m | 1));
            v2 -= i3;
            RO[(i4 * 2) & 15] = ((v2 >= i3) ? (int)a0[(i4 & 0x7fffffff) % (a0.Length | 1)] : a0[i3]);
          }
          a0[(i3 * 2) & 15] = unchecked((ushort)((int)unchecked((ushort)((n & m)))));
          m ^= (int)c.B[i3].B;
          a1 = a1;
        }
        for (int i5 = 0; i5 < SA.Length; i5 += 1)
        {
          RO[(v2) & 15] = a2.Length;
          {
            ref int r6 = ref c.A[(n) & 15];
            r6 += a1.Length; m += (int)r6;
          }
          n = i5;
        }
      }
      catch (DivideByZeroException)
      {
        for (int i7 = 0, u7 = (m & 7); i7 < u7; i7++)
        {
          long v8 = c.B[i7].B;
          {
            ref int r9 = ref c.A[(i7 & 7)];
            r9 += ((i7 > i7) ? (int)m : (n | n)); m += (int)r9;
          }
          a0[i7] += unchecked((ushort)(a0.Length));
          for (int i10 = a0.Length - 1; i10 >= 0; i10--)
          {
            a0[(i10 & 0x7fffffff) % (a0.Length | 1)] -= unchecked((ushort)(a0[(v2) & 15]));
            m += i10;
            if ((i10 >> 23) <= a2[(i10 + 1) & 15]) continue;
          }
        }
        for (int i11 = 0; i11 < a0.Length; i11 += 3)
        {
          c.D[1] += a0.Length;
          int i12 = -1; while (++i12 < Math.Min(n, 14))
          {
            a1[(v2) & 15] = SI;
          }
        }
      }
    }
    for (int i13 = 1; i13 < a2.Length; i13 += 1)
    {
      try
      {
        if ((7 | 31) == a0[i13]) return m + (((n <= m) ? (int)n : n) - (i13 << 25));
        a1[(i13 + 1) & 15] = a1[(i13 & 7)];
      }
      catch (IndexOutOfRangeException)
      {
        for (int i14 = 0; i14 < Math.Min(SL.Length, n); i14 += 2)
        {
          if (SA[(n & 7)] > (SI ^ (int)c.B[i13].B)) a2 = a2;
          a2[i13] = unchecked((sbyte)(i14));
        }
      }
      for (int i15 = 0; i15 < Math.Min(a2.Length, n); i15 += 1)
      {
        try
        {
          a0[i15] = unchecked((ushort)((a0[(i13 + 1) & 15] / ((int)SL[i13] | 1))));
          a2 = a2;
          Span<int> v16 = a1;
        }
        catch (IndexOutOfRangeException)
        {
          m ^= (int)unchecked((byte)(a0[(i13 + 1) & 15]));
          a0[(m & 0x7fffffff) % (a0.Length | 1)] ^= unchecked((ushort)((a0[(i15 * 2) & 15] << 20)));
        }
        finally
        {
          for (int i17 = a1.Length - 1; i17 >= 0; i17--)
          {
            if (i17 > (SI ^ n)) break;
            m += H1((int)c.B[(n) & 15].B);
          }
          m += m;
        }
        S v18 = c.B[(i15 & 7)]; v18.A += 7; c.B[(n) & 15] = v18; m ^= v18.A;
      }
    }
    return m;
  }
  static async Task R170(int r) { seed = (uint)(170 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a2 = Mk(r, x => (sbyte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M170(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("170 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M170(byte[] a0, object[] a1, sbyte[] a2, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < Math.Min(n, 15) - 1)
    {
      for (int i2 = a1.Length + 1 - 1; i2 >= 0; i2--)
      {
        SL[SL.Length - 1 - i1] = SL[i2];
        if (i2 < a2.Length)
        {
          RO[i1] = (int)SL[i2];
          for (int i3 = a1.Length + 1 - 1; i3 >= 0; i3--)
          {
            m -= a0[a0.Length - 1 - i2];
            n -= i2;
            m ^= a0[(i3 & 0x7fffffff) % (a0.Length | 1)];
          }
        }
      }
    }
    int[] v4 = c.A;
    c = c.Next;
    for (int i5 = 2; i5 < (m & 7); i5 += 3)
    {
      for (int i6 = 2; i6 < (m & 7); i6 += 3)
      {
        a0 = a0;
        foreach (var e7 in a2)
        {
          int v8 = e7;
          v8 += v4[i6];
          SA[i6] = (int)SL[(v8 & 0x7fffffff) % (SL.Length | 1)];
          v8 += (31 + (a0[(m) & 15] + n));
        }
      }
      try
      {
        a1 = new object[n & 15];
        for (int i9 = 2; i9 < c.Str.Length; i9 += 1)
        {
          try
          {
            v4 = v4;
            long v10 = c.B[(i9 & 7)].B;
            n += m;
          }
          catch (Exception)
          {
            m += i9;
          }
          for (int i11 = 0; i11 < Math.Min(a2.Length, n); i11 += 1)
          {
            if ((uint)i9 < (uint)v4.Length) continue;
            S v12 = c.B[i9]; v12.A += i5; c.B[i9] = v12; m ^= v12.A;
            double[] v13 = c.D;
          }
        }
      }
      catch (IndexOutOfRangeException)
      {
        for (int i14 = v4.Length + 1 - 1; i14 >= 0; i14--)
        {
          v4[i14] = c.Next.F;
        }
      }
      a0 = a0;
    }
    return m;
  }
  static async Task R171(int r) { seed = (uint)(171 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x % 3 == 0 ? null : (object)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M171(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("171 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M171(Span<int> a0, object[] a1, C c, int n, int m)
  {
    int i1 = -1; while (++i1 < Math.Min(n, 15))
    {
      n += a0[(n) & 15];
      a0[(n) & 15] = ((int)SL[(i1 - 1) & 15] - SA[(n - 1) & 15]);
    }
    for (int i2 = 0; i2 < Math.Min(n, 15); i2 += 3)
    {
      a0[(m) & 15] = m;
      for (int i3 = 0; i3 < a0.Length; i3 += 1)
      {
        a0[i3] = (int)unchecked((sbyte)(7));
        c.B[i3].C = unchecked((byte)(n));
      }
    }
    c = c.Next;
    for (int i4 = 0; i4 < a1.Length - 1; i4 += 1)
    {
      if (1 >= 0)
      {
        try
        {
          S v5 = c.B[(i4 * 2) & 15]; v5.A += a0[(n) & 15]; c.B[i4] = v5; m ^= v5.A;
        }
        catch (DivideByZeroException)
        {
          if (a1[i4] != null) m += 3;
          object[] v6 = a1;
        }
        finally
        {
          if (a1[i4] != null) m += 3;
        }
        m -= n;
      }
      for (int i7 = 0; i7 < (n & 15); i7 += 1)
      {
        m += SI;
        a0 = a0;
      }
      if (c.D[i4] < 1.5)
      {
        object[] v8 = a1;
      }
    }
    return m;
  }
  static async Task R172(int r) { seed = (uint)(172 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => x / 4.0); var a2 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M172(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("172 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M172(byte[] a0, double[] a1, int[] a2, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a1.Length; i1 += 1)
    {
      a1[i1] = a1.Length;
    }
    int i2 = 0; while (i2++ < a2.Length - 1)
    {
      a1[(i2 + 1) & 15] += n;
      if ((uint)i2 < (uint)a1.Length)
      {
        a0[(i2 + i2) & 15] = unchecked((byte)(i2));
        int i3 = -1; while (++i3 < Math.Min(n, 14))
        {
          a2[(i3 + i3) & 15] = RO[i3 + 1];
          int i4 = -1; while (++i4 < Math.Min(c.By.Length, n))
          {
            n = a2[i4];
            m = a0[^2];
            {
              ref double r5 = ref c.D[i3];
              r5 += SA[0]; m += (int)r5;
            }
          }
          if (c.Next.F <= n) continue;
        }
      }
      for (int i6 = 1; i6 < a0.Length - 1; i6 += 1)
      {
        m = (((n == i2) ? (int)(int)unchecked((short)(i2)) : ((i2 != n) ? (int)n : i2)) >> 15);
        foreach (var e7 in a1)
        {
          m += a0[a0.Length - 1 - i6];
          if ((i2 + (i6 >> 31)) < c.B[i2].A)
          {
            if (n >= (int)(long)m) continue;
            m -= a2[a2.Length - 1 - (m & 7)];
          }
        }
        S v8 = c.B[(m) & 15]; v8.A += m; c.B[c.B.Length - 1 - i6] = v8; m ^= v8.A;
        for (int i9 = 0; i9 < Math.Min(n, 15); i9 += 1)
        {
          if (a0[i6] != H2(H2(i6)))
          {
            a1[i6] += ((m != m) ? (int)RO[(i2 + 1) & 15] : i6);
            c.B[i6].B = SL[(i2 * 2) & 15];
          }
          else
          {
            a2[(m) & 15] = (int)unchecked((short)(c.Str[c.Str.Length - 1 - i2]));
          }
          m += n;
          SL[(i6 * 2) & 15] = c.B[i2].B;
          a2 = new int[16];
        }
      }
    }
    return m;
  }
  static async Task R173(int r) { seed = (uint)(173 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a1 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a2 = Mk(r, x => x); var a3 = Mk(r, x => x / 4.0); var a4 = Mk(r, x => x * 3L); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M173(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("173 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M173(object[] a0, C[] a1, int[] a2, double[] a3, long[] a4, C c, int n, int m)
  {
    foreach (var e1 in a0)
    {
      {
        ref int r2 = ref c.A[(m & 7)];
        r2 += a2[a2.Length - 1 - (m & 7)]; m += (int)r2;
      }
    }
    SA = c.A;
    int i3 = 0; while (i3++ < Math.Min(n, 15) - 1)
    {
      SA[(i3 + i3) & 15] = a2[i3];
      try
      {
        long[] v4 = a4;
        n += a2.Length;
        m = a1[i3].F;
      }
      catch (IndexOutOfRangeException)
      {
        int v5 = i3;
      }
      finally
      {
        a0[i3] = null;
      }
    }
    n += a1[a1.Length - 1 - (m & 7)].F;
    n -= m;
    for (int i6 = 0; i6 < (m & 7); i6 += 1)
    {
      for (int i7 = 1; i7 < a3.Length; i7 += 1)
      {
        try
        {
          a0 = a0;
          m -= SI;
        }
        catch (Exception)
        {
          for (int i8 = 0; i8 < a0.Length; i8 += 1)
          {
            a3[(m) & 15] = i8;
            a1[i6].F = (int)unchecked((ushort)(c.Next.A.Length));
          }
        }
        for (int i9 = (n & 15) - 1; i9 >= 0; i9--)
        {
          int[] v10 = a2;
          S v11 = c.B[i7]; v11.A += i6; c.B[(int)((uint)n / 2) & 15] = v11; m ^= v11.A;
          {
            ref int r12 = ref v10[(i9 & 0x7fffffff) % (v10.Length | 1)];
            v10 = v10;
            r12 += (c.F * a1[0].F); m += (int)r12;
          }
        }
        for (int i13 = 0; i13 < a3.Length; i13 += 3)
        {
          n ^= a2[(n - 1) & 15];
        }
      }
      a2 = c.Next.A;
      n += n;
    }
    return m;
  }
  static async Task R174(int r) { seed = (uint)(174 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => Mk(r, y => y + x)); var a1 = Mk(r, x => x); var a2 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M174(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("174 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M174(int[][] a0, int[] a1, Span<int> a2, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < RO.Length - 1 - 1)
    {
      a2 = a2;
      try
      {
        m += a0[i1].Length;
        m += a1[(m + 1) & 15];
        a0[i1][(int)((uint)i1 / 2) & 15] ^= (c.By[(m) & 15] ^ a0[(n * 2) & 15][i1]);
      }
      catch (IndexOutOfRangeException)
      {
        n += (int)SL[(m) & 15];
        for (int i2 = 0; i2 < c.Str.Length; i2 += 3)
        {
          a1[(i2 * 2) & 15] = ((i1 <= i2) ? (int)c.F : 0);
          int i3 = 0; while (i3++ < Math.Min(n, 15) - 1)
          {
            int v4 = a0[(m) & 15][i3];
          }
          a1[i2] = i1;
          Mix(c);
        }
      }
      finally
      {
        for (int i5 = a0.Length - 1; i5 >= 0; i5--)
        {
          n -= SI;
          {
            ref int r6 = ref RO[(i1 & 7)];
            r6 += m; m += (int)r6;
          }
        }
      }
    }
    for (int i7 = 1; i7 < c.D.Length; i7 += 1)
    {
      if ((uint)i7 < (uint)c.A.Length)
      {
        S v8 = c.B[i7]; v8.A += m; c.B[i7] = v8; m ^= v8.A;
      }
      a1 = new int[16];
    }
    a1[a1.Length - 1 - (m & 7)] -= SA[(m) & 15];
    return m;
  }
  static async Task R175(int r) { seed = (uint)(175 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a2 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M175(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("175 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M175(short[] a0, object[] a1, string a2, Span<int> a3, C c, int n, int m)
  {
    for (int i1 = a0.Length - 1; i1 >= 0; i1--)
    {
      a3 = a3;
    }
    for (int i2 = 0, u2 = Math.Min(n, 15); i2 < u2; i2++)
    {
      a2 = a2;
      int i3 = -1; while (++i3 < a1.Length + 1)
      {
        for (int i4 = 2; i4 < Math.Min(n, 14); i4 += 2)
        {
          if (c.Next.A.Length == c.B[(i2 + 1) & 15].C)
          {
            m += H1(2);
          }
          else
          {
            m -= (H2((n + i2)) + c.Str.Length);
          }
          c.Next.F++;
          {
            ref int r5 = ref RO[i3];
            r5 += a3[0]; m += (int)r5;
          }
          object[] v6 = a1;
        }
      }
      try
      {
        for (int i7 = 0; i7 < Math.Min(n, 15); i7 += 1)
        {
          {
            ref int r8 = ref RO[(n * 2) & 15];
            r8 += a1.Length; m += (int)r8;
          }
          try
          {
            m += i7;
          }
          finally
          {
            object[] v9 = a1;
          }
          for (int i10 = 0; i10 < a2.Length - 1; i10 += 1)
          {
            m += (m - (i7 >> 18));
            long v11 = c.B[i2].B;
            S v12 = c.B[i7]; v12.A += 1; c.B[^2] = v12; m ^= v12.A;
            a0[i7] = unchecked((short)(n));
          }
        }
      }
      catch (NullReferenceException)
      {
        if (i2 != (m << 7))
        {
          for (int i13 = 1; i13 < Math.Min(n, 15); i13 += 1)
          {
            a1 = a1;
            m ^= a3[(n) & 15];
          }
          for (int i14 = 0; i14 < c.A.Length - 1; i14 += 1)
          {
            a3[(n * 2) & 15] = n;
            a3 = a3;
          }
        }
        a0[(i2 - 1) & 15] = unchecked((short)(a2[i2]));
      }
      c.B[(m + 1) & 15].B += c.B[(i2 + 1) & 15].B;
    }
    return m;
  }
  static async Task R176(int r) { seed = (uint)(176 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a1 = Mk(r, x => (byte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M176(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("176 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M176(S[] a0, ReadOnlySpan<byte> a1, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < a1.Length - 1)
    {
      n += a1[a1.Length - 1 - (m & 7)];
      a0 = c.B;
      a0[^2].A -= H2(a0[i1].A);
    }
    for (int i2 = Math.Min(a0.Length, n) - 1; i2 >= 0; i2--)
    {
      try
      {
        a0[(i2 + m) & 15].C += unchecked((byte)(a1[^2]));
      }
      catch (NullReferenceException)
      {
        int v3 = n;
      }
      {
        ref S r4 = ref a0[(n - 1) & 15];
        r4.B += a0[i2].C; m += (int)r4.B;
      }
      a0[1].A = n;
      a0[m - 1].A += a1[(i2 + 1) & 15];
    }
    int v5 = a1[(m) & 15];
    for (int i6 = 0, u6 = a1.Length; i6 < u6; i6++)
    {
      a0[a0.Length - 1 - i6].A = a1[(v5) & 15];
    }
    for (int i7 = 0; i7 < RO.Length - 1; i7 += 1)
    {
      for (int i8 = 1; i8 < a1.Length; i8 += 2)
      {
        int i9 = 0; while (i9++ < a1.Length + 1 - 1)
        {
          m = i7;
        }
        m -= (i7 >> 15);
        for (int i10 = a0.Length - 1; i10 >= 0; i10--)
        {
          S v11 = a0[i10]; v11.A += 100; a0[i8] = v11; m ^= v11.A;
        }
        if (a1[(int)((uint)m / 2) & 15] < n)
        {
          n += (c.A[i8] ^ a0[i7].A);
        }
        else
        {
          SL[i7] += a0[i7].B;
          int i12 = 0; while (i12++ < a0.Length - 1)
          {
            m += a1[1];
            a0[i12].C = unchecked((byte)(a0[(i12 + i7) & 15].A));
            n ^= i12;
          }
        }
      }
      a1 = a1;
    }
    return m;
  }
  static async Task R177(int r) { seed = (uint)(177 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (uint)x * 4000); var a1 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a2 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M177(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("177 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M177(uint[] a0, S[] a1, string a2, C c, int n, int m)
  {
    int i1 = -1; while (++i1 < (m & 7))
    {
      n += ((int)a1[i1].B ^ a2[i1]);
      a1[(i1 & 7)].A = ((int)unchecked((ushort)(n)) + a2[i1]);
      for (int i2 = Math.Min(n, 14) - 1; i2 >= 0; i2--)
      {
        if (((i2 >= n) ? (int)(int)a0[(i1 * 2) & 15] : a1[i1].A) <= 2) return m + -1;
      }
      try
      {
        foreach (var e3 in RO)
        {
          int v4 = e3;
          if (a2 != null)
          {
            m += (i1 + c.B.Length);
          }
          m += H1(a2[i1]);
        }
        int i5 = -1; while (++i5 < a2.Length)
        {
          if (i1 >= ((n != i1) ? (int)0 : a2[(int)((uint)n / 2) & 15])) return m + a1[i1].A;
          uint[] v6 = a0;
          a1[i1].C = unchecked((byte)(a2[(i5 & 7)]));
        }
        int v7 = a1[(i1 + 1) & 15].A;
      }
      catch (IndexOutOfRangeException)
      {
        a0[^2] = unchecked((uint)(a1[i1].A));
      }
    }
    if ((((uint)n < (uint)SA.Length) ? (int)a2.Length : a1[a1.Length - 1 - (n & 7)].C) != SA[(m) & 15])
    {
      foreach (var e8 in SA)
      {
        int v9 = e8;
        a0[(n) & 15] = unchecked((uint)(-1));
      }
    }
    for (int i10 = 1; i10 < Math.Min(n, 15); i10 += 1)
    {
      n -= (((int)a0[(i10 - 1) & 15] == (m - m)) ? (int)1 : 3);
      m += (SA.Length + m);
    }
    if ((int)unchecked((short)((m / (m | 1)))) == a0.Length) return m + m;
    return m;
  }
  static async Task R178(int r) { seed = (uint)(178 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x / 4.0); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M178(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("178 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M178(Span<int> a0, double[] a1, C c, int n, int m)
  {
    for (int i1 = 0, u1 = (n & 15); i1 < u1; i1++)
    {
      if (a0.Length != (H1(n) + (n % n))) continue;
      for (int i2 = 0; i2 < a0.Length - 1; i2 += 3)
      {
        if ((uint)i1 < (uint)a0.Length) break;
        foreach (var e3 in a0)
        {
          int v4 = e3;
          a0[(i2 - 1) & 15] += a0[(i1 & 7)];
          if (c.A == null) return m + SI;
          c.Next.F++;
        }
        foreach (var e5 in c.Str)
        {
          int v6 = e5;
          double[] v7 = c.D;
          c.A[c.A.Length - 1 - i1] = a0.Length;
        }
        int v8 = m;
      }
    }
    return m;
  }
  static async Task R179(int r) { seed = (uint)(179 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (uint)x * 4000); var a1 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a2 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M179(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("179 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M179(uint[] a0, string[] a1, string a2, C c, int n, int m)
  {
    for (int i1 = 0; i1 < a1.Length; i1 += 1)
    {
      n += RO[i1];
      int i2 = -1; while (++i2 < a1.Length)
      {
        SL[i2] = a0[i1];
        for (int i3 = Math.Min(n, 15) - 1; i3 >= 0; i3--)
        {
          uint[] v4 = a0;
          n = a2.Length;
          m += a0.Length;
        }
        m = i1;
      }
    }
    for (int i5 = 1; i5 < a1.Length + 1; i5 += 1)
    {
      a0[(i5 + 1) & 15] = unchecked((uint)((((c.D == null) ? (int)i5 : n) << 9)));
      a0[(i5 + 1) & 15] ^= unchecked((uint)((int)unchecked((byte)(H1(i5)))));
      m += m;
      int v6 = c.Str.Length;
    }
    for (int i7 = Math.Min(a1.Length, n) - 1; i7 >= 0; i7--)
    {
      int i8 = 0; while (i8++ < Math.Min(c.By.Length, n) - 1)
      {
        foreach (var e9 in SA)
        {
          int v10 = e9;
          m += i8;
          if (SA[i8] <= a2[i8]) a1 = a1;
          if ((n < a2[i8] || (m << 32) <= (int)unchecked((short)(v10))))
          {
            m += a2[a2.Length - 1 - i8];
            SL[(m) & 15] ^= a0[(v10 + 1) & 15];
          }
        }
        int v11 = a1.Length;
        SA = c.A;
        for (int i12 = 1; i12 < Math.Min(c.D.Length, n); i12 += 2)
        {
          try
          {
            m += i12;
            string v13 = a2;
            string[] v14 = a1;
          }
          catch (IndexOutOfRangeException)
          {
            n += n;
            m += v11;
          }
          finally
          {
            {
              ref int r15 = ref c.Next.A[c.Next.A.Length - 1 - (n & 7)];
              r15 += c.Str[(n + m) & 15]; m += (int)r15;
            }
          }
          int v16 = (255 / ((int)a0[(n) & 15] | 1));
        }
      }
      int i17 = 0; while (i17++ < Math.Min(n, 14) - 1)
      {
        c.A = SA;
        if (i17 != a2[i17]) return m + a2[(i17 - 1) & 15];
        long[] v18 = SL;
        int i19 = 0; while (i19++ < c.D.Length - 1 - 1)
        {
          int v20 = a2[i19];
          S v21 = c.B[i19]; v21.A += c.B[(i7 + 1) & 15].C; c.B[i19] = v21; m ^= v21.A;
        }
      }
      for (int i22 = 0, u22 = c.Next.A.Length; i22 < u22; i22++)
      {
        a0[i7] += unchecked((uint)(RO[(int)((uint)i22 / 2) & 15]));
      }
    }
    return m;
  }
  static async Task R180(int r) { seed = (uint)(180 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a2 = Mk(r, x => (uint)x * 4000); var a3 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a4 = Mk(r, x => (ushort)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M180(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("180 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M180(Span<int> a0, string a1, uint[] a2, string[] a3, ushort[] a4, C c, int n, int m)
  {
    for (int i1 = c.By.Length - 1; i1 >= 0; i1--)
    {
      m = (int)a2[(n + n) & 15];
    }
    for (int i2 = 0; i2 < (m & 7); i2 += 1)
    {
      if (a3[i2] != null) m += 3;
      {
        ref int r3 = ref c.Next.A[(n * 2) & 15];
        r3 += a1[(int)((uint)n / 2) & 15]; m += (int)r3;
      }
      n -= c.B[i2].C;
      for (int i4 = 0; i4 < Math.Min(n, 15); i4 += 1)
      {
        int v5 = i4;
      }
    }
    m += (n << 14);
    a4[(n & 7)] -= unchecked((ushort)(n));
    S v6 = c.B[(n) & 15]; v6.A += (a1[(n) & 15] - (m % (n | 1))); c.B[(n + 1) & 15] = v6; m ^= v6.A;
    c = c.Next;
    for (int i7 = 2; i7 < Math.Min(n, 15); i7 += 3)
    {
      n = a1.Length;
      a4[i7] ^= unchecked((ushort)(c.Next.F));
      m = ((i7 == (int)c.B[i7].B) ? (int)(a1[^1] & ((m == n) ? (int)i7 : m)) : RO[(i7 & 0x7fffffff) % (RO.Length | 1)]);
    }
    a0[(m) & 15] += (int)(a2[a2.Length - 1 - (m & 7)] + a2[(n) & 15]);
    for (int i8 = 0; i8 < a1.Length - 1; i8 += 1)
    {
      for (int i9 = 0; i9 < Math.Min(n, 14); i9 += 2)
      {
        S v10 = c.B[i8]; v10.A += a1[(n) & 15]; c.B[(i8 & 7)] = v10; m ^= v10.A;
        for (int i11 = 0; i11 < a1.Length + 1; i11 += 2)
        {
          int v12 = 0;
        }
        for (int i13 = 0, u13 = Math.Min(n, 15); i13 < u13; i13++)
        {
          {
            ref int r14 = ref RO[(m) & 15];
            r14 += a3.Length; m += (int)r14;
          }
        }
        a1 = c.Str;
      }
      a4[i8] = unchecked((ushort)(RO[i8]));
      c.Next.A[c.Next.A.Length - 1 - (n & 7)] = i8;
    }
    return m;
  }
  static async Task R181(int r) { seed = (uint)(181 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a2 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M181(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("181 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M181(short[] a0, string[] a1, C[] a2, C c, int n, int m)
  {
    for (int i1 = 2; i1 < (n & 15); i1 += 1)
    {
      c.B[(int)((uint)i1 / 2) & 15].A = RO[(i1 + 1) & 15];
      int v2 = ((c.F & 1) ^ ((c.Next.A == null) ? (int)i1 : i1));
    }
    for (int i3 = a1.Length - 1; i3 >= 0; i3--)
    {
      a0[(i3 + 1) & 15] += unchecked((short)(c.By[i3]));
      S v4 = c.B[(m - 1) & 15]; v4.A += (a2[i3].F | c.A[(i3 + 1) & 15]); c.B[i3] = v4; m ^= v4.A;
      a0[i3] -= unchecked((short)(n));
    }
    a0[(m & 0x7fffffff) % (a0.Length | 1)] = unchecked((short)((c.A[1] & a0.Length)));
    SI = a2[(n + 1) & 15].F;
    if ((uint)n < (uint)c.Next.A.Length)
    {
      int i5 = 0; while (i5++ < c.Next.A.Length - 1)
      {
        if (a0.Length != 100) continue;
        c.F = SA[i5];
        n = a2[(m + 1) & 15].F;
      }
      if ((a2[(n & 0x7fffffff) % (a2.Length | 1)].F & 255) != a2[(n) & 15].F)
      {
        C[] v6 = a2;
      }
    }
    a0[(n) & 15] = unchecked((short)((int)((long)n + (long)m)));
    int v7 = n;
    for (int i8 = 0; i8 < c.By.Length + 1; i8 += 1)
    {
      n += i8;
      int v9 = a2[(i8 & 7)].F;
      v9 += a2[(n) & 15].F;
      a0[i8] = unchecked((short)((v9 * a2[(v9) & 15].F)));
    }
    a1 = a1;
    c.B[(m + 1) & 15].B = (SL[(m) & 15] - (c.B[(n * 2) & 15].B * c.B[(m) & 15].B));
    if (H1(a0[a0.Length - 1 - (v7 & 7)]) != a1.Length) a0 = a0;
    {
      ref byte r10 = ref c.By[(v7 & 7)];
      r10 += unchecked((byte)(c.F)); m += (int)r10;
    }
    short[] v11 = a0;
    c.A[(n & 7)] = 100;
    n ^= v11[(n - 1) & 15];
    return m;
  }
  static async Task R182(int r) { seed = (uint)(182 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a2 = Mk(r, x => x); var a3 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M182(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("182 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M182(S[] a0, string a1, Span<int> a2, int[] a3, C c, int n, int m)
  {
    foreach (var e1 in a2)
    {
      int v2 = e1;
      c.D[(m) & 15] += n;
    }
    m = a3[(n - 1) & 15];
    c.F = a0[(n) & 15].A;
    n -= a3[(int)((uint)m / 2) & 15];
    for (int i3 = 1; i3 < (n & 15); i3 += 1)
    {
      int v4 = a0[(n) & 15].A;
      for (int i5 = 0; i5 < (n & 15); i5 += 1)
      {
        {
          ref S r6 = ref a0[^1];
          r6.B += a1.Length; m += (int)r6.B;
        }
        a2[(i5 + 1) & 15] = c.Next.A[i3];
      }
    }
    c.D[(m + n) & 15] += (((m < m) ? (int)m : n) << 3);
    a2 = a2;
    try
    {
      a3 = a3;
      for (int i7 = a2.Length - 1; i7 >= 0; i7--)
      {
        string v8 = a1;
        m -= -1;
      }
    }
    catch (Exception)
    {
      int i9 = -1; while (++i9 < a2.Length - 1)
      {
        a2[i9] = a3[i9];
        if (a3[(i9 * 2) & 15] == a1[^1]) continue;
        for (int i10 = 0; i10 < (m & 7); i10 += 2)
        {
          S v11 = a0[i9]; v11.A += n; a0[(i9 + 1) & 15] = v11; m ^= v11.A;
          a2[i10] = i9;
          for (int i12 = 2; i12 < Math.Min(n, 15); i12 += 1)
          {
            a2[(i10 + 1) & 15] = a1[i12];
            m ^= i9;
            a3[(i12 + 1) & 15] = i10;
          }
        }
        try
        {
          for (int i13 = 2; i13 < a2.Length - 1; i13 += 1)
          {
            m += a2[(i9 & 0x7fffffff) % (a2.Length | 1)];
            int[] v14 = a3;
            m = a0[i13].A;
          }
          for (int i15 = 2; i15 < a2.Length; i15 += 1)
          {
            if ((int)a0[i9].B != a3[(m) & 15]) continue;
          }
          SI = SI;
        }
        catch (NullReferenceException)
        {
          c.B[c.B.Length - 1 - (m & 7)].B = a0[i9].B;
        }
      }
      long v16 = a0[(n * 2) & 15].B;
    }
    finally
    {
      a2 = a2;
    }
    return m;
  }
  static async Task R183(int r) { seed = (uint)(183 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => x); var a2 = Mk(r, x => (sbyte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M183(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("183 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M183(int[] a0, int[] a1, sbyte[] a2, C c, int n, int m)
  {
    for (int i1 = 0; i1 < (n & 15); i1 += 1)
    {
      for (int i2 = 2; i2 < c.Str.Length; i2 += 1)
      {
        a2 = new sbyte[16];
      }
    }
    for (int i3 = 0; i3 < a2.Length; i3 += 1)
    {
      a1[i3] = m;
      int[] v4 = RO;
      try
      {
        a0[i3] = a1[i3];
        foreach (var e5 in c.D)
        {
          if (n <= (((m < i3) ? (int)m : n) | (i3 | m)))
          {
            {
              ref int r6 = ref v4[i3];
              r6 += a2.Length; m += (int)r6;
            }
            m -= 31;
          }
          n ^= i3;
          int i7 = -1; while (++i7 < Math.Min(a0.Length, n))
          {
            n ^= a1[i3];
            a2[a2.Length - 1 - i3] = unchecked((sbyte)(c.Next.F));
          }
        }
      }
      catch (DivideByZeroException)
      {
        int i8 = -1; while (++i8 < Math.Min(SA.Length, n))
        {
          byte[] v9 = c.By;
          n ^= a0[i3];
        }
        a1[i3] += i3;
      }
      if (RO[(m) & 15] == n)
      {
        for (int i10 = 1; i10 < Math.Min(n, 15); i10 += 3)
        {
          SL[(n) & 15] -= (long)a2[i10];
          for (int i11 = 0; i11 < (m & 7); i11 += 1)
          {
            int v12 = c.Next.F;
            m += v4[i10];
          }
        }
        int i13 = 0; while (i13++ < a2.Length - 1)
        {
          SL[(n) & 15] = SL[3];
        }
      }
    }
    return m;
  }
  static async Task R184(int r) { seed = (uint)(184 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => Mk(r, y => y + x)); var a1 = Mk(r, x => x / 4.0); var a2 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a3 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M184(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("184 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M184(int[][] a0, double[] a1, C[] a2, string[] a3, C c, int n, int m)
  {
    for (int i1 = 0; i1 < Math.Min(a3.Length, n); i1 += 3)
    {
      try
      {
        int[][] v2 = a0;
      }
      catch (Exception)
      {
        c.A[i1] = n;
      }
      try
      {
        double[] v3 = a1;
        if (a2[i1].F == SA.Length) break;
        for (int i4 = 1; i4 < a2.Length; i4 += 1)
        {
          try
          {
            if (a1[i1] != 1.5) a1 = a1;
          }
          finally
          {
            a3[(m) & 15] = c.Str;
            SA[SA.Length - 1 - i4] = (int)c.B[c.B.Length - 1 - i4].B;
          }
          v3[v3.Length - 1 - i1] += ((int)c.B[(int)((uint)i4 / 2) & 15].B << 28);
          int i5 = -1; while (++i5 < a1.Length)
          {
            m -= (c.A[i4] - v3.Length);
            m += a2[(i1 & 7)].F;
            int v6 = (int)((long)i5 * (c.B[i1].B - SL[(i1 + 1) & 15]));
            a1[(i5 + 1) & 15] = c.By.Length;
          }
          for (int i7 = 0; i7 < Math.Min(n, 14); i7 += 1)
          {
            m += (int)unchecked((ushort)(255));
          }
        }
      }
      finally
      {
        {
          ref double r8 = ref c.D[^2];
          r8 += SI; m += (int)r8;
        }
        a1 = new double[16];
      }
      long v9 = c.B[i1].B;
    }
    foreach (var e10 in a3)
    {
      m += a1.Length;
    }
    return m;
  }
  static async Task R185(int r) { seed = (uint)(185 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M185(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("185 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M185(ushort[] a0, Span<int> a1, C c, int n, int m)
  {
    for (int i1 = 0; i1 < RO.Length - 1; i1 += 1)
    {
      a0 = a0;
      int i2 = 0; while (i2++ < c.B.Length + 1 - 1)
      {
        for (int i3 = 0, u3 = a0.Length; i3 < u3; i3++)
        {
          if (255 != 2) break;
          m += a0[(i3 - 1) & 15];
          {
            ref double r4 = ref c.D[(n + 1) & 15];
            r4 += ((m >> 30) & a0.Length); m += (int)r4;
          }
        }
        c.B[i1].A -= a0.Length;
        S v5 = c.B[i1]; v5.A += a1[(n) & 15]; c.B[(i2 + 1) & 15] = v5; m ^= v5.A;
      }
      S v6 = c.B[i1]; v6.A += SA[i1]; c.B[i1] = v6; m ^= v6.A;
      a1 = a1;
    }
    for (int i7 = 0; i7 < (n & 15); i7 += 1)
    {
      n -= ((int)((long)i7 * (long)m) / (i7 | 1));
      {
        ref int r8 = ref RO[i7];
        r8 += a0[i7]; m += (int)r8;
      }
      try
      {
        int i9 = 0; while (i9++ < a1.Length - 1)
        {
          int i10 = -1; while (++i10 < a1.Length)
          {
            n += 3;
            m += a0[i10];
            Span<int> v11 = a1;
            c.Next.A[i10] -= (a0[i9] + SI);
          }
        }
        for (int i12 = 0, u12 = a0.Length; i12 < u12; i12++)
        {
          long v13 = c.B[i12].B;
          for (int i14 = c.A.Length - 1; i14 >= 0; i14--)
          {
            n -= (((m ^ i14) <= i14) ? (int)(int)unchecked((ushort)(i12)) : a0.Length);
            c.By[(m) & 15] = unchecked((byte)((int)unchecked((sbyte)(7))));
          }
          try
          {
            m += a0[(i12 + 1) & 15];
            m += i7;
          }
          catch (IndexOutOfRangeException)
          {
            a0 = a0;
          }
          finally
          {
            m += c.Next.F;
            if (((int)(long)i12 * a0[(i12 & 0x7fffffff) % (a0.Length | 1)]) > (((i7 >= i12) ? (int)m : i7) << 12)) a0 = a0;
          }
        }
        for (int i15 = 0, u15 = a0.Length; i15 < u15; i15++)
        {
          int v16 = a0.Length;
          a0[(i7 + v16) & 15] = unchecked((ushort)(100));
          a0 = a0;
          a1 = a1;
        }
      }
      catch (Exception)
      {
        if (c.By[(i7 - 1) & 15] >= c.Next.F)
        {
          try
          {
            c.Next.A[(int)((uint)i7 / 2) & 15] -= (n & 7);
            a0[(n) & 15] = unchecked((ushort)(a1[i7]));
            c.A = SA;
          }
          catch (DivideByZeroException)
          {
            if ((c.D[i7] != 1.5 && n != (n & n))) continue;
          }
          if (c.D[(n) & 15] != 1.5) break;
        }
        else
        {
          try
          {
            m += a0[(m) & 15];
            Mix(c);
          }
          catch (DivideByZeroException)
          {
            if (-1 < a0[i7]) return m + m;
            n = a1[i7];
          }
        }
      }
      m -= c.F;
    }
    return m;
  }
  static async Task R186(int r) { seed = (uint)(186 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => x); var a2 = Mk(r, x => (ushort)x); var a3 = Mk(r, x => (uint)x * 4000); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M186(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("186 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M186(byte[] a0, Span<int> a1, ushort[] a2, uint[] a3, C c, int n, int m)
  {
    for (int i1 = 0, u1 = c.By.Length; i1 < u1; i1++)
    {
      for (int i2 = 0, u2 = a1.Length; i2 < u2; i2++)
      {
        n += (m ^ c.A[i2]);
        for (int i3 = 0, u3 = Math.Min(n, 15); i3 < u3; i3++)
        {
          try
          {
            m += 1;
            m += (c.Str[c.Str.Length - 1 - i2] / (a1[(n * 2) & 15] | 1));
            {
              ref byte r4 = ref a0[i1];
              r4 += unchecked((byte)((100 & ((i3 <= i2) ? (int)i3 : i1)))); m += (int)r4;
            }
          }
          catch (NullReferenceException)
          {
            if (a0[(n) & 15] > a2[(m) & 15]) break;
            int v5 = (n + m);
          }
          a3[i2] = unchecked((uint)(a1[i1 + 1]));
        }
      }
    }
    int v6 = a0[(m) & 15];
    if (100 == a0[(n) & 15]) return m + RO[(n) & 15];
    Span<int> v7 = a1;
    for (int i8 = 0, u8 = a2.Length; i8 < u8; i8++)
    {
      for (int i9 = 0, u9 = SL.Length - 1; i9 < u9; i9++)
      {
        {
          ref byte r10 = ref a0[i9];
          a0 = a0;
          r10 += unchecked((byte)(n)); m += (int)r10;
        }
      }
    }
    return m;
  }
  static async Task R187(int r) { seed = (uint)(187 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a2 = Mk(r, x => Mk(r, y => y + x)); var a3 = Mk(r, x => x); var a4 = Mk(r, x => (sbyte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M187(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("187 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M187(int[] a0, S[] a1, int[][] a2, int[] a3, sbyte[] a4, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < (n & 15))
    {
      int v2 = a3[(i1 & 7)];
      for (int i3 = 0, u3 = a4.Length; i3 < u3; i3++)
      {
        {
          ref int r4 = ref RO[(int)((uint)i3 / 2) & 15];
          r4 += RO.Length; m += (int)r4;
        }
        foreach (var e5 in a0)
        {
          int v6 = e5;
          try
          {
            m += c.D.Length;
            m += 0;
            c.Next.A[i1] = a2[(i3 + 1) & 15][i3];
          }
          catch (NullReferenceException)
          {
            m += a0.Length;
          }
          m += c.B[(i1 & 0x7fffffff) % (c.B.Length | 1)].A;
        }
        if ((uint)i1 < (uint)a3.Length)
        {
          long[] v7 = SL;
        }
      }
      for (int i8 = 0; i8 < a2.Length; i8 += 2)
      {
        int v9 = 1;
      }
      for (int i10 = 0; i10 < Math.Min(n, 14); i10 += 1)
      {
        {
          ref int r11 = ref a0[i1];
          a0 = a3;
          r11 += a1[m + 1].A; m += (int)r11;
        }
        foreach (var e12 in SA)
        {
          int v13 = e12;
          m += ((a3[(m) & 15] >= (i1 + m)) ? (int)H2(a0[i10]) : ((v2 <= i1) ? (int)n : (int)a1[i1].B));
        }
        for (int i14 = 0; i14 < a1.Length; i14 += 3)
        {
          Mix(c);
          try
          {
            v2 = a1[i14].A;
            v2 -= m;
          }
          catch (Exception)
          {
            if (a4[(i10 + v2) & 15] <= a3[i14]) break;
            a0[i10] ^= (a1[i1].A + a2[^1][(i14 - 1) & 15]);
          }
          m += H2(n);
        }
        try
        {
          a2[(n + n) & 15][(int)((uint)i10 / 2) & 15] = ((i1 >= i1) ? (int)a1[(int)((uint)i1 / 2) & 15].A : 7);
          {
            ref S r15 = ref a1[a1.Length - 1 - (m & 7)];
            a1 = a1;
            r15.B += a1.Length; m += (int)r15.B;
          }
          for (int i16 = Math.Min(n, 14) - 1; i16 >= 0; i16--)
          {
            n ^= c.Next.F;
            m += a3[(int)((uint)i1 / 2) & 15];
            a1[(i10 - 1) & 15].C = unchecked((byte)(((n ^ i16) - (v2 - i1))));
          }
        }
        catch (NullReferenceException)
        {
          for (int i17 = 0; i17 < a1.Length; i17 += 1)
          {
            a2[i17][i10] = ((n + i1) >> 0);
            n = (int)unchecked((byte)(n));
            m += m;
            m += n;
          }
          v2 += i1;
        }
      }
    }
    return m;
  }
  static async Task R188(int r) { seed = (uint)(188 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a2 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M188(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("188 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M188(short[] a0, string[] a1, C[] a2, C c, int n, int m)
  {
    for (int i1 = 0, u1 = Math.Min(a2.Length, n); i1 < u1; i1++)
    {
      m -= c.D.Length;
      if ((uint)i1 < (uint)c.By.Length) break;
      a0[(i1 & 7)] = unchecked((short)((int)SL[(i1 - 1) & 15]));
    }
    m = (RO[(n & 7)] % (m | 1));
    n = ((n >> 1) | n);
    string[] v2 = a1;
    n += m;
    a0[n + 1] ^= unchecked((short)(((int)c.B[(n) & 15].B - (n * n))));
    return m;
  }
  static async Task R189(int r) { seed = (uint)(189 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x * 3L); var a1 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var a2 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M189(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("189 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M189(long[] a0, S[] a1, int[] a2, C c, int n, int m)
  {
    for (int i1 = 0, u1 = SL.Length; i1 < u1; i1++)
    {
      SA = c.A;
      for (int i2 = 0; i2 < a2.Length + 1; i2 += 3)
      {
        a1[i1].B = a0[i1];
      }
    }
    try
    {
      string v3 = c.Str;
      S v4 = a1[(n) & 15]; v4.A += 7; a1[(n) & 15] = v4; m ^= v4.A;
    }
    catch (Exception)
    {
      n += c.A.Length;
      string v5 = c.Str;
    }
    finally
    {
      for (int i6 = Math.Min(a0.Length, n) - 1; i6 >= 0; i6--)
      {
        n -= a1[i6].A;
        for (int i7 = 0; i7 < Math.Min(n, 14); i7 += 1)
        {
          try
          {
            m += a2[(i6 + 1) & 15];
            if ((1 << 29) <= (int)(a0[(n) & 15] + SL[(i6 * 2) & 15])) continue;
          }
          catch (NullReferenceException)
          {
            if (100 > c.B.Length) a2 = a2;
            m = (i6 >> 5);
          }
        }
        n -= a2[i6];
        if (H1(a2.Length) >= c.B[(m) & 15].A) continue;
      }
    }
    return m;
  }
  static async Task R190(int r) { seed = (uint)(190 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : (object)x); var a1 = Mk(r, x => x % 7 == 0 && r % 3 == 0 ? null : MkC(r)); var a2 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M190(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("190 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M190(object[] a0, C[] a1, int[] a2, C c, int n, int m)
  {
    foreach (var e1 in a0)
    {
      a1[(n) & 15].F = n;
    }
    foreach (var e2 in a0)
    {
      for (int i3 = 0; i3 < Math.Min(c.B.Length, n); i3 += 1)
      {
        a1[(n) & 15].F = 100;
      }
    }
    if ((uint)m < (uint)a2.Length)
    {
      int v4 = 100;
      m += RO.Length;
    }
    else
    {
      if (RO.Length < c.Str.Length) a0 = a0;
    }
    S v5 = c.B[(n) & 15]; v5.A += ((m - m) & a2[(int)((uint)m / 2) & 15]); c.B[(n - 1) & 15] = v5; m ^= v5.A;
    for (int i6 = 1; i6 < (m & 7); i6 += 1)
    {
      if ((uint)i6 < (uint)c.Str.Length) a2 = a2;
      a1[i6].F = (c.Next.A[m + 1] & (m + n));
      S v7 = c.B[i6]; v7.A += a1[(m) & 15].F; c.B[i6] = v7; m ^= v7.A;
      {
        ref int r8 = ref a2[(m) & 15];
        r8 += i6; m += (int)r8;
      }
    }
    for (int i9 = 1; i9 < Math.Min(n, 15); i9 += 1)
    {
      foreach (var e10 in c.A)
      {
        int v11 = e10;
        for (int i12 = 0, u12 = Math.Min(c.Next.A.Length, n); i12 < u12; i12++)
        {
          long v13 = SL[i9];
          n -= (a1.Length + (m - (int)unchecked((short)(i12))));
          c.D[i12] += c.B[i9].C;
        }
      }
      try
      {
        int i14 = -1; while (++i14 < (n & 15))
        {
          n = c.F;
          try
          {
            if (a2[i14] > (int)unchecked((byte)(i9))) continue;
          }
          catch (DivideByZeroException)
          {
            m += i14;
            a1[i14].F -= H2((i9 & n));
          }
          int i15 = -1; while (++i15 < a0.Length - 1)
          {
            SA[(i15 * 2) & 15] = (a1[i9].F * a2[i14 - 1]);
            m += ((c.Str[i14] != ((i15 < i9) ? (int)i15 : n)) ? (int)a2[(m & 7)] : a2[i14]);
            S v16 = c.B[i9]; v16.A += a0.Length; c.B[i9] = v16; m ^= v16.A;
            c.D[i9] += a2[i15];
          }
          a1[(i9 + 1) & 15].F = (a0.Length >> 12);
        }
      }
      catch (NullReferenceException)
      {
        if ((uint)i9 < (uint)a2.Length)
        {
          a1[i9].F ^= c.Str[i9];
          if (c.By[i9] == c.By[(m) & 15]) return m + (int)SL[(m) & 15];
        }
        string v17 = c.Str;
      }
    }
    return m;
  }
  static async Task R191(int r) { seed = (uint)(191 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => (sbyte)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M191(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("191 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M191(string[] a0, ReadOnlySpan<byte> a1, sbyte[] a2, C c, int n, int m)
  {
    foreach (var e1 in a2)
    {
      int v2 = e1;
      for (int i3 = 0; i3 < (n & 15); i3 += 1)
      {
        c.F = a0.Length;
        ReadOnlySpan<byte> v4 = a1.Slice(0);
        try
        {
          {
            ref byte r5 = ref c.By[(v2 - 1) & 15];
            r5 += unchecked((byte)(a2[i3])); m += (int)r5;
          }
          sbyte[] v6 = a2;
          v6[(i3 + 1) & 15] ^= unchecked((sbyte)(c.Str[(i3 & 7)]));
        }
        catch (NullReferenceException)
        {
          m = (c.Str[i3] + n);
        }
        finally
        {
          a0[i3] = null;
        }
        a0 = a0;
      }
      string v7 = c.Str;
      {
        ref long r8 = ref SL[(n) & 15];
        r8 += a1[a1.Length - 1 - (n & 7)]; m += (int)r8;
      }
    }
    a2[(m) & 15] = unchecked((sbyte)(((int)unchecked((byte)(n)) / ((m & n) | 1))));
    m -= RO[(n) & 15];
    a2[^2] = unchecked((sbyte)(a2.Length));
    int i9 = -1; while (++i9 < a2.Length - 1)
    {
      for (int i10 = 2; i10 < Math.Min(a1.Length, n); i10 += 1)
      {
        {
          ref int r11 = ref c.A[i10];
          r11 += -1; m += (int)r11;
        }
        m += a2[(m + n) & 15];
        ReadOnlySpan<byte> v12 = a1;
        {
          ref int r13 = ref RO[(n) & 15];
          r13 += (((i10 == n) ? (int)i10 : i10) - i10); m += (int)r13;
        }
      }
      string v14 = c.Str;
      a2[(i9 + 1) & 15] = unchecked((sbyte)((n | v14[i9])));
    }
    return m;
  }
  static async Task R192(int r) { seed = (uint)(192 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (uint)x * 4000); var a1 = Mk(r, x => x); var a2 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a3 = Mk(r, x => Mk(r, y => y + x)); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M192(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("192 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M192(uint[] a0, int[] a1, string a2, int[][] a3, C c, int n, int m)
  {
    int i1 = 0; while (i1++ < (n & 15) - 1)
    {
      m += SI;
      int[][] v2 = a3;
      int v3 = c.Next.F;
      S v4 = c.B[(i1 & 0x7fffffff) % (c.B.Length | 1)]; v4.A += a2[(n) & 15]; c.B[i1] = v4; m ^= v4.A;
    }
    a0[(m) & 15] -= unchecked((uint)(n));
    if (a2[(n) & 15] >= c.F)
    {
      int[] v5 = a1;
    }
    else
    {
      foreach (var e6 in a2)
      {
        int v7 = e6;
        for (int i8 = 0; i8 < a3.Length; i8 += 1)
        {
          a3 = a3;
        }
        if (m < a1[(v7 & 0x7fffffff) % (a1.Length | 1)])
        {
          c.Next.F++;
        }
        a2 = a2;
      }
      Mix(c);
    }
    if ((uint)n < (uint)a1.Length) return m + (a1[(m + m) & 15] % ((m - n) | 1));
    long[] v9 = SL;
    int i10 = -1; while (++i10 < Math.Min(n, 14))
    {
      a1[(i10 - 1) & 15] = a1[(i10 - 1) & 15];
      if (i10 > a2[(i10 + n) & 15])
      {
        for (int i11 = a0.Length - 1 - 1; i11 >= 0; i11--)
        {
          try
          {
            if (c.Next.F <= c.Next.F) continue;
          }
          catch (Exception)
          {
            v9[i11] += a0[i10];
            if ((uint)i10 < (uint)a2.Length) break;
          }
        }
        for (int i12 = 2; i12 < v9.Length; i12 += 1)
        {
          m += c.Str[i10];
          n += v9.Length;
        }
      }
      S v13 = c.B[i10]; v13.A += c.A[(n * 2) & 15]; c.B[i10] = v13; m ^= v13.A;
      {
        ref long r14 = ref SL[(i10 * 2) & 15];
        r14 += SA[(m) & 15]; m += (int)r14;
      }
    }
    return m;
  }
  static async Task R193(int r) { seed = (uint)(193 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x); var a1 = Mk(r, x => (byte)x); var a2 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M193(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("193 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M193(Span<int> a0, ReadOnlySpan<byte> a1, int[] a2, C c, int n, int m)
  {
    for (int i1 = 1; i1 < a1.Length; i1 += 2)
    {
      a1 = a1;
    }
    for (int i2 = 0; i2 < (n & 15); i2 += 1)
    {
      for (int i3 = 2; i3 < a2.Length; i3 += 1)
      {
        try
        {
          try
          {
            if (a2[i3] > m) break;
          }
          finally
          {
            n = a2[a2.Length - 1 - (m & 7)];
            m += i2;
          }
          try
          {
            a0 = a0;
            if (i2 != n) break;
            SA[i2] -= ((n > i3) ? (int)n : a0.Length);
          }
          catch (IndexOutOfRangeException)
          {
            S v4 = c.B[i2]; v4.A += a1.Length; c.B[(m) & 15] = v4; m ^= v4.A;
          }
          finally
          {
            m += a0[i2];
            m += (a2[(i3 - 1) & 15] % (a1[(i3 + 1) & 15] | 1));
          }
        }
        finally
        {
          try
          {
            int v5 = (int)SL[i3];
            a0[(v5) & 15] -= (100 & a1[i2]);
          }
          finally
          {
            a0[i2] = 2;
          }
          for (int i6 = 0, u6 = a1.Length + 1; i6 < u6; i6++)
          {
            m += (c.Next.A[^2] | a2[i2]);
            c.A[(i3 & 7)] = m;
          }
        }
        long v7 = SL[i3];
      }
    }
    a2[^1] ^= 0;
    RO[(n) & 15] += (n >> 15);
    for (int i8 = 2; i8 < c.By.Length - 1; i8 += 2)
    {
      a2[(n) & 15] = ((i8 >> 25) % (a0[i8] | 1));
      if ((uint)i8 < (uint)c.A.Length) continue;
      n -= a2[i8 - 1];
      m -= SA.Length;
    }
    return m;
  }
  static async Task R194(int r) { seed = (uint)(194 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => x * 3L); var a2 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a3 = Mk(r, x => (byte)x); var a4 = Mk(r, x => (uint)x * 4000); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M194(a0, a1, a2, a3, a4, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); AddO(a4); Console.WriteLine("194 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M194(ReadOnlySpan<byte> a0, long[] a1, string a2, byte[] a3, uint[] a4, C c, int n, int m)
  {
    for (int i1 = 0, u1 = a1.Length; i1 < u1; i1++)
    {
      if (a2 == null) continue;
      a1[i1] -= a4[i1];
      for (int i2 = 0; i2 < a4.Length; i2 += 3)
      {
        n += -1;
        if (c.By != null) continue;
        n -= H2(a0[(n + 1) & 15]);
        int i3 = -1; while (++i3 < Math.Min(n, 14))
        {
          m ^= (int)unchecked((ushort)(0));
          m += H1(a1.Length);
          m -= 1;
          a1[i2] += ((a4[i1] ^ a1[i1]) - (long)i2);
        }
      }
    }
    int i4 = 0; while (i4++ < Math.Min(a3.Length, n) - 1)
    {
      for (int i5 = 0; i5 < Math.Min(n, 14); i5 += 2)
      {
        SI = m;
        foreach (var e6 in c.A)
        {
          int v7 = e6;
          int v8 = a3.Length;
        }
        foreach (var e9 in a2)
        {
          int v10 = e9;
          m += a3[(i4 + m) & 15];
        }
        uint[] v11 = a4;
      }
      for (int i12 = 0; i12 < a3.Length; i12 += 1)
      {
        long v13 = SL[(n) & 15];
        S v14 = c.B[c.B.Length - 1 - i4]; v14.A += a0[i12]; c.B[(i12 & 7)] = v14; m ^= v14.A;
        m += ((SA[(n) & 15] & a3[(i12 * 2) & 15]) * (a4.Length * (int)(long)n));
      }
    }
    return m;
  }
  static async Task R195(int r) { seed = (uint)(195 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (ushort)x); var a1 = Mk(r, x => new S { A = x, B = -x, C = (byte)x }); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M195(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("195 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M195(ushort[] a0, S[] a1, C c, int n, int m)
  {
    for (int i1 = 0; i1 < (n & 15); i1 += 1)
    {
      for (int i2 = 0; i2 < a0.Length; i2 += 1)
      {
        for (int i3 = RO.Length - 1 - 1; i3 >= 0; i3--)
        {
          a1[a1.Length - 1 - i1].A = (int)unchecked((short)(a0[(n) & 15]));
          m = m;
          try
          {
            a0[(int)((uint)i3 / 2) & 15] = unchecked((ushort)((((m >= i1) ? (int)m : m) * a0[(i3 & 0x7fffffff) % (a0.Length | 1)])));
            S v4 = c.B[i2]; v4.A += a0[(i3 + 1) & 15]; c.B[(i2 - 1) & 15] = v4; m ^= v4.A;
          }
          catch (Exception)
          {
            a0[a0.Length - 1 - (n & 7)] -= unchecked((ushort)(a1.Length));
            n += a0.Length;
          }
        }
        m = ((a0[i1] >> 0) + m);
      }
    }
    for (int i5 = 1; i5 < a0.Length; i5 += 1)
    {
      int v6 = SL.Length;
    }
    {
      ref S r7 = ref a1[(n * 2) & 15];
      a1 = a1;
      r7.A += a0.Length; m += (int)r7.A;
    }
    c.A[(n + 1) & 15] = a1[(n & 0x7fffffff) % (a1.Length | 1)].A;
    Mix(c);
    a0[(m) & 15] = unchecked((ushort)(0));
    if ((uint)m < (uint)a1.Length)
    {
      c.A = SA;
      a1[(m) & 15].B = a1[(n) & 15].B;
    }
    m += ((int)unchecked((short)(SI)) + (n + (n * n)));
    return m;
  }
  static async Task R196(int r) { seed = (uint)(196 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (short)x); var a1 = Mk(r, x => Mk(r, y => y + x)); var a2 = Mk(r, x => (byte)x); var a3 = Mk(r, x => (uint)x * 4000); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M196(a0, a1, a2, a3, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); AddO(a3); Console.WriteLine("196 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M196(short[] a0, int[][] a1, byte[] a2, uint[] a3, C c, int n, int m)
  {
    for (int i1 = 0; i1 < (n & 15); i1 += 2)
    {
      n -= c.B.Length;
    }
    for (int i2 = 0; i2 < c.B.Length - 1; i2 += 1)
    {
      try
      {
        if (a3.Length >= a1[(m) & 15][(n) & 15]) return m + a3.Length;
        m += (int)unchecked((ushort)(a0[i2]));
        {
          ref byte r3 = ref a2[(m) & 15];
          r3 += unchecked((byte)(m)); m += (int)r3;
        }
      }
      catch (DivideByZeroException)
      {
        a2[^2] = unchecked((byte)(a1[2][(n) & 15]));
        n += (((m == i2 || (uint)i2 < (uint)a2.Length)) ? (int)(1 ^ a2.Length) : (int)c.B[(i2 + i2) & 15].B);
      }
      foreach (var e4 in a0)
      {
        int v5 = e4;
        v5 -= (a2.Length ^ (i2 + a0[(i2 + 1) & 15]));
        a0[i2] = unchecked((short)(n));
      }
      foreach (var e6 in a2)
      {
        int v7 = e6;
        try
        {
          v7 += n;
          {
            ref byte r8 = ref c.By[i2];
            r8 += unchecked((byte)((int)a3[a3.Length - 1 - (n & 7)])); m += (int)r8;
          }
          for (int i9 = (n & 15) - 1; i9 >= 0; i9--)
          {
            n = ((a1[i2][i2] > 100) ? (int)c.F : (RO[i2] | a2[i2]));
            n ^= a2[i9];
            v7 -= (int)unchecked((byte)(H1(c.Next.A[(int)((uint)i2 / 2) & 15])));
            n ^= m;
          }
        }
        catch (DivideByZeroException)
        {
          m += 255;
          S v10 = c.B[i2]; v10.A += (2 - 0); c.B[i2] = v10; m ^= v10.A;
        }
        n = c.A[i2];
        try
        {
          a3[i2] = unchecked((uint)(c.A[c.A.Length - 1 - i2]));
          S v11 = c.B[i2]; v11.A += a2[i2]; c.B[(n + 1) & 15] = v11; m ^= v11.A;
          if (RO[i2] > ((i2 < m) ? (int)i2 : a0[i2])) a3 = null;
        }
        finally
        {
          a1[i2][(int)((uint)i2 / 2) & 15] = (a3.Length | a0.Length);
        }
      }
    }
    return m;
  }
  static async Task R197(int r) { seed = (uint)(197 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (short)x); var a1 = (r % 3 != 0 ? "a string of 16 c" : Rn(20) == 0 ? null : "The quick brown fox".Substring(Rn(9))); var a2 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M197(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("197 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M197(short[] a0, string a1, string[] a2, C c, int n, int m)
  {
    for (int i1 = (m & 7) - 1; i1 >= 0; i1--)
    {
      c.By[i1] = unchecked((byte)(c.Str[i1]));
      try
      {
        a2 = new string[16];
        if (SI != i1)
        {
          for (int i2 = 1; i2 < Math.Min(n, 15); i2 += 1)
          {
            S v3 = c.B[(n) & 15]; v3.A += ((n / (i2 | 1)) * a1[2]); c.B[(n & 0x7fffffff) % (c.B.Length | 1)] = v3; m ^= v3.A;
            a1 = c.Str;
          }
          m += (((int)SL[(m) & 15] > a0[i1]) ? (int)a1[(m) & 15] : H2(a1[(m) & 15]));
        }
        a0[a0.Length - 1 - i1] = unchecked((short)(H2(SI)));
      }
      catch (DivideByZeroException)
      {
        string[] v4 = a2;
      }
      m = a1[(n) & 15];
      try
      {
        long v5 = c.B[i1].B;
        a0[i1] = unchecked((short)((c.By[i1] ^ n)));
      }
      catch (NullReferenceException)
      {
        S v6 = c.B[i1]; v6.A += a0[i1]; c.B[i1] = v6; m ^= v6.A;
      }
      finally
      {
        if (n <= a0[0]) a0 = a0;
      }
    }
    return m;
  }
  static async Task R198(int r) { seed = (uint)(198 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => (byte)x); var a1 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a2 = Mk(r, x => (ushort)x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M198(a0, a1, a2, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); AddO(a2); Console.WriteLine("198 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M198(byte[] a0, string[] a1, ushort[] a2, C c, int n, int m)
  {
    foreach (var e1 in a2)
    {
      int v2 = e1;
      int v3 = ((m & (int)unchecked((sbyte)(n))) % (n | 1));
    }
    for (int i4 = 0; i4 < a2.Length; i4 += 1)
    {
      if (a1 != null) continue;
      for (int i5 = 0; i5 < a0.Length + 1; i5 += 1)
      {
        a2 = new ushort[16];
        a0[(i4 - 1) & 15] ^= unchecked((byte)(a0[(n) & 15]));
        if (a1[i4] != null) m += 3;
      }
    }
    for (int i6 = 0; i6 < Math.Min(c.Str.Length, n); i6 += 2)
    {
      a2[i6] -= unchecked((ushort)(a0.Length));
      a0[1] -= unchecked((byte)(i6));
      for (int i7 = 0; i7 < (m & 7); i7 += 2)
      {
        int v8 = -1;
        a2[i6] = unchecked((ushort)(n));
        m += a0[i7 - 1];
      }
      m += m;
    }
    int i9 = -1; while (++i9 < a1.Length)
    {
      m ^= m;
    }
    return m;
  }
  static async Task R199(int r) { seed = (uint)(199 * 1000 + r); h = 14695981039346656037; SA = Mk(r, x => x); SL = Mk(r, x => (long)x); SI = Rn(9); C c = MkC(r); c.Next = MkC(r); c.Next.Next = c; var a0 = Mk(r, x => x % 3 == 0 ? null : x.ToString()); var a1 = Mk(r, x => x); var n = Rn(18); var m = Rn(18); string res;
    try { res = (M199(a0, a1, c, n, m)).ToString(); } catch (Exception e) { res = e.GetType().Name; }
    AddC(c, 2); AddO(SA); AddO(SL); Add(SI); AddO(a0); AddO(a1); Console.WriteLine("199 " + r + " " + res + " " + h.ToString("x")); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int M199(string[] a0, int[] a1, C c, int n, int m)
  {
    int i1 = -1; while (++i1 < a0.Length)
    {
      for (int i2 = 0, u2 = a1.Length - 1; i2 < u2; i2++)
      {
        m = c.F;
        a1[i1] = (i2 * a1.Length);
        if (a0[(i2 + 1) & 15] != null) m += 3;
        c.By[^1] = unchecked((byte)(a0.Length));
      }
      string[] v3 = a0;
      if ((((n != m) ? (int)i1 : i1) - v3.Length) != ((i1 - n) & c.Next.F))
      {
        m -= v3.Length;
        n -= ((a1[i1] / (SA[(i1 + m) & 15] | 1)) % ((int)unchecked((sbyte)(a1[(n) & 15])) | 1));
      }
      try
      {
        int v4 = (a1[i1] & c.By[(i1 + m) & 15]);
        m -= v4;
      }
      catch (NullReferenceException)
      {
        string[] v5 = a0;
      }
    }
    return m;
  }
}
