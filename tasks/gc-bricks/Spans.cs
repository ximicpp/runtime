// Spans.dll STEPS SPANS SIZE GARBAGE : at every GC, SPANS spans on the stack are the only references to new arrays of SIZE bytes, with GARBAGE bytes allocated between them. Median gen0 pause in us, 10 %.
using System; using System.Collections.Generic; using System.Runtime.CompilerServices;
static class P { static int size, gap; static List<double> t = new(); static long sum;
  [MethodImpl(MethodImplOptions.NoInlining)] static void Garbage(int bytes) { for (int i = 0; i < bytes; i += 124) GC.KeepAlive(new byte[100]); }
  [MethodImpl(MethodImplOptions.NoInlining)] static Span<byte> Make(int k) { var b = new byte[size]; b[size / 2] = (byte)k; return b.AsSpan(size / 2); }
  [MethodImpl(MethodImplOptions.NoInlining)] static void Level(int k) { if (k == 0) { GC.Collect(0, GCCollectionMode.Forced, true, false); t.Add(GC.GetGCMemoryInfo(GCKind.Any).PauseDurations[0].TotalMicroseconds); return; }
    Garbage(gap); Span<byte> s = Make(k); Level(k - 1); if (s[0] != (byte)k) throw new Exception("wrong"); sum += s.Length; }
  static int Main(string[] a) { int steps = int.Parse(a[0]), n = int.Parse(a[1]); size = int.Parse(a[2]); gap = int.Parse(a[3]); for (int i = 0; i < steps; i++) Level(n); t.Sort(); Console.WriteLine($"{t[t.Count / 2]:F1} {t[t.Count / 10]:F1} 0"); return 100; } }
