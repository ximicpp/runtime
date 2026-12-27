// Deep recursion of interpreted methods. The signatures are unusual on purpose: in the WebAssembly build, compiled code and
// interpreted code call each other through a thunk per signature, and these have none. Expected: exit code 100.
using System;
using System.Runtime.CompilerServices;

public struct S3 { public byte A; public double B; public short C; }
public struct S5 { public long A, B; public float C; public string D; }

public static class WasmDeepRecursion
{
    delegate long D1(int depth, double a, S3 s, float b, byte c);

    static readonly D1 s_static = StaticTarget;
    static int s_finallyCount;
    static bool s_failed;

    [MethodImpl(MethodImplOptions.NoInlining)]
    static long Direct(int depth, double a, S3 s, float b, S5 t)
        => depth == 0 ? (long)(a + s.B + b + t.A + t.D.Length) : Direct(depth - 1, a, s, b, t) + 1;

    [MethodImpl(MethodImplOptions.NoInlining)]
    static long StaticTarget(int depth, double a, S3 s, float b, byte c)
        => depth == 0 ? (long)(a + s.B + b + c) : s_static(depth - 1, a, s, b, c) + 1;

    abstract class Node { public abstract S5 Visit(int depth, S3 s, float f, sbyte q); }

    sealed class NodeA : Node
    {
        public Node Next;
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override S5 Visit(int depth, S3 s, float f, sbyte q)
        {
            if (depth == 0) return new S5 { A = s.A + q, C = f, D = "end" };
            S5 r = Next.Visit(depth - 1, s, f, q);
            r.B++;
            return r;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Throwing(int depth, S3 s, float f, ushort u)
    {
        if (depth == 0) throw new InvalidOperationException("deep");
        try { return Throwing(depth - 1, s, f, u) + 1; }
        finally { s_finallyCount += u; }
    }

    static void Check(string name, bool ok) { Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name}"); if (!ok) s_failed = true; }

    public static int Main()
    {
        var s = new S3 { A = 1, B = 2.5, C = 3 };
        var t = new S5 { A = 10, D = "abcd" };
        foreach (int depth in new[] { 100, 1500, 2100, 2600 }) // 32-bit: the 64 KB of frames are used up after 2,048 calls
        {
            Check($"direct {depth}", Direct(depth, 1.5, s, 2f, t) == depth + 20);
            Check($"static delegate {depth}", StaticTarget(depth, 1.5, s, 2f, 4) == depth + 10);
            var a = new NodeA(); var b = new NodeA { Next = a }; a.Next = b;
            S5 r = a.Visit(depth, s, 7f, 5);
            Check($"virtual {depth}", r.A == 6 && r.B == depth && r.C == 7f && r.D == "end");
            s_finallyCount = 0;
            try { Throwing(depth, s, 1f, 1); Check($"exception {depth}", false); }
            catch (InvalidOperationException) { Check($"exception {depth}", s_finallyCount == depth); }
        }
        return s_failed ? 1 : 100;
    }
}
