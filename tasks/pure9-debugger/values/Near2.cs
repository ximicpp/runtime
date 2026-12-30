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
    [MethodImpl(MethodImplOptions.NoInlining)] static int M0(C c, S q, int j)
    {
        S s = q;
        int a_int = 1;
        int b_int = 5;
        float a_float = 4.5f;
        float b_float = 3.5f;
        long a_long = 2;
        long b_long = 6;
        double a_double = 8.25;
        double b_double = 8.25;
        byte a_byte = 0;
        byte b_byte = 5;
        short a_short = 5;
        short b_short = 6;
        V3 a_V3 = new V3() { X = 2.5f, Y = 3.5f, Z = 2.5f };
        V3 b_V3 = new V3() { X = 2.5f, Y = 8.5f, Z = 7.5f };
        I2 a_I2 = new I2() { A = 5, B = 5 };
        I2 b_I2 = new I2() { A = 6, B = 8 };
        L3 a_L3 = new L3() { A = 4, B = 8, C = 7 };
        L3 b_L3 = new L3() { A = 8, B = 7, C = 5 };
        s.F19 = new B3() { A = 8, B = 4, C = 7 };
        c.F19 = c.F19;
        if (a_int < b_int)
        {
            c.F1 -= 3;
        }
        else
        {
            G(ref a_int);
            b_int = H(c.F0, a_float);
        }
        c.F15.X = 0.5f;
        c.F15.Y = 0.5f;
        c.F15.Z = c.F5;
        c.F8 -= s.F7;
        s.F0 = (s.F3 - 4);
        s.F1 = (s.F0 - 2);
        s = q;
        q.F0 = 1;
        c.F8 = 3;
        c.F15.X -= (c.Flt[1] + c.Flt[1]);
        s.F19.A = (byte)(s.F9 * s.F9);
        s.F19.B = (byte)(a_byte * 4);
        s.F19.C = 7;
        s = q;
        q.F3 = 1;
        c.F19.A = 0;
        c.F19.B = 7;
        c.F19.C = 0;
        b_int = 5;
        return b_int;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static S M1(C c, S q, int j)
    {
        S s = q;
        int a_int = 8;
        int b_int = 6;
        float a_float = 4.5f;
        float b_float = 3.5f;
        long a_long = 7;
        long b_long = 8;
        double a_double = 1.25;
        double b_double = 1.25;
        byte a_byte = 2;
        byte b_byte = 6;
        short a_short = 1;
        short b_short = 2;
        V3 a_V3 = new V3() { X = 3.5f, Y = 7.5f, Z = 8.5f };
        V3 b_V3 = new V3() { X = 2.5f, Y = 1.5f, Z = 8.5f };
        I2 a_I2 = new I2() { A = 4, B = 2 };
        I2 b_I2 = new I2() { A = 6, B = 2 };
        L3 a_L3 = new L3() { A = 0, B = 2, C = 8 };
        L3 b_L3 = new L3() { A = 4, B = 4, C = 7 };
        c.F10 = (short)(b_short * c.F10);
        a_int = (s.F0 - s.F2);
        s.F1 = (c.F17.B + 7);
        s.F2 = (c.F0 * s.F3);
        s.F3 = 6;
        c.Vec[j & 3].Y = b_float;
        if (a_float > b_float)
        {
            a_byte = (byte)(c.F9 - c.F9);
        }
        else
        {
            G(ref a_int);
            b_int = H(c.F17.B, c.Vec[j & 3].Y);
        }
        if (s.F0 != 3)
        {
            c.V -= 5;
        }
        else
        {
            s.F16.W += a_float;
        }
        a_short = (short)(c.F10 - 3);
        b_int--;
        c.F19 = c.F19;
        c.F0--;
        s.F17.A = 5;
        s.F17.B = 6;
        s = q;
        q.F1 = 1;
        s = q;
        return s;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static L3 M2(C c, S q, int j)
    {
        S s = q;
        int a_int = 5;
        int b_int = 7;
        float a_float = 2.5f;
        float b_float = 5.5f;
        long a_long = 2;
        long b_long = 5;
        double a_double = 1.25;
        double b_double = 3.25;
        byte a_byte = 3;
        byte b_byte = 5;
        short a_short = 0;
        short b_short = 2;
        V3 a_V3 = new V3() { X = 7.5f, Y = 2.5f, Z = 8.5f };
        V3 b_V3 = new V3() { X = 6.5f, Y = 0.5f, Z = 7.5f };
        I2 a_I2 = new I2() { A = 8, B = 8 };
        I2 b_I2 = new I2() { A = 7, B = 6 };
        L3 a_L3 = new L3() { A = 7, B = 1, C = 2 };
        L3 b_L3 = new L3() { A = 2, B = 6, C = 7 };
        a_long += 1;
        b_int = 7;
        if (a_float > b_float)
        {
            a_I2 = b_I2;
        }
        else
        {
            c.F18.A = (c.F18.A * s.F18.C);
        }
        s.F4 = (c.F16.W + 1.5f);
        c.F7 -= (c.F7 * s.F7);
        s = q;
        q.F0 = 1;
        q.F7 = (s.F7 * a_long);
        s.F2 = s.F17.A;
        c.F0++;
        int k691278 = 0;
        do
        {
            c.F0 = 5;
            G(ref a_int);
            b_int = H(a_int, a_float);
            k691278++;
        } while (k691278 < 2);
        s.F10 = (short)(q.F10 * 7);
        s.F2 = s.F17.A;
        s.F3 = (c.F0 + 8);
        s.F4 = c.Vec[j & 3].Y;
        s.F5 = c.Flt[j & 3];
        a_L3 = a_L3;
        return a_L3;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static V4 M3(C c, S q, int j)
    {
        S s = q;
        int a_int = 7;
        int b_int = 1;
        float a_float = 7.5f;
        float b_float = 2.5f;
        long a_long = 3;
        long b_long = 5;
        double a_double = 8.25;
        double b_double = 3.25;
        byte a_byte = 8;
        byte b_byte = 4;
        short a_short = 2;
        short b_short = 6;
        V3 a_V3 = new V3() { X = 6.5f, Y = 7.5f, Z = 4.5f };
        V3 b_V3 = new V3() { X = 3.5f, Y = 8.5f, Z = 8.5f };
        I2 a_I2 = new I2() { A = 6, B = 6 };
        I2 b_I2 = new I2() { A = 4, B = 5 };
        L3 a_L3 = new L3() { A = 7, B = 7, C = 4 };
        L3 b_L3 = new L3() { A = 7, B = 2, C = 3 };
        c.F15.X = 8.5f;
        c.F15.Y = 5.5f;
        c.F15.Z = 4.5f;
        if (a_float > b_float)
        {
            s.F1 = 8;
            s.F2 = c.V;
            s.F3 = (c.F17.A + c.F1);
            s.F4 = s.F5;
        }
        else
        {
            s.F0 = c.F17.A;
            s.F1 = (c.Arr[2] * c.F3);
            s.F2 = (b_int + 8);
            s.F3 = (s.F1 - 2);
        }
        q.F6 = (b_float + b_float);
        s.F19 = q.F19;
        if (c.F12 == s.F12)
        {
            c.F6 *= (q.F6 + b_float);
        }
        else
        {
            s.F0 = (b_int + s.F3);
        }
        c.F1 = (s.F3 - 4);
        c.F2 = (a_int + 0);
        c.F3 = (s.F2 + s.F3);
        G(ref a_int);
        b_int = H(b_int, a_float);
        s.F1 = s.F1;
        s.F2 = 5;
        s.F3 = (s.F3 - 5);
        s.F4 = s.F4;
        if (c.F12 == s.F12)
        {
            c.F18.B = q.F7;
        }
        else
        {
            s.F2 = (q.F1 - s.F1);
            s.F3 = (s.F2 - 5);
            s.F4 = 5.5f;
        }
        j--;
        c.F18.A = (q.F7 * c.F8);
        c.F18.B = (a_long + 2);
        c.F18.C = 5;
        c.F2 = (b_int * c.F0);
        c.F3 = (c.F1 * 5);
        c.F4 = (s.F6 + c.Flt[1]);
        c.F5 = q.F4;
        s.F16 = s.F16;
        return s.F16;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static V3 M4(C c, S q, int j)
    {
        S s = q;
        int a_int = 6;
        int b_int = 5;
        float a_float = 7.5f;
        float b_float = 2.5f;
        long a_long = 0;
        long b_long = 6;
        double a_double = 6.25;
        double b_double = 4.25;
        byte a_byte = 1;
        byte b_byte = 3;
        short a_short = 8;
        short b_short = 2;
        V3 a_V3 = new V3() { X = 7.5f, Y = 7.5f, Z = 5.5f };
        V3 b_V3 = new V3() { X = 5.5f, Y = 6.5f, Z = 1.5f };
        I2 a_I2 = new I2() { A = 8, B = 5 };
        I2 b_I2 = new I2() { A = 0, B = 2 };
        L3 a_L3 = new L3() { A = 6, B = 1, C = 6 };
        L3 b_L3 = new L3() { A = 1, B = 0, C = 0 };
        int k202052 = 0;
        do
        {
            s.F12 = "s4";
            G(ref a_int);
            b_int = H(c.F2, s.F5);
            k202052++;
        } while (k202052 < 2);
        s.F12 = q.F13;
        if (s.F0 != 3)
        {
            a_I2 = new I2() { A = 7, B = 8 };
        }
        else
        {
            G(ref a_int);
            b_int = H(s.F17.A, s.F5);
        }
        c.F2 = s.F17.B;
        c.F3 = 8;
        c.F4 = (s.F6 + a_float);
        a_double = q.F11;
        if (c.F14)
        {
            G(ref a_int);
            b_int = H(s.F0, s.F6);
        }
        else
        {
            c.V = 5;
        }
        c.Arr[2] = 0;
        c.F0--;
        c.F18.B = (c.F18.B * c.F7);
        a_L3 = new L3() { A = 7, B = 5, C = 0 };
        c.F19.A = 4;
        c.F19.B = c.F9;
        c.F19.C = 8;
        c.F0 = (int)b_float;
        c.F1 = (c.F17.A * s.F17.B);
        s.F15 = new V3() { X = 3.5f, Y = 6.5f, Z = 0.5f };
        return s.F15;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static V3 M5(C c, S q, int j)
    {
        S s = q;
        int a_int = 4;
        int b_int = 4;
        float a_float = 0.5f;
        float b_float = 1.5f;
        long a_long = 8;
        long b_long = 5;
        double a_double = 6.25;
        double b_double = 1.25;
        byte a_byte = 3;
        byte b_byte = 1;
        short a_short = 1;
        short b_short = 7;
        V3 a_V3 = new V3() { X = 6.5f, Y = 7.5f, Z = 8.5f };
        V3 b_V3 = new V3() { X = 3.5f, Y = 5.5f, Z = 4.5f };
        I2 a_I2 = new I2() { A = 3, B = 7 };
        I2 b_I2 = new I2() { A = 0, B = 1 };
        L3 a_L3 = new L3() { A = 0, B = 8, C = 3 };
        L3 b_L3 = new L3() { A = 0, B = 1, C = 1 };
        if (s.F0 != 3)
        {
            G(ref a_int);
            b_int = H(c.F0, c.F15.X);
        }
        else
        {
            q.F8 = 2;
        }
        c.F19.A = 1;
        c.F19.B = 0;
        c.F19.C = 1;
        s.F17.B = 3;
        s.F14 = c.F14;
        int k997186 = 0;
        do
        {
            s.F8 = (c.F8 - s.F18.C);
            c.F8 = (c.F18.C * c.F18.A);
            k997186++;
        } while (k997186 < 2);
        c.F17.A = (q.F1 + 0);
        c.F17.B = 1;
        if (c.F12 == s.F12)
        {
            s.F16.X = (c.Flt[1] * c.F16.Z);
            s.F16.Y = (c.F4 + c.F4);
            s.F16.Z = (s.F4 - 4.5f);
            s.F16.W = 7.5f;
        }
        else
        {
            c.F17.B = 1;
        }
        c.Vec[1].X *= (s.F15.Y - 4.5f);
        int k405939 = 0;
        do
        {
            c.F2 = 6;
            c.F3 = s.F12.Length;
            c.F13 = "s7";
            k405939++;
        } while (k405939 < 2);
        s = q;
        q.F1 = 1;
        G(ref a_int);
        b_int = H(c.Arr[j & 3], c.F6);
        c.F2 = b_int % 5;
        c.F3 = (s.F2 * b_int);
        c.F4 = c.Flt[1];
        b_V3 = c.F15;
        return b_V3;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static V4 M6(C c, S q, int j)
    {
        S s = q;
        int a_int = 2;
        int b_int = 0;
        float a_float = 3.5f;
        float b_float = 1.5f;
        long a_long = 4;
        long b_long = 4;
        double a_double = 6.25;
        double b_double = 6.25;
        byte a_byte = 5;
        byte b_byte = 3;
        short a_short = 2;
        short b_short = 6;
        V3 a_V3 = new V3() { X = 3.5f, Y = 7.5f, Z = 7.5f };
        V3 b_V3 = new V3() { X = 7.5f, Y = 0.5f, Z = 8.5f };
        I2 a_I2 = new I2() { A = 5, B = 6 };
        I2 b_I2 = new I2() { A = 1, B = 2 };
        L3 a_L3 = new L3() { A = 8, B = 3, C = 1 };
        L3 b_L3 = new L3() { A = 7, B = 8, C = 3 };
        s.F1 = (c.F2 + a_int);
        s.F2 = s.F17.B;
        s.F3 = (c.F3 * 5);
        s.F2 *= (c.F17.B + s.F0);
        b_int--;
        c.F8 += (s.F7 * s.F18.A);
        s.F0 = 6;
        s.F1 = (s.F1 + c.Arr[1]);
        s.F2 = (b_int + b_int);
        s.F3 = (c.Arr[j & 3] + s.F3);
        c.Vec[j & 3].Y = c.F6;
        q.F3 = (c.V - 7);
        s.F10 = (short)(b_short * b_short);
        s.F16 = c.F16;
        s.F0 = (c.F3 - s.F2);
        s.F1 = 3;
        s.F2 = 0;
        q.F7 -= c.F7;
        c.F2 = c.F3;
        c.F3 = (a_int + 5);
        c.F16 = new V4() { X = 5.5f, Y = 1.5f, Z = 7.5f, W = 8.5f };
        return c.F16;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M7(C c, S q, int j)
    {
        S s = q;
        int a_int = 0;
        int b_int = 7;
        float a_float = 7.5f;
        float b_float = 7.5f;
        long a_long = 2;
        long b_long = 7;
        double a_double = 1.25;
        double b_double = 0.25;
        byte a_byte = 1;
        byte b_byte = 0;
        short a_short = 0;
        short b_short = 2;
        V3 a_V3 = new V3() { X = 2.5f, Y = 4.5f, Z = 1.5f };
        V3 b_V3 = new V3() { X = 0.5f, Y = 2.5f, Z = 6.5f };
        I2 a_I2 = new I2() { A = 4, B = 7 };
        I2 b_I2 = new I2() { A = 3, B = 4 };
        L3 a_L3 = new L3() { A = 7, B = 1, C = 4 };
        L3 b_L3 = new L3() { A = 1, B = 8, C = 8 };
        b_int = c.Arr.Length;
        s.F2 = (c.F17.A - 1);
        s.F3 = (c.F3 + 1);
        s.F4 = 1.5f;
        s.F5 = (c.F16.W * 0.5f);
        c.F17.B = (s.F3 + 1);
        s.F1 = 0;
        s.F2 = (a_int - c.F1);
        s.F3 = (c.Arr[j & 3] - 0);
        s.F4 = 5.5f;
        s.F19 = new B3() { A = 5, B = 8, C = 2 };
        c.Vec[j & 3].Y = (b_float * 8.5f);
        c.F2 = (c.F0 * 5);
        c.F3 = (a_int < b_int ? 1 : 2);
        c.F4 = (b_float - b_float);
        s = q;
        q.F3 = 1;
        q.F19 = new B3() { A = 8, B = 6, C = 2 };
        s.F19.A = (byte)(s.F19.A * 4);
        c.F19.A = 6;
        c.F19.B = 2;
        c.F19.C = 8;
        s = q;
        q.F2 = 1;
        s.F18.B = (b_long + 8);
        return s.F18.B;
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
