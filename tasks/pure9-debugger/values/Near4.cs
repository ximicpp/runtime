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
        int a_int = 4;
        int b_int = 6;
        float a_float = 2.5f;
        float b_float = 1.5f;
        long a_long = 6;
        long b_long = 0;
        double a_double = 8.25;
        double b_double = 4.25;
        byte a_byte = 1;
        byte b_byte = 3;
        short a_short = 4;
        short b_short = 3;
        V3 a_V3 = new V3() { X = 4.5f, Y = 1.5f, Z = 6.5f };
        V3 b_V3 = new V3() { X = 3.5f, Y = 4.5f, Z = 8.5f };
        I2 a_I2 = new I2() { A = 4, B = 8 };
        I2 b_I2 = new I2() { A = 6, B = 6 };
        L3 a_L3 = new L3() { A = 3, B = 4, C = 1 };
        L3 b_L3 = new L3() { A = 4, B = 5, C = 3 };
        a_int--;
        b_float *= (c.F4 * 2.5f);
        s.F2 = c.F0;
        s.F3 = (a_int * 4);
        a_float -= (b_float + 4.5f);
        c.F12 = "s2";
        G(ref a_int);
        b_int = H(q.F1, a_float);
        s.F1 = a_int;
        s.F2 = (a_int - b_int);
        s.F3 = 4;
        s.F4 = 3.5f;
        b_int++;
        q.F5 *= (c.F5 - 2.5f);
        s = q;
        q.F2 = 1;
        c.F16 = c.F16;
        c.F16.Z = (c.Flt[j & 3] * q.F5);
        s.F15 = new V3() { X = 1.5f, Y = 6.5f, Z = 8.5f };
        return s.F15;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static V3 M1(C c, S q, int j)
    {
        S s = q;
        int a_int = 2;
        int b_int = 8;
        float a_float = 8.5f;
        float b_float = 0.5f;
        long a_long = 0;
        long b_long = 7;
        double a_double = 2.25;
        double b_double = 5.25;
        byte a_byte = 8;
        byte b_byte = 4;
        short a_short = 1;
        short b_short = 8;
        V3 a_V3 = new V3() { X = 3.5f, Y = 6.5f, Z = 7.5f };
        V3 b_V3 = new V3() { X = 1.5f, Y = 5.5f, Z = 6.5f };
        I2 a_I2 = new I2() { A = 3, B = 7 };
        I2 b_I2 = new I2() { A = 8, B = 5 };
        L3 a_L3 = new L3() { A = 2, B = 7, C = 4 };
        L3 b_L3 = new L3() { A = 0, B = 1, C = 7 };
        if (s.F0 != 3)
        {
            s.F17.A = 0;
            s.F17.B = 8;
        }
        else
        {
            b_int--;
        }
        a_short = (short)(q.F10 - c.F10);
        a_int--;
        s = q;
        q.F2 = 1;
        c.F15.X = (c.F5 + c.F16.X);
        c.F15.Y = 3.5f;
        c.F15.Z = 5.5f;
        j--;
        s.F19.A = 1;
        s.F19.B = 7;
        s.F19.C = (byte)(s.F9 * q.F9);
        c.Arr[1] = q.F1;
        a_int = q.F2;
        s.F11 = 4.25;
        if (a_long == b_long)
        {
            s.F17.A = (b_int - 4);
            s.F17.B = 3;
        }
        else
        {
            b_I2 = s.F17;
        }
        c.F16 = c.F16;
        c.F15 = new V3() { X = 7.5f, Y = 1.5f, Z = 5.5f };
        return c.F15;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int M2(C c, S q, int j)
    {
        S s = q;
        int a_int = 5;
        int b_int = 5;
        float a_float = 2.5f;
        float b_float = 7.5f;
        long a_long = 0;
        long b_long = 1;
        double a_double = 2.25;
        double b_double = 1.25;
        byte a_byte = 1;
        byte b_byte = 4;
        short a_short = 0;
        short b_short = 7;
        V3 a_V3 = new V3() { X = 5.5f, Y = 5.5f, Z = 6.5f };
        V3 b_V3 = new V3() { X = 2.5f, Y = 7.5f, Z = 8.5f };
        I2 a_I2 = new I2() { A = 4, B = 6 };
        I2 b_I2 = new I2() { A = 3, B = 7 };
        L3 a_L3 = new L3() { A = 5, B = 6, C = 3 };
        L3 b_L3 = new L3() { A = 8, B = 0, C = 4 };
        c.Arr[2] = 2;
        s.F7 = (c.F18.A + c.F7);
        s.F0 = (int)a_long;
        s.F18.C = c.F7;
        c.F16.X = c.F6;
        c.F16.Y = 8.5f;
        c.F16.Z = (c.F4 + 5.5f);
        c.F16.W = c.F16.Y;
        s.F17.A = 2;
        s.F17.B = (c.Arr[j & 3] - 3);
        int k708227 = 0;
        do
        {
            G(ref a_int);
            b_int = H(s.F17.A, c.F5);
            G(ref a_int);
            b_int = H(s.F0, c.Vec[1].X);
            k708227++;
        } while (k708227 < 2);
        s.F17.A = 5;
        s.F17.B = (a_int - a_int);
        if (c.F14)
        {
            c.F1 = (s.F17.B - 2);
        }
        else
        {
            s.F2 = c.F1;
            s.F3 = (c.V + c.F17.A);
            s.F4 = q.F6;
            s.F5 = (c.Vec[1].X * c.F15.Z);
        }
        int k142077 = 0;
        do
        {
            q.F9 = (byte)(c.F19.C + 5);
            G(ref a_int);
            b_int = H(c.F17.B, q.F6);
            k142077++;
        } while (k142077 < 2);
        c.F1 = (s.F2 + b_int);
        c.F2 = (c.F2 * 3);
        c.F3 = 4;
        c.F4 = (c.Flt[1] * 3.5f);
        c.F0--;
        s.F17.A = 0;
        return s.F17.A;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int M3(C c, S q, int j)
    {
        S s = q;
        int a_int = 6;
        int b_int = 6;
        float a_float = 8.5f;
        float b_float = 5.5f;
        long a_long = 8;
        long b_long = 2;
        double a_double = 5.25;
        double b_double = 1.25;
        byte a_byte = 3;
        byte b_byte = 5;
        short a_short = 8;
        short b_short = 6;
        V3 a_V3 = new V3() { X = 7.5f, Y = 8.5f, Z = 0.5f };
        V3 b_V3 = new V3() { X = 1.5f, Y = 2.5f, Z = 7.5f };
        I2 a_I2 = new I2() { A = 5, B = 4 };
        I2 b_I2 = new I2() { A = 5, B = 8 };
        L3 a_L3 = new L3() { A = 6, B = 3, C = 6 };
        L3 b_L3 = new L3() { A = 5, B = 8, C = 2 };
        s.F19.A = 7;
        s.F19.B = 3;
        s.F19.C = (byte)(c.F19.B - c.F9);
        int k719675 = 0;
        do
        {
            c.F19.B = 5;
            G(ref a_int);
            b_int = H(c.F17.A, a_float);
            k719675++;
        } while (k719675 < 2);
        c.F19.A = 5;
        c.F19.B = (byte)(c.F9 * c.F19.B);
        c.F19.C = (byte)(a_byte * 7);
        s.F2 = (b_int + 0);
        s.F3 = (b_int * s.F1);
        s.F4 = (s.F6 + 0.5f);
        s.F5 = (c.F5 - 4.5f);
        if (c.F14)
        {
            s.F1 = a_int << 2;
            s.F2 = (s.F3 + 3);
            s.F3 = a_int;
            s.F4 = s.F6;
        }
        else
        {
            G(ref a_int);
            b_int = H(a_int, s.F5);
        }
        c.F3 *= (b_int + s.F17.A);
        b_V3 = new V3() { X = 6.5f, Y = 3.5f, Z = 7.5f };
        b_int--;
        c.F15.X = 7.5f;
        c.F15.Y = 5.5f;
        c.F15.Z = 7.5f;
        s.F8 = (s.F7 - q.F7);
        c.F18.B = (a_long + 7);
        s.F7 += s.F18.B;
        c.Arr[j & 3] = (c.F17.A + 6);
        return c.Arr[j & 3];
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static B3 M4(C c, S q, int j)
    {
        S s = q;
        int a_int = 7;
        int b_int = 2;
        float a_float = 8.5f;
        float b_float = 4.5f;
        long a_long = 4;
        long b_long = 7;
        double a_double = 4.25;
        double b_double = 4.25;
        byte a_byte = 8;
        byte b_byte = 0;
        short a_short = 7;
        short b_short = 8;
        V3 a_V3 = new V3() { X = 3.5f, Y = 5.5f, Z = 4.5f };
        V3 b_V3 = new V3() { X = 4.5f, Y = 8.5f, Z = 6.5f };
        I2 a_I2 = new I2() { A = 4, B = 2 };
        I2 b_I2 = new I2() { A = 3, B = 7 };
        L3 a_L3 = new L3() { A = 2, B = 4, C = 2 };
        L3 b_L3 = new L3() { A = 5, B = 2, C = 8 };
        int k169935 = 0;
        do
        {
            b_double = (b_double * 2.25);
            a_int--;
            k169935++;
        } while (k169935 < 2);
        int k835625 = 0;
        do
        {
            s.F1 = 7;
            s = q;
            q.F1 = 1;
            k835625++;
        } while (k835625 < 2);
        if (c.F14)
        {
            c.F19.A = 7;
            c.F19.B = 1;
            c.F19.C = 4;
        }
        else
        {
            c.F2 = c.F0;
            c.F3 = (s.F2 + 4);
            c.F4 = c.Vec[j & 3].Y;
        }
        int k497651 = 0;
        do
        {
            G(ref a_int);
            b_int = H(s.F2, q.F4);
            b_L3 = s.F18;
            k497651++;
        } while (k497651 < 2);
        s.F16.X += (s.F15.X + 7.5f);
        if (a_float > b_float)
        {
            s.F18 = new L3() { A = 2, B = 3, C = 1 };
        }
        else
        {
            G(ref a_int);
            b_int = H(c.F3, s.F4);
        }
        c.F0--;
        c.F18.B = 7;
        c.F5 = 5.5f;
        c.F17.A = 3;
        c.F17.B = (q.F0 * 1);
        s.F0 = (int)a_long;
        s.F1 = s.F2;
        a_L3 = new L3() { A = 6, B = 2, C = 2 };
        c.F19 = new B3() { A = 6, B = 3, C = 5 };
        return c.F19;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static I2 M5(C c, S q, int j)
    {
        S s = q;
        int a_int = 8;
        int b_int = 4;
        float a_float = 7.5f;
        float b_float = 8.5f;
        long a_long = 6;
        long b_long = 6;
        double a_double = 5.25;
        double b_double = 6.25;
        byte a_byte = 0;
        byte b_byte = 0;
        short a_short = 8;
        short b_short = 5;
        V3 a_V3 = new V3() { X = 3.5f, Y = 5.5f, Z = 8.5f };
        V3 b_V3 = new V3() { X = 6.5f, Y = 2.5f, Z = 3.5f };
        I2 a_I2 = new I2() { A = 1, B = 4 };
        I2 b_I2 = new I2() { A = 2, B = 0 };
        L3 a_L3 = new L3() { A = 8, B = 6, C = 2 };
        L3 b_L3 = new L3() { A = 6, B = 2, C = 2 };
        s.F2 = s.F17.B;
        s.F3 = (c.F2 * q.F1);
        s.F4 = a_float;
        s.F9 = (byte)(s.F9 + b_byte);
        c.F18.A = (c.F7 + 0);
        c.F18.B = 5;
        c.F18.C = 8;
        s = q;
        q.F3 = 1;
        s.F15.X = (c.F4 * 8.5f);
        q.F5 = (c.F5 * c.Flt[1]);
        c.Arr[2] = (c.F17.A * c.Arr[j & 3]);
        c.F1 = (c.F17.A * c.Arr[1]);
        c.F2 = (c.Arr[j & 3] * 6);
        c.F3 = b_int;
        b_int *= 3;
        a_short = 1;
        s.F11 = q.F11;
        int k453583 = 0;
        do
        {
            c.F5 = (s.F6 - c.F6);
            c.F16.X = (c.F5 - 6.5f);
            c.F16.Y = 8.5f;
            c.F16.Z = 5.5f;
            c.F16.W = (c.F6 * s.F16.Z);
            k453583++;
        } while (k453583 < 2);
        s.F17 = a_I2;
        return s.F17;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static float M6(C c, S q, int j)
    {
        S s = q;
        int a_int = 4;
        int b_int = 2;
        float a_float = 1.5f;
        float b_float = 0.5f;
        long a_long = 1;
        long b_long = 0;
        double a_double = 5.25;
        double b_double = 4.25;
        byte a_byte = 1;
        byte b_byte = 0;
        short a_short = 5;
        short b_short = 7;
        V3 a_V3 = new V3() { X = 4.5f, Y = 7.5f, Z = 6.5f };
        V3 b_V3 = new V3() { X = 3.5f, Y = 7.5f, Z = 7.5f };
        I2 a_I2 = new I2() { A = 6, B = 6 };
        I2 b_I2 = new I2() { A = 6, B = 8 };
        L3 a_L3 = new L3() { A = 2, B = 2, C = 2 };
        L3 b_L3 = new L3() { A = 1, B = 2, C = 7 };
        s.F1 = 5;
        s.F2 = (s.F17.B + s.F1);
        s.F3 = (c.F0 * s.F17.B);
        s.F4 = (c.F6 + 0.5f);
        if (c.F14)
        {
            c.F18.A = a_long >> 3;
            c.F18.B = 8;
            c.F18.C = 8;
        }
        else
        {
            a_I2 = c.F17;
        }
        s.F2 *= 7;
        c.F18.A = (s.F8 - 1);
        c.F18.B = 5;
        c.F18.C = 0;
        s.F16 = s.F16;
        c.F17 = a_I2;
        c.Arr[2] = (c.Arr[2] - s.F1);
        s.F15.X = 2.5f;
        s.F15.Y = s.F16.Z;
        s.F15.Z = 6.5f;
        int k95062 = 0;
        do
        {
            s.F2 = (s.F0 * q.F2);
            s.F3 = 0;
            a_int++;
            k95062++;
        } while (k95062 < 2);
        c.F4 = 6.5f;
        G(ref a_int);
        b_int = H(a_int, c.Flt[1]);
        c.F2 = (s.F0 + s.F2);
        c.F3 = c.Arr[1];
        c.F4 = 5.5f;
        c.F5 = (s.F16.W + c.F5);
        c.Flt[1] = (c.Flt[1] + 2.5f);
        return c.Flt[1];
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int M7(C c, S q, int j)
    {
        S s = q;
        int a_int = 4;
        int b_int = 1;
        float a_float = 8.5f;
        float b_float = 2.5f;
        long a_long = 4;
        long b_long = 2;
        double a_double = 1.25;
        double b_double = 8.25;
        byte a_byte = 5;
        byte b_byte = 1;
        short a_short = 1;
        short b_short = 1;
        V3 a_V3 = new V3() { X = 3.5f, Y = 1.5f, Z = 6.5f };
        V3 b_V3 = new V3() { X = 1.5f, Y = 6.5f, Z = 3.5f };
        I2 a_I2 = new I2() { A = 8, B = 8 };
        I2 b_I2 = new I2() { A = 2, B = 0 };
        L3 a_L3 = new L3() { A = 1, B = 4, C = 7 };
        L3 b_L3 = new L3() { A = 3, B = 6, C = 7 };
        c.F11 = 6.25;
        if (a_long == b_long)
        {
            G(ref a_int);
            b_int = H(s.F2, b_float);
        }
        else
        {
            a_byte = (byte)(b_byte + 3);
        }
        c.F16 = s.F16;
        s = q;
        q.F3 = 1;
        c.F17.A = (c.V * s.F17.B);
        c.F17.B = 1;
        c.F17.A = 0;
        c.F17.B = c.Arr.Length;
        a_I2 = c.F17;
        int k809186 = 0;
        do
        {
            q.F3 -= 5;
            c.F0 = 4;
            c.F1 = (b_int * 6);
            c.F2 = (b_int * 2);
            c.F3 = 3;
            k809186++;
        } while (k809186 < 2);
        j++;
        s.F2 = (int)b_float;
        s.F3 = a_int;
        int k234545 = 0;
        do
        {
            a_long = 4;
            s.F2 = (c.F1 * s.F17.A);
            s.F3 = (s.F0 - 7);
            k234545++;
        } while (k234545 < 2);
        s.F1 = 4;
        s.F2 = 6;
        s.F3 = s.F17.A;
        s.F4 = 6.5f;
        b_int = (s.F1 - q.F1);
        return b_int;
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
