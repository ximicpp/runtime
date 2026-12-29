using System; using System.Runtime.CompilerServices;
// The same value as an earlier expression, but with one more access whose value doesn't matter: only its index exception is new and must not get lost.
struct S2 { public int a, b; }
static class P { const MethodImplOptions NI = MethodImplOptions.NoInlining; static int L; [MethodImpl(NI)] static void Use(int p) { L += p; }
  static int Zero(int x) => 0; static int Snd(int x, int y) => y;
  [MethodImpl(NI)] static int And0(int[] a, int i, int x, int y) { Use(x * y + x + (a.Length & 0)); return x * y + x + (a[i] & 0); }
  [MethodImpl(NI)] static int And1(int[] a, int i, int x, int y) { Use((x * y + x) ^ (a.Length & 0)); return (a[i] & 0) ^ (x * y + x); }
  [MethodImpl(NI)] static int Mul0(int[] a, int i, int x, int y) { Use(x * y * x + a.Length * 0); return x * y * x + a[i] * 0; }
  [MethodImpl(NI)] static int Shr32(uint[] a, int i, int x, int y) { Use(x * y * x + (int)((ulong)a.Length >> 32)); return x * y * x + (int)((ulong)a[i] >> 32); }
  [MethodImpl(NI)] static int Lt0(uint[] a, int i, int x, int y) { Use(x * y * x + ((uint)a.Length < 0u ? 1 : 0)); return x * y * x + (a[i] < 0u ? 1 : 0); }
  [MethodImpl(NI)] static int Mod1(uint[] a, int i, int x, int y) { Use(x * y * x + a.Length % 1); return x * y * x + (int)(a[i] % 1); }
  [MethodImpl(NI)] static int Inl(int[] a, int i, int x, int y) { Use(x * y * x + Zero(a.Length)); return x * y * x + Zero(a[i]); }
  [MethodImpl(NI)] static int Inl2(int[] a, int i, int x, int y) { Use(Snd(a.Length, x * y * x + 3)); return Snd(a[i], x * y * x + 3); }
  [MethodImpl(NI)] static int Two(int[] a, int i, int j, int x) { Use(Snd(a[i], a[i] * x + 3)); return Snd(a[j], a[i] * x + 3); }
  [MethodImpl(NI)] static int Two2(int[] a, int i, int j, int x) { Use(a[i] * x + 3); return (a[j] & 0) + a[i] * x + 3; }
  [MethodImpl(NI)] static int Cmp(byte[] a, int i, int x, int y) { Use(x * y * x + (a.Length & 0)); return x * y * x + (a[i] >> 8); }
  [MethodImpl(NI)] static int Cmp2(byte[] a, int i, int x, int y) { Use(x * y * x + (a.Length & 0)); return x * y * x + (a[i] > 255 ? 1 : 0); }
  [MethodImpl(NI)] static int Loop(int[] a, int i, int x, int y) { int s = 0; for (int k = 0; k < 3; k++) { s += x * y * x + (a.Length & 0); Use(s); s += x * y * x + (a[i] & 0); } return s; }
  [MethodImpl(NI)] static int Bra(int[] a, int i, int x, int y) { int s = x * y * x + (a.Length & 0); if (y > 2) Use(s); else Use(3); return x * y * x + (a[i] & 0); }
  static void T(string n, Func<int> f) { string s; try { s = f().ToString(); } catch (Exception e) { s = e.GetType().Name; } Console.WriteLine(n + " " + s); }
  static void Main() { Environment.ExitCode = 100; int[] a = { 4, 5, 6 }; uint[] u = new uint[3]; byte[] b = new byte[3]; foreach (int i in new[] { 0, 2, 3, -1, int.MinValue }) { T("And0 " + i, () => And0(a, i, 3, 4)); T("And1 " + i, () => And1(a, i, 3, 4)); T("Mul0 " + i, () => Mul0(a, i, 3, 4)); T("Shr32 " + i, () => Shr32(u, i, 3, 4)); T("Lt0 " + i, () => Lt0(u, i, 3, 4)); T("Mod1 " + i, () => Mod1(u, i, 3, 4)); T("Inl " + i, () => Inl(a, i, 3, 4)); T("Inl2 " + i, () => Inl2(a, i, 3, 4)); T("Two " + i, () => Two(a, 1, i, 4)); T("Two2 " + i, () => Two2(a, 1, i, 4)); T("Cmp " + i, () => Cmp(b, i, 3, 4)); T("Cmp2 " + i, () => Cmp2(b, i, 3, 4)); T("Loop " + i, () => Loop(a, i, 3, 4)); T("Bra " + i, () => Bra(a, i, 3, 4)); } } }
