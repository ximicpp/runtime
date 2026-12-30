using System; using System.Diagnostics; using System.Runtime.CompilerServices; using System.Threading;
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.Default | DebuggableAttribute.DebuggingModes.DisableOptimizations)]
struct V3 { public float X, Y, Z; } struct V4 { public float X, Y, Z, W; } struct I2 { public int A, B; } struct L3 { public long A, B, C; } struct B3 { public byte A, B, C; }
struct S { public int F0; public int F1; public int F2; public int F3; public float F4; public float F5; public float F6; public long F7; public long F8; public byte F9; public short F10; public double F11; public string F12; public string F13; public bool F14; public V3 F15; public V4 F16; public I2 F17; public L3 F18; public B3 F19; }
class C { public int F0; public int F1; public int F2; public int F3; public float F4; public float F5; public float F6; public long F7; public long F8; public byte F9; public short F10; public double F11; public string F12; public string F13; public bool F14; public V3 F15; public V4 F16; public I2 F17; public L3 F18; public B3 F19; public volatile int V; public int[] Arr = { 3, 5, 7, 11 }; public float[] Flt = { 1.5f, 2.5f, 3.5f, 4.5f }; public V3[] Vec = new V3[4]; }
class P
{
    static int g;
    [MethodImpl(MethodImplOptions.NoInlining)] static void G(ref int x) { x++; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int H(int x, float y) { return x + (y > 2 ? 1 : 0); }
    [MethodImpl(MethodImplOptions.NoInlining)] static V3 M0(C c, S q, int j)
    {
        S s = q;
        int a_int = 8;
        int b_int = 5;
        float a_float = 1.5f;
        float b_float = 7.5f;
        long a_long = 8;
        long b_long = 3;
        double a_double = 8.25;
        double b_double = 6.25;
        byte a_byte = 3;
        byte b_byte = 8;
        short a_short = 0;
        short b_short = 2;
        V3 a_V3 = new V3() { X = 0.5f, Y = 7.5f, Z = 6.5f };
        V3 b_V3 = new V3() { X = 2.5f, Y = 1.5f, Z = 2.5f };
        I2 a_I2 = new I2() { A = 4, B = 4 };
        I2 b_I2 = new I2() { A = 6, B = 8 };
        L3 a_L3 = new L3() { A = 5, B = 4, C = 5 };
        L3 b_L3 = new L3() { A = 4, B = 1, C = 7 };
        c.F1 = 6;
        c.F2 = c.Arr[1];
        b_int--;
        if (a_int < b_int)
        {
            c.Arr[1] += c.F17.A;
        }
        else
        {
            a_short = b_short;
        }
        q.F12 = q.F13;
        int k755301 = 0;
        do
        {
            b_byte = (byte)(c.F9 * 2);
            G(ref a_int);
            b_int = H(c.F2, c.F6);
            k755301++;
        } while (k755301 < 2);
        c.F1 = (c.F17.B + 4);
        c.F2 = 0;
        c.F3 = (c.F17.B + c.F0);
        int k897093 = 0;
        do
        {
            a_int = a_int;
            s.F2 = (int)a_long;
            k897093++;
        } while (k897093 < 2);
        c.F10 = (short)(b_short - 4);
        s.F0 = 8;
        s.F1 = (s.F0 * b_int);
        c.F18 = new L3() { A = 3, B = 0, C = 7 };
        c.F17.A = (s.F0 * c.Arr[j & 3]);
        c.F17.B = 1;
        b_int = 4;
        b_V3 = new V3() { X = 0.5f, Y = 2.5f, Z = 1.5f };
        return b_V3;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static float M1(C c, S q, int j)
    {
        S s = q;
        int a_int = 7;
        int b_int = 1;
        float a_float = 5.5f;
        float b_float = 5.5f;
        long a_long = 5;
        long b_long = 6;
        double a_double = 5.25;
        double b_double = 3.25;
        byte a_byte = 6;
        byte b_byte = 2;
        short a_short = 6;
        short b_short = 2;
        V3 a_V3 = new V3() { X = 7.5f, Y = 0.5f, Z = 0.5f };
        V3 b_V3 = new V3() { X = 5.5f, Y = 6.5f, Z = 0.5f };
        I2 a_I2 = new I2() { A = 8, B = 1 };
        I2 b_I2 = new I2() { A = 6, B = 0 };
        L3 a_L3 = new L3() { A = 8, B = 1, C = 1 };
        L3 b_L3 = new L3() { A = 5, B = 0, C = 2 };
        q.F0 = (a_int - 1);
        if (a_int < b_int)
        {
            c.F0 = (c.F2 * 3);
            c.F1 = (c.F3 + 6);
            c.F2 = (q.F3 + 1);
            c.F3 = s.F1;
        }
        else
        {
            c.F0 = (q.F2 * s.F2);
            c.F1 = (s.F1 * 7);
            c.F2 = a_int;
            c.F3 = (q.F0 - c.F3);
        }
        c.F1 = s.F17.A;
        s.F15.X = 0.5f;
        s.F15.Y = 0.5f;
        s.F15.Z = 4.5f;
        s.F0 = b_int;
        s.F1 = (a_int < b_int ? 1 : 2);
        s.F2 = (c.F0 - q.F0);
        s.F3 = (q.F1 * s.F1);
        c.F1 = (q.F2 * s.F17.A);
        c.F2 = b_int % 5;
        c.F3 = (c.F17.A + 3);
        c.F4 = a_float;
        j++;
        q.F0 += (s.F1 * s.F1);
        s.F17.A = 7;
        s.F17.B = 1;
        c.F18.A = 8;
        c.F18.B = 8;
        c.F18.C = (c.F8 - 0);
        int k793614 = 0;
        do
        {
            c.F17.A = b_int % 5;
            c.F17.B = 7;
            s.F15.X = (b_float * 3.5f);
            s.F15.Y = 0.5f;
            s.F15.Z = 2.5f;
            k793614++;
        } while (k793614 < 2);
        s.F12 = s.F12;
        a_float = s.F4;
        return a_float;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static B3 M2(C c, S q, int j)
    {
        S s = q;
        int a_int = 7;
        int b_int = 2;
        float a_float = 1.5f;
        float b_float = 1.5f;
        long a_long = 4;
        long b_long = 7;
        double a_double = 7.25;
        double b_double = 8.25;
        byte a_byte = 0;
        byte b_byte = 5;
        short a_short = 1;
        short b_short = 6;
        V3 a_V3 = new V3() { X = 1.5f, Y = 1.5f, Z = 2.5f };
        V3 b_V3 = new V3() { X = 0.5f, Y = 8.5f, Z = 3.5f };
        I2 a_I2 = new I2() { A = 7, B = 0 };
        I2 b_I2 = new I2() { A = 6, B = 4 };
        L3 a_L3 = new L3() { A = 1, B = 8, C = 8 };
        L3 b_L3 = new L3() { A = 6, B = 2, C = 6 };
        s.F18.A = 0;
        s.F18.B = (c.F8 + 4);
        s.F18.C = 8;
        c.F15.X = 1.5f;
        c.F15.Y = 3.5f;
        c.F15.Z = 7.5f;
        s.F19 = new B3() { A = 7, B = 1, C = 5 };
        int k75001 = 0;
        do
        {
            s.F6 = 8.5f;
            s.F15.X = 4.5f;
            s.F15.Y = 7.5f;
            s.F15.Z = s.F5;
            k75001++;
        } while (k75001 < 2);
        c.F17.A -= (c.V + 6);
        int k206294 = 0;
        do
        {
            s.F19.B = (byte)(s.F19.B * 6);
            G(ref a_int);
            b_int = H(s.F2, c.F5);
            k206294++;
        } while (k206294 < 2);
        s.F1 = (q.F0 + c.Arr[j & 3]);
        s.F2 = c.V;
        s.F3 = (c.F0 - s.F17.B);
        int k274435 = 0;
        do
        {
            s.F18.A = (a_long - c.F18.A);
            s.F18.B = 7;
            s.F18.C = 7;
            G(ref a_int);
            b_int = H(s.F2, c.Flt[1]);
            k274435++;
        } while (k274435 < 2);
        a_int--;
        c.F19 = c.F19;
        int k79533 = 0;
        do
        {
            c.F0--;
            c.F17.A = 2;
            c.F17.B = 1;
            k79533++;
        } while (k79533 < 2);
        q.F14 = true;
        s.F19 = s.F19;
        return s.F19;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int M3(C c, S q, int j)
    {
        S s = q;
        int a_int = 2;
        int b_int = 4;
        float a_float = 2.5f;
        float b_float = 0.5f;
        long a_long = 8;
        long b_long = 6;
        double a_double = 6.25;
        double b_double = 2.25;
        byte a_byte = 4;
        byte b_byte = 2;
        short a_short = 2;
        short b_short = 2;
        V3 a_V3 = new V3() { X = 1.5f, Y = 0.5f, Z = 2.5f };
        V3 b_V3 = new V3() { X = 1.5f, Y = 8.5f, Z = 1.5f };
        I2 a_I2 = new I2() { A = 0, B = 8 };
        I2 b_I2 = new I2() { A = 7, B = 7 };
        L3 a_L3 = new L3() { A = 7, B = 3, C = 2 };
        L3 b_L3 = new L3() { A = 5, B = 3, C = 0 };
        a_int++;
        if (a_float > b_float)
        {
            b_short = (short)(c.F10 * 3);
        }
        else
        {
            G(ref a_int);
            b_int = H(b_int, q.F6);
        }
        c.F8 = (s.F18.C * 2);
        if (a_float > b_float)
        {
            q.F16 = new V4() { X = 8.5f, Y = 0.5f, Z = 6.5f, W = 3.5f };
        }
        else
        {
            a_int++;
        }
        if (a_int < b_int)
        {
            G(ref a_int);
            b_int = H(q.F2, c.Vec[1].X);
        }
        else
        {
            G(ref a_int);
            b_int = H(b_int, c.F6);
        }
        int k339074 = 0;
        do
        {
            c.F17.A = 8;
            c.F17.B = (s.F3 - c.F3);
            c.F2 = (s.F0 - 4);
            c.F3 = 6;
            k339074++;
        } while (k339074 < 2);
        int k101752 = 0;
        do
        {
            s = q;
            q.F0 = 1;
            s.F0 = (c.F2 * 5);
            s.F1 = c.Arr[1];
            k101752++;
        } while (k101752 < 2);
        q.F16 = new V4() { X = 8.5f, Y = 4.5f, Z = 7.5f, W = 3.5f };
        s.F18.B *= s.F8;
        s.F1 = 3;
        s.F2 = a_int << 2;
        s.F3 = 8;
        s.F4 = a_float;
        a_int += (a_int - c.F17.B);
        s.F3 *= 5;
        s.F17.A = (a_int + 0);
        return s.F17.A;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static string M4(C c, S q, int j)
    {
        S s = q;
        int a_int = 6;
        int b_int = 3;
        float a_float = 8.5f;
        float b_float = 5.5f;
        long a_long = 7;
        long b_long = 1;
        double a_double = 5.25;
        double b_double = 5.25;
        byte a_byte = 5;
        byte b_byte = 4;
        short a_short = 8;
        short b_short = 7;
        V3 a_V3 = new V3() { X = 0.5f, Y = 3.5f, Z = 8.5f };
        V3 b_V3 = new V3() { X = 8.5f, Y = 6.5f, Z = 0.5f };
        I2 a_I2 = new I2() { A = 5, B = 7 };
        I2 b_I2 = new I2() { A = 3, B = 3 };
        L3 a_L3 = new L3() { A = 5, B = 5, C = 2 };
        L3 b_L3 = new L3() { A = 3, B = 8, C = 1 };
        G(ref a_int);
        b_int = H(s.F1, c.Flt[1]);
        s.F17 = new I2() { A = 5, B = 4 };
        s.F15.X = (c.Vec[1].X * 4.5f);
        s.F15.Y = s.F16.X;
        s.F15.Z = 8.5f;
        q.F14 = c.F14;
        G(ref a_int);
        b_int = H(a_int, c.Vec[j & 3].Y);
        s = q;
        q.F1 = 1;
        s.F6 = (a_float * c.F4);
        b_double = (b_double * s.F11);
        c.Flt[1] = (s.F6 * 0.5f);
        c.F13 = c.F12;
        c.F1 = a_int << 2;
        c.F2 = s.F3;
        int k839076 = 0;
        do
        {
            c.F0 = (c.Arr[2] * c.Arr[j & 3]);
            c.F1 = (s.F1 - 3);
            q.F6 = 2.5f;
            k839076++;
        } while (k839076 < 2);
        c.F12 = "s8";
        return c.F12;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static float M5(C c, S q, int j)
    {
        S s = q;
        int a_int = 1;
        int b_int = 1;
        float a_float = 3.5f;
        float b_float = 0.5f;
        long a_long = 0;
        long b_long = 0;
        double a_double = 8.25;
        double b_double = 0.25;
        byte a_byte = 5;
        byte b_byte = 4;
        short a_short = 7;
        short b_short = 4;
        V3 a_V3 = new V3() { X = 1.5f, Y = 0.5f, Z = 3.5f };
        V3 b_V3 = new V3() { X = 2.5f, Y = 8.5f, Z = 2.5f };
        I2 a_I2 = new I2() { A = 8, B = 7 };
        I2 b_I2 = new I2() { A = 7, B = 6 };
        L3 a_L3 = new L3() { A = 6, B = 7, C = 0 };
        L3 b_L3 = new L3() { A = 7, B = 7, C = 3 };
        s.F2 = a_int;
        s.F3 = (s.F0 * b_int);
        s.F4 = (s.F5 - 5.5f);
        s.F11 = a_double;
        c.F2 = (c.F3 - 3);
        c.F3 = 8;
        c.F4 = (c.F4 + 2.5f);
        s.F16.Z = (c.F5 * c.Vec[1].X);
        s.F19.A = c.F9;
        b_int = (int)b_float;
        if (a_long == b_long)
        {
            s.F0 = s.F12.Length;
            s.F1 = a_int / 3;
        }
        else
        {
            s.F16.X = 7.5f;
            s.F16.Y = 4.5f;
            s.F16.Z = 1.5f;
            s.F16.W = (q.F4 - q.F6);
        }
        c.F15.X = c.F5;
        c.F15.Y = 6.5f;
        c.F15.Z = (b_float * 7.5f);
        c.F15.X = (c.F4 - 0.5f);
        s.F19.A = 3;
        s.F19.B = 3;
        s.F19.C = 5;
        s.F7 = 6;
        c.F5 = (b_float + c.F6);
        return c.F5;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M6(C c, S q, int j)
    {
        S s = q;
        int a_int = 8;
        int b_int = 7;
        float a_float = 3.5f;
        float b_float = 4.5f;
        long a_long = 5;
        long b_long = 4;
        double a_double = 1.25;
        double b_double = 6.25;
        byte a_byte = 7;
        byte b_byte = 8;
        short a_short = 3;
        short b_short = 5;
        V3 a_V3 = new V3() { X = 7.5f, Y = 7.5f, Z = 7.5f };
        V3 b_V3 = new V3() { X = 4.5f, Y = 1.5f, Z = 7.5f };
        I2 a_I2 = new I2() { A = 3, B = 2 };
        I2 b_I2 = new I2() { A = 2, B = 3 };
        L3 a_L3 = new L3() { A = 4, B = 3, C = 0 };
        L3 b_L3 = new L3() { A = 4, B = 0, C = 4 };
        s = q;
        q.F3 = 1;
        a_long += 0;
        a_int = 7;
        q.F1 -= (c.F0 * 8);
        s.F11 = (c.F11 - 4.25);
        j++;
        a_short = (short)(s.F10 - 5);
        c.F11 = (a_double * s.F11);
        c.F15.X = 4.5f;
        c.F15.Y = 3.5f;
        c.F15.Z = (s.F6 * 5.5f);
        c.F18.A = 0;
        c.F18.B = (s.F18.A - s.F8);
        c.F18.C = 7;
        int k121602 = 0;
        do
        {
            s = q;
            q.F2 = 1;
            b_int--;
            k121602++;
        } while (k121602 < 2);
        s = q;
        q.F3 = 1;
        s.F7 = 4;
        return s.F7;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static float M7(C c, S q, int j)
    {
        S s = q;
        int a_int = 4;
        int b_int = 3;
        float a_float = 4.5f;
        float b_float = 5.5f;
        long a_long = 0;
        long b_long = 0;
        double a_double = 3.25;
        double b_double = 1.25;
        byte a_byte = 5;
        byte b_byte = 8;
        short a_short = 2;
        short b_short = 8;
        V3 a_V3 = new V3() { X = 1.5f, Y = 3.5f, Z = 6.5f };
        V3 b_V3 = new V3() { X = 0.5f, Y = 1.5f, Z = 3.5f };
        I2 a_I2 = new I2() { A = 2, B = 5 };
        I2 b_I2 = new I2() { A = 8, B = 2 };
        L3 a_L3 = new L3() { A = 7, B = 6, C = 3 };
        L3 b_L3 = new L3() { A = 1, B = 2, C = 7 };
        s.F7 = (s.F8 + c.F18.C);
        a_int++;
        s.F16 = s.F16;
        G(ref a_int);
        b_int = H(c.Arr[j & 3], s.F4);
        s.F0 = 5;
        s.F1 = a_int;
        c.F0 = 5;
        c.F1 = 4;
        c.F2 = (s.F3 + 1);
        if (c.F12 == s.F12)
        {
            c.F0--;
        }
        else
        {
            c.F1 = (c.Arr[2] + q.F2);
            c.F2 = (s.F2 * s.F1);
            c.F3 = (b_int * 6);
            c.F4 = 5.5f;
        }
        s.F2 = (a_int + 2);
        s.F3 = (s.F17.A * c.F2);
        s.F4 = (c.Vec[j & 3].Y * b_float);
        s.F13 = "s2";
        s = q;
        q.F0 = 1;
        c.F11 = (q.F11 - a_double);
        c.F4 = 5.5f;
        return c.F4;
    }
    static int Main()
    {
        object o = null;
        C c = new C() { F12 = "x", F13 = "yy" };
        S q = new S() { F0 = 1, F1 = 2, F2 = 3, F3 = 4, F12 = "abc", F13 = "d" };
        o = M0(c, q, 0);
        o = M1(c, q, 1);
        o = M2(c, q, 2);
        o = M3(c, q, 3);
        o = M4(c, q, 4);
        o = M5(c, q, 5);
        o = M6(c, q, 6);
        o = M7(c, q, 7);
        Console.WriteLine(o);
        return 100;
    }
}
