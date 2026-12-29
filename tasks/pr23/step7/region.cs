// region: a call or a check is the last thing in a try, filter, catch or finally, and something else follows directly
using System; using System.Runtime.CompilerServices;
static class P { const MethodImplOptions NI = MethodImplOptions.NoInlining; static string log = ""; static int g;
 [MethodImpl(NI)] static void F(int k) { log += "f"; if (k == 1) throw new InvalidOperationException(); if (k == 2) throw new ArgumentException(); }
 [MethodImpl(NI)] static void N() { log += "n"; throw new FormatException(); }
 static void Never() => throw new NotSupportedException();
 [MethodImpl(NI)] static void a1(int k) { try { F(k); } catch (InvalidOperationException) { log += "c"; } log += "e"; }
 [MethodImpl(NI)] static void a2(int k) { try { F(k); } catch (InvalidOperationException) { log += "c"; } try { F(2); } catch (ArgumentException) { log += "d"; } }
 [MethodImpl(NI)] static void a3(int[] a, int i) { try { g = new Span<int>(a)[i]; } catch (IndexOutOfRangeException) { log += "r"; } try { g = new Span<int>(a)[i + 1]; } catch (IndexOutOfRangeException) { log += "s"; } }
 [MethodImpl(NI)] static void a4(int[] a, int i) { Span<int> s = a; try { s[i] = 1; } catch (IndexOutOfRangeException) { log += "r"; } try { s[i + 1] = 2; } finally { log += "z"; } }
 [MethodImpl(NI)] static void a5(int[] a, int i) { try { try { g = a[i]; } catch (NullReferenceException) { log += "x"; } } catch (IndexOutOfRangeException) { log += "r"; } }
 [MethodImpl(NI)] static void a6(int[] a, int i) { Span<int> s = a; try { log += "1"; try { _ = s[i]; } catch (NullReferenceException) { log += "x"; } } catch (IndexOutOfRangeException) { log += "r"; } }
 [MethodImpl(NI)] static void a7(int k) { try { try { F(k); } finally { F(3); } } catch (ArgumentException) { log += "d"; } catch (InvalidOperationException) { F(4); } }
 [MethodImpl(NI)] static void a8(int k) { try { try { F(1); } catch (InvalidOperationException) { F(k); } } catch (ArgumentException) { log += "d"; } }
 [MethodImpl(NI)] static void a9(int k) { try { if (k > 0) N(); } catch (FormatException) { log += "n"; } try { if (k > 0) Never(); } catch (NotSupportedException) { log += "v"; } }
 [MethodImpl(NI)] static void b1(int k) { try { throw new FormatException(); } catch (Exception e) when (Flt(e, k)) { log += "m"; } }
 [MethodImpl(NI)] static bool Flt(Exception e, int k) { log += "l"; if (k == 2) throw new Exception(); return k == 0; }
 [MethodImpl(NI)] static void b2(int k, int d) { try { g = 10 / d; } catch (DivideByZeroException) { log += "0"; } try { g = checked(int.MaxValue + d + k); } catch (OverflowException) { log += "o"; } }
 [MethodImpl(NI)] static void b3(object o) { try { g = (int)o; } catch (InvalidCastException) { log += "i"; } catch (NullReferenceException) { log += "u"; } try { g = ((string)o).Length; } catch (InvalidCastException) { log += "j"; } catch (NullReferenceException) { log += "w"; } }
 [MethodImpl(NI)] static void b4(int k) { for (int q = 0; q < 3; q++) { try { if (q == k) continue; F(k); } catch (InvalidOperationException) { log += q; } finally { log += "y"; } } }
 [MethodImpl(NI)] static void b5(int[] a, int i) { ReadOnlySpan<int> s = a; try { s = s.Slice(i); } catch (ArgumentOutOfRangeException) { log += "g"; } try { s = s.Slice(0, i); } catch (ArgumentOutOfRangeException) { log += "h"; } g = s.Length; }
 [MethodImpl(NI)] static void b6(int k) { try { F(k); } finally { try { F(1); } catch (InvalidOperationException) { log += "c"; } } }
 [MethodImpl(NI)] static void b7(int k) { lock (P.o) { F(k); } lock (P.o) { F(0); } } static object o = new();
 static int n; static void T(string s, Action f) { log = ""; string r = "ok"; try { f(); } catch (Exception e) { r = e.GetType().Name; } n++; Console.WriteLine(s + ": " + r + " " + log); }
 static void Main() { int[] a = new int[3];
  for (int q = 0; q < 3; q++) { int k = q; T("a1", () => a1(k)); T("a2", () => a2(k)); T("a7", () => a7(k)); T("a8", () => a8(k)); T("a9", () => a9(k)); T("b1", () => b1(k)); T("b2", () => b2(k, k)); T("b4", () => b4(k)); T("b6", () => b6(k)); T("b7", () => b7(k)); }
  for (int q = -1; q < 5; q++) { int i = q; T("a3", () => a3(a, i)); T("a4", () => a4(a, i)); T("a5", () => a5(a, i)); T("a5n", () => a5(null, i)); T("a6", () => a6(a, i)); T("b5", () => b5(a, i)); }
  T("b3", () => b3(5)); T("b3", () => b3(null)); T("b3", () => b3("s")); T("b3", () => b3(5L));
  Console.WriteLine(n); Environment.ExitCode = 100; }
}
