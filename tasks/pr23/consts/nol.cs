using System; using System.Reflection.Emit; using System.Runtime.CompilerServices;
public static class P {
  [MethodImpl(MethodImplOptions.NoInlining)] public static void Nop() {}
  static Func<byte,bool,int> Make(int a, int b, Type t) {
    var d = new DynamicMethod("F", typeof(int), new[]{ t, typeof(bool) }, typeof(P).Module, true); var g = d.GetILGenerator();
    var one = g.DefineLabel(); var join = g.DefineLabel(); var nop = typeof(P).GetMethod("Nop");
    g.Emit(OpCodes.Ldarg_1); g.Emit(OpCodes.Brtrue, one); g.Emit(OpCodes.Call, nop); g.Emit(OpCodes.Ldc_I4, a); g.Emit(OpCodes.Starg_S, (byte)0); g.Emit(OpCodes.Br, join);
    g.MarkLabel(one); g.Emit(OpCodes.Ldc_I4, b); g.Emit(OpCodes.Starg_S, (byte)0);
    g.MarkLabel(join); g.Emit(OpCodes.Call, nop); g.Emit(OpCodes.Call, nop); g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Ret);
    return (Func<byte,bool,int>)d.CreateDelegate(typeof(Func<byte,bool,int>)); }
  static int Main() { int bad = 0;
    foreach (var (a,b) in new[]{ (256,257), (257,256), (0,257), (256,1), (511,257), (300,257), (1000,2000) }) { var f = Make(a,b,typeof(byte));
      int x = f(5,false), y = f(5,true); bool ok = x == (byte)a && y == (byte)b; if (!ok) bad++; Console.WriteLine($"{a} {b}: {x} {y} {(ok?"ok":"WRONG")}"); }
    return bad==0?100:1; } }
