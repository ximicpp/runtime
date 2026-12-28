using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.X86;
public static class Lib
{
    [MethodImpl(MethodImplOptions.NoInlining)] public static bool A() => Avx2.IsSupported || Dp.IsSupported;
    [MethodImpl(MethodImplOptions.NoInlining)] public static bool B() => Avx2.IsSupported || Dp.IsSupported;
    [MethodImpl(MethodImplOptions.NoInlining)] public static bool C() => Avx2.IsSupported || Dp.IsSupported;
    [MethodImpl(MethodImplOptions.NoInlining)] public static bool D() => Avx2.IsSupported || Dp.IsSupported;
}
