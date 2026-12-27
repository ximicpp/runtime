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
[StructLayout(LayoutKind.Sequential, Pack=1)] public struct S0 { public int f0; public float f1; public int f2;
  public S0(int s) { this = default; f0 = Mk.Int(s + 0); f1 = Mk.Float(s + 1); f2 = Mk.Int(s + 2); }
  public int Inst(int a) { P.H(f0); P.H(f1); P.H(f2); return a + 0; }
  public S0 WithFirst(int v) { S0 t = this; t.f0 = v; return t; } }
[StructLayout(LayoutKind.Sequential)] public struct S1 { public long f0; public double f1; public byte f2;
  public S1(int s) { this = default; f0 = Mk.Long(s + 0); f1 = Mk.Double(s + 1); f2 = Mk.Byte(s + 2); }
  public int Inst(int a) { P.H(f0); P.H(f1); P.H(f2); return a + 1; }
  public S1 WithFirst(long v) { S1 t = this; t.f0 = v; return t; } }
[StructLayout(LayoutKind.Sequential)] public struct S2 { public S0 n; public float f0; public int f1;
  public S2(int s) { this = default; n = Mk.S0(s + 0); f0 = Mk.Float(s + 1); f1 = Mk.Int(s + 2); }
  public int Inst(int a) { P.H(n); P.H(f0); P.H(f1); return a + 2; }
  public S2 WithFirst(S0 v) { S2 t = this; t.n = v; return t; } }
[StructLayout(LayoutKind.Sequential)] public struct S3 { public long f0; public long f1;
  public S3(int s) { this = default; f0 = Mk.Long(s + 0); f1 = Mk.Long(s + 1); }
  public int Inst(int a) { P.H(f0); P.H(f1); return a + 3; }
  public S3 WithFirst(long v) { S3 t = this; t.f0 = v; return t; } }
[StructLayout(LayoutKind.Sequential)] public struct S4 { public S1 n; public sbyte f0;
  public S4(int s) { this = default; n = Mk.S1(s + 0); f0 = Mk.Sbyte(s + 1); }
  public int Inst(int a) { P.H(n); P.H(f0); return a + 4; }
  public S4 WithFirst(S1 v) { S4 t = this; t.n = v; return t; } }
[StructLayout(LayoutKind.Sequential)] public struct S5 { public short f0; public short f1; public S4 n; public short f2; public short f3; public short f4;
  public S5(int s) { this = default; f0 = Mk.Short(s + 0); f1 = Mk.Short(s + 1); n = Mk.S4(s + 2); f2 = Mk.Short(s + 3); f3 = Mk.Short(s + 4); f4 = Mk.Short(s + 5); }
  public int Inst(int a) { P.H(f0); P.H(f1); P.H(n); P.H(f2); P.H(f3); P.H(f4); return a + 5; }
  public S5 WithFirst(short v) { S5 t = this; t.f0 = v; return t; } }
[StructLayout(LayoutKind.Sequential)] public struct S6 { public long f0; public long f1; public long f2;
  public S6(int s) { this = default; f0 = Mk.Long(s + 0); f1 = Mk.Long(s + 1); f2 = Mk.Long(s + 2); }
  public int Inst(int a) { P.H(f0); P.H(f1); P.H(f2); return a + 6; }
  public S6 WithFirst(long v) { S6 t = this; t.f0 = v; return t; } }
[StructLayout(LayoutKind.Sequential)] public struct S7 { public S5 n; public double f0; public long f1;
  public S7(int s) { this = default; n = Mk.S5(s + 0); f0 = Mk.Double(s + 1); f1 = Mk.Long(s + 2); }
  public int Inst(int a) { P.H(n); P.H(f0); P.H(f1); return a + 7; }
  public S7 WithFirst(S5 v) { S7 t = this; t.n = v; return t; } }
[StructLayout(LayoutKind.Sequential)] public struct S8 { public int f0; public float f1; public sbyte f2; public sbyte f3;
  public S8(int s) { this = default; f0 = Mk.Int(s + 0); f1 = Mk.Float(s + 1); f2 = Mk.Sbyte(s + 2); f3 = Mk.Sbyte(s + 3); }
  public int Inst(int a) { P.H(f0); P.H(f1); P.H(f2); P.H(f3); return a + 8; }
  public S8 WithFirst(int v) { S8 t = this; t.f0 = v; return t; } }
