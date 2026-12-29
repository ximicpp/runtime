// lit.cs: litmus tests for volatile accesses. lit.dll [SECONDS per case] [only names that contain X]
// Two threads run the two halves of a case on many cells. A case that ends in "!" may show the forbidden result: it proves that the test sees reordering.
using System; using System.Diagnostics; using System.Reflection.Emit; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Threading;
public unsafe class Lit
{
    public delegate void Side(int* x, int* y, int* rx, int* ry, int n);
    // Each cell uses two cache lines, x and y, on different pages and in a mixed order, so that one of the two accesses often misses the cache
    const int N = 4096, Stride = 64 / 4 * 3; static readonly int Bytes = N * Stride * 4;
    static int* X, Y, R1, R2; static int s_round, s_doneA, s_doneB, s_ready; static long s_sum; static volatile bool s_stop;
    static int At(int i) => (int)((uint)(i * 1103) % N) * Stride;

    // ---- writers (x first, then y) and readers (y first, then x)
    static void WPlain(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); x[k] = 1; y[k] = 1; } }
    static void RPlain(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); int v, t = 0; do v = y[k]; while (v == 0 && ++t < 100); a[i] = v; b[i] = x[k]; } }
    static void WVol(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); x[k] = 1; Volatile.Write(ref y[k], 1); } }
    static void RVol(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); int v, t = 0; do v = Volatile.Read(ref y[k]); while (v == 0 && ++t < 100); a[i] = v; b[i] = x[k]; } }
    struct F { public volatile int V; } struct F1 { public volatile byte V; } struct F4 { public volatile float V; }
    static void WFld(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); x[k] = 1; ((F*)(y + k))->V = 1; } }
    static void RFld(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); int v, t = 0; do v = ((F*)(y + k))->V; while (v == 0 && ++t < 100); a[i] = v; b[i] = x[k]; } }
    static void WFld1(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); x[k] = 1; ((F1*)(y + k))->V = 1; } }
    static void RFld1(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); int v, t = 0; do v = ((F1*)(y + k))->V; while (v == 0 && ++t < 100); a[i] = v; b[i] = x[k]; } }
    static void WFld4(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); x[k] = 1; ((F4*)(y + k))->V = 1; } }
    static void RFld4(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); int v, t = 0; do v = (int)((F4*)(y + k))->V; while (v == 0 && ++t < 100); a[i] = v; b[i] = x[k]; } }
    static void WBar(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); x[k] = 1; Volatile.WriteBarrier(); y[k] = 1; } }
    static void RBar(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); int v, t = 0; do v = y[k]; while (v == 0 && ++t < 100); a[i] = v; Volatile.ReadBarrier(); b[i] = x[k]; } }
    static void WFull(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); x[k] = 1; Interlocked.MemoryBarrier(); y[k] = 1; } }
    static void RFull(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); int v, t = 0; do v = y[k]; while (v == 0 && ++t < 100); a[i] = v; Interlocked.MemoryBarrier(); b[i] = x[k]; } }
    // ---- load buffering: read one, then write the other
    static void L1(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); a[i] = x[k]; Volatile.Write(ref y[k], 1); } }
    static void L2(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); b[i] = Volatile.Read(ref y[k]); x[k] = 1; } }
    // ---- store buffering: write one, then read the other
    static void S1V(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); Volatile.Write(ref x[k], 1); a[i] = Volatile.Read(ref y[k]); } }
    static void S2V(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); Volatile.Write(ref y[k], 1); b[i] = Volatile.Read(ref x[k]); } }
    static void S1F(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); x[k] = 1; Interlocked.MemoryBarrier(); a[i] = y[k]; } }
    static void S2F(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); y[k] = 1; Interlocked.MemoryBarrier(); b[i] = x[k]; } }
    static void S1X(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); Interlocked.Exchange(ref x[k], 1); a[i] = Volatile.Read(ref y[k]); } }
    static void S2X(int* x, int* y, int* a, int* b, int n) { for (int i = 0; i < n; i++) { int k = At(i); Interlocked.Exchange(ref y[k], 1); b[i] = Volatile.Read(ref x[k]); } }

    // ---- the same with IL that C# doesn't have
    static Side Emit(string kind, bool vol)
    {
        var m = new DynamicMethod(kind, null, new[] { typeof(int*), typeof(int*), typeof(int*), typeof(int*), typeof(int) }, typeof(Lit), true); var g = m.GetILGenerator();
        var i = g.DeclareLocal(typeof(int)); var k = g.DeclareLocal(typeof(int)); var top = g.DefineLabel(); var end = g.DefineLabel();
        void Addr(OpCode arr, LocalBuilder idx) { g.Emit(arr); g.Emit(OpCodes.Ldloc, idx); g.Emit(OpCodes.Conv_I); g.Emit(OpCodes.Ldc_I4_4); g.Emit(OpCodes.Mul); g.Emit(OpCodes.Add); }
        void P() { if (vol) g.Emit(OpCodes.Volatile); }
        // a[i] = load; again while it is 0, at most 100 times
        void Poll(Action load, bool store = true)
        {
            var t = g.DeclareLocal(typeof(int)); var v = g.DeclareLocal(typeof(int)); var again = g.DefineLabel(); var done = g.DefineLabel(); g.Emit(OpCodes.Ldc_I4_0); g.Emit(OpCodes.Stloc, t); g.MarkLabel(again); load();
            if (store) g.Emit(OpCodes.Stloc, v); else { Tail(); }
            if (store) { g.Emit(OpCodes.Ldloc, v); g.Emit(OpCodes.Brtrue, done); g.Emit(OpCodes.Ldloc, t); g.Emit(OpCodes.Ldc_I4_1); g.Emit(OpCodes.Add); g.Emit(OpCodes.Dup); g.Emit(OpCodes.Stloc, t); g.Emit(OpCodes.Ldc_I4, 100); g.Emit(OpCodes.Blt, again); g.MarkLabel(done); Addr(OpCodes.Ldarg_2, i); g.Emit(OpCodes.Ldloc, v); g.Emit(OpCodes.Stind_I4); }
            void Tail() { g.MarkLabel(done); }
        }
        g.MarkLabel(top); g.Emit(OpCodes.Ldloc, i); g.Emit(OpCodes.Ldarg_S, (byte)4); g.Emit(OpCodes.Bge, end);
        g.Emit(OpCodes.Ldloc, i); g.Emit(OpCodes.Call, typeof(Lit).GetMethod("At", (System.Reflection.BindingFlags)(-1) & ~System.Reflection.BindingFlags.DeclaredOnly & ~System.Reflection.BindingFlags.IgnoreCase)); g.Emit(OpCodes.Stloc, k);
        OpCode x = OpCodes.Ldarg_0, y = OpCodes.Ldarg_1, a = OpCodes.Ldarg_2, b = OpCodes.Ldarg_3;
        switch (kind)
        {
            case "stobj": Addr(x, k); g.Emit(OpCodes.Ldc_I4_1); g.Emit(OpCodes.Stind_I4); Addr(y, k); g.Emit(OpCodes.Ldc_I4_1); P(); g.Emit(OpCodes.Stobj, typeof(int)); break;
            case "ldobj": Poll(() => { Addr(y, k); P(); g.Emit(OpCodes.Ldobj, typeof(int)); }); Addr(b, i); Addr(x, k); g.Emit(OpCodes.Ldind_I4); g.Emit(OpCodes.Stind_I4); break;
            case "stind": Addr(x, k); g.Emit(OpCodes.Ldc_I4_1); g.Emit(OpCodes.Stind_I4); Addr(y, k); g.Emit(OpCodes.Ldc_I4_1); P(); g.Emit(OpCodes.Stind_I4); break;
            case "ldind": Poll(() => { Addr(y, k); P(); g.Emit(OpCodes.Ldind_I4); }); Addr(b, i); Addr(x, k); g.Emit(OpCodes.Ldind_I4); g.Emit(OpCodes.Stind_I4); break;
            case "initblk": Addr(x, k); g.Emit(OpCodes.Ldc_I4_1); g.Emit(OpCodes.Stind_I4); Addr(y, k); g.Emit(OpCodes.Ldc_I4_1); g.Emit(OpCodes.Ldc_I4_4); P(); g.Emit(OpCodes.Initblk); break;
            case "cpblk.w": Addr(x, k); g.Emit(OpCodes.Ldc_I4_1); g.Emit(OpCodes.Stind_I4); Addr(y, k); g.Emit(OpCodes.Ldsflda, typeof(Lit).GetField("One")); g.Emit(OpCodes.Conv_U); g.Emit(OpCodes.Ldc_I4_4); P(); g.Emit(OpCodes.Cpblk); break;
            case "cpblk.r": Poll(() => { Addr(a, i); Addr(y, k); g.Emit(OpCodes.Ldc_I4_4); P(); g.Emit(OpCodes.Cpblk); }, false); Addr(b, i); Addr(x, k); g.Emit(OpCodes.Ldind_I4); g.Emit(OpCodes.Stind_I4); break;
            default: throw new Exception(kind);
        }
        g.Emit(OpCodes.Ldloc, i); g.Emit(OpCodes.Ldc_I4_1); g.Emit(OpCodes.Add); g.Emit(OpCodes.Stloc, i); g.Emit(OpCodes.Br, top); g.MarkLabel(end); g.Emit(OpCodes.Ret);
        return m.CreateDelegate<Side>();
    }
    public static int One = 1;

    // forbidden: mp: y seen, x not seen. lb: both seen. sb: none seen
    static (long bad, long both, long runs) Run(Side one, Side two, char kind, double seconds)
    {
        long bad = 0, both = 0, runs = 0; s_stop = false; s_round = 0; s_doneA = s_doneB = s_ready = 0; var sw = Stopwatch.StartNew();
        void Work(Side s, bool first)
        {
            for (int r = 1; ; r++)
            {
                while (Volatile.Read(ref s_round) < r) { if (s_stop) return; Thread.SpinWait(first ? 1 : 3); }
                // x is in the reader's cache and y in the writer's, so that the write of x is slower than the write of y and the read of x faster than the read of y
                if (first) for (int i = 0; i < N; i++) Interlocked.Or(ref Y[At(i)], 0); else { long c = 0; for (int i = 0; i < N; i++) c += X[At(i)]; s_sum += c; }
                Interlocked.Increment(ref s_ready); while (Volatile.Read(ref s_ready) < 2 * r) { if (s_stop) return; }
                s(X, Y, R1, R2, N);
                if (first) Volatile.Write(ref s_doneA, r); else Volatile.Write(ref s_doneB, r);
            }
        }
        var t1 = new Thread(() => Work(one, true)); var t2 = new Thread(() => Work(two, false)); t1.Start(); t2.Start();
        for (int r = 1; sw.Elapsed.TotalSeconds < seconds; r++)
        {
            NativeMemory.Clear(X, (nuint)Bytes); NativeMemory.Clear(Y, (nuint)Bytes); Interlocked.MemoryBarrier(); Volatile.Write(ref s_round, r);
            while (Volatile.Read(ref s_doneA) < r || Volatile.Read(ref s_doneB) < r) Thread.SpinWait(5);
            for (int i = 0; i < N; i++)
            {
                bool a = R1[i] != 0, b = R2[i] != 0; runs++;
                if (kind == 'm' ? a && !b : kind == 'l' ? a && b : !a && !b) bad++;
                if (a != b) both++;
            }
        }
        s_stop = true; t1.Join(); t2.Join();
        return (bad, both, runs);
    }
    static int Main(string[] args)
    {
        double sec = args.Length > 0 ? double.Parse(args[0], System.Globalization.CultureInfo.InvariantCulture) : 1; string only = args.Length > 1 ? args[1] : ""; int fail = 0;
        X = (int*)NativeMemory.AlignedAlloc((nuint)Bytes, 4096); Y = (int*)NativeMemory.AlignedAlloc((nuint)Bytes, 4096); R1 = (int*)NativeMemory.AllocZeroed(N * 4); R2 = (int*)NativeMemory.AllocZeroed(N * 4);
        void Case(string name, char kind, Side a, Side b)
        {
            if (!name.Contains(only)) return; NativeMemory.Clear(R1, N * 4); NativeMemory.Clear(R2, N * 4);
            var r = Run(a, b, kind, sec); bool control = name.EndsWith('!'); bool wrong = !control && r.bad != 0; if (wrong) fail++;
            Console.WriteLine($"{name,-24} forbidden {r.bad,8} of {r.runs,10}, threads met {r.both,9}  {(control ? (r.bad > 0 ? "(control: reordering is visible)" : "(control: no reordering seen)") : wrong ? "WRONG" : "ok")}");
        }
        Case("mp.plain!", 'm', WPlain, RPlain); Case("mp.w-plain!", 'm', WPlain, RFull); Case("mp.r-plain!", 'm', WFull, RPlain);
        Case("mp.full", 'm', WFull, RFull); Case("mp.Volatile", 'm', WVol, RVol); Case("mp.w-Volatile", 'm', WVol, RFull); Case("mp.r-Volatile", 'm', WFull, RVol);
        Case("mp.field", 'm', WFld, RFld); Case("mp.w-field", 'm', WFld, RFull); Case("mp.r-field", 'm', WFull, RFld); Case("mp.field.u1", 'm', WFld1, RFld1); Case("mp.field.r4", 'm', WFld4, RFld4);
        Case("mp.Barrier", 'm', WBar, RBar); Case("mp.w-Barrier", 'm', WBar, RFull); Case("mp.r-Barrier", 'm', WFull, RBar);
        foreach (var w in new[] { "stind", "stobj", "initblk", "cpblk.w" }) { Case("mp." + w + ".no-prefix!", 'm', Emit(w, false), RFull); Case("mp." + w, 'm', Emit(w, true), RFull); }
        foreach (var w in new[] { "ldind", "ldobj", "cpblk.r" }) { Case("mp." + w + ".no-prefix!", 'm', WFull, Emit(w, false)); Case("mp." + w, 'm', WFull, Emit(w, true)); }
        Case("lb.Volatile", 'l', L1, L2);
        Case("sb.Volatile!", 's', S1V, S2V); Case("sb.full", 's', S1F, S2F); Case("sb.Exchange", 's', S1X, S2X);
        Console.WriteLine(fail == 0 ? "PASSED" : $"{fail} cases FAILED"); return fail == 0 ? 100 : 1;
    }
}
