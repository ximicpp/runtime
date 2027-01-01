// Constants that don't fit a small location: every place x every way to make the constant x every way to read it.
// The right result is computed here, not by another JIT. Arguments: osr = loops for on-stack replacement.
using System; using System.Collections.Generic; using System.Reflection; using System.Reflection.Emit; using System.Runtime.CompilerServices;
public struct S { public byte a; public sbyte b; public short c; public ushort d; }
public struct U { public bool e; public char f; }
public struct N { public S s; }
public struct NU { public U s; }
public struct W<T> { public T v; }
public static class H {
  [MethodImpl(MethodImplOptions.NoInlining)] public static void Nop() { }
  [MethodImpl(MethodImplOptions.NoInlining)] public static int Ident(int x) => x;
  [MethodImpl(MethodImplOptions.AggressiveInlining)] public static int Inl(int x) => x;
  [MethodImpl(MethodImplOptions.NoInlining)] public static void Touch(IntPtr p) { }
}
public static class P {
  static readonly Type[] types = { typeof(byte), typeof(sbyte), typeof(short), typeof(ushort), typeof(bool), typeof(char) };
  static readonly string[] fld = { "a", "b", "c", "d", "e", "f" };
  static int Trunc(int t, int v) => t switch { 0 or 4 => (byte)v, 1 => (sbyte)v, 2 => (short)v, _ => (ushort)v };
  static readonly OpCode[] conv = { OpCodes.Conv_U1, OpCodes.Conv_I1, OpCodes.Conv_I2, OpCodes.Conv_U2, OpCodes.Conv_U1, OpCodes.Conv_U2 };
  static readonly OpCode[] stind = { OpCodes.Stind_I1, OpCodes.Stind_I1, OpCodes.Stind_I2, OpCodes.Stind_I2, OpCodes.Stind_I1, OpCodes.Stind_I2 };
  static MethodInfo M(string n) => typeof(H).GetMethod(n);
  static readonly string[] locN = { "arg", "field", "arg-field", "local", "arg-stind", "nested-field", "exposed-local", "one-field" };
  static readonly string[] cstN = { "ldc", "add", "via-local", "rem", "inline", "i8", "select", "dup", "n-n", "not" };
  static readonly string[] ldN = { "int", "brtrue", "ceq", "r8", "callarg", "add", "i8", "copy", "conv", "cgt", "struct-copy", "as-scalar" };
  static int Main(string[] a) {
    bool osr = a.Length > 0 && a[0] == "osr"; int only = a.Length > 1 ? int.Parse(a[1]) : -1;
    var ab = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("G"), AssemblyBuilderAccess.Run); var mod = ab.DefineDynamicModule("G");
    int all = 0, bad = 0, id = 0; var badBy = new SortedDictionary<string, int>();
    for (int loc = 0; loc < 8; loc++) { var tb = mod.DefineType("T" + loc, TypeAttributes.Public); var list = new List<(int id, int t, int v0, int v1, int c, int l)>();
      for (int t = 0; t < 6; t++) for (int c = 0; c < 10; c++) for (int l = 0; l < 12; l++) for (int v = 0; v < 3; v++) {
        int o = t is 0 or 1 or 4 ? 256 : 65536; var (v0, v1) = v switch { 0 => (o, o + 1), 1 => (1, -o), _ => (o + 7, 3 * o + 1) };
        id++; if (only >= 0 && id != only) continue; Gen(tb, id, loc, t, c, l, v0, v1, osr); list.Add((id, t, v0, v1, c, l)); }
      var ty = tb.CreateType();
      foreach (var x in list) { var m = ty.GetMethod("F" + x.id);
        object p = x.t == 4 ? false : Convert.ChangeType(5, types[x.t]);
        for (int side = 0; side < 2; side++) { int got; int e = Read(x.l, x.t, side == 1 ? x.v1 : x.v0);
          try { got = (int)m.Invoke(null, new object[] { p, side == 1, osr ? 3000 : 1, x.t < 4 ? default(S) : default(U) }); } catch (TargetInvocationException q) { got = -99999; if (bad < 5) Console.WriteLine(q.InnerException.GetType()); }
          if (osr) e = unchecked(e * 3000);
          all++; if (got != e) { bad++; string k = locN[loc] + " " + types[x.t].Name + " " + cstN[x.c]; badBy[locN[loc]] = badBy.GetValueOrDefault(locN[loc]) + 1; badBy["const " + cstN[x.c]] = badBy.GetValueOrDefault("const " + cstN[x.c]) + 1; badBy["type " + types[x.t].Name] = badBy.GetValueOrDefault("type " + types[x.t].Name) + 1;
            if (bad <= 5) Console.WriteLine($"WRONG {x.id} {k} read {ldN[x.l]} ({x.v0},{x.v1}) side {side}: {got}, expected {e}"); } } } }
    foreach (var k in badBy) Console.WriteLine($"  {k.Key}: {k.Value}");
    Console.WriteLine($"{all} checks, {bad} wrong"); return bad == 0 ? 100 : 1; }
  static int Read(int l, int t, int v) { int x = Trunc(t, v); return l switch { 1 => x != 0 ? 1 : 0, 2 => x == 1 ? 1 : 0, 5 => x + x, 6 => (int)((long)x >> 2), 9 => x > 1 ? 1 : 0, _ => x }; }
  static void Gen(TypeBuilder tb, int id, int loc, int t, int c, int l, int v0, int v1, bool osr) {
    var T = types[t]; var ST = t < 4 ? typeof(S) : typeof(U); var NT = t < 4 ? typeof(N) : typeof(NU); var m = tb.DefineMethod("F" + id, MethodAttributes.Public | MethodAttributes.Static, typeof(int), new[] { T, typeof(bool), typeof(int), ST });
    m.SetImplementationFlags(MethodImplAttributes.IL | MethodImplAttributes.NoInlining | (osr ? 0 : MethodImplAttributes.AggressiveOptimization)); var g = m.GetILGenerator();
    var x = g.DeclareLocal(T); var s = g.DeclareLocal(ST); var ns = g.DeclareLocal(NT); var tmp = g.DeclareLocal(typeof(int)); var sum = g.DeclareLocal(typeof(int)); var i = g.DeclareLocal(typeof(int)); var s2 = g.DeclareLocal(ST); var oth = g.DeclareLocal(typeof(int)); var t0 = g.DeclareLocal(typeof(int)); var t1 = g.DeclareLocal(typeof(int)); var tv = t0;
    var f = ST.GetField(fld[t]); var nf = NT.GetField("s"); if (loc == 7) f = typeof(W<>).MakeGenericType(T).GetField("v"); var w = g.DeclareLocal(typeof(W<>).MakeGenericType(T)); var w2 = g.DeclareLocal(w.LocalType); var y = g.DeclareLocal(T); var n2 = g.DeclareLocal(NT);
    void Nop() => g.Emit(OpCodes.Call, M("Nop"));
    void Addr() { if (loc == 1) g.Emit(OpCodes.Ldloca, s); else if (loc == 7) g.Emit(OpCodes.Ldloca, w); else if (loc == 2) g.Emit(OpCodes.Ldarga_S, (byte)3); else if (loc == 4) g.Emit(OpCodes.Ldarga_S, (byte)0); else if (loc == 5) { g.Emit(OpCodes.Ldloca, ns); g.Emit(OpCodes.Ldflda, nf); } }
    void St() { if (loc == 0) g.Emit(OpCodes.Starg_S, (byte)0); else if (loc is 1 or 2 or 5 or 7) g.Emit(OpCodes.Stfld, f); else if (loc == 4) g.Emit(stind[t]); else g.Emit(OpCodes.Stloc, x); }
    void Ld() { if (loc is 0 or 4) g.Emit(OpCodes.Ldarg_0); else if (loc is 1 or 2 or 5 or 7) { Addr(); g.Emit(OpCodes.Ldfld, f); } else g.Emit(OpCodes.Ldloc, x); }
    void Cst(int v) { switch (c) {
      case 1: g.Emit(OpCodes.Ldc_I4, v - 3); g.Emit(OpCodes.Ldc_I4_3); g.Emit(OpCodes.Add); break;
      case 2: g.Emit(OpCodes.Ldloc, tv); break;
      case 3: g.Emit(OpCodes.Ldloc, tv); g.Emit(OpCodes.Ldc_I4, 1000000); g.Emit(OpCodes.Rem); break;
      case 4: g.Emit(OpCodes.Ldc_I4, v); g.Emit(OpCodes.Call, M("Inl")); break;
      case 5: g.Emit(OpCodes.Ldc_I8, (long)v); g.Emit(OpCodes.Conv_I4); break;
      case 7: g.Emit(OpCodes.Ldc_I4, v); g.Emit(OpCodes.Dup); g.Emit(OpCodes.Stloc, oth); break;
      case 8: g.Emit(OpCodes.Ldarg_2); g.Emit(OpCodes.Ldarg_2); g.Emit(OpCodes.Sub); g.Emit(OpCodes.Ldc_I4, v); g.Emit(OpCodes.Add); break;
      case 9: g.Emit(OpCodes.Ldc_I4, ~v); g.Emit(OpCodes.Not); break;
      default: g.Emit(OpCodes.Ldc_I4, v); break; } }
    void Side(int v) { tv = v == v1 ? t1 : t0; if (c == 2) { g.Emit(OpCodes.Ldc_I4, v); g.Emit(OpCodes.Stloc, tv); } if (c == 3) { g.Emit(OpCodes.Ldc_I4, v < 0 ? v - 1000000 : v + 1000000); g.Emit(OpCodes.Stloc, tv); }
      Addr(); Cst(v); St(); }
    var top = g.DefineLabel(); var one = g.DefineLabel(); var join = g.DefineLabel();
    if (loc == 6) { g.Emit(OpCodes.Ldloca, x); g.Emit(OpCodes.Conv_U); g.Emit(OpCodes.Call, M("Touch")); }
    g.MarkLabel(top); Nop();
    if (c == 6 && loc is not (1 or 2 or 4 or 5 or 7)) { g.Emit(OpCodes.Ldarg_1); g.Emit(OpCodes.Brtrue, one); g.Emit(OpCodes.Ldc_I4, v0); g.Emit(OpCodes.Br, join); g.MarkLabel(one); g.Emit(OpCodes.Ldc_I4, v1); g.MarkLabel(join); St(); }
    else { g.Emit(OpCodes.Ldarg_1); g.Emit(OpCodes.Brtrue, one); Nop(); Side(v0); g.Emit(OpCodes.Br, join); g.MarkLabel(one); Side(v1); g.MarkLabel(join); }
    Nop(); Nop();
    var tl = g.DefineLabel(); var te = g.DefineLabel();
    switch (l) {
      case 1: Ld(); g.Emit(OpCodes.Brtrue, tl); g.Emit(OpCodes.Ldc_I4_0); g.Emit(OpCodes.Stloc, tmp); g.Emit(OpCodes.Br, te); g.MarkLabel(tl); g.Emit(OpCodes.Ldc_I4_1); g.Emit(OpCodes.Stloc, tmp); g.MarkLabel(te); g.Emit(OpCodes.Ldloc, tmp); break;
      case 2: Ld(); g.Emit(OpCodes.Ldc_I4_1); g.Emit(OpCodes.Ceq); break;
      case 3: Ld(); g.Emit(OpCodes.Conv_R8); g.Emit(OpCodes.Conv_I4); break;
      case 4: Ld(); g.Emit(OpCodes.Call, M("Ident")); break;
      case 5: Ld(); Ld(); g.Emit(OpCodes.Add); break;
      case 6: Ld(); g.Emit(OpCodes.Conv_I8); g.Emit(OpCodes.Ldc_I4_2); g.Emit(OpCodes.Shr); g.Emit(OpCodes.Conv_I4); break;
      case 7: g.Emit(OpCodes.Ldloca, s2); Ld(); g.Emit(OpCodes.Stfld, f); Nop(); g.Emit(OpCodes.Ldloca, s2); g.Emit(OpCodes.Ldfld, f); break;
      case 8: Ld(); g.Emit(conv[t]); break;
      case 9: Ld(); g.Emit(OpCodes.Ldc_I4_1); g.Emit(OpCodes.Cgt); break;
      case 10 when loc is 1 or 2 or 5 or 7:
        if (loc == 1) { g.Emit(OpCodes.Ldloc, s); g.Emit(OpCodes.Stloc, s2); Nop(); g.Emit(OpCodes.Ldloca, s2); }
        else if (loc == 2) { g.Emit(OpCodes.Ldarg_3); g.Emit(OpCodes.Stloc, s2); Nop(); g.Emit(OpCodes.Ldloca, s2); }
        else if (loc == 5) { g.Emit(OpCodes.Ldloc, ns); g.Emit(OpCodes.Stloc, n2); Nop(); g.Emit(OpCodes.Ldloca, n2); g.Emit(OpCodes.Ldflda, nf); }
        else { g.Emit(OpCodes.Ldloc, w); g.Emit(OpCodes.Stloc, w2); Nop(); g.Emit(OpCodes.Ldloca, w2); }
        g.Emit(OpCodes.Ldfld, f); break;
      case 11 when loc is 0 or 7:
        if (loc == 7) { g.Emit(OpCodes.Ldloca, w); g.Emit(OpCodes.Ldobj, T); g.Emit(OpCodes.Stloc, y); Nop(); g.Emit(OpCodes.Ldloc, y); }
        else { g.Emit(OpCodes.Ldarga_S, (byte)0); g.Emit(OpCodes.Ldobj, w.LocalType); g.Emit(OpCodes.Stloc, w); Nop(); g.Emit(OpCodes.Ldloca, w); g.Emit(OpCodes.Ldfld, w.LocalType.GetField("v")); }
        break;
      default: Ld(); break; }
    g.Emit(OpCodes.Ldloc, sum); g.Emit(OpCodes.Add); g.Emit(OpCodes.Stloc, sum);
    if (osr) { g.Emit(OpCodes.Ldloc, i); g.Emit(OpCodes.Ldc_I4_1); g.Emit(OpCodes.Add); g.Emit(OpCodes.Dup); g.Emit(OpCodes.Stloc, i); g.Emit(OpCodes.Ldarg_2); g.Emit(OpCodes.Blt, top); }
    g.Emit(OpCodes.Ldloc, sum); g.Emit(OpCodes.Ret); } }
