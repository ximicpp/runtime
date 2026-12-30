using System; using System.Diagnostics; using System.Runtime.CompilerServices; using System.Threading;
static class P
{
    static int i4; static long i8; static byte u1; static short i2; static object o = "a"; static nint ni; static float f = 1; static double d = 2; static uint u4; static bool b; static char c = 'q'; static sbyte i1 = -3; static ushort u2 = 9;
    enum E : byte { A, B, C } static E e;
    class N { public int v; public N next; public byte b; }
    static void W(object x) => Console.WriteLine(x);
    [MethodImpl(MethodImplOptions.NoInlining)] static int Ex(Action a) { try { a(); return 0; } catch (NullReferenceException) { return 1; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static int I4(ref int p, int x) { int r = Interlocked.CompareExchange(ref p, x, 0); r = r * 31 + Interlocked.Exchange(ref p, x + 1); r = r * 31 + Interlocked.Add(ref p, 5); r = r * 31 + Interlocked.Increment(ref p); r = r * 31 + Interlocked.Decrement(ref p); r = r * 31 + Interlocked.And(ref p, 0x55); r = r * 31 + Interlocked.Or(ref p, 0x180); return r * 31 + p; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long I8(ref long p, long x) { long r = Interlocked.CompareExchange(ref p, x, 0); r = r * 31 + Interlocked.Exchange(ref p, x + (1L << 40)); r = r * 31 + Interlocked.Add(ref p, 5L << 33); r = r * 31 + Interlocked.Increment(ref p); r = r * 31 + Interlocked.Decrement(ref p); r = r * 31 + Interlocked.And(ref p, 0x5555555555555L); r = r * 31 + Interlocked.Or(ref p, 1L << 50); r = r * 31 + Interlocked.Read(ref p); return r * 31 + p; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long Sm(int x) { long r = Interlocked.CompareExchange(ref u1, (byte)x, (byte)0); r = r * 31 + Interlocked.Exchange(ref u1, (byte)(x + 200)); r = r * 31 + u1; r = r * 31 + Interlocked.CompareExchange(ref i2, (short)(x - 9), (short)0); r = r * 31 + Interlocked.Exchange(ref i2, (short)(-x)); r = r * 31 + i2;
        r = r * 31 + Interlocked.CompareExchange(ref i1, (sbyte)x, (sbyte)-3); r = r * 31 + Interlocked.Exchange(ref i1, (sbyte)-x); r = r * 31 + i1; r = r * 31 + Interlocked.CompareExchange(ref u2, (ushort)(x + 65000), (ushort)9); r = r * 31 + Interlocked.Exchange(ref u2, (ushort)x); r = r * 31 + u2;
        r = r * 31 + (Interlocked.Exchange(ref b, x != 0) ? 1 : 0); r = r * 31 + (Interlocked.CompareExchange(ref b, false, true) ? 1 : 0); r = r * 31 + Interlocked.Exchange(ref c, (char)(x + 65)); r = r * 31 + (int)Interlocked.CompareExchange(ref e, E.C, E.A); r = r * 31 + (int)Interlocked.Exchange(ref e, E.B); return r; }
    [MethodImpl(MethodImplOptions.NoInlining)] static string Rf(ref object p, string x) { object a = Interlocked.CompareExchange(ref p, x, "b"); a = a + "/" + Interlocked.Exchange(ref p, x + "1"); object q = p; a = a + "/" + Interlocked.CompareExchange(ref p, "z", q); a = a + "/" + p; return (string)a; }
    [MethodImpl(MethodImplOptions.NoInlining)] static double Fl(double x) { double r = Interlocked.Exchange(ref f, (float)x); r = r * 3 + Interlocked.CompareExchange(ref f, 5f, (float)x); r = r * 3 + Interlocked.Exchange(ref d, x); r = r * 3 + Interlocked.CompareExchange(ref d, 7.5, x); r = r * 3 + Interlocked.CompareExchange(ref d, 8.5, x); return r * 3 + f + d; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long Nt(nint x) { long r = Interlocked.Exchange(ref ni, x); r = r * 31 + Interlocked.CompareExchange(ref ni, x + 1, x); r = r * 31 + Interlocked.Add(ref u4, 7); r = r * 31 + (uint)Interlocked.Or(ref u4, 0x80000000); Interlocked.MemoryBarrier(); Volatile.Write(ref i4, (int)x); r = r * 31 + Volatile.Read(ref i4); Thread.MemoryBarrier(); Interlocked.MemoryBarrierProcessWide(); return r * 31 + ni; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int Unused(int[] a) { for (int i = 0; i < a.Length; i++) { Interlocked.Increment(ref a[i]); Interlocked.Exchange(ref a[i], a[i] + i); Interlocked.CompareExchange(ref a[i], 3, 2); } int s = 0; foreach (var x in a) s = s * 7 + x; return s; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int Fld(N n, int x) { Interlocked.Add(ref n.v, x); Interlocked.CompareExchange(ref n.next, n, null); Interlocked.Exchange(ref n.b, (byte)x); return n.v + (n.next == n ? 1000 : 0) + n.b; }
    static int cnt, spin; static long cnt8; static N list;
    static void Par() { var ts = new Thread[4]; for (int t = 0; t < 4; t++) { ts[t] = new Thread(() => { for (int i = 0; i < 20000; i++) { Interlocked.Increment(ref cnt); Interlocked.Add(ref cnt8, 1L << 32); if (i % 100 == 0) { var n = new N { v = i }; N old; do { old = Volatile.Read(ref list); n.next = old; } while (Interlocked.CompareExchange(ref list, n, old) != old); } while (Interlocked.Exchange(ref spin, 1) != 0) ; u8++; Volatile.Write(ref spin, 0); } }); ts[t].Start(); } foreach (var t in ts) t.Join(); int k = 0; for (var n = list; n != null; n = n.next) k++; W($"par {cnt} {cnt8 >> 32} {u8} {k}"); }
    static long u8;
    static int Main()
    {
        for (int k = 0; k < 4; k++) { W(I4(ref i4, k)); W(I8(ref i8, k * 77777777777L)); W(Sm(k * 37)); W(Rf(ref o, k == 1 ? "b" : "s" + k)); W(Fl(k * 1.25)); W(Nt(k * 5)); }
        var a = new int[9]; W(Unused(a)); W(Unused(a)); var n = new N(); W(Fld(n, 5)); W(Fld(n, 300));
        W(Ex(() => Fld(null, 1))); W(Ex(() => I4(ref Unsafe.NullRef<int>(), 1))); W(Ex(() => I8(ref Unsafe.NullRef<long>(), 1))); W(Ex(() => Rf(ref Unsafe.NullRef<object>(), "a"))); W(Ex(() => Interlocked.Exchange(ref Unsafe.NullRef<byte>(), (byte)1)));
        Par(); W(cnt == 80000); GC.Collect(); W(((string)o)); return 100;
    }
}
