// candidates: zeroed locals, UnmanagedCallersOnly, DynamicMethod, long loop beside a GC
using System; using System.Diagnostics; using System.Reflection.Emit; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Threading;
static unsafe class More {
    // leaves numbers on the stack of the interpreter
    [MethodImpl(MethodImplOptions.NoInlining)] static int Dirty(int a) { int b = a + 7, c = b + a, d = c + b, e = d + c, f = e + d, g = f + e; for (int i = 0; i < a; i++) { b += c; c += d; d += e; e += f; f += g; g += b; } return b + c + d + e + f + g; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int Unset() { int x; Unsafe.SkipInit(out x); return x; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int UnsetIf(int a) { int x; Unsafe.SkipInit(out x); if (a > 5) x = a; return x + 1; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int UnsetLoop(int n) { int x, s; Unsafe.SkipInit(out x); Unsafe.SkipInit(out s); for (int i = 0; i < n; i++) { s += x; x = i; } return s; }
    static int Inner(int a) { int x; Unsafe.SkipInit(out x); if (a > 5) x = a; return x; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int UnsetInlined(int a) { int s = 0; for (int i = 0; i < 4; i++) s += Inner(a + i); return s; }
    [UnmanagedCallersOnly] static int Unmanaged(int a, int b) => a + b;
    [MethodImpl(MethodImplOptions.NoInlining)] static int Spin(int n) { int s = 0; for (int i = 0; i < n; i++) { s += i; if (s == 77) s += 3; } return s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int Spin2(int n) { int s = 0, i = 0; while (true) { if (i >= n) break; i++; if (s > 5) { s += 2; continue; } s++; } return s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int Spin3(int n) { int s = 0; do { n += -1; s += n; } while (n > 0); return s; }
    static int fail;
    static void Is(string name, long got, long want) { bool ok = got == want; if (!ok) fail++; Console.WriteLine($"{(ok ? "ok   " : "WRONG")} {name}: {got}, expected {want}"); }
    static int Main() {
        for (int k = 0; k < 3; k++) {
            Dirty(5); Is("unset local", Unset(), 0); Dirty(5); Is("unset if", UnsetIf(1), 1); Dirty(6); Is("unset if set", UnsetIf(9), 10); Dirty(7); Is("unset loop", UnsetLoop(5), 0 + 0 + 1 + 2 + 3); Dirty(8); Is("unset inlined", UnsetInlined(1), 0);
        }
        var dm = new DynamicMethod("Dyn", typeof(int), new[] { typeof(int) }); var il = dm.GetILGenerator(); var v = il.DeclareLocal(typeof(int)); il.Emit(OpCodes.Ldloc, v); il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Add); il.Emit(OpCodes.Ret);
        var dyn = dm.CreateDelegate<Func<int, int>>(); for (int k = 0; k < 3; k++) { Dirty(9); Is("dynamic method, unset local", dyn(4), 4); }
        delegate* unmanaged<int, int, int> u = &Unmanaged; for (int k = 0; k < 3; k++) Is("UnmanagedCallersOnly", u(3, 4), 7);
        foreach (var (name, f) in new (string, Func<int, int>)[] { ("Spin", Spin), ("Spin2", Spin2), ("Spin3", Spin3) }) {
            f(3); bool started = false, done = false; var t = new Thread(() => { Volatile.Write(ref started, true); f(1000000000); Volatile.Write(ref done, true); }) { IsBackground = true }; t.Start(); while (!Volatile.Read(ref started)) Thread.Yield(); Thread.Sleep(50);
            var w = Stopwatch.StartNew(); GC.Collect(); double ms = w.Elapsed.TotalMilliseconds; bool d = Volatile.Read(ref done); Is($"GC beside {name} ({(d ? "loop had ended" : "loop still runs")}) under 300 ms", ms < 300 ? 1 : 0, 1);
        }
        Console.WriteLine(fail == 0 ? "PASS" : $"{fail} wrong"); return fail == 0 ? 100 : 1;
    }
}
