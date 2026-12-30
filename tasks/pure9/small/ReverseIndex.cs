using System; using System.Runtime.CompilerServices;
class P { static int[] X = new int[2];
 [MethodImpl(MethodImplOptions.NoInlining)] static long A(int[] a, int outer) { long s = 0; int k = 0; while (k < outer) { X[0] -= k; s += a[k]; for (int i = 0; i < outer; i++) if (s % 5 == 0) s++; else s = s * 31 + a[a.Length - 1 - i]; k++; } return s; }
 [MethodImpl(MethodImplOptions.NoInlining)] static long B(int[] a, int n) { long s = a[n & 3]; for (int i = 0; i < n; i++) if (s % 5 == 0) s++; else s = s * 31 + a[a.Length - 1 - i]; return s; }
 [MethodImpl(MethodImplOptions.NoInlining)] static long C(int[] a, int n, int m) { long s = 0; for (int j = 0; j < m; j++) { X[0] -= j; s += a[j]; if (j % 3 == 0) continue; for (int i = 0; i < n; i++) if (s % 5 == 0) s++; else s = s * 31 + a[a.Length - i - 1]; } return s; }
 [MethodImpl(MethodImplOptions.NoInlining)] static long D(string a, int n, int m) { long s = 0; for (int j = 0; j < m; j++) { X[0] -= j; s += a[j]; for (int i = 0; i < n; i++) if (s % 5 == 0) s++; else s = s * 31 + a[a.Length - 1 - i]; } return s; }
 [MethodImpl(MethodImplOptions.NoInlining)] static void F(int[] a, int n, int m) { for (int j = 0; j < m; j++) { X[0] -= j; a[j] += 1; for (int i = 0; i < n; i++) if (X[1] == 0) a[a.Length - 1 - i] += 3; } }
 static int Main() { var a = new int[40]; for (int i = 0; i < 40; i++) a[i] = i * i + 7; string t = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKL";
  for (int r = 0; r < 3; r++) for (int n = 0; n < 20; n += 3) { string o = n + ":"; Func<long>[] f = { () => A(a, n), () => B(a, n), () => C(a, n, 11), () => D(t, n, 7), () => { var b = (int[])a.Clone(); F(b, n, 9); long s = 0; foreach (var x in b) s = s * 31 + x; return s; } };
   foreach (var g in f) try { o += " " + g(); } catch (Exception e) { o += " " + e.GetType().Name; } Console.WriteLine(o); } return 100; } }
