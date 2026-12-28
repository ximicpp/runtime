// J.exe seconds loaders workers what : loads, calls and unloads a small library on some threads, while other threads do ordinary things that look up code addresses.
using System; using System.IO; using System.Reflection; using System.Runtime.CompilerServices; using System.Runtime.Loader; using System.Threading; using System.Diagnostics;
class J {
  static byte[][] s_im = new byte[2][]; static volatile bool s_stop; static long s_loads, s_work; 
  [MethodImpl(MethodImplOptions.NoInlining)] static void LoadOne(int k) {
    var alc = new AssemblyLoadContext("l", true); Type t = alc.LoadFromStream(new MemoryStream(s_im[k & 1])).GetType("Plug");
    var f = t.GetMethod("Direct").CreateDelegate<Func<int, int>>(); f(1); int n = (int)t.GetMethod("N").Invoke(null, null); var p = new IntPtr[n]; t.GetMethod("P").CreateDelegate<Action<IntPtr[]>>()(p); alc.Unload(); }
  static void Loader() { int k = 0; while (!s_stop) { LoadOne(k++); Interlocked.Increment(ref s_loads); if (k % 4 == 0) { GC.Collect(); GC.WaitForPendingFinalizers(); } } }
  // Every worker has its own copy of the library K and takes a new one now and then, like an application with several plugins
  [MethodImpl(MethodImplOptions.NoInlining)] static void WorkOnce(string what, byte[] im) { var alc = new AssemblyLoadContext("k", true); var w = alc.LoadFromStream(new MemoryStream(im)).GetType("K").GetMethod("Work").CreateDelegate<Func<string, int, int>>();
    for (int i = 0; i < 40 && !s_stop; i++) { if (w(what, 50) != 0) throw new Exception("wrong"); Interlocked.Add(ref s_work, 50); } alc.Unload(); }
  static void Work(string what) { byte[] im = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "K.dll")); while (!s_stop) WorkOnce(what, im); }
  static int Main(string[] a) {
    string d = AppContext.GetData("LIBS") as string ?? Environment.GetEnvironmentVariable("LIBS")!; s_im[0] = File.ReadAllBytes(d + "/l0.dll"); s_im[1] = File.ReadAllBytes(d + "/l1.dll");
    var ts = new System.Collections.Generic.List<Thread>(); for (int i = 0; i < int.Parse(a[1]); i++) ts.Add(new Thread(Loader)); for (int i = 0; i < int.Parse(a[2]); i++) ts.Add(new Thread(() => Work(a[3])));
    foreach (var t in ts) t.Start(); Thread.Sleep(int.Parse(a[0]) * 1000); s_stop = true; foreach (var t in ts) t.Join(); Console.WriteLine($"{a[3]}: libraries {s_loads}, work {s_work}, done"); return 0; } }
