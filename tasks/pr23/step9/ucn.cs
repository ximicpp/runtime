// Methods that native code calls: garbage in the upper bits of small arguments, results of small types, GC in the arguments, calls back and forth, locals on the stack, exceptions caught inside, tail position.
using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
struct E1 { public byte a; } struct E2 { public short a; } struct ER { public int a; public short b; } enum BE : byte { A, B } struct BB { public byte a; public byte b; public short c; }
static unsafe class P
{
    static long s; static string last;
    [UnmanagedCallersOnly] static int Args(byte a, sbyte b, short c, ushort d, BE e, E1 f, E2 g) { s++; return a * 3 + b * 5 + c * 7 + d * 11 + (int)e * 13 + f.a * 17 + g.a * 19; }
    [UnmanagedCallersOnly] static int Stack(long a, long b, long c, long d, long e, long f, byte g, sbyte h, short i, float x, byte j) => (int)(a + b + c + d + e + f) + g * 3 + h * 5 + i * 7 + (int)(x * 2) + j;
    [UnmanagedCallersOnly] static byte RB(int a) => (byte)a;
    [UnmanagedCallersOnly] static sbyte RSB(int a) => (sbyte)a;
    [UnmanagedCallersOnly] static short RS(int a) => (short)a;
    [UnmanagedCallersOnly] static ushort RUS(int a) => (ushort)(a * 3);
    [UnmanagedCallersOnly] static BB RBB(int a) => new BB { a = (byte)a, b = (byte)(a >> 8), c = (short)(a >> 16) };
    [UnmanagedCallersOnly] static float RF(float a, double b) => (float)(a * b);
    [UnmanagedCallersOnly] static int Back(int n, delegate* unmanaged<int, void*, int> self) { if (n <= 0) return 1; string t = "n" + n; if (n % 5 == 0) GC.Collect(0); int r = self(n - 1, self) + t.Length; last = t; return r; }
    [UnmanagedCallersOnly] static int Alloc(int n) { byte* p = stackalloc byte[n]; for (int i = 0; i < n; i++) p[i] = (byte)i; GC.Collect(0); int z = 0; for (int i = 0; i < n; i++) z += p[i]; return z; }
    [UnmanagedCallersOnly] static int Caught(int n) { object o = "k" + n; for (int i = 0; i < 3; i++) { try { if (n == i) throw new InvalidOperationException(); if (n == 7) ((string)null).ToString(); s++; } catch (InvalidOperationException) { GC.Collect(0); return o.ToString().Length + 100; } catch (NullReferenceException) when (n == 7) { return 7; } } return -1; }
    [UnmanagedCallersOnly] static void Void(int* p) { *p += 5; }
    [UnmanagedCallersOnly] static int Tail(int n) => Helper(n);
    [MethodImpl(MethodImplOptions.NoInlining)] static int Helper(int n) { GC.Collect(0); return n * 2; }
    [UnmanagedCallersOnly] static int Lots(int a, int b, int c, int d, int e, int f, int g, int h, int i, int j, int k, int l) { int z = 0; do { z += a + b * 2 + c * 3 + d * 4 + e * 5 + f * 6 + g * 7 + h * 8 + i * 9 + j * 10 + k * 11 + l * 12; if (z % 3 == 0) return z; } while (z < 1000); return z; }
    static int Main()
    {
        for (int k = 0; k < 4; k++)
        {
            var a = (delegate* unmanaged<int, int, int, int, int, int, int, int>)(delegate* unmanaged<byte, sbyte, short, ushort, BE, E1, E2, int>)&Args;
            Console.WriteLine(a(0x12345600 + 200 + k, 0x7f0000 + 156, unchecked((int)0xabcd8001), 0x5678ffff, 0x101, 0x22222211, 0x33337fff));
            var b = (delegate* unmanaged<long, long, long, long, long, long, long, long, long, float, long, int>)(delegate* unmanaged<long, long, long, long, long, long, byte, sbyte, short, float, byte, int>)&Stack;
            Console.WriteLine(b(1, 2, 3, 4, 5, k, 0x1111111111ff, 0x22222222ff80, 0x333333338000, 1.5f, 0x4444444444fe));
            delegate* unmanaged<int, byte> rb = &RB; delegate* unmanaged<int, sbyte> rsb = &RSB; delegate* unmanaged<int, short> rs = &RS; delegate* unmanaged<int, ushort> rus = &RUS; delegate* unmanaged<int, BB> rbb = &RBB; delegate* unmanaged<float, double, float> rf = &RF;
            var v = rbb(0x12345678 + k); Console.WriteLine($"{rb(511 + k)} {rsb(255 - k)} {rs(0x18000 + k)} {rus(0xfff0 + k)} {v.a} {v.b} {v.c} {rf(1.5f, k)}");
            delegate* unmanaged<int, int> rbi = (delegate* unmanaged<int, int>)(delegate* unmanaged<int, byte>)&RB, rsi = (delegate* unmanaged<int, int>)(delegate* unmanaged<int, sbyte>)&RSB; Console.WriteLine($"{(byte)rbi(0x1ff)} {(sbyte)rsi(0x1fe)}");
            var back = (delegate* unmanaged<int, void*, int>)(delegate* unmanaged<int, delegate* unmanaged<int, void*, int>, int>)&Back; Console.WriteLine(back(30 + k, back) + last);
            delegate* unmanaged<int, int> al = &Alloc, ca = &Caught, ta = &Tail; delegate* unmanaged<int*, void> vo = &Void; int q = k; vo(&q);
            Console.WriteLine($"{al(100 + k)} {ca(k)} {ca(7)} {ca(9)} {ta(k)} {q} {s}");
            delegate* unmanaged<int, int, int, int, int, int, int, int, int, int, int, int, int> lo = &Lots; Console.WriteLine(lo(k, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12));
        }
        return 100;
    }
}
