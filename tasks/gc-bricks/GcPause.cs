// pauses of seven kinds of programs
using System; using System.Diagnostics; using System.Runtime; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
// gcb MODE STEPS LIVE : prints mode, pause per GC in us, total pause ms, whole ms, GCs, committed MB, RSS MB
class N { public object a, b; public long x; }
static class P {
 static object[] old; static uint seed = 12345; static uint Rnd() { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; return seed; }
 [MethodImpl(MethodImplOptions.NoInlining)] static object Garbage(int n) { object o = null; for (int i = 0; i < n; i++) o = new N { x = i, a = (i & 31) == 0 ? null : o }; return ((N)o).x == -1 ? o : null; }
 static int Main(string[] a) {
  string m = a[0]; int steps = int.Parse(a[1]), live = int.Parse(a[2]); long sum = 0;
  if (m == "cards" || m == "compactcards" || m == "sparse" || m == "bgc") {
    old = new object[live]; for (int i = 0; i < live; i++) { old[i] = new N { x = i, b = new byte[Rnd() % 200] }; if (m == "compactcards") Garbage(3); }
  }
  if (m == "refarr") { old = new object[live]; for (int i = 0; i < live; i++) old[i] = new object[8000]; }
  int len = a.Length > 3 ? int.Parse(a[3]) : 8000, st = a.Length > 4 ? int.Parse(a[4]) : 3000;
  if (m == "arr") { old = new object[live]; for (int i = 0; i < live; i++) old[i] = new object[len]; }
  if (m == "surv1k" || m == "mixed" || m == "pin") old = new object[live];
  if (m == "reloc") { old = new object[live]; for (int i = 0; i < live; i++) { old[i] = new N { x = i, a = i > 0 ? old[Rnd() % (uint)i] : null }; } }
  if (m == "bigold") { old = new object[live]; for (int i = 0; i < live; i++) old[i] = new object[60 + Rnd() % 200]; }
  GC.Collect(2, GCCollectionMode.Forced, true, true); GC.Collect(2, GCCollectionMode.Forced, true, true);
  GCHandle[] pins = m == "pin" ? new GCHandle[2000] : null; int[] gc0 = { GC.CollectionCount(0), GC.CollectionCount(1), GC.CollectionCount(2) };
  var p0 = GC.GetTotalPauseDuration(); var sw = Stopwatch.StartNew();
  for (int s = 0; s < steps; s++) {
   switch (m) {
    case "cards": case "bgc": for (int k = 0; k < 300; k++) ((N)old[Rnd() % live]).a = new N { x = k }; Garbage(30000); break;
    case "compactcards": for (int k = 0; k < 300; k++) ((N)old[Rnd() % live]).a = new N { x = k }; Garbage(30000); if (s % 20 == 0) GC.Collect(1, GCCollectionMode.Forced, true, true); break;
    case "sparse": ((N)old[Rnd() % live]).a = new N(); Garbage(30000); break;
    case "bigold": for (int k = 0; k < 300; k++) { var r = (object[])old[Rnd() % live]; r[Rnd() % r.Length] = new N { x = k }; } Garbage(30000); break;
    case "refarr": for (int k = 0; k < 300; k++) ((object[])old[Rnd() % live])[Rnd() % 8000] = new N { x = k }; Garbage(30000); break;
    case "arr": for (int k = 0; k < st; k++) ((object[])old[Rnd() % live])[Rnd() % len] = new N { x = k }; Garbage(30000); break;
    case "surv1k": for (int k = 0; k < 1000; k++) { old[Rnd() % live] = new byte[900 + Rnd() % 1200]; } break;
    case "mixed": for (int k = 0; k < 1500; k++) { var b = new byte[100 + Rnd() % 3900]; if ((Rnd() & 3) == 0) old[Rnd() % live] = b; } break;
    case "pin": for (int k = 0; k < 300; k++) { uint j = Rnd() % 2000; if (pins[j].IsAllocated) pins[j].Free(); pins[j] = GCHandle.Alloc(new byte[200], GCHandleType.Pinned); old[Rnd() % live] = new byte[300 + Rnd() % 900]; } Garbage(20000); break;
    case "loh": sum += new byte[(1 + Rnd() % 40) << 20].Length; break;
    case "alloc": Garbage(100000); break;
    case "reloc": GC.Collect(2, GCCollectionMode.Forced, true, true); break;
   }
  }
  double t = sw.Elapsed.TotalMilliseconds, p = (GC.GetTotalPauseDuration() - p0).TotalMilliseconds; int n = GC.CollectionCount(0) - gc0[0];
  var gi = GC.GetGCMemoryInfo(GCKind.Any); using var pr = Process.GetCurrentProcess();
  Console.WriteLine($"{m} {p * 1000 / Math.Max(n, 1):F1} {p:F1} {t:F1} {n}/{GC.CollectionCount(1) - gc0[1]}/{GC.CollectionCount(2) - gc0[2]} {gi.TotalCommittedBytes / 1048576.0:F2} {pr.WorkingSet64 / 1048576.0:F1}");
  GC.KeepAlive(old); GC.KeepAlive(pins); return 100; } }
