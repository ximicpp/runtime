// Debug-built C#: step through nested calls and compare the interpreter with the JIT.
using System;
using System.Runtime.CompilerServices;
struct S { public int a, b; public S(int s) { this = default; a = M.Int(s); b = M.Int(s + 1); } }
static class M
{
    public static int Int(int s) => unchecked(s * 31 + 7);
    public static S Make(int s) => new S(s);
    static int Main()
    {
        int total = 0;
        for (int i = 0; i < 30; i++)
        {
            S s = M.Make(i);
            total += s.a + s.b;
        }
        Console.WriteLine(total);
        return 100;
    }
}
