using System;
using System.Runtime.CompilerServices;
class P {
  // Two frames of the first version are in different loops, each needs the optimized version of its own loop
  [MethodImpl(MethodImplOptions.NoInlining)] static string Two(int a, int b, bool nested) { long x = 1, y = 7; string s = ""; for (int i = 0; i < a; i++) { x = x * 3 + i; if (i == 3 && nested) s = "[" + Two(0, b, false) + "]"; } for (int k = 0; k < b; k++) y = y * 5 + k; return s + x + " " + y; }
  static string Expected(int a, int b, bool nested) { long x = 1, y = 7; for (int i = 0; i < a; i++) x = x * 3 + i; for (int k = 0; k < b; k++) y = y * 5 + k; return (nested ? "[" + Expected(0, b, false) + "]" : "") + x + " " + y; }
  static int Main() { int bad = 0; int N = 300000; foreach (var (a, b) in new[] { (N, N), (N, 1000), (N + 1, N) }) { string g = Two(a, b, true), e = Expected(a, b, true); if (g != e) { bad++; Console.WriteLine($"Two({a}, {b}) = {g}, expected {e}"); } } Console.WriteLine(bad + " wrong"); return bad == 0 ? 100 : 101; } }
