// Structs of several sizes are copied while another thread writes their fields. Each field of a copy has to be one of the two values, never a mixture.
using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Threading;
struct S2 { public long A, B; } struct S3 { public long A, B, C; } struct S4 { public long A, B, C, D; } struct S6 { public S3 X, Y; } struct S8 { public S4 X, Y; }
struct R2 { public string A, B; } struct R3 { public string A, B, C; }
class Box<T> { public int Pad; public T V; }
static unsafe class Torn
{
    const long P = 0x1111111122222222, Q = unchecked((long)0xEEEEEEEEDDDDDDDD);
    static volatile bool s_stop; static long s_bad, s_seen;
    static readonly string s_p = new string('p', 3), s_q = new string('q', 5);
    static void Check<T>(ref T copy) where T : unmanaged
    {
        foreach (long x in MemoryMarshal.Cast<T, long>(MemoryMarshal.CreateReadOnlySpan(ref copy, 1))) { if (x == Q) s_seen++; else if (x != P) s_bad++; }
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static void CopyField<T>(Box<T> b, int n) where T : unmanaged { for (int i = 0; i < n; i++) { T c = b.V; Check(ref c); } }
    [MethodImpl(MethodImplOptions.NoInlining)] static void CopyArray<T>(T[] a, int n) where T : unmanaged { for (int i = 0; i < n; i++) { T c = a[1]; Check(ref c); } }
    [MethodImpl(MethodImplOptions.NoInlining)] static void CopyMemory<T>(T* p, Box<T> to, int n) where T : unmanaged { for (int i = 0; i < n; i++) { to.V = *p; T c = to.V; Check(ref c); } }
    [MethodImpl(MethodImplOptions.NoInlining)] static void CopyR2(Box<R2> b, int n) { for (int i = 0; i < n; i++) { R2 c = b.V; if (c.A.Length + c.B.Length == 8) s_seen++; if (!(c.A == s_p || c.A == s_q) || !(c.B == s_p || c.B == s_q)) s_bad++; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static void CopyR3(Box<R3> b, int n) { for (int i = 0; i < n; i++) { R3 c = b.V; if (c.A.Length + c.C.Length == 8) s_seen++; if (!(c.A == s_p || c.A == s_q) || !(c.C == s_p || c.C == s_q)) s_bad++; } }
    static void Writer(long* p, int count) { while (!s_stop) for (int i = 0; i < count; i++) { Volatile.Write(ref p[i], Q); Volatile.Write(ref p[i], P); } }
    static int Run(string name, long* p, int count, Action body)
    {
        for (int i = 0; i < count; i++) p[i] = P;
        s_stop = false; s_bad = s_seen = 0; var t = new Thread(() => Writer(p, count)); t.Start(); body(); s_stop = true; t.Join();
        Console.WriteLine($"{name}: {s_bad} torn, {s_seen} times the second value"); return s_bad != 0 || s_seen == 0 ? 1 : 0;
    }
    static int One<T>(string name, int n) where T : unmanaged
    {
        int count = sizeof(T) / 8, bad = 0; var b = new Box<T>(); var a = GC.AllocateArray<T>(3, pinned: true); T* m = (T*)NativeMemory.Alloc((nuint)sizeof(T)); var to = new Box<T>();
        fixed (T* p = &b.V) { T* q = p; bad += Run(name + " field", (long*)q, count, () => { for (int k = 0; k < n; k++) CopyField(b, 1000); }); }
        fixed (T* p = &a[1]) { T* q = p; bad += Run(name + " array", (long*)q, count, () => { for (int k = 0; k < n; k++) CopyArray(a, 1000); }); }
        bad += Run(name + " memory to field", (long*)m, count, () => { for (int k = 0; k < n; k++) CopyMemory(m, to, 1000); });
        return bad;
    }
    static int Main(string[] args)
    {
        int n = args.Length > 0 ? int.Parse(args[0]) : 200;
        int bad = One<S2>("16 bytes", n) + One<S3>("24 bytes", n) + One<S4>("32 bytes", n) + One<S6>("48 bytes", n) + One<S8>("64 bytes", n);
        var r2 = new Box<R2>(); r2.V.A = r2.V.B = s_p; var r3 = new Box<R3>(); r3.V.A = r3.V.B = r3.V.C = s_p; s_stop = false; s_bad = s_seen = 0;
        var t = new Thread(() => { while (!s_stop) { r2.V.A = s_q; r2.V.B = s_q; r3.V.A = s_q; r3.V.C = s_q; r2.V.A = s_p; r2.V.B = s_p; r3.V.A = s_p; r3.V.C = s_p; } }); t.Start();
        for (int k = 0; k < n; k++) { CopyR2(r2, 1000); CopyR3(r3, 1000); } s_stop = true; t.Join();
        Console.WriteLine($"references: {s_bad} torn, {s_seen} mixed copies seen"); if (s_bad != 0) bad++;
        Console.WriteLine($"{bad} of 16 kinds wrong"); return bad == 0 ? 100 : 1;
    }
}
