// Explicit tail calls (the IL prefix "tail."), which the C# compiler does not produce, but F#, tools that rewrite IL and handwritten IL do.
// TailCalls.dll make <file>      writes the library InterpCheckTail with such calls
// TailCalls.dll run <file>       loads it from memory and calls its methods, exit code 100 when all results are right
// TailCalls.dll scan <dll> ...   counts the methods with such calls in other libraries
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Threading;

static class TailCalls
{
    static int Main(string[] args)
    {
        if (args[0] == "make") { Make(args[1]); return 100; }
        if (args[0] == "run") return Run(args[1]);
        int failed = 0;
        foreach (string file in args.Skip(1))
        {
            try { var (tail, all) = Scan(file); Console.WriteLine($"{Path.GetFileName(file)}\t{tail} of {all} methods"); }
            catch (Exception e) { failed++; Console.WriteLine($"{Path.GetFileName(file)}\tnot readable: {e.Message}"); }
        }
        return failed == 0 ? 100 : 1;
    }

    static void Make(string file)
    {
        var assembly = new PersistedAssemblyBuilder(new AssemblyName("InterpCheckTail"), typeof(object).Assembly);
        TypeBuilder type = assembly.DefineDynamicModule("InterpCheckTail").DefineType("Tail", TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Sealed);
        MethodBuilder Method(string name, Type result, params Type[] parameters) => type.DefineMethod(name, MethodAttributes.Public | MethodAttributes.Static, result, parameters);
        Type I = typeof(int), L = typeof(long), D = typeof(double), O = typeof(object), S = typeof(string);

        // Two methods that call each other
        MethodBuilder[] m = { Method("Even", I, I), Method("Odd", I, I) };
        for (int k = 0; k < 2; k++)
        {
            ILGenerator g = m[k].GetILGenerator();
            Label more = g.DefineLabel();
            g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Brtrue, more); g.Emit(k == 0 ? OpCodes.Ldc_I4_1 : OpCodes.Ldc_I4_0); g.Emit(OpCodes.Ret);
            g.MarkLabel(more); g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Ldc_I4_1); g.Emit(OpCodes.Sub); g.Emit(OpCodes.Tailcall); g.Emit(OpCodes.Call, m[1 - k]); g.Emit(OpCodes.Ret);
        }
        // More arguments than the caller has
        MethodBuilder many = Method("Many", D, I, D, O, L, I, D, L, I, I, I);
        ILGenerator a = many.GetILGenerator();
        a.Emit(OpCodes.Ldarg_1); a.Emit(OpCodes.Ldarg_S, (byte)5); a.Emit(OpCodes.Add); a.Emit(OpCodes.Ldarg_S, (byte)9); a.Emit(OpCodes.Conv_R8); a.Emit(OpCodes.Add); a.Emit(OpCodes.Ret);
        ILGenerator b = Method("Few", D, I).GetILGenerator();
        b.Emit(OpCodes.Ldarg_0); b.Emit(OpCodes.Ldc_R8, 1.5); b.Emit(OpCodes.Ldstr, "x"); b.Emit(OpCodes.Ldc_I8, 3L); b.Emit(OpCodes.Ldc_I4_4); b.Emit(OpCodes.Ldc_R8, 2.25); b.Emit(OpCodes.Ldc_I8, 6L); b.Emit(OpCodes.Ldc_I4_7); b.Emit(OpCodes.Ldc_I4_8); b.Emit(OpCodes.Ldarg_0);
        b.Emit(OpCodes.Tailcall); b.Emit(OpCodes.Call, many); b.Emit(OpCodes.Ret);
        // A virtual call
        MethodBuilder virt = Method("Virtual", S, O);
        virt.SetImplementationFlags(MethodImplAttributes.NoInlining);
        ILGenerator c = virt.GetILGenerator();
        c.Emit(OpCodes.Ldarg_0); c.Emit(OpCodes.Tailcall); c.Emit(OpCodes.Callvirt, typeof(object).GetMethod("ToString")!); c.Emit(OpCodes.Ret);
        // Calls without a result that the JIT turns into other code or can't make into tail calls. The method still has to return after them
        ILGenerator d = Method("SetElement", typeof(void), typeof(long[,]), I, I, L).GetILGenerator();
        d.Emit(OpCodes.Ldarg_0); d.Emit(OpCodes.Ldarg_1); d.Emit(OpCodes.Ldarg_2); d.Emit(OpCodes.Ldarg_3); d.Emit(OpCodes.Tailcall); d.Emit(OpCodes.Call, typeof(long[,]).GetMethod("Set")!); d.Emit(OpCodes.Ret);
        MethodBuilder store = Method("Store", typeof(void), typeof(int[]), I);
        ILGenerator e = store.GetILGenerator();
        e.Emit(OpCodes.Ldarg_0); e.Emit(OpCodes.Ldc_I4_1); e.Emit(OpCodes.Ldarg_1); e.Emit(OpCodes.Stelem_I4); e.Emit(OpCodes.Ret);
        ILGenerator p = Method("Pinned", typeof(void), typeof(int[]), I).GetILGenerator();
        p.DeclareLocal(typeof(int).MakeByRefType(), pinned: true);
        p.Emit(OpCodes.Ldarg_0); p.Emit(OpCodes.Ldc_I4_0); p.Emit(OpCodes.Ldelema, I); p.Emit(OpCodes.Stloc_0); p.Emit(OpCodes.Ldloc_0); p.Emit(OpCodes.Ldarg_1); p.Emit(OpCodes.Stind_I4);
        p.Emit(OpCodes.Ldarg_0); p.Emit(OpCodes.Ldarg_1); p.Emit(OpCodes.Tailcall); p.Emit(OpCodes.Call, store); p.Emit(OpCodes.Ret);
        // A tail call on null throws. The next call of the caller, which catches the exception, is a normal call
        TypeBuilder thing = ((ModuleBuilder)type.Module).DefineType("Thing", TypeAttributes.Public);
        FieldBuilder field = thing.DefineField("Value", I, FieldAttributes.Public);
        ConstructorBuilder ctor = thing.DefineConstructor(MethodAttributes.Public, CallingConventions.Standard, [I]);
        ctor.SetImplementationFlags(MethodImplAttributes.NoInlining);
        ILGenerator t = ctor.GetILGenerator();
        t.Emit(OpCodes.Ldarg_0); t.Emit(OpCodes.Call, typeof(object).GetConstructor(Type.EmptyTypes)!); t.Emit(OpCodes.Ldarg_0); t.Emit(OpCodes.Ldarg_1); t.Emit(OpCodes.Stfld, field); t.Emit(OpCodes.Ret);
        ILGenerator u = Method("AfterNull", I, I).GetILGenerator();
        u.DeclareLocal(I);
        u.BeginExceptionBlock(); u.Emit(OpCodes.Ldnull); u.Emit(OpCodes.Call, virt); u.Emit(OpCodes.Pop); u.BeginCatchBlock(typeof(NullReferenceException)); u.Emit(OpCodes.Pop); u.EndExceptionBlock();
        u.Emit(OpCodes.Ldarg_0); u.Emit(OpCodes.Newobj, ctor); u.Emit(OpCodes.Ldfld, field); u.Emit(OpCodes.Ldc_I4, 1000); u.Emit(OpCodes.Add); u.Emit(OpCodes.Ret);
        thing.CreateType();
        type.CreateType();
        assembly.Save(file);
    }

    static int Run(string file)
    {
        Type type = Assembly.Load(File.ReadAllBytes(file)).GetType("Tail")!;
        var even = type.GetMethod("Even")!.CreateDelegate<Func<int, int>>();
        var few = type.GetMethod("Few")!.CreateDelegate<Func<int, double>>();
        var virt = type.GetMethod("Virtual")!.CreateDelegate<Func<object, string>>();
        var set = type.GetMethod("SetElement")!.CreateDelegate<Action<long[,], int, int, long>>();
        var pinned = type.GetMethod("Pinned")!.CreateDelegate<Action<int[], int>>();
        var afterNull = type.GetMethod("AfterNull")!.CreateDelegate<Func<int, int>>();
        var table = new long[2, 3];
        var pair = new int[2];
        int bad = 0;
        for (int round = 0; round < 45; round++)
        {
            if (round == 35) Thread.Sleep(500); // see InterpCheck.cs
            set(table, 1, 2, round);
            pinned(pair, round);
            string got = FormattableString.Invariant($"{even(7)} {even(10)} {few(round)} {virt(round)} {table[1, 2]} {pair[0]} {pair[1]} {afterNull(round)}"), want = FormattableString.Invariant($"0 1 {round + 3.75} {round} {round} {round} {round} {round + 1000}");
            if (got != want && bad++ < 5) Console.WriteLine($"round {round}: {got} instead of {want}");
        }
        if (even(1_000_001) != 0) { bad++; Console.WriteLine("deep recursion"); }
        Console.WriteLine($"{bad} wrong");
        return bad == 0 ? 100 : 1;
    }

    static readonly Dictionary<int, OpCode> Codes = typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static).Select(f => (OpCode)f.GetValue(null)!).ToDictionary(o => (int)(ushort)o.Value);

    static (int Tail, int All) Scan(string file)
    {
        using var pe = new PEReader(File.OpenRead(file));
        MetadataReader reader = pe.GetMetadataReader();
        int tail = 0, all = 0;
        foreach (MethodDefinitionHandle h in reader.MethodDefinitions)
        {
            int rva = reader.GetMethodDefinition(h).RelativeVirtualAddress;
            if (rva == 0) continue;
            all++;
            BlobReader il = pe.GetMethodBody(rva).GetILReader();
            bool found = false;
            while (il.RemainingBytes > 0 && !found)
            {
                int code = il.ReadByte();
                if (code == 0xFE) code = 0xFE00 | il.ReadByte();
                OpCode op = Codes[code];
                found = op.Equals(OpCodes.Tailcall);
                il.Offset += op.OperandType switch
                {
                    OperandType.InlineNone => 0,
                    OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
                    OperandType.InlineVar => 2,
                    OperandType.InlineI8 or OperandType.InlineR => 8,
                    OperandType.InlineSwitch => 4 + 4 * new Func<BlobReader, int>(r => r.ReadInt32())(il),
                    _ => 4,
                };
            }
            if (found) tail++;
        }
        return (tail, all);
    }
}
