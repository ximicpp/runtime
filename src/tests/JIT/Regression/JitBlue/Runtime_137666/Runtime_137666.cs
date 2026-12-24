// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// An access to an inaccessible field must throw FieldAccessException when it is executed.
// The CoreCLR interpreter rejected the whole method with InvalidProgramException instead.

using System;
using System.Reflection;
using System.Reflection.Emit;
using TestLibrary;
using Xunit;

public class Runtime_137666
{
    public class C
    {
#pragma warning disable CS0169, CS0414 // the fields are only used by the generated code
        private static int s_field = 1;
        private int _field = 2;
#pragma warning restore CS0169, CS0414
    }

    [ConditionalTheory(typeof(Utilities), nameof(Utilities.IsReflectionEmitSupported))]
    [InlineData("ldsfld")]
    [InlineData("ldsflda")]
    [InlineData("stsfld")]
    [InlineData("ldfld")]
    [InlineData("ldflda")]
    [InlineData("stfld")]
    public static void InaccessibleField(string opcode)
    {
        FieldInfo staticField = typeof(C).GetField("s_field", BindingFlags.NonPublic | BindingFlags.Static);
        FieldInfo instanceField = typeof(C).GetField("_field", BindingFlags.NonPublic | BindingFlags.Instance);

        // The method is in another assembly, so it can't access the private fields of C.
        TypeBuilder type = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("Runtime_137666_Dynamic"), AssemblyBuilderAccess.Run)
            .DefineDynamicModule("Runtime_137666_Dynamic")
            .DefineType("T", TypeAttributes.Public);
        MethodBuilder method = type.DefineMethod("M", MethodAttributes.Public | MethodAttributes.Static, typeof(int), new[] { typeof(C), typeof(bool) });
        ILGenerator il = method.GetILGenerator();
        Label skip = il.DefineLabel();

        il.Emit(OpCodes.Ldarg_1);
        il.Emit(OpCodes.Brfalse, skip);
        switch (opcode)
        {
            case "ldsfld":
                il.Emit(OpCodes.Ldsfld, staticField);
                il.Emit(OpCodes.Pop);
                break;
            case "ldsflda":
                il.Emit(OpCodes.Ldsflda, staticField);
                il.Emit(OpCodes.Pop);
                break;
            case "stsfld":
                il.Emit(OpCodes.Ldc_I4_0);
                il.Emit(OpCodes.Stsfld, staticField);
                break;
            case "ldfld":
                il.Emit(OpCodes.Ldarg_0);
                il.Emit(OpCodes.Ldfld, instanceField);
                il.Emit(OpCodes.Pop);
                break;
            case "ldflda":
                il.Emit(OpCodes.Ldarg_0);
                il.Emit(OpCodes.Ldflda, instanceField);
                il.Emit(OpCodes.Pop);
                break;
            case "stfld":
                il.Emit(OpCodes.Ldarg_0);
                il.Emit(OpCodes.Ldc_I4_0);
                il.Emit(OpCodes.Stfld, instanceField);
                break;
        }
        il.MarkLabel(skip);
        il.Emit(OpCodes.Ldc_I4, 100);
        il.Emit(OpCodes.Ret);

        var func = type.CreateType().GetMethod("M").CreateDelegate<Func<C, bool, int>>();
        var obj = new C();

        // The rest of the method must stay usable.
        Assert.Equal(100, func(obj, false));
        Assert.Throws<FieldAccessException>(() => func(obj, true));
    }
}
