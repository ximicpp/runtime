using System;
using System.Runtime.CompilerServices;
class Program
{
    struct Big { public long A, B, C, D, E, F, G, H; }
    static Func<int, int> s_next;
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Test(int n) { Big big = default; big.A = n; big.H = n; if (n == 0) return 0; int r = s_next(n - 1); return r + (int)(big.A - big.H) + 1; }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Direct(int n) { Big big = default; big.A = n; big.H = n; if (n == 0) return 0; int r = Direct(n - 1); return r + (int)(big.A - big.H) + 1; }
    static void Main(string[] args) { s_next = Test; int depth = 100000; Console.WriteLine(args.Length > 0 ? Direct(depth) : Test(depth)); }
}
