using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Threading; using System.Threading.Tasks; using System.Numerics;
using Vec2 = System.Numerics.Vector2;
using Vec3 = System.Numerics.Vector3;
using Vec4 = System.Numerics.Vector4;
using VecI = System.Numerics.Vector<int>;
using VecD = System.Numerics.Vector<double>;
using V64 = System.Runtime.Intrinsics.Vector64<int>;
using V128 = System.Runtime.Intrinsics.Vector128<long>;
using V256 = System.Runtime.Intrinsics.Vector256<float>;
using I128 = System.Int128;
using Dec = decimal;
#pragma warning disable
[StructLayout(LayoutKind.Sequential)] public struct S0 { public I128 f0; public V256 f1;
  public S0(int s) { this = default; f0 = Mk.I128(s + 0); f1 = Mk.V256(s + 1); }
  public int Inst(int a) { P.H(f0); P.H(f1); return a + 0; }
  public S0 WithFirst(I128 v) { S0 t = this; t.f0 = v; return t; } }
[StructLayout(LayoutKind.Sequential)] public struct S1 { public byte f0; public Vec3 f1;
  public S1(int s) { this = default; f0 = Mk.Byte(s + 0); f1 = Mk.Vec3(s + 1); }
  public int Inst(int a) { P.H(f0); P.H(f1); return a + 1; }
  public S1 WithFirst(byte v) { S1 t = this; t.f0 = v; return t; } }
[StructLayout(LayoutKind.Sequential)] public struct S2 { public float f0;
  public S2(int s) { this = default; f0 = Mk.Float(s + 0); }
  public int Inst(int a) { P.H(f0); return a + 2; }
  public S2 WithFirst(float v) { S2 t = this; t.f0 = v; return t; } }
[StructLayout(LayoutKind.Sequential)] public struct S3 { public int f0; public char f1; public short f2; public int f3; public int f4; public ushort f5;
  public S3(int s) { this = default; f0 = Mk.Int(s + 0); f1 = Mk.Char(s + 1); f2 = Mk.Short(s + 2); f3 = Mk.Int(s + 3); f4 = Mk.Int(s + 4); f5 = Mk.Ushort(s + 5); }
  public int Inst(int a) { P.H(f0); P.H(f1); P.H(f2); P.H(f3); P.H(f4); P.H(f5); return a + 3; }
  public S3 WithFirst(int v) { S3 t = this; t.f0 = v; return t; } }
[StructLayout(LayoutKind.Sequential)] public struct S4 { public sbyte f0;
  public S4(int s) { this = default; f0 = Mk.Sbyte(s + 0); }
  public int Inst(int a) { P.H(f0); return a + 4; }
  public S4 WithFirst(sbyte v) { S4 t = this; t.f0 = v; return t; } }
public struct S5 { public long f0; public string f1;
  public S5(int s) { this = default; f0 = Mk.Long(s + 0); f1 = Mk.String(s + 1); }
  public int Inst(int a) { P.H(f0); P.H(f1); return a + 5; }
  public S5 WithFirst(long v) { S5 t = this; t.f0 = v; return t; } }
[StructLayout(LayoutKind.Sequential, Pack=1)] public struct S6 { public float f0; public uint f1; public float f2; public int f3; public float f4; public int f5;
  public S6(int s) { this = default; f0 = Mk.Float(s + 0); f1 = Mk.Uint(s + 1); f2 = Mk.Float(s + 2); f3 = Mk.Int(s + 3); f4 = Mk.Float(s + 4); f5 = Mk.Int(s + 5); }
  public int Inst(int a) { P.H(f0); P.H(f1); P.H(f2); P.H(f3); P.H(f4); P.H(f5); return a + 6; }
  public S6 WithFirst(float v) { S6 t = this; t.f0 = v; return t; } }
[StructLayout(LayoutKind.Sequential, Pack=1)] public struct S7 { public S0 n; public byte f0;
  public S7(int s) { this = default; n = Mk.S0(s + 0); f0 = Mk.Byte(s + 1); }
  public int Inst(int a) { P.H(n); P.H(f0); return a + 7; }
  public S7 WithFirst(S0 v) { S7 t = this; t.n = v; return t; } }
[StructLayout(LayoutKind.Sequential)] public struct S8 { public bool f0; public char f1; public sbyte f2; public sbyte f3; public S7 n;
  public S8(int s) { this = default; f0 = Mk.Bool(s + 0); f1 = Mk.Char(s + 1); f2 = Mk.Sbyte(s + 2); f3 = Mk.Sbyte(s + 3); n = Mk.S7(s + 4); }
  public int Inst(int a) { P.H(f0); P.H(f1); P.H(f2); P.H(f3); P.H(n); return a + 8; }
  public S8 WithFirst(bool v) { S8 t = this; t.f0 = v; return t; } }
