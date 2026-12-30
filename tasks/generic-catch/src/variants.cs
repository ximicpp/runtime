using System; using System.Runtime.CompilerServices;
class Ex<T> : Exception { }
static class P { const MethodImplOptions N = MethodImplOptions.NoInlining; static int g;
  [MethodImpl(N)] static void G(int x) { if (x > 0) throw new Ex<string>(); if (x < 0) throw new Exception(); }
  // the try block does nothing, so the JIT removes it; its handler has a try block with a catch of a generic exception type
  [MethodImpl(N)] static int A<T>(int x) { int r = 1; try { } catch (Exception) { try { G(x); } catch (Ex<T>) { r = 9; } } return r; }
  [MethodImpl(N)] static int B<T>(int x) { int r = 1; try { r = 2; } catch (Exception) { try { G(x); } catch (Ex<T>) { r = 9; } } return r; }
  [MethodImpl(N)] static int C<T>(int x) { int r = 1; try { r = 2; } catch (Exception) when (g == 0) { try { G(x); } catch (Ex<T>) { r = 9; } } return r; }
  [MethodImpl(N)] static int D<T>(int x) { int r = 1; if (false) { try { G(x); } catch (Ex<T>) { r = 9; } } return r; }
  [MethodImpl(N)] static bool False() => false; static bool Fa() => false;
  [MethodImpl(N)] static int E<T>(int x) { int r = 1; if (Fa()) { try { G(x); } catch (Ex<T>) { r = 9; } } return r; }
  [MethodImpl(N)] static int F<T>(int x) { int r = 1; if (typeof(T) == typeof(int)) { try { G(x); } catch (Ex<T>) { r = 9; } } return r; }
  static void Main(string[] a) { switch (a[0]) { case "A": Console.WriteLine(A<string>(1)); break; case "B": Console.WriteLine(B<string>(1)); break; case "C": Console.WriteLine(C<string>(1)); break; case "D": Console.WriteLine(D<string>(1)); break; case "E": Console.WriteLine(E<string>(1)); break; default: Console.WriteLine(F<string>(1)); break; } }
}
