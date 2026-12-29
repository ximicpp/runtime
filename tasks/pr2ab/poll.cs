using System; using System.Diagnostics; using System.Runtime.CompilerServices; using System.Threading;
// Loops of int code without calls: a GC has to wait until each loop reaches a poll. Loop inversion moves the condition to the end, the new loop head has no BBF_BACKWARD_JUMP_TARGET.
static class P {
  const MethodImplOptions N = MethodImplOptions.NoInlining;
  [MethodImpl(N)] static int While(int n) { int i = 0, s = 0; while (i < n) { s += i; i++; } return s; }
  [MethodImpl(N)] static int For(int n) { int s = 0; for (int i = 0; i != n; i++) if (s > 5) s += 3; else s += i; return s; }
  [MethodImpl(N)] static int DoWhile(int n) { int i = 0, s = 1; do { s += s; i++; } while (i < n); return s; }
  [MethodImpl(N)] static int Goto(int n) { int i = 0; L: i++; if (i < n) goto L; return i; }
  [MethodImpl(N)] static int Middle(int n) { int i = 0, s = 0; while (true) { i++; if (i >= n) break; s += i; if (s == 7) continue; s++; } return s; }
  [MethodImpl(N)] static int Nested(int n) { int s = 0; for (int i = 0; i < n; i += 1000000) for (int j = 0; j < 1000000; j++) s += j; return s; }
  [MethodImpl(N)] static int TwoExits(int n, int m) { int i = 0, s = 0; while (i < n) { s += i; if (s == m) break; i++; } while (s < m) s++; return s + i; }
  [MethodImpl(N)] static int Case(int n) { int i = 0, s = 0; L: i++; switch (i & 7) { case 0: goto L; case 1: s++; goto L; case 2: goto L; case 3: s--; goto L; case 5: goto L; default: if (i < n) goto L; break; } return s + i; }
  static volatile int State; static readonly Func<int, int>[] F = { While, For, DoWhile, Goto, Middle, Nested, n => TwoExits(n, int.MinValue), Case };
  static readonly string[] Names = { "While", "For", "DoWhile", "Goto", "Middle", "Nested", "TwoExits", "Case" };
  static int Main(string[] a) {
    int n = a.Length > 0 ? int.Parse(a[0]) : 400000000, bad = 0;
    for (int k = 0; k < F.Length; k++) {
      F[k](10); State = 0; long took = 0; int m = k; var t = new Thread(() => { var w = Stopwatch.StartNew(); State = 1; F[m](n); took = w.ElapsedMilliseconds; State = 2; }); t.Start();
      while (State == 0) Thread.Yield(); Thread.Sleep(20); long worst = 0; int count = 0; bool inside = State == 1;
      while (State == 1) { var w = Stopwatch.StartNew(); GC.Collect(0); worst = Math.Max(worst, w.ElapsedMilliseconds); count++; Thread.Sleep(5); }
      t.Join(); bool ok = inside && count > 3 && worst < Math.Max(took / 4, 30); if (!ok) bad++; if (a.Length > 1 || !ok) Console.WriteLine($"{Names[k]}: loop {took} ms, {count} GCs, longest {worst} ms{(ok ? "" : "  WAITED")}");
    }
    Console.WriteLine(bad == 0 ? "all loops let the GC in" : bad + " loops made the GC wait"); return bad == 0 ? 100 : 1; } }