static class Mk {
 public static byte Byte(int s) => unchecked((byte)(s * -7046029254386353131L >> 7));
 public static sbyte Sbyte(int s) => unchecked((sbyte)(s * -7046029254386353131L >> 7));
 public static short Short(int s) => unchecked((short)(s * -7046029254386353131L >> 7));
 public static ushort Ushort(int s) => unchecked((ushort)(s * -7046029254386353131L >> 7));
 public static char Char(int s) => unchecked((char)(s * 773));
 public static int Int(int s) => unchecked((int)(s * -7046029254386353131L >> 7));
 public static uint Uint(int s) => unchecked((uint)(s * -7046029254386353131L >> 7));
 public static long Long(int s) => unchecked((long)(s * -7046029254386353131L >> 7));
 public static ulong Ulong(int s) => unchecked((ulong)(s * -7046029254386353131L >> 7));
 public static float Float(int s) => (s * 0.75f) - 3f;
 public static double Double(int s) => (s * 1.25) - 7;
 public static bool Bool(int s) => (s & 1) != 0;
 public static object Object(int s) => (s % 3) switch { 0 => null, 1 => (object)s, _ => "o" + s }; public static string String(int s) => (s % 4) == 0 ? null : "s" + s;
 public static S0 S0(int s) => new S0(s);
 public static S1 S1(int s) => new S1(s);
 public static S2 S2(int s) => new S2(s);
 public static S3 S3(int s) => new S3(s);
 public static S4 S4(int s) => new S4(s);
 public static S5 S5(int s) => new S5(s);
 public static S6 S6(int s) => new S6(s);
 public static S7 S7(int s) => new S7(s);
 public static S8 S8(int s) => new S8(s);
 public static Vec2 Vec2(int s) => new Vec2(s, s + 1);
 public static Vec3 Vec3(int s) => new Vec3(s, s * 2, s - 3);
 public static Vec4 Vec4(int s) => new Vec4(s, 1, s * 3, s - 3);
 public static VecI VecI(int s) => new VecI(s) + System.Numerics.Vector<int>.Indices;
 public static VecD VecD(int s) => new VecD(s * 0.5) + System.Numerics.Vector<double>.Indices;
 public static V64 V64(int s) => System.Runtime.Intrinsics.Vector64.Create(s, s + 5);
 public static V128 V128(int s) => System.Runtime.Intrinsics.Vector128.Create((long)s, s * -7L);
 public static V256 V256(int s) => System.Runtime.Intrinsics.Vector256.Create((float)s) + System.Runtime.Intrinsics.Vector256<float>.Indices;
 public static I128 I128(int s) => new Int128((ulong)s, (ulong)(s * 31));
 public static Dec Dec(int s) => s * 1.25m;
}
public unsafe struct FB0 { public int a; public fixed int b[7]; public int c; } public unsafe struct FB1 { public fixed byte b[33]; public long c; } public unsafe struct FB2 { public short a; public fixed double b[5]; } public struct SA { public int a; public V128 v; public long b; } interface IA { int AV(int a, V128 b, byte c, I128 d); } class KA : IA { public int f = 3; public virtual int AV(int a, V128 b, byte c, I128 d) { P.H(b); return a; } [MethodImpl(MethodImplOptions.NoInlining)] public int AN(int a, V128 b, byte c, I128 d) { P.H(d); P.H(b); return a + f; } } class KB : KA { public override int AV(int a, V128 b, byte c, I128 d) { P.H(f); P.H(b); P.H(c); P.H(d); return a - c; } }
interface IK { S0 V0(S0 a, int b); S1 V1(S1 a, int b); S2 V2(S2 a, int b); S3 V3(S3 a, int b); }
unsafe partial class K0 : IK { public int kf = 5; public S0 kfS0; public S1 kfS1; public S2 kfS2; public S3 kfS3; public S4 kfS4; public S5 kfS5; public S6 kfS6; public S7 kfS7; public S8 kfS8;
  public virtual S0 V0(S0 a, int b) { P.H(b + kf); kfS0 = a; return a; }
  public virtual S1 V1(S1 a, int b) { P.H(b + kf); kfS1 = a; return a; }
  public virtual S2 V2(S2 a, int b) { P.H(b + kf); kfS2 = a; return a; }
  public virtual S3 V3(S3 a, int b) { P.H(b + kf); kfS3 = a; return a; }
}
class K1 : K0 {
  public override S0 V0(S0 a, int b) { kf += b; S0 t = a; t.f0 = Mk.I128(b); return kf > 7 ? t : a; }
  public override S1 V1(S1 a, int b) { kf += b; S1 t = a; t.f0 = Mk.Byte(b); return kf > 7 ? t : a; }
  public override S2 V2(S2 a, int b) { kf += b; S2 t = a; t.f0 = Mk.Float(b); return kf > 7 ? t : a; }
  public override S3 V3(S3 a, int b) { kf += b; S3 t = a; t.f0 = Mk.Int(b); return kf > 7 ? t : a; }
}
static unsafe class Nat {
 [DllImport("fz")] public static extern S2 NS2_0(float a0);
 [DllImport("fz")] public static extern S2 RS2(S2* a, int b);
 [DllImport("fz")] public static extern S4 NS4_0(double a0, long a1);
 [DllImport("fz")] public static extern S4 RS4(S4* a, int b);
 [DllImport("fz")] public static extern S6 NS6_0(double a0, S6 a1, float a2, short a3, long a4);
 [DllImport("fz")] public static extern S6 RS6(S6* a, int b);
}
unsafe partial class P {
 public static ulong C; public static int Fuel; public static object O1 = "obj"; public static string Str1 = "str"; public static K0 Kx = new K0(), Ky = new K1();
 [MethodImpl(MethodImplOptions.NoInlining)] public static void HU(ulong v) { C = unchecked((C ^ v) * 1099511628211UL); C ^= C >> 29; }
 public static void H(byte v) => HU(unchecked((ulong)v));
 public static void H(sbyte v) => HU(unchecked((ulong)v));
 public static void H(short v) => HU(unchecked((ulong)v));
 public static void H(ushort v) => HU(unchecked((ulong)v));
 public static void H(char v) => HU(unchecked((ulong)v));
 public static void H(int v) => HU(unchecked((ulong)v));
 public static void H(uint v) => HU(unchecked((ulong)v));
 public static void H(long v) => HU(unchecked((ulong)v));
 public static void H(ulong v) => HU(unchecked((ulong)v));
 public static void H(float v) => HU(float.IsNaN(v) ? 77UL : (ulong)BitConverter.SingleToUInt32Bits(v));
 public static void H(double v) => HU(double.IsNaN(v) ? 78UL : BitConverter.DoubleToUInt64Bits(v));
 public static void H(bool v) => HU(v ? 1UL : 0UL);
 public static void H(string v) { if (v == null) HU(5); else { HU((ulong)v.Length); foreach (char ch in v) HU(ch); } }
 public static void H(object v) { switch (v) { case null: HU(6); break; case string s: H(s); break; case byte x0: HU(20); H(x0); break; case sbyte x1: HU(21); H(x1); break; case short x2: HU(22); H(x2); break; case ushort x3: HU(23); H(x3); break; case char x4: HU(24); H(x4); break; case int x5: HU(25); H(x5); break; case uint x6: HU(26); H(x6); break; case long x7: HU(27); H(x7); break; case ulong x8: HU(28); H(x8); break; case float x9: HU(29); H(x9); break; case double x10: HU(30); H(x10); break; case bool x11: HU(31); H(x11); break; case S0 x12: HU(32); H(x12); break; case S1 x13: HU(33); H(x13); break; case S2 x14: HU(34); H(x14); break; case S3 x15: HU(35); H(x15); break; case S4 x16: HU(36); H(x16); break; case S5 x17: HU(37); H(x17); break; case S6 x18: HU(38); H(x18); break; case S7 x19: HU(39); H(x19); break; case S8 x20: HU(40); H(x20); break; case Vec2 x21: HU(41); H(x21); break; case Vec3 x22: HU(42); H(x22); break; case Vec4 x23: HU(43); H(x23); break; case VecI x24: HU(44); H(x24); break; case VecD x25: HU(45); H(x25); break; case V64 x26: HU(46); H(x26); break; case V128 x27: HU(47); H(x27); break; case V256 x28: HU(48); H(x28); break; case I128 x29: HU(49); H(x29); break; case Dec x30: HU(50); H(x30); break; default: HU(9); break; } }
 public static void H(Vec2 v) { unchecked { H(v.X); H(v.Y); } }
 public static void H(Vec3 v) { unchecked { H(v.X); H(v.Y); H(v.Z); } }
 public static void H(Vec4 v) { unchecked { H(v.X); H(v.Y); H(v.Z); H(v.W); } }
 public static void H(VecI v) { unchecked { for (int i = 0; i < VecI.Count; i++) H(v[i]); } }
 public static void H(VecD v) { unchecked { for (int i = 0; i < VecD.Count; i++) H(v[i]); } }
 public static void H(V64 v) { unchecked { for (int i = 0; i < 2; i++) H(v[i]); } }
 public static void H(V128 v) { unchecked { for (int i = 0; i < 2; i++) H(v[i]); } }
 public static void H(V256 v) { unchecked { for (int i = 0; i < 8; i++) H(v[i]); } }
 public static void H(I128 v) { unchecked { H((ulong)v); H((ulong)(v >> 64)); } }
 public static void H(Dec v) { unchecked { H(v.ToString()); } }
 [MethodImpl(MethodImplOptions.NoInlining)] public static ref T RR<T>(ref T v) => ref v; public static T Nul<T>(T v) where T : struct { T? n = v; return n is T q && n.HasValue ? q : default; } public static T[,] Arr2<T>(T x, T y) { var r = new T[2, 2]; r[1, 0] = x; r[1, 1] = y; return r; }
 public static void H(S0 v) { H(v.f0); H(v.f1); }
 public static void H(S1 v) { H(v.f0); H(v.f1); }
 public static void H(S2 v) { H(v.f0); }
 public static void H(S3 v) { H(v.f0); H(v.f1); H(v.f2); H(v.f3); H(v.f4); H(v.f5); }
 public static void H(S4 v) { H(v.f0); }
 public static void H(S5 v) { H(v.f0); H(v.f1); }
 public static void H(S6 v) { H(v.f0); H(v.f1); H(v.f2); H(v.f3); H(v.f4); H(v.f5); }
 public static void H(S7 v) { H(v.n); H(v.f0); }
 public static void H(S8 v) { H(v.f0); H(v.f1); H(v.f2); H(v.f3); H(v.n); }
 [MethodImpl(MethodImplOptions.NoInlining)] public static bool FG(object o, bool b) { GC.Collect(R0++ % 3 == 0 ? 2 : 0); H(o); return b; } static int R0;
 [MethodImpl(MethodImplOptions.NoInlining)] public static bool FT(bool b) { if (b) throw new InvalidOperationException("filter"); return true; }
 [MethodImpl(MethodImplOptions.NoInlining)] public static bool FN(int a, int b) { try { try { H(a / (b & 7)); if ((a & 3) == 1) throw new ArgumentException(); } catch (ArgumentException e) when (FG(e.GetType().Name, (b & 1) == 0)) { H(1); } } catch (Exception e) when (HR(b) || e is DivideByZeroException) { H(2); } finally { H(3); } return (a & 4) == 0; }
 public static bool Set<T>(ref T r, T v) { r = v; return true; }
 [MethodImpl(MethodImplOptions.NoInlining)] public static void HFB0(FB0 v) { H(v.a); for (int i = 0; i < 7; i++) H(v.b[i]); H(v.c); } public static FB0 MkFB0(int s) { FB0 r = default; r.a = s; r.b[s & 3] = s; r.b[5] = 9; r.c = ~s; return r; }
 public static void HFB1(FB1 v) { for (int i = 0; i < 33; i++) H(v.b[i]); H(v.c); } [MethodImpl(MethodImplOptions.NoInlining)] public static FB1 MkFB1(int s) { FB1 r = default; r.b[s & 31] = (byte)s; r.c = s; return r; }
 public static void HFB2(in FB2 v) { fixed (double* q = v.b) for (int i = 0; i < 5; i++) H(q[i]); H(v.a); } public static FB2 MkFB2(int s) { FB2 r; r.a = (short)s; for (int i = 0; i < 5; i++) r.b[i] = i * 0.5 + s; return r; }
 [MethodImpl(MethodImplOptions.NoInlining)] public static int AL1(int a, V128 b, byte c, I128 d) { H(a); H(b); H(c); H(d); return a ^ c; } public static readonly Func<int, V128, byte, I128, int> AD1 = static (a, b, c, d) => { H(c); H(b); H(d); return a - c; };
 [MethodImpl(MethodImplOptions.NoInlining)] public static int AG<T>(int a, T b, byte c, I128 d) { H((object)b); H(d); return a + c; } [MethodImpl(MethodImplOptions.NoInlining)] public static V128 AR(long a, V128 b, int c) { H(a); return c > 5 ? b : b + b; }
 [MethodImpl(MethodImplOptions.NoInlining)] public static int AS(byte a, V128 b, SA c, int d) { H(a); H(b); H(c.a); H(c.v); H(c.b); return d; } public static KA KA0 = new KB();
 [MethodImpl(MethodImplOptions.AggressiveInlining)] public static int J0_0(int a, int b, string s) { try { try { H(a ^ b); } finally { H(b); } } catch (DivideByZeroException) { H(77); return b; } return a; }
 [MethodImpl(MethodImplOptions.AggressiveInlining)] public static int J0_1(int a, int b, string s) { int c = 0; foreach (int z in JLi) { c += z; if (z == (b & 3)) break; } H(c); return c + b; }
 [MethodImpl(MethodImplOptions.AggressiveInlining)] public static int J0_2(int a, int b, string s) { int c = a + 1; string q = s + a; try { if ((b & 7) == 0) throw new InvalidOperationException(); c += b; H(q); } catch (Exception e) { H(c); H(q); H(e.GetType().Name); c = a; } return c; }
 [MethodImpl(MethodImplOptions.AggressiveInlining)] public static int J0_3(int a, int b, string s) { S1 c = Mk.S1(a & 63); try { H(b); if (((a + b) & 7) == 2) throw new InvalidOperationException(); } finally { H(c); c = default; } try { H(b); } finally { H(a); } return b; }
 [MethodImpl(MethodImplOptions.AggressiveInlining)] public static int J1_0(int a, int b, string s) { if ((Fuel -= 12) < 0) return b; if ((a & 1) == 0) return J0_1(b, b - 1, s); return J0_2(b, a, "q"); }
 public static int J1_1(int a, int b, string s) { if ((Fuel -= 12) < 0) return b; return J0_3(a + 1, b - 1, s); }
 [MethodImpl(MethodImplOptions.AggressiveInlining)] public static int J1_2(int a, int b, string s) { if ((Fuel -= 12) < 0) return b; return J0_0(a, a, s + b); }
 [MethodImpl(MethodImplOptions.AggressiveInlining)] public static int J1_3(int a, int b, string s) { if ((Fuel -= 12) < 0) return b; return J0_0(a, 7, s); }
 [MethodImpl(MethodImplOptions.AggressiveInlining)] public static int J2_0(int a, int b, string s) { if ((Fuel -= 12) < 0) return b; int c = b; do { c += J1_2(a + 1, b - 1, "q"); } while ((c & 1) != 0 && ++a < 3 && --P.Fuel > 0); return c; }
 [MethodImpl(MethodImplOptions.AggressiveInlining)] public static int J2_1(int a, int b, string s) { if ((Fuel -= 12) < 0) return b; int c = J1_0(b, b - 1, s + b); string q = s + c; H(q); return J1_2(b, 7, "q") ^ c; }
 [MethodImpl(MethodImplOptions.AggressiveInlining)] public static int J2_2(int a, int b, string s) { if ((Fuel -= 12) < 0) return b; int c = J1_2(b, a, s); string q = s + c; H(q); return J1_2(a, a, s) ^ c; }
 [MethodImpl(MethodImplOptions.AggressiveInlining)] public static int J2_3(int a, int b, string s) { if ((Fuel -= 12) < 0) return b; H(6); return J1_1(a + 1, a, "q") + J1_2(a ^ 3, a, s); }
 [MethodImpl(MethodImplOptions.AggressiveInlining)] public static int J3_0(int a, int b, string s) { if ((Fuel -= 12) < 0) return b; if ((a & 1) == 0) return J1_0(a ^ 3, b - 1, s + b); return J2_1(a + 1, b, s); }
 public static int J3_1(int a, int b, string s) { if ((Fuel -= 12) < 0) return b; int c = J2_0(a, 7, "q"); string q = s + c; H(q); return J2_0(b, b - 1, s) ^ c; }
 [MethodImpl(MethodImplOptions.AggressiveInlining)] public static int J3_2(int a, int b, string s) { if ((Fuel -= 12) < 0) return b; if ((a & 1) == 0) return J1_3(a, b, "q"); return J2_3(a, a, s); }
 [MethodImpl(MethodImplOptions.AggressiveInlining)] public static int J3_3(int a, int b, string s) { if ((Fuel -= 12) < 0) return b; H(6); return J2_1(a ^ 3, 7, s) + a; }
 static readonly object JL = new object(); static readonly List<int> JLi = new List<int> { 1, 2, 3 }; struct JD : IDisposable { public int v; public string s; public void Dispose() { H(v); H(s); } } public static void JChk() { if (Monitor.IsEntered(JL)) { HU(0xBAD); while (Monitor.IsEntered(JL)) Monitor.Exit(JL); } }
 public static bool HR(byte v) { H(v); return (C & 1) != 0; }
 public static bool HR(sbyte v) { H(v); return (C & 1) != 0; }
 public static bool HR(short v) { H(v); return (C & 1) != 0; }
 public static bool HR(ushort v) { H(v); return (C & 1) != 0; }
 public static bool HR(char v) { H(v); return (C & 1) != 0; }
 public static bool HR(int v) { H(v); return (C & 1) != 0; }
 public static bool HR(uint v) { H(v); return (C & 1) != 0; }
 public static bool HR(long v) { H(v); return (C & 1) != 0; }
 public static bool HR(ulong v) { H(v); return (C & 1) != 0; }
 public static bool HR(float v) { H(v); return (C & 1) != 0; }
 public static bool HR(double v) { H(v); return (C & 1) != 0; }
 public static bool HR(bool v) { H(v); return (C & 1) != 0; }
 public static bool HR(S0 v) { H(v); return (C & 1) != 0; }
 public static bool HR(S1 v) { H(v); return (C & 1) != 0; }
 public static bool HR(S2 v) { H(v); return (C & 1) != 0; }
 public static bool HR(S3 v) { H(v); return (C & 1) != 0; }
 public static bool HR(S4 v) { H(v); return (C & 1) != 0; }
 public static bool HR(S5 v) { H(v); return (C & 1) != 0; }
 public static bool HR(S6 v) { H(v); return (C & 1) != 0; }
 public static bool HR(S7 v) { H(v); return (C & 1) != 0; }
 public static bool HR(S8 v) { H(v); return (C & 1) != 0; }
 public static bool HR(Vec2 v) { H(v); return (C & 1) != 0; }
 public static bool HR(Vec3 v) { H(v); return (C & 1) != 0; }
 public static bool HR(Vec4 v) { H(v); return (C & 1) != 0; }
 public static bool HR(VecI v) { H(v); return (C & 1) != 0; }
 public static bool HR(VecD v) { H(v); return (C & 1) != 0; }
 public static bool HR(V64 v) { H(v); return (C & 1) != 0; }
 public static bool HR(V128 v) { H(v); return (C & 1) != 0; }
 public static bool HR(V256 v) { H(v); return (C & 1) != 0; }
 public static bool HR(I128 v) { H(v); return (C & 1) != 0; }
 public static bool HR(Dec v) { H(v); return (C & 1) != 0; }
 public static int[] Ar5 = { 3, 1, 0, 2, 4 }; public static int Ctr; public static volatile int Vol = 2;
 [MethodImpl(MethodImplOptions.NoInlining)] public static int Eff(int v) { HU((ulong)(uint)v + 77UL); return v; }
 public static int Eff2(int v) { Ctr++; HU((ulong)(uint)Ctr); return v; }
 [MethodImpl(MethodImplOptions.NoInlining)] public static string Sn(int v) => (v & 31) == 0 ? null : "abc"; [MethodImpl(MethodImplOptions.NoInlining)] public static object Bx(int v) => (v & 31) == 3 ? (object)1L : v;
 public static int Thr(int v) { if ((v & 31) == 9) throw new InvalidOperationException(); return v; }
 [MethodImpl(MethodImplOptions.AggressiveInlining)] public static T K<T>(T v) => v;
 [MethodImpl(MethodImplOptions.NoInlining)] public static T Id<T>(T v) => v; public static T Pick<T>(bool b, T x, T y) => b ? x : y; public static T[] Arr<T>(T x, T y) => new T[] { x, y }; public static bool F(bool b) { HU(3); return b; }
 [MethodImpl(MethodImplOptions.NoInlining)] public static unsafe S4 M0(Vec3 a0, short a1, S2 a2, V64 a3, S5 a4) {
    if (--P.Fuel < 0) return default;
    a2 = a2;
    Span<S6> v1 = stackalloc S6[33];
    P.H(v1[0]);
    for (int v1_ = 0; v1_ < 4; v1_++) v1[v1_] = ((P.K((int)(-2147483647)) >= P.K((int)(7))) ? Mk.S6(81) : Mk.S6(65));
    for (int v2 = 0; v2 < 2; v2++) {
      a4 = a4;
      P.H(Mk.S0(3).Inst(((v1[2].f1 == v1[2].f1) ? v1[0].f3 : P.K((int)(3)))));
    }
    try {
      a1 = unchecked((short)((long)((true ? a1 : a1)) - (long)(((short?)(a1)).GetValueOrDefault())));
      v1[0].f3 = v1[0].f5;
    } catch (ArgumentException) when (false) {
      P.H(1);
      a4 = a4;
    }
    a0 = a0;
    S0 v3 = (false ? Mk.S0(P.K((int)(3))).WithFirst(default(I128)) : ((P.K((uint)(4294967294u)) >= v1[2].f1) ? Mk.S0(0) : Mk.S0(30)));
    S5 v4 = (P.K(a4) with { f0 = a4.f0 });
    P.H(a3);
    P.H(v4);
    P.H(a0);
    return ((v1[0].f1 >= v1[2].f1) ? ((P.K(1.5f) == v1[2].f4) ? Mk.S4(79) : default(S4)) : Mk.S4(v1[0].f3).WithFirst(P.K((sbyte)(126)))); }
 public static unsafe VecD M1(in S8 a0, uint a1, float a2, S7 a3) {
    if (--P.Fuel < 0) return default;
    try {
      if ((((P.K((int)(2147483646)) == P.K((int)(7))) ? P.K((ulong)(1UL)) : P.K((ulong)(0UL))) <= ((a1 > P.K((uint)(0u))) ? P.K((ulong)(0UL)) : P.K((ulong)(26UL))))) {
        if ((unchecked((long)((int)(P.K((long)(3L))) ^ (int)(P.K((long)(-33L))))) < ((P.K((int)(1)) > P.K(int.MinValue)) ? P.K((long)(83L)) : P.K(long.MinValue)))) {
          P.H((a0.f0 ? P.Arr2<S2>(Mk.S2(42), default(S2))[1, 0] : (a0.f0 ? Mk.S2(22) : Mk.S2(34))));
        }
      } else {
        try {
          a1 = (a1, P.K((int)(96412363))).Item1;
        } catch (NullReferenceException) when (a0.f0) {
          try {
            a3 = (P.K(P.Pick<S7>(false, a3, (P.K(a3) with { n = a3.n }))) with { f0 = checked((byte)((int)(((P.K((ulong)(16130047850862677585UL)) != P.K((ulong)(0UL))) ? a3.f0 : a3.f0)) - (int)(((a2 != P.K(-0f)) ? a3.f0 : P.K((byte)(11)))))) });
            int v1 = 0; do {
            } while (++v1 < 3 && P.Vol > 1);
            P.H(P.Thr((a0.f0 ? P.K((int)(3)) : P.K((int)(7)))) + 1);
          } catch (DivideByZeroException v2) when (P.HR(((P.K((int)(-2147483647)) <= P.K(int.MinValue)) ? P.K((int)(0)) : P.K((int)(2147483646))))) {
            P.H(v2.GetType().Name);
            P.H(1);
            P.H(1);
          } finally {
            P.H(1);
          }
        }
      }
      ref S0 v3 = ref a3.n;
      bool v4 = ((MathF.Min(a2, a2) >= a2) ? ((P.K((long)(-9223372036854775807L)) == P.K((long)(9223372036854775807L))) && (a2 < a2)) : (a0.f0 ? (P.K((long)(-9223372036854775807L)) == P.K((long)(3L))) : (P.K((ulong)(0UL)) <= P.K((ulong)(2UL)))));
      throw new OverflowException();
    } catch (NullReferenceException v5) when ((v5 is ArgumentException)) {
      P.H(v5.GetType().Name);
    } catch (Exception) {
    }
    for (int v6 = 0; v6 < 4; v6++) {
      S6* v7 = stackalloc S6[4 + ((unchecked((int)((uint)(P.K((int)(1))) % ((uint)(P.K((int)(2))) | 1)))) & 15)];
      P.H(v7[3]);
      for (int v7_ = 0; v7_ < 4; v7_++) v7[v7_] = Nat.NS6_0(P.K(-2.25), default(S6), a2, P.K((short)(32767)), P.K((long)(1L)));
      try {
        a3.n = Mk.S0(v7[1].f3);
        P.H(P.Thr(unchecked((int)((ulong)(v7[3].f3) | (ulong)(v7[1].f5)))) + 1);
      } catch (Exception v8) when (P.FT((P.K(1.5) != P.K(1.5)))) {
        P.H(v8.GetType().Name);
        if (true) throw new OverflowException();
      } catch (InvalidOperationException v9) when (((P.J1_3(BitConverter.SingleToInt32Bits(MathF.Abs(P.K(16777217f))), checked((int)(P.K((ulong)(24UL)))), null) == BitConverter.SingleToInt32Bits(MathF.Abs(P.K(16777217f)))) && P.HR(a0.n.n.f0))) {
        P.H(v9.GetType().Name);
      } catch (ArgumentException v10) when ((Math.Abs(P.K(1e-3)) <= ((P.K((ulong)(7818640657009415292UL)) >= P.K((ulong)(7UL))) ? P.K(-2.25) : P.K(1e19)))) {
        P.H(v10.GetType().Name);
        try {
          P.H(1);
          P.H(1);
          P.H(P.Thr(((P.K((long)(2L)) >= P.K((long)(2769493910830138492L))) ? P.K((int)(7)) : v7[3].f5)) + 1);
        } catch (ArgumentException v11) when (P.FG((v7[3].f5).ToString(), (P.K((ulong)(0UL)) <= P.K((ulong)(3UL))))) {
          P.H(v11.GetType().Name);
          I128 v12 = a0.n.n.f0;
        } catch (Exception) {
        }
      } catch (Exception) {
      }
    }
    S2* v13 = stackalloc S2[4 + ((unchecked((int)BitOperations.PopCount((ulong)(P.K((int)(0)))))) & 15)];
    P.H(v13[0]);
    for (int v13_ = 0; v13_ < 4; v13_++) v13[v13_] = new S2 { f0 = a2 };
    S8 v14 = a0;
    try {
      VecD v15 = ((P.K((ulong)(2UL)) <= P.K((ulong)(1UL))) ? P.Id<VecD>(default(VecD)) : (a0.f0 ? default(VecD) : default(VecD)));
      try {
        I128 v16 = ((P.K((ulong)(7UL)) > P.K((ulong)(1UL))) ? a3.n.f0 : a0.n.n.f0);
        int v17 = unchecked((int)BitOperations.LeadingZeroCount((uint)(((P.K((int)(2147483646)) != P.K((int)(7))) ? P.K((int)(3)) : P.K((int)(-1476644962))))));
      } finally {
        V256 v18 = ((V256?)(a3.n.f1)).GetValueOrDefault();
      }
      throw new InvalidOperationException();
    } catch (Exception v19) when ((P.Thr(((a2 == v13[1].f0) ? P.K((int)(7)) : P.K((int)(2147483647)))) != 1)) {
      P.H(v19.GetType().Name);
    } catch (Exception) {
    }
    P.H(v14);
    P.H(a2);
    P.H(v13[1]);
    return ((P.K(255.5) >= P.K(1.5)) ? P.Nul<VecD>(default(VecD)) : P.Id<VecD>(default(VecD))); }
 [MethodImpl(MethodImplOptions.NoInlining)] public static unsafe S6 M3<T>(VecD a0, uint a1, S3 a2, T tv = default(T)) {
    if (--P.Fuel < 0) return default;
    S5 v1 = P.Arr<S5>(new S5 { f1 = "a", f0 = P.K(long.MinValue) }, ((P.K(-0.0) > P.K(-0.0)) ? Mk.S5(93) : Mk.S5(37)))[1];
    try {
      S2 v2 = (true ? Mk.S2(12) : Mk.S2(57));
      switch (P.Ar5[(BitConverter.SingleToInt32Bits(MathF.Abs(P.K(-2.25f)))) & 3]) {
        case 0: {
          v2 = ((P.K((int)(3)) <= a2.f0) ? Mk.S2(9) : Mk.S2(99));
        break; }
        case 1: {
          if (P.Pick(true, 1, 2) == 2) { P.H(unchecked((int)((int)(a2.f3) + (int)(a2.f4)))); }
        break; }
        case 2: {
          int v5 = a2.f4;
        break; }
        case 3: {
        break; }
        default: {
          S2 v6 = default(S2);
        break; }
      }
      v2 = ((P.K(0.0) > P.K(255.5)) ? Mk.S2(87) : Mk.S2(11));
    } catch (OverflowException) { P.H(3); }
    try {
      try {
        P.H(((P.K(3e9) != P.K(0.0)) ? (Vec4)(object)(default(Vec4)) : ((a2.f4 < a2.f3) ? default(Vec4) : default(Vec4))));
        try {
          if ((P.K((long)(2L)) != P.K((long)(2L)))) throw new DivideByZeroException();
          if ((P.K((int)(0)) > a2.f4)) throw new NullReferenceException();
          P.H(1);
        } catch (InvalidOperationException) {
          P.H(Mk.S3(3).Inst(a2.f0));
        } finally {
          a1 = P.Arr2<uint>(checked((uint)((int)(unchecked((uint)((uint)(P.K((uint)(7u))) & (uint)(P.K((uint)(1u)))))) - (int)(unchecked((uint)((int)(a1) * (int)(a1)))))), unchecked((uint)((int)(((a2.f3 < P.K((int)(-2147483647))) ? a1 : P.K((uint)(0u)))) / ((int)(((P.K((ulong)(18446744073709551614UL)) < P.K((ulong)(0UL))) ? a1 : a1)) | 1))))[1, 0];
        }
        throw new NullReferenceException();
      } catch (OverflowException v7) when (P.FT((a1 != a1))) {
        P.H(v7.GetType().Name);
        if ((checked(((int)(a2.f0) & 0xFFF) + P.K(1)) < 1) | (P.Eff(BitConverter.SingleToInt32Bits(MathF.Abs(P.K(-0f)))) > 1)) {
          double v8 = Math.Max(((P.K(1e-3) >= P.K(1e-3)) ? P.K(1.5) : P.K(1e-3)), 2.0);
        } else {
          float v9 = MathF.Sqrt(P.K(0f)) + MathF.Abs(P.K(1.5f));
        }
      } finally {
        int v10 = unchecked((int)((uint)(a2.f3) | (uint)(P.K((int)(3)))));
      }
      bool v11 = ((P.K(-0.0) > P.K(-0.0)) ? false : false);
      P.H(((P.Id<long>(v1.f0) == ((P.K((uint)(4078088048u)) < P.K((uint)(1u))) ? v1.f0 : v1.f0)) ? (-P.Id<float>(P.K(-0f))) : ((float)(v1.f0) / ((P.K((uint)(0u)) >= a1) ? P.K(3e9f) : P.K(0f)))));
      P.H(checked(P.Id<int>(P.K(int.MinValue)) * ((P.K((int)(0)) < P.K((int)(2))) ? a2.f3 : a2.f0)));
    } catch (InvalidOperationException v12) when ((P.J2_1(unchecked((int)((int)(P.K(int.MinValue)) >>> (int)(a2.f4))), P.Nul<int>(a2.f3), v12.GetType().Name) > unchecked((int)((int)(P.K(int.MinValue)) >>> (int)(a2.f4))))) {
      P.H(v12.GetType().Name);
    } catch (Exception v13) when ((P.J1_3(BitConverter.SingleToInt32Bits(MathF.Abs(P.K(0f))), a2.f0, v13.GetType().Name) == BitConverter.SingleToInt32Bits(MathF.Abs(P.K(0f))))) {
      P.H(v13.GetType().Name);
      P.H(1);
      P.H(P.AS(unchecked((byte)(a2.f5)), (default(V128) + default(V128)), new SA { a = a2.f0, v = ((P.K(255.5) == P.K(-2.25)) ? default(V128) : default(V128)), b = unchecked((long)(P.K((ushort)(1)))) }, ((Func<int, V128, byte, I128, int>)P.AL1)(a2.f0, ((P.K(255.5) == P.K(-2.25)) ? default(V128) : default(V128)), unchecked((byte)(a2.f5)), (false ? default(I128) : default(I128)))));
    } catch (Exception) {
    }
    switch (P.Ar5[(((P.K(1e-3f) > P.K(100f)) ? a2.f4 : a2.f0)) & 7] & 7) {
      case 20: {
      break; }
      case 1: {
      break; }
    }
    V256 v15 = ((unchecked((long)((int)(v1.f0) - (int)(v1.f0))) == v1.f0) ? ((a2.f3 > a2.f3) ? ((P.K(1e-3) > P.K(-0.0)) ? default(V256) : default(V256)) : (true ? default(V256) : default(V256))) : ((V256)(object)(default(V256)), P.Nul<S3>(a2)).Item1);
    S3 v16 = ((a2.f3 >= a2.f0) ? a2 : a2);
    S1 v17 = new S1 { f1 = ((a1 > a1) ? P.Arr2<Vec3>(default(Vec3), default(Vec3))[1, 0] : (default(Vec3) + default(Vec3))) };
    P.H((object)P.Pick<T>(P.Fuel > 5, tv, tv));
    P.H(a2);
    P.H(v17);
    P.H(v1);
    return (false ? ((v1.f0 <= v1.f0) ? default(S6) : Mk.S6(2)) : ((P.K(-2.25f) < P.K(100f)) ? default(S6) : Mk.S6(55))); }
 [MethodImpl(MethodImplOptions.NoInlining)] public static unsafe S8 M4() {
    if (--P.Fuel < 0) return default;
    S4 v1 = Mk.S4(21);
    S2 v2 = Mk.S2(6);
    try {
      ushort v3 = ((P.K((ulong)(2UL)) >= P.K((ulong)(0UL))) ? P.K((ushort)(3)) : P.K((ushort)(67)));
      int v4 = P.Sn((((false ? P.K((int)(2)) : P.K((int)(2147483646)))) & 15) + P.K(1)).Length switch { 0 => (false ? P.K((int)(2147483647)) : P.K((int)(13))), 1 => (false ? P.K((int)(2147483647)) : P.K((int)(13))), 2 => (false ? P.K((int)(2147483647)) : P.K((int)(13))), 3 => (false ? P.K((int)(2147483647)) : P.K((int)(13))), _ => (false ? P.K((int)(2147483647)) : P.K((int)(13))) };
      v3 = unchecked((ushort)((int)(P.K((ushort)(2))) % ((int)(P.K((ushort)(2))) | 1)));
    } catch (Exception) { P.H(5); }
    S0 v5 = ((P.K((long)(0L)) < P.K((long)(3L))) ? Mk.S0(56) : Mk.S0(20));
    float* v6 = stackalloc float[4 + ((unchecked((int)((long)(P.K((int)(-2147483647))) ^ (long)(P.K((int)(-94)))))) & 15)];
    P.H(v6[0]);
    try {
      if ((unchecked((ulong)((int)(P.K((ulong)(3UL))) - (int)(P.K((ulong)(3UL))))) != ((P.K((long)(2L)) == P.K((long)(9223372036854775806L))) ? P.K((ulong)(0UL)) : P.K((ulong)(66UL))))) {
        try {
          long v7 = Unsafe.BitCast<double, long>(P.K(0.0));
          switch (P.Eff(P.Arr2<int>(P.K((int)(1)), P.K((int)(-98)))[1, 1]) & 7) {
            case 0: {
              int v8 = ((P.K(3e9f) >= v6[1]) ? P.K((int)(37)) : P.K((int)(0))) * 3;
              int v9 = P.K(int.MinValue) * 3;
            break; }
            case 1: {
              long v10 = Math.Abs((long)((P.K((ulong)(18446744073709551615UL)) > P.K((ulong)(7UL))) ? P.K(int.MinValue) : P.K((int)(2147483647)))) + (long)P.K((int)(2147483646));
            break; }
            default: {
            break; }
          }
          v7 = ((P.K((long)(9223372036854775807L)) != P.K((long)(57L))) ? P.K((long)(1L)) : P.K((long)(2L)));
          P.H(P.Thr(((P.K((int)(-68)) < P.K((int)(7))) ? P.K((int)(0)) : P.K((int)(0)))) + 1);
        } catch (ArgumentException v11) when ((P.J2_1(((P.K((int)(7)) == P.K((int)(3))) ? P.K((int)(1)) : P.K((int)(7))), unchecked((int)(P.K((short)(32766)))), v11.GetType().Name) > ((P.K((int)(7)) == P.K((int)(3))) ? P.K((int)(1)) : P.K((int)(7))))) {
          P.H(v11.GetType().Name);
        } catch (Exception) {
          P.H(((P.K((ulong)(0UL)) >= P.K((ulong)(18446744073709551614UL))) ? P.K((short)(3)) : P.K((short)(99))));
        }
      } else {
        S4 v12 = Nat.NS4_0((true ? P.K(-2.25) : P.K(1.5)), ((P.K((long)(7L)) >= P.K((long)(9223372036854775806L))) ? P.K((long)(9223372036854775806L)) : P.K((long)(3L))));
        if ((P.Arr2<long>(P.K((long)(0L)), P.K((long)(7L)))[1, 0] >= checked((long)(P.K((int)(0)))))) {
          v12 = P.Pick<S4>((v2.f0 == v6[3]), ((P.K(3e9) < P.K(255.5)) ? v12 : Mk.S4(1)), M0(default(Vec3), P.K((short)(1)), v2, default(V64), default(S5)));
          if ((((P.Id<int>(P.K((int)(1)))) / (((checked((int)((uint)(P.K((int)(-76))) * (uint)(P.K((int)(36)))))) & 31) + P.K(0))) < 0) && ((int)P.Bx(((P.K((long)(3L)) == P.K((long)(-79L))) ? P.K(int.MinValue) : P.K(int.MinValue))) > 1)) {
          } else {
            for (int v13 = 0; v13 < 0; v13++) { P.H(v13); }
          }
        }
      }
      P.H(P.KA0.AV(checked((int)((uint)(P.K((int)(3))) * (uint)(P.K((int)(2))))), Mk.V128(P.K((int)(423430570))), ((P.K((int)(1999391740)) < P.K((int)(2))) ? P.K((byte)(0)) : P.K((byte)(0))), P.Arr2<I128>(v5.f0, v5.f0)[1, 0]));
      V128 v14 = ((Func<long, V128, int, V128>)P.AR)(unchecked((long)(P.K((int)(-2147483647)))), ((P.K((long)(2814403367583439438L)) == P.K((long)(-7944596215785355484L))) ? default(V128) : default(V128)), ((IA)P.KA0).AV(unchecked((int)(P.K((short)(0)))), ((P.K((uint)(3u)) > P.K((uint)(2987343424u))) ? default(V128) : default(V128)), (P.K((byte)(1)), Mk.S7(68)).Item1, (default(I128) * v5.f0)));
      P.H(checked((true ? P.K((int)(7)) : P.K((int)(1))) * BitConverter.SingleToInt32Bits(MathF.Abs(P.K(1e-3f)))));
    } catch (NullReferenceException v15) when (P.FG((object)((true ? P.K((ushort)(1)) : P.K((ushort)(2)))), false)) {
      P.H(v15.GetType().Name);
      V128 v16 = ((Func<long, V128, int, V128>)P.AR)(unchecked((long)((int)(P.K((long)(9223372036854775807L))) / ((int)(P.K((long)(9223372036854775807L))) | 1))), (default(V128), true).Item1, ((IA)P.KA0).AV((false ? P.K((int)(1)) : P.K((int)(2126753730))), (false ? default(V128) : default(V128)), ((P.K((ulong)(12UL)) == P.K((ulong)(2UL))) ? P.K((byte)(254)) : P.K((byte)(254))), (v5.f0 - default(I128))));
    } catch (ArgumentException v17) when ((P.J1_0(checked((int)(P.K((ulong)(3UL)))), unchecked((int)((ulong)(P.K((int)(2147483647))) % ((ulong)(P.K((int)(2147483647))) | 1))), "ab") != checked((int)(P.K((ulong)(3UL)))))) {
      P.H(v17.GetType().Name);
      ulong v18 = P.Nul<ulong>(((P.K(0.0) <= P.K(-129.0)) ? P.K((ulong)(2UL)) : P.K((ulong)(3UL))));
    } catch (Exception) {
    }
    P.H(v5);
    P.H(v1);
    P.H(v2);
    return P.Arr2<S8>(((P.K((int)(7)) > P.K((int)(98))) ? Mk.S8(67) : default(S8)), P.Nul<S8>(Mk.S8(36)))[1, 0]; }
 public static unsafe byte M5(VecD a0, S1 a1, uint a2, S4 a3) {
    if (--P.Fuel < 0) return default;
    S6 v1 = Mk.S6(35);
    S4 v2 = Mk.S4(4);
    if ((Unsafe.BitCast<double, long>(P.K(-129.0)) > unchecked((long)((uint)(P.K((long)(3L))) / ((uint)(P.K((long)(-9223372036854775807L))) | 1))))) {
      try {
        sbyte v3 = v2.f0;
        switch (P.Sn(((unchecked((int)((ulong)(P.K((int)(7))) & (ulong)(v1.f5)))) & 15) + P.K(1)).Length) {
          case 20: {
            S4 v4 = a3;
          break; }
        }
        v3 = a3.f0;
        P.H(P.Thr(unchecked((int)((ulong)(v1.f5) * (ulong)(P.K((int)(2)))))) + 1);
      } catch (InvalidOperationException v5) when ((P.Set(ref v1, v1) & (P.K((ulong)(3UL)) >= P.K((ulong)(7UL))))) {
        P.H(v5.GetType().Name);
        try {
          S5 v6 = ((P.K((long)(-55L)) < P.K((long)(-9223372036854775807L))) ? ((v1.f4 < P.K(1e-3f)) ? Mk.S5(73) : default(S5)) : ((P.K((ulong)(18446744073709551615UL)) >= P.K((ulong)(1UL))) ? Mk.S5(53) : Mk.S5(15)));
          P.H(1);
        } catch (NullReferenceException) {
          v1.f3 = ((unchecked((int)(P.K(1.5))) == BitConverter.SingleToInt32Bits(MathF.Abs(P.K(100f)))) ? (false ? ((v1.f1 >= v1.f1) ? v1.f5 : v1.f3) : v1.f3) : ((P.K((long)(1L)) != P.K((long)(7L))) ? ((v1.f3 > v1.f5) ? v1.f3 : P.K((int)(2147483647))) : ((int?)(v1.f3)).GetValueOrDefault()));
          P.H(1);
        }
        if ((Math.Min(P.K(1e-3), P.K(-2.25)) > (P.K(255.5) - P.K(3e9)))) {
          v1 = Nat.RS6(&v1, v1.f3);
          S6 v7 = v1;
          a1.f1 = Mk.Vec3(v7.f5);
        }
      } catch (DivideByZeroException v8) when ((P.J3_1(v1.f5, P.Arr2<int>(v1.f5, v1.f3)[1, 0], "ab") == v1.f5)) {
        P.H(v8.GetType().Name);
        v1 = v1;
        try {
          try {
            v2 = Nat.RS4(&v2, P.Pick<int>(false, v1.f5, v1.f5));
            throw new NullReferenceException();
          } catch (DivideByZeroException v9) when (P.FN(v1.f5, v9.GetType().Name.Length)) {
            P.H(v9.GetType().Name);
            switch (P.Eff(unchecked((int)((long)(v1.f5) * (long)(v1.f5))))) {
              case 0: {
                P.H(unchecked((int)((int)(P.K((int)(679581246))) >>> (int)(P.K((byte)(65))))));
              break; }
              case 1: {
                if (P.Pick(true, 1, 2) == 2) { P.H(P.Pick<int>((v1.f3 <= P.K((int)(2147483647))), P.K(int.MinValue), P.K(int.MinValue))); }
              break; }
            }
          }
          short v11 = unchecked((short)((uint)(P.K((short)(-32767))) - (uint)(P.K((short)(3)))));
          S7 v12 = new S7 { n = Mk.S0(P.K((int)(2147483646))).WithFirst((default(I128) - default(I128))), f0 = (byte)(object)(unchecked((byte)((long)(a1.f0) * (long)(a1.f0)))) };
          try {
            int v13 = unchecked((int)BitOperations.RotateLeft((uint)(P.K(int.MinValue)), 5));
          } finally {
            S6 v14 = P.Nul<S6>(v1);
          }
          if ((a2 == v1.f1)) throw new InvalidOperationException();
        } catch (InvalidOperationException v15) when ((P.HR(((P.K(3e9) > P.K(1.5)) ? (default(V256) + default(V256)) : Mk.V256(v1.f3))) & P.HR(P.Arr2<int>(v1.f3, v1.f5)[1, 1]))) {
          P.H(v15.GetType().Name);
          I128 v16 = Mk.I128(v1.f3);
          S4 v17 = new S4 { f0 = v2.f0 };
        } catch (Exception v18) when ((P.J1_1((v1.f3, P.K((short)(1))).Item1, ((P.K(-0.0) < P.K(0.0)) ? v1.f5 : v1.f3), "ab") > (v1.f3, P.K((short)(1))).Item1)) {
          P.H(v18.GetType().Name);
          I128 v19 = ((P.K((long)(2L)) == P.K((long)(0L))) ? default(I128) : default(I128));
          S7 v20 = (((P.K(-129.0) > P.K(1e19)) ? Mk.S7(3) : default(S7)), ((P.K(100f) <= P.K(-0f)) ? true : false)).Item1;
        } finally {
          S4 v21 = Nat.NS4_0(((a2 >= v1.f1) ? Math.Abs(P.K(-129.0)) : ((P.K(-0.0) >= P.K(-129.0)) ? P.K(-0.0) : P.K(-2.25))), unchecked((long)((int)(unchecked((long)((int)(P.K((long)(21L))) % ((int)(P.K((long)(7822267432805090037L))) | 1)))) >> (int)(((int?)(v1.f3)).GetValueOrDefault()))));
        }
      } catch (OverflowException v22) when (P.FN(P.Arr2<int>(v1.f3, P.K((int)(34)))[1, 1], v22.GetType().Name.Length)) {
        P.H(v22.GetType().Name);
      } catch (Exception) {
      }
    } else {
      V64 v23 = ((a2 < v1.f1) ? default(V64) : default(V64));
      Dec v24 = ((P.K((ulong)(1062445715854924461UL)) < P.K((ulong)(1UL))) ? default(Dec) : default(Dec));
    }
    S8 v25 = (P.K(Mk.S8(65)) with { f3 = v2.f0, f2 = P.K((sbyte)(-128)), f0 = false, f1 = P.K((char)(255)), n = Mk.S7(53) });
    P.H(a2);
    P.H(a1);
    P.H(v2);
    return a1.f0; }
 public static unsafe S1 M6(ref S2 a0, ref int a1, byte a2, char a3) {
    if (--P.Fuel < 0) return default;
    S2 v1 = Mk.S2(35);
    S2 v2 = Mk.S2(16);
    P.H(P.AD1(a1, Mk.V128(a1), unchecked((byte)(P.K((short)(3)))), Mk.I128(a1)));
    V128 v3 = ((Func<long, V128, int, V128>)P.AR)(((a0.f0 != v1.f0) ? P.K((long)(7L)) : P.K((long)(7L))), ((P.K((ulong)(2UL)) != P.K((ulong)(18446744073709551614UL))) ? default(V128) : default(V128)), ((delegate*<int, V128, byte, I128, int>)&P.AL1)((true ? a1 : a1), ((V128?)(default(V128))).GetValueOrDefault(), unchecked((byte)(P.K((long)(2L)))), P.Id<I128>(default(I128))));
    for (int v4 = 0; v4 < 2; v4++) {
      Span<S2> v5 = stackalloc S2[7];
      P.H(v5[3]);
      a1 = ((P.K((ulong)(1UL)) <= P.K((ulong)(1UL))) ? a1 : a1);
    }
    for (int v6 = 0; v6 < 4; v6++) {
      a3 = a3;
    }
    if ((P.K((ulong)(0UL)) <= P.K((ulong)(18446744073709551614UL)))) {
      P.H(((unchecked((long)(a2)) <= (true ? P.K((long)(-9223372036854775807L)) : P.K((long)(-9223372036854775807L)))) ? (P.K(P.Arr<S2>(v2, v1)[1]) with { f0 = v1.f0 }) : v2));
    }
    P.H(P.Arr2<byte>(P.K((byte)(0)), a2)[1, 0]);
    v2 = Nat.RS2(&v2, ((P.K((long)(3L)) >= P.K((long)(2L))) ? a1 : a1));
    P.H(v1);
    P.H(a1);
    P.H(a0);
    return (true ? Mk.S1(P.K((int)(1027579593))) : (P.K(Mk.S1(69)) with { f1 = default(Vec3), f0 = a2 })); }
 public static unsafe S2 M7(out char a0, out S1 a1, S8 a2, in Vec2 a3, S2 a4, ref double a5, Vec4 a6, char a7, sbyte a8, V128 a9, S2 a10, double a11, long a12) {
    a0 = Mk.Char(21);
    a1 = Mk.S1(18);
    if (--P.Fuel < 0) return default;
    ref V256 v1 = ref a2.n.n.f1;
    try {
      long* v2 = stackalloc long[4 + (((a2.f0 ? P.K((int)(3)) : P.K((int)(2)))) & 15)];
      P.H(v2[3]);
      for (int v2_ = 0; v2_ < 4; v2_++) v2[v2_] = ((a12 >= a12) ? a12 : a12);
      ref byte v3 = ref a2.n.f0;
      P.H(1);
      try {
        try {
          int v4 = ((P.Nul<int>(P.K((int)(7))) < unchecked((int)((ulong)(P.K((int)(-2147483647))) >> (int)(P.K(int.MinValue))))) ? unchecked((int)BitOperations.TrailingZeroCount((ulong)(((P.K((uint)(3u)) > P.K((uint)(7u))) ? P.K((int)(1)) : P.K((int)(7)))))) : (a2.f0 ? ((a10.f0 < a10.f0) ? P.K((int)(0)) : P.K((int)(2))) : ((P.K((uint)(1u)) > P.K((uint)(7u))) ? P.K((int)(2)) : P.K((int)(7)))));
          switch (P.Eff(((v2[3] >= v2[0]) ? v4 : v4)) & 3) {
            case 0: {
              float v5 = MathF.Sqrt(P.Arr2<float>(a4.f0, P.K(3e9f))[1, 1]) + MathF.Abs(a4.f0);
            break; }
            case 1: {
            break; }
            case 2: {
              S7 v8 = a2.n;
            break; }
            case 3: {
            break; }
            case 4: {
            break; }
          }
          VecI v9 = (((a2.f0 ? default(VecI) : default(VecI)) * ((v4 != v4) ? default(VecI) : default(VecI))) + Mk.VecI(Interlocked.Or(ref v4, v4)));
          if ((a12 > a12)) throw new ArgumentException();
        } catch (OverflowException v10) when (P.HR(((a10.f0 >= a10.f0) ? Mk.S3(P.K((int)(2147483647))) : Mk.S3(P.K((int)(-2147483647)))))) {
          P.H(v10.GetType().Name);
          char v11 = a7;
        } catch (Exception) {
          S8 v12 = new S8 { f1 = a2.f1, f3 = unchecked((sbyte)((int)(a8) ^ (int)(a2.f2))), f2 = unchecked((sbyte)((int)(a2.f2) >> (int)(P.K((int)(7))))), n = a2.n, f0 = (O1 is S2) };
        }
        uint v13 = P.Id<uint>(P.Arr2<uint>(P.K((uint)(4294967294u)), P.K((uint)(1u)))[1, 0]);
      } finally {
        S8 v14 = (P.K(((P.K((int)(2)) <= P.K(int.MinValue)) ? a2 : P.Id<S8>(a2))) with { f2 = ((a4.f0 == P.K(-0f)) ? a2.f2 : unchecked((sbyte)BitOperations.RotateLeft((uint)(a2.f3), 5))), f3 = ((P.K((uint)(2u)) == P.K((uint)(1u))) ? ((a12 >= v2[0]) ? a2.f2 : a2.f3) : a2.f3) });
      }
      throw new ArgumentException();
    } catch (InvalidOperationException v15) when (P.HR(((P.K((long)(9223372036854775807L)) >= a12) ? P.K((int)(7)) : P.K((int)(2147483646))))) {
      P.H(v15.GetType().Name);
    } catch (Exception) {
    }
    sbyte v16 = P.Id<sbyte>(a8);
    S4 v17 = Mk.S4(P.K((int)(1))).WithFirst(v16);
    byte v18 = checked((byte)(M5(default(VecD), default(S1), P.K((uint)(4294967295u)), v17)));
    P.H(a10);
    P.H(a11);
    P.H(v1);
    return a10; }
 public static unsafe S6 M8(S1 a0, ref V64 a1, S7 a2, S6 a3, S2 a4, sbyte a5, S3 a6, bool a7, uint a8, VecI a9) {
    if (--P.Fuel < 0) return default;
    try {
      S7 v1 = a2;
      switch (P.Vol & 3) {
        case 0: {
          if (P.Pick(true, 1, 2) == 2) { P.H(a3.f3); }
        break; }
        case 1: {
          double v3 = Math.Max(P.K(1e-3), 2.0);
        break; }
        case 2: {
          float v4 = MathF.Sqrt(a3.f2) + MathF.Abs(a3.f0);
        break; }
        case 3: {
          int v5 = a3.f5 * 3;
        break; }
        case 4: {
        break; }
      }
      v1 = new S7 { n = a2.n };
    } catch (Exception) { P.H(2); }
    P.H(Mk.S3(3).Inst(a6.f3));
    a7 = ((((P.K((ulong)(17355005753205674605UL)) < P.K((ulong)(7UL))) ? P.K(0f) : P.K(1e-3f)) >= a3.f0) ? (a7 && (a6.f3 > a3.f5)) : a7);
    try {
      Span<byte> v6 = stackalloc byte[33];
      for (int v6_ = 0; v6_ < 4; v6_++) v6[v6_] = unchecked((byte)((int)(a2.f0) >>> (int)(P.K((int)(-720914720)))));
      P.H(P.AS(unchecked((byte)(P.K(-0.0))), ((P.K((ulong)(2UL)) != P.K((ulong)(18446744073709551615UL))) ? default(V128) : default(V128)), new SA { a = P.Id<int>(P.K((int)(3))), v = ((P.K((ulong)(0UL)) >= P.K((ulong)(2UL))) ? default(V128) : default(V128)), b = ((P.K((int)(-216505906)) >= a6.f3) ? P.K((long)(0L)) : P.K(long.MinValue)) }, ((delegate*<int, V128, byte, I128, int>)&P.AL1)(P.Id<int>(P.K((int)(3))), ((P.K((ulong)(0UL)) >= P.K((ulong)(2UL))) ? default(V128) : default(V128)), unchecked((byte)(P.K(-0.0))), ((a4.f0 <= a3.f2) ? a2.n.f0 : a2.n.f0))));
      char v7 = unchecked((char)((int)(a6.f1) ^ (int)(unchecked((char)((ulong)(a6.f1) | (ulong)(a6.f1))))));
      try {
        int v8 = a6.f0;
        short v9 = ((((P.K((uint)(0u)) >= a3.f1) ? a6.f3 : P.K((int)(-2147483647))) >= a3.f5) ? (a7 ? a6.f2 : a6.f2) : unchecked((short)((int)(unchecked((short)((uint)(a6.f2) | (uint)(a6.f2)))) % ((int)(unchecked((short)(v6[1]))) | 1))));
      } finally {
        char v10 = unchecked((char)BitOperations.PopCount((ulong)(((a3.f0 > P.K(100f)) ? a6.f1 : a6.f1))));
      }
      P.H(P.Thr(a3.f5) + 1);
    } catch (InvalidOperationException v11) when ((P.J0_3(P.Id<int>(P.K((int)(2147483646))), unchecked((int)((ulong)(a6.f0) >>> (int)(a2.f0))), null) > P.Id<int>(P.K((int)(2147483646))))) {
      P.H(v11.GetType().Name);
    } finally {
      S8 v12 = ((delegate*<S8>)&M4)();
    }
    P.H(a4);
    P.H(a0);
    P.H(a3);
    return P.Nul<S6>(a3); }
 public static unsafe S0 M9(S3 a0, S0 a1, in S2 a2, Vec3 a3, bool a4) {
    if (--P.Fuel < 0) return default;
    S6 v1 = Mk.S6(42);
    S4 v2 = Mk.S4(22);
    if ((v1.f0 != MathF.Abs(v1.f4))) {
      S8 v3 = Mk.S8(P.K((int)(-2147483647)));
      a0 = Mk.S3(a0.f0);
      ref S6 v4 = ref v1;
    } else {
      try {
        a1 = a1;
        a3 = (-a3);
        P.H(checked(unchecked((int)((ulong)(a0.f0) >> (int)(P.K((byte)(3))))) * a0.f4));
      } catch (OverflowException v5) when (P.FN(unchecked((int)((uint)(a0.f0) >> (int)(v1.f3))), v5.GetType().Name.Length)) {
        P.H(v5.GetType().Name);
      } catch (DivideByZeroException v6) when ((P.J2_1(unchecked((int)((int)(a0.f3) >> (int)(v1.f3))), unchecked((int)((long)(v1.f5) / ((long)(P.K((int)(3))) | 1))), v6.GetType().Name) != unchecked((int)((int)(a0.f3) >> (int)(v1.f3))))) {
        P.H(v6.GetType().Name);
      } catch (Exception v7) when (P.F((P.K((long)(42L)) > P.K((long)(3L))))) {
        P.H(v7.GetType().Name);
        try {
          v2 = Nat.RS4(&v2, a0.f4);
          try {
            a0.f1 = ((P.K((long)(1L)) >= P.K((long)(9223372036854775806L))) ? checked((char)((int)(a0.f1) & (int)(P.K((char)(0))))) : P.Nul<char>(P.K((char)(65))));
            P.H(1);
          } finally {
            P.H(P.AD1(a0.f3, ((v1.f2 <= v1.f4) ? default(V128) : default(V128)), checked((byte)(P.K((ulong)(7UL)))), (true ? a1.f0 : default(I128))));
          }
          if ((P.K((uint)(3u)) > v1.f1)) throw new InvalidOperationException();
        } catch (DivideByZeroException v8) when ((P.HR(v1.f1) && P.HR(M5(Mk.VecD(a0.f3), ((P.K((ulong)(2UL)) < P.K((ulong)(3UL))) ? Mk.S1(31) : Mk.S1(3)), ((v1.f1 < v1.f1) ? v1.f1 : v1.f1), ((P.K((long)(1L)) <= P.K(long.MinValue)) ? Mk.S4(92) : default(S4)))))) {
          P.H(v8.GetType().Name);
          P.H(1);
        } catch (Exception) {
        }
        int v9 = v1.f3;
      } catch (Exception) {
        try {
          S3 v10 = P.Nul<S3>(a0);
          try {
            P.H(P.AS(M5(default(VecD), default(S1), v1.f1, Mk.S4(13)), ((v1.f1 == P.K((uint)(4294967295u))) ? default(V128) : default(V128)), new SA { a = v1.f3, v = Mk.V128(a0.f3), b = unchecked((long)((int)(P.K((long)(9223372036854775807L))) << (int)(P.K((byte)(34))))) }, P.KA0.AN(v1.f3, Mk.V128(a0.f3), M5(default(VecD), default(S1), v1.f1, Mk.S4(13)), (a1.f0 * default(I128)))));
            S6 v11 = v1;
            S1 v12 = ((S1?)(((v10.f0 > a0.f3) ? Mk.S1(v1.f5) : P.Id<S1>(Mk.S1(45))))).GetValueOrDefault();
            P.H(P.Thr(unchecked((int)((ulong)(v1.f5) - (ulong)(v1.f5)))) + 1);
          } catch (Exception v13) when ((P.HR(((P.K((long)(7L)) == P.K((long)(0L))) ? P.K((int)(3)) : v10.f0)) & P.HR(((P.K(100f) < v1.f2) ? ((V64?)(default(V64))).GetValueOrDefault() : ((V64?)(default(V64))).GetValueOrDefault())))) {
            P.H(v13.GetType().Name);
          } catch (Exception v14) when ((P.Thr(((P.K((ulong)(17402819741854031040UL)) <= P.K((ulong)(5UL))) ? v10.f4 : P.K((int)(-2147483647)))) != 1)) {
            P.H(v14.GetType().Name);
            S1 v15 = Mk.S1((a4 ? BitConverter.SingleToInt32Bits(MathF.Abs(P.K(0f))) : ((v1.f1 == v1.f1) ? a0.f4 : a0.f3)));
            S6 v16 = MemoryMarshal.CreateSpan(ref v1, 1)[0];
          }
          ushort v17 = a0.f5;
        } catch (Exception v18) when ((P.J0_2(unchecked((int)(P.K((ulong)(18446744073709551615UL)))), v1.f5, "ab") > unchecked((int)(P.K((ulong)(18446744073709551615UL)))))) {
          P.H(v18.GetType().Name);
          short v19 = a0.f2;
        } catch (InvalidOperationException v20) when (P.FG((object)(v1), (P.K(-0.0) >= P.K(255.5)))) {
          P.H(v20.GetType().Name);
          S6 v21 = Nat.NS6_0(((true ? P.K(0.0) : P.K(-2.25)), (P.K(Mk.S8(57)) with { f0 = true })).Item1, (Nat.NS6_0(P.K(1e-3), v1, a2.f0, a0.f2, P.K((long)(0L))), new S1 { f1 = a3 }).Item1, (-MathF.Min(v1.f4, a2.f0)), ((P.K(1.5f) == v1.f0) ? (short)(object)(P.K((short)(1))) : P.Pick<short>(a4, a0.f2, a0.f2)), unchecked((long)((long)(((v1.f0 != v1.f4) ? P.K((long)(-9223372036854775807L)) : P.K((long)(2145132397352753303L)))) + (long)((false ? P.K((long)(2L)) : P.K((long)(40L)))))));
        } finally {
          S0 v22 = ((v1.f2 <= v1.f2) ? Mk.S0(91) : Mk.S0(33));
        }
      }
      S2 v23 = new S2 { f0 = v1.f4 };
    }
    byte v24 = ((delegate*<VecD, S1, uint, S4, byte>)&M5)(M1(P.Id<S8>(Mk.S8(94)), ((P.K((ulong)(2UL)) <= P.K((ulong)(18446744073709551614UL))) ? v1.f1 : v1.f1), (-v1.f2), ((v1.f1 > v1.f1) ? Mk.S7(81) : Mk.S7(63))), ((v1.f2 < v1.f2) ? Mk.S1(P.K(int.MinValue)).WithFirst(P.K((byte)(3))) : ((a0.f0 > a0.f0) ? Mk.S1(36) : default(S1))), unchecked((uint)((int)((a4 ? v1.f1 : P.K((uint)(4294967294u)))) + (int)(v1.f1))), v2);
    P.H(v1);
    P.H(a4);
    P.H(v24);
    return ((P.K((long)(9223372036854775806L)) == P.K((long)(3L))) ? (S0)(object)(a1) : P.Arr<S0>(a1, a1)[1]); }
 static void Run(string n, Action a) { for (int k = 0; k < ROUNDS; k++) { C = 14695981039346656037UL; Fuel = 3000; Ctr = 0; Vol = 2; Kx = new K0(); Ky = new K1(); string e = ""; try { a(); } catch (Exception x) { e = " " + x.GetType().Name; } JChk(); Console.WriteLine(n + " " + k + " " + C.ToString("x") + e); } }
 static int ROUNDS = 3; static int Main(string[] args) { if (args.Length > 0) ROUNDS = int.Parse(args[0]); int rep = args.Length > 1 ? int.Parse(args[1]) : 1; for (int z = 0; z < rep; z++) { if (z > 0) Thread.Sleep(400);
  Run("M0", static () => { Vec3 a0 = Mk.Vec3(86); short a1 = Mk.Short(72); S2 a2 = Mk.S2(54); V64 a3 = Mk.V64(84); S5 a4 = Mk.S5(48); H(M0(a0, a1, a2, a3, a4));  });
  Run("M1", static () => { S8 a0 = Mk.S8(75); uint a1 = Mk.Uint(88); float a2 = Mk.Float(76); S7 a3 = Mk.S7(11); H(M1(in a0, a1, a2, a3));  });
  Run("A2", static () => { S6 a0 = Mk.S6(20); bool a1 = Mk.Bool(47); Vec3 a2 = Mk.Vec3(66); bool a3 = Mk.Bool(1); byte a4 = Mk.Byte(41); S7 a5 = Mk.S7(40); H(Q.A2(a0, a1, a2, a3, a4, a5).GetAwaiter().GetResult());  });
  Run("M3", static () => { VecD a0 = Mk.VecD(60); uint a1 = Mk.Uint(21); S3 a2 = Mk.S3(1); H(M3<S4>(a0, a1, a2));  });
  Run("M4", static () => {  H(M4());  });
  Run("M5", static () => { VecD a0 = Mk.VecD(70); S1 a1 = Mk.S1(65); uint a2 = Mk.Uint(34); S4 a3 = Mk.S4(17); H(M5(a0, a1, a2, a3));  });
  Run("M6", static () => { S2 a0 = Mk.S2(11); int a1 = Mk.Int(0); byte a2 = Mk.Byte(53); char a3 = Mk.Char(78); H(M6(ref a0, ref a1, a2, a3)); H(a0); H(a1); });
  Run("M7", static () => { char a0 = Mk.Char(76); S1 a1 = Mk.S1(12); S8 a2 = Mk.S8(76); Vec2 a3 = Mk.Vec2(7); S2 a4 = Mk.S2(85); double a5 = Mk.Double(5); Vec4 a6 = Mk.Vec4(39); char a7 = Mk.Char(31); sbyte a8 = Mk.Sbyte(34); V128 a9 = Mk.V128(7); S2 a10 = Mk.S2(39); double a11 = Mk.Double(40); long a12 = Mk.Long(13); H(M7(out a0, out a1, a2, in a3, a4, ref a5, a6, a7, a8, a9, a10, a11, a12)); H(a0); H(a1); H(a5); });
  Run("M8", static () => { S1 a0 = Mk.S1(29); V64 a1 = Mk.V64(60); S7 a2 = Mk.S7(86); S6 a3 = Mk.S6(6); S2 a4 = Mk.S2(12); sbyte a5 = Mk.Sbyte(97); S3 a6 = Mk.S3(9); bool a7 = Mk.Bool(61); uint a8 = Mk.Uint(91); VecI a9 = Mk.VecI(26); H(M8(a0, ref a1, a2, a3, a4, a5, a6, a7, a8, a9)); H(a1); });
  Run("M9", static () => { S3 a0 = Mk.S3(5); S0 a1 = Mk.S0(84); S2 a2 = Mk.S2(41); Vec3 a3 = Mk.Vec3(78); bool a4 = Mk.Bool(2); H(M9(a0, a1, in a2, a3, a4));  });
  Run("M10", static () => {  H(Kx.M10());  });
  Run("A11", static () => { VecI a0 = Mk.VecI(27); S2 a1 = Mk.S2(10); S7 a2 = Mk.S7(19); S7 a3 = Mk.S7(43); S3 a4 = Mk.S3(49); ushort a5 = Mk.Ushort(49); S1 a6 = Mk.S1(84); S7 a7 = Mk.S7(29); H(Q.A11(a0, a1, a2, a3, a4, a5, a6, a7).GetAwaiter().GetResult());  });
 } return 100; } }
