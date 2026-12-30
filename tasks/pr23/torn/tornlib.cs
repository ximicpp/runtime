using System; using System.Runtime.CompilerServices; using System.Runtime.Intrinsics;
public struct S2 { public long a, b; public S2(long x, long y) { a = x; b = y; } } public struct S3 { public long a, b, c; public S3(long x, long y, long z) { a = x; b = y; c = z; } } public struct SD { public double a, b; public SD(double x, double y) { a = x; b = y; } }
public static class Lib {
[MethodImpl(MethodImplOptions.NoInlining)] public static long I1(long a) => a + 1;
[MethodImpl(MethodImplOptions.NoInlining)] public static long K2(long a, int b) => a * 3 + b;
[MethodImpl(MethodImplOptions.NoInlining)] public static long K2b(int b, long a) => a * 3 + b;
[MethodImpl(MethodImplOptions.NoInlining)] public static long K3(int a, long b, int c) => a + b + c;
[MethodImpl(MethodImplOptions.NoInlining)] public static long K4(long a, int b, int c, long d) => a + b + c + d;
[MethodImpl(MethodImplOptions.NoInlining)] public static long K5(int a, long b, long c, int d, long e) => a + b * 3 + c + d + e;
[MethodImpl(MethodImplOptions.NoInlining)] public static long KF(long a, int b, double c) => a + b + (long)c;
[MethodImpl(MethodImplOptions.NoInlining)] public static long KS(long a, short b, byte c) => a + b + c;
[MethodImpl(MethodImplOptions.NoInlining)] public static double KD(int a, double b) => a + b;
[MethodImpl(MethodImplOptions.NoInlining)] public static double KD2(double b, int a, float c) => a + b + c;
[MethodImpl(MethodImplOptions.NoInlining)] public static long I2(long a, long b) => a * 3 + b;
[MethodImpl(MethodImplOptions.NoInlining)] public static long I5(long a, long b, long c, long d, long e) => a + b * 2 + c + d + e * 3;
[MethodImpl(MethodImplOptions.NoInlining)] public static long I8(long a, long b, long c, long d, long e, long f, long g, long h) => a + b + c + d + e + f + g * 3 + h * 2;
[MethodImpl(MethodImplOptions.NoInlining)] public static long M(double a, long b, int c) => b + (long)a + c;
[MethodImpl(MethodImplOptions.NoInlining)] public static long M2(int a, float b, long c) => c + (long)b + a;
[MethodImpl(MethodImplOptions.NoInlining)] public static long S(S2 s) => s.a * 3 + s.b;
[MethodImpl(MethodImplOptions.NoInlining)] public static long S3(S3 s) => s.a + s.b * 5 + s.c;
[MethodImpl(MethodImplOptions.NoInlining)] public static long V(Vector128<long> v) => v.GetElement(0) == v.GetElement(1) ? v.GetElement(1) : 0x0123;
[MethodImpl(MethodImplOptions.NoInlining)] public static S2 Ret(long x) => new S2(1, x);
[MethodImpl(MethodImplOptions.NoInlining)] public static long C(long a, int b, float c, int d) => a + b + (long)c + d;
[MethodImpl(MethodImplOptions.NoInlining)] public static long C2(double a, long b, int c, float d, int e) => b + (long)a + c + (long)d + e;
[MethodImpl(MethodImplOptions.NoInlining)] public static double D1(double a) => a + 1;
[MethodImpl(MethodImplOptions.NoInlining)] public static double D2(double a, double b) => a * 3 + b;
[MethodImpl(MethodImplOptions.NoInlining)] public static double D8(double a, double b, double c, double d, double e, double f, double g, double h) => a + b + c + d + e + f + g + h * 2;
[MethodImpl(MethodImplOptions.NoInlining)] public static double DM(int a, double b, long c) => a + b + c;
[MethodImpl(MethodImplOptions.NoInlining)] public static double SDs(SD s) => s.a * 3 + s.b;
[MethodImpl(MethodImplOptions.NoInlining)] public static double VD(Vector128<double> v) => v.GetElement(0) == v.GetElement(1) ? v.GetElement(1) : 0.123;
[MethodImpl(MethodImplOptions.NoInlining)] public static double C3(double a, int b, double c, float d) => a + b + c + d;
}
