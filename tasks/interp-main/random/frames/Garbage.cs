// Results and arguments of native calls with garbage in the bits that the ABI leaves undefined. No native library: the
// function pointers of UnmanagedCallersOnly methods with 64-bit types are called with smaller types. Exit code 100 = passed.
using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
unsafe static class Garbage
{
    static int bad; static long s_value;
    static void Check(string what, long actual, long expected) { if (actual != expected) { bad++; Console.WriteLine($"FAIL {what}: {actual:x} instead of {expected:x}"); } }
    [UnmanagedCallersOnly] static long Return() => s_value;
    [UnmanagedCallersOnly] static long ReturnSum(long a, long b) => s_value + ((a ^ b) & 0);
    [UnmanagedCallersOnly] static long TakeInt(int a, uint b, int c, int d, int e, int f, int g, int h, long guard) => (long)a * 3 + b + c + d + e + f + g + h + guard;
    [UnmanagedCallersOnly] static long TakeSmall(short a, byte b, sbyte c, ushort d) => (long)a * 1000000 + b * 1000 + c * 10 + d;
    delegate long DInt(int a, uint b, long guard); static long FromNative(int a, uint b, long guard) => (long)a * 5 + b + guard;
    delegate int DRet(long x); static int RetInt(long x) => (int)x;

    [MethodImpl(MethodImplOptions.NoInlining)] static void Results(long v)
    {
        s_value = v; void* p = (delegate* unmanaged<long>)&Return; void* q = (delegate* unmanaged<long, long, long>)&ReturnSum;
        for (int i = 0; i < 3; i++)
        {
            long before = 0x1111111111111111, after = 0x2222222222222222;
            sbyte i1 = ((delegate* unmanaged<sbyte>)p)(); byte u1 = ((delegate* unmanaged<byte>)p)(); short i2 = ((delegate* unmanaged<short>)p)(); ushort u2 = ((delegate* unmanaged<ushort>)p)();
            int i4 = ((delegate* unmanaged<int>)p)(); uint u4 = ((delegate* unmanaged<uint>)p)(); long i8 = ((delegate* unmanaged<long>)p)();
            Check("sbyte", i1, (sbyte)v); Check("byte", u1, (byte)v); Check("short", i2, (short)v); Check("ushort", u2, (ushort)v); Check("int", i4, (int)v); Check("uint", u4, (uint)v); Check("long", i8, v);
            // The result is used at once, without a local of its own type
            Check("sbyte to long", (long)((delegate* unmanaged<long, long, sbyte>)q)(i, v), (sbyte)v); Check("ushort to long", (long)((delegate* unmanaged<long, long, ushort>)q)(i, v), (ushort)v);
            Check("int to long", (long)((delegate* unmanaged<long, long, int>)q)(i, v), (int)v); Check("uint to ulong", (long)(ulong)((delegate* unmanaged<long, long, uint>)q)(i, v), (uint)v);
            Check("int + long", ((delegate* unmanaged<int>)p)() + v, (int)v + v); Check("byte compare", ((delegate* unmanaged<byte>)p)() == (byte)v ? 1 : 0, 1); Check("short / 7", ((delegate* unmanaged<short>)p)() / 7, (short)v / 7);
            Check("neighbors", before + after, 0x3333333333333333);
        }
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static void Arguments(long hi)
    {
        long g = 0x0123456789ABCDEF; long A(int x) => hi << 32 | (uint)x;
        var f = (delegate* unmanaged<long, long, long, long, long, long, long, long, long, long>)(void*)(delegate* unmanaged<int, uint, int, int, int, int, int, int, long, long>)&TakeInt;
        // The first eight arguments are in registers on Arm64, four to six on x64. Stack slots of an int have eight bytes there, but not on Apple Arm64 (not used here: the ninth argument is a long).
        Check("int arguments", f(A(-7), A(-8), A(3), A(-4), A(5), A(-6), A(7), A(-8), g), -7L * 3 + unchecked((uint)-8) + 3 - 4 + 5 - 6 + 7 - 8 + g);
        DInt d = FromNative; void* p = (void*)Marshal.GetFunctionPointerForDelegate(d);
        Check("delegate", ((delegate* unmanaged<long, long, long, long>)p)(A(-9), A(-10), g), -9L * 5 + unchecked((uint)-10) + g); GC.KeepAlive(d);
        DRet r = RetInt; Check("delegate result", (long)((delegate* unmanaged<long, int>)(void*)Marshal.GetFunctionPointerForDelegate(r))(hi << 32 | 0x80000001), unchecked((int)0x80000001)); GC.KeepAlive(r);
        if (!OperatingSystem.IsMacOS()) // Apple's ABI for Arm64 lets the caller extend small arguments
        {
            var s = (delegate* unmanaged<long, long, long, long, long>)(void*)(delegate* unmanaged<short, byte, sbyte, ushort, long>)&TakeSmall;
            Check("small arguments", s(hi << 16 | 0x8001, hi << 8 | 0xFE, hi << 8 | 0x81, hi << 16 | 0xFFFE), (long)unchecked((short)0x8001) * 1000000 + 0xFE * 1000 + (sbyte)-127 * 10 + 0xFFFE);
        }
    }
    static int Main()
    {
        for (int round = 0; round < 40; round++) { foreach (long v in new[] { 0x123456789ABCDEF0L, -1L, 0x7FFFFFFF80808080L, unchecked((long)0xDEADBEEF7FFF7F7F), 0x5555555500000000L, unchecked((long)0xFFFFFFFF80000000) }) Results(v); foreach (long h in new[] { 0L, 0x7BCDEF01L, -1L, 0x80000000L }) Arguments(h); }
        Console.WriteLine(bad == 0 ? "passed" : bad + " failures"); return bad == 0 ? 100 : 1;
    }
}