unsafe partial class K0 {
 [MethodImpl(MethodImplOptions.NoInlining)] public unsafe int M10() {
    if (--P.Fuel < 0) return default;
    S4 v1 = Mk.S4(28);
    S2 v2 = Mk.S2(46);
    S2 v3 = P.Kx.V2(Mk.S2(unchecked((int)(P.K((int)(2147483646))))), unchecked((int)(((byte?)(P.K((byte)(0)))).GetValueOrDefault())));
    S6 v4 = ((P.K((ulong)(1UL)) == P.K((ulong)(18446744073709551614UL))) ? ((P.K((ulong)(14664003987844381446UL)) != P.K((ulong)(3UL))) ? Mk.S6(96) : Mk.S6(46)) : new S6 { f5 = P.K((int)(2147483647)), f1 = P.K((uint)(4294967295u)) });
    P.H(v4);
    P.H(v1);
    P.H(v2);
    return unchecked((int)(((P.K(-129.0) < P.K(1e-3)) ? P.K((short)(2)) : P.K((short)(60))))); }
}

static class Q {
 public static async ValueTask<S4> A2(S6 a0, bool a1, Vec3 a2, bool a3, byte a4, S7 a5) {
    if (--P.Fuel < 0) return default;
    uint v1 = unchecked((uint)((int)(((P.K((int)(-17)) > P.K((int)(2))) ? ((P.K(-129.0) <= P.K(1e19)) ? a0.f1 : a0.f1) : unchecked((uint)((ulong)(a0.f1) | (ulong)(a0.f1))))) % ((int)(unchecked((uint)((uint)(unchecked((uint)((uint)(a0.f1) / ((uint)(a0.f1) | 1)))) >>> (int)((a3 ? a0.f5 : a0.f3))))) | 1)));
    if (a3) {
      byte v2 = a4;
      S1 v3 = (S1)(object)(Mk.S1(55));
      if (((P.K((ulong)(0UL)) != P.K((ulong)(18446744073709551614UL))) ? a1 : a1)) {
        try {
          P.H(1);
          P.H(P.Thr(checked((int)(a0.f2))) + 1);
        } catch (InvalidOperationException v4) when ((P.J2_1(((P.K((ulong)(18446744073709551614UL)) == P.K((ulong)(2UL))) ? a0.f5 : P.K((int)(-2147483647))), ((P.K((ulong)(18446744073709551615UL)) > P.K((ulong)(4848798646680357690UL))) ? a0.f3 : a0.f3), v4.GetType().Name) != ((P.K((ulong)(18446744073709551614UL)) == P.K((ulong)(2UL))) ? a0.f5 : P.K((int)(-2147483647))))) {
          P.H(v4.GetType().Name);
        } finally {
          P.H(1);
        }
        S7 v5 = ((P.K(3e9) < P.K(3e9)) ? P.Arr<S7>(a5, a5)[0] : Mk.S7(a0.f5));
        sbyte v6 = (a3 ? P.K((sbyte)(0)) : P.K((sbyte)(3)));
        int v7 = 0; do {
        } while (++v7 < 3 && P.Vol == 1);
        v6 = ((P.K(-0f) == a0.f4) ? P.K((sbyte)(2)) : P.K((sbyte)(127)));
      } else {
        v1 = (uint)(object)(a0.f1);
      }
    } else {
      try {
        a5 = P.Id<S7>(a5);
        throw new OverflowException();
      } catch (OverflowException v8) when ((P.J2_3(a0.f5, ((int?)(a0.f5)).GetValueOrDefault(), "ab") > a0.f5)) {
        P.H(v8.GetType().Name);
      } catch (Exception) {
      }
    }
    P.H(P.AS(a5.f0, P.Id<V128>(default(V128)), new SA { a = a0.f5, v = ((P.K((long)(-9223372036854775807L)) <= P.K((long)(67L))) ? default(V128) : default(V128)), b = ((P.K(1e19) >= P.K(1e19)) ? P.K((long)(7L)) : P.K((long)(3L))) }, P.KA0.AN(a0.f5, ((P.K((long)(-9223372036854775807L)) <= P.K((long)(67L))) ? default(V128) : default(V128)), a5.f0, ((a0.f2 >= a0.f0) ? default(I128) : a5.n.f0))));
    if (((v1 >= v1) ? true : a3)) {
      for (int v9 = 0; v9 < 1; v9++) {
        if ((a1 ? a3 : a3)) {
          try {
            P.H(1);
            a0.f3 = (a1 ? P.Nul<int>(a0.f3) : unchecked((int)(P.K((ulong)(0UL)))));
            P.H(((Func<int, V128, byte, I128, int>)P.KA0.AV)(BitConverter.SingleToInt32Bits(MathF.Abs(P.K(-2.25f))), ((P.K(0f) >= a0.f2) ? default(V128) : default(V128)), a5.f0, P.Nul<I128>(a5.n.f0)));
            if ((P.K((long)(2L)) != P.K((long)(9223372036854775806L)))) throw new InvalidOperationException();
          } catch (OverflowException v10) when ((((a0.f1 <= v1) ? P.K((ulong)(0UL)) : P.K((ulong)(18446744073709551614UL))) < ((v1 < a0.f1) ? P.K((ulong)(0UL)) : P.K((ulong)(6UL))))) {
            P.H(v10.GetType().Name);
            V128 v11 = ((Func<long, V128, int, V128>)P.AR)((a3 ? P.K((long)(2L)) : P.K((long)(-9223372036854775807L))), Mk.V128(a0.f3), P.KA0.AN(((a0.f1 != a0.f1) ? a0.f3 : v9), ((a0.f1 == P.K((uint)(0u))) ? default(V128) : default(V128)), a4, ((a0.f0 != a0.f2) ? a5.n.f0 : a5.n.f0)));
          } catch (ArgumentException v12) when (P.FN(a0.f5, v12.GetType().Name.Length)) {
            P.H(v12.GetType().Name);
            a5.n = Mk.S0(v9);
            P.H(P.AS(a5.f0, P.Nul<V128>(default(V128)), new SA { a = P.Nul<int>(a0.f3), v = ((P.K((long)(81L)) > P.K((long)(-2178702359620298730L))) ? default(V128) : default(V128)), b = ((P.K(-129.0) < P.K(1e19)) ? P.K((long)(9223372036854775807L)) : P.K((long)(7L))) }, ((Func<int, V128, byte, I128, int>)P.AL1)(P.Nul<int>(a0.f3), ((P.K((long)(81L)) > P.K((long)(-2178702359620298730L))) ? default(V128) : default(V128)), a5.f0, ((v1 > v1) ? a5.n.f0 : a5.n.f0))));
          } catch (DivideByZeroException v13) when ((P.Set(ref a0, (P.K(a0) with { f1 = P.K((uint)(0u)), f5 = P.K((int)(1)), f3 = a0.f3, f2 = a0.f0, f0 = P.K(1.5f), f4 = a0.f4 })) & true)) {
            P.H(v13.GetType().Name);
            await Task.Delay(0);
            int v14 = unchecked((int)((int)(v9) | (int)(a0.f3)));
          }
          int v15 = BitConverter.SingleToInt32Bits(MathF.Abs(P.K(-2.25f)));
        }
        S3 v16 = new S3 { f3 = ((a0.f5 >= a0.f3) ? a0.f5 : a0.f3), f0 = unchecked((int)((int)(a0.f3) & (int)(a0.f3))), f4 = ((P.K(-0.0) > P.K(1e19)) ? a0.f5 : a0.f3), f1 = (a3 ? P.K((char)(65535)) : P.K((char)(0))), f2 = (a3 ? P.K((short)(-32767)) : P.K((short)(32767))) };
        S4 v17 = Mk.S4(v16.f3).WithFirst(P.K((sbyte)(-128)));
      }
    }
    Dec v18 = ((P.K(1.5) != P.K(3e9)) ? Mk.Dec((a0.f5) & 1023) : ((P.K(255.5) == P.K(-0.0)) ? default(Dec) : default(Dec)));
    S5 v19 = Mk.S5(a0.f5).WithFirst(((a0.f4 == a0.f0) ? P.K((long)(3187309369958880588L)) : P.K((long)(-6161323754808789516L))));
    S4 v20 = new S4 { f0 = checked((sbyte)((uint)(((a0.f1 <= v1) ? P.K((sbyte)(2)) : P.K((sbyte)(-127)))) * (uint)(unchecked((sbyte)(P.K((sbyte)(127))))))) };
    P.H(a3);
    P.H(a5);
    P.H(v19);
    return Mk.S4(a0.f5).WithFirst(((sbyte?)(P.K((sbyte)(4)))).GetValueOrDefault()); }
 [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<V128> A11(VecI a0, S2 a1, S7 a2, S7 a3, S3 a4, ushort a5, S1 a6, S7 a7) {
    if (--P.Fuel < 0) return default;
    P.H(P.Pick<S4>((a4.f3 < a4.f0), ((a4.f3 < a4.f0) ? Mk.S4(51) : Mk.S4(33)), await Q.A2(P.M3<S4>(default(VecD), P.K((uint)(4294967295u)), default(S3)), ((P.K((long)(2L)) != P.K((long)(9223372036854775806L))) && (P.K((uint)(0u)) <= P.K((uint)(85066554u)))), a6.f1, ((a1.f0 >= a1.f0) ? true : true), unchecked((byte)((int)(a6.f0) | (int)(a2.f0))), Mk.S7(a4.f3))));
    byte v1 = unchecked((byte)((ulong)(a7.f0) | (ulong)(a2.f0)));
    switch (checked(((int)(a4.f4) & 0xFFF) + P.K(1))) {
      case 0: {
        v1 = P.M5(default(VecD), Mk.S1(19), P.K((uint)(1u)), default(S4));
      break; }
      case 1: {
        float v3 = 1f / MathF.Min(-0f, a1.f0);
      break; }
      default: {
        float v4 = 1f / MathF.Min(-0f, a1.f0);
      break; }
    }
    v1 = (a2.f0, default(S8)).Item1;
    try {
      P.H(await Q.A2(P.Arr<S6>(Mk.S6(38), Mk.S6(23))[1], P.Arr2<bool>(false, true)[1, 0], (-a6.f1), ((P.K(-129.0) > P.K(1e-3)) ? true : true), (byte)(object)(a2.f0), a2));
      V128 v5 = ((Func<long, V128, int, V128>)P.AR)(unchecked((long)((ulong)(P.K((long)(1L))) << (int)(a4.f3))), Mk.V128(a4.f0), P.AG<V128>(a4.f4, ((a4.f4 <= a4.f0) ? default(V128) : default(V128)), unchecked((byte)(P.K((uint)(0u)))), ((P.K((long)(3L)) < P.K((long)(1L))) ? a7.n.f0 : a7.n.f0)));
      S4 v6 = await Q.A2(P.Id<S6>(Mk.S6(5)), ((P.K(1.5f) == a1.f0) || (P.K(16777217f) < a1.f0)), ((P.K((uint)(0u)) == P.K((uint)(4294967295u))) ? a6.f1 : a6.f1), P.Arr2<bool>(false, true)[1, 0], unchecked((byte)((int)(v1) << (int)(a4.f3))), ((P.K((uint)(0u)) > P.K((uint)(0u))) ? a7 : a3));
      try {
        S5 v7 = P.Pick<S5>((P.K((uint)(2u)) > P.K((uint)(93334743u))), (false ? Mk.S5(34) : default(S5)), Mk.S5(a4.f0).WithFirst(P.K((long)(-9223372036854775807L))));
      } finally {
        try {
          S8 v8 = P.M4();
          P.H(P.Kx.M10());
          P.H(checked(a4.f4 * a4.f3));
        } catch (ArgumentException v9) when (P.FN(BitConverter.SingleToInt32Bits(MathF.Abs(P.K(-0f))), v9.GetType().Name.Length)) {
          P.H(v9.GetType().Name);
        } catch (Exception) {
        }
      }
      if ((a1.f0 <= a1.f0)) throw new NullReferenceException();
    } catch (ArgumentException v10) when ((P.Thr(unchecked((int)(P.K(-129.0)))) > 1)) {
      P.H(v10.GetType().Name);
      a5 = a5;
    } catch (Exception) {
    }
    switch (P.Eff2(unchecked((int)(P.K((int)(-98)))))) {
      case 0: {
        double v11 = Math.Max(P.K(-0.0), 2.0);
      break; }
      case 1: {
      break; }
    }
    P.H(a0);
    P.H(a5);
    P.H(a1);
    return ((P.K((uint)(0u)) == P.K((uint)(2u))) ? ((P.K((uint)(93u)) < P.K((uint)(0u))) ? default(V128) : default(V128)) : (V128)(object)(default(V128))); }
}
