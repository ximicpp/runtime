// own pauses: t.dll MODE STEPS SIZE ; prints pause per GC in us (gen0 only, median), GCs, how many compacted
using System; using System.Collections.Generic; using System.Diagnostics; using System.Runtime; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
class N { public object a, b; public long x; }
static class P { static uint seed = 777; static uint R(uint n) { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; return seed % n; } static object keep, keep2, keep3; static long sum;
  [MethodImpl(MethodImplOptions.NoInlining)] static object Garbage(int bytes, int size) { object o = null; for (int i = 0; i < bytes; i += size + 24) { o = new byte[size]; } return o; }
  static int Main(string[] a) { string m = a[0]; int steps = int.Parse(a[1]), size = a.Length > 2 ? int.Parse(a[2]) : 100; int budget = int.Parse(Environment.GetEnvironmentVariable("MB") ?? "32") << 20; var ring = new object[4096]; int rp = 0; keep = ring; var pins = new List<GCHandle>(); Dictionary<int, object> dict = null; object[] big = null;
    if (m == "dict") { dict = new(); for (int i = 0; i < size; i++) dict[i] = new N { x = i }; keep2 = dict; }
    if (m == "arr") { big = new object[size]; keep2 = big; }
    if (m == "arrs") { big = new object[2000]; for (int i = 0; i < big.Length; i++) big[i] = new object[size]; keep2 = big; }
    if (m == "strs") { big = new object[40000]; for (int i = 0; i < big.Length; i++) big[i] = new string('x', (int)R((uint)size)); keep2 = big; }
    GC.Collect(2, GCCollectionMode.Forced, true, true); GC.Collect(2, GCCollectionMode.Forced, true, true); var t = new List<double>(); int compacted = 0; long before = 0, after = 0;
    for (int s = 0; s < steps; s++) { switch (m) {
        case "empty": Garbage(budget, size); break; case "tail": Garbage(budget, 100); for (int k = 0; k < 64; k++) ring[rp++ & 4095] = new byte[size]; break;                                                                                  // nothing survives
        case "few": for (int k = 0; k < 64; k++) { Garbage(budget / 64, 100); ring[rp++ & 4095] = new byte[size]; } break;            // a few objects in many regions
        case "pinned": for (int k = 0; k < 64; k++) { Garbage(budget / 64, 100); if (pins.Count > 256) { int j = (int)R((uint)pins.Count); pins[j].Free(); pins.RemoveAt(j); } pins.Add(GCHandle.Alloc(new byte[size], GCHandleType.Pinned)); } break;
        case "poh": for (int k = 0; k < 64; k++) { Garbage(budget / 64, 100); ring[rp++ & 4095] = GC.AllocateUninitializedArray<byte>(size, true); } break;
        case "half": for (int k = 0; k < 400; k++) { Garbage(budget / 800, 100); ring[rp++ & 4095] = new byte[budget / 800]; } break;  // much survives in medium objects
        case "dict": for (int k = 0; k < 300; k++) dict[(int)R((uint)size)] = new N { x = k }; Garbage(budget / 4, 100); break;
        case "arr": for (int k = 0; k < 300; k++) big[R((uint)size)] = new N { x = k }; Garbage(budget / 4, 100); break;
        case "arrs": for (int k = 0; k < 300; k++) ((object[])big[R(2000)])[R((uint)size)] = new N { x = k }; Garbage(budget / 4, 100); break;
        case "strs": for (int k = 0; k < 2000; k++) big[R(40000)] = new string('y', (int)R((uint)size)); Garbage(budget / 8, 100); break; }
      if (m != "none") { GC.Collect(m == "strs" ? 1 : 0, GCCollectionMode.Forced, true, false); var i = GC.GetGCMemoryInfo(GCKind.Any); t.Add(i.PauseDurations[0].TotalMicroseconds); if (i.Compacted) compacted++; } }
    t.Sort(); Console.WriteLine($"{t[t.Count / 2]:F1} {t.Count} compacted {compacted}"); GC.KeepAlive(keep); GC.KeepAlive(keep2); return 100; } }
