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
    [MethodImpl(MethodImplOptions.NoInlining)] static long M0(C c, S q, int j)
    {
        S s = q;
        int a_int = 1;
        int b_int = 1;
        float a_float = 7.5f;
        float b_float = 6.5f;
        long a_long = 1;
        long b_long = 0;
        double a_double = 6.25;
        double b_double = 7.25;
        byte a_byte = 3;
        byte b_byte = 5;
        short a_short = 0;
        short b_short = 8;
        V3 a_V3 = new V3() { X = 3.5f, Y = 0.5f, Z = 7.5f };
        V3 b_V3 = new V3() { X = 3.5f, Y = 3.5f, Z = 7.5f };
        I2 a_I2 = new I2() { A = 6, B = 2 };
        I2 b_I2 = new I2() { A = 5, B = 8 };
        L3 a_L3 = new L3() { A = 4, B = 8, C = 0 };
        L3 b_L3 = new L3() { A = 6, B = 2, C = 8 };
        c.F0 = a_int / 3;
        c.F1 = (c.Arr[1] - q.F3);
        c.F2 = q.F1;
        c.F3 = (b_int - q.F0);
        int k58849 = 0;
        do
        {
            G(ref a_int);
            b_int = H(a_int, s.F5);
            q.F13 = s.F12;
            k58849++;
        } while (k58849 < 2);
        if (a_float > b_float)
        {
            c.F10 = c.F10;
        }
        else
        {
            G(ref a_int);
            b_int = H(c.F1, s.F15.Y);
        }
        c.F1 = c.F3;
        c.F2 = (a_int + 6);
        c.F3 = 8;
        c.F4 = a_float;
        c.F18.A = 2;
        c.F18.B = 3;
        c.F18.C = 4;
        if (a_float > b_float)
        {
            c.F2 = s.F0;
            c.F3 = (a_int * 7);
        }
        else
        {
            c.Vec[j & 3].Y -= 3.5f;
        }
        c.F18 = new L3() { A = 6, B = 8, C = 8 };
        c.F0 = 8;
        c.F1 = (b_int - 4);
        c.F1 = (a_int + b_int);
        c.F2 = b_int;
        if (a_int < b_int)
        {
            G(ref a_int);
            b_int = H(s.F17.A, c.F4);
        }
        else
        {
            j++;
        }
        s.F19.A = 7;
        s.F19.B = 0;
        s.F19.C = 4;
        s.F18.A = 1;
        c.F18.C = (a_long - 2);
        return c.F18.C;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static V3 M1(C c, S q, int j)
    {
        S s = q;
        int a_int = 5;
        int b_int = 8;
        float a_float = 3.5f;
        float b_float = 0.5f;
        long a_long = 6;
        long b_long = 4;
        double a_double = 1.25;
        double b_double = 0.25;
        byte a_byte = 5;
        byte b_byte = 7;
        short a_short = 1;
        short b_short = 1;
        V3 a_V3 = new V3() { X = 2.5f, Y = 5.5f, Z = 1.5f };
        V3 b_V3 = new V3() { X = 3.5f, Y = 8.5f, Z = 5.5f };
        I2 a_I2 = new I2() { A = 4, B = 8 };
        I2 b_I2 = new I2() { A = 3, B = 1 };
        L3 a_L3 = new L3() { A = 8, B = 8, C = 8 };
        L3 b_L3 = new L3() { A = 6, B = 2, C = 7 };
        c.F12 = q.F12;
        s.F1 = (s.F3 + 3);
        s.F2 = (s.F2 * 0);
        s.F3 = 3;
        s.F4 = (c.F16.W * c.Flt[1]);
        c.F18.A = 6;
        c.F18.B = 6;
        c.F18.C = 5;
        s.F0 = (c.F17.B * c.Arr[j & 3]);
        s.F1 = (c.F2 * 8);
        s.F2 = (c.Arr[j & 3] * s.F2);
        s.F3 = (c.Arr[2] * 8);
        int k710161 = 0;
        do
        {
            b_int++;
            s.F1 = (b_int + 3);
            s.F2 = (q.F1 - 4);
            s.F3 = (c.F0 * b_int);
            k710161++;
        } while (k710161 < 2);
        int k781994 = 0;
        do
        {
            c.F17.A = (s.F2 + 5);
            c.F17.B = (s.F17.A - q.F3);
            G(ref a_int);
            b_int = H(c.F3, c.F6);
            k781994++;
        } while (k781994 < 2);
        s.F18.A += (c.F8 * 4);
        G(ref a_int);
        b_int = H(c.F17.B, q.F5);
        s.F7 = s.F8;
        c.F19.A = (byte)(c.F19.C - 2);
        c.F0++;
        c.F2 = (c.V - a_int);
        c.F3 = c.Arr.Length;
        c.F4 = s.F15.Z;
        c.F5 = (q.F5 - c.F4);
        b_V3 = s.F15;
        return b_V3;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static I2 M2(C c, S q, int j)
    {
        S s = q;
        int a_int = 7;
        int b_int = 3;
        float a_float = 4.5f;
        float b_float = 7.5f;
        long a_long = 3;
        long b_long = 0;
        double a_double = 0.25;
        double b_double = 5.25;
        byte a_byte = 4;
        byte b_byte = 6;
        short a_short = 2;
        short b_short = 0;
        V3 a_V3 = new V3() { X = 8.5f, Y = 6.5f, Z = 2.5f };
        V3 b_V3 = new V3() { X = 4.5f, Y = 0.5f, Z = 8.5f };
        I2 a_I2 = new I2() { A = 4, B = 6 };
        I2 b_I2 = new I2() { A = 0, B = 2 };
        L3 a_L3 = new L3() { A = 7, B = 5, C = 4 };
        L3 b_L3 = new L3() { A = 0, B = 5, C = 8 };
        a_I2 = c.F17;
        c.F11 = 1.25;
        c.F1 = 1;
        c.F2 = (c.Arr[2] + 7);
        q.F14 = true;
        c.Vec[1].X -= (c.F16.Z + 8.5f);
        q.F16 = new V4() { X = 8.5f, Y = 4.5f, Z = 3.5f, W = 6.5f };
        s.F0 = 4;
        s.F1 = (b_int - q.F0);
        s.F2 = (c.F0 - s.F3);
        s.F3 = s.F0;
        if (s.F0 != 3)
        {
            q.F8 = (c.F8 - b_long);
        }
        else
        {
            c.F2 = c.F17.A;
            c.F3 = c.F1;
        }
        c.F7 += (c.F18.C - 3);
        b_long = (s.F7 - 8);
        s.F0 = a_int;
        s.F1 = c.F0;
        s.F2 = a_int / 3;
        q.F17 = q.F17;
        q.F17 = b_I2;
        return q.F17;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static V4 M3(C c, S q, int j)
    {
        S s = q;
        int a_int = 2;
        int b_int = 4;
        float a_float = 6.5f;
        float b_float = 5.5f;
        long a_long = 6;
        long b_long = 0;
        double a_double = 1.25;
        double b_double = 6.25;
        byte a_byte = 7;
        byte b_byte = 5;
        short a_short = 5;
        short b_short = 7;
        V3 a_V3 = new V3() { X = 5.5f, Y = 6.5f, Z = 0.5f };
        V3 b_V3 = new V3() { X = 5.5f, Y = 4.5f, Z = 4.5f };
        I2 a_I2 = new I2() { A = 4, B = 5 };
        I2 b_I2 = new I2() { A = 7, B = 6 };
        L3 a_L3 = new L3() { A = 2, B = 2, C = 0 };
        L3 b_L3 = new L3() { A = 2, B = 1, C = 2 };
        c.F2 = (a_int * s.F0);
        c.F3 = (c.F1 * 7);
        s.F0 = 3;
        if (a_long == b_long)
        {
            b_I2 = s.F17;
        }
        else
        {
            c.Arr[2] = c.F0;
        }
        if (a_long == b_long)
        {
            s.F17.A -= 4;
        }
        else
        {
            j++;
        }
        s.F18.B = 5;
        c.F16.X = 5.5f;
        c.F16.Y = 3.5f;
        c.F16.Z = (c.F6 + 4.5f);
        c.F16.W = 5.5f;
        a_int = (c.Arr[2] + 1);
        a_int++;
        c.F18.B = s.F8;
        c.F0--;
        if (a_long == b_long)
        {
            q.F1 += (c.Arr[j & 3] + 4);
        }
        else
        {
            G(ref a_int);
            b_int = H(a_int, c.F6);
        }
        q.F11 = (a_double + 3.25);
        c.F16 = new V4() { X = 7.5f, Y = 1.5f, Z = 4.5f, W = 0.5f };
        return c.F16;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M4(C c, S q, int j)
    {
        S s = q;
        int a_int = 6;
        int b_int = 7;
        float a_float = 6.5f;
        float b_float = 4.5f;
        long a_long = 6;
        long b_long = 7;
        double a_double = 1.25;
        double b_double = 0.25;
        byte a_byte = 0;
        byte b_byte = 2;
        short a_short = 8;
        short b_short = 5;
        V3 a_V3 = new V3() { X = 3.5f, Y = 8.5f, Z = 2.5f };
        V3 b_V3 = new V3() { X = 5.5f, Y = 5.5f, Z = 0.5f };
        I2 a_I2 = new I2() { A = 6, B = 4 };
        I2 b_I2 = new I2() { A = 3, B = 0 };
        L3 a_L3 = new L3() { A = 8, B = 8, C = 5 };
        L3 b_L3 = new L3() { A = 7, B = 6, C = 6 };
        s.F1 = 7;
        s.F2 = (s.F3 - a_int);
        s.F3 = 6;
        s.F4 = 0.5f;
        q.F14 = q.F14;
        a_int = (a_int * s.F1);
        c.F0 = (s.F1 + 3);
        c.F1 = 0;
        c.F2 = 1;
        c.F0 = b_int;
        c.F1 = (s.F17.B * q.F1);
        int k291955 = 0;
        do
        {
            a_int--;
            G(ref a_int);
            b_int = H(q.F0, c.F4);
            k291955++;
        } while (k291955 < 2);
        b_float *= (c.Flt[j & 3] - c.F15.Z);
        if (a_long == b_long)
        {
            c.F1 = c.Arr.Length;
        }
        else
        {
            s.F1 = (s.F0 + 3);
            s.F2 = (c.F17.B - c.F2);
            s.F3 = (q.F0 * b_int);
        }
        a_short = c.F10;
        s.F3 = 3;
        q.F16 = s.F16;
        c.F17 = q.F17;
        c.F8 = (a_long + 7);
        return c.F8;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static string M5(C c, S q, int j)
    {
        S s = q;
        int a_int = 5;
        int b_int = 1;
        float a_float = 0.5f;
        float b_float = 7.5f;
        long a_long = 2;
        long b_long = 8;
        double a_double = 8.25;
        double b_double = 3.25;
        byte a_byte = 5;
        byte b_byte = 5;
        short a_short = 7;
        short b_short = 2;
        V3 a_V3 = new V3() { X = 7.5f, Y = 8.5f, Z = 6.5f };
        V3 b_V3 = new V3() { X = 8.5f, Y = 6.5f, Z = 5.5f };
        I2 a_I2 = new I2() { A = 8, B = 0 };
        I2 b_I2 = new I2() { A = 5, B = 8 };
        L3 a_L3 = new L3() { A = 5, B = 6, C = 1 };
        L3 b_L3 = new L3() { A = 0, B = 5, C = 5 };
        s = q;
        q.F0 = 1;
        int k665169 = 0;
        do
        {
            s.F1 = s.F2;
            s.F2 = (c.Arr[j & 3] * 8);
            s.F3 = q.F2;
            s.F4 = 1.5f;
            s.F8 = (c.F7 - a_long);
            k665169++;
        } while (k665169 < 2);
        s.F17.A = 3;
        s.F17.B = 8;
        c.F16.X = 2.5f;
        c.F16.Y = b_float;
        c.F16.Z = 0.5f;
        c.F16.W = c.Flt[j & 3];
        c.F16.W = (a_float + 4.5f);
        c.F0++;
        q.F5 = c.F4;
        s = q;
        q.F1 = 1;
        b_short = (short)(s.F10 + 6);
        s.F8 -= 7;
        s.F10 = a_short;
        j--;
        c.F13 = "s5";
        return c.F13;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static I2 M6(C c, S q, int j)
    {
        S s = q;
        int a_int = 0;
        int b_int = 1;
        float a_float = 1.5f;
        float b_float = 2.5f;
        long a_long = 6;
        long b_long = 3;
        double a_double = 2.25;
        double b_double = 4.25;
        byte a_byte = 6;
        byte b_byte = 8;
        short a_short = 1;
        short b_short = 6;
        V3 a_V3 = new V3() { X = 3.5f, Y = 3.5f, Z = 6.5f };
        V3 b_V3 = new V3() { X = 4.5f, Y = 0.5f, Z = 7.5f };
        I2 a_I2 = new I2() { A = 2, B = 5 };
        I2 b_I2 = new I2() { A = 5, B = 5 };
        L3 a_L3 = new L3() { A = 8, B = 6, C = 4 };
        L3 b_L3 = new L3() { A = 1, B = 4, C = 5 };
        c.F0 = c.F1;
        c.F1 = 0;
        c.F2 = (c.F0 + c.Arr[2]);
        if (a_long == b_long)
        {
            s.F17.A = c.F17.A;
            s.F17.B = 1;
        }
        else
        {
            c.Vec[j & 3].Y = 0.5f;
        }
        s.F1 = (int)a_long;
        c.F0 = (c.Arr[j & 3] - 3);
        c.F1 = a_int / 3;
        c.F2 = (b_int * 3);
        c.F3 = c.F1;
        s.F1 = (c.F2 - 5);
        s.F2 = (b_int + a_int);
        s.F3 = (s.F1 + c.F1);
        s.F4 = (a_float - s.F16.X);
        c.F15 = c.F15;
        c.F10 = (short)(b_short + 0);
        c.F15.Y *= (c.F15.Y * 3.5f);
        if (s.F0 != 3)
        {
            q.F17 = b_I2;
        }
        else
        {
            c.F17.A = (c.Arr[j & 3] + 0);
            c.F17.B = s.F12.Length;
        }
        int k687852 = 0;
        do
        {
            c.F17.A = (c.F1 - 0);
            c.F17.B = (q.F2 * 7);
            c.F1 = s.F17.B;
            k687852++;
        } while (k687852 < 2);
        c.F12 = s.F13;
        s.F16.Z = (b_float + a_float);
        s.F17 = a_I2;
        return s.F17;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int M7(C c, S q, int j)
    {
        S s = q;
        int a_int = 8;
        int b_int = 7;
        float a_float = 8.5f;
        float b_float = 7.5f;
        long a_long = 0;
        long b_long = 8;
        double a_double = 2.25;
        double b_double = 0.25;
        byte a_byte = 5;
        byte b_byte = 3;
        short a_short = 1;
        short b_short = 5;
        V3 a_V3 = new V3() { X = 2.5f, Y = 0.5f, Z = 5.5f };
        V3 b_V3 = new V3() { X = 7.5f, Y = 3.5f, Z = 7.5f };
        I2 a_I2 = new I2() { A = 3, B = 7 };
        I2 b_I2 = new I2() { A = 4, B = 2 };
        L3 a_L3 = new L3() { A = 2, B = 3, C = 7 };
        L3 b_L3 = new L3() { A = 8, B = 2, C = 3 };
        c.Vec[1].X = 6.5f;
        G(ref a_int);
        b_int = H(b_int, a_float);
        c.F0 = (a_int - 3);
        c.F1 = (s.F2 + 1);
        c.F2 = a_int << 2;
        c.F3 = (s.F0 * b_int);
        s.F19.A = 5;
        s.F19.B = s.F9;
        s.F19.C = 6;
        b_long -= (long)(uint)b_int * 8;
        c.F18.A = 8;
        c.F18.B = 6;
        c.F18.C = (s.F7 - c.F8);
        s.F19.A = 5;
        s.F19.B = 6;
        s.F19.C = (byte)(c.F9 + 3);
        s.F2 = 2;
        s.F3 = a_int;
        j--;
        a_double = (b_double * 1.25);
        s.F2 = 5;
        s.F3 = b_int;
        s.F4 = (s.F4 + 0.5f);
        int k646604 = 0;
        do
        {
            G(ref a_int);
            b_int = H(c.Arr[j & 3], q.F4);
            s.F1 = c.F3;
            s.F2 = c.Arr.Length;
            k646604++;
        } while (k646604 < 2);
        s.F2 = (a_int * s.F1);
        return s.F2;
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
