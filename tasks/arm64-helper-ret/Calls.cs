using System; using System.Collections.Generic; using System.Diagnostics; using System.Globalization; using System.Runtime.CompilerServices; using System.Text;
static class I { public static int X; static I() { X = Environment.ProcessId | 1; } }
static class O { public static object X; static O() { X = new object(); } }
struct V { public long A, B; } static class Vs { public static V X; static Vs() { X.A = Environment.ProcessId; } }
public static class Program {
 const MethodImplOptions N = MethodImplOptions.NoInlining;
 static readonly Dictionary<int, object> d = new(); static readonly Dictionary<string, object> ds = new(); static readonly string[] keys = new string[128]; static readonly char[] buf = new char[64];
 [MethodImpl(N)] static int Nothing(int i) => i;
 [MethodImpl(N)] static int StaticInt(int i) => I.X + i;
 [MethodImpl(N)] static object StaticObj() => O.X;
 [MethodImpl(N)] static long StaticStruct() => Vs.X.A;
 static long LNothing(int n) { long s = 0; for (int i = 0; i < n; i++) s += Nothing(i); return s; }
 static long LStaticInt(int n) { long s = 0; for (int i = 0; i < n; i++) s += StaticInt(i); return s; }
 static long LStaticObj(int n) { long s = 0; for (int i = 0; i < n; i++) if (StaticObj() != null) s++; return s; }
 static long LStaticStruct(int n) { long s = 0; for (int i = 0; i < n; i++) s += StaticStruct(); return s; }
 static long LDictInt(int n) { var x = d; long s = 0; for (int i = 0; i < n; i++) if (x.TryGetValue((i & 127) * 3, out var v)) s++; return s; }
 static long LDictString(int n) { var x = ds; var k = keys; long s = 0; for (int i = 0; i < n; i++) if (x.TryGetValue(k[i & 127], out var v)) s++; return s; }
 static long LIntFormat(int n) { var b = buf; long s = 0; for (int i = 0; i < n; i++) { (1000 + (i & 1023)).TryFormat(b, out int w, "N0"); s += w; } return s; }
 static long LIntParse(int n) { long s = 0; for (int i = 0; i < n; i++) s += int.Parse("12345"); return s; }
 static long LCulture(int n) { long s = 0; for (int i = 0; i < n; i++) if (CultureInfo.CurrentCulture != null) s++; return s; }
 static long LUtf8(int n) { long s = 0; for (int i = 0; i < n; i++) s += Encoding.UTF8.GetByteCount("hello world"); return s; }
 static long LToUpper(int n) { long s = 0; for (int i = 0; i < n; i++) s += "hello".ToUpperInvariant().Length; return s; }
 static readonly (string, Func<int, long>)[] All = { ("Nothing", LNothing), ("StaticInt", LStaticInt), ("StaticObj", LStaticObj), ("StaticStruct", LStaticStruct), ("DictInt", LDictInt), ("DictString", LDictString), ("IntFormat", LIntFormat), ("IntParse", LIntParse), ("Culture", LCulture), ("Utf8", LUtf8), ("ToUpper", LToUpper) };
 static double Measure(Func<int, long> f, int n, int samples) { var t = new double[samples]; for (int k = 0; k < samples; k++) { long a = Stopwatch.GetTimestamp(); f(n); t[k] = (Stopwatch.GetTimestamp() - a) * 1e9 / Stopwatch.Frequency / n; } Array.Sort(t); return t[samples / 2]; }
 // One case per process: "first" is measured right after the first call, "later" after a second of the same calls
 static int Main(string[] a) {
  for (int i = 0; i < 128; i++) { d[i * 3] = "a"; ds[keys[i] = "key" + i] = "a"; }
  foreach (var (name, f) in All) { if (name != a[0]) continue;
   f(200); double first = Measure(f, 20000, 41); if (a.Length > 1) { Console.WriteLine($"{name}\t{first.ToString("F3", CultureInfo.InvariantCulture)}"); continue; } var w = Stopwatch.StartNew(); while (w.ElapsedMilliseconds < 1000) { f(20000); if (w.ElapsedMilliseconds % 50 == 0) System.Threading.Thread.Sleep(1); } double later = Measure(f, 20000, 101);
   Console.WriteLine($"{name}\t{first.ToString("F3", CultureInfo.InvariantCulture)}\t{later.ToString("F3", CultureInfo.InvariantCulture)}"); }
  return 0; } }
