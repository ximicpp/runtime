using System; using System.Runtime.CompilerServices; using M = System.Runtime.CompilerServices.MethodImplAttribute;
unsafe class P { struct W { public byte b; public double d; } struct S { public int i; public long l; public object o; public W w; } struct Big { fixed byte q[70000]; public int tail; } struct P2 { public int a, b; public long c; } class G<T> { public T a, b; } class H { public int k; }
 class C { public First first; public int i; public long l; public byte b; public sbyte sb; public short sh; public ushort us; public float f; public double d; public object o; public string s; public bool z; public char ch; public S v; public Big big; public volatile int vi; public volatile object vo; public C c; } struct First { public int i; public object o; }
 static C N; static C R = new C(); static H h = new H();
[M(MethodImplOptions.NoInlining)] static long M0(C n) { return (long)(n.i); }
[M(MethodImplOptions.NoInlining)] static long M1(C n, int x, H h) { h.k = 5; n.i = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M2(C n, H h) { h.k = 1; n.i++; h.k = 2; return h.k; }
[M(MethodImplOptions.NoInlining)] static long M3(ref C r, H h) { h.k = 3; return (long)(r.i) + h.k; }
[M(MethodImplOptions.NoInlining)] static long M4(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; long s = (long)(w.i); h.k++; return s + (long)(w.i); }
[M(MethodImplOptions.NoInlining)] static long M5(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.i); } return s; }
[M(MethodImplOptions.NoInlining)] static long M6(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.i); } return s; }
[M(MethodImplOptions.NoInlining)] static long M7(C n, H h) { C t = n; h.k = 9; if (t != null) return (long)(t.i); h.k = 10; return (long)(n.i); }
[M(MethodImplOptions.NoInlining)] static long M8(C n, H h) { return h.k + (long)(n.c.i); }
[M(MethodImplOptions.NoInlining)] static long M9(C n) { return (long)(n.l); }
[M(MethodImplOptions.NoInlining)] static long M10(C n, long x, H h) { h.k = 5; n.l = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M11(C n, H h) { h.k = 1; n.l++; h.k = 2; return h.k; }
[M(MethodImplOptions.NoInlining)] static long M12(ref C r, H h) { h.k = 3; return (long)(r.l) + h.k; }
[M(MethodImplOptions.NoInlining)] static long M13(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; long s = (long)(w.l); h.k++; return s + (long)(w.l); }
[M(MethodImplOptions.NoInlining)] static long M14(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.l); } return s; }
[M(MethodImplOptions.NoInlining)] static long M15(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.l); } return s; }
[M(MethodImplOptions.NoInlining)] static long M16(C n, H h) { C t = n; h.k = 9; if (t != null) return (long)(t.l); h.k = 10; return (long)(n.l); }
[M(MethodImplOptions.NoInlining)] static long M17(C n, H h) { return h.k + (long)(n.c.l); }
[M(MethodImplOptions.NoInlining)] static long M18(C n) { return (long)(n.b); }
[M(MethodImplOptions.NoInlining)] static long M19(C n, byte x, H h) { h.k = 5; n.b = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M20(C n, H h) { h.k = 1; n.b++; h.k = 2; return h.k; }
[M(MethodImplOptions.NoInlining)] static long M21(ref C r, H h) { h.k = 3; return (long)(r.b) + h.k; }
[M(MethodImplOptions.NoInlining)] static long M22(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; long s = (long)(w.b); h.k++; return s + (long)(w.b); }
[M(MethodImplOptions.NoInlining)] static long M23(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.b); } return s; }
[M(MethodImplOptions.NoInlining)] static long M24(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.b); } return s; }
[M(MethodImplOptions.NoInlining)] static long M25(C n, H h) { C t = n; h.k = 9; if (t != null) return (long)(t.b); h.k = 10; return (long)(n.b); }
[M(MethodImplOptions.NoInlining)] static long M26(C n, H h) { return h.k + (long)(n.c.b); }
[M(MethodImplOptions.NoInlining)] static long M27(C n) { return (long)(n.sb); }
[M(MethodImplOptions.NoInlining)] static long M28(C n, sbyte x, H h) { h.k = 5; n.sb = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M29(C n, H h) { h.k = 1; n.sb++; h.k = 2; return h.k; }
[M(MethodImplOptions.NoInlining)] static long M30(ref C r, H h) { h.k = 3; return (long)(r.sb) + h.k; }
[M(MethodImplOptions.NoInlining)] static long M31(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; long s = (long)(w.sb); h.k++; return s + (long)(w.sb); }
[M(MethodImplOptions.NoInlining)] static long M32(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.sb); } return s; }
[M(MethodImplOptions.NoInlining)] static long M33(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.sb); } return s; }
[M(MethodImplOptions.NoInlining)] static long M34(C n, H h) { C t = n; h.k = 9; if (t != null) return (long)(t.sb); h.k = 10; return (long)(n.sb); }
[M(MethodImplOptions.NoInlining)] static long M35(C n, H h) { return h.k + (long)(n.c.sb); }
[M(MethodImplOptions.NoInlining)] static long M36(C n) { return (long)(n.sh); }
[M(MethodImplOptions.NoInlining)] static long M37(C n, short x, H h) { h.k = 5; n.sh = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M38(C n, H h) { h.k = 1; n.sh++; h.k = 2; return h.k; }
[M(MethodImplOptions.NoInlining)] static long M39(ref C r, H h) { h.k = 3; return (long)(r.sh) + h.k; }
[M(MethodImplOptions.NoInlining)] static long M40(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; long s = (long)(w.sh); h.k++; return s + (long)(w.sh); }
[M(MethodImplOptions.NoInlining)] static long M41(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.sh); } return s; }
[M(MethodImplOptions.NoInlining)] static long M42(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.sh); } return s; }
[M(MethodImplOptions.NoInlining)] static long M43(C n, H h) { C t = n; h.k = 9; if (t != null) return (long)(t.sh); h.k = 10; return (long)(n.sh); }
[M(MethodImplOptions.NoInlining)] static long M44(C n, H h) { return h.k + (long)(n.c.sh); }
[M(MethodImplOptions.NoInlining)] static long M45(C n) { return (long)(n.us); }
[M(MethodImplOptions.NoInlining)] static long M46(C n, ushort x, H h) { h.k = 5; n.us = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M47(C n, H h) { h.k = 1; n.us++; h.k = 2; return h.k; }
[M(MethodImplOptions.NoInlining)] static long M48(ref C r, H h) { h.k = 3; return (long)(r.us) + h.k; }
[M(MethodImplOptions.NoInlining)] static long M49(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; long s = (long)(w.us); h.k++; return s + (long)(w.us); }
[M(MethodImplOptions.NoInlining)] static long M50(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.us); } return s; }
[M(MethodImplOptions.NoInlining)] static long M51(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.us); } return s; }
[M(MethodImplOptions.NoInlining)] static long M52(C n, H h) { C t = n; h.k = 9; if (t != null) return (long)(t.us); h.k = 10; return (long)(n.us); }
[M(MethodImplOptions.NoInlining)] static long M53(C n, H h) { return h.k + (long)(n.c.us); }
[M(MethodImplOptions.NoInlining)] static long M54(C n) { return (long)(n.f); }
[M(MethodImplOptions.NoInlining)] static long M55(C n, float x, H h) { h.k = 5; n.f = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M56(C n, H h) { h.k = 1; n.f++; h.k = 2; return h.k; }
[M(MethodImplOptions.NoInlining)] static long M57(ref C r, H h) { h.k = 3; return (long)(r.f) + h.k; }
[M(MethodImplOptions.NoInlining)] static long M58(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; long s = (long)(w.f); h.k++; return s + (long)(w.f); }
[M(MethodImplOptions.NoInlining)] static long M59(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.f); } return s; }
[M(MethodImplOptions.NoInlining)] static long M60(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.f); } return s; }
[M(MethodImplOptions.NoInlining)] static long M61(C n, H h) { C t = n; h.k = 9; if (t != null) return (long)(t.f); h.k = 10; return (long)(n.f); }
[M(MethodImplOptions.NoInlining)] static long M62(C n, H h) { return h.k + (long)(n.c.f); }
[M(MethodImplOptions.NoInlining)] static long M63(C n) { return (long)(n.d); }
[M(MethodImplOptions.NoInlining)] static long M64(C n, double x, H h) { h.k = 5; n.d = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M65(C n, H h) { h.k = 1; n.d++; h.k = 2; return h.k; }
[M(MethodImplOptions.NoInlining)] static long M66(ref C r, H h) { h.k = 3; return (long)(r.d) + h.k; }
[M(MethodImplOptions.NoInlining)] static long M67(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; long s = (long)(w.d); h.k++; return s + (long)(w.d); }
[M(MethodImplOptions.NoInlining)] static long M68(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.d); } return s; }
[M(MethodImplOptions.NoInlining)] static long M69(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.d); } return s; }
[M(MethodImplOptions.NoInlining)] static long M70(C n, H h) { C t = n; h.k = 9; if (t != null) return (long)(t.d); h.k = 10; return (long)(n.d); }
[M(MethodImplOptions.NoInlining)] static long M71(C n, H h) { return h.k + (long)(n.c.d); }
[M(MethodImplOptions.NoInlining)] static long M72(C n) { return n.o == null ? 1 : 2; }
[M(MethodImplOptions.NoInlining)] static long M73(C n, object x, H h) { h.k = 5; n.o = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M74(ref C r, H h) { h.k = 3; return r.o == null ? h.k : 2; }
[M(MethodImplOptions.NoInlining)] static long M75(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; object s = w.o; h.k++; return s == w.o ? 1 : 2; }
[M(MethodImplOptions.NoInlining)] static long M76(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; if (n.o != null) s++; } return s; }
[M(MethodImplOptions.NoInlining)] static long M77(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; if (n.o != null) s++; } return s; }
[M(MethodImplOptions.NoInlining)] static long M78(C n, H h) { C t = n; h.k = 9; if (t != null) return 1; h.k = 10; return n.o == null ? 3 : 4; }
[M(MethodImplOptions.NoInlining)] static long M79(C n, H h) { return n.c.o == null ? 1 : 2; }
[M(MethodImplOptions.NoInlining)] static long M80(C n) { return n.s == null ? 1 : 2; }
[M(MethodImplOptions.NoInlining)] static long M81(C n, string x, H h) { h.k = 5; n.s = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M82(ref C r, H h) { h.k = 3; return r.s == null ? h.k : 2; }
[M(MethodImplOptions.NoInlining)] static long M83(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; object s = w.s; h.k++; return s == w.s ? 1 : 2; }
[M(MethodImplOptions.NoInlining)] static long M84(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; if (n.s != null) s++; } return s; }
[M(MethodImplOptions.NoInlining)] static long M85(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; if (n.s != null) s++; } return s; }
[M(MethodImplOptions.NoInlining)] static long M86(C n, H h) { C t = n; h.k = 9; if (t != null) return 1; h.k = 10; return n.s == null ? 3 : 4; }
[M(MethodImplOptions.NoInlining)] static long M87(C n, H h) { return n.c.s == null ? 1 : 2; }
[M(MethodImplOptions.NoInlining)] static long M88(C n) { return (long)(n.z? 1 : 0); }
[M(MethodImplOptions.NoInlining)] static long M89(C n, bool x, H h) { h.k = 5; n.z = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M90(ref C r, H h) { h.k = 3; return (long)(r.z? 1 : 0) + h.k; }
[M(MethodImplOptions.NoInlining)] static long M91(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; long s = (long)(w.z? 1 : 0); h.k++; return s + (long)(w.z? 1 : 0); }
[M(MethodImplOptions.NoInlining)] static long M92(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.z? 1 : 0); } return s; }
[M(MethodImplOptions.NoInlining)] static long M93(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.z? 1 : 0); } return s; }
[M(MethodImplOptions.NoInlining)] static long M94(C n, H h) { C t = n; h.k = 9; if (t != null) return (long)(t.z? 1 : 0); h.k = 10; return (long)(n.z? 1 : 0); }
[M(MethodImplOptions.NoInlining)] static long M95(C n, H h) { return h.k + (long)(n.c.z? 1 : 0); }
[M(MethodImplOptions.NoInlining)] static long M96(C n) { return (long)(n.ch); }
[M(MethodImplOptions.NoInlining)] static long M97(C n, char x, H h) { h.k = 5; n.ch = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M98(ref C r, H h) { h.k = 3; return (long)(r.ch) + h.k; }
[M(MethodImplOptions.NoInlining)] static long M99(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; long s = (long)(w.ch); h.k++; return s + (long)(w.ch); }
[M(MethodImplOptions.NoInlining)] static long M100(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.ch); } return s; }
[M(MethodImplOptions.NoInlining)] static long M101(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.ch); } return s; }
[M(MethodImplOptions.NoInlining)] static long M102(C n, H h) { C t = n; h.k = 9; if (t != null) return (long)(t.ch); h.k = 10; return (long)(n.ch); }
[M(MethodImplOptions.NoInlining)] static long M103(C n, H h) { return h.k + (long)(n.c.ch); }
[M(MethodImplOptions.NoInlining)] static long M104(C n) { return (long)(n.v.i); }
[M(MethodImplOptions.NoInlining)] static long M105(C n, int x, H h) { h.k = 5; n.v.i = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M106(C n, H h) { h.k = 1; n.v.i++; h.k = 2; return h.k; }
[M(MethodImplOptions.NoInlining)] static long M107(ref C r, H h) { h.k = 3; return (long)(r.v.i) + h.k; }
[M(MethodImplOptions.NoInlining)] static long M108(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; long s = (long)(w.v.i); h.k++; return s + (long)(w.v.i); }
[M(MethodImplOptions.NoInlining)] static long M109(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.v.i); } return s; }
[M(MethodImplOptions.NoInlining)] static long M110(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.v.i); } return s; }
[M(MethodImplOptions.NoInlining)] static long M111(C n, H h) { C t = n; h.k = 9; if (t != null) return (long)(t.v.i); h.k = 10; return (long)(n.v.i); }
[M(MethodImplOptions.NoInlining)] static long M112(C n, H h) { return h.k + (long)(n.c.v.i); }
[M(MethodImplOptions.NoInlining)] static long M113(C n) { return (long)(n.v.l); }
[M(MethodImplOptions.NoInlining)] static long M114(C n, long x, H h) { h.k = 5; n.v.l = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M115(C n, H h) { h.k = 1; n.v.l++; h.k = 2; return h.k; }
[M(MethodImplOptions.NoInlining)] static long M116(ref C r, H h) { h.k = 3; return (long)(r.v.l) + h.k; }
[M(MethodImplOptions.NoInlining)] static long M117(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; long s = (long)(w.v.l); h.k++; return s + (long)(w.v.l); }
[M(MethodImplOptions.NoInlining)] static long M118(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.v.l); } return s; }
[M(MethodImplOptions.NoInlining)] static long M119(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.v.l); } return s; }
[M(MethodImplOptions.NoInlining)] static long M120(C n, H h) { C t = n; h.k = 9; if (t != null) return (long)(t.v.l); h.k = 10; return (long)(n.v.l); }
[M(MethodImplOptions.NoInlining)] static long M121(C n, H h) { return h.k + (long)(n.c.v.l); }
[M(MethodImplOptions.NoInlining)] static long M122(C n) { return n.v.o == null ? 1 : 2; }
[M(MethodImplOptions.NoInlining)] static long M123(C n, object x, H h) { h.k = 5; n.v.o = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M124(ref C r, H h) { h.k = 3; return r.v.o == null ? h.k : 2; }
[M(MethodImplOptions.NoInlining)] static long M125(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; object s = w.v.o; h.k++; return s == w.v.o ? 1 : 2; }
[M(MethodImplOptions.NoInlining)] static long M126(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; if (n.v.o != null) s++; } return s; }
[M(MethodImplOptions.NoInlining)] static long M127(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; if (n.v.o != null) s++; } return s; }
[M(MethodImplOptions.NoInlining)] static long M128(C n, H h) { C t = n; h.k = 9; if (t != null) return 1; h.k = 10; return n.v.o == null ? 3 : 4; }
[M(MethodImplOptions.NoInlining)] static long M129(C n, H h) { return n.c.v.o == null ? 1 : 2; }
[M(MethodImplOptions.NoInlining)] static long M130(C n) { return (long)(n.v.w.b); }
[M(MethodImplOptions.NoInlining)] static long M131(C n, byte x, H h) { h.k = 5; n.v.w.b = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M132(C n, H h) { h.k = 1; n.v.w.b++; h.k = 2; return h.k; }
[M(MethodImplOptions.NoInlining)] static long M133(ref C r, H h) { h.k = 3; return (long)(r.v.w.b) + h.k; }
[M(MethodImplOptions.NoInlining)] static long M134(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; long s = (long)(w.v.w.b); h.k++; return s + (long)(w.v.w.b); }
[M(MethodImplOptions.NoInlining)] static long M135(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.v.w.b); } return s; }
[M(MethodImplOptions.NoInlining)] static long M136(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.v.w.b); } return s; }
[M(MethodImplOptions.NoInlining)] static long M137(C n, H h) { C t = n; h.k = 9; if (t != null) return (long)(t.v.w.b); h.k = 10; return (long)(n.v.w.b); }
[M(MethodImplOptions.NoInlining)] static long M138(C n, H h) { return h.k + (long)(n.c.v.w.b); }
[M(MethodImplOptions.NoInlining)] static long M139(C n) { return (long)(n.v.w.d); }
[M(MethodImplOptions.NoInlining)] static long M140(C n, double x, H h) { h.k = 5; n.v.w.d = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M141(C n, H h) { h.k = 1; n.v.w.d++; h.k = 2; return h.k; }
[M(MethodImplOptions.NoInlining)] static long M142(ref C r, H h) { h.k = 3; return (long)(r.v.w.d) + h.k; }
[M(MethodImplOptions.NoInlining)] static long M143(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; long s = (long)(w.v.w.d); h.k++; return s + (long)(w.v.w.d); }
[M(MethodImplOptions.NoInlining)] static long M144(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.v.w.d); } return s; }
[M(MethodImplOptions.NoInlining)] static long M145(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.v.w.d); } return s; }
[M(MethodImplOptions.NoInlining)] static long M146(C n, H h) { C t = n; h.k = 9; if (t != null) return (long)(t.v.w.d); h.k = 10; return (long)(n.v.w.d); }
[M(MethodImplOptions.NoInlining)] static long M147(C n, H h) { return h.k + (long)(n.c.v.w.d); }
[M(MethodImplOptions.NoInlining)] static long M148(C n) { return (long)(n.big.tail); }
[M(MethodImplOptions.NoInlining)] static long M149(C n, int x, H h) { h.k = 5; n.big.tail = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M150(C n, H h) { h.k = 1; n.big.tail++; h.k = 2; return h.k; }
[M(MethodImplOptions.NoInlining)] static long M151(ref C r, H h) { h.k = 3; return (long)(r.big.tail) + h.k; }
[M(MethodImplOptions.NoInlining)] static long M152(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; long s = (long)(w.big.tail); h.k++; return s + (long)(w.big.tail); }
[M(MethodImplOptions.NoInlining)] static long M153(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.big.tail); } return s; }
[M(MethodImplOptions.NoInlining)] static long M154(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.big.tail); } return s; }
[M(MethodImplOptions.NoInlining)] static long M155(C n, H h) { C t = n; h.k = 9; if (t != null) return (long)(t.big.tail); h.k = 10; return (long)(n.big.tail); }
[M(MethodImplOptions.NoInlining)] static long M156(C n, H h) { return h.k + (long)(n.c.big.tail); }
[M(MethodImplOptions.NoInlining)] static long M157(C n) { return (long)(n.vi); }
[M(MethodImplOptions.NoInlining)] static long M158(C n, int x, H h) { h.k = 5; n.vi = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M159(C n, H h) { h.k = 1; n.vi++; h.k = 2; return h.k; }
[M(MethodImplOptions.NoInlining)] static long M160(ref C r, H h) { h.k = 3; return (long)(r.vi) + h.k; }
[M(MethodImplOptions.NoInlining)] static long M161(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; long s = (long)(w.vi); h.k++; return s + (long)(w.vi); }
[M(MethodImplOptions.NoInlining)] static long M162(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.vi); } return s; }
[M(MethodImplOptions.NoInlining)] static long M163(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.vi); } return s; }
[M(MethodImplOptions.NoInlining)] static long M164(C n, H h) { C t = n; h.k = 9; if (t != null) return (long)(t.vi); h.k = 10; return (long)(n.vi); }
[M(MethodImplOptions.NoInlining)] static long M165(C n, H h) { return h.k + (long)(n.c.vi); }
[M(MethodImplOptions.NoInlining)] static long M166(C n) { return n.vo == null ? 1 : 2; }
[M(MethodImplOptions.NoInlining)] static long M167(C n, object x, H h) { h.k = 5; n.vo = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M168(ref C r, H h) { h.k = 3; return r.vo == null ? h.k : 2; }
[M(MethodImplOptions.NoInlining)] static long M169(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; object s = w.vo; h.k++; return s == w.vo ? 1 : 2; }
[M(MethodImplOptions.NoInlining)] static long M170(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; if (n.vo != null) s++; } return s; }
[M(MethodImplOptions.NoInlining)] static long M171(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; if (n.vo != null) s++; } return s; }
[M(MethodImplOptions.NoInlining)] static long M172(C n, H h) { C t = n; h.k = 9; if (t != null) return 1; h.k = 10; return n.vo == null ? 3 : 4; }
[M(MethodImplOptions.NoInlining)] static long M173(C n, H h) { return n.c.vo == null ? 1 : 2; }
[M(MethodImplOptions.NoInlining)] static long M174(C n) { return (long)(n.first.i); }
[M(MethodImplOptions.NoInlining)] static long M175(C n, int x, H h) { h.k = 5; n.first.i = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M176(C n, H h) { h.k = 1; n.first.i++; h.k = 2; return h.k; }
[M(MethodImplOptions.NoInlining)] static long M177(ref C r, H h) { h.k = 3; return (long)(r.first.i) + h.k; }
[M(MethodImplOptions.NoInlining)] static long M178(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; long s = (long)(w.first.i); h.k++; return s + (long)(w.first.i); }
[M(MethodImplOptions.NoInlining)] static long M179(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.first.i); } return s; }
[M(MethodImplOptions.NoInlining)] static long M180(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; s += (long)(n.first.i); } return s; }
[M(MethodImplOptions.NoInlining)] static long M181(C n, H h) { C t = n; h.k = 9; if (t != null) return (long)(t.first.i); h.k = 10; return (long)(n.first.i); }
[M(MethodImplOptions.NoInlining)] static long M182(C n, H h) { return h.k + (long)(n.c.first.i); }
[M(MethodImplOptions.NoInlining)] static long M183(C n) { return n.first.o == null ? 1 : 2; }
[M(MethodImplOptions.NoInlining)] static long M184(C n, object x, H h) { h.k = 5; n.first.o = x; h.k = 6; return 1; }
[M(MethodImplOptions.NoInlining)] static long M185(ref C r, H h) { h.k = 3; return r.first.o == null ? h.k : 2; }
[M(MethodImplOptions.NoInlining)] static long M186(C n, C q, int k, H h) { C w = k > 3 ? n : q; h.k += k; object s = w.first.o; h.k++; return s == w.first.o ? 1 : 2; }
[M(MethodImplOptions.NoInlining)] static long M187(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; if (n.first.o != null) s++; } return s; }
[M(MethodImplOptions.NoInlining)] static long M188(C n, int k, H h) { long s = 0; for (int i = 0; i < k; i++) { h.k++; if (n.first.o != null) s++; } return s; }
[M(MethodImplOptions.NoInlining)] static long M189(C n, H h) { C t = n; h.k = 9; if (t != null) return 1; h.k = 10; return n.first.o == null ? 3 : 4; }
[M(MethodImplOptions.NoInlining)] static long M190(C n, H h) { return n.c.first.o == null ? 1 : 2; }
[M(MethodImplOptions.NoInlining)] static long M191(int[] a) { return a.Length; }
[M(MethodImplOptions.NoInlining)] static long M192(int[] a, H h) { h.k = 4; long s = 0; for (int i = 0; i < a.Length; i++) s += i; return s; }
[M(MethodImplOptions.NoInlining)] static long M193(int[] a, H h) { h.k = 4; if (h.k == 4 && a.Length == 0) return 5; return a.Length; }
[M(MethodImplOptions.NoInlining)] static long M194(byte[] a) { return a.Length; }
[M(MethodImplOptions.NoInlining)] static long M195(byte[] a, H h) { h.k = 4; long s = 0; for (int i = 0; i < a.Length; i++) s += i; return s; }
[M(MethodImplOptions.NoInlining)] static long M196(byte[] a, H h) { h.k = 4; if (h.k == 4 && a.Length == 0) return 5; return a.Length; }
[M(MethodImplOptions.NoInlining)] static long M197(object[] a) { return a.Length; }
[M(MethodImplOptions.NoInlining)] static long M198(object[] a, H h) { h.k = 4; long s = 0; for (int i = 0; i < a.Length; i++) s += i; return s; }
[M(MethodImplOptions.NoInlining)] static long M199(object[] a, H h) { h.k = 4; if (h.k == 4 && a.Length == 0) return 5; return a.Length; }
[M(MethodImplOptions.NoInlining)] static long M200(S[] a) { return a.Length; }
[M(MethodImplOptions.NoInlining)] static long M201(S[] a, H h) { h.k = 4; long s = 0; for (int i = 0; i < a.Length; i++) s += i; return s; }
[M(MethodImplOptions.NoInlining)] static long M202(S[] a, H h) { h.k = 4; if (h.k == 4 && a.Length == 0) return 5; return a.Length; }
[M(MethodImplOptions.NoInlining)] static long M203(string a) { return a.Length; }
[M(MethodImplOptions.NoInlining)] static long M204(int* p, H h) { h.k = 7; return (long)p[0]; }
[M(MethodImplOptions.NoInlining)] static long M205(int* p, H h) { h.k = 7; p[0] = 3; return 1; }
[M(MethodImplOptions.NoInlining)] static long M206(long* p, H h) { h.k = 7; return (long)p[0]; }
[M(MethodImplOptions.NoInlining)] static long M207(long* p, H h) { h.k = 7; p[0] = 3; return 1; }
[M(MethodImplOptions.NoInlining)] static long M208(byte* p, H h) { h.k = 7; return (long)p[0]; }
[M(MethodImplOptions.NoInlining)] static long M209(byte* p, H h) { h.k = 7; p[0] = 3; return 1; }
[M(MethodImplOptions.NoInlining)] static long M210(float* p, H h) { h.k = 7; return (long)p[0]; }
[M(MethodImplOptions.NoInlining)] static long M211(float* p, H h) { h.k = 7; p[0] = 3; return 1; }
[M(MethodImplOptions.NoInlining)] static long M212(P2* p, H h) { h.k = 7; return p->b; }
[M(MethodImplOptions.NoInlining)] static long M213(P2* p, H h) { h.k = 7; p->c = 4; return p->b; }
[M(MethodImplOptions.NoInlining)] static long M214(G<string> g) { return g.b == null ? 1 : 2; }
[M(MethodImplOptions.NoInlining)] static long M215(G<int> g) { return g.b + g.a; }
static void Main() { System.Environment.ExitCode = 100; int n = 0;
 h.k = 0; try { long x = M0(N); Console.WriteLine("M0 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M0 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M1(N, default, h); Console.WriteLine("M1 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M1 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M2(N, h); Console.WriteLine("M2 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M2 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M3(ref N, h); Console.WriteLine("M3 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M3 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M4(N, R, 4, h); Console.WriteLine("M4 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M4 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M5(N, 3, h); Console.WriteLine("M5 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M5 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M6(N, 0, h); Console.WriteLine("M6 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M6 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M7(N, h); Console.WriteLine("M7 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M7 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M8(R, h); Console.WriteLine("M8 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M8 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M9(N); Console.WriteLine("M9 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M9 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M10(N, default, h); Console.WriteLine("M10 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M10 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M11(N, h); Console.WriteLine("M11 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M11 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M12(ref N, h); Console.WriteLine("M12 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M12 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M13(N, R, 4, h); Console.WriteLine("M13 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M13 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M14(N, 3, h); Console.WriteLine("M14 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M14 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M15(N, 0, h); Console.WriteLine("M15 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M15 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M16(N, h); Console.WriteLine("M16 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M16 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M17(R, h); Console.WriteLine("M17 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M17 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M18(N); Console.WriteLine("M18 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M18 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M19(N, default, h); Console.WriteLine("M19 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M19 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M20(N, h); Console.WriteLine("M20 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M20 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M21(ref N, h); Console.WriteLine("M21 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M21 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M22(N, R, 4, h); Console.WriteLine("M22 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M22 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M23(N, 3, h); Console.WriteLine("M23 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M23 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M24(N, 0, h); Console.WriteLine("M24 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M24 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M25(N, h); Console.WriteLine("M25 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M25 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M26(R, h); Console.WriteLine("M26 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M26 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M27(N); Console.WriteLine("M27 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M27 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M28(N, default, h); Console.WriteLine("M28 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M28 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M29(N, h); Console.WriteLine("M29 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M29 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M30(ref N, h); Console.WriteLine("M30 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M30 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M31(N, R, 4, h); Console.WriteLine("M31 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M31 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M32(N, 3, h); Console.WriteLine("M32 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M32 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M33(N, 0, h); Console.WriteLine("M33 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M33 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M34(N, h); Console.WriteLine("M34 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M34 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M35(R, h); Console.WriteLine("M35 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M35 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M36(N); Console.WriteLine("M36 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M36 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M37(N, default, h); Console.WriteLine("M37 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M37 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M38(N, h); Console.WriteLine("M38 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M38 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M39(ref N, h); Console.WriteLine("M39 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M39 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M40(N, R, 4, h); Console.WriteLine("M40 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M40 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M41(N, 3, h); Console.WriteLine("M41 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M41 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M42(N, 0, h); Console.WriteLine("M42 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M42 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M43(N, h); Console.WriteLine("M43 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M43 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M44(R, h); Console.WriteLine("M44 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M44 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M45(N); Console.WriteLine("M45 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M45 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M46(N, default, h); Console.WriteLine("M46 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M46 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M47(N, h); Console.WriteLine("M47 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M47 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M48(ref N, h); Console.WriteLine("M48 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M48 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M49(N, R, 4, h); Console.WriteLine("M49 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M49 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M50(N, 3, h); Console.WriteLine("M50 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M50 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M51(N, 0, h); Console.WriteLine("M51 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M51 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M52(N, h); Console.WriteLine("M52 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M52 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M53(R, h); Console.WriteLine("M53 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M53 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M54(N); Console.WriteLine("M54 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M54 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M55(N, default, h); Console.WriteLine("M55 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M55 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M56(N, h); Console.WriteLine("M56 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M56 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M57(ref N, h); Console.WriteLine("M57 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M57 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M58(N, R, 4, h); Console.WriteLine("M58 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M58 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M59(N, 3, h); Console.WriteLine("M59 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M59 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M60(N, 0, h); Console.WriteLine("M60 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M60 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M61(N, h); Console.WriteLine("M61 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M61 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M62(R, h); Console.WriteLine("M62 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M62 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M63(N); Console.WriteLine("M63 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M63 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M64(N, default, h); Console.WriteLine("M64 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M64 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M65(N, h); Console.WriteLine("M65 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M65 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M66(ref N, h); Console.WriteLine("M66 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M66 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M67(N, R, 4, h); Console.WriteLine("M67 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M67 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M68(N, 3, h); Console.WriteLine("M68 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M68 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M69(N, 0, h); Console.WriteLine("M69 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M69 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M70(N, h); Console.WriteLine("M70 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M70 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M71(R, h); Console.WriteLine("M71 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M71 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M72(N); Console.WriteLine("M72 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M72 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M73(N, default, h); Console.WriteLine("M73 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M73 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M74(ref N, h); Console.WriteLine("M74 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M74 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M75(N, R, 4, h); Console.WriteLine("M75 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M75 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M76(N, 3, h); Console.WriteLine("M76 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M76 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M77(N, 0, h); Console.WriteLine("M77 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M77 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M78(N, h); Console.WriteLine("M78 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M78 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M79(R, h); Console.WriteLine("M79 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M79 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M80(N); Console.WriteLine("M80 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M80 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M81(N, default, h); Console.WriteLine("M81 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M81 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M82(ref N, h); Console.WriteLine("M82 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M82 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M83(N, R, 4, h); Console.WriteLine("M83 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M83 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M84(N, 3, h); Console.WriteLine("M84 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M84 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M85(N, 0, h); Console.WriteLine("M85 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M85 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M86(N, h); Console.WriteLine("M86 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M86 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M87(R, h); Console.WriteLine("M87 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M87 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M88(N); Console.WriteLine("M88 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M88 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M89(N, default, h); Console.WriteLine("M89 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M89 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M90(ref N, h); Console.WriteLine("M90 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M90 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M91(N, R, 4, h); Console.WriteLine("M91 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M91 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M92(N, 3, h); Console.WriteLine("M92 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M92 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M93(N, 0, h); Console.WriteLine("M93 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M93 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M94(N, h); Console.WriteLine("M94 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M94 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M95(R, h); Console.WriteLine("M95 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M95 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M96(N); Console.WriteLine("M96 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M96 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M97(N, default, h); Console.WriteLine("M97 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M97 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M98(ref N, h); Console.WriteLine("M98 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M98 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M99(N, R, 4, h); Console.WriteLine("M99 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M99 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M100(N, 3, h); Console.WriteLine("M100 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M100 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M101(N, 0, h); Console.WriteLine("M101 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M101 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M102(N, h); Console.WriteLine("M102 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M102 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M103(R, h); Console.WriteLine("M103 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M103 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M104(N); Console.WriteLine("M104 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M104 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M105(N, default, h); Console.WriteLine("M105 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M105 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M106(N, h); Console.WriteLine("M106 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M106 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M107(ref N, h); Console.WriteLine("M107 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M107 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M108(N, R, 4, h); Console.WriteLine("M108 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M108 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M109(N, 3, h); Console.WriteLine("M109 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M109 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M110(N, 0, h); Console.WriteLine("M110 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M110 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M111(N, h); Console.WriteLine("M111 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M111 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M112(R, h); Console.WriteLine("M112 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M112 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M113(N); Console.WriteLine("M113 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M113 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M114(N, default, h); Console.WriteLine("M114 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M114 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M115(N, h); Console.WriteLine("M115 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M115 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M116(ref N, h); Console.WriteLine("M116 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M116 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M117(N, R, 4, h); Console.WriteLine("M117 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M117 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M118(N, 3, h); Console.WriteLine("M118 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M118 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M119(N, 0, h); Console.WriteLine("M119 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M119 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M120(N, h); Console.WriteLine("M120 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M120 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M121(R, h); Console.WriteLine("M121 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M121 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M122(N); Console.WriteLine("M122 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M122 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M123(N, default, h); Console.WriteLine("M123 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M123 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M124(ref N, h); Console.WriteLine("M124 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M124 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M125(N, R, 4, h); Console.WriteLine("M125 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M125 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M126(N, 3, h); Console.WriteLine("M126 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M126 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M127(N, 0, h); Console.WriteLine("M127 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M127 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M128(N, h); Console.WriteLine("M128 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M128 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M129(R, h); Console.WriteLine("M129 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M129 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M130(N); Console.WriteLine("M130 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M130 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M131(N, default, h); Console.WriteLine("M131 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M131 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M132(N, h); Console.WriteLine("M132 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M132 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M133(ref N, h); Console.WriteLine("M133 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M133 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M134(N, R, 4, h); Console.WriteLine("M134 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M134 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M135(N, 3, h); Console.WriteLine("M135 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M135 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M136(N, 0, h); Console.WriteLine("M136 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M136 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M137(N, h); Console.WriteLine("M137 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M137 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M138(R, h); Console.WriteLine("M138 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M138 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M139(N); Console.WriteLine("M139 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M139 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M140(N, default, h); Console.WriteLine("M140 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M140 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M141(N, h); Console.WriteLine("M141 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M141 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M142(ref N, h); Console.WriteLine("M142 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M142 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M143(N, R, 4, h); Console.WriteLine("M143 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M143 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M144(N, 3, h); Console.WriteLine("M144 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M144 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M145(N, 0, h); Console.WriteLine("M145 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M145 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M146(N, h); Console.WriteLine("M146 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M146 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M147(R, h); Console.WriteLine("M147 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M147 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M148(N); Console.WriteLine("M148 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M148 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M149(N, default, h); Console.WriteLine("M149 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M149 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M150(N, h); Console.WriteLine("M150 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M150 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M151(ref N, h); Console.WriteLine("M151 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M151 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M152(N, R, 4, h); Console.WriteLine("M152 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M152 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M153(N, 3, h); Console.WriteLine("M153 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M153 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M154(N, 0, h); Console.WriteLine("M154 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M154 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M155(N, h); Console.WriteLine("M155 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M155 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M156(R, h); Console.WriteLine("M156 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M156 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M157(N); Console.WriteLine("M157 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M157 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M158(N, default, h); Console.WriteLine("M158 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M158 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M159(N, h); Console.WriteLine("M159 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M159 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M160(ref N, h); Console.WriteLine("M160 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M160 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M161(N, R, 4, h); Console.WriteLine("M161 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M161 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M162(N, 3, h); Console.WriteLine("M162 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M162 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M163(N, 0, h); Console.WriteLine("M163 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M163 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M164(N, h); Console.WriteLine("M164 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M164 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M165(R, h); Console.WriteLine("M165 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M165 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M166(N); Console.WriteLine("M166 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M166 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M167(N, default, h); Console.WriteLine("M167 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M167 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M168(ref N, h); Console.WriteLine("M168 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M168 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M169(N, R, 4, h); Console.WriteLine("M169 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M169 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M170(N, 3, h); Console.WriteLine("M170 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M170 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M171(N, 0, h); Console.WriteLine("M171 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M171 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M172(N, h); Console.WriteLine("M172 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M172 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M173(R, h); Console.WriteLine("M173 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M173 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M174(N); Console.WriteLine("M174 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M174 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M175(N, default, h); Console.WriteLine("M175 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M175 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M176(N, h); Console.WriteLine("M176 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M176 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M177(ref N, h); Console.WriteLine("M177 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M177 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M178(N, R, 4, h); Console.WriteLine("M178 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M178 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M179(N, 3, h); Console.WriteLine("M179 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M179 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M180(N, 0, h); Console.WriteLine("M180 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M180 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M181(N, h); Console.WriteLine("M181 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M181 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M182(R, h); Console.WriteLine("M182 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M182 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M183(N); Console.WriteLine("M183 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M183 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M184(N, default, h); Console.WriteLine("M184 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M184 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M185(ref N, h); Console.WriteLine("M185 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M185 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M186(N, R, 4, h); Console.WriteLine("M186 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M186 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M187(N, 3, h); Console.WriteLine("M187 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M187 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M188(N, 0, h); Console.WriteLine("M188 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M188 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M189(N, h); Console.WriteLine("M189 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M189 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M190(R, h); Console.WriteLine("M190 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M190 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M191((int[])null); Console.WriteLine("M191 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M191 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M192((int[])null, h); Console.WriteLine("M192 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M192 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M193((int[])null, h); Console.WriteLine("M193 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M193 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M194((byte[])null); Console.WriteLine("M194 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M194 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M195((byte[])null, h); Console.WriteLine("M195 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M195 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M196((byte[])null, h); Console.WriteLine("M196 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M196 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M197((object[])null); Console.WriteLine("M197 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M197 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M198((object[])null, h); Console.WriteLine("M198 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M198 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M199((object[])null, h); Console.WriteLine("M199 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M199 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M200((S[])null); Console.WriteLine("M200 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M200 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M201((S[])null, h); Console.WriteLine("M201 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M201 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M202((S[])null, h); Console.WriteLine("M202 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M202 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M203((string)null); Console.WriteLine("M203 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M203 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M204((int*)0, h); Console.WriteLine("M204 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M204 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M205((int*)0, h); Console.WriteLine("M205 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M205 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M206((long*)0, h); Console.WriteLine("M206 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M206 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M207((long*)0, h); Console.WriteLine("M207 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M207 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M208((byte*)0, h); Console.WriteLine("M208 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M208 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M209((byte*)0, h); Console.WriteLine("M209 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M209 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M210((float*)0, h); Console.WriteLine("M210 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M210 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M211((float*)0, h); Console.WriteLine("M211 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M211 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M212((P2*)0, h); Console.WriteLine("M212 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M212 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M213((P2*)0, h); Console.WriteLine("M213 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M213 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M214((G<string>)null); Console.WriteLine("M214 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M214 " + e.GetType().Name + " " + h.k); }
 h.k = 0; try { long x = M215((G<int>)null); Console.WriteLine("M215 " + x + " " + h.k); } catch (Exception e) { n++; Console.WriteLine("M215 " + e.GetType().Name + " " + h.k); }
 Console.WriteLine(n + " exceptions"); } }
