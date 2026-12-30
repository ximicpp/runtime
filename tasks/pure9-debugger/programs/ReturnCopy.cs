using System; using System.Runtime.CompilerServices;
struct S12 { public int A, B, C; } struct S16 { public long A, B; } struct S24 { public long A, B, C; } struct S32 { public long A, B, C, D; } struct S40 { public long A, B, C, D, E; } struct R24 { public object A; public long B; public object C; }
class P {
  const MethodImplOptions N = MethodImplOptions.NoInlining;
  static int s; static bool T(int x) { s += x; return x > 0; }
  // the local is assigned twice, so that it stays in optimized IL: stloc, ldloc, ret with two sequence points
  [MethodImpl(N)] static S12 V12(S12[] a, int i) {
    S12 r = a[0]; if (T(i)) r = a[1]; s += r.A;
    r = a[i];
    return r; }
  [MethodImpl(N)] static S16 V16(S16[] a, int i) {
    S16 r = a[0]; if (T(i)) r = a[1]; s += (int)r.A;
    r = a[i];
    return r; }
  [MethodImpl(N)] static S24 V24(S24[] a, int i) {
    S24 r = a[0]; if (T(i)) r = a[1]; s += (int)r.A;
    r = a[i];
    return r; }
  [MethodImpl(N)] static S32 V32(S32[] a, int i) {
    S32 r = a[0], q = a[1]; if (T(i)) r = a[1]; s += (int)(r.A + q.A); q = a[i]; s += (int)q.B;
    r = q;
    return r; }
  [MethodImpl(N)] static S40 V40(S40[] a, int i) {
    S40 r = a[0], q = a[1]; if (T(i)) r = a[1]; s += (int)(r.A + q.A); q = a[i]; s += (int)q.B;
    r = q;
    return r; }
  [MethodImpl(N)] static S12 W12(S12[] a, int i) {
    S12 r = a[0], q = a[1]; if (T(i)) r = a[1]; s += r.A + q.A; q = a[i]; s += q.B;
    r = q;
    return r; }
  [MethodImpl(N)] static R24 G24(R24[] a, int i) {
    R24 r = a[0], q = a[1]; if (T(i)) r = a[1]; s += (int)(r.B + q.B); q = a[i]; s += (int)q.B;
    r = q;
    return r; }
  static int Main() { long x = 0; for (int i = 0; i < 40; i++) { int k = i % 3;
    x += V12(new S12[] { new() { A = 1 }, new() { B = 2 }, new() { C = 3 } }, k).C; x += V16(new S16[] { new() { A = 1 }, new() { B = 2 }, new() { A = 3 } }, k).A; x += V24(new S24[] { new() { A = 1 }, new() { B = 2 }, new() { C = 3 } }, k).C;
    x += V32(new S32[] { new() { A = 1 }, new() { B = 2 }, new() { D = 3 } }, k).D; x += V40(new S40[] { new() { A = 1 }, new() { B = 2 }, new() { E = 3 } }, k).E; x += W12(new S12[] { new() { A = 1 }, new() { B = 2 }, new() { C = 3 } }, k).C;
    x += (int)(G24(new R24[] { new() { A = 1 }, new() { B = 2 }, new() { C = 3 } }, k).C ?? 0); }
    Console.WriteLine(x + " " + s); return x == 287 ? 100 : 1; } }
