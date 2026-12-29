using System; using System.Runtime.CompilerServices;
struct S8 { public int A, B; } struct S16 { public int A, B, C, D; }
static class T {
  const MethodImplOptions N = MethodImplOptions.NoInlining;
  // two element types over one array: the address must not be shared
  [MethodImpl(N)] static int TwoSizes(byte[] b, int i) => b[i] + Unsafe.As<int[]>(b)[i];
  [MethodImpl(N)] static int TwoRefs(byte[] b, int i) { ref byte p = ref b[i]; ref int q = ref Unsafe.As<int[]>(b)[i]; return p + q; }
  [MethodImpl(N)] static int TwoStructs(S16[] b, int i) => b[i].B + Unsafe.As<S8[]>(b)[i].B;
  [MethodImpl(N)] static int TwoWrites(byte[] b, int i) { b[i] = 1; Unsafe.As<int[]>(b)[i] = 0x01020304; return b[i]; }
  // exceptions must stay
  [MethodImpl(N)] static int And0(int[] a, int i) => a[i] & 0;
  [MethodImpl(N)] static int Sub(int[] a, int i) { int x = a[i]; return x - a[i]; }
  [MethodImpl(N)] static void Dead(int[] a, int i) { a[i] = 1; a[i] = 2; }
  [MethodImpl(N)] static int Order(int[] a, int i, int[] c) { int r = c[0]; try { r = 5; r += a[i] - a[i]; r = 6; } catch (IndexOutOfRangeException) { return r; } return r; }
  [MethodImpl(N)] static int Fwd(int[] a, int i, int v) { a[i] = v; return a[i] + a[i]; }
  [MethodImpl(N)] static int FwdSmall(byte[] a, int i, int v) { a[i] = (byte)v; return a[i]; }
  [MethodImpl(N)] static int Alias(int[] a, int[] b, int i) { a[i] = 1; b[i] = 2; return a[i]; }
  [MethodImpl(N)] static int AliasU(int[] a, uint[] b, int i) { a[i] = 1; b[i] = 2; return a[i]; }
  [MethodImpl(N)] static int AliasRef(int[] a, ref int r, int i) { a[i] = 1; r = 2; return a[i]; }
  [MethodImpl(N)] static int StructPart(S16[] a, int i, int v) { S16 s = a[i]; a[i].B = v; return s.B + a[i].B; }
  [MethodImpl(N)] static int LoopHoist(int[][] m, int i, int n) { int s = 0; for (int j = 0; j < n; j++) s += m[i][j]; return s; }
  [MethodImpl(N)] static int LoopStore(int[] a, int[] b, int n) { int s = 0; for (int j = 0; j < n; j++) { b[j] = j; s += a[0]; } return s; }
  static string Try(Func<int> f) { try { return f().ToString(); } catch (Exception e) { return e.GetType().Name; } }
  static void Main() { System.Environment.ExitCode = 100; 
    void P(string n, Func<int> f) => Console.WriteLine($"{n,-12} {Try(f)}");
    byte[] B() { var b = new byte[64]; for (int k = 0; k < 64; k++) b[k] = (byte)k; return b; }
    S16[] S() { var b = new S16[8]; for (int k = 0; k < 8; k++) b[k] = new S16 { A = k*4, B = k*4+1, C = k*4+2, D = k*4+3 }; return b; }
    P("TwoSizes", () => TwoSizes(B(), 3)); P("TwoRefs", () => TwoRefs(B(), 3)); P("TwoStructs", () => TwoStructs(S(), 3)); P("TwoWrites", () => TwoWrites(B(), 3));
    P("And0", () => And0(new int[2], 5)); P("And0null", () => And0(null, 5)); P("Sub", () => Sub(new int[2], 5)); P("Subnull", () => Sub(null, 1));
    P("Dead", () => { Dead(new int[2], 5); return 0; }); P("Order", () => Order(new int[2], 5, new int[1])); P("Fwd", () => Fwd(new int[4], 2, 21)); P("FwdSmall", () => FwdSmall(new byte[4], 2, 0x1234));
    var x = new int[4]; P("Alias", () => Alias(x, x, 1)); P("AliasU", () => AliasU(x, (uint[])(object)x, 1)); P("AliasRef", () => AliasRef(x, ref x[1], 1));
    P("StructPart", () => StructPart(S(), 2, 100)); P("LoopHoist", () => LoopHoist(new[] { new[] { 1, 2, 3 }, new[] { 4, 5, 6 } }, 1, 3)); P("LoopHoistX", () => LoopHoist(new[] { new[] { 1, 2, 3 } }, 1, 0)); P("LoopStore", () => LoopStore(x, x, 4));
  }
}
