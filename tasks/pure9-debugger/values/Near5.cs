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
        int a_int = 4;
        int b_int = 8;
        float a_float = 7.5f;
        float b_float = 0.5f;
        long a_long = 1;
        long b_long = 7;
        double a_double = 6.25;
        double b_double = 3.25;
        byte a_byte = 3;
        byte b_byte = 4;
        short a_short = 6;
        short b_short = 1;
        V3 a_V3 = new V3() { X = 2.5f, Y = 0.5f, Z = 3.5f };
        V3 b_V3 = new V3() { X = 2.5f, Y = 5.5f, Z = 8.5f };
        I2 a_I2 = new I2() { A = 3, B = 4 };
        I2 b_I2 = new I2() { A = 6, B = 2 };
        L3 a_L3 = new L3() { A = 5, B = 0, C = 1 };
        L3 b_L3 = new L3() { A = 4, B = 5, C = 7 };
        s.F17.B = 6;
        j--;
        c.F2 = 3;
        c.F3 = (b_int - 4);
        c.F17.B = (c.F2 * 1);
        c.F6 = (a_float * c.F5);
        c.V = (s.F17.A + 0);
        c.F2 = c.F3;
        c.F3 = (a_int + a_int);
        c.F4 = 4.5f;
        s.F2 = (c.F2 - 0);
        s.F3 = (s.F17.B - 2);
        s.F4 = q.F4;
        s.F5 = 5.5f;
        s.F1 *= b_int % 5;
        c.F7 += 7;
        c.F16.X = 2.5f;
        c.F16.Y = 6.5f;
        c.F16.Z = 6.5f;
        c.F16.W = 4.5f;
        b_float = (s.F16.Y + c.F6);
        q.F16 = new V4() { X = 6.5f, Y = 3.5f, Z = 4.5f, W = 6.5f };
        return q.F16;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static long M1(C c, S q, int j)
    {
        S s = q;
        int a_int = 4;
        int b_int = 7;
        float a_float = 6.5f;
        float b_float = 5.5f;
        long a_long = 7;
        long b_long = 2;
        double a_double = 0.25;
        double b_double = 7.25;
        byte a_byte = 4;
        byte b_byte = 2;
        short a_short = 0;
        short b_short = 8;
        V3 a_V3 = new V3() { X = 7.5f, Y = 3.5f, Z = 4.5f };
        V3 b_V3 = new V3() { X = 4.5f, Y = 7.5f, Z = 0.5f };
        I2 a_I2 = new I2() { A = 4, B = 4 };
        I2 b_I2 = new I2() { A = 5, B = 2 };
        L3 a_L3 = new L3() { A = 4, B = 1, C = 0 };
        L3 b_L3 = new L3() { A = 7, B = 7, C = 3 };
        int k795026 = 0;
        do
        {
            c.F2 = (s.F2 + s.F17.A);
            c.F3 = (c.F17.A - c.F3);
            c.F4 = c.F15.Y;
            q.F14 = q.F14;
            k795026++;
        } while (k795026 < 2);
        c.F2 = (s.F17.A + 7);
        c.F3 = a_int;
        c.F4 = 4.5f;
        if (c.F12 == s.F12)
        {
            G(ref a_int);
            b_int = H(q.F1, s.F15.Y);
        }
        else
        {
            G(ref a_int);
            b_int = H(c.Arr[j & 3], s.F6);
        }
        a_int++;
        s = q;
        q.F0 = 1;
        if (a_int < b_int)
        {
            c.F2 = (b_int - c.F0);
            c.F3 = b_int % 5;
            c.F4 = (c.F15.Z - s.F6);
            c.F5 = (c.F5 - 4.5f);
        }
        else
        {
            G(ref a_int);
            b_int = H(q.F1, s.F4);
        }
        c.F0 = 7;
        c.F1 = (b_int - 5);
        c.F2 = 6;
        c.F3 = 4;
        s.F0 -= b_int;
        s.F3 += 5;
        int k251604 = 0;
        do
        {
            c.Flt[1] = (q.F5 * 2.5f);
            s.F7 += 3;
            k251604++;
        } while (k251604 < 2);
        s = q;
        q.F3 = 1;
        c.F7 = (b_long + 1);
        return c.F7;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static float M2(C c, S q, int j)
    {
        S s = q;
        int a_int = 7;
        int b_int = 3;
        float a_float = 7.5f;
        float b_float = 0.5f;
        long a_long = 4;
        long b_long = 7;
        double a_double = 0.25;
        double b_double = 3.25;
        byte a_byte = 8;
        byte b_byte = 3;
        short a_short = 1;
        short b_short = 1;
        V3 a_V3 = new V3() { X = 2.5f, Y = 3.5f, Z = 7.5f };
        V3 b_V3 = new V3() { X = 6.5f, Y = 8.5f, Z = 0.5f };
        I2 a_I2 = new I2() { A = 3, B = 2 };
        I2 b_I2 = new I2() { A = 1, B = 6 };
        L3 a_L3 = new L3() { A = 2, B = 7, C = 1 };
        L3 b_L3 = new L3() { A = 4, B = 7, C = 0 };
        c.F11 = a_double;
        s.F0 = (c.F0 * 6);
        c.F0 = (a_int + q.F0);
        c.F1 = s.F2;
        c.F2 = s.F3;
        c.F1 = 2;
        c.F2 = (s.F3 - c.F2);
        c.F3 = (b_int + s.F3);
        s.F2 = 0;
        s.F3 = s.F17.B;
        c.F17.A = 2;
        c.F17.B = (c.V + 5);
        j++;
        if (s.F0 != 3)
        {
            s = q;
            q.F3 = 1;
        }
        else
        {
            c.F2 = (q.F3 - 8);
            c.F3 = (q.F1 - c.F17.B);
            c.F4 = (c.F4 + 8.5f);
        }
        if (a_int < b_int)
        {
            s.F19.A = (byte)(s.F19.A * s.F9);
            s.F19.B = s.F19.C;
            s.F19.C = 7;
        }
        else
        {
            j--;
        }
        c.F15.X = 6.5f;
        c.F15.Y = 3.5f;
        c.F15.Z = c.F16.X;
        c.F1 = a_int << 2;
        c.F2 = (s.F0 - 3);
        c.F3 = (a_int + b_int);
        c.F4 = s.F6;
        s.F1 = 4;
        s.F2 = 7;
        s.F3 = (int)b_float;
        s.F4 = b_float;
        c.F6 = 6.5f;
        return c.F6;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static float M3(C c, S q, int j)
    {
        S s = q;
        int a_int = 8;
        int b_int = 0;
        float a_float = 6.5f;
        float b_float = 4.5f;
        long a_long = 2;
        long b_long = 1;
        double a_double = 6.25;
        double b_double = 8.25;
        byte a_byte = 3;
        byte b_byte = 7;
        short a_short = 2;
        short b_short = 0;
        V3 a_V3 = new V3() { X = 0.5f, Y = 4.5f, Z = 6.5f };
        V3 b_V3 = new V3() { X = 3.5f, Y = 7.5f, Z = 7.5f };
        I2 a_I2 = new I2() { A = 7, B = 0 };
        I2 b_I2 = new I2() { A = 8, B = 0 };
        L3 a_L3 = new L3() { A = 6, B = 6, C = 0 };
        L3 b_L3 = new L3() { A = 2, B = 3, C = 1 };
        c.F18.A = 6;
        c.F18.B = 7;
        c.F18.C = 0;
        c.F2 = (c.F17.B + 5);
        c.F3 = s.F1;
        c.F4 = c.Flt[1];
        if (c.F12 == s.F12)
        {
            a_int--;
        }
        else
        {
            c.Arr[j & 3] = (q.F1 - 0);
        }
        b_I2 = new I2() { A = 5, B = 6 };
        c.F3 += (s.F0 * s.F17.A);
        int k593408 = 0;
        do
        {
            G(ref a_int);
            b_int = H(c.F0, c.F5);
            c.F11 = (a_double - a_double);
            k593408++;
        } while (k593408 < 2);
        s = q;
        q.F1 = 1;
        s.F18 = c.F18;
        c.F2 = (c.F0 * b_int);
        c.F3 = (c.F0 + 4);
        c.F4 = 4.5f;
        c.F5 = (s.F16.W - s.F15.Y);
        s.F15.X = 0.5f;
        s.F15.Y = 1.5f;
        s.F15.Z = (q.F5 - c.F4);
        s.F0 = (c.F3 - 4);
        s.F1 = a_int;
        s.F2 = (s.F17.A - 6);
        s.F3 = (c.F2 + a_int);
        G(ref a_int);
        b_int = H(c.V, b_float);
        b_float = a_float;
        return b_float;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static string M4(C c, S q, int j)
    {
        S s = q;
        int a_int = 2;
        int b_int = 2;
        float a_float = 5.5f;
        float b_float = 2.5f;
        long a_long = 0;
        long b_long = 4;
        double a_double = 8.25;
        double b_double = 4.25;
        byte a_byte = 4;
        byte b_byte = 7;
        short a_short = 1;
        short b_short = 3;
        V3 a_V3 = new V3() { X = 7.5f, Y = 2.5f, Z = 2.5f };
        V3 b_V3 = new V3() { X = 4.5f, Y = 2.5f, Z = 1.5f };
        I2 a_I2 = new I2() { A = 5, B = 8 };
        I2 b_I2 = new I2() { A = 0, B = 7 };
        L3 a_L3 = new L3() { A = 4, B = 0, C = 2 };
        L3 b_L3 = new L3() { A = 6, B = 2, C = 3 };
        c.F1 = (b_int - 0);
        c.F2 = (s.F3 - c.Arr[1]);
        c.F3 = 2;
        s.F13 = c.F12;
        c.F16.X = (s.F6 - s.F15.Z);
        c.F16.Y = (a_float + 7.5f);
        c.F16.Z = q.F6;
        c.F16.W = 2.5f;
        s.F0 = 6;
        s.F1 = 1;
        s.F2 = (s.F17.A - 8);
        s.F8 = (c.F18.A * 1);
        c.F17.B = q.F3;
        c.F10 = 0;
        s.F11 = b_double;
        G(ref a_int);
        b_int = H(s.F3, b_float);
        c.F17.A = a_int << 2;
        s.F19.A = 2;
        s.F19.B = c.F9;
        s.F19.C = 3;
        s.F17.A = (q.F1 - 1);
        s.F17.B = (c.F2 + a_int);
        s.F12 = c.F13;
        return s.F12;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static S M5(C c, S q, int j)
    {
        S s = q;
        int a_int = 8;
        int b_int = 8;
        float a_float = 8.5f;
        float b_float = 6.5f;
        long a_long = 6;
        long b_long = 1;
        double a_double = 1.25;
        double b_double = 5.25;
        byte a_byte = 4;
        byte b_byte = 6;
        short a_short = 2;
        short b_short = 7;
        V3 a_V3 = new V3() { X = 0.5f, Y = 0.5f, Z = 1.5f };
        V3 b_V3 = new V3() { X = 4.5f, Y = 3.5f, Z = 6.5f };
        I2 a_I2 = new I2() { A = 2, B = 8 };
        I2 b_I2 = new I2() { A = 7, B = 2 };
        L3 a_L3 = new L3() { A = 5, B = 1, C = 4 };
        L3 b_L3 = new L3() { A = 1, B = 6, C = 4 };
        s.F1 = 6;
        s.F2 = b_int;
        s.F3 = 2;
        c.F16 = new V4() { X = 6.5f, Y = 7.5f, Z = 1.5f, W = 1.5f };
        c.F15.X -= 7.5f;
        c.F1 = 7;
        c.F2 = 1;
        c.F3 = 4;
        c.F15.X = 5.5f;
        c.F15.Y = 4.5f;
        c.F15.Z = 7.5f;
        q.F11 = (c.F11 + c.F11);
        b_short = 0;
        if (c.F14)
        {
            s.F18.A *= 3;
        }
        else
        {
            a_L3 = new L3() { A = 3, B = 2, C = 2 };
        }
        G(ref a_int);
        b_int = H(q.F3, s.F16.Z);
        c.F2 = s.F12.Length;
        c.F3 = (q.F3 * c.F2);
        c.F4 = (b_float - q.F6);
        int k587483 = 0;
        do
        {
            s = q;
            q.F0 = 1;
            G(ref a_int);
            b_int = H(s.F1, c.F15.Y);
            k587483++;
        } while (k587483 < 2);
        b_long = 5;
        s = q;
        return s;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static float M6(C c, S q, int j)
    {
        S s = q;
        int a_int = 3;
        int b_int = 3;
        float a_float = 6.5f;
        float b_float = 4.5f;
        long a_long = 7;
        long b_long = 7;
        double a_double = 6.25;
        double b_double = 8.25;
        byte a_byte = 6;
        byte b_byte = 3;
        short a_short = 5;
        short b_short = 5;
        V3 a_V3 = new V3() { X = 6.5f, Y = 0.5f, Z = 3.5f };
        V3 b_V3 = new V3() { X = 7.5f, Y = 7.5f, Z = 7.5f };
        I2 a_I2 = new I2() { A = 3, B = 3 };
        I2 b_I2 = new I2() { A = 1, B = 7 };
        L3 a_L3 = new L3() { A = 0, B = 2, C = 0 };
        L3 b_L3 = new L3() { A = 7, B = 1, C = 5 };
        if (c.F12 == s.F12)
        {
            G(ref a_int);
            b_int = H(c.F1, s.F6);
        }
        else
        {
            G(ref a_int);
            b_int = H(q.F2, c.Vec[1].X);
        }
        c.F0 = (c.F17.A - 7);
        c.F1 = (c.F17.B + 4);
        s.F19.A = (byte)(c.F9 * c.F9);
        if (a_float > b_float)
        {
            c.V -= 4;
        }
        else
        {
            b_short = (short)(a_short - 4);
        }
        int k545891 = 0;
        do
        {
            s.F1 = b_int;
            s.F2 = (c.V + c.Arr[j & 3]);
            s.F3 = (q.F2 + 0);
            s.F4 = (s.F5 * 3.5f);
            G(ref a_int);
            b_int = H(c.Arr[1], q.F6);
            k545891++;
        } while (k545891 < 2);
        b_long += (c.F18.A - 3);
        if (a_float > b_float)
        {
            G(ref a_int);
            b_int = H(s.F17.A, c.F4);
        }
        else
        {
            c.F10 = 4;
        }
        c.F5 = (s.F15.Z - b_float);
        G(ref a_int);
        b_int = H(c.F2, c.F4);
        q.F13 = s.F13;
        c.F15.X = 3.5f;
        c.F15.Y = (c.Vec[j & 3].Y - 2.5f);
        c.F15.Z = b_float;
        a_int++;
        q.F5 = (c.F6 * b_float);
        return q.F5;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static V4 M7(C c, S q, int j)
    {
        S s = q;
        int a_int = 5;
        int b_int = 3;
        float a_float = 2.5f;
        float b_float = 7.5f;
        long a_long = 6;
        long b_long = 5;
        double a_double = 5.25;
        double b_double = 0.25;
        byte a_byte = 6;
        byte b_byte = 8;
        short a_short = 4;
        short b_short = 1;
        V3 a_V3 = new V3() { X = 6.5f, Y = 5.5f, Z = 7.5f };
        V3 b_V3 = new V3() { X = 7.5f, Y = 5.5f, Z = 1.5f };
        I2 a_I2 = new I2() { A = 7, B = 1 };
        I2 b_I2 = new I2() { A = 2, B = 0 };
        L3 a_L3 = new L3() { A = 2, B = 1, C = 7 };
        L3 b_L3 = new L3() { A = 0, B = 8, C = 3 };
        if (a_long == b_long)
        {
            c.V *= (s.F0 * c.V);
        }
        else
        {
            j--;
        }
        s.F17.A = (a_int - s.F3);
        s.F17.B = 1;
        int k876513 = 0;
        do
        {
            s.F1 += c.F2;
            s.F2 = 5;
            s.F3 = (c.Arr[j & 3] - 5);
            s.F4 = (c.Flt[1] * s.F6);
            k876513++;
        } while (k876513 < 2);
        s = q;
        q.F2 = 1;
        s.F0 = (c.F17.A - 1);
        b_int *= 3;
        s.F3 = 4;
        c.F16.X = (a_float + b_float);
        c.F16.Y = 8.5f;
        c.F16.Z = 1.5f;
        c.F16.W = 2.5f;
        a_float = (a_float + 1.5f);
        q.F18 = s.F18;
        j--;
        a_L3 = c.F18;
        s.F16 = c.F16;
        return s.F16;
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
