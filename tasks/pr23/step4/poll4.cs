using System; using System.Runtime.CompilerServices; using System.Threading;
class O { public int v; } class H { public volatile O x; public volatile bool stop; public int n; }
class P {
 // the loop condition compares a reference in a temporary (h.x) with one in a local (b); the poll stands between load and branch
 [MethodImpl(MethodImplOptions.NoInlining)] static int F(H h, O b) { int i = 0; do { i++; } while (h.x == b); return i; }
 [MethodImpl(MethodImplOptions.NoInlining)] static int G(H h, O b) { int i = 0; do { i++; h.n = i; } while (h.x == b); return i; }
 static volatile H cur; static volatile int round;
 static void Main() { System.Environment.ExitCode = 100;
  int bad = 0; var t = new Thread(() => { int seen = 0; while (true) { while (round == seen) Thread.Yield(); seen = round; if (seen < 0) return; var h = cur; for (int k = 0; k < 3; k++) { for (int j = 0; j < 200; j++) GC.KeepAlive(new byte[1000]); GC.Collect(k, GCCollectionMode.Forced, true, true); } h.stop = true; h.x = null; } }) { IsBackground = true }; t.Start();
  for (int r = 1; r <= 200; r++) { for (int j = 0; j < 50; j++) GC.KeepAlive(new byte[500]); var h = new H(); GC.KeepAlive(new byte[3000]); var b = new O(); h.x = b; cur = h; round = r; int i = (r & 1) == 0 ? F(h, b) : G(h, b); if (!h.stop) bad++; while (!h.stop) Thread.Yield(); }
  round = -1; Console.WriteLine($"200 rounds, left the loop too early: {bad}");
 } }
