// Depth.dll SHAPE FILE: recursion without end on the main thread (standard stack). FILE gets the depth reached; the process ends with a stack overflow, as it should.
using System; using System.Collections.Generic; using System.IO; using System.IO.MemoryMappedFiles; using System.Runtime.CompilerServices;
interface IStep { int Step(int n); }
class Step1 : IStep { public IStep Next; public int Step(int n) => Depth.Set(n) + Next.Step(n + 1) + 1; }
struct Five { public long A, B, C, D; public object O; }
static unsafe class Depth
{
    static long* s_p; static object s_o = "x";
    public static int Set(int n) { *s_p = n; return n; }
    static int Plain(int n, long a, string s) { *s_p = n; return Plain(n + 1, a * 3 + n, s) + s.Length; }
    static Five Structs(int n, Five x, double d) { *s_p = n; Five y = Structs(n + 1, new Five { A = x.B, B = x.A + n, O = s_o }, d * 0.5); y.C += n; return y; }
    // List.ForEach is compiled code: each level adds the native frame of the interpreter's loop
    static int ThroughCompiled(int n, List<int> l) { *s_p = n; int r = 0; l.ForEach(x => r += x + ThroughCompiled(n + 1, l)); return r; }
    static int ThroughDelegate(int n, Func<int, int> f) { *s_p = n; return f(n + 1) + 1; }
    static int InFinally(int n) { *s_p = n; int r = 1; try { r += n; } finally { r += InFinally(n + 1); } return r; }
    static int InCatch(int n) { *s_p = n; int r = 1; try { throw new Exception(); } catch (Exception) { r += InCatch(n + 1); } return r; }
    static T Generic<T>(int n, T t) { *s_p = n; T r = Generic(n + 1, t); s_o = r; return r; }
    static int Locals(int n) { *s_p = n; long a = n, b = n * 2, c = n * 3; int* m = stackalloc int[16]; m[n & 15] = n; int r = Locals(n + 1); return r + (int)(a + b + c) + m[n & 15]; }
    static int Main(string[] args)
    {
        using var file = MemoryMappedFile.CreateFromFile(args[1], FileMode.Create, null, 4096); using var view = file.CreateViewAccessor();
        byte* p = null; view.SafeMemoryMappedViewHandle.AcquirePointer(ref p); s_p = (long*)p;
        switch (args[0])
        {
            case "plain": return Plain(1, 1, "ab");
            case "structs": return (int)Structs(1, default, 1).C;
            case "compiled": return ThroughCompiled(1, new List<int> { 1 });
            case "delegate": { Func<int, int> f = null; f = n => ThroughDelegate(n, f); return f(1); }
            case "interface": { Step1 a = new(), b = new() { Next = a }; a.Next = b; return a.Step(1); }
            case "finally": return InFinally(1);
            case "catch": return InCatch(1);
            case "generic": return Generic(1, "s").Length;
            case "locals": return Locals(1);
        }
        return 2;
    }
}
