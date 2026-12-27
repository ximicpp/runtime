using System.Runtime.CompilerServices;
public struct Three { public long A, B, C; }
public struct WithReference { public string S; public long A, B; }
public struct Large { public long A, B, C, D, E, F, G, H, I; }
// Compiled: only StackRef.dll is interpreted
public static class Target {
    const MethodImplOptions No = MethodImplOptions.NoInlining;
    [MethodImpl(No)] public static long Fifth(int a, int b, int c, int d, Three x) => a + b + c + d + x.A + x.B * 3 + x.C * 5;
    [MethodImpl(No)] public static long FifthAndSeventh(long a, double b, int c, int d, Three x, int e, Large y) => a + (long)b + c + d + x.A + x.B * 3 + x.C * 5 + e + y.A + y.I * 7;
    [MethodImpl(No)] public static long Reference(int a, int b, int c, int d, WithReference x, WithReference y) => a + b + c + d + x.S.Length + x.A + y.S.Length * 3 + y.B * 5;
    [MethodImpl(No)] public static Three Buffer(int a, int b, int c, Three x, Large y) => new Three { A = a + x.A, B = b + x.B, C = c + x.C + y.H };
    [MethodImpl(No)] public static long Many(int a, int b, int c, int d, Three x1, Three x2, Three x3, Large y1, Large y2) => a + b + c + d + x1.A + x2.B * 3 + x3.C * 5 + y1.D * 7 + y2.G * 11;
}
