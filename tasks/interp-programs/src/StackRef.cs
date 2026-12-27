// Interpreted code calls compiled code with structs that are passed by reference as the fifth or a later argument (Windows x64).
// DOTNET_Interpreter=StackRef:* selects this assembly. Exit code 100 = right.
using System; using System.Runtime.CompilerServices;
public static class StackRef {
    [MethodImpl(MethodImplOptions.NoInlining)] static long Run(int n) {
        long sum = 0;
        for (int i = 0; i < n; i++) {
            Three x = new Three { A = i, B = i + 1, C = i + 2 }; Large y = new Large { A = i, D = 4, G = 7, H = 8, I = i };
            WithReference r = new WithReference { S = "abc", A = i, B = 2 };
            sum += Target.Fifth(1, 2, 3, i, x);
            sum += Target.FifthAndSeventh(i, 2.0, 3, 4, x, 5, y);
            sum += Target.Reference(1, 2, 3, i, r, r);
            Three t = Target.Buffer(1, 2, i, x, y); sum += t.A + t.B * 3 + t.C * 5;
            sum += Target.Many(1, 2, 3, i, x, t, x, y, y);
        }
        return sum;
    }
    static long Expected(int n) {
        long sum = 0;
        for (int i = 0; i < n; i++) {
            long w = i + (i + 1) * 3L + (i + 2) * 5L;
            sum += 6 + i + w; sum += i + 2 + 3 + 4 + w + 5 + i + i * 7L; sum += 6 + i + 3 + i + 9 + 10;
            long ta = 1 + i, tb = 2 + i + 1, tc = i + i + 2 + 8; sum += ta + tb * 3 + tc * 5;
            sum += 6 + i + i + tb * 3 + (i + 2) * 5L + 28 + 77;
        }
        return sum;
    }
    static int Main() { for (int k = 0; k < 200; k++) { long a = Run(50), e = Expected(50); if (a != e) { Console.WriteLine($"WRONG {a} {e}"); return 101; } } Console.WriteLine("PASS"); return 100; }
}
