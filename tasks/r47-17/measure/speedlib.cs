using System.Runtime.CompilerServices; using System.Runtime.Intrinsics;
public struct Two { public int A, B; }
public struct Big { public long A, B, C; }
public struct Four { public float A, B, C, D; }
public struct Sixteen { public Four A, B, C, D; }
public static class Lib
{
    const MethodImplOptions No = MethodImplOptions.NoInlining;
    [MethodImpl(No)] public static int Int2(int a, int b) => a + b;
    [MethodImpl(No)] public static double Double2(double a, double b) => a + b;
    [MethodImpl(No)] public static double Mixed(int a, double b, long c, float d) => a + b + c + d;
    [MethodImpl(No)] public static int Small(Two t) => t.A + t.B;
    [MethodImpl(No)] public static int Large(Big b) => (int)(b.A + b.C);
    [MethodImpl(No)] public static Big Make(int i) => new Big { A = i, B = 1, C = 2 };
    [MethodImpl(No)] public static float Fields(Four a) => a.A + a.D;
    static Vector128<float> Load(ref Four a) => Vector128.LoadUnsafe(ref a.A);
    [MethodImpl(No)] public static float AsVector(Four a) => (Load(ref a) + Load(ref a)).ToScalar();
    [MethodImpl(No)] public static Four Negate(Four a) { Four r = default; (-Load(ref a)).StoreUnsafe(ref r.A); return r; }
    [MethodImpl(No)] public static Four MakeFour(float a) => new Four { A = a, B = a, C = a, D = a };
    [MethodImpl(No)] public static Sixteen MakeSixteen(float a) => new Sixteen { A = MakeFour(a), B = MakeFour(a), C = MakeFour(a), D = MakeFour(a) };
    [MethodImpl(No)] public static Sixteen Negate(Sixteen a) => new Sixteen { A = Negate(a.A), B = Negate(a.B), C = Negate(a.C), D = Negate(a.D) };
    [MethodImpl(No)] public static Vector128<int> Vector(Vector128<int> a, Vector128<int> b) => a + b;
    [MethodImpl(No)] public static int Ints8(int a, int b, int c, int d, int e, int f, int g, int h) => a + b + c + d + e + f + g + h;
    [MethodImpl(No)] public static double Doubles8(double a, double b, double c, double d, double e, double f, double g, double h) => a + b + c + d + e + f + g + h;
    [MethodImpl(No)] public static double Doubles9(double a, double b, double c, double d, double e, double f, double g, double h, double i) => a + b + c + d + e + f + g + h + i;
    [MethodImpl(No)] public static double Get(double a) => a + 1;
    public abstract class Base { public abstract double Get(double a); }
    class Derived : Base { [MethodImpl(No)] public override double Get(double a) => a + 1; }
    [MethodImpl(No)] public static Base Create() => new Derived();
}
