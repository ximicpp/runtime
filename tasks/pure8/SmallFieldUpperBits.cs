using System.Runtime.CompilerServices;
using Xunit;
using System;
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// The register of a small struct field can have wrong upper bits, although the value number is right.
// So such a field can't replace a local with right upper bits, and a store that corrects them has to stay.


public class Runtime_SmallFieldUpperBits
{
    private struct Small
    {
        public short Value;
    }

    private struct Large
    {
        public Small First;
        public long A, B, C, D;
    }

    private struct Pair
    {
        public sbyte First, Second;
    }

    [Fact]
    public static void TestEntryPoint()
    {
        Small[] array = [new Small { Value = -3 }];

        Assert.Equal(9 - 3, CopyFromMemory(array[0]));
        Assert.Equal(100 - 20 - 20_000, CopyFromOtherSign(-20));
        Assert.Equal(-60 + 1_000, StoreSameValue(-20));
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int CopyFromMemory(Small s)
    {
        Large large = default;
        large.First = s;
        Use(large);
        Use(large);

        Small copy = large.First;
        return copy.Value * copy.Value + s.Value + (int)large.A;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Use(Large large)
    {
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int CopyFromOtherSign(int i)
    {
        Pair p = new Pair { First = (sbyte)i };
        Unsafe.As<sbyte, byte>(ref p.Second) = (byte)i;
        int h = p.Second < 0 ? 100 : 200;
        return h + p.First + p.Second * 1000;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int StoreSameValue(int i)
    {
        Pair p = default;
        Unsafe.As<sbyte, byte>(ref p.First) = (byte)i;
        Pair copy = p;
        p.First = copy.First;
        return p.First * 3 + (copy.First == p.First ? 1000 : 0);
    }
}
// Replaces xunit, so that the test runs alone
namespace Xunit
{
    public class FactAttribute : Attribute { }
    public static class Assert
    {
        public static void Equal(int expected, int actual)
        {
            if (expected != actual) { Main.Result = 101; Console.WriteLine($"{actual} instead of {expected}"); }
        }
    }
    public static class Main
    {
        public static int Result = 100;
        public static int RunTest() { Runtime_SmallFieldUpperBits.TestEntryPoint(); return Result; }
    }
}
public static class Program { public static int Main() => Xunit.Main.RunTest(); }
