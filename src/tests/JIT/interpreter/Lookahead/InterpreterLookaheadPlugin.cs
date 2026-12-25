// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Runtime.CompilerServices;

public static class InterpreterLookaheadPlugin
{
    // The library can only be loaded after prepare has run
    public static int Run(Action prepare)
    {
        prepare();
        return UseLib(41);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int UseLib(int value)
    {
        LibStruct s = default;
        s.Value = InterpreterLookaheadLib.GetValue(value);
        return GetValue(s);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int GetValue(LibStruct s) => s.Value;
}