[StructLayout(LayoutKind.Sequential)] public struct S9 { public int f0; public float f1; public float f2;
  public S9(int s) { this = default; f0 = Mk.Int(s + 0); f1 = Mk.Float(s + 1); f2 = Mk.Float(s + 2); }
  public int Inst(int a) { P.H(f0); P.H(f1); P.H(f2); return a + 9; }
  public S9 WithFirst(int v) { S9 t = this; t.f0 = v; return t; } }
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
 public static S9 S9(int s) => new S9(s);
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
unsafe partial class K0 : IK { public int kf = 5; public S0 kfS0; public S1 kfS1; public S2 kfS2; public S3 kfS3; public S4 kfS4; public S5 kfS5; public S6 kfS6; public S7 kfS7; public S8 kfS8; public S9 kfS9;
  public virtual S0 V0(S0 a, int b) { P.H(b + kf); kfS0 = a; return a; }
  public virtual S1 V1(S1 a, int b) { P.H(b + kf); kfS1 = a; return a; }
  public virtual S2 V2(S2 a, int b) { P.H(b + kf); kfS2 = a; return a; }
  public virtual S3 V3(S3 a, int b) { P.H(b + kf); kfS3 = a; return a; }
}
class K1 : K0 {
  public override S0 V0(S0 a, int b) { kf += b; S0 t = a; t.f0 = Mk.Int(b); return kf > 7 ? t : a; }
  public override S1 V1(S1 a, int b) { kf += b; S1 t = a; t.f0 = Mk.Long(b); return kf > 7 ? t : a; }
  public override S2 V2(S2 a, int b) { kf += b; S2 t = a; t.n = Mk.S0(b); return kf > 7 ? t : a; }
  public override S3 V3(S3 a, int b) { kf += b; S3 t = a; t.f0 = Mk.Long(b); return kf > 7 ? t : a; }
}
static unsafe class Nat {
 [DllImport("fz")] public static extern S0 NS0_0(float a0, long a1, long a2, byte a3);
 [DllImport("fz")] public static extern S0 RS0(S0* a, int b);
 [DllImport("fz")] public static extern S1 NS1_0(long a0, S9 a1, long a2, S1 a3, S1 a4, byte a5);
 [DllImport("fz")] public static extern S1 RS1(S1* a, int b);
 [DllImport("fz")] public static extern S2 NS2_0(int a0, byte a1, double a2);
 [DllImport("fz")] public static extern S2 RS2(S2* a, int b);
 [DllImport("fz")] public static extern S3 NS3_0(long a0, int a1);
 [DllImport("fz")] public static extern S3 RS3(S3* a, int b);
 [DllImport("fz")] public static extern S4 NS4_0(long a0);
 [DllImport("fz")] public static extern S4 RS4(S4* a, int b);
 [DllImport("fz")] public static extern S5 NS5_0(int a0, short a1, double a2);
 [DllImport("fz")] public static extern S5 RS5(S5* a, int b);
 [DllImport("fz")] public static extern S6 NS6_0(S9 a0, S1 a1, S6 a2, S6 a3);
 [DllImport("fz")] public static extern S6 RS6(S6* a, int b);
 [DllImport("fz")] public static extern S7 NS7_0(S1 a0, double a1);
 [DllImport("fz")] public static extern S7 RS7(S7* a, int b);
 [DllImport("fz")] public static extern S8 NS8_0(S8 a0);
 [DllImport("fz")] public static extern S8 RS8(S8* a, int b);
 [DllImport("fz")] public static extern S9 NS9_0(long a0, double a1, S2 a2, long a3);
 [DllImport("fz")] public static extern S9 RS9(S9* a, int b);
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
 public static void H(object v) { switch (v) { case null: HU(6); break; case string s: H(s); break; case byte x0: HU(20); H(x0); break; case sbyte x1: HU(21); H(x1); break; case short x2: HU(22); H(x2); break; case ushort x3: HU(23); H(x3); break; case char x4: HU(24); H(x4); break; case int x5: HU(25); H(x5); break; case uint x6: HU(26); H(x6); break; case long x7: HU(27); H(x7); break; case ulong x8: HU(28); H(x8); break; case float x9: HU(29); H(x9); break; case double x10: HU(30); H(x10); break; case bool x11: HU(31); H(x11); break; case S0 x12: HU(32); H(x12); break; case S1 x13: HU(33); H(x13); break; case S2 x14: HU(34); H(x14); break; case S3 x15: HU(35); H(x15); break; case S4 x16: HU(36); H(x16); break; case S5 x17: HU(37); H(x17); break; case S6 x18: HU(38); H(x18); break; case S7 x19: HU(39); H(x19); break; case S8 x20: HU(40); H(x20); break; case S9 x21: HU(41); H(x21); break; case Vec2 x22: HU(42); H(x22); break; case Vec3 x23: HU(43); H(x23); break; case Vec4 x24: HU(44); H(x24); break; case VecI x25: HU(45); H(x25); break; case VecD x26: HU(46); H(x26); break; case V64 x27: HU(47); H(x27); break; case V128 x28: HU(48); H(x28); break; case V256 x29: HU(49); H(x29); break; case I128 x30: HU(50); H(x30); break; case Dec x31: HU(51); H(x31); break; default: HU(9); break; } }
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
 public static void H(S0 v) { H(v.f0); H(v.f1); H(v.f2); }
 public static void H(S1 v) { H(v.f0); H(v.f1); H(v.f2); }
 public static void H(S2 v) { H(v.n); H(v.f0); H(v.f1); }
 public static void H(S3 v) { H(v.f0); H(v.f1); }
 public static void H(S4 v) { H(v.n); H(v.f0); }
 public static void H(S5 v) { H(v.f0); H(v.f1); H(v.n); H(v.f2); H(v.f3); H(v.f4); }
 public static void H(S6 v) { H(v.f0); H(v.f1); H(v.f2); }
 public static void H(S7 v) { H(v.n); H(v.f0); H(v.f1); }
 public static void H(S8 v) { H(v.f0); H(v.f1); H(v.f2); H(v.f3); }
 public static void H(S9 v) { H(v.f0); H(v.f1); H(v.f2); }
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
 public static bool HR(S9 v) { H(v); return (C & 1) != 0; }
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
 [MethodImpl(MethodImplOptions.NoInlining)] public static unsafe Vec2 M0(S2 a0, double a1) {
    if (--P.Fuel < 0) return default;
    S9 v1 = Mk.S9(15);
    S3 v2 = Mk.S3(44);
    S0 v3 = Mk.S0(33);
    P.H(Nat.NS8_0(Mk.S8(40)));
    P.H(((v2.f1 == v2.f0) ? (true ? default(V128) : default(V128)) : ((v1.f1 >= P.K(-2.25f)) ? default(V128) : default(V128))));
    v1 = ((P.K((long)(2L)) > v2.f0) ? v1 : v1);
    S5 v4 = ((v3.f0 > BitConverter.SingleToInt32Bits(MathF.Abs(P.K(100f)))) ? Mk.S5(v3.f0) : new S5 { f2 = unchecked((short)((long)(P.K((short)(32767))) >>> (int)(P.K((byte)(0))))), n = P.Pick<S4>((P.K((ulong)(18446744073709551615UL)) == P.K((ulong)(18446744073709551615UL))), default(S4), Mk.S4(14)), f3 = (false ? P.K((short)(1)) : P.K((short)(2))), f4 = ((P.K(0.0) > P.K(0.0)) ? P.K((short)(1)) : P.K((short)(32767))) });
    try {
      S9* v5 = stackalloc S9[4 + ((unchecked((int)BitOperations.LeadingZeroCount((uint)(v1.f0)))) & 15)];
      P.H(v5[2]);
      for (int v5_ = 0; v5_ < 4; v5_++) v5[v5_] = ((a0.n.f1 != a0.f0) ? v1 : v1);
      v4 = new S5 { f3 = ((P.K((uint)(0u)) < P.K((uint)(7u))) ? v4.f2 : ((P.K((ulong)(3UL)) == P.K((ulong)(1UL))) ? v4.f2 : P.K((short)(-32767)))), f4 = v4.f2, f2 = ((P.K(100f) >= v1.f2) ? unchecked((short)((int)(v4.f2) | (int)(v4.f1))) : checked((short)((ulong)(v4.f3) - (ulong)(v4.f2)))), f0 = ((v5[2].f0 == v5[2].f0) ? unchecked((short)((long)(v4.f3) << (int)(v4.n.n.f2))) : v4.f4) };
      if (false) throw new ArgumentException();
    } catch (ArgumentException v6) when ((v6 is ArgumentException)) {
      P.H(v6.GetType().Name);
      P.H(P.KA0.AV((true ? P.K((int)(-2147483647)) : a0.f1), Mk.V128(P.K(int.MinValue)), v4.n.n.f2, ((v1.f1 >= P.K(100f)) ? default(I128) : default(I128))));
      short v7 = v4.f3;
    } catch (Exception) {
      bool v8 = ((v4.n.n.f1 < P.K(-129.0)) ? true : true);
    }
    a0.f1 = ((P.K(255.5) != a1) ? P.Pick<int>((v1.f1 != P.K(1e-3f)), v1.f0, P.K((int)(-2147483647))) : ((a0.n.f2 != P.K(int.MinValue)) ? v3.f2 : P.K((int)(-1506668573))));
    S1 v9 = (P.K(v4.n.n) with { f0 = v4.n.n.f0, f1 = v4.n.n.f1 });
    P.H(v4);
    P.H(a1);
    P.H(v2);
    return ((P.K((uint)(7u)) >= P.K((uint)(2293554091u))) ? ((v3.f2 > P.K((int)(1177753492))) ? default(Vec2) : default(Vec2)) : ((a0.n.f1 == P.K(-0f)) ? default(Vec2) : default(Vec2))); }
 [MethodImpl(MethodImplOptions.NoInlining)] public static unsafe S4 M2(char a0, out float a1, uint a2, ref short a3, S4 a4, S3 a5, double a6, S9 a7) {
    a1 = Mk.Float(26);
    if (--P.Fuel < 0) return default;
    S8 v1 = Mk.S8(39);
    try {
      if ((unchecked((int)(v1.f0)) < a7.f0)) {
        try {
          try {
            V128 v2 = ((Func<long, V128, int, V128>)P.AR)(Unsafe.BitCast<double, long>(P.K(-129.0)), Mk.V128(a7.f0), P.AL1(((int?)(a7.f0)).GetValueOrDefault(), (false ? default(V128) : default(V128)), ((a4.n.f1 != P.K(1e19)) ? a4.n.f2 : a4.n.f2), Mk.I128(a7.f0)));
            S8 v3 = ((a2 < a2) ? v1 : Mk.S8(77));
            switch ((int)P.Bx(a7.f0) & 7) {
              case 0: case 41: {
              break; }
              case 2: {
              break; }
              case 3: {
              break; }
              default: {
                v3 = ((P.K((ulong)(4UL)) < P.K((ulong)(18446744073709551614UL))) ? Mk.S8(15) : v1);
                if (P.Pick(true, 1, 2) == 2) { P.H(((a7.f0 < P.K((int)(2147483647))) ? v1.f0 : a7.f0)); }
              break; }
            }
            v3 = new S8 { f0 = a7.f0 };
            P.H(P.AS(unchecked((byte)((int)(a4.n.f2) % ((int)(a4.n.f2) | 1))), (v2 - v2), new SA { a = v1.f0, v = Mk.V128(v1.f0), b = ((P.K((long)(2L)) > a4.n.f0) ? a5.f1 : P.K((long)(7L))) }, P.AD1(v1.f0, Mk.V128(v1.f0), unchecked((byte)((int)(a4.n.f2) % ((int)(a4.n.f2) | 1))), Mk.I128(a7.f0))));
            if ((P.K((ulong)(3UL)) <= P.K((ulong)(2UL)))) throw new ArgumentException();
          } catch (NullReferenceException v6) when ((P.Thr(BitConverter.SingleToInt32Bits(MathF.Abs(P.K(16777217f)))) != 1)) {
            P.H(v6.GetType().Name);
            S4 v7 = a4;
            P.H(P.AL1((int)(object)(P.K((int)(2147483646))), ((P.K((uint)(0u)) <= a2) ? default(V128) : default(V128)), v7.n.f2, ((I128?)(default(I128))).GetValueOrDefault()));
          } catch (InvalidOperationException v8) when ((P.Thr(unchecked((int)(a5.f1))) != 1)) {
            P.H(v8.GetType().Name);
            Vec2 v9 = M0(Mk.S2(2), a6);
          } catch (Exception v10) when (P.FG((object)((default(V64) + default(V64))), false)) {
            P.H(v10.GetType().Name);
            ushort v11 = (false ? unchecked((ushort)((uint)(P.K((ushort)(92))) - (uint)(P.K((ushort)(0))))) : unchecked((ushort)((int)(P.K((ushort)(60045))) * (int)(P.K((ushort)(3))))));
          } finally {
            S8 v12 = ((v1.f1 != v1.f1) ? v1 : default(S8));
          }
          S3 v13 = Mk.S3(a7.f0).WithFirst(a5.f0);
          S1 v14 = (false ? P.Pick<S1>(true, default(S1), Mk.S1(32)) : ((a2 != a2) ? Mk.S1(32) : a4.n));
          P.H(checked(P.Id<int>(a7.f0) * a7.f0));
        } catch (ArgumentException v15) when (P.F((v1.f0 > P.K((int)(0))))) {
          P.H(v15.GetType().Name);
          S6 v16 = Mk.S6(P.K((int)(2147483647))).WithFirst(a5.f1);
        }
      }
      S0 v17 = (false ? ((a7.f0 != v1.f0) ? Mk.S0(36) : Mk.S0(36)) : (P.K(Mk.S0(61)) with { f2 = v1.f0, f1 = v1.f1, f0 = a7.f0 }));
      P.H(P.Thr(((a4.n.f1 >= a4.n.f1) ? P.K((int)(0)) : a7.f0)) + 1);
    } catch (NullReferenceException v18) when (((v1.f0 = a7.f0) > ((a2 >= a2) ? a7.f0 : P.K(int.MinValue)))) {
      P.H(v18.GetType().Name);
      uint v19 = unchecked((uint)((uint)(a2) >> (int)(a4.n.f2)));
      S4 v20 = Nat.NS4_0(checked((long)(v1.f3)));
    } catch (Exception v21) when (P.HR(a7.f0)) {
      P.H(v21.GetType().Name);
      S4 v22 = (P.K(a4) with { n = Mk.S1(15) });
    } catch (Exception) {
      S2 v23 = (P.K(((P.K((ulong)(3UL)) >= P.K((ulong)(1UL))) ? Mk.S2(9) : default(S2))) with { n = ((a2 < P.K((uint)(4294967295u))) ? default(S0) : Mk.S0(14)), f1 = checked((int)(a6)) });
    }
    S8 v24 = (true ? v1 : v1);
    S7 v25 = new S7 { f0 = P.K(1.5) };
    short v26 = unchecked((short)((int)(unchecked((short)(v24.f0))) & (int)((false ? P.K((short)(7)) : a3))));
    S1 v27 = ((a5.f0 >= a5.f1) ? a4.n : new S1 { f1 = a6 });
    S3 v28 = (P.K((true ? Nat.NS3_0(P.K((long)(9223372036854775807L)), a7.f0) : a5)) with { f1 = (true ? v25.f1 : v25.f1) });
    P.H(a7);
    P.H(a5);
    P.H(v24);
    return new S4 { n = Mk.S1(v24.f0).WithFirst(v28.f1) }; }
 public static unsafe S8 M4(S0 a0, ref S3 a1, S3 a2, Vec3 a3, bool a4, S4 a5, V64 a6, sbyte a7, out S3 a8, in float a9, S5 a10, in V64 a11, V256 a12) {
    a8 = Mk.S3(46);
    if (--P.Fuel < 0) return default;
    S6* v1 = stackalloc S6[4 + ((((P.K((uint)(2u)) == P.K((uint)(4294967295u))) ? a0.f2 : a0.f0)) & 15)];
    for (int v1_ = 0; v1_ < 4; v1_++) v1[v1_] = Q.A3(default(S9), default(Vec2)).GetAwaiter().GetResult();
    try {
      FB2 v2 = P.MkFB2(unchecked((int)(a0.f2)));
      P.HFB2(v2);
      a1 = (S3)(object)(a2);
      VecD v3 = (((P.K((ulong)(18446744073709551615UL)) == P.K((ulong)(18446744073709551614UL))) ? default(VecD) : default(VecD)) * ((a1.f0 > a2.f1) ? default(VecD) : default(VecD)));
      try {
        P.H(P.AS(P.Arr<byte>(P.K((byte)(0)), a5.n.f2)[0], ((a5.n.f1 > a10.n.n.f1) ? default(V128) : default(V128)), new SA { a = ((a0.f1 >= a9) ? a0.f0 : P.K((int)(7))), v = ((P.K((uint)(0u)) > P.K((uint)(1u))) ? default(V128) : default(V128)), b = ((P.K((ulong)(1UL)) < P.K((ulong)(18446744073709551614UL))) ? v1[2].f2 : a8.f1) }, ((Func<int, V128, byte, I128, int>)P.KA0.AV)(((a0.f1 >= a9) ? a0.f0 : P.K((int)(7))), ((P.K((uint)(0u)) > P.K((uint)(1u))) ? default(V128) : default(V128)), P.Arr<byte>(P.K((byte)(0)), a5.n.f2)[0], (default(I128) + default(I128)))));
        try {
          a0 = new S0 { f1 = a0.f1, f2 = a0.f2, f0 = a0.f0 };
        } finally {
          double v4 = Math.Min(((P.K(-2.25) != P.K(255.5)) ? P.K(255.5) : a5.n.f1), a10.n.n.f1);
        }
        if ((a9 >= a9)) throw new NullReferenceException();
      } catch (Exception v5) when (P.HR(a10.n.n.f2)) {
        P.H(v5.GetType().Name);
        S8 v6 = new S8 { f3 = ((P.K((long)(-7104926906776862340L)) < a10.n.n.f0) ? ((v1[2].f0 > a1.f1) ? a5.f0 : a5.f0) : unchecked((sbyte)((int)(a10.n.f0) & (int)(a5.f0)))), f2 = (a4 ? P.Pick<sbyte>((a0.f1 != a0.f1), a5.f0, a5.f0) : unchecked((sbyte)((long)(a7) / ((long)(a10.n.f0) | 1)))) };
      } catch (DivideByZeroException v7) when (P.FT((P.K((ulong)(1UL)) <= P.K((ulong)(12UL))))) {
        P.H(v7.GetType().Name);
        throw;
      } catch (Exception v8) when ((((a0.f2 = ((P.K((ulong)(7UL)) <= P.K((ulong)(18446744073709551615UL))) ? a0.f2 : P.K((int)(2147483646)))) > ((int?)(a0.f0)).GetValueOrDefault()) & (v8 is InvalidOperationException))) {
        P.H(v8.GetType().Name);
        float v9 = (float)(a10.n.n.f0);
        switch (unchecked((int)((int)(a0.f0) & (int)(a0.f2))) & 3) {
          case 0: {
            ref S4 v10 = ref a5;
            P.H(1);
          break; }
          case 1: {
            P.H(1);
          break; }
        }
      } catch (Exception) {
      }
      throw new OverflowException();
    } catch (OverflowException v11) when (P.FG((object)((false ? default(I128) : default(I128))), (a8.f0 >= v1[2].f1))) {
      P.H(v11.GetType().Name);
    } catch (Exception) {
      V128 v12 = ((P.K((uint)(1u)) == P.K((uint)(1u))) ? ((a0.f2 != a0.f0) ? default(V128) : default(V128)) : P.Arr2<V128>(default(V128), default(V128))[1, 0]);
    }
    ref S0 v13 = ref a0;
    short v14 = unchecked((short)((ulong)(P.K((short)(0))) + (ulong)(a10.f1)));
    int v15 = unchecked((int)(((v13.f2 != v13.f0) ? MathF.Min(v13.f1, P.K(1.5f)) : ((a9 <= v13.f1) ? v13.f1 : P.K(-0f)))));
    V64 v16 = Mk.V64(a0.f0);
    P.H(a6);
    P.H(a7);
    P.H(a10);
    return ((a9 > a0.f1) ? ((a2.f0 < a10.n.n.f0) ? Mk.S8(59) : Mk.S8(6)) : P.Id<S8>(Mk.S8(70))); }
 [MethodImpl(MethodImplOptions.NoInlining)] public static unsafe S8 M6(S7 a0, S7 a1, S7 a2, in int a3, ulong a4, VecI a5) {
    if (--P.Fuel < 0) return default;
    S7 v1 = Mk.S7(15);
    S1 v2 = Mk.S1(49);
    S8 v3 = Mk.S8(33);
    try {
      S6 v4 = new S6 { f0 = a2.f1, f1 = v2.f0, f2 = P.K((long)(3551358999766291971L)) };
      if ((v3.f1 == v3.f1)) {
        ref S4 v5 = ref a2.n.n;
        if ((unchecked((ulong)((ulong)(a4) + (ulong)(a4))) >= unchecked((ulong)((uint)(a4) + (uint)(a4))))) {
          a0.n.n.n = ((a1.f0 != a0.f0) ? P.Nul<S1>(a2.n.n.n) : (true ? default(S1) : v5.n));
        }
        if ((unchecked((int)((uint)(v3.f0) + (uint)(P.K((int)(-1343067413))))) <= unchecked((int)((int)(v3.f0) & (int)(v3.f0))))) {
          P.H(1);
        }
      } else {
        if ((a0.f1 != v4.f0)) throw new NullReferenceException();
        if ((unchecked((int)((int)(a3) & (int)(P.K((int)(1))))) < unchecked((int)((uint)(v3.f0) - (uint)(P.K((int)(7))))))) {
          a2 = a0;
          P.H(1);
          try {
            bool v6 = P.Thr(((P.K((uint)(0u)) < P.K((uint)(1u))) ? v3.f0 : a3)) == 1 || P.Eff(((P.K((uint)(1u)) != P.K((uint)(1u))) ? P.K((int)(0)) : a3)) == 2;
          } catch (NullReferenceException) { P.H(6); }
        }
      }
      if ((((P.K((uint)(3u)) == P.K((uint)(7u))) ? v3.f0 : a3) >= ((v2.f0 == P.K((long)(9223372036854775807L))) ? P.K((int)(1813509792)) : a3))) {
        S5 v7 = ((P.K((long)(0L)) >= v1.f1) ? (false ? a0.n : a0.n) : (a0.n, P.K((ushort)(1))).Item1);
        S1 v8 = v7.n.n;
        int v9 = 0; do {
          v8 = P.RR<S1>(ref v2);
        } while (++v9 < 3 && P.Eff2(P.Arr<int>(a3, a3)[1]) > 1);
        v8 = new S1 { f0 = a2.f1 };
      } else {
        P.H(Mk.S3(3).Inst(unchecked((int)((long)(v3.f0) + (long)(a3)))));
        switch ((int)P.Bx(P.Arr2<int>(P.K((int)(-2147483647)), v3.f0)[1, 0]) & 3) {
          case 0: {
          break; }
          case 1: {
            for (int v12 = 0; v12 < 0; v12++) { P.H(v12); }
            long v13 = Math.Abs((long)a3) + (long)v3.f0;
          break; }
        }
      }
    } catch (OverflowException) {
      S4 v14 = Mk.S4(P.K((int)(2147483647))).WithFirst(((v3.f1 > P.K(0f)) ? v1.n.n.n : v2));
      S1 v15 = (S1)(object)((S1)(object)(Mk.S1(89)));
    } finally {
      S8 v16 = (false ? ((a1.f1 <= a2.f1) ? v3 : v3) : ((a3 > a3) ? v3 : Mk.S8(26)));
      S8 v17 = ((S8?)(v3)).GetValueOrDefault();
    }
    S0 v18 = (true ? Mk.S0(95) : Mk.S0(90));
    S7 v19 = P.Nul<S7>((S7)(object)(Mk.S7(93)));
    S9 v20 = Nat.NS9_0((long)(object)(v19.f1), ((a4 == a4) ? a1.f0 : v2.f1), ((a1.f0 != a0.f0) ? default(S2) : Mk.S2(25)), a1.f1);
    double v21 = Math.Abs(P.Pick<double>((P.K((long)(3L)) == P.K(long.MinValue)), P.Id<double>(a0.f0), (double)(a1.f0)));
    P.H(v3);
    P.H(v20);
    P.H(a5);
    return MemoryMarshal.CreateSpan(ref v3, 1)[0]; }
 public static unsafe S8 M7() {
    if (--P.Fuel < 0) return default;
    S6 v1 = Mk.S6(32);
    S2 v2 = Mk.S2(22);
    S5 v3 = Mk.S5(28);
    v1 = v1;
    v2.n.f0 = v2.n.f0;
    v3 = (true ? (P.K(v3) with { f1 = v3.f3, f3 = P.K((short)(-32768)), n = v3.n, f2 = v3.f2, f0 = P.K((short)(3)), f4 = v3.f0 }) : new S5 { f1 = v3.f0, f0 = v3.f3, f4 = v3.f0 });
    P.H(((IA)P.KA0).AV(v2.n.f0, (false ? default(V128) : default(V128)), ((P.K((ulong)(0UL)) == P.K((ulong)(2UL))) ? v3.n.n.f2 : v3.n.n.f2), ((P.K(0.0) < v3.n.n.f1) ? default(I128) : default(I128))));
    P.H(v3);
    P.H(v1);
    P.H(v2);
    return P.Id<S8>(((P.K((uint)(2u)) < P.K((uint)(1u))) ? Mk.S8(40) : Mk.S8(55))); }
 [MethodImpl(MethodImplOptions.NoInlining)] public static unsafe S8 M8(V128 a0, double a1, S8 a2, V128 a3, S5 a4, double a5) {
    if (--P.Fuel < 0) return default;
    S2 v1 = Mk.S2(5);
    S5 v2 = Mk.S5(0);
    ushort v3 = P.Pick<ushort>((P.Arr2<long>(P.K((long)(2L)), P.K((long)(2L)))[1, 1] >= v2.n.n.f0), ((P.K((uint)(1820445897u)) <= P.K((uint)(4294967295u))) ? unchecked((ushort)((ulong)(P.K((ushort)(49248))) ^ (ulong)(P.K((ushort)(7))))) : (ushort)(object)(P.K((ushort)(65535)))), unchecked((ushort)((uint)((true ? P.K((ushort)(0)) : P.K((ushort)(7)))) - (uint)(unchecked((ushort)((int)(P.K((ushort)(2))) * (int)(P.K((ushort)(2)))))))));
    P.H(1);
    FB0 v4 = P.MkFB0(v1.n.f2);
    P.HFB0(v4);
    if (((true ? P.K((uint)(43u)) : P.K((uint)(3u))) >= unchecked((uint)((ulong)(P.K((uint)(4294967294u))) - (ulong)(P.K((uint)(4294967295u))))))) {
      Vec4 v5 = ((a5 >= a1) ? (false ? default(Vec4) : default(Vec4)) : ((P.K((ulong)(0UL)) >= P.K((ulong)(48UL))) ? default(Vec4) : default(Vec4)));
      try {
        S0 v6 = new S0 { f1 = (true ? v1.f0 : v1.f0) };
        try {
          try {
            v6 = (true ? new S0 { f2 = P.K((int)(-2147483647)), f1 = a2.f1, f0 = v1.n.f0 } : ((v2.n.n.f1 != a4.n.n.f1) ? Mk.S0(94) : v1.n));
            P.H(P.Thr(a2.f0) + 1);
          } catch (NullReferenceException v7) when (P.F(false)) {
            P.H(v7.GetType().Name);
            P.H(((Func<int, V128, byte, I128, int>)P.KA0.AV)(unchecked((int)((ulong)(v1.n.f2) << (int)(P.K((byte)(1))))), (a0 + a0), P.Id<byte>(v2.n.n.f2), Mk.I128(P.K(int.MinValue))));
            throw;
          }
          S9 v8 = new S9 { f2 = ((P.K((ulong)(0UL)) <= P.K((ulong)(0UL))) ? (float)(object)(v1.n.f1) : ((P.K((ulong)(1UL)) > P.K((ulong)(9564774889426178462UL))) ? v1.n.f1 : a2.f1)), f1 = (-MathF.Abs(v1.f0)), f0 = checked((int)((ulong)(unchecked((int)((int)(v1.n.f2) * (int)(a2.f0)))) * (ulong)(unchecked((int)BitOperations.LeadingZeroCount((uint)(v1.n.f0)))))) };
          v8 = Nat.NS9_0(((a1 == P.K(1.5)) ? unchecked((long)((long)(v2.n.n.f0) - (long)(v2.n.n.f0))) : v2.n.n.f0), P.Id<double>(v2.n.n.f1), (P.K(new S2 { f1 = v4.b[2] }) with { n = new S0 { f0 = P.K((int)(-239643478)), f2 = v6.f2 }, f1 = v1.n.f2 }), unchecked((long)((int)(unchecked((long)(P.K((ulong)(18446744073709551615UL))))) % (int)(((long?)(P.K((long)(2204201331927317136L)))).GetValueOrDefault()))));
          if ((v1.f0 != P.K(1e-3f))) throw new ArgumentException();
        } finally {
          try {
            P.H(1);
            ulong v9 = P.Pick<ulong>((v6.f1 != v6.f1), ((P.K((uint)(10u)) != P.K((uint)(0u))) ? P.K((ulong)(1UL)) : P.K((ulong)(1UL))), P.Id<ulong>(P.K((ulong)(2UL))));
            throw new DivideByZeroException();
          } catch (Exception v10) when (((a2.f0 = unchecked((int)((int)(a2.f0) + (int)(v1.n.f0)))) > v1.f1)) {
            P.H(v10.GetType().Name);
            Vec4 v11 = P.Arr<Vec4>(v5, ((a2.f0 != P.K((int)(1))) ? (default(Vec4) * v5) : ((a5 != a5) ? v5 : default(Vec4))))[0];
          } finally {
            S8 v12 = Nat.NS8_0((P.K(Mk.S8(84)) with { f3 = a4.n.f0, f0 = v4.b[2], f2 = a2.f3 }));
          }
          short v13 = P.Arr2<short>(((P.K((ulong)(3UL)) > P.K((ulong)(7UL))) ? P.K((short)(1)) : a4.f4), unchecked((short)((long)(P.K((short)(27694))) - (long)(v2.f1))))[1, 0];
        }
        S4 v14 = Nat.NS4_0(a4.n.n.f0);
        try {
          S0 v15 = v1.n;
        } finally {
          S4 v16 = M2(unchecked((char)(v2.f2)), out a2.f1, ((P.K((int)(2)) > v1.n.f2) ? P.K((uint)(1u)) : P.K((uint)(3u))), ref a4.f0, Nat.NS4_0(P.K((long)(3L))), ((v2.n.n.f0 >= a4.n.n.f0) ? Mk.S3(82) : Mk.S3(11)), (double)(v2.n.n.f2), new S9 { f1 = v1.f0, f0 = v1.n.f2, f2 = v1.n.f1 });
        }
        P.H(P.Thr(BitConverter.SingleToInt32Bits(MathF.Abs(P.K(1e-3f)))) + 1);
      } catch (Exception v17) when ((P.Set(ref v1, v1) & (P.K(0f) == v1.f0))) {
        P.H(v17.GetType().Name);
        long v18 = v2.n.n.f0;
      } catch (DivideByZeroException v19) when (P.F((P.K((long)(3L)) > P.K((long)(7L))))) {
        P.H(v19.GetType().Name);
      } catch (NullReferenceException v20) when ((false ? true : false)) {
        P.H(v20.GetType().Name);
        S2 v21 = (S2)(object)(v1);
      } catch (Exception) {
        S6 v22 = (Q.A3(Mk.S9(60), default(Vec2)).GetAwaiter().GetResult(), ((v1.f1 >= P.K((int)(2147483647))) ? v4.b[2] : v1.f1)).Item1;
      }
    }
    P.H(v3);
    P.H(a1);
    P.H(a3);
    return P.Arr2<S8>(Nat.NS8_0(a2), a2)[1, 0]; }
 [MethodImpl(MethodImplOptions.NoInlining)] public static unsafe S4 M9(I128 a0) {
    if (--P.Fuel < 0) return default;
    for (int v1 = 0; v1 < 4; v1++) {
      try {
        P.H((((P.K((ulong)(0UL)) == P.K((ulong)(0UL))) ? default(V64) : default(V64)) * (V64)(object)(default(V64))));
        try {
          if (P.Eff2(unchecked((int)(P.K((ulong)(96UL))))) >= P.Eff(unchecked((int)(v1)))) {
            float v2 = 1f / MathF.Min(-0f, MathF.Min(P.K(-2.25f), P.K(100f)));
          }
        } catch (IndexOutOfRangeException) { P.H(4); }
        if ((P.K(0f) < P.K(1.5f))) throw new ArgumentException();
      } catch (Exception v3) when ((P.HR(unchecked((int)((uint)(v1) ^ (uint)(P.K((int)(-1230691709)))))) & (P.Thr(P.Id<int>(P.K((int)(1139997057)))) > 1))) {
        P.H(v3.GetType().Name);
        P.H((true ? ((P.K((ulong)(18446744073709551614UL)) <= P.K((ulong)(7UL))) ? Mk.S4(47) : default(S4)) : ((v1 != P.K(int.MinValue)) ? default(S4) : Mk.S4(82))));
        try {
          P.H(P.AG<V128>(v1, P.Pick<V128>(true, default(V128), default(V128)), ((P.K(-0f) >= P.K(-2.25f)) ? P.K((byte)(100)) : P.K((byte)(1))), Mk.I128(P.K((int)(2147483647)))));
          P.H(1);
          S3 v4 = (((P.K((ulong)(1UL)) == P.K((ulong)(18446744073709551615UL))) && true) ? Ky.V3(P.Arr2<S3>(Mk.S3(90), Mk.S3(85))[1, 0], ((int?)(P.K(int.MinValue))).GetValueOrDefault()) : ((P.K(-2.25) <= P.K(3e9)) ? ((P.K(0.0) <= P.K(1e19)) ? Mk.S3(75) : Mk.S3(71)) : (false ? Mk.S3(67) : Mk.S3(34))));
          if ((P.K((uint)(1u)) >= P.K((uint)(0u)))) throw new ArgumentException();
        } catch (Exception v5) when (P.F((v1 != v1))) {
          P.H(v5.GetType().Name);
          S1 v6 = (false ? ((P.K(3e9f) > P.K(3e9f)) ? Mk.S1(49) : Mk.S1(86)) : Mk.S1(P.K((int)(1))));
        } catch (Exception v7) when (P.HR(checked((uint)((long)(((P.K((ulong)(78UL)) <= P.K((ulong)(1UL))) ? P.K((uint)(3u)) : P.K((uint)(4294967294u)))) - (long)(((P.K((uint)(54u)) != P.K((uint)(7u))) ? P.K((uint)(2u)) : P.K((uint)(2u)))))))) {
          P.H(v7.GetType().Name);
          try {
            S9 v8 = ((((v1 > v1) ? P.K((ulong)(3UL)) : P.K((ulong)(31UL))) >= ((P.K((long)(1L)) > P.K((long)(2L))) ? P.K((ulong)(7UL)) : P.K((ulong)(3UL)))) ? Q.A1(Mk.S0(P.K((int)(2147483646))), M7(), Nat.NS5_0(v1, P.K((short)(-32767)), P.K(-129.0)), unchecked((int)((int)(v1) << (int)(P.K((byte)(3))))), ((P.K((long)(0L)) == P.K((long)(9223372036854775806L))) ? P.K((long)(2L)) : P.K((long)(9223372036854775807L))), Mk.S6(v1), ((P.K((long)(1L)) != P.K((long)(7L))) ? Mk.S1(69) : Mk.S1(34)), new S1 { f2 = P.K((byte)(255)) }, Q.A3(Mk.S9(75), default(Vec2)).GetAwaiter().GetResult(), checked((short)((long)(P.K((short)(32767))) + (long)(P.K((short)(32767)))))).GetAwaiter().GetResult() : new S9 { f0 = unchecked((int)((uint)(v1) >> (int)(P.K((byte)(80))))), f1 = (false ? P.K(3e9f) : P.K(1e-3f)) });
            P.H(P.Thr(checked((int)(P.K(-0.0)))) + 1);
          } catch (InvalidOperationException v9) when ((v9 is DivideByZeroException)) {
            P.H(v9.GetType().Name);
            S6 v10 = (P.K((Mk.S6(4), P.K((uint)(4294967295u))).Item1) with { f0 = unchecked((long)BitOperations.PopCount((ulong)(P.K((long)(0L))))), f2 = unchecked((long)((uint)(P.K((long)(3L))) ^ (uint)(P.K((long)(3L))))) });
          } catch (Exception) {
            S3 v11 = (P.K(P.Nul<S3>(((P.K((long)(3L)) >= P.K(long.MinValue)) ? Mk.S3(3) : Mk.S3(69)))) with { f0 = ((P.K((uint)(1u)) >= P.K((uint)(92u))) ? (true ? P.K(long.MinValue) : P.K(long.MinValue)) : ((P.K(1e-3) > P.K(-129.0)) ? P.K(long.MinValue) : P.K((long)(-9223372036854775807L)))) });
          }
        } catch (NullReferenceException v12) when (P.HR(((P.K((ulong)(18446744073709551615UL)) > P.K((ulong)(7UL))) ? v1 : v1))) {
          P.H(v12.GetType().Name);
          throw;
        } catch (Exception) {
        }
      } catch (Exception v13) when (P.HR(v1)) {
        P.H(v13.GetType().Name);
        char v14 = unchecked((char)((ulong)((true ? P.K((char)(255)) : P.K((char)(65)))) & (ulong)(((P.K((ulong)(1UL)) >= P.K((ulong)(1UL))) ? P.K((char)(65)) : P.K((char)(0))))));
        uint v15 = ((P.K((uint)(2u)) > P.K((uint)(10u))) ? ((P.K((uint)(2223558500u)) == P.K((uint)(0u))) ? P.K((uint)(3u)) : P.K((uint)(7u))) : unchecked((uint)(P.K((ushort)(65535)))));
        throw;
      } catch (OverflowException v16) when ((((v1 >= v1) ? P.K((ulong)(87UL)) : P.K((ulong)(0UL))) > ((P.K((long)(-2398194367975467140L)) == P.K((long)(-36L))) ? P.K((ulong)(1UL)) : P.K((ulong)(0UL))))) {
        P.H(v16.GetType().Name);
        int v17 = unchecked((int)((int)(unchecked((int)(v1))) | (int)(v1)));
      } catch (Exception) {
      }
      if ((P.K((ulong)(42UL)) < P.K((ulong)(1UL)))) break;
    }
    S7 v18 = ((P.K(0.0) < P.K(-0.0)) ? ((P.K(1.5) >= P.K(1e-3)) ? Mk.S7(35) : default(S7)) : ((P.K(3e9f) < P.K(0f)) ? default(S7) : Mk.S7(90)));
    uint v19 = unchecked((uint)((ulong)(unchecked((uint)((long)(((P.K(0.0) > P.K(3e9)) ? P.K((uint)(4294967295u)) : P.K((uint)(4294967294u)))) * (long)(((v18.f1 != P.K((long)(2L))) ? P.K((uint)(7u)) : P.K((uint)(4294967295u))))))) >> (int)((true ? P.Pick<int>(false, P.K((int)(0)), P.K(int.MinValue)) : ((P.K((uint)(7u)) >= P.K((uint)(1u))) ? P.K((int)(2147483646)) : P.K((int)(1)))))));
    Vec2 v20 = P.Pick<Vec2>((false, Mk.S3(66)).Item1, M0(P.Id<S2>(default(S2)), ((P.K((int)(-49)) > P.K((int)(0))) ? v18.f0 : v18.f0)), (M0(Mk.S2(45), v18.f0) + (default(Vec2), P.K(-129.0)).Item1));
    S7 v21 = new S7 { f1 = v18.f1 };
    S7 v22 = new S7 { f1 = v18.f1 };
    P.H(a0);
    P.H(v22);
    P.H(v21);
    return Nat.NS4_0(P.Pick<long>((P.K((ulong)(7UL)) > P.K((ulong)(1UL))), P.K(long.MinValue), v21.f1)); }
 static void Run(string n, Action a) { for (int k = 0; k < ROUNDS; k++) { C = 14695981039346656037UL; Fuel = 3000; Ctr = 0; Vol = 2; Kx = new K0(); Ky = new K1(); string e = ""; try { a(); } catch (Exception x) { e = " " + x.GetType().Name; } Console.WriteLine(n + " " + k + " " + C.ToString("x") + e); } }
 static int ROUNDS = 3; static int Main(string[] args) { if (args.Length > 0) ROUNDS = int.Parse(args[0]); int rep = args.Length > 1 ? int.Parse(args[1]) : 1; for (int z = 0; z < rep; z++) { if (z > 0) Thread.Sleep(400);
  Run("M0", static () => { S2 a0 = Mk.S2(88); double a1 = Mk.Double(30); H(M0(a0, a1));  });
  Run("A1", static () => { S0 a0 = Mk.S0(17); S8 a1 = Mk.S8(25); S5 a2 = Mk.S5(17); int a3 = Mk.Int(64); long a4 = Mk.Long(3); S6 a5 = Mk.S6(9); S1 a6 = Mk.S1(38); S1 a7 = Mk.S1(44); S6 a8 = Mk.S6(24); short a9 = Mk.Short(53); H(Q.A1(a0, a1, a2, a3, a4, a5, a6, a7, a8, a9).GetAwaiter().GetResult());  });
  Run("M2", static () => { char a0 = Mk.Char(82); float a1 = Mk.Float(65); uint a2 = Mk.Uint(76); short a3 = Mk.Short(72); S4 a4 = Mk.S4(96); S3 a5 = Mk.S3(48); double a6 = Mk.Double(64); S9 a7 = Mk.S9(30); H(M2(a0, out a1, a2, ref a3, a4, a5, a6, a7)); H(a1); H(a3); });
  Run("A3", static () => { S9 a0 = Mk.S9(82); Vec2 a1 = Mk.Vec2(20); H(Q.A3(a0, a1).GetAwaiter().GetResult());  });
  Run("M4", static () => { S0 a0 = Mk.S0(16); S3 a1 = Mk.S3(32); S3 a2 = Mk.S3(38); Vec3 a3 = Mk.Vec3(74); bool a4 = Mk.Bool(45); S4 a5 = Mk.S4(14); V64 a6 = Mk.V64(60); sbyte a7 = Mk.Sbyte(62); S3 a8 = Mk.S3(0); float a9 = Mk.Float(74); S5 a10 = Mk.S5(15); V64 a11 = Mk.V64(25); V256 a12 = Mk.V256(78); H(M4(a0, ref a1, a2, a3, a4, a5, a6, a7, out a8, in a9, a10, in a11, a12)); H(a1); H(a8); });
  Run("A5", static () => { S8 a0 = Mk.S8(12); S8 a1 = Mk.S8(63); S3 a2 = Mk.S3(27); H(Q.A5(a0, a1, a2).GetAwaiter().GetResult());  });
  Run("M6", static () => { S7 a0 = Mk.S7(89); S7 a1 = Mk.S7(60); S7 a2 = Mk.S7(32); int a3 = Mk.Int(16); ulong a4 = Mk.Ulong(8); VecI a5 = Mk.VecI(90); H(M6(a0, a1, a2, in a3, a4, a5));  });
  Run("M7", static () => {  H(M7());  });
  Run("M8", static () => { V128 a0 = Mk.V128(46); double a1 = Mk.Double(22); S8 a2 = Mk.S8(85); V128 a3 = Mk.V128(87); S5 a4 = Mk.S5(79); double a5 = Mk.Double(96); H(M8(a0, a1, a2, a3, a4, a5));  });
  Run("M9", static () => { I128 a0 = Mk.I128(89); H(M9(a0));  });
  Run("A10", static () => { S2 a0 = Mk.S2(29); S3 a1 = Mk.S3(35); V256 a2 = Mk.V256(32); Vec2 a3 = Mk.Vec2(75); int a4 = Mk.Int(49); V64 a5 = Mk.V64(6); S2 a6 = Mk.S2(92); double a7 = Mk.Double(90); Vec3 a8 = Mk.Vec3(96); S2 a9 = Mk.S2(88); H(Q.A10(a0, a1, a2, a3, a4, a5, a6, a7, a8, a9).GetAwaiter().GetResult());  });
  Run("A11", static () => { S4 a0 = Mk.S4(26); S0 a1 = Mk.S0(0); S8 a2 = Mk.S8(1); uint a3 = Mk.Uint(82); S6 a4 = Mk.S6(10); VecD a5 = Mk.VecD(37); VecD a6 = Mk.VecD(44); Vec3 a7 = Mk.Vec3(24); S5 a8 = Mk.S5(64); VecI a9 = Mk.VecI(55); H(Q.A11(a0, a1, a2, a3, a4, a5, a6, a7, a8, a9).GetAwaiter().GetResult());  });
 } return 100; } }
