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
    [MethodImpl(MethodImplOptions.NoInlining)] static V4 M0(C c, S q, int j)
    {
        S s = q;
        int a_int = 1;
        int b_int = 4;
        float a_float = 0.5f;
        float b_float = 7.5f;
        long a_long = 5;
        long b_long = 4;
        double a_double = 3.25;
        double b_double = 8.25;
        byte a_byte = 3;
        byte b_byte = 1;
        short a_short = 5;
        short b_short = 5;
        V3 a_V3 = new V3() { X = 7.5f, Y = 3.5f, Z = 1.5f };
        V3 b_V3 = new V3() { X = 5.5f, Y = 3.5f, Z = 5.5f };
        I2 a_I2 = new I2() { A = 4, B = 1 };
        I2 b_I2 = new I2() { A = 8, B = 1 };
        L3 a_L3 = new L3() { A = 3, B = 7, C = 2 };
        L3 b_L3 = new L3() { A = 0, B = 2, C = 5 };
        c.F0--;
        s.F0 = (s.F0 - 6);
        s.F1 = (s.F0 + c.F3);
        c.F1 = (int)b_float;
        c.F2 = (b_int - 4);
        c.F3 = (s.F2 * 2);
        c.F4 = (b_float * c.F6);
        c.F19.A = (byte)(b_byte * 0);
        c.F19.B = 5;
        c.F19.C = 0;
        q.F1 = (s.F2 * 2);
        int k460827 = 0;
        do
        {
            G(ref a_int);
            b_int = H(s.F17.B, c.F15.Z);
            s.F18.B = c.F18.C;
            k460827++;
        } while (k460827 < 2);
        s = q;
        q.F0 = 1;
        a_short = s.F10;
        s.F17.A -= (s.F0 - c.F1);
        s.F1 += (s.F3 * 6);
        s.F16 = c.F16;
        s.F15.X = 0.5f;
        c.F16 = c.F16;
        return c.F16;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static B3 M1(C c, S q, int j)
    {
        S s = q;
        int a_int = 3;
        int b_int = 1;
        float a_float = 1.5f;
        float b_float = 2.5f;
        long a_long = 1;
        long b_long = 2;
        double a_double = 0.25;
        double b_double = 4.25;
        byte a_byte = 7;
        byte b_byte = 3;
        short a_short = 4;
        short b_short = 4;
        V3 a_V3 = new V3() { X = 1.5f, Y = 5.5f, Z = 1.5f };
        V3 b_V3 = new V3() { X = 5.5f, Y = 6.5f, Z = 5.5f };
        I2 a_I2 = new I2() { A = 0, B = 1 };
        I2 b_I2 = new I2() { A = 7, B = 1 };
        L3 a_L3 = new L3() { A = 2, B = 6, C = 3 };
        L3 b_L3 = new L3() { A = 8, B = 4, C = 2 };
        c.F4 = (c.F6 + 7.5f);
        c.F18.A = 0;
        c.F18.B = 3;
        c.F18.C = 8;
        q.F10 = c.F10;
        c.F2 = (q.F0 * 1);
        c.F3 = (s.F1 + 1);
        c.F4 = c.F16.Z;
        c.F5 = (c.F4 + c.F5);
        c.F1 = (c.F1 + b_int);
        c.F2 = 7;
        c.F3 = 2;
        c.F4 = (b_float * 4.5f);
        if (c.F14)
        {
            G(ref a_int);
            b_int = H(c.F1, q.F4);
        }
        else
        {
            G(ref a_int);
            b_int = H(q.F2, s.F15.X);
        }
        a_L3 = new L3() { A = 4, B = 3, C = 0 };
        c.F11 = (s.F11 * c.F11);
        G(ref a_int);
        b_int = H(s.F17.B, c.F5);
        b_double = b_double;
        s.F2 = 1;
        s.F3 = (s.F2 - 4);
        s.F4 = (c.F6 + s.F16.Z);
        s.F5 = q.F5;
        c.F17.A = 0;
        c.F17.B = 6;
        q.F19 = new B3() { A = 8, B = 3, C = 6 };
        return q.F19;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static V4 M2(C c, S q, int j)
    {
        S s = q;
        int a_int = 5;
        int b_int = 4;
        float a_float = 3.5f;
        float b_float = 6.5f;
        long a_long = 6;
        long b_long = 0;
        double a_double = 5.25;
        double b_double = 4.25;
        byte a_byte = 6;
        byte b_byte = 5;
        short a_short = 0;
        short b_short = 2;
        V3 a_V3 = new V3() { X = 7.5f, Y = 1.5f, Z = 2.5f };
        V3 b_V3 = new V3() { X = 7.5f, Y = 1.5f, Z = 6.5f };
        I2 a_I2 = new I2() { A = 1, B = 7 };
        I2 b_I2 = new I2() { A = 0, B = 5 };
        L3 a_L3 = new L3() { A = 7, B = 6, C = 0 };
        L3 b_L3 = new L3() { A = 8, B = 8, C = 6 };
        s.F2 = 5;
        c.F0 = a_int << 2;
        c.F1 = (s.F2 - c.F17.A);
        b_long = (c.F18.C * 8);
        s = q;
        q.F0 = 1;
        c.Arr[1] = 3;
        if (s.F0 != 3)
        {
            G(ref a_int);
            b_int = H(a_int, a_float);
        }
        else
        {
            s.F16.X = 4.5f;
            s.F16.Y = 2.5f;
            s.F16.Z = 5.5f;
            s.F16.W = (b_float + q.F5);
        }
        s.F1 = 3;
        s.F2 = 8;
        s.F3 = (c.Arr[2] + 4);
        s.F4 = (c.Vec[1].X + c.F4);
        c.F2 = (int)b_float;
        c.F3 = s.F3;
        c.F4 = c.F4;
        c.F19.A = (byte)(s.F19.A * b_byte);
        c.F19.B = 5;
        c.F19.C = 1;
        s.F1 = (c.F0 + 3);
        s.F2 = (c.F3 + c.F17.A);
        s.F3 = 5;
        s.F4 = b_float;
        a_long = (long)a_int;
        a_int = 4;
        s.F16 = c.F16;
        return s.F16;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static B3 M3(C c, S q, int j)
    {
        S s = q;
        int a_int = 6;
        int b_int = 7;
        float a_float = 3.5f;
        float b_float = 6.5f;
        long a_long = 1;
        long b_long = 5;
        double a_double = 1.25;
        double b_double = 2.25;
        byte a_byte = 8;
        byte b_byte = 0;
        short a_short = 0;
        short b_short = 3;
        V3 a_V3 = new V3() { X = 4.5f, Y = 3.5f, Z = 1.5f };
        V3 b_V3 = new V3() { X = 5.5f, Y = 1.5f, Z = 5.5f };
        I2 a_I2 = new I2() { A = 2, B = 4 };
        I2 b_I2 = new I2() { A = 4, B = 0 };
        L3 a_L3 = new L3() { A = 2, B = 3, C = 1 };
        L3 b_L3 = new L3() { A = 5, B = 1, C = 5 };
        s.F9 = b_byte;
        s.F2 = 4;
        s.F3 = 0;
        a_short = 4;
        s.F16.X = (c.F15.X + 8.5f);
        s.F16.Y = 3.5f;
        s.F16.Z = (s.F5 + c.F6);
        s.F16.W = 5.5f;
        a_long = 6;
        int k824511 = 0;
        do
        {
            s.F0 = 1;
            s.F1 = 3;
            G(ref a_int);
            b_int = H(a_int, c.Flt[1]);
            k824511++;
        } while (k824511 < 2);
        G(ref a_int);
        b_int = H(q.F2, c.Flt[1]);
        s = q;
        q.F0 = 1;
        s.F0 = a_int << 2;
        c.F18.A -= 8;
        c.Arr[1] = 6;
        a_int--;
        s.F19 = new B3() { A = 1, B = 4, C = 8 };
        return s.F19;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static float M4(C c, S q, int j)
    {
        S s = q;
        int a_int = 5;
        int b_int = 4;
        float a_float = 4.5f;
        float b_float = 5.5f;
        long a_long = 8;
        long b_long = 4;
        double a_double = 1.25;
        double b_double = 4.25;
        byte a_byte = 4;
        byte b_byte = 0;
        short a_short = 5;
        short b_short = 4;
        V3 a_V3 = new V3() { X = 4.5f, Y = 4.5f, Z = 3.5f };
        V3 b_V3 = new V3() { X = 0.5f, Y = 2.5f, Z = 3.5f };
        I2 a_I2 = new I2() { A = 5, B = 5 };
        I2 b_I2 = new I2() { A = 8, B = 1 };
        L3 a_L3 = new L3() { A = 7, B = 2, C = 5 };
        L3 b_L3 = new L3() { A = 7, B = 3, C = 3 };
        s.F4 *= a_float;
        if (c.F12 == s.F12)
        {
            s.F17.A = (int)b_float;
        }
        else
        {
            c.F1 = (q.F1 * 7);
            c.F2 = (c.F3 - 7);
            c.F3 = (q.F1 - 4);
        }
        int k356188 = 0;
        do
        {
            c.F5 = c.Flt[1];
            b_long = s.F8;
            k356188++;
        } while (k356188 < 2);
        s.F15.Z = (c.F6 - c.F16.Z);
        G(ref a_int);
        b_int = H(s.F17.A, s.F15.X);
        c.F3 = (c.Arr[j & 3] * c.V);
        if (a_float > b_float)
        {
            a_int--;
        }
        else
        {
            c.F19 = c.F19;
        }
        q.F8 = b_long;
        s.F15.X = (s.F5 + 6.5f);
        s.F15.Y = 1.5f;
        s.F15.Z = 5.5f;
        c.F0 = (int)a_long;
        c.F1 = (c.F2 + 4);
        c.F2 = s.F12.Length;
        if (a_float > b_float)
        {
            c.Arr[j & 3] = s.F1;
        }
        else
        {
            c.F5 = s.F16.X;
        }
        s.F17.A = 6;
        s.F4 = c.Vec[j & 3].Y;
        return s.F4;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M5(C c, S q, int j)
    {
        S s = q;
        int a_int = 1;
        int b_int = 1;
        float a_float = 7.5f;
        float b_float = 2.5f;
        long a_long = 1;
        long b_long = 3;
        double a_double = 2.25;
        double b_double = 0.25;
        byte a_byte = 8;
        byte b_byte = 3;
        short a_short = 1;
        short b_short = 5;
        V3 a_V3 = new V3() { X = 5.5f, Y = 7.5f, Z = 5.5f };
        V3 b_V3 = new V3() { X = 4.5f, Y = 4.5f, Z = 6.5f };
        I2 a_I2 = new I2() { A = 5, B = 3 };
        I2 b_I2 = new I2() { A = 1, B = 6 };
        L3 a_L3 = new L3() { A = 6, B = 0, C = 0 };
        L3 b_L3 = new L3() { A = 7, B = 1, C = 2 };
        if (c.F12 == s.F12)
        {
            s = q;
            q.F0 = 1;
        }
        else
        {
            c.Arr[j & 3] -= 1;
        }
        b_double = (c.F11 + 7.25);
        if (a_int < b_int)
        {
            q.F0 -= (s.F17.B - c.F1);
        }
        else
        {
            G(ref a_int);
            b_int = H(c.V, b_float);
        }
        if (c.F14)
        {
            c.F1 = (s.F2 - c.F1);
            c.F2 = (s.F1 + 8);
            c.F3 = a_int;
        }
        else
        {
            q.F16 = c.F16;
        }
        int k755251 = 0;
        do
        {
            s.F1 = (c.F0 + c.F0);
            s.F2 = (s.F1 * c.F0);
            s.F3 = a_int / 3;
            c.F4 = b_float;
            k755251++;
        } while (k755251 < 2);
        if (c.F12 == s.F12)
        {
            a_int--;
        }
        else
        {
            q.F4 = c.F5;
        }
        j--;
        s.F5 = c.F5;
        s = q;
        q.F1 = 1;
        c.F5 += (b_float - 7.5f);
        s.F18.B += (b_long * 4);
        c.F2 = (c.F2 + 3);
        c.F3 = (c.F2 - 5);
        c.F4 = (c.F5 - a_float);
        c.F5 = q.F4;
        c.F18.B = (a_long * s.F7);
        return c.F18.B;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M6(C c, S q, int j)
    {
        S s = q;
        int a_int = 3;
        int b_int = 3;
        float a_float = 4.5f;
        float b_float = 3.5f;
        long a_long = 6;
        long b_long = 2;
        double a_double = 2.25;
        double b_double = 7.25;
        byte a_byte = 1;
        byte b_byte = 2;
        short a_short = 0;
        short b_short = 5;
        V3 a_V3 = new V3() { X = 7.5f, Y = 4.5f, Z = 4.5f };
        V3 b_V3 = new V3() { X = 2.5f, Y = 3.5f, Z = 2.5f };
        I2 a_I2 = new I2() { A = 5, B = 6 };
        I2 b_I2 = new I2() { A = 0, B = 3 };
        L3 a_L3 = new L3() { A = 7, B = 3, C = 3 };
        L3 b_L3 = new L3() { A = 2, B = 4, C = 2 };
        int k252897 = 0;
        do
        {
            G(ref a_int);
            b_int = H(q.F1, c.F16.W);
            c.F1 = 1;
            c.F2 = (c.Arr[1] * c.Arr[2]);
            k252897++;
        } while (k252897 < 2);
        s = q;
        q.F3 = 1;
        int k900923 = 0;
        do
        {
            a_int = a_int;
            s.F0 = 0;
            s.F1 = (a_int < b_int ? 1 : 2);
            s.F2 = 1;
            k900923++;
        } while (k900923 < 2);
        s.F18.A = (s.F7 - a_long);
        s.F18.B = 0;
        s.F18.C = (s.F8 * b_long);
        c.F1 = (s.F0 * c.F17.B);
        c.F2 = 6;
        c.F3 = (c.F0 - a_int);
        c.F4 = (a_float * 5.5f);
        G(ref a_int);
        b_int = H(c.F1, b_float);
        s.F1 = 4;
        b_float *= (b_float + 3.5f);
        c.F14 = true;
        s.F19.C = a_byte;
        s = q;
        q.F3 = 1;
        int k579109 = 0;
        do
        {
            c.F0 = 8;
            c.F1 = 3;
            s.F7 += (b_long - s.F8);
            k579109++;
        } while (k579109 < 2);
        c.F18.B = b_long;
        return c.F18.B;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static S M7(C c, S q, int j)
    {
        S s = q;
        int a_int = 8;
        int b_int = 5;
        float a_float = 6.5f;
        float b_float = 6.5f;
        long a_long = 2;
        long b_long = 7;
        double a_double = 6.25;
        double b_double = 3.25;
        byte a_byte = 7;
        byte b_byte = 5;
        short a_short = 4;
        short b_short = 0;
        V3 a_V3 = new V3() { X = 0.5f, Y = 3.5f, Z = 5.5f };
        V3 b_V3 = new V3() { X = 3.5f, Y = 2.5f, Z = 1.5f };
        I2 a_I2 = new I2() { A = 8, B = 7 };
        I2 b_I2 = new I2() { A = 0, B = 1 };
        L3 a_L3 = new L3() { A = 4, B = 6, C = 5 };
        L3 b_L3 = new L3() { A = 5, B = 4, C = 2 };
        if (s.F0 != 3)
        {
            G(ref a_int);
            b_int = H(c.F0, c.F5);
        }
        else
        {
            j++;
        }
        b_int--;
        s.F16 = new V4() { X = 0.5f, Y = 7.5f, Z = 7.5f, W = 5.5f };
        c.F2 = b_int % 5;
        c.F3 = (int)b_float;
        c.F5 += (s.F4 + 5.5f);
        if (a_int < b_int)
        {
            s.F3 = 3;
        }
        else
        {
            c.F10 = (short)(s.F10 - a_short);
        }
        q.F9 = a_byte;
        q.F4 = c.F15.Y;
        s.F1 = (c.F17.A - 2);
        G(ref a_int);
        b_int = H(b_int, b_float);
        if (s.F0 != 3)
        {
            c.F14 = s.F14;
        }
        else
        {
            a_float = (c.Flt[1] * s.F16.W);
        }
        int k585970 = 0;
        do
        {
            c.F15.X = 1.5f;
            c.F15.Y = 4.5f;
            c.F15.Z = 3.5f;
            s.F7 = (c.F8 + s.F18.A);
            k585970++;
        } while (k585970 < 2);
        s = q;
        return s;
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
