using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
[assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]
unsafe class P {
static int S = 12345, G; static int N() { S = S * 1103515245 + 12345; return S >> 8; } [UnmanagedCallersOnly] static void Collect(int i) { G++; if ((G & 63) == 0) GC.Collect(); }
[MethodImpl(MethodImplOptions.NoInlining)] static void Throw(int i) { if ((i & 1) == 0) throw new InvalidOperationException(); }
[DllImport("libunm.so", EntryPoint = "fn0")] public static extern uint d0(B3 a0, EI a1, float a2, ES a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs0")] public static extern uint s0(B3 a0, EI a1, float a2, ES a3);
static readonly delegate* unmanaged[SuppressGCTransition]<B3, EI, float, ES, uint> q0 = (delegate* unmanaged[SuppressGCTransition]<B3, EI, float, ES, uint>)NativeLibrary.GetExport(X.Lib, "fs0");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T0(ulong h, int i) { { var x = d0(Mk.B3(N()), VEI(N()), Vfloat(N()), VES(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q0(Mk.B3(N()), VEI(N()), Vfloat(N()), VES(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w0(Mk.B3(N()), VEI(N()), Vfloat(N()), VES(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p0(Mk.B3(N()), VEI(N()), Vfloat(N()), VES(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li0(Mk.B3(N()), VEI(N()), Vfloat(N()), VES(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s0(Mk.B3(N()), VEI(N()), Vfloat(N()), VES(N())); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn1")] public static extern void d1(sbyte a0, byte a1, bool a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs1")] public static extern void s1(sbyte a0, byte a1, bool a2);
static readonly delegate* unmanaged[Cdecl]<sbyte, byte, bool, void> q1 = (delegate* unmanaged[Cdecl]<sbyte, byte, bool, void>)NativeLibrary.GetExport(X.Lib, "fn1");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T1(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { d1(Vsbyte(N()), Vbyte(N()), Vbool(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { q1(Vsbyte(N()), Vbyte(N()), Vbool(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { W.w1(Vsbyte(N()), Vbyte(N()), Vbool(N())); h = X.H(h, X.Last()); }
  { W.p1(Vsbyte(N()), Vbyte(N()), Vbool(N())); h = X.H(h, X.Last()); }
  { W.li1(Vsbyte(N()), Vbyte(N()), Vbool(N())); h = X.H(h, X.Last()); }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { s1(Vsbyte(N()), Vbyte(N()), Vbool(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn2")] public static extern L2 d2(float a0, sbyte a1, R4 a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs2")] public static extern L2 s2(float a0, sbyte a1, R4 a2);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<float, sbyte, R4, L2> q2 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<float, sbyte, R4, L2>)NativeLibrary.GetExport(X.Lib, "fs2");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T2(ulong h, int i) { { var x = d2(Vfloat(N()), Vsbyte(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q2(Vfloat(N()), Vsbyte(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.w2(Vfloat(N()), Vsbyte(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.p2(Vfloat(N()), Vsbyte(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li2(Vfloat(N()), Vsbyte(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s2(Vfloat(N()), Vsbyte(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn3")] public static extern EB d3(V4 a0, V2 a1, double a2, float a3, double a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs3")] public static extern EB s3(V4 a0, V2 a1, double a2, float a3, double a4);
static readonly delegate* unmanaged[Cdecl]<V4, V2, double, float, double, EB> q3 = (delegate* unmanaged[Cdecl]<V4, V2, double, float, double, EB>)NativeLibrary.GetExport(X.Lib, "fn3");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T3(ulong h, int i) { { var x = d3(Mk.V4(N()), Mk.V2(N()), Vdouble(N()), Vfloat(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q3(Mk.V4(N()), Mk.V2(N()), Vdouble(N()), Vfloat(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = W.w3(Mk.V4(N()), Mk.V2(N()), Vdouble(N()), Vfloat(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.p3(Mk.V4(N()), Mk.V2(N()), Vdouble(N()), Vfloat(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li3(Mk.V4(N()), Mk.V2(N()), Vdouble(N()), Vfloat(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = s3(Mk.V4(N()), Mk.V2(N()), Vdouble(N()), Vfloat(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn4")] public static extern F1 d4(R5 a0, byte a1, R3 a2, int a3, byte a4, R8 a5, float a6, R2 a7, M2 a8, char a9, int* a10, short a11, ushort a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs4")] public static extern F1 s4(R5 a0, byte a1, R3 a2, int a3, byte a4, R8 a5, float a6, R2 a7, M2 a8, char a9, int* a10, short a11, ushort a12);
static readonly delegate* unmanaged[SuppressGCTransition]<R5, byte, R3, int, byte, R8, float, R2, M2, char, int*, short, ushort, F1> q4 = (delegate* unmanaged[SuppressGCTransition]<R5, byte, R3, int, byte, R8, float, R2, M2, char, int*, short, ushort, F1>)NativeLibrary.GetExport(X.Lib, "fs4");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T4(ulong h, int i) { { var x = d4(Mk.R5(N()), Vbyte(N()), Mk.R3(N()), Vint(N()), Vbyte(N()), Mk.R8(N()), Vfloat(N()), Mk.R2(N()), Mk.M2(N()), Vchar(N()), Vintp(N()), Vshort(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q4(Mk.R5(N()), Vbyte(N()), Mk.R3(N()), Vint(N()), Vbyte(N()), Mk.R8(N()), Vfloat(N()), Mk.R2(N()), Mk.M2(N()), Vchar(N()), Vintp(N()), Vshort(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w4(Mk.R5(N()), Vbyte(N()), Mk.R3(N()), Vint(N()), Vbyte(N()), Mk.R8(N()), Vfloat(N()), Mk.R2(N()), Mk.M2(N()), Vchar(N()), Vintp(N()), Vshort(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p4(Mk.R5(N()), Vbyte(N()), Mk.R3(N()), Vint(N()), Vbyte(N()), Mk.R8(N()), Vfloat(N()), Mk.R2(N()), Mk.M2(N()), Vchar(N()), Vintp(N()), Vshort(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li4(Mk.R5(N()), Vbyte(N()), Mk.R3(N()), Vint(N()), Vbyte(N()), Mk.R8(N()), Vfloat(N()), Mk.R2(N()), Mk.M2(N()), Vchar(N()), Vintp(N()), Vshort(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s4(Mk.R5(N()), Vbyte(N()), Mk.R3(N()), Vint(N()), Vbyte(N()), Mk.R8(N()), Vfloat(N()), Mk.R2(N()), Mk.M2(N()), Vchar(N()), Vintp(N()), Vshort(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn5")] public static extern void d5(I1 a0, sbyte a1, double a2, D2 a3, R0 a4, V4 a5, L3 a6, V3 a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs5")] public static extern void s5(I1 a0, sbyte a1, double a2, D2 a3, R0 a4, V4 a5, L3 a6, V3 a7);
static readonly delegate* unmanaged[SuppressGCTransition]<I1, sbyte, double, D2, R0, V4, L3, V3, void> q5 = (delegate* unmanaged[SuppressGCTransition]<I1, sbyte, double, D2, R0, V4, L3, V3, void>)NativeLibrary.GetExport(X.Lib, "fs5");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T5(ulong h, int i) { { d5(Mk.I1(N()), Vsbyte(N()), Vdouble(N()), Mk.D2(N()), Mk.R0(N()), Mk.V4(N()), Mk.L3(N()), Mk.V3(N())); h = X.H(h, X.Last()); }
  { q5(Mk.I1(N()), Vsbyte(N()), Vdouble(N()), Mk.D2(N()), Mk.R0(N()), Mk.V4(N()), Mk.L3(N()), Mk.V3(N())); h = X.H(h, X.Last()); }
  { W.w5(Mk.I1(N()), Vsbyte(N()), Vdouble(N()), Mk.D2(N()), Mk.R0(N()), Mk.V4(N()), Mk.L3(N()), Mk.V3(N())); h = X.H(h, X.Last()); }
  { W.p5(Mk.I1(N()), Vsbyte(N()), Vdouble(N()), Mk.D2(N()), Mk.R0(N()), Mk.V4(N()), Mk.L3(N()), Mk.V3(N())); h = X.H(h, X.Last()); }
  { W.li5(Mk.I1(N()), Vsbyte(N()), Vdouble(N()), Mk.D2(N()), Mk.R0(N()), Mk.V4(N()), Mk.L3(N()), Mk.V3(N())); h = X.H(h, X.Last()); }
  { s5(Mk.I1(N()), Vsbyte(N()), Vdouble(N()), Mk.D2(N()), Mk.R0(N()), Mk.V4(N()), Mk.L3(N()), Mk.V3(N())); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn6")] public static extern V3 d6(bool a0, B3 a1, int* a2, R6 a3, M3 a4, double a5, L3 a6, L2 a7, F1 a8, F1 a9);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs6")] public static extern V3 s6(bool a0, B3 a1, int* a2, R6 a3, M3 a4, double a5, L3 a6, L2 a7, F1 a8, F1 a9);
static readonly delegate* unmanaged[SuppressGCTransition]<bool, B3, int*, R6, M3, double, L3, L2, F1, F1, V3> q6 = (delegate* unmanaged[SuppressGCTransition]<bool, B3, int*, R6, M3, double, L3, L2, F1, F1, V3>)NativeLibrary.GetExport(X.Lib, "fs6");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T6(ulong h, int i) { { var x = d6(Vbool(N()), Mk.B3(N()), Vintp(N()), Mk.R6(N()), Mk.M3(N()), Vdouble(N()), Mk.L3(N()), Mk.L2(N()), Mk.F1(N()), Mk.F1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q6(Vbool(N()), Mk.B3(N()), Vintp(N()), Mk.R6(N()), Mk.M3(N()), Vdouble(N()), Mk.L3(N()), Mk.L2(N()), Mk.F1(N()), Mk.F1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w6(Vbool(N()), Mk.B3(N()), Vintp(N()), Mk.R6(N()), Mk.M3(N()), Vdouble(N()), Mk.L3(N()), Mk.L2(N()), Mk.F1(N()), Mk.F1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p6(Vbool(N()), Mk.B3(N()), Vintp(N()), Mk.R6(N()), Mk.M3(N()), Vdouble(N()), Mk.L3(N()), Mk.L2(N()), Mk.F1(N()), Mk.F1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li6(Vbool(N()), Mk.B3(N()), Vintp(N()), Mk.R6(N()), Mk.M3(N()), Vdouble(N()), Mk.L3(N()), Mk.L2(N()), Mk.F1(N()), Mk.F1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = s6(Vbool(N()), Mk.B3(N()), Vintp(N()), Mk.R6(N()), Mk.M3(N()), Vdouble(N()), Mk.L3(N()), Mk.L2(N()), Mk.F1(N()), Mk.F1(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn7")] public static extern void d7();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs7")] public static extern void s7();
static readonly delegate* unmanaged[Stdcall]<void> q7 = (delegate* unmanaged[Stdcall]<void>)NativeLibrary.GetExport(X.Lib, "fn7");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T7(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { d7(); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { q7(); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { W.w7(); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { W.p7(); h = X.H(h, X.Last()); }
  { W.li7(); h = X.H(h, X.Last()); }
  { s7(); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn8")] public static extern V3 d8(M3 a0, V2 a1, EB a2, R1 a3, int* a4, V4 a5, double a6, short a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs8")] public static extern V3 s8(M3 a0, V2 a1, EB a2, R1 a3, int* a4, V4 a5, double a6, short a7);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<M3, V2, EB, R1, int*, V4, double, short, V3> q8 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<M3, V2, EB, R1, int*, V4, double, short, V3>)NativeLibrary.GetExport(X.Lib, "fs8");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T8(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d8(Mk.M3(N()), Mk.V2(N()), VEB(N()), Mk.R1(N()), Vintp(N()), Mk.V4(N()), Vdouble(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q8(Mk.M3(N()), Mk.V2(N()), VEB(N()), Mk.R1(N()), Vintp(N()), Mk.V4(N()), Vdouble(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { var x = W.w8(Mk.M3(N()), Mk.V2(N()), VEB(N()), Mk.R1(N()), Vintp(N()), Mk.V4(N()), Vdouble(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p8(Mk.M3(N()), Mk.V2(N()), VEB(N()), Mk.R1(N()), Vintp(N()), Mk.V4(N()), Vdouble(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li8(Mk.M3(N()), Mk.V2(N()), VEB(N()), Mk.R1(N()), Vintp(N()), Mk.V4(N()), Vdouble(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s8(Mk.M3(N()), Mk.V2(N()), VEB(N()), Mk.R1(N()), Vintp(N()), Mk.V4(N()), Vdouble(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn9")] public static extern R3 d9(ES a0, int* a1, float a2, bool a3, V3 a4, D4 a5, R6 a6, uint a7, ulong a8, long a9);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs9")] public static extern R3 s9(ES a0, int* a1, float a2, bool a3, V3 a4, D4 a5, R6 a6, uint a7, ulong a8, long a9);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<ES, int*, float, bool, V3, D4, R6, uint, ulong, long, R3> q9 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<ES, int*, float, bool, V3, D4, R6, uint, ulong, long, R3>)NativeLibrary.GetExport(X.Lib, "fs9");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T9(ulong h, int i) { { var x = d9(VES(N()), Vintp(N()), Vfloat(N()), Vbool(N()), Mk.V3(N()), Mk.D4(N()), Mk.R6(N()), Vuint(N()), Vulong(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q9(VES(N()), Vintp(N()), Vfloat(N()), Vbool(N()), Mk.V3(N()), Mk.D4(N()), Mk.R6(N()), Vuint(N()), Vulong(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w9(VES(N()), Vintp(N()), Vfloat(N()), Vbool(N()), Mk.V3(N()), Mk.D4(N()), Mk.R6(N()), Vuint(N()), Vulong(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p9(VES(N()), Vintp(N()), Vfloat(N()), Vbool(N()), Mk.V3(N()), Mk.D4(N()), Mk.R6(N()), Vuint(N()), Vulong(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li9(VES(N()), Vintp(N()), Vfloat(N()), Vbool(N()), Mk.V3(N()), Mk.D4(N()), Mk.R6(N()), Vuint(N()), Vulong(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s9(VES(N()), Vintp(N()), Vfloat(N()), Vbool(N()), Mk.V3(N()), Mk.D4(N()), Mk.R6(N()), Vuint(N()), Vulong(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn10")] public static extern long d10(int* a0, float a1, double a2, float a3, int* a4, int* a5, double a6, float a7, double a8, B3 a9, ushort a10, R1 a11, double a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs10")] public static extern long s10(int* a0, float a1, double a2, float a3, int* a4, int* a5, double a6, float a7, double a8, B3 a9, ushort a10, R1 a11, double a12);
static readonly delegate* unmanaged[Thiscall]<int*, float, double, float, int*, int*, double, float, double, B3, ushort, R1, double, long> q10 = (delegate* unmanaged[Thiscall]<int*, float, double, float, int*, int*, double, float, double, B3, ushort, R1, double, long>)NativeLibrary.GetExport(X.Lib, "fn10");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T10(ulong h, int i) { try { { var x = d10(Vintp(N()), Vfloat(N()), Vdouble(N()), Vfloat(N()), Vintp(N()), Vintp(N()), Vdouble(N()), Vfloat(N()), Vdouble(N()), Mk.B3(N()), Vushort(N()), Mk.R1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = d10(Vintp(N()), Vfloat(N()), Vdouble(N()), Vfloat(N()), Vintp(N()), Vintp(N()), Vdouble(N()), Vfloat(N()), Vdouble(N()), Mk.B3(N()), Vushort(N()), Mk.R1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); } } finally {  }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q10(Vintp(N()), Vfloat(N()), Vdouble(N()), Vfloat(N()), Vintp(N()), Vintp(N()), Vdouble(N()), Vfloat(N()), Vdouble(N()), Mk.B3(N()), Vushort(N()), Mk.R1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { var x = W.w10(Vintp(N()), Vfloat(N()), Vdouble(N()), Vfloat(N()), Vintp(N()), Vintp(N()), Vdouble(N()), Vfloat(N()), Vdouble(N()), Mk.B3(N()), Vushort(N()), Mk.R1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p10(Vintp(N()), Vfloat(N()), Vdouble(N()), Vfloat(N()), Vintp(N()), Vintp(N()), Vdouble(N()), Vfloat(N()), Vdouble(N()), Mk.B3(N()), Vushort(N()), Mk.R1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = W.li10(Vintp(N()), Vfloat(N()), Vdouble(N()), Vfloat(N()), Vintp(N()), Vintp(N()), Vdouble(N()), Vfloat(N()), Vdouble(N()), Mk.B3(N()), Vushort(N()), Mk.R1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = s10(Vintp(N()), Vfloat(N()), Vdouble(N()), Vfloat(N()), Vintp(N()), Vintp(N()), Vdouble(N()), Vfloat(N()), Vdouble(N()), Mk.B3(N()), Vushort(N()), Mk.R1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn11")] public static extern V2 d11(B3 a0, ulong a1, double a2, byte a3, short a4, EI a5, float a6, V3 a7, uint a8, V2 a9, double a10, double a11, V4 a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs11")] public static extern V2 s11(B3 a0, ulong a1, double a2, byte a3, short a4, EI a5, float a6, V3 a7, uint a8, V2 a9, double a10, double a11, V4 a12);
static readonly delegate* unmanaged[Stdcall]<B3, ulong, double, byte, short, EI, float, V3, uint, V2, double, double, V4, V2> q11 = (delegate* unmanaged[Stdcall]<B3, ulong, double, byte, short, EI, float, V3, uint, V2, double, double, V4, V2>)NativeLibrary.GetExport(X.Lib, "fn11");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T11(ulong h, int i) { try { { var x = d11(Mk.B3(N()), Vulong(N()), Vdouble(N()), Vbyte(N()), Vshort(N()), VEI(N()), Vfloat(N()), Mk.V3(N()), Vuint(N()), Mk.V2(N()), Vdouble(N()), Vdouble(N()), Mk.V4(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q11(Mk.B3(N()), Vulong(N()), Vdouble(N()), Vbyte(N()), Vshort(N()), VEI(N()), Vfloat(N()), Mk.V3(N()), Vuint(N()), Mk.V2(N()), Vdouble(N()), Vdouble(N()), Mk.V4(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  try { { var x = W.w11(Mk.B3(N()), Vulong(N()), Vdouble(N()), Vbyte(N()), Vshort(N()), VEI(N()), Vfloat(N()), Mk.V3(N()), Vuint(N()), Mk.V2(N()), Vdouble(N()), Vdouble(N()), Mk.V4(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.p11(Mk.B3(N()), Vulong(N()), Vdouble(N()), Vbyte(N()), Vshort(N()), VEI(N()), Vfloat(N()), Mk.V3(N()), Vuint(N()), Mk.V2(N()), Vdouble(N()), Vdouble(N()), Mk.V4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li11(Mk.B3(N()), Vulong(N()), Vdouble(N()), Vbyte(N()), Vshort(N()), VEI(N()), Vfloat(N()), Mk.V3(N()), Vuint(N()), Mk.V2(N()), Vdouble(N()), Vdouble(N()), Mk.V4(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  try { { var x = s11(Mk.B3(N()), Vulong(N()), Vdouble(N()), Vbyte(N()), Vshort(N()), VEI(N()), Vfloat(N()), Mk.V3(N()), Vuint(N()), Mk.V2(N()), Vdouble(N()), Vdouble(N()), Mk.V4(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = s11(Mk.B3(N()), Vulong(N()), Vdouble(N()), Vbyte(N()), Vshort(N()), VEI(N()), Vfloat(N()), Mk.V3(N()), Vuint(N()), Mk.V2(N()), Vdouble(N()), Vdouble(N()), Mk.V4(N())); h = x.H(h); h = X.H(h, X.Last()); } } return h; }
[DllImport("libunm.so", EntryPoint = "fn12")] public static extern R2 d12();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs12")] public static extern R2 s12();
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<R2> q12 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<R2>)NativeLibrary.GetExport(X.Lib, "fs12");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T12(ulong h, int i) { { var x = d12(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q12(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w12(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p12(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li12(); h = x.H(h); h = X.H(h, X.Last()); }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s12(); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn13")] public static extern L2 d13(M3 a0, int a1, M2 a2, EL a3, long a4, ushort a5, D2 a6, R6 a7, EB a8, V2 a9, float a10, float a11, L2 a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs13")] public static extern L2 s13(M3 a0, int a1, M2 a2, EL a3, long a4, ushort a5, D2 a6, R6 a7, EB a8, V2 a9, float a10, float a11, L2 a12);
static readonly delegate* unmanaged[SuppressGCTransition]<M3, int, M2, EL, long, ushort, D2, R6, EB, V2, float, float, L2, L2> q13 = (delegate* unmanaged[SuppressGCTransition]<M3, int, M2, EL, long, ushort, D2, R6, EB, V2, float, float, L2, L2>)NativeLibrary.GetExport(X.Lib, "fs13");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T13(ulong h, int i) { { var x = d13(Mk.M3(N()), Vint(N()), Mk.M2(N()), VEL(N()), Vlong(N()), Vushort(N()), Mk.D2(N()), Mk.R6(N()), VEB(N()), Mk.V2(N()), Vfloat(N()), Vfloat(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q13(Mk.M3(N()), Vint(N()), Mk.M2(N()), VEL(N()), Vlong(N()), Vushort(N()), Mk.D2(N()), Mk.R6(N()), VEB(N()), Mk.V2(N()), Vfloat(N()), Vfloat(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w13(Mk.M3(N()), Vint(N()), Mk.M2(N()), VEL(N()), Vlong(N()), Vushort(N()), Mk.D2(N()), Mk.R6(N()), VEB(N()), Mk.V2(N()), Vfloat(N()), Vfloat(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p13(Mk.M3(N()), Vint(N()), Mk.M2(N()), VEL(N()), Vlong(N()), Vushort(N()), Mk.D2(N()), Mk.R6(N()), VEB(N()), Mk.V2(N()), Vfloat(N()), Vfloat(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li13(Mk.M3(N()), Vint(N()), Mk.M2(N()), VEL(N()), Vlong(N()), Vushort(N()), Mk.D2(N()), Mk.R6(N()), VEB(N()), Mk.V2(N()), Vfloat(N()), Vfloat(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s13(Mk.M3(N()), Vint(N()), Mk.M2(N()), VEL(N()), Vlong(N()), Vushort(N()), Mk.D2(N()), Mk.R6(N()), VEB(N()), Mk.V2(N()), Vfloat(N()), Vfloat(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn14")] public static extern short d14();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs14")] public static extern short s14();
static readonly delegate* unmanaged[Cdecl]<short> q14 = (delegate* unmanaged[Cdecl]<short>)NativeLibrary.GetExport(X.Lib, "fn14");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T14(ulong h, int i) { { var x = d14(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q14(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w14(); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = W.p14(); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.li14(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s14(); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn15")] public static extern void d15(double a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs15")] public static extern void s15(double a0);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<double, void> q15 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<double, void>)NativeLibrary.GetExport(X.Lib, "fs15");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T15(ulong h, int i) { { d15(Vdouble(N())); h = X.H(h, X.Last()); }
  { q15(Vdouble(N())); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { W.w15(Vdouble(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { W.p15(Vdouble(N())); h = X.H(h, X.Last()); }
  { W.li15(Vdouble(N())); h = X.H(h, X.Last()); }
  { s15(Vdouble(N())); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn16")] public static extern D4 d16(double a0, ulong a1, float a2, V3 a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs16")] public static extern D4 s16(double a0, ulong a1, float a2, V3 a3);
static readonly delegate* unmanaged<double, ulong, float, V3, D4> q16 = (delegate* unmanaged<double, ulong, float, V3, D4>)NativeLibrary.GetExport(X.Lib, "fn16");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T16(ulong h, int i) { { var x = d16(Vdouble(N()), Vulong(N()), Vfloat(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q16(Vdouble(N()), Vulong(N()), Vfloat(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w16(Vdouble(N()), Vulong(N()), Vfloat(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p16(Vdouble(N()), Vulong(N()), Vfloat(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li16(Vdouble(N()), Vulong(N()), Vfloat(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s16(Vdouble(N()), Vulong(N()), Vfloat(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn17")] public static extern nint d17(double a0, ushort a1, R0 a2, R5 a3, R4 a4, M3 a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs17")] public static extern nint s17(double a0, ushort a1, R0 a2, R5 a3, R4 a4, M3 a5);
static readonly delegate* unmanaged<double, ushort, R0, R5, R4, M3, nint> q17 = (delegate* unmanaged<double, ushort, R0, R5, R4, M3, nint>)NativeLibrary.GetExport(X.Lib, "fn17");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T17(ulong h, int i) { { var x = d17(Vdouble(N()), Vushort(N()), Mk.R0(N()), Mk.R5(N()), Mk.R4(N()), Mk.M3(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q17(Vdouble(N()), Vushort(N()), Mk.R0(N()), Mk.R5(N()), Mk.R4(N()), Mk.M3(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w17(Vdouble(N()), Vushort(N()), Mk.R0(N()), Mk.R5(N()), Mk.R4(N()), Mk.M3(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p17(Vdouble(N()), Vushort(N()), Mk.R0(N()), Mk.R5(N()), Mk.R4(N()), Mk.M3(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li17(Vdouble(N()), Vushort(N()), Mk.R0(N()), Mk.R5(N()), Mk.R4(N()), Mk.M3(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s17(Vdouble(N()), Vushort(N()), Mk.R0(N()), Mk.R5(N()), Mk.R4(N()), Mk.M3(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn18")] public static extern D4 d18(R0 a0, EL a1, float a2, V3 a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs18")] public static extern D4 s18(R0 a0, EL a1, float a2, V3 a3);
static readonly delegate* unmanaged[Stdcall]<R0, EL, float, V3, D4> q18 = (delegate* unmanaged[Stdcall]<R0, EL, float, V3, D4>)NativeLibrary.GetExport(X.Lib, "fn18");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T18(ulong h, int i) { { var x = d18(Mk.R0(N()), VEL(N()), Vfloat(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = q18(Mk.R0(N()), VEL(N()), Vfloat(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = q18(Mk.R0(N()), VEL(N()), Vfloat(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  { var x = W.w18(Mk.R0(N()), VEL(N()), Vfloat(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p18(Mk.R0(N()), VEL(N()), Vfloat(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li18(Mk.R0(N()), VEL(N()), Vfloat(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s18(Mk.R0(N()), VEL(N()), Vfloat(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn19")] public static extern L2 d19(float a0, M2 a1, int a2, short a3, R0 a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs19")] public static extern L2 s19(float a0, M2 a1, int a2, short a3, R0 a4);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<float, M2, int, short, R0, L2> q19 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<float, M2, int, short, R0, L2>)NativeLibrary.GetExport(X.Lib, "fs19");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T19(ulong h, int i) { try { { var x = d19(Vfloat(N()), Mk.M2(N()), Vint(N()), Vshort(N()), Mk.R0(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  try { { var x = q19(Vfloat(N()), Mk.M2(N()), Vint(N()), Vshort(N()), Mk.R0(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.w19(Vfloat(N()), Mk.M2(N()), Vint(N()), Vshort(N()), Mk.R0(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.p19(Vfloat(N()), Mk.M2(N()), Vint(N()), Vshort(N()), Mk.R0(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.li19(Vfloat(N()), Mk.M2(N()), Vint(N()), Vshort(N()), Mk.R0(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = s19(Vfloat(N()), Mk.M2(N()), Vint(N()), Vshort(N()), Mk.R0(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn20")] public static extern V2 d20(nint a0, R7 a1, int* a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs20")] public static extern V2 s20(nint a0, R7 a1, int* a2);
static readonly delegate* unmanaged[MemberFunction]<nint, R7, int*, V2> q20 = (delegate* unmanaged[MemberFunction]<nint, R7, int*, V2>)NativeLibrary.GetExport(X.Lib, "fm20");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T20(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d20(Vnint(N()), Mk.R7(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q20(Vnint(N()), Mk.R7(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w20(Vnint(N()), Mk.R7(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p20(Vnint(N()), Mk.R7(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li20(Vnint(N()), Mk.R7(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s20(Vnint(N()), Mk.R7(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn21")] public static extern D4 d21(double a0, double a1, long a2, V2 a3, nint a4, D4 a5, R8 a6, M3 a7, ES a8, float a9);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs21")] public static extern D4 s21(double a0, double a1, long a2, V2 a3, nint a4, D4 a5, R8 a6, M3 a7, ES a8, float a9);
static readonly delegate* unmanaged<double, double, long, V2, nint, D4, R8, M3, ES, float, D4> q21 = (delegate* unmanaged<double, double, long, V2, nint, D4, R8, M3, ES, float, D4>)NativeLibrary.GetExport(X.Lib, "fn21");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T21(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d21(Vdouble(N()), Vdouble(N()), Vlong(N()), Mk.V2(N()), Vnint(N()), Mk.D4(N()), Mk.R8(N()), Mk.M3(N()), VES(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q21(Vdouble(N()), Vdouble(N()), Vlong(N()), Mk.V2(N()), Vnint(N()), Mk.D4(N()), Mk.R8(N()), Mk.M3(N()), VES(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w21(Vdouble(N()), Vdouble(N()), Vlong(N()), Mk.V2(N()), Vnint(N()), Mk.D4(N()), Mk.R8(N()), Mk.M3(N()), VES(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p21(Vdouble(N()), Vdouble(N()), Vlong(N()), Mk.V2(N()), Vnint(N()), Mk.D4(N()), Mk.R8(N()), Mk.M3(N()), VES(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li21(Vdouble(N()), Vdouble(N()), Vlong(N()), Mk.V2(N()), Vnint(N()), Mk.D4(N()), Mk.R8(N()), Mk.M3(N()), VES(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s21(Vdouble(N()), Vdouble(N()), Vlong(N()), Mk.V2(N()), Vnint(N()), Mk.D4(N()), Mk.R8(N()), Mk.M3(N()), VES(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn22")] public static extern void d22(long a0, M3 a1, int* a2, uint a3, int* a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs22")] public static extern void s22(long a0, M3 a1, int* a2, uint a3, int* a4);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<long, M3, int*, uint, int*, void> q22 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<long, M3, int*, uint, int*, void>)NativeLibrary.GetExport(X.Lib, "fs22");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T22(ulong h, int i) { { d22(Vlong(N()), Mk.M3(N()), Vintp(N()), Vuint(N()), Vintp(N())); h = X.H(h, X.Last()); }
  try { { q22(Vlong(N()), Mk.M3(N()), Vintp(N()), Vuint(N()), Vintp(N())); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { W.w22(Vlong(N()), Mk.M3(N()), Vintp(N()), Vuint(N()), Vintp(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { W.p22(Vlong(N()), Mk.M3(N()), Vintp(N()), Vuint(N()), Vintp(N())); h = X.H(h, X.Last()); }
  { W.li22(Vlong(N()), Mk.M3(N()), Vintp(N()), Vuint(N()), Vintp(N())); h = X.H(h, X.Last()); }
  { s22(Vlong(N()), Mk.M3(N()), Vintp(N()), Vuint(N()), Vintp(N())); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn23")] public static extern N1 d23();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs23")] public static extern N1 s23();
static readonly delegate* unmanaged[SuppressGCTransition]<N1> q23 = (delegate* unmanaged[SuppressGCTransition]<N1>)NativeLibrary.GetExport(X.Lib, "fs23");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T23(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d23(); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q23(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w23(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p23(); h = x.H(h); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li23(); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s23(); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn24")] public static extern R6 d24(D4 a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs24")] public static extern R6 s24(D4 a0);
static readonly delegate* unmanaged[Stdcall]<D4, R6> q24 = (delegate* unmanaged[Stdcall]<D4, R6>)NativeLibrary.GetExport(X.Lib, "fn24");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T24(ulong h, int i) { { var x = d24(Mk.D4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q24(Mk.D4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w24(Mk.D4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p24(Mk.D4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.li24(Mk.D4(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = s24(Mk.D4(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn25")] public static extern D2 d25(D4 a0, EB a1, byte a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs25")] public static extern D2 s25(D4 a0, EB a1, byte a2);
static readonly delegate* unmanaged[Stdcall]<D4, EB, byte, D2> q25 = (delegate* unmanaged[Stdcall]<D4, EB, byte, D2>)NativeLibrary.GetExport(X.Lib, "fn25");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T25(ulong h, int i) { { var x = d25(Mk.D4(N()), VEB(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q25(Mk.D4(N()), VEB(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w25(Mk.D4(N()), VEB(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p25(Mk.D4(N()), VEB(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li25(Mk.D4(N()), VEB(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s25(Mk.D4(N()), VEB(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn26")] public static extern ES d26();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs26")] public static extern ES s26();
static readonly delegate* unmanaged[Stdcall]<ES> q26 = (delegate* unmanaged[Stdcall]<ES>)NativeLibrary.GetExport(X.Lib, "fn26");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T26(ulong h, int i) { { var x = d26(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q26(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w26(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p26(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li26(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s26(); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn27")] public static extern R0 d27(I1 a0, int a1, long a2, double a3, R3 a4, EB a5, float a6, double a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs27")] public static extern R0 s27(I1 a0, int a1, long a2, double a3, R3 a4, EB a5, float a6, double a7);
static readonly delegate* unmanaged[SuppressGCTransition]<I1, int, long, double, R3, EB, float, double, R0> q27 = (delegate* unmanaged[SuppressGCTransition]<I1, int, long, double, R3, EB, float, double, R0>)NativeLibrary.GetExport(X.Lib, "fs27");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T27(ulong h, int i) { { var x = d27(Mk.I1(N()), Vint(N()), Vlong(N()), Vdouble(N()), Mk.R3(N()), VEB(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q27(Mk.I1(N()), Vint(N()), Vlong(N()), Vdouble(N()), Mk.R3(N()), VEB(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w27(Mk.I1(N()), Vint(N()), Vlong(N()), Vdouble(N()), Mk.R3(N()), VEB(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p27(Mk.I1(N()), Vint(N()), Vlong(N()), Vdouble(N()), Mk.R3(N()), VEB(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.li27(Mk.I1(N()), Vint(N()), Vlong(N()), Vdouble(N()), Mk.R3(N()), VEB(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = W.li27(Mk.I1(N()), Vint(N()), Vlong(N()), Vdouble(N()), Mk.R3(N()), VEB(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  try { { var x = s27(Mk.I1(N()), Vint(N()), Vlong(N()), Vdouble(N()), Mk.R3(N()), VEB(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = s27(Mk.I1(N()), Vint(N()), Vlong(N()), Vdouble(N()), Mk.R3(N()), VEB(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn28")] public static extern R5 d28(int* a0, short a1, float a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs28")] public static extern R5 s28(int* a0, short a1, float a2);
static readonly delegate* unmanaged<int*, short, float, R5> q28 = (delegate* unmanaged<int*, short, float, R5>)NativeLibrary.GetExport(X.Lib, "fn28");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T28(ulong h, int i) { { var x = d28(Vintp(N()), Vshort(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q28(Vintp(N()), Vshort(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w28(Vintp(N()), Vshort(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p28(Vintp(N()), Vshort(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li28(Vintp(N()), Vshort(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s28(Vintp(N()), Vshort(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn29")] public static extern R0 d29(R2 a0, R7 a1, float a2, uint a3, R8 a4, long a5, nint a6, D4 a7, M3 a8, M3 a9);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs29")] public static extern R0 s29(R2 a0, R7 a1, float a2, uint a3, R8 a4, long a5, nint a6, D4 a7, M3 a8, M3 a9);
static readonly delegate* unmanaged[SuppressGCTransition]<R2, R7, float, uint, R8, long, nint, D4, M3, M3, R0> q29 = (delegate* unmanaged[SuppressGCTransition]<R2, R7, float, uint, R8, long, nint, D4, M3, M3, R0>)NativeLibrary.GetExport(X.Lib, "fs29");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T29(ulong h, int i) { { var x = d29(Mk.R2(N()), Mk.R7(N()), Vfloat(N()), Vuint(N()), Mk.R8(N()), Vlong(N()), Vnint(N()), Mk.D4(N()), Mk.M3(N()), Mk.M3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q29(Mk.R2(N()), Mk.R7(N()), Vfloat(N()), Vuint(N()), Mk.R8(N()), Vlong(N()), Vnint(N()), Mk.D4(N()), Mk.M3(N()), Mk.M3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w29(Mk.R2(N()), Mk.R7(N()), Vfloat(N()), Vuint(N()), Mk.R8(N()), Vlong(N()), Vnint(N()), Mk.D4(N()), Mk.M3(N()), Mk.M3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p29(Mk.R2(N()), Mk.R7(N()), Vfloat(N()), Vuint(N()), Mk.R8(N()), Vlong(N()), Vnint(N()), Mk.D4(N()), Mk.M3(N()), Mk.M3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li29(Mk.R2(N()), Mk.R7(N()), Vfloat(N()), Vuint(N()), Mk.R8(N()), Vlong(N()), Vnint(N()), Mk.D4(N()), Mk.M3(N()), Mk.M3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s29(Mk.R2(N()), Mk.R7(N()), Vfloat(N()), Vuint(N()), Mk.R8(N()), Vlong(N()), Vnint(N()), Mk.D4(N()), Mk.M3(N()), Mk.M3(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn30")] public static extern void d30(float a0, D4 a1, long a2, char a3, ES a4, char a5, M3 a6, M3 a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs30")] public static extern void s30(float a0, D4 a1, long a2, char a3, ES a4, char a5, M3 a6, M3 a7);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<float, D4, long, char, ES, char, M3, M3, void> q30 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<float, D4, long, char, ES, char, M3, M3, void>)NativeLibrary.GetExport(X.Lib, "fs30");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T30(ulong h, int i) { { d30(Vfloat(N()), Mk.D4(N()), Vlong(N()), Vchar(N()), VES(N()), Vchar(N()), Mk.M3(N()), Mk.M3(N())); h = X.H(h, X.Last()); }
  { q30(Vfloat(N()), Mk.D4(N()), Vlong(N()), Vchar(N()), VES(N()), Vchar(N()), Mk.M3(N()), Mk.M3(N())); h = X.H(h, X.Last()); }
  { W.w30(Vfloat(N()), Mk.D4(N()), Vlong(N()), Vchar(N()), VES(N()), Vchar(N()), Mk.M3(N()), Mk.M3(N())); h = X.H(h, X.Last()); }
  { W.p30(Vfloat(N()), Mk.D4(N()), Vlong(N()), Vchar(N()), VES(N()), Vchar(N()), Mk.M3(N()), Mk.M3(N())); h = X.H(h, X.Last()); }
  { W.li30(Vfloat(N()), Mk.D4(N()), Vlong(N()), Vchar(N()), VES(N()), Vchar(N()), Mk.M3(N()), Mk.M3(N())); h = X.H(h, X.Last()); }
  { s30(Vfloat(N()), Mk.D4(N()), Vlong(N()), Vchar(N()), VES(N()), Vchar(N()), Mk.M3(N()), Mk.M3(N())); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn31")] public static extern R4 d31(float a0, ushort a1, double a2, double a3, double a4, float a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs31")] public static extern R4 s31(float a0, ushort a1, double a2, double a3, double a4, float a5);
static readonly delegate* unmanaged<float, ushort, double, double, double, float, R4> q31 = (delegate* unmanaged<float, ushort, double, double, double, float, R4>)NativeLibrary.GetExport(X.Lib, "fn31");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T31(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d31(Vfloat(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q31(Vfloat(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.w31(Vfloat(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.p31(Vfloat(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.li31(Vfloat(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.li31(Vfloat(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally { { var x = W.li31(Vfloat(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  { var x = s31(Vfloat(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn32")] public static extern byte d32(ushort a0, V2 a1, R9 a2, L3 a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs32")] public static extern byte s32(ushort a0, V2 a1, R9 a2, L3 a3);
static readonly delegate* unmanaged[Stdcall]<ushort, V2, R9, L3, byte> q32 = (delegate* unmanaged[Stdcall]<ushort, V2, R9, L3, byte>)NativeLibrary.GetExport(X.Lib, "fn32");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T32(ulong h, int i) { try { { var x = d32(Vushort(N()), Mk.V2(N()), Mk.R9(N()), Mk.L3(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = d32(Vushort(N()), Mk.V2(N()), Mk.R9(N()), Mk.L3(N())); h = X.H(h, x); h = X.H(h, X.Last()); } } finally { { var x = d32(Vushort(N()), Mk.V2(N()), Mk.R9(N()), Mk.L3(N())); h = X.H(h, x); h = X.H(h, X.Last()); } }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q32(Vushort(N()), Mk.V2(N()), Mk.R9(N()), Mk.L3(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { var x = W.w32(Vushort(N()), Mk.V2(N()), Mk.R9(N()), Mk.L3(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = W.p32(Vushort(N()), Mk.V2(N()), Mk.R9(N()), Mk.L3(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li32(Vushort(N()), Mk.V2(N()), Mk.R9(N()), Mk.L3(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s32(Vushort(N()), Mk.V2(N()), Mk.R9(N()), Mk.L3(N())); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn33")] public static extern D2 d33(EI a0, EB a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs33")] public static extern D2 s33(EI a0, EB a1);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<EI, EB, D2> q33 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<EI, EB, D2>)NativeLibrary.GetExport(X.Lib, "fs33");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T33(ulong h, int i) { try { { var x = d33(VEI(N()), VEB(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = q33(VEI(N()), VEB(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w33(VEI(N()), VEB(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p33(VEI(N()), VEB(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li33(VEI(N()), VEB(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s33(VEI(N()), VEB(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn34")] public static extern R1 d34(int* a0, R7 a1, R9 a2, short a3, V2 a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs34")] public static extern R1 s34(int* a0, R7 a1, R9 a2, short a3, V2 a4);
static readonly delegate* unmanaged[MemberFunction]<int*, R7, R9, short, V2, R1> q34 = (delegate* unmanaged[MemberFunction]<int*, R7, R9, short, V2, R1>)NativeLibrary.GetExport(X.Lib, "fm34");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T34(ulong h, int i) { { var x = d34(Vintp(N()), Mk.R7(N()), Mk.R9(N()), Vshort(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q34(Vintp(N()), Mk.R7(N()), Mk.R9(N()), Vshort(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w34(Vintp(N()), Mk.R7(N()), Mk.R9(N()), Vshort(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p34(Vintp(N()), Mk.R7(N()), Mk.R9(N()), Vshort(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li34(Vintp(N()), Mk.R7(N()), Mk.R9(N()), Vshort(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s34(Vintp(N()), Mk.R7(N()), Mk.R9(N()), Vshort(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn35")] public static extern F1 d35(float a0, N1 a1, uint a2, R4 a3, R4 a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs35")] public static extern F1 s35(float a0, N1 a1, uint a2, R4 a3, R4 a4);
static readonly delegate* unmanaged<float, N1, uint, R4, R4, F1> q35 = (delegate* unmanaged<float, N1, uint, R4, R4, F1>)NativeLibrary.GetExport(X.Lib, "fn35");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T35(ulong h, int i) { { var x = d35(Vfloat(N()), Mk.N1(N()), Vuint(N()), Mk.R4(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = q35(Vfloat(N()), Mk.N1(N()), Vuint(N()), Mk.R4(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = q35(Vfloat(N()), Mk.N1(N()), Vuint(N()), Mk.R4(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  { var x = W.w35(Vfloat(N()), Mk.N1(N()), Vuint(N()), Mk.R4(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p35(Vfloat(N()), Mk.N1(N()), Vuint(N()), Mk.R4(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li35(Vfloat(N()), Mk.N1(N()), Vuint(N()), Mk.R4(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s35(Vfloat(N()), Mk.N1(N()), Vuint(N()), Mk.R4(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn36")] public static extern R9 d36(EB a0, char a1, byte a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs36")] public static extern R9 s36(EB a0, char a1, byte a2);
static readonly delegate* unmanaged[SuppressGCTransition]<EB, char, byte, R9> q36 = (delegate* unmanaged[SuppressGCTransition]<EB, char, byte, R9>)NativeLibrary.GetExport(X.Lib, "fs36");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T36(ulong h, int i) { { var x = d36(VEB(N()), Vchar(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q36(VEB(N()), Vchar(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w36(VEB(N()), Vchar(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p36(VEB(N()), Vchar(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.li36(VEB(N()), Vchar(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = s36(VEB(N()), Vchar(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn37")] public static extern M2 d37(double a0, double a1, ushort a2, M2 a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs37")] public static extern M2 s37(double a0, double a1, ushort a2, M2 a3);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<double, double, ushort, M2, M2> q37 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<double, double, ushort, M2, M2>)NativeLibrary.GetExport(X.Lib, "fs37");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T37(ulong h, int i) { { var x = d37(Vdouble(N()), Vdouble(N()), Vushort(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q37(Vdouble(N()), Vdouble(N()), Vushort(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w37(Vdouble(N()), Vdouble(N()), Vushort(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p37(Vdouble(N()), Vdouble(N()), Vushort(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li37(Vdouble(N()), Vdouble(N()), Vushort(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s37(Vdouble(N()), Vdouble(N()), Vushort(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn38")] public static extern nint d38(R0 a0, double a1, float a2, D2 a3, nint a4, float a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs38")] public static extern nint s38(R0 a0, double a1, float a2, D2 a3, nint a4, float a5);
static readonly delegate* unmanaged[Stdcall]<R0, double, float, D2, nint, float, nint> q38 = (delegate* unmanaged[Stdcall]<R0, double, float, D2, nint, float, nint>)NativeLibrary.GetExport(X.Lib, "fn38");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T38(ulong h, int i) { { var x = d38(Mk.R0(N()), Vdouble(N()), Vfloat(N()), Mk.D2(N()), Vnint(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q38(Mk.R0(N()), Vdouble(N()), Vfloat(N()), Mk.D2(N()), Vnint(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = W.w38(Mk.R0(N()), Vdouble(N()), Vfloat(N()), Mk.D2(N()), Vnint(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.p38(Mk.R0(N()), Vdouble(N()), Vfloat(N()), Mk.D2(N()), Vnint(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li38(Mk.R0(N()), Vdouble(N()), Vfloat(N()), Mk.D2(N()), Vnint(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s38(Mk.R0(N()), Vdouble(N()), Vfloat(N()), Mk.D2(N()), Vnint(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn39")] public static extern void d39(I1 a0, bool a1, V2 a2, R8 a3, D2 a4, int* a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs39")] public static extern void s39(I1 a0, bool a1, V2 a2, R8 a3, D2 a4, int* a5);
static readonly delegate* unmanaged[Stdcall]<I1, bool, V2, R8, D2, int*, void> q39 = (delegate* unmanaged[Stdcall]<I1, bool, V2, R8, D2, int*, void>)NativeLibrary.GetExport(X.Lib, "fn39");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T39(ulong h, int i) { try { { d39(Mk.I1(N()), Vbool(N()), Mk.V2(N()), Mk.R8(N()), Mk.D2(N()), Vintp(N())); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { d39(Mk.I1(N()), Vbool(N()), Mk.V2(N()), Mk.R8(N()), Mk.D2(N()), Vintp(N())); h = X.H(h, X.Last()); } } finally {  }
  { q39(Mk.I1(N()), Vbool(N()), Mk.V2(N()), Mk.R8(N()), Mk.D2(N()), Vintp(N())); h = X.H(h, X.Last()); }
  { W.w39(Mk.I1(N()), Vbool(N()), Mk.V2(N()), Mk.R8(N()), Mk.D2(N()), Vintp(N())); h = X.H(h, X.Last()); }
  try { { W.p39(Mk.I1(N()), Vbool(N()), Mk.V2(N()), Mk.R8(N()), Mk.D2(N()), Vintp(N())); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { W.li39(Mk.I1(N()), Vbool(N()), Mk.V2(N()), Mk.R8(N()), Mk.D2(N()), Vintp(N())); h = X.H(h, X.Last()); }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { s39(Mk.I1(N()), Vbool(N()), Mk.V2(N()), Mk.R8(N()), Mk.D2(N()), Vintp(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn40")] public static extern R9 d40(ES a0, float a1, short a2, double a3, R9 a4, float a5, R1 a6, R9 a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs40")] public static extern R9 s40(ES a0, float a1, short a2, double a3, R9 a4, float a5, R1 a6, R9 a7);
static readonly delegate* unmanaged[SuppressGCTransition]<ES, float, short, double, R9, float, R1, R9, R9> q40 = (delegate* unmanaged[SuppressGCTransition]<ES, float, short, double, R9, float, R1, R9, R9>)NativeLibrary.GetExport(X.Lib, "fs40");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T40(ulong h, int i) { { var x = d40(VES(N()), Vfloat(N()), Vshort(N()), Vdouble(N()), Mk.R9(N()), Vfloat(N()), Mk.R1(N()), Mk.R9(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = q40(VES(N()), Vfloat(N()), Vshort(N()), Vdouble(N()), Mk.R9(N()), Vfloat(N()), Mk.R1(N()), Mk.R9(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = q40(VES(N()), Vfloat(N()), Vshort(N()), Vdouble(N()), Mk.R9(N()), Vfloat(N()), Mk.R1(N()), Mk.R9(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally { { var x = q40(VES(N()), Vfloat(N()), Vshort(N()), Vdouble(N()), Mk.R9(N()), Vfloat(N()), Mk.R1(N()), Mk.R9(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  try { { var x = W.w40(VES(N()), Vfloat(N()), Vshort(N()), Vdouble(N()), Mk.R9(N()), Vfloat(N()), Mk.R1(N()), Mk.R9(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.p40(VES(N()), Vfloat(N()), Vshort(N()), Vdouble(N()), Mk.R9(N()), Vfloat(N()), Mk.R1(N()), Mk.R9(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li40(VES(N()), Vfloat(N()), Vshort(N()), Vdouble(N()), Mk.R9(N()), Vfloat(N()), Mk.R1(N()), Mk.R9(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s40(VES(N()), Vfloat(N()), Vshort(N()), Vdouble(N()), Mk.R9(N()), Vfloat(N()), Mk.R1(N()), Mk.R9(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn41")] public static extern V4 d41(char a0, EL a1, R3 a2, bool a3, short a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs41")] public static extern V4 s41(char a0, EL a1, R3 a2, bool a3, short a4);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<char, EL, R3, bool, short, V4> q41 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<char, EL, R3, bool, short, V4>)NativeLibrary.GetExport(X.Lib, "fs41");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T41(ulong h, int i) { { var x = d41(Vchar(N()), VEL(N()), Mk.R3(N()), Vbool(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q41(Vchar(N()), VEL(N()), Mk.R3(N()), Vbool(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w41(Vchar(N()), VEL(N()), Mk.R3(N()), Vbool(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p41(Vchar(N()), VEL(N()), Mk.R3(N()), Vbool(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li41(Vchar(N()), VEL(N()), Mk.R3(N()), Vbool(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s41(Vchar(N()), VEL(N()), Mk.R3(N()), Vbool(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn42")] public static extern V4 d42(uint a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs42")] public static extern V4 s42(uint a0);
static readonly delegate* unmanaged[Stdcall]<uint, V4> q42 = (delegate* unmanaged[Stdcall]<uint, V4>)NativeLibrary.GetExport(X.Lib, "fn42");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T42(ulong h, int i) { { var x = d42(Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q42(Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.w42(Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.p42(Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li42(Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = s42(Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn43")] public static extern I1 d43(bool a0, char a1, L3 a2, float a3, float a4, uint a5, M1 a6, double a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs43")] public static extern I1 s43(bool a0, char a1, L3 a2, float a3, float a4, uint a5, M1 a6, double a7);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<bool, char, L3, float, float, uint, M1, double, I1> q43 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<bool, char, L3, float, float, uint, M1, double, I1>)NativeLibrary.GetExport(X.Lib, "fs43");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T43(ulong h, int i) { { var x = d43(Vbool(N()), Vchar(N()), Mk.L3(N()), Vfloat(N()), Vfloat(N()), Vuint(N()), Mk.M1(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = q43(Vbool(N()), Vchar(N()), Mk.L3(N()), Vfloat(N()), Vfloat(N()), Vuint(N()), Mk.M1(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w43(Vbool(N()), Vchar(N()), Mk.L3(N()), Vfloat(N()), Vfloat(N()), Vuint(N()), Mk.M1(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p43(Vbool(N()), Vchar(N()), Mk.L3(N()), Vfloat(N()), Vfloat(N()), Vuint(N()), Mk.M1(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li43(Vbool(N()), Vchar(N()), Mk.L3(N()), Vfloat(N()), Vfloat(N()), Vuint(N()), Mk.M1(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s43(Vbool(N()), Vchar(N()), Mk.L3(N()), Vfloat(N()), Vfloat(N()), Vuint(N()), Mk.M1(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn44")] public static extern R5 d44(uint a0, nint a1, nint a2, V4 a3, nint a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs44")] public static extern R5 s44(uint a0, nint a1, nint a2, V4 a3, nint a4);
static readonly delegate* unmanaged[SuppressGCTransition]<uint, nint, nint, V4, nint, R5> q44 = (delegate* unmanaged[SuppressGCTransition]<uint, nint, nint, V4, nint, R5>)NativeLibrary.GetExport(X.Lib, "fs44");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T44(ulong h, int i) { { var x = d44(Vuint(N()), Vnint(N()), Vnint(N()), Mk.V4(N()), Vnint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q44(Vuint(N()), Vnint(N()), Vnint(N()), Mk.V4(N()), Vnint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w44(Vuint(N()), Vnint(N()), Vnint(N()), Mk.V4(N()), Vnint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p44(Vuint(N()), Vnint(N()), Vnint(N()), Mk.V4(N()), Vnint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li44(Vuint(N()), Vnint(N()), Vnint(N()), Mk.V4(N()), Vnint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s44(Vuint(N()), Vnint(N()), Vnint(N()), Mk.V4(N()), Vnint(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn45")] public static extern ulong d45(float a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs45")] public static extern ulong s45(float a0);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<float, ulong> q45 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<float, ulong>)NativeLibrary.GetExport(X.Lib, "fs45");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T45(ulong h, int i) { { var x = d45(Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = q45(Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  try { { var x = W.w45(Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.w45(Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); } } finally {  }
  try { { var x = W.p45(Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.li45(Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s45(Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn46")] public static extern ES d46(double a0, N1 a1, L3 a2, EL a3, float a4, R7 a5, short a6, R7 a7, double a8, L3 a9, EL a10, uint a11, float a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs46")] public static extern ES s46(double a0, N1 a1, L3 a2, EL a3, float a4, R7 a5, short a6, R7 a7, double a8, L3 a9, EL a10, uint a11, float a12);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<double, N1, L3, EL, float, R7, short, R7, double, L3, EL, uint, float, ES> q46 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<double, N1, L3, EL, float, R7, short, R7, double, L3, EL, uint, float, ES>)NativeLibrary.GetExport(X.Lib, "fs46");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T46(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d46(Vdouble(N()), Mk.N1(N()), Mk.L3(N()), VEL(N()), Vfloat(N()), Mk.R7(N()), Vshort(N()), Mk.R7(N()), Vdouble(N()), Mk.L3(N()), VEL(N()), Vuint(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q46(Vdouble(N()), Mk.N1(N()), Mk.L3(N()), VEL(N()), Vfloat(N()), Mk.R7(N()), Vshort(N()), Mk.R7(N()), Vdouble(N()), Mk.L3(N()), VEL(N()), Vuint(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w46(Vdouble(N()), Mk.N1(N()), Mk.L3(N()), VEL(N()), Vfloat(N()), Mk.R7(N()), Vshort(N()), Mk.R7(N()), Vdouble(N()), Mk.L3(N()), VEL(N()), Vuint(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p46(Vdouble(N()), Mk.N1(N()), Mk.L3(N()), VEL(N()), Vfloat(N()), Mk.R7(N()), Vshort(N()), Mk.R7(N()), Vdouble(N()), Mk.L3(N()), VEL(N()), Vuint(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li46(Vdouble(N()), Mk.N1(N()), Mk.L3(N()), VEL(N()), Vfloat(N()), Mk.R7(N()), Vshort(N()), Mk.R7(N()), Vdouble(N()), Mk.L3(N()), VEL(N()), Vuint(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s46(Vdouble(N()), Mk.N1(N()), Mk.L3(N()), VEL(N()), Vfloat(N()), Mk.R7(N()), Vshort(N()), Mk.R7(N()), Vdouble(N()), Mk.L3(N()), VEL(N()), Vuint(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn47")] public static extern I1 d47(uint a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs47")] public static extern I1 s47(uint a0);
static readonly delegate* unmanaged[Cdecl]<uint, I1> q47 = (delegate* unmanaged[Cdecl]<uint, I1>)NativeLibrary.GetExport(X.Lib, "fn47");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T47(ulong h, int i) { { var x = d47(Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = q47(Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.w47(Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p47(Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li47(Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = s47(Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn48")] public static extern M1 d48(R8 a0, long a1, float a2, double a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs48")] public static extern M1 s48(R8 a0, long a1, float a2, double a3);
static readonly delegate* unmanaged[Cdecl]<R8, long, float, double, M1> q48 = (delegate* unmanaged[Cdecl]<R8, long, float, double, M1>)NativeLibrary.GetExport(X.Lib, "fn48");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T48(ulong h, int i) { { var x = d48(Mk.R8(N()), Vlong(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q48(Mk.R8(N()), Vlong(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w48(Mk.R8(N()), Vlong(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p48(Mk.R8(N()), Vlong(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li48(Mk.R8(N()), Vlong(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s48(Mk.R8(N()), Vlong(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn49")] public static extern I1 d49(D4 a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs49")] public static extern I1 s49(D4 a0);
static readonly delegate* unmanaged[Stdcall]<D4, I1> q49 = (delegate* unmanaged[Stdcall]<D4, I1>)NativeLibrary.GetExport(X.Lib, "fn49");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T49(ulong h, int i) { { var x = d49(Mk.D4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q49(Mk.D4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w49(Mk.D4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p49(Mk.D4(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li49(Mk.D4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s49(Mk.D4(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn50")] public static extern B3 d50();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs50")] public static extern B3 s50();
static readonly delegate* unmanaged[Stdcall]<B3> q50 = (delegate* unmanaged[Stdcall]<B3>)NativeLibrary.GetExport(X.Lib, "fn50");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T50(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d50(); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q50(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w50(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p50(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li50(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s50(); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn51")] public static extern V3 d51(float a0, ES a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs51")] public static extern V3 s51(float a0, ES a1);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<float, ES, V3> q51 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<float, ES, V3>)NativeLibrary.GetExport(X.Lib, "fs51");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T51(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d51(Vfloat(N()), VES(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  try { { var x = q51(Vfloat(N()), VES(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.w51(Vfloat(N()), VES(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p51(Vfloat(N()), VES(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li51(Vfloat(N()), VES(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s51(Vfloat(N()), VES(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn52")] public static extern void d52(B3 a0, float a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs52")] public static extern void s52(B3 a0, float a1);
static readonly delegate* unmanaged[Stdcall]<B3, float, void> q52 = (delegate* unmanaged[Stdcall]<B3, float, void>)NativeLibrary.GetExport(X.Lib, "fn52");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T52(ulong h, int i) { { d52(Mk.B3(N()), Vfloat(N())); h = X.H(h, X.Last()); }
  { q52(Mk.B3(N()), Vfloat(N())); h = X.H(h, X.Last()); }
  { W.w52(Mk.B3(N()), Vfloat(N())); h = X.H(h, X.Last()); }
  { W.p52(Mk.B3(N()), Vfloat(N())); h = X.H(h, X.Last()); }
  { W.li52(Mk.B3(N()), Vfloat(N())); h = X.H(h, X.Last()); }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { s52(Mk.B3(N()), Vfloat(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn53")] public static extern R4 d53();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs53")] public static extern R4 s53();
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<R4> q53 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<R4>)NativeLibrary.GetExport(X.Lib, "fs53");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T53(ulong h, int i) { { var x = d53(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q53(); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.w53(); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.w53(); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p53(); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li53(); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s53(); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn54")] public static extern L3 d54(EL a0, float a1, float a2, nint a3, V4 a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs54")] public static extern L3 s54(EL a0, float a1, float a2, nint a3, V4 a4);
static readonly delegate* unmanaged<EL, float, float, nint, V4, L3> q54 = (delegate* unmanaged<EL, float, float, nint, V4, L3>)NativeLibrary.GetExport(X.Lib, "fn54");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T54(ulong h, int i) { { var x = d54(VEL(N()), Vfloat(N()), Vfloat(N()), Vnint(N()), Mk.V4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q54(VEL(N()), Vfloat(N()), Vfloat(N()), Vnint(N()), Mk.V4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.w54(VEL(N()), Vfloat(N()), Vfloat(N()), Vnint(N()), Mk.V4(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p54(VEL(N()), Vfloat(N()), Vfloat(N()), Vnint(N()), Mk.V4(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li54(VEL(N()), Vfloat(N()), Vfloat(N()), Vnint(N()), Mk.V4(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s54(VEL(N()), Vfloat(N()), Vfloat(N()), Vnint(N()), Mk.V4(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn55")] public static extern I1 d55(ES a0, ushort a1, R4 a2, V2 a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs55")] public static extern I1 s55(ES a0, ushort a1, R4 a2, V2 a3);
static readonly delegate* unmanaged<ES, ushort, R4, V2, I1> q55 = (delegate* unmanaged<ES, ushort, R4, V2, I1>)NativeLibrary.GetExport(X.Lib, "fn55");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T55(ulong h, int i) { try { { var x = d55(VES(N()), Vushort(N()), Mk.R4(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = d55(VES(N()), Vushort(N()), Mk.R4(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  { var x = q55(VES(N()), Vushort(N()), Mk.R4(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w55(VES(N()), Vushort(N()), Mk.R4(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p55(VES(N()), Vushort(N()), Mk.R4(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.li55(VES(N()), Vushort(N()), Mk.R4(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  try { { var x = s55(VES(N()), Vushort(N()), Mk.R4(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = s55(VES(N()), Vushort(N()), Mk.R4(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn56")] public static extern D4 d56(M3 a0, R8 a1, float a2, int* a3, double a4, D2 a5, int a6, R2 a7, M2 a8, ushort a9, int* a10, ushort a11, R1 a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs56")] public static extern D4 s56(M3 a0, R8 a1, float a2, int* a3, double a4, D2 a5, int a6, R2 a7, M2 a8, ushort a9, int* a10, ushort a11, R1 a12);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<M3, R8, float, int*, double, D2, int, R2, M2, ushort, int*, ushort, R1, D4> q56 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<M3, R8, float, int*, double, D2, int, R2, M2, ushort, int*, ushort, R1, D4>)NativeLibrary.GetExport(X.Lib, "fs56");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T56(ulong h, int i) { { var x = d56(Mk.M3(N()), Mk.R8(N()), Vfloat(N()), Vintp(N()), Vdouble(N()), Mk.D2(N()), Vint(N()), Mk.R2(N()), Mk.M2(N()), Vushort(N()), Vintp(N()), Vushort(N()), Mk.R1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q56(Mk.M3(N()), Mk.R8(N()), Vfloat(N()), Vintp(N()), Vdouble(N()), Mk.D2(N()), Vint(N()), Mk.R2(N()), Mk.M2(N()), Vushort(N()), Vintp(N()), Vushort(N()), Mk.R1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w56(Mk.M3(N()), Mk.R8(N()), Vfloat(N()), Vintp(N()), Vdouble(N()), Mk.D2(N()), Vint(N()), Mk.R2(N()), Mk.M2(N()), Vushort(N()), Vintp(N()), Vushort(N()), Mk.R1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p56(Mk.M3(N()), Mk.R8(N()), Vfloat(N()), Vintp(N()), Vdouble(N()), Mk.D2(N()), Vint(N()), Mk.R2(N()), Mk.M2(N()), Vushort(N()), Vintp(N()), Vushort(N()), Mk.R1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li56(Mk.M3(N()), Mk.R8(N()), Vfloat(N()), Vintp(N()), Vdouble(N()), Mk.D2(N()), Vint(N()), Mk.R2(N()), Mk.M2(N()), Vushort(N()), Vintp(N()), Vushort(N()), Mk.R1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s56(Mk.M3(N()), Mk.R8(N()), Vfloat(N()), Vintp(N()), Vdouble(N()), Mk.D2(N()), Vint(N()), Mk.R2(N()), Mk.M2(N()), Vushort(N()), Vintp(N()), Vushort(N()), Mk.R1(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn57")] public static extern double d57(EB a0, float a1, R7 a2, V2 a3, short a4, M3 a5, bool a6, R8 a7, long a8, R6 a9);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs57")] public static extern double s57(EB a0, float a1, R7 a2, V2 a3, short a4, M3 a5, bool a6, R8 a7, long a8, R6 a9);
static readonly delegate* unmanaged[SuppressGCTransition]<EB, float, R7, V2, short, M3, bool, R8, long, R6, double> q57 = (delegate* unmanaged[SuppressGCTransition]<EB, float, R7, V2, short, M3, bool, R8, long, R6, double>)NativeLibrary.GetExport(X.Lib, "fs57");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T57(ulong h, int i) { { var x = d57(VEB(N()), Vfloat(N()), Mk.R7(N()), Mk.V2(N()), Vshort(N()), Mk.M3(N()), Vbool(N()), Mk.R8(N()), Vlong(N()), Mk.R6(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q57(VEB(N()), Vfloat(N()), Mk.R7(N()), Mk.V2(N()), Vshort(N()), Mk.M3(N()), Vbool(N()), Mk.R8(N()), Vlong(N()), Mk.R6(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w57(VEB(N()), Vfloat(N()), Mk.R7(N()), Mk.V2(N()), Vshort(N()), Mk.M3(N()), Vbool(N()), Mk.R8(N()), Vlong(N()), Mk.R6(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p57(VEB(N()), Vfloat(N()), Mk.R7(N()), Mk.V2(N()), Vshort(N()), Mk.M3(N()), Vbool(N()), Mk.R8(N()), Vlong(N()), Mk.R6(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li57(VEB(N()), Vfloat(N()), Mk.R7(N()), Mk.V2(N()), Vshort(N()), Mk.M3(N()), Vbool(N()), Mk.R8(N()), Vlong(N()), Mk.R6(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s57(VEB(N()), Vfloat(N()), Mk.R7(N()), Mk.V2(N()), Vshort(N()), Mk.M3(N()), Vbool(N()), Mk.R8(N()), Vlong(N()), Mk.R6(N())); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn58")] public static extern D4 d58(int* a0, char a1, D2 a2, M1 a3, R7 a4, R4 a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs58")] public static extern D4 s58(int* a0, char a1, D2 a2, M1 a3, R7 a4, R4 a5);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<int*, char, D2, M1, R7, R4, D4> q58 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<int*, char, D2, M1, R7, R4, D4>)NativeLibrary.GetExport(X.Lib, "fs58");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T58(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d58(Vintp(N()), Vchar(N()), Mk.D2(N()), Mk.M1(N()), Mk.R7(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q58(Vintp(N()), Vchar(N()), Mk.D2(N()), Mk.M1(N()), Mk.R7(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w58(Vintp(N()), Vchar(N()), Mk.D2(N()), Mk.M1(N()), Mk.R7(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p58(Vintp(N()), Vchar(N()), Mk.D2(N()), Mk.M1(N()), Mk.R7(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li58(Vintp(N()), Vchar(N()), Mk.D2(N()), Mk.M1(N()), Mk.R7(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s58(Vintp(N()), Vchar(N()), Mk.D2(N()), Mk.M1(N()), Mk.R7(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn59")] public static extern R1 d59(float a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs59")] public static extern R1 s59(float a0);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<float, R1> q59 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<float, R1>)NativeLibrary.GetExport(X.Lib, "fs59");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T59(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d59(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q59(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w59(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  try { { var x = W.p59(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.p59(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally { { var x = W.p59(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li59(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s59(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn60")] public static extern short d60(M2 a0, int a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs60")] public static extern short s60(M2 a0, int a1);
static readonly delegate* unmanaged<M2, int, short> q60 = (delegate* unmanaged<M2, int, short>)NativeLibrary.GetExport(X.Lib, "fn60");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T60(ulong h, int i) { { var x = d60(Mk.M2(N()), Vint(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q60(Mk.M2(N()), Vint(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w60(Mk.M2(N()), Vint(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p60(Mk.M2(N()), Vint(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li60(Mk.M2(N()), Vint(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s60(Mk.M2(N()), Vint(N())); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn61")] public static extern char d61(ulong a0, R4 a1, V2 a2, EB a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs61")] public static extern char s61(ulong a0, R4 a1, V2 a2, EB a3);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<ulong, R4, V2, EB, char> q61 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<ulong, R4, V2, EB, char>)NativeLibrary.GetExport(X.Lib, "fs61");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T61(ulong h, int i) { { var x = d61(Vulong(N()), Mk.R4(N()), Mk.V2(N()), VEB(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = q61(Vulong(N()), Mk.R4(N()), Mk.V2(N()), VEB(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.w61(Vulong(N()), Mk.R4(N()), Mk.V2(N()), VEB(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p61(Vulong(N()), Mk.R4(N()), Mk.V2(N()), VEB(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li61(Vulong(N()), Mk.R4(N()), Mk.V2(N()), VEB(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = s61(Vulong(N()), Mk.R4(N()), Mk.V2(N()), VEB(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn62")] public static extern M2 d62(EL a0, double a1, EL a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs62")] public static extern M2 s62(EL a0, double a1, EL a2);
static readonly delegate* unmanaged<EL, double, EL, M2> q62 = (delegate* unmanaged<EL, double, EL, M2>)NativeLibrary.GetExport(X.Lib, "fn62");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T62(ulong h, int i) { { var x = d62(VEL(N()), Vdouble(N()), VEL(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = q62(VEL(N()), Vdouble(N()), VEL(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.w62(VEL(N()), Vdouble(N()), VEL(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p62(VEL(N()), Vdouble(N()), VEL(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li62(VEL(N()), Vdouble(N()), VEL(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s62(VEL(N()), Vdouble(N()), VEL(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn63")] public static extern void d63(double a0, double a1, int* a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs63")] public static extern void s63(double a0, double a1, int* a2);
static readonly delegate* unmanaged[Stdcall]<double, double, int*, void> q63 = (delegate* unmanaged[Stdcall]<double, double, int*, void>)NativeLibrary.GetExport(X.Lib, "fn63");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T63(ulong h, int i) { try { { d63(Vdouble(N()), Vdouble(N()), Vintp(N())); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { q63(Vdouble(N()), Vdouble(N()), Vintp(N())); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { W.w63(Vdouble(N()), Vdouble(N()), Vintp(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { W.p63(Vdouble(N()), Vdouble(N()), Vintp(N())); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { W.li63(Vdouble(N()), Vdouble(N()), Vintp(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { s63(Vdouble(N()), Vdouble(N()), Vintp(N())); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn64")] public static extern ES d64(double a0, float a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs64")] public static extern ES s64(double a0, float a1);
static readonly delegate* unmanaged<double, float, ES> q64 = (delegate* unmanaged<double, float, ES>)NativeLibrary.GetExport(X.Lib, "fn64");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T64(ulong h, int i) { { var x = d64(Vdouble(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q64(Vdouble(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = W.w64(Vdouble(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p64(Vdouble(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li64(Vdouble(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s64(Vdouble(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn65")] public static extern void d65();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs65")] public static extern void s65();
static readonly delegate* unmanaged<void> q65 = (delegate* unmanaged<void>)NativeLibrary.GetExport(X.Lib, "fn65");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T65(ulong h, int i) { { d65(); h = X.H(h, X.Last()); }
  try { { q65(); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { W.w65(); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { W.p65(); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { W.li65(); h = X.H(h, X.Last()); }
  { s65(); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn66")] public static extern L3 d66(L2 a0, double a1, L2 a2, float a3, ES a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs66")] public static extern L3 s66(L2 a0, double a1, L2 a2, float a3, ES a4);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<L2, double, L2, float, ES, L3> q66 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<L2, double, L2, float, ES, L3>)NativeLibrary.GetExport(X.Lib, "fs66");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T66(ulong h, int i) { { var x = d66(Mk.L2(N()), Vdouble(N()), Mk.L2(N()), Vfloat(N()), VES(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q66(Mk.L2(N()), Vdouble(N()), Mk.L2(N()), Vfloat(N()), VES(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.w66(Mk.L2(N()), Vdouble(N()), Mk.L2(N()), Vfloat(N()), VES(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.w66(Mk.L2(N()), Vdouble(N()), Mk.L2(N()), Vfloat(N()), VES(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally { { var x = W.w66(Mk.L2(N()), Vdouble(N()), Mk.L2(N()), Vfloat(N()), VES(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  { var x = W.p66(Mk.L2(N()), Vdouble(N()), Mk.L2(N()), Vfloat(N()), VES(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.li66(Mk.L2(N()), Vdouble(N()), Mk.L2(N()), Vfloat(N()), VES(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = s66(Mk.L2(N()), Vdouble(N()), Mk.L2(N()), Vfloat(N()), VES(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn67")] public static extern R3 d67(EB a0, V4 a1, byte a2, R4 a3, EL a4, EI a5, sbyte a6, uint a7, EL a8, V3 a9);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs67")] public static extern R3 s67(EB a0, V4 a1, byte a2, R4 a3, EL a4, EI a5, sbyte a6, uint a7, EL a8, V3 a9);
static readonly delegate* unmanaged[SuppressGCTransition]<EB, V4, byte, R4, EL, EI, sbyte, uint, EL, V3, R3> q67 = (delegate* unmanaged[SuppressGCTransition]<EB, V4, byte, R4, EL, EI, sbyte, uint, EL, V3, R3>)NativeLibrary.GetExport(X.Lib, "fs67");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T67(ulong h, int i) { { var x = d67(VEB(N()), Mk.V4(N()), Vbyte(N()), Mk.R4(N()), VEL(N()), VEI(N()), Vsbyte(N()), Vuint(N()), VEL(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q67(VEB(N()), Mk.V4(N()), Vbyte(N()), Mk.R4(N()), VEL(N()), VEI(N()), Vsbyte(N()), Vuint(N()), VEL(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { var x = W.w67(VEB(N()), Mk.V4(N()), Vbyte(N()), Mk.R4(N()), VEL(N()), VEI(N()), Vsbyte(N()), Vuint(N()), VEL(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.p67(VEB(N()), Mk.V4(N()), Vbyte(N()), Mk.R4(N()), VEL(N()), VEI(N()), Vsbyte(N()), Vuint(N()), VEL(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = W.p67(VEB(N()), Mk.V4(N()), Vbyte(N()), Mk.R4(N()), VEL(N()), VEI(N()), Vsbyte(N()), Vuint(N()), VEL(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  { var x = W.li67(VEB(N()), Mk.V4(N()), Vbyte(N()), Mk.R4(N()), VEL(N()), VEI(N()), Vsbyte(N()), Vuint(N()), VEL(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s67(VEB(N()), Mk.V4(N()), Vbyte(N()), Mk.R4(N()), VEL(N()), VEI(N()), Vsbyte(N()), Vuint(N()), VEL(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn68")] public static extern EL d68(M3 a0, N1 a1, V3 a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs68")] public static extern EL s68(M3 a0, N1 a1, V3 a2);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<M3, N1, V3, EL> q68 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<M3, N1, V3, EL>)NativeLibrary.GetExport(X.Lib, "fs68");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T68(ulong h, int i) { { var x = d68(Mk.M3(N()), Mk.N1(N()), Mk.V3(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q68(Mk.M3(N()), Mk.N1(N()), Mk.V3(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = W.w68(Mk.M3(N()), Mk.N1(N()), Mk.V3(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.w68(Mk.M3(N()), Mk.N1(N()), Mk.V3(N())); h = X.H(h, x); h = X.H(h, X.Last()); } } finally { { var x = W.w68(Mk.M3(N()), Mk.N1(N()), Mk.V3(N())); h = X.H(h, x); h = X.H(h, X.Last()); } }
  { var x = W.p68(Mk.M3(N()), Mk.N1(N()), Mk.V3(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li68(Mk.M3(N()), Mk.N1(N()), Mk.V3(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s68(Mk.M3(N()), Mk.N1(N()), Mk.V3(N())); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn69")] public static extern ushort d69(char a0, B3 a1, R1 a2, EI a3, M2 a4, double a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs69")] public static extern ushort s69(char a0, B3 a1, R1 a2, EI a3, M2 a4, double a5);
static readonly delegate* unmanaged<char, B3, R1, EI, M2, double, ushort> q69 = (delegate* unmanaged<char, B3, R1, EI, M2, double, ushort>)NativeLibrary.GetExport(X.Lib, "fn69");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T69(ulong h, int i) { { var x = d69(Vchar(N()), Mk.B3(N()), Mk.R1(N()), VEI(N()), Mk.M2(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q69(Vchar(N()), Mk.B3(N()), Mk.R1(N()), VEI(N()), Mk.M2(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w69(Vchar(N()), Mk.B3(N()), Mk.R1(N()), VEI(N()), Mk.M2(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p69(Vchar(N()), Mk.B3(N()), Mk.R1(N()), VEI(N()), Mk.M2(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li69(Vchar(N()), Mk.B3(N()), Mk.R1(N()), VEI(N()), Mk.M2(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s69(Vchar(N()), Mk.B3(N()), Mk.R1(N()), VEI(N()), Mk.M2(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn70")] public static extern B3 d70(R1 a0, I1 a1, M3 a2, ES a3, int* a4, N1 a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs70")] public static extern B3 s70(R1 a0, I1 a1, M3 a2, ES a3, int* a4, N1 a5);
static readonly delegate* unmanaged<R1, I1, M3, ES, int*, N1, B3> q70 = (delegate* unmanaged<R1, I1, M3, ES, int*, N1, B3>)NativeLibrary.GetExport(X.Lib, "fn70");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T70(ulong h, int i) { try { { var x = d70(Mk.R1(N()), Mk.I1(N()), Mk.M3(N()), VES(N()), Vintp(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = d70(Mk.R1(N()), Mk.I1(N()), Mk.M3(N()), VES(N()), Vintp(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally { { var x = d70(Mk.R1(N()), Mk.I1(N()), Mk.M3(N()), VES(N()), Vintp(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  { var x = q70(Mk.R1(N()), Mk.I1(N()), Mk.M3(N()), VES(N()), Vintp(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w70(Mk.R1(N()), Mk.I1(N()), Mk.M3(N()), VES(N()), Vintp(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p70(Mk.R1(N()), Mk.I1(N()), Mk.M3(N()), VES(N()), Vintp(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.li70(Mk.R1(N()), Mk.I1(N()), Mk.M3(N()), VES(N()), Vintp(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = s70(Mk.R1(N()), Mk.I1(N()), Mk.M3(N()), VES(N()), Vintp(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn71")] public static extern B3 d71(ulong a0, EB a1, ushort a2, short a3, double a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs71")] public static extern B3 s71(ulong a0, EB a1, ushort a2, short a3, double a4);
static readonly delegate* unmanaged[SuppressGCTransition]<ulong, EB, ushort, short, double, B3> q71 = (delegate* unmanaged[SuppressGCTransition]<ulong, EB, ushort, short, double, B3>)NativeLibrary.GetExport(X.Lib, "fs71");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T71(ulong h, int i) { { var x = d71(Vulong(N()), VEB(N()), Vushort(N()), Vshort(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q71(Vulong(N()), VEB(N()), Vushort(N()), Vshort(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w71(Vulong(N()), VEB(N()), Vushort(N()), Vshort(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p71(Vulong(N()), VEB(N()), Vushort(N()), Vshort(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li71(Vulong(N()), VEB(N()), Vushort(N()), Vshort(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s71(Vulong(N()), VEB(N()), Vushort(N()), Vshort(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn72")] public static extern ES d72(R7 a0, R4 a1, double a2, V3 a3, V3 a4, nint a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs72")] public static extern ES s72(R7 a0, R4 a1, double a2, V3 a3, V3 a4, nint a5);
static readonly delegate* unmanaged<R7, R4, double, V3, V3, nint, ES> q72 = (delegate* unmanaged<R7, R4, double, V3, V3, nint, ES>)NativeLibrary.GetExport(X.Lib, "fn72");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T72(ulong h, int i) { { var x = d72(Mk.R7(N()), Mk.R4(N()), Vdouble(N()), Mk.V3(N()), Mk.V3(N()), Vnint(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q72(Mk.R7(N()), Mk.R4(N()), Vdouble(N()), Mk.V3(N()), Mk.V3(N()), Vnint(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w72(Mk.R7(N()), Mk.R4(N()), Vdouble(N()), Mk.V3(N()), Mk.V3(N()), Vnint(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p72(Mk.R7(N()), Mk.R4(N()), Vdouble(N()), Mk.V3(N()), Mk.V3(N()), Vnint(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = W.li72(Mk.R7(N()), Mk.R4(N()), Vdouble(N()), Mk.V3(N()), Mk.V3(N()), Vnint(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.li72(Mk.R7(N()), Mk.R4(N()), Vdouble(N()), Mk.V3(N()), Mk.V3(N()), Vnint(N())); h = X.H(h, x); h = X.H(h, X.Last()); } } finally {  }
  { var x = s72(Mk.R7(N()), Mk.R4(N()), Vdouble(N()), Mk.V3(N()), Mk.V3(N()), Vnint(N())); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn73")] public static extern M2 d73(D4 a0, ulong a1, int* a2, int* a3, byte a4, D2 a5, float a6, I1 a7, double a8, V3 a9, D2 a10, double a11, char a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs73")] public static extern M2 s73(D4 a0, ulong a1, int* a2, int* a3, byte a4, D2 a5, float a6, I1 a7, double a8, V3 a9, D2 a10, double a11, char a12);
static readonly delegate* unmanaged[Stdcall]<D4, ulong, int*, int*, byte, D2, float, I1, double, V3, D2, double, char, M2> q73 = (delegate* unmanaged[Stdcall]<D4, ulong, int*, int*, byte, D2, float, I1, double, V3, D2, double, char, M2>)NativeLibrary.GetExport(X.Lib, "fn73");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T73(ulong h, int i) { try { { var x = d73(Mk.D4(N()), Vulong(N()), Vintp(N()), Vintp(N()), Vbyte(N()), Mk.D2(N()), Vfloat(N()), Mk.I1(N()), Vdouble(N()), Mk.V3(N()), Mk.D2(N()), Vdouble(N()), Vchar(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = d73(Mk.D4(N()), Vulong(N()), Vintp(N()), Vintp(N()), Vbyte(N()), Mk.D2(N()), Vfloat(N()), Mk.I1(N()), Vdouble(N()), Mk.V3(N()), Mk.D2(N()), Vdouble(N()), Vchar(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q73(Mk.D4(N()), Vulong(N()), Vintp(N()), Vintp(N()), Vbyte(N()), Mk.D2(N()), Vfloat(N()), Mk.I1(N()), Vdouble(N()), Mk.V3(N()), Mk.D2(N()), Vdouble(N()), Vchar(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { var x = W.w73(Mk.D4(N()), Vulong(N()), Vintp(N()), Vintp(N()), Vbyte(N()), Mk.D2(N()), Vfloat(N()), Mk.I1(N()), Vdouble(N()), Mk.V3(N()), Mk.D2(N()), Vdouble(N()), Vchar(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p73(Mk.D4(N()), Vulong(N()), Vintp(N()), Vintp(N()), Vbyte(N()), Mk.D2(N()), Vfloat(N()), Mk.I1(N()), Vdouble(N()), Mk.V3(N()), Mk.D2(N()), Vdouble(N()), Vchar(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li73(Mk.D4(N()), Vulong(N()), Vintp(N()), Vintp(N()), Vbyte(N()), Mk.D2(N()), Vfloat(N()), Mk.I1(N()), Vdouble(N()), Mk.V3(N()), Mk.D2(N()), Vdouble(N()), Vchar(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s73(Mk.D4(N()), Vulong(N()), Vintp(N()), Vintp(N()), Vbyte(N()), Mk.D2(N()), Vfloat(N()), Mk.I1(N()), Vdouble(N()), Mk.V3(N()), Mk.D2(N()), Vdouble(N()), Vchar(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn74")] public static extern void d74(double a0, byte a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs74")] public static extern void s74(double a0, byte a1);
static readonly delegate* unmanaged<double, byte, void> q74 = (delegate* unmanaged<double, byte, void>)NativeLibrary.GetExport(X.Lib, "fn74");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T74(ulong h, int i) { { d74(Vdouble(N()), Vbyte(N())); h = X.H(h, X.Last()); }
  { q74(Vdouble(N()), Vbyte(N())); h = X.H(h, X.Last()); }
  try { { W.w74(Vdouble(N()), Vbyte(N())); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { W.w74(Vdouble(N()), Vbyte(N())); h = X.H(h, X.Last()); } }
  { W.p74(Vdouble(N()), Vbyte(N())); h = X.H(h, X.Last()); }
  { W.li74(Vdouble(N()), Vbyte(N())); h = X.H(h, X.Last()); }
  { s74(Vdouble(N()), Vbyte(N())); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn75")] public static extern R4 d75(R6 a0, ushort a1, L3 a2, R2 a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs75")] public static extern R4 s75(R6 a0, ushort a1, L3 a2, R2 a3);
static readonly delegate* unmanaged[SuppressGCTransition]<R6, ushort, L3, R2, R4> q75 = (delegate* unmanaged[SuppressGCTransition]<R6, ushort, L3, R2, R4>)NativeLibrary.GetExport(X.Lib, "fs75");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T75(ulong h, int i) { { var x = d75(Mk.R6(N()), Vushort(N()), Mk.L3(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q75(Mk.R6(N()), Vushort(N()), Mk.L3(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { var x = W.w75(Mk.R6(N()), Vushort(N()), Mk.L3(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p75(Mk.R6(N()), Vushort(N()), Mk.L3(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li75(Mk.R6(N()), Vushort(N()), Mk.L3(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s75(Mk.R6(N()), Vushort(N()), Mk.L3(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn76")] public static extern long d76(float a0, ES a1, R2 a2, nint a3, short a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs76")] public static extern long s76(float a0, ES a1, R2 a2, nint a3, short a4);
static readonly delegate* unmanaged[Stdcall]<float, ES, R2, nint, short, long> q76 = (delegate* unmanaged[Stdcall]<float, ES, R2, nint, short, long>)NativeLibrary.GetExport(X.Lib, "fn76");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T76(ulong h, int i) { { var x = d76(Vfloat(N()), VES(N()), Mk.R2(N()), Vnint(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = q76(Vfloat(N()), VES(N()), Mk.R2(N()), Vnint(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = q76(Vfloat(N()), VES(N()), Mk.R2(N()), Vnint(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); } }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w76(Vfloat(N()), VES(N()), Mk.R2(N()), Vnint(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  try { { var x = W.p76(Vfloat(N()), VES(N()), Mk.R2(N()), Vnint(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.li76(Vfloat(N()), VES(N()), Mk.R2(N()), Vnint(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s76(Vfloat(N()), VES(N()), Mk.R2(N()), Vnint(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn77")] public static extern sbyte d77(sbyte a0, ushort a1, nint a2, V3 a3, R6 a4, R7 a5, double a6, long a7, int* a8, R7 a9);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs77")] public static extern sbyte s77(sbyte a0, ushort a1, nint a2, V3 a3, R6 a4, R7 a5, double a6, long a7, int* a8, R7 a9);
static readonly delegate* unmanaged[SuppressGCTransition]<sbyte, ushort, nint, V3, R6, R7, double, long, int*, R7, sbyte> q77 = (delegate* unmanaged[SuppressGCTransition]<sbyte, ushort, nint, V3, R6, R7, double, long, int*, R7, sbyte>)NativeLibrary.GetExport(X.Lib, "fs77");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T77(ulong h, int i) { { var x = d77(Vsbyte(N()), Vushort(N()), Vnint(N()), Mk.V3(N()), Mk.R6(N()), Mk.R7(N()), Vdouble(N()), Vlong(N()), Vintp(N()), Mk.R7(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q77(Vsbyte(N()), Vushort(N()), Vnint(N()), Mk.V3(N()), Mk.R6(N()), Mk.R7(N()), Vdouble(N()), Vlong(N()), Vintp(N()), Mk.R7(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = W.w77(Vsbyte(N()), Vushort(N()), Vnint(N()), Mk.V3(N()), Mk.R6(N()), Mk.R7(N()), Vdouble(N()), Vlong(N()), Vintp(N()), Mk.R7(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = W.w77(Vsbyte(N()), Vushort(N()), Vnint(N()), Mk.V3(N()), Mk.R6(N()), Mk.R7(N()), Vdouble(N()), Vlong(N()), Vintp(N()), Mk.R7(N())); h = X.H(h, x); h = X.H(h, X.Last()); } }
  { var x = W.p77(Vsbyte(N()), Vushort(N()), Vnint(N()), Mk.V3(N()), Mk.R6(N()), Mk.R7(N()), Vdouble(N()), Vlong(N()), Vintp(N()), Mk.R7(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li77(Vsbyte(N()), Vushort(N()), Vnint(N()), Mk.V3(N()), Mk.R6(N()), Mk.R7(N()), Vdouble(N()), Vlong(N()), Vintp(N()), Mk.R7(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s77(Vsbyte(N()), Vushort(N()), Vnint(N()), Mk.V3(N()), Mk.R6(N()), Mk.R7(N()), Vdouble(N()), Vlong(N()), Vintp(N()), Mk.R7(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn78")] public static extern R8 d78(B3 a0, V4 a1, sbyte a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs78")] public static extern R8 s78(B3 a0, V4 a1, sbyte a2);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<B3, V4, sbyte, R8> q78 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<B3, V4, sbyte, R8>)NativeLibrary.GetExport(X.Lib, "fs78");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T78(ulong h, int i) { { var x = d78(Mk.B3(N()), Mk.V4(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q78(Mk.B3(N()), Mk.V4(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w78(Mk.B3(N()), Mk.V4(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  try { { var x = W.p78(Mk.B3(N()), Mk.V4(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = W.p78(Mk.B3(N()), Mk.V4(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  { var x = W.li78(Mk.B3(N()), Mk.V4(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s78(Mk.B3(N()), Mk.V4(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn79")] public static extern L2 d79(float a0, V2 a1, short a2, nint a3, int* a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs79")] public static extern L2 s79(float a0, V2 a1, short a2, nint a3, int* a4);
static readonly delegate* unmanaged[Cdecl]<float, V2, short, nint, int*, L2> q79 = (delegate* unmanaged[Cdecl]<float, V2, short, nint, int*, L2>)NativeLibrary.GetExport(X.Lib, "fn79");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T79(ulong h, int i) { { var x = d79(Vfloat(N()), Mk.V2(N()), Vshort(N()), Vnint(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q79(Vfloat(N()), Mk.V2(N()), Vshort(N()), Vnint(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w79(Vfloat(N()), Mk.V2(N()), Vshort(N()), Vnint(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p79(Vfloat(N()), Mk.V2(N()), Vshort(N()), Vnint(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li79(Vfloat(N()), Mk.V2(N()), Vshort(N()), Vnint(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s79(Vfloat(N()), Mk.V2(N()), Vshort(N()), Vnint(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn80")] public static extern bool d80(sbyte a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs80")] public static extern bool s80(sbyte a0);
static readonly delegate* unmanaged[Stdcall]<sbyte, bool> q80 = (delegate* unmanaged[Stdcall]<sbyte, bool>)NativeLibrary.GetExport(X.Lib, "fn80");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T80(ulong h, int i) { { var x = d80(Vsbyte(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q80(Vsbyte(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w80(Vsbyte(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p80(Vsbyte(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li80(Vsbyte(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s80(Vsbyte(N())); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn81")] public static extern byte d81(ushort a0, R4 a1, R7 a2, I1 a3, byte a4, short a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs81")] public static extern byte s81(ushort a0, R4 a1, R7 a2, I1 a3, byte a4, short a5);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<ushort, R4, R7, I1, byte, short, byte> q81 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<ushort, R4, R7, I1, byte, short, byte>)NativeLibrary.GetExport(X.Lib, "fs81");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T81(ulong h, int i) { { var x = d81(Vushort(N()), Mk.R4(N()), Mk.R7(N()), Mk.I1(N()), Vbyte(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q81(Vushort(N()), Mk.R4(N()), Mk.R7(N()), Mk.I1(N()), Vbyte(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w81(Vushort(N()), Mk.R4(N()), Mk.R7(N()), Mk.I1(N()), Vbyte(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p81(Vushort(N()), Mk.R4(N()), Mk.R7(N()), Mk.I1(N()), Vbyte(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li81(Vushort(N()), Mk.R4(N()), Mk.R7(N()), Mk.I1(N()), Vbyte(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s81(Vushort(N()), Mk.R4(N()), Mk.R7(N()), Mk.I1(N()), Vbyte(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn82")] public static extern EB d82(double a0, R1 a1, double a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs82")] public static extern EB s82(double a0, R1 a1, double a2);
static readonly delegate* unmanaged[Stdcall]<double, R1, double, EB> q82 = (delegate* unmanaged[Stdcall]<double, R1, double, EB>)NativeLibrary.GetExport(X.Lib, "fn82");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T82(ulong h, int i) { { var x = d82(Vdouble(N()), Mk.R1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q82(Vdouble(N()), Mk.R1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w82(Vdouble(N()), Mk.R1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p82(Vdouble(N()), Mk.R1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li82(Vdouble(N()), Mk.R1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s82(Vdouble(N()), Mk.R1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn83")] public static extern D2 d83(nint a0, uint a1, R7 a2, int* a3, double a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs83")] public static extern D2 s83(nint a0, uint a1, R7 a2, int* a3, double a4);
static readonly delegate* unmanaged[MemberFunction]<nint, uint, R7, int*, double, D2> q83 = (delegate* unmanaged[MemberFunction]<nint, uint, R7, int*, double, D2>)NativeLibrary.GetExport(X.Lib, "fm83");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T83(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d83(Vnint(N()), Vuint(N()), Mk.R7(N()), Vintp(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q83(Vnint(N()), Vuint(N()), Mk.R7(N()), Vintp(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { var x = W.w83(Vnint(N()), Vuint(N()), Mk.R7(N()), Vintp(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p83(Vnint(N()), Vuint(N()), Mk.R7(N()), Vintp(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.li83(Vnint(N()), Vuint(N()), Mk.R7(N()), Vintp(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = s83(Vnint(N()), Vuint(N()), Mk.R7(N()), Vintp(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn84")] public static extern uint d84(R9 a0, R1 a1, R3 a2, M3 a3, EI a4, B3 a5, char a6, short a7, EL a8, float a9, double a10, R6 a11, short a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs84")] public static extern uint s84(R9 a0, R1 a1, R3 a2, M3 a3, EI a4, B3 a5, char a6, short a7, EL a8, float a9, double a10, R6 a11, short a12);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<R9, R1, R3, M3, EI, B3, char, short, EL, float, double, R6, short, uint> q84 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<R9, R1, R3, M3, EI, B3, char, short, EL, float, double, R6, short, uint>)NativeLibrary.GetExport(X.Lib, "fs84");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T84(ulong h, int i) { { var x = d84(Mk.R9(N()), Mk.R1(N()), Mk.R3(N()), Mk.M3(N()), VEI(N()), Mk.B3(N()), Vchar(N()), Vshort(N()), VEL(N()), Vfloat(N()), Vdouble(N()), Mk.R6(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q84(Mk.R9(N()), Mk.R1(N()), Mk.R3(N()), Mk.M3(N()), VEI(N()), Mk.B3(N()), Vchar(N()), Vshort(N()), VEL(N()), Vfloat(N()), Vdouble(N()), Mk.R6(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w84(Mk.R9(N()), Mk.R1(N()), Mk.R3(N()), Mk.M3(N()), VEI(N()), Mk.B3(N()), Vchar(N()), Vshort(N()), VEL(N()), Vfloat(N()), Vdouble(N()), Mk.R6(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  try { { var x = W.p84(Mk.R9(N()), Mk.R1(N()), Mk.R3(N()), Mk.M3(N()), VEI(N()), Mk.B3(N()), Vchar(N()), Vshort(N()), VEL(N()), Vfloat(N()), Vdouble(N()), Mk.R6(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.p84(Mk.R9(N()), Mk.R1(N()), Mk.R3(N()), Mk.M3(N()), VEI(N()), Mk.B3(N()), Vchar(N()), Vshort(N()), VEL(N()), Vfloat(N()), Vdouble(N()), Mk.R6(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); } } finally { { var x = W.p84(Mk.R9(N()), Mk.R1(N()), Mk.R3(N()), Mk.M3(N()), VEI(N()), Mk.B3(N()), Vchar(N()), Vshort(N()), VEL(N()), Vfloat(N()), Vdouble(N()), Mk.R6(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); } }
  try { { var x = W.li84(Mk.R9(N()), Mk.R1(N()), Mk.R3(N()), Mk.M3(N()), VEI(N()), Mk.B3(N()), Vchar(N()), Vshort(N()), VEL(N()), Vfloat(N()), Vdouble(N()), Mk.R6(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.li84(Mk.R9(N()), Mk.R1(N()), Mk.R3(N()), Mk.M3(N()), VEI(N()), Mk.B3(N()), Vchar(N()), Vshort(N()), VEL(N()), Vfloat(N()), Vdouble(N()), Mk.R6(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); } } finally { { var x = W.li84(Mk.R9(N()), Mk.R1(N()), Mk.R3(N()), Mk.M3(N()), VEI(N()), Mk.B3(N()), Vchar(N()), Vshort(N()), VEL(N()), Vfloat(N()), Vdouble(N()), Mk.R6(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); } }
  { var x = s84(Mk.R9(N()), Mk.R1(N()), Mk.R3(N()), Mk.M3(N()), VEI(N()), Mk.B3(N()), Vchar(N()), Vshort(N()), VEL(N()), Vfloat(N()), Vdouble(N()), Mk.R6(N()), Vshort(N())); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn85")] public static extern I1 d85(double a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs85")] public static extern I1 s85(double a0);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<double, I1> q85 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<double, I1>)NativeLibrary.GetExport(X.Lib, "fs85");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T85(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d85(Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q85(Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w85(Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.p85(Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.p85(Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  { var x = W.li85(Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s85(Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn86")] public static extern V4 d86(double a0, int a1, bool a2, long a3, R2 a4, EI a5, R8 a6, uint a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs86")] public static extern V4 s86(double a0, int a1, bool a2, long a3, R2 a4, EI a5, R8 a6, uint a7);
static readonly delegate* unmanaged<double, int, bool, long, R2, EI, R8, uint, V4> q86 = (delegate* unmanaged<double, int, bool, long, R2, EI, R8, uint, V4>)NativeLibrary.GetExport(X.Lib, "fn86");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T86(ulong h, int i) { { var x = d86(Vdouble(N()), Vint(N()), Vbool(N()), Vlong(N()), Mk.R2(N()), VEI(N()), Mk.R8(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = q86(Vdouble(N()), Vint(N()), Vbool(N()), Vlong(N()), Mk.R2(N()), VEI(N()), Mk.R8(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.w86(Vdouble(N()), Vint(N()), Vbool(N()), Vlong(N()), Mk.R2(N()), VEI(N()), Mk.R8(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p86(Vdouble(N()), Vint(N()), Vbool(N()), Vlong(N()), Mk.R2(N()), VEI(N()), Mk.R8(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li86(Vdouble(N()), Vint(N()), Vbool(N()), Vlong(N()), Mk.R2(N()), VEI(N()), Mk.R8(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  try { { var x = s86(Vdouble(N()), Vint(N()), Vbool(N()), Vlong(N()), Mk.R2(N()), VEI(N()), Mk.R8(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = s86(Vdouble(N()), Vint(N()), Vbool(N()), Vlong(N()), Mk.R2(N()), VEI(N()), Mk.R8(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); } } return h; }
[DllImport("libunm.so", EntryPoint = "fn87")] public static extern R4 d87();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs87")] public static extern R4 s87();
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<R4> q87 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<R4>)NativeLibrary.GetExport(X.Lib, "fs87");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T87(ulong h, int i) { try { { var x = d87(); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = q87(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w87(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p87(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li87(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s87(); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn88")] public static extern V4 d88(L2 a0, char a1, N1 a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs88")] public static extern V4 s88(L2 a0, char a1, N1 a2);
static readonly delegate* unmanaged[Cdecl]<L2, char, N1, V4> q88 = (delegate* unmanaged[Cdecl]<L2, char, N1, V4>)NativeLibrary.GetExport(X.Lib, "fn88");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T88(ulong h, int i) { { var x = d88(Mk.L2(N()), Vchar(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q88(Mk.L2(N()), Vchar(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w88(Mk.L2(N()), Vchar(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.p88(Mk.L2(N()), Vchar(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li88(Mk.L2(N()), Vchar(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s88(Mk.L2(N()), Vchar(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn89")] public static extern R0 d89(R4 a0, long a1, float a2, ushort a3, R4 a4, float a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs89")] public static extern R0 s89(R4 a0, long a1, float a2, ushort a3, R4 a4, float a5);
static readonly delegate* unmanaged[Cdecl]<R4, long, float, ushort, R4, float, R0> q89 = (delegate* unmanaged[Cdecl]<R4, long, float, ushort, R4, float, R0>)NativeLibrary.GetExport(X.Lib, "fn89");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T89(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d89(Mk.R4(N()), Vlong(N()), Vfloat(N()), Vushort(N()), Mk.R4(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q89(Mk.R4(N()), Vlong(N()), Vfloat(N()), Vushort(N()), Mk.R4(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { var x = W.w89(Mk.R4(N()), Vlong(N()), Vfloat(N()), Vushort(N()), Mk.R4(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p89(Mk.R4(N()), Vlong(N()), Vfloat(N()), Vushort(N()), Mk.R4(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li89(Mk.R4(N()), Vlong(N()), Vfloat(N()), Vushort(N()), Mk.R4(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s89(Mk.R4(N()), Vlong(N()), Vfloat(N()), Vushort(N()), Mk.R4(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn90")] public static extern R8 d90(ushort a0, R6 a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs90")] public static extern R8 s90(ushort a0, R6 a1);
static readonly delegate* unmanaged<ushort, R6, R8> q90 = (delegate* unmanaged<ushort, R6, R8>)NativeLibrary.GetExport(X.Lib, "fn90");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T90(ulong h, int i) { { var x = d90(Vushort(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q90(Vushort(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w90(Vushort(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p90(Vushort(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li90(Vushort(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  try { { var x = s90(Vushort(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = s90(Vushort(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn91")] public static extern F1 d91();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs91")] public static extern F1 s91();
static readonly delegate* unmanaged[Stdcall]<F1> q91 = (delegate* unmanaged[Stdcall]<F1>)NativeLibrary.GetExport(X.Lib, "fn91");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T91(ulong h, int i) { { var x = d91(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q91(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w91(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p91(); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.li91(); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = s91(); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn92")] public static extern B3 d92(ES a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs92")] public static extern B3 s92(ES a0);
static readonly delegate* unmanaged<ES, B3> q92 = (delegate* unmanaged<ES, B3>)NativeLibrary.GetExport(X.Lib, "fn92");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T92(ulong h, int i) { { var x = d92(VES(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = q92(VES(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = q92(VES(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w92(VES(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p92(VES(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.li92(VES(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = s92(VES(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn93")] public static extern D4 d93(ushort a0, double a1, M1 a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs93")] public static extern D4 s93(ushort a0, double a1, M1 a2);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<ushort, double, M1, D4> q93 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<ushort, double, M1, D4>)NativeLibrary.GetExport(X.Lib, "fs93");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T93(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d93(Vushort(N()), Vdouble(N()), Mk.M1(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q93(Vushort(N()), Vdouble(N()), Mk.M1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.w93(Vushort(N()), Vdouble(N()), Mk.M1(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.w93(Vushort(N()), Vdouble(N()), Mk.M1(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p93(Vushort(N()), Vdouble(N()), Mk.M1(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li93(Vushort(N()), Vdouble(N()), Mk.M1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s93(Vushort(N()), Vdouble(N()), Mk.M1(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn94")] public static extern void d94(char a0, R7 a1, D4 a2, EI a3, uint a4, float a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs94")] public static extern void s94(char a0, R7 a1, D4 a2, EI a3, uint a4, float a5);
static readonly delegate* unmanaged<char, R7, D4, EI, uint, float, void> q94 = (delegate* unmanaged<char, R7, D4, EI, uint, float, void>)NativeLibrary.GetExport(X.Lib, "fn94");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T94(ulong h, int i) { try { { d94(Vchar(N()), Mk.R7(N()), Mk.D4(N()), VEI(N()), Vuint(N()), Vfloat(N())); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { d94(Vchar(N()), Mk.R7(N()), Mk.D4(N()), VEI(N()), Vuint(N()), Vfloat(N())); h = X.H(h, X.Last()); } } finally {  }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { q94(Vchar(N()), Mk.R7(N()), Mk.D4(N()), VEI(N()), Vuint(N()), Vfloat(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { W.w94(Vchar(N()), Mk.R7(N()), Mk.D4(N()), VEI(N()), Vuint(N()), Vfloat(N())); h = X.H(h, X.Last()); }
  try { { W.p94(Vchar(N()), Mk.R7(N()), Mk.D4(N()), VEI(N()), Vuint(N()), Vfloat(N())); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { W.p94(Vchar(N()), Mk.R7(N()), Mk.D4(N()), VEI(N()), Vuint(N()), Vfloat(N())); h = X.H(h, X.Last()); } }
  { W.li94(Vchar(N()), Mk.R7(N()), Mk.D4(N()), VEI(N()), Vuint(N()), Vfloat(N())); h = X.H(h, X.Last()); }
  { s94(Vchar(N()), Mk.R7(N()), Mk.D4(N()), VEI(N()), Vuint(N()), Vfloat(N())); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn95")] public static extern uint d95(int* a0, int* a1, M2 a2, R4 a3, R0 a4, sbyte a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs95")] public static extern uint s95(int* a0, int* a1, M2 a2, R4 a3, R0 a4, sbyte a5);
static readonly delegate* unmanaged[Stdcall]<int*, int*, M2, R4, R0, sbyte, uint> q95 = (delegate* unmanaged[Stdcall]<int*, int*, M2, R4, R0, sbyte, uint>)NativeLibrary.GetExport(X.Lib, "fn95");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T95(ulong h, int i) { { var x = d95(Vintp(N()), Vintp(N()), Mk.M2(N()), Mk.R4(N()), Mk.R0(N()), Vsbyte(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q95(Vintp(N()), Vintp(N()), Mk.M2(N()), Mk.R4(N()), Mk.R0(N()), Vsbyte(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w95(Vintp(N()), Vintp(N()), Mk.M2(N()), Mk.R4(N()), Mk.R0(N()), Vsbyte(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p95(Vintp(N()), Vintp(N()), Mk.M2(N()), Mk.R4(N()), Mk.R0(N()), Vsbyte(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li95(Vintp(N()), Vintp(N()), Mk.M2(N()), Mk.R4(N()), Mk.R0(N()), Vsbyte(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s95(Vintp(N()), Vintp(N()), Mk.M2(N()), Mk.R4(N()), Mk.R0(N()), Vsbyte(N())); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn96")] public static extern V4 d96(R2 a0, float a1, B3 a2, EL a3, double a4, short a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs96")] public static extern V4 s96(R2 a0, float a1, B3 a2, EL a3, double a4, short a5);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<R2, float, B3, EL, double, short, V4> q96 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<R2, float, B3, EL, double, short, V4>)NativeLibrary.GetExport(X.Lib, "fs96");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T96(ulong h, int i) { { var x = d96(Mk.R2(N()), Vfloat(N()), Mk.B3(N()), VEL(N()), Vdouble(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q96(Mk.R2(N()), Vfloat(N()), Mk.B3(N()), VEL(N()), Vdouble(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w96(Mk.R2(N()), Vfloat(N()), Mk.B3(N()), VEL(N()), Vdouble(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.p96(Mk.R2(N()), Vfloat(N()), Mk.B3(N()), VEL(N()), Vdouble(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  try { { var x = W.li96(Mk.R2(N()), Vfloat(N()), Mk.B3(N()), VEL(N()), Vdouble(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = s96(Mk.R2(N()), Vfloat(N()), Mk.B3(N()), VEL(N()), Vdouble(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn97")] public static extern int d97(double a0, int* a1, ES a2, float a3, int* a4, R2 a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs97")] public static extern int s97(double a0, int* a1, ES a2, float a3, int* a4, R2 a5);
static readonly delegate* unmanaged[Stdcall]<double, int*, ES, float, int*, R2, int> q97 = (delegate* unmanaged[Stdcall]<double, int*, ES, float, int*, R2, int>)NativeLibrary.GetExport(X.Lib, "fn97");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T97(ulong h, int i) { { var x = d97(Vdouble(N()), Vintp(N()), VES(N()), Vfloat(N()), Vintp(N()), Mk.R2(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q97(Vdouble(N()), Vintp(N()), VES(N()), Vfloat(N()), Vintp(N()), Mk.R2(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w97(Vdouble(N()), Vintp(N()), VES(N()), Vfloat(N()), Vintp(N()), Mk.R2(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p97(Vdouble(N()), Vintp(N()), VES(N()), Vfloat(N()), Vintp(N()), Mk.R2(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li97(Vdouble(N()), Vintp(N()), VES(N()), Vfloat(N()), Vintp(N()), Mk.R2(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s97(Vdouble(N()), Vintp(N()), VES(N()), Vfloat(N()), Vintp(N()), Mk.R2(N())); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn98")] public static extern R0 d98(float a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs98")] public static extern R0 s98(float a0);
static readonly delegate* unmanaged[Cdecl]<float, R0> q98 = (delegate* unmanaged[Cdecl]<float, R0>)NativeLibrary.GetExport(X.Lib, "fn98");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T98(ulong h, int i) { { var x = d98(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q98(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w98(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.p98(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.li98(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = s98(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn99")] public static extern R4 d99(EB a0, M1 a1, M3 a2, double a3, ushort a4, V3 a5, ushort a6, double a7, double a8, long a9);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs99")] public static extern R4 s99(EB a0, M1 a1, M3 a2, double a3, ushort a4, V3 a5, ushort a6, double a7, double a8, long a9);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<EB, M1, M3, double, ushort, V3, ushort, double, double, long, R4> q99 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<EB, M1, M3, double, ushort, V3, ushort, double, double, long, R4>)NativeLibrary.GetExport(X.Lib, "fs99");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T99(ulong h, int i) { { var x = d99(VEB(N()), Mk.M1(N()), Mk.M3(N()), Vdouble(N()), Vushort(N()), Mk.V3(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q99(VEB(N()), Mk.M1(N()), Mk.M3(N()), Vdouble(N()), Vushort(N()), Mk.V3(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { var x = W.w99(VEB(N()), Mk.M1(N()), Mk.M3(N()), Vdouble(N()), Vushort(N()), Mk.V3(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p99(VEB(N()), Mk.M1(N()), Mk.M3(N()), Vdouble(N()), Vushort(N()), Mk.V3(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li99(VEB(N()), Mk.M1(N()), Mk.M3(N()), Vdouble(N()), Vushort(N()), Mk.V3(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s99(VEB(N()), Mk.M1(N()), Mk.M3(N()), Vdouble(N()), Vushort(N()), Mk.V3(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn100")] public static extern R2 d100();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs100")] public static extern R2 s100();
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<R2> q100 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<R2>)NativeLibrary.GetExport(X.Lib, "fs100");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T100(ulong h, int i) { { var x = d100(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q100(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w100(); h = x.H(h); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p100(); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li100(); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = s100(); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn101")] public static extern R1 d101(R0 a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs101")] public static extern R1 s101(R0 a0);
static readonly delegate* unmanaged[SuppressGCTransition]<R0, R1> q101 = (delegate* unmanaged[SuppressGCTransition]<R0, R1>)NativeLibrary.GetExport(X.Lib, "fs101");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T101(ulong h, int i) { { var x = d101(Mk.R0(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = q101(Mk.R0(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  try { { var x = W.w101(Mk.R0(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.w101(Mk.R0(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  { var x = W.p101(Mk.R0(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li101(Mk.R0(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s101(Mk.R0(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn102")] public static extern R0 d102(D2 a0, char a1, long a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs102")] public static extern R0 s102(D2 a0, char a1, long a2);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<D2, char, long, R0> q102 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<D2, char, long, R0>)NativeLibrary.GetExport(X.Lib, "fs102");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T102(ulong h, int i) { { var x = d102(Mk.D2(N()), Vchar(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q102(Mk.D2(N()), Vchar(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w102(Mk.D2(N()), Vchar(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p102(Mk.D2(N()), Vchar(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.li102(Mk.D2(N()), Vchar(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.li102(Mk.D2(N()), Vchar(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  { var x = s102(Mk.D2(N()), Vchar(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn103")] public static extern long d103();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs103")] public static extern long s103();
static readonly delegate* unmanaged[SuppressGCTransition]<long> q103 = (delegate* unmanaged[SuppressGCTransition]<long>)NativeLibrary.GetExport(X.Lib, "fs103");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T103(ulong h, int i) { { var x = d103(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q103(); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w103(); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p103(); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  try { { var x = W.li103(); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = W.li103(); h = X.H(h, x); h = X.H(h, X.Last()); } }
  { var x = s103(); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn104")] public static extern M3 d104(double a0, V4 a1, N1 a2, int a3, L3 a4, ushort a5, R4 a6, float a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs104")] public static extern M3 s104(double a0, V4 a1, N1 a2, int a3, L3 a4, ushort a5, R4 a6, float a7);
static readonly delegate* unmanaged[Cdecl]<double, V4, N1, int, L3, ushort, R4, float, M3> q104 = (delegate* unmanaged[Cdecl]<double, V4, N1, int, L3, ushort, R4, float, M3>)NativeLibrary.GetExport(X.Lib, "fn104");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T104(ulong h, int i) { { var x = d104(Vdouble(N()), Mk.V4(N()), Mk.N1(N()), Vint(N()), Mk.L3(N()), Vushort(N()), Mk.R4(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q104(Vdouble(N()), Mk.V4(N()), Mk.N1(N()), Vint(N()), Mk.L3(N()), Vushort(N()), Mk.R4(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w104(Vdouble(N()), Mk.V4(N()), Mk.N1(N()), Vint(N()), Mk.L3(N()), Vushort(N()), Mk.R4(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p104(Vdouble(N()), Mk.V4(N()), Mk.N1(N()), Vint(N()), Mk.L3(N()), Vushort(N()), Mk.R4(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li104(Vdouble(N()), Mk.V4(N()), Mk.N1(N()), Vint(N()), Mk.L3(N()), Vushort(N()), Mk.R4(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = s104(Vdouble(N()), Mk.V4(N()), Mk.N1(N()), Vint(N()), Mk.L3(N()), Vushort(N()), Mk.R4(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = s104(Vdouble(N()), Mk.V4(N()), Mk.N1(N()), Vint(N()), Mk.L3(N()), Vushort(N()), Mk.R4(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn105")] public static extern float d105(char a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs105")] public static extern float s105(char a0);
static readonly delegate* unmanaged[SuppressGCTransition]<char, float> q105 = (delegate* unmanaged[SuppressGCTransition]<char, float>)NativeLibrary.GetExport(X.Lib, "fs105");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T105(ulong h, int i) { try { { var x = d105(Vchar(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = q105(Vchar(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = W.w105(Vchar(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.w105(Vchar(N())); h = X.H(h, x); h = X.H(h, X.Last()); } } finally {  }
  try { { var x = W.p105(Vchar(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.p105(Vchar(N())); h = X.H(h, x); h = X.H(h, X.Last()); } } finally {  }
  { var x = W.li105(Vchar(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = s105(Vchar(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = s105(Vchar(N())); h = X.H(h, x); h = X.H(h, X.Last()); } } finally { { var x = s105(Vchar(N())); h = X.H(h, x); h = X.H(h, X.Last()); } } return h; }
[DllImport("libunm.so", EntryPoint = "fn106")] public static extern EI d106(ES a0, ulong a1, double a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs106")] public static extern EI s106(ES a0, ulong a1, double a2);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<ES, ulong, double, EI> q106 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<ES, ulong, double, EI>)NativeLibrary.GetExport(X.Lib, "fs106");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T106(ulong h, int i) { { var x = d106(VES(N()), Vulong(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q106(VES(N()), Vulong(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w106(VES(N()), Vulong(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p106(VES(N()), Vulong(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li106(VES(N()), Vulong(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s106(VES(N()), Vulong(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn107")] public static extern R9 d107(double a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs107")] public static extern R9 s107(double a0);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<double, R9> q107 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<double, R9>)NativeLibrary.GetExport(X.Lib, "fs107");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T107(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d107(Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q107(Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w107(Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p107(Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li107(Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = s107(Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = s107(Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } } return h; }
[DllImport("libunm.so", EntryPoint = "fn108")] public static extern V4 d108(float a0, R9 a1, L3 a2, double a3, float a4, byte a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs108")] public static extern V4 s108(float a0, R9 a1, L3 a2, double a3, float a4, byte a5);
static readonly delegate* unmanaged[SuppressGCTransition]<float, R9, L3, double, float, byte, V4> q108 = (delegate* unmanaged[SuppressGCTransition]<float, R9, L3, double, float, byte, V4>)NativeLibrary.GetExport(X.Lib, "fs108");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T108(ulong h, int i) { try { { var x = d108(Vfloat(N()), Mk.R9(N()), Mk.L3(N()), Vdouble(N()), Vfloat(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = d108(Vfloat(N()), Mk.R9(N()), Mk.L3(N()), Vdouble(N()), Vfloat(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  { var x = q108(Vfloat(N()), Mk.R9(N()), Mk.L3(N()), Vdouble(N()), Vfloat(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.w108(Vfloat(N()), Mk.R9(N()), Mk.L3(N()), Vdouble(N()), Vfloat(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.p108(Vfloat(N()), Mk.R9(N()), Mk.L3(N()), Vdouble(N()), Vfloat(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li108(Vfloat(N()), Mk.R9(N()), Mk.L3(N()), Vdouble(N()), Vfloat(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = s108(Vfloat(N()), Mk.R9(N()), Mk.L3(N()), Vdouble(N()), Vfloat(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = s108(Vfloat(N()), Mk.R9(N()), Mk.L3(N()), Vdouble(N()), Vfloat(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn109")] public static extern EL d109(int* a0, float a1, V2 a2, bool a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs109")] public static extern EL s109(int* a0, float a1, V2 a2, bool a3);
static readonly delegate* unmanaged[Stdcall]<int*, float, V2, bool, EL> q109 = (delegate* unmanaged[Stdcall]<int*, float, V2, bool, EL>)NativeLibrary.GetExport(X.Lib, "fn109");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T109(ulong h, int i) { { var x = d109(Vintp(N()), Vfloat(N()), Mk.V2(N()), Vbool(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q109(Vintp(N()), Vfloat(N()), Mk.V2(N()), Vbool(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  try { { var x = W.w109(Vintp(N()), Vfloat(N()), Mk.V2(N()), Vbool(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.w109(Vintp(N()), Vfloat(N()), Mk.V2(N()), Vbool(N())); h = X.H(h, x); h = X.H(h, X.Last()); } } finally { { var x = W.w109(Vintp(N()), Vfloat(N()), Mk.V2(N()), Vbool(N())); h = X.H(h, x); h = X.H(h, X.Last()); } }
  { var x = W.p109(Vintp(N()), Vfloat(N()), Mk.V2(N()), Vbool(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li109(Vintp(N()), Vfloat(N()), Mk.V2(N()), Vbool(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s109(Vintp(N()), Vfloat(N()), Mk.V2(N()), Vbool(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn110")] public static extern R3 d110();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs110")] public static extern R3 s110();
static readonly delegate* unmanaged[Stdcall]<R3> q110 = (delegate* unmanaged[Stdcall]<R3>)NativeLibrary.GetExport(X.Lib, "fn110");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T110(ulong h, int i) { { var x = d110(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q110(); h = x.H(h); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w110(); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p110(); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.li110(); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = W.li110(); h = x.H(h); h = X.H(h, X.Last()); } }
  try { { var x = s110(); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn111")] public static extern N1 d111(R4 a0, int* a1, sbyte a2, byte a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs111")] public static extern N1 s111(R4 a0, int* a1, sbyte a2, byte a3);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<R4, int*, sbyte, byte, N1> q111 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<R4, int*, sbyte, byte, N1>)NativeLibrary.GetExport(X.Lib, "fs111");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T111(ulong h, int i) { { var x = d111(Mk.R4(N()), Vintp(N()), Vsbyte(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q111(Mk.R4(N()), Vintp(N()), Vsbyte(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w111(Mk.R4(N()), Vintp(N()), Vsbyte(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p111(Mk.R4(N()), Vintp(N()), Vsbyte(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li111(Mk.R4(N()), Vintp(N()), Vsbyte(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s111(Mk.R4(N()), Vintp(N()), Vsbyte(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn112")] public static extern bool d112(uint a0, float a1, V3 a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs112")] public static extern bool s112(uint a0, float a1, V3 a2);
static readonly delegate* unmanaged[Cdecl]<uint, float, V3, bool> q112 = (delegate* unmanaged[Cdecl]<uint, float, V3, bool>)NativeLibrary.GetExport(X.Lib, "fn112");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T112(ulong h, int i) { { var x = d112(Vuint(N()), Vfloat(N()), Mk.V3(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q112(Vuint(N()), Vfloat(N()), Mk.V3(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = W.w112(Vuint(N()), Vfloat(N()), Mk.V3(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = W.w112(Vuint(N()), Vfloat(N()), Mk.V3(N())); h = X.H(h, x); h = X.H(h, X.Last()); } }
  { var x = W.p112(Vuint(N()), Vfloat(N()), Mk.V3(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li112(Vuint(N()), Vfloat(N()), Mk.V3(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s112(Vuint(N()), Vfloat(N()), Mk.V3(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn113")] public static extern V2 d113(int* a0, double a1, V3 a2, float a3, F1 a4, EB a5, bool a6, double a7, D2 a8, R1 a9);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs113")] public static extern V2 s113(int* a0, double a1, V3 a2, float a3, F1 a4, EB a5, bool a6, double a7, D2 a8, R1 a9);
static readonly delegate* unmanaged[MemberFunction]<int*, double, V3, float, F1, EB, bool, double, D2, R1, V2> q113 = (delegate* unmanaged[MemberFunction]<int*, double, V3, float, F1, EB, bool, double, D2, R1, V2>)NativeLibrary.GetExport(X.Lib, "fm113");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T113(ulong h, int i) { try { { var x = d113(Vintp(N()), Vdouble(N()), Mk.V3(N()), Vfloat(N()), Mk.F1(N()), VEB(N()), Vbool(N()), Vdouble(N()), Mk.D2(N()), Mk.R1(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = d113(Vintp(N()), Vdouble(N()), Mk.V3(N()), Vfloat(N()), Mk.F1(N()), VEB(N()), Vbool(N()), Vdouble(N()), Mk.D2(N()), Mk.R1(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally { { var x = d113(Vintp(N()), Vdouble(N()), Mk.V3(N()), Vfloat(N()), Mk.F1(N()), VEB(N()), Vbool(N()), Vdouble(N()), Mk.D2(N()), Mk.R1(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  { var x = q113(Vintp(N()), Vdouble(N()), Mk.V3(N()), Vfloat(N()), Mk.F1(N()), VEB(N()), Vbool(N()), Vdouble(N()), Mk.D2(N()), Mk.R1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w113(Vintp(N()), Vdouble(N()), Mk.V3(N()), Vfloat(N()), Mk.F1(N()), VEB(N()), Vbool(N()), Vdouble(N()), Mk.D2(N()), Mk.R1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p113(Vintp(N()), Vdouble(N()), Mk.V3(N()), Vfloat(N()), Mk.F1(N()), VEB(N()), Vbool(N()), Vdouble(N()), Mk.D2(N()), Mk.R1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li113(Vintp(N()), Vdouble(N()), Mk.V3(N()), Vfloat(N()), Mk.F1(N()), VEB(N()), Vbool(N()), Vdouble(N()), Mk.D2(N()), Mk.R1(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s113(Vintp(N()), Vdouble(N()), Mk.V3(N()), Vfloat(N()), Mk.F1(N()), VEB(N()), Vbool(N()), Vdouble(N()), Mk.D2(N()), Mk.R1(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn114")] public static extern void d114(R5 a0, double a1, D2 a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs114")] public static extern void s114(R5 a0, double a1, D2 a2);
static readonly delegate* unmanaged[Cdecl]<R5, double, D2, void> q114 = (delegate* unmanaged[Cdecl]<R5, double, D2, void>)NativeLibrary.GetExport(X.Lib, "fn114");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T114(ulong h, int i) { { d114(Mk.R5(N()), Vdouble(N()), Mk.D2(N())); h = X.H(h, X.Last()); }
  try { { q114(Mk.R5(N()), Vdouble(N()), Mk.D2(N())); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { q114(Mk.R5(N()), Vdouble(N()), Mk.D2(N())); h = X.H(h, X.Last()); } } finally { { q114(Mk.R5(N()), Vdouble(N()), Mk.D2(N())); h = X.H(h, X.Last()); } }
  { W.w114(Mk.R5(N()), Vdouble(N()), Mk.D2(N())); h = X.H(h, X.Last()); }
  { W.p114(Mk.R5(N()), Vdouble(N()), Mk.D2(N())); h = X.H(h, X.Last()); }
  { W.li114(Mk.R5(N()), Vdouble(N()), Mk.D2(N())); h = X.H(h, X.Last()); }
  { s114(Mk.R5(N()), Vdouble(N()), Mk.D2(N())); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn115")] public static extern M1 d115(ES a0, uint a1, int* a2, float a3, bool a4, V4 a5, nint a6, EL a7, bool a8, float a9);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs115")] public static extern M1 s115(ES a0, uint a1, int* a2, float a3, bool a4, V4 a5, nint a6, EL a7, bool a8, float a9);
static readonly delegate* unmanaged[Stdcall]<ES, uint, int*, float, bool, V4, nint, EL, bool, float, M1> q115 = (delegate* unmanaged[Stdcall]<ES, uint, int*, float, bool, V4, nint, EL, bool, float, M1>)NativeLibrary.GetExport(X.Lib, "fn115");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T115(ulong h, int i) { { var x = d115(VES(N()), Vuint(N()), Vintp(N()), Vfloat(N()), Vbool(N()), Mk.V4(N()), Vnint(N()), VEL(N()), Vbool(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q115(VES(N()), Vuint(N()), Vintp(N()), Vfloat(N()), Vbool(N()), Mk.V4(N()), Vnint(N()), VEL(N()), Vbool(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w115(VES(N()), Vuint(N()), Vintp(N()), Vfloat(N()), Vbool(N()), Mk.V4(N()), Vnint(N()), VEL(N()), Vbool(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p115(VES(N()), Vuint(N()), Vintp(N()), Vfloat(N()), Vbool(N()), Mk.V4(N()), Vnint(N()), VEL(N()), Vbool(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li115(VES(N()), Vuint(N()), Vintp(N()), Vfloat(N()), Vbool(N()), Mk.V4(N()), Vnint(N()), VEL(N()), Vbool(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s115(VES(N()), Vuint(N()), Vintp(N()), Vfloat(N()), Vbool(N()), Mk.V4(N()), Vnint(N()), VEL(N()), Vbool(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn116")] public static extern R5 d116(R9 a0, uint a1, ulong a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs116")] public static extern R5 s116(R9 a0, uint a1, ulong a2);
static readonly delegate* unmanaged[Cdecl]<R9, uint, ulong, R5> q116 = (delegate* unmanaged[Cdecl]<R9, uint, ulong, R5>)NativeLibrary.GetExport(X.Lib, "fn116");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T116(ulong h, int i) { { var x = d116(Mk.R9(N()), Vuint(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q116(Mk.R9(N()), Vuint(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.w116(Mk.R9(N()), Vuint(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.p116(Mk.R9(N()), Vuint(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li116(Mk.R9(N()), Vuint(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s116(Mk.R9(N()), Vuint(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn117")] public static extern F1 d117(long a0, M2 a1, M2 a2, int* a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs117")] public static extern F1 s117(long a0, M2 a1, M2 a2, int* a3);
static readonly delegate* unmanaged[SuppressGCTransition]<long, M2, M2, int*, F1> q117 = (delegate* unmanaged[SuppressGCTransition]<long, M2, M2, int*, F1>)NativeLibrary.GetExport(X.Lib, "fs117");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T117(ulong h, int i) { { var x = d117(Vlong(N()), Mk.M2(N()), Mk.M2(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q117(Vlong(N()), Mk.M2(N()), Mk.M2(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w117(Vlong(N()), Mk.M2(N()), Mk.M2(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p117(Vlong(N()), Mk.M2(N()), Mk.M2(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li117(Vlong(N()), Mk.M2(N()), Mk.M2(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = s117(Vlong(N()), Mk.M2(N()), Mk.M2(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn118")] public static extern R3 d118(EL a0, M3 a1, L3 a2, char a3, R1 a4, double a5, float a6, byte a7, ES a8, double a9, float a10, R0 a11, uint a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs118")] public static extern R3 s118(EL a0, M3 a1, L3 a2, char a3, R1 a4, double a5, float a6, byte a7, ES a8, double a9, float a10, R0 a11, uint a12);
static readonly delegate* unmanaged[Stdcall]<EL, M3, L3, char, R1, double, float, byte, ES, double, float, R0, uint, R3> q118 = (delegate* unmanaged[Stdcall]<EL, M3, L3, char, R1, double, float, byte, ES, double, float, R0, uint, R3>)NativeLibrary.GetExport(X.Lib, "fn118");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T118(ulong h, int i) { try { { var x = d118(VEL(N()), Mk.M3(N()), Mk.L3(N()), Vchar(N()), Mk.R1(N()), Vdouble(N()), Vfloat(N()), Vbyte(N()), VES(N()), Vdouble(N()), Vfloat(N()), Mk.R0(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = q118(VEL(N()), Mk.M3(N()), Mk.L3(N()), Vchar(N()), Mk.R1(N()), Vdouble(N()), Vfloat(N()), Vbyte(N()), VES(N()), Vdouble(N()), Vfloat(N()), Mk.R0(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w118(VEL(N()), Mk.M3(N()), Mk.L3(N()), Vchar(N()), Mk.R1(N()), Vdouble(N()), Vfloat(N()), Vbyte(N()), VES(N()), Vdouble(N()), Vfloat(N()), Mk.R0(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p118(VEL(N()), Mk.M3(N()), Mk.L3(N()), Vchar(N()), Mk.R1(N()), Vdouble(N()), Vfloat(N()), Vbyte(N()), VES(N()), Vdouble(N()), Vfloat(N()), Mk.R0(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li118(VEL(N()), Mk.M3(N()), Mk.L3(N()), Vchar(N()), Mk.R1(N()), Vdouble(N()), Vfloat(N()), Vbyte(N()), VES(N()), Vdouble(N()), Vfloat(N()), Mk.R0(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s118(VEL(N()), Mk.M3(N()), Mk.L3(N()), Vchar(N()), Mk.R1(N()), Vdouble(N()), Vfloat(N()), Vbyte(N()), VES(N()), Vdouble(N()), Vfloat(N()), Mk.R0(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn119")] public static extern void d119();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs119")] public static extern void s119();
static readonly delegate* unmanaged<void> q119 = (delegate* unmanaged<void>)NativeLibrary.GetExport(X.Lib, "fn119");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T119(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { d119(); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { q119(); h = X.H(h, X.Last()); }
  { W.w119(); h = X.H(h, X.Last()); }
  try { { W.p119(); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { W.li119(); h = X.H(h, X.Last()); }
  { s119(); h = X.H(h, X.Last()); } return h; }
[MethodImpl(MethodImplOptions.AggressiveInlining)] static sbyte Vsbyte(int r) => (sbyte)(r * 1);
[MethodImpl(MethodImplOptions.AggressiveInlining)] static byte Vbyte(int r) => (byte)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static short Vshort(int r) => (short)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static ushort Vushort(int r) => (ushort)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static int Vint(int r) => (int)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static uint Vuint(int r) => (uint)(r * 1);
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long Vlong(int r) => (long)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static ulong Vulong(int r) => (ulong)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static float Vfloat(int r) => (float)(short)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static double Vdouble(int r) => (double)(short)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static nint Vnint(int r) => (nint)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static EB VEB(int r) => (EB)(r * 1);
[MethodImpl(MethodImplOptions.AggressiveInlining)] static ES VES(int r) => (ES)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static EI VEI(int r) => (EI)(r * 1);
[MethodImpl(MethodImplOptions.AggressiveInlining)] static EL VEL(int r) => (EL)(r * 1);
[MethodImpl(MethodImplOptions.AggressiveInlining)] static bool Vbool(int r) => ((r + 1) & 1) != 0;
[MethodImpl(MethodImplOptions.NoInlining)] static char Vchar(int r) => (char)(r * 1);
static int* Vintp(int r) => X.Cells + (byte)r;
static void Main(string[] a) { ((delegate* unmanaged<delegate* unmanaged<int, void>, void>)NativeLibrary.GetExport(X.Lib, "set_collect"))(&Collect); int reps = int.Parse(a[0]); ulong all = 0;
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T0(h, i); Console.WriteLine("T0 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T1(h, i); Console.WriteLine("T1 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T2(h, i); Console.WriteLine("T2 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T3(h, i); Console.WriteLine("T3 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T4(h, i); Console.WriteLine("T4 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T5(h, i); Console.WriteLine("T5 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T6(h, i); Console.WriteLine("T6 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T7(h, i); Console.WriteLine("T7 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T8(h, i); Console.WriteLine("T8 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T9(h, i); Console.WriteLine("T9 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T10(h, i); Console.WriteLine("T10 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T11(h, i); Console.WriteLine("T11 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T12(h, i); Console.WriteLine("T12 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T13(h, i); Console.WriteLine("T13 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T14(h, i); Console.WriteLine("T14 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T15(h, i); Console.WriteLine("T15 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T16(h, i); Console.WriteLine("T16 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T17(h, i); Console.WriteLine("T17 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T18(h, i); Console.WriteLine("T18 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T19(h, i); Console.WriteLine("T19 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T20(h, i); Console.WriteLine("T20 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T21(h, i); Console.WriteLine("T21 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T22(h, i); Console.WriteLine("T22 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T23(h, i); Console.WriteLine("T23 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T24(h, i); Console.WriteLine("T24 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T25(h, i); Console.WriteLine("T25 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T26(h, i); Console.WriteLine("T26 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T27(h, i); Console.WriteLine("T27 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T28(h, i); Console.WriteLine("T28 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T29(h, i); Console.WriteLine("T29 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T30(h, i); Console.WriteLine("T30 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T31(h, i); Console.WriteLine("T31 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T32(h, i); Console.WriteLine("T32 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T33(h, i); Console.WriteLine("T33 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T34(h, i); Console.WriteLine("T34 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T35(h, i); Console.WriteLine("T35 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T36(h, i); Console.WriteLine("T36 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T37(h, i); Console.WriteLine("T37 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T38(h, i); Console.WriteLine("T38 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T39(h, i); Console.WriteLine("T39 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T40(h, i); Console.WriteLine("T40 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T41(h, i); Console.WriteLine("T41 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T42(h, i); Console.WriteLine("T42 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T43(h, i); Console.WriteLine("T43 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T44(h, i); Console.WriteLine("T44 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T45(h, i); Console.WriteLine("T45 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T46(h, i); Console.WriteLine("T46 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T47(h, i); Console.WriteLine("T47 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T48(h, i); Console.WriteLine("T48 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T49(h, i); Console.WriteLine("T49 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T50(h, i); Console.WriteLine("T50 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T51(h, i); Console.WriteLine("T51 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T52(h, i); Console.WriteLine("T52 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T53(h, i); Console.WriteLine("T53 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T54(h, i); Console.WriteLine("T54 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T55(h, i); Console.WriteLine("T55 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T56(h, i); Console.WriteLine("T56 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T57(h, i); Console.WriteLine("T57 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T58(h, i); Console.WriteLine("T58 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T59(h, i); Console.WriteLine("T59 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T60(h, i); Console.WriteLine("T60 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T61(h, i); Console.WriteLine("T61 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T62(h, i); Console.WriteLine("T62 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T63(h, i); Console.WriteLine("T63 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T64(h, i); Console.WriteLine("T64 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T65(h, i); Console.WriteLine("T65 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T66(h, i); Console.WriteLine("T66 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T67(h, i); Console.WriteLine("T67 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T68(h, i); Console.WriteLine("T68 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T69(h, i); Console.WriteLine("T69 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T70(h, i); Console.WriteLine("T70 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T71(h, i); Console.WriteLine("T71 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T72(h, i); Console.WriteLine("T72 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T73(h, i); Console.WriteLine("T73 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T74(h, i); Console.WriteLine("T74 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T75(h, i); Console.WriteLine("T75 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T76(h, i); Console.WriteLine("T76 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T77(h, i); Console.WriteLine("T77 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T78(h, i); Console.WriteLine("T78 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T79(h, i); Console.WriteLine("T79 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T80(h, i); Console.WriteLine("T80 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T81(h, i); Console.WriteLine("T81 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T82(h, i); Console.WriteLine("T82 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T83(h, i); Console.WriteLine("T83 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T84(h, i); Console.WriteLine("T84 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T85(h, i); Console.WriteLine("T85 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T86(h, i); Console.WriteLine("T86 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T87(h, i); Console.WriteLine("T87 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T88(h, i); Console.WriteLine("T88 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T89(h, i); Console.WriteLine("T89 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T90(h, i); Console.WriteLine("T90 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T91(h, i); Console.WriteLine("T91 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T92(h, i); Console.WriteLine("T92 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T93(h, i); Console.WriteLine("T93 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T94(h, i); Console.WriteLine("T94 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T95(h, i); Console.WriteLine("T95 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T96(h, i); Console.WriteLine("T96 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T97(h, i); Console.WriteLine("T97 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T98(h, i); Console.WriteLine("T98 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T99(h, i); Console.WriteLine("T99 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T100(h, i); Console.WriteLine("T100 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T101(h, i); Console.WriteLine("T101 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T102(h, i); Console.WriteLine("T102 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T103(h, i); Console.WriteLine("T103 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T104(h, i); Console.WriteLine("T104 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T105(h, i); Console.WriteLine("T105 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T106(h, i); Console.WriteLine("T106 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T107(h, i); Console.WriteLine("T107 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T108(h, i); Console.WriteLine("T108 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T109(h, i); Console.WriteLine("T109 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T110(h, i); Console.WriteLine("T110 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T111(h, i); Console.WriteLine("T111 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T112(h, i); Console.WriteLine("T112 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T113(h, i); Console.WriteLine("T113 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T114(h, i); Console.WriteLine("T114 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T115(h, i); Console.WriteLine("T115 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T116(h, i); Console.WriteLine("T116 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T117(h, i); Console.WriteLine("T117 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T118(h, i); Console.WriteLine("T118 {0:x}", h); all ^= h; }
{ ulong h = 7; for (int i = 0; i < reps; i++) h = T119(h, i); Console.WriteLine("T119 {0:x}", h); all ^= h; }
Console.WriteLine("sum {0:x} calls of Collect {1}", all, G); } }