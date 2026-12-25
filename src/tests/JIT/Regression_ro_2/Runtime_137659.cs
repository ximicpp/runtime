// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// A localloc that fails in the interpreter throws OutOfMemoryException. The thread must stay usable after it.

using System;
using System.Reflection.Emit;
using System.Threading;
using TestLibrary;
using Xunit;

public class Runtime_137659
{
    // Compiled code overflows the stack instead of throwing. The size used below is too large only on 64-bit.
    public static bool IsSupported =>
        Utilities.IsInterpreter &&
        Utilities.IsReflectionEmitSupported &&
        PlatformDetection.IsMultithreadingSupported &&
        PlatformDetection.Is64BitProcess;

    [ConditionalFact(typeof(Runtime_137659), nameof(IsSupported))]
    public static void TestEntryPoint()
    {
        // A dynamic method is interpreted even if the test itself is precompiled.
        var method = new DynamicMethod("Localloc", typeof(void), new[] { typeof(nint) }, typeof(Runtime_137659).Module);
        ILGenerator il = method.GetILGenerator();
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Localloc);
        il.Emit(OpCodes.Pop);
        il.Emit(OpCodes.Ret);
        var localloc = method.CreateDelegate<Action<nint>>();
        nint tooLarge = unchecked((nint)(1L << 50));

        // On a new thread, so that the first localloc of the thread is the one that fails.
        Exception exception = null;
        var thread = new Thread(() =>
        {
            exception = Record.Exception(() =>
            {
                Assert.Throws<OutOfMemoryException>(() => localloc(tooLarge));
                localloc(64);
                Assert.Throws<OutOfMemoryException>(() => localloc(tooLarge));
                localloc(64);
            });
        });
        thread.Start();
        thread.Join();
        Assert.Null(exception);
    }
}
