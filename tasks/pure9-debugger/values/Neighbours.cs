using System; using System.Runtime.CompilerServices; using System.Diagnostics;
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.Default | DebuggableAttribute.DebuggingModes.DisableOptimizations)]
struct I2 { public int A, B; } struct F3 { public float X, Y, Z; } class C { public int A, B, D, E; public int[] Arr = { 1, 2, 3 }; }
class P { static int s;
  [MethodImpl(MethodImplOptions.NoInlining)] static int Fields(C c, int a, int b) {
    c.A = a;
    c.B = b;
    c.D = a;
    c.E = 5;
    int x = c.A;
    int y = c.B;
    int z = c.D;
    return x + y + z; }
  [MethodImpl(MethodImplOptions.NoInlining)] static I2 Halves(int a, int b) {
    I2 r = default;
    s++;
    r.A = a;
    r.B = b;
    s++;
    r.A = 1;
    r.B = 2;
    return r; }
  [MethodImpl(MethodImplOptions.NoInlining)] static int Loop(int[] a, int n) {
    int i = 0;
    int t = 0;
    do {
      t += a[i];
      i += 1;
    } while (i < n);
    return t; }
  static int Main() { var c = new C(); return Fields(c, 3, 4) + Halves(5, 6).B + Loop(c.Arr, 3) == 18 ? 100 : 1; } }
