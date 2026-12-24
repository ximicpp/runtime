// One call site for each kind of static helper in precompiled code; returns 100 if every value is right on every call
using System; using System.Runtime.CompilerServices;
class Trig { static Trig() { Holder.Ran++; } [MethodImpl(MethodImplOptions.NoInlining)] public static int M(int i) => i + 1; }
static class Holder { public static int Ran; }
static class Prim { public static int X; public static long Y; static Prim() { X = 41; Y = 1L << 40; } }
static class Ref { public static string S; static Ref() { S = "s" + Environment.ProcessId; } }
class Gen<T> { public static T[] A = new T[3]; public static int N = typeof(T).Name.Length; [MethodImpl(MethodImplOptions.NoInlining)] public static int Get() => A.Length + N; }
static class Program {
 const MethodImplOptions NI = MethodImplOptions.NoInlining;
 [MethodImpl(NI)] static decimal Dec() => decimal.MaxValue; [MethodImpl(NI)] static DateTime Dt() => DateTime.MaxValue; [MethodImpl(NI)] static Guid G() => Guid.Empty; [MethodImpl(NI)] static TimeSpan Ts() => TimeSpan.MaxValue;
 [MethodImpl(NI)] static string E() => string.Empty; [MethodImpl(NI)] static Type[] Et() => Type.EmptyTypes; [MethodImpl(NI)] static bool Le() => BitConverter.IsLittleEndian;
 [MethodImpl(NI)] static int P() => Prim.X; [MethodImpl(NI)] static long P2() => Prim.Y; [MethodImpl(NI)] static string R() => Ref.S; [MethodImpl(NI)] static int T(int i) => Trig.M(i);
 static int Main(string[] a) { int n = a.Length > 0 ? int.Parse(a[0]) : 100000, bad = 0; string r = "s" + Environment.ProcessId;
  for (int i = 0; i < n; i++) {
   if (Dec() != 79228162514264337593543950335m) bad++; if (Dt().Ticks != 3155378975999999999) bad++; if (G() != new Guid()) bad++; if (Ts().Ticks != long.MaxValue) bad++;
   if (E() != "") bad++; if (Et().Length != 0) bad++; if (!Le()) bad++; if (P() != 41 || P2() != 1L << 40) bad++; if (R() != r) bad++; if (T(i) != i + 1) bad++;
   if (Gen<string>.Get() != 9 || Gen<int>.Get() != 8 || Gen<object>.Get() != 9) bad++; if (i % (n / 20 + 1) == 0) GC.Collect(); }
  if (Holder.Ran != 1) bad++; Console.WriteLine("bad " + bad); return bad == 0 ? 100 : 1; } }
