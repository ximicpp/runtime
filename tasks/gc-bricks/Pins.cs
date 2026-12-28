// Pins.dll STEPS PINS STORES GAP GEN : PINS objects with references are pinned by `fixed`, with garbage of GAP bytes between them when they were allocated.
// Every step stores new objects into STORES of them, allocates garbage and does a GC; every 10th GC is a compacting one of generation GEN. Prints the median pause of the gen0 GCs, of the first gen0 GC after every GC of generation GEN, and of these GCs, in us.
using System; using System.Collections.Generic; using System.Runtime.CompilerServices;
unsafe class N { public object a, b; public long x; }
static unsafe class P { static uint seed = 777; static uint R(uint n) { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; return seed % n; }
  static N[] all; static int steps, stores, gen; static List<double> g0 = new(), first = new(), old = new(); static long wrong;
  [MethodImpl(MethodImplOptions.NoInlining)] static void Garbage(int bytes) { for (int i = 0; i < bytes; i += 124) GC.KeepAlive(new byte[100]); }
  [MethodImpl(MethodImplOptions.NoInlining)] static N Make(int gap) { Garbage(gap); return new N(); }
  static void Level(int k, int gap) { if (k == all.Length) { Run(); return; } N n = Make(gap); all[k] = n; fixed (long* p = &n.x) { *p = k; Level(k + 1, gap); if (*p != k || n.x != k) wrong++; } }
  static double Pause() => GC.GetGCMemoryInfo(GCKind.Any).PauseDurations[0].TotalMicroseconds;
  static void Run() { GC.Collect(2, GCCollectionMode.Forced, true, true); GC.Collect(2, GCCollectionMode.Forced, true, true);
    for (int s = 0; s < steps; s++) { for (int i = 0; i < stores; i++) all[R((uint)all.Length)].a = new N { x = s }; Garbage(4 << 20); bool o = s % 10 == 0;
      GC.Collect(o ? gen : 0, GCCollectionMode.Forced, true, o); (o ? old : s % 10 == 1 ? first : g0).Add(Pause()); foreach (N n in all) if (n.a is N m && (m.x < 0 || m.x > s)) wrong++; } }
  static string M(List<double> l) { l.Sort(); return l.Count == 0 ? "-" : $"{l[l.Count / 2]:F1}"; }
  static int Main(string[] a) { steps = int.Parse(a[0]); all = new N[int.Parse(a[1])]; stores = int.Parse(a[2]); gen = int.Parse(a[4]); Level(0, int.Parse(a[3])); Console.WriteLine($"{M(g0)} {M(first)} {M(old)} wrong {wrong}"); return wrong == 0 ? 100 : 1; } }
