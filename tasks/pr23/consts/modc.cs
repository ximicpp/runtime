using System; using System.Reflection.Emit;
// a constant that doesn't fit below a COMMA: a small argument gets (L + 1) % C, where L is a local with a known constant
public static class M
{
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)] public static void Nop() { }
    static int Run(Type t, int l, int c, object x, bool un, int other)
    {
        var m = new DynamicMethod("mod_" + t.Name + "_" + l + (un ? "_un" : ""), typeof(int), new[] { t, typeof(int) }, typeof(M).Module, true);
        var nop = typeof(M).GetMethod("Nop"); var g = m.GetILGenerator(); var k = g.DeclareLocal(typeof(int)); var L = g.DefineLabel(); var E = g.DefineLabel();
        g.Emit(OpCodes.Ldc_I4, l); g.Emit(OpCodes.Stloc, k); g.Emit(OpCodes.Ldarg_1); g.Emit(OpCodes.Brfalse, L);
        g.Emit(OpCodes.Ldloc, k); g.Emit(OpCodes.Ldc_I4_1); g.Emit(OpCodes.Add); g.Emit(OpCodes.Ldc_I4, c); g.Emit(un ? OpCodes.Rem_Un : OpCodes.Rem); g.Emit(OpCodes.Starg_S, (byte)0); g.Emit(OpCodes.Br, E);
        g.MarkLabel(L); g.Emit(OpCodes.Call, nop); g.Emit(OpCodes.Ldc_I4, other); g.Emit(OpCodes.Starg_S, (byte)0); g.MarkLabel(E); g.Emit(OpCodes.Call, nop); g.Emit(OpCodes.Call, nop); g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Ret);
        return (int)m.Invoke(null, new object[] { x, 1 });
    }
    static int Main()
    {
        int bad = 0;
        void T(string n, int got, int want) { if (got != want) bad++; Console.WriteLine($"{n}: {got}{(got == want ? "" : " WRONG, expected " + want)}"); }
        foreach (bool un in new[] { false, true })
        {
            T("byte 257", Run(typeof(byte), 1256, 1000, (byte)3, un, 0), 1);
            T("byte 256", Run(typeof(byte), 1255, 1000, (byte)3, un, 1), 0);
            T("sbyte 257", Run(typeof(sbyte), 2256, 1000, (sbyte)3, un, 0), 1);
            T("ushort 65537", Run(typeof(ushort), 165536, 100000, (ushort)3, un, 0), 1);
            T("short 65536", Run(typeof(short), 165535, 100000, (short)3, un, 0), 0);
            T("byte 300", Run(typeof(byte), 1299, 1000, (byte)3, un, 44), 44);
        }
        Console.WriteLine(bad + " wrong"); return 100 + bad;
    }
}
