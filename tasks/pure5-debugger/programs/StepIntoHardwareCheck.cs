// The compiler can ask a property for hardware support for its value while a step into a new method is under way
using System;
using System.Runtime.Intrinsics;
static class P
{
    static int M0(int x)
    {
        int r = x;
        if (Vector128.IsHardwareAccelerated)
        {
            r += 1;
        }
        else
        {
            r -= 1;
        }
        return Vector128.IsHardwareAccelerated ? r * 2 : r * 3;
    }
    static int M1(int x)
    {
        int r = x;
        if (System.Runtime.Intrinsics.X86.Sse42.IsSupported)
        {
            r += 2;
        }
        else
        {
            r -= 2;
        }
        return System.Runtime.Intrinsics.X86.Sse42.IsSupported ? r * 2 : r * 3;
    }
    static int M2(int x)
    {
        int r = x;
        if (System.Runtime.Intrinsics.X86.Avx2.IsSupported)
        {
            r += 3;
        }
        else
        {
            r -= 3;
        }
        return System.Runtime.Intrinsics.X86.Avx2.IsSupported ? r * 2 : r * 3;
    }
    static int M3(int x)
    {
        int r = x;
        if (System.Runtime.Intrinsics.X86.Popcnt.X64.IsSupported)
        {
            r += 4;
        }
        else
        {
            r -= 4;
        }
        return System.Runtime.Intrinsics.X86.Popcnt.X64.IsSupported ? r * 2 : r * 3;
    }
    static int M4(int x)
    {
        int r = x;
        if (System.Runtime.Intrinsics.Arm.AdvSimd.IsSupported)
        {
            r += 5;
        }
        else
        {
            r -= 5;
        }
        return System.Runtime.Intrinsics.Arm.AdvSimd.IsSupported ? r * 2 : r * 3;
    }
    static int M5(int x)
    {
        int r = x;
        if (Vector256.IsHardwareAccelerated)
        {
            r += 6;
        }
        else
        {
            r -= 6;
        }
        return Vector256.IsHardwareAccelerated ? r * 2 : r * 3;
    }
    static int M6(int x)
    {
        int r = x;
        if (Vector512.IsHardwareAccelerated)
        {
            r += 7;
        }
        else
        {
            r -= 7;
        }
        return Vector512.IsHardwareAccelerated ? r * 2 : r * 3;
    }
    static int M7(int x)
    {
        int r = x;
        if (System.Runtime.Intrinsics.X86.Lzcnt.IsSupported)
        {
            r += 8;
        }
        else
        {
            r -= 8;
        }
        return System.Runtime.Intrinsics.X86.Lzcnt.IsSupported ? r * 2 : r * 3;
    }
    static int M8(int x)
    {
        int r = x;
        if (System.Runtime.Intrinsics.X86.Bmi2.IsSupported)
        {
            r += 9;
        }
        else
        {
            r -= 9;
        }
        return System.Runtime.Intrinsics.X86.Bmi2.IsSupported ? r * 2 : r * 3;
    }
    static int M9(int x)
    {
        int r = x;
        if (System.Numerics.Vector.IsHardwareAccelerated)
        {
            r += 10;
        }
        else
        {
            r -= 10;
        }
        return System.Numerics.Vector.IsHardwareAccelerated ? r * 2 : r * 3;
    }
    static int M10(int x)
    {
        int r = x;
        if (System.Runtime.Intrinsics.X86.Fma.IsSupported)
        {
            r += 11;
        }
        else
        {
            r -= 11;
        }
        return System.Runtime.Intrinsics.X86.Fma.IsSupported ? r * 2 : r * 3;
    }
    static int M11(int x)
    {
        int r = x;
        if (System.Runtime.Intrinsics.X86.Aes.IsSupported)
        {
            r += 12;
        }
        else
        {
            r -= 12;
        }
        return System.Runtime.Intrinsics.X86.Aes.IsSupported ? r * 2 : r * 3;
    }
    static int Main()
    {
        int sum = 0;
        sum += M0(sum);
        sum += M1(sum);
        sum += M2(sum);
        sum += M3(sum);
        sum += M4(sum);
        sum += M5(sum);
        sum += M6(sum);
        sum += M7(sum);
        sum += M8(sum);
        sum += M9(sum);
        sum += M10(sum);
        sum += M11(sum);
        Console.WriteLine(sum);
        return 100;
    }
}
