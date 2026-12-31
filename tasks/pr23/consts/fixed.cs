// Fixed cases: constants outside the range of a small "normalize on load" local. Expected values are the truncated ones.
using System; using System.Reflection; using System.Reflection.Emit; using System.Runtime.CompilerServices;
public struct S4 { public byte a; public sbyte b; public short c; public ushort d; }
public static class P {
  [MethodImpl(MethodImplOptions.NoInlining)] public static void Nop() { }
  static readonly MethodInfo nop = typeof(P).GetMethod("Nop");
  static int bad, all; public static int sum; [MethodImpl(MethodImplOptions.NoInlining)] public static void Use(int x) { sum += x; }
  static readonly MethodInfo use1 = typeof(P).GetMethod("Use");
  static int Trunc(Type t, int v) => t == typeof(byte) || t == typeof(bool) ? (byte)v : t == typeof(sbyte) ? (sbyte)v : t == typeof(short) ? (short)v : (ushort)v;
  delegate void Store(ILGenerator g, int v); delegate void Load(ILGenerator g);
  // shape: what each side of the branch does with its constants
  static void Run(string name, Type t, bool field, int[] left, int[] right, bool nopBetween, bool use = false) {
    var d = new DynamicMethod("F", typeof(int), new[] { t, typeof(bool) }, typeof(P).Module, true); var g = d.GetILGenerator();
    LocalBuilder s = field ? g.DeclareLocal(typeof(S4)) : null;
    FieldInfo f = field ? typeof(S4).GetField(t == typeof(byte) ? "a" : t == typeof(sbyte) ? "b" : t == typeof(short) ? "c" : "d") : null;
    void St(int v) { if (field) { g.Emit(OpCodes.Ldloca, s); g.Emit(OpCodes.Ldc_I4, v); g.Emit(OpCodes.Stfld, f); } else { g.Emit(OpCodes.Ldc_I4, v); g.Emit(OpCodes.Starg_S, (byte)0); } }
    void Ld() { if (field) { g.Emit(OpCodes.Ldloca, s); g.Emit(OpCodes.Ldfld, f); } else g.Emit(OpCodes.Ldarg_0); }
    void U() { if (use) for (int q = 0; q < 2; q++) { for (int z = 0; z < 12; z++) g.Emit(OpCodes.Call, nop); Ld(); g.Emit(OpCodes.Call, use1); } }
    var one = g.DefineLabel(); var join = g.DefineLabel();
    g.Emit(OpCodes.Ldarg_1); g.Emit(OpCodes.Brtrue, one); g.Emit(OpCodes.Call, nop);
    foreach (int v in left) { St(v); U(); if (nopBetween) g.Emit(OpCodes.Call, nop); }
    g.Emit(OpCodes.Br, join); g.MarkLabel(one);
    foreach (int v in right) { St(v); U(); if (nopBetween) g.Emit(OpCodes.Call, nop); }
    g.MarkLabel(join); g.Emit(OpCodes.Call, nop); g.Emit(OpCodes.Call, nop);
    if (field) { g.Emit(OpCodes.Ldloca, s); g.Emit(OpCodes.Ldfld, f); } else g.Emit(OpCodes.Ldarg_0);
    g.Emit(OpCodes.Ret);
    var m = d.CreateDelegate(typeof(Func<,,>).MakeGenericType(t, typeof(bool), typeof(int)));
    object arg = t == typeof(bool) ? false : Convert.ChangeType(5, t);
    for (int i = 0; i < 2; i++) { int x = (int)m.DynamicInvoke(arg, i == 1), e = Trunc(t, i == 1 ? right[^1] : left[^1]); all++;
      if (x != e) { bad++; Console.WriteLine($"WRONG {name} {t.Name} {(field ? "field" : "arg")} side {i}: {x}, expected {e}"); } } }
  static int Main() {
    foreach (var t in new[] { typeof(byte), typeof(bool), typeof(sbyte), typeof(short), typeof(ushort), typeof(char) }) {
      int o = t == typeof(byte) || t == typeof(bool) || t == typeof(sbyte) ? 256 : 65536;
      foreach (bool field in new[] { false, true }) { if (field && (t == typeof(bool) || t == typeof(char))) continue;
        Run("two constants", t, field, new[] { o }, new[] { o + 1 }, false);
        Run("one constant", t, field, new[] { 0 }, new[] { o + 1 }, false);
        Run("negative", t, field, new[] { -o }, new[] { 1 - o }, false);
        Run("then the same value again", t, field, new[] { o, 0 }, new[] { 1 }, false);
        Run("the same value after a call", t, field, new[] { o, 0 }, new[] { o + 1, 1 }, true);
        Run("the same value after a call, 5", t, field, new[] { o + 5, 5 }, new[] { 1 }, true);
        Run("used, then the same value again (110)", t, field, new[] { 7, o + 1, 1 }, new[] { 9, o, 0 }, true, true); } }
    Console.WriteLine($"{all} checks, {bad} wrong"); return bad == 0 ? 100 : 1; } }
