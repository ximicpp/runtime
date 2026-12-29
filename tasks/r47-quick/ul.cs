using System; using System.Diagnostics; using System.Reflection; using System.Reflection.Emit; using System.Runtime.CompilerServices; using System.Threading;
public static class UnloadLate {
  [MethodImpl(MethodImplOptions.NoInlining)] static WeakReference Make(int n) {
    var ab = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("C"), AssemblyBuilderAccess.RunAndCollect); var tb = ab.DefineDynamicModule("M").DefineType("T"); var c = typeof(InvalidOperationException).GetConstructor(Type.EmptyTypes);
    for (int i = 0; i < n; i++) { var m = tb.DefineMethod("Throw" + i, MethodAttributes.Public | MethodAttributes.Static, typeof(void), Type.EmptyTypes); m.SetImplementationFlags(MethodImplAttributes.NoInlining); var il = m.GetILGenerator(); il.Emit(OpCodes.Newobj, c); il.Emit(OpCodes.Throw); }
    Type t = tb.CreateType();
    for (int i = 0; i < n; i++) { var a = t.GetMethod("Throw" + i).CreateDelegate<Action>(); try { a(); } catch (InvalidOperationException e) { if (!e.ToString().Contains("T.Throw" + i + "()")) Console.WriteLine("BAD"); } }
    return new WeakReference(t); }
  public static int Main(string[] a) {
    int late = 0, leak = 0; double worst = 0; int rounds = int.Parse(a[0]);
    for (int r = 0; r < rounds; r++) { var w = Make(r % 2 == 0 ? 257 : 17); int k = 0; for (; w.IsAlive && k < 10; k++) { GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); }
      if (w.IsAlive) { late++; long s = Stopwatch.GetTimestamp(); while (w.IsAlive && Stopwatch.GetElapsedTime(s).TotalSeconds < 20) { Thread.Sleep(1); GC.Collect(); GC.WaitForPendingFinalizers(); k++; }
        double ms = Stopwatch.GetElapsedTime(s).TotalMilliseconds; if (w.IsAlive) leak++; else worst = Math.Max(worst, ms); } }
    Console.WriteLine($"rounds {rounds} alive after 10 attempts {late} never released {leak} longest wait ms {worst:F1}"); return leak == 0 ? 100 : 101; } }
