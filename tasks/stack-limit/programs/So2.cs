// So2 without the helper Down: its direct call checks the stack limit and hides the missing check of the delegate call.
// Attacks on number 2: every way into an interpreted method when the interpreter stack is full. So2 <shape> <main|thread> [depth]
// Without a depth the recursion is endless: the process has to print "Stack overflow" with a stack trace. With a depth it has to return, 100 = right.
using System; using System.Reflection.Emit; using System.Runtime.CompilerServices; using System.Threading; using System.Threading.Tasks;
class Vt : IT { public int Go(int n) => n >= So2.limit ? n : So2.open(this, n + 1) + 1; }
static class So2
{
    const MethodImplOptions NI = MethodImplOptions.NoInlining; public static int limit = int.MaxValue;
    static Func<int, int> f; static Func<int, int> g; static DH dh; static DM dm; public static DO open = (DO)Delegate.CreateDelegate(typeof(DO), typeof(IT).GetMethod("Go")); static Func<int, Task<int>> fa; static Action<int> act; static int deep;
    [MethodImpl(NI)] static int Stat(int n) => (n >= limit) ? n : f(n + 1) + 1;
    class C { public int K; [MethodImpl(NI)] public int M(int n) => (n >= limit) ? n : f(n + K) + 1; }
    [MethodImpl(NI)] static int Frame(int n) { unsafe { long a0 = n, a1 = n + 1, a2 = n + 2, a3 = n + 3; Mid m = new() { A = n, O = f }; Mid k = m; k.B = 5; int r = (n >= limit) ? n : f(n + 1) + 1; return r + (int)(a0 + a1 + a2 + a3 - 4L * n - 6 + k.A - n + k.B - 5) + (m.O == f ? 0 : 1000000); } }  // a larger frame
    [MethodImpl(NI)] static int HugeF(int n, Huge h) => (n >= limit) ? n : dh(n + 1, h) + 1; [MethodImpl(NI)] static int HugeL(int n, Huge h) => (n >= limit) ? n : Lib.CallH(dh, n + 1, h) + 1; [MethodImpl(NI)] static int MidL(int n, Mid h) => (n >= limit) ? n : Lib.CallM(dm, n + 1, h) + 1;
    [MethodImpl(NI)] static int Two(int n) => (n >= limit) ? n : g(n + 1) + 1; [MethodImpl(NI)] static int Two2(int n) => (n >= limit) ? n : f(n + 1) + 1;
    [MethodImpl(NI)] static void Multi(int n) { deep = Math.Max(deep, n); if (!(n >= limit)) act(n + 1); } static void Nop(int n) { }
    [MethodImpl(NI)] static int Eh(int n) { try { return (n >= limit) ? n : f(n + 1) + 1; } finally { deep++; } } [MethodImpl(NI)] static int Filt(int n) { try { throw new InvalidOperationException(); } catch (InvalidOperationException) when (Run(n)) { return last; } } static int last; static bool Run(int n) { last = (n >= limit) ? n : f(n + 1) + 1; return true; }
    [MethodImpl(NI)] static async Task<int> Sync(int n) => (n >= limit) ? n : await fa(n + 1) + 1;  // overflows while it calls
    static TaskCompletionSource tcs; [MethodImpl(NI)] static async Task<int> Chain(int n) { if (n >= limit) { await tcs.Task; return n; } int r = await fa(n + 1); long a = r, b = a + 1, c = b + 1; return (int)(a + b + c - 2 * a - 3) + 1; }
    [MethodImpl(NI)] static async Task<int> Resume(int n) { var t = new TaskCompletionSource(); var u = Inner(t, n); t.SetResult(); return await u; }  // resumes inside of a resume
    [MethodImpl(NI)] static async Task<int> Inner(TaskCompletionSource t, int n) { Mid m = new() { A = n, H = 7 }; await t.Task; if (n >= limit) return n; int r = await Resume(n + 1); return r + 1 + (int)(m.A + m.H - n - 7); }
    static Func<int, int> Dyn() { var d = new DynamicMethod("DynSo2", typeof(int), new[] { typeof(object), typeof(int) }, typeof(So2).Module, true); var i = d.GetILGenerator(); var go = i.DefineLabel(); i.Emit(OpCodes.Ldarg_1); i.Emit(OpCodes.Ldsfld, typeof(So2).GetField("limit")); i.Emit(OpCodes.Blt, go); i.Emit(OpCodes.Ldarg_1); i.Emit(OpCodes.Ret); i.MarkLabel(go); i.Emit(OpCodes.Ldsfld, typeof(So2).GetField("f", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)); i.Emit(OpCodes.Ldarg_1); i.Emit(OpCodes.Ldc_I4_1); i.Emit(OpCodes.Add); i.Emit(OpCodes.Callvirt, typeof(Func<int, int>).GetMethod("Invoke")); i.Emit(OpCodes.Ldc_I4_1); i.Emit(OpCodes.Add); i.Emit(OpCodes.Ret); return (Func<int, int>)d.CreateDelegate(typeof(Func<int, int>), new object()); }
    static Func<int, int> Tail() { var d = new DynamicMethod("TailSo2", typeof(int), new[] { typeof(object), typeof(int) }, typeof(So2).Module, true); var i = d.GetILGenerator(); var go = i.DefineLabel(); i.Emit(OpCodes.Ldarg_1); i.Emit(OpCodes.Ldc_I4, 3000000); i.Emit(OpCodes.Blt, go); i.Emit(OpCodes.Ldarg_1); i.Emit(OpCodes.Ret); i.MarkLabel(go); i.Emit(OpCodes.Ldsfld, typeof(So2).GetField("f", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)); i.Emit(OpCodes.Ldarg_1); i.Emit(OpCodes.Ldc_I4_1); i.Emit(OpCodes.Add); i.Emit(OpCodes.Tailcall); i.Emit(OpCodes.Callvirt, typeof(Func<int, int>).GetMethod("Invoke")); i.Emit(OpCodes.Ret); return (Func<int, int>)d.CreateDelegate(typeof(Func<int, int>), new object()); }
    static int Go(string s) { Huge h = default; Mid m = new() { O = "m" };
        switch (s) { case "static": f = Stat; return f(0); case "instance": f = new C { K = 1 }.M; return f(0); case "frame": f = Frame; return f(0); case "open": return open(new Vt(), 0); case "two": f = Two; g = Two2; return f(0); case "lambda": f = n => (n >= limit) ? n : f(n + 1) + 1; return f(0);
            case "huge": dh = HugeF; return dh(0, h); case "hugelib": dh = HugeL; return dh(0, h); case "midlib": dm = MidL; return dm(0, m); case "lib": f = n => (n >= limit) ? n : Lib.Call(f, n + 1) + 1; return f(0); case "multi": act = Nop; act += Multi; act += Nop; act(0); return deep; case "eh": f = Eh; return f(0); case "filter": f = Filt; return f(0); case "dynamic": f = Dyn(); return f(0); case "tail": f = Tail(); return f(0) == 3000000 ? -5 : 0;
            case "sync": fa = Sync; return fa(0).Result; case "chain": fa = Chain; tcs = new(); var t = fa(0); tcs.SetResult(); return t.Result; case "resume": return Resume(0).Result; } return -1; }
    static int Main(string[] a)
    {
        if (a.Length > 2) limit = int.Parse(a[2]); int r = -2; if (a[1] == "main") r = Go(a[0]); else { var t = new Thread(() => r = Go(a[0]), 16 << 20); t.Start(); t.Join(); }
        int want = a[0] switch { "tail" => -5, "multi" or "huge" when limit == int.MaxValue => r, "multi" => limit, "hugelib" or "midlib" or "lib" => 3 * limit, _ => 2 * limit }; if (a[0] == "hugelib" || a[0] == "midlib" || a[0] == "lib") want = limit + 2 * limit; Console.WriteLine($"{a[0]} returned {r}, want {want}"); return r == want ? 100 : 101;
    }
}
