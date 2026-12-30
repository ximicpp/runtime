using System; using System.Collections.Generic; using System.Linq; using System.Runtime.CompilerServices;
static class App {
 [MethodImpl(MethodImplOptions.NoInlining)] static int Inlined(int x) => Lib.Version() * 1000 + Lib.Scale(x);
 [MethodImpl(MethodImplOptions.NoInlining)] static int Layout(int n) { var p = new Pair { A = n, B = 2 * n, C = 3 * n }; var a = new Pair[4]; a[2] = p; return a[2].Sum() + Unsafe.SizeOf<Pair>(); }
 [MethodImpl(MethodImplOptions.NoInlining)] static int Virtual(Shape s) => s.Area() * 10 + s.Edge();
 [MethodImpl(MethodImplOptions.NoInlining)] static string Generic(List<string> l, List<int> m) => Lib.Pick(l, 4) + Lib.Pick(m, 5) + Shared(l) + Shared(m);
 [MethodImpl(MethodImplOptions.NoInlining)] static int Shared<T>(ICollection<T> c) => c.Count + typeof(T).Name.Length;
 [MethodImpl(MethodImplOptions.NoInlining)] static int Statics() { Shape.PerThread += 3; Shape.Boxed ??= "x"; return Shape.Count + Shape.PerThread + Lib.Names["two"] + Lib.Far(1); }
 [MethodImpl(MethodImplOptions.NoInlining)] static int OnlyHere(int n) { int s = 0; for (int i = 0; i < n; i++) s += i * i ^ (s >> 3); return s; }
 [MethodImpl(MethodImplOptions.NoInlining)] static int Closures(int n) { Func<int, int> f = x => x + n; return Enumerable.Range(0, 5).Select(f).Where(x => x % 2 == 0).Sum(); }
 [MethodImpl(MethodImplOptions.NoInlining)] static int Catches(object o) { try { return ((string)o).Length; } catch (InvalidCastException) { return -1; } finally { Shape.Count++; } }
 static int Main() {
  int h = 17; 
  for (int r = 0; r < 3; r++) {
   Console.WriteLine($"{Inlined(r)} {Layout(r + 1)} {Virtual(new Square(r + 2))} {Virtual(new Shape())} {Generic(new() { "a", "b", "c" }, new() { 1, 2, 3 })} {Statics()} {OnlyHere(50)} {Closures(r)} {Catches("four")} {Catches(5)}");
  }
  return 100; }
}
