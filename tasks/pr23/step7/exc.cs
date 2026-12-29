using System; using System.Runtime.CompilerServices;
// The exceptions of an array access must not get lost when its value isn't needed: same value elsewhere (CSE), constant result, dead store, unused value.
struct S2 { public int a, b; } struct S1 { public int a; } class B { public int v; } class D : B { }
static class P { const MethodImplOptions NI = MethodImplOptions.NoInlining; static int Log; static T Tr<T>(T v, int k) { Log = Log * 7 + k; return v; }
  [MethodImpl(NI)] static int Sub(int[] a, int i, int x, int y) { int p = x * y + x; int q = (x * y + x) + (a[i] - a[i]); return p + q; }
  [MethodImpl(NI)] static int Sub2(int[] a, int i, int x, int y) { int p = x * y + x; int q = (a[i] - a[i]) + (x * y + x); return p * q; }
  [MethodImpl(NI)] static int Xor(int[] a, int i, int x, int y) { int p = (x ^ y) * 3; int q = ((x ^ y) * 3) ^ (a[i] ^ a[i]); return p + q; }
  [MethodImpl(NI)] static int And(byte[] a, int i, int x, int y) { int p = (x + y) * 3; int q = ((x + y) * 3) + (a[i] & 0); return p + q; }
  [MethodImpl(NI)] static int Eq(long[] a, int i, int x, int y) { int p = (x + y) * 5; int q = ((x + y) * 5) + (a[i] == a[i] ? 1 : 0); return p + q; }
  [MethodImpl(NI)] static int Mul(short[] a, int i, int x, int y) { int p = (x + y) * 5; int q = ((x + y) * 5) + a[i] * 0; return p + q; }
  [MethodImpl(NI)] static int Two(int[] a, int[] b, int i, int x) { int p = a[i] + x; int q = a[i] + x + (b[i] - b[i]); return p + q; }
  [MethodImpl(NI)] static int TwoI(int[] a, int i, int j, int x) { int p = a[i] + x; int q = a[i] + x + (a[j] - a[j]); return p + q; }
  [MethodImpl(NI)] static int Shr(uint[] a, int i, int x, int y) { int p = (x - y) * 9; int q = (x - y) * 9 + (int)((ulong)a[i] >> 32); return p + q; }
  [MethodImpl(NI)] static int Fld(S2[] a, int i, int x, int y) { int p = (x - y) * 9; int q = (x - y) * 9 + (a[i].b - a[i].b); return p + q; }
  [MethodImpl(NI)] static int Ref(int[] a, int i, int x, int y) { int p = (x - y) * 9; ref int r = ref a[i]; int q = (x - y) * 9 + (Unsafe.AreSame(ref r, ref r) ? 0 : 5); return p + q; }
  [MethodImpl(NI)] static bool RefNull(int[] a, int i) { ref int r = ref a[i]; return Unsafe.IsNullRef(ref r); }
  [MethodImpl(NI)] static void Dead(int[] a, int i) { int t = a[i]; }
  [MethodImpl(NI)] static int DeadLocal(int[] a, int i, int x) { int t = a[i]; t = x; return t; }
  [MethodImpl(NI)] static int DeadField(S2[] a, int i, int x) { S2 t = a[i]; t.a = x; return t.a; }
  [MethodImpl(NI)] static int DeadStore(int[] a, int i, int x) { a[i] = x; a[i] = 5; return x; }
  [MethodImpl(NI)] static int Self(int[] a, int i) { a[i] = a[i]; return 3; }
  [MethodImpl(NI)] static int LoopInv(int[] a, int i, int n) { int s = 0; for (int k = 0; k < n; k++) { Log = Log * 3 + 1; s += a[i]; } return s; }
  [MethodImpl(NI)] static int LoopDead(int[] a, int i, int n) { int s = 0; for (int k = 0; k < n; k++) { Log = Log * 3 + 1; s += a[i] - a[i]; } return s; }
  [MethodImpl(NI)] static int LoopFld(S2[] a, int i, int n) { int s = 0; for (int k = 0; k < n; k++) { s += a[i].a + a[i].b; Log = Log * 3 + 1; } return s; }
  [MethodImpl(NI)] static int LoopStore(int[] a, int[] b, int i, int n) { for (int k = 0; k < n; k++) { a[k] = b[i]; Log++; } return a[0]; }
  [MethodImpl(NI)] static int LoopStoreRef(object[] a, object o, int n) { for (int k = 0; k < n; k++) { Log++; a[k] = o; } return 1; }
  [MethodImpl(NI)] static int Order(int[] a, int i, int[] b, int j) { a[Tr(i, 1)] = b[Tr(j, 2)]; return 1; }
  [MethodImpl(NI)] static int OrderDiv(int[] a, int i, int x, int y) { a[i] = x / y; return 1; }
  [MethodImpl(NI)] static int OrderAdd(int[] a, int i, int x, int y) => a[i] + x / y;
  [MethodImpl(NI)] static int OrderAdd2(int[] a, int i, int x, int y) => x / y + a[i];
  [MethodImpl(NI)] static int OrderObj(object[] a, int i, B b) { a[i] = b.v; return 1; }
  [MethodImpl(NI)] static int StB(B[] a, int i, B b) { a[i] = b; return a[i] == b ? 1 : 2; }
  [MethodImpl(NI)] static int StBn(B[] a, int i) { a[i] = null; return 1; }
  [MethodImpl(NI)] static int StO(object[] a, int i, object b) { a[i] = b; return a[i] == b ? 1 : 2; }
  [MethodImpl(NI)] static int StOl(object[] a, long i, object b) { a[i] = b; return a[i] == b ? 1 : 2; }
  [MethodImpl(NI)] static int StOu(object[] a, uint i, object b) { a[i] = b; return a[i] == b ? 1 : 2; }
  [MethodImpl(NI)] static int StOc(object[] a, object b) { a[2] = b; return a[2] == b ? 1 : 2; }
  [MethodImpl(NI)] static int StOneg(object[] a, object b) { a[^1] = b; a[-1 + a.Length - a.Length] = b; return 1; }
  [MethodImpl(NI)] static int StOb(object[] a, byte i, sbyte j, object b) { a[i] = b; a[j] = b; return 1; }
  [MethodImpl(NI)] static int StCall(object[] a, int i) { a[Tr(i, 3)] = Tr<object>(new D(), 4); return a[i] is D ? 1 : 2; }
  [MethodImpl(NI)] static int StNest(object[][] a, int i, int j, object b) { a[i][j] = b; return 1; }
  [MethodImpl(NI)] static int StTry(object[] a, int i, object b) { int r = 0; try { r = 1; a[i] = b; r = 2; } catch (ArrayTypeMismatchException) { return r + 10; } catch (IndexOutOfRangeException) { return r + 20; } catch (NullReferenceException) { return r + 30; } return r; }
  [MethodImpl(NI)] static int StTwice(object[] a, int i, object b, object c) { a[i] = b; a[i] = c; return a[i] == c ? 1 : 2; }
  [MethodImpl(NI)] static int LdaB(B[] a, int i) { ref B r = ref a[i]; r = null; return 1; }
  [MethodImpl(NI)] static int StLen(object[] a, int i, object b) { a[i] = b; return a.Length + (i < a.Length ? 1 : 0); }
  static void T(string n, Func<int> f) { string s; Log = 0; try { s = f().ToString(); } catch (Exception e) { s = e.GetType().Name; } Console.WriteLine(n + " " + s + " " + Log); }
  static void Main() { Environment.ExitCode = 100; int[][] ias = { null, new int[0], new int[] { 7, 8, 9 } }; int[] idx = { 0, 2, 3, -1, int.MaxValue, int.MinValue };
    for (int q = 0; q < 3; q++) foreach (int i in idx) { int[] a = ias[q]; string t = " " + q + " " + i; byte[] by = q == 0 ? null : new byte[q == 1 ? 0 : 3]; long[] lo = q == 0 ? null : new long[q == 1 ? 0 : 3]; short[] sh = q == 0 ? null : new short[q == 1 ? 0 : 3]; uint[] ui = q == 0 ? null : new uint[q == 1 ? 0 : 3]; S2[] s2 = q == 0 ? null : new S2[q == 1 ? 0 : 3]; int[] ok = { 1, 2, 3 };
      T("Sub" + t, () => Sub(a, i, 3, 4)); T("Sub2" + t, () => Sub2(a, i, 3, 4)); T("Xor" + t, () => Xor(a, i, 3, 4)); T("And" + t, () => And(by, i, 3, 4)); T("Eq" + t, () => Eq(lo, i, 3, 4)); T("Mul" + t, () => Mul(sh, i, 3, 4)); T("Two" + t, () => Two(ok, a, i, 4)); T("Two2" + t, () => Two(ok, a, 1, 4)); T("TwoI" + t, () => TwoI(ok, 1, i, 4)); T("Shr" + t, () => Shr(ui, i, 3, 4)); T("Fld" + t, () => Fld(s2, i, 3, 4)); T("Ref" + t, () => Ref(a, i, 3, 4)); T("RefNull" + t, () => RefNull(a, i) ? 1 : 0);
      T("Dead" + t, () => { Dead(a, i); return 1; }); T("DeadLocal" + t, () => DeadLocal(a, i, 5)); T("DeadField" + t, () => DeadField(s2, i, 5)); T("DeadStore" + t, () => DeadStore(a, i, 5)); T("Self" + t, () => Self(a, i));
      foreach (int n in new[] { 0, 1, 3 }) { T("LoopInv" + t + " " + n, () => LoopInv(a, i, n)); T("LoopDead" + t + " " + n, () => LoopDead(a, i, n)); T("LoopFld" + t + " " + n, () => LoopFld(s2, i, n)); T("LoopStore" + t + " " + n, () => LoopStore(ok, a, i, n)); T("LoopStore2" + t + " " + n, () => LoopStore(a, ok, 1, n)); }
      T("Order" + t, () => Order(a, i, ok, 1)); T("Order2" + t, () => Order(ok, 1, a, i)); T("Order3" + t, () => Order(a, i, a, i)); T("Order4" + t, () => Order(null, i, a, i)); foreach (int y in new[] { 0, 1 }) { T("OrderDiv" + t + y, () => OrderDiv(a, i, 5, y)); T("OrderAdd" + t + y, () => OrderAdd(a, i, 5, y)); T("OrderAdd2" + t + y, () => OrderAdd2(a, i, 5, y)); } }
    Array[] rs = { null, new object[3], new string[3], new B[3], new D[3], new object[0], new IComparable[3], new Delegate[3], new int[3][] }; object[] vs = { null, new object(), "s", new B(), new D(), 5, new int[1], (Action)Main };
    for (int r = 0; r < rs.Length; r++) for (int v = 0; v < vs.Length; v++) foreach (int i in idx) { object[] a = (object[])(object)rs[r]; object o = vs[v]; string t = $" {r} {v} {i}"; T("StO" + t, () => StO(a, i, o)); T("StOl" + t, () => StOl(a, i, o)); T("StOu" + t, () => StOu(a, (uint)i, o)); T("StTry" + t, () => StTry(a, i, o)); T("StTwice" + t, () => StTwice(a, i, null, o)); T("StTwice2" + t, () => StTwice(a, i, o, null)); T("StLen" + t, () => StLen(a, i, o)); T("StNest" + t, () => StNest(new object[][] { a }, 0, i, o)); if (v == 3) T("OrderObj" + t, () => OrderObj(a, i, null)); if (v == 0) { T("StCall" + t, () => StCall(a, i)); T("OrderObj" + t, () => OrderObj(a, i, new B())); }
      if (i == 2) { T("StOc" + t, () => StOc(a, o)); T("StOneg" + t, () => StOneg(a, o)); T("StOb" + t, () => StOb(a, 1, -1, o)); T("LoopStoreRef" + t, () => LoopStoreRef(a, o, 3)); T("LoopStoreRef0" + t, () => LoopStoreRef(a, o, 0)); T("LoopStoreRef9" + t, () => LoopStoreRef(a, o, 9)); }
      if (a is null || a is B[]) { B[] ba = (B[])a; T("StBn" + t, () => StBn(ba, i)); T("LdaB" + t, () => LdaB(ba, i)); if (o is null || o is B) T("StB" + t, () => StB(ba, i, (B)o)); } } } }
