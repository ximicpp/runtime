// Problem 1: an addition with an overflow check must throw.
using System; using System.Runtime.CompilerServices;
static class Overflow {
    [MethodImpl(MethodImplOptions.NoInlining)] static int CheckedAdd(int a, int b) => checked(a + b);
    static int Main() {
        string s; try { s = "no exception, result " + CheckedAdd(int.MaxValue, 1); } catch (OverflowException) { s = "OverflowException"; }
        Console.WriteLine($"checked(int.MaxValue + 1): {s}"); return s == "OverflowException" ? 100 : 1;
    }
}
