// Checks the fix of dotnet/runtime#137662. Not part of a pull request.
// "this" is replaced in a method of a shared generic class (IL starg.0), before and inside a filter. The filter then has a copy of the
// original "this" as generic context, and the method works on a second one. Star [rounds]. 100 = right.
using System; using System.Reflection; using System.Reflection.Emit; using System.Runtime.CompilerServices;
public class Base { public int Id; public int[] Data; }
public static class Star
{
    const MethodImplOptions NI = MethodImplOptions.NoInlining; static int wrong, taken, want;
    [MethodImpl(NI)] static void Over(int n) { for (int i = 0; i < n; i++) new Base { Id = -7, Data = new int[8] }; }
    [MethodImpl(NI)] public static void Gc() { Over(20); GC.Collect(2, GCCollectionMode.Forced, true, true); Over(300); }
    [MethodImpl(NI)] public static void Thr() => throw new InvalidOperationException();
    // o: the "this" that the code sees, id: what it has to be, t: typeof(T) looked up through the generic context after a GC
    [MethodImpl(NI)] public static int Chk(object o, int id, Type t) { if (!(o is Base b) || b.Id != id || b.Data[3] != id || o.GetType().GetGenericArguments()[0] != t) { if (wrong++ < 20) Console.WriteLine($"WRONG {id} {t}"); } return 1; }
    [MethodImpl(NI)] public static void Taken() => taken++;
    [MethodImpl(NI)] static Base New(Type t, int id) { Over(20); var b = (Base)Activator.CreateInstance(t); b.Id = id; b.Data = new int[8]; Array.Fill(b.Data, id); return b; }
    [MethodImpl(NI)] static void Call(Type t, string m, int id) { t.GetMethod(m).Invoke(New(t, id), new object[] { New(t, id + 1), id }); want++; }
    static int Main(string[] a)
    {
        var tb = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("Dyn"), AssemblyBuilderAccess.Run).DefineDynamicModule("Dyn").DefineType("G", TypeAttributes.Public, typeof(Base)); var T = tb.DefineGenericParameters("T")[0]; tb.DefineDefaultConstructor(MethodAttributes.Public);
        MethodInfo gc = typeof(Star).GetMethod("Gc"), thr = typeof(Star).GetMethod("Thr"), chk = typeof(Star).GetMethod("Chk"), tk = typeof(Star).GetMethod("Taken"), th = typeof(Type).GetMethod("GetTypeFromHandle");
        foreach (string name in new[] { "Never", "Before", "Inside", "Both" })
        {
            var il = tb.DefineMethod(name, MethodAttributes.Public, typeof(void), new[] { typeof(Base), typeof(int) }).GetILGenerator(); bool before = name is "Before" or "Both", inside = name is "Inside" or "Both"; int add = before ? 1 : 0;
            void Check(int plus) { il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Call, gc); il.Emit(OpCodes.Ldarg_2); il.Emit(OpCodes.Ldc_I4, plus); il.Emit(OpCodes.Add); il.Emit(OpCodes.Ldtoken, T); il.Emit(OpCodes.Call, th); il.Emit(OpCodes.Call, chk); }
            if (before) { il.Emit(OpCodes.Ldarg_1); il.Emit(OpCodes.Starg_S, (byte)0); }
            il.BeginExceptionBlock(); il.Emit(OpCodes.Call, thr); il.BeginExceptFilterBlock(); il.Emit(OpCodes.Pop);
            Check(add); il.Emit(OpCodes.Pop);
            if (inside) { il.Emit(OpCodes.Ldarg_1); il.Emit(OpCodes.Starg_S, (byte)0); add = 1; Check(add); il.Emit(OpCodes.Pop); }
            // a choice between two values: the reference lives in several basic blocks
            Label x = il.DefineLabel(), y = il.DefineLabel(); il.Emit(OpCodes.Ldarg_2); il.Emit(OpCodes.Brfalse, x); il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Br, y); il.MarkLabel(x); il.Emit(OpCodes.Ldnull); il.MarkLabel(y); il.Emit(OpCodes.Call, gc); il.Emit(OpCodes.Ldarg_2); il.Emit(OpCodes.Ldc_I4, add); il.Emit(OpCodes.Add); il.Emit(OpCodes.Ldtoken, T); il.Emit(OpCodes.Call, th); il.Emit(OpCodes.Call, chk);
            il.BeginCatchBlock(null); il.Emit(OpCodes.Pop); il.Emit(OpCodes.Call, tk); Check(add); il.Emit(OpCodes.Pop); il.EndExceptionBlock(); Check(add); il.Emit(OpCodes.Pop); il.Emit(OpCodes.Ret);
        }
        var g = tb.CreateType(); int rounds = a.Length > 0 ? int.Parse(a[0]) : 3;
        for (int r = 0; r < rounds; r++) foreach (var t in new[] { typeof(string), typeof(Base), typeof(int) }) foreach (string m in new[] { "Never", "Before", "Inside", "Both" }) Call(g.MakeGenericType(t), m, 1000 + r * 10);
        Console.WriteLine($"star: {taken} of {want} handlers, {wrong} wrong"); return wrong == 0 && taken == want ? 100 : 101;
    }
}
