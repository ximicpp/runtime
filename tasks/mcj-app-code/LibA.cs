using System.Collections.Generic; using System.Runtime.CompilerServices;
namespace LibA;
public class Derived : SortedSet<int> { public int V = 5; }
public static class Shared
{
    public static int Early() => 1;
    public static int M() => new SortedSet<int> { 1, 2 }.Count;
    public static int Hot(int x) { if (x < 0) { return Cold(); } return x; }
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static int Cold() => new Derived().V;
    public static int UseDerived() => new Derived().V;
}
