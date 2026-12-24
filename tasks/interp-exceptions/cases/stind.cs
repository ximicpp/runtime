using System;
using System.Reflection;
using System.Reflection.Emit;

// Stores an int32 to a native int with IL that C# doesn't emit
static class P
{
    static Type Build()
    {
        var type = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("Stores"), AssemblyBuilderAccess.Run).DefineDynamicModule("Stores").DefineType("P", TypeAttributes.Public);
        foreach (string name in new[] { "stind.i", "stobj", "filter", "stloc", "stind.i8" })
        {
            ILGenerator il = type.DefineMethod(name, MethodAttributes.Public | MethodAttributes.Static, typeof(nint), [typeof(int)]).GetILGenerator();
            LocalBuilder local = il.DeclareLocal(typeof(nint));
            if (name == "filter")
            {
                il.BeginExceptionBlock();
                il.Emit(OpCodes.Newobj, typeof(Exception).GetConstructor([])!);
                il.Emit(OpCodes.Throw);
                il.BeginExceptFilterBlock();
                il.Emit(OpCodes.Pop);
                il.Emit(OpCodes.Ldarg_0);
                il.Emit(OpCodes.Stloc, local);
                il.Emit(OpCodes.Ldc_I4_1);
                il.BeginCatchBlock(null!);
                il.Emit(OpCodes.Pop);
                il.EndExceptionBlock();
            }
            else
            {
                if (name != "stloc") il.Emit(OpCodes.Ldloca, local);
                il.Emit(OpCodes.Ldarg_0);
                switch (name)
                {
                    case "stind.i": il.Emit(OpCodes.Stind_I); break;
                    case "stind.i8": il.Emit(OpCodes.Stind_I8); break;
                    case "stobj": il.Emit(OpCodes.Stobj, typeof(nint)); break;
                    case "stloc": il.Emit(OpCodes.Stloc, local); break;
                }
            }
            il.Emit(OpCodes.Ldloc, local);
            il.Emit(OpCodes.Ret);
        }
        return type.CreateType();
    }
    static void Main()
    {
        Type type = Build();
        foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.Static))
        {
            var call = method.CreateDelegate<Func<int, nint>>();
            foreach (int value in new[] { -2, int.MinValue, 7 })
                Console.WriteLine($"{method.Name} {value} {(call(value) == value ? "right" : "WRONG")}");
        }
    }
}
