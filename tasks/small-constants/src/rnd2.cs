// rnd2.dll SEED N: rnd.cs + rem, div, shifts by constants, mul, sub, neg, not, and constants that reach a small store through an int local and %
// random methods with small arguments, struct fields and locals that are stored without conv.
// Every method is also evaluated by a small interpreter in this file, so no second JIT is needed as reference.
using System; using System.Collections.Generic; using System.Reflection; using System.Reflection.Emit; using System.Runtime.CompilerServices;
public struct S4 { public byte a; public sbyte b; public short c; public ushort d; }
abstract class St { }
class Set : St { public int v; public Ex e; }
class If : St { public Ex c; public List<St> t = new(), f = new(); }
class Loop : St { public int ctr, n; public List<St> b = new(); }
class Sink : St { public int v; }
class Copy : St { public bool back; }
class Ex { public int op, v, k; public Ex l, r; } // op 0 const, 1 var, 2 binary (k = operator), 3 conv (k = type)
public static class P {
  static long h; [MethodImpl(MethodImplOptions.NoInlining)] public static void H(int x) { h = h * 31 + x; }
  static readonly Type[] T = { typeof(byte), typeof(sbyte), typeof(short), typeof(ushort), typeof(bool), typeof(char) };
  static int Tr(int t, int v) => t switch { 0 or 4 => (byte)v, 1 => (sbyte)v, 2 => (short)v, 3 or 5 => (ushort)v, _ => v };
  // variables: 0..5 small arguments, 6..7 int arguments, 8..11 fields of s, 12..15 fields of u, 16..19 small locals
  static int Ty(int v) => v < 6 ? v : v < 8 ? 9 : v < 16 ? (v - 8) % 4 : v - 16;
  static Random r; static int loops;
  static int Const() => r.Next(8) switch { 0 => 0, 1 => 1, 2 => 256 * r.Next(-3, 4) + r.Next(2), 3 => 65536 * r.Next(-3, 4) + r.Next(2), 4 => r.Next(-3, 300), 5 => new[] { 127, 128, 255, 32767, 32768, 65535, -1, -128, -129, -32768, -32769 }[r.Next(11)], 6 => 257, _ => 65536 * r.Next(3) + 256 * r.Next(3) + r.Next(3) };
  static int Var() => r.Next(20);
  static Ex E(int d) { int q = r.Next(100); if (d == 0 || q < 35) return new Ex { op = 0, k = Const() }; if (q < 65) return new Ex { op = 1, v = Var() };
    if (q < 73) return new Ex { op = 4, k = r.Next(8), v = r.Next(3) == 0 ? r.Next(1, 32) : new[] { 3, 7, 10, 100, 256, 1000, 4096, 65536, 100000 }[r.Next(9)], l = E(d - 1) };
    if (q < 80) return new Ex { op = 3, k = r.Next(4), l = E(d - 1) }; return new Ex { op = 2, k = r.Next(8) == 0 ? 9 + r.Next(2) : r.Next(9), l = E(d - 1), r = E(d - 1) }; }
  static Ex Cond() => r.Next(3) == 0 ? new Ex { op = 2, k = 3, l = new Ex { op = 1, v = 6 + r.Next(2) }, r = new Ex { op = 0, k = 1 << r.Next(4) } }
    : new Ex { op = 2, k = 4 + r.Next(5), l = new Ex { op = 1, v = Var() }, r = r.Next(3) > 0 ? new Ex { op = 0, k = r.Next(3) } : E(1) };
  static List<St> B(int d) { var l = new List<St>(); int n = 1 + r.Next(5); for (int i = 0; i < n; i++) { int q = r.Next(100);
      if (d > 0 && q < 22) l.Add(new If { c = Cond(), t = B(d - 1), f = r.Next(3) > 0 ? B(d - 1) : new() });
      else if (d > 0 && q < 27 && loops < 3) l.Add(new Loop { ctr = loops++, n = 1 + r.Next(3), b = B(d - 1) });
      else if (q < 30) { int n1 = 6 + r.Next(2), c = new[] { 1000, 100000, 300, 512, 70000 }[r.Next(5)]; l.Add(new Set { v = n1, e = new Ex { op = 0, k = c * r.Next(4) + 256 * r.Next(3) + 65536 * r.Next(2) + r.Next(3) } });
        l.Add(new Set { v = Var(), e = new Ex { op = 4, k = r.Next(2), v = c, l = new Ex { op = 2, k = 0, l = new Ex { op = 1, v = n1 }, r = new Ex { op = 0, k = r.Next(3) } } } }); }
      else if (q < 36) { int v = Var(), k = r.Next(2), w = Ty(v) is 0 or 1 or 4 ? 256 : 65536; l.Add(new Set { v = v, e = new Ex { op = 0, k = k + w * r.Next(-2, 3) } }); for (int z = r.Next(8); z > 0; z--) l.Add(new Sink { v = r.Next(2) == 0 ? v : Var() }); l.Add(new Set { v = v, e = new Ex { op = 0, k = k + w * r.Next(0, 2) } }); }
      else if (q < 40) l.Add(new Sink { v = Var() }); else if (q < 45) l.Add(new Copy { back = r.Next(2) == 0 });
      else l.Add(new Set { v = Var(), e = r.Next(2) == 0 ? new Ex { op = 0, k = Const() } : E(2) }); } return l; }
  static int Ev(Ex e, int[] v) { if (e.op == 0) return e.k; if (e.op == 1) return v[e.v]; int a = Ev(e.l, v); if (e.op == 3) return Tr(e.k, a); if (e.op == 4) return e.k switch { 0 => a % e.v, 1 => (int)((uint)a % (uint)e.v), 2 => a / e.v, 3 => (int)((uint)a / (uint)e.v), 4 => a << (e.v & 31), 5 => a >> (e.v & 31), 6 => -a, _ => ~a }; int b = Ev(e.r, v);
    return e.k switch { 0 => a + b, 1 => a ^ b, 2 => a | b, 3 => a & b, 4 => a == b ? 1 : 0, 5 => a != b ? 1 : 0, 6 => a < b ? 1 : 0, 7 => a > b ? 1 : 0, 9 => a * b, 10 => a - b, _ => (uint)a < (uint)b ? 1 : 0 }; }
  static void Do(List<St> l, int[] v) { foreach (var s in l) switch (s) {
      case Set x: v[x.v] = Tr(Ty(x.v), Ev(x.e, v)); break; case If x: Do(Ev(x.c, v) != 0 ? x.t : x.f, v); break;
      case Loop x: for (int i = 0; i < x.n; i++) Do(x.b, v); break; case Sink x: H(v[x.v]); break;
      case Copy x: for (int i = 0; i < 4; i++) if (x.back) v[8 + i] = v[12 + i]; else v[12 + i] = v[8 + i]; break; } }
  static ILGenerator g; static LocalBuilder[] L; static LocalBuilder S, U; static LocalBuilder[] C;
  static readonly FieldInfo[] F = { typeof(S4).GetField("a"), typeof(S4).GetField("b"), typeof(S4).GetField("c"), typeof(S4).GetField("d") };
  static void Ld(int v) { if (v < 8) g.Emit(OpCodes.Ldarg, (short)v); else if (v < 16) { g.Emit(OpCodes.Ldloca, v < 12 ? S : U); g.Emit(OpCodes.Ldfld, F[(v - 8) % 4]); } else g.Emit(OpCodes.Ldloc, L[v - 16]); }
  static void Em(Ex e) { if (e.op == 0) g.Emit(OpCodes.Ldc_I4, e.k); else if (e.op == 1) Ld(e.v); else if (e.op == 3) { Em(e.l); g.Emit(new[] { OpCodes.Conv_U1, OpCodes.Conv_I1, OpCodes.Conv_I2, OpCodes.Conv_U2 }[e.k]); }
    else if (e.op == 4) { Em(e.l); if (e.k < 6) g.Emit(OpCodes.Ldc_I4, e.k < 4 ? e.v : e.v & 31); g.Emit(new[] { OpCodes.Rem, OpCodes.Rem_Un, OpCodes.Div, OpCodes.Div_Un, OpCodes.Shl, OpCodes.Shr, OpCodes.Neg, OpCodes.Not }[e.k]); }
    else { Em(e.l); Em(e.r); switch (e.k) { case 0: g.Emit(OpCodes.Add); break; case 1: g.Emit(OpCodes.Xor); break; case 2: g.Emit(OpCodes.Or); break; case 3: g.Emit(OpCodes.And); break; case 4: g.Emit(OpCodes.Ceq); break;
        case 5: g.Emit(OpCodes.Ceq); g.Emit(OpCodes.Ldc_I4_0); g.Emit(OpCodes.Ceq); break; case 6: g.Emit(OpCodes.Clt); break; case 7: g.Emit(OpCodes.Cgt); break; case 9: g.Emit(OpCodes.Mul); break; case 10: g.Emit(OpCodes.Sub); break; default: g.Emit(OpCodes.Clt_Un); break; } } }
  static void Em(List<St> l) { foreach (var s in l) switch (s) {
      case Set x: if (x.v >= 8 && x.v < 16) { g.Emit(OpCodes.Ldloca, x.v < 12 ? S : U); Em(x.e); g.Emit(OpCodes.Stfld, F[(x.v - 8) % 4]); } else { Em(x.e); if (x.v < 8) g.Emit(OpCodes.Starg, (short)x.v); else g.Emit(OpCodes.Stloc, L[x.v - 16]); } break;
      case If x: { var a = g.DefineLabel(); var z = g.DefineLabel(); Em(x.c); g.Emit(OpCodes.Brfalse, a); Em(x.t); g.Emit(OpCodes.Br, z); g.MarkLabel(a); Em(x.f); g.MarkLabel(z); break; }
      case Loop x: { var top = g.DefineLabel(); g.Emit(OpCodes.Ldc_I4_0); g.Emit(OpCodes.Stloc, C[x.ctr]); g.MarkLabel(top); Em(x.b); g.Emit(OpCodes.Ldloc, C[x.ctr]); g.Emit(OpCodes.Ldc_I4_1); g.Emit(OpCodes.Add); g.Emit(OpCodes.Dup); g.Emit(OpCodes.Stloc, C[x.ctr]); g.Emit(OpCodes.Ldc_I4, x.n); g.Emit(OpCodes.Blt, top); break; }
      case Sink x: Ld(x.v); g.Emit(OpCodes.Call, typeof(P).GetMethod("H")); break;
      case Copy x: g.Emit(OpCodes.Ldloc, x.back ? U : S); g.Emit(OpCodes.Stloc, x.back ? S : U); break; } }
  delegate void D(byte a, sbyte b, short c, ushort d, bool e, char f, int x, int y);
  static string Show(Ex e) => e.op == 0 ? e.k.ToString() : e.op == 1 ? Nm(e.v) : e.op == 3 ? $"{T[e.k].Name}({Show(e.l)})" : $"({Show(e.l)} {new[] { "+", "^", "|", "&", "==", "!=", "<", ">", "<u" }[e.k]} {Show(e.r)})";
  static string Nm(int v) => v < 6 ? "arg" + v + ":" + T[v].Name : v < 8 ? "int" + (v - 6) : v < 12 ? "s." + F[v - 8].Name : v < 16 ? "u." + F[v - 12].Name : "loc" + (v - 16) + ":" + T[v - 16].Name;
  static void Show(List<St> l, string p) { foreach (var s in l) switch (s) { case Set x: Console.WriteLine($"{p}{Nm(x.v)} = {Show(x.e)}"); break; case Sink x: Console.WriteLine($"{p}H({Nm(x.v)})"); break; case Copy x: Console.WriteLine(p + (x.back ? "s = u" : "u = s")); break;
      case If x: Console.WriteLine($"{p}if {Show(x.c)}"); Show(x.t, p + "  "); if (x.f.Count > 0) { Console.WriteLine(p + "else"); Show(x.f, p + "  "); } break; case Loop x: Console.WriteLine($"{p}loop {x.n}"); Show(x.b, p + "  "); break; } }
  static bool Wrong(List<St> body, int[] v0) { D f = Make(body, "R"); int[] v = (int[])v0.Clone(); h = 17; f((byte)v[0], (sbyte)v[1], (short)v[2], (ushort)v[3], v[4] != 0, (char)v[5], v[6], v[7]); long got = h; h = 17; Do(body, v); return h != got; }
  static D Make(List<St> body, string name) { var m = new DynamicMethod(name, typeof(void), new[] { T[0], T[1], T[2], T[3], T[4], T[5], typeof(int), typeof(int) }, typeof(P).Module, true); g = m.GetILGenerator(); m.InitLocals = true;
      S = g.DeclareLocal(typeof(S4)); U = g.DeclareLocal(typeof(S4)); L = new LocalBuilder[4]; for (int k = 0; k < 4; k++) L[k] = g.DeclareLocal(T[k]); C = new LocalBuilder[3]; for (int k = 0; k < 3; k++) C[k] = g.DeclareLocal(typeof(int));
      Em(body); g.Emit(OpCodes.Ret); return (D)m.CreateDelegate(typeof(D)); }
  static bool Shrink(List<St> l, Func<bool> bad) { bool any = false; for (int i = l.Count - 1; i >= 0; i--) { var s = l[i]; l.RemoveAt(i); if (bad()) { any = true; continue; }
        if (s is If q) { l.InsertRange(i, q.t); if (bad()) { any = true; continue; } l.RemoveRange(i, q.t.Count); l.InsertRange(i, q.f); if (bad()) { any = true; continue; } l.RemoveRange(i, q.f.Count); }
        if (s is Loop o) { l.InsertRange(i, o.b); if (bad()) { any = true; continue; } l.RemoveRange(i, o.b.Count); }
        l.Insert(i, s); if (s is If x) { any |= Shrink(x.t, bad); any |= Shrink(x.f, bad); } if (s is Loop y) any |= Shrink(y.b, bad);
        if (s is Set z && z.e.op > 1) { var e = z.e; foreach (var c in new[] { e.l, e.r }) if (c != null) { z.e = c; if (bad()) { any = true; break; } z.e = e; } } } return any; }
  static int Main(string[] args) { int seed = int.Parse(args[0]), n = int.Parse(args[1]), bad = 0, calls = 0;
    for (int i = 0; i < n; i++) { r = new Random(seed * 100003 + i); loops = 0; var body = B(3); for (int k = 0; k < 6; k++) body.Add(new Sink { v = Var() });
      var m = new DynamicMethod("M" + i, typeof(void), new[] { T[0], T[1], T[2], T[3], T[4], T[5], typeof(int), typeof(int) }, typeof(P).Module, true); g = m.GetILGenerator(); m.InitLocals = true;
      S = g.DeclareLocal(typeof(S4)); U = g.DeclareLocal(typeof(S4)); L = new LocalBuilder[4]; for (int k = 0; k < 4; k++) L[k] = g.DeclareLocal(T[k]); C = new LocalBuilder[3]; for (int k = 0; k < 3; k++) C[k] = g.DeclareLocal(typeof(int));
      Em(body); g.Emit(OpCodes.Ret); var f = (D)m.CreateDelegate(typeof(D));
      for (int c = 0; c < 8; c++) { int x = r.Next(16), y = r.Next(-70000, 70000); int[] v = new int[20]; for (int k = 0; k < 6; k++) v[k] = Tr(k, r.Next(3) == 0 ? r.Next(2) : r.Next()); v[4] &= 1; v[6] = x; v[7] = y;
        int[] keep = (int[])v.Clone(); h = 17; f((byte)v[0], (sbyte)v[1], (short)v[2], (ushort)v[3], v[4] != 0, (char)v[5], x, y); long got = h; h = 17; Do(body, v); calls++;
        if (h != got) { bad++; if (bad <= 5) Console.WriteLine($"WRONG seed {seed} method {i} call {c}"); if (args.Length > 2) { var v0 = keep; while (Shrink(body, () => Wrong(body, v0))) ; Console.WriteLine("arguments " + string.Join(" ", v0[..8])); Show(body, "  "); } break; } } }
    Console.WriteLine($"seed {seed}: {n} methods, {calls} calls, {bad} methods wrong"); return bad == 0 ? 100 : 1; } }
