using System; using System.Runtime.CompilerServices; using System.Threading;
class T { [ThreadStatic] static int t; [ThreadStatic] static string s; int v;
 [MethodImpl(MethodImplOptions.NoInlining)] static int Get() { return t; }
 [MethodImpl(MethodImplOptions.NoInlining)] static void Set(int x) { t = x; }
 [MethodImpl(MethodImplOptions.NoInlining)] static int Loop(int n) { int r = 0; for (int i = 0; i < n; i++) { t += i; r += t; } return r; }
 [MethodImpl(MethodImplOptions.NoInlining)] static string Str() { return s; }
 virtual public int V(int a) => a + 1; class U : T { public override int V(int a) => a + 2; } T next;
 [MethodImpl(MethodImplOptions.NoInlining)] static int Virt(T a) { return a.next.V(3) + a.next.next.V(4); }
 [MethodImpl(MethodImplOptions.NoInlining)] static byte Sat(double d) { return (byte)d; }
 [MethodImpl(MethodImplOptions.NoInlining)] static int Cas(ref int a) { return Interlocked.CompareExchange(ref a, 3, 2) + Interlocked.Add(ref a, 5) + Interlocked.Exchange(ref a, 1); }
 static int Main() { bool ok = true; void C(string n, object a, object b) { bool e = Equals(a, b); ok &= e; Console.WriteLine($"{(e ? "ok   " : "WRONG")} {n}: {a}, expected {b}"); }
  Set(5); C("get", Get(), 5); C("loop", Loop(4), 5 + 6 + 8 + 11); s = "x"; C("str", Str(), "x"); var o = new T { next = new U { next = new T() } }; C("virtual", Virt(o), 5 + 5); C("sat", Sat(300.7), (byte)255); int q = 2; C("cas", Cas(ref q), 2 + 8 + 8);
  return ok ? 100 : 1; } }
