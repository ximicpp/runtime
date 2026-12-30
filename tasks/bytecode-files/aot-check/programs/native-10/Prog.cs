using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;

unsafe class P {
static int S = 12345, G; static int N() { S = S * 1103515245 + 12345; return S >> 8; } [UnmanagedCallersOnly] static void Collect(int i) { G++; if ((G & 63) == 0) GC.Collect(); }
[MethodImpl(MethodImplOptions.NoInlining)] static void Throw(int i) { if ((i & 1) == 0) throw new InvalidOperationException(); }
[DllImport("libunm.so", EntryPoint = "fn0")] public static extern void d0(ushort a0, double a1, float a2, I1 a3, int a4, float a5, R3 a6, double a7);
[DllImport("libunm.so", EntryPoint = "fn0", SetLastError = true)] public static extern void e0(ushort a0, double a1, float a2, I1 a3, int a4, float a5, R3 a6, double a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs0")] public static extern void s0(ushort a0, double a1, float a2, I1 a3, int a4, float a5, R3 a6, double a7);
static readonly delegate* unmanaged<ushort, double, float, I1, int, float, R3, double, void> q0 = (delegate* unmanaged<ushort, double, float, I1, int, float, R3, double, void>)NativeLibrary.GetExport(X.Lib, "fn0");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T0(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { d0(Vushort(N()), Vdouble(N()), Vfloat(N()), Mk.I1(N()), Vint(N()), Vfloat(N()), Mk.R3(N()), Vdouble(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { q0(Vushort(N()), Vdouble(N()), Vfloat(N()), Mk.I1(N()), Vint(N()), Vfloat(N()), Mk.R3(N()), Vdouble(N())); h = X.H(h, X.Last()); }
  { W.w0(Vushort(N()), Vdouble(N()), Vfloat(N()), Mk.I1(N()), Vint(N()), Vfloat(N()), Mk.R3(N()), Vdouble(N())); h = X.H(h, X.Last()); }
  { W.p0(Vushort(N()), Vdouble(N()), Vfloat(N()), Mk.I1(N()), Vint(N()), Vfloat(N()), Mk.R3(N()), Vdouble(N())); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { W.li0(Vushort(N()), Vdouble(N()), Vfloat(N()), Mk.I1(N()), Vint(N()), Vfloat(N()), Mk.R3(N()), Vdouble(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { s0(Vushort(N()), Vdouble(N()), Vfloat(N()), Mk.I1(N()), Vint(N()), Vfloat(N()), Mk.R3(N()), Vdouble(N())); h = X.H(h, X.Last()); }
  { e0(Vushort(N()), Vdouble(N()), Vfloat(N()), Mk.I1(N()), Vint(N()), Vfloat(N()), Mk.R3(N()), Vdouble(N())); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn1")] public static extern M3 d1(R2 a0, B3 a1, ushort a2, R1 a3, R5 a4, float a5, byte a6, R4 a7, EL a8, byte a9, ES a10, F1 a11, ushort a12);
[DllImport("libunm.so", EntryPoint = "fn1", SetLastError = true)] public static extern M3 e1(R2 a0, B3 a1, ushort a2, R1 a3, R5 a4, float a5, byte a6, R4 a7, EL a8, byte a9, ES a10, F1 a11, ushort a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs1")] public static extern M3 s1(R2 a0, B3 a1, ushort a2, R1 a3, R5 a4, float a5, byte a6, R4 a7, EL a8, byte a9, ES a10, F1 a11, ushort a12);
static readonly delegate* unmanaged[Cdecl]<R2, B3, ushort, R1, R5, float, byte, R4, EL, byte, ES, F1, ushort, M3> q1 = (delegate* unmanaged[Cdecl]<R2, B3, ushort, R1, R5, float, byte, R4, EL, byte, ES, F1, ushort, M3>)NativeLibrary.GetExport(X.Lib, "fn1");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T1(ulong h, int i) { { var x = d1(Mk.R2(N()), Mk.B3(N()), Vushort(N()), Mk.R1(N()), Mk.R5(N()), Vfloat(N()), Vbyte(N()), Mk.R4(N()), VEL(N()), Vbyte(N()), VES(N()), Mk.F1(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q1(Mk.R2(N()), Mk.B3(N()), Vushort(N()), Mk.R1(N()), Mk.R5(N()), Vfloat(N()), Vbyte(N()), Mk.R4(N()), VEL(N()), Vbyte(N()), VES(N()), Mk.F1(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w1(Mk.R2(N()), Mk.B3(N()), Vushort(N()), Mk.R1(N()), Mk.R5(N()), Vfloat(N()), Vbyte(N()), Mk.R4(N()), VEL(N()), Vbyte(N()), VES(N()), Mk.F1(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p1(Mk.R2(N()), Mk.B3(N()), Vushort(N()), Mk.R1(N()), Mk.R5(N()), Vfloat(N()), Vbyte(N()), Mk.R4(N()), VEL(N()), Vbyte(N()), VES(N()), Mk.F1(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li1(Mk.R2(N()), Mk.B3(N()), Vushort(N()), Mk.R1(N()), Mk.R5(N()), Vfloat(N()), Vbyte(N()), Mk.R4(N()), VEL(N()), Vbyte(N()), VES(N()), Mk.F1(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s1(Mk.R2(N()), Mk.B3(N()), Vushort(N()), Mk.R1(N()), Mk.R5(N()), Vfloat(N()), Vbyte(N()), Mk.R4(N()), VEL(N()), Vbyte(N()), VES(N()), Mk.F1(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e1(Mk.R2(N()), Mk.B3(N()), Vushort(N()), Mk.R1(N()), Mk.R5(N()), Vfloat(N()), Vbyte(N()), Mk.R4(N()), VEL(N()), Vbyte(N()), VES(N()), Mk.F1(N()), Vushort(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn2")] public static extern R1 d2(double a0, R2 a1, D2 a2, L3 a3, R6 a4, short a5);
[DllImport("libunm.so", EntryPoint = "fn2", SetLastError = true)] public static extern R1 e2(double a0, R2 a1, D2 a2, L3 a3, R6 a4, short a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs2")] public static extern R1 s2(double a0, R2 a1, D2 a2, L3 a3, R6 a4, short a5);
static readonly delegate* unmanaged<double, R2, D2, L3, R6, short, R1> q2 = (delegate* unmanaged<double, R2, D2, L3, R6, short, R1>)NativeLibrary.GetExport(X.Lib, "fn2");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T2(ulong h, int i) { { var x = d2(Vdouble(N()), Mk.R2(N()), Mk.D2(N()), Mk.L3(N()), Mk.R6(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q2(Vdouble(N()), Mk.R2(N()), Mk.D2(N()), Mk.L3(N()), Mk.R6(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w2(Vdouble(N()), Mk.R2(N()), Mk.D2(N()), Mk.L3(N()), Mk.R6(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p2(Vdouble(N()), Mk.R2(N()), Mk.D2(N()), Mk.L3(N()), Mk.R6(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li2(Vdouble(N()), Mk.R2(N()), Mk.D2(N()), Mk.L3(N()), Mk.R6(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s2(Vdouble(N()), Mk.R2(N()), Mk.D2(N()), Mk.L3(N()), Mk.R6(N()), Vshort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e2(Vdouble(N()), Mk.R2(N()), Mk.D2(N()), Mk.L3(N()), Mk.R6(N()), Vshort(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn3")] public static extern R2 d3(B3 a0, R8 a1, M1 a2, L2 a3, float a4);
[DllImport("libunm.so", EntryPoint = "fn3", SetLastError = true)] public static extern R2 e3(B3 a0, R8 a1, M1 a2, L2 a3, float a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs3")] public static extern R2 s3(B3 a0, R8 a1, M1 a2, L2 a3, float a4);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<B3, R8, M1, L2, float, R2> q3 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<B3, R8, M1, L2, float, R2>)NativeLibrary.GetExport(X.Lib, "fs3");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T3(ulong h, int i) { { var x = d3(Mk.B3(N()), Mk.R8(N()), Mk.M1(N()), Mk.L2(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q3(Mk.B3(N()), Mk.R8(N()), Mk.M1(N()), Mk.L2(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w3(Mk.B3(N()), Mk.R8(N()), Mk.M1(N()), Mk.L2(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p3(Mk.B3(N()), Mk.R8(N()), Mk.M1(N()), Mk.L2(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li3(Mk.B3(N()), Mk.R8(N()), Mk.M1(N()), Mk.L2(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s3(Mk.B3(N()), Mk.R8(N()), Mk.M1(N()), Mk.L2(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e3(Mk.B3(N()), Mk.R8(N()), Mk.M1(N()), Mk.L2(N()), Vfloat(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn4")] public static extern R2 d4(ushort a0, EL a1, R1 a2, byte a3, R7 a4, double a5, R3 a6, int* a7);
[DllImport("libunm.so", EntryPoint = "fn4", SetLastError = true)] public static extern R2 e4(ushort a0, EL a1, R1 a2, byte a3, R7 a4, double a5, R3 a6, int* a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs4")] public static extern R2 s4(ushort a0, EL a1, R1 a2, byte a3, R7 a4, double a5, R3 a6, int* a7);
static readonly delegate* unmanaged[Stdcall]<ushort, EL, R1, byte, R7, double, R3, int*, R2> q4 = (delegate* unmanaged[Stdcall]<ushort, EL, R1, byte, R7, double, R3, int*, R2>)NativeLibrary.GetExport(X.Lib, "fn4");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T4(ulong h, int i) { { var x = d4(Vushort(N()), VEL(N()), Mk.R1(N()), Vbyte(N()), Mk.R7(N()), Vdouble(N()), Mk.R3(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q4(Vushort(N()), VEL(N()), Mk.R1(N()), Vbyte(N()), Mk.R7(N()), Vdouble(N()), Mk.R3(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w4(Vushort(N()), VEL(N()), Mk.R1(N()), Vbyte(N()), Mk.R7(N()), Vdouble(N()), Mk.R3(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p4(Vushort(N()), VEL(N()), Mk.R1(N()), Vbyte(N()), Mk.R7(N()), Vdouble(N()), Mk.R3(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li4(Vushort(N()), VEL(N()), Mk.R1(N()), Vbyte(N()), Mk.R7(N()), Vdouble(N()), Mk.R3(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s4(Vushort(N()), VEL(N()), Mk.R1(N()), Vbyte(N()), Mk.R7(N()), Vdouble(N()), Mk.R3(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e4(Vushort(N()), VEL(N()), Mk.R1(N()), Vbyte(N()), Mk.R7(N()), Vdouble(N()), Mk.R3(N()), Vintp(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn5")] public static extern R2 d5(int* a0, N1 a1);
[DllImport("libunm.so", EntryPoint = "fn5", SetLastError = true)] public static extern R2 e5(int* a0, N1 a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs5")] public static extern R2 s5(int* a0, N1 a1);
static readonly delegate* unmanaged[SuppressGCTransition]<int*, N1, R2> q5 = (delegate* unmanaged[SuppressGCTransition]<int*, N1, R2>)NativeLibrary.GetExport(X.Lib, "fs5");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T5(ulong h, int i) { { var x = d5(Vintp(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q5(Vintp(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w5(Vintp(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p5(Vintp(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li5(Vintp(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s5(Vintp(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e5(Vintp(N()), Mk.N1(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn6")] public static extern int d6();
[DllImport("libunm.so", EntryPoint = "fn6", SetLastError = true)] public static extern int e6();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs6")] public static extern int s6();
static readonly delegate* unmanaged<int> q6 = (delegate* unmanaged<int>)NativeLibrary.GetExport(X.Lib, "fn6");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T6(ulong h, int i) { { var x = d6(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q6(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w6(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p6(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li6(); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s6(); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length);
  { var x = e6(); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn7")] public static extern double d7();
[DllImport("libunm.so", EntryPoint = "fn7", SetLastError = true)] public static extern double e7();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs7")] public static extern double s7();
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<double> q7 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<double>)NativeLibrary.GetExport(X.Lib, "fs7");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T7(ulong h, int i) { { var x = d7(); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q7(); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { var x = W.w7(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p7(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li7(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s7(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = e7(); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn8")] public static extern R2 d8(EI a0);
[DllImport("libunm.so", EntryPoint = "fn8", SetLastError = true)] public static extern R2 e8(EI a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs8")] public static extern R2 s8(EI a0);
static readonly delegate* unmanaged[SuppressGCTransition]<EI, R2> q8 = (delegate* unmanaged[SuppressGCTransition]<EI, R2>)NativeLibrary.GetExport(X.Lib, "fs8");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T8(ulong h, int i) { try { { var x = d8(VEI(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = d8(VEI(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  { var x = q8(VEI(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w8(VEI(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p8(VEI(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li8(VEI(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s8(VEI(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e8(VEI(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn9")] public static extern B3 d9(double a0, EL a1);
[DllImport("libunm.so", EntryPoint = "fn9", SetLastError = true)] public static extern B3 e9(double a0, EL a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs9")] public static extern B3 s9(double a0, EL a1);
static readonly delegate* unmanaged[Stdcall]<double, EL, B3> q9 = (delegate* unmanaged[Stdcall]<double, EL, B3>)NativeLibrary.GetExport(X.Lib, "fn9");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T9(ulong h, int i) { { var x = d9(Vdouble(N()), VEL(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q9(Vdouble(N()), VEL(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w9(Vdouble(N()), VEL(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p9(Vdouble(N()), VEL(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li9(Vdouble(N()), VEL(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s9(Vdouble(N()), VEL(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o6 = new int[3]; for (int k = 0; k < 3; k++) { var x = e9(Vdouble(N()), VEL(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o6).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn10")] public static extern short d10(EB a0, double a1, EL a2, float a3);
[DllImport("libunm.so", EntryPoint = "fn10", SetLastError = true)] public static extern short e10(EB a0, double a1, EL a2, float a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs10")] public static extern short s10(EB a0, double a1, EL a2, float a3);
static readonly delegate* unmanaged[Cdecl]<EB, double, EL, float, short> q10 = (delegate* unmanaged[Cdecl]<EB, double, EL, float, short>)NativeLibrary.GetExport(X.Lib, "fn10");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T10(ulong h, int i) { { var x = d10(VEB(N()), Vdouble(N()), VEL(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q10(VEB(N()), Vdouble(N()), VEL(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w10(VEB(N()), Vdouble(N()), VEL(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  try { { var x = W.p10(VEB(N()), Vdouble(N()), VEL(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = W.p10(VEB(N()), Vdouble(N()), VEL(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); } }
  { var x = W.li10(VEB(N()), Vdouble(N()), VEL(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s10(VEB(N()), Vdouble(N()), VEL(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = e10(VEB(N()), Vdouble(N()), VEL(N()), Vfloat(N())); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn11")] public static extern R8 d11(double a0, int* a1, sbyte a2);
[DllImport("libunm.so", EntryPoint = "fn11", SetLastError = true)] public static extern R8 e11(double a0, int* a1, sbyte a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs11")] public static extern R8 s11(double a0, int* a1, sbyte a2);
static readonly delegate* unmanaged[SuppressGCTransition]<double, int*, sbyte, R8> q11 = (delegate* unmanaged[SuppressGCTransition]<double, int*, sbyte, R8>)NativeLibrary.GetExport(X.Lib, "fs11");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T11(ulong h, int i) { try { { var x = d11(Vdouble(N()), Vintp(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = q11(Vdouble(N()), Vintp(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w11(Vdouble(N()), Vintp(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p11(Vdouble(N()), Vintp(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li11(Vdouble(N()), Vintp(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s11(Vdouble(N()), Vintp(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e11(Vdouble(N()), Vintp(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn12")] public static extern long d12(float a0, EL a1, R5 a2, ES a3);
[DllImport("libunm.so", EntryPoint = "fn12", SetLastError = true)] public static extern long e12(float a0, EL a1, R5 a2, ES a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs12")] public static extern long s12(float a0, EL a1, R5 a2, ES a3);
static readonly delegate* unmanaged[Cdecl]<float, EL, R5, ES, long> q12 = (delegate* unmanaged[Cdecl]<float, EL, R5, ES, long>)NativeLibrary.GetExport(X.Lib, "fn12");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T12(ulong h, int i) { { var x = d12(Vfloat(N()), VEL(N()), Mk.R5(N()), VES(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q12(Vfloat(N()), VEL(N()), Mk.R5(N()), VES(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w12(Vfloat(N()), VEL(N()), Mk.R5(N()), VES(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p12(Vfloat(N()), VEL(N()), Mk.R5(N()), VES(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li12(Vfloat(N()), VEL(N()), Mk.R5(N()), VES(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  try { { var x = s12(Vfloat(N()), VEL(N()), Mk.R5(N()), VES(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = e12(Vfloat(N()), VEL(N()), Mk.R5(N()), VES(N())); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn13")] public static extern void d13(R1 a0, R5 a1, float a2, short a3);
[DllImport("libunm.so", EntryPoint = "fn13", SetLastError = true)] public static extern void e13(R1 a0, R5 a1, float a2, short a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs13")] public static extern void s13(R1 a0, R5 a1, float a2, short a3);
static readonly delegate* unmanaged[SuppressGCTransition]<R1, R5, float, short, void> q13 = (delegate* unmanaged[SuppressGCTransition]<R1, R5, float, short, void>)NativeLibrary.GetExport(X.Lib, "fs13");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T13(ulong h, int i) { { d13(Mk.R1(N()), Mk.R5(N()), Vfloat(N()), Vshort(N())); h = X.H(h, X.Last()); }
  { q13(Mk.R1(N()), Mk.R5(N()), Vfloat(N()), Vshort(N())); h = X.H(h, X.Last()); }
  { W.w13(Mk.R1(N()), Mk.R5(N()), Vfloat(N()), Vshort(N())); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { W.p13(Mk.R1(N()), Mk.R5(N()), Vfloat(N()), Vshort(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { W.li13(Mk.R1(N()), Mk.R5(N()), Vfloat(N()), Vshort(N())); h = X.H(h, X.Last()); }
  try { { s13(Mk.R1(N()), Mk.R5(N()), Vfloat(N()), Vshort(N())); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { e13(Mk.R1(N()), Mk.R5(N()), Vfloat(N()), Vshort(N())); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn14")] public static extern L3 d14(float a0, int a1, ulong a2);
[DllImport("libunm.so", EntryPoint = "fn14", SetLastError = true)] public static extern L3 e14(float a0, int a1, ulong a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs14")] public static extern L3 s14(float a0, int a1, ulong a2);
static readonly delegate* unmanaged[Cdecl]<float, int, ulong, L3> q14 = (delegate* unmanaged[Cdecl]<float, int, ulong, L3>)NativeLibrary.GetExport(X.Lib, "fn14");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T14(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d14(Vfloat(N()), Vint(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q14(Vfloat(N()), Vint(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w14(Vfloat(N()), Vint(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  try { { var x = W.p14(Vfloat(N()), Vint(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.li14(Vfloat(N()), Vint(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s14(Vfloat(N()), Vint(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e14(Vfloat(N()), Vint(N()), Vulong(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn15")] public static extern M3 d15(ulong a0, float a1, R5 a2, float a3, R5 a4, double a5, nint a6, N1 a7, EI a8, L2 a9);
[DllImport("libunm.so", EntryPoint = "fn15", SetLastError = true)] public static extern M3 e15(ulong a0, float a1, R5 a2, float a3, R5 a4, double a5, nint a6, N1 a7, EI a8, L2 a9);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs15")] public static extern M3 s15(ulong a0, float a1, R5 a2, float a3, R5 a4, double a5, nint a6, N1 a7, EI a8, L2 a9);
static readonly delegate* unmanaged<ulong, float, R5, float, R5, double, nint, N1, EI, L2, M3> q15 = (delegate* unmanaged<ulong, float, R5, float, R5, double, nint, N1, EI, L2, M3>)NativeLibrary.GetExport(X.Lib, "fn15");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T15(ulong h, int i) { { var x = d15(Vulong(N()), Vfloat(N()), Mk.R5(N()), Vfloat(N()), Mk.R5(N()), Vdouble(N()), Vnint(N()), Mk.N1(N()), VEI(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = q15(Vulong(N()), Vfloat(N()), Mk.R5(N()), Vfloat(N()), Mk.R5(N()), Vdouble(N()), Vnint(N()), Mk.N1(N()), VEI(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.w15(Vulong(N()), Vfloat(N()), Mk.R5(N()), Vfloat(N()), Mk.R5(N()), Vdouble(N()), Vnint(N()), Mk.N1(N()), VEI(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p15(Vulong(N()), Vfloat(N()), Mk.R5(N()), Vfloat(N()), Mk.R5(N()), Vdouble(N()), Vnint(N()), Mk.N1(N()), VEI(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li15(Vulong(N()), Vfloat(N()), Mk.R5(N()), Vfloat(N()), Mk.R5(N()), Vdouble(N()), Vnint(N()), Mk.N1(N()), VEI(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s15(Vulong(N()), Vfloat(N()), Mk.R5(N()), Vfloat(N()), Mk.R5(N()), Vdouble(N()), Vnint(N()), Mk.N1(N()), VEI(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = e15(Vulong(N()), Vfloat(N()), Mk.R5(N()), Vfloat(N()), Mk.R5(N()), Vdouble(N()), Vnint(N()), Mk.N1(N()), VEI(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = e15(Vulong(N()), Vfloat(N()), Mk.R5(N()), Vfloat(N()), Mk.R5(N()), Vdouble(N()), Vnint(N()), Mk.N1(N()), VEI(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } } finally { { var x = e15(Vulong(N()), Vfloat(N()), Mk.R5(N()), Vfloat(N()), Mk.R5(N()), Vdouble(N()), Vnint(N()), Mk.N1(N()), VEI(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } } return h; }
[DllImport("libunm.so", EntryPoint = "fn16")] public static extern V3 d16(int a0, double a1, double a2);
[DllImport("libunm.so", EntryPoint = "fn16", SetLastError = true)] public static extern V3 e16(int a0, double a1, double a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs16")] public static extern V3 s16(int a0, double a1, double a2);
static readonly delegate* unmanaged[SuppressGCTransition]<int, double, double, V3> q16 = (delegate* unmanaged[SuppressGCTransition]<int, double, double, V3>)NativeLibrary.GetExport(X.Lib, "fs16");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T16(ulong h, int i) { { var x = d16(Vint(N()), Vdouble(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q16(Vint(N()), Vdouble(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w16(Vint(N()), Vdouble(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p16(Vint(N()), Vdouble(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li16(Vint(N()), Vdouble(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s16(Vint(N()), Vdouble(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = e16(Vint(N()), Vdouble(N()), Vdouble(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = e16(Vint(N()), Vdouble(N()), Vdouble(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn17")] public static extern nint d17(L2 a0, double a1, double a2, double a3, long a4);
[DllImport("libunm.so", EntryPoint = "fn17", SetLastError = true)] public static extern nint e17(L2 a0, double a1, double a2, double a3, long a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs17")] public static extern nint s17(L2 a0, double a1, double a2, double a3, long a4);
static readonly delegate* unmanaged[Stdcall]<L2, double, double, double, long, nint> q17 = (delegate* unmanaged[Stdcall]<L2, double, double, double, long, nint>)NativeLibrary.GetExport(X.Lib, "fn17");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T17(ulong h, int i) { { var x = d17(Mk.L2(N()), Vdouble(N()), Vdouble(N()), Vdouble(N()), Vlong(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q17(Mk.L2(N()), Vdouble(N()), Vdouble(N()), Vdouble(N()), Vlong(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w17(Mk.L2(N()), Vdouble(N()), Vdouble(N()), Vdouble(N()), Vlong(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p17(Mk.L2(N()), Vdouble(N()), Vdouble(N()), Vdouble(N()), Vlong(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li17(Mk.L2(N()), Vdouble(N()), Vdouble(N()), Vdouble(N()), Vlong(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s17(Mk.L2(N()), Vdouble(N()), Vdouble(N()), Vdouble(N()), Vlong(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = e17(Mk.L2(N()), Vdouble(N()), Vdouble(N()), Vdouble(N()), Vlong(N())); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn18")] public static extern R5 d18(EB a0, int* a1, int* a2, int a3, M1 a4, byte a5, double a6, float a7, L3 a8, V3 a9, R9 a10, N1 a11, R4 a12);
[DllImport("libunm.so", EntryPoint = "fn18", SetLastError = true)] public static extern R5 e18(EB a0, int* a1, int* a2, int a3, M1 a4, byte a5, double a6, float a7, L3 a8, V3 a9, R9 a10, N1 a11, R4 a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs18")] public static extern R5 s18(EB a0, int* a1, int* a2, int a3, M1 a4, byte a5, double a6, float a7, L3 a8, V3 a9, R9 a10, N1 a11, R4 a12);
static readonly delegate* unmanaged<EB, int*, int*, int, M1, byte, double, float, L3, V3, R9, N1, R4, R5> q18 = (delegate* unmanaged<EB, int*, int*, int, M1, byte, double, float, L3, V3, R9, N1, R4, R5>)NativeLibrary.GetExport(X.Lib, "fn18");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T18(ulong h, int i) { { var x = d18(VEB(N()), Vintp(N()), Vintp(N()), Vint(N()), Mk.M1(N()), Vbyte(N()), Vdouble(N()), Vfloat(N()), Mk.L3(N()), Mk.V3(N()), Mk.R9(N()), Mk.N1(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q18(VEB(N()), Vintp(N()), Vintp(N()), Vint(N()), Mk.M1(N()), Vbyte(N()), Vdouble(N()), Vfloat(N()), Mk.L3(N()), Mk.V3(N()), Mk.R9(N()), Mk.N1(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w18(VEB(N()), Vintp(N()), Vintp(N()), Vint(N()), Mk.M1(N()), Vbyte(N()), Vdouble(N()), Vfloat(N()), Mk.L3(N()), Mk.V3(N()), Mk.R9(N()), Mk.N1(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p18(VEB(N()), Vintp(N()), Vintp(N()), Vint(N()), Mk.M1(N()), Vbyte(N()), Vdouble(N()), Vfloat(N()), Mk.L3(N()), Mk.V3(N()), Mk.R9(N()), Mk.N1(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li18(VEB(N()), Vintp(N()), Vintp(N()), Vint(N()), Mk.M1(N()), Vbyte(N()), Vdouble(N()), Vfloat(N()), Mk.L3(N()), Mk.V3(N()), Mk.R9(N()), Mk.N1(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s18(VEB(N()), Vintp(N()), Vintp(N()), Vint(N()), Mk.M1(N()), Vbyte(N()), Vdouble(N()), Vfloat(N()), Mk.L3(N()), Mk.V3(N()), Mk.R9(N()), Mk.N1(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e18(VEB(N()), Vintp(N()), Vintp(N()), Vint(N()), Mk.M1(N()), Vbyte(N()), Vdouble(N()), Vfloat(N()), Mk.L3(N()), Mk.V3(N()), Mk.R9(N()), Mk.N1(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn19")] public static extern B3 d19(I1 a0, R4 a1, R4 a2, EI a3, V3 a4, double a5, R4 a6, double a7, R6 a8, F1 a9, M2 a10, sbyte a11, float a12);
[DllImport("libunm.so", EntryPoint = "fn19", SetLastError = true)] public static extern B3 e19(I1 a0, R4 a1, R4 a2, EI a3, V3 a4, double a5, R4 a6, double a7, R6 a8, F1 a9, M2 a10, sbyte a11, float a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs19")] public static extern B3 s19(I1 a0, R4 a1, R4 a2, EI a3, V3 a4, double a5, R4 a6, double a7, R6 a8, F1 a9, M2 a10, sbyte a11, float a12);
static readonly delegate* unmanaged<I1, R4, R4, EI, V3, double, R4, double, R6, F1, M2, sbyte, float, B3> q19 = (delegate* unmanaged<I1, R4, R4, EI, V3, double, R4, double, R6, F1, M2, sbyte, float, B3>)NativeLibrary.GetExport(X.Lib, "fn19");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T19(ulong h, int i) { { var x = d19(Mk.I1(N()), Mk.R4(N()), Mk.R4(N()), VEI(N()), Mk.V3(N()), Vdouble(N()), Mk.R4(N()), Vdouble(N()), Mk.R6(N()), Mk.F1(N()), Mk.M2(N()), Vsbyte(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q19(Mk.I1(N()), Mk.R4(N()), Mk.R4(N()), VEI(N()), Mk.V3(N()), Vdouble(N()), Mk.R4(N()), Vdouble(N()), Mk.R6(N()), Mk.F1(N()), Mk.M2(N()), Vsbyte(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w19(Mk.I1(N()), Mk.R4(N()), Mk.R4(N()), VEI(N()), Mk.V3(N()), Vdouble(N()), Mk.R4(N()), Vdouble(N()), Mk.R6(N()), Mk.F1(N()), Mk.M2(N()), Vsbyte(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p19(Mk.I1(N()), Mk.R4(N()), Mk.R4(N()), VEI(N()), Mk.V3(N()), Vdouble(N()), Mk.R4(N()), Vdouble(N()), Mk.R6(N()), Mk.F1(N()), Mk.M2(N()), Vsbyte(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  try { { var x = W.li19(Mk.I1(N()), Mk.R4(N()), Mk.R4(N()), VEI(N()), Mk.V3(N()), Vdouble(N()), Mk.R4(N()), Vdouble(N()), Mk.R6(N()), Mk.F1(N()), Mk.M2(N()), Vsbyte(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.li19(Mk.I1(N()), Mk.R4(N()), Mk.R4(N()), VEI(N()), Mk.V3(N()), Vdouble(N()), Mk.R4(N()), Vdouble(N()), Mk.R6(N()), Mk.F1(N()), Mk.M2(N()), Vsbyte(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  { var x = s19(Mk.I1(N()), Mk.R4(N()), Mk.R4(N()), VEI(N()), Mk.V3(N()), Vdouble(N()), Mk.R4(N()), Vdouble(N()), Mk.R6(N()), Mk.F1(N()), Mk.M2(N()), Vsbyte(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = e19(Mk.I1(N()), Mk.R4(N()), Mk.R4(N()), VEI(N()), Mk.V3(N()), Vdouble(N()), Mk.R4(N()), Vdouble(N()), Mk.R6(N()), Mk.F1(N()), Mk.M2(N()), Vsbyte(N()), Vfloat(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn20")] public static extern void d20(double a0);
[DllImport("libunm.so", EntryPoint = "fn20", SetLastError = true)] public static extern void e20(double a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs20")] public static extern void s20(double a0);
static readonly delegate* unmanaged[Stdcall]<double, void> q20 = (delegate* unmanaged[Stdcall]<double, void>)NativeLibrary.GetExport(X.Lib, "fn20");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T20(ulong h, int i) { { d20(Vdouble(N())); h = X.H(h, X.Last()); }
  { q20(Vdouble(N())); h = X.H(h, X.Last()); }
  try { { W.w20(Vdouble(N())); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { W.p20(Vdouble(N())); h = X.H(h, X.Last()); }
  { W.li20(Vdouble(N())); h = X.H(h, X.Last()); }
  { s20(Vdouble(N())); h = X.H(h, X.Last()); }
  { e20(Vdouble(N())); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn21")] public static extern R6 d21(double a0, double a1, short a2, double a3, uint a4, float a5, float a6, R6 a7);
[DllImport("libunm.so", EntryPoint = "fn21", SetLastError = true)] public static extern R6 e21(double a0, double a1, short a2, double a3, uint a4, float a5, float a6, R6 a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs21")] public static extern R6 s21(double a0, double a1, short a2, double a3, uint a4, float a5, float a6, R6 a7);
static readonly delegate* unmanaged[Stdcall]<double, double, short, double, uint, float, float, R6, R6> q21 = (delegate* unmanaged[Stdcall]<double, double, short, double, uint, float, float, R6, R6>)NativeLibrary.GetExport(X.Lib, "fn21");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T21(ulong h, int i) { { var x = d21(Vdouble(N()), Vdouble(N()), Vshort(N()), Vdouble(N()), Vuint(N()), Vfloat(N()), Vfloat(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q21(Vdouble(N()), Vdouble(N()), Vshort(N()), Vdouble(N()), Vuint(N()), Vfloat(N()), Vfloat(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w21(Vdouble(N()), Vdouble(N()), Vshort(N()), Vdouble(N()), Vuint(N()), Vfloat(N()), Vfloat(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p21(Vdouble(N()), Vdouble(N()), Vshort(N()), Vdouble(N()), Vuint(N()), Vfloat(N()), Vfloat(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li21(Vdouble(N()), Vdouble(N()), Vshort(N()), Vdouble(N()), Vuint(N()), Vfloat(N()), Vfloat(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s21(Vdouble(N()), Vdouble(N()), Vshort(N()), Vdouble(N()), Vuint(N()), Vfloat(N()), Vfloat(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e21(Vdouble(N()), Vdouble(N()), Vshort(N()), Vdouble(N()), Vuint(N()), Vfloat(N()), Vfloat(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn22")] public static extern M2 d22(ushort a0, int* a1);
[DllImport("libunm.so", EntryPoint = "fn22", SetLastError = true)] public static extern M2 e22(ushort a0, int* a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs22")] public static extern M2 s22(ushort a0, int* a1);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<ushort, int*, M2> q22 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<ushort, int*, M2>)NativeLibrary.GetExport(X.Lib, "fs22");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T22(ulong h, int i) { { var x = d22(Vushort(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q22(Vushort(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { var x = W.w22(Vushort(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p22(Vushort(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li22(Vushort(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s22(Vushort(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e22(Vushort(N()), Vintp(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn23")] public static extern void d23(int* a0, double a1, L3 a2, ushort a3, F1 a4);
[DllImport("libunm.so", EntryPoint = "fn23", SetLastError = true)] public static extern void e23(int* a0, double a1, L3 a2, ushort a3, F1 a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs23")] public static extern void s23(int* a0, double a1, L3 a2, ushort a3, F1 a4);
static readonly delegate* unmanaged[Thiscall]<int*, double, L3, ushort, F1, void> q23 = (delegate* unmanaged[Thiscall]<int*, double, L3, ushort, F1, void>)NativeLibrary.GetExport(X.Lib, "fn23");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T23(ulong h, int i) { { d23(Vintp(N()), Vdouble(N()), Mk.L3(N()), Vushort(N()), Mk.F1(N())); h = X.H(h, X.Last()); }
  { q23(Vintp(N()), Vdouble(N()), Mk.L3(N()), Vushort(N()), Mk.F1(N())); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { W.w23(Vintp(N()), Vdouble(N()), Mk.L3(N()), Vushort(N()), Mk.F1(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { W.p23(Vintp(N()), Vdouble(N()), Mk.L3(N()), Vushort(N()), Mk.F1(N())); h = X.H(h, X.Last()); }
  try { { W.li23(Vintp(N()), Vdouble(N()), Mk.L3(N()), Vushort(N()), Mk.F1(N())); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { W.li23(Vintp(N()), Vdouble(N()), Mk.L3(N()), Vushort(N()), Mk.F1(N())); h = X.H(h, X.Last()); } } finally {  }
  { s23(Vintp(N()), Vdouble(N()), Mk.L3(N()), Vushort(N()), Mk.F1(N())); h = X.H(h, X.Last()); }
  { e23(Vintp(N()), Vdouble(N()), Mk.L3(N()), Vushort(N()), Mk.F1(N())); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn24")] public static extern M3 d24(float a0, V3 a1, double a2, I1 a3, float a4, double a5, uint a6, short a7, short a8, int* a9, double a10, long a11, byte a12);
[DllImport("libunm.so", EntryPoint = "fn24", SetLastError = true)] public static extern M3 e24(float a0, V3 a1, double a2, I1 a3, float a4, double a5, uint a6, short a7, short a8, int* a9, double a10, long a11, byte a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs24")] public static extern M3 s24(float a0, V3 a1, double a2, I1 a3, float a4, double a5, uint a6, short a7, short a8, int* a9, double a10, long a11, byte a12);
static readonly delegate* unmanaged[SuppressGCTransition]<float, V3, double, I1, float, double, uint, short, short, int*, double, long, byte, M3> q24 = (delegate* unmanaged[SuppressGCTransition]<float, V3, double, I1, float, double, uint, short, short, int*, double, long, byte, M3>)NativeLibrary.GetExport(X.Lib, "fs24");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T24(ulong h, int i) { { var x = d24(Vfloat(N()), Mk.V3(N()), Vdouble(N()), Mk.I1(N()), Vfloat(N()), Vdouble(N()), Vuint(N()), Vshort(N()), Vshort(N()), Vintp(N()), Vdouble(N()), Vlong(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q24(Vfloat(N()), Mk.V3(N()), Vdouble(N()), Mk.I1(N()), Vfloat(N()), Vdouble(N()), Vuint(N()), Vshort(N()), Vshort(N()), Vintp(N()), Vdouble(N()), Vlong(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w24(Vfloat(N()), Mk.V3(N()), Vdouble(N()), Mk.I1(N()), Vfloat(N()), Vdouble(N()), Vuint(N()), Vshort(N()), Vshort(N()), Vintp(N()), Vdouble(N()), Vlong(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p24(Vfloat(N()), Mk.V3(N()), Vdouble(N()), Mk.I1(N()), Vfloat(N()), Vdouble(N()), Vuint(N()), Vshort(N()), Vshort(N()), Vintp(N()), Vdouble(N()), Vlong(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li24(Vfloat(N()), Mk.V3(N()), Vdouble(N()), Mk.I1(N()), Vfloat(N()), Vdouble(N()), Vuint(N()), Vshort(N()), Vshort(N()), Vintp(N()), Vdouble(N()), Vlong(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s24(Vfloat(N()), Mk.V3(N()), Vdouble(N()), Mk.I1(N()), Vfloat(N()), Vdouble(N()), Vuint(N()), Vshort(N()), Vshort(N()), Vintp(N()), Vdouble(N()), Vlong(N()), Vbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e24(Vfloat(N()), Mk.V3(N()), Vdouble(N()), Mk.I1(N()), Vfloat(N()), Vdouble(N()), Vuint(N()), Vshort(N()), Vshort(N()), Vintp(N()), Vdouble(N()), Vlong(N()), Vbyte(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn25")] public static extern D2 d25(float a0, EL a1, R2 a2, double a3);
[DllImport("libunm.so", EntryPoint = "fn25", SetLastError = true)] public static extern D2 e25(float a0, EL a1, R2 a2, double a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs25")] public static extern D2 s25(float a0, EL a1, R2 a2, double a3);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<float, EL, R2, double, D2> q25 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<float, EL, R2, double, D2>)NativeLibrary.GetExport(X.Lib, "fs25");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T25(ulong h, int i) { { var x = d25(Vfloat(N()), VEL(N()), Mk.R2(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q25(Vfloat(N()), VEL(N()), Mk.R2(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w25(Vfloat(N()), VEL(N()), Mk.R2(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  try { { var x = W.p25(Vfloat(N()), VEL(N()), Mk.R2(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = W.p25(Vfloat(N()), VEL(N()), Mk.R2(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  { var x = W.li25(Vfloat(N()), VEL(N()), Mk.R2(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s25(Vfloat(N()), VEL(N()), Mk.R2(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e25(Vfloat(N()), VEL(N()), Mk.R2(N()), Vdouble(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn26")] public static extern R8 d26();
[DllImport("libunm.so", EntryPoint = "fn26", SetLastError = true)] public static extern R8 e26();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs26")] public static extern R8 s26();
static readonly delegate* unmanaged[Stdcall]<R8> q26 = (delegate* unmanaged[Stdcall]<R8>)NativeLibrary.GetExport(X.Lib, "fn26");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T26(ulong h, int i) { { var x = d26(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q26(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w26(); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.p26(); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.li26(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s26(); h = x.H(h); h = X.H(h, X.Last()); }
  object o6 = new int[3]; for (int k = 0; k < 3; k++) { var x = e26(); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o6).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn27")] public static extern R6 d27(byte a0, double a1, M3 a2, int* a3, V4 a4, ushort a5);
[DllImport("libunm.so", EntryPoint = "fn27", SetLastError = true)] public static extern R6 e27(byte a0, double a1, M3 a2, int* a3, V4 a4, ushort a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs27")] public static extern R6 s27(byte a0, double a1, M3 a2, int* a3, V4 a4, ushort a5);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<byte, double, M3, int*, V4, ushort, R6> q27 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<byte, double, M3, int*, V4, ushort, R6>)NativeLibrary.GetExport(X.Lib, "fs27");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T27(ulong h, int i) { { var x = d27(Vbyte(N()), Vdouble(N()), Mk.M3(N()), Vintp(N()), Mk.V4(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q27(Vbyte(N()), Vdouble(N()), Mk.M3(N()), Vintp(N()), Mk.V4(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w27(Vbyte(N()), Vdouble(N()), Mk.M3(N()), Vintp(N()), Mk.V4(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.p27(Vbyte(N()), Vdouble(N()), Mk.M3(N()), Vintp(N()), Mk.V4(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = W.p27(Vbyte(N()), Vdouble(N()), Mk.M3(N()), Vintp(N()), Mk.V4(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  { var x = W.li27(Vbyte(N()), Vdouble(N()), Mk.M3(N()), Vintp(N()), Mk.V4(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s27(Vbyte(N()), Vdouble(N()), Mk.M3(N()), Vintp(N()), Mk.V4(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o6 = new int[3]; for (int k = 0; k < 3; k++) { var x = e27(Vbyte(N()), Vdouble(N()), Mk.M3(N()), Vintp(N()), Mk.V4(N()), Vushort(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o6).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn28")] public static extern R5 d28(M3 a0, sbyte a1, long a2, F1 a3, uint a4, R1 a5, short a6, D4 a7, I1 a8, B3 a9);
[DllImport("libunm.so", EntryPoint = "fn28", SetLastError = true)] public static extern R5 e28(M3 a0, sbyte a1, long a2, F1 a3, uint a4, R1 a5, short a6, D4 a7, I1 a8, B3 a9);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs28")] public static extern R5 s28(M3 a0, sbyte a1, long a2, F1 a3, uint a4, R1 a5, short a6, D4 a7, I1 a8, B3 a9);
static readonly delegate* unmanaged[Stdcall]<M3, sbyte, long, F1, uint, R1, short, D4, I1, B3, R5> q28 = (delegate* unmanaged[Stdcall]<M3, sbyte, long, F1, uint, R1, short, D4, I1, B3, R5>)NativeLibrary.GetExport(X.Lib, "fn28");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T28(ulong h, int i) { try { { var x = d28(Mk.M3(N()), Vsbyte(N()), Vlong(N()), Mk.F1(N()), Vuint(N()), Mk.R1(N()), Vshort(N()), Mk.D4(N()), Mk.I1(N()), Mk.B3(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = q28(Mk.M3(N()), Vsbyte(N()), Vlong(N()), Mk.F1(N()), Vuint(N()), Mk.R1(N()), Vshort(N()), Mk.D4(N()), Mk.I1(N()), Mk.B3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w28(Mk.M3(N()), Vsbyte(N()), Vlong(N()), Mk.F1(N()), Vuint(N()), Mk.R1(N()), Vshort(N()), Mk.D4(N()), Mk.I1(N()), Mk.B3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p28(Mk.M3(N()), Vsbyte(N()), Vlong(N()), Mk.F1(N()), Vuint(N()), Mk.R1(N()), Vshort(N()), Mk.D4(N()), Mk.I1(N()), Mk.B3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li28(Mk.M3(N()), Vsbyte(N()), Vlong(N()), Mk.F1(N()), Vuint(N()), Mk.R1(N()), Vshort(N()), Mk.D4(N()), Mk.I1(N()), Mk.B3(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s28(Mk.M3(N()), Vsbyte(N()), Vlong(N()), Mk.F1(N()), Vuint(N()), Mk.R1(N()), Vshort(N()), Mk.D4(N()), Mk.I1(N()), Mk.B3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e28(Mk.M3(N()), Vsbyte(N()), Vlong(N()), Mk.F1(N()), Vuint(N()), Mk.R1(N()), Vshort(N()), Mk.D4(N()), Mk.I1(N()), Mk.B3(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn29")] public static extern EB d29(int* a0, ES a1, V2 a2, V3 a3, ES a4, byte a5, byte a6, N1 a7, short a8, EL a9, F1 a10, M3 a11, int* a12);
[DllImport("libunm.so", EntryPoint = "fn29", SetLastError = true)] public static extern EB e29(int* a0, ES a1, V2 a2, V3 a3, ES a4, byte a5, byte a6, N1 a7, short a8, EL a9, F1 a10, M3 a11, int* a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs29")] public static extern EB s29(int* a0, ES a1, V2 a2, V3 a3, ES a4, byte a5, byte a6, N1 a7, short a8, EL a9, F1 a10, M3 a11, int* a12);
static readonly delegate* unmanaged[SuppressGCTransition]<int*, ES, V2, V3, ES, byte, byte, N1, short, EL, F1, M3, int*, EB> q29 = (delegate* unmanaged[SuppressGCTransition]<int*, ES, V2, V3, ES, byte, byte, N1, short, EL, F1, M3, int*, EB>)NativeLibrary.GetExport(X.Lib, "fs29");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T29(ulong h, int i) { { var x = d29(Vintp(N()), VES(N()), Mk.V2(N()), Mk.V3(N()), VES(N()), Vbyte(N()), Vbyte(N()), Mk.N1(N()), Vshort(N()), VEL(N()), Mk.F1(N()), Mk.M3(N()), Vintp(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q29(Vintp(N()), VES(N()), Mk.V2(N()), Mk.V3(N()), VES(N()), Vbyte(N()), Vbyte(N()), Mk.N1(N()), Vshort(N()), VEL(N()), Mk.F1(N()), Mk.M3(N()), Vintp(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w29(Vintp(N()), VES(N()), Mk.V2(N()), Mk.V3(N()), VES(N()), Vbyte(N()), Vbyte(N()), Mk.N1(N()), Vshort(N()), VEL(N()), Mk.F1(N()), Mk.M3(N()), Vintp(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p29(Vintp(N()), VES(N()), Mk.V2(N()), Mk.V3(N()), VES(N()), Vbyte(N()), Vbyte(N()), Mk.N1(N()), Vshort(N()), VEL(N()), Mk.F1(N()), Mk.M3(N()), Vintp(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li29(Vintp(N()), VES(N()), Mk.V2(N()), Mk.V3(N()), VES(N()), Vbyte(N()), Vbyte(N()), Mk.N1(N()), Vshort(N()), VEL(N()), Mk.F1(N()), Mk.M3(N()), Vintp(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s29(Vintp(N()), VES(N()), Mk.V2(N()), Mk.V3(N()), VES(N()), Vbyte(N()), Vbyte(N()), Mk.N1(N()), Vshort(N()), VEL(N()), Mk.F1(N()), Mk.M3(N()), Vintp(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = e29(Vintp(N()), VES(N()), Mk.V2(N()), Mk.V3(N()), VES(N()), Vbyte(N()), Vbyte(N()), Mk.N1(N()), Vshort(N()), VEL(N()), Mk.F1(N()), Mk.M3(N()), Vintp(N())); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn30")] public static extern R0 d30();
[DllImport("libunm.so", EntryPoint = "fn30", SetLastError = true)] public static extern R0 e30();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs30")] public static extern R0 s30();
static readonly delegate* unmanaged[SuppressGCTransition]<R0> q30 = (delegate* unmanaged[SuppressGCTransition]<R0>)NativeLibrary.GetExport(X.Lib, "fs30");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T30(ulong h, int i) { try { { var x = d30(); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = d30(); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  { var x = q30(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w30(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p30(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li30(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s30(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e30(); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn31")] public static extern M3 d31(EB a0, float a1, L2 a2, R0 a3, L2 a4, R2 a5, D2 a6, double a7);
[DllImport("libunm.so", EntryPoint = "fn31", SetLastError = true)] public static extern M3 e31(EB a0, float a1, L2 a2, R0 a3, L2 a4, R2 a5, D2 a6, double a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs31")] public static extern M3 s31(EB a0, float a1, L2 a2, R0 a3, L2 a4, R2 a5, D2 a6, double a7);
static readonly delegate* unmanaged[Stdcall]<EB, float, L2, R0, L2, R2, D2, double, M3> q31 = (delegate* unmanaged[Stdcall]<EB, float, L2, R0, L2, R2, D2, double, M3>)NativeLibrary.GetExport(X.Lib, "fn31");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T31(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d31(VEB(N()), Vfloat(N()), Mk.L2(N()), Mk.R0(N()), Mk.L2(N()), Mk.R2(N()), Mk.D2(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q31(VEB(N()), Vfloat(N()), Mk.L2(N()), Mk.R0(N()), Mk.L2(N()), Mk.R2(N()), Mk.D2(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w31(VEB(N()), Vfloat(N()), Mk.L2(N()), Mk.R0(N()), Mk.L2(N()), Mk.R2(N()), Mk.D2(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.p31(VEB(N()), Vfloat(N()), Mk.L2(N()), Mk.R0(N()), Mk.L2(N()), Mk.R2(N()), Mk.D2(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = W.p31(VEB(N()), Vfloat(N()), Mk.L2(N()), Mk.R0(N()), Mk.L2(N()), Mk.R2(N()), Mk.D2(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  { var x = W.li31(VEB(N()), Vfloat(N()), Mk.L2(N()), Mk.R0(N()), Mk.L2(N()), Mk.R2(N()), Mk.D2(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s31(VEB(N()), Vfloat(N()), Mk.L2(N()), Mk.R0(N()), Mk.L2(N()), Mk.R2(N()), Mk.D2(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length);
  { var x = e31(VEB(N()), Vfloat(N()), Mk.L2(N()), Mk.R0(N()), Mk.L2(N()), Mk.R2(N()), Mk.D2(N()), Vdouble(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn32")] public static extern R5 d32(double a0, R2 a1, float a2, nint a3, V3 a4);
[DllImport("libunm.so", EntryPoint = "fn32", SetLastError = true)] public static extern R5 e32(double a0, R2 a1, float a2, nint a3, V3 a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs32")] public static extern R5 s32(double a0, R2 a1, float a2, nint a3, V3 a4);
static readonly delegate* unmanaged<double, R2, float, nint, V3, R5> q32 = (delegate* unmanaged<double, R2, float, nint, V3, R5>)NativeLibrary.GetExport(X.Lib, "fn32");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T32(ulong h, int i) { { var x = d32(Vdouble(N()), Mk.R2(N()), Vfloat(N()), Vnint(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q32(Vdouble(N()), Mk.R2(N()), Vfloat(N()), Vnint(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w32(Vdouble(N()), Mk.R2(N()), Vfloat(N()), Vnint(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p32(Vdouble(N()), Mk.R2(N()), Vfloat(N()), Vnint(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li32(Vdouble(N()), Mk.R2(N()), Vfloat(N()), Vnint(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s32(Vdouble(N()), Mk.R2(N()), Vfloat(N()), Vnint(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = e32(Vdouble(N()), Mk.R2(N()), Vfloat(N()), Vnint(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = e32(Vdouble(N()), Mk.R2(N()), Vfloat(N()), Vnint(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } } finally { { var x = e32(Vdouble(N()), Mk.R2(N()), Vfloat(N()), Vnint(N()), Mk.V3(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } } return h; }
[DllImport("libunm.so", EntryPoint = "fn33")] public static extern D4 d33();
[DllImport("libunm.so", EntryPoint = "fn33", SetLastError = true)] public static extern D4 e33();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs33")] public static extern D4 s33();
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<D4> q33 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<D4>)NativeLibrary.GetExport(X.Lib, "fs33");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T33(ulong h, int i) { { var x = d33(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q33(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w33(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p33(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li33(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s33(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e33(); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn34")] public static extern D2 d34(V2 a0, float a1, double a2, short a3, short a4, R5 a5);
[DllImport("libunm.so", EntryPoint = "fn34", SetLastError = true)] public static extern D2 e34(V2 a0, float a1, double a2, short a3, short a4, R5 a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs34")] public static extern D2 s34(V2 a0, float a1, double a2, short a3, short a4, R5 a5);
static readonly delegate* unmanaged[Stdcall]<V2, float, double, short, short, R5, D2> q34 = (delegate* unmanaged[Stdcall]<V2, float, double, short, short, R5, D2>)NativeLibrary.GetExport(X.Lib, "fn34");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T34(ulong h, int i) { { var x = d34(Mk.V2(N()), Vfloat(N()), Vdouble(N()), Vshort(N()), Vshort(N()), Mk.R5(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q34(Mk.V2(N()), Vfloat(N()), Vdouble(N()), Vshort(N()), Vshort(N()), Mk.R5(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w34(Mk.V2(N()), Vfloat(N()), Vdouble(N()), Vshort(N()), Vshort(N()), Mk.R5(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p34(Mk.V2(N()), Vfloat(N()), Vdouble(N()), Vshort(N()), Vshort(N()), Mk.R5(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.li34(Mk.V2(N()), Vfloat(N()), Vdouble(N()), Vshort(N()), Vshort(N()), Mk.R5(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.li34(Mk.V2(N()), Vfloat(N()), Vdouble(N()), Vshort(N()), Vshort(N()), Mk.R5(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally { { var x = W.li34(Mk.V2(N()), Vfloat(N()), Vdouble(N()), Vshort(N()), Vshort(N()), Mk.R5(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  { var x = s34(Mk.V2(N()), Vfloat(N()), Vdouble(N()), Vshort(N()), Vshort(N()), Mk.R5(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e34(Mk.V2(N()), Vfloat(N()), Vdouble(N()), Vshort(N()), Vshort(N()), Mk.R5(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn35")] public static extern L3 d35(R7 a0, float a1);
[DllImport("libunm.so", EntryPoint = "fn35", SetLastError = true)] public static extern L3 e35(R7 a0, float a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs35")] public static extern L3 s35(R7 a0, float a1);
static readonly delegate* unmanaged[Stdcall]<R7, float, L3> q35 = (delegate* unmanaged[Stdcall]<R7, float, L3>)NativeLibrary.GetExport(X.Lib, "fn35");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T35(ulong h, int i) { { var x = d35(Mk.R7(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q35(Mk.R7(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w35(Mk.R7(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.p35(Mk.R7(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li35(Mk.R7(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s35(Mk.R7(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e35(Mk.R7(N()), Vfloat(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn36")] public static extern V4 d36(double a0, ulong a1);
[DllImport("libunm.so", EntryPoint = "fn36", SetLastError = true)] public static extern V4 e36(double a0, ulong a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs36")] public static extern V4 s36(double a0, ulong a1);
static readonly delegate* unmanaged[SuppressGCTransition]<double, ulong, V4> q36 = (delegate* unmanaged[SuppressGCTransition]<double, ulong, V4>)NativeLibrary.GetExport(X.Lib, "fs36");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T36(ulong h, int i) { try { { var x = d36(Vdouble(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = d36(Vdouble(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally { { var x = d36(Vdouble(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  { var x = q36(Vdouble(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w36(Vdouble(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p36(Vdouble(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li36(Vdouble(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s36(Vdouble(N()), Vulong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e36(Vdouble(N()), Vulong(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn37")] public static extern R1 d37(EI a0, int* a1, R6 a2, EB a3, short a4, V3 a5, float a6, double a7, EL a8, EL a9, sbyte a10, V2 a11, long a12);
[DllImport("libunm.so", EntryPoint = "fn37", SetLastError = true)] public static extern R1 e37(EI a0, int* a1, R6 a2, EB a3, short a4, V3 a5, float a6, double a7, EL a8, EL a9, sbyte a10, V2 a11, long a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs37")] public static extern R1 s37(EI a0, int* a1, R6 a2, EB a3, short a4, V3 a5, float a6, double a7, EL a8, EL a9, sbyte a10, V2 a11, long a12);
static readonly delegate* unmanaged[Cdecl]<EI, int*, R6, EB, short, V3, float, double, EL, EL, sbyte, V2, long, R1> q37 = (delegate* unmanaged[Cdecl]<EI, int*, R6, EB, short, V3, float, double, EL, EL, sbyte, V2, long, R1>)NativeLibrary.GetExport(X.Lib, "fn37");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T37(ulong h, int i) { { var x = d37(VEI(N()), Vintp(N()), Mk.R6(N()), VEB(N()), Vshort(N()), Mk.V3(N()), Vfloat(N()), Vdouble(N()), VEL(N()), VEL(N()), Vsbyte(N()), Mk.V2(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q37(VEI(N()), Vintp(N()), Mk.R6(N()), VEB(N()), Vshort(N()), Mk.V3(N()), Vfloat(N()), Vdouble(N()), VEL(N()), VEL(N()), Vsbyte(N()), Mk.V2(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w37(VEI(N()), Vintp(N()), Mk.R6(N()), VEB(N()), Vshort(N()), Mk.V3(N()), Vfloat(N()), Vdouble(N()), VEL(N()), VEL(N()), Vsbyte(N()), Mk.V2(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p37(VEI(N()), Vintp(N()), Mk.R6(N()), VEB(N()), Vshort(N()), Mk.V3(N()), Vfloat(N()), Vdouble(N()), VEL(N()), VEL(N()), Vsbyte(N()), Mk.V2(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li37(VEI(N()), Vintp(N()), Mk.R6(N()), VEB(N()), Vshort(N()), Mk.V3(N()), Vfloat(N()), Vdouble(N()), VEL(N()), VEL(N()), Vsbyte(N()), Mk.V2(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s37(VEI(N()), Vintp(N()), Mk.R6(N()), VEB(N()), Vshort(N()), Mk.V3(N()), Vfloat(N()), Vdouble(N()), VEL(N()), VEL(N()), Vsbyte(N()), Mk.V2(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e37(VEI(N()), Vintp(N()), Mk.R6(N()), VEB(N()), Vshort(N()), Mk.V3(N()), Vfloat(N()), Vdouble(N()), VEL(N()), VEL(N()), Vsbyte(N()), Mk.V2(N()), Vlong(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn38")] public static extern R5 d38(EB a0, byte a1, M2 a2, long a3, R9 a4, R6 a5, float a6, EB a7, D4 a8, ushort a9, double a10, double a11, ushort a12);
[DllImport("libunm.so", EntryPoint = "fn38", SetLastError = true)] public static extern R5 e38(EB a0, byte a1, M2 a2, long a3, R9 a4, R6 a5, float a6, EB a7, D4 a8, ushort a9, double a10, double a11, ushort a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs38")] public static extern R5 s38(EB a0, byte a1, M2 a2, long a3, R9 a4, R6 a5, float a6, EB a7, D4 a8, ushort a9, double a10, double a11, ushort a12);
static readonly delegate* unmanaged<EB, byte, M2, long, R9, R6, float, EB, D4, ushort, double, double, ushort, R5> q38 = (delegate* unmanaged<EB, byte, M2, long, R9, R6, float, EB, D4, ushort, double, double, ushort, R5>)NativeLibrary.GetExport(X.Lib, "fn38");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T38(ulong h, int i) { { var x = d38(VEB(N()), Vbyte(N()), Mk.M2(N()), Vlong(N()), Mk.R9(N()), Mk.R6(N()), Vfloat(N()), VEB(N()), Mk.D4(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q38(VEB(N()), Vbyte(N()), Mk.M2(N()), Vlong(N()), Mk.R9(N()), Mk.R6(N()), Vfloat(N()), VEB(N()), Mk.D4(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w38(VEB(N()), Vbyte(N()), Mk.M2(N()), Vlong(N()), Mk.R9(N()), Mk.R6(N()), Vfloat(N()), VEB(N()), Mk.D4(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p38(VEB(N()), Vbyte(N()), Mk.M2(N()), Vlong(N()), Mk.R9(N()), Mk.R6(N()), Vfloat(N()), VEB(N()), Mk.D4(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.li38(VEB(N()), Vbyte(N()), Mk.M2(N()), Vlong(N()), Mk.R9(N()), Mk.R6(N()), Vfloat(N()), VEB(N()), Mk.D4(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = s38(VEB(N()), Vbyte(N()), Mk.M2(N()), Vlong(N()), Mk.R9(N()), Mk.R6(N()), Vfloat(N()), VEB(N()), Mk.D4(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o6 = new int[3]; for (int k = 0; k < 3; k++) { var x = e38(VEB(N()), Vbyte(N()), Mk.M2(N()), Vlong(N()), Mk.R9(N()), Mk.R6(N()), Vfloat(N()), VEB(N()), Mk.D4(N()), Vushort(N()), Vdouble(N()), Vdouble(N()), Vushort(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o6).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn39")] public static extern R0 d39(double a0, float a1);
[DllImport("libunm.so", EntryPoint = "fn39", SetLastError = true)] public static extern R0 e39(double a0, float a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs39")] public static extern R0 s39(double a0, float a1);
static readonly delegate* unmanaged[Cdecl]<double, float, R0> q39 = (delegate* unmanaged[Cdecl]<double, float, R0>)NativeLibrary.GetExport(X.Lib, "fn39");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T39(ulong h, int i) { { var x = d39(Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q39(Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { var x = W.w39(Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p39(Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li39(Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s39(Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o6 = new int[3]; for (int k = 0; k < 3; k++) { var x = e39(Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o6).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn40")] public static extern R0 d40(ushort a0);
[DllImport("libunm.so", EntryPoint = "fn40", SetLastError = true)] public static extern R0 e40(ushort a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs40")] public static extern R0 s40(ushort a0);
static readonly delegate* unmanaged[Stdcall]<ushort, R0> q40 = (delegate* unmanaged[Stdcall]<ushort, R0>)NativeLibrary.GetExport(X.Lib, "fn40");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T40(ulong h, int i) { { var x = d40(Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q40(Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.w40(Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = W.w40(Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p40(Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li40(Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s40(Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o6 = new int[3]; for (int k = 0; k < 3; k++) { var x = e40(Vushort(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o6).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn41")] public static extern D4 d41(uint a0, float a1);
[DllImport("libunm.so", EntryPoint = "fn41", SetLastError = true)] public static extern D4 e41(uint a0, float a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs41")] public static extern D4 s41(uint a0, float a1);
static readonly delegate* unmanaged[SuppressGCTransition]<uint, float, D4> q41 = (delegate* unmanaged[SuppressGCTransition]<uint, float, D4>)NativeLibrary.GetExport(X.Lib, "fs41");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T41(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d41(Vuint(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  try { { var x = q41(Vuint(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = q41(Vuint(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w41(Vuint(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  try { { var x = W.p41(Vuint(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.li41(Vuint(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s41(Vuint(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length);
  { var x = e41(Vuint(N()), Vfloat(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn42")] public static extern void d42(V3 a0, double a1, M1 a2, float a3, EB a4, sbyte a5, double a6, float a7, long a8, float a9, F1 a10, byte a11, float a12);
[DllImport("libunm.so", EntryPoint = "fn42", SetLastError = true)] public static extern void e42(V3 a0, double a1, M1 a2, float a3, EB a4, sbyte a5, double a6, float a7, long a8, float a9, F1 a10, byte a11, float a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs42")] public static extern void s42(V3 a0, double a1, M1 a2, float a3, EB a4, sbyte a5, double a6, float a7, long a8, float a9, F1 a10, byte a11, float a12);
static readonly delegate* unmanaged[SuppressGCTransition]<V3, double, M1, float, EB, sbyte, double, float, long, float, F1, byte, float, void> q42 = (delegate* unmanaged[SuppressGCTransition]<V3, double, M1, float, EB, sbyte, double, float, long, float, F1, byte, float, void>)NativeLibrary.GetExport(X.Lib, "fs42");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T42(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { d42(Mk.V3(N()), Vdouble(N()), Mk.M1(N()), Vfloat(N()), VEB(N()), Vsbyte(N()), Vdouble(N()), Vfloat(N()), Vlong(N()), Vfloat(N()), Mk.F1(N()), Vbyte(N()), Vfloat(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { q42(Mk.V3(N()), Vdouble(N()), Mk.M1(N()), Vfloat(N()), VEB(N()), Vsbyte(N()), Vdouble(N()), Vfloat(N()), Vlong(N()), Vfloat(N()), Mk.F1(N()), Vbyte(N()), Vfloat(N())); h = X.H(h, X.Last()); }
  { W.w42(Mk.V3(N()), Vdouble(N()), Mk.M1(N()), Vfloat(N()), VEB(N()), Vsbyte(N()), Vdouble(N()), Vfloat(N()), Vlong(N()), Vfloat(N()), Mk.F1(N()), Vbyte(N()), Vfloat(N())); h = X.H(h, X.Last()); }
  { W.p42(Mk.V3(N()), Vdouble(N()), Mk.M1(N()), Vfloat(N()), VEB(N()), Vsbyte(N()), Vdouble(N()), Vfloat(N()), Vlong(N()), Vfloat(N()), Mk.F1(N()), Vbyte(N()), Vfloat(N())); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { W.li42(Mk.V3(N()), Vdouble(N()), Mk.M1(N()), Vfloat(N()), VEB(N()), Vsbyte(N()), Vdouble(N()), Vfloat(N()), Vlong(N()), Vfloat(N()), Mk.F1(N()), Vbyte(N()), Vfloat(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { s42(Mk.V3(N()), Vdouble(N()), Mk.M1(N()), Vfloat(N()), VEB(N()), Vsbyte(N()), Vdouble(N()), Vfloat(N()), Vlong(N()), Vfloat(N()), Mk.F1(N()), Vbyte(N()), Vfloat(N())); h = X.H(h, X.Last()); }
  { e42(Mk.V3(N()), Vdouble(N()), Mk.M1(N()), Vfloat(N()), VEB(N()), Vsbyte(N()), Vdouble(N()), Vfloat(N()), Vlong(N()), Vfloat(N()), Mk.F1(N()), Vbyte(N()), Vfloat(N())); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn43")] public static extern B3 d43();
[DllImport("libunm.so", EntryPoint = "fn43", SetLastError = true)] public static extern B3 e43();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs43")] public static extern B3 s43();
static readonly delegate* unmanaged[Cdecl]<B3> q43 = (delegate* unmanaged[Cdecl]<B3>)NativeLibrary.GetExport(X.Lib, "fn43");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T43(ulong h, int i) { { var x = d43(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q43(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w43(); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.p43(); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.p43(); h = x.H(h); h = X.H(h, X.Last()); } } finally { { var x = W.p43(); h = x.H(h); h = X.H(h, X.Last()); } }
  { var x = W.li43(); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = s43(); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  object o6 = new int[3]; for (int k = 0; k < 3; k++) { var x = e43(); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o6).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn44")] public static extern nint d44(R1 a0, byte a1, float a2, EI a3, float a4, float a5, double a6, EB a7, double a8, R7 a9);
[DllImport("libunm.so", EntryPoint = "fn44", SetLastError = true)] public static extern nint e44(R1 a0, byte a1, float a2, EI a3, float a4, float a5, double a6, EB a7, double a8, R7 a9);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs44")] public static extern nint s44(R1 a0, byte a1, float a2, EI a3, float a4, float a5, double a6, EB a7, double a8, R7 a9);
static readonly delegate* unmanaged[SuppressGCTransition]<R1, byte, float, EI, float, float, double, EB, double, R7, nint> q44 = (delegate* unmanaged[SuppressGCTransition]<R1, byte, float, EI, float, float, double, EB, double, R7, nint>)NativeLibrary.GetExport(X.Lib, "fs44");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T44(ulong h, int i) { { var x = d44(Mk.R1(N()), Vbyte(N()), Vfloat(N()), VEI(N()), Vfloat(N()), Vfloat(N()), Vdouble(N()), VEB(N()), Vdouble(N()), Mk.R7(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q44(Mk.R1(N()), Vbyte(N()), Vfloat(N()), VEI(N()), Vfloat(N()), Vfloat(N()), Vdouble(N()), VEB(N()), Vdouble(N()), Mk.R7(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w44(Mk.R1(N()), Vbyte(N()), Vfloat(N()), VEI(N()), Vfloat(N()), Vfloat(N()), Vdouble(N()), VEB(N()), Vdouble(N()), Mk.R7(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p44(Mk.R1(N()), Vbyte(N()), Vfloat(N()), VEI(N()), Vfloat(N()), Vfloat(N()), Vdouble(N()), VEB(N()), Vdouble(N()), Mk.R7(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li44(Mk.R1(N()), Vbyte(N()), Vfloat(N()), VEI(N()), Vfloat(N()), Vfloat(N()), Vdouble(N()), VEB(N()), Vdouble(N()), Mk.R7(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s44(Mk.R1(N()), Vbyte(N()), Vfloat(N()), VEI(N()), Vfloat(N()), Vfloat(N()), Vdouble(N()), VEB(N()), Vdouble(N()), Mk.R7(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = e44(Mk.R1(N()), Vbyte(N()), Vfloat(N()), VEI(N()), Vfloat(N()), Vfloat(N()), Vdouble(N()), VEB(N()), Vdouble(N()), Mk.R7(N())); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn45")] public static extern void d45(double a0, double a1, int* a2);
[DllImport("libunm.so", EntryPoint = "fn45", SetLastError = true)] public static extern void e45(double a0, double a1, int* a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs45")] public static extern void s45(double a0, double a1, int* a2);
static readonly delegate* unmanaged<double, double, int*, void> q45 = (delegate* unmanaged<double, double, int*, void>)NativeLibrary.GetExport(X.Lib, "fn45");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T45(ulong h, int i) { try { { d45(Vdouble(N()), Vdouble(N()), Vintp(N())); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { d45(Vdouble(N()), Vdouble(N()), Vintp(N())); h = X.H(h, X.Last()); } }
  { q45(Vdouble(N()), Vdouble(N()), Vintp(N())); h = X.H(h, X.Last()); }
  { W.w45(Vdouble(N()), Vdouble(N()), Vintp(N())); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { W.p45(Vdouble(N()), Vdouble(N()), Vintp(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { W.li45(Vdouble(N()), Vdouble(N()), Vintp(N())); h = X.H(h, X.Last()); }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { s45(Vdouble(N()), Vdouble(N()), Vintp(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length);
  { e45(Vdouble(N()), Vdouble(N()), Vintp(N())); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn46")] public static extern byte d46(double a0, B3 a1, R5 a2, V2 a3, float a4, N1 a5, int a6, I1 a7, R0 a8, R2 a9);
[DllImport("libunm.so", EntryPoint = "fn46", SetLastError = true)] public static extern byte e46(double a0, B3 a1, R5 a2, V2 a3, float a4, N1 a5, int a6, I1 a7, R0 a8, R2 a9);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs46")] public static extern byte s46(double a0, B3 a1, R5 a2, V2 a3, float a4, N1 a5, int a6, I1 a7, R0 a8, R2 a9);
static readonly delegate* unmanaged<double, B3, R5, V2, float, N1, int, I1, R0, R2, byte> q46 = (delegate* unmanaged<double, B3, R5, V2, float, N1, int, I1, R0, R2, byte>)NativeLibrary.GetExport(X.Lib, "fn46");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T46(ulong h, int i) { { var x = d46(Vdouble(N()), Mk.B3(N()), Mk.R5(N()), Mk.V2(N()), Vfloat(N()), Mk.N1(N()), Vint(N()), Mk.I1(N()), Mk.R0(N()), Mk.R2(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q46(Vdouble(N()), Mk.B3(N()), Mk.R5(N()), Mk.V2(N()), Vfloat(N()), Mk.N1(N()), Vint(N()), Mk.I1(N()), Mk.R0(N()), Mk.R2(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w46(Vdouble(N()), Mk.B3(N()), Mk.R5(N()), Mk.V2(N()), Vfloat(N()), Mk.N1(N()), Vint(N()), Mk.I1(N()), Mk.R0(N()), Mk.R2(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p46(Vdouble(N()), Mk.B3(N()), Mk.R5(N()), Mk.V2(N()), Vfloat(N()), Mk.N1(N()), Vint(N()), Mk.I1(N()), Mk.R0(N()), Mk.R2(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li46(Vdouble(N()), Mk.B3(N()), Mk.R5(N()), Mk.V2(N()), Vfloat(N()), Mk.N1(N()), Vint(N()), Mk.I1(N()), Mk.R0(N()), Mk.R2(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s46(Vdouble(N()), Mk.B3(N()), Mk.R5(N()), Mk.V2(N()), Vfloat(N()), Mk.N1(N()), Vint(N()), Mk.I1(N()), Mk.R0(N()), Mk.R2(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = e46(Vdouble(N()), Mk.B3(N()), Mk.R5(N()), Mk.V2(N()), Vfloat(N()), Mk.N1(N()), Vint(N()), Mk.I1(N()), Mk.R0(N()), Mk.R2(N())); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn47")] public static extern D4 d47(ulong a0, sbyte a1);
[DllImport("libunm.so", EntryPoint = "fn47", SetLastError = true)] public static extern D4 e47(ulong a0, sbyte a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs47")] public static extern D4 s47(ulong a0, sbyte a1);
static readonly delegate* unmanaged<ulong, sbyte, D4> q47 = (delegate* unmanaged<ulong, sbyte, D4>)NativeLibrary.GetExport(X.Lib, "fn47");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T47(ulong h, int i) { { var x = d47(Vulong(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q47(Vulong(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w47(Vulong(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p47(Vulong(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li47(Vulong(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = s47(Vulong(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = s47(Vulong(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  { var x = e47(Vulong(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn48")] public static extern D2 d48(D4 a0, D4 a1, nint a2, byte a3, double a4);
[DllImport("libunm.so", EntryPoint = "fn48", SetLastError = true)] public static extern D2 e48(D4 a0, D4 a1, nint a2, byte a3, double a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs48")] public static extern D2 s48(D4 a0, D4 a1, nint a2, byte a3, double a4);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<D4, D4, nint, byte, double, D2> q48 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<D4, D4, nint, byte, double, D2>)NativeLibrary.GetExport(X.Lib, "fs48");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T48(ulong h, int i) { { var x = d48(Mk.D4(N()), Mk.D4(N()), Vnint(N()), Vbyte(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q48(Mk.D4(N()), Mk.D4(N()), Vnint(N()), Vbyte(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w48(Mk.D4(N()), Mk.D4(N()), Vnint(N()), Vbyte(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  try { { var x = W.p48(Mk.D4(N()), Mk.D4(N()), Vnint(N()), Vbyte(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.p48(Mk.D4(N()), Mk.D4(N()), Vnint(N()), Vbyte(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  { var x = W.li48(Mk.D4(N()), Mk.D4(N()), Vnint(N()), Vbyte(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s48(Mk.D4(N()), Mk.D4(N()), Vnint(N()), Vbyte(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e48(Mk.D4(N()), Mk.D4(N()), Vnint(N()), Vbyte(N()), Vdouble(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn49")] public static extern M3 d49(N1 a0, EB a1, L3 a2, float a3, double a4);
[DllImport("libunm.so", EntryPoint = "fn49", SetLastError = true)] public static extern M3 e49(N1 a0, EB a1, L3 a2, float a3, double a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs49")] public static extern M3 s49(N1 a0, EB a1, L3 a2, float a3, double a4);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<N1, EB, L3, float, double, M3> q49 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<N1, EB, L3, float, double, M3>)NativeLibrary.GetExport(X.Lib, "fs49");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T49(ulong h, int i) { try { { var x = d49(Mk.N1(N()), VEB(N()), Mk.L3(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = d49(Mk.N1(N()), VEB(N()), Mk.L3(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  { var x = q49(Mk.N1(N()), VEB(N()), Mk.L3(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w49(Mk.N1(N()), VEB(N()), Mk.L3(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p49(Mk.N1(N()), VEB(N()), Mk.L3(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li49(Mk.N1(N()), VEB(N()), Mk.L3(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s49(Mk.N1(N()), VEB(N()), Mk.L3(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e49(Mk.N1(N()), VEB(N()), Mk.L3(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn50")] public static extern ulong d50(float a0, int* a1, double a2, V2 a3, double a4, float a5, short a6, R1 a7);
[DllImport("libunm.so", EntryPoint = "fn50", SetLastError = true)] public static extern ulong e50(float a0, int* a1, double a2, V2 a3, double a4, float a5, short a6, R1 a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs50")] public static extern ulong s50(float a0, int* a1, double a2, V2 a3, double a4, float a5, short a6, R1 a7);
static readonly delegate* unmanaged[SuppressGCTransition]<float, int*, double, V2, double, float, short, R1, ulong> q50 = (delegate* unmanaged[SuppressGCTransition]<float, int*, double, V2, double, float, short, R1, ulong>)NativeLibrary.GetExport(X.Lib, "fs50");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T50(ulong h, int i) { { var x = d50(Vfloat(N()), Vintp(N()), Vdouble(N()), Mk.V2(N()), Vdouble(N()), Vfloat(N()), Vshort(N()), Mk.R1(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q50(Vfloat(N()), Vintp(N()), Vdouble(N()), Mk.V2(N()), Vdouble(N()), Vfloat(N()), Vshort(N()), Mk.R1(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  try { { var x = W.w50(Vfloat(N()), Vintp(N()), Vdouble(N()), Mk.V2(N()), Vdouble(N()), Vfloat(N()), Vshort(N()), Mk.R1(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.w50(Vfloat(N()), Vintp(N()), Vdouble(N()), Mk.V2(N()), Vdouble(N()), Vfloat(N()), Vshort(N()), Mk.R1(N())); h = X.H(h, x); h = X.H(h, X.Last()); } } finally {  }
  { var x = W.p50(Vfloat(N()), Vintp(N()), Vdouble(N()), Mk.V2(N()), Vdouble(N()), Vfloat(N()), Vshort(N()), Mk.R1(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li50(Vfloat(N()), Vintp(N()), Vdouble(N()), Mk.V2(N()), Vdouble(N()), Vfloat(N()), Vshort(N()), Mk.R1(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = s50(Vfloat(N()), Vintp(N()), Vdouble(N()), Mk.V2(N()), Vdouble(N()), Vfloat(N()), Vshort(N()), Mk.R1(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = e50(Vfloat(N()), Vintp(N()), Vdouble(N()), Mk.V2(N()), Vdouble(N()), Vfloat(N()), Vshort(N()), Mk.R1(N())); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn51")] public static extern V4 d51(I1 a0, double a1, ulong a2, sbyte a3, double a4, float a5);
[DllImport("libunm.so", EntryPoint = "fn51", SetLastError = true)] public static extern V4 e51(I1 a0, double a1, ulong a2, sbyte a3, double a4, float a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs51")] public static extern V4 s51(I1 a0, double a1, ulong a2, sbyte a3, double a4, float a5);
static readonly delegate* unmanaged<I1, double, ulong, sbyte, double, float, V4> q51 = (delegate* unmanaged<I1, double, ulong, sbyte, double, float, V4>)NativeLibrary.GetExport(X.Lib, "fn51");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T51(ulong h, int i) { try { { var x = d51(Mk.I1(N()), Vdouble(N()), Vulong(N()), Vsbyte(N()), Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q51(Mk.I1(N()), Vdouble(N()), Vulong(N()), Vsbyte(N()), Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { var x = W.w51(Mk.I1(N()), Vdouble(N()), Vulong(N()), Vsbyte(N()), Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p51(Mk.I1(N()), Vdouble(N()), Vulong(N()), Vsbyte(N()), Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li51(Mk.I1(N()), Vdouble(N()), Vulong(N()), Vsbyte(N()), Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = s51(Mk.I1(N()), Vdouble(N()), Vulong(N()), Vsbyte(N()), Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = e51(Mk.I1(N()), Vdouble(N()), Vulong(N()), Vsbyte(N()), Vdouble(N()), Vfloat(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn52")] public static extern M3 d52(M3 a0, float a1);
[DllImport("libunm.so", EntryPoint = "fn52", SetLastError = true)] public static extern M3 e52(M3 a0, float a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs52")] public static extern M3 s52(M3 a0, float a1);
static readonly delegate* unmanaged[Stdcall]<M3, float, M3> q52 = (delegate* unmanaged[Stdcall]<M3, float, M3>)NativeLibrary.GetExport(X.Lib, "fn52");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T52(ulong h, int i) { { var x = d52(Mk.M3(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q52(Mk.M3(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w52(Mk.M3(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p52(Mk.M3(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.li52(Mk.M3(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.li52(Mk.M3(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s52(Mk.M3(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length);
  try { { var x = e52(Mk.M3(N()), Vfloat(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn53")] public static extern I1 d53(float a0, R8 a1, uint a2);
[DllImport("libunm.so", EntryPoint = "fn53", SetLastError = true)] public static extern I1 e53(float a0, R8 a1, uint a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs53")] public static extern I1 s53(float a0, R8 a1, uint a2);
static readonly delegate* unmanaged[Cdecl]<float, R8, uint, I1> q53 = (delegate* unmanaged[Cdecl]<float, R8, uint, I1>)NativeLibrary.GetExport(X.Lib, "fn53");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T53(ulong h, int i) { { var x = d53(Vfloat(N()), Mk.R8(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q53(Vfloat(N()), Mk.R8(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w53(Vfloat(N()), Mk.R8(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p53(Vfloat(N()), Mk.R8(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li53(Vfloat(N()), Mk.R8(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s53(Vfloat(N()), Mk.R8(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e53(Vfloat(N()), Mk.R8(N()), Vuint(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn54")] public static extern L2 d54(ES a0, R4 a1);
[DllImport("libunm.so", EntryPoint = "fn54", SetLastError = true)] public static extern L2 e54(ES a0, R4 a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs54")] public static extern L2 s54(ES a0, R4 a1);
static readonly delegate* unmanaged<ES, R4, L2> q54 = (delegate* unmanaged<ES, R4, L2>)NativeLibrary.GetExport(X.Lib, "fn54");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T54(ulong h, int i) { { var x = d54(VES(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q54(VES(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w54(VES(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p54(VES(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li54(VES(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s54(VES(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e54(VES(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn55")] public static extern R4 d55();
[DllImport("libunm.so", EntryPoint = "fn55", SetLastError = true)] public static extern R4 e55();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs55")] public static extern R4 s55();
static readonly delegate* unmanaged[Stdcall]<R4> q55 = (delegate* unmanaged[Stdcall]<R4>)NativeLibrary.GetExport(X.Lib, "fn55");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T55(ulong h, int i) { { var x = d55(); h = x.H(h); h = X.H(h, X.Last()); }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q55(); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w55(); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p55(); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.li55(); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.li55(); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  { var x = s55(); h = x.H(h); h = X.H(h, X.Last()); }
  object o6 = new int[3]; for (int k = 0; k < 3; k++) { var x = e55(); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o6).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn56")] public static extern R5 d56(R9 a0, float a1);
[DllImport("libunm.so", EntryPoint = "fn56", SetLastError = true)] public static extern R5 e56(R9 a0, float a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs56")] public static extern R5 s56(R9 a0, float a1);
static readonly delegate* unmanaged[Cdecl]<R9, float, R5> q56 = (delegate* unmanaged[Cdecl]<R9, float, R5>)NativeLibrary.GetExport(X.Lib, "fn56");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T56(ulong h, int i) { try { { var x = d56(Mk.R9(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = q56(Mk.R9(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w56(Mk.R9(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p56(Mk.R9(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li56(Mk.R9(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s56(Mk.R9(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = e56(Mk.R9(N()), Vfloat(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = e56(Mk.R9(N()), Vfloat(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn57")] public static extern R2 d57(EB a0, double a1, uint a2);
[DllImport("libunm.so", EntryPoint = "fn57", SetLastError = true)] public static extern R2 e57(EB a0, double a1, uint a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs57")] public static extern R2 s57(EB a0, double a1, uint a2);
static readonly delegate* unmanaged[Stdcall]<EB, double, uint, R2> q57 = (delegate* unmanaged[Stdcall]<EB, double, uint, R2>)NativeLibrary.GetExport(X.Lib, "fn57");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T57(ulong h, int i) { { var x = d57(VEB(N()), Vdouble(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q57(VEB(N()), Vdouble(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { var x = W.w57(VEB(N()), Vdouble(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p57(VEB(N()), Vdouble(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.li57(VEB(N()), Vdouble(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = s57(VEB(N()), Vdouble(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e57(VEB(N()), Vdouble(N()), Vuint(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn58")] public static extern float d58(nint a0, R1 a1, M3 a2, float a3, float a4, D2 a5, int a6, R9 a7, ES a8, M2 a9, uint a10, double a11, EI a12);
[DllImport("libunm.so", EntryPoint = "fn58", SetLastError = true)] public static extern float e58(nint a0, R1 a1, M3 a2, float a3, float a4, D2 a5, int a6, R9 a7, ES a8, M2 a9, uint a10, double a11, EI a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs58")] public static extern float s58(nint a0, R1 a1, M3 a2, float a3, float a4, D2 a5, int a6, R9 a7, ES a8, M2 a9, uint a10, double a11, EI a12);
static readonly delegate* unmanaged[Thiscall]<nint, R1, M3, float, float, D2, int, R9, ES, M2, uint, double, EI, float> q58 = (delegate* unmanaged[Thiscall]<nint, R1, M3, float, float, D2, int, R9, ES, M2, uint, double, EI, float>)NativeLibrary.GetExport(X.Lib, "fn58");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T58(ulong h, int i) { try { { var x = d58(Vnint(N()), Mk.R1(N()), Mk.M3(N()), Vfloat(N()), Vfloat(N()), Mk.D2(N()), Vint(N()), Mk.R9(N()), VES(N()), Mk.M2(N()), Vuint(N()), Vdouble(N()), VEI(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = d58(Vnint(N()), Mk.R1(N()), Mk.M3(N()), Vfloat(N()), Vfloat(N()), Mk.D2(N()), Vint(N()), Mk.R9(N()), VES(N()), Mk.M2(N()), Vuint(N()), Vdouble(N()), VEI(N())); h = X.H(h, x); h = X.H(h, X.Last()); } } finally {  }
  { var x = q58(Vnint(N()), Mk.R1(N()), Mk.M3(N()), Vfloat(N()), Vfloat(N()), Mk.D2(N()), Vint(N()), Mk.R9(N()), VES(N()), Mk.M2(N()), Vuint(N()), Vdouble(N()), VEI(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w58(Vnint(N()), Mk.R1(N()), Mk.M3(N()), Vfloat(N()), Vfloat(N()), Mk.D2(N()), Vint(N()), Mk.R9(N()), VES(N()), Mk.M2(N()), Vuint(N()), Vdouble(N()), VEI(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = W.p58(Vnint(N()), Mk.R1(N()), Mk.M3(N()), Vfloat(N()), Vfloat(N()), Mk.D2(N()), Vint(N()), Mk.R9(N()), VES(N()), Mk.M2(N()), Vuint(N()), Vdouble(N()), VEI(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = W.p58(Vnint(N()), Mk.R1(N()), Mk.M3(N()), Vfloat(N()), Vfloat(N()), Mk.D2(N()), Vint(N()), Mk.R9(N()), VES(N()), Mk.M2(N()), Vuint(N()), Vdouble(N()), VEI(N())); h = X.H(h, x); h = X.H(h, X.Last()); } }
  { var x = W.li58(Vnint(N()), Mk.R1(N()), Mk.M3(N()), Vfloat(N()), Vfloat(N()), Mk.D2(N()), Vint(N()), Mk.R9(N()), VES(N()), Mk.M2(N()), Vuint(N()), Vdouble(N()), VEI(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s58(Vnint(N()), Mk.R1(N()), Mk.M3(N()), Vfloat(N()), Vfloat(N()), Mk.D2(N()), Vint(N()), Mk.R9(N()), VES(N()), Mk.M2(N()), Vuint(N()), Vdouble(N()), VEI(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = e58(Vnint(N()), Mk.R1(N()), Mk.M3(N()), Vfloat(N()), Vfloat(N()), Mk.D2(N()), Vint(N()), Mk.R9(N()), VES(N()), Mk.M2(N()), Vuint(N()), Vdouble(N()), VEI(N())); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn59")] public static extern V4 d59(ES a0);
[DllImport("libunm.so", EntryPoint = "fn59", SetLastError = true)] public static extern V4 e59(ES a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs59")] public static extern V4 s59(ES a0);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<ES, V4> q59 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<ES, V4>)NativeLibrary.GetExport(X.Lib, "fs59");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T59(ulong h, int i) { { var x = d59(VES(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q59(VES(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w59(VES(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p59(VES(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li59(VES(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s59(VES(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e59(VES(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn60")] public static extern nint d60(double a0);
[DllImport("libunm.so", EntryPoint = "fn60", SetLastError = true)] public static extern nint e60(double a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs60")] public static extern nint s60(double a0);
static readonly delegate* unmanaged[SuppressGCTransition]<double, nint> q60 = (delegate* unmanaged[SuppressGCTransition]<double, nint>)NativeLibrary.GetExport(X.Lib, "fs60");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T60(ulong h, int i) { { var x = d60(Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q60(Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w60(Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p60(Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li60(Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s60(Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = e60(Vdouble(N())); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn61")] public static extern I1 d61(B3 a0, float a1, M1 a2, int a3, nint a4, sbyte a5, float a6, sbyte a7, R2 a8, double a9, double a10, int a11, int* a12);
[DllImport("libunm.so", EntryPoint = "fn61", SetLastError = true)] public static extern I1 e61(B3 a0, float a1, M1 a2, int a3, nint a4, sbyte a5, float a6, sbyte a7, R2 a8, double a9, double a10, int a11, int* a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs61")] public static extern I1 s61(B3 a0, float a1, M1 a2, int a3, nint a4, sbyte a5, float a6, sbyte a7, R2 a8, double a9, double a10, int a11, int* a12);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<B3, float, M1, int, nint, sbyte, float, sbyte, R2, double, double, int, int*, I1> q61 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<B3, float, M1, int, nint, sbyte, float, sbyte, R2, double, double, int, int*, I1>)NativeLibrary.GetExport(X.Lib, "fs61");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T61(ulong h, int i) { { var x = d61(Mk.B3(N()), Vfloat(N()), Mk.M1(N()), Vint(N()), Vnint(N()), Vsbyte(N()), Vfloat(N()), Vsbyte(N()), Mk.R2(N()), Vdouble(N()), Vdouble(N()), Vint(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q61(Mk.B3(N()), Vfloat(N()), Mk.M1(N()), Vint(N()), Vnint(N()), Vsbyte(N()), Vfloat(N()), Vsbyte(N()), Mk.R2(N()), Vdouble(N()), Vdouble(N()), Vint(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w61(Mk.B3(N()), Vfloat(N()), Mk.M1(N()), Vint(N()), Vnint(N()), Vsbyte(N()), Vfloat(N()), Vsbyte(N()), Mk.R2(N()), Vdouble(N()), Vdouble(N()), Vint(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.p61(Mk.B3(N()), Vfloat(N()), Mk.M1(N()), Vint(N()), Vnint(N()), Vsbyte(N()), Vfloat(N()), Vsbyte(N()), Mk.R2(N()), Vdouble(N()), Vdouble(N()), Vint(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = W.p61(Mk.B3(N()), Vfloat(N()), Mk.M1(N()), Vint(N()), Vnint(N()), Vsbyte(N()), Vfloat(N()), Vsbyte(N()), Mk.R2(N()), Vdouble(N()), Vdouble(N()), Vint(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  { var x = W.li61(Mk.B3(N()), Vfloat(N()), Mk.M1(N()), Vint(N()), Vnint(N()), Vsbyte(N()), Vfloat(N()), Vsbyte(N()), Mk.R2(N()), Vdouble(N()), Vdouble(N()), Vint(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = s61(Mk.B3(N()), Vfloat(N()), Mk.M1(N()), Vint(N()), Vnint(N()), Vsbyte(N()), Vfloat(N()), Vsbyte(N()), Mk.R2(N()), Vdouble(N()), Vdouble(N()), Vint(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = e61(Mk.B3(N()), Vfloat(N()), Mk.M1(N()), Vint(N()), Vnint(N()), Vsbyte(N()), Vfloat(N()), Vsbyte(N()), Mk.R2(N()), Vdouble(N()), Vdouble(N()), Vint(N()), Vintp(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn62")] public static extern F1 d62(L2 a0, EL a1, M2 a2, float a3, L2 a4);
[DllImport("libunm.so", EntryPoint = "fn62", SetLastError = true)] public static extern F1 e62(L2 a0, EL a1, M2 a2, float a3, L2 a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs62")] public static extern F1 s62(L2 a0, EL a1, M2 a2, float a3, L2 a4);
static readonly delegate* unmanaged[SuppressGCTransition]<L2, EL, M2, float, L2, F1> q62 = (delegate* unmanaged[SuppressGCTransition]<L2, EL, M2, float, L2, F1>)NativeLibrary.GetExport(X.Lib, "fs62");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T62(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d62(Mk.L2(N()), VEL(N()), Mk.M2(N()), Vfloat(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q62(Mk.L2(N()), VEL(N()), Mk.M2(N()), Vfloat(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w62(Mk.L2(N()), VEL(N()), Mk.M2(N()), Vfloat(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p62(Mk.L2(N()), VEL(N()), Mk.M2(N()), Vfloat(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li62(Mk.L2(N()), VEL(N()), Mk.M2(N()), Vfloat(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s62(Mk.L2(N()), VEL(N()), Mk.M2(N()), Vfloat(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = e62(Mk.L2(N()), VEL(N()), Mk.M2(N()), Vfloat(N()), Mk.L2(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn63")] public static extern void d63(float a0, D4 a1, double a2, V2 a3, double a4, double a5, I1 a6, nint a7);
[DllImport("libunm.so", EntryPoint = "fn63", SetLastError = true)] public static extern void e63(float a0, D4 a1, double a2, V2 a3, double a4, double a5, I1 a6, nint a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs63")] public static extern void s63(float a0, D4 a1, double a2, V2 a3, double a4, double a5, I1 a6, nint a7);
static readonly delegate* unmanaged[Stdcall]<float, D4, double, V2, double, double, I1, nint, void> q63 = (delegate* unmanaged[Stdcall]<float, D4, double, V2, double, double, I1, nint, void>)NativeLibrary.GetExport(X.Lib, "fn63");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T63(ulong h, int i) { { d63(Vfloat(N()), Mk.D4(N()), Vdouble(N()), Mk.V2(N()), Vdouble(N()), Vdouble(N()), Mk.I1(N()), Vnint(N())); h = X.H(h, X.Last()); }
  { q63(Vfloat(N()), Mk.D4(N()), Vdouble(N()), Mk.V2(N()), Vdouble(N()), Vdouble(N()), Mk.I1(N()), Vnint(N())); h = X.H(h, X.Last()); }
  { W.w63(Vfloat(N()), Mk.D4(N()), Vdouble(N()), Mk.V2(N()), Vdouble(N()), Vdouble(N()), Mk.I1(N()), Vnint(N())); h = X.H(h, X.Last()); }
  { W.p63(Vfloat(N()), Mk.D4(N()), Vdouble(N()), Mk.V2(N()), Vdouble(N()), Vdouble(N()), Mk.I1(N()), Vnint(N())); h = X.H(h, X.Last()); }
  try { { W.li63(Vfloat(N()), Mk.D4(N()), Vdouble(N()), Mk.V2(N()), Vdouble(N()), Vdouble(N()), Mk.I1(N()), Vnint(N())); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { W.li63(Vfloat(N()), Mk.D4(N()), Vdouble(N()), Mk.V2(N()), Vdouble(N()), Vdouble(N()), Mk.I1(N()), Vnint(N())); h = X.H(h, X.Last()); } } finally { { W.li63(Vfloat(N()), Mk.D4(N()), Vdouble(N()), Mk.V2(N()), Vdouble(N()), Vdouble(N()), Mk.I1(N()), Vnint(N())); h = X.H(h, X.Last()); } }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { s63(Vfloat(N()), Mk.D4(N()), Vdouble(N()), Mk.V2(N()), Vdouble(N()), Vdouble(N()), Mk.I1(N()), Vnint(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length);
  { e63(Vfloat(N()), Mk.D4(N()), Vdouble(N()), Mk.V2(N()), Vdouble(N()), Vdouble(N()), Mk.I1(N()), Vnint(N())); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn64")] public static extern nint d64();
[DllImport("libunm.so", EntryPoint = "fn64", SetLastError = true)] public static extern nint e64();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs64")] public static extern nint s64();
static readonly delegate* unmanaged[SuppressGCTransition]<nint> q64 = (delegate* unmanaged[SuppressGCTransition]<nint>)NativeLibrary.GetExport(X.Lib, "fs64");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T64(ulong h, int i) { try { { var x = d64(); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = q64(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w64(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p64(); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li64(); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s64(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = e64(); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn65")] public static extern M3 d65(float a0, L3 a1, double a2, int a3, int a4, R6 a5, uint a6, nint a7, R4 a8, R3 a9, double a10, float a11, sbyte a12);
[DllImport("libunm.so", EntryPoint = "fn65", SetLastError = true)] public static extern M3 e65(float a0, L3 a1, double a2, int a3, int a4, R6 a5, uint a6, nint a7, R4 a8, R3 a9, double a10, float a11, sbyte a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs65")] public static extern M3 s65(float a0, L3 a1, double a2, int a3, int a4, R6 a5, uint a6, nint a7, R4 a8, R3 a9, double a10, float a11, sbyte a12);
static readonly delegate* unmanaged[Stdcall]<float, L3, double, int, int, R6, uint, nint, R4, R3, double, float, sbyte, M3> q65 = (delegate* unmanaged[Stdcall]<float, L3, double, int, int, R6, uint, nint, R4, R3, double, float, sbyte, M3>)NativeLibrary.GetExport(X.Lib, "fn65");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T65(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d65(Vfloat(N()), Mk.L3(N()), Vdouble(N()), Vint(N()), Vint(N()), Mk.R6(N()), Vuint(N()), Vnint(N()), Mk.R4(N()), Mk.R3(N()), Vdouble(N()), Vfloat(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q65(Vfloat(N()), Mk.L3(N()), Vdouble(N()), Vint(N()), Vint(N()), Mk.R6(N()), Vuint(N()), Vnint(N()), Mk.R4(N()), Mk.R3(N()), Vdouble(N()), Vfloat(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w65(Vfloat(N()), Mk.L3(N()), Vdouble(N()), Vint(N()), Vint(N()), Mk.R6(N()), Vuint(N()), Vnint(N()), Mk.R4(N()), Mk.R3(N()), Vdouble(N()), Vfloat(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p65(Vfloat(N()), Mk.L3(N()), Vdouble(N()), Vint(N()), Vint(N()), Mk.R6(N()), Vuint(N()), Vnint(N()), Mk.R4(N()), Mk.R3(N()), Vdouble(N()), Vfloat(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.li65(Vfloat(N()), Mk.L3(N()), Vdouble(N()), Vint(N()), Vint(N()), Mk.R6(N()), Vuint(N()), Vnint(N()), Mk.R4(N()), Mk.R3(N()), Vdouble(N()), Vfloat(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.li65(Vfloat(N()), Mk.L3(N()), Vdouble(N()), Vint(N()), Vint(N()), Mk.R6(N()), Vuint(N()), Vnint(N()), Mk.R4(N()), Mk.R3(N()), Vdouble(N()), Vfloat(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally { { var x = W.li65(Vfloat(N()), Mk.L3(N()), Vdouble(N()), Vint(N()), Vint(N()), Mk.R6(N()), Vuint(N()), Vnint(N()), Mk.R4(N()), Mk.R3(N()), Vdouble(N()), Vfloat(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  { var x = s65(Vfloat(N()), Mk.L3(N()), Vdouble(N()), Vint(N()), Vint(N()), Mk.R6(N()), Vuint(N()), Vnint(N()), Mk.R4(N()), Mk.R3(N()), Vdouble(N()), Vfloat(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e65(Vfloat(N()), Mk.L3(N()), Vdouble(N()), Vint(N()), Vint(N()), Mk.R6(N()), Vuint(N()), Vnint(N()), Mk.R4(N()), Mk.R3(N()), Vdouble(N()), Vfloat(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn66")] public static extern R1 d66(float a0, double a1, double a2, uint a3, R4 a4);
[DllImport("libunm.so", EntryPoint = "fn66", SetLastError = true)] public static extern R1 e66(float a0, double a1, double a2, uint a3, R4 a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs66")] public static extern R1 s66(float a0, double a1, double a2, uint a3, R4 a4);
static readonly delegate* unmanaged<float, double, double, uint, R4, R1> q66 = (delegate* unmanaged<float, double, double, uint, R4, R1>)NativeLibrary.GetExport(X.Lib, "fn66");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T66(ulong h, int i) { { var x = d66(Vfloat(N()), Vdouble(N()), Vdouble(N()), Vuint(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q66(Vfloat(N()), Vdouble(N()), Vdouble(N()), Vuint(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w66(Vfloat(N()), Vdouble(N()), Vdouble(N()), Vuint(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p66(Vfloat(N()), Vdouble(N()), Vdouble(N()), Vuint(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li66(Vfloat(N()), Vdouble(N()), Vdouble(N()), Vuint(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s66(Vfloat(N()), Vdouble(N()), Vdouble(N()), Vuint(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = e66(Vfloat(N()), Vdouble(N()), Vdouble(N()), Vuint(N()), Mk.R4(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn67")] public static extern D4 d67(EI a0, long a1);
[DllImport("libunm.so", EntryPoint = "fn67", SetLastError = true)] public static extern D4 e67(EI a0, long a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs67")] public static extern D4 s67(EI a0, long a1);
static readonly delegate* unmanaged[Stdcall]<EI, long, D4> q67 = (delegate* unmanaged[Stdcall]<EI, long, D4>)NativeLibrary.GetExport(X.Lib, "fn67");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T67(ulong h, int i) { { var x = d67(VEI(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = q67(VEI(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.w67(VEI(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p67(VEI(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li67(VEI(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s67(VEI(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e67(VEI(N()), Vlong(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn68")] public static extern R2 d68(D2 a0, L2 a1, float a2, float a3);
[DllImport("libunm.so", EntryPoint = "fn68", SetLastError = true)] public static extern R2 e68(D2 a0, L2 a1, float a2, float a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs68")] public static extern R2 s68(D2 a0, L2 a1, float a2, float a3);
static readonly delegate* unmanaged[Cdecl]<D2, L2, float, float, R2> q68 = (delegate* unmanaged[Cdecl]<D2, L2, float, float, R2>)NativeLibrary.GetExport(X.Lib, "fn68");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T68(ulong h, int i) { { var x = d68(Mk.D2(N()), Mk.L2(N()), Vfloat(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q68(Mk.D2(N()), Mk.L2(N()), Vfloat(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w68(Mk.D2(N()), Mk.L2(N()), Vfloat(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p68(Mk.D2(N()), Mk.L2(N()), Vfloat(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li68(Mk.D2(N()), Mk.L2(N()), Vfloat(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s68(Mk.D2(N()), Mk.L2(N()), Vfloat(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e68(Mk.D2(N()), Mk.L2(N()), Vfloat(N()), Vfloat(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn69")] public static extern D2 d69();
[DllImport("libunm.so", EntryPoint = "fn69", SetLastError = true)] public static extern D2 e69();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs69")] public static extern D2 s69();
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<D2> q69 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<D2>)NativeLibrary.GetExport(X.Lib, "fs69");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T69(ulong h, int i) { { var x = d69(); h = x.H(h); h = X.H(h, X.Last()); }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q69(); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { var x = W.w69(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p69(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li69(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s69(); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = e69(); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = e69(); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn70")] public static extern ulong d70(I1 a0, double a1);
[DllImport("libunm.so", EntryPoint = "fn70", SetLastError = true)] public static extern ulong e70(I1 a0, double a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs70")] public static extern ulong s70(I1 a0, double a1);
static readonly delegate* unmanaged[SuppressGCTransition]<I1, double, ulong> q70 = (delegate* unmanaged[SuppressGCTransition]<I1, double, ulong>)NativeLibrary.GetExport(X.Lib, "fs70");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T70(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d70(Mk.I1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q70(Mk.I1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w70(Mk.I1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p70(Mk.I1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li70(Mk.I1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = s70(Mk.I1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = e70(Mk.I1(N()), Vdouble(N())); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn71")] public static extern R9 d71(M1 a0, ushort a1);
[DllImport("libunm.so", EntryPoint = "fn71", SetLastError = true)] public static extern R9 e71(M1 a0, ushort a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs71")] public static extern R9 s71(M1 a0, ushort a1);
static readonly delegate* unmanaged<M1, ushort, R9> q71 = (delegate* unmanaged<M1, ushort, R9>)NativeLibrary.GetExport(X.Lib, "fn71");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T71(ulong h, int i) { { var x = d71(Mk.M1(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q71(Mk.M1(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w71(Mk.M1(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p71(Mk.M1(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li71(Mk.M1(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s71(Mk.M1(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e71(Mk.M1(N()), Vushort(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn72")] public static extern void d72(int* a0, R3 a1, F1 a2, double a3, R1 a4, ES a5, int a6, int a7);
[DllImport("libunm.so", EntryPoint = "fn72", SetLastError = true)] public static extern void e72(int* a0, R3 a1, F1 a2, double a3, R1 a4, ES a5, int a6, int a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs72")] public static extern void s72(int* a0, R3 a1, F1 a2, double a3, R1 a4, ES a5, int a6, int a7);
static readonly delegate* unmanaged[MemberFunction]<int*, R3, F1, double, R1, ES, int, int, void> q72 = (delegate* unmanaged[MemberFunction]<int*, R3, F1, double, R1, ES, int, int, void>)NativeLibrary.GetExport(X.Lib, "fn72");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T72(ulong h, int i) { { d72(Vintp(N()), Mk.R3(N()), Mk.F1(N()), Vdouble(N()), Mk.R1(N()), VES(N()), Vint(N()), Vint(N())); h = X.H(h, X.Last()); }
  { q72(Vintp(N()), Mk.R3(N()), Mk.F1(N()), Vdouble(N()), Mk.R1(N()), VES(N()), Vint(N()), Vint(N())); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { W.w72(Vintp(N()), Mk.R3(N()), Mk.F1(N()), Vdouble(N()), Mk.R1(N()), VES(N()), Vint(N()), Vint(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { W.p72(Vintp(N()), Mk.R3(N()), Mk.F1(N()), Vdouble(N()), Mk.R1(N()), VES(N()), Vint(N()), Vint(N())); h = X.H(h, X.Last()); }
  { W.li72(Vintp(N()), Mk.R3(N()), Mk.F1(N()), Vdouble(N()), Mk.R1(N()), VES(N()), Vint(N()), Vint(N())); h = X.H(h, X.Last()); }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { s72(Vintp(N()), Mk.R3(N()), Mk.F1(N()), Vdouble(N()), Mk.R1(N()), VES(N()), Vint(N()), Vint(N())); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length);
  { e72(Vintp(N()), Mk.R3(N()), Mk.F1(N()), Vdouble(N()), Mk.R1(N()), VES(N()), Vint(N()), Vint(N())); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn73")] public static extern R9 d73(R6 a0, sbyte a1);
[DllImport("libunm.so", EntryPoint = "fn73", SetLastError = true)] public static extern R9 e73(R6 a0, sbyte a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs73")] public static extern R9 s73(R6 a0, sbyte a1);
static readonly delegate* unmanaged[Cdecl]<R6, sbyte, R9> q73 = (delegate* unmanaged[Cdecl]<R6, sbyte, R9>)NativeLibrary.GetExport(X.Lib, "fn73");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T73(ulong h, int i) { try { { var x = d73(Mk.R6(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = d73(Mk.R6(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  try { { var x = q73(Mk.R6(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = q73(Mk.R6(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w73(Mk.R6(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p73(Mk.R6(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li73(Mk.R6(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s73(Mk.R6(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e73(Mk.R6(N()), Vsbyte(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn74")] public static extern R1 d74(nint a0, sbyte a1, R4 a2, R8 a3, long a4, R2 a5);
[DllImport("libunm.so", EntryPoint = "fn74", SetLastError = true)] public static extern R1 e74(nint a0, sbyte a1, R4 a2, R8 a3, long a4, R2 a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs74")] public static extern R1 s74(nint a0, sbyte a1, R4 a2, R8 a3, long a4, R2 a5);
static readonly delegate* unmanaged[Thiscall]<nint, sbyte, R4, R8, long, R2, R1> q74 = (delegate* unmanaged[Thiscall]<nint, sbyte, R4, R8, long, R2, R1>)NativeLibrary.GetExport(X.Lib, "fm74");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T74(ulong h, int i) { { var x = d74(Vnint(N()), Vsbyte(N()), Mk.R4(N()), Mk.R8(N()), Vlong(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = q74(Vnint(N()), Vsbyte(N()), Mk.R4(N()), Mk.R8(N()), Vlong(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = q74(Vnint(N()), Vsbyte(N()), Mk.R4(N()), Mk.R8(N()), Vlong(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w74(Vnint(N()), Vsbyte(N()), Mk.R4(N()), Mk.R8(N()), Vlong(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p74(Vnint(N()), Vsbyte(N()), Mk.R4(N()), Mk.R8(N()), Vlong(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li74(Vnint(N()), Vsbyte(N()), Mk.R4(N()), Mk.R8(N()), Vlong(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s74(Vnint(N()), Vsbyte(N()), Mk.R4(N()), Mk.R8(N()), Vlong(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e74(Vnint(N()), Vsbyte(N()), Mk.R4(N()), Mk.R8(N()), Vlong(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn75")] public static extern V2 d75(R3 a0, R4 a1, sbyte a2, EI a3, ES a4, D4 a5);
[DllImport("libunm.so", EntryPoint = "fn75", SetLastError = true)] public static extern V2 e75(R3 a0, R4 a1, sbyte a2, EI a3, ES a4, D4 a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs75")] public static extern V2 s75(R3 a0, R4 a1, sbyte a2, EI a3, ES a4, D4 a5);
static readonly delegate* unmanaged[SuppressGCTransition]<R3, R4, sbyte, EI, ES, D4, V2> q75 = (delegate* unmanaged[SuppressGCTransition]<R3, R4, sbyte, EI, ES, D4, V2>)NativeLibrary.GetExport(X.Lib, "fs75");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T75(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d75(Mk.R3(N()), Mk.R4(N()), Vsbyte(N()), VEI(N()), VES(N()), Mk.D4(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q75(Mk.R3(N()), Mk.R4(N()), Vsbyte(N()), VEI(N()), VES(N()), Mk.D4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.w75(Mk.R3(N()), Mk.R4(N()), Vsbyte(N()), VEI(N()), VES(N()), Mk.D4(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.p75(Mk.R3(N()), Mk.R4(N()), Vsbyte(N()), VEI(N()), VES(N()), Mk.D4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li75(Mk.R3(N()), Mk.R4(N()), Vsbyte(N()), VEI(N()), VES(N()), Mk.D4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s75(Mk.R3(N()), Mk.R4(N()), Vsbyte(N()), VEI(N()), VES(N()), Mk.D4(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = e75(Mk.R3(N()), Mk.R4(N()), Vsbyte(N()), VEI(N()), VES(N()), Mk.D4(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn76")] public static extern L2 d76(float a0);
[DllImport("libunm.so", EntryPoint = "fn76", SetLastError = true)] public static extern L2 e76(float a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs76")] public static extern L2 s76(float a0);
static readonly delegate* unmanaged[Stdcall]<float, L2> q76 = (delegate* unmanaged[Stdcall]<float, L2>)NativeLibrary.GetExport(X.Lib, "fn76");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T76(ulong h, int i) { try { { var x = d76(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = d76(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  { var x = q76(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w76(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p76(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li76(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s76(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length);
  object o6 = new int[3]; for (int k = 0; k < 3; k++) { var x = e76(Vfloat(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o6).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn77")] public static extern EB d77();
[DllImport("libunm.so", EntryPoint = "fn77", SetLastError = true)] public static extern EB e77();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs77")] public static extern EB s77();
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<EB> q77 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<EB>)NativeLibrary.GetExport(X.Lib, "fs77");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T77(ulong h, int i) { { var x = d77(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q77(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w77(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p77(); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li77(); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s77(); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = e77(); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn78")] public static extern M3 d78(EI a0, M2 a1, D4 a2, ES a3, EL a4, float a5, ulong a6, R7 a7, ulong a8, ulong a9, V3 a10, float a11, float a12);
[DllImport("libunm.so", EntryPoint = "fn78", SetLastError = true)] public static extern M3 e78(EI a0, M2 a1, D4 a2, ES a3, EL a4, float a5, ulong a6, R7 a7, ulong a8, ulong a9, V3 a10, float a11, float a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs78")] public static extern M3 s78(EI a0, M2 a1, D4 a2, ES a3, EL a4, float a5, ulong a6, R7 a7, ulong a8, ulong a9, V3 a10, float a11, float a12);
static readonly delegate* unmanaged[Cdecl]<EI, M2, D4, ES, EL, float, ulong, R7, ulong, ulong, V3, float, float, M3> q78 = (delegate* unmanaged[Cdecl]<EI, M2, D4, ES, EL, float, ulong, R7, ulong, ulong, V3, float, float, M3>)NativeLibrary.GetExport(X.Lib, "fn78");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T78(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d78(VEI(N()), Mk.M2(N()), Mk.D4(N()), VES(N()), VEL(N()), Vfloat(N()), Vulong(N()), Mk.R7(N()), Vulong(N()), Vulong(N()), Mk.V3(N()), Vfloat(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q78(VEI(N()), Mk.M2(N()), Mk.D4(N()), VES(N()), VEL(N()), Vfloat(N()), Vulong(N()), Mk.R7(N()), Vulong(N()), Vulong(N()), Mk.V3(N()), Vfloat(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w78(VEI(N()), Mk.M2(N()), Mk.D4(N()), VES(N()), VEL(N()), Vfloat(N()), Vulong(N()), Mk.R7(N()), Vulong(N()), Vulong(N()), Mk.V3(N()), Vfloat(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p78(VEI(N()), Mk.M2(N()), Mk.D4(N()), VES(N()), VEL(N()), Vfloat(N()), Vulong(N()), Mk.R7(N()), Vulong(N()), Vulong(N()), Mk.V3(N()), Vfloat(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li78(VEI(N()), Mk.M2(N()), Mk.D4(N()), VES(N()), VEL(N()), Vfloat(N()), Vulong(N()), Mk.R7(N()), Vulong(N()), Vulong(N()), Mk.V3(N()), Vfloat(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s78(VEI(N()), Mk.M2(N()), Mk.D4(N()), VES(N()), VEL(N()), Vfloat(N()), Vulong(N()), Mk.R7(N()), Vulong(N()), Vulong(N()), Mk.V3(N()), Vfloat(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e78(VEI(N()), Mk.M2(N()), Mk.D4(N()), VES(N()), VEL(N()), Vfloat(N()), Vulong(N()), Mk.R7(N()), Vulong(N()), Vulong(N()), Mk.V3(N()), Vfloat(N()), Vfloat(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn79")] public static extern void d79();
[DllImport("libunm.so", EntryPoint = "fn79", SetLastError = true)] public static extern void e79();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs79")] public static extern void s79();
static readonly delegate* unmanaged<void> q79 = (delegate* unmanaged<void>)NativeLibrary.GetExport(X.Lib, "fn79");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T79(ulong h, int i) { { d79(); h = X.H(h, X.Last()); }
  try { { q79(); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  try { { W.w79(); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { W.p79(); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { W.li79(); h = X.H(h, X.Last()); }
  try { { s79(); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { s79(); h = X.H(h, X.Last()); } } finally { { s79(); h = X.H(h, X.Last()); } }
  { e79(); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn80")] public static extern D2 d80(EL a0, ES a1, short a2, B3 a3, EL a4, L3 a5, EL a6, M2 a7, R2 a8, EL a9);
[DllImport("libunm.so", EntryPoint = "fn80", SetLastError = true)] public static extern D2 e80(EL a0, ES a1, short a2, B3 a3, EL a4, L3 a5, EL a6, M2 a7, R2 a8, EL a9);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs80")] public static extern D2 s80(EL a0, ES a1, short a2, B3 a3, EL a4, L3 a5, EL a6, M2 a7, R2 a8, EL a9);
static readonly delegate* unmanaged<EL, ES, short, B3, EL, L3, EL, M2, R2, EL, D2> q80 = (delegate* unmanaged<EL, ES, short, B3, EL, L3, EL, M2, R2, EL, D2>)NativeLibrary.GetExport(X.Lib, "fn80");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T80(ulong h, int i) { { var x = d80(VEL(N()), VES(N()), Vshort(N()), Mk.B3(N()), VEL(N()), Mk.L3(N()), VEL(N()), Mk.M2(N()), Mk.R2(N()), VEL(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q80(VEL(N()), VES(N()), Vshort(N()), Mk.B3(N()), VEL(N()), Mk.L3(N()), VEL(N()), Mk.M2(N()), Mk.R2(N()), VEL(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w80(VEL(N()), VES(N()), Vshort(N()), Mk.B3(N()), VEL(N()), Mk.L3(N()), VEL(N()), Mk.M2(N()), Mk.R2(N()), VEL(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p80(VEL(N()), VES(N()), Vshort(N()), Mk.B3(N()), VEL(N()), Mk.L3(N()), VEL(N()), Mk.M2(N()), Mk.R2(N()), VEL(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li80(VEL(N()), VES(N()), Vshort(N()), Mk.B3(N()), VEL(N()), Mk.L3(N()), VEL(N()), Mk.M2(N()), Mk.R2(N()), VEL(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s80(VEL(N()), VES(N()), Vshort(N()), Mk.B3(N()), VEL(N()), Mk.L3(N()), VEL(N()), Mk.M2(N()), Mk.R2(N()), VEL(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e80(VEL(N()), VES(N()), Vshort(N()), Mk.B3(N()), VEL(N()), Mk.L3(N()), VEL(N()), Mk.M2(N()), Mk.R2(N()), VEL(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn81")] public static extern ushort d81(M3 a0, R3 a1, B3 a2, int* a3, double a4, nint a5);
[DllImport("libunm.so", EntryPoint = "fn81", SetLastError = true)] public static extern ushort e81(M3 a0, R3 a1, B3 a2, int* a3, double a4, nint a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs81")] public static extern ushort s81(M3 a0, R3 a1, B3 a2, int* a3, double a4, nint a5);
static readonly delegate* unmanaged<M3, R3, B3, int*, double, nint, ushort> q81 = (delegate* unmanaged<M3, R3, B3, int*, double, nint, ushort>)NativeLibrary.GetExport(X.Lib, "fn81");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T81(ulong h, int i) { { var x = d81(Mk.M3(N()), Mk.R3(N()), Mk.B3(N()), Vintp(N()), Vdouble(N()), Vnint(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q81(Mk.M3(N()), Mk.R3(N()), Mk.B3(N()), Vintp(N()), Vdouble(N()), Vnint(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w81(Mk.M3(N()), Mk.R3(N()), Mk.B3(N()), Vintp(N()), Vdouble(N()), Vnint(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p81(Mk.M3(N()), Mk.R3(N()), Mk.B3(N()), Vintp(N()), Vdouble(N()), Vnint(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li81(Mk.M3(N()), Mk.R3(N()), Mk.B3(N()), Vintp(N()), Vdouble(N()), Vnint(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s81(Mk.M3(N()), Mk.R3(N()), Mk.B3(N()), Vintp(N()), Vdouble(N()), Vnint(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = e81(Mk.M3(N()), Mk.R3(N()), Mk.B3(N()), Vintp(N()), Vdouble(N()), Vnint(N())); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn82")] public static extern ushort d82(int* a0, int a1, F1 a2, R1 a3, M2 a4);
[DllImport("libunm.so", EntryPoint = "fn82", SetLastError = true)] public static extern ushort e82(int* a0, int a1, F1 a2, R1 a3, M2 a4);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs82")] public static extern ushort s82(int* a0, int a1, F1 a2, R1 a3, M2 a4);
static readonly delegate* unmanaged[SuppressGCTransition]<int*, int, F1, R1, M2, ushort> q82 = (delegate* unmanaged[SuppressGCTransition]<int*, int, F1, R1, M2, ushort>)NativeLibrary.GetExport(X.Lib, "fs82");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T82(ulong h, int i) { { var x = d82(Vintp(N()), Vint(N()), Mk.F1(N()), Mk.R1(N()), Mk.M2(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q82(Vintp(N()), Vint(N()), Mk.F1(N()), Mk.R1(N()), Mk.M2(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = W.w82(Vintp(N()), Vint(N()), Mk.F1(N()), Mk.R1(N()), Mk.M2(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.w82(Vintp(N()), Vint(N()), Mk.F1(N()), Mk.R1(N()), Mk.M2(N())); h = X.H(h, x); h = X.H(h, X.Last()); } } finally {  }
  { var x = W.p82(Vintp(N()), Vint(N()), Mk.F1(N()), Mk.R1(N()), Mk.M2(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li82(Vintp(N()), Vint(N()), Mk.F1(N()), Mk.R1(N()), Mk.M2(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s82(Vintp(N()), Vint(N()), Mk.F1(N()), Mk.R1(N()), Mk.M2(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = e82(Vintp(N()), Vint(N()), Mk.F1(N()), Mk.R1(N()), Mk.M2(N())); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = e82(Vintp(N()), Vint(N()), Mk.F1(N()), Mk.R1(N()), Mk.M2(N())); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } } return h; }
[DllImport("libunm.so", EntryPoint = "fn83")] public static extern void d83(EB a0, R2 a1, R9 a2, uint a3);
[DllImport("libunm.so", EntryPoint = "fn83", SetLastError = true)] public static extern void e83(EB a0, R2 a1, R9 a2, uint a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs83")] public static extern void s83(EB a0, R2 a1, R9 a2, uint a3);
static readonly delegate* unmanaged[Cdecl]<EB, R2, R9, uint, void> q83 = (delegate* unmanaged[Cdecl]<EB, R2, R9, uint, void>)NativeLibrary.GetExport(X.Lib, "fn83");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T83(ulong h, int i) { { d83(VEB(N()), Mk.R2(N()), Mk.R9(N()), Vuint(N())); h = X.H(h, X.Last()); }
  { q83(VEB(N()), Mk.R2(N()), Mk.R9(N()), Vuint(N())); h = X.H(h, X.Last()); }
  { W.w83(VEB(N()), Mk.R2(N()), Mk.R9(N()), Vuint(N())); h = X.H(h, X.Last()); }
  { W.p83(VEB(N()), Mk.R2(N()), Mk.R9(N()), Vuint(N())); h = X.H(h, X.Last()); }
  { W.li83(VEB(N()), Mk.R2(N()), Mk.R9(N()), Vuint(N())); h = X.H(h, X.Last()); }
  try { { s83(VEB(N()), Mk.R2(N()), Mk.R9(N()), Vuint(N())); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  try { { e83(VEB(N()), Mk.R2(N()), Mk.R9(N()), Vuint(N())); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { e83(VEB(N()), Mk.R2(N()), Mk.R9(N()), Vuint(N())); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn84")] public static extern R6 d84(EI a0, B3 a1, float a2, float a3, nint a4, double a5, ulong a6, EB a7, R7 a8, I1 a9, double a10, EI a11, double a12);
[DllImport("libunm.so", EntryPoint = "fn84", SetLastError = true)] public static extern R6 e84(EI a0, B3 a1, float a2, float a3, nint a4, double a5, ulong a6, EB a7, R7 a8, I1 a9, double a10, EI a11, double a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs84")] public static extern R6 s84(EI a0, B3 a1, float a2, float a3, nint a4, double a5, ulong a6, EB a7, R7 a8, I1 a9, double a10, EI a11, double a12);
static readonly delegate* unmanaged[Cdecl]<EI, B3, float, float, nint, double, ulong, EB, R7, I1, double, EI, double, R6> q84 = (delegate* unmanaged[Cdecl]<EI, B3, float, float, nint, double, ulong, EB, R7, I1, double, EI, double, R6>)NativeLibrary.GetExport(X.Lib, "fn84");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T84(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d84(VEI(N()), Mk.B3(N()), Vfloat(N()), Vfloat(N()), Vnint(N()), Vdouble(N()), Vulong(N()), VEB(N()), Mk.R7(N()), Mk.I1(N()), Vdouble(N()), VEI(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q84(VEI(N()), Mk.B3(N()), Vfloat(N()), Vfloat(N()), Vnint(N()), Vdouble(N()), Vulong(N()), VEB(N()), Mk.R7(N()), Mk.I1(N()), Vdouble(N()), VEI(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w84(VEI(N()), Mk.B3(N()), Vfloat(N()), Vfloat(N()), Vnint(N()), Vdouble(N()), Vulong(N()), VEB(N()), Mk.R7(N()), Mk.I1(N()), Vdouble(N()), VEI(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p84(VEI(N()), Mk.B3(N()), Vfloat(N()), Vfloat(N()), Vnint(N()), Vdouble(N()), Vulong(N()), VEB(N()), Mk.R7(N()), Mk.I1(N()), Vdouble(N()), VEI(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li84(VEI(N()), Mk.B3(N()), Vfloat(N()), Vfloat(N()), Vnint(N()), Vdouble(N()), Vulong(N()), VEB(N()), Mk.R7(N()), Mk.I1(N()), Vdouble(N()), VEI(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s84(VEI(N()), Mk.B3(N()), Vfloat(N()), Vfloat(N()), Vnint(N()), Vdouble(N()), Vulong(N()), VEB(N()), Mk.R7(N()), Mk.I1(N()), Vdouble(N()), VEI(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e84(VEI(N()), Mk.B3(N()), Vfloat(N()), Vfloat(N()), Vnint(N()), Vdouble(N()), Vulong(N()), VEB(N()), Mk.R7(N()), Mk.I1(N()), Vdouble(N()), VEI(N()), Vdouble(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn85")] public static extern I1 d85(float a0);
[DllImport("libunm.so", EntryPoint = "fn85", SetLastError = true)] public static extern I1 e85(float a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs85")] public static extern I1 s85(float a0);
static readonly delegate* unmanaged[SuppressGCTransition]<float, I1> q85 = (delegate* unmanaged[SuppressGCTransition]<float, I1>)NativeLibrary.GetExport(X.Lib, "fs85");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T85(ulong h, int i) { { var x = d85(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q85(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { var x = W.w85(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.p85(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.li85(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s85(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = e85(Vfloat(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = e85(Vfloat(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } } return h; }
[DllImport("libunm.so", EntryPoint = "fn86")] public static extern R8 d86(R7 a0, float a1, ushort a2, float a3);
[DllImport("libunm.so", EntryPoint = "fn86", SetLastError = true)] public static extern R8 e86(R7 a0, float a1, ushort a2, float a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs86")] public static extern R8 s86(R7 a0, float a1, ushort a2, float a3);
static readonly delegate* unmanaged[SuppressGCTransition]<R7, float, ushort, float, R8> q86 = (delegate* unmanaged[SuppressGCTransition]<R7, float, ushort, float, R8>)NativeLibrary.GetExport(X.Lib, "fs86");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T86(ulong h, int i) { { var x = d86(Mk.R7(N()), Vfloat(N()), Vushort(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q86(Mk.R7(N()), Vfloat(N()), Vushort(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w86(Mk.R7(N()), Vfloat(N()), Vushort(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p86(Mk.R7(N()), Vfloat(N()), Vushort(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li86(Mk.R7(N()), Vfloat(N()), Vushort(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s86(Mk.R7(N()), Vfloat(N()), Vushort(N()), Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e86(Mk.R7(N()), Vfloat(N()), Vushort(N()), Vfloat(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn87")] public static extern L2 d87(float a0);
[DllImport("libunm.so", EntryPoint = "fn87", SetLastError = true)] public static extern L2 e87(float a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs87")] public static extern L2 s87(float a0);
static readonly delegate* unmanaged[Cdecl]<float, L2> q87 = (delegate* unmanaged[Cdecl]<float, L2>)NativeLibrary.GetExport(X.Lib, "fn87");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T87(ulong h, int i) { try { { var x = d87(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = d87(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  try { { var x = q87(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.w87(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p87(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li87(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s87(Vfloat(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e87(Vfloat(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn88")] public static extern EL d88(sbyte a0, byte a1, B3 a2, float a3, EI a4, float a5, float a6, I1 a7, int* a8, EI a9, M3 a10, byte a11, D2 a12);
[DllImport("libunm.so", EntryPoint = "fn88", SetLastError = true)] public static extern EL e88(sbyte a0, byte a1, B3 a2, float a3, EI a4, float a5, float a6, I1 a7, int* a8, EI a9, M3 a10, byte a11, D2 a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs88")] public static extern EL s88(sbyte a0, byte a1, B3 a2, float a3, EI a4, float a5, float a6, I1 a7, int* a8, EI a9, M3 a10, byte a11, D2 a12);
static readonly delegate* unmanaged<sbyte, byte, B3, float, EI, float, float, I1, int*, EI, M3, byte, D2, EL> q88 = (delegate* unmanaged<sbyte, byte, B3, float, EI, float, float, I1, int*, EI, M3, byte, D2, EL>)NativeLibrary.GetExport(X.Lib, "fn88");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T88(ulong h, int i) { { var x = d88(Vsbyte(N()), Vbyte(N()), Mk.B3(N()), Vfloat(N()), VEI(N()), Vfloat(N()), Vfloat(N()), Mk.I1(N()), Vintp(N()), VEI(N()), Mk.M3(N()), Vbyte(N()), Mk.D2(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q88(Vsbyte(N()), Vbyte(N()), Mk.B3(N()), Vfloat(N()), VEI(N()), Vfloat(N()), Vfloat(N()), Mk.I1(N()), Vintp(N()), VEI(N()), Mk.M3(N()), Vbyte(N()), Mk.D2(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w88(Vsbyte(N()), Vbyte(N()), Mk.B3(N()), Vfloat(N()), VEI(N()), Vfloat(N()), Vfloat(N()), Mk.I1(N()), Vintp(N()), VEI(N()), Mk.M3(N()), Vbyte(N()), Mk.D2(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p88(Vsbyte(N()), Vbyte(N()), Mk.B3(N()), Vfloat(N()), VEI(N()), Vfloat(N()), Vfloat(N()), Mk.I1(N()), Vintp(N()), VEI(N()), Mk.M3(N()), Vbyte(N()), Mk.D2(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li88(Vsbyte(N()), Vbyte(N()), Mk.B3(N()), Vfloat(N()), VEI(N()), Vfloat(N()), Vfloat(N()), Mk.I1(N()), Vintp(N()), VEI(N()), Mk.M3(N()), Vbyte(N()), Mk.D2(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s88(Vsbyte(N()), Vbyte(N()), Mk.B3(N()), Vfloat(N()), VEI(N()), Vfloat(N()), Vfloat(N()), Mk.I1(N()), Vintp(N()), VEI(N()), Mk.M3(N()), Vbyte(N()), Mk.D2(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = e88(Vsbyte(N()), Vbyte(N()), Mk.B3(N()), Vfloat(N()), VEI(N()), Vfloat(N()), Vfloat(N()), Mk.I1(N()), Vintp(N()), VEI(N()), Mk.M3(N()), Vbyte(N()), Mk.D2(N())); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn89")] public static extern M3 d89(float a0, double a1, ushort a2);
[DllImport("libunm.so", EntryPoint = "fn89", SetLastError = true)] public static extern M3 e89(float a0, double a1, ushort a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs89")] public static extern M3 s89(float a0, double a1, ushort a2);
static readonly delegate* unmanaged<float, double, ushort, M3> q89 = (delegate* unmanaged<float, double, ushort, M3>)NativeLibrary.GetExport(X.Lib, "fn89");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T89(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d89(Vfloat(N()), Vdouble(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q89(Vfloat(N()), Vdouble(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w89(Vfloat(N()), Vdouble(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p89(Vfloat(N()), Vdouble(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.li89(Vfloat(N()), Vdouble(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = s89(Vfloat(N()), Vdouble(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e89(Vfloat(N()), Vdouble(N()), Vushort(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn90")] public static extern R7 d90(double a0, M2 a1);
[DllImport("libunm.so", EntryPoint = "fn90", SetLastError = true)] public static extern R7 e90(double a0, M2 a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs90")] public static extern R7 s90(double a0, M2 a1);
static readonly delegate* unmanaged[SuppressGCTransition]<double, M2, R7> q90 = (delegate* unmanaged[SuppressGCTransition]<double, M2, R7>)NativeLibrary.GetExport(X.Lib, "fs90");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T90(ulong h, int i) { try { { var x = d90(Vdouble(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = q90(Vdouble(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w90(Vdouble(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p90(Vdouble(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li90(Vdouble(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s90(Vdouble(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e90(Vdouble(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn91")] public static extern long d91(double a0, float a1, int* a2, ulong a3);
[DllImport("libunm.so", EntryPoint = "fn91", SetLastError = true)] public static extern long e91(double a0, float a1, int* a2, ulong a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs91")] public static extern long s91(double a0, float a1, int* a2, ulong a3);
static readonly delegate* unmanaged[Cdecl]<double, float, int*, ulong, long> q91 = (delegate* unmanaged[Cdecl]<double, float, int*, ulong, long>)NativeLibrary.GetExport(X.Lib, "fn91");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T91(ulong h, int i) { { var x = d91(Vdouble(N()), Vfloat(N()), Vintp(N()), Vulong(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = q91(Vdouble(N()), Vfloat(N()), Vintp(N()), Vulong(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.w91(Vdouble(N()), Vfloat(N()), Vintp(N()), Vulong(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p91(Vdouble(N()), Vfloat(N()), Vintp(N()), Vulong(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = W.li91(Vdouble(N()), Vfloat(N()), Vintp(N()), Vulong(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = s91(Vdouble(N()), Vfloat(N()), Vintp(N()), Vulong(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = e91(Vdouble(N()), Vfloat(N()), Vintp(N()), Vulong(N())); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn92")] public static extern void d92(M3 a0, float a1, R9 a2, B3 a3);
[DllImport("libunm.so", EntryPoint = "fn92", SetLastError = true)] public static extern void e92(M3 a0, float a1, R9 a2, B3 a3);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs92")] public static extern void s92(M3 a0, float a1, R9 a2, B3 a3);
static readonly delegate* unmanaged[Stdcall]<M3, float, R9, B3, void> q92 = (delegate* unmanaged[Stdcall]<M3, float, R9, B3, void>)NativeLibrary.GetExport(X.Lib, "fn92");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T92(ulong h, int i) { { d92(Mk.M3(N()), Vfloat(N()), Mk.R9(N()), Mk.B3(N())); h = X.H(h, X.Last()); }
  { q92(Mk.M3(N()), Vfloat(N()), Mk.R9(N()), Mk.B3(N())); h = X.H(h, X.Last()); }
  { W.w92(Mk.M3(N()), Vfloat(N()), Mk.R9(N()), Mk.B3(N())); h = X.H(h, X.Last()); }
  { W.p92(Mk.M3(N()), Vfloat(N()), Mk.R9(N()), Mk.B3(N())); h = X.H(h, X.Last()); }
  try { { W.li92(Mk.M3(N()), Vfloat(N()), Mk.R9(N()), Mk.B3(N())); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { W.li92(Mk.M3(N()), Vfloat(N()), Mk.R9(N()), Mk.B3(N())); h = X.H(h, X.Last()); } }
  try { { s92(Mk.M3(N()), Vfloat(N()), Mk.R9(N()), Mk.B3(N())); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { e92(Mk.M3(N()), Vfloat(N()), Mk.R9(N()), Mk.B3(N())); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn93")] public static extern M1 d93();
[DllImport("libunm.so", EntryPoint = "fn93", SetLastError = true)] public static extern M1 e93();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs93")] public static extern M1 s93();
static readonly delegate* unmanaged<M1> q93 = (delegate* unmanaged<M1>)NativeLibrary.GetExport(X.Lib, "fn93");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T93(ulong h, int i) { { var x = d93(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q93(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w93(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p93(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li93(); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = s93(); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = s93(); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  object o6 = new int[3]; for (int k = 0; k < 3; k++) { var x = e93(); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o6).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn94")] public static extern short d94(ES a0, EL a1, L3 a2, B3 a3, long a4, R0 a5, long a6, double a7, F1 a8, EB a9);
[DllImport("libunm.so", EntryPoint = "fn94", SetLastError = true)] public static extern short e94(ES a0, EL a1, L3 a2, B3 a3, long a4, R0 a5, long a6, double a7, F1 a8, EB a9);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs94")] public static extern short s94(ES a0, EL a1, L3 a2, B3 a3, long a4, R0 a5, long a6, double a7, F1 a8, EB a9);
static readonly delegate* unmanaged[SuppressGCTransition]<ES, EL, L3, B3, long, R0, long, double, F1, EB, short> q94 = (delegate* unmanaged[SuppressGCTransition]<ES, EL, L3, B3, long, R0, long, double, F1, EB, short>)NativeLibrary.GetExport(X.Lib, "fs94");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T94(ulong h, int i) { { var x = d94(VES(N()), VEL(N()), Mk.L3(N()), Mk.B3(N()), Vlong(N()), Mk.R0(N()), Vlong(N()), Vdouble(N()), Mk.F1(N()), VEB(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = q94(VES(N()), VEL(N()), Mk.L3(N()), Mk.B3(N()), Vlong(N()), Mk.R0(N()), Vlong(N()), Vdouble(N()), Mk.F1(N()), VEB(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w94(VES(N()), VEL(N()), Mk.L3(N()), Mk.B3(N()), Vlong(N()), Mk.R0(N()), Vlong(N()), Vdouble(N()), Mk.F1(N()), VEB(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p94(VES(N()), VEL(N()), Mk.L3(N()), Mk.B3(N()), Vlong(N()), Mk.R0(N()), Vlong(N()), Vdouble(N()), Mk.F1(N()), VEB(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li94(VES(N()), VEL(N()), Mk.L3(N()), Mk.B3(N()), Vlong(N()), Mk.R0(N()), Vlong(N()), Vdouble(N()), Mk.F1(N()), VEB(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s94(VES(N()), VEL(N()), Mk.L3(N()), Mk.B3(N()), Vlong(N()), Mk.R0(N()), Vlong(N()), Vdouble(N()), Mk.F1(N()), VEB(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = e94(VES(N()), VEL(N()), Mk.L3(N()), Mk.B3(N()), Vlong(N()), Mk.R0(N()), Vlong(N()), Vdouble(N()), Mk.F1(N()), VEB(N())); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn95")] public static extern short d95(R5 a0, M1 a1, float a2, int* a3, V3 a4, float a5, R4 a6, L2 a7, double a8, uint a9, uint a10, float a11, uint a12);
[DllImport("libunm.so", EntryPoint = "fn95", SetLastError = true)] public static extern short e95(R5 a0, M1 a1, float a2, int* a3, V3 a4, float a5, R4 a6, L2 a7, double a8, uint a9, uint a10, float a11, uint a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs95")] public static extern short s95(R5 a0, M1 a1, float a2, int* a3, V3 a4, float a5, R4 a6, L2 a7, double a8, uint a9, uint a10, float a11, uint a12);
static readonly delegate* unmanaged[Cdecl]<R5, M1, float, int*, V3, float, R4, L2, double, uint, uint, float, uint, short> q95 = (delegate* unmanaged[Cdecl]<R5, M1, float, int*, V3, float, R4, L2, double, uint, uint, float, uint, short>)NativeLibrary.GetExport(X.Lib, "fn95");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T95(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d95(Mk.R5(N()), Mk.M1(N()), Vfloat(N()), Vintp(N()), Mk.V3(N()), Vfloat(N()), Mk.R4(N()), Mk.L2(N()), Vdouble(N()), Vuint(N()), Vuint(N()), Vfloat(N()), Vuint(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q95(Mk.R5(N()), Mk.M1(N()), Vfloat(N()), Vintp(N()), Mk.V3(N()), Vfloat(N()), Mk.R4(N()), Mk.L2(N()), Vdouble(N()), Vuint(N()), Vuint(N()), Vfloat(N()), Vuint(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w95(Mk.R5(N()), Mk.M1(N()), Vfloat(N()), Vintp(N()), Mk.V3(N()), Vfloat(N()), Mk.R4(N()), Mk.L2(N()), Vdouble(N()), Vuint(N()), Vuint(N()), Vfloat(N()), Vuint(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p95(Mk.R5(N()), Mk.M1(N()), Vfloat(N()), Vintp(N()), Mk.V3(N()), Vfloat(N()), Mk.R4(N()), Mk.L2(N()), Vdouble(N()), Vuint(N()), Vuint(N()), Vfloat(N()), Vuint(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li95(Mk.R5(N()), Mk.M1(N()), Vfloat(N()), Vintp(N()), Mk.V3(N()), Vfloat(N()), Mk.R4(N()), Mk.L2(N()), Vdouble(N()), Vuint(N()), Vuint(N()), Vfloat(N()), Vuint(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = s95(Mk.R5(N()), Mk.M1(N()), Vfloat(N()), Vintp(N()), Mk.V3(N()), Vfloat(N()), Mk.R4(N()), Mk.L2(N()), Vdouble(N()), Vuint(N()), Vuint(N()), Vfloat(N()), Vuint(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  object o6 = new int[3]; for (int k = 0; k < 3; k++) { var x = e95(Mk.R5(N()), Mk.M1(N()), Vfloat(N()), Vintp(N()), Mk.V3(N()), Vfloat(N()), Mk.R4(N()), Mk.L2(N()), Vdouble(N()), Vuint(N()), Vuint(N()), Vfloat(N()), Vuint(N())); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o6).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn96")] public static extern R8 d96();
[DllImport("libunm.so", EntryPoint = "fn96", SetLastError = true)] public static extern R8 e96();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs96")] public static extern R8 s96();
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<R8> q96 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<R8>)NativeLibrary.GetExport(X.Lib, "fs96");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T96(ulong h, int i) { { var x = d96(); h = x.H(h); h = X.H(h, X.Last()); }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q96(); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { var x = W.w96(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p96(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li96(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s96(); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = e96(); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = e96(); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn97")] public static extern M1 d97(float a0, float a1, R4 a2, B3 a3, EB a4, byte a5, float a6, double a7);
[DllImport("libunm.so", EntryPoint = "fn97", SetLastError = true)] public static extern M1 e97(float a0, float a1, R4 a2, B3 a3, EB a4, byte a5, float a6, double a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs97")] public static extern M1 s97(float a0, float a1, R4 a2, B3 a3, EB a4, byte a5, float a6, double a7);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<float, float, R4, B3, EB, byte, float, double, M1> q97 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<float, float, R4, B3, EB, byte, float, double, M1>)NativeLibrary.GetExport(X.Lib, "fs97");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T97(ulong h, int i) { { var x = d97(Vfloat(N()), Vfloat(N()), Mk.R4(N()), Mk.B3(N()), VEB(N()), Vbyte(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q97(Vfloat(N()), Vfloat(N()), Mk.R4(N()), Mk.B3(N()), VEB(N()), Vbyte(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w97(Vfloat(N()), Vfloat(N()), Mk.R4(N()), Mk.B3(N()), VEB(N()), Vbyte(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p97(Vfloat(N()), Vfloat(N()), Mk.R4(N()), Mk.B3(N()), VEB(N()), Vbyte(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li97(Vfloat(N()), Vfloat(N()), Mk.R4(N()), Mk.B3(N()), VEB(N()), Vbyte(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s97(Vfloat(N()), Vfloat(N()), Mk.R4(N()), Mk.B3(N()), VEB(N()), Vbyte(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length);
  try { { var x = e97(Vfloat(N()), Vfloat(N()), Mk.R4(N()), Mk.B3(N()), VEB(N()), Vbyte(N()), Vfloat(N()), Vdouble(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn98")] public static extern I1 d98(ES a0, R0 a1);
[DllImport("libunm.so", EntryPoint = "fn98", SetLastError = true)] public static extern I1 e98(ES a0, R0 a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs98")] public static extern I1 s98(ES a0, R0 a1);
static readonly delegate* unmanaged[Cdecl]<ES, R0, I1> q98 = (delegate* unmanaged[Cdecl]<ES, R0, I1>)NativeLibrary.GetExport(X.Lib, "fn98");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T98(ulong h, int i) { { var x = d98(VES(N()), Mk.R0(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = q98(VES(N()), Mk.R0(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w98(VES(N()), Mk.R0(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p98(VES(N()), Mk.R0(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li98(VES(N()), Mk.R0(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s98(VES(N()), Mk.R0(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length);
  { var x = e98(VES(N()), Mk.R0(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn99")] public static extern R1 d99(ES a0, ushort a1, float a2, R7 a3, R5 a4, R0 a5, D2 a6, R8 a7);
[DllImport("libunm.so", EntryPoint = "fn99", SetLastError = true)] public static extern R1 e99(ES a0, ushort a1, float a2, R7 a3, R5 a4, R0 a5, D2 a6, R8 a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs99")] public static extern R1 s99(ES a0, ushort a1, float a2, R7 a3, R5 a4, R0 a5, D2 a6, R8 a7);
static readonly delegate* unmanaged<ES, ushort, float, R7, R5, R0, D2, R8, R1> q99 = (delegate* unmanaged<ES, ushort, float, R7, R5, R0, D2, R8, R1>)NativeLibrary.GetExport(X.Lib, "fn99");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T99(ulong h, int i) { try { { var x = d99(VES(N()), Vushort(N()), Vfloat(N()), Mk.R7(N()), Mk.R5(N()), Mk.R0(N()), Mk.D2(N()), Mk.R8(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = d99(VES(N()), Vushort(N()), Vfloat(N()), Mk.R7(N()), Mk.R5(N()), Mk.R0(N()), Mk.D2(N()), Mk.R8(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  { var x = q99(VES(N()), Vushort(N()), Vfloat(N()), Mk.R7(N()), Mk.R5(N()), Mk.R0(N()), Mk.D2(N()), Mk.R8(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w99(VES(N()), Vushort(N()), Vfloat(N()), Mk.R7(N()), Mk.R5(N()), Mk.R0(N()), Mk.D2(N()), Mk.R8(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p99(VES(N()), Vushort(N()), Vfloat(N()), Mk.R7(N()), Mk.R5(N()), Mk.R0(N()), Mk.D2(N()), Mk.R8(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  { var x = W.li99(VES(N()), Vushort(N()), Vfloat(N()), Mk.R7(N()), Mk.R5(N()), Mk.R0(N()), Mk.D2(N()), Mk.R8(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s99(VES(N()), Vushort(N()), Vfloat(N()), Mk.R7(N()), Mk.R5(N()), Mk.R0(N()), Mk.D2(N()), Mk.R8(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = e99(VES(N()), Vushort(N()), Vfloat(N()), Mk.R7(N()), Mk.R5(N()), Mk.R0(N()), Mk.D2(N()), Mk.R8(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = e99(VES(N()), Vushort(N()), Vfloat(N()), Mk.R7(N()), Mk.R5(N()), Mk.R0(N()), Mk.D2(N()), Mk.R8(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } } finally { { var x = e99(VES(N()), Vushort(N()), Vfloat(N()), Mk.R7(N()), Mk.R5(N()), Mk.R0(N()), Mk.D2(N()), Mk.R8(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } } return h; }
[DllImport("libunm.so", EntryPoint = "fn100")] public static extern void d100();
[DllImport("libunm.so", EntryPoint = "fn100", SetLastError = true)] public static extern void e100();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs100")] public static extern void s100();
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<void> q100 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<void>)NativeLibrary.GetExport(X.Lib, "fs100");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T100(ulong h, int i) { { d100(); h = X.H(h, X.Last()); }
  { q100(); h = X.H(h, X.Last()); }
  { W.w100(); h = X.H(h, X.Last()); }
  { W.p100(); h = X.H(h, X.Last()); }
  { W.li100(); h = X.H(h, X.Last()); }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { s100(); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length);
  object o6 = new int[3]; for (int k = 0; k < 3; k++) { e100(); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o6).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn101")] public static extern R5 d101(R5 a0, double a1, D2 a2, R6 a3, int* a4, nint a5, short a6, double a7);
[DllImport("libunm.so", EntryPoint = "fn101", SetLastError = true)] public static extern R5 e101(R5 a0, double a1, D2 a2, R6 a3, int* a4, nint a5, short a6, double a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs101")] public static extern R5 s101(R5 a0, double a1, D2 a2, R6 a3, int* a4, nint a5, short a6, double a7);
static readonly delegate* unmanaged[Cdecl]<R5, double, D2, R6, int*, nint, short, double, R5> q101 = (delegate* unmanaged[Cdecl]<R5, double, D2, R6, int*, nint, short, double, R5>)NativeLibrary.GetExport(X.Lib, "fn101");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T101(ulong h, int i) { { var x = d101(Mk.R5(N()), Vdouble(N()), Mk.D2(N()), Mk.R6(N()), Vintp(N()), Vnint(N()), Vshort(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q101(Mk.R5(N()), Vdouble(N()), Mk.D2(N()), Mk.R6(N()), Vintp(N()), Vnint(N()), Vshort(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w101(Mk.R5(N()), Vdouble(N()), Mk.D2(N()), Mk.R6(N()), Vintp(N()), Vnint(N()), Vshort(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p101(Mk.R5(N()), Vdouble(N()), Mk.D2(N()), Mk.R6(N()), Vintp(N()), Vnint(N()), Vshort(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li101(Mk.R5(N()), Vdouble(N()), Mk.D2(N()), Mk.R6(N()), Vintp(N()), Vnint(N()), Vshort(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s101(Mk.R5(N()), Vdouble(N()), Mk.D2(N()), Mk.R6(N()), Vintp(N()), Vnint(N()), Vshort(N()), Vdouble(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e101(Mk.R5(N()), Vdouble(N()), Mk.D2(N()), Mk.R6(N()), Vintp(N()), Vnint(N()), Vshort(N()), Vdouble(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn102")] public static extern D2 d102(ushort a0, double a1, int* a2);
[DllImport("libunm.so", EntryPoint = "fn102", SetLastError = true)] public static extern D2 e102(ushort a0, double a1, int* a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs102")] public static extern D2 s102(ushort a0, double a1, int* a2);
static readonly delegate* unmanaged[SuppressGCTransition]<ushort, double, int*, D2> q102 = (delegate* unmanaged[SuppressGCTransition]<ushort, double, int*, D2>)NativeLibrary.GetExport(X.Lib, "fs102");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T102(ulong h, int i) { { var x = d102(Vushort(N()), Vdouble(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q102(Vushort(N()), Vdouble(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w102(Vushort(N()), Vdouble(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p102(Vushort(N()), Vdouble(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li102(Vushort(N()), Vdouble(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s102(Vushort(N()), Vdouble(N()), Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e102(Vushort(N()), Vdouble(N()), Vintp(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn103")] public static extern V2 d103(uint a0, R2 a1, R5 a2, double a3, double a4, M2 a5, D2 a6, R6 a7);
[DllImport("libunm.so", EntryPoint = "fn103", SetLastError = true)] public static extern V2 e103(uint a0, R2 a1, R5 a2, double a3, double a4, M2 a5, D2 a6, R6 a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs103")] public static extern V2 s103(uint a0, R2 a1, R5 a2, double a3, double a4, M2 a5, D2 a6, R6 a7);
static readonly delegate* unmanaged[Cdecl]<uint, R2, R5, double, double, M2, D2, R6, V2> q103 = (delegate* unmanaged[Cdecl]<uint, R2, R5, double, double, M2, D2, R6, V2>)NativeLibrary.GetExport(X.Lib, "fn103");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T103(ulong h, int i) { { var x = d103(Vuint(N()), Mk.R2(N()), Mk.R5(N()), Vdouble(N()), Vdouble(N()), Mk.M2(N()), Mk.D2(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q103(Vuint(N()), Mk.R2(N()), Mk.R5(N()), Vdouble(N()), Vdouble(N()), Mk.M2(N()), Mk.D2(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w103(Vuint(N()), Mk.R2(N()), Mk.R5(N()), Vdouble(N()), Vdouble(N()), Mk.M2(N()), Mk.D2(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p103(Vuint(N()), Mk.R2(N()), Mk.R5(N()), Vdouble(N()), Vdouble(N()), Mk.M2(N()), Mk.D2(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li103(Vuint(N()), Mk.R2(N()), Mk.R5(N()), Vdouble(N()), Vdouble(N()), Mk.M2(N()), Mk.D2(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s103(Vuint(N()), Mk.R2(N()), Mk.R5(N()), Vdouble(N()), Vdouble(N()), Mk.M2(N()), Mk.D2(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e103(Vuint(N()), Mk.R2(N()), Mk.R5(N()), Vdouble(N()), Vdouble(N()), Mk.M2(N()), Mk.D2(N()), Mk.R6(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn104")] public static extern V3 d104();
[DllImport("libunm.so", EntryPoint = "fn104", SetLastError = true)] public static extern V3 e104();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs104")] public static extern V3 s104();
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<V3> q104 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<V3>)NativeLibrary.GetExport(X.Lib, "fs104");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T104(ulong h, int i) { { var x = d104(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q104(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w104(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p104(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li104(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s104(); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = e104(); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = e104(); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn105")] public static extern D2 d105(float a0, int a1, ES a2, uint a3, long a4, V2 a5);
[DllImport("libunm.so", EntryPoint = "fn105", SetLastError = true)] public static extern D2 e105(float a0, int a1, ES a2, uint a3, long a4, V2 a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs105")] public static extern D2 s105(float a0, int a1, ES a2, uint a3, long a4, V2 a5);
static readonly delegate* unmanaged[Cdecl]<float, int, ES, uint, long, V2, D2> q105 = (delegate* unmanaged[Cdecl]<float, int, ES, uint, long, V2, D2>)NativeLibrary.GetExport(X.Lib, "fn105");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T105(ulong h, int i) { { var x = d105(Vfloat(N()), Vint(N()), VES(N()), Vuint(N()), Vlong(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q105(Vfloat(N()), Vint(N()), VES(N()), Vuint(N()), Vlong(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w105(Vfloat(N()), Vint(N()), VES(N()), Vuint(N()), Vlong(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p105(Vfloat(N()), Vint(N()), VES(N()), Vuint(N()), Vlong(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li105(Vfloat(N()), Vint(N()), VES(N()), Vuint(N()), Vlong(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s105(Vfloat(N()), Vint(N()), VES(N()), Vuint(N()), Vlong(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e105(Vfloat(N()), Vint(N()), VES(N()), Vuint(N()), Vlong(N()), Mk.V2(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn106")] public static extern R1 d106(ushort a0, F1 a1, D2 a2);
[DllImport("libunm.so", EntryPoint = "fn106", SetLastError = true)] public static extern R1 e106(ushort a0, F1 a1, D2 a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs106")] public static extern R1 s106(ushort a0, F1 a1, D2 a2);
static readonly delegate* unmanaged[Cdecl]<ushort, F1, D2, R1> q106 = (delegate* unmanaged[Cdecl]<ushort, F1, D2, R1>)NativeLibrary.GetExport(X.Lib, "fn106");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T106(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d106(Vushort(N()), Mk.F1(N()), Mk.D2(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q106(Vushort(N()), Mk.F1(N()), Mk.D2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.w106(Vushort(N()), Mk.F1(N()), Mk.D2(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.w106(Vushort(N()), Mk.F1(N()), Mk.D2(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  { var x = W.p106(Vushort(N()), Mk.F1(N()), Mk.D2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li106(Vushort(N()), Mk.F1(N()), Mk.D2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s106(Vushort(N()), Mk.F1(N()), Mk.D2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e106(Vushort(N()), Mk.F1(N()), Mk.D2(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn107")] public static extern M3 d107(uint a0);
[DllImport("libunm.so", EntryPoint = "fn107", SetLastError = true)] public static extern M3 e107(uint a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs107")] public static extern M3 s107(uint a0);
static readonly delegate* unmanaged[Cdecl]<uint, M3> q107 = (delegate* unmanaged[Cdecl]<uint, M3>)NativeLibrary.GetExport(X.Lib, "fn107");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T107(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d107(Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q107(Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w107(Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p107(Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li107(Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s107(Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length);
  { var x = e107(Vuint(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn108")] public static extern R6 d108(int* a0);
[DllImport("libunm.so", EntryPoint = "fn108", SetLastError = true)] public static extern R6 e108(int* a0);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs108")] public static extern R6 s108(int* a0);
static readonly delegate* unmanaged[Cdecl, SuppressGCTransition]<int*, R6> q108 = (delegate* unmanaged[Cdecl, SuppressGCTransition]<int*, R6>)NativeLibrary.GetExport(X.Lib, "fs108");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T108(ulong h, int i) { { var x = d108(Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o1 = new int[3]; for (int k = 0; k < 3; k++) { var x = q108(Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o1).Length);
  { var x = W.w108(Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p108(Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li108(Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s108(Vintp(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e108(Vintp(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn109")] public static extern R3 d109(byte a0, double a1, long a2, int* a3, ES a4, M2 a5);
[DllImport("libunm.so", EntryPoint = "fn109", SetLastError = true)] public static extern R3 e109(byte a0, double a1, long a2, int* a3, ES a4, M2 a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs109")] public static extern R3 s109(byte a0, double a1, long a2, int* a3, ES a4, M2 a5);
static readonly delegate* unmanaged[SuppressGCTransition]<byte, double, long, int*, ES, M2, R3> q109 = (delegate* unmanaged[SuppressGCTransition]<byte, double, long, int*, ES, M2, R3>)NativeLibrary.GetExport(X.Lib, "fs109");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T109(ulong h, int i) { try { { var x = d109(Vbyte(N()), Vdouble(N()), Vlong(N()), Vintp(N()), VES(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = q109(Vbyte(N()), Vdouble(N()), Vlong(N()), Vintp(N()), VES(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w109(Vbyte(N()), Vdouble(N()), Vlong(N()), Vintp(N()), VES(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p109(Vbyte(N()), Vdouble(N()), Vlong(N()), Vintp(N()), VES(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li109(Vbyte(N()), Vdouble(N()), Vlong(N()), Vintp(N()), VES(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  { var x = s109(Vbyte(N()), Vdouble(N()), Vlong(N()), Vintp(N()), VES(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e109(Vbyte(N()), Vdouble(N()), Vlong(N()), Vintp(N()), VES(N()), Mk.M2(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn110")] public static extern V2 d110(long a0, float a1, byte a2, float a3, ES a4, D2 a5, R8 a6, uint a7, EI a8, ES a9, D2 a10, double a11, long a12);
[DllImport("libunm.so", EntryPoint = "fn110", SetLastError = true)] public static extern V2 e110(long a0, float a1, byte a2, float a3, ES a4, D2 a5, R8 a6, uint a7, EI a8, ES a9, D2 a10, double a11, long a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs110")] public static extern V2 s110(long a0, float a1, byte a2, float a3, ES a4, D2 a5, R8 a6, uint a7, EI a8, ES a9, D2 a10, double a11, long a12);
static readonly delegate* unmanaged<long, float, byte, float, ES, D2, R8, uint, EI, ES, D2, double, long, V2> q110 = (delegate* unmanaged<long, float, byte, float, ES, D2, R8, uint, EI, ES, D2, double, long, V2>)NativeLibrary.GetExport(X.Lib, "fn110");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T110(ulong h, int i) { { var x = d110(Vlong(N()), Vfloat(N()), Vbyte(N()), Vfloat(N()), VES(N()), Mk.D2(N()), Mk.R8(N()), Vuint(N()), VEI(N()), VES(N()), Mk.D2(N()), Vdouble(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q110(Vlong(N()), Vfloat(N()), Vbyte(N()), Vfloat(N()), VES(N()), Mk.D2(N()), Mk.R8(N()), Vuint(N()), VEI(N()), VES(N()), Mk.D2(N()), Vdouble(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w110(Vlong(N()), Vfloat(N()), Vbyte(N()), Vfloat(N()), VES(N()), Mk.D2(N()), Mk.R8(N()), Vuint(N()), VEI(N()), VES(N()), Mk.D2(N()), Vdouble(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o3 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.p110(Vlong(N()), Vfloat(N()), Vbyte(N()), Vfloat(N()), VES(N()), Mk.D2(N()), Mk.R8(N()), Vuint(N()), VEI(N()), VES(N()), Mk.D2(N()), Vdouble(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o3).Length);
  try { { var x = W.li110(Vlong(N()), Vfloat(N()), Vbyte(N()), Vfloat(N()), VES(N()), Mk.D2(N()), Mk.R8(N()), Vuint(N()), VEI(N()), VES(N()), Mk.D2(N()), Vdouble(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = s110(Vlong(N()), Vfloat(N()), Vbyte(N()), Vfloat(N()), VES(N()), Mk.D2(N()), Mk.R8(N()), Vuint(N()), VEI(N()), VES(N()), Mk.D2(N()), Vdouble(N()), Vlong(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e110(Vlong(N()), Vfloat(N()), Vbyte(N()), Vfloat(N()), VES(N()), Mk.D2(N()), Mk.R8(N()), Vuint(N()), VEI(N()), VES(N()), Mk.D2(N()), Vdouble(N()), Vlong(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn111")] public static extern double d111(R0 a0, double a1, double a2, R2 a3, nint a4, N1 a5);
[DllImport("libunm.so", EntryPoint = "fn111", SetLastError = true)] public static extern double e111(R0 a0, double a1, double a2, R2 a3, nint a4, N1 a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs111")] public static extern double s111(R0 a0, double a1, double a2, R2 a3, nint a4, N1 a5);
static readonly delegate* unmanaged<R0, double, double, R2, nint, N1, double> q111 = (delegate* unmanaged<R0, double, double, R2, nint, N1, double>)NativeLibrary.GetExport(X.Lib, "fn111");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T111(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d111(Mk.R0(N()), Vdouble(N()), Vdouble(N()), Mk.R2(N()), Vnint(N()), Mk.N1(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q111(Mk.R0(N()), Vdouble(N()), Vdouble(N()), Mk.R2(N()), Vnint(N()), Mk.N1(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  try { { var x = W.w111(Mk.R0(N()), Vdouble(N()), Vdouble(N()), Mk.R2(N()), Vnint(N()), Mk.N1(N())); h = X.H(h, x); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.p111(Mk.R0(N()), Vdouble(N()), Vdouble(N()), Mk.R2(N()), Vnint(N()), Mk.N1(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li111(Mk.R0(N()), Vdouble(N()), Vdouble(N()), Mk.R2(N()), Vnint(N()), Mk.N1(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = s111(Mk.R0(N()), Vdouble(N()), Vdouble(N()), Mk.R2(N()), Vnint(N()), Mk.N1(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = e111(Mk.R0(N()), Vdouble(N()), Vdouble(N()), Mk.R2(N()), Vnint(N()), Mk.N1(N())); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn112")] public static extern R2 d112(float a0, uint a1);
[DllImport("libunm.so", EntryPoint = "fn112", SetLastError = true)] public static extern R2 e112(float a0, uint a1);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs112")] public static extern R2 s112(float a0, uint a1);
static readonly delegate* unmanaged[SuppressGCTransition]<float, uint, R2> q112 = (delegate* unmanaged[SuppressGCTransition]<float, uint, R2>)NativeLibrary.GetExport(X.Lib, "fs112");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T112(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d112(Vfloat(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q112(Vfloat(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w112(Vfloat(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p112(Vfloat(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li112(Vfloat(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s112(Vfloat(N()), Vuint(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length);
  object o6 = new int[3]; for (int k = 0; k < 3; k++) { var x = e112(Vfloat(N()), Vuint(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o6).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn113")] public static extern B3 d113(double a0, double a1, R7 a2, R5 a3, float a4, short a5, V4 a6, double a7, uint a8, R8 a9, EB a10, R3 a11, R2 a12);
[DllImport("libunm.so", EntryPoint = "fn113", SetLastError = true)] public static extern B3 e113(double a0, double a1, R7 a2, R5 a3, float a4, short a5, V4 a6, double a7, uint a8, R8 a9, EB a10, R3 a11, R2 a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs113")] public static extern B3 s113(double a0, double a1, R7 a2, R5 a3, float a4, short a5, V4 a6, double a7, uint a8, R8 a9, EB a10, R3 a11, R2 a12);
static readonly delegate* unmanaged[SuppressGCTransition]<double, double, R7, R5, float, short, V4, double, uint, R8, EB, R3, R2, B3> q113 = (delegate* unmanaged[SuppressGCTransition]<double, double, R7, R5, float, short, V4, double, uint, R8, EB, R3, R2, B3>)NativeLibrary.GetExport(X.Lib, "fs113");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T113(ulong h, int i) { { var x = d113(Vdouble(N()), Vdouble(N()), Mk.R7(N()), Mk.R5(N()), Vfloat(N()), Vshort(N()), Mk.V4(N()), Vdouble(N()), Vuint(N()), Mk.R8(N()), VEB(N()), Mk.R3(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q113(Vdouble(N()), Vdouble(N()), Mk.R7(N()), Mk.R5(N()), Vfloat(N()), Vshort(N()), Mk.V4(N()), Vdouble(N()), Vuint(N()), Mk.R8(N()), VEB(N()), Mk.R3(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w113(Vdouble(N()), Vdouble(N()), Mk.R7(N()), Mk.R5(N()), Vfloat(N()), Vshort(N()), Mk.V4(N()), Vdouble(N()), Vuint(N()), Mk.R8(N()), VEB(N()), Mk.R3(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p113(Vdouble(N()), Vdouble(N()), Mk.R7(N()), Mk.R5(N()), Vfloat(N()), Vshort(N()), Mk.V4(N()), Vdouble(N()), Vuint(N()), Mk.R8(N()), VEB(N()), Mk.R3(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li113(Vdouble(N()), Vdouble(N()), Mk.R7(N()), Mk.R5(N()), Vfloat(N()), Vshort(N()), Mk.V4(N()), Vdouble(N()), Vuint(N()), Mk.R8(N()), VEB(N()), Mk.R3(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s113(Vdouble(N()), Vdouble(N()), Mk.R7(N()), Mk.R5(N()), Vfloat(N()), Vshort(N()), Mk.V4(N()), Vdouble(N()), Vuint(N()), Mk.R8(N()), VEB(N()), Mk.R3(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e113(Vdouble(N()), Vdouble(N()), Mk.R7(N()), Mk.R5(N()), Vfloat(N()), Vshort(N()), Mk.V4(N()), Vdouble(N()), Vuint(N()), Mk.R8(N()), VEB(N()), Mk.R3(N()), Mk.R2(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn114")] public static extern N1 d114(M2 a0, EB a1, M2 a2, R0 a3, R6 a4, EB a5, N1 a6, byte a7, float a8, double a9, float a10, float a11, EB a12);
[DllImport("libunm.so", EntryPoint = "fn114", SetLastError = true)] public static extern N1 e114(M2 a0, EB a1, M2 a2, R0 a3, R6 a4, EB a5, N1 a6, byte a7, float a8, double a9, float a10, float a11, EB a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs114")] public static extern N1 s114(M2 a0, EB a1, M2 a2, R0 a3, R6 a4, EB a5, N1 a6, byte a7, float a8, double a9, float a10, float a11, EB a12);
static readonly delegate* unmanaged[Stdcall]<M2, EB, M2, R0, R6, EB, N1, byte, float, double, float, float, EB, N1> q114 = (delegate* unmanaged[Stdcall]<M2, EB, M2, R0, R6, EB, N1, byte, float, double, float, float, EB, N1>)NativeLibrary.GetExport(X.Lib, "fn114");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T114(ulong h, int i) { try { { var x = d114(Mk.M2(N()), VEB(N()), Mk.M2(N()), Mk.R0(N()), Mk.R6(N()), VEB(N()), Mk.N1(N()), Vbyte(N()), Vfloat(N()), Vdouble(N()), Vfloat(N()), Vfloat(N()), VEB(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = d114(Mk.M2(N()), VEB(N()), Mk.M2(N()), Mk.R0(N()), Mk.R6(N()), VEB(N()), Mk.N1(N()), Vbyte(N()), Vfloat(N()), Vdouble(N()), Vfloat(N()), Vfloat(N()), VEB(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  { var x = q114(Mk.M2(N()), VEB(N()), Mk.M2(N()), Mk.R0(N()), Mk.R6(N()), VEB(N()), Mk.N1(N()), Vbyte(N()), Vfloat(N()), Vdouble(N()), Vfloat(N()), Vfloat(N()), VEB(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w114(Mk.M2(N()), VEB(N()), Mk.M2(N()), Mk.R0(N()), Mk.R6(N()), VEB(N()), Mk.N1(N()), Vbyte(N()), Vfloat(N()), Vdouble(N()), Vfloat(N()), Vfloat(N()), VEB(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.p114(Mk.M2(N()), VEB(N()), Mk.M2(N()), Mk.R0(N()), Mk.R6(N()), VEB(N()), Mk.N1(N()), Vbyte(N()), Vfloat(N()), Vdouble(N()), Vfloat(N()), Vfloat(N()), VEB(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li114(Mk.M2(N()), VEB(N()), Mk.M2(N()), Mk.R0(N()), Mk.R6(N()), VEB(N()), Mk.N1(N()), Vbyte(N()), Vfloat(N()), Vdouble(N()), Vfloat(N()), Vfloat(N()), VEB(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s114(Mk.M2(N()), VEB(N()), Mk.M2(N()), Mk.R0(N()), Mk.R6(N()), VEB(N()), Mk.N1(N()), Vbyte(N()), Vfloat(N()), Vdouble(N()), Vfloat(N()), Vfloat(N()), VEB(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = e114(Mk.M2(N()), VEB(N()), Mk.M2(N()), Mk.R0(N()), Mk.R6(N()), VEB(N()), Mk.N1(N()), Vbyte(N()), Vfloat(N()), Vdouble(N()), Vfloat(N()), Vfloat(N()), VEB(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = e114(Mk.M2(N()), VEB(N()), Mk.M2(N()), Mk.R0(N()), Mk.R6(N()), VEB(N()), Mk.N1(N()), Vbyte(N()), Vfloat(N()), Vdouble(N()), Vfloat(N()), Vfloat(N()), VEB(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn115")] public static extern I1 d115(ES a0, D2 a1, I1 a2);
[DllImport("libunm.so", EntryPoint = "fn115", SetLastError = true)] public static extern I1 e115(ES a0, D2 a1, I1 a2);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs115")] public static extern I1 s115(ES a0, D2 a1, I1 a2);
static readonly delegate* unmanaged<ES, D2, I1, I1> q115 = (delegate* unmanaged<ES, D2, I1, I1>)NativeLibrary.GetExport(X.Lib, "fn115");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T115(ulong h, int i) { { var x = d115(VES(N()), Mk.D2(N()), Mk.I1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q115(VES(N()), Mk.D2(N()), Mk.I1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.w115(VES(N()), Mk.D2(N()), Mk.I1(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.p115(VES(N()), Mk.D2(N()), Mk.I1(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally { { var x = W.p115(VES(N()), Mk.D2(N()), Mk.I1(N())); h = x.H(h); h = X.H(h, X.Last()); } }
  object o4 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.li115(VES(N()), Mk.D2(N()), Mk.I1(N())); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o4).Length);
  try { { var x = s115(VES(N()), Mk.D2(N()), Mk.I1(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  object o6 = new int[3]; for (int k = 0; k < 3; k++) { var x = e115(VES(N()), Mk.D2(N()), Mk.I1(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o6).Length); return h; }
[DllImport("libunm.so", EntryPoint = "fn116")] public static extern I1 d116(float a0, float a1, L2 a2, sbyte a3, ES a4, N1 a5, float a6, ushort a7);
[DllImport("libunm.so", EntryPoint = "fn116", SetLastError = true)] public static extern I1 e116(float a0, float a1, L2 a2, sbyte a3, ES a4, N1 a5, float a6, ushort a7);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs116")] public static extern I1 s116(float a0, float a1, L2 a2, sbyte a3, ES a4, N1 a5, float a6, ushort a7);
static readonly delegate* unmanaged[SuppressGCTransition]<float, float, L2, sbyte, ES, N1, float, ushort, I1> q116 = (delegate* unmanaged[SuppressGCTransition]<float, float, L2, sbyte, ES, N1, float, ushort, I1>)NativeLibrary.GetExport(X.Lib, "fs116");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T116(ulong h, int i) { { var x = d116(Vfloat(N()), Vfloat(N()), Mk.L2(N()), Vsbyte(N()), VES(N()), Mk.N1(N()), Vfloat(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q116(Vfloat(N()), Vfloat(N()), Mk.L2(N()), Vsbyte(N()), VES(N()), Mk.N1(N()), Vfloat(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  try { { var x = W.w116(Vfloat(N()), Vfloat(N()), Mk.L2(N()), Vsbyte(N()), VES(N()), Mk.N1(N()), Vfloat(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++; { var x = W.w116(Vfloat(N()), Vfloat(N()), Mk.L2(N()), Vsbyte(N()), VES(N()), Mk.N1(N()), Vfloat(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); } } finally {  }
  try { { var x = W.p116(Vfloat(N()), Vfloat(N()), Mk.L2(N()), Vsbyte(N()), VES(N()), Mk.N1(N()), Vfloat(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { var x = W.li116(Vfloat(N()), Vfloat(N()), Mk.L2(N()), Vsbyte(N()), VES(N()), Mk.N1(N()), Vfloat(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s116(Vfloat(N()), Vfloat(N()), Mk.L2(N()), Vsbyte(N()), VES(N()), Mk.N1(N()), Vfloat(N()), Vushort(N())); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e116(Vfloat(N()), Vfloat(N()), Mk.L2(N()), Vsbyte(N()), VES(N()), Mk.N1(N()), Vfloat(N()), Vushort(N())); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn117")] public static extern sbyte d117(nint a0, ulong a1, V4 a2, byte a3, B3 a4, EB a5);
[DllImport("libunm.so", EntryPoint = "fn117", SetLastError = true)] public static extern sbyte e117(nint a0, ulong a1, V4 a2, byte a3, B3 a4, EB a5);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs117")] public static extern sbyte s117(nint a0, ulong a1, V4 a2, byte a3, B3 a4, EB a5);
static readonly delegate* unmanaged[MemberFunction]<nint, ulong, V4, byte, B3, EB, sbyte> q117 = (delegate* unmanaged[MemberFunction]<nint, ulong, V4, byte, B3, EB, sbyte>)NativeLibrary.GetExport(X.Lib, "fn117");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T117(ulong h, int i) { object o0 = new int[3]; for (int k = 0; k < 3; k++) { var x = d117(Vnint(N()), Vulong(N()), Mk.V4(N()), Vbyte(N()), Mk.B3(N()), VEB(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o0).Length);
  { var x = q117(Vnint(N()), Vulong(N()), Mk.V4(N()), Vbyte(N()), Mk.B3(N()), VEB(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.w117(Vnint(N()), Vulong(N()), Mk.V4(N()), Vbyte(N()), Mk.B3(N()), VEB(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.p117(Vnint(N()), Vulong(N()), Mk.V4(N()), Vbyte(N()), Mk.B3(N()), VEB(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  { var x = W.li117(Vnint(N()), Vulong(N()), Mk.V4(N()), Vbyte(N()), Mk.B3(N()), VEB(N())); h = X.H(h, x); h = X.H(h, X.Last()); }
  object o5 = new int[3]; for (int k = 0; k < 3; k++) { var x = s117(Vnint(N()), Vulong(N()), Mk.V4(N()), Vbyte(N()), Mk.B3(N()), VEB(N())); h = X.H(h, x); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o5).Length);
  try { { var x = e117(Vnint(N()), Vulong(N()), Mk.V4(N()), Vbyte(N()), Mk.B3(N()), VEB(N())); h = X.H(h, x); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  } return h; }
[DllImport("libunm.so", EntryPoint = "fn118")] public static extern F1 d118();
[DllImport("libunm.so", EntryPoint = "fn118", SetLastError = true)] public static extern F1 e118();
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs118")] public static extern F1 s118();
static readonly delegate* unmanaged[Stdcall]<F1> q118 = (delegate* unmanaged[Stdcall]<F1>)NativeLibrary.GetExport(X.Lib, "fn118");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T118(ulong h, int i) { { var x = d118(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = q118(); h = x.H(h); h = X.H(h, X.Last()); }
  object o2 = new int[3]; for (int k = 0; k < 3; k++) { var x = W.w118(); h = x.H(h); h = X.H(h, X.Last()); } h = X.H(h, ((int[])o2).Length);
  { var x = W.p118(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = W.li118(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = s118(); h = x.H(h); h = X.H(h, X.Last()); }
  { var x = e118(); h = x.H(h); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[DllImport("libunm.so", EntryPoint = "fn119")] public static extern void d119(nint a0, ulong a1, nint a2, uint a3, int* a4, R3 a5, R1 a6, ulong a7, double a8, ushort a9, nint a10, R3 a11, D4 a12);
[DllImport("libunm.so", EntryPoint = "fn119", SetLastError = true)] public static extern void e119(nint a0, ulong a1, nint a2, uint a3, int* a4, R3 a5, R1 a6, ulong a7, double a8, ushort a9, nint a10, R3 a11, D4 a12);
[SuppressGCTransition] [DllImport("libunm.so", EntryPoint = "fs119")] public static extern void s119(nint a0, ulong a1, nint a2, uint a3, int* a4, R3 a5, R1 a6, ulong a7, double a8, ushort a9, nint a10, R3 a11, D4 a12);
static readonly delegate* unmanaged[MemberFunction]<nint, ulong, nint, uint, int*, R3, R1, ulong, double, ushort, nint, R3, D4, void> q119 = (delegate* unmanaged[MemberFunction]<nint, ulong, nint, uint, int*, R3, R1, ulong, double, ushort, nint, R3, D4, void>)NativeLibrary.GetExport(X.Lib, "fn119");
[MethodImpl(MethodImplOptions.NoInlining)] static ulong T119(ulong h, int i) { { d119(Vnint(N()), Vulong(N()), Vnint(N()), Vuint(N()), Vintp(N()), Mk.R3(N()), Mk.R1(N()), Vulong(N()), Vdouble(N()), Vushort(N()), Vnint(N()), Mk.R3(N()), Mk.D4(N())); h = X.H(h, X.Last()); }
  try { { q119(Vnint(N()), Vulong(N()), Vnint(N()), Vuint(N()), Vintp(N()), Mk.R3(N()), Mk.R1(N()), Vulong(N()), Vdouble(N()), Vushort(N()), Vnint(N()), Mk.R3(N()), Mk.D4(N())); h = X.H(h, X.Last()); } Throw(i); } catch (InvalidOperationException) { h++;  } finally {  }
  { W.w119(Vnint(N()), Vulong(N()), Vnint(N()), Vuint(N()), Vintp(N()), Mk.R3(N()), Mk.R1(N()), Vulong(N()), Vdouble(N()), Vushort(N()), Vnint(N()), Mk.R3(N()), Mk.D4(N())); h = X.H(h, X.Last()); }
  { W.p119(Vnint(N()), Vulong(N()), Vnint(N()), Vuint(N()), Vintp(N()), Mk.R3(N()), Mk.R1(N()), Vulong(N()), Vdouble(N()), Vushort(N()), Vnint(N()), Mk.R3(N()), Mk.D4(N())); h = X.H(h, X.Last()); }
  { W.li119(Vnint(N()), Vulong(N()), Vnint(N()), Vuint(N()), Vintp(N()), Mk.R3(N()), Mk.R1(N()), Vulong(N()), Vdouble(N()), Vushort(N()), Vnint(N()), Mk.R3(N()), Mk.D4(N())); h = X.H(h, X.Last()); }
  { s119(Vnint(N()), Vulong(N()), Vnint(N()), Vuint(N()), Vintp(N()), Mk.R3(N()), Mk.R1(N()), Vulong(N()), Vdouble(N()), Vushort(N()), Vnint(N()), Mk.R3(N()), Mk.D4(N())); h = X.H(h, X.Last()); }
  { e119(Vnint(N()), Vulong(N()), Vnint(N()), Vuint(N()), Vintp(N()), Mk.R3(N()), Mk.R1(N()), Vulong(N()), Vdouble(N()), Vushort(N()), Vnint(N()), Mk.R3(N()), Mk.D4(N())); h = X.H(h, Marshal.GetLastPInvokeError()); h = X.H(h, X.Last()); } return h; }
[MethodImpl(MethodImplOptions.NoInlining)] static sbyte Vsbyte(int r) => (sbyte)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static byte Vbyte(int r) => (byte)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static short Vshort(int r) => (short)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static ushort Vushort(int r) => (ushort)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static int Vint(int r) => (int)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static uint Vuint(int r) => (uint)(r * 1);
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long Vlong(int r) => (long)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static ulong Vulong(int r) => (ulong)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static float Vfloat(int r) => (float)(short)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static double Vdouble(int r) => (double)(short)(r * 1);
[MethodImpl(MethodImplOptions.AggressiveInlining)] static nint Vnint(int r) => (nint)(r * 1);
[MethodImpl(MethodImplOptions.AggressiveInlining)] static EB VEB(int r) => (EB)(r * 1);
[MethodImpl(MethodImplOptions.AggressiveInlining)] static ES VES(int r) => (ES)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static EI VEI(int r) => (EI)(r * 1);
[MethodImpl(MethodImplOptions.NoInlining)] static EL VEL(int r) => (EL)(r * 1);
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