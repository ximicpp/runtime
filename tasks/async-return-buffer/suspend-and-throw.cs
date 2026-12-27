// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

public struct Large { public long A, B, C, D; }

public struct LargeWithReferences { public string A, B, C; }

// Returned through a buffer on Windows x64
public struct ThreeBytes { public byte A, B, C; }

// The interpreter runs this class. It is in its own assembly because the interpreter runs all methods of a module
// after the first one that DOTNET_Interpreter selects.
public static class SuspendAndThrow
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<Large> GetLarge()
    {
        await Task.Yield();
        throw new InvalidOperationException();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<LargeWithReferences> GetLargeWithReferences()
    {
        await Task.Yield();
        throw new InvalidOperationException();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static async Task<ThreeBytes> GetThreeBytes()
    {
        await Task.Yield();
        throw new InvalidOperationException();
    }
}
