// stress.dll unload ROUNDS THREADS | soak MINUTES. Exit code 100 = passed.
using System; using System.Collections.Generic; using System.Diagnostics; using System.IO; using System.Linq; using System.Reflection; using System.Reflection.Emit; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Runtime.Loader; using System.Threading; using System.Threading.Tasks;
static unsafe class Stress {
  static byte[] plug; static readonly object lk = new object(); static readonly List<(WeakReference w, int r)> refs = new(); static int bad; static volatile bool stop;
  static readonly Dictionary<(string, long), long> expected = new(); static long[] count = new long[8];
  static void Bad(string s) { if (Interlocked.Increment(ref bad) < 30) Console.WriteLine("BAD " + s); }
  static void Same(string what, long key, long v) { var k = (what, key); lock (expected) { if (!expected.TryGetValue(k, out long e)) expected[k] = v; else if (e != v) Bad(what + " " + key + ": " + v + " instead of " + e); } }
  [MethodImpl(MethodImplOptions.NoInlining)] static WeakReference Round(int r, bool file) {
    var c = new AssemblyLoadContext("c" + r, true); Assembly a = file ? c.LoadFromAssemblyPath(Path.Combine(AppContext.BaseDirectory, "plug.dll")) : c.LoadFromStream(new MemoryStream(plug));
    long key = r % 16; long v = (long)a.GetType("Plug").GetMethod("Run").Invoke(null, new object[] { key }); Same("plug", key, v);
    if (r % 5 == 0) { var f = a.GetType("Plug").GetMethod("Run").CreateDelegate<Func<long, long>>(); Same("plug", key, f(key)); }
    c.Unload(); return new WeakReference(c); }
  static int Alive() { lock (refs) { refs.RemoveAll(x => !x.w.IsAlive); return refs.Count; } }
  static void Collect() { for (int i = 0; i < 3; i++) { GC.Collect(); GC.WaitForPendingFinalizers(); } }
  static (long ws, long priv, long man) Mem() { Collect(); using var p = Process.GetCurrentProcess(); return (p.WorkingSet64 >> 10, p.PrivateMemorySize64 >> 10, GC.GetTotalMemory(false) >> 10); }
  static int Unload(int rounds, int threads) {
    int next = 0; var t0 = Stopwatch.StartNew(); int max = 0;
    var ts = Enumerable.Range(0, threads).Select(_ => new Thread(() => { int r; while ((r = Interlocked.Increment(ref next)) <= rounds) { try { var w = Round(r, r % 4 == 0); lock (refs) refs.Add((w, r)); } catch (Exception e) { Bad("round " + r + ": " + e); }
      if (r % 10 == 0) { GC.Collect(); GC.WaitForPendingFinalizers(); int n = Alive(); if (n > max) max = n; } if (r % 100 == 0) { var m = Mem(); Console.WriteLine($"round {r}: {t0.Elapsed.TotalSeconds:F0} s, waiting for unload {Alive()}, working set {m.ws} KB, managed {m.man} KB"); } } })).ToArray();
    foreach (var t in ts) t.Start(); foreach (var t in ts) t.Join();
    var w = Stopwatch.StartNew(); while (Alive() > 0 && w.Elapsed.TotalSeconds < 120) { Collect(); Thread.Sleep(20); }
    int left = Alive(); Console.WriteLine($"rounds {rounds}, not unloaded {left} (after {w.Elapsed.TotalSeconds:F1} s), most waiting at once {max}, errors {bad}"); return left == 0 && bad == 0 ? 100 : 101; }
  // ---- soak ----
  static long Dyn(int k) { var m = new DynamicMethod("d" + k, typeof(long), new[] { typeof(long), typeof(string) }, typeof(Stress).Module); var g = m.GetILGenerator(); var l = g.DeclareLocal(typeof(long)); var top = g.DefineLabel(); var i = g.DeclareLocal(typeof(int));
    g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Stloc, l); g.MarkLabel(top); g.Emit(OpCodes.Ldloc, l); g.Emit(OpCodes.Ldc_I8, (long)k * 77 + 3); g.Emit(OpCodes.Mul); g.Emit(OpCodes.Ldarg_1); g.Emit(OpCodes.Callvirt, typeof(string).GetProperty("Length").GetMethod); g.Emit(OpCodes.Conv_I8); g.Emit(OpCodes.Add); g.Emit(OpCodes.Stloc, l);
    g.Emit(OpCodes.Ldloc, i); g.Emit(OpCodes.Ldc_I4_1); g.Emit(OpCodes.Add); g.Emit(OpCodes.Dup); g.Emit(OpCodes.Stloc, i); g.Emit(OpCodes.Ldc_I4, 20); g.Emit(OpCodes.Blt, top); g.Emit(OpCodes.Ldloc, l); g.Emit(OpCodes.Ret);
    var d = m.CreateDelegate<Func<long, string, long>>(); long s = 0; for (int j = 0; j < 5; j++) s = s * 3 + d(j, "xyz"); return s; }
  class V { public int a; public string s; } class Fin { public static long n; readonly byte[] b = new byte[200]; ~Fin() { Interlocked.Increment(ref n); } }
  static long Throwing(int d, long k) { if (d == 0) { if (k % 3 == 0) throw new InvalidOperationException("k" + k); return k; } try { return Throwing(d - 1, k) + 1; } catch (InvalidOperationException) when (d == 4) { return -k; } finally { count[7]++; } }
  static long Compute(long k) { var a = new double[64]; for (int i = 0; i < 64; i++) a[i] = i * 0.5 + k; double t = 0; for (int r = 0; r < 200; r++) for (int i = 1; i < 64; i++) { a[i] = (a[i] + a[i - 1]) * 0.5; t += a[i]; } var h = new Dictionary<int, V>(); for (int i = 0; i < 300; i++) h[i * 7] = new V { a = i, s = "v" + i }; long s = (long)t; foreach (var kv in h) s = s * 31 + kv.Key + kv.Value.a + kv.Value.s.Length; for (int i = 0; i < 9; i++) s += Throwing(6, k + i); return s; }
  static async Task<long> Asy(long k, int d) { if (d == 0) { await Task.Yield(); return k; } long s = 0; for (int i = 0; i < 2; i++) s = s * 3 + await Asy(k + i, d - 1); try { if (d == 2) throw new Exception("a"); } catch { await Task.Delay(0); s++; } finally { await Task.Yield(); } return s; }
  static long Deep(int n, long a, double b, V c) { if (n == 0) { GC.Collect(0); return a + (long)b + c.a; } return Deep(n - 1, a ^ n, b + 1, new V { a = c.a + 1, s = c.s }) + c.s.Length; }
  [UnmanagedCallersOnly] static long Rev(long x, float y) => Deep(20, x, y, new V { a = 1, s = "r" });
  delegate long DN(long x, float y); static long FromNative(long x, float y) => x * 3 + (long)y;
  static void Loop(int id, Action<int> body, int pause) { int i = 0; while (!stop) { try { body(i); } catch (Exception e) { Bad("thread " + id + ": " + e); if (bad > 100) return; } count[id]++; if (pause > 0) Thread.Sleep(pause); i++; } }
  static int Soak(double minutes) {
    var ts = new List<Thread>(); void Add(int id, int pause, Action<int> b) { var t = new Thread(() => Loop(id, b, pause), 8 << 20) { IsBackground = true }; ts.Add(t); t.Start(); }
    Add(0, 50, i => { var w = Round(i, i % 4 == 0); lock (refs) refs.Add((w, i)); if (i % 20 == 0) { GC.Collect(); GC.WaitForPendingFinalizers(); Alive(); } });
    Add(1, 5, i => Same("dynamic", i % 100, Dyn(i % 100)));
    Add(2, 1, i => Same("compute", i % 10, Compute(i % 10)));
    Add(3, 1, i => Same("async1", i % 10, Asy(i % 10, 4).GetAwaiter().GetResult()));
    Add(4, 2, i => { delegate* unmanaged<long, float, long> f = &Rev; Same("callback", i % 50, f(i % 50, 2.5f)); DN d = FromNative; var p = (delegate* unmanaged<long, float, long>)Marshal.GetFunctionPointerForDelegate(d); Same("delegate", i % 50, p(i % 50, 7.5f)); GC.KeepAlive(d); });
    Add(5, 1, i => { var keep = new object[50]; for (int j = 0; j < 2000; j++) { keep[j % 50] = j % 7 == 0 ? new Fin() : new byte[j % 300]; } if (i % 50 == 0) new byte[200000].AsSpan().Fill(1); GC.KeepAlive(keep); });
    Add(6, 20, i => { var t = new Thread(() => { try { Same("thread", i % 10, Compute(i % 10) + Dyn(3)); } catch (Exception e) { Bad(e.ToString()); } }); t.Start(); t.Join(); });
    var t0 = Stopwatch.StartNew(); var log = new List<(double min, long priv, long ws, long man)>(); double step = Math.Min(1, minutes / 20);
    Console.WriteLine("minute;working set KB;private KB;managed KB;contexts waiting;plugins;dynamic methods;compute;async;callbacks;errors");
    for (int k = 1; t0.Elapsed.TotalMinutes < minutes; k++) { while (t0.Elapsed.TotalMinutes < k * step && bad <= 100) Thread.Sleep(200); var m = Mem(); double min = t0.Elapsed.TotalMinutes; log.Add((min, m.priv, m.ws, m.man)); Console.WriteLine($"{min:F1};{m.ws};{m.priv};{m.man};{Alive()};{count[0]};{count[1]};{count[2]};{count[3]};{count[4]};{bad}"); Console.Out.Flush(); if (bad > 100) break; }
    stop = true; foreach (var t in ts) if (!t.Join(60000)) Bad("a thread doesn't stop"); var w = Stopwatch.StartNew(); while (Alive() > 0 && w.Elapsed.TotalSeconds < 120) { Collect(); Thread.Sleep(20); } int left = Alive(); if (left > 0) Bad(left + " load contexts are not unloaded");
    static double Avg(IEnumerable<long> x) => x.DefaultIfEmpty(0).Average(); int n = log.Count; long G(Func<(double min, long priv, long ws, long man), long> f, int a, int b) => (long)Avg(log.Skip(n * a / 100).Take(Math.Max(1, n * (b - a) / 100)).Select(f));
    foreach (var (name, f) in new (string, Func<(double min, long priv, long ws, long man), long>)[] { ("working set", x => x.ws), ("managed", x => x.man) }) { long a = G(f, 25, 40), b = G(f, 85, 100); bool grow = b > a * 1.2 + 20000; Console.WriteLine($"{name}: 25-40 % of the time {a} KB, last 15 % {b} KB{(grow ? "  GROWS" : "")}"); if (grow) Bad(name + " grows"); }
    Console.WriteLine($"minutes {t0.Elapsed.TotalMinutes:F1}, errors {bad}, finalized {Fin.n}, loads {count[0]}"); return bad == 0 ? 100 : 101; }
  static int Main(string[] a) { plug = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "plug.dll")); return a[0] == "unload" ? Unload(int.Parse(a[1]), int.Parse(a[2])) : Soak(double.Parse(a[1], System.Globalization.CultureInfo.InvariantCulture)); }
}
