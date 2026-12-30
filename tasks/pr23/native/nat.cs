using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Threading; using System.Text;
struct S8 { public int a, b; } struct S16 { public long a, b; } struct D2 { public double x, y; } struct F3 { public float x, y, z; } struct S24 { public long a, b, c; } struct M16 { public int i; public double d; } struct B1 { public byte b; } struct B3 { public byte a, b, c; } struct F4 { public float a, b, c, d; }
[StructLayout(LayoutKind.Sequential)] class Obj { public int x; public string s = "x"; }
static unsafe class P
{
    const string L = "natlib";
    [DllImport(L)] static extern int n_add(int a, int b);
    [DllImport(L, EntryPoint = "n_add"), SuppressGCTransition] static extern int n_adds(int a, int b);
    [DllImport(L)] static extern long n_mix(sbyte a, byte b, short c, ushort d, int e, uint f, long g, ulong h, float i, double j, sbyte k, long l);
    [DllImport(L)] static extern sbyte n_i1(long v); [DllImport(L)] static extern byte n_u1(long v); [DllImport(L)] static extern short n_i2(long v); [DllImport(L)] static extern ushort n_u2(long v);
    [DllImport(L)] static extern float n_f(float a, float b); [DllImport(L)] static extern double n_d(double a, double b);
    [DllImport(L)] static extern double n_many(double a, double b, double c, double d, double e, double f, double g, double h, double i, float j);
    [DllImport(L)] static extern S8 n_s8(int a); [DllImport(L)] static extern S16 n_s16(long a); [DllImport(L)] static extern D2 n_d2(double a); [DllImport(L)] static extern F3 n_f3(float a);
    [DllImport(L)] static extern S24 n_s24(long a, S24 b); [DllImport(L)] static extern M16 n_m16(int a, M16 b); [DllImport(L)] static extern B1 n_b1(B1 b); [DllImport(L)] static extern B3 n_b3(B3 b); [DllImport(L)] static extern F4 n_f4(F4 a, float b);
    [DllImport(L)] static extern long n_sum(S8 a, S16 b, D2 c, F3 d, S24 e, M16 f, B1 g, B3 h);
    [DllImport(L)] static extern void n_fill(int* p, int n, int v); [DllImport(L, EntryPoint = "n_fill")] static extern void n_fillref(ref int p, int n, int v); [DllImport(L, EntryPoint = "n_fill")] static extern void n_fillarr([In, Out] int[] p, int n, int v); [DllImport(L, EntryPoint = "n_fill")] static extern void n_fillout(out int p, int n, int v);
    [DllImport(L)] static extern int n_len(string s); [DllImport(L, CharSet = CharSet.Unicode)] static extern int n_wlen(string s);
    [DllImport(L, SetLastError = true)] static extern int n_err(int e); [DllImport(L)] static extern bool n_bool(bool b); [DllImport(L)][return: MarshalAs(UnmanagedType.U1)] static extern bool n_ubool(bool b);
    delegate int Cb(int i); [DllImport(L)] static extern int n_call(Cb f, int n); [DllImport(L, EntryPoint = "n_call")] static extern int n_callp(delegate* unmanaged<int, int> f, int n); [DllImport(L, EntryPoint = "n_call")] static extern int n_calli(IntPtr f, int n);
    delegate S24 Cbs(S16 a, float b); [DllImport(L)] static extern S24 n_calls(Cbs f, S16 a);
    [DllImport(L)] static extern void n_void(); [DllImport(L)] static extern int n_count(); [DllImport(L)] static extern int n_missing(int a); [DllImport("nolib")] static extern int nolib(int a);
    static int bad, n; static void W(object o) { Console.WriteLine(o is IFormattable f ? f.ToString(null, System.Globalization.CultureInfo.InvariantCulture) : o); }
    static string T(S24 s) => s.a + " " + s.b + " " + s.c;
    [UnmanagedCallersOnly] static int Uc(int i) { GC.Collect(0); return i * 3 + 1; }
    static object keep; static int Cbm(int i) { keep = new int[100]; if ((i & 7) == 0) GC.Collect(0); return i ^ 5; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int InTry(int a) { int r = 0; try { r = n_add(a, 1); if (a == 3) throw new Exception("x" + r); r += n_adds(r, 2); } catch (Exception e) { r = n_add(r, e.Message.Length); } finally { n_void(); r += n_add(r, 1); } return r; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int Loop(int c) { int s = 0; for (int i = 0; i < c; i++) { s = n_adds(s, i); if ((i & 3) == 0) s = n_add(s, 1); } return s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int Refs(string a, object b) { int r = n_add(a.Length, 2); GC.Collect(); return r + a.Length + b.ToString().Length; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int Fixed(int[] a) { fixed (int* p = a) { n_fill(p, a.Length, 5); GC.Collect(); n_fill(p + 1, 2, 9); } int s = 0; foreach (int v in a) s = s * 3 + v; return s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static T Gen<T>(T v) { n_void(); keep = new T[n_add(1, 2)]; GC.Collect(0); return v; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long Fp(void* h) { var f = (delegate* unmanaged<int, int, int>)NativeLibrary.GetExport((IntPtr)h, "n_add"); var g = (delegate* unmanaged[SuppressGCTransition]<int, int, int>)NativeLibrary.GetExport((IntPtr)h, "n_add"); var c = (delegate* unmanaged[Cdecl]<long, sbyte>)NativeLibrary.GetExport((IntPtr)h, "n_i1"); var s = (delegate* unmanaged<long, S24, S24>)NativeLibrary.GetExport((IntPtr)h, "n_s24"); var b = (delegate* unmanaged<B3, B3>)NativeLibrary.GetExport((IntPtr)h, "n_b3");
        S24 x = s(100, new S24 { a = 1, b = 2, c = 3 }); B3 y = b(new B3 { a = 1, b = 2, c = 3 }); return f(3, 4) * 1000 + g(5, 6) * 100 + c(0x1234567890F0) + x.a + x.b * 3 + x.c * 7 + y.a * 11 + y.b * 13 + y.c * 17; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int Miss(int k) { int r = 1; for (int i = 0; i < 3; i++) { try { r = r * 3 + n_add(i, k); if (i == 1) r += n_missing(r); if (i == 2) r += nolib(r); } catch (EntryPointNotFoundException) { r = n_add(r, 100); } catch (DllNotFoundException) when (n_add(r, 1) != 0) { r = n_adds(r, 1000); } finally { r += n_add(k, 7); } } return r; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int Handlers(void* h, int k) { var f = (delegate* unmanaged<int, int, int>)NativeLibrary.GetExport((IntPtr)h, "n_add"); int r = 0; try { r = f(k, 1); if (k > 1) throw new Exception(); } catch (Exception) when (f(k, 2) > 0) { r += f(r, k); try { r += f(r, 1); if (k > 2) throw new ArgumentException(); } catch (ArgumentException) { r = f(r, 50); } } finally { r = f(r, 3); GC.Collect(0); } return r; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int Marsh(void* h, bool b) { var f = (delegate* unmanaged<bool, int>)NativeLibrary.GetExport((IntPtr)h, "n_bool"); var g = (delegate* unmanaged<bool, bool>)NativeLibrary.GetExport((IntPtr)h, "n_bool"); return f(b) + (g(b) ? 5 : 6) + (g(!b) ? 50 : 60); }
    static string Ex(Func<int> f) { try { return f().ToString(); } catch (Exception e) { return e.GetType().Name; } }
    static int Main(string[] args)
    {
        for (int r = 0; r < 3; r++)
        {
            W(n_add(3, 4)); W(n_adds(-3, 4)); W(n_mix(-1, 200, -300, 60000, -5, 4000000000, -7, 8, 1.5f, -2.5, -9, 10));
            W(n_i1(0x12345678F0)); W(n_u1(0x12345678F0)); W(n_i2(0x123456F0F0)); W(n_u2(0x123456F0F0)); W(n_i1(0x7f7f7f7f01));
            W(n_f(1, 3)); W(n_d(1, 3)); W(n_many(1, 2, 3, 4, 5, 6, 7, 8, 9, 10.5f));
            var a = n_s8(5); W(a.a + " " + a.b); var b = n_s16(7); W(b.a + " " + b.b); var c = n_d2(8); W(c.x); W(c.y); var d = n_f3(9); W(d.x + d.y * 10 + d.z * 100); var e = n_s24(50, new S24 { a = 1, b = 2, c = 3 }); W(T(e));
            var f = n_m16(3, new M16 { i = 4, d = 1.25 }); W(f.i); W(f.d); var g = n_b1(new B1 { b = 100 }); W(g.b); var h = n_b3(new B3 { a = 1, b = 2, c = 3 }); W(h.a + " " + h.b + " " + h.c); var i = n_f4(new F4 { a = 1, b = 2, c = 3, d = 4 }, 0.5f); W(i.a + i.b * 10 + i.c * 100 + i.d * 1000);
            W(n_sum(a, b, c, d, e, f, g, h)); int* p = stackalloc int[10]; n_fill(p, 10, 100); W(p[0] + p[9]); int q = 0; n_fillref(ref q, 1, 77); W(q); int[] arr = new int[5]; n_fillarr(arr, 5, 7); W(string.Join(",", arr)); n_fillout(out int o, 1, 8); W(o); n_fillref(ref arr[2], 3, 40); W(string.Join(",", arr));
            W(n_len("hällo")); W(n_len(null)); W(n_wlen("hällo")); W(n_err(33)); W(Marshal.GetLastPInvokeError()); W(n_bool(true)); W(n_bool(false)); W(n_ubool(true)); W(n_ubool(false));
            Cb cb = Cbm; W(n_call(cb, 20)); W(n_callp(&Uc, 10)); W(n_calli(Marshal.GetFunctionPointerForDelegate(cb), 9)); GC.KeepAlive(cb); W(T(n_calls((x, y) => { GC.Collect(0); return new S24 { a = x.a, b = x.b, c = (long)(y * 10) }; }, b)));
            for (int k = 0; k < 5; k++) W(InTry(k)); W(Loop(1000)); W(Refs("abc" + r, new StringBuilder("def"))); W(Fixed(new int[6])); W(Gen("s" + r)); W(Gen(r)); W(Gen(new S24 { a = r }).a); W(Fp((void*)NativeLibrary.Load(L, typeof(P).Assembly, null)));
            W(Ex(() => n_missing(1))); W(Miss(r)); var hl = (void*)NativeLibrary.Load(L, typeof(P).Assembly, null); for (int k = 0; k < 4; k++) W(Handlers(hl, k)); W(Marsh(hl, true)); W(Marsh(hl, false)); W(Ex(() => nolib(1))); W(Ex(() => { Cb t = z => throw new InvalidOperationException(); return 1; }));
        }
        W(n_count()); W(n_count());
        var th = new Thread[4]; int total = 0; for (int t = 0; t < 4; t++) { int u = t; th[t] = new Thread(() => { int s = 0; for (int k = 0; k < 300; k++) { s += Loop(20) + n_add(k, u); keep = new byte[1000]; if (k % 100 == 0) GC.Collect(); } Interlocked.Add(ref total, s); }); th[t].Start(); } foreach (var t in th) t.Join(); W(total);
        return 100;
    }
}
