// The library of the workers: ordinary code that throws, creates delegates and asks for their method
using System; using System.Diagnostics; using System.Runtime.CompilerServices;
public class A { [MethodImpl(MethodImplOptions.NoInlining)] public virtual int V(int x) => x; [MethodImpl(MethodImplOptions.NoInlining)] public int I(int x) => x; } public class B : A { public override int V(int x) => x + 1; }
public static class K {
  [MethodImpl(MethodImplOptions.NoInlining)] static void Throw(int d) { if (d > 0) Throw(d - 1); else throw new InvalidOperationException(); }
  static readonly A s_a = new B();
  [MethodImpl(MethodImplOptions.NoInlining)] static Func<int, int> Virt(A a) => a.V;
  [MethodImpl(MethodImplOptions.NoInlining)] static Func<int, int> Inst(A a) => a.I;
  public static int Work(string what, int n) { int bad = 0; for (int i = 0; i < n; i++) switch (what) {
      case "throw": try { Throw(5); bad++; } catch (InvalidOperationException) { } break;
      case "method": if (Inst(s_a).Method.Name.Length != 1) bad++; break;
      case "delegate": if (Virt(s_a)(1) != 2) bad++; break;
      case "trace": if (new StackTrace().FrameCount == 0) bad++; break; } return bad; } }
