using System; using System.Runtime.CompilerServices;
interface I { int V(int a); } class B : I { public virtual int V(int a) => a + 1; } class D : B { public override int V(int a) => a * 3; }
static class P {
  [MethodImpl(MethodImplOptions.NoInlining)] static int Known(B b, int a) => ((I)b).V(a);
  [MethodImpl(MethodImplOptions.NoInlining)] static int KnownArg(B b, int a) { I i = b; return i.V(a) + i.V(a + 1); }
  static int Main() { Console.WriteLine(Known(new B(), 5) + " " + Known(new D(), 5) + " " + KnownArg(new D(), 7)); return 100; } }
