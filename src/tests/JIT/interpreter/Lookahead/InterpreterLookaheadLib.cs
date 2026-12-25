// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Runtime.CompilerServices;

public static class LibState
{
    public static int InitializerThread;
}

public static class InterpreterLookaheadLib
{
    [ModuleInitializer]
    internal static void Initialize() => LibState.InitializerThread = Environment.CurrentManagedThreadId;

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int GetValue(int value) => value + 1;
}

public struct LibStruct
{
    public int Value;
}

public static class InterpreterLookaheadDamagedLib
{
    // The test gives this method an invalid address in a copy of this library
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int Damaged() => 1;

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int CallIf(bool condition)
    {
        if (condition)
        {
            return Damaged();
        }
        return 42;
    }
}