static class Q {
 [MethodImpl(MethodImplOptions.AggressiveInlining)] public static async Task<S9> A1(S0 a0, S8 a1, S5 a2, int a3, long a4, S6 a5, S1 a6, S1 a7, S6 a8, short a9) {
    if (--P.Fuel < 0) return default;
    try {
      P.H(await Task.FromResult(unchecked((long)((uint)(a5.f1) >> (int)(a2.n.n.f2)))));
      P.H(P.AS(P.Nul<byte>(a6.f2), (default(V128), P.K((ushort)(1))).Item1, new SA { a = unchecked((int)((uint)(a0.f2) % (uint)(P.K((int)(2147483646))))), v = (true ? default(V128) : default(V128)), b = unchecked((long)((long)(a8.f0) ^ (long)(P.K((long)(9223372036854775807L))))) }, P.AG<V128>(unchecked((int)((uint)(a0.f2) % (uint)(P.K((int)(2147483646))))), (true ? default(V128) : default(V128)), P.Nul<byte>(a6.f2), ((P.K((uint)(1u)) >= P.K((uint)(4294967295u))) ? default(I128) : default(I128)))));
      try {
        P.H(await Task.FromResult(((P.K((uint)(0u)) < P.K((uint)(3u))) ? P.K((long)(1L)) : a4)));
      } finally {
        P.H(Mk.VecI(a0.f0));
      }
    } catch (ArgumentException v1) when ((P.FG((object)(((P.K((uint)(4294967295u)) <= P.K((uint)(2u))) ? default(S9) : Mk.S9(44))), (a5.f1 <= a8.f1)) && P.FG((object)(a1.f2), (a0.f1 == a0.f1)))) {
      P.H(v1.GetType().Name);
      await Task.CompletedTask;
      I128 v2 = ((P.K((ulong)(0UL)) > P.K((ulong)(3UL))) ? ((P.K((ulong)(1UL)) >= P.K((ulong)(1UL))) ? default(I128) : default(I128)) : (false ? default(I128) : default(I128)));
    } catch (Exception) {
    }
    P.H(Mk.S5(3).Inst(unchecked((int)((long)(a3) * (long)(a1.f0)))));
    try {
      try {
        S8 v3 = Mk.S8(unchecked((int)((ulong)(P.K((int)(2147483647))) - (ulong)(P.K((int)(2147483646))))));
        await Task.Yield();
        S1 v4 = P.Kx.V1(a7, P.K((int)(-2147483647)));
        try {
          S5 v5 = new S5 { f2 = P.K((short)(-32767)), f1 = a2.f1, n = a2.n, f3 = a2.f0, f0 = a2.f2, f4 = a9 };
          S2 v6 = ((a6.f1 != a2.n.n.f1) ? Mk.S2(47) : Mk.S2(28));
        } finally {
          S8 v7 = (P.K(a1) with { f1 = MathF.Min(a1.f1, a0.f1), f2 = checked((sbyte)((int)(a2.n.f0) ^ (int)(a2.n.f0))), f0 = ((P.K((long)(-94L)) >= a5.f2) ? P.K((int)(7)) : a0.f0), f3 = unchecked((sbyte)((int)(a1.f2) - (int)(a1.f2))) });
        }
        throw new InvalidOperationException();
      } catch (Exception v8) when ((P.HR(P.Pick<float>((P.K((uint)(7u)) < P.K((uint)(7u))), (-a0.f1), a0.f1)) | ((a0.f0 = a3) > a0.f0))) {
        P.H(v8.GetType().Name);
        S7 v9 = ((a6.f1 == a6.f1) ? ((a5.f1 < a5.f2) ? Mk.S7(75) : Mk.S7(49)) : ((P.K((ulong)(3UL)) > P.K((ulong)(18446744073709551615UL))) ? Mk.S7(84) : Mk.S7(88)));
        S7 v10 = Mk.S7((int)(object)(a0.f0));
      } catch (InvalidOperationException v11) when (P.FN(a0.f0, v11.GetType().Name.Length)) {
        P.H(v11.GetType().Name);
      } catch (InvalidOperationException v12) when ((P.Set(ref a8, ((P.K((ulong)(1UL)) != P.K((ulong)(18370633877223169428UL))) ? a5 : a5)) & (a3 != a0.f0))) {
        P.H(v12.GetType().Name);
      }
      S2 v13 = P.Pick<S2>((a3 == P.K((int)(2147483646))), Mk.S2(1), Mk.S2(52));
      S8 v14 = a1;
      if ((a1.f0 >= a0.f2)) throw new OverflowException();
    } catch (DivideByZeroException v15) when ((v15 is NullReferenceException)) {
      P.H(v15.GetType().Name);
      await Task.Yield();
      S5 v16 = a2;
    } catch (Exception) {
    }
    await Task.CompletedTask;
    P.H(await Task.FromResult(((P.K((ulong)(1UL)) >= P.K((ulong)(2UL))) ? a8.f0 : P.K((long)(6745508740173615375L)))));
    V256 v17 = ((a0.f0 != a3) ? default(V256) : default(V256));
    P.H(a2);
    P.H(a1);
    P.H(a5);
    return P.Arr2<S9>(new S9 { f2 = a0.f1 }, ((a1.f1 > a1.f1) ? default(S9) : Mk.S9(67)))[1, 1]; }
 [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<S6> A3(S9 a0, Vec2 a1) {
    if (--P.Fuel < 0) return default;
    for (int v1 = 0; v1 < 4; v1++) {
      if ((((a0.f1 != P.K(0f)) ? P.K((uint)(0u)) : P.K((uint)(4294967295u))) < ((P.K((uint)(2156402457u)) < P.K((uint)(0u))) ? P.K((uint)(7u)) : P.K((uint)(7u))))) {
        P.H(P.Id<S9>(Mk.S9(P.K((int)(-2147483647)))));
      }
      sbyte v2 = unchecked((sbyte)((long)(P.K((sbyte)(7))) & (long)(P.K((sbyte)(126)))));
      switch (((P.Id<int>(v1)) / (((v1) & 31) + P.K(1))) & 3) {
        case 20: case 41: {
        break; }
      }
      v2 = (true ? P.K((sbyte)(-39)) : P.K((sbyte)(127)));
    }
    if ((unchecked((ulong)((int)(P.K((ulong)(18446744073709551614UL))) + (int)(P.K((ulong)(0UL))))) > (true ? P.K((ulong)(18446744073709551614UL)) : P.K((ulong)(7UL))))) {
      await Task.Yield();
      int v3 = unchecked((int)((uint)(a0.f0) << (int)((true ? ((P.K((long)(2760430640605219561L)) != P.K((long)(32861758327015429L))) ? P.K((byte)(254)) : P.K((byte)(3))) : checked((byte)(P.K((char)(65))))))));
    }
    P.H(a1);
    P.H(a0);
    return Nat.NS6_0((P.K(a0) with { f1 = a0.f2 }), ((P.K((ulong)(7UL)) > P.K((ulong)(0UL))) ? default(S1) : default(S1)), (P.K(default(S6)) with { f0 = P.K(long.MinValue) }), ((a0.f0 == a0.f0) ? Mk.S6(91) : default(S6))); }
 [MethodImpl(MethodImplOptions.NoInlining)] public static async Task<V256> A5(S8 a0, S8 a1, S3 a2) {
    if (--P.Fuel < 0) return default;
    V128 v1 = ((Func<long, V128, int, V128>)P.AR)(((long?)(P.K((long)(9223372036854775807L)))).GetValueOrDefault(), P.Pick<V128>((a0.f1 == a1.f1), default(V128), default(V128)), ((Func<int, V128, byte, I128, int>)P.KA0.AV)(a1.f0, (default(V128) + default(V128)), ((P.K(-2.25) != P.K(3e9)) ? P.K((byte)(7)) : P.K((byte)(7))), ((P.K((uint)(3u)) > P.K((uint)(0u))) ? default(I128) : default(I128))));
    try {
      a1 = a1;
      S0 v2 = ((unchecked((uint)((long)(P.K((uint)(4294967295u))) + (long)(P.K((uint)(1u))))) <= unchecked((uint)((int)(P.K((uint)(0u))) - (int)(P.K((uint)(0u)))))) ? Mk.S0(a1.f0) : P.Arr2<S0>(P.Id<S0>(default(S0)), ((P.K((uint)(4294967294u)) == P.K((uint)(4294967295u))) ? default(S0) : Mk.S0(73)))[1, 0]);
      try {
        P.H(await Q.A1(Nat.NS0_0(a1.f1, a2.f1, P.K(long.MinValue), P.K((byte)(146))), a1, (false ? Mk.S5(67) : Mk.S5(58)), a1.f0, a2.f1, Nat.NS6_0(Mk.S9(77), default(S1), default(S6), Mk.S6(77)), ((a0.f0 > a1.f0) ? Mk.S1(33) : Mk.S1(64)), ((a2.f1 > P.K((long)(4878812330752907655L))) ? default(S1) : default(S1)), new S6 { f2 = a2.f1 }, ((P.K((ulong)(98UL)) > P.K((ulong)(15375163002829927325UL))) ? P.K((short)(0)) : P.K((short)(7)))));
        S0 v3 = new S0 { f1 = P.Pick<float>((P.K(16777217f) < a1.f1), P.Pick<float>((P.K(255.5) > P.K(-0.0)), a0.f1, P.K(1e-3f)), ((P.K((ulong)(0UL)) < P.K((ulong)(1UL))) ? a0.f1 : P.K(-2.25f))) };
      } finally {
        V128 v4 = ((Func<long, V128, int, V128>)P.AR)((long)(object)(a2.f0), v1, ((Func<int, V128, byte, I128, int>)P.AL1)(a1.f0, Mk.V128(a1.f0), ((byte?)(P.K((byte)(0)))).GetValueOrDefault(), P.Id<I128>(default(I128))));
      }
      throw new NullReferenceException();
    } catch (ArgumentException v5) when (P.F((P.K(0.0) == P.K(1.5)))) {
      P.H(v5.GetType().Name);
    }
    float v6 = a1.f1;
    long v7 = a2.f0;
    S5 v8 = ((P.K(1e-3f) <= P.K(1.5f)) ? P.Pick<S5>((a2.f1 >= v7), Mk.S5(71), Mk.S5(48)) : (P.K(Mk.S5(18)) with { f3 = P.K((short)(32766)) }));
    Dec v9 = ((Dec)(object)(default(Dec)) + ((a0.f0 <= P.K(int.MinValue)) ? default(Dec) : default(Dec)));
    P.H(v6);
    P.H(a0);
    P.H(a1);
    return ((P.K((ulong)(0UL)) > P.K((ulong)(18446744073709551614UL))) ? ((V256?)(default(V256))).GetValueOrDefault() : ((a0.f0 > a1.f0) ? default(V256) : default(V256))); }
 public static async Task<S2> A10(S2 a0, S3 a1, V256 a2, Vec2 a3, int a4, V64 a5, S2 a6, double a7, Vec3 a8, S2 a9) {
    if (--P.Fuel < 0) return default;
    if ((P.Nul<float>(a0.n.f1) >= a0.f0)) {
      try {
        P.H(P.Pick<S9>(true, (P.K(Mk.S9(86)) with { f0 = a6.f1 }), await Q.A1(a9.n, new S8 { f1 = a0.f0, f2 = P.K((sbyte)(3)), f0 = a0.n.f0 }, ((P.K((uint)(4294967294u)) > P.K((uint)(4294967294u))) ? Mk.S5(52) : Mk.S5(82)), unchecked((int)((int)(a4) % ((int)(P.K((int)(3))) | 1))), a1.f0, Mk.S6(P.K((int)(-9))), P.Id<S1>(Mk.S1(88)), (true ? default(S1) : Mk.S1(26)), Mk.S6(a6.n.f2), ((a0.f0 > a0.n.f1) ? P.K((short)(0)) : P.K((short)(1))))));
        try {
          try {
            P.H(1);
            P.H(P.AS(((P.K((uint)(75u)) == P.K((uint)(3u))) ? P.K((byte)(1)) : P.K((byte)(7))), (true ? default(V128) : default(V128)), new SA { a = ((P.K((ulong)(1UL)) <= P.K((ulong)(0UL))) ? a4 : a9.n.f0), v = Mk.V128(P.K((int)(2))), b = (false ? P.K((long)(-9223372036854775807L)) : a1.f0) }, P.AG<V128>(((P.K((ulong)(1UL)) <= P.K((ulong)(0UL))) ? a4 : a9.n.f0), Mk.V128(P.K((int)(2))), ((P.K((uint)(75u)) == P.K((uint)(3u))) ? P.K((byte)(1)) : P.K((byte)(7))), ((a6.f0 > P.K(1e-3f)) ? default(I128) : default(I128)))));
            P.H(P.AD1(unchecked((int)(P.K((sbyte)(2)))), Mk.V128(a9.n.f2), ((P.K((uint)(1u)) < P.K((uint)(3u))) ? P.K((byte)(142)) : P.K((byte)(3))), (false ? default(I128) : default(I128))));
            try {
              P.H(P.AG<V128>(a0.n.f0, ((P.K((ulong)(7UL)) != P.K((ulong)(7UL))) ? default(V128) : default(V128)), (true ? P.K((byte)(0)) : P.K((byte)(2))), (default(I128) + default(I128))));
              P.H(((Func<int, V128, byte, I128, int>)P.KA0.AV)((false ? a4 : P.K(int.MinValue)), ((P.K((uint)(7u)) <= P.K((uint)(3u))) ? default(V128) : default(V128)), unchecked((byte)BitOperations.RotateLeft((uint)(P.K((byte)(254))), 5)), Mk.I128(P.K((int)(-2147483647)))));
            } finally {
              await Task.Yield();
            }
            if ((P.K(-0f) != P.K(-0f))) throw new DivideByZeroException();
          } catch (Exception v1) when ((P.HR(Q.A1(((IK)P.Kx).V0(a6.n, P.K((int)(2147483646))), P.M8(default(V128), a7, Mk.S8(47), default(V128), default(S5), a7), Nat.NS5_0(P.K((int)(-1850510213)), P.K((short)(-32768)), a7), ((int?)(a6.n.f0)).GetValueOrDefault(), Unsafe.BitCast<double, long>(P.K(0.0)), (true ? default(S6) : Mk.S6(27)), new S1 { f2 = P.K((byte)(63)) }, P.Id<S1>(Mk.S1(5)), (S6)(object)(Mk.S6(29)), ((P.K((uint)(2u)) < P.K((uint)(0u))) ? P.K((short)(32767)) : P.K((short)(7)))).GetAwaiter().GetResult()) && P.HR(a0.n.f2))) {
            P.H(v1.GetType().Name);
            P.H(P.AS(((a1.f0 != a1.f0) ? P.K((byte)(3)) : P.K((byte)(0))), ((a7 <= a7) ? default(V128) : default(V128)), new SA { a = (a6.n.f0, default(S3)).Item1, v = ((a0.n.f0 < P.K((int)(3))) ? default(V128) : default(V128)), b = ((a0.n.f0 > P.K((int)(7))) ? a1.f1 : a1.f0) }, P.KA0.AV((a6.n.f0, default(S3)).Item1, ((a0.n.f0 < P.K((int)(3))) ? default(V128) : default(V128)), ((a1.f0 != a1.f0) ? P.K((byte)(3)) : P.K((byte)(0))), (default(I128) + default(I128)))));
            P.H(P.Pick<V256>((P.K(1e19) != a7), Q.A5(Mk.S8(7), default(S8), a1).GetAwaiter().GetResult(), await Q.A5(P.Nul<S8>(Mk.S8(41)), P.Id<S8>(Mk.S8(38)), a1)));
          } catch (DivideByZeroException v2) when (((object)(P.K((int)(7))) is S4)) {
            P.H(v2.GetType().Name);
          } catch (Exception v3) when (P.FG((object)(P.Nul<S3>(a1)), (P.K((int)(7)) == a6.n.f2))) {
            P.H(v3.GetType().Name);
          } finally {
            P.H(P.AS(P.Id<byte>(P.K((byte)(1))), ((P.K((ulong)(30UL)) < P.K((ulong)(0UL))) ? default(V128) : default(V128)), new SA { a = a9.n.f2, v = ((P.K(1.5f) >= a9.n.f1) ? default(V128) : default(V128)), b = ((a0.n.f1 > a6.f0) ? a1.f0 : P.K((long)(-8778052004145889340L))) }, ((Func<int, V128, byte, I128, int>)P.KA0.AV)(a9.n.f2, ((P.K(1.5f) >= a9.n.f1) ? default(V128) : default(V128)), P.Id<byte>(P.K((byte)(1))), Mk.I128(P.K((int)(1))))));
          }
          a2 = await Q.A5(P.M8(default(V128), P.K(255.5), Mk.S8(65), default(V128), Mk.S5(31), P.K(-129.0)), new S8 { f0 = a9.n.f2, f3 = P.K((sbyte)(0)) }, a1);
          P.H(checked(unchecked((int)(P.K((byte)(255)))) * a6.f1));
        } catch (Exception v4) when (P.HR(P.M0(((a9.f0 <= a9.f0) ? a0 : a6), (false ? a7 : P.K(-129.0))))) {
          P.H(v4.GetType().Name);
          short v5 = ((P.K((ulong)(3UL)) < P.K((ulong)(18446744073709551614UL))) ? P.K((short)(32766)) : P.K((short)(26167)));
        } catch (InvalidOperationException v6) when (P.FN((true ? a9.f1 : P.K((int)(2147483647))), v6.GetType().Name.Length)) {
          P.H(v6.GetType().Name);
          I128 v7 = ((((P.K(16777217f) > P.K(16777217f)) ? default(I128) : default(I128)) + Mk.I128(a6.n.f2)) * ((P.K((ulong)(85UL)) <= P.K((ulong)(18446744073709551615UL))) ? Mk.I128(a0.n.f0) : ((a6.f0 == P.K(-0f)) ? default(I128) : default(I128))));
        } catch (ArgumentException v8) when (P.FG((object)(((a1.f1 != P.K((long)(2L))) ? default(V128) : default(V128))), false)) {
          P.H(v8.GetType().Name);
          S3 v9 = new S3 { f1 = ((P.K((ulong)(18446744073709551614UL)) < P.K((ulong)(0UL))) ? ((P.K(int.MinValue) <= a0.f1) ? a1.f1 : a1.f0) : a1.f0) };
        } catch (Exception) {
          await Task.Yield();
        }
      } catch (DivideByZeroException) when ((a9.f1 < a9.n.f2)) {
        P.H(P.Pick<S9>((a0.f0 >= P.K(1e-3f)), Q.A1(a9.n, Mk.S8(1), Mk.S5(70), a9.n.f0, a1.f0, Mk.S6(25), Mk.S1(90), Mk.S1(36), Mk.S6(75), P.K((short)(32767))).GetAwaiter().GetResult(), await Q.A1((P.K(a9.n) with { f0 = a0.f1 }), Mk.S8(a0.f1).WithFirst(a0.f1), (true ? Mk.S5(96) : Mk.S5(86)), unchecked((int)((long)(P.K((int)(3))) * (long)(a0.n.f2))), (true ? a1.f1 : a1.f1), (default(S6), P.K((char)(65535))).Item1, (P.K(Mk.S1(78)) with { f1 = a7 }), (false ? Mk.S1(28) : default(S1)), P.Nul<S6>(Mk.S6(75)), unchecked((short)((ulong)(P.K((short)(2))) >>> (int)(P.K((byte)(254))))))));
      }
      S3 v10 = P.Nul<S3>(a1);
      S9 v11 = await Q.A1(a0.n, P.M8(default(V128), a7, Mk.S8(51), default(V128), default(S5), P.K(1e19)), new S5 { n = Mk.S4(86), f1 = P.K((short)(-32768)), f4 = P.K((short)(0)), f3 = P.K((short)(32766)), f2 = P.K((short)(7)) }, unchecked((int)((long)(a0.f1) << (int)(P.K((byte)(1))))), checked((long)((int)(v10.f1) & (int)(a1.f1))), Q.A3(Mk.S9(8), a3).GetAwaiter().GetResult(), ((P.K((uint)(3u)) != P.K((uint)(59u))) ? default(S1) : Mk.S1(22)), new S1 { f1 = a7 }, new S6 { f2 = P.K((long)(3L)), f0 = P.K((long)(9223372036854775807L)) }, ((a0.n.f1 > a6.f0) ? P.K((short)(1)) : P.K((short)(70))));
    } else {
      int v12 = a6.n.f0;
      uint v13 = unchecked((uint)(a0.f1));
      S9 v14 = await Q.A1(new S0 { f1 = a0.n.f1, f2 = a9.n.f2 }, (S8)(object)(default(S8)), P.Pick<S5>((P.K((ulong)(18446744073709551615UL)) == P.K((ulong)(68UL))), default(S5), Mk.S5(88)), unchecked((int)(P.K((byte)(7)))), ((long?)(a1.f1)).GetValueOrDefault(), Q.A3(default(S9), default(Vec2)).GetAwaiter().GetResult(), ((v13 < P.K((uint)(0u))) ? default(S1) : Mk.S1(56)), ((P.K(1.5f) <= a0.n.f1) ? Mk.S1(9) : Mk.S1(2)), (P.K(default(S6)) with { f1 = a1.f1, f0 = a1.f1, f2 = P.K(long.MinValue) }), unchecked((short)BitOperations.PopCount((ulong)(P.K((short)(7))))));
    }
    int v15 = a0.n.f2;
    S7 v16 = (true ? default(S7) : default(S7));
    S3 v17 = ((((P.K((ulong)(18446744073709551614UL)) < P.K((ulong)(18446744073709551614UL))) ? P.K((uint)(345789922u)) : P.K((uint)(4294967295u))) <= ((a0.f0 <= a9.n.f1) ? P.K((uint)(4294967295u)) : P.K((uint)(4294967295u)))) ? a1 : a1);
    double v18 = (true ? (-v16.f0) : a7);
    double v19 = ((a9.n.f1 > a0.n.f1) ? v16.f0 : v18);
    P.H(v15);
    P.H(a7);
    P.H(v17);
    return Nat.NS2_0(((a1.f1 != a1.f1) ? a0.n.f2 : a6.n.f0), unchecked((byte)((int)(P.K((byte)(255))) + (int)(P.K((byte)(7))))), Math.Abs(v19)); }
 public static async Task<S6> A11(S4 a0, S0 a1, S8 a2, uint a3, S6 a4, VecD a5, VecD a6, Vec3 a7, S5 a8, VecI a9) {
    if (--P.Fuel < 0) return default;
    try {
      switch (P.Thr(a1.f0)) {
        case 0: {
          for (int v1 = 0; v1 < 0; v1++) { P.H(v1); }
          long v2 = Math.Abs((long)a2.f0) + (long)((a1.f1 >= P.K(3e9f)) ? a1.f2 : a1.f0);
        break; }
        case 1: case 42: {
          double v3 = Math.Max(a0.n.f1, 2.0);
        break; }
        case 3: {
          float v5 = 1f / MathF.Min(-0f, a1.f1);
        break; }
        case 4: {
          for (int v6 = 0; v6 < 0; v6++) { P.H(v6); }
          float v7 = 1f / MathF.Min(-0f, a1.f1);
        break; }
        case 25: {
          long v8 = Math.Abs((long)a1.f2) + (long)a1.f2;
        break; }
        default: {
          int v11 = a2.f0 * 3;
          P.H(((P.K((ulong)(2UL)) != P.K((ulong)(1UL))) ? a1.f0 : a1.f2));
        break; }
      }
    } catch (Exception) { P.H(4); }
    try {
      a4 = await Q.A3(Q.A1(default(S0), a2, a8, a2.f0, a4.f0, a4, a0.n, a8.n.n, Mk.S6(43), P.K((short)(32766))).GetAwaiter().GetResult(), P.M0(default(S2), a0.n.f1));
      try {
        S5 v12 = Mk.S5(P.K((int)(0))).WithFirst(a8.f2);
        if ((a8.n.n.f0 > a0.n.f0)) throw new OverflowException();
      } catch (Exception) when (P.F((P.K((ulong)(7UL)) <= P.K((ulong)(18446744073709551615UL))))) {
        try {
          P.H(1);
          P.H(P.Pick<V256>((a3 <= P.K((uint)(4294967294u))), Q.A5(a2, a2, Mk.S3(55)).GetAwaiter().GetResult(), await Q.A5(((a1.f1 > a2.f1) ? default(S8) : a2), a2, (P.K(Mk.S3(23)) with { f0 = a4.f0 }))));
          try {
            P.H(P.AS(unchecked((byte)BitOperations.PopCount((ulong)(P.K((byte)(1))))), (V128)(object)(default(V128)), new SA { a = a1.f0, v = ((P.K((uint)(4294967295u)) < P.K((uint)(3912798593u))) ? default(V128) : default(V128)), b = (true ? a4.f1 : P.K((long)(9223372036854775806L))) }, ((IA)P.KA0).AV(a1.f0, ((P.K((uint)(4294967295u)) < P.K((uint)(3912798593u))) ? default(V128) : default(V128)), unchecked((byte)BitOperations.PopCount((ulong)(P.K((byte)(1))))), P.Pick<I128>((a2.f1 > P.K(-2.25f)), default(I128), default(I128)))));
            if ((a1.f1 < a1.f1)) throw new OverflowException();
          } catch (DivideByZeroException v13) when (P.HR(a1.f0)) {
            P.H(v13.GetType().Name);
            throw;
          } catch (InvalidOperationException v14) when ((v14 is ArgumentException)) {
            P.H(v14.GetType().Name);
            P.H(P.AL1(a2.f0, P.Id<V128>(default(V128)), P.Arr2<byte>(a0.n.f2, a8.n.n.f2)[1, 1], ((P.K((ulong)(18446744073709551614UL)) != P.K((ulong)(7UL))) ? default(I128) : default(I128))));
          } catch (Exception) {
            a4 = a4;
          }
          { S1 v15 = a0.n; a0.n = a8.n.n; a8.n.n = v15; }
        } catch (OverflowException) when (P.F((a4.f2 != a4.f2))) {
          P.H(await Q.A5(((P.K((ulong)(0UL)) != P.K((ulong)(0UL))) ? a2 : a2), Nat.NS8_0(a2), ((P.K((ulong)(0UL)) < P.K((ulong)(1UL))) ? Mk.S3(2) : default(S3))));
          S4 v16 = a0;
        }
        for (int v17 = 0; v17 < 1; v17++) {
          P.H(P.Pick<S9>((a2.f0 > P.K((int)(0))), Mk.S9(a2.f0), await Q.A1(((P.K((uint)(4294967294u)) != a3) ? Mk.S0(3) : a1), (P.K(a2) with { f0 = a1.f0, f1 = a1.f1, f3 = a2.f2 }), new S5 { f2 = a8.f3, n = a0, f1 = a8.f2, f4 = a8.f1, f0 = a8.f1, f3 = a8.f3 }, unchecked((int)((int)(P.K((int)(2147483646))) >> (int)(P.K((byte)(1))))), P.Id<long>(a8.n.n.f0), new S6 { f0 = P.K((long)(3L)), f1 = a4.f0 }, ((a1.f0 > P.K(int.MinValue)) ? a8.n.n : a8.n.n), P.Pick<S1>(false, a8.n.n, a8.n.n), a4, P.Arr2<short>(a8.f0, P.K((short)(32767)))[1, 1])));
          if (true) break;
        }
      }
      a2.f1 = (-((P.K(-2.25f) != a1.f1) ? P.K(1.5f) : a2.f1));
    } catch (OverflowException v18) when (P.HR(a4.f1)) {
      P.H(v18.GetType().Name);
      P.H(P.KA0.AN(((int?)(a1.f2)).GetValueOrDefault(), ((V128?)(default(V128))).GetValueOrDefault(), unchecked((byte)((uint)(P.K((byte)(1))) / (uint)(a0.n.f2))), (default(I128) - default(I128))));
      throw;
    } catch (Exception v19) when ((P.Set(ref a4, Q.A3(Mk.S9(45), default(Vec2)).GetAwaiter().GetResult()) & (P.K((ulong)(1UL)) > P.K((ulong)(83UL))))) {
      P.H(v19.GetType().Name);
      if ((a3 > checked((uint)(P.K((long)(7L)))))) {
        try {
          S1 v20 = new S1 { f2 = a8.n.n.f2, f1 = ((a3 < a3) ? a0.n.f1 : a0.n.f1) };
          if ((P.K(3e9f) == P.K(16777217f))) throw new ArgumentException();
        } catch (Exception v21) when (P.FG((object)(P.Id<S8>(a2)), (a4.f0 == P.K((long)(-9223372036854775807L))))) {
          P.H(v21.GetType().Name);
        } catch (Exception v22) when ((v22 is NullReferenceException)) {
          P.H(v22.GetType().Name);
          try {
            int v23 = 0; do {
              bool v24 = default(bool);
            } while (++v23 < 3 && P.Ar5[(unchecked((int)((int)(a2.f0) | (int)(a2.f0)))) & 3] == 1);
          } catch (Exception v25) when (P.HR(((P.K(-0f) == a2.f1) ? a1.f0 : a1.f0))) {
            P.H(v25.GetType().Name);
            S6 v26 = Mk.S6(a1.f0);
          } catch (Exception) {
          }
          S0 v27 = (P.K(new S0 { f1 = P.K(100f), f2 = a1.f0 }) with { f1 = ((a2.f1 != a2.f1) ? a2.f1 : a2.f1), f2 = ((P.K((int)(3)) <= a1.f2) ? a1.f0 : a1.f2) });
        } catch (ArgumentException v28) when (P.FT((a8.n.n.f1 > a0.n.f1))) {
          P.H(v28.GetType().Name);
        }
        VecI v29 = ((a0.n.f1 > a8.n.n.f1) ? MemoryMarshal.CreateSpan(ref a9, 1)[0] : ((P.K(-0f) <= a2.f1) ? a9 : a9));
        P.H(P.Pick<S6>((a2.f1 <= a2.f1), a4, await Q.A3(Q.A1(a1, a2, a8, a1.f0, a4.f2, Mk.S6(22), a8.n.n, a0.n, a4, P.K((short)(-32767))).GetAwaiter().GetResult(), (false ? default(Vec2) : default(Vec2)))));
      }
      int v30 = (true ? P.Id<int>(a2.f0) : unchecked((int)((int)(a1.f2) / ((int)(a1.f0) | 1))));
    } catch (Exception) {
      S6 v31 = P.Pick<S6>((P.K((uint)(4294967294u)) > P.K((uint)(0u))), P.Id<S6>(Mk.S6(56)), Q.A3(Mk.S9(47), default(Vec2)).GetAwaiter().GetResult());
    }
    S6 v32 = Q.A3(Q.A1(Nat.NS0_0(P.K(16777217f), a4.f0, a4.f2, P.K((byte)(1))), ((P.K((int)(120105888)) <= a1.f0) ? a2 : a2), a8, unchecked((int)((long)(a1.f0) - (long)(P.K(int.MinValue)))), a4.f1, Q.A3(default(S9), default(Vec2)).GetAwaiter().GetResult(), new S1 { f0 = P.K((long)(4831886513439167962L)), f2 = a0.n.f2 }, (P.K(a0.n) with { f1 = a8.n.n.f1 }), ((S6?)(a4)).GetValueOrDefault(), unchecked((short)((ulong)(a8.f4) << (int)(P.K((int)(0)))))).GetAwaiter().GetResult(), (P.M0(Mk.S2(98), P.K(-2.25)) - (Vec2)(object)(default(Vec2)))).GetAwaiter().GetResult();
    S7 v33 = Mk.S7(unchecked((int)(a8.n.n.f1)));
    bool v34 = P.Nul<bool>((!false));
    P.H(a5);
    P.H(a9);
    P.H(a7);
    return a4; }
}
