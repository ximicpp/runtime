using System; using System.Reflection; using System.Reflection.Emit; using System.Runtime.CompilerServices;
public struct B3 { public long a, b, c; }
public struct R3 { public object o; public long b, c; }
public class P {
 static void Def(TypeBuilder t, string n, Type s, bool tail) {
  var a = t.DefineMethod(n + "A", MethodAttributes.Public | MethodAttributes.Static, s, new[] { typeof(int), typeof(long) }); var b = t.DefineMethod(n + "B", MethodAttributes.Public | MethodAttributes.Static, s, new[] { typeof(int), typeof(long) });
  foreach (var (m, o) in new[] { (a, b), (b, a) }) { m.SetImplementationFlags(MethodImplAttributes.NoInlining); var g = m.GetILGenerator(); var e = g.DefineLabel(); g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Brfalse, e); g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Ldc_I4_1); g.Emit(OpCodes.Sub); g.Emit(OpCodes.Ldarg_1); g.Emit(OpCodes.Ldc_I4_3); g.Emit(OpCodes.Conv_I8); g.Emit(OpCodes.Add); if (tail) g.Emit(OpCodes.Tailcall); g.Emit(OpCodes.Call, o); g.Emit(OpCodes.Ret);
   g.MarkLabel(e); var l = g.DeclareLocal(s); g.Emit(OpCodes.Ldloca, l); g.Emit(OpCodes.Ldarg_1); g.Emit(OpCodes.Stfld, s.GetField("b")); g.Emit(OpCodes.Ldloc, l); g.Emit(OpCodes.Ret); } }
 static int Main(string[] args) { int depth = args.Length > 0 ? int.Parse(args[0]) : 3000000;
  var ab = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("tcd"), AssemblyBuilderAccess.Run); var t = ab.DefineDynamicModule("m").DefineType("T", TypeAttributes.Public);
  Def(t, "b", typeof(B3), true); Def(t, "r", typeof(R3), true); Def(t, "n", typeof(B3), false); var c = t.CreateType();
  Console.WriteLine(((B3)c.GetMethod("nA").Invoke(null, new object[] { 1000, 1L })).b); Console.WriteLine(((B3)c.GetMethod("bA").Invoke(null, new object[] { depth, 1L })).b); Console.WriteLine(((R3)c.GetMethod("rA").Invoke(null, new object[] { depth, 1L })).b); return 100; } }
