// A struct of less than 8 bytes that interpreted code returns to machine code must not write behind the buffer of the caller.
// Callers are prepared first, so with DOTNET_Interpreter=Make* they are machine code and only the Make methods are interpreted.
using System; using System.Reflection; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
struct A3 { public byte a,b,c; }
struct A5 { public byte a,b,c,d,e; }
struct A6 { public short a,b,c; }
struct A7 { public byte a,b,c,d,e,f,g; }
struct A4 { public ushort a,b; }
struct A2 { public byte a,b; }
[StructLayout(LayoutKind.Sequential, Pack=1)] struct P4 { public byte a; public ushort b; public byte c; }
[StructLayout(LayoutKind.Sequential, Pack=1)] struct P5 { public byte a; public int b; }
[StructLayout(LayoutKind.Sequential, Pack=2)] struct P6 { public ushort a; public int b; }
[StructLayout(LayoutKind.Sequential, Pack=1)] struct P7 { public byte a; public ushort b; public int c; }
[StructLayout(LayoutKind.Sequential, Pack=1)] struct P3 { public byte a; public ushort b; }
[StructLayout(LayoutKind.Sequential, Pack=1)] struct O<T> where T : struct { public T a; public byte b, c, d, e, f, g, h, i; }
class Box { public long pad; }
static unsafe class P
{
    static int bad;
    static string Hex<T>(T v) where T : unmanaged { byte* p = (byte*)&v; string s = ""; for (int i = 0; i < sizeof(T); i++) s += p[i].ToString("x2"); return s; }
    static void Say(string n, string v, byte b, byte c, byte d, byte e, byte f, byte g, byte h, byte i)
    { bool ok = b == 1 && c == 2 && d == 3 && e == 4 && f == 5 && g == 6 && h == 7 && i == 8; if (!ok) bad++; Console.WriteLine($"{n} {v} {b}{c}{d}{e}{f}{g}{h}{i} {(ok ? "right" : "WRITTEN BEHIND")}"); }
    [MethodImpl(MethodImplOptions.NoInlining)] static A3 MakeA3(int x) { A3 r = default; Set(ref r.a, x + 0); Set(ref r.b, x + 1); Set(ref r.c, x + 2); return r; }
    [MethodImpl(MethodImplOptions.NoInlining)] static A3 MakeDA3(int x) => default;
    [MethodImpl(MethodImplOptions.NoInlining)] static A3 MakeFA3(A3[] x) => x[1];
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)] static void CallA3(int x)
    {
        O<A3> o; Init(out o); o.a = MakeA3(x);
        Say("A3", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDA3(x);
        Say("A3 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        A3[] arr = new A3[2]; arr[1] = MakeA3(x + 5); Init(out o); o.a = MakeFA3(arr);
        Say("A3 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)] static void CallA3Min(int x)
    {
        O<A3> o; Init(out o); o.a = MakeA3(x);
        Say("min A3", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDA3(x);
        Say("min A3 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        A3[] arr = new A3[2]; arr[1] = MakeA3(x + 5); Init(out o); o.a = MakeFA3(arr);
        Say("min A3 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static A5 MakeA5(int x) { A5 r = default; Set(ref r.a, x + 0); Set(ref r.b, x + 1); Set(ref r.c, x + 2); Set(ref r.d, x + 3); Set(ref r.e, x + 4); return r; }
    [MethodImpl(MethodImplOptions.NoInlining)] static A5 MakeDA5(int x) => default;
    [MethodImpl(MethodImplOptions.NoInlining)] static A5 MakeFA5(A5[] x) => x[1];
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)] static void CallA5(int x)
    {
        O<A5> o; Init(out o); o.a = MakeA5(x);
        Say("A5", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDA5(x);
        Say("A5 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        A5[] arr = new A5[2]; arr[1] = MakeA5(x + 5); Init(out o); o.a = MakeFA5(arr);
        Say("A5 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)] static void CallA5Min(int x)
    {
        O<A5> o; Init(out o); o.a = MakeA5(x);
        Say("min A5", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDA5(x);
        Say("min A5 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        A5[] arr = new A5[2]; arr[1] = MakeA5(x + 5); Init(out o); o.a = MakeFA5(arr);
        Say("min A5 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static A6 MakeA6(int x) { A6 r = default; Set(ref r.a, x + 0); Set(ref r.b, x + 1); Set(ref r.c, x + 2); return r; }
    [MethodImpl(MethodImplOptions.NoInlining)] static A6 MakeDA6(int x) => default;
    [MethodImpl(MethodImplOptions.NoInlining)] static A6 MakeFA6(A6[] x) => x[1];
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)] static void CallA6(int x)
    {
        O<A6> o; Init(out o); o.a = MakeA6(x);
        Say("A6", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDA6(x);
        Say("A6 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        A6[] arr = new A6[2]; arr[1] = MakeA6(x + 5); Init(out o); o.a = MakeFA6(arr);
        Say("A6 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)] static void CallA6Min(int x)
    {
        O<A6> o; Init(out o); o.a = MakeA6(x);
        Say("min A6", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDA6(x);
        Say("min A6 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        A6[] arr = new A6[2]; arr[1] = MakeA6(x + 5); Init(out o); o.a = MakeFA6(arr);
        Say("min A6 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static A7 MakeA7(int x) { A7 r = default; Set(ref r.a, x + 0); Set(ref r.b, x + 1); Set(ref r.c, x + 2); Set(ref r.d, x + 3); Set(ref r.e, x + 4); Set(ref r.f, x + 5); Set(ref r.g, x + 6); return r; }
    [MethodImpl(MethodImplOptions.NoInlining)] static A7 MakeDA7(int x) => default;
    [MethodImpl(MethodImplOptions.NoInlining)] static A7 MakeFA7(A7[] x) => x[1];
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)] static void CallA7(int x)
    {
        O<A7> o; Init(out o); o.a = MakeA7(x);
        Say("A7", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDA7(x);
        Say("A7 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        A7[] arr = new A7[2]; arr[1] = MakeA7(x + 5); Init(out o); o.a = MakeFA7(arr);
        Say("A7 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)] static void CallA7Min(int x)
    {
        O<A7> o; Init(out o); o.a = MakeA7(x);
        Say("min A7", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDA7(x);
        Say("min A7 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        A7[] arr = new A7[2]; arr[1] = MakeA7(x + 5); Init(out o); o.a = MakeFA7(arr);
        Say("min A7 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static A4 MakeA4(int x) { A4 r = default; Set(ref r.a, x + 0); Set(ref r.b, x + 1); return r; }
    [MethodImpl(MethodImplOptions.NoInlining)] static A4 MakeDA4(int x) => default;
    [MethodImpl(MethodImplOptions.NoInlining)] static A4 MakeFA4(A4[] x) => x[1];
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)] static void CallA4(int x)
    {
        O<A4> o; Init(out o); o.a = MakeA4(x);
        Say("A4", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDA4(x);
        Say("A4 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        A4[] arr = new A4[2]; arr[1] = MakeA4(x + 5); Init(out o); o.a = MakeFA4(arr);
        Say("A4 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)] static void CallA4Min(int x)
    {
        O<A4> o; Init(out o); o.a = MakeA4(x);
        Say("min A4", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDA4(x);
        Say("min A4 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        A4[] arr = new A4[2]; arr[1] = MakeA4(x + 5); Init(out o); o.a = MakeFA4(arr);
        Say("min A4 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static A2 MakeA2(int x) { A2 r = default; Set(ref r.a, x + 0); Set(ref r.b, x + 1); return r; }
    [MethodImpl(MethodImplOptions.NoInlining)] static A2 MakeDA2(int x) => default;
    [MethodImpl(MethodImplOptions.NoInlining)] static A2 MakeFA2(A2[] x) => x[1];
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)] static void CallA2(int x)
    {
        O<A2> o; Init(out o); o.a = MakeA2(x);
        Say("A2", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDA2(x);
        Say("A2 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        A2[] arr = new A2[2]; arr[1] = MakeA2(x + 5); Init(out o); o.a = MakeFA2(arr);
        Say("A2 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)] static void CallA2Min(int x)
    {
        O<A2> o; Init(out o); o.a = MakeA2(x);
        Say("min A2", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDA2(x);
        Say("min A2 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        A2[] arr = new A2[2]; arr[1] = MakeA2(x + 5); Init(out o); o.a = MakeFA2(arr);
        Say("min A2 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static P4 MakeP4(int x) { P4 r = default; Set(ref r.a, x + 0); Set(ref r.b, x + 1); Set(ref r.c, x + 2); return r; }
    [MethodImpl(MethodImplOptions.NoInlining)] static P4 MakeDP4(int x) => default;
    [MethodImpl(MethodImplOptions.NoInlining)] static P4 MakeFP4(P4[] x) => x[1];
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)] static void CallP4(int x)
    {
        O<P4> o; Init(out o); o.a = MakeP4(x);
        Say("P4", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDP4(x);
        Say("P4 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        P4[] arr = new P4[2]; arr[1] = MakeP4(x + 5); Init(out o); o.a = MakeFP4(arr);
        Say("P4 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)] static void CallP4Min(int x)
    {
        O<P4> o; Init(out o); o.a = MakeP4(x);
        Say("min P4", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDP4(x);
        Say("min P4 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        P4[] arr = new P4[2]; arr[1] = MakeP4(x + 5); Init(out o); o.a = MakeFP4(arr);
        Say("min P4 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static P5 MakeP5(int x) { P5 r = default; Set(ref r.a, x + 0); Set(ref r.b, x + 1); return r; }
    [MethodImpl(MethodImplOptions.NoInlining)] static P5 MakeDP5(int x) => default;
    [MethodImpl(MethodImplOptions.NoInlining)] static P5 MakeFP5(P5[] x) => x[1];
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)] static void CallP5(int x)
    {
        O<P5> o; Init(out o); o.a = MakeP5(x);
        Say("P5", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDP5(x);
        Say("P5 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        P5[] arr = new P5[2]; arr[1] = MakeP5(x + 5); Init(out o); o.a = MakeFP5(arr);
        Say("P5 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)] static void CallP5Min(int x)
    {
        O<P5> o; Init(out o); o.a = MakeP5(x);
        Say("min P5", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDP5(x);
        Say("min P5 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        P5[] arr = new P5[2]; arr[1] = MakeP5(x + 5); Init(out o); o.a = MakeFP5(arr);
        Say("min P5 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static P6 MakeP6(int x) { P6 r = default; Set(ref r.a, x + 0); Set(ref r.b, x + 1); return r; }
    [MethodImpl(MethodImplOptions.NoInlining)] static P6 MakeDP6(int x) => default;
    [MethodImpl(MethodImplOptions.NoInlining)] static P6 MakeFP6(P6[] x) => x[1];
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)] static void CallP6(int x)
    {
        O<P6> o; Init(out o); o.a = MakeP6(x);
        Say("P6", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDP6(x);
        Say("P6 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        P6[] arr = new P6[2]; arr[1] = MakeP6(x + 5); Init(out o); o.a = MakeFP6(arr);
        Say("P6 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)] static void CallP6Min(int x)
    {
        O<P6> o; Init(out o); o.a = MakeP6(x);
        Say("min P6", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDP6(x);
        Say("min P6 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        P6[] arr = new P6[2]; arr[1] = MakeP6(x + 5); Init(out o); o.a = MakeFP6(arr);
        Say("min P6 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static P7 MakeP7(int x) { P7 r = default; Set(ref r.a, x + 0); Set(ref r.b, x + 1); Set(ref r.c, x + 2); return r; }
    [MethodImpl(MethodImplOptions.NoInlining)] static P7 MakeDP7(int x) => default;
    [MethodImpl(MethodImplOptions.NoInlining)] static P7 MakeFP7(P7[] x) => x[1];
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)] static void CallP7(int x)
    {
        O<P7> o; Init(out o); o.a = MakeP7(x);
        Say("P7", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDP7(x);
        Say("P7 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        P7[] arr = new P7[2]; arr[1] = MakeP7(x + 5); Init(out o); o.a = MakeFP7(arr);
        Say("P7 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)] static void CallP7Min(int x)
    {
        O<P7> o; Init(out o); o.a = MakeP7(x);
        Say("min P7", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDP7(x);
        Say("min P7 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        P7[] arr = new P7[2]; arr[1] = MakeP7(x + 5); Init(out o); o.a = MakeFP7(arr);
        Say("min P7 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static P3 MakeP3(int x) { P3 r = default; Set(ref r.a, x + 0); Set(ref r.b, x + 1); return r; }
    [MethodImpl(MethodImplOptions.NoInlining)] static P3 MakeDP3(int x) => default;
    [MethodImpl(MethodImplOptions.NoInlining)] static P3 MakeFP3(P3[] x) => x[1];
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)] static void CallP3(int x)
    {
        O<P3> o; Init(out o); o.a = MakeP3(x);
        Say("P3", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDP3(x);
        Say("P3 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        P3[] arr = new P3[2]; arr[1] = MakeP3(x + 5); Init(out o); o.a = MakeFP3(arr);
        Say("P3 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)] static void CallP3Min(int x)
    {
        O<P3> o; Init(out o); o.a = MakeP3(x);
        Say("min P3", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        Init(out o); o.a = MakeDP3(x);
        Say("min P3 default", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
        P3[] arr = new P3[2]; arr[1] = MakeP3(x + 5); Init(out o); o.a = MakeFP3(arr);
        Say("min P3 element", Hex(o.a), o.b, o.c, o.d, o.e, o.f, o.g, o.h, o.i);
    }
    static void Set(ref byte r, int v) => r = (byte)(v * 37 + 0x5a); static void Set(ref short r, int v) => r = (short)(v * 377 + 0x5a5a);
    static void Set(ref ushort r, int v) => r = (ushort)(v * 377 + 0x5a5a); static void Set(ref int r, int v) => r = v * 37777 + 0x5a5a5a5a;
    [MethodImpl(MethodImplOptions.NoInlining)] static void Init<T>(out O<T> o) where T : unmanaged { o = default; o.b = 1; o.c = 2; o.d = 3; o.e = 4; o.f = 5; o.g = 6; o.h = 7; o.i = 8; }
    static int Main()
    {
        foreach (MethodInfo m in typeof(P).GetMethods(BindingFlags.Static | BindingFlags.NonPublic)) if (!m.IsGenericMethod && !m.Name.StartsWith("Make")) RuntimeHelpers.PrepareMethod(m.MethodHandle);
        CallA3(3); CallA3Min(4);
        CallA5(3); CallA5Min(4);
        CallA6(3); CallA6Min(4);
        CallA7(3); CallA7Min(4);
        CallA4(3); CallA4Min(4);
        CallA2(3); CallA2Min(4);
        CallP4(3); CallP4Min(4);
        CallP5(3); CallP5Min(4);
        CallP6(3); CallP6Min(4);
        CallP7(3); CallP7Min(4);
        CallP3(3); CallP3Min(4);
        Console.WriteLine(bad == 0 ? "right" : "WRONG " + bad); return bad == 0 ? 100 : 1;
    }
}
