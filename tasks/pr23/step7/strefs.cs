using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Text;
// Stores of references in arrays with a type check: kinds of indexes, order of evaluation, exceptions, objects that move.
interface IA { int V { get; } } class A : IA { public int v; public A(int v) { this.v = v; } public virtual int V => v; } class B : A { public B(int v) : base(v) { } public override int V => v * 3; } sealed class C : B { public C(int v) : base(v) { } }
class G<T> : IA { public T t; public int V => 9; } struct S : IA { public int x; public int V => x; }
delegate void Act();
static class P {
  const MethodImplOptions N = MethodImplOptions.NoInlining;
  static StringBuilder log = new StringBuilder(); static int cnt; static A[] sa = new A[4]; static int si; static object[] garbage = new object[64];
  static string Sh(object o) => o switch { null => "-", IA i => o.GetType().Name + i.V, string s => s, Array a => a.GetType().Name + a.Length, _ => o.ToString() };
  static string All(Array a) { var b = new StringBuilder(); if (a == null) return "null"; foreach (var o in a) b.Append(Sh(o)).Append(' '); return b.ToString(); }
  static void T(string n, Array a, Act f) { string r = "ok"; try { f(); } catch (Exception e) { r = e.GetType().Name; } Console.WriteLine($"{n}: {r} [{All(a)}] {log}"); log.Clear(); }
  [MethodImpl(N)] static T L<T>(string s, T v) { log.Append(s).Append(';'); return v; }
  [MethodImpl(N)] static A New(int v) { for (int i = 0; i < 3; i++) garbage[(cnt++) & 63] = new byte[100]; return (v & 1) == 0 ? new A(v) : new B(v); }
  [MethodImpl(N)] static A Move(int v) { var r = New(v); GC.Collect(); return r; }
  [MethodImpl(N)] static A Throw(int v) { throw new InvalidOperationException(); }
  [MethodImpl(N)] static A Set(ref int i, int n, A v) { i = n; return v; }
  [MethodImpl(N)] static A SetArr(ref A[] a, A[] n, A v) { a = n; return v; }
  [MethodImpl(N)] static void I4(A[] a, int i, A v) { a[i] = v; }
  [MethodImpl(N)] static void U4(A[] a, uint i, A v) { a[i] = v; }
  [MethodImpl(N)] static void I8(A[] a, long i, A v) { a[i] = v; }
  [MethodImpl(N)] static void U8(A[] a, ulong i, A v) { a[i] = v; }
  [MethodImpl(N)] static void I(A[] a, nint i, A v) { a[i] = v; }
  [MethodImpl(N)] static void U(A[] a, nuint i, A v) { a[i] = v; }
  [MethodImpl(N)] static void I1(A[] a, sbyte i, A v) { a[i] = v; }
  [MethodImpl(N)] static void U1(A[] a, byte i, A v) { a[i] = v; }
  [MethodImpl(N)] static void I2(A[] a, short i, A v) { a[i] = v; }
  [MethodImpl(N)] static void U2(A[] a, char i, A v) { a[i] = v; }
  [MethodImpl(N)] static void L4(A[] a, long i, A v) { a[(int)i] = v; }
  [MethodImpl(N)] static void LU4(A[] a, long i, A v) { a[(uint)i] = v; }
  [MethodImpl(N)] static void LU1(A[] a, long i, A v) { a[(byte)i] = v; }
  [MethodImpl(N)] static void IL(A[] a, int i, A v) { long l = i; a[l] = v; }
  [MethodImpl(N)] static void IUL(A[] a, int i, A v) { ulong l = (uint)i; a[l] = v; }
  [MethodImpl(N)] static void Sum(A[] a, int i, int j, A v) { a[i + j] = v; }
  [MethodImpl(N)] static void SumL(A[] a, int i, long j, A v) { a[i + j] = v; }
  [MethodImpl(N)] static void Mul(A[] a, int i, A v) { a[i * 2 - 1] = v; }
  [MethodImpl(N)] static void R4(A[] a, float i, A v) { a[(int)i] = v; }
  [MethodImpl(N)] static void CO(A[] a, int i, A v) { a[checked((byte)i)] = v; }
  [MethodImpl(N)] static void COL(A[] a, int i, A v) { a[checked((ulong)i)] = v; }
  [MethodImpl(N)] static void K0(A[] a, A v) { a[0] = v; }
  [MethodImpl(N)] static void K3(A[] a, A v) { a[3] = v; }
  [MethodImpl(N)] static void Kmax(A[] a, A v) { a[int.MaxValue] = v; }
  [MethodImpl(N)] static void Km1(A[] a, A v) { int i = -1; a[i] = v; }
  [MethodImpl(N)] static void Kmin(A[] a, A v) { int i = int.MinValue; a[i] = v; }
  [MethodImpl(N)] static void Kl32(A[] a, A v) { a[0x1_0000_0000L] = v; }
  [MethodImpl(N)] static void Kl31(A[] a, A v) { a[0x8000_0001L] = v; }
  [MethodImpl(N)] static void Ku(A[] a, A v) { a[0xffff_ffffu] = v; }
  [MethodImpl(N)] static void Kl2(A[] a, A v) { a[2L] = v; }
  [MethodImpl(N)] static void Klm(A[] a, A v) { a[-4294967295L] = v; }
  [MethodImpl(N)] static void O1(A[] a, int i, A v) { a[i] = Set(ref i, 3, v); }
  [MethodImpl(N)] static void O2(A[] a, int i, A v) { a[i++] = i == 1 ? v : null; a[i] = v; }
  [MethodImpl(N)] static void O3(A[] a, A[] b, int i, A v) { a[i] = SetArr(ref a, b, v); a[i + 1] = v; }
  [MethodImpl(N)] static void O4(int i, A v) { sa[si] = Set(ref si, i, v); sa[si] = v; }
  [MethodImpl(N)] static void O5(A[] a, int i, A v) { L("a", a)[L("i", i)] = L("v", v); }
  [MethodImpl(N)] static void O6(A[] a, int i) { a[i] = Throw(1); }
  [MethodImpl(N)] static void O7(A[] a, int i, int n) { a[i / n] = Move(i); }
  [MethodImpl(N)] static void O8(A[] a, int i) { a[i] = Move(i); a[i - 1] = Move(i + 1); }
  [MethodImpl(N)] static void O9(A[][] a, int i, int j) { a[i][j] = a[j][i]; a[j] = a[i]; }
  [MethodImpl(N)] static int O10(A[] a, int[] x, int i, A v) { int s = 0; a[x[i]] = v; a[s = x[i + 1]] = a[x[i]]; return s; }
  [MethodImpl(N)] static void Obj(object[] a, int i, object v) { a[i] = v; }
  [MethodImpl(N)] static void Box(object[] a, int i, int v) { a[i] = v; a[i + 1] = (long)v; a[i + 2] = new S { x = v }; }
  [MethodImpl(N)] static void Ifc(IA[] a, int i, IA v) { a[i] = v; }
  [MethodImpl(N)] static void Gen<T>(T[] a, int i, T v) { a[i] = v; }
  [MethodImpl(N)] static void Arr(object[][] a, int i, object[] v) { a[i] = v; }
  [MethodImpl(N)] static void Enu(IEnumerable<object>[] a, int i, IEnumerable<object> v) { a[i] = v; }
  [MethodImpl(N)] static void Swap(A[] a, int i, int j) { var t = a[i]; a[i] = a[j]; a[j] = t; }
  [MethodImpl(N)] static void Rot(A[] a, int n) { for (int i = 0; i + 1 < a.Length; i++) { var t = a[i]; a[i] = a[(i + n) % a.Length]; a[(i + n) % a.Length] = t; } }
  [MethodImpl(N)] static int Catch(A[] a, int i, A v) { int s = 0; try { s = 1; a[i] = v; s = 2; a[i + 1] = v; s = 3; } catch (IndexOutOfRangeException) { s += 10; } catch (ArrayTypeMismatchException) { s += 20; } finally { s += 100; } return s; }
  [MethodImpl(N)] static int Down(A[] a, A v) { int n = 0; for (int i = a.Length - 1; i >= 0; i--) { a[i] = v; n += i; } return n; }
  static void Main() { Environment.ExitCode = 100;
    A a = new A(1), b = new B(2); C c = new C(3); A[] M() => new A[4]; A[] z;
    foreach (int i in new[] { 0, 3, 4, -1, int.MinValue, int.MaxValue }) { long l = i;
      foreach (var v in new[] { b, null }) { string s = $"{i} {Sh(v)}";
        z = M(); T("i4 " + s, z, () => I4(z, i, v)); z = M(); T("u4 " + s, z, () => U4(z, (uint)i, v)); z = M(); T("i8 " + s, z, () => I8(z, i, v)); z = M(); T("u8 " + s, z, () => U8(z, (ulong)l, v)); z = M(); T("i " + s, z, () => I(z, i, v)); z = M(); T("u " + s, z, () => U(z, (nuint)l, v));
        z = M(); T("i1 " + s, z, () => I1(z, (sbyte)i, v)); z = M(); T("u1 " + s, z, () => U1(z, (byte)i, v)); z = M(); T("i2 " + s, z, () => I2(z, (short)i, v)); z = M(); T("u2 " + s, z, () => U2(z, (char)i, v));
        foreach (long d in new[] { 0L, 1L << 32, -1L << 32, 1L << 8 }) { z = M(); T($"l4 {d} " + s, z, () => L4(z, l + d, v)); z = M(); T($"lu4 {d} " + s, z, () => LU4(z, l + d, v)); z = M(); T($"lu1 {d} " + s, z, () => LU1(z, l + d, v)); z = M(); T($"i8 {d} " + s, z, () => I8(z, l + d, v)); }
        z = M(); T("il " + s, z, () => IL(z, i, v)); z = M(); T("iul " + s, z, () => IUL(z, i, v)); z = M(); T("sum " + s, z, () => Sum(z, i, 1, v)); z = M(); T("suml " + s, z, () => SumL(z, i, 1, v)); z = M(); T("mul " + s, z, () => Mul(z, i, v)); z = M(); T("co " + s, z, () => CO(z, i, v)); z = M(); T("col " + s, z, () => COL(z, i, v));
      }
      z = new B[4]; T("wrong type " + i, z, () => I4(z, i, a)); T("wrong type u4 " + i, z, () => U4(z, (uint)i, a)); T("right type " + i, z, () => I4(z, i, c)); T("catch " + i, z, () => log.Append(Catch(z, i, b))); T("catch wrong " + i, z, () => log.Append(Catch(z, i, a))); T("null array " + i, null, () => I4(null, i, a)); T("null array null " + i, null, () => I4(null, i, null)); }
    z = M(); T("r4", z, () => R4(z, 2.9f, b));
    foreach (var arr in new[] { new A[4], new B[4], new A[1], null }) { z = arr; string s = (arr == null ? "null" : arr.GetType().Name + arr.Length) + " "; foreach (var v in new[] { a, b, null }) {
        T(s + "k0", z, () => K0(z, v)); T(s + "k3", z, () => K3(z, v)); T(s + "kmax", z, () => Kmax(z, v)); T(s + "km1", z, () => Km1(z, v)); T(s + "kmin", z, () => Kmin(z, v)); T(s + "kl32", z, () => Kl32(z, v)); T(s + "kl31", z, () => Kl31(z, v)); T(s + "ku", z, () => Ku(z, v)); T(s + "kl2", z, () => Kl2(z, v)); T(s + "klm", z, () => Klm(z, v));
        T(s + "o1", z, () => O1(z, 0, v)); T(s + "o2", z, () => O2(z, 0, v)); var y = new B[4]; T(s + "o3", y, () => O3(z, y, 1, v)); T(s + "o5", z, () => O5(z, 5, v)); T(s + "o5b", z, () => O5(z, 0, v)); T(s + "o6", z, () => O6(z, 9)); T(s + "o7", z, () => O7(z, 2, 1)); T(s + "o7z", z, () => O7(z, 2, 0)); T(s + "o8", z, () => O8(z, 1)); T(s + "o10", z, () => log.Append(O10(z, new[] { 1, 3, 9 }, 0, v))); T(s + "o10b", z, () => log.Append(O10(z, new[] { 1, 3, 9 }, 1, v))); T(s + "down", z, () => log.Append(Down(z, v))); } }
    si = 1; T("o4", sa, () => O4(2, b)); si = 1; T("o4b", sa, () => O4(7, a)); sa = new B[4]; si = 1; T("o4c", sa, () => O4(2, a));
    var jj = new A[][] { new A[] { a, b }, new B[] { c, null } }; T("o9", jj[0], () => O9(jj, 0, 1)); jj = new A[][] { new A[] { a, a }, new B[] { c, null } }; T("o9b", jj[1], () => O9(jj, 1, 0));
    var o = new object[4]; T("obj", o, () => { Obj(o, 0, 5); Obj(o, 1, "x"); Obj(o, 2, a); Obj(o, 3, o); }); object[] so = new string[2]; T("objs", so, () => { Obj(so, 0, "y"); Obj(so, 1, null); Obj(so, 1, 5); }); T("box", o, () => Box(o, 1, 7)); T("box2", o, () => Box(o, 2, 7));
    object[] io = new IA[3]; T("io", io, () => { Obj(io, 0, new S { x = 4 }); Obj(io, 1, new G<string>()); Obj(io, 2, "no"); }); var ia = new IA[3]; T("ifc", ia, () => { Ifc(ia, 0, a); Ifc(ia, 1, new S { x = 5 }); Ifc(ia, 2, new G<int>()); }); IA[] ib = new A[2]; T("ifcb", ib, () => { Ifc(ib, 0, b); Ifc(ib, 1, new G<int>()); });
    T("gen", o, () => { Gen<object>(o, 0, "g"); Gen<object>(so, 0, 4); }); z = new B[3]; T("gen2", z, () => { Gen<A>(z, 0, c); Gen<A>(z, 1, a); }); var li = new List<A>[2]; T("gen3", li, () => Gen(li, 1, new List<A>()));
    var aa = new object[3][]; T("arr", aa, () => { Arr(aa, 0, new string[2]); Arr(aa, 1, new A[3]); Arr(aa, 2, aa); }); object[][] ab = new string[2][]; T("arrb", ab, () => { Arr(ab, 0, new string[2]); Arr(ab, 1, new object[3]); });
    var en = new IEnumerable<object>[3]; T("enu", en, () => { Enu(en, 0, new List<object>()); Enu(en, 1, new List<string>()); Enu(en, 2, new string[1]); }); IEnumerable<object>[] eb = new IEnumerable<string>[3]; T("enub", eb, () => { Enu(eb, 0, new List<string>()); Enu(eb, 1, new string[4]); Enu(eb, 2, new List<object>()); });
    z = new A[7]; for (int i = 0; i < 7; i++) z[i] = New(i); T("swap", z, () => { Swap(z, 0, 6); Swap(z, 2, 3); Swap(z, 4, 4); Rot(z, 3); }); T("swap out", z, () => Swap(z, 0, 7));
    int h = 0; var big = new A[200]; for (int r = 0; r < 40; r++) { for (int i = 0; i < big.Length; i++) I4(big, i, New(i + r)); Rot(big, r + 1); foreach (var x in big) h = h * 31 + x.V; } Console.WriteLine(h);
  } }
