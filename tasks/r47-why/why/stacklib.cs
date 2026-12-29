using System; using System.Runtime.CompilerServices;
public struct Big { public long A, B, C; }
public static class SLib
{
    const MethodImplOptions No = MethodImplOptions.NoInlining;
    public static bool On; public static Action Hook;
    [MethodImpl(No)] public static int Int2(int a, int b) { if (On) Hook(); return a + b; }
    [MethodImpl(No)] public static double Double2(double a, double b) { if (On) Hook(); return a + b; }
    [MethodImpl(No)] public static int Large(Big b) { if (On) Hook(); return (int)(b.A + b.C); }
    [MethodImpl(No)] public static Big Make(int i) { if (On) Hook(); return new Big { A = i, B = 1, C = 2 }; }
    [MethodImpl(No)] public static double Doubles9(double a, double b, double c, double d, double e, double f, double g, double h, double i) { if (On) Hook(); return a + b + c + d + e + f + g + h + i; }
    [MethodImpl(No)] public static double Get(double a) { if (On) Hook(); return a + 1; }
    public abstract class Base { public abstract double Get(double a); }
    class Derived : Base { [MethodImpl(No)] public override double Get(double a) { if (On) Hook(); return a + 1; } }
    [MethodImpl(No)] public static Base Create() => new Derived();
}
