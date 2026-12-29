// Problem 2: a conditional branch whose false target isn't the next block. Same code as src/tests/JIT/CodeGenBringUpTests/Switch.cs.
using System; using System.Runtime.CompilerServices;
static class Branch {
    [MethodImpl(MethodImplOptions.NoInlining)] static int Sum() {
        int sum = 0;
        for (int i = 2; i < 5; i++) {
            switch (i) { case 2: sum += i; break; case 3: sum += i; break; default: sum -= 5; break; }
        }
        return sum;
    }
    static int Main() { int r = Sum(); Console.WriteLine($"2 + 3 - 5 = {r}"); return r == 0 ? 100 : 1; }
}
