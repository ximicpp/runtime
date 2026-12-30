using System; using System.Numerics; using System.Runtime.CompilerServices;
struct S2 { public int a; public long b; } struct S3 { public int a, b, c; } struct Nest { public short x; public S2 s; public string r; } struct S9 { public long x, z; }
class C { public int i; public S2 s; public S3 t; public int? q; public (int, string) u; public decimal m; public Guid g; public byte b; public double d; public object o; public Vector3 v; public Nest n; public virtual int V() => 3; public int NonV() => i + 1; } sealed class D : C { public override int V() => 5; }
struct Big { public int first; public int i; public S2 s; public S3 t; public int? q; public (int, string) u; public decimal m; public Guid g; public byte b; public double d; public object o; public Vector3 v; public Nest n; } struct BigP { public int first; public int i; public S2 s; public S3 t; public int? q; public decimal m; public Guid g; public byte b; public double d; public Vector3 v; }
static unsafe class P { static int s_n; static C full = new C { i = 1, q = 5, o = "x", u = (3, "abc") };
    static int L(object o) { lock (o) return 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M0(C c) { int s = c.i; return (c.GetType() == typeof(C) ? s : s * 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M1(C c) { int s = c.i; return c.V() + s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M2(C c) { int s = c.i; return (c is D ? s : 1 + s); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M3(C c) { int s = c.i; return L(c) + s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M4(C c) { int s = c.i; return c.NonV() + s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M5(C c) { int s = c.i; S2 s2 = c.s; return s + s2.a + s2.b; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M6(C c) { int s = c.i; S3 s2 = c.t; return s + s2.a + s2.b * s2.c; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M7(C c) { int s = c.i; int? s2 = c.q; return s + (s2 ?? 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M8(C c) { int s = c.i; (int, string) s2 = c.u; return s + (s2.Item1 + (s2.Item2 == null ? 1 : 2)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M9(C c) { int s = c.i; decimal s2 = c.m; return s + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M10(C c) { int s = c.i; Guid s2 = c.g; return s + s2.GetHashCode(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M11(C c) { int s = c.i; byte s2 = c.b; return s + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M12(C c) { int s = c.i; double s2 = c.d; return s + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M13(C c) { int s = c.i; object s2 = c.o; return s + (s2 == null ? 3 : 4); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M14(C c) { int s = c.i; Vector3 s2 = c.v; return s + (long)(s2.X + s2.Y * s2.Z); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M15(C c) { int s = c.i; Nest s2 = c.n; return s + (s2.x + s2.s.b + (s2.r == null ? 1 : 5)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M16(C c, bool z) { int s = default; if (z) s = c.i; else s_n++; return s + c.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M17(C c, int n) { long r = 0; for (int i = 0; i < n; i++) { int s = c.i; r += s + i; } return r + c.GetType().Name.Length; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M18(C c, S9[] a) { int s = c.i; a[1].z = 5; return s + a[1].z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M19(C c) { try { int s = c.i; s_n++; return c.GetType() == typeof(C) ? s : 1; } catch (NullReferenceException) { return -7 - s_n; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M20(C c) { c.i = default; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M21(C c, C o) { c.i = o.i; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M22(C c, C o) { o.i = c.i; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M23(C c) { ref int r = ref c.i; int s = r; return s + (c.GetType() == typeof(C) ? 1 : 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M24(ref Big b) { int s = b.i; return b.first + s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M25(ref Big b) { long l = b.first; int s = b.i; return l + s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M26(ref Big b) { int s = b.i; return s + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M27(ref Big b, int w) { b.i = w; return b.first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M28(ref Big b) { b.i = default; return b.first + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M29(ref Big b, bool z) { int s = default; if (z) s = b.i; return s + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M30(BigP* b) { int s = b->i; return b->first + s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M31(BigP* b) { long l = b->first; int s = b->i; return l + s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M32(BigP* b) { int s = b->i; return s + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M33(BigP* b, int w) { b->i = w; return b->first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M34(BigP* b) { b->i = default; return b->first + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M35(BigP* b, bool z) { int s = default; if (z) s = b->i; return s + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M36(C c) { S2 s = c.s; return (c.GetType() == typeof(C) ? s.a + s.b : s.a + s.b * 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M37(C c) { S2 s = c.s; return c.V() + s.a + s.b; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M38(C c) { S2 s = c.s; return (c is D ? s.a + s.b : 1 + s.a + s.b); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M39(C c) { S2 s = c.s; return L(c) + s.a + s.b; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M40(C c) { S2 s = c.s; return c.NonV() + s.a + s.b; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M41(C c) { S2 s = c.s; int s2 = c.i; return s.a + s.b + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M42(C c) { S2 s = c.s; S3 s2 = c.t; return s.a + s.b + s2.a + s2.b * s2.c; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M43(C c) { S2 s = c.s; int? s2 = c.q; return s.a + s.b + (s2 ?? 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M44(C c) { S2 s = c.s; (int, string) s2 = c.u; return s.a + s.b + (s2.Item1 + (s2.Item2 == null ? 1 : 2)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M45(C c) { S2 s = c.s; decimal s2 = c.m; return s.a + s.b + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M46(C c) { S2 s = c.s; Guid s2 = c.g; return s.a + s.b + s2.GetHashCode(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M47(C c) { S2 s = c.s; byte s2 = c.b; return s.a + s.b + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M48(C c) { S2 s = c.s; double s2 = c.d; return s.a + s.b + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M49(C c) { S2 s = c.s; object s2 = c.o; return s.a + s.b + (s2 == null ? 3 : 4); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M50(C c) { S2 s = c.s; Vector3 s2 = c.v; return s.a + s.b + (long)(s2.X + s2.Y * s2.Z); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M51(C c) { S2 s = c.s; Nest s2 = c.n; return s.a + s.b + (s2.x + s2.s.b + (s2.r == null ? 1 : 5)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M52(C c, bool z) { S2 s = default; if (z) s = c.s; else s_n++; return s.a + s.b + c.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M53(C c, int n) { long r = 0; for (int i = 0; i < n; i++) { S2 s = c.s; r += s.a + s.b + i; } return r + c.GetType().Name.Length; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M54(C c, S9[] a) { S2 s = c.s; a[1].z = 5; return s.a + s.b + a[1].z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M55(C c) { try { S2 s = c.s; s_n++; return c.GetType() == typeof(C) ? s.a + s.b : 1; } catch (NullReferenceException) { return -7 - s_n; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M56(C c) { c.s = default; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M57(C c, C o) { c.s = o.s; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M58(C c, C o) { o.s = c.s; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M59(C c) { ref S2 r = ref c.s; S2 s = r; return s.a + s.b + (c.GetType() == typeof(C) ? 1 : 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M60(C c) { long l = 0; ref S2 r = ref c.s; s_n++; if ((r.b > 3 ? 1 : 2) == 1) l = 1; return l + (c.GetType() == typeof(C) ? 1 : 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M61(ref Big b) { S2 s = b.s; return b.first + s.a + s.b; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M62(ref Big b) { long l = b.first; S2 s = b.s; return l + s.a + s.b; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M63(ref Big b) { S2 s = b.s; return s.a + s.b + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M64(ref Big b, S2 w) { b.s = w; return b.first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M65(ref Big b) { b.s = default; return b.first + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M66(ref Big b, bool z) { S2 s = default; if (z) s = b.s; return s.a + s.b + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M67(BigP* b) { S2 s = b->s; return b->first + s.a + s.b; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M68(BigP* b) { long l = b->first; S2 s = b->s; return l + s.a + s.b; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M69(BigP* b) { S2 s = b->s; return s.a + s.b + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M70(BigP* b, S2 w) { b->s = w; return b->first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M71(BigP* b) { b->s = default; return b->first + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M72(BigP* b, bool z) { S2 s = default; if (z) s = b->s; return s.a + s.b + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M73(C c) { S3 s = c.t; return (c.GetType() == typeof(C) ? s.a + s.b * s.c : s.a + s.b * s.c * 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M74(C c) { S3 s = c.t; return c.V() + s.a + s.b * s.c; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M75(C c) { S3 s = c.t; return (c is D ? s.a + s.b * s.c : 1 + s.a + s.b * s.c); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M76(C c) { S3 s = c.t; return L(c) + s.a + s.b * s.c; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M77(C c) { S3 s = c.t; return c.NonV() + s.a + s.b * s.c; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M78(C c) { S3 s = c.t; int s2 = c.i; return s.a + s.b * s.c + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M79(C c) { S3 s = c.t; S2 s2 = c.s; return s.a + s.b * s.c + s2.a + s2.b; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M80(C c) { S3 s = c.t; int? s2 = c.q; return s.a + s.b * s.c + (s2 ?? 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M81(C c) { S3 s = c.t; (int, string) s2 = c.u; return s.a + s.b * s.c + (s2.Item1 + (s2.Item2 == null ? 1 : 2)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M82(C c) { S3 s = c.t; decimal s2 = c.m; return s.a + s.b * s.c + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M83(C c) { S3 s = c.t; Guid s2 = c.g; return s.a + s.b * s.c + s2.GetHashCode(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M84(C c) { S3 s = c.t; byte s2 = c.b; return s.a + s.b * s.c + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M85(C c) { S3 s = c.t; double s2 = c.d; return s.a + s.b * s.c + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M86(C c) { S3 s = c.t; object s2 = c.o; return s.a + s.b * s.c + (s2 == null ? 3 : 4); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M87(C c) { S3 s = c.t; Vector3 s2 = c.v; return s.a + s.b * s.c + (long)(s2.X + s2.Y * s2.Z); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M88(C c) { S3 s = c.t; Nest s2 = c.n; return s.a + s.b * s.c + (s2.x + s2.s.b + (s2.r == null ? 1 : 5)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M89(C c, bool z) { S3 s = default; if (z) s = c.t; else s_n++; return s.a + s.b * s.c + c.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M90(C c, int n) { long r = 0; for (int i = 0; i < n; i++) { S3 s = c.t; r += s.a + s.b * s.c + i; } return r + c.GetType().Name.Length; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M91(C c, S9[] a) { S3 s = c.t; a[1].z = 5; return s.a + s.b * s.c + a[1].z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M92(C c) { try { S3 s = c.t; s_n++; return c.GetType() == typeof(C) ? s.a + s.b * s.c : 1; } catch (NullReferenceException) { return -7 - s_n; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M93(C c) { c.t = default; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M94(C c, C o) { c.t = o.t; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M95(C c, C o) { o.t = c.t; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M96(C c) { ref S3 r = ref c.t; S3 s = r; return s.a + s.b * s.c + (c.GetType() == typeof(C) ? 1 : 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M97(C c) { long l = 0; ref S3 r = ref c.t; s_n++; if ((r.c > 3 ? 1 : 2) == 1) l = 1; return l + (c.GetType() == typeof(C) ? 1 : 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M98(ref Big b) { S3 s = b.t; return b.first + s.a + s.b * s.c; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M99(ref Big b) { long l = b.first; S3 s = b.t; return l + s.a + s.b * s.c; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M100(ref Big b) { S3 s = b.t; return s.a + s.b * s.c + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M101(ref Big b, S3 w) { b.t = w; return b.first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M102(ref Big b) { b.t = default; return b.first + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M103(ref Big b, bool z) { S3 s = default; if (z) s = b.t; return s.a + s.b * s.c + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M104(BigP* b) { S3 s = b->t; return b->first + s.a + s.b * s.c; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M105(BigP* b) { long l = b->first; S3 s = b->t; return l + s.a + s.b * s.c; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M106(BigP* b) { S3 s = b->t; return s.a + s.b * s.c + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M107(BigP* b, S3 w) { b->t = w; return b->first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M108(BigP* b) { b->t = default; return b->first + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M109(BigP* b, bool z) { S3 s = default; if (z) s = b->t; return s.a + s.b * s.c + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M110(C c) { int? s = c.q; return (c.GetType() == typeof(C) ? (s ?? 1) : (s ?? 1) * 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M111(C c) { int? s = c.q; return c.V() + (s ?? 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M112(C c) { int? s = c.q; return (c is D ? (s ?? 1) : 1 + (s ?? 1)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M113(C c) { int? s = c.q; return L(c) + (s ?? 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M114(C c) { int? s = c.q; return c.NonV() + (s ?? 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M115(C c) { int? s = c.q; int s2 = c.i; return (s ?? 1) + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M116(C c) { int? s = c.q; S2 s2 = c.s; return (s ?? 1) + s2.a + s2.b; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M117(C c) { int? s = c.q; S3 s2 = c.t; return (s ?? 1) + s2.a + s2.b * s2.c; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M118(C c) { int? s = c.q; (int, string) s2 = c.u; return (s ?? 1) + (s2.Item1 + (s2.Item2 == null ? 1 : 2)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M119(C c) { int? s = c.q; decimal s2 = c.m; return (s ?? 1) + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M120(C c) { int? s = c.q; Guid s2 = c.g; return (s ?? 1) + s2.GetHashCode(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M121(C c) { int? s = c.q; byte s2 = c.b; return (s ?? 1) + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M122(C c) { int? s = c.q; double s2 = c.d; return (s ?? 1) + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M123(C c) { int? s = c.q; object s2 = c.o; return (s ?? 1) + (s2 == null ? 3 : 4); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M124(C c) { int? s = c.q; Vector3 s2 = c.v; return (s ?? 1) + (long)(s2.X + s2.Y * s2.Z); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M125(C c) { int? s = c.q; Nest s2 = c.n; return (s ?? 1) + (s2.x + s2.s.b + (s2.r == null ? 1 : 5)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M126(C c, bool z) { int? s = default; if (z) s = c.q; else s_n++; return (s ?? 1) + c.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M127(C c, int n) { long r = 0; for (int i = 0; i < n; i++) { int? s = c.q; r += (s ?? 1) + i; } return r + c.GetType().Name.Length; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M128(C c, S9[] a) { int? s = c.q; a[1].z = 5; return (s ?? 1) + a[1].z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M129(C c) { try { int? s = c.q; s_n++; return c.GetType() == typeof(C) ? (s ?? 1) : 1; } catch (NullReferenceException) { return -7 - s_n; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M130(C c) { c.q = default; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M131(C c, C o) { c.q = o.q; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M132(C c, C o) { o.q = c.q; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M133(C c) { ref int? r = ref c.q; int? s = r; return (s ?? 1) + (c.GetType() == typeof(C) ? 1 : 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M134(C c) { long l = 0; ref int? r = ref c.q; s_n++; if ((r.HasValue ? 1 : 2) == 1) l = 1; return l + (c.GetType() == typeof(C) ? 1 : 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M135(ref Big b) { int? s = b.q; return b.first + (s ?? 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M136(ref Big b) { long l = b.first; int? s = b.q; return l + (s ?? 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M137(ref Big b) { int? s = b.q; return (s ?? 1) + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M138(ref Big b, int? w) { b.q = w; return b.first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M139(ref Big b) { b.q = default; return b.first + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M140(ref Big b, bool z) { int? s = default; if (z) s = b.q; return (s ?? 1) + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M141(BigP* b) { int? s = b->q; return b->first + (s ?? 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M142(BigP* b) { long l = b->first; int? s = b->q; return l + (s ?? 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M143(BigP* b) { int? s = b->q; return (s ?? 1) + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M144(BigP* b, int? w) { b->q = w; return b->first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M145(BigP* b) { b->q = default; return b->first + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M146(BigP* b, bool z) { int? s = default; if (z) s = b->q; return (s ?? 1) + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M147(C c) { (int, string) s = c.u; return (c.GetType() == typeof(C) ? (s.Item1 + (s.Item2 == null ? 1 : 2)) : (s.Item1 + (s.Item2 == null ? 1 : 2)) * 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M148(C c) { (int, string) s = c.u; return c.V() + (s.Item1 + (s.Item2 == null ? 1 : 2)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M149(C c) { (int, string) s = c.u; return (c is D ? (s.Item1 + (s.Item2 == null ? 1 : 2)) : 1 + (s.Item1 + (s.Item2 == null ? 1 : 2))); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M150(C c) { (int, string) s = c.u; return L(c) + (s.Item1 + (s.Item2 == null ? 1 : 2)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M151(C c) { (int, string) s = c.u; return c.NonV() + (s.Item1 + (s.Item2 == null ? 1 : 2)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M152(C c) { (int, string) s = c.u; int s2 = c.i; return (s.Item1 + (s.Item2 == null ? 1 : 2)) + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M153(C c) { (int, string) s = c.u; S2 s2 = c.s; return (s.Item1 + (s.Item2 == null ? 1 : 2)) + s2.a + s2.b; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M154(C c) { (int, string) s = c.u; S3 s2 = c.t; return (s.Item1 + (s.Item2 == null ? 1 : 2)) + s2.a + s2.b * s2.c; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M155(C c) { (int, string) s = c.u; int? s2 = c.q; return (s.Item1 + (s.Item2 == null ? 1 : 2)) + (s2 ?? 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M156(C c) { (int, string) s = c.u; decimal s2 = c.m; return (s.Item1 + (s.Item2 == null ? 1 : 2)) + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M157(C c) { (int, string) s = c.u; Guid s2 = c.g; return (s.Item1 + (s.Item2 == null ? 1 : 2)) + s2.GetHashCode(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M158(C c) { (int, string) s = c.u; byte s2 = c.b; return (s.Item1 + (s.Item2 == null ? 1 : 2)) + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M159(C c) { (int, string) s = c.u; double s2 = c.d; return (s.Item1 + (s.Item2 == null ? 1 : 2)) + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M160(C c) { (int, string) s = c.u; object s2 = c.o; return (s.Item1 + (s.Item2 == null ? 1 : 2)) + (s2 == null ? 3 : 4); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M161(C c) { (int, string) s = c.u; Vector3 s2 = c.v; return (s.Item1 + (s.Item2 == null ? 1 : 2)) + (long)(s2.X + s2.Y * s2.Z); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M162(C c) { (int, string) s = c.u; Nest s2 = c.n; return (s.Item1 + (s.Item2 == null ? 1 : 2)) + (s2.x + s2.s.b + (s2.r == null ? 1 : 5)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M163(C c, bool z) { (int, string) s = default; if (z) s = c.u; else s_n++; return (s.Item1 + (s.Item2 == null ? 1 : 2)) + c.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M164(C c, int n) { long r = 0; for (int i = 0; i < n; i++) { (int, string) s = c.u; r += (s.Item1 + (s.Item2 == null ? 1 : 2)) + i; } return r + c.GetType().Name.Length; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M165(C c, S9[] a) { (int, string) s = c.u; a[1].z = 5; return (s.Item1 + (s.Item2 == null ? 1 : 2)) + a[1].z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M166(C c) { try { (int, string) s = c.u; s_n++; return c.GetType() == typeof(C) ? (s.Item1 + (s.Item2 == null ? 1 : 2)) : 1; } catch (NullReferenceException) { return -7 - s_n; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M167(C c) { c.u = default; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M168(C c, C o) { c.u = o.u; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M169(C c, C o) { o.u = c.u; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M170(C c) { ref (int, string) r = ref c.u; (int, string) s = r; return (s.Item1 + (s.Item2 == null ? 1 : 2)) + (c.GetType() == typeof(C) ? 1 : 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M171(C c) { long l = 0; ref (int, string) r = ref c.u; s_n++; if ((r.Item2 == null ? 1 : 2) == 1) l = 1; return l + (c.GetType() == typeof(C) ? 1 : 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M172(ref Big b) { (int, string) s = b.u; return b.first + (s.Item1 + (s.Item2 == null ? 1 : 2)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M173(ref Big b) { long l = b.first; (int, string) s = b.u; return l + (s.Item1 + (s.Item2 == null ? 1 : 2)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M174(ref Big b) { (int, string) s = b.u; return (s.Item1 + (s.Item2 == null ? 1 : 2)) + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M175(ref Big b, (int, string) w) { b.u = w; return b.first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M176(ref Big b) { b.u = default; return b.first + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M177(ref Big b, bool z) { (int, string) s = default; if (z) s = b.u; return (s.Item1 + (s.Item2 == null ? 1 : 2)) + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M178(C c) { decimal s = c.m; return (c.GetType() == typeof(C) ? (long)s : (long)s * 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M179(C c) { decimal s = c.m; return c.V() + (long)s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M180(C c) { decimal s = c.m; return (c is D ? (long)s : 1 + (long)s); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M181(C c) { decimal s = c.m; return L(c) + (long)s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M182(C c) { decimal s = c.m; return c.NonV() + (long)s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M183(C c) { decimal s = c.m; int s2 = c.i; return (long)s + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M184(C c) { decimal s = c.m; S2 s2 = c.s; return (long)s + s2.a + s2.b; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M185(C c) { decimal s = c.m; S3 s2 = c.t; return (long)s + s2.a + s2.b * s2.c; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M186(C c) { decimal s = c.m; int? s2 = c.q; return (long)s + (s2 ?? 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M187(C c) { decimal s = c.m; (int, string) s2 = c.u; return (long)s + (s2.Item1 + (s2.Item2 == null ? 1 : 2)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M188(C c) { decimal s = c.m; Guid s2 = c.g; return (long)s + s2.GetHashCode(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M189(C c) { decimal s = c.m; byte s2 = c.b; return (long)s + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M190(C c) { decimal s = c.m; double s2 = c.d; return (long)s + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M191(C c) { decimal s = c.m; object s2 = c.o; return (long)s + (s2 == null ? 3 : 4); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M192(C c) { decimal s = c.m; Vector3 s2 = c.v; return (long)s + (long)(s2.X + s2.Y * s2.Z); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M193(C c) { decimal s = c.m; Nest s2 = c.n; return (long)s + (s2.x + s2.s.b + (s2.r == null ? 1 : 5)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M194(C c, bool z) { decimal s = default; if (z) s = c.m; else s_n++; return (long)s + c.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M195(C c, int n) { long r = 0; for (int i = 0; i < n; i++) { decimal s = c.m; r += (long)s + i; } return r + c.GetType().Name.Length; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M196(C c, S9[] a) { decimal s = c.m; a[1].z = 5; return (long)s + a[1].z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M197(C c) { try { decimal s = c.m; s_n++; return c.GetType() == typeof(C) ? (long)s : 1; } catch (NullReferenceException) { return -7 - s_n; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M198(C c) { c.m = default; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M199(C c, C o) { c.m = o.m; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M200(C c, C o) { o.m = c.m; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M201(C c) { ref decimal r = ref c.m; decimal s = r; return (long)s + (c.GetType() == typeof(C) ? 1 : 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M202(ref Big b) { decimal s = b.m; return b.first + (long)s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M203(ref Big b) { long l = b.first; decimal s = b.m; return l + (long)s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M204(ref Big b) { decimal s = b.m; return (long)s + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M205(ref Big b, decimal w) { b.m = w; return b.first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M206(ref Big b) { b.m = default; return b.first + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M207(ref Big b, bool z) { decimal s = default; if (z) s = b.m; return (long)s + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M208(BigP* b) { decimal s = b->m; return b->first + (long)s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M209(BigP* b) { long l = b->first; decimal s = b->m; return l + (long)s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M210(BigP* b) { decimal s = b->m; return (long)s + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M211(BigP* b, decimal w) { b->m = w; return b->first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M212(BigP* b) { b->m = default; return b->first + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M213(BigP* b, bool z) { decimal s = default; if (z) s = b->m; return (long)s + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M214(C c) { Guid s = c.g; return (c.GetType() == typeof(C) ? s.GetHashCode() : s.GetHashCode() * 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M215(C c) { Guid s = c.g; return c.V() + s.GetHashCode(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M216(C c) { Guid s = c.g; return (c is D ? s.GetHashCode() : 1 + s.GetHashCode()); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M217(C c) { Guid s = c.g; return L(c) + s.GetHashCode(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M218(C c) { Guid s = c.g; return c.NonV() + s.GetHashCode(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M219(C c) { Guid s = c.g; int s2 = c.i; return s.GetHashCode() + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M220(C c) { Guid s = c.g; S2 s2 = c.s; return s.GetHashCode() + s2.a + s2.b; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M221(C c) { Guid s = c.g; S3 s2 = c.t; return s.GetHashCode() + s2.a + s2.b * s2.c; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M222(C c) { Guid s = c.g; int? s2 = c.q; return s.GetHashCode() + (s2 ?? 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M223(C c) { Guid s = c.g; (int, string) s2 = c.u; return s.GetHashCode() + (s2.Item1 + (s2.Item2 == null ? 1 : 2)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M224(C c) { Guid s = c.g; decimal s2 = c.m; return s.GetHashCode() + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M225(C c) { Guid s = c.g; byte s2 = c.b; return s.GetHashCode() + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M226(C c) { Guid s = c.g; double s2 = c.d; return s.GetHashCode() + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M227(C c) { Guid s = c.g; object s2 = c.o; return s.GetHashCode() + (s2 == null ? 3 : 4); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M228(C c) { Guid s = c.g; Vector3 s2 = c.v; return s.GetHashCode() + (long)(s2.X + s2.Y * s2.Z); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M229(C c) { Guid s = c.g; Nest s2 = c.n; return s.GetHashCode() + (s2.x + s2.s.b + (s2.r == null ? 1 : 5)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M230(C c, bool z) { Guid s = default; if (z) s = c.g; else s_n++; return s.GetHashCode() + c.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M231(C c, int n) { long r = 0; for (int i = 0; i < n; i++) { Guid s = c.g; r += s.GetHashCode() + i; } return r + c.GetType().Name.Length; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M232(C c, S9[] a) { Guid s = c.g; a[1].z = 5; return s.GetHashCode() + a[1].z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M233(C c) { try { Guid s = c.g; s_n++; return c.GetType() == typeof(C) ? s.GetHashCode() : 1; } catch (NullReferenceException) { return -7 - s_n; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M234(C c) { c.g = default; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M235(C c, C o) { c.g = o.g; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M236(C c, C o) { o.g = c.g; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M237(C c) { ref Guid r = ref c.g; Guid s = r; return s.GetHashCode() + (c.GetType() == typeof(C) ? 1 : 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M238(ref Big b) { Guid s = b.g; return b.first + s.GetHashCode(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M239(ref Big b) { long l = b.first; Guid s = b.g; return l + s.GetHashCode(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M240(ref Big b) { Guid s = b.g; return s.GetHashCode() + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M241(ref Big b, Guid w) { b.g = w; return b.first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M242(ref Big b) { b.g = default; return b.first + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M243(ref Big b, bool z) { Guid s = default; if (z) s = b.g; return s.GetHashCode() + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M244(BigP* b) { Guid s = b->g; return b->first + s.GetHashCode(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M245(BigP* b) { long l = b->first; Guid s = b->g; return l + s.GetHashCode(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M246(BigP* b) { Guid s = b->g; return s.GetHashCode() + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M247(BigP* b, Guid w) { b->g = w; return b->first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M248(BigP* b) { b->g = default; return b->first + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M249(BigP* b, bool z) { Guid s = default; if (z) s = b->g; return s.GetHashCode() + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M250(C c) { byte s = c.b; return (c.GetType() == typeof(C) ? s : s * 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M251(C c) { byte s = c.b; return c.V() + s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M252(C c) { byte s = c.b; return (c is D ? s : 1 + s); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M253(C c) { byte s = c.b; return L(c) + s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M254(C c) { byte s = c.b; return c.NonV() + s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M255(C c) { byte s = c.b; int s2 = c.i; return s + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M256(C c) { byte s = c.b; S2 s2 = c.s; return s + s2.a + s2.b; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M257(C c) { byte s = c.b; S3 s2 = c.t; return s + s2.a + s2.b * s2.c; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M258(C c) { byte s = c.b; int? s2 = c.q; return s + (s2 ?? 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M259(C c) { byte s = c.b; (int, string) s2 = c.u; return s + (s2.Item1 + (s2.Item2 == null ? 1 : 2)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M260(C c) { byte s = c.b; decimal s2 = c.m; return s + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M261(C c) { byte s = c.b; Guid s2 = c.g; return s + s2.GetHashCode(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M262(C c) { byte s = c.b; double s2 = c.d; return s + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M263(C c) { byte s = c.b; object s2 = c.o; return s + (s2 == null ? 3 : 4); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M264(C c) { byte s = c.b; Vector3 s2 = c.v; return s + (long)(s2.X + s2.Y * s2.Z); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M265(C c) { byte s = c.b; Nest s2 = c.n; return s + (s2.x + s2.s.b + (s2.r == null ? 1 : 5)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M266(C c, bool z) { byte s = default; if (z) s = c.b; else s_n++; return s + c.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M267(C c, int n) { long r = 0; for (int i = 0; i < n; i++) { byte s = c.b; r += s + i; } return r + c.GetType().Name.Length; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M268(C c, S9[] a) { byte s = c.b; a[1].z = 5; return s + a[1].z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M269(C c) { try { byte s = c.b; s_n++; return c.GetType() == typeof(C) ? s : 1; } catch (NullReferenceException) { return -7 - s_n; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M270(C c) { c.b = default; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M271(C c, C o) { c.b = o.b; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M272(C c, C o) { o.b = c.b; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M273(C c) { ref byte r = ref c.b; byte s = r; return s + (c.GetType() == typeof(C) ? 1 : 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M274(ref Big b) { byte s = b.b; return b.first + s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M275(ref Big b) { long l = b.first; byte s = b.b; return l + s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M276(ref Big b) { byte s = b.b; return s + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M277(ref Big b, byte w) { b.b = w; return b.first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M278(ref Big b) { b.b = default; return b.first + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M279(ref Big b, bool z) { byte s = default; if (z) s = b.b; return s + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M280(BigP* b) { byte s = b->b; return b->first + s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M281(BigP* b) { long l = b->first; byte s = b->b; return l + s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M282(BigP* b) { byte s = b->b; return s + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M283(BigP* b, byte w) { b->b = w; return b->first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M284(BigP* b) { b->b = default; return b->first + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M285(BigP* b, bool z) { byte s = default; if (z) s = b->b; return s + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M286(C c) { double s = c.d; return (c.GetType() == typeof(C) ? (long)s : (long)s * 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M287(C c) { double s = c.d; return c.V() + (long)s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M288(C c) { double s = c.d; return (c is D ? (long)s : 1 + (long)s); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M289(C c) { double s = c.d; return L(c) + (long)s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M290(C c) { double s = c.d; return c.NonV() + (long)s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M291(C c) { double s = c.d; int s2 = c.i; return (long)s + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M292(C c) { double s = c.d; S2 s2 = c.s; return (long)s + s2.a + s2.b; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M293(C c) { double s = c.d; S3 s2 = c.t; return (long)s + s2.a + s2.b * s2.c; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M294(C c) { double s = c.d; int? s2 = c.q; return (long)s + (s2 ?? 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M295(C c) { double s = c.d; (int, string) s2 = c.u; return (long)s + (s2.Item1 + (s2.Item2 == null ? 1 : 2)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M296(C c) { double s = c.d; decimal s2 = c.m; return (long)s + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M297(C c) { double s = c.d; Guid s2 = c.g; return (long)s + s2.GetHashCode(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M298(C c) { double s = c.d; byte s2 = c.b; return (long)s + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M299(C c) { double s = c.d; object s2 = c.o; return (long)s + (s2 == null ? 3 : 4); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M300(C c) { double s = c.d; Vector3 s2 = c.v; return (long)s + (long)(s2.X + s2.Y * s2.Z); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M301(C c) { double s = c.d; Nest s2 = c.n; return (long)s + (s2.x + s2.s.b + (s2.r == null ? 1 : 5)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M302(C c, bool z) { double s = default; if (z) s = c.d; else s_n++; return (long)s + c.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M303(C c, int n) { long r = 0; for (int i = 0; i < n; i++) { double s = c.d; r += (long)s + i; } return r + c.GetType().Name.Length; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M304(C c, S9[] a) { double s = c.d; a[1].z = 5; return (long)s + a[1].z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M305(C c) { try { double s = c.d; s_n++; return c.GetType() == typeof(C) ? (long)s : 1; } catch (NullReferenceException) { return -7 - s_n; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M306(C c) { c.d = default; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M307(C c, C o) { c.d = o.d; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M308(C c, C o) { o.d = c.d; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M309(C c) { ref double r = ref c.d; double s = r; return (long)s + (c.GetType() == typeof(C) ? 1 : 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M310(ref Big b) { double s = b.d; return b.first + (long)s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M311(ref Big b) { long l = b.first; double s = b.d; return l + (long)s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M312(ref Big b) { double s = b.d; return (long)s + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M313(ref Big b, double w) { b.d = w; return b.first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M314(ref Big b) { b.d = default; return b.first + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M315(ref Big b, bool z) { double s = default; if (z) s = b.d; return (long)s + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M316(BigP* b) { double s = b->d; return b->first + (long)s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M317(BigP* b) { long l = b->first; double s = b->d; return l + (long)s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M318(BigP* b) { double s = b->d; return (long)s + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M319(BigP* b, double w) { b->d = w; return b->first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M320(BigP* b) { b->d = default; return b->first + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M321(BigP* b, bool z) { double s = default; if (z) s = b->d; return (long)s + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M322(C c) { object s = c.o; return (c.GetType() == typeof(C) ? (s == null ? 3 : 4) : (s == null ? 3 : 4) * 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M323(C c) { object s = c.o; return c.V() + (s == null ? 3 : 4); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M324(C c) { object s = c.o; return (c is D ? (s == null ? 3 : 4) : 1 + (s == null ? 3 : 4)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M325(C c) { object s = c.o; return L(c) + (s == null ? 3 : 4); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M326(C c) { object s = c.o; return c.NonV() + (s == null ? 3 : 4); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M327(C c) { object s = c.o; int s2 = c.i; return (s == null ? 3 : 4) + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M328(C c) { object s = c.o; S2 s2 = c.s; return (s == null ? 3 : 4) + s2.a + s2.b; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M329(C c) { object s = c.o; S3 s2 = c.t; return (s == null ? 3 : 4) + s2.a + s2.b * s2.c; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M330(C c) { object s = c.o; int? s2 = c.q; return (s == null ? 3 : 4) + (s2 ?? 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M331(C c) { object s = c.o; (int, string) s2 = c.u; return (s == null ? 3 : 4) + (s2.Item1 + (s2.Item2 == null ? 1 : 2)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M332(C c) { object s = c.o; decimal s2 = c.m; return (s == null ? 3 : 4) + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M333(C c) { object s = c.o; Guid s2 = c.g; return (s == null ? 3 : 4) + s2.GetHashCode(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M334(C c) { object s = c.o; byte s2 = c.b; return (s == null ? 3 : 4) + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M335(C c) { object s = c.o; double s2 = c.d; return (s == null ? 3 : 4) + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M336(C c) { object s = c.o; Vector3 s2 = c.v; return (s == null ? 3 : 4) + (long)(s2.X + s2.Y * s2.Z); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M337(C c) { object s = c.o; Nest s2 = c.n; return (s == null ? 3 : 4) + (s2.x + s2.s.b + (s2.r == null ? 1 : 5)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M338(C c, bool z) { object s = default; if (z) s = c.o; else s_n++; return (s == null ? 3 : 4) + c.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M339(C c, int n) { long r = 0; for (int i = 0; i < n; i++) { object s = c.o; r += (s == null ? 3 : 4) + i; } return r + c.GetType().Name.Length; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M340(C c, S9[] a) { object s = c.o; a[1].z = 5; return (s == null ? 3 : 4) + a[1].z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M341(C c) { try { object s = c.o; s_n++; return c.GetType() == typeof(C) ? (s == null ? 3 : 4) : 1; } catch (NullReferenceException) { return -7 - s_n; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M342(C c) { c.o = default; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M343(C c, C o) { c.o = o.o; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M344(C c, C o) { o.o = c.o; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M345(C c) { ref object r = ref c.o; object s = r; return (s == null ? 3 : 4) + (c.GetType() == typeof(C) ? 1 : 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M346(ref Big b) { object s = b.o; return b.first + (s == null ? 3 : 4); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M347(ref Big b) { long l = b.first; object s = b.o; return l + (s == null ? 3 : 4); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M348(ref Big b) { object s = b.o; return (s == null ? 3 : 4) + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M349(ref Big b, object w) { b.o = w; return b.first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M350(ref Big b) { b.o = default; return b.first + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M351(ref Big b, bool z) { object s = default; if (z) s = b.o; return (s == null ? 3 : 4) + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M352(C c) { Vector3 s = c.v; return (c.GetType() == typeof(C) ? (long)(s.X + s.Y * s.Z) : (long)(s.X + s.Y * s.Z) * 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M353(C c) { Vector3 s = c.v; return c.V() + (long)(s.X + s.Y * s.Z); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M354(C c) { Vector3 s = c.v; return (c is D ? (long)(s.X + s.Y * s.Z) : 1 + (long)(s.X + s.Y * s.Z)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M355(C c) { Vector3 s = c.v; return L(c) + (long)(s.X + s.Y * s.Z); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M356(C c) { Vector3 s = c.v; return c.NonV() + (long)(s.X + s.Y * s.Z); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M357(C c) { Vector3 s = c.v; int s2 = c.i; return (long)(s.X + s.Y * s.Z) + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M358(C c) { Vector3 s = c.v; S2 s2 = c.s; return (long)(s.X + s.Y * s.Z) + s2.a + s2.b; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M359(C c) { Vector3 s = c.v; S3 s2 = c.t; return (long)(s.X + s.Y * s.Z) + s2.a + s2.b * s2.c; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M360(C c) { Vector3 s = c.v; int? s2 = c.q; return (long)(s.X + s.Y * s.Z) + (s2 ?? 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M361(C c) { Vector3 s = c.v; (int, string) s2 = c.u; return (long)(s.X + s.Y * s.Z) + (s2.Item1 + (s2.Item2 == null ? 1 : 2)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M362(C c) { Vector3 s = c.v; decimal s2 = c.m; return (long)(s.X + s.Y * s.Z) + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M363(C c) { Vector3 s = c.v; Guid s2 = c.g; return (long)(s.X + s.Y * s.Z) + s2.GetHashCode(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M364(C c) { Vector3 s = c.v; byte s2 = c.b; return (long)(s.X + s.Y * s.Z) + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M365(C c) { Vector3 s = c.v; double s2 = c.d; return (long)(s.X + s.Y * s.Z) + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M366(C c) { Vector3 s = c.v; object s2 = c.o; return (long)(s.X + s.Y * s.Z) + (s2 == null ? 3 : 4); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M367(C c) { Vector3 s = c.v; Nest s2 = c.n; return (long)(s.X + s.Y * s.Z) + (s2.x + s2.s.b + (s2.r == null ? 1 : 5)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M368(C c, bool z) { Vector3 s = default; if (z) s = c.v; else s_n++; return (long)(s.X + s.Y * s.Z) + c.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M369(C c, int n) { long r = 0; for (int i = 0; i < n; i++) { Vector3 s = c.v; r += (long)(s.X + s.Y * s.Z) + i; } return r + c.GetType().Name.Length; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M370(C c, S9[] a) { Vector3 s = c.v; a[1].z = 5; return (long)(s.X + s.Y * s.Z) + a[1].z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M371(C c) { try { Vector3 s = c.v; s_n++; return c.GetType() == typeof(C) ? (long)(s.X + s.Y * s.Z) : 1; } catch (NullReferenceException) { return -7 - s_n; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M372(C c) { c.v = default; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M373(C c, C o) { c.v = o.v; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M374(C c, C o) { o.v = c.v; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M375(C c) { ref Vector3 r = ref c.v; Vector3 s = r; return (long)(s.X + s.Y * s.Z) + (c.GetType() == typeof(C) ? 1 : 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M376(C c) { long l = 0; ref Vector3 r = ref c.v; s_n++; if ((r.Z > 3 ? 1 : 2) == 1) l = 1; return l + (c.GetType() == typeof(C) ? 1 : 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M377(ref Big b) { Vector3 s = b.v; return b.first + (long)(s.X + s.Y * s.Z); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M378(ref Big b) { long l = b.first; Vector3 s = b.v; return l + (long)(s.X + s.Y * s.Z); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M379(ref Big b) { Vector3 s = b.v; return (long)(s.X + s.Y * s.Z) + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M380(ref Big b, Vector3 w) { b.v = w; return b.first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M381(ref Big b) { b.v = default; return b.first + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M382(ref Big b, bool z) { Vector3 s = default; if (z) s = b.v; return (long)(s.X + s.Y * s.Z) + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M383(BigP* b) { Vector3 s = b->v; return b->first + (long)(s.X + s.Y * s.Z); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M384(BigP* b) { long l = b->first; Vector3 s = b->v; return l + (long)(s.X + s.Y * s.Z); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M385(BigP* b) { Vector3 s = b->v; return (long)(s.X + s.Y * s.Z) + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M386(BigP* b, Vector3 w) { b->v = w; return b->first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M387(BigP* b) { b->v = default; return b->first + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M388(BigP* b, bool z) { Vector3 s = default; if (z) s = b->v; return (long)(s.X + s.Y * s.Z) + b->i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M389(C c) { Nest s = c.n; return (c.GetType() == typeof(C) ? (s.x + s.s.b + (s.r == null ? 1 : 5)) : (s.x + s.s.b + (s.r == null ? 1 : 5)) * 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M390(C c) { Nest s = c.n; return c.V() + (s.x + s.s.b + (s.r == null ? 1 : 5)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M391(C c) { Nest s = c.n; return (c is D ? (s.x + s.s.b + (s.r == null ? 1 : 5)) : 1 + (s.x + s.s.b + (s.r == null ? 1 : 5))); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M392(C c) { Nest s = c.n; return L(c) + (s.x + s.s.b + (s.r == null ? 1 : 5)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M393(C c) { Nest s = c.n; return c.NonV() + (s.x + s.s.b + (s.r == null ? 1 : 5)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M394(C c) { Nest s = c.n; int s2 = c.i; return (s.x + s.s.b + (s.r == null ? 1 : 5)) + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M395(C c) { Nest s = c.n; S2 s2 = c.s; return (s.x + s.s.b + (s.r == null ? 1 : 5)) + s2.a + s2.b; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M396(C c) { Nest s = c.n; S3 s2 = c.t; return (s.x + s.s.b + (s.r == null ? 1 : 5)) + s2.a + s2.b * s2.c; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M397(C c) { Nest s = c.n; int? s2 = c.q; return (s.x + s.s.b + (s.r == null ? 1 : 5)) + (s2 ?? 1); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M398(C c) { Nest s = c.n; (int, string) s2 = c.u; return (s.x + s.s.b + (s.r == null ? 1 : 5)) + (s2.Item1 + (s2.Item2 == null ? 1 : 2)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M399(C c) { Nest s = c.n; decimal s2 = c.m; return (s.x + s.s.b + (s.r == null ? 1 : 5)) + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M400(C c) { Nest s = c.n; Guid s2 = c.g; return (s.x + s.s.b + (s.r == null ? 1 : 5)) + s2.GetHashCode(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M401(C c) { Nest s = c.n; byte s2 = c.b; return (s.x + s.s.b + (s.r == null ? 1 : 5)) + s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M402(C c) { Nest s = c.n; double s2 = c.d; return (s.x + s.s.b + (s.r == null ? 1 : 5)) + (long)s2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M403(C c) { Nest s = c.n; object s2 = c.o; return (s.x + s.s.b + (s.r == null ? 1 : 5)) + (s2 == null ? 3 : 4); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M404(C c) { Nest s = c.n; Vector3 s2 = c.v; return (s.x + s.s.b + (s.r == null ? 1 : 5)) + (long)(s2.X + s2.Y * s2.Z); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M405(C c, bool z) { Nest s = default; if (z) s = c.n; else s_n++; return (s.x + s.s.b + (s.r == null ? 1 : 5)) + c.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M406(C c, int n) { long r = 0; for (int i = 0; i < n; i++) { Nest s = c.n; r += (s.x + s.s.b + (s.r == null ? 1 : 5)) + i; } return r + c.GetType().Name.Length; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M407(C c, S9[] a) { Nest s = c.n; a[1].z = 5; return (s.x + s.s.b + (s.r == null ? 1 : 5)) + a[1].z; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M408(C c) { try { Nest s = c.n; s_n++; return c.GetType() == typeof(C) ? (s.x + s.s.b + (s.r == null ? 1 : 5)) : 1; } catch (NullReferenceException) { return -7 - s_n; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M409(C c) { c.n = default; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M410(C c, C o) { c.n = o.n; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M411(C c, C o) { o.n = c.n; return c.GetType() == typeof(C) ? 1 : 2; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M412(C c) { ref Nest r = ref c.n; Nest s = r; return (s.x + s.s.b + (s.r == null ? 1 : 5)) + (c.GetType() == typeof(C) ? 1 : 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M413(C c) { long l = 0; ref Nest r = ref c.n; s_n++; if ((r.s.b > 3 ? 1 : 2) == 1) l = 1; return l + (c.GetType() == typeof(C) ? 1 : 2); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M414(ref Big b) { Nest s = b.n; return b.first + (s.x + s.s.b + (s.r == null ? 1 : 5)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M415(ref Big b) { long l = b.first; Nest s = b.n; return l + (s.x + s.s.b + (s.r == null ? 1 : 5)); }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M416(ref Big b) { Nest s = b.n; return (s.x + s.s.b + (s.r == null ? 1 : 5)) + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M417(ref Big b, Nest w) { b.n = w; return b.first; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M418(ref Big b) { b.n = default; return b.first + b.i; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M419(ref Big b, bool z) { Nest s = default; if (z) s = b.n; return (s.x + s.s.b + (s.r == null ? 1 : 5)) + b.i; }
    static void Run(string n, Func<long> f) { string s; s_n = 0; try { s = f().ToString(); } catch (NullReferenceException) { s = "null " + s_n; } catch (Exception e) { s = e.GetType().Name; } Console.WriteLine(n + " " + s); }
    static int Main(string[] a) { string only = a.Length > 0 ? a[0] : ""; int from = a.Length > 1 ? int.Parse(a[1]) : 0; Big big = default; big.first = 7; big.i = 9;
        for (int k = 0; k < 2; k++) { C c = k == 0 ? null : new C { i = 4, b = 7 }; D d = null; Big* p = k == 0 ? null : &big;
            if (only == "" || only == "M0") Run("M0 i type " + k, () => M0(c));
            if (only == "" || only == "M1") Run("M1 i virt " + k, () => M1(c));
            if (only == "" || only == "M2") Run("M2 i cast " + k, () => M2(c));
            if (only == "" || only == "M3") Run("M3 i lock " + k, () => M3(c));
            if (only == "" || only == "M4") Run("M4 i nn " + k, () => M4(c));
            if (only == "" || only == "M5") Run("M5 i s " + k, () => M5(c));
            if (only == "" || only == "M6") Run("M6 i t " + k, () => M6(c));
            if (only == "" || only == "M7") Run("M7 i q " + k, () => M7(c));
            if (only == "" || only == "M8") Run("M8 i u " + k, () => M8(c));
            if (only == "" || only == "M9") Run("M9 i m " + k, () => M9(c));
            if (only == "" || only == "M10") Run("M10 i g " + k, () => M10(c));
            if (only == "" || only == "M11") Run("M11 i b " + k, () => M11(c));
            if (only == "" || only == "M12") Run("M12 i d " + k, () => M12(c));
            if (only == "" || only == "M13") Run("M13 i o " + k, () => M13(c));
            if (only == "" || only == "M14") Run("M14 i v " + k, () => M14(c));
            if (only == "" || only == "M15") Run("M15 i n " + k, () => M15(c));
            if (only == "" || only == "M16") Run("M16 i if " + k, () => M16(c, true));
            if (only == "" || only == "M17") Run("M17 i loop " + k, () => M17(c, 3));
            if (only == "" || only == "M18") Run("M18 i array " + k, () => M18(c, new S9[2]));
            if (only == "" || only == "M19") Run("M19 i try " + k, () => M19(c));
            if (only == "" || only == "M20") Run("M20 i store " + k, () => M20(c));
            if (only == "" || only == "M21") Run("M21 i copy to " + k, () => M21(c, full));
            if (only == "" || only == "M22") Run("M22 i copy from " + k, () => M22(c, full));
            if (only == "" || only == "M23") Run("M23 i ref " + k, () => M23(c));
            if (only == "" || only == "M24") Run("M24 i byref first " + k, () => M24(ref *p));
            if (only == "" || only == "M25") Run("M25 first i byref " + k, () => M25(ref *p));
            if (only == "" || only == "M26") Run("M26 i byref i " + k, () => M26(ref *p));
            if (only == "" || only == "M27") Run("M27 i byref store " + k, () => M27(ref *p, full.i));
            if (only == "" || only == "M28") Run("M28 i byref zero " + k, () => M28(ref *p));
            if (only == "" || only == "M29") Run("M29 i byref if " + k, () => M29(ref *p, true));
            if (only == "" || only == "M30") Run("M30 i pointer first " + k, () => M30((BigP*)p));
            if (only == "" || only == "M31") Run("M31 first i pointer " + k, () => M31((BigP*)p));
            if (only == "" || only == "M32") Run("M32 i pointer i " + k, () => M32((BigP*)p));
            if (only == "" || only == "M33") Run("M33 i pointer store " + k, () => M33((BigP*)p, full.i));
            if (only == "" || only == "M34") Run("M34 i pointer zero " + k, () => M34((BigP*)p));
            if (only == "" || only == "M35") Run("M35 i pointer if " + k, () => M35((BigP*)p, true));
            if (only == "" || only == "M36") Run("M36 s type " + k, () => M36(c));
            if (only == "" || only == "M37") Run("M37 s virt " + k, () => M37(c));
            if (only == "" || only == "M38") Run("M38 s cast " + k, () => M38(c));
            if (only == "" || only == "M39") Run("M39 s lock " + k, () => M39(c));
            if (only == "" || only == "M40") Run("M40 s nn " + k, () => M40(c));
            if (only == "" || only == "M41") Run("M41 s i " + k, () => M41(c));
            if (only == "" || only == "M42") Run("M42 s t " + k, () => M42(c));
            if (only == "" || only == "M43") Run("M43 s q " + k, () => M43(c));
            if (only == "" || only == "M44") Run("M44 s u " + k, () => M44(c));
            if (only == "" || only == "M45") Run("M45 s m " + k, () => M45(c));
            if (only == "" || only == "M46") Run("M46 s g " + k, () => M46(c));
            if (only == "" || only == "M47") Run("M47 s b " + k, () => M47(c));
            if (only == "" || only == "M48") Run("M48 s d " + k, () => M48(c));
            if (only == "" || only == "M49") Run("M49 s o " + k, () => M49(c));
            if (only == "" || only == "M50") Run("M50 s v " + k, () => M50(c));
            if (only == "" || only == "M51") Run("M51 s n " + k, () => M51(c));
            if (only == "" || only == "M52") Run("M52 s if " + k, () => M52(c, true));
            if (only == "" || only == "M53") Run("M53 s loop " + k, () => M53(c, 3));
            if (only == "" || only == "M54") Run("M54 s array " + k, () => M54(c, new S9[2]));
            if (only == "" || only == "M55") Run("M55 s try " + k, () => M55(c));
            if (only == "" || only == "M56") Run("M56 s store " + k, () => M56(c));
            if (only == "" || only == "M57") Run("M57 s copy to " + k, () => M57(c, full));
            if (only == "" || only == "M58") Run("M58 s copy from " + k, () => M58(c, full));
            if (only == "" || only == "M59") Run("M59 s ref " + k, () => M59(c));
            if (only == "" || only == "M60") Run("M60 s part of ref " + k, () => M60(c));
            if (only == "" || only == "M61") Run("M61 s byref first " + k, () => M61(ref *p));
            if (only == "" || only == "M62") Run("M62 first s byref " + k, () => M62(ref *p));
            if (only == "" || only == "M63") Run("M63 s byref i " + k, () => M63(ref *p));
            if (only == "" || only == "M64") Run("M64 s byref store " + k, () => M64(ref *p, full.s));
            if (only == "" || only == "M65") Run("M65 s byref zero " + k, () => M65(ref *p));
            if (only == "" || only == "M66") Run("M66 s byref if " + k, () => M66(ref *p, true));
            if (only == "" || only == "M67") Run("M67 s pointer first " + k, () => M67((BigP*)p));
            if (only == "" || only == "M68") Run("M68 first s pointer " + k, () => M68((BigP*)p));
            if (only == "" || only == "M69") Run("M69 s pointer i " + k, () => M69((BigP*)p));
            if (only == "" || only == "M70") Run("M70 s pointer store " + k, () => M70((BigP*)p, full.s));
            if (only == "" || only == "M71") Run("M71 s pointer zero " + k, () => M71((BigP*)p));
            if (only == "" || only == "M72") Run("M72 s pointer if " + k, () => M72((BigP*)p, true));
            if (only == "" || only == "M73") Run("M73 t type " + k, () => M73(c));
            if (only == "" || only == "M74") Run("M74 t virt " + k, () => M74(c));
            if (only == "" || only == "M75") Run("M75 t cast " + k, () => M75(c));
            if (only == "" || only == "M76") Run("M76 t lock " + k, () => M76(c));
            if (only == "" || only == "M77") Run("M77 t nn " + k, () => M77(c));
            if (only == "" || only == "M78") Run("M78 t i " + k, () => M78(c));
            if (only == "" || only == "M79") Run("M79 t s " + k, () => M79(c));
            if (only == "" || only == "M80") Run("M80 t q " + k, () => M80(c));
            if (only == "" || only == "M81") Run("M81 t u " + k, () => M81(c));
            if (only == "" || only == "M82") Run("M82 t m " + k, () => M82(c));
            if (only == "" || only == "M83") Run("M83 t g " + k, () => M83(c));
            if (only == "" || only == "M84") Run("M84 t b " + k, () => M84(c));
            if (only == "" || only == "M85") Run("M85 t d " + k, () => M85(c));
            if (only == "" || only == "M86") Run("M86 t o " + k, () => M86(c));
            if (only == "" || only == "M87") Run("M87 t v " + k, () => M87(c));
            if (only == "" || only == "M88") Run("M88 t n " + k, () => M88(c));
            if (only == "" || only == "M89") Run("M89 t if " + k, () => M89(c, true));
            if (only == "" || only == "M90") Run("M90 t loop " + k, () => M90(c, 3));
            if (only == "" || only == "M91") Run("M91 t array " + k, () => M91(c, new S9[2]));
            if (only == "" || only == "M92") Run("M92 t try " + k, () => M92(c));
            if (only == "" || only == "M93") Run("M93 t store " + k, () => M93(c));
            if (only == "" || only == "M94") Run("M94 t copy to " + k, () => M94(c, full));
            if (only == "" || only == "M95") Run("M95 t copy from " + k, () => M95(c, full));
            if (only == "" || only == "M96") Run("M96 t ref " + k, () => M96(c));
            if (only == "" || only == "M97") Run("M97 t part of ref " + k, () => M97(c));
            if (only == "" || only == "M98") Run("M98 t byref first " + k, () => M98(ref *p));
            if (only == "" || only == "M99") Run("M99 first t byref " + k, () => M99(ref *p));
            if (only == "" || only == "M100") Run("M100 t byref i " + k, () => M100(ref *p));
            if (only == "" || only == "M101") Run("M101 t byref store " + k, () => M101(ref *p, full.t));
            if (only == "" || only == "M102") Run("M102 t byref zero " + k, () => M102(ref *p));
            if (only == "" || only == "M103") Run("M103 t byref if " + k, () => M103(ref *p, true));
            if (only == "" || only == "M104") Run("M104 t pointer first " + k, () => M104((BigP*)p));
            if (only == "" || only == "M105") Run("M105 first t pointer " + k, () => M105((BigP*)p));
            if (only == "" || only == "M106") Run("M106 t pointer i " + k, () => M106((BigP*)p));
            if (only == "" || only == "M107") Run("M107 t pointer store " + k, () => M107((BigP*)p, full.t));
            if (only == "" || only == "M108") Run("M108 t pointer zero " + k, () => M108((BigP*)p));
            if (only == "" || only == "M109") Run("M109 t pointer if " + k, () => M109((BigP*)p, true));
            if (only == "" || only == "M110") Run("M110 q type " + k, () => M110(c));
            if (only == "" || only == "M111") Run("M111 q virt " + k, () => M111(c));
            if (only == "" || only == "M112") Run("M112 q cast " + k, () => M112(c));
            if (only == "" || only == "M113") Run("M113 q lock " + k, () => M113(c));
            if (only == "" || only == "M114") Run("M114 q nn " + k, () => M114(c));
            if (only == "" || only == "M115") Run("M115 q i " + k, () => M115(c));
            if (only == "" || only == "M116") Run("M116 q s " + k, () => M116(c));
            if (only == "" || only == "M117") Run("M117 q t " + k, () => M117(c));
            if (only == "" || only == "M118") Run("M118 q u " + k, () => M118(c));
            if (only == "" || only == "M119") Run("M119 q m " + k, () => M119(c));
            if (only == "" || only == "M120") Run("M120 q g " + k, () => M120(c));
            if (only == "" || only == "M121") Run("M121 q b " + k, () => M121(c));
            if (only == "" || only == "M122") Run("M122 q d " + k, () => M122(c));
            if (only == "" || only == "M123") Run("M123 q o " + k, () => M123(c));
            if (only == "" || only == "M124") Run("M124 q v " + k, () => M124(c));
            if (only == "" || only == "M125") Run("M125 q n " + k, () => M125(c));
            if (only == "" || only == "M126") Run("M126 q if " + k, () => M126(c, true));
            if (only == "" || only == "M127") Run("M127 q loop " + k, () => M127(c, 3));
            if (only == "" || only == "M128") Run("M128 q array " + k, () => M128(c, new S9[2]));
            if (only == "" || only == "M129") Run("M129 q try " + k, () => M129(c));
            if (only == "" || only == "M130") Run("M130 q store " + k, () => M130(c));
            if (only == "" || only == "M131") Run("M131 q copy to " + k, () => M131(c, full));
            if (only == "" || only == "M132") Run("M132 q copy from " + k, () => M132(c, full));
            if (only == "" || only == "M133") Run("M133 q ref " + k, () => M133(c));
            if (only == "" || only == "M134") Run("M134 q part of ref " + k, () => M134(c));
            if (only == "" || only == "M135") Run("M135 q byref first " + k, () => M135(ref *p));
            if (only == "" || only == "M136") Run("M136 first q byref " + k, () => M136(ref *p));
            if (only == "" || only == "M137") Run("M137 q byref i " + k, () => M137(ref *p));
            if (only == "" || only == "M138") Run("M138 q byref store " + k, () => M138(ref *p, full.q));
            if (only == "" || only == "M139") Run("M139 q byref zero " + k, () => M139(ref *p));
            if (only == "" || only == "M140") Run("M140 q byref if " + k, () => M140(ref *p, true));
            if (only == "" || only == "M141") Run("M141 q pointer first " + k, () => M141((BigP*)p));
            if (only == "" || only == "M142") Run("M142 first q pointer " + k, () => M142((BigP*)p));
            if (only == "" || only == "M143") Run("M143 q pointer i " + k, () => M143((BigP*)p));
            if (only == "" || only == "M144") Run("M144 q pointer store " + k, () => M144((BigP*)p, full.q));
            if (only == "" || only == "M145") Run("M145 q pointer zero " + k, () => M145((BigP*)p));
            if (only == "" || only == "M146") Run("M146 q pointer if " + k, () => M146((BigP*)p, true));
            if (only == "" || only == "M147") Run("M147 u type " + k, () => M147(c));
            if (only == "" || only == "M148") Run("M148 u virt " + k, () => M148(c));
            if (only == "" || only == "M149") Run("M149 u cast " + k, () => M149(c));
            if (only == "" || only == "M150") Run("M150 u lock " + k, () => M150(c));
            if (only == "" || only == "M151") Run("M151 u nn " + k, () => M151(c));
            if (only == "" || only == "M152") Run("M152 u i " + k, () => M152(c));
            if (only == "" || only == "M153") Run("M153 u s " + k, () => M153(c));
            if (only == "" || only == "M154") Run("M154 u t " + k, () => M154(c));
            if (only == "" || only == "M155") Run("M155 u q " + k, () => M155(c));
            if (only == "" || only == "M156") Run("M156 u m " + k, () => M156(c));
            if (only == "" || only == "M157") Run("M157 u g " + k, () => M157(c));
            if (only == "" || only == "M158") Run("M158 u b " + k, () => M158(c));
            if (only == "" || only == "M159") Run("M159 u d " + k, () => M159(c));
            if (only == "" || only == "M160") Run("M160 u o " + k, () => M160(c));
            if (only == "" || only == "M161") Run("M161 u v " + k, () => M161(c));
            if (only == "" || only == "M162") Run("M162 u n " + k, () => M162(c));
            if (only == "" || only == "M163") Run("M163 u if " + k, () => M163(c, true));
            if (only == "" || only == "M164") Run("M164 u loop " + k, () => M164(c, 3));
            if (only == "" || only == "M165") Run("M165 u array " + k, () => M165(c, new S9[2]));
            if (only == "" || only == "M166") Run("M166 u try " + k, () => M166(c));
            if (only == "" || only == "M167") Run("M167 u store " + k, () => M167(c));
            if (only == "" || only == "M168") Run("M168 u copy to " + k, () => M168(c, full));
            if (only == "" || only == "M169") Run("M169 u copy from " + k, () => M169(c, full));
            if (only == "" || only == "M170") Run("M170 u ref " + k, () => M170(c));
            if (only == "" || only == "M171") Run("M171 u part of ref " + k, () => M171(c));
            if (only == "" || only == "M172") Run("M172 u byref first " + k, () => M172(ref *p));
            if (only == "" || only == "M173") Run("M173 first u byref " + k, () => M173(ref *p));
            if (only == "" || only == "M174") Run("M174 u byref i " + k, () => M174(ref *p));
            if (only == "" || only == "M175") Run("M175 u byref store " + k, () => M175(ref *p, full.u));
            if (only == "" || only == "M176") Run("M176 u byref zero " + k, () => M176(ref *p));
            if (only == "" || only == "M177") Run("M177 u byref if " + k, () => M177(ref *p, true));
            if (only == "" || only == "M178") Run("M178 m type " + k, () => M178(c));
            if (only == "" || only == "M179") Run("M179 m virt " + k, () => M179(c));
            if (only == "" || only == "M180") Run("M180 m cast " + k, () => M180(c));
            if (only == "" || only == "M181") Run("M181 m lock " + k, () => M181(c));
            if (only == "" || only == "M182") Run("M182 m nn " + k, () => M182(c));
            if (only == "" || only == "M183") Run("M183 m i " + k, () => M183(c));
            if (only == "" || only == "M184") Run("M184 m s " + k, () => M184(c));
            if (only == "" || only == "M185") Run("M185 m t " + k, () => M185(c));
            if (only == "" || only == "M186") Run("M186 m q " + k, () => M186(c));
            if (only == "" || only == "M187") Run("M187 m u " + k, () => M187(c));
            if (only == "" || only == "M188") Run("M188 m g " + k, () => M188(c));
            if (only == "" || only == "M189") Run("M189 m b " + k, () => M189(c));
            if (only == "" || only == "M190") Run("M190 m d " + k, () => M190(c));
            if (only == "" || only == "M191") Run("M191 m o " + k, () => M191(c));
            if (only == "" || only == "M192") Run("M192 m v " + k, () => M192(c));
            if (only == "" || only == "M193") Run("M193 m n " + k, () => M193(c));
            if (only == "" || only == "M194") Run("M194 m if " + k, () => M194(c, true));
            if (only == "" || only == "M195") Run("M195 m loop " + k, () => M195(c, 3));
            if (only == "" || only == "M196") Run("M196 m array " + k, () => M196(c, new S9[2]));
            if (only == "" || only == "M197") Run("M197 m try " + k, () => M197(c));
            if (only == "" || only == "M198") Run("M198 m store " + k, () => M198(c));
            if (only == "" || only == "M199") Run("M199 m copy to " + k, () => M199(c, full));
            if (only == "" || only == "M200") Run("M200 m copy from " + k, () => M200(c, full));
            if (only == "" || only == "M201") Run("M201 m ref " + k, () => M201(c));
            if (only == "" || only == "M202") Run("M202 m byref first " + k, () => M202(ref *p));
            if (only == "" || only == "M203") Run("M203 first m byref " + k, () => M203(ref *p));
            if (only == "" || only == "M204") Run("M204 m byref i " + k, () => M204(ref *p));
            if (only == "" || only == "M205") Run("M205 m byref store " + k, () => M205(ref *p, full.m));
            if (only == "" || only == "M206") Run("M206 m byref zero " + k, () => M206(ref *p));
            if (only == "" || only == "M207") Run("M207 m byref if " + k, () => M207(ref *p, true));
            if (only == "" || only == "M208") Run("M208 m pointer first " + k, () => M208((BigP*)p));
            if (only == "" || only == "M209") Run("M209 first m pointer " + k, () => M209((BigP*)p));
            if (only == "" || only == "M210") Run("M210 m pointer i " + k, () => M210((BigP*)p));
            if (only == "" || only == "M211") Run("M211 m pointer store " + k, () => M211((BigP*)p, full.m));
            if (only == "" || only == "M212") Run("M212 m pointer zero " + k, () => M212((BigP*)p));
            if (only == "" || only == "M213") Run("M213 m pointer if " + k, () => M213((BigP*)p, true));
            if (only == "" || only == "M214") Run("M214 g type " + k, () => M214(c));
            if (only == "" || only == "M215") Run("M215 g virt " + k, () => M215(c));
            if (only == "" || only == "M216") Run("M216 g cast " + k, () => M216(c));
            if (only == "" || only == "M217") Run("M217 g lock " + k, () => M217(c));
            if (only == "" || only == "M218") Run("M218 g nn " + k, () => M218(c));
            if (only == "" || only == "M219") Run("M219 g i " + k, () => M219(c));
            if (only == "" || only == "M220") Run("M220 g s " + k, () => M220(c));
            if (only == "" || only == "M221") Run("M221 g t " + k, () => M221(c));
            if (only == "" || only == "M222") Run("M222 g q " + k, () => M222(c));
            if (only == "" || only == "M223") Run("M223 g u " + k, () => M223(c));
            if (only == "" || only == "M224") Run("M224 g m " + k, () => M224(c));
            if (only == "" || only == "M225") Run("M225 g b " + k, () => M225(c));
            if (only == "" || only == "M226") Run("M226 g d " + k, () => M226(c));
            if (only == "" || only == "M227") Run("M227 g o " + k, () => M227(c));
            if (only == "" || only == "M228") Run("M228 g v " + k, () => M228(c));
            if (only == "" || only == "M229") Run("M229 g n " + k, () => M229(c));
            if (only == "" || only == "M230") Run("M230 g if " + k, () => M230(c, true));
            if (only == "" || only == "M231") Run("M231 g loop " + k, () => M231(c, 3));
            if (only == "" || only == "M232") Run("M232 g array " + k, () => M232(c, new S9[2]));
            if (only == "" || only == "M233") Run("M233 g try " + k, () => M233(c));
            if (only == "" || only == "M234") Run("M234 g store " + k, () => M234(c));
            if (only == "" || only == "M235") Run("M235 g copy to " + k, () => M235(c, full));
            if (only == "" || only == "M236") Run("M236 g copy from " + k, () => M236(c, full));
            if (only == "" || only == "M237") Run("M237 g ref " + k, () => M237(c));
            if (only == "" || only == "M238") Run("M238 g byref first " + k, () => M238(ref *p));
            if (only == "" || only == "M239") Run("M239 first g byref " + k, () => M239(ref *p));
            if (only == "" || only == "M240") Run("M240 g byref i " + k, () => M240(ref *p));
            if (only == "" || only == "M241") Run("M241 g byref store " + k, () => M241(ref *p, full.g));
            if (only == "" || only == "M242") Run("M242 g byref zero " + k, () => M242(ref *p));
            if (only == "" || only == "M243") Run("M243 g byref if " + k, () => M243(ref *p, true));
            if (only == "" || only == "M244") Run("M244 g pointer first " + k, () => M244((BigP*)p));
            if (only == "" || only == "M245") Run("M245 first g pointer " + k, () => M245((BigP*)p));
            if (only == "" || only == "M246") Run("M246 g pointer i " + k, () => M246((BigP*)p));
            if (only == "" || only == "M247") Run("M247 g pointer store " + k, () => M247((BigP*)p, full.g));
            if (only == "" || only == "M248") Run("M248 g pointer zero " + k, () => M248((BigP*)p));
            if (only == "" || only == "M249") Run("M249 g pointer if " + k, () => M249((BigP*)p, true));
            if (only == "" || only == "M250") Run("M250 b type " + k, () => M250(c));
            if (only == "" || only == "M251") Run("M251 b virt " + k, () => M251(c));
            if (only == "" || only == "M252") Run("M252 b cast " + k, () => M252(c));
            if (only == "" || only == "M253") Run("M253 b lock " + k, () => M253(c));
            if (only == "" || only == "M254") Run("M254 b nn " + k, () => M254(c));
            if (only == "" || only == "M255") Run("M255 b i " + k, () => M255(c));
            if (only == "" || only == "M256") Run("M256 b s " + k, () => M256(c));
            if (only == "" || only == "M257") Run("M257 b t " + k, () => M257(c));
            if (only == "" || only == "M258") Run("M258 b q " + k, () => M258(c));
            if (only == "" || only == "M259") Run("M259 b u " + k, () => M259(c));
            if (only == "" || only == "M260") Run("M260 b m " + k, () => M260(c));
            if (only == "" || only == "M261") Run("M261 b g " + k, () => M261(c));
            if (only == "" || only == "M262") Run("M262 b d " + k, () => M262(c));
            if (only == "" || only == "M263") Run("M263 b o " + k, () => M263(c));
            if (only == "" || only == "M264") Run("M264 b v " + k, () => M264(c));
            if (only == "" || only == "M265") Run("M265 b n " + k, () => M265(c));
            if (only == "" || only == "M266") Run("M266 b if " + k, () => M266(c, true));
            if (only == "" || only == "M267") Run("M267 b loop " + k, () => M267(c, 3));
            if (only == "" || only == "M268") Run("M268 b array " + k, () => M268(c, new S9[2]));
            if (only == "" || only == "M269") Run("M269 b try " + k, () => M269(c));
            if (only == "" || only == "M270") Run("M270 b store " + k, () => M270(c));
            if (only == "" || only == "M271") Run("M271 b copy to " + k, () => M271(c, full));
            if (only == "" || only == "M272") Run("M272 b copy from " + k, () => M272(c, full));
            if (only == "" || only == "M273") Run("M273 b ref " + k, () => M273(c));
            if (only == "" || only == "M274") Run("M274 b byref first " + k, () => M274(ref *p));
            if (only == "" || only == "M275") Run("M275 first b byref " + k, () => M275(ref *p));
            if (only == "" || only == "M276") Run("M276 b byref i " + k, () => M276(ref *p));
            if (only == "" || only == "M277") Run("M277 b byref store " + k, () => M277(ref *p, full.b));
            if (only == "" || only == "M278") Run("M278 b byref zero " + k, () => M278(ref *p));
            if (only == "" || only == "M279") Run("M279 b byref if " + k, () => M279(ref *p, true));
            if (only == "" || only == "M280") Run("M280 b pointer first " + k, () => M280((BigP*)p));
            if (only == "" || only == "M281") Run("M281 first b pointer " + k, () => M281((BigP*)p));
            if (only == "" || only == "M282") Run("M282 b pointer i " + k, () => M282((BigP*)p));
            if (only == "" || only == "M283") Run("M283 b pointer store " + k, () => M283((BigP*)p, full.b));
            if (only == "" || only == "M284") Run("M284 b pointer zero " + k, () => M284((BigP*)p));
            if (only == "" || only == "M285") Run("M285 b pointer if " + k, () => M285((BigP*)p, true));
            if (only == "" || only == "M286") Run("M286 d type " + k, () => M286(c));
            if (only == "" || only == "M287") Run("M287 d virt " + k, () => M287(c));
            if (only == "" || only == "M288") Run("M288 d cast " + k, () => M288(c));
            if (only == "" || only == "M289") Run("M289 d lock " + k, () => M289(c));
            if (only == "" || only == "M290") Run("M290 d nn " + k, () => M290(c));
            if (only == "" || only == "M291") Run("M291 d i " + k, () => M291(c));
            if (only == "" || only == "M292") Run("M292 d s " + k, () => M292(c));
            if (only == "" || only == "M293") Run("M293 d t " + k, () => M293(c));
            if (only == "" || only == "M294") Run("M294 d q " + k, () => M294(c));
            if (only == "" || only == "M295") Run("M295 d u " + k, () => M295(c));
            if (only == "" || only == "M296") Run("M296 d m " + k, () => M296(c));
            if (only == "" || only == "M297") Run("M297 d g " + k, () => M297(c));
            if (only == "" || only == "M298") Run("M298 d b " + k, () => M298(c));
            if (only == "" || only == "M299") Run("M299 d o " + k, () => M299(c));
            if (only == "" || only == "M300") Run("M300 d v " + k, () => M300(c));
            if (only == "" || only == "M301") Run("M301 d n " + k, () => M301(c));
            if (only == "" || only == "M302") Run("M302 d if " + k, () => M302(c, true));
            if (only == "" || only == "M303") Run("M303 d loop " + k, () => M303(c, 3));
            if (only == "" || only == "M304") Run("M304 d array " + k, () => M304(c, new S9[2]));
            if (only == "" || only == "M305") Run("M305 d try " + k, () => M305(c));
            if (only == "" || only == "M306") Run("M306 d store " + k, () => M306(c));
            if (only == "" || only == "M307") Run("M307 d copy to " + k, () => M307(c, full));
            if (only == "" || only == "M308") Run("M308 d copy from " + k, () => M308(c, full));
            if (only == "" || only == "M309") Run("M309 d ref " + k, () => M309(c));
            if (only == "" || only == "M310") Run("M310 d byref first " + k, () => M310(ref *p));
            if (only == "" || only == "M311") Run("M311 first d byref " + k, () => M311(ref *p));
            if (only == "" || only == "M312") Run("M312 d byref i " + k, () => M312(ref *p));
            if (only == "" || only == "M313") Run("M313 d byref store " + k, () => M313(ref *p, full.d));
            if (only == "" || only == "M314") Run("M314 d byref zero " + k, () => M314(ref *p));
            if (only == "" || only == "M315") Run("M315 d byref if " + k, () => M315(ref *p, true));
            if (only == "" || only == "M316") Run("M316 d pointer first " + k, () => M316((BigP*)p));
            if (only == "" || only == "M317") Run("M317 first d pointer " + k, () => M317((BigP*)p));
            if (only == "" || only == "M318") Run("M318 d pointer i " + k, () => M318((BigP*)p));
            if (only == "" || only == "M319") Run("M319 d pointer store " + k, () => M319((BigP*)p, full.d));
            if (only == "" || only == "M320") Run("M320 d pointer zero " + k, () => M320((BigP*)p));
            if (only == "" || only == "M321") Run("M321 d pointer if " + k, () => M321((BigP*)p, true));
            if (only == "" || only == "M322") Run("M322 o type " + k, () => M322(c));
            if (only == "" || only == "M323") Run("M323 o virt " + k, () => M323(c));
            if (only == "" || only == "M324") Run("M324 o cast " + k, () => M324(c));
            if (only == "" || only == "M325") Run("M325 o lock " + k, () => M325(c));
            if (only == "" || only == "M326") Run("M326 o nn " + k, () => M326(c));
            if (only == "" || only == "M327") Run("M327 o i " + k, () => M327(c));
            if (only == "" || only == "M328") Run("M328 o s " + k, () => M328(c));
            if (only == "" || only == "M329") Run("M329 o t " + k, () => M329(c));
            if (only == "" || only == "M330") Run("M330 o q " + k, () => M330(c));
            if (only == "" || only == "M331") Run("M331 o u " + k, () => M331(c));
            if (only == "" || only == "M332") Run("M332 o m " + k, () => M332(c));
            if (only == "" || only == "M333") Run("M333 o g " + k, () => M333(c));
            if (only == "" || only == "M334") Run("M334 o b " + k, () => M334(c));
            if (only == "" || only == "M335") Run("M335 o d " + k, () => M335(c));
            if (only == "" || only == "M336") Run("M336 o v " + k, () => M336(c));
            if (only == "" || only == "M337") Run("M337 o n " + k, () => M337(c));
            if (only == "" || only == "M338") Run("M338 o if " + k, () => M338(c, true));
            if (only == "" || only == "M339") Run("M339 o loop " + k, () => M339(c, 3));
            if (only == "" || only == "M340") Run("M340 o array " + k, () => M340(c, new S9[2]));
            if (only == "" || only == "M341") Run("M341 o try " + k, () => M341(c));
            if (only == "" || only == "M342") Run("M342 o store " + k, () => M342(c));
            if (only == "" || only == "M343") Run("M343 o copy to " + k, () => M343(c, full));
            if (only == "" || only == "M344") Run("M344 o copy from " + k, () => M344(c, full));
            if (only == "" || only == "M345") Run("M345 o ref " + k, () => M345(c));
            if (only == "" || only == "M346") Run("M346 o byref first " + k, () => M346(ref *p));
            if (only == "" || only == "M347") Run("M347 first o byref " + k, () => M347(ref *p));
            if (only == "" || only == "M348") Run("M348 o byref i " + k, () => M348(ref *p));
            if (only == "" || only == "M349") Run("M349 o byref store " + k, () => M349(ref *p, full.o));
            if (only == "" || only == "M350") Run("M350 o byref zero " + k, () => M350(ref *p));
            if (only == "" || only == "M351") Run("M351 o byref if " + k, () => M351(ref *p, true));
            if (only == "" || only == "M352") Run("M352 v type " + k, () => M352(c));
            if (only == "" || only == "M353") Run("M353 v virt " + k, () => M353(c));
            if (only == "" || only == "M354") Run("M354 v cast " + k, () => M354(c));
            if (only == "" || only == "M355") Run("M355 v lock " + k, () => M355(c));
            if (only == "" || only == "M356") Run("M356 v nn " + k, () => M356(c));
            if (only == "" || only == "M357") Run("M357 v i " + k, () => M357(c));
            if (only == "" || only == "M358") Run("M358 v s " + k, () => M358(c));
            if (only == "" || only == "M359") Run("M359 v t " + k, () => M359(c));
            if (only == "" || only == "M360") Run("M360 v q " + k, () => M360(c));
            if (only == "" || only == "M361") Run("M361 v u " + k, () => M361(c));
            if (only == "" || only == "M362") Run("M362 v m " + k, () => M362(c));
            if (only == "" || only == "M363") Run("M363 v g " + k, () => M363(c));
            if (only == "" || only == "M364") Run("M364 v b " + k, () => M364(c));
            if (only == "" || only == "M365") Run("M365 v d " + k, () => M365(c));
            if (only == "" || only == "M366") Run("M366 v o " + k, () => M366(c));
            if (only == "" || only == "M367") Run("M367 v n " + k, () => M367(c));
            if (only == "" || only == "M368") Run("M368 v if " + k, () => M368(c, true));
            if (only == "" || only == "M369") Run("M369 v loop " + k, () => M369(c, 3));
            if (only == "" || only == "M370") Run("M370 v array " + k, () => M370(c, new S9[2]));
            if (only == "" || only == "M371") Run("M371 v try " + k, () => M371(c));
            if (only == "" || only == "M372") Run("M372 v store " + k, () => M372(c));
            if (only == "" || only == "M373") Run("M373 v copy to " + k, () => M373(c, full));
            if (only == "" || only == "M374") Run("M374 v copy from " + k, () => M374(c, full));
            if (only == "" || only == "M375") Run("M375 v ref " + k, () => M375(c));
            if (only == "" || only == "M376") Run("M376 v part of ref " + k, () => M376(c));
            if (only == "" || only == "M377") Run("M377 v byref first " + k, () => M377(ref *p));
            if (only == "" || only == "M378") Run("M378 first v byref " + k, () => M378(ref *p));
            if (only == "" || only == "M379") Run("M379 v byref i " + k, () => M379(ref *p));
            if (only == "" || only == "M380") Run("M380 v byref store " + k, () => M380(ref *p, full.v));
            if (only == "" || only == "M381") Run("M381 v byref zero " + k, () => M381(ref *p));
            if (only == "" || only == "M382") Run("M382 v byref if " + k, () => M382(ref *p, true));
            if (only == "" || only == "M383") Run("M383 v pointer first " + k, () => M383((BigP*)p));
            if (only == "" || only == "M384") Run("M384 first v pointer " + k, () => M384((BigP*)p));
            if (only == "" || only == "M385") Run("M385 v pointer i " + k, () => M385((BigP*)p));
            if (only == "" || only == "M386") Run("M386 v pointer store " + k, () => M386((BigP*)p, full.v));
            if (only == "" || only == "M387") Run("M387 v pointer zero " + k, () => M387((BigP*)p));
            if (only == "" || only == "M388") Run("M388 v pointer if " + k, () => M388((BigP*)p, true));
            if (only == "" || only == "M389") Run("M389 n type " + k, () => M389(c));
            if (only == "" || only == "M390") Run("M390 n virt " + k, () => M390(c));
            if (only == "" || only == "M391") Run("M391 n cast " + k, () => M391(c));
            if (only == "" || only == "M392") Run("M392 n lock " + k, () => M392(c));
            if (only == "" || only == "M393") Run("M393 n nn " + k, () => M393(c));
            if (only == "" || only == "M394") Run("M394 n i " + k, () => M394(c));
            if (only == "" || only == "M395") Run("M395 n s " + k, () => M395(c));
            if (only == "" || only == "M396") Run("M396 n t " + k, () => M396(c));
            if (only == "" || only == "M397") Run("M397 n q " + k, () => M397(c));
            if (only == "" || only == "M398") Run("M398 n u " + k, () => M398(c));
            if (only == "" || only == "M399") Run("M399 n m " + k, () => M399(c));
            if (only == "" || only == "M400") Run("M400 n g " + k, () => M400(c));
            if (only == "" || only == "M401") Run("M401 n b " + k, () => M401(c));
            if (only == "" || only == "M402") Run("M402 n d " + k, () => M402(c));
            if (only == "" || only == "M403") Run("M403 n o " + k, () => M403(c));
            if (only == "" || only == "M404") Run("M404 n v " + k, () => M404(c));
            if (only == "" || only == "M405") Run("M405 n if " + k, () => M405(c, true));
            if (only == "" || only == "M406") Run("M406 n loop " + k, () => M406(c, 3));
            if (only == "" || only == "M407") Run("M407 n array " + k, () => M407(c, new S9[2]));
            if (only == "" || only == "M408") Run("M408 n try " + k, () => M408(c));
            if (only == "" || only == "M409") Run("M409 n store " + k, () => M409(c));
            if (only == "" || only == "M410") Run("M410 n copy to " + k, () => M410(c, full));
            if (only == "" || only == "M411") Run("M411 n copy from " + k, () => M411(c, full));
            if (only == "" || only == "M412") Run("M412 n ref " + k, () => M412(c));
            if (only == "" || only == "M413") Run("M413 n part of ref " + k, () => M413(c));
            if (only == "" || only == "M414") Run("M414 n byref first " + k, () => M414(ref *p));
            if (only == "" || only == "M415") Run("M415 first n byref " + k, () => M415(ref *p));
            if (only == "" || only == "M416") Run("M416 n byref i " + k, () => M416(ref *p));
            if (only == "" || only == "M417") Run("M417 n byref store " + k, () => M417(ref *p, full.n));
            if (only == "" || only == "M418") Run("M418 n byref zero " + k, () => M418(ref *p));
            if (only == "" || only == "M419") Run("M419 n byref if " + k, () => M419(ref *p, true));
        } Console.WriteLine("end"); return 100; } }
