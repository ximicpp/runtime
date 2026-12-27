// taildrv.dll A.dll SEED ROUNDS: explicit tail calls, calli, jmp and generic methods with the signatures of a call boundary program.
// Every method F<i> of class KA gets chains of generated methods in front (IL "tail." call/callvirt/calli, jmp, normal call; arguments in another order, more arguments, recursion), the callers KAC.C<i>_<k> of the program check everything.
using System; using System.Collections.Generic; using System.Linq; using System.Reflection; using System.Reflection.Emit; using System.Runtime.CompilerServices; using System.Runtime.Loader;
public abstract class XBase { } public struct Ex3 { public long a; public double b; public string c; } public struct Ex5 { public long a, b, c, d, e; }
static class TailDrv {
  static readonly Type[] Extra = { typeof(int), typeof(long), typeof(double), typeof(float), typeof(string), typeof(object), typeof(byte), typeof(Ex3), typeof(Ex5) };
  static Random R; static ModuleBuilder mod; static int nid; static Assembly A; static readonly Dictionary<string, int> kinds = new();
  static void Const(ILGenerator g, Type t) { if (t == typeof(int) || t == typeof(byte)) g.Emit(OpCodes.Ldc_I4, R.Next(200)); else if (t == typeof(long)) g.Emit(OpCodes.Ldc_I8, R.NextInt64()); else if (t == typeof(double)) g.Emit(OpCodes.Ldc_R8, 1.25); else if (t == typeof(float)) g.Emit(OpCodes.Ldc_R4, 2.5f); else if (t == typeof(string)) g.Emit(OpCodes.Ldstr, "x" + R.Next(9)); else if (t.IsValueType) g.Emit(OpCodes.Ldloc, g.DeclareLocal(t)); else g.Emit(OpCodes.Ldnull); }
  sealed class M { public MethodInfo m; public ConstructorInfo ctor; public Type[] sig; public int[] slot; public bool virt, gen; public MethodInfo call; }  // slot[j] >= 0: number of the real argument, < 0: extra
  static List<(TypeBuilder t, MethodBuilder m)> all = new();
  // a method with the given order of arguments that ends in a call of next
  static M Make(MethodInfo f, Type[] real, int[] slot, Type[] sig, M next, bool isFirst) {
    int kind = isFirst ? 0 : R.Next(4); bool virt = kind == 1, gen = kind == 2; var tb = mod.DefineType("X" + nid++, TypeAttributes.Public | TypeAttributes.Class, typeof(XBase)); ConstructorBuilder cb = tb.DefineDefaultConstructor(MethodAttributes.Public);
    var mb = tb.DefineMethod("T", virt ? MethodAttributes.Public | MethodAttributes.Virtual | MethodAttributes.HideBySig | MethodAttributes.NewSlot : MethodAttributes.Public | MethodAttributes.Static); if (gen) mb.DefineGenericParameters("U"); mb.SetReturnType(f.ReturnType); mb.SetParameters(sig); mb.SetImplementationFlags(MethodImplAttributes.IL | (R.Next(3) > 0 ? MethodImplAttributes.NoInlining : 0));
    var g = mb.GetILGenerator(); int b = virt ? 1 : 0; var me = new M { ctor = cb, sig = sig, slot = slot, virt = virt, gen = gen, m = mb };
    int cnt = -1; if (!isFirst && R.Next(3) == 0) cnt = Array.FindIndex(sig, 0, x => x == typeof(int)); if (cnt >= 0 && slot[cnt] >= 0) cnt = -1;
    if (cnt >= 0) { // recursion: while (n % 200 != 0) return T(n - 1, ...)
      var go = g.DefineLabel(); g.Emit(OpCodes.Ldarg, cnt + b); g.Emit(OpCodes.Brfalse, go); g.Emit(OpCodes.Ldarg, cnt + b); g.Emit(OpCodes.Ldc_I4_0); g.Emit(OpCodes.Blt, go); if (virt) g.Emit(OpCodes.Ldarg_0);
      for (int j = 0; j < sig.Length; j++) { g.Emit(OpCodes.Ldarg, j + b); if (j == cnt) { g.Emit(OpCodes.Ldc_I4_1); g.Emit(OpCodes.Sub); } } g.Emit(OpCodes.Tailcall); g.Emit(virt ? OpCodes.Callvirt : OpCodes.Call, gen ? mb.MakeGenericMethod(mb.GetGenericArguments()[0]) : mb); g.Emit(OpCodes.Ret); g.MarkLabel(go); Count("recursion"); }
    if (R.Next(4) == 0) { g.Emit(OpCodes.Ldc_I4, 100); g.Emit(OpCodes.Newarr, typeof(byte)); g.Emit(OpCodes.Pop); }
    MethodInfo target = next.gen ? next.m.MakeGenericMethod(R.Next(2) == 0 ? typeof(string) : typeof(int)) : next.m; bool same = next.sig.SequenceEqual(sig) && !next.virt && !virt && !next.gen && !gen && next.slot.SequenceEqual(slot);
    int how = R.Next(8); if (same && R.Next(2) == 0) { g.Emit(OpCodes.Jmp, target); Count("jmp"); return me; }
    if (next.virt) g.Emit(OpCodes.Newobj, next.ctor);
    for (int j = 0; j < next.slot.Length; j++) { int k = next.slot[j] >= 0 ? Array.IndexOf(slot, next.slot[j]) : -1; if (k >= 0) g.Emit(OpCodes.Ldarg, k + b); else Const(g, next.sig[j]); }
    if (next.virt) { bool calli = how == 1; if (calli) { /* ldvirtftn needs the object, use ldftn: the method isn't overridden */ g.Emit(OpCodes.Ldftn, target); if (how != 0) g.Emit(OpCodes.Tailcall); g.EmitCalli(OpCodes.Calli, CallingConventions.Standard | CallingConventions.HasThis, f.ReturnType, next.sig, null); Count("calli instance"); } else { if (how != 0) g.Emit(OpCodes.Tailcall); g.Emit(OpCodes.Callvirt, target); Count(how != 0 ? "tail callvirt" : "callvirt"); } }
    else if (how < 3 && !next.gen) { g.Emit(OpCodes.Ldftn, target); if (how != 0) g.Emit(OpCodes.Tailcall); g.EmitCalli(OpCodes.Calli, CallingConventions.Standard, f.ReturnType, next.sig, null); Count(how != 0 ? "tail calli" : "calli"); }
    else { if (how != 3) g.Emit(OpCodes.Tailcall); g.Emit(OpCodes.Call, target); Count((how != 3 ? "tail call" : "call") + (next.gen ? " generic" : "")); }
    g.Emit(OpCodes.Ret); return me; }
  static void Count(string s) => kinds[s] = kinds.GetValueOrDefault(s) + 1;
  static int Main(string[] a) {
    A = AssemblyLoadContext.Default.LoadFromAssemblyPath(System.IO.Path.GetFullPath(a[0])); int seed = int.Parse(a[1]), rounds = int.Parse(a[2]); R = new Random(seed * 31 + 7);
    Type KA = A.GetType("KA"), KAC = A.GetType("KAC"), KAS = A.GetType("KAS"), Pt = A.GetType("P"), UA = A.GetType("UA"); UA.GetMethod("UseInterpA").Invoke(null, null); Pt.GetField("gcEvery").SetValue(null, 2);
    var ab = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("tail" + seed), seed % 2 == 0 ? AssemblyBuilderAccess.RunAndCollect : AssemblyBuilderAccess.Run); mod = ab.DefineDynamicModule("tail" + seed);
    var up = mod.DefineType("Up", TypeAttributes.Public); var um = up.DefineMethod("UseInterpM", MethodAttributes.Public | MethodAttributes.Static, typeof(void), Type.EmptyTypes); um.SetImplementationFlags(MethodImplAttributes.IL | MethodImplAttributes.NoInlining); um.GetILGenerator().Emit(OpCodes.Ret); up.CreateType().GetMethod("UseInterpM").Invoke(null, null);
    var run = mod.DefineType("Run", TypeAttributes.Public); var names = new List<string>(); var pend = new List<TypeBuilder>();
    for (int i = 0; KA.GetMethod("F" + i) is MethodInfo f; i++) {
      Type[] real = f.GetParameters().Select(p => p.ParameterType).ToArray(); int[] id = Enumerable.Range(0, real.Length).ToArray(); var fin = new M { m = f, sig = real, slot = id }; Type D = A.GetType("D" + i);
      for (int k = 0; KAC.GetMethod($"C{i}_{k}") is MethodInfo c; k++) for (int w = 0; w < 3; w++) {
        M next = fin; int steps = R.Next(0, 4);
        for (int q = 0; q < steps; q++) { var o = id.OrderBy(_ => R.Next()).ToList(); if (R.Next(4) == 0) o = id.ToList(); var sl = o.ToList(); int ex = R.Next(3) == 0 ? R.Next(8, 20) : R.Next(0, 5); if (o.SequenceEqual(id) && R.Next(2) == 0) ex = 0; for (int e = 0; e < ex; e++) sl.Insert(R.Next(sl.Count + 1), -1);
          var sg = sl.Select(x => x >= 0 ? real[x] : Extra[R.Next(Extra.Length)]).ToArray(); next = Make(f, real, sl.ToArray(), sg, next, false); pend.Add((TypeBuilder)next.m.DeclaringType); }
        M first = Make(f, real, id, real, next, true); pend.Add((TypeBuilder)first.m.DeclaringType);
        var rm = run.DefineMethod($"R{i}_{k}_{w}", MethodAttributes.Public | MethodAttributes.Static, typeof(void), new[] { typeof(ulong) }); var g = rm.GetILGenerator();
        foreach (var p in c.GetParameters()) switch (p.Name) { case "s": g.Emit(OpCodes.Ldarg_0); break; case "f_": g.Emit(OpCodes.Ldftn, first.m); break; case "d_": g.Emit(OpCodes.Ldnull); g.Emit(OpCodes.Ldftn, first.m); g.Emit(OpCodes.Newobj, D.GetConstructors()[0]); break;
          case "b_": case "j_": g.Emit(OpCodes.Newobj, KA.GetConstructor(Type.EmptyTypes)); break; case "js_": g.Emit(OpCodes.Ldc_I8, 5L); g.Emit(OpCodes.Newobj, KAS.GetConstructor(new[] { typeof(ulong) })); g.Emit(OpCodes.Box, KAS); break; case "u_": g.Emit(OpCodes.Ldftn, KA.GetMethod("U" + i)); break; default: throw new Exception(p.Name); }
        g.Emit(OpCodes.Call, c); g.Emit(OpCodes.Ret); names.Add(rm.Name); } }
    foreach (var t in pend) t.CreateType(); var rt = run.CreateType(); int bad = 0; var ds = names.Select(n => rt.GetMethod(n).CreateDelegate<Action<ulong>>()).ToArray(); FieldInfo fb = Pt.GetField("bad");
    for (int r = 0; r < rounds; r++) for (int j = 0; j < ds.Length; j++) { int b0 = (int)fb.GetValue(null); try { ds[j]((ulong)(r + 1) * 0x9E3779B97F4A7C15UL + (ulong)j); } catch (Exception e) { if (bad++ < 5) Console.WriteLine("EXC " + names[j] + " " + e); } if ((int)fb.GetValue(null) != b0 && bad++ < 20) Console.WriteLine("in " + names[j]); }
    Console.WriteLine($"checks {Pt.GetField("checks").GetValue(null)} bad {fb.GetValue(null)} exceptions+methods {bad} chains {ds.Length} sum {Pt.GetField("use").GetValue(null):x} {string.Join(", ", kinds.OrderBy(x => x.Key).Select(x => x.Key + " " + x.Value))}"); return bad == 0 ? 100 : 101; }
}
