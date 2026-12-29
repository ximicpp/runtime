// Problem 3: the same property has to have the same value in every method of a process.
using System; using System.Reflection; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Runtime.Intrinsics.Arm; using System.Runtime.Intrinsics.X86;
static class Hardware {
    [MethodImpl(MethodImplOptions.NoInlining)] static bool ArmSimple() => AdvSimd.IsSupported;
    [MethodImpl(MethodImplOptions.NoInlining)] static bool X64Simple() => Sse2.IsSupported;
    // The backend skips methods with an object reference in a local, so these two go to the JIT.
    [MethodImpl(MethodImplOptions.NoInlining)] static bool ArmWithObject(object o) => o.GetType() == typeof(string) && AdvSimd.IsSupported;
    [MethodImpl(MethodImplOptions.NoInlining)] static bool X64WithObject(object o) => o.GetType() == typeof(string) && Sse2.IsSupported;
    static int Main() {
        bool arm = RuntimeInformation.ProcessArchitecture == Architecture.Arm64, a = arm ? ArmSimple() : X64Simple(), b = arm ? ArmWithObject("x") : X64WithObject("x");
        bool c = (bool)(arm ? typeof(AdvSimd) : typeof(Sse2)).GetProperty("IsSupported").GetValue(null);
        Console.WriteLine($"{(arm ? "AdvSimd" : "Sse2")}.IsSupported: simple method {a}, method with an object {b}, by reflection {c}"); return a == b && b == c ? 100 : 1;
    }
}
