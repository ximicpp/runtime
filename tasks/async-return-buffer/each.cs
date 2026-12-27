// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;


// A compiled method awaits an interpreted one that suspends and then throws. The result variable has to keep its old value.
// The interpreter cleared the return buffer when it suspended.
public class ThrowAfterSuspend
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static async Task<Large> KeepLarge()
    {
        Large x = new Large { A = 1, B = 2, C = 3, D = 4 };
        try
        {
            x = await SuspendAndThrow.GetLarge();
        }
        catch (InvalidOperationException)
        {
        }

        return x;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static async Task<LargeWithReferences> KeepLargeWithReferences()
    {
        LargeWithReferences x = new LargeWithReferences { A = "a", B = "b", C = "c" };
        try
        {
            x = await SuspendAndThrow.GetLargeWithReferences();
        }
        catch (InvalidOperationException)
        {
        }

        return x;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static async Task<ThreeBytes> KeepThreeBytes()
    {
        ThreeBytes x = new ThreeBytes { A = 5, B = 6, C = 7 };
        try
        {
            x = await SuspendAndThrow.GetThreeBytes();
        }
        catch (InvalidOperationException)
        {
        }

        return x;
    }

    
    public static async Task<int> TestEntryPoint()
    {
        Large l = await KeepLarge(); LargeWithReferences r = await KeepLargeWithReferences(); ThreeBytes t = await KeepThreeBytes();
        Console.WriteLine($"Large {l.A} {l.B} {l.C} {l.D} | refs {r.A} {r.B} {r.C} | three {t.A} {t.B} {t.C}");
        return l.A == 1 && l.D == 4 && r.A == "a" && r.C == "c" && t.A == 5 && t.C == 7 ? 100 : 101;
    }
    static int Main() => TestEntryPoint().GetAwaiter().GetResult();
}
